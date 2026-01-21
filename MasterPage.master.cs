using System;
using System.Data;
using System.Linq;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

public partial class MasterPage : System.Web.UI.MasterPage
{
    // Colección de permisos del usuario actual
    private HashSet<string> _userPermisos;

    protected void Page_Load(object sender, EventArgs e)
    {
        LoadUserPermisos();
        FillNavigationMenu();
        MostrarVersionActual();

        if (EsReporteSinVerificacionLogin())
            return;

        VerificarLogin();
    }

    #region Permisos y sesión

    /// <summary>
    /// Carga los permisos desde la cookie "login" según el perfil.
    /// </summary>
    private void LoadUserPermisos()
    {
        var loginCookie = Request.Cookies["login"];
        if (loginCookie == null) return;

        int perfilId;
        if (!int.TryParse(loginCookie["IDPerfil"], out perfilId)) return;
        
        DataTable dt = new PerfilPermisoManager().GetPermisosPorPerfil(perfilId);

        _userPermisos = new HashSet<string>(
            dt.AsEnumerable().Select(r => r.Field<string>("nombre")),
            StringComparer.OrdinalIgnoreCase
        );
    }

    /// <summary>
    /// Verifica si el usuario tiene un permiso específico.
    /// </summary>
    private bool HasPermission(string permiso)
    {
        return _userPermisos != null && _userPermisos.Contains(permiso);
    }

    #endregion

    #region Menús

    /// <summary>
    /// Reconstruye los menús visibles en la interfaz.
    /// </summary>
    private void FillNavigationMenu()
    {
        FillInicioMenu();

        AgregarItemsConPermiso(catalogosMenu, liCatalogos, new List<MenuItemConfig> {
            MenuItemConfig.Header("Operativa"),
            new MenuItemConfig(Routes.Catalogos.Ordenes,       "fa-file-text-o"),
            new MenuItemConfig(Routes.Catalogos.Productos,     "fa-cubes"),
            new MenuItemConfig(Routes.Catalogos.Clientes,      "fa-handshake-o"),
            new MenuItemConfig(Routes.Catalogos.Lineas,        "fa-sliders"),
            new MenuItemConfig(Routes.Catalogos.Moldes,        "fa-drivers-license-o"),
            new MenuItemConfig(Routes.Catalogos.Unidades,      "fa-cube"),
            MenuItemConfig.Divider(),
            new MenuItemConfig(Routes.Catalogos.Scrap,         "fa-bug"),
            new MenuItemConfig(Routes.Catalogos.TiemposMuertos,"fa-ban"),
            new MenuItemConfig(Routes.Catalogos.CodigosTM,     "fa-bug"),
            new MenuItemConfig(Routes.Catalogos.Alertas,       "fa-exclamation-circle")
        });

        AgregarItemsConPermiso(reportesMenu, liReportes, new List<MenuItemConfig> {
            new MenuItemConfig(Routes.Reportes.HoraXHora,        "fa-pie-chart"),
            new MenuItemConfig(Routes.Reportes.Produccion,       "fa-pie-chart"),
            new MenuItemConfig(Routes.Reportes.DashboardOrdenes, "fa-pie-chart"),
            new MenuItemConfig(Routes.Reportes.Lineas,           "fa-sliders"),
            new MenuItemConfig(Routes.Reportes.TodasLineas,      "fa-sliders"),
            MenuItemConfig.Divider(),
            new MenuItemConfig(Routes.Reportes.ReporteScrap,     "fa-pie-chart"),
            new MenuItemConfig(Routes.Reportes.EtiquetasOk,      "fa-pie-chart"),
            new MenuItemConfig(Routes.Reportes.FTQ,              "fa-bar-chart"),
            new MenuItemConfig(Routes.Reportes.OrdenesParciales, "fa-file-archive-o"),
            new MenuItemConfig(Routes.Reportes.RpteOrdenes,      "fa-file-text-o"),
            new MenuItemConfig(Routes.Reportes.ValidacionHU,     "fa-flag-o")
        });

        AgregarItemsConPermiso(configMenu, liConfig, new List<MenuItemConfig> {
            new MenuItemConfig(Routes.Administracion.Usuarios,      "fa-user"),
            new MenuItemConfig(Routes.Administracion.Departamentos, "fa-drivers-license-o"),
            new MenuItemConfig(Routes.Administracion.Perfiles,      "fa-drivers-license-o"),
            new MenuItemConfig(Routes.Administracion.Permisos,      "fa-drivers-license-o"),
            new MenuItemConfig(Routes.Administracion.Notificacion,  "fa-bell"),
            MenuItemConfig.Divider(),
            new MenuItemConfig(Routes.Administracion.Sistema,       "fa-gear"),
            new MenuItemConfig(Routes.Administracion.Versiones,     "fa-gear"),
            new MenuItemConfig(Routes.Administracion.Importar,      "fa-database")
        });
    }

    /// <summary>
    /// Carga el menú de inicio con los botones de inicio y salir.
    /// </summary>
    private void FillInicioMenu()
    {
        inicioMenu.Controls.Clear();
        inicioMenu.Controls.Add(CreateMenuItem(Routes.General.Home, "fa-home"));
        inicioMenu.Controls.Add(CreateDivider());
        inicioMenu.Controls.Add(CreateSalirMenuItem());
    }

    /// <summary>
    /// Agrega los elementos al menú solo si el usuario tiene permiso.
    /// </summary>
    private void AgregarItemsConPermiso(Control menuControl, HtmlGenericControl contenedorVisible, List<MenuItemConfig> items)
    {
        menuControl.Controls.Clear();
        foreach (var item in items)
        {
            if (item.EsDivider)
            {
                menuControl.Controls.Add(CreateDivider());
            }
            else if (item.EsHeader)
            {
                menuControl.Controls.Add(CreateHeader(item.HeaderText));
            }
            else if (HasPermission(item.Route.Title))
            {
                menuControl.Controls.Add(CreateMenuItem(item.Route, item.IconCss));
            }
        }
        // Verifica si hay elementos visibles en el menú
        bool tieneItems = menuControl.Controls
            .OfType<HtmlGenericControl>()
            .Any(ctrl => ctrl.Attributes["class"] != "dropdown-divider");

        contenedorVisible.Visible = tieneItems;
    }

    #endregion

    #region Creación de controles

    /// <summary>
    /// Crea un ítem del menú con ícono y ruta.
    /// </summary>
    private HtmlGenericControl CreateMenuItem(PageRoute route, string iconCss)
    {
        var li = new HtmlGenericControl("li");
        var a = new HtmlAnchor
        {
            HRef = ResolveUrl(route.Url),
            InnerHtml = string.Format("<i class='fa {0}'></i> {1}", iconCss, route.Title)
        };
        li.Controls.Add(a);
        return li;
    }

    /// <summary>
    /// Crea una línea divisoria en el menú.
    /// </summary>
    private HtmlGenericControl CreateDivider()
    {
        var li = new HtmlGenericControl("li");
        li.Attributes.Add("class", "dropdown-divider");
        return li;
    }

    /// <summary>
    /// Crea un encabezado en el menú.
    /// </summary>
    private HtmlGenericControl CreateHeader(string text)
    {
        var li = new HtmlGenericControl("li");
        var h6 = new HtmlGenericControl("h6");
        h6.Attributes["class"] = "dropdown-header";
        h6.InnerText = text;
        li.Controls.Add(h6);
        return li;
    }

    /// <summary>
    /// Crea el botón para cerrar sesión.
    /// </summary>
    private HtmlGenericControl CreateSalirMenuItem()
    {
        var li = new HtmlGenericControl("li");
        var lb = new LinkButton
        {
            ID = "salirLbDynamic",
            CausesValidation = false
        };
        lb.Click += new EventHandler(salirLb_Click);
        lb.Controls.Add(new LiteralControl("<i class='fa fa-sign-out'></i> Salir"));
        li.Controls.Add(lb);
        return li;
    }

    #endregion

    #region Métodos de sesión y versión

    /// <summary>
    /// Muestra la versión actual del sistema.
    /// </summary>
    private void MostrarVersionActual()
    {
        var versionActual = GestorVersiones.ObtenerVersionActual();
        lblVersion.Text = string.Format("{0} {1}", versionActual.Numero, versionActual.Fecha);
        lblVersion.ToolTip = string.Format("{0}\n{1}", versionActual.Titulo, versionActual.Descripcion);
    }

    /// <summary>
    /// Determina si la página actual puede saltarse el login.
    /// </summary>
    private bool EsReporteSinVerificacionLogin()
    {
        return Request.Url.AbsolutePath.EndsWith("ReporteHoraXHora.aspx", StringComparison.OrdinalIgnoreCase)
               && Request.QueryString["ln"] != null;
    }

    /// <summary>
    /// Verifica que el usuario esté logueado. Si no, redirige a login.
    /// </summary>
    private void VerificarLogin()
    {
        var loginCookie = Request.Cookies["login"];
        if (loginCookie == null)
            Response.Redirect(ResolveUrl(Routes.General.Login.Url));
    }

    /// <summary>
    /// Evento para cerrar sesión.
    /// </summary>
    protected void salirLb_Click(object sender, EventArgs e)
    {
        var cookie = Response.Cookies["login"];
        if (cookie != null)
            cookie.Expires = DateTime.Now.AddDays(-1);

        Response.Redirect(ResolveUrl(Routes.General.Login.Url));
    }

    #endregion
}

/// <summary>
/// Clase auxiliar para mapear rutas de menú con íconos y divisores.
/// </summary>
public class MenuItemConfig
{
    public PageRoute Route { get; private set; }
    public string IconCss { get; private set; }
    public bool EsDivider { get; private set; }
    public bool EsHeader { get; private set; }
    public string HeaderText { get; private set; }

    public MenuItemConfig(PageRoute route, string iconCss)
    {
        Route = route;
        IconCss = iconCss;
        EsDivider = false;
        EsHeader = false;
    }

    private MenuItemConfig(bool esDivider)
    {
        EsDivider = esDivider;
        EsHeader = false;
    }

    private MenuItemConfig(string headerText)
    {
        EsHeader = true;
        HeaderText = headerText;
    }

    public static MenuItemConfig Divider()
    {
        return new MenuItemConfig(true);
    }

    public static MenuItemConfig Header(string text)
    {
        return new MenuItemConfig(text);
    }
}

