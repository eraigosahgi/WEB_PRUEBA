// Instanciar variables globales
var txt_hgi_POSRSeguridad_Usuario;

app.controller('POSRSeguridadController', function POSRSeguridadController($scope, $rootScope, $location, SrvComboTabla, SrvReportes, SrvPlantillasReportes) {

    var dataGridReportePOSRSeguridad;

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
        txt_hgi_POSRSeguridad_Reporte,
        txt_hgi_POSRSeguridad_Plantilla,
        txt_hgi_POSRSeguridad_TituloReporte;

    var reporte_cambios_pendientes = false;

    var txt_hgi_Fecha_Desde_Reporte_Seguridad = new Date().toDateString();
    var txt_hgi_Fecha_Hasta_Reporte_Seguridad = new Date().toDateString();
    //************************************************

    let POSRSeguridad_CodigoPermiso = 26500410;

    var POSRSeguridad_ResumenValidacion = "POSRSeguridad_ResumenValidacion";
    $("#POSRSeguridad_ResumenValidacion").dxValidationSummary(
	{
	    validationGroup: POSRSeguridad_ResumenValidacion
	});

    $("#ckkcontraerresultadosPOSRSeguridad").dxCheckBox({
        value: true,
        visible: false,
        text: 'Contraer resultados agrupados',
        onValueChanged: function (data) {
            $('#dataGridReportePOSRSeguridad').dxDataGrid({
                grouping: {
                    autoExpandAll: !data.value
                }
            })
        }
    });

    generar_analytics('reporte', 'ingreso');

    function LimpiarConsultaPOSRSeguridad() {

        gridDatos = $('#dataGridReportePOSRSeguridad').dxDataGrid({

            calculateSortValue: function (row) {
                return row.HeadingSortValue;
            },
            dataSource: null,
            filterRow: {
                visible: true,
                applyFilter: 'auto'
            },
            grouping: {
                autoExpandAll: !$('#ckkcontraerresultadosPOSRSeguridad').dxCheckBox('instance').option('value')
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
                fileName: "Reporte de Seguridad",
                id: "POSRSeguridad_BtnExportar",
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
                            $("#ckkcontraerresultadosPOSRSeguridad").dxCheckBox({ value: data.value });
                        },
                    }
                })
            },
            //*************************************
        }).dxDataGrid('instance');
    }

    var Ingresar, Editar, Eliminar, titulo_Reporte_defecto;
    var txt_hgi_Tipo_Fecha_Reporte_Seguridad = "Periodo";
    var txt_hgi_Expresado_En = "Pesos";
    var combotablaGenerico;

    //$('#POSRSeguridad_Lista_POSRSeguridad').dxSelectBox({
    //    placeholder: "",
    //});

    $('#POSRSeguridad_Lista_Plantillas').dxSelectBox({
        placeholder: "Seleccione una plantilla",
    });

    // Usuario
    CargarListaLookup("/api/Usuarios/ConsultarNew?valida_permiso=false", "POSRSeguridad_ModalCopiarPlantilla_Usuario", "Usuarios", "StrIdUsuario", "StrNombre", 1);
    var POSRSeguridad_ModalCopiarPlantilla_Usuario = $("#POSRSeguridad_ModalCopiarPlantilla_Usuario").dxLookup({
        tabIndex: POSRSeguridad_CodigoPermiso,
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (e) {
            // Obtener valor del campo
            txt_hgi_POSRSeguridad_Usuario = e.value;

            // Obtener index campo
            var index = $("#POSRSeguridad_ModalCopiarPlantilla_Usuario").dxLookup("instance").option().tabIndex;

            // Validar campo vacío
            if (txt_hgi_POSRSeguridad_Usuario == '' || txt_hgi_POSRSeguridad_Usuario == null) {
                $('#POSRSeguridad_ModalCopiarPlantilla_Usuario').dxLookup({}).dxValidator({
                    validationGroup: POSRSeguridad_ResumenValidacion,
                    validationRules: [
                        {
                            type: 'required',
                            message: 'Usuario requerido(a)'
                        },
                    ]
                });

                // Enfocar Usuario
                POSRSeguridad_ModalCopiarPlantilla_Usuario.focus();
            } else {
                // Enfocar botón Copiar		
                POSRSeguridad_ModalCopiarPlantilla_BtnGuardarCopiaPlantilla.focus();
            }
        },
    }).dxValidator({
        validationGroup: POSRSeguridad_ResumenValidacion,
        validationRules: [
            {
                type: 'required',
                message: 'Usuario requerido(a)'
            },
        ]
    }).dxLookup('instance');

    // Botón Copiar del modal Copiar plantilla
    const POSRSeguridad_ModalCopiarPlantilla_BtnGuardarCopiaPlantilla = $("#POSRSeguridad_ModalCopiarPlantilla_BtnGuardarCopiaPlantilla").dxButton({
        tabIndex: POSRSeguridad_CodigoPermiso + 1,
        icon: "copy",
        text: "Copiar",
        type: "default",
        validationGroup: POSRSeguridad_ResumenValidacion,
        onClick: function (e) {
            // Validar si todos los campos del formulario están llenos
            var result = e.validationGroup.validate();
            if (result.isValid) {
                // Cerrar modal Copiar plantilla
                cerrarModal('POSRSeguridad_ModalCopiarPlantilla');

                // Copiar plantilla
                SrvPlantillasReportes.CopiarPlantilla(txt_hgi_POSRSeguridad_Reporte, txt_hgi_POSRSeguridad_Plantilla, txt_hgi_POSRSeguridad_Usuario).then(function (result) {
                    LoadSwalBasic('success', 'Notificación', "Plantilla copiada con éxito para el usuario " + txt_hgi_POSRSeguridad_Usuario, 'btn btn-success', 'Aceptar');
                });
            } else {
                // Enfocar campo Usuario
                POSRSeguridad_ModalCopiarPlantilla_Usuario.focus();
            }
        }
    }).dxButton('instance');  

    // Botón Cancelar del modal Copiar plantilla
    $("#POSRSeguridad_ModalCopiarPlantilla_BtnCancelarCopiaPlantilla").dxButton({
        icon: "close",
        text: "Cancelar",
        type: "normal",
        onClick: function (e) {
            cerrarModal('POSRSeguridad_ModalCopiarPlantilla');
        }
    });

    // Título reporte
    $("#POSRSeguridad_txtReporteTitulo").dxTextBox({
        value: "",
        showClearButton: true,
        placeholder: "Nombre para guardar la plantilla",
        onValueChanged: function (data) {
            txt_hgi_POSRSeguridad_TituloReporte = data.value;
        }
    });

    //Consultar lista de POSRSeguridad a los que tiene permiso	
    SrvReportes.ObtenerReportesXSubGrupo("2650041").then(function (result) {
        $('#POSRSeguridad_Lista_POSRSeguridad').dxSelectBox({
            placeholder: "Seleccione el reporte",
            dataSource: new DevExpress.data.ArrayStore({
                data: result.Datos,
                key: "StrIdReporte"
            }),
            displayExpr: "StrDescripcion",
            valueExpr: "StrIdReporte",
            value: result.Datos[0].StrIdReporte,
            onSelectionChanged: function (data) {
                //Reiniciamos la lista de POSRSeguridad
                sessionStorage.setItem('dx-widget-gallery-data-grid-storing', '{}');

                txt_hgi_POSRSeguridad_Reporte = data.selectedItem.StrIdReporte;
                datos_item = data.component.option('selectedItem');
                Ingresar = datos_item.Ingresar;
                Editar = datos_item.Editar;
                Eliminar = datos_item.Eliminar;
                titulo_Reporte_defecto = datos_item.StrDescripcion;
                $('#POSRSeguridad_Lista_Plantillas').dxSelectBox({ value: '' });

                //Filtros por Fecha
                if (datos_item.IntTipoFiltro == 0) {
                    var data_fechas = ["Periodo", "Rango", "Fecha"];
                    $("#RBFechasPOSRSeguridad").dxRadioGroup({
                        items: data_fechas,
                        value: data_fechas[0],
                        layout: "horizontal",
                        onValueChanged: function (data) {
                            $('#POSRSeguridad_PnlFiltroFechas').show();
                            $('#POSRSeguridad_PnlFiltroPeriodos').hide();
                            txt_hgi_Tipo_Fecha_Reporte_Seguridad = data.value;
                            if (data.value == "Periodo") {
                                $("#POSRSeguridad_FechaDesde").dxDateBox({ visible: false });
                                $("#POSRSeguridad_FechaHasta").dxDateBox({ visible: false });
                            }
                            if (data.value == "Rango") {
                                $("#POSRSeguridad_FechaDesde").dxDateBox({ visible: true });
                                $("#POSRSeguridad_FechaHasta").dxDateBox({ visible: true });
                            }
                            if (data.value == "Fecha") {
                                $("#POSRSeguridad_FechaDesde").dxDateBox({ visible: true });
                                $("#POSRSeguridad_FechaHasta").dxDateBox({ visible: false });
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

                            txt_hgi_Fecha_Desde_Reporte_Seguridad = new Date('01-01-' + datos[0].Codigo).toDateString();
                            txt_hgi_Fecha_Hasta_Reporte_Seguridad = new Date('01-01-' + datos[0].Codigo).toDateString();

                            $('#POSRSeguridad_AnioDesde').dxLookup({
                                items: datos,
                                displayExpr: 'Descripcion',
                                valueExpr: 'Codigo',
                                value: datos[0].Codigo,
                                onValueChanged: function (data) {
                                    if (data.value == "" || data.value == null) {
                                        txt_hgi_Fecha_Desde_Reporte_Seguridad = null;
                                    } else {
                                        txt_hgi_Fecha_Desde_Reporte_Seguridad = new Date('01-01-' + data.value).toDateString();
                                    }
                                }
                            });

                            $('#POSRSeguridad_AnioHasta').dxLookup({
                                items: datos,
                                displayExpr: 'Descripcion',
                                valueExpr: 'Codigo',
                                value: datos[0].Codigo,
                                onValueChanged: function (data) {
                                    if (data.value == "" || data.value == null) {
                                        txt_hgi_Fecha_Hasta_Reporte_Seguridad = null;
                                    } else {
                                        txt_hgi_Fecha_Hasta_Reporte_Seguridad = new Date('01-01-' + data.value).toDateString();
                                    }
                                }
                            });
                        },
                        error: function (error) {
                            LoadSwalBasic("error", "Error en el proceso de consulta", error.responseText, 'btn-danger', 'Aceptar');
                        }
                    });

                    var data_fechas = ["Periodo", "Rango", "Año"];
                    $("#RBFechasPOSRSeguridad").dxRadioGroup({
                        items: data_fechas,
                        value: data_fechas[0],
                        layout: "horizontal",
                        onValueChanged: function (data) {
                            $('#POSRSeguridad_PnlFiltroFechas').hide();
                            $('#POSRSeguridad_PnlFiltroPeriodos').show();
                            txt_hgi_Tipo_Fecha_Reporte_Seguridad = data.value;
                            if (data.value == "Periodo") {
                                $("#POSRSeguridad_AnioDesde").dxLookup({ visible: false });
                                $("#POSRSeguridad_AnioHasta").dxLookup({ visible: false });
                            }
                            if (data.value == "Rango") {
                                $("#POSRSeguridad_AnioDesde").dxLookup({ visible: true });
                                $("#POSRSeguridad_AnioHasta").dxLookup({ visible: true });
                            }
                            if (data.value == "Año") {
                                $("#POSRSeguridad_AnioDesde").dxLookup({ visible: true });
                                $("#POSRSeguridad_AnioHasta").dxLookup({ visible: false });
                            }
                        }
                    });
                }

                //*******************
                Evento_POSRSeguridad_Lista_POSRSeguridad();
                //*******************
            }
        })
    });

    // Botón Guardar plantilla
    $("#POSRSeguridad_BtnGuardarPlantilla").dxButton({
        icon: "save",
        hint: "Guardar plantilla",
        onClick: function (e) {
            if (!txt_hgi_POSRSeguridad_Reporte)
                LoadSwalBasic('error', 'Notificación', "Debe seleccionar un Reporte para guardar la plantilla.", 'btn btn-danger', 'Aceptar');
            else if (!$('#POSRSeguridad_SlbListaPlantillas').val()) {
                LoadSwalConfirm('error', 'Notificación', 'Debe seleccionar o digitar el nombre de plantilla para continuar.', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $('#POSRSeguridad_SlbListaPlantillas').focus(), '');
            }
            else {

                var filstros = "";

                try {
                    filstros = JSON.stringify($('#POSRSeguridad_filterBuilder').dxFilterBuilder('instance').option('value'));
                } catch (e) { }

                var plantilla_usuario =
				{
					StrIdReporte: txt_hgi_POSRSeguridad_Reporte,
					StrPlantilla: $('#POSRSeguridad_SlbListaPlantillas').val(),
					StrPlantillaFiltros: filstros,
					StrPlantillaCampos: ''
				};

                SrvPlantillasReportes.Guardar(plantilla_usuario).then(function (result) {
                    $('#wait').show();

                    POSRSeguridad_sendStorageRequest(txt_hgi_POSRSeguridad_Reporte, txt_hgi_POSRSeguridad_Plantilla, "text", "PUT", sessionStorage.getItem('dx-widget-gallery-data-grid-storing'));

                    POSRSeguridad_CargarPlantillasReporte();

                    $('#POSRSeguridad_Lista_Plantillas').dxSelectBox({ value: $('#POSRSeguridad_SlbListaPlantillas').val() });

                    $('#POSRSeguridad_BtnGenerar').click();
                    $('#wait').hide();
                });
            }
        }
    });

    // Botón Eliminar plantilla
    $("#POSRSeguridad_BtnEliminarPlantilla").dxButton({
        icon: "clear",
        hint: "Eliminar plantilla",
        onClick: function (e) {
            if (!txt_hgi_POSRSeguridad_Reporte)
                LoadSwalBasic('error', 'Notificación', "Debe seleccionar un Reporte para eliminar la plantilla.", 'btn btn-danger', 'Aceptar');
            else if (!txt_hgi_POSRSeguridad_Plantilla)
                LoadSwalBasic('error', 'Notificación', "Debe seleccionar una plantilla para continuar.", 'btn btn-danger', 'Aceptar');
            else {
                SrvPlantillasReportes.Eliminar(txt_hgi_POSRSeguridad_Reporte, txt_hgi_POSRSeguridad_Plantilla).then(function (result) {
                    Evento_POSRSeguridad_Lista_POSRSeguridad();
                    $('#dataGridReportePOSRSeguridad').dxDataGrid({ dataSource: null });
                    $('#POSRSeguridad_Lista_Plantillas').dxSelectBox({ value: '' });
                });
            }
        }
    });

    // Botón Copiar plantilla
    $("#POSRSeguridad_BtnCopiarPlantilla").dxButton({
        icon: "copy",
        hint: "Copiar plantilla",
        onClick: function (e) {
            if (!txt_hgi_POSRSeguridad_Reporte)
                LoadSwalBasic('error', 'Notificación', "Debe seleccionar un Reporte para copiar la plantilla.", 'btn btn-danger', 'Aceptar');
            else if (!txt_hgi_POSRSeguridad_Plantilla)
                LoadSwalBasic('error', 'Notificación', "Debe seleccionar una plantilla para continuar.", 'btn btn-danger', 'Aceptar');
            else {
                abrirModal("POSRSeguridad_ModalCopiarPlantilla");
            }
        }
    });

    // Botón Cargar plantilla por defecto
    $("#POSRSeguridad_BtnCargarPlantillaDefecto").dxButton({
        icon: "refresh",
        hint: "Cargar plantilla por defecto",
        onClick: function (e) {
            if (!txt_hgi_POSRSeguridad_Reporte)
                LoadSwalBasic('error', 'Notificación', "Debe seleccionar un Reporte para copiar la plantilla.", 'btn btn-danger', 'Aceptar');
            else {
                Evento_POSRSeguridad_Lista_POSRSeguridad();
            }
        }
    });

    $("#POSRSeguridad_FechaDesde").dxDateBox({
        type: "date",
        visible: false,
        value: new Date().toDateString(),
        displayFormat: "yyyy-MM-dd",
        onValueChanged: function (data) {
            if (data.value == "" || data.value == null) {
                txt_hgi_Fecha_Desde_Reporte_Seguridad = null;
            } else {
                txt_hgi_Fecha_Desde_Reporte_Seguridad = new Date(data.value).toDateString();
            }
        }
		, onKeyDown: function (data) {
		}
    });

    $("#POSRSeguridad_FechaHasta").dxDateBox({
        type: "date",
        visible: false,
        value: new Date().toDateString(),
        displayFormat: "yyyy-MM-dd",
        onValueChanged: function (data) {
            if (data.value == "" || data.value == null) {
                txt_hgi_Fecha_Hasta_Reporte_Seguridad = null;
            } else {
                txt_hgi_Fecha_Hasta_Reporte_Seguridad = new Date(data.value).toDateString();
            }
        }
		, onKeyDown: function (data) {
		}
    });

    function Evento_POSRSeguridad_Lista_POSRSeguridad() {

        $('#POSRSeguridad_panelGenerar').show();

        LimpiarConsultaPOSRSeguridad();

        if (txt_hgi_POSRSeguridad_Reporte) {
            //Consultar Los filtros
            $.ajax({
                url: sessionStorage.getItem("RutaServicios") + '/api/Reportes/ConsultarFiltros?reporte=' + txt_hgi_POSRSeguridad_Reporte, type: 'GET',
                headers:
				{
				    'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
				},
                success: function (datos) {

                    try {
                        $('#POSRSeguridad_filterBuilder').dxFilterBuilder('instance').option('value', null);
                    } catch (e) { }

                    DevExpress.localization.locale('es');

                    $("#POSRSeguridad_filterBuilder").dxFilterBuilder({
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
                },
                error: function (error) {
                    LoadSwalBasic("error", "Error en el proceso de consulta", error.responseText, 'btn-danger', 'Aceptar');
                }
            });

            //Consultar los campos del reporte
            //Consultar Los filtros
            $.ajax({
                url: sessionStorage.getItem("RutaServicios") + '/api/ReportesCampos/ObtenerCamposdelReporte?reporte=' + txt_hgi_POSRSeguridad_Reporte, type: 'GET',
                headers:
				{
				    'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
				},
                success: function (datos) {
                    try {
                        //Se agregan los campos a la lista para seleccionar el campo por el que desean sumar en la agrupacion					
                        $('#dataGridReportePOSRSeguridad').dxDataGrid({
                            columns: datos.Lista_Columna,
                            summary: datos.summary
                        });
                    } catch (e) { }
                },
                error: function (error) {
                    LoadSwalBasic("error", "Error en el proceso de consulta", error.responseText, 'btn-danger', 'Aceptar');
                }
            });

            POSRSeguridad_CargarPlantillasReporte();
        }
    }

    function POSRSeguridad_CargarPlantillasReporte() {
        SrvPlantillasReportes.ObtenerPlantillaReportes(txt_hgi_POSRSeguridad_Reporte).then(function (result) {

            $('#POSRSeguridad_Lista_Plantillas').dxSelectBox({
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
                    id: "POSRSeguridad_SlbListaPlantillas",
                },
                onFocusOut: function (data) {
                    $('#POSRSeguridad_Lista_Plantillas').dxSelectBox({ placeholder: "" });
                    $('#POSRSeguridad_SlbListaPlantillas').val(txt_hgi_POSRSeguridad_Plantilla);
                },
                onKeyUp: function (data) {
                    txt_hgi_POSRSeguridad_Plantilla = $('#POSRSeguridad_SlbListaPlantillas').val();
                },
                onValueChanged: function (data) {
                    if (data.value != undefined && data.value != "") {
                        datos_item = data.component.option('selectedItem');
                        try {
                            txt_hgi_POSRSeguridad_Plantilla = datos_item.Plantilla;
                            POSRSeguridad_ActivarAutoguardado();
                        } catch (e) { }

                        $("#POSRSeguridad_txtReporteTitulo").dxTextBox({ value: txt_hgi_POSRSeguridad_Plantilla });

                        if (datos_item != null) {
                            CargarPlantillaPOSRSeguridad(datos_item);
                        }
                    } else
                        txt_hgi_POSRSeguridad_Plantilla = data.component.option('selectedItem');
                }
            });

            POSRSeguridad_ActivarAutoguardado();
        });
    }

    function POSRSeguridad_ActivarAutoguardado() {
        if (txt_hgi_POSRSeguridad_Plantilla != undefined) {
            SrvPlantillasReportes.ConsultarCamposPlantilla(txt_hgi_POSRSeguridad_Reporte, txt_hgi_POSRSeguridad_Plantilla).then(function (filtros_columnas) {
                $('#wait').hide();
                sessionStorage.setItem('dx-widget-gallery-data-grid-storing', filtros_columnas);

                gridDatos = $('#dataGridReportePOSRSeguridad').dxDataGrid({

                    calculateSortValue: function (row) {
                        return row.HeadingSortValue;
                    },
                    dataSource: null,
                    filterRow: {
                        visible: true,
                        applyFilter: 'auto'
                    },
                    grouping: {
                        autoExpandAll: !$('#ckkcontraerresultadosPOSRSeguridad').dxCheckBox('instance').option('value')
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
                        fileName: "Reporte de Seguridad",
                        id: "POSRSeguridad_BtnExportar",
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
                                    $("#ckkcontraerresultadosPOSRSeguridad").dxCheckBox({ value: data.value });
                                },
                            }
                        })
                    },
                    //*************************************
                }).dxDataGrid('instance');
            });
        }
    }

    function CargarPlantillaPOSRSeguridad(datos_item) {

        try {
            var datos = JSON.parse(datos_item.StrPlantillaFiltros);
        } catch (e) {

        }


        $('#POSRSeguridad_filterBuilder').dxFilterBuilder('instance').option('value', datos);

        $('#dataGridReportePOSRSeguridad').dxDataGrid({ dataSource: '' });

        LimpiarConsultaPOSRSeguridad();
    }


    $("#POSRSeguridad_BtnGenerar").dxButton({
        stylingMode: "contained",
        text: "Generar",
        type: "success",
        width: 120,
        onClick: function (e) {
            POSRSeguridad_GenerarReporte();
        }
    });

    function POSRSeguridad_GenerarReporte() {
        if (txt_hgi_POSRSeguridad_Reporte != undefined && txt_hgi_POSRSeguridad_Reporte != "") {
            const parametros = $('#POSRSeguridad_filterBuilder').dxFilterBuilder('instance').option('value');
            var tipo_fecha = txt_hgi_Tipo_Fecha_Reporte_Seguridad;
            if (datos_item.IntTipoFiltro == 1 && tipo_fecha == "Periodo") {
                tipo_fecha = 'AñoPeriodo';
            }
            generar_analytics('reporte', 'generar POSRSeguridad');
            $('#wait').show();
            $.ajax({
                url: sessionStorage.getItem("RutaServicios") + '/api/Reportes/Consultar?parametros=' + parametros + '&tipo_fecha=' + tipo_fecha + '&fecha_desde=' + txt_hgi_Fecha_Desde_Reporte_Seguridad + '&fecha_hasta=' + txt_hgi_Fecha_Hasta_Reporte_Seguridad + "&reporte=" + txt_hgi_POSRSeguridad_Reporte, type: 'GET',
                headers:
				{
				    'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
				},
                success: function (datos) {

                    LimpiarConsultaPOSRSeguridad();

                    if (txt_hgi_POSRSeguridad_Plantilla != "" && txt_hgi_POSRSeguridad_Plantilla != undefined) {
                        SrvPlantillasReportes.ConsultarCamposPlantilla(txt_hgi_POSRSeguridad_Reporte, txt_hgi_POSRSeguridad_Plantilla).then(function (filtros_columnas) {
                            $('#wait').hide();
                            POSRSeguridad_ConsultaDatos(datos, filtros_columnas);
                        });
                    } else {
                        $('#wait').hide();
                        POSRSeguridad_ConsultaDatos(datos, '');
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


    function POSRSeguridad_ConsultaDatos(datos, filtros_columnas) {

        if (filtros_columnas != null && filtros_columnas != "" && filtros_columnas != undefined) {
            var cargar_columnas = JSON.parse(filtros_columnas).columns;
            var cargar_pageSize = JSON.parse(filtros_columnas).pageSize;
        }

        gridDatos = $('#dataGridReportePOSRSeguridad').dxDataGrid({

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
                autoExpandAll: !$('#ckkcontraerresultadosPOSRSeguridad').dxCheckBox('instance').option('value')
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
                fileName: "Reporte de Seguridad",
                id: "POSRSeguridad_BtnExportar",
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
                            $("#ckkcontraerresultadosPOSRSeguridad").dxCheckBox({ value: data.value });
                        },
                    }
                })
            },
            columns: cargar_columnas
            //*************************************
        }).dxDataGrid('instance');
    }

    function POSRSeguridad_sendStorageRequest(reporte, plantilla_usuario, dataType, method, data) {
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
    function POSRSeguridad_ConsultarCamposPlantilla(reporte, plantilla_usuario, dataType, method, data) {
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

    function POSRSeguridad_ActualizarCamposPlantilla(reporte, plantilla_usuario, dataType, method, datos) {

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

