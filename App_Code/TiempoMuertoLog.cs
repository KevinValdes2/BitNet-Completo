using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

/// <summary>
/// BitNet – Tiempos Muertos (log) para dbo.TiemposMuertosLog
/// Esquema (2025):
///   id (PK, IDENTITY),
///   idWl, idLinea, turno (VARCHAR(50)),
///   idUsuarioInicial, fechaInicial, idTiempoMuerto,
///   idUsuarioFinal, idTiempoMuertoCodigo, fechaFinal
/// Compatible con C# 5.0 / .NET 4.x
/// </summary>
public class TiempoMuertoLog
{
    // ================== Campos privados ==================
    private string cadena;
    private string comando;

    // ================== Propiedades útiles ==================
    public int id { get; set; }
    public int idWl { get; set; }
    public int idLinea { get; set; }
    public int turno { get; set; } // se guarda como VARCHAR(50) en BD
    public int idUsuarioInicial { get; set; }
    public DateTime fechaInicial { get; set; }
    public int idTiempoMuerto { get; set; } // solo NO CONTROLADOS (CONTROLADOS = NULL)
    public int idUsuarioFinal { get; set; }
    public int idTiempoMuertoCodigo { get; set; }
    public DateTime fechaFinal { get; set; }

    public TiempoMuertoLog()
    {
        cadena = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;
    }

    // ================== Crear / Actualizar ==================

    /// <summary>
    /// Inicia un TM (fechaInicial = GETDATE()) y devuelve el ID insertado.
    /// Para CONTROLADOS pasa pIdTiempoMuerto=0 (se guarda NULL).
    /// </summary>
    public int IniciarTiempoMuerto(int pIdWl, int pIdLinea, int pIdUsuarioInicial, int pIdTiempoMuerto, int pTurno)
    {
        try
        {
            comando = @"
                INSERT INTO dbo.TiemposMuertosLog
                    (idWl, idLinea, turno, idUsuarioInicial, fechaInicial, idTiempoMuerto)
                OUTPUT INSERTED.id
                VALUES
                    (@idWl, @idLinea, @turno, @idUsuarioInicial, GETDATE(), @idTiempoMuerto);";

            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn))
                {
                    cmd.Parameters.AddWithValue("@idWl", pIdWl);
                    cmd.Parameters.AddWithValue("@idLinea", pIdLinea);
                    cmd.Parameters.Add("@turno", SqlDbType.VarChar, 50).Value = pTurno.ToString();
                    cmd.Parameters.AddWithValue("@idUsuarioInicial", pIdUsuarioInicial);
                    cmd.Parameters.Add("@idTiempoMuerto", SqlDbType.Int).Value =
                        (pIdTiempoMuerto > 0) ? (object)pIdTiempoMuerto : DBNull.Value;

                    object o = cmd.ExecuteScalar();
                    return (o != null && o != DBNull.Value) ? Convert.ToInt32(o) : 0;
                }
            }
        }
        catch (Exception ex)
        {
            throw new ApplicationException("Error al iniciar el tiempo muerto.", ex);
        }
    }

    /// <summary>
    /// Actualiza usuario inicial y código de TM (para CONTROLADOS al seleccionar).
    /// </summary>
    public void ActualizarUsuarioInicialYCodigo(int pId, int pIdUsuarioInicial, int pIdTiempoMuertoCodigo)
    {
        try
        {
            comando = @"
                UPDATE dbo.TiemposMuertosLog
                   SET idUsuarioInicial     = @idUsuarioInicial,
                       idTiempoMuertoCodigo = @idTiempoMuertoCodigo
                 WHERE id = @id;";

            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn))
                {
                    cmd.Parameters.AddWithValue("@id", pId);
                    cmd.Parameters.AddWithValue("@idUsuarioInicial", pIdUsuarioInicial);
                    cmd.Parameters.AddWithValue("@idTiempoMuertoCodigo", pIdTiempoMuertoCodigo > 0 ? pIdTiempoMuertoCodigo : 0);
                    cmd.ExecuteNonQuery();
                }
            }
        }
        catch (Exception ex)
        {
            throw new ApplicationException("Error al actualizar idUsuarioInicial e idTiempoMuertoCodigo.", ex);
        }
    }

    /// <summary>
    /// Cierra un TM: setea usuario final, código (si aplica) y fechaFinal = GETDATE().
    /// </summary>
    public void FinalizarTiempoMuerto(int pId, int pIdUsuarioFinal, int pIdTiempoMuertoCodigo)
    {
        try
        {
            comando = @"
                UPDATE dbo.TiemposMuertosLog
                   SET idUsuarioFinal       = @idUsuarioFinal,
                       idTiempoMuertoCodigo = @idTiempoMuertoCodigo,
                       fechaFinal           = GETDATE()
                 WHERE id = @id;";

            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn))
                {
                    cmd.Parameters.AddWithValue("@id", pId);
                    cmd.Parameters.AddWithValue("@idUsuarioFinal", pIdUsuarioFinal);
                    cmd.Parameters.AddWithValue("@idTiempoMuertoCodigo", pIdTiempoMuertoCodigo > 0 ? pIdTiempoMuertoCodigo : 0);
                    cmd.ExecuteNonQuery();
                }
            }
        }
        catch (Exception ex)
        {
            throw new ApplicationException("Error al finalizar el tiempo muerto.", ex);
        }
    }

    // ================== Consultas ==================

    /// <summary>
    /// Obtiene el TM abierto (sin fechaFinal) más reciente por línea.
    /// </summary>
    public bool ObtenerUltimoTiempoMuertoSinFechaFinal(int pIdLineaBuscar, out DateTime fechaInicialOut, out int idOut)
    {
        fechaInicialOut = DateTime.MinValue;
        idOut = 0;

        try
        {
            string sql = @"
                SELECT TOP(1) id, fechaInicial
                FROM dbo.TiemposMuertosLog
                WHERE idLinea = @idLinea AND fechaFinal IS NULL
                ORDER BY id DESC;";

            using (SqlConnection conn = new SqlConnection(cadena))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@idLinea", pIdLineaBuscar);
                conn.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        idOut = Convert.ToInt32(dr["id"]);
                        fechaInicialOut = dr["fechaInicial"] != DBNull.Value
                            ? Convert.ToDateTime(dr["fechaInicial"])
                            : DateTime.MinValue;
                        return true;
                    }
                }
            }
        }
        catch (Exception ex)
        {
            throw new ApplicationException("Error al obtener TM sin fecha final.", ex);
        }

        return false;
    }

    /// <summary>
    /// Carga todas las propiedades de esta instancia por id actual (this.id).
    /// </summary>
    public void GetTiempoMuertoById()
    {
        try
        {
            using (SqlConnection con = new SqlConnection(cadena))
            {
                string query = "SELECT * FROM dbo.TiemposMuertosLog WHERE id = @id";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@id", id);
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.HasRows && reader.Read())
                {
                    idWl = reader["idWl"] != DBNull.Value ? Convert.ToInt32(reader["idWl"]) : 0;
                    idLinea = reader["idLinea"] != DBNull.Value ? Convert.ToInt32(reader["idLinea"]) : 0;

                    if (reader["turno"] != DBNull.Value)
                    {
                        int t; turno = int.TryParse(reader["turno"].ToString(), out t) ? t : 0;
                    }
                    else turno = 0;

                    idUsuarioInicial = reader["idUsuarioInicial"] != DBNull.Value ? Convert.ToInt32(reader["idUsuarioInicial"]) : 0;
                    fechaInicial = reader["fechaInicial"] != DBNull.Value ? Convert.ToDateTime(reader["fechaInicial"]) : DateTime.MinValue;
                    idTiempoMuerto = reader["idTiempoMuerto"] != DBNull.Value ? Convert.ToInt32(reader["idTiempoMuerto"]) : 0;

                    idUsuarioFinal = reader["idUsuarioFinal"] != DBNull.Value ? Convert.ToInt32(reader["idUsuarioFinal"]) : 0;
                    idTiempoMuertoCodigo = reader["idTiempoMuertoCodigo"] != DBNull.Value ? Convert.ToInt32(reader["idTiempoMuertoCodigo"]) : 0;
                    fechaFinal = reader["fechaFinal"] != DBNull.Value ? Convert.ToDateTime(reader["fechaFinal"]) : DateTime.MinValue;
                }
            }
        }
        catch (Exception ex)
        {
            throw new ApplicationException("Error al obtener TM por id.", ex);
        }
    }

    /// <summary>
    /// Códigos CONTROLADOS (esControlado=1). Devuelve: id,codigo,descripcion,idTiempoMuerto,esControlado,toleranciaMin
    /// </summary>
    public DataTable ObtenerTiemposMuertosControlados()
    {
        try
        {
            DataTable dt = new DataTable();
            comando = @"
                SELECT id, codigo, descripcion, idTiempoMuerto, esControlado, toleranciaMin
                FROM dbo.TiemposMuertosCodigos WITH (NOLOCK)
                WHERE esControlado = 1
                ORDER BY codigo, descripcion;";
            using (SqlConnection conn = new SqlConnection(cadena))
            using (SqlDataAdapter da = new SqlDataAdapter(comando, conn))
            {
                da.Fill(dt); return dt;
            }
        }
        catch (Exception ex)
        {
            throw new ApplicationException("Error al obtener códigos CONTROLADOS.", ex);
        }
    }

    /// <summary>
    /// Códigos NO CONTROLADOS por categoría idTiempoMuerto.
    /// </summary>
    public DataTable ObtenerTiemposMuertosNoControladosPorCategoria(int pIdTiempoMuerto)
    {
        try
        {
            DataTable dt = new DataTable();
            comando = @"
                SELECT id, codigo, descripcion, idTiempoMuerto, esControlado, toleranciaMin
                FROM dbo.TiemposMuertosCodigos WITH (NOLOCK)
                WHERE ISNULL(esControlado,0)=0 AND idTiempoMuerto = @idTiempoMuerto
                ORDER BY codigo, descripcion;";
            using (SqlConnection conn = new SqlConnection(cadena))
            using (SqlCommand cmd = new SqlCommand(comando, conn))
            {
                cmd.Parameters.AddWithValue("@idTiempoMuerto", pIdTiempoMuerto);
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt); return dt;
                }
            }
        }
        catch (Exception ex)
        {
            throw new ApplicationException("Error al obtener códigos NO CONTROLADOS por categoría.", ex);
        }
    }

    /// <summary>
    /// Obtiene un código por id (para conocer toleranciaMin, etc.)
    /// </summary>
    public CodigoTmDto ObtenerCodigoPorId(int pIdCodigo)
    {
        try
        {
            comando = @"
                SELECT TOP 1 id, codigo, descripcion, idTiempoMuerto, esControlado, toleranciaMin
                FROM dbo.TiemposMuertosCodigos WITH (NOLOCK)
                WHERE id = @id;";
            using (SqlConnection conn = new SqlConnection(cadena))
            using (SqlCommand cmd = new SqlCommand(comando, conn))
            {
                cmd.Parameters.AddWithValue("@id", pIdCodigo);
                conn.Open();
                using (SqlDataReader rd = cmd.ExecuteReader())
                {
                    if (rd.Read())
                    {
                        return new CodigoTmDto
                        {
                            id = rd["id"] != DBNull.Value ? Convert.ToInt32(rd["id"]) : 0,
                            codigo = rd["codigo"] != DBNull.Value ? Convert.ToString(rd["codigo"]) : "",
                            descripcion = rd["descripcion"] != DBNull.Value ? Convert.ToString(rd["descripcion"]) : "",
                            idTiempoMuerto = rd["idTiempoMuerto"] != DBNull.Value ? Convert.ToInt32(rd["idTiempoMuerto"]) : 0,
                            esControlado = rd["esControlado"] != DBNull.Value && Convert.ToBoolean(rd["esControlado"]),
                            toleranciaMin = rd["toleranciaMin"] != DBNull.Value ? Convert.ToInt32(rd["toleranciaMin"]) : 0
                        };
                    }
                }
            }
        }
        catch (Exception ex)
        {
            throw new ApplicationException("Error al obtener el código por id.", ex);
        }
        return null;
    }

    // ====================== Utilidades ======================
public int ObtenerAjusteDeHoras()
{
    int ajuste = 0; // Valor por defecto si no existe la tabla o el registro
    const string query = "SELECT horasDeAjuste FROM Configuracion";

    try
    {
        using (SqlConnection sqlConnection = new SqlConnection(cadena))
        {
            sqlConnection.Open();
            using (SqlCommand sqlCommand = new SqlCommand(query, sqlConnection))
            {
                object result = sqlCommand.ExecuteScalar();
                if (result != null && result != DBNull.Value)
                    ajuste = Convert.ToInt32(result);
            }
        }
    }
    catch
    {
        // Puedes loguear si quieres, pero no romper la ejecución por este ajuste.
    }

    return ajuste;
}



    /// <summary>
    /// Lista TOP(10) de TM del día para la línea indicada.
    /// Devuelve las columnas que consume la plantilla: 
    ///   fechaInicial, fechaFinal, descripcion, workList, orden, Nombre
    /// Aplica el ajuste de horas de Configuracion.horasDeAjuste.
    /// </summary>
    public DataTable ListadoTiemposMuertosDelDia(int pIdLinea)
    {
        try
        {
            var dt = new DataTable();
            int ajusteHoras = ObtenerAjusteDeHoras();

            string sql = @"
            SELECT
                A.fechaInicial,
                A.fechaFinal,
                -- Si es CONTROLADO (A.idTiempoMuerto IS NULL), usar la descripción del CÓDIGO.
                -- Si NO es controlado, usar el Departamento.
                CASE 
                    WHEN A.idTiempoMuerto IS NULL THEN TMC.Codigo
                    ELSE DP.Departamento
                END AS descripcion,
                C.workList,
                C.orden,
                U.Nombre
            FROM dbo.TiemposMuertosLog AS A
            LEFT JOIN dbo.TiemposMuertos        AS TM  ON TM.id  = A.idTiempoMuerto
            LEFT JOIN dbo.Departamento          AS DP  ON DP.ID  = TM.idDepartamento
            LEFT JOIN dbo.TiemposMuertosCodigos AS TMC ON TMC.id = A.idTiempoMuertoCodigo
            JOIN dbo.WorkList                   AS C   ON C.id   = A.idWl
            LEFT JOIN seg.Usuario               AS U   ON U.ID   = A.idUsuarioInicial
            WHERE CONVERT(date, A.fechaInicial) = CONVERT(date, GETDATE())
              AND A.idLinea = @idLinea
            ORDER BY A.id DESC;";

            using (var conn = new SqlConnection(cadena))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add(new SqlParameter("@idLinea", pIdLinea));
                using (var da = new SqlDataAdapter(cmd))
                {
                    conn.Open();
                    da.Fill(dt);

                    // Ajuste de horas si aplica
                    if (dt.Columns.Contains("fechaInicial"))
                    {
                        foreach (DataRow row in dt.Rows)
                        {
                            if (row["fechaInicial"] != DBNull.Value)
                                row["fechaInicial"] = ((DateTime)row["fechaInicial"]).AddHours(ajusteHoras);
                            if (row["fechaFinal"] != DBNull.Value)
                                row["fechaFinal"] = ((DateTime)row["fechaFinal"]).AddHours(ajusteHoras);
                        }
                    }
                }
            }

            return dt;
        }
        catch (Exception ex)
        {
            throw new ApplicationException("Error al obtener tiempos muertos del día por línea.", ex);
        }
    }

    /// <summary>
    /// Retorna el método de autenticación para la línea indicada por id:
    /// "HUELLA" (prioridad), "QR" o "UsuarioYPass".
    /// Columnas huella y qr son VARCHAR con valores "SI"/"NO".
    /// </summary>
    public string ObtenerMetodoAutenticacionPorId(int id)
    {
        // Valor por defecto si algo no está configurado
        string metodo = "UsuarioYPass";

        try
        {
            using (var cn = new SqlConnection(cadena))
            using (var cmd = new SqlCommand(@"
                SELECT TOP (1)
                    CASE
                        WHEN UPPER(LTRIM(RTRIM(ISNULL(huella,'NO')))) = 'SI' THEN 'HUELLA'
                        WHEN UPPER(LTRIM(RTRIM(ISNULL(qr,'NO'))))     = 'SI' THEN 'QR'
                        ELSE 'UsuarioYPass'
                    END AS Metodo
                FROM dbo.Linea WITH (NOLOCK)
                WHERE id = @id;", cn))
            {
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;

                cn.Open();
                object o = cmd.ExecuteScalar();
                if (o != null && o != DBNull.Value)
                    metodo = Convert.ToString(o);
            }
        }
        catch
        {
            // Puedes loguear el error si tu proyecto tiene una clase de logs.
            // Se retorna "UsuarioYPass" por defecto ante cualquier excepción.
        }

        return metodo;
    }

    /// <summary>
    /// Obtiene (TOP 1) el usuario activo que coincide con credenciales y cuyo perfil
    /// esté permitido (Calidad o Administrador).
    /// </summary>
    /// <param name="pUsuario">Login/usuario.</param>
    /// <param name="pContrasena">Contraseña en BD.</param>
    /// <returns>DataTable con columnas: ID, Usuario, Nombre, Perfil (0 o 1 filas).</returns>
    public DataTable ObtenerUsuarioActivoPorCredencialesYPerfil(string pUsuario, string pContrasena)
    {
        try
        {
            DataTable dt = new DataTable();
            comando = @"
                        SELECT TOP (1)
                            u.ID,
                            u.Usuario,
                            u.Nombre,
                            p.Descripcion AS Perfil
                        FROM   seg.Usuario AS u WITH (NOLOCK)
                        INNER JOIN seg.Perfil  AS p WITH (NOLOCK) ON p.ID = u.IDperfil
                        WHERE  u.Usuario     = @Usuario
                        AND  u.Contrasena  = @Contrasena
                        AND  u.Activo      = 1
                        AND  p.Descripcion IN (N'Calidad', N'Administrador');";

            using (SqlConnection conn = new SqlConnection(cadena))
            using (SqlCommand cmd = new SqlCommand(comando, conn))
            {
                cmd.Parameters.AddWithValue("@Usuario", pUsuario);
                cmd.Parameters.AddWithValue("@Contrasena", pContrasena);

                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                    return dt;
                }
            }
        }
        catch (Exception ex)
        {
            throw new ApplicationException("Error al obtener usuario activo por credenciales y perfil.", ex);
        }
    }


/// <summary>
/// Obtiene (TOP 1) el usuario activo que coincide con el QR
/// y cuyo perfil esté permitido (Calidad o Administrador).
/// Retorna DataTable con columnas: ID, Usuario, Nombre, Perfil (0 o 1 filas).
/// </summary>
/// <param name="pQr">Código QR del usuario.</param>
public DataTable ObtenerUsuarioActivoPorQRyPerfil(string pQr)
{
    try
    {
        // Si prefieres no consultar cuando el parámetro viene vacío:
        if (string.IsNullOrWhiteSpace(pQr))
            return new DataTable();

        DataTable dt = new DataTable();
        comando = @"
            SELECT TOP (1)
                   u.ID,
                   u.Usuario,
                   u.Nombre,
                   p.Descripcion AS Perfil
            FROM   seg.Usuario AS u WITH (NOLOCK)
            INNER JOIN seg.Perfil  AS p WITH (NOLOCK) ON p.ID = u.IDperfil
            WHERE  LTRIM(RTRIM(u.QR)) = LTRIM(RTRIM(@QR))
              AND  u.Activo = 1
              AND  p.Descripcion IN (N'Calidad', N'Administrador');";

        using (SqlConnection conn = new SqlConnection(cadena))
        using (SqlCommand cmd = new SqlCommand(comando, conn))
        {
            cmd.CommandType = CommandType.Text;
            cmd.CommandTimeout = 15;

            // Ajusta el tamaño (128) al largo real de tu columna QR
            SqlParameter parQr = cmd.Parameters.Add("@QR", SqlDbType.VarChar, 128);
            parQr.Value = pQr.Trim();

            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                da.Fill(dt);
            }
        }

        return dt;
    }
    catch (Exception ex)
    {
        throw new ApplicationException("Error al obtener usuario activo por QR y perfil.", ex);
    }
}


    public static int RegistrarAccesoHuellaCalidad(int linea, string tipo)
    {
        // Asumimos 'linea' y 'tipo' ya vienen correctos
        string connStr = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;

        const string SQL_DESACTIVAR = @"
                                        UPDATE LoginHuella
                                        SET activo = 'NO'
                                        WHERE estacion = @linea AND tipo = @tipo AND activo = 'SI' OR activo IS NULL;";

        const string SQL_INSERTAR = @"
                                    INSERT INTO LoginHuella(estacion, fechaAlta, tipo)
                                    VALUES(@linea, GETDATE(), @tipo);
                                    SELECT CAST(SCOPE_IDENTITY() AS INT);";

        using (var conn = new SqlConnection(connStr))
        {
            conn.Open();
            using (var tx = conn.BeginTransaction(IsolationLevel.ReadCommitted))
            {
                try
                {
                    using (var cmdOff = new SqlCommand(SQL_DESACTIVAR, conn, tx))
                    {
                        cmdOff.CommandType = CommandType.Text;
                        cmdOff.CommandTimeout = 30;
                        cmdOff.Parameters.Add(new SqlParameter("@linea", SqlDbType.Int) { Value = linea });
                        cmdOff.Parameters.Add(new SqlParameter("@tipo", SqlDbType.NVarChar, 50) { Value = tipo.ToUpperInvariant() });
                        cmdOff.ExecuteNonQuery();
                    }

                    int nuevoId;
                    using (var cmdOn = new SqlCommand(SQL_INSERTAR, conn, tx))
                    {
                        cmdOn.CommandType = CommandType.Text;
                        cmdOn.CommandTimeout = 30;
                        cmdOn.Parameters.Add(new SqlParameter("@linea", SqlDbType.Int) { Value = linea });
                        cmdOn.Parameters.Add(new SqlParameter("@tipo", SqlDbType.NVarChar, 50) { Value = tipo.ToUpperInvariant() });
                        object scalar = cmdOn.ExecuteScalar();
                        nuevoId = (scalar != null && scalar != DBNull.Value) ? Convert.ToInt32(scalar) : 0;
                    }

                    tx.Commit();
                    return nuevoId;
                }
                catch
                {
                    try { tx.Rollback(); } catch { /* ignore */ }
                    throw; // preserva stack trace
                }
            }
        }
    }

// método para obtener el usuario que accedió con huella
public static int GetUsuarioActivoHuella(int linea, string tipo)
{
    // Validaciones rápidas
    if (linea <= 0 || string.IsNullOrWhiteSpace(tipo))
        return 0;

    try
    {
        var cs = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;
        using (var conn = new SqlConnection(cs))
        using (var cmd  = conn.CreateCommand())
        {
            cmd.CommandText = @"
                SELECT TOP (1) idUsuario
                FROM dbo.LoginHuella WITH (NOLOCK)
                WHERE estacion = @linea
                  AND idUsuario IS NOT NULL
                  AND tipo = @tipo
                  AND UPPER(LTRIM(RTRIM(ISNULL(activo,'NO')))) = 'SI';";
            cmd.CommandType = CommandType.Text;
            cmd.CommandTimeout = 15;

            cmd.Parameters.Add("@linea", SqlDbType.Int).Value = linea;
            cmd.Parameters.Add("@tipo",  SqlDbType.VarChar, 50).Value = tipo.Trim();

            conn.Open();
            object scalar = cmd.ExecuteScalar();

            if (scalar == null || scalar == DBNull.Value)
                return 0;

            // Id es INT en BD; Convert.ToInt32 maneja string/int de forma segura
            return Convert.ToInt32(scalar);
        }
    }
    catch (SqlException)
    {
        // Registra si tienes logger y relanza
        throw;
    }
    catch
    {
        throw;
    }
}

// método para desactivar el login con huella
public static void SetNoActivoLoginHuella(int linea, string tipo)
{
    // Validaciones rápidas para evitar hits innecesarios a la BD
    if (linea <= 0 || string.IsNullOrWhiteSpace(tipo))
        return;

    try
    {
        var cs = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;
        using (var conn = new SqlConnection(cs))
        using (var cmd  = conn.CreateCommand())
        {
            cmd.CommandText = @"
                UPDATE dbo.LoginHuella
                   SET activo = 'NO'
                 WHERE estacion = @linea
                   AND tipo     = @tipo
                   AND UPPER(LTRIM(RTRIM(ISNULL(activo,'NO')))) = 'SI';";
            cmd.CommandType = CommandType.Text;
            cmd.CommandTimeout = 15;

            cmd.Parameters.Add("@linea", SqlDbType.Int).Value = linea;
            // Ajusta 50 al tamaño real de la columna 'tipo'
            cmd.Parameters.Add("@tipo",  SqlDbType.VarChar, 50).Value = tipo.Trim();

            conn.Open();
            // Si quieres, puedes leer cuántas filas afectó:
            int filas = cmd.ExecuteNonQuery();
            // (opcional) log del conteo si tienes sistema de logs
        }
    }
    catch (SqlException)
    {
        // Log opcional
        throw; // conserva el stack trace
    }
    catch
    {
        throw;
    }
}

public DataTable ObtenerTiemposMuertosNoControladosPorUsuario(int idUsuario)
    {
        try
        {
            using (var con = new SqlConnection(cadena))
            using (var cmd = new SqlCommand(@"
        SELECT  C.id,
                C.codigo,
                C.descripcion,
                C.esControlado,
                C.toleranciaMin,
                TM.id            AS idTiempoMuerto,
                TM.idDepartamento,
                DP.Departamento  AS DepartamentoNombre
        FROM seg.Usuario              AS U
        LEFT JOIN dbo.Departamento    AS DP ON DP.ID = U.idDepartamento
        INNER JOIN dbo.TiemposMuertos AS TM ON TM.idDepartamento = DP.ID
        INNER JOIN dbo.TiemposMuertosCodigos AS C ON C.idTiempoMuerto = TM.id
        WHERE U.id = @idUsuario
          AND C.esControlado = 0
        ORDER BY C.codigo;", con))
            {
                cmd.Parameters.Add("@idUsuario", SqlDbType.Int).Value = idUsuario;
                using (var da = new SqlDataAdapter(cmd))
                {
                    var dt = new DataTable();
                    da.Fill(dt);
                    return dt;
                }
            }
        }
            catch (SqlException)
    {
        // Log opcional
        throw; // conserva el stack trace
    }
    catch
    {
        throw;
    }
}



    // ================== DTOs ==================
    public sealed class CodigoTmDto
    {
        public int id;
        public string codigo;
        public string descripcion;
        public int idTiempoMuerto;
        public bool esControlado;
        public int toleranciaMin;
    }
}