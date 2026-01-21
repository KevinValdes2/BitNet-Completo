using System;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Collections.Generic;
using System.Data;
using System.Linq;

public partial class Administracion : System.Web.UI.MasterPage
{
    private HashSet<string> _userPermisos;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            ProcessSessionToast();
        }

        LoadUserPermisos();
        FillNavigationMenu();
        MostrarVersionActual();

        if (EsReporteSinVerificacionLogin())
            return;

        VerificarLogin();
    }

    #region Permisos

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

    private bool HasPermission(string permiso)
    {
        return _userPermisos != null && _userPermisos.Contains(permiso);
    }

    #endregion

    #region Menús

    private void FillNavigationMenu()
    {
        AgregarItemsConPermiso(catalogosMenu, liCatalogos, new List<MenuItemConfig> {
            MenuItemConfig.Header("Operativa"),
            new MenuItemConfig(Routes.Catalogos.Ordenes,       "fa-file-alt"),
            new MenuItemConfig(Routes.Catalogos.Productos,     "fa-cubes"),
            new MenuItemConfig(Routes.Catalogos.Clientes,      "fa-handshake"),
            new MenuItemConfig(Routes.Catalogos.Lineas,        "fa-sliders"),
            new MenuItemConfig(Routes.Catalogos.Moldes,        "fa-id-badge"),
            new MenuItemConfig(Routes.Catalogos.Unidades,      "fa-cube"),
            MenuItemConfig.Divider(),
            MenuItemConfig.Header("Calidad"),
            new MenuItemConfig(Routes.Catalogos.Scrap,         "fa-bug"),
            new MenuItemConfig(Routes.Catalogos.TiemposMuertos,"fa-ban"),
            new MenuItemConfig(Routes.Catalogos.CodigosTM,     "fa-bug"),
            new MenuItemConfig(Routes.Catalogos.Alertas,       "fa-exclamation-circle")
        });

        AgregarItemsConPermiso(reportesMenu, liReportes, new List<MenuItemConfig> {
            MenuItemConfig.Header("Producción"),
            new MenuItemConfig(Routes.Reportes.HoraXHora,        "fa-clock"),
            new MenuItemConfig(Routes.Reportes.Produccion,       "fa-industry"),
            new MenuItemConfig(Routes.Reportes.DashboardOrdenes, "fa-file-alt"),
            new MenuItemConfig(Routes.Reportes.Lineas,           "fa-sliders-h"),
            new MenuItemConfig(Routes.Reportes.TodasLineas,      "fa-layer-group"),
            MenuItemConfig.Divider(),
            MenuItemConfig.Header("Calidad"),
            new MenuItemConfig(Routes.Reportes.ReporteScrap,     "fa-trash-alt"),
            new MenuItemConfig(Routes.Reportes.EtiquetasOk,      "fa-check-circle"),
            new MenuItemConfig(Routes.Reportes.FTQ,              "fa-chart-bar"),
            new MenuItemConfig(Routes.Reportes.OrdenesParciales, "fa-file-archive"),
            new MenuItemConfig(Routes.Reportes.RpteOrdenes,      "fa-file-alt"),
            new MenuItemConfig(Routes.Reportes.ValidacionHU,     "fa-flag")
        });

        AgregarItemsConPermiso(configMenu, liConfig, new List<MenuItemConfig> {
            MenuItemConfig.Header("Administración"),
            new MenuItemConfig(Routes.Administracion.Usuarios,      "fa-user"),
            new MenuItemConfig(Routes.Administracion.Departamentos, "fa-building"),
            new MenuItemConfig(Routes.Administracion.Perfiles,      "fa-id-badge"),
            new MenuItemConfig(Routes.Administracion.Permisos,      "fa-key"),
            new MenuItemConfig(Routes.Administracion.Notificacion,  "fa-bell"),
            MenuItemConfig.Divider(),
            MenuItemConfig.Header("Configuración"),
            new MenuItemConfig(Routes.Administracion.Sistema,       "fa-gear"),
            new MenuItemConfig(Routes.Administracion.Versiones,     "fa-code-branch"),
            new MenuItemConfig(Routes.Administracion.Importar,      "fa-database")
        });
    }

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

private HtmlGenericControl CreateMenuItem(PageRoute route, string iconCss)
{
    var li = new HtmlGenericControl("li");

    var a = new HtmlAnchor
    {
        HRef = ResolveUrl(route.Url),
        InnerHtml = string.Format("<i class='fa {0}'></i> {1}", iconCss, route.Title)
    };

    a.Attributes["class"] = "dropdown-item";

    li.Controls.Add(a);
    return li;
}


    private HtmlGenericControl CreateDivider()
    {
        var li = new HtmlGenericControl("li");
        var hr = new HtmlGenericControl("hr");
        hr.Attributes["class"] = "dropdown-divider";
        li.Controls.Add(hr);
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


    #endregion

    #region Sesión, Toasts y Login

    private void ProcessSessionToast()
    {
        var msg = Session["ToastMsg"] as string;
        var icon = Session["ToastType"] as string;

        if (string.IsNullOrEmpty(msg) || string.IsNullOrEmpty(icon))
            return;

        switch (icon.ToLowerInvariant())
        {
            case "success": ShowSuccess(msg); break;
            case "error": ShowError(msg); break;
            case "warning": ShowWarning(msg); break;
            case "info": ShowInfo(msg); break;
            case "question": ShowQuestion(msg); break;
            default: ShowToast(msg, icon); break;
        }

        Session.Remove("ToastMsg");
        Session.Remove("ToastType");
    }

    private void MostrarVersionActual()
    {
        var versionActual = GestorVersiones.ObtenerVersionActual();
        lblVersion.Text = string.Format("{0} {1}", versionActual.Numero, versionActual.Fecha);
        lblVersion.ToolTip = string.Format("{0}\n{1}", versionActual.Titulo, versionActual.Descripcion);
    }

    private bool EsReporteSinVerificacionLogin()
    {
        return Request.Url.AbsolutePath.EndsWith("ReporteHoraXHora.aspx", StringComparison.OrdinalIgnoreCase) &&
               Request.QueryString["ln"] != null;
    }

    private void VerificarLogin()
    {
        var loginCookie = Request.Cookies["login"];
        if (loginCookie == null)
        {
            Response.Redirect("~/Login.aspx");
        }
    }

    protected void salirLb_Click(object sender, EventArgs e)
    {
        Response.Cookies["login"].Expires = DateTime.Now.AddDays(-1);
        Response.Redirect("~/Login.aspx");
    }

    public void ShowToast(string message, string type)
    {
        string popupClass = "colored-toast swal2-icon-" + type;
        string script = string.Format(
            "Swal.fire({{ " +
                "toast: true, position: 'top-end', icon: '{0}', title: '{1}', " +
                "customClass: {{ popup: '{2}' }}, showConfirmButton: false, " +
                "timer: 2800, timerProgressBar: true }});",
            type, message.Replace("'", "\\'"), popupClass
        );

        ScriptManager.RegisterStartupScript(
            this.Page,
            this.Page.GetType(),
            "swalToast_" + Guid.NewGuid().ToString("N"),
            script,
            true
        );
    }

    public void ShowSuccess(string message)   { ShowToast(message, "success"); }
    public void ShowError(string message)     { ShowToast(message, "error"); }
    public void ShowWarning(string message)   { ShowToast(message, "warning"); }
    public void ShowInfo(string message)      { ShowToast(message, "info"); }
    public void ShowQuestion(string message)  { ShowToast(message, "question"); }

    #endregion
}

/// <summary>
/// Clase auxiliar para ítems de menú.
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
