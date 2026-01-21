using System;
using System.Collections.Generic;
using System.Configuration;
using System.Web;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

/// <summary>
/// Descripción breve de SubProceso
/// </summary>
public class SubProceso
{
    //variables
    private string cadenaDeConexion;

    public SubProceso()
    {
        cadenaDeConexion = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;
    }

///Este metodo por medio del ID que se le pasa en el URL de la pagina, traera el campo "numero", este valor es el ID de la linea en BAAN
public int getSubProcesoLinea(int id)
{
    try
    {
        using (SqlConnection sqlConnection = new SqlConnection(cadenaDeConexion))
        {
            sqlConnection.Open();
            string query = @"
                SELECT numero 
                FROM Linea 
                WHERE id = @id;
            ";

            using (SqlCommand sqlCommand = new SqlCommand(query, sqlConnection))
            {
                sqlCommand.Parameters.AddWithValue("@id", id);
                object result = sqlCommand.ExecuteScalar();
                if (result != null && result != DBNull.Value)
                {
                    return Convert.ToInt32(result);
                }
                else
                {
                    // Puedes decidir retornar 0 o lanzar una excepción en caso de no encontrar el registro.
                    return 0;
                }
            }
        }
    }
    catch (Exception ex)
    {
        throw new Exception("Error al obtener el número de línea.", ex);
    }
}



public int existeEtiqueta(int subProceso, int idUsuarioSP1, string orden, int consecutivo)
{
    try
    {
        using (SqlConnection sqlConnection = new SqlConnection(cadenaDeConexion))
        {
            sqlConnection.Open();
            string query = @"
                SELECT COUNT(*) 
                FROM LogScrap
                WHERE tipo = 'Leida' 
                  AND orden = @orden 
                  AND consecutivo = @consecutivo 
                  AND subProceso IS NULL;
            ";

            using (SqlCommand sqlCommand = new SqlCommand(query, sqlConnection))
            {
                sqlCommand.Parameters.AddWithValue("@orden", orden);
                sqlCommand.Parameters.AddWithValue("@consecutivo", consecutivo);

                int registros = Convert.ToInt32(sqlCommand.ExecuteScalar());
                return registros;
            }
        }
    }
    catch (Exception ex)
    {
        throw new Exception("Error al verificar la existencia de la etiqueta.", ex);
    }
}


public int updateSubProceso(int subProceso, int idUsuarioSP1, string orden, int consecutivo)
{
    try
    {
        int filasAfectadas = 0;
        using (SqlConnection sqlConnection = new SqlConnection(cadenaDeConexion))
        {
            sqlConnection.Open();

            string query = @"
                UPDATE LogScrap
                SET subProceso = @subProceso, 
                    fechaSP1 = CURRENT_TIMESTAMP, 
                    idUsuarioSP1 = @idUsuarioSP1
                WHERE tipo = 'Leida' 
                  AND orden = @orden 
                  AND consecutivo = @consecutivo
                  AND subProceso IS NULL;
            ";

            using (SqlCommand sqlCommand = new SqlCommand(query, sqlConnection))
            {
                sqlCommand.Parameters.AddWithValue("@subProceso", subProceso);
                sqlCommand.Parameters.AddWithValue("@idUsuarioSP1", idUsuarioSP1);
                sqlCommand.Parameters.AddWithValue("@orden", orden);
                sqlCommand.Parameters.AddWithValue("@consecutivo", consecutivo);

                filasAfectadas = sqlCommand.ExecuteNonQuery();
            }
        }
        return filasAfectadas;
    }
    catch (Exception ex)
    {
        throw new Exception("Error al actualizar el subproceso.", ex);
    }
}

public string descripcionDeNparteByClave(string claveNParte)
{
    try
    {
        using (SqlConnection sqlConnection = new SqlConnection(cadenaDeConexion))
        {
            sqlConnection.Open();
            
            string query = @"
                SELECT TOP 1 Descripcion
                FROM Producto
                WHERE Clave = @Clave
            ";
            
            using (SqlCommand sqlCommand = new SqlCommand(query, sqlConnection))
            {
                sqlCommand.Parameters.AddWithValue("@Clave", claveNParte);

                object result = sqlCommand.ExecuteScalar();
                
                if (result != null && result != DBNull.Value)
                {
                    return result.ToString();
                }
                else
                {
                    return string.Empty;
                }
            }
        }
    }
    catch (Exception ex)
    {
        throw new Exception("Error al obtener la descripción de la Nparte.", ex);
    }
}
public int piezasValidadasByOrden(string Orden)
{
    try
    {
        using (SqlConnection sqlConnection = new SqlConnection(cadenaDeConexion))
        {
            sqlConnection.Open();
            
            string query = @"
                SELECT COUNT(*) AS piezasValidadas
                FROM LogScrap
                WHERE orden = @Orden
                  AND tipo = 'Leida'
                  AND subProceso IS NOT NULL
            ";
            
            using (SqlCommand sqlCommand = new SqlCommand(query, sqlConnection))
            {
                sqlCommand.Parameters.AddWithValue("@Orden", Orden);

                object result = sqlCommand.ExecuteScalar();
                
                if (result != null && result != DBNull.Value)
                {
                    return Convert.ToInt32(result);
                }
                else
                {
                    return 0;
                }
            }
        }
    }
    catch (Exception ex)
    {
        throw new Exception("Error al obtener la cantidad de piezas validadas por orden.", ex);
    }
}

public DataRow getInfoToOrdenByNorden(string nOrden)
{
    DataTable dt = new DataTable();

    try
    {
        string comando = @"SELECT orden, nParte, cantidad, linea, fechaAlta, estatus, 
                                  prod_Start_date, prod_delv_date, line_wkst, line_plnt, 
                                  id_usuario, numeroCompania, stdpack, id, qty_backf, 
                                  qty_deliv, estatusQA
                           FROM Ordenes
                           WHERE orden = @ordenParametro";
        using (SqlConnection conn = new SqlConnection(cadenaDeConexion))
        {
            conn.Open();
            using (SqlCommand cmd = new SqlCommand(comando, conn))
            {
                cmd.Parameters.AddWithValue("@ordenParametro", nOrden);
                using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                {
                    adapter.Fill(dt);
                }
            }
        }

        if (dt.Rows.Count > 0)
            return dt.Rows[0];
        else
            return null;
    }
    catch (Exception ex)
    {
        // Manejar o registrar la excepción según sea necesario
        throw;
    }
}










}