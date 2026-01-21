using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Aplicacion_Paquete : System.Web.UI.Page
{
    Kits paquete;
    Producto prd;

    //variables
    string hoja;

    protected void Page_Load(object sender, EventArgs e)
    {
        paquete = new Kits();
        prd = new Producto();

        if (!IsPostBack)
        {
            //mostramos los datos del producto
            prd.id = long.Parse(Request.QueryString["idP"]);
            prd.datoProducto();
            lblParte.Text = "Numero de Parte " + prd.clave + " Numero de Cliente " + prd.claveCliente;

            //llenamos el listview
            paquete.idProducto = prd.id;
            paqueteLv.DataSource = paquete.kit();
            paqueteLv.DataBind();

            //llenamos la lista de los archivos disponibles
            string[] files = Directory.GetFiles(@"C:\inetpub\wwwroot\Linea\Aplicacion\Archivos\", "*.xls");
            foreach (string s in files)
            {
                rdbList1.Items.Add(s.Replace(@"C:\inetpub\wwwroot\Linea\Aplicacion\Archivos\", ""));
            }
        }
    }

    protected void subirBtn_Click(object sender, EventArgs e)
    {
        if (rdbList1.SelectedValue != "")
        {
            string cadena = "";
            DataTable dtHoja = new DataTable();
            DataTable dt;

            //cadena de conexion al archivo de excel seleccionado
            cadena = @"Provider=Microsoft.JET.OLEDB.4.0;Data Source='" +
                @"C:\inetpub\wwwroot\Linea\Aplicacion\Archivos\" + rdbList1.SelectedValue +
                "';Extended Properties='Excel 8.0; HDR=NO; IMEX=1'";

            try
            {
                using (OleDbConnection conn = new OleDbConnection(cadena))
                {
                    conn.Open();

                    //obtenemos el nombre de la primer hoja del archivo de excel
                    dtHoja = conn.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null);

                    foreach (DataRow row in dtHoja.Rows)
                    {
                        hoja = row["TABLE_NAME"].ToString();
                        break;
                    }

                    //generamos el DataTable para leer el archivo
                    dt = new DataTable();

                    //hacemos la consulta a la hoja
                    using (OleDbCommand cmd = new OleDbCommand("SELECT * FROM [" + hoja + "]", conn))
                    {
                        using (OleDbDataAdapter da = new OleDbDataAdapter(cmd))
                        {
                            da.Fill(dt);
                        }
                    }
                }

                //recorremos el contenido del DataTable
                for (int i = 1; i < dt.Rows.Count - 1; i++)
                {
                    //se obtienen los datos necesarios
                    prd.clave = dt.Rows[i][0].ToString();
                    prd.obtenerProducto();

                    paquete.idProducto = prd.id;
                    paquete.nParte = dt.Rows[i][1].ToString();
                    paquete.parteCliente = dt.Rows[i][2].ToString();
                    paquete.cantidad = int.Parse(dt.Rows[i][3].ToString());
                    paquete.activo = "SI";
                    paquete.zpl = dt.Rows[i][4].ToString();

                    //validamos si existe el numero de parte
                    if (paquete.existeKit())
                    {
                        //modificamos el producto
                        paquete.modificar();
                    }
                    else
                    {
                        //insertamos en la tabla
                        paquete.insertar();
                    }
                }

                //recargamos la pagina
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Carga", "carga()", true);
            }
            catch (Exception ex)
            {
                throw (ex);
            }
        }

    }

    protected string clase(object valor)
    {
        var marca = "";

        if (valor.ToString() == "SI")
        {
            marca = "fa-check text-success";
        }
        else
        {
            marca = "fa-close text-danger";
        }

        return marca;
    }

}