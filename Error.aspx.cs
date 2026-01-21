using System;
using System.Collections.Generic;
using System.Web.UI;

public partial class Error : Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        var details = Context.Items["ErrorDetails"] 
                        as IDictionary<string, object>;
        if (details == null) return;

        object tmp;

        // Tipo
        if (details.TryGetValue("ExceptionType", out tmp) && tmp != null)
            litType.Text = Server.HtmlEncode(tmp.ToString());

        // Mensaje
        if (details.TryGetValue("Message", out tmp) && tmp != null)
            litMessage.Text = Server.HtmlEncode(tmp.ToString());

        // Archivo
        if (details.TryGetValue("FileName", out tmp) && tmp != null)
            litFile.Text = Server.HtmlEncode(tmp.ToString());

        // Línea
        if (details.TryGetValue("LineNumber", out tmp) && tmp != null)
            litLine.Text = Server.HtmlEncode(tmp.ToString());

        // URL (esta es la original)
        if (details.TryGetValue("Url", out tmp) && tmp != null)
        {
            string url = tmp.ToString();
            litUrl.Text = Server.HtmlEncode(url);
            hfOriginalUrl.Value = url;
        }

        // Método HTTP
        if (details.TryGetValue("HttpMethod", out tmp) && tmp != null)
            litMethod.Text = Server.HtmlEncode(tmp.ToString());
    }

    protected void btnRetry_Click(object sender, EventArgs e)
    {
        // Redirige a la Url original
        string original = hfOriginalUrl.Value;
        if (!string.IsNullOrEmpty(original))
            Response.Redirect(original);
    }
}
