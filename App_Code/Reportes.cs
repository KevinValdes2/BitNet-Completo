using System;
using System.Collections.Generic;
using System.Configuration;
using System.Web;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;

/// <summary>
/// Clase de reportes para BitNet. Centraliza consultas a SQL Server para:
/// - Órdenes por rango
/// - Reporte hora x hora por molde
/// - Totales de turno
/// - Listas de líneas y moldes alineadas a la ventana de turno ajustada
/// - Métricas de disponibilidad (tiempos de paro)
/// - Utilitarios varios (config, info faltante, etc.)
/// 
/// Nota clave: todas las consultas que alimentan UI y cálculos de reporte
/// quedan sincronizadas a la MISMA ventana [inicioTurno, inicioTurno+12h)
/// aplicando 'horasDeAjuste' a los timestamps de BD.
/// </summary>
public class Reportes
{
    // ===== Conexión =====
    private string cadenaDeConexion;

    /// <summary>
    /// Constructor: inicializa la cadena de conexión desde web.config ("conexion").
    /// </summary>
    public Reportes()
    {
        cadenaDeConexion = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;
    }

    // ===== Helpers =====

    /// <summary>
    /// Devuelve el ajuste de horas (int) desde la tabla Configuracion.horasDeAjuste.
    /// Se usa para llevar los timestamps de BD a la zona del front.
    /// </summary>
    public int obtenerAjusteDeHoras()
    {
        int AjusteDeHoras = 0;
        const string query = "SELECT horasDeAjuste FROM Configuracion";
        try
        {
            using (var sqlConnection = new SqlConnection(cadenaDeConexion))
            {
                sqlConnection.Open();
                using (var sqlCommand = new SqlCommand(query, sqlConnection))
                {
                    var result = sqlCommand.ExecuteScalar();
                    if (result != null && result != DBNull.Value)
                        AjusteDeHoras = Convert.ToInt32(result);
                }
            }
        }
        catch (Exception ex)
        {
            // Logeable si aplica en tu proyecto.
            Console.WriteLine("Error al obtener el AjusteDeHoras: " + ex.Message);
        }
        return AjusteDeHoras;
    }

    /// <summary>
    /// Helper para obtener la ventana de 12 horas del turno.
    /// Recibe el inicio del turno (07:00 o 19:00) y devuelve inicio y fin.
    /// </summary>
    private static void ObtenerVentanaTurno(DateTime inicioTurno, out DateTime inicio, out DateTime fin)
    {
        inicio = inicioTurno;
        fin = inicioTurno.AddHours(12);
    }

    // ===== Órdenes =====

    /// <summary>
    /// Obtiene órdenes dentro de un rango de fechas (sin aplicar horasDeAjuste).
    /// Si 'line_plnt' != 0, aplica filtro por esa planta.
    /// </summary>
    public DataTable ObtenerOrdenes(DateTime fechaInicio, DateTime fechaFin, int line_plnt)
    {
        var dt = new DataTable();
        using (var conn = new SqlConnection(cadenaDeConexion))
        {
            conn.Open();

            var sb = new StringBuilder();
            sb.AppendLine(@"SELECT 
    O.orden            AS OrdenNumero,
    P.Clave            AS ParteNumero,
    O.cantidad         AS CantidadRequerida,
    ISNULL(O.qty_backf, 0) AS CantidadBackflush,
    ISNULL(O.qty_deliv, 0) AS CantidadEntregada,
    O.fechaAlta        AS FechaAlta,
    O.estatus          AS Estatus,
    CONCAT(L.linea, ' ',
           CASE 
               WHEN L.lado = 'izquierdo' THEN 'LH'
               WHEN L.lado = 'derecho'   THEN 'RH'
               ELSE L.lado
           END)         AS nombreLinea,
    ISNULL(WLDI.cantidadImpresion, 0) AS cantidadImpresion,
    ISNULL(WLDN.cantidadInvalida,  0) AS cantidadInvalida
FROM Ordenes O
JOIN Producto P 
    ON O.nParte = P.id
JOIN Linea L 
    ON O.linea = L.numero
LEFT JOIN WorkList WL
    ON O.orden = WL.orden
LEFT JOIN (
    SELECT idWl, COUNT(*) AS cantidadImpresion
    FROM WorkListDet
    WHERE tipo = 'IMPRESION'
    GROUP BY idWl
) WLDI
    ON WL.id = WLDI.idWl
LEFT JOIN (
    SELECT idWl, COUNT(*) AS cantidadInvalida
    FROM WorkListDet
    WHERE tipo = 'INVALIDA'
    GROUP BY idWl
) WLDN
    ON WL.id = WLDN.idWl
WHERE O.FechaAlta >= @fechaInicio 
  AND O.FechaAlta <  @fechaFin");

            if (line_plnt != 0)
                sb.AppendLine("  AND O.line_plnt = @line_plnt");

            using (var cmd = new SqlCommand(sb.ToString(), conn))
            {
                cmd.Parameters.AddWithValue("@fechaInicio", fechaInicio);
                cmd.Parameters.AddWithValue("@fechaFin", fechaFin);
                if (line_plnt != 0)
                    cmd.Parameters.AddWithValue("@line_plnt", line_plnt);

                using (var da = new SqlDataAdapter(cmd))
                    da.Fill(dt);
            }
        }

        return dt;
    }

    /// <summary>
    /// Retorna la fecha mínima de Ordenes.fechaAlta o DateTime.Today si no hay registros.
    /// </summary>
    public DateTime ObtenerFechaInicioGlobal()
    {
        using (var conn = new SqlConnection(cadenaDeConexion))
        {
            conn.Open();
            using (var cmd = new SqlCommand("SELECT MIN(fechaAlta) FROM Ordenes", conn))
            {
                object obj = cmd.ExecuteScalar();
                if (obj != null && obj != DBNull.Value)
                    return Convert.ToDateTime(obj);
                return DateTime.Today;
            }
        }
    }

    // ===== Reporte Hora x Hora =====

    /// <summary>
    /// Reporte hora x hora (12 h) para un molde.
    /// - Aplica horasDeAjuste a WorkListDet.fechaAlta.
    /// - Cuenta por lado (LH/RH) y tipo (IMPRESION/INVALIDA).
    /// - Devuelve además las listas de nParte por hora y MetaPieza como "Meta".
    /// </summary>
    public DataTable reporteMaquina(DateTime fechaInicio, string molde)
    {
        try
        {
            int ajusteDeHoras = obtenerAjusteDeHoras();
            var dataTable = new DataTable();

            using (var sqlConnection = new SqlConnection(cadenaDeConexion))
            {
                sqlConnection.Open();
                DateTime fechaFin = fechaInicio.AddHours(12);

                string query = @"
DECLARE @EsTurnoDia BIT = CASE WHEN DATEPART(HOUR, @FechaInicio) = 7 THEN 1 ELSE 0 END;

WITH Numeros AS (
    SELECT 0 AS Num
    UNION ALL SELECT 1 UNION ALL SELECT 2 UNION ALL SELECT 3 
    UNION ALL SELECT 4 UNION ALL SELECT 5 UNION ALL SELECT 6 
    UNION ALL SELECT 7 UNION ALL SELECT 8 UNION ALL SELECT 9 
    UNION ALL SELECT 10 UNION ALL SELECT 11
),
HorasCompletas AS (
    SELECT 
        CASE 
            WHEN @EsTurnoDia = 1 THEN 7 + Num
            ELSE 
                CASE 
                    WHEN Num <= 4 THEN 19 + Num
                    WHEN Num > 4 THEN Num - 5
                END
        END AS HoraDelDia,
        CASE 
            WHEN @EsTurnoDia = 1 THEN 7 + Num
            ELSE 
                CASE 
                    WHEN Num <= 4 THEN 19 + Num
                    WHEN Num > 4 THEN Num - 5 + 24
                END
        END AS OrdenHora
    FROM Numeros
),
MetaPieza AS (
    SELECT TOP 1 Producto.metaPieza AS MetaPieza
    FROM Producto
    WHERE Producto.molde = @Molde
),
DatosHora AS (
    SELECT 
        DATEPART(HOUR, DATEADD(HOUR, @HorasAjuste, WorkListDet.fechaAlta)) AS HoraDelDia,
        DATEADD(HOUR, @HorasAjuste, WorkListDet.fechaAlta)                  AS fechaAltaAjustada,
        WorkListDet.tipo,
        Linea.lado,
        WorkListDet.nParte
    FROM WorkListDet
    LEFT JOIN WorkList ON WorkListDet.idWl = WorkList.id
    LEFT JOIN Linea    ON WorkList.estacion = Linea.id
    LEFT JOIN Producto ON WorkListDet.nParte = Producto.Clave
    WHERE Producto.molde = @Molde
      AND WorkListDet.tipo IN ('IMPRESION','INVALIDA')
      AND DATEADD(HOUR, @HorasAjuste, WorkListDet.fechaAlta) >= @FechaInicio
      AND DATEADD(HOUR, @HorasAjuste, WorkListDet.fechaAlta) <  @FechaFin
)
SELECT 
    CAST(HC.HoraDelDia AS VARCHAR(2)) AS HoraDelDia,
    COALESCE((SELECT CAST(MetaPieza.MetaPieza AS VARCHAR) FROM MetaPieza), '0') AS Meta,
    COALESCE(SUM(CASE WHEN D.lado = 'izquierdo' AND D.tipo = 'IMPRESION' THEN 1 ELSE 0 END), 0) AS [Registros_impresos_LH],
    COALESCE(SUM(CASE WHEN D.lado = 'izquierdo' AND D.tipo = 'INVALIDA' THEN 1 ELSE 0 END), 0) AS [Registros_invalidos_LH],
    COALESCE(SUM(CASE WHEN D.lado = 'derecho'   AND D.tipo = 'IMPRESION' THEN 1 ELSE 0 END), 0) AS [Registros_impresos_RH],
    COALESCE(SUM(CASE WHEN D.lado = 'derecho'   AND D.tipo = 'INVALIDA' THEN 1 ELSE 0 END), 0) AS [Registros_invalidos_RH],
    STUFF((SELECT DISTINCT ', ' + D2.nParte
           FROM DatosHora D2
           WHERE D2.lado = 'izquierdo' AND D2.HoraDelDia = HC.HoraDelDia
           FOR XML PATH(''), TYPE).value('.', 'NVARCHAR(MAX)'), 1, 2, '') AS nParte_LH,
    STUFF((SELECT DISTINCT ', ' + D2.nParte
           FROM DatosHora D2
           WHERE D2.lado = 'derecho'  AND D2.HoraDelDia = HC.HoraDelDia
           FOR XML PATH(''), TYPE).value('.', 'NVARCHAR(MAX)'), 1, 2, '') AS nParte_RH
FROM HorasCompletas HC
LEFT JOIN DatosHora D
       ON HC.HoraDelDia = D.HoraDelDia
ORDER BY HC.OrdenHora;";

                using (var sqlCommand = new SqlCommand(query, sqlConnection))
                {
                    sqlCommand.Parameters.AddWithValue("@Molde", molde);
                    sqlCommand.Parameters.AddWithValue("@HorasAjuste", ajusteDeHoras);
                    sqlCommand.Parameters.AddWithValue("@FechaInicio", fechaInicio);
                    sqlCommand.Parameters.AddWithValue("@FechaFin", fechaFin);

                    using (var da = new SqlDataAdapter(sqlCommand))
                        da.Fill(dataTable);
                }
            }
            return dataTable;
        }
        catch (Exception ex)
        {
            throw new Exception("Error al obtener el reporte hora x hora.", ex);
        }
    }

    /// <summary>
    /// Totales LH/RH de un molde dentro de la ventana del turno (12 h) con horasDeAjuste.
    /// </summary>
    public DataTable reporteMaquinaTotales(DateTime fechaInicio, string molde)
    {
        try
        {
            var dataTable = new DataTable();
            using (var sqlConnection = new SqlConnection(cadenaDeConexion))
            {
                sqlConnection.Open();
                DateTime fechaFin = fechaInicio.AddHours(12);
                int horas = obtenerAjusteDeHoras();

                string query = @"
SELECT 
    Producto.molde,
    COALESCE(SUM(CASE WHEN Linea.lado = 'izquierdo' AND WorkListDet.tipo = 'IMPRESION' THEN 1 ELSE 0 END), 0) AS [Total_Registros_impresos_LH],
    COALESCE(SUM(CASE WHEN Linea.lado = 'izquierdo' AND WorkListDet.tipo = 'INVALIDA'  THEN 1 ELSE 0 END), 0) AS [Total_Registros_invalidos_LH],
    COALESCE(SUM(CASE WHEN Linea.lado = 'derecho'   AND WorkListDet.tipo = 'IMPRESION' THEN 1 ELSE 0 END), 0) AS [Total_Registros_impresos_RH],
    COALESCE(SUM(CASE WHEN Linea.lado = 'derecho'   AND WorkListDet.tipo = 'INVALIDA'  THEN 1 ELSE 0 END), 0) AS [Total_Registros_invalidos_RH]
FROM WorkListDet
LEFT JOIN WorkList ON WorkListDet.idWl = WorkList.id
LEFT JOIN Linea    ON WorkList.estacion = Linea.id
LEFT JOIN Producto ON WorkListDet.nParte = Producto.Clave
WHERE Producto.molde = @Molde
  AND WorkListDet.tipo IN ('IMPRESION','INVALIDA')
  AND DATEADD(HOUR, @HorasAjuste, WorkListDet.fechaAlta) >= @FechaInicio
  AND DATEADD(HOUR, @HorasAjuste, WorkListDet.fechaAlta) <  @FechaFin
GROUP BY Producto.molde;";

                using (var sqlCommand = new SqlCommand(query, sqlConnection))
                {
                    sqlCommand.Parameters.AddWithValue("@Molde", molde);
                    sqlCommand.Parameters.AddWithValue("@HorasAjuste", horas);
                    sqlCommand.Parameters.AddWithValue("@FechaInicio", fechaInicio);
                    sqlCommand.Parameters.AddWithValue("@FechaFin", fechaFin);

                    using (var da = new SqlDataAdapter(sqlCommand))
                        da.Fill(dataTable);
                }
            }
            return dataTable;
        }
        catch (Exception ex)
        {
            throw new Exception("Error al obtener totales de turno.", ex);
        }
    }

    // ===== Listas para filtros (alineadas a turno ajustado) =====

    /// <summary>
    /// Devuelve líneas activas (linea / machineName) que tuvieron lecturas en la ventana de turno,
    /// aplicando horasDeAjuste sobre WorkListDet.fechaAlta.
    /// </summary>
public DataTable ObtenerListaDeLineasActivasEnWorkListDet(DateTime fechaInicio)
{
    try
    {
        DataTable dataTable = new DataTable();
        using (SqlConnection sqlConnection = new SqlConnection(cadenaDeConexion))
        {
            sqlConnection.Open();

            // Ventana de 12h y horas de ajuste aplicadas al WHERE
            DateTime fechaFin = fechaInicio.AddHours(12);
            int horasAjuste = obtenerAjusteDeHoras();

            string query = @"
SELECT DISTINCT 
    L.linea,
    L.machineName,
    (L.linea + ' - ' + L.machineName) AS LineaMachine
FROM WorkListDet AS WLD
INNER JOIN WorkList AS WL ON WL.id = WLD.idWl
INNER JOIN Linea    AS L  ON L.id = WL.estacion
WHERE WLD.tipo IN ('IMPRESION','INVALIDA')
  AND DATEADD(HOUR, @HorasAjuste, WLD.fechaAlta) >= @FechaInicio
  AND DATEADD(HOUR, @HorasAjuste, WLD.fechaAlta) <  @FechaFin
ORDER BY L.linea DESC;";

            using (SqlCommand sqlCommand = new SqlCommand(query, sqlConnection))
            {
                sqlCommand.Parameters.AddWithValue("@HorasAjuste", horasAjuste);
                sqlCommand.Parameters.AddWithValue("@FechaInicio", fechaInicio);
                sqlCommand.Parameters.AddWithValue("@FechaFin",    fechaFin);

                using (SqlDataAdapter da = new SqlDataAdapter(sqlCommand))
                {
                    da.Fill(dataTable);
                }
            }
        }
        return dataTable;
    }
    catch (Exception ex)
    {
        throw new Exception("Error al obtener el listado de líneas activas.", ex);
    }
}

    /// <summary>
    /// Devuelve todas las líneas (id + nombre formateado) con lecturas entre fechas,
    /// aplicando horasDeAjuste sobre WorkListDet.fechaAlta.
    /// </summary>
 public DataTable ObtenerListaDeTodasLasLineas(DateTime fechaInicio, DateTime fechaFin)
{
    try
    {
        DataTable dataTable = new DataTable();
        using (SqlConnection sqlConnection = new SqlConnection(cadenaDeConexion))
        {
            sqlConnection.Open();

            int horasAjuste = obtenerAjusteDeHoras();

            string query = @"
SELECT DISTINCT
    Linea.id AS MaquinaID,
    Linea.linea,
    Linea.machineName,
    (Linea.linea + ' - ' + Linea.machineName) AS LineaMachine
FROM WorkListDet
INNER JOIN WorkList 
    ON WorkListDet.idWl  = WorkList.id
INNER JOIN Linea 
    ON WorkList.estacion = Linea.id
WHERE WorkListDet.tipo IN ('IMPRESION','INVALIDA')
  AND DATEADD(HOUR, @HorasAjuste, WorkListDet.fechaAlta) >= @FechaInicio
  AND DATEADD(HOUR, @HorasAjuste, WorkListDet.fechaAlta) <  @FechaFin
ORDER BY Linea.linea;";

            using (SqlCommand sqlCommand = new SqlCommand(query, sqlConnection))
            {
                sqlCommand.Parameters.AddWithValue("@HorasAjuste", horasAjuste);
                sqlCommand.Parameters.AddWithValue("@FechaInicio", fechaInicio);
                sqlCommand.Parameters.AddWithValue("@FechaFin",    fechaFin);

                using (SqlDataAdapter da = new SqlDataAdapter(sqlCommand))
                {
                    da.Fill(dataTable);
                }
            }
        }
        return dataTable;
    }
    catch (Exception ex)
    {
        throw new Exception("Error al obtener el reporte.", ex);
    }
}

/// <summary>
/// Estaciones para ReporteProduccion en el rango dado, aplicando horasDeAjuste.
/// Devuelve:
///   - MaquinaID : Linea.id
///   - Maquina   : "<linea> <LH|RH|lado> - <machineName>"
///   - (opcionales) linea, machineName, lado
/// </summary>
public DataTable ObtenerLineasParaReporteProduccion(DateTime fechaInicio, DateTime fechaFin)
{
    try
    {
        var dt = new DataTable();
        using (var cn = new SqlConnection(cadenaDeConexion))
        {
            cn.Open();

            int horasAjuste = obtenerAjusteDeHoras();

            string sql = @"
SELECT DISTINCT
    L.id AS MaquinaID,
    CONCAT(
        L.linea, ' ',
        CASE 
            WHEN L.lado = 'izquierdo' THEN 'LH'
            WHEN L.lado = 'derecho'   THEN 'RH'
            ELSE L.lado
        END,
        ' - ',
        L.machineName
    ) AS Maquina,
    L.linea,
    L.machineName,
    L.lado
FROM WorkListDet WLD
JOIN WorkList     WL ON WLD.idWl     = WL.id
JOIN Linea        L  ON WL.estacion  = L.id
WHERE WLD.tipo IN ('IMPRESION','INVALIDA')
  AND DATEADD(HOUR, @HorasAjuste, WLD.fechaAlta) >= @FechaInicio
  AND DATEADD(HOUR, @HorasAjuste, WLD.fechaAlta) <  @FechaFin
ORDER BY Maquina;";

            using (var cmd = new SqlCommand(sql, cn))
            {
                cmd.Parameters.AddWithValue("@HorasAjuste", horasAjuste);
                cmd.Parameters.AddWithValue("@FechaInicio", fechaInicio);
                cmd.Parameters.AddWithValue("@FechaFin",    fechaFin);

                using (var da = new SqlDataAdapter(cmd))
                    da.Fill(dt);
            }
        }
        return dt;
    }
    catch (Exception ex)
    {
        throw new Exception("Error al obtener estaciones para ReporteProduccion.", ex);
    }
}




    /// <summary>
    /// Devuelve moldes (distintos) para una línea (machineName) con lecturas en la ventana de turno,
    /// aplicando horasDeAjuste y filtrando moldes NULL/''.
    /// </summary>
    public DataTable ObtenerListaDeMolde(DateTime fechaInicio, string machineName)
    {
        try
        {
            var dt = new DataTable();
            using (var cn = new SqlConnection(cadenaDeConexion))
            {
                cn.Open();

                DateTime ini, fin;
                ObtenerVentanaTurno(fechaInicio, out ini, out fin);
                int horas = obtenerAjusteDeHoras();

                string sql = @"
SELECT DISTINCT LTRIM(RTRIM(P.molde)) AS molde
FROM WorkListDet AS WLD
INNER JOIN WorkList  AS WL ON WL.id = WLD.idWl
INNER JOIN Linea     AS L  ON L.id = WL.estacion
INNER JOIN Producto  AS P  ON P.Clave = WLD.nParte
WHERE L.machineName = @MachineName
  AND WLD.tipo IN ('IMPRESION', 'INVALIDA')
  AND P.molde IS NOT NULL
  AND LTRIM(RTRIM(P.molde)) <> ''
  AND DATEADD(HOUR, @HorasAjuste, WLD.fechaAlta) >= @FechaInicio
  AND DATEADD(HOUR, @HorasAjuste, WLD.fechaAlta) <  @FechaFin
ORDER BY LTRIM(RTRIM(P.molde));";

                using (var cmd = new SqlCommand(sql, cn))
                {
                    cmd.Parameters.AddWithValue("@MachineName", machineName);
                    cmd.Parameters.AddWithValue("@HorasAjuste", horas);
                    cmd.Parameters.AddWithValue("@FechaInicio", ini);
                    cmd.Parameters.AddWithValue("@FechaFin", fin);

                    using (var da = new SqlDataAdapter(cmd))
                        da.Fill(dt);
                }
            }
            return dt;
        }
        catch (Exception ex)
        {
            throw new Exception("Error al obtener la lista de moldes.", ex);
        }
    }

    /// <summary>
    /// Versión por Id de línea: devuelve moldes con lecturas en la ventana de turno ajustada.
    /// Útil en modo automático (cuando llega 'ln' por QueryString).
    /// </summary>
    public DataTable ObtenerMoldesPorIdLineaTurnoAjustado(DateTime inicioTurno, int idLinea)
    {
        try
        {
            var dt = new DataTable();
            using (var cn = new SqlConnection(cadenaDeConexion))
            {
                cn.Open();

                DateTime ini, fin;
                ObtenerVentanaTurno(inicioTurno, out ini, out fin);
                int horas = obtenerAjusteDeHoras();

                string sql = @"
                    SELECT 
                        LTRIM(RTRIM(P.molde)) AS molde,
                        MAX(DATEADD(HOUR, @HorasAjuste, WLD.fechaAlta)) as UltimaActividad
                    FROM WorkListDet  AS WLD
                    JOIN WorkList     AS WL ON WL.id = WLD.idWl
                    JOIN Linea        AS L  ON L.id = WL.estacion
                    JOIN Producto     AS P  ON P.Clave = WLD.nParte
                    WHERE L.id = @IdLinea
                    AND WLD.tipo IN ('IMPRESION','INVALIDA')
                    AND P.molde IS NOT NULL
                    AND LTRIM(RTRIM(P.molde)) <> ''
                    AND DATEADD(HOUR, @HorasAjuste, WLD.fechaAlta) >= @Inicio
                    AND DATEADD(HOUR, @HorasAjuste, WLD.fechaAlta) <  @Fin
                    GROUP BY LTRIM(RTRIM(P.molde))
                    ORDER BY UltimaActividad DESC;"; // Ordenamos por el más reciente

                using (var cmd = new SqlCommand(sql, cn))
                {
                    cmd.Parameters.AddWithValue("@IdLinea", idLinea);
                    cmd.Parameters.AddWithValue("@HorasAjuste", horas);
                    cmd.Parameters.AddWithValue("@Inicio", ini);
                    cmd.Parameters.AddWithValue("@Fin", fin);

                    using (var da = new SqlDataAdapter(cmd))
                        da.Fill(dt);
                }
            }
            return dt;
        }
        catch (Exception ex)
        {
            throw new Exception("Error al obtener moldes por idLinea en ventana ajustada.", ex);
        }
    }

    // Sirve para encontrar el molde cuando viene el parámetro ?id=4956
    public string ObtenerMoldePorIdWorkList(int idWorkList)
    {
        string molde = "";
        try
        {
            using (var cn = new SqlConnection(cadenaDeConexion))
            {
                cn.Open();
                // Buscamos el molde asociado a ese ID de Worklist (o Orden si fuera el caso)
                string sql = @"
                    SELECT TOP 1 P.molde 
                    FROM WorkList WL 
                    JOIN Producto P ON WL.WorkList = P.Clave -- Ajustar join según tu esquema real
                    WHERE WL.id = @Id"; 
                
                // NOTA: Si 'id' en la URL refiere a 'Ordenes', cambia la query a la tabla Ordenes.
                // Asumo WorkList por ser común en monitores de línea.

                using (var cmd = new SqlCommand(sql, cn))
                {
                    cmd.Parameters.AddWithValue("@Id", idWorkList);
                    object res = cmd.ExecuteScalar();
                    if (res != null) molde = res.ToString();
                }
            }
        }
        catch { /* Ignorar errores de búsqueda puntual */ }
        return molde;
    }

    // ===== Disponibilidad (Paros) =====

    /// <summary>
    /// Calcula el tiempo total de paro de una LÍNEA (por machineName) dentro del turno.
    /// OPCIÓN A: Ignora el molde, cuenta todo el paro de la máquina.
    /// </summary>
    public DataTable totalSegundosEnParoPorLinea(DateTime fechaInicio, string machineName)
    {
        try
        {
            var dataTable = new DataTable();
            using (var sqlConnection = new SqlConnection(cadenaDeConexion))
            {
                sqlConnection.Open();
                DateTime fechaFin = fechaInicio.AddHours(12);
                int horas = obtenerAjusteDeHoras();

                // Usamos ;WITH para prevenir errores de sintaxis si hay instrucciones previas
                string query = @"
                ;WITH ParosAjustados AS (
                    SELECT
                        DATEADD(HOUR, @HorasAjuste, TML.fechaInicial) AS InicioReal,
                        DATEADD(HOUR, @HorasAjuste, ISNULL(TML.fechaFinal, GETDATE())) AS FinReal,
                        TML.fechaFinal
                    FROM dbo.TiemposMuertosLog TML
                    INNER JOIN dbo.Linea L ON TML.idLinea = L.id
                    WHERE L.machineName = @MachineName
                )
                SELECT 
                    ISNULL(COUNT(*), 0) AS cantidadRegistros,
                    ISNULL(SUM(
                        CASE 
                            WHEN FinReal <= @FechaInicio OR InicioReal >= @FechaFin THEN 0
                            ELSE 
                                DATEDIFF(SECOND, 
                                    CASE WHEN InicioReal < @FechaInicio THEN @FechaInicio ELSE InicioReal END,
                                    CASE WHEN FinReal > @FechaFin THEN @FechaFin ELSE FinReal END
                                )
                        END
                    ), 0) AS totalSegundosParo,
                    ISNULL(SUM(CASE WHEN fechaFinal IS NULL THEN 1 ELSE 0 END), 0) AS registrosIncompletos
                FROM ParosAjustados
                WHERE FinReal > @FechaInicio AND InicioReal < @FechaFin;";

                using (var sqlCommand = new SqlCommand(query, sqlConnection))
                {
                    sqlCommand.Parameters.AddWithValue("@MachineName", machineName);
                    sqlCommand.Parameters.AddWithValue("@HorasAjuste", horas);
                    sqlCommand.Parameters.AddWithValue("@FechaInicio", fechaInicio);
                    sqlCommand.Parameters.AddWithValue("@FechaFin", fechaFin);

                    using (var da = new SqlDataAdapter(sqlCommand))
                        da.Fill(dataTable);
                }
            }
            return dataTable;
        }
        catch (Exception ex)
        {
            // Puedes cambiar esto por un log silencioso si prefieres
            throw new Exception("Error al obtener tiempos de paro por línea.", ex);
        }
    }

    /// <summary>
    /// Obtiene el detalle de los paros (Inicio, Fin, Color, Motivo) para graficar.
    /// </summary>
    public DataTable ObtenerDetalleParosParaGrafica(DateTime fechaInicio, string machineName)
    {
        try
        {
            var dt = new DataTable();
            using (var cn = new SqlConnection(cadenaDeConexion))
            {
                cn.Open();
                DateTime fechaFin = fechaInicio.AddHours(12);
                int horas = obtenerAjusteDeHoras();

                string sql = @"
                ;WITH ParosBrutos AS (
                    SELECT 
                        DATEADD(HOUR, @HorasAjuste, TML.fechaInicial) AS InicioReal,
                        DATEADD(HOUR, @HorasAjuste, ISNULL(TML.fechaFinal, GETDATE())) AS FinReal,
                        ISNULL(TM.colorHexadecimal, '#808080') AS Color, -- Gris si no tiene color
                        CASE 
                            WHEN TML.idTiempoMuerto IS NULL THEN ISNULL(C.codigo, 'Paro Controlado')
                            ELSE ISNULL(DP.Departamento, 'Paro General')
                        END AS Motivo
                    FROM dbo.TiemposMuertosLog TML
                    INNER JOIN dbo.Linea L ON TML.idLinea = L.id
                    LEFT JOIN dbo.TiemposMuertos TM ON TML.idTiempoMuerto = TM.id
                    LEFT JOIN dbo.Departamento DP ON TM.idDepartamento = DP.ID
                    LEFT JOIN dbo.TiemposMuertosCodigos C ON TML.idTiempoMuertoCodigo = C.id
                    WHERE L.machineName = @MachineName
                )
                SELECT 
                    CASE WHEN InicioReal < @FechaInicio THEN @FechaInicio ELSE InicioReal END AS InicioGrafica,
                    CASE WHEN FinReal > @FechaFin THEN @FechaFin ELSE FinReal END AS FinGrafica,
                    Color,
                    Motivo
                FROM ParosBrutos
                WHERE FinReal > @FechaInicio AND InicioReal < @FechaFin";

                using (var cmd = new SqlCommand(sql, cn))
                {
                    cmd.Parameters.AddWithValue("@MachineName", machineName);
                    cmd.Parameters.AddWithValue("@HorasAjuste", horas);
                    cmd.Parameters.AddWithValue("@FechaInicio", fechaInicio);
                    cmd.Parameters.AddWithValue("@FechaFin", fechaFin);

                    using (var da = new SqlDataAdapter(cmd))
                        da.Fill(dt);
                }
            }
            return dt;
        }
        catch (Exception ex)
        {
            throw new Exception("Error al obtener detalle de paros para gráfica.", ex);
        }
    }

    /// <summary>
    /// Obtiene el resumen agrupado de paros (Pareto) para el turno.
    /// Retorna: Motivo, Cantidad, Minutos, Color.
    /// </summary>
    public DataTable ObtenerParetoTiemposMuertos(DateTime fechaInicio, string machineName)
    {
        try
        {
            var dt = new DataTable();
            using (var cn = new SqlConnection(cadenaDeConexion))
            {
                cn.Open();
                DateTime fechaFin = fechaInicio.AddHours(12);
                int horas = obtenerAjusteDeHoras();

                string sql = @"
                ;WITH ParosBrutos AS (
                    SELECT 
                        CASE WHEN DATEADD(HOUR, @HorasAjuste, TML.fechaInicial) < @FechaInicio THEN @FechaInicio ELSE DATEADD(HOUR, @HorasAjuste, TML.fechaInicial) END AS InicioReal,
                        CASE WHEN DATEADD(HOUR, @HorasAjuste, ISNULL(TML.fechaFinal, GETDATE())) > @FechaFin THEN @FechaFin ELSE DATEADD(HOUR, @HorasAjuste, ISNULL(TML.fechaFinal, GETDATE())) END AS FinReal,
                        
                        CASE 
                            WHEN TML.idTiempoMuerto IS NULL THEN ISNULL(C.codigo + ' - ' + C.descripcion, 'Paro Controlado')
                            ELSE ISNULL(DP.Departamento, 'Paro General')
                        END AS Motivo,

                        CASE 
                            WHEN TML.idTiempoMuerto IS NULL THEN '#0d6efd' 
                            ELSE ISNULL(TM.colorHexadecimal, '#dc3545') 
                        END AS ColorHex

                    FROM dbo.TiemposMuertosLog TML
                    INNER JOIN dbo.Linea L ON TML.idLinea = L.id
                    LEFT JOIN dbo.TiemposMuertos TM ON TML.idTiempoMuerto = TM.id
                    LEFT JOIN dbo.Departamento DP ON TM.idDepartamento = DP.ID
                    LEFT JOIN dbo.TiemposMuertosCodigos C ON TML.idTiempoMuertoCodigo = C.id
                    WHERE L.machineName = @MachineName
                      AND DATEADD(HOUR, @HorasAjuste, ISNULL(TML.fechaFinal, GETDATE())) > @FechaInicio 
                      AND DATEADD(HOUR, @HorasAjuste, TML.fechaInicial) < @FechaFin
                )
                SELECT 
                    Motivo,
                    MAX(ColorHex) as Color, -- Agrupamos el color
                    COUNT(*) as Cantidad,
                    CAST(SUM(DATEDIFF(SECOND, InicioReal, FinReal)) / 60.0 as DECIMAL(10,1)) as Minutos
                FROM ParosBrutos
                GROUP BY Motivo
                ORDER BY Minutos DESC";

                using (var cmd = new SqlCommand(sql, cn))
                {
                    cmd.Parameters.AddWithValue("@MachineName", machineName);
                    cmd.Parameters.AddWithValue("@HorasAjuste", horas);
                    cmd.Parameters.AddWithValue("@FechaInicio", fechaInicio);
                    cmd.Parameters.AddWithValue("@FechaFin", fechaFin);

                    using (var da = new SqlDataAdapter(cmd))
                        da.Fill(dt);
                }
            }
            return dt;
        }
        catch (Exception ex)
        {
            throw new Exception("Error al obtener Pareto de paros.", ex);
        }
    }


    // ===== Configuración y utilitarios =====

    /// <summary>
    /// Obtiene (en ms) el intervalo de auto-refresco de reportes desde Configuracion.intervaloReportesSegundos.
    /// </summary>
    public int ObtenerIntervaloConfiguracion()
    {
        int intervalo = 30000; // predeterminado
        const string query = "SELECT intervaloReportesSegundos FROM Configuracion";
        try
        {
            using (var sqlConnection = new SqlConnection(cadenaDeConexion))
            {
                sqlConnection.Open();
                using (var sqlCommand = new SqlCommand(query, sqlConnection))
                {
                    var result = sqlCommand.ExecuteScalar();
                    if (result != DBNull.Value)
                    {
                        int intervaloSegundos = Convert.ToInt32(result);
                        intervalo = intervaloSegundos * 1000;
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error al obtener el intervalo: " + ex.Message);
        }
        return intervalo;
    }

    /// <summary>
    /// Fuente de datos base del reporte (detalle):
    /// registros del molde en la ventana del turno ajustada, con lado/tipo/codscrap.
    /// </summary>
    public DataTable reporteHoraPorHora(DateTime fechaInicio, string molde)
    {
        try
        {
            int ajusteDeHoras = obtenerAjusteDeHoras();
            var dataTable = new DataTable();

            using (var sqlConnection = new SqlConnection(cadenaDeConexion))
            {
                sqlConnection.Open();
                DateTime fechaFin = fechaInicio.AddHours(12);

                string query = @"
SELECT 
    WorkListDet.nParte, 
    DATEADD(HOUR, @HorasAjuste, WorkListDet.fechaAlta) AS fechaAltaAjustada,
    WorkListDet.tipo, 
    WorkListDet.codscrap,
    Linea.lado
FROM WorkListDet
LEFT JOIN WorkList ON WorkListDet.idWl = WorkList.id
LEFT JOIN Linea    ON WorkList.estacion = Linea.id
LEFT JOIN Producto ON WorkListDet.nParte = Producto.Clave
WHERE Producto.molde = @Molde
  AND WorkListDet.tipo IN ('IMPRESION', 'INVALIDA')
  AND DATEADD(HOUR, @HorasAjuste, WorkListDet.fechaAlta) >= @FechaInicio
  AND DATEADD(HOUR, @HorasAjuste, WorkListDet.fechaAlta) <  @FechaFin;";

                using (var sqlCommand = new SqlCommand(query, sqlConnection))
                {
                    sqlCommand.Parameters.AddWithValue("@Molde", molde);
                    sqlCommand.Parameters.AddWithValue("@HorasAjuste", ajusteDeHoras);
                    sqlCommand.Parameters.AddWithValue("@FechaInicio", fechaInicio);
                    sqlCommand.Parameters.AddWithValue("@FechaFin", fechaFin);

                    using (var da = new SqlDataAdapter(sqlCommand))
                        da.Fill(dataTable);
                }
            }
            return dataTable;
        }
        catch (Exception ex)
        {
            throw new Exception("Error al obtener el detalle hora x hora.", ex);
        }
    }

    /// <summary>
    /// Obtiene datos del molde (tabla Moldes) por clave 'tool'.
    /// </summary>
    public DataTable getMolde(string molde)
    {
        try
        {
            var dataTable = new DataTable();
            using (var sqlConnection = new SqlConnection(cadenaDeConexion))
            {
                sqlConnection.Open();
                const string query = @"
SELECT TOP 1 *
FROM Moldes
WHERE tool = @tool;";

                using (var sqlCommand = new SqlCommand(query, sqlConnection))
                {
                    sqlCommand.Parameters.AddWithValue("@tool", molde);
                    using (var da = new SqlDataAdapter(sqlCommand))
                        da.Fill(dataTable);
                }
            }
            return dataTable;
        }
        catch (Exception ex)
        {
            throw new Exception("Error al obtener el molde.", ex);
        }
    }

    /// <summary>
    /// Lista de piezas con información faltante (molde, metaPieza o machineName)
    /// que SÍ tuvieron actividad en la ventana de turno (ajustada).
    /// </summary>
    public DataTable getNPartesInformacionFaltante(DateTime fechaInicio)
    {
        try
        {
            int ajusteDeHoras = obtenerAjusteDeHoras();
            var dataTable = new DataTable();

            using (var sqlConnection = new SqlConnection(cadenaDeConexion))
            {
                sqlConnection.Open();
                DateTime fechaFin = fechaInicio.AddHours(12);

                string query = @"
SELECT Clave,
       MIN(ID)         AS ID,
       MIN(molde)      AS molde,
       MIN(metaPieza)   AS metaPieza,
       MIN(machineName) AS machineName
FROM Producto
WHERE (
        (molde       IS NULL OR LEN(molde) = 0)
     OR (metaPieza    IS NULL OR LEN(metaPieza) = 0)
     OR (machineName IS NULL OR LEN(machineName) = 0)
      )
  AND Clave IN (
        SELECT DISTINCT WLD.nParte
        FROM WorkListDet WLD
        LEFT JOIN WorkList WL ON WLD.idWl = WL.id
        LEFT JOIN Linea   L  ON WL.estacion = L.id
        LEFT JOIN Producto P ON WLD.nParte = P.Clave
        WHERE WLD.tipo IN ('IMPRESION', 'INVALIDA')
          AND DATEADD(HOUR, @HorasAjuste, WLD.fechaAlta) >= @FechaInicio
          AND DATEADD(HOUR, @HorasAjuste, WLD.fechaAlta) <  @FechaFin
  )
GROUP BY Clave;";

                using (var sqlCommand = new SqlCommand(query, sqlConnection))
                {
                    sqlCommand.Parameters.AddWithValue("@HorasAjuste", ajusteDeHoras);
                    sqlCommand.Parameters.AddWithValue("@FechaInicio", fechaInicio);
                    sqlCommand.Parameters.AddWithValue("@FechaFin", fechaFin);

                    using (var da = new SqlDataAdapter(sqlCommand))
                        da.Fill(dataTable);
                }
            }
            return dataTable;
        }
        catch (Exception ex)
        {
            throw new Exception("Error al obtener piezas con información faltante.", ex);
        }
    }

    /// <summary>
    /// Obtiene el nombre formateado de una línea por IdLinea cuando existe un WorkList activo.
    /// </summary>

    public DataTable getNombreMaquinaByIdLinea(int IdLinea)
    {
        try
        {
            var dataTable = new DataTable();
            using (var sqlConnection = new SqlConnection(cadenaDeConexion))
            {
                sqlConnection.Open();
                // CAMBIO: Agregamos ', machineName' al SELECT
                const string query = @"
                SELECT DISTINCT
                    linea + ' - ' + machineName AS LineaMachine,
                    machineName
                FROM Linea 
                WHERE linea = (
                    SELECT linea 
                    FROM Linea 
                    WHERE id = @IdLinea
                ) 
                AND idWLWorking IS NOT NULL 
                AND idWLWorking <> 0;";

                using (var sqlCommand = new SqlCommand(query, sqlConnection))
                {
                    sqlCommand.Parameters.AddWithValue("@IdLinea", IdLinea);
                    using (var da = new SqlDataAdapter(sqlCommand))
                        da.Fill(dataTable);
                }
            }
            return dataTable;
        }
        catch (Exception ex)
        {
            throw new Exception("Error al obtener la información de la línea.", ex);
        }
    }

    /// <summary>
    /// Moldes del WorkList activo por IdLinea (sin ventana de tiempo).
    /// Se mantiene por compatibilidad; ya filtra NULL/''.
    /// Para alinear a turno, usar 'ObtenerMoldesPorIdLineaTurnoAjustado'.
    /// </summary>
    public DataTable getMoldeCorriendoByIdLinea(int idLinea)
    {
        try
        {
            var dt = new DataTable();
            using (var cn = new SqlConnection(cadenaDeConexion))
            {
                cn.Open();

                const string sql = @"
SELECT DISTINCT LTRIM(RTRIM(P.molde)) AS molde
FROM Linea      AS L
JOIN WorkList   AS WL ON WL.id = L.idWLWorking
JOIN Producto   AS P  ON P.Clave = WL.WorkList
WHERE L.id = @IdLinea
  AND P.molde IS NOT NULL
  AND LTRIM(RTRIM(P.molde)) <> ''
ORDER BY LTRIM(RTRIM(P.molde));";

                using (var cmd = new SqlCommand(sql, cn))
                {
                    cmd.Parameters.AddWithValue("@IdLinea", idLinea);

                    using (var da = new SqlDataAdapter(cmd))
                        da.Fill(dt);
                }
            }
            return dt;
        }
        catch (Exception ex)
        {
            throw new Exception("Error al obtener molde(s) corriendo por línea.", ex);
        }
    }

    // ===== Reporte general =====

    /// <summary>
    /// Reporte general de producción por rango de fechas y filtro opcional de id de línea (IN).
    /// No aplica horasDeAjuste (se asume que el rango ya considera eso si hace falta).
    /// </summary>
public DataTable ObtenerReporteDeProduccion(
    DateTime fechaInicio,
    DateTime fechaFin,
    List<int> lineaIDs)
{
    var dt = new DataTable();

    using (var conn = new SqlConnection(cadenaDeConexion))
    {
        conn.Open();

        int horasAjuste = obtenerAjusteDeHoras();
        var sb = new StringBuilder();

        sb.AppendLine(@"
WITH Base AS (
    SELECT
        WD.nParte,
        WL.orden,
        CAST(DATEADD(HOUR, @HorasAjuste, WD.fechaAlta) AS DATE)  AS FechaDia,
        L.id                                                    AS LineaID,
        L.linea,
        L.lado,
        DATEPART(HOUR, DATEADD(HOUR, @HorasAjuste, WD.fechaAlta)) AS Hora,
        WD.tipo,
        DATEADD(HOUR, @HorasAjuste, WD.fechaAlta)               AS fechaAlta,
        P.Clave                                                 AS ProductoClave,
        P.Descripcion                                           AS ProductoDescripcion,
        P.metaPieza                                              AS ProductoPiezasXHora,
        C.Clave                                                 AS ClienteClave,
        C.Descripcion                                           AS ClienteDescripcion
    FROM WorkListDet WD
    JOIN WorkList     WL ON WD.idWl     = WL.id
    JOIN Linea        L  ON WL.estacion = L.id
    LEFT JOIN Producto P  ON WD.nParte  = P.Clave
    LEFT JOIN Cliente  C  ON P.IDCliente = C.ID
    WHERE DATEADD(HOUR, @HorasAjuste, WD.fechaAlta) >= @fechaInicio
      AND DATEADD(HOUR, @HorasAjuste, WD.fechaAlta) <  @fechaFin");

        if (lineaIDs != null 
            && lineaIDs.Count > 0 
            && !(lineaIDs.Count == 1 && lineaIDs[0] == 0))
        {
            var nombres = lineaIDs.Select((id, i) => "@id" + i).ToArray();
            sb.Append("  AND L.id IN (");
            sb.Append(string.Join(",", nombres));
            sb.AppendLine(")");
        }

        sb.AppendLine(@")
SELECT
    nParte,
    orden,
    FechaDia,
    LineaID,
    linea,
    lado,
    Hora,
    tipo,
    fechaAlta,
    ProductoClave,
    ProductoDescripcion,
    ProductoPiezasXHora,
    ClienteClave,
    ClienteDescripcion
FROM Base
ORDER BY
    FechaDia,
    LineaID,
    nParte;");

        using (var cmd = new SqlCommand(sb.ToString(), conn))
        {
            cmd.Parameters.AddWithValue("@HorasAjuste", horasAjuste);
            cmd.Parameters.AddWithValue("@fechaInicio", fechaInicio);
            cmd.Parameters.AddWithValue("@fechaFin",    fechaFin);

            if (lineaIDs != null 
                && lineaIDs.Count > 0 
                && !(lineaIDs.Count == 1 && lineaIDs[0] == 0))
            {
                for (int i = 0; i < lineaIDs.Count; i++)
                    cmd.Parameters.AddWithValue("@id" + i, lineaIDs[i]);
            }

            using (var da = new SqlDataAdapter(cmd))
                da.Fill(dt);
        }
    }

    return dt;
}

}
