using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Data;
using System.Data.SqlClient;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Net.Mail;
public partial class TicketsMtto : System.Web.UI.Page
{ string Folio;
    protected void Page_Load(object sender, EventArgs e)
    {
        LlenaFolio();

        if (!IsPostBack)
        {

            LlenaFolio();


        }
    }
    public void LimpiarCampos()
    {
        txtnombre.Text = "";
        txtapellido.Text = "";
        cmbDep.SelectedIndex = 0;
        txttelefono.Text = "";
        txtcorreo.Text = "";
        cmbCategorias.SelectedIndex = 0;
        txtdesc.Text = "";

    }
    protected void btnenviar_Click(object sender, EventArgs e)
    {
        if (txtcorreo.Text == "" || txtcorreo.Text.Contains("@VOSS,NET") || txtcorreo.Text.Contains("@gmail") || txtcorreo.Text.Contains("@hotmail.com") || txtcorreo.Text.Contains("@live.com") || txtcorreo.Text.Contains("@outlook.com") || txtcorreo.Text.Contains("@yahoo.com"))
        {
            ScriptManager.RegisterStartupScript(this, typeof(Page), "alerta", "alert('Correo Inválido!... Favor de Verificar!');", true);
        }

        else
        {
            guardar();
            EnviaCorreo();
            LimpiarCampos();
            LlenaFolio();
            //Response.Redirect("Tickets.aspx");
        }

        ScriptManager.RegisterStartupScript(this, typeof(Page), "alerta", "alert('Solicitud Enviada Correctamente');", true);
    }

    public void LlenaFolio()
    {
        try
        {
            SqlConnection conexion = new SqlConnection(ConfigurationManager.ConnectionStrings["con"].ToString());
            string textocmand = "LlenaFolioTicketsMtto";
            SqlCommand comando = new SqlCommand(textocmand, conexion);
            comando.CommandTimeout = 0;
            SqlDataAdapter ad = new SqlDataAdapter();
            ad.SelectCommand = comando;
            DataSet ds = new DataSet();
            conexion.Open();

            ad.Fill(ds, "Tabla");


            if (ds.Tables[0].Rows.Count > 0)
            {
                Folio = ds.Tables[0].Rows[0][0].ToString();
                lblFolio.Text = Folio;
            }


            conexion.Close();
            conexion.Dispose();
        }
        catch (Exception ver_error) { ver_error.ToString(); }
    }

    public void guardar()
    {
        try
        {
            //insertamos en la tabla del loginHuella la estacion
            using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["con"].ConnectionString))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("INSERT INTO ServiceDeskMtto(Folio,Nombre, Apellido, Departamento, Telefono, Correo, Categoria, Descripcion, Estatus,FechaInicio,Enviado) VALUES(@Folio,@nom, @ape, @dep, @tel, @correo, @cat, @desc, 'Recibido', GETDATE(),0)", conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@Folio", lblFolio.Text));
                    cmd.Parameters.Add(new SqlParameter("@nom", txtnombre.Text));
                    cmd.Parameters.Add(new SqlParameter("@ape", txtapellido.Text));
                    cmd.Parameters.Add(new SqlParameter("@dep", cmbDep.SelectedItem.Text));
                    cmd.Parameters.Add(new SqlParameter("@tel", txttelefono.Text));
                    cmd.Parameters.Add(new SqlParameter("@correo", txtcorreo.Text.Replace("@voss.net", "").Replace("@voss,net", "").Trim() + lblcorreo.Text));
                    cmd.Parameters.Add(new SqlParameter("@cat", cmbCategorias.SelectedItem.Text));
                    cmd.Parameters.Add(new SqlParameter("@desc", txtdesc.Text));


                    int fila = cmd.ExecuteNonQuery();

                }
            }

        }
        catch (Exception ex)
        {

            throw (ex);

        }
    }

    public void EnviaCorreo()
    {
        //buscamos los datos de la configuracion
        Sistema conf = new Sistema();

        conf.buscar();
        //variables a utilizar
        string credencialsmtp = conf.smtp;
        string credencialcorreo = conf.correoSmtp;
        string credencialpassword = conf.passSmtp;

        SmtpClient smtp = new SmtpClient();

        // ARCHIVO ADJUNTO //


        //////
        //agregamos los datos para el envio de correos
        try
        {
            using (MailMessage correo = new MailMessage())
            {
                correo.From = new MailAddress("Facilities-VAM-Ticket@voss.net");
                correo.To.Clear();
                //correo.To.Add("omar.morales@voss.net");
                correo.To.Add(txtcorreo.Text.Replace("@voss.net", "").Replace("@voss,net", "").Trim() + lblcorreo.Text);
                correo.CC.Add("raul-armando.calvillo@voss.net" + ", " + "enrique.mendoza@voss.net");
                //correo.CC.Add("omar.morales@voss.net");
                correo.Subject = "Nueva Solicitud de Servicio, Folio:" + lblFolio.Text;

                if (FileUpload1.HasFile)
                {
                    String MyFile = System.IO.Path.GetFileName(FileUpload1.PostedFile.FileName);
                    correo.Attachments.Add(new Attachment(FileUpload1.PostedFile.InputStream, MyFile));

                }

                if (FileUpload2.HasFile)
                {
                    String MyFile2 = System.IO.Path.GetFileName(FileUpload2.PostedFile.FileName);
                    correo.Attachments.Add(new Attachment(FileUpload2.PostedFile.InputStream, MyFile2));

                }

                correo.Body =
                    txtnombre.Text + " " + txtapellido.Text + " " + "Su ticket ha sido creado con el Folio:" + " " + "<b>" + lblFolio.Text + "</b>"
                    + "<br>" + "<i>" + "Personal de Facilities se pondrá en contacto con usted para revisar las actividades pertinentes " + " </i>"
                    + "<br>"
                    + "<br>" + "<b>" + "Detalles de su Solicitud" + "</b>"
                    + "<br>" + "<b>" + "Departamento: " + "</b>" + cmbDep.SelectedItem.Text
                    + "<br>" + "<b>" + "Categoria: " + "</b>" + cmbCategorias.SelectedItem.Text
                    + "<br>" + "<b>" + "Descripcion: " + "</b>" + txtdesc.Text
                    + "<br>"
                    + "<br>" + "<b>" + "Gracias por usar el servicio de Tickets para servicios de Facilities" + "</b>"
                    ;


                //"Departamento: " + cmbDep.SelectedItem.Text + "<br /> " +
                //"Categoria: " + cmbCategorias.SelectedItem.Text + "<br/>  Descripcion: " + txtdesc.Text ;
                correo.IsBodyHtml = true;
                correo.Priority = MailPriority.Normal;

                //llenamos los datos para el smtp
                smtp.Host = credencialsmtp;
                smtp.Port = 25;
                smtp.EnableSsl = false;
                smtp.Send(correo);

            }
        }
        catch (Exception ex)
        {

        }
    }
}