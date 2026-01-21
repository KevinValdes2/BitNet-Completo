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
using System.Drawing;
using System.Web.UI.HtmlControls;

public partial class RpteTicketsMtto : System.Web.UI.Page
{
    public static string Folio { get; set; }

    protected void Page_Load(object sender, EventArgs e)
    {


        //String Usuario = Request.QueryString["Valor"];
        //if (Usuario == "Administrador")
        //{
        //    txtFc.Visible = true;
        //    cmbAsignar.Visible = true;
        //    Label122.Visible = true;
        //    Label13.Visible = true;
        //    Asignar.Visible = true;
        //}


        LlenarGrid();
    }
    protected void Page_PreInit(object sender, EventArgs e) /*BOTON PARA GUARDAR*/

    {
        this.Actualizar.ServerClick += ACTUALIZAR;
        this.Nuevo.ServerClick += NUEVO;
        this.Asignar.ServerClick += ASIGNAR;
        this.Compras.ServerClick += COMPRAS;
    }
    protected void ACTUALIZAR(object sender, EventArgs e) /*BOTON PARA AGREGAR*/
    {
        ActualizaEstatus();
        LimpiarCampos();
    }
    protected void NUEVO(object sender, EventArgs e) /*BOTON PARA AGREGAR*/

    {
        LimpiarCampos();
    }
    protected void ASIGNAR(object sender, EventArgs e) /*BOTON PARA ASIGNAR*/

    {
        if (cmbAsignar.SelectedIndex == 0)
        {
            ScriptManager.RegisterStartupScript(Page, Page.ClientScript.GetType(), "Alert", "javascript: alert('Favor de seleccionar un Usuario');", true);

        }
        else
        {
            AsignarTickets();
            EnviarCorreoAsignacion();
            LimpiarCampos();

        }
    }

    protected void COMPRAS(object sender, EventArgs e) /*BOTON PARA TICKET COMPRAS*/

    {
        HttpCookie DocInfo = new HttpCookie("DocInfo");
        DocInfo["Nombre"] = txtnombre.Text;
        DocInfo["Departamento"] = cmbdep.SelectedItem.Text = "Mantenimiento";
        DocInfo["Descripcion"] = txtdesc.Text;
        DocInfo["Descripcion2"] = txtdesc.Text;

        DocInfo.Expires = DateTime.Now.AddMinutes(30);
        Response.Cookies.Add(DocInfo);

        Response.Redirect("http://mx01avs0032/ComprasApp/SolicitarCotizacion", false);
    }

    public void AsignarTickets()
    {
        SqlConnection conexion = new SqlConnection(ConfigurationManager.ConnectionStrings["con"].ToString());

        try
        {
            string textocmand = "Exec AsignarTicketsMtto'" + cmbAsignar.SelectedItem.Text + "','" + Folio+ "','" + txtFc.Text + "'";
            SqlCommand comando = new SqlCommand(textocmand, conexion);
            comando.CommandTimeout = 0;
            SqlDataAdapter ad = new SqlDataAdapter();
            ad.SelectCommand = comando;
            DataSet ds = new DataSet();
            conexion.Open();
            ad.Fill(ds, "Tabla");

            ScriptManager.RegisterStartupScript(Page, Page.ClientScript.GetType(), "Alert", "javascript: alert('Ticket Asignado Correctamente');", true);

            LlenarGrid();

            conexion.Close();
            conexion.Dispose();

        }
        catch (Exception ver_mierror)
        {
            ver_mierror.ToString();
            conexion.Close();
            conexion.Dispose();
        }
    }
    public void EnviarCorreoAsignacion()
    {
        //buscamos los datos de la configuracion
        Sistema conf = new Sistema();

        conf.buscar();
        //variables a utilizar
        string credencialsmtp = conf.smtp;
        string credencialcorreo = conf.correoSmtp;
        string credencialpassword = conf.passSmtp;
        SmtpClient smtp = new SmtpClient();

        //agregamos los datos para el envio de correos
        try
        {
            using (MailMessage correo = new MailMessage())
            {
                //IT-ServiceDesk-MX@voss.net
                correo.From = new MailAddress("Facilities - ServiceDesk - MX@voss.net");
                correo.To.Clear();
                correo.To.Add(cmbAsignar.SelectedValue);
                
                correo.Subject = "Se te ha asignado el Ticket con Folio " + Folio;
                correo.Body =  "<b>" + "Detalles de Ticket, Folio: " + Folio + "</b>"
                    + "<br>" + "<b>" + "Usuario: " + "</b>" + txtnombre.Text
                    + "<br>" + "<b>" + "Departamento: " + "</b>" + cmbdep.SelectedItem.Text
                    + "<br>" + "<b>" + "Categoria: " + "</b>" + cmbcat.SelectedItem.Text
                    + "<br>" + "<b>" + "Descripcion: " + "</b>" + txtdesc.Text;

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


    public void ActualizaEstatus()
    {
        SqlConnection conexion = new SqlConnection(ConfigurationManager.ConnectionStrings["con"].ToString());

        try
        {
            string textocmand = "Exec ActEstatusTicketsMtto'" + cmbestatus.SelectedItem.Text + "','" + Folio + "'";
            SqlCommand comando = new SqlCommand(textocmand, conexion);
            comando.CommandTimeout = 0;
            SqlDataAdapter ad = new SqlDataAdapter();
            ad.SelectCommand = comando;
            DataSet ds = new DataSet();
            conexion.Open();
            ad.Fill(ds, "Tabla");


            EnviaCorreo();
            ScriptManager.RegisterStartupScript(Page, Page.ClientScript.GetType(), "Alert", "javascript: alert('Estatus Actualizado Correctamente');", true);

            LlenarGrid();

            conexion.Close();
            conexion.Dispose();
        }
         
        catch (Exception ver_mierror) { ver_mierror.ToString(); }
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


        //agregamos los datos para el envio de correos
        try
        {
            using (MailMessage correo = new MailMessage())
            {
                //IT-ServiceDesk-MX@voss.net
                correo.From = new MailAddress("Facilities - ServiceDesk - MX@voss.net");
                correo.To.Clear();
                correo.To.Add(txtCorreo.Text.Trim());
                correo.Subject = "Estatus de solicitud con Folio " + Folio;
                correo.Body = "Actualización de su Solicitud con Folio: " + "<b>" + Folio + "</b>"
                    + "<br>" + "Estatus actual: " + "<b>" + cmbestatus.SelectedItem.Text + "</b>";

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
    public void ConsultaVencidos()
    {
    }
    public void LimpiarCampos()
    {
        Folio = "";
        txtnombre.Text = "";
        txtapellido.Text = "";
        cmbdep.SelectedIndex = 0;
        txttelefono.Text = "";
        txtCorreo.Text = "";
        cmbcat.SelectedIndex = 0;
        txtdesc.Text = "";
        cmbestatus.SelectedIndex = 0;
        cmbAsignar.SelectedIndex = 0;
        txtFc.Text = "";
    }
    public void LlenarGrid()
    {
        try
        {
            SqlConnection conexion = new SqlConnection(ConfigurationManager.ConnectionStrings["con"].ToString());
            string textocmand = "Exec RpteTicketsMtto";
            SqlCommand comando = new SqlCommand(textocmand, conexion);
            comando.CommandTimeout = 0;
            SqlDataAdapter ad = new SqlDataAdapter();
            ad.SelectCommand = comando;
            DataSet ds = new DataSet();
            conexion.Open();

            ad.Fill(ds, "Tabla");
            if (ds.Tables[0].Rows.Count > 0)
            {

                GridView1.DataSource = ds;
                GridView1.DataBind();
                Grv_general_databound();
            }
            conexion.Close();
            conexion.Dispose();
        }
        catch (Exception e) { e.ToString(); }

    }
    public void Grv_general_databound()
    {


        foreach (GridViewRow CAT in GridView1.Rows)
        {
            Label IDEstatus = (Label)CAT.Cells[1].FindControl("Label9");
            Label Nombre = (Label)CAT.Cells[2].FindControl("Label2");
            Label Apellido = (Label)CAT.Cells[3].FindControl("Label1");
            Label Depa = (Label)CAT.Cells[4].FindControl("Label3");
            Label Telefono = (Label)CAT.Cells[5].FindControl("Label4");
            Label Correo = (Label)CAT.Cells[6].FindControl("Label5");
            Label Categoria = (Label)CAT.Cells[7].FindControl("Label6");
            Label Desc = (Label)CAT.Cells[8].FindControl("Label7");
            Label Estatus = (Label)CAT.Cells[9].FindControl("Label8");

            try
            {
                if (Estatus.Text == "Recibido")
                {
                    CAT.Cells[10].BackColor = Color.Blue;
                    CAT.Cells[10].ForeColor = Color.White;

                }

                if (Estatus.Text == "En Proceso")
                {
                    CAT.Cells[10].BackColor = Color.Yellow;
                    CAT.Cells[10].ForeColor = Color.Black;
                }

                if (Estatus.Text == "Cerrado")
                {
                    CAT.Cells[10].BackColor = Color.LightGreen;
                    CAT.Cells[10].ForeColor = Color.Black;
                }

                if (Estatus.Text == "Fuera de Tiempo")
                {
                    CAT.Cells[10].BackColor = Color.Orange;
                    CAT.Cells[10].ForeColor = Color.Black;
                }

                if (Estatus.Text == "Vencido")
                {
                    CAT.Cells[10].BackColor = Color.Red;
                    CAT.Cells[10].ForeColor = Color.White;

                }
            }
            catch (Exception a)
            {

            }
        }
    }
    protected void GridView1_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            int rowIndex = Convert.ToInt32(e.CommandArgument);  //DATO IMPORTANTE PARA TABLA//
            GridViewRow CAT = GridView1.Rows[rowIndex];         //DATO IMPORTANTE PARA TABLA// 
            ImageButton Editar = (ImageButton)CAT.Cells[0].FindControl("ImageButton2");
            LinkButton id = (LinkButton)CAT.Cells[0].FindControl("Linkbutton1");

            if (e.CommandName == "Editar")
            {

                Label Foli = (Label)CAT.Cells[0].FindControl("Label13");
                Label Nombre = (Label)CAT.Cells[0].FindControl("Label2");
                Label Apellido = (Label)CAT.Cells[0].FindControl("Label1");
                Label Depa = (Label)CAT.Cells[0].FindControl("Label3");
                Label Telefono = (Label)CAT.Cells[0].FindControl("Label4");
                Label Correo = (Label)CAT.Cells[0].FindControl("Label5");
                Label Categoria = (Label)CAT.Cells[0].FindControl("Label6");
                Label Desc = (Label)CAT.Cells[0].FindControl("Label7");
                Label Estatus = (Label)CAT.Cells[0].FindControl("Label8");
                Label Asignado = (Label)CAT.Cells[0].FindControl("Label12");
                Label FechaC = (Label)CAT.Cells[0].FindControl("Label9");

                Folio = Foli.Text;
                txtnombre.Text = Nombre.Text;
                txtapellido.Text = Apellido.Text;
                cmbdep.SelectedItem.Text = Depa.Text;
                txttelefono.Text = Telefono.Text;
                txtCorreo.Text = Correo.Text;
                cmbcat.SelectedItem.Text = Categoria.Text;
                txtdesc.Text = Desc.Text;
                cmbestatus.SelectedItem.Text = Estatus.Text;
                cmbAsignar.SelectedItem.Text = Asignado.Text;
                DateTime Fecha;
                Fecha = Convert.ToDateTime(FechaC.Text);
                txtFc.Text = Fecha.ToString("yyyy-MM-dd");
            }

        }

        catch (Exception a) { a.ToString(); }
    }
}