Movimiento_Storage = [];
AlmacenMovimiento = new DevExpress.data.ArrayStore({
    key: "IdSeguridad",
    data: Movimiento_Storage
});

var
Datos_Movimiento_Ruta,
Datos_Movimiento_opciones


app.controller('MovimientoController', function MovimientoController($scope, $rootScope, $location, SrvMovimiento) {

    var datos_usuario = JSON.parse(sessionStorage.getItem("DatosUsuario"));


    //Se definen titulos para la pagina y su ubicación
    $('#lbltituloPagina').text("Movimiento");
    $('#lblRutaPagina').text("InterfazMovimiento");



    var ValidarGestionMovimiento = "ValidarGestionMovimiento";
    $("#summary_Movimiento").dxValidationSummary(
	{
	    validationGroup: ValidarGestionMovimiento
	});


    $("#txtArchivo").dxTextBox({
        tabIndex: 0,
        onValueChanged: function (data) {
            Datos_Movimiento_Ruta = data.value;

        },

    }).dxValidator({
        validationGroup: ValidarGestionMovimiento,
        validationRules: [{
            type: "required",
            message: "Es obligatorio seleccionar el maestro."
        }]
    });


    $("#TxtMovimiento_Operacion").dxRadioGroup({
        items: datos_operaciones,
        value: datos_operaciones[0],
        layout: "vertical",
        tabIndex: 1,
        onValueChanged: function (data) {
            Datos_Movimiento_opciones = data.value;
        },
    });




    $('#BtnRuta').dxFileUploader({
        multiple: false,
        allowedFileExtensions: [".xls"],
        uploadMode: "form",
        //disabled: cellInfo.item.disabled,
        readyToUploadMessage: "Listo para subir",
        selectButtonText: "Elija archivo excel",
        uploadAbortedMessage: "Carga cancelada",
        uploadButtonText: "Subir",
        uploadedMessage: "Subido",
        uploadFailedMessage: "Subida fallida",
        labelText: "",
        invalidFileExtensionMessage: "El tipo de archivo no es permitido",
        onValueChanged: function (e) {
            console.log(e);
            var files = e.value;
            if (files.length > 0) {
                var reader = new FileReader();
                reader.onloadend = function () {
                    //if (invalidFileExtensionMessage = "El tipo de archivo no es permitido") {

                    //    Datos_Archivos_Ruta = "El tipo de archivo no es permitido"


                    //} else {

                    //    //Datos_Archivos_Ruta = reader.result;
                    //}

                    Datos_Archivos_Ruta = reader.result;

                }

                if (files) {
                    reader.readAsDataURL(files[0]);
                }
            }
        },
        onUploaded: function (e) {
            Datos_Archivos_Ruta = e.request.response;
        },


        onFocusOut: function (data) {
            $("#txtRuta").dxTextBox({
                value: Datos_Archivos_Ruta,
            });

        },

    });



    $("#BtnGenerar").dxButton({
        tabIndex: 2,
        text: "Generar",
        icon: "save",
        type: "default",
        validationGroup: ValidarGestionMovimiento,
        onClick: function (e) {
            var result = e.validationGroup.validate();
            if (result.isValid) {
                {

                    if (Datos_Movimiento_Ruta == "El tipo de archivo no es permitido") {

                        LoadSwalBasic('error', 'Notificación', 'No se puede realizar la importación, elija el archivo excel con la extensión correcta. ', 'btn btn-error', 'Aceptar');

                    } else {

                        SrvMovimiento.Importar(Datos_Movimiento_Ruta, Datos_Movimiento_opciones).then(function (data) {

                            //Respuesta de la importación del archivo
                            var datos = data.replaceAll("Nro", "<br> Nro");

                            datos = datos.replaceAll("Resultado de la importación", "<br>");
                            //LoadSwalBasic('success', 'Resultado de la importación', datos, 'btn btn-success', 'Aceptar');
                            LoadSwalConfirm('succes', 'Resultado de la importación', datos + '<br> <br>  <b> ¿Desea descargar el archivo?  ', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.Buscarerrores);

                        });

                    }

                }

            }

        }


    })

    $rootScope.Buscarerrores = function () {
        SrvMovimiento.getfile().then(function (data) {
            LoadSwalBasic('success', 'Notificación', 'El archivo que se descargó contiene los errores de la importación. ', 'btn btn-success', 'Aceptar');

            var ArchivoDescargado = datos_usuario[0].StrIdUsuario;

            var blob = new Blob([data]); var link = document.createElement('a'); link.href = window.URL.createObjectURL(blob); link.download = ArchivoDescargado + "Log.txt"; link.click();

            $('#BtnRuta1').dxFileUploader({ value: [] });
        });
    }

});



var datos_operaciones = ["Causaciones", "Documentos formato nuevo", "Documentos formato anterior"];

