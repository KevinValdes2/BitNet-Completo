<%@ WebHandler Language="C#" Class="Handler" %>
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web;
using System.Web.Script.Serialization;

public class Handler : IHttpHandler {

    public void ProcessRequest (HttpContext context)
    {
        string term = context.Request["term"] ?? "";
        List<string> listaClaves = new List<string>();
        string cadena = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;

        using (SqlConnection conn = new SqlConnection(cadena))
        {
            conn.Open();
            using (SqlCommand cmd = new SqlCommand("SELECT Clave FROM Cliente WHERE Clave LIKE @clave + '%' ORDER BY Clave", conn))
            {
                cmd.Parameters.Add(new SqlParameter("@clave", term));
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            listaClaves.Add(reader["Clave"].ToString());
                        }
                    }
                }
            }
            JavaScriptSerializer js = new JavaScriptSerializer();
            context.Response.Write(js.Serialize(listaClaves));
        }
    }

    public bool IsReusable {
        get {
            return false;
        }
    }

}