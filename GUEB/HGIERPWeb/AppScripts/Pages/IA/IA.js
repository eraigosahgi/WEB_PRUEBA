

app.controller('IAController', function IAController($scope, $rootScope, $location) {


   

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

            document.getElementById("RespuestaIA").innerHTML += '<div class="message user"><div class="text">' + Datos_Consulta + '</div><div class="icon" style="background-color: #007bff;">U</div></div>';

            $.ajax({
                url: sessionStorage.getItem("RutaServicios") + '/api/IA/Consultar',
                type: 'POST',
                //contentType: 'application/json',
                data: {
                    consulta: Datos_Consulta,
                    token: sessionStorage.getItem('Token')
                },
                headers:
                {
                    'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                },
                success: function (datos) {
                    //$('#RespuestaIA').text($('#RespuestaIA').text() + "\n" + datos + "<hr>");
                    document.getElementById("RespuestaIA").innerHTML += '<div class="message assistant"><div class="icon" style="background-color: #333;">AI</div><div class="text">' + datos + "</div></div>";
                    $('#ConsultaIA').dxTextArea({ value: "" });

                    const scrollToEnd = () => {
                        const element = document.getElementById("RespuestaIA");
                        element.scrollTop = element.scrollHeight;
                    };

                    // Ejemplo: Llamar a esta función después de agregar contenido
                    //document.getElementById("RespuestaIA").innerHTML += "<hr>";
                    scrollToEnd();

                    $("#wait").hide();
                },
                error: function (xhr, status, error) {
                    console.error("Error: " + error);
                    console.error("Status: " + status);
                    console.error("Response: " + xhr.responseText);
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

});
