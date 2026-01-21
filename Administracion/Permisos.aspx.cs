using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Permisos : Page
{
    private Permiso _permisoService;

    protected override void OnInit(EventArgs e)
    {
        base.OnInit(e);
        _permisoService = new Permiso();
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        
        if (!IsPostBack)
        
            LoadPermissionList();
    }

    /// <summary>
    /// Carga todos los permisos en el GridView
    /// </summary>
    private void LoadPermissionList()
    {
        gvPermisos.DataSource = _permisoService.getPermissionList();
        gvPermisos.DataBind();

        gvPermisos.UseAccessibleHeader = true;
        if (gvPermisos.HeaderRow != null)
            gvPermisos.HeaderRow.TableSection = TableRowSection.TableHeader;
    }

    /// <summary>
    /// Maneja los comandos Editar y Eliminar del GridView
    /// </summary>
    protected void gvPermisos_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        int permisoId;
        if (!int.TryParse(e.CommandArgument.ToString(), out permisoId))
            return;

        switch (e.CommandName)
        {
            case "Editar":
                Response.Redirect("PermisoAddOrEdit.aspx?id=" + permisoId, false);
                break;

            case "Eliminar":
                // Obtiene el nombre y escapa comillas simples
                DataTable dt = _permisoService.getPermissionById(permisoId);
                string nombre = "";
                if (dt.Rows.Count > 0)
                    nombre = dt.Rows[0]["nombre"].ToString().Replace("'", "\\'");

                // Lanza el SweetAlert2 y manda el id como parámetro
                ShowSweetAlertConfirm(nombre, permisoId);
                break;
        }
    }

    /// <summary>
    /// Muestra SweetAlert2 y, al confirmar, pone el id en el HiddenField y dispara el botón oculto
    /// </summary>
private void ShowSweetAlertConfirm(string nombre, int permisoId)
{
    string target = btnConfirmDelete.UniqueID;
    string hiddenFieldClientId = hfDeleteId.ClientID;

    // Convierte el nombre a seguro para HTML (escapando comillas simples)
    string nombreNegritas = "<strong>" + nombre.Replace("'", "\\'") + "</strong>";

    string script = string.Format(
        "var root = getComputedStyle(document.documentElement);"
      + "var success = root.getPropertyValue('--success').trim();"
      + "var dark = root.getPropertyValue('--dark').trim();"
      + "var danger = root.getPropertyValue('--danger').trim();"
      + "Swal.fire({{"
      +   "title: 'Confirmar eliminación',"
      +   "html: '¿Eliminar {0}?',"
      +   "icon: 'warning',"
      +   "iconColor: danger,"
      +   "showCancelButton: true,"
      +   "confirmButtonText: 'Sí, eliminar',"
      +   "cancelButtonText: 'Cancelar',"
      +   "confirmButtonColor: success,"
      +   "cancelButtonColor: danger,"
      +   "didOpen: function(el) {{"
      +     "var title = el.querySelector('.swal2-title');"
      +     "if(title) title.style.color = dark;"
      +     "var content = el.querySelector('.swal2-html-container');"
      +     "if(content) content.style.color = dark;"
      +   "}}"
      + "}}).then(function(r){{"
      +   "if(r.isConfirmed){{"
      +     "document.getElementById('{1}').value = '{2}';"
      +     "__doPostBack('{3}','');"
      +   "}}"
      + "}});",
        nombreNegritas,
        hiddenFieldClientId,
        permisoId,
        target
    );

    ScriptManager.RegisterStartupScript(this, GetType(), "swalConfirm", script, true);
}

    /// <summary>
    /// Se invoca al confirmar en SweetAlert2
    /// </summary>
    protected void btnConfirmDelete_Click(object sender, EventArgs e)
    {
        int id;
        if (int.TryParse(hfDeleteId.Value, out id))
        {
                try
                {
                    _permisoService.deletePermission(id);
                    LoadPermissionList();
                    Master.ShowSuccess("¡Registro eliminado!");
                
            }
                catch (Exception)
                {
                    Master.ShowError("No se pudo eliminar el permiso.");
                }
        }
    }




}
