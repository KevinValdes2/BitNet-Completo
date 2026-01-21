using System;
using System.Collections.Generic;
using System.Configuration;
using System.Web;
using System.Data;
using System.Data.SqlClient;

/// <summary>
/// Descripción breve de LogStdPack
/// </summary>
public class LogStdPack
{
    //variables
    private string cadena;
    private string comando;

    //propiedades
    public long id { get; set; }
    public long idWL { get; set; }
    public DateTime fecha { get; set; }
    public int idUsuario { get; set; }
    public int stdPackAnterior { get; set; }
    public int stdPackNuevo { get; set; }
    public int pzasTotalesLeidas { get; set; }
    public int pzasLeidasAlCambio { get; set; }


    public LogStdPack()
    {
        cadena = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;
    }
    //metodo para insertar en la tabla
    public void insert(long idWL, int stdAnterior, int stdNuevo, int pzasTotalesLeidasAlcambio, int pzasLeidasAlCambio, int usuarioLogStd)
    {
        try
        {
            comando = "INSERT INTO LogStdPack(idWl, fecha, idUsuario, stdPackAnterior, stdPackNuevo, pzasTotalesLeidas, pzasLeidasAlCambio) " +
                "VALUES(@id, GETDATE(), @idUsuario, @stdPackAnterior, @stdPackNuevo, @pzasTotalesLeidas, @pzasLeidasAlCambio); SELECT SCOPE_IDENTITY() AS id";
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@id", idWL));
                    cmd.Parameters.Add(new SqlParameter("@idUsuario", usuarioLogStd));
                    cmd.Parameters.Add(new SqlParameter("@stdPackAnterior", stdAnterior));
                    cmd.Parameters.Add(new SqlParameter("@stdPackNuevo", stdNuevo));
                    cmd.Parameters.Add(new SqlParameter("@pzasTotalesLeidas", pzasTotalesLeidasAlcambio));
                    cmd.Parameters.Add(new SqlParameter("@pzasLeidasAlCambio", pzasLeidasAlCambio));

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            while (reader.Read())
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


    //metodo para saber si se hicieron cambios en el StandarPack
    public DataTable obtenerCambiosStdPack(long idWL)
    {
        try
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT id, idWL, fecha, idUsuario, stdPackAnterior, stdPackNuevo, pzasTotalesLeidas, pzasLeidasAlCambio" +
                    " FROM LogStdPack WHERE idWL = @idWL Order by id desc", conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@idWL", idWL));
                    using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                    {
                        sda.Fill(dt);
                        int empty = 0;

                        if (dt.Rows.Count == empty)
                        {

                            return null;
                        }
                        else
                        {
                            return dt;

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

}