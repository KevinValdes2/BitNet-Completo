using System;
using System.Collections.Generic;
using System.Configuration;
using System.Web;
using System.Data;
using System.Data.SqlClient;

/// <summary>
/// Summary description for Usuarios
/// </summary>
public class Usuario
{
    //variables
    private string cadena;

    // Propiedades
    public int id { get; set; }
    public int idPerfil { get; set; }
    public string perfil { get; set; }
    public string nombre { get; set; }
    public string usuario { get; set; }
    public string contrasena { get; set; }
    public string huella { get; set; }
    public bool activo { set; get; }
    public int linea { get; set; }
    public string qr { get; set; }
    public string numeroEmpleado { get; set; }
    public string planta { get; set; }
    public string sexo { get; set; }
    public string categoria { get; set; }
    public string supervisor { get; set; }
    public string puesto { get; set; }
    public string mesingreso { get; set; }
    public string tag_id { get; set; }
    public int idUsuarioAlta { get; set; }
    public string nombreArchivo { get; set; }
    public int? idDepartamento { get; set; }


    //Constructor
    public Usuario()
    {
        cadena = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;
    }

// Método para el login al sistema en DESKTOP
public bool login(string user, string psswd)
{
    try
    {
        using (SqlConnection conn = new SqlConnection(cadena))
        {
            conn.Open();
            string query = @"
                SELECT 
                    Usuario.ID AS id, 
                    Usuario.nombre, 
                    IDPerfil, 
                    Perfil.descripcion 
                FROM seg.Usuario 
                JOIN seg.Perfil ON Usuario.IDperfil = Perfil.ID 
                WHERE 
                    Usuario.Usuario = @user 
                    AND Usuario.Contrasena = @psswd 
                    AND Usuario.Activo = 'True';";
                    
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                // Agregar parámetros
                cmd.Parameters.Add(new SqlParameter("@user", user));
                cmd.Parameters.Add(new SqlParameter("@psswd", psswd));

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read()) // Solo se lee una vez
                    {
                        id = reader.GetInt32(reader.GetOrdinal("id"));
                        perfil = reader["descripcion"].ToString();
                        idPerfil = reader.GetInt32(reader.GetOrdinal("IDPerfil"));
                        // Se reemplaza interpolación por string.Format
                        nombre = string.Format("{0}/{1}", reader["nombre"].ToString(), user);
                        return true;
                    }
                    return false;
                }
            }
        }
    }
    catch (Exception)
    {
        // Se relanza la excepción conservando toda la información original
        throw;
    }
}


    //metodo para el login en handheld
    public bool login()
    {
        try
        {
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT Usuario.ID AS id, nombre, descripcion FROM seg.Usuario JOIN seg.Perfil ON IDperfil = Perfil.ID WHERE Usuario = @user AND Contrasena = @psswd AND Usuario.Activo = 'True'", conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@user", usuario));
                    cmd.Parameters.Add(new SqlParameter("@psswd", contrasena));

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                id = int.Parse(reader["id"].ToString());
                                perfil = reader["descripcion"].ToString();
                                nombre = reader["nombre"].ToString();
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

    //metodo para el login de Calidad
    public bool loginCalidad()
    {
        try
        {
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT seg.Usuario.ID, nombre FROM seg.Usuario JOIN seg.Perfil ON IDperfil = Perfil.ID " +
                    "WHERE Usuario = @user AND Contrasena = @psswd AND Usuario.Activo = 'True' AND (seg.Perfil.Descripcion = 'Calidad' OR seg.Perfil.Descripcion = 'Administrador')", conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@user", usuario));
                    cmd.Parameters.Add(new SqlParameter("@psswd", contrasena));

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                id = int.Parse(reader["id"].ToString());
                                nombre = reader["nombre"].ToString();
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

    //Metodo para saber si es un usuario de reimpresion
    public bool isReprintUser()
    {
        try
        {
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT seg.Usuario.ID, nombre FROM seg.Usuario JOIN seg.Perfil ON IDperfil = Perfil.ID " +
                    "WHERE Usuario = @user AND Contrasena = @psswd AND Usuario.Activo = 'True' AND (seg.Perfil.Descripcion = 'Reimpresion' OR seg.Perfil.Descripcion = 'REIMPRESION' OR seg.Perfil.Descripcion = 'reimpresion')", conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@user", usuario));
                    cmd.Parameters.Add(new SqlParameter("@psswd", contrasena));

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                id = int.Parse(reader["id"].ToString());
                                nombre = reader["nombre"].ToString();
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

    //metodo para el login de Calidad
    public bool loginAdmin()
    {
        try
        {
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT seg.Usuario.ID, nombre FROM seg.Usuario JOIN seg.Perfil ON IDperfil = Perfil.ID WHERE Usuario = @user AND Contrasena = @psswd AND Usuario.Activo = 'True' AND (seg.Perfil.Descripcion = 'Administrador' OR seg.Perfil.Descripcion = 'Calidad')", conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@user", usuario));
                    cmd.Parameters.Add(new SqlParameter("@psswd", contrasena));

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                id = int.Parse(reader["id"].ToString());
                                nombre = reader["nombre"].ToString();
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

    // Método para insertar
    public void insertar()
    {
        string query = @"INSERT INTO seg.Usuario(
                        IDPerfil, Nombre, Usuario, Contrasena, Activo, linea, 
                        planta, sexo, categoria, supervisor, puesto, numeroEmpleado, mesingreso, tag_id, idUsuarioAlta, nombreArchivo, qr, idDepartamento) 
                     VALUES (
                        @perfil, @nombre, @user, @psswd, @activo, @ln, 
                        @planta, @sexo, @categoria, @supervisor, @puesto, @numeroEmpleado, @mesingreso, @tag_id, @idUsuarioAlta, @nombreArchivo, @qr, @IdDepartamento)";

        try
        {
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();

                SqlCommand cmd = new SqlCommand(query, conn);
                var parametros = new Dictionary<string, object> {
                    { "@perfil", perfil },
                    { "@nombre", nombre },
                    { "@user", usuario },
                    { "@psswd", contrasena },
                    { "@activo", activo },
                    { "@ln", linea },
                    { "@numeroEmpleado", numeroEmpleado },
                    { "@qr", qr },
                    { "@planta", planta },
                    { "@sexo", sexo },
                    { "@categoria", categoria },
                    { "@supervisor", supervisor },
                    { "@puesto", puesto },
                    { "@mesingreso", mesingreso },
                    { "@tag_id", tag_id },
                    { "@idUsuarioAlta", idUsuarioAlta },
                    { "@nombreArchivo", nombreArchivo },
                    { "@IdDepartamento", idDepartamento },
                };

                foreach (var param in parametros)
                {
                    cmd.Parameters.AddWithValue(param.Key, param.Value ?? DBNull.Value);
                }

                cmd.ExecuteNonQuery();
            }
        }
        catch (Exception ex) { throw ex; }
    }

    // Método para carga masiva de usuarios
    public void InsertarUsuarioExcel()
    {
        string query = @"INSERT INTO seg.Usuario(
                    planta, sexo, categoria, supervisor, puesto, 
                    mesingreso, tag_id, numeroEmpleado, nombre, idUsuarioAlta, nombreArchivo) 
                 VALUES (
                    @planta, @sexo, @categoria, @supervisor, @puesto, 
                    @mesingreso, @tag_id, @numeroEmpleado, @nombre, @idUsuarioAlta, @nombreArchivo)";

        try
        {
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();

                SqlCommand cmd = new SqlCommand(query, conn);
                var parametros = new Dictionary<string, object> {
                { "@planta", planta },
                { "@sexo", sexo },
                { "@categoria", categoria },
                { "@numeroEmpleado", numeroEmpleado },
                { "@nombre", nombre },
                { "@supervisor", supervisor },
                { "@puesto", puesto },
                { "@mesingreso", mesingreso },
                { "@tag_id", tag_id },
                { "@idUsuarioAlta", idUsuarioAlta },
                { "@nombreArchivo", nombreArchivo },
            };

                foreach (var param in parametros)
                {
                    cmd.Parameters.AddWithValue(param.Key, param.Value ?? DBNull.Value);
                }

                cmd.ExecuteNonQuery();
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }


    //metodo para insertarQR
    public void insertarQR()
    {
        try
        {
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("INSERT INTO seg.Usuario(IDPerfil, Nombre, Usuario, Contrasena, Activo, linea, qr) VALUES(@perfil, @nombre, @user, @psswd, @activo, @ln, @qr)", conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@perfil", perfil));
                    cmd.Parameters.Add(new SqlParameter("@nombre", nombre));
                    cmd.Parameters.Add(new SqlParameter("@user", usuario));
                    cmd.Parameters.Add(new SqlParameter("@psswd", contrasena));
                    cmd.Parameters.Add(new SqlParameter("@activo", activo));
                    cmd.Parameters.Add(new SqlParameter("@ln", linea));
                    cmd.Parameters.Add(new SqlParameter("@qr", qr));

                    int filasAfectadas = cmd.ExecuteNonQuery();
                }
            }
        }
        catch (Exception ex)
        {
            throw (ex);
        }
    }

    //metodo para buscar los datos del usuario por el id
    public bool usuarioId()
    {
        try
        {
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT Usuario.ID AS id, nombre, descripcion, huella FROM seg.Usuario JOIN seg.Perfil ON IDperfil = Perfil.ID WHERE seg.Usuario.ID = @id", conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@id", id));

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                id = int.Parse(reader["id"].ToString());
                                perfil = reader["descripcion"].ToString();
                                nombre = reader["nombre"].ToString();
                                huella = reader["huella"].ToString();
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

    // Método para actualizar
    public void actualizar()
    {
        string query = @"UPDATE seg.Usuario 
                     SET IDPerfil = @perfil, 
                     Nombre = @nombre, 
                     Usuario = @user, 
                     Contrasena = @psswd, 
                     numeroEmpleado = @numeroEmpleado, 
                     Activo = @activo, 
                     qr = @qr, 
                     idDepartamento = @IdDepartamento 
                     WHERE ID = @id";

        try
        {
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();

                SqlCommand cmd = new SqlCommand(query, conn);
                var parametros = new Dictionary<string, object> {
                    { "@perfil", perfil },
                    { "@nombre", nombre },
                    { "@user", usuario },
                    { "@psswd", contrasena },
                    { "@activo", activo },
                    { "@qr", qr },
                    { "@id", id },
                    { "@numeroEmpleado", numeroEmpleado },
                    { "@IdDepartamento", idDepartamento },
                };

                foreach (var param in parametros)
                {
                    cmd.Parameters.AddWithValue(param.Key, param.Value ?? DBNull.Value);
                }

                cmd.ExecuteNonQuery();
            }
        }
        catch (Exception ex) { throw ex; }
    }


    // Método para eliminar
    public void eliminar()
    {
        try
        {
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("DELETE FROM seg.Usuario WHERE ID = @id", conn))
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

    //metodo para obtener los usuarios registrados
    public DataTable usuarios(string filtro, string ord, string dir)
    {
        try
        {
            string param = filtro;
            DataTable dt = new DataTable();

            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT Usuario.Id AS ID, Nombre, Descripcion, Usuario, numeroEmpleado, idDepartamento, Contrasena, Usuario.iDperfil AS perfil, Usuario.Activo AS activo, qr FROM seg.Usuario LEFT JOIN seg.Perfil ON Usuario.IDPerfil = Perfil.ID " + param + " ORDER BY " + ord + " " + dir, conn))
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

    //metodo para buscar si existen metodosx
    public bool existeNombre()
    {
        try
        {
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT ID FROM seg.Usuario WHERE Nombre = @nombre", conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@nombre", nombre));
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

    public bool existeQR()
    {
        try
        {
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT ID FROM seg.Usuario WHERE qr = @qr", conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@qr", qr));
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

    public bool existeUsuario()
    {
        try
        {
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT ID FROM seg.Usuario WHERE Usuario = @usuario", conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@usuario", usuario));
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

    public bool existeNombre(int existe)
    {
        try
        {
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT ID FROM seg.Usuario WHERE Nombre = @nombre AND ID <> @id", conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@nombre", nombre));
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
            throw (ex);
        }
    }

    public bool existeUsuario(int existe)
    {
        try
        {
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT ID FROM seg.Usuario WHERE Usuario = @usuario AND ID <> @id", conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@usuario", usuario));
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
            throw (ex);
        }
    }

    //metodo para obtener el ultimo usuario dado de alta
    public void ultimoUsuario()
    {
        try
        {
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT TOP(1) ID FROM seg.Usuario WHERE linea = @ln ORDER BY ID DESC", conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@ln", linea));
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                id = int.Parse(reader["ID"].ToString());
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

    //metodo para exportar la tabla 
    public DataTable exportarTabla(long id)
    {
        try
        {
            DataTable dt = new DataTable();

            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT B.Descripcion, A.Nombre, A.Usuario, A.Contrasena, A.Activo, A.huella " +
                    "FROM seg.Usuario AS A JOIN seg.Perfil AS B ON B.ID = A.IDPerfil WHERE A.ID > @id", conn))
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

    //metodo para buscar los datos del usuario por el QR
    public bool obtenerUsuarioByQR()
    {
        try
        {
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT Usuario.ID AS id, nombre, descripcion, qr FROM seg.Usuario JOIN seg.Perfil ON IDperfil = Perfil.ID WHERE qr = @qr", conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@qr", qr));

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                qr = reader["qr"].ToString();
                                id = (int)reader["id"];
                                perfil = reader["descripcion"].ToString();
                                nombre = reader["nombre"].ToString();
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

    public void obtenerDatosUsuario(int idU)
    {
        numeroEmpleado = "0";
        try
        {
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT ID, numeroEmpleado FROM seg.Usuario WHERE ID = @usuario", conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@usuario", idU));
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read()) // Verificar si hay filas disponibles
                        {
                            if (!reader.IsDBNull(reader.GetOrdinal("numeroEmpleado"))) // Verificar si la columna no es nula
                            {
                                numeroEmpleado = reader["numeroEmpleado"].ToString();
                            }
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            throw ex; // No es necesario usar throw (ex)
        }
    }

    public void GetUsuarioByPassUser(string usuarioTxt, string contrasenaTxt)
    {
        try
        {
            using (SqlConnection con = new SqlConnection(cadena))
            {
                string query = @"
                SELECT 
                    ID, IDPerfil, Nombre, Usuario, Contrasena, Activo, huella, linea, qr, numeroEmpleado, planta, 
                    sexo, categoria, supervisor, puesto, mesingreso, tag_id, idUsuarioAlta, nombreArchivo, idDepartamento
                FROM seg.Usuario
                WHERE Usuario = @Usuario AND Contrasena = @Contrasena";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Usuario", usuarioTxt);
                cmd.Parameters.AddWithValue("@Contrasena", contrasenaTxt);
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        id = reader["ID"] != DBNull.Value ? int.Parse(reader["ID"].ToString()) : 0;
                        idPerfil = reader["IDPerfil"] != DBNull.Value ? int.Parse(reader["IDPerfil"].ToString()) : 0;
                        nombre = reader["Nombre"] != DBNull.Value ? reader["Nombre"].ToString() : string.Empty;
                        usuario = reader["Usuario"] != DBNull.Value ? reader["Usuario"].ToString() : string.Empty;
                        contrasena = reader["Contrasena"] != DBNull.Value ? reader["Contrasena"].ToString() : string.Empty;
                        activo = reader["Activo"] != DBNull.Value ? (bool)reader["Activo"] : false;
                        huella = reader["huella"] != DBNull.Value ? reader["huella"].ToString() : string.Empty;
                        linea = reader["linea"] != DBNull.Value ? int.Parse(reader["linea"].ToString()) : 0;
                        qr = reader["qr"] != DBNull.Value ? reader["qr"].ToString() : string.Empty;
                        numeroEmpleado = reader["numeroEmpleado"] != DBNull.Value ? reader["numeroEmpleado"].ToString() : string.Empty;
                        planta = reader["planta"] != DBNull.Value ? reader["planta"].ToString() : string.Empty;
                        sexo = reader["sexo"] != DBNull.Value ? reader["sexo"].ToString() : string.Empty;
                        categoria = reader["categoria"] != DBNull.Value ? reader["categoria"].ToString() : string.Empty;
                        supervisor = reader["supervisor"] != DBNull.Value ? reader["supervisor"].ToString() : string.Empty;
                        puesto = reader["puesto"] != DBNull.Value ? reader["puesto"].ToString() : string.Empty;
                        mesingreso = reader["mesingreso"] != DBNull.Value ? reader["mesingreso"].ToString() : string.Empty;
                        tag_id = reader["tag_id"] != DBNull.Value ? reader["tag_id"].ToString() : string.Empty;
                        idUsuarioAlta = reader["idUsuarioAlta"] != DBNull.Value ? int.Parse(reader["idUsuarioAlta"].ToString()) : 0;
                        nombreArchivo = reader["nombreArchivo"] != DBNull.Value ? reader["nombreArchivo"].ToString() : string.Empty;
                        idDepartamento = reader["IdDepartamento"] != DBNull.Value ? int.Parse(reader["IdDepartamento"].ToString()) : 0;
                    }
                }
            }
        }
        catch (Exception ex)
        {
            throw new Exception("Error al obtener el usuario por nombre y contraseña", ex);
        }
    }

    // Método para verificar si el usuario tiene un departamento
    public bool TieneDepartamento()
    {
        try
        {
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                string query = @"
                SELECT 
                    U.ID AS id, 
                    U.nombre, 
                    P.descripcion,
                    ISNULL(D.ID, 0) AS idDepartamento
                FROM 
                    seg.Usuario U
                JOIN 
                    seg.Perfil P ON U.IDperfil = P.ID
                LEFT JOIN 
                    Departamento D ON U.idDepartamento = D.ID
                WHERE 
                    U.Usuario = @user 
                    AND U.Contrasena = @psswd 
                    AND U.Activo = 'True'";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@user", usuario));
                    cmd.Parameters.Add(new SqlParameter("@psswd", contrasena));

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                id = int.Parse(reader["id"].ToString());
                                perfil = reader["descripcion"].ToString();
                                nombre = reader["nombre"].ToString();

                                // Verifica si el idDepartamento es válido
                                int idDepartamento = int.Parse(reader["idDepartamento"].ToString());
                                if (idDepartamento > 0)
                                {
                                    return true;
                                }
                                else
                                {
                                    return false;
                                }
                            }
                            return false;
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
            throw ex;
        }
    }

    // Método para verificar si el usuario tiene un departamento
    public bool TieneDepartamentoQR()
    {
        try
        {
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                string query = @"
                SELECT 
                    U.ID AS id, 
                    U.nombre, 
                    P.descripcion,
                    ISNULL(D.ID, 0) AS idDepartamento
                FROM 
                    seg.Usuario U
                JOIN 
                    seg.Perfil P ON U.IDperfil = P.ID
                LEFT JOIN 
                    Departamento D ON U.idDepartamento = D.ID
                WHERE 
                    U.qr = @qr 
                    AND U.Activo = 'True'";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@qr", qr));

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                id = int.Parse(reader["id"].ToString());
                                perfil = reader["descripcion"].ToString();
                                nombre = reader["nombre"].ToString();

                                // Verifica si el idDepartamento es válido
                                int idDepartamento = int.Parse(reader["idDepartamento"].ToString());
                                if (idDepartamento > 0)
                                {
                                    return true;
                                }
                                else
                                {
                                    return false;
                                }
                            }
                            return false;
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
            throw ex;
        }
    }

    public bool ExisteDepartamento()
    {
        try
        {
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("SELECT idDepartamento FROM seg.Usuario WHERE usuario = @usuario AND contrasena = @contrasena", conn);

                cmd.Parameters.Add(new SqlParameter("@usuario", usuario));
                cmd.Parameters.Add(new SqlParameter("@contrasena", contrasena));

                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        int IdDDepartamento = int.Parse(reader["idDepartamento"].ToString());
                        Departamento departamento = new Departamento();
                        string departamentoString = departamento.GetDepartamentobyId(IdDDepartamento);
                        // Verificamos si el departamento existe en los tiempos muertos
                        Descanso descanso = new Descanso();
                        if (descanso.ExisteTiempoMuerto(departamentoString))
                        {
                            return true;
                        }
                        else
                        {
                            return false;
                        }
                    }
                }
                else
                {
                    return false;
                }
            }

        }
        catch (Exception ex) { throw ex; }
        return false;
    }

    public bool ExisteDepartamentoQR()
    {
        try
        {
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("SELECT idDepartamento FROM seg.Usuario WHERE qr = @qr", conn);

                cmd.Parameters.Add(new SqlParameter("@qr", qr));

                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        int IdDDepartamento = int.Parse(reader["idDepartamento"].ToString());
                        Departamento departamento = new Departamento();
                        string departamentoString = departamento.GetDepartamentobyId(IdDDepartamento);
                        // Verificamos si el departamento existe en los tiempos muertos
                        Descanso descanso = new Descanso();
                        if (descanso.ExisteTiempoMuerto(departamentoString))
                        {
                            return true;
                        }
                        else
                        {
                            return false;
                        }
                    }
                }
                else
                {
                    return false;
                }
            }

        }
        catch (Exception ex) { throw ex; }
        return false;
    }

    // Método para validar si el QR pertenece a un operador
    public bool ValidarUsuarioEsOperadorByQR(string qrInput)
    {
        try
        {
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                string query = @"
                SELECT descripcion 
                FROM seg.Usuario 
                JOIN seg.Perfil ON IDperfil = Perfil.ID 
                WHERE qr = @qr";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@qr", qrInput));

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read()) // Solo necesitamos la primera fila
                        {
                            string perfil = reader["descripcion"].ToString().Trim().ToUpper();
                            return perfil == "OPERADOR"; // Devuelve true si es operador
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            throw new Exception("Error al validar si el QR pertenece a un operador.", ex);
        }

        // Si no hay filas (el QR no existe), se considera que no es operador (devuelve false)
        return false;
    }



}