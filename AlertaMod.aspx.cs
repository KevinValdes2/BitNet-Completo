using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class AlertaMod : System.Web.UI.Page
{
    Sistema conf;

    protected void Page_Load(object sender, EventArgs e)
    {
        conf = new Sistema();

        conf.buscar();

        if (!IsPostBack)
        {
            //llenamos el list view
            perfilLv.DataSource = llenarLista();
            perfilLv.DataBind();
        }
    }

    protected void paginado_PreRender(object sender, EventArgs e)
    {
        paginado.PageSize = 10;
        perfilLv.DataBind();
    }

    protected void perfilLv_ItemCommand(object sender, ListViewCommandEventArgs e)
    {
        if (e.CommandName == "eliminar")
        {
            File.Delete(e.CommandArgument.ToString());

            Response.Redirect("AlertaMod.aspx");
        }
    }

    protected void enviarBtn_Click(object sender, EventArgs e)
    {
        perfilLv.DataSource = llenarLista(claveTxt.Text.Trim());
        perfilLv.DataBind();
    }

    //metodo para obtener el nombre del nparte
    internal string parte(string url)
    {
        string[] dato = url.Split('\\');

        return dato[6];
    }

    //mtodo para obtener el tipo de alerta
    internal string tipo(string url)
    {
        string[] dato = url.Split('\\');

        return dato[7];
    }

    //metodo para llenar el listview
    internal List<string> llenarLista()
    {
        List<string> lista = new List<string>();
        string url = string.Empty;

        //validamos si existe la carpeta
        if (Directory.Exists(Server.MapPath(@"Aplicacion/" + conf.alertas)))
        {
            //si existe recorremos todos las subcarpetas
            foreach (string d in Directory.GetDirectories(Server.MapPath(@"Aplicacion/" + conf.alertas)))
            {
                //dentro de las carpetas agregamos el archivo a la lista
                foreach (string f in Directory.GetDirectories(d))
                {
                    foreach (string g in Directory.GetFiles(f))
                    {
                        lista.Add(g);
                    }
                }
            }
        }

        return lista;
    }

    //metodo para buscar en los archivos
    internal List<string> llenarLista(string param)
    {
        List<string> lista = new List<string>();
        string url = string.Empty;

        //validamos si existe la carpeta
        if (Directory.Exists(Server.MapPath(@"Aplicacion/" + conf.alertas)))
        {
            //si existe recorremos todos las subcarpetas
            foreach (string d in Directory.GetDirectories(Server.MapPath(@"Aplicacion/" + conf.alertas)))
            {
                if (d.Contains(param))
                {
                    //dentro de las carpetas agregamos el archivo a la lista
                    foreach (string f in Directory.GetDirectories(d))
                    {
                        foreach (string g in Directory.GetFiles(f))
                        {
                            lista.Add(g);
                        }
                    }
                }
            }
        }

        return lista;
    }

    //metodo para obtener el color de la alerta
    internal string clase(string param)
    {
        string dato = string.Empty;

        if (param == "Interna")
        {
            dato = "label label-danger";
        }
        if (param == "Externa")
        {
            dato = "label label-warning";
        }

        return dato;
    }

    //metodo para obtener el nombre del archivo
    internal string archivo(string param)
    {
        string[] dato = param.Split('\\');

        return dato[dato.Length - 1];
    }

    //metodo para obtener la extension del archivo
    internal string extension(string param)
    {
        string[] dato = param.Split('\\');
        string[] ext = dato[dato.Length - 1].Split('.');
        return ext[ext.Length - 1];

    }
}