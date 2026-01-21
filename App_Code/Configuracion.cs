using System;
using System.Collections.Generic;
using System.Configuration;
using System.Web;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

/// <summary>
/// Descripción breve de Configuracion
/// </summary>
public class Configuracion
{
    //variables
    private string cadenaDeConexion;

    public Configuracion()
    {
        cadenaDeConexion = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;
    }

    ///El otro ajuste de hora se usa desde la clase Reportes.
    public int obtenerAjusteDeHoras()
    {
        int AjusteDeHoras = 0; // Valor predeterminado
        string query = "SELECT horasDeAjuste FROM Configuracion";

        try
        {
            using (SqlConnection sqlConnection = new SqlConnection(cadenaDeConexion))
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

}