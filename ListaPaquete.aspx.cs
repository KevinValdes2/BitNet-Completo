using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Aplicacion_ListaPaquete : System.Web.UI.Page
{
    Linea ln;
    WorkLists wl;
    Kits kit;
    LogKit lKit;
    Producto prd;
    WorkListDet wlDet;

    protected void Page_Load(object sender, EventArgs e)
    {
        ln = new Linea();
        wl = new WorkLists();
        kit = new Kits();
        lKit = new LogKit();
        prd = new Producto();
        wlDet = new WorkListDet();

        if (!IsPostBack)
        {
            if (Request.QueryString["id"] != "" && Request.QueryString["id"] != null)
            {
                //buscamos los datos de la worklist
                wl.id = long.Parse(Request.QueryString["id"]);
                wl.obtenerWl();
                hfWL.Value = wl.id.ToString();

                //obtenemos los datos del producto
                prd.clave = wl.worklist;
                prd.claveCliente = wl.rfid;
                prd.claveProducto();

                //llenamos la lista de los kit
                kit.idProducto = prd.id;
                hdfProducto.Value = prd.id.ToString();
                lvPaquete.DataSource = kit.kit();
                lvPaquete.DataBind();
            }
        }
    }

    protected void Timer1_Tick(object sender, EventArgs e)
    {
        //desactivamos el timer de impresion
        Timer1.Enabled = false;

        //validamos si ya se terminó de imprimir todas las etiquetas de los kit
        kit.idProducto = long.Parse(hdfProducto.Value);
        lKit.workList = long.Parse(Request.QueryString["id"]);

        //Revisamos si aún hay pendientes por imprimir
        showModalKit();
    }

    protected void lvPaquete_ItemCommand(object sender, ListViewCommandEventArgs e)
    {
        if (e.CommandName == "imprimir")
        {
            string individual = string.Empty;
            string tiempo = string.Empty;

            //obtenemos los datos de la linea
            ln.id = int.Parse(Request.QueryString["ln"]);
            ln.buscar();

            //obtenemos los datos de la orden
            wl.id = long.Parse(Request.QueryString["id"]);
            wl.obtenerWl();

            //obtenemos los datos del kit
            kit.id = long.Parse(e.CommandArgument.ToString());
            kit.obtenerKit();

            //acomodamos el zpl de la etiqueta
            individual = kit.zpl;

            individual = individual.Replace("@Parte", kit.nParte);
            individual = individual.Replace("@CCliente", kit.parteCliente.ToUpper());
            if (DateTime.Now.Day < 10)
            {
                individual = individual.Replace("@DD", "0" + DateTime.Now.Day.ToString());
            }
            else
            {
                individual = individual.Replace("@DD", DateTime.Now.Day.ToString());
            }
            if (DateTime.Now.Month < 10)
            {
                individual = individual.Replace("@MM", "0" + DateTime.Now.Month.ToString());
            }
            else
            {
                individual = individual.Replace("@MM", DateTime.Now.Month.ToString());
            }
            individual = individual.Replace("@YY", DateTime.Now.Year.ToString());
            individual = individual.Replace("@AY", DateTime.Now.Year.ToString().Substring(2));
            //Revisar cuántos se han impreso e imprimir si aún es igual más no mayor
            individual = individual.Replace("^PQ1,0,1,Y", "^PQ" + (kit.cantidad) + ",0,1,Y");

            //imprimimos en la impresora
            RawPrinterHelper.SendStringToPrinter(ln.impresoraSingle, individual);

            //insertamos en la tabla de log
            lKit.workList = long.Parse(Request.QueryString["id"]);
            lKit.nparte = kit.nParte;
            lKit.claveCliente = kit.parteCliente;
            lKit.usuario = int.Parse(Request.Cookies["app"]["id"]);
            lKit.nombreUsuario = Request.Cookies["app"]["usuario"];
            lKit.linea = int.Parse(Request.QueryString["ln"]);
            lKit.tipo = "Impresion";
            lKit.imprimir = "NO";
            lKit.serie = 0;
            //Revisamos si existe
            //if (!lKit.existe())
            //{
            //Si no existe Generamos el Log
            lKit.impresas = 1 + lKit.totalImpresionesKitWorkListAndNParte();
            lKit.cantImpresa = kit.cantidad + lKit.totalCantImpresionesKitWorkListAndNParte();

            for (int i = 1; i <= kit.cantidad; i++)
            {
                lKit.insertar();
            }

            //}
            //else
            //{
            //    lKit.actualizarImpresas();
            //}

            //mostramos el modal de impresion
            ScriptManager.RegisterStartupScript(Page, GetType(), "paquete", "$('#modalImprimir').modal('show');", true);


            //generamos intervalo para mostrar leyenda de impresión
            Timer1.Interval = (int)ln.segundos * 1000;
            //activamos el timer
            Timer1.Enabled = true;
        }
    }

    private void showModalKit()
    {
        //Obtenemos la cantidad total de componentes que componen el Kit
        
        wlDet.idWl = long.Parse(Request.QueryString["id"]);
        int bolsas = wlDet.totalPiezaUsuario();
        bolsas = bolsas + 1;

        int qtyOnKit = kit.etiquetasKit();
        int qtyWImpresos = lKit.totalCantImpresionesKitWorkList();
        int qtyWLeidos = lKit.totalLeidasKitWorkList();
        int vcsImpreso = lKit.vcsImpresaKitWorkList();
        int qtyTotalOnKit = (vcsImpreso * qtyOnKit);
        if (qtyTotalOnKit >= qtyWLeidos)
        {
            if (qtyTotalOnKit.Equals(qtyWImpresos))
            { 
                //cerramos el modal padre
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "cerrar", "parent.location.href='Principal.aspx?ln=" + Request.QueryString["ln"] + "&id=" + Request.QueryString["id"] + "';", true);
                return;
            }
            else
            {
                if (qtyWImpresos >= qtyTotalOnKit)
                {
                    //cerramos el modal padre
                    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "cerrar", "parent.location.href='Principal.aspx?ln=" + Request.QueryString["ln"] + "&id=" + Request.QueryString["id"] + "';", true);
                    return;
                }
                else
                {
                    if (!qtyWImpresos.Equals(bolsas * qtyOnKit))
                    {
                        //recargamos la pagina
                        Response.Redirect("ListaPaquete.aspx?id=" + Request.QueryString["id"] + "&ln=" + Request.QueryString["ln"]);
                        return;
                    }
                }
            }
        }
        //cerramos el modal padre
        ScriptManager.RegisterStartupScript(Page, Page.GetType(), "cerrar", "parent.location.href='Principal.aspx?ln=" + Request.QueryString["ln"] + "&id=" + Request.QueryString["id"] + "';", true);
    }

    internal bool activo(int cantidad, int Total, int impresos, string nParte)
    {
        if ((Total/cantidad) > (impresos/cantidad))
        {
            lKit.workList = long.Parse(hfWL.Value);
            lKit.nparte = nParte;
            if ((impresos/cantidad) > (lKit.totalImpresionesLeidasKitWorkListAndNParte()/cantidad))
                return false;
            else
                return true;
        }
        else
        {
            return false;
        }
    }

    internal int totalOrden(int cantidad)
    {
        //buscamos la cantidad de la orden
        wl.id = long.Parse(Request.QueryString["id"]);
        wl.obtenerWl();

        return wl.cantidad * cantidad;
    }

    internal int totalImpresas(int wld, string snpart)
    {
        return lKit.kitCantidadImpresoNParte(wld, snpart);
    }
}