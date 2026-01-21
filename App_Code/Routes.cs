// App_Code/Routes.cs

using System;

/// <summary>
/// Representa la ruta de una página, con su título y su URL virtual.
/// </summary>
public class PageRoute
{
    // Propiedades de solo lectura (private set) para compatibilidad con C#5
    public string Title { get; private set; }
    public string Url   { get; private set; }

    public PageRoute(string title, string url)
    {
        Title = title;
        Url   = url;
    }
}

/// <summary>
/// Centraliza todas las rutas y títulos de páginas de la aplicación.
/// </summary>
public static class Routes
{
    public static class Catalogos
    {
        public static readonly PageRoute Ordenes        = new PageRoute("Órdenes",                    "~/CatalogoOrdenes.aspx");
        public static readonly PageRoute Productos      = new PageRoute("Productos",                  "~/Productos.aspx");
        public static readonly PageRoute Clientes       = new PageRoute("Clientes",                   "~/Clientes.aspx");
        public static readonly PageRoute Lineas         = new PageRoute("Línea",                      "~/Lineas.aspx");
        public static readonly PageRoute Moldes         = new PageRoute("Moldes",                     "~/Moldes.aspx");
        public static readonly PageRoute Unidades       = new PageRoute("Unidades",                   "~/Unidades.aspx");
        public static readonly PageRoute Scrap          = new PageRoute("Scrap",                      "~/Scrap.aspx");
        public static readonly PageRoute TiemposMuertos = new PageRoute("Tiempos Muertos", "~/TiemposM.aspx");
        public static readonly PageRoute CodigosTM      = new PageRoute("Códigos de tiempos muertos", "~/TiemposMuertosCodigos.aspx");
        public static readonly PageRoute Alertas        = new PageRoute("Alertas",                     "~/Alerta.aspx");
    }

    public static class Reportes
    {
        public static readonly PageRoute HoraXHora        = new PageRoute("Hora por hora",        "~/Reporteo/ReporteHoraXHora.aspx");
        public static readonly PageRoute Produccion       = new PageRoute("Producción",           "~/Reporteo/ReporteProduccion.aspx");
        public static readonly PageRoute DashboardOrdenes = new PageRoute("Reporte de Órdenes",    "~/Reporteo/DashboardOrdenes.aspx");
        public static readonly PageRoute Lineas           = new PageRoute("Líneas",               "~/ReportesLineas.aspx");
        public static readonly PageRoute TodasLineas      = new PageRoute("Todas las líneas",     "~/AllReporteLineas.aspx");
        public static readonly PageRoute ReporteScrap     = new PageRoute("Reporte de Scrap",    "~/ReporteScrap.aspx");
        public static readonly PageRoute EtiquetasOk      = new PageRoute("Etiquetas Correctas",  "~/ReporteEtiquetasCorrectas.aspx");
        public static readonly PageRoute FTQ              = new PageRoute("FTQ",                  "~/ReporteFTQ.aspx");
        public static readonly PageRoute OrdenesParciales = new PageRoute("Órdenes Parciales",    "~/ReporteOParcial.aspx");
        public static readonly PageRoute RpteOrdenes      = new PageRoute("Reporte Órdenes",      "~/RpteOrdenes.aspx");
        public static readonly PageRoute ValidacionHU     = new PageRoute("Validación HU",        "~/ReporteValidacionHU.aspx");
    }

    public static class Administracion
    {
        public static readonly PageRoute Usuarios       = new PageRoute("Usuarios",      "~/Usuarios.aspx");
        public static readonly PageRoute Departamentos  = new PageRoute("Departamentos", "~/Departamentos.aspx");
        public static readonly PageRoute Perfiles       = new PageRoute("Perfiles",  "~/Administracion/Perfiles.aspx");
        public static readonly PageRoute Permisos       = new PageRoute("Permisos",  "~/Administracion/Permisos.aspx");
        public static readonly PageRoute Notificacion   = new PageRoute("Notificaciones", "~/Notificacion.aspx");
        public static readonly PageRoute Sistema        = new PageRoute("Sistema", "~/Configuracion.aspx");
        public static readonly PageRoute Versiones      = new PageRoute("Versiones", "~/MostrarVersiones.aspx");
        public static readonly PageRoute Importar       = new PageRoute("Importar Datos", "~/Importar.aspx");
    }

    public static class General
    {
        public static readonly PageRoute Home  = new PageRoute("Inicio", "~/Default.aspx");
        public static readonly PageRoute Login = new PageRoute("Login", "~/Login.aspx");
    }
}
