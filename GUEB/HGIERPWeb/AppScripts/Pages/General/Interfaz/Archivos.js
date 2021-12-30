Archivos_Storage = [];
AlmacenArchivos = new DevExpress.data.ArrayStore({
    key: "IdSeguridad",
    data: Archivos_Storage
});

var
Datos_Archivos_tabla_afectar,
Datos_Archivos_Actualizar,
Datos_Archivos_Ruta,
Datos_Archivos_Ruta1




app.controller('ArchivosController', function ArchivosController($scope, $rootScope, $location, SrvArchivos) {

    //Se definen titulos para la pagina y su ubicación
    $('#lbltituloPagina').text("Interfaz");
    $('#lblRutaPagina').text("Interfaz");



    var ValidarGestionArchivos = "ValidarGestionArchivos";
    $("#summary_Archivos").dxValidationSummary(
	{
	    validationGroup: ValidarGestionArchivos
	});



    $("#txtTabla").dxSelectBox({
        placeholder: "Seleccione el maestro",
        tabIndex: 0,
        items: Maestro_opciones,
        searchEnabled: true,
        onValueChanged: function (data) {
            Datos_Archivos_tabla_afectar = data.value;
        }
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



    $("#BtnRuta1").dxFileUploader({
        selectButtonText: "Elija Archivo Excel",
        tabIndex: 3,
        allowedFileExtensions: [".xls", ".xlsx"],
        uploadUrl: sessionStorage.getItem("RutaServicios") + "/api/Archivos/RutaArchivo?Archivo=" + Datos_Archivos_tabla_afectar,
        uploadHeaders: { 'Authorization': 'Bearer ' + sessionStorage.getItem("Token") },

        onFocusOut: function (data) {
            $("#txtRuta").dxTextBox({
                value: Datos_Archivos_Ruta1,
            });

        },
        onUploaded: function (data) {

            Datos_Archivos_Ruta1 = data.request.response;
        },


    })


    $("#txtRuta").dxTextBox({
        tabIndex: 4,
        onValueChanged: function (data) {
            Datos_Archivos_Ruta = Datos_Archivos_Ruta1;
        },
    }).dxValidator({
        validationGroup: ValidarGestionArchivos,
        validationRules: [{
            type: "required",
            message: "Es obligatoria la ruta."
        }]
    });




    $("#BtnGenerar").dxButton({
        tabIndex: 5,
        text: "Generar",
        icon: "save",
        type: "default",
        validationGroup: ValidarGestionArchivos,
        onClick: function (e) {
            var result = e.validationGroup.validate();
            if (result.isValid) {
                if (Datos_Archivos_Actualizar == undefined) {

                    Datos_Archivos_Actualizar = false

                }

                if (Datos_Archivos_Ruta1 == undefined) {

                    alert("Seleccione el archivo");

                } else {

                    SrvArchivos.ObtenerRutaArchivo(Datos_Archivos_tabla_afectar).then(function (data) { });

                }



                SrvArchivos.Importar(Datos_Archivos_Actualizar, Datos_Archivos_tabla_afectar, Datos_Archivos_Ruta1).then(function (data) { });
            }

        }
    })


});


var Maestro_opciones = ["Terceros", "Productos", "Transacciones", "Comprobantes", "Plan contable"];

if (sessionStorage.getItem("AplicacionCodigo") == 25) {

    var Maestro_opciones = ["Empleados", "Conceptos Nom", "Comprobantes", "Plan contable"];


} else if (sessionStorage.getItem("AplicacionCodigo") == 24) {

    var Maestro_opciones = ["Terceros", "Comprobantes", "Plan contable"];

}


var datos_operacion = ["Importar"];

var datos_formato = ["Excel (.xls"];

//var datos_formato = [
//{ Codigo: 0, Descripcion: 'Excel (.xls)', },
////{ Codigo: 1, Descripcion: 'Importar', },
//];



