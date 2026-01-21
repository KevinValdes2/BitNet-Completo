using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Aplicacion_ComponenteMod : System.Web.UI.Page {
    Componente componente;
    protected void Page_Load(object sender, EventArgs e) {
        //kit = new Kits();
        componente = new Componente();

        if (!IsPostBack) {
            //kit.id = long.Parse(Request.QueryString["id"]);
            componente.id = long.Parse(Request.QueryString["id"]);
            componente.buscar();
            vossTxt.Value = componente.componente;

            cantidadTxt.Value = componente.descripcion;

        }
    }

    protected void btnAgregar_Click(object sender, EventArgs e) {
        componente.id = long.Parse(Request.QueryString["id"]);
        componente.componente = vossTxt.Value.Trim();
        componente.descripcion = cantidadTxt.Value.Trim();
        componente.idProducto = long.Parse(Request.QueryString["idP"]);

        //validamos si ya se registró el Center Block para este producto
        if (!componente.existeComponente() || fuImagen.HasFile) {
            //Modificamos en la tabla
            componente.modificar();
            if (fuImagen.HasFile) {
                string carpeta = Server.MapPath("~/Aplicacion/archivos/componentes/");
                componente.imagenComponente = "Aplicacion/archivos/componentes/" + fuImagen.FileName;
                string ruta = Server.MapPath("~/Aplicacion/archivos/componentes/") + fuImagen.FileName;

                //Insertamos el archivo en la ruta
                if (!Directory.Exists(carpeta)) {
                    Directory.CreateDirectory(carpeta);
                }
                if (File.Exists(ruta)) {
                    File.Delete(ruta);
                }

                try {
                    fuImagen.SaveAs(ruta);
                }
                catch (Exception ex) {
                    LabelAlerta.Text = "No se pudo guardar la imagen";
                    return;
                }
            }

            //regresamos a la pantalla anterior
            Response.Redirect("Componentes.aspx?idP=" + Request.QueryString["idP"]);
        }
        else {
            //mostramos error

            LabelAlerta.Text = "Este componente ya se registro anteriormente para este Producto";
        }
    }
}