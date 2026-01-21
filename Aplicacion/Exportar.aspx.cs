using Ionic.Zip;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Aplicacion_Exportar : System.Web.UI.Page
{
    Cliente clnt;
    Componente comp;
    ComponenteWL comWl;
    Descanso descanso;
    Exportaccion expo;
    Linea ln;
    Log log;
    LogDescansos logD;
    Perfil perfil;
    Producto prdct;
    Unidad unidad;
    Usuario user;
    UsuarioWL userWL;
    WorkLists wl;
    WorkListDet wlDet;

    protected void Page_Load(object sender, EventArgs e)
    {
        clnt = new Cliente();
        comp = new Componente();
        comWl = new ComponenteWL();
        descanso = new Descanso();
        expo = new Exportaccion();
        ln = new Linea();
        log = new Log();
        logD = new LogDescansos();
        perfil = new Perfil();
        prdct = new Producto();
        unidad = new Unidad();
        user = new Usuario();
        userWL = new UsuarioWL();
        wl = new WorkLists();
        wlDet = new WorkListDet();

        string archivo = "";
        DataTable dt = new DataTable();
        string fecha = "";
        string linea = int.Parse(Request.QueryString["ln"]).ToString();
        long id = 0;

        fecha = DateTime.Now.Day.ToString() + DateTime.Now.Month.ToString() + DateTime.Now.Year.ToString() + 
            DateTime.Now.Hour.ToString() + DateTime.Now.Minute.ToString() + DateTime.Now.Second.ToString();

        if (!IsPostBack)
        {
            #region Crear TXT
            //verificamos si existe la carpeta donde se van a guardar los archivos que contienen la exportacion
            if (!Directory.Exists(HttpContext.Current.Server.MapPath(@"Archivos")))
            {
                //creamos la carpeta
                Directory.CreateDirectory(HttpContext.Current.Server.MapPath(@"Archivos"));
            }

            //buscamos los datos de la linea
            ln.id = int.Parse(Request.QueryString["ln"]);
            ln.buscar();

            //obtenemos los ultimos id de la tabla de exportaciones
            expo.obtenerTablas();

            /****************Tabla Perfil****************/
            //obtenemos el ultimo id de la tabla PERFIL
            id = Utilerias.ultimoIdTabla("ID", "seg.Perfil");
            //validamos si el id de la tabla es mayor al contenido en la tabla de exportacion
            if (id > expo.perfil)
            {
                //creamos el archivo a utilizar
                using (StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("Archivos/") + linea + @"_Perfil_" + fecha + ".txt"))
                {
                    //buscamos los datos de la tabla
                    dt = perfil.exportarTabla(expo.perfil);

                    //recorremos los registros de la tabla
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        //guardamos los datos en el txt
                        archivo += dt.Rows[i]["Descripcion"].ToString() + "|" + dt.Rows[i]["Activo"].ToString() + "|" + dt.Rows[i]["Acceso"].ToString() + Environment.NewLine;
                    }

                    //escribimos en el archivo
                    sw.Write(archivo);

                    //limpiamos la variable del archivo
                    archivo = string.Empty;

                    //limpiamos el datatable
                    dt = null;
                }
            }
            //guardamos en variable el id de la tabla obtenido en la tabla
            perfil.id = (int)id;

            /****************Tabla Perfil****************/
            //obtenemos el ultimo id de la tabla PERFIL
            id = Utilerias.ultimoIdTabla("ID", "seg.Usuario");
            //validamos si el id de la tabla es mayor al contenido en la tabla de exportacion
            if (id > expo.usuarios)
            {
                //creamos el archivo a utilizar
                using (StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("Archivos/") + linea + @"_Usuario_" + fecha + ".txt"))
                {
                    //buscamos los datos de la tabla
                    dt = user.exportarTabla(expo.usuarios);

                    //recorremos los registros de la tabla
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        //guardamos los datos en el txt
                        archivo += dt.Rows[i]["Descripcion"].ToString() + "|" + dt.Rows[i]["Nombre"].ToString() + "|" + dt.Rows[i]["Usuario"].ToString() +
                            "|" + dt.Rows[i]["Contrasena"].ToString() + "|" + dt.Rows[i]["Activo"].ToString() + "|" + dt.Rows[i]["huella"].ToString() + Environment.NewLine;
                    }

                    //escribimos en el archivo
                    sw.Write(archivo);

                    //limpiamos la variable del archivo
                    archivo = string.Empty;

                    //limpiamos el datatable
                    dt = null;

                    //insertamos en la tabla de exportacion
                }
            }
            //guardamos en variable el id de la tabla obtenido en la tabla
            user.id = (int)id;

            /****************Tabla Unidad****************/
            //obtenemos el ultimo id de la tabla PERFIL
            id = Utilerias.ultimoIdTabla("ID", "Unidad");
            //validamos si el id de la tabla es mayor al contenido en la tabla de exportacion
            if (id > expo.unidad)
            {
                //creamos el archivo a utilizar
                using (StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("Archivos/") + linea + @"_Unidad_" + fecha + ".txt"))
                {
                    //buscamos los datos de la tabla
                    dt = unidad.exportarTabla(expo.unidad);

                    //recorremos los registros de la tabla
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        //guardamos los datos en el txt
                        archivo += dt.Rows[i]["Unidad"].ToString() + Environment.NewLine;
                    }

                    //escribimos en el archivo
                    sw.Write(archivo);

                    //limpiamos la variable del archivo
                    archivo = string.Empty;

                    //limpiamos el datatable
                    dt = null;

                }
            }
            //guardamos en variable el id de la tabla obtenido en la tabla
            unidad.id = (int)id;

            /****************Tabla Descansos*************/
            //obtenemos el ultimo id de la tabla PERFIL
            id = Utilerias.ultimoIdTabla("ID", "Descansos");
            //validamos si el id de la tabla es mayor al contenido en la tabla de exportacion
            if (id > expo.descansos)
            {
                //creamos el archivo a utilizar
                using (StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("Archivos/") + linea + @"_Descansos_" + fecha + ".txt"))
                {
                    //buscamos los datos de la tabla
                    dt = descanso.exportarTabla(expo.descansos);

                    //recorremos los registros de la tabla
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        //guardamos los datos en el txt
                        archivo += dt.Rows[i]["descripcion"].ToString() + Environment.NewLine;
                    }

                    //escribimos en el archivo
                    sw.Write(archivo);

                    //limpiamos la variable del archivo
                    archivo = string.Empty;

                    //limpiamos el datatable
                    dt = null;

                }
            }
            //guardamos en variable el id de la tabla obtenido en la tabla
            descanso.id = id;

            /***************Tabla Cliente****************/
            //obtenemos el ultimo id de la tabla PERFIL
            id = Utilerias.ultimoIdTabla("ID", "Cliente");
            //validamos si el id de la tabla es mayor al contenido en la tabla de exportacion
            if (id > expo.cliente)
            {
                //creamos el archivo a utilizar
                using (StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("Archivos/") + linea + @"_Cliente_" + fecha + ".txt"))
                {
                    //buscamos los datos de la tabla
                    dt = clnt.exportarTabla(expo.cliente);

                    //recorremos los registros de la tabla
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        //guardamos los datos en el txt
                        archivo += dt.Rows[i]["Clave"].ToString() + "|" + dt.Rows[i]["Descripcion"].ToString() + "|" + dt.Rows[i]["Direccion1"].ToString() +
                            "|" + dt.Rows[i]["Direccion2"].ToString() + "|" + dt.Rows[i]["Direccion3"].ToString() + "|" + dt.Rows[i]["Direccion4"].ToString() +
                            "|" + dt.Rows[i]["InfoGeneral"].ToString() + "|" + dt.Rows[i]["Activo"].ToString() + "|" + dt.Rows[i]["PO"].ToString() +
                            "|" + dt.Rows[i]["PlantCode"].ToString() + "|" + dt.Rows[i]["MaterialCode"].ToString() + "|" + dt.Rows[i]["strLoc1"].ToString() +
                            "|" + dt.Rows[i]["lineFeedLoc2"].ToString() + "|" + dt.Rows[i]["docCode"].ToString() + "|" + dt.Rows[i]["alterno"].ToString() +
                            Environment.NewLine;
                    }

                    //escribimos en el archivo
                    sw.Write(archivo);

                    //limpiamos la variable del archivo
                    archivo = string.Empty;

                    //limpiamos el datatable
                    dt = null;

                }
            }
            //guardamos en variable el id de la tabla obtenido en la tabla
            clnt.id = (int)id;

            /**************Tabla Linea*******************/
            //obtenemos el ultimo id de la tabla PERFIL
            id = Utilerias.ultimoIdTabla("ID", "Linea");
            //validamos si el id de la tabla es mayor al contenido en la tabla de exportacion
            using (StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("Archivos/") + linea + @"_Linea_" + fecha + ".txt"))
            {
                //buscamos los datos de la tabla
                dt = ln.exportarTabla();

                //recorremos los registros de la tabla
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    //guardamos los datos en el txt
                    archivo += dt.Rows[i]["id"].ToString() + "|" + dt.Rows[i]["linea"].ToString() + "|" + dt.Rows[i]["huella"].ToString() +
                        "|" + dt.Rows[i]["segundos"].ToString() + "|" + dt.Rows[i]["impresoraSingle"].ToString() + "|" + dt.Rows[i]["impresoraMaster"].ToString() +
                        "|" + dt.Rows[i]["impresora3"].ToString() + "|" + dt.Rows[i]["impresora4"].ToString() + "|" + dt.Rows[i]["stdPack"].ToString() + Environment.NewLine;
                }

                //escribimos en el archivo
                sw.Write(archivo);

                //limpiamos la variable del archivo
                archivo = string.Empty;

                //limpiamos el datatable
                dt = null;

            }
            //guardamos en variable el id de la tabla obtenido en la tabla
            ln.id = (int)id;

            /**************Tabla Productos***************/
            //obtenemos el ultimo id de la tabla PERFIL
            id = Utilerias.ultimoIdTabla("ID", "Producto");
            //creamos el archivo a utilizar
            if (id > expo.producto)
            {
                using (StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("Archivos/") + linea + @"_Producto_" + fecha + ".txt"))
                {
                    //buscamos los datos de la tabla
                    dt = prdct.exportarTabla(expo.producto);

                    //recorremos los registros de la tabla
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        //guardamos los datos en el txt
                        archivo += dt.Rows[i]["cliente"].ToString() + "|" + dt.Rows[i]["Clave"].ToString() + "|" + dt.Rows[i]["ClaveCliente"].ToString() +
                            "|" + dt.Rows[i]["Descripcion"].ToString() + "|" + dt.Rows[i]["StdPack"].ToString() + "|" + dt.Rows[i]["Campo1"].ToString() +
                            "|" + dt.Rows[i]["Campo2"].ToString() + "|" + dt.Rows[i]["Campo3"].ToString() + "|" + "|" + dt.Rows[i]["Peso"].ToString() +
                            "|" + dt.Rows[i]["Unidad"].ToString() + "|" + dt.Rows[i]["taraContenedor"].ToString() + "|" + dt.Rows[i]["NPContenedor"].ToString() +
                            "|" + dt.Rows[i]["activo"].ToString() + "|" + dt.Rows[i]["materialHandlingCode"].ToString() + "|" + dt.Rows[i]["rfid"].ToString() +
                            "|" + dt.Rows[i]["imagen"].ToString() + "|" + dt.Rows[i]["bin"].ToString() + dt.Rows[i]["alt"].ToString() + dt.Rows[i]["bolsa"].ToString() + 
                            dt.Rows[i]["impBolsa"].ToString() + Environment.NewLine;
                    }

                    //escribimos en el archivo
                    sw.Write(archivo);

                    //limpiamos la variable del archivo
                    archivo = string.Empty;

                    //limpiamos el datatable
                    dt = null;

                }
            }
            //guardamos en variable el id de la tabla obtenido en la tabla
            prdct.id = id;

            /**************Tabla Componentes************/
            //obtenemos el ultimo id de la tabla PERFIL
            id = Utilerias.ultimoIdTabla("ID", "Componentes");
            if (id > expo.componentes)
            {
                //creamos el archivo a utilizar
                using (StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("Archivos/") + linea + @"_Componentes_" + fecha + ".txt"))
                {
                    //buscamos los datos de la tabla
                    dt = comp.exportarTabla(expo.componentes);

                    //recorremos los registros de la tabla
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        //guardamos los datos en el txt
                        archivo += dt.Rows[i]["componente"].ToString() + "|" + dt.Rows[i]["Clave"].ToString() + "|" + dt.Rows[i]["descripcion"].ToString() +
                            Environment.NewLine;
                    }

                    //escribimos en el archivo.
                    sw.Write(archivo);

                    //limpiamos la variable del archivo
                    archivo = string.Empty;

                    //limpiamos el datatable
                    dt = null;

                }
            }
            //guardamos en variable el id de la tabla obtenido en la tabla
            comp.id = id;

            /**************Tabla ComponentesWl**********/
            //obtenemos el ultimo id de la tabla PERFIL
            id = Utilerias.ultimoIdTabla("ID", "ComponenteWl");
            if (id > expo.componentesWl)
            {
                //creamos el archivo a utilizar
                using (StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("Archivos/") + linea + @"_ComponenteWl_" + fecha + ".txt"))
                {
                    //buscamos los datos de la tabla
                    dt = comWl.exportarTabla(expo.componentesWl);

                    //recorremos los registros de la tabla
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        //guardamos los datos en el txt
                        archivo += dt.Rows[i]["workList"].ToString() + "|" + dt.Rows[i]["orden"].ToString() + "|" + dt.Rows[i]["componente"].ToString() +
                            "|" + dt.Rows[i]["fechaAlta"].ToString() + "|" + Environment.NewLine;
                    }

                    //escribimos en el archivo.
                    sw.Write(archivo);

                    //limpiamos la variable del archivo
                    archivo = string.Empty;

                    //limpiamos el datatable
                    dt = null;

                }
            }
            //guardamos en variable el id de la tabla obtenido en la tabla
            comWl.id = id;

            /**************Tabla WorkList****************/
            //obtenemos el ultimo id de la tabla PERFIL
            id = Utilerias.ultimoIdTabla("ID", "WorkList");
            if (id > expo.workList)
            {
                //creamos el archivo a utilizar
                using (StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("Archivos/") + linea + @"_WorkList_" + fecha + ".txt"))
                {
                    //buscamos los datos de la tabla
                    dt = wl.exportarTabla(expo.workList);

                    //recorremos los registros de la tabla
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        //guardamos los datos en el txt
                        archivo += dt.Rows[i]["workList"].ToString() + "|" + dt.Rows[i]["orden"].ToString() + "|" + dt.Rows[i]["rfid"].ToString() +
                             "|" + dt.Rows[i]["cantidad"].ToString() + "|" + dt.Rows[i]["estado"].ToString() + "|" + dt.Rows[i]["estacion"].ToString() +
                             "|" + dt.Rows[i]["fechaAlta"].ToString() + "|" + dt.Rows[i]["Nombre"].ToString() + "|" + dt.Rows[i]["usuario"].ToString() +
                             "|" + dt.Rows[i]["stdPack"].ToString() + "|" + dt.Rows[i]["lote"].ToString() + "|" + dt.Rows[i]["autoriza"].ToString() +
                             dt.Rows[i]["stdBolsa"].ToString() + Environment.NewLine;
                    }

                    //escribimos en el archivo.634  3384
                    sw.Write(archivo);

                    //limpiamos la variable del archivo
                    archivo = string.Empty;

                    //limpiamos el datatable
                    dt = null;

                }
            }
            //guardamos en variable el id de la tabla obtenido en la tabla
            wl.id = id;

            /**************Tabla WorkListDet*************/
            //obtenemos el ultimo id de la tabla PERFIL
            id = Utilerias.ultimoIdTabla("ID", "WorkListDet");
            if (id > expo.workListDet)
            {
                //creamos el archivo a utilizar
                using (StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("Archivos/") + linea + @"_WorkListDet_" + fecha + ".txt"))
                {
                    //buscamos los datos de la tabla
                    dt = wlDet.exportarTabla(expo.workListDet);

                    //recorremos los registros de la tabla
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        //guardamos los datos en el txt
                        archivo += dt.Rows[i]["workList"].ToString() + "|" + dt.Rows[i]["orden"].ToString() + "|" + dt.Rows[i]["nParte"].ToString() +
                             "|" + dt.Rows[i]["fechaAlta"].ToString() + "|" + dt.Rows[i]["lote"].ToString() + "|" + dt.Rows[i]["Nombre"].ToString() +
                             "|" + dt.Rows[i]["autoriza"].ToString() + "|" + dt.Rows[i]["stdPack"].ToString() + dt.Rows[i]["stdBolsa"].ToString() + Environment.NewLine;
                    }

                    //escribimos en el archivo.634  3384
                    sw.Write(archivo);

                    //limpiamos la variable del archivo
                    archivo = string.Empty;

                    //limpiamos el datatable
                    dt = null;

                }
            }
            //guardamos en variable el id de la tabla obtenido en la tabla
            wlDet.id = id;

            /**************Tabla LogDescanso*************/
            //obtenemos el ultimo id de la tabla PERFIL
            id = Utilerias.ultimoIdTabla("ID", "LogDescanso");
            if (id > expo.logDescanso)
            {
                //creamos el archivo a utilizar
                using (StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("Archivos/") + linea + @"_LogDescanso_" + fecha + ".txt"))
                {
                    //buscamos los datos de la tabla
                    dt = logD.exportarTabla(expo.logDescanso);

                    //recorremos los registros de la tabla
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        //guardamos los datos en el txt
                        archivo += dt.Rows[i]["descripcion"].ToString() + "|" + dt.Rows[i]["nombre"].ToString() + "|" + dt.Rows[i]["workList"].ToString() +
                             "|" + dt.Rows[i]["orden"].ToString() + "|" + dt.Rows[i]["linea"].ToString() + "|" + dt.Rows[i]["horaInicio"].ToString() +
                             "|" + dt.Rows[i]["horaFin"].ToString() + "|" + dt.Rows[i]["turno"].ToString() + Environment.NewLine;
                    }

                    //escribimos en el archivo.634  3384
                    sw.Write(archivo);

                    //limpiamos la variable del archivo
                    archivo = string.Empty;

                    //limpiamos el datatable
                    dt = null;

                }
            }
            //guardamos en variable el id de la tabla obtenido en la tabla
            logD.id = id;

            /**************Tabla Log*********************/
            //obtenemos el ultimo id de la tabla PERFIL
            id = Utilerias.ultimoIdTabla("ID", "Log");
            if (id > expo.log)
            {
                //creamos el archivo a utilizar
                using (StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("Archivos/") + linea + @"_Log_" + fecha + ".txt"))
                {
                    //buscamos los datos de la tabla
                    dt = log.exportarTabla(expo.log);

                    //recorremos los registros de la tabla
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        //guardamos los datos en el txt
                        archivo += dt.Rows[i]["tipo"].ToString() + "|" + dt.Rows[i]["Nombre"].ToString() + "|" + dt.Rows[i]["estacion"].ToString() +
                             "|" + dt.Rows[i]["fechaInicio"].ToString() + "|" + dt.Rows[i]["observaciones"].ToString() + "|" + dt.Rows[i]["turno"].ToString() +
                             "|" + dt.Rows[i]["idWl"].ToString() + "|" + dt.Rows[i]["orden"].ToString() + "|" + dt.Rows[i]["stdPack"].ToString() +
                             dt.Rows[i]["stdBolsa"].ToString() + Environment.NewLine;
                    }

                    //escribimos en el archivo.634  3384
                    sw.Write(archivo);

                    //limpiamos la variable del archivo
                    archivo = string.Empty;

                    //limpiamos el datatable
                    dt = null;

                }
            }
            //guardamos en variable el id de la tabla obtenido en la tabla
            log.id = id;

            /**************Tabla Login Huella**************/
            //obtenemos el ultimo id de la tabla PERFIL
            id = Utilerias.ultimoIdTabla("ID", "LoginHuella");
            if (id > expo.logHuella)
            {
                //creamos el archivo a utilizar
                using (StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("Archivos/") + linea + @"_LogHuella_" + fecha + ".txt"))
                {
                    //buscamos los datos de la tabla
                    dt = Utilerias.exportarTablaLoginHuella(expo.logHuella);

                    //recorremos los registros de la tabla
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        //guardamos los datos en el txt
                        archivo += dt.Rows[i]["estacion"].ToString() + "|" + dt.Rows[i]["fechaAlta"].ToString() + "|" + dt.Rows[i]["Nombre"].ToString() +
                             "|" + dt.Rows[i]["activo"].ToString() + "|" + dt.Rows[i]["tipo"].ToString() + Environment.NewLine;
                    }

                    //escribimos en el archivo.634  3384
                    sw.Write(archivo);

                    //limpiamos la variable del archivo
                    archivo = string.Empty;

                    //limpiamos el datatable
                    dt = null;

                }
            }
            //guardamos en variable el id de la tabla obtenido en la tabla
            long idHuella = id;

            //capturamos los datos de los id de las tablas
            expo.perfil = perfil.id;
            expo.usuarios = user.id;
            expo.unidad = unidad.id;
            expo.descansos = logD.id;
            expo.cliente = clnt.id;
            expo.linea = ln.id;
            expo.producto = prdct.id;
            expo.componentes = comp.id;
            expo.componentesWl = comWl.id;
            expo.workList = wl.id;
            expo.workListDet = wlDet.id;
            expo.log = log.id;
            expo.logDescanso = logD.id;
            expo.logHuella = idHuella;
            expo.lineaExportacion = int.Parse(Request.QueryString["ln"]);

            //insertamos
            expo.insertar();
            #endregion

            #region Copiar Huellas
            //copiamos los archivos de las huellas
            //se crea el nuevo path de destino
            Directory.CreateDirectory(HttpContext.Current.Server.MapPath(@"Archivos") + @"\Huella");

            //obtenemos los archivos a copiar
            string[] archivos = Directory.GetFiles(@"C:\Huella\huella", "*.fpt");

            //copiamos los archivos
            foreach (var file in archivos)
            {
                string fileToMove = file;
                string s = Path.GetFileName(file);
                string copyTo = HttpContext.Current.Server.MapPath(@"Archivos") + @"\Huella\" + s;
                //copiando
                File.Copy(fileToMove, copyTo, true);
            }
            #endregion

            #region Compresion
            /*comenzamos con la compresion de los datos*/

            //obtenemos todos los archivos
            archivos = Directory.GetFiles(HttpContext.Current.Server.MapPath(@"Archivos"), "*.txt");
            string[] fpt = Directory.GetFiles(@"C:\Huella\huella", "*.fpt");

            //comprimimos
            using (ZipFile zip = new ZipFile())
            {
                zip.AddFiles(archivos, "");
                zip.AddDirectoryByName("huella");
                zip.AddFiles(fpt, "huella");
                zip.Save(HttpContext.Current.Server.MapPath(@"Archivos") + @"\Linea_" + int.Parse(Request.QueryString["ln"]).ToString() + "_" + fecha + ".zip");
            }

            #endregion

            #region Eliminar Archivos y Carpetas
            //eliminamos los txt generados
            foreach (string filePath in archivos)
            {
                File.Delete(filePath);
            }

            //eliminamos los fpt copiados
            fpt = Directory.GetFiles(HttpContext.Current.Server.MapPath(@"Archivos") + @"\Huella", "*.fpt");
            foreach (string filePath in fpt)
            {
                File.Delete(filePath);
            }

            Directory.Delete(HttpContext.Current.Server.MapPath(@"Archivos") + @"\Huella");
            //descargamos el archivo
            #endregion

            #region Descarga
            descargaZip(@"Linea_" + int.Parse(Request.QueryString["ln"]).ToString() + "_" + fecha + ".zip", HttpContext.Current.Server.MapPath(@"Archivos") + @"\");
            #endregion
        }

    }

    //metodo para la descarga del archivo
    internal void descargaZip(string fileZip, string path)
    {
        string FilePath = path + @"\" + fileZip;
        HttpResponse response = HttpContext.Current.Response;
        response.ClearContent();
        response.Clear();
        response.ContentType = "application/zip";
        response.AddHeader("Content-Disposition", "attachment; filename=" + fileZip + ";");
        response.TransmitFile(FilePath);
        response.Flush();
        response.End();
    }
}