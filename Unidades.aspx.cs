using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Unidades : System.Web.UI.Page
{
    //variables para la pagina
    Unidad unity;

    //metodo para limipiar
    private void limpiar()
    {
        unidadTxt.Value = "";
        idUnidad.Value = "";
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        unity = new Unidad();
    }

    protected void agregarLbtn_Click(object sender, EventArgs e)
    {
        limpiar();
    }

    protected void guardarLbtn_Click(object sender, EventArgs e)
    {
        //obtenemos los datos necesarios
        unity.unidad = unidadTxt.Value;

        if (idUnidad.Value == "")
        {
            //si es false insertamos en la tabla
            unity.insertar();

            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Guardar", "guardar()", true);

            limpiar();
        }
        else
        {
            //si no está vacio obtenemos el id
            unity.id = int.Parse(unidadTxt.Value);

            //actualizamos el registro
            unity.modificar();

            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Guardar", "actualizar()", true);
            limpiar();
        }
    }

    protected void eliminarLbtn_Click(object sender, EventArgs e)
    {
        unity.id = int.Parse(idUnidad.Value);

        //actualizamos el registro
        unity.eliminar();

        ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Eliminar", "eliminar()", true);
        limpiar();
    }
}