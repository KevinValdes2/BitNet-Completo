using System;
using System.Data;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class PerfilAddOrEdit : System.Web.UI.Page
{
    private Perfil _perfilService;
    private PerfilPermisoManager _permisoService;
    private DataTable _dtAllPermisos;

    // Indica si estamos en modo edición
    protected bool EsEdicion
    {
        get { return !string.IsNullOrEmpty(hfPerfilId.Value); }
    }

    protected override void OnInit(EventArgs e)
    {
        base.OnInit(e);
        _perfilService  = new Perfil();
        _permisoService = new PerfilPermisoManager();
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            // 1) Cargo lista completa de permisos
            _dtAllPermisos = _permisoService.GetAllPermisos();

            // 2) Creo lista de categorías únicas
            var cats = _dtAllPermisos
                        .AsEnumerable()
                        .Select(r => r.Field<string>("categoria"))
                        .Distinct()
                        .Select(c => new { categoria = c })
                        .ToList();

            rptCategorias.DataSource = cats;
            rptCategorias.DataBind();

            // 3) Si es edición, cargo datos y permisos
            int tempId;
            if (Int32.TryParse(Request.QueryString["id"], out tempId))
            {
                hfPerfilId.Value = tempId.ToString();
                CargarDatos(tempId);
                CargarPermisosSeleccionados(tempId);
            }

            // 4) Fijo el título de la página
            SetTituloPagina();
        }
        else
        {
            // En postback, recupero permisos
            _dtAllPermisos = _permisoService.GetAllPermisos();
        }
    }

    /// <summary>
    /// Ajusta lblTitulo según modo (Agregar/Editar).
    /// </summary>
    private void SetTituloPagina()
    {
        if (EsEdicion)
            lblTitulo.InnerText = "Editar Perfil";
        else
            lblTitulo.InnerText = "Agregar Perfil";
    }

    protected void rptCategorias_ItemDataBound(object sender, RepeaterItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item ||
            e.Item.ItemType == ListItemType.AlternatingItem)
        {
            string categoria = ((dynamic)e.Item.DataItem).categoria;
            var cbl = (CheckBoxList)e.Item.FindControl("cblPermisos");

            // Filtrar permisos por categoría
            var tablaCat = _dtAllPermisos
                              .AsEnumerable()
                              .Where(r => r.Field<string>("categoria") == categoria)
                              .CopyToDataTable();

            cbl.DataSource = tablaCat;
            cbl.DataBind();
        }
    }

    private void CargarDatos(int id)
    {
        var dt = _perfilService.getProfileById(id);
        if (dt.Rows.Count == 0) return;

        txtNombre.Text      = dt.Rows[0]["nombre"].ToString();
        txtDescripcion.Text = dt.Rows[0]["descripcion"].ToString();
    }

    private void CargarPermisosSeleccionados(int tempId)
    {
        var dtAsignados = _permisoService.GetPermisosPorPerfil(tempId);
        var ids = dtAsignados
                    .AsEnumerable()
                    .Select(r => r.Field<int>("id"))
                    .ToList();

        foreach (RepeaterItem item in rptCategorias.Items)
        {
            var cbl = (CheckBoxList)item.FindControl("cblPermisos");
            foreach (ListItem li in cbl.Items)
            {
                int idPermiso;
                if (Int32.TryParse(li.Value, out idPermiso) && ids.Contains(idPermiso))
                {
                    li.Selected = true;
                }
            }
        }
    }

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        // Ocultamos siempre el mensaje antes de la validación
        lblNombreDuplicado.Visible = false;

        // Leemos valores del formulario
        string nombre = txtNombre.Text.Trim();
        string desc   = txtDescripcion.Text.Trim();

        // Determinamos si venimos de edición y preparamos el idEdicion
        int parsedId;
        int? idEdicion = null;
        if (EsEdicion && int.TryParse(hfPerfilId.Value, out parsedId))
        {
            idEdicion = parsedId;
        }

        // 1) Validamos duplicado
        if (_perfilService.ExistsNombre(nombre, idEdicion))
        {
            lblNombreDuplicado.Text    = "Ya existe un perfil con ese nombre.";
            lblNombreDuplicado.Visible = true;
            Master.ShowWarning("Información errónea o faltante.");
            return;
        }

        // 2) Si pasa la validación, guardamos (update o create)
        int perfilId;
        if (idEdicion.HasValue)
        {
            perfilId = idEdicion.Value;
            _perfilService.updateProfile(perfilId, nombre, desc);
        }
        else
        {
            perfilId = _perfilService.createProfile(nombre, desc);
            hfPerfilId.Value = perfilId.ToString();
        }

        // 3) Guardamos los permisos seleccionados
        var seleccionados = rptCategorias.Items
            .Cast<RepeaterItem>()
            .SelectMany(item =>
                ((CheckBoxList)item.FindControl("cblPermisos")).Items
                    .Cast<ListItem>()
                    .Where(li => li.Selected)
                    .Select(li => {
                        int val;
                        Int32.TryParse(li.Value, out val);
                        return val;
                    })
            )
            .ToList();

        _permisoService.SetPermisos(perfilId, seleccionados);

        // Tras crear o actualizar:
        Session["ToastMsg"]  = idEdicion.HasValue
                            ? "Perfil actualizado correctamente."
                            : "Perfil creado correctamente.";
        Session["ToastType"] = "success";

        // 4) Redirigimos al listado
        Response.Redirect("Perfiles.aspx", false);
    }

    /// <summary>
    /// Cancelar y volver al listado de perfiles.
    /// </summary>
    protected void btnCancel_Click(object sender, EventArgs e)
    {
        Response.Redirect("Perfiles.aspx", false);
    }
}
