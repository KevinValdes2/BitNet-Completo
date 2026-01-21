using System;
using System.Collections.Generic;
using System.Configuration;
using System.Web;
using System.Data;
using System.Data.SqlClient;
/// <summary>
/// Descripción breve de Version
/// </summary>
public class Version
{
    //Propiedades
    public string Numero { get; set; }
    public string Descripcion { get; set; }
    public Version()
    {
        //
        // TODO: Agregar aquí la lógica del constructor
        //
    }

    //metodo para obtener la version
    public string versionActual()
    {
        try
        {
            string numero = "v7.10 2711";
            string descripcion = "271124 Modulo de validacion de stdpack";
            string ajustes = "Aparece modal en eespera de escanear la etiqueta de stdpack";

            //string numero = "v7.9 2411";
            //string descripcion = "241124 Modulo de detalles de produccion";
            //string ajustes = "Se mejoraron vistas en los catalogos y se cambio en la detencion de la linea que detecte el departamento del usuario";

            //string numero = "v7.8 2311";
            //string descripcion = "231124 Reporte de etiquetas correctas";
            //string ajustes = "Tiene reporte de etiquetas correctas, cuando terminas una orden parcial te redirecciona a worklist, cuando se marca un scrap, imprime una etiqueta original";

            //string numero = "v7.7 15112024";
            //string descripcion = "15112024 Validaciones para el catalogo de ordenes";
            //string ajustes = "Se le añadieron validaciones a los inputs del catalogo de ordenes y se cambiaron el select del numero de parte a un input de sugerencias y el select de la linea a un input de sugerencias de lineas";

            //string numero = "v7.6 11112024";
            //string descripcion = "08112024 Habilitar o inhabilitar ordenes parciales";
            //string ajustes = "Si esta habilitada en la linea la opcion de 'Cantidad de piezas correctas en una orden iniciada', al iniciar una orden que previamente se dejo como parcial, preguntara si la cantidad de piezas que tiene actualmente es correcta, si esta deshabilitada la opcion, no preguntara el modal y pasara directamente a iniciar la orden";

            //string numero = "v7.5";
            //string descripcion = "Cambia color de tarjeta a gris cuando no hay orden";
            //string ajustes = "Las tarjetas ahora muestran un borde y encabezado de color gris cuando no se detecta una orden, en lugar del color azul. Esto mejora la visualización para distinguir rápidamente las estaciones sin órdenes activas.";

            //string numero = "v7.4";
            //string descripcion = "Catalogo de departamentos y tiempos muertos completos";
            //string ajustes = "Cuando detienen la linea, deben de iniciar sesion para poder destrabarla y se implemento el catalogo de departamentos";

            //string numero = "v7.3";
            //string descripcion = "Impresion automatica con verificacion de etiqueta";
            //string ajustes = "Si se imprime una etiqueta y se tiene habilitado el paso 5 incrementar despues, cuando se imprima pedirá la validacion de la etiqueta si fue etiqueta o scrap";

            //string numero = "v7.2";
            //string descripcion = "Grafica de reporte de lineas, estado de etiquetas";
            //string ajustes = "Se agrego en reportes, el reporte de lineas, que busca por linea y fecha para ver cuantas piezas se hicieron por hora, se agregó el estado de IMPRESION, PENDIENTE o INVALIDA en worklistdet y en logscrap los estados de leita, scrap o duplicados";

            //string numero = "v7.1";
            //string descripcion = "Omitir pantallas, configuracion de sensores, Catalogo de notificaciones";
            //string ajustes = "Se agrega opcion en configuraciones para activar o desactivar el reporteo a ERP y se agrega funcion para que cada que se cumple una pieza, se escriba un archivo en una carpeta para el ERP";

            //string numero = "v7.0";
            //string descripcion = "Se agrega opción de reporteo de información a ERP externo";
            //string ajustes = "Se agrega opcion en configuraciones para activar o desactivar el reporteo a ERP y se agrega funcion para que cada que se cumple una pieza, se escriba un archivo en una carpeta para el ERP";
            ////string numero = "v6.0";
            //string descripcion = "Se agrega validaciòn de impresion con señal de plc";
            //string ajustes = "Se agrega tabla Plcp5 y se agrega funcion que estara consultando cada segundo para mandar a imprimir cuando el estatus = 1";
            //string numero = "v5.1";
            //string descripcion = "Se agrega nuevo tipo de impresion por servidor";
            //string ajustes = "Se agregan campos en configuraciones para saber si sera impresión por ZPL o por servidor, ademas se agregan nuevos campos para ser impresos y log de impresiones";
            //string numero = "v5";
            //string descripcion = "Se agrega validación de componentes";
            //string ajustes = "Se agrega catalogo de componentes en productos y se agrega valdiación de componentes en inicio de worklist, asi como botoón para validación de componentes en sección de producción, modales para autenticacion de usuarios de calidad y log de boton de escaneo de componentes";
            //string numero = "v4.4";
            //string descripcion = "Se agrega nomeclaturas _A, _B _C";
            //string ajustes = "Se agrega nomeclatura enviada por Omar en principasl y app code de producto ";
            //string numero = "v4.3";
            //string descripcion = "Se agrega agrega permiso de reimpresión para perfil de reimpresion y se agrega validacion para no imprimir con el campo observaciones vacio en la modal de reimpresiones";
            //string ajustes = "Se agrega validacion de para admitir a los usuarios con perfil de tipo reimpresion acceder al modulo de reimpresiones y se agrega required validator al campo observaciones de la modal de reimpresion";
            //string numero = "v4.2";
            //string descripcion = "Se agrega un fix a ventana de ajustes en vista de produccion ya que no se enviaban los valores para los campos del PLC en los parametros de modificacion";
            //string ajustes = "Se agregaron controles en front y back para validacion de presencia, IP del PLC, puerto del PLC y variable del PLC";
            //string numero = "v4.1";
            //string descripcion = "Se agrega variable yeartwo en etiquetas individuales, y std pack para mostrar año a dos digitos en las impresiones de los ZPL";
            //string ajustes = "Se agrego replace de variable en archivo principal.aspx.cs";
            //string numero = "v4";
            //string descripcion = "Se agrega modal para detección de señal mesajes enviados por un PLC mediante TCP";
            //string ajustes = "se agregan campos a la BD en la tabla producto y linea, se agregan campos en el catalogo del producto y linea y modal para validación de sensor desde comunicación IP";
            //string numero = "v3.2";
            //string descripcion = "Se agrega modal para lectura de codigo antes de lectura de fixure en impresion de etiqueta individual";
            //string ajustes = "se agregan campos a la BD en la tabla producto, se agregan campos en el catalogo del producto y modal para lectura de codigo en producción";
            //string numero = "v3.1";
            //string descripcion = "Se corrige modal de lote, para que no mande llamar modal de lectura cuando se hayan llamado desde el botón de calidad";
            //string ajustes = "se agrega campo hidden en principal.aspx";
            //string numero = "v3";
            //string descripcion = "-En esta versión se agregó en el catalogo de liena la opcion de: Autorización primerapieza y Autorización Orden Parcial " +
            //                      "-Se ajusto que cuando se tuviera seleccionada la opción de validación HU y lectura de etiqueta se mostrara correctamente la lectura " +
            //                      "y pidiera la validación HU, una vez validado se imprimiera la etiqueta de SP " +
            //                      "-Se modifico la condicional para que mostrara la validación HU de forma correcta " +
            //                      "-Se agrego que la etiqueta SP se imprimiera hasta que se validara correctamente el HU para las piezas que lo tienen habilitado" +
            //                      "-Se agrego que la lectura de etiqueta no apareciera cuando se oprime el boton de calidad, solo cuando le escanean el fixure" + 
            //                      "-Se agregó archivo clase con descipción de versiones que deberá ser llenado y enviado cada que se agreguen cambios";
            //string ajustes = "-Se agregan los campos autorizacionPP y autorizacionOP en la tabla linea " +
            //                 "-Se modifico el archivo Principal.aspx.cs, y el catalogo de linea";

            return numero;
        }
        catch (Exception ex)
        {
            throw (ex);
        }
    }
}