using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;

/// <summary>
/// Servicio/Modelo para dbo.TiemposMuertosCodigos:
/// id, idTiempoMuerto (nullable), codigo, descripcion, esControlado, toleranciaMin
/// </summary>
public class TiempoMuertoCodigo
{
    private readonly string _cadena;

    // ======= Modelo =======
    public int Id { get; set; }
    public int? IdTiempoMuerto { get; set; }   // NULL cuando es "CONTROLADO"
    public string Codigo { get; set; }
    public string Descripcion { get; set; }
    public bool EsControlado { get; set; }
    public int? ToleranciaMin { get; set; }

    private static readonly HashSet<string> _colsOrdenPermitidas = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
    {
        "id", "idTiempoMuerto", "codigo", "descripcion", "esControlado", "toleranciaMin"
    };

    public TiempoMuertoCodigo()
    {
        _cadena = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;
    }

    // ===================== CRUD =====================

    public void Insertar()
    {
        const string sql = @"
            INSERT INTO dbo.TiemposMuertosCodigos (idTiempoMuerto, codigo, descripcion, esControlado, toleranciaMin)
            VALUES (@idTiempoMuerto, @codigo, @descripcion, @esControlado, @toleranciaMin);";

        var ps = new[]
        {
            new SqlParameter("@idTiempoMuerto", SqlDbType.Int)  { Value = (object)(IdTiempoMuerto.HasValue ? (object)IdTiempoMuerto.Value : DBNull.Value) },
            new SqlParameter("@codigo",         SqlDbType.VarChar, 50) { Value = (object)(Codigo ?? (object)DBNull.Value) },
            new SqlParameter("@descripcion",    SqlDbType.VarChar, 50) { Value = (object)(Descripcion ?? (object)DBNull.Value) },
            new SqlParameter("@esControlado",   SqlDbType.Bit)   { Value = EsControlado },
            new SqlParameter("@toleranciaMin",  SqlDbType.Int)   { Value = (object)(ToleranciaMin.HasValue ? (object)ToleranciaMin.Value : DBNull.Value) }
        };

        EjecutarNonQuery(sql, ps);
    }

    public void Update()
    {
        const string sql = @"
            UPDATE dbo.TiemposMuertosCodigos
               SET idTiempoMuerto = @idTiempoMuerto,
                   codigo        = @codigo,
                   descripcion   = @descripcion,
                   esControlado  = @esControlado,
                   toleranciaMin = @toleranciaMin
             WHERE id = @id;";

        var ps = new[]
        {
            new SqlParameter("@idTiempoMuerto", SqlDbType.Int) { Value = (object)(IdTiempoMuerto.HasValue ? (object)IdTiempoMuerto.Value : DBNull.Value) },
            new SqlParameter("@codigo",         SqlDbType.VarChar, 50) { Value = (object)(Codigo ?? (object)DBNull.Value) },
            new SqlParameter("@descripcion",    SqlDbType.VarChar, 50) { Value = (object)(Descripcion ?? (object)DBNull.Value) },
            new SqlParameter("@esControlado",   SqlDbType.Bit)  { Value = EsControlado },
            new SqlParameter("@toleranciaMin",  SqlDbType.Int)  { Value = (object)(ToleranciaMin.HasValue ? (object)ToleranciaMin.Value : DBNull.Value) },
            new SqlParameter("@id",             SqlDbType.Int)  { Value = Id }
        };

        EjecutarNonQuery(sql, ps);
    }

    public void Eliminar()
    {
        const string sql = "DELETE FROM dbo.TiemposMuertosCodigos WHERE id = @id;";
        var ps = new[] { new SqlParameter("@id", SqlDbType.Int) { Value = Id } };
        EjecutarNonQuery(sql, ps);
    }

    public void GetById()
    {
        const string sql = @"
            SELECT id, idTiempoMuerto, codigo, descripcion, esControlado, toleranciaMin
            FROM dbo.TiemposMuertosCodigos
            WHERE id = @id;";
        var ps = new[] { new SqlParameter("@id", SqlDbType.Int) { Value = Id } };

        using (var rdr = EjecutarReader(sql, ps))
        {
            if (rdr.Read())
            {
                Id             = rdr["id"] != DBNull.Value ? Convert.ToInt32(rdr["id"]) : 0;
                IdTiempoMuerto = rdr["idTiempoMuerto"] == DBNull.Value ? (int?)null : Convert.ToInt32(rdr["idTiempoMuerto"]);
                Codigo         = rdr["codigo"] != DBNull.Value ? Convert.ToString(rdr["codigo"]) : null;
                Descripcion    = rdr["descripcion"] != DBNull.Value ? Convert.ToString(rdr["descripcion"]) : null;
                EsControlado   = rdr["esControlado"] != DBNull.Value && Convert.ToBoolean(rdr["esControlado"]);
                ToleranciaMin  = rdr["toleranciaMin"] == DBNull.Value ? (int?)null : Convert.ToInt32(rdr["toleranciaMin"]);
            }
        }
    }

    // ===================== Consultas de catálogo =====================

    public DataTable GetTableByOrder(string filtro, string ord, string dir)
    {
        var col = _colsOrdenPermitidas.Contains(ord ?? "") ? ord : "id";
        var direccion = string.Equals(dir, "ASC", StringComparison.OrdinalIgnoreCase) ? "ASC" : "DESC";
        var safeFiltro = string.IsNullOrWhiteSpace(filtro) ? "" : " " + filtro + " ";

        var sql = "SELECT id, idTiempoMuerto, codigo, descripcion, esControlado, toleranciaMin " +
                  "FROM dbo.TiemposMuertosCodigos WHERE id > 0 " + safeFiltro +
                  " ORDER BY " + col + " " + direccion + ";";

        return EjecutarDataTable(sql, null);
    }

    public DataTable GetTableByIdTiempoMuerto(int idTiempoMuerto)
    {
        const string sql = "SELECT id, idTiempoMuerto, codigo, descripcion, esControlado, toleranciaMin FROM dbo.TiemposMuertosCodigos WHERE idTiempoMuerto = @idTiempoMuerto;";
        var ps = new[] { new SqlParameter("@idTiempoMuerto", SqlDbType.Int) { Value = idTiempoMuerto } };
        return EjecutarDataTable(sql, ps);
    }

    public DataTable GetByTMuertoAndCodigo()
    {
        const string sql = @"
            SELECT id, idTiempoMuerto, codigo, descripcion, esControlado, toleranciaMin
              FROM dbo.TiemposMuertosCodigos
             WHERE idTiempoMuerto = @idTiempoMuerto
               AND codigo LIKE '%' + @codigo + '%';";

        var ps = new[]
        {
            new SqlParameter("@idTiempoMuerto", SqlDbType.Int) { Value = (object)(IdTiempoMuerto.HasValue ? (object)IdTiempoMuerto.Value : DBNull.Value) },
            new SqlParameter("@codigo", SqlDbType.VarChar, 50) { Value = (object)(Codigo ?? (object)DBNull.Value) }
        };

        return EjecutarDataTable(sql, ps);
    }

    public bool ExisteCodigo(string codigo)
    {
        const string sql = "SELECT TOP 1 1 FROM dbo.TiemposMuertosCodigos WHERE codigo = @codigo;";
        var ps = new[] { new SqlParameter("@codigo", SqlDbType.VarChar, 50) { Value = codigo } };
        return EjecutarExiste(sql, ps);
    }

    public bool ExisteCodigo(string codigo, int excludeId)
    {
        const string sql = @"
            SELECT TOP 1 1
              FROM dbo.TiemposMuertosCodigos
             WHERE codigo = @codigo
               AND (@excludeId = 0 OR id <> @excludeId);";

        var ps = new[]
        {
            new SqlParameter("@codigo", SqlDbType.VarChar, 50) { Value = codigo },
            new SqlParameter("@excludeId", SqlDbType.Int) { Value = excludeId }
        };

        return EjecutarExiste(sql, ps);
    }

    public bool ExisteCodigoByTiempoMuerto(int tiempoMuerto)
    {
        const string sql = "SELECT TOP 1 1 FROM dbo.TiemposMuertosCodigos WHERE idTiempoMuerto = @idTiempoMuerto;";
        var ps = new[] { new SqlParameter("@idTiempoMuerto", SqlDbType.Int) { Value = tiempoMuerto } };
        return EjecutarExiste(sql, ps);
    }

    // ===================== Helpers ADO.NET =====================

    private void EjecutarNonQuery(string sql, SqlParameter[] parametros)
    {
        using (var conn = new SqlConnection(_cadena))
        using (var cmd = new SqlCommand(sql, conn))
        {
            if (parametros != null) cmd.Parameters.AddRange(parametros);
            conn.Open();
            cmd.ExecuteNonQuery();
        }
    }

    private SqlDataReader EjecutarReader(string sql, SqlParameter[] parametros)
    {
        var conn = new SqlConnection(_cadena);
        var cmd = new SqlCommand(sql, conn);
        if (parametros != null) cmd.Parameters.AddRange(parametros);
        conn.Open();
        return cmd.ExecuteReader(CommandBehavior.CloseConnection);
    }

    private DataTable EjecutarDataTable(string sql, SqlParameter[] parametros)
    {
        var dt = new DataTable();
        using (var conn = new SqlConnection(_cadena))
        using (var cmd = new SqlCommand(sql, conn))
        {
            if (parametros != null) cmd.Parameters.AddRange(parametros);
            using (var da = new SqlDataAdapter(cmd))
            {
                da.Fill(dt);
            }
        }
        return dt;
    }

    private object EjecutarScalar(string sql, SqlParameter[] parametros)
    {
        using (var conn = new SqlConnection(_cadena))
        using (var cmd = new SqlCommand(sql, conn))
        {
            if (parametros != null) cmd.Parameters.AddRange(parametros);
            conn.Open();
            return cmd.ExecuteScalar();
        }
    }

    private bool EjecutarExiste(string sql, SqlParameter[] parametros)
    {
        object val = EjecutarScalar(sql, parametros);
        return val != null && val != DBNull.Value;
    }

    // ======= Wrappers de compatibilidad opcionales =======
    // Útiles si aún tienes llamadas con nombres antiguos mientras migras el código.

    // [Obsolete("Usa ExisteCodigo(codigo)")]
    // public bool ExisteCodigoDescanso(string codigo) => ExisteCodigo(codigo);

    // [Obsolete("Usa ExisteCodigo(codigo, excludeId)")]
    // public bool ExisteCodigoDescanso(string codigo, int excludeId) => ExisteCodigo(codigo, excludeId);

    // [Obsolete("Usa GetTableByIdTiempoMuerto(idTiempoMuerto)")]
    // public DataTable GetTableByIdDescanso(int idDescanso) => GetTableByIdTiempoMuerto(idDescanso);
}
