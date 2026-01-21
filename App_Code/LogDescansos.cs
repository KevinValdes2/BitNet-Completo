using System;
using System.Collections.Generic;
using System.Configuration;
using System.Web;
using System.Data;
using System.Data.SqlClient;


/// <summary>
/// Descripción breve de LogDescansos
/// </summary>
public class LogDescansos
{
    //variables
    private string cadena;
    private string comando;

    //propiedades
    public long id { get; set; }
    public int descanso { get; set; }
    public int idUsuario { get; set; }
    public long idWl { get; set; }
    public int linea { get; set; }
    public DateTime horaInicio { get; set; }
    public DateTime horaFin { get; set; }
    public int turno { get; set; }
    public int IdCodigoDescanso { get; set; }
    public int idPerfilUsuarioDetencion { get; set; }

    
    
    public int obtenerAjusteDeHoras()
    {
        int AjusteDeHoras = 0; // Valor predeterminado
        string query = "SELECT horasDeAjuste FROM Configuracion";

        try
        {
            using (SqlConnection sqlConnection = new SqlConnection(cadena))
            {
                sqlConnection.Open();
                SqlCommand sqlCommand = new SqlCommand(query, sqlConnection);

                // Ejecuta la consulta y obtiene el valor
                var result = sqlCommand.ExecuteScalar();

                // Si el valor obtenido no es nulo o DBNull, lo convertimos
                if (result != null && result != DBNull.Value)
                {
                    AjusteDeHoras = Convert.ToInt32(result);
                }
            }
        }
        catch (Exception ex)
        {
            // Si ocurre un error, loguearlo o manejarlo según sea necesario
            Console.WriteLine("Error al obtener el AjusteDeHoras: " + ex.Message);
        }

        return AjusteDeHoras;
    }
    
    public LogDescansos()
    {
        cadena = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;
    }

    //metodo para insertar en la tabla
    public void insertar()
    {
        try
        {
            comando = "INSERT INTO LogDescanso(idDescanso, idUsuario, idWl, linea, horaInicio, turno) VALUES(@descanso, @user, @wl, @ln, GETDATE(), @turno)";
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@descanso", descanso));
                    cmd.Parameters.Add(new SqlParameter("@user", idUsuario));
                    cmd.Parameters.Add(new SqlParameter("@wl", idWl));
                    cmd.Parameters.Add(new SqlParameter("@ln", linea));
                    cmd.Parameters.Add(new SqlParameter("@turno", turno));

                    int filas = cmd.ExecuteNonQuery();
                }
            }
        }
        catch (Exception ex)
        {
            throw (ex);
        }
    }

    //metodo para actualizar la hora fin
    public void actualizarHoraFin()
    {
        try
        {
            comando = "UPDATE LogDescanso SET horaFin = GETDATE() WHERE id = @id";
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@id", id));

                    int fila = cmd.ExecuteNonQuery();
                }
            }
        }
        catch (Exception ex)
        {
            throw (ex);
        }
    }

    //metodo para obtener el ultimo id
    public void ultimoId()
    {
        try
        {
            comando = "SELECT TOP(1) id FROM LogDescanso ORDER BY id DESC";
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn))
                {
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            if (reader.Read())
                            {
                                id = long.Parse(reader["id"].ToString());
                            }
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            throw (ex);
        }
    }

    public DataTable getStartTimeRestById(string idRest)
    {
        try
        {
            DataTable dt = new DataTable();

            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                string query = @"
                                SELECT id, horaInicio 
                                FROM LogDescanso 
                                WHERE id = @idRest";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@idRest", idRest);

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
            throw ex;
        }
    }


    //metodo para obtener los tiempos muertos del dia
    public DataTable tiemposMuertos()
{
    try
    {
        DataTable dt = new DataTable();

        // Obtener el ajuste de horas
        int ajusteHoras = obtenerAjusteDeHoras();

        // Consulta SQL sin ajuste de horas
        comando = "SELECT TOP(10) A.horaInicio, A.horaFin, B.descripcion, C.workList, C.orden, D.Nombre FROM LogDescanso AS A ";
        comando += "JOIN Descansos AS B ON B.id = A.idDescanso ";
        comando += "JOIN WorkList AS C ON C.id = A.idWl ";
        comando += "JOIN seg.Usuario AS D ON D.id = A.idUsuario ";
        comando += "WHERE CONVERT(varchar, A.horaInicio, 103) = CONVERT(varchar, GETDATE(), 103) ";
        comando += "AND A.linea = @linea ORDER BY A.id DESC";

        using (SqlConnection conn = new SqlConnection(cadena))
        {
            conn.Open();
            using (SqlCommand cmd = new SqlCommand(comando, conn))
            {
                cmd.Parameters.Add(new SqlParameter("@linea", linea));
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);

                    // Aplicar el ajuste de horas a "horaInicio" y "horaFin"
                    foreach (DataRow row in dt.Rows)
                    {
                        if (row["horaInicio"] != DBNull.Value)
                        {
                            DateTime horaInicio = Convert.ToDateTime(row["horaInicio"]);
                            row["horaInicio"] = horaInicio.AddHours(ajusteHoras); // Restar el ajuste
                        }

                        if (row["horaFin"] != DBNull.Value)
                        {
                            DateTime horaFin = Convert.ToDateTime(row["horaFin"]);
                            row["horaFin"] = horaFin.AddHours(ajusteHoras); // Restar el ajuste
                        }
                    }

                    return dt;
                }
            }
        }
    }
    catch (Exception ex)
    {
        throw (ex);
    }
}

    //metodo para exportar la tabla
    public DataTable exportarTabla(long id)
    {
        try
        {
            DataTable dt = new DataTable();
            comando = "SELECT a.id, b.descripcion, c.Nombre, d.workList, d.orden, a.linea, a.horaInicio, a.horaFin, a.turno ";
            comando += "FROM LogDescanso AS a INNER JOIN Descansos AS b ON b.id = a.idDescanso INNER JOIN seg.Usuario AS c ";
            comando += "ON a.idUsuario = c.ID INNER JOIN WorkList AS d ON d.id = a.idWl WHERE a.ID > @id";

            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@id", id));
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

            throw (ex);
        }
    }
    public DataTable ObtenerTiempoMuertoPorDescanso(int lineaBuscar, DateTime fechaBuscar) {
        try {
            string comando = @"
            SELECT 
                SUM(CASE WHEN idDescanso = 1 THEN DATEDIFF(SECOND, horaInicio, horaFin) ELSE 0 END) AS mantenimiento,
                SUM(CASE WHEN idDescanso = 2 THEN DATEDIFF(SECOND, horaInicio, horaFin) ELSE 0 END) AS calidad,
                SUM(CASE WHEN idDescanso = 3 THEN DATEDIFF(SECOND, horaInicio, horaFin) ELSE 0 END) AS ingenieria,
                SUM(CASE WHEN idDescanso = 4 THEN DATEDIFF(SECOND, horaInicio, horaFin) ELSE 0 END) AS produccion
            FROM 
                LogDescanso
            WHERE 
                CAST(horaInicio AS DATE) = @fechaBuscar
                AND linea = @lineaBuscar;";

            using (SqlConnection conn = new SqlConnection(cadena)) {
                using (SqlCommand cmd = new SqlCommand(comando, conn)) {
                    cmd.Parameters.AddWithValue("@fechaBuscar", fechaBuscar.Date);
                    cmd.Parameters.AddWithValue("@lineaBuscar", lineaBuscar);

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    // Si el DataTable está vacío, agrega una fila con valores en 0
                    if (dt.Rows.Count == 0) {
                        DataRow row = dt.NewRow();
                        row["mantenimiento"] = 0;
                        row["calidad"] = 0;
                        row["ingenieria"] = 0;
                        row["produccion"] = 0;
                        dt.Rows.Add(row);
                    }
                    else {
                        // Asegurarse de que los valores NULL se conviertan a 0 en las columnas
                        foreach (DataColumn column in dt.Columns) {
                            foreach (DataRow row in dt.Rows) {
                                if (row.IsNull(column)) {
                                    row[column] = 0;
                                }
                            }
                        }
                    }

                    return dt;
                }
            }
        }
        catch (Exception ex) {
            throw new ApplicationException("Ocurrió un error al obtener los tiempos muertos por descanso.", ex);
        }
    }

    // Funcion utilizada para obtener el objeto por el id
    public void GetLogDescansoById()
    {
        try
        {
            using (SqlConnection con = new SqlConnection(cadena))
            {
                string query = "SELECT * FROM LogDescanso WHERE id = @id";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@id", id);
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        descanso = reader["idDescanso"] != DBNull.Value ? int.Parse(reader["idDescanso"].ToString()) : 0;
                        idUsuario = reader["idUsuario"] != DBNull.Value ? int.Parse(reader["idUsuario"].ToString()) : 0;
                        idWl = reader["idWl"] != DBNull.Value ? long.Parse(reader["idWl"].ToString()) : 0L;
                        linea = reader["linea"] != DBNull.Value ? int.Parse(reader["linea"].ToString()) : 0;
                        horaInicio = reader["horaInicio"] != DBNull.Value ? DateTime.Parse(reader["horaInicio"].ToString()) : DateTime.MinValue;
                        horaFin = reader["horaFin"] != DBNull.Value ? DateTime.Parse(reader["horaFin"].ToString()) : DateTime.MinValue;
                        turno = reader["turno"] != DBNull.Value ? int.Parse(reader["turno"].ToString()) : 0;
                        IdCodigoDescanso = reader["IdCodigoDescanso"] != DBNull.Value ? int.Parse(reader["IdCodigoDescanso"].ToString()) : 0;
                        idPerfilUsuarioDetencion = reader["idPerfilUsuarioDetencion"] != DBNull.Value ? int.Parse(reader["idPerfilUsuarioDetencion"].ToString()) : 0;
                    }
                }

            }
        }
        catch (Exception ex)
        {
            throw new Exception("Error al obtener el id", ex);
        }
    }

    //metodo para actualizar la hora fin
    public void UpdateIdUsuarioIdDescanso(int usuarioId, int descansoId)
    {
        try
        {
            comando = "UPDATE LogDescanso SET idDescanso = @idDescanso, idUsuario = @idUsuario WHERE id = @id";
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@idDescanso", descansoId));
                    cmd.Parameters.Add(new SqlParameter("@idUsuario", usuarioId));
                    cmd.Parameters.Add(new SqlParameter("@id", id));

                    int fila = cmd.ExecuteNonQuery();
                }
            }
        }
        catch (Exception ex)
        {
            throw (ex);
        }
    }

    //metodo para actualizar la hora fin
    public void UpdatePerfilUsuario(int idPerfilUsuarioDetenciones)
    {
        try
        {
            comando = "UPDATE LogDescanso SET idPerfilUsuarioDetencion = @idPerfilUsuarioDetencion WHERE id = @id";
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@idPerfilUsuarioDetencion", idPerfilUsuarioDetenciones));
                    cmd.Parameters.Add(new SqlParameter("@id", id));

                    int fila = cmd.ExecuteNonQuery();
                }
            }
        }
        catch (Exception ex)
        {
            throw (ex);
        }
    }

    //metodo para actualizar el codigo del tiempo muerto en logDesanso
    public void UpdateCodigoTiempoMuerto (int idCodigo)
    {
        try
        {
            comando = "UPDATE LogDescanso SET idCodigoDescanso = @idCodigoDescanso WHERE id = @id";
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@idCodigoDescanso", idCodigo));
                    cmd.Parameters.Add(new SqlParameter("@id", id));

                    int fila = cmd.ExecuteNonQuery();
                }
            }
        }
        catch (Exception ex)
        {
            throw (ex);
        }
    }
}