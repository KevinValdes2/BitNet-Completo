using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class CargaPaginas : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }

    protected void Button1_Click(object sender, EventArgs e)
    {
        string path = Server.MapPath("~/");
        string carpeta = "";

        try
        {

            if (RadioButton1.Checked == true)
            {
                carpeta = "App_Code\\";
            }
            if (RadioButton2.Checked == true)
            {
                carpeta = "Archivos\\";
            }
            if (RadioButton3.Checked == true)
            {
                carpeta = "css\\";
            }
            if (RadioButton4.Checked == true)
            {
                carpeta = "datepicker\\";
            }
            if (RadioButton5.Checked == true)
            {
                carpeta = "fonts\\";
            }
            if (RadioButton6.Checked == true)
            {
                carpeta = "HandHeld\\";
            }
            if (RadioButton7.Checked == true)
            {
                carpeta = "images\\";
            }
            if (RadioButton8.Checked == true)
            {
                carpeta = "js\\";
            }
            if (RadioButton9.Checked == true)
            {
                carpeta = "";
            }

            path = path + carpeta;

            if (FileUpload1.HasFile)
            {
                FileUpload1.PostedFile.SaveAs(path + FileUpload1.FileName);
                Response.Write("<script>alert('Archivo cargado correctamente')</script>");
            }
        }
        catch (Exception ex)
        {

            throw(ex);
        }

    }
}