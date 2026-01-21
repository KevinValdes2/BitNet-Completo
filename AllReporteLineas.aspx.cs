using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class AllReporteLineas : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }

    // API para obtener los nombres de todas las lineas
    [WebMethod]
    public static List<LineaCard> GetNombresLineas()
    {
        List<LineaCard> nombresLineas = new List<LineaCard>();
        try
        {
            Linea service = new Linea();
            DataTable dt = service.GetAtributesLines();

            // Convertir DataTable a List<Linea>
            foreach (DataRow row in dt.Rows)
            {
                LineaCard linea = new LineaCard
                {
                    Id = Convert.ToInt32(row["id"]),
                    Linea = row["linea"].ToString(),
                    Lado = row["lado"].ToString()
                };
                nombresLineas.Add(linea);
            }
        } catch (Exception ex) { throw ex; }

        return nombresLineas;
    }

    // Clase que representa la estructura de cada linea en las cards
    public class LineaCard
    {
        public int Id { get; set; }
        public string Linea { get; set; }
        public string Lado { get; set; }
    }

    // API para obtener los nombres de todas las lineas
    [WebMethod]
    public static List<WorkListAtributes> GetWLPerLineas()
    {
        List<WorkListAtributes> datosWorklist = new List<WorkListAtributes>();
        try
        {
            WorkLists service = new WorkLists();
            DataTable dt = service.GetWorkListsPerLines();

            // Convertir DataTable a List<Linea>
            foreach (DataRow row in dt.Rows)
            {
                WorkListAtributes linea = new WorkListAtributes
                {
                    Orden = row["orden"] != DBNull.Value ? row["orden"].ToString() : "indefinido",
                    IdLinea = Convert.ToInt32(row["id"]),
                    Cantidad = row["cantidad"] != DBNull.Value ? int.Parse(row["cantidad"].ToString()) : -1,
                    workListParte = row["WorkList"] != DBNull.Value ? row["WorkList"].ToString() : "indefinido",
                };
                datosWorklist.Add(linea);
            }
        }
        catch (Exception ex) { throw ex; }

        return datosWorklist;
    }

    // Clase que representa la estructura de las worklist de cada linea
    public class WorkListAtributes
    {
        public int IdLinea { get; set; }
        public string Orden { get; set; }
        public int Cantidad { get; set; }
        public string workListParte { get; set; }
    }

    // API para obtener las piezas buenas de cada orden de cada linea
    [WebMethod]
    public static List<PiezasBuenas> GetWLPiezas()
    {
        List<PiezasBuenas> datosWorklist = new List<PiezasBuenas>();
        try
        {
            WorkListDet service = new WorkListDet();
            DataTable dt = service.PiezasBuenasParaAPI();

            // Convertir DataTable a List<Linea>
            foreach (DataRow row in dt.Rows)
            {
                PiezasBuenas linea = new PiezasBuenas
                {
                    IdLinea = Convert.ToInt32(row["idLinea"]),
                    Cuantos = row["Cuantos"] != DBNull.Value ? int.Parse(row["cuantos"].ToString()) : -1
                };
                datosWorklist.Add(linea);
            }
        }
        catch (Exception ex) { throw ex; }

        return datosWorklist;
    }

    // Clase que representa la estructura de las worklist para ver las piezas buenas
    public class PiezasBuenas
    {
        public int IdLinea { get; set; }
        public int Cuantos { get; set; }
    }

    // API para obtener las piezas malas de cada orden de cada linea
    [WebMethod]
    public static List<PiezasMalas> GetWlPiezasMalas()
    {
        List<PiezasMalas> datosWorklist = new List<PiezasMalas>();
        try
        {
            LogScrap service = new LogScrap();
            DataTable dt = service.PiezasMalasParaAPI();

            // Convertir DataTable a List<Linea>
            foreach (DataRow row in dt.Rows)
            {
                PiezasMalas linea = new PiezasMalas
                {
                    IdLinea = Convert.ToInt32(row["idLinea"]),
                    Cuantos = row["Cuantos"] != DBNull.Value ? int.Parse(row["cuantos"].ToString()) : -1
                };
                datosWorklist.Add(linea);
            }
        }
        catch (Exception ex) { throw ex; }

        return datosWorklist;
    }

    // Clase que representa la estructura de las worklist para ver las piezas buenas
    public class PiezasMalas
    {
        public int IdLinea { get; set; }
        public int Cuantos { get; set; }
    }
}