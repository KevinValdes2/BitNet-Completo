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


public partial class Tickets : System.Web.UI.Page
{
    string Folio;
    
    protected void Page_Load(object sender, EventArgs e)
    {
        
        try
        {
            Label1.Text = System.Net.Dns.GetHostEntry(Request.UserHostAddress).HostName.Replace(".voss.mx", "");
        }

        catch (Exception)
        {
            //solo para que no de error sino esta registrada la pc en el DNS
           Label1.Text = "PCError";
        }



        LlenaFolio();
        if (!IsPostBack)
        {

            LlenaFolio();
           

        }
    }

    protected void Page_PreInit(object sender, EventArgs e) /*BOTON PARA GUARDAR*/

    {
       
        
    }

   
    public void LlenaFolio()
    {
        try
        {
            SqlConnection conexion = new SqlConnection(ConfigurationManager.ConnectionStrings["conexion"].ToString());
            string textocmand = "LlenaFolioTickets";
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
    public void guardar()
    {
        try
        {
            //insertamos en la tabla del loginHuella la estacion
            using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["conexion"].ConnectionString))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("INSERT INTO ServiceDesk(Nombre, Apellido, Departamento, Telefono, Correo, Categoria, Descripcion, Estatus,FechaInicio,NombrePc) VALUES(@nom, @ape, @dep, @tel, @correo, @cat, @desc, 'Recibido', GETDATE(),@nompc)", conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@nom", txtnombre.Text));
                    cmd.Parameters.Add(new SqlParameter("@ape", txtapellido.Text));
                    cmd.Parameters.Add(new SqlParameter("@dep", cmbDep.SelectedItem.Text));
                    cmd.Parameters.Add(new SqlParameter("@tel", txttelefono.Text));
                    cmd.Parameters.Add(new SqlParameter("@correo", txtcorreo.Text.Replace("@voss.net", "").Replace("@voss,net", "").Trim() + lblcorreo.Text));
                    cmd.Parameters.Add(new SqlParameter("@cat", cmbCategorias.SelectedItem.Text));
                    cmd.Parameters.Add(new SqlParameter("@desc", txtdesc.Text));
                    cmd.Parameters.Add(new SqlParameter("@nompc", Label1.Text));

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
                correo.From = new MailAddress("IT-VAM-Ticket@voss.net");
                correo.To.Clear();
                //correo.To.Add("omar.morales@voss.net");
                correo.To.Add(txtcorreo.Text.Replace("@voss.net", "").Replace("@voss,net", "").Replace("@VOSS.NET", "").Trim() + lblcorreo.Text);
                correo.CC.Add("omar.morales@voss.net" + ", " + "arturo.galindo@voss.net" + ", " + "virginia.saenz@voss.net" + ", " + "jaime.galvan@voss.net" + ", " + "intern.it@voss.net");
                //correo.CC.Add("omar.morales@voss.net");
                correo.Subject = "Nueva Solicitud de Servicio, Folio:" + lblFolio.Text;

                if (FileUpload1.HasFile)
                {
                    String MyFile = System.IO.Path.GetFileName(FileUpload1.PostedFile.FileName);
                    correo.Attachments.Add(new Attachment(FileUpload1.PostedFile.InputStream, MyFile));

                }

                correo.Body =
                    txtnombre.Text + " " + txtapellido.Text + " " + "Se ha creado solicitud con el Folio:" + " " + "<b>" + lblFolio.Text + "</b>"
                    + "<br>" + "<i>" + "Personal de IT dará seguimiento y lo mantendrá informado " + "</i>"
                    + "<br>"
                    + "<br>" + "<b>" + "Detalles de Solicitud" + "</b>"
                    + "<br>" + "<b>" + "Nombre de Equipo: " + "</b>" + Label1.Text
                    + "<br>" + "<b>" + "Departamento: " + "</b>" + cmbDep.SelectedItem.Text
                    + "<br>" + "<b>" + "Categoria: " + "</b>" + cmbCategorias.SelectedItem.Text
                    + "<br>" + "<b>" + "Descripcion: " + "</b>" + txtdesc.Text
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

  



protected void btnenviar_Click(object sender, EventArgs e)
    {
        if ( txtcorreo.Text == "" || txtcorreo.Text.Contains("@VOSS,NET") || txtcorreo.Text.Contains("@gmail.com") || txtcorreo.Text.Contains("@hotmail.com") || txtcorreo.Text.Contains("@live.com") || txtcorreo.Text.Contains("@outlook.com") || txtcorreo.Text.Contains("@yahoo.com"))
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

    protected void txtcorreo_TextChanged(object sender, EventArgs e)
    {
        
    }
}