


app.controller('ReportesController', function ReportesController($scope, $routeParams, $rootScope, $location, SrvEmpresas, SrvComboTabla, SrvReportes, SrvPlantillasReportes) {
    const DevExpress = window.DevExpress;
    var reporteKey = $routeParams.reporte;
    var variablesDinamicas = {};

    // Instanciar variables globales
    variablesDinamicas['txt_hgi_' + reporteKey + '_Reporte_Ruta'] = $routeParams.reporte_ruta;
    variablesDinamicas['txt_hgi_' + reporteKey + '_ImprimioTitulo'] = false;
    variablesDinamicas['txt_hgi_' + reporteKey + '_Pagina_Actual'] = 1;

    variablesDinamicas['txt_hgi_' + reporteKey + '_paginacionReporte'] = true;
    variablesDinamicas['txt_hgi_' + reporteKey + '_Usuario'];
    variablesDinamicas['txt_hgi_' + reporteKey + '_Tipo_Reporte']; //99 Sistema, 1 Compartido, 0 Propios
    variablesDinamicas['txt_hgi_' + reporteKey + '_Plantilla'];
    variablesDinamicas['txt_hgi_' + reporteKey + '_IdSeguridad'];
    variablesDinamicas['txt_hgi_' + reporteKey + '_Modo_Cont'];
    variablesDinamicas['txt_hgi_' + reporteKey + '_Reporte'];
    variablesDinamicas['txt_hgi_' + reporteKey + '_TituloReporte'];
    variablesDinamicas['txt_hgi_Tipo_Fecha_Reporte_' + reporteKey] = "Periodo";
    variablesDinamicas['txt_hgi_Fecha_Desde_Reporte_' + reporteKey] = new Date().toDateString();
    variablesDinamicas['txt_hgi_Fecha_Hasta_Reporte_' + reporteKey] = new Date().toDateString();
    variablesDinamicas['txt_hgi_' + reporteKey + '_Cargando_Datos'] = false;

    variablesDinamicas['txt_hgi_' + reporteKey + '_Documentos'] = [];
    variablesDinamicas['txt_hgi_' + reporteKey + '_AlmacenDocumentos'] = new DevExpress.data.ArrayStore({
        //key: "StrIdSeguridad",
        data: variablesDinamicas['txt_hgi_' + reporteKey + '_Documentos']
    });
    variablesDinamicas['txt_hgi_' + reporteKey + '_AgrupacionReporte'] = "(SELECT NULL)";







    var Ingresar, Editar, Eliminar, titulo_Reporte_defecto;

    variablesDinamicas[reporteKey + '_CargarPlantillas'] = function (nombre_plantilla) {
        SrvPlantillasReportes.ObtenerPlantillaReportes(reporteKey).then(function (result) {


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

            $("#" + reporteKey + "_Lista_Plantillas").dxLookup({
                placeholder: "Seleccione un reporte",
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
                dropDownOptions: {
                    hideOnOutsideClick: true,
                    showTitle: true,
                },
                grouped: true,
                displayExpr: "Plantilla",
                valueExpr: "Plantilla",
                acceptCustomValue: false,
                searchEnabled: true,
                showClearButton: true,
                inputAttr: {
                    id: "" + reporteKey + "_SlbListaPlantillas",
                },
                onValueChanged: function (data) {

                    variablesDinamicas[reporteKey + '_LimpiarConsulta']();

                    variablesDinamicas['txt_hgi_' + reporteKey + '_Reporte'] = "";

                    var selectedItem = data.component.option('dataSource').store().byKey(data.value);
                    $("#" + reporteKey + "_BtnCrearPlantilla").dxButton({ visible: false });
                    $("#" + reporteKey + "_BtnGuardarPlantilla").dxButton({ visible: false });
                    $("#" + reporteKey + "_BtnEliminarPlantilla").dxButton({ visible: false });
                    $("#" + reporteKey + "_BtnCopiarPlantilla").dxButton({ visible: false });

                    variablesDinamicas['txt_hgi_' + reporteKey + '_paginacionReporte'] == true,

                        selectedItem.then(function (item) {
                            if (data.value != undefined && data.value != "") {

                                datos_item = data.component.option('selectedItem');

                                variablesDinamicas['txt_hgi_' + reporteKey + '_Tipo_Reporte'] = datos_item.IntTipo;
                                variablesDinamicas['txt_hgi_' + reporteKey + '_IdSeguridad'] = datos_item.IdSeguridad;
                                variablesDinamicas['txt_hgi_' + reporteKey + '_Modo_Cont'] = datos_item.IntModoCo;

                                $("#" + reporteKey + "_BtnCrearPlantilla").dxButton({ visible: true });

                                if (item.IntTipo == 99 || item.IntTipo == 1) {
                                    $("#" + reporteKey + "_BtnCopiarPlantilla").dxButton({ visible: false });

                                    var datos_empresa = JSON.parse(sessionStorage.getItem("DatosUsuario"));

                                    try {
                                        if (item.IntTipo == 99 && datos_empresa[0].StrIdUsuario == 'jbedoya') {
                                            $("#" + reporteKey + "_BtnEliminarPlantilla").dxButton({ visible: true });
                                            $("#" + reporteKey + "_BtnGuardarPlantilla").dxButton({ visible: true });
                                            //$('.plantilla_existe').show();
                                        } else {
                                            //$('.plantilla_existe').hide();
                                        }
                                    } catch (e) {
                                        console.log(e);
                                    }
                                } else {
                                    $("#" + reporteKey + "_BtnEliminarPlantilla").dxButton({ visible: true });
                                    $("#" + reporteKey + "_BtnCopiarPlantilla").dxButton({ visible: true });
                                    $("#" + reporteKey + "_BtnGuardarPlantilla").dxButton({ visible: true });
                                    $('.plantilla_existe').show();
                                }

                                variablesDinamicas['txt_hgi_' + reporteKey + '_Plantilla'] = data.value;

                                try {
                                    variablesDinamicas[reporteKey + '_ActivarAutoguardado']();
                                } catch (e) {

                                }

                                $("#" + reporteKey + "_TituloReporte").dxTextBox({ value: variablesDinamicas['txt_hgi_' + reporteKey + '_Plantilla'] });

                                datos_item = data.component.option('selectedItem');

                                if (datos_item != null) {
                                    variablesDinamicas[reporteKey + '_ObtenerDatosReporte'](datos_item);
                                }



                            } else {
                                $('.plantilla_existe').hide();
                                $("#" + reporteKey + "_BtnCrearPlantilla").dxButton({ visible: false });
                            }


                        });


                },
            });

            if (nombre_plantilla != undefined) {
                $("#" + reporteKey + "_Lista_Plantillas").dxLookup({ value: nombre_plantilla });
            }

            variablesDinamicas[reporteKey + '_ActivarAutoguardado']();


        });
    }

    variablesDinamicas[reporteKey + '_CargarPlantillas']();

    //*****************************************
    variablesDinamicas[reporteKey + '_ObtenerDatosReporte'] = function (datos_item) {
        variablesDinamicas['txt_hgi_' + reporteKey + '_Reporte'] = datos_item.StrIdReporte;
        SrvReportes.ObtenerOrigen(datos_item.StrIdReporte).then(function (result) {

            variablesDinamicas[reporteKey + '_ActivarAutoguardado']();

            variablesDinamicas[reporteKey + '_Evento_Lista'](datos_item);

            $('.plantilla_existe').show();
            if (!result.Ingresar) {
                //Si no tiene permisos para crear, tampoco puede editar, o eliminar ningun reporte, ya que segun esto,
                //Tiene permisos a mirar las del sistema o las copartidas, dependiendo de la edición
                //$('.plantilla_existe').hide();
                $("#" + reporteKey + "_BtnCrearPlantilla").dxButton({ visible: false });
            } else {
                $("#" + reporteKey + "_BtnCrearPlantilla").dxButton({ visible: true });
            }
            // if (result.Datos.length > 0) {

            $("#" + reporteKey + "_columnaMedio").css("display", "block");
            $("#" + reporteKey + "_columnaMedio2").css("display", "block");
            $("#" + reporteKey + "_rowAccordion").css("display", "block");
            $("#" + reporteKey + "_rowAccordionAgrupacion").css("display", "block");

            //$('#' + reporteKey + '_Lista_Plantillas').dxLookup({
            //    dropDownOptions: {
            //        hideOnOutsideClick: true,
            //        showTitle: true,
            //        titleTemplate: function (container, options) {
            //            $("<div class='dx-toolbar-items-container' style='display:flex;justify-content: space-between; height: 28px'>")
            //            .append(
            //                $("<p style='font-size:18px; padding-top: 2px;'>Reportes</p>")
            //            )
            //            .append(
            //                $("<a style='display: inline-block; text-decoration: none; margin: 2px 0px 0px 2px;'></a>").dxButton({
            //                    icon: "plus",
            //                    elementAttr: { id: "" + reporteKey + "_CrearPlantillaInterno" },
            //                    //type: "success",
            //                    hint: 'Crear Reporte',
            //                    visible: result.Ingresar, //Solo es visible si la edicion es erp, o happgi plus si el usuario tiene perfil administrador
            //                    onClick: function () {
            //                        $("#" + reporteKey + "_Lista_Plantillas").dxLookup("instance").close();
            //                        abrirModal(reporteKey + "_ModalCrearPlantilla");
            //                        setTimeout(function () {
            //                            $("#" + reporteKey + "_ModalCrearPlantilla_Nombre").dxTextBox("instance").focus()
            //                        }, 200);
            //                    }
            //                })
            //            )
            //            .appendTo(container);
            //        }
            //    }
            //});
            //}
            //else {

            //$("#" + reporteKey + "_columnaMedio").css("display", "none");
            //$("#" + reporteKey + "_rowAccordion").css("display", "none");

            //$("#" + reporteKey + "_Lista_Plantillas").dxLookup({
            //    dropDownOptions: {
            //        hideOnOutsideClick: true,
            //        showTitle: true,
            //        title: 'Reportes'
            //    }
            //});

            //}

            //$("#" + reporteKey + "_Lista").dxSelectBox({
            //    placeholder: "Seleccione el origen de datos",
            //    dataSource: new DevExpress.data.ArrayStore({
            //        data: result.Datos,
            //        key: "StrIdReporte"
            //    }),
            //    displayExpr: "StrDescripcion",
            //    valueExpr: "StrIdReporte",
            //    label: "Origen de datos",
            //    value: result.Datos.length > 0 ? result.Datos[0].StrIdReporte : "",
            //    onSelectionChanged: function (data) {

            //Reiniciamos la lista de " + reporteKey + "
            //sessionStorage.setItem(reporteKey + '-dx-widget-gallery-data-grid-storing', '{}');

            //datos_item = data.component.option('selectedItem');

            Ingresar = result.Ingresar;
            Editar = result.Editar;
            Eliminar = result.Eliminar;
            titulo_Reporte_defecto = result.Datos.StrDescripcion;
            //$("#" + reporteKey + '_Lista_Plantillas').dxLookup({ value: '' });

            $("#" + reporteKey + "_columnaMedio2").css("display", "block");
            //Filtros por Fecha
            if (result.Datos.IntTipoFiltro == 0) {
                $("#" + reporteKey + "_columnaMedio").css("display", "block");

                var data_fechas = ["Periodo", "Rango", "Fecha"];
                $("#" + reporteKey + "_RBFechas").dxRadioGroup({
                    items: data_fechas,
                    value: data_fechas[0],
                    layout: "horizontal",
                    onValueChanged: function (data) {
                        $("#" + reporteKey + "_PnlFiltroFechas").show();
                        $("#" + reporteKey + "_PnlFiltroPeriodos").hide();
                        variablesDinamicas['txt_hgi_Tipo_Fecha_Reporte_' + reporteKey] = data.value;
                        if (data.value == "Periodo") {
                            $("#" + reporteKey + "_FechaDesde").dxDateBox({ visible: false });
                            $("#" + reporteKey + "_FechaHasta").dxDateBox({ visible: false });
                        }
                        if (data.value == "Rango") {
                            $("#" + reporteKey + "_FechaDesde").dxDateBox({ visible: true });
                            $("#" + reporteKey + "_FechaHasta").dxDateBox({ visible: true });
                        }
                        if (data.value == "Fecha") {
                            $("#" + reporteKey + "_FechaDesde").dxDateBox({ visible: true });
                            $("#" + reporteKey + "_FechaHasta").dxDateBox({ visible: false });
                        }
                    }
                });
            }
            $("#" + reporteKey + "_columnaMedio2").css("display", "block");
            //Filtros por Periodos
            if (result.Datos.IntTipoFiltro == 1) {
                $("#" + reporteKey + "_columnaMedio").css("display", "block");

                $.ajax({
                    url: (JSON.parse(sessionStorage.getItem("AplicacionCodigo")) == 25) ? sessionStorage.getItem("RutaServicios") + 'api/CalendarioNom/ConsultarAnyo?valida_permiso=false' : sessionStorage.getItem("RutaServicios") + 'api/CalendarioAdmin/ConsultarAnyo?valida_permiso=false', type: 'GET',
                    headers:
                    {
                        'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                    },
                    success: function (datos) {

                        datos = datos.sort((a, b) => b.Codigo - a.Codigo);

                        let year = datos[0].Codigo;
                        let dateStr = `${year}-01-02T00:00:00Z`;
                        let date = new Date(dateStr).toDateString();

                        variablesDinamicas['txt_hgi_Fecha_Desde_Reporte_' + reporteKey] = date;
                        variablesDinamicas['txt_hgi_Fecha_Hasta_Reporte_' + reporteKey] = date;

                        $("#" + reporteKey + "_AnioDesde").dxLookup({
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
                                    variablesDinamicas['txt_hgi_Fecha_Desde_Reporte_' + reporteKey] = null;
                                } else {
                                    let year = data.value;
                                    let dateStr = `${year}-01-02T00:00:00Z`;
                                    let date = new Date(dateStr).toDateString();

                                    variablesDinamicas['txt_hgi_Fecha_Desde_Reporte_' + reporteKey] = date;
                                }
                            }
                        });

                        $("#" + reporteKey + "_AnioHasta").dxLookup({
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
                                    variablesDinamicas['txt_hgi_Fecha_Hasta_Reporte_' + reporteKey] = null;
                                } else {
                                    let year = data.value;
                                    let dateStr = `${year}-01-02T00:00:00Z`;
                                    let date = new Date(dateStr).toDateString();

                                    variablesDinamicas['txt_hgi_Fecha_Desde_Reporte_' + reporteKey] = date;
                                }
                            }
                        });

                    }, error: function (error) {
                        LoadSwalBasic("error", "Error en el proceso de consulta", error.responseText, 'btn-danger', 'Aceptar');
                    }
                });

                var data_fechas = ["Periodo", "Rango", "Año"];
                $("#" + reporteKey + "_RBFechas").dxRadioGroup({
                    items: data_fechas,
                    value: data_fechas[0],
                    layout: "horizontal",
                    onValueChanged: function (data) {
                        $("#" + reporteKey + "_PnlFiltroFechas").hide();
                        $("#" + reporteKey + "_PnlFiltroPeriodos").show();
                        variablesDinamicas['txt_hgi_Tipo_Fecha_Reporte_' + reporteKey] = data.value;
                        if (data.value == "Periodo") {
                            $("#" + reporteKey + "_AnioDesde").dxLookup({ visible: false });
                            $("#" + reporteKey + "_AnioHasta").dxLookup({ visible: false });
                        }
                        if (data.value == "Rango") {
                            $("#" + reporteKey + "_AnioDesde").dxLookup({ visible: true });
                            $("#" + reporteKey + "_AnioHasta").dxLookup({ visible: true });
                        }
                        if (data.value == "Año") {
                            $("#" + reporteKey + "_AnioDesde").dxLookup({ visible: true });
                            $("#" + reporteKey + "_AnioHasta").dxLookup({ visible: false });
                        }
                    }
                });
            }

            //Sin filtro
            if (result.Datos.IntTipoFiltro == 2) {
                $("#" + reporteKey + "_columnaMedio").css("display", "none");

            }
            //*******************

            //}
            //})
        });
    };
    //*****************************************




















    $('#contenedor_reportes div[id]').each(function (index) {
        var nombre = $(this)[0].id;
        if (nombre.includes("rpt99")) {
            nombre = nombre.replace("_rpt99", "");
            $(this).attr('id', reporteKey + nombre);
        }
    });

    $('.plantilla_existe').hide();
    $("#" + reporteKey + "_columnaMedio").css("display", "none");

    $("#" + reporteKey + "_rowAccordion").css("display", "none");
    $("#" + reporteKey + "_rowAccordionAgrupacion").css("display", "none");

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
        datos_item;

    var reporte_cambios_pendientes = false;

    let CodigoPermiso = reporteKey;

    variablesDinamicas[reporteKey + '_ResumenValidacion'] = reporteKey + "_ResumenValidacion";
    $(reporteKey + "_ResumenValidacion").dxValidationSummary(
        {
            validationGroup: variablesDinamicas[reporteKey + '_ResumenValidacion']
        });

    variablesDinamicas[reporteKey + '_ResumenValidacion_dos'] = reporteKey + "_ResumenValidacion_dos";
    $(reporteKey + "_ResumenValidacion_dos").dxValidationSummary(
        {
            validationGroup: variablesDinamicas[reporteKey + '_ResumenValidacion_dos']
        });

    //$("#ckkcontraerresultados" + reporteKey + "").dxCheckBox({
    //    value: true,
    //    visible: false,
    //    text: 'Contraer',
    //    onValueChanged: function (data) {
    //        $("#" + reporteKey + "_GridReportes').dxDataGrid({
    //            grouping: {
    //                autoExpandAll: !data.value
    //            }
    //        })
    //    }
    //});

    generar_analytics('reporte', 'ingreso');

    variablesDinamicas[reporteKey + '_LimpiarConsulta'] = function () {

        $("#" + reporteKey + "_GenerarPdf").dxButton({ visible: false });

        if (variablesDinamicas['txt_hgi_' + reporteKey + '_paginacionReporte'] == false) {
            $("#" + reporteKey + "_GridReportes").addClass("GridReportes");
        } else {
            $("#" + reporteKey + "_GridReportes").removeClass("GridReportes");
        }

        gridDatos = $('#' + reporteKey + '_GridReportes').dxDataGrid({
            onExporting(e) {
                //const workbook = new ExcelJS.Workbook();
                //const worksheet = workbook.addWorksheet('CountriesPopulation');

            },
            columnChooser: {
                enabled: true,
                allowSearch: true,
                mode: "select",
                title: "Selector de columnas"
            },
            onOptionChanged: function (e) {
                if (e.fullName.indexOf("columns[") === 0 && e.fullName.indexOf(".visible") > -1) {
                    variablesDinamicas[reporteKey + '_ActualizarCamposAgrupacion']();
                }

            },
            calculateSortValue: function (row) {
                return row.HeadingSortValue;
            },
            dataSource: null,
            filterRow: {
                visible: true,
                applyFilter: 'auto'
            },
            grouping: {
                //autoExpandAll: !$('#ckkcontraerresultados" + reporteKey + "').dxCheckBox('instance').option('value')
            },
            stateStoring: {
                savingTimeout: 10,
                enabled: true,
                type: "custom",
                customLoad: function () {
                    try {

                        if (sessionStorage.getItem(reporteKey + '-dx-widget-gallery-data-grid-storing') == "" || sessionStorage.getItem(reporteKey + '-dx-widget-gallery-data-grid-storing') == undefined) {
                            return '';
                        } else {
                            return JSON.parse(sessionStorage.getItem(reporteKey + '-dx-widget-gallery-data-grid-storing'));
                        }

                    } catch (e) {

                    }
                },
                customSave: function (state) {
                    sessionStorage.setItem(reporteKey + '-dx-widget-gallery-data-grid-storing', JSON.stringify(state));
                    var storedState = JSON.parse(sessionStorage.getItem(reporteKey + '-dx-widget-gallery-data-grid-storing')) || {};
                    storedState.expandedRowKeys = variablesDinamicas['expandedRowKeys_' + reporteKey];
                    sessionStorage.setItem(reporteKey + '-dx-widget-gallery-data-grid-storing', JSON.stringify(storedState));
                }
            },
            groupPanel: {
                allowColumnDragging: true,
                visible: true
            },
            columnResizingMode: "widget",
            columnAutoWidth: false,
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
                preloadEnabled: false,
                renderAsync: false,
                useNative: false,
                mode: (variablesDinamicas['txt_hgi_' + reporteKey + '_paginacionReporte'] == false) ? 'virtual' : 'standard',
            },
            columnChooser: {
                enabled: true,
                allowSearch: true,
                mode: "select",
                title: "Selector de columnas"
            },
            onOptionChanged: function (e) {
                if (e.fullName.indexOf("columns[") === 0 && e.fullName.indexOf(".visible") > -1) {
                    variablesDinamicas[reporteKey + '_ActualizarCamposAgrupacion']();
                }

            },
            "export": {
                enabled: true,
                fileName: "Reporte",
                id: reporteKey + "_BtnExportar",
                allowExportSelectedData: false,
                texts: {
                    exportAll: "Exportar a Excel"
                }
            },
            //searchPanel: {
            //    visible: true,
            //},
            paging: {
                pageSize: (variablesDinamicas['txt_hgi_' + reporteKey + '_paginacionReporte'] == false) ? 20000000 : 20,
            },
            pager: {
                showPageSizeSelector: (variablesDinamicas['txt_hgi_' + reporteKey + '_paginacionReporte'] == false) ? false : true,
                allowedPageSizes: [20, 50, 100],
                showInfo: (variablesDinamicas['txt_hgi_' + reporteKey + '_paginacionReporte'] == false) ? false : true
            },
            onToolbarPreparing: function (e) {
                e.toolbarOptions.items.unshift(
                    {
                        location: "after",
                        template: function () {
                            var $container = $("<div>").addClass("dx-toolbar-item");

                            // Crear la imagen GIF de carga
                            var $loadingGif = $("<img>")
                                .attr("src", "../../assets/img/LoadingERP.gif") // Asegúrate de que la ruta es accesible
                                .attr("id", reporteKey + "_loading-indicator")
                                .attr("title", "Buscando mas registros...")
                                .css({
                                    width: "24px",
                                    height: "24px",
                                    display: "none", // Se ocultará inicialmente
                                    marginRight: "10px"
                                });

                            // Añadir el GIF al contenedor
                            $container.append($loadingGif);
                            return $container;
                        }
                    },

                    {
                        location: "after",
                        locateInMenu: "auto",
                        widget: "dxCheckBox",
                        options: {
                            text: 'Paginación',
                            visible: true,
                            value: variablesDinamicas['txt_hgi_' + reporteKey + '_paginacionReporte'],
                            onValueChanged: function (data) {
                                variablesDinamicas['txt_hgi_' + reporteKey + '_paginacionReporte'] = data.value;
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
                            value: false,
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

        gridDatos.clearFilter();
        gridDatos.clearGrouping();
        gridDatos.clearSorting();
        gridDatos.clearSelection();
    }

    $('#' + reporteKey + '_Lista').dxLookup({ //Se pone con intencion que sea lookup para que pueda cargar correctamente luego y se convierta en el selectbox con la data que consulta.
        label: "Origen de datos",
        placeholder: "Seleccione el origen de datos",
    });

    $('#' + reporteKey + '_Lista_Plantillas').dxLookup({
        label: "Reporte",
        placeholder: "Seleccione un reporte",
    });

    // Usuario
    CargarListaLookup("/api/Usuarios/ConsultarNew?valida_permiso=false", reporteKey + "_ModalCopiarPlantilla_Usuario", "Usuarios", "StrIdUsuario", "StrNombre", 1);
    variablesDinamicas[reporteKey + '_ModalCopiarPlantilla_Usuario'] = $("#" + reporteKey + "_ModalCopiarPlantilla_Usuario").dxLookup({
        tabIndex: CodigoPermiso,
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (e) {
            // Obtener valor del campo
            variablesDinamicas['txt_hgi_' + reporteKey + '_Usuario'] = e.value;

            // Obtener index campo
            var index = $("#" + reporteKey + "_ModalCopiarPlantilla_Usuario").dxLookup("instance").option().tabIndex;

            // Validar campo vacío
            if (variablesDinamicas['txt_hgi_' + reporteKey + '_Usuario'] == '' || variablesDinamicas['txt_hgi_' + reporteKey + '_Usuario'] == null) {
                $("#" + reporteKey + "_ModalCopiarPlantilla_Usuario").dxLookup({}).dxValidator({
                    validationGroup: variablesDinamicas[reporteKey + '_ResumenValidacion'],
                    validationRules: [
                        {
                            type: 'required',
                            message: 'Usuario requerido(a)'
                        },
                    ]
                });

                // Enfocar Usuario
                variablesDinamicas[reporteKey + '_ModalCopiarPlantilla_Usuario'].focus();
            } else {
                // Enfocar botón Copiar		
                variablesDinamicas[reporteKey + '_ModalCopiarPlantilla_BtnGuardarCopiaPlantilla'].focus();
            }
        },
    }).dxValidator({
        validationGroup: variablesDinamicas[reporteKey + '_ResumenValidacion'],
        validationRules: [
            {
                type: 'required',
                message: 'Usuario requerido(a)'
            },
        ]
    }).dxLookup('instance');

    // Botón Copiar del modal Copiar plantilla
    variablesDinamicas[reporteKey + '_ModalCopiarPlantilla_BtnGuardarCopiaPlantilla'] = $("#" + reporteKey + "_ModalCopiarPlantilla_BtnGuardarCopiaPlantilla").dxButton({
        tabIndex: CodigoPermiso + 1,
        icon: "copy",
        text: "Compartir",
        type: "default",
        validationGroup: variablesDinamicas[reporteKey + '_ResumenValidacion'],
        onClick: function (e) {
            // Validar si todos los campos del formulario están llenos
            var result = e.validationGroup.validate();
            if (result.isValid) {
                // Cerrar modal Copiar plantilla
                cerrarModal(reporteKey + '_ModalCopiarPlantilla');

                // Copiar plantilla
                SrvPlantillasReportes.CopiarPlantilla(variablesDinamicas['txt_hgi_' + reporteKey + '_IdSeguridad'], variablesDinamicas['txt_hgi_' + reporteKey + '_Plantilla'], variablesDinamicas['txt_hgi_' + reporteKey + '_Usuario']).then(function (result) {
                    LoadSwalBasic('success', 'Notificación', "Reporte copiado con éxito para el usuario " + variablesDinamicas['txt_hgi_' + reporteKey + '_Usuario'], 'btn btn-success', 'Aceptar');
                });
            } else {
                // Enfocar campo Usuario
                variablesDinamicas[reporteKey + '_ModalCopiarPlantilla_Usuario'].focus();
            }
        }
    }).dxButton('instance');

    $("#" + reporteKey + "_cerrrarModalCopiarPlantilla").dxButton({
        icon: "close",
        type: "normal",
        onClick: function (e) {
            cerrarModal(reporteKey + '_ModalCopiarPlantilla');
        }
    });
    // Botón Cancelar del modal Copiar plantilla
    $("#" + reporteKey + "_BtnCancelarCopiaPlantilla").dxButton({
        icon: "close",
        text: "Cerrar",
        type: "normal",
        onClick: function (e) {
            cerrarModal(reporteKey + '_ModalCopiarPlantilla');
        }
    });

    // Nombre Plantilla
    variablesDinamicas[reporteKey + '_ModalCrearPlantilla_Nombre'] = $("#" + reporteKey + "_ModalCrearPlantilla_Nombre").dxTextBox({
        tabIndex: CodigoPermiso,
        onValueChanged: function (e) {
            // Obtener valor del campo
            variablesDinamicas['txt_hgi_' + reporteKey + '_Plantilla'] = e.value;

            // Obtener index campo
            var index = $("#" + reporteKey + "_ModalCrearPlantilla_Nombre").dxTextBox("instance").option().tabIndex;

            // Validar campo vacío
            if (variablesDinamicas['txt_hgi_' + reporteKey + '_Plantilla'] == '' || variablesDinamicas['txt_hgi_' + reporteKey + '_Plantilla'] == null) {
                $("#" + reporteKey + "_ModalCrearPlantilla_Nombre").dxTextBox({}).dxValidator({
                    validationGroup: variablesDinamicas[reporteKey + '_ResumenValidacion_dos'],
                    validationRules: [
                        {
                            type: 'required',
                            message: 'Nombre requerido(a)'
                        },
                    ]
                });

                variablesDinamicas[reporteKey + '_ModalCrearPlantilla_Nombre'].focus();
            } else {
                // Enfocar botón Copiar		
                variablesDinamicas[reporteKey + '_BtnGuardarCrearPlantilla'].focus();
            }
        },
    }).dxValidator({
        validationGroup: variablesDinamicas[reporteKey + '_ResumenValidacion_dos'],
        validationRules: [
            {
                type: 'required',
                message: 'Nombre requerido(a)'
            },
        ]
    }).dxTextBox('instance');

    // Botón Crear del modal crear plantilla
    variablesDinamicas[reporteKey + '_BtnGuardarCrearPlantilla'] = $("#" + reporteKey + "_BtnGuardarCrearPlantilla").dxButton({
        tabIndex: CodigoPermiso + 1,
        icon: "save",
        text: "Crear",
        type: "default",
        validationGroup: variablesDinamicas[reporteKey + '_ResumenValidacion_dos'],
        onClick: function (e) {

            $("#" + reporteKey + "_ModalCrearPlantilla_Nombre").dxTextBox({}).dxValidator({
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
                    filtros = JSON.stringify($("#" + reporteKey + "_FilterBuilder").dxFilterBuilder('instance').option('value'));
                } catch (e) { }

                var Agrupaciones = "";
                try {
                    Agrupaciones = JSON.stringify($("#" + reporteKey + "_FilterBuilderAgrupacion").dxFilterBuilder('instance').option('value'));
                } catch (e) { }

                var nombre_plantilla = $("#" + reporteKey + "_ModalCrearPlantilla_Nombre").dxTextBox('instance').option('value');


                var plantilla_usuario =
                {
                    StrIdReporte: variablesDinamicas['txt_hgi_' + reporteKey + '_Reporte'],
                    StrPlantilla: nombre_plantilla,
                    Aplicacion: reporteKey,
                    StrPlantillaFiltros: filtros,
                    StrPlantillaAgrupaciones: Agrupaciones,
                    StrPlantillaCampos: '',
                    StrPlantillaAgrupaciones: variablesDinamicas['txt_hgi_' + reporteKey + '_AgrupacionReporte'],
                    IntTipo: 0,// variablesDinamicas['txt_hgi_' + reporteKey + '_Tipo_Reporte'],
                    //IdSeguridad: variablesDinamicas['txt_hgi_' + reporteKey + '_IdSeguridad']
                    IntModoCo: variablesDinamicas['txt_hgi_' + reporteKey + '_Modo_Cont']
                };

                SrvPlantillasReportes.Guardar(plantilla_usuario).then(function (result) {

                    const resultado = result.find(obj => obj.Plantilla === nombre_plantilla);

                    variablesDinamicas['txt_hgi_' + reporteKey + '_IdSeguridad'] = resultado.IdSeguridad;
                    variablesDinamicas['txt_hgi_' + reporteKey + '_Tipo_Reporte'] = resultado.IntTipo;
                    variablesDinamicas['txt_hgi_' + reporteKey + '_Modo_Cont'] = resultado.IntModoCo;

                    $('#wait').show();

                    variablesDinamicas[reporteKey + '_SendStorageRequest'](variablesDinamicas['txt_hgi_' + reporteKey + '_IdSeguridad'], variablesDinamicas['txt_hgi_' + reporteKey + '_Plantilla'], variablesDinamicas['txt_hgi_' + reporteKey + '_Tipo_Reporte'], "text", "PUT", sessionStorage.getItem(reporteKey + '-dx-widget-gallery-data-grid-storing'));
                    //Si la plantilla es 99, es porque se esta actualizando la plantilla y no se debe volver a consultar las plantillas
                    if (variablesDinamicas['txt_hgi_' + reporteKey + '_Tipo_Reporte'] != 99) {

                        variablesDinamicas[reporteKey + '_CargarPlantillas'](nombre_plantilla);

                        $('#wait').hide();

                        // Cerrar modal Copiar plantilla
                        cerrarModal(reporteKey + '_ModalCrearPlantilla');

                        $("#" + reporteKey + "_ModalCrearPlantilla_Nombre").dxTextBox({ value: '' }).dxValidator({ validationRules: [] })

                        //Al crear un reporte o plantilla, debe activar los botones
                        $('.plantilla_existe').show();
                    }
                });

            } else {
                // Enfocar campo Usuario
                variablesDinamicas[reporteKey + '_ModalCrearPlantilla_Nombre'].focus();
            }
        }
    }).dxButton('instance');

    // Botón Cancelar del modal crear plantilla
    $("#" + reporteKey + "_cerrrarModalCrearPlantilla").dxButton({
        icon: "close",
        type: "normal",
        onClick: function (e) {
            cerrarModal(reporteKey + '_ModalCrearPlantilla');
        }
    });

    $("#" + reporteKey + "_BtnCancelarCrearPlantilla").dxButton({
        icon: "close",
        text: "Cerrar",
        type: "normal",
        onClick: function (e) {
            cerrarModal(reporteKey + '_ModalCrearPlantilla');
        }
    });

    $("#" + reporteKey + "_TituloReporte").dxTextBox({
        value: "",
        showClearButton: true,
        placeholder: "Nombre para guardar el reporte",
        onValueChanged: function (data) {
            variablesDinamicas['txt_hgi_' + reporteKey + '_TituloReporte'] = data.value;
        }
    });


    $("#" + reporteKey + "_BtnCrearPlantilla").dxButton({
        icon: "plus",
        hint: "Crear Reporte",
        onClick: function (e) {
            abrirModal(reporteKey + "_ModalCrearPlantilla");
            setTimeout(function () {
                $("#" + reporteKey + "_ModalCrearPlantilla_Nombre").dxTextBox("instance").focus()
            }, 200);
        }
    });

    // Botón Guardar plantilla
    $("#" + reporteKey + "_BtnGuardarPlantilla").dxButton({
        icon: "save",
        hint: "Actualizar Reporte",
        onClick: function (e) {
            variablesDinamicas['txt_hgi_' + reporteKey + '_Plantilla'] = $("#" + reporteKey + "_Lista_Plantillas").dxLookup('instance').option('value');

            if (!variablesDinamicas['txt_hgi_' + reporteKey + '_Reporte'])
                LoadSwalBasic('error', 'Notificación', "Debe seleccionar un origen de datos para guardar el reporte.", 'btn btn-danger', 'Aceptar');
            else if (!variablesDinamicas['txt_hgi_' + reporteKey + '_Plantilla']) {
                LoadSwalConfirm('error', 'Notificación', 'Debe seleccionar un reporte para continuar.', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $("#" + reporteKey + "_SlbListaPlantillas").focus(), '');
            }
            else {

                var filstros = "";

                try {
                    filstros = JSON.stringify($("#" + reporteKey + "_FilterBuilder").dxFilterBuilder('instance').option('value'));
                } catch (e) { }


                var Agrupaciones = "";

                try {
                    Agrupaciones = JSON.stringify($("#" + reporteKey + "_FilterBuilderAgrupacion").dxFilterBuilder('instance').option('value'));
                } catch (e) { }



                var plantilla_usuario =
                {
                    StrIdReporte: variablesDinamicas['txt_hgi_' + reporteKey + '_Reporte'],
                    StrPlantilla: variablesDinamicas['txt_hgi_' + reporteKey + '_Plantilla'],
                    StrPlantillaFiltros: filstros,
                    StrPlantillaCampos: '',
                    StrPlantillaAgrupaciones: Agrupaciones,
                    IntTipo: variablesDinamicas['txt_hgi_' + reporteKey + '_Tipo_Reporte'],
                    IdSeguridad: variablesDinamicas['txt_hgi_' + reporteKey + '_IdSeguridad'],
                    IntModoCo: variablesDinamicas['txt_hgi_' + reporteKey + '_Modo_Cont']
                };

                SrvPlantillasReportes.Guardar(plantilla_usuario).then(function (result) {
                    $('#wait').show();

                    variablesDinamicas[reporteKey + '_SendStorageRequest'](variablesDinamicas['txt_hgi_' + reporteKey + '_IdSeguridad'], variablesDinamicas['txt_hgi_' + reporteKey + '_Plantilla'], variablesDinamicas['txt_hgi_' + reporteKey + '_Tipo_Reporte'], "text", "PUT", sessionStorage.getItem(reporteKey + '-dx-widget-gallery-data-grid-storing'));
                    if (variablesDinamicas['txt_hgi_' + reporteKey + '_IdSeguridad'] == "" || variablesDinamicas['txt_hgi_' + reporteKey + '_IdSeguridad'] == undefined) {
                        variablesDinamicas[reporteKey + '_CargarPlantillas']();
                        $("#" + reporteKey + "_Lista_Plantillas").dxLookup({ value: variablesDinamicas['txt_hgi_' + reporteKey + '_Plantilla'] });
                    }
                    $('#wait').hide();
                });
            }
        }
    });

    // Botón Eliminar plantilla
    $("#" + reporteKey + "_BtnEliminarPlantilla").dxButton({
        icon: "clear",
        hint: "Eliminar Reporte",
        onClick: function (e) {
            variablesDinamicas['txt_hgi_' + reporteKey + '_Plantilla'] = $("#" + reporteKey + "_Lista_Plantillas").dxLookup('instance').option('value');

            if (!variablesDinamicas['txt_hgi_' + reporteKey + '_Reporte'])
                LoadSwalBasic('error', 'Notificación', "Debe seleccionar un origen de datos para eliminar el reporte.", 'btn btn-danger', 'Aceptar');
            else if (!variablesDinamicas['txt_hgi_' + reporteKey + '_Plantilla'])
                LoadSwalBasic('error', 'Notificación', "Debe seleccionar un reporte para continuar.", 'btn btn-danger', 'Aceptar');
            else {
                LoadSwalConfirm('warning', 'Notificación', "¿Desea eliminar la plantilla?", 'btn btn-warning', 'Aceptar', 'btn btn-light', 'Cancelar', variablesDinamicas[reporteKey + '_Eliminar_Plantilla'], variablesDinamicas['txt_hgi_' + reporteKey + '_IdSeguridad']);

            }
        }
    });

    // Funcion confirmación eliminar plantilla
    variablesDinamicas[reporteKey + '_Eliminar_Plantilla'] = function (codigo) {
        SrvPlantillasReportes.Eliminar(codigo).then(function (result) {
            variablesDinamicas[reporteKey + '_Evento_Lista']();
            $("#" + reporteKey + "_GridReportes").dxDataGrid({ dataSource: null });
            variablesDinamicas[reporteKey + '_CargarPlantillas']();
            $("#" + reporteKey + "_Lista_Plantillas").dxLookup({ value: '' });
        });
    }

    // Botón Copiar plantilla
    $("#" + reporteKey + "_BtnCopiarPlantilla").dxButton({
        icon: "copy",
        hint: "Compartir Reporte",
        onClick: function (e) {
            variablesDinamicas['txt_hgi_' + reporteKey + '_Plantilla'] = $("#" + reporteKey + "_Lista_Plantillas").dxLookup('instance').option('value');

            if (!variablesDinamicas['txt_hgi_' + reporteKey + '_Reporte'])
                LoadSwalBasic('error', 'Notificación', "Debe seleccionar un origen de datos para compartir el reporte.", 'btn btn-danger', 'Aceptar');
            else if (!variablesDinamicas['txt_hgi_' + reporteKey + '_Plantilla'])
                LoadSwalBasic('error', 'Notificación', "Debe seleccionar un reporte para continuar.", 'btn btn-danger', 'Aceptar');
            else {
                abrirModal(reporteKey + "_ModalCopiarPlantilla");
            }
        }
    });

    // Botón Cargar plantilla por defecto
    $("#" + reporteKey + "_BtnCargarPlantillaDefecto").dxButton({
        icon: "refresh",
        hint: "Cargar reporte por defecto",
        onClick: function (e) {
            if (!variablesDinamicas['txt_hgi_' + reporteKey + '_Reporte'])
                LoadSwalBasic('error', 'Notificación', "Debe seleccionar un Origen para compartir el reporte.", 'btn btn-danger', 'Aceptar');
            else {
                variablesDinamicas[reporteKey + '_Evento_Lista']();
            }
        }
    });

    $("#" + reporteKey + "_FechaDesde").dxDateBox({
        type: "date",
        visible: false,
        value: new Date().toDateString(),
        displayFormat: "yyyy-MM-dd",
        onValueChanged: function (data) {
            if (data.value == "" || data.value == null) {
                variablesDinamicas['txt_hgi_Fecha_Desde_Reporte_' + reporteKey] = null;
            } else {
                variablesDinamicas['txt_hgi_Fecha_Desde_Reporte_' + reporteKey] = new Date(data.value).toDateString();
            }
        }
        , onKeyDown: function (data) {
        }
    });

    $("#" + reporteKey + "_FechaHasta").dxDateBox({
        type: "date",
        visible: false,
        value: new Date().toDateString(),
        displayFormat: "yyyy-MM-dd",
        onValueChanged: function (data) {
            if (data.value == "" || data.value == null) {
                variablesDinamicas['txt_hgi_Fecha_Hasta_Reporte_' + reporteKey] = null;
            } else {
                variablesDinamicas['txt_hgi_Fecha_Hasta_Reporte_' + reporteKey] = new Date(data.value).toDateString();
            }
        },
        onKeyDown: function (data) { }
    });

    $('#' + reporteKey + '_BtnAccordion').dxAccordion({
        items: ["Filtros de Búsqueda"],
        animationDuration: 300,
        collapsible: true,
        multiple: false,
        //selectedIndex: -1,
        itemTemplate: $("#" + reporteKey + "_FilterBuilder").dxFilterBuilder({})
    });

    $('#' + reporteKey + '_BtnAccordionAgrupacion').dxAccordion({
        items: ["Panel de Agrupación"],
        animationDuration: 300,
        collapsible: true,
        multiple: false,
        //selectedIndex: -1,
        itemTemplate: $("#" + reporteKey + "_FilterBuilderAgrupacion").dxFilterBuilder({})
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





    variablesDinamicas[reporteKey + '_Evento_Lista'] = function (datos_item) {

        $("#" + reporteKey + "_panelGenerar").show();

        variablesDinamicas[reporteKey + '_LimpiarConsulta']();

        //Consultar Los filtros
        $.ajax({
            url: sessionStorage.getItem("RutaServicios") + '/api/Reportes/ConsultarFiltros?reporte=' + variablesDinamicas['txt_hgi_' + reporteKey + '_Reporte'], type: 'GET',
            headers:
            {
                'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
            },
            success: function (datos) {

                try {
                    $("#" + reporteKey + "_FilterBuilder").dxFilterBuilder('instance').option('value', null);
                } catch (e) { }

                try {
                    $("#" + reporteKey + "_FilterBuilderAgrupacion").dxFilterBuilder('instance').option('value', null);
                } catch (e) { }




                datos.forEach(c => {
                    if (c.lookup) {
                        c.lookup = procesarLookup(c.lookup);
                    }
                });

                datos = patchDateFields(datos);

                DevExpress.localization.locale('es');

                $("#" + reporteKey + "_FilterBuilder").dxFilterBuilder({
                    fields: datos,
                    groupOperationDescriptions: {
                        and: "Donde"
                    },
                    editorOptions: {
                        type: "date",             // calendario de solo fecha
                        displayFormat: "dd/MM/yyyy",
                        dateSerializationFormat: "yyyy-MM-dd" // sin hora
                    },
                    onInitialized: function (e) {
                        $('#' + reporteKey + '_BtnAccordion').dxAccordion({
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
                    //Filtros
                    try {
                        var datos = JSON.parse(datos_item.StrPlantillaFiltros);
                    } catch (e) {

                    }

                    $("#" + reporteKey + "_FilterBuilder").dxFilterBuilder('instance').option('value', datos);

                    //Agrupaciones
                    try {
                        var agrupaciones = JSON.parse(datos_item.StrPlantillaAgrupaciones);
                        $("#" + reporteKey + "_FilterBuilderAgrupacion").dxFilterBuilder('instance').option('value', agrupaciones);
                    } catch (e) {

                    }





                }

            }, error: function (error) {
                LoadSwalBasic("error", "Error en el proceso de consulta", error.responseText, 'btn-danger', 'Aceptar');
            }
        });

        //Consultar los campos del reporte        
        $.ajax({
            url: sessionStorage.getItem("RutaServicios") + '/api/ReportesCampos/ObtenerCamposdelReporte?reporte=' + variablesDinamicas['txt_hgi_' + reporteKey + '_Reporte'], type: 'GET',
            headers:
            {
                'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
            },
            success: function (datos) {

                try {
                    //Se agregan los campos a la lista para seleccionar el campo por el que desean sumar en la agrupacion					
                    $("#" + reporteKey + "_GridReportes").dxDataGrid({
                        columns: datos.Lista_Columna,
                        summary: datos.summary
                    });

                } catch (e) { }


                variablesDinamicas[reporteKey + '_ActualizarCamposAgrupacion']();


            }, error: function (error) {
                LoadSwalBasic("error", "Error en el proceso de consulta", error.responseText, 'btn-danger', 'Aceptar');
            }
        });

        //variablesDinamicas[reporteKey + '_CargarPlantillasReporte']();

    }



    variablesDinamicas[reporteKey + '_ActualizarCamposAgrupacion'] = function () {
        //***********************************************************
        // Panel de Agrupación
        variablesDinamicas['txt_hgi_' + reporteKey + '_AgrupacionReporte'] = "(SELECT NULL)";

        const initialFilter = ["Campos", "anyof", []];

        // Obtener la key del sessionStorage (ajústala al reporte que corresponda)
        const gridKey = reporteKey + "-dx-widget-gallery-data-grid-storing";

        // Recuperar columnas guardadas por DevExtreme
        const gridConfig = JSON.parse(sessionStorage.getItem(gridKey));
        const columnas = gridConfig.columns;
        if (columnas != undefined) {
            // 🔹 Filtrar columnas que estén visibles y que NO sean de tipo number
            const columnasFiltradas = columnas.filter(c =>
                c.visible !== false && c.dataType !== "number"
            );


            // 🔹 Construir fields: si tiene summaryType => usar dataType "number"
            const fields = columnasFiltradas.map(c => {

                return {
                    dataField: c.dataField,
                    caption: c.caption || c.name,
                };
            });

            // Campo virtual de agrupación
            fields.push({
                dataField: "Campos",
                caption: "Agrupar Por",
                dataType: "string",
                filterOperations: ["anyof"]
            });

            // Captions para TagBox
            const campos = fields.map(f => f.caption);


            $("#" + reporteKey + "_FilterBuilderAgrupacion").dxFilterBuilder({
                fields: fields,
                groupOperationDescriptions: {
                    and: ""
                },
                maxGroupLevel: 0,
                groupOperations: ['and'],
                value: initialFilter,
                allowHierarchicalFields: false,
                allowEmptyFilter: false,

                onInitialized: function (e) {
                    $('#' + reporteKey + '_BtnAccordionAgrupacion').dxAccordion({
                        selectedIndex: -1,
                    });

                    const v = e.component.option("value");
                    if (v) e.component.option("value", normalizeFilterDates(v, fields));
                },

                customOperations: [{
                    name: "anyof",
                    caption: "Campos",
                    hasValue: true,
                    calculateFilterExpression(value, field) {
                        if (!Array.isArray(value) || !value.length) return null;
                        const expr = [];
                        value.forEach((caption, i) => {
                            const campo = columnas.find(c => c.caption === caption);
                            if (campo) {
                                if (i) expr.push("or");
                                expr.push([campo.dataField, "=", true]);
                            }
                        });


                        return expr;
                    },
                    editorTemplate(conditionInfo) {
                        const wrapper = $("<div>");


                        // Obtener la key del sessionStorage (ajústala al reporte que corresponda)
                        const gridKey = reporteKey + "-dx-widget-gallery-data-grid-storing";

                        // Recuperar columnas guardadas por DevExtreme
                        const gridConfig = JSON.parse(sessionStorage.getItem(gridKey));
                        const columnas = gridConfig.columns;
                        if (columnas != undefined) {
                            // 🔹 Filtrar columnas que estén visibles y que NO sean de tipo number
                            const columnasFiltradas = columnas.filter(c =>
                                c.visible !== false && c.dataType !== "number"
                            );


                            // 🔹 Construir fields: si tiene summaryType => usar dataType "number"
                            var fields = columnasFiltradas.map(c => {

                                return {
                                    dataField: c.dataField,
                                    caption: c.caption || c.name,
                                };
                            });

                            // Campo virtual de agrupación
                            fields.push({
                                dataField: "Campos",
                                caption: "Agrupar Por",
                                filterOperations: ["anyof"]
                            });

                            // Captions para TagBox


                        }

                        const campos = fields.map(f => f.caption);


                        var columnasFiltradas2 = campos.filter(c => c !== "Agrupar Por");

                        // TagBox dinámico
                        const $tagbox = $("<div>").appendTo(wrapper).dxTagBox({
                            items: columnasFiltradas2,
                            value: conditionInfo.value || [],
                            placeholder: "📋 Seleccione uno o varios… ▼",
                            searchEnabled: true,
                            showSelectionControls: true,
                            multiline: true,
                            onValueChanged(e) {

                                list.option("items", e.value || []);
                                conditionInfo.setValue(e.value?.length ? e.value : null);
                                if (e.value?.length) {
                                    $list.show();
                                } else {
                                    $list.hide();
                                }
                            }
                        });

                        // Lista ordenable
                        const $list = $("<div>").addClass("sortable-list").appendTo(wrapper);
                        const list = $list.dxList({
                            items: conditionInfo.value || [],
                            selectionMode: "none"
                        }).dxList("instance");

                        $list.dxSortable({
                            filter: ".dx-list-item",
                            dragDirection: "vertical",
                            onReorder(e) {
                                const items = list.option("items");
                                const item = items.splice(e.fromIndex, 1)[0];
                                items.splice(e.toIndex, 0, item);
                                list.option("items", items);
                                $tagbox.dxTagBox("instance").option("value", items);
                                conditionInfo.setValue(items);
                            }
                        });

                        if (!(conditionInfo.value && conditionInfo.value.length)) {
                            $list.hide();
                        }

                        return wrapper;
                    }
                }],

                onValueChanged(e) {
                    variablesDinamicas['txt_hgi_' + reporteKey + '_AgrupacionReporte'] = "(SELECT NULL)";

                    // Siempre forzar a tener solo UNA condición
                    if (Array.isArray(e.value)) {
                        let condition = e.value;
                        if (Array.isArray(condition[0])) {
                            condition = condition[0];
                        }
                        e.component.option("value", condition);
                    }

                    const value = e.component.option("value") || [];

                    // Verificar que tenga al menos 3 elementos y que el tercero sea un array
                    const captions = (Array.isArray(value) && value.length > 2 && Array.isArray(value[2]))
                        ? value[2]
                        : [];

                    const ordenArray = captions.map((caption, idx) => {
                        const campo = columnas.find(c => c.caption === caption);
                        return {
                            field: campo ? campo.dataField : caption,
                            groupIndex: idx
                        };
                    });

                    variablesDinamicas['txt_hgi_' + reporteKey + '_AgrupacionReporte'] = JSON.stringify(ordenArray).replace(/"/g, "'");
                }

            });
        }
        //***********************************************************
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





    variablesDinamicas[reporteKey + '_ActivarAutoguardado'] = function () {
        if (variablesDinamicas['txt_hgi_' + reporteKey + '_Plantilla'] != undefined) {
            SrvPlantillasReportes.ConsultarCamposPlantilla(variablesDinamicas['txt_hgi_' + reporteKey + '_IdSeguridad'], variablesDinamicas['txt_hgi_' + reporteKey + '_Plantilla'], variablesDinamicas['txt_hgi_' + reporteKey + '_Tipo_Reporte'], false).then(function (filtros_columnas) {

                //$('#wait').hide();
                sessionStorage.setItem(reporteKey + '-dx-widget-gallery-data-grid-storing', filtros_columnas);

                if (variablesDinamicas['txt_hgi_' + reporteKey + '_paginacionReporte'] == false) {
                    $("#" + reporteKey + "_GridReportes").addClass("GridReportes");
                } else {
                    $("#" + reporteKey + "_GridReportes").removeClass("GridReportes");
                }

                gridDatos = $("#" + reporteKey + "_GridReportes").dxDataGrid({

                    calculateSortValue: function (row) {
                        return row.HeadingSortValue;
                    },
                    //dataSource: null,
                    filterRow: {
                        visible: true,
                        applyFilter: 'auto'
                    },
                    grouping: {
                        //autoExpandAll: !$('#ckkcontraerresultados" + reporteKey + "').dxCheckBox('instance').option('value')
                    },
                    stateStoring: {
                        savingTimeout: 10,
                        enabled: true,
                        type: "custom",
                        customLoad: function () {
                            try {

                                if (sessionStorage.getItem(reporteKey + '-dx-widget-gallery-data-grid-storing') == "" || sessionStorage.getItem(reporteKey + '-dx-widget-gallery-data-grid-storing') == undefined) {
                                    return '';
                                } else {
                                    return JSON.parse(sessionStorage.getItem(reporteKey + '-dx-widget-gallery-data-grid-storing'));
                                }

                            } catch (e) {

                            }
                        },
                        customSave: function (state) {
                            sessionStorage.setItem(reporteKey + '-dx-widget-gallery-data-grid-storing', JSON.stringify(state));
                            var storedState = JSON.parse(sessionStorage.getItem(reporteKey + '-dx-widget-gallery-data-grid-storing')) || {};
                            storedState.expandedRowKeys = variablesDinamicas['expandedRowKeys_' + reporteKey];
                            sessionStorage.setItem(reporteKey + '-dx-widget-gallery-data-grid-storing', JSON.stringify(storedState));
                        }
                    },
                    groupPanel: {
                        allowColumnDragging: true,
                        visible: true
                    },
                    columnResizingMode: "widget",
                    columnAutoWidth: false,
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
                        preloadEnabled: false,
                        renderAsync: false,
                        useNative: false,
                        mode: (variablesDinamicas['txt_hgi_' + reporteKey + '_paginacionReporte'] == false) ? 'virtual' : 'standard',
                    },
                    columnChooser: {
                        enabled: true,
                        allowSearch: true,
                        mode: "select",
                        title: "Selector de columnas"
                    },
                    onOptionChanged: function (e) {
                        if (e.fullName.indexOf("columns[") === 0 && e.fullName.indexOf(".visible") > -1) {
                            variablesDinamicas[reporteKey + '_ActualizarCamposAgrupacion']();
                        }

                    },
                    "export": {
                        enabled: true,
                        fileName: "Reporte",
                        id: reporteKey + "_BtnExportar",
                        allowExportSelectedData: false, texts: { exportAll: "Exportar a Excel" }
                    },
                    //searchPanel: {
                    //    visible: true,
                    //},
                    paging: {
                        pageSize: (variablesDinamicas['txt_hgi_' + reporteKey + '_paginacionReporte'] == false) ? 20000000 : 20,
                    },
                    pager: {
                        showPageSizeSelector: (variablesDinamicas['txt_hgi_' + reporteKey + '_paginacionReporte'] == false) ? false : true,
                        allowedPageSizes: [20, 50, 100],
                        showInfo: (variablesDinamicas['txt_hgi_' + reporteKey + '_paginacionReporte'] == false) ? false : true
                    },
                    onToolbarPreparing: function (e) {
                        e.toolbarOptions.items.unshift(
                            {
                                location: "after",
                                template: function () {
                                    var $container = $("<div>").addClass("dx-toolbar-item");

                                    // Crear la imagen GIF de carga
                                    var $loadingGif = $("<img>")
                                        .attr("src", "../../assets/img/LoadingERP.gif") // Asegúrate de que la ruta es accesible
                                        .attr("id", reporteKey + "_loading-indicator")
                                        .attr("title", "Buscando mas registros...")
                                        .css({
                                            width: "24px",
                                            height: "24px",
                                            display: "none", // Se ocultará inicialmente
                                            marginRight: "10px"
                                        });

                                    // Añadir el GIF al contenedor
                                    $container.append($loadingGif);
                                    return $container;
                                }
                            },

                            {
                                location: "after",
                                locateInMenu: "auto",
                                widget: "dxCheckBox",
                                options: {
                                    text: 'Paginación',
                                    visible: true,
                                    value: variablesDinamicas['txt_hgi_' + reporteKey + '_paginacionReporte'],
                                    onValueChanged: function (data) {
                                        variablesDinamicas['txt_hgi_' + reporteKey + '_paginacionReporte'] = data.value;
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
                                    value: false,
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

    variablesDinamicas[reporteKey + '_CargarPlantilla'] = function (datos_item) {

        try {
            var datos = JSON.parse(datos_item.StrPlantillaFiltros);
        } catch (e) {

        }

        $("#" + reporteKey + "_FilterBuilder").dxFilterBuilder('instance').option('value', datos);

        $("#" + reporteKey + "_GridReportes").dxDataGrid({ dataSource: '' });

        variablesDinamicas[reporteKey + '_LimpiarConsulta']();

        gridDatos.clearSorting();
        gridDatos.clearGrouping();
        gridDatos.clearFilter();
        gridDatos.clearSelection();

    }

    $("#" + reporteKey + "_BtnGenerar").dxButton({
        stylingMode: "contained",
        text: "Generar",
        type: "success",
        width: 120,
        onClick: function (e) {


            variablesDinamicas['txt_hgi_' + reporteKey + '_Cargando_Datos'] = true;
            //// Obtener el objeto almacenado en sessionStorage
            //var storedConfig = sessionStorage.getItem(reporteKey + '-dx-widget-gallery-data-grid-storing')

            var ordenJson = '';
            //if (storedConfig && storedConfig != "{}") {

            //    var gridInstance = $("#" + reporteKey + "_GridReportes").dxDataGrid("instance");

            //    var groupedColumns = gridInstance.getVisibleColumns()
            //     .filter(col => col.groupIndex !== undefined)
            //     .map(col => ({
            //         field: col.dataField,
            //         groupIndex: col.groupIndex
            //     }));

            //    // Convertir a JSON y codificar la URL
            //    var ordenJson = encodeURIComponent(JSON.stringify(groupedColumns));
            //}


            try {
                // 1. Leer desde sessionStorage
                const raw = sessionStorage.getItem(reporteKey + '-dx-widget-gallery-data-grid-storing');

                // 2. Parsear JSON
                const stored = JSON.parse(raw);

                // 3. Obtener columnas (pueden tener groupIndex, sortOrder)
                const columnas = stored.columns || [];

                // 4. Filtrar y ordenar
                const columnasOrdenadas = columnas
                    .filter(col => col.groupIndex !== undefined || col.sortOrder !== undefined)
                    .sort((a, b) => {
                        // Ordenar primero por groupIndex
                        if (a.groupIndex !== undefined && b.groupIndex !== undefined) {
                            return a.groupIndex - b.groupIndex;
                        }
                        if (a.groupIndex !== undefined) return -1;
                        if (b.groupIndex !== undefined) return 1;

                        // Luego por sortIndex si existe
                        if (a.sortIndex !== undefined && b.sortIndex !== undefined) {
                            return a.sortIndex - b.sortIndex;
                        }
                        if (a.sortIndex !== undefined) return -1;
                        if (b.sortIndex !== undefined) return 1;

                        return 0;
                    })
                    .map(col => ({
                        field: col.dataField,
                        groupIndex: col.groupIndex,
                        sortOrder: col.sortOrder,
                        sortIndex: col.sortIndex
                    }));


                ordenJson = encodeURIComponent(JSON.stringify(columnasOrdenadas));
            } catch (e) {

            }

            variablesDinamicas['txt_hgi_' + reporteKey + '_Documentos'] = [];
            variablesDinamicas['txt_hgi_' + reporteKey + '_AlmacenDocumentos'] = new DevExpress.data.ArrayStore({
                //key: "StrIdSeguridad",
                data: variablesDinamicas['txt_hgi_' + reporteKey + '_Documentos']
            });

            CantRegCargados = 1;



            variablesDinamicas[reporteKey + '_LimpiarConsulta']();
            //variablesDinamicas[reporteKey + '_ActivarAutoguardado']();

            variablesDinamicas[reporteKey + '_GenerarReporte'](ordenJson, 20);

            /*sessionStorage.setItem(reporteKey + '-dx-widget-gallery-data-grid-storing', '{}');*/
        }
    });

    // Convierte fechas en todo el árbol (objetos/arrays) a ISO o a "yyyy-MM-dd HH:mm:ss"
    function normalizeDates(node, toSql = false) {
        if (node == null) return node;

        if (node instanceof Date) {
            return toSql ? toSqlDateTime(node) : node.toISOString();
        }

        if (Array.isArray(node)) return node.map(n => normalizeDates(n, toSql));

        if (typeof node === "object") {
            const o = {};
            for (const k in node) o[k] = normalizeDates(node[k], toSql);
            return o;
        }

        return node;
    }

    function toSqlDateTime(d) {
        const pad = n => String(n).padStart(2, "0");
        //return `${d.getFullYear()}-${pad(d.getMonth() + 1)}-${pad(d.getDate())} ${pad(d.getHours())}:${pad(d.getMinutes())}:${pad(d.getSeconds())}`;
        return `${d.getFullYear()}-${pad(d.getMonth() + 1)}-${pad(d.getDate())}`;
    }

    // Si tus variables dinámicas guardan string/Date indistinto, esto las normaliza
    function normalizeMaybeDate(v, toSql = false) {
        if (!v) return v;
        const d = (v instanceof Date) ? v : new Date(v);
        if (isNaN(d.getTime())) return v;
        return toSql ? toSqlDateTime(d) : d.toDateString();
    }


    //Metodo que consulta los datos del reporte en la api, la primera vez que seleccionan el boton de generar
    variablesDinamicas[reporteKey + '_GenerarReporte'] = function (ordenJson, cantidad) {
        if (variablesDinamicas['txt_hgi_' + reporteKey + '_Reporte'] != undefined && variablesDinamicas['txt_hgi_' + reporteKey + '_Reporte'] != "") {
            //const parametros = $("#" + reporteKey + "_FilterBuilder").dxFilterBuilder('instance').option('value');

            const fb = $("#" + reporteKey + "_FilterBuilder").dxFilterBuilder('instance');
            let parametros = fb.option('value');        // arreglo del FilterBuilder
            const toSql = false; // pon true si prefieres "yyyy-MM-dd HH:mm:ss" en vez de ISO

            // 1) Normaliza fechas dentro del filtro dinámico
            parametros = normalizeDates(parametros, toSql);


            var tipo_fecha = variablesDinamicas['txt_hgi_Tipo_Fecha_Reporte_' + reporteKey];

            try {
                if (datos_item.IntTipoFiltro == 1 && tipo_fecha == "Periodo") {
                    tipo_fecha = 'AñoPeriodo';
                }

                if (datos_item.IntTipoFiltro == 2) {
                    tipo_fecha = 'Ninguno';
                }
            } catch (e) {

            }

            generar_analytics('reporte', 'generar " + reporteKey + "');
            $('#wait').show();

            // Obtén las columnas visibles del grid que no sean de tipo number
            var gridInstance = $("#" + reporteKey + "_GridReportes").dxDataGrid("instance");
            var columnasVisibles = gridInstance.getVisibleColumns()
                .filter(col => col.dataType !== "number");

            // Construye el array de agrupación
            var agrupacionArray = columnasVisibles.map((col, idx) => ({
                field: col.dataField,
                groupIndex: idx
            }));

            // Convierte a JSON y codifica para la URL
            var ordenJson = encodeURIComponent(JSON.stringify(agrupacionArray));

            // Construir la URL con los parámetros
            var urlApi = sessionStorage.getItem("RutaServicios") + '/api/Reportes/ConsultarPag?' +
                'parametros=' + parametros +
                '&tipo_fecha=' + tipo_fecha +
                '&fecha_desde=' + variablesDinamicas['txt_hgi_Fecha_Desde_Reporte_' + reporteKey] +
                '&fecha_hasta=' + variablesDinamicas['txt_hgi_Fecha_Hasta_Reporte_' + reporteKey] +
                '&reporte=' + variablesDinamicas['txt_hgi_' + reporteKey + '_Reporte'] +
                '&visor_gerencial=false' +
                '&groupby=' + ordenJson + // ordenJson 👈 Ahora enviamos el JSON de orden
                '&desde=' + CantRegCargados +
                '&cantidad=' + cantidad;

            // Llamada a la API
            $.ajax({
                url: urlApi,
                type: 'GET',
                headers: {
                    'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                },
                success: function (datos) {



                    //variablesDinamicas[reporteKey + '_LimpiarConsulta']();
                    //variablesDinamicas[reporteKey + '_ActivarAutoguardado']();

                    if (variablesDinamicas['txt_hgi_' + reporteKey + '_Plantilla'] != "" && variablesDinamicas['txt_hgi_' + reporteKey + '_Plantilla'] != undefined) {
                        //SrvPlantillasReportes.ConsultarCamposPlantilla(variablesDinamicas['txt_hgi_' + reporteKey + '_IdSeguridad'], variablesDinamicas['txt_hgi_' + reporteKey + '_Plantilla'], variablesDinamicas['txt_hgi_' + reporteKey + '_Tipo_Reporte']).then(function (filtros_columnas) {
                        //$('#wait').hide();
                        filtros_columnas = sessionStorage.getItem(reporteKey + '-dx-widget-gallery-data-grid-storing');
                        if (CantRegCargados == 1) {
                            variablesDinamicas[reporteKey + '_ConsultaDatos'](datos.data, filtros_columnas);
                        }
                        //});

                        var resultado = JSON.parse(datos.data);
                        CantRegCargados += resultado.length;

                        if (datos.data != "[]") {
                            cargarDocumentos(JSON.parse(datos.data));
                            variablesDinamicas[reporteKey + '_GenerarReportePag'](datos.sql, datos.orderby, CantRegCargados, 50000);
                        } else {
                            variablesDinamicas['txt_hgi_' + reporteKey + '_Cargando_Datos'] = false;
                            $('#wait').hide();
                            $("#" + reporteKey + "_loading-indicator").hide();
                        }

                    } else {
                        variablesDinamicas['txt_hgi_' + reporteKey + '_Cargando_Datos'] = false;
                        $('#wait').hide();
                        $("#" + reporteKey + "_loading-indicator").hide();
                        variablesDinamicas[reporteKey + '_ConsultaDatos'](datos.data, '');
                    }

                }, error: function (error) {
                    variablesDinamicas['txt_hgi_' + reporteKey + '_Cargando_Datos'] = false;
                    $('#wait').hide();
                    $("#" + reporteKey + "_loading-indicator").hide();
                    LoadSwalBasic("error", "Error en el proceso de consulta", error.responseText, 'btn-btn-danger', 'Aceptar');
                }
            });
        } else {

            LoadSwalBasic('error', 'Notificación', "Debe seleccionar un reporte ", 'btn btn-danger', 'Aceptar');
        }

        $("#" + reporteKey + "_GenerarPdf").dxButton({ visible: true });

    }

    //Metodo que se usa para consulta de manera paginada
    variablesDinamicas[reporteKey + '_GenerarReportePag'] = function (sql, ordenJson, CantRegCargados, cantidad) {

        // Construir la URL con los parámetros
        var urlApi = sessionStorage.getItem("RutaServicios") + '/api/Reportes/ConsultarSoloPag';

        var requestData = {
            sql: sql,
            orden: ordenJson,
            desde: CantRegCargados,
            cantidad: cantidad
        };

        // Llamada a la API usando POST
        $.ajax({
            url: urlApi,
            type: 'POST', // Cambiamos de GET a POST
            contentType: "application/json",
            data: JSON.stringify(requestData), // Enviamos el Base64 en el cuerpo
            headers: {
                'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
            },
            success: function (datos) {


                var resultado = JSON.parse(datos);
                CantRegCargados += resultado.length;

                if (datos != "[]") {

                    cargarDocumentos(JSON.parse(datos));
                    variablesDinamicas[reporteKey + '_GenerarReportePag'](sql, ordenJson, CantRegCargados, cantidad);
                } else {
                    variablesDinamicas['txt_hgi_' + reporteKey + '_Cargando_Datos'] = false;
                    $("#" + reporteKey + "_loading-indicator").hide();
                    $('#wait').hide();
                }
            },
            error: function (error) {
                variablesDinamicas['txt_hgi_' + reporteKey + '_Cargando_Datos'] = false;
                $('#wait').hide();
                $("#" + reporteKey + "_loading-indicator").hide();
                LoadSwalBasic("error", "Error en el proceso de consulta", error.responseText, 'btn-btn-danger', 'Aceptar');
            }
        });


    }









    let isSorted = false;

    function restoreExpandedRowKeys(grid, expandedRowKeys) {
        $('#wait').show();
        expandedRowKeys.forEach(function (key) {
            grid.expandRow(key);
        });
    }

    function groupCellTemplate(element, info) {
        var conteo;

        if (info.data.items) {
            conteo = info.data.items.length
        } else {
            conteo = info.data.collapsedItems.length
        }

        element.text(info.text + '  (' + conteo + ')');
    }

    function groupCellTemplatePaginado(element, info) {
        element.text(info.text);
    }


    //Carga las empresas al array
    function cargarDocumentos(data) {

        if (data != "") {
            data.forEach(function (d) {
                Documentos = d;
                try {
                    variablesDinamicas['txt_hgi_' + reporteKey + '_AlmacenDocumentos'].push([{ type: "insert", data: Documentos }]);
                } catch (e) {
                }
            });
        }
    }

    variablesDinamicas[reporteKey + '_ConsultaDatos'] = function (datos, filtros_columnas) {

        variablesDinamicas['expandedRowKeys_' + reporteKey] = [];

        sessionStorage.setItem(reporteKey + '-dx-widget-gallery-data-grid-storing', filtros_columnas);

        if (variablesDinamicas['txt_hgi_' + reporteKey + '_paginacionReporte'] == false) {
            $("#" + reporteKey + "_GridReportes").addClass("GridReportes");
        } else {
            $("#" + reporteKey + "_GridReportes").removeClass("GridReportes");
        }

        gridDatos = $("#" + reporteKey + "_GridReportes").dxDataGrid({
            calculateSortValue: function (row) {

                return row.HeadingSortValue;
            },
            //dataSource: JSON.parse(datos),
            dataSource: {
                store: variablesDinamicas['txt_hgi_' + reporteKey + '_AlmacenDocumentos'],
                reshapeOnPush: true
            },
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

                if (variablesDinamicas['txt_hgi_' + reporteKey + '_Cargando_Datos']) {
                    $("#" + reporteKey + "_loading-indicator").show();
                } else {
                    $("#" + reporteKey + "_loading-indicator").hide();
                }

                var columns_storage;
                if (sessionStorage.getItem(reporteKey + '-dx-widget-gallery-data-grid-storing')) {
                    try {
                        if (!isSorted) {
                            setTimeout(function () {
                                columns_storage = JSON.parse(sessionStorage.getItem(reporteKey + '-dx-widget-gallery-data-grid-storing')).columns;
                                const result = columns_storage ? columns_storage.find(obj => obj.hasOwnProperty('sortOrder') && !obj.hasOwnProperty('groupIndex')) : null;
                                const result_group = columns_storage ? columns_storage.find(obj => obj.hasOwnProperty('groupIndex')) : null;
                                if (result) {
                                    if (result_group) {
                                        $('#wait').show();
                                        $("#" + reporteKey + "_GridReportes").dxDataGrid({
                                            stateStoring: {
                                                savingTimeout: 10,
                                                enabled: true,
                                                type: "custom",
                                                customLoad: function () {
                                                    try {
                                                        if (sessionStorage.getItem(reporteKey + '-dx-widget-gallery-data-grid-storing') == "" || sessionStorage.getItem(reporteKey + '-dx-widget-gallery-data-grid-storing') == undefined) {
                                                            return '';
                                                        } else {
                                                            return JSON.parse(sessionStorage.getItem(reporteKey + '-dx-widget-gallery-data-grid-storing'));
                                                        }
                                                    } catch (e) {
                                                    }
                                                },
                                                customSave: function (state) {
                                                    sessionStorage.setItem(reporteKey + '-dx-widget-gallery-data-grid-storing', JSON.stringify(state));
                                                    var storedState = JSON.parse(sessionStorage.getItem(reporteKey + '-dx-widget-gallery-data-grid-storing')) || {};
                                                    storedState.expandedRowKeys = variablesDinamicas['expandedRowKeys_' + reporteKey];
                                                    sessionStorage.setItem(reporteKey + '-dx-widget-gallery-data-grid-storing', JSON.stringify(storedState));
                                                }
                                            },
                                            sortByGroupSummaryInfo: [{
                                                summaryItem: result.dataField,
                                                sortOrder: result.sortOrder
                                            }]
                                        });
                                        isSorted = true;
                                    } else {
                                        e.component.columnOption(result.dataField, "sortOrder", result.sortOrder);
                                    }
                                }
                            }, 20)
                        }
                    } catch (e) {
                    }
                    try {
                        variablesDinamicas['expandedRowKeys_' + reporteKey] = JSON.parse(sessionStorage.getItem(reporteKey + '-dx-widget-gallery-data-grid-storing')).expandedRowKeys ? JSON.parse(sessionStorage.getItem(reporteKey + '-dx-widget-gallery-data-grid-storing')).expandedRowKeys : [];
                    } catch (e) {
                    }
                    setTimeout(function () {
                        restoreExpandedRowKeys(e.component, variablesDinamicas['expandedRowKeys_' + reporteKey]);
                        $('#wait').hide();
                    }, 2000)
                }
            },
            onOptionChanged: function (e) {

                if (e.fullName.includes('.sortOrder')) {
                    $('#wait').show();
                    setTimeout(function () {

                        let regex = /\[(\d+)\]/;
                        let match = regex.exec(e.fullName);
                        let i = match[1];
                        let columns = $("#" + reporteKey + "_GridReportes").dxDataGrid('instance').option('columns');
                        let columna = columns[i];
                        let columns_storage = JSON.parse(sessionStorage.getItem(reporteKey + '-dx-widget-gallery-data-grid-storing')).columns;

                        const result = columns_storage.find(obj => obj.hasOwnProperty('groupIndex'));


                        if (result) {
                            $("#" + reporteKey + "_GridReportes").dxDataGrid({
                                stateStoring: {
                                    savingTimeout: 10,
                                    enabled: true,
                                    type: "custom",
                                    customLoad: function () {
                                        try {

                                            if (sessionStorage.getItem(reporteKey + '-dx-widget-gallery-data-grid-storing') == "" || sessionStorage.getItem(reporteKey + '-dx-widget-gallery-data-grid-storing') == undefined) {
                                                return '';
                                            } else {
                                                return JSON.parse(sessionStorage.getItem(reporteKey + '-dx-widget-gallery-data-grid-storing'));
                                            }

                                        } catch (e) {

                                        }
                                    },
                                    customSave: function (state) {
                                        sessionStorage.setItem(reporteKey + '-dx-widget-gallery-data-grid-storing', JSON.stringify(state));
                                        var storedState = JSON.parse(sessionStorage.getItem(reporteKey + '-dx-widget-gallery-data-grid-storing')) || {};
                                        storedState.expandedRowKeys = variablesDinamicas['expandedRowKeys_' + reporteKey];
                                        sessionStorage.setItem(reporteKey + '-dx-widget-gallery-data-grid-storing', JSON.stringify(storedState));
                                    }
                                },
                                sortByGroupSummaryInfo: [{
                                    summaryItem: columna.name,
                                    sortOrder: e.value
                                }]
                            });
                        } else {
                            e.component.columnOption(columna.name, "sortOrder", e.value);
                        }
                    }, 20)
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
            onRowExpanded: function (e) {
                try {
                    var key = e.key
                    var expandstorage = (JSON.parse(sessionStorage.getItem(reporteKey + '-dx-widget-gallery-data-grid-storing')).expandedRowKeys) ? (JSON.parse(sessionStorage.getItem(reporteKey + '-dx-widget-gallery-data-grid-storing')).expandedRowKeys) : [];
                    var expandVar = variablesDinamicas['expandedRowKeys_' + reporteKey];

                    const inExpand = expandstorage.some(subarray =>
                        JSON.stringify(subarray) === JSON.stringify(key)
                    );

                    const inStorage = expandVar.some(subarray =>
                        JSON.stringify(subarray) === JSON.stringify(key)
                    );

                    if (!inExpand && !inStorage) {
                        variablesDinamicas['expandedRowKeys_' + reporteKey].push(e.key);
                        var storedState = JSON.parse(sessionStorage.getItem(reporteKey + '-dx-widget-gallery-data-grid-storing')) || {};
                        storedState.expandedRowKeys = variablesDinamicas['expandedRowKeys_' + reporteKey];
                        sessionStorage.setItem(reporteKey + '-dx-widget-gallery-data-grid-storing', JSON.stringify(storedState));
                    }
                } catch (e) {
                    $('#wait').hide();
                }
            },
            onRowCollapsed: function (e) {
                var index = variablesDinamicas['expandedRowKeys_' + reporteKey].findIndex(function (item) {
                    return JSON.stringify(item) === JSON.stringify(e.key);
                });

                if (index > -1) {
                    variablesDinamicas['expandedRowKeys_' + reporteKey].splice(index, 1);
                }

                var storedState = JSON.parse(sessionStorage.getItem(reporteKey + '-dx-widget-gallery-data-grid-storing')) || {};
                storedState.expandedRowKeys = variablesDinamicas['expandedRowKeys_' + reporteKey];
                sessionStorage.setItem(reporteKey + '-dx-widget-gallery-data-grid-storing', JSON.stringify(storedState));
            },
            onRowPrepared: function (e) {
                if (e.rowType === "group" && e.isExpanded == true) {

                    var key = e.key
                    var expandstorage = (JSON.parse(sessionStorage.getItem(reporteKey + '-dx-widget-gallery-data-grid-storing')).expandedRowKeys) ? (JSON.parse(sessionStorage.getItem(reporteKey + '-dx-widget-gallery-data-grid-storing')).expandedRowKeys) : [];
                    var expandVar = variablesDinamicas['expandedRowKeys_' + reporteKey];

                    const inExpand = expandstorage.some(subarray =>
                        JSON.stringify(subarray) === JSON.stringify(key)
                    );

                    const inStorage = expandVar.some(subarray =>
                        JSON.stringify(subarray) === JSON.stringify(key)
                    );

                    if (!inExpand && !inStorage) {
                        variablesDinamicas['expandedRowKeys_' + reporteKey].push(e.key);
                        var storedState = JSON.parse(sessionStorage.getItem(reporteKey + '-dx-widget-gallery-data-grid-storing')) || {};
                        storedState.expandedRowKeys = variablesDinamicas['expandedRowKeys_' + reporteKey];
                        sessionStorage.setItem(reporteKey + '-dx-widget-gallery-data-grid-storing', JSON.stringify(storedState));
                    }
                }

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
                preloadEnabled: false,
                renderAsync: false,
                useNative: false,
                mode: (variablesDinamicas['txt_hgi_' + reporteKey + '_paginacionReporte'] == false) ? 'virtual' : 'standard',
            },
            columnChooser: {
                enabled: true,
                allowSearch: true,
                mode: "select",
                title: "Selector de columnas"
            },
            onOptionChanged: function (e) {
                if (e.fullName.indexOf("columns[") === 0 && e.fullName.indexOf(".visible") > -1) {
                    variablesDinamicas[reporteKey + '_ActualizarCamposAgrupacion']();
                }

            },
            "export": {
                enabled: true,
                fileName: "Reporte",
                id: reporteKey + "_BtnExportar",
                allowExportSelectedData: false, texts: { exportAll: "Exportar a Excel" }
            },
            //searchPanel: {
            //    visible: true,
            //},
            paging: {
                pageSize: (variablesDinamicas['txt_hgi_' + reporteKey + '_paginacionReporte'] == false) ? 20000000 : 20,
            },
            pager: {
                showPageSizeSelector: (variablesDinamicas['txt_hgi_' + reporteKey + '_paginacionReporte'] == false) ? false : true,
                allowedPageSizes: [20, 50, 100, 1000],
                showInfo: (variablesDinamicas['txt_hgi_' + reporteKey + '_paginacionReporte'] == false) ? false : true
            },
            onToolbarPreparing: function (e) {
                e.toolbarOptions.items.unshift(
                    {
                        location: "after",
                        template: function () {
                            var $container = $("<div>").addClass("dx-toolbar-item");

                            // Crear la imagen GIF de carga
                            var $loadingGif = $("<img>")
                                .attr("src", "../../assets/img/LoadingERP.gif") // Asegúrate de que la ruta es accesible
                                .attr("id", reporteKey + "_loading-indicator")
                                .attr("title", "Buscando mas registros...")
                                .css({
                                    width: "24px",
                                    height: "24px",
                                    display: "none", // Se ocultará inicialmente
                                    marginRight: "10px"
                                });

                            // Añadir el GIF al contenedor
                            $container.append($loadingGif);
                            return $container;
                        }
                    },
                    //{
                    //    location: "after",
                    //    widget: "dxButton",
                    //    options: {
                    //        icon: "exportpdf",
                    //        text: "Exportar a PDF",
                    //        visible: true,
                    //        onClick() {

                    //            // ---- Datos de cabecera ----
                    //            const lista_empresas = JSON.parse(sessionStorage.getItem("ListadoEmpresas"));
                    //            const datos_usuario = JSON.parse(sessionStorage.getItem("DatosUsuario"));
                    //            let empresa = "", IntPeriodoAd = "", IntAnoAd = "", StrNit = "", StrTipoId = "";

                    //            if (lista_empresas && datos_usuario) {
                    //                IntPeriodoAd = datos_usuario[0].IntPeriodoAd;
                    //                IntAnoAd = datos_usuario[0].IntAnoAd;
                    //                const emp = lista_empresas.find(x => x.IntIdEmpresa === datos_usuario[0].IntEmpresaAd);
                    //                if (emp) { empresa = emp.StrEmpresa; StrNit = emp.StrNit; StrTipoId = emp.StrTipoId; }
                    //            }

                    //            const grid = e.component;

                    //            // (Opcional) exportar todas las visibles
                    //            const visibles = grid.getVisibleRows();
                    //            grid.selectRowsByIndexes(visibles.map((r, i) => i), true);

                    //            // ---- jsPDF en puntos (pt) ----
                    //            const orientacion = ($("#" + reporteKey + "_Orientacion").dxCheckBox("instance").option("value")) ? "landscape" : "portrait";
                    //            const doc = new jsPDF({ orientation: orientacion, unit: "pt", format: "a4" });

                    //            // Si tus márgenes vienen en mm desde UI, conviértelos a pt
                    //            const mmToPt = (mm) => (mm || 0) * 72 / 25.4;

                    //            const mLeftPt = mmToPt($("#" + reporteKey + "_MargenIzquierdo").dxNumberBox("instance").option("value"));
                    //            const mRightPt = mmToPt($("#" + reporteKey + "_MargenDerecho").dxNumberBox("instance").option("value"));
                    //            const GRID_TOP_PT = mmToPt(40);     // ← Altura total reservada para el encabezado del reporte
                    //            //    (ajústalo según tu logo/títulos). El grid SIEMPRE
                    //            //    arrancará debajo de este margen en TODAS las páginas.

                    //            // Para no pintar el header más de una vez por página
                    //            const pagesWithHeader = new Set();
                    //            let logoBase64 = "";

                    //            // ===== Paginación =====
                    //            const TOTAL_PAGES_EXP = "{Pº7}";
                    //            let canUseTotal = false;
                    //            try { canUseTotal = typeof doc.putTotalPages === "function"; } catch { canUseTotal = false; }

                    //            function drawHeaderForPage(pageNumber) {
                    //                if (pagesWithHeader.has(pageNumber)) return;
                    //                pagesWithHeader.add(pageNumber);

                    //                const pageW = doc.internal.pageSize.getWidth();

                    //                // Fuente/tamaño desde UI
                    //                const fontName = $("#" + reporteKey + "_Fuente").dxSelectBox("instance").option("value") || "helvetica";
                    //                const fz = +($("#" + reporteKey + "_Tamanio").dxTextBox("instance").option("value") || 10);
                    //                doc.setFont(fontName, "normal");
                    //                doc.setFontSize(fz);
                    //                doc.setTextColor(0);

                    //                // Logo
                    //                try {
                    //                    doc.addImage(logoBase64, "PNG", mLeftPt, mmToPt(10), mmToPt(30), mmToPt(15));
                    //                } catch { }

                    //                const xTitle = mLeftPt + mmToPt(35);

                    //                // Empresa y NIT
                    //                doc.text(empresa, xTitle, mmToPt(15));
                    //                doc.text(`${StrTipoId}: ${StrNit}`, xTitle, mmToPt(22));

                    //                // Título
                    //                let header = "";
                    //                try { header = $("#" + reporteKey + "_Lista_Plantillas").dxLookup("instance").option("value") || ""; } catch { }
                    //                doc.text(header, xTitle, mmToPt(29));

                    //                // Rango/Periodo/Fecha
                    //                try {
                    //                    const fecha = new Date($("#" + reporteKey + "_FechaDesde").dxDateBox("instance").option("value"));
                    //                    const yyyy = fecha.getFullYear();
                    //                    const mm = String(fecha.getMonth() + 1).padStart(2, "0");
                    //                    const dd = String(fecha.getDate()).padStart(2, "0");
                    //                    const fecha_desde = `${yyyy}-${mm}-${dd}`;

                    //                    const fecha2 = new Date($("#" + reporteKey + "_FechaDesde").dxDateBox("instance").option("value"));
                    //                    const yyyy2 = fecha2.getFullYear();
                    //                    const mm2 = String(fecha2.getMonth() + 1).padStart(2, "0");
                    //                    const dd2 = String(fecha2.getDate()).padStart(2, "0");
                    //                    const fecha_hasta = `${yyyy2}-${mm2}-${dd2}`;

                    //                    const yLinea4 = mmToPt(36);
                    //                    const radioVal = $("#" + reporteKey + "_RBFechas").dxRadioGroup("instance").option().value;
                    //                    if (radioVal === "Periodo") doc.text(`PERIODO ${IntPeriodoAd} DE ${IntAnoAd}`, xTitle, yLinea4);
                    //                    else if (radioVal === "Rango") doc.text(`ENTRE ${fecha_desde} Y ${fecha_hasta}`, xTitle, yLinea4);
                    //                    else if (radioVal === "Fecha") doc.text(`FECHA ${fecha_desde}`, xTitle, yLinea4);
                    //                    else doc.text(`PERIODO ${IntPeriodoAd} DE ${IntAnoAd}`, xTitle, yLinea4);
                    //                } catch (err) {
                    //                    console.error("Fechas header:", err);
                    //                }

                    //                // Fecha/hora arriba derecha
                    //                const now = new Date();
                    //                const formattedDate = now.toISOString().split("T")[0];
                    //                const hours = now.getHours();
                    //                const minutes = String(now.getMinutes()).padStart(2, "0");
                    //                const ampm = hours >= 12 ? "Pm" : "Am";
                    //                const hour12 = hours % 12 === 0 ? 12 : hours % 12;
                    //                const formattedTime = `${hour12}:${minutes} ${ampm}`;
                    //                doc.text(`${formattedDate}\n${formattedTime}`, pageW - mRightPt, mmToPt(18), { align: "right" });

                    //                const xRight = pageW - mRightPt;
                    //                const yDateTop = mmToPt(18);
                    //                const dateBlock = `${formattedDate}\n${formattedTime}`;
                    //                doc.text(dateBlock, xRight, yDateTop, { align: "right" });

                    //                const dateBlockH = doc.getTextDimensions(dateBlock).h;
                    //                if (canUseTotal) {
                    //                    const curr = doc.internal.getCurrentPageInfo().pageNumber;
                    //                    const yPage = yDateTop + dateBlockH + mmToPt(6);
                    //                    doc.text(`Página ${curr} de ${TOTAL_PAGES_EXP}`, xRight + 14, yPage, { align: "right" });
                    //                }

                    //                // (Opcional) línea separadora
                    //                doc.setDrawColor(220);
                    //                doc.line(mLeftPt, mmToPt(38), pageW - mRightPt, mmToPt(38));
                    //            }

                    //            SrvEmpresas.ConsultarImagen(1).then(function (data) {
                    //                logoBase64 = "data:image/png;base64," + data.Logo;

                    //                DevExpress.pdfExporter.exportDataGrid({
                    //                    jsPDFDocument: doc,
                    //                    component: grid,

                    //                    // ⬇️ La clave: usar margin en lugar de topLeft/paddingTop
                    //                    margin: { top: GRID_TOP_PT, left: mLeftPt, right: mRightPt },

                    //                    // Estilos de celdas
                    //                    customizeCell({ pdfCell, gridCell }) {
                    //                        if (!gridCell) return;

                    //                        const size = +($("#" + reporteKey + "_Tamanio").dxTextBox("instance").option("value") || 10);
                    //                        const name = $("#" + reporteKey + "_Fuente").dxSelectBox("instance").option("value") || "helvetica";
                    //                        pdfCell.font = { size, name };

                    //                        if (gridCell.rowType === "header") {
                    //                            pdfCell.backgroundColor = "#f0f0f0";
                    //                            pdfCell.textColor = "#000";
                    //                            pdfCell.font = { size, style: "bold", name };
                    //                            pdfCell.text = (pdfCell.text || "").toUpperCase();
                    //                        } else if (gridCell.rowType === "group") {
                    //                            pdfCell.backgroundColor = "#BEDFE6";
                    //                            pdfCell.font = { size, style: "bold", name };
                    //                        } else if (gridCell.rowType === "totalFooter") {
                    //                            pdfCell.font = { size, style: "bold", name };
                    //                        }
                    //                        pdfCell.borderColor = "#fafafa";
                    //                    },

                    //                    // Dibuja el encabezado UNA vez por página dentro del margen superior
                    //                    customDrawCell() {
                    //                        const page = doc.internal.getCurrentPageInfo().pageNumber;
                    //                        drawHeaderForPage(page);
                    //                    }
                    //                }).then(() => {
                    //                    try {
                    //                        if (canUseTotal) {
                    //                            doc.putTotalPages(TOTAL_PAGES_EXP);
                    //                        } else {
                    //                            const total = doc.getNumberOfPages ? doc.getNumberOfPages() : 1;
                    //                            for (let p = 1; p <= total; p++) {
                    //                                doc.setPage(p);
                    //                                const pageW = doc.internal.pageSize.getWidth();

                    //                                const now = new Date();
                    //                                const formattedDate = now.toISOString().split("T")[0];
                    //                                const hours = now.getHours();
                    //                                const minutes = String(now.getMinutes()).padStart(2, "0");
                    //                                const ampm = hours >= 12 ? "Pm" : "Am";
                    //                                const hour12 = hours % 12 === 0 ? 12 : hours % 12;
                    //                                const formattedTime = `${hour12}:${minutes} ${ampm}`;

                    //                                const xRight = pageW - mRightPt;
                    //                                const yDateTop = mmToPt(18);
                    //                                const dateBlock = `${formattedDate}\n${formattedTime}`;
                    //                                const dateBlockH = doc.getTextDimensions(dateBlock).h;
                    //                                const yPage = yDateTop + dateBlockH + mmToPt(2);
                    //                                doc.text(`Página ${p} de ${total}`, xRight, yPage, { align: "right" });
                    //                            }
                    //                        }
                    //                    } catch (e) {
                    //                        console.warn("Numeración de páginas: fallback no disponible.", e);
                    //                    }

                    //                    let nombre_archivo = "Reporte";
                    //                    try { nombre_archivo = $("#" + reporteKey + "_Lista_Plantillas").dxLookup("instance").option("value") || "Reporte"; } catch { }
                    //                    doc.save(nombre_archivo + ".pdf");
                    //                });
                    //            });
                    //        }
                    //    }
                    //},                    
                    {
                        location: "after",
                        locateInMenu: "auto",
                        widget: "dxCheckBox",
                        options: {
                            text: 'Paginación',
                            visible: true,
                            value: variablesDinamicas['txt_hgi_' + reporteKey + '_paginacionReporte'],
                            onValueChanged: function (data) {
                                variablesDinamicas['txt_hgi_' + reporteKey + '_paginacionReporte'] = data.value;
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
                            value: false,
                            onValueChanged: function (data) {
                                $('#wait').show();

                                if (data.value) {

                                    gridDatos.collapseAll();

                                    variablesDinamicas['expandedRowKeys_' + reporteKey] = [];
                                    var storedState = JSON.parse(sessionStorage.getItem(reporteKey + '-dx-widget-gallery-data-grid-storing')) || {};
                                    storedState.expandedRowKeys = variablesDinamicas['expandedRowKeys_' + reporteKey];
                                    sessionStorage.setItem(reporteKey + '-dx-widget-gallery-data-grid-storing', JSON.stringify(storedState));
                                } else {
                                    gridDatos.expandAll();
                                }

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
                )
            },
            customizeColumns: function (columns) {
                columns.forEach(function (column) {
                    //if (column.dataField == "Tercero" || column.dataField == "StrTercero") {
                    //    column.width = 350
                    //} else {
                    //    if (column.dataType == "datetime") {
                    //        column.width = 150
                    //    } else {
                    //        column.width = 120
                    //    }
                    //}
                    if (variablesDinamicas['txt_hgi_' + reporteKey + '_paginacionReporte'] == false) {
                        column.groupCellTemplate = groupCellTemplate;

                    } else {
                        column.groupCellTemplate = groupCellTemplatePaginado;
                    }
                });
            }
            //columns: cargar_columnas
            //*************************************

        }).dxDataGrid('instance');




    }

    const formatDate = (date) => {
        const d = new Date(date);
        const year = d.getFullYear();
        const month = String(d.getMonth() + 1).padStart(2, '0');
        const day = String(d.getDate()).padStart(2, '0');
        return `${year}-${month}-${day}`;
    };

    variablesDinamicas[reporteKey + '_SendStorageRequest'] = function (IdSeguridad, plantilla_usuario, tipo, dataType, method, data) {
        var deferred = new $.Deferred;
        var storageRequestSettings = {
            url: sessionStorage.getItem("RutaServicios") + '/api/PlantillaReportes/Storage?IdSeguridad=' + IdSeguridad + '&plantilla_usuario=' + plantilla_usuario + '&tipo=' + tipo,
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
    variablesDinamicas[reporteKey + '_ConsultarCamposPlantilla'] = function (reporte, plantilla_usuario, dataType, method, data) {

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


    variablesDinamicas[reporteKey + '_ActualizarCamposPlantilla'] = function (reporte, plantilla_usuario, dataType, method, datos) {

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

    const fuentesExtendidas = [
        { name: 'Arial', value: 'arial' },
        { name: 'Helvetica', value: 'helvetica' },
        { name: 'Times', value: 'times' },
        { name: 'Courier', value: 'courier' }
    ];


    $("#" + reporteKey + "_Fuente").dxSelectBox({
        dataSource: fuentesExtendidas,
        displayExpr: 'name',
        valueExpr: 'value',
        placeholder: 'Selecciona una fuente',
        value: 'arial',
        label: "Fuente",
    });

    $("#" + reporteKey + "_Tamanio").dxTextBox({
        label: "Tamaño",
        value: 8
    });



    $("#" + reporteKey + "_MargenIzquierdo").dxNumberBox({
        label: "Margen Izquierdo",
        value: 10
    });

    $("#" + reporteKey + "_MargenDerecho").dxNumberBox({
        label: "Margen Derecho",
        value: 10
    });

    $("#" + reporteKey + "_Orientacion").dxCheckBox({
        value: false,
        text: 'Horizontal',
    });

    $("#" + reporteKey + "_GenerarPdf").dxButton({
        tabIndex: CodigoPermiso + 1,
        icon: "exportpdf",
        text: "Exportar",
        visible: false,
        onClick: function (e) {
            // ---- Datos de cabecera ----
            const lista_empresas = JSON.parse(sessionStorage.getItem("ListadoEmpresas"));
            const datos_usuario = JSON.parse(sessionStorage.getItem("DatosUsuario"));
            let empresa = "", IntPeriodoAd = "", IntAnoAd = "", StrNit = "", StrTipoId = "";

            if (lista_empresas && datos_usuario) {
                IntPeriodoAd = datos_usuario[0].IntPeriodoAd;
                IntAnoAd = datos_usuario[0].IntAnoAd;
                const emp = lista_empresas.find(x => x.IntIdEmpresa === datos_usuario[0].IntEmpresaAd);
                if (emp) { empresa = emp.StrEmpresa; StrNit = emp.StrNit; StrTipoId = emp.StrTipoId; }
            }

            const grid = $("#" + reporteKey + "_GridReportes").dxDataGrid("instance");

            // (Opcional) exportar todas las visibles
            const visibles = grid.getVisibleRows();
            grid.selectRowsByIndexes(visibles.map((r, i) => i), true);

            // ---- jsPDF en puntos (pt) ----
            const orientacion = ($("#" + reporteKey + "_Orientacion").dxCheckBox("instance").option("value")) ? "landscape" : "portrait";
            const doc = new jsPDF({ orientation: orientacion, unit: "pt", format: "a4" });

            // Si tus márgenes vienen en mm desde UI, conviértelos a pt
            const mmToPt = (mm) => (mm || 0) * 72 / 25.4;

            const mLeftPt = mmToPt($("#" + reporteKey + "_MargenIzquierdo").dxNumberBox("instance").option("value"));
            const mRightPt = mmToPt($("#" + reporteKey + "_MargenDerecho").dxNumberBox("instance").option("value"));
            const GRID_TOP_PT = mmToPt(40);     // ← Altura total reservada para el encabezado del reporte
            //    (ajústalo según tu logo/títulos). El grid SIEMPRE
            //    arrancará debajo de este margen en TODAS las páginas.

            // Para no pintar el header más de una vez por página
            const pagesWithHeader = new Set();
            let logoBase64 = "";

            // ===== Paginación =====
            const TOTAL_PAGES_EXP = "{Pº7}";
            let canUseTotal = false;
            try { canUseTotal = typeof doc.putTotalPages === "function"; } catch { canUseTotal = false; }

            function drawHeaderForPage(pageNumber) {
                if (pagesWithHeader.has(pageNumber)) return;
                pagesWithHeader.add(pageNumber);

                const pageW = doc.internal.pageSize.getWidth();

                // Fuente/tamaño desde UI
                const fontName = $("#" + reporteKey + "_Fuente").dxSelectBox("instance").option("value") || "helvetica";
                const fz = +($("#" + reporteKey + "_Tamanio").dxTextBox("instance").option("value") || 10);
                doc.setFont(fontName, "normal");
                doc.setFontSize(fz);
                doc.setTextColor(0);

                // Logo
                try {
                    doc.addImage(logoBase64, "PNG", mLeftPt, mmToPt(10), mmToPt(30), mmToPt(15));
                } catch { }

                const xTitle = mLeftPt + mmToPt(35);

                // Empresa y NIT
                doc.text(empresa, xTitle, mmToPt(15));
                doc.text(`${StrTipoId}: ${StrNit}`, xTitle, mmToPt(22));

                // Título
                let header = "REPORTE DE " + variablesDinamicas['txt_hgi_' + reporteKey + '_Reporte_Ruta'] + " - ";
                try { header += $("#" + reporteKey + "_Lista_Plantillas").dxLookup("instance").option("value").toLocaleUpperCase('es-CO') || ""; } catch { }
                doc.text(header, xTitle, mmToPt(29));

                // Rango/Periodo/Fecha
                try {
                    const fecha = new Date($("#" + reporteKey + "_FechaDesde").dxDateBox("instance").option("value"));
                    const yyyy = fecha.getFullYear();
                    const mm = String(fecha.getMonth() + 1).padStart(2, "0");
                    const dd = String(fecha.getDate()).padStart(2, "0");
                    const fecha_desde = `${yyyy}-${mm}-${dd}`;

                    const fecha2 = new Date($("#" + reporteKey + "_FechaDesde").dxDateBox("instance").option("value"));
                    const yyyy2 = fecha2.getFullYear();
                    const mm2 = String(fecha2.getMonth() + 1).padStart(2, "0");
                    const dd2 = String(fecha2.getDate()).padStart(2, "0");
                    const fecha_hasta = `${yyyy2}-${mm2}-${dd2}`;

                    const yLinea4 = mmToPt(36);
                    const radioVal = $("#" + reporteKey + "_RBFechas").dxRadioGroup("instance").option().value;
                    if (radioVal === "Periodo") doc.text(`PERIODO ${IntPeriodoAd} DE ${IntAnoAd}`, xTitle, yLinea4);
                    else if (radioVal === "Rango") doc.text(`ENTRE ${fecha_desde} Y ${fecha_hasta}`, xTitle, yLinea4);
                    else if (radioVal === "Fecha") doc.text(`FECHA ${fecha_desde}`, xTitle, yLinea4);
                    else doc.text(`PERIODO ${IntPeriodoAd} DE ${IntAnoAd}`, xTitle, yLinea4);
                } catch (err) {

                }

                // Fecha/hora arriba derecha
                const now = new Date();
                const formattedDate = now.toISOString().split("T")[0];
                const hours = now.getHours();
                const minutes = String(now.getMinutes()).padStart(2, "0");
                const ampm = hours >= 12 ? "Pm" : "Am";
                const hour12 = hours % 12 === 0 ? 12 : hours % 12;
                const formattedTime = `${hour12}:${minutes} ${ampm}`;
                doc.text(`${formattedDate}\n${formattedTime}`, pageW - mRightPt, mmToPt(18), { align: "right" });

                const xRight = pageW - mRightPt;
                const yDateTop = mmToPt(18);
                const dateBlock = `${formattedDate}\n${formattedTime}`;
                doc.text(dateBlock, xRight, yDateTop, { align: "right" });

                const dateBlockH = doc.getTextDimensions(dateBlock).h;
                if (canUseTotal) {
                    const curr = doc.internal.getCurrentPageInfo().pageNumber;
                    const yPage = yDateTop + dateBlockH + mmToPt(6);
                    doc.text(`Página ${curr} de ${TOTAL_PAGES_EXP}`, xRight + 14, yPage, { align: "right" });
                }

                // (Opcional) línea separadora
                doc.setDrawColor(220);
                doc.line(mLeftPt, mmToPt(38), pageW - mRightPt, mmToPt(38));
            }

            SrvEmpresas.ConsultarImagen(1).then(function (data) {
                logoBase64 = "data:image/png;base64," + data.Logo;

                DevExpress.pdfExporter.exportDataGrid({
                    jsPDFDocument: doc,
                    component: grid,

                    // ⬇️ La clave: usar margin en lugar de topLeft/paddingTop
                    margin: { top: GRID_TOP_PT, left: mLeftPt, right: mRightPt },

                    // Estilos de celdas
                    customizeCell({ pdfCell, gridCell }) {
                        if (!gridCell) return;

                        const size = +($("#" + reporteKey + "_Tamanio").dxTextBox("instance").option("value") || 10);
                        const name = $("#" + reporteKey + "_Fuente").dxSelectBox("instance").option("value") || "helvetica";
                        pdfCell.font = { size, name };

                        if (gridCell.rowType === "header") {
                            pdfCell.backgroundColor = "#f0f0f0";
                            pdfCell.textColor = "#000";
                            pdfCell.font = { size, style: "bold", name };
                            pdfCell.text = (pdfCell.text || "").toUpperCase();
                        } else if (gridCell.rowType === "group") {
                            pdfCell.backgroundColor = "#BEDFE6";
                            pdfCell.font = { size, style: "bold", name };
                        } else if (gridCell.rowType === "totalFooter") {
                            pdfCell.font = { size, style: "bold", name };
                        }
                        pdfCell.borderColor = "#fafafa";
                    },

                    // Dibuja el encabezado UNA vez por página dentro del margen superior
                    customDrawCell() {
                        const page = doc.internal.getCurrentPageInfo().pageNumber;
                        drawHeaderForPage(page);
                    }
                }).then(() => {
                    try {
                        if (canUseTotal) {
                            doc.putTotalPages(TOTAL_PAGES_EXP);
                        } else {
                            const total = doc.getNumberOfPages ? doc.getNumberOfPages() : 1;
                            for (let p = 1; p <= total; p++) {
                                doc.setPage(p);
                                const pageW = doc.internal.pageSize.getWidth();

                                const now = new Date();
                                const formattedDate = now.toISOString().split("T")[0];
                                const hours = now.getHours();
                                const minutes = String(now.getMinutes()).padStart(2, "0");
                                const ampm = hours >= 12 ? "Pm" : "Am";
                                const hour12 = hours % 12 === 0 ? 12 : hours % 12;
                                const formattedTime = `${hour12}:${minutes} ${ampm}`;

                                const xRight = pageW - mRightPt;
                                const yDateTop = mmToPt(18);
                                const dateBlock = `${formattedDate}\n${formattedTime}`;
                                const dateBlockH = doc.getTextDimensions(dateBlock).h;
                                const yPage = yDateTop + dateBlockH + mmToPt(2);
                                doc.text(`Página ${p} de ${total}`, xRight, yPage, { align: "right" });
                            }
                        }
                    } catch (e) {
                        console.warn("Numeración de páginas: fallback no disponible.", e);
                    }

                    let nombre_archivo = "REPORTE DE " + variablesDinamicas['txt_hgi_' + reporteKey + '_Reporte_Ruta'] + " - ";
                    try { nombre_archivo = "REPORTE DE " + variablesDinamicas['txt_hgi_' + reporteKey + '_Reporte_Ruta'] + " - " + $("#" + reporteKey + "_Lista_Plantillas").dxLookup("instance").option("value") || "REPORTE"; } catch { }
                    doc.save(nombre_archivo + ".pdf");
                });
            });
        }


    });


});

