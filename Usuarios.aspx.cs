using System;
using System.Collections.Generic;
using System.Data.OleDb;
using System.Data;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Usuarios : System.Web.UI.Page
{
    //Variables para la página
    Usuario user;
    Perfil perfil;

    //variables
    string hoja;


    //funcion para limpiar campos
    private void limpiar()
    {
        nombreTxt.Value = "";
        usuarioTxt.Value = "";
        NumUsuarioTxt.Value = "";
        QRUsuarioTxt.Value = "";
        passTxt.Value = "";
        perfilDdl.SelectedIndex = 0;
        idUser.Value = "";
        activoChk.Checked = false;
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        //creamos los objetos necesarios
        user = new Usuario();
        perfil = new Perfil();

        //para que llene los datos y siempre se obtenga el valor seleccionado
        if (!IsPostBack)
        {
            Departamento departamento = new Departamento();
            //llenamos el combo de los tiempos muertos
            ddlDepartamentos.DataSource = departamento.GetTableDepartamento("Departamento", "ASC");
            ddlDepartamentos.DataTextField = "Departamento";
            ddlDepartamentos.DataValueField = "Id";
            ddlDepartamentos.DataBind();
            ddlDepartamentos.Items.Insert(0, new ListItem("Seleccionar", "0"));

            //llenamos el caombo
            perfilDdl.DataSource = perfil.combo();
            perfilDdl.DataValueField = "ID";
            perfilDdl.DataTextField = "nombre";
            perfilDdl.DataBind();
            perfilDdl.Items.Insert(0, new ListItem("Seleccionar", ""));

            string fullPath = Server.MapPath("~/Aplicacion/Archivos/");
            string[] files = Directory.GetFiles(fullPath, "*.xls");

            // Filtra los archivos para asegurarte de que solo se incluyan los que terminan con ".xls"
            var xlsFiles = files.Where(f => Path.GetExtension(f).Equals(".xls", StringComparison.OrdinalIgnoreCase)).ToArray();

            // Agrega los archivos filtrados a la lista
            foreach (string s in xlsFiles)
            {
                rdbList1.Items.Add(Path.GetFileName(s)); // Usamos Path.GetFileName para mostrar solo el nombre del archivo
            }
        }
    }

    protected void agregarLbtn_Click(object sender, EventArgs e)
    {
        limpiar();
    }

    protected void guardarLbtn_Click(object sender, EventArgs e)
    {
        //validamos si el idUser está vacio
        if (idUser.Value == "")
        {
            user.nombre = nombreTxt.Value;
            user.usuario = usuarioTxt.Value;
            user.contrasena = passTxt.Value;
            user.perfil = perfilDdl.Value;
            user.numeroEmpleado = NumUsuarioTxt.Value;
            user.qr = QRUsuarioTxt.Value;
            user.idDepartamento = int.Parse(ddlDepartamentos.SelectedValue);
            if (Session["id"] != null)
            {
                user.idUsuarioAlta = int.Parse(Session["id"].ToString());
            }

            if (activoChk.Checked == true)
                user.activo = true;
            else
                user.activo = false;
            user.linea = 0;

            //validamos si no existe un usuario con el mismo nombre
            if (user.existeNombre() == true)
            {
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Guardar", "existeNombre()", true);
            }
            else
            {
                //si es false validamos que no exista un usuario con el mismo usuario
                if (user.existeUsuario() == true)
                {
                    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Guardar", "existeUsuario()", true);
                }
                else
                {
                    if (user.existeQR() == true)
                    {
                        ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Guardar", "existeQR()", true);
                    }
                    else
                    {

                        //si es false insertamos en la tabla
                        user.insertar();
                        ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Guardar", "guardar()", true);
                        limpiar();
                    }

                }
            }
        }
        else
        {
            user.id = int.Parse(idUser.Value);
            user.nombre = nombreTxt.Value;
            user.usuario = usuarioTxt.Value;
            user.contrasena = passTxt.Value;
            user.perfil = perfilDdl.Value;
            user.numeroEmpleado = NumUsuarioTxt.Value;
            user.qr = QRUsuarioTxt.Value;
            user.idDepartamento = int.Parse(ddlDepartamentos.SelectedValue);
            if (Session["id"] != null)
            {
                user.idUsuarioAlta = int.Parse(Session["id"].ToString());
            }

            if (activoChk.Checked == true)
                user.activo = true;
            else
                user.activo = false;

            //validamos si no existe un usuario con el mismo nombre
            if (user.existeNombre(user.id) == true)
            {
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Guardar", "existeNombre()", true);
            }
            else
            {
                //si es false validamos que no exista un usuario con el mismo usuario
                if (user.existeUsuario(user.id) == true)
                {
                    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Guardar", "existeUsuario()", true);
                }
                else
                {
                    user.actualizar();
                    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Modificar", "actualizar()", true);
                    limpiar();
                }
            }
        }
    }

    protected void eliminarLbtn_Click(object sender, EventArgs e)
    {
        user.id = int.Parse(idUser.Value);

        user.eliminar();

        ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Eliminar", "eliminar()", true);
        limpiar();
    }


    protected void subirBtn_Click(object sender, EventArgs e)
    {
        if (rdbList1.SelectedValue != "")
        {
            string cadena = "";
            DataTable dtHoja = new DataTable();
            DataTable dt;

            //cadena de conexion al archivo de excel seleccionado
            cadena = @"Provider=Microsoft.JET.OLEDB.4.0;Data Source='" +
                Server.MapPath("~/Aplicacion/Archivos/") + rdbList1.SelectedValue +
                "';Extended Properties='Excel 8.0; HDR=NO; IMEX=1'";

            try
            {
                using (OleDbConnection conn = new OleDbConnection(cadena))
                {
                    conn.Open();

                    //obtenemos el nombre de la primer hoja del archivo de excel
                    dtHoja = conn.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null);

                    foreach (DataRow row in dtHoja.Rows)
                    {
                        hoja = row["TABLE_NAME"].ToString();
                        break;
                    }

                    //generamos el DataTable para leer el archivo
                    dt = new DataTable();

                    //hacemos la consulta a la hoja
                    using (OleDbCommand cmd = new OleDbCommand("SELECT * FROM [" + hoja + "]", conn))
                    {
                        using (OleDbDataAdapter da = new OleDbDataAdapter(cmd))
                        {
                            da.Fill(dt);
                        }
                    }
                }

                InsertarUsuarioExcel(dt);
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "falla", "fallaExcel()", true);
            }
        }
    }

    protected void CargarArchivo_Click(object sender, EventArgs e)
    {
        //verificamos si hay un archivo
        if (fuImagen.HasFile)
        {
            string cadena = "";
            DataTable dtHoja = new DataTable();
            DataTable dt;

            if (!Directory.Exists(HttpContext.Current.Server.MapPath(@"Archivos")))
            {
                //creamos la carpeta
                Directory.CreateDirectory(HttpContext.Current.Server.MapPath(@"Archivos"));
            }

            //guardamos el archivo en la carpeta de "Archivos"
            fuImagen.SaveAs(MapPath(@"Archivos\") + fuImagen.FileName);

            //cadena de conexion al archivo de excel seleccionado
            cadena = @"Provider=Microsoft.JET.OLEDB.4.0;Data Source='" +
                Server.MapPath(@"~/Aplicacion/Archivos/" + fuImagen.FileName) +
                "';Extended Properties='Excel 8.0; HDR=NO; IMEX=1'";

            try
            {
                using (OleDbConnection conn = new OleDbConnection(cadena))
                {
                    conn.Open();
                    //obtenemos el nombre de la primer hoja del archivo de excel
                    dtHoja = conn.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null);

                    foreach (DataRow row in dtHoja.Rows)
                    {
                        hoja = row["TABLE_NAME"].ToString();
                    }

                    //generamos el DataTable para leer el archivo
                    dt = new DataTable();

                    //hacemos la consulta a la hoja
                    using (OleDbCommand cmd = new OleDbCommand("SELECT * FROM [" + hoja + "]", conn))
                    {
                        using (OleDbDataAdapter da = new OleDbDataAdapter(cmd))
                        {
                            da.Fill(dt);
                        }
                    }
                }

                InsertarUsuarioExcel(dt);
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "falla", "fallaExcel()", true);
            }
        }
    }

    internal void InsertarUsuarioExcel(DataTable dt)
    {
        Usuario usuario = new Usuario();
        // ArrayList para almacenar los nombres de los usuarios que no se insertaron
        List<string> noInsertados = new List<string>();

        // Recorremos el contenido del DataTable
        for (int i = 1; i < dt.Rows.Count - 1; i++)
        {
            // Se obtienen los datos necesarios
            usuario.planta = dt.Rows[i][0].ToString();
            usuario.sexo = dt.Rows[i][1].ToString();
            usuario.categoria = dt.Rows[i][2].ToString();
            usuario.numeroEmpleado = dt.Rows[i][3].ToString();
            usuario.nombre = dt.Rows[i][4].ToString();
            usuario.supervisor = dt.Rows[i][5].ToString();
            usuario.puesto = dt.Rows[i][6].ToString();
            usuario.mesingreso = dt.Rows[i][7].ToString();
            usuario.tag_id = dt.Rows[i][8].ToString();
            if (Session["id"] != null)
            {
                usuario.idUsuarioAlta = int.Parse(Session["id"].ToString());
            }
            usuario.nombreArchivo = Server.MapPath("~/Aplicacion/Archivos/") + rdbList1.SelectedValue;

            if (!usuario.existeNombre() && !string.IsNullOrEmpty(dt.Rows[i][4].ToString()))
            {
                usuario.InsertarUsuarioExcel();
            }
            else
            {
                noInsertados.Add(usuario.nombre);
            }
        }

        // Concatenamos los nombres en un string separado por comas
        string nombresNoInsertados = string.Join(",", noInsertados);

        // Pasamos el string al script de JavaScript
        ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Carga", "carga('" + nombresNoInsertados + "');", true);
    }
    
}