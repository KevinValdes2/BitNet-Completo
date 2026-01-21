using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Importar : System.Web.UI.Page
{
    //variables y objetos para la pagina
    string subir;
    Producto prdt;

    protected void Page_Load(object sender, EventArgs e)
    {
        prdt = new Producto();
        subir = Path.Combine(Request.PhysicalApplicationPath, "Archivos");
    }

    protected void subirBtn_Click(object sender, EventArgs e)
    {
        //verificamos si se subió un archivo
        if (excelFu.PostedFile.FileName != "")
        {
            //si es así validamos la extensión
            string ext = Path.GetExtension(excelFu.PostedFile.FileName);

            switch (ext.ToLower())
            {
                case ".xls":
                case ".xlsx":
                break;

                default:
                    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Importar Datos", "error()", true);
                return;
            }
            //subimos el archivo
            try
            {
                string archivo = Path.GetFileName(excelFu.PostedFile.FileName);
                string carpeta_final = Path.Combine(subir, archivo);

                excelFu.PostedFile.SaveAs(carpeta_final);

                //leemos el arhivo

            }
            catch (Exception ex)
            {

                throw(ex);
            }
        }
    }
}