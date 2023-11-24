
var dataGridReporte;

var seleccion;
var indexSeleccionado = 0;
var IdSeleccionado;

var gridDatos;

var txt_hgi_Plantilla_Filtros;
var reporte_guardar_cambios = false;
var reporte_cambios_pendientes = false;
app.controller('VisorGerencialController', function VisorGerencialController($scope, $rootScope, $location, SrvComboTabla, SrvReportes, SrvPlantillasReportes) {

    //************************************************

    $("#ckkcontraerresultadosreportes").dxCheckBox({
        value: true,
        visible: false,
        text: 'Contraer resultados agrupados',
        onValueChanged: function (data) {
            $('#dataGridReporte').dxPivotGrid({
                grouping: {
                    autoExpandAll: !data.value
                }
            })
        }
    });

    generar_analytics('reporte', 'ingreso');


    //************************************************

    reporte_guardar_cambios = false;

    function LimpiarConsultaReportes() {



        // sessionStorage.setItem('dx-widget-gallery-pivotgrid-storing', '');


        const gridDatos = $('#dataGridReporte').dxPivotGrid({
            stateStoring: {
                enabled: true,
                type: "custom",
                customLoad: function () {

                    try {

                        if (sessionStorage.getItem('dx-widget-gallery-pivotgrid-storing') == "" || sessionStorage.getItem('dx-widget-gallery-pivotgrid-storing') == undefined) {
                            console.log("Reinicio las plantillas");
                            return '{"fields":[],"columnExpandedPaths":[],"rowExpandedPaths":[]}';
                        } else {
                            console.log("Busco de la sesion");
                            return JSON.parse(sessionStorage.getItem('dx-widget-gallery-pivotgrid-storing'));
                        }

                    } catch (e) {

                    }
                    //console.log('Ingreso en customload ');
                    //try {
                    //    if ($('#Reportes_Lista_Plantillas').dxSelectBox('instance').option().value != "" && $('#Reportes_Lista_Plantillas').dxSelectBox('instance').option().value != undefined) {
                    //        if (filtros_columnas != '') {
                    //            return JSON.parse(filtros_columnas);
                    //        }
                    //    }
                    //} catch (e) {
                    //    console.log('Error en customload: ', filtros_columnas);
                    //}
                },
                customSave: function (state) {
                    sessionStorage.setItem('dx-widget-gallery-pivotgrid-storing', JSON.stringify(state));



                    //console.log('Ingreso en customSave ');
                    //if ($('#Reportes_Lista_Plantillas').dxSelectBox('instance').option().value != "" && $('#Reportes_Lista_Plantillas').dxSelectBox('instance').option().value != undefined) {
                    //    try {
                    //        if (reporte_guardar_cambios) {
                    //            sendStorageRequest(txt_hgi_Reporte_Documentos, txt_hgi_Plantilla_Filtros, "text", "PUT", state);
                    //            sessionStorage.setItem('txt_hgi_Plantilla_Filtros', JSON.stringify(state));
                    //            if (filtros_columnas == null || filtros_columnas == '') {
                    //                ActivarAutoguardado();
                    //            }
                    //        } else {
                    //            console.log("No debe permitir guardar");
                    //            reporte_cambios_pendientes = true;
                    //        }
                    //    } catch (e) {

                    //    }
                    //}
                }
            },
            fieldPanel: {
                visible: true,
                showFilterFields: true,
            },
            fieldChooser: {
                allowSearch: true,
            },
            allowFiltering: true,
            allowSorting: true,
            allowColumnResizing: true,
            columnAutoWidth: true,
            allowSortingBySummary: true,
            allowFiltering: true,
            showBorders: true,
            showColumnGrandTotals: true,
            showRowGrandTotals: true,
            showRowTotals: true,
            showColumnTotals: true,
            filterRow: {
                visible: true,
                applyFilter: 'auto'
            },
            dataSource: {
                store: null
            },
            filterRow: {
                visible: true,
                applyFilter: 'auto'
            },
            grouping: {
                autoExpandAll: !$('#ckkcontraerresultadosreportes').dxCheckBox('instance').option('value')
            },
            //onInitialized(e) {
            //    e.component.option("stateStoring.ignoreColumnOptionNames", ["filterValues"]);
            //},
            //stateStoring: {
            //    enabled: true,
            //    type: 'localStorage',
            //    storageKey: 'dx-widget-gallery-pivotgrid-storing',
            //},

            groupPanel: {
                allowColumnDragging: true,
                visible: true
            },
            columnResizingMode: "widget",
            columnAutoWidth: true,
            rowAlternationEnabled: true,
            showRowLines: true,
            showColumnLines: true,
            showBorders: true, hoverStateEnabled: true
                         , headerFilter: {
                             visible: true
                         }
             , allowColumnResizing: true
             , allowColumnReordering: true,
            scrolling: {
                ///columnRenderingMode: "virtual",
                //mode: "infinite",
                //preloadEnabled: true,
                //renderAsync: undefined,
                //rowRenderingMode: "virtual",
                scrollByContent: true,
                scrollByThumb: true,
                showScrollbar: "always",
                useNative: "auto"
            },
            columnChooser: {
                enabled: true,
                mode: "select",
                title: "Selector de Columnas"
            },
            "export": {
                enabled: true,
                fileName: "Reporte",
                id: "BtnExportar",
                allowExportSelectedData: false, texts: { exportAll: "Exportar a Excel" }
            },
            searchPanel: {
                visible: true,
            },
            //paging: {
            //    pageSize: 20,
            //},
            //pager: {
            //    showPageSizeSelector: true,
            //    allowedPageSizes: [100, 200, 1000],
            //    showInfo: true
            //},

            onToolbarPreparing: function (e) {
                e.toolbarOptions.items.unshift(
                {
                    location: "after",
                    widget: "dxButton",
                    options: {
                        icon: 'exportpdf',
                        text: 'Exportar a PDF',
                        visible: true,
                        onClick() {
                            const doc = new jsPDF();
                            DevExpress.pdfExporter.exportDataGrid({
                                jsPDFDocument: doc,
                                component: gridDatos,
                            }).then(() => {
                                doc.save('Customers.pdf');
                            });
                        },
                    }
                },
                {
                    location: "after",
                    widget: "dxCheckBox",
                    options: {
                        ///icon: 'exportpdf',
                        text: 'Contraer resultados agrupados',
                        visible: true,
                        value: true,
                        onValueChanged: function (data) {
                            $("#ckkcontraerresultadosreportes").dxCheckBox({ value: data.value });
                        },
                    }
                })
            },

        }).dxPivotGrid('instance');
        //try {
        //	$('#filterBuilder').dxFilterBuilder('instance').option('value', null);
        //} catch (e) {

        //}

        $('#panel_char_visor').hide();

    }




    var txt_hgi_Fecha_Desde_Reporte_Documentos = new Date().toDateString();
    var txt_hgi_Fecha_Hasta_Reporte_Documentos = new Date().toDateString();
    var txt_hgi_Reporte_Documentos;

    var txt_hgi_Titulo_Reporte;
    var Ingresar, Editar, Eliminar, titulo_Reporte_defecto;
    var txt_hgi_Tipo_Fecha_Reporte_Documentos = "Periodo";
    var txt_hgi_Expresado_En = "Pesos";
    var combotablaGenerico;

    $('#Reportes_Lista_Reportes').dxSelectBox({
        placeholder: "",
    });

    $('#Reportes_Lista_Plantillas').dxSelectBox({
        placeholder: "Seleccione una Plantilla",
    });

    SrvComboTabla.ObtenerFiltro({
        Nombre: 'Reporte_Usuario',
        Titulo: 'Usuario',
        urlapi: '/api/Usuarios/Consultar?valida_permiso=false',
        ValidarVacio: true,
        index: 1,
        LargoCodigo: 3,
        LargoTexto: 9,
    }).then(function (Datos) {
        $scope.txtPlantillaFiltros_Usuario = Datos;
    });

    $("#BtnCancelarCopiaPlantillaFiltros").dxButton({
        icon: "close",
        text: "Cerrar",
        type: "normal",
        onClick: function (e) {
            cerrarModal('modal_CopiaPlantillaFiltros');
        }
    });

    $("#BtnGuardarCopiaPlantillaFiltros").dxButton({
        icon: "copy",
        text: "Copiar",
        type: "default",
        onClick: function (e) {
            cerrarModal('modal_CopiaPlantillaFiltros');
            SrvPlantillasReportes.CopiarPlantilla(txt_hgi_Reporte_Documentos, txt_hgi_Plantilla_Filtros, txt_hgi_Reporte_Usuario).then(function (result) {
                LoadSwalBasic('success', 'Notificación', "Plantilla copiada con éxito para el usuario " + txt_hgi_Reporte_Usuario, 'btn btn-success', 'Aceptar');
            });
        }
    });

    $("#txtReporteTitulo").dxTextBox({
        value: "",
        showClearButton: true,
        placeholder: "Nombre para guardar la plantilla",
        onValueChanged: function (data) {
            txt_hgi_Titulo_Reporte = data.value;
        }
    });

    //Consultar lista de Reportes a los que tiene permiso	
    SrvReportes.ObtenerReportes("2310411").then(function (result) {
        $('#Reportes_Lista_Reportes').dxSelectBox({
            placeholder: "Seleccione el Reporte",
            dataSource: new DevExpress.data.ArrayStore({
                data: result.Datos,
                key: "StrIdReporte"
            }),
            displayExpr: "StrDescripcion",
            valueExpr: "StrIdReporte",
            onValueChanged: function (data) {
                txt_hgi_Reporte_Documentos = data.value;
                var datos_item = data.component.option('selectedItem');
                Ingresar = datos_item.Ingresar;
                Editar = datos_item.Editar;
                Eliminar = datos_item.Eliminar;
                titulo_Reporte_defecto = datos_item.StrDescripcion;
                $('#Reportes_Lista_Plantillas').dxSelectBox({ value: '' });
                //*******************
                Evento_Reportes_Lista_Reportes();
                //*******************
            }
        })
    });

    //dataGridReporte.option({ disabled: true });
    $("#BtnGuardarPlantillaReporte").dxButton({
        icon: "save",
        hint: "Guardar Plantilla",
        onClick: function (e) {
            if (!txt_hgi_Reporte_Documentos)
                LoadSwalBasic('error', 'Notificación', "Debe seleccionar un Reporte para guardar la plantilla.", 'btn btn-danger', 'Aceptar');
            else if (!$('#SlbListaPlantillas').val()) {

                LoadSwalConfirm('error', 'Notificación', 'Debe seleccionar o digitar el nombre de plantilla para continuar.', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $('#SlbListaPlantillas').focus(), '');
                //LoadSwalBasic('error', 'Notificación', "Debe seleccionar o digitar el nombre de plantilla para continuar.", 'btn btn-danger', 'Aceptar');

            }
            else {



                var filstros = "";

                try {
                    filstros = JSON.stringify($('#filterBuilder').dxFilterBuilder('instance').option('value'));
                } catch (e) {

                }


                var plantilla_usuario =
                              {
                                  StrIdReporte: txt_hgi_Reporte_Documentos,
                                  StrPlantilla: $('#SlbListaPlantillas').val(),
                                  StrPlantillaFiltros: filstros,
                                  StrPlantillaCampos: ''
                              };


                SrvPlantillasReportes.Guardar(plantilla_usuario).then(function (result) {

                    sendStorageRequest(txt_hgi_Reporte_Documentos, txt_hgi_Plantilla_Filtros, "text", "PUT", sessionStorage.getItem('dx-widget-gallery-pivotgrid-storing'));

                    //$('#wait2').show();
                    CargarPlantillasReporte();

                    $('#Reportes_Lista_Plantillas').dxSelectBox({ value: $('#SlbListaPlantillas').val() });

                    reporte_guardar_cambios = true;

                    //if (!reporte_cambios_pendientes) {
                    //    //$('#wait2').hide();
                    //}


                });
            }
        }
    });
    $("#BtnEliminarPlantillaReporte").dxButton({
        icon: "clear",
        hint: "Eliminar Plantilla",
        onClick: function (e) {
            if (!txt_hgi_Reporte_Documentos)
                LoadSwalBasic('error', 'Notificación', "Debe seleccionar un Reporte para eliminar la plantilla.", 'btn btn-danger', 'Aceptar');
            else if (!txt_hgi_Plantilla_Filtros)
                LoadSwalBasic('error', 'Notificación', "Debe seleccionar una plantilla para continuar.", 'btn btn-danger', 'Aceptar');
            else {
                SrvPlantillasReportes.Eliminar(txt_hgi_Reporte_Documentos, txt_hgi_Plantilla_Filtros).then(function (result) {
                    Evento_Reportes_Lista_Reportes();
                    $('#dataGridReporte').dxPivotGrid({
                        dataSource: {
                            store: null
                        }
                    });
                    $('#Reportes_Lista_Plantillas').dxSelectBox({ value: '' });
                });
            }
        }
    });
    $("#BtnCopiarPlantillaReporte").dxButton({
        icon: "copy",
        hint: "Copiar Plantilla",
        onClick: function (e) {
            if (!txt_hgi_Reporte_Documentos)
                LoadSwalBasic('error', 'Notificación', "Debe seleccionar un Reporte para copiar la plantilla.", 'btn btn-danger', 'Aceptar');
            else if (!txt_hgi_Plantilla_Filtros)
                LoadSwalBasic('error', 'Notificación', "Debe seleccionar una plantilla para continuar.", 'btn btn-danger', 'Aceptar');
            else {
                abrirModal("modal_CopiaPlantillaFiltros");
            }
        }
    });
    $("#BtnCargarPlantillaDefectoReporte").dxButton({
        icon: "refresh",
        hint: "Cargar Plantilla Defecto",
        onClick: function (e) {
            if (!txt_hgi_Reporte_Documentos)
                LoadSwalBasic('error', 'Notificación', "Debe seleccionar un Reporte para copiar la plantilla.", 'btn btn-danger', 'Aceptar');
            else {
                Evento_Reportes_Lista_Reportes();
            }
        }
    });


    var data_fechas = ["Periodo", "Rango", "Fecha"];
    $("#RBFechas").dxRadioGroup({
        items: data_fechas,
        value: data_fechas[0],
        layout: "horizontal",
        onValueChanged: function (data) {
            txt_hgi_Tipo_Fecha_Reporte_Documentos = data.value;
            if (data.value == "Periodo") {
                $("#Reportes_FechaDesde").dxDateBox({ visible: false });
                $("#Reportes_FechaHasta").dxDateBox({ visible: false });
            }
            if (data.value == "Rango") {
                $("#Reportes_FechaDesde").dxDateBox({ visible: true });
                $("#Reportes_FechaHasta").dxDateBox({ visible: true });
            }
            if (data.value == "Fecha") {
                $("#Reportes_FechaDesde").dxDateBox({ visible: true });
                $("#Reportes_FechaHasta").dxDateBox({ visible: false });
            }
        }
    });
    $("#Reportes_FechaDesde").dxDateBox({
        type: "date",
        visible: false,
        value: new Date().toDateString(),
        displayFormat: "yyyy-MM-dd",
        onValueChanged: function (data) {
            if (data.value == "" || data.value == null) {
                txt_hgi_Fecha_Desde_Reporte_Documentos = null;
            } else {
                txt_hgi_Fecha_Desde_Reporte_Documentos = new Date(data.value).toDateString();
            }
        }
        , onKeyDown: function (data) {
        }
    });
    $("#Reportes_FechaHasta").dxDateBox({
        type: "date",
        visible: false,
        value: new Date().toDateString(),
        displayFormat: "yyyy-MM-dd",
        onValueChanged: function (data) {
            if (data.value == "" || data.value == null) {
                txt_hgi_Fecha_Hasta_Reporte_Documentos = null;
            } else {
                txt_hgi_Fecha_Hasta_Reporte_Documentos = new Date(data.value).toDateString();
            }
        }
        , onKeyDown: function (data) {
        }
    });

    function Evento_Reportes_Lista_Reportes() {

        $('#panelGenerar').show();

        LimpiarConsultaReportes();

        if (txt_hgi_Reporte_Documentos) {
            //Consultar Los filtros
            $.ajax({
                url: sessionStorage.getItem("RutaServicios") + '/api/Reportes/ConsultarFiltros?reporte=' + txt_hgi_Reporte_Documentos, type: 'GET',
                headers:
                {
                    'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                },
                success: function (datos) {

                    try {


                        $('#filterBuilder').dxFilterBuilder('instance').option('value', null);


                    } catch (e) {

                    }


                    DevExpress.localization.locale('es');

                    $("#filterBuilder").dxFilterBuilder({
                        fields: datos,
                        groupOperationDescriptions: {
                            and: "Donde"
                        },
                        filterOperationDescriptions: {
                            equal: "=",
                        },
                        maxGroupLevel: 0,
                        groupOperations: ['and'],
                    });

                    //ReporteGenerarReporte();

                }, error: function (error) {
                    LoadSwalBasic("error", "Error en el proceso de consulta", error);
                }
            });


            //Consultar los campos del reporte
            //Consultar Los filtros
            $.ajax({
                url: sessionStorage.getItem("RutaServicios") + '/api/ReportesCampos/ObtenerCamposdelReporte?reporte=' + txt_hgi_Reporte_Documentos, type: 'GET',
                headers:
                {
                    'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                },
                success: function (datos) {
                    try {
                        //Se agregan los campos a la lista para seleccionar el campo por el que desean sumar en la agrupacion					

                        $('#dataGridReporte').dxPivotGrid({
                            dataSource: {
                                fields: datos.Lista_Columna,
                            }
                        });

                    } catch (e) {

                    }
                }, error: function (error) {
                    LoadSwalBasic("error", "Error en el proceso de consulta", error);
                }
            });

            CargarPlantillasReporte();
        }


    }

    function CargarPlantillasReporte() {
        SrvPlantillasReportes.ObtenerPlantillaReportes(txt_hgi_Reporte_Documentos).then(function (result) {

            $('#Reportes_Lista_Plantillas').dxSelectBox({
                placeholder: "Seleccione una Plantilla",
                dataSource: new DevExpress.data.ArrayStore({
                    data: result,
                    key: "Plantilla"
                }),
                displayExpr: "Plantilla",
                valueExpr: "Plantilla",
                acceptCustomValue: true,
                searchEnabled: true,
                inputAttr: {
                    id: "SlbListaPlantillas",
                },
                onFocusOut: function (data) {
                    $('#Reportes_Lista_Plantillas').dxSelectBox({ placeholder: "" });
                    $('#SlbListaPlantillas').val(txt_hgi_Plantilla_Filtros);
                },
                onKeyUp: function (data) {
                    txt_hgi_Plantilla_Filtros = $('#SlbListaPlantillas').val();
                },
                onValueChanged: function (data) {

                    if (data.value != undefined && data.value != "") {

                        var datos_item = data.component.option('selectedItem');
                        try {
                            txt_hgi_Plantilla_Filtros = datos_item.Plantilla;
                            //LimpiarConsultaReportes();
                            //ReporteGenerarReporte();


                            ActivarAutoguardado();

                        } catch (e) {

                        }
                        $("#txtReporteTitulo").dxTextBox({ value: txt_hgi_Plantilla_Filtros });

                        if (datos_item != null) {
                            CargarPlantillaReportes(datos_item);
                        }

                    } else
                        txt_hgi_Plantilla_Filtros = data.component.option('selectedItem');
                }
            });

            ActivarAutoguardado();
        });
    }

    function ActivarAutoguardado() {
        if (txt_hgi_Plantilla_Filtros != undefined) {
            SrvPlantillasReportes.ConsultarCamposPlantilla(txt_hgi_Reporte_Documentos, txt_hgi_Plantilla_Filtros).then(function (filtros_columnas) {
                $('#wait').hide();

                sessionStorage.setItem('dx-widget-gallery-pivotgrid-storing', filtros_columnas);

                const gridDatos = $('#dataGridReporte').dxPivotGrid({
                    stateStoring: {
                        enabled: true,
                        type: "custom",
                        customLoad: function () {
                            try {

                                if (sessionStorage.getItem('dx-widget-gallery-pivotgrid-storing') == "" || sessionStorage.getItem('dx-widget-gallery-pivotgrid-storing') == undefined) {
                                    console.log("Reinicio las plantillas");
                                    return '{"fields":[],"columnExpandedPaths":[],"rowExpandedPaths":[]}';
                                } else {
                                    console.log("Busco de la sesion");
                                    return JSON.parse(sessionStorage.getItem('dx-widget-gallery-pivotgrid-storing'));
                                }

                            } catch (e) {

                            }
                        },
                        customSave: function (state) {
                            sessionStorage.setItem('dx-widget-gallery-pivotgrid-storing', JSON.stringify(state));
                        }
                    },
                    fieldPanel: {
                        visible: true,
                        showFilterFields: true,
                    },
                    fieldChooser: {
                        allowSearch: true,
                    },
                    allowFiltering: true,
                    allowSorting: true,
                    allowColumnResizing: true,
                    columnAutoWidth: true,
                    allowSortingBySummary: true,
                    allowFiltering: true,
                    showBorders: true,
                    showColumnGrandTotals: true,
                    showRowGrandTotals: true,
                    showRowTotals: true,
                    showColumnTotals: true,
                    filterRow: {
                        visible: true,
                        applyFilter: 'auto'
                    },
                    dataSource: {
                        store: null
                    },
                    filterRow: {
                        visible: true,
                        applyFilter: 'auto'
                    },
                    grouping: {
                        autoExpandAll: !$('#ckkcontraerresultadosreportes').dxCheckBox('instance').option('value')
                    },
                    //onInitialized(e) {
                    //    e.component.option("stateStoring.ignoreColumnOptionNames", ["filterValues"]);
                    //},
                    //stateStoring: {
                    //    enabled: true,
                    //    type: 'localStorage',
                    //    storageKey: 'dx-widget-gallery-pivotgrid-storing',
                    //},

                    groupPanel: {
                        allowColumnDragging: true,
                        visible: true
                    },
                    columnResizingMode: "widget",
                    columnAutoWidth: true,
                    rowAlternationEnabled: true,
                    showRowLines: true,
                    showColumnLines: true,
                    showBorders: true, hoverStateEnabled: true
                        , headerFilter: {
                            visible: true
                        }
            , allowColumnResizing: true
            , allowColumnReordering: true,
                    scrolling: {
                        ///columnRenderingMode: "virtual",
                        //mode: "infinite",
                        //preloadEnabled: true,
                        //renderAsync: undefined,
                        //rowRenderingMode: "virtual",
                        scrollByContent: true,
                        scrollByThumb: true,
                        showScrollbar: "always",
                        useNative: "auto"
                    },
                    columnChooser: {
                        enabled: true,
                        mode: "select",
                        title: "Selector de Columnas"
                    },
                    "export": {
                        enabled: true,
                        fileName: "Reporte",
                        id: "BtnExportar",
                        allowExportSelectedData: false, texts: { exportAll: "Exportar a Excel" }
                    },
                    searchPanel: {
                        visible: true,
                    },
                    onToolbarPreparing: function (e) {
                        e.toolbarOptions.items.unshift(
                        {
                            location: "after",
                            widget: "dxButton",
                            options: {
                                icon: 'exportpdf',
                                text: 'Exportar a PDF',
                                visible: true,
                                onClick() {
                                    const doc = new jsPDF();
                                    DevExpress.pdfExporter.exportDataGrid({
                                        jsPDFDocument: doc,
                                        component: gridDatos,
                                    }).then(() => {
                                        doc.save('Customers.pdf');
                                    });
                                },
                            }
                        },
                        {
                            location: "after",
                            widget: "dxCheckBox",
                            options: {
                                ///icon: 'exportpdf',
                                text: 'Contraer resultados agrupados',
                                visible: true,
                                value: true,
                                onValueChanged: function (data) {
                                    $("#ckkcontraerresultadosreportes").dxCheckBox({ value: data.value });
                                },
                            }
                        })
                    },

                }).dxPivotGrid('instance');


            });
        }
    }

    function CargarPlantillaReportes(datos_item) {

        try {
            var datos = JSON.parse(datos_item.StrPlantillaFiltros);
        } catch (e) {

        }


        $('#filterBuilder').dxFilterBuilder('instance').option('value', datos);



        LimpiarConsultaReportes();


    }




    $("#Reportes_BtnGenerar").dxButton({
        stylingMode: "contained",
        text: "Generar",
        type: "success",
        width: 120,
        onClick: function (e) {
            ReporteGenerarReporte();
        }
    });

    function ReporteGenerarReporte() {
        if (txt_hgi_Reporte_Documentos != undefined && txt_hgi_Reporte_Documentos != "") {
            const parametros = $('#filterBuilder').dxFilterBuilder('instance').option('value');

            //window.jsPDF = window.jspdf.jsPDF;
            //applyPlugin(window.jsPDF);
            generar_analytics('reporte', 'generar reportes');
            $('#wait').show();
            $.ajax({
                url: sessionStorage.getItem("RutaServicios") + '/api/Reportes/Consultar?parametros=' + parametros + '&tipo_fecha=' + txt_hgi_Tipo_Fecha_Reporte_Documentos + '&fecha_desde=' + txt_hgi_Fecha_Desde_Reporte_Documentos + '&fecha_hasta=' + txt_hgi_Fecha_Hasta_Reporte_Documentos + "&reporte=" + txt_hgi_Reporte_Documentos, type: 'GET',
                headers:
                {
                    'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                },
                success: function (datos) {

                    LimpiarConsultaReportes();


                    consultadatos(datos);
                    $('#wait').hide();
                }, error: function (error) {
                    $('#wait').hide();
                    LoadSwalBasic("error", "Error en el proceso de consulta", error.responseText, 'btn-btn-danger', 'Aceptar');
                }
            });
        } else {

            LoadSwalBasic('error', 'Notificación', "Debe seleccionar un reporte ", 'btn btn-danger', 'Aceptar');
        }
    }


    function consultadatos(datos) {

        const pivotGridChart = $('#pivotgrid-chart').dxChart({
            commonSeriesSettings: {
                type: 'bar',
            },
            tooltip: {
                enabled: true,
                format: 'currency',
                customizeTooltip(args) {
                    return {
                        html: `${args.seriesName} | Total<div class='currency'>${args.valueText}</div>`,
                    };
                },
            },
            size: {
                height: 200,
            },
            adaptiveLayout: {
                width: 450,
            },
        }).dxChart('instance');


        gridDatos = $('#dataGridReporte').dxPivotGrid({
            dataSource: {
                store: datos
            },
        }).dxPivotGrid('instance');

        gridDatos.bindChart(pivotGridChart, {
            dataFieldsDisplayMode: 'splitPanes',
            alternateDataFields: true,
        });

        $('#panel_char_visor').show();
        var d = $('#pivotgrid-chart').dxChart('instance').refresh();
    }




    function contextMenuPreparing(e) {
        const dataSource = e.component.getDataSource();
        const sourceField = e.field;
        if (sourceField) {
            if (!sourceField.groupName || sourceField.groupIndex === 0) {
                e.items.push({
                    text: 'Ocultar',
                    onItemClick() {
                        let fieldIndex;
                        if (sourceField.groupName) {
                            fieldIndex = dataSource
                              .getAreaFields(sourceField.area, true)[sourceField.areaIndex]
                              .index;
                        } else {
                            fieldIndex = sourceField.index;
                        }
                        dataSource.field(fieldIndex, {
                            area: null,
                        });
                        dataSource.load();
                    },
                });
            }
            if (sourceField.dataType === 'number') {
                const setSummaryType = function (args) {
                    dataSource.field(sourceField.index, {
                        summaryType: args.itemData.value,
                    });
                    dataSource.load();
                };
                const menuItems = [];
                e.items.push({ text: 'Tipo de Calculo', items: menuItems });
                $.each(['Sum', 'Avg', 'Min', 'Max'], (_, summaryType) => {
                    const summaryTypeValue = summaryType.toLowerCase();
                    menuItems.push({
                        text: summaryType,
                        value: summaryType.toLowerCase(),
                        onItemClick: setSummaryType,
                        selected: e.field.summaryType === summaryTypeValue,
                    });
                });
            }
        }
    }



    function sendStorageRequest(reporte, plantilla_usuario, dataType, method, data) {
        var deferred = new $.Deferred;
        var storageRequestSettings = {
            url: sessionStorage.getItem("RutaServicios") + '/api/PlantillaReportes/Storage?reporte=' + reporte + '&plantilla_usuario=' + plantilla_usuario,
            headers: {
                //"Accept": "text/html",
                //"Content-Type": "text/html",
                'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
            },
            method: method,
            //data: data ? JSON.stringify(data) : null,
            data: data ? data : null,
            dataType: dataType,
            success: function (data) {
                deferred.resolve(data);
                console.log("Se guardan cambios ");
                reporte_guardar_cambios = false;
                //$('#dataGridReporte').dxPivotGrid({ paging: { pageSize: 10 } });
                //$('#wait2').hide();
                reporte_cambios_pendientes = false;
            },
            fail: function (error) {
                deferred.reject();
                console.log("Error al guardar cambios ");
                reporte_guardar_cambios = false;
                reporte_cambios_pendientes = false;
                //$('#dataGridReporte').dxPivotGrid({ paging: { pageSize: 10 } });
                //$('#wait2').hide();
            }
        };
        $.ajax(storageRequestSettings);
        return deferred.promise();
    }


    //$('#filterBuilder').dxFilterBuilder({
    //	//fields,
    //	//value: filter,
    //});

    //$('#apply').dxButton({
    //	text: 'Aplicar Condiciones',
    //	type: 'default',
    //	onClick() {
    //		const filter = $('#filterBuilder').dxFilterBuilder('instance').option('value');
    //		$('#dataGridReporte').dxPivotGrid('instance').option('filterValue', filter);
    //	},
    //});


    //******************************Estado del Filtro
    function ConsultarCamposPlantilla(reporte, plantilla_usuario, dataType, method, data) {
        //var deferred = new $.Deferred;
        var storageRequestSettings = {
            url: sessionStorage.getItem("RutaServicios") + '/api/PlantillaReportes/Storage?reporte=' + reporte + '&plantilla_usuario=' + plantilla_usuario,
            headers:
                {
                    'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                },
            method: method,
            dataType: dataType,
            success: function (data) {
                //deferred.resolve(data);
                console.log(data);
                return data;
            },
            fail: function (error) {
                //deferred.reject();
                console.log(error);
                return error;
            }
        };
        //if (data) {
        //	storageRequestSettings.data = JSON.stringify(data);
        //}
        $.ajax(storageRequestSettings);
        //return deferred.promise();
    }

    function ActualizarCamposPlantilla(reporte, plantilla_usuario, dataType, method, datos) {

        //var plantilla_usuario =
        //					  {
        //					  	StrIdReporte: txt_hgi_Reporte_Documentos,
        //					  	StrPlantilla: txt_hgi_Titulo_Reporte,
        //					  	StrPlantillaFiltros: filstros,
        //					  	StrPlantillaCampos: ''
        //					  };

        //
        var deferred = new $.Deferred;
        var storageRequestSettings = {
            url: sessionStorage.getItem("RutaServicios") + '/api/PlantillaReportes/Storage?reporte=' + reporte + '&plantilla_usuario=' + plantilla_usuario,
            headers:
                {
                    'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                },
            //data: JSON.stringify(datos),
            method: method,
            dataType: dataType,
            success: function (data) {
                deferred.resolve(data);
            },
            fail: function (error) {
                deferred.reject();
            }
        };
        if (datos) {
            storageRequestSettings.data = JSON.stringify(datos);
        }
        $.ajax(storageRequestSettings);
        return deferred.promise();
    }

});



function TeclaEnterReporteDocumentos_1() {

    angular.element('#VisorGerencialController').scope().TeclaEnterReporteDocumentos_1Ctrl(txt_hgi_Lista_Filtro_1);
}

function TeclaEnterReporteDocumentos_2() {

    angular.element('#VisorGerencialController').scope().TeclaEnterReporteDocumentos_2Ctrl(txt_hgi_Lista_Filtro_2);
}
function TeclaEnterReporteDocumentos_3() {

    angular.element('#VisorGerencialController').scope().TeclaEnterReporteDocumentos_3Ctrl(txt_hgi_Lista_Filtro_3);
}
function TeclaEnterReporteDocumentos_4() {

    angular.element('#VisorGerencialController').scope().TeclaEnterReporteDocumentos_4Ctrl(txt_hgi_Lista_Filtro_4);
}
function TeclaEnterReporteDocumentos_5() {

    angular.element('#VisorGerencialController').scope().TeclaEnterReporteDocumentos_5Ctrl(txt_hgi_Lista_Filtro_5);
}
function TeclaEnterReporteDocumentos_6() {

    angular.element('#VisorGerencialController').scope().TeclaEnterReporteDocumentos_6Ctrl(txt_hgi_Lista_Filtro_6);
}
function TeclaEnterReporteDocumentos_7() {

    angular.element('#VisorGerencialController').scope().TeclaEnterReporteDocumentos_7Ctrl(txt_hgi_Lista_Filtro_7);
}
