using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Perfiles : System.Web.UI.Page
{
    //variables para la pagina
    Perfil perfil;

    //metodo para limipiar
    private void limpiar()
    {
        perfilTxt.Value = "";
        activoChk.Checked = false;
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        //instanciamos la clase
        perfil = new Perfil();
    }

    protected void agregarLbtn_Click(object sender, EventArgs e)
    {
        limpiar();
    }

    protected void guardarLbtn_Click(object sender, EventArgs e)
    {
        //obtenemos la informacion de los controles HTML
        perfil.descripcion = perfilTxt.Value;

        if (activoChk.Checked == true)
            perfil.activo = true;
        else
            perfil.activo = false;

        if (idPerfil.Value == "")
        {
            //validamos que no exista otro perfil con el mismo nombre
            if (perfil.existePerfil() == true)
            {
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Guardar", "existePerfil()", true);
            }
            else
            {
                //si es false insertamos en la tabla
                perfil.insertar();

                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Guardar", "guardar()", true);

                limpiar();
            }
        }
        else
        {
            //si no está vacio obtenemos el id a modificar
            perfil.id = int.Parse(idPerfil.Value);

            //validamos que no exista otro perfil con el nombre que se modificó
            if (perfil.existePerfil(perfil.id) == true)
            {
                //si existe mandamos mensaje
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Guardar", "existePerfil()", true);
            }
            else
            {
                //si no existe modificamos el perfil
                perfil.actualizar();
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Guardar", "actualizar()", true);
                limpiar();
            }

        }
    }

    protected void eliminarLbtn_Click(object sender, EventArgs e)
    {
        perfil.id = int.Parse(idPerfil.Value);

        perfil.eliminar();

        ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Eliminar", "eliminar()", true);
        limpiar();

    }
}