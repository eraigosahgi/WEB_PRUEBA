Movimiento_Storage = [];
AlmacenMovimiento = new DevExpress.data.ArrayStore({
    key: "IdSeguridad",
    data: Movimiento_Storage
});

var
Datos_Movimiento_Ruta,
Datos_Movimiento_TipoArchivo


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


    //$("#txtArchivo").dxTextBox({
    //    tabIndex: 0,
    //    visable: true, 
    //    onValueChanged: function (data) {
    //        Datos_Movimiento_Ruta = data.value;

    //    },

    ////}).dxValidator({
    ////    validationGroup: ValidarGestionMovimiento,
    ////    validationRules: [{
    ////        type: "required",
    ////        message: "Es obligatorio seleccionar el maestro."
    ////    }]
    //});


    $("#TxtMovimiento_Operacion").dxRadioGroup({
        tabIndex: 1,
        items: datos_Movimiento_operaciones,
        value: 2,
        layout: "vertical",
        displayExpr: "Descripcion",
        valueExpr: "Codigo",
        onValueChanged: function (data) {
            Datos_Movimiento_TipoArchivo = data.value;
        },
    });


    $('#BtnRuta').dxFileUploader({
        multiple: false,
        allowedFileExtensions: [".csv", ".txt"],
        uploadMode: "form",
        //disabled: cellInfo.item.disabled,
        readyToUploadMessage: "Listo para subir",
        selectButtonText: "Elija archivo",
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

                    Datos_Movimiento_Ruta = reader.result;

                }

                if (files) {
                    reader.readAsDataURL(files[0]);
                }
            }
        }

    });


    $("#BtnDescargarEstructura").dxButton({
        tabIndex: 5,
        text: "Descargar",
        icon: 'arrowdown',
        //type: "search",
        validationGroup: ValidarGestionMovimiento,
        onClick: function (e) {
            var result = e.validationGroup.validate();
            if (result.isValid) {
                {

                    var link_manual = document.getElementById("BtnDescargarEstructura");

                    if (Datos_Movimiento_TipoArchivo == undefined || Datos_Movimiento_TipoArchivo == 2) {

                        Datos_Movimiento_TipoArchivo = 2;

                        link_manual.href = "https://mi.happgi.com/EstructuraArchivos/EstructuraImportacionDocumentosFormatoNuevo.pdf";


                    } else if (Datos_Movimiento_TipoArchivo == 3) {

                        link_manual.href = "https://mi.happgi.com/EstructuraArchivos/EstructuraImportacionDocumentos.pdf";

                    }

                }

            }

        }


    })

    $("#BtnImportar").dxButton({
        tabIndex: 5,
        text: "Importar",
        icon: "save",
        type: "default",
        validationGroup: ValidarGestionMovimiento,
        onClick: function (e) {
            var result = e.validationGroup.validate();
            if (result.isValid) {
                {


                    if (Datos_Movimiento_TipoArchivo == null || Datos_Movimiento_TipoArchivo == undefined) {

                        Datos_Movimiento_TipoArchivo = 2;


                        SrvMovimiento.Importar(Datos_Movimiento_Ruta, Datos_Movimiento_TipoArchivo).then(function (data) {

                            //Respuesta de la importación del archivo
                            var datos = data.replaceAll("Nro", "<br> Nro");

                            datos = datos.replaceAll("Resultado de la importación", "<br>");
                            //LoadSwalBasic('success', 'Resultado de la importación', datos, 'btn btn-success', 'Aceptar');
                            LoadSwalConfirm('succes', 'Resultado de la importación', datos + '<br> <br>  <b> ¿Desea descargar el archivo?  ', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.Buscarerrores);

                        });


                    } else {

                        SrvMovimiento.Importar(Datos_Movimiento_Ruta, Datos_Movimiento_TipoArchivo).then(function (data) {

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

            $('#BtnRuta').dxFileUploader({ value: [] });
        });
    }

});


var datos_Movimiento_operaciones = [
//{ Codigo: 1, Descripcion: 'Causaciones', },
{ Codigo: 2, Descripcion: 'Documentos formato nuevo', },
{ Codigo: 3, Descripcion: 'Documentos formato anterior', },
];
