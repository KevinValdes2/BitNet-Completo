using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Web.Services;
using System.Web.UI;

public partial class Departamentos : System.Web.UI.Page
{
    Departamento departamento;

    protected void Page_Load(object sender, EventArgs e)
    {
        departamento = new Departamento();

        if (!IsPostBack)
        {
            // Codigo que se ejecuta solo la primera vez que se carga la pagina (si es necesario)
        }
    }

    protected void AgregarLbtn_Click(object sender, EventArgs e)
    {
        LimpiarFormulario();
    }

    protected void GuardarLbtn_Click(object sender, EventArgs e)
    {
        try
        {
            // Obtener el valor del formulario
            string nombreDepartamento = txtDepartamento.Value.Trim();

            // Validaciones basicas
            if (string.IsNullOrEmpty(nombreDepartamento))
            {
                // Mostrar error si el campo esta vacio
                lblError.Visible = true;
                lblError.Text = "Por favor, ingrese el nombre del departamento.";
                return;
            }

            departamento.DepartamentoNombre = nombreDepartamento;

            if (string.IsNullOrEmpty(idDepartamentoMod.Value)) // Si el campo esta vacio, es un nuevo registro
            {
                departamento.Insertar();
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Guardar", "alert('Departamento agregado con exito.')", true);
            }
            else
            {
                departamento.ID = int.Parse(idDepartamentoMod.Value); // Asignar el ID para modificar
                departamento.Actualizar();
                ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Actualizar", "alert('Departamento actualizado con exito.')", true);
            }

            LimpiarFormulario(); // Limpiar el formulario despues de guardar
        }
        catch (Exception ex)
        {
            lblError.Visible = true;
            lblError.Text = "Error al guardar el departamento: " + ex.Message;
        }
    }

    protected void EliminarLbtn_Click(object sender, EventArgs e)
    {
        try
        {
            departamento.ID = int.Parse(idDepartamentoMod.Value);

            // Eliminar el departamento
            departamento.Eliminar();
            ScriptManager.RegisterStartupScript(Page, Page.GetType(), "Eliminar", "alert('Departamento eliminado con exito.')", true);

            LimpiarFormulario();
        }
        catch (Exception ex)
        {
            lblError.Visible = true;
            lblError.Text = "Error al eliminar el departamento: " + ex.Message;
        }
    }

    [WebMethod]
    public static List<Departamento> GetDepartamentoMod(long ids)
    {
        try
        {
            using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["conexion"].ConnectionString))
            {
                List<Departamento> departamentos = new List<Departamento>();
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT * FROM Departamento WHERE ID = @id", conn))
                {
                    cmd.Parameters.Add(new SqlParameter("@id", ids));

                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            departamentos.Add(new Departamento
                            {
                                ID = int.Parse(reader["ID"].ToString()),
                                DepartamentoNombre = reader["Departamento"].ToString()
                            });
                        }
                    }
                    return departamentos;
                }
            }
        }
        catch (Exception ex) { throw ex; }
    }

    private void LimpiarFormulario()
    {
        txtDepartamento.Value = string.Empty;
        idDepartamentoMod.Value = string.Empty;
        lblError.Text = string.Empty;
        lblError.Visible = false;
    }
}
