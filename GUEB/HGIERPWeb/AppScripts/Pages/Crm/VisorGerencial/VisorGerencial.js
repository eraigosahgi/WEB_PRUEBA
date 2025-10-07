
var dataPivotVisorGerencial;

var seleccion;
var indexSeleccionado = 0;
var IdSeleccionado;

var gridDatos;

var txt_hgi_Plantilla_Filtros;
var visor_guardar_cambios = true;
var visor_select_grafico;

var pivotGridChart;

app.controller('VisorGerencialController', function VisorGerencialController($scope, $rootScope, $location, SrvComboTabla, SrvReportes, SrvPlantillasReportes) {

    var lista_aplicativos = JSON.parse(sessionStorage.getItem('ListadoModulos'));

    var txt_hgi_Reporte_IdSeguridad = '';
    var txt_hgi_Reporte_IntTipo = '';
    var txt_hgi_Reporte_Modo_Cont = '';

    $('.plantilla_existe_visor').hide();

    var ResumenValidacion_CrearPlantilla = "ResumenValidacion_CrearPlantilla";
    $("ResumenValidacion_CrearPlantilla").dxValidationSummary(
        {
            validationGroup: ResumenValidacion_CrearPlantilla
        });

    var ResumenValidacion_CopiarPlantilla = "ResumenValidacion_CopiarPlantilla";
    $("ResumenValidacion_CopiarPlantilla").dxValidationSummary(
        {
            validationGroup: ResumenValidacion_CopiarPlantilla
        });

    $('#visor_tipos_grafico').hide();
    $("#row_tipos_grafico").css("display", "none");

    $("#reporte-columna-medio_visor").css("display", "none");
    $("#visor_RowAccordion").css("display", "none");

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
                $("#row_tipos_grafico").css("display", "flex");
                try {
                    $('#pivotgrid-chart').dxChart('instance').refresh();
                } catch (e) {

                }
            } else {
                $('#panel_char_visor').hide();
                $('#visor_tipos_grafico').hide();
                $("#row_tipos_grafico").css("display", "none");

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
    txt_hgi_Reporte_IdSeguridad = '';
    txt_hgi_Reporte_IntTipo = '';
    txt_hgi_Reporte_Modo_Cont = '';
    var txt_hgi_Titulo_Reporte;
    var Ingresar, Editar, Eliminar, titulo_Reporte_defecto;
    var txt_hgi_Tipo_Fecha_Reporte_Documentos = "Periodo";
    var txt_hgi_Expresado_En = "Pesos";
    var combotablaGenerico;

    $('#Visor_Gerencial_Lista_Aplicativos').dxSelectBox({
        label: "Aplicativo",
        placeholder: "Seleccione el Aplicativo",
        dataSource: JSON.parse(sessionStorage.getItem('ListadoModulos')),
        displayExpr: "AplicacionDescripcion",
        valueExpr: "AplicacionCodigo",
        fieldTemplate: function (data, container) {
            const result = $(`<div class='custom-item'><div class='app-info' style='border: none !important; padding-top: 2px;'></div></div>`);
            result.find('.app-info').dxTextBox({
                placeholder: "Seleccione el Aplicativo",
                value: data ? (data.AplicacionCodigo + ' - ' + data.AplicacionDescripcion) : '',
                readOnly: true,
            });
            container.append(result);
        },
        itemTemplate: function (datos) {
            return `<div class='custom-item'>${datos.AplicacionCodigo} - ${datos.AplicacionDescripcion}</div>`;
        },
        onValueChanged: function (data) {

            CargarListaGrupos(data.value)

            //$('#Visor_Gerencial_Lista_Grupo').dxSelectBox({
            //    placeholder: "Seleccione el Grupo",
            //    value: ""
            //});

            //$('#Visor_Gerencial_Lista_Subgrupo').dxSelectBox({
            //    placeholder: "Seleccione el Subgrupo",
            //    value: ""
            //});

            //$('#Visor_Gerencial_Lista_Reportes').dxSelectBox({
            //    placeholder: "Seleccione el Reporte",
            //    value: ""
            //});

            $('#Reportes_Lista_Plantillas').dxLookup({
                placeholder: "Seleccione una Plantilla",
                value: ""
            });
        }

    });

    //$('#Visor_Gerencial_Lista_Grupo').dxSelectBox({
    //    label: "Grupos",
    //    placeholder: "Seleccione el Grupo",
    //});

    //$('#Visor_Gerencial_Lista_Subgrupo').dxSelectBox({
    //    label: "Subgrupo",
    //    placeholder: "Seleccione el Subgrupo",
    //});

    //$('#Visor_Gerencial_Lista_Reportes').dxSelectBox({
    //    label: "Reportes",
    //    placeholder: "Seleccione el Reporte",
    //});

    $('#Reportes_Lista_Plantillas').dxLookup({
        label: "Plantillas",
        placeholder: "Seleccione una Plantilla",
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
    });

    // ** Incia copiar plantilla ** //
    CargarListaLookup("/api/Usuarios/ConsultarNew?valida_permiso=false", "ModalCopiarPlantilla_Usuario", "Usuarios", "StrIdUsuario", "StrNombre", 1);
    var ModalCopiarPlantilla_Usuario = $("#ModalCopiarPlantilla_Usuario").dxLookup({
        tabIndex: 1,
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (e) {
            // Obtener valor del campo
            txt_hgi_Reporte_Usuario = e.value;

            // Obtener index campo
            var index = $("#ModalCopiarPlantilla_Usuario").dxLookup("instance").option().tabIndex;

            // Validar campo vacío
            if (txt_hgi_Reporte_Usuario == '' || txt_hgi_Reporte_Usuario == null) {
                $("#ModalCopiarPlantilla_Usuario").dxLookup({}).dxValidator({
                    validationGroup: ResumenValidacion_CopiarPlantilla,
                    validationRules: [
                        {
                            type: 'required',
                            message: 'Usuario requerido(a)'
                        },
                    ]
                });

                // Enfocar Usuario
                ModalCopiarPlantilla_Usuario.focus();
            } else {
                // Enfocar botón Copiar		
                $("#BtnGuardarCopiaPlantillaFiltros").dxButton("instance").focus();
            }
        },
    }).dxValidator({
        validationGroup: ResumenValidacion_CopiarPlantilla,
        validationRules: [
            {
                type: 'required',
                message: 'Usuario requerido(a)'
            },
        ]
    }).dxLookup('instance');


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
        validationGroup: ResumenValidacion_CopiarPlantilla,
        onClick: function (e) {
            cerrarModal('modal_CopiaPlantillaFiltros');
            SrvPlantillasReportes.CopiarPlantilla(txt_hgi_Reporte_IdSeguridad, txt_hgi_Plantilla_Filtros, txt_hgi_Reporte_Usuario).then(function (result) {
                LoadSwalBasic('success', 'Notificación', "Plantilla copiada con éxito para el usuario " + txt_hgi_Reporte_Usuario, 'btn btn-success', 'Aceptar');
            });
        }
    });
    // ** Termina copiar plantilla ** //

    // ** Inicia crear plantilla ** //
    // Botón Crear plantilla
    $("#BtnCrearPlantillaReporte").dxButton({
        icon: "plus",
        hint: "Crear plantilla",
        visible: false,
        onClick: function (e) {
            abrirModal("ModalCrearPlantilla");
            $("#ModalCrearPlantilla_Nombre").dxTextBox({ value: '' }).dxValidator({ validationRules: [] })
            setTimeout(function () {
                $("#ModalCrearPlantilla_Nombre").dxTextBox("instance").focus()
            }, 200);
        }
    });

    // Nombre Plantilla
    var ModalCrearPlantilla_Nombre = $("#ModalCrearPlantilla_Nombre").dxTextBox({
        onValueChanged: function (e) {
            // Obtener valor del campo
            txt_hgi_Plantilla_Filtros = e.value;

            // Obtener index campo
            var index = $("#ModalCrearPlantilla_Nombre").dxTextBox("instance").option().tabIndex;

            // Validar campo vacío
            if (txt_hgi_Plantilla_Filtros == '' || txt_hgi_Plantilla_Filtros == null) {
                $("#ModalCrearPlantilla_Nombre").dxTextBox({}).dxValidator({
                    validationGroup: ResumenValidacion_CrearPlantilla,
                    validationRules: [
                        {
                            type: 'required',
                            message: 'Nombre requerido(a)'
                        },
                    ]
                });
                ModalCrearPlantilla_Nombre.focus();
            } else {
                // Enfocar botón Copiar		
                BtnGuardarCrearPlantilla.focus();
            }
        },
    }).dxValidator({
        validationGroup: ResumenValidacion_CrearPlantilla,
        validationRules: [
            {
                type: 'required',
                message: 'Nombre requerido(a)'
            },
        ]
    }).dxTextBox('instance');

    // Botón Crear del modal crear plantilla
    var BtnGuardarCrearPlantilla = $("#BtnGuardarCrearPlantilla").dxButton({
        icon: "save",
        text: "Crear",
        type: "default",
        validationGroup: ResumenValidacion_CrearPlantilla,
        onClick: function (e) {

            $("#ModalCrearPlantilla_Nombre").dxTextBox({}).dxValidator({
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
                    filtros = JSON.stringify($("#filterBuilder").dxFilterBuilder('instance').option('value'));
                } catch (e) { }

                var nombre_plantilla = $("#ModalCrearPlantilla_Nombre").dxTextBox('instance').option('value');

                var plantilla_usuario =
                {
                    Aplicacion: 100,
                    StrIdReporte: txt_hgi_Reporte_Documentos,
                    StrPlantilla: nombre_plantilla,
                    StrPlantillaFiltros: filtros,
                    StrPlantillaCamposVisor: '',
                    IntModoCo: txt_hgi_Reporte_Modo_Cont
                };

                SrvPlantillasReportes.Guardar(plantilla_usuario).then(function (result) {

                    sendStorageRequest(txt_hgi_Reporte_Documentos, txt_hgi_Plantilla_Filtros, "text", "PUT", sessionStorage.getItem('dx-widget-gallery-pivotgrid-storing'));

                    CargarPlantillasReporte(nombre_plantilla);



                    // Cerrar modal crear plantilla
                    cerrarModal('ModalCrearPlantilla');


                    //$('#wait').show();

                    //setTimeout(function () {
                    //    $('#wait').hide();
                    //}, 300);

                });

            } else {
                // Enfocar campo Usuario
                ModalCrearPlantilla_Nombre.focus();
            }
        }
    }).dxButton('instance');

    // Botón Cancelar del modal crear plantilla
    $("#cerrarModalCrearPlantilla").dxButton({
        icon: "close",
        type: "normal",
        onClick: function (e) {
            cerrarModal('ModalCrearPlantilla');
        }
    });

    $("#BtnCancelarCrearPlantilla").dxButton({
        icon: "close",
        text: "Cerrar",
        type: "normal",
        onClick: function (e) {
            cerrarModal('ModalCrearPlantilla');
        }
    });
    // ** Termina crear plantilla ** //

    $("#txtReporteTitulo").dxTextBox({
        value: "",
        showClearButton: true,
        placeholder: "Nombre para guardar la plantilla",
        onValueChanged: function (data) {
            txt_hgi_Titulo_Reporte = data.value;
        }
    });

    //Consultar lista de Grupos
    //function CargarListaGrupos(aplicativo) {
    //    SrvReportes.ObtenerGrupos(aplicativo).then(function (result) {
    //        $('#Visor_Gerencial_Lista_Grupo').dxSelectBox({
    //            placeholder: "Seleccione el Grupo",
    //            dataSource: new DevExpress.data.ArrayStore({
    //                data: result,
    //                key: "IdOpcion"
    //            }),
    //            displayExpr: "Descripcion",
    //            valueExpr: "IdOpcion",
    //            fieldTemplate: function (data, container) {
    //                const result = $(`<div class='custom-item'><div class='app-info' style='border: none !important; padding-top: 2px;'></div></div>`);
    //                result.find('.app-info').dxTextBox({
    //                    placeholder: "Seleccione el Grupo",
    //                    value: data ? (data.IdOpcion + ' - ' + data.Descripcion) : '',
    //                    readOnly: true,
    //                });
    //                container.append(result);
    //            },
    //            itemTemplate: function (datos) {
    //                return `<div class='custom-item'>${datos.IdOpcion} - ${datos.Descripcion}</div>`;
    //            },
    //            onValueChanged: function (data) {
    //                CargarListaSubgrupos(data.value)
    //                $('#Visor_Gerencial_Lista_Subgrupo').dxSelectBox({
    //                    placeholder: "Seleccione el Subgrupo",
    //                    value: ""
    //                });
    //                $('#Visor_Gerencial_Lista_Reportes').dxSelectBox({
    //                    placeholder: "Seleccione el Reporte",
    //                    value: ""
    //                });
    //                $('#Reportes_Lista_Plantillas').dxLookup({
    //                    placeholder: "Seleccione una Plantilla",
    //                    value: ""
    //                });
    //            }
    //        })
    //    });
    //}

    //Consultar lista de Subgrupos
    //function CargarListaSubgrupos(grupo) {
    //    SrvReportes.ObtenerSubgrupos(grupo).then(function (result) {
    //        $('#Visor_Gerencial_Lista_Subgrupo').dxSelectBox({
    //            placeholder: "Seleccione el Subgrupo",
    //            dataSource: new DevExpress.data.ArrayStore({
    //                data: result,
    //                key: "IdOpcion"
    //            }),
    //            displayExpr: "Descripcion",
    //            valueExpr: "IdOpcion",
    //            fieldTemplate: function (data, container) {
    //                const result = $(`<div class='custom-item'><div class='app-info' style='border: none !important; padding-top: 2px;'></div></div>`);
    //                result.find('.app-info').dxTextBox({
    //                    placeholder: "Seleccione el Subgrupo",
    //                    value: data ? (data.IdOpcion + ' - ' + data.Descripcion) : '',
    //                    readOnly: true,
    //                });
    //                container.append(result);
    //            },
    //            itemTemplate: function (datos) {
    //                return `<div class='custom-item'>${datos.IdOpcion} - ${datos.Descripcion}</div>`;
    //            },
    //            onValueChanged: function (data) {
    //                CargarListaReporte(data.value)
    //                $('#Visor_Gerencial_Lista_Reportes').dxSelectBox({
    //                    placeholder: "Seleccione el Reporte",
    //                    value: ""
    //                });
    //                $('#Reportes_Lista_Plantillas').dxLookup({
    //                    placeholder: "Seleccione una Plantilla",
    //                    value: ""
    //                });
    //            }
    //        })
    //    });
    //}

    //Consultar lista de Reportes a los que tiene permiso	
    //function CargarListaReporte(subgrupo) {
    //    SrvReportes.ObtenerReportesXSubGrupo(subgrupo).then(function (result) {
    //        $('#Visor_Gerencial_Lista_Reportes').dxSelectBox({
    //            placeholder: "Seleccione el Reporte",
    //            dataSource: new DevExpress.data.ArrayStore({
    //                data: result.Datos,
    //                key: "StrIdReporte"
    //            }),
    //            displayExpr: "StrDescripcion",
    //            valueExpr: "StrIdReporte",
    //            onValueChanged: function (data) {
    //                sessionStorage.setItem('dx-widget-gallery-pivotgrid-storing', '{"fields":[],"columnExpandedPaths":[],"rowExpandedPaths":[]}');
    //                txt_hgi_Reporte_Documentos = data.value;
    //                txt_hgi_Plantilla_Filtros = null;
    //                var datos_item = data.component.option('selectedItem');
    //                if (datos_item) {
    //                    titulo_Reporte_defecto = datos_item.StrDescripcion;
    //                    $("#reporte-columna-medio_visor").css("display", "block");
    //                    $("#visor_RowAccordion").css("display", "block");
    //                    $("#dataPivotVisorGerencial").css("display", "block");
    //                    if ($('#show-data-chart').dxCheckBox("instance").option().value) {
    //                        consultadatos("");
    //                        $("#row_tipos_grafico").css("display", "flex");
    //                        setTimeout(function () {
    //                            $("#panel_char_visor").css("display", "block");
    //                        }, 200);
    //                    } else {
    //                        $("#row_tipos_grafico").css("display", "none");
    //                        $("#panel_char_visor").css("display", "none");
    //                    }
    //                    $("#Reportes_Lista_Plantillas").dxLookup({
    //                        value: '',
    //                        placeholder: "Seleccione una Plantilla",
    //                        dropDownOptions: {
    //                            hideOnOutsideClick: true,
    //                            showTitle: true,
    //                            titleTemplate: function (container, options) {
    //                                $("<div class='dx-toolbar-items-container' style='display:flex;justify-content: space-between; height: 28px'>")
    //                                .append(
    //                                    $("<p style='font-size:18px; padding-top: 2px;'>Plantillas</p>")
    //                                )
    //                                .append(
    //                                    $("<a style='display: inline-block; text-decoration: none; margin: 2px 0px 0px 2px;'></a>").dxButton({
    //                                        icon: "plus",
    //                                        elementAttr: { id: "CrearPlantillaInterno" },
    //                                        //type: "success",
    //                                        hint: 'Crear Plantilla',
    //                                        onClick: function () {
    //                                            $("#Reportes_Lista_Plantillas").dxLookup("instance").close();
    //                                            abrirModal("ModalCrearPlantilla");
    //                                            $("#ModalCrearPlantilla_Nombre").dxTextBox({ value: '' }).dxValidator({ validationRules: [] })
    //                                            setTimeout(function () {
    //                                                $("#ModalCrearPlantilla_Nombre").dxTextBox("instance").focus()
    //                                            }, 200);
    //                                        }
    //                                    })
    //                                )
    //                                .appendTo(container);
    //                            }
    //                        }
    //                    });
    //                    //Filtros por Fecha
    //                    if (datos_item.IntTipoFiltro == 0) {
    //                        var data_fechas = ["Periodo", "Rango", "Fecha"];
    //                        $("#RBFechas").dxRadioGroup({
    //                            items: data_fechas,
    //                            value: data_fechas[0],
    //                            layout: "horizontal",
    //                            onValueChanged: function (data) {
    //                                $('#Visor_Gerencial_PnlFiltroFechas').show();
    //                                $('#Visor_Gerencial_PnlFiltroPeriodos').hide();
    //                                txt_hgi_Tipo_Fecha_Reporte_Documentos = data.value;
    //                                if (data.value == "Periodo") {
    //                                    $("#Reportes_FechaDesde").dxDateBox({ visible: false });
    //                                    $("#Reportes_FechaHasta").dxDateBox({ visible: false });
    //                                }
    //                                if (data.value == "Rango") {
    //                                    $("#Reportes_FechaDesde").dxDateBox({ visible: true });
    //                                    $("#Reportes_FechaHasta").dxDateBox({ visible: true });
    //                                }
    //                                if (data.value == "Fecha") {
    //                                    $("#Reportes_FechaDesde").dxDateBox({ visible: true });
    //                                    $("#Reportes_FechaHasta").dxDateBox({ visible: false });
    //                                }
    //                            }
    //                        });
    //                    }
    //                    //Filtros por Periodos
    //                    if (datos_item.IntTipoFiltro == 1) {
    //                        $.ajax({
    //                            url: sessionStorage.getItem("RutaServicios") + 'api/CalendarioAdmin/ConsultarAnyo?valida_permiso=false', type: 'GET',
    //                            headers:
    //                            {
    //                                'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
    //                            },
    //                            success: function (datos) {
    //                                datos.sort((a, b) => b.Codigo - a.Codigo);
    //                                txt_hgi_Fecha_Desde_Reporte_Documentos = new Date('01-01-' + datos[0].Codigo).toDateString();
    //                                txt_hgi_Fecha_Hasta_Reporte_Documentos = new Date('01-01-' + datos[0].Codigo).toDateString();
    //                                $('#Reportes_AnioDesde').dxLookup({
    //                                    items: datos,
    //                                    displayExpr: 'Descripcion',
    //                                    valueExpr: 'Codigo',
    //                                    value: datos[0].Codigo,
    //                                    onValueChanged: function (data) {
    //                                        if (data.value == "" || data.value == null) {
    //                                            txt_hgi_Fecha_Desde_Reporte_Documentos = null;
    //                                        } else {
    //                                            txt_hgi_Fecha_Desde_Reporte_Documentos = new Date('01-01-' + data.value).toDateString();
    //                                        }
    //                                    }
    //                                });
    //                                $('#Reportes_AnioHasta').dxLookup({
    //                                    items: datos,
    //                                    displayExpr: 'Descripcion',
    //                                    valueExpr: 'Codigo',
    //                                    value: datos[0].Codigo,
    //                                    onValueChanged: function (data) {
    //                                        if (data.value == "" || data.value == null) {
    //                                            txt_hgi_Fecha_Hasta_Reporte_Documentos = null;
    //                                        } else {
    //                                            txt_hgi_Fecha_Hasta_Reporte_Documentos = new Date('01-01-' + data.value).toDateString();
    //                                        }
    //                                    }
    //                                });
    //                            }, error: function (error) {
    //                                LoadSwalBasic("error", "Error en el proceso de consulta", error.responseText, 'btn-danger', 'Aceptar');
    //                            }
    //                        });
    //                        var data_fechas = ["Periodo", "Rango", "Año"];
    //                        $("#RBFechas").dxRadioGroup({
    //                            items: data_fechas,
    //                            value: data_fechas[0],
    //                            layout: "horizontal",
    //                            onValueChanged: function (data) {
    //                                $('#Visor_Gerencial_PnlFiltroFechas').hide();
    //                                $('#Visor_Gerencial_PnlFiltroPeriodos').show();
    //                                txt_hgi_Tipo_Fecha_Reporte_Documentos = data.value;
    //                                if (data.value == "Periodo") {
    //                                    $("#Reportes_AnioDesde").dxLookup({ visible: false });
    //                                    $("#Reportes_AnioHasta").dxLookup({ visible: false });
    //                                }
    //                                if (data.value == "Rango") {
    //                                    $("#Reportes_AnioDesde").dxLookup({ visible: true });
    //                                    $("#Reportes_AnioHasta").dxLookup({ visible: true });
    //                                }
    //                                if (data.value == "Año") {
    //                                    $("#Reportes_AnioDesde").dxLookup({ visible: true });
    //                                    $("#Reportes_AnioHasta").dxLookup({ visible: false });
    //                                }
    //                            }
    //                        });
    //                    }
    //                    //*******************
    //                    Evento_Visor_Gerencial_Lista_Reportes();
    //                    //*******************
    //                } else {
    //                    $("#reporte-columna-medio_visor").css("display", "none");
    //                    $("#visor_RowAccordion").css("display", "none");
    //                    LimpiarConsultaVisorGerencial();
    //                    $("#dataPivotVisorGerencial").css("display", "none");
    //                    $("#row_tipos_grafico").css("display", "none");
    //                    $("#Reportes_Lista_Plantillas").dxLookup({
    //                        dropDownOptions: {
    //                            hideOnOutsideClick: true,
    //                            showTitle: true,
    //                            titleTemplate: function (container, options) {
    //                                $("<div class='dx-toolbar-items-container' style='display:flex;justify-content: space-between; height: 28px'>")
    //                                .append(
    //                                    $("<p style='font-size:18px; padding-top: 2px;'>Plantillas</p>")
    //                                )
    //                                .appendTo(container);
    //                            }
    //                        }
    //                    });
    //                }
    //            }
    //        })
    //    });
    //}

    //dataPivotVisorGerencial.option({ disabled: true });
    $("#BtnGuardarPlantillaReporte").dxButton({
        icon: "save",
        hint: "Actualizar Plantilla",
        visible: false,
        onClick: function (e) {
            if (!txt_hgi_Reporte_Documentos) {
                LoadSwalBasic('error', 'Notificación', "Debe seleccionar un Reporte para guardar la plantilla.", 'btn btn-danger', 'Aceptar');
            }
            //else if (!txt_hgi_Plantilla_Filtros) {
            //    LoadSwalConfirm('error', 'Notificación', 'Debe seleccionar o digitar el nombre de plantilla para continuar.', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $('#SlbListaPlantillas').focus(), '');
            //    //LoadSwalBasic('error', 'Notificación', "Debe seleccionar o digitar el nombre de plantilla para continuar.", 'btn btn-danger', 'Aceptar');
            //}
            else {

                var filstros = "";

                try {
                    filstros = JSON.stringify($('#filterBuilder').dxFilterBuilder('instance').option('value'));
                } catch (e) {

                }

                var plantilla_usuario =
                {
                    Aplicacion: 100,
                    StrIdReporte: txt_hgi_Reporte_Documentos,
                    StrPlantilla: txt_hgi_Plantilla_Filtros,
                    StrPlantillaFiltros: filstros,
                    StrPlantillaCamposVisor: '',
                    IntTipo: txt_hgi_Reporte_IntTipo,
                    IdSeguridad: txt_hgi_Reporte_IdSeguridad,
                    IntModoCo: txt_hgi_Reporte_Modo_Cont
                };

                //Guarda la plantilla en base de datos
                SrvPlantillasReportes.Guardar(plantilla_usuario).then(function (result) {
                    $('#wait').show();
                    //Guarda la configuracion del pivot en base de datos, asociado a la plantilla
                    sendStorageRequest(txt_hgi_Reporte_IdSeguridad, txt_hgi_Plantilla_Filtros, txt_hgi_Reporte_IntTipo, "text", "PUT", sessionStorage.getItem('dx-widget-gallery-pivotgrid-storing'));
                    //Recarga las plantillas
                    CargarPlantillasReporte(txt_hgi_Plantilla_Filtros);

                    //$('#Reportes_Lista_Plantillas').dxLookup({ value: txt_hgi_Plantilla_Filtros });

                    //$('#Reportes_BtnGenerar').click();
                    $('#wait').hide();
                });
            }
        }
    });
    $("#BtnEliminarPlantillaReporte").dxButton({
        icon: "clear",
        hint: "Eliminar Plantilla",
        visible: false,
        onClick: function (e) {
            if (!txt_hgi_Reporte_Documentos)
                LoadSwalBasic('error', 'Notificación', "Debe seleccionar un Reporte para eliminar la plantilla.", 'btn btn-danger', 'Aceptar');
            else if (!txt_hgi_Plantilla_Filtros)
                LoadSwalBasic('error', 'Notificación', "Debe seleccionar una plantilla para continuar.", 'btn btn-danger', 'Aceptar');
            else {
                sessionStorage.setItem('dx-widget-gallery-pivotgrid-storing', '{"fields":[],"columnExpandedPaths":[],"rowExpandedPaths":[]}');

                SrvPlantillasReportes.Eliminar(txt_hgi_Reporte_IdSeguridad, txt_hgi_Plantilla_Filtros).then(function (result) {
                    CargarPlantillasReporte();

                    $('#Reportes_Lista_Plantillas').dxLookup({ value: '' });
                });
            }
        }
    });
    $("#BtnCopiarPlantillaReporte").dxButton({
        icon: "copy",
        visible: false,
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
    //$("#BtnCargarPlantillaDefectoReporte").dxButton({
    //    icon: "refresh",
    //    hint: "Cargar Plantilla Defecto",
    //    onClick: function (e) {
    //        if (!txt_hgi_Reporte_Documentos)
    //            LoadSwalBasic('error', 'Notificación', "Debe seleccionar un Reporte para copiar la plantilla.", 'btn btn-danger', 'Aceptar');
    //        else {
    //            Evento_Visor_Gerencial_Lista_Reportes();
    //        }
    //    }
    //});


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

    $('#Reportes_BtnAccordion').dxAccordion({
        items: ["Filtros de Búsqueda"],
        animationDuration: 300,
        collapsible: true,
        multiple: false,
        //selectedIndex: -1,
        itemTemplate: $("#filterBuilder").dxFilterBuilder({})
    });




    // ===== helpers =====
    function isDateField(f) {
        // usa dataType si viene; si no, heurística por nombre
        return f?.dataType === "date" || f?.dataType === "datetime" || /fecha|date/i.test(f?.dataField || "");
    }

    function patchDateFields(fields) {
        return (fields || []).map(f => {
            if (!isDateField(f)) return f;
            return {
                ...f,
                dataType: "date",
                format: "dd/MM/yyyy",
                editorType: "dxDateBox",
                editorOptions: {
                    ...(f.editorOptions || {}),
                    type: "date",
                    displayFormat: "dd/MM/yyyy",
                    dateSerializationFormat: "yyyy-MM-dd" // <<< sin hora
                },
                // (opcional) restringe operadores si quieres
                // filterOperations: ["=", "<", ">", "<=", ">=", "between"]
            };
        });
    }

    function toDateOnly(v) {
        if (v == null) return v;
        if (v instanceof Date) return new Date(v.getFullYear(), v.getMonth(), v.getDate());
        if (typeof v === "string") {
            // "2025-09-01..." -> Date(YYYY,MM,DD) local
            const m = v.match(/^(\d{4})-(\d{2})-(\d{2})/);
            if (m) return new Date(+m[1], +m[2] - 1, +m[3]);
            const d = new Date(v);
            if (!isNaN(d)) return new Date(d.getFullYear(), d.getMonth(), d.getDate());
        }
        return v;
    }

    function normalizeFilterDates(expr, fields) {
        const byName = Object.fromEntries((fields || []).map(f => [f.dataField, f]));
        const walk = (node) => {
            if (!Array.isArray(node)) return node;
            // ["Campo","op",valor]  ó  ["and", [...], [...]]
            if (node.length === 3 && typeof node[0] === "string" && isDateField(byName[node[0]])) {
                const val = Array.isArray(node[2]) ? node[2].map(toDateOnly) : toDateOnly(node[2]);
                return [node[0], node[1], val];
            }
            return node.map(walk);
        };
        return walk(expr);
    }






    function Evento_Visor_Gerencial_Lista_Reportes(datos_item) {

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

                    datos.forEach(c => {
                        if (c.lookup) {
                            c.lookup = procesarLookup(c.lookup);
                        }
                    });


                    DevExpress.localization.locale('es');

                    datos = patchDateFields(datos);

                    $("#filterBuilder").dxFilterBuilder({
                        fields: datos,
                        groupOperationDescriptions: {
                            and: "Donde"
                        },
                        filterOperationDescriptions: {
                            equal: "=",
                        },
                        editorOptions: {
                            type: "date",             // calendario de solo fecha
                            displayFormat: "dd/MM/yyyy",
                            dateSerializationFormat: "yyyy-MM-dd" // sin hora
                        },
                        onInitialized: function (e) {
                            $('#Reportes_BtnAccordion').dxAccordion({
                                selectedIndex: -1,
                            });
                            const v = e.component.option("value");
                            if (v) e.component.option("value", normalizeFilterDates(v, fields));
                        },
                        onValueChanged(e) {
                            const n = normalizeFilterDates(e.value, fields);
                            // re-asigna sólo si cambió algo (evita loops)
                            if (JSON.stringify(n) !== JSON.stringify(e.value)) {
                                e.component.option("value", n);
                            }
                        },
                        maxGroupLevel: 0,
                        groupOperations: ['and'],
                    });

                    if (datos_item != null) {
                        try {
                            var datos = JSON.parse(datos_item.StrPlantillaFiltros);
                        } catch (e) {

                        }

                        $("#filterBuilder").dxFilterBuilder('instance').option('value', datos);
                    }

                }, error: function (error) {
                    LoadSwalBasic("error", "Error en el proceso de consulta", error);
                }
            });


            //Consultar los campos del reporte
            //Consultar Los filtros
            $.ajax({
                url: sessionStorage.getItem("RutaServicios") + '/api/ReportesCampos/ObtenerCamposdelReporte?reporte=' + txt_hgi_Reporte_Documentos + '&muestra_campos=true', type: 'GET',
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

            //CargarPlantillasReporte();
        }
    }


    function procesarLookup(lookup) {
        if (lookup?.isDynamicLookup) {
            const resultado = {
                dataSource: {
                    store: DevExpress.data.AspNet.createStore({
                        key: lookup.key,
                        loadUrl: sessionStorage.getItem("RutaServicios") + lookup.loadUrl,
                        loadParams: {
                            select: `['${lookup.selectFields.join("','")}']`
                        },
                        onBeforeSend: function (method, ajaxOptions) {
                            ajaxOptions.headers = {
                                "Authorization": "Bearer " + sessionStorage.getItem("Token")
                            };
                        },
                        paginate: true,
                        requireTotalCount: true
                    }),
                    paginate: true,
                    pageSize: 20,
                    sort: [{ selector: lookup.selectFields[1], desc: false }]
                },
                pageLoadMode: "scrollBottom", // scroll infinito
                valueExpr: lookup.valueExpr,
                displayExpr: lookup.displayExpr,
                searchEnabled: true,
                minSearchLength: 2,
                showDataBeforeSearch: false,
                searchExpr: [lookup.selectFields[0], lookup.selectFields[1]],

                // Templates con cierre de contexto (closure)
                fieldTemplate: (function (lookup) {
                    return function (selectedItem) {
                        try {
                            if (!selectedItem) return "";
                            return `${selectedItem[lookup.selectFields[0]]} - ${selectedItem[lookup.selectFields[1]]}`;
                        } catch (e) {
                            return "";
                        }
                    };
                })(lookup),

                itemTemplate: (function (lookup) {
                    return function (itemData) {
                        try {
                            if (!itemData) return "";
                            return `${itemData[lookup.selectFields[0]]} - ${itemData[lookup.selectFields[1]]}`;
                        } catch (e) {
                            return "";
                        }
                    };
                })(lookup)
            };

            return resultado;
        } else if (lookup.dataSource) {
            return {
                dataSource: lookup.dataSource,
                valueExpr: lookup.valueExpr,
                displayExpr: lookup.displayExpr
            };
        }
    }



    function CargarPlantillasReporte(plantilla) {
        SrvPlantillasReportes.ObtenerPlantillaVisor('100').then(function (result) {

            var datos = result.Datos;

            var custom_result = datos.map(item => {
                if (item.IntTipo === 99) {
                    item.groupName = "1. SISTEMA";
                } else if (item.IntTipo === 1) {
                    item.groupName = "2. COMPARTIDOS";
                } else {
                    item.groupName = "3. MIS REPORTES";
                }
                return item;
            });

            $('#Reportes_Lista_Plantillas').dxLookup({
                placeholder: "Seleccione una Plantilla",
                dataSource: new DevExpress.data.DataSource({
                    store: new DevExpress.data.ArrayStore({
                        data: custom_result,
                        key: 'Plantilla'
                    }),
                    group: {
                        selector: 'groupName',
                    },
                    sort: { // Ordenar por 'groupName' en orden descendente
                        selector: 'groupName',
                        desc: true // `true` para descendente, `false` para ascendente
                    },
                }),
                grouped: true,
                displayExpr: "Plantilla",
                valueExpr: "Plantilla",
                acceptCustomValue: false,
                searchEnabled: true,
                showClearButton: true,
                inputAttr: {
                    id: "SlbListaPlantillas",
                },
                dropDownOptions: {
                    hideOnOutsideClick: true,
                    showTitle: true,
                },
                //onValueChanged: function (data) {
                //    if (data.value != undefined && data.value != "" && data.value != null) {
                //        $('.plantilla_existe_visor').show();
                //        txt_hgi_Plantilla_Filtros = data.value;
                //        try {
                //            ActivarAutoguardado();
                //        } catch (e) {
                //        }
                //        $("#txtReporteTitulo").dxTextBox({ value: txt_hgi_Plantilla_Filtros });
                //        datos_item = data.component.option('selectedItem');
                //        if (datos_item != null) {
                //            CargarPlantillaReportes(datos_item);
                //        }
                //    } else {                        
                //        $('.plantilla_existe_visor').hide();                        
                //    }
                //}
                onValueChanged: function (data) {
                    txt_hgi_Plantilla_Filtros = data.value;
                    LimpiarConsultaVisorGerencial();
                    //txt_hgi_Reporte_Documentos = "";
                    var selectedItem = data.component.option('dataSource').store().byKey(data.value);
                    $("#BtnCrearPlantillaReporte").dxButton({ visible: false });
                    $("#BtnGuardarPlantillaReporte").dxButton({ visible: false });
                    $("#BtnEliminarPlantillaReporte").dxButton({ visible: false });
                    $("#BtnCopiarPlantillaReporte").dxButton({ visible: false });


                    selectedItem.then(function (item) {
                        if (data.value != undefined && data.value != "") {

                            datos_item = data.component.option('selectedItem');

                            //variablesDinamicas['txt_hgi_' + reporteKey + '_Tipo_Reporte'] = datos_item.IntTipo;
                            //variablesDinamicas['txt_hgi_' + reporteKey + '_IdSeguridad'] = datos_item.IdSeguridad;

                            $("#BtnCrearPlantillaReporte").dxButton({ visible: true });

                            if (item.IntTipo == 99 || item.IntTipo == 1) {
                                $("#BtnCopiarPlantillaReporte").dxButton({ visible: false });

                                var datos_empresa = JSON.parse(sessionStorage.getItem("DatosUsuario"));

                                try {
                                    if (item.IntTipo == 99 && datos_empresa[0].StrIdUsuario == 'jbedoya') {
                                        $("#BtnEliminarPlantillaReporte").dxButton({ visible: false });
                                        $("#BtnGuardarPlantillaReporte").dxButton({ visible: true });
                                    } else {
                                    }
                                } catch (e) {
                                    console.log(e);
                                }
                            } else {
                                $("#BtnGuardarPlantillaReporte").dxButton({ visible: true });
                                $("#BtnEliminarPlantillaReporte").dxButton({ visible: true });
                                $("#BtnCopiarPlantillaReporte").dxButton({ visible: true });
                                $('.plantilla_existe').show();
                            }

                            txt_hgi_Reporte_Documentos = item.StrIdReporte;
                            txt_hgi_Reporte_IdSeguridad = item.IdSeguridad;
                            txt_hgi_Reporte_IntTipo = item.IntTipo;
                            txt_hgi_Reporte_Modo_Cont = item.IntModoCo;

                            try {
                                ActivarAutoguardado();

                            } catch (e) {

                            }

                            //$("#ModalCrearPlantilla_Nombre").dxTextBox({ value: variablesDinamicas['txt_hgi_' + reporteKey + '_Plantilla'] });

                            datos_item = data.component.option('selectedItem');

                            if (datos_item != null) {
                                //ObtenerDatosReporte(datos_item);
                                Evento_Visor_Gerencial_Lista_Reportes(datos_item);
                            }


                            //***********************************************************************************************************************************************
                            ObtenerDatosReporte(datos_item);
                            //***********************************************************************************************************************************************
                            // CargarPlantillaReportes(datos_item); 




                        } else {
                            $('.plantilla_existe').hide();
                            $("#BtnCrearPlantillaReporte").dxButton({ visible: false });
                        }


                    });


                },
            });
            ActivarAutoguardado();

            if (plantilla != undefined && plantilla != "") {
                $("#Reportes_Lista_Plantillas").dxLookup({ value: plantilla });
            }
        });
    }

    //*****************************************
    ObtenerDatosReporte = function (datos_item) {
        txt_hgi_Reporte_Documentos = datos_item.StrIdReporte;
        SrvReportes.ObtenerOrigen(datos_item.StrIdReporte).then(function (result) {

            //ActivarAutoguardado();

            ///Evento_Visor_Gerencial_Lista_Reportes(datos_item);

            $('.plantilla_existe').show();
            if (!result.Ingresar) {
                //Si no tiene permisos para crear, tampoco puede editar, o eliminar ningun reporte, ya que segun esto,
                //Tiene permisos a mirar las del sistema o las copartidas, dependiendo de la edición
                //$('.plantilla_existe').hide();
                $("#BtnCrearPlantillaReporte").dxButton({ visible: false });
            } else {
                $("#BtnCrearPlantillaReporte").dxButton({ visible: true });
            }
            // if (result.Datos.length > 0) {

            $("#reporte-columna-medio_visor").css("display", "block");
            $("#visor_RowAccordion").css("display", "block");


            Ingresar = result.Ingresar;
            Editar = result.Editar;
            Eliminar = result.Eliminar;
            titulo_Reporte_defecto = result.Datos.StrDescripcion;

            //Filtros por Fecha
            if (result.Datos.IntTipoFiltro == 0) {
                $("#reporte-columna-medio_visor").css("display", "block");
                var data_fechas = ["Periodo", "Rango", "Fecha"];
                $("#RBFechas").dxRadioGroup({
                    items: data_fechas,
                    value: data_fechas[0],
                    layout: "horizontal",
                    onValueChanged: function (data) {
                        $("#Visor_Gerencial_PnlFiltroFechas").show();
                        $("#Visor_Gerencial_PnlFiltroPeriodos").hide();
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
            if (result.Datos.IntTipoFiltro == 1) {
                $("#reporte-columna-medio_visor").css("display", "block");
                $.ajax({
                    url: sessionStorage.getItem("RutaServicios") + 'api/CalendarioAdmin/ConsultarAnyo?valida_permiso=false', type: 'GET',
                    headers:
                    {
                        'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                    },
                    success: function (datos) {

                        datos = datos.sort((a, b) => b.Codigo - a.Codigo);

                        let year = datos[0].Codigo;
                        let dateStr = `${year}-01-02T00:00:00Z`;
                        let date = new Date(dateStr).toDateString();

                        txt_hgi_Fecha_Desde_Reporte_Documentos = date;
                        txt_hgi_Fecha_Hasta_Reporte_Documentos = date;

                        $("#Reportes_AnioDesde").dxLookup({
                            dropDownOptions: {
                                hideOnOutsideClick: true,
                                showTitle: false,
                            },
                            items: datos,
                            displayExpr: 'Descripcion',
                            valueExpr: 'Codigo',
                            value: datos[0].Codigo,
                            onValueChanged: function (data) {
                                if (data.value == "" || data.value == null) {
                                    txt_hgi_Fecha_Desde_Reporte_Documentos = null;
                                } else {
                                    let year = data.value;
                                    let dateStr = `${year}-01-02T00:00:00Z`;
                                    let date = new Date(dateStr).toDateString();

                                    txt_hgi_Fecha_Desde_Reporte_Documentos = date;
                                }
                            }
                        });

                        $("#Reportes_AnioHasta").dxLookup({
                            dropDownOptions: {
                                hideOnOutsideClick: true,
                                showTitle: false,
                            },
                            items: datos,
                            displayExpr: 'Descripcion',
                            valueExpr: 'Codigo',
                            value: datos[0].Codigo,
                            onValueChanged: function (data) {
                                if (data.value == "" || data.value == null) {
                                    txt_hgi_Fecha_Hasta_Reporte_Documentos = null;
                                } else {
                                    let year = data.value;
                                    let dateStr = `${year}-01-02T00:00:00Z`;
                                    let date = new Date(dateStr).toDateString();

                                    txt_hgi_Fecha_Desde_Reporte_Documentos = date;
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
                        $("#Visor_Gerencial_PnlFiltroFechas").hide();
                        $("#Visor_Gerencial_PnlFiltroPeriodos").show();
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

            //Sin filtro
            if (result.Datos.IntTipoFiltro == 2) {
                $("#reporte-columna-medio_visor").css("display", "none");
            }


        });
    };
    //*****************************************

    CargarPlantillasReporte();

    function ActivarAutoguardado() {
        if ($("#Reportes_Lista_Plantillas").dxLookup("instance").option().value != undefined) {
            SrvPlantillasReportes.ConsultarCamposPlantilla(txt_hgi_Reporte_IdSeguridad, $("#Reportes_Lista_Plantillas").dxLookup("instance").option().value, txt_hgi_Reporte_IntTipo, true).then(function (filtros_columnas) {
                console.log("JF ", filtros_columnas);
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
                    //   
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

                setTimeout(function () {
                    $('#wait').hide();
                }, 200);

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

    function getVisiblePivotGridFields(pivotGridInstance) {
        // Obtiene todos los campos definidos en el dataSource
        var fields = pivotGridInstance.getDataSource().fields();
        // Filtra los campos que están asignados a un área (row, column, data, filter)
        return fields.filter(f => f.area && f.area !== null);
    }
    function ReporteGenerarReporte() {
        if (txt_hgi_Reporte_Documentos != undefined && txt_hgi_Reporte_Documentos != "") {
            var parametros = "";
            try {
                parametros = $('#filterBuilder').dxFilterBuilder('instance').option('value');
            } catch (e) {

            }

            //window.jsPDF = window.jspdf.jsPDF;
            //applyPlugin(window.jsPDF);
            generar_analytics('visor_gerencial', 'generar reportes');
            $('#wait').show();
            // Obtén las columnas visibles del grid que no sean de tipo number
            var pivotGridInstance = $('#dataPivotVisorGerencial').dxPivotGrid('instance');
            var camposVisibles = getVisiblePivotGridFields(pivotGridInstance);

            // Si quieres solo los que NO son numéricos:
            var camposNoNumericos = camposVisibles.filter(f => f.dataType !== "number");


            // Construye el array de agrupación
            var agrupacionArray = camposNoNumericos.map((col, idx) => ({
                field: col.dataField,
                groupIndex: idx
            }));

            // Convierte a JSON y codifica para la URL
            var ordenJson = encodeURIComponent(JSON.stringify(agrupacionArray));

            // Construir la URL con los parámetros
            var urlApi = sessionStorage.getItem("RutaServicios") + '/api/Reportes/ConsultarPag?' +
                'parametros=' + parametros +
                '&tipo_fecha=' + txt_hgi_Tipo_Fecha_Reporte_Documentos +
                '&fecha_desde=' + txt_hgi_Fecha_Desde_Reporte_Documentos +
                '&fecha_hasta=' + txt_hgi_Fecha_Hasta_Reporte_Documentos +
                '&reporte=' + txt_hgi_Reporte_Documentos +
                '&visor_gerencial=true' +
                '&groupby=' + ordenJson + // ordenJson 👈 Ahora enviamos el JSON de orden
                '&desde=' + CantRegCargados +
                '&cantidad=' + 20;

            // Llamada a la API
            $.ajax({
                url: urlApi,
                type: 'GET',
                headers: {
                    'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                },
                success: function (datos) {
                    //$.ajax({
                    //    url: sessionStorage.getItem("RutaServicios") + '/api/Reportes/Consultar?parametros=' + parametros + '&tipo_fecha=' + txt_hgi_Tipo_Fecha_Reporte_Documentos + '&fecha_desde=' + txt_hgi_Fecha_Desde_Reporte_Documentos + '&fecha_hasta=' + txt_hgi_Fecha_Hasta_Reporte_Documentos + "&reporte=" + txt_hgi_Reporte_Documentos, type: 'GET',
                    //    headers:
                    //    {
                    //        'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                    //    },
                    //    success: function (datos) {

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
        //NUEVOS GRAFICOS
        //{ Codigo: 'doughnut', Descripcion: "Gráfico de dona" },

    ];

    var tipos_grafico = $('#visor_tipos_grafico').dxSelectBox({
        dataSource: visor_tipos_graficos,
        value: visor_tipos_graficos[0].Codigo,
        inputAttr: { 'aria-label': 'Series Type' },
        displayExpr: "Descripcion",
        valueExpr: "Codigo",
        onValueChanged(e) {
            if (e.value == "doughnut") {
                $('#pivotgrid-chart').hide();
            } else {
                $('#pivotgrid-chart').show();
                pivotGridChart.option('commonSeriesSettings.type', e.value);
            }
        },
    }).dxSelectBox('instance');

    pivotGridChart = $('#pivotgrid-chart').dxChart({
        commonSeriesSettings: {
            type: tipos_grafico.option('value') == 'bar' ? visor_tipos_graficos[0].Codigo : tipos_grafico.option('value'),
        },
        tooltip: {
            enabled: true,
            format: 'currency',
            customizeTooltip(args) {

                let valor = args.valueText;

                if (typeof valor === 'string' && valor.includes('US$')) {
                    valor = valor.replace('US$', '');

                    return {
                        html: `${args.seriesName} | Total:<div class='currency'>$ ${valor}</div>`
                    };
                } else {
                    return {
                        html: `${args.seriesName} | Total:<div class='currency'>${valor}</div>`
                    };
                }
            },
        },
        size: {
            height: 200,
        },
        adaptiveLayout: {
            width: 450,
        },
    }).dxChart('instance');

    function consultadatos(datos) {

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

    function sendStorageRequest(IdSeguridad, plantilla_usuario, tipo, dataType, method, data) {

        var deferred = new $.Deferred;
        var storageRequestSettings = {
            url: sessionStorage.getItem("RutaServicios") + '/api/PlantillaReportes/Storage?IdSeguridad=' + IdSeguridad + '&plantilla_usuario=' + plantilla_usuario + '&tipo=' + tipo + '&visor=true',
            //url: sessionStorage.getItem("RutaServicios") + '/api/PlantillaReportes/Storage?reporte=' + reporte + '&plantilla_usuario=' + plantilla_usuario,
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
            },
            fail: function (error) {
                deferred.reject();
            }
        };
        $.ajax(storageRequestSettings);
        return deferred.promise();
    }


    //******************************Estado del Filtro
    //function ConsultarCamposPlantilla(reporte, plantilla_usuario, dataType, method, data) {

    //    var storageRequestSettings = {
    //        url: sessionStorage.getItem("RutaServicios") + '/api/PlantillaReportes/Storage?reporte=' + reporte + '&plantilla_usuario=' + plantilla_usuario,
    //        headers:
    //            {
    //                'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
    //            },
    //        method: method,
    //        dataType: dataType,
    //        success: function (data) {
    //            //deferred.resolve(data);
    //            return data;
    //        },
    //        fail: function (error) {
    //            //deferred.reject();
    //            console.log(error);
    //            return error;
    //        }
    //    };
    //    //if (data) {
    //    //	storageRequestSettings.data = JSON.stringify(data);
    //    //}
    //    $.ajax(storageRequestSettings);
    //    //return deferred.promise();
    //}

    function ActualizarCamposPlantilla(reporte, plantilla_usuario, dataType, method, datos) {


        var deferred = new $.Deferred;
        var storageRequestSettings = {
            url: sessionStorage.getItem("RutaServicios") + '/api/PlantillaReportes/Storage?reporte=' + reporte + '&plantilla_usuario=' + plantilla_usuario + '&visor=true',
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



