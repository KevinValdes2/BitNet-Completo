using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Configuracion : System.Web.UI.Page
{
    Sistema conf;

    protected void Page_Load(object sender, EventArgs e)
    {
        conf = new Sistema();

        if (!IsPostBack)
        {
            //buscamos los datos de la tabla
            conf.buscar();

            //llenamos los datos
            correoEmbTxt.Value = conf.correoEmbarque;
            smtpTxt.Value = conf.smtp;
            correoSmtpTxt.Value = conf.correoSmtp;
            passwordSmtpTxt.Attributes.Add("value", conf.passSmtp);
            alertasTxt.Value = conf.alertas;
            if (conf.impresionZPL)
            {
                radioServer.Checked = false;
                radioZPL.Checked = true;
            }
            else
            {
                radioServer.Checked = true;
                radioZPL.Checked = false;
            }

            txtPathImpresiones.Text = conf.pathCarpetaImpresiones;
            if (conf.reportarERP)
            {
                RadioNoReporteo.Checked = false;
                RadioSiReporteo.Checked = true;
            }
            else
            {
                RadioNoReporteo.Checked = true;
                RadioSiReporteo.Checked = false;
            }
            txtPathERP.Text = conf.pathERP;
            puertoTxt.Value = conf.puerto.ToString();
            intervaloReportesTxt.Value = conf.intervaloReportesSegundos.ToString();
            horasAjusteTxt.Value = conf.horasDeAjuste.ToString();
        }
    }

    protected void guardarLbtn_Click(object sender, EventArgs e)
    {
        //obtenemos los datos necesario para la tabla
        conf.correoEmbarque = correoEmbTxt.Value.Trim();
        conf.smtp = smtpTxt.Value.Trim();
        conf.correoSmtp = correoSmtpTxt.Value.Trim();
        conf.passSmtp = passwordSmtpTxt.Text.Trim();
        conf.alertas = alertasTxt.Value.Trim();
        conf.puerto = int.Parse(puertoTxt.Value.Trim());
        conf.intervaloReportesSegundos = int.Parse(intervaloReportesTxt.Value.Trim());
        conf.horasDeAjuste = int.Parse(horasAjusteTxt.Value.Trim());

        if (radioZPL.Checked)
        {
            conf.impresionServer = false;
            conf.impresionZPL = true;
        }
        else
        {
            conf.impresionServer = true;
            conf.impresionZPL = false;

            conf.pathCarpetaImpresiones = txtPathImpresiones.Text.Trim();
            conf.ModificarPathImpresiones();
        }
        if (RadioNoReporteo.Checked)
        {
            conf.reportarERP = false;
        }
        else
        {
            conf.reportarERP = true;

            conf.pathERP = txtPathERP.Text.Trim();
            conf.ModificarPathERP();
        }

        // Validacion para guardar el puerto
        int puerto;

        if (int.TryParse(puertoTxt.Value, out puerto)) {
            if (puerto < 0) {
                puerto = 0;
            }
        }
        else {
            puerto = 0;
        }

        conf.puerto = puerto;

        conf.modificar();

        //mostramos mensaje de que se realizaron los cambios
        ScriptManager.RegisterStartupScript(Page, GetType(), "", "alert('Cambios Realizados Correctamente')", true);

    }
}