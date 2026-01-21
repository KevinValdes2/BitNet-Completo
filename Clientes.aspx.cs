using System;
using System.Collections.Generic;
using System.Configuration;
using System.Web.UI;
using System.Web.Services;
using System.Data.SqlClient;

public partial class Clientes : System.Web.UI.Page
{
    // Objeto principal de la clase Cliente
    Cliente clte;

    protected void Page_Load(object sender, EventArgs e)
    {
        clte = new Cliente();
    }

    private void limpiar()
    {
        claveTxt.Value = "";
        descripcionTxt.Value = "";
        poTxt.Value = "";
        dirTxt1.Value = "";
        dirTxt2.Value = "";
        dirTxt3.Value = "";
        dirTxt4.Value = "";
        plantTxt.Value = "";
        materialTxt.Value = "";
        strLoc1.Value = "";
        lineFeedLoc2.Value = "";
        docCode.Value = "";
        txtAlterno.Text = "";

        // CheckBoxes
        infoChk.Checked = false;
        activoChk.Checked = false;

        // TextAreas
        plantillaTxt1.Value = "";
        plantillaTxt2.Value = "";
        plantillaTxt3.Value = "";
        plantillaTxt4.Value = "";
        plantillaTxt5.Value = "";
        plantillaTxt6.Value = "";
        plantillaTxt7.Value = "";
        plantillaTxt8.Value = "";
        plantillaTxt9.Value = "";

        // ID oculto
        idCliente.Value = "";
    }

    protected void agregarLbtn_Click(object sender, EventArgs e)
    {
        limpiar();
    }

    protected void guardarLbtn_Click(object sender, EventArgs e)
    {
        try
        {
            // 1. Llenamos los datos
            LlenarDatosCliente();

            // 2. Validación
            if (clte.infoGeneral && string.IsNullOrEmpty(clte.plantilla1))
            {
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Alerta", "alert('Falta agregar al menos la etiqueta de Producto (Plantilla 1)');", true);
                return;
            }

            // 3. Insertar o Actualizar
            bool esNuevo = string.IsNullOrEmpty(idCliente.Value);
            bool existeDuplicado = false;

            if (esNuevo)
            {
                existeDuplicado = clte.existe();
            }
            else
            {
                // CORRECCIÓN C# 5: Declarar variable afuera
                int idParsed; 
                if (int.TryParse(idCliente.Value, out idParsed))
                {
                    clte.id = idParsed;
                    existeDuplicado = clte.existe(clte.id); 
                }
                else
                {
                    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Error", "alert('Error al leer el ID del cliente.');", true);
                    return;
                }
            }

            if (existeDuplicado)
            {
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Duplicado", "existeClave()", true);
            }
            else
            {
                if (esNuevo)
                {
                    clte.insertar();
                    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Guardar", "guardar()", true);
                }
                else
                {
                    clte.modificar();
                    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Actualizar", "actualizar()", true);
                }
                
                limpiar();
            }
        }
        catch (Exception ex)
        {
            string mensajeError = "Error al guardar: " + ex.Message.Replace("'", "").Replace("\n", " ");
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Excepcion", "alert('" + mensajeError + "');", true);
        }
    }

    private void LlenarDatosCliente()
    {
        clte.clave = claveTxt.Value;
        clte.descripcion = descripcionTxt.Value;
        clte.infoGeneral = infoChk.Checked;
        clte.activo = activoChk.Checked;
        clte.po = poTxt.Value;
        clte.direccion1 = dirTxt1.Value;
        clte.direccion2 = dirTxt2.Value;
        clte.direccion3 = dirTxt3.Value;
        clte.direccion4 = dirTxt4.Value;
        clte.plantilla1 = plantillaTxt1.Value;
        clte.plantilla2 = plantillaTxt2.Value;
        clte.plantilla3 = plantillaTxt3.Value;
        clte.plantilla4 = plantillaTxt4.Value;
        clte.plantilla5 = plantillaTxt5.Value;
        clte.plantilla6 = plantillaTxt6.Value;
        clte.plantilla7 = plantillaTxt7.Value;
        clte.plantilla8 = plantillaTxt8.Value;
        clte.plantilla9 = plantillaTxt9.Value;
        clte.plantCode = plantTxt.Value;
        clte.materialCode = materialTxt.Value;
        clte.strLoc1 = strLoc1.Value;
        clte.lineFeedLoc2 = lineFeedLoc2.Value;
        clte.docCode = docCode.Value;
        clte.alterno = txtAlterno.Text.Trim();
    }

    protected void eliminarLbtn_Click(object sender, EventArgs e)
    {
        try 
        {
            // CORRECCIÓN C# 5: Declarar variable afuera
            int idParaEliminar;
            if (!string.IsNullOrEmpty(idCliente.Value) && int.TryParse(idCliente.Value, out idParaEliminar))
            {
                clte.id = idParaEliminar;
                clte.eliminar();
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Eliminar", "eliminar()", true);
                limpiar();
            }
            else
            {
                 ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Aviso", "alert('Seleccione un cliente para eliminar.');", true);
            }
        }
        catch (Exception ex)
        {
            string mensajeError = "Error al eliminar: " + ex.Message.Replace("'", "");
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "ErrorEliminar", "alert('" + mensajeError + "');", true);
        }
    }

    [WebMethod]
    public static List<Customer> cliente(int numero)
    {
        try
        {
            List<Customer> custom = new List<Customer>();
            string connectionString = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT * FROM Cliente WHERE ID = @id", conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@id", numero));

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            while (reader.Read())
                            {
                                custom.Add(new Customer
                                {
                                    id = int.Parse(reader["ID"].ToString()),
                                    clave = reader["Clave"].ToString(),
                                    descripcion = reader["Descripcion"].ToString(),
                                    direccion1 = reader["Direccion1"].ToString(),
                                    direccion2 = reader["Direccion2"].ToString(),
                                    direccion3 = reader["Direccion3"].ToString(),
                                    direccion4 = reader["Direccion4"].ToString(),
                                    plantilla1 = reader["Plantilla1"].ToString(),
                                    plantilla2 = reader["Plantilla2"].ToString(),
                                    plantilla3 = reader["Plantilla3"].ToString(),
                                    plantilla4 = reader["Plantilla4"].ToString(),
                                    plantilla5 = reader["Plantilla5"].ToString(),
                                    plantilla6 = reader["Plantilla6"].ToString(),
                                    plantilla7 = reader["Plantilla7"].ToString(),
                                    plantilla8 = reader["Plantilla8"].ToString(),
                                    plantilla9 = reader["Plantilla9"].ToString(),
                                    infoGeneral = bool.Parse(reader["InfoGeneral"].ToString()),
                                    activo = bool.Parse(reader["Activo"].ToString()),
                                    po = reader["PO"].ToString(),
                                    plantCode = reader["plantCode"].ToString(),
                                    materialCode = reader["MaterialCode"].ToString(),
                                    strLoc1 = reader["strLoc1"].ToString(),
                                    lineFeedLoc2 = reader["lineFeedLoc2"].ToString(),
                                    docCode = reader["docCode"].ToString(),
                                    alterno = reader["alterno"].ToString()
                                });
                            }
                        }
                    }
                }
            }
            return custom;
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }
    
    public class Customer
    {
        public int id { get; set; }
        public string clave { get; set; }
        public string descripcion { get; set; }
        public string direccion1 { get; set; }
        public string direccion2 { get; set; }
        public string direccion3 { get; set; }
        public string direccion4 { get; set; }
        public string plantilla1 { get; set; }
        public string plantilla2 { get; set; }
        public string plantilla3 { get; set; }
        public string plantilla4 { get; set; }
        public string plantilla5 { get; set; }
        public string plantilla6 { get; set; }
        public string plantilla7 { get; set; }
        public string plantilla8 { get; set; }
        public string plantilla9 { get; set; }
        public bool infoGeneral { get; set; }
        public bool activo { get; set; }
        public string po { get; set; }
        public string plantCode { get; set; }
        public string materialCode { get; set; }
        public string strLoc1 { get; set; }
        public string lineFeedLoc2 { get; set; }
        public string docCode { get; set; }
        public string alterno { get; set; }
    }
}