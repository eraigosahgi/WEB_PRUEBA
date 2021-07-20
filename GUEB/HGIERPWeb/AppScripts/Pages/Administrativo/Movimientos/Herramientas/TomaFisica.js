TomaFisica_Storage = [];
AlmacenTomaFisica = new DevExpress.data.ArrayStore({
    key: "IdSeguridad",
    data: TomaFisica_Storage
});

var
Datos_TomaFisica_Cantidad,
Datos_TomaFisica_Producto,
Datos_TomaFisica_Precio1



app.controller('TomaFisicaController', function TomaFisicaController($scope, $rootScope, $location, SrvComboTabla, SrvTomaFisica, SrvBodegas) {

    $('#lbltituloPagina').text("Toma Fisica");
    $('#lblRutaPagina').text("TomaFisica");

    var ValidarGestionToma_fisico = "ValidarGestionPermisos";
    $("#summary_permisos_usuarios").dxValidationSummary({
        validationGroup: ValidarGestionToma_fisico
    });


    SrvComboTabla.ObtenerFiltro({
        Titulo: "Bodega",
        Nombre: 'TomaFisica_Bodega',
        urlapi: '/api/Bodegas/Consultar?valida_permiso=false',
        ValidarVacio: true,
        index: 0,
        LargoCodigo: 3,
        LargoTexto: 9,
        //Nombre_Function: "TeclaEnterPermisosUsuario();",
        Grupo_Validacion: "ValidarGestionToma_fisico"
    }).then(function (Datos) {
        $scope.TomaFisica_Bodega = Datos;
        setTimeout(function () {
            $("#txt_filtro_TomaFisica_Bodega").focus();
        }, 1000);
    });


    $("#TomaFisica_Cantidad").dxNumberBox({
        tabIndex: 1,
        name: "Cantidad",
        onValueChanged: function (data) {
            Datos_TomaFisica_Cantidad = data.value;
        }
    });


    /* TomaFisica */
    //ObtenerTomaFisica(true)



    //function ObtenerTomaFisica() {
    //    TomaFisica_Storage = [];

    //       SrvTomaFisica.Obtener().then(function (response) {

    //AlmacenTomaFisica = new DevExpress.data.ArrayStore({
    //    key: "IdSeguridad",
    //    data: response
    //});

    //Cargar Grid TomaFisica
    $("#gridTomaFisica").dxDataGrid({
        //dataSource: response,
        rowAlternationEnabled: true,
        showRowLines: true,
        showColumnLines: true,
        showBorders: true,
        focusedRowEnabled: true,
        keyExpr: "IdSeguridad",
        filterRow: {
            visible: true,
            applyFilter: "auto"
        },
        headerFilter: {
            visible: true
        },
        paging: {
            pageSize: 10
        },
        pager: {
            showPageSizeSelector: true,
            allowedPageSizes: [10, 15, 20],
            showInfo: true
        },
        columns: [

            {
                caption: "Producto",
                dataField: "StrProducto",
                dataType: "string",

            },
            {
                caption: "Fisico",
                dataField: "IntFisico",
                dataType: "int",


            },
            {

                caption: "Observaciones",
                dataField: "StrObservaciones",
                dataType: "string",
                width: "50%"

            },
            {

                caption: "Imprimir",
                dataField: "IntImprimir",
                //dataType: "date",
            }]
    });


    //});

    //}

    $("#BtnCargar").dxButton({
        tabIndex: 2,
        //icon: 'load',
        text: "Cargar",
        type: "danger",
        validationGroup: ValidarGestionToma_fisico,
        //onClick: function (e) {
        //    var result = e.validationGroup.validate();
        //    if (result.isValid) {
        //        GuardarBancos();
        //    }
        //}
    });

    $("#BtnImportar").dxButton({
        //icon: 'icon-import',
        text: "Importar",
        type: "normal",
        //onClick: function (e) {
        //    $("#PnlgridBancos").show();
        //    $("#PnlGestionBancos").hide();
        //}
    });


    $("#BtnEliminar").dxButton({
        tabIndex: 4,
        icon: "close",
        text: "Eliminar",
        type: "default",
        //onClick: function (e) {
        //    $("#PnlgridBancos").show();
        //    $("#PnlGestionBancos").hide();
        //}
    });



    $("#TomaFisica_Producto").dxTextBox({
        //tabIndex: 1,
        readOnly: true,
        name: "controlTomaFisica_Producto",
        onValueChanged: function (data) {
            Datos_TomaFisica_Producto = data.value;
        }
    });


    $("#TomaFisica_Precio1").dxTextBox({
        //tabIndex: 1,
        readOnly: true,
        name: "controlTomaFisica_Precio1",
        onValueChanged: function (data) {
            Datos_TomaFisica_Precio1 = data.value;
        }
    });












});