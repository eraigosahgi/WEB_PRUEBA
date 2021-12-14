Archivos_Storage = [];
AlmacenArchivos = new DevExpress.data.ArrayStore({
    key: "IdSeguridad",
    data: Archivos_Storage
});

app.controller('ArchivosController', function ArchivosController($scope, $rootScope, $location, SrvPerfiles) {

    //Se definen titulos para la pagina y su ubicación
    $('#lbltituloPagina').text("Interfaz");
    $('#lblRutaPagina').text("Interfaz");


    //$("#summary_Archivos").dxValidationSummary({ validationGroup: GrupoArchivos });

    ////SrvDatosFijos.AsumeCantidad().then(function (Datos) {
    ////    Lista_Datos_CarteraAsumeCantidad = Datos;
    ////$("#txtTabla").dxSelectBox({
    //$("#txtTabla").dxTextBox({
    //        tabIndex: 1038,
    //        dataSource: Datos,
    //        displayExpr: "Descripcion",
    //        valueExpr: "Codigo",
    //        value: 0,
    //        searchEnabled: true,
    //        //onValueChanged: function (data) {
    //        //    Datos_CarteraAsumeCantidad = data.value;
    //        //}
    //    });
    ////    $("#TxtTransaccion_Cartera_AsumeCantidad").dxSelectBox({ value: Lista_Datos_CarteraAsumeCantidad[SeleccionarItem(Lista_Datos_CarteraAsumeCantidad, 0)].Codigo });
    ////});



    $("#txtTabla").dxTextBox({
        tabIndex: 0,
        name: "Tabla",
        //onValueChanged: function (data) {
        //    Datos_Dian_NroResolucion = data.value;
        //}
    });



    $("#TxtArchivos_Operacion").dxRadioGroup({
        tabIndex: 1,
        items: datos_operacion,
        layout: "vertical",
        displayExpr: "Descripcion",
        valueExpr: "Codigo",
        //onValueChanged: function (data) {
        //    Datos_Doc_Plazo = data.value;
        //},
        onContentReady: function (e) {
            $('#TxtArchivos_Operacion').keydown(function (data) {
                if (data.keyCode == 13 || data.keyCode == 113) {
                    $("#TxtArchivos_Formato").focus();
                }
            });
        }
    });


    $("#TxtArchivos_Formato").dxRadioGroup({
        tabIndex: 2,
        items: datos_formato,
        layout: "vertical",
        displayExpr: "Descripcion",
        valueExpr: "Codigo",
        //onValueChanged: function (data) {
        //    Datos_Doc_Plazo = data.value;
        //},
        //onContentReady: function (e) {
        //    $('#TxtTransaccion_Doc_Plazo').keydown(function (data) {
        //        if (data.keyCode == 13 || data.keyCode == 113) {
        //            $("#TxtTransaccion_Doc_Margen").focus();
        //        }
        //    });
        //}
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


    setTimeout(function () {
        $('#Tabla').focus();
    }, 500);







});



var datos_operacion = [
{ Codigo: 0, Descripcion: 'Exportar', },
{ Codigo: 1, Descripcion: 'Importar', },
];


var datos_formato = [
{ Codigo: 0, Descripcion: 'Excel (.xls)', },
//{ Codigo: 1, Descripcion: 'Importar', },
];



