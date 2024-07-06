
//DevExpress.localization.locale(navigator.language);

var Areas = [];
var Agregar = false;
var Editar = false;
var Eliminar = false;
var CodigoAreasGlobal;
//MODIFICAR CODIGO DE PERMISO SEGUN EL CASO
var codpermiso_Areas = "2710111";

Areas_Storage = [];
AlmacenAreas = new DevExpress.data.ArrayStore({
    key: "StrIdArea",
    data: Areas_Storage
});

AgendaEstados_Clasificacion_Storage = [];
AlmacenAgendaEstados_Clasificacion_Storage = new DevExpress.data.ArrayStore({
    key: "IdSeguridad",
    data: AgendaEstados_Clasificacion_Storage
});

AgendaEstados_Estados_Storage = [];
AlmacenAgendaEstados_Estados_Storage = new DevExpress.data.ArrayStore({
    key: "IdSeguridad",
    data: AgendaEstados_Estados_Storage
});

var Datos_Areas_StrIdArea,
        Datos_Areas_StrDescripcion,
        Datos_Areas_DatHoraInicio = new Date(),
        Datos_Areas_DatHoraFinal = new Date(),
        Campo_TrabajaLunes,
        Campo_TrabajaMartes,
        Campo_TrabajaMiercoles,
        Campo_TrabajaJueves,
        Campo_TrabajaViernes,
        Campo_TrabajaSabado,
        Campo_TrabajaDomingo,
        Datos_TrabajaLunes,
        Datos_TrabajaMartes,
        Datos_TrabajaMiercoles,
        Datos_TrabajaJueves,
        Datos_TrabajaViernes,
        Datos_TrabajaSabado,
        Datos_TrabajaDomingo,
        Datos_Areas_IntDiasLaborales,
        Datos_Areas_BitRecordarCitas,
        Datos_Areas_IntRecordarCitasAntes,
        Datos_Areas_BitMostrarFotosAgenda,
        Datos_Areas_BitCargarFestivos,
        //Datos_Areas_FotoArea


		Proceso = "Nuevo";

app.controller('ConsultaAreasController', function ConsultaAreasController($scope, $rootScope, $location, SrvAreas) {

    Maestro_Areas_Obtener();

    function Maestro_Areas_Obtener() {

        $("#gridAreas").dxDataGrid({});
        Areas_Storage = [];
        AlmacenAreas = new DevExpress.data.ArrayStore({
            key: "StrIdArea",
            data: Areas_Storage,
            onPush: function (changes) {
                $("#gridAreas").dxDataGrid("instance").refresh();
            },
        });
        SrvAreas.Obtener().then(function (response) {
            $rootScope.consultarAreas(response);
        });
    }

    

    $scope.CodigoAreas;
    //Consultar Areas
    $rootScope.consultarAreas = function (data) {

        Agregar = data.Ingresar;
        Editar = data.Editar;
        Eliminar = data.Eliminar;

        data = data.Datos;
        Areas = data;
        $rootScope.cargarAreas(Areas);
        $("#gridAreas").dxDataGrid({
            dataSource: {
                store: AlmacenAreas,
                reshapeOnPush: true,
                pushAggregationTimeout: 100,
            },
            "export": {
                enabled: true,
                fileName: "Areas",
                id: "BtnExportar",
                allowExportSelectedData: false, texts: { exportAll: "Exportar a Excel" }
            },
            rowAlternationEnabled: true,
            showRowLines: true,
            showColumnLines: true,
            showBorders: true,
            focusedRowEnabled: true,
            key: ["StrIdArea"],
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
                            Maestro_Areas_Obtener();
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
				            AreasIrAGestion();
				            $rootScope.nuevaAreas();
				        }
				    }
				})
            },
            onFocusedRowChanged: function (e) {
                try {
                    CodigoAreasGlobal = e.row.key;
                } catch (e) {
                    $("#gridAreas").dxDataGrid("instance").refresh();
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
							            AreasIrAGestion();
							            $rootScope.editarAreas(options.data);
							        }
							    }).removeClass("dx-button dx-button-normal dx-widget")
					    )
					    .append(
							    $("<a style='display: inline-block; text-decoration: none; visibility:" + Eliminar + "' class='dx-link dx-link-delete dx-icon-trash'></a>&nbsp;&nbsp;").dxButton({
							        elementAttr: { title: "Eliminar" },
							        elementAttr: { title: "Eliminar" },
							        onClick: function () {
							            //Eliminar
							            LoadSwalConfirm('error', 'Proceso', '¿Desea eliminar el registro ' + options.data.StrIdArea + '?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.EliminarAreas, options.data.StrIdArea);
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
				    dataField: 'StrIdArea'
				},
                {
                    caption: 'Descripción',
                    dataType: 'string',
                    dataField: 'StrDescripcion'
                },
                {
                    caption: 'Hora Inicio',
                    dataType: 'datetime',
                    format: 'hh:mm:ss a',
                    dataField: 'DatHoraInicio'
                },
                {
                    caption: 'Hora Final',
                    dataType: 'datetime',
                    format: 'hh:mm:ss a',
                    dataField: 'DatHoraFinal'
                },
                {
                    caption: 'Dias Laborales',
                    dataType: 'number',
                    dataField: 'IntDiasLaborales'
                },
                {
                    caption: 'Recordar Citas',
                    dataType: 'boolean',
                    dataField: 'BitRecordarCitas'
                },
                {
                    caption: 'Minutos',
                    dataType: 'number',
                    dataField: 'IntRecordarCitasAntes'
                },
                {
                    caption: 'Mostrar Fotos Agenda',
                    dataType: 'boolean',
                    dataField: 'BitMostrarFotosAgenda'
                },
                {
                    caption: 'Cargar Festivos',
                    dataType: 'boolean',
                    dataField: 'BitCargarFestivos'
                }
            ]
        });
    }

    //Eliminar Areas
    $rootScope.EliminarAreas = function (Areas) {
        SrvAreas.Eliminar(Areas).then(function (data) {
            AlmacenAreas.push([{
                type: "remove",
                key: Areas
            }]);

            DevExpress.ui.notify("Registro eliminado con éxito", 'success', 3000);
        });
    }

    // Botón actualizar
    $("#BtnActualizarAreas").dxButton({
        icon: "refresh", elementAttr: { title: "Actualizar" },
        onClick: function (e) {
            Maestro_Areas_Obtener();
        }
    });

    //Carga los Datos al array
    $rootScope.cargarAreas = function (data) {
        if (data != "") {
            data.forEach(function (d) {
                Areas_Storage = d;
                AlmacenAreas.push([{ type: "insert", data: Areas_Storage }]);
            });
        }
        //$("#gridAreas").dxDataGrid("instance").refresh();
    }

    //Carga los Datos al array
    $rootScope.cargarAgendaEstados_Clasificaciones = function (data) {
        if (data != "") {
            data.forEach(function (d) {
                AgendaEstados_Clasificacion_Storage = d;
                AlmacenAgendaEstados_Clasificacion_Storage.push([{ type: "insert", data: AgendaEstados_Clasificacion_Storage }]);
            });
        }
    }

    //Carga los Datos al array
    $rootScope.cargarAgendaEstados_Estados = function (data) {
        if (data != "") {
            data.forEach(function (d) {
                AgendaEstados_Estados_Storage = d;
                AlmacenAgendaEstados_Estados_Storage.push([{ type: "insert", data: AgendaEstados_Estados_Storage }]);
            });
        }
    }

});

//Controlador de gestión de la Areas
app.controller('GestionAreasController', function GestionAreasController($scope, $rootScope, $location, SrvComboTabla, SrvListaGenerica, SrvAreas, SrvAgendaEstados) {

    function Maestro_Areas_ObtenerGestion() {

        $("#gridAreas").dxDataGrid({});
        Areas_Storage = [];
        AlmacenAreas = new DevExpress.data.ArrayStore({
            key: "StrIdArea",
            data: Areas_Storage,
            onPush: function (changes) {
                $("#gridAreas").dxDataGrid("instance").refresh();
            },
        });
        SrvAreas.Obtener().then(function (response) {
            $rootScope.consultarAreas(response);
        });
    }

    var ValidarGestionAreas = "ValidarGestionAreas";
    $("#validacion_Areas").dxValidationSummary(
	{
	    validationGroup: ValidarGestionAreas
	});

    function ConsultarAgendaEstados_Clasificaciones(parametro_filtro) {

        $("#gridAgendaEstadosClasificaciones").dxDataGrid({});
        AgendaEstados_Clasificacion_Storage = [];
        AlmacenAgendaEstados_Clasificacion_Storage = new DevExpress.data.ArrayStore({
            key: "IdSeguridad",
            data: AgendaEstados_Clasificacion_Storage,
            onPush: function (changes) {
                $("#gridAgendaEstadosClasificaciones").dxDataGrid("instance").refresh();
            },
        });

        SrvAgendaEstados.ObtenerPorAreaTipo(parametro_filtro, 1).then(function (res) {

            $rootScope.cargarAgendaEstados_Clasificaciones(res.Datos);

            //Grid agenda estados clasificaciones
            $("#gridAgendaEstadosClasificaciones").dxDataGrid({
                dataSource: {
                    store: AlmacenAgendaEstados_Clasificacion_Storage,
                    reshapeOnPush: true,
                    pushAggregationTimeout: 100,
                },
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
                paging: {
                    pageSize: 11
                },
                rowAlternationEnabled: true,
                showRowLines: true,
                showColumnLines: true,
                showBorders: true,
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
                    var objInsertarClasificacion = {
                        IntCodigo: e.data.IntCodigo,
                        IntTipo: 1,
                        StrIdArea: parametro_filtro,
                        StrNombre: e.data.StrNombre ? e.data.StrNombre : "",
                        StrValor: e.data.StrValor,
                    }
                    SrvAgendaEstados.Guardar(objInsertarClasificacion).then(function (res) {
                        DevExpress.ui.notify("Registro guardado", 'success', 3000);
                        ConsultarAgendaEstados_Clasificaciones(parametro_filtro);
                    });
                },

                //Actualizar
                onRowUpdating: function (e) {
                    var objEditarClasificacion = {
                        IdSeguridad: e.oldData.IdSeguridad,
                        IntCodigo: e.newData.IntCodigo ? e.newData.IntCodigo : e.oldData.IntCodigo,
                        IntTipo: e.oldData.IntTipo,
                        StrIdArea: e.oldData.StrIdArea,
                        StrNombre: e.newData.StrNombre ? e.newData.StrNombre : e.oldData.StrNombre,
                        StrValor: e.newData.StrValor ? e.newData.StrValor : e.oldData.StrValor,
                    }
                    SrvAgendaEstados.EditarGrid(objEditarClasificacion).then(function (res) {
                        DevExpress.ui.notify("Registro actualizado", 'success', 3000);
                    });
                },

                //Eliminar
                onRowRemoved: function (e) {
                    SrvAgendaEstados.Eliminar(e.data.IdSeguridad).then(function (res) {
                        DevExpress.ui.notify("Registro eliminado con éxito", 'success', 3000);
                    });
                },

                onToolbarPreparing: function (e) {
                    var dataGrid = e.component;

                    e.toolbarOptions.items.unshift({
                        location: 'before',
                        template() {
                            return $('<div style="font-size: 20px;">')
                              .append(
                                $('<span>')
                                  .text('Clasificación')
                              );
                        },
                    }),

                    e.toolbarOptions.items.unshift({
                        location: "after",
                        widget: "dxButton",
                        options: {
                            icon: "refresh", elementAttr: { title: "Actualizar" },
                            onClick: function () {
                                $("#gridAgendaEstadosClasificaciones").dxDataGrid("instance").refresh();
                            }
                        }
                    })
                },
                columns: [
                        {
                            caption: 'Tipo',
                            dataType: 'number',
                            dataField: 'IntTipo',
                            value: 1,
                            visible: false
                        },
                        {
                            caption: 'Código',
                            dataType: 'string',
                            dataField: 'IntCodigo',
                            validationRules: [{
                                type: 'required',
                                message: 'Este campo es requerido',
                            }],
                        },
                        {
                            caption: 'Descripcion',
                            dataType: 'string',
                            dataField: 'StrNombre',
                        },
                        {
                            caption: 'Color',
                            minWidth: 220,
                            dataField: 'StrValor',
                            cellTemplate(container, options) {
                                var color = options.value;
                                $('<div />').dxColorBox({
                                    value: color,
                                    disabled: true,
                                    editAlphaChannel: true,
                                }).appendTo(container);
                            },
                            validationRules: [{
                                type: 'required',
                                message: 'Este campo es requerido',
                            }],
                            editCellTemplate(container, options) {
                                var color = options.value;
                                $('<div />').dxColorBox({
                                    value: color,
                                    editAlphaChannel: true,
                                    onValueChanged: function (e) {
                                        options.setValue(e.value);
                                    }
                                }).appendTo(container);
                            }
                        },
                ]
            });
        });
    }

    function ConsultarAgendaEstados_Estados(parametro_filtro) {

        $("#gridAgendaEstadosEstado").dxDataGrid({});
        AgendaEstados_Estados_Storage = [];
        AlmacenAgendaEstados_Estados_Storage = new DevExpress.data.ArrayStore({
            key: "IdSeguridad",
            data: AgendaEstados_Estados_Storage,
            onPush: function (changes) {
                $("#gridAgendaEstadosEstado").dxDataGrid("instance").refresh();
            },
        });

        SrvAgendaEstados.ObtenerPorAreaTipo(parametro_filtro, 2).then(function (res) {

            $rootScope.cargarAgendaEstados_Estados(res.Datos);
            //Grid agenda estados estado
            $("#gridAgendaEstadosEstado").dxDataGrid({
                dataSource: {
                    store: AlmacenAgendaEstados_Estados_Storage,
                    reshapeOnPush: true,
                    pushAggregationTimeout: 100,
                },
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
                paging: {
                    pageSize: 11
                },
                rowAlternationEnabled: true,
                showRowLines: true,
                showColumnLines: true,
                showBorders: true,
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
                    var objInsertarEstado = {
                        IntCodigo: e.data.IntCodigo,
                        IntTipo: 2,
                        StrIdArea: parametro_filtro,
                        StrNombre: e.data.StrNombre ? e.data.StrNombre : "",
                        StrValor: e.data.StrValor,
                    }
                    SrvAgendaEstados.Guardar(objInsertarEstado).then(function (res) {
                        DevExpress.ui.notify("Registro guardado", 'success', 3000);
                        ConsultarAgendaEstados_Estados(parametro_filtro);
                    });
                },

                //Actualizar
                onRowUpdating: function (e) {
                    var objEditarEstado = {
                        IdSeguridad: e.oldData.IdSeguridad,
                        IntCodigo: e.newData.IntCodigo ? e.newData.IntCodigo : e.oldData.IntCodigo,
                        IntTipo: e.oldData.IntTipo,
                        StrIdArea: e.oldData.StrIdArea,
                        StrNombre: e.newData.StrNombre ? e.newData.StrNombre : e.oldData.StrNombre,
                        StrValor: e.newData.StrValor ? e.newData.StrValor : e.oldData.StrValor,
                    }
                    SrvAgendaEstados.EditarGrid(objEditarEstado).then(function (res) {
                        DevExpress.ui.notify("Registro actualizado", 'success', 3000);
                    });
                },

                //Eliminar
                onRowRemoved: function (e) {
                    SrvAgendaEstados.Eliminar(e.data.IdSeguridad).then(function (res) {
                        DevExpress.ui.notify("Registro eliminado con éxito", 'success', 3000);
                    });
                },

                onToolbarPreparing: function (e) {
                    var dataGrid = e.component;

                    e.toolbarOptions.items.unshift({
                        location: 'before',
                        template() {
                            return $('<div style="font-size: 20px;">')
                              .append(
                                $('<span>')
                                  .text('Estados')
                              );
                        },
                    }),

                    e.toolbarOptions.items.unshift({
                        location: "after",
                        widget: "dxButton",
                        options: {
                            icon: "refresh", elementAttr: { title: "Actualizar" },
                            onClick: function () {
                                $("#gridAgendaEstadosEstado").dxDataGrid("instance").refresh();
                            }
                        }
                    })
                },
                columns: [
                        {
                            caption: 'Tipo',
                            dataType: 'number',
                            dataField: 'IntTipo',
                            value: 2,
                            visible: false
                        },
                        {
                            caption: 'Código',
                            dataType: 'string',
                            dataField: 'IntCodigo',
                            validationRules: [{
                                type: 'required',
                                message: 'Este campo es requerido',
                            }],
                        },
                        {
                            caption: 'Descripcion',
                            dataType: 'string',
                            dataField: 'StrNombre',
                        },
                        {
                            caption: 'Color',
                            minWidth: 220,
                            dataField: 'StrValor',
                            cellTemplate(container, options) {
                                var color = options.value;
                                $('<div />').dxColorBox({
                                    value: color,
                                    disabled: true,
                                    editAlphaChannel: true,
                                }).appendTo(container);
                            },
                            validationRules: [{
                                type: 'required',
                                message: 'Este campo es requerido',
                            }],
                            editCellTemplate(container, options) {
                                var color = options.value;
                                $('<div />').dxColorBox({
                                    value: color,
                                    editAlphaChannel: true,
                                    onValueChanged: function (e) {
                                        options.setValue(e.value);
                                    }
                                }).appendTo(container);
                            }
                        },
                ]
            });
        });
    }

    // Código
    $('#txtAreas_StrIdArea').dxTextBox({
        tabIndex: codpermiso_Areas + '0',
        accessKey: 'Areas_StrIdArea',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Areas_StrIdArea = data.value;

            // Validar campo vacío
            if (Datos_Areas_StrIdArea == '' || Datos_Areas_StrIdArea == null) {
                $('#txtAreas_StrIdArea').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionAreas,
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
        onContentReady: function (data) {
            $('#txtAreas_StrIdArea').keydown(function (data) {
                if (data.keyCode == 13 || data.keyCode == 113) {
                    TeclaEnterAreas("txtAreas_StrIdArea");
                }
            });
        },
        //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
        onFocusOut: function (data) {
            if (Proceso == 'Nuevo') {
                MaestroExiste_v2(AlmacenAreas, 'StrIdArea', data.component._changedValue, 'Areas');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionAreas,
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

    $('#txtAreas_StrDescripcion').dxTextBox({
        tabIndex: codpermiso_Areas + '1',
        accessKey: 'Areas_StrDescripcion',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Areas_StrDescripcion = data.value;

            // Validar campo vacío
            if (Datos_Areas_StrDescripcion == '' || Datos_Areas_StrDescripcion == null) {
                $('#txtAreas_StrDescripcion').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionAreas,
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
        },
        onContentReady: function (data) {
            $('#txtAreas_StrDescripcion').keydown(function (data) {
                if (data.keyCode == 13 || data.keyCode == 113) {
                    TeclaEnterAreas("txtAreas_StrDescripcion");
                }
            });
        },
    }).dxValidator({
        validationGroup: ValidarGestionAreas,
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

    $('#txtAreas_IntDiasLaborales').dxNumberBox({
        //tabIndex: codpermiso_Areas + '2',
        accessKey: 'Areas_IntDiasLaborales',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Areas_IntDiasLaborales = data.value;

            // Validar campo vacío
            if (Datos_Areas_IntDiasLaborales == '' || Datos_Areas_IntDiasLaborales == null) {
                $('#txtAreas_IntDiasLaborales').dxNumberBox({}).dxValidator({
                    validationGroup: ValidarGestionAreas
                });
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionAreas
    });

    $('#checkLunes').dxCheckBox({
        tabIndex: codpermiso_Areas + '2',
        text: "Lunes",
        onValueChanged: function (data) {
            Campo_TrabajaLunes = data.value;
            if (data.value == true) {
                Datos_TrabajaLunes = 2;
            } else {
                Datos_TrabajaLunes = 0;
            }
        },
        onContentReady: function (data) {
            $('#checkLunes').keydown(function (data) {
                if (data.keyCode == 13 || data.keyCode == 113) {
                    TeclaEnterAreas("checkLunes");
                }
            });
        }
    });

    $('#checkMartes').dxCheckBox({
        tabIndex: codpermiso_Areas + '3',
        value: false,
        text: "Martes",
        onValueChanged: function (data) {
            Campo_TrabajaMartes = data.value;
            if (data.value == true) {
                Datos_TrabajaMartes = 4;
            } else {
                Datos_TrabajaMartes = 0;
            }
        },
        onContentReady: function (data) {
            $('#checkMartes').keydown(function (data) {
                if (data.keyCode == 13 || data.keyCode == 113) {
                    TeclaEnterAreas("checkMartes");
                }
            });
        }
    });

    $('#checkMiercoles').dxCheckBox({
        tabIndex: codpermiso_Areas + '4',
        value: false,
        text: "Miércoles",
        onValueChanged: function (data) {
            Campo_TrabajaMiercoles = data.value;
            if (data.value == true) {
                Datos_TrabajaMiercoles = 8;
            } else {
                Datos_TrabajaMiercoles = 0;
            }
        },
        onContentReady: function (data) {
            $('#checkMiercoles').keydown(function (data) {
                if (data.keyCode == 13 || data.keyCode == 113) {
                    TeclaEnterAreas("checkMiercoles");
                }
            });
        }
    });

    $('#checkJueves').dxCheckBox({
        tabIndex: codpermiso_Areas + '5',
        value: false,
        text: "Jueves",
        onValueChanged: function (data) {
            Campo_TrabajaJueves = data.value;
            if (data.value == true) {
                Datos_TrabajaJueves = 16;
            } else {
                Datos_TrabajaJueves = 0;
            }
        },
        onContentReady: function (data) {
            $('#checkJueves').keydown(function (data) {
                if (data.keyCode == 13 || data.keyCode == 113) {
                    TeclaEnterAreas("checkJueves");
                }
            });
        }
    });

    $('#checkViernes').dxCheckBox({
        tabIndex: codpermiso_Areas + '6',
        value: false,
        text: "Viernes",
        onValueChanged: function (data) {
            Campo_TrabajaViernes = data.value;
            if (data.value == true) {
                Datos_TrabajaViernes = 32;
            } else {
                Datos_TrabajaViernes = 0;
            }
        },
        onContentReady: function (data) {
            $('#checkViernes').keydown(function (data) {
                if (data.keyCode == 13 || data.keyCode == 113) {
                    TeclaEnterAreas("checkViernes");
                }
            });
        }
    });

    $('#checkSabado').dxCheckBox({
        tabIndex: codpermiso_Areas + '7',
        value: false,
        text: "Sábado",
        onValueChanged: function (data) {
            Campo_TrabajaSabado = data.value;
            if (data.value == true) {
                Datos_TrabajaSabado = 64;
            } else {
                Datos_TrabajaSabado = 0;
            }
        },
        onContentReady: function (data) {
            $('#checkSabado').keydown(function (data) {
                if (data.keyCode == 13 || data.keyCode == 113) {
                    TeclaEnterAreas("checkSabado");
                }
            });
        }
    });

    $('#checkDomingo').dxCheckBox({
        tabIndex: codpermiso_Areas + '8',
        value: false,
        text: "Domingo",
        onValueChanged: function (data) {
            Campo_TrabajaDomingo = data.value;
            if (data.value == true) {
                Datos_TrabajaDomingo = 128;
            } else {
                Datos_TrabajaDomingo = 0;
            }
        },
        onContentReady: function (data) {
            $('#checkDomingo').keydown(function (data) {
                if (data.keyCode == 13 || data.keyCode == 113) {
                    TeclaEnterAreas("checkDomingo");
                }
            });
        }
    });

    $('#txtAreas_DatHoraInicio').dxDateBox({
        displayFormat: "hh:mm:ss a",
        tabIndex: codpermiso_Areas + '9',
        type: 'time',
        accessKey: 'Areas_DatHoraInicio',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Areas_DatHoraInicio = data.value;
        },
        onContentReady: function (data) {
            $('#txtAreas_DatHoraInicio').keydown(function (data) {
                if (data.keyCode == 13 || data.keyCode == 113) {
                    TeclaEnterAreas("txtAreas_DatHoraInicio");
                }
            });
        }
    });

    $('#txtAreas_DatHoraFinal').dxDateBox({
        displayFormat: "hh:mm:ss a",
        tabIndex: codpermiso_Areas + '10',
        type: 'time',
        accessKey: 'Areas_DatHoraFinal',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Areas_DatHoraFinal = data.value;
        },
        onContentReady: function (data) {
            $('#txtAreas_DatHoraFinal').keydown(function (data) {
                if (data.keyCode == 13 || data.keyCode == 113) {
                    TeclaEnterAreas("txtAreas_DatHoraFinal");
                }
            });
        }
    });



    $('#txtAreas_BitRecordarCitas').dxCheckBox({
        text: "Recordar Citas",
        tabIndex: codpermiso_Areas + '11',
        accessKey: 'Areas_BitRecordarCitas',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Areas_BitRecordarCitas = data.value;

            // Validar campo vacío
            if (Datos_Areas_BitRecordarCitas == '' || Datos_Areas_BitRecordarCitas == null) {
                $('#txtAreas_BitRecordarCitas').dxCheckBox({}).dxValidator({
                    validationGroup: ValidarGestionAreas
                });
            }
        },
        onContentReady: function (data) {
            $('#txtAreas_BitRecordarCitas').keydown(function (data) {
                if (data.keyCode == 13 || data.keyCode == 113) {
                    TeclaEnterAreas("txtAreas_BitRecordarCitas");
                }
            });
        }
    }).dxValidator({
        validationGroup: ValidarGestionAreas
    });

    $('#txtAreas_IntRecordarCitasAntes').dxNumberBox({
        tabIndex: codpermiso_Areas + '12',
        accessKey: 'Areas_IntRecordarCitasAntes',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Areas_IntRecordarCitasAntes = data.value;

            // Validar campo vacío
            if (Datos_Areas_IntRecordarCitasAntes == '' || Datos_Areas_IntRecordarCitasAntes == null) {
                $('#txtAreas_IntRecordarCitasAntes').dxNumberBox({}).dxValidator({
                    validationGroup: ValidarGestionAreas
                });
            }
        },
        onContentReady: function (data) {
            $('#txtAreas_IntRecordarCitasAntes').keydown(function (data) {
                if (data.keyCode == 13 || data.keyCode == 113) {
                    TeclaEnterAreas("txtAreas_IntRecordarCitasAntes");
                }
            });
        }
    }).dxValidator({
        validationGroup: ValidarGestionAreas
    });


    $('#txtAreas_BitCargarFestivos').dxCheckBox({
        text: "Cargar días Festivos del Calendario",
        tabIndex: codpermiso_Areas + '13',
        accessKey: 'Areas_BitCargarFestivos',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Areas_BitCargarFestivos = data.value;

            // Validar campo vacío
            if (Datos_Areas_BitCargarFestivos == '' || Datos_Areas_BitCargarFestivos == null) {
                $('#txtAreas_BitCargarFestivos').dxCheckBox({}).dxValidator({
                    validationGroup: ValidarGestionAreas
                });
            }
        },
        onContentReady: function (data) {
            $('#txtAreas_BitCargarFestivos').keydown(function (data) {
                if (data.keyCode == 13 || data.keyCode == 113) {
                    TeclaEnterAreas("txtAreas_BitCargarFestivos");
                }
            });
        }
    }).dxValidator({
        validationGroup: ValidarGestionAreas
    });

    $('#txtAreas_BitMostrarFotosAgenda').dxCheckBox({
        text: "Mostrar fotos de Usuarios en Agenda",
        tabIndex: codpermiso_Areas + '14',
        accessKey: 'Areas_BitMostrarFotosAgenda',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Areas_BitMostrarFotosAgenda = data.value;

            // Validar campo vacío
            if (Datos_Areas_BitMostrarFotosAgenda == '' || Datos_Areas_BitMostrarFotosAgenda == null) {
                $('#txtAreas_BitMostrarFotosAgenda').dxCheckBox({}).dxValidator({
                    validationGroup: ValidarGestionAreas
                });
            }
        },
        onContentReady: function (data) {
            $('#txtAreas_BitMostrarFotosAgenda').keydown(function (data) {
                if (data.keyCode == 13 || data.keyCode == 113) {
                    TeclaEnterAreas("txtAreas_BitMostrarFotosAgenda");
                }
            });
        }
    }).dxValidator({
        validationGroup: ValidarGestionAreas
    });

    // Botón Guardar
    $("#BtnGuardarAreas").dxButton({
        tabIndex: codpermiso_Areas + '15',
        icon: 'save',
        text: "Guardar",
        type: "default",
        validationGroup: ValidarGestionAreas,
        onClick: function (e) {

            // Validar campo vacío
            if (Datos_Areas_StrIdArea == '' || Datos_Areas_StrIdArea == null) {
                $('#txtAreas_StrIdArea').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionAreas,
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
            if (Datos_Areas_StrDescripcion == '' || Datos_Areas_StrDescripcion == null) {
                $('#txtAreas_StrDescripcion').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionAreas,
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
                GuardarAreas();
            }
        }
    });

    // Guardar Areas
    function GuardarAreas() {
        //Nuevo
        if (Proceso == "Nuevo") {

            if (Datos_TrabajaLunes == undefined) {
                Datos_TrabajaLunes = 0;
            }

            if (Datos_TrabajaMartes == undefined) {
                Datos_TrabajaMartes = 0;
            }

            if (Datos_TrabajaMiercoles == undefined) {
                Datos_TrabajaMiercoles = 0;
            }

            if (Datos_TrabajaJueves == undefined) {
                Datos_TrabajaJueves = 0;
            }

            if (Datos_TrabajaViernes == undefined) {
                Datos_TrabajaViernes = 0;
            }

            if (Datos_TrabajaSabado == undefined) {
                Datos_TrabajaSabado = 0;
            }

            if (Datos_TrabajaDomingo == undefined) {
                Datos_TrabajaDomingo = 0;
            }

            var contarDias = Datos_TrabajaLunes +
                    Datos_TrabajaMartes +
                    Datos_TrabajaMiercoles +
                    Datos_TrabajaJueves +
                    Datos_TrabajaViernes +
                    Datos_TrabajaSabado +
                    Datos_TrabajaDomingo;

            if (Datos_Areas_IntDiasLaborales != contarDias && contarDias == 0) {

                Datos_Areas_IntDiasLaborales = Datos_Areas_IntDiasLaborales;

            } else {

                Datos_Areas_IntDiasLaborales = contarDias;

            }

            if (Datos_Areas_IntRecordarCitasAntes == "") {
                Datos_Areas_IntRecordarCitasAntes = 0;
            }

            if (Datos_Areas_BitRecordarCitas == false) {
                Datos_Areas_BitRecordarCitas = 0;
            } else {
                Datos_Areas_BitRecordarCitas = 1;
            }

            if (Datos_Areas_BitCargarFestivos == false) {
                Datos_Areas_BitCargarFestivos = 0;
            } else {
                Datos_Areas_BitCargarFestivos = 1;
            }

            if (Datos_Areas_BitMostrarFotosAgenda == false) {
                Datos_Areas_BitMostrarFotosAgenda = 0;
            } else {
                Datos_Areas_BitMostrarFotosAgenda = 1;
            }

            Datos_Areas_DatHoraInicio.setHours(Datos_Areas_DatHoraInicio.getHours() - 5);

            Datos_Areas_DatHoraFinal.setHours(Datos_Areas_DatHoraFinal.getHours() - 5);

            var ObjAreas = ({
                StrIdArea: Datos_Areas_StrIdArea,
                StrDescripcion: Datos_Areas_StrDescripcion,
                DatHoraInicio: Datos_Areas_DatHoraInicio,
                DatHoraFinal: Datos_Areas_DatHoraFinal,
                IntDiasLaborales: Datos_Areas_IntDiasLaborales,
                BitRecordarCitas: Datos_Areas_BitRecordarCitas,
                IntRecordarCitasAntes: Datos_Areas_IntRecordarCitasAntes,
                BitMostrarFotosAgenda: Datos_Areas_BitMostrarFotosAgenda,
                BitCargarFestivos: Datos_Areas_BitCargarFestivos,

            });

            SrvAreas.Guardar(ObjAreas).then(function (data) {
                data = data.Datos;
                var NuevaAreas = [{
                    StrIdArea: data.StrIdArea,
                    StrDescripcion: data.StrDescripcion,
                    DatHoraInicio: data.DatHoraInicio,
                    DatHoraFinal: data.DatHoraFinal,
                    IntDiasLaborales: data.IntDiasLaborales,
                    BitRecordarCitas: data.BitRecordarCitas,
                    IntRecordarCitasAntes: data.IntRecordarCitasAntes,
                    BitMostrarFotosAgenda: data.BitMostrarFotosAgenda,
                    BitCargarFestivos: data.BitCargarFestivos,

                }];

                CodigoAreasGlobal = data.StrIdArea;
                $rootScope.cargarAreas(NuevaAreas);
                FocoRegistro(data.StrIdArea);
                //$("#gridAreas").dxDataGrid("instance").refresh();
                //$("#gridAreas").dxDataGrid("instance").focus();

                Maestro_Areas_ObtenerGestion();
                DevExpress.ui.notify("Registro almacenado correctamente.", 'success', 3000);
                $rootScope.editarAreas(data);
            }
            , function (response) {
                $('#Areas_StrIdArea').focus();
            }
            );
        }

        //Editar
        if (Proceso == "Editar") {

            if (Datos_TrabajaLunes == undefined) {
                Datos_TrabajaLunes = 0;
            }

            if (Datos_TrabajaMartes == undefined) {
                Datos_TrabajaMartes = 0;
            }

            if (Datos_TrabajaMiercoles == undefined) {
                Datos_TrabajaMiercoles = 0;
            }

            if (Datos_TrabajaJueves == undefined) {
                Datos_TrabajaJueves = 0;
            }

            if (Datos_TrabajaViernes == undefined) {
                Datos_TrabajaViernes = 0;
            }

            if (Datos_TrabajaSabado == undefined) {
                Datos_TrabajaSabado = 0;
            }

            if (Datos_TrabajaDomingo == undefined) {
                Datos_TrabajaDomingo = 0;
            }

            var contarDias = Datos_TrabajaLunes +
                    Datos_TrabajaMartes +
                    Datos_TrabajaMiercoles +
                    Datos_TrabajaJueves +
                    Datos_TrabajaViernes +
                    Datos_TrabajaSabado +
                    Datos_TrabajaDomingo;

            if (Datos_Areas_IntDiasLaborales != contarDias && contarDias == 0) {

                Datos_Areas_IntDiasLaborales = Datos_Areas_IntDiasLaborales;

            } else {

                Datos_Areas_IntDiasLaborales = contarDias;

            }

            if (Datos_Areas_IntRecordarCitasAntes == "") {
                Datos_Areas_IntRecordarCitasAntes = 0;
            }

            if (Datos_Areas_BitRecordarCitas == false) {
                Datos_Areas_BitRecordarCitas = 0;
            } else {
                Datos_Areas_BitRecordarCitas = 1;
            }

            if (Datos_Areas_BitCargarFestivos == false) {
                Datos_Areas_BitCargarFestivos = 0;
            } else {
                Datos_Areas_BitCargarFestivos = 1;
            }

            if (Datos_Areas_BitMostrarFotosAgenda == false) {
                Datos_Areas_BitMostrarFotosAgenda = 0;
            } else {
                Datos_Areas_BitMostrarFotosAgenda = 1;
            }

            var ObjAreas = ({
                StrIdArea: Datos_Areas_StrIdArea,
                StrDescripcion: Datos_Areas_StrDescripcion,
                DatHoraInicio: Datos_Areas_DatHoraInicio,
                DatHoraFinal: Datos_Areas_DatHoraFinal,
                IntDiasLaborales: Datos_Areas_IntDiasLaborales,
                BitRecordarCitas: Datos_Areas_BitRecordarCitas,
                IntRecordarCitasAntes: Datos_Areas_IntRecordarCitasAntes,
                BitMostrarFotosAgenda: Datos_Areas_BitMostrarFotosAgenda,
                BitCargarFestivos: Datos_Areas_BitCargarFestivos,
                //FotoArea: Datos_Areas_FotoArea

            });

            SrvAreas.Editar(ObjAreas, CodigoAreasGlobal).then(function (data) {
                data = data.Datos;
                var AreasActualizada = {
                    StrIdArea: data.StrIdArea,
                    StrDescripcion: data.StrDescripcion,
                    DatHoraInicio: data.DatHoraInicio,
                    DatHoraFinal: data.DatHoraFinal,
                    IntDiasLaborales: data.IntDiasLaborales,
                    BitRecordarCitas: data.BitRecordarCitas,
                    IntRecordarCitasAntes: data.IntRecordarCitasAntes,
                    BitMostrarFotosAgenda: data.BitMostrarFotosAgenda,
                    BitCargarFestivos: data.BitCargarFestivos,
                    //FotoArea: data.FotoArea

                };

                //Si solo cambio datos de la Areas, entonces solo hacemos update
                AlmacenAreas.push([{
                    type: "update",
                    key: CodigoAreasGlobal,
                    data: AreasActualizada
                }]);

                CodigoAreasGlobal = data.StrIdArea;
                limpiarAreas();
                FocoRegistro(data.StrIdArea);
                //$("#gridAreas").dxDataGrid("instance").refresh();
                //$("#gridAreas").dxDataGrid("instance").focus();
                LoadSwalBasic('success', 'Notificación', 'Registro actualizado correctamente.', 'btn btn-success', 'Aceptar');

                AreasIrAConsulta();
            }, function (response) {
                $('#Areas_StrIdArea').focus();
            });
        }

    }

    function FocoRegistro(registro) {
        setTimeout(function () {
            $("#gridAreas").dxDataGrid({ focusedRowKey: registro });
        }, 500);
    }

    //Nuevo
    $rootScope.nuevaAreas = function () {

        // Limpiar formulario
        limpiarAreas();

        Proceso = "Nuevo";
        $('#panel_foto_area').hide();
        $('input[accesskey="Areas_StrIdArea"]').attr('id', 'Areas_StrIdArea');
        $('#Areas_StrIdArea').focus();

        $("#gridsInternas").hide();

    }

    //Editar
    $rootScope.editarAreas = function (data) {

        let diasSeleccionados = getSelectedDays(data.IntDiasLaborales);

        function getSelectedDays(IntDiasLaborales) {
            const days = [1, 2, 3, 4, 5, 6, 0];
            let selectedDays = [];

            for (let i = 0; i < days.length; i++) {
                if (IntDiasLaborales & (1 << (i + 1))) {
                    selectedDays.push(days[i]);
                }
            }

            if(selectedDays.includes(1)) {
                $('#checkLunes').dxCheckBox('instance').option('value', true)
            } else {
                $('#checkLunes').dxCheckBox('instance').option('value', false)
            }

            if (selectedDays.includes(2)) {
                $('#checkMartes').dxCheckBox('instance').option('value', true)
            } else {
                $('#checkMartes').dxCheckBox('instance').option('value', false)
            }

            if (selectedDays.includes(3)) {
                $('#checkMiercoles').dxCheckBox('instance').option('value', true)
            } else {
                $('#checkMiercoles').dxCheckBox('instance').option('value', false)
            }

            if (selectedDays.includes(4)) {
                $('#checkJueves').dxCheckBox('instance').option('value', true)
            } else {
                $('#checkJueves').dxCheckBox('instance').option('value', false)
            }

            if (selectedDays.includes(5)) {
                $('#checkViernes').dxCheckBox('instance').option('value', true)
            } else {
                $('#checkViernes').dxCheckBox('instance').option('value', false)
            }

            if (selectedDays.includes(6)) {
                $('#checkSabado').dxCheckBox('instance').option('value', true)
            } else {
                $('#checkSabado').dxCheckBox('instance').option('value', false)
            }

            if (selectedDays.includes(0)) {
                $('#checkDomingo').dxCheckBox('instance').option('value', true)
            } else {
                $('#checkDomingo').dxCheckBox('instance').option('value', false)
            }
            return selectedDays;
        }

        CodigoAreasGlobal = data.StrIdArea;
        //MODIFICAR EL SEGUNDO PARAMETRO SEGUN SEA EL CASO (BLOQUEO)
        Set_Areas_StrIdArea(data.StrIdArea, true);
        Set_Areas_StrDescripcion(data.StrDescripcion, false);
        Set_Areas_DatHoraInicio(data.DatHoraInicio, false);
        Set_Areas_DatHoraFinal(data.DatHoraFinal, false);
        Set_Areas_BitRecordarCitas(data.BitRecordarCitas, false);
        Set_Areas_IntRecordarCitasAntes(data.IntRecordarCitasAntes, false);
        Set_Areas_BitMostrarFotosAgenda(data.BitMostrarFotosAgenda, false);
        Set_Areas_BitCargarFestivos(data.BitCargarFestivos, false);
        //Set_Areas_FotoArea(data.FotoArea, false);


        Proceso = "Editar";

        //MODIFICAR "CONTROLADOR_CAMPO" por el campo siguiente que debe tener el focus al editar
        $('input[accesskey="Areas_StrDescripcion"]').attr('id', 'Areas_StrDescripcion');
        $('#Areas_StrDescripcion').focus();

        $("#gridsInternas").show();

        ConsultarAgendaEstados_Clasificaciones(data.StrIdArea);
        ConsultarAgendaEstados_Estados(data.StrIdArea);

        $('#panel_foto_area').show();
        if (data.FotoArea != undefined && data.FotoArea != "") {
            $('#foto_area').attr("src", "data:image/png;base64, " + data.FotoArea.$value);
            $('#foto_area').show();
            $('#foto_area_blanco').hide();
        } else {
            $('#foto_area').hide();
            $('#foto_area_blanco').show();
        }

        $("#txtAreas_FotoArea").dxFileUploader({
            multiple: false,
            allowedFileExtensions: ['.png', '.jpg', '.gif', '.bmp'],
            uploadMode: "instantly",
            selectButtonText: "Seleccione la foto del Area",
            uploadedMessage: "Foto actualizada de manera correcta",
            uploadUrl: sessionStorage.getItem("RutaServicios") + "/api/Areas/SubirLogo?StrIdArea=" + CodigoAreasGlobal,
            uploadHeaders: { 'Authorization': 'Bearer ' + sessionStorage.getItem("Token") },
            onUploaded: function (e) {

                SrvAreas.ConsultarImagen(CodigoAreasGlobal).then(function (data) {

                    $('#panel_foto_area').show();
                    $('#foto_area').removeAttr("src");
                    $('#foto_area').attr("src", "data:image/png;base64, " + data.FotoArea);
                    if (data.FotoArea != undefined && data.FotoArea != "") {
                        $('#foto_area').attr("src", "data:image/png;base64, " + data.FotoArea);
                        $('#foto_area').show();
                        $('#foto_area_blanco').hide();
                    } else {
                        $('#foto_area').hide();
                        $('#foto_area_blanco').show();
                    }

                    SrvAreas.Obtener().then(function (data) {
                        AlmacenAreas = new DevExpress.data.ArrayStore({
                            key: "StrIdArea",
                            data: data.Datos
                        });
                        $rootScope.consultarAreas(data);
                    });

                });
            },
            onUploadError: function (e) {
                DevExpress.ui.notify("Error al guardar la foto, verifique la clave", 'error', 6000);
            }
        });

        $("#txtAreas_FotoArea").dxFileUploader("instance").reset();

    }

    // Función para limpiar el formulario de Areas
    limpiarAreas = function () {
        //AGREGAR EL PARAMETRO FALSE SI SE DESEA DESBLOQUEAR
        Set_Areas_StrIdArea('', false);
        Set_Areas_StrDescripcion('', false);
        Set_Areas_DatHoraInicio(new Date("2010-01-01T00:00:00"), false);
        Set_Areas_DatHoraFinal(new Date("2010-01-01T00:00:00"), false);
        Set_Areas_IntDiasLaborales('', true);
        Set_Campo_TrabajaLunes('', false);
        Set_Campo_TrabajaMartes('', false);
        Set_Campo_TrabajaMiercoles('', false);
        Set_Campo_TrabajaJueves('', false);
        Set_Campo_TrabajaViernes('', false);
        Set_Campo_TrabajaSabado('', false);
        Set_Campo_TrabajaDomingo('', false);
        Set_Areas_BitRecordarCitas('', false);
        Set_Areas_IntRecordarCitasAntes('', false);
        Set_Areas_BitMostrarFotosAgenda('', false);
        Set_Areas_BitCargarFestivos('', false);
        // Set_Areas_FotoArea('', false);


        Proceso = "Nuevo";
        $('.validation-summary-errors').remove();
    }

    $("#BtnCancelarAreas").dxButton({
        tabIndex: codpermiso_Areas + '16',
        icon: "close",
        text: "Cerrar",
        type: "normal",
        onClick: function (e) {
            AreasIrAConsulta();
        }
    });

    function TeclaEnterAreas(campo) {
        var intervalo_cambio = 100;

        switch (campo) {

            case "txtAreas_StrIdArea":
                $("#txtAreas_StrIdArea").dxTextBox({ tabIndex: codpermiso_Areas + '0' });
                $("#txtAreas_StrDescripcion").dxTextBox({ tabIndex: codpermiso_Areas + '1' });
                setTimeout(function () { $('#txtAreas_StrDescripcion').focus(); }, intervalo_cambio);
                break;

            case "txtAreas_StrDescripcion":
                $("#txtAreas_DatHoraInicio").dxDateBox({ tabIndex: 0000 });
                $("#checkLunes").dxCheckBox({ tabIndex: codpermiso_Areas + '2' });
                setTimeout(function () { $('#checkLunes').focus(); }, intervalo_cambio);
                break;

            case "checkLunes":
                $("#txtAreas_DatHoraInicio").dxDateBox({ tabIndex: 0000 });
                $("#checkMartes").dxCheckBox({ tabIndex: codpermiso_Areas + '3' });
                setTimeout(function () { $('#checkMartes').focus(); }, intervalo_cambio);
                break;

            case "checkMartes":
                $("#txtAreas_DatHoraFinal").dxDateBox({ tabIndex: 0000 });
                $("#checkMiercoles").dxCheckBox({ tabIndex: codpermiso_Areas + '4' });
                setTimeout(function () { $('#checkMiercoles').focus(); }, intervalo_cambio);
                break;

            case "checkMiercoles":
                $("#txtAreas_BitRecordarCitas").dxCheckBox({ tabIndex: 0000 });
                $("#checkJueves").dxCheckBox({ tabIndex: codpermiso_Areas + '5' });
                setTimeout(function () { $('#checkJueves').focus(); }, intervalo_cambio);
                break;

            case "checkJueves":
                $("#txtAreas_IntRecordarCitasAntes").dxNumberBox({ tabIndex: 0000 });
                $("#checkViernes").dxCheckBox({ tabIndex: codpermiso_Areas + '6' });
                setTimeout(function () { $('#checkViernes').focus(); }, intervalo_cambio);
                break;

            case "checkViernes":
                $("#txtAreas_BitCargarFestivos").dxCheckBox({ tabIndex: 0000 });
                $("#checkSabado").dxCheckBox({ tabIndex: codpermiso_Areas + '7' });
                setTimeout(function () { $('#checkSabado').focus(); }, intervalo_cambio);
                break;

            case "checkSabado":
                $("#txtAreas_BitMostrarFotosAgenda").dxCheckBox({ tabIndex: 0000 });
                $("#checkDomingo").dxCheckBox({ tabIndex: codpermiso_Areas + '8' });
                setTimeout(function () { $('#checkDomingo').focus(); }, intervalo_cambio);
                break;

            case "checkDomingo":
                $("#txtAreas_StrIdArea").dxTextBox({ tabIndex: 0000 });
                $("#txtAreas_StrDescripcion").dxTextBox({ tabIndex: 0000 });
                $("#checkDomingo").dxCheckBox({ tabIndex: codpermiso_Areas + '0' });
                $("#txtAreas_DatHoraInicio").dxDateBox({ tabIndex: codpermiso_Areas + '1' });
                setTimeout(function () { $('#txtAreas_DatHoraInicio').focus(); }, intervalo_cambio);
                break;

            case "txtAreas_DatHoraInicio":
                $("#checkLunes").dxCheckBox({ tabIndex: 0000 });
                $("#txtAreas_DatHoraFinal").dxDateBox({ tabIndex: codpermiso_Areas + '2' });
                setTimeout(function () { $('#txtAreas_DatHoraFinal').focus(); }, intervalo_cambio);
                break;

            case "txtAreas_DatHoraFinal":
                $("#checkMartes").dxCheckBox({ tabIndex: 0000 });
                $("#txtAreas_BitRecordarCitas").dxCheckBox({ tabIndex: codpermiso_Areas + '3' });
                setTimeout(function () { $('#txtAreas_BitRecordarCitas').focus(); }, intervalo_cambio);
                break;

            case "txtAreas_BitRecordarCitas":
                $("#checkMiercoles").dxCheckBox({ tabIndex: 0000 });
                $("#txtAreas_IntRecordarCitasAntes").dxNumberBox({ tabIndex: codpermiso_Areas + '4' });
                setTimeout(function () { $('#txtAreas_IntRecordarCitasAntes').focus(); }, intervalo_cambio);
                break;

            case "txtAreas_IntRecordarCitasAntes":
                $("#checkJueves").dxCheckBox({ tabIndex: 0000 });
                $("#txtAreas_BitCargarFestivos").dxCheckBox({ tabIndex: codpermiso_Areas + '5' });
                setTimeout(function () { $('#txtAreas_BitCargarFestivos').focus(); }, intervalo_cambio);
                break;

            case "txtAreas_BitCargarFestivos":
                $("#checkViernes").dxCheckBox({ tabIndex: 0000 });
                $("#txtAreas_BitMostrarFotosAgenda").dxCheckBox({ tabIndex: codpermiso_Areas + '6' });
                setTimeout(function () { $('#txtAreas_BitMostrarFotosAgenda').focus(); }, intervalo_cambio);
                break;

            case "txtAreas_BitMostrarFotosAgenda":
                $("#checkSabado").dxCheckBox({ tabIndex: 0000 });
                $("#BtnGuardarAreas").dxButton({ tabIndex: codpermiso_Areas + '7' });
                setTimeout(function () { $('#BtnGuardarAreas').focus(); }, intervalo_cambio);
                break;

        }
    }

    document.addEventListener('keyup', function (evt) {
        //Validamos tecla F2 para actualizar
        if (evt.key == 'F2' && Editar == "visibility") {
            //Validamos si la clave primaria del maestro esta llena
            if (CodigoAreasGlobal != undefined && CodigoAreasGlobal != "") {
                AlmacenAreas.byKey(CodigoAreasGlobal).done(function (data) {
                    AreasIrAGestion();
                    $rootScope.editarAreas(data);
                }).fail(function (error) {
                    console.log(error);
                });
            }
        }
    });

    var colorbox = function (container, options) {
        var color = options.data.StrValor;
        console.log(color)
        $('<div />').dxColorBox({
            value: color,
            applyValueMode: 'instantly',
            editAlphaChannel: true,
        }).appendTo(container);
    }
});

// Funciones para asignar valores a los campos
function Set_Areas_StrIdArea(StrIdArea_Areas, deshabilitado) {
    $('#txtAreas_StrIdArea').dxTextBox({ value: StrIdArea_Areas, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Areas_StrDescripcion(StrDescripcion_Areas, deshabilitado) {
    $('#txtAreas_StrDescripcion').dxTextBox({ value: StrDescripcion_Areas, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Areas_DatHoraInicio(DatHoraInicio_Areas, deshabilitado) {
    $('#txtAreas_DatHoraInicio').dxDateBox({ value: DatHoraInicio_Areas, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Areas_DatHoraFinal(DatHoraFinal_Areas, deshabilitado) {
    $('#txtAreas_DatHoraFinal').dxDateBox({ value: DatHoraFinal_Areas, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Areas_IntDiasLaborales(IntDiasLaborales_Areas, deshabilitado) {
    $('#txtAreas_IntDiasLaborales').dxNumberBox({ value: IntDiasLaborales_Areas, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Campo_TrabajaLunes(Campo_TrabajaLunes_Areas, deshabilitado) {
    $('#checkLunes').dxCheckBox({ value: Campo_TrabajaLunes_Areas, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Campo_TrabajaMartes(Campo_TrabajaMartes_Areas, deshabilitado) {
    $('#checkMartes').dxCheckBox({ value: Campo_TrabajaMartes_Areas, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Campo_TrabajaMiercoles(Campo_TrabajaMiercoles_Areas, deshabilitado) {
    $('#checkMiercoles').dxCheckBox({ value: Campo_TrabajaMiercoles_Areas, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Campo_TrabajaJueves(Campo_TrabajaJueves_Areas, deshabilitado) {
    $('#checkJueves').dxCheckBox({ value: Campo_TrabajaJueves_Areas, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Campo_TrabajaViernes(Campo_TrabajaViernes_Areas, deshabilitado) {
    $('#checkViernes').dxCheckBox({ value: Campo_TrabajaViernes_Areas, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Campo_TrabajaSabado(Campo_TrabajaSabado_Areas, deshabilitado) {
    $('#checkSabado').dxCheckBox({ value: Campo_TrabajaSabado_Areas, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Campo_TrabajaDomingo(Campo_TrabajaDomingo_Areas, deshabilitado) {
    $('#checkDomingo').dxCheckBox({ value: Campo_TrabajaDomingo_Areas, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Areas_BitRecordarCitas(BitRecordarCitas_Areas, deshabilitado) {
    $('#txtAreas_BitRecordarCitas').dxCheckBox({ value: BitRecordarCitas_Areas, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Areas_IntRecordarCitasAntes(IntRecordarCitasAntes_Areas, deshabilitado) {
    $('#txtAreas_IntRecordarCitasAntes').dxNumberBox({ value: IntRecordarCitasAntes_Areas, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Areas_BitMostrarFotosAgenda(BitMostrarFotosAgenda_Areas, deshabilitado) {
    $('#txtAreas_BitMostrarFotosAgenda').dxCheckBox({ value: BitMostrarFotosAgenda_Areas, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Areas_BitCargarFestivos(BitCargarFestivos_Areas, deshabilitado) {
    $('#txtAreas_BitCargarFestivos').dxCheckBox({ value: BitCargarFestivos_Areas, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

//function Set_Areas_FotoArea(FotoArea_Areas, deshabilitado) {
//    $('#txtAreas_FotoArea').dxFileUploader({ value: FotoArea_Areas, disabled: deshabilitado }).dxValidator({ validationRules: [] });
//}


// Mostrar lista de Areas
function AreasIrAConsulta() {
    $("#PnlGridAreas").show();
    $("#PnlGestionAreas").hide();
}

// Mostrar formulario de gestión de Areas
function AreasIrAGestion() {
    $("#PnlGridAreas").hide();
    $("#PnlGestionAreas").show();
}
