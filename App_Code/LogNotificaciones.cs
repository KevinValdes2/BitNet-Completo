using Spire.Xls.Core;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

/// <summary>
/// Descripción breve de LogNotificaciones
/// </summary>
public class LogNotificaciones {
    // Variables de la clase
    private string cadena;
    private string comando;

    // Atributos
    public int Id;
    public int IdNotificacion;
    public int IdLinea;
    public DateTime Fecha;
    public string CorreoEnviado;
    public string MensajeError;

    public LogNotificaciones() {
        cadena = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;
    }

    public void Insertar() {
        try {
            using (SqlConnection conn = new SqlConnection(cadena)) {
                comando = "INSERT INTO LogNotificaciones(idNotificacion, idlinea, fecha, correoEnviado, mensajeError)";
                comando += " VALUES(@idNotificacion, @idlinea, GETDATE(), @correoEnviado, @mensajeError); SELECT SCOPE_IDENTITY() AS id";
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn)) {
                    cmd.Parameters.Add(new SqlParameter("@idNotificacion", IdNotificacion));
                    cmd.Parameters.Add(new SqlParameter("@idlinea", IdLinea));
                    cmd.Parameters.Add(new SqlParameter("@correoEnviado", CorreoEnviado));
                    cmd.Parameters.Add(new SqlParameter("@mensajeError", MensajeError));

                    using (SqlDataReader reader = cmd.ExecuteReader()) {
                        if (reader.HasRows) {
                            while (reader.Read()) {
                                Id = int.Parse(reader["id"].ToString());
                            }
                        }
                    }
                }
            }
        }
        catch (Exception ex) { throw ex; }
    }
}