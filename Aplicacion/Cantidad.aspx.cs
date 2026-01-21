using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Aplicacion_Cantidad : System.Web.UI.Page
{
    Producto prd;
    WorkLists wl;
    Linea linea;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Request.Cookies["app"] == null)
        {
            Response.Redirect("Login.aspx?ln=" + Request.QueryString["ln"]);
        }

        prd = new Producto();
        wl = new WorkLists();
        
        if (!IsPostBack)
        {
            //quitamos el autocompletado
            this.Form.Attributes.Add("autocomplete", "off");
            txtCantidad.Focus();
        }
    }

    protected void txtCantidad_TextChanged(object sender, EventArgs e)
    {
        if (IsValid)
        {
            //tomamos los datos necesarios
            wl.id = long.Parse(Request.QueryString["id"]);
            wl.cantidad = int.Parse(txtCantidad.Text.Trim());
            //actualizamos la cantidad
            wl.modificarCantidad();

            redireccionar();

            ////verificamos si la orden es reabierta
            //if (Request.QueryString["ret"] != null) {
            //    //actualizamos la cantidad
            //    wl.modificarCantidad();
            //    //vamos a la pantalla fixure
            //    Response.Redirect("Fixure.aspx?id=" + Request.QueryString["id"] + "&ret=" + Request.QueryString["ret"] + "&ln=" + Request.QueryString["ln"]);
            //}
            //else {
            //    //actualizamos la cantidad
            //    wl.modificarCantidad();
            //    //vamos a la pantalla fixure
            //    Response.Redirect("Fixure.aspx?id=" + Request.QueryString["id"] + "&ln=" + Request.QueryString["ln"]);
            //}
        }
    }

    protected void CustomValidator1_ServerValidate(object source, ServerValidateEventArgs args)
    {
        //tomamos los datos necesarios
        wl.id = long.Parse(Request.QueryString["id"]);
        wl.cantidad = int.Parse(txtCantidad.Text.Trim());

        //verificamos si la orden es reabierta
        if (Request.QueryString["ret"] != null)
        {
            //verificamos que la cantidad sea igual a la guardada
            wl.obtenerWl();
            if (wl.cantidad != int.Parse(txtCantidad.Text.Trim()))
            {
                //mostramos el error
                args.IsValid = false;
                //txtCantidad.Focus();
                //mandamos mensaje advertencia
                lblMensaje.Text = "La orden tiene la cantidad " + wl.cantidad + ", deseas cambiarla?";
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "aviso", "aviso();", true);
            }
            else
            {
                args.IsValid = true;
            }
        }
        else
        {
            args.IsValid = true;
        }
    }

    protected void btnCancelar_Click(object sender, EventArgs e)
    {
        //regresamos a la pagina principal
        Response.Redirect("Principal.aspx?ln=" + Request.QueryString["ln"]);

    }
    
    protected void btnSI_Click(object sender, EventArgs e)
    {
        //obtenemos los datos
        wl.id = long.Parse(Request.QueryString["id"]);
        wl.cantidad = int.Parse(txtCantidad.Text.Trim());

        //hacemos el update
        wl.modificarCantidad();

        //insertamos el suceso
        wl.obtenerWl();
        Utilerias.insertarSuceso("Calidad", wl.autoriza, int.Parse(Request.QueryString["ln"]), 
            "Cambio de Cantidad en la Orden", Utilerias.turno(), long.Parse(Request.QueryString["id"]), wl.orden, wl.stdPack);

        redireccionar();
        //vamos a la pantalla fixure
        // Response.Redirect("Fixure.aspx?id=" + Request.QueryString["id"] + "&ret=" + Request.QueryString["ret"] + "&ln=" + Request.QueryString["ln"]);
    }

    protected void btnNO_Click(object sender, EventArgs e)
    {
        redireccionar();
        // vamos a la pantalla fixure
        // Response.Redirect("Fixure.aspx?id=" + Request.QueryString["id"] + "&ret=" + Request.QueryString["ret"] + "&ln=" + Request.QueryString["ln"]);
    }

    internal void redireccionar() {
        // Falta ver que hace la fixure para poder omitirla bien
        linea = new Linea();

        // Buscamos en que linea estamos
        linea.id = int.Parse(Request.QueryString["ln"]);
        linea.buscar();

        // Si la orden no fue reabierta
        if (Request.QueryString["ret"] != null) {
            if (linea.anotarFixure) {
                //vamos a la pantalla fixure
                Response.Redirect("Fixure.aspx?id=" + Request.QueryString["id"] + "&ret=" + Request.QueryString["ret"] + "&ln=" + Request.QueryString["ln"]);
            } else {
                // Insertamos el mismo numero de orden en la fixure
                wl.id = long. Parse(Request.QueryString["id"]);
                wl.obtenerWl();

                wl.rfid = wl.worklist;
                wl.modificarRfid();
                if (linea.anotarComponentes) { // Verificamos si anotar componentes esta habilitado
                    //vamos a la pagina para pedir el numero de partes
                    Response.Redirect("ComponenteWl.aspx?id=" + Request.QueryString["id"] + "&ret=" + Request.QueryString["ret"] + "&ln=" + Request.QueryString["ln"]);
                }
                else {
                    // Verificamos si anotar usuarios esta habilitado
                    if (linea.anotarUsuarios) {
                        // Redireccionamos a UsuariosWl.aspx
                        if (Request.QueryString["pqt"] == "si") {
                            Response.Redirect("UsuariosWl.aspx?id=" + Request.QueryString["id"] + "&ret=" + Request.QueryString["ret"] + "&ln=" + Request.QueryString["ln"] + "&pqt=si");
                        }
                        else {
                            Response.Redirect("UsuariosWl.aspx?id=" + Request.QueryString["id"] + "&ret=" + Request.QueryString["ret"] + "&ln=" + Request.QueryString["ln"]);
                        }
                    }
                    else {
                        // Redireccionamos a Alertas.aspx
                        if (linea.alerta) // Si tiene alerta la linea
                            {
                            wl.id = long.Parse(Request.QueryString["id"]);
                            wl.obtenerWl();

                            if (Request.QueryString["pqt"] == "si") {
                                Response.Redirect("Alertas.aspx?id=" + Request.QueryString["id"] + "&ret=" + Request.QueryString["ret"] + "&ln=" + Request.QueryString["ln"] + "&pqt=si&nparte=" + wl.worklist);
                            }
                            else {
                                Response.Redirect("Alertas.aspx?id=" + Request.QueryString["id"] + "&ret=" + Request.QueryString["ret"] + "&ln=" + Request.QueryString["ln"] + "&nparte=" + wl.worklist);
                            }
                        }
                        else // Si no tiene alerta
                        {
                            if (Request.QueryString["pqt"] == "si") {
                                Response.Redirect("Principal.aspx?id=" + Request.QueryString["id"] + "&ret=" + Request.QueryString["ret"] + "&ln=" + Request.QueryString["ln"] + "&pqt=si");
                            }
                            else {
                                Response.Redirect("Principal.aspx?id=" + Request.QueryString["id"] + "&ret=" + Request.QueryString["ret"] + "&ln=" + Request.QueryString["ln"]);
                            }
                        }
                    }
                }
            }
        } // Si si fue reabierta
        else {
            if (linea.anotarFixure) {
                //vamos a la pantalla fixure
                Response.Redirect("Fixure.aspx?id=" + Request.QueryString["id"] + "&ln=" + Request.QueryString["ln"]);
            } else {
                // Insertamos el mismo numero de orden en la fixure
                wl.id = long.Parse(Request.QueryString["id"]);
                wl.obtenerWl();

                wl.rfid = wl.worklist;
                wl.modificarRfid();
                // Verificamos si anotar componentes esta habilitado
                if (linea.anotarComponentes) {
                    //vamos a la pagina para pedir el numero de partes
                    Response.Redirect("ComponenteWl.aspx?id=" + Request.QueryString["id"] + "&ln=" + Request.QueryString["ln"]);
                }
                else {
                    // Verificamos si anotar usuarios esta habilitado
                    if (linea.anotarUsuarios) {
                        // Redireccionamos a UsuariosWl.aspx
                        if (Request.QueryString["pqt"] == "si") {
                            Response.Redirect("UsuariosWl.aspx?id=" + Request.QueryString["id"] + "&ln=" + Request.QueryString["ln"] + "&pqt=si");
                        }
                        else {
                            Response.Redirect("UsuariosWl.aspx?id=" + Request.QueryString["id"] + "&ln=" + Request.QueryString["ln"]);
                        }
                    }
                    else {
                        // Redireccionamos a Alertas.aspx
                        if (linea.alerta) // Si tiene alerta la linea
                            {
                            wl.id = long.Parse(Request.QueryString["id"]);
                            wl.obtenerWl();

                            if (Request.QueryString["pqt"] == "si") {
                                Response.Redirect("Alertas.aspx?id=" + Request.QueryString["id"] + "&ln=" + Request.QueryString["ln"] + "&pqt=si&nparte=" + wl.worklist);
                            }
                            else {
                                Response.Redirect("Alertas.aspx?id=" + Request.QueryString["id"] + "&ln=" + Request.QueryString["ln"] + "&nparte=" + wl.worklist);
                            }
                        }
                        else // Si no tiene alerta
                        {
                            if (Request.QueryString["pqt"] == "si") {
                                Response.Redirect("Principal.aspx?id=" + Request.QueryString["id"] + "&ln=" + Request.QueryString["ln"] + "&pqt=si");
                            }
                            else {
                                Response.Redirect("Principal.aspx?id=" + Request.QueryString["id"] + "&ln=" + Request.QueryString["ln"]);
                            }
                        }
                    }
                }
            }
        }
    }
}