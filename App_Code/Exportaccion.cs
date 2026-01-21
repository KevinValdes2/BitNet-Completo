using System;
using System.Collections.Generic;
using System.Configuration;
using System.Web;
using System.Data;
using System.Data.SqlClient;

/// <summary>
/// Descripción breve de Exportaccion
/// </summary>
public class Exportaccion
{
    //variables
    private string cadena;
    private string comando;

    //propiedades
    public long id { get; set; }
    public long perfil { get; set; }
    public long usuarios { get; set; }
    public long unidad { get; set; }
    public long descansos { get; set; }
    public long cliente { get; set; }
    public long linea { get; set; }
    public long producto { get; set; }
    public long componentes { get; set; }
    public long componentesWl { get; set; }
    public long workList { get; set; }
    public long workListDet { get; set; }
    public long logDescanso { get; set; }
    public long log { get; set; }
    public long logHuella { get; set; }
    public DateTime fechaHora { get; set; }
    public int lineaExportacion { get; set; }

    public Exportaccion()
    {
        cadena = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;
    }

    //metodo para insertar en la tabla
    public void insertar()
    {
        try
        {
            comando = "INSERT INTO Exportacion(perfil, usuarios, unidad, descansos, cliente, linea, producto, componentes, componentesWL, workList, workListDet, logDescanso," +
                " log, logHuella, fechaHora, lineaExportacion) VALUES(@perfil, @user, @unidad, @desc, @cliente, @linea, @prod, @comp, @compWl, @wl, @wlDet, @logD, @log, " +
                "@logH, GETDATE(), @exp)";
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@perfil", perfil));
                    cmd.Parameters.Add(new SqlParameter("@user", usuarios));
                    cmd.Parameters.Add(new SqlParameter("@unidad", unidad));
                    cmd.Parameters.Add(new SqlParameter("@desc", descansos));
                    cmd.Parameters.Add(new SqlParameter("@cliente", cliente));
                    cmd.Parameters.Add(new SqlParameter("@linea", linea));
                    cmd.Parameters.Add(new SqlParameter("@prod", producto));
                    cmd.Parameters.Add(new SqlParameter("@comp", componentes));
                    cmd.Parameters.Add(new SqlParameter("@compWl", componentesWl));
                    cmd.Parameters.Add(new SqlParameter("@wl", workList));
                    cmd.Parameters.Add(new SqlParameter("@wlDet", workListDet));
                    cmd.Parameters.Add(new SqlParameter("@logD", logDescanso));
                    cmd.Parameters.Add(new SqlParameter("@log", log));
                    cmd.Parameters.Add(new SqlParameter("@logH", logHuella));
                    cmd.Parameters.Add(new SqlParameter("@exp", lineaExportacion));

                    int filas = cmd.ExecuteNonQuery();
                }
            }
        }
        catch (Exception ex)
        {
            throw (ex);
        }
    }

    //metodo para obtener los datos de la tabla
    public void obtenerTablas()
    {
        try
        {
            comando = "SELECT TOP(1) * FROM Exportacion ORDER BY id DESC";
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn))
                {
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                perfil = long.Parse(reader["perfil"].ToString());
                                usuarios = long.Parse(reader["usuarios"].ToString());
                                unidad = long.Parse(reader["unidad"].ToString());
                                descansos = long.Parse(reader["descansos"].ToString());
                                cliente = long.Parse(reader["cliente"].ToString());
                                linea = long.Parse(reader["linea"].ToString());
                                producto = long.Parse(reader["producto"].ToString());
                                componentes = long.Parse(reader["componentes"].ToString());
                                componentesWl = long.Parse(reader["componentesWl"].ToString());
                                workList = long.Parse(reader["workList"].ToString());
                                workListDet = long.Parse(reader["workListDet"].ToString());
                                logDescanso = long.Parse(reader["logDescanso"].ToString());
                                log = long.Parse(reader["log"].ToString());
                                logHuella = long.Parse(reader["logHuella"].ToString());
                                fechaHora = DateTime.Parse(reader["fechaHora"].ToString());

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