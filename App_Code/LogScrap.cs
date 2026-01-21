using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

/// <summary>
/// Descripción breve de LogScrap
/// </summary>
public class LogScrap {
    //variables
    private string cadena;
    private string comando;

    //propiedades
    public long id { get; set; }
    public int idScrap { get; set; }
    public int consecutivo { get; set; }
    public string tipo { get; set; }
    public int idUsuario { get; set; }
    public int estacion { get; set; }
    public DateTime fecha { get; set; }
    public int turno { get; set; }
    public long idWl { get; set; }
    public string orden { get; set; }
    public LogScrap() {
        cadena = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;
    }

    public void insertar() {
        try {
            comando = "INSERT INTO LogScrap(idScrap, tipo, idUsuario, estacion, fecha, turno, idWl, orden, consecutivo)";
            comando += " VALUES(@idScrap, @tipo, @user, @estacion, GETDATE(), @turno, @wl, @orden, @consecutivo); SELECT SCOPE_IDENTITY() AS id";
            using (SqlConnection conn = new SqlConnection(cadena)) {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn)) {
                    cmd.Parameters.Add(new SqlParameter("@idScrap", idScrap));
                    cmd.Parameters.Add(new SqlParameter("@tipo", tipo));
                    cmd.Parameters.Add(new SqlParameter("@user", idUsuario));
                    cmd.Parameters.Add(new SqlParameter("@estacion", estacion));
                    cmd.Parameters.Add(new SqlParameter("@turno", turno));
                    cmd.Parameters.Add(new SqlParameter("@wl", idWl));
                    cmd.Parameters.Add(new SqlParameter("@orden", orden));
                    cmd.Parameters.Add(new SqlParameter("@consecutivo", consecutivo));

                    using (SqlDataReader reader = cmd.ExecuteReader()) {
                        if (reader.HasRows) {
                            while (reader.Read()) {
                                id = long.Parse(reader["id"].ToString());
                            }
                        }
                    }
                }
            }
        } catch (Exception ex) { throw ex; }
    }

    // Se busca para ver si esta en scrap
    public bool BuscarConsecutivo(int esperado, long idWl, string orden) {
        string comando = @"
        SELECT consecutivo
        FROM LogScrap
        WHERE idWl = @idWl AND orden = @orden AND consecutivo = @consecutivo;
        ";

        try {
            using (SqlConnection conn = new SqlConnection(cadena)) {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn)) {
                    cmd.Parameters.Add(new SqlParameter("@idWl", idWl));
                    cmd.Parameters.Add(new SqlParameter("@consecutivo", esperado));
                    cmd.Parameters.Add(new SqlParameter("@orden", orden));

                    // Ejecutar consulta y verificar si hay resultados
                    object result = cmd.ExecuteScalar();
                    if (result != null && result != DBNull.Value) {
                        int count = Convert.ToInt32(result);
                        return count == esperado;
                    }
                    else {
                        return false; // No se encontraron filas que coincidan
                    }
                }
            }
        }
        catch (Exception ex) {
            throw ex;
        }
    }


    public DataTable obtenerEtiquetaDuplicada(int consecutivo, string orden, long worklist) {
        string comando = "SELECT * FROM LogScrap WHERE consecutivo = @consecutivo AND orden = @orden AND idWl = @idWl";
        DataTable dt = new DataTable();
        try {
            using (SqlConnection conn = new SqlConnection(cadena)) {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn)) {
                    cmd.Parameters.Add(new SqlParameter("@consecutivo", consecutivo));
                    cmd.Parameters.Add(new SqlParameter("@orden", orden));
                    cmd.Parameters.Add(new SqlParameter("@idWl", worklist));
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd)) {
                        da.Fill(dt);
                    }
                }
            }
        }
        catch (Exception ex) {
            throw ex;
        }
        return dt;
    }

    // Saber cuantas etiquetas scrap tiene la orden buscada
    public int ScrapPorOrden(string idWl) {
        string comando = @"
        SELECT COUNT(*) AS TotalScrap
        FROM LogScrap
        WHERE tipo = 'Scrap' AND idWl = @idWl;";

        int totalScrap = 0;
        try {
            using (SqlConnection conn = new SqlConnection(cadena)) {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn)) {
                    cmd.Parameters.Add(new SqlParameter("@idWl", idWl));
                    totalScrap = (int)cmd.ExecuteScalar();
                }
            }
        }
        catch (Exception ex) {
            // Es mejor manejar la excepción de manera más específica
            // y quizás registrar el error en lugar de lanzarlo directamente
            throw new Exception("Error al contar scrap", ex);
        }
        return totalScrap;
    }

    // Ver las piezas malas en la pagina de reportes de todas las lineas
    public DataTable PiezasMalasParaAPI()
    {
        string comando = @"
            SELECT 
                ls.estacion AS idLinea,
                COUNT(*) AS cuantos
            FROM 
                LogScrap AS ls
            WHERE 
                ls.idWl IN (
                    SELECT 
                        idWlWorking 
                    FROM 
                        Linea
                ) 
                AND (ls.tipo IS NULL OR ls.tipo = 'Scrap')
            GROUP BY 
                ls.estacion;
        ";

        DataTable dataTable = new DataTable();

        try
        {
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();

                SqlCommand cmd = new SqlCommand(comando, conn);
                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                adapter.Fill(dataTable);
            }
        }
        catch (Exception ex) { throw ex; }

        return dataTable;
    }

    public DataTable ObtenerEtiquetas(string param)
    {
        try
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                string query = @"
                SELECT TOP (200)
                    LS.fecha AS Fecha,
                    WL.workList AS NumeroParte,
                    WL.orden AS NumeroOrden,
                    L.linea AS Linea,
                    U.Nombre AS Usuario,
                    CONCAT(WL.workList, '/', WL.orden, '/P', LS.consecutivo) AS Consecutivo
                FROM 
                    LogScrap LS
                    INNER JOIN WorkList WL ON LS.idWl = WL.id
                    INNER JOIN Linea L ON LS.estacion = L.id
                    INNER JOIN seg.Usuario U ON LS.idUsuario = U.ID
                WHERE 
                    LS.tipo = 'Scrap' " + param + @"
                ORDER BY 
                    LS.fecha DESC";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                        return dt;
                    }
                }
            }
        }
        catch (Exception ex)
        {
            throw new Exception("Error al obtener las etiquetas.", ex);
        }
    }

    public DataTable ObtenerEtiquetasCorrectasReporte(string param)
    {
        try
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                string query = @"
                SELECT TOP (200)
                    LS.fecha AS Fecha,
                    WL.workList AS NumeroParte,
                    WL.orden AS NumeroOrden,
                    L.linea AS Linea,
                    U.Nombre AS Usuario,
                    CONCAT(WL.workList, '/', WL.orden, '/P', LS.consecutivo) AS Consecutivo
                FROM 
                    LogScrap LS
                    INNER JOIN WorkList WL ON LS.idWl = WL.id
                    INNER JOIN Linea L ON LS.estacion = L.id
                    INNER JOIN seg.Usuario U ON LS.idUsuario = U.ID
                WHERE 
                    LS.tipo = 'Leida' " + param + @"
                ORDER BY 
                    LS.fecha DESC";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                        return dt;
                    }
                }
            }
        }
        catch (Exception ex)
        {
            throw new Exception("Error al obtener las etiquetas.", ex);
        }
    }
}