using System;
using System.Collections.Generic;
using System.Configuration;
using System.Web;
using System.Data;
using System.Data.SqlClient;

public class Producto
{
    //variables
    private string cadena;
    private string comando;

    //propiedades
    public long id { get; set; }
    public int idCliente { get; set; }
    public string clienteClave { get; set; }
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
    public string alt { get; set; }
    public string zpl { get; set; }
    public string zplBolsa { get; set; }
    public string paquete { get; set; }
    public string noGage { get; set; }
    public string lectura { get; set; }
    public bool individualX2 { get; set; }
    public string validacionHU { get; set; }
    public int idworklist { get; set; }
    public string centerblock { get; set; }
    public string imprimirBolsa { get; set; }
    public string CodigoPLectura { get; set; }
    public string leerCodigo { get; set; }
    public bool presencia { get; set; }
    public string validarPresencia { get; set; }
    public string lado { get; set; }
    public string molde { get; set; }
    public string metaPieza { get; set; }
    public string realCycle { get; set; }
    public string tonelaje { get; set; }
    public string machineName { get; set; }
    public bool impresionPorCavidad { get; set; }
    public Producto()
    {
        cadena = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;
    }

    public void insertar(string proveniente)
    {
        try
        {
            comando = "INSERT INTO Producto(IDCliente, Clave, ClaveCliente, claveCliente2, Descripcion, StdPack, Campo1, Campo2, Campo3, Activo, Peso, unidad, metaPieza, molde, machineName, FechaAlta, bolsa, impBolsa, ";
            comando += "taraContenedor, NpContenedor, materialHandlingCode, alt, zpl, zplBolsa, paquete, noGage, lectura,validacionHU, individualX2, CodigoPLectura, leerCodigo,validarPresencia, proveniente,impresionPorCavidad) VALUES(@idCliente, @clave, @claveCliente, @cCliente2, @descripcion, @stdpack, ";
            comando += "@campo1, @campo2, @campo3, @activo, @peso, @unidad, @metaPieza, @molde, @machineName, GETDATE(), @bolsa, @imp, @tara, @np, @mat, @alt, @zpl, @zplB, @paquete, @noGage, @lec,@validacionHU,@individualX2, @CodigoPLectura, @leerCodigo, @validarPresencia, @proveniente, @impresionPorCavidad)";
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

                    cmd.Parameters.Add(new SqlParameter("@metaPieza", metaPieza));
                    cmd.Parameters.Add(new SqlParameter("@molde", molde));
                    cmd.Parameters.Add(new SqlParameter("@machineName", machineName));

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
                    cmd.Parameters.Add(new SqlParameter("@alt", alt));
                    cmd.Parameters.Add(new SqlParameter("@zpl", zpl));
                    cmd.Parameters.Add(new SqlParameter("@zplB", zplBolsa));
                    cmd.Parameters.Add(new SqlParameter("@paquete", paquete));
                    cmd.Parameters.Add(new SqlParameter("@noGage", noGage));
                    cmd.Parameters.Add(new SqlParameter("@lec", lectura));
                    cmd.Parameters.Add(new SqlParameter("@validacionHU", validacionHU));
                    cmd.Parameters.Add(new SqlParameter("@individualX2", individualX2));

                    //Cambios
                    cmd.Parameters.Add(new SqlParameter("@CodigoPLectura", CodigoPLectura));
                    cmd.Parameters.Add(new SqlParameter("@leerCodigo", leerCodigo));
                    cmd.Parameters.Add(new SqlParameter("@validarPresencia", validarPresencia));
                    //cmd.Parameters.Add(new SqlParameter("@rfid", rfid));

                    cmd.Parameters.Add(new SqlParameter("@proveniente", proveniente));
                    cmd.Parameters.Add(new SqlParameter("@impresionPorCavidad", impresionPorCavidad));
                    int filasAfectadas = cmd.ExecuteNonQuery();

                }
            }
        }
        catch (Exception ex)
        {

            throw (ex);
        }
    }

    public void modificar(string proveniente)
    {
        try
        {
            comando = "UPDATE Producto SET IDCliente = @idCliente, Clave = @clave, ClaveCliente = @claveCliente, ClaveCliente2 = @cCliente, Descripcion = @descripcion, StdPack = @stdPack,";
            comando += " Campo1 = @campo1, Campo2 = @campo2, Campo3 = @campo3, Activo = @activo, Peso = @peso, Unidad = @unidad, metaPieza = @metaPieza, molde = @molde, machineName = @machineName, FechaUltimaMod = GETDATE(), ";
            comando += "taraContenedor = @tara, NpContenedor = @np, materialHandlingCode = @mat, bolsa = @bolsa, impBolsa = @imp, alt = @alt, proveniente = @proveniente,zpl = @zpl,";
            comando += " zplBolsa = @zplB, paquete = @paquete, noGage = @noGage, lectura = @lec, validacionHU = @validacionHU, individualX2 = @individualX2, CodigoPLectura = @CodigoPLectura, leerCodigo = @leerCodigo, validarPresencia = @validarPresencia, impresionPorCavidad = @impresionPorCavidad WHERE ID = @id";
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

                    cmd.Parameters.Add(new SqlParameter("@metaPieza", metaPieza));
                    cmd.Parameters.Add(new SqlParameter("@molde", molde));
                    cmd.Parameters.Add(new SqlParameter("@machineName", machineName));

                    cmd.Parameters.Add(new SqlParameter("@tara", taraContenedor));
                    cmd.Parameters.Add(new SqlParameter("@np", npContenedor));
                    cmd.Parameters.Add(new SqlParameter("@mat", materialHandlingCode));
                    //cmd.Parameters.Add(new SqlParameter("@rfid", rfid));
                    cmd.Parameters.Add(new SqlParameter("@bolsa", bolsa));
                    cmd.Parameters.Add(new SqlParameter("@imp", impBolsa));
                    cmd.Parameters.Add(new SqlParameter("@alt", alt));
                    cmd.Parameters.Add(new SqlParameter("@zpl", zpl));
                    cmd.Parameters.Add(new SqlParameter("@zplB", zplBolsa));
                    cmd.Parameters.Add(new SqlParameter("@paquete", paquete));
                    cmd.Parameters.Add(new SqlParameter("@noGage", noGage));
                    cmd.Parameters.Add(new SqlParameter("@lec", lectura));
                    cmd.Parameters.Add(new SqlParameter("@validacionHU", validacionHU));
                    cmd.Parameters.Add(new SqlParameter("@individualX2", individualX2));
                    cmd.Parameters.Add(new SqlParameter("@id", id));

                    //Paramtros de leer codigo y Codigo Lectura
                    cmd.Parameters.Add(new SqlParameter("@CodigoPLectura", CodigoPLectura));
                    cmd.Parameters.Add(new SqlParameter("@leerCodigo", leerCodigo));

                    cmd.Parameters.Add(new SqlParameter("@validarPresencia", validarPresencia));

                    cmd.Parameters.Add(new SqlParameter("@proveniente", proveniente));
                    cmd.Parameters.Add(new SqlParameter("@impresionPorCavidad", impresionPorCavidad));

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
                using (SqlCommand cmd = new SqlCommand("DELETE Producto WHERE ID = @id", conn))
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

    //metodo para buscar si existe el producto con clave, cliente y clave cliente
    public bool existeProductoCarga()
    {
        try
        {
            comando = "SELECT ID, zpl, ImpBolsa, bolsa, alt, zplBolsa FROM Producto WHERE Clave = @clave AND ClaveCliente = @ccliente AND IDCliente = @cliente";
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@clave", clave));
                    cmd.Parameters.Add(new SqlParameter("@ccliente", claveCliente));
                    cmd.Parameters.Add(new SqlParameter("@cliente", idCliente));
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                id = long.Parse(reader["ID"].ToString());
                                impBolsa = reader["impBolsa"].ToString();
                                if (reader["bolsa"].ToString() != "" && reader["bolsa"] != null)
                                {
                                    bolsa = int.Parse(reader["bolsa"].ToString());
                                }
                                else
                                {
                                    bolsa = 0;
                                }
                                zpl = reader["zpl"].ToString();
                                zplBolsa = reader["zplBolsa"].ToString();
                                alt = reader["alt"].ToString();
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
            throw (ex);
        }
    }

    //metodo para obtener los datos por medio del id
    public void datoProducto()
    {
        try
        {
            comando = "SELECT Clave, ClaveCliente FROM Producto WHERE id = @id";
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@id", id));
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                clave = reader["Clave"].ToString();
                                claveCliente = reader["ClaveCliente"].ToString();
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

    //metodo para buscar un producto por parte de VOSS
    public bool productoVoss()
    {
        try
        {
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT ID FROM Producto WHERE Clave = @clave AND IDCliente = @cliente", conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@clave", clave));
                    cmd.Parameters.Add(new SqlParameter("@cliente", idCliente));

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

    //metodo para consultar el si el producto requiere validación de HU
    public void productoValidacionHU()
    {
        try
        {
            comando = "SELECT TOP(1) Clave, ClaveCliente, validacionHU FROM Producto WHERE clave = @clave";
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@clave", clave));
                    cmd.Parameters.Add(new SqlParameter("@id", idCliente));
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                clave = reader["Clave"].ToString();
                                claveCliente = reader["ClaveCliente"].ToString();
                                validacionHU = !string.IsNullOrEmpty(reader["validacionHU"].ToString()) ? reader["validacionHU"].ToString() : "NO";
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

    //metodo para saber la clave del Cliete (CLAVE de la tabla cliente)
    public bool clienteClaveProducto(string gage)
    {
        try
        {
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT UPPER(p.ClaveCliente) AS ClaveCliente, c.Clave FROM Producto AS p INNER JOIN Cliente AS c ON p.IDCliente = c.ID WHERE(p.ClaveCliente = @gage)", conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@gage", gage));

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                claveCliente = reader["ClaveCliente"].ToString();
                                clienteClave = reader["Clave"].ToString();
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
            throw (ex);
        }
    }

    //metodo para saber si existe el rfid del producto
    public bool rfidProducto()
    {
        try
        {
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT UPPER(p.ClaveCliente) AS ClaveCliente, c.Clave FROM Producto AS p INNER JOIN Cliente AS c ON p.IDCliente = c.ID WHERE(p.rfid = @rfid)", conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@rfid", rfid));

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                claveCliente = reader["ClaveCliente"].ToString();
                                clienteClave = reader["Clave"].ToString();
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
            throw (ex);
        }
    }
    //public bool rfidProducto()
    //{
    //    try
    //    {
    //        using (SqlConnection conn = new SqlConnection(cadena))
    //        {
    //            conn.Open();
    //            using (SqlCommand cmd = new SqlCommand("SELECT UPPER(ClaveCliente) FROM Producto WHERE rfid = @rfid", conn))
    //            {
    //                cmd.Parameters.Add(new SqlParameter("@rfid", rfid));

    //                using (SqlDataReader reader = cmd.ExecuteReader())
    //                {
    //                    if (reader.HasRows)
    //                    {
    //                        while (reader.Read())
    //                        {
    //                            claveCliente = reader["ClaveCliente"].ToString();
    //                        }

    //                        return true;
    //                    }
    //                    else
    //                    {
    //                        return false;
    //                    }
    //                }
    //            }
    //        }

    //    }
    //    catch (Exception ex)
    //    {
    //        throw (ex);
    //    }
    //}

    //metodo para saber si existe la clave cliente del producto
    //metodo para saber si existe el rfid del producto
    public bool claveProducto()
    {
        try
        {
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT ID FROM Producto WHERE ClaveCliente = @cclave AND Clave = @clave", conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@cclave", claveCliente));
                    cmd.Parameters.Add(new SqlParameter("@clave", clave));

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
            throw (ex);
        }
    }

    //metodo para buscar un producto por parte del cliente
    public void productoCliente()
    {
        try
        {
            comando = "SELECT TOP(1) IDCliente, ClaveCliente, Descripcion, peso, unidad, metaPieza, molde, machineName, Campo1, Campo2, Campo3, StdPack, NpContenedor, ";
            comando += "claveCliente2, materialHandlingcode, rfid, imagen, bin, alt, zpl, bolsa, zplBolsa, lectura, individualX2, impresionPorCavidad FROM Producto WHERE Clave = @clave ";
            if (claveCliente != "" && claveCliente != null)
            {
                comando += "AND ClaveCliente = @ccliente";
            }
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@clave", clave));
                    if (claveCliente != "" && claveCliente != null)
                    {
                        cmd.Parameters.Add(new SqlParameter("@ccliente", claveCliente));
                    }
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                idCliente = int.Parse(reader["IDCliente"].ToString());
                                claveCliente = reader["ClaveCliente"].ToString();
                                claveCliente2 = reader["ClaveCliente2"].ToString();
                                descripcion = reader["Descripcion"].ToString();
                                peso = reader["peso"] != DBNull.Value ? double.Parse(reader["peso"].ToString()) : 0;
                                unidad = reader["unidad"].ToString();

                                metaPieza = reader["metaPieza"].ToString();
                                molde = reader["molde"].ToString();
                                machineName = reader["machineName"].ToString();

                                campo1 = reader["Campo1"].ToString();
                                campo2 = reader["Campo2"].ToString();
                                campo3 = reader["Campo3"].ToString();
                                if (reader["StdPack"].ToString() != "" && reader["StdPack"].ToString() != null)
                                {
                                    stdPack = int.Parse(reader["StdPack"].ToString());
                                }
                                else
                                {
                                    stdPack = 0;
                                }
                                npContenedor = reader["NpContenedor"].ToString();
                                materialHandlingCode = reader["materialHandlingCode"].ToString();
                                rfid = reader["ClaveCliente"].ToString();
                                imagen = reader["imagen"].ToString();
                                bin = reader["bin"].ToString();
                                alt = reader["alt"].ToString();
                                if (reader["bolsa"].ToString() != "" && reader["bolsa"] != null)
                                {
                                    bolsa = int.Parse(reader["bolsa"].ToString());
                                }
                                else
                                {
                                    bolsa = 0;
                                }
                                zpl = reader["zpl"].ToString();
                                zplBolsa = reader["zplBolsa"].ToString();
                                lectura = reader["lectura"].ToString();
                                impresionPorCavidad = reader["impresionPorCavidad"] != DBNull.Value ? bool.Parse(reader["impresionPorCavidad"].ToString()) : false;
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

    //metodo para traer todos los datos del productoc c
    public bool productos()
    {
        try
        {
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT ClaveCliente, claveCliente2, Descripcion, Campo1, Campo2, Campo3, Peso, materialHandlingCode, CodigoPLectura, leercodigo , validarPresencia FROM Producto WHERE Clave = @clave AND IDCliente = @id,", conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@clave", clave));
                    cmd.Parameters.Add(new SqlParameter("@id", idCliente));

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                claveCliente = reader["ClaveCliente"].ToString();
                                claveCliente2 = reader["claveCliente2"].ToString();
                                descripcion = reader["Descripcion"].ToString();
                                campo1 = reader["Campo1"].ToString();
                                campo2 = reader["Campo2"].ToString();
                                campo3 = reader["Campo3"].ToString();
                                peso = float.Parse(reader["Peso"].ToString());
                                materialHandlingCode = reader["materialHandlingCode"].ToString();
                                //Cambios 15-08-2023
                                //CodigoPLectura = reader["CodigoPLectura"].ToString();
                                //leerCodigo = reader["leercodigo"].ToString();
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

            throw (ex);
        }
    }

    //metodo para hacer filtro del listview al momento de escribir en el textbox
    public DataTable producto(string filtro, string ord, string dir)
    {
        try
        {
            string param = filtro;
            DataTable dt = new DataTable();

            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT Producto.Id AS ID, Cliente.Descripcion AS cliente, Producto.Clave, " +
                    "ClaveCliente, claveCliente2, Producto.Descripcion, StdPack, Campo1, Campo2, Campo3, Peso, Unidad, metaPieza, molde, machineName, taraContenedor, " +
                    "NpContenedor, Producto.Activo AS activo, materialHandlingCode, bolsa, impBolsa, alt, paquete, noGage, validacionHU, individualX2 " +
                    "FROM dbo.Producto LEFT JOIN dbo.Cliente ON Cliente.ID = Producto.IDCliente WHERE Producto.ID > 0 " + param + " ORDER BY " +
                    ord + " " + dir, conn))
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

    //metodo para realizar la busqueda del worklist
    public bool existeProducto()
    {
        try
        {
            comando = "SELECT A.id, A.stdPack, A.bin, A.ClaveCliente, A.claveCliente2, B.Descripcion, A.imagen, A.bolsa, A.impBolsa, A.zpl, A.zplBolsa, A.paquete, " +
                "A.lectura, A.leerCodigo, A.CodigoPLectura, A.validarPresencia, A.impresionPorCavidad FROM Producto AS A JOIN Cliente AS B ON B.ID = A.idCliente WHERE A.Clave = @clave";
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@clave", clave));
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                id = long.Parse(reader["id"].ToString());
                                if (reader["stdPack"].ToString() != "" && reader["stdPack"].ToString() != null)
                                {
                                    stdPack = int.Parse(reader["stdPack"].ToString());
                                }
                                else
                                {
                                    stdPack = 0;
                                }
                                claveCliente = reader["ClaveCliente"].ToString();
                                claveCliente2 = reader["claveCliente2"].ToString();
                                descripcion = reader["Descripcion"].ToString();
                                imagen = reader["imagen"].ToString();
                                if (reader["bin"].ToString() != "")
                                {
                                    bin = reader["bin"].ToString();
                                }
                                else
                                {
                                    bin = "0";
                                }
                                if (reader["bolsa"].ToString() != "" && reader["bolsa"] != null)
                                {
                                    bolsa = int.Parse(reader["bolsa"].ToString());
                                }
                                else
                                {
                                    bolsa = 0;
                                }
                                impBolsa = reader["impBolsa"].ToString();
                                zpl = reader["zpl"].ToString();
                                zplBolsa = reader["zplBolsa"].ToString();
                                paquete = reader["paquete"].ToString();
                                lectura = reader["lectura"].ToString();
                                //
                                leerCodigo = reader["leerCodigo"].ToString();
                                CodigoPLectura = reader["CodigoPLectura"].ToString();
                                validarPresencia = reader["validarPresencia"].ToString();
                                impresionPorCavidad = reader["impresionPorCavidad"] != DBNull.Value ? bool.Parse(reader["impresionPorCavidad"].ToString()) : false;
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
            throw (ex);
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
                using (SqlCommand cmd = new SqlCommand("SELECT Cliente.Descripcion AS cliente, Producto.Clave, ClaveCliente, Producto.Descripcion, " +
                    "StdPack, Campo1, Campo2, Campo3, Peso, Unidad, metaPieza, molde, machineName, taraContenedor, NpContenedor, Producto.Activo AS activo, materialHandlingCode, " +
                    "rfid, imagen, bin, alt, bolsa, impBolsa FROM dbo.Producto JOIN dbo.Cliente ON Cliente.ID = Producto.IDCliente WHERE Producto.ID > @id", conn))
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

    //metodo para saber si un producto no está duplicado
    public bool productoDuplicado()
    {
        try
        {
            comando = "SELECT ID FROM Producto WHERE Clave = @clave AND ClaveCliente = @ccliente";
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@clave", clave));
                    cmd.Parameters.Add(new SqlParameter("@ccliente", claveCliente));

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

    //metodo para obtener el ultimo id
    public void ultimoID()
    {
        try
        {
            comando = "SELECT id FROM Producto WHERE clave = @clv AND claveCliente = @clnt AND idCliente = @id";
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@clv", clave));
                    cmd.Parameters.Add(new SqlParameter("@clnt", claveCliente));
                    cmd.Parameters.Add(new SqlParameter("@id", idCliente));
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

    //metodo para obtener los datos
    public void obtenerProducto()
    {
        try
        {
            comando = "SELECT Id, ClaveCliente, paquete, noGage FROM Producto WHERE clave = @clv";
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@clv", clave));
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                id = long.Parse(reader["Id"].ToString());
                                claveCliente = reader["claveCliente"].ToString();
                                paquete = reader["paquete"].ToString();
                                noGage = reader["noGage"].ToString();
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

    //metodo para saber si existe el numero de parte
    public bool existeNParte()
    {
        try
        {
            comando = "SELECT ID FROM Producto WHERE Clave = @parte";
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@parte", clave));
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

    //metodo para saber a que cliente pertenece el numero de parte
    public string nombreCliente()
    {
        try
        {
            /*22-03-2024*/
            // comando = "SELECT A.Descripcion FROM Cliente AS A JOIN Producto AS B ON B.IDCliente = A.ID WHERE " +
            //   "REPLACE(REPLACE(REPLACE(B.ClaveCliente, '/A', ''), '/B', ''), '/C', '') = @clv";
            comando = "SELECT A.Descripcion FROM Cliente AS A JOIN Producto AS B ON B.IDCliente = A.ID WHERE " +
               "REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(B.ClaveCliente, '/A', ''), '/B', ''), '/C', ''), '_A', ''), '_B', ''), '_C', '') = @clv";
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@clv", claveCliente));
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                campo1 = reader["Descripcion"].ToString();
                            }
                        }
                        else
                        {
                            campo1 = "";
                        }
                    }

                }
            }
            return campo1;
        }
        catch (Exception ex)
        {
            throw (ex);
        }
    }

    public void buscarIndividual()
    {
        //aqui agregas consulta para buscar el campo que necesitas e inicializas la variable
        try
        {
            comando = "SELECT ISNULL(individualX2, 0) AS individualX2 FROM WorkListDet AS W JOIN Producto AS P ON P.ClaveCliente = W.nParte WHERE W.idWl  =@id";
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@id", idworklist));
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                individualX2 = bool.Parse(reader["individualX2"].ToString());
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
    //obtener datos de producto por el numero de partes
    //public DataTable obtenerDatosPorNparte(string nparte)
    //{
    //    try
    //    {
    //        DataTable dt = new DataTable();
    //        using (SqlConnection conn = new SqlConnection(cadena))
    //        {
    //            conn.Open();
    //            using (SqlCommand cmd = new SqlCommand("SELECT ID FROM Producto WHERE Clave = @nparte", conn))
    //            {
    //                cmd.Parameters.Add(new SqlParameter("@nparte", nparte));
    //                using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
    //                {
    //                    sda.Fill(dt);
    //                    return dt;
    //                }
    //            }
    //        }

    //    }
    //    catch (Exception ex)
    //    {
    //        throw (ex);
    //    }
    //}
    public string obtenerIdProductoPorNparte(string Nparte)
    {
        try
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT ID FROM Producto WHERE Clave = @nparte", conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@nparte", Nparte));
                    using (SqlDataAdapter sda = new SqlDataAdapter(cmd))

                    {
                        sda.Fill(dt);
                        return dt.Rows[0]["ID"].ToString();
                    }
                }
            }
        }
        catch (Exception ex)
        {
            throw (ex);
        }
    }
    //Metodo para traer datos de producto
    public void obtenerDatosProducto()
    {
        try
        {
            comando = "SELECT Id, lado FROM Producto WHERE clave = @clv";
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@clv", clave));
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                id = long.Parse(reader["Id"].ToString());
                                lado = reader["lado"].ToString();
                            }
                        }
                        else
                        {
                            lado = "";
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

    //metodo para obtener los datos de la tabla
    public DataTable ProductosParaOrdenes(string columna, string orden)
    {
        try
        {
            DataTable dt = new DataTable();
            comando = "SELECT * FROM Producto ORDER BY " + columna + " " + orden;
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn))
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

    //metodo para obtener los datos por medio del id
    public void ObtenerStdPack()
    {
        try
        {
            comando = "SELECT StdPack FROM Producto WHERE id = @id";
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@id", id));
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                stdPack = reader["stdPack"] != DBNull.Value ? int.Parse(reader["stdPack"].ToString()) : 0;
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

    //metodo para obtener los datos por medio del id
    public void ObtenerMolde()
    {
        try
        {
            comando = "SELECT molde FROM Producto WHERE id = @id";
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@id", id));
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                molde = reader["molde"].ToString();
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

    //metodo para obtener los datos por medio del nombre
    public void ObtenerMoldeClave()
    {
        try
        {
            comando = "SELECT molde FROM Producto WHERE clave = @clave";
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@clave", clave));
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                molde = reader["molde"].ToString();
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

    public void SearchById()
    {
        try
        {
            comando = "SELECT * FROM Producto WHERE id = @id";
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(comando, conn);
                cmd.Parameters.Add(new SqlParameter("@id", id));
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        idCliente = reader["idCliente"] != DBNull.Value ? int.Parse(reader["idCliente"].ToString()) : 0;
                        clave = reader["Clave"] != DBNull.Value ? reader["Clave"].ToString() : "";
                        descripcion = reader["Descripcion"] != DBNull.Value ? reader["Descripcion"].ToString() : "";
                        claveCliente = reader["ClaveCliente"] != DBNull.Value ? reader["ClaveCliente"].ToString() : "";
                        claveCliente2 = reader["claveCliente2"] != DBNull.Value ? reader["claveCliente2"].ToString() : "";
                        stdPack = reader["stdPack"] != DBNull.Value ? int.Parse(reader["stdPack"].ToString()) : 0;
                        campo1 = reader["Campo1"] != DBNull.Value ? reader["Campo1"].ToString() : "";
                        campo2 = reader["Campo2"] != DBNull.Value ? reader["Campo2"].ToString() : "";
                        campo3 = reader["Campo3"] != DBNull.Value ? reader["Campo3"].ToString() : "";
                        peso = reader["peso"] != DBNull.Value ? double.Parse(reader["peso"].ToString()) : 0.0;
                        unidad = reader["unidad"] != DBNull.Value ? reader["unidad"].ToString() : "";

                        metaPieza = reader["metaPieza"] != DBNull.Value ? reader["metaPieza"].ToString() : "";
                        molde = reader["molde"] != DBNull.Value ? reader["molde"].ToString() : "";
                        machineName = reader["machineName"] != DBNull.Value ? reader["machineName"].ToString() : "";

                        taraContenedor = reader["taraContenedor"] != DBNull.Value ? double.Parse(reader["taraContenedor"].ToString()) : 0.0;
                        npContenedor = reader["npContenedor"] != DBNull.Value ? reader["npContenedor"].ToString() : "";
                        materialHandlingCode = reader["materialHandlingCode"] != DBNull.Value ? reader["materialHandlingCode"].ToString() : "";
                        rfid = reader["ClaveCliente"] != DBNull.Value ? reader["ClaveCliente"].ToString() : reader["ClaveCliente"].ToString();
                        imagen = reader["imagen"] != DBNull.Value ? reader["imagen"].ToString() : "";
                        bin = reader["bin"] != DBNull.Value ? reader["bin"].ToString() : "";
                        alt = reader["alt"] != DBNull.Value ? reader["alt"].ToString() : "";
                        activo = reader["Activo"] != DBNull.Value ? bool.Parse(reader["Activo"].ToString()) : true;
                        bolsa = reader["bolsa"] != DBNull.Value ? int.Parse(reader["bolsa"].ToString()) : 0;
                        impBolsa = reader["impBolsa"] != DBNull.Value ? reader["impBolsa"].ToString() : "";
                        zpl = reader["zpl"] != DBNull.Value ? reader["zpl"].ToString() : "";
                        zplBolsa = reader["zplBolsa"] != DBNull.Value ? reader["zplBolsa"].ToString() : "";
                        paquete = reader["paquete"] != DBNull.Value ? reader["paquete"].ToString() : "";
                        noGage = reader["noGage"] != DBNull.Value ? reader["noGage"].ToString() : "";
                        lectura = reader["lectura"] != DBNull.Value ? reader["lectura"].ToString() : "";
                        validacionHU = reader["validacionHU"] != DBNull.Value ? reader["validacionHU"].ToString() : "";
                        individualX2 = reader["individualX2"] != DBNull.Value ? bool.Parse(reader["individualX2"].ToString()) : false;
                        validarPresencia = reader["validarPresencia"] != DBNull.Value ? reader["validarPresencia"].ToString() : "";
                        CodigoPLectura = reader["codigoPLectura"] != DBNull.Value ? reader["codigoPLectura"].ToString() : "";
                        leerCodigo = reader["leerCodigo"] != DBNull.Value ? reader["leerCodigo"].ToString() : "";
                        realCycle = reader["realCycle"] != DBNull.Value ? reader["realCycle"].ToString() : "";
                        impresionPorCavidad = reader["impresionPorCavidad"] != DBNull.Value ? bool.Parse(reader["impresionPorCavidad"].ToString()) : false;
                    }
                }
            }
        }
        catch (Exception ex) { throw ex; }
    }

    public void InsertarExcel(string proveniente)
    {
        try
        {
            comando = "INSERT INTO Producto (molde, tonelaje, Clave, ClaveCliente, StdPack, lado, IDCliente, FechaAlta, Activo, proveniente) VALUES (@molde, @tonelaje, @clave, @ClaveCliente, @std, @lado, @IDCliente, GETDATE(), 1, @proveniente);";
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(comando, conn);

                //Cambios
                cmd.Parameters.Add(new SqlParameter("@molde", molde));
                cmd.Parameters.Add(new SqlParameter("@tonelaje", tonelaje));
                cmd.Parameters.Add(new SqlParameter("@clave", clave));
                cmd.Parameters.Add(new SqlParameter("@ClaveCliente", clave));
                cmd.Parameters.Add(new SqlParameter("@std", stdPack));
                cmd.Parameters.Add(new SqlParameter("@lado", lado));
                cmd.Parameters.Add(new SqlParameter("@IDCliente", idCliente));
                cmd.Parameters.Add(new SqlParameter("@proveniente", proveniente));
                //cmd.Parameters.Add(new SqlParameter("@rfid", rfid));

                int filasAfectadas = cmd.ExecuteNonQuery();
            }
        }
        catch (Exception ex) { throw ex; }
    }

    public void ActualizarProductoExcel(string proveniente)
    {
        try
        {
            string comando = @"
                UPDATE Producto
                SET molde = @molde,
                    tonelaje = @tonelaje,
                    StdPack = @stdPack,
                    lado = @lado,
                    IDCliente = @IDCliente,
                    proveniente = @proveniente,
                    FechaUltimaMod = GETDATE()
                WHERE Clave = @clave;";

            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(comando, conn);

                // Agregar parámetros al comando
                cmd.Parameters.Add(new SqlParameter("@molde", molde));
                cmd.Parameters.Add(new SqlParameter("@tonelaje", tonelaje));
                cmd.Parameters.Add(new SqlParameter("@clave", clave));
                cmd.Parameters.Add(new SqlParameter("@stdPack", stdPack));
                cmd.Parameters.Add(new SqlParameter("@lado", lado));
                cmd.Parameters.Add(new SqlParameter("@IDCliente", idCliente));
                cmd.Parameters.Add(new SqlParameter("@proveniente", proveniente));

                int filasAfectadas = cmd.ExecuteNonQuery();
            }
        }
        catch (Exception ex)
        {
            throw new ApplicationException("Ocurrió un error al actualizar el producto.", ex);
        }
    }

    public bool ExisteProductoPorClave()
    {
        bool existe = false;

        try
        {
            string comando = "SELECT COUNT(1) FROM Producto WHERE Clave = @Clave";

            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(comando, conn);

                cmd.Parameters.Add(new SqlParameter("@Clave", clave));

                int count = (int)cmd.ExecuteScalar();

                existe = count > 0;
            }
        }
        catch (Exception ex)
        {
            // Manejo de excepciones, podrías registrar el error o manejarlo de otra forma
            throw new ApplicationException("Ocurrió un error al verificar la existencia del producto.", ex);
        }

        return existe;
    }

    public bool ExisteProductoPorClave(string clave)
    {
        bool existe = false;

        try
        {
            string comando = "SELECT COUNT(1) FROM Producto WHERE Clave = @Clave";

            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(comando, conn);

                cmd.Parameters.Add(new SqlParameter("@Clave", clave));

                int count = (int)cmd.ExecuteScalar();

                existe = count > 0;
            }
        }
        catch (Exception ex)
        {
            // Manejo de excepciones, podrías registrar el error o manejarlo de otra forma
            throw new ApplicationException("Ocurrió un error al verificar la existencia del producto.", ex);
        }

        return existe;
    }

    public string getInfoToStdPackByNParte(string nParte)
{
    try
    {
        string comando = "SELECT StdPack, Descripcion FROM Producto WHERE Clave = @Clave";
        using (SqlConnection conn = new SqlConnection(cadena))
        {
            conn.Open();
            using (SqlCommand cmd = new SqlCommand(comando, conn))
            {
                cmd.Parameters.AddWithValue("@Clave", nParte);
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        string stdPack = reader["StdPack"] != DBNull.Value ? reader["StdPack"].ToString() : string.Empty;
                        string descripcion = reader["Descripcion"] != DBNull.Value ? reader["Descripcion"].ToString() : string.Empty;
                        return string.Format("{0}|{1}", stdPack, descripcion);
                    }
                    else
                    {
                        return string.Empty;
                    }
                }
            }
        }
    }
    catch (Exception ex)
    {
        throw;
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
        using (SqlConnection conn = new SqlConnection(cadena))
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
        throw;
    }
}

public string ObtenerCavidadMolde(string nParte)
{
    string cavidad = "1"; // Valor por defecto
    try
    {
        // Une Producto con Moldes a través del campo 'molde'/'tool'
        comando = @"SELECT M.cavity 
                    FROM Producto P
                    INNER JOIN Moldes M ON P.molde = M.tool
                    WHERE P.Clave = @Clave";

        using (SqlConnection conn = new SqlConnection(cadena))
        {
            conn.Open();
            using (SqlCommand cmd = new SqlCommand(comando, conn))
            {
                cmd.Parameters.Add(new SqlParameter("@Clave", nParte));
                
                object result = cmd.ExecuteScalar();
                if (result != null && result != DBNull.Value)
                {
                    cavidad = result.ToString();
                }
            }
        }
    }
    catch (Exception ex)
    {
        // En caso de error de BD, usamos 1 como cantidad de seguridad.
        cavidad = "1"; 
    }
    return cavidad;
}

// Agrega esto en Producto.cs

    public void validarImpresionPorCavidad()
    {
        try
        {

            impresionPorCavidad = false; 

            comando = "SELECT impresionPorCavidad FROM Producto WHERE Clave = @clave";

            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@clave", clave));
                    
                    object result = cmd.ExecuteScalar();

                    if (result != null && result != DBNull.Value)
                    {
                        impresionPorCavidad = bool.Parse(result.ToString());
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
