using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class OrdenesAdd : System.Web.UI.Page
{
    Ordenes ordenes;
    protected void Page_Load(object sender, EventArgs e)
    {
        ordenes = new Ordenes();

        if (!IsPostBack)
        {
            Linea estacion = new Linea();
            Producto prd = new Producto();

            // Obtenemos el DataTable de las líneas
            DataTable dtLineas = estacion.lineas("", "linea", "ASC");

            // Creamos una lista de ListItem
            List<ListItem> listaLineas = new List<ListItem>();

            // Recorremos cada fila del DataTable
            foreach (DataRow row in dtLineas.Rows)
            {
                // Determinamos si el lado es derecho o izquierdo
                string lado = row["lado"].ToString().ToLower() == "derecho" ? "RH" : "LH";

                // Concatenamos el texto de la linea con el lado
                string texto = row["linea"].ToString() + " " + lado;  // Esto es lo que se mostrará en el DropDownList
                string valor = row["id"].ToString();                  // Esto es el valor que se almacenará

                // Agregamos el ListItem a la lista
                listaLineas.Add(new ListItem(texto, valor));
            }
        }
    }

    protected void agregarLbtn_Click(object sender, EventArgs e)
    {
        Limpiar();
    }

    protected void guardarLbtn_Click(object sender, EventArgs e)
    {
        // Verificar que la orden no exista
        DataTable existeEnOrdenes = ordenes.BuscarOrdenes(txtOrden.Value);
        DataTable existeEnWorklist = ordenes.BuscarOrdenesEnWorklist(txtOrden.Value);

        if ((existeEnOrdenes.Rows.Count > 0 || existeEnWorklist.Rows.Count > 0) && string.IsNullOrEmpty(idOrdenesMod.Value))
        {
            lblErrorOrden.Text = "La orden ya existe.";
            lblErrorOrden.Visible = true;
            return;
        } else
        {
            ordenes.orden = txtOrden.Value;
            lblErrorOrden.Text = "";
            lblErrorOrden.Visible = false;
        }

        // Verificar que el numero de parte exista
        Producto buscarProducto = new Producto();
        buscarProducto.clave = dropNumeroParte.Text;
        if (!buscarProducto.ExisteProductoPorClave())
        {
            lblNParte.Text = "No existe el numero de parte";
            lblNParte.Visible = true;
            return;
        } else
        {
            lblNParte.Text = "";
            lblNParte.Visible = false;
            ordenes.nParte = buscarProducto.obtenerIdProductoPorNparte(dropNumeroParte.Text);
        }

        // Verificar que hayan ingresado un stdpack valido
        int std = 0;
        if (!int.TryParse(txtStdPack.Value, out std) || std <= 0)
        {
            lblStdPackError.Text = "Ingrese un numero entero y mayor a 0";
            lblStdPackError.Visible = true;
            return;
        }
        else
        {
            ordenes.stdpack = std;
            lblStdPackError.Text = "";
            lblStdPackError.Visible = false;
        }

        // Verificar que hayan ingresado una cantidad valida
        int cantidadorden = 0;
        if (!int.TryParse(txtCantidad.Value, out cantidadorden) || cantidadorden <= 0)
        {
            lblErrorCantidad.Text = "Ingrese un numero entero y mayor a 0";
            lblErrorCantidad.Visible = true;
            return;
        }
        else
        {
            lblErrorCantidad.Text = "";
            lblErrorCantidad.Visible = false;
            ordenes.cantidad = cantidadorden;
        }

        // Verificar que si existe la linea
        var parts = dropDownEstacion.Text.Split(',');
        string nombreDeLaLinea = "";
        string ladoDeLaLinea = "";

        if (parts.Length == 2)
        {
            lblError.Text = "";
            lblError.Visible = false;
            nombreDeLaLinea = parts[0];
            ladoDeLaLinea = parts[1].Trim();
            Linea buscarLinea = new Linea();
            buscarLinea.linea = nombreDeLaLinea;
            if (buscarLinea.ExisteLinea())
            {
                lblError.Text = "";
                lblError.Visible = false;
                if (ladoDeLaLinea == "RH" || ladoDeLaLinea == "LH")
                {
                    buscarLinea.GetNumeroByLineaAndLado(ladoDeLaLinea);
                    int numeroDeLaLinea = buscarLinea.numero;
                    ordenes.linea = numeroDeLaLinea;
                    lblError.Text = "";
                    lblError.Visible = false;
                }
                else
                {
                    lblError.Text = "Los lados de la linea solo pueden ser RH o LH";
                    lblError.Visible = true;
                    return;
                }
            }
            else
            {
                lblError.Text = "La linea no existe";
                lblError.Visible = true;
                return;
            }

        }
        else
        {
            lblError.Text = "Ingrese el nombre de la linea y su lado, Ejemplo: HPM 3500, LH";
            lblError.Visible = true;
            return;
        }

        ordenes.line_wkst = txtlado.SelectedValue;
        ordenes.id_usuario = Session["id"] != null ? int.Parse(Session["id"].ToString()) : 1;

        if (ladoDeLaLinea != ordenes.line_wkst)
        {
            lblErrorLadoLinea.Text = "El lado de la linea no coincide con el lado de la orden";
            lblErrorLadoLinea.Visible = true;
            return;
        } else
        {
            lblErrorLadoLinea.Text = "";
            lblErrorLadoLinea.Visible = false;
        }

        if (idOrdenesMod.Value == "")
        {
            
            //si es false insertamos en la tabla
            ordenes.Insertar();

            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Guardar", "guardar()", true);

            Limpiar();
        }
        else
        {
            //si no está vacio obtenemos el id
            ordenes.id = int.Parse(idOrdenesMod.Value);

            //actualizamos el registro
            ordenes.Modificar();

            // Actualizamos la orden de la worklist
            WorkLists wl = new WorkLists();
            if (wl.ExisteWorkList(txtOrden.Value))
            {
                wl.orden = txtOrden.Value;
                int idDeLaOrden = wl.GetIdByOrden();
                wl.id = idDeLaOrden;
                // Modifica el stdpack
                wl.ModificarStdPack(std);
                // Modifica la cantidad
                wl.ModificarCantidad(int.Parse(txtCantidad.Value));

                // Supongamos que el valor del input es accesible en txtNumero.Value
                string inputValue = txtNumero.Value; 

                // Divide el string usando espacios como delimitadores
                string[] sections = inputValue.Split(' ');

                // Obtén la última sección manualmente
                string lastSection = sections[sections.Length - 1];

                lastSection = lastSection.TrimEnd(',', ':');

                // Convierte el valor a entero
                int idDeLaNuevaLinea;
                if (int.TryParse(lastSection, out idDeLaNuevaLinea))
                {
                    // Usa el ID según sea necesario
                    wl.ModificarEstacion(idDeLaNuevaLinea);
                }
                else
                {
                    throw new Exception("El valor del ID no es válido.");
                }

            }

            // Modificar el stdpack de la orden
            WorkLists workLists = new WorkLists();
            workLists.orden = txtOrden.Value;
            int idUpdateOrden = workLists.GetIdByWl();
            if (idUpdateOrden > 0)
            {
                workLists.id = idUpdateOrden;
                workLists.stdPack = int.Parse(txtStdPack.Value);
                workLists.ModificarStdPack();
            }

            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Guardar", "actualizar()", true);
            Limpiar();
        }
    }

    protected void eliminarLbtn_Click(object sender, EventArgs e)
    {
        ordenes.id = int.Parse(idOrdenesMod.Value);

        //actualizamos el registro
        ordenes.Eliminar();

        ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Eliminar", "eliminar()", true);
        Limpiar();
    }

    //metodo para limipiar
    private void Limpiar()
    {
        txtOrden.Value = "";
        dropNumeroParte.Text = "";
        txtCantidad.Value = "";
        dropDownEstacion.Text = "";
        txtStdPack.Value = "";
        hdStdPackDefault.Value = "";
        txtMolde.Value = "";
        txtlado.Text = string.Empty;
        txtNumero.Value = string.Empty;
        idOrdenesMod.Value = "";
        lblError.Visible = false;
    }

    [WebMethod]
    public static List<Ordeni> GetOrdenes(long ids)
    {
        WorkLists workLists = new WorkLists();
        Ordenes ordenesnew = new Ordenes();
        try
        {
            using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["conexion"].ConnectionString))
            {
                List<Ordeni> custom = new List<Ordeni>();
                conn.Open();

                // Modificar la consulta para hacer un JOIN con la tabla Producto
                using (SqlCommand cmd = new SqlCommand(
                    "SELECT o.*, " +
                    "p.Clave AS ClaveProducto, " +
                    "p.molde AS molde, " +
                    "l.id AS idLinea, " +
                    "p.StdPack AS stdpackProducto," +
                    "l.linea AS nombreLinea," +
                    "l.numero AS numeroLinea " +
                    "FROM Ordenes o " +
                    "LEFT JOIN Producto p ON o.nParte = p.id " +
                    "LEFT JOIN Linea l ON o.linea = l.numero " +
                    "WHERE o.id = @id", conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@id", ids));

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                // obtener la orden por su id
                                workLists.orden = reader["orden"].ToString();
                                int idWorklist = workLists.GetIdByWl();
                                // obtener la orden completa
                                workLists.id = idWorklist;
                                workLists.obtenerWl();

                                int stdpack = 0;
                                if (reader["stdpack"] == DBNull.Value || string.IsNullOrEmpty(reader["stdpack"].ToString()))
                                {
                                    stdpack = workLists.stdPack;
                                }
                                else
                                {
                                    stdpack = int.Parse(reader["stdpack"].ToString());
                                }

                                // Cambiar nParte por ClaveProducto
                                custom.Add(new Ordeni
                                {
                                    id = int.Parse(reader["id"].ToString()),
                                    orden = reader["orden"].ToString(),
                                    nParte = reader["ClaveProducto"].ToString(),
                                    cantidad = int.Parse(reader["cantidad"].ToString()),
                                    linea = int.Parse(reader["linea"].ToString()),
                                    fechaAlta = DateTime.Parse(reader["fechaAlta"].ToString()),
                                    estatus = reader["estatus"].ToString(),
                                    line_wkst = reader["line_wkst"].ToString(),
                                    stdpack = stdpack,
                                    molde = string.IsNullOrEmpty(reader["molde"].ToString()) ? "Indefinido" : reader["molde"].ToString(),
                                    stdPackProducto = string.IsNullOrEmpty(reader["stdpackProducto"].ToString()) ? 0 : int.Parse(reader["stdpackProducto"].ToString()),
                                    nombreLinea = reader["nombreLinea"].ToString() + ", " + reader["line_wkst"].ToString(),
                                    numeroLinea = string.IsNullOrEmpty(reader["numeroLinea"].ToString()) ? 0 : int.Parse(reader["numeroLinea"].ToString()),
                                    idLinea = string.IsNullOrEmpty(reader["idLinea"].ToString()) ? 0 : int.Parse(reader["idLinea"].ToString())
                                });
                            }
                        }
                    } return custom;
                }
            }
        } catch (Exception ex) { throw ex; }
    }

    public class Ordeni
    {
        // Atributos
        public int id;
        public string orden;
        public string nParte;
        public int cantidad;
        public int linea;
        public DateTime fechaAlta;
        public string estatus;
        public string line_wkst;
        public int stdpack;
        public string molde;
        public int stdPackProducto;
        public string nombreLinea;
        public int numeroLinea;
        public int idLinea;
    }

    [WebMethod]
    public static object GetMoldeByClave(string clave)
    {
        string molde = string.Empty;
        int stdPack = 0;

        string connectionString = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;
        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            conn.Open();
            using (SqlCommand cmd = new SqlCommand("SELECT Molde, StdPack FROM Producto WHERE Clave = @clave", conn))
            {
                cmd.Parameters.Add(new SqlParameter("@clave", clave));

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.HasRows && reader.Read())
                    {
                        molde = reader["Molde"].ToString();
                        stdPack = reader["StdPack"] != DBNull.Value ? int.Parse(reader["StdPack"].ToString()) : 0;
                    }
                }
            }
        } return new { molde, stdPack };
    }

    [WebMethod]
    public static object GetNumeroLineaSeleccionada(string linea)
    {
        int numero = 0;
        int id = 0;
        string nombreLinea = string.Empty;
        string lado = string.Empty;

        // Realizamos el split de la cadena `linea`
        var parts = linea.Split(',');
        if (parts.Length == 2)
        {
            nombreLinea = parts[0].Trim();
            lado = parts[1].Trim();
        }

        // Convertimos el lado a su representación completa
        if (lado == "LH")
        {
            lado = "Izquierdo";
        }
        else if (lado == "RH")
        {
            lado = "Derecho";
        }

        string connectionString = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;
        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            conn.Open();
            using (SqlCommand cmd = new SqlCommand("SELECT numero, id FROM Linea WHERE linea = @linea AND lado = @lado", conn))
            {
                cmd.Parameters.Add(new SqlParameter("@linea", nombreLinea));
                cmd.Parameters.Add(new SqlParameter("@lado", lado));

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.HasRows && reader.Read())
                    {
                        numero = int.Parse(reader["numero"].ToString());
                        id = int.Parse(reader["id"].ToString());
                    }
                }
            }
        }

        return new { numero, id };
    }

}