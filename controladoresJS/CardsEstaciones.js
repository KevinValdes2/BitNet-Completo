$(document).ready(function () {

    console.log("Listo");



    // Función que realiza la solicitud de datos y renderiza las tarjetas

    function obtenerDatosYRenderizar() {

        Promise.all([

            obtenerNombresLineas(),

            obtenerWorkListPorLineas(),

            obtenerPiezas(),

            obtenerPiezasMalas()

        ]).then(([lineas, worklists, piezas, piezasMalas]) => {

            renderizarTarjetas({

                lineas,

                worklists,

                piezas,

                piezasMalas

            });

        }).catch(error => {

            console.error("Error al obtener los datos de las líneas:", error);

        });

    }



    // Llamada inicial a la función

    obtenerDatosYRenderizar();



    // Configura el intervalo para recargar los datos cada 10 segundos (10000 ms)

    setInterval(obtenerDatosYRenderizar, 10000);

});





// Función para obtener los nombres de las líneas

function obtenerNombresLineas() {

    return new Promise((resolve, reject) => {

        $.ajax({

            type: "POST",

            url: "AllReporteLineas.aspx/GetNombresLineas",

            contentType: "application/json; charset=utf-8",

            dataType: "json",

            success: function (response) {

                let lineas;

                if (Array.isArray(response.d)) {

                    lineas = response.d;

                } else {

                    console.error("La respuesta no es un array:", response.d);

                    lineas = [];

                }

                console.log("Funcionó API obtenerNombresLineas");

                resolve(lineas);

            },

            error: function (error) {

                reject(error);

            }

        });

    });

}



// Función para obtener los datos de la worklist de cada línea

function obtenerWorkListPorLineas() {

    return new Promise((resolve, reject) => {

        $.ajax({

            type: "POST",

            url: "AllReporteLineas.aspx/GetWLPerLineas",

            contentType: "application/json; charset=utf-8",

            dataType: "json",

            success: function (response) {

                let worklists;

                if (Array.isArray(response.d)) {

                    worklists = response.d;

                } else {

                    console.error("La respuesta no es un array:", response.d);

                    worklists = [];

                }

                console.log("Funcionó API obtenerWorkListPorLineas");

                resolve(worklists);

            },

            error: function (error) {

                reject(error);

            }

        });

    });

}



// Función para obtener las piezas buenas

function obtenerPiezas() {

    return new Promise((resolve, reject) => {

        $.ajax({

            type: "POST",

            url: "AllReporteLineas.aspx/GetWLPiezas",

            contentType: "application/json; charset=utf-8",

            dataType: "json",

            success: function (response) {

                let piezas;

                if (Array.isArray(response.d)) {

                    piezas = response.d;

                    console.log("Piezas buenas" + JSON.stringify(piezas, null, 2));

                } else {

                    console.error("La respuesta no es un array:", response.d);

                    piezas = [];

                }

                console.log("Funcionó API obtenerPiezas");

                resolve(piezas);

            },

            error: function (error) {

                reject(error);

            }

        });

    });

}



// Función para obtener las piezas malas

function obtenerPiezasMalas() {

    return new Promise((resolve, reject) => {

        $.ajax({

            type: "POST",

            url: "AllReporteLineas.aspx/GetWlPiezasMalas",

            contentType: "application/json; charset=utf-8",

            dataType: "json",

            success: function (response) {

                let piezas;

                if (Array.isArray(response.d)) {

                    piezas = response.d;



                    console.log("Piezas malas" + JSON.stringify(piezas, null, 2));

                } else {

                    console.error("La respuesta no es un array:", response.d);

                    piezas = [];

                }

                console.log("Funcionó API obtenerPiezas");

                resolve(piezas);

            },

            error: function (error) {

                reject(error);

            }

        });

    });

}



// Función para renderizar todas las cards

function renderizarTarjetas(data) {

    $("#containerCards").empty();



    const lineas = data.lineas;

    const worklists = data.worklists;

    const piezas = data.piezas;

    const piezasMalas = data.piezasMalas;



    for (let i = 0; i < lineas.length; i++) {

        const linea = lineas[i];



        // Tratamiento del atributo lado

        let lado;

        if (linea.Lado === "derecho") {

            lado = "RH";

        } else if (linea.Lado === "izquierdo") {

            lado = "LH";

        } else {

            lado = "Indefinido";

        }



        // Tratamiento para las worklist

        const cantidad = worklists[i].Cantidad > 0 ? worklists[i].Cantidad : "0";

        const orden = worklists[i].Orden && worklists[i].Orden !== "indefinido" ? worklists[i].Orden : "Sin orden";

        const worklistParte = worklists[i].workListParte && worklists[i].workListParte !== "indefinido" ? worklists[i].workListParte : "Sin parte";



        // Definir la clase del marco en función de si hay orden o no

        const claseMarco = orden === "Sin orden" ? "marco gris" : "marco azul";



        // Cambios realizados: Tratamiento para piezas buenas y malas

        let piezaBuena = piezas.find(p => p.IdLinea === linea.Id);

        let piezasBuenasPorOrden = piezaBuena ? piezaBuena.Cuantos : "0";



        let piezaMala = piezasMalas.find(p => p.IdLinea === linea.Id);

        let piezasMalasPorOrden = piezaMala ? piezaMala.Cuantos : "0";



        // Generar el HTML de la tarjeta con la clase dinámica

        var cardHtml = `

            <div class="${claseMarco}">

                <div class="encabezado">

                    ${linea.Linea} ${lado}

                </div>

                <div class="card-body texto">

                    <h4>ORDEN: ${orden}</h4>

                    <h4>Parte: ${worklistParte}</h4>

                    <p class="infoGeneral id-info">ID: ${linea.Id}</p>

                    <hr class="divisor">

                    <p class="infoGeneral total-info">Total: ${cantidad}</p>

                    <p class="piezasBuenas">Buenas: ${piezasBuenasPorOrden}</p>

                    <p class="piezasMalas">Malas: ${piezasMalasPorOrden}</p>

                </div>

            </div>

        `;



        // Agregar la card al contenedor

        $("#containerCards").append(cardHtml);

    }

}

