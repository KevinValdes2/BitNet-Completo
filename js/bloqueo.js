//Para el campo de parte de Voss
var texto = document.getElementById('parteVossTxt'),
    teclas = {}; //acá guardamos tiempo de inicio y fin de cada tecla

texto.addEventListener('keydown', function (keyboardEvent) {
    const timestamp = performance.now(),
        keyName = keyboardEvent.key,
        keyCode = keyboardEvent.code;

    if (!teclas[keyCode]) { //Sólo si no se está manteniendo presionado
        teclas[keyCode] = {
            down: timestamp,
            key: keyName
        };

        //Mostrar el tiempo intertecla
        if (teclas['Ultima-Tecla'] && keyName) {
            const intertecla = timestamp - teclas['Ultima-Tecla'].up,
                mensaje = 'Entre: (' + teclas['Ultima-Tecla'].key
                    + ',' + keyName + ')'
                    + '\tDemora:  ' + intertecla.toPrecision(5) + ' ms';
            mostrarMensaje(mensaje, intertecla.toPrecision(5));
        }
    }
});

texto.addEventListener('keypress', function (keyboardEvent) {
    const timestamp = performance.now(),
        keyCode = keyboardEvent.code;

    teclas[keyCode].press = timestamp;
});


texto.addEventListener('keyup', function (keyboardEvent) {
    const timestamp = performance.now(),
        keyCode = keyboardEvent.code,
        keyName = teclas[keyCode].key;
    var presion,
        realce;

    if (teclas[keyCode].press) {
        presion = teclas[keyCode].press - teclas[keyCode].down;
        realce = timestamp - teclas[keyCode].press;

        //Guardamos el valor de la útlima tecla presionada
        teclas['Ultima-Tecla'] = {
            up: timestamp,
            key: keyName
        }
    } else { //tecla de control => estimar realce
        presion = (timestamp - teclas[keyCode].down) / 2;
        realce = presion;
    }

    delete teclas[keyCode]; //Eliminamos la propiedad para que tome el siguiente KeyDown

    //Mostrar el mensaje con los tiempos
    var mensaje = 'Tecla ' + keyCode
        + '\tPresión: ' + presion.toPrecision(5) + ' ms'
        + '\tRealce: ' + realce.toPrecision(5) + ' ms';
    //mostrarMensaje(mensaje);
});

function mostrarMensaje(mensaje, tiempo) {
    if (tiempo > 20) {
        $("#txtCopia").val(texto.value);
        $("#myModal").modal("show");
    }
}

function cerrarModal() {
    $("#myModal").modal("hide");
    texto.focus();
}