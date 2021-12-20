Archivos_Storage = [];
AlmacenArchivos = new DevExpress.data.ArrayStore({
    key: "IdSeguridad",
    data: Archivos_Storage
});

var Lista_Datos_CarteraAsumeCantidad = [];

app.controller('ArchivosController', function ArchivosController($scope, $rootScope, $location, SrvPerfiles, SrvDatosFijos) {

    //Se definen titulos para la pagina y su ubicación
    $('#lbltituloPagina').text("Interfaz");
    $('#lblRutaPagina').text("Interfaz");


    //$("#summary_Archivos").dxValidationSummary({ validationGroup: GrupoArchivos });

    $("#txtTabla").dxSelectBox({
        placeholder: "Seleccione el maestro",
        tabIndex: 0,
        items: Maestro_opciones,
        searchEnabled: true,
        //onValueChanged: function (data) {
        //    Datos_CarteraAsumeCantidad = data.value;
        //}
    });



    $("#TxtArchivos_Operacion").dxRadioGroup({
        items: datos_operacion,
        value: datos_operacion[0],
        layout: "vertical",
        tabIndex: 1,

        onContentReady: function (e) {
            $('#TxtArchivos_Operacion').keydown(function (data) {
                if (data.keyCode == 13 || data.keyCode == 113) {
                    $("#TxtArchivos_Formato").focus();
                }
            });
        }
    });


    $("#TxtArchivos_Formato").dxRadioGroup({
        items: datos_formato,
        value: datos_formato[0],
        layout: "vertical",
        tabIndex: 2,
    });


    $("#TxtArchivos_Actualizar").dxCheckBox({
        //tabIndex: 1006,
        text: 'Actualizar',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;
            //Datos_ControlFecha = data.value;
        }
    });

    $("#BtnGenerar").dxButton({
        text: "Generar",
        icon: "save",
        type: "default",
    })



    $("#txtRuta").dxTextBox({
        tabIndex: 0,
        //onValueChanged: function (data) {
        //    Datos_Dian_NroResolucion = data.value;
        //}
    });


    $("#BtnRuta1").dxButton({
        icon: "link",
        onClick: function (e) {
            $('#InputImportarRuta').trigger('click');
        }
    })

});


var Maestro_opciones = ["Terceros", "Productos", "Transacciones", "Comprobantes", "Plan contable"];

 if (sessionStorage.getItem("AplicacionCodigo") == 25) {

    var Maestro_opciones = ["Empleados", "Conceptos Nom", "Comprobantes", "Plan contable"];


} else if (sessionStorage.getItem("AplicacionCodigo") == 24) {

    var Maestro_opciones = ["Terceros", "Comprobantes", "Plan contable"];

}

var datos_operacion = ["Exportar", "Importar"];

var datos_formato = ["Excel (.xls"];

//var datos_formato = [
//{ Codigo: 0, Descripcion: 'Excel (.xls)', },
////{ Codigo: 1, Descripcion: 'Importar', },
//];



