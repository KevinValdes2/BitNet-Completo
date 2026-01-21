using System;
using System.Web.UI;

public partial class widgetsProduccion_Kits_widget : System.Web.UI.UserControl
{
    // Instancias para métodos helper del ASPX
    LogKit lkit;
    WorkLists wl;

    protected void Page_Load(object sender, EventArgs e)
    {
        // Inicializar siempre para evitar NullReference en los helpers
        lkit = new LogKit();
        wl = new WorkLists();

        CargarDatosAutomaticamente();
    }

    private void CargarDatosAutomaticamente()
    {
        long idOrden = 0;
        if (Request.QueryString["id"] != null)
        {
            long.TryParse(Request.QueryString["id"], out idOrden);
        }

        if (idOrden > 0)
        {
            wl.id = idOrden;
            wl.obtenerWl();

            Producto prd = new Producto();
            prd.clave = wl.worklist;
            prd.obtenerProducto();

            // Solo mostrar si el producto es un paquete (SI)
            if (prd.paquete == "SI")
            {
                lkit.workList = idOrden;
                lvKit.DataSource = lkit.kitLeidos();
                lvKit.DataBind();
            }
            else
            {
                lvKit.DataSource = null;
                lvKit.DataBind();
            }
        }
        else
        {
            lvKit.DataSource = null;
            lvKit.DataBind();
        }
    }

    // --- Métodos Helper ---

    private long ObtenerIdUrl()
    {
        long id = 0;
        if (Request.QueryString["id"] != null) long.TryParse(Request.QueryString["id"], out id);
        return id;
    }

    protected int cantidadKit(string ccliente)
    {
        long idWl = ObtenerIdUrl();
        WorkLists tmpWl = new WorkLists { id = idWl };
        tmpWl.obtenerWl();

        Producto prd = new Producto { clave = tmpWl.worklist, claveCliente = tmpWl.rfid };
        prd.claveProducto();

        Kits kit = new Kits { nParte = ccliente, idProducto = prd.id };
        kit.cantidadKit();
        return kit.cantidad;
    }

    protected int cantidadTotal(string ccliente)
    {
        long idWl = ObtenerIdUrl();
        WorkLists tmpWl = new WorkLists { id = idWl };
        tmpWl.obtenerWl();

        Producto prd = new Producto { clave = tmpWl.worklist, claveCliente = tmpWl.rfid };
        prd.claveProducto();

        Kits kit = new Kits { nParte = ccliente, idProducto = prd.id };
        kit.cantidadKit();

        return kit.cantidad * tmpWl.cantidad;
    }

    protected int cantidadWl(string clave, string ccliente)
    {
        if (lkit == null) lkit = new LogKit();
        
        lkit.nparte = clave;
        lkit.claveCliente = ccliente;
        lkit.workList = ObtenerIdUrl();
        return lkit.cuantosKitCapturados();
    }

    protected string nombreUsuario(string parte)
    {
        if (lkit == null) lkit = new LogKit();

        lkit.workList = ObtenerIdUrl();
        lkit.nparte = parte;
        
        // Llamada al método nuevo que agregaste a LogKit.cs
        lkit.obtenerUsuario(); 
        
        // Devolvemos la propiedad string 'nombreUsuario', NO el int 'usuario'
        return lkit.nombreUsuario; 
    }

    protected string fechaKit(string parte, string cliente)
    {
        if (lkit == null) lkit = new LogKit();

        lkit.workList = ObtenerIdUrl();
        lkit.nparte = parte;
        lkit.claveCliente = cliente;
        
        // Asumiendo que existe este método en LogKit o similar
        return lkit.ultimaFechaLeido(); 
    }
}