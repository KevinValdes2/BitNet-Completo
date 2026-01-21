using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

/// <summary>
/// Descripción breve de Scrap
/// </summary>
public class Scrap {
    // Cadena de conexion
    private string cadena;

    // Atributos de la tabla
    public int id;
    public string codigo;
    public string descripcion;
    public Scrap() {
        cadena = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;
    }

    // Metodo para obtener scrap
    public void Buscar() {
        try {
            using (SqlConnection conn = new SqlConnection(cadena)) {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT * FROM Scrap WHERE id = @id;", conn)) {
                    cmd.Parameters.Add(new SqlParameter("@id", id));
                    using (SqlDataReader reader = cmd.ExecuteReader()) {
                        if (reader.HasRows) {
                            while (reader.Read()) {
                                codigo = reader["codigo"].ToString();
                                descripcion = reader["descripcion"].ToString();
                            }
                        }
                    }
                }
            }
        } catch (Exception ex) { throw ex; }
    }

    //metodo para insertar en la tabla
    public void Insertar() {
        try {
            using (SqlConnection conn = new SqlConnection(cadena)) {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("INSERT INTO Scrap(codigo, descripcion) VALUES(@codigo, @descripcion)", conn)) {
                    cmd.Parameters.Add(new SqlParameter("@codigo", codigo));
                    cmd.Parameters.Add(new SqlParameter("@descripcion", descripcion));
                    int filasAfectadas = cmd.ExecuteNonQuery();
                }
            }
        }
        catch (Exception ex) { throw ex; }
    }

    // metodo para modificar el registro
    public void Modificar() {
        try {
            using (SqlConnection conn = new SqlConnection(cadena)) {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("UPDATE Scrap SET codigo = @codigo, descripcion = @descripcion WHERE id = @id", conn)) {
                    cmd.Parameters.Add(new SqlParameter("@codigo", codigo));
                    cmd.Parameters.Add(new SqlParameter("@descripcion", descripcion));
                    cmd.Parameters.Add(new SqlParameter("@id", id));

                    int filasAfectadas = cmd.ExecuteNonQuery();
                }
            }
        }
        catch (Exception ex) { throw ex; }
    }

    // Metodo para eliminar de la tabla
    public void Eliminar() {
        try {
            using (SqlConnection conn = new SqlConnection(cadena)) {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("DELETE Scrap WHERE id = @id", conn)) {
                    cmd.Parameters.Add(new SqlParameter("@id", id));

                    int filasAfectadas = cmd.ExecuteNonQuery();
                }
            }
        }
        catch (Exception ex) { throw ex; }
    }

    public DataTable Scrapies(string filtro, string ord, string dir) {
        try {
            string param = filtro;
            DataTable dt = new DataTable();

            using (SqlConnection conn = new SqlConnection(cadena)) {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT * FROM dbo.Scrap WHERE id > 0 " + param + " ORDER BY " + ord + " " + dir, conn)) {
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd)) {
                        da.Fill(dt);
                        return dt;
                    }
                }
            }
        }
        catch (Exception ex) { throw ex; }
    }

    // Buscar scrap por el codigo
    public DataTable BuscarScrap(string codigo) {
        DataTable dataTable = new DataTable();
        try {
            using (SqlConnection conn = new SqlConnection(cadena)) {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT TOP 1 * FROM Scrap WHERE codigo = @codigo;", conn)) {
                    cmd.Parameters.Add(new SqlParameter("@codigo", codigo));
                    using (SqlDataReader reader = cmd.ExecuteReader()) {
                        dataTable.Load(reader);
                    }
                }
            }
        }
        catch (Exception ex) {
            throw ex;
        }
        return dataTable;
    }

    public DataTable BuscarScrapAgregar(string codigo) {
        DataTable dataTable = new DataTable();
        try {
            using (SqlConnection conn = new SqlConnection(cadena)) {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT TOP 1 * FROM Scrap WHERE codigo = @codigo;", conn)) {
                    cmd.Parameters.Add(new SqlParameter("@codigo", codigo));
                    using (SqlDataReader reader = cmd.ExecuteReader()) {
                        dataTable.Load(reader);
                    }
                }
            }
        }
        catch (Exception ex) {
            throw ex;
        }
        return dataTable;
    }

}