using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;             // Para StackTrace y StackFrame
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions; // Para parsear ex.Message
using System.Web;
using System.Web.Configuration;        // Para CustomErrorsSection

/// <summary>
/// Módulo HTTP que captura excepciones de la aplicación,
/// registra todos los detalles en la base de datos y
/// empaqueta la información clave en HttpContext.Items["ErrorDetails"]
/// para mostrarla luego en Error.aspx con Bootstrap.
/// Compatible con C# 5.
/// </summary>
public class ErrorLoggingModule : IHttpModule
{
    public void Init(HttpApplication context)
    {
        // Nos suscribimos al evento de error global
        context.Error += OnError;
    }

    public void Dispose() { }

    /// <summary>
    /// Handler que se ejecuta cuando ocurre una excepción no controlada.
    /// Decide si mostrar la pantalla amarilla (YSoD) o interceptar,
    /// guarda detalles en Items, registra en BD y redirige a Error.aspx.
    /// </summary>
    private void OnError(object sender, EventArgs e)
    {
        HttpApplication app = (HttpApplication)sender;
        HttpContext ctx     = app.Context;
        Exception ex        = ctx.Server.GetLastError();

        // 1) Leemos el modo de customErrors en web.config
        CustomErrorsSection section = 
            (CustomErrorsSection)WebConfigurationManager
                .GetSection("system.web/customErrors");
        bool showDetailed =
            section.Mode == CustomErrorsMode.Off ||
           (section.Mode == CustomErrorsMode.RemoteOnly && ctx.Request.IsLocal);

        if (showDetailed)
        {
            // Dejar pasar al ASP.NET YSoD estándar
            return;
        }

        // 2) Extraer fichero y línea (intenta PDBs; si no, parsea ex.Message)
        string fileName = null;
        int    lineNumber = 0;
        StackTrace trace = new StackTrace(ex, true);
        StackFrame frame = null;
        StackFrame[] frames = trace.GetFrames();
        if (frames != null)
        {
            foreach (StackFrame f in frames)
            {
                if (f.GetFileLineNumber() > 0)
                {
                    frame = f;
                    break;
                }
            }
            if (frame == null && frames.Length > 0)
                frame = frames[0];
        }
        if (frame != null)
        {
            fileName   = frame.GetFileName();
            lineNumber = frame.GetFileLineNumber();
        }
        // Fallback: extraer archivo y línea de ex.Message (para errores de compilación)
        if (string.IsNullOrEmpty(fileName) || lineNumber == 0)
        {
            Match m = Regex.Match(
                ex.Message,
                @"^(.+\.\w+)\((\d+)\)",
                RegexOptions.Singleline);
            if (m.Success)
            {
                fileName = m.Groups[1].Value;
                int temp;
                if (int.TryParse(m.Groups[2].Value, out temp))
                    lineNumber = temp;
            }
        }

        // 3) Empaquetar datos para mostrar en Error.aspx
        var details = new Dictionary<string, object>();
        details["ExceptionType"] = ex.GetType().FullName;
        details["Message"]       = ex.Message;
        details["FileName"]      = fileName;
        details["LineNumber"]    = lineNumber;
        details["StackTrace"]    = ex.StackTrace;
        details["Url"]           = ctx.Request.Url.AbsoluteUri;
        details["HttpMethod"]    = ctx.Request.HttpMethod;
        // Se puede añadir más campos si se desea...
        ctx.Items["ErrorDetails"] = details;

        // 4) Registrar en base de datos
        try
        {
            LogToDatabase(ex, fileName, lineNumber, ctx);
        }
        catch
        {
            // Silencioso: no interrumpimos la aplicación si falla el log
        }

        // 5) Limpiar el error y transferir a la página de error amigable
        ctx.Server.ClearError();
        ctx.Server.Transfer("~/Error.aspx", preserveForm: false);
    }

    /// <summary>
    /// Inserta un registro en la tabla dbo.ApplicationErrorLog
    /// con todos los metadatos y contexto HTTP.
    /// </summary>
    private void LogToDatabase(
        Exception ex,
        string fileName,
        int lineNumber,
        HttpContext ctx)
    {
        const string sql = @"
INSERT INTO dbo.ApplicationErrorLog
  (ExceptionType, ExceptionSource, Message, InnerException, StackTrace,
   FileName, LineNumber,
   Url, HttpMethod, Referer, QueryString, FormData,
   UserData, SessionId, UserHostAddress, UserAgent,
   AppVersion, MachineName)
VALUES
  (@type, @source, @msg, @inner, @stack,
   @file, @line,
   @url, @method, @referer, @qs, @form,
   @userData, @sess, @ip, @ua,
   @appver, @machine);";

        string cs = ConfigurationManager
            .ConnectionStrings["conexion"].ConnectionString;

        using (SqlConnection cn = new SqlConnection(cs))
        using (SqlCommand    cmd = new SqlCommand(sql, cn))
        {
            // Parámetros de excepción
            AddParam(cmd, "@type",   SqlDbType.NVarChar, 200, ex.GetType().FullName);
            AddParam(cmd, "@source", SqlDbType.NVarChar, 500, ex.Source);
            AddParam(cmd, "@msg",    SqlDbType.NVarChar, -1,  ex.Message);
            AddParam(cmd, "@inner",  SqlDbType.NVarChar, -1,  FlattenInnerExceptions(ex));
            AddParam(cmd, "@stack",  SqlDbType.NVarChar, -1,  ex.StackTrace);

            // Parámetros de archivo y línea
            AddParam(cmd, "@file", SqlDbType.NVarChar, 500, fileName);
            AddParam(cmd, "@line", SqlDbType.Int,     0,   lineNumber);

            // Contexto HTTP
            AddParam(cmd, "@url",    SqlDbType.NVarChar, -1, ctx.Request.Url.AbsoluteUri);
            AddParam(cmd, "@method", SqlDbType.NVarChar, 10, ctx.Request.HttpMethod);

            string referer = null;
            if (ctx.Request.UrlReferrer != null)
                referer = ctx.Request.UrlReferrer.AbsoluteUri;
            AddParam(cmd, "@referer", SqlDbType.NVarChar, -1, referer);

            string qs = null;
            if (ctx.Request.QueryString != null && ctx.Request.QueryString.Count > 0)
                qs = ctx.Request.QueryString.ToString();
            AddParam(cmd, "@qs", SqlDbType.NVarChar, -1, qs);

            AddParam(cmd, "@form", SqlDbType.NVarChar, -1, BuildFormData(ctx));

            // Cookies de usuario
            AddParam(cmd, "@userData", SqlDbType.NVarChar, -1, BuildUserData(ctx));

            // Sesión ASP.NET
            string sess = null;
            if (ctx.Session != null)
                sess = ctx.Session.SessionID;
            AddParam(cmd, "@sess", SqlDbType.NVarChar, 100, sess);

            // Cliente y entorno
            AddParam(cmd, "@ip",   SqlDbType.NVarChar, 50,  ctx.Request.UserHostAddress);
            AddParam(cmd, "@ua",   SqlDbType.NVarChar, 500, ctx.Request.UserAgent);

            string appVer = Assembly.GetExecutingAssembly()
                                    .GetName().Version.ToString();
            AddParam(cmd, "@appver",  SqlDbType.NVarChar, 50,  appVer);
            AddParam(cmd, "@machine", SqlDbType.NVarChar, 200, Environment.MachineName);

            cn.Open();
            cmd.ExecuteNonQuery();
        }
    }

    /// <summary>
    /// Helper para agregar parámetros de forma concisa.
    /// </summary>
    private void AddParam(
        SqlCommand cmd,
        string name,
        SqlDbType type,
        int size,
        object value)
    {
        SqlParameter p = cmd.Parameters.Add(name, type, size);
        p.Value = (value ?? DBNull.Value);
    }

    /// <summary>
    /// Concatena todas las InnerException en un único string.
    /// </summary>
    private string FlattenInnerExceptions(Exception ex)
    {
        if (ex.InnerException == null)
            return null;

        StringBuilder sb = new StringBuilder();
        Exception inner = ex.InnerException;
        while (inner != null)
        {
            sb.AppendLine(inner.ToString());
            inner = inner.InnerException;
            if (inner != null)
                sb.AppendLine("--- Next InnerException ---");
        }
        return sb.ToString();
    }

    /// <summary>
    /// Construye un string "clave=valor&..." con todos los campos de Request.Form.
    /// </summary>
    private string BuildFormData(HttpContext ctx)
    {
        if (!string.Equals(ctx.Request.HttpMethod, "POST", StringComparison.OrdinalIgnoreCase)
            || ctx.Request.Form == null
            || ctx.Request.Form.Count == 0)
        {
            return null;
        }

        StringBuilder sb = new StringBuilder();
        foreach (string key in ctx.Request.Form.AllKeys)
        {
            if (sb.Length > 0) sb.Append('&');
            sb.AppendFormat("{0}={1}", key, ctx.Request.Form[key]);
        }
        return sb.ToString();
    }

    /// <summary>
    /// Extrae los valores de las cookies "app" y "login" si existen.
    /// </summary>
    private string BuildUserData(HttpContext ctx)
    {
        string[] cookieNames = new string[] { "app", "login" };
        StringBuilder sb = new StringBuilder();
        foreach (string name in cookieNames)
        {
            HttpCookie c = ctx.Request.Cookies[name];
            if (c != null)
            {
                if (sb.Length > 0) sb.Append('&');
                sb.AppendFormat("{0}={1}", name, c.Value);
            }
        }
        return sb.Length > 0 ? sb.ToString() : null;
    }
}
