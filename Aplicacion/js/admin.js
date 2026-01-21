function modificarProd() {
    var user = $("[id*='idProducto']").val();

    if (user != "") {
        if (confirm("Deseas Modificar éste producto?") == true) {
            return true;
        }
        else {
            return false;
        }
    }
    else {
        return true;
    }
}

function productos() {
    $('#modalAlert').modal('show');
    $('[href="#Producto"]').tab('show');
    return false;
}

function mesa() {
    $('#modalAlert').modal('show');
    return false;
}

function modificarClnt() {
    var user = $("[id*='idCliente']").val();

    if (user != "") {
        if (confirm("Deseas Modificar éste cliente?") == true) {
            return true;
        }
        else {
            return false;
        }
    }
    else {
        return true;
    }
}

function buscar(url, titulo) {
    window.open(url, titulo, "scrollbars=yes, height=550, width=1000");
}

function registro(id) {
    $(function () {
        $.ajax({
            type: "POST",
            url: "../Clientes.aspx/cliente",
            data: "{numero: " + id + "}",
            contentType: "application/json; charset=utf-8",
            success: exito,
            failure: function (response) {
                alert(response.d);
            },
            error: function (response) {
                alert(response.d);
            }
        });
    });
}

function exito(response) {
    var cliente = response.d;
    $(cliente).each(function () {
        $("[id*='txtClaveCliente']").val(this.clave);
        $("[id*='txtDescCliente']").val(this.descripcion);
        if (this.activo == true) {
            $("[id*='activoClntChk']").attr("checked", "checked");
        }
        $("[id*='txtAlterno']").val(this.alterno);

    });
}

function registroP(id) {
    $(function () {
        $.ajax({
            type: "POST",
            url: "../Productos.aspx/produc",
            data: "{ids: " + id + "}",
            contentType: "application/json; charset=utf-8",
            success: exitoP,
            failure: function (response) {
                alert(response.d);
            },
            error: function (response) {
                alert(response.d);
            }
        });
    });
}

function exitoP(response) {
    var linea;
    var clv, ccliente;
    linea = $("[id*='lineaHF']").val();
    var cliente = response.d;
    $(cliente).each(function () {
        $("[id*='claveTxt']").val(this.clave);
        clv = this.clave;
        ccliente = this.claveCliente;
        $("[id*='descTxt']").val(this.descripcion);
        $("[id*='stdPackTxt']").val(this.stdPack);
        $("[id*='clienteSlct']").val(this.idCliente);
        $("[id*='claveCTxt']").val(this.claveCliente);
        $("[id*='claveC2Txt']").val(this.claveCliente2);
        $("[id*='campo1Txt']").val(this.campo1);
        $("[id*='campo2Txt']").val(this.campo2);
        $("[id*='campo3Txt']").val(this.campo3);
        $("[id*='idProducto']").val(this.id);
        $("[id*='pesoTxt']").val(this.peso);
        $("[id*='unidadSlct']").val(this.unidad);
        $("[id*='taraTxt']").val(this.taraContenedor);
        $("[id*='npTxt']").val(this.npContenedor);
        $("[id*='matH']").val(this.materialHandlingCode);
        $("[id*='stdBolsa']").val(this.bolsa);
        $("[id*='zplTxt']").val(this.zpl);
        $("[id*='bolsaTxt']").val(this.zplBolsa);

        if (this.activo == 'True') {
            $("[id*='activoChk']").prop("checked", "checked");
        }
        else {
            $("[id*='activoChk']").prop("checked", "");
        }

        if (this.impBolsa == 'SI') {
            $("[id*='bolsaChk']").prop("checked", "checked");
        }
        else {
            $("[id*='bolsaChk']").prop("checked", "");
        }
        if (this.alt == 'SI') {
            $("[id*='altChk']").prop("checked", "checked");
        }
        else {
            $("[id*='altChk']").prop("checked", "");
        }
        if (this.paquete == 'SI') {
            $("[id*='paqueteChk']").prop("checked", "checked");
        }
        else {
            $("[id*='paqueteChk']").prop("checked", "");
        }
                
    });

    registroE(clv + "," + ccliente, linea);
}

function registroE(clv, ln) {
    var ccliente = clv.split(',');
    $(function () {
        $.ajax({
            type: "POST",
            url: "Administracion.aspx/excep",
            data: "{clv: '" + ccliente[0] + "', ccliente: '" + ccliente[1] + "', ln: " + ln + "}",
            contentType: "application/json; charset=utf-8",
            success: exitoE,
            failure: function (resp) {
                alert(resp.d);
            },
            error: function (resp) {
                alert(resp.d);
            }
        });
    });
}

function exitoE(resp) {
    var exp = resp.d;
    $(exp).each(function () {
        $("[id*='ddlImpresoraInd']").val(this.impresoraSingle);
        $("[id*='ddlImpresoraBolsa']").val(this.impresoraMaster);
        if (this.noGage == 'SI') {
            $("[id*='gageChk']").prop("checked", "checked");
        }
        else {
            $("[id*='gageChk']").prop("checked", "");
        }
    });
}

function limpiarProd() {
    $("[id*='claveTxt']").val("");
    $("[id*='descTxt']").val("");
    $("[id*='stdPackTxt']").val("");
    $("[id*='clienteSlct']").val("");
    $("[id*='claveCTxt']").val("");
    $("[id*='campo1Txt']").val("");
    $("[id*='campo2Txt']").val("");
    $("[id*='campo3Txt']").val("");
    $("[id*='idProducto']").val("");
    $("[id*='pesoTxt']").val("");
    $("[id*='unidadSlct']").val("");
    $("[id*='taraTxt']").val("");
    $("[id*='npTxt']").val("");
    $("[id*='matH']").val("");
    $("[id*='activoChk']").prop("checked", "");
}

function imprimir() {
    $('#modalAlert').modal('show');
    $('[href="#Producto"]').tab('show');
}

function limpiarClnt() {
    $("[id*='txtClaveCliente']").val("");
    $("[id*='txtDescCliente']").val("");
    $("[id*='activoClntChk']").attr("checked", "checked");
    $("[id*='idCliente']").val("");
}

function existeNombre() {
    $('#modalAlert').modal('show');
    $('[href="#Usuario"]').tab('show');
    return false;
}

function existeUsuario() {
    $('#modalAlert').modal('show');
    $('[href="#Usuario"]').tab('show');
    return false;
}

function existeCliente() {
    $('#modalAlert').modal('show');
    $('[href="#Cliente"]').tab('show');
    return false;
}

function enrolamiento() {
    $("[id*='lblMensaje']").val("Usuario Enrolado Correctamente !");
    $('#modalAlert').modal('show');
    $('[href="#Usuario"]').tab('show');
}

function tiempoMuerto() {
    $('#modalAlert').modal('show');
    $('[href="#tm"]').tab('show');
}

function clientesAdmin() {
    $('#modalAlert').modal('show');
    $('[href="#Cliente"]').tab('show');
}

function rol(id, user, linea, us) {
    //vamos a la pagina para preguntar si se agrega otro
    location.href = "MensajeRol.aspx?id=" + user + "&user=" + user + "&ln=" + linea + "&usuarioID=" + us;
    //location.href = "MensajeRol.aspx?id=" + user + "&user=" + user + "&ln=" + linea;
}

//------------funcion para mostrar un modal con mensajes y botón-----------------------------------
function myAlert() {

}