using System;
using System.Collections.Generic;
using System.Data;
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


                lKit.workList = long.Parse(Request.QueryString["id"]);
                //Revisamos si aún hay pendientes por imprimir
                showModalKit(1);

                lblAux.Text = "No";
                txtParte.Focus();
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

    private void showModalKit(int aux = 0)
    {
        // 1) Parse seguro de id (long)
        string idStr = Request.QueryString["id"];
        long id;
        if (!long.TryParse(idStr, out id))
        {
            // Mostrar un alert con el valor inválido
            string scriptId = "alert('Id inválido: " + idStr.Replace("'", "\\'") + "');";
            ScriptManager.RegisterStartupScript(
                Page,
                this.GetType(),
                "invalidId",
                scriptId,
                true
            );
            return;
        }

        // 2) Parse seguro de ln (int), asignamos 0 si no viene o no es numérico
        string lnStr = Request.QueryString["ln"];
        int ln;
        if (!int.TryParse(lnStr, out ln))
        {
            ln = 0;
        }

        // 3) Asignamos wl.id y cargamos datos
        wl.id = id;
        wl.obtenerWl();

        // 4) Obtenemos total de piezas + 1
        wlDet.idWl = id;
        lKit.workList = id;
        int bolsas = wlDet.totalPiezaUsuario();
        bolsas = bolsas + 1;

        // 5) lógica de negocio
        int qtyOnKit     = kit.etiquetasKit();
        int qtyWImpresos = lKit.totalCantImpresionesKitWorkList();
        int qtyWLeidos   = lKit.totalLeidasKitWorkList();
        int qtyTotalOnKit = (int)(wl.cantidad * qtyOnKit);

        // 6) Condiciones para mostrar o cerrar modales / redirecciones
        if (qtyTotalOnKit == qtyWImpresos)
        {
            ScriptManager.RegisterStartupScript(
                Page,
                this.GetType(),
                "message",
                "$('#modalMensaje').modal('show');",
                true
            );
            return;
        }

        if (qtyTotalOnKit >= qtyWLeidos)
        {
            if (qtyTotalOnKit == qtyWImpresos)
            {
                if (aux == 1)
                {
                    string target = "Principal.aspx?ln=" + ln + "&id=" + id;
                    ScriptManager.RegisterStartupScript(
                        Page,
                        this.GetType(),
                        "cerrar",
                        "parent.location.href='" + target + "';",
                        true
                    );
                    return;
                }
                else
                {
                    ScriptManager.RegisterStartupScript(
                        Page,
                        this.GetType(),
                        "message",
                        "$('#modalMensaje').modal('show');",
                        true
                    );
                    return;
                }
            }
            else
            {
                if (aux == 1)
                {
                    return;
                }
                else
                {
                    string listUrl = "ListaPaquete.aspx?id=" + id + "&ln=" + ln;
                    Response.Redirect(listUrl, false);
                    return;
                }
            }
        }
        else
        {
            ScriptManager.RegisterStartupScript(
                Page,
                this.GetType(),
                "message",
                "$('#modalMensaje').modal('show');",
                true
            );
            return;
        }

        // Por defecto, cerrar modal padre y volver a Principal.aspx
        string finalUrl = "Principal.aspx?ln=" + ln + "&id=" + id;
        ScriptManager.RegisterStartupScript(
            Page,
            this.GetType(),
            "cerrar",
            "parent.location.href='" + finalUrl + "';",
            true
        );
    }

    internal bool activo(int cantidad, int Total, int impresos, string nParte)
    {
        if (impresos < Total)
            return true;
        else
            return false;
        //Cambios 08/10/2021
        //if ((Total/cantidad) > (impresos/cantidad))
        //{
        //    lKit.workList = long.Parse(hfWL.Value);
        //    lKit.nparte = nParte;
        //    if ((impresos/cantidad) > (lKit.totalImpresionesLeidasKitWorkListAndNParte()/cantidad))
        //        return false;
        //    else
        //        return true;
        //}
        //else
        //{
        //    return false;
        //}
    }

    internal int totalOrden(int cantidad)
    {
        //buscamos la cantidad de la orden
        wl.id = long.Parse(Request.QueryString["id"]);
        wl.obtenerWl();

        return wl.cantidad * cantidad;
    }

    internal int totalImpresas(long wld, string snpart)
    {
        return lKit.kitCantidadImpresoNParte(wld, snpart);
    }


    protected void txtParte_TextChanged(object sender, EventArgs e)
    {
        if (lblAux.Text.Equals("No"))
        {
            TextBox1.Focus();
            string individual = string.Empty;
            string tiempo = string.Empty;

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
            DataTable dt = kit.kit();

            //obtenemos los datos de la linea
            ln.id = int.Parse(Request.QueryString["ln"]);
            ln.buscar();

            //obtenemos los datos de la orden
            wl.id = long.Parse(Request.QueryString["id"]);
            wl.obtenerWl();

            //obtenemos los datos del kit
            kit.parteCliente = txtParte.Text.Trim();
            kit.obtenerKitByParteCliente();

            bool imprimir = false;

            foreach (DataRow dr in dt.Rows)
            {
                if (dr["parteCliente"].Equals(kit.parteCliente))
                    if (activo(int.Parse(dr["cantidad"].ToString()), totalOrden(int.Parse(dr["cantidad"].ToString())), totalImpresas(wl.id, dr["parteVoss"].ToString()), dr["parteVoss"].ToString()))
                    {
                        lblAux.Text = "Yes";
                        imprimir = true;
                        UpdatePanel1.Update();
                    }
                    else
                    {
                        //mostramos el modal de Mensaje
                        ScriptManager.RegisterStartupScript(Page, GetType(), "message", "$('#modalMensaje2').modal('show');", true);
                        return;
                    }
            }

            if (imprimir)
            {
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
                //individual = individual.Replace("^PQ1,0,1,Y", "^PQ" + (kit.cantidad) + ",0,1,Y");
                individual = individual.Replace("^PQ1,0,1,Y", "^PQ" + (1) + ",0,1,Y");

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
                lKit.cantImpresa = 1 + lKit.totalCantImpresionesKitWorkListAndNParte();//kit.cantidad + lKit.totalCantImpresionesKitWorkListAndNParte();

                //for (int i = 1; i <= kit.cantidad; i++)
                //{
                lKit.insertar();
                //}

                //mostramos el modal de impresion
                ScriptManager.RegisterStartupScript(Page, GetType(), "paquete", "$('#modalImprimir').modal('show');", true);

                //generamos intervalo para mostrar leyenda de impresión
                Timer1.Interval = (int)ln.segundos * 1000;
                //activamos el timer
                Timer1.Enabled = true;
            }
            else
            {
                //mostramos el modal de Mensaje
                ScriptManager.RegisterStartupScript(Page, GetType(), "message", "$('#modalMensaje3').modal('show');", true);
                return;
            }
            txtParte.Text = string.Empty;
        }
    }

    protected void btnAceptar_Click(object sender, EventArgs e)
    {
        //cerramos el modal padre
        ScriptManager.RegisterStartupScript(Page, Page.GetType(), "cerrar", "parent.location.href='Principal.aspx?ln=" + Request.QueryString["ln"] + "';", true);
    }

    protected void btnAceptar2_Click(object sender, EventArgs e)
    {
        ScriptManager.RegisterStartupScript(Page, GetType(), "message", "$('#modalMensaje2').modal('hide');", true);
        //recargamos la pagina
        Response.Redirect("ListaPaquete.aspx?id=" + Request.QueryString["id"] + "&ln=" + Request.QueryString["ln"]);
    }

    protected void btnAceptar2_Click1(object sender, EventArgs e)
    {
        ScriptManager.RegisterStartupScript(Page, GetType(), "message", "$('#modalMensaje3').modal('hide');", true);
        //recargamos la pagina
        Response.Redirect("ListaPaquete.aspx?id=" + Request.QueryString["id"] + "&ln=" + Request.QueryString["ln"]);
    }
}