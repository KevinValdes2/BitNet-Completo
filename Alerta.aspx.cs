using Spire.Xls;
using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Alerta : System.Web.UI.Page
{
    Alertas alert;
    Sistema conf;

    protected void Page_Load(object sender, EventArgs e)
    {
        alert = new Alertas();
        conf = new Sistema();
    }

    protected void agregarLbtn_Click(object sender, EventArgs e)
    {
        limpiar();
    }

    protected void guardarLbtn_Click(object sender, EventArgs e)
    {
        //buscamos si existe el numero de parte
        Producto prd = new Producto();
        prd.clave = claveTxt.Value.Trim();

        //buscamos la carpeta de las alertas
        conf.buscar();

        try
        {
            if (prd.existeNParte())
            {
                //obtenemos la extension del archivo
                string[] ext;

                ext = archivoFU.FileName.Split('.');

                //validamos que exista la carpeta
                if (!Directory.Exists(Server.MapPath(@"Aplicacion/" + conf.alertas + @"/" + claveTxt.Value.Trim())))
                {
                    //si no existe la creamos
                    Directory.CreateDirectory(Server.MapPath(@"Aplicacion/" + conf.alertas + @"/" + claveTxt.Value.Trim()));
                }

                //verificamos si existe el tipo de alerta
                if (!Directory.Exists(Server.MapPath(@"Aplicacion/" + conf.alertas + @"/" + claveTxt.Value.Trim() + "/" + tipoDdl.SelectedValue)))
                {
                    //si no existe la creamos
                    Directory.CreateDirectory(Server.MapPath(@"Aplicacion/" + conf.alertas + @"/" + claveTxt.Value.Trim() + "/" + tipoDdl.SelectedValue));
                }

                //verificamos si ya se cargó el archivo
                if (!File.Exists(Server.MapPath(@"Aplicacion/" + conf.alertas + @"/" + claveTxt.Value.Trim() + "/" + tipoDdl.SelectedValue + "/" + archivoFU.FileName.Replace(ext[ext.Length - 1], "pdf"))))
                {
                    //guardamos el archivo
                    archivoFU.SaveAs(Server.MapPath(@"Aplicacion/" + conf.alertas + @"/" + claveTxt.Value.Trim() + "/" + tipoDdl.SelectedValue + "/" + archivoFU.FileName));

                    Workbook workbook = new Workbook();
                    workbook.LoadFromFile(Server.MapPath(@"Aplicacion/" + conf.alertas + @"/" +  claveTxt.Value.Trim() + "/" + tipoDdl.SelectedValue + "/" + 
                        archivoFU.FileName), ExcelVersion.Version2013);
                    workbook.SaveToFile(Server.MapPath(@"Aplicacion/" + conf.alertas + @"/" +  claveTxt.Value.Trim() + "/" + tipoDdl.SelectedValue + "/" +
                        archivoFU.FileName.Replace(ext[ext.Length - 1], "pdf")));

                    //eliminamos el excel
                    File.Delete(Server.MapPath(@"Aplicacion/" + conf.alertas + @"/" +  claveTxt.Value.Trim() + "/" + tipoDdl.SelectedValue + "/" + archivoFU.FileName));
                }
                else
                {
                    //mostramos mensaje
                    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Guardar", "alert('El archivo ya fue cargado, favor de rectificar')", true);
                }

                limpiar();

                //mostramos mensaje
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Guardar", "alert('Archivo cargado correctamente')", true);
            }
            else
            {
                //mostramos mensaje
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Guardar", "alert('El numero de parte no existe, favor de rectificar')", true);

                claveTxt.Focus();
            }
        }
        catch (Exception ex)
        {
            //mostramos mensaje
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Guardar", "alert('" + ex.Message + "')", true);
        }

    }

    //metodo para limpiar campos
    internal void limpiar()
    {
        claveTxt.Value = string.Empty;
        tipoDdl.SelectedIndex = 0;
    }
}