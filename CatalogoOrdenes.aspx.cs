using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.Script.Serialization;
using System.Web.Script.Services;
using System.Diagnostics;
using System.Globalization;

public partial class CatalogoOrdenes : System.Web.UI.Page
{
    Ordenes ordenes = new Ordenes();
    
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            LlenarDropDownEstatusOrdenes();
        }
    }

    protected void btnAgregarMas_Click(object sender, EventArgs e)
    {
        Response.Redirect("OrdenesAdd.aspx");
    }

    [WebMethod]
    [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
    public static object GetOrdenes(string fechaInicio, string fechaFin, string estatus)
    {
        try
        {
            Ordenes ordenes = new Ordenes();
            string parametros = BuildQueryParameters(fechaInicio, fechaFin, estatus);
            
            Debug.WriteLine( "Consulta SQL generada: {parametros}");
            
            DataTable dt = ordenes.ObtenerOrdenesConCalculos(parametros);
            var lista = ConvertDataTableToDictionaryList(dt);
            
            return new { 
                success = true,
                data = lista,
                recordCount = lista.Count
            };
        }
        catch (FormatException fex)
        {
            HttpContext.Current.Response.StatusCode = 400;
            return new { 
                success = false,
                error = fex.Message
            };
        }
        catch (Exception ex)
        {
            Debug.WriteLine( "Error en GetOrdenes: {ex}");
            HttpContext.Current.Response.StatusCode = 500;
            return new { 
                success = false,
                error = "Error al obtener órdenes",
                detail = ex.Message
            };
        }
    }

    private static string BuildQueryParameters(string fechaInicio, string fechaFin, string estatus)
{
    string parametros = "";

    if (!string.IsNullOrWhiteSpace(fechaInicio))
    {
        try
        {
            DateTime.ParseExact(fechaInicio, "dd/MM/yyyy", CultureInfo.InvariantCulture);
        }
        catch
        {
            throw new FormatException("Formato de fecha inicio inválido. Use dd/MM/yyyy");
        }
    }

    if (!string.IsNullOrWhiteSpace(fechaFin))
    {
        try
        {
            DateTime.ParseExact(fechaFin, "dd/MM/yyyy", CultureInfo.InvariantCulture);
        }
        catch
        {
            throw new FormatException("Formato de fecha fin inválido. Use dd/MM/yyyy");
        }
    }

    if (!string.IsNullOrWhiteSpace(fechaInicio) && !string.IsNullOrWhiteSpace(fechaFin))
    {
        DateTime inicio = DateTime.ParseExact(fechaInicio, "dd/MM/yyyy", CultureInfo.InvariantCulture);
        DateTime fin = DateTime.ParseExact(fechaFin, "dd/MM/yyyy", CultureInfo.InvariantCulture);
        
        // Validar rango máximo (opcional)
        if ((fin - inicio).TotalDays > 365)
        {
            // Podrías lanzar una excepción aquí o simplemente continuar
            Debug.WriteLine("Advertencia: Se solicitó un rango mayor a 1 año");
        }
        
        parametros += " WHERE Ordenes.fechaAlta BETWEEN '" +
           inicio.ToString("yyyy-MM-dd") + " 00:00:00' AND '" +
           fin.ToString("yyyy-MM-dd") + " 23:59:59'";
    }

    if (!string.IsNullOrWhiteSpace(estatus) && estatus != "Todas")
    {
        parametros += string.IsNullOrEmpty(parametros) ? " WHERE " : " AND ";
        parametros += "Ordenes.estatus = '" + estatus.Replace("'", "''") + "'";
    }

    return parametros;
}

    private static List<Dictionary<string, object>> ConvertDataTableToDictionaryList(DataTable dt)
{
    var lista = new List<Dictionary<string, object>>();
    
    foreach (DataRow row in dt.Rows)
    {
        var dict = new Dictionary<string, object>();
        foreach (DataColumn col in dt.Columns)
        {
            if (row[col] == DBNull.Value)
            {
                dict[col.ColumnName] = null;
            }
            else if (col.DataType == typeof(DateTime))
            {
                // Convertir DateTime a string con formato
                dict[col.ColumnName] = ((DateTime)row[col]).ToString("dd/MM/yyyy HH:mm:ss");
            }
            else
            {
                dict[col.ColumnName] = row[col];
            }
        }
        lista.Add(dict);
    }
    
    return lista;
}

    private void LlenarDropDownEstatusOrdenes()
    {
        try
        {
            estatusOrdenDropDownList.Items.Clear();
            estatusOrdenDropDownList.Items.Add(new ListItem("Todas", "Todas"));

            DataTable dt = ordenes.ObtenerListaDeEstadosOrdenes();
            if (dt != null && dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    string estatus = row["estatus"].ToString();
                    estatusOrdenDropDownList.Items.Add(new ListItem(estatus, estatus));
                }
            }
        }
        catch (Exception ex)
        {
            Debug.WriteLine( "Error al llenar dropdown: {ex}");
            estatusOrdenDropDownList.Items.Clear();
            estatusOrdenDropDownList.Items.Add(new ListItem("Todas", "Todas"));
        }
    }
}

