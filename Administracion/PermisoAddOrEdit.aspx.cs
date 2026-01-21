using System;
using System.Data;

public partial class PermisoAddOrEdit : System.Web.UI.Page
{
    private Permiso _permisoService;

    // C# 5 no soporta expression-bodied ni out-discard, así que usamos variable temporal
    public bool EsEdicion
    {
        get
        {
            int parsed;
            return int.TryParse(hfPermisoId.Value, out parsed);
        }
    }

    // Instanciamos el servicio en OnInit (es soportado en C# 5)
    protected override void OnInit(EventArgs e)
    {
        base.OnInit(e);
        _permisoService = new Permiso();
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            CargarDatosIniciales();
            SetTituloPagina();
        }
    }

    private void CargarDatosIniciales()
    {
        string qs = Request.QueryString["id"];
        int id;
        if (int.TryParse(qs, out id))
        {
            hfPermisoId.Value = id.ToString();
            DataTable dt = _permisoService.getPermissionById(id);
            if (dt.Rows.Count > 0)
            {
                DataRow row = dt.Rows[0];
                txtNombre.Text       = row["nombre"].ToString();
                txtDescripcion.Text  = row["descripcion"].ToString();
                ddlCategoria.SelectedValue = row["categoria"].ToString();
            }
        }
    }

    private void SetTituloPagina()
    {
        if (EsEdicion)
            lblTitulo.InnerText = "Editar Permiso";
        else
            lblTitulo.InnerText = "Agregar Permiso";
    }

    protected void btnSave_Click(object sender, EventArgs e)
    {
        // Ocultamos siempre el mensaje antes de la validación
        lblNombreDuplicado.Visible = false;

        // Leemos valores del formulario
        string nombre      = txtNombre.Text.Trim();
        string descripcion = txtDescripcion.Text.Trim();
        string categoria   = ddlCategoria.SelectedValue;

        // 1) Determinamos si venimos de edición y preparamos idEdicion
        int parsedId;
        int? idEdicion = null;
        if (EsEdicion && int.TryParse(hfPermisoId.Value, out parsedId))
        {
            idEdicion = parsedId;
        }

        // 2) Validar duplicado
        if (_permisoService.ExistsNombre(nombre, idEdicion))
        {
            lblNombreDuplicado.Text    = "Ya existe un permiso con ese nombre.";
            lblNombreDuplicado.Visible = true;
            Master.ShowWarning("Información errónea o faltante.");
            return;
        }

        // 3) Si pasa la validación, guardamos (update o create)
        int permisoId;
        if (idEdicion.HasValue)
        {
            permisoId = idEdicion.Value;
            _permisoService.updatePermission(permisoId, nombre, descripcion, categoria);
        }
        else
        {
            permisoId = _permisoService.createPermission(nombre, descripcion, categoria);
            hfPermisoId.Value = permisoId.ToString();
        }

        // 4) Tras crear o actualizar el permiso: preparamos Toast y redirección
        Session["ToastMsg"]  = idEdicion.HasValue
                            ? "Permiso actualizado correctamente."
                            : "Permiso creado correctamente.";
        Session["ToastType"] = "success";

        Response.Redirect("Permisos.aspx", false);
    }

    protected void btnCancel_Click(object sender, EventArgs e)
    {
        Response.Redirect("Permisos.aspx", false);
    }
}
