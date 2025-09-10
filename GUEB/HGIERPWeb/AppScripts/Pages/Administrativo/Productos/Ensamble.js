
//DevExpress.localization.locale(navigator.language);

var Ensamble = [];
var Agregar = false;
var Editar = false;
var Eliminar = false;
var CodigoEnsambleGlobal;

var ensamble_idControlProducto = "";
var Ensamble_Indice = 100;
var consecutivoProducto = 0;
var filtro_sec = "";

app.controller('ConsultaEnsambleController', function ConsultaEnsambleController($scope, $rootScope, $location, SrvEnsamble) {

    SrvEnsamble.ObtenerPermisos().then(function (permisos) {
        Permisos_Usuario = permisos[0];

        if (Permisos_Usuario.Activado) {
            // Cargar lista producto ppal
            var listaLookupProductos = CargarListaLookup("/api/Productos/Obtener?valida_permiso=false", "Filtro_Ensamble_ProdPpal", "Productos", "StrIdProducto", "StrDescripcion", 1);
            var listaEnsambleProdPpal = $("#Filtro_Ensamble_ProdPpal").dxLookup({
                label: "Producto",
                dropDownOptions: {
                    hideOnOutsideClick: true,
                    showTitle: true,
                },
                onValueChanged: function (e) {

                    filtro_sec = "";

                    txt_hgi_Producto_Ppal = e.value;

                    $rootScope.consultarEnsamble(txt_hgi_Producto_Ppal);

                    if (txt_hgi_Producto_Ppal == undefined || txt_hgi_Producto_Ppal == '') {
                        $rootScope.consultarEnsamble("");
                    } else {
                        $rootScope.consultarEnsamble(txt_hgi_Producto_Ppal);
                    }
                },
            });


            // Cargar lista copiar
            var listaLookupProductosCopiar = CargarListaLookup("/api/Productos/Obtener?valida_permiso=false", "Prod_Ensamble_Copiar", "Productos", "StrIdProducto", "StrDescripcion", 1);
            var listaCopiarProd = $("#Prod_Ensamble_Copiar").dxLookup({
                label: "Producto",
                dropDownOptions: {
                    hideOnOutsideClick: true,
                    showTitle: true,
                },
                onValueChanged: function (e) {
                    filtro_sec = "";
                    txt_hgi_Producto_Copiar = e.value;
                },
            });

            $("#Filtro_Ensamble_ProdPpal").dxLookup("instance").focus();

            const popup = $('#popup_ensamble').dxPopup({
                width: 450,
                height: 150,
                container: '.content-wrapper',
                showTitle: true,
                title: 'Cargar Producto',
                visible: false,
                dragEnabled: false,
                hideOnOutsideClick: true,
                showCloseButton: false,
                position: {
                    of: window,            
                    my: "center top",      
                    at: "center top",     
                    offset: "0 150"         
                },
                toolbarItems: [{
                    widget: 'dxButton',
                    toolbar: 'bottom',
                    location: 'before',
                    options: {
                        text: 'Aceptar',
                        onClick() {
                            SrvEnsamble.ObtenerCopiar(txt_hgi_Producto_Copiar, txt_hgi_Producto_Ppal).then(function (datos) {
                                $("#gridEnsamble").dxDataGrid("instance").refresh();
                            });
                            popup.hide();
                        },
                    },
                }, {
                    widget: 'dxButton',
                    toolbar: 'bottom',
                    location: 'after',
                    options: {
                        text: 'Cancelar',
                        onClick() {
                            popup.hide();
                        },
                    },
                }],
            }).dxPopup('instance');

            //Boton Copiar
            $("#ButtonOptionsCopiar").dxButton({
                text: 'Copiar',
                type: 'default',
                tabIndex: -1,
                onClick: function () {
                    $("#Prod_Ensamble_Copiar").dxLookup({ value: null })
                    popup.show();
                }
            });

            //Consultar Ensamble
            $rootScope.consultarEnsamble = function (parametro_filtro) {

                Agregar = Permisos_Usuario.Ingresar;
                Editar = Permisos_Usuario.Editar;
                Eliminar = Permisos_Usuario.Eliminar;

                if (parametro_filtro == undefined || parametro_filtro == '') {
                    $("#gridEnsamble").dxDataGrid({ disabled: true });
                    $("#ButtonOptionsCopiar").dxButton({ disabled: true });
                } else {
                    $("#gridEnsamble").dxDataGrid({ disabled: false });
                    $("#ButtonOptionsCopiar").dxButton({ disabled: false });
                }

                $("#gridEnsamble").dxDataGrid({
                    dataSource: DevExpress.data.AspNet.createStore({
                        key: 'IdSeguridad',
                        loadUrl: sessionStorage.getItem("RutaServicios") + '/api/Ensamble/ConsultarNew',
                        insertUrl: sessionStorage.getItem("RutaServicios") + 'api/Ensamble/Insertar?param_filtro=' + parametro_filtro,
                        updateUrl: sessionStorage.getItem("RutaServicios") + 'api/Ensamble/ActualizarNew',
                        deleteUrl: sessionStorage.getItem("RutaServicios") + 'api/Ensamble/Eliminar',
                        onBeforeSend: function (method, ajaxOptions) {

                            ajaxOptions.data.filter = "['StrProductoPPal','" + parametro_filtro + "']"

                            ajaxOptions.data.sort = "[{ 'selector': 'intId', 'desc': false }]";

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
                    remoteOperations: true,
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

                    onEditorPreparing: function (e) {
                        if (e.parentType === 'dataRow' && e.dataField === 'StrProductoSecundario') {
                            filtro_sec = e.row.data.StrProductoSecundario
                        }

                        if (e.parentType === "dataRow" && e.dataField === "StrUnidad") {
                            const hasProduct = !!e.row?.data?.StrProductoSecundario;

                            e.editorOptions.disabled = !hasProduct;
                            e.editorOptions.placeholder = hasProduct
                                ? "Seleccione la unidad"
                                : "Seleccione primero un producto";

                            e.editorOptions.onFocusIn = () => {
                                if (!hasProduct) e.component.blur();
                            };
                        }
                    },

                    onCellPrepared: function (options) {
                        var fieldData = options.value,
                            fieldHtml = "";
                        try {

                            if (options.column.dataField == "IntCantidad") {
                                if (fieldData != undefined) {
                                    var resultado = FormatoHgi.monto(fieldData, ptro_gen_valor_decimales);
                                    options.cellElement.html(resultado);
                                }
                            }
                        } catch (err) {
                        }

                    },

                    // Insertar
                    onRowInserted: function (e) {
                        $("#gridEnsamble").dxDataGrid({ focusedRowKey: "" });
                        DevExpress.ui.notify("Registro guardado", 'success', 3000);
                    },

                    //Actualizar
                    onRowUpdated: function (e) {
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
                                    $("#gridEnsamble").dxDataGrid("instance").refresh();
                                }
                            }
                        })
                    },
                    columns: [
                        {
                            caption: 'IntEmpresa',
                            dataField: 'IntEmpresa',
                            visible: false
                        },
                        {
                            caption: 'StrProductoPPal',
                            dataField: 'StrProductoPPal',
                            visible: false
                        },
                        {
                            caption: 'Producto E',
                            dataField: 'StrProductoSecundario',
                            setCellValue(rowData, value) {
                                rowData.StrProductoSecundario = value;
                                rowData.StrUnidad = null;
                            },
                            lookup: {
                                dataSource: {
                                    store: DevExpress.data.AspNet.createStore({
                                        key: "StrIdProducto",
                                        loadUrl: sessionStorage.getItem("RutaServicios") + 'api/Productos/Obtener?valida_permiso=false&todos=false',
                                        loadParams: { select: "[ 'StrIdProducto','StrDescripcion']" },
                                        onBeforeSend: function (method, ajaxOptions) {
                                            ajaxOptions.headers = {
                                                "Authorization": "Bearer " + sessionStorage.getItem("Token")
                                            };
                                        },
                                    }),
                                    paginate: true,
                                    pageSize: 20
                                },
                                dropDownOptions: {
                                    hideOnOutsideClick: true,
                                    showTitle: true,
                                },
                                valueExpr: 'StrIdProducto',
                                displayExpr: function (item) {
                                    return item.StrIdProducto + ' - ' + item.StrDescripcion;
                                },
                                searchExpr: ['StrIdProducto', 'StrDescripcion']
                            },
                            validationRules: [{
                                type: 'required',
                                message: 'Este campo es requerido',
                            }],

                        },
                        {
                            caption: 'Unidad',
                            dataField: 'StrUnidad',
                            lookup: {
                                dataSource: {
                                    store: DevExpress.data.AspNet.createStore({
                                        key: "StrUnidad",
                                        loadUrl: sessionStorage.getItem("RutaServicios") + '/api/Presentacion/ConsultarNew',
                                        loadParams: { select: "['StrUnidad']" },
                                        onBeforeSend: function (method, ajaxOptions) {
                                            if (filtro_sec != null && filtro_sec != "" && filtro_sec != undefined) {
                                                ajaxOptions.data.filter = "['StrProducto','" + filtro_sec + "']"
                                            }
                                            ajaxOptions.headers = {
                                                "Authorization": "Bearer " + sessionStorage.getItem("Token")
                                            };
                                        },
                                    }),
                                    paginate: true,
                                    pageSize: 20
                                },
                                dropDownOptions: {
                                    hideOnOutsideClick: true,
                                    showTitle: true,
                                },
                                valueExpr: 'StrUnidad',
                                displayExpr: 'StrUnidad',
                                searchExpr: ['StrUnidad']
                            },
                            validationRules: [{
                                type: 'required',
                                message: 'Este campo es requerido',
                            },
                            {
                                type: "stringLength",
                                max: 6,
                                min: 1,
                                message: "La unidad no puede tener mas de 6 caracteres"
                            }],
                        },
                        {
                            caption: 'Tipo',
                            dataField: 'IntTipo',
                            validationRules: [{
                                type: 'required',
                                message: 'Este campo es requerido',
                            }],
                        },
                        {
                            caption: 'Orden',
                            dataField: 'IntOrden',
                            validationRules: [{
                                type: 'required',
                                message: 'Este campo es requerido',
                            }],
                        },
                        {
                            caption: 'Cantidad',
                            dataField: 'IntCantidad',
                            validationRules: [{
                                type: 'required',
                                message: 'Este campo es requerido',
                            }],
                        },
                        {
                            caption: 'Detalle',
                            dataField: 'StrDetalle',
                            validationRules: [
                                {
                                    type: "stringLength",
                                    max: 50,
                                    min: 0,
                                    message: "El detalle no puede tener mas de 50 caracteres"
                                }],
                        },
                        {
                            caption: 'Bodega',
                            dataField: 'StrBodega',
                            lookup: {
                                dataSource: {
                                    store: DevExpress.data.AspNet.createStore({
                                        key: "IntIdBodega",
                                        loadUrl: sessionStorage.getItem("RutaServicios") + '/api/Bodegas/ObtenerListaNew',
                                        loadParams: { select: "['IntIdBodega','StrBodega']" },
                                        onBeforeSend: function (method, ajaxOptions) {
                                            ajaxOptions.headers = {
                                                "Authorization": "Bearer " + sessionStorage.getItem("Token")
                                            };
                                        },
                                    }),
                                    paginate: true,
                                    pageSize: 20
                                },
                                dropDownOptions: {
                                    hideOnOutsideClick: true,
                                    showTitle: true,
                                },
                                valueExpr: 'IntIdBodega',
                                displayExpr: function (item) {
                                    return item.IntIdBodega + ' - ' + item.StrBodega;
                                },
                                searchExpr: ['IntIdBodega', 'StrBodega']
                            },
                            validationRules: [{
                                type: 'required',
                                message: 'Este campo es requerido',
                            },
                            {
                                type: "stringLength",
                                max: 50,
                                min: 1,
                                message: "La bodega no puede tener mas de 50 caracteres"
                            }],
                        },
                        {
                            caption: 'IntId',
                            dataField: 'IntId',
                            visible: false
                        },

                    ]
                });
            }

            //carga la grid vacia y bloqueada para mostrar al usuario los datos del grid
            $rootScope.consultarEnsamble("");
        }
    });
});
