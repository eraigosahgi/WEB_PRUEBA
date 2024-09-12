
////DevExpress.localization.locale(navigator.language);

var Productos = [];
var Agregar = false;
var Editar = false;
var Eliminar = false;
var CodigoProductoGlobal;

var Desde = 0;
var Hasta = 20;
var TotalRegistros = 2000000;
var CantRegCargados = 0;

Productos_Storage = [];
AlmacenProductos = new DevExpress.data.ArrayStore({
    key: "StrIdProducto",
    data: Productos_Storage,
    onPush: function (changes) {
        $("#gridProductos").dxDataGrid("instance").refresh();
    },
});

var Datos_Producto_StrIdProducto,
	Datos_Producto_StrDescripcion,
    Datos_Producto_StrLinea,
    Datos_Producto_StrGrupo,
    Datos_Producto_StrClase,
    Datos_Producto_StrTipo,
    Datos_Producto_StrUnidad,
    Datos_Producto_StrUndCompra,
    Datos_Producto_IntIva,
    Datos_Producto_IntRetencion,
    Datos_Producto_StrMoneda,
    Datos_Producto_StrProveedor,
    Datos_Producto_IntImpuesto1,
    Datos_Producto_IntImpuesto2,
	Datos_Producto_StrEAN,
	Datos_Producto_IntPrecioVenta,
	Datos_Producto_IntPorcentajeDscto1,
    Datos_Producto_StrParam1,
    Datos_Producto_StrPParametro1,
    Datos_Producto_StrPParametro2,
    Datos_Producto_StrPParametro3,
    Datos_Producto_StrPParametro4,
    Datos_Producto_StrPParametro5,
    Datos_Producto_StrPParametro6,
    Datos_Producto_StrProductoPpal,
    Datos_Producto_StrConceptoPago,
    Datos_Producto_IntCapturaCantidad,
    Datos_Producto_IntAIU,
    ver_control_lote,
    ver_control_talla,
    ver_control_color,
    ver_control_fechav,
    ver_control_factor,

    Datos_Producto_IntPeso

Proceso = "Nuevo";
Datos_Producto_IntImpConsumo = 0;
var ConsecutivoProductoProveedor = 0, Producto_Proveedor_Indice = 100;

//Cotrolador de Consulta de Grid
app.controller('ConsultaProductosController', function ConsultaProductosController($scope, $rootScope, $location, SrvProductos) {

    var Permisos_Usuario;

    SrvProductos.ObtenerPermisos().then(function (permisos) {
        Permisos_Usuario = permisos[0];

        var lista_modulos = JSON.parse(sessionStorage.getItem("ListadoModulos"));
        if (lista_modulos != undefined || lista_modulos != null) {

            for (var i = 0; i < lista_modulos.length; i++) {
                if (lista_modulos[i].AplicacionCodigo == sessionStorage.getItem("AplicacionCodigo")) {
                    $rootScope.Edicion = lista_modulos[i].EdicionAplicativo;
                    break;
                }
            }

        }

        try {
            $rootScope.ValidaEdicionAplicativoProducto($rootScope.Edicion);
        } catch (e) {

        }

        if (Permisos_Usuario.Activado) {
            //Cargar Grid
            $("#gridProductos").dxDataGrid({
                dataSource: DevExpress.data.AspNet.createStore({
                    key: 'IdSeguridad',
                    loadUrl: sessionStorage.getItem("RutaServicios") + '/api/Productos/Obtener'
							, onBeforeSend: function (method, ajaxOptions) {
							    ajaxOptions.headers = {
							        'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
							    };
							}
                }),
                "export": {
                    enabled: true,
                    fileName: "Productos",
                    id: "BtnExportar",
                    allowExportSelectedData: false, texts: { exportAll: "Exportar a Excel" }
                },
                rowAlternationEnabled: true,
                remoteOperations: true,
                showRowLines: true,
                showColumnLines: true,
                showBorders: true,
                focusedRowEnabled: true,
                key: "IdSeguridad",
                filterRow: {
                    visible: true,
                    applyFilter: "auto"
                },
                headerFilter: {
                    visible: true
                },
                paging: {
                    enabled: true,
                    pageSize: 20
                },
                pager: {
                    allowedPageSizes: [10, 15, 20],
                    infoText: 'Pagina {0} de {1} ({2} registros)',
                    showInfo: true,
                    showNavigationButtons: true,
                    showPageSizeSelector: true,
                    visible: true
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

                        if (options.column.dataField == "IntPrecio1") {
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
                                dataGrid.refresh();
                            }
                        }
                    },
					{
					    location: "after",
					    widget: "dxButton",
					    visible: Permisos_Usuario.Ingresar,
					    options: {
					        icon: "add", elementAttr: { title: "Nuevo" },
					        onClick: function () {
					            ProductosIrAGestion();
					            $rootScope.nuevoProducto();
					        }
					    }
					})
                },
                onFocusedRowChanged: function (e) {
                    try {
                        CodigoProductoGlobal = e.row.key;
                    } catch (e) {
                        $("#gridProductos").dxDataGrid("instance").refresh();
                    }
                },
                columns: [
				    {
				        caption: "Gestión",
				        width: 100,
				        showInColumnChooser: false,
				        cellTemplate: function (container, options) {

				            Editar = Permisos_Usuario.Editar;
				            Eliminar = Permisos_Usuario.Eliminar;

				            Editar = (Editar == true || Editar == "inline-block") ? "inline-block" : "none";
				            Eliminar = (Eliminar == true || Eliminar == "inline-block") ? "inline-block" : "none";

				            $("<div style='display: flex; justify-content: space-around; flex-wrap: nowrap;'>")
                                    .append(
                                $("<a style='scale: 1.2; text-decoration: none; margin-right:10px; display:inline-block' title='Ver' class='dx-link dx-link-edit dx-icon-info dx-ver-gestion'></a>&nbsp;&nbsp; ").dxButton({
                                    elementAttr: { title: "Ver" },
                                        onClick: function () {
                                            ProductosIrAGestion();
                                            var data = $rootScope.convertir_producto_a_formulario(options.data);

                                            $rootScope.editarProducto(data, true);
                                        }
                                    }).removeClass("dx-button dx-button-normal dx-widget")
                                )
                                    .append(
                                    $("<a style='scale: 1.2; text-decoration: none; margin-right:10px; display:" + Editar + " ' title='Editar' class='dx-link dx-link-edit dx-icon-edit' ></a>&nbsp;&nbsp; ").dxButton({
                                        elementAttr: { title: "Editar" },
                                        onClick: function () {
                                            ProductosIrAGestion();
                                            var data = $rootScope.convertir_producto_a_formulario(options.data);

                                            $rootScope.editarProducto(data);
                                        }
                                    }).removeClass("dx-button dx-button-normal dx-widget")
                                )
                                    .append(
                                    $("<a style='scale: 1.2; text-decoration: none; display:" + Eliminar + "' class='dx-link dx-link-delete dx-icon-trash dx-eliminar-gestion'></a>&nbsp;&nbsp;").dxButton({
                                        elementAttr: { title: "Eliminar" },
                                        onClick: function () {
                                            LoadSwalConfirm('error', 'Eliminar', '¿Desea eliminar el registro ' + options.data.StrIdProducto + '?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.EliminarProducto, options.data.StrIdProducto);
                                        }
                                    }).removeClass("dx-button dx-button-normal dx-widget")
                                )
                                    .append($("")).appendTo(container);
				        }
				    },
				    {
				        caption: "Producto",
				        dataField: "StrIdProducto",
				        dataType: "string"
				    },
                    {
                        width: "30%",
                        caption: "Descripción",
                        dataField: "StrDescripcion",
                        dataType: "string"
                    },
                    {
                        caption: "Unidad",
                        dataField: "StrUnidad",
                        dataType: "string",
                        lookup: {
                            dataSource: DevExpress.data.AspNet.createStore({
                                key: 'StrIdUnidad',
                                loadUrl: sessionStorage.getItem("RutaServicios") + '/api/Unidades/ObtenerLista?valida_permiso=false',
                                loadParams: { select: "['StrIdUnidad','StrDescripcion']" },
                                onBeforeSend: function (method, ajaxOptions) {
                                    ajaxOptions.headers = {
                                        'Authorization': 'Bearer ' + sessionStorage.getItem("Token")
                                    };
                                }
                            }),
                            valueExpr: 'StrIdUnidad',
                            displayExpr: 'StrDescripcion'
                        }
                    },
                    {
                        caption: "Tarifa IVA",
                        dataField: "IntIva",
                        lookup: {
                            dataSource: DevExpress.data.AspNet.createStore({
                                key: 'IntIdIva',
                                loadUrl: sessionStorage.getItem("RutaServicios") + '/api/TarifasIva/ObtenerLista?valida_permiso=false',
                                loadParams: { select: "['IntIdIva','StrDescripcion']" },
                                onBeforeSend: function (method, ajaxOptions) {
                                    ajaxOptions.headers = {
                                        'Authorization': 'Bearer ' + sessionStorage.getItem("Token")
                                    };
                                }
                            }),
                            valueExpr: 'IntIdIva',
                            displayExpr: 'StrDescripcion'
                        }
                    },
                    {
                        caption: "Tarifa RTE FTE",
                        dataField: "IntRetencion",
                        lookup: {
                            dataSource: DevExpress.data.AspNet.createStore({
                                key: 'IntIdRetencion',
                                loadUrl: sessionStorage.getItem("RutaServicios") + '/api/TarifasRetencion/ObtenerLista?valida_permiso=false',
                                loadParams: { select: "['IntIdRetencion','StrDescripcion']" },
                                onBeforeSend: function (method, ajaxOptions) {
                                    ajaxOptions.headers = {
                                        'Authorization': 'Bearer ' + sessionStorage.getItem("Token")
                                    };
                                }
                            }),
                            valueExpr: 'IntIdRetencion',
                            displayExpr: 'StrDescripcion'
                        }
                    },
                    {
                        caption: "Tarifa Impuesto1",
                        dataField: "IntImpuesto1",
                        lookup: {
                            dataSource: DevExpress.data.AspNet.createStore({
                                key: 'IntIdCodigo',
                                loadUrl: sessionStorage.getItem("RutaServicios") + '/api/TarifasImpto1/ObtenerLista?valida_permiso=false',
                                loadParams: { select: "['IntIdCodigo','StrDescripcion']" },
                                onBeforeSend: function (method, ajaxOptions) {
                                    ajaxOptions.headers = {
                                        'Authorization': 'Bearer ' + sessionStorage.getItem("Token")
                                    };
                                }
                            }),
                            valueExpr: 'IntIdCodigo',
                            displayExpr: 'StrDescripcion'
                        }
                    },
                    {
                        caption: "Tarifa Impuesto2",
                        dataField: "IntImpuesto2",
                        lookup: {
                            dataSource: DevExpress.data.AspNet.createStore({
                                key: 'IntIdCodigo',
                                loadUrl: sessionStorage.getItem("RutaServicios") + '/api/TarifasImpto1/ObtenerLista?valida_permiso=false',
                                loadParams: { select: "['IntIdCodigo','StrDescripcion']" },
                                onBeforeSend: function (method, ajaxOptions) {
                                    ajaxOptions.headers = {
                                        'Authorization': 'Bearer ' + sessionStorage.getItem("Token")
                                    };
                                }
                            }),
                            valueExpr: 'IntIdCodigo',
                            displayExpr: 'StrDescripcion'
                        }
                    },
                    {
                        caption: "EAN",
                        dataField: "Strauxiliar",
                        dataType: "string"
                    },
                    {
                        caption: "Precio 1",
                        dataField: "IntPrecio1",
                    }
                ]
            });
        } else {
            LoadSwalBasic('error', 'Notificación', " Acceso Denegado", 'btn btn-danger', 'Aceptar');
        }

    });

    function CargarProductos(data) {
        if (data != "") {
            data.forEach(function (d) {
                try {
                    Producto = d;
                    AlmacenProductos.push([{ type: "insert", data: Producto }]);
                } catch (e) {
                }
            });
        }
    }

    //Inserta el registro nuevo en el almacen
    $rootScope.CargarProducto = function (data) {
        if (data != "") {
            try {
                AlmacenProductos.push([{ type: "insert", data: data }]);
            } catch (e) { }
        }
    }
    ////**************************************************************************

    $scope.CodigoProducto;
    //Consultar Productos
    $rootScope.consultarProductos = function (data) {
        Productos = data;
        $rootScope.cargarProductos(Productos);
        $("#gridProductos").dxDataGrid({
            dataSource: {
                store: AlmacenProductos,
                reshapeOnPush: true,
                pushAggregationTimeout: 100,
            }
        });
        $("#gridProductos").dxDataGrid("instance").refresh();
    }

    //Eliminar Producto
    $rootScope.EliminarProducto = function (Producto) {
        SrvProductos.Eliminar(Producto).then(function (data) {
            AlmacenProductos.push([{
                type: "remove",
                key: Producto
            }]);
            DevExpress.ui.notify("Registro eliminado con éxito", 'success', 3000);
        });
    }

    //Boton actualizar
    $("#BtnActualizarProducto").dxButton({
        icon: "refresh", elementAttr: { title: "Actualizar" },
        onClick: function (e) {
            ObtenerProductos();
        }
    });

    //Carga los Datos al array
    $rootScope.cargarProductos = function (data) {
        if (data != "") {
            data.forEach(function (d) {
                Productos_Storage = d;
                AlmacenProductos.push([{ type: "insert", data: Productos_Storage }]);
            });
        }
    }
});

//Controlador de gestión del Producto
app.controller('GestionProductosController', function GestionProductosController($scope, $rootScope, $location, SrvProductos, SrvComboTabla, SrvListaGenerica, SrvLineas, SrvGrupos, SrvClases, SrvTipos, SrvUnidades, SrvMonedas, SrvTerceros, SrvProductosTercero, SrvParametrosGenerales) {



    var ValidarGestionProductos = "ValidarGestionProductos";
    $("#summary_productos").dxValidationSummary({ validationGroup: ValidarGestionProductos });

    $scope.Edicion;

    //Validar Edición
    $rootScope.ValidaEdicionAplicativoProducto = function (edicion) {

        $scope.Edicion = edicion;
        //Controlar Tab según la edición del aplicativo		
        switch (edicion) {
            case -1: //Happgi Lite
                $("#txtMaestroProductos_Unidad").dxLookup({ tabIndex: 23101152 }).dxValidator({ validationRules: [] });
                $("#txtMaestroProductos_TarifaIva").dxLookup({ tabIndex: 23101153 });
                $("#txtMaestroProductos_TarifasRteFte").dxLookup({ tabIndex: 23101154 });
                $("#txtMaestroProductos_TarifasImpuesto1").dxLookup({ tabIndex: 23101155 });
                $("#txtMaestroProductos_TarifasImpuesto2").dxLookup({ tabIndex: 23101156 });
                $("#txtMaestroProductos_EAN").dxTextBox({ tabIndex: 23101157 });
                $("#txtMaestroProductos_PrecioVenta").dxNumberBox({ tabIndex: 23101158 });
                $("#txtMaestroProductos_ImpConsumo").dxNumberBox({ tabIndex: 23101159 });
                $("#txtMaestroProductos_AIU").dxLookup({ tabIndex: 23101160 });
                $("#txtMaestroProductos_Vigentes").dxCheckBox({ tabIndex: 23101161 });
                $("#txtMaestroProductos_Excluidos").dxCheckBox({ tabIndex: 23101162 });
                $("#txtMaestroProductos_ImpPlasticos").dxCheckBox({ tabIndex: 23101163 });
                $("#BtnGuardarProducto").dxButton({ tabIndex: 23101164 });


                $("#txtMaestroProductos_UnidadCompra").dxLookup({ tabIndex: -1 }).dxValidator({ validationRules: [] });
                $("#txtProductos_StrLinea").dxLookup({ tabIndex: -1 }).dxValidator({ validationRules: [] });
                $("#txtProductos_StrGrupo").dxLookup({ tabIndex: -1 }).dxValidator({ validationRules: [] });
                $("#txtMaestroProductos_Descuento1").dxNumberBox({ tabIndex: -1 }).dxValidator({ validationRules: [] });
                $("#txtMaestroProductos_Clase").dxLookup({ tabIndex: -1 }).dxValidator({ validationRules: [] });
                $("#txtMaestroProductos_Tipo").dxLookup({ tabIndex: -1 }).dxValidator({ validationRules: [] });
                $("#txtMaestroProductos_Moneda").dxLookup({ tabIndex: -1 }).dxValidator({ validationRules: [] });
                $("#txtMaestroProductos_Proveedor").dxLookup({ tabIndex: -1 }).dxValidator({ validationRules: [] });
                $("#txtMaestroProductos_Kardex").dxCheckBox({ tabIndex: -1 });
                $("#txtMaestroProductos_Captura").dxLookup({ tabIndex: -1 }).dxValidator({ validationRules: [] });


                break;
            case 1://Happgi Plus
                setTimeout(function () {
                    $("#txtProductos_StrLinea").dxLookup({ tabIndex: 23101152 });
                    $("#txtProductos_StrGrupo").dxLookup({ tabIndex: 23101153 });
                    //CargarClases(23101154);
                    $("#txtMaestroProductos_Clase").dxLookup({ tabIndex: 23101154 });
                    //CargarTipos(23101155);
                    $("#txtMaestroProductos_Tipo").dxLookup({ tabIndex: 23101155 });
                    $("#txtMaestroProductos_Unidad").dxLookup({ tabIndex: 23101156 }).dxValidator({ validationRules: [] });
                    $("#txtMaestroProductos_UnidadCompra").dxLookup({ tabIndex: 23101157 }).dxValidator({ validationRules: [] });
                    //Actualiza_TabIndex_TarifaIva(23101158);
                    //Actualiza_TabIndex_TarifasRteFte(23101159);
                    //CargarTarifaIva(23101158);
                    $("#txtMaestroProductos_TarifaIva").dxLookup({ tabIndex: 23101158 });
                    //CargarTarifasRteFte(23101159);
                    $("#txtMaestroProductos_TarifasRteFte").dxLookup({ tabIndex: 23101159 });
                    //CargarMonedas(23101160);
                    $("#txtMaestroProductos_Moneda").dxLookup({ tabIndex: 23101160 });
                    //CargarProveedor(23101161);
                    $("#txtMaestroProductos_Proveedor").dxLookup({ tabIndex: 23101161 });
                    //CargarImpuesto1(23101162);
                    $("#txtMaestroProductos_TarifasImpuesto1").dxLookup({ tabIndex: 23101162 });
                    //CargarImpuesto2(23101163);
                    $("#txtMaestroProductos_TarifasImpuesto2").dxLookup({ tabIndex: 23101163 });
                    $("#txtMaestroProductos_EAN").dxTextBox({ tabIndex: 23101164 });
                    $("#txtMaestroProductos_CodigoAlterno").dxTextBox({ tabIndex: 23101165 });
                    $("#txtMaestroProductos_Orden").dxTextBox({ tabIndex: 23101166 });
                    //CargarProductoPrincipal(23101166);
                    $("#txtMaestroProductos_PrecioVenta").dxNumberBox({ tabIndex: 23101167 });
                    $("#txtMaestroProductos_PrecioVenta2").dxNumberBox({ tabIndex: 23101168 });
                    $("#txtMaestroProductos_PrecioVenta3").dxNumberBox({ tabIndex: 23101169 });
                    $("#txtMaestroProductos_PrecioVenta4").dxNumberBox({ tabIndex: 23101170 });
                    $("#txtMaestroProductos_PrecioVenta5").dxNumberBox({ tabIndex: 23101171 });
                    $("#txtMaestroProductos_PrecioVenta6").dxNumberBox({ tabIndex: 23101172 });
                    $("#txtMaestroProductos_PrecioVenta7").dxNumberBox({ tabIndex: 23101173 });
                    $("#txtMaestroProductos_PrecioVenta8").dxNumberBox({ tabIndex: 23101174 });
                    $("#txtMaestroProductos_ImpConsumo").dxNumberBox({ tabIndex: 23101175 });
                    $("#txtMaestroProductos_PrecioCompra").dxNumberBox({ tabIndex: 23101176 });
                    $("#txtMaestroProductos_AIU").dxLookup({ tabIndex: 23101177 });
                    $("#txtMaestroProductos_Descuento1").dxNumberBox({ tabIndex: -1 }).dxValidator({ validationRules: [] });
                    $("#txtMaestroProductos_Kardex").dxCheckBox({ tabIndex: 23101178 });
                    $("#txtMaestroProductos_Vigente").dxCheckBox({ tabIndex: 23101179 });
                    $("#txtMaestroProductos_ImpPlastico").dxCheckBox({ tabIndex: 23101180 });
                    $("#txtMaestroProductos_Excluido").dxCheckBox({ tabIndex: 23101181 });
                    $("#txtMaestroProductos_Captura").dxLookup({ tabIndex: -1 }).dxValidator({ validationRules: [] });
                    $("#BtnGuardarProducto").dxButton({ tabIndex: 23101182 });
                }, 500);
                break;
            case 3:
                $("#txtProductos_StrLinea").dxLookup({ tabIndex: 23101152 });
                $("#txtProductos_StrGrupo").dxLookup({ tabIndex: 23101153 });
                //CargarClases(23101154);
                $("#txtMaestroProductos_Clase").dxLookup({ tabIndex: 23101154 });
                //CargarTipos(23101155);
                $("#txtMaestroProductos_Tipo").dxLookup({ tabIndex: 23101155 });
                $("#txtMaestroProductos_Unidad").dxLookup({ tabIndex: 23101156 }).dxValidator({ validationRules: [] });
                $("#txtMaestroProductos_UnidadCompra").dxLookup({ tabIndex: 23101157 }).dxValidator({ validationRules: [] });
                //Actualiza_TabIndex_TarifaIva(23101158);
                //Actualiza_TabIndex_TarifasRteFte(23101159);
                //CargarTarifaIva(23101158);
                $("#txtMaestroProductos_TarifaIva").dxLookup({ tabIndex: 23101158 });
                //CargarTarifasRteFte(23101159);
                $("#txtMaestroProductos_TarifasRteFte").dxLookup({ tabIndex: 23101159 });
                //CargarMonedas(23101160);
                $("#txtMaestroProductos_Moneda").dxLookup({ tabIndex: 23101160 });
                //CargarProveedor(23101161);
                $("#txtMaestroProductos_Proveedor").dxLookup({ tabIndex: 23101161 });
                //CargarImpuesto1(23101162);
                $("#txtMaestroProductos_TarifasImpuesto1").dxLookup({ tabIndex: 23101162 });
                //CargarImpuesto2(23101163);
                $("#txtMaestroProductos_TarifasImpuesto2").dxLookup({ tabIndex: 23101163 });
                $("#txtMaestroProductos_EAN").dxTextBox({ tabIndex: 23101164 });
                $("#txtMaestroProductos_CodigoAlterno").dxTextBox({ tabIndex: 23101165 });
                $("#txtMaestroProductos_Orden").dxTextBox({ tabIndex: 23101166 });
                //CargarProductoPrincipal(23101166);
                $("#txtMaestroProductos_PrecioVenta").dxNumberBox({ tabIndex: 23101167 });
                $("#txtMaestroProductos_Descuento1").dxNumberBox({ tabIndex: 23101168 });
                $("#txtMaestroProductos_PrecioVenta2").dxNumberBox({ tabIndex: 23101169 });
                $("#txtMaestroProductos_Descuento2").dxNumberBox({ tabIndex: 23101170 });
                $("#txtMaestroProductos_PrecioVenta3").dxNumberBox({ tabIndex: 23101171 });
                $("#txtMaestroProductos_Descuento3").dxNumberBox({ tabIndex: 23101172 });
                $("#txtMaestroProductos_PrecioVenta4").dxNumberBox({ tabIndex: 23101173 });
                $("#txtMaestroProductos_Descuento4").dxNumberBox({ tabIndex: 23101174 });
                $("#txtMaestroProductos_PrecioVenta5").dxNumberBox({ tabIndex: 23101175 });
                $("#txtMaestroProductos_Descuento5").dxNumberBox({ tabIndex: 23101176 });
                $("#txtMaestroProductos_PrecioVenta6").dxNumberBox({ tabIndex: 23101177 });
                $("#txtMaestroProductos_Descuento6").dxNumberBox({ tabIndex: 23101178 });
                $("#txtMaestroProductos_PrecioVenta7").dxNumberBox({ tabIndex: 23101179 });
                $("#txtMaestroProductos_Descuento7").dxNumberBox({ tabIndex: 23101180 });
                $("#txtMaestroProductos_PrecioVenta8").dxNumberBox({ tabIndex: 23101181 });
                $("#txtMaestroProductos_Descuento8").dxNumberBox({ tabIndex: 23101182 });
                $("#txtMaestroProductos_ImpConsumo").dxNumberBox({ tabIndex: 23101183 });
                $("#txtMaestroProductos_PrecioCompra").dxNumberBox({ tabIndex: 23101184 });
                $("#txtMaestroProductos_Captura").dxLookup({ tabIndex: 23101185 });
                $("#txtMaestroProductos_AIU").dxLookup({ tabIndex: 23101186 });
                $("#txtMaestroProductos_Kardex").dxCheckBox({ tabIndex: 23101187 });
                $("#txtMaestroProductos_Movil").dxCheckBox({ tabIndex: 23101188 });
                $("#txtMaestroProductos_Vigente").dxCheckBox({ tabIndex: 23101189 });
                $("#txtMaestroProductos_ManejaLote").dxCheckBox({ tabIndex: 23101190 });
                $("#txtMaestroProductos_ImpPlastico").dxCheckBox({ tabIndex: 23101191 });
                $("#txtMaestroProductos_Excluido").dxCheckBox({ tabIndex: 23101192 });
                $("#BtnGuardarProducto").dxButton({ tabIndex: 23101193 });
                break;
        }

        //Funciones de Carga de maestros 
        //Grupos
        function CargarGrupos(index) {
            //SrvGrupos.ObtenerSinPermiso().then(function (data) {
            //	Actualiza_Maestro_Grupo(data);
            Campo_Requerido_Grupo("ValidarGestionProductos");
            Actualiza_TabIndex_Grupo(index);
            //});
        }
        //Clases
        //function CargarClases(index) {
        //SrvClases.ObtenerSinPermiso().then(function (data) {
        //	Actualiza_Maestro_Clase(data);
        //Campo_Requerido_Clase("ValidarGestionProductos");
        //Actualiza_TabIndex_Clase(index);
        //});
        //}
        //Tipos
        function CargarTipos(index) {
            //SrvTipos.ObtenerSinPermiso().then(function (data) {
            //	Actualiza_Maestro_Tipo(data);
            //Campo_Requerido_Tipo("ValidarGestionProductos");
            Actualiza_TabIndex_Tipo(index);
            //});
        }

        //Unidad Compra
        function CargarUnidades(index) {
            //SrvUnidades.ObtenerSinPermiso().then(function (data) {
            //	Actualiza_Maestro_Unidad_Compra(data);
            Campo_Requerido_Unidad_Compra("ValidarGestionProductos");
            Actualiza_TabIndex_Unidad_Compra(index);
            //});
        }


        //TarifaIva
        function CargarTarifaIva(index) {
            //Campo_Requerido_TarifaIva("ValidarGestionProductos");
            Actualiza_TabIndex_TarifaIva(index);
        }

        //TarifasRteFte
        function CargarTarifasRteFte(index) {
            //Campo_Requerido_TarifasRteFte("ValidarGestionProductos");
            Actualiza_TabIndex_TarifasRteFte(index);
        }
        //Moneda
        function CargarMonedas(index) {
            //SrvMonedas.ObtenerSinPermiso().then(function (data) {
            //	Actualiza_Maestro_Moneda(data);
            //Campo_Requerido_Moneda("ValidarGestionProductos");
            Actualiza_TabIndex_Moneda(index);
            //});
        }

        //Proveedor
        function CargarProveedor(index) {
            //Campo_Requerido_Proveedor("ValidarGestionProductos");
            Actualiza_TabIndex_Proveedor(index);
        }

        //Impuesto 1
        function CargarImpuesto1(index) {
            //Campo_Requerido_Impuesto1("ValidarGestionProductos");
            Actualiza_TabIndex_TarifaImpto1(index);

        }

        function CargarImpuesto2(index) {
            //Campo_Requerido_Impuesto2("ValidarGestionProductos");
            Actualiza_TabIndex_TarifaImpto2(index);

        }
        //Producto Principal
        //function CargarProductoPrincipal(index) {
        //    Campo_Requerido_Producto_Principal("ValidarGestionProductos");
        //    Actualiza_TabIndex_Producto_Principal(index);
        //}

        //***********************************************


        ////Si es mayor a cero, entonces el campo porcentaje descuento debe ser requerido.
        //if (edicion > 0) {
        //	$("#txtPorcentajeDescuento").dxValidator({
        //		validationGroup: ValidarGestionProductos,
        //		validationRules: [{
        //			type: "required",
        //			message: "Debe Indicar el porcentaje de descuento"
        //		}]
        //	});


        //}

        ////Si la edición es menor o igual a 1, entonces el campo precio de venta, estara presente pero desabilitado
        ////Con esto, se habilitaria la edición a partir de la edición 2
        //$("#txtMaestroProductos_PrecioVenta").dxNumberBox({
        //	disabled: (edicion <= 1) ? false : true,
        //});
    }

    /////Campos nuevos edición Plus
    // Código
    $("#txtIdProducto").dxTextBox({
        tabIndex: 23101150,
        label: "Código",
        accessKey: "StrIdProducto",
        onOptionChanged: function (e) {
            if (e.name === "text") {
                // Asignar valor campo Código alterno
                $("#txtMaestroProductos_CodigoAlterno").dxTextBox({ value: e.value });
                // Asignar valor campo Orden
                $("#txtMaestroProductos_Orden").dxTextBox({ value: e.value });
            }
        },
        onValueChanged: function (data) {
            Datos_Producto_StrIdProducto = data.value;// .replace(/ /g, "");
            //$("#txtIdProducto").dxTextBox({ value: Datos_Producto_StrIdProducto });

            // Validar campo vacío
            if (Datos_Producto_StrIdProducto == '' || Datos_Producto_StrIdProducto == null) {
                $('#txtIdProducto').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionProductos,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: "required",
                        message: "Debe Indicar el Código del Producto."
                    },
                    {
                        type: "stringLength",
                        max: 50,
                        min: 1,
                        message: "El código del Producto no puede ser mayor a 50 caracteres."
                    }
                    ]
                });
            }
        },
        onFocusOut: function (data) {

            //if (Proceso == "Nuevo") {
            //    MaestroExiste(AlmacenProductos, "StrIdProducto", "StrDescripcion", data.component._changedValue);
            //}

            if (EsCaracterEspecial(data.component._changedValue)) {
                $("#txtIdProducto").dxTextBox({ value: '' });

                $("#txtStrIdProducto").focus();
                LoadSwalBasic('error', 'Notificación', "El codigo del producto no puede contener caracteres especiales, solo debe incluir numero y letras", 'btn btn-danger', 'Aceptar');
            }
        },
    }).dxValidator({
        validationGroup: ValidarGestionProductos,
        validationRules: [{
            type: "required",
            message: "Debe Indicar el Código del Producto."
        }, {
            type: "stringLength",
            max: 50,
            min: 1,
            message: "El código del Producto no puede ser mayor a 50 caracteres."
        }]
    });

    $("#txtIdProducto").focus();
    $("#txtProducto_Descripcion").dxTextBox({
        tabIndex: 23101151,
        label: "Descripción",
        name: "controlDescripcion",
        onValueChanged: function (data) {
            Datos_Producto_StrDescripcion = data.value;

            // Validar campo vacío
            if (Datos_Producto_StrDescripcion == '' || Datos_Producto_StrDescripcion == null) {
                $('#txtProducto_Descripcion').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionProductos,
                    validationRules: [
                    {
                        type: "required",
                        message: "Debe Indicar la descripción del Producto."
                    },
                    {
                        type: "stringLength",
                        max: 255,
                        min: 1,
                        message: "La descripción del Producto no puede ser mayor a 255 caracteres."
                    }
                    ]
                });
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionProductos,
        validationRules: [{
            type: "required",
            message: "Debe Indicar la descripción del Producto."
        }, {
            type: "stringLength",
            max: 255,
            min: 1,
            message: "La descripción del Producto no puede ser mayor a 255 caracteres."
        }]
    });

    ////Lineas
    //SrvListaGenerica.ObtenerFiltro({
    //    Titulo: 'Línea',
    //    Nombre: 'Linea',
    //    urlapi: '/api/Lineas/ConsultarNew?valida_permiso=false',
    //    ValidarVacio: true,
    //    //index: 100,
    //    LargoCodigo: 3,
    //    LargoTexto: 9,
    //    Campo_Codigo: "StrIdLinea",
    //    Campo_Descripcion: "StrDescripcion",
    //    //Grupo_Validacion: "ValidarGestionProductos"
    //}).then(function (Datos) {
    //    $scope.txtMaestroProductos_Linea = Datos;
    //    setTimeout(function () {
    //        Bloquear_Linea();
    //    }, 1400);
    //});

    CargarListaLookup("/api/Lineas/ConsultarNew?valida_permiso=false", "txtProductos_StrLinea", "", "StrIdLinea", "StrDescripcion", 23101152);
    $("#txtProductos_StrLinea").dxLookup({
        label: "Línea",
        placeholder: '',
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (data) {
            Datos_Producto_StrLinea = data.value;

            if (Datos_Producto_StrLinea == '' || Datos_Producto_StrLinea == null) {
                $('#txtProductos_StrLinea').dxLookup({}).dxValidator({
                    validationGroup: ValidarGestionProductos,
                    validationRules: [{
                        type: "required",
                        message: "Campo Linea requerido."
                    }]
                });
            }
        },
    }).dxValidator({
        validationGroup: ValidarGestionProductos,
        validationRules: [{
            type: "required",
            message: "Campo Linea requerido."
        }]
    });

    CargarListaLookup("/api/Grupos/Obtener?valida_permiso=false", "txtProductos_StrGrupo", "", "StrIdGrupo", "StrDescripcion", 23101153);
    $("#txtProductos_StrGrupo").dxLookup({
        label: "Grupo",
        placeholder: '',
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (data) {
            Datos_Producto_StrGrupo = data.value;

            if (Datos_Producto_StrGrupo == '' || Datos_Producto_StrGrupo == null) {
                $('#txtProductos_StrGrupo').dxLookup({}).dxValidator({
                    validationGroup: ValidarGestionProductos,
                    validationRules: [{
                        type: "required",
                        message: "Campo Grupo requerido."
                    }]
                });
            }
        },
    }).dxValidator({
        validationGroup: ValidarGestionProductos,
        validationRules: [{
            type: "required",
            message: "Campo Grupo requerido."
        }]
    });

    CargarListaLookup("/api/Clases/ObtenerLista?valida_permiso=false", "txtMaestroProductos_Clase", "", "StrIdClase", "StrDescripcion", 23101154);
    $("#txtMaestroProductos_Clase").dxLookup({
        label: "Clase",
        displayExpr: "StrDescripcion",
        accessKey: "txtMaestroProductos_Clase",
        placeholder: '',
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (e) {
            Datos_Producto_StrClase = e.value;

            if (Datos_Producto_StrClase == '' || Datos_Producto_StrClase == null) {
                $('#txtMaestroProductos_Clase').dxLookup({}).dxValidator({
                    validationGroup: ValidarGestionProductos,
                    validationRules: [{
                        type: "required",
                        message: "Campo Clase requerido."
                    }]
                });
            }
        },
    }).dxValidator({
        validationGroup: ValidarGestionProductos,
        validationRules: [{
            type: "required",
            message: "Campo Clase requerido."
        }]
    });

    CargarListaLookup("/api/Tipos/ObtenerLista?valida_permiso=false", "txtMaestroProductos_Tipo", "", "StrIdTipo", "StrDescripcion", 23101155);
    $("#txtMaestroProductos_Tipo").dxLookup({
        label: "Tipo",
        placeholder: '',
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (e) {
            Datos_Producto_StrTipo = e.value;

            if (Datos_Producto_StrTipo == '' || Datos_Producto_StrTipo == null) {
                $('#txtMaestroProductos_Tipo').dxLookup({}).dxValidator({
                    validationGroup: ValidarGestionProductos,
                    validationRules: [{
                        type: "required",
                        message: "Campo Tipo requerido."
                    }]
                });
            }
        },
    }).dxValidator({
        validationGroup: ValidarGestionProductos,
        validationRules: [{
            type: "required",
            message: "Campo Tipo requerido."
        }]
    });

    CargarListaLookup("/api/Unidades/ObtenerLista?valida_permiso=false", "txtMaestroProductos_Unidad", "", "StrIdUnidad", "StrDescripcion", 23101156);
    $("#txtMaestroProductos_Unidad").dxLookup({
        label: "Unidad de Inventario",
        placeholder: '',
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (e) {
            Datos_Producto_StrUnidad = e.value;

            if (Datos_Producto_StrUnidad == '' || Datos_Producto_StrUnidad == null) {
                $('#txtMaestroProductos_Unidad').dxLookup({}).dxValidator({
                    validationGroup: ValidarGestionProductos,
                    validationRules: [{
                        type: "required",
                        message: "Campo Unidad requerido."
                    }]
                });
            }
        },
    }).dxValidator({
        validationGroup: ValidarGestionProductos,
        validationRules: [{
            type: "required",
            message: "Campo Unidad requerido."
        }]
    });

    CargarListaLookup("/api/Unidades/ObtenerLista?valida_permiso=false", "txtMaestroProductos_UnidadCompra", "", "StrIdUnidad", "StrDescripcion", 23101156);
    $("#txtMaestroProductos_UnidadCompra").dxLookup({
        label: "Unidad de Compra",
        placeholder: '',
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (e) {
            Datos_Producto_StrUndCompra = e.value;

            if (Datos_Producto_StrUndCompra == '' || Datos_Producto_StrUndCompra == null) {
                $('#txtMaestroProductos_UnidadCompra').dxLookup({}).dxValidator({
                    validationGroup: ValidarGestionProductos,
                    validationRules: [{
                        type: "required",
                        message: "Campo Unidad Compra requerido."
                    }]
                });
            }
        },
    }).dxValidator({
        validationGroup: ValidarGestionProductos,
        validationRules: [{
            type: "required",
            message: "Campo Unidad Compra requerido."
        }]
    });

    //Tarifas Iva
    //SrvListaGenerica.ObtenerFiltro({
    //    Titulo: 'Tarifa IVA',
    //    Nombre: 'TarifaIva',
    //    urlapi: '/api/TarifasIva/ObtenerLista?valida_permiso=false',
    //    ValidarVacio: true,
    //    index: 23101153,
    //    LargoCodigo: 3,
    //    LargoTexto: 9,
    //    Campo_Codigo: "IntIdIva",
    //    Campo_Descripcion: "StrDescripcion",
    //}).then(function (Datos) {
    //    $scope.txtMaestroProductos_TarifaIva = Datos;
    //});

    CargarListaLookup("/api/TarifasIva/ObtenerLista?valida_permiso=false", "txtMaestroProductos_TarifaIva", "", "IntIdIva", "StrDescripcion", 23101158);
    $("#txtMaestroProductos_TarifaIva").dxLookup({
        label: "Tarifa IVA",
        placeholder: '',
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (e) {
            Datos_Producto_IntIva = e.value;

            if (Datos_Producto_IntIva == '' || Datos_Producto_IntIva == null) {
                $('#txtMaestroProductos_TarifaIva').dxLookup({}).dxValidator({
                    validationGroup: ValidarGestionProductos,
                    validationRules: [{
                        type: "required",
                        message: "Campo Tarifa IVA requerido."
                    }]
                });
            }
        },
    }).dxValidator({
        validationGroup: ValidarGestionProductos,
        validationRules: [{
            type: "required",
            message: "Campo Tarifa IVA requerido."
        }]
    });


    //TarifasRteFte
    //SrvListaGenerica.ObtenerFiltro({
    //    Titulo: 'Tarifa de retención en la fuente',
    //    Nombre: 'TarifasRteFte',
    //    urlapi: '/api/TarifasRetencion/ObtenerLista?valida_permiso=false',
    //    Nombre_Function: "TeclaEnterProductos_TarifasRteFte();",
    //    ValidarVacio: true,
    //    index: 23101154,
    //    LargoCodigo: 3,
    //    LargoTexto: 9,
    //    Campo_Codigo: "IntIdRetencion",
    //    Campo_Descripcion: "StrDescripcion",
    //}).then(function (Datos) {
    //    $scope.txtMaestroProductos_TarifasRteFte = Datos;
    //});

    CargarListaLookup("/api/TarifasRetencion/ObtenerLista?valida_permiso=false", "txtMaestroProductos_TarifasRteFte", "", "IntIdRetencion", "StrDescripcion", 23101159);
    $("#txtMaestroProductos_TarifasRteFte").dxLookup({
        label: "Tarifa RTE FTE",
        placeholder: '',
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (e) {
            Datos_Producto_IntRetencion = e.value;

            if (Datos_Producto_IntRetencion == '' || Datos_Producto_IntRetencion == null) {
                $('#txtMaestroProductos_TarifasRteFte').dxLookup({}).dxValidator({
                    validationGroup: ValidarGestionProductos,
                    validationRules: [{
                        type: "required",
                        message: "Campo Tarifa de retención en la fuente requerido."
                    }]
                });
            }
        },
    }).dxValidator({
        validationGroup: ValidarGestionProductos,
        validationRules: [{
            type: "required",
            message: "Campo Tarifa de retención en la fuente requerido."
        }]
    });

    //Moneda
    //SrvListaGenerica.ObtenerFiltro({
    //    Nombre: 'Moneda',
    //    urlapi: '/api/Monedas/ObtenerLista?valida_permiso=false',
    //    ValidarVacio: true,
    //    index: 100,
    //    LargoCodigo: 3,
    //    LargoTexto: 9,
    //    Campo_Codigo: "StrIdMoneda",
    //    Campo_Descripcion: "StrDescripcion",
    //}).then(function (Datos) {
    //    $scope.txtMaestroProductos_Moneda = Datos;
    //});

    CargarListaLookup("/api/Monedas/ObtenerLista?valida_permiso=false", "txtMaestroProductos_Moneda", "", "StrIdMoneda", "StrDescripcion", 23101160);
    $("#txtMaestroProductos_Moneda").dxLookup({
        label: "Moneda",
        placeholder: '',
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (e) {
            Datos_Producto_StrMoneda = e.value;

            if (Datos_Producto_StrMoneda == '' || Datos_Producto_StrMoneda == null) {
                $('#txtMaestroProductos_Moneda').dxLookup({}).dxValidator({
                    validationGroup: ValidarGestionProductos,
                    validationRules: [{
                        type: "required",
                        message: "Campo Moneda requerido."
                    }]
                });
            }
        },
    }).dxValidator({
        validationGroup: ValidarGestionProductos,
        validationRules: [{
            type: "required",
            message: "Campo Moneda requerido."
        }]
    });

    //Proveedor
    //SrvListaGenerica.ObtenerFiltro({
    //    Nombre: 'Proveedor',
    //    urlapi: '/api/Terceros/Obtener?valida_permiso=false',
    //    ValidarVacio: true,
    //    index: 100,
    //    LargoCodigo: 3,
    //    LargoTexto: 9,
    //    Campo_Codigo: "StrIdTercero",
    //    Campo_Descripcion: "StrNombre",
    //}).then(function (Datos) {
    //    $scope.txtMaestroProductos_Proveedor = Datos;
    //});

    CargarListaLookup("/api/Terceros/Obtener?valida_permiso=false", "txtMaestroProductos_Proveedor", "", "StrIdTercero", "StrNombre", 23101161);
    $("#txtMaestroProductos_Proveedor").dxLookup({
        label: "Proveedor",
        placeholder: '',
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (e) {
            Datos_Producto_StrProveedor = e.value;

            if (Datos_Producto_StrProveedor == '' || Datos_Producto_StrProveedor == null) {
                $('#txtMaestroProductos_Proveedor').dxLookup({}).dxValidator({
                    validationGroup: ValidarGestionProductos,
                    validationRules: [{
                        type: "required",
                        message: "Campo Proveedor requerido."
                    }]
                });
            }
        },
    }).dxValidator({
        validationGroup: ValidarGestionProductos,
        validationRules: [{
            type: "required",
            message: "Campo Proveedor requerido."
        }]
    });

    //Tarifas Impuesto1
    //SrvListaGenerica.ObtenerFiltro({
    //    Titulo: 'Tarifa impuesto1',
    //    Nombre: 'TarifaImpto1',
    //    urlapi: '/api/TarifasImpto1/ObtenerLista?valida_permiso=false',
    //    ValidarVacio: true,
    //    index: 23101155,
    //    LargoCodigo: 3,
    //    LargoTexto: 9,
    //    Campo_Codigo: "IntIdCodigo",
    //    Campo_Descripcion: "StrDescripcion",
    //}).then(function (Datos) {
    //    $scope.txtMaestroProductos_TarifasImpuesto1 = Datos;
    //});

    CargarListaLookup("/api/TarifasImpto1/ObtenerLista?valida_permiso=false", "txtMaestroProductos_TarifasImpuesto1", "", "IntIdCodigo", "StrDescripcion", 23101162);
    $("#txtMaestroProductos_TarifasImpuesto1").dxLookup({
        label: "Tarifa Impuesto 1",
        placeholder: '',
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (e) {
            Datos_Producto_IntImpuesto1 = e.value;

            if (Datos_Producto_IntImpuesto1 == '' || Datos_Producto_IntImpuesto1 == null) {
                $('#txtMaestroProductos_TarifasImpuesto1').dxLookup({}).dxValidator({
                    validationGroup: ValidarGestionProductos,
                    validationRules: [{
                        type: "required",
                        message: "Campo Tarifa impuesto1 requerido."
                    }]
                });
            }
        },
    }).dxValidator({
        validationGroup: ValidarGestionProductos,
        validationRules: [{
            type: "required",
            message: "Campo Tarifa impuesto1 requerido."
        }]
    });

    //Tarifas Impuesto2
    //SrvListaGenerica.ObtenerFiltro({
    //    Titulo: 'Tarifa impuesto2',
    //    Nombre: 'TarifaImpto2',
    //    urlapi: '/api/TarifasImpto1/ObtenerLista?valida_permiso=false',
    //    ValidarVacio: true,
    //    index: 23101155,
    //    LargoCodigo: 3,
    //    LargoTexto: 9,
    //    Campo_Codigo: "IntIdCodigo",
    //    Campo_Descripcion: "StrDescripcion",
    //}).then(function (Datos) {
    //    $scope.txtMaestroProductos_TarifasImpuesto2 = Datos;
    //});

    CargarListaLookup("/api/TarifasImpto1/ObtenerLista?valida_permiso=false", "txtMaestroProductos_TarifasImpuesto2", "", "IntIdCodigo", "StrDescripcion", 23101163);
    $("#txtMaestroProductos_TarifasImpuesto2").dxLookup({
        label: "Tarifa Impuesto 2",
        placeholder: '',
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (e) {
            Datos_Producto_IntImpuesto2 = e.value;

            if (Datos_Producto_IntImpuesto2 == '' || Datos_Producto_IntImpuesto2 == null) {
                $('#txtMaestroProductos_TarifasImpuesto2').dxLookup({}).dxValidator({
                    validationGroup: ValidarGestionProductos,
                    validationRules: [{
                        type: "required",
                        message: "Campo Tarifa impuesto2 requerido."
                    }]
                });
            }
        },
    }).dxValidator({
        validationGroup: ValidarGestionProductos,
        validationRules: [{
            type: "required",
            message: "Campo Tarifa impuesto2 requerido."
        }]
    });

    // EAN
    $("#txtMaestroProductos_EAN").dxTextBox({
        //tabIndex: 23101156,
        label: "EAN",
        onValueChanged: function (data) {
            Datos_Producto_StrEAN = data.value;
        }
    });

    $("#txtMaestroProductos_CodigoAlterno").dxTextBox({
        label: "Código Alterno"
        //tabIndex: 23101165,
    });

    $("#txtMaestroProductos_Orden").dxTextBox({
        label: "Orden"
        //tabIndex: 23101166,
    });

    //Prducto Principal
    //SrvListaGenerica.ObtenerFiltro({
    //    Titulo: 'Producto principal',
    //    Nombre: 'Producto_Principal',
    //	urlapi: '/api/Productos/Obtener?valida_permiso=false',
    //	ValidarVacio: true,
    //	index: 100,
    //	LargoCodigo: 3,
    //	LargoTexto: 9,
    //	Campo_Codigo: "StrIdProducto",
    //	Campo_Descripcion: "StrDescripcion",
    //}).then(function (Datos) {
    //	$scope.txtMaestroProductos_ProductoPrincipal = Datos;
    //});

    $("#txtMaestroProductos_PrecioVenta").dxNumberBox({
        label: "Precio 1",
        value: 0,
        //tabIndex: 100,
        format: {
            type: "fixedPoint",
            precision: ptro_gen_valor_decimales
        },
        inputAttr: {
            style: "text-align:right;",
        },
        onValueChanged: function (data) {
            Datos_Producto_IntPrecioVenta = data.value;
        }
    }).dxValidator({
        validationGroup: ValidarGestionProductos,
        validationRules: [{
            type: "required",
            message: "Debe Indicar el precio o ingresar el valor cero(0)"
        }]
    });

    $("#txtMaestroProductos_Descuento1").dxNumberBox({
        label: "Desc. 1",
        value: 0,
        //tabIndex: 100,
        format: {
            type: "fixedPoint",
            precision: ptro_gen_valor_decimales
        },
        inputAttr: {
            style: "text-align:right;",
        },
        onValueChanged: function (data) {
            Datos_Producto_IntPorcentajeDscto1 = data.value;
        }
    }).dxValidator({
        validationGroup: ValidarGestionProductos,
        validationRules: [{
            type: "required",
            message: "Debe Indicar el valor del descuento o ingresar el valor cero(0)"
        }]
    });

    //Edición plus
    $("#txtMaestroProductos_PrecioVenta2").dxNumberBox({
        label: "Precio 2",
        value: 0,
        //tabIndex: 23101168,
        format: {
            type: "fixedPoint",
            precision: ptro_gen_valor_decimales
        },
        inputAttr: {
            style: "text-align:right;",
        },
    });

    $("#txtMaestroProductos_PrecioVenta3").dxNumberBox({
        label: "Precio 3",
        value: 0,
        //tabIndex: 23101169,
        format: {
            type: "fixedPoint",
            precision: ptro_gen_valor_decimales
        },
        inputAttr: {
            style: "text-align:right;",
        },
    });

    $("#txtMaestroProductos_PrecioVenta4").dxNumberBox({
        label: "Precio 4",
        value: 0,
        //tabIndex: 23101170,
        format: {
            type: "fixedPoint",
            precision: ptro_gen_valor_decimales
        },
        inputAttr: {
            style: "text-align:right;",
        },
    });

    $("#txtMaestroProductos_PrecioVenta5").dxNumberBox({
        label: "Precio 5",
        value: 0,
        //tabIndex: 23101171,
        format: {
            type: "fixedPoint",
            precision: ptro_gen_valor_decimales
        },
        inputAttr: {
            style: "text-align:right;",
        },
    });

    $("#txtMaestroProductos_PrecioVenta6").dxNumberBox({
        label: "Precio 6",
        value: 0,
        //tabIndex: 23101172,
        format: {
            type: "fixedPoint",
            precision: ptro_gen_valor_decimales
        },
        inputAttr: {
            style: "text-align:right;",
        },
    });

    $("#txtMaestroProductos_PrecioVenta7").dxNumberBox({
        label: "Precio 7",
        value: 0,
        //tabIndex: 23101173,
        format: {
            type: "fixedPoint",
            precision: ptro_gen_valor_decimales
        },
        inputAttr: {
            style: "text-align:right;",
        },
    });

    $("#txtMaestroProductos_PrecioVenta8").dxNumberBox({
        label: "Precio 8",
        value: 0,
        //tabIndex: 23101174,
        format: {
            type: "fixedPoint",
            precision: ptro_gen_valor_decimales
        },
        inputAttr: {
            style: "text-align:right;",
        },
    });

    $("#txtMaestroProductos_ImpConsumo").dxNumberBox({
        label: "Impuesto al consumo",
        value: 0,
        //tabIndex: 8,
        format: {
            type: "fixedPoint",
            precision: ptro_gen_valor_decimales
        },
        inputAttr: {
            style: "text-align:right;",
        },
        onValueChanged: function (data) {
            Datos_Producto_IntImpConsumo = data.value;
        },
    });

    $("#txtMaestroProductos_PrecioCompra").dxNumberBox({
        label: "Precio de compra",
        value: 0,
        //tabIndex: 23101176,
        format: {
            type: "fixedPoint",
            precision: ptro_gen_valor_decimales
        },
        inputAttr: {
            style: "text-align:right;",
        },
    });

    CargarListaLookup("", "txtMaestroProductos_Captura", "", "ID", "Descripcion");
    $("#txtMaestroProductos_Captura").dxLookup({
        dropDownOptions: {
            showTitle: false,
        },
        items: listaCaptura,
        placeholder: '[Vacío]',
        valueExpr: 'ID',
        displayExpr: 'Descripcion',
        tabIndex: 23101185,
        label: "Captura",
        accessKey: 'txtMaestroProductos_Captura',
        onValueChanged: function (e) {

            Datos_Producto_IntCapturaCantidad = e.value;

            if (Datos_Producto_IntCapturaCantidad == '' || Datos_Producto_IntCapturaCantidad == null) {
                $('#txtMaestroProductos_Captura').dxLookup({}).dxValidator({
                    validationGroup: ValidarGestionProductos,
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Captura requerida.'
                    },
                    ]
                });
            }
        },
        onClosed: function (data) {
            envia_foco_al_siguiente_campo(23101185);
        },
    }).dxValidator({
        validationGroup: ValidarGestionProductos,
        validationRules: [
        {
            type: 'required',
            message: 'Captura requerida.'
        },
        ]
    });

    CargarListaLookup("", "txtMaestroProductos_AIU", "", "ID", "Descripcion");
    $('#txtMaestroProductos_AIU').dxLookup({
        dropDownOptions: {
            showTitle: false,
        },
        items: listaAIU,
        placeholder: '[Vacío]',
        valueExpr: 'ID',
        displayExpr: 'Descripcion',
        tabIndex: 23101160,
        label: "AIU - Bolsa",
        accessKey: 'txtMaestroProductos_AIU',
        onValueChanged: function (e) {

            Datos_Producto_IntAIU = e.value;

            if (Datos_Producto_IntAIU == '' || Datos_Producto_IntAIU == null) {
                $('#txtMaestroProductos_AIU').dxLookup({}).dxValidator({
                    validationGroup: ValidarGestionProductos,
                    validationRules: [
                    {
                        type: 'required',
                        message: 'AIU - bolsa requerida.'
                    },
                    ]
                });
            }
        },
        onClosed: function (data) {
            var index = $("#txtMaestroProductos_AIU").dxLookup("instance").option("tabIndex");
            envia_foco_al_siguiente_campo(index);
        },
    }).dxValidator({
        validationGroup: ValidarGestionProductos,
        validationRules: [
        {
            type: 'required',
            message: 'AIU - bolsa requerida.'
        },
        ]
    });

    //SrvListaGenerica.ObtenerFiltro({
    //    Nombre: 'AIU',
    //    urlapi: 'api/DatosFijos/AIUNew/',
    //    ValidarVacio: true,
    //    //index: 23101178,
    //    LargoCodigo: 3,
    //    LargoTexto: 9,
    //}).then(function (Datos) {
    //    $scope.txtMaestroProductos_AIU = Datos;
    //    txt_hgi_AIU = "0";
    //    setTimeout(function () {
    //        Bloquear_AIU();
    //    }, 1400);
    //});

    $("#txtMaestroProductos_Descuento2").dxNumberBox({
        label: "Desc. 2",
        value: 0,
        //tabIndex: 23101180,
        format: {
            type: "fixedPoint",
            precision: ptro_gen_valor_decimales
        },
        inputAttr: {
            style: "text-align:right;",
        },
    });

    $("#txtMaestroProductos_Descuento3").dxNumberBox({
        label: "Desc. 3",
        value: 0,
        //tabIndex: 23101181,
        format: {
            type: "fixedPoint",
            precision: ptro_gen_valor_decimales
        },
        inputAttr: {
            style: "text-align:right;",
        },
    });

    $("#txtMaestroProductos_Descuento4").dxNumberBox({
        label: "Desc. 4",
        value: 0,
        //tabIndex: 23101182,
        format: {
            type: "fixedPoint",
            precision: ptro_gen_valor_decimales
        },
        inputAttr: {
            style: "text-align:right;",
        },
    });

    $("#txtMaestroProductos_Descuento5").dxNumberBox({
        label: "Desc. 5",
        value: 0,
        //tabIndex: 23101183,
        format: {
            type: "fixedPoint",
            precision: ptro_gen_valor_decimales
        },
        inputAttr: {
            style: "text-align:right;",
        },
    });

    $("#txtMaestroProductos_Descuento6").dxNumberBox({
        label: "Desc. 6",
        value: 0,
        //tabIndex: 23101184,
        format: {
            type: "fixedPoint",
            precision: ptro_gen_valor_decimales
        },
        inputAttr: {
            style: "text-align:right;",
        },
    });

    $("#txtMaestroProductos_Descuento7").dxNumberBox({
        label: "Desc. 7",
        value: 0,
        //tabIndex: 23101185,
        format: {
            type: "fixedPoint",
            precision: ptro_gen_valor_decimales
        },
        inputAttr: {
            style: "text-align:right;",
        },
    });

    $("#txtMaestroProductos_Descuento8").dxNumberBox({
        label: "Desc. 8",
        value: 0,
        //tabIndex: 23101186,
        format: {
            type: "fixedPoint",
            precision: ptro_gen_valor_decimales
        },
        inputAttr: {
            style: "text-align:right;",
        },
    });

    $("#txtMaestroProductos_Kardex").dxCheckBox({
        value: false,
        text: "Kardex",
        //tabIndex: 23101187,
    });

    $("#txtMaestroProductos_Movil").dxCheckBox({
        value: false,
        text: "Móvil",
        //tabIndex: 23101188,
    });

    $("#txtMaestroProductos_ImpPlastico").dxCheckBox({
        value: false,
        text: "Imp. Plástico",
        //tabIndex: 23101188,
    });

    $("#txtMaestroProductos_ImpPlasticos").dxCheckBox({
        value: false,
        text: "Imp. Plástico",
        //tabIndex: 23101188,
    });

    // Campo Excluido solo para Happgi Lite.
    $("#txtMaestroProductos_Excluidos").dxCheckBox({
        value: false,
        text: "Excluido",
        //tabIndex: 23101188,
    });

    $("#txtMaestroProductos_Excluido").dxCheckBox({
        value: false,
        text: "Excluido",
        //tabIndex: 23101188,
    });

    //$("#txtMaestroProductos_Marcado").dxCheckBox({
    //	value: false,
    //	text: "Marcado",
    //	tabIndex: 23101181,
    //});

    //$("#txtMaestroProductos_AcumulaPuntos").dxCheckBox({
    //	value: false,
    //	text: "Acumula puntos",
    //	tabIndex: 23101182
    //});

    //$("#txtMaestroProductos_ReteIca").dxCheckBox({
    //	value: false,
    //	text: "ReteIca",
    //	tabIndex: 23101183
    //});

    // Campo Vigente solo para Happgi Lite.
    $("#txtMaestroProductos_Vigentes").dxCheckBox({
        value: false,
        text: "Vigente",
        //tabIndex: 23101160
    });

    $("#txtMaestroProductos_Vigente").dxCheckBox({
        value: false,
        text: "Vigente",
        //tabIndex: 23101181
    });

    $("#txtMaestroProductos_ManejaLote").dxCheckBox({
        value: false,
        text: "Maneja lote",
        //tabIndex: 23101185
    });

    //$("#txtMaestroProductos_IvaMonofasico").dxCheckBox({
    //	value: false,
    //	text: "IVA monofásico",
    //	tabIndex: 23101186
    //});

    //$("#txtMaestroProductos_ActualizaPrecio").dxCheckBox({
    //	value: false,
    //	text: "Actualiza precio",
    //	tabIndex: 23101187
    //});

    //$("#txtMaestroProductos_ListaChequeo").dxCheckBox({
    //	value: false,
    //	text: "Lista de chequeo",
    //	tabIndex: 23101188
    //});

    //$("#txtMaestroProductos_Descuento").dxNumberBox({
    //	tabIndex: 23101189,
    //	value: 0,
    //	max: 100,
    //	min: 0,
    //	format: {
    //		type: "percent",
    //		precision: ptro_gen_porcentaje_decimales,
    //	},
    //	inputAttr: {
    //		style: "text-align:right;",
    //	},
    //});

    //Botón guardar
    $("#BtnGuardarProducto").dxButton({
        //tabIndex: 23101182,
        icon: 'save',
        text: "Guardar",
        type: "default",
        validationGroup: ValidarGestionProductos,
        onClick: function (e) {
            // Validar campo vacío
            if (Datos_Producto_StrIdProducto == '' || Datos_Producto_StrIdProducto == null) {
                $('#txtIdProducto').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionProductos,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: "required",
                        message: "Debe Indicar el Código del Producto."
                    }
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_Producto_StrDescripcion == '' || Datos_Producto_StrDescripcion == null) {
                $('#txtProducto_Descripcion').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionProductos,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: "required",
                        message: "Debe Indicar la descripción del Producto."
                    }
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_Producto_StrUnidad == '' || Datos_Producto_StrUnidad == null) {
                $('#txtMaestroProductos_Unidad').dxLookup({}).dxValidator({
                    validationGroup: ValidarGestionProductos,
                    validationRules: [{
                        type: "required",
                        message: "Campo Unidad requerido."
                    }]
                });
            }

            // Validar campo vacío
            if (Datos_Producto_IntIva == '' || Datos_Producto_IntIva == null) {
                $('#txtMaestroProductos_TarifaIva').dxLookup({}).dxValidator({
                    validationGroup: ValidarGestionProductos,
                    validationRules: [{
                        type: "required",
                        message: "Campo Tarifa IVA requerido."
                    }]
                });
            }

            // Validar campo vacío
            if (Datos_Producto_IntRetencion == '' || Datos_Producto_IntRetencion == null) {
                $('#txtMaestroProductos_TarifasRteFte').dxLookup({}).dxValidator({
                    validationGroup: ValidarGestionProductos,
                    validationRules: [{
                        type: "required",
                        message: "Campo Tarifa de retención en la fuente requerido."
                    }]
                });
            }

            // Validar campo vacío
            if (Datos_Producto_IntImpuesto1 == '' || Datos_Producto_IntImpuesto1 == null) {
                $('#txtMaestroProductos_TarifasImpuesto1').dxLookup({}).dxValidator({
                    validationGroup: ValidarGestionProductos,
                    validationRules: [{
                        type: "required",
                        message: "Campo Tarifa impuesto1 requerido."
                    }]
                });
            }

            // Validar campo vacío
            if (Datos_Producto_IntImpuesto2 == '' || Datos_Producto_IntImpuesto2 == null) {
                $('#txtMaestroProductos_TarifasImpuesto2').dxLookup({}).dxValidator({
                    validationGroup: ValidarGestionProductos,
                    validationRules: [{
                        type: "required",
                        message: "Campo Tarifa impuesto2 requerido."
                    }]
                });
            }

            // Validar campo vacío
            if (Datos_Producto_IntPrecioVenta == '' || Datos_Producto_IntPrecioVenta == null) {
                $('#txtMaestroProductos_PrecioVenta').dxNumberBox({}).dxValidator({
                    validationGroup: ValidarGestionProductos,
                    validationRules: [{
                        type: "required",
                        message: "Debe Indicar el precio o ingresar el valor cero(0)"
                    }]
                });
            }

            // Validar campo vacío
            if (Datos_Producto_IntAIU == '' || Datos_Producto_IntAIU == null) {
                $('#txtMaestroProductos_AIU').dxLookup({}).dxValidator({
                    validationGroup: ValidarGestionProductos,
                    validationRules: [
                    {
                        type: 'required',
                        message: 'AIU - bolsa requerida.'
                    },
                    ]
                });
            }

            // Validar campo vacio
            //if (txt_hgi_TarifaIva == '' || txt_hgi_TarifaIva == null) {
            //    Campo_Requerido_TarifaIva("ValidarGestionProductos");
            //}

            // Validar campo vacio
            //if (txt_hgi_TarifasRteFte == '' || txt_hgi_TarifasRteFte == null) {
            //    Campo_Requerido_TarifasRteFte("ValidarGestionProductos");
            //}

            // Validar campo vacio
            //if (txt_hgi_TarifaImpto1 == '' || txt_hgi_TarifaImpto1 == null) {
            //    Campo_Requerido_TarifaImpto1("ValidarGestionProductos");
            //}

            // Validar campo vacio
            //if (txt_hgi_TarifaImpto2 == '' || txt_hgi_TarifaImpto2 == null) {
            //    Campo_Requerido_TarifaImpto2("ValidarGestionProductos");
            //}

            if ($rootScope.Edicion >= 1) {

                // Validar campo vacío
                if (Datos_Producto_StrGrupo == '' || Datos_Producto_StrGrupo == null) {
                    $('#txtProductos_StrGrupo').dxLookup({}).dxValidator({
                        validationGroup: ValidarGestionProductos,
                        validationRules: [{
                            type: "required",
                            message: "Campo Grupo requerido."
                        }]
                    });
                }

                // Validar campo vacío
                if (Datos_Producto_StrLinea == '' || Datos_Producto_StrLinea == null) {
                    $('#txtProductos_StrLinea').dxLookup({}).dxValidator({
                        validationGroup: ValidarGestionProductos,
                        validationRules: [{
                            type: "required",
                            message: "Campo Linea requerido."
                        }]
                    });
                }

                // Validar campo vacío
                if (Datos_Producto_StrClase == '' || Datos_Producto_StrClase == null) {
                    $('#txtMaestroProductos_Clase').dxLookup({}).dxValidator({
                        validationGroup: ValidarGestionProductos,
                        validationRules: [{
                            type: "required",
                            message: "Campo Clase requerido."
                        }]
                    });
                }

                // Validar campo vacío
                if (Datos_Producto_StrTipo == '' || Datos_Producto_StrTipo == null) {
                    $('#txtMaestroProductos_Tipo').dxLookup({}).dxValidator({
                        validationGroup: ValidarGestionProductos,
                        validationRules: [{
                            type: "required",
                            message: "Campo Tipo requerido."
                        }]
                    });
                }

                // Validar campo vacío
                if (Datos_Producto_StrUndCompra == '' || Datos_Producto_StrUndCompra == null) {
                    $('#txtMaestroProductos_UnidadCompra').dxLookup({}).dxValidator({
                        validationGroup: ValidarGestionProductos,
                        validationRules: [{
                            type: "required",
                            message: "Campo Unidad requerido."
                        }]
                    });
                }

                // Validar campo vacío
                if (Datos_Producto_StrMoneda == '' || Datos_Producto_StrMoneda == null) {
                    $('#txtMaestroProductos_Moneda').dxLookup({}).dxValidator({
                        validationGroup: ValidarGestionProductos,
                        validationRules: [{
                            type: "required",
                            message: "Campo Moneda requerido."
                        }]
                    });
                }

                // Validar campo vacío
                if (Datos_Producto_StrProveedor == '' || Datos_Producto_StrProveedor == null) {
                    $('#txtMaestroProductos_Proveedor').dxLookup({}).dxValidator({
                        validationGroup: ValidarGestionProductos,
                        validationRules: [{
                            type: "required",
                            message: "Campo Proveedor requerido."
                        }]
                    });
                }

                // Validar campo vacio
                //if (txt_hgi_Clase == '' || txt_hgi_Clase == null) {
                //    Campo_Requerido_Clase("ValidarGestionProductos");
                //}

                // Validar campo vacio
                //if (txt_hgi_Tipo == '' || txt_hgi_Tipo == null) {
                //    Campo_Requerido_Tipo("ValidarGestionProductos");
                //}

                // Validar campo vacio
                //if (txt_hgi_Moneda == '' || txt_hgi_Moneda == null) {
                //    Campo_Requerido_Moneda("ValidarGestionProductos");
                //}

                // Validar campo vacio
                //if (txt_hgi_Proveedor == '' || txt_hgi_Proveedor == null) {
                //    Campo_Requerido_Proveedor("ValidarGestionProductos");
                //}
            }

            if ($rootScope.Edicion > 1) {
                // Validar campo vacío
                if (Datos_Producto_IntPorcentajeDscto1 == '' || Datos_Producto_IntPorcentajeDscto1 == null) {
                    $('#txtMaestroProductos_Descuento1').dxNumberBox({}).dxValidator({
                        validationGroup: ValidarGestionProductos,
                        validationRules: [{
                            type: "required",
                            message: "Debe Indicar el valor del descuento o ingresar el valor cero(0)"
                        }]
                    });
                }

                // Validar campo vacío
                if (Datos_Producto_IntCapturaCantidad == '' || Datos_Producto_IntCapturaCantidad == null) {
                    $('#txtMaestroProductos_Captura').dxLookup({}).dxValidator({
                        validationGroup: ValidarGestionProductos,
                        validationRules: [
                        {
                            type: 'required',
                            message: 'Captura requerida.'
                        },
                        ]
                    });
                }

            }
            var result = e.validationGroup.validate();
            if (result.isValid) {
                GuardarProducto();
            }
        }
    });

    //Guardar Producto
    function GuardarProducto() {
        //Nuevo
        if (Proceso == "Nuevo") {

            ObjProducto = $rootScope.convertir_producto_a_Servicio();

            //var existe_producto = MaestroExiste(AlmacenProductos, "StrIdProducto", "StrDescripcion", Datos_Producto_StrIdProducto);
            var existe_producto = MaestroExiste_v2(AlmacenProductos, "StrIdProducto", Datos_Producto_StrIdProducto, 'Productos')
            console.log(Datos_Producto_StrIdProducto)

            if (!existe_producto) {
                SrvProductos.Guardar(ObjProducto).then(function (data) {

                    NuevoProducto = $rootScope.convertir_producto_a_formulario(data.Datos);

                    CodigoProductoGlobal = data.Datos.IdSeguridad;
                    $rootScope.CargarProducto(NuevoProducto);
                    FocoRegistro(data.Datos.IdSeguridad);

                    //$("#PnlGridProducctos").show();
                    //$("#PnlGestionProducctos").hide();
                    //LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');

                    DevExpress.ui.notify("Registro almacenado correctamente.", 'success', 3000);

                    if ($rootScope.Edicion >= 1) {
                        $rootScope.editarProducto(data.Datos);
                    } else {
                        ProductosIrAConsulta();
                    }
                }, function (response) {
                    $('#txtStrIdProducto').focus();
                });
            }
        }
        //Editar
        if (Proceso == "Editar") {

            ObjProducto = $rootScope.convertir_producto_a_Servicio();

            SrvProductos.Editar(ObjProducto, CodigoProductoGlobal).then(function (data) {

                ProductoActualizado = $rootScope.convertir_producto_a_formulario(data.Datos);

                //Si solo cambio datos del Producto, entonces solo hacemos update
                AlmacenProductos.push([{
                    type: "update",
                    key: data.Datos.StrIdProducto,
                    data: ProductoActualizado
                }]);

                limpiarProducto();
                FocoRegistro(data.Datos.StrIdProducto);

                //$("#PnlGridProducctos").show();
                //$("#PnlGestionProducctos").hide();
                //LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
                DevExpress.ui.notify("Registro almacenado correctamente.", 'success', 3000);

                ProductosIrAConsulta();

            }, function (response) {
                $('#txtStrIdProducto').focus();
            });
        }
    }

    function FocoRegistro(registro) {
        setTimeout(function () {
            $("#gridProductos").dxDataGrid({ focusedRowKey: registro });
        }, 500);
    }

    //Nuevo
    $rootScope.nuevoProducto = function () {
        limpiarProducto();
        Proceso = "Nuevo";

        $('input[accesskey="StrIdProducto"]').attr('id', 'txtStrIdProducto');
        setTimeout(function () {
            $('#txtStrIdProducto').focus();
        }, 500);

        $("#Tab_Maestro_Productos_General_link").addClass("active");
        $("#Tab_Maestro_Productos_General_link").click();

        $("#Tab_Maestro_Productos_Presentacion_link").show();
        $("#Tab_Maestro_Productos_Presentacion_link").removeClass("active");
        $("#gridProductosPresentacion").hide();

        $("#Tab_Maestro_Productos_Control_link").hide();
        $("#Tab_Maestro_Productos_Control_link").removeClass("active");

        $("#Tab_Maestro_Productos_Parametros_link").hide();
        $("#Tab_Maestro_Productos_Parametros_link").removeClass("active");

        $("#Tab_Maestro_Productos_Movimientos_link").hide();
        $("#Tab_Maestro_Productos_Movimientos_link").removeClass("active");

        $("#Tab_Maestro_Productos_Proveedores_link").hide();
        $("#Tab_Maestro_Productos_Proveedores_link").removeClass("active");
    }

    //Editar
    $rootScope.editarProducto = function (data, solo_ver) {

        //Se agrega este proceso para validar si el usuario le dio ver o editar
        if (solo_ver == undefined) {
            solo_ver = false;
        }
        //Se agrega validacion para bloquear listas genericas y grids al ver 
        if (solo_ver == true) {
            function ConsultarPresentacion(idProducto) {

                $("#gridProductosPresentacion").dxDataGrid({
                    dataSource: DevExpress.data.AspNet.createStore({
                        key: 'IdSeguridad',
                        loadUrl: sessionStorage.getItem("RutaServicios") + '/api/Presentacion/ConsultarNew',
                        insertUrl: sessionStorage.getItem("RutaServicios") + 'api/Presentacion/Insertar?param_filtro=' + idProducto,
                        updateUrl: sessionStorage.getItem("RutaServicios") + 'api/Presentacion/ActualizarNew',
                        deleteUrl: sessionStorage.getItem("RutaServicios") + 'api/Presentacion/Eliminar',
                        onBeforeSend: function (method, ajaxOptions) {

                            ajaxOptions.data.filter = "['StrProducto','" + idProducto + "']"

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
                        allowUpdating: false,
                        allowAdding: false,
                        allowDeleting: false,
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
                    onToolbarPreparing: function (e) {
                        var dataGrid = e.component;

                        e.toolbarOptions.items.unshift({
                            location: "after",
                            widget: "dxButton",
                            options: {
                                icon: "refresh", elementAttr: { title: "Actualizar" },
                                onClick: function () {
                                    $("#gridProductosPresentacion").dxDataGrid("instance").refresh();
                                }
                            }
                        })
                    },
                    columns: [
                        {
                            caption: 'StrProducto',
                            dataField: 'StrProducto',
                            visible: false
                        },
                        {
                            caption: 'Unidad',
                            dataField: 'StrUnidad',
                            lookup: {
                                dataSource: DevExpress.data.AspNet.createStore({
                                    key: 'StrIdUnidad',
                                    loadUrl: sessionStorage.getItem("RutaServicios") + '/api/Unidades/ObtenerLista',
                                    onBeforeSend(method, ajaxOptions) {
                                        ajaxOptions.headers = {
                                            'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                                        };
                                    },
                                }),
                                valueExpr: 'StrIdUnidad',
                                displayExpr: 'StrDescripcion',
                                searchExpr: ['StrIdUnidad', 'StrDescripcion']
                            },
                            validationRules: [{
                                type: 'required',
                                message: 'Este campo es requerido',
                            }],
                        },
	                    {
	                        caption: 'Cantidad',
	                        dataField: 'IntCantidad',
	                        format: {
	                            type: "fixedPoint",
	                            precision: ptro_gen_porcentaje_decimales,
	                        },
	                        editorOptions: {
	                            format: {
	                                type: "fixedPoint",
	                                precision: ptro_gen_porcentaje_decimales,
	                            }
	                        },
	                        validationRules: [{
	                            type: 'required',
	                            message: 'Este campo es requerido',
	                        }],
	                    },
	                    {
	                        caption: 'Precio 1',
	                        dataField: 'IntPrecio1',
	                        format: {
	                            type: "fixedPoint",
	                            precision: ptro_gen_porcentaje_decimales,
	                        },
	                        editorOptions: {
	                            format: {
	                                type: "fixedPoint",
	                                precision: ptro_gen_porcentaje_decimales,
	                            }
	                        },
	                        validationRules: [{
	                            type: 'required',
	                            message: 'Este campo es requerido',
	                        }],
	                    },
                        {
                            caption: 'Precio 2',
                            dataField: 'IntPrecio2',
                            format: {
                                type: "fixedPoint",
                                precision: ptro_gen_porcentaje_decimales,
                            },
                            editorOptions: {
                                format: {
                                    type: "fixedPoint",
                                    precision: ptro_gen_porcentaje_decimales,
                                }
                            },
                            validationRules: [{
                                type: 'required',
                                message: 'Este campo es requerido',
                            }],
                        },
                        {
                            caption: 'Precio 3',
                            dataField: 'IntPrecio3',
                            format: {
                                type: "fixedPoint",
                                precision: ptro_gen_porcentaje_decimales,
                            },
                            editorOptions: {
                                format: {
                                    type: "fixedPoint",
                                    precision: ptro_gen_porcentaje_decimales,
                                }
                            },
                            validationRules: [{
                                type: 'required',
                                message: 'Este campo es requerido',
                            }],
                        },
                        {
                            caption: 'Precio 4',
                            dataField: 'IntPrecio4',
                            format: {
                                type: "fixedPoint",
                                precision: ptro_gen_porcentaje_decimales,
                            },
                            editorOptions: {
                                format: {
                                    type: "fixedPoint",
                                    precision: ptro_gen_porcentaje_decimales,
                                }
                            },
                            validationRules: [{
                                type: 'required',
                                message: 'Este campo es requerido',
                            }],
                        },
                        {
                            caption: 'Precio 5',
                            dataField: 'IntPrecio5',
                            format: {
                                type: "fixedPoint",
                                precision: ptro_gen_porcentaje_decimales,
                            },
                            editorOptions: {
                                format: {
                                    type: "fixedPoint",
                                    precision: ptro_gen_porcentaje_decimales,
                                }
                            },
                            validationRules: [{
                                type: 'required',
                                message: 'Este campo es requerido',
                            }],
                        },
                        {
                            caption: 'Precio 6',
                            dataField: 'IntPrecio6',
                            format: {
                                type: "fixedPoint",
                                precision: ptro_gen_porcentaje_decimales,
                            },
                            editorOptions: {
                                format: {
                                    type: "fixedPoint",
                                    precision: ptro_gen_porcentaje_decimales,
                                }
                            },
                            validationRules: [{
                                type: 'required',
                                message: 'Este campo es requerido',
                            }],
                        },
                        {
                            caption: 'Precio 7',
                            dataField: 'IntPrecio7',
                            format: {
                                type: "fixedPoint",
                                precision: ptro_gen_porcentaje_decimales,
                            },
                            editorOptions: {
                                format: {
                                    type: "fixedPoint",
                                    precision: ptro_gen_porcentaje_decimales,
                                }
                            },
                            validationRules: [{
                                type: 'required',
                                message: 'Este campo es requerido',
                            }],
                        },
                        {
                            caption: 'Precio 8',
                            dataField: 'IntPrecio8',
                            format: {
                                type: "fixedPoint",
                                precision: ptro_gen_porcentaje_decimales,
                            },
                            editorOptions: {
                                format: {
                                    type: "fixedPoint",
                                    precision: ptro_gen_porcentaje_decimales,
                                }
                            },
                            validationRules: [{
                                type: 'required',
                                message: 'Este campo es requerido',
                            }],
                        },


                    ]
                });
            }

            function ConsultarLotes(idProducto, ver_control_lote, ver_control_talla, ver_control_color, ver_control_fechav, ver_control_factor) {

                $("#gridProductosLotes").dxDataGrid({
                    dataSource: DevExpress.data.AspNet.createStore({
                        key: 'IdSeguridad',
                        loadUrl: sessionStorage.getItem("RutaServicios") + '/api/Lotes/ConsultarNew',
                        insertUrl: sessionStorage.getItem("RutaServicios") + 'api/Lotes/Insertar?param_filtro=' + idProducto,
                        updateUrl: sessionStorage.getItem("RutaServicios") + 'api/Lotes/ActualizarNew',
                        deleteUrl: sessionStorage.getItem("RutaServicios") + 'api/Lotes/Eliminar',
                        onBeforeSend: function (method, ajaxOptions) {

                            ajaxOptions.data.filter = "['StrProducto','" + idProducto + "']"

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
                        allowUpdating: false,
                        allowAdding: false,
                        allowDeleting: false,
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
                    onToolbarPreparing: function (e) {
                        var dataGrid = e.component;

                        e.toolbarOptions.items.unshift({
                            location: "after",
                            widget: "dxButton",
                            options: {
                                icon: "refresh", elementAttr: { title: "Actualizar" },
                                onClick: function () {
                                    $("#gridProductosLotes").dxDataGrid("instance").refresh();
                                }
                            }
                        })
                    },

                    columns: [
                        {
                            caption: 'StrProducto',
                            dataField: 'StrProducto',
                            visible: false
                        },
                        {
                            caption: ptro_gen_StrNombreLote,
                            dataField: 'StrLote',
                            visible: ver_control_lote,
                        },
	                    {
	                        caption: ptro_gen_StrInvDesTalla,
	                        dataField: 'StrTalla',
	                        visible: ver_control_talla,
	                        lookup: {
	                            dataSource: DevExpress.data.AspNet.createStore({
	                                key: 'StrIdTalla',
	                                loadUrl: sessionStorage.getItem("RutaServicios") + '/api/Tallas/ConsultarNew?valida_permiso=false',
	                                onBeforeSend(method, ajaxOptions) {
	                                    ajaxOptions.headers = {
	                                        'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
	                                    };
	                                },
	                            }),
	                            valueExpr: 'StrIdTalla',
	                            displayExpr: 'StrDescripcion',
	                            searchExpr: ['StrIdTalla', 'StrDescripcion']
	                        },
	                    },
	                    {
	                        caption: ptro_gen_StrInvDesColor,
	                        dataField: 'StrColor',
	                        visible: ver_control_color,
	                        lookup: {
	                            dataSource: DevExpress.data.AspNet.createStore({
	                                key: 'StrIdColor',
	                                loadUrl: sessionStorage.getItem("RutaServicios") + '/api/Colores/ConsultarNew?valida_permiso=false',
	                                onBeforeSend(method, ajaxOptions) {
	                                    ajaxOptions.headers = {
	                                        'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
	                                    };
	                                },
	                            }),
	                            valueExpr: 'StrIdColor',
	                            displayExpr: 'StrDescripcion',
	                            searchExpr: ['StrIdColor', 'StrDescripcion']
	                        },
	                    },
                        {
                            caption: 'Precio',
                            dataField: 'IntPrecio',
                            format: {
                                type: "fixedPoint",
                                precision: ptro_gen_porcentaje_decimales,
                            },
                            editorOptions: {
                                format: {
                                    type: "fixedPoint",
                                    precision: ptro_gen_porcentaje_decimales,
                                }
                            },
                            validationRules: [{
                                type: 'required',
                                message: 'Este campo es requerido',
                            }],
                        },
                        {
                            caption: 'Estado',
                            dataField: 'IntEstado',
                            value: 0,
                            dataType: 'boolean',
                        },
                        {
                            caption: 'Producción',
                            dataField: 'DatProduccion',
                            dataType: 'date',
                            format: "yyyy-MM-dd",
                        },
                        {
                            caption: 'Desc. Máximo',
                            dataField: 'IntDescuentoMax',
                            format: {
                                type: "percent",
                                precision: ptro_gen_porcentaje_decimales,
                            },
                            editorOptions: {
                                format: {
                                    type: "percent",
                                    precision: ptro_gen_porcentaje_decimales,
                                }
                            },
                        },
                        {
                            caption: 'EAN',
                            dataField: 'StrEAN'
                        },
                        {
                            caption: 'SKU',
                            dataField: 'StrSKU'
                        },
                        {
                            caption: 'Vence',
                            dataField: 'DatVencimiento',
                            visible: ver_control_fechav,
                            dataType: 'date',
                            format: "yyyy-MM-dd",
                        },
                        {
                            caption: 'Factor',
                            dataField: 'IntFactor',
                            visible: ver_control_factor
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
                            caption: 'StrDescripcion',
                            dataField: 'StrDescripcion',
                            visible: false
                        },
                        {
                            caption: 'StrUbicacion',
                            dataField: 'StrUbicacion',
                            visible: false
                        },
                        {
                            caption: 'StrUltUbicacion',
                            dataField: 'StrUltUbicacion',
                            visible: false
                        },
                        {
                            caption: 'StrUsuarioUbico',
                            dataField: 'StrUsuarioUbico',
                            visible: false
                        },
                        {
                            caption: 'IntPeso',
                            dataField: 'IntPeso',
                            dataType: 'number',
                            visible: false
                        },
                        {
                            caption: 'IntId',
                            dataField: 'IntId',
                            visible: false
                        },
                        {
                            caption: 'IntDias',
                            dataField: 'IntDias',
                            visible: false
                        },
                        {
                            caption: 'IntCotizacion',
                            dataField: 'IntCotizacion',
                            visible: false
                        },
                        {
                            caption: 'IntProceso',
                            dataField: 'IntProceso',
                            visible: false
                        }

                    ]
                });
            }

            function ConsultarProductosProveedor(parametro_filtro) {
                //Agregar = data.Ingresar;
                //Editar = data.Editar;
                //Eliminar = data.Eliminar;
                //data = data.Datos;
                //ProductosTercero = data;
                //$rootScope.CargarProductosProveedor(ProductosTercero);

                //ConsecutivoProductoProveedor = 0, Producto_Proveedor_Indice = 100;

                //Gird Productos Tercero
                $("#gridProductosProveedores").dxDataGrid({
                    dataSource: DevExpress.data.AspNet.createStore({
                        key: 'IdSeguridad',
                        loadUrl: sessionStorage.getItem("RutaServicios") + 'api/ProductosTercero/ConsultarNew',
                        insertUrl: sessionStorage.getItem("RutaServicios") + 'api/ProductosTercero/Insertar?param_filtro=' + parametro_filtro,
                        updateUrl: sessionStorage.getItem("RutaServicios") + 'api/ProductosTercero/ActualizarNew',
                        deleteUrl: sessionStorage.getItem("RutaServicios") + 'api/ProductosTercero/Eliminar',
                        onBeforeSend: function (method, ajaxOptions) {

                            ajaxOptions.data.filter = "['StrProducto','" + parametro_filtro + "']"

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
                        allowUpdating: false,
                        allowAdding: false,
                        allowDeleting: false,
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
                    onToolbarPreparing: function (e) {
                        var dataGrid = e.component;

                        e.toolbarOptions.items.unshift({
                            location: "after",
                            widget: "dxButton",
                            options: {
                                icon: "refresh", elementAttr: { title: "Actualizar" },
                                onClick: function () {
                                    $("#gridProductosProveedores").dxDataGrid("instance").refresh();
                                }
                            }
                        })
                    },
                    columns: [
                    {
                        caption: "Tercero",
                        dataField: "StrTercero",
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
                        caption: 'Precio',
                        dataField: 'IntPrecio',
                        format: {
                            type: "fixedPoint",
                            precision: ptro_gen_porcentaje_decimales,
                        },
                        editorOptions: {
                            format: {
                                type: "fixedPoint",
                                precision: ptro_gen_porcentaje_decimales,
                            }
                        },
                        validationRules: [{
                            type: 'required',
                            message: 'Este campo es requerido',
                        }],
                    },
                    {
                        caption: 'Moneda',
                        dataField: 'StrMoneda',
                        validationRules: [{
                            type: 'required',
                            message: 'Este campo es requerido',
                        }],
                    },
                    {
                        caption: 'Ref Tercero',
                        dataField: 'StrRefTercero',
                        validationRules: [{
                            type: 'required',
                            message: 'Este campo es requerido',
                        }],
                    },
                    ////Botón Eliminar
                    //{
                    //    caption: "",
                    //    width: '5%',
                    //    cellTemplate: function (container, options) {
                    //        $("<div>").append(
                    //				$('<a style="display: inline-block; margin-top:10px;" title="Eliminar" class="dx-link dx-link-delete dx-icon-trash"></a>;').dxButton({
                    //				    onClick: function () {
                    //				        LoadSwalConfirm('error', 'Proceso', '¿Desea eliminar el item ?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', EliminarProductoProveedor, options.data.IdSeguridad);
                    //				    }
                    //				}).removeClass("dx-button dx-button-normal dx-widget")).append($("")).appendTo(container);
                    //    }
                    //},
                    ////Botón
                    //{
                    //    caption: "",
                    //    width: '5%',
                    //    cellTemplate: function (container, options) {
                    //        $("<div id='txtproducto_proveedor_Boton_" + ConsecutivoProductoProveedor + "' style='display:none;'></div>").dxButton({
                    //            icon: "check",
                    //            type: "success",
                    //            tabIndex: Producto_Proveedor_Indice + 1,
                    //            name: "txtproducto_proveedor_Boton" + ConsecutivoProductoProveedor,
                    //            id: "txtproducto_proveedor_Boton" + ConsecutivoProductoProveedor,
                    //            validationGroup: "ValidarGestionProductoProveedor_" + ConsecutivoProductoProveedor,
                    //            inputAttr: {
                    //                id: "txtproducto_proveedor_Boton" + ConsecutivoProductoProveedor,
                    //                style: "width: 100%; text-align:center;",
                    //            },
                    //            accessKey: "No",
                    //            onClick: function (e) {
                    //                var result = e.validationGroup.validate();
                    //                if (result.isValid) {
                    //                    GestionarProductoProveedor(options.data, (options.row.rowIndex + 1));
                    //                } else {
                    //                    DevExpress.ui.notify("Debe validar los campos que estan en color rojo para poder guardar", 'error', 3000);
                    //                }
                    //            },
                    //            onContentReady: function (e) {
                    //                setTimeout(function () {
                    //                    $("#txtproducto_proveedor_Boton_" + (options.row.rowIndex + 1)).hide();
                    //                }, 200);
                    //            }
                    //        }).appendTo(container);
                    //    }
                    //}
                    ]
                });
                //$("#gridProductosProveedores").dxDataGrid("instance").refresh();
            }
        } else {
            function ConsultarPresentacion(idProducto) {

                $("#gridProductosPresentacion").dxDataGrid({
                    dataSource: DevExpress.data.AspNet.createStore({
                        key: 'IdSeguridad',
                        loadUrl: sessionStorage.getItem("RutaServicios") + '/api/Presentacion/ConsultarNew',
                        insertUrl: sessionStorage.getItem("RutaServicios") + 'api/Presentacion/Insertar?param_filtro=' + idProducto,
                        updateUrl: sessionStorage.getItem("RutaServicios") + 'api/Presentacion/ActualizarNew',
                        deleteUrl: sessionStorage.getItem("RutaServicios") + 'api/Presentacion/Eliminar',
                        onBeforeSend: function (method, ajaxOptions) {

                            ajaxOptions.data.filter = "['StrProducto','" + idProducto + "']"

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
                        $("#gridProductosPresentacion").dxDataGrid({ focusedRowKey: "" });
                        DevExpress.ui.notify("Registro guardado", 'success', 3000);
                    },

                    //Actualizar
                    onRowUpdating: function (e) {
                        DevExpress.ui.notify("Registro actualizado", 'success', 3000);
                        if (e.newData.IntEstado != undefined) {
                            if (e.newData.IntEstado != true) {
                                e.newData.IntEstado = 0;
                            } else {
                                e.newData.IntEstado = 1;
                            }
                        }
                    },

                    //Eliminar
                    onRowRemoved: function (e) {
                        DevExpress.ui.notify("Registro eliminado con éxito", 'success', 3000);
                    },

                    onEditorPreparing: function (e) {
                        if (e.parentType === 'dataRow' && e.dataField === 'StrUnidad') {
                            if (!e.row.isNewRow)
                                e.editorOptions.disabled = true;
                        }
                    },

                    onToolbarPreparing: function (e) {
                        var dataGrid = e.component;

                        e.toolbarOptions.items.unshift({
                            location: "after",
                            widget: "dxButton",
                            options: {
                                icon: "refresh", elementAttr: {
                                    title: "Actualizar"
                                },
                                onClick: function () {
                                    $("#gridProductosPresentacion").dxDataGrid("instance").refresh();
                                }
                            }
                        })
                    },
                    columns: [
                {
                    caption: 'StrProducto',
                    dataField: 'StrProducto',
                    visible: false
                },
            {
                caption: 'Unidad',
                dataField: 'StrUnidad',
                lookup: {
                    dataSource: DevExpress.data.AspNet.createStore({
                        key: 'StrIdUnidad',
                        loadUrl: sessionStorage.getItem("RutaServicios") + '/api/Unidades/ObtenerLista',
                        onBeforeSend(method, ajaxOptions) {
                            ajaxOptions.headers = {
                                'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                            };
                        },
                    }),
                    valueExpr: 'StrIdUnidad',
                    displayExpr: 'StrDescripcion',
                    searchExpr: ['StrIdUnidad', 'StrDescripcion']
                },
                validationRules: [{
                    type: 'required',
                    message: 'Este campo es requerido',
                }],
            },
            {
                caption: 'Cantidad',
                dataField: 'IntCantidad',
                format: {
                    type: "fixedPoint",
                    precision: ptro_gen_porcentaje_decimales,
                },
                editorOptions: {
                    format: {
                        type: "fixedPoint",
                        precision: ptro_gen_porcentaje_decimales,
                    }
                },
                validationRules: [{
                    type: 'required',
                    message: 'Este campo es requerido',
                }],
            },
                            {
                                caption: 'Precio 1',
                                dataField: 'IntPrecio1',
                                format: {
                                    type: "fixedPoint",
                                    precision: ptro_gen_porcentaje_decimales,
                                },
                                editorOptions: {
                                    format: {
                                        type: "fixedPoint",
                                        precision: ptro_gen_porcentaje_decimales,
                                    }
                                },
                                validationRules: [{
                                    type: 'required',
                                    message: 'Este campo es requerido',
                                }],
                            },
                {
                    caption: 'Precio 2',
                    dataField: 'IntPrecio2',
                    format: {
                        type: "fixedPoint",
                        precision: ptro_gen_porcentaje_decimales,
                    },
                    editorOptions: {
                        format: {
                            type: "fixedPoint",
                            precision: ptro_gen_porcentaje_decimales,
                        }
                    },
                    validationRules: [{
                        type: 'required',
                        message: 'Este campo es requerido',
                    }],
                },
                            {
                                caption: 'Precio 3',
                                dataField: 'IntPrecio3',
                                format: {
                                    type: "fixedPoint",
                                    precision: ptro_gen_porcentaje_decimales,
                                },
                                editorOptions: {
                                    format: {
                                        type: "fixedPoint",
                                        precision: ptro_gen_porcentaje_decimales,
                                    }
                                },
                                validationRules: [{
                                    type: 'required',
                                    message: 'Este campo es requerido',
                                }],
                            },
                {
                    caption: 'Precio 4',
                    dataField: 'IntPrecio4',
                    format: {
                        type: "fixedPoint",
                        precision: ptro_gen_porcentaje_decimales,
                    },
                    editorOptions: {
                        format: {
                            type: "fixedPoint",
                            precision: ptro_gen_porcentaje_decimales,
                        }
                    },
                    validationRules: [{
                        type: 'required',
                        message: 'Este campo es requerido',
                    }],
                },
            {
                caption: 'Precio 5',
                dataField: 'IntPrecio5',
                format: {
                    type: "fixedPoint",
                    precision: ptro_gen_porcentaje_decimales,
                },
                editorOptions: {
                    format: {
                        type: "fixedPoint",
                        precision: ptro_gen_porcentaje_decimales,
                    }
                },
                validationRules: [{
                    type: 'required',
                    message: 'Este campo es requerido',
                }],
            },
            {
                caption: 'Precio 6',
                dataField: 'IntPrecio6',
                format: {
                    type: "fixedPoint",
                    precision: ptro_gen_porcentaje_decimales,
                },
                editorOptions: {
                    format: {
                        type: "fixedPoint",
                        precision: ptro_gen_porcentaje_decimales,
                    }
                },
                validationRules: [{
                    type: 'required',
                    message: 'Este campo es requerido',
                }],
            },
                        {
                            caption: 'Precio 7',
                            dataField: 'IntPrecio7',
                            format: {
                                type: "fixedPoint",
                                precision: ptro_gen_porcentaje_decimales,
                            },
                            editorOptions: {
                                format: {
                                    type: "fixedPoint",
                                    precision: ptro_gen_porcentaje_decimales,
                                }
                            },
                            validationRules: [{
                                type: 'required',
                                message: 'Este campo es requerido',
                            }],
                        },
                    {
                        caption: 'Precio 8',
                        dataField: 'IntPrecio8',
                        format: {
                            type: "fixedPoint",
                            precision: ptro_gen_porcentaje_decimales,
                        },
                        editorOptions: {
                            format: {
                                type: "fixedPoint",
                                precision: ptro_gen_porcentaje_decimales,
                            }
                        },
                        validationRules: [{
                            type: 'required',
                            message: 'Este campo es requerido',
                        }],
                    },


                    ]
                });
            }

            function ConsultarLotes(idProducto, ver_control_lote, ver_control_talla, ver_control_color, ver_control_fechav, ver_control_factor) {

                $("#gridProductosLotes").dxDataGrid({
                    dataSource: DevExpress.data.AspNet.createStore({
                        key: 'IdSeguridad',
                        loadUrl: sessionStorage.getItem("RutaServicios") + '/api/Lotes/ConsultarNew',
                        insertUrl: sessionStorage.getItem("RutaServicios") + 'api/Lotes/Insertar?param_filtro=' + idProducto,
                        updateUrl: sessionStorage.getItem("RutaServicios") + 'api/Lotes/ActualizarNew',
                        deleteUrl: sessionStorage.getItem("RutaServicios") + 'api/Lotes/Eliminar',
                        onBeforeSend: function (method, ajaxOptions) {

                            ajaxOptions.data.filter = "['StrProducto','" + idProducto + "']"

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
                    // Insertar
                    onRowInserting: function (e) {
                        $("#gridProductosLotes").dxDataGrid({ focusedRowKey: "" });
                        var rows = $('#gridProductosLotes').dxDataGrid('instance').getVisibleRows();
                        if (rows.length != 1) {
                            DevExpress.ui.notify("Registro guardado", 'success', 3000);
                        }

                        if (e.data.IntEstado != true) {
                            e.data.IntEstado = 0;
                        } else {
                            e.data.IntEstado = 1;
                        }

                    },

                    //Actualizar
                    onRowUpdating: function (e) {
                        DevExpress.ui.notify("Registro actualizado", 'success', 3000);
                        //console.log(e.newData.IntEstado)
                        if (e.newData.IntEstado != undefined) {
                            if (e.newData.IntEstado != true) {
                                e.newData.IntEstado = 0;
                            } else {
                                e.newData.IntEstado = 1;
                            }
                        }
                    },

                    //Eliminar
                    onRowRemoved: function (e) {
                        DevExpress.ui.notify("Registro eliminado con éxito", 'success', 3000);
                        var rows = $('#gridProductosLotes').dxDataGrid('instance').getVisibleRows();
                        if (rows.length == 0) {
                            $('#gridProductosLotes').dxDataGrid('instance').addRow();
                        }
                    },

                    onInitNewRow: function (e) {
                        var rows = $('#gridProductosLotes').dxDataGrid('instance').getVisibleRows();
                        if (rows.length == 0) {
                            e.data = {
                                StrLote: '0',
                                StrTalla: '0',
                                StrColor: '0',
                                IntPrecio: 0,
                                IntOrden: 0
                            }

                            setTimeout(function () {
                                $('#gridProductosLotes').dxDataGrid('instance').saveEditData()
                            }, 200);

                        }
                    },

                    onEditorPreparing(e) {
                        if (e.parentType === 'dataRow' && e.dataField === "StrLote") {
                            $('#gridProductosLotes').dxDataGrid('instance').columnOption('StrLote', 'validationRules', [{ type: 'required', message: 'Este campo es requerido' }]);
                        }

                        if (e.parentType === 'dataRow' && e.dataField === "StrTalla") {
                            $('#gridProductosLotes').dxDataGrid('instance').columnOption('StrTalla', 'validationRules', [{ type: 'required', message: 'Este campo es requerido' }]);
                        }

                        if (e.parentType === 'dataRow' && e.dataField === "StrColor") {
                            $('#gridProductosLotes').dxDataGrid('instance').columnOption('StrColor', 'validationRules', [{ type: 'required', message: 'Este campo es requerido' }]);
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
                                    $("#gridProductosLotes").dxDataGrid("instance").refresh();
                                }
                            }
                        })
                    },

                    columns: [
                        {
                            caption: 'StrProducto',
                            dataField: 'StrProducto',
                            visible: false
                        },
                        {
                            caption: ptro_gen_StrNombreLote,
                            dataField: 'StrLote',
                            visible: ver_control_lote,
                        },
                        {
                            caption: ptro_gen_StrInvDesTalla,
                            dataField: 'StrTalla',
                            visible: ver_control_talla,
                            lookup: {
                                dataSource: DevExpress.data.AspNet.createStore({
                                    key: 'StrIdTalla',
                                    loadUrl: sessionStorage.getItem("RutaServicios") + '/api/Tallas/ConsultarNew?valida_permiso=false',
                                    onBeforeSend(method, ajaxOptions) {
                                        ajaxOptions.headers = {
                                            'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                                        };
                                    },
                                }),
                                valueExpr: 'StrIdTalla',
                                displayExpr: 'StrDescripcion',
                                searchExpr: ['StrIdTalla', 'StrDescripcion']
                            },
                        },
                        {
                            caption: ptro_gen_StrInvDesColor,
                            dataField: 'StrColor',
                            visible: ver_control_color,
                            lookup: {
                                dataSource: DevExpress.data.AspNet.createStore({
                                    key: 'StrIdColor',
                                    loadUrl: sessionStorage.getItem("RutaServicios") + '/api/Colores/ConsultarNew?valida_permiso=false',
                                    onBeforeSend(method, ajaxOptions) {
                                        ajaxOptions.headers = {
                                            'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                                        };
                                    },
                                }),
                                valueExpr: 'StrIdColor',
                                displayExpr: 'StrDescripcion',
                                searchExpr: ['StrIdColor', 'StrDescripcion']
                            },
                        },
                        {
                            caption: 'Precio',
                            dataField: 'IntPrecio',
                            format: {
                                type: "fixedPoint",
                                precision: ptro_gen_porcentaje_decimales,
                            },
                            editorOptions: {
                                format: {
                                    type: "fixedPoint",
                                    precision: ptro_gen_porcentaje_decimales,
                                }
                            },
                            validationRules: [{
                                type: 'required',
                                message: 'Este campo es requerido',
                            }],
                        },
                        {
                            caption: 'Estado',
                            dataField: 'IntEstado',
                            value: 0,
                            dataType: 'boolean',
                        },
                        {
                            caption: 'Producción',
                            dataField: 'DatProduccion',
                            dataType: 'date',
                            format: "yyyy-MM-dd",
                        },
                        {
                            caption: 'Desc. Máximo',
                            dataField: 'IntDescuentoMax',
                            format: {
                                type: "percent",
                                precision: ptro_gen_porcentaje_decimales,
                            },
                            editorOptions: {
                                format: {
                                    type: "percent",
                                    precision: ptro_gen_porcentaje_decimales,
                                }
                            },
                        },
                        {
                            caption: 'EAN',
                            dataField: 'StrEAN'
                        },
                        {
                            caption: 'SKU',
                            dataField: 'StrSKU'
                        },
                        {
                            caption: 'Vence',
                            dataField: 'DatVencimiento',
                            visible: ver_control_fechav,
                            dataType: 'date',
                            format: "yyyy-MM-dd",
                        },
                        {
                            caption: 'Factor',
                            dataField: 'IntFactor',
                            visible: ver_control_factor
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
                            caption: 'StrDescripcion',
                            dataField: 'StrDescripcion',
                            visible: false
                        },
                        {
                            caption: 'StrUbicacion',
                            dataField: 'StrUbicacion',
                            visible: false
                        },
                        {
                            caption: 'StrUltUbicacion',
                            dataField: 'StrUltUbicacion',
                            visible: false
                        },
                        {
                            caption: 'StrUsuarioUbico',
                            dataField: 'StrUsuarioUbico',
                            visible: false
                        },
                        {
                            caption: 'IntPeso',
                            dataField: 'IntPeso',
                            dataType: 'number',
                            visible: false
                        },
                        {
                            caption: 'IntId',
                            dataField: 'IntId',
                            visible: false
                        },
                        {
                            caption: 'IntDias',
                            dataField: 'IntDias',
                            visible: false
                        },
                        {
                            caption: 'IntCotizacion',
                            dataField: 'IntCotizacion',
                            visible: false
                        },
                        {
                            caption: 'IntProceso',
                            dataField: 'IntProceso',
                            visible: false
                        }

                    ]
                });
            }

            function ConsultarProductosProveedor(parametro_filtro) {
                //Agregar = data.Ingresar;
                //Editar = data.Editar;
                //Eliminar = data.Eliminar;
                //data = data.Datos;
                //ProductosTercero = data;
                //$rootScope.CargarProductosProveedor(ProductosTercero);

                //ConsecutivoProductoProveedor = 0, Producto_Proveedor_Indice = 100;

                //Gird Productos Tercero
                $("#gridProductosProveedores").dxDataGrid({
                    dataSource: DevExpress.data.AspNet.createStore({
                        key: 'IdSeguridad',
                        loadUrl: sessionStorage.getItem("RutaServicios") + 'api/ProductosTercero/ConsultarNew',
                        insertUrl: sessionStorage.getItem("RutaServicios") + 'api/ProductosTercero/Insertar?param_filtro=' + parametro_filtro,
                        updateUrl: sessionStorage.getItem("RutaServicios") + 'api/ProductosTercero/ActualizarNew',
                        deleteUrl: sessionStorage.getItem("RutaServicios") + 'api/ProductosTercero/Eliminar',
                        onBeforeSend: function (method, ajaxOptions) {

                            ajaxOptions.data.filter = "['StrProducto','" + parametro_filtro + "']"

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
                        $("#gridProductosProveedores").dxDataGrid({ focusedRowKey: "" });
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
                                    $("#gridProductosProveedores").dxDataGrid("instance").refresh();
                                }
                            }
                        })
                    },
                    columns: [
                    {
                        caption: "Tercero",
                        dataField: "StrTercero",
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
                        caption: 'Precio',
                        dataField: 'IntPrecio',
                        format: {
                            type: "fixedPoint",
                            precision: ptro_gen_porcentaje_decimales,
                        },
                        editorOptions: {
                            format: {
                                type: "fixedPoint",
                                precision: ptro_gen_porcentaje_decimales,
                            }
                        },
                        validationRules: [{
                            type: 'required',
                            message: 'Este campo es requerido',
                        }],
                    },
                    {
                        caption: 'Moneda',
                        dataField: 'StrMoneda',
                        validationRules: [{
                            type: 'required',
                            message: 'Este campo es requerido',
                        }],
                    },
                    {
                        caption: 'Ref Tercero',
                        dataField: 'StrRefTercero',
                        validationRules: [{
                            type: 'required',
                            message: 'Este campo es requerido',
                        }],
                    },
                    ////Botón Eliminar
                    //{
                    //    caption: "",
                    //    width: '5%',
                    //    cellTemplate: function (container, options) {
                    //        $("<div>").append(
                    //				$('<a style="display: inline-block; margin-top:10px;" title="Eliminar" class="dx-link dx-link-delete dx-icon-trash"></a>;').dxButton({
                    //				    onClick: function () {
                    //				        LoadSwalConfirm('error', 'Proceso', '¿Desea eliminar el item ?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', EliminarProductoProveedor, options.data.IdSeguridad);
                    //				    }
                    //				}).removeClass("dx-button dx-button-normal dx-widget")).append($("")).appendTo(container);
                    //    }
                    //},
                    ////Botón
                    //{
                    //    caption: "",
                    //    width: '5%',
                    //    cellTemplate: function (container, options) {
                    //        $("<div id='txtproducto_proveedor_Boton_" + ConsecutivoProductoProveedor + "' style='display:none;'></div>").dxButton({
                    //            icon: "check",
                    //            type: "success",
                    //            tabIndex: Producto_Proveedor_Indice + 1,
                    //            name: "txtproducto_proveedor_Boton" + ConsecutivoProductoProveedor,
                    //            id: "txtproducto_proveedor_Boton" + ConsecutivoProductoProveedor,
                    //            validationGroup: "ValidarGestionProductoProveedor_" + ConsecutivoProductoProveedor,
                    //            inputAttr: {
                    //                id: "txtproducto_proveedor_Boton" + ConsecutivoProductoProveedor,
                    //                style: "width: 100%; text-align:center;",
                    //            },
                    //            accessKey: "No",
                    //            onClick: function (e) {
                    //                var result = e.validationGroup.validate();
                    //                if (result.isValid) {
                    //                    GestionarProductoProveedor(options.data, (options.row.rowIndex + 1));
                    //                } else {
                    //                    DevExpress.ui.notify("Debe validar los campos que estan en color rojo para poder guardar", 'error', 3000);
                    //                }
                    //            },
                    //            onContentReady: function (e) {
                    //                setTimeout(function () {
                    //                    $("#txtproducto_proveedor_Boton_" + (options.row.rowIndex + 1)).hide();
                    //                }, 200);
                    //            }
                    //        }).appendTo(container);
                    //    }
                    //}
                    ]
                });
                //$("#gridProductosProveedores").dxDataGrid("instance").refresh();
            }
        }

        CodigoProductoGlobal = data.StrIdProducto;
        $("#txtIdProducto").dxTextBox({ value: data.StrIdProducto, disabled: solo_ver });
        $("#txtProducto_Descripcion").dxTextBox({ value: data.StrDescripcion, disabled: solo_ver });
        $("#txtMaestroProductos_Unidad").dxLookup({ value: data.StrUnidad, disabled: solo_ver });
        //Set_TarifaIva(data.IntIva);
        $("#txtMaestroProductos_TarifaIva").dxLookup({ value: data.IntIva, disabled: solo_ver });
        //Set_TarifasRteFte(data.IntRetencion);
        $("#txtMaestroProductos_TarifasRteFte").dxLookup({ value: data.IntRetencion, disabled: solo_ver });
        //Set_TarifaImpto1(data.IntImpuesto1);
        $("#txtMaestroProductos_TarifasImpuesto1").dxLookup({ value: data.IntImpuesto1, disabled: solo_ver });
        //Set_TarifaImpto2(data.IntImpuesto2);
        $("#txtMaestroProductos_TarifasImpuesto2").dxLookup({ value: data.IntImpuesto2, disabled: solo_ver });
        $("#txtMaestroProductos_EAN").dxTextBox({ value: data.Strauxiliar, disabled: solo_ver });
        $("#txtMaestroProductos_PrecioVenta").dxNumberBox({ value: data.IntPrecio1, disabled: solo_ver });
        $("#txtMaestroProductos_ImpConsumo").dxNumberBox({ value: data.IntImpConsumo, disabled: solo_ver });
        $("#txtMaestroProductos_ImpPlastico").dxCheckBox({ value: data.IntImpPlastico, disabled: solo_ver });
        $("#txtMaestroProductos_Excluido").dxCheckBox({ value: data.IntProductoExcluido, disabled: solo_ver });
        $("#txtProductos_IntPeso").dxNumberBox({ value: data.IntPeso, disabled: solo_ver })

        $("#txtMaestroProductos_AIU").dxLookup({ value: data.IntAIU, disabled: solo_ver });

        Proceso = "Editar";
        //Deshabilitamos el control de cogido
        //Si la Ediciòn es mayor a 1, entonces se toman en cuenta los siguientes campos
        if ($rootScope.Edicion >= 1) {
            $("#txtIdProducto").dxTextBox({ disabled: true });

            //Set_Proveedor(data.StrProveedor);
            $("#txtMaestroProductos_Proveedor").dxLookup({ value: data.StrProveedor, disabled: solo_ver });
            $("#txtProductos_StrLinea").dxLookup({ value: data.StrLinea, disabled: solo_ver });
            $("#txtProductos_StrGrupo").dxLookup({ value: data.StrGrupo, disabled: solo_ver });
            //Set_Clase(data.StrClase);
            $("#txtMaestroProductos_Clase").dxLookup({ value: data.StrClase, disabled: solo_ver });
            //Set_Tipo(data.StrTipo);            
            $("#txtMaestroProductos_Tipo").dxLookup({ value: data.StrTipo, disabled: solo_ver });
            $("#txtMaestroProductos_UnidadCompra").dxLookup({ value: data.StrUndCompra, disabled: solo_ver });
            //Set_Moneda(data.StrMoneda);
            $("#txtMaestroProductos_Moneda").dxLookup({ value: data.StrMoneda, disabled: solo_ver });
            $("#txtMaestroProductos_CodigoAlterno").dxTextBox({ value: data.StrCodAlterno, disabled: solo_ver });
            $("#txtMaestroProductos_Orden").dxTextBox({ value: data.StrOrden, disabled: solo_ver });
            //Set_Producto_Principal(data.StrProductoPpal);
            $("#txtMaestroProductos_PrecioVenta2").dxNumberBox({ value: data.IntPrecio2, disabled: solo_ver });
            $("#txtMaestroProductos_PrecioVenta3").dxNumberBox({ value: data.IntPrecio3, disabled: solo_ver });
            $("#txtMaestroProductos_PrecioVenta4").dxNumberBox({ value: data.IntPrecio4, disabled: solo_ver });
            $("#txtMaestroProductos_PrecioVenta5").dxNumberBox({ value: data.IntPrecio5, disabled: solo_ver });
            $("#txtMaestroProductos_PrecioVenta6").dxNumberBox({ value: data.IntPrecio6, disabled: solo_ver });
            $("#txtMaestroProductos_PrecioVenta7").dxNumberBox({ value: data.IntPrecio7, disabled: solo_ver });
            $("#txtMaestroProductos_PrecioVenta8").dxNumberBox({ value: data.IntPrecio8, disabled: solo_ver });
            $("#txtMaestroProductos_PrecioCompra").dxNumberBox({ value: data.IntPrecioCompra, disabled: solo_ver });
            $("#txtMaestroProductos_Captura").dxLookup({ value: data.IntCapturaCantidad, disabled: solo_ver });
            $("#txtMaestroProductos_Descuento1").dxNumberBox({ value: data.IntPorDesc1, disabled: solo_ver });
            $("#txtMaestroProductos_Descuento2").dxNumberBox({ value: data.IntPorDesc2, disabled: solo_ver });
            $("#txtMaestroProductos_Descuento3").dxNumberBox({ value: data.IntPorDesc3, disabled: solo_ver });
            $("#txtMaestroProductos_Descuento4").dxNumberBox({ value: data.IntPorDesc4, disabled: solo_ver });
            $("#txtMaestroProductos_Descuento5").dxNumberBox({ value: data.IntPorDesc5, disabled: solo_ver });
            $("#txtMaestroProductos_Descuento6").dxNumberBox({ value: data.IntPorDesc6, disabled: solo_ver });
            $("#txtMaestroProductos_Descuento7").dxNumberBox({ value: data.IntPorDesc7, disabled: solo_ver });
            $("#txtMaestroProductos_Descuento8").dxNumberBox({ value: data.IntPorDesc8, disabled: solo_ver });
            $("#txtMaestroProductos_Kardex").dxCheckBox({ value: data.IntKardex, disabled: solo_ver });
            $("#txtMaestroProductos_Movil").dxCheckBox({ value: data.IntMovil, disabled: solo_ver });
            //$("#txtMaestroProductos_Marcado").dxCheckBox({ value: data.IntMarcado });
            //$("#txtMaestroProductos_AcumulaPuntos").dxCheckBox({ value: data.IntPuntos });
            //$("#txtMaestroProductos_ReteIca").dxCheckBox({ value: data.IntIca });
            $("#txtMaestroProductos_Vigente").dxCheckBox({ value: data.IntVigente, disabled: solo_ver });
            $("#txtMaestroProductos_ManejaLote").dxCheckBox({ value: data.IntManLote, disabled: solo_ver });
            //$("#txtMaestroProductos_IvaMonofasico").dxCheckBox({ value: data.IntIvaMonofasico });
            //$("#txtMaestroProductos_ActualizaPrecio").dxCheckBox({ value: data.IntActualizaPrecio });
            //$("#txtMaestroProductos_ListaChequeo").dxCheckBox({ value: data.IntListaChequeo });
            //$("#txtMaestroProductos_Descuento").dxNumberBox({ value: data.IntDescuento });
            $("#txtProductos_StrParam1").dxTextBox({ value: data.StrParam1, disabled: solo_ver });
            $("#txtProductos_StrPParametro1").dxLookup({ value: data.StrPParametro1, disabled: solo_ver });
            $("#txtProductos_StrPParametro2").dxLookup({ value: data.StrPParametro2, disabled: solo_ver });
            $("#txtProductos_StrPParametro3").dxLookup({ value: data.StrPParametro3, disabled: solo_ver });
            $("#txtProductos_StrPParametro4").dxLookup({ value: data.StrPParametro4, disabled: solo_ver });
            $("#txtProductos_StrPParametro5").dxLookup({ value: data.StrPParametro5, disabled: solo_ver });
            $("#txtProductos_StrPParametro6").dxLookup({ value: data.StrPParametro6, disabled: solo_ver });
            $("#txtMaestroProductos_ProductoPrincipal").dxLookup({ value: data.StrProductoPpal, disabled: solo_ver });
            $("#txtProductos_StrConceptoPago").dxLookup({ value: data.StrConceptoPago, disabled: solo_ver });



            //Maestro_ProductosTercero_Obtener();

        } else if ($rootScope.Edicion == -1) {

            $("#txtMaestroProductos_Vigentes").dxCheckBox({ value: data.IntVigente, disabled: solo_ver });
            $("#txtMaestroProductos_Excluidos").dxCheckBox({ value: data.IntProductoExcluido, disabled: solo_ver });
            $("#txtMaestroProductos_ImpPlasticos").dxCheckBox({ value: data.IntImpPlastico, disabled: solo_ver });

        }
        setTimeout(function () {
            //Enviamos el foco a la descripción del registro
            $('input[name="controlDescripcion"]').focus();
        }, 500);

        $("#BtnGuardarProducto").dxButton({ visible: !solo_ver });

        LimpiarSaldos(data.StrIdProducto);
        LimpiarEntradas(data.StrIdProducto);
        LimpiarSalidas(data.StrIdProducto);

        SrvParametrosGenerales.Obtener().then(function (e) {
            if (e.Datos.IntInventarioLote == 1 || e.Datos.IntInventarioLote == true) {
                ver_control_lote = true;
            } else {
                ver_control_lote = false;
            }

            if (e.Datos.IntInvTalla == 1 || e.Datos.IntInvTalla == true) {
                ver_control_talla = true;
            } else {
                ver_control_talla = false;
            }

            if (e.Datos.IntInvColor == 1 || e.Datos.IntInvColor == true) {
                ver_control_color = true;
            } else {
                ver_control_color = false;
            }

            if (e.Datos.IntFechaLote == 1 || e.Datos.IntFechaLote == true) {
                ver_control_fechav = true;
            } else {
                ver_control_fechav = false;
            }

            if (e.Datos.IntFactorLote == 1 || e.Datos.IntFactorLote == true) {
                ver_control_factor = true;
            } else {
                ver_control_factor = false;
            }

            if (ver_control_lote == true || ver_control_talla == true || ver_control_color == true) {
                ConsultarLotes(data.StrIdProducto, ver_control_lote, ver_control_talla, ver_control_color, ver_control_fechav, ver_control_factor);
            } else {
                $('#title_lotes').hide();
            }
        });


        ConsultarPresentacion(data.StrIdProducto);
        ConsultarProductosProveedor(data.StrIdProducto);


        $('#Panel_MaestroProductos_Saldos').show();

        $("#Tab_Maestro_Productos_General_link").click();
        $("#Tab_Maestro_Productos_General_link").addClass("active");

        $("#Tab_Maestro_Productos_Presentacion_link").show();
        $("#Tab_Maestro_Productos_Presentacion_link").removeClass("active");
        $("#gridProductosPresentacion").show();

        $("#Tab_Maestro_Productos_Control_link").show();
        $("#Tab_Maestro_Productos_Control_link").removeClass("active");

        $("#Tab_Maestro_Productos_Parametros_link").show();
        $("#Tab_Maestro_Productos_Parametros_link").removeClass("active");

        $("#Tab_Maestro_Productos_Movimientos_link").show();
        $("#Tab_Maestro_Productos_Movimientos_link").removeClass("active");

        $("#Tab_Maestro_Productos_Proveedores_link").removeClass("active");
        $("#Tab_Maestro_Productos_Proveedores_link").show();

    }

    //Limpia la pantalla para crear nuevo registro
    limpiarProducto = function () {

        var Valores_Defecto = JSON.parse(sessionStorage.getItem("Valores_Defecto"));

        $("#txtIdProducto").dxTextBox({ disabled: false });
        $("#txtIdProducto").dxTextBox({ value: "" }).dxValidator({ validationRules: [] });
        $("#txtProducto_Descripcion").dxTextBox({ value: "", disabled: false }).dxValidator({ validationRules: [] });
        $("#txtMaestroProductos_Unidad").dxLookup({ value: "0", disabled: false }).dxValidator({ validationRules: [] });
        //Set_TarifaIva("");
        $("#txtMaestroProductos_TarifaIva").dxLookup({ value: "0", disabled: false }).dxValidator({ validationRules: [] });
        //Set_TarifasRteFte("");
        $("#txtMaestroProductos_TarifasRteFte").dxLookup({ value: "0", disabled: false }).dxValidator({ validationRules: [] });
        //Set_TarifaImpto1("");
        $("#txtMaestroProductos_TarifasImpuesto1").dxLookup({ value: "0", disabled: false }).dxValidator({ validationRules: [] });
        //Set_TarifaImpto2("");
        $("#txtMaestroProductos_TarifasImpuesto2").dxLookup({ value: "0", disabled: false }).dxValidator({ validationRules: [] });
        $("#txtMaestroProductos_EAN").dxTextBox({ value: "", disabled: false });
        $("#txtMaestroProductos_PrecioVenta").dxNumberBox({ value: "", disabled: false }).dxValidator({ validationRules: [] });
        $("#txtMaestroProductos_ImpConsumo").dxNumberBox({ value: "", disabled: false });
        $("#txtMaestroProductos_AIU").dxLookup({ value: 0, disabled: false }).dxValidator({ validationRules: [] });
        $("#txtMaestroProductos_Descuento1").dxNumberBox({ value: "", disabled: false }).dxValidator({ validationRules: [] });
        $("#txtMaestroProductos_Vigentes").dxCheckBox({ value: "", disabled: false });
        $("#txtMaestroProductos_Excluidos").dxCheckBox({ value: "", disabled: false });
        $("#txtMaestroProductos_ImpPlasticos").dxCheckBox({ value: "", disabled: false });
        $("#txtMaestroProductos_Excluido").dxCheckBox({ value: "", disabled: false });
        $("#txtMaestroProductos_ImpPlastico").dxCheckBox({ value: "", disabled: false });
        $("#txtProductos_IntPeso").dxNumberBox({ value: 0, disabled: false })


        //Si la Ediciòn es mayor a 1, entonces se toman en cuenta los siguientes campos
        if ($rootScope.Edicion >= 1) {
            $("#txtProductos_StrLinea").dxLookup({ value: "0", disabled: false }).dxValidator({ validationRules: [] });
            $("#txtProductos_StrGrupo").dxLookup({ value: "0", disabled: false }).dxValidator({ validationRules: [] });
            //Set_Clase("");
            $("#txtMaestroProductos_Clase").dxLookup({ value: "0", disabled: false }).dxValidator({ validationRules: [] });
            //Set_Tipo("");
            $("#txtMaestroProductos_Tipo").dxLookup({ value: "0", disabled: false }).dxValidator({ validationRules: [] });
            $("#txtMaestroProductos_UnidadCompra").dxLookup({ value: "0", disabled: false }).dxValidator({ validationRules: [] });
            //Set_Moneda("");
            $("#txtMaestroProductos_Moneda").dxLookup({ value: "0", disabled: false }).dxValidator({ validationRules: [] });
            //Set_Proveedor("");
            $("#txtMaestroProductos_Proveedor").dxLookup({ value: "0", disabled: false }).dxValidator({ validationRules: [] });
            $("#txtMaestroProductos_CodigoAlterno").dxTextBox({ value: "", disabled: false });
            $("#txtMaestroProductos_Orden").dxTextBox({ value: "", disabled: false });
            //Set_Producto_Principal("0");
            $("#txtMaestroProductos_PrecioVenta2").dxNumberBox({ value: "", disabled: false });
            $("#txtMaestroProductos_PrecioVenta3").dxNumberBox({ value: "", disabled: false });
            $("#txtMaestroProductos_PrecioVenta4").dxNumberBox({ value: "", disabled: false });
            $("#txtMaestroProductos_PrecioVenta5").dxNumberBox({ value: "", disabled: false });
            $("#txtMaestroProductos_PrecioVenta6").dxNumberBox({ value: "", disabled: false });
            $("#txtMaestroProductos_PrecioVenta7").dxNumberBox({ value: "", disabled: false });
            $("#txtMaestroProductos_PrecioVenta8").dxNumberBox({ value: "", disabled: false });
            $("#txtMaestroProductos_PrecioCompra").dxNumberBox({ value: "", disabled: false });
            $('#txtMaestroProductos_Captura').dxLookup({ value: "", disabled: false }).dxValidator({ validationRules: [] });
            $("#txtMaestroProductos_Descuento2").dxNumberBox({ value: "", disabled: false });
            $("#txtMaestroProductos_Descuento3").dxNumberBox({ value: "", disabled: false });
            $("#txtMaestroProductos_Descuento4").dxNumberBox({ value: "", disabled: false });
            $("#txtMaestroProductos_Descuento5").dxNumberBox({ value: "", disabled: false });
            $("#txtMaestroProductos_Descuento6").dxNumberBox({ value: "", disabled: false });
            $("#txtMaestroProductos_Descuento7").dxNumberBox({ value: "", disabled: false });
            $("#txtMaestroProductos_Descuento8").dxNumberBox({ value: "", disabled: false });
            $("#txtMaestroProductos_Kardex").dxCheckBox({ value: "", disabled: false });
            $("#txtMaestroProductos_Movil").dxCheckBox({ value: "", disabled: false });
            //$("#txtMaestroProductos_Marcado").dxCheckBox({ value: "" });
            //$("#txtMaestroProductos_AcumulaPuntos").dxCheckBox({ value: "" });
            //$("#txtMaestroProductos_ReteIca").dxCheckBox({ value: "" });
            $("#txtMaestroProductos_Vigente").dxCheckBox({ value: "", disabled: false });
            $("#txtMaestroProductos_ManejaLote").dxCheckBox({ value: "", disabled: false });
            //$("#txtMaestroProductos_IvaMonofasico").dxCheckBox({ value: "" });
            //$("#txtMaestroProductos_ActualizaPrecio").dxCheckBox({ value: "" });
            //$("#txtMaestroProductos_ListaChequeo").dxCheckBox({ value: "" });
            //$("#txtMaestroProductos_Descuento").dxNumberBox({ value: "" });
            $("#txtProductos_StrParam1").dxTextBox({ value: null });
            $("#txtProductos_StrPParametro1").dxLookup({ value: null });
            $("#txtProductos_StrPParametro2").dxLookup({ value: null });
            $("#txtProductos_StrPParametro3").dxLookup({ value: null });
            $("#txtProductos_StrPParametro4").dxLookup({ value: null });
            $("#txtProductos_StrPParametro5").dxLookup({ value: null });
            $("#txtProductos_StrPParametro6").dxLookup({ value: null });
            $("#txtMaestroProductos_ProductoPrincipal").dxLookup({ value: null });
            $("#txtProductos_StrConceptoPago").dxLookup({ value: null });
        }
        Proceso = "Nuevo";
        $('.validation-summary-errors').remove();
        $("#BtnGuardarProducto").dxButton({ visible: true });
        LimpiarSaldos("");
        LimpiarEntradas("");
        LimpiarSalidas("");
        $('#Panel_MaestroProductos_Saldos').hide();

    }

    $("#BtnCancelarProducto").dxButton({
        //tabIndex: 100,
        icon: "close",
        text: "Cerrar",
        type: "normal",
        onClick: function (e) {
            limpiarProducto();
            ProductosIrAConsulta();
            $("#gridProductos").dxDataGrid("instance").refresh();
            $("#gridProductos").dxDataGrid("instance").focus();
            //$("#PnlGridProducctos").show();
            //$("#PnlGestionProducctos").hide();
        }
    });

    document.addEventListener('keyup', function (evt) {
        //Validamos tecla F2 para actualizar
        if (evt.key == 'F2' && Editar == "visibility") {
            //Validamos si la clave primaria del maestro esta llena
            if (CodigoProductoGlobal != undefined && CodigoProductoGlobal != "") {
                AlmacenProductos.byKey(CodigoProductoGlobal)
					.done(function (data) {
					    $("#PnlGridProducctos").hide();
					    $("#PnlGestionProducctos").show();
					    $rootScope.editarProducto(data);
					}).fail(function (error) {
					    console.log(error);
					});
            }
        }

    });

    ///Convertir a Formulario
    $rootScope.convertir_producto_a_formulario = function (data) {

        var datos =
			{
			    StrIdProducto: data.StrIdProducto,
			    StrDescripcion: data.StrDescripcion,
			    StrUnidad: data.StrUnidad,
			    IntIva: data.IntIva,
			    IntRetencion: data.IntRetencion,
			    IntImpuesto1: data.IntImpuesto1,
			    IntImpuesto2: data.IntImpuesto2,
			    Strauxiliar: data.Strauxiliar,
			    StrLinea: data.StrLinea,
			    StrGrupo: data.StrGrupo,
			    StrClase: data.StrClase,
			    StrTipo: data.StrTipo,
			    StrUndCompra: data.StrUndCompra,
			    StrMoneda: data.StrMoneda,
			    StrProveedor: data.StrProveedor,
			    StrCodAlterno: data.StrCodAlterno,
			    StrOrden: data.StrOrden,
			    StrProductoPpal: data.StrProductoPpal,
			    IntPrecio1: data.IntPrecio1,
			    IntPrecio2: data.IntPrecio2,
			    IntPrecio3: data.IntPrecio3,
			    IntPrecio4: data.IntPrecio4,
			    IntPrecio5: data.IntPrecio5,
			    IntPrecio6: data.IntPrecio6,
			    IntPrecio7: data.IntPrecio7,
			    IntPrecio8: data.IntPrecio8,
			    IntImpConsumo: data.IntImpConsumo,
			    IntPrecioCompra: data.IntPrecioCompra,
			    IntCapturaCantidad: data.IntCapturaCantidad,
			    IntAIU: data.IntAIU,
			    IntPorDesc1: data.IntPorDesc1,
			    IntPorDesc2: data.IntPorDesc2,
			    IntPorDesc3: data.IntPorDesc3,
			    IntPorDesc4: data.IntPorDesc4,
			    IntPorDesc5: data.IntPorDesc5,
			    IntPorDesc6: data.IntPorDesc6,
			    IntPorDesc7: data.IntPorDesc7,
			    IntPorDesc8: data.IntPorDesc8,
			    IntKardex: data.IntKardex,
			    IntMovil: data.IntMovil,
			    IntMarcado: data.IntMarcado,
			    IntPuntos: data.IntPuntos,
			    IntIca: data.IntIca,
			    IntVigente: data.IntVigente,
			    IntManLote: data.IntManLote,
			    IntIvaMonofasico: data.IntIvaMonofasico,
			    IntActualizaPrecio: data.IntActualizaPrecio,
			    IntListaChequeo: data.IntListaChequeo,
			    IntDescuento: data.IntDescuento,
			    StrParam1: data.StrParam1,
			    StrPParametro1: data.StrPParametro1,
			    StrPParametro2: data.StrPParametro2,
			    StrPParametro3: data.StrPParametro3,
			    StrPParametro4: data.StrPParametro4,
			    StrPParametro5: data.StrPParametro5,
			    StrPParametro6: data.StrPParametro6,
			    StrConceptoPago: data.StrConceptoPago,
			    IntImpPlastico: data.IntImpPlastico,
			    IntProductoExcluido: data.IntProductoExcluido,
			    IntPeso: data.IntPeso,


			};
        return datos;
    }

    //Convertir a Servicio para enviarlo a las Apis
    $rootScope.convertir_producto_a_Servicio = function (data) {

        var ObjProducto = ({
            StrIdProducto: Datos_Producto_StrIdProducto,
            StrDescripcion: Datos_Producto_StrDescripcion,
            StrUnidad: $("#txtMaestroProductos_Unidad").dxLookup("instance").option().value,
            IntIva: $("#txtMaestroProductos_TarifaIva").dxLookup("instance").option().value,
            IntRetencion: $("#txtMaestroProductos_TarifasRteFte").dxLookup("instance").option().value,
            IntImpuesto1: $("#txtMaestroProductos_TarifasImpuesto1").dxLookup("instance").option().value,
            IntImpuesto2: $("#txtMaestroProductos_TarifasImpuesto2").dxLookup("instance").option().value,
            Strauxiliar: $("#txtMaestroProductos_EAN").dxTextBox("instance").option().value,
            StrLinea: $("#txtProductos_StrLinea").dxLookup("instance").option().value,
            StrGrupo: $("#txtProductos_StrGrupo").dxLookup("instance").option().value,
            StrClase: $("#txtMaestroProductos_Clase").dxLookup("instance").option().value,
            StrTipo: $("#txtMaestroProductos_Tipo").dxLookup("instance").option().value,
            StrUndCompra: $("#txtMaestroProductos_UnidadCompra").dxLookup("instance").option().value,
            StrMoneda: $("#txtMaestroProductos_Moneda").dxLookup("instance").option().value,
            StrProveedor: $("#txtMaestroProductos_Proveedor").dxLookup("instance").option().value,
            StrCodAlterno: $("#txtMaestroProductos_CodigoAlterno").dxTextBox("instance").option().value,
            StrOrden: $("#txtMaestroProductos_Orden").dxTextBox("instance").option().value,
            IntPrecio1: Datos_Producto_IntPrecioVenta,
            IntPrecio2: $("#txtMaestroProductos_PrecioVenta2").dxNumberBox("instance").option().value,
            IntPrecio3: $("#txtMaestroProductos_PrecioVenta3").dxNumberBox("instance").option().value,
            IntPrecio4: $("#txtMaestroProductos_PrecioVenta4").dxNumberBox("instance").option().value,
            IntPrecio5: $("#txtMaestroProductos_PrecioVenta5").dxNumberBox("instance").option().value,
            IntPrecio6: $("#txtMaestroProductos_PrecioVenta6").dxNumberBox("instance").option().value,
            IntPrecio7: $("#txtMaestroProductos_PrecioVenta7").dxNumberBox("instance").option().value,
            IntPrecio8: $("#txtMaestroProductos_PrecioVenta8").dxNumberBox("instance").option().value,
            IntImpConsumo: Datos_Producto_IntImpConsumo,
            IntPrecioCompra: $("#txtMaestroProductos_PrecioCompra").dxNumberBox("instance").option().value,
            IntCapturaCantidad: $("#txtMaestroProductos_Captura").dxLookup("instance").option().value,
            IntAIU: $("#txtMaestroProductos_AIU").dxLookup("instance").option().value,
            IntPorDesc1: Datos_Producto_IntPorcentajeDscto1,
            IntPorDesc2: $("#txtMaestroProductos_Descuento2").dxNumberBox("instance").option().value,
            IntPorDesc3: $("#txtMaestroProductos_Descuento3").dxNumberBox("instance").option().value,
            IntPorDesc4: $("#txtMaestroProductos_Descuento4").dxNumberBox("instance").option().value,
            IntPorDesc5: $("#txtMaestroProductos_Descuento5").dxNumberBox("instance").option().value,
            IntPorDesc6: $("#txtMaestroProductos_Descuento6").dxNumberBox("instance").option().value,
            IntPorDesc7: $("#txtMaestroProductos_Descuento7").dxNumberBox("instance").option().value,
            IntPorDesc8: $("#txtMaestroProductos_Descuento8").dxNumberBox("instance").option().value,
            IntKardex: ($("#txtMaestroProductos_Kardex").dxCheckBox("instance").option().value) ? 1 : 0,
            IntMovil: ($("#txtMaestroProductos_Movil").dxCheckBox("instance").option().value) ? 1 : 0,
            IntImpPlastico: ($("#txtMaestroProductos_ImpPlastico").dxCheckBox("instance").option().value) ? 1 : 0,
            IntProductoExcluido: ($("#txtMaestroProductos_Excluido").dxCheckBox("instance").option().value) ? 1 : 0,
            //IntMarcado: ($("#txtMaestroProductos_Marcado").dxCheckBox("instance").option().value) ? 1 : 0,
            //IntPuntos: ($("#txtMaestroProductos_AcumulaPuntos").dxCheckBox("instance").option().value) ? 1 : 0,
            //IntIca: ($("#txtMaestroProductos_ReteIca").dxCheckBox("instance").option().value) ? 1 : 0,
            IntVigente: ($("#txtMaestroProductos_Vigente").dxCheckBox("instance").option().value) ? 1 : 0,
            IntManLote: ($("#txtMaestroProductos_ManejaLote").dxCheckBox("instance").option().value) ? 1 : 0,
            //IntIvaMonofasico: ($("#txtMaestroProductos_IvaMonofasico").dxCheckBox("instance").option().value) ? 1 : 0,
            //IntActualizaPrecio: ($("#txtMaestroProductos_ActualizaPrecio").dxCheckBox("instance").option().value) ? 1 : 0,
            //IntListaChequeo: ($("#txtMaestroProductos_ListaChequeo").dxCheckBox("instance").option().value) ? 1 : 0,
            //IntDescuento: $("#txtMaestroProductos_Descuento").dxNumberBox("instance").option().value,
            StrParam1: Datos_Producto_StrParam1,
            StrPParametro1: Datos_Producto_StrPParametro1,
            StrPParametro2: Datos_Producto_StrPParametro2,
            StrPParametro3: Datos_Producto_StrPParametro3,
            StrPParametro4: Datos_Producto_StrPParametro4,
            StrPParametro5: Datos_Producto_StrPParametro5,
            StrPParametro6: Datos_Producto_StrPParametro6,
            StrProductoPpal: Datos_Producto_StrProductoPpal,
            StrConceptoPago: Datos_Producto_StrConceptoPago,
            IntPeso: $("#txtProductos_IntPeso").dxNumberBox("instance").option().value

        });

        if ($rootScope.Edicion == -1) {

            var ObjProductos = ({
                StrIdProducto: Datos_Producto_StrIdProducto,
                StrDescripcion: Datos_Producto_StrDescripcion,
                StrUnidad: $("#txtMaestroProductos_Unidad").dxLookup("instance").option().value,
                IntIva: $("#txtMaestroProductos_TarifaIva").dxLookup("instance").option().value,
                IntRetencion: $("#txtMaestroProductos_TarifasRteFte").dxLookup("instance").option().value,
                IntImpuesto1: $("#txtMaestroProductos_TarifasImpuesto1").dxLookup("instance").option().value,
                IntImpuesto2: $("#txtMaestroProductos_TarifasImpuesto2").dxLookup("instance").option().value,
                Strauxiliar: $("#txtMaestroProductos_EAN").dxTextBox("instance").option().value,
                StrLinea: $("#txtProductos_StrLinea").dxLookup("instance").option().value,
                StrGrupo: $("#txtProductos_StrGrupo").dxLookup("instance").option().value,
                StrClase: $("#txtMaestroProductos_Clase").dxLookup("instance").option().value,
                StrTipo: $("#txtMaestroProductos_Tipo").dxLookup("instance").option().value,
                StrUndCompra: $("#txtMaestroProductos_UnidadCompra").dxLookup("instance").option().value,
                StrMoneda: $("#txtMaestroProductos_Moneda").dxLookup("instance").option().value,
                StrProveedor: $("#txtMaestroProductos_Proveedor").dxLookup("instance").option().value,
                StrCodAlterno: $("#txtMaestroProductos_CodigoAlterno").dxTextBox("instance").option().value,
                StrOrden: $("#txtMaestroProductos_Orden").dxTextBox("instance").option().value,
                IntPrecio1: Datos_Producto_IntPrecioVenta,
                IntPrecio2: $("#txtMaestroProductos_PrecioVenta2").dxNumberBox("instance").option().value,
                IntPrecio3: $("#txtMaestroProductos_PrecioVenta3").dxNumberBox("instance").option().value,
                IntPrecio4: $("#txtMaestroProductos_PrecioVenta4").dxNumberBox("instance").option().value,
                IntPrecio5: $("#txtMaestroProductos_PrecioVenta5").dxNumberBox("instance").option().value,
                IntPrecio6: $("#txtMaestroProductos_PrecioVenta6").dxNumberBox("instance").option().value,
                IntPrecio7: $("#txtMaestroProductos_PrecioVenta7").dxNumberBox("instance").option().value,
                IntPrecio8: $("#txtMaestroProductos_PrecioVenta8").dxNumberBox("instance").option().value,
                IntImpConsumo: Datos_Producto_IntImpConsumo,
                IntPrecioCompra: $("#txtMaestroProductos_PrecioCompra").dxNumberBox("instance").option().value,
                IntCapturaCantidad: $("#txtMaestroProductos_Captura").dxLookup("instance").option().value,
                IntAIU: $("#txtMaestroProductos_AIU").dxLookup("instance").option().value,
                IntPorDesc1: Datos_Producto_IntPorcentajeDscto1,
                IntPorDesc2: $("#txtMaestroProductos_Descuento2").dxNumberBox("instance").option().value,
                IntPorDesc3: $("#txtMaestroProductos_Descuento3").dxNumberBox("instance").option().value,
                IntPorDesc4: $("#txtMaestroProductos_Descuento4").dxNumberBox("instance").option().value,
                IntPorDesc5: $("#txtMaestroProductos_Descuento5").dxNumberBox("instance").option().value,
                IntPorDesc6: $("#txtMaestroProductos_Descuento6").dxNumberBox("instance").option().value,
                IntPorDesc7: $("#txtMaestroProductos_Descuento7").dxNumberBox("instance").option().value,
                IntPorDesc8: $("#txtMaestroProductos_Descuento8").dxNumberBox("instance").option().value,
                IntKardex: ($("#txtMaestroProductos_Kardex").dxCheckBox("instance").option().value) ? 1 : 0,
                IntMovil: ($("#txtMaestroProductos_Movil").dxCheckBox("instance").option().value) ? 1 : 0,
                //IntMarcado: ($("#txtMaestroProductos_Marcado").dxCheckBox("instance").option().value) ? 1 : 0,
                //IntPuntos: ($("#txtMaestroProductos_AcumulaPuntos").dxCheckBox("instance").option().value) ? 1 : 0,
                //IntIca: ($("#txtMaestroProductos_ReteIca").dxCheckBox("instance").option().value) ? 1 : 0,
                IntVigente: ($("#txtMaestroProductos_Vigentes").dxCheckBox("instance").option().value) ? 1 : 0,
                IntProductoExcluido: ($("#txtMaestroProductos_Excluidos").dxCheckBox("instance").option().value) ? 1 : 0,
                IntImpPlastico: ($("#txtMaestroProductos_ImpPlasticos").dxCheckBox("instance").option().value) ? 1 : 0,
                IntManLote: ($("#txtMaestroProductos_ManejaLote").dxCheckBox("instance").option().value) ? 1 : 0,
                IntPeso: $("#txtProductos_IntPeso").dxNumberBox("instance").option().value
                //IntIvaMonofasico: ($("#txtMaestroProductos_IvaMonofasico").dxCheckBox("instance").option().value) ? 1 : 0,
                //IntActualizaPrecio: ($("#txtMaestroProductos_ActualizaPrecio").dxCheckBox("instance").option().value) ? 1 : 0,
                //IntListaChequeo: ($("#txtMaestroProductos_ListaChequeo").dxCheckBox("instance").option().value) ? 1 : 0,
                //IntDescuento: $("#txtMaestroProductos_Descuento").dxNumberBox("instance").option().value,
            });

            return ObjProductos;
        }

        return ObjProducto;
    }

    //**********************Saldos, Entradas y Salidas
    /// Saldos ///
    function LimpiarSaldos(idProducto) {

        //Cargar Grid gridProductos
        $("#gridProductosSaldos").dxDataGrid({
            dataSource: "",
            "export": {
                enabled: true,
                fileName: "Saldo Producto",
                id: "BtnExportar",
                allowExportSelectedData: false, texts: { exportAll: "Exportar a Excel" }
            },
            rowAlternationEnabled: true,
            showRowLines: true,
            showColumnLines: true,
            showBorders: true,
            filterRow: {
                visible: true,
                applyFilter: "auto"
            },
            headerFilter: {
                visible: true
            },
            paging: {
                pageSize: 5
            },
            pager: {
                showPageSizeSelector: true,
                allowedPageSizes: [5, 10, 20],
                showInfo: true
            },
            onToolbarPreparing: function (e) {
                var dataGrid = e.component;

                e.toolbarOptions.items.unshift({

                    location: "after",
                    widget: "dxButton",
                    options: {
                        icon: "refresh", elementAttr: { title: "Actualizar" },
                        onClick: function () {
                            ObtenerSaldos(idProducto);
                        }
                    }
                })
            },


            columns: [

			{
			    caption: "Empresa",
			    dataField: "Empresa",
			    visible: false
			},
			{
			    caption: "Bodega",
			    dataField: "Bodega",
			},
            {
                caption: ptro_gen_StrNombreLote,
                dataField: "Lote",
                visible: (ptro_gen_IntInventarioLote == 1) ? true : false
            },
			{
			    caption: ptro_gen_StrInvDesTalla,
			    dataField: "Talla",
			    visible: (ptro_gen_IntInvTalla == 1) ? true : false
			},
			{
			    caption: ptro_gen_StrInvDesColor,
			    dataField: "Color",
			    visible: (ptro_gen_IntInvColor == 1) ? true : false
			}
			,
			{
			    caption: "Saldo",
			    dataField: "Saldo",
			},
			{
			    caption: "Costo",
			    dataField: "Costo",
			    visible: false
			},
			//{
			//	caption: "Ubicacion",
			//	dataField: "Ubicacion",
			//}
            ]
        });

    }

    function ObtenerSaldos(idProducto) {
        Saldos_Storage = [];

        SrvProductos.ObtenerSaldos(idProducto).then(function (response) {


            //var costo = response[0].Mostrar_Costo;
            //Cargar Grid gridProductos
            $("#gridProductosSaldos").dxDataGrid({
                dataSource: response,
                "export": {
                    enabled: true,
                    fileName: "Saldo Producto",
                    id: "BtnExportar",
                    allowExportSelectedData: false, texts: { exportAll: "Exportar a Excel" }
                },
                allowColumnReordering: true,
                allowColumnResizing: true,
                columnAutoWidth: true,
                rowAlternationEnabled: true,
                showRowLines: true,
                showColumnLines: true,
                showBorders: true,
                filterRow: {
                    visible: true,
                    applyFilter: "auto"
                },
                headerFilter: {
                    visible: true
                },
                paging: {
                    pageSize: 5
                },
                pager: {
                    showPageSizeSelector: true,
                    allowedPageSizes: [5, 10, 20],
                    showInfo: true
                },

                onCellPrepared: function (options) {
                    var fieldData = options.value,
                    fieldHtml = "";
                    try {

                        if (options.column.dataField == "Valor" || options.column.dataField == "Costo") {
                            if (fieldData != undefined) {
                                var resultado = FormatoHgi.monto(fieldData, ptro_gen_valor_decimales);
                                options.cellElement.html(resultado);
                            }
                        }
                    } catch (error) {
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
                                ObtenerSaldos(idProducto);
                            }
                        }
                    })
                },
                columns: [
				{
				    caption: "Empresa",
				    dataField: "Empresa",
				    visible: false
				},
				{
				    caption: "Bodega",
				    dataField: "Bodega",
				},
                {
                    caption: ptro_gen_StrNombreLote,
                    dataField: "Lote",
                    visible: (ptro_gen_IntInventarioLote == 1) ? true : false
                },
				{
				    caption: ptro_gen_StrInvDesTalla,
				    dataField: "Talla",
				    visible: (ptro_gen_IntInvTalla == 1) ? true : false
				},
				{
				    caption: ptro_gen_StrInvDesColor,
				    dataField: "Color",
				    visible: (ptro_gen_IntInvColor == 1) ? true : false
				},
				,
				{
				    caption: "Saldo",
				    dataField: "Saldo",
				},
				{
				    caption: "Costo",
				    dataField: "Costo",
				    //visible: costo
				},
				//{
				//	caption: "Ubicacion",
				//	dataField: "Ubicacion",
				//}
                ]

            });


        });

    }

    /// PESTAÑA CONTROL ///

    $("#txtProductos_IntPeso").dxNumberBox({
        label: "Peso",
        value: 0,
        min: 0,
        format: {
            type: "fixedPoint",
            precision: ptro_gen_valor_decimales
        },
        inputAttr: {
            style: "text-align:right;",
        },
    });

    //Producto Principal
    var listaLookupProdPpal = CargarListaLookup("/api/Productos/Obtener?valida_permiso=false", "txtMaestroProductos_ProductoPrincipal", "Productos", "StrIdProducto", "StrDescripcion", 1);
    $('#txtMaestroProductos_ProductoPrincipal').dxLookup({
        label: "Producto principal",
        //tabIndex: '1011547',
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        accessKey: 'Productos_ProductoPrincipal',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Producto_StrProductoPpal = data.value;

            //Se obtiene el index actual
            var index = $("#txtMaestroProductos_ProductoPrincipal").dxLookup("instance").option().tabIndex;
            envia_foco_al_siguiente_campo(23101181);
        },
    });

    var listaLookupConceptoPago = CargarListaLookup("/api/ConceptosPago/ConsultarNew?valida_permiso=false", "txtProductos_StrConceptoPago", "Concepto pago", "StrIdConceptoPago", "StrDescripcion", 1);
    $('#txtProductos_StrConceptoPago').dxLookup({
        label: "Conceptos",
        //tabIndex: '1011548',
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        accessKey: 'Productos_StrConceptoPago',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Producto_StrConceptoPago = data.value;

            //Se obtiene el index actual
            var index = $("#txtProductos_StrConceptoPago").dxLookup("instance").option().tabIndex;
            envia_foco_al_siguiente_campo(23101181);
        },
    });

    /// ************** ///


    //Función para consultar la data de parámetros generales y asignarla a los labels de cada campo (debido a que estos labels son variables y dependen de esta data)
    SrvParametrosGenerales.Obtener().then(function (data) {

        valorIdlabelP = (data.Datos.StrParam1Producto == "" || data.Datos.StrParam1Producto == null) ? "Dato 1" : data.Datos.StrParam1Producto;
        valorIdLabelP1 = (data.Datos.StrProductoParametro1 == "" || data.Datos.StrProductoParametro1 == null) ? "Parámetro 1" : data.Datos.StrProductoParametro1;
        valorIdLabelP2 = (data.Datos.StrProductoParametro2 == "" || data.Datos.StrProductoParametro2 == null) ? "Parámetro 2" : data.Datos.StrProductoParametro2;
        valorIdLabelP3 = (data.Datos.StrProductoParametro3 == "" || data.Datos.StrProductoParametro3 == null) ? "Parámetro 3" : data.Datos.StrProductoParametro3;
        valorIdLabelP4 = (data.Datos.StrProductoParametro4 == "" || data.Datos.StrProductoParametro4 == null) ? "Parámetro 4" : data.Datos.StrProductoParametro4;
        valorIdLabelP5 = (data.Datos.StrProductoParametro5 == "" || data.Datos.StrProductoParametro5 == null) ? "Parámetro 5" : data.Datos.StrProductoParametro5;
        valorIdLabelP6 = (data.Datos.StrProductoParametro6 == "" || data.Datos.StrProductoParametro6 == null) ? "Parámetro 6" : data.Datos.StrProductoParametro6;

        var listaLookupPParametro1 = CargarListaLookup("/api/ProdParametro1/ObtenerLista?valida_permiso=false", "txtProductos_StrPParametro1", "Productos Parametro 1", "StrIdPParametro1", "StrDescripcion", 1);
        $('#txtProductos_StrPParametro1').dxLookup({
            //tabIndex: '1011541',
            label: valorIdLabelP1,
            dropDownOptions: {
                hideOnOutsideClick: true,
                showTitle: true,
            },
            accessKey: 'Productos_StrPParametro1',
            onValueChanged: function (data) {
                // Obtener valor campo
                Datos_Producto_StrPParametro1 = data.value;

                //Se obtiene el index actual
                var index = $("#txtProductos_StrPParametro1").dxLookup("instance").option().tabIndex;
                envia_foco_al_siguiente_campo(Number(index));
            },
        });

        var listaLookupPParametro2 = CargarListaLookup("/api/ProdParametro2/ObtenerLista?valida_permiso=false", "txtProductos_StrPParametro2", "Productos Parametro 2", "StrIdPParametro", "StrDescripcion", 1);
        $('#txtProductos_StrPParametro2').dxLookup({
            label: valorIdLabelP2,
            //tabIndex: '1011542',
            dropDownOptions: {
                hideOnOutsideClick: true,
                showTitle: true,
            },
            accessKey: 'Productos_StrPParametro2',
            onValueChanged: function (data) {
                // Obtener valor campo
                Datos_Producto_StrPParametro2 = data.value;

                //Se obtiene el index actual
                var index = $("#txtProductos_StrPParametro2").dxLookup("instance").option().tabIndex;
                envia_foco_al_siguiente_campo(Number(index));
            },
        });

        var listaLookupPParametro3 = CargarListaLookup("/api/ProdParametro3/ObtenerLista?valida_permiso=false", "txtProductos_StrPParametro3", "Productos Parametro 3", "StrIdPParametro", "StrDescripcion", 1);
        $('#txtProductos_StrPParametro3').dxLookup({
            //tabIndex: '1011543',
            label: valorIdLabelP3,
            dropDownOptions: {
                hideOnOutsideClick: true,
                showTitle: true,
            },
            accessKey: 'Productos_StrPParametro3',
            onValueChanged: function (data) {
                // Obtener valor campo
                Datos_Producto_StrPParametro3 = data.value;

                //Se obtiene el index actual
                var index = $("#txtProductos_StrPParametro3").dxLookup("instance").option().tabIndex;
                envia_foco_al_siguiente_campo(Number(index));
            },
        });

        var listaLookupPParametro4 = CargarListaLookup("/api/ProdParametro4/ObtenerLista?valida_permiso=false", "txtProductos_StrPParametro4", "Productos Parametro 4", "StrIdPParametro", "StrDescripcion", 1);
        $('#txtProductos_StrPParametro4').dxLookup({
            label: valorIdLabelP4,
            //tabIndex: '1011544',
            dropDownOptions: {
                hideOnOutsideClick: true,
                showTitle: true,
            },
            accessKey: 'Productos_StrPParametro4',
            onValueChanged: function (data) {
                // Obtener valor campo
                Datos_Producto_StrPParametro4 = data.value;

                //Se obtiene el index actual
                var index = $("#txtProductos_StrPParametro4").dxLookup("instance").option().tabIndex;
                envia_foco_al_siguiente_campo(Number(index));
            },
        });

        var listaLookupPParametro5 = CargarListaLookup("/api/ProdParametro5/ObtenerLista?valida_permiso=false", "txtProductos_StrPParametro5", "Productos Parametro 5", "StrIdPParametro", "StrDescripcion", 1);
        $('#txtProductos_StrPParametro5').dxLookup({
            label: valorIdLabelP5,
            //tabIndex: '1011545',
            dropDownOptions: {
                hideOnOutsideClick: true,
                showTitle: true,
            },
            accessKey: 'Productos_StrPParametro5',
            onValueChanged: function (data) {
                // Obtener valor campo
                Datos_Producto_StrPParametro5 = data.value;

                //Se obtiene el index actual
                var index = $("#txtProductos_StrPParametro5").dxLookup("instance").option().tabIndex;
                envia_foco_al_siguiente_campo(Number(index));
            },
        });

        var listaLookupPParametro6 = CargarListaLookup("/api/ProdParametro6/ObtenerLista?valida_permiso=false", "txtProductos_StrPParametro6", "Productos Parametro 6", "StrIdPParametro", "StrDescripcion", 1);
        $('#txtProductos_StrPParametro6').dxLookup({
            label: valorIdLabelP6,
            //tabIndex: '1011546',
            dropDownOptions: {
                hideOnOutsideClick: true,
                showTitle: true,
            },
            accessKey: 'Productos_StrPParametro6',
            onValueChanged: function (data) {
                // Obtener valor campo
                Datos_Producto_StrPParametro6 = data.value;

                //Se obtiene el index actual
                var index = $("#txtProductos_StrPParametro6").dxLookup("instance").option().tabIndex;
                envia_foco_al_siguiente_campo(Number(index));
            },
        });

        $("#txtProductos_StrParam1").dxTextBox({
            //tabIndex: '1011549',
            label: valorIdlabelP,
            onValueChanged: function (data) {
                Datos_Producto_StrParam1 = data.value;
            }
        })
    });
    /// ************** ///

    /// Entradas ///
    function LimpiarEntradas(idProducto) {

        //Cargar Grid gridProductos
        $("#gridProductosEntradas").dxDataGrid({
            dataSource: "",
            showBorders: true,
            onToolbarPreparing: function (e) {
                var dataGrid = e.component;

                e.toolbarOptions.items.unshift({

                    location: "after",
                    widget: "dxButton",
                    options: {
                        icon: "refresh", elementAttr: { title: "Actualizar" },
                        onClick: function () {
                            ObtenerEntradas(idProducto);
                        }
                    }
                })
            },

            columns: [

					{
					    dataField: "Empresa",
					    caption: "Empresa",
					    visible: false
					},
					{
					    caption: "Tr",
					    dataField: "Tr",
					},
					{
					    caption: "Descripcion",
					    dataField: "Descripcion",
					},
					{
					    caption: "Documento",
					    dataField: "Doc",
					},
					{
					    caption: "Fecha",
					    dataField: "Fecha",
					    dataType: "date",
					    format: "yyyy-MM-dd",
					},
					{
					    caption: "Tercero",
					    dataField: "Tercero",
					},
					{
					    caption: "Nombre",
					    dataField: "Nombre",
					},
					{
					    caption: "Cantidad",
					    dataField: "Cantidad",
					},
					{
					    caption: "Valor",
					    dataField: "Valor",
					},
					{
					    caption: "Costo",
					    dataField: "Costo",
					    visible: false
					},
					//{
					//	caption: "Serie",
					//	dataField: "Serie",
					//},
					//{
					//	caption: "Lote",
					//	dataField: "Lote",
					//	visible: (ptro_gen_IntInventarioLote == 1) ? true : false
					//},
					{
					    caption: "Producto",
					    dataField: "Producto",
					    visible: false
					}

            ]
        });

    }

    function ObtenerEntradas(idProducto) {

        SrvProductos.ObtenerEntradas(idProducto).then(function (response) {
            //var costo = response[0].Mostrar_Costo;
            //Cargar Grid gridProductos
            $("#gridProductosEntradas").dxDataGrid({
                dataSource: response,
                "export": {
                    enabled: true,
                    fileName: "Saldo Producto",
                    id: "BtnExportar",
                    allowExportSelectedData: false, texts: { exportAll: "Exportar a Excel" }
                },
                allowColumnReordering: true,
                allowColumnResizing: true,
                columnAutoWidth: true,
                rowAlternationEnabled: true,
                showRowLines: true,
                showColumnLines: true,
                showBorders: true,
                filterRow: {
                    visible: true,
                    applyFilter: "auto"
                },
                headerFilter: {
                    visible: true
                },
                paging: {
                    pageSize: 5
                },
                pager: {
                    showPageSizeSelector: true,
                    allowedPageSizes: [5, 10, 20],
                    showInfo: true
                },

                onCellPrepared: function (options) {
                    var fieldData = options.value,
                    fieldHtml = "";
                    try {

                        if (options.column.dataField == "Valor" || options.column.dataField == "Costo") {
                            if (fieldData != undefined) {
                                var resultado = FormatoHgi.monto(fieldData, ptro_gen_valor_decimales);
                                options.cellElement.html(resultado);
                            }
                        }
                    } catch (error) {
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
                                ObtenerEntradas(idProducto);
                            }
                        }
                    })
                },

                columns: [

					{
					    dataField: "Empresa",
					    caption: "Empresa",
					    visible: false
					},
					{
					    caption: "Tr",
					    dataField: "Tr",
					},
					{
					    caption: "Descripcion",
					    dataField: "Descripcion",
					},
					{
					    caption: "Documento",
					    dataField: "Doc",
					},
					{
					    caption: "Fecha",
					    dataField: "Fecha",
					    dataType: "date",
					    format: "yyyy-MM-dd",
					},
					{
					    caption: "Tercero",
					    dataField: "Tercero",
					},
					{
					    caption: "Nombre",
					    dataField: "Nombre",
					},
					{
					    caption: "Cantidad",
					    dataField: "Cantidad",
					},
					{
					    caption: "Valor",
					    dataField: "Valor",
					},
					{
					    caption: "Costo",
					    dataField: "Costo",
					    //visible: costo
					},
					//{
					//	caption: "Serie",
					//	dataField: "Serie",
					//},
					//{
					//	caption: "Lote",
					//	dataField: "Lote",
					//	visible: (ptro_gen_IntInventarioLote == 1) ? true : false
					//},
					{
					    caption: "Producto",
					    dataField: "Producto",
					    visible: false
					}

                ]
            });


        });

    }


    /// Salidas ///
    function LimpiarSalidas(idProducto) {



        //Cargar Grid gridProductos
        $("#gridProductosSalidas").dxDataGrid({
            dataSource: "",
            showBorders: true,
            onToolbarPreparing: function (e) {
                var dataGrid = e.component;

                e.toolbarOptions.items.unshift({

                    location: "after",
                    widget: "dxButton",
                    options: {
                        icon: "refresh", elementAttr: { title: "Actualizar" },
                        onClick: function () {
                            ObtenerSalidas(idProducto);
                        }
                    }
                })
            },
            columns: [

					{
					    dataField: "Empresa",
					    caption: "Empresa",
					    visible: false
					},
					{
					    caption: "Tr",
					    dataField: "Tr",
					},
					{
					    caption: "Descripcion",
					    dataField: "Descripcion",
					},
					{
					    caption: "Documento",
					    dataField: "Doc",
					},
					{
					    caption: "Fecha",
					    dataField: "Fecha",
					    dataType: "date",
					    format: "yyyy-MM-dd",
					},
					{
					    caption: "Tercero",
					    dataField: "Tercero",
					},
					{
					    caption: "Nombre",
					    dataField: "Nombre",
					},
					{
					    caption: "Cantidad",
					    dataField: "Cantidad",
					},
					{
					    caption: "Valor",
					    dataField: "Valor",
					},
					{
					    caption: "Costo",
					    dataField: "Costo",
					    visible: false
					},
					//{
					//	caption: "Serie",
					//	dataField: "Serie",
					//},
					//{
					//	caption: "Lote",
					//	dataField: "Lote",
					//	visible: (ptro_gen_IntInventarioLote == 1) ? true : false
					//},
					{
					    caption: "Producto",
					    dataField: "Producto",
					    visible: false
					}

            ]
        });

    }

    function ObtenerSalidas(idProducto) {


        SrvProductos.ObtenerSalidas(idProducto).then(function (response) {

            //var costo = response[0].Mostrar_Costo;

            //Cargar Grid gridProductos
            $("#gridProductosSalidas").dxDataGrid({
                dataSource: response,
                "export": {
                    enabled: true,
                    fileName: "Saldo Producto",
                    id: "BtnExportar",
                    allowExportSelectedData: false, texts: { exportAll: "Exportar a Excel" }
                },
                allowColumnReordering: true,
                allowColumnResizing: true,
                columnAutoWidth: true,
                rowAlternationEnabled: true,
                showRowLines: true,
                showColumnLines: true,
                showBorders: true,
                filterRow: {
                    visible: true,
                    applyFilter: "auto"
                },
                headerFilter: {
                    visible: true
                },
                paging: {
                    pageSize: 5
                },
                pager: {
                    showPageSizeSelector: true,
                    allowedPageSizes: [5, 10, 20],
                    showInfo: true
                },

                onCellPrepared: function (options) {
                    var fieldData = options.value,
                    fieldHtml = "";
                    try {

                        if (options.column.dataField == "Valor" || options.column.dataField == "Costo") {
                            if (fieldData != undefined) {
                                var resultado = FormatoHgi.monto(fieldData, ptro_gen_valor_decimales);
                                options.cellElement.html(resultado);
                            }
                        }
                    } catch (error) {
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
                                ObtenerSalidas(idProducto);
                            }
                        }
                    })
                },
                columns: [

					{
					    dataField: "Empresa",
					    caption: "Empresa",
					    visible: false
					},
					{
					    caption: "Tr",
					    dataField: "Tr",
					},
					{
					    caption: "Descripcion",
					    dataField: "Descripcion",
					},
					{
					    caption: "Documento",
					    dataField: "Doc",
					},
					{
					    caption: "Fecha",
					    dataField: "Fecha",
					    dataType: "date",
					    format: "yyyy-MM-dd",
					},
					{
					    caption: "Tercero",
					    dataField: "Tercero",
					},
					{
					    caption: "Nombre",
					    dataField: "Nombre",
					},
					{
					    caption: "Cantidad",
					    dataField: "Cantidad",
					},
					{
					    caption: "Valor",
					    dataField: "Valor",
					},
					{
					    caption: "Costo",
					    dataField: "Costo",
					    //visible: costo
					},
					//{
					//	caption: "Serie",
					//	dataField: "Serie",
					//},
					//{
					//	caption: "Lote",
					//	dataField: "Lote",
					//	visible: (ptro_gen_IntInventarioLote == 1) ? true : false
					//},
					{
					    caption: "Producto",
					    dataField: "Producto",
					    visible: false
					}

                ]

            });


        });

    }


    //************************************************

    /*PESTAÑA PROVEEDORES*/

    //var ProductosTercero_Storage = [], guardando_detalle_producto_tercero = false;
    //AlmacenProductosTercero = new DevExpress.data.ArrayStore({
    //    key: "IdSeguridad",
    //    data: ProductosTercero_Storage
    //});

    //function Maestro_ProductosTercero_Obtener() {
    //    ProductosTercero_Storage = [];
    //    AlmacenProductosTercero = new DevExpress.data.ArrayStore({
    //        key: "IdSeguridad",
    //        data: ProductosTercero_Storage
    //    });

    //    SrvProductosTercero.Obtener("*", CodigoProductoGlobal, 1).then(function (response) {
    //        $rootScope.ConsultarProductosProveedor(response);
    //        CargarItemBlanco();
    //    });
    //}

    //function CargarItemBlanco() {
    //    producto_proveedor_en_blanco.forEach(function (d) {
    //        item = d;
    //        AlmacenProductosTercero.push([{ type: "insert", data: item }]);
    //    });
    //}

    //$rootScope.CargarProductosProveedor = function (data) {
    //    if (data != "") {
    //        data.forEach(function (d) {
    //            ProductosTercero_Storage = d;
    //            AlmacenProductosTercero.push([{ type: "insert", data: ProductosTercero_Storage }]);
    //        });
    //    }
    //}

    //function producto_proveedor_pendiente_Por_Actualizar(index) {
    //    $("#txtproducto_proveedor_Boton_" + index).show();
    //    $("#txtproducto_proveedor_Boton_" + index).dxButton({ accessKey: "si" });
    //}

    //function GestionarProductoProveedor(detalle, index) {
    //    detalle = {
    //        "IdSeguridad": detalle.IdSeguridad,
    //        "StrProducto": CodigoProductoGlobal,
    //        "StrTercero": $("#txt_filtro_Producto_Proveedor_Tercero_" + index).val(),
    //        "IntOrden": detalle.IntOrden,
    //        "IntPrecio": detalle.IntPrecio,
    //        "StrMoneda": $("#txt_filtro_Producto_Proveedor_Moneda_" + index).val(),
    //        "StrRefTercero": detalle.StrRefTercero,
    //    }
    //    $rootScope.GuardarProductoProveedorCtrl(detalle, index);
    //}

    ////Guardar Detalle del documento
    //$rootScope.GuardarProductoProveedorCtrl = function (detalle, index) {

    //    if (detalle.IdSeguridad == undefined || detalle.IdSeguridad == "") {

    //        //validación para que no guarde dos veces el mismo detalle
    //        if (guardando_detalle_producto_tercero) {
    //            DevExpress.ui.notify("El proceso anterior, aun no ha ternimado", 'error', 3000);
    //            return false;
    //        } else {
    //            guardando_detalle_producto_tercero = true;
    //        }

    //        SrvProductosTercero.Guardar(detalle, 1, true).then(function (data) {
    //            $("#txtproducto_proveedor_Boton_" + index).hide();
    //            ConsecutivoProductoProveedor = 0;
    //            Maestro_ProductosTercero_Obtener();
    //            setTimeout(function () {
    //                $('#txt_filtro_Producto_Proveedor_Tercero_' + (index + 1)).focus();
    //                guardando_detalle_producto_tercero = false;
    //            }, 1000);

    //        }, function (response) { guardando_detalle_producto_tercero = false; });
    //    } else {
    //        SrvProductosTercero.Editar(detalle, 1, true).then(function (data) {
    //            $("#txtproducto_proveedor_Boton_" + index).hide();
    //            ConsecutivoProductoProveedor = 0;
    //            Maestro_ProductosTercero_Obtener();
    //            setTimeout(function () {
    //                $('#txt_filtro_Producto_Proveedor_Tercero_' + (index + 1)).focus();
    //                guardando_detalle_pago_en_proceso = false;
    //            }, 1000);
    //        });
    //    }
    //}

    //function EliminarProductoProveedor(IdSeguridad) {
    //    SrvProductosTercero.Eliminar(IdSeguridad, 1).then(function (data) {
    //        AlmacenProductosTercero.push([{
    //            type: "remove",
    //            key: IdSeguridad
    //        }]);

    //        $("#gridProductosProveedores").dxDataGrid("instance").refresh();
    //    });
    //}


    //Tecla Enter TarifasRteFte
    //$scope.TeclaEnterProductos_TarifasRteFteCtrl = function (data) {
    //TeclaEnterProductos_TarifasRteFte("txt_hgi_TarifasRteFte");
    //console.log("prueba");

    //}




});



//Tecla Enter TarifasRteFte
//function TeclaEnterProductos_TarifasRteFte() {
//    angular.element('#GestionProductosController').scope().TeclaEnterProductos_TarifasRteFteCtrl();
//}



//var producto_proveedor_en_blanco = [{
//    "IdSeguridad": "",
//    "StrTercero": "",
//    "IntOrden": "",
//    "IntPrecio": "",
//    "StrMoneda": "",
//    "StrRefTercero": "",
//}];

const listaCaptura = [{
    ID: 0,
    Descripcion: 'Cantidad',
}, {
    ID: 1,
    Descripcion: 'Peso',
}];

const listaAIU = [{
    ID: 0,
    Descripcion: 'Ninguno',
}, {
    ID: 1,
    Descripcion: 'AIU',
}, {
    ID: 2,
    Descripcion: 'Administración',
}, {
    ID: 3,
    Descripcion: 'Imprevistos',
}, {
    ID: 4,
    Descripcion: 'Bolsa',
}];

//Gestionar consulta y edición
function ProductosIrAConsulta() {
    $("#PnlGridProducctos").show();
    $("#PnlGestionProducctos").hide();
}

function ProductosIrAGestion() {
    $("#PnlGridProducctos").hide();
    $("#PnlGestionProducctos").show();
}