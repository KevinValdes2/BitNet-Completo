using System;
using System.Collections.Generic;
using System.Linq;

// Clase no estática para representar una versión
public class VersionProyecto
{
    public string Numero { get; set; }
    public string Titulo { get; set; }
    public string Descripcion { get; set; }
    public string Fecha { get; set; }
    public bool EsActual { get; set; }
}

// Clase estática para gestionar las versiones
public static class GestorVersiones
{
    // Lista de versiones (simulada)
    private static List<VersionProyecto> _versiones = new List<VersionProyecto>
    {
        new VersionProyecto { Numero = "v7.10.2711", Titulo = "Version Actual", Descripcion = "271124 Modulo de validacion de stdpack.", Fecha = "27/11/2024", EsActual = true },
        new VersionProyecto { Numero = "v7.9.2411", Titulo = "Version 2", Descripcion = "241124 Modulo de detalles de produccion", Fecha = "12/12/2024", EsActual = false },
        new VersionProyecto { Numero = "v7.8.2311", Titulo = "Version 3", Descripcion = "231124 Reporte de etiquetas correctas", Fecha = "", EsActual = false }
    };

    // Obtener la versión actual
    public static VersionProyecto ObtenerVersionActual()
    {
        return _versiones.FirstOrDefault(v => v.EsActual);
    }

    // Cambiar la versión actual
    public static void CambiarVersionActual(string numeroVersion)
    {
        // Desmarcar la versión actual
        var versionActual = _versiones.FirstOrDefault(v => v.EsActual);
        if (versionActual != null)
        {
            versionActual.EsActual = false;
        }

        // Marcar la nueva versión como actual
        var nuevaVersionActual = _versiones.FirstOrDefault(v => v.Numero == numeroVersion);
        if (nuevaVersionActual != null)
        {
            nuevaVersionActual.EsActual = true;
        }
    }

    // Obtener todas las versiones
    public static List<VersionProyecto> ObtenerTodasLasVersiones()
    {
        return _versiones;
    }
}