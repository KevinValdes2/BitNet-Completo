using System;
using System.Collections.Generic;
using System.Configuration;
using System.Web.Services;
using System.Data;
using System.Data.SqlClient;

/// <summary>
/// Summary description for Cliente
/// </summary>
public class Cliente
{
    //variables
    private string cadena;

    //propiedades
    public int id { get; set; }
    public string clave { get; set; }
    public string descripcion { get; set; }
    public string direccion1 { get; set; }
    public string direccion2 { get; set; }
    public string direccion3 { get; set; }
    public string direccion4 { get; set; }
    public string plantilla1 { get; set; }
    public string plantilla2 { get; set; }
    public string plantilla3 { get; set; }
    public string plantilla4 { get; set; }
    public string plantilla5 { get; set; }
    public string plantilla6 { get; set; }
    public string plantilla7 { get; set; }
    public string plantilla8 { get; set; }
    public string plantilla9 { get; set; }
    public bool infoGeneral { get; set; }
    public bool activo { get; set; }
    public string po { get; set; }
    public string plantCode { get; set; }
    public string materialCode { get; set; }
    public string strLoc1 { get; set; }
    public string lineFeedLoc2 { get; set; }
    public string docCode { get; set; }
    public string alterno { get; set; }

    //constructor
    public Cliente()
    {
        cadena = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;
    }

    //metodo insertar
    public void insertar()
    {
        try
        {
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("INSERT INTO Cliente(Clave, Descripcion, Direccion1, Direccion2, Direccion3, Direccion4, Plantilla1, Plantilla2, Plantilla3, Plantilla4, Plantilla5, Plantilla6, Plantilla7, Plantilla8, Plantilla9, InfoGeneral, Activo, PO, PlantCode, MaterialCode, strLoc1, lineFeedLoc2, docCode) VALUES(@clave, @descripcion, @direccion1, @direccion2, @direccion3, @direccion4, @plantilla1, @plantilla2, @plantilla3, @plantilla4, @plantilla5, @plantilla6, @plantilla7, @plantilla8, @plantilla9, @info, @activo, @po, @plant, @material, @loc1, @loc2, @doc)", conn))
                //using (SqlCommand cmd = new SqlCommand("INSERT INTO Cliente(Clave, Descripcion, Activo, InfoGeneral, alterno) VALUES(@clave, @descripcion, @activo, @info, @alt)", conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@clave", clave));
                    cmd.Parameters.Add(new SqlParameter("@descripcion", descripcion));
                    cmd.Parameters.Add(new SqlParameter("@direccion1", direccion1));
                    cmd.Parameters.Add(new SqlParameter("@direccion2", direccion2));
                    cmd.Parameters.Add(new SqlParameter("@direccion3", direccion3));
                    cmd.Parameters.Add(new SqlParameter("@direccion4", direccion4));
                    cmd.Parameters.Add(new SqlParameter("@plantilla1", plantilla1));
                    cmd.Parameters.Add(new SqlParameter("@plantilla2", plantilla2));
                    cmd.Parameters.Add(new SqlParameter("@plantilla3", plantilla3));
                    cmd.Parameters.Add(new SqlParameter("@plantilla4", plantilla4));
                    cmd.Parameters.Add(new SqlParameter("@plantilla5", plantilla5));
                    cmd.Parameters.Add(new SqlParameter("@plantilla6", plantilla6));
                    cmd.Parameters.Add(new SqlParameter("@plantilla7", plantilla7));
                    cmd.Parameters.Add(new SqlParameter("@plantilla8", plantilla8));
                    cmd.Parameters.Add(new SqlParameter("@plantilla9", plantilla9));
                    cmd.Parameters.Add(new SqlParameter("@info", infoGeneral));
                    cmd.Parameters.Add(new SqlParameter("@activo", activo));
                    cmd.Parameters.Add(new SqlParameter("@alt", alterno));
                    cmd.Parameters.Add(new SqlParameter("@po", po));
                    cmd.Parameters.Add(new SqlParameter("@plant", plantCode));
                    cmd.Parameters.Add(new SqlParameter("@material", materialCode));
                    cmd.Parameters.Add(new SqlParameter("@loc1", strLoc1));
                    cmd.Parameters.Add(new SqlParameter("@loc2", lineFeedLoc2));
                    cmd.Parameters.Add(new SqlParameter("@doc", docCode));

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
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("UPDATE Cliente SET Clave = @clave, Descripcion = @descripcion, Direccion1 = @direccion1, Direccion2 = @direccion2, Direccion3 = @direccion3, Direccion4 = @direccion4, Plantilla1 = @plantilla1, Plantilla2 = @plantilla2, Plantilla3 = @plantilla3, Plantilla4 = @plantilla4, Plantilla5 = @plantilla5, Plantilla6 = @plantilla6, Plantilla7 = @plantilla7, Plantilla8 = @plantilla8, Plantilla9 = @plantilla9, InfoGeneral = @info, Activo = @activo, PO = @po, plantCode = @plant, MaterialCode = @material, strLoc1 = @loc1, lineFeedLoc2 = @loc2, docCode = @doc WHERE ID = @id", conn))
                //using (SqlCommand cmd = new SqlCommand("UPDATE Cliente SET Clave = @clave, Descripcion = @descripcion, Activo = @activo, alterno = @alt WHERE ID = @id", conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@clave", clave));
                    cmd.Parameters.Add(new SqlParameter("@descripcion", descripcion));
                    cmd.Parameters.Add(new SqlParameter("@direccion1", direccion1));
                    cmd.Parameters.Add(new SqlParameter("@direccion2", direccion2));
                    cmd.Parameters.Add(new SqlParameter("@direccion3", direccion3));
                    cmd.Parameters.Add(new SqlParameter("@direccion4", direccion4));
                    cmd.Parameters.Add(new SqlParameter("@plantilla1", plantilla1));
                    cmd.Parameters.Add(new SqlParameter("@plantilla2", plantilla2));
                    cmd.Parameters.Add(new SqlParameter("@plantilla3", plantilla3));
                    cmd.Parameters.Add(new SqlParameter("@plantilla4", plantilla4));
                    cmd.Parameters.Add(new SqlParameter("@plantilla5", plantilla5));
                    cmd.Parameters.Add(new SqlParameter("@plantilla6", plantilla6));
                    cmd.Parameters.Add(new SqlParameter("@plantilla7", plantilla7));
                    cmd.Parameters.Add(new SqlParameter("@plantilla8", plantilla8));
                    cmd.Parameters.Add(new SqlParameter("@plantilla9", plantilla9));
                    cmd.Parameters.Add(new SqlParameter("@info", infoGeneral));
                    cmd.Parameters.Add(new SqlParameter("@activo", activo));
                    cmd.Parameters.Add(new SqlParameter("@alt", alterno));
                    cmd.Parameters.Add(new SqlParameter("@po", po));
                    cmd.Parameters.Add(new SqlParameter("@plant", plantCode));
                    cmd.Parameters.Add(new SqlParameter("@material", materialCode));
                    cmd.Parameters.Add(new SqlParameter("@loc1", strLoc1));
                    cmd.Parameters.Add(new SqlParameter("@loc2", lineFeedLoc2));
                    cmd.Parameters.Add(new SqlParameter("@doc", docCode));
                    cmd.Parameters.Add(new SqlParameter("@id", id));

                    int filasAfectadas = cmd.ExecuteNonQuery();

                }
            }
        }
        catch (Exception ex)
        {

            throw(ex);
        }
    }

    public void eliminar()
    {
        try
        {
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("DELETE Cliente WHERE ID = @id", conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@id", id));

                    int filasAfectadas = cmd.ExecuteNonQuery();
                }
            }
        }
        catch (Exception ex)
        {

            throw(ex);
        }
    }

    //metodo para saber si existe otro cliente con la misma clave(UPDATE)
    public bool existe(int existe)
    {
        try
        {
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT ID FROM Cliente WHERE clave = @clave AND ID <> @id", conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@clave", clave));
                    cmd.Parameters.Add(new SqlParameter("@id", existe));
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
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

    public bool existe()
    {
        try
        {
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT ID FROM Cliente WHERE clave = @clave", conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@clave", clave));
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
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

            throw (ex);
        }
    }

    //metodo para obtener todos los campos de un cliente
    public bool clientes()
    {
        try
        {
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT * FROM CLIENTE WHERE ID = @id", conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@id", id));

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                id = int.Parse(reader["ID"].ToString());
                                clave = reader["Clave"].ToString();
                                descripcion = reader["Descripcion"].ToString();
                                direccion1 = reader["Direccion1"].ToString();
                                direccion2 = reader["Direccion2"].ToString();
                                direccion3 = reader["Direccion3"].ToString();
                                direccion4 = reader["Direccion4"].ToString();
                                plantilla1 = reader["Plantilla1"].ToString();
                                plantilla2 = reader["Plantilla2"].ToString();
                                plantilla3 = reader["Plantilla3"].ToString();
                                plantilla4 = reader["Plantilla4"].ToString();
                                plantilla5 = reader["Plantilla5"].ToString();
                                plantilla6 = reader["Plantilla6"].ToString();
                                plantilla7 = reader["Plantilla7"].ToString();
                                plantilla8 = reader["Plantilla8"].ToString();
                                plantilla9 = reader["Plantilla9"].ToString();
                                infoGeneral = bool.Parse(reader["InfoGeneral"].ToString());
                                activo = bool.Parse(reader["Activo"].ToString());
                                po = reader["PO"].ToString();
                                strLoc1 = reader["strLoc1"].ToString();
                                lineFeedLoc2 = reader["lineFeedLoc2"].ToString();
                                docCode = reader["docCode"].ToString();
                                alterno = reader["alterno"].ToString();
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

    //metodo para obtener todos los clientes
    public DataTable clientes(string filtro, string ord, string dir)
    {
        try
        {
            string param = filtro;
            DataTable dt = new DataTable();

            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT * FROM Cliente WHERE ID > 0 " + param + " ORDER BY " + ord + " " + dir, conn))
                {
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

    //metodo para llenar el combo de clientes en el modulo de productos
    public DataTable combo()
    {
        try
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT Descripcion AS descrip, id FROM Cliente WHERE infoGeneral = 'True' ORDER BY descrip", conn))
                {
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

            throw(ex);
        }
    }

    //metodo para obtener el primer id del cliente a buscar
    public int buscaId(string desc)
    {
        try
        {
            int valor = 0;
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT ID FROM Cliente WHERE Descripcion = @descripcion", conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@descripcion", desc));
                    using (SqlDataReader reaer = cmd.ExecuteReader())
                    {
                        if (reaer.HasRows)
                        {
                            while (reaer.Read())
                            {
                                valor = int.Parse(reaer["ID"].ToString());
                            }
                            return valor;
                        }
                        else
                        {
                            return valor;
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

    //metodo para traer solo las claves de los clientes
    public DataTable claveCliente()
    {
        try
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT ID, Clave FROM Cliente WHERE InfoGeneral = 0 ORDER BY Clave", conn))
                {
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

            throw(ex);
        }
    }

    //metodo para obtener las direcciones de un cliente
    public bool direcciones()
    {
        try
        {
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT Descripcion, Direccion1, Direccion2, Direccion3, Direccion4, PO, PlantCode, MaterialCode FROM Cliente WHERE ID = @id", conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@id", id));
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                descripcion = reader["Descripcion"].ToString();
                                direccion1 = reader["Direccion1"].ToString();
                                direccion2 = reader["Direccion2"].ToString();
                                direccion3 = reader["Direccion3"].ToString();
                                direccion4 = reader["Direccion4"].ToString();
                                po = reader["PO"].ToString();
                                plantCode = reader["PlantCode"].ToString();
                                materialCode = reader["MaterialCode"].ToString();
                                //strLoc1 = reader["strLoc1"].ToString();
                                //lineFeedLoc2 = reader["lineFeedLoc2"].ToString();
                                //docCode = reader["docCode"].ToString();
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

    //metodo para obtener las direcciones de un cliente
    public bool direcciones(string clave)
    {
        try
        {
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT ID, Descripcion, Direccion1, Direccion2, Direccion3, Direccion4, PO, PlantCode, MaterialCode FROM Cliente WHERE Clave = @clave", conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@clave", clave));
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                id = int.Parse(reader["ID"].ToString());
                                descripcion = reader["Descripcion"].ToString();
                                direccion1 = reader["Direccion1"].ToString();
                                direccion2 = reader["Direccion2"].ToString();
                                direccion3 = reader["Direccion3"].ToString();
                                direccion4 = reader["Direccion4"].ToString();
                                po = reader["PO"].ToString();
                                plantCode = reader["PlantCode"].ToString();
                                materialCode = reader["MaterialCode"].ToString();
                                //strLoc1 = reader["strLoc1"].ToString();
                                //lineFeedLoc2 = reader["lineFeedLoc2"].ToString();
                                //docCode = reader["docCode"].ToString();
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

    //metodo para exportar la tabla 
    public DataTable exportarTabla(long id)
    {
        try
        {
            DataTable dt = new DataTable();

            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT * FROM Cliente WHERE ID > @id", conn))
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

    public int ObtenerIdCliente(string nombre)
    {
        int id = -1;

        try
        {
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();

                // Verifica si el cliente ya existe
                string comando = "SELECT Id FROM Cliente WHERE Clave = @Nombre";
                SqlCommand cmd = new SqlCommand(comando, conn);
                cmd.Parameters.Add(new SqlParameter("@Nombre", nombre));
                object result = cmd.ExecuteScalar();

                if (result != null)
                {
                    // Si existe, obtiene el ID
                    if (int.TryParse(result.ToString(), out id))
                    {
                        return id;
                    }
                }
                else
                {
                    // Si no existe, inserta el nuevo cliente y recupera el ID
                    string insertCommand = @"
                    INSERT INTO Cliente (Clave, Descripcion, Plantilla1, InfoGeneral, Activo) 
                    OUTPUT INSERTED.Id 
                    VALUES (@Nombre, @Descripcion, @Plantilla, 1, 1)";

                    SqlCommand insertCmd = new SqlCommand(insertCommand, conn);
                    insertCmd.Parameters.Add(new SqlParameter("@Nombre", nombre));
                    insertCmd.Parameters.Add(new SqlParameter("@Descripcion", nombre));
                    insertCmd.Parameters.Add(new SqlParameter("@Plantilla", nombre));

                    // Ejecuta la inserción y obtiene el nuevo ID
                    object insertResult = insertCmd.ExecuteScalar();
                    if (insertResult != null && int.TryParse(insertResult.ToString(), out id))
                    {
                        return id;
                    }
                }
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }

        return id;
    }

    public int GetIdClienteGeneral()
    {
        int idCliente = 0;

        try
        {
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                string consultaIDCliente = "SELECT ID FROM Cliente WHERE Clave = 'General'";

                using (SqlCommand cmd = new SqlCommand(consultaIDCliente, conn))
                {
                    object result = cmd.ExecuteScalar();
                    if (result != null)
                    {
                        idCliente = Convert.ToInt32(result);
                    }
                    else
                    {
                        throw new Exception("No se encontró un cliente con la clave 'General'.");
                    }
                }
            }
        } catch (Exception ex) { throw ex; }

        return idCliente;
    }
}