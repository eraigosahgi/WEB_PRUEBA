var Agregar = false;
var Editar = false;
var Eliminar = false;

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


    //Campos
    SrvComboTabla.ObtenerFiltro({
        Titulo: "Bodega",
        Nombre: 'TomaFisica_Bodega',
        urlapi2: '/api/Bodegas/Consultar?valida_permiso=false',
        ValidarVacio: true,
        index: 0,
        LargoCodigo: 4,
        LargoTexto: 8,
        Campo_Seguridad: "IdSeguridad",
        Nombre_Function: "TeclaEnterTomaFisico_Bodegas();",
        Grupo_Validacion: "ValidarGestionToma_fisico"
    }
).then(function (Datos) {
    $scope.TxtTomaFisica_Bodega = Datos;
    setTimeout(function () {
        $("#txt_filtro_TomaFisica_Bodega").focus();
    }, 1000)
});



    $("#TomaFisica_Cantidad").dxNumberBox({
        tabIndex: 1,
        name: "Cantidad",
        onValueChanged: function (data) {
            Datos_TomaFisica_Cantidad = data.value;
            //Concatenar();
        }
    });


    $("#BtnCargar").dxButton({
        tabIndex: 4,
        icon: 'search',
        text: "Cargar",
        type: "danger",
        validationGroup: ValidarGestionToma_fisico,
        onClick: function (e) {
            ObtenerBodega(txt_hgi_TomaFisica_Bodega);

            var filtros = {

                bodega: (txt_hgi_TomaFisica_Bodega == undefined || txt_hgi_TomaFisica_Bodega == "") ? "" : txt_hgi_TomaFisica_Bodega
            };
        }
    });

    $("#BtnImportar").dxButton({
        //tabIndex: 3,
        icon: 'arrowdown',
        text: "Importar",
        type: "normal",
        onClick: function (e) {
            $('#InputImportarTomaFisica').trigger('click');
        }

    });


    $("#BtnEliminar").dxButton({
        icon: "close",
        text: "Eliminar",
        type: "default",
        onClick: function (e) {
            var result = e.validationGroup.validate();
            if (result.isValid) {
                LoadSwalConfirm('error', 'Proceso', '¿Está seguro de eliminar ?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar');// EliminarTomaFisica, txt_hgi_Documento_idSeguridad);
                //Obtener_TomaFisica_Bodega("");
                $("#TomaFisica_Producto").dxNumberBox("");
                $("#TomaFisica_Precio1").dxNumberBox(0);

            }

        }

    });



    $("#TomaFisica_Producto").dxTextBox({
        tabIndex: 2,
        readOnly: true,
        name: "controlTomaFisica_Producto",
        onValueChanged: function (data) {
            Datos_TomaFisica_Producto = data.value;
        }
    });


    $("#TomaFisica_Precio1").dxTextBox({
        tabIndex: 3,
        readOnly: true,
        name: "controlTomaFisica_Precio1",
        onValueChanged: function (data) {
            Datos_TomaFisica_Precio1 = data.value;
        }
    });



    GuardarTomaFisica = function () {

        var ObjTomaFisica = ({

            IntBodega: txt_hgi_TomaFisica_Bodega,
            IntCantidad: Datos_TomaFisica_Cantidad,
            StrProducto: Datos_TomaFisica_Producto,
            IntPeriodo: Datos_TomaFisica_Precio1

        });



    }

    ObtenerBodega(true);

    //Cargar Grid TomaFisica
    function ObtenerBodega(codigo_bodega) {
        TomaFisica_Storage = [];

        SrvTomaFisica.ObtenerBodega(codigo_bodega).then(function (response) {

            //AlmacenTomaFisica = new DevExpress.data.ArrayStore({
            //    key: "IdSeguridad",
            //    data: response
            //});

            //Cargar Grid TomaFisica
            $("#gridTomaFisica").dxDataGrid({
                dataSource: response,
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

                onToolbarPreparing: function (e) {
                    var dataGrid = e.component;

                    e.toolbarOptions.items.unshift({

                        location: "after",
                        widget: "dxButton",
                        options: {
                            icon: "refresh", elementAttr: { title: "Actualizar" },
                            onClick: function () {
                                ObtenerBodega(codigo_bodega);
                            }
                        }
                    })
                },

                columns: [

                    {
                        caption: "Producto",
                        dataField: "StrProducto",
                        dataType: "string",


                    }, {

                        caption: "Fisico",
                        dataField: "IntFisico",
                        dataType: "int",


                    }, {

                        caption: "Observaciones",
                        dataField: "StrObservaciones",
                        dataType: "string",

                    }, {

                        caption: "Imprimir",
                        dataField: "IntImprimir",
                        dataType: "int",

                    }]
            });


        });

    }



    //Tecla Enter Terceros
    $scope.TeclaEnterTomaFisico_BodegasCtrl = function (data) {
        TeclaEnterToma_Fisico("txt_filtro_TomaFisica_Bodega");
    }



});



//Tecla Enter Transacciones
function TeclaEnterTomaFisico_Bodegas() {
    console.log("Prueba Tecla Enter Bodega");
    angular.element('#TomaFisicaController').scope().TeclaEnterTomaFisico_BodegasCtrl(txt_hgi_TomaFisica_Bodega);
}

