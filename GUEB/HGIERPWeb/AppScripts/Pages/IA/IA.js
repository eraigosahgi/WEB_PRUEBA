

function generateGuid() {
    return 'xxxxxxxx-xxxx-4xxx-yxxx-xxxxxxxxxxxx'.replace(/[xy]/g, function (c) {
        const r = Math.random() * 16 | 0;
        const v = c === 'x' ? r : (r & 0x3 | 0x8);
        return v.toString(16);
    });
}


app.controller('IAController', function IAController($scope, $rootScope, $location) {

    let chartInstance = null;

    const sessionId = generateGuid();

    sessionStorage.setItem('SesionIdIA', sessionId);
   

    //$('#RespuestaIA').dxTextArea({
    //    //value: longText,
    //    height: 100,
    //    readOnly: true,
    //    inputAttr: { 'aria-label': 'Notes' },
    //});

    const editingTextArea = $('#ConsultaIA').dxTextArea({
        //value: longText,
        height: 120,
        valueChangeEvent: 'change',
        placeholder: 'Consulta aqui..',
        inputAttr: { 'aria-label': 'Notes' },
        //onValueChanged(data) {
        //    console.log("Paso por aqui");
        //},
        //onKeyDown: function (data) {
        //    if (data.event.key == "Enter") {
        //        document.getElementById('IAConsultar').click();
        //    }
        //}
    }).dxTextArea('instance');

    $('#ConsultaIA').dxTextArea("instance").focus();


    function Consultar() {
        var Datos_Consulta = $('#ConsultaIA').dxTextArea("instance").option().value;


        if (Datos_Consulta != "") {
            $("#wait").show();

           // document.getElementById("RespuestaIA").innerHTML += '<div class="message user"><div class="text">' + Datos_Consulta + '</div><div class="icon" style="background-color: #007bff;">U</div></div>';

            $.ajax({
                url: sessionStorage.getItem("RutaServicios") + '/api/IA/Consultar',
                type: 'POST',
                //contentType: 'application/json',
                data: {
                    consulta: Datos_Consulta,
                    token: sessionStorage.getItem('Token'),
                    SesionId: sessionStorage.getItem('SesionIdIA')
                },
                headers:
                {
                    'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                },
                success: function (datos) {
                    

                    agregarPreguntaYRespuesta(Datos_Consulta, datos);

                    //document.getElementById("RespuestaIA").innerHTML += '<div class="message assistant"><div class="icon" style="background-color: #333;">AI</div><div class="text">' + datos + "</div></div>";
                    //$('#ConsultaIA').dxTextArea({ value: "" });

                    //const scrollToEnd = () => {
                    //    const element = document.getElementById("RespuestaIA");
                    //    element.scrollTop = element.scrollHeight;
                    //};
                  
                    //scrollToEnd();

                    $("#wait").hide();
                },
                error: function (xhr, status, error) {                   
                    $("#wait").hide();
                }
            });
        }
    }



    $('#IAConsultar').dxButton({
        label: 'Buscar',
        icon: 'arrowup',
        index: 1,
        onClick() {
            Consultar();
        },
    });

    function agregarPreguntaYRespuesta(pregunta, respuesta) {
        const contenedor = document.getElementById("RespuestaIA");

        const bloque = document.createElement("div");

        // Pregunta del usuario
        const userMessage = document.createElement("div");
        userMessage.className = "message user";
        userMessage.innerHTML = `
        <div class="icon" style="background-color: #333;">Tú</div>
        <div class="text">${pregunta}</div>`;
        bloque.appendChild(userMessage);

        // Respuesta del asistente
        const aiMessage = document.createElement("div");
        aiMessage.className = "message assistant";

        // Contenedor para texto y posible botón PDF
        const contenidoRespuesta = document.createElement("div");
        contenidoRespuesta.className = "text";
        contenidoRespuesta.innerHTML = respuesta;
        contenidoRespuesta.id = "bloqueRespuesta_" + Date.now(); // id único

        aiMessage.appendChild(contenidoRespuesta);

        // Si el usuario pidió un PDF, mostramos el botón
        if (pregunta.toLowerCase().includes("pdf")) {
            const boton = document.createElement("button");
            boton.innerText = "📄 Descargar en PDF";
            boton.style.marginTop = "10px";
            boton.className = "btn-pdf";
            boton.onclick = function () {
                html2pdf().from(contenidoRespuesta).save("respuesta.pdf");
            };
            aiMessage.appendChild(boton);
        }

        bloque.appendChild(aiMessage);
        contenedor.appendChild(bloque);

        // Scroll automático al final
        bloque.scrollIntoView({ behavior: "smooth", block: "end" });

        // Limpiar entrada
        $('#ConsultaIA').dxTextArea({ value: "" });
        $('#ConsultaIA').dxTextArea("instance").focus();

        const contenedorRespuesta = document.getElementById("RespuestaIA");
        try {
            if (chartInstance !== null) {
                chartInstance.destroy();
            }

            const scripts = contenedorRespuesta.getElementsByTagName("script");
            for (let i = 0; i < scripts.length; i++) {
                eval(scripts[i].innerText);
            }
        } catch (e) {
            console.warn("Error ejecutando scripts embebidos:", e);
        }
    }



});
