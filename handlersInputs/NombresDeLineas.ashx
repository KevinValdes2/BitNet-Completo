<%@ WebHandler Language="C#" Class="NombresDeLineas" %>

using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web;
using System.Web.Script.Serialization;

public class NombresDeLineas : IHttpHandler {
    
    public void ProcessRequest (HttpContext context) {
        string term = context.Request["term"] ?? "";
        List<string> listaClaves = new List<string>();
        string cadena = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;

        using (SqlConnection conn = new SqlConnection(cadena))
        {
            conn.Open();
            SqlCommand cmd = new SqlCommand(@"
            SELECT CONCAT(linea, ', ', 
                          CASE 
                              WHEN lado = 'Izquierdo' THEN 'LH'
                              WHEN lado = 'Derecho' THEN 'RH'
                              ELSE lado
                          END) AS linea
            FROM Linea 
            WHERE linea LIKE @linea + '%' 
            ORDER BY linea", conn);


            cmd.Parameters.Add(new SqlParameter("@linea", term));
            SqlDataReader reader = cmd.ExecuteReader();

            if (reader.HasRows)
            {
                while (reader.Read())
                {
                    listaClaves.Add(reader["linea"].ToString());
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