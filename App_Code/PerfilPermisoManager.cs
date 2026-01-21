using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

public class PerfilPermisoManager
{
    private readonly string _cadena;

    public PerfilPermisoManager()
    {
        _cadena = ConfigurationManager
            .ConnectionStrings["conexion"]
            .ConnectionString;
    }

    /// <summary>
    /// Devuelve todos los permisos, con su categoría.
    /// </summary>
    public DataTable GetAllPermisos()
    {
        const string sql = @"
        SELECT id, nombre, descripcion, categoria
        FROM Permisos
        ORDER BY categoria, nombre";

        return EjecutarDataTable(sql, null);
    }

    /// <summary>
    /// Obtiene todos los permisos asignados a un perfil.
    /// </summary>
    public DataTable GetPermisosPorPerfil(int perfilId)
    {
        const string sql = @"
            SELECT p.id, p.nombre, p.descripcion, p.categoria
            FROM perfil_permiso pp
            INNER JOIN Permisos p ON pp.permiso_id = p.id
            WHERE pp.perfil_id = @perfilId";

        var param = new[] {
            new SqlParameter("@perfilId", SqlDbType.Int) { Value = perfilId }
        };
        return EjecutarDataTable(sql, param);
    }

    /// <summary>
    /// Asigna un permiso a un perfil.
    /// </summary>
    public bool AddPermiso(int perfilId, int permisoId)
    {
        const string sql = @"
            INSERT INTO perfil_permiso (perfil_id, permiso_id)
            VALUES (@perfilId, @permisoId)";

        return ExecuteNonQuery(sql, new[]
        {
            new SqlParameter("@perfilId", SqlDbType.Int) { Value = perfilId },
            new SqlParameter("@permisoId", SqlDbType.Int) { Value = permisoId }
        }) > 0;
    }

    /// <summary>
    /// Elimina la asignación de un permiso a un perfil.
    /// </summary>
    public bool RemovePermiso(int perfilId, int permisoId)
    {
        const string sql = @"
            DELETE FROM perfil_permiso
            WHERE perfil_id = @perfilId
              AND permiso_id = @permisoId";

        return ExecuteNonQuery(sql, new[]
        {
            new SqlParameter("@perfilId", SqlDbType.Int) { Value = perfilId },
            new SqlParameter("@permisoId", SqlDbType.Int) { Value = permisoId }
        }) > 0;
    }

    /// <summary>
    /// Reemplaza todos los permisos de un perfil por la lista indicada.
        /// </summary>
    public void SetPermisos(int perfilId, IEnumerable<int> nuevosPermisos)
    {
        using (var conn = new SqlConnection(_cadena))
        {
            conn.Open();  // ← abrir primero la conexión

            using (var tran = conn.BeginTransaction())
            using (var cmd  = conn.CreateCommand())
            {
                cmd.Connection  = conn;
                cmd.Transaction = tran;

                // 1) Borro las asignaciones actuales
                cmd.CommandText = "DELETE FROM perfil_permiso WHERE perfil_id = @perfilId";
                cmd.Parameters.Add(new SqlParameter("@perfilId", SqlDbType.Int) { Value = perfilId });
                cmd.ExecuteNonQuery();
                cmd.Parameters.Clear();

                // 2) Inserto los nuevos
                cmd.CommandText = @"
                    INSERT INTO perfil_permiso (perfil_id, permiso_id)
                    VALUES (@perfilId, @permisoId)";
                cmd.Parameters.Add(new SqlParameter("@perfilId", SqlDbType.Int) { Value = perfilId });
                var permisoParam = cmd.Parameters.Add("@permisoId", SqlDbType.Int);

                foreach (var permisoId in nuevosPermisos)
                {
                    permisoParam.Value = permisoId;
                    cmd.ExecuteNonQuery();
                }

                // 3) Confirmo la transacción
                tran.Commit();
            }
        }
    }

    // === MÉTODOS AUXILIARES ===

    private DataTable EjecutarDataTable(string sql, SqlParameter[] pars)
    {
        var dt = new DataTable();
        using (var conn = new SqlConnection(_cadena))
        using (var cmd  = new SqlCommand(sql, conn))
        {
            if (pars != null) cmd.Parameters.AddRange(pars);
            using (var da = new SqlDataAdapter(cmd))
                da.Fill(dt);
        }
        return dt;
    }

    private int ExecuteNonQuery(string sql, SqlParameter[] pars)
    {
        using (var conn = new SqlConnection(_cadena))
        using (var cmd  = new SqlCommand(sql, conn))
        {
            if (pars != null) cmd.Parameters.AddRange(pars);
            conn.Open();
            return cmd.ExecuteNonQuery();
        }
    }
}
