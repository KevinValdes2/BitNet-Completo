using System;
using System.Collections.Generic;
using System.Web.UI;

public partial class MostrarVersiones : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            CargarVersiones();
        }
    }

    private void CargarVersiones()
    {
        // Obtener todas las versiones
        var versiones = GestorVersiones.ObtenerTodasLasVersiones();

        // Asignar la lista de versiones a la ListView
        lvVersiones.DataSource = versiones;
        lvVersiones.DataBind();
    }
}