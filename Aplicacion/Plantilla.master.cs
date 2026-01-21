using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

public partial class Aplicacion_Plantilla : System.Web.UI.MasterPage
{
    // Solo necesitamos las variables globales del Master
    Linea ln;
    Version versionNum;

    protected void Page_Load(object sender, EventArgs e)
    {
        ln = new Linea();
        versionNum = new Version();

        // Buscamos version y la mostramos
        LabelVersion.Text = versionNum.versionActual().ToString();

        // Línea desde querystring
        int idLinea;
        if (!int.TryParse(Request.QueryString["ln"], out idLinea))
            idLinea = 0;
        ln.id = idLinea;
        
        // Realizamos la busqueda de la linea
        ln.buscar();

        // Mostramos el nombre de la estacion
        lblLinea.Text = ln.linea + "-";
        if (ln.lado == "derecho") {
            lblLadoLinea.Text = "RH";
        } else {
            lblLadoLinea.Text = "LH";
        }

        // Guardamos los nombres de las impresoras y configuraciones
        hdImpresora1.Value = ln.impresoraSingle;
        hdImpresora2.Value = ln.impresoraMaster;
        hdImpresora3.Value = ln.impresora3;
        hdImpresora4.Value = ln.impresora4;
        hdScrap.Value = ln.ftq.ToString();
        hdAlarma.Value = ln.alerta.ToString();

        // Configuraciones estáticas (solo necesitan cargarse la primera vez)
        if (!IsPostBack)
        {
            // ANDON
            // Inyecta ANDON solo cuando existe un id (worklist) válido
            long idWlTmp;
            bool tieneIdWl = long.TryParse(Request.QueryString["id"], out idWlTmp) && idWlTmp > 0;
            if (tieneIdWl)
            {
                InyectarAndonItemsJson();
            }
        }
    }
    
    // Si agregaste el botón de calidad en el HTML del Master, descomenta este evento:
    /*
    protected void btnCalidad_Click(object sender, EventArgs e)
    {
        // Lógica para el botón de calidad si lo moviste al Master
    }
    */

    // ===================== Lógica ANDON =====================

    private sealed class AndonItemDto
    {
        public int id { get; set; }
        public string text { get; set; }
        public string colorHex { get; set; }
        public bool alarma { get; set; }
        public bool controlado { get; set; }
    }

    private bool ExisteTiempoMuertoControlado()
    {
        using (var cn = new SqlConnection(ConfigurationManager.ConnectionStrings["conexion"].ConnectionString))
        {
            cn.Open();
            const string sql = @"SELECT TOP 1 1 FROM dbo.TiemposMuertosCodigos WITH (NOLOCK) WHERE esControlado = 1;";
            using (var cmd = new SqlCommand(sql, cn))
            {
                var o = cmd.ExecuteScalar();
                return o != null && o != DBNull.Value;
            }
        }
    }

    private List<AndonItemDto> ObtenerAndonItems()
    {
        var list = new List<AndonItemDto>();
        using (var cn = new SqlConnection(ConfigurationManager.ConnectionStrings["conexion"].ConnectionString))
        {
            cn.Open();
            const string sql = @"
                SELECT TM.id,
                       DP.Departamento,
                       TM.colorHexadecimal,
                       TM.alarma
                FROM dbo.TiemposMuertos AS TM WITH (NOLOCK)
                INNER JOIN dbo.Departamento AS DP ON DP.ID = TM.idDepartamento
                ORDER BY DP.Departamento;";

            using (var cmd = new SqlCommand(sql, cn))
            using (var rd  = cmd.ExecuteReader())
            {
                while (rd.Read())
                {
                    list.Add(new AndonItemDto {
                        id        = rd["id"]             != DBNull.Value ? Convert.ToInt32(rd["id"]) : 0,
                        text      = rd["Departamento"]     != DBNull.Value ? Convert.ToString(rd["Departamento"]) : "",
                        colorHex  = rd["colorHexadecimal"] == DBNull.Value ? null : Convert.ToString(rd["colorHexadecimal"]),
                        alarma    = rd["alarma"]           != DBNull.Value && Convert.ToBoolean(rd["alarma"]),
                        controlado= false
                    });
                }
            }
        }

        if (ExisteTiempoMuertoControlado())
        {
            list.Insert(0, new AndonItemDto {
                id         = 0,
                text       = "CONTROLADOS",
                colorHex   = "#d9534f",
                alarma     = false,
                controlado = true
            });
        }
        return list;
    }

    private void InyectarAndonItemsJson()
    {
        var items = ObtenerAndonItems();
        var ser   = new JavaScriptSerializer();
        var jsonItems = ser.Serialize(items);

        int idLineaCtx = ln != null ? ln.id : 0;
        string idWlParam = Request.QueryString["id"] ?? "";
        long idWorkListCtx;
        long.TryParse(idWlParam, out idWorkListCtx);

        var ctxObj = new {
            idLinea = idLineaCtx,
            idWorkList = idWorkListCtx
        };
        var jsonCtx = ser.Serialize(ctxObj);

        string script = "window.ANDON_ITEMS=" + jsonItems + ";"
                      + "window.ANDON_CONTEXT=" + jsonCtx + ";";

        if (litAndonConfig != null)
        {
            litAndonConfig.Text = "<script>" + script + "</script>";
        }
        else
        {
            if (System.Web.UI.ScriptManager.GetCurrent(Page) != null)
            {
                System.Web.UI.ScriptManager.RegisterStartupScript(Page, GetType(), "ANDON_BOOT", script, true);
            }
            else
            {
                Page.ClientScript.RegisterStartupScript(GetType(), "ANDON_BOOT", script, true);
            }
        }
    }
}