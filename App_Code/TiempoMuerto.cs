using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

/// <summary>
/// Modelo/servicio para dbo.TiemposMuertos (id, idDepartamento, color, colorHexadecimal, alarma).
/// Nota: 'descripcion' es el nombre del Departamento (JOIN a dbo.Departamento).
/// </summary>
public class TiempoMuerto
{
    // ===== Campos internos =====
    private readonly string cadena;
    private string comando;

    // ===== Propiedades =====
    public long   id                { get; set; }
    public int    idDepartamento    { get; set; }  // FK a Departamento.ID
    public string descripcion       { get; set; }  // Nombre del departamento (solo UI)
    public string color             { get; set; }  // Ej. "Amarillo"
    public string colorHexadecimal  { get; set; }  // Ej. "#FFFF00"
    public bool   alarma            { get; set; }  // BIT NOT NULL

    public TiempoMuerto()
    {
        cadena = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;
    }

    // ================== CRUD ==================

    public void insertar()
    {
        try
        {
            comando = @"INSERT INTO dbo.TiemposMuertos (idDepartamento, color, colorHexadecimal, alarma)
                        VALUES (@idDepartamento, @color, @colorHexadecimal, @alarma)";
            using (var conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (var cmd = new SqlCommand(comando, conn))
                {
                    cmd.Parameters.AddWithValue("@idDepartamento", idDepartamento);
                    cmd.Parameters.AddWithValue("@color", (object)color ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@colorHexadecimal", (object)colorHexadecimal ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@alarma", alarma);
                    cmd.ExecuteNonQuery();
                }
            }
        }
        catch (Exception ex) { throw new Exception("Error al insertar TiempoMuerto.", ex); }
    }

    public void modificar()
    {
        try
        {
            comando = @"UPDATE dbo.TiemposMuertos
                           SET idDepartamento   = @idDepartamento,
                               color            = @color,
                               colorHexadecimal = @colorHexadecimal,
                               alarma           = @alarma
                         WHERE id = @id";
            using (var conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (var cmd = new SqlCommand(comando, conn))
                {
                    cmd.Parameters.AddWithValue("@idDepartamento", idDepartamento);
                    cmd.Parameters.AddWithValue("@color", (object)color ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@colorHexadecimal", (object)colorHexadecimal ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@alarma", alarma);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }
        catch (Exception ex) { throw new Exception("Error al modificar TiempoMuerto.", ex); }
    }

    public void eliminar()
    {
        try
        {
            using (var conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (var cmd = new SqlCommand("DELETE dbo.TiemposMuertos WHERE id = @id", conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }
        catch (Exception ex) { throw new Exception("Error al eliminar TiempoMuerto.", ex); }
    }

    // ============== Listados / Consultas ==============

    /// <summary>
    /// Catálogo para UI. Columnas: ID, Descripcion (Depto), Color, ColorHexadecimal, Alarma, idDepartamento.
    /// </summary>
    public DataTable listar()
    {
        try
        {
            var dt = new DataTable();
            using (var conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (var cmd = new SqlCommand(@"
                    SELECT  TM.id               AS ID,
                            DP.Departamento    AS Descripcion,
                            TM.color           AS Color,
                            TM.colorHexadecimal AS ColorHexadecimal,
                            TM.alarma          AS Alarma,
                            TM.idDepartamento
                    FROM dbo.TiemposMuertos AS TM
                    INNER JOIN dbo.Departamento AS DP ON DP.ID = TM.idDepartamento
                    ORDER BY TM.id DESC;", conn))
                using (var da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                    return dt;
                }
            }
        }
        catch (Exception ex) { throw new Exception("Error al listar TiemposMuertos.", ex); }
    }

    /// <summary>
    /// Exporta desde un ID en adelante (ajusta si necesitas JOIN extra).
    /// </summary>
    public DataTable exportarTabla(long fromId)
    {
        try
        {
            var dt = new DataTable();
            using (var conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (var cmd = new SqlCommand(@"
                    SELECT  TM.id,
                            TM.idDepartamento,
                            DP.Departamento AS Descripcion,
                            TM.color,
                            TM.colorHexadecimal,
                            TM.alarma
                    FROM dbo.TiemposMuertos AS TM
                    INNER JOIN dbo.Departamento AS DP ON DP.ID = TM.idDepartamento
                    WHERE TM.id > @id
                    ORDER BY TM.id;", conn))
                {
                    cmd.Parameters.AddWithValue("@id", fromId);
                    using (var da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                        return dt;
                    }
                }
            }
        }
        catch (Exception ex) { throw new Exception("Error al exportar TiemposMuertos.", ex); }
    }

    /// <summary>
    /// Verifica existencia por Departamento (evita duplicados en TM por depto).
    /// </summary>
    public bool ExisteTiempoMuertoPorDepartamento(int idDepto)
    {
        try
        {
            using (var con = new SqlConnection(cadena))
            using (var cmd = new SqlCommand(
                "SELECT TOP 1 1 FROM dbo.TiemposMuertos WHERE idDepartamento = @idDepartamento", con))
            {
                cmd.Parameters.AddWithValue("@idDepartamento", idDepto);
                con.Open();
                object o = cmd.ExecuteScalar();
                return (o != null);
            }
        }
        catch (Exception ex) { throw new Exception("Error al validar existencia por departamento.", ex); }
    }

    /// <summary>
    /// Compatibilidad por nombre de Departamento.
    /// </summary>
    public bool ExisteTiempoMuerto(string nombreDepartamento)
    {
        try
        {
            int deptoId = GetDepartamentoIdByNombre(nombreDepartamento);
            if (deptoId <= 0) return false;
            return ExisteTiempoMuertoPorDepartamento(deptoId);
        }
        catch (Exception ex) { throw new Exception("Error en ExisteTiempoMuerto(nombre).", ex); }
    }

    /// <summary>
    /// Listado con orden/filtro dinámicos para grids.
    /// 'filtro' debe referirse a columnas reales (DP.Departamento, TM.color, TM.colorHexadecimal, TM.alarma).
    /// </summary>
    public DataTable GetTableByOrder(string filtro, string ord, string dir)
    {
        try
        {
            string safeOrderCol = MapSortColumn(ord);
            string safeDir = string.Equals(dir, "DESC", StringComparison.OrdinalIgnoreCase) ? "DESC" : "ASC";

            var dt = new DataTable();
            using (var con = new SqlConnection(cadena))
            {
                string query = @"
                    SELECT  TM.id,
                            TM.idDepartamento,
                            DP.Departamento AS Descripcion,
                            TM.color,
                            TM.colorHexadecimal,
                            TM.alarma
                    FROM dbo.TiemposMuertos AS TM
                    INNER JOIN dbo.Departamento AS DP ON DP.ID = TM.idDepartamento
                    WHERE TM.id > 0 {FILTRO}
                    ORDER BY " + safeOrderCol + " " + safeDir;

                query = query.Replace("{FILTRO}", (string.IsNullOrWhiteSpace(filtro) ? "" : " " + filtro));

                using (var cmd = new SqlCommand(query, con))
                using (var da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                    return dt;
                }
            }
        }
        catch (Exception ex) { throw new Exception("Error en GetTableByOrder.", ex); }
    }

    /// <summary>
    /// Para dropdowns/catálogos simples (orden configurable).
    /// </summary>
    public DataTable GetTableTiempoMuerto(string columna, string orden)
    {
        try
        {
            string safeOrderCol = MapSortColumn(columna);
            string safeDir = string.Equals(orden, "DESC", StringComparison.OrdinalIgnoreCase) ? "DESC" : "ASC";

            var dt = new DataTable();
            using (var conn = new SqlConnection(cadena))
            {
                conn.Open();
                string sql = @"
                    SELECT TM.id,
                           DP.Departamento AS Descripcion,
                           TM.idDepartamento,
                           TM.color,
                           TM.colorHexadecimal,
                           TM.alarma
                    FROM dbo.TiemposMuertos AS TM
                    INNER JOIN dbo.Departamento AS DP ON DP.ID = TM.idDepartamento
                    ORDER BY " + safeOrderCol + " " + safeDir;

                using (var cmd = new SqlCommand(sql, conn))
                using (var da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                    return dt;
                }
            }
        }
        catch (Exception ex) { throw new Exception("Error en GetTableTiempoMuerto.", ex); }
    }

    // ============== Lookups / Getters específicos ==============

    /// <summary>
    /// Llena 'descripcion' y 'idDepartamento' desde TM.id (JOIN Departamento).
    /// </summary>
    public void GetTiempoMuertoById()
    {
        try
        {
            using (var con = new SqlConnection(cadena))
            using (var cmd = new SqlCommand(@"
                SELECT  TM.idDepartamento,
                        DP.Departamento AS DepartamentoNombre,
                        TM.color,
                        TM.colorHexadecimal,
                        TM.alarma
                FROM dbo.TiemposMuertos AS TM
                INNER JOIN dbo.Departamento AS DP ON DP.ID = TM.idDepartamento
                WHERE TM.id = @id", con))
            {
                cmd.Parameters.AddWithValue("@id", id);
                con.Open();
                using (var reader = cmd.ExecuteReader(CommandBehavior.SingleRow))
                {
                    if (reader.HasRows && reader.Read())
                    {
                        idDepartamento = reader["idDepartamento"] != DBNull.Value ? Convert.ToInt32(reader["idDepartamento"]) : 0;
                        descripcion = reader["DepartamentoNombre"] != DBNull.Value ? reader["DepartamentoNombre"].ToString() : string.Empty;
                        color = reader["color"] != DBNull.Value ? reader["color"].ToString() : string.Empty;
                        colorHexadecimal = reader["colorHexadecimal"] != DBNull.Value ? reader["colorHexadecimal"].ToString() : string.Empty;
                        alarma = reader["alarma"] != DBNull.Value && Convert.ToBoolean(reader["alarma"]);
                    }
                }
            }
        }
        catch (Exception ex) { throw new Exception("Error al obtener TiempoMuerto por id.", ex); }
    }

    /// <summary>
    /// Obtiene TM.id por NOMBRE de Departamento (compatibilidad).
    /// </summary>
    public void GetTiempoMuertoByDepartamento(string nombreDepartamento)
    {
        try
        {
            int deptoId = GetDepartamentoIdByNombre(nombreDepartamento);
            if (deptoId <= 0) { id = 0; return; }

            using (var con = new SqlConnection(cadena))
            using (var cmd = new SqlCommand("SELECT TOP 1 id FROM dbo.TiemposMuertos WHERE idDepartamento = @idDepartamento", con))
            {
                cmd.Parameters.AddWithValue("@idDepartamento", deptoId);
                con.Open();
                object o = cmd.ExecuteScalar();
                id = (o == null || o == DBNull.Value) ? 0 : Convert.ToInt64(o);
            }
        }
        catch (Exception ex) { throw new Exception("Error en GetTiempoMuertoByDepartamento(nombreDepartamento).", ex); }
    }

    // ============== Helpers privados ==============

    private int GetDepartamentoIdByNombre(string nombreDepartamento)
    {
        if (string.IsNullOrWhiteSpace(nombreDepartamento)) return 0;

        using (var con = new SqlConnection(cadena))
        using (var cmd = new SqlCommand(
            "SELECT TOP 1 ID FROM dbo.Departamento WHERE Departamento = @nombre", con))
        {
            cmd.Parameters.AddWithValue("@nombre", nombreDepartamento);
            con.Open();
            object o = cmd.ExecuteScalar();
            return (o == null || o == DBNull.Value) ? 0 : Convert.ToInt32(o);
        }
    }

    /// <summary>
    /// Mapea columnas permitidas para ORDER BY (evita SQLi). Acepta:
    /// "ID", "Descripcion", "Color", "ColorHexadecimal", "Alarma", "idDepartamento".
    /// </summary>
    private string MapSortColumn(string input)
    {
        if (string.IsNullOrWhiteSpace(input)) return "TM.id"; // default

        string col = input.Trim();
        if (col.Equals("ID", StringComparison.OrdinalIgnoreCase))               return "TM.id";
        if (col.Equals("Descripcion", StringComparison.OrdinalIgnoreCase))      return "DP.Departamento";
        if (col.Equals("Color", StringComparison.OrdinalIgnoreCase))            return "TM.color";
        if (col.Equals("ColorHexadecimal", StringComparison.OrdinalIgnoreCase)) return "TM.colorHexadecimal";
        if (col.Equals("Alarma", StringComparison.OrdinalIgnoreCase))           return "TM.alarma";
        if (col.Equals("idDepartamento", StringComparison.OrdinalIgnoreCase))   return "TM.idDepartamento";

        return "TM.id";
    }
}
