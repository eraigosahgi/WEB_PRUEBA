


app.controller('ReportesController', function ReportesController($scope, $routeParams, $rootScope, $location,SrvEmpresas, SrvComboTabla, SrvReportes, SrvPlantillasReportes) {
    const DevExpress = window.DevExpress;
    var reporteKey = $routeParams.reporte;
    var variablesDinamicas = {};

    // Instanciar variables globales
    variablesDinamicas['txt_hgi_' + reporteKey + '_ImprimioTitulo'] = false;
    variablesDinamicas['txt_hgi_' + reporteKey + '_Pagina_Actual'] =1;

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

                var nombre_plantilla = $("#" + reporteKey + "_ModalCrearPlantilla_Nombre").dxTextBox('instance').option('value');


                var plantilla_usuario =
                {
                    StrIdReporte: variablesDinamicas['txt_hgi_' + reporteKey + '_Reporte'],
                    StrPlantilla: nombre_plantilla,
                    Aplicacion: reporteKey,
                    StrPlantillaFiltros: filtros,
                    StrPlantillaCampos: '',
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

    //Consultar lista de " + reporteKey + " a los que tiene permiso	
    //SrvReportes.ObtenerReportesXSubGrupo(reporteKey).then(function (result) {
    //    console.log("Data : ",result);
    //    if (!result.Ingresar) {
    //        //Si no tiene permisos para crear, tampoco puede editar, o eliminar ningun reporte, ya que segun esto,
    //        //Tiene permisos a mirar las del sistema o las copartidas, dependiendo de la edición
    //        $('.plantilla_existe').hide();
    //    }
    //    if (result.Datos.length > 0) {

    //        $("#" + reporteKey + "_columnaMedio").css("display", "block");
    //        $("#" + reporteKey + "_rowAccordion").css("display", "block");

    //        $('#' + reporteKey + '_Lista_Plantillas').dxLookup({
    //            dropDownOptions: {
    //                hideOnOutsideClick: true,
    //                showTitle: true,
    //                titleTemplate: function (container, options) {
    //                    $("<div class='dx-toolbar-items-container' style='display:flex;justify-content: space-between; height: 28px'>")
    //                    .append(
    //                        $("<p style='font-size:18px; padding-top: 2px;'>Reportes</p>")
    //                    )
    //                    .append(
    //                        $("<a style='display: inline-block; text-decoration: none; margin: 2px 0px 0px 2px;'></a>").dxButton({
    //                            icon: "plus",
    //                            elementAttr: { id: "" + reporteKey + "_CrearPlantillaInterno" },
    //                            //type: "success",
    //                            hint: 'Crear Reporte',
    //                            visible: result.Ingresar, //Solo es visible si la edicion es erp, o happgi plus si el usuario tiene perfil administrador
    //                            onClick: function () {
    //                                $("#" + reporteKey + "_Lista_Plantillas").dxLookup("instance").close();
    //                                abrirModal(reporteKey + "_ModalCrearPlantilla");
    //                                setTimeout(function () {
    //                                    $("#" + reporteKey + "_ModalCrearPlantilla_Nombre").dxTextBox("instance").focus()
    //                                }, 200);
    //                            }
    //                        })
    //                    )
    //                    .appendTo(container);
    //                }
    //            }
    //        });
    //    }
    //    else {

    //        $("#" + reporteKey + "_columnaMedio").css("display", "none");
    //        $("#" + reporteKey + "_rowAccordion").css("display", "none");

    //        $("#" + reporteKey + "_Lista_Plantillas").dxLookup({
    //            dropDownOptions: {
    //                hideOnOutsideClick: true,
    //                showTitle: true,
    //                title: 'Reportes'
    //            }
    //        });

    //    }

    //    $("#" + reporteKey + "_Lista").dxSelectBox({
    //        placeholder: "Seleccione el origen de datos",
    //        dataSource: new DevExpress.data.ArrayStore({
    //            data: result.Datos,
    //            key: "StrIdReporte"
    //        }),
    //        displayExpr: "StrDescripcion",
    //        valueExpr: "StrIdReporte",
    //        label: "Origen de datos",
    //        //value: result.Datos.length > 0 ? result.Datos[0].StrIdReporte : "",
    //        onSelectionChanged: function (data) {

    //            //Reiniciamos la lista de " + reporteKey + "
    //            sessionStorage.setItem(reporteKey + '-dx-widget-gallery-data-grid-storing', '{}');

    //            variablesDinamicas['txt_hgi_' + reporteKey + '_Reporte'] = data.selectedItem.StrIdReporte;
    //            datos_item = data.component.option('selectedItem');

    //            Ingresar = datos_item.Ingresar;
    //            Editar = datos_item.Editar;
    //            Eliminar = datos_item.Eliminar;
    //            titulo_Reporte_defecto = datos_item.StrDescripcion;
    //            $("#" + reporteKey + '_Lista_Plantillas').dxLookup({ value: '' });

    //            //Filtros por Fecha
    //            if (datos_item.IntTipoFiltro == 0) {
    //                $("#" + reporteKey + "_columnaMedio").css("display", "block");
    //                var data_fechas = ["Periodo", "Rango", "Fecha"];
    //                $("#" + reporteKey + "_RBFechas").dxRadioGroup({
    //                    items: data_fechas,
    //                    value: data_fechas[0],
    //                    layout: "horizontal",
    //                    onValueChanged: function (data) {
    //                        $("#" + reporteKey + "_PnlFiltroFechas").show();
    //                        $("#" + reporteKey + "_PnlFiltroPeriodos").hide();
    //                        variablesDinamicas['txt_hgi_Tipo_Fecha_Reporte_' + reporteKey] = data.value;
    //                        if (data.value == "Periodo") {
    //                            $("#" + reporteKey + "_FechaDesde").dxDateBox({ visible: false });
    //                            $("#" + reporteKey + "_FechaHasta").dxDateBox({ visible: false });
    //                        }
    //                        if (data.value == "Rango") {
    //                            $("#" + reporteKey + "_FechaDesde").dxDateBox({ visible: true });
    //                            $("#" + reporteKey + "_FechaHasta").dxDateBox({ visible: true });
    //                        }
    //                        if (data.value == "Fecha") {
    //                            $("#" + reporteKey + "_FechaDesde").dxDateBox({ visible: true });
    //                            $("#" + reporteKey + "_FechaHasta").dxDateBox({ visible: false });
    //                        }
    //                    }
    //                });
    //            }

    //            //Filtros por Periodos
    //            if (datos_item.IntTipoFiltro == 1) {
    //                $("#" + reporteKey + "_columnaMedio").css("display", "block");
    //                $.ajax({
    //                    url: sessionStorage.getItem("RutaServicios") + 'api/CalendarioAdmin/ConsultarAnyo?valida_permiso=false', type: 'GET',
    //                    headers:
    //                    {
    //                        'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
    //                    },
    //                    success: function (datos) {

    //                        datos.sort((a, b) => b.Codigo - a.Codigo);

    //                        variablesDinamicas['txt_hgi_Fecha_Desde_Reporte_' + reporteKey] = new Date('01-01-' + datos[0].Codigo).toDateString();
    //                        variablesDinamicas['txt_hgi_Fecha_Hasta_Reporte_' + reporteKey] = new Date('01-01-' + datos[0].Codigo).toDateString();

    //                        $("#" + reporteKey + "_AnioDesde").dxLookup({
    //                            dropDownOptions: {
    //                                hideOnOutsideClick: true,
    //                                showTitle: false,
    //                            },
    //                            items: datos,
    //                            displayExpr: 'Descripcion',
    //                            valueExpr: 'Codigo',
    //                            value: datos[0].Codigo,
    //                            onValueChanged: function (data) {
    //                                if (data.value == "" || data.value == null) {
    //                                    variablesDinamicas['txt_hgi_Fecha_Desde_Reporte_' + reporteKey] = null;
    //                                } else {
    //                                    variablesDinamicas['txt_hgi_Fecha_Desde_Reporte_' + reporteKey] = new Date('01-01-' + data.value).toDateString();
    //                                }
    //                            }
    //                        });

    //                        $("#" + reporteKey + "_AnioHasta").dxLookup({
    //                            dropDownOptions: {
    //                                hideOnOutsideClick: true,
    //                                showTitle: false,
    //                            },
    //                            items: datos,
    //                            displayExpr: 'Descripcion',
    //                            valueExpr: 'Codigo',
    //                            value: datos[0].Codigo,
    //                            onValueChanged: function (data) {
    //                                if (data.value == "" || data.value == null) {
    //                                    variablesDinamicas['txt_hgi_Fecha_Hasta_Reporte_' + reporteKey] = null;
    //                                } else {
    //                                    variablesDinamicas['txt_hgi_Fecha_Hasta_Reporte_' + reporteKey] = new Date('01-01-' + data.value).toDateString();
    //                                }
    //                            }
    //                        });

    //                    }, error: function (error) {
    //                        LoadSwalBasic("error", "Error en el proceso de consulta", error.responseText, 'btn-danger', 'Aceptar');
    //                    }
    //                });

    //                var data_fechas = ["Periodo", "Rango", "Año"];
    //                $("#" + reporteKey + "_RBFechas").dxRadioGroup({
    //                    items: data_fechas,
    //                    value: data_fechas[0],
    //                    layout: "horizontal",
    //                    onValueChanged: function (data) {
    //                        $("#" + reporteKey + "_PnlFiltroFechas").hide();
    //                        $("#" + reporteKey + "_PnlFiltroPeriodos").show();
    //                        variablesDinamicas['txt_hgi_Tipo_Fecha_Reporte_' + reporteKey] = data.value;
    //                        if (data.value == "Periodo") {
    //                            $("#" + reporteKey + "_AnioDesde").dxLookup({ visible: false });
    //                            $("#" + reporteKey + "_AnioHasta").dxLookup({ visible: false });
    //                        }
    //                        if (data.value == "Rango") {
    //                            $("#" + reporteKey + "_AnioDesde").dxLookup({ visible: true });
    //                            $("#" + reporteKey + "_AnioHasta").dxLookup({ visible: true });
    //                        }
    //                        if (data.value == "Año") {
    //                            $("#" + reporteKey + "_AnioDesde").dxLookup({ visible: true });
    //                            $("#" + reporteKey + "_AnioHasta").dxLookup({ visible: false });
    //                        }
    //                    }
    //                });
    //            }

    //            //Sin filtro
    //            if (datos_item.IntTipoFiltro == 2) {
    //                $("#" + reporteKey + "_columnaMedio").css("display", "none");
    //            }
    //            //*******************
    //            variablesDinamicas[reporteKey + '_Evento_Lista']();
    //        }
    //    })
    //});

    // Botón Crear plantilla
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

                var plantilla_usuario =
                {
                    StrIdReporte: variablesDinamicas['txt_hgi_' + reporteKey + '_Reporte'],
                    StrPlantilla: variablesDinamicas['txt_hgi_' + reporteKey + '_Plantilla'],
                    StrPlantillaFiltros: filstros,
                    StrPlantillaCampos: '',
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


                

                datos.forEach(c => {
                    if (c.lookup) {
                        c.lookup = procesarLookup(c.lookup);
                    }
                });

                

                DevExpress.localization.locale('es');

                $("#" + reporteKey + "_FilterBuilder").dxFilterBuilder({
                    fields: datos,
                    groupOperationDescriptions: {
                        and: "Donde"
                    },
                    //filterOperationDescriptions: {
                    //    equal: "=",
                    //},
                    onInitialized: function (e) {
                        $('#' + reporteKey + '_BtnAccordion').dxAccordion({
                            selectedIndex: -1,
                        });
                    },
                    maxGroupLevel: 0,
                    groupOperations: ['and'],
                });

                if (datos_item != null) {
                    try {
                        var datos = JSON.parse(datos_item.StrPlantillaFiltros);
                    } catch (e) {

                    }

                    $("#" + reporteKey + "_FilterBuilder").dxFilterBuilder('instance').option('value', datos);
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
                    //console.log("Malo: ", datos.Lista_Columna);
                } catch (e) { }
            }, error: function (error) {
                LoadSwalBasic("error", "Error en el proceso de consulta", error.responseText, 'btn-danger', 'Aceptar');
            }
        });

        //variablesDinamicas[reporteKey + '_CargarPlantillasReporte']();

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
    }else if (lookup.dataSource){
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
            //console.log("SrvPlantillasReportes.ConsultarCamposPlantilla: ", filtros_columnas);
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

        sessionStorage.setItem(reporteKey + '-dx-widget-gallery-data-grid-storing', '{}');

        variablesDinamicas[reporteKey + '_LimpiarConsulta']();
        variablesDinamicas[reporteKey + '_ActivarAutoguardado']();

        variablesDinamicas[reporteKey + '_GenerarReporte'](ordenJson, 20);
    }
});



//Metodo que consulta los datos del reporte en la api, la primera vez que seleccionan el boton de generar
variablesDinamicas[reporteKey + '_GenerarReporte'] = function (ordenJson, cantidad) {
    if (variablesDinamicas['txt_hgi_' + reporteKey + '_Reporte'] != undefined && variablesDinamicas['txt_hgi_' + reporteKey + '_Reporte'] != "") {
        const parametros = $("#" + reporteKey + "_FilterBuilder").dxFilterBuilder('instance').option('value');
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

       
        // Construir la URL con los parámetros
        var urlApi = sessionStorage.getItem("RutaServicios") + '/api/Reportes/ConsultarPag?' +
            'parametros=' + parametros +
            '&tipo_fecha=' + tipo_fecha +
            '&fecha_desde=' + variablesDinamicas['txt_hgi_Fecha_Desde_Reporte_' + reporteKey] +
            '&fecha_hasta=' + variablesDinamicas['txt_hgi_Fecha_Hasta_Reporte_' + reporteKey] +
            '&reporte=' + variablesDinamicas['txt_hgi_' + reporteKey + '_Reporte'] +
            '&visor_gerencial=false' +
            '&orden=' + ordenJson + // 👈 Ahora enviamos el JSON de orden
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
                {
                    location: "after",
                    widget: "dxButton",
                    options: {
                        icon: 'exportpdf',
                        text: 'Exportar a PDF',
                        visible: true,
                        onClick() {


                            let paginaActual = 0;
                            let primeraFilaPorPagina = {};
                            
                            var lista_empresas = JSON.parse(sessionStorage.getItem("ListadoEmpresas"));
                            var datos_usuario = JSON.parse(sessionStorage.getItem("DatosUsuario"));                            
                            var empresa = "";
                            var usuario = "";
                            var IntPeriodoAd = "";
                            var IntAnoAd = "";
                            var StrNit = "";
                            var StrTipoId="";
                            if (lista_empresas != undefined || lista_empresas != null) {

                                if (datos_usuario != undefined || datos_usuario != null) {
                                    IntPeriodoAd = datos_usuario[0].IntPeriodoAd;
                                    usuario = datos_usuario[0].StrIdUsuario;
                                    IntAnoAd = datos_usuario[0].IntAnoAd;

                                    for (var i = 0; i < lista_empresas.length; i++) {
                                        if (datos_usuario[0].IntEmpresaAd == lista_empresas[i].IntIdEmpresa) {
                                            empresa = lista_empresas[i].StrEmpresa;
                                            StrNit = lista_empresas[i].StrNit;
                                            StrTipoId= lista_empresas[i].StrTipoId;
                                        }
                                    }
                                }
                            }



                            const grid = e.component;
                            let paginaPorFila = {};
                            
                            const visibleDataRows = grid.getVisibleRows();//.filter(r => r.rowType === 'data');
                            const rowIndexesToExport = visibleDataRows.map((r, i) => i);

                            grid.selectRowsByIndexes(rowIndexesToExport, true); // <-- no necesita clave

                            var orientacion = ($("#" + reporteKey + "_Orientacion").dxCheckBox('instance').option('value'))?'landscape':"portrait";

                            variablesDinamicas['txt_hgi_' + reporteKey + '_ImprimioTitulo']=false;
                            const doc = new jsPDF({ orientation: orientacion, unit: 'mm', format: 'a4' });
                            const lastPoint = { x: 0, y: 0 };
                            var logoBase64 = "";
                            SrvEmpresas.ConsultarImagen(1).then(function (data) {
                                // Logo base64 generado a partir de tu archivo
                                logoBase64 = "data:image/png;base64,"+ data.Logo;
                          
                                DevExpress.pdfExporter.exportDataGrid({
                                    jsPDFDocument: doc,
                                    component: e.component,
                                    //selectedRowsOnly: true,
                                    topLeft: { x: (-15) +$("#" + reporteKey + "_MargenIzquierdo").dxNumberBox('instance').option('value') , y: 20 }, // se deja espacio para imagen + encabezado
                                    //columnWidths:'100%',// [25, 30, 22, 40, 22, 22],                                     
                                    customizeCell({ pdfCell, gridCell }) {
                                       
                                        const fila = gridCell.rowIndex;

                                        // Busca si esta fila es la primera de su página
                                        for (const pagina in primeraFilaPorPagina) {
                                            if (primeraFilaPorPagina[pagina] === fila) {
                                                pdfCell.paddingTop = 100; // 🟢 empuja hacia abajo solo esta fila
                                                break;
                                            }
                                        }

                                        pdfCell.font = {
                                            size: $("#" + reporteKey + "_Tamanio").dxTextBox('instance').option('value')  // Cambia el número según el tamaño que necesites
                                        }
                                       
                                        if (gridCell.rowType === 'data') {

                                            pdfCell.font = {
                                                size: $("#" + reporteKey + "_Tamanio").dxTextBox('instance').option('value'),  // Cambia el número según el tamaño que necesites
                                                name:   $("#" + reporteKey + "_Fuente").dxSelectBox('instance').option('value'),
                                            }
                                            pdfCell.text = pdfCell.text;// .replace(/(\d{3})(\d{3})(\d{4})/, '($1) $2-$3');
                                            
                                        } else if (gridCell.rowType === 'group') {

                                            

                                            pdfCell.backgroundColor = '#BEDFE6';
                                            pdfCell.font = {
                                                size: $("#" + reporteKey + "_Tamanio").dxTextBox('instance').option('value'),  // Cambia el número según el tamaño que necesites
                                                style: 'bold',
                                                name:   $("#" + reporteKey + "_Fuente").dxSelectBox('instance').option('value'),
                                            }

                                            try {
                                                if(gridCell.value!=undefined){
                                                    const groupText = gridCell.value instanceof Date
                                                        ? formatDate(gridCell.value)
                                                        : String(gridCell.value);

                                                    pdfCell.text =groupText;
                                                }
                                            } catch (e) {
                                                console.error('Error imprimiendo grupo:', e);
                                            }

                                        } else if (gridCell.rowType === 'totalFooter') {                                           
                                            pdfCell.font = {
                                                size: $("#" + reporteKey + "_Tamanio").dxTextBox('instance').option('value'),  // Cambia el número según el tamaño que necesites
                                                style: 'bold',
                                                name:   $("#" + reporteKey + "_Fuente").dxSelectBox('instance').option('value'),
                                            }
                                           
                                        }

                                        if(gridCell.rowType ==='header'){
                                            pdfCell.backgroundColor = '#f0f0f0';
                                            pdfCell.textColor = '#000';                                            
                                            pdfCell.font = {
                                                size: $("#" + reporteKey + "_Tamanio").dxTextBox('instance').option('value'),  // Cambia el número según el tamaño que necesites
                                                style: 'bold',
                                                name:   $("#" + reporteKey + "_Fuente").dxSelectBox('instance').option('value'),
                                            }
                                            pdfCell.text = pdfCell.text.toUpperCase(); // 🔠 transforma el texto
                                        }else{
                                            
                                        }

                                        pdfCell.borderColor = '#fafafa';
                                                                               
                                    },
                                     customDrawCell({ rect ,rowIndex }) {
                                                                                
                                        

                                         try {

                                             if(!variablesDinamicas['txt_hgi_' + reporteKey + '_ImprimioTitulo'] ||  variablesDinamicas['txt_hgi_' + reporteKey + '_Pagina_Actual']!= doc.internal.getCurrentPageInfo().pageNumber ){    
                                            
                                                

                                                 doc.internal.pageSize.width = doc.internal.pageSize.getWidth() -(15)+ $("#" + reporteKey + "_MargenDerecho").dxNumberBox('instance').option('value');

                                                 variablesDinamicas['txt_hgi_' + reporteKey + '_Pagina_Actual']= doc.internal.getCurrentPageInfo().pageNumber
                                             }                                    

                                             if(!variablesDinamicas['txt_hgi_' + reporteKey + '_ImprimioTitulo'] ){    
                                            
                                                

                                                

                                                 variablesDinamicas['txt_hgi_' + reporteKey + '_Pagina_Actual']= doc.internal.getCurrentPageInfo().pageNumber
                                             
                                                 variablesDinamicas['txt_hgi_' + reporteKey + '_ImprimioTitulo']=true;                                       
                                                 if (lastPoint.x < rect.x + rect.w) lastPoint.x = rect.x + rect.w;
                                                 if (lastPoint.y < rect.y + rect.h) lastPoint.y = rect.y + rect.h;
                                                 const pageWidth = doc.internal.pageSize.getWidth();                                            

                                                 try {
                                                     // Agregar logo
                                                     doc.addImage(logoBase64, 'PNG', $("#" + reporteKey + "_MargenIzquierdo").dxNumberBox('instance').option('value'), 10, 30, 15); // x, y, width, height
                                                 } catch (e) {
    
                                                 }

                                                 // Título centrado
                                                 var header = '';
                                                 try {
                                                     header = $("#" + reporteKey + "_Lista_Plantillas").dxLookup('instance').option('value');//'REPORTE DE DOCUMENTOS';
                                                 } catch (e) {
    
                                                 }
                                                 const headerWidth = doc.getTextDimensions(header).w;
                                             
                                                 var margen_t = ($("#" + reporteKey + "_MargenIzquierdo").dxNumberBox('instance').option('value'));
                                                 var margen_titulos= 35+ margen_t;
                                                 //Nombre Empresa
                                                 doc.setFontSize($("#" + reporteKey + "_Tamanio").dxTextBox('instance').option('value'));
                                                 doc.setTextColor(0);
                                                 doc.setFont($("#" + reporteKey + "_Fuente").dxSelectBox('instance').option('value'), 'normal');
                                                 doc.text(empresa,margen_titulos,10);

                                                 //id_empresa
                                                 doc.setFontSize($("#" + reporteKey + "_Tamanio").dxTextBox('instance').option('value'));
                                                 doc.setTextColor(0);
                                                 doc.setFont($("#" + reporteKey + "_Fuente").dxSelectBox('instance').option('value'), 'normal');
                                                 doc.text(StrTipoId +': '+ StrNit,margen_titulos,15);

                                                 //Titulo
                                                 doc.setFontSize($("#" + reporteKey + "_Tamanio").dxTextBox('instance').option('value'));
                                                 doc.setTextColor(0);
                                                 doc.setFont($("#" + reporteKey + "_Fuente").dxSelectBox('instance').option('value'), 'normal');
                                                 doc.text(header, margen_titulos, 20);   

                                                 doc.setFontSize($("#" + reporteKey + "_Tamanio").dxTextBox('instance').option('value'));
                                                 doc.setTextColor(0);
                                                 doc.setFont($("#" + reporteKey + "_Fuente").dxSelectBox('instance').option('value'), 'normal');

                                             

                                                   
                                                 try {
      
                                                     const fecha = new Date($("#2350011_FechaDesde").dxDateBox("instance").option("value"));
                                                     const yyyy = fecha.getFullYear();
                                                     const mm = String(fecha.getMonth() + 1).padStart(2, '0');
                                                     const dd = String(fecha.getDate()).padStart(2, '0');

                                                     const fecha_desde = `${yyyy}-${mm}-${dd}`;    

                                                     const fecha2 = new Date($("#2350011_FechaDesde").dxDateBox("instance").option("value"));
                                                     const yyyy2 = fecha2.getFullYear();
                                                     const mm2 = String(fecha2.getMonth() + 1).padStart(2, '0');
                                                     const dd2 = String(fecha2.getDate()).padStart(2, '0');

                                                     const fecha_hasta = `${yyyy2}-${mm2}-${dd2}`;    

                                                     switch ($("#" + reporteKey + "_RBFechas").dxRadioGroup("instance").option().value) {
                                                         case "Periodo":
                                                             doc.text('PERIODO '+ IntPeriodoAd + ' DE ' +IntAnoAd, margen_titulos, 25);
                                                             break;
                                                         case "Rango":
                                                     

                                                                                                     
                                                             doc.text('ENTRE '+ fecha_desde + ' Y ' +fecha_hasta, 50, 25);
                                                             break;
                                                         case "Fecha":
                                                                                                              
                                                             doc.text('FECHA '+ fecha_desde, margen_titulos, 25);
                                                             break;                                                 
                                                         default:
                                                             doc.text('PERIODO '+ IntPeriodoAd + ' DE ' +IntAnoAd, margen_titulos, 25);
                                                             break;
                                                     }

                                                 } catch (e) {
                                                     console.error("Error en el proceso de titulos de fecha", e);
                                                 }


                                                 const now = new Date();

                                                 const formattedDate = now.toISOString().split('T')[0]; // YYYY-MM-DD
                                                 const hours = now.getHours();
                                                 const minutes = String(now.getMinutes()).padStart(2, '0');
                                                 const ampm = hours >= 12 ? 'Pm' : 'Am';
                                                 const hour12 = hours % 12 === 0 ? 12 : hours % 12;
                                                 const formattedTime = `${hour12}:${minutes} ${ampm}`;

                                                 const fechaHora = `${formattedDate}\n${formattedTime}`;

                                                 // 🔹 Imprimir en la parte superior derecha
                                                 doc.setFontSize($("#" + reporteKey + "_Tamanio").dxTextBox('instance').option('value'));
                                                 doc.setTextColor(50);
                                                 doc.setFont($("#" + reporteKey + "_Fuente").dxSelectBox('instance').option('value'), 'normal');
                                                 doc.text(fechaHora, pageWidth - $("#" + reporteKey + "_MargenDerecho").dxNumberBox('instance').option('value'), 15, {
                                                     align: 'right'
                                                 });

                                                 //// (Opcional) Número de página abajo derecha
                                                 //doc.text(
                                                 //    `Página ${pageNumber} de ${totalPages}`,
                                                 //    pageWidth - 10,
                                                 //    doc.internal.pageSize.getHeight() - 10,
                                                 //    { align: 'right' }
                                                 //);

                                                
                                             }

                                            
                                             doc.setFont($("#" + reporteKey + "_Fuente").dxSelectBox('instance').option('value'), 'normal');
                                         } catch (e) {
                                             console.error("Error en el titulo",e);
                                         }
                                  
                                     }
                            }).then(() => {                                                                     
                                var nombre_archivo = 'Documentos';
                                try {
                                    nombre_archivo = $("#" + reporteKey + "_Lista_Plantillas").dxLookup('instance').option('value');//'REPORTE DE DOCUMENTOS';
                                } catch (e) {
    
                                }
                               
                                doc.save(nombre_archivo+ '.pdf');
                            });
                        });
        }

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
    value:8
});

$("#" + reporteKey + "_Orientacion").dxCheckBox({
    value: false,    
    text: 'Generar PDF en Horizontal',   
});

$("#" + reporteKey + "_MargenIzquierdo").dxNumberBox({   
    label: "Margen Izquierdo",
    value:10
});

$("#" + reporteKey + "_MargenDerecho").dxNumberBox({   
    label: "Margen Derecho",
    value:10
});



});

