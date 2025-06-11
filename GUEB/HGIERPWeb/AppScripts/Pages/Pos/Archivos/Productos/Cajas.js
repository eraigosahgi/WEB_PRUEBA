
//DevExpress.localization.locale(navigator.language);

var Cajas = [];
var Agregar = false;
var Editar = false;
var Eliminar = false;
var CodigoCajasGlobal;
//MODIFICAR CODIGO DE PERMISO SEGUN EL CASO
var codpermiso_Cajas = "2640117";

Cajas_Storage = [];
AlmacenCajas = new DevExpress.data.ArrayStore({
    key: "StrIdCaja",
    data: Cajas_Storage
});

app.controller('ConsultaCajasController', function ConsultaCajasController($scope, $rootScope, $location, SrvCajas) {

    Maestro_Cajas_Obtener();

    function Maestro_Cajas_Obtener() {

        $("#gridCajas").dxDataGrid({});
        Cajas_Storage = [];
        AlmacenCajas = new DevExpress.data.ArrayStore({
            key: "StrIdCaja",
            data: Cajas_Storage,
            onPush: function (changes) {
                $("#gridCajas").dxDataGrid("instance").refresh();
            },
        });
        SrvCajas.Obtener().then(function (response) {
            $rootScope.consultarCajas(response);
        });
    }

    $scope.CodigoCajas;
    //Consultar Cajas
    $rootScope.consultarCajas = function (data) {

        Agregar = data.Ingresar;
        Editar = data.Editar;
        Eliminar = data.Eliminar;

        data = data.Datos;
        Cajas = data;
        $rootScope.cargarCajas(Cajas);
        $("#gridCajas").dxDataGrid({
            dataSource: {
                store: AlmacenCajas,
                reshapeOnPush: true,
                pushAggregationTimeout: 100,
            },
            "export": {
                enabled: true,
                fileName: "Cajas",
                id: "BtnExportar",
                allowExportSelectedData: false, texts: { exportAll: "Exportar a Excel" }
            },
            rowAlternationEnabled: true,
            showRowLines: true,
            showColumnLines: true,
            showBorders: true,
            focusedRowEnabled: true,
            key: ["StrIdCaja"],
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
            onCellPrepared: function (options) {
                var fieldData = options.value,
                    fieldHtml = "";
                try {

                    if (options.column.dataField == "IntValorTope" || options.column.dataField == "IntTopeRetiro") {
                        if (fieldData != undefined) {
                            var resultado = FormatoHgi.monto(fieldData, ptro_gen_valor_decimales);
                            options.cellElement.html(resultado);
                        }
                    }
                } catch (err) {
                }

            },
            onToolbarPreparing: function (e) {
                var dataGrid = e.component;

                e.toolbarOptions.items.unshift({
                    location: "after",
                    widget: "dxButton",
                    options: {
                        icon: "refresh", elementAttr: { title: "Actualizar" },
                        onClick: function () {
                            Maestro_Cajas_Obtener();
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
				            CajasIrAGestion();
				            $rootScope.nuevaCajas();
				        }
				    }
				})
            },
            onFocusedRowChanged: function (e) {
                try {
                    CodigoCajasGlobal = e.row.key;
                } catch (e) {
                    $("#gridCajas").dxDataGrid("instance").refresh();
                }
            },
            columns: [
			    {
			        caption: "Gestión",
			        width: 100,
			        showInColumnChooser: false,
			        allowExporting: false,
			        cellTemplate: function (container, options) {

			            Editar = (Editar == true || Editar == "inline-block") ? "inline-block" : "none";
			            Eliminar = (Eliminar == true || Eliminar == "inline-block") ? "inline-block" : "none";

			            $("<div style='display: flex; justify-content: space-around; flex-wrap: nowrap;'>")
                        .append(
                        $("<a style='scale: 1.2; text-decoration: none; margin-right:10px; display:inline-block' title='Ver' class='dx-link dx-link-edit dx-icon-info dx-ver-gestion'></a>&nbsp;&nbsp; ").dxButton({
                            elementAttr: { title: "Ver" },
                            onClick: function () {
                                CajasIrAGestion();
                                $rootScope.editarCajas(options.data, true);
                            }
                        }).removeClass("dx-button dx-button-normal dx-widget")
                        )
						.append(
                                $("<a style='scale: 1.2; text-decoration: none; margin-right:10px; display:" + Editar + " ' title='Editar' class='dx-link dx-link-edit dx-icon-edit' ></a>&nbsp;&nbsp; ").dxButton({
                                    elementAttr: { title: "Editar" },
							    onClick: function () {
							        CajasIrAGestion();
							        $rootScope.editarCajas(options.data);
							    }
							}).removeClass("dx-button dx-button-normal dx-widget")
					    )
					    .append(
                                $("<a style='scale: 1.2; text-decoration: none; display:" + Eliminar + "' class='dx-link dx-link-delete dx-icon-trash dx-eliminar-gestion'></a>&nbsp;&nbsp;").dxButton({
							        elementAttr: { title: "Eliminar" },
							        onClick: function () {
							            //Eliminar
							            LoadSwalConfirm('error', 'Proceso', '¿Desea eliminar el registro ' + options.data.StrIdCaja + '?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.EliminarCajas, options.data.StrIdCaja);
							        }
							    }).removeClass("dx-button dx-button-normal dx-widget")
					    )
						    .append($(""))
						    .appendTo(container);
			        }
			    },
				{
				    caption: 'Caja',
				    dataField: 'StrIdCaja',
				    dataType: 'string'
				},
                {
                    caption: 'Descripción',
                    dataField: 'StrDescripcion',
                    dataType: 'string'
                },
                {
                    caption: 'Activa',
                    dataField: 'IntActiva',
                    dataType: 'boolean'
                },
                {
                    caption: 'Estado',
                    dataField: 'IntEstado',
                    dataType: 'boolean'
                },
                {
                    caption: 'ActivaTope',
                    dataField: 'IntActivaTope',
                    dataType: 'boolean',
                    visible: false
                },
                {
                    caption: 'Tope Venta',
                    dataField: 'IntValorTope',
                    dataType: 'number'
                },
                {
                    caption: 'Tope Retiro',
                    dataField: 'IntTopeRetiro',
                    dataType: 'number'
                },
                {
                    caption: 'Base',
                    dataField: 'IntBase',
                    dataType: 'number',
                    showInColumnChooser: false,
                    visible: false
                },
                {
                    caption: 'Ventas',
                    dataField: 'IntVentas',
                    dataType: 'number',
                    showInColumnChooser: false,
                    visible: false
                },
                {
                    caption: 'Recaudos',
                    dataField: 'IntRecaudos',
                    dataType: 'number',
                    showInColumnChooser: false,
                    visible: false
                },
                {
                    caption: 'Retiros',
                    dataField: 'IntRetiros',
                    dataType: 'number',
                    showInColumnChooser: false,
                    visible: false
                },
                {
                    caption: 'Saldo',
                    dataField: 'IntSaldo',
                    dataType: 'number',
                    showInColumnChooser: false,
                    visible: false
                },
                {
                    caption: 'FechaA',
                    dataField: 'DatFechaA',
                    dataType: 'date',
                    showInColumnChooser: false,
                    visible: false
                },
                {
                    caption: 'IdUsuarioA',
                    dataField: 'StrIdUsuarioA',
                    dataType: 'String',
                    showInColumnChooser: false,
                    visible: false
                },
                {
                    caption: 'FechaC',
                    dataField: 'DatFechaC',
                    dataType: 'date',
                    showInColumnChooser: false,
                    visible: false
                },
                {
                    caption: 'IdUsuarioC',
                    dataField: 'StrIdUsuarioC',
                    dataType: 'string',
                    showInColumnChooser: false,
                    visible: false
                },
                {
                    caption: 'Estado2',
                    dataField: 'IntEstado2',
                    dataType: 'boolean',
                    showInColumnChooser: false,
                    visible: false
                },
                {
                    caption: 'IdUsuarioO',
                    dataField: 'StrIdUsuarioO',
                    dataType: 'string',
                    showInColumnChooser: false,
                    visible: false
                },
                {
                    caption: 'Turno',
                    dataField: 'Intturno',
                    dataType: 'number',
                    visible: false
                },
                {
                    caption: 'FechaO',
                    dataField: 'DatFechaO',
                    dataType: 'date',
                    showInColumnChooser: false,
                    visible: false
                },
                {
                    caption: 'Permite Cierre Saldo',
                    dataField: 'IntPermiteCierreSaldo',
                    dataType: 'boolean',
                },
            ]
        });
    }

    //Eliminar Cajas
    $rootScope.EliminarCajas = function (Cajas) {
        SrvCajas.Eliminar(Cajas).then(function (data) {
            AlmacenCajas.push([{
                type: "remove",
                key: Cajas
            }]);

            DevExpress.ui.notify("Registro eliminado con éxito", 'success', 3000);
        });
    }

    // Botón actualizar
    $("#BtnActualizarCajas").dxButton({
        icon: "refresh", elementAttr: { title: "Actualizar" },
        onClick: function (e) {
            Maestro_Cajas_Obtener();
        }
    });

    //Carga los Datos al array
    $rootScope.cargarCajas = function (data) {
        if (data != "") {
            data.forEach(function (d) {
                Cajas_Storage = d;
                AlmacenCajas.push([{ type: "insert", data: Cajas_Storage }]);
            });
        }
        //$("#gridCajas").dxDataGrid("instance").refresh();
    }
});

//Controlador de gestión de la Cajas
app.controller('GestionCajasController', function GestionCajasController($scope, $rootScope, $location, SrvComboTabla, SrvListaGenerica, SrvCajas) {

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
    function consultarUsuariosCajas(parametro_filtro, solo_ver) {

        //Grid usuarios caja
        $("#gridUsuariosCaja").dxDataGrid({
            dataSource: DevExpress.data.AspNet.createStore({
                key: 'IdSeguridad',
                loadUrl: sessionStorage.getItem("RutaServicios") + 'api/UsuariosCaja/ConsultarNew',
                insertUrl: sessionStorage.getItem("RutaServicios") + 'api/UsuariosCaja/Insertar?param_filtro=' + parametro_filtro,
                updateUrl: sessionStorage.getItem("RutaServicios") + 'api/UsuariosCaja/ActualizarNew',
                deleteUrl: sessionStorage.getItem("RutaServicios") + 'api/UsuariosCaja/Eliminar',
                onBeforeSend: function (method, ajaxOptions) {

                    ajaxOptions.data.filter = "['StrIdCaja','" + parametro_filtro + "']"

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
                allowUpdating: !solo_ver,
                allowAdding: !solo_ver,
                allowDeleting: !solo_ver,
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
    function consultarVendedoresCajas(parametro_filtro2, solo_ver) {

        //Grid vendedores caja
        $("#gridVendedoresCaja").dxDataGrid({
            dataSource: DevExpress.data.AspNet.createStore({
                key: 'IdSeguridad',
                loadUrl: sessionStorage.getItem("RutaServicios") + 'api/VendedoresCaja/ConsultarNew',
                insertUrl: sessionStorage.getItem("RutaServicios") + 'api/VendedoresCaja/Insertar?param_filtro=' + parametro_filtro2,
                updateUrl: sessionStorage.getItem("RutaServicios") + 'api/VendedoresCaja/ActualizarNew',
                deleteUrl: sessionStorage.getItem("RutaServicios") + 'api/VendedoresCaja/Eliminar',
                onBeforeSend: function (method, ajaxOptions) {

                    ajaxOptions.data.filter = "['StrIdCaja','" + parametro_filtro2 + "']"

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
                allowUpdating: !solo_ver,
                allowAdding: !solo_ver,
                allowDeleting: !solo_ver,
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
        label: "Código",
        tabIndex: codpermiso_Cajas + '0',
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
        label: "Descripción",
        tabIndex: codpermiso_Cajas + '1',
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
                        message: 'Descripción requerido(a)'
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
            message: 'Descripción requerido(a)'
        },
        {
            type: "stringLength",
            max: 50,
            min: 1,
            message: "Descripción permite máximo 50 caracteres."
        }
        ]
    });

    $('#txtCajas_IntTopeRetiro').dxNumberBox({
        label: "Tope Retiro",
        tabIndex: codpermiso_Cajas + '2',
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
        label: "Tope Venta",
        tabIndex: codpermiso_Cajas + '3',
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

        $('#txtCajas_IntActiva').dxCheckBox({
        text: "Activa",
        tabIndex: codpermiso_Cajas + '4',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Cajas_IntActiva = data.value;
        },
    });

    $('#txtCajas_IntPermiteCierreSaldo').dxCheckBox({
        text: "Permite cierre con saldo",
        tabIndex: codpermiso_Cajas + '5',
        accessKey: 'Cajas_IntPermiteCierreSaldo',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Cajas_IntPermiteCierreSaldo = data.value;
        },
    });

    $('#txtCajas_IntEstado').dxSwitch({
        label: "Estado",
        text: "estado",
        width: "100%",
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
        label: "Placa Caja",
        tabIndex: codpermiso_Cajas + '6',
        accessKey: 'txtCajas_StrPlacaCaja',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Cajas_StrPlacaCaja = data.value;

            // Validar campo vacío
            if (Datos_Cajas_StrPlacaCaja == '' || Datos_Cajas_StrPlacaCaja == null || Datos_Cajas_StrPlacaCaja.length > 50) {
                $('#txtCajas_StrPlacaCaja').dxTextBox({}).dxValidator({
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
        label: "Ubicación",
        tabIndex: codpermiso_Cajas + '7',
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
        label: "Tipo de Caja",
        tabIndex: codpermiso_Cajas + '8',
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
        tabIndex: codpermiso_Cajas + '9',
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
            CajasIrAConsulta();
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
                StrIdCaja: Datos_Cajas_StrIdCaja,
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

            var existe_caja = MaestroExiste_v2(AlmacenCajas, 'StrIdCaja', Datos_Cajas_StrIdCaja, 'Cajas');

            if (!existe_caja) {
                SrvCajas.Guardar(ObjCajas).then(function (data) {
                    data = data.Datos;
                    var NuevaCajas = [{
                        StrIdCaja: data.StrIdCaja,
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

                    CodigoCajasGlobal = data.StrIdCaja;
                    $rootScope.cargarCajas(NuevaCajas);
                    FocoRegistro(data.StrIdCaja);
                    //$("#gridCajas").dxDataGrid("instance").refresh();
                    //$("#gridCajas").dxDataGrid("instance").focus();

                    DevExpress.ui.notify("Registro almacenado con éxito", 'success', 3000);

                    if ($rootScope.Edicion >= 1) {
                        $rootScope.editarCajas(data);
                    } else {
                        CajasIrAConsulta();
                    }
                },
            function (response) {
                $('#Cajas_StrIdCaja').focus();
            });
            }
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
                StrIdCaja: Datos_Cajas_StrIdCaja,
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

            SrvCajas.Editar(ObjCajas, CodigoCajasGlobal).then(function (data) {
                data = data.Datos;
                var CajasActualizada = {
                    StrIdCaja: data.StrIdCaja,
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
                AlmacenCajas.push([{
                    type: "update",
                    key: CodigoCajasGlobal,
                    data: CajasActualizada
                }]);

                CodigoCajasGlobal = data.StrIdCaja;
                limpiarCajas();
                FocoRegistro(data.StrIdCaja);
                //$("#gridCajas").dxDataGrid("instance").refresh();
                //$("#gridCajas").dxDataGrid("instance").focus();
                DevExpress.ui.notify("Registro actualizado con éxito", 'success', 3000);

                CajasIrAConsulta();
            }, function (response) {
                $('#Cajas_StrIdCaja').focus();
            });
        }
    }

    function FocoRegistro(registro) {
        setTimeout(function () {
            $("#gridCajas").dxDataGrid({ focusedRowKey: registro });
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
    $rootScope.editarCajas = function (data, solo_ver) {
        //Se agrega este proceso para validar si el usuario le dio ver o editar
        if (solo_ver == undefined) {
            solo_ver = false;
        }

        CodigoCajasGlobal = data.StrIdCaja;
        Set_Cajas_StrIdCaja(data.StrIdCaja, true);
        Set_Cajas_StrDescripcion(data.StrDescripcion, solo_ver);
        Set_Cajas_IntActiva(data.IntActiva, solo_ver);
        Set_Cajas_IntEstado(data.IntEstado, solo_ver);
        Set_Cajas_IntActivaTope(data.IntActivaTope, true);
        Set_Cajas_IntValorTope(data.IntValorTope, solo_ver);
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
        Set_Cajas_IntPermiteCierreSaldo(data.IntPermiteCierreSaldo, solo_ver);
        Set_Cajas_IntTopeRetiro(data.IntTopeRetiro, solo_ver);
        Set_Cajas_StrPlacaCaja(data.StrPlacaCaja, solo_ver);
        Set_Cajas_StrUbicacionCaja(data.StrUbicacionCaja, solo_ver);
        Set_Cajas_StrTipoCaja(data.StrTipoCaja, solo_ver);

        Proceso = "Editar";

        $('input[accesskey="Cajas_StrDescripcion"]').attr('id', 'Cajas_StrDescripcion');
        setTimeout(function () {
            $('#Cajas_StrDescripcion').focus();
        }, 300);

        consultarUsuariosCajas(data.StrIdCaja, solo_ver);
        consultarVendedoresCajas(data.StrIdCaja, solo_ver);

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

        $("#BtnGuardarCajas").dxButton({
            visible: !solo_ver//Se agrega este proceso para validar si el usuario le dio ver o editar
        });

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

        $("#BtnGuardarCajas").dxButton({
            visible: true//Se agrega este proceso para validar si el usuario le dio ver o editar
        });
    }

    document.addEventListener('keyup', function (evt) {
        //Validamos tecla F2 para actualizar
        if (evt.key == 'F2' && Editar == "visibility") {
            //Validamos si la clave primaria del maestro esta llena
            if (CodigoCajasGlobal != undefined && CodigoCajasGlobal != "") {
                AlmacenCajas.byKey(CodigoCajasGlobal).done(function (data) {
                    CajasIrAGestion();
                    $rootScope.editarCajas(data);
                }).fail(function (error) {
                    console.log(error);
                });
            }
        }
    });
});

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

// Mostrar lista de Cajas
function CajasIrAConsulta() {
    $("#PnlGridCajas").show();
    $("#PnlGestionCajas").hide();
}

// Mostrar formulario de gestión de Cajas
function CajasIrAGestion() {
    $("#PnlGridCajas").hide();
    $("#PnlGestionCajas").show();
}

