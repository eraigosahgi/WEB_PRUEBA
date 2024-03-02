// Instanciar variables globales
var txt_hgi_ADRCostos_Usuario;

app.controller('ADRCostosController', function ADRCostosController($scope, $rootScope, $location, SrvComboTabla, SrvReportes, SrvPlantillasReportes) {

    var dataGridReporteADRCostos;

    var lista_modulos = JSON.parse(sessionStorage.getItem("ListadoModulos"));
    if (lista_modulos != undefined || lista_modulos != null) {

        for (var i = 0; i < lista_modulos.length; i++) {
            if (lista_modulos[i].AplicacionCodigo == sessionStorage.getItem("AplicacionCodigo")) {
                $rootScope.Edicion = lista_modulos[i].EdicionAplicativo;
                break;
            }
        }

    }

    var seleccion;
    var indexSeleccionado = 0;
    var IdSeleccionado,
        gridDatos,
        datos_item,
        txt_hgi_ADRCostos_Plantilla,
        txt_hgi_ADRCostos_Reporte,
        txt_hgi_ADRCostos_TituloReporte;

    var reporte_cambios_pendientes = false;

    var txt_hgi_Fecha_Desde_Reporte_CostosAdministrativo = new Date().toDateString();
    var txt_hgi_Fecha_Hasta_Reporte_CostosAdministrativo = new Date().toDateString();
    //************************************************

    let ADRCostos_CodigoPermiso = 23500210;

    var ADRCostos_ResumenValidacion = "ADRCostos_ResumenValidacion";
    $("#ADRCostos_ResumenValidacion").dxValidationSummary(
	{
	    validationGroup: ADRCostos_ResumenValidacion
	});

    $("#ckkcontraerresultadosADRCostos").dxCheckBox({
        value: true,
        visible: false,
        text: 'Contraer resultados agrupados',
        onValueChanged: function (data) {
            $('#dataGridReporteADRCostos').dxDataGrid({
                grouping: {
                    autoExpandAll: !data.value
                }
            })
        }
    });

    generar_analytics('reporte', 'ingreso');

    function LimpiarConsultaADRCostos() {

        gridDatos = $('#dataGridReporteADRCostos').dxDataGrid({

            calculateSortValue: function (row) {
                return row.HeadingSortValue;
            },
            dataSource: null,
            filterRow: {
                visible: true,
                applyFilter: 'auto'
            },
            grouping: {
                autoExpandAll: !$('#ckkcontraerresultadosADRCostos').dxCheckBox('instance').option('value')
            },
            onInitialized(e) {
                e.component.option("stateStoring.ignoreColumnOptionNames", ["filterValues"]);
            },
            stateStoring: {
                enabled: true,
                type: "custom",
                customLoad: function () {
                    try {

                        if (sessionStorage.getItem('dx-widget-gallery-data-grid-storing') == "" || sessionStorage.getItem('dx-widget-gallery-data-grid-storing') == undefined) {
                            return '';
                        } else {
                            return JSON.parse(sessionStorage.getItem('dx-widget-gallery-data-grid-storing'));
                        }

                    } catch (e) {

                    }
                },
                customSave: function (state) {
                    sessionStorage.setItem('dx-widget-gallery-data-grid-storing', JSON.stringify(state));
                }
            },
            groupPanel: {
                allowColumnDragging: true,
                visible: true
            },
            columnResizingMode: "widget",
            columnAutoWidth: true,
            rowAlternationEnabled: true,
            showRowLines: true,
            showColumnLines: true,
            showBorders: true,
            hoverStateEnabled: true,
            headerFilter: {
                visible: true
            },
            allowColumnResizing: true,
            allowColumnReordering: true,
            scrolling: {
                scrollByContent: true,
                scrollByThumb: true,
                showScrollbar: "always",
                useNative: "auto"
            },
            columnChooser: {
                enabled: true,
                mode: "select",
                title: "Selector de columnas"
            },
            "export": {
                enabled: true,
                fileName: "Reporte de Costos Administrativo",
                id: "ADRCostos_BtnExportar",
                allowExportSelectedData: false, texts: { exportAll: "Exportar a Excel" }
            },
            searchPanel: {
                visible: true,
            },
            paging: {
                pageSize: 20,
            },
            pager: {
                showPageSizeSelector: true,
                allowedPageSizes: [100, 200, 1000],
                showInfo: true
            },
            onToolbarPreparing: function (e) {
                e.toolbarOptions.items.unshift(
				{
				    location: "after",
				    widget: "dxButton",
				    options: {
				        icon: 'exportpdf',
				        //text: 'Exportar a PDF',
				        visible: false,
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
                            $("#ckkcontraerresultadosADRCostos").dxCheckBox({ value: data.value });
                        },
                    }
                })
            },
            //*************************************
        }).dxDataGrid('instance');
    }

    var Ingresar, Editar, Eliminar, titulo_Reporte_defecto;
    var txt_hgi_Tipo_Fecha_Reporte_Costos = "Periodo";
    var txt_hgi_Expresado_En = "Pesos";
    var combotablaGenerico;

    //$('#ADRCostos_Lista_ADRCostos').dxSelectBox({
    //    placeholder: "",
    //});

    $('#ADRCostos_Lista_Plantillas').dxSelectBox({
        placeholder: "Seleccione una plantilla",
    });

    // Usuario
    CargarListaLookup("/api/Usuarios/ConsultarNew?valida_permiso=false", "ADRCostos_ModalCopiarPlantilla_Usuario", "Usuarios", "StrIdUsuario", "StrNombre", 1);
    var ADRCostos_ModalCopiarPlantilla_Usuario = $("#ADRCostos_ModalCopiarPlantilla_Usuario").dxLookup({
        tabIndex: ADRCostos_CodigoPermiso,
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (e) {
            // Obtener valor del campo
            txt_hgi_ADRCostos_Usuario = e.value;

            // Obtener index campo
            var index = $("#ADRCostos_ModalCopiarPlantilla_Usuario").dxLookup("instance").option().tabIndex;

            // Validar campo vacío
            if (txt_hgi_ADRCostos_Usuario == '' || txt_hgi_ADRCostos_Usuario == null) {
                $('#ADRCostos_ModalCopiarPlantilla_Usuario').dxLookup({}).dxValidator({
                    validationGroup: ADRCostos_ResumenValidacion,
                    validationRules: [
                        {
                            type: 'required',
                            message: 'Usuario requerido(a)'
                        },
                    ]
                });

                // Enfocar Usuario
                ADRCostos_ModalCopiarPlantilla_Usuario.focus();
            } else {
                // Enfocar botón Copiar		
                ADRCostos_ModalCopiarPlantilla_BtnGuardarCopiaPlantilla.focus();
            }
        },
    }).dxValidator({
        validationGroup: ADRCostos_ResumenValidacion,
        validationRules: [
            {
                type: 'required',
                message: 'Usuario requerido(a)'
            },
        ]
    }).dxLookup('instance');

    // Botón Copiar del modal Copiar plantilla
    const ADRCostos_ModalCopiarPlantilla_BtnGuardarCopiaPlantilla = $("#ADRCostos_ModalCopiarPlantilla_BtnGuardarCopiaPlantilla").dxButton({
        tabIndex: ADRCostos_CodigoPermiso + 1,
        icon: "copy",
        text: "Copiar",
        type: "default",
        validationGroup: ADRCostos_ResumenValidacion,
        onClick: function (e) {
            // Validar si todos los campos del formulario están llenos
            var result = e.validationGroup.validate();
            if (result.isValid) {
                // Cerrar modal Copiar plantilla
                cerrarModal('ADRCostos_ModalCopiarPlantilla');

                // Copiar plantilla
                SrvPlantillasReportes.CopiarPlantilla(txt_hgi_ADRCostos_Reporte, txt_hgi_ADRCostos_Plantilla, txt_hgi_ADRCostos_Usuario).then(function (result) {
                    LoadSwalBasic('success', 'Notificación', "Plantilla copiada con éxito para el usuario " + txt_hgi_ADRCostos_Usuario, 'btn btn-success', 'Aceptar');
                });
            } else {
                // Enfocar campo Usuario
                ADRCostos_ModalCopiarPlantilla_Usuario.focus();
            }
        }
    }).dxButton('instance');

    // Botón Cancelar del modal Copiar plantilla
    $("#ADRCostos_ModalCopiarPlantilla_BtnCancelarCopiaPlantilla").dxButton({
        icon: "close",
        text: "Cancelar",
        type: "normal",
        onClick: function (e) {
            cerrarModal('ADRCostos_ModalCopiarPlantilla');
        }
    });

    // Título reporte
    $("#ADRCostos_TituloReporte").dxTextBox({
        value: "",
        showClearButton: true,
        placeholder: "Nombre para guardar la plantilla",
        onValueChanged: function (data) {
            txt_hgi_ADRCostos_TituloReporte = data.value;
        }
    });

    //Consultar lista de ADRCostos a los que tiene permiso	
    SrvReportes.ObtenerReportesXSubGrupo("2350021").then(function (result) {
        $('#ADRCostos_Lista_ADRCostos').dxSelectBox({
            placeholder: "Seleccione el reporte",
            dataSource: new DevExpress.data.ArrayStore({
                data: result.Datos,
                key: "StrIdReporte"
            }),
            displayExpr: "StrDescripcion",
            valueExpr: "StrIdReporte",
            value: result.Datos[0].StrIdReporte,
            onSelectionChanged: function (data) {
                //Reiniciamos la lista de ADRCostos
                sessionStorage.setItem('dx-widget-gallery-data-grid-storing', '{}');

                txt_hgi_ADRCostos_Reporte = data.selectedItem.StrIdReporte;
                datos_item = data.component.option('selectedItem');
                Ingresar = datos_item.Ingresar;
                Editar = datos_item.Editar;
                Eliminar = datos_item.Eliminar;
                titulo_Reporte_defecto = datos_item.StrDescripcion;
                $('#ADRCostos_Lista_Plantillas').dxSelectBox({ value: '' });

                //Filtros por Fecha
                if (datos_item.IntTipoFiltro == 0) {
                    var data_fechas = ["Periodo", "Rango", "Fecha"];
                    $("#RBFechasADRCostos").dxRadioGroup({
                        items: data_fechas,
                        value: data_fechas[0],
                        layout: "horizontal",
                        onValueChanged: function (data) {
                            $('#ADRCostos_PnlFiltroFechas').show();
                            $('#ADRCostos_PnlFiltroPeriodos').hide();
                            txt_hgi_Tipo_Fecha_Reporte_Costos = data.value;
                            if (data.value == "Periodo") {
                                $("#ADRCostos_FechaDesde").dxDateBox({ visible: false });
                                $("#ADRCostos_FechaHasta").dxDateBox({ visible: false });
                            }
                            if (data.value == "Rango") {
                                $("#ADRCostos_FechaDesde").dxDateBox({ visible: true });
                                $("#ADRCostos_FechaHasta").dxDateBox({ visible: true });
                            }
                            if (data.value == "Fecha") {
                                $("#ADRCostos_FechaDesde").dxDateBox({ visible: true });
                                $("#ADRCostos_FechaHasta").dxDateBox({ visible: false });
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

                            txt_hgi_Fecha_Desde_Reporte_CostosAdministrativo = new Date('01-01-' + datos[0].Codigo).toDateString();
                            txt_hgi_Fecha_Hasta_Reporte_CostosAdministrativo = new Date('01-01-' + datos[0].Codigo).toDateString();

                            $('#ADRCostos_AnioDesde').dxLookup({
                                items: datos,
                                displayExpr: 'Descripcion',
                                valueExpr: 'Codigo',
                                value: datos[0].Codigo,
                                onValueChanged: function (data) {
                                    if (data.value == "" || data.value == null) {
                                        txt_hgi_Fecha_Desde_Reporte_CostosAdministrativo = null;
                                    } else {
                                        txt_hgi_Fecha_Desde_Reporte_CostosAdministrativo = new Date('01-01-' + data.value).toDateString();
                                    }
                                }
                            });

                            $('#ADRCostos_AnioHasta').dxLookup({
                                items: datos,
                                displayExpr: 'Descripcion',
                                valueExpr: 'Codigo',
                                value: datos[0].Codigo,
                                onValueChanged: function (data) {
                                    if (data.value == "" || data.value == null) {
                                        txt_hgi_Fecha_Hasta_Reporte_CostosAdministrativo = null;
                                    } else {
                                        txt_hgi_Fecha_Hasta_Reporte_CostosAdministrativo = new Date('01-01-' + data.value).toDateString();
                                    }
                                }
                            });

                        }, error: function (error) {
                            LoadSwalBasic("error", "Error en el proceso de consulta", error.responseText, 'btn-danger', 'Aceptar');
                        }
                    });

                    var data_fechas = ["Periodo", "Rango", "Año"];
                    $("#RBFechasADRCostos").dxRadioGroup({
                        items: data_fechas,
                        value: data_fechas[0],
                        layout: "horizontal",
                        onValueChanged: function (data) {
                            $('#ADRCostos_PnlFiltroFechas').hide();
                            $('#ADRCostos_PnlFiltroPeriodos').show();
                            txt_hgi_Tipo_Fecha_Reporte_Costos = data.value;
                            if (data.value == "Periodo") {
                                $("#ADRCostos_AnioDesde").dxLookup({ visible: false });
                                $("#ADRCostos_AnioHasta").dxLookup({ visible: false });
                            }
                            if (data.value == "Rango") {
                                $("#ADRCostos_AnioDesde").dxLookup({ visible: true });
                                $("#ADRCostos_AnioHasta").dxLookup({ visible: true });
                            }
                            if (data.value == "Año") {
                                $("#ADRCostos_AnioDesde").dxLookup({ visible: true });
                                $("#ADRCostos_AnioHasta").dxLookup({ visible: false });
                            }
                        }
                    });
                }

                //*******************
                Evento_ADRCostos_Lista_ADRCostos();
                //*******************
            }
        })
    });

    // Botón Guardar plantilla
    $("#ADRCostos_BtnGuardarPlantilla").dxButton({
        icon: "save",
        hint: "Guardar plantilla",
        onClick: function (e) {
            if (!txt_hgi_ADRCostos_Reporte)
                LoadSwalBasic('error', 'Notificación', "Debe seleccionar un Reporte para guardar la plantilla.", 'btn btn-danger', 'Aceptar');
            else if (!$('#ADRCostos_SlbListaPlantillas').val()) {
                LoadSwalConfirm('error', 'Notificación', 'Debe seleccionar o digitar el nombre de plantilla para continuar.', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $('#ADRCostos_SlbListaPlantillas').focus(), '');
            }
            else {

                var filstros = "";

                try {
                    filstros = JSON.stringify($('#ADRCostos_filterBuilder').dxFilterBuilder('instance').option('value'));
                } catch (e) { }

                var plantilla_usuario =
				{
				    StrIdReporte: txt_hgi_ADRCostos_Reporte,
				    StrPlantilla: $('#ADRCostos_SlbListaPlantillas').val(),
				    StrPlantillaFiltros: filstros,
				    StrPlantillaCampos: ''
				};

                SrvPlantillasReportes.Guardar(plantilla_usuario).then(function (result) {
                    $('#wait').show();

                    ADRCostos_SendStorageRequest(txt_hgi_ADRCostos_Reporte, txt_hgi_ADRCostos_Plantilla, "text", "PUT", sessionStorage.getItem('dx-widget-gallery-data-grid-storing'));

                    ADRCostos_CargarPlantillasReporte();

                    $('#ADRCostos_Lista_Plantillas').dxSelectBox({ value: $('#ADRCostos_SlbListaPlantillas').val() });

                    $('#ADRCostos_BtnGenerar').click();
                    $('#wait').hide();
                });
            }
        }
    });

    // Botón Eliminar plantilla
    $("#ADRCostos_BtnEliminarPlantilla").dxButton({
        icon: "clear",
        hint: "Eliminar plantilla",
        onClick: function (e) {
            if (!txt_hgi_ADRCostos_Reporte)
                LoadSwalBasic('error', 'Notificación', "Debe seleccionar un Reporte para eliminar la plantilla.", 'btn btn-danger', 'Aceptar');
            else if (!txt_hgi_ADRCostos_Plantilla)
                LoadSwalBasic('error', 'Notificación', "Debe seleccionar una plantilla para continuar.", 'btn btn-danger', 'Aceptar');
            else {
                SrvPlantillasReportes.Eliminar(txt_hgi_ADRCostos_Reporte, txt_hgi_ADRCostos_Plantilla).then(function (result) {
                    Evento_ADRCostos_Lista_ADRCostos();
                    $('#dataGridReporteADRCostos').dxDataGrid({ dataSource: null });
                    $('#ADRCostos_Lista_Plantillas').dxSelectBox({ value: '' });
                });
            }
        }
    });

    // Botón Copiar plantilla
    $("#ADRCostos_BtnCopiarPlantilla").dxButton({
        icon: "copy",
        hint: "Copiar plantilla",
        onClick: function (e) {
            if (!txt_hgi_ADRCostos_Reporte)
                LoadSwalBasic('error', 'Notificación', "Debe seleccionar un Reporte para copiar la plantilla.", 'btn btn-danger', 'Aceptar');
            else if (!txt_hgi_ADRCostos_Plantilla)
                LoadSwalBasic('error', 'Notificación', "Debe seleccionar una plantilla para continuar.", 'btn btn-danger', 'Aceptar');
            else {
                abrirModal("ADRCostos_ModalCopiarPlantilla");
            }
        }
    });

    // Botón Cargar plantilla por defecto
    $("#ADRCostos_BtnCargarPlantillaDefecto").dxButton({
        icon: "refresh",
        hint: "Cargar plantilla por defecto",
        onClick: function (e) {
            if (!txt_hgi_ADRCostos_Reporte)
                LoadSwalBasic('error', 'Notificación', "Debe seleccionar un Reporte para copiar la plantilla.", 'btn btn-danger', 'Aceptar');
            else {
                Evento_ADRCostos_Lista_ADRCostos();
            }
        }
    });


    $("#ADRCostos_FechaDesde").dxDateBox({
        type: "date",
        visible: false,
        value: new Date().toDateString(),
        displayFormat: "yyyy-MM-dd",
        onValueChanged: function (data) {
            if (data.value == "" || data.value == null) {
                txt_hgi_Fecha_Desde_Reporte_CostosAdministrativo = null;
            } else {
                txt_hgi_Fecha_Desde_Reporte_CostosAdministrativo = new Date(data.value).toDateString();
            }
        }
		, onKeyDown: function (data) {
		}
    });

    $("#ADRCostos_FechaHasta").dxDateBox({
        type: "date",
        visible: false,
        value: new Date().toDateString(),
        displayFormat: "yyyy-MM-dd",
        onValueChanged: function (data) {
            if (data.value == "" || data.value == null) {
                txt_hgi_Fecha_Hasta_Reporte_CostosAdministrativo = null;
            } else {
                txt_hgi_Fecha_Hasta_Reporte_CostosAdministrativo = new Date(data.value).toDateString();
            }
        }
		, onKeyDown: function (data) {
		}
    });

    function Evento_ADRCostos_Lista_ADRCostos() {

        $('#ADRCostos_panelGenerar').show();

        LimpiarConsultaADRCostos();

        if (txt_hgi_ADRCostos_Reporte) {
            //Consultar Los filtros
            $.ajax({
                url: sessionStorage.getItem("RutaServicios") + '/api/Reportes/ConsultarFiltros?reporte=' + txt_hgi_ADRCostos_Reporte, type: 'GET',
                headers:
				{
				    'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
				},
                success: function (datos) {

                    try {
                        $('#ADRCostos_filterBuilder').dxFilterBuilder('instance').option('value', null);
                    } catch (e) { }

                    DevExpress.localization.locale('es');

                    $("#ADRCostos_filterBuilder").dxFilterBuilder({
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

                }, error: function (error) {
                    LoadSwalBasic("error", "Error en el proceso de consulta", error.responseText, 'btn-danger', 'Aceptar');
                }
            });

            //Consultar los campos del reporte
            //Consultar Los filtros
            $.ajax({
                url: sessionStorage.getItem("RutaServicios") + '/api/ReportesCampos/ObtenerCamposdelReporte?reporte=' + txt_hgi_ADRCostos_Reporte, type: 'GET',
                headers:
				{
				    'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
				},
                success: function (datos) {
                    try {
                        //Se agregan los campos a la lista para seleccionar el campo por el que desean sumar en la agrupacion					
                        $('#dataGridReporteADRCostos').dxDataGrid({
                            columns: datos.Lista_Columna,
                            summary: datos.summary
                        });
                    } catch (e) { }
                }, error: function (error) {
                    LoadSwalBasic("error", "Error en el proceso de consulta", error.responseText, 'btn-danger', 'Aceptar');
                }
            });

            ADRCostos_CargarPlantillasReporte();
        }
    }

    function ADRCostos_CargarPlantillasReporte() {
        SrvPlantillasReportes.ObtenerPlantillaReportes(txt_hgi_ADRCostos_Reporte).then(function (result) {

            $('#ADRCostos_Lista_Plantillas').dxSelectBox({
                placeholder: "Seleccione una plantilla",
                dataSource: new DevExpress.data.ArrayStore({
                    data: result,
                    key: "Plantilla"
                }),
                displayExpr: "Plantilla",
                valueExpr: "Plantilla",
                acceptCustomValue: true,
                searchEnabled: true,
                inputAttr: {
                    id: "ADRCostos_SlbListaPlantillas",
                },
                onFocusOut: function (data) {
                    $('#ADRCostos_Lista_Plantillas').dxSelectBox({ placeholder: "" });
                    $('#ADRCostos_SlbListaPlantillas').val(txt_hgi_ADRCostos_Plantilla);
                },
                onKeyUp: function (data) {
                    txt_hgi_ADRCostos_Plantilla = $('#ADRCostos_SlbListaPlantillas').val();
                },
                onValueChanged: function (data) {
                    if (data.value != undefined && data.value != "") {
                        datos_item = data.component.option('selectedItem');
                        try {
                            txt_hgi_ADRCostos_Plantilla = datos_item.Plantilla;
                            ADRCostos_ActivarAutoguardado();
                        } catch (e) { }

                        $("#ADRCostos_TituloReporte").dxTextBox({ value: txt_hgi_ADRCostos_Plantilla });

                        if (datos_item != null) {
                            CargarPlantillaADRCostos(datos_item);
                        }
                    } else
                        txt_hgi_ADRCostos_Plantilla = data.component.option('selectedItem');
                }
            });

            ADRCostos_ActivarAutoguardado();
        });
    }

    function ADRCostos_ActivarAutoguardado() {
        if (txt_hgi_ADRCostos_Plantilla != undefined) {
            SrvPlantillasReportes.ConsultarCamposPlantilla(txt_hgi_ADRCostos_Reporte, txt_hgi_ADRCostos_Plantilla).then(function (filtros_columnas) {
                $('#wait').hide();
                sessionStorage.setItem('dx-widget-gallery-data-grid-storing', filtros_columnas);

                gridDatos = $('#dataGridReporteADRCostos').dxDataGrid({

                    calculateSortValue: function (row) {
                        return row.HeadingSortValue;
                    },
                    dataSource: null,
                    filterRow: {
                        visible: true,
                        applyFilter: 'auto'
                    },
                    grouping: {
                        autoExpandAll: !$('#ckkcontraerresultadosADRCostos').dxCheckBox('instance').option('value')
                    },
                    onInitialized(e) {
                        e.component.option("stateStoring.ignoreColumnOptionNames", ["filterValues"]);
                    },
                    stateStoring: {
                        enabled: true,
                        type: "custom",
                        customLoad: function () {
                            try {

                                if (sessionStorage.getItem('dx-widget-gallery-data-grid-storing') == "" || sessionStorage.getItem('dx-widget-gallery-data-grid-storing') == undefined) {
                                    return '';
                                } else {
                                    return JSON.parse(sessionStorage.getItem('dx-widget-gallery-data-grid-storing'));
                                }

                            } catch (e) {

                            }
                        },
                        customSave: function (state) {
                            sessionStorage.setItem('dx-widget-gallery-data-grid-storing', JSON.stringify(state));
                        }
                    },
                    groupPanel: {
                        allowColumnDragging: true,
                        visible: true
                    },
                    columnResizingMode: "widget",
                    columnAutoWidth: true,
                    rowAlternationEnabled: true,
                    showRowLines: true,
                    showColumnLines: true,
                    showBorders: true,
                    hoverStateEnabled: true,
                    headerFilter: {
                        visible: true
                    },
                    allowColumnResizing: true,
                    allowColumnReordering: true,
                    scrolling: {
                        scrollByContent: true,
                        scrollByThumb: true,
                        showScrollbar: "always",
                        useNative: "auto"
                    },
                    columnChooser: {
                        enabled: true,
                        mode: "select",
                        title: "Selector de columnas"
                    },
                    "export": {
                        enabled: true,
                        fileName: "Reporte de Costos Administrativo",
                        id: "ADRCostos_BtnExportar",
                        allowExportSelectedData: false, texts: { exportAll: "Exportar a Excel" }
                    },
                    searchPanel: {
                        visible: true,
                    },
                    paging: {
                        pageSize: 20,
                    },
                    pager: {
                        showPageSizeSelector: true,
                        allowedPageSizes: [100, 200, 1000],
                        showInfo: true
                    },
                    onToolbarPreparing: function (e) {
                        e.toolbarOptions.items.unshift(
                        {
                            location: "after",
                            widget: "dxButton",
                            options: {
                                icon: 'exportpdf',
                                //text: 'Exportar a PDF',
                                visible: false,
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
                                    $("#ckkcontraerresultadosADRCostos").dxCheckBox({ value: data.value });
                                },
                            }
                        })
                    },
                    //*************************************
                }).dxDataGrid('instance');
            });
        }
    }

    function CargarPlantillaADRCostos(datos_item) {

        try {
            var datos = JSON.parse(datos_item.StrPlantillaFiltros);
        } catch (e) {

        }

        $('#ADRCostos_filterBuilder').dxFilterBuilder('instance').option('value', datos);

        $('#dataGridReporteADRCostos').dxDataGrid({ dataSource: '' });

        LimpiarConsultaADRCostos();
    }

    $("#ADRCostos_BtnGenerar").dxButton({
        stylingMode: "contained",
        text: "Generar",
        type: "success",
        width: 120,
        onClick: function (e) {
            ADRCostos_GenerarReporte();
        }
    });

    function ADRCostos_GenerarReporte() {
        if (txt_hgi_ADRCostos_Reporte != undefined && txt_hgi_ADRCostos_Reporte != "") {
            const parametros = $('#ADRCostos_filterBuilder').dxFilterBuilder('instance').option('value');
            var tipo_fecha = txt_hgi_Tipo_Fecha_Reporte_Costos;
            if (datos_item.IntTipoFiltro == 1 && tipo_fecha == "Periodo") {
                tipo_fecha = 'AñoPeriodo';
            }
            generar_analytics('reporte', 'generar ADRCostos');
            $('#wait').show();
            $.ajax({
                url: sessionStorage.getItem("RutaServicios") + '/api/Reportes/Consultar?parametros=' + parametros + '&tipo_fecha=' + tipo_fecha + '&fecha_desde=' + txt_hgi_Fecha_Desde_Reporte_CostosAdministrativo + '&fecha_hasta=' + txt_hgi_Fecha_Hasta_Reporte_CostosAdministrativo + "&reporte=" + txt_hgi_ADRCostos_Reporte, type: 'GET',
                headers:
				{
				    'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
				},
                success: function (datos) {

                    LimpiarConsultaADRCostos();

                    if (txt_hgi_ADRCostos_Plantilla != "" && txt_hgi_ADRCostos_Plantilla != undefined) {
                        SrvPlantillasReportes.ConsultarCamposPlantilla(txt_hgi_ADRCostos_Reporte, txt_hgi_ADRCostos_Plantilla).then(function (filtros_columnas) {
                            $('#wait').hide();
                            ADRCostos_ConsultaDatos(datos, filtros_columnas);
                        });
                    } else {
                        $('#wait').hide();
                        ADRCostos_ConsultaDatos(datos, '');
                    }

                }, error: function (error) {
                    $('#wait').hide();
                    LoadSwalBasic("error", "Error en el proceso de consulta", error.responseText, 'btn-btn-danger', 'Aceptar');
                }
            });
        } else {
            LoadSwalBasic('error', 'Notificación', "Debe seleccionar un reporte ", 'btn btn-danger', 'Aceptar');
        }
    }

    function ADRCostos_ConsultaDatos(datos, filtros_columnas) {

        if (filtros_columnas != null && filtros_columnas != "" && filtros_columnas != undefined) {
            var cargar_columnas = JSON.parse(filtros_columnas).columns;
            var cargar_pageSize = JSON.parse(filtros_columnas).pageSize;
        }

        gridDatos = $('#dataGridReporteADRCostos').dxDataGrid({

            calculateSortValue: function (row) {
                console.log('sorting property being checked');      ///<----- never gets printed  
                return row.HeadingSortValue;
            },
            dataSource: datos,
            filterRow: {
                visible: true,
                applyFilter: 'auto'
            },
            grouping: {
                autoExpandAll: !$('#ckkcontraerresultadosADRCostos').dxCheckBox('instance').option('value')
            },
            onInitialized(e) {
                e.component.option("stateStoring.ignoreColumnOptionNames", ["filterValues"]);
            },
            groupPanel: {
                allowColumnDragging: true,
                visible: true
            },
            columnResizingMode: "widget",
            columnAutoWidth: true,
            rowAlternationEnabled: true,
            showRowLines: true,
            showColumnLines: true,
            showBorders: true,
            hoverStateEnabled: true,
            headerFilter: {
                visible: true
            },
            allowColumnResizing: true,
            allowColumnReordering: true,
            scrolling: {
                scrollByContent: true,
                scrollByThumb: true,
                showScrollbar: "always",
                useNative: "auto"
            },
            columnChooser: {
                enabled: true,
                mode: "select",
                title: "Selector de columnas"
            },
            "export": {
                enabled: true,
                fileName: "Reporte de Costos Administrativo",
                id: "ADRCostos_BtnExportar",
                allowExportSelectedData: false, texts: { exportAll: "Exportar a Excel" }
            },
            searchPanel: {
                visible: true,
            },
            paging: {
                pageSize: cargar_pageSize != null ? cargar_pageSize : 20,
            },
            pager: {
                showPageSizeSelector: true,
                allowedPageSizes: [100, 200, 1000],
                showInfo: true
            },
            onToolbarPreparing: function (e) {
                e.toolbarOptions.items.unshift(
				{
				    location: "after",
				    widget: "dxButton",
				    options: {
				        icon: 'exportpdf',
				        //text: 'Exportar a PDF',
				        visible: false,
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
                            $("#ckkcontraerresultadosADRCostos").dxCheckBox({ value: data.value });
                        },
                    }
                })
            },
            columns: cargar_columnas
            //*************************************
        }).dxDataGrid('instance');
    }

    function ADRCostos_SendStorageRequest(reporte, plantilla_usuario, dataType, method, data) {
        var deferred = new $.Deferred;
        var storageRequestSettings = {
            url: sessionStorage.getItem("RutaServicios") + '/api/PlantillaReportes/Storage?reporte=' + reporte + '&plantilla_usuario=' + plantilla_usuario,
            headers: {
                'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
            },
            method: method,
            data: data ? data : null,
            dataType: dataType,
            success: function (data) {
                deferred.resolve(data);
            },
            fail: function (error) {
                deferred.reject();
            }
        };

        $.ajax(storageRequestSettings);

        return deferred.promise();
    }

    //******************************Estado del Filtro
    function ADRCostos_ConsultarCamposPlantilla(reporte, plantilla_usuario, dataType, method, data) {
        var storageRequestSettings = {
            url: sessionStorage.getItem("RutaServicios") + '/api/PlantillaReportes/Storage?reporte=' + reporte + '&plantilla_usuario=' + plantilla_usuario,
            headers:
				{
				    'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
				},
            method: method,
            dataType: dataType,
            success: function (data) {
                return data;
            },
            fail: function (error) {
                return error;
            }
        };

        $.ajax(storageRequestSettings);
    }

    function ADRCostos_ActualizarCamposPlantilla(reporte, plantilla_usuario, dataType, method, datos) {

        var deferred = new $.Deferred;
        var storageRequestSettings = {
            url: sessionStorage.getItem("RutaServicios") + '/api/PlantillaReportes/Storage?reporte=' + reporte + '&plantilla_usuario=' + plantilla_usuario,
            headers:
				{
				    'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
				},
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

