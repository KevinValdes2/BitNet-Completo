using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;

/// <summary>
/// Descripción breve de Presencia
/// </summary>
public class Presencia
{

    private string cadena;
    private string comando;
    public Presencia()
    {
        cadena = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;
        //
    }
    //
    public int Tpresencia (int pres)
    {

        return pres;
    }


}