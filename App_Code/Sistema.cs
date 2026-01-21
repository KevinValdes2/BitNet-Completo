using System;
using System.Collections.Generic;
using System.Configuration;
using System.Web;
using System.Data;
using System.Data.SqlClient;

/// <summary>
/// Descripción breve de Configuracion
/// </summary>
public class Sistema
{
    //variables
    private string cadena;
    private string comando;

    //propiedades
    public string correoEmbarque { get; set; }
    public string smtp { get; set; }
    public string correoSmtp { get; set; }
    public string passSmtp { get; set; }
    public string alertas { get; set; }
    public bool impresionZPL { get; set; }
    public bool impresionServidor { get; set; }
    public bool impresionServer { get; set; }
    public string pathCarpetaImpresiones { get; set; }
    public bool reportarERP { get; set; }
    public string pathERP { get; set; }
    public string pathERPTemporal { get; set; }
    public int puerto { get; set; }
    public int intervaloReportesSegundos { get; set; }
    public int horasDeAjuste { get; set; }
    public Sistema()
    {
        cadena = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;
    }

    //metodo para modificar en la tabla
    public void modificar()
    {
        try
        {
            comando = "UPDATE Configuracion SET correoEmbarque = @correoE, smtp = @smtp, correoSmtp = @correoS, passSmtp = @pass, alertas = @alert" +
                ", impresionZPL = @impresionZPL, impresionServidor = @impresionServer, reportarERP = @reportarERP, puerto = @puerto, intervaloReportesSegundos = @intervaloReportesSegundos, horasDeAjuste = @horasDeAjuste";
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@correoE", correoEmbarque));
                    cmd.Parameters.Add(new SqlParameter("@smtp", smtp));
                    cmd.Parameters.Add(new SqlParameter("@correoS", correoSmtp));
                    cmd.Parameters.Add(new SqlParameter("@pass", passSmtp));
                    cmd.Parameters.Add(new SqlParameter("@alert", alertas));
                    cmd.Parameters.Add(new SqlParameter("@impresionZPL", impresionZPL));
                    cmd.Parameters.Add(new SqlParameter("@impresionServer", impresionServer));
                    cmd.Parameters.Add(new SqlParameter("@reportarERP", reportarERP));
                    cmd.Parameters.Add(new SqlParameter("@puerto", puerto));
                    cmd.Parameters.Add(new SqlParameter("@intervaloReportesSegundos", intervaloReportesSegundos));
                    cmd.Parameters.Add(new SqlParameter("@horasDeAjuste", horasDeAjuste));

                    int fila = cmd.ExecuteNonQuery();
                }
            }
        }
        catch (Exception ex)
        {
            throw (ex);
        }
    }

    public void ModificarPathImpresiones()
    {
        try
        {
            comando = "UPDATE Configuracion SET pathCarpetaImpresiones = @pathCarpetaImpresiones";
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@pathCarpetaImpresiones", pathCarpetaImpresiones));

                    int fila = cmd.ExecuteNonQuery();
                }
            }
        }
        catch (Exception ex)
        {
            throw (ex);
        }
    }

    public void ModificarPathERP()
    {
        try
        {
            comando = "UPDATE Configuracion SET pathERP = @pathERP";
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@pathERP", pathERP));

                    int fila = cmd.ExecuteNonQuery();
                }
            }
        }
        catch (Exception ex)
        {
            throw (ex);
        }
    }

    //metodo para buscar los datos de la configuracion
    public void buscar()
    {
        try
        {
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT * FROM Configuracion", conn))
                {
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                correoEmbarque = reader["correoEmbarque"].ToString();
                                smtp = reader["smtp"].ToString();
                                correoSmtp = reader["correoSmtp"].ToString();
                                passSmtp = reader["passSmtp"].ToString();
                                alertas = reader["alertas"].ToString();
                                impresionServer = bool.Parse(reader["impresionServidor"].ToString());
                                impresionZPL = bool.Parse(reader["impresionZPL"].ToString());
                                pathCarpetaImpresiones = reader["pathCarpetaImpresiones"].ToString();
                                reportarERP = bool.Parse(reader["reportarERP"].ToString());
                                pathERP = reader["pathERP"].ToString();
                                puerto = reader["puerto"] != DBNull.Value ? int.Parse(reader["puerto"].ToString()) : 0;
                                intervaloReportesSegundos = reader["intervaloReportesSegundos"] != DBNull.Value ? int.Parse(reader["intervaloReportesSegundos"].ToString()) : 0;
                                horasDeAjuste = reader["horasDeAjuste"] != DBNull.Value ? int.Parse(reader["horasDeAjuste"].ToString()) : 0;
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

    public void getImpresionPorZPL()
    {
        try
        {
            comando = "SELECT impresionZPL FROM configuracion";
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn))
                {
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {

                            reader.Read(); // Avanza al primer resultado
                            if (!reader.IsDBNull(0)) // Verifica si el valor no es nulo
                            {
                                impresionZPL = reader.GetBoolean(0);
                            }
                            else
                            {
                                // Si el valor es nulo
                                impresionZPL = false;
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

    //metodo para buscar los datos de la configuracion del sistema 
    public void buscarConfiguracionesImpresión()
    {
        try
        {
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT * FROM Configuracion", conn))
                {
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                impresionZPL = bool.Parse(reader["impresionZPL"].ToString());
                                impresionServidor = bool.Parse(reader["impresionServidor"].ToString());
                                pathCarpetaImpresiones = reader["pathCarpetaImpresiones"].ToString();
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
    //metodo para buscar los datos de la configuracion del sistema para ERP 
    public void buscarConfiguracionesERP()
    {
        try
        {
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT * FROM Configuracion", conn))
                {
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                reportarERP = bool.Parse(reader["reportarERP"].ToString());
                                pathERP = reader["pathERP"].ToString();
                                pathERPTemporal = reader["parthERPTemporal"].ToString();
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
}