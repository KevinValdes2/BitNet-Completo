using System;
using System.Collections.Generic;
using System.Configuration;
using System.Web;
using System.Data;
using System.Data.SqlClient;

/// <summary>
/// Descripción breve de Excepciones
/// </summary>
public class Excepciones
{
    //variables
    private string cadena;
    private string comando;

    //propiedades
    public long id { get; set; }
    public int idCliente { get; set; }
    public string clave { get; set; }
    public string claveCliente { get; set; }
    public string claveCliente2 { get; set; }
    public string descripcion { get; set; }
    public int stdPack { get; set; }
    public string campo1 { get; set; }
    public string campo2 { get; set; }
    public string campo3 { get; set; }
    public bool activo { get; set; }
    public double peso { get; set; }
    public string unidad { get; set; }
    public double taraContenedor { get; set; }
    public string npContenedor { get; set; }
    public DateTime fechaAlta { get; set; }
    public DateTime fechaMod { get; set; }
    public string materialHandlingCode { get; set; }
    public string rfid { get; set; }
    public string imagen { get; set; }
    public string bin { get; set; }
    public int bolsa { get; set; }
    public string impBolsa { get; set; }
    public string zpl { get; set; }
    public string impresoraSingle { get; set; }
    public string zplBolsa { get; set; }
    public string impresoraMaster { get; set; }
    public string paquete { get; set; }
    public string noGage { get; set; }
    public string lectura { get; set; }
    public int linea { get; set; }

    public Excepciones()
    {
        cadena = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;
    }

    public void insertar()
    {
        try
        {
            comando = "INSERT INTO Excepciones(IDCliente, Clave, ClaveCliente, claveCliente2, Descripcion, StdPack, Campo1, Campo2, Campo3, Activo, Peso, unidad, FechaAlta, bolsa, impBolsa, ";
            comando += "taraContenedor, NpContenedor, materialHandlingCode, zpl, zplBolsa, paquete, noGage, impresoraSingle, impresoraMaster, linea, lectura) VALUES(@idCliente, @clave, @claveCliente, ";
            comando += "@cCliente2, @descripcion, @stdpack, @campo1, @campo2, @campo3, @activo, @peso, @unidad, GETDATE(), @bolsa, @imp, @tara, @np, @mat, @zpl, @zplB, @paquete, @noGage, ";
            comando += "@impSing, @impMast, @ln, @lec)";
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@idCliente", idCliente));
                    cmd.Parameters.Add(new SqlParameter("@clave", clave));
                    cmd.Parameters.Add(new SqlParameter("@claveCliente", claveCliente));
                    cmd.Parameters.Add(new SqlParameter("@cCliente2", claveCliente2));
                    cmd.Parameters.Add(new SqlParameter("@descripcion", descripcion));
                    cmd.Parameters.Add(new SqlParameter("@stdPack", stdPack));
                    cmd.Parameters.Add(new SqlParameter("@campo1", campo1));
                    cmd.Parameters.Add(new SqlParameter("@campo2", campo2));
                    cmd.Parameters.Add(new SqlParameter("@campo3", campo3));
                    cmd.Parameters.Add(new SqlParameter("@peso", peso));
                    cmd.Parameters.Add(new SqlParameter("@unidad", unidad));
                    cmd.Parameters.Add(new SqlParameter("@bolsa", bolsa));
                    cmd.Parameters.Add(new SqlParameter("@imp", impBolsa));
                    cmd.Parameters.Add(new SqlParameter("@activo", activo));
                    cmd.Parameters.Add(new SqlParameter("@tara", taraContenedor));
                    cmd.Parameters.Add(new SqlParameter("@np", npContenedor));
                    cmd.Parameters.Add(new SqlParameter("@mat", materialHandlingCode));
                    cmd.Parameters.Add(new SqlParameter("@zpl", zpl));
                    cmd.Parameters.Add(new SqlParameter("@zplB", zplBolsa));
                    cmd.Parameters.Add(new SqlParameter("@paquete", paquete));
                    cmd.Parameters.Add(new SqlParameter("@noGage", noGage));
                    //cmd.Parameters.Add(new SqlParameter("@rfid", rfid));
                    cmd.Parameters.Add(new SqlParameter("@impSing", impresoraSingle));
                    cmd.Parameters.Add(new SqlParameter("@impMast", impresoraMaster));
                    cmd.Parameters.Add(new SqlParameter("@lec", lectura));
                    cmd.Parameters.Add(new SqlParameter("@ln", linea));

                    int filasAfectadas = cmd.ExecuteNonQuery();

                }
            }
        }
        catch (Exception ex)
        {

            throw (ex);
        }
    }

    public void modificar()
    {
        try
        {
            comando = "UPDATE Excepciones SET IDCliente = @idCliente, Clave = @clave, ClaveCliente = @claveCliente, ClaveCliente2 = @cCliente, Descripcion = @descripcion, StdPack = @stdPack,";
            comando += " Campo1 = @campo1, Campo2 = @campo2, Campo3 = @campo3, Activo = @activo, Peso = @peso, Unidad = @unidad, FechaUltimaMod = GETDATE(), ";
            comando += "taraContenedor = @tara, NpContenedor = @np, materialHandlingCode = @mat, bolsa = @bolsa, impBolsa = @imp, zpl = @zpl,";
            comando += " zplBolsa = @zplB, paquete = @paquete, noGage = @noGage, impresoraSingle = @impSing, impresoraMaster = @impMast, lectura = @lec WHERE ID = @id";
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@idCliente", idCliente));
                    cmd.Parameters.Add(new SqlParameter("@clave", clave));
                    cmd.Parameters.Add(new SqlParameter("@claveCliente", claveCliente));
                    cmd.Parameters.Add(new SqlParameter("@cCliente", claveCliente2));
                    cmd.Parameters.Add(new SqlParameter("@descripcion", descripcion));
                    cmd.Parameters.Add(new SqlParameter("@stdPack", stdPack));
                    cmd.Parameters.Add(new SqlParameter("@campo1", campo1));
                    cmd.Parameters.Add(new SqlParameter("@campo2", campo2));
                    cmd.Parameters.Add(new SqlParameter("@campo3", campo3));
                    cmd.Parameters.Add(new SqlParameter("@activo", activo));
                    cmd.Parameters.Add(new SqlParameter("@peso", peso));
                    cmd.Parameters.Add(new SqlParameter("@unidad", unidad));
                    cmd.Parameters.Add(new SqlParameter("@tara", taraContenedor));
                    cmd.Parameters.Add(new SqlParameter("@np", npContenedor));
                    cmd.Parameters.Add(new SqlParameter("@mat", materialHandlingCode));
                    //cmd.Parameters.Add(new SqlParameter("@rfid", rfid));
                    cmd.Parameters.Add(new SqlParameter("@bolsa", bolsa));
                    cmd.Parameters.Add(new SqlParameter("@imp", impBolsa));
                    cmd.Parameters.Add(new SqlParameter("@zpl", zpl));
                    cmd.Parameters.Add(new SqlParameter("@zplB", zplBolsa));
                    cmd.Parameters.Add(new SqlParameter("@paquete", paquete));
                    cmd.Parameters.Add(new SqlParameter("@noGage", noGage));
                    cmd.Parameters.Add(new SqlParameter("@impSing", impresoraSingle));
                    cmd.Parameters.Add(new SqlParameter("@impMast", impresoraMaster));
                    cmd.Parameters.Add(new SqlParameter("@lec", lectura));
                    cmd.Parameters.Add(new SqlParameter("@id", id));

                    int filasAfectadas = cmd.ExecuteNonQuery();

                }
            }
        }
        catch (Exception ex)
        {

            throw (ex);
        }
    }

    public void eliminar()
    {
        try
        {
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("DELETE Excepciones WHERE ID = @id", conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@id", id));

                    int filasAfectadas = cmd.ExecuteNonQuery();

                }
            }
        }
        catch (Exception ex)
        {

            throw (ex);
        }
    }

    public bool existeExcepcion()
    {
        try
        {
            comando = "SELECT ID FROM Excepciones WHERE Clave = @clave AND ClaveCliente = @ccliente AND linea = @ln ORDER BY ID DESC";
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@clave", clave));
                    cmd.Parameters.Add(new SqlParameter("@ccliente", claveCliente));
                    cmd.Parameters.Add(new SqlParameter("@ln", linea));

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                id = long.Parse(reader["ID"].ToString());
                            }
                            return true;
                        }
                        else
                        {
                            return false;
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            throw(ex);
        }
    }

    //metodo para obtener los datos necesarios
    public void obtenerExcepcion()
    {
        try
        {
            comando = "SELECT * FROM Excepciones WHERE linea = @ln AND Clave = @clave AND ClaveCliente = @ccliente";
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@ln", linea));
                    cmd.Parameters.Add(new SqlParameter("@clave", clave));
                    cmd.Parameters.Add(new SqlParameter("@ccliente", claveCliente));
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                impresoraSingle = reader["impresoraSingle"].ToString();
                                zplBolsa = reader["zplBolsa"].ToString();
                                impresoraMaster = reader["impresoraMaster"].ToString();
                                noGage = reader["noGage"].ToString();
                                impBolsa = reader["impBolsa"].ToString();
                            }
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            throw(ex);
        }
    }

}