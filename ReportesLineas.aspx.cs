using Spire.Xls;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class ReportesLineas : System.Web.UI.Page {
    private bool isOrdenVisible = false;
    public static string seleccionado;
    protected void Page_Load(object sender, EventArgs e) {
        if (!IsPostBack) {
            Linea estacion = new Linea();

            // Obtenemos el DataTable de las líneas
            DataTable dtLineas = estacion.lineas("", "linea", "ASC");

            // Creamos una lista de ListItem
            List<ListItem> listaLineas = new List<ListItem>();

            // Recorremos cada fila del DataTable
            foreach (DataRow row in dtLineas.Rows)
            {
                // Determinamos si el lado es derecho o izquierdo
                string lado = row["lado"].ToString().ToLower() == "derecho" ? "RH" : "LH";

                // Concatenamos el texto de la linea con el lado
                string texto = row["linea"].ToString() + " " + lado;  // Esto es lo que se mostrará en el DropDownList
                string valor = row["id"].ToString();                  // Esto es el valor que se almacenará

                // Agregamos el ListItem a la lista
                listaLineas.Add(new ListItem(texto, valor));
            }

            // Asignamos la lista de ListItem al DropDownList
            dropEstacion.DataSource = listaLineas;
            dropEstacion.DataTextField = "Text";   // Lo que se mostrará (nombre de la línea + lado)
            dropEstacion.DataValueField = "Value"; // Lo que se almacenará (el id)
            dropEstacion.DataBind();

            // Agregamos un elemento predeterminado
            dropEstacion.Items.Insert(0, new ListItem("Seleccionar", ""));

            // Establecemos la fecha de hoy
            txtFecha.Text = DateTime.Now.ToString("yyyy-MM-dd");

            if (seleccionado != null || seleccionado != "") {
                seleccionado = dropOrdenes.SelectedItem.Text;
            }
        }
    }

    public class ItemsTable {
        public string tipo { get; set; }
        public string primera { get; set; }
        public string segunda { get; set; }
        public string tercera { get; set; }
        public string cuarta { get; set; }
        public string quinta { get; set; }
        public string sexta { get; set; }
        public string septima { get; set; }
        public string octava { get; set; }
        public string novena { get; set; }
        public string decima { get; set; }
        public string onceava { get; set; }
        public string doceava { get; set; }
    }

    protected void buscarLbtn_Click(object sender, EventArgs e) {
        if (dropEstacion.SelectedValue != "") {
            Linea estacion = new Linea();
            // Habilitar el timer
            Timer1.Enabled = true;
            // Nombre
            estacion.id = int.Parse(dropEstacion.SelectedValue);
            estacion.buscar();
            estacionNombre.InnerHtml = estacion.linea;

            // llenamos el combo de las ordenes de la linea de hoy
            WorkListDet wld = new WorkListDet();
            llenarOrdenes(wld);

            // Fecha de hoy
            DateTime fecha;
            if (txtFecha.Text != null) {
                fecha = DateTime.Parse(txtFecha.Text);
            }
            else { fecha = DateTime.Today; }

            // TABLA DE TIEMPOS MUERTOS
            LogDescansos logDescansos = new LogDescansos();
            mantenimientoTable.DataSource = logDescansos.ObtenerTiempoMuertoPorDescanso(estacion.id, fecha);
            mantenimientoTable.DataBind();

            List<ItemsTable> items = new List<ItemsTable>();

            // Fila para reales
            seleccionado = dropOrdenes.SelectedItem.Text;

            DataTable produccionData = estacion.FilaPiezasLinea(estacion.id, fecha, seleccionado);
            DataRow produccionRow = produccionData.Rows[0];
            FilasTable(items, produccionRow, "REAL");

            // Fila para meta
            DataTable metaData = estacion.PiezasPorHora(estacion.id, fecha, seleccionado);  
            DataRow metaRow = metaData.Rows[0];
            List<decimal> decimalList = new List<decimal>();
            for (int i = 0; i < 12; i++) {
                decimal value = Convert.ToDecimal(metaRow[i]);
                decimalList.Add(value);
            }

            items.Add(new ItemsTable {
                tipo = "META",
                primera = SafeDivide(3600, decimalList[0]),
                segunda = SafeDivide(3600, decimalList[1]),
                tercera = SafeDivide(3600, decimalList[2]),
                cuarta = SafeDivide(3600, decimalList[3]),
                quinta = SafeDivide(3600, decimalList[4]),
                sexta = SafeDivide(3600, decimalList[5]),
                septima = SafeDivide(3600, decimalList[6]),
                octava = SafeDivide(3600, decimalList[7]),
                novena = SafeDivide(3600, decimalList[8]),
                decima = SafeDivide(3600, decimalList[9]),
                onceava = SafeDivide(3600, decimalList[10]),
                doceava = SafeDivide(3600, decimalList[11]),
            });

            // Fila para eficiencias
            items.Add(new ItemsTable {
                tipo = "EFICIENCIA",
                primera = CalcularEficiencia(produccionRow, metaRow, "primera") + "%",
                segunda = CalcularEficiencia(produccionRow, metaRow, "segunda") + "%",
                tercera = CalcularEficiencia(produccionRow, metaRow, "tercera") + "%",
                cuarta = CalcularEficiencia(produccionRow, metaRow, "cuarta") + "%",
                quinta = CalcularEficiencia(produccionRow, metaRow, "quinta") + "%",
                sexta = CalcularEficiencia(produccionRow, metaRow, "sexta") + "%",
                septima = CalcularEficiencia(produccionRow, metaRow, "septima") + "%",
                octava = CalcularEficiencia(produccionRow, metaRow, "octava") + "%",
                novena = CalcularEficiencia(produccionRow, metaRow, "novena") + "%",
                decima = CalcularEficiencia(produccionRow, metaRow, "decima") + "%",
                onceava = CalcularEficiencia(produccionRow, metaRow, "onceava") + "%",
                doceava = CalcularEficiencia(produccionRow, metaRow, "doceava") + "%",
            });

            // Promedio de eficiencia
            List<string> columnas = new List<string> {
                "primera", "segunda", "tercera", "cuarta", "quinta", "sexta",
                "septima", "octava", "novena", "decima", "onceava", "doceava"
            };

            decimal sumatoria = 0;
            decimal avgPromedio;

            List<decimal> eficienciaSuma = new List<decimal>();
            for (int i = 0; i < 12; i++) {
                decimal value = Convert.ToDecimal(CalcularEficiencia(produccionRow, metaRow, columnas[i]));
                eficienciaSuma.Add(value);
            }
            for (int i = 0; i < 12; i++) {
                sumatoria += eficienciaSuma[i];
            }

            avgPromedio = sumatoria / 12;
            eficienciaTotales.InnerHtml = avgPromedio.ToString("0.000") + "%";

            // Sumatoria de piezas reales
            int sumaReales = 0;
            for (int i = 0; i < columnas.Count; i++) {
                sumaReales += int.Parse(produccionRow[columnas[i]].ToString());
            }
            piezasTotales.InnerHtml = sumaReales.ToString();

            tablaProduccion.DataSource = items;
            tablaProduccion.DataBind();

            // TIEMPO DE CICLO
            DataTable tiempoData = estacion.TiempoCicloPieza(seleccionado, estacion.id, fecha);
            string timeCiclo = "0";
            if (tiempoData.Rows.Count > 0) {
                DataRow tiempoRow = tiempoData.Rows[0];
                if (!Convert.IsDBNull(tiempoRow["tiempoCicloProducto"])) {
                    decimal tiempoCicloProducto = Convert.ToDecimal(tiempoRow["tiempoCicloProducto"]);
                    if (tiempoCicloProducto != 0) {
                        timeCiclo = tiempoCicloProducto.ToString("0");
                    }
                }
            }
            tiempoCicloTotales.InnerHtml = timeCiclo + "s";

        }
    }

    protected void Timer1_Tick(object sender, EventArgs e) {
        // Actualizar los datos
        buscarLbtn_Click(sender, e);
    }

    // Funcion para aparecer las tres filas de la tabla
    private string FormatearNumero(object valor) {
        if (valor != null && valor != DBNull.Value && !string.IsNullOrWhiteSpace(valor.ToString())) {
            decimal numero = Convert.ToDecimal(valor);
            return numero.ToString("0.00");
        }
        else {
            return "0.00";
        }
    }
    internal void FilasTable(List<ItemsTable> items, DataRow produccionRow, string tipo) {
        items.Add(new ItemsTable {
            tipo = tipo,
            primera = FormatearNumero(produccionRow["primera"]),
            segunda = FormatearNumero(produccionRow["segunda"]),
            tercera = FormatearNumero(produccionRow["tercera"]),
            cuarta = FormatearNumero(produccionRow["cuarta"]),
            quinta = FormatearNumero(produccionRow["quinta"]),
            sexta = FormatearNumero(produccionRow["sexta"]),
            septima = FormatearNumero(produccionRow["septima"]),
            octava = FormatearNumero(produccionRow["octava"]),
            novena = FormatearNumero(produccionRow["novena"]),
            decima = FormatearNumero(produccionRow["decima"]),
            onceava = FormatearNumero(produccionRow["onceava"]),
            doceava = FormatearNumero(produccionRow["doceava"]),
        });
    }

    internal string CalcularEficiencia(DataRow produccionRow, DataRow metaRow, string parametro) {
        decimal datoPro = decimal.Parse(produccionRow[parametro].ToString());
        decimal datoMeta = decimal.Parse(metaRow[parametro].ToString());

        if (datoPro > 0 && datoPro > 0) {
            decimal formula = datoPro / datoMeta;
            formula = datoPro / decimal.Parse(SafeDivide(3600, datoMeta)) * 100;
            return formula.ToString("0.00");
        }
        else {
            return "0";
        }
    }

    internal string SafeDivide(decimal numerator, decimal denominator) {
        if (denominator == 0) {
            return "0.000";
        }
        return (numerator / denominator).ToString("0.000");
    }

    // Llenar ordenes
    internal void llenarOrdenes(WorkListDet wld) {
        DateTime fechaSeleccionada = DateTime.Parse(txtFecha.Text);
        dropOrdenes.DataSource = wld.OrdenDia(fechaSeleccionada, dropEstacion.SelectedItem.Text);
        dropOrdenes.DataTextField = "orden";
        dropOrdenes.DataBind();
        dropOrdenes.Items.Insert(0, new ListItem("Seleccionar", ""));
    }

}