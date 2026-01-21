using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;
using System.Collections;

/// <summary>
/// Descripción breve de Ordenes
/// </summary>
public class Ordenes {
    //variables
    private string cadena;
    private string comando;

    // Atributos
    public int id;
    public int id_usuario;
    public string orden;
    public string nParte;
    public int cantidad;
    public int linea;
    public DateTime fechaAlta;
    public string estatus;
    public string claveProducto;
    public int stdpack;
    public string line_wkst;
    public long idRecuperado; // Variable para seleccionar el id de una orden

    public Ordenes() {
        cadena = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;
    }

    public DataTable ObtenerTablaOrdenes(string filtro, string ord, string dir, int linea, string line_wkst, string nombreLinea)
    {
        try
        {
            // Ajustar el valor de line_wkst
            line_wkst = (line_wkst == "derecho") ? "RH" : "LH";

            DataTable dt = new DataTable();

            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();

                // Construir la consulta SQL con las subconsultas actualizadas
                string query = @"
            SELECT 
                o.id,
                o.orden, 
                o.nParte, 
                p.Clave as nombreNParte,
                o.cantidad, 
                o.line_wkst as lado,
                COALESCE(o.stdpack, 0) AS stdpack,
                o.linea, 
                o.fechaAlta, 
                o.estatus,
                l.linea AS nombreLinea,
                COALESCE(ls.Scrap, 0) as scrap,
                COALESCE(wld.Piezas, 0) as piezas,
                COALESCE(CAST(wld.Piezas AS INT) / NULLIF(wl.stdPack, 0), 0) AS cajas
            FROM 
                Ordenes o
            INNER JOIN 
                Linea l ON o.linea = l.numero
            INNER JOIN
                Producto p ON o.nParte = p.id
            LEFT JOIN
                WorkList wl ON wl.orden = o.orden
            LEFT JOIN
                (SELECT idWl, COUNT(DISTINCT id) as Piezas
                 FROM WorkListDet
                 WHERE tipo = 'IMPRESION'
                 GROUP BY idWl) wld ON wld.idWl = wl.id
            LEFT JOIN
                (SELECT orden, COUNT(DISTINCT id) as Scrap
                 FROM LogScrap
                 WHERE tipo = 'Scrap'
                 GROUP BY orden) ls ON ls.orden = o.orden
            WHERE 
                o.linea = @linea
                AND o.estatus IN ('RELEASED', 'ACTIVE') 
                AND o.line_wkst = @line_wkst
                AND l.linea = @nombreLinea
                AND o.id > 0
                " + filtro + @"
            GROUP BY 
                o.id, o.orden, o.nParte, p.Clave, o.cantidad, o.linea, o.fechaAlta, o.estatus, l.linea, wl.stdPack, o.stdpack, ls.Scrap, wld.Piezas, o.line_wkst
            ORDER BY 
                " + ord + " " + dir;

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    // Agregar parámetros
                    cmd.Parameters.Add(new SqlParameter("@linea", linea));
                    cmd.Parameters.Add(new SqlParameter("@line_wkst", line_wkst));
                    cmd.Parameters.Add(new SqlParameter("@nombreLinea", nombreLinea));

                    // Ejecutar consulta y llenar el DataTable
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }
            }
            return dt;
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }




    // Metodo para obtener la orden
    public void Buscar() {
        Producto prd = new Producto();

        try
        {
            using (SqlConnection conn = new SqlConnection(cadena)) {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(@"
            SELECT 
                *
            FROM 
                Ordenes o
            WHERE 
                id = @id;", conn)) {
                    cmd.Parameters.Add(new SqlParameter("@id", id));
                    using (SqlDataReader reader = cmd.ExecuteReader()) {
                        if (reader.HasRows) {
                            while (reader.Read()) {
                                // obtener el producto por su id
                                prd.id = int.Parse(reader["nParte"].ToString());
                                prd.SearchById();

                                int stdpacks = 0;
                                if (reader["stdpack"] == DBNull.Value || string.IsNullOrEmpty(reader["stdpack"].ToString()))
                                {
                                    // El stdpack del producto
                                    stdpacks = prd.stdPack;
                                }
                                else
                                {
                                    stdpacks = int.Parse(reader["stdpack"].ToString());
                                }
                                // Asignar directamente para campos de tipo string
                                orden = reader["orden"].ToString();
                                nParte = reader["nParte"].ToString();
                                estatus = reader["estatus"].ToString();
                                line_wkst = reader["line_wkst"].ToString();

                                // Verificar si el valor no es DBNull y convertir para campos tipo int
                                cantidad = int.Parse(reader["cantidad"].ToString());
                                linea = int.Parse(reader["linea"].ToString());

                                fechaAlta = DateTime.Parse(reader["fechaAlta"].ToString());

                                // Verificar si el valor no es DBNull y convertir para campos tipo int
                                id_usuario = reader["id_usuario"] != DBNull.Value ? int.Parse(reader["id_usuario"].ToString()) : 0;
                                stdpack = stdpacks;
                            }
                        }
                    }
                }
            }
        }
        catch (Exception ex) {
            throw ex;
        }
    }


    public void GetClaveProducto() {
        try {
            using (SqlConnection conn = new SqlConnection(cadena)) {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(@"
                SELECT 
                    Clave
                FROM 
                    Producto
                WHERE 
                    id = @id;", conn)) {
                    cmd.Parameters.Add(new SqlParameter("@id", nParte));
                    using (SqlDataReader reader = cmd.ExecuteReader()) {
                        if (reader.HasRows) {
                            while (reader.Read()) {
                                claveProducto = reader["Clave"].ToString();
                            }
                        }
                    }
                }
            }
        }
        catch (Exception ex) {
            throw ex;
        }
    }

    public void SetPartialOrderByOrder(string pOrden)
    {
        try
        {
            using (SqlConnection con = new SqlConnection(cadena))
            {
                string query = @"
                UPDATE Ordenes 
                SET estatus = 'PARTIAL' 
                WHERE orden = @orden;";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@orden", pOrden);
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }
        catch (Exception ex)
        {
            throw new Exception("Error al actualizar el estado del Orden por id", ex);
        }
    }

    public void SetEstadoOrdenActive(string ordenActualizar) {
        try {
            comando = "UPDATE Ordenes SET estatus = 'ACTIVE' WHERE orden = @orden";
            using (SqlConnection conn = new SqlConnection(cadena)) {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn)) {
                    cmd.Parameters.Add(new SqlParameter("@orden", ordenActualizar));

                    int filas = cmd.ExecuteNonQuery();
                }
            }
        }
        catch (Exception ex) { throw ex; }
    }

    public void RecuperarId() {
        try {
            using (SqlConnection conn = new SqlConnection(cadena)) {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(@"
                SELECT 
                    id
                FROM 
                    Worklist
                WHERE 
                    orden = @orden;", conn)) {
                    cmd.Parameters.Add(new SqlParameter("@orden", orden));
                    using (SqlDataReader reader = cmd.ExecuteReader()) {
                        if (reader.HasRows) {
                            while (reader.Read()) {
                                idRecuperado = long.Parse(reader["id"].ToString());
                            }
                        }
                    }
                }
            }
        }
        catch (Exception ex) {
            throw ex;
        }
    }

    // Obtener toda la tabla
    public DataTable ObtenerOrdenes(string parametros) {
       try {
          DataTable dt = new DataTable();

          using(SqlConnection conn = new SqlConnection(cadena)) {
             conn.Open();
             string query = @"
             SELECT Ordenes.*,
                CONCAT(Linea.linea, ' ',
                   CASE WHEN Linea.lado = 'izquierdo'
                   THEN 'LH'
                   WHEN Linea.lado = 'derecho'
                   THEN 'RH'
                   ELSE Linea.lado END) AS nombreLinea,
                Producto.Clave AS claveProducto
             FROM Ordenes
             JOIN Linea ON Ordenes.linea = Linea.id
             JOIN Producto ON Ordenes.nParte = Producto.id " 
             + parametros;

             using(SqlCommand cmd = new SqlCommand(query, conn)) {
                using(SqlDataAdapter da = new SqlDataAdapter(cmd)) {
                   da.Fill(dt);
                   return dt;
                }
             }
          }
       } catch (Exception ex) {
          throw ex;
       }
    }

    public DataTable ObtenerOrdenesConCalculos(string parametros) {
       try {
          DataTable dt = new DataTable();

          using(SqlConnection conn = new SqlConnection(cadena)) {
             conn.Open();
             string query = @"
             SELECT
             Ordenes.*,
                CONCAT(Linea.linea, ' ',
                   CASE WHEN Linea.lado = 'izquierdo'
                   THEN 'LH'
                   WHEN Linea.lado = 'derecho'
                   THEN 'RH'
                   ELSE Linea.lado END) AS nombreLinea,
                Producto.Clave AS claveProducto,
                WorkList.id AS idWorkList,
                WorkList.workList AS workList,
                WorkList.orden AS ordenWorkList,
                WorkList.cantidad AS cantidadWorkList,
                ISNULL(WorkListDetImpresion.cantidadImpresion, 0) AS cantidadImpresion,
                ISNULL(WorkListDetInvalida.cantidadInvalida, 0) AS cantidadInvalida,
                Ordenes.cantidad - ISNULL(WorkListDetImpresion.cantidadImpresion, 0) AS cantidadPendiente
             FROM Ordenes
             JOIN Linea ON Ordenes.linea = Linea.numero
             JOIN Producto ON Ordenes.nParte = Producto.id
             LEFT JOIN WorkList ON Ordenes.orden = WorkList.orden
             LEFT JOIN(
                SELECT idWl,
                COUNT( * ) AS cantidadImpresion FROM WorkListDet WHERE tipo = 'IMPRESION'
                GROUP BY idWl
             ) WorkListDetImpresion ON WorkList.id = WorkListDetImpresion.idWl
             LEFT JOIN(
                   SELECT idWl,
                   COUNT( * ) AS cantidadInvalida FROM WorkListDet WHERE tipo = 'INVALIDA'
                   GROUP BY idWl
                ) WorkListDetInvalida ON WorkList.id = WorkListDetInvalida.idWl" 
                + parametros +
                "ORDER BY Ordenes.fechaAlta DESC";

             using(SqlCommand cmd = new SqlCommand(query, conn)) {
                using(SqlDataAdapter da = new SqlDataAdapter(cmd)) {
                   da.Fill(dt);
                   return dt;
                }
             }
          }
       } catch (Exception ex) {
          throw ex;
       }
    }

    // Obtener lista de ESTATUS
    public DataTable ObtenerListaDeEstadosOrdenes() {
       try {
          DataTable dt = new DataTable();

          using(SqlConnection conn = new SqlConnection(cadena)) {
             conn.Open();
             string query = @"
             SELECT DISTINCT estatus
             FROM Ordenes
             ORDER BY estatus";

             using(SqlCommand cmd = new SqlCommand(query, conn)) {
                using(SqlDataAdapter da = new SqlDataAdapter(cmd)) {
                   da.Fill(dt);
                }
             }
          }

          return dt;
       } catch (Exception ex) {
          throw new Exception("Error al obtener la lista de estatus: " + ex.Message);
       }
    }

    public DataTable Ordensitos(string filtro, string ord, string dir)
    {
        try
        {
            string param = filtro;
            DataTable dt = new DataTable();

            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT id, orden, estatus, line_wkst as lado, fechaAlta as fecha FROM Ordenes WHERE Ordenes.id > 0 " + param + " ORDER BY " + ord + " " + dir, conn))
                {
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                        return dt;
                    }
                }
            }
        }
        catch (Exception ex) { throw ex; }
    }

    public DataTable BuscarOrdenes(string ordens)
    {
        try
        {
            DataTable dt = new DataTable();

            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                string query = "SELECT * FROM Ordenes WHERE orden = @orden;";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@orden", ordens));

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
            throw ex;
        }
    }

    public DataTable BuscarOrdenesEnWorklist(string ordens) {
        try {
            DataTable dt = new DataTable();

            using (SqlConnection conn = new SqlConnection(cadena)) {
                conn.Open();
                string query = "SELECT * FROM WorkList WHERE orden = @orden;";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.Add(new SqlParameter("@orden", ordens));

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                return dt;
            }
        } catch (Exception ex) { throw ex; }
    }

    public void Insertar()
    {
        try
        {
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("INSERT INTO Ordenes(id_usuario, orden, nParte, cantidad, linea, fechaAlta, estatus, line_wkst, stdpack) VALUES (@id_usuario, @orden, @nParte, @cantidad, @linea, GETDATE(), 'RELEASED', @line_wkst, @stdpack)", conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@orden", orden));
                    cmd.Parameters.Add(new SqlParameter("@id_usuario", id_usuario));
                    cmd.Parameters.Add(new SqlParameter("@nParte", nParte));
                    cmd.Parameters.Add(new SqlParameter("@cantidad", cantidad));
                    cmd.Parameters.Add(new SqlParameter("@linea", linea));
                    cmd.Parameters.Add(new SqlParameter("@line_wkst", line_wkst));
                    cmd.Parameters.Add(new SqlParameter("@stdpack", stdpack));
                    int filasAfectadas = cmd.ExecuteNonQuery();
                }
            }
        }
        catch (Exception ex) { throw ex; }
    }

    // metodo para modificar el registro
    public void Modificar()
    {
        try
        {
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("UPDATE Ordenes SET orden = @orden, id_usuario = @id_usuario,nParte = @nParte, stdpack = @stdpack,line_wkst = @line_wkst, cantidad = @cantidad, linea = @linea WHERE id = @id", conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@orden", orden));
                    cmd.Parameters.Add(new SqlParameter("@id_usuario", id_usuario));
                    cmd.Parameters.Add(new SqlParameter("@nParte", nParte));
                    cmd.Parameters.Add(new SqlParameter("@cantidad", cantidad));
                    cmd.Parameters.Add(new SqlParameter("@line_wkst", line_wkst));
                    cmd.Parameters.Add(new SqlParameter("@linea", linea));
                    cmd.Parameters.Add(new SqlParameter("@id", id));
                    cmd.Parameters.Add(new SqlParameter("@stdpack", stdpack));

                    int filasAfectadas = cmd.ExecuteNonQuery();
                }
            }
        }
        catch (Exception ex) { throw ex; }
    }

    // Metodo para eliminar de la tabla
    public void Eliminar()
    {
        try
        {
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("DELETE Ordenes WHERE id = @id", conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@id", id));

                    int filasAfectadas = cmd.ExecuteNonQuery();
                }
            }
        }
        catch (Exception ex) { throw ex; }
    }


    // Modificar el stdpack de la orden, metodo utilizado para cuando actualizan el stdpack desde el lado
    // de produccion
    public void ModificarStdPack()
    {
        try
        {
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("UPDATE Ordenes SET stdpack = @stdpack WHERE orden = @orden", conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@orden", orden));
                    cmd.Parameters.Add(new SqlParameter("@stdpack", stdpack));

                    int filasAfectadas = cmd.ExecuteNonQuery();
                }
            }
        }
        catch (Exception ex) { throw ex; }
    }



    public void setCompletedStatus(string orderSetComplete) {
        try {
            comando = "UPDATE Ordenes SET estatus = 'COMPLETED' WHERE orden = @orden";
            using (SqlConnection conn = new SqlConnection(cadena)) {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn)) {
                    cmd.Parameters.Add(new SqlParameter("@orden", orderSetComplete));

                    int filas = cmd.ExecuteNonQuery();
                }
            }
        }
        catch (Exception ex) { throw ex; }
    }

}