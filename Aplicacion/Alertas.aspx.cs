using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Aplicacion_Alertas : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

        if (!IsPostBack)
        {
            Sistema conf = new Sistema();
            conf.buscar();
            string RutaDoc;
            string ruta = Server.MapPath(conf.alertas + @"/") + Request.QueryString["nparte"] + "/Interna/";
            string[] datos = null;
            List<string> alertas = new List<string>();

            //validamos que exista la carpeta interna
            if (Directory.Exists(ruta))
            {
                //obtenemos los datos de las alertas internas del numero de parte
                datos = Directory.GetFiles(ruta);
                //obtenemos los nombres de los archivos internos
                for (int i = 0; i < datos.Length; i++)
                {
                    alertas.Add(datos[i]);
                }
            }
            //validamos que exista la carpeta externa
            ruta = Server.MapPath(conf.alertas + @"/") + Request.QueryString["nparte"] + "/Externa/";
            if (Directory.Exists(ruta))
            {
                //obtenemos los datos de las alertas externas del numero de parte
                datos = Directory.GetFiles(ruta);
                //obtenemos los nombres de los archivos internos
                for (int i = 0; i < datos.Length; i++)
                {
                    alertas.Add(datos[i]);
                }
            }
            //obtenemos los datos de la linea
            Linea ln = new Linea();
            ln.id = int.Parse(Request.QueryString["ln"]);
            ln.buscar();

            //mostramos el nombre de la estacion en la aplicacion
            lblLinea.Text = ln.linea;


            //validamos si la lista está vacia
            if (alertas.Count > 0)
            {
                //indicamos el intervalo para el timer
                Timer1.Interval = (int)ln.tiempoAlerta * 1000;
                //iniciamos el timer
                Timer1.Enabled = true;
                //validamos en qué indice va, si el querystring es vacio iniciamos en el 0
                int indice = 0;
                if (Request.QueryString["indice"] != null)
                {
                    if (Request.QueryString["indice"] != "Fin")
                    {
                        //validamos si el indice no es mayor al tamaño de la lista
                        if (int.Parse(Request.QueryString["indice"]) < alertas.Count)
                        {
                            indice = int.Parse(Request.QueryString["indice"]);

                            //mostramos el color de la alerta
                            if (alertas[indice].Contains("Interna"))
                            {
                                tipo.Attributes.Add("class", "col-md-12 alert alert-danger");
                            }
                            else
                            {
                                if (alertas[indice].Contains("Externa"))
                                {
                                    tipo.Attributes.Add("class", "col-md-12 alert alert-warning");
                                }
                            }
                            //mostramos el frame con el visor
                            RutaDoc = conf.alertas + alertas[indice].Replace(Server.MapPath(conf.alertas), "");
                            //RutaDoc = "http://201.158.81.17:8181/" + Ruta.Replace(@"C:\inetpub\catedral\", "") + @"\" + Documento;
                            string htm = "<iframe src ='" + RutaDoc + "#zoom=" + ln.zoomAlerta + "' width='100%' height='100vh' ></iframe>";
                            ltHTML.Text = htm.ToString();
                            //guardamos el siguiente indice
                            indiceHdf.Value = (indice + 1).ToString();
                        }
                        else
                        {
                            //mostramos el mensaje de terminado
                            msjHTML.Text = "Estimado usuario " + Request.Cookies["app"]["usuario"] + ": " + ln.mensajeAlerta;
                            mensaje.Visible = true;
                            ltHTML.Visible = false;
                            Timer1.Enabled = false;
                            indiceHdf.Value = "Fin";
                            btnSiguiente.Visible = true;
                        }
                    }
                    else
                    {
                        //mostramos el mensaje de terminado
                        msjHTML.Text = "Estimado usuario " + Request.Cookies["app"]["usuario"] + ": " + ln.mensajeAlerta;
                        mensaje.Visible = true;
                        ltHTML.Visible = false;
                        Timer1.Enabled = false;
                        indiceHdf.Value = "Fin";
                        btnSiguiente.Visible = true;
                    }
                }
                else
                {
                    indice = 0;
                    //mostramos el color de la alerta
                    if (alertas[indice].Contains("Interna"))
                    {
                        tipo.Attributes.Add("class", "col-md-12 alert alert-danger");
                    }
                    else
                    {
                        if (alertas[indice].Contains("Externa"))
                        {
                            tipo.Attributes.Add("class", "col-md-12 alert alert-warning");
                        }
                    }
                    //mostramos el frame con el visor
                    RutaDoc = conf.alertas + alertas[indice].Replace(Server.MapPath(conf.alertas), "");
                    //RutaDoc = "http://201.158.81.17:8181/" + Ruta.Replace(@"C:\inetpub\catedral\", "") + @"\" + Documento;
                    string htm = "<iframe src ='" + RutaDoc + "#zoom=" + ln.zoomAlerta +"' width='100%' height='100vh' ></iframe>";
                    ltHTML.Text = htm.ToString();
                    //guardamos el siguiente indice
                    indiceHdf.Value = (indice + 1).ToString();
                }
            }
            else
            {
                //mostramos el mensaje default
                Timer1.Enabled = false;
                msjHTML.Text = ln.mensajeNoAlerta;
                mensaje.Visible = true;
                indiceHdf.Value = "Fin";
                btnSiguiente.Visible = true;
            }
        }
    }

    protected void Timer1_Tick(object sender, EventArgs e)
    {
        btnSiguiente.Visible = true;

        Timer1.Enabled = false;
    }

    protected void btnSiguiente_Click(object sender, EventArgs e)
    {
        //validamos si ya no hay indice
        if (indiceHdf.Value == "Fin")
        {
            //vamos a la siguiente pantalla
            if (Request.QueryString["ret"] != null)
            {
                if (Request.QueryString["pqt"] == "si")
                {
                    Response.Redirect("Principal.aspx?id=" + Request.QueryString["id"] + "&ret=" + Request.QueryString["ret"] + "&ln=" + Request.QueryString["ln"] + "&pqt=si");
                }
                else
                {
                    Response.Redirect("Principal.aspx?id=" + Request.QueryString["id"] + "&ret=" + Request.QueryString["ret"] + "&ln=" + Request.QueryString["ln"]);
                }
            }
            else
            {
                if (Request.QueryString["pqt"] == "si")
                {
                    Response.Redirect("Principal.aspx?id=" + Request.QueryString["id"] + "&ln=" + Request.QueryString["ln"] + "&pqt=si");
                }
                else
                {
                    Response.Redirect("Principal.aspx?id=" + Request.QueryString["id"] + "&ln=" + Request.QueryString["ln"]);
                }
            }
        }
        else
        {
            //volvemos a cargar la página con el sigiente indice
            if (Request.QueryString["ret"] != null)
            {
                if (Request.QueryString["pqt"] == "si")
                {
                    Response.Redirect("Alertas.aspx?id=" + Request.QueryString["id"] + "&ret=" + Request.QueryString["ret"] + "&ln=" + Request.QueryString["ln"] + "&pqt=si&nparte=" + Request.QueryString["nparte"] + "&indice=" + indiceHdf.Value);
                }
                else
                {
                    Response.Redirect("Alertas.aspx?id=" + Request.QueryString["id"] + "&ret=" + Request.QueryString["ret"] + "&ln=" + Request.QueryString["ln"] + "&nparte=" + Request.QueryString["nparte"] + "&indice=" + indiceHdf.Value);
                }
            }
            else
            {
                if (Request.QueryString["pqt"] == "si")
                {
                    Response.Redirect("Alertas.aspx?id=" + Request.QueryString["id"] + "&ln=" + Request.QueryString["ln"] + "&pqt=si&nparte=" + Request.QueryString["nparte"] + "&indice=" + indiceHdf.Value);
                }
                else
                {
                    Response.Redirect("Alertas.aspx?id=" + Request.QueryString["id"] + "&ln=" + Request.QueryString["ln"] + "&nparte=" + Request.QueryString["nparte"] + "&indice=" + indiceHdf.Value);
                }
            }
        }
    }

    protected void btnCancelar_Click(object sender, EventArgs e)
    {
        //regresamos a la pagina principal
        Response.Redirect("Principal.aspx?ln=" + Request.QueryString["ln"]);
    }
}