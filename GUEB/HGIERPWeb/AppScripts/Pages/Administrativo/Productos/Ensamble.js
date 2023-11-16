
//DevExpress.localization.locale(navigator.language);

var Ensamble = [];
var Agregar = false;
var Editar = false;
var Eliminar = false;
var CodigoEnsambleGlobal;

var ensamble_idControlProducto = "";
var Ensamble_Indice = 100;
var consecutivoProducto = 0;
var filtro_sec = ""

app.controller('ConsultaEnsambleController', function ConsultaEnsambleController($scope, $rootScope, $location, SrvEnsamble) {



    // Cargar lista locales
    var listaLookupProductos = CargarListaLookup("/api/Productos/Obtener?valida_permiso=false", "Filtro_Ensamble_ProdPpal", "Productos", "StrIdProducto", "StrDescripcion", 1);
    var listaEnsambleProdPpal = $("#Filtro_Ensamble_ProdPpal").dxLookup({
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

    $("#Filtro_Ensamble_ProdPpal").dxLookup("instance").focus();

    //Consultar Ensamble
    $rootScope.consultarEnsamble = function (parametro_filtro) {

        Agregar = true;//data.Ingresar;
        Editar = true;//data.Editar;
        Eliminar = true;// data.Eliminar;

        if (parametro_filtro == undefined || parametro_filtro == '') {
            $("#gridEnsamble").dxDataGrid({ disabled: true });
        } else {
            $("#gridEnsamble").dxDataGrid({ disabled: false });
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
                    console.log("filtro sec: " + filtro_sec)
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
            onRowInserting: function (e) {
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
                        dataSource: DevExpress.data.AspNet.createStore({
                            key: 'StrIdProducto',
                            loadUrl: `${sessionStorage.getItem("RutaServicios")}api/Productos/Obtener`,
                            onBeforeSend(method, ajaxOptions) {
                                ajaxOptions.headers = {
                                    'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                                };
                            },
                        }),
                        valueExpr: 'StrIdProducto',
                        displayExpr: 'StrDescripcion',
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
                        dataSource: DevExpress.data.AspNet.createStore({
                            key: 'StrUnidad',

                            loadUrl: sessionStorage.getItem("RutaServicios") + '/api/Presentacion/ConsultarNew',

                            onBeforeSend(method, ajaxOptions) {
                                if (filtro_sec != null && filtro_sec != "" && filtro_sec != undefined) {
                                    ajaxOptions.data.filter = "['StrProducto','" + filtro_sec + "']"
                                }

                                ajaxOptions.headers = {
                                    'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                                };
                            },
                        }),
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
                        dataSource: DevExpress.data.AspNet.createStore({
                            key: 'IntIdBodega',
                            loadUrl: sessionStorage.getItem("RutaServicios") + '/api/Bodegas/ObtenerListaNew',

                            onBeforeSend(method, ajaxOptions) {

                                ajaxOptions.headers = {
                                    'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                                };
                            },
                        }),
                        valueExpr: 'IntIdBodega',
                        displayExpr: 'StrBodega',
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

});
