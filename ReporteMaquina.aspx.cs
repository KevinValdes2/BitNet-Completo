using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Data;
using System.Globalization;
using System.Text;
using System.Web.Security;

public partial class ReporteMaquina : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            //Establecer el tiempo de actualizacion de la pagina
            ConfigurarIntervaloRecarga();
            cargarDropDownListDeTurnos();
            // Cargar datos al cargar la página
            CargarDatos();
        }
    }


    private void ConfigurarIntervaloRecarga()
    {
        int intervalo = new Reportes().ObtenerIntervaloConfiguracion();
        string script = "var intervalo = " + intervalo.ToString() + ";";
        ClientScript.RegisterStartupScript(GetType(), "SetInterval", script, true);
    }

    // Clase auxiliar para encapsular los datos
    public class FechasYHoras
    {
        public DateTime FechaInicio { get; set; }
        public TimeSpan HoraInicio { get; set; }
        public DateTime FechaFin { get; set; }
        public TimeSpan HoraFin { get; set; }
    }

    // Método que devuelve un objeto con los datos
    private FechasYHoras establecerFechayHoraPorTurno(DateTime fechaBase)
    {
        DateTime fechaInicio, fechaFin;
        TimeSpan horaInicio, horaFin;

        switch (dropDownListTurno.SelectedValue)
        {
            case "1":
                fechaInicio = new DateTime(fechaBase.Year, fechaBase.Month, fechaBase.Day, 7, 0, 0);
                horaInicio = fechaInicio.TimeOfDay;
                fechaFin = fechaInicio.AddHours(12);
                horaFin = fechaFin.TimeOfDay;
                break;

            case "2":
                fechaInicio = new DateTime(fechaBase.Year, fechaBase.Month, fechaBase.Day, 19, 0, 0);
                horaInicio = fechaInicio.TimeOfDay;
                fechaFin = fechaInicio.AddHours(12);
                horaFin = fechaFin.TimeOfDay;
                break;

            default:
                fechaInicio = fechaBase;
                horaInicio = fechaInicio.TimeOfDay;
                fechaFin = fechaInicio;
                horaFin = fechaFin.TimeOfDay;
                break;
        }

        return new FechasYHoras
        {
            FechaInicio = fechaInicio,
            HoraInicio = horaInicio,
            FechaFin = fechaFin,
            HoraFin = horaFin
        };
    }




    private void CargarDatos()
    {
        try
        {
            // Asignar fecha por defecto si el campo está vacío.
            if (string.IsNullOrEmpty(fechaITxt.Text))
            {
                // Si la fecha no está ingresada, asignar la fecha actual.
                fechaITxt.Text = DateTime.Now.ToString("dd/MM/yyyy");
            }

            // Parsear la fecha ingresada en el formato "dd/MM/yyyy".
            DateTime fechaBase = DateTime.ParseExact(fechaITxt.Text, "dd/MM/yyyy", CultureInfo.InvariantCulture);

            FechasYHoras fechasYHoras = establecerFechayHoraPorTurno(fechaBase);

            // Cargar el DropDownList con las lineas que cuentan con registros en el rango de fecha
            cargarDropDownListDeLineas(fechasYHoras.FechaInicio);

            //Obtener la linea seleccionada en el DropDwonList
            string lineaDDSelectedValue = dropDownListLineas.SelectedValue;

            // Cargar el DropDownList con los moldes disponibles para la fecha seleccionada.
            cargarDropDownListMolde(fechasYHoras.FechaInicio, lineaDDSelectedValue);

            // Obtener el molde seleccionado en el DropDownList.
            string molde = dropDownListMolde.SelectedValue;

            //Asignar la imagen del molde a la vista
            mostrarImagenDeMolde(molde);

            // Crear una instancia del servicio para obtener los datos del reporte.
            Reportes reportes = new Reportes();

            // Llamar al método que retorna un DataTable con los datos del reporte para el molde y la fecha seleccionados.
            var datos = reportes.reporteMaquina(fechasYHoras.FechaInicio, molde) as System.Data.DataTable;

            // Crear una cookie y asignar el valor del molde.
            HttpCookie reporteMaquina = new HttpCookie("reporteMaquina");
            reporteMaquina.Value = datos.ToString();

            // Agregar la cookie a la respuesta.
            Response.Cookies.Add(reporteMaquina);

            // Validar si el DataTable tiene datos.
            if (datos == null || datos.Rows.Count == 0)
            {
                // Salir del método si no hay datos para mostrar.
                return;
            }

            // Inicializar variables para calcular el rango de horas.
            int horaMin = int.MaxValue; // Mínima hora encontrada en los datos.
            int horaMax = int.MinValue; // Máxima hora encontrada en los datos.

            // Inicializar variables para los totales.
            decimal totalRegistrosImpresosLH = 0, totalRegistrosInvalidosLH = 0;
            decimal totalRegistrosImpresosRH = 0, totalRegistrosInvalidosRH = 0;

            // Utilizar StringBuilder para construir cadenas de datos de manera eficiente.
            var metas = new StringBuilder();
            var registrosLH = new StringBuilder();
            var registrosRH = new StringBuilder();
            // Crear un StringBuilder para la nueva variable de concatenación.
            StringBuilder horasConcatenadas = new StringBuilder();

            HashSet<string> partesConcatenadasLH = new HashSet<string>();
            HashSet<string> partesConcatenadasRH = new HashSet<string>();

            // Procesar cada fila del DataTable.
            foreach (System.Data.DataRow row in datos.Rows)
            {
                // Obtener la hora del día y actualizar los límites de hora mínima y máxima.
                int hora = Convert.ToInt32(row["HoraDelDia"]);
                horaMin = Math.Min(horaMin, hora);
                horaMax = Math.Max(horaMax, hora);

                // Concatenar la hora del día a la nueva variable.
                horasConcatenadas.Append(hora + ",");




                // Verificar si la fecha de inicio es hoy y ajustar la hora máxima si es necesario.
                if (fechasYHoras.FechaInicio.Date == DateTime.Today)
                {
                    int horaActual = DateTime.Now.Hour;
                    horaMax = Math.Min(horaMax, horaActual);
                }

                // Concatenar los valores de las columnas "nParte_LH" y "nParte_RH".
                string nParteLH = row["nParte_LH"] as string;
                string nParteRH = row["nParte_RH"] as string;

                if (!string.IsNullOrEmpty(nParteLH) && !partesConcatenadasLH.Contains(nParteLH))
                {
                    partesConcatenadasLH.Add(nParteLH);
                }

                if (!string.IsNullOrEmpty(nParteRH) && !partesConcatenadasRH.Contains(nParteRH))
                {
                    partesConcatenadasRH.Add(nParteRH);
                }

                // Agregar los valores de las columnas "Meta", "Registros_impresos_LH" y "Registros_impresos_RH" a las cadenas respectivas.
                metas.Append(row["Meta"] + ",");
                registrosLH.Append(row["Registros_impresos_LH"] + ",");
                registrosRH.Append(row["Registros_impresos_RH"] + ",");

                // Sumar los valores para calcular los totales.
                totalRegistrosImpresosLH += Convert.ToDecimal(row["Registros_impresos_LH"]);
                totalRegistrosInvalidosLH += Convert.ToDecimal(row["Registros_invalidos_LH"]);
                totalRegistrosImpresosRH += Convert.ToDecimal(row["Registros_impresos_RH"]);
                totalRegistrosInvalidosRH += Convert.ToDecimal(row["Registros_invalidos_RH"]);
            }

            // Crear las cadenas finales de las partes concatenadas.
            StringBuilder partesFinalesLH = new StringBuilder();
            StringBuilder partesFinalesRH = new StringBuilder();

            foreach (var parte in partesConcatenadasLH)
            {
                partesFinalesLH.Append(parte + ",");
            }

            foreach (var parte in partesConcatenadasRH)
            {
                partesFinalesRH.Append(parte + ",");
            }

            // Eliminar la última coma sobrante en cada caso si es necesario.
            if (partesFinalesLH.Length > 0)
            {
                partesFinalesLH.Length--; // Elimina la última coma.
            }

            if (partesFinalesRH.Length > 0)
            {
                partesFinalesRH.Length--; // Elimina la última coma.
            }

            // Asignar los valores concatenados a los labels.
            lblNParteLH.Text = partesFinalesLH.ToString();
            lblNParteRH.Text = partesFinalesRH.ToString();

            // Generar una cadena con todas las horas dentro del rango (horaMin a horaMax).
            var horasDelDia = string.Join(",", Enumerable.Range(horaMin, horaMax - horaMin + 1));

            // Convertir la nueva variable concatenada en un string, eliminando la coma final si existe.
            string horasConcatenadasFinal = horasConcatenadas.ToString().TrimEnd(',');

            // Asignar los valores generados a los campos ocultos (hidden fields).
            hdnLabels.Value = horasConcatenadasFinal; // Lista de horas.
            hdnMeta.Value = metas.ToString().TrimEnd(','); // Lista de metas.
            hdnLH.Value = registrosLH.ToString().TrimEnd(','); // Registros impresos lado izquierdo (LH).
            hdnRH.Value = registrosRH.ToString().TrimEnd(','); // Registros impresos lado derecho (RH).

            // Crear una nueva fila para los totales.
            System.Data.DataRow totalRow = datos.NewRow();
            totalRow["HoraDelDia"] = "Total"; // Etiqueta para indicar que esta fila representa los totales.
            totalRow["Registros_impresos_LH"] = totalRegistrosImpresosLH; // Total de registros impresos lado izquierdo.
            totalRow["Registros_invalidos_LH"] = totalRegistrosInvalidosLH; // Total de registros inválidos lado izquierdo.
            totalRow["Registros_impresos_RH"] = totalRegistrosImpresosRH; // Total de registros impresos lado derecho.
            totalRow["Registros_invalidos_RH"] = totalRegistrosInvalidosRH; // Total de registros inválidos lado derecho.



            // Agregar la fila de totales en base a los datos procesados al final del DataTable.
            datos.Rows.Add(totalRow);

            // Agregar la fila de los totales en base a un query
            var datosTotalesReporte = reportes.reporteMaquinaTotales(fechasYHoras.FechaInicio, molde);
            if (datosTotalesReporte.Rows.Count > 0)
            {
                // Crear una nueva fila para los totales.
                System.Data.DataRow totalRowQuery = datos.NewRow();
                totalRowQuery["HoraDelDia"] = "TotalQuery";
                totalRowQuery["Registros_impresos_LH"] = datosTotalesReporte.Rows[0]["Total_Registros_impresos_LH"];
                totalRowQuery["Registros_invalidos_LH"] = datosTotalesReporte.Rows[0]["Total_Registros_invalidos_LH"];
                totalRowQuery["Registros_impresos_RH"] = datosTotalesReporte.Rows[0]["Total_Registros_impresos_RH"];
                totalRowQuery["Registros_invalidos_RH"] = datosTotalesReporte.Rows[0]["Total_Registros_invalidos_RH"];

                // Agregar la fila de totales al DataTable original
                datos.Rows.Add(totalRowQuery);
            }



            // Asignar el DataTable al ListView para mostrar los datos, incluyendo la fila de totales.
            reporteLv.DataSource = datos;
            reporteLv.DataBind();

            //Asignar valores a los labels de RESUMEN
            lblTotalPartesLH.Text = totalRegistrosImpresosLH.ToString();
            lblTotalPartesRH.Text = totalRegistrosImpresosRH.ToString();

// Crear el array 'metasArray' basado en la condición.
decimal[] metasArray = metas.ToString().TrimEnd(',')
                           .Split(',')
                           .Select(decimal.Parse)
                           .ToArray();

// Sumar las metas para obtener 'sumaDeMetas'.
decimal sumaDeMetas = metasArray.Sum();

// Calcular el promedio de las metas.
decimal promedioDeMetas = metasArray.Average();

// Convertir horasConcatenadas a un array y obtener la longitud.
string[] horasArray = horasDelDia.ToString().TrimEnd(',').Split(',');
int lengthDeHoras = horasArray.Length;

// Multiplicar el promedio por la longitud de horas y asignarlo a 'sumaDeMetasMultiplicada'.
decimal sumaDeMetasMultiplicada = promedioDeMetas * lengthDeHoras;

// Asignar los valores a cookies.
HttpContext.Current.Response.Cookies["metasArray"].Value = string.Join(",", metasArray);
HttpContext.Current.Response.Cookies["sumaDeMetas"].Value = sumaDeMetas.ToString();
HttpContext.Current.Response.Cookies["promedioDeMetas"].Value = promedioDeMetas.ToString();
HttpContext.Current.Response.Cookies["lengthDeHoras"].Value = lengthDeHoras.ToString();
HttpContext.Current.Response.Cookies["sumaDeMetasMultiplicada"].Value = sumaDeMetasMultiplicada.ToString();

// Opcional: establecer una fecha de expiración para las cookies.
HttpContext.Current.Response.Cookies["metasArray"].Expires = DateTime.Now.AddDays(1);
HttpContext.Current.Response.Cookies["sumaDeMetas"].Expires = DateTime.Now.AddDays(1);
HttpContext.Current.Response.Cookies["promedioDeMetas"].Expires = DateTime.Now.AddDays(1);
HttpContext.Current.Response.Cookies["lengthDeHoras"].Expires = DateTime.Now.AddDays(1);
HttpContext.Current.Response.Cookies["sumaDeMetasMultiplicada"].Expires = DateTime.Now.AddDays(1);





            // Calcular el rendimiento (performance) para LH y RH.
            decimal performanceLH = totalRegistrosImpresosLH / sumaDeMetasMultiplicada * 100;
            decimal performanceRH = totalRegistrosImpresosRH / sumaDeMetasMultiplicada * 100;

            //Asignar el texto de las operaciones al tooltip
            tooltipPerformanceLH.Attributes["title"] = "Performance = (Piezas buenas / Total de meta)*100 | (" +
                                        totalRegistrosImpresosLH.ToString() + "/" +
                                        sumaDeMetasMultiplicada.ToString() + ")*100";

            tooltipPerformanceRH.Attributes["title"] = "Performance = (Piezas buenas / Total de meta)*100 | (" +
                            totalRegistrosImpresosRH.ToString() + "/" +
                            sumaDeMetasMultiplicada.ToString() + ")*100";


            // Asignar el valor al Label
            lblPerformanceLH.Text = performanceLH.ToString("F2") + "%";
            lblPerformanceRH.Text = performanceRH.ToString("F2") + "%";

            // Calcular el rendimiento (calidad) para LH y RH, usando ternarios para evitar divisiones por cero.
            decimal calidadLH = totalRegistrosImpresosLH > 0
                ? (decimal)(totalRegistrosImpresosLH - totalRegistrosInvalidosLH) / totalRegistrosImpresosLH * 100
                : 100;
            decimal calidadRH = totalRegistrosImpresosRH > 0
                ? (decimal)(totalRegistrosImpresosRH - totalRegistrosInvalidosRH) / totalRegistrosImpresosRH * 100
                : 100;

            // Asignar el valor al Label
            lblCalidadLH.Text = calidadLH.ToString("F0") + "%";
            lblCalidadRH.Text = calidadRH.ToString("F0") + "%";

            //Asignar el texto de las operaciones al tooltip
            tooltipCalidadLH.Attributes["title"] = "Calidad = (Piezas buenas - Piezas malas)/Piezas benas * 100 | (" +
                                        totalRegistrosImpresosLH.ToString() + "-" + totalRegistrosInvalidosLH + ")/" +
                                        totalRegistrosImpresosLH.ToString() + "*100";

            tooltipCalidadRH.Attributes["title"] = "Calidad = (Piezas buenas - Piezas malas)/Piezas benas * 100 | (" +
                                        totalRegistrosImpresosRH.ToString() + "-" + totalRegistrosInvalidosRH + ")/" +
                                        totalRegistrosImpresosRH.ToString() + "*100";

            var datosDeParo = reportes.totalSegundosEnParoPorMolde(fechasYHoras.FechaInicio, molde);
            decimal porcentajeDisponibilidad = 0;
            // Verificar si hay filas en el DataTable
            if (datosDeParo.Rows.Count > 0)
            {
                // Acceder a los valores de las columnas por nombre
                int cantidadRegistros = Convert.ToInt32(datosDeParo.Rows[0]["cantidadRegistros"]);
                int totalSegundosParo = Convert.ToInt32(datosDeParo.Rows[0]["totalSegundosParo"]);
                int registrosIncompletos = Convert.ToInt32(datosDeParo.Rows[0]["registrosIncompletos"]);

                // Paso 1: Definir la hora inicial (7 AM del día de hoy)
                DateTime horaInicial = DateTime.Today.AddHours(horaMin); // 7:00 AM de hoy

                // Paso 2: Obtener la hora actual
                DateTime horaActual = DateTime.Now;

                // Paso 3: Calcular los segundos desde las 7 AM hasta la hora actual
                TimeSpan tiempoTranscurrido = horaActual - horaInicial;
                int segundosTranscurridos = (int)tiempoTranscurrido.TotalSeconds;

                // Paso 4: Calcular el tiempo disponible (restando el tiempo de paro)
                int segundosDisponibles = segundosTranscurridos - totalSegundosParo;

                // Paso 5: Calcular el porcentaje de disponibilidad
                porcentajeDisponibilidad = (decimal)segundosDisponibles / segundosTranscurridos * 100;

                // Paso 6: Asignar el valor al Label
                lblDisponibilidadLH.Text = porcentajeDisponibilidad.ToString("F0") + "%";
                lblDisponibilidadRH.Text = porcentajeDisponibilidad.ToString("F0") + "%";

                //Asignar el texto de las operaciones al tooltip
                string horasDisponible = ConvertirSegundosAHoras(segundosDisponibles);
                string horasTranscurrido = ConvertirSegundosAHoras(segundosTranscurridos);
                lblTiempoMuerto.Text = ConvertirSegundosAHoras(totalSegundosParo, "minutos");

                tooltipDisponibilidadLH.Attributes["title"] = "Disponibilidad = (Tiempo disponible - Tiempo transcurrido) * 100 | (" +
                                                              horasDisponible + " / " + horasTranscurrido + ") * 100";

                tooltipDisponibilidadRH.Attributes["title"] = "Disponibilidad = (Tiempo disponible - Tiempo transcurrido) * 100 | (" +
                                                              horasDisponible + " / " + horasTranscurrido + ") * 100";

            }
            else
            {
                Console.WriteLine("No se encontraron resultados.");
                porcentajeDisponibilidad = 100;

                // Paso 6: Asignar el valor al Label
                lblDisponibilidadLH.Text = porcentajeDisponibilidad.ToString("F0") + "%";
                lblDisponibilidadRH.Text = porcentajeDisponibilidad.ToString("F0") + "%";
                lblTiempoMuerto.Text = "N/A";


                tooltipDisponibilidadLH.Attributes["title"] = "Disponibilidad = (Tiempo disponible - Tiempo transcurrido) * 100 | (" +
                                              "Sin ocurrencias";

                tooltipDisponibilidadRH.Attributes["title"] = "Disponibilidad = (Tiempo disponible - Tiempo transcurrido) * 100 | (" +
                                                              "Sin Ocurrencias";

            }

            // Calcular el valor común solo una vez
            decimal valorOEELH = (performanceLH / 100 * calidadLH / 100 * porcentajeDisponibilidad / 100) * 100;
            decimal valorOEERH = (performanceRH / 100 * calidadRH / 100 * porcentajeDisponibilidad / 100) * 100;

            // Asignar los resultados a las etiquetas
            lblOEELH.Text = (valorOEELH).ToString("F0") + "%";
            lblOEERH.Text = (valorOEERH).ToString("F0") + "%";


            //Asignar el texto de las operaciones al tooltip
            tooltipOEELH.Attributes["title"] = "OEE= Performance * Calidad * Disponibilidad | " +
                                               (performanceLH / 100).ToString("F1") + " * " +
                                               (calidadLH / 100).ToString("F1") + " * " +
                                               (porcentajeDisponibilidad / 100).ToString("F1");

            tooltipOEERH.Attributes["title"] = "OEE = Performance * Calidad * Disponibilidad | " +
                                               (performanceRH / 100).ToString("F1") + " * " +
                                               (calidadRH ).ToString("F1") + " * " +
                                               (porcentajeDisponibilidad / 100).ToString("F1");

        }
        catch (Exception ex)
        {
            // Capturar y registrar cualquier error que ocurra durante la ejecución del método.
            Console.WriteLine("Ocurrió un error: " + ex.Message);
        }
    }
    public string ConvertirSegundosAHoras(int segundosTotales, string unidad = "segundos")
    {
        int horas = segundosTotales / 3600;
        int minutos = (segundosTotales % 3600) / 60;
        int segundos = segundosTotales % 60;
        unidad = unidad.ToLower();

        switch (unidad)
        {
            case "horas":
                return horas > 0 ? String.Format("{0}h", horas) : "0h";
            case "minutos":
                return String.Join(" ", new[]
                {
               horas > 0 ? String.Format("{0}h", horas) : null,
               minutos > 0 ? String.Format("{0}m", minutos) : null
           }.Where(x => x != null));
            default:
                return String.Join(" ", new[]
                {
               horas > 0 ? String.Format("{0}h", horas) : null,
               minutos > 0 ? String.Format("{0}m", minutos) : null,
               segundos > 0 ? String.Format("{0}s", segundos) : null
           }.Where(x => x != null));
        }
    }





    // Propiedad para gestionar la variable 'ultimaFechaInicio' usando ViewState
    private DateTime? UltimaFechaInicio
    {
        get
        {
            return ViewState["UltimaFechaInicio"] as DateTime?;
        }
        set
        {
            ViewState["UltimaFechaInicio"] = value;
        }
    }

    private string SelectedMolde
    {
        get
        {
            return ViewState["SelectedMolde"] as string;
        }
        set
        {
            ViewState["SelectedMolde"] = value;
        }
    }

    // Propiedad para gestionar la variable 'ultimaLineaSeleccionada' usando ViewState
    private string UltimaLineaSeleccionada
    {
        get
        {
            return ViewState["UltimaLineaSeleccionada"] as string;
        }
        set
        {
            ViewState["UltimaLineaSeleccionada"] = value;
        }
    }

    public void cargarDropDownListMolde(DateTime fechaInicio, string machineName)
    {
        try
        {
            bool mismaFecha = UltimaFechaInicio.HasValue && UltimaFechaInicio.Value == fechaInicio;
            bool mismaLinea = UltimaLineaSeleccionada != null && UltimaLineaSeleccionada == machineName;

            if (!mismaFecha || !mismaLinea)
            {
                UltimaFechaInicio = fechaInicio;
                UltimaLineaSeleccionada = machineName;

                // Obtener datos solo si la fecha o la línea han cambiado
                Reportes reportes = new Reportes();
                DataTable dataTable = reportes.ObtenerListaDeMolde(fechaInicio, machineName);

                if (dataTable != null && dataTable.Rows.Count > 0)
                {
                    dropDownListMolde.DataSource = dataTable;
                    dropDownListMolde.DataTextField = "molde";
                    dropDownListMolde.DataValueField = "molde";
                    dropDownListMolde.DataBind();

                    // Guardar los valores del dropdown en una cookie
                    List<string> valores = new List<string>();
                    foreach (DataRow row in dataTable.Rows)
                    {
                        string claveValor = row["molde"].ToString();
                        valores.Add(claveValor);
                    }
                    string valoresConcatenados = string.Join(",", valores);

                    HttpCookie valoresCookie = new HttpCookie("DropdownValoresMolde", valoresConcatenados);
                    valoresCookie.Expires = DateTime.Now.AddDays(1); // La cookie expira en un día
                    HttpContext.Current.Response.Cookies.Add(valoresCookie);
                }
                else
                {
                    dropDownListMolde.Items.Clear();
                    dropDownListMolde.Items.Add(new ListItem("Datos no disponibles", ""));
                }
            }

            // Leer las cookies de selección previa
            HttpCookie seleccionCookie = HttpContext.Current.Request.Cookies["DropdownSeleccionMolde"];
            if (seleccionCookie != null)
            {
                string[] seleccion = seleccionCookie.Value.Split('|');
                if (seleccion.Length == 2)
                {
                    SelectedMolde = seleccion[0];
                    machineName = seleccion[1];
                }
            }

            // No sobrescribir la selección del usuario si ya cambió manualmente
            if (!string.IsNullOrEmpty(dropDownListMolde.SelectedValue))
            {
                SelectedMolde = dropDownListMolde.SelectedValue;
            }

            // Establecer selección del dropdown según SelectedMolde
            int index = dropDownListMolde.Items.IndexOf(dropDownListMolde.Items.FindByValue(SelectedMolde));
            dropDownListMolde.SelectedIndex = index != -1 ? index : 0;

            // Guardar el molde seleccionado y la máquina en una cookie
            if (!string.IsNullOrEmpty(SelectedMolde) && !string.IsNullOrEmpty(machineName))
            {
                string seleccionConcatenada = SelectedMolde + "|" + machineName;
                HttpCookie nuevaSeleccionCookie = new HttpCookie("DropdownSeleccionMolde", seleccionConcatenada);
                nuevaSeleccionCookie.Expires = DateTime.Now.AddDays(1); // La cookie expira en un día
                HttpContext.Current.Response.Cookies.Add(nuevaSeleccionCookie);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error al cargar el DropDownList: " + ex.Message);
        }
    }



    private string SelectedLinea
    {
        get
        {
            return ViewState["SelectedLinea"] as string;
        }
        set
        {
            ViewState["SelectedLinea"] = value;
        }
    }

    public void cargarDropDownListDeLineas(DateTime fechaInicio)
    {
        try
        {
            bool mismaFecha = UltimaFechaInicio.HasValue && UltimaFechaInicio.Value == fechaInicio;

            if (!mismaFecha)
            {
                // Obtener datos solo si la fecha ha cambiado
                Reportes reportes = new Reportes();
                DataTable dataTable = reportes.ObtenerListaDeLineasActivasEnWorkListDet(fechaInicio);

                if (dataTable != null && dataTable.Rows.Count > 0)
                {
                    // Asignar valor por defecto a las filas con linea NULL
                    foreach (DataRow row in dataTable.Rows)
                    {
                        if (row.IsNull("linea"))
                        {
                            row["linea"] = "No asignado";
                        }
                    }

                    dropDownListLineas.DataSource = dataTable;
                    dropDownListLineas.DataTextField = "linea";
                    dropDownListLineas.DataValueField = "machineName";
                    dropDownListLineas.DataBind();

                    // Guardar los valores del dropdown en una cookie
                    List<string> valores = new List<string>();
                    foreach (DataRow row in dataTable.Rows)
                    {
                        string claveValor = row["machineName"].ToString() + ":" + row["linea"].ToString();
                        valores.Add(claveValor);
                    }
                    string valoresConcatenados = string.Join(",", valores);

                    HttpCookie valoresCookie = new HttpCookie("DropdownValores", valoresConcatenados);
                    valoresCookie.Expires = DateTime.Now.AddDays(1); // La cookie expira en un día
                    HttpContext.Current.Response.Cookies.Add(valoresCookie);
                }
                else
                {
                    dropDownListLineas.Items.Clear();
                    dropDownListLineas.Items.Add(new ListItem("Datos no disponibles", ""));
                }
            }

            // No sobrescribir la selección del usuario si ya cambió manualmente
            if (!string.IsNullOrEmpty(dropDownListLineas.SelectedValue))
            {
                SelectedLinea = dropDownListLineas.SelectedValue;
            }

            // Establecer selección del dropdown según SelectedLinea
            int index = dropDownListLineas.Items.IndexOf(dropDownListLineas.Items.FindByValue(SelectedLinea));
            dropDownListLineas.SelectedIndex = index != -1 ? index : 0;

            // Guardar el valor seleccionado en una cookie
            HttpCookie seleccionCookie = new HttpCookie("DropdownSeleccion", SelectedLinea);
            seleccionCookie.Expires = DateTime.Now.AddDays(1); // La cookie expira en un día
            HttpContext.Current.Response.Cookies.Add(seleccionCookie);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error al cargar el DropDownList: " + ex.Message);
        }
    }



    public void cargarDropDownListDeTurnos()
    {
        try
        {
            // Limpia el DropDownList antes de llenarlo
            dropDownListTurno.Items.Clear();

            // Agrega los elementos al DropDownList
            dropDownListTurno.Items.Add(new ListItem("Turno 1", "1"));
            dropDownListTurno.Items.Add(new ListItem("Turno 2", "2"));
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error al cargar el DropDownList: " + ex.Message);
        }
    }


    protected void BtnFiltrar_Click(object sender, EventArgs e)
    {
        CargarDatos();
    }

    protected void fechaITxt_TextChanged(object sender, EventArgs e)
    {

        CargarDatos();
    }

    protected void dropDownListLineas_SelectedIndexChanged(object sender, EventArgs e)
    {
        CargarDatos();
    }

    protected void dropDownListTurno_SelectedIndexChanged(object sender, EventArgs e)
    {
        CargarDatos();
    }

    protected void mostrarImagenDeMolde(string molde)
    {
        // Definición de rutas base y constantes
        // VIRTUAL_PATH: Ruta virtual para las URLs de las imágenes
        // PHYSICAL_PATH: Ruta física para verificar la existencia del archivo
        const string VIRTUAL_PATH = "~/imagenesMoldes/";
        const string DEFAULT_IMAGE = "~/imagenesMoldes/defaultImage.png";

        // Validación inicial del parámetro
        if (string.IsNullOrWhiteSpace(molde))
        {
            ImgMolde.ImageUrl = DEFAULT_IMAGE;
            return;
        }

        // Array con las extensiones de archivo permitidas
        var extensiones = new[] { ".jpg", ".png" };
        string imageUrl = DEFAULT_IMAGE;

        // Iteración sobre cada extensión posible para encontrar la imagen
        foreach (var extension in extensiones)
        {
            // Usar Server.MapPath para convertir la ruta virtual a física solo para verificar existencia
            string fullPath = Server.MapPath(VIRTUAL_PATH + molde + extension);

            if (File.Exists(fullPath))
            {
                // Usar la ruta virtual para la URL de la imagen
                imageUrl = VIRTUAL_PATH + molde + extension;
                break;
            }
        }

        ImgMolde.ImageUrl = imageUrl;
    }


}
