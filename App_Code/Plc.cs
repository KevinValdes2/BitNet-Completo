using System;
using System.Collections.Generic;
using System.Configuration;
using System.Web;
using System.Data;
using System.Data.SqlClient;
using System.Text;

/// <summary>
/// Descripción breve de Plc
/// </summary>
public class Plc
{
    // --- Constantes de status en texto ---
    private const string STATUS_CORRECTO = "CORRECTO";
    private const string STATUS_FALTA_CONFIGURACION = "FALTA CONFIGURACION";
    private const string STATUS_SIN_DATOS = "SIN DATOS";
    private const string STATUS_VACIO = "VACIO";


    //variables
    private string cadena;
    private string comando;

    //propiedades
    public long id { get; set; }
    public int senal { get; set; }
    public int machine { get; set; } //IdLinea
    public string status { get; set; } // Ahora VARCHAR: "CORRECTO", "FALTA CONFIGURACION", "SIN DATOS"
    public string descripcion { get; set; } //descripcion
    public DateTime fecha { get; set; } //fecha de escritura del PLC
    public string estatusImpresion { get; set; } // estatus de impresion de ese fin de ciclo
    public long idWL { get; set; } //id de worklis
    public DateTime fechaImp { get; set; } //fecha de impresion de ese fin de ciclo

    public Plc()
    {
        cadena = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;
    }

    public DataTable GetRegistroPlcPendiente(int variablePLC, long idWL, string machineName)
    {
        DataTable dt = new DataTable();

        try
        {
            string query = @"
                SELECT TOP 1 
                    id,
                    fechaCreacion,
                    variable,
                    senal,
                    status,
                    descripcion,
                    estatusImpresion,
                    idWL,
                    fechaImpresion
                FROM PLC_P5
                WHERE variable = @variablePLC
                  AND senal = 1
                  AND status = @statusCorrecto
                  AND estatusImpresion = 'PENDIENTE'
                  AND idWL = @idWL
                  AND maquina = @machineName
                ORDER BY id ASC";

            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@variablePLC", variablePLC);
                    cmd.Parameters.AddWithValue("@idWL", idWL);
                    cmd.Parameters.AddWithValue("@statusCorrecto", STATUS_CORRECTO);
                    cmd.Parameters.AddWithValue("@machineName", machineName);

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }
            }
        }
        catch (Exception)
        {
            throw;
        }

        return dt;
    }

    public void UpdateEstatusImpresionById(string estatusImpresion, long idRegistroPlc, long idWL)
    {
        try
        {
            comando = "UPDATE PLC_P5 SET estatusImpresion = @estatusImpresion, fechaImpresion = GETDATE(), idWL = @idWL WHERE id = @idRegistroPlc";
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@estatusImpresion", estatusImpresion));
                    cmd.Parameters.Add(new SqlParameter("@idRegistroPlc", idRegistroPlc));
                    cmd.Parameters.Add(new SqlParameter("@idWL", idWL));
                    cmd.ExecuteNonQuery();
                }
            }
        }
        catch (Exception ex)
        {
            throw (ex);
        }
    }

    public DataTable ObtenerUltimoSucesoPorMaquina(string nombreMaquina)
    {
        try
        {
            string comando = @"
                SELECT TOP 1 id, FechaSuceso, Descripcion
                FROM PLC_P5_Sucesos
                WHERE Maquina = @nombreMaquina
                ORDER BY FechaSuceso DESC";

            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@nombreMaquina", nombreMaquina));

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        return dt;
                    }
                }
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public string ObtenerMachineNamePorIdLinea(int idLinea)
    {
        try
        {
            string comando = "SELECT machineName FROM Linea WHERE id = @idLinea";

            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn))
                {
                    cmd.Parameters.AddWithValue("@idLinea", idLinea);
                    object result = cmd.ExecuteScalar();
                    return (result != null && result != DBNull.Value) ? result.ToString() : string.Empty;
                }
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public DataRow ObtenerSucesoPorLineaYWL(int idLinea, int idWL)
    {
        string maquina = ObtenerMachineNamePorIdLinea(idLinea);
        if (string.IsNullOrEmpty(maquina)) return null;

        try
        {
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();

                string sql = @"
                            ;WITH ultimo AS (
                                SELECT TOP 1 
                                    p.id,
                                    p.fechaCreacion,
                                    p.idSuceso,
                                    p.[status]
                                FROM dbo.PLC_P5 AS p
                                WHERE p.maquina = @maquina
                                ORDER BY p.fechaCreacion DESC, p.id DESC
                            )
                            SELECT s.id, s.FechaSuceso, s.Descripcion
                            FROM ultimo AS u
                            JOIN dbo.PLC_P5_Sucesos AS s
                                ON s.id = u.idSuceso
                            WHERE u.[status] <> @sCorrecto;";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@maquina", maquina);
                    cmd.Parameters.AddWithValue("@sCorrecto", STATUS_CORRECTO);

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        return dt.Rows.Count > 0 ? dt.Rows[0] : null;
                    }
                }
            }
        }
        catch (Exception)
        {
            throw;
        }
    }

    public int ContarRegistrosConError(string pMachineName, int pVariable, long? idWl)
    {
        try
        {
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                string sql = @"
                SELECT COUNT(1)
                FROM dbo.PLC_P5
                WHERE maquina = @maquina
                  AND (variable = @variable OR variable IS NULL)
                  AND status IN (@sFaltaCfg, @sSinDatos)
                  AND (idWL = @idWl OR idWL IS NULL);";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@maquina", pMachineName);
                    cmd.Parameters.AddWithValue("@variable", pVariable);
                    cmd.Parameters.AddWithValue("@idWl", (object)idWl ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@sFaltaCfg", STATUS_FALTA_CONFIGURACION);
                    cmd.Parameters.AddWithValue("@sSinDatos", STATUS_SIN_DATOS);

                    object result = cmd.ExecuteScalar();
                    return (result != null && result != DBNull.Value) ? Convert.ToInt32(result) : 0;
                }
            }
        }
        catch
        {
            throw;
        }
    }

    // Devuelve el listado de "golpes con error" (status = 'FALTA CONFIGURACION' o 'SIN DATOS').
    // Si idWl es null, ignora el filtro por idWL.
    public DataTable ObtenerRegistrosConError(string pMachineName, int pVariable, long? pIdWl)
    {
        try
        {
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();

                string sql = @"
                SELECT PLC_P5.*,
                       PLC_P5_Sucesos.descripcion AS descripcionError
                FROM PLC_P5
                LEFT JOIN PLC_P5_Sucesos ON PLC_P5_Sucesos.id = PLC_P5.idSuceso
                WHERE PLC_P5.maquina = @machineName
                  AND PLC_P5.status IN (@sFaltaCfg, @sSinDatos)
                  AND (PLC_P5.idWL = @idWl OR PLC_P5.idWL IS NULL)
                  AND (PLC_P5.variable = @variable OR PLC_P5.variable IS NULL)
                ORDER BY PLC_P5.fechaCreacion ASC;";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@machineName", pMachineName);
                    cmd.Parameters.AddWithValue("@variable", pVariable);
                    cmd.Parameters.AddWithValue("@idWl", (object)pIdWl ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@sFaltaCfg", STATUS_FALTA_CONFIGURACION);
                    cmd.Parameters.AddWithValue("@sSinDatos", STATUS_SIN_DATOS);

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        return dt;
                    }
                }
            }
        }
        catch
        {
            throw;
        }
    }

    // Actualiza status='CORRECTO', idWL=@idWl y Resuelto=1 para una lista de IDs en PLC_P5.
    // Regresa el número de filas afectadas.
    public int MarcarRegistrosEstatus2ComoResueltosPorIds(long idWl, IList<int> ids)
    {
        if (ids == null || ids.Count == 0)
        {
            return 0; // Nada que actualizar
        }

        try
        {
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();

                // Construimos parámetros @id0, @id1, ... para el IN()
                StringBuilder inParams = new StringBuilder();
                for (int i = 0; i < ids.Count; i++)
                {
                    if (i > 0) inParams.Append(",");
                    inParams.Append("@id").Append(i);
                }

                string sql = @"
                UPDATE dbo.PLC_P5
                SET [status] = @sCorrecto,
                    idWL     = @idWl,
                    Resuelto = 1
                WHERE id IN (" + inParams.ToString() + @");";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@idWl", idWl);
                    cmd.Parameters.AddWithValue("@sCorrecto", STATUS_CORRECTO);

                    for (int i = 0; i < ids.Count; i++)
                    {
                        cmd.Parameters.AddWithValue("@id" + i, ids[i]);
                    }

                    int rows = cmd.ExecuteNonQuery();
                    return rows;
                }
            }
        }
        catch
        {
            throw;
        }
    }

    public DataTable ConfiguracionCorrectaDeMoldeDeNumeroDePartes(long idWorkList, out bool esConfiguracionCorrecta)
    {
        esConfiguracionCorrecta = false;

        try
        {
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();

                string sql = @"
                SELECT 
                    w.id                   AS IdWorkList,
                    w.workList             AS NumeroParteWorkList,
                    p.Clave                AS NumeroParteProducto,
                    p.molde                AS MoldeProducto,
                    m.tool                 AS ToolMolde,
                    m.cavity               AS Cavity,
                    -- Banderas de diagnóstico
                    CASE 
                        WHEN p.molde IS NOT NULL AND p.molde <> '' 
                        THEN CAST(1 AS bit) ELSE CAST(0 AS bit) 
                    END AS TieneMoldeAsignadoProducto,
                    CASE 
                        WHEN m.tool IS NOT NULL 
                        THEN CAST(1 AS bit) ELSE CAST(0 AS bit) 
                    END AS MoldeExisteEnCatalogo,
                    CASE 
                        WHEN m.cavity IS NOT NULL AND m.cavity <> '0' 
                        THEN CAST(1 AS bit) ELSE CAST(0 AS bit) 
                    END AS CavityConfigurado,
                    -- Regla final:
                    CASE 
                        WHEN p.molde IS NOT NULL AND p.molde <> '' 
                         AND m.tool IS NOT NULL 
                         AND m.cavity IS NOT NULL AND m.cavity <> '0'
                        THEN CAST(1 AS bit) ELSE CAST(0 AS bit) 
                    END AS EsConfiguracionCorrecta
                FROM dbo.WorkList  AS w
                JOIN dbo.Producto  AS p ON p.Clave = w.workList
                LEFT JOIN dbo.Moldes AS m ON m.tool  = p.molde
                WHERE w.id = @idWorkList;";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.Add("@idWorkList", SqlDbType.BigInt).Value = idWorkList;

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        if (dt.Rows.Count > 0)
                        {
                            object val = dt.Rows[0]["EsConfiguracionCorrecta"];
                            esConfiguracionCorrecta = (val != DBNull.Value) && System.Convert.ToBoolean(val);
                        }

                        return dt;
                    }
                }
            }
        }
        catch
        {
            throw;
        }
    }

    public DataTable ObtenerLineasConMismoMachineNamePorIdEstacion_Unica(int idLinea, out bool esParejaUnica)
    {
        esParejaUnica = false;

        try
        {
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();

                string sql = @";
WITH refMN AS (
    SELECT machineName
    FROM dbo.Linea
    WHERE id = @idLinea
)
SELECT 
    l.id,
    l.variablePLC,
    l.lado,
    l.idWLWorking,
    l.machineName
FROM dbo.Linea AS l
CROSS JOIN refMN
WHERE 
    (
        l.machineName = refMN.machineName
        OR (l.machineName IS NULL AND refMN.machineName IS NULL)
    )
    AND l.id <> @idLinea
    AND 2 = (
        SELECT COUNT(*)
        FROM dbo.Linea AS x
        WHERE
            (x.machineName = refMN.machineName
             OR (x.machineName IS NULL AND refMN.machineName IS NULL))
    )
ORDER BY l.id;";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@idLinea", idLinea);

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        // Debe regresar exactamente 1 registro (la “pareja” del id dado)
                        esParejaUnica = (dt.Rows.Count == 1);

                        return dt;
                    }
                }
            }
        }
        catch
        {
            throw;
        }
    }

// NUEVO: marca registros como VACIO y (opcional) asocia la WL, marca Resuelto=1
public int MarcarRegistrosComoVacioPorIds(long idWl, IList<int> ids)
{
    if (ids == null || ids.Count == 0)
    {
        return 0;
    }

    try
    {
        using (SqlConnection conn = new SqlConnection(cadena))
        {
            conn.Open();

            // Construimos parámetros @id0, @id1, ... para el IN()
            StringBuilder inParams = new StringBuilder();
            for (int i = 0; i < ids.Count; i++)
            {
                if (i > 0) inParams.Append(",");
                inParams.Append("@id").Append(i);
            }

            string sql = @"
                UPDATE dbo.PLC_P5
                SET [status] = @sVacio,
                    idWL     = @idWl,
                    Resuelto = 1
                WHERE id IN (" + inParams.ToString() + @");";

            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@idWl", idWl);
                cmd.Parameters.AddWithValue("@sVacio", STATUS_VACIO);

                for (int i = 0; i < ids.Count; i++)
                {
                    cmd.Parameters.AddWithValue("@id" + i, ids[i]);
                }

                int rows = cmd.ExecuteNonQuery();
                return rows;
            }
        }
    }
    catch
    {
        throw;
    }
}


}
