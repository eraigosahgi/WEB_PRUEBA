var PermisosUsuario = [];
var OpcionesUsuario = [];
var ValidacionHP = false;


Permisos_Storage = [];
AlmacenPermisos = new DevExpress.data.ArrayStore({
    key: "Codigo",
    data: Permisos_Storage
});


AlmacenPermisosActualizados = new DevExpress.data.ArrayStore({
    key: "Codigo",
    data: Permisos_Storage
});

var txt_hgi_UsuariosPermisos_Usuario;
var loadPanel;
var usuario;

app.controller('UsuariosPermisosController', function UsuariosPermisosController($scope, $rootScope, $location, SrvComboTabla, SrvListaGenerica, SrvUsuarios, SrvOpcionesPorUsuario) {

    $('#contenedor_permisos_usuario').hide();

    var lista_modulos = JSON.parse(sessionStorage.getItem("ListadoModulos"));
    if (lista_modulos != undefined || lista_modulos != null) {

        for (var i = 0; i < lista_modulos.length; i++) {
            if (lista_modulos[i].AplicacionCodigo == sessionStorage.getItem("AplicacionCodigo")) {
                $rootScope.Edicion = lista_modulos[i].EdicionAplicativo;
                break;
            }
        }
    }

    var ValidarGestionPermisos = "ValidarGestionPermisos";
    $("#summary_permisos_usuarios").dxValidationSummary({
        validationGroup: ValidarGestionPermisos
    });

    var Lista_TrxOpcExt = [];

    $.ajax({
        type: "GET",
        url: sessionStorage.getItem("RutaServicios") + '/api/OpcExtrasXUsuario/ObtenerListaConPermisos?tipo=1',
        headers:
       {
           'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
       },
        success: function (datos) {
            Lista_TrxOpcExt = datos;
        },
    }).fail(function (response) {
        DevExpress.ui.notify(response, 'error', 9000);
    });

    var Lista_TiposTercerosOpcExt = [];

    $.ajax({
        type: "GET",
        url: sessionStorage.getItem("RutaServicios") + '/api/OpcExtrasXUsuario/ObtenerLista?tipo=2',
        headers:
       {
           'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
       },
        success: function (datos) {
            Lista_TiposTercerosOpcExt = datos;
        },
    }).fail(function (response) {
        DevExpress.ui.notify(response, 'error', 9000);
    });

    var Lista_BodegasOpcExt = [];

    $.ajax({
        type: "GET",
        url: sessionStorage.getItem("RutaServicios") + '/api/OpcExtrasXUsuario/ObtenerLista?tipo=3',
        headers:
       {
           'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
       },
        success: function (datos) {
            Lista_BodegasOpcExt = datos;
        },
    }).fail(function (response) {
        DevExpress.ui.notify(response, 'error', 9000);
    });

    var Lista_LineasOpcExt = [];

    $.ajax({
        type: "GET",
        url: sessionStorage.getItem("RutaServicios") + '/api/OpcExtrasXUsuario/ObtenerLista?tipo=5',
        headers:
       {
           'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
       },
        success: function (datos) {
            Lista_LineasOpcExt = datos;
        },
    }).fail(function (response) {
        DevExpress.ui.notify(response, 'error', 9000);
    });

    var Lista_ConceptosPagoOpcExt = [];

    $.ajax({
        type: "GET",
        url: sessionStorage.getItem("RutaServicios") + '/api/OpcExtrasXUsuario/ObtenerLista?tipo=6',
        headers:
       {
           'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
       },
        success: function (datos) {
            Lista_ConceptosPagoOpcExt = datos;
        },
    }).fail(function (response) {
        DevExpress.ui.notify(response, 'error', 9000);
    });

    var Lista_SucursalesOpcExt = [];

    $.ajax({
        type: "GET",
        url: sessionStorage.getItem("RutaServicios") + '/api/OpcExtrasXUsuario/ObtenerLista?tipo=12',
        headers:
       {
           'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
       },
        success: function (datos) {
            Lista_SucursalesOpcExt = datos;
        },
    }).fail(function (response) {
        DevExpress.ui.notify(response, 'error', 9000);
    });

    var Lista_CentroCostosOpcExt = [];

    $.ajax({
        type: "GET",
        url: sessionStorage.getItem("RutaServicios") + '/api/OpcExtrasXUsuario/ObtenerLista?tipo=13',
        headers:
       {
           'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
       },
        success: function (datos) {
            Lista_CentroCostosOpcExt = datos;
        },
    }).fail(function (response) {
        DevExpress.ui.notify(response, 'error', 9000);
    });

    var Lista_SubcentrosCostosOpcExt = [];

    $.ajax({
        type: "GET",
        url: sessionStorage.getItem("RutaServicios") + '/api/OpcExtrasXUsuario/ObtenerLista?tipo=14',
        headers:
       {
           'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
       },
        success: function (datos) {
            Lista_SubcentrosCostosOpcExt = datos;
        },
    }).fail(function (response) {
        DevExpress.ui.notify(response, 'error', 9000);
    });

    //Carga inicial General******************************************************************************************

    ///Usuario
    CargarListaLookup("/api/Usuarios/ConsultarNew?valida_permiso=false", "UsuariosPermisos_Usuario", "", "StrIdUsuario", "StrNombre", 0);
    $("#UsuariosPermisos_Usuario").dxLookup({
        label: "Usuario",
        placeholder: '',
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (e) {
            txt_hgi_UsuariosPermisos_Usuario = e.value;

            TeclaEnterPermisosUsuario(txt_hgi_UsuariosPermisos_Usuario)

            if (txt_hgi_UsuariosPermisos_Usuario == '' || txt_hgi_UsuariosPermisos_Usuario == null) {

                $('#contenedor_permisos_usuario').hide();
                $('#UsuariosPermisos_Usuario').dxLookup({}).dxValidator({
                    validationGroup: ValidarGestionPermisos,
                    validationRules: [{
                        type: "required",
                        message: "Debe seleccionar un usuario."
                    }]
                });
            } else {
                $('#contenedor_permisos_usuario').show();
            }
        },
    }).dxValidator({
        validationGroup: ValidarGestionPermisos,
        validationRules: [{
            type: "required",
            message: "Debe seleccionar un usuario."
        }]
    });


    //ConsultarPermisos();
    //Consultar Permisos
    function ConsultarPermisos(usuario) {
        if (usuario) {
            SrvOpcionesPorUsuario.Obtener(usuario).then(function (Datos) {
                AlmacenPermisos = new DevExpress.data.ArrayStore({
                    key: "Codigo",
                    data: Datos
                });
                GenerarTreeList();
                GenerarOpcExtrasXUsuario(txt_hgi_UsuariosPermisos_Usuario, "grid_opc_extras_usuario", 1, Lista_TrxOpcExt);
                GenerarOpcExtrasXUsuario(txt_hgi_UsuariosPermisos_Usuario, "grid_opc_extras_usuario_tipos_terceros", 2, Lista_TiposTercerosOpcExt);
                GenerarOpcExtrasXUsuario(txt_hgi_UsuariosPermisos_Usuario, "grid_opc_extras_usuario_bodegas", 3, Lista_BodegasOpcExt);
                GenerarOpcExtrasXUsuario(txt_hgi_UsuariosPermisos_Usuario, "grid_opc_extras_usuario_lineas", 5, Lista_LineasOpcExt);
                GenerarOpcExtrasXUsuario(txt_hgi_UsuariosPermisos_Usuario, "grid_opc_extras_usuario_conceptos_pago", 6, Lista_ConceptosPagoOpcExt);
                GenerarOpcExtrasXUsuario(txt_hgi_UsuariosPermisos_Usuario, "grid_opc_extras_usuario_sucursales", 12, Lista_SucursalesOpcExt);
                GenerarOpcExtrasXUsuario(txt_hgi_UsuariosPermisos_Usuario, "grid_opc_extras_usuario_centro_costos", 13, Lista_CentroCostosOpcExt);
                GenerarOpcExtrasXUsuario(txt_hgi_UsuariosPermisos_Usuario, "grid_opc_extras_usuario_subcentros_costos", 14, Lista_SubcentrosCostosOpcExt);
            });
        } else {
            GenerarTreeList();
            GenerarOpcExtrasXUsuario("", "grid_opc_extras_usuario", 1, Lista_TrxOpcExt);
            GenerarOpcExtrasXUsuario("", "grid_opc_extras_usuario_tipos_terceros", 2, Lista_TiposTercerosOpcExt);
            GenerarOpcExtrasXUsuario("", "grid_opc_extras_usuario_bodegas", 3, Lista_BodegasOpcExt);
            GenerarOpcExtrasXUsuario("", "grid_opc_extras_usuario_lineas", 5, Lista_LineasOpcExt);
            GenerarOpcExtrasXUsuario("", "grid_opc_extras_usuario_conceptos_pago", 6, Lista_ConceptosPagoOpcExt);
            GenerarOpcExtrasXUsuario("", "grid_opc_extras_usuario_sucursales", 12, Lista_SucursalesOpcExt);
            GenerarOpcExtrasXUsuario("", "grid_opc_extras_usuario_centro_costos", 13, Lista_CentroCostosOpcExt);
            GenerarOpcExtrasXUsuario("", "grid_opc_extras_usuario_subcentros_costos", 14, Lista_SubcentrosCostosOpcExt);
        }
    }


    loadPanel = $(".loadpanel").dxLoadPanel({
        //shadingColor: "rgba(0,0,0,0.4)",
        position: { of: "#treeListOpcionesPermisos" },
        visible: false,
        message: (txt_hgi_UsuariosPermisos_Usuario == "") ? "Seleccione un usuario" : "Actualizando Permisos ",
        showIndicator: true,
        showPane: false,
        shading: false,
        closeOnOutsideClick: false,
    }).dxLoadPanel("instance");


    //Construye el TreeList
    function GenerarTreeList() {

        $("#treeListOpcionesPermisos").dxTreeList({
            dataSource: {
                store: AlmacenPermisos,
                reshapeOnPush: true
            },
            onContentReady: function (e) {
                loadPanel.hide();
            },
            loadPanel: {
                enabled: "auto",
                height: 90,
                indicatorSrc: "",
                shading: false,
                shadingColor: "",
                showIndicator: true,
                showPane: true,
                text: "Actualizando Permisos",
                width: 200
            },
            keyExpr: "Codigo",
            parentIdExpr: "Dependencia",
            columnAutoWidth: true,
            useSubmitBehavior: false,
            rowAlternationEnabled: true,
            cacheEnabled: true,
            rootValue: 0,
            expandedRowKeys: [1],
            showRowLines: true,
            showBorders: true,
            columns: [
				{
				    dataField: "Descripcion",
				    caption: "Descripción",
				    cssClass: "col-md-3",
				},
		{
		    caption: "Consultar",
		    cssClass: "col-xs-3 col-md-1",
		    alignment: "center",
		    cellTemplate: function (container, options) {
		        $("<div  id='Consultar_" + options.data.Codigo + "'>")
					.append($("<input type='checkbox' ng-model='fieldView' ng-checked='checked' ng-disabled='checked'>")).dxCheckBox({
					    value: options.data.Activado,
					    onValueChanged: function (e) {
					        ValidarOpcion(options.data, options.data.Codigo, e.value, 1);
					    }
					}).removeClass("dx-button dx-button-normal dx-widget")
					.append($(""))

				  .appendTo(container);

		    }
		},

		{
		    caption: "Modificar",
		    cssClass: "col-xs-3 col-md-1",
		    alignment: "center",
		    cellTemplate: function (container, options) {
		        $("<div  id='Editar_" + options.data.Codigo + "'>")
					.append($("<input type='checkbox' ng-model='fieldView' ng-checked='checked' ng-disabled='checked'>")).dxCheckBox({
					    value: options.data.Editar,
					    onValueChanged: function (e) {
					        ValidarOpcion(options.data, options.data.Codigo, e.value, 2);
					    }
					}).removeClass("dx-button dx-button-normal dx-widget")
					.append($(""))
					.appendTo(container);
		    }
		},

			{
			    caption: "Crear",
			    cssClass: "col-xs-3 col-md-1",
			    alignment: "center",
			    cellTemplate: function (container, options) {
			        $("<div  id='Crear_" + options.data.Codigo + "'>")
						.append($("<input type='checkbox' ng-model='fieldView' ng-checked='checked' ng-disabled='checked'>")).dxCheckBox({
						    value: options.data.Ingresar,
						    onValueChanged: function (e) {
						        ValidarOpcion(options.data, options.data.Codigo, e.value, 3);
						    }
						}).removeClass("dx-button dx-button-normal dx-widget")
						.append($(""))
						.appendTo(container);
			    }
			},



		{
		    caption: "Eliminar",
		    cssClass: "col-xs-3 col-md-1",
		    alignment: "center",
		    cellTemplate: function (container, options) {
		        $("<div  id='Eliminar_" + options.data.Codigo + "'>")
				.append($("<input type='checkbox' ng-model='fieldView' ng-checked='checked' ng-disabled='checked'>")).dxCheckBox({
				    value: options.data.Eliminar,
				    onValueChanged: function (e) {
				        ValidarOpcion(options.data, options.data.Codigo, e.value, 4);
				    }
				}).removeClass("dx-button dx-button-normal dx-widget")
				.append($(""))
				.appendTo(container);
		    }
		},
		{
		    caption: "Anular",
		    cssClass: "col-xs-3 col-md-1",
		    alignment: "center",
		    cellTemplate: function (container, options) {
		        $("<div  id='Anular_" + options.data.Codigo + "'>")
				.append($("<input type='checkbox' ng-model='fieldView' ng-checked='checked' ng-disabled='checked'>")).dxCheckBox({
				    value: options.data.Anular,
				    onValueChanged: function (e) {
				        ValidarOpcion(options.data, options.data.Codigo, e.value, 5);
				    }
				}).removeClass("dx-button dx-button-normal dx-widget")
				.append($(""))
				.appendTo(container);
		    }
		},
		{
		    caption: "Imprimir",
		    cssClass: "col-xs-3 col-md-1",
		    alignment: "center",
		    cellTemplate: function (container, options) {
		        $("<div  id='Imprimir_" + options.data.Codigo + "'>")
				.append($("<input type='checkbox' ng-model='fieldView' ng-checked='checked' ng-disabled='checked'>")).dxCheckBox({
				    value: options.data.Imprimir,
				    onValueChanged: function (e) {
				        ValidarOpcion(options.data, options.data.Codigo, e.value, 6);
				    }
				}).removeClass("dx-button dx-button-normal dx-widget")
				.append($(""))
				.appendTo(container);
		    }
		},
		{
		    caption: "Gestión",
		    cssClass: "col-xs-3 col-md-1",
		    alignment: "center",
		    cellTemplate: function (container, options) {
		        $("<div  id='Gestion_" + options.data.Codigo + "'>")
				.append($("<input type='checkbox' ng-model='fieldView' ng-checked='checked' ng-disabled='checked'>")).dxCheckBox({
				    value: options.data.Gestion,
				    onValueChanged: function (e) {
				        ValidarOpcion(options.data, options.data.Codigo, e.value, 7);
				    }
				}).removeClass("dx-button dx-button-normal dx-widget")
				.append($(""))
				.appendTo(container);
		    }
		},
		{
		    caption: "Servicios",
		    cssClass: "col-xs-3 col-md-1",
		    alignment: "center",
		    cellTemplate: function (container, options) {
		        $("<div  id='Servicios_" + options.data.Codigo + "'>")
				.append($("<input type='checkbox' ng-model='fieldView' ng-checked='checked' ng-disabled='checked'>")).dxCheckBox({
				    value: options.data.Servicios,
				    onValueChanged: function (e) {
				        ValidarOpcion(options.data, options.data.Codigo, e.value, 8);
				    }
				}).removeClass("dx-button dx-button-normal dx-widget")
				.append($(""))
				.appendTo(container);
		    }
		}
            ],
        });

    }

    //Grid transacciones opciones extra
    function GenerarOpcExtrasXUsuario(usuario, gridId, tipo, lista) {

        if (usuario == undefined || usuario == '') {
            $("#" + gridId).dxDataGrid({ disabled: true });
        } else {
            $("#" + gridId).dxDataGrid({ disabled: false });
        }

        $("#" + gridId).dxDataGrid({
            dataSource: DevExpress.data.AspNet.createStore({
                key: 'IdSeguridad',
                loadUrl: sessionStorage.getItem("RutaServicios") + '/api/OpcExtrasXUsuario/ConsultarNew',
                insertUrl: sessionStorage.getItem("RutaServicios") + 'api/OpcExtrasXUsuario/Insertar?usuario=' + usuario + '&tipo=' + tipo,
                updateUrl: sessionStorage.getItem("RutaServicios") + 'api/OpcExtrasXUsuario/ActualizarNew',
                deleteUrl: sessionStorage.getItem("RutaServicios") + 'api/OpcExtrasXUsuario/Eliminar',
                onBeforeSend: function (method, ajaxOptions) {

                    ajaxOptions.data.filter = "[['Usuario','" + usuario + "'],['IntTipo','" + tipo + "']]"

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
                $("#" + gridId).dxDataGrid({ focusedRowKey: "" });
                ////console.log(e)
                DevExpress.ui.notify("Registro guardado", 'success', 3000);
            },

            //onRowInserted: function (e) {
            //    console.log(e)
            //},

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
                            filtro_sec = "";
                            $("#" + gridId).dxDataGrid("instance").refresh();
                        }
                    }
                })
            },
            columns: (() => {
                let columns = [
                    {
                        caption: 'IntEmpresa',
                        dataField: 'IntEmpresa',
                        visible: false
                    },
                    {
                        caption: 'IntTipo',
                        dataField: 'IntTipo',
                        visible: false
                    },
                    {
                        caption: 'Usuario',
                        dataField: 'Usuario',
                        visible: false
                    },
                    {
                        caption: tipo == 1 ? 'Transacción' : (tipo == 2 ? 'Tipo de tercero' : (tipo == 3 ? 'Bodega' : (tipo == 5 ? 'Línea' : (tipo == 6 ? 'Concepto de pago' : (tipo == 12 ? 'Sucursal' : (tipo == 13 ? 'Centro de costos' : 'Subcentro de costos')))))),
                        dataField: 'StrValor',
                        width: tipo == 1 ? "20%" : "80%",
                        lookup: {
                            dataSource: lista,
                            valueExpr: 'Opcion',
                            searchExpr: ['Opcion', 'Descripcion'],
                            displayExpr: function (item) {
                                return item.Opcion + ' - ' + item.Descripcion;
                            },
                        },
                        validationRules: [{
                            type: 'required',
                            message: 'Este campo es requerido',
                        }]
                    },
                    {
                        caption: 'IntValor',
                        dataField: 'IntValor',
                        visible: false
                    }
                ];

                if (tipo == 1) {
                    columns.push(
                        {
                            caption: 'Consultar',
                            dataField: 'Activado',
                            dataType: 'boolean',
                            value: 0
                        },
                        {
                            caption: 'Editar',
                            dataField: 'Editar',
                            dataType: 'boolean',
                            value: 0
                        },
                        {
                            caption: 'Ingresar',
                            dataField: 'Ingresar',
                            dataType: 'boolean',
                            value: 0
                        },
                        {
                            caption: 'Eliminar',
                            dataField: 'Eliminar',
                            dataType: 'boolean',
                            value: 0
                        },
                        {
                            caption: 'Anular',
                            dataField: 'Anular',
                            dataType: 'boolean',
                            value: 0
                        },
                        {
                            caption: 'Imprimir',
                            dataField: 'Imprimir',
                            dataType: 'boolean',
                            value: 0
                        },
                        {
                            caption: 'Gestión',
                            dataField: 'Gestion',
                            dataType: 'boolean',
                            value: 0
                        },
                        {
                            caption: 'Seguimiento',
                            dataField: 'Seguimiento',
                            dataType: 'boolean',
                            value: 0
                        },
                        {
                            caption: 'Estado',
                            dataField: 'IntEstadoDoc',
                            lookup: {
                                dataSource: {
                                    store: {
                                        type: 'array',
                                        data: [
                                            { Codigo: 0, Descripcion: 'General', },
                                            { Codigo: 2, Descripcion: 'Anulado', },
                                            { Codigo: 3, Descripcion: 'Traslado', },
                                            { Codigo: 4, Descripcion: 'Recibir', },
                                            { Codigo: 5, Descripcion: 'Terminar', },
                                        ],
                                        key: 'Codigo',
                                    },
                                    onBeforeSend(method, ajaxOptions) {
                                        ajaxOptions.headers = {
                                            'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                                        };
                                    },
                                },
                                valueExpr: 'Codigo',
                                displayExpr: 'Descripcion',
                                searchExpr: ['Codigo', 'Descripcion']
                            },
                            validationRules: [{
                                type: 'required',
                                message: 'Este campo es requerido',
                            }]
                        }
                    );
                } else {
                    columns.push({
                        type: 'buttons',
                        width: '20%',
                        buttons: ['edit', 'delete']
                    });
                }

                return columns;
            })()
        });
    }

    //Validar Opcion seleccionada
    function ValidarOpcion(objeto, opcion, valor, accion) {
        try {

            loadPanel.show();
            var Objeto_actualizado = RectorarOpcion(objeto, valor, accion);

            AlmacenPermisos.push([{
                type: "update",
                key: Objeto_actualizado.Codigo,
                data: Objeto_actualizado
            }]);
            AlmacenPermisosActualizados.push([{ type: "remove", key: Objeto_actualizado.Codigo }]);
            AlmacenPermisosActualizados.push([{ type: "insert", data: Objeto_actualizado }]);
            MarcarOpcionesEnCascadaHijos(opcion, valor, accion);

            //*************************************
            if (valor) {
                MarcarOpcionesEnCascadaPadres(objeto.Dependencia, valor, accion);
            } else {
                DesmarcarOpcionesEnCascadaPadres(objeto.Dependencia, valor, accion);
            }


        } catch (err) {
            loadPanel.hide();
        }

    }
    //Marcar Permisos en cascada
    function MarcarOpcionesEnCascadaHijos(opcion, valor, accion) {
        //*********************************************
        AlmacenPermisos.load().done(function (result) {

            var dataSource = new DevExpress.data.DataSource({
                store: {
                    type: "array",
                    key: "Codigo",
                    data: result
                },
                pageSize: 10000,

            });
            dataSource.filter("Dependencia", "=", opcion);

            dataSource.load().done(function (result) {
                result.forEach(function callback(item) {
                    var Objeto_actualizado = RectorarOpcion(item, valor, accion);
                    AlmacenPermisos.push([{
                        type: "update",
                        key: Objeto_actualizado.Codigo,
                        data: Objeto_actualizado
                    }]);

                    AlmacenPermisosActualizados.push([{ type: "remove", key: Objeto_actualizado.Codigo }]);
                    AlmacenPermisosActualizados.push([{ type: "insert", data: Objeto_actualizado }]);
                    MarcarOpcionesEnCascadaHijos(Objeto_actualizado.Codigo, valor, accion);
                });
            });
        });

    }

    //Marcar Permisos en cascada
    function MarcarOpcionesEnCascadaPadres(opcion, valor, accion) {
        //*********************************************

        AlmacenPermisos.load().done(function (result) {

            var dataSource = new DevExpress.data.DataSource({
                store: {
                    type: "array",
                    key: "Codigo",
                    data: result
                },
                pageSize: 10000,

            });
            dataSource.filter("Codigo", "=", opcion);

            dataSource.load().done(function (result) {
                result.forEach(function callback(item) {
                    var Objeto_actualizado = RectorarOpcion(item, valor, accion);
                    AlmacenPermisos.push([{
                        type: "update",
                        key: Objeto_actualizado.Codigo,
                        data: Objeto_actualizado
                    }]);

                    AlmacenPermisosActualizados.push([{ type: "remove", key: Objeto_actualizado.Codigo }]);
                    AlmacenPermisosActualizados.push([{ type: "insert", data: Objeto_actualizado }]);

                    if (valor) {
                        MarcarOpcionesEnCascadaPadres(Objeto_actualizado.Dependencia, valor, accion);
                    }

                });

            });
        });
    }

    //Desmarcar las opciones del padre
    function DesmarcarOpcionesEnCascadaPadres(opcion, valor, accion) {
        //*********************************************

        AlmacenPermisos.load().done(function (result) {

            var dataSource = new DevExpress.data.DataSource({
                store: {
                    type: "array",
                    key: "Codigo",
                    data: result
                },
                pageSize: 10000,

            });
            dataSource.filter("Codigo", "=", opcion);

            dataSource.load().done(function (result) {
                result.forEach(function callback(item) {


                    AlmacenPermisos.load().done(function (result) {

                        var dataSource = new DevExpress.data.DataSource({
                            store: {
                                type: "array",
                                key: "Codigo",
                                data: result
                            },
                            pageSize: 10000,

                        });
                        //dataSource.filter("Codigo", "=", opcion);
                        dataSource.filter(["Dependencia", "=", opcion], ["Activado", "=", true]);

                        dataSource.load().done(function (result) {
                            if (result.length > 0) {
                                return true;
                            } else {
                                //Si no tiene padre, entonces desmarcamos al padre
                                var Objeto_actualizado = RectorarOpcion(item, valor, accion);
                                AlmacenPermisos.push([{
                                    type: "update",
                                    key: Objeto_actualizado.Codigo,
                                    data: Objeto_actualizado
                                }]);

                                AlmacenPermisosActualizados.push([{ type: "remove", key: Objeto_actualizado.Codigo }]);
                                AlmacenPermisosActualizados.push([{ type: "insert", data: Objeto_actualizado }]);
                                //Seguimos validando si el padre, del padre, tiene hijos
                                DesmarcarOpcionesEnCascadaPadres(item.Dependencia, valor, accion);
                            }
                        });
                    });

                });

            });
        });
    }

    function RectorarOpcion(objeto, valor, accion) {
        switch (accion) {
            case 1:
                objeto.Activado = valor;
                break;
            case 2:
                objeto.Editar = valor;
                break;
            case 3:
                objeto.Ingresar = valor;
                break;
            case 4:
                objeto.Eliminar = valor;
                break;
            case 5:
                objeto.Anular = valor;
                break;
            case 6:
                objeto.Imprimir = valor;
                break;
            case 7:
                objeto.Gestion = valor;
                break;
            case 8:
                objeto.Servicios = valor;
                break;
        }
        return objeto;
    }

    function TeclaEnterPermisosUsuario(usuario) {
        AlmacenPermisosActualizados.clear();
        PermisosUsuario = [];
        OpcionesUsuario = [];
        ValidacionHP = false;

        Permisos_Storage = [];
        AlmacenPermisos = new DevExpress.data.ArrayStore({
            key: "Codigo",
            data: Permisos_Storage
        });

        ConsultarPermisos(usuario);
    }

    //Botoón guardar
    $("#BtnGuardarPermisosUsuario").dxButton({
        tabIndex: 1,
        text: "Guardar",
        type: "success",
        validationGroup: ValidarGestionPermisos,
        onClick: function (e) {
            var result = e.validationGroup.validate();
            if (result.isValid) {

                AlmacenPermisosActualizados.load().done(function (resultado) {

                    resultado.forEach(function callback(Opcion) {
                        var ObjOpcion = ({
                            Aplicacion: Opcion.Aplicacion,
                            Opcion: Opcion.Codigo,
                            Usuario: txt_hgi_UsuariosPermisos_Usuario,
                            Activado: Opcion.Activado,
                            Editar: Opcion.Editar,
                            Ingresar: Opcion.Ingresar,
                            Eliminar: Opcion.Eliminar,
                            Anular: Opcion.Anular,
                            Imprimir: Opcion.Imprimir,
                            Gestion: Opcion.Gestion,
                            Servicios: Opcion.Servicios,
                        });

                        OpcionesUsuario.push(ObjOpcion);
                    });

                    SrvOpcionesPorUsuario.GestionarOpciones(txt_hgi_UsuariosPermisos_Usuario, OpcionesUsuario).then(function (Datos) {

                        LoadSwalBasic('success', 'Notificación', 'Permisos almacenados correctamente.', 'btn btn-success', 'Aceptar');
                        AlmacenPermisosActualizados.clear();
                        PermisosUsuario = [];
                        OpcionesUsuario = [];
                        ValidacionHP = false;

                        //Permisos_Storage = [];
                        //AlmacenPermisos = new DevExpress.data.ArrayStore({
                        //    key: "Codigo",
                        //    data: Permisos_Storage
                        //});
                    });
                });
            }
        },

    });

});
