// Instanciar variables globales
var txt_hgi_POSRPuntoDeVenta_Usuario;

app.controller('POSRPuntoDeVentaController', function POSRPuntoDeVentaController($scope, $rootScope, $location, SrvComboTabla, SrvReportes, SrvPlantillasReportes) {

    var POSRPuntoDeVenta_GridReportes;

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
    var IdSeleccionado;

    var txt_hgi_POSRPuntoDeVenta_Plantilla,
        txt_hgi_POSRPuntoDeVenta_TituloPlantilla,
        txt_hgi_POSRPuntoDeVenta_Reporte,
        datos_item,
        gridDatos;

    var reporte_cambios_pendientes = false;
    var txt_hgi_POSRPuntoDeVenta_FechaDesde = new Date().toDateString();
    var txt_hgi_POSRPuntoDeVenta_FechaHasta = new Date().toDateString();

    let POSRPuntoDeVenta_CodigoPermiso = 26500220;
    
    var POSRPuntoDeVenta_ResumenValidacion = "POSRPuntoDeVenta_ResumenValidacion";
    $("#POSRPuntoDeVenta_ResumenValidacion").dxValidationSummary(
	{
	    validationGroup: POSRPuntoDeVenta_ResumenValidacion
	});

    $("#POSRPuntoDeVenta_CBContraerResultados").dxCheckBox({
        value: true,
        visible: false,
        text: 'Contraer resultados agrupados',
        onValueChanged: function (data) {
            $('#POSRPuntoDeVenta_GridReportes').dxDataGrid({
                grouping: {
                    autoExpandAll: !data.value
                }
            })
        }
    });

    generar_analytics('reporte', 'ingreso');

    function POSRPuntoDeVenta_LimpiarConsulta() {

        gridDatos = $('#POSRPuntoDeVenta_GridReportes').dxDataGrid({

            calculateSortValue: function (row) {
                return row.HeadingSortValue;
            },
            dataSource: null,
            filterRow: {
                visible: true,
                applyFilter: 'auto'
            },
            grouping: {
                autoExpandAll: !$('#POSRPuntoDeVenta_CBContraerResultados').dxCheckBox('instance').option('value')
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
                fileName: "Reporte de Punto de venta",
                id: "POSRPuntoDeVenta_BtnExportar",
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
                            $("#POSRPuntoDeVenta_CBContraerResultados").dxCheckBox({ value: data.value });
                        },
                    }
                })
            },
            //*************************************
        }).dxDataGrid('instance');
    }

    var Ingresar, Editar, Eliminar, titulo_Reporte_defecto;
    var txt_hgi_POSRPuntoDeVenta_Tipo_Fecha = "Periodo";
    var txt_hgi_Expresado_En = "Pesos";
    var combotablaGenerico;

    //$('#POSRPuntoDeVenta_ListaReportes').dxSelectBox({
    //    placeholder: "",
    //});

    $('#POSRPuntoDeVenta_Plantilla').dxSelectBox({
        placeholder: "Seleccione una plantilla",
    });
    
    // Usuario
    CargarListaLookup("/api/Usuarios/ConsultarNew?valida_permiso=false", "POSRPuntoDeVenta_ModalCopiaPlantilla_Usuario", "Usuarios", "StrIdUsuario", "StrNombre", 1);
    var POSRPuntoDeVenta_ModalCopiaPlantilla_Usuario = $("#POSRPuntoDeVenta_ModalCopiaPlantilla_Usuario").dxLookup({
        tabIndex: POSRPuntoDeVenta_CodigoPermiso,
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (e) {
            // Obtener valor del campo
            txt_hgi_POSRPuntoDeVenta_Usuario = e.value;
            
            // Obtener index campo
            var index = $("#POSRPuntoDeVenta_ModalCopiaPlantilla_Usuario").dxLookup("instance").option().tabIndex;

            // Validar campo vacío
            if (txt_hgi_POSRPuntoDeVenta_Usuario == '' || txt_hgi_POSRPuntoDeVenta_Usuario == null) {
                $('#POSRPuntoDeVenta_ModalCopiaPlantilla_Usuario').dxLookup({}).dxValidator({
                    validationGroup: POSRPuntoDeVenta_ResumenValidacion,
                    validationRules: [
                        {
                            type: 'required',
                            message: 'Usuario requerido(a)'
                        },
                    ]
                });

                // Enfocar Usuario
                POSRPuntoDeVenta_ModalCopiaPlantilla_Usuario.focus();
            } else {
                // Enfocar botón Copiar		
                POSRPuntoDeVenta_ModalCopiaPlantilla_BtnGuardarCopiaPlantilla.focus();
            }
        },
    }).dxValidator({
        validationGroup: POSRPuntoDeVenta_ResumenValidacion,
        validationRules: [
            {
                type: 'required',
                message: 'Usuario requerido(a)'
            },
        ]
    }).dxLookup('instance');

    // Botón Copiar del modal Copiar plantilla
    const POSRPuntoDeVenta_ModalCopiaPlantilla_BtnGuardarCopiaPlantilla = $("#POSRPuntoDeVenta_BtnGuardarCopiaPlantilla").dxButton({
        tabIndex: POSRPuntoDeVenta_CodigoPermiso + 1,
        icon: "copy",
        text: "Copiar",
        type: "default",
        validationGroup: POSRPuntoDeVenta_ResumenValidacion,
        onClick: function (e) {
            // Validar si todos los campos del formulario están llenos
            var result = e.validationGroup.validate();
            if (result.isValid) {
                // Cerrar modal Copiar plantilla
                cerrarModal('POSRPuntoDeVenta_ModalCopiaPlantilla');

                // Copiar plantilla
                SrvPlantillasReportes.CopiarPlantilla(txt_hgi_POSRPuntoDeVenta_Reporte, txt_hgi_POSRPuntoDeVenta_Plantilla, txt_hgi_POSRPuntoDeVenta_Usuario).then(function (result) {
                    LoadSwalBasic('success', 'Notificación', "Plantilla copiada con éxito para el usuario " + txt_hgi_POSRPuntoDeVenta_Usuario, 'btn btn-success', 'Aceptar');
                });
            } else {
                // Enfocar campo Usuario
                POSRPuntoDeVenta_ModalCopiaPlantilla_Usuario.focus();
            }
        }
    }).dxButton('instance');

    // Botón Cancelar del modal Copiar plantilla
    $("#POSRPuntoDeVenta_BtnCancelarCopiaPlantilla").dxButton({
        icon: "close",
        text: "Cancelar",
        type: "normal",
        onClick: function (e) {
            cerrarModal('POSRPuntoDeVenta_ModalCopiaPlantilla');
        }
    });

    // 
    $("#POSRPuntoDeVenta_TituloPlantilla").dxTextBox({
        value: "",
        showClearButton: true,
        placeholder: "Nombre para guardar la plantilla",
        onValueChanged: function (data) {
            txt_hgi_POSRPuntoDeVenta_TituloPlantilla = data.value;
        }
    });

    //Consultar lista de POSRMaestros a los que tiene permiso	
    SrvReportes.ObtenerReportesXSubGrupo("2650022").then(function (result) {
        $('#POSRPuntoDeVenta_ListaReportes').dxSelectBox({
            placeholder: "Seleccione el reporte",
            dataSource: new DevExpress.data.ArrayStore({
                data: result.Datos,
                key: "StrIdReporte"
            }),
            displayExpr: "StrDescripcion",
            valueExpr: "StrIdReporte",
            value: result.Datos[0].StrIdReporte,
            onSelectionChanged: function (data) {
                //Reiniciamos la lista de POSRMaestros
                sessionStorage.setItem('dx-widget-gallery-data-grid-storing', '{}');

                txt_hgi_POSRPuntoDeVenta_Reporte = data.selectedItem.StrIdReporte;
                datos_item = data.component.option('selectedItem');
                Ingresar = datos_item.Ingresar;
                Editar = datos_item.Editar;
                Eliminar = datos_item.Eliminar;
                titulo_Reporte_defecto = datos_item.StrDescripcion;
                $('#POSRPuntoDeVenta_Plantilla').dxSelectBox({ value: '' });

                //Filtros por Fecha
                if (datos_item.IntTipoFiltro == 0) {
                    var data_fechas = ["Periodo", "Rango", "Fecha"];
                    $("#POSRPuntoDeVenta_RBFechas").dxRadioGroup({
                        items: data_fechas,
                        value: data_fechas[0],
                        layout: "horizontal",
                        onValueChanged: function (data) {
                            $('#POSRPuntoDeVenta_pnlFiltroFechas').show();
                            $('#POSRPuntoDeVenta_pnlFiltroPeriodos').hide();
                            txt_hgi_POSRPuntoDeVenta_Tipo_Fecha = data.value;
                            if (data.value == "Periodo") {
                                $("#POSRPuntoDeVenta_FechaDesde").dxDateBox({ visible: false });
                                $("#POSRPuntoDeVenta_FechaHasta").dxDateBox({ visible: false });
                            }
                            if (data.value == "Rango") {
                                $("#POSRPuntoDeVenta_FechaDesde").dxDateBox({ visible: true });
                                $("#POSRPuntoDeVenta_FechaHasta").dxDateBox({ visible: true });
                            }
                            if (data.value == "Fecha") {
                                $("#POSRPuntoDeVenta_FechaDesde").dxDateBox({ visible: true });
                                $("#POSRPuntoDeVenta_FechaHasta").dxDateBox({ visible: false });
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

                            txt_hgi_POSRPuntoDeVenta_FechaDesde = new Date('01-01-' + datos[0].Codigo).toDateString();
                            txt_hgi_POSRPuntoDeVenta_FechaHasta = new Date('01-01-' + datos[0].Codigo).toDateString();

                            $('#POSRPuntoDeVenta_AnioDesde').dxLookup({
                                items: datos,
                                displayExpr: 'Descripcion',
                                valueExpr: 'Codigo',
                                value: datos[0].Codigo,
                                onValueChanged: function (data) {
                                    if (data.value == "" || data.value == null) {
                                        txt_hgi_POSRPuntoDeVenta_FechaDesde = null;
                                    } else {
                                        txt_hgi_POSRPuntoDeVenta_FechaDesde = new Date('01-01-' + data.value).toDateString();
                                    }
                                }
                            });

                            $('#POSRPuntoDeVenta_AnioHasta').dxLookup({
                                items: datos,
                                displayExpr: 'Descripcion',
                                valueExpr: 'Codigo',
                                value: datos[0].Codigo,
                                onValueChanged: function (data) {
                                    if (data.value == "" || data.value == null) {
                                        txt_hgi_POSRPuntoDeVenta_FechaHasta = null;
                                    } else {
                                        txt_hgi_POSRPuntoDeVenta_FechaHasta = new Date('01-01-' + data.value).toDateString();
                                    }
                                }
                            });

                        }, error: function (error) {
                            LoadSwalBasic("error", "Error en el proceso de consulta", error.responseText, 'btn-danger', 'Aceptar');
                        }
                    });

                    var data_fechas = ["Periodo", "Rango", "Año"];
                    $("#POSRPuntoDeVenta_RBFechas").dxRadioGroup({
                        items: data_fechas,
                        value: data_fechas[0],
                        layout: "horizontal",
                        onValueChanged: function (data) {
                            $('#POSRPuntoDeVenta_pnlFiltroFechas').hide();
                            $('#POSRPuntoDeVenta_pnlFiltroPeriodos').show();
                            txt_hgi_POSRPuntoDeVenta_Tipo_Fecha = data.value;
                            if (data.value == "Periodo") {
                                $("#POSRPuntoDeVenta_AnioDesde").dxLookup({ visible: false });
                                $("#POSRPuntoDeVenta_AnioHasta").dxLookup({ visible: false });
                            }
                            if (data.value == "Rango") {
                                $("#POSRPuntoDeVenta_AnioDesde").dxLookup({ visible: true });
                                $("#POSRPuntoDeVenta_AnioHasta").dxLookup({ visible: true });
                            }
                            if (data.value == "Año") {
                                $("#POSRPuntoDeVenta_AnioDesde").dxLookup({ visible: true });
                                $("#POSRPuntoDeVenta_AnioHasta").dxLookup({ visible: false });
                            }
                        }
                    });
                }

                //*******************
                Evento_POSRPuntoDeVenta_ListaReportes();
                //*******************
            }
        })
    });

    // Botón Guardar plantilla
    $("#POSRPuntoDeVenta_BtnGuardarPlantilla").dxButton({
        icon: "save",
        hint: "Guardar plantilla",
        onClick: function (e) {
            if (!txt_hgi_POSRPuntoDeVenta_Reporte)
                LoadSwalBasic('error', 'Notificación', "Debe seleccionar un Reporte para guardar la plantilla.", 'btn btn-danger', 'Aceptar');
            else if (!$('#POSRPuntoDeVenta_SlbListaPlantillas').val()) {
                LoadSwalConfirm('error', 'Notificación', 'Debe seleccionar o digitar el nombre de plantilla para continuar.', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $('#POSRPuntoDeVenta_SlbListaPlantillas').focus(), '');
            }
            else {

                var filstros = "";

                try {
                    filstros = JSON.stringify($('#POSRPuntoDeVenta_filterBuilder').dxFilterBuilder('instance').option('value'));
                } catch (e) {}

                var plantilla_usuario =
				{
					StrIdReporte: txt_hgi_POSRPuntoDeVenta_Reporte,
					StrPlantilla: $('#POSRPuntoDeVenta_SlbListaPlantillas').val(),
					StrPlantillaFiltros: filstros,
					StrPlantillaCampos: ''
				};

                SrvPlantillasReportes.Guardar(plantilla_usuario).then(function (result) {
                    $('#wait').show();

                    POSRPuntoDeVenta_SendStorageRequest(txt_hgi_POSRPuntoDeVenta_Reporte, txt_hgi_POSRPuntoDeVenta_Plantilla, "text", "PUT", sessionStorage.getItem('dx-widget-gallery-data-grid-storing'));

                    POSRPuntoDeVenta_CargarPlantilla();

                    $('#POSRPuntoDeVenta_Plantilla').dxSelectBox({ value: $('#POSRPuntoDeVenta_SlbListaPlantillas').val() });

                    $('#POSRPuntoDeVenta_BtnGenerar').click();
                    $('#wait').hide();
                });
            }
        }
    });

    // Botón Eliminar plantilla
    $("#POSRPuntoDeVenta_BtnEliminarPlantilla").dxButton({
        icon: "clear",
        hint: "Eliminar plantilla",
        onClick: function (e) {
            if (!txt_hgi_POSRPuntoDeVenta_Reporte)
                LoadSwalBasic('error', 'Notificación', "Debe seleccionar un Reporte para eliminar la plantilla.", 'btn btn-danger', 'Aceptar');
            else if (!txt_hgi_POSRPuntoDeVenta_Plantilla)
                LoadSwalBasic('error', 'Notificación', "Debe seleccionar una plantilla para continuar.", 'btn btn-danger', 'Aceptar');
            else {
                SrvPlantillasReportes.Eliminar(txt_hgi_POSRPuntoDeVenta_Reporte, txt_hgi_POSRPuntoDeVenta_Plantilla).then(function (result) {
                    Evento_POSRPuntoDeVenta_ListaReportes();
                    $('#POSRPuntoDeVenta_GridReportes').dxDataGrid({ dataSource: null });
                    $('#POSRPuntoDeVenta_Plantilla').dxSelectBox({ value: '' });
                });
            }
        }
    });

    // Botón Copiar plantilla
    $("#POSRPuntoDeVenta_BtnCopiarPlantilla").dxButton({
        icon: "copy",
        hint: "Copiar plantilla",
        onClick: function (e) {
            if (!txt_hgi_POSRPuntoDeVenta_Reporte)
                LoadSwalBasic('error', 'Notificación', "Debe seleccionar un Reporte para copiar la plantilla.", 'btn btn-danger', 'Aceptar');
            else if (!txt_hgi_POSRPuntoDeVenta_Plantilla)
                LoadSwalBasic('error', 'Notificación', "Debe seleccionar una plantilla para continuar.", 'btn btn-danger', 'Aceptar');
            else {
                // Abrir modal Copiar plantilla
                abrirModal("POSRPuntoDeVenta_ModalCopiaPlantilla");

                // Enfocar Usuario
                POSRPuntoDeVenta_ModalCopiaPlantilla_Usuario.focus();
            }
        }
    });

    // Botón Cargar plantilla por defecto
    $("#POSRPuntoDeVenta_BtnCargarPlantillaDefecto").dxButton({
        icon: "refresh",
        hint: "Cargar plantilla por defecto",
        onClick: function (e) {
            if (!txt_hgi_POSRPuntoDeVenta_Reporte)
                LoadSwalBasic('error', 'Notificación', "Debe seleccionar un Reporte para copiar la plantilla.", 'btn btn-danger', 'Aceptar');
            else {
                Evento_POSRPuntoDeVenta_ListaReportes();
            }
        }
    });

    // Fecha Desde
    $("#POSRPuntoDeVenta_FechaDesde").dxDateBox({
        type: "date",
        visible: false,
        value: new Date().toDateString(),
        displayFormat: "yyyy-MM-dd",
        onValueChanged: function (data) {
            if (data.value == "" || data.value == null) {
                txt_hgi_POSRPuntoDeVenta_FechaDesde = null;
            } else {
                txt_hgi_POSRPuntoDeVenta_FechaDesde = new Date(data.value).toDateString();
            }
        },
        onKeyDown: function (data) { }
    });
    
    // Fecha Hasta
    $("#POSRPuntoDeVenta_FechaHasta").dxDateBox({
        type: "date",
        visible: false,
        value: new Date().toDateString(),
        displayFormat: "yyyy-MM-dd",
        onValueChanged: function (data) {
            if (data.value == "" || data.value == null) {
                txt_hgi_POSRPuntoDeVenta_FechaHasta = null;
            } else {
                txt_hgi_POSRPuntoDeVenta_FechaHasta = new Date(data.value).toDateString();
            }
        },
        onKeyDown: function (data) { }
    });

    function Evento_POSRPuntoDeVenta_ListaReportes() {

        $('#POSRPuntoDeVenta_panelGenerar').show();

        POSRPuntoDeVenta_LimpiarConsulta();

        if (txt_hgi_POSRPuntoDeVenta_Reporte) {
            //Consultar Los filtros
            $.ajax({
                url: sessionStorage.getItem("RutaServicios") + '/api/Reportes/ConsultarFiltros?reporte=' + txt_hgi_POSRPuntoDeVenta_Reporte, type: 'GET',
                headers:
				{
				    'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
				},
                success: function (datos) {

                    try {
                        $('#POSRPuntoDeVenta_filterBuilder').dxFilterBuilder('instance').option('value', null);
                    } catch (e) {}

                    DevExpress.localization.locale('es');

                    $("#POSRPuntoDeVenta_filterBuilder").dxFilterBuilder({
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
                url: sessionStorage.getItem("RutaServicios") + '/api/ReportesCampos/ObtenerCamposdelReporte?reporte=' + txt_hgi_POSRPuntoDeVenta_Reporte, type: 'GET',
                headers:
				{
				    'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
				},
                success: function (datos) {
                    try {
                        //Se agregan los campos a la lista para seleccionar el campo por el que desean sumar en la agrupacion					
                        $('#POSRPuntoDeVenta_GridReportes').dxDataGrid({
                            columns: datos.Lista_Columna,
                            summary: datos.summary
                        });

                    } catch (e) {

                    }
                }, error: function (error) {
                    LoadSwalBasic("error", "Error en el proceso de consulta", error.responseText, 'btn-danger', 'Aceptar');
                }
            });

            POSRPuntoDeVenta_CargarPlantilla();
        }
    }

    function POSRPuntoDeVenta_CargarPlantilla() {
        SrvPlantillasReportes.ObtenerPlantillaReportes(txt_hgi_POSRPuntoDeVenta_Reporte).then(function (result) {

            $('#POSRPuntoDeVenta_Plantilla').dxSelectBox({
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
                    id: "POSRPuntoDeVenta_SlbListaPlantillas",
                },
                onFocusOut: function (data) {
                    $('#POSRPuntoDeVenta_Plantilla').dxSelectBox({ placeholder: "" });
                    $('#POSRPuntoDeVenta_SlbListaPlantillas').val(txt_hgi_POSRPuntoDeVenta_Plantilla);
                },
                onKeyUp: function (data) {
                    txt_hgi_POSRPuntoDeVenta_Plantilla = $('#POSRPuntoDeVenta_SlbListaPlantillas').val();
                },
                onValueChanged: function (data) {
                    if (data.value != undefined && data.value != "") {
                        datos_item = data.component.option('selectedItem');
                        try {
                            txt_hgi_POSRPuntoDeVenta_Plantilla = datos_item.Plantilla;
                            POSRPuntoDeVenta_ActivarAutoguardado();
                        } catch (e) { }

                        $("#POSRPuntoDeVenta_TituloPlantilla").dxTextBox({ value: txt_hgi_POSRPuntoDeVenta_Plantilla });

                        if (datos_item != null) {
                            POSRPuntoDeVenta_CargarDatosPlantilla(datos_item);
                        }
                    } else
                        txt_hgi_POSRPuntoDeVenta_Plantilla = data.component.option('selectedItem');
                }
            });

            POSRPuntoDeVenta_ActivarAutoguardado();
        });
    }

    function POSRPuntoDeVenta_ActivarAutoguardado() {
        if (txt_hgi_POSRPuntoDeVenta_Plantilla != undefined) {
            SrvPlantillasReportes.ConsultarCamposPlantilla(txt_hgi_POSRPuntoDeVenta_Reporte, txt_hgi_POSRPuntoDeVenta_Plantilla).then(function (filtros_columnas) {
                $('#wait').hide();
                sessionStorage.setItem('dx-widget-gallery-data-grid-storing', filtros_columnas);

                gridDatos = $('#POSRPuntoDeVenta_GridReportes').dxDataGrid({

                    calculateSortValue: function (row) {
                        return row.HeadingSortValue;
                    },
                    dataSource: null,
                    filterRow: {
                        visible: true,
                        applyFilter: 'auto'
                    },
                    grouping: {
                        autoExpandAll: !$('#POSRPuntoDeVenta_CBContraerResultados').dxCheckBox('instance').option('value')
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

                            } catch (e) { }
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
                        fileName: "Reporte de Punto de venta",
                        id: "POSRPuntoDeVenta_BtnExportar",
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
                                    $("#POSRPuntoDeVenta_CBContraerResultados").dxCheckBox({ value: data.value });
                                },
                            }
                        })
                    },
                    //*************************************
                }).dxDataGrid('instance');
            });
        }
    }

    function POSRPuntoDeVenta_CargarDatosPlantilla(datos_item) {

        try {
            var datos = JSON.parse(datos_item.StrPlantillaFiltros);
        } catch (e) { }

        $('#POSRPuntoDeVenta_filterBuilder').dxFilterBuilder('instance').option('value', datos);

        $('#POSRPuntoDeVenta_GridReportes').dxDataGrid({ dataSource: '' });

        POSRPuntoDeVenta_LimpiarConsulta();
    }

    // Botón Generar informe
    $("#POSRPuntoDeVenta_BtnGenerar").dxButton({
        stylingMode: "contained",
        text: "Generar",
        type: "success",
        width: 120,
        onClick: function (e) {
            POSRPuntoDeVenta_GenerarReporte();
        }
    });

    function POSRPuntoDeVenta_GenerarReporte() {
        if (txt_hgi_POSRPuntoDeVenta_Reporte != undefined && txt_hgi_POSRPuntoDeVenta_Reporte != "") {
            const parametros = $('#POSRPuntoDeVenta_filterBuilder').dxFilterBuilder('instance').option('value');
            var tipo_fecha = txt_hgi_POSRPuntoDeVenta_Tipo_Fecha;
            if (datos_item.IntTipoFiltro == 1 && tipo_fecha == "Periodo") {
                tipo_fecha = 'AñoPeriodo';
            }
            generar_analytics('reporte', 'generar POSRMaestros');
            $('#wait').show();
            $.ajax({
                url: sessionStorage.getItem("RutaServicios") + '/api/Reportes/Consultar?parametros=' + parametros + '&tipo_fecha=' + tipo_fecha + '&fecha_desde=' + txt_hgi_POSRPuntoDeVenta_FechaDesde + '&fecha_hasta=' + txt_hgi_POSRPuntoDeVenta_FechaHasta + "&reporte=" + txt_hgi_POSRPuntoDeVenta_Reporte, type: 'GET',
                headers:
				{
				    'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
				},
                success: function (datos) {

                    POSRPuntoDeVenta_LimpiarConsulta();

                    if (txt_hgi_POSRPuntoDeVenta_Plantilla != "" && txt_hgi_POSRPuntoDeVenta_Plantilla != undefined) {
                        SrvPlantillasReportes.ConsultarCamposPlantilla(txt_hgi_POSRPuntoDeVenta_Reporte, txt_hgi_POSRPuntoDeVenta_Plantilla).then(function (filtros_columnas) {
                            $('#wait').hide();
                            POSRPuntoDeVenta_ConsultaDatos(datos, filtros_columnas);
                        });
                    } else {
                        $('#wait').hide();
                        POSRPuntoDeVenta_ConsultaDatos(datos, '');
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

    function POSRPuntoDeVenta_ConsultaDatos(datos, filtros_columnas) {

        if (filtros_columnas != null && filtros_columnas != "" && filtros_columnas != undefined) {
            var cargar_columnas = JSON.parse(filtros_columnas).columns;
            var cargar_pageSize = JSON.parse(filtros_columnas).pageSize;
        }

        gridDatos = $('#POSRPuntoDeVenta_GridReportes').dxDataGrid({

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
                autoExpandAll: !$('#POSRPuntoDeVenta_CBContraerResultados').dxCheckBox('instance').option('value')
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
                fileName: "Reporte de Punto de venta",
                id: "POSRPuntoDeVenta_BtnExportar",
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
                            $("#POSRPuntoDeVenta_CBContraerResultados").dxCheckBox({ value: data.value });
                        },
                    }
                })
            },
            columns: cargar_columnas
            //*************************************
        }).dxDataGrid('instance');
    }

    function POSRPuntoDeVenta_SendStorageRequest(reporte, plantilla_usuario, dataType, method, data) {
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
    function POSRPuntoDeVenta_ConsultarCamposPlantilla(reporte, plantilla_usuario, dataType, method, data) {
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

    function POSRPuntoDeVenta_ActualizarCamposPlantilla(reporte, plantilla_usuario, dataType, method, datos) {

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

