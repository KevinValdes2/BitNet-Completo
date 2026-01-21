    using System;
    using System.Collections.Generic;
    using System.Configuration;
    using System.Web;
    using System.Data;
    using System.Data.SqlClient;
    using System.Linq;

    /// <summary>
    /// Descripción breve de ArchivosZPL
    /// </summary>
    public class ArchivosZPL
    {
    //variables
    private string cadenaDeConexion;

    public ArchivosZPL()
    {
        cadenaDeConexion = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;
    }

    public void registrarEtiquetaImpresa(
    int idWorkList,
    string tipoEtiqueta,
    string nombreArchivo,
    string contenido,
    DateTime fechaCreacion,
    string nParte,
    string orden,
    string consecutivo,
    string serial,
    string metodoDeOrigen)
    {
        try
        {
            using (SqlConnection sqlConnection = new SqlConnection(cadenaDeConexion))
            {
                sqlConnection.Open();

                string query = @"
                    INSERT INTO archivosZPL 
                    (idWorkList, tipoEtiqueta, nombreArchivo, contenido, fechaCreacion, nParte, orden, consecutivo, serial, metodoDeOrigen)
                    VALUES 
                    (@idWorkList, @tipoEtiqueta, @nombreArchivo, @contenido, @fechaCreacion, @nParte, @orden, @consecutivo, @serial, @metodoDeOrigen)";

                using (SqlCommand sqlCommand = new SqlCommand(query, sqlConnection))
                {
                    sqlCommand.Parameters.AddWithValue("@idWorkList", idWorkList);
                    sqlCommand.Parameters.AddWithValue("@tipoEtiqueta", tipoEtiqueta);
                    sqlCommand.Parameters.AddWithValue("@nombreArchivo", nombreArchivo);
                    sqlCommand.Parameters.AddWithValue("@contenido", contenido);
                    sqlCommand.Parameters.AddWithValue("@fechaCreacion", fechaCreacion);
                    sqlCommand.Parameters.AddWithValue("@nParte", nParte);
                    sqlCommand.Parameters.AddWithValue("@orden", orden);
                    sqlCommand.Parameters.AddWithValue("@consecutivo", consecutivo);
                    sqlCommand.Parameters.AddWithValue("@serial", serial);
                    sqlCommand.Parameters.AddWithValue("@metodoDeOrigen", metodoDeOrigen);

                    sqlCommand.ExecuteNonQuery();
                }
            }
        }
        catch (SqlException sqlEx)
        {
            string mensajeError = string.Format(
                "ArchivosZPL.cs: Error al registrar la etiqueta impresa. Código SQL: {0} - {1}",
                sqlEx.Number,
                sqlEx.Message);
            throw new Exception(mensajeError, sqlEx);
        }
        catch (Exception ex)
        {
            string mensajeError = string.Format(
                "ArchivosZPL.cs: Error inesperado al registrar la etiqueta impresa. {0}",
                ex.Message);
            throw new Exception(mensajeError, ex);
        }

    }

public bool ExisteRegistroZPL(string orden, string tipoEtiqueta, string numeroFinal)
{
    try
    {
        using (SqlConnection sqlConnection = new SqlConnection(cadenaDeConexion))
        {
            sqlConnection.Open();

            // Construir la cláusula WHERE base
            string whereClause = "orden = @orden AND tipoEtiqueta = @tipoEtiqueta";

            if (tipoEtiqueta.Equals("STDPACK", StringComparison.OrdinalIgnoreCase))
            {
                // Compara el fragmento final de 'serial'
                whereClause += " AND SUBSTRING(serial, 7, LEN(serial) - 6) = @numeroFinal";
            }
            else
            {
                // Compara el campo 'consecutivo'
                whereClause += " AND consecutivo = @numeroFinal";
            }

            // Contar registros que cumplan la condición
            string query = "SELECT COUNT(1) FROM archivosZPL WHERE " + whereClause;

            using (SqlCommand sqlCommand = new SqlCommand(query, sqlConnection))
            {
                sqlCommand.Parameters.AddWithValue("@orden", orden);
                sqlCommand.Parameters.AddWithValue("@tipoEtiqueta", tipoEtiqueta);
                sqlCommand.Parameters.AddWithValue("@numeroFinal", numeroFinal);

                object result = sqlCommand.ExecuteScalar();
                int count = (result != null) ? Convert.ToInt32(result) : 0;
                return count > 0;
            }
        }
    }
    catch (SqlException sqlEx)
    {
        string mensajeError = string.Format(
            "ArchivosZPL.cs: Error al comprobar existencia. Código SQL: {0} - {1}",
            sqlEx.Number,
            sqlEx.Message);
        throw new Exception(mensajeError, sqlEx);
    }
    catch (Exception ex)
    {
        string mensajeError = string.Format(
            "ArchivosZPL.cs: Error inesperado al comprobar existencia. {0}",
            ex.Message);
        throw new Exception(mensajeError, ex);
    }
}

public bool ExisteArchivoPorNombre(string nombreArchivoExacto)
{
    try 
    {
        using (SqlConnection sqlConnection = new SqlConnection(cadenaDeConexion))
        {
            sqlConnection.Open();
            // Buscamos si existe algun registro con ese nombre de archivo especifico
            string query = "SELECT COUNT(1) FROM archivosZPL WHERE nombreArchivo = @nombre";
            
            using (SqlCommand cmd = new SqlCommand(query, sqlConnection))
            {
                cmd.Parameters.AddWithValue("@nombre", nombreArchivoExacto);
                int count = (int)cmd.ExecuteScalar();
                return count > 0;
            }
        }
    }
    catch (Exception ex)
    {
        // En caso de error, retornamos false para no bloquear el flujo, 
        // aunque lo ideal sería registrar el error.
        return false; 
    }
}

public DataTable getDataZplFromTable(string orden, string tipoEtiqueta, string consecutivo)
{
    DataTable dt = new DataTable();
    try
    {
        using (SqlConnection sqlConnection = new SqlConnection(cadenaDeConexion))
        {
            sqlConnection.Open();

            // Construir la cláusula WHERE base.
            string whereClause = "orden = @orden AND tipoEtiqueta = @tipoEtiqueta";

            // Ajustar la condición según el tipo de etiqueta.
            if (tipoEtiqueta.Equals("STDPACK", StringComparison.OrdinalIgnoreCase))
            {
                whereClause += " AND SUBSTRING(serial, 7, LEN(serial) - 6) = @consecutivo";
            }
            else
            {
                whereClause += " AND consecutivo = @consecutivo";
            }

            string query = "SELECT * FROM archivosZPL WHERE " + whereClause + " ORDER BY fechaCreacion DESC";

            using (SqlCommand sqlCommand = new SqlCommand(query, sqlConnection))
            {
                sqlCommand.Parameters.AddWithValue("@orden", orden);
                sqlCommand.Parameters.AddWithValue("@tipoEtiqueta", tipoEtiqueta);
                sqlCommand.Parameters.AddWithValue("@consecutivo", consecutivo);

                using (SqlDataAdapter adapter = new SqlDataAdapter(sqlCommand))
                {
                    adapter.Fill(dt);
                }
            }
        }
    }
    catch (SqlException sqlEx)
    {
        string mensajeError = string.Format(
            "ArchivosZPL.cs: Error al obtener datos. Código SQL: {0} - {1}",
            sqlEx.Number,
            sqlEx.Message);
        throw new Exception(mensajeError, sqlEx);
    }
    catch (Exception ex)
    {
        string mensajeError = string.Format(
            "ArchivosZPL.cs: Error inesperado al obtener datos. {0}",
            ex.Message);
        throw new Exception(mensajeError, ex);
    }
    return dt;
}









}