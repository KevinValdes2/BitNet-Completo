using System;
using System.IO;
using System.Web;
using System.Web.UI;
using System.Data;

public partial class Aplicacion_SubProceso : System.Web.UI.Page
{
    // Clase auxiliar para transportar los datos de la etiqueta
    private class EtiquetaData
    {
        public string NParte { get; set; }
        public string Orden { get; set; }
        public int Consecutivo { get; set; }
    }
    public enum AudioEstado
    {
        Correcto,
        Error,
        Alerta
    }
    
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Request.Cookies["app"] == null)
        {
            RedirectToLogin();
            return;
        }

        if (!IsPostBack)
        {
            txtBarcode.Focus();
        }
    }
    
    protected void validarEtiqueta(object sender, EventArgs e)
    {
        string codigo = txtBarcode.Text.Trim();
        if (string.IsNullOrEmpty(codigo))
        {
            MostrarMensaje("El código está vacío.");
            EjecutarReproduccionAudio(AudioEstado.Error);
            return;
        }
        
        // Parsear y validar el código de la etiqueta.
        EtiquetaData etiqueta;
        if (!TryParseEtiqueta(codigo, out etiqueta))
        {
            MostrarMensaje(string.Format("Formato inválido. Etiqueta leída: {0}", codigo));
            EjecutarReproduccionAudio(AudioEstado.Error);
            return;
        }
        
        // Validar parámetros necesarios: idLinea e idUsuario.
        int idLinea;
        if (!int.TryParse(Request.QueryString["ln"], out idLinea))
        {
            MostrarMensaje(string.Format("ID de línea inválido en la URL. Etiqueta leída: {0}", codigo));
            EjecutarReproduccionAudio(AudioEstado.Error);
            return;
        }
        
        int idUsuario = GetUserIdFromCookie();
        if (idUsuario <= 0)
        {
            MostrarMensaje(string.Format("ID de usuario inválido en la cookie. Etiqueta leída: {0}", codigo));
            EjecutarReproduccionAudio(AudioEstado.Error);
            return;
        }
        
        SubProceso claseSubProceso = new SubProceso();
        int subProceso = claseSubProceso.getSubProcesoLinea(idLinea);
        
        // Obtener el estatus de la orden y la cantidad de la orden
        string estatusOrden = string.Empty;
        int cantidadOrden = 0;
        DataRow filaOrden = claseSubProceso.getInfoToOrdenByNorden(etiqueta.Orden);
        if (filaOrden != null)
        {
            estatusOrden = filaOrden["estatus"].ToString();
            int.TryParse(filaOrden["cantidad"].ToString(), out cantidadOrden);
        }
        
        // Obtener información del producto de forma centralizada.
        int stdPackValue;
        string descripcionProducto;
        if (!TryObtenerInfoProducto(etiqueta.NParte, out stdPackValue, out descripcionProducto))
        {
            MostrarMensaje(string.Format("No se encontró información para el producto. Etiqueta leída: {0}", codigo));
            EjecutarReproduccionAudio(AudioEstado.Error);
            return;
        }
        
        // Verificar que el stdPackValue no sea 0 para evitar división por cero
        if (stdPackValue == 0)
        {
            MostrarMensaje(string.Format("Error: El valor del Estandar Pack es 0, no se puede continuar con el proceso. Etiqueta leída: {0}", codigo));
            EjecutarReproduccionAudio(AudioEstado.Error);
            return;
        }
        
        // Verificar si la etiqueta existe y actualizar
        if (claseSubProceso.existeEtiqueta(subProceso, idUsuario, etiqueta.Orden, etiqueta.Consecutivo) > 0)
        {
            int filasAfectadas = claseSubProceso.updateSubProceso(subProceso, idUsuario, etiqueta.Orden, etiqueta.Consecutivo);
            if (filasAfectadas > 0)
            {
                escribirBanScann(etiqueta.Orden, etiqueta.NParte, etiqueta.Consecutivo.ToString());
                int piezasValidadas = claseSubProceso.piezasValidadasByOrden(etiqueta.Orden);
                int piezasParciales = piezasValidadas % stdPackValue;
                if (piezasParciales == 0)
                {
                    ImprimirStdPack(etiqueta.NParte, etiqueta.Orden);
                }
                if (cantidadOrden == piezasValidadas)
                {
                    ImprimirStdPack(etiqueta.NParte, etiqueta.Orden);
                }
                
                MostrarMensaje(string.Format("Registro actualizado correctamente. Etiqueta leída: {0}", codigo));
                EjecutarReproduccionAudio(AudioEstado.Correcto);
            }
            else
            {
                MostrarMensaje(string.Format("No se encontró registro para actualizar. Etiqueta leída: {0}", codigo));
                EjecutarReproduccionAudio(AudioEstado.Error);
            }
        }
        else
        {
            MostrarMensaje(string.Format("Etiqueta no existe o ya fue procesada. Etiqueta leída: {0}", codigo));
            EjecutarReproduccionAudio(AudioEstado.Alerta);
        }
    }
    
    /// <summary>
    /// Parsea el código de la etiqueta y retorna un objeto con la información.
    /// </summary>
    private bool TryParseEtiqueta(string codigo, out EtiquetaData data)
    {
        data = null;
        string[] partes = codigo.Split('/');
        if (partes.Length != 3)
            return false;
            
        string nParte = partes[0];
        string orden = partes[1];
        string consecutivoStr = partes[2];
        
        if (consecutivoStr.StartsWith("p", StringComparison.OrdinalIgnoreCase))
        {
            consecutivoStr = consecutivoStr.Substring(1);
        }
        
        int consecutivo;
        if (!int.TryParse(consecutivoStr, out consecutivo))
            return false;
            
        data = new EtiquetaData { NParte = nParte, Orden = orden, Consecutivo = consecutivo };
        return true;
    }
    
    /// <summary>
    /// Obtiene la información del producto a partir del nParte.
    /// </summary>
    private bool TryObtenerInfoProducto(string nParte, out int stdPackValue, out string descripcion)
    {
        stdPackValue = 0;
        descripcion = string.Empty;
        Producto producto = new Producto();
        string resultado = producto.getInfoToStdPackByNParte(nParte);
        if (string.IsNullOrEmpty(resultado))
            return false;
            
        string[] datosProducto = resultado.Split('|');
        if (datosProducto.Length > 0)
        {
            if (!int.TryParse(datosProducto[0], out stdPackValue))
                return false;
        }
        if (datosProducto.Length > 1)
        {
            descripcion = datosProducto[1];
        }
        return true;
    }
    
    private int GetUserIdFromCookie()
    {
        HttpCookie cookie = Request.Cookies["app"];
        if (cookie == null)
        {
            RedirectToLogin();
            return -1;
        }
        var cookieValues = HttpUtility.ParseQueryString(cookie.Value);
        int id;
        return int.TryParse(cookieValues["id"], out id) ? id : -1;
    }
    
    private void escribirBanScann(string orden, string nParte, string consecutivo)
    {
        try
        {
            Sistema sistemaConfig = new Sistema();
            sistemaConfig.buscarConfiguracionesERP();
            string rutaCarpeta = sistemaConfig.pathERP;
            string searchPattern = string.Format("BNScan_{0}_*.txt", orden);
            string[] archivosExistentes = Directory.GetFiles(rutaCarpeta, searchPattern);
            string filePath;
            
            if (archivosExistentes.Length > 0)
                filePath = archivosExistentes[0];
            else
            {
                string fecha = DateTime.Now.ToString("yyyyMMdd");
                string nombreArchivoERP = string.Format("BNScan_{0}_{1}.txt", orden, fecha);
                filePath = Path.Combine(rutaCarpeta, nombreArchivoERP);
            }
            
            SubProceso claseSubProceso = new SubProceso();
            string descripcionNParte = claseSubProceso.descripcionDeNparteByClave(nParte);
            
            string templateERP = obtenerTemplateERP();
            templateERP = templateERP.Replace("@ProdOrderNumber", orden)
                                     .Replace("@PartNumber", nParte)
                                     .Replace("@PartDescription", descripcionNParte)
                                     .Replace("@Quantity", "1")
                                     .Replace("@ConsecutivePiece", consecutivo)
                                     .Replace("@IsScrap", "0");
                                     
            if (File.Exists(filePath))
                File.AppendAllText(filePath, templateERP + Environment.NewLine);
            else
                File.WriteAllText(filePath, templateERP + Environment.NewLine);
        }
        catch (Exception ex)
        {
            lblAnuncio.Text = string.Format("Error al escribir el archivo: {0}", ex.Message);
        }
    }
    
    // Clase auxiliar para transportar los datos necesarios para la impresión de StdPack.
    private class StdPackData
    {
        public int IdLinea { get; set; }
        public DateTime FechaAjustada { get; set; }
        public int StdPackValue { get; set; }
        public string Descripcion { get; set; }
        public int PiezasValidadas { get; set; }
        public int TotalCajas { get; set; }
        public int PiezasParciales { get; set; }
        public string ImpresoraMaster { get; set; }
        public string LadoProducto { get; set; }
        public string Usuario { get; set; }
        public string NumeroEmpleado { get; set; }
    }
    
    /// <summary>
    /// Prepara los datos necesarios para la impresión de StdPack.
    /// </summary>
    private bool PrepararDatosStdPack(string nParte, string orden, out StdPackData data)
    {
        data = null;
        int idLinea;
        if (!int.TryParse(Request.QueryString["ln"], out idLinea))
            return false;
            
        Configuracion config = new Configuracion();
        SubProceso claseSubProceso = new SubProceso();
        Linea linea = new Linea();
        
        int ajusteHoras = config.obtenerAjusteDeHoras();
        DateTime fechaSistema = DateTime.Now;
        DateTime fechaAjustada = fechaSistema.AddHours(ajusteHoras);
        
        int stdPackValue;
        string descripcion;
        if (!TryObtenerInfoProducto(nParte, out stdPackValue, out descripcion))
            return false;
            
        int piezasValidadas = claseSubProceso.piezasValidadasByOrden(orden);
        int totalCajas = (int)Math.Ceiling((double)piezasValidadas / stdPackValue);
        int piezasParciales = piezasValidadas % stdPackValue;
        
        string impresoraMaster = linea.ObtenerImpresoraMasterByIdLinea(idLinea);
        linea.id = idLinea;
        linea.buscar();
        string ladoProducto = (linea.lado == "derecho") ? "RH" : "LH";
        
        int idUsuario;
        if (!int.TryParse(Request.Cookies["app"]["id"], out idUsuario))
            return false;
            
        Usuario usuarioObj = new Usuario();
        usuarioObj.obtenerDatosUsuario(idUsuario);
        string usuario = Request.Cookies["app"]["usuario"];
        string numeroEmpleado = usuarioObj.numeroEmpleado;
        
        data = new StdPackData
        {
            IdLinea = idLinea,
            FechaAjustada = fechaAjustada,
            StdPackValue = stdPackValue,
            Descripcion = descripcion,
            PiezasValidadas = piezasValidadas,
            TotalCajas = totalCajas,
            PiezasParciales = piezasParciales,
            ImpresoraMaster = impresoraMaster,
            LadoProducto = ladoProducto,
            Usuario = usuario,
            NumeroEmpleado = numeroEmpleado
        };
        return true;
    }
    
    /// <summary>
    /// Reemplaza los tokens de la plantilla utilizando los datos preparados.
    /// </summary>
    private string ReemplazarTokensPlantilla(string plantilla, string nParte, string orden, StdPackData data)
    {
        string stdPackReemplazo = (data.PiezasParciales == 0) ? data.StdPackValue.ToString() : data.PiezasParciales.ToString();
        plantilla = plantilla.Replace("@stdPack", stdPackReemplazo)
                             .Replace("@Usuario", data.Usuario)
                             .Replace("@impresoraNombre", data.ImpresoraMaster)
                             .Replace("@nParte", nParte)
                             .Replace("@DescripcionProducto", data.Descripcion)
                             .Replace("@fechaImp", data.FechaAjustada.ToString())
                             .Replace("@serialBox", data.FechaAjustada.ToString("MMddyy") + data.TotalCajas.ToString())
                             .Replace("@ladoProducto", data.LadoProducto)
                             .Replace("@NumeroEmpleado", data.NumeroEmpleado);
        return plantilla;
    }
    
    /// <summary>
    /// Genera el nombre del archivo de impresión.
    /// </summary>
    private string GenerarNombreArchivo(string nParte, string orden, StdPackData data)
    {
        string nombreArchivo = string.Format("s{0}-{1}-{2}{3}", nParte, orden, data.FechaAjustada.ToString("ddMMyy"), data.TotalCajas);
        return nombreArchivo.Replace(":", "--").Replace("/", "--");
    }
    
    /// <summary>
    /// Guarda el documento para impresión en el servidor.
    /// </summary>
    internal void guardarDocumentoParaImpresionStdPack(string contenido, string nombreArchivo)
    {
        Sistema cSistema = new Sistema();
        cSistema.buscarConfiguracionesImpresión();
        string rutaCarpeta = cSistema.pathCarpetaImpresiones;
        string rutaArchivo = Path.Combine(rutaCarpeta, nombreArchivo);
        try
        {
            File.WriteAllText(rutaArchivo, contenido);
            Response.Write("El archivo se ha guardado correctamente.");
        }
        catch (Exception ex)
        {
            Response.Write("Error al guardar el archivo: " + ex.Message);
        }
    }
    
    /// <summary>
    /// Obtiene el template ERP desde el archivo de plantillas.
    /// </summary>
    internal string obtenerTemplateERP()
    {
        string templatePath = Server.MapPath(@"templates\individualReportERP.txt");
        return File.ReadAllText(templatePath);
    }
    
    private void LimpiarCampo()
    {
        txtBarcode.Text = string.Empty;
        txtBarcode.Focus();
    }
    
    private void MostrarMensaje(string mensaje)
    {
        lblAnuncio.Text = mensaje;
        LimpiarCampo();
    }
    
    private void RedirectToLogin()
    {
        Response.Redirect("Login.aspx?ln=" + Request.QueryString["ln"]);
    }
    
    protected void txtBarcode_TextChanged(object sender, EventArgs e)
    {
        lblAnuncio.Text = txtBarcode.Text;
    }
    
    protected void btnCancelar_Click(object sender, EventArgs e)
    {
        Response.Redirect("QR.aspx?ln=" + Request.QueryString["ln"]);
    }
    
    /// <summary>
    /// Prepara los datos, reemplaza tokens y genera el archivo de impresión.
    /// </summary>
    internal void ImprimirStdPack(string nParte, string orden)
    {
        StdPackData data;
        if (!PrepararDatosStdPack(nParte, orden, out data))
            return;
        
        string plantilla;
        string rutaPlantilla = Server.MapPath(@"zpl\StdPack2.txt");
        using (StreamReader reader = new StreamReader(rutaPlantilla))
        {
            plantilla = reader.ReadToEnd();
        }
        
        plantilla = ReemplazarTokensPlantilla(plantilla, nParte, orden, data);
        string nombreArchivo = GenerarNombreArchivo(nParte, orden, data);
        guardarDocumentoParaImpresionStdPack(plantilla, nombreArchivo + ".DD");
    }

    // Método que mapea el estado a un archivo de audio y ejecuta la reproducción
    public void EjecutarReproduccionAudio(AudioEstado estado)
    {
        // Puedes usar un switch para mapear cada estado a su respectivo archivo
        string nombreAudio = "";
        switch (estado)
        {
            case AudioEstado.Correcto:
                nombreAudio = "correct.mp3";
                break;
            case AudioEstado.Error:
                nombreAudio = "error.mp3";
                break;
            case AudioEstado.Alerta:
                nombreAudio = "error.mp3";
                break;
            default:
                throw new ArgumentOutOfRangeException("estado", "Estado de audio no soportado");
        }

        // Construimos la llamada a la función JavaScript sin interpolación
        string script = string.Format("reproducirAudio('{0}');", nombreAudio);
        // Inyectamos el script para que se ejecute en el cliente
        ScriptManager.RegisterStartupScript(this, this.GetType(), "ReproducirAudio", script, true);
    }
}
