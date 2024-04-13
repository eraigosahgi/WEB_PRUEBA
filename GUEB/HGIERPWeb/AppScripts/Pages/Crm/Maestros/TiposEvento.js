
//DevExpress.localization.locale(navigator.language);

var TiposEvento = [];
var Agregar = false;
var Editar = false;
var Eliminar = false;
var CodigoTiposEventoGlobal;
//MODIFICAR CODIGO DE PERMISO SEGUN EL CASO
var codpermiso_TiposEvento = "2710702";

TiposEvento_Storage = [];
AlmacenTiposEvento = new DevExpress.data.ArrayStore({
    key: "StrIdTipo",
    data: TiposEvento_Storage
});

app.controller('ConsultaTiposEventoController', function ConsultaTiposEventoController($scope, $rootScope, $location, SrvTiposEvento) {

    Maestro_TiposEvento_Obtener();

    function Maestro_TiposEvento_Obtener() {

        $("#gridTiposEvento").dxDataGrid({});
        TiposEvento_Storage = [];
        AlmacenTiposEvento = new DevExpress.data.ArrayStore({
            key: "StrIdTipo",
            data: TiposEvento_Storage,
            onPush: function (changes) {
                $("#gridTiposEvento").dxDataGrid("instance").refresh();
            },
        });
        SrvTiposEvento.Obtener().then(function (response) {
            $rootScope.consultarTiposEvento(response);
        });
    }

    $scope.CodigoTiposEvento;
    //Consultar TiposEvento
    $rootScope.consultarTiposEvento = function (data) {

        Agregar = data.Ingresar;
        Editar = data.Editar;
        Eliminar = data.Eliminar;

        data = data.Datos;
        TiposEvento = data;
        $rootScope.cargarTiposEvento(TiposEvento);
        $("#gridTiposEvento").dxDataGrid({
            dataSource: {
                store: AlmacenTiposEvento,
                reshapeOnPush: true,
                pushAggregationTimeout: 100,
            },
            "export": {
                enabled: true,
                fileName: "TiposEvento",
                id: "BtnExportar",
                allowExportSelectedData: false, texts: { exportAll: "Exportar a Excel" }
            },
            rowAlternationEnabled: true,
            showRowLines: true,
            showColumnLines: true,
            showBorders: true,
            focusedRowEnabled: true,
            key: ["StrIdTipo"],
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
            onContentReady: function (e) { },
            onToolbarPreparing: function (e) {
                var dataGrid = e.component;

                e.toolbarOptions.items.unshift({
                    location: "after",
                    widget: "dxButton",
                    options: {
                        icon: "refresh", elementAttr: { title: "Actualizar" },
                        onClick: function () {
                            Maestro_TiposEvento_Obtener();
                        }
                    }
                },
				{
				    location: "after",
				    widget: "dxButton",
				    visible: Agregar,
				    options: {
				        icon: "add", elementAttr: { title: "Nuevo" },
				        onClick: function () {
				            TiposEventoIrAGestion();
				            $rootScope.nuevaTiposEvento();
				        }
				    }
				})
            },
            onFocusedRowChanged: function (e) {
                try {
                    CodigoTiposEventoGlobal = e.row.key;
                } catch (e) {
                    $("#gridTiposEvento").dxDataGrid("instance").refresh();
                }
            },
            columns: [
			    {
			        caption: "Gestión",
			        width: 51,
			        showInColumnChooser: false,
			        allowExporting: false,
			        cellTemplate: function (container, options) {

			            Editar = (Editar == true || Editar == "visibility") ? "visibility" : "hidden";
			            Eliminar = (Eliminar == true || Eliminar == "visibility") ? "visibility" : "hidden";

			            $("<div>")
						    .append(
							    $("<a style='display: inline-block; text-decoration: none;  margin-right:10px; text-decoration: none; visibility:" + Editar + " '  title='Editar' class='dx-link dx-link-edit dx-icon-edit' ></a>&nbsp;&nbsp; ").dxButton({
							        elementAttr: { title: "Editar" },
							        onClick: function () {
							            TiposEventoIrAGestion();
							            $rootScope.editarTiposEvento(options.data);
							        }
							    }).removeClass("dx-button dx-button-normal dx-widget")
					    )
					    .append(
							    $("<a style='display: inline-block; text-decoration: none; visibility:" + Eliminar + "' class='dx-link dx-link-delete dx-icon-trash'></a>&nbsp;&nbsp;").dxButton({
							        elementAttr: { title: "Eliminar" },
							        elementAttr: { title: "Eliminar" },
							        onClick: function () {
							            //Eliminar
							            LoadSwalConfirm('error', 'Proceso', '¿Desea eliminar el registro ' + options.data.StrIdTipo + '?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.EliminarTiposEvento, options.data.StrIdTipo);
							        }
							    }).removeClass("dx-button dx-button-normal dx-widget")
					    )
						    .append($(""))
						    .appendTo(container);
			        }
			    },
				{
				    caption: 'Código',
                    dataType: 'string',
				    dataField: 'StrIdTipo'
				},
                {
                    caption: 'Descripción',
                    dataType: 'string',
                    dataField: 'StrDescripcion'
                },
                {
                    caption: 'Activo',
                    dataType: 'boolean',
                    dataField: 'IntEstado'
                },
                {
                    caption: 'Visible',
                    dataType: 'boolean',
                    dataField: 'IntVisibilidad'
                },

            ]
        });
    }

    //Eliminar TiposEvento
    $rootScope.EliminarTiposEvento = function (TiposEvento) {
        SrvTiposEvento.Eliminar(TiposEvento).then(function (data) {
            AlmacenTiposEvento.push([{
                type: "remove",
                key: TiposEvento
            }]);

            DevExpress.ui.notify("Registro eliminado con éxito", 'success', 3000);
        });
    }

    // Botón actualizar
    $("#BtnActualizarTiposEvento").dxButton({
        icon: "refresh", elementAttr: { title: "Actualizar" },
        onClick: function (e) {
            Maestro_TiposEvento_Obtener();
        }
    });

    //Carga los Datos al array
    $rootScope.cargarTiposEvento = function (data) {
        if (data != "") {
            data.forEach(function (d) {
                TiposEvento_Storage = d;
                AlmacenTiposEvento.push([{ type: "insert", data: TiposEvento_Storage }]);
            });
        }
        //$("#gridTiposEvento").dxDataGrid("instance").refresh();
    }
});

//Controlador de gestión de la TiposEvento
app.controller('GestionTiposEventoController', function GestionTiposEventoController($scope, $rootScope, $location, SrvComboTabla, SrvListaGenerica, SrvTiposEvento) {

    var Datos_TiposEvento_StrIdTipo,
        Datos_TiposEvento_StrDescripcion,
        Datos_TiposEvento_IntTipo,
        Datos_TiposEvento_IntControl,
        Datos_TiposEvento_IntValor,
        Datos_TiposEvento_IntEstado,
        Datos_TiposEvento_IntVisibilidad,


		Proceso = "Nuevo";

    var ValidarGestionTiposEvento = "ValidarGestionTiposEvento";
    $("#validacion_TiposEvento").dxValidationSummary(
	{
	    validationGroup: ValidarGestionTiposEvento
	});

    function ConsultarEventosAlerta(parametro_filtro) {

    //Grid eventos alerta
    $("#gridEventosAlerta").dxDataGrid({
        dataSource: DevExpress.data.AspNet.createStore({
            key: 'IdSeguridad',
            loadUrl: sessionStorage.getItem("RutaServicios") + 'api/EventosAlerta/ConsultarNew',
            insertUrl: sessionStorage.getItem("RutaServicios") + 'api/EventosAlerta/Insertar?param_filtro=' + parametro_filtro,
            updateUrl: sessionStorage.getItem("RutaServicios") + 'api/EventosAlerta/ActualizarNew',
            deleteUrl: sessionStorage.getItem("RutaServicios") + 'api/EventosAlerta/Eliminar',
            onBeforeSend: function (method, ajaxOptions) {

                ajaxOptions.data.filter = "['StrTipoEvento','" + parametro_filtro + "']"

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
            $("#gridEventosAlerta").dxDataGrid({ focusedRowKey: "" });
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
                        $("#gridEventosAlerta").dxDataGrid("instance").refresh();
                    }
                }
            })
        },
        columns: [
                {
                    caption: 'Nivel',
                    dataField: 'IntNivel',
                    setCellValue(rowData, value) {
                        rowData.IntNivel = value;
                    },
                    lookup: {
                        dataSource: DevExpress.data.AspNet.createStore({
                            key: 'IntIdNivel',
                            loadUrl: `${sessionStorage.getItem("RutaServicios")}api/NivelEvento/ConsultarNew`,
                            onBeforeSend(method, ajaxOptions) {
                                ajaxOptions.headers = {
                                    'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                                };
                            },
                        }),
                        valueExpr: 'IntIdNivel',
                        displayExpr: 'StrDescripcion',
                        searchExpr: ['IntIdNivel', 'StrDescripcion']
                    },
                    validationRules: [{
                        type: 'required',
                        message: 'Este campo es requerido',
                    }],
                },
                {
                    caption: 'Estado',
                    dataField: 'IntEstado',
                    setCellValue(rowData, value) {
                        rowData.IntEstado = value;
                    },
                    lookup: {
                        dataSource: DevExpress.data.AspNet.createStore({
                            key: 'IntIdEstado',
                            loadUrl: `${sessionStorage.getItem("RutaServicios")}api/Estados/ConsultarNew`,
                            onBeforeSend(method, ajaxOptions) {
                                ajaxOptions.headers = {
                                    'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                                };
                            },
                        }),
                        valueExpr: 'IntIdEstado',
                        displayExpr: 'StrDescripcion',
                        searchExpr: ['IntIdEstado', 'StrDescripcion']
                    },
                    validationRules: [{
                        type: 'required',
                        message: 'Este campo es requerido',
                    }],
                },
                {
                    caption: 'Usuario',
                    dataField: 'StrUsuario',
                    setCellValue(rowData, value) {
                        rowData.StrUsuario = value;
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
                },
                {
                    caption: 'Mail',
                    dataType: 'boolean',
                    dataField: 'BolMail',
                    value: false
                },
                {
                    caption: 'Alerta',
                    dataType: 'boolean',
                    dataField: 'BolAlerta',
                    value: false
                },
                {
                    caption: 'Mail Tercero',
                    dataType: 'boolean',
                    dataField: 'BolTercero',
                    value: false
                },
            ]
        });
    }

    function ConsultarActividadesTiposEvento(parametro_filtro) {

        //Grid eventos alerta
        $("#gridActividadesTiposEvento").dxDataGrid({
            dataSource: DevExpress.data.AspNet.createStore({
                key: 'IdSeguridad',
                loadUrl: sessionStorage.getItem("RutaServicios") + 'api/ActividadTipoEvento/ConsultarNew',
                insertUrl: sessionStorage.getItem("RutaServicios") + 'api/ActividadTipoEvento/Insertar?param_filtro=' + parametro_filtro,
                updateUrl: sessionStorage.getItem("RutaServicios") + 'api/ActividadTipoEvento/ActualizarNew',
                deleteUrl: sessionStorage.getItem("RutaServicios") + 'api/ActividadTipoEvento/Eliminar',
                onBeforeSend: function (method, ajaxOptions) {

                    ajaxOptions.data.filter = "['StrTipoEvento','" + parametro_filtro + "']"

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
                $("#gridActividadesTiposEvento").dxDataGrid({ focusedRowKey: "" });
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
                            $("#gridActividadesTiposEvento").dxDataGrid("instance").refresh();
                        }
                    }
                })
            },
            columns: [
                    {
                        caption: 'Actividad',
                        dataField: 'StrActividad',
                        setCellValue(rowData, value) {
                            rowData.StrActividad = value;
                        },
                        lookup: {
                            dataSource: DevExpress.data.AspNet.createStore({
                                key: 'StrIdActividad',
                                loadUrl: `${sessionStorage.getItem("RutaServicios")}api/Actividades/ConsultarNew`,
                                onBeforeSend(method, ajaxOptions) {
                                    ajaxOptions.headers = {
                                        'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                                    };
                                },
                            }),
                            valueExpr: 'StrIdActividad',
                            displayExpr: 'StrDescripcion',
                            searchExpr: ['StrIdActividad', 'StrDescripcion']
                        },
                        validationRules: [{
                            type: 'required',
                            message: 'Este campo es requerido',
                        }],
                    },
                    {
                        caption: 'Orden',
                        dataType: 'number',
                        dataField: 'IntOrden'
                    },
            ]
        });
    }

    function ConsultarEstadosTiposEvento(parametro_filtro) {

        //Grid eventos alerta
        $("#gridEstadosTiposEvento").dxDataGrid({
            dataSource: DevExpress.data.AspNet.createStore({
                key: 'IdSeguridad',
                loadUrl: sessionStorage.getItem("RutaServicios") + 'api/EstadosXTipoEvento/ConsultarNew',
                insertUrl: sessionStorage.getItem("RutaServicios") + 'api/EstadosXTipoEvento/Insertar?param_filtro=' + parametro_filtro,
                updateUrl: sessionStorage.getItem("RutaServicios") + 'api/EstadosXTipoEvento/ActualizarNew',
                deleteUrl: sessionStorage.getItem("RutaServicios") + 'api/EstadosXTipoEvento/Eliminar',
                onBeforeSend: function (method, ajaxOptions) {

                    ajaxOptions.data.filter = "['StrTipoEvento','" + parametro_filtro + "']"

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
                $("#gridEstadosTiposEvento").dxDataGrid({ focusedRowKey: "" });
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
                            $("#gridEstadosTiposEvento").dxDataGrid("instance").refresh();
                        }
                    }
                })
            },
            columns: [
                    {
                        caption: 'Estados',
                        dataField: 'StrEstado',
                        setCellValue(rowData, value) {
                            rowData.StrEstado = value;
                        },
                        lookup: {
                            dataSource: DevExpress.data.AspNet.createStore({
                                key: 'IntIdEstado',
                                loadUrl: `${sessionStorage.getItem("RutaServicios")}api/Estados/ConsultarNew`,
                                onBeforeSend(method, ajaxOptions) {
                                    ajaxOptions.headers = {
                                        'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                                    };
                                },
                            }),
                            valueExpr: 'IntIdEstado',
                            displayExpr: 'StrDescripcion',
                            searchExpr: ['IntIdEstado', 'StrDescripcion']
                        },
                        validationRules: [{
                            type: 'required',
                            message: 'Este campo es requerido',
                        }],
                    },
                    {
                        caption: 'Orden',
                        dataType: 'number',
                        dataField: 'IntOrden'
                    },
            ]
        });
    }

    // Código
    $('#txtTiposEvento_StrIdTipo').dxTextBox({
        tabIndex: codpermiso_TiposEvento + '0',
        accessKey: 'TiposEvento_StrIdTipo',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_TiposEvento_StrIdTipo = data.value;

            // Validar campo vacío
            if (Datos_TiposEvento_StrIdTipo == '' || Datos_TiposEvento_StrIdTipo == null) {
                $('#txtTiposEvento_StrIdTipo').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionTiposEvento,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Código requerido.'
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
                MaestroExiste_v2(AlmacenTiposEvento, 'StrIdTipo', data.component._changedValue, 'TiposEvento');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionTiposEvento,
        validationRules: [
        {
            type: 'required',
            message: 'Código requerido.'
        },
        {
            type: "stringLength",
            max: 50,
            min: 1,
            message: "Código permite máximo 50 caracteres."
        }
        ]
    });

    $('#txtTiposEvento_StrDescripcion').dxTextBox({
        tabIndex: codpermiso_TiposEvento + '1',
        accessKey: 'TiposEvento_StrDescripcion',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_TiposEvento_StrDescripcion = data.value;

            // Validar campo vacío
            if (Datos_TiposEvento_StrDescripcion == '' || Datos_TiposEvento_StrDescripcion == null) {
                $('#txtTiposEvento_StrDescripcion').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionTiposEvento,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Descripción requerida.'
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
        }
    }).dxValidator({
        validationGroup: ValidarGestionTiposEvento,
        validationRules: [
        {
            type: 'required',
            message: 'Descripción requerida.'
        },
        {
            type: "stringLength",
            max: 50,
            min: 1,
            message: "Descripción permite máximo 50 caracteres."
        }
        ]
    });

    $('#txtTiposEvento_IntEstado').dxCheckBox({
        tabIndex: codpermiso_TiposEvento + '2',
        accessKey: 'TiposEvento_IntEstado',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_TiposEvento_IntEstado = data.value;

            // Validar campo vacío
            if (Datos_TiposEvento_IntEstado == '' || Datos_TiposEvento_IntEstado == null) {
                $('#txtTiposEvento_IntEstado').dxCheckBox({}).dxValidator({
                    validationGroup: ValidarGestionTiposEvento
                });
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionTiposEvento
    });

    $('#txtTiposEvento_IntVisibilidad').dxCheckBox({
        tabIndex: codpermiso_TiposEvento + '3',
        accessKey: 'TiposEvento_IntVisibilidad',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_TiposEvento_IntVisibilidad = data.value;

            // Validar campo vacío
            if (Datos_TiposEvento_IntVisibilidad == '' || Datos_TiposEvento_IntVisibilidad == null) {
                $('#txtTiposEvento_IntVisibilidad').dxCheckBox({}).dxValidator({
                    validationGroup: ValidarGestionTiposEvento
                });
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionTiposEvento
    });



    // Botón Guardar
    $("#BtnGuardarTiposEvento").dxButton({
        tabIndex: codpermiso_TiposEvento + '4',
        icon: 'save',
        text: "Guardar",
        type: "default",
        validationGroup: ValidarGestionTiposEvento,
        onClick: function (e) {
            
            // Validar campo vacío
            if (Datos_TiposEvento_StrIdTipo == '' || Datos_TiposEvento_StrIdTipo == null) {
                $('#txtTiposEvento_StrIdTipo').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionTiposEvento,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Código requerido.'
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
            if (Datos_TiposEvento_StrDescripcion == '' || Datos_TiposEvento_StrDescripcion == null) {
                $('#txtTiposEvento_StrDescripcion').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionTiposEvento,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Descripción requerida.'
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
                GuardarTiposEvento();
            }
        }
    });

    // Guardar TiposEvento
    function GuardarTiposEvento() {
        //Nuevo
        if (Proceso == "Nuevo") {

            if (Datos_TiposEvento_IntTipo == null
                && Datos_TiposEvento_IntControl == null
                && Datos_TiposEvento_IntValor == null) {
                Datos_TiposEvento_IntTipo = 0;
                Datos_TiposEvento_IntControl = 0;
                Datos_TiposEvento_IntValor = 0;
            }

            if (Datos_TiposEvento_IntEstado == true) {
                Datos_TiposEvento_IntEstado = 1;
            } else {
                Datos_TiposEvento_IntEstado = 0;
            }

            if (Datos_TiposEvento_IntVisibilidad == true) {
                Datos_TiposEvento_IntVisibilidad = 1;
            } else {
                Datos_TiposEvento_IntVisibilidad = 0;
            }

            var ObjTiposEvento = ({
                StrIdTipo: Datos_TiposEvento_StrIdTipo,
                StrDescripcion: Datos_TiposEvento_StrDescripcion,
                IntTipo: Datos_TiposEvento_IntTipo,
                IntControl: Datos_TiposEvento_IntControl,
                IntValor: Datos_TiposEvento_IntValor,
                IntEstado: Datos_TiposEvento_IntEstado,
                IntVisibilidad: Datos_TiposEvento_IntVisibilidad,

            });

            SrvTiposEvento.Guardar(ObjTiposEvento).then(function (data) {
                data = data.Datos;
                var NuevaTiposEvento = [{
                    StrIdTipo: data.StrIdTipo,
                    StrDescripcion: data.StrDescripcion,
                    IntTipo: data.IntTipo,
                    IntControl: data.IntControl,
                    IntValor: data.IntValor,
                    IntEstado: data.IntEstado,
                    IntVisibilidad: data.IntVisibilidad,

                }];

                CodigoTiposEventoGlobal = data.StrIdTipo;
                $rootScope.cargarTiposEvento(NuevaTiposEvento);
                FocoRegistro(data.StrIdTipo);
                //$("#gridTiposEvento").dxDataGrid("instance").refresh();
                //$("#gridTiposEvento").dxDataGrid("instance").focus();

                DevExpress.ui.notify("Registro almacenado correctamente.", 'success', 3000);
                $rootScope.editarTiposEvento(data);
            }
			, function (response) {
			    $('#TiposEvento_StrIdTipo').focus();
			}
			);
        }

        //Editar
        if (Proceso == "Editar") {

            if (Datos_TiposEvento_IntTipo == null
                && Datos_TiposEvento_IntControl == null
                && Datos_TiposEvento_IntValor == null) {
                Datos_TiposEvento_IntTipo = 0;
                Datos_TiposEvento_IntControl = 0;
                Datos_TiposEvento_IntValor = 0;
            }

            if (Datos_TiposEvento_IntEstado == true) {
                Datos_TiposEvento_IntEstado = 1;
            } else {
                Datos_TiposEvento_IntEstado = 0;
            }

            if (Datos_TiposEvento_IntVisibilidad == true) {
                Datos_TiposEvento_IntVisibilidad = 1;
            } else {
                Datos_TiposEvento_IntVisibilidad = 0;
            }

            var ObjTiposEvento = ({
                StrIdTipo: Datos_TiposEvento_StrIdTipo,
                StrDescripcion: Datos_TiposEvento_StrDescripcion,
                IntTipo: Datos_TiposEvento_IntTipo,
                IntControl: Datos_TiposEvento_IntControl,
                IntValor: Datos_TiposEvento_IntValor,
                IntEstado: Datos_TiposEvento_IntEstado,
                IntVisibilidad: Datos_TiposEvento_IntVisibilidad,

            });

            SrvTiposEvento.Editar(ObjTiposEvento, CodigoTiposEventoGlobal).then(function (data) {
                data = data.Datos;
                var TiposEventoActualizada = {
                    StrIdTipo: data.StrIdTipo,
                    StrDescripcion: data.StrDescripcion,
                    IntTipo: data.IntTipo,
                    IntControl: data.IntControl,
                    IntValor: data.IntValor,
                    IntEstado: data.IntEstado,
                    IntVisibilidad: data.IntVisibilidad,

                };

                //Si solo cambio datos de la TiposEvento, entonces solo hacemos update
                AlmacenTiposEvento.push([{
                    type: "update",
                    key: CodigoTiposEventoGlobal,
                    data: TiposEventoActualizada
                }]);

                CodigoTiposEventoGlobal = data.StrIdTipo;
                limpiarTiposEvento();
                FocoRegistro(data.StrIdTipo);
                //$("#gridTiposEvento").dxDataGrid("instance").refresh();
                //$("#gridTiposEvento").dxDataGrid("instance").focus();
                LoadSwalBasic('success', 'Notificación', 'Registro actualizado correctamente.', 'btn btn-success', 'Aceptar');

                TiposEventoIrAConsulta();
            }, function (response) {
                $('#TiposEvento_StrIdTipo').focus();
            });
        }

    }

    function FocoRegistro(registro) {
        setTimeout(function () {
            $("#gridTiposEvento").dxDataGrid({ focusedRowKey: registro });
        }, 500);
    }

    //Nuevo
    $rootScope.nuevaTiposEvento = function () {
        // Limpiar formulario
        limpiarTiposEvento();

        Proceso = "Nuevo";

        $('input[accesskey="TiposEvento_StrIdTipo"]').attr('id', 'TiposEvento_StrIdTipo');
        $('#TiposEvento_StrIdTipo').focus();

        $("#tabs_TiposEvento_General").hide();
        $("#tabs_TiposEvento_General").removeClass("active");

        $("#tabs_TiposEvento_Actividades").hide();
        $("#tabs_TiposEvento_Actividades").removeClass("active");

        $("#tabs_TiposEvento_Estados").hide();
        $("#tabs_TiposEvento_Estados").removeClass("active");

    }

    //Editar
    $rootScope.editarTiposEvento = function (data) {
        CodigoTiposEventoGlobal = data.StrIdTipo;
        //MODIFICAR EL SEGUNDO PARAMETRO SEGUN SEA EL CASO (BLOQUEO)
        Set_TiposEvento_StrIdTipo(data.StrIdTipo, true);
        Set_TiposEvento_StrDescripcion(data.StrDescripcion, false);
        Set_TiposEvento_IntEstado(data.IntEstado, false);
        Set_TiposEvento_IntVisibilidad(data.IntVisibilidad, false);


        Proceso = "Editar";

        //MODIFICAR "CONTROLADOR_CAMPO" por el campo siguiente que debe tener el focus al editar
        $('input[accesskey="TiposEvento_StrDescripcion"]').attr('id', 'TiposEvento_StrDescripcion');
        $('#TiposEvento_StrDescripcion').focus();

        ConsultarEventosAlerta(data.StrIdTipo);
        ConsultarActividadesTiposEvento(data.StrIdTipo);
        ConsultarEstadosTiposEvento(data.StrIdTipo);

        $("#contenedor_tabs_TiposEvento").show();
        
        $("#tabs_TiposEvento_General").click();
        $("#tabs_TiposEvento_General").show();
        $("#tabs_TiposEvento_General").addClass("active");

        $("#tabs_TiposEvento_Actividades").show();
        $("#tabs_TiposEvento_Actividades").removeClass("active");

        $("#tabs_TiposEvento_Estados").show();
        $("#tabs_TiposEvento_Estados").removeClass("active");

    }

    // Función para limpiar el formulario de TiposEvento
    limpiarTiposEvento = function () {
        //AGREGAR EL PARAMETRO FALSE SI SE DESEA DESBLOQUEAR
        Set_TiposEvento_StrIdTipo('', false);
        Set_TiposEvento_StrDescripcion('', false);
        Set_TiposEvento_IntEstado('', false);
        Set_TiposEvento_IntVisibilidad('', false);


        Proceso = "Nuevo";
        $('.validation-summary-errors').remove();
    }

    $("#BtnCancelarTiposEvento").dxButton({
        tabIndex: codpermiso_TiposEvento + '5',
        icon: "close",
        text: "Cerrar",
        type: "normal",
        onClick: function (e) {
            TiposEventoIrAConsulta();
        }
    });

    document.addEventListener('keyup', function (evt) {
        //Validamos tecla F2 para actualizar
        if (evt.key == 'F2' && Editar == "visibility") {
            //Validamos si la clave primaria del maestro esta llena
            if (CodigoTiposEventoGlobal != undefined && CodigoTiposEventoGlobal != "") {
                AlmacenTiposEvento.byKey(CodigoTiposEventoGlobal).done(function (data) {
                    TiposEventoIrAGestion();
                    $rootScope.editarTiposEvento(data);
                }).fail(function (error) {
                    console.log(error);
                });
            }
        }
    });
});

// Funciones para asignar valores a los campos
function Set_TiposEvento_StrIdTipo(StrIdTipo_TiposEvento, deshabilitado) {
    $('#txtTiposEvento_StrIdTipo').dxTextBox({ value: StrIdTipo_TiposEvento, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_TiposEvento_StrDescripcion(StrDescripcion_TiposEvento, deshabilitado) {
    $('#txtTiposEvento_StrDescripcion').dxTextBox({ value: StrDescripcion_TiposEvento, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_TiposEvento_IntEstado(IntEstado_TiposEvento, deshabilitado) {
    $('#txtTiposEvento_IntEstado').dxCheckBox({ value: IntEstado_TiposEvento, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_TiposEvento_IntVisibilidad(IntVisibilidad_TiposEvento, deshabilitado) {
    $('#txtTiposEvento_IntVisibilidad').dxCheckBox({ value: IntVisibilidad_TiposEvento, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}



// Mostrar lista de TiposEvento
function TiposEventoIrAConsulta() {
    $("#PnlGridTiposEvento").show();
    $("#PnlGestionTiposEvento").hide();
}

// Mostrar formulario de gestión de TiposEvento
function TiposEventoIrAGestion() {
    $("#PnlGridTiposEvento").hide();
    $("#PnlGestionTiposEvento").show();
}
