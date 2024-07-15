

app.controller('ReportesController', function ReportesController($scope, $routeParams, $rootScope, $location, SrvComboTabla, SrvReportes, SrvPlantillasReportes) {

    // Instanciar variables globales
    var txt_hgi_ADRDocumentos_Usuario;

    console.log("parametro ", $routeParams.reporte);
    $('#contenedor_reportes div[id]').each(function (index) {
        var nombre = $(this)[0].id;
        if (nombre.includes("rpt99")) {
            nombre = nombre.replace("_rpt99", "");
            $(this).attr('id', $routeParams.reporte + nombre);
        }
    });

    $('.plantilla_existe').hide();

    var ADRDocumentos_GridReportes;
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

    var gridDatos,
        datos_item,
        txt_hgi_ADRDocumentos_Plantilla,
        txt_hgi_ADRDocumentos_Reporte;

    var reporte_cambios_pendientes = false;

    var txt_hgi_Fecha_Desde_Reporte_DocumentosAdministrativo = new Date().toDateString();
    var txt_hgi_Fecha_Hasta_Reporte_DocumentosAdministrativo = new Date().toDateString();

    let CodigoPermiso = $routeParams.reporte;

    var ADRDocumentos_ResumenValidacion = "ADRDocumentos_ResumenValidacion";
    $("#ADRDocumentos_ResumenValidacion").dxValidationSummary(
	{
	    validationGroup: ADRDocumentos_ResumenValidacion
	});

    var ADRDocumentos_ResumenValidacion_dos = "ADRDocumentos_ResumenValidacion_dos";
    $("#ADRDocumentos_ResumenValidacion_dos").dxValidationSummary(
	{
	    validationGroup: ADRDocumentos_ResumenValidacion_dos
	});

    //$("#ckkcontraerresultados" + $routeParams.reporte + "").dxCheckBox({
    //    value: true,
    //    visible: false,
    //    text: 'Contraer',
    //    onValueChanged: function (data) {
    //        $("#" + $routeParams.reporte + "_GridReportes').dxDataGrid({
    //            grouping: {
    //                autoExpandAll: !data.value
    //            }
    //        })
    //    }
    //});

    generar_analytics('reporte', 'ingreso');

    function LimpiarConsultaADRDocumentos() {

        gridDatos = $('#' + $routeParams.reporte + '_GridReportes').dxDataGrid({

            calculateSortValue: function (row) {
                return row.HeadingSortValue;
            },
            dataSource: null,
            filterRow: {
                visible: true,
                applyFilter: 'auto'
            },
            grouping: {
                //autoExpandAll: !$('#ckkcontraerresultados" + $routeParams.reporte + "').dxCheckBox('instance').option('value')
            },
            stateStoring: {
                savingTimeout: 10,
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
                fileName: "Reporte de Documentos Administrativo",
                id: "ADRDocumentos_BtnExportar",
                allowExportSelectedData: false, texts: { exportAll: "Exportar a Excel" }
            },
            //searchPanel: {
            //    visible: true,
            //},
            paging: {
                pageSize: 20,
            },
            pager: {
                showPageSizeSelector: true,
                allowedPageSizes: [20, 50, 100],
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
                    locateInMenu: "auto",
                    widget: "dxCheckBox",
                    options: {
                        text: 'Contraer',
                        visible: true,
                        value: true,
                        onValueChanged: function (data) {
                            $('#wait').show();
                            gridDatos.option('grouping.autoExpandAll', !data.value);
                            setTimeout(function () {
                                $('#wait').hide();
                            }, 2000)
                        },
                    }
                },
                {
                    location: "after",
                    widget: "dxTextBox",
                    locateInMenu: "auto",
                    options: {
                        mode: 'search',
                        placeholder: 'Buscar...',
                        onValueChanged: function (e) {
                            gridDatos.searchByText(e.value);
                        }
                    }
                })
            },
            //*************************************
        }).dxDataGrid('instance');

    }

    var txt_hgi_ADRDocumentos_TituloReporte;
    var Ingresar, Editar, Eliminar, titulo_Reporte_defecto;
    var txt_hgi_Tipo_Fecha_Reporte_Documentos = "Periodo";
    var txt_hgi_Expresado_En = "Pesos";
    var combotablaGenerico;


    $('#' + $routeParams.reporte + '_Lista').dxLookup({ //Se pone con intencion que sea lookup para que pueda cargar correctamente luego y se convierta en el selectbox con la data que consulta.
        label: "Reporte",
        placeholder: "Seleccione el reporte",
    });

    $('#' + $routeParams.reporte + '_Lista_Plantillas').dxLookup({
        label: "Plantilla",
        placeholder: "Seleccione una plantilla",
    });

    // Usuario
    CargarListaLookup("/api/Usuarios/ConsultarNew?valida_permiso=false", $routeParams.reporte + "_ModalCopiarPlantilla_Usuario", "Usuarios", "StrIdUsuario", "StrNombre", 1);
    var ADRDocumentos_ModalCopiarPlantilla_Usuario = $("#ADRDocumentos_ModalCopiarPlantilla_Usuario").dxLookup({
        tabIndex: CodigoPermiso,
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (e) {
            // Obtener valor del campo
            txt_hgi_ADRDocumentos_Usuario = e.value;

            // Obtener index campo
            var index = $("#ADRDocumentos_ModalCopiarPlantilla_Usuario").dxLookup("instance").option().tabIndex;

            // Validar campo vacío
            if (txt_hgi_ADRDocumentos_Usuario == '' || txt_hgi_ADRDocumentos_Usuario == null) {
                $('#ADRDocumentos_ModalCopiarPlantilla_Usuario').dxLookup({}).dxValidator({
                    validationGroup: ADRDocumentos_ResumenValidacion,
                    validationRules: [
                        {
                            type: 'required',
                            message: 'Usuario requerido(a)'
                        },
                    ]
                });

                // Enfocar Usuario
                ADRDocumentos_ModalCopiarPlantilla_Usuario.focus();
            } else {
                // Enfocar botón Copiar		
                ADRDocumentos_ModalCopiarPlantilla_BtnGuardarCopiaPlantilla.focus();
            }
        },
    }).dxValidator({
        validationGroup: ADRDocumentos_ResumenValidacion,
        validationRules: [
            {
                type: 'required',
                message: 'Usuario requerido(a)'
            },
        ]
    }).dxLookup('instance');

    // Botón Copiar del modal Copiar plantilla
    const ADRDocumentos_ModalCopiarPlantilla_BtnGuardarCopiaPlantilla = $("#ADRDocumentos_ModalCopiarPlantilla_BtnGuardarCopiaPlantilla").dxButton({
        tabIndex: CodigoPermiso + 1,
        icon: "copy",
        text: "Copiar",
        type: "default",
        validationGroup: ADRDocumentos_ResumenValidacion,
        onClick: function (e) {
            // Validar si todos los campos del formulario están llenos
            var result = e.validationGroup.validate();
            if (result.isValid) {
                // Cerrar modal Copiar plantilla
                cerrarModal('ADRDocumentos_ModalCopiarPlantilla');

                // Copiar plantilla
                SrvPlantillasReportes.CopiarPlantilla(txt_hgi_ADRDocumentos_Reporte, txt_hgi_ADRDocumentos_Plantilla, txt_hgi_ADRDocumentos_Usuario).then(function (result) {
                    LoadSwalBasic('success', 'Notificación', "Plantilla copiada con éxito para el usuario " + txt_hgi_ADRDocumentos_Usuario, 'btn btn-success', 'Aceptar');
                });
            } else {
                // Enfocar campo Usuario
                ADRDocumentos_ModalCopiarPlantilla_Usuario.focus();
            }
        }
    }).dxButton('instance');

    // Botón Cancelar del modal Copiar plantilla
    $("#ADRDocumentos_BtnCancelarCopiaPlantilla").dxButton({
        icon: "close",
        text: "Cerrar",
        type: "normal",
        onClick: function (e) {
            cerrarModal('ADRDocumentos_ModalCopiarPlantilla');
        }
    });

    // Nombre Plantilla
    var ADRDocumentos_ModalCrearPlantilla_Nombre = $("#" + $routeParams.reporte + "_ModalCrearPlantilla_Nombre").dxTextBox({
        tabIndex: CodigoPermiso,
        onValueChanged: function (e) {
            // Obtener valor del campo
            txt_hgi_ADRDocumentos_Plantilla = e.value;

            // Obtener index campo
            var index = $("#" + $routeParams.reporte + "_ModalCrearPlantilla_Nombre").dxTextBox("instance").option().tabIndex;

            // Validar campo vacío
            if (txt_hgi_ADRDocumentos_Plantilla == '' || txt_hgi_ADRDocumentos_Plantilla == null) {
                $("#" + $routeParams.reporte + "_ModalCrearPlantilla_Nombre").dxTextBox({}).dxValidator({
                    validationGroup: ADRDocumentos_ResumenValidacion_dos,
                    validationRules: [
                        {
                            type: 'required',
                            message: 'Nombre requerido(a)'
                        },
                    ]
                });

                ADRDocumentos_ModalCrearPlantilla_Nombre.focus();
            } else {
                // Enfocar botón Copiar		
                ADRDocumentos_BtnGuardarCrearPlantilla.focus();
            }
        },
    }).dxValidator({
        validationGroup: ADRDocumentos_ResumenValidacion_dos,
        validationRules: [
            {
                type: 'required',
                message: 'Nombre requerido(a)'
            },
        ]
    }).dxTextBox('instance');

    // Botón Crear del modal crear plantilla
    const ADRDocumentos_BtnGuardarCrearPlantilla = $("#ADRDocumentos_BtnGuardarCrearPlantilla").dxButton({
        tabIndex: CodigoPermiso + 1,
        icon: "save",
        text: "Crear",
        type: "default",
        validationGroup: ADRDocumentos_ResumenValidacion_dos,
        onClick: function (e) {

            $("#" + $routeParams.reporte + "_ModalCrearPlantilla_Nombre").dxTextBox({}).dxValidator({
                validationRules: [{
                    type: 'required',
                    message: 'Nombre requerido(a)'
                }]
            })

            // Validar si todos los campos del formulario están llenos
            var result = e.validationGroup.validate();
            if (result.isValid) {
                var filtros = "";

                try {
                    filtros = JSON.stringify($("#" + $routeParams.reporte + "_FilterBuilder").dxFilterBuilder('instance').option('value'));
                } catch (e) { }

                var nombre_plantilla = $("#" + $routeParams.reporte + "_ModalCrearPlantilla_Nombre").dxTextBox('instance').option('value');

                var plantilla_usuario =
                {
                    StrIdReporte: txt_hgi_ADRDocumentos_Reporte,
                    StrPlantilla: nombre_plantilla,
                    StrPlantillaFiltros: filtros,
                    StrPlantillaCampos: ''
                };

                SrvPlantillasReportes.Guardar(plantilla_usuario).then(function (result) {

                    $('#wait').show();

                    ADRDocumentos_SendStorageRequest(txt_hgi_ADRDocumentos_Reporte, txt_hgi_ADRDocumentos_Plantilla, "text", "PUT", sessionStorage.getItem('dx-widget-gallery-data-grid-storing'));

                    ADRDocumentos_CargarPlantillasReporte();

                    $("#" + $routeParams.reporte + "_Lista_Plantillas").dxLookup({ value: nombre_plantilla });

                    $('#wait').hide();

                    // Cerrar modal Copiar plantilla
                    cerrarModal('ADRDocumentos_ModalCrearPlantilla');

                    $("#" + $routeParams.reporte + "_ModalCrearPlantilla_Nombre").dxTextBox({ value: '' }).dxValidator({ validationRules: [] })

                });

            } else {
                // Enfocar campo Usuario
                ADRDocumentos_ModalCrearPlantilla_Nombre.focus();
            }
        }
    }).dxButton('instance');

    // Botón Cancelar del modal crear plantilla
    $("#ADRDocumentos_BtnCancelarCrearPlantilla").dxButton({
        icon: "close",
        text: "Cerrar",
        type: "normal",
        onClick: function (e) {
            cerrarModal('ADRDocumentos_ModalCrearPlantilla');
        }
    });

    $("#" + $routeParams.reporte + "_TituloReporte").dxTextBox({
        value: "",
        showClearButton: true,
        placeholder: "Nombre para guardar la plantilla",
        onValueChanged: function (data) {
            txt_hgi_ADRDocumentos_TituloReporte = data.value;
        }
    });

    //Consultar lista de " + $routeParams.reporte + " a los que tiene permiso	
    SrvReportes.ObtenerReportesXSubGrupo($routeParams.reporte).then(function (result) {
        if (result.Datos.length > 0) {
            $('#' + $routeParams.reporte + '_Lista_Plantillas').dxLookup({
                dropDownOptions: {
                    hideOnOutsideClick: true,
                    showTitle: true,
                    titleTemplate: function (container, options) {
                        $("<div class='dx-toolbar-items-container' style='display:flex;justify-content: space-between; height: 28px'>")
                        .append(
                            $("<p style='font-size:18px; padding-top: 2px;'>Plantillas</p>")
                        )
                        .append(
                            $("<a style='display: inline-block; text-decoration: none; margin: 2px 0px 0px 2px;'></a>").dxButton({
                                icon: "plus",
                                elementAttr: { id: "" + $routeParams.reporte + "_CrearPlantillaInterno" },
                                //type: "success",
                                hint: 'Crear Plantilla',
                                onClick: function () {
                                    $("#" + $routeParams.reporte + "_Lista_Plantillas").dxLookup("instance").close();
                                    abrirModal($routeParams.reporte + "_ModalCrearPlantilla");
                                    setTimeout(function () {
                                        $("#" + $routeParams.reporte + "_ModalCrearPlantilla_Nombre").dxTextBox("instance").focus()
                                    }, 200);
                                }
                            })
                        )
                        .appendTo(container);
                    }
                }
            });
        }
        else {
            $("#" + $routeParams.reporte + "_Lista_Plantillas").dxLookup({
                dropDownOptions: {
                    hideOnOutsideClick: true,
                    showTitle: true,
                    title: 'Plantillas'
                }
            });

        }

        $("#" + $routeParams.reporte + "_Lista").dxSelectBox({
            placeholder: "Seleccione el reporte",
            dataSource: new DevExpress.data.ArrayStore({
                data: result.Datos,
                key: "StrIdReporte"
            }),
            displayExpr: "StrDescripcion",
            valueExpr: "StrIdReporte",
            label: "Reporte",
            value: result.Datos.length > 0 ? result.Datos[0].StrIdReporte : "",
            onSelectionChanged: function (data) {

                //Reiniciamos la lista de " + $routeParams.reporte + "
                sessionStorage.setItem('dx-widget-gallery-data-grid-storing', '{}');

                txt_hgi_ADRDocumentos_Reporte = data.selectedItem.StrIdReporte;
                datos_item = data.component.option('selectedItem');
                Ingresar = datos_item.Ingresar;
                Editar = datos_item.Editar;
                Eliminar = datos_item.Eliminar;
                titulo_Reporte_defecto = datos_item.StrDescripcion;
                $("#" + $routeParams.reporte + '_Lista_Plantillas').dxLookup({ value: '' });

                //Filtros por Fecha
                if (datos_item.IntTipoFiltro == 0) {
                    var data_fechas = ["Periodo", "Rango", "Fecha"];
                    $("#" + $routeParams.reporte + "_RBFechas").dxRadioGroup({
                        items: data_fechas,
                        value: data_fechas[0],
                        layout: "horizontal",
                        onValueChanged: function (data) {
                            $("#" + $routeParams.reporte + "_PnlFiltroFechas").show();
                            $("#" + $routeParams.reporte + "_PnlFiltroPeriodos").hide();
                            txt_hgi_Tipo_Fecha_Reporte_Documentos = data.value;
                            if (data.value == "Periodo") {
                                $("#" + $routeParams.reporte + "_FechaDesde").dxDateBox({ visible: false });
                                $("#" + $routeParams.reporte + "_FechaHasta").dxDateBox({ visible: false });
                            }
                            if (data.value == "Rango") {
                                $("#" + $routeParams.reporte + "_FechaDesde").dxDateBox({ visible: true });
                                $("#" + $routeParams.reporte + "_FechaHasta").dxDateBox({ visible: true });
                            }
                            if (data.value == "Fecha") {
                                $("#" + $routeParams.reporte + "_FechaDesde").dxDateBox({ visible: true });
                                $("#" + $routeParams.reporte + "_FechaHasta").dxDateBox({ visible: false });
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

                            txt_hgi_Fecha_Desde_Reporte_DocumentosAdministrativo = new Date('01-01-' + datos[0].Codigo).toDateString();
                            txt_hgi_Fecha_Hasta_Reporte_DocumentosAdministrativo = new Date('01-01-' + datos[0].Codigo).toDateString();

                            $("#" + $routeParams.reporte + "_AnioDesde").dxLookup({
                                items: datos,
                                displayExpr: 'Descripcion',
                                valueExpr: 'Codigo',
                                value: datos[0].Codigo,
                                onValueChanged: function (data) {
                                    if (data.value == "" || data.value == null) {
                                        txt_hgi_Fecha_Desde_Reporte_DocumentosAdministrativo = null;
                                    } else {
                                        txt_hgi_Fecha_Desde_Reporte_DocumentosAdministrativo = new Date('01-01-' + data.value).toDateString();
                                    }
                                }
                            });

                            $("#" + $routeParams.reporte + "_AnioHasta").dxLookup({
                                items: datos,
                                displayExpr: 'Descripcion',
                                valueExpr: 'Codigo',
                                value: datos[0].Codigo,
                                onValueChanged: function (data) {
                                    if (data.value == "" || data.value == null) {
                                        txt_hgi_Fecha_Hasta_Reporte_DocumentosAdministrativo = null;
                                    } else {
                                        txt_hgi_Fecha_Hasta_Reporte_DocumentosAdministrativo = new Date('01-01-' + data.value).toDateString();
                                    }
                                }
                            });

                        }, error: function (error) {
                            LoadSwalBasic("error", "Error en el proceso de consulta", error.responseText, 'btn-danger', 'Aceptar');
                        }
                    });

                    var data_fechas = ["Periodo", "Rango", "Año"];
                    $("#" + $routeParams.reporte + "_RBFechas").dxRadioGroup({
                        items: data_fechas,
                        value: data_fechas[0],
                        layout: "horizontal",
                        onValueChanged: function (data) {
                            $("#" + $routeParams.reporte + "_PnlFiltroFechas").hide();
                            $("#" + $routeParams.reporte + "_PnlFiltroPeriodos").show();
                            txt_hgi_Tipo_Fecha_Reporte_Documentos = data.value;
                            if (data.value == "Periodo") {
                                $("#" + $routeParams.reporte + "_AnioDesde").dxLookup({ visible: false });
                                $("#" + $routeParams.reporte + "_AnioHasta").dxLookup({ visible: false });
                            }
                            if (data.value == "Rango") {
                                $("#" + $routeParams.reporte + "_AnioDesde").dxLookup({ visible: true });
                                $("#" + $routeParams.reporte + "_AnioHasta").dxLookup({ visible: true });
                            }
                            if (data.value == "Año") {
                                $("#" + $routeParams.reporte + "_AnioDesde").dxLookup({ visible: true });
                                $("#" + $routeParams.reporte + "_AnioHasta").dxLookup({ visible: false });
                            }
                        }
                    });
                }
                //*******************
                Evento_ADRDocumentos_Lista_ADRDocumentos();
            }
        })
    });

    // Botón Crear plantilla
    $("#" + $routeParams.reporte + "_BtnCrearPlantilla").dxButton({
        icon: "plus",
        hint: "Crear plantilla",
        onClick: function (e) {
            abrirModal($routeParams.reporte + "_ModalCrearPlantilla");
            setTimeout(function () {
                $("#" + $routeParams.reporte + "_ModalCrearPlantilla_Nombre").dxTextBox("instance").focus()
            }, 200);
        }
    });

    // Botón Guardar plantilla
    $("#" + $routeParams.reporte + "_BtnGuardarPlantilla").dxButton({
        icon: "save",
        hint: "Actualizar plantilla",
        onClick: function (e) {
            txt_hgi_ADRDocumentos_Plantilla = $("#" + $routeParams.reporte + "_Lista_Plantillas").dxLookup('instance').option('value');

            if (!txt_hgi_ADRDocumentos_Reporte)
                LoadSwalBasic('error', 'Notificación', "Debe seleccionar un Reporte para guardar la plantilla.", 'btn btn-danger', 'Aceptar');
            else if (!txt_hgi_ADRDocumentos_Plantilla) {
                LoadSwalConfirm('error', 'Notificación', 'Debe seleccionar una plantilla para continuar.', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $("#" + $routeParams.reporte + "_SlbListaPlantillas").focus(), '');
            }
            else {

                var filstros = "";

                try {
                    filstros = JSON.stringify($("#" + $routeParams.reporte + "_FilterBuilder").dxFilterBuilder('instance').option('value'));
                } catch (e) { }

                var plantilla_usuario =
				{
				    StrIdReporte: txt_hgi_ADRDocumentos_Reporte,
				    StrPlantilla: txt_hgi_ADRDocumentos_Plantilla,
				    StrPlantillaFiltros: filstros,
				    StrPlantillaCampos: ''
				};

                SrvPlantillasReportes.Guardar(plantilla_usuario).then(function (result) {
                    $('#wait').show();

                    ADRDocumentos_SendStorageRequest(txt_hgi_ADRDocumentos_Reporte, txt_hgi_ADRDocumentos_Plantilla, "text", "PUT", sessionStorage.getItem('dx-widget-gallery-data-grid-storing'));

                    ADRDocumentos_CargarPlantillasReporte();

                    $("#" + $routeParams.reporte + "_Lista_Plantillas").dxLookup({ value: txt_hgi_ADRDocumentos_Plantilla });

                    $('#wait').hide();
                });
            }
        }
    });

    // Botón Eliminar plantilla
    $("#" + $routeParams.reporte + "_BtnEliminarPlantilla").dxButton({
        icon: "clear",
        hint: "Eliminar plantilla",
        onClick: function (e) {
            txt_hgi_ADRDocumentos_Plantilla = $("#" + $routeParams.reporte + "_Lista_Plantillas").dxLookup('instance').option('value');

            if (!txt_hgi_ADRDocumentos_Reporte)
                LoadSwalBasic('error', 'Notificación', "Debe seleccionar un Reporte para eliminar la plantilla.", 'btn btn-danger', 'Aceptar');
            else if (!txt_hgi_ADRDocumentos_Plantilla)
                LoadSwalBasic('error', 'Notificación', "Debe seleccionar una plantilla para continuar.", 'btn btn-danger', 'Aceptar');
            else {
                SrvPlantillasReportes.Eliminar(txt_hgi_ADRDocumentos_Reporte, txt_hgi_ADRDocumentos_Plantilla).then(function (result) {
                    Evento_ADRDocumentos_Lista_ADRDocumentos();
                    $("#" + $routeParams.reporte + "_GridReportes").dxDataGrid({ dataSource: null });
                    $("#" + $routeParams.reporte + "_Lista_Plantillas").dxLookup({ value: '' });
                });
            }
        }
    });

    // Botón Copiar plantilla
    $("#" + $routeParams.reporte + "_BtnCopiarPlantilla").dxButton({
        icon: "copy",
        hint: "Copiar plantilla",
        onClick: function (e) {
            txt_hgi_ADRDocumentos_Plantilla = $("#" + $routeParams.reporte + "_Lista_Plantillas").dxLookup('instance').option('value');

            if (!txt_hgi_ADRDocumentos_Reporte)
                LoadSwalBasic('error', 'Notificación', "Debe seleccionar un Reporte para copiar la plantilla.", 'btn btn-danger', 'Aceptar');
            else if (!txt_hgi_ADRDocumentos_Plantilla)
                LoadSwalBasic('error', 'Notificación', "Debe seleccionar una plantilla para continuar.", 'btn btn-danger', 'Aceptar');
            else {
                abrirModal($routeParams.reporte + "_ModalCopiarPlantilla");
            }
        }
    });

    // Botón Cargar plantilla por defecto
    $("#" + $routeParams.reporte + "_BtnCargarPlantillaDefecto").dxButton({
        icon: "refresh",
        hint: "Cargar plantilla por defecto",
        onClick: function (e) {
            if (!txt_hgi_ADRDocumentos_Reporte)
                LoadSwalBasic('error', 'Notificación', "Debe seleccionar un Reporte para copiar la plantilla.", 'btn btn-danger', 'Aceptar');
            else {
                Evento_ADRDocumentos_Lista_ADRDocumentos();
            }
        }
    });

    $("#" + $routeParams.reporte + "_FechaDesde").dxDateBox({
        type: "date",
        visible: false,
        value: new Date().toDateString(),
        displayFormat: "yyyy-MM-dd",
        onValueChanged: function (data) {
            if (data.value == "" || data.value == null) {
                txt_hgi_Fecha_Desde_Reporte_DocumentosAdministrativo = null;
            } else {
                txt_hgi_Fecha_Desde_Reporte_DocumentosAdministrativo = new Date(data.value).toDateString();
            }
        }
		, onKeyDown: function (data) {
		}
    });

    $("#" + $routeParams.reporte + "_FechaHasta").dxDateBox({
        type: "date",
        visible: false,
        value: new Date().toDateString(),
        displayFormat: "yyyy-MM-dd",
        onValueChanged: function (data) {
            if (data.value == "" || data.value == null) {
                txt_hgi_Fecha_Hasta_Reporte_DocumentosAdministrativo = null;
            } else {
                txt_hgi_Fecha_Hasta_Reporte_DocumentosAdministrativo = new Date(data.value).toDateString();
            }
        },
        onKeyDown: function (data) { }
    });

    $('#ADRDocumentos_BtnAccordion').dxAccordion({
        items: ["Filtros de Búsqueda"],
        animationDuration: 300,
        collapsible: true,
        multiple: false,
        //selectedIndex: -1,
        itemTemplate: $("#" + $routeParams.reporte + "_FilterBuilder").dxFilterBuilder({})
    });

    function Evento_ADRDocumentos_Lista_ADRDocumentos() {

        $("#" + $routeParams.reporte + "_panelGenerar").show();

        LimpiarConsultaADRDocumentos();

        if (txt_hgi_ADRDocumentos_Reporte) {
            //Consultar Los filtros
            $.ajax({
                url: sessionStorage.getItem("RutaServicios") + '/api/Reportes/ConsultarFiltros?reporte=' + txt_hgi_ADRDocumentos_Reporte, type: 'GET',
                headers:
				{
				    'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
				},
                success: function (datos) {
                    try {
                        $("#" + $routeParams.reporte + "_FilterBuilder").dxFilterBuilder('instance').option('value', null);
                    } catch (e) { }

                    DevExpress.localization.locale('es');

                    $("#" + $routeParams.reporte + "_FilterBuilder").dxFilterBuilder({
                        fields: datos,
                        groupOperationDescriptions: {
                            and: "Donde"
                        },
                        filterOperationDescriptions: {
                            equal: "=",
                        },
                        onContentReady: function (e) {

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
                url: sessionStorage.getItem("RutaServicios") + '/api/ReportesCampos/ObtenerCamposdelReporte?reporte=' + txt_hgi_ADRDocumentos_Reporte, type: 'GET',
                headers:
				{
				    'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
				},
                success: function (datos) {

                    try {
                        //Se agregan los campos a la lista para seleccionar el campo por el que desean sumar en la agrupacion					
                        $("#" + $routeParams.reporte + "_GridReportes").dxDataGrid({
                            columns: datos.Lista_Columna,
                            summary: datos.summary
                        });
                        //console.log("Malo: ", datos.Lista_Columna);
                    } catch (e) { }
                }, error: function (error) {
                    LoadSwalBasic("error", "Error en el proceso de consulta", error.responseText, 'btn-danger', 'Aceptar');
                }
            });

            ADRDocumentos_CargarPlantillasReporte();
        }
    }

    function ADRDocumentos_CargarPlantillasReporte() {

        SrvPlantillasReportes.ObtenerPlantillaReportes(txt_hgi_ADRDocumentos_Reporte).then(function (result) {

            $("#" + $routeParams.reporte + "_Lista_Plantillas").dxLookup({
                placeholder: "Seleccione una plantilla",
                dataSource: new DevExpress.data.ArrayStore({
                    data: result,
                    key: "Plantilla"
                }),
                dropDownOptions: {
                    hideOnOutsideClick: true,
                    showTitle: true,
                },
                displayExpr: "Plantilla",
                valueExpr: "Plantilla",
                acceptCustomValue: false,
                searchEnabled: true,
                showClearButton: true,
                inputAttr: {
                    id: "" + $routeParams.reporte + "_SlbListaPlantillas",
                },
                onValueChanged: function (data) {

                    if (data.value != undefined && data.value != "") {

                        $('.plantilla_existe').show();
                        txt_hgi_ADRDocumentos_Plantilla = data.value;

                        try {
                            ADRDocumentos_ActivarAutoguardado();
                        } catch (e) {

                        }

                        $("#" + $routeParams.reporte + "_TituloReporte").dxTextBox({ value: txt_hgi_ADRDocumentos_Plantilla });

                        datos_item = data.component.option('selectedItem');

                        if (datos_item != null) {
                            CargarPlantillaADRDocumentos(datos_item);
                        }

                    } else {
                        $('.plantilla_existe').hide();
                    }
                }
            });

            ADRDocumentos_ActivarAutoguardado();
        });
    }

    function ADRDocumentos_ActivarAutoguardado() {
        if (txt_hgi_ADRDocumentos_Plantilla != undefined) {
            SrvPlantillasReportes.ConsultarCamposPlantilla(txt_hgi_ADRDocumentos_Reporte, txt_hgi_ADRDocumentos_Plantilla).then(function (filtros_columnas) {
                $('#wait').hide();
                sessionStorage.setItem('dx-widget-gallery-data-grid-storing', filtros_columnas);

                gridDatos = $("#" + $routeParams.reporte + "_GridReportes").dxDataGrid({

                    calculateSortValue: function (row) {
                        return row.HeadingSortValue;
                    },
                    dataSource: null,
                    filterRow: {
                        visible: true,
                        applyFilter: 'auto'
                    },
                    grouping: {
                        //autoExpandAll: !$('#ckkcontraerresultados" + $routeParams.reporte + "').dxCheckBox('instance').option('value')
                    },
                    stateStoring: {
                        savingTimeout: 10,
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
                        fileName: "Reporte de Documentos Administrativo",
                        id: "ADRDocumentos_BtnExportar",
                        allowExportSelectedData: false, texts: { exportAll: "Exportar a Excel" }
                    },
                    //searchPanel: {
                    //    visible: true,
                    //},
                    paging: {
                        pageSize: 20,
                    },
                    pager: {
                        showPageSizeSelector: true,
                        allowedPageSizes: [20, 50, 100],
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
                            locateInMenu: "auto",
                            widget: "dxCheckBox",
                            options: {
                                text: 'Contraer',
                                visible: true,
                                value: true,
                                onValueChanged: function (data) {
                                    $('#wait').show();
                                    gridDatos.option('grouping.autoExpandAll', !data.value);
                                    setTimeout(function () {
                                        $('#wait').hide();
                                    }, 2000)
                                },
                            }
                        },
                        {
                            location: "after",
                            widget: "dxTextBox",
                            locateInMenu: "auto",
                            options: {
                                mode: 'search',
                                placeholder: 'Buscar...',
                                onValueChanged: function (e) {
                                    gridDatos.searchByText(e.value);
                                }
                            }
                        })
                    },
                    //*************************************
                }).dxDataGrid('instance');
            });
        }
    }

    function CargarPlantillaADRDocumentos(datos_item) {

        try {
            var datos = JSON.parse(datos_item.StrPlantillaFiltros);
        } catch (e) {

        }

        $("#" + $routeParams.reporte + "_FilterBuilder").dxFilterBuilder('instance').option('value', datos);

        $("#" + $routeParams.reporte + "_GridReportes").dxDataGrid({ dataSource: '' });

        LimpiarConsultaADRDocumentos();

        gridDatos.clearSorting();
        gridDatos.clearGrouping();
        gridDatos.clearFilter();
        gridDatos.clearSelection();

    }

    $("#" + $routeParams.reporte + "_BtnGenerar").dxButton({
        stylingMode: "contained",
        text: "Generar",
        type: "success",
        width: 120,
        onClick: function (e) {
            sessionStorage.setItem('dx-widget-gallery-data-grid-storing', '{}');
            ADRDocumentos_GenerarReporte();
        }
    });

    function ADRDocumentos_GenerarReporte() {
        if (txt_hgi_ADRDocumentos_Reporte != undefined && txt_hgi_ADRDocumentos_Reporte != "") {
            const parametros = $("#" + $routeParams.reporte + "_FilterBuilder").dxFilterBuilder('instance').option('value');
            var tipo_fecha = txt_hgi_Tipo_Fecha_Reporte_Documentos;
            try {
                if (datos_item.IntTipoFiltro == 1 && tipo_fecha == "Periodo") {
                    tipo_fecha = 'AñoPeriodo';
                }
            } catch (e) {

            }
            generar_analytics('reporte', 'generar " + $routeParams.reporte + "');
            $('#wait').show();
            $.ajax({
                url: sessionStorage.getItem("RutaServicios") + '/api/Reportes/Consultar?parametros=' + parametros + '&tipo_fecha=' + tipo_fecha + '&fecha_desde=' + txt_hgi_Fecha_Desde_Reporte_DocumentosAdministrativo + '&fecha_hasta=' + txt_hgi_Fecha_Hasta_Reporte_DocumentosAdministrativo + "&reporte=" + txt_hgi_ADRDocumentos_Reporte, type: 'GET',
                headers:
				{
				    'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
				},
                success: function (datos) {

                    LimpiarConsultaADRDocumentos();

                    if (txt_hgi_ADRDocumentos_Plantilla != "" && txt_hgi_ADRDocumentos_Plantilla != undefined) {
                        //ADRDocumentos_CargarPlantillasReporte();
                        SrvPlantillasReportes.ConsultarCamposPlantilla(txt_hgi_ADRDocumentos_Reporte, txt_hgi_ADRDocumentos_Plantilla).then(function (filtros_columnas) {
                            $('#wait').hide();
                            ADRDocumentos_ConsultaDatos(datos, filtros_columnas);
                        });
                    } else {
                        $('#wait').hide();
                        ADRDocumentos_ConsultaDatos(datos, '');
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

    let isSorted = false;

    function restoreExpandedRowKeys(grid, expandedRowKeys) {
        expandedRowKeys.forEach(function (key) {
            grid.expandRow(key);
        });
    }

    function groupCellTemplate(element, info) {
        element.text(info.value);
    }

    function ADRDocumentos_ConsultaDatos(datos, filtros_columnas) {

        var expandedRowKeys = [];

        sessionStorage.setItem('dx-widget-gallery-data-grid-storing', filtros_columnas);

        gridDatos = $("#" + $routeParams.reporte + "_GridReportes").dxDataGrid({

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
                autoExpandAll: false,
            },
            groupPanel: {
                allowColumnDragging: true,
                visible: true
            },
            sorting: {
                mode: "multiple",
            },
            onContentReady: function (e) {
                var columns_storage;
                if (!isSorted && sessionStorage.getItem('dx-widget-gallery-data-grid-storing')) {

                    setTimeout(function () {
                        columns_storage = JSON.parse(sessionStorage.getItem('dx-widget-gallery-data-grid-storing')).columns;
                        const result = columns_storage.find(obj => obj.hasOwnProperty('sortOrder') && !obj.hasOwnProperty('groupIndex'));
                        if (result) {
                            $('#wait').show();

                            $("#" + $routeParams.reporte + "_GridReportes").dxDataGrid({
                                sortByGroupSummaryInfo: [{
                                    summaryItem: result.dataField,
                                    sortOrder: result.sortOrder
                                }]
                            });

                            isSorted = true;

                            setTimeout(function () {
                                restoreExpandedRowKeys(e.component, expandedRowKeys);
                            }, 100)

                            setTimeout(function () {
                                $('#wait').hide();
                            }, 2000)
                        }
                    }, 20)

                }
            },
            onOptionChanged: function (e) {
                if (e.fullName.includes('.sortOrder')) {
                    $('#wait').show();
                    let regex = /\[(\d+)\]/;
                    let match = regex.exec(e.fullName);
                    let i = match[1];
                    let columns = $("#" + $routeParams.reporte + "_GridReportes").dxDataGrid('instance').option('columns');
                    let columna = columns[i];


                    let expandedRowKeys = [];

                    var rows = gridDatos.getVisibleRows();

                    rows.forEach(function (item) {
                        if (item.rowType = "group" && item.isExpanded) {
                            expandedRowKeys.push(item.key);
                        }
                    });

                    $("#" + $routeParams.reporte + "_GridReportes").dxDataGrid({
                        sortByGroupSummaryInfo: [{
                            summaryItem: columna.name,
                            sortOrder: e.value
                        }]
                    });

                    setTimeout(function () {
                        restoreExpandedRowKeys(e.component, expandedRowKeys);
                    }, 100)


                    setTimeout(function () {
                        $('#wait').hide();
                    }, 2000)
                }
            },
            columnResizingMode: "widget",
            columnAutoWidth: true,
            rowAlternationEnabled: false,
            showRowLines: true,
            showColumnLines: true,
            showBorders: true,
            hoverStateEnabled: true,
            headerFilter: {
                visible: true
            },
            onRowPrepared: function (e) {
                if (e.rowType === "data" || e.rowType === "group") {
                    var clase = e.loadIndex % 2 === 0 ? "par" : "impar";
                    e.rowElement.addClass(clase);
                }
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
                fileName: "Reporte de Documentos Administrativo",
                id: "ADRDocumentos_BtnExportar",
                allowExportSelectedData: false, texts: { exportAll: "Exportar a Excel" }
            },
            //searchPanel: {
            //    visible: true,
            //},
            paging: {
                pageSize: 20,
            },
            pager: {
                showPageSizeSelector: true,
                allowedPageSizes: [20, 50, 100],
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
                    locateInMenu: "auto",
                    widget: "dxCheckBox",
                    options: {
                        text: 'Contraer',
                        visible: true,
                        value: true,
                        onValueChanged: function (data) {
                            $('#wait').show();
                            gridDatos.option('grouping.autoExpandAll', !data.value);
                            setTimeout(function () {
                                $('#wait').hide();
                            }, 2000)
                        },
                    }
                },
                {
                    location: "after",
                    widget: "dxTextBox",
                    locateInMenu: "auto",
                    options: {
                        mode: 'search',
                        placeholder: 'Buscar...',
                        onValueChanged: function (e) {
                            gridDatos.searchByText(e.value);
                        }
                    }
                }
                //{
                //    location: "after",
                //    widget: "dxButton",
                //    options: {
                //        text: 'Expandir',
                //        visible: true,
                //        onClick(e) {
                //            if (e.component.option('text') === 'Expandir') {
                //                gridDatos.option('grouping.autoExpandAll', true);
                //                e.component.option('text', 'Colapsar');
                //            } else {
                //                gridDatos.option('grouping.autoExpandAll', false);
                //                e.component.option('text', 'Expandir');
                //            }
                //        },
                //    }
                //},
                )
            },
            customizeColumns: function (columns) {
                columns.forEach(function (column) {
                    column.groupCellTemplate = groupCellTemplate;
                });
            },
            //columns: cargar_columnas
            //*************************************
        }).dxDataGrid('instance');
    }

    function ADRDocumentos_SendStorageRequest(reporte, plantilla_usuario, dataType, method, data) {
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
    function ADRDocumentos_ConsultarCamposPlantilla(reporte, plantilla_usuario, dataType, method, data) {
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

    function ADRDocumentos_ActualizarCamposPlantilla(reporte, plantilla_usuario, dataType, method, datos) {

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

