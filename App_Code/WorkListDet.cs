using System;
using System.Collections.Generic;
using System.Configuration;
using System.Web;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

/// <summary>
/// Descripción breve de WorkListDet
/// </summary>
public class WorkListDet
{
    //variables
    private string cadena;
    private string comando;

    //propiedades
    public long id { get; set; }
    public long idWl { get; set; }
    public string nParte { get; set; }
    public DateTime fechaAlta { get; set; }
    public string lote { get; set; }
    public int userMesa { get; set; }
    public int autoriza { get; set; }
    public int stdPack { get; set; }
    public int stdBolsa { get; set; }
    public int consecutivo { get; set; }
    public string serieConsecutivo { get; set; }
    public string tipo { get; set; }

    public WorkListDet()
    {
        cadena = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;
    }

    //metodo para insertar en la table
    public void insert()
    {
        try
        {
            comando = "INSERT INTO WorkListDet(idWl, nParte, fechaAlta, lote, userMesa, autoriza, stdPack, stdBolsa, consecutivo, serieConsecutivo, tipo) " +
                "VALUES(@id, @parte, GETDATE(), @lote, @mesa, @auto, @pack, @bolsa, @consecutivo, @serieConsecutivo, @tipo); SELECT SCOPE_IDENTITY() AS id";
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@id", idWl));
                    cmd.Parameters.Add(new SqlParameter("@parte", nParte));
                    cmd.Parameters.Add(new SqlParameter("@lote", lote));
                    cmd.Parameters.Add(new SqlParameter("@mesa", userMesa));
                    cmd.Parameters.Add(new SqlParameter("@auto", autoriza));
                    cmd.Parameters.Add(new SqlParameter("@pack", stdPack));
                    cmd.Parameters.Add(new SqlParameter("@bolsa", stdBolsa));
                    cmd.Parameters.Add(new SqlParameter("@consecutivo", consecutivo));
                    cmd.Parameters.Add(new SqlParameter("@serieConsecutivo", serieConsecutivo));
                    cmd.Parameters.Add(new SqlParameter("@tipo", tipo));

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
            throw(ex);
        }
    }

    //metodo para obtener la cantidad total por día y usuario
    public int totalPiezaUsuario()
    {
        try
        {
            int numero = 0;
            //comando = "SELECT COUNT(id) AS cuantos FROM WorkListDet WHERE (idWl = @id) AND (stdPack = @stdPack) AND (tipo IS NULL OR tipo = 'IMPRESION')";
            comando = "SELECT COUNT(id) AS cuantos FROM WorkListDet WHERE (idWl = @id) AND (tipo IS NULL OR tipo = 'IMPRESION' OR tipo = 'PENDIENTE')";
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@id", idWl));
                    //cmd.Parameters.Add(new SqlParameter("@stdPack", stdPack));
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                numero = int.Parse(reader["cuantos"].ToString());
                            }
                        }
                    }
                }
            }

            return numero;
        }
        catch (Exception ex)
        {
            throw(ex);
        }
    }

    // Ver las piezas buenas en la pagina principal de aplicacion
    public int PiezasBuenas() {
        comando = "SELECT COUNT(id) AS cuantos FROM WorkListDet WHERE (idWl = @id) AND (tipo IS NULL OR tipo = 'IMPRESION')";
        int numero = 0;

        try {
            using (SqlConnection conn = new SqlConnection(cadena)) {
                conn.Open();

                SqlCommand cmd = new SqlCommand(comando, conn);
                cmd.Parameters.Add(new SqlParameter("@id", idWl));
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.HasRows) {
                    while (reader.Read()) {
                        numero = int.Parse(reader["cuantos"].ToString());
                    }
                }
            }
            return numero;
        } catch (Exception ex) { throw ex; }
    }

    //metodo para obtener la cantidad total por día y usuario
    public int contarTodas() {
        try {
            int numero = 0;
            //comando = "SELECT COUNT(id) AS cuantos FROM WorkListDet WHERE (idWl = @id) AND (stdPack = @stdPack) AND (tipo IS NULL OR tipo = 'IMPRESION')";
            comando = "SELECT COUNT(id) AS cuantos FROM WorkListDet WHERE (idWl = @id) AND (tipo IS NULL OR tipo = 'IMPRESION' OR tipo = 'PENDIENTE' OR tipo = 'INVALIDA' or tipo = 'WAITSCRAP')";
            using (SqlConnection conn = new SqlConnection(cadena)) {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn)) {
                    cmd.Parameters.Add(new SqlParameter("@id", idWl));
                    //cmd.Parameters.Add(new SqlParameter("@stdPack", stdPack));
                    using (SqlDataReader reader = cmd.ExecuteReader()) {
                        if (reader.HasRows) {
                            while (reader.Read()) {
                                numero = int.Parse(reader["cuantos"].ToString());
                            }
                        }
                    }
                }
            }

            return numero;
        }
        catch (Exception ex) {
            throw (ex);
        }
    }

    public int ContarTodasBYidWorkList(int idWorkList)
    {
        string comando = "SELECT COUNT(id) FROM WorkListDet WHERE idWl = @id AND (tipo IS NULL OR tipo IN ('IMPRESION', 'PENDIENTE', 'INVALIDA', 'WAITSCRAP'))";
        using (SqlConnection conn = new SqlConnection(cadena))
        using (SqlCommand cmd = new SqlCommand(comando, conn))
        {
            cmd.Parameters.Add(new SqlParameter("@id", idWorkList));
            conn.Open();
            return Convert.ToInt32(cmd.ExecuteScalar());
        }
    }


    public int obtenerConsecutivo()
    {
        try
        {
            int numero = 0;
            comando = "SELECT ISNULL(MAX(consecutivo), 0) AS consecutivo FROM WorkListDet";
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@id", idWl));
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                numero = int.Parse(reader["consecutivo"].ToString());
                            }
                        }
                    }
                }
            }

            return numero;
        }
        catch (Exception ex)
        {
            throw (ex);
        }
    }

    public int obtenerConsecutivo(int linea, string orden)
    {
        try
        {
            int numero = 0;

            //Nuevo consecutivo NOTA: se debe agregar filtro para tomar en cuenta impresion/reimpresión???
            comando = "SELECT ISNULL(COUNT(wld.idWl), 0) AS consecutivo FROM WorkList AS wl INNER JOIN WorkListDet AS wld ON wl.id = wld.idWl WHERE(wl.estacion = @estacion) AND(wl.orden = @orden)";
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@estacion", linea));
                    cmd.Parameters.Add(new SqlParameter("@orden", orden));
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                numero = int.Parse(reader["consecutivo"].ToString());
                            }
                        }
                    }
                }
            }

            return numero;
        }
        catch (Exception ex)
        {
            throw (ex);
        }
    }

    //metodo para obtener el total de piezas de una orden y usuario especifico
    public long totalPiezaOrdenUsuario()
    {
        try
        {
            long total = 0;
            comando = "SELECT COUNT(A.id) AS cuantos FROM WorklistDet AS A JOIN WorkList AS B ON B.id = A.idWl WHERE A.idWl = @id AND A.userMesa = @user AND B.estacion = @linea";
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@id", idWl));
                    cmd.Parameters.Add(new SqlParameter("@user", userMesa));
                    cmd.Parameters.Add(new SqlParameter("@linea", autoriza));
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                total = long.Parse(reader["cuantos"].ToString());
                            }
                        }
                    }
                }
            }
            return total;
        }
        catch (Exception ex)
        {
            throw(ex);
        }
    }

    //metodo para obtener el ultimo registro de la orden
    public void ultimoRegistro()
    {
        try
        {
            comando = "SELECT TOP(1) id, fechaAlta FROM WorkListDet WHERE idWl = @id AND (tipo IS NULL OR tipo = 'IMPRESION') ORDER BY id DESC";
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@id", idWl));
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                id = long.Parse(reader["id"].ToString());
                                fechaAlta = DateTime.Parse(reader["fechaAlta"].ToString());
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

    //metodo para actualizar el lote y el autoriza
    public void actualizarLoteAutoriza()
    {
        try
        {
            comando = "UPDATE WorkListDet SET autoriza = @user, lote = @lote, stdPack = @pack WHERE autoriza = 0 AND lote = ''";
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@user", autoriza));
                    cmd.Parameters.Add(new SqlParameter("@lote", lote));
                    cmd.Parameters.Add(new SqlParameter("@pack", stdPack));

                    int fila = cmd.ExecuteNonQuery();
                }
            }
        }
        catch (Exception ex)
        {
            throw(ex);
        }
    }

    //metodo para obtener los worklist de la estacion
    public DataTable workListEstacion(int estacion)
    {
        try
        {
            DataTable dt = new DataTable();
            comando = "SELECT DISTINCT TOP(10) A.userMesa, MAX(A.id) AS Expr1, A.stdPack, B.cantidad,A.nParte, C.Nombre, B.orden, COUNT(A.id) AS cuantos, A.idWl FROM WorkListDet AS " +
                "A JOIN WorkList AS B ON B.id = A.idWl JOIN seg.Usuario AS C ON C.ID = A.userMesa where B.estacion = @est GROUP BY A.userMesa, A.stdPack, B.cantidad, A.idWl, " +
                "A.nParte, C.Nombre, B.orden ORDER BY expr1 DESC";
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@est", estacion));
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


    /// <summary>
    /// Obtiene el detalle de producción para el Widget.
    /// Filtra por Estación y opcionalmente por una WorkList específica.
    /// </summary>
    /// <param name="estacion">ID de la línea/estación.</param>
    /// <param name="idWl">ID de la WorkList específica (opcional, enviar 0 para ver todo).</param>
    public DataTable workListEstacionWidget(int estacion, long idWl = 0)
    {
        try
        {
            DataTable dt = new DataTable();
            
            // La consulta base es la misma, pero agregamos la condición AND (@idWl = 0 OR A.idWl = @idWl)
            // Esto permite que el filtro sea dinámico directamente en SQL.
            string comando = @"
                SELECT DISTINCT TOP(10) 
                    A.userMesa, 
                    MAX(A.id) AS Expr1, 
                    A.stdPack, 
                    B.cantidad, 
                    A.nParte, 
                    C.Nombre, 
                    B.orden, 
                    COUNT(A.id) AS cuantos, 
                    A.idWl 
                FROM WorkListDet AS A 
                JOIN WorkList AS B ON B.id = A.idWl 
                JOIN seg.Usuario AS C ON C.ID = A.userMesa 
                WHERE B.estacion = @est 
                AND (@idWl = 0 OR A.idWl = @idWl) 
                GROUP BY 
                    A.userMesa, A.stdPack, B.cantidad, A.idWl, A.nParte, C.Nombre, B.orden 
                ORDER BY Expr1 DESC";

            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@est", estacion));
                    cmd.Parameters.Add(new SqlParameter("@idWl", idWl));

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

    //metodo para obtener la ultima fecha/hora del detalle insertado
    public string ultimaFechaHora()
    {
        try
        {
            string fechaHora = "";
            comando = "SELECT TOP(1) fechaAlta FROM WorkListDet WHERE userMesa = @user" +
                " AND idWl = @id ORDER BY fechaAlta DESC";
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@user", userMesa));
                    cmd.Parameters.Add(new SqlParameter("@id", idWl));
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                fechaHora = reader["fechaAlta"].ToString();
                            }
                        }
                    }
                }
            }
            return fechaHora;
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
            comando = "SELECT B.workList, B.orden, A.nParte, A.fechaalta, A.lote, C.Nombre, A.userHelicoptero,  ";
            comando += "(SELECT Nombre FROM seg.Usuario AS D WHERE D.ID = A.autoriza) AS autoriza, A.stdPack, A.stdBolsa ";
            comando += "FROM WorkListDet AS A JOIN WorkList AS B ON B.ID = A.idWl JOIN seg.Usuario AS C ON C.ID = A.userMesa WHERE A.ID > @id";

            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn))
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

    //metodo para insertar varios detalles a la vez de una orden
    public void ajustarAMasOrden(string sql)
    {
        try
        {
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    int fila = cmd.ExecuteNonQuery();
                }
            }
        }
        catch (Exception ex)
        {
            throw(ex);
        }
    }

    //metodo para reducir las piezas leidas de una orden
    public void ajustarAMenosOrden()
    {
        try
        {
            comando = "UPDATE WorkListDet SET idWl = 0, lote = CONCAT('Ajuste de Lectura de Pieza de la WorkList con ID ', @wl, ' Fecha ', GETDATE()) WHERE id = @id";
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@wl", idWl));
                    cmd.Parameters.Add(new SqlParameter("@id", id));
                    int fila = cmd.ExecuteNonQuery();
                }
            }
        }
        catch (Exception ex)
        {
            throw(ex);
        }
    }

    public DataTable OrdenDia(DateTime fecha, string estacion) {
        try {
            string comando = "SELECT wl.orden FROM WorkListDet AS wld ";
            comando += "JOIN WorkList AS wl ON wl.id = wld.idWl ";
            comando += "JOIN Linea AS ln ON wl.estacion = ln.id ";
            comando += "WHERE CAST(wl.fechaAlta AS DATE) = @fechaBuscar ";
            comando += "AND ln.linea = @estacion ";
            comando += "GROUP BY wl.orden";

            using (SqlConnection conn = new SqlConnection(cadena)) {
                using (SqlCommand cmd = new SqlCommand(comando, conn)) {
                    cmd.Parameters.AddWithValue("@fechaBuscar", fecha);
                    cmd.Parameters.AddWithValue("@estacion", estacion);

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    return dt;
                }
            }
        }
        catch (Exception ex) {
            throw new ApplicationException("Ocurrió un error al obtener los datos de producción por hora.", ex);
        }
    }

  
// EN ARCHIVO: App_Code/WorkListDet.cs

public DataTable LecturaConsecutiva(string orden, int linea, string nParte, int piezas, long idWl)
{
    try
    {
        string comando = @"
            SELECT 
                WLD.id AS IdDetalle,
                WL.id AS [WorkList], 
                WL.orden AS [orden], 
                WLD.consecutivo AS [piezas],
                WLD.tipo AS [Estatus]
            FROM 
                WorkListDet WLD
            INNER JOIN 
                WorkList WL ON WLD.idWl = WL.id
            INNER JOIN 
                Linea LN ON LN.id = WL.estacion
            WHERE 
                LN.id = @estacion 
                AND WL.orden = @orden 
                AND WL.id = @idWl
                AND WLD.nParte = @nParte 
                AND WLD.consecutivo = @piezas
                AND WLD.tipo <> 'REIMPRESION'";

        using (SqlConnection conn = new SqlConnection(cadena))
        {
            conn.Open();
            using (SqlCommand cmd = new SqlCommand(comando, conn))
            {
                cmd.Parameters.AddWithValue("@orden", orden);
                cmd.Parameters.AddWithValue("@estacion", linea);
                cmd.Parameters.AddWithValue("@nParte", nParte);
                cmd.Parameters.AddWithValue("@piezas", piezas);
                cmd.Parameters.AddWithValue("@idWl", idWl);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                return dt;
            }
        }
    }
    catch (Exception ex)
    {
        throw new ApplicationException("Ocurrió un error al validar la etiqueta escaneada: " + ex.Message, ex);
    }
}


    // Buscar numero consecutivo
    public DataTable ConsecutivoParaScrap() {
        DataTable dataTable = new DataTable();
        try {
            using (SqlConnection conn = new SqlConnection(cadena)) {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(@"SELECT TOP (1) consecutivo FROM WorkListDet ORDER BY fechaAlta DESC", conn)) {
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

    public void ActualizarPendienteImpresion(long id, string estado) {
        if (estado != "IMPRESION") {
            estado = "INVALIDA";
        }
        string comando = "UPDATE WorkListDet SET tipo = @estado WHERE id = @id";
        try {
            using (SqlConnection conn = new SqlConnection(cadena)) {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn)) {
                    cmd.Parameters.Add(new SqlParameter("@estado", estado));
                    cmd.Parameters.Add(new SqlParameter("@id", id));
                    cmd.ExecuteNonQuery();
                }
            }
        }
        catch (Exception ex) {
            throw ex; // Manejo de excepciones según sea necesario
        }
    }

    // Actualizar la etiqueta que este en pendiente a otro tipo de estado
    public void ActualizarPendienteImpresionLeft(long id, string estado) {
        // Consulta para actualizar el tipo
        string comandoActualizar = @"
        UPDATE WorkListDet
        SET tipo = @estado
        WHERE id = (
            SELECT TOP 1 id
            FROM WorkListDet
            WHERE idWl = @idWl
            AND tipo = 'PENDIENTE'
            ORDER BY id DESC
        )";

        try {
            using (SqlConnection conn = new SqlConnection(cadena)) {
                conn.Open();
                using (SqlCommand cmdActualizar = new SqlCommand(comandoActualizar, conn)) {
                    cmdActualizar.Parameters.Add(new SqlParameter("@estado", estado));
                    cmdActualizar.Parameters.Add(new SqlParameter("@idWl", id));
                    cmdActualizar.ExecuteNonQuery();
                }
            }
        }
        catch (Exception ex) {
            throw ex; // Manejo de excepciones según sea necesario
        }
    }

    // Actualizar la etiqueta que este en pendiente a otro tipo de estado
    public void ActualizarPendienteImpresionLeftStdPack(long id, string estado)
    {
        // Consulta para actualizar el tipo
        string comandoActualizar = @"
        UPDATE WorkListDet
        SET tipo = @estado
        WHERE id = (
            SELECT TOP 1 id
            FROM WorkListDet
            WHERE idWl = @idWl
            AND tipo = 'IMPRESION'
            ORDER BY id DESC
        )";

        try
        {
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmdActualizar = new SqlCommand(comandoActualizar, conn))
                {
                    cmdActualizar.Parameters.Add(new SqlParameter("@estado", estado));
                    cmdActualizar.Parameters.Add(new SqlParameter("@idWl", id));
                    cmdActualizar.ExecuteNonQuery();
                }
            }
        }
        catch (Exception ex)
        {
            throw ex; // Manejo de excepciones según sea necesario
        }
    }

    // Actualizar la etiqueta que este en pendiente a otro tipo de estado
    public void ActualizarPendienteImpresionStdPack(long id, string estado)
    {
        // Consulta para actualizar el tipo
        string comandoActualizar = @"
        UPDATE WorkListDet
        SET tipo = @estado
        WHERE id = (
            SELECT TOP 1 id
            FROM WorkListDet
            WHERE idWl = @idWl
            AND tipo = 'WAITSTDPACK'
            ORDER BY id DESC
        )";

        try
        {
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmdActualizar = new SqlCommand(comandoActualizar, conn))
                {
                    cmdActualizar.Parameters.Add(new SqlParameter("@estado", estado));
                    cmdActualizar.Parameters.Add(new SqlParameter("@idWl", id));
                    cmdActualizar.ExecuteNonQuery();
                }
            }
        }
        catch (Exception ex)
        {
            throw ex; // Manejo de excepciones según sea necesario
        }
    }

    public bool EsEtiquetaPendiente(int idWl)
    {
        DataTable dataTable = new DataTable();
        try
        {
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(@"
                SELECT TOP (1) *
                FROM WorkListDet 
                WHERE idWl = @idWl AND tipo = 'PENDIENTE' 
                ORDER BY fechaAlta DESC", conn))
                {
                    cmd.Parameters.AddWithValue("@idWl", idWl);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        dataTable.Load(reader);
                    }
                }
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }

        // Verifica si se encontró alguna etiqueta pendiente
        return dataTable.Rows.Count > 0;
    }

    public bool EsEtiquetaImpresaYConsecutiva(int idWl, int consecutivo)
    {
        const string sql = @"
            SELECT TOP 1 1
            FROM WorkListDet
            WHERE idWl = @idWl
            AND consecutivo = @consecutivo
            AND tipo = 'IMPRESION'
            ORDER BY fechaAlta DESC";

        using (var conn = new SqlConnection(cadena))
        using (var cmd  = new SqlCommand(sql, conn))
        {
            // Uso de AddWithValue para ambos parámetros
            cmd.Parameters.AddWithValue("@idWl", idWl);
            cmd.Parameters.AddWithValue("@consecutivo", consecutivo);

            conn.Open();
            // ExecuteScalar devuelve 1 si hay al menos un registro, o null si no
            return cmd.ExecuteScalar() != null;
        }
    }

    public bool EsEtiquetaPendienteScrap(int idWl)
    {
        DataTable dataTable = new DataTable();
        try
        {
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(@"
                SELECT TOP (1) *
                FROM WorkListDet 
                WHERE idWl = @idWl AND tipo = 'WAITSCRAP' 
                ORDER BY fechaAlta DESC", conn))
                {
                    cmd.Parameters.AddWithValue("@idWl", idWl);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        dataTable.Load(reader);
                    }
                }
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }

        // Verifica si se encontró alguna etiqueta pendiente
        return dataTable.Rows.Count > 0;
    }

    public bool EsEtiquetaPendienteStdPack(int idWl)
    {
        DataTable dataTable = new DataTable();
        try
        {
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(@"
                SELECT TOP (1) *
                FROM WorkListDet 
                WHERE idWl = @idWl AND tipo = 'WAITSTDPACK' 
                ORDER BY fechaAlta DESC", conn))
                {
                    cmd.Parameters.AddWithValue("@idWl", idWl);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        dataTable.Load(reader);
                    }
                }
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }

        // Verifica si se encontró alguna etiqueta pendiente
        return dataTable.Rows.Count > 0;
    }

    // Actualizar la etiqueta que este en pendiente a otro tipo de estado
    public void ActualizarScrapWld(long id, string codigo)
    {
        // Consulta para actualizar el tipo
        string comandoActualizar = @"
        UPDATE WorkListDet
        SET codscrap = @codigo
        WHERE id = (
            SELECT TOP 1 id
            FROM WorkListDet
            WHERE idWl = @idWl
            AND tipo = 'WAITSCRAP'
            ORDER BY id DESC
        )";

        try
        {
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmdActualizar = new SqlCommand(comandoActualizar, conn))
                {
                    cmdActualizar.Parameters.Add(new SqlParameter("@codigo", codigo));
                    cmdActualizar.Parameters.Add(new SqlParameter("@idWl", id));
                    cmdActualizar.ExecuteNonQuery();
                }
            }
        }
        catch (Exception ex)
        {
            throw ex; // Manejo de excepciones según sea necesario
        }
    }

    public string SeleccionarScrapWld(long id)
    {
        try
        {
            string codScrap = "";
            string comandoSeleccionar = @"
            SELECT codscrap
            FROM WorkListDet
            WHERE id = (
                SELECT TOP 1 id
                FROM WorkListDet
                WHERE idWl = @idWl
                AND tipo = 'WAITSCRAP'
                ORDER BY id DESC
            )";

            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comandoSeleccionar, conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@idWl", id));

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                codScrap = reader["codscrap"].ToString();
                            }
                        }
                    }
                }
            }
            return codScrap;
        }
        catch (Exception ex)
        {
            throw ex; // Manejo de excepciones según sea necesario
        }
    }

    // Actualizar la etiqueta que este en pendiente a otro tipo de estado
    public void ActualizarScrapInvalida(long id, string estado)
    {
        // Consulta para actualizar el tipo
        string comandoActualizar = @"
        UPDATE WorkListDet
        SET tipo = @estado
        WHERE id = (
            SELECT TOP 1 id
            FROM WorkListDet
            WHERE idWl = @idWl
            AND tipo = 'WAITSCRAP'
            ORDER BY id DESC
        )";

        try
        {
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmdActualizar = new SqlCommand(comandoActualizar, conn))
                {
                    cmdActualizar.Parameters.Add(new SqlParameter("@estado", estado));
                    cmdActualizar.Parameters.Add(new SqlParameter("@idWl", id));
                    cmdActualizar.ExecuteNonQuery();
                }
            }
        }
        catch (Exception ex)
        {
            throw ex; // Manejo de excepciones según sea necesario
        }
    }

    // Ver las piezas buenas en la pagina de reportes de todas las lineas
    public DataTable PiezasBuenasParaAPI()
    {
        string comando = @"
        SELECT 
            l.id AS idLinea,
            COUNT(wd.id) AS cuantos
        FROM 
            WorkListDet wd
        LEFT JOIN 
            Linea l ON wd.idWl = l.idWLWorking
        WHERE 
            wd.idWl IN (
                SELECT 
                    idWlWorking 
                FROM 
                    Linea
            ) 
            AND (wd.tipo IS NULL OR wd.tipo = 'IMPRESION')
        GROUP BY 
            l.id;";

        DataTable dataTable = new DataTable();

        try
        {
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open(); // Abrir la conexión

                // Crear el comando SQL
                SqlCommand cmd = new SqlCommand(comando, conn);
                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                adapter.Fill(dataTable);
            }
        } catch (Exception ex) { throw ex; }

        return dataTable;
    }

    // Funcion para la reimpresion, para ver si se imprimio la etiqueta individual
    public bool ExisteEtiquetaIndividual(int idWl, int etiqueta)
    {
        try
        {
            using (SqlConnection con = new SqlConnection(cadena))
            {
                // Consulta para contar las filas de la tabla
                string query = "SELECT COUNT(*) FROM WorkListDet WHERE idWl = @idWl";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@idWl", idWl);

                con.Open();
                int rowCount = (int)cmd.ExecuteScalar(); // Obtiene el conteo de filas

                return etiqueta <= rowCount;
            }
        }
        catch (Exception ex)
        {
            // Manejo de errores
            throw new Exception("Error al verificar la etiqueta.", ex);
        }
    }

    public DataTable GetRowByEtiqueta(int idWl, int etiqueta)
    {
        try
        {
            using (SqlConnection con = new SqlConnection(cadena))
            {
                // Consulta para obtener las filas según el idWl y el tipo de filtro
                string query = @"
                SELECT *
                FROM WorkListDet
                WHERE idWl = @idWl
                AND (tipo = 'IMPRESION' OR tipo = 'INVALIDA' OR tipo = 'PENDIENTE' OR tipo = 'WAITSCRAP' OR tipo = 'WAITSTDPACK')
                ORDER BY id"; // Asegura el orden para seleccionar correctamente la fila

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@idWl", idWl);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();

                con.Open();
                da.Fill(dt);

                // Verifica si la etiqueta solicitada está dentro del rango de filas obtenidas
                if (etiqueta > 0 && etiqueta <= dt.Rows.Count)
                {
                    // Retorna solo la fila correspondiente
                    return dt.AsEnumerable().Skip(etiqueta - 1).Take(1).CopyToDataTable();
                }
                else
                {
                    throw new IndexOutOfRangeException("La etiqueta proporcionada está fuera del rango de las filas obtenidas.");
                }
            }
        }
        catch (Exception ex)
        {
            throw new Exception("Error al obtener el DataTable: " + ex.Message, ex);
        }
    }

    public DataTable FormatoSerie(int idWl)
    {
        try
        {
            using (SqlConnection con = new SqlConnection(cadena))
            {
                // Consulta SQL
                string query = @"
                SELECT TOP 1 *
                FROM Log
                WHERE idWl = @idWl AND tipo = 'STDPACK'
                ORDER BY ID DESC";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@idWl", idWl);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();

                con.Open();
                da.Fill(dt);

                return dt; // Retorna el DataTable con los resultados
            }
        }
        catch (Exception ex)
        {
            // Manejo de errores
            throw new Exception("Error al ejecutar la consulta: " + ex.Message, ex);
        }
    }

    public DataTable ObtenerScrap(string param) {
    try {
        DataTable dt = new DataTable();
        using(SqlConnection conn = new SqlConnection(cadena)) {
            conn.Open();
            string query = @"
            SELECT
            Linea.id AS LineaID,
                CONCAT(Linea.linea, ' ',
                CASE WHEN Linea.lado = 'izquierdo'
                THEN 'LH'
                WHEN Linea.lado = 'derecho'
                THEN 'RH'
                ELSE Linea.lado END) AS Linea,
                COUNT(WorkListDet.id) AS TotalRegistros,
                COUNT(DISTINCT WorkListDet.idWl) AS TotalOrdenesUnicas,
                MIN(WorkListDet.fechaAlta) AS FechaMinima,
                MAX(WorkListDet.fechaAlta) AS FechaMaxima,
                SUM(CASE WHEN DATEPART(HOUR, WorkListDet.fechaAlta) = 7 THEN 1 ELSE 0 END) AS Registros_7AM,
                SUM(CASE WHEN DATEPART(HOUR, WorkListDet.fechaAlta) = 8 THEN 1 ELSE 0 END) AS Registros_8AM,
                SUM(CASE WHEN DATEPART(HOUR, WorkListDet.fechaAlta) = 9 THEN 1 ELSE 0 END) AS Registros_9AM,
                SUM(CASE WHEN DATEPART(HOUR, WorkListDet.fechaAlta) = 10 THEN 1 ELSE 0 END) AS Registros_10AM,
                SUM(CASE WHEN DATEPART(HOUR, WorkListDet.fechaAlta) = 11 THEN 1 ELSE 0 END) AS Registros_11AM,
                SUM(CASE WHEN DATEPART(HOUR, WorkListDet.fechaAlta) = 12 THEN 1 ELSE 0 END) AS Registros_12PM,
                SUM(CASE WHEN DATEPART(HOUR, WorkListDet.fechaAlta) = 13 THEN 1 ELSE 0 END) AS Registros_1PM,
                SUM(CASE WHEN DATEPART(HOUR, WorkListDet.fechaAlta) = 14 THEN 1 ELSE 0 END) AS Registros_2PM,
                SUM(CASE WHEN DATEPART(HOUR, WorkListDet.fechaAlta) = 15 THEN 1 ELSE 0 END) AS Registros_3PM,
                SUM(CASE WHEN DATEPART(HOUR, WorkListDet.fechaAlta) = 16 THEN 1 ELSE 0 END) AS Registros_4PM,
                SUM(CASE WHEN DATEPART(HOUR, WorkListDet.fechaAlta) = 17 THEN 1 ELSE 0 END) AS Registros_5PM,
                SUM(CASE WHEN DATEPART(HOUR, WorkListDet.fechaAlta) = 18 THEN 1 ELSE 0 END) AS Registros_6PM,
                SUM(CASE WHEN DATEPART(HOUR, WorkListDet.fechaAlta) = 19 THEN 1 ELSE 0 END) AS Registros_7PM,
                SUM(CASE WHEN DATEPART(HOUR, WorkListDet.fechaAlta) < 7 OR DATEPART(HOUR, WorkListDet.fechaAlta) > 19 THEN 1 ELSE 0 END) AS Registros_FueraIntervalo
            FROM
            WorkListDet
            LEFT JOIN
            WorkList ON WorkListDet.idWl = WorkList.id
            LEFT JOIN
            Linea ON WorkList.estacion = Linea.id " +
                param +
                @"
            AND WorkListDet.tipo = 'INVALIDA'
            GROUP BY
            Linea.id,
                Linea.linea,
                Linea.lado
            ORDER BY
            Linea.linea ASC;
            ";

            using(SqlCommand cmd = new SqlCommand(query, conn)) {
                using(SqlDataAdapter da = new SqlDataAdapter(cmd)) {
                da.Fill(dt);
                return dt;
                }
            }
        }
    } catch (Exception ex) {
        throw new Exception("Error al obtener el scrap.", ex);
    }
    }

    public DataTable reporteDeProduccion(string param) {
    try {
        DataTable dt = new DataTable();
        using(SqlConnection conn = new SqlConnection(cadena)) {
            conn.Open();
            string query = @"
            SELECT
            WorkListDet.nParte,
                WorkList.orden,
                Linea.id AS LineaID,
                CONCAT(Linea.linea, ' ',
                CASE WHEN Linea.lado = 'izquierdo'
                THEN 'LH'
                WHEN Linea.lado = 'derecho'
                THEN 'RH'
                ELSE Linea.lado END) AS Linea,
                COUNT(WorkListDet.id) AS TotalRegistros,
                COUNT(DISTINCT WorkListDet.idWl) AS TotalOrdenesUnicas,
                MIN(WorkListDet.fechaAlta) AS FechaMinima,
                MAX(WorkListDet.fechaAlta) AS FechaMaxima,
                --Registros Inválidos
            SUM(CASE WHEN WorkListDet.tipo = 'INVALIDA'
                AND DATEPART(HOUR, WorkListDet.fechaAlta) = 7 THEN 1 ELSE 0 END) AS Registros_Invalidos_7AM,
                SUM(CASE WHEN WorkListDet.tipo = 'INVALIDA'
                AND DATEPART(HOUR, WorkListDet.fechaAlta) = 8 THEN 1 ELSE 0 END) AS Registros_Invalidos_8AM,
                SUM(CASE WHEN WorkListDet.tipo = 'INVALIDA'
                AND DATEPART(HOUR, WorkListDet.fechaAlta) = 9 THEN 1 ELSE 0 END) AS Registros_Invalidos_9AM,
                SUM(CASE WHEN WorkListDet.tipo = 'INVALIDA'
                AND DATEPART(HOUR, WorkListDet.fechaAlta) = 10 THEN 1 ELSE 0 END) AS Registros_Invalidos_10AM,
                SUM(CASE WHEN WorkListDet.tipo = 'INVALIDA'
                AND DATEPART(HOUR, WorkListDet.fechaAlta) = 11 THEN 1 ELSE 0 END) AS Registros_Invalidos_11AM,
                SUM(CASE WHEN WorkListDet.tipo = 'INVALIDA'
                AND DATEPART(HOUR, WorkListDet.fechaAlta) = 12 THEN 1 ELSE 0 END) AS Registros_Invalidos_12PM,
                SUM(CASE WHEN WorkListDet.tipo = 'INVALIDA'
                AND DATEPART(HOUR, WorkListDet.fechaAlta) = 13 THEN 1 ELSE 0 END) AS Registros_Invalidos_1PM,
                SUM(CASE WHEN WorkListDet.tipo = 'INVALIDA'
                AND DATEPART(HOUR, WorkListDet.fechaAlta) = 14 THEN 1 ELSE 0 END) AS Registros_Invalidos_2PM,
                SUM(CASE WHEN WorkListDet.tipo = 'INVALIDA'
                AND DATEPART(HOUR, WorkListDet.fechaAlta) = 15 THEN 1 ELSE 0 END) AS Registros_Invalidos_3PM,
                SUM(CASE WHEN WorkListDet.tipo = 'INVALIDA'
                AND DATEPART(HOUR, WorkListDet.fechaAlta) = 16 THEN 1 ELSE 0 END) AS Registros_Invalidos_4PM,
                SUM(CASE WHEN WorkListDet.tipo = 'INVALIDA'
                AND DATEPART(HOUR, WorkListDet.fechaAlta) = 17 THEN 1 ELSE 0 END) AS Registros_Invalidos_5PM,
                SUM(CASE WHEN WorkListDet.tipo = 'INVALIDA'
                AND DATEPART(HOUR, WorkListDet.fechaAlta) = 18 THEN 1 ELSE 0 END) AS Registros_Invalidos_6PM,
                SUM(CASE WHEN WorkListDet.tipo = 'INVALIDA'
                AND DATEPART(HOUR, WorkListDet.fechaAlta) = 19 THEN 1 ELSE 0 END) AS Registros_Invalidos_7PM,
                SUM(CASE WHEN WorkListDet.tipo = 'INVALIDA'
                AND(DATEPART(HOUR, WorkListDet.fechaAlta) < 7 OR DATEPART(HOUR, WorkListDet.fechaAlta) > 19) THEN 1 ELSE 0 END) AS Registros_Invalidos_FueraIntervalo,
                --Registros Impresos
            SUM(CASE WHEN WorkListDet.tipo = 'IMPRESION'
                AND DATEPART(HOUR, WorkListDet.fechaAlta) = 7 THEN 1 ELSE 0 END) AS Registros_Impresos_7AM,
                SUM(CASE WHEN WorkListDet.tipo = 'IMPRESION'
                AND DATEPART(HOUR, WorkListDet.fechaAlta) = 8 THEN 1 ELSE 0 END) AS Registros_Impresos_8AM,
                SUM(CASE WHEN WorkListDet.tipo = 'IMPRESION'
                AND DATEPART(HOUR, WorkListDet.fechaAlta) = 9 THEN 1 ELSE 0 END) AS Registros_Impresos_9AM,
                SUM(CASE WHEN WorkListDet.tipo = 'IMPRESION'
                AND DATEPART(HOUR, WorkListDet.fechaAlta) = 10 THEN 1 ELSE 0 END) AS Registros_Impresos_10AM,
                SUM(CASE WHEN WorkListDet.tipo = 'IMPRESION'
                AND DATEPART(HOUR, WorkListDet.fechaAlta) = 11 THEN 1 ELSE 0 END) AS Registros_Impresos_11AM,
                SUM(CASE WHEN WorkListDet.tipo = 'IMPRESION'
                AND DATEPART(HOUR, WorkListDet.fechaAlta) = 12 THEN 1 ELSE 0 END) AS Registros_Impresos_12PM,
                SUM(CASE WHEN WorkListDet.tipo = 'IMPRESION'
                AND DATEPART(HOUR, WorkListDet.fechaAlta) = 13 THEN 1 ELSE 0 END) AS Registros_Impresos_1PM,
                SUM(CASE WHEN WorkListDet.tipo = 'IMPRESION'
                AND DATEPART(HOUR, WorkListDet.fechaAlta) = 14 THEN 1 ELSE 0 END) AS Registros_Impresos_2PM,
                SUM(CASE WHEN WorkListDet.tipo = 'IMPRESION'
                AND DATEPART(HOUR, WorkListDet.fechaAlta) = 15 THEN 1 ELSE 0 END) AS Registros_Impresos_3PM,
                SUM(CASE WHEN WorkListDet.tipo = 'IMPRESION'
                AND DATEPART(HOUR, WorkListDet.fechaAlta) = 16 THEN 1 ELSE 0 END) AS Registros_Impresos_4PM,
                SUM(CASE WHEN WorkListDet.tipo = 'IMPRESION'
                AND DATEPART(HOUR, WorkListDet.fechaAlta) = 17 THEN 1 ELSE 0 END) AS Registros_Impresos_5PM,
                SUM(CASE WHEN WorkListDet.tipo = 'IMPRESION'
                AND DATEPART(HOUR, WorkListDet.fechaAlta) = 18 THEN 1 ELSE 0 END) AS Registros_Impresos_6PM,
                SUM(CASE WHEN WorkListDet.tipo = 'IMPRESION'
                AND DATEPART(HOUR, WorkListDet.fechaAlta) = 19 THEN 1 ELSE 0 END) AS Registros_Impresos_7PM,
                SUM(CASE WHEN WorkListDet.tipo = 'IMPRESION'
                AND(DATEPART(HOUR, WorkListDet.fechaAlta) < 7 OR DATEPART(HOUR, WorkListDet.fechaAlta) > 19) THEN 1 ELSE 0 END) AS Registros_Impresos_FueraIntervalo,
                Producto.Clave AS ProductoClave,
                Producto.Descripcion AS ProductoDescripcion,
                Cliente.Clave AS ClienteClave,
                Cliente.Descripcion AS ClienteDescripcion
            FROM
            WorkListDet
            LEFT JOIN
            WorkList ON WorkListDet.idWl = WorkList.id
            LEFT JOIN
            Linea ON WorkList.estacion = Linea.id
            LEFT JOIN
            Producto ON WorkListDet.nParte = Producto.Clave
            LEFT JOIN
            Cliente ON Producto.IDCliente = Cliente.ID " +
                param +
                @"
            GROUP BY
            WorkListDet.nParte,
                WorkList.orden,
                Linea.id,
                Linea.linea,
                Linea.lado,
                Producto.Clave,
                Producto.Descripcion,
                Cliente.Clave,
                Cliente.Descripcion
            ORDER BY
            Linea.linea ASC;
            ";

            using(SqlCommand cmd = new SqlCommand(query, conn)) {
                using(SqlDataAdapter da = new SqlDataAdapter(cmd)) {
                da.Fill(dt);
                return dt;
                }
            }
        }
    } catch (Exception ex) {
        throw new Exception("Error al obtener el reporte.", ex);
    }
    }

   // Método para obtener el total acumulado de piezas de la orden
    public int totalPiezas()
    {
        try
        {
            int total = 0;
            comando = "SELECT COUNT(id) AS total FROM WorkListDet WHERE idWl = @idWl";
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(comando, conn))
                {
                    cmd.Parameters.AddWithValue("@idWl", idWl);
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                total = int.Parse(reader["total"].ToString());
                            }
                        }
                    }
                }
            }
            return total;
        }
        catch (Exception ex)
        {
            throw new Exception("Error al calcular el total de piezas.", ex);
        }
    }

// Método para verificar secuencia estricta (1, 2, 3...)
public int ObtenerPendienteAnterior(long idWl, int consecutivoActual)
{
    try
    {
        // Busca si hay alguna etiqueta menor pendiente o en espera de scrap
        string comando = @"
            SELECT TOP 1 consecutivo 
            FROM WorkListDet 
            WHERE idWl = @idWl 
              AND (tipo = 'PENDIENTE' OR tipo = 'WAITSCRAP') 
              AND consecutivo < @consecutivoActual
            ORDER BY consecutivo ASC";

        using (SqlConnection conn = new SqlConnection(cadena))
        {
            conn.Open();
            using (SqlCommand cmd = new SqlCommand(comando, conn))
            {
                cmd.Parameters.AddWithValue("@idWl", idWl);
                cmd.Parameters.AddWithValue("@consecutivoActual", consecutivoActual);

                object result = cmd.ExecuteScalar();
                if (result != null && result != DBNull.Value)
                {
                    return Convert.ToInt32(result);
                }
            }
        }
        return 0; 
    }
    catch (Exception ex) { throw ex; }
}

// Método para invalidar una etiqueta específica por su ID
public void InvalidarEtiquetaPorID(long idDetalle, string codigoScrap)
{
    string comando = "UPDATE WorkListDet SET tipo = 'INVALIDA', codscrap = @codScrap WHERE id = @id";
    try
    {
        using (SqlConnection conn = new SqlConnection(cadena))
        {
            conn.Open();
            using (SqlCommand cmd = new SqlCommand(comando, conn))
            {
                cmd.Parameters.AddWithValue("@codScrap", codigoScrap);
                cmd.Parameters.AddWithValue("@id", idDetalle);
                cmd.ExecuteNonQuery();
            }
        }
    }
    catch (Exception ex) { throw ex; }
}

// Método FIFO para marcar WAITSCRAP (la siguiente disponible, no la última)
public void ActualizarSiguientePendienteAScrap(long idWl, string estado, string codigoScrap)
{
string comandoActualizar = @"
    UPDATE WorkListDet
    SET tipo = @estado, 
        codscrap = @codigoScrap
    WHERE id = (
        SELECT TOP 1 id
        FROM WorkListDet
        WHERE idWl = @idWl
        AND tipo = 'PENDIENTE'
        ORDER BY consecutivo ASC
    )";

    try
    {
        using (SqlConnection conn = new SqlConnection(cadena))
        {
            conn.Open();
            using (SqlCommand cmdActualizar = new SqlCommand(comandoActualizar, conn))
            {
                cmdActualizar.Parameters.Add(new SqlParameter("@estado", estado));
                cmdActualizar.Parameters.Add(new SqlParameter("@codigoScrap", codigoScrap));
                cmdActualizar.Parameters.Add(new SqlParameter("@idWl", idWl));
                cmdActualizar.ExecuteNonQuery();
            }
        }
    }
    catch (Exception ex) { throw ex; }
}

// Método para actualizar estatus por ID exacto (usado en EtiquetaImpresa)
public void ActualizarEstatusPorID(long idDetalle, string estado)
{
    string comando = "UPDATE WorkListDet SET tipo = @estado WHERE id = @id";
    try
    {
        using (SqlConnection conn = new SqlConnection(cadena))
        {
            conn.Open();
            using (SqlCommand cmd = new SqlCommand(comando, conn))
            {
                cmd.Parameters.AddWithValue("@estado", estado);
                cmd.Parameters.AddWithValue("@id", idDetalle);
                cmd.ExecuteNonQuery();
            }
        }
    }
    catch (Exception ex) { throw ex; }
}

// Método para obtener la siguiente etiqueta disponible (La más vieja pendiente)
public int ObtenerSiguientePendiente(long idWl)
{
    try
    {
        string comando = @"
            SELECT TOP 1 consecutivo 
            FROM WorkListDet 
            WHERE idWl = @idWl 
              AND (tipo = 'PENDIENTE' OR tipo = 'WAITSCRAP') 
            ORDER BY consecutivo ASC";

        using (SqlConnection conn = new SqlConnection(cadena))
        {
            conn.Open();
            using (SqlCommand cmd = new SqlCommand(comando, conn))
            {
                cmd.Parameters.AddWithValue("@idWl", idWl);
                object result = cmd.ExecuteScalar();
                
                if (result != null && result != DBNull.Value)
                {
                    return Convert.ToInt32(result);
                }
            }
        }
        return 0; // No hay pendientes
    }
    catch (Exception ex) { throw ex; }
}

// Método para contar solo las piezas realmente validadas (IMPRESION)
public int ContarPiezasBuenas(long idWl)
{
    try
    {
        // Solo contamos las que dicen 'IMPRESION'
        string comando = "SELECT COUNT(id) FROM WorkListDet WHERE idWl = @idWl AND tipo = 'IMPRESION'";

        using (SqlConnection conn = new SqlConnection(cadena))
        {
            conn.Open();
            using (SqlCommand cmd = new SqlCommand(comando, conn))
            {
                cmd.Parameters.AddWithValue("@idWl", idWl);
                object result = cmd.ExecuteScalar();
                
                if (result != null && result != DBNull.Value)
                {
                    return Convert.ToInt32(result);
                }
            }
        }
        return 0;
    }
    catch (Exception ex) { throw ex; }
}

// Agrega esto en tu clase WorkListDet.cs

public bool ExisteConsecutivo(long idWl, int numConsecutivo)
{
    try
    {
        string comando = "SELECT COUNT(1) FROM WorkListDet WHERE idWl = @idWl AND consecutivo = @consecutivo";
        using (SqlConnection conn = new SqlConnection(cadena))
        {
            conn.Open();
            using (SqlCommand cmd = new SqlCommand(comando, conn))
            {
                cmd.Parameters.AddWithValue("@idWl", idWl);
                cmd.Parameters.AddWithValue("@consecutivo", numConsecutivo);
                
                int count = (int)cmd.ExecuteScalar();
                return count > 0;
            }
        }
    }
    catch { return false; }
}

public string ObtenerEstatusPorConsecutivo(long idWl, int consecutivoBusqueda)
{
    string estatus = "";
    try
    {
        comando = @"SELECT TOP 1 tipo 
                    FROM WorkListDet 
                    WHERE idWl = @idWl AND consecutivo = @consecutivo 
                    ORDER BY fechaAlta DESC";

        using (SqlConnection conn = new SqlConnection(cadena))
        {
            conn.Open();
            using (SqlCommand cmd = new SqlCommand(comando, conn))
            {
                cmd.Parameters.AddWithValue("@idWl", idWl);
                cmd.Parameters.AddWithValue("@consecutivo", consecutivoBusqueda);

                object result = cmd.ExecuteScalar();
                if (result != null)
                {
                    estatus = result.ToString();
                }
            }
        }
    }
    catch (Exception ex)
    {
        throw new Exception("Error al obtener el estatus de la etiqueta.", ex);
    }
    return estatus;
}

}