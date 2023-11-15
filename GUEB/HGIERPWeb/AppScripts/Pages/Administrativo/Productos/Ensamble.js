
//DevExpress.localization.locale(navigator.language);

var Ensamble = [];
var Agregar = false;
var Editar = false;
var Eliminar = false;
var CodigoEnsambleGlobal;

var ensamble_idControlProducto = "";
var Ensamble_Indice = 100;
var consecutivoProducto = 0;

//MODIFICAR CODIGO DE PERMISO SEGUN EL CASO
var codpermiso_Ensamble = "2310116";

Ensamble_Storage = [];
AlmacenEnsamble = new DevExpress.data.ArrayStore({
    key: "IdSeguridad",
    data: Ensamble_Storage
});
var llego_al_ultimo = false;
app.controller('ConsultaEnsambleController', function ConsultaEnsambleController($scope, $rootScope, $location, SrvEnsamble) {

    var txt_hgi_Empresa = JSON.parse(sessionStorage.getItem("DatosUsuario"))[0].IntEmpresaAd;

    // Cargar lista locales
    var listaLookupProductos = CargarListaLookup("/api/Productos/Obtener?valida_permiso=false", "Filtro_Ensamble_ProdPpal", "Productos", "StrIdProducto", "StrDescripcion", 1);
    var listaEnsambleProdPpal = $("#Filtro_Ensamble_ProdPpal").dxLookup({
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (e) {
            // A function that is executed after slecct is changed.
            txt_hgi_Producto_Ppal = e.value;
            var index = $("#Filtro_Ensamble_ProdPpal").dxLookup("instance").option().tabIndex;

            $rootScope.consultarEnsamble(txt_hgi_Producto_Ppal);

            if (txt_hgi_Producto_Ppal == undefined || txt_hgi_Producto_Ppal == '') {
                // Enfocar Local
                envia_foco_al_siguiente_campo(0);
                Maestro_Ensamble_Obtener("");
            } else {
                Maestro_Ensamble_Obtener(txt_hgi_Producto_Ppal);
            }

            // Enfocar siguiente campo			
            envia_foco_al_siguiente_campo(index);
        },
    });

    Maestro_Ensamble_Obtener("");

    function Maestro_Ensamble_Obtener(Producto) {

        if (Producto == undefined || Producto == '') {
            $("#gridEnsamble").dxDataGrid({ disabled: true });
        } else {
            $("#gridEnsamble").dxDataGrid({ disabled: false });
        }
        Ensamble_Storage = [];
        AlmacenEnsamble = new DevExpress.data.ArrayStore({
            key: "IdSeguridad",
            data: Ensamble_Storage,
            onPush: function (changes) {
                $("#gridEnsamble").dxDataGrid("instance").refresh();
            },
        });
        //SrvEnsamble.ObtenerXProducto(Producto, txt_hgi_Empresa).then(function (response) {
        //    $rootScope.consultarEnsamble(response);
        //});
    }



    $scope.CodigoEnsamble;
    //Consultar Ensamble
    $rootScope.consultarEnsamble = function (parametro_filtro) {

        Agregar = true;//data.Ingresar;
        Editar = true;//data.Editar;
        Eliminar = true;// data.Eliminar;

        //data = data.Datos;
        //Ensamble = data;
        //$rootScope.cargarEnsamble(Ensamble);

        //

        $("#gridEnsamble").dxDataGrid({
            dataSource: DevExpress.data.AspNet.createStore({
                key: 'IdSeguridad',
                loadUrl: sessionStorage.getItem("RutaServicios") + '/api/Ensamble/ConsultarNew',
                updateUrl: sessionStorage.getItem("RutaServicios") + 'Api/Ensamble/ActualizarNew',
                onBeforeSend: function (method, ajaxOptions) {

                    //ajaxOptions.data.filter = "[{'StrProductoPPal','=','" + parametro_filtro + "'},'and',{'IntEmpresa','=',1}]"
                    //ajaxOptions.data.filter = JSON.parse("[['StrProductoPPal','=','" + parametro_filtro + "'],'and',['IntEmpresa','=','3']]");

                    ajaxOptions.headers = {
                        'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                    };
                }
            }),
            //dataSource: {
            //    store: AlmacenEnsamble,
            //    reshapeOnPush: true,
            //    pushAggregationTimeout: 100,
            //},
            onFocusedCellChanging(e) {
                //  console.log('onFocusedCellChanging ', e);
                // e.isHighlighted = true;
            },
            onRowClick: function (e) {
                //console.log('onRowClick ', e);
                //if (e.rowType === "data") {
                //    e.component.editRow(e.rowIndex);
                //}
            },
            onFocusedRowChanging(e) {
                //  console.log("Prueba :", e);
                //$("#gridEnsamble").dxDataGrid("instance").saveEditData();

            },
            onKeyDown: function (e) {
                //batch
                //if (e.event.key == "Enter") {
                //    if (llego_al_ultimo) {
                //        console.log(llego_al_ultimo);
                //        $("#gridEnsamble").dxDataGrid("instance").saveEditData();
                //        setTimeout(function () {

                //            $("#gridEnsamble").dxDataGrid("instance").addRow();
                //        }, 100);
                //        llego_al_ultimo = false;
                //    }
                //}
                if (e.event.key == "Enter") {
                    if (llego_al_ultimo) {
                        console.log(llego_al_ultimo);
                        $("#gridEnsamble").dxDataGrid("instance").saveEditData();
                        setTimeout(function () {

                            $("#gridEnsamble").dxDataGrid("instance").addRow();
                        }, 100);
                        llego_al_ultimo = false;
                    }
                }
            },
            keyboardNavigation: {
                enterKeyAction: 'startEdit',
                enterKeyDirection: 'row',
                editOnKeyPress: true,
            },
            editing: {
                mode: "batch",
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
            onFocusedCellChanging(e) {

                e.isHighlighted = true;
                //var columnas = $("#gridEnsamble").dxDataGrid("instance").getVisibleColumns();
                //var filas = $("#gridEnsamble").dxDataGrid("instance").getVisibleRows();
                //console.log(columnas)
                //console.log(filas)

                llego_al_ultimo = false;
                if (e.columns.length == (e.newColumnIndex + 2)) {
                    console.log('11: ', e);
                    if (e.newRowIndex == (e.rows.length - 1)) {
                        console.log('2: ', e);

                        if (e.prevColumnIndex == e.newColumnIndex) {
                            llego_al_ultimo = true;
                            console.log('3: ', e);

                        }
                    }
                }
            },
            onFocusedRowChanged: function (e) {
                try {
                    CodigoEnsambleGlobal = e.row.key;

                    if (e.isNewRow) {
                        console.log(e);
                        var edito = $("#gridEnsamble").dxDataGrid("instance").hasEditData();
                        if (edito) {
                            $("#gridEnsamble").dxDataGrid("instance").saveEditData();
                        }
                    } else {
                        $("#gridEnsamble").dxDataGrid("instance").saveEditData();
                    }
                } catch (e) {
                    $("#gridEnsamble").dxDataGrid("instance").refresh();
                }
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
            //paging: {
            //    pageSize: 10
            //},
            //pager: {
            //    showPageSizeSelector: true,
            //    allowedPageSizes: [15, 20, 25],
            //    showInfo: true
            //},
            //columnChooser: {
            //    enabled: true,
            //    mode: "select",
            //    title: "Selector de columnas"
            //},

            // Insertar
            onRowInserting: function (e) {

                DevExpress.ui.notify("Registro guardado", 'success', 3000);
                //var ObjEnsamble = ({
                //    IntEmpresa: txt_hgi_Empresa,
                //    StrProductoPPal: txt_hgi_Producto_Ppal,
                //    StrProductoSecundario: e.data.StrProductoSecundario,
                //    IntTipo: e.data.IntTipo,
                //    StrUnidad: e.data.StrUnidad,
                //    StrBodega: e.data.StrBodega,
                //    IntCantidad: e.data.IntCantidad,
                //    StrDetalle: e.data.StrDetalle,
                //    IntId: e.data.IntId,
                //    IntOrden: e.data.IntOrden,
                //});

                //SrvEnsamble.Guardar(ObjEnsamble).then(function (data) {
                //    var nuevoEnsamble = [{
                //        IntEmpresa: txt_hgi_Empresa,
                //        StrProductoPPal: txt_hgi_Producto_Ppal,
                //        StrProductoSecundario: data.StrProductoSecundario,
                //        IntTipo: data.IntTipo,
                //        StrUnidad: data.StrUnidad,
                //        StrBodega: data.StrBodega,
                //        IntCantidad: data.IntCantidad,
                //        StrDetalle: data.StrDetalle,
                //        IntId: data.IntId,
                //        IntOrden: data.IntOrden,
                //        IdSeguridad: data.IdSeguridad
                //    }];

                //    Maestro_Ensamble_Obtener(txt_hgi_Producto_Ppal)
                //    FocoRegistro(data.Datos.IdSeguridad);
                //    LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
                //}).catch(Maestro_Ensamble_Obtener(txt_hgi_Producto_Ppal));

            },
            //onRowInserted() {
            //    $("#gridEnsamble").dxDataGrid("instance").addRow();
            //},

            //Actualizar
            onRowUpdating: function (e) {
                DevExpress.ui.notify("Registro actualizado", 'success', 3000);
                //var ObjEnsamble = ({

                //    IntEmpresa: txt_hgi_Empresa,
                //    StrProductoPPal: txt_hgi_Producto_Ppal,
                //    StrProductoSecundario: (e.newData.StrProductoSecundario == undefined) ? e.oldData.StrProductoSecundario : e.newData.StrProductoSecundario,
                //    IntTipo: (e.newData.IntTipo == undefined) ? e.oldData.IntTipo : e.newData.IntTipo,
                //    StrUnidad: (e.newData.StrUnidad == undefined) ? e.oldData.StrUnidad : e.newData.StrUnidad,
                //    StrBodega: (e.newData.StrBodega == undefined) ? e.oldData.StrBodega : e.newData.StrBodega,
                //    IntCantidad: (e.newData.IntCantidad == undefined) ? e.oldData.IntCantidad : e.newData.IntCantidad,
                //    StrDetalle: (e.newData.StrDetalle == undefined) ? e.oldData.StrDetalle : e.newData.StrDetalle,
                //    IntId: (e.newData.IntId == undefined) ? e.oldData.IntId : e.newData.IntId,
                //    IntOrden: (e.newData.IntOrden == undefined) ? e.oldData.IntOrden : e.newData.IntOrden,
                //    IdSeguridad: e.oldData.IdSeguridad
                //});

                //SrvEnsamble.Editar(ObjEnsamble).then(function (data) {
                //    var EnsambleActualizado = [{
                //        IntEmpresa: txt_hgi_Empresa,
                //        StrProductoPPal: txt_hgi_Producto_Ppal,
                //        StrProductoSecundario: data.StrProductoSecundario,
                //        IntTipo: data.IntTipo,
                //        StrUnidad: data.StrUnidad,
                //        StrBodega: data.StrBodega,
                //        IntCantidad: data.IntCantidad,
                //        StrDetalle: data.StrDetalle,
                //        IntId: data.IntId,
                //        IntOrden: data.IntOrden,
                //        IdSeguridad: data.IdSeguridad
                //    }]

                //    Maestro_Ensamble_Obtener(txt_hgi_Producto_Ppal)
                //    FocoRegistro(data.Datos.IdSeguridad);
                //    LoadSwalBasic('success', 'Notificación', 'Registro actualizado correctamente.', 'btn btn-success', 'Aceptar');
                //}).catch(Maestro_Ensamble_Obtener(txt_hgi_Producto_Ppal));
            },

            //Eliminar
            onRowRemoved: function (e) {
                $rootScope.EliminarRegistro(e.data.IdSeguridad)
            },
            onToolbarPreparing: function (e) {
                var dataGrid = e.component;

                e.toolbarOptions.items.unshift({
                    location: "after",
                    widget: "dxButton",
                    options: {
                        icon: "refresh", elementAttr: { title: "Actualizar" },
                        onClick: function () {
                            Maestro_Ensamble_Obtener(txt_hgi_Producto_Ppal);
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
                    }

                },
                {
                    caption: 'Unidad',
                    dataField: 'StrUnidad'
                },
                {
                    caption: 'Tipo',
                    dataField: 'IntTipo'
                },
                {
                    caption: 'Orden',
                    dataField: 'IntOrden'
                },
                {
                    caption: 'Bodega',
                    dataField: 'StrBodega'
                },
                {
                    caption: 'Cantidad',
                    dataField: 'IntCantidad'
                },
                {
                    caption: 'Detalle',
                    dataField: 'StrDetalle'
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


    //Eliminar Ensamble
    $rootScope.EliminarRegistro = function (Ensamble) {
        SrvEnsamble.Eliminar(Ensamble).then(function (data) {
            AlmacenEnsamble.push([{
                type: "remove",
                key: Ensamble
            }]);

            DevExpress.ui.notify("Registro eliminado con éxito", 'success', 3000);
        });
    }

    //Carga los Datos al array
    $rootScope.cargarEnsamble = function (data) {
        if (data != "") {
            data.forEach(function (d) {
                Ensamble_Storage = d;
                AlmacenEnsamble.push([{ type: "insert", data: Ensamble_Storage }]);
            });
        }
        //$("#gridEnsamble").dxDataGrid("instance").refresh();
    }

});
