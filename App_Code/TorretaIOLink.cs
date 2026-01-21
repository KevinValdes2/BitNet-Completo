using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Web.Script.Serialization;

public enum ColorUsuarioNombrado
{
    // Índices de 2017 (Select User Color)
    APAGADO = 0,   // OFF
    ROJO    = 1,   // RED
    AMBAR   = 5,   // AMBER (AMARILLO en la UI se mapea a 5)
    LEMMON  = 7,   // LEMMON (en la UI usamos LIMON)
    VERDE   = 9,   // GREEN
    CIAN    = 11,  // CYAN (en la UI CIAN)
    AZUL    = 13,  // BLUE
    MORADO  = 16,  // PURPLE
    BLANCO  = 21   // WHITE
}

public static class TorretaIOLink
{
    // ========= URLs (SIG200 /iolink/sickv1) =========
    private static string UrlWritePort(string ip) { return "http://" + ip + "/iolink/sickv1/writePort"; }
    private static string UrlReadPort (string ip) { return "http://" + ip + "/iolink/sickv1/readPort"; }

    // SIG200: puerto base-cero (ZB) = S# físico - 1
    private static int PuertoBaseCero(int sPort) { return Math.Max(0, sPort - 1); }

    private static string AJson(object o) { return new JavaScriptSerializer().Serialize(o); }

    // ========= HTTP POST JSON =========
    private static string PostJson(string url, string json, out int status)
    {
        var req = (HttpWebRequest)WebRequest.Create(url);
        req.Method = "POST";
        req.ContentType = "application/json";
        using (var sw = new StreamWriter(req.GetRequestStream())) sw.Write(json);

        try
        {
            var resp = (HttpWebResponse)req.GetResponse();
            status = (int)resp.StatusCode;
            using (var sr = new StreamReader(resp.GetResponseStream())) return sr.ReadToEnd();
        }
        catch (WebException we)
        {
            var http = we.Response as HttpWebResponse;
            status = http != null ? (int)http.StatusCode : 0;
            if (we.Response != null) { using (var sr = new StreamReader(we.Response.GetResponseStream())) return sr.ReadToEnd(); }
            return we.Message;
        }
    }

    // ========= ISDU por writePort =========
    // body: { header:{ portNumber:<ZB> }, data: { "<indice>": [bytes...] } }
    private static void EscribirISDU(string ip, int puertoZB, int indice, int[] bytes)
    {
        if (bytes == null) throw new ArgumentNullException("bytes");

        var dataObj = new Dictionary<string, int[]>();
        dataObj[indice.ToString()] = bytes;

        var bodyObj = new { header = new { portNumber = puertoZB }, data = dataObj };

        int sc; PostJson(UrlWritePort(ip), AJson(bodyObj), out sc);
        if (sc < 200 || sc >= 300) throw new Exception("HTTP " + sc + " al escribir ISDU " + indice);
    }

    // ========= PDOut (2 bytes) =========
    // byte0: bits 0..4 → tiers 1..5. byte1: 0x00.
    private static byte[] ConstruirPDOut(bool msbPrimero, byte byte0, byte byte1)
    { return msbPrimero ? new byte[] { byte1, byte0 } : new byte[] { byte0, byte1 }; }

    private static void EscribirPDOut(string ip, int puertoZB, byte[] dosBytes)
    {
        var bodyObj = new { header = new { portNumber = puertoZB }, data = new { processDataOut = new int[] { dosBytes[0], dosBytes[1] } } };
        int sc; PostJson(UrlWritePort(ip), AJson(bodyObj), out sc);
        if (sc < 200 || sc >= 300) throw new Exception("HTTP " + sc + " al escribir PDOut");
    }

    // ========= Utilidades públicas =========

    /// <summary>
    /// Best-effort: 2015=0 (Simple) y 2024=20 bytes en 0 (patrón continuo).
    /// </summary>
    public static void AsegurarModoSimpleYPatronContinuo(string ip, int sPort)
    {
        int p = PuertoBaseCero(sPort);
        try { EscribirISDU(ip, p, 2015, new int[] { 0 }); } catch { }
        try { EscribirISDU(ip, p, 2024, Ceros(20)); }      catch { }
    }

    /// <summary>Apaga completamente la torreta (PDOut=00 00).</summary>
    public static void ApagarTorre(string ip, int sPort, bool msbPrimero)
    {
        int p = PuertoBaseCero(sPort);
        EscribirPDOut(ip, p, ConstruirPDOut(msbPrimero, 0x00, 0x00));
    }

    /// <summary>
    /// Pone toda la torre en "User Color" con índice 2017 (0..21) y enciende los 5 tiers por PDOut.
    /// Si soloPDOut=true, omite ISDU (2015/2024/2017/2018).
    /// </summary>
    public static void EstablecerTorreCompletaUsuario(string ip, int sPort, bool msbPrimero, int indiceUsuario, bool soloPDOut)
    {
        int p = PuertoBaseCero(sPort);

        if (!soloPDOut)
        {
            AsegurarModoSimpleYPatronContinuo(ip, sPort);

            if (indiceUsuario < 0) indiceUsuario = 0;
            if (indiceUsuario > 21) indiceUsuario = 21;

            EscribirISDU(ip, p, 2017, new int[] { indiceUsuario });  // Select User Color
            EscribirISDU(ip, p, 2018, new int[] { 8, 8, 8, 8, 8 });  // Tiers = USER
        }

        // PDOut: encender 5 tiers
        byte byte0 = 0; for (int i = 0; i < 5; i++) byte0 |= (byte)(1 << i);
        EscribirPDOut(ip, p, ConstruirPDOut(msbPrimero, byte0, 0x00));
    }

    /// <summary>
    /// Pone toda la torre con un color del enum (en español).
    /// </summary>
    public static void EstablecerTorreCompletaNombrado(string ip, int sPort, bool msbPrimero, ColorUsuarioNombrado color, bool soloPDOut)
    {
        EstablecerTorreCompletaUsuario(ip, sPort, msbPrimero, (int)color, soloPDOut);
    }

    /// <summary>
    /// Acepta únicamente nombres EXACTOS en español:
    /// ROJO, AMARILLO, AZUL, VERDE, MORADO, CIAN, BLANCO, LIMON (y APAGADO).
    /// </summary>
    public static void EstablecerTorreCompletaPorNombreEspanolExacto(string ip, int sPort, bool msbPrimero, string nombreExacto, bool soloPDOut)
    {
        int idx = NombreExactoAIndice2017(nombreExacto);
        EstablecerTorreCompletaUsuario(ip, sPort, msbPrimero, idx, soloPDOut);
    }

    /// <summary>
    /// Control por TIER (2018). Códigos por tier: 0=OFF,1=RED,3=YELLOW,2=GREEN,4=BLUE,8=USER.
    /// Si algún tier es USER(8), se usa indiceUsuarioSiNecesario en 2017; luego PDOut prende los tiers != 0.
    /// </summary>
    public static void EstablecerColoresPorTier(string ip, int sPort, bool msbPrimero,
                                                int c1, int c2, int c3, int c4, int c5,
                                                int indiceUsuarioSiNecesario, bool soloPDOut)
    {
        int p = PuertoBaseCero(sPort);

        if (!soloPDOut)
        {
            AsegurarModoSimpleYPatronContinuo(ip, sPort);

            bool usaUser = (c1 == 8) || (c2 == 8) || (c3 == 8) || (c4 == 8) || (c5 == 8);
            if (usaUser)
            {
                int idx = indiceUsuarioSiNecesario;
                if (idx < 0) idx = 0; if (idx > 21) idx = 21;
                EscribirISDU(ip, p, 2017, new int[] { idx });
            }

            EscribirISDU(ip, p, 2018, new int[] { c1, c2, c3, c4, c5 });
        }

        byte byte0 = 0;
        if (c1 != 0) byte0 |= 1 << 0;
        if (c2 != 0) byte0 |= 1 << 1;
        if (c3 != 0) byte0 |= 1 << 2;
        if (c4 != 0) byte0 |= 1 << 3;
        if (c5 != 0) byte0 |= 1 << 4;

        EscribirPDOut(ip, p, ConstruirPDOut(msbPrimero, byte0, 0x00));
    }

    // ========= Soportes privados =========

    private static int[] Ceros(int n) { var a = new int[n]; for (int i = 0; i < n; i++) a[i] = 0; return a; }

    /// <summary>
    /// Mapa ESTRICTO de nombre en español → índice 2017.
    /// Acepta mayúsculas/minúsculas:
    /// "Rojo", "Amarillo", "Azul", "Verde", "Morado", "Cian", "Blanco", "Limon" (y "Apagado").
    /// </summary>
    private static int NombreExactoAIndice2017(string nombre)
    {
        if (string.IsNullOrWhiteSpace(nombre)) throw new ArgumentException("Nombre de color vacío.");

        // Permitimos case-insensitive, pero sin variantes; sólo estos literales:
        string k = nombre.Trim();

        if      (k.Equals("Rojo",      StringComparison.OrdinalIgnoreCase)) return 1;   // RED
        else if (k.Equals("Amarillo",  StringComparison.OrdinalIgnoreCase)) return 5;   // AMBAR (equivalente en 2017)
        else if (k.Equals("Azul",      StringComparison.OrdinalIgnoreCase)) return 13;  // BLUE
        else if (k.Equals("Verde",     StringComparison.OrdinalIgnoreCase)) return 9;   // GREEN
        else if (k.Equals("Morado",    StringComparison.OrdinalIgnoreCase)) return 16;  // PURPLE
        else if (k.Equals("Cian",      StringComparison.OrdinalIgnoreCase)) return 11;  // CYAN
        else if (k.Equals("Blanco",    StringComparison.OrdinalIgnoreCase)) return 21;  // WHITE
        else if (k.Equals("Limon",     StringComparison.OrdinalIgnoreCase)) return 7;   // LEMMON
        else if (k.Equals("Apagado",   StringComparison.OrdinalIgnoreCase)) return 0;   // OFF (opcional)

        // Si no coincide exactamente con la lista, lo consideramos error:
        throw new ArgumentException("Color no soportado: " + nombre + ". Usa: Rojo, Amarillo, Azul, Verde, Morado, Cian, Blanco, Limon.");
    }
}
