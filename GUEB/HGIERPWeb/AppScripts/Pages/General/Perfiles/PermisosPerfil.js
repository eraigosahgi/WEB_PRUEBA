var PermisosPerfil = [];
var OpcionesPerfil = [];
var ValidacionHP = false;


PermisosPerfil_Storage = [];
AlmacenPermisosPerfil = new DevExpress.data.ArrayStore({
    key: "Codigo",
    data: PermisosPerfil_Storage
});


AlmacenPermisosPerfilActualizados = new DevExpress.data.ArrayStore({
    key: "Codigo",
    data: PermisosPerfil_Storage
});


var
CodigoPermisosPerfilGlobal,
Datos_PermisosPerfil_Perfil,
loadPanel;

app.controller('PermisosPerfilConsultaController', function PermisosPerfilConsultaController($scope, $rootScope, $location, SrvComboTabla, SrvListaGenerica, SrvPermisosPerfil) {

    $('#contenedor_permisos_perfil').hide();

    var lista_modulos = JSON.parse(sessionStorage.getItem("ListadoModulos"));
    if (lista_modulos != undefined || lista_modulos != null) {

        for (var i = 0; i < lista_modulos.length; i++) {
            if (lista_modulos[i].AplicacionCodigo == sessionStorage.getItem("AplicacionCodigo")) {
                $rootScope.Edicion = lista_modulos[i].EdicionAplicativo;
                break;
            }
        }
    }

    var ValidarGestionPermisosPerfil = "ValidarGestionPermisosPerfil";
    $("#summary_permisos_Perfil").dxValidationSummary({
        validationGroup: ValidarGestionPermisosPerfil
    });

    var Lista_TrxOpcExt_Perfil = [];

    $.ajax({
        type: "GET",
        url: sessionStorage.getItem("RutaServicios") + '/api/OpcExtrasXUsuario/ObtenerListaConPermisos?tipo=1',
        headers:
       {
           'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
       },
        success: function (datos) {
            Lista_TrxOpcExt_Perfil = datos;
        },
    }).fail(function (response) {
        DevExpress.ui.notify(response, 'error', 9000);
    });

    var Lista_TiposTercerosOpcExt_Perfil = [];

    $.ajax({
        type: "GET",
        url: sessionStorage.getItem("RutaServicios") + '/api/OpcExtrasXPerfil/ObtenerLista?tipo=2',
        headers:
       {
           'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
       },
        success: function (datos) {
            Lista_TiposTercerosOpcExt_Perfil = datos;
        },
    }).fail(function (response) {
        DevExpress.ui.notify(response, 'error', 9000);
    });

    var Lista_BodegasOpcExt_Perfil = [];

    $.ajax({
        type: "GET",
        url: sessionStorage.getItem("RutaServicios") + '/api/OpcExtrasXPerfil/ObtenerLista?tipo=3',
        headers:
       {
           'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
       },
        success: function (datos) {
            Lista_BodegasOpcExt_Perfil = datos;
        },
    }).fail(function (response) {
        DevExpress.ui.notify(response, 'error', 9000);
    });

    var Lista_LineasOpcExt_Perfil = [];

    $.ajax({
        type: "GET",
        url: sessionStorage.getItem("RutaServicios") + '/api/OpcExtrasXPerfil/ObtenerLista?tipo=5',
        headers:
       {
           'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
       },
        success: function (datos) {
            Lista_LineasOpcExt_Perfil = datos;
        },
    }).fail(function (response) {
        DevExpress.ui.notify(response, 'error', 9000);
    });

    var Lista_ConceptosPagoOpcExt_Perfil = [];

    $.ajax({
        type: "GET",
        url: sessionStorage.getItem("RutaServicios") + '/api/OpcExtrasXPerfil/ObtenerLista?tipo=6',
        headers:
       {
           'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
       },
        success: function (datos) {
            Lista_ConceptosPagoOpcExt_Perfil = datos;
        },
    }).fail(function (response) {
        DevExpress.ui.notify(response, 'error', 9000);
    });

    var Lista_SucursalesOpcExt_Perfil = [];

    $.ajax({
        type: "GET",
        url: sessionStorage.getItem("RutaServicios") + '/api/OpcExtrasXPerfil/ObtenerLista?tipo=12',
        headers:
       {
           'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
       },
        success: function (datos) {
            Lista_SucursalesOpcExt_Perfil = datos;
        },
    }).fail(function (response) {
        DevExpress.ui.notify(response, 'error', 9000);
    });

    var Lista_CentroCostosOpcExt_Perfil = [];

    $.ajax({
        type: "GET",
        url: sessionStorage.getItem("RutaServicios") + '/api/OpcExtrasXPerfil/ObtenerLista?tipo=13',
        headers:
       {
           'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
       },
        success: function (datos) {
            Lista_CentroCostosOpcExt_Perfil = datos;
        },
    }).fail(function (response) {
        DevExpress.ui.notify(response, 'error', 9000);
    });

    var Lista_SubcentrosCostosOpcExt_Perfil = [];

    $.ajax({
        type: "GET",
        url: sessionStorage.getItem("RutaServicios") + '/api/OpcExtrasXPerfil/ObtenerLista?tipo=14',
        headers:
       {
           'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
       },
        success: function (datos) {
            Lista_SubcentrosCostosOpcExt_Perfil = datos;
        },
    }).fail(function (response) {
        DevExpress.ui.notify(response, 'error', 9000);
    });

    //Carga inicial General******************************************************************************************
    
    ///Perfil
    CargarListaLookup("/api/Perfiles/ConsultarNew?valida_permiso=false", "PermisosPerfil_Perfil", "", "IdPerfil", "Descripcion", 1);
    $("#PermisosPerfil_Perfil").dxLookup({
        label: "Perfil",
        placeholder: '',
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (e) {
            Datos_PermisosPerfil_Perfil = e.value;

            TeclaEnterPermisosPerfil(Datos_PermisosPerfil_Perfil)

            if (Datos_PermisosPerfil_Perfil == '' || Datos_PermisosPerfil_Perfil == null) {

                $('#contenedor_permisos_perfil').hide();
                $('#PermisosPerfil_Perfil').dxLookup({}).dxValidator({
                    validationGroup: ValidarGestionPermisosPerfil,
                    validationRules: [{
                        type: "required",
                        message: "Debe seleccionar un perfil."
                    }]
                });
            } else {
                $('#contenedor_permisos_perfil').show();
            }
        },
    }).dxValidator({
        validationGroup: ValidarGestionPermisosPerfil,
        validationRules: [{
            type: "required",
            message: "Debe seleccionar un perfil."
        }]
    });



    //ConsultarPermisos();
    //Consultar Permisos
    function ConsultarPermisos(Perfil) {
        if (Perfil) {
            SrvPermisosPerfil.Obtener(Perfil).then(function (Datos) {
                AlmacenPermisosPerfil = new DevExpress.data.ArrayStore({
                    key: "Codigo",
                    data: Datos
                });
                GenerarTreeList();
                GenerarOpcExtrasXPerfil(Datos_PermisosPerfil_Perfil, "grid_opc_extras_perfil", 1, Lista_TrxOpcExt_Perfil);
                GenerarOpcExtrasXPerfil(Datos_PermisosPerfil_Perfil, "grid_opc_extras_perfil_tipos_terceros", 2, Lista_TiposTercerosOpcExt_Perfil);
                GenerarOpcExtrasXPerfil(Datos_PermisosPerfil_Perfil, "grid_opc_extras_perfil_bodegas", 3, Lista_BodegasOpcExt_Perfil);
                GenerarOpcExtrasXPerfil(Datos_PermisosPerfil_Perfil, "grid_opc_extras_perfil_lineas", 5, Lista_LineasOpcExt_Perfil);
                GenerarOpcExtrasXPerfil(Datos_PermisosPerfil_Perfil, "grid_opc_extras_perfil_conceptos_pago", 6, Lista_ConceptosPagoOpcExt_Perfil);
                GenerarOpcExtrasXPerfil(Datos_PermisosPerfil_Perfil, "grid_opc_extras_perfil_sucursales", 12, Lista_SucursalesOpcExt_Perfil);
                GenerarOpcExtrasXPerfil(Datos_PermisosPerfil_Perfil, "grid_opc_extras_perfil_centro_costos", 13, Lista_CentroCostosOpcExt_Perfil);
                GenerarOpcExtrasXPerfil(Datos_PermisosPerfil_Perfil, "grid_opc_extras_perfil_subcentros_costos", 14, Lista_SubcentrosCostosOpcExt_Perfil);
            });
        } else {
            GenerarTreeList();
            GenerarOpcExtrasXPerfil("", "grid_opc_extras_perfil", 1, Lista_TrxOpcExt_Perfil);
            GenerarOpcExtrasXPerfil("", "grid_opc_extras_perfil_tipos_terceros", 2, Lista_TiposTercerosOpcExt_Perfil);
            GenerarOpcExtrasXPerfil("", "grid_opc_extras_perfil_bodegas", 3, Lista_BodegasOpcExt_Perfil);
            GenerarOpcExtrasXPerfil("", "grid_opc_extras_perfil_lineas", 5, Lista_LineasOpcExt_Perfil);
            GenerarOpcExtrasXPerfil("", "grid_opc_extras_perfil_conceptos_pago", 6, Lista_ConceptosPagoOpcExt_Perfil);
            GenerarOpcExtrasXPerfil("", "grid_opc_extras_perfil_sucursales", 12, Lista_SucursalesOpcExt_Perfil);
            GenerarOpcExtrasXPerfil("", "grid_opc_extras_perfil_centro_costos", 13, Lista_CentroCostosOpcExt_Perfil);
            GenerarOpcExtrasXPerfil("", "grid_opc_extras_perfil_subcentros_costos", 14, Lista_SubcentrosCostosOpcExt_Perfil);
        }
    }


    loadPanel = $(".loadpanel").dxLoadPanel({
        //shadingColor: "rgba(0,0,0,0.4)",
        position: { of: "#treeListOpcionesPermisosPerfil" },
        visible: false,
        message: (Datos_PermisosPerfil_Perfil == "") ? "Seleccione un Perfil" : "Actualizando Permisos ",
        showIndicator: true,
        showPane: false,
        shading: false,
        closeOnOutsideClick: false,
    }).dxLoadPanel("instance");

    //Construye el TreeList
    function GenerarTreeList() {

        $("#treeListOpcionesPermisosPerfil").dxTreeList({
            dataSource: {
                store: AlmacenPermisosPerfil,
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
    function GenerarOpcExtrasXPerfil(perfil, gridId, tipo, lista) {

        if (perfil == undefined || perfil == '') {
            $("#" + gridId).dxDataGrid({ disabled: true });
        } else {
            $("#" + gridId).dxDataGrid({ disabled: false });
        }

        $("#" + gridId).dxDataGrid({
            dataSource: DevExpress.data.AspNet.createStore({
                key: 'IdSeguridad',
                loadUrl: sessionStorage.getItem("RutaServicios") + '/api/OpcExtrasXPerfil/ConsultarNew',
                insertUrl: sessionStorage.getItem("RutaServicios") + 'api/OpcExtrasXPerfil/Insertar?perfil=' + perfil + '&tipo=' + tipo,
                updateUrl: sessionStorage.getItem("RutaServicios") + 'api/OpcExtrasXPerfil/ActualizarNew',
                deleteUrl: sessionStorage.getItem("RutaServicios") + 'api/OpcExtrasXPerfil/Eliminar',
                onBeforeSend: function (method, ajaxOptions) {

                    ajaxOptions.data.filter = "[['Perfil','" + perfil + "'],['IntTipo','" + tipo + "']]"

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
                        caption: 'Perfil',
                        dataField: 'Perfil',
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

            AlmacenPermisosPerfil.push([{
                type: "update",
                key: Objeto_actualizado.Codigo,
                data: Objeto_actualizado
            }]);
            AlmacenPermisosPerfilActualizados.push([{ type: "remove", key: Objeto_actualizado.Codigo }]);
            AlmacenPermisosPerfilActualizados.push([{ type: "insert", data: Objeto_actualizado }]);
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
        AlmacenPermisosPerfil.load().done(function (result) {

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
                    AlmacenPermisosPerfil.push([{
                        type: "update",
                        key: Objeto_actualizado.Codigo,
                        data: Objeto_actualizado
                    }]);

                    AlmacenPermisosPerfilActualizados.push([{ type: "remove", key: Objeto_actualizado.Codigo }]);
                    AlmacenPermisosPerfilActualizados.push([{ type: "insert", data: Objeto_actualizado }]);
                    MarcarOpcionesEnCascadaHijos(Objeto_actualizado.Codigo, valor, accion);
                });
            });
        });

    }

    //Marcar Permisos en cascada
    function MarcarOpcionesEnCascadaPadres(opcion, valor, accion) {
        //*********************************************

        AlmacenPermisosPerfil.load().done(function (result) {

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
                    AlmacenPermisosPerfil.push([{
                        type: "update",
                        key: Objeto_actualizado.Codigo,
                        data: Objeto_actualizado
                    }]);

                    AlmacenPermisosPerfilActualizados.push([{ type: "remove", key: Objeto_actualizado.Codigo }]);
                    AlmacenPermisosPerfilActualizados.push([{ type: "insert", data: Objeto_actualizado }]);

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

        AlmacenPermisosPerfil.load().done(function (result) {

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



                    AlmacenPermisosPerfil.load().done(function (result) {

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
                                AlmacenPermisosPerfil.push([{
                                    type: "update",
                                    key: Objeto_actualizado.Codigo,
                                    data: Objeto_actualizado
                                }]);

                                AlmacenPermisosPerfilActualizados.push([{ type: "remove", key: Objeto_actualizado.Codigo }]);
                                AlmacenPermisosPerfilActualizados.push([{ type: "insert", data: Objeto_actualizado }]);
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

    function TeclaEnterPermisosPerfil(Perfil) {
        AlmacenPermisosPerfilActualizados.clear();
        PermisosPerfil = [];
        OpcionesPerfil = [];
        ValidacionHP = false;

        PermisosPerfil_Storage = [];
        AlmacenPermisosPerfil = new DevExpress.data.ArrayStore({
            key: "Codigo",
            data: PermisosPerfil_Storage
        });

        ConsultarPermisos(Perfil);
    }


    //Botoón guardar
    $("#BtnGuardarPermisosPerfil").dxButton({
        tabIndex: 1,
        text: "Guardar",
        type: "success",
        validationGroup: ValidarGestionPermisosPerfil,
        onClick: function (e) {
            var result = e.validationGroup.validate();
            if (result.isValid) {

                AlmacenPermisosPerfilActualizados.load().done(function (resultado) {

                    resultado.forEach(function callback(Opcion) {
                        var ObjOpcion = ({
                            Aplicacion: Opcion.Aplicacion,
                            Opcion: Opcion.Codigo,
                            Perfil: Datos_PermisosPerfil_Perfil,
                            Activado: Opcion.Activado,
                            Editar: Opcion.Editar,
                            Ingresar: Opcion.Ingresar,
                            Eliminar: Opcion.Eliminar,
                            Anular: Opcion.Anular,
                            Imprimir: Opcion.Imprimir,
                            Gestion: Opcion.Gestion,
                            Servicios: Opcion.Servicios,
                        });

                        OpcionesPerfil.push(ObjOpcion);
                    });

                    SrvPermisosPerfil.GestionarOpciones(Datos_PermisosPerfil_Perfil, OpcionesPerfil).then(function (Datos) {

                        LoadSwalBasic('success', 'Notificación', 'Permisos almacenados correctamente.', 'btn btn-success', 'Aceptar');
                        AlmacenPermisosPerfilActualizados.clear();
                        PermisosPerfil = [];
                        OpcionesPerfil = [];
                        ValidacionHP = false;

                        //PermisosPerfil_Storage = [];
                        //AlmacenPermisosPerfil = new DevExpress.data.ArrayStore({
                        //    key: "Codigo",
                        //    data: PermisosPerfil_Storage
                        //});
                    });
                });
            }
        },

    });

});
