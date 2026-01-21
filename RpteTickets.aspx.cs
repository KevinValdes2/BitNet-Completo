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

public partial class RpteTickets : System.Web.UI.Page
{

    public static string Folio { get; set; }
    protected void Page_Load(object sender, EventArgs e)
    {
        String Usuario = Request.QueryString["Valor"];
        if (Usuario == null)
        {
            Response.Redirect("LoginTickets.aspx", false);
        }
        else
        {
            LlenarGrid();
        }
    }

    protected void Page_PreInit(object sender, EventArgs e) /*BOTON PARA GUARDAR*/

    {
        this.Actualizar.ServerClick += ACTUALIZAR;
        this.Nuevo.ServerClick += NUEVO;
       
    }

   protected void ACTUALIZAR(object sender, EventArgs e) /*BOTON PARA AGREGAR*/

    {
        ActualizarEstatus();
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
            LimpiarCampos();

        }
    }

    public void LimpiarCampos()
    {
        Folio = "";
        txtnombre.Text = "";
        txtnombrePC.Text = "";
        cmbdep.SelectedIndex = 0;
        txttelefono.Text = "";
        txtCorreo.Text = "";
        cmbcat.SelectedIndex = 0;
        txtdesc.Text = "";
        cmbestatus.SelectedIndex = 0;
        cmbAsignar.SelectedIndex = 0;
    }
    public void ActualizarEstatus()
    {

        SqlConnection conexion = new SqlConnection(ConfigurationManager.ConnectionStrings["conexion"].ToString());

        try
        {
            string textocmand = "Exec ActEstatusTickets'" + cmbestatus.SelectedItem.Text + "','" + Folio + "','" + cmbAsignar.SelectedItem.Text + "'";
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

    public void AsignarTickets()
    {
        SqlConnection conexion = new SqlConnection(ConfigurationManager.ConnectionStrings["conexion"].ToString());

        try
        {
            string textocmand = "Exec AsignarTickets'" + cmbAsignar.SelectedItem.Text + "','" + Folio + "'";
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
        catch (Exception ver_mierror) { ver_mierror.ToString(); 
            conexion.Close();
            conexion.Dispose();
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


        //agregamos los datos para el envio de correos
        try
        {
            using (MailMessage correo = new MailMessage())
            {
                //IT-ServiceDesk-MX@voss.net
                correo.From = new MailAddress("IT-VAM-Ticket@voss.net");
                correo.To.Clear();
                correo.To.Add(txtCorreo.Text.Trim());
                //correo.CC.Add("correo copia");
                correo.Subject = "Estatus de Solicitud con Folio " + Folio;
                correo.Body = "Actualizacion de estatus, Folio: " + "<b>" + Folio +"</b>"
                    +"<br>" + "Estatus actual de Solicitud:" + "<b>" + cmbestatus.SelectedItem.Text +"</b>"
                    +"<br>" + "Descripción:" + "<b>" + txtdesc.Text + "</b>";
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


    public void LlenarGrid()
    {
        try
        {
            SqlConnection conexion = new SqlConnection(ConfigurationManager.ConnectionStrings["conexion"].ToString());
            string textocmand = "SELECT ID,Nombre +' '+ Apellido as Nombre,NombrePC,Departamento,Telefono,Correo,Categoria,Descripcion,Estatus, convert(varchar(17),FechaInicio,113) as [FechaInicio], convert(varchar(17),FechaFin,113) as [FechaFin],Asignado FROM ServiceDesk where DATEPART(YY,FechaInicio) = DATEPART(yy,getdate()) order by Id desc";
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
                LimpiarCampos();
                Label IDEstatus = (Label)CAT.Cells[0].FindControl("Label9");
                Label Nombre = (Label)CAT.Cells[0].FindControl("Label2");
                Label NombrePC = (Label)CAT.Cells[0].FindControl("Label1");
                Label Depa = (Label)CAT.Cells[0].FindControl("Label3");
                Label Telefono = (Label)CAT.Cells[0].FindControl("Label4");
                Label Correo = (Label)CAT.Cells[0].FindControl("Label5");
                Label Categoria = (Label)CAT.Cells[0].FindControl("Label6");
                Label Desc = (Label)CAT.Cells[0].FindControl("Label7");
                Label Estatus = (Label)CAT.Cells[0].FindControl("Label8");
                Label Asignado = (Label)CAT.Cells[0].FindControl("Label12");

                Folio = IDEstatus.Text;
                txtnombre.Text = Nombre.Text;
                txtnombrePC.Text = NombrePC.Text;
                cmbdep.SelectedItem.Text = Depa.Text;
                txttelefono.Text = Telefono.Text;
                txtCorreo.Text = Correo.Text;
                cmbcat.SelectedItem.Text = Categoria.Text;
                txtdesc.Text = Desc.Text;
                cmbestatus.SelectedItem.Text = Estatus.Text;
                cmbAsignar.SelectedItem.Text = Asignado.Text;



            }

        }

        catch (Exception a) { a.ToString(); }


    }
    public void Grv_general_databound()
    {
        

        foreach (GridViewRow CAT in GridView1.Rows)
        {
            
           

            Label IDEstatus = (Label)CAT.Cells[1].FindControl("Label9");
            Label Nombre = (Label)CAT.Cells[2].FindControl("Label2");
            Label NombrePC = (Label)CAT.Cells[3].FindControl("Label1");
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
                    CAT.Cells[10].BackColor = Color.LightGreen;
                    CAT.Cells[10].ForeColor = Color.Black;
                }

                if (Estatus.Text == "En Proceso")
                {
                    CAT.Cells[10].BackColor = Color.Yellow;
                    CAT.Cells[10].ForeColor = Color.Black;
                }

                if (Estatus.Text == "Cerrado")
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
}



