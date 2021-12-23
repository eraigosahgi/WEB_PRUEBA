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

    //$rootScope.Edicion = response.Edicion;

    //$rootScope.ValidaEdicionAplicativoArchivos($rootScope.Edicion)


    //$("#summary_Archivos").dxValidationSummary({ validationGroup: Archivos });

    $("#txtTabla").dxSelectBox({
        placeholder: "Seleccione el maestro",
        tabIndex: 0,
        items: Maestro_opciones,
        //displayExpr: "Descripcion",
        //keyExpr: "Codigo",
        searchEnabled: true,
        onValueChanged: function (data) {
            Datos_Archivos_tabla_afectar = data.value;
        }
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
                    $("#TxtArchivos_Formato").focus();
                }
            });
        }
    });


    $("#TxtArchivos_Formato").dxRadioGroup({
        visible: false,
        items: datos_formato,
        value: datos_formato[0],
        layout: "vertical",
        //tabIndex: 2,
    });


    $("#TxtArchivos_Actualizar").dxCheckBox({
        tabIndex: 2,
        text: 'Actualizar',
        onValueChanged: function (data) {
            Datos_Archivos_Actualizar = (data.value) ? true : false;

        },
    });



    $("#txtRuta").dxTextBox({
        tabIndex: 3,
        onValueChanged: function (data) {
            Datos_Archivos_Ruta = Datos_Archivos_Ruta1;
        }
    });

    $("#BtnRuta1").dxFileUploader({
        selectButtonText: "Elija Archivo Excel",
        tabIndex: 4,
        allowedFileExtensions: [".xls"],
        uploadUrl: sessionStorage.getItem("RutaServicios") + "/api/Archivos/RutaArchivo?ruta=" +Datos_Archivos_Ruta1,
        uploadHeaders: { 'Authorization': 'Bearer ' + sessionStorage.getItem("Token") },
        onValueChanged: function (data) {
            Datos_Archivos_Ruta1 = data.value;
        },
        onClick: function (e) {
            $('#InputImportarRuta').trigger('click');
        },
        onFocusIn: function (data) {
            $("#txtRuta").dxTextBox({
                value: Datos_Archivos_Ruta1 });
        },
    })

    $("#BtnGenerar").dxButton({
        tabIndex: 5,
        text: "Generar",
        icon: "save",
        type: "default",
        onClick: function (e) {
            if (Datos_Archivos_Actualizar == undefined) {
                Datos_Archivos_Actualizar = false
            }
            SrvArchivos.Importar(Datos_Archivos_Actualizar, Datos_Archivos_tabla_afectar, Datos_Archivos_Ruta1).then(function (data) { });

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



