
var dataPivotVisorGerencial;

var seleccion;
var indexSeleccionado = 0;
var IdSeleccionado;

var gridDatos;

var txt_hgi_Plantilla_Filtros;
var visor_guardar_cambios = true;
var visor_select_grafico;

app.controller('VisorGerencialController', function VisorGerencialController($scope, $rootScope, $location, SrvComboTabla, SrvReportes, SrvPlantillasReportes) {

    $('#visor_tipos_grafico').hide();

    $('#show-data-fields').dxCheckBox({
        text: 'Mostrar campos de datos',
        value: true,
        onValueChanged(data) {
            gridDatos.option('fieldPanel.showDataFields', data.value);
        },
    });

    $('#show-row-fields').dxCheckBox({
        text: 'Mostrar campos de fila',
        value: true,
        onValueChanged(data) {
            gridDatos.option('fieldPanel.showRowFields', data.value);
        },
    });

    $('#show-column-fields').dxCheckBox({
        text: 'Mostrar campos de columna',
        value: true,
        onValueChanged(data) {
            gridDatos.option('fieldPanel.showColumnFields', data.value);
        },
    });

    $('#show-filter-fields').dxCheckBox({
        text: 'Mostrar campos de filtro',
        value: true,
        onValueChanged(data) {
            gridDatos.option('fieldPanel.showFilterFields', data.value);
        },
    });

    //************************************
    $('#showColumnGrandTotals').dxCheckBox({
        text: 'Mostrar Columna Grand Total',
        value: true,
        onValueChanged(data) {
            gridDatos.option('showColumnGrandTotals', data.value);
        },
    });

    $('#showRowGrandTotals').dxCheckBox({
        text: 'Mostrar Fila Grand Total',
        value: true,
        onValueChanged(data) {
            gridDatos.option('showRowGrandTotals', data.value);
        },
    });

    $('#showRowTotals').dxCheckBox({
        text: 'Mostrar Registro Total',
        value: false,
        onValueChanged(data) {
            gridDatos.option('showRowTotals', data.value);
        },
    });

    $('#showColumnTotals').dxCheckBox({
        text: 'Mostrar Columna Total',
        value: false,
        onValueChanged(data) {
            gridDatos.option('showColumnTotals', data.value);
        },
    });

    $('#show-data-chart').dxCheckBox({
        text: 'Mostrar Graficos',
        value: false,
        onValueChanged(data) {
            if (data.value) {
                $('#panel_char_visor').show();
                $('#visor_tipos_grafico').show();
                try {
                    $('#pivotgrid-chart').dxChart('instance').refresh();
                } catch (e) {

                }
            } else {
                $('#panel_char_visor').hide();
                $('#visor_tipos_grafico').hide();

            }
            // gridDatos.option('fieldPanel.showDataFields', data.value);

        },
    });

    sessionStorage.setItem('dx-widget-gallery-pivotgrid-storing', '{"fields":[],"columnExpandedPaths":[],"rowExpandedPaths":[]}');

    //************************************************

    $("#ckkcontraerresultadosreportes").dxCheckBox({
        value: true,
        visible: false,
        text: 'Contraer resultados agrupados',
        onValueChanged: function (data) {
            $('#dataPivotVisorGerencial').dxPivotGrid({
                grouping: {
                    autoExpandAll: !data.value
                }
            })
        }
    });

    generar_analytics('visor_gerencial', 'ingreso');

    //************************************************

    function LimpiarConsultaVisorGerencial() {


        visor_guardar_cambios = true;

        gridDatos = $('#dataPivotVisorGerencial').dxPivotGrid({
            onContextMenuPreparing: contextMenuPreparing,
            stateStoring: {
                enabled: true,
                type: "custom",
                customLoad: function () {

                    try {

                        if (sessionStorage.getItem('dx-widget-gallery-pivotgrid-storing') == "" || sessionStorage.getItem('dx-widget-gallery-pivotgrid-storing') == undefined) {                           
                            return '{"fields":[],"columnExpandedPaths":[],"rowExpandedPaths":[]}';
                        } else {                            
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
                width: "87vw",
                height: "90vh",
            },
            allowFiltering: true,
            allowSorting: true,
            allowColumnResizing: true,
            columnAutoWidth: true,
            allowSortingBySummary: true,
            showBorders: true,
            showColumnGrandTotals: $('#showColumnGrandTotals').dxCheckBox('instance').option().value,
            showRowGrandTotals: $('#showRowGrandTotals').dxCheckBox('instance').option().value,
            showRowTotals: $('#showRowTotals').dxCheckBox('instance').option().value,
            showColumnTotals: $('#showColumnTotals').dxCheckBox('instance').option().value,
            filterRow: {
                visible: true,
                applyFilter: 'auto'
            },
            dataSource: {
                store: null
            },
            grouping: {
                autoExpandAll: !$('#ckkcontraerresultadosreportes').dxCheckBox('instance').option('value')
            },
            groupPanel: {
                allowColumnDragging: true,
                visible: true
            },
            columnResizingMode: "widget",
            rowAlternationEnabled: true,
            showRowLines: true,
            showColumnLines: true,
            hoverStateEnabled: true,
            headerFilter: {
                visible: true
            },
            allowColumnReordering: true,
            scrolling: {
                mode: 'virtual',
                scrollByContent: true,
                scrollByThumb: true,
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

    $('#Visor_Gerencial_Lista_Reportes').dxSelectBox({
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
        $('#Visor_Gerencial_Lista_Reportes').dxSelectBox({
            placeholder: "Seleccione el Reporte",
            dataSource: new DevExpress.data.ArrayStore({
                data: result.Datos,
                key: "StrIdReporte"
            }),
            displayExpr: "StrDescripcion",
            valueExpr: "StrIdReporte",
            onValueChanged: function (data) {
                //Reiniciamos la lista de reportes
                sessionStorage.setItem('dx-widget-gallery-pivotgrid-storing', '{"fields":[],"columnExpandedPaths":[],"rowExpandedPaths":[]}');
                txt_hgi_Reporte_Documentos = data.value;
                var datos_item = data.component.option('selectedItem');
                Ingresar = datos_item.Ingresar;
                Editar = datos_item.Editar;
                Eliminar = datos_item.Eliminar;
                titulo_Reporte_defecto = datos_item.StrDescripcion;
                $('#Reportes_Lista_Plantillas').dxSelectBox({ value: '' });

                //Filtros por Fecha
                if (datos_item.IntTipoFiltro == 0) {
                    var data_fechas = ["Periodo", "Rango", "Fecha"];
                    $("#RBFechas").dxRadioGroup({
                        items: data_fechas,
                        value: data_fechas[0],
                        layout: "horizontal",
                        onValueChanged: function (data) {
                            $('#Visor_Gerencial_PnlFiltroFechas').show();
                            $('#Visor_Gerencial_PnlFiltroPeriodos').hide();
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
                }

                //Filtros por Periodos
                if (datos_item.IntTipoFiltro == 1) {

                    $.ajax({
                        url: sessionStorage.getItem("RutaServicios") + 'api/CalendarioAdmin/ConsultarAnyo?valida_permiso=false', type: 'GET',
                        headers:
                        {
                            'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                        },
                        success: function (datos) {

                            datos.sort((a, b) => b.Codigo - a.Codigo);

                            txt_hgi_Fecha_Desde_Reporte_Documentos = new Date('01-01-' + datos[0].Codigo).toDateString();
                            txt_hgi_Fecha_Hasta_Reporte_Documentos = new Date('01-01-' + datos[0].Codigo).toDateString();

                            $('#Reportes_AnioDesde').dxLookup({
                                items: datos,
                                displayExpr: 'Descripcion',
                                valueExpr: 'Codigo',
                                value: datos[0].Codigo,
                                onValueChanged: function (data) {
                                    if (data.value == "" || data.value == null) {
                                        txt_hgi_Fecha_Desde_Reporte_Documentos = null;
                                    } else {
                                        txt_hgi_Fecha_Desde_Reporte_Documentos = new Date('01-01-' + data.value).toDateString();
                                    }
                                }
                            });

                            $('#Reportes_AnioHasta').dxLookup({
                                items: datos,
                                displayExpr: 'Descripcion',
                                valueExpr: 'Codigo',
                                value: datos[0].Codigo,
                                onValueChanged: function (data) {
                                    if (data.value == "" || data.value == null) {
                                        txt_hgi_Fecha_Hasta_Reporte_Documentos = null;
                                    } else {
                                        txt_hgi_Fecha_Hasta_Reporte_Documentos = new Date('01-01-' + data.value).toDateString();
                                    }
                                }
                            });

                        }, error: function (error) {
                            LoadSwalBasic("error", "Error en el proceso de consulta", error.responseText, 'btn-danger', 'Aceptar');
                        }
                    });

                    var data_fechas = ["Periodo", "Rango", "Año"];
                    $("#RBFechas").dxRadioGroup({
                        items: data_fechas,
                        value: data_fechas[0],
                        layout: "horizontal",
                        onValueChanged: function (data) {
                            $('#Visor_Gerencial_PnlFiltroFechas').hide();
                            $('#Visor_Gerencial_PnlFiltroPeriodos').show();
                            txt_hgi_Tipo_Fecha_Reporte_Documentos = data.value;
                            if (data.value == "Periodo") {
                                $("#Reportes_AnioDesde").dxLookup({ visible: false });
                                $("#Reportes_AnioHasta").dxLookup({ visible: false });
                            }
                            if (data.value == "Rango") {
                                $("#Reportes_AnioDesde").dxLookup({ visible: true });
                                $("#Reportes_AnioHasta").dxLookup({ visible: true });
                            }
                            if (data.value == "Año") {
                                $("#Reportes_AnioDesde").dxLookup({ visible: true });
                                $("#Reportes_AnioHasta").dxLookup({ visible: false });
                            }
                        }
                    });
                }
                //*******************
                Evento_Visor_Gerencial_Lista_Reportes();
                //*******************



            }
        })
    });

    //dataPivotVisorGerencial.option({ disabled: true });
    $("#BtnGuardarPlantillaReporte").dxButton({
        icon: "save",
        hint: "Guardar Plantilla",
        onClick: function (e) {
            $('#wait').show();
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

                //Guarda la plantilla en base de datos
                SrvPlantillasReportes.Guardar(plantilla_usuario).then(function (result) {
                    $('#wait').show();

                    //Guarda la configuracion del pivot en base de datos, asociado a la plantilla
                    sendStorageRequest(txt_hgi_Reporte_Documentos, txt_hgi_Plantilla_Filtros, "text", "PUT", sessionStorage.getItem('dx-widget-gallery-pivotgrid-storing'));
                    //Recarga las plantillas
                    CargarPlantillasReporte();

                    $('#Reportes_Lista_Plantillas').dxSelectBox({ value: $('#SlbListaPlantillas').val() });


                    $('#Reportes_BtnGenerar').click();
                    $('#wait').hide();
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
                sessionStorage.setItem('dx-widget-gallery-pivotgrid-storing', '{"fields":[],"columnExpandedPaths":[],"rowExpandedPaths":[]}');
                SrvPlantillasReportes.Eliminar(txt_hgi_Reporte_Documentos, txt_hgi_Plantilla_Filtros).then(function (result) {
                    Evento_Visor_Gerencial_Lista_Reportes();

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
                Evento_Visor_Gerencial_Lista_Reportes();
            }
        }
    });


    //var data_fechas = ["Periodo", "Rango", "Fecha"];
    //$("#RBFechas").dxRadioGroup({
    //    items: data_fechas,
    //    value: data_fechas[0],
    //    layout: "horizontal",
    //    onValueChanged: function (data) {
    //        txt_hgi_Tipo_Fecha_Reporte_Documentos = data.value;
    //        if (data.value == "Periodo") {
    //            $("#Reportes_FechaDesde").dxDateBox({ visible: false });
    //            $("#Reportes_FechaHasta").dxDateBox({ visible: false });
    //        }
    //        if (data.value == "Rango") {
    //            $("#Reportes_FechaDesde").dxDateBox({ visible: true });
    //            $("#Reportes_FechaHasta").dxDateBox({ visible: true });
    //        }
    //        if (data.value == "Fecha") {
    //            $("#Reportes_FechaDesde").dxDateBox({ visible: true });
    //            $("#Reportes_FechaHasta").dxDateBox({ visible: false });
    //        }
    //    }
    //});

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

    function Evento_Visor_Gerencial_Lista_Reportes() {

        $('#panelGenerar').show();

        LimpiarConsultaVisorGerencial();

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

                        $('#dataPivotVisorGerencial').dxPivotGrid({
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
                $('#panel_char_visor').hide();
                sessionStorage.setItem('dx-widget-gallery-pivotgrid-storing', filtros_columnas);

                const gridDatos = $('#dataPivotVisorGerencial').dxPivotGrid({
                    onContextMenuPreparing: contextMenuPreparing,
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
                    showColumnGrandTotals: $('#showColumnGrandTotals').dxCheckBox('instance').option().value,
                    showRowGrandTotals: $('#showRowGrandTotals').dxCheckBox('instance').option().value,
                    showRowTotals: $('#showRowTotals').dxCheckBox('instance').option().value,
                    showColumnTotals: $('#showColumnTotals').dxCheckBox('instance').option().value,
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

        LimpiarConsultaVisorGerencial();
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
            generar_analytics('visor_gerencial', 'generar reportes');
            $('#wait').show();
            $.ajax({
                url: sessionStorage.getItem("RutaServicios") + '/api/Reportes/Consultar?parametros=' + parametros + '&tipo_fecha=' + txt_hgi_Tipo_Fecha_Reporte_Documentos + '&fecha_desde=' + txt_hgi_Fecha_Desde_Reporte_Documentos + '&fecha_hasta=' + txt_hgi_Fecha_Hasta_Reporte_Documentos + "&reporte=" + txt_hgi_Reporte_Documentos, type: 'GET',
                headers:
                {
                    'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                },
                success: function (datos) {

                    LimpiarConsultaVisorGerencial();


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

    var pivotGridChart = $('#pivotgrid-chart').dxChart({ }).dxChart('instance');

    const visor_tipos_graficos = [
        { Codigo: 'bar', Descripcion: "Gráfico de barras" },
        { Codigo: 'stackedBar', Descripcion: "Gráfico de barras apiladas" },
        //{ Codigo: 'fullStackedBar', Descripcion: "Gráfico de barras apiladas al 100%" },
        { Codigo: 'line', Descripcion: "Gráfico de lineas" },
        { Codigo: 'stackedline', Descripcion: "Gráfico de lineas apiladas" },
        //{ Codigo: 'fullstackedline', Descripcion: "Gráfico de lineas apiladas al 100%" },
        { Codigo: 'spline', Descripcion: "Gráfico de lineas suavizadas" },
        { Codigo: 'stackedspline', Descripcion: "Gráfico de lineas suavizadas apiladas" },
        //{ Codigo: 'fullstackedspline', Descripcion: "Gráfico de lineas suavizadas apiladas al 100%" },
        { Codigo: 'scatter', Descripcion: "Gráfico de dispersión" },
        { Codigo: 'area', Descripcion: "Gráfico de área" },
        { Codigo: 'stackedarea', Descripcion: "Gráfico de área apilada" },
        //{ Codigo: 'fullstackedarea', Descripcion: "Gráfico de área apilada al 100%" },
        { Codigo: 'splinearea', Descripcion: "Gráfico de área suavizada" },
        { Codigo: 'stackedsplinearea', Descripcion: "Gráfico de área suavizada apilada" },
        //{ Codigo: 'fullstackedsplinearea', Descripcion: "Gráfico de área suavizada apilada al 100%" },
        { Codigo: 'steparea', Descripcion: "Gráfico de área de paso" },
    ];

    var tipos_grafico = $('#visor_tipos_grafico').dxSelectBox({
        dataSource: visor_tipos_graficos,
        value: visor_tipos_graficos[0].Codigo,
        inputAttr: { 'aria-label': 'Series Type' },
        displayExpr: "Descripcion",
        valueExpr: "Codigo",
        onValueChanged(e) {
            pivotGridChart.option('commonSeriesSettings.type', e.value);
        },
    }).dxSelectBox('instance');

    function consultadatos(datos) {

         pivotGridChart = $('#pivotgrid-chart').dxChart({
                commonSeriesSettings: {
                    type: tipos_grafico.option('value') == 'bar' ? visor_tipos_graficos[0].Codigo : tipos_grafico.option('value'),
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

        gridDatos = $('#dataPivotVisorGerencial').dxPivotGrid({
            dataSource: {
                store: datos
            },
        }).dxPivotGrid('instance');

        gridDatos.bindChart(pivotGridChart, {
            dataFieldsDisplayMode: 'splitPanes',
            alternateDataFields: true,
        });


        if ($('#show-data-chart').dxCheckBox('instance').option().value) {
            $('#panel_char_visor').show();
        }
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
            },
            fail: function (error) {
                deferred.reject();
            }
        };
        $.ajax(storageRequestSettings);
        return deferred.promise();
    }


    //******************************Estado del Filtro
    function ConsultarCamposPlantilla(reporte, plantilla_usuario, dataType, method, data) {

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



