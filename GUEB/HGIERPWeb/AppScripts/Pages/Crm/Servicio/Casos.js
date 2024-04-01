var Casos = [];
var Agregar = false;
var Editar = false;
var Eliminar = false;
var CodigoCasosGlobal;
var codpermiso_Casos = "2710712";

Casos_Storage = [];
AlmacenCasos = new DevExpress.data.ArrayStore({
    key: "IntIdEvento",
    data: Casos_Storage
});

// Controlador de consulta casos
app.controller('ConsultaCasosController', function ConsultaCasosController($scope, $rootScope, $location, SrvCasos) {
    // Consultar casos
    Maestro_Casos_Obtener();

    function Maestro_Casos_Obtener() {
        // Limpiar grid
        $("#gridCasos").dxDataGrid({});

        Casos_Storage = [];
        AlmacenCasos = new DevExpress.data.ArrayStore({
            key: "IntIdEvento",
            data: Casos_Storage,
            onPush: function (changes) {
                $("#gridCasos").dxDataGrid("instance").refresh();
            },
        });
        
        // Consumir servicio
        SrvCasos.Obtener().then(function (response) {
            $rootScope.consultarCasos(response);
        });
    }

    // 
    $scope.CodigoCasos;

    // Actualizar datos grid
    $rootScope.consultarCasos = function (data) {
        // Permisos
        Agregar = data.Ingresar;
        Editar = data.Editar;
        Eliminar = data.Eliminar;

        data = data.Datos;
        Casos = data;

        // 
        $rootScope.cargarCasos(Casos);
        
        // Grid de casos
        $("#gridCasos").dxDataGrid({
            dataSource: {
                store: AlmacenCasos,
                reshapeOnPush: true,
                pushAggregationTimeout: 100,
            },
            //"export": {
            //    enabled: true,
            //    fileName: "Casos",
            //    id: "BtnExportar",
            //    allowExportSelectedData: false, texts: { exportAll: "Exportar a Excel" }
            //},
            rowAlternationEnabled: true,
            showRowLines: true,
            showColumnLines: true,
            showBorders: true,
            focusedRowEnabled: true,
            key: ["IntIdEvento"],
            filterRow: {
                visible: true,
                applyFilter: "auto"
            },
            headerFilter: {
                visible: true
            },
            paging: {
                pageSize: 20
            },
            pager: {
                showPageSizeSelector: true,
                allowedPageSizes: [15, 20, 25],
                showInfo: true
            },
            columnChooser: {
                enabled: true,
                mode: "select",
                title: "Selector de columnas"
            },
            //onCellPrepared: function (options) {
            //    var fieldData = options.value,
            //        fieldHtml = "";
            //    try {
            //        if (options.column.dataField == "IntValorTope" || options.column.dataField == "IntTopeRetiro") {
            //            if (fieldData != undefined) {
            //                var resultado = FormatoHgi.monto(fieldData, ptro_gen_valor_decimales);
            //                options.cellElement.html(resultado);
            //            }
            //        }
            //    } catch (err) {}
            //},
            onToolbarPreparing: function (e) {
                var dataGrid = e.component;

                e.toolbarOptions.items.unshift(
                    {
                        location: "after",
                        widget: "dxButton",
                        options: {
                            icon: "refresh", elementAttr: { title: "Actualizar" },
                            onClick: function () {
                                Maestro_Casos_Obtener();
                            }
                        }
                    },
				    //{
				    //    location: "after",
				    //    widget: "dxButton",
				    //    visible: Agregar,
				    //    options: {
				    //        icon: "add", elementAttr: { title: "Nuevo" },
				    //        onClick: function () {
				    //            CasosIrAGestion();
				    //            $rootScope.nuevaCajas();
				    //        }
				    //    }
				    //}
                )
            },
            //onFocusedRowChanged: function (e) {
            //    try {
            //        CodigoCasosGlobal = e.row.key;
            //    } catch (e) {
            //        $("#gridCasos").dxDataGrid("instance").refresh();
            //    }
            //},
            selection: {
                mode: 'single',
            },
            onSelectionChanged(e) {
                e.component.collapseAll(-1);
                e.component.expandRow(e.currentSelectedRowKeys[0]);
            },
            onContentReady(e) {
                if (!e.component.getSelectedRowKeys().length) { e.component.selectRowsByIndexes(0); }
            },
            columns: [
			    //{
			    //    caption: "Gestión",
			    //    width: 51,
			    //    showInColumnChooser: false,
			    //    allowExporting: false,
			    //    cellTemplate: function (container, options) {

			    //        Editar = (Editar == true || Editar == "visibility") ? "visibility" : "hidden";
			    //        Eliminar = (Eliminar == true || Eliminar == "visibility") ? "visibility" : "hidden";

			    //        $("<div>")
				//		    .append(
				//			    $("<a style='display: inline-block; text-decoration: none;  margin-right:10px; text-decoration: none; visibility:" + Editar + " '  title='Editar' class='dx-link dx-link-edit dx-icon-edit' ></a>&nbsp;&nbsp; ").dxButton({
				//			        elementAttr: { title: "Editar" },
				//			        onClick: function () {
				//			            CasosIrAGestion();
				//			            $rootScope.editarCajas(options.data);
				//			        }
				//			    }).removeClass("dx-button dx-button-normal dx-widget")
				//	    )
				//	    .append(
				//			    $("<a style='display: inline-block; text-decoration: none; visibility:" + Eliminar + "' class='dx-link dx-link-delete dx-icon-trash'></a>&nbsp;&nbsp;").dxButton({
				//			        elementAttr: { title: "Eliminar" },
				//			        elementAttr: { title: "Eliminar" },
				//			        onClick: function () {
				//			            //Eliminar
				//			            LoadSwalConfirm('error', 'Proceso', '¿Desea eliminar el registro ' + options.data.IntIdEvento + '?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.EliminarCajas, options.data.IntIdEvento);
				//			        }
				//			    }).removeClass("dx-button dx-button-normal dx-widget")
				//	    )
				//		    .append($(""))
				//		    .appendTo(container);
			    //    }
			    //},

                //{
                //    caption: 'IdUsuarioA',
                //    dataField: 'StrIdUsuarioA',
                //    dataType: 'boolean',
                //    showInColumnChooser: false,
                //},

                {
                    caption: 'Prioridad',
                    dataField: 'IntPrioridad',
                    width: 100,
                    minWidth: 20,
                    alignment: 'center',
                    cellTemplate(container, options) {
                        // Valores por defecto
                        let bgColor = "";
                        let txtColor = "#333";
                        let txtPrioridad = "";

                        // Obtener prioridad
                        let prioridadCaso = options.value;

                        // Prioridad alta
                        if (prioridadCaso == 1) {
                            bgColor = "colorPrioridad_Alta";
                            txtColor = "#fff";
                            txtPrioridad = "Prioridad Alta";
                        }

                        // Prioridad media
                        if (prioridadCaso == 2) {
                            bgColor = "colorPrioridad_Media";
                            txtColor = "#383838";
                            txtPrioridad = "Prioridad Media";
                        }

                        // Prioridad baja
                        if (prioridadCaso == 3) {
                            bgColor = "colorPrioridad_Baja";
                            txtColor = "#fff";
                            txtPrioridad = "Prioridad Baja";
                        }

                        container.context.className = bgColor;
                        container.context.title = txtPrioridad;

                        $('<div style="color: ' + txtColor + '; border-color: ' + bgColor + ';">' + prioridadCaso + '</div>').appendTo(container);
                    },
                },
                {
                    caption: 'Caso',
                    dataField: 'IntIdEvento',
                    dataType: 'number',
                },
                {
                    caption: 'Tipo',
                    dataField: 'StrTipoEvento',
                    dataType: 'string',
                    lookup: {
                        dataSource: DevExpress.data.AspNet.createStore({
                            key: 'StrIdTipo',
                            loadUrl: `${sessionStorage.getItem("RutaServicios")}api/TiposEvento/ObtenerLista`,
                            onBeforeSend(method, ajaxOptions) {
                                ajaxOptions.headers = {
                                    'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                                };
                            },
                        }),
                        valueExpr: 'StrIdTipo',
                        displayExpr: 'StrDescripcion',
                    }
                },
                //{
                //    caption: 'StrTipoEventoI',
                //    dataField: 'StrTipoEventoI'
                //},
                {
                    caption: 'Estado',
                    dataField: 'IntEstado',
                    dataType: 'string',
                    lookup: {
                        dataSource: DevExpress.data.AspNet.createStore({
                            key: 'IntIdEstado',
                            loadUrl: `${sessionStorage.getItem("RutaServicios")}api/Estados/ObtenerLista`,
                            onBeforeSend(method, ajaxOptions) {
                                ajaxOptions.headers = {
                                    'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                                };
                            },
                        }),
                        valueExpr: 'IntIdEstado',
                        displayExpr: 'StrDescripcion',
                    }
                },
                {
                    caption: 'Nivel',
                    dataField: 'IntNivel',
                    lookup: {
                        dataSource: DevExpress.data.AspNet.createStore({
                            key: 'IntIdNivel',
                            loadUrl: `${sessionStorage.getItem("RutaServicios")}api/NivelEvento/ObtenerLista`,
                            onBeforeSend(method, ajaxOptions) {
                                ajaxOptions.headers = {
                                    'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                                };
                            },
                        }),
                        valueExpr: 'IntIdNivel',
                        displayExpr: 'StrDescripcion',
                    }
                },
                {
                    caption: 'Tercero',
                    dataField: 'StrTercero',
                    dataType: 'string',
                    lookup: {
                        dataSource: DevExpress.data.AspNet.createStore({
                            key: 'StrIdTercero',
                            loadUrl: `${sessionStorage.getItem("RutaServicios")}api/Terceros/Obtener?valida_permiso=false`,
                            loadParams: { select: "['StrIdTercero', 'StrNombre']" },
                            onBeforeSend(method, ajaxOptions) {
                                ajaxOptions.headers = {
                                    'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                                };
                            },
                        }),
                        searchMode: "contains",
                        searchExpr: ['StrIdTercero', 'StrNombre'],
                        valueExpr: 'StrIdTercero',
                        displayExpr: function(item) {
                            if (!item) {
                                return '';
                            }

                            return `${item.StrIdTercero} - ${item.StrNombre}`;
                        },
                    },
                },
                {
                    caption: 'Recibió',
                    dataField: 'StrRecibio',
                    dataType: 'string',
                },
                {
                    caption: 'Fecha',
                    dataField: 'DatFecha',
                    dataType: 'datetime',
                    format: "yyyy-MM-dd hh:mm a",
                },                
                {
                    caption: 'Tiempo transcurrido',
                    dataField: 'StrTiempo',
                    calculateDisplayValue: function (rowData) {
                        // Obtener fechas del caso
                        let fechaFinCaso = rowData.DatFechaCerro ? rowData.DatFechaCerro : new Date();

                        // Calcular tiempo transcurrido
                        let diffTime = Math.abs(new Date(rowData.DatFecha).valueOf() - new Date(fechaFinCaso).valueOf());
                        let days = diffTime / (24*60*60*1000);
                        let hours = (days % 1) * 24;
                        let minutes = (hours % 1) * 60;
                        let secs = (minutes % 1) * 60;
                        [days, hours, minutes, secs] = [Math.floor(days), Math.floor(hours), Math.floor(minutes), Math.floor(secs)]

                        let totalHoras = diffTime / 3600000;

                        return Math.floor(totalHoras) + ":" + minutes + ":" + secs;
                    }
                },
                {
                    caption: 'Atendió',
                    dataField: 'StrAtendio',
                    dataType: 'string',
                },
                {
                    caption: 'Fecha de atención',
                    dataField: 'DatFechaSol',
                    dataType: 'date',
                    visible: false
                },  
                {
                    caption: 'Última actualización',
                    dataField: 'DatFechaUltAct',
                    dataType: 'datetime',
                    format: "yyyy-MM-dd hh:mm a",
                },
                {
                    caption: 'Fecha proyectada',
                    dataField: 'DatFechaProy',
                    dataType: 'date',
                    format: "yyyy-MM-dd",
                    visible: false
                },
                {
                    caption: 'Segunda fecha proyectada',
                    dataField: 'DatFecha2',
                    dataType: 'date',
                    format: "yyyy-MM-dd",
                    visible: false
                },
                {
                    caption: 'Fecha de cierre',
                    dataField: 'DatFechaCerro',
                    dataType: 'date',
                    format: "yyyy-MM-dd",
                    visible: false
                },                
                //{
                //    caption: 'StrSolicito',
                //    dataField: 'StrSolicito'
                //},                              
                //{
                //    caption: 'IntEmpresa',
                //    dataField: 'IntEmpresa'
                //},
                //{
                //    caption: 'IntTransaccion',
                //    dataField: 'IntTransaccion'
                //},
                //{
                //    caption: 'IntDocumento',
                //    dataField: 'IntDocumento'
                //},
                //{
                //    caption: 'Oportunidad',
                //    dataField: 'Oportunidad'
                //},                
                //{
                //    caption: 'StrUsuarioAsignado',
                //    dataField: 'StrUsuarioAsignado'
                //},
                //{
                //    caption: 'StrUsuarioCerro',
                //    dataField: 'StrUsuarioCerro'
                //},
                //{
                //    caption: 'StrReferencia',
                //    dataField: 'StrReferencia'
                //},                
                //{
                //    caption: 'StrDescripcion',
                //    dataField: 'StrDescripcion'
                //},
                //{
                //    caption: 'StrDiagnostico',
                //    dataField: 'StrDiagnostico'
                //},
                //{
                //    caption: 'DatFechaDiagnostico',
                //    dataField: 'DatFechaDiagnostico'
                //},                
                //{
                //    caption: 'DatFecha3',
                //    dataField: 'DatFecha3'
                //},
                //{
                //    caption: 'DatFecha4',
                //    dataField: 'DatFecha4'
                //},
                //{
                //    caption: 'StrSolucion',
                //    dataField: 'StrSolucion'
                //},
                //{
                //    caption: 'StrCausa',
                //    dataField: 'StrCausa'
                //},
                //{
                //    caption: 'StrArea',
                //    dataField: 'StrArea'
                //},
                //{
                //    caption: 'IntValor',
                //    dataField: 'IntValor'
                //},
                //{
                //    caption: 'IntActualizado',
                //    dataField: 'IntActualizado'
                //},                                
                //{
                //    caption: 'StrVersion',
                //    dataField: 'StrVersion'
                //},
                //{
                //    caption: 'IntReqAccion',
                //    dataField: 'IntReqAccion'
                //},
                //{
                //    caption: 'IntAccion',
                //    dataField: 'IntAccion'
                //},
                //{
                //    caption: 'IntSatisfaccion',
                //    dataField: 'IntSatisfaccion'
                //},
                //{
                //    caption: 'IntEnvioEmail',
                //    dataField: 'IntEnvioEmail'
                //},
                //{
                //    caption: 'IntEventoOrigen',
                //    dataField: 'IntEventoOrigen'
                //},
                //{
                //    caption: 'DatFechaInicio',
                //    dataField: 'DatFechaInicio'
                //},
                //{
                //    caption: 'StrParametro4',
                //    dataField: 'StrParametro4'
                //},
                //{
                //    caption: 'IntPorAvance',
                //    dataField: 'IntPorAvance'
                //},
            ],
            masterDetail: {
                enabled: false,
                template(container, options) {
                    // Obtener info caso
                    const currentCasoData = options.data;
                    
                    container.append($(`<div class="infoCaso"><p class="solicitaCaso" style="line-height: 15px;"><b>Solicita:</b> ${currentCasoData.StrSolicito}</p><p class="sintomaCaso" style="line-height: 15px;"><b>Síntoma:</b> ${currentCasoData.StrDescripcion}</p><p class="solucionCaso" style="line-height: 15px;"><b>Solución:</b> ${currentCasoData.StrSolucion}</p></div>`));
                },
            },
        });
    }

    /*
    //Eliminar Casos
    $rootScope.EliminarCajas = function (Casos) {
        SrvCasos.Eliminar(Casos).then(function (data) {
            AlmacenCasos.push([{
                type: "remove",
                key: Casos
            }]);

            DevExpress.ui.notify("Registro eliminado con éxito", 'success', 3000);
        });
    }

    // Botón actualizar
    $("#BtnActualizarCajas").dxButton({
        icon: "refresh", elementAttr: { title: "Actualizar" },
        onClick: function (e) {
            Maestro_Casos_Obtener();
        }
    });
    */

    //Carga los Datos al array
    $rootScope.cargarCasos = function (data) {
        if (data != "") {
            data.forEach(function (d) {
                Casos_Storage = d;
                AlmacenCasos.push([{ type: "insert", data: Casos_Storage }]);
            });
        }
        //$("#gridCasos").dxDataGrid("instance").refresh();
    }
});



/*
//Controlador de gestión de la Cajas
app.controller('GestionCajasController', function GestionCajasController($scope, $rootScope, $location, SrvComboTabla, SrvListaGenerica, SrvCasos) {

    var lista_modulos = JSON.parse(sessionStorage.getItem("ListadoModulos"));
    if (lista_modulos != undefined || lista_modulos != null) {

        for (var i = 0; i < lista_modulos.length; i++) {
            if (lista_modulos[i].AplicacionCodigo == sessionStorage.getItem("AplicacionCodigo")) {
                $rootScope.Edicion = lista_modulos[i].EdicionAplicativo;
                break;
            }
        }
    }

    var Datos_Cajas_StrIdCaja,
        Datos_Cajas_StrDescripcion,
        Datos_Cajas_IntActiva,
        Datos_Cajas_IntEstado,
        Datos_Cajas_IntActivaTope,
        Datos_Cajas_IntValorTope,
        Datos_Cajas_IntBase,
        Datos_Cajas_IntVentas,
        Datos_Cajas_IntRecaudos,
        Datos_Cajas_IntRetiros,
        Datos_Cajas_IntSaldo,
        Datos_Cajas_DatFechaA,
        Datos_Cajas_StrIdUsuarioA,
        Datos_Cajas_DatFechaC,
        Datos_Cajas_StrIdUsuarioC,
        Datos_Cajas_IntEstado2,
        Datos_Cajas_StrIdUsuarioO,
        Datos_Cajas_Intturno,
        Datos_Cajas_DatFechaO,
        Datos_Cajas_IntPermiteCierreSaldo,
        Datos_Cajas_IntTopeRetiro,
        Datos_Cajas_StrPlacaCaja,
        Datos_Cajas_StrUbicacionCaja,
        Datos_Cajas_StrTipoCaja;

	Proceso = "Nuevo";

    var ValidarGestionCajas = "ValidarGestionCajas";
    $("#validacion_Cajas").dxValidationSummary(
	{
	    validationGroup: ValidarGestionCajas
	});
  
    //Consultar Usuarios Caja
    function consultarUsuariosCajas(parametro_filtro) {

        //Grid usuarios caja
        $("#gridUsuariosCaja").dxDataGrid({
            dataSource: DevExpress.data.AspNet.createStore({
                key: 'IdSeguridad',
                loadUrl: sessionStorage.getItem("RutaServicios") + 'api/UsuariosCaja/ConsultarNew',
                insertUrl: sessionStorage.getItem("RutaServicios") + 'api/UsuariosCaja/Insertar?param_filtro=' + parametro_filtro,
                updateUrl: sessionStorage.getItem("RutaServicios") + 'api/UsuariosCaja/ActualizarNew',
                deleteUrl: sessionStorage.getItem("RutaServicios") + 'api/UsuariosCaja/Eliminar',
                onBeforeSend: function (method, ajaxOptions) {

                    ajaxOptions.data.filter = "['IntIdEvento','" + parametro_filtro + "']"

                    ajaxOptions.headers = {
                        'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                    };
                }
            }),
            sorting: {
                mode: 'multiple',
            },
            keyboardNavigation: {
                enterKeyAction: 'startEdit',
                enterKeyDirection: 'row',
                editOnKeyPress: true,
            },
            editing: {
                mode: "row",
                startEditAction: 'dblClick',
                allowUpdating: true,
                allowAdding: true,
                allowDeleting: true,
                useIcons: true,
                newRowPosition: 'last',
                "texts": {
                    addRow: "Agregar una fila",
                    cancelAllChanges: "Descartar cambios",
                    cancelRowChanges: "Cancelar",
                    confirmDeleteMessage: "¿Está seguro que quiere eliminar este registro?",
                    deleteRow: "Eliminar",
                    editRow: "Editar",
                    saveAllChanges: "Salvar cambios",
                    saveRowChanges: "Salvar",
                    undeleteRow: "Recuperar",
                    validationCancelChanges: "Cancelar cambios"
                },
            },
            rowAlternationEnabled: true,
            showRowLines: true,
            showColumnLines: true,
            showBorders: true,
            focusedRowEnabled: true,
            key: ["IdSeguridad"],
            filterRow: {
                visible: true,
                //applyFilter: "auto"
            },
            headerFilter: {
                visible: true
            },

            // Insertar
            onRowInserting: function (e) {
                $("#gridUsuariosCaja").dxDataGrid({ focusedRowKey: "" });
                DevExpress.ui.notify("Registro guardado", 'success', 3000);
            },

            //Actualizar
            onRowUpdating: function (e) {
                DevExpress.ui.notify("Registro actualizado", 'success', 3000);
            },

            //Eliminar
            onRowRemoved: function (e) {
                DevExpress.ui.notify("Registro eliminado con éxito", 'success', 3000);
            },

            onToolbarPreparing: function (e) {
                var dataGrid = e.component;

                e.toolbarOptions.items.unshift({
                    location: "after",
                    widget: "dxButton",
                    options: {
                        icon: "refresh", elementAttr: { title: "Actualizar" },
                        onClick: function () {
                            $("#gridUsuariosCaja").dxDataGrid("instance").refresh();
                        }
                    }
                })
            },
            columns: [
                {
                    caption: 'Usuario',
                    dataField: 'strIdUsuario',
                    setCellValue(rowData, value) {
                        rowData.strIdUsuario = value;
                    },
                    lookup: {
                        dataSource: DevExpress.data.AspNet.createStore({
                            key: 'StrIdUsuario',
                            loadUrl: `${sessionStorage.getItem("RutaServicios")}api/Usuarios/ConsultarNew`,
                            onBeforeSend(method, ajaxOptions) {
                                ajaxOptions.headers = {
                                    'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                                };
                            },
                        }),
                        valueExpr: 'StrIdUsuario',
                        displayExpr: 'StrNombre',
                        searchExpr: ['StrIdUsuario', 'StrNombre'] 
                    },
                    validationRules: [{
                        type: 'required',
                        message: 'Este campo es requerido',
                    }],
                }
            ]
        });
     }
  
    //Consultar Vendedores Caja
    function consultarVendedoresCajas(parametro_filtro2) {

        //Grid vendedores caja
        $("#gridVendedoresCaja").dxDataGrid({
            dataSource: DevExpress.data.AspNet.createStore({
                key: 'IdSeguridad',
                loadUrl: sessionStorage.getItem("RutaServicios") + 'api/VendedoresCaja/ConsultarNew',
                insertUrl: sessionStorage.getItem("RutaServicios") + 'api/VendedoresCaja/Insertar?param_filtro=' + parametro_filtro2,
                updateUrl: sessionStorage.getItem("RutaServicios") + 'api/VendedoresCaja/ActualizarNew',
                deleteUrl: sessionStorage.getItem("RutaServicios") + 'api/VendedoresCaja/Eliminar',
                onBeforeSend: function (method, ajaxOptions) {

                    ajaxOptions.data.filter = "['IntIdEvento','" + parametro_filtro2 + "']"

                    ajaxOptions.headers = {
                        'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                    };
                }
            }),
            sorting: {
                mode: 'multiple',
            },
            keyboardNavigation: {
                enterKeyAction: 'startEdit',
                enterKeyDirection: 'row',
                editOnKeyPress: true,
            },
            editing: {
                mode: "row",
                startEditAction: 'dblClick',
                allowUpdating: true,
                allowAdding: true,
                allowDeleting: true,
                useIcons: true,
                newRowPosition: 'last',
                "texts": {
                    addRow: "Agregar una fila",
                    cancelAllChanges: "Descartar cambios",
                    cancelRowChanges: "Cancelar",
                    confirmDeleteMessage: "¿Está seguro que quiere eliminar este registro?",
                    deleteRow: "Eliminar",
                    editRow: "Editar",
                    saveAllChanges: "Salvar cambios",
                    saveRowChanges: "Salvar",
                    undeleteRow: "Recuperar",
                    validationCancelChanges: "Cancelar cambios"
                },
            },
            rowAlternationEnabled: true,
            showRowLines: true,
            showColumnLines: true,
            showBorders: true,
            focusedRowEnabled: true,
            key: ["IdSeguridad"],
            filterRow: {
                visible: true,
                //applyFilter: "auto"
            },
            headerFilter: {
                visible: true
            },

            // Insertar
            onRowInserting: function (e) {
                $("#gridVendedoresCaja").dxDataGrid({ focusedRowKey: "" });
                DevExpress.ui.notify("Registro guardado", 'success', 3000);
            },

            //Actualizar
            onRowUpdating: function (e) {
                DevExpress.ui.notify("Registro actualizado", 'success', 3000);
            },

            //Eliminar
            onRowRemoved: function (e) {
                DevExpress.ui.notify("Registro eliminado con éxito", 'success', 3000);
            },

            onToolbarPreparing: function (e) {
                var dataGrid = e.component;

                e.toolbarOptions.items.unshift({
                    location: "after",
                    widget: "dxButton",
                    options: {
                        icon: "refresh", elementAttr: { title: "Actualizar" },
                        onClick: function () {
                            $("#gridVendedoresCaja").dxDataGrid("instance").refresh();
                        }
                    }
                })
            },
            columns: [
                {
                    caption: 'Vendedor',
                    dataField: 'StrIdVendedor',
                    setCellValue(rowData, value) {
                        rowData.StrIdVendedor = value;
                    },
                    lookup: {
                        dataSource: DevExpress.data.AspNet.createStore({
                            key: 'StrIdVendedor',
                            loadUrl: `${sessionStorage.getItem("RutaServicios")}api/Vendedores/ObtenerLista`,
                            onBeforeSend(method, ajaxOptions) {
                                ajaxOptions.headers = {
                                    'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                                };
                            },
                        }),
                        valueExpr: 'StrIdVendedor',
                        displayExpr: 'StrNombre',
                        searchExpr: ['StrIdVendedor', 'StrNombre']
                    },
                    validationRules: [{
                        type: 'required',
                        message: 'Este campo es requerido',
                    }],
                }
            ]
        });
    }

    // Código
    $('#txtCajas_StrIdCaja').dxTextBox({
        tabIndex: codpermiso_Casos + '0',
        accessKey: 'Cajas_StrIdCaja',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Cajas_StrIdCaja = data.value;

            // Validar campo vacío
            if (Datos_Cajas_StrIdCaja == '' || Datos_Cajas_StrIdCaja == null || Datos_Cajas_StrIdCaja.length > 50) {
                $('#txtCajas_StrIdCaja').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionCajas,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Código requerido(a)'
                    },
                    {
                        type: "stringLength",
                        max: 50,
                        min: 1,
                        message: "Código permite máximo 50 caracteres."
                    }
                    ]
                });
            }
        },
        //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
        onFocusOut: function (data) {
            if (Proceso == 'Nuevo') {
                MaestroExiste_v2(AlmacenCasos, 'IntIdEvento', data.component._changedValue, 'Cajas');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionCajas,
        validationRules: [
        {
            type: 'required',
            message: 'Código requerido(a)'
        },
        {
            type: "stringLength",
            max: 50,
            min: 1,
            message: "Código permite máximo 50 caracteres."
        }
        ]
    });

    $('#txtCajas_StrDescripcion').dxTextBox({
        tabIndex: codpermiso_Casos + '1',
        accessKey: 'Cajas_StrDescripcion',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Cajas_StrDescripcion = data.value;

            // Validar campo vacío
            if (Datos_Cajas_StrDescripcion == '' || Datos_Cajas_StrDescripcion == null || Datos_Cajas_StrDescripcion.length > 50) {
                $('#txtCajas_StrDescripcion').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionCajas,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Descripcion requerido(a)'
                    },
                    {
                        type: "stringLength",
                        max: 50,
                        min: 1,
                        message: "Descripción permite máximo 50 caracteres."
                    }
                    ]
                });
            }
        },
    }).dxValidator({
        validationGroup: ValidarGestionCajas,
        validationRules: [
        {
            type: 'required',
            message: 'StrDescripcion requerido(a)'
        },
        {
            type: "stringLength",
            max: 50,
            min: 1,
            message: "Descripción permite máximo 50 caracteres."
        }
        ]
    });

    $('#txtCajas_IntActiva').dxCheckBox({
        tabIndex: codpermiso_Casos + '2',
        iconSize: 20,
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Cajas_IntActiva = data.value;
        },
    });

    $('#txtCajas_IntTopeRetiro').dxNumberBox({
        tabIndex: codpermiso_Casos + '3',
        accessKey: 'Cajas_IntTopeRetiro',
        format: {
            type: "fixedPoint",
            precision: ptro_gen_valor_decimales
        },
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Cajas_IntTopeRetiro = data.value;

            // Validar campo vacío
            if (Datos_Cajas_IntTopeRetiro == '' || Datos_Cajas_IntTopeRetiro == null || Datos_Cajas_IntTopeRetiro > 18.0) {
                $('#txtCajas_IntTopeRetiro').dxNumberBox({}).dxValidator({
                    validationGroup: ValidarGestionCajas,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Tope Retiro requerido(a)'
                    },
                    {
                        type: "numeric",
                        max: 18.0,
                        min: 1,
                        message: "Tope Retiro permite máximo 18 caracteres."
                    }
                    ]
                });
            }
        },
    }).dxValidator({
        validationGroup: ValidarGestionCajas,
        validationRules: [
        {
            type: 'required',
            message: 'Tope Retiro requerido(a)'
        },
        {
            type: "numeric",
            max: 18.0,
            min: 1,
            message: "Tope Retiro permite máximo 18 caracteres."
        }
        ]
    });

    $('#txtCajas_IntValorTope').dxNumberBox({
        tabIndex: codpermiso_Casos + '4',
        accessKey: 'Cajas_IntValorTope',
        format: {
            type: "fixedPoint",
            precision: ptro_gen_valor_decimales
        },
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Cajas_IntValorTope = data.value;

            // Validar campo vacío
            if (Datos_Cajas_IntValorTope == '' || Datos_Cajas_IntValorTope == null) {
                $('#txtCajas_IntValorTope').dxNumberBox({}).dxValidator({
                    validationGroup: ValidarGestionCajas,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Tope Venta requerido(a)'
                    },
                    {
                        type: "numeric",
                        max: 18.0,
                        min: 1,
                        message: "Tope Venta permite máximo 18 caracteres."
                    }
                    ]
                });
            }
        },
    }).dxValidator({
        validationGroup: ValidarGestionCajas,
        validationRules: [
        {
            type: 'required',
            message: 'Tope Venta requerido(a)'
        },
        {
            type: "numeric",
            max: 18.0,
            min: 1,
            message: "Tope Venta permite máximo 18 caracteres."
        }
        ]
    });

    $('#txtCajas_IntPermiteCierreSaldo').dxCheckBox({
        iconSize: 20,
        tabIndex: codpermiso_Casos + '5',
        accessKey: 'Cajas_IntPermiteCierreSaldo',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Cajas_IntPermiteCierreSaldo = data.value;
        },
    });

    $('#txtCajas_IntEstado').dxSwitch({
        width: 80,
        readOnly: true,
        rtlEnabled: true,
        switchedOnText: 'Abierta',
        switchedOffText: 'Cerrada',
        accessKey: 'Cajas_IntEstado',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Cajas_IntEstado = data.value;
        },
    });

    // Placa caja
    $('#txtCajas_StrPlacaCaja').dxTextBox({
        tabIndex: codpermiso_Casos + '6',
        accessKey: 'txtCajas_StrPlacaCaja',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Cajas_StrPlacaCaja = data.value;

            // Validar campo vacío
            if (Datos_Cajas_StrPlacaCaja == '' || Datos_Cajas_StrPlacaCaja == null || Datos_Cajas_StrPlacaCaja.length > 50) {
                $('#txtCajas_StrDescripcion').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionCajas,
                    validationRules: [
                        {
                            type: "stringLength",
                            max: 50,
                            min: 1,
                            message: "Placa caja permite máximo 50 caracteres."
                        }
                    ]
                });
            }
        },
    }).dxValidator({
        validationGroup: ValidarGestionCajas,
        validationRules: [
            {
                type: "stringLength",
                max: 50,
                min: 1,
                message: "Placa caja permite máximo 50 caracteres."
            }
        ]
    });

    // Ubicación
    $('#txtCajas_StrUbicacionCaja').dxTextBox({
        tabIndex: codpermiso_Casos + '7',
        accessKey: 'txtCajas_StrUbicacionCaja',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Cajas_StrUbicacionCaja = data.value;

            // Validar campo vacío
            if (Datos_Cajas_StrUbicacionCaja == '' || Datos_Cajas_StrUbicacionCaja == null || Datos_Cajas_StrUbicacionCaja.length > 50) {
                $('#txtCajas_StrUbicacionCaja').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionCajas,
                    validationRules: [
                        {
                            type: "stringLength",
                            max: 50,
                            min: 1,
                            message: "Ubicación permite máximo 50 caracteres."
                        }
                    ]
                });
            }
        },
    }).dxValidator({
        validationGroup: ValidarGestionCajas,
        validationRules: [
            {
                type: "stringLength",
                max: 50,
                min: 1,
                message: "Ubicación permite máximo 50 caracteres."
            }
        ]
    });

    // Tipo caja
    $('#txtCajas_StrTipoCaja').dxTextBox({
        tabIndex: codpermiso_Casos + '8',
        accessKey: 'txtCajas_StrTipoCaja',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Cajas_StrTipoCaja = data.value;

            // Validar campo vacío
            if (Datos_Cajas_StrTipoCaja == '' || Datos_Cajas_StrTipoCaja == null || Datos_Cajas_StrTipoCaja.length > 50) {
                $('#txtCajas_StrTipoCaja').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionCajas,
                    validationRules: [
                        {
                            type: "stringLength",
                            max: 50,
                            min: 1,
                            message: "Tipo caja permite máximo 50 caracteres."
                        }
                    ]
                });
            }
        },
    }).dxValidator({
        validationGroup: ValidarGestionCajas,
        validationRules: [
            {
                type: "stringLength",
                max: 50,
                min: 1,
                message: "Tipo caja permite máximo 50 caracteres."
            }
        ]
    });

    // Botón Guardar
    $("#BtnGuardarCajas").dxButton({
        tabIndex: codpermiso_Casos + '9',
        icon: 'save',
        text: "Guardar",
        type: "default",
        validationGroup: ValidarGestionCajas,
        onClick: function (e) {
            // Validar campo vacío
            if (Datos_Cajas_StrIdCaja == '' || Datos_Cajas_StrIdCaja == null) {
                $('#txtCajas_StrIdCaja').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionCajas,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Código requerido'
                    },
                    {
                        type: "stringLength",
                        max: 50,
                        min: 1,
                        message: "Código permite máximo 50 caracteres."
                    }
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_Cajas_StrDescripcion == '' || Datos_Cajas_StrDescripcion == null) {
                $('#txtCajas_StrDescripcion').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionCajas,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Descripción requerida'
                    },
                    {
                        type: "stringLength",
                        max: 50,
                        min: 1,
                        message: "Descripción permite máximo 50 caracteres."
                    }
                    ]
                });
            }

            var result = e.validationGroup.validate();
            if (result.isValid) {
                GuardarCajas();
            }
        }
    });
    
    // Botón Cancelar
    $("#BtnCancelarCajas").dxButton({
        tabIndex: -1,
        icon: "close",
        text: "Cerrar",
        type: "normal",
        onClick: function (e) {
            CasosIrAConsulta();
        }
    });

    // Guardar Cajas
    function GuardarCajas() {
        //Nuevo
        if (Proceso == "Nuevo") {

            if (Datos_Cajas_IntActiva == true) {
                Datos_Cajas_IntActiva = 1;
            } else {
                Datos_Cajas_IntActiva = 0;
            }

            if (Datos_Cajas_IntPermiteCierreSaldo == true) {
                Datos_Cajas_IntPermiteCierreSaldo = 1;
            } else {
                Datos_Cajas_IntPermiteCierreSaldo = 0;
            }

            if(Datos_Cajas_IntEstado == true){
                Datos_Cajas_IntEstado = 1;
            } else {
                Datos_Cajas_IntEstado = 0;
            }

            var ObjCajas = ({
                IntIdEvento: Datos_Cajas_StrIdCaja,
                StrDescripcion: Datos_Cajas_StrDescripcion,
                IntActiva: Datos_Cajas_IntActiva,
                IntEstado: Datos_Cajas_IntEstado,
                IntActivaTope: Datos_Cajas_IntActivaTope,
                IntValorTope: Datos_Cajas_IntValorTope,
                IntBase: Datos_Cajas_IntBase,
                IntVentas: Datos_Cajas_IntVentas,
                IntRecaudos: Datos_Cajas_IntRecaudos,
                IntRetiros: Datos_Cajas_IntRetiros,
                IntSaldo: Datos_Cajas_IntSaldo,
                DatFechaA: Datos_Cajas_DatFechaA,
                StrIdUsuarioA: Datos_Cajas_StrIdUsuarioA,
                DatFechaC: Datos_Cajas_DatFechaC,
                StrIdUsuarioC: Datos_Cajas_StrIdUsuarioC,
                IntEstado2: Datos_Cajas_IntEstado2,
                StrIdUsuarioO: Datos_Cajas_StrIdUsuarioO,
                Intturno: Datos_Cajas_Intturno,
                DatFechaO: Datos_Cajas_DatFechaO,
                IntPermiteCierreSaldo: Datos_Cajas_IntPermiteCierreSaldo,
                IntTopeRetiro: Datos_Cajas_IntTopeRetiro,
                StrPlacaCaja: Datos_Cajas_StrPlacaCaja,
                StrUbicacionCaja: Datos_Cajas_StrUbicacionCaja,
                StrTipoCaja: Datos_Cajas_StrTipoCaja,
            });

            SrvCasos.Guardar(ObjCajas).then(function (data) {
                data = data.Datos;
                var NuevaCajas = [{
                    IntIdEvento: data.IntIdEvento,
                    StrDescripcion: data.StrDescripcion,
                    IntActiva: data.IntActiva,
                    IntEstado: data.IntEstado,
                    IntActivaTope: data.IntActivaTope,
                    IntValorTope: data.IntValorTope,
                    IntBase: data.IntBase,
                    IntVentas: data.IntVentas,
                    IntRecaudos: data.IntRecaudos,
                    IntRetiros: data.IntRetiros,
                    IntSaldo: data.IntSaldo,
                    DatFechaA: data.DatFechaA,
                    StrIdUsuarioA: data.StrIdUsuarioA,
                    DatFechaC: data.DatFechaC,
                    StrIdUsuarioC: data.StrIdUsuarioC,
                    IntEstado2: data.IntEstado2,
                    StrIdUsuarioO: data.StrIdUsuarioO,
                    Intturno: data.Intturno,
                    DatFechaO: data.DatFechaO,
                    IntPermiteCierreSaldo: data.IntPermiteCierreSaldo,
                    IntTopeRetiro: data.IntTopeRetiro,
                    StrPlacaCaja: data.StrPlacaCaja,
                    StrUbicacionCaja: data.StrUbicacionCaja,
                    StrTipoCaja: data.StrTipoCaja,
                }];

                CodigoCasosGlobal = data.IntIdEvento;
                $rootScope.cargarCasos(NuevaCajas);
                FocoRegistro(data.IntIdEvento);
                //$("#gridCasos").dxDataGrid("instance").refresh();
                //$("#gridCasos").dxDataGrid("instance").focus();

                DevExpress.ui.notify("Registro almacenado correctamente.", 'success', 3000);

                if ($rootScope.Edicion >= 1) {
                    $rootScope.editarCajas(data);
                } else {
                    CasosIrAConsulta();
                }
            },
            function (response) {
			    $('#Cajas_StrIdCaja').focus();
			});
        }

        //Editar
        if (Proceso == "Editar") {

            if (Datos_Cajas_IntActiva == true) {
                Datos_Cajas_IntActiva = 1;
            } else {
                Datos_Cajas_IntActiva = 0;
            }

            if (Datos_Cajas_IntPermiteCierreSaldo == true) {
                Datos_Cajas_IntPermiteCierreSaldo = 1;
            } else {
                Datos_Cajas_IntPermiteCierreSaldo = 0;
            }

            if (Datos_Cajas_IntEstado == true) {
                Datos_Cajas_IntEstado = 1;
            } else {
                Datos_Cajas_IntEstado = 0;
            }

            var ObjCajas = ({
                IntIdEvento: Datos_Cajas_StrIdCaja,
                StrDescripcion: Datos_Cajas_StrDescripcion,
                IntActiva: Datos_Cajas_IntActiva,
                IntEstado: Datos_Cajas_IntEstado,
                IntActivaTope: Datos_Cajas_IntActivaTope,
                IntValorTope: Datos_Cajas_IntValorTope,
                IntBase: Datos_Cajas_IntBase,
                IntVentas: Datos_Cajas_IntVentas,
                IntRecaudos: Datos_Cajas_IntRecaudos,
                IntRetiros: Datos_Cajas_IntRetiros,
                IntSaldo: Datos_Cajas_IntSaldo,
                DatFechaA: Datos_Cajas_DatFechaA,
                StrIdUsuarioA: Datos_Cajas_StrIdUsuarioA,
                DatFechaC: Datos_Cajas_DatFechaC,
                StrIdUsuarioC: Datos_Cajas_StrIdUsuarioC,
                IntEstado2: Datos_Cajas_IntEstado2,
                StrIdUsuarioO: Datos_Cajas_StrIdUsuarioO,
                Intturno: Datos_Cajas_Intturno,
                DatFechaO: Datos_Cajas_DatFechaO,
                IntPermiteCierreSaldo: Datos_Cajas_IntPermiteCierreSaldo,
                IntTopeRetiro: Datos_Cajas_IntTopeRetiro,
                StrPlacaCaja: Datos_Cajas_StrPlacaCaja,
                StrUbicacionCaja: Datos_Cajas_StrUbicacionCaja,
                StrTipoCaja: Datos_Cajas_StrTipoCaja,
            });

            SrvCasos.Editar(ObjCajas, CodigoCasosGlobal).then(function (data) {
                data = data.Datos;
                var CajasActualizada = {
                    IntIdEvento: data.IntIdEvento,
                    StrDescripcion: data.StrDescripcion,
                    IntActiva: data.IntActiva,
                    IntEstado: data.IntEstado,
                    IntActivaTope: data.IntActivaTope,
                    IntValorTope: data.IntValorTope,
                    IntBase: data.IntBase,
                    IntVentas: data.IntVentas,
                    IntRecaudos: data.IntRecaudos,
                    IntRetiros: data.IntRetiros,
                    IntSaldo: data.IntSaldo,
                    DatFechaA: data.DatFechaA,
                    StrIdUsuarioA: data.StrIdUsuarioA,
                    DatFechaC: data.DatFechaC,
                    StrIdUsuarioC: data.StrIdUsuarioC,
                    IntEstado2: data.IntEstado2,
                    StrIdUsuarioO: data.StrIdUsuarioO,
                    Intturno: data.Intturno,
                    DatFechaO: data.DatFechaO,
                    IntPermiteCierreSaldo: data.IntPermiteCierreSaldo,
                    IntTopeRetiro: data.IntTopeRetiro,
                    StrPlacaCaja: data.StrPlacaCaja,
                    StrUbicacionCaja: data.StrUbicacionCaja,
                    StrTipoCaja: data.StrTipoCaja,
                };

                //Si solo cambio datos de la Cajas, entonces solo hacemos update
                AlmacenCasos.push([{
                    type: "update",
                    key: CodigoCasosGlobal,
                    data: CajasActualizada
                }]);

                CodigoCasosGlobal = data.IntIdEvento;
                limpiarCajas();
                FocoRegistro(data.IntIdEvento);
                //$("#gridCasos").dxDataGrid("instance").refresh();
                //$("#gridCasos").dxDataGrid("instance").focus();
                DevExpress.ui.notify("Registro almacenado correctamente.", 'success', 3000);

                CasosIrAConsulta();
            }, function (response) {
                $('#Cajas_StrIdCaja').focus();
            });
        }
    }

    function FocoRegistro(registro) {
        setTimeout(function () {
            $("#gridCasos").dxDataGrid({ focusedRowKey: registro });
        }, 500);
    }

    //Nuevo
    $rootScope.nuevaCajas = function () {
        // Limpiar formulario
        limpiarCajas();
        Proceso = "Nuevo";

        $('input[accesskey="Cajas_StrIdCaja"]').attr('id', 'Cajas_StrIdCaja');
        setTimeout(function () {
            $('#Cajas_StrIdCaja').focus();
        }, 300);

        //$("#contenedor_tabs_cajas").hide();
        
        $("#tabs_Cajas_Vendedores").hide();
        $("#tabs_Cajas_Vendedores").removeClass("active");

        $("#tabs_Cajas_Usuarios").hide();
        $("#tabs_Cajas_Usuarios").removeClass("active");

        $("#tabs_Cajas_InfoPOSE").show();
        $("#tabs_Cajas_InfoPOSE").addClass("active");
    }

    //Editar
    $rootScope.editarCajas = function (data) {
        CodigoCasosGlobal = data.IntIdEvento;
        //MODIFICAR EL SEGUNDO PARAMETRO SEGUN SEA EL CASO (BLOQUEO)
        Set_Cajas_StrIdCaja(data.IntIdEvento, true);
        Set_Cajas_StrDescripcion(data.StrDescripcion, false);
        Set_Cajas_IntActiva(data.IntActiva, false);
        Set_Cajas_IntEstado(data.IntEstado, false);
        Set_Cajas_IntActivaTope(data.IntActivaTope, true);
        Set_Cajas_IntValorTope(data.IntValorTope, false);
        Set_Cajas_IntBase(data.IntBase, true);
        Set_Cajas_IntVentas(data.IntVentas, true);
        Set_Cajas_IntRecaudos(data.IntRecaudos, true);
        Set_Cajas_IntRetiros(data.IntRetiros, true);
        Set_Cajas_IntSaldo(data.IntSaldo, true);
        Set_Cajas_DatFechaA(data.DatFechaA, true);
        Set_Cajas_StrIdUsuarioA(data.StrIdUsuarioA, true);
        Set_Cajas_DatFechaC(data.DatFechaC, true);
        Set_Cajas_StrIdUsuarioC(data.StrIdUsuarioC, true);
        Set_Cajas_IntEstado2(data.IntEstado2, true);
        Set_Cajas_StrIdUsuarioO(data.StrIdUsuarioO, true);
        Set_Cajas_Intturno(data.Intturno, true);
        Set_Cajas_DatFechaO(data.DatFechaO, true);
        Set_Cajas_IntPermiteCierreSaldo(data.IntPermiteCierreSaldo, false);
        Set_Cajas_IntTopeRetiro(data.IntTopeRetiro, false);
        Set_Cajas_StrPlacaCaja(data.StrPlacaCaja, false);
        Set_Cajas_StrUbicacionCaja(data.StrUbicacionCaja, false);
        Set_Cajas_StrTipoCaja(data.StrTipoCaja, false);

        Proceso = "Editar";

        $('input[accesskey="Cajas_StrDescripcion"]').attr('id', 'Cajas_StrDescripcion');
        setTimeout(function () {
            $('#Cajas_StrDescripcion').focus();
        }, 300);

        consultarUsuariosCajas(data.IntIdEvento);
        consultarVendedoresCajas(data.IntIdEvento);

        if ($rootScope.Edicion >= 1) {

            $("#contenedor_tabs_cajas").show();

            $("#tabs_Cajas_Usuarios").click();
            $("#tabs_Cajas_Usuarios").show();
            $("#tabs_Cajas_Usuarios").addClass("active");

            $("#tabs_Cajas_Vendedores").show();
            $("#tabs_Cajas_Vendedores").removeClass("active");

            $("#tabs_Cajas_InfoPOSE").show();
            $("#tabs_Cajas_InfoPOSE").removeClass("active");
        } else {

            $("#contenedor_tabs_cajas").hide();

            $("#tabs_Cajas_Vendedores").hide();
            $("#tabs_Cajas_Vendedores").removeClass("active");

            $("#tabs_Cajas_Usuarios").hide();
            $("#tabs_Cajas_Usuarios").removeClass("active");

            $("#tabs_Cajas_InfoPOSE").hide();
            $("#tabs_Cajas_InfoPOSE").removeClass("active");
        }
    }

    // Función para limpiar el formulario de Cajas
    limpiarCajas = function () {
        //AGREGAR EL PARAMETRO FALSE SI SE DESEA DESBLOQUEAR
        Set_Cajas_StrIdCaja('', false);
        Set_Cajas_StrDescripcion('', false);
        Set_Cajas_IntActiva('', false);
        Set_Cajas_IntEstado('', false);
        Set_Cajas_IntActivaTope('', false);
        Set_Cajas_IntValorTope('', false);
        Set_Cajas_IntBase('', false);
        Set_Cajas_IntVentas('', false);
        Set_Cajas_IntRecaudos('', false);
        Set_Cajas_IntRetiros('', false);
        Set_Cajas_IntSaldo('', false);
        Set_Cajas_DatFechaA('', false);
        Set_Cajas_StrIdUsuarioA('', false);
        Set_Cajas_DatFechaC('', false);
        Set_Cajas_StrIdUsuarioC('', false);
        Set_Cajas_IntEstado2('', false);
        Set_Cajas_StrIdUsuarioO('', false);
        Set_Cajas_Intturno('', false);
        Set_Cajas_DatFechaO('', false);
        Set_Cajas_IntPermiteCierreSaldo('', false);
        Set_Cajas_IntTopeRetiro('', false);
        Set_Cajas_StrPlacaCaja('', false);
        Set_Cajas_StrUbicacionCaja('', false);
        Set_Cajas_StrTipoCaja('', false);

        Proceso = "Nuevo";
        $('.validation-summary-errors').remove();   
    }

    document.addEventListener('keyup', function (evt) {
        //Validamos tecla F2 para actualizar
        if (evt.key == 'F2' && Editar == "visibility") {
            //Validamos si la clave primaria del maestro esta llena
            if (CodigoCasosGlobal != undefined && CodigoCasosGlobal != "") {
                AlmacenCasos.byKey(CodigoCasosGlobal).done(function (data) {
                    CasosIrAGestion();
                    $rootScope.editarCajas(data);
                }).fail(function (error) {
                    console.log(error);
                });
            }
        }
    });
});
*/

/*
// Funciones para asignar valores a los campos
function Set_Cajas_StrIdCaja(StrIdCaja_Cajas, deshabilitado) {
    $('#txtCajas_StrIdCaja').dxTextBox({ value: StrIdCaja_Cajas, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Cajas_StrDescripcion(StrDescripcion_Cajas, deshabilitado) {
    $('#txtCajas_StrDescripcion').dxTextBox({ value: StrDescripcion_Cajas, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Cajas_IntActiva(IntActiva_Cajas, deshabilitado) {
    $('#txtCajas_IntActiva').dxCheckBox({ value: IntActiva_Cajas, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Cajas_IntEstado(IntEstado_Cajas, deshabilitado) {
    $('#txtCajas_IntEstado').dxSwitch({ value: IntEstado_Cajas, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Cajas_IntActivaTope(IntActivaTope_Cajas, deshabilitado) {
    $('#txtCajas_IntActivaTope').dxTextBox({ value: IntActivaTope_Cajas, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Cajas_IntValorTope(IntValorTope_Cajas, deshabilitado) {
    $('#txtCajas_IntValorTope').dxNumberBox({ value: IntValorTope_Cajas, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Cajas_IntBase(IntBase_Cajas, deshabilitado) {
    $('#txtCajas_IntBase').dxTextBox({ value: IntBase_Cajas, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Cajas_IntVentas(IntVentas_Cajas, deshabilitado) {
    $('#txtCajas_IntVentas').dxTextBox({ value: IntVentas_Cajas, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Cajas_IntRecaudos(IntRecaudos_Cajas, deshabilitado) {
    $('#txtCajas_IntRecaudos').dxTextBox({ value: IntRecaudos_Cajas, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Cajas_IntRetiros(IntRetiros_Cajas, deshabilitado) {
    $('#txtCajas_IntRetiros').dxTextBox({ value: IntRetiros_Cajas, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Cajas_IntSaldo(IntSaldo_Cajas, deshabilitado) {
    $('#txtCajas_IntSaldo').dxTextBox({ value: IntSaldo_Cajas, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Cajas_DatFechaA(DatFechaA_Cajas, deshabilitado) {
    $('#txtCajas_DatFechaA').dxTextBox({ value: DatFechaA_Cajas, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Cajas_StrIdUsuarioA(StrIdUsuarioA_Cajas, deshabilitado) {
    $('#txtCajas_StrIdUsuarioA').dxTextBox({ value: StrIdUsuarioA_Cajas, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Cajas_DatFechaC(DatFechaC_Cajas, deshabilitado) {
    $('#txtCajas_DatFechaC').dxTextBox({ value: DatFechaC_Cajas, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Cajas_StrIdUsuarioC(StrIdUsuarioC_Cajas, deshabilitado) {
    $('#txtCajas_StrIdUsuarioC').dxTextBox({ value: StrIdUsuarioC_Cajas, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Cajas_IntEstado2(IntEstado2_Cajas, deshabilitado) {
    $('#txtCajas_IntEstado2').dxTextBox({ value: IntEstado2_Cajas, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Cajas_StrIdUsuarioO(StrIdUsuarioO_Cajas, deshabilitado) {
    $('#txtCajas_StrIdUsuarioO').dxTextBox({ value: StrIdUsuarioO_Cajas, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Cajas_Intturno(Intturno_Cajas, deshabilitado) {
    $('#txtCajas_Intturno').dxTextBox({ value: Intturno_Cajas, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Cajas_DatFechaO(DatFechaO_Cajas, deshabilitado) {
    $('#txtCajas_DatFechaO').dxTextBox({ value: DatFechaO_Cajas, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Cajas_IntPermiteCierreSaldo(IntPermiteCierreSaldo_Cajas, deshabilitado) {
    $('#txtCajas_IntPermiteCierreSaldo').dxCheckBox({ value: IntPermiteCierreSaldo_Cajas, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Cajas_IntTopeRetiro(IntTopeRetiro_Cajas, deshabilitado) {
    $('#txtCajas_IntTopeRetiro').dxNumberBox({ value: IntTopeRetiro_Cajas, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

// Campos pestaña Info POS E
function Set_Cajas_StrPlacaCaja(StrPlacaCaja, deshabilitado) {
    $('#txtCajas_StrPlacaCaja').dxTextBox({ value: StrPlacaCaja, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}
function Set_Cajas_StrUbicacionCaja(StrUbicacionCaja, deshabilitado) {
    $('#txtCajas_StrUbicacionCaja').dxTextBox({ value: StrUbicacionCaja, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}
function Set_Cajas_StrTipoCaja(StrTipoCaja, deshabilitado) {
    $('#txtCajas_StrTipoCaja').dxTextBox({ value: StrTipoCaja, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}
*/

// Mostrar lista de Casos
function CasosIrAConsulta() {
    $("#PnlGridCasos").show();
    $("#PnlGestionCasos").hide();
}

// Mostrar formulario de gestión de Caso
function CasosIrAGestion() {
    $("#PnlGridCasos").hide();
    $("#PnlGestionCasos").show();
}

