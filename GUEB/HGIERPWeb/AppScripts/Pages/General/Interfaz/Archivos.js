Archivos_Storage = [];
AlmacenArchivos = new DevExpress.data.ArrayStore({
    key: "IdSeguridad",
    data: Archivos_Storage
});

var
Datos_Archivos_tabla_afectar,
Datos_Archivos_Actualizar,
Datos_Archivos_Ruta


app.controller('ArchivosController', function ArchivosController($scope, $rootScope, $location, SrvArchivos) {

    var datos_usuario = JSON.parse(sessionStorage.getItem("DatosUsuario"));


    //Se definen titulos para la pagina y su ubicación
    $('#lbltituloPagina').text("Interfaz");
    $('#lblRutaPagina').text("Interfaz");



    var ValidarGestionArchivos = "ValidarGestionArchivos";
    $("#summary_Archivos").dxValidationSummary(
	{
	    validationGroup: ValidarGestionArchivos
	});


    $("#txtTabla").dxSelectBox({
        tabIndex: 0,
        placeholder: "Seleccione el maestro",
        items: Maestro_opciones,
        onValueChanged: function (data) {
            Datos_Archivos_tabla_afectar = data.value;

            if (sessionStorage.getItem("AplicacionCodigo") == 23) {

                Maestros_Tablas(Datos_Archivos_tabla_afectar);

            } else if (sessionStorage.getItem("AplicacionCodigo") == 25) {

                Maestros_Tablas(Datos_Archivos_tabla_afectar);

            } else if (sessionStorage.getItem("AplicacionCodigo") == 24) {

                Maestros_Tablas(Datos_Archivos_tabla_afectar);

            }
        },

    }).dxValidator({
        validationGroup: ValidarGestionArchivos,
        validationRules: [{
            type: "required",
            message: "Es obligatorio seleccionar el maestro."
        }]
    });


    $("#TxtArchivos_Operacion").dxRadioGroup({
        items: datos_operacion,
        value: datos_operacion[0],
        layout: "vertical",
        tabIndex: 1,
        onValueChanged: function (data) {
            Datos_tabla_afectar = data.value;
        },
        onContentReady: function (e) {
            $('#TxtArchivos_Operacion').keydown(function (data) {
                if (data.keyCode == 13 || data.keyCode == 113) {
                    $("#TxtArchivos_Actualizar").focus();
                }
            });
        }
    });

    $("#TxtArchivos_Formato").dxRadioGroup({
        visible: false,
        items: datos_formato,
        value: datos_formato[0],
        layout: "vertical",
        tabIndex: 3,
    });


    $("#TxtArchivos_Actualizar").dxCheckBox({
        tabIndex: 2,
        text: 'Actualizar',
        onValueChanged: function (data) {
            Datos_Archivos_Actualizar = (data.value) ? true : false;

        }

    });



    //$("#BtnRuta1").dxFileUploader({
    //    selectButtonText: "Elija Archivo Excel",
    //    tabIndex: 3,
    //    allowedFileExtensions: [".xls", ".xlsx"],
    //   // uploadMode: "form",
    //    uploadUrl: sessionStorage.getItem("RutaServicios") + "/api/Archivos/RutaArchivo?Archivo=" + Datos_Archivos_tabla_afectar,
    //    uploadHeaders: { 'Authorization': 'Bearer ' + sessionStorage.getItem("Token") },

    //    onUploaded: function (data) {
    //        console.log(data);
    //        Datos_Archivos_Ruta = data.request.response;
    //    },
    //    onFocusOut: function (data) {
    //        $("#txtRuta").dxTextBox({
    //            value: Datos_Archivos_Ruta,
    //        });

    //    },

    //});

    $('#BtnRuta1').dxFileUploader({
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

        //}).dxValidator({
        //    validationGroup: ValidarGestionArchivos,
        //    validationRules: [{
        //        type: "required",
        //        message: "Es obligatorio seleccionar el archivo para importar."
        //    }]
    });



    $("#txtRuta").dxTextBox({
        tabIndex: 4,
        visible: false,
        onValueChanged: function (data) {
            Datos_Archivos_Ruta = data.value;
        },
    });


    $("#BtnDescargar_Estructura").dxButton({
        tabIndex: 5,
        text: "Descargar",
        icon: "arrowdown",
        //type: "default",
        validationGroup: ValidarGestionArchivos,
        onClick: function (e) {
            var result = e.validationGroup.validate();
            if (result.isValid) {
                {

                    var link_manual = document.getElementById("BtnDescargar_Estructura");


                    if (Datos_Archivos_tabla_afectar == "TblTerceros") {

                        link_manual.href = "https://mi.happgi.com/EstructuraArchivos/EstructuraTerceros.xls";


                    } else if (Datos_Archivos_tabla_afectar == "TblProductos") {

                        link_manual.href = "https://mi.happgi.com/EstructuraArchivos/EstructuraArchivoPlanoProductos.xls";

                    } else if (Datos_Archivos_tabla_afectar == "TblComprobantes") {

                        link_manual.href = "https://mi.happgi.com/EstructuraArchivos/Comprobantes.xls";

                    }
                    else if (Datos_Archivos_tabla_afectar == "TblPlanContablePCGA") {

                        link_manual.href = "https://mi.happgi.com/EstructuraArchivos/EstructuraPlandeCuentas.xls";

                    }
                    else if (Datos_Archivos_tabla_afectar = "TblPlanContableNIIF") {


                        //link_manual.href = "https://mi.happgi.com/EstructuraArchivos/EstructuraPlandeCuenta.xls";

                        link_manual.href = "../../EstructuraArchivos/EstructuraPlandeCuenta.xls";


                    }

                    else if (Datos_Archivos_tabla_afectar == "TblEmpleados") {

                        link_manual.href = "https://mi.happgi.com/EstructuraArchivos/EstructuraEmpleados.xls";

                    } else if (Datos_Archivos_tabla_afectar == "TblConceptosNom") {

                        link_manual.href = "https://mi.happgi.com/EstructuraArchivos/ConceptosNom.xls";
                    }

                }

            }

        }


    });

    $("#BtnArchivos_Generar").dxButton({
        tabIndex: 5,
        text: "Generar",
        icon: "save",
        type: "default",
        validationGroup: ValidarGestionArchivos,
        onClick: function (e) {
            var result = e.validationGroup.validate();
            if (result.isValid) {
                {

                    if (Datos_Archivos_Actualizar == undefined) {

                        Datos_Archivos_Actualizar = false
                    }

                    if (Datos_Archivos_Ruta == "El tipo de archivo no es permitido") {

                        LoadSwalBasic('error', 'Notificación', 'No se puede realizar la importación, elija el archivo excel con la extensión correcta. ', 'btn btn-error', 'Aceptar');

                    } else {

                        SrvArchivos.Importar(Datos_Archivos_Actualizar, Datos_Archivos_tabla_afectar, Datos_Archivos_Ruta).then(function (data) {

                            //Respuesta de la importación del archivo
                            var datos = data.replaceAll("Nro", "<br> Nro");

                            datos = datos.replaceAll("Resultado de la importación", "<br>");
                            //LoadSwalBasic('success', 'Resultado de la importación', datos, 'btn btn-success', 'Aceptar');
                            LoadSwalConfirm('success', 'Resultado de la importación', datos + '<br> <br>  <b> ¿Desea descargar el archivo?  ', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.Buscarerrores);

                        });

                    }

                }

            }

        }


    })

    $rootScope.Buscarerrores = function () {
        SrvArchivos.getfile().then(function (data) {
            LoadSwalBasic('success', 'Notificación', 'El archivo que se descargó contiene los errores de la importación. ', 'btn btn-success', 'Aceptar');

            var ArchivoDescargado = datos_usuario[0].StrIdUsuario;

            var blob = new Blob([data]); var link = document.createElement('a'); link.href = window.URL.createObjectURL(blob); link.download = ArchivoDescargado + "Log.txt"; link.click();

            $('#BtnRuta1').dxFileUploader({ value: [] });
        });
    }

});



var datos_operacion = ["Importar"];

var datos_formato = ["Excel (.xls"];


var Maestro_opciones = ["Terceros", "Productos", "Comprobantes", "PlanContable"];

if (sessionStorage.getItem("AplicacionCodigo") == 25) {

    var Maestro_opciones = ["Empleados", "Conceptos Nom", "Comprobantes", "PlanContable"];


} else if (sessionStorage.getItem("AplicacionCodigo") == 24) {

    var Maestro_opciones = ["Terceros", "Comprobantes", "PlanContable"];

}


function Maestros_Tablas(Maestro_opciones) {

    var datos_usuario = JSON.parse(sessionStorage.getItem("DatosUsuario"));

    if (sessionStorage.getItem("AplicacionCodigo") == 23) {

        switch (Maestro_opciones) {

            case "Terceros":

                Datos_Archivos_tabla_afectar = "TblTerceros"


                break;

            case "Productos":

                Datos_Archivos_tabla_afectar = "TblProductos"

                break;

            case "Comprobantes":

                Datos_Archivos_tabla_afectar = "TblComprobantes"

                break;

            case "PlanContable":

                if (datos_usuario[0].IntModoCo == 0) {

                    Datos_Archivos_tabla_afectar = "TblPlanContablePCGA"

                } else if (datos_usuario[0].IntModoCo == 1) {

                    Datos_Archivos_tabla_afectar = "TblPlanContableNIIF"

                }


                break;



            default:

                if (Datos_Archivos_tabla_afectar == undefined) {

                    LoadSwalBasic('error', 'Notificación', 'Debe seleccionar el maestro. ', 'btn btn-error', 'Aceptar');

                }


                break;

        }


    } else if (sessionStorage.getItem("AplicacionCodigo") == 25) {

        switch (Maestro_opciones) {

            case "Empleados":

                Datos_Archivos_tabla_afectar = "TblEmpleados"


                break;

            case "Conceptos Nom":

                Datos_Archivos_tabla_afectar = "TblConceptosNom"


                break;


            case "Comprobantes":

                Datos_Archivos_tabla_afectar = "TblComprobantes"


                break;

            case "PlanContable":

                if (datos_usuario[0].IntModoCo == 0) {

                    Datos_Archivos_tabla_afectar = "TblPlanContablePCGA"

                } else if (datos_usuario[0].IntModoCo == 1) {

                    Datos_Archivos_tabla_afectar = "TblPlanContableNIIF"

                }




                break;


            default:

                if (Datos_Archivos_tabla_afectar == undefined) {

                    LoadSwalBasic('error', 'Notificación', 'Debe seleccionar el maestro. ', 'btn btn-error', 'Aceptar');

                }

                break;

        }


    } else if (sessionStorage.getItem("AplicacionCodigo") == 24) {

        switch (Maestro_opciones) {

            case "Terceros":


                Datos_Archivos_tabla_afectar = "TblTerceros"


                break;


            case "Comprobantes":


                Datos_Archivos_tabla_afectar = "TblComprobantes"


                break;

            case "PlanContable":

                if (datos_usuario[0].IntModoCo == 0) {

                    Datos_Archivos_tabla_afectar = "TblPlanContablePCGA"

                } else if (datos_usuario[0].IntModoCo == 1) {

                    Datos_Archivos_tabla_afectar = "TblPlanContableNIIF"

                }


                break;


            default:


                if (Datos_Archivos_tabla_afectar == undefined) {

                    LoadSwalBasic('error', 'Notificación', 'Debe seleccionar el maestro. ', 'btn btn-error', 'Aceptar');

                }


                break;

        }



    }



}