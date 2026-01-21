using System;
using System.IO;
using System.Data.SqlClient;
using System.Configuration;
using System.Collections.Generic;
using System.Globalization;
using System.Web;
using System.Web.UI;
using System.Web.Services;

public partial class Moldes : System.Web.UI.Page
{
    #region Eventos de Página y Subida de Archivos

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            // Lógica de inicialización
        }
    }

    /// <summary>
    /// Procesa el archivo CSV para moldes.
    /// </summary>
    protected void subirExcel(object sender, EventArgs e)
{
     if (!FileUpload1.HasFile)
    {
        ScriptManager.RegisterStartupScript(
            this, 
            GetType(), 
            "showErrorToast", 
            "showToast('Por favor, selecciona un archivo.', 'error');", 
            true
        );
        return;
    }

    string fileName = FileUpload1.FileName;
    string fileExtension = Path.GetExtension(FileUpload1.FileName).ToLower();
    if (fileExtension != ".csv")
    {
        ScriptManager.RegisterStartupScript(
            this, 
            GetType(), 
            "showErrorToast", 
            "showToast('Formato no valido. Solo se permiten archivos CSV.', 'error');", 
            true
        );
        return;
    }

    string uploadFolder = Server.MapPath("~/Uploads/");
    string filePath = Path.Combine(uploadFolder, fileName);

    try
    {
        CrearDirectorioSiNoExiste(uploadFolder);
        FileUpload1.SaveAs(filePath);

        ProcesarCsvMolde(filePath);
        ScriptManager.RegisterStartupScript(this, GetType(), "showSuccessToast", 
            "showToast('Archivo procesado correctamente.', 'success');", true);
    }
    catch (Exception ex)
    {
        ScriptManager.RegisterStartupScript(this, GetType(), "showExcelModalError", 
            "showModalError('excelModalAlert', 'Error al procesar el archivo: {ex.Message}', 'error');", true);
    }

    try
{
    ProcesarCsvMolde(filePath);
    ScriptManager.RegisterStartupScript(
        this, 
        GetType(), 
        "showSuccessToast", 
        "showToast('Archivo procesado correctamente.', 'success');", 
        true
    );
}
catch (Exception ex)
{
    ScriptManager.RegisterStartupScript(
        this, 
        GetType(), 
        "showErrorToast", 
         "showToast('Error al procesar el archivo: Faltan columnas', 'error');", 
        true
    );
}
}
    #endregion

    #region Métodos Auxiliares para Procesamiento de Archivos CSV

    /// <summary>
    /// Crea el directorio si no existe.
    /// </summary>
    private void CrearDirectorioSiNoExiste(string carpeta)
    {
        if (!Directory.Exists(carpeta))
        {
            Directory.CreateDirectory(carpeta);
        }
    }

    /// <summary>
    /// Determina el delimitador de la línea de encabezados.
    /// </summary>
    private char ObtenerDelimitador(string linea)
    {
        if (linea.Contains(";"))
            return ';';
        else if (linea.Contains("\t"))
            return '\t';
        return ',';
    }

    /// <summary>
    /// Normaliza los encabezados quitando espacios, comillas y dejando en minúsculas.
    /// </summary>
    private string[] NormalizarEncabezados(string linea, char delimitador)
    {
        string[] encabezados = linea.Split(delimitador);
        for (int i = 0; i < encabezados.Length; i++)
        {
            encabezados[i] = encabezados[i].Trim().ToLower()
                                          .Replace("\"", "")
                                          .Replace(" ", "")
                                          .Replace("_", "");
        }
        return encabezados;
    }

    /// <summary>
    /// Busca el índice de una columna basándose en palabras clave.
    /// </summary>
    private int BuscarIndice(string[] encabezados, string[] claves)
    {
        for (int i = 0; i < encabezados.Length; i++)
        {
            foreach (string clave in claves)
            {
                if (encabezados[i].Contains(clave.ToLower()))
                {
                    return i;
                }
            }
        }
        return -1;
    }

    /// <summary>
    /// Procesa el archivo CSV para moldes.
    /// </summary>
    private void ProcesarCsvMolde(string filePath)
    {
        using (StreamReader reader = new StreamReader(filePath))
        {
            string headerLine = reader.ReadLine();
            if (string.IsNullOrEmpty(headerLine))
            {
                throw new Exception("El archivo CSV no contiene información.");
            }

            char delimiter = ObtenerDelimitador(headerLine);
            string[] encabezados = NormalizarEncabezados(headerLine, delimiter);

            // Buscar índices de columnas requeridas
            int customerIndex = BuscarIndice(encabezados, new string[] { "customer" });
            int toolIndex = BuscarIndice(encabezados, new string[] { "tool", "molde", "herramienta" });
            int cavityIndex = BuscarIndice(encabezados, new string[] { "cavity", "cavidades", "cav" });
            int machineIndex = BuscarIndice(encabezados, new string[] { "machine", "maquina", "machine 1", "equipo" });
            int cycleTimeIndex = BuscarIndice(encabezados, new string[] { "cycletime", "tiempociclo", "cycle time (seg)", "ciclo" });
            int piecesHrIndex = BuscarIndice(encabezados, new string[] { "pieceshr", "piezashora", "pices per hrs", "pices per hrs" });

            // Verificar que se hayan encontrado las columnas requeridas
            List<string> columnasFaltantes = new List<string>();
            if (toolIndex == -1) columnasFaltantes.Add("tool");
            if (cavityIndex == -1) columnasFaltantes.Add("cavity");
            if (machineIndex == -1) columnasFaltantes.Add("machine");
            if (cycleTimeIndex == -1) columnasFaltantes.Add("cycleTime");
            if (piecesHrIndex == -1) columnasFaltantes.Add("piecesHr");
            if (customerIndex == -1) columnasFaltantes.Add("customer");

            if (columnasFaltantes.Count > 0)
            {
                throw new Exception("El archivo CSV no contiene las siguientes columnas requeridas: " +
                                    string.Join(";", columnasFaltantes.ToArray()));
            }

            // Índice máximo para validar cada línea
            int maxIndex = Math.Max(toolIndex, Math.Max(customerIndex, Math.Max(cavityIndex, Math.Max(machineIndex, Math.Max(cycleTimeIndex, piecesHrIndex)))));

            // Procesar cada línea del archivo 
            while (!reader.EndOfStream)
            {
                string line = reader.ReadLine();
                if (string.IsNullOrWhiteSpace(line))
                    continue;

                string[] values = line.Split(delimiter);
                if (values.Length <= maxIndex)
                    continue;

                string customer = values[customerIndex].Trim(new char[] { '"', ' ', '\t' });
                string tool = values[toolIndex].Trim(new char[] { '"', ' ', '\t' });
                string cavity = values[cavityIndex].Trim(new char[] { '"', ' ', '\t' });
                string machine = values[machineIndex].Trim(new char[] { '"', ' ', '\t' });
                string cycleTime = values[cycleTimeIndex].Trim(new char[] { '"', ' ', '\t' });
                string piecesHr = values[piecesHrIndex].Trim(new char[] { '"', ' ', '\t' });

                int cavityValue;
                string customerValue;
                string machineValue;
                double cycleTimeValue;
                double piecesHrValue;

                if (ValidarDatosMolde(tool, customer, cavity, machine, cycleTime, piecesHr,
                                      out cavityValue, out customerValue, out machineValue, out cycleTimeValue, out piecesHrValue))
                {
                    InsertarActualizarMolde(tool, customerValue, cavityValue, machineValue, cycleTimeValue, piecesHrValue);
                }
            }
        }
    }

    /// <summary>
    /// Procesa el archivo CSV para productos.
    /// </summary>
    private void ProcesarCsvProducto(string filePath)
    {
        using (StreamReader reader = new StreamReader(filePath))
        {
            string headerLine = reader.ReadLine();
            if (string.IsNullOrEmpty(headerLine))
            {
                throw new Exception("El archivo CSV de productos no contiene información.");
            }

            char delimiter = ObtenerDelimitador(headerLine);
            string[] headers = headerLine.Split(delimiter);

            // Normalizar nombres de columnas
            for (int i = 0; i < headers.Length; i++)
            {
                headers[i] = headers[i].Trim().ToLower()
                                     .Replace("\"", "")
                                     .Replace(" ", "")
                                     .Replace("_", "");
            }

            int manufacturedItemIndex = -1;
            int descriptionIndex = -1;
            int stdPackIndex = -1;
            int customerIndex = -1;

            // Buscar índices de columnas
            for (int i = 0; i < headers.Length; i++)
            {
                string header = headers[i];
                if (manufacturedItemIndex == -1 &&
                    (header.Contains("manufactureditem") ||
                     header.Contains("item") ||
                     header.Contains("product") ||
                     header.Contains("part") ||
                     header.Contains("clave")))
                {
                    manufacturedItemIndex = i;
                }
                if (descriptionIndex == -1 &&
                    (header.Contains("descripcion") ||
                     header.Contains("description") ||
                     header.Contains("nombre")))
                {
                    descriptionIndex = i;
                }
                if (stdPackIndex == -1 &&
                    (header.Contains("stdpack") ||
                     header.Contains("pack") ||
                     header.Contains("quantity") ||
                     header.Contains("cantidad")))
                {
                    stdPackIndex = i;
                }
                if (customerIndex == -1 &&
                    (header.Contains("customer") ||
                     header.Contains("cliente") ||
                     header.Contains("account")))
                {
                    customerIndex = i;
                }
            }

            if (manufacturedItemIndex == -1 || stdPackIndex == -1)
            {
                throw new Exception("El archivo CSV no contiene las columnas requeridas");
            }

            while (!reader.EndOfStream)
            {
                string line = reader.ReadLine();
                if (string.IsNullOrWhiteSpace(line))
                    continue;

                string[] values = line.Split(delimiter);
                int maxRequiredIndex = Math.Max(manufacturedItemIndex, Math.Max(descriptionIndex, stdPackIndex));
                if (values.Length <= maxRequiredIndex)
                    continue;

                string manufacturedItem = values[manufacturedItemIndex].Trim(new char[] { '"', ' ', '\t' });
                string description = (descriptionIndex != -1 && descriptionIndex < values.Length) ?
                                     values[descriptionIndex].Trim(new char[] { '"', ' ', '\t' }) : "";
                string stdPackStr = values[stdPackIndex].Trim(new char[] { '"', ' ', '\t' });
                string customer = (customerIndex != -1 && customerIndex < values.Length) ?
                                  values[customerIndex].Trim(new char[] { '"', ' ', '\t' }) : "";

                int stdPack;
                if (!int.TryParse(stdPackStr, out stdPack))
                {
                    stdPack = 0;
                }

                if (!string.IsNullOrWhiteSpace(manufacturedItem))
                {
                    InsertarProductoEnBaseDeDatos(manufacturedItem, description, stdPack, customer);
                }
            }
        }
    }

    #endregion

    #region Validaciones y Limpieza de Datos

    /// <summary>
    /// Parsea el valor numérico proveniente del CSV, manejando correctamente tanto comas como puntos como separadores decimales.
    /// </summary>
    private double ParseDecimalValue(string input)
    {
        if (string.IsNullOrWhiteSpace(input))
            return 0;

        // Eliminar espacios y caracteres no deseados
        string normalized = input.Trim();

        // Si el valor contiene tanto punto como coma, se asume que la coma es separador de miles
        if (normalized.IndexOf('.') > -1 && normalized.IndexOf(',') > -1)
        {
            normalized = normalized.Replace(",", "");
        }
        // Si sólo contiene coma, se reemplaza por punto para tener un separador decimal consistente
        else if (normalized.Contains(",") && !normalized.Contains("."))
        {
            normalized = normalized.Replace(",", ".");
        }

        double result;
        if (double.TryParse(normalized, NumberStyles.Any, CultureInfo.InvariantCulture, out result))
            return result;
        return 0;
    }

    /// <summary>
    /// Valida y convierte los datos provenientes del CSV de moldes.
    /// Se utiliza ParseDecimalValue para procesar cycleTime y piecesHr.
    /// </summary>
    private bool ValidarDatosMolde(string tool, string customer, string cavity, string machine, string cycleTime, string piecesHr,
                                   out int cavityValue, out string customerValue, out string machineValue, out double cycleTimeValue, out double piecesHrValue)
    {
        cavityValue = 0;
        customerValue = (customer ?? "").Trim();
        machineValue = "";
        cycleTimeValue = 0;
        piecesHrValue = 0;

        // Validar que "tool" no sea vacío (campo obligatorio)
        if (string.IsNullOrWhiteSpace(tool))
        {
            return false;
        }

        // Validar y convertir "cavity"
        if (!string.IsNullOrWhiteSpace(cavity) && !int.TryParse(cavity, out cavityValue))
        {
            cavityValue = 0;
        }

        machineValue = LimpiarValorMaquina(machine);

        // Procesar cycleTime: se parsea y se toma su parte entera
        double parsedCycleTime = ParseDecimalValue(cycleTime);
        cycleTimeValue = Math.Truncate(parsedCycleTime);

        // Procesar piecesHr: se parsea y se toma su parte entera
        double parsedPiecesHr = ParseDecimalValue(piecesHr);
        piecesHrValue = Math.Truncate(parsedPiecesHr);
        
        // Validar que piecesHr no supere el rango de int
        if (piecesHrValue > int.MaxValue)
        {
            piecesHrValue = int.MaxValue;
        }

        return true;
    }

    /// <summary>
    /// Limpia el valor de la máquina, eliminando información extra.
    /// </summary>
    private string LimpiarValorMaquina(string machine)
    {
        if (string.IsNullOrWhiteSpace(machine))
        {
            return "0";
        }

        int indexParentesis = machine.IndexOf('(');
        if (indexParentesis >= 0)
        {
            return machine.Substring(0, indexParentesis).Trim();
        }

        return machine.Trim();
    }

    #endregion

    #region Acceso a la Base de Datos

    /// <summary>
    /// Abre y retorna una conexión abierta a la base de datos.
    /// </summary>
    private SqlConnection ObtenerConexion()
    {
        string connectionString = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;
        SqlConnection connection = new SqlConnection(connectionString);
        connection.Open();
        return connection;
    }

    /// <summary>
    /// Obtiene el ID del cliente basado en la clave proporcionada.
    /// </summary>
    private int? ObtenerIdCliente(string claveCliente, SqlConnection connection)
    {
        if (string.IsNullOrWhiteSpace(claveCliente))
            return null;

        string query = @"SELECT ID FROM Cliente 
                         WHERE Clave = @Clave OR Descripcion = @Clave";

        using (SqlCommand command = new SqlCommand(query, connection))
        {
            command.Parameters.AddWithValue("@Clave", claveCliente.Trim());
            object result = command.ExecuteScalar();
            if (result != null)
                return Convert.ToInt32(result);
        }

        query = "SELECT ID FROM Cliente WHERE Clave = 'GENERAL'";
        using (SqlCommand command = new SqlCommand(query, connection))
        {
            object result = command.ExecuteScalar();
            return result != null ? Convert.ToInt32(result) : (int?)null;
        }
    }

    /// <summary>
    /// Inserta o actualiza un registro en la tabla Moldes.
    /// Se convierte el valor de piecesHr a int (ya validado para que no supere el máximo).
    /// </summary>
    private void InsertarActualizarMolde(string tool, string customer, int cavity, string machine, double cycleTime, double piecesHr)
    {
        using (SqlConnection connection = ObtenerConexion())
        {
            int? clienteId = ObtenerIdCliente(customer, connection);

            string queryVerificar = "SELECT COUNT(*) FROM Moldes WHERE tool = @Tool";
            string queryActualizar = @"UPDATE Moldes SET
    cavity = ISNULL(cavity, @Cavity),
    machine = ISNULL(machine, @Machine),
    cycleTime = ISNULL(cycleTime, @CycleTime),
    piecesHr = ISNULL(piecesHr, @PiecesHr)
WHERE tool = @Tool";
            string queryInsertar = @"INSERT INTO Moldes 
                                     (tool, cavity, machine, cycleTime, piecesHr) 
                                     VALUES (@Tool, @Cavity, @Machine, @CycleTime, @PiecesHr)";

            using (SqlCommand cmdVerificar = new SqlCommand(queryVerificar, connection))
            {
                cmdVerificar.Parameters.AddWithValue("@Tool", tool);
                int count = Convert.ToInt32(cmdVerificar.ExecuteScalar());

                if (count > 0)
                {
                    using (SqlCommand cmdActualizar = new SqlCommand(queryActualizar, connection))
                    {
                        cmdActualizar.Parameters.AddWithValue("@Tool", tool);
                        cmdActualizar.Parameters.AddWithValue("@Cavity", cavity);
                        cmdActualizar.Parameters.AddWithValue("@Machine", machine);
                        cmdActualizar.Parameters.AddWithValue("@CycleTime", cycleTime);
                        // Convertir piecesHr a int asegurando que no exceda el límite
                        cmdActualizar.Parameters.AddWithValue("@PiecesHr", Convert.ToInt32(piecesHr));
                        cmdActualizar.ExecuteNonQuery();
                    }
                }
                else
                {
                    using (SqlCommand cmdInsertar = new SqlCommand(queryInsertar, connection))
                    {
                        cmdInsertar.Parameters.AddWithValue("@Tool", tool);
                        cmdInsertar.Parameters.AddWithValue("@Cavity", cavity);
                        cmdInsertar.Parameters.AddWithValue("@Machine", machine);
                        cmdInsertar.Parameters.AddWithValue("@CycleTime", cycleTime);
                        cmdInsertar.Parameters.AddWithValue("@PiecesHr", Convert.ToInt32(piecesHr));
                        cmdInsertar.ExecuteNonQuery();
                    }
                }
            }
        }
    }

    /// <summary>
    /// Inserta o actualiza un registro en la tabla Producto.
    /// </summary>
    private void InsertarProductoEnBaseDeDatos(string clave, string descripcion, int stdPack, string customer)
    {
        using (SqlConnection connection = ObtenerConexion())
        {
            string queryVerificar = "SELECT COUNT(*) FROM Producto WHERE Clave = @Clave";
            string queryActualizar = @"UPDATE Producto SET 
                                         Descripcion = @Descripcion, 
                                         StdPack = @StdPack,
                                         IDCliente = (SELECT TOP 1 ID FROM Cliente WHERE 
                                                      Clave = @Customer OR 
                                                      ClaveCliente = @Customer OR 
                                                      ClaveCliente2 = @Customer OR
                                                      Descripcion = @Customer)
                                         WHERE Clave = @Clave";
            string queryInsertar = @"INSERT INTO Producto 
                                     (Clave, Descripcion, StdPack, IDCliente) 
                                     VALUES (@Clave, @Descripcion, @StdPack, 
                                            (SELECT TOP 1 ID FROM Cliente WHERE 
                                             Clave = @Customer OR 
                                             ClaveCliente = @Customer OR 
                                             ClaveCliente2 = @Customer OR
                                             Descripcion = @Customer))";

            using (SqlCommand cmdVerificar = new SqlCommand(queryVerificar, connection))
            {
                cmdVerificar.Parameters.AddWithValue("@Clave", clave);
                int count = Convert.ToInt32(cmdVerificar.ExecuteScalar());

                if (count > 0)
                {
                    using (SqlCommand cmdActualizar = new SqlCommand(queryActualizar, connection))
                    {
                        cmdActualizar.Parameters.AddWithValue("@Clave", clave);
                        cmdActualizar.Parameters.AddWithValue("@Descripcion", string.IsNullOrEmpty(descripcion) ? (object)DBNull.Value : descripcion);
                        cmdActualizar.Parameters.AddWithValue("@StdPack", stdPack);
                        cmdActualizar.Parameters.AddWithValue("@Customer", string.IsNullOrEmpty(customer) ? (object)DBNull.Value : customer);
                        cmdActualizar.ExecuteNonQuery();
                    }
                }
                else
                {
                    using (SqlCommand cmdInsertar = new SqlCommand(queryInsertar, connection))
                    {
                        cmdInsertar.Parameters.AddWithValue("@Clave", clave);
                        cmdInsertar.Parameters.AddWithValue("@Descripcion", string.IsNullOrEmpty(descripcion) ? (object)DBNull.Value : descripcion);
                        cmdInsertar.Parameters.AddWithValue("@StdPack", stdPack);
                        cmdInsertar.Parameters.AddWithValue("@Customer", string.IsNullOrEmpty(customer) ? (object)DBNull.Value : customer);
                        cmdInsertar.ExecuteNonQuery();
                    }
                }
            }
        }
    }

    /// <summary>
    /// Obtiene el cliente asociado a un producto (lógica original, sin cambios).
    /// </summary>
    private string ObtenerClienteDeProducto(string claveProducto, SqlConnection connection)
    {
        string query = @"SELECT c.Clave FROM Cliente c";
        using (SqlCommand command = new SqlCommand(query, connection))
        {
            command.Parameters.AddWithValue("@ClaveProducto", claveProducto);
            object result = command.ExecuteScalar();
            return result != null ? result.ToString() : null;
        }
    }

    #endregion

    #region WebMethods

    [WebMethod]
    public static object GetMoldes()
    {
        try
        {
            List<object> moldes = new List<object>();
            string connectionString = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                string query = "SELECT Id, tool, cavity, machine, cycleTime, piecesHr FROM Moldes";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            moldes.Add(new
                            {
                                id = Convert.ToInt32(reader["Id"]),
                                tool = reader["tool"].ToString(),
                                cavity = reader["cavity"].ToString(),
                                machine = reader["machine"].ToString(),
                                cycleTime = Convert.ToDouble(reader["cycleTime"]),
                                piecesHr = Convert.ToInt32(reader["piecesHr"])
                            });
                        }
                    }
                }
            }
            return new { data = moldes };
        }
        catch (Exception ex)
        {
            return new { error = "Error interno del servidor: " + ex.Message };
        }
    }

    [WebMethod]
    public static bool EliminarMolde(int id)
    {
        try
        {
            string connectionString = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                string query = "DELETE FROM Moldes WHERE Id = @Id";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Id", id);
                    int rowsAffected = command.ExecuteNonQuery();
                    return rowsAffected > 0;
                }
            }
        }
        catch (Exception ex)
        {
            throw new Exception("Error al eliminar el molde: " + ex.Message);
        }
    }

    [WebMethod]
public static bool ActualizarMolde(
    int id, 
    string tool, 
    string cavity, 
    string machine, 
    double cycleTime, 
    double piecesHr
)
{
    try
    {
        string connectionString = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;
        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            connection.Open();
            string query = @"UPDATE Moldes SET 
                           tool = @Tool, 
                           cavity = @Cavity, 
                           machine = @Machine, 
                           cycleTime = @CycleTime, 
                           piecesHr = @PiecesHr 
                           WHERE Id = @Id";
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@Id", id);
                command.Parameters.AddWithValue("@Tool", tool);
                command.Parameters.AddWithValue("@Cavity", cavity);
                command.Parameters.AddWithValue("@Machine", machine);
                command.Parameters.AddWithValue("@CycleTime", cycleTime);
                command.Parameters.AddWithValue("@PiecesHr", piecesHr);
                int rowsAffected = command.ExecuteNonQuery();
                return rowsAffected > 0;
            }
        }
    }
    catch (Exception ex)
    {
        // Registra el error en un log o en la consola del servidor
        System.Diagnostics.Debug.WriteLine("Error en ActualizarMolde: " + ex.Message);
        return false;
    }
}

    #endregion
}
