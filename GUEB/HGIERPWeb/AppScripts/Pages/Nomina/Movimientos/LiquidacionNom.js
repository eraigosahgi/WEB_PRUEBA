var Agregar = false;
var Editar = false;
var Eliminar = false;

EmpleadosLiquidacion_Storage = [];
AlmacenEmpleadosLiquidacion = new DevExpress.data.ArrayStore({
    key: "IdSeguridad",
    data: EmpleadosLiquidacion_Storage
});


Netos_Storage = [];
AlmacenNetos = new DevExpress.data.ArrayStore({
    key: "IdSeguridad",
    data: Netos_Storage
});


app.controller('LiquidacionNomGestion', function LiquidacionNomGestion($scope, $rootScope, $location, SrvLiquidacionNom, SrvComboTabla) {


    var Tecla_Enter_Empleado = true;
    var datos_usuario = JSON.parse(sessionStorage.getItem("DatosUsuario"));

    //Se definen titulos para la pagina y su ubicación
    $('#lbltituloPagina').text("Liquidación por empleado");
    $('#lblRutaPagina').text("LiquidacionEmpleado")

    var ValidarGestionLiquidacion = "ValidarGestionBancos";
    $("#summary_Liquidacion").dxValidationSummary(
	{
	    validationGroup: ValidarGestionLiquidacion
	});

    SrvComboTabla.ObtenerFiltro({
        Titulo: "Empleado",
        Nombre: 'NominaEmpleado',
        urlapi: '/api/Empleados/Consultar?valida_permiso=false',
        Nombre_Function: "TeclaEnterLiquidacionNomEmpleados();",
        ValidarVacio: true,
        index: 4,
        LargoCodigo: 3,
        LargoTexto: 8,
        //Grupo_Validacion: ValidarGestionLiquidacion,
    }).then(function (Datos) {
        $scope.txtMaestroLiquidarNom_Empleado = Datos;
        setTimeout(function () {
            $("#txt_filtro_NominaEmpleado").focus();
        }, 1000);
    });



    //Grid Empleados
    LimpiarEmpleadosLiquidacion(true)

    function LimpiarEmpleadosLiquidacion(empleado) {
        EmpleadosLiquidacion_Storage = [];

        AlmacenEmpleadosLiquidacion = new DevExpress.data.ArrayStore({
            key: "StrIdSeguridad",
            data: []
        });

        //Cargar Grid Productos
        $("#gridLiquidacionEmpleado").dxDataGrid({
            dataSource: {
                store: AlmacenEmpleadosLiquidacion,
                reshapeOnPush: true
            },
            onToolbarPreparing: function (e) {
                var dataGrid = e.component;

                e.toolbarOptions.items.unshift({

                    location: "after",
                    widget: "dxButton",
                    options: {
                        icon: "refresh", elementAttr: { title: "Actualizar" },
                        onClick: function () {
                            ObtenerLiquidacion(empleado);
                            ObtenerNeto(empleado, datos_usuario[0].IntAnoAd, datos_usuario[0].IntPeriodoAd);
                            CampoConcepto();
                        }
                    }
                })
            },

            columns: [

            {
                caption: "Concepto",
                dataField: "StrConcepto",
                dataType: "string"

            }, {
                caption: "Contrato",
                dataField: "IntContrato",
                dataType: "int"

            }, {
                caption: "Documento",
                dataField: "IntDocumento",
                dataType: "int"

            }, {
                caption: "Fecha",
                dataField: "DatFecha",
                dataType: "datetime",
                format: "yyyy-MM-dd"


            }, {

                caption: "Sucursal",
                dataField: "StrSucursal",
                dataType: "string"

            }, {

                caption: "CCosto",
                dataField: "StrCCosto",
                dataType: "string"

            }, {

                caption: "Sub CCosto",
                dataField: "StrSubCCosto",
                dataType: "string"

            },

             {

                 caption: "Horas",
                 dataField: "intHoras",
                 dataType: "int"

             },
            {

                caption: "Valor",
                dataField: "intValor",
                dataType: "int"

            },

            ]
        });

    }

    //Obtener información
    function ObtenerLiquidacion(empleado) {
        EmpleadosLiquidacion_Storage = [];

        SrvLiquidacionNom.ObtenerPorEmpleado(txt_hgi_NominaEmpleado, datos_usuario[0].IntAnoAd, datos_usuario[0].IntPeriodoAd).then(function (response) {

            //AlmacenEmpleadosLiquidacion = new DevExpress.data.ArrayStore({
            //    key: "IdSeguridad",
            //    data: response
            //});

            //Cargar Grid EmpleadosLiquidacion
            $("#gridLiquidacionEmpleado").dxDataGrid({
                dataSource: response,
                "export": {
                    enabled: true,
                    fileName: "EmpleadosLiquidacion",
                    id: "BtnExportar",
                    allowExportSelectedData: false, texts: { exportAll: "Exportar a Excel" }
                },
                rowAlternationEnabled: true,
                showRowLines: true,
                showColumnLines: true,
                allowColumnResizing: true,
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
                                ObtenerLiquidacion(txt_hgi_NominaEmpleado);
                                ObtenerNeto(txt_hgi_NominaEmpleado, datos_usuario[0].IntAnoAd, datos_usuario[0].IntPeriodoAd);
                                CampoConcepto();
                            }
                        }
                    })
                },

                columns: [

            {
                caption: "Concepto",
                dataField: "StrConcepto",
                dataType: "string"

            }, {
                caption: "Contrato",
                dataField: "IntContrato",
                dataType: "int"

            }, {
                caption: "Documento",
                dataField: "IntDocumento",
                dataType: "int"

            }, {
                caption: "Fecha",
                dataField: "DatFecha",
                dataType: "datetime",
                format: "yyyy-MM-dd"


            }, {

                caption: "Sucursal",
                dataField: "StrSucursal",
                dataType: "string"

            }, {

                caption: "CCosto",
                dataField: "StrCCosto",
                dataType: "string"

            }, {

                caption: "Sub CCosto",
                dataField: "StrSubCCosto",
                dataType: "string"

            },

             {

                 caption: "Horas",
                 dataField: "intHoras",
                 dataType: "int"

             },
            {

                caption: "Valor",
                dataField: "intValor",
                dataType: "int"

            },

                ]
            });


        });

    }



    SrvComboTabla.ObtenerFiltro({
        Nombre: 'Concepto',
        urlapi: '/api/ConceptosNom/Consultar?valida_permiso=false',
        ValidarVacio: true,
        index: 4,
        LargoCodigo: 3,
        LargoTexto: 8,
        //Grupo_Validacion: ValidarGestionLiquidacion,
    }).then(function (Datos) {
        $scope.txtMaestroLiquidarNom_Concepto = Datos;
    });


    //Grid Netos
    LimpiarNetos(true)

    function LimpiarNetos(neto) {
        Netos_Storage = [];

        AlmacenNetos = new DevExpress.data.ArrayStore({
            key: "StrIdSeguridad",
            data: []
        });

        //Cargar Grid Productos
        $("#gridNeto").dxDataGrid({
            dataSource: {
                store: AlmacenNetos,
                reshapeOnPush: true
            },
            //onToolbarPreparing: function (e) {
            //    var dataGrid = e.component;

            //    e.toolbarOptions.items.unshift({

            //        location: "after",
            //        widget: "dxButton",
            //        options: {
            //            icon: "refresh", elementAttr: { title: "Actualizar" },
            //            onClick: function () {
            //                ObtenerLiquidacion(txt_hgi_NominaEmpleado);
            //            }
            //        }
            //    })
            //},

            columns: [

            {
                caption: "Contrato",
                dataField: "IntContrato",
                dataType: "int"

            }, {
                caption: "Documento",
                dataField: "IntDocumento",
                dataType: "int"

            }, {
                caption: "Valor Neto",
                dataField: "intValorNetos",
                dataType: "int"

            }

            ]
        });

    }

    function ObtenerNeto(empleado) {
        Netos_Storage = [];

        SrvLiquidacionNom.ObtenerNeto(txt_hgi_NominaEmpleado, datos_usuario[0].IntAnoAd, datos_usuario[0].IntPeriodoAd).then(function (response) {

            //AlmacenEmpleadosLiquidacion = new DevExpress.data.ArrayStore({
            //    key: "IdSeguridad",
            //    data: response
            //});

            //Cargar Grid EmpleadosLiquidacion
            $("#gridNeto").dxDataGrid({
                dataSource: response,
                "export": {
                    enabled: true,
                    fileName: "Netos",
                    id: "BtnExportar",
                    allowExportSelectedData: false, texts: { exportAll: "Exportar a Excel" }
                },
                rowAlternationEnabled: true,
                showRowLines: true,
                showColumnLines: true,
                showBorders: true,
                focusedRowEnabled: true,
                allowColumnResizing: true,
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
                                ObtenerNeto(empleado, datos_usuario[0].IntAnoAd, datos_usuario[0].IntPeriodoAd);
                            }
                        }
                    })
                },

                columns: [

                {
                    caption: "Contrato",
                    dataField: "IntContrato",
                    dataType: "int"

                }, {
                    caption: "Documento",
                    dataField: "IntDocumento",
                    dataType: "int"

                }, {
                    caption: "Valor Neto",
                    dataField: "intValorNetos",
                    dataType: "int"

                }

                ]
            });


        });

    }



    function CampoConcepto() {

        SrvLiquidacionNom.ObtenerEmpleado(txt_hgi_NominaEmpleado, datos_usuario[0].IntAnoAd, datos_usuario[0].IntPeriodoAd).then(function (data) {

            Set_Concepto(data.Datos.StrConcepto);

        });

    }


    //Tecla Enter Empleado
    $scope.TeclaEnterLiquidacionNomEmpleadosCtrl = function (txt_hgi_NominaEmpleado) {

        // Obtener la información de la grid Liquidación
        SrvLiquidacionNom.ObtenerPorEmpleado(txt_hgi_NominaEmpleado, datos_usuario[0].IntAnoAd, datos_usuario[0].IntPeriodoAd).then(function (response) {
            ObtenerLiquidacion(response.Datos);

            CampoConcepto();
        });


        // Obtener la información de la grid Neto
        SrvLiquidacionNom.ObtenerNeto(txt_hgi_NominaEmpleado, datos_usuario[0].IntAnoAd, datos_usuario[0].IntPeriodoAd).then(function (response) {
            ObtenerNeto(response.Datos);
        });


    }



});


////Tecla Enter Empleado
function TeclaEnterLiquidacionNomEmpleados() {

    angular.element('#LiquidacionNomGestion').scope().TeclaEnterLiquidacionNomEmpleadosCtrl(txt_hgi_NominaEmpleado);
}

