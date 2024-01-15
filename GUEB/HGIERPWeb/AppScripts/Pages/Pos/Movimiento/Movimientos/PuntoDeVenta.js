//variables globales del documento
var txt_hgi_PuntoDeVenta_Transaccion;
var txt_hgi_PuntoDeVenta_Tercero;
var txt_hgi_PuntoDeVenta_Bodega;
var txt_hgi_PuntoDeVenta_Parametro1;
var txt_hgi_Documento_Pedido = '0';
var txt_hgi_PuntoDeVenta_Bodega_D = '0';
var txt_hgi_Documento_Ccosto = '0';
var txt_hgi_Documento_SubCcosto = '0';
var txt_hgi_Documento_CboDocumentoClase = '0';
var txt_hgi_Documento_transaccion_ref = '0';
var txt_hgi_Documento_Moneda = '0';
var txt_hgi_PuntoDeVenta_FormasPagoDIAN;
var txt_hgi_Documento_Sucursal = '0';
var txt_hgi_Documento_NotasDIAN = '0';
var txt_hgi_Documento_CptoDocAdicional = '0';
var txt_hgi_Documento_Transaccion_Pedido;
var codPermiso_PuntoDeVenta = "2640213";

var documento_idControlProducto = "";
var documento_detalle_activo = {};
var documento_detalle_pendiente = [];
var Datos_F4_Producto = [];
var consecutivoProducto = 0;
var documento_detalle_modificado = false;

var Documento_Indice = 100;
var Documento_Banco_Pago_Indice = 2000;
var documento_productos = [];

var Agregar = false;
var Editar = false;
var Eliminar = false;

var AlmacenDocumentos = new DevExpress.data.ArrayStore({
    key: "IdSeguridad",
    data: documento_productos,
});

var guardando_detalle_en_proceso = false;

//Variables del formulario
var UltimoDocumentoConsultado = "";
var txt_hgi_Documento_idSeguridad = "";
var txt_hgi_Documento_fecha = new Date().toDateString();
var txt_hgi_DocRef = "0";
var txt_hgi_PuntoDeVenta_Documento = "";
var txt_hgi_Documento_Plazo = "0";
var txt_hgi_Documento_Descuento = "0";
var txt_hgi_Documento_fecha_vence = new Date().toDateString();
var txt_hgi_Documento_fecha1 = new Date().toDateString();
var txt_hgi_Documento_fecha2 = new Date().toDateString();
var txt_hgi_Documento_fecha3 = new Date().toDateString();
var txt_hgi_Documento_fecha4 = new Date().toDateString();
var txt_hgi_documento_observaciones = "";
var txt_hgi_documento_totales_manuales = 0;
var txt_hgi_PuntoDeVenta_Vendedor = "0";
var configuracion_transaccion_documento = {
    configuracion_transaccion_documento: 0,
    fecha_inicial_periodo: txt_hgi_Documento_fecha,
    existencia: false,
    control_existencias: 0,
    costo: false,
    control_costo: 0,
    //cantidad_minima: 1,
    valida_precio_minimo: false,
    det_mostrar_costo: false,
    det_capturar_costo: false,
    det_valida_cantidad: false,
    det_asume_cantidad: 0, //Campo IntCantidadUno no asume(0)/asume(1)/sugiere(2) cantidad del producto
    det_cantidad_minima: 0, //Campo IntCantidadMinima dice la cantidad minima del producto
    det_mostrar_valordesc: false,
    det_mostrar_pordesc: false,
    det_mostrar_sucursal: false,
    det_mostrar_ccosto: false,
    det_mostrar_subccosto: false,
    banco_en_pos: false,
    encabezado_maneja_bodega: false,
    encabezado_maneja_bodega_d: false,
    encabezado_maneja_pedido: false,
    encabezado_pedido_transaccion: "",
    encabezado_captura_cartera: false,
    encabezado_cartera_predeterminada: false,
    encabezado_maneja_sucursal: false,
    encabezado_maneja_ccosto: false,
    encabezado_maneja_Subccosto: false,
    encabezado_totales_manuales: false,
    encabezado_maneja_Vendedor: false,
    encabezado_maneja_VendedorUsuario: false,
    parametro1: false,
    //impuestos_incluidos: false,
    defecto_doc_adicional: "",
    defecto_tercero: "",
    defecto_Clase: "",
    defecto_FPAnticipos: "",
    defecto_bodega: "",
    defecto_bodega_d: "",
    defecto_centro_costo: "",
    defecto_sub_centro_costo: "",
    defecto_sucursales: "",
    defecto_transaccion: "",
    defecto_forma_de_pago: "",
    defecto_concepto_doc_adicional: "",
    mensaje_control_rangos: "",
};
var documento_maneja_consecutivo = false;
var txt_hgi_Documento_Referencia1 = "";

var DocumentosPagosPos_Storage = [];

var AlmacenDocumentosPagosPos = new DevExpress.data.ArrayStore({
    key: "IdSeguridad",
    data: DocumentosPagosPos_Storage
});

var
Datos_DocumentosPago_Fecha,
Datos_DocumentosPago_F_Pago,
Datos_DocumentosPago_Banco,
Datos_DocumentosPago_Pago,
Datos_DocumentosPago_Diferencia,
Datos_DocumentosPago_Observaciones;

var detalle_pagoPos_en_blanco = {
    Cambio: "0",
    Pagado: "0",
    pago: [{
        "IdSeguridad": "",
        "IntTransaccion": "",
        "IntDocumento": "",
        "IdRegistro": "",
        "IntForPago": "",
        "StrBanco": "0",
        "StrDocref": "",
        "IntValor": 0,
        "StrTransref": "0",
    }]
};

var guardando_doc_pago_en_proceso = false;
var valor_cambio = 0;

var opciones_btndian = [
	//{ id: 1, name: "Enviar", icon: "check" },
	{ id: 2, name: "XML", icon: "file" },
	{ id: 3, name: "PDF", icon: "exportpdf" },
];

var opciones_btndian2 = [
	{ id: 1, name: "Enviar", icon: "check" },
];

//Objeto para saber en que fila esta el usuario
var detalle_documento_actual = {
    "IdSeguridad": ""
}

// Datos producto vacío
var detalle_en_blanco = {
    habilitar_documento: true,
    detalles: [{
        "StrProducto": "",
        "StrDescripcion": "",
        "IntGratis": 0,
        "IntBienCubierto": 0,
        //"IntCantidad": (configuracion_transaccion_documento.det_asume_cantidad == 0) ? 0: configuracion_transaccion_documento.det_cantidad_minima,
        "IntCantidad": 0,
        "IntValorUnitario": 0,
        "IntValorUnitarioSin": 0,
        "IntValorTotal": 0,
        "IntTotal": 0,
        "IntValorIva": 0,
        "IdSeguridad": "",
        "IntValorDescuento": 0,
        "IntVrImpuesto1": 0,
        "IntVrImpuesto2": 0,
        "IntPorDescuento": 0,
        "CantidadMaxima": 0,
        "StrSucursal": "0",
        "StrCCosto": "0",
        "StrSubCCosto": "0"
    }]
};

var txtDocumento_Lista_Transacciones = "";
var txtDocumento_Numero_Documento = "";
var fecha_inicio = new Date().toDateString();
var fecha_fin = new Date().toDateString();

//Controlador de consulta de documentos
/*
app.controller('DocumentosConsultaController', function DocumentosConsultaController($scope, $rootScope, $location, SrvComboTabla, SrvListaGenerica, SrvDocumentos, SrvTransacciones, SrvConceptosNotasDIAN, SrvConceptosDocAdicionalDIAN, SrvDocumentosElectronicos, SrvParametrosAno) {

    txtDocumento_Lista_Transacciones = "";
    txtDocumento_Numero_Documento = "";
    fecha_inicio = new Date().toDateString();
    fecha_fin = new Date().toDateString();

    var now = new Date().toDateString();
    sessionStorage.removeItem("DocEdit");
    //Tercero
    SrvListaGenerica.ObtenerFiltro({
        Titulo: "Tercero",
        Nombre: 'Filtro_PuntoDeVenta_Tercero',
        urlapi: '/api/Terceros/Obtener?valida_permiso=false',
        //urlapi2: '/api/Terceros/Consultar?valida_permiso=false',
        //urlapi3: '/api/Terceros/ConsultarPorCodigo?codigo_identificacion=',
        ValidarVacio: true,
        index: 4,
        LargoCodigo: 4,
        LargoTexto: 8,
        Campo_Codigo: "StrIdTercero",
        Campo_Descripcion: "StrNombre",
        Campo_Seguridad: "IdSeguridad",
        EsFiltro: true
    }).then(function (Datos) {
        $scope.Filtro_PuntoDeVenta_Tercero = Datos;
    });

    // Fecha Inicial
    $("#Documento_Consulta_FechaInicial").dxDateBox({
        value: now,
        width: '100%',
        displayFormat: "yyyy-MM-dd",
        onValueChanged: function (data) {
            fecha_inicio = new Date(data.value).toISOString();
            $("#Documento_Consulta_FechaFinal").dxDateBox({ min: fecha_inicio });
        }

    });

    // Fecha Final
    $("#Documento_Consulta_FechaFinal").dxDateBox({
        value: now,
        width: '100%',
        displayFormat: "yyyy-MM-dd",
        onValueChanged: function (data) {
            fecha_fin = new Date(data.value).toISOString();
            $("#Documento_Consulta_FechaInicial").dxDateBox({ max: fecha_fin });
        }

    });

    //Carga de transacciones
    SrvTransacciones.ObtenerSinPermiso().then(function (datos) {
        var DocumentosDatosTransacciones = function () {
            return new DevExpress.data.CustomStore({
                loadMode: "raw",
                key: "Codigo",
                load: function () {
                    return JSON.parse(JSON.stringify(datos));
                }
            });
        };



        $("#filtros_PuntoDeVenta_Transaccion").dxDropDownBox({
            dropDownOptions: { width: 500 },
            valueExpr: "Codigo",
            placeholder: "Seleccione un Item",
            displayExpr: "Descripcion",
            showClearButton: true,
            dataSource: DocumentosDatosTransacciones(),
            contentTemplate: function (e) {
                var value = e.component.option("value"),
					$dataGrid = $("<div>").dxDataGrid({
					    dataSource: e.component.option("dataSource"),
					    allowColumnResizing: true,
					    columns:
							[
								 {
								     caption: "Id",
								     dataField: "Codigo",
								     width: "15%"
								 },
								 {
								     caption: "Descripción",
								     dataField: "Descripcion",
								     title: "Descripcion",

								 }],
					    hoverStateEnabled: true,
					    paging: { enabled: true, pageSize: 10 },
					    filterRow: { visible: true },
					    scrolling: { mode: "virtual" },
					    height: 300,
					    selection: { mode: "multiple" },
					    selectedRowKeys: value,
					    onSelectionChanged: function (selectedItems) {
					        var keys = selectedItems.selectedRowKeys;
					        e.component.option("value", keys);
					        txtDocumento_Lista_Transacciones = keys;
					    }
					});

                dataGrid = $dataGrid.dxDataGrid("instance");

                e.component.on("valueChanged", function (args) {
                    var value = args.value;
                    dataGrid.selectRows(value, false);



                    $("#filtros_PuntoDeVenta_Transaccion").dxDropDownBox({
                        buttons: [{
                            name: "btnaceptar",
                            location: "before",
                            options: {
                                icon: "check",
                                type: "default",
                                visible: true,
                                onClick: function () {
                                    $("#filtros_PuntoDeVenta_Transaccion").dxDropDownBox("instance").close();
                                    $("#filtros_PuntoDeVenta_Transaccion").dxDropDownBox({
                                        buttons: [{
                                            options: {
                                                visible: false,
                                            }
                                        }]
                                    });

                                }
                            }
                        }]
                    });



                });

                return $dataGrid;
            }
        });


        $("#Documento_Consulta_FechaInicial").dxDateBox({ value: new Date().toDateString() });
        $("#Documento_Consulta_FechaFinal").dxDateBox({ value: new Date().toDateString() });
    });


    $("#filtros_Documento_NumeroDocumento").dxNumberBox({
        onValueChanged: function (data) {
            txtDocumento_Numero_Documento = data.value;
        }
    });

    $scope.ButtonOptionsConsultar = {
        text: 'Consultar',
        type: 'default',
        tabIndex: 5,
        onClick: function (e) {
            $rootScope.ObtenerDocumentos(txtDocumento_Lista_Transacciones, fecha_inicio, fecha_fin, txtDocumento_Numero_Documento, txt_hgi_Filtro_PuntoDeVenta_Tercero);

            var filtros = {
                transacciones: (txtDocumento_Lista_Transacciones == undefined || txtDocumento_Lista_Transacciones == "") ? "" : txtDocumento_Lista_Transacciones,
                fecha_inicio: new Date(fecha_inicio).toDateString(),
                fecha_fin: new Date(fecha_fin).toDateString(),
                documento: (txtDocumento_Numero_Documento == undefined || txtDocumento_Numero_Documento == "") ? "" : txtDocumento_Numero_Documento,
                tercero: (txt_hgi_Filtro_PuntoDeVenta_Tercero == undefined || txt_hgi_Filtro_PuntoDeVenta_Tercero == "") ? "" : txt_hgi_Filtro_PuntoDeVenta_Tercero
            };
            var filtrojson = JSON.stringify(filtros);
            sessionStorage.setItem("Filtro_Documentos", filtrojson);
        }
    };


    $scope.ButtonOptionsLimpiarFiltro = {
        icon: "clearformat",
        tabIndex: 6,
        onClick: function (e) {
            sessionStorage.removeItem("Filtro_Documentos");
            $("#filtros_PuntoDeVenta_Transaccion").dxDropDownBox({ value: "" });
            Set_Filtro_PuntoDeVenta_Tercero("");
            txtDocumento_Lista_Transacciones = "";
            $("#filtros_Documento_NumeroDocumento").dxNumberBox({ value: "" });
            $("#Documento_Consulta_FechaInicial").dxDateBox({ value: new Date().toDateString() });
            $("#Documento_Consulta_FechaFinal").dxDateBox({ value: new Date().toDateString() });

        },
        onInitialized: function (e) {
            setTimeout(function () {
                $('div[data-dx-button="ButtonOptionsLimpiarFiltro"]').prop('title', 'Limpiar Filtros');
            }, 1000);
        }
    };



    //Obtener lista de documentos
    $rootScope.ObtenerDocumentos = function (Transacciones, f_inicio, f_fin, Documento, Tercero) {
        SrvDocumentos.ObtenerGeneral(Transacciones, f_inicio, f_fin, Documento, Tercero).then(function (Documentos) {
            Eliminar = Documentos.Eliminar;
            Editar = Documentos.Editar;
            Agregar = Documentos.Ingresar;
            Documentos = Documentos.Datos;
            $("#ListagridDocumentos").dxDataGrid({
                "export": {
                    enabled: true,
                    fileName: "Documentos",
                    id: "BtnExportar",
                    allowExportSelectedData: false, texts: { exportAll: "Exportar a Excel" }
                },
                dataSource: Documentos,
                rowAlternationEnabled: true,
                showRowLines: true,
                showColumnLines: true,
                showBorders: true,
                focusedRowEnabled: true,
                allowColumnResizing: true,
                keyExpr: "IdSeguridad",
                filterRow: {
                    visible: true,
                    applyFilter: "auto"
                },
                headerFilter: {
                    visible: Agregar
                },
                //paging: {
                //	pageSize: 10000
                //},
                //pager: {
                //	showPageSizeSelector: true,
                //	allowedPageSizes: [10000, 15, 20],
                //	showInfo: true
                //},
                columnChooser: {
                    enabled: true,
                    mode: "select",
                    title: "Selector de Columnas"
                },
                onToolbarPreparing: function (e) {
                    var dataGrid = e.component;

                    e.toolbarOptions.items.unshift({

                        location: "after",
                        widget: "dxButton",
                        options: {
                            icon: "refresh", elementAttr: { title: "Actualizar" },
                            onClick: function () {
                                $rootScope.ObtenerDocumentos(txtDocumento_Lista_Transacciones, fecha_inicio, fecha_fin, txtDocumento_Numero_Documento, txt_hgi_Filtro_PuntoDeVenta_Tercero);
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
					            $("#lblPuntoDeVenta_UltimoDocumento").text('');
					            Set_PuntoDeVenta_Transaccion('');
					            txt_hgi_PuntoDeVenta_Documento = "";
					            $("#txtPuntoDeVenta_Documento").val('');
					            PuntoDeVenta_LimpiarDocumento();
					            DocumentosIrAGestion();

					            // Enfocar por defecto lista Transacciones
					            var indexTransaccion = $("#PuntoDeVenta_Transaccion").dxLookup("instance").option().tabIndex;
					            indexTransaccion = indexTransaccion - 1;
					            envia_foco_al_siguiente_campo(indexTransaccion);
					        }
					    }
					})
                },
                onContentReady: function (e) {
                    if (Agregar) {
                        $("#BtnAgregarDocumento").dxButton({
                            icon: "plus",
                            onClick: function (e) {
                                //console.log("Funcion para crear nuevo Documento");
                            }
                        });
                    }
                },
                onFocusedRowChanged: function (e) {
                    try {
                        CodigoProductoGlobal = e.row.key;
                    } catch (e) {
                        $("#ListagridDocumentos").dxDataGrid("instance").refresh();
                    }
                }
                , onCellPrepared: function (options) {
                    var fieldData = options.value,
						fieldHtml = "";
                    try {

                        if (options.column.dataField == "IntTotal" || options.column.dataField == "IntValor" || options.column.dataField == "IntSubtotal" || options.column.dataField == "IntDDescuento" || options.column.dataField == "IntVrImpuesto1" || options.column.dataField == "IntIva" || options.column.dataField == "IntNeto" || options.column.dataField == "IntRetFte") {
                            if (fieldData != undefined) {
                                var resultado = FormatoHgi.monto(fieldData, ptro_gen_valor_decimales);
                                options.cellElement.html(resultado);
                            }
                        }
                    } catch (err) {
                    }

                }
				, columns: [
				{
				    caption: "Gestión",
				    width: "auto",
				    cellTemplate: function (container, options) {

				        ///***********************************************************************


				        ///***********************************************************************


				        //var linkPDF = (options.data.facturae.StrRutaPDF != null && options.data.facturae.StrRutaPDF != "") ? '<a style="margin-top:-15px; margin-left:10px; display: inline-block;"   href="' + options.data.facturae.StrRutaPDF + '" target="_blank"; class="icon-file-pdf" title="ver PDF"></a>' : ""
				        var linkPDF = '<a style="margin-left:10px; display: inline-block; cursor:pointer;" title="Imprimir" class="icon-file-pdf" title="ver PDF"></a>';

				        //var linkXML = (options.data.facturae.StrRutaXML != null && options.data.facturae.StrRutaXML != "") ? '<a style="margin-top:-15px; margin-left:10px; display: inline-block;"   href="' + options.data.facturae.StrRutaXML + '" target="_blank"; class="icon-file-xml" title="ver XML"></a>' : ""
				        var linkXML = (options.data.facturae.StrRutaXML != null && options.data.facturae.StrRutaXML != "") ? '<a style="margin-left:10px; display: inline-block; cursor:pointer;"    class="icon-file-xml" title="ver XML"></a>' : ""

				        try {
				            Editar = (Editar == true || Editar == "visibility") ? "visibility" : "hidden";
				        } catch (e) { }


				        try {
				            Eliminar = (Eliminar == true || Eliminar == "visibility") ? "visibility" : "hidden";
				        } catch (e) { }


				        $("<div>")
							.append(
								$("<a style=' display: inline-block;  margin-right:10px; visibility:" + Editar + " '  title='Editar' class='dx-link dx-link-edit dx-icon-edit' ></a>&nbsp;&nbsp; ").dxButton({
								    elementAttr: { title: "Editar" },
								    onClick: function () {
								        sessionStorage.setItem("DocEdit", options.data.IdSeguridad);
								        $rootScope.EditarDocumento();
								    }
								}).removeClass("dx-button dx-button-normal dx-widget")
						)
						.append(
								$("<a style=' display: inline-block; visibility:" + Eliminar + "' class='dx-link dx-link-delete dx-icon-trash'></a>&nbsp;&nbsp;").dxButton({
								    elementAttr: { title: "Eliminar" },
								    onClick: function () {
								        LoadSwalConfirm('error', 'Proceso', '¿Desea eliminar el registro ?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', EliminarDocumento, options.data.IdSeguridad);
								    }
								}).removeClass("dx-button dx-button-normal dx-widget")
						).append(
								$(linkPDF).dxButton({
								    elementAttr: { title: "Vista Previa" },
								    onClick: function () {

								        if (options.data.tipo_documento > 0) {
								            if (options.data.facturae.StrRutaPDF != null && options.data.facturae.StrRutaPDF) {
								                //window.open(options.data.facturae.StrRutaPDF);

								                $.ajax({
								                    url: sessionStorage.getItem("RutaServicios") + '/api/DocumentosElectronicos/ObtenerURLArchivo', type: 'POST',
								                    data: {
								                        id_transaccion: options.data.StrTransaccion,
								                        doc_idSeguridad: options.data.facturae.IdSeguridad,
								                        url_archivo: options.data.facturae.StrRutaPDF,
								                        tipo: 0
								                    },
								                    headers:
													{
													    'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
													},
								                    success: function (datos) {
								                        //Abrimos url del archivo
								                        window.open(datos);
								                    }
								                });

								            } else {

								                if (options.data.IdSeguridad == null) {
								                    LoadSwalBasic('error', 'Proceso', "Documento sin Id de Seguridad", 'btn btn-danger', 'Aceptar');
								                } else {
								                    SrvDocumentosElectronicos.ObtenerDocumento(options.data.IdSeguridad, options.data.StrTransaccion).then(function (data) {
								                        if (data.Ruta_Plataforma != "No se encontró una configuración para el ambiente y la versión solicitados.") {
								                            window.open(data.Ruta_Plataforma + "/Views/ReportDesigner/ReportViewer.aspx?Documento=" + data.Documento + "&Configuracion=" + data.Configuracion);
								                        } else {
								                            LoadSwalBasic('error', 'Proceso', "Debe configurar un ambiente en la transacción", 'btn btn-danger', 'Aceptar');
								                        }
								                    });
								                }
								            }
								        }
								        else {

								            $.ajax({
								                url: sessionStorage.getItem("RutaServicios") + '/api/ObtenerAutenticacion', type: 'GET',
								                headers:
												{
												    'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
												},
								                success: function (datos) {
								                    OpenNewWindowPost(sessionStorage.getItem("RutaServicios") + "/Views/ReportViewer.aspx", {
								                        auth: JSON.stringify(datos),
								                        id_seguridad: options.data.IdSeguridad,
								                        tipo_documento: options.data.tipo_transaccion,
								                        codigo_transaccion: options.data.StrTransaccion,
								                        numero_documento: options.data.documento
								                    });
								                }
								            });
								        }

								    }
								}).removeClass("dx-button dx-button-normal dx-widget")
						).append(
								$(linkXML).dxButton({
								    onClick: function () {
								        $.ajax({
								            url: sessionStorage.getItem("RutaServicios") + '/api/DocumentosElectronicos/ObtenerURLArchivo', type: 'POST',
								            data: {
								                id_transaccion: options.data.StrTransaccion,
								                doc_idSeguridad: options.data.facturae.IdSeguridad,
								                url_archivo: options.data.facturae.StrRutaXML,
								                tipo: 1
								            },
								            headers:
											{
											    'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
											},
								            success: function (datos) {
								                //Abrimos url del archivo
								                window.open(datos);
								            }
								        });
								    }
								}).removeClass("dx-button dx-button-normal dx-widget")
						)
							.append($(""))
							.appendTo(container);
				    }
				},

				{
				    dataField: "IdSeguridad",
				    visible: false
				}, {
				    caption: "Transacción",
				    dataField: "IntTransaccion",
				    dataType: "string",
				}, {
				    caption: "Documento",
				    dataField: "IntDocumento",
				    dataType: "string",
				}, {
				    caption: "Doc. Ref",
				    dataField: "IntDocRef",
				    dataType: "string",
				    visible: false
				}
				, {
				    caption: "Fecha",
				    dataField: "DatFecha",
				    dataType: "date",
				    format: "yyyy-MM-dd",
				}, {
				    caption: "Vencimiento",
				    dataField: "DatVencimiento",
				    dataType: "date",
				    format: "yyyy-MM-dd",
				    visible: false
				}, {
				    caption: "Identificación",
				    dataField: "StrTercero",
				}, {
				    caption: "Nombre",
				    dataField: "Nombre_Tercero",
				    dataType: "string"
				},
				{
				    caption: "Total",
				    dataField: "IntTotal",

				}, {
				    caption: "Valor",
				    dataField: "IntValor",

				    visible: false
				},
				{
				    caption: "Sub total",
				    dataField: "IntSubtotal",

				    visible: false
				},
				{
				    caption: "Descuento",
				    dataField: "IntDDescuento",

				    visible: false
				},
				{
				    caption: "Imp. Consumo",
				    dataField: "IntVrImpuesto1",

				    visible: false
				},
                {
                    caption: "Impuesto2",
                    dataField: "IntVrImpuesto2",
                    visible: false
                },
				{
				    caption: "Iva",
				    dataField: "IntIva",

				    visible: false
				},
				{
				    caption: "Neto",
				    dataField: "IntNeto",

				    visible: false
				},
				{
				    caption: "RetFte",
				    dataField: "IntRetFte",

				    visible: false
				}


				]

                //Totales
				, summary: {
				    totalItems: [
					{
					    column: "IntTotal",
					    summaryType: "sum",
					    displayFormat: "{0}",
					    customizeText: function (data) {
					        return FormatoHgi.monto(data.value, ptro_gen_valor_decimales);
					    }
					},
					{
					    column: "IntValor",
					    summaryType: "sum",
					    displayFormat: "{0}",
					    customizeText: function (data) {
					        return FormatoHgi.monto(data.value, ptro_gen_valor_decimales);
					    }
					},
					{
					    column: "IntSubtotal",
					    summaryType: "sum",
					    displayFormat: "{0}",
					    customizeText: function (data) {
					        return FormatoHgi.monto(data.value, ptro_gen_valor_decimales);
					    }
					}, {
					    column: "IntDDescuento",
					    summaryType: "sum",
					    displayFormat: "{0}",
					    customizeText: function (data) {
					        return FormatoHgi.monto(data.value, ptro_gen_valor_decimales);
					    }
					},
					{
					    column: "IntVrImpuesto1",
					    summaryType: "sum",
					    displayFormat: "{0}",
					    customizeText: function (data) {
					        return FormatoHgi.monto(data.value, ptro_gen_valor_decimales);
					    }
					},
                    {
                        column: "IntVrImpuesto2",
                        summaryType: "sum",
                        displayFormat: "{0}",
                        customizeText: function (data) {
                            return FormatoHgi.monto(data.value, ptro_gen_valor_decimales);
                        }
                    },
					{
					    column: "IntIva",
					    summaryType: "sum",
					    displayFormat: "{0}",
					    customizeText: function (data) {
					        return FormatoHgi.monto(data.value, ptro_gen_valor_decimales);
					    }
					},
					{
					    column: "IntNeto",
					    summaryType: "sum",
					    displayFormat: "{0}",
					    customizeText: function (data) {
					        return FormatoHgi.monto(data.value, ptro_gen_valor_decimales);
					    }
					},
					{
					    column: "IntRetFte",
					    summaryType: "sum",
					    displayFormat: "{0}",
					    customizeText: function (data) {
					        return FormatoHgi.monto(data.value, ptro_gen_valor_decimales);
					    }
					}
				    ]
				}

            });

            //Se valida nuevamente porque el proceso se ejcuta mas rapido que la carga del tercero, por lo que se hace una segunda validación al terminar de cargar los datos del filtro
            if (sessionStorage.getItem("Filtro_Documentos") != undefined) {
                //Consulta la información guarda en cache
                var datos = JSON.parse(sessionStorage.getItem("Filtro_Documentos"));
                if (datos.tercero != "") {
                    try {
                        Set_Filtro_PuntoDeVenta_Tercero(datos.tercero);
                    } catch (e) {

                    }
                }
            }


        });
    }

    if (sessionStorage.getItem("Filtro_Documentos") != undefined) {
        //Consulta la información guarda en cache
        var datos = JSON.parse(sessionStorage.getItem("Filtro_Documentos"));
        $rootScope.ObtenerDocumentos(datos.transacciones, datos.fecha_inicio, datos.fecha_fin, datos.documento, datos.tercero);

        setTimeout(function () {

            txtDocumento_Lista_Transacciones = datos.transacciones;
            $("#filtros_PuntoDeVenta_Transaccion").dxDropDownBox({ value: datos.transacciones });
            $("#Documento_Consulta_FechaInicial").dxDateBox({ value: new Date(datos.fecha_inicio).toDateString() });
            $("#Documento_Consulta_FechaFinal").dxDateBox({ value: new Date(datos.fecha_fin).toDateString() });
            $("#filtros_Documento_NumeroDocumento").dxNumberBox({ value: datos.documento });
            if (datos.tercero != "") {
                try {
                    Set_Filtro_PuntoDeVenta_Tercero(datos.tercero);
                } catch (e) {

                }
            }
        }, 1000);
    } else {
        //Consultar con la fecha actual por defecto
        $rootScope.ObtenerDocumentos("", new Date().toDateString(), new Date().toDateString(), "", "");
    }



    //Eliminar Documento
    function EliminarDocumento(IdSeguridad) {
        SrvDocumentos.Eliminar(IdSeguridad).then(function (data) {
            $("#lblPuntoDeVenta_existencia").text("");
            try {
                if (data != "" && data != undefined) {
                    LoadSwalBasic('error', 'Proceso', data, 'btn btn-danger', 'Aceptar');
                }
            } catch (e) {
                //Se coloca esta validación ya que no siempre llega esta propiedad
            }
            $rootScope.ObtenerDocumentos(txtDocumento_Lista_Transacciones, fecha_inicio, fecha_fin, txtDocumento_Numero_Documento, txt_hgi_Filtro_PuntoDeVenta_Tercero);
        });
    }

    //Ajuste Inventario Documento
    function AjusteDocumento(IdSeguridad) {

        SrvDocumentos.AjusteDocumento(IdSeguridad).then(function (data) {

            DevExpress.ui.notify("Documento guardado con exito", 'success', 3000);
            $("#txtPuntoDeVenta_Documento").val(data.IntDocumento);
            txt_hgi_PuntoDeVenta_Documento = data.IntDocumento;
            txt_hgi_Documento_idSeguridad = data.IdSeguridad;
            ConsultarDetalleProductos(data);
        });

    }


});
*/

var ValidarGestionDocumentoDetalle = "ValidarGestionDocumentoDetalle";
var formImprimirDocsLote = "formImprimirDocsLote";

// Definir variables
let Datos_PuntoDeVenta_StrIdCaja,
    Datos_PuntoDeVenta_StrIdUsuario,
    puntoDeVenta_listaCajas;

// Controlador de gestión de Punto de venta
app.controller('PuntoDeVentaController', function PuntoDeVentaController($scope, $routeParams, $rootScope, $location, SrvComboTabla, SrvDocumentos, SrvTransacciones, SrvUsuarios, SrvUsuariosPerfil, SrvConceptosNotasDIAN, SrvConceptosDocAdicionalDIAN, SrvDocumentosElectronicos, SrvProductos, SrvTerceros, SrvCajas) {

    var url_pdf = '';
    var url_xml = '';
    var url_auditoria = '';

    var validar_modalPuntoDeVenta = "validar_modalPuntoDeVenta";
    $("#validar_modalPuntoDeVenta").dxValidationSummary({
        validationGroup: validar_modalPuntoDeVenta
    });

    var ValidarPuntoDeVenta = "ValidarPuntoDeVenta";
    $("#summary_documento").dxValidationSummary({
        validationGroup: ValidarPuntoDeVenta
    });

    var ValidarGestionDocumentoPedido = "ValidarGestionDocumentoPedido";
    $("#summary_documento_Pedido").dxValidationSummary({
        validationGroup: ValidarGestionDocumentoPedido
    });

    $("#summary_documento_detalle").dxValidationSummary({
        validationGroup: ValidarGestionDocumentoDetalle,
    });

    // Obtener datos usuario actual
    const usuario_actual = JSON.parse(sessionStorage.getItem("DatosUsuario"));

    // Obtener usuario actual
    Datos_PuntoDeVenta_StrIdUsuario = usuario_actual[0].StrIdUsuario;

    // Obtener tab index
    let PuntoDeVenta_TabIndex = codPermiso_PuntoDeVenta + '0';
    PuntoDeVenta_TabIndex = parseInt(PuntoDeVenta_TabIndex);

    /**
     * Obtener cajas
     * 
     * Se valida el perfil si es administrador para cargar la lista completa de cajas
     * Sino, solo se cargan las que tenga el usuario asignadas.
     */
    SrvUsuariosPerfil.ObtenerPerfilAdmin(Datos_PuntoDeVenta_StrIdUsuario).then(function (resp) {
        PerfilAdmin = resp;
        
        // Validar si el usuario es administrador
        if (PerfilAdmin) {
            // Consulta todas las cajas disponibles (Activas y abiertas)
            //puntoDeVenta_listaCajas = CargarListaLookup("/api/Cajas/ConsultarNew?valida_permiso=false", "modalPuntoDeVenta_Caja", "Lista de cajas", "StrIdCaja", "StrDescripcion", PuntoDeVenta_TabIndex);
            $('#modalPuntoDeVenta_Caja').dxLookup({
			    dataSource: DevExpress.data.AspNet.createStore({
				    key: 'StrIdCaja',
				    loadUrl: sessionStorage.getItem("RutaServicios") + "/api/Cajas/ConsultarNew?valida_permiso=false&activas=false&estados=false",
				    loadParams: { select: "[ 'StrIdCaja', 'StrDescripcion', 'IntActiva', 'IntEstado']" },
				    onBeforeSend: function (method, ajaxOptions) {
				        ajaxOptions.data.sort = '[{"selector":' + "'StrDescripcion'" + ', "desc":false}]'
					    ajaxOptions.headers = {
						    'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
					    };
				    }
			    }),
			    onOpened: function (e) {
				    var abriendo = true;

				    if (e.component._customClass == undefined) {
					    $("#" + e.component._popupContentId + " > div.dx-lookup-search-wrapper > div > div > div.dx-texteditor-input-container > input").keyup(function (event) {
						    if (event.char == undefined) {
							    event.char = false;
						    } else {
							    event.char = abriendo;
						    }

						    if (e.component._customClass != undefined) {

							    if (!event.char) {

								    if (event.key == "Enter") {
								        $('#modalPuntoDeVenta_Caja').dxLookup("instance").close();
									    event.char = false;
								    }
							    }
						    } else {
							    e.component._customClass = "";
						    }
					    });
				    } else {
					    e.component._customClass = undefined;
				    }
			    },
			    // Add propiedad ID/class solo si la validación dell focus en Config no funcionó
			    closeOnOutsideClick: true,
			    searchMode: "contains",
			    searchExpr: ['StrIdCaja', 'StrDescripcion'],
			    //value: (cellInfo.value == undefined) ? valor : cellInfo.value,
			    valueExpr: 'StrIdCaja',
			    displayExpr: 'StrDescripcion',
			    showPopupTitle: false,
			    placeholder: "Seleccionar caja",
			    useNativeScrolling: true,
			    cancelButtonText: "Cancelar",
			    showClearButton: true,
			    onClosed: function (e) {
			        // Obtener valor seleccionado en la lista
			        let itemSeleccionado = e.component._options._optionManager._options.value;
                    
			        // Validar seleccionaron un item de la lista
			        if (itemSeleccionado) {
                        // Enfocar el siguiente campo
			            envia_foco_al_siguiente_campo(e.component._options._optionManager._options.tabIndex);

			            return;
			        }

			        // Enfocar el campo actual
			        envia_foco_al_siguiente_campo(e.component._options._optionManager._options.tabIndex -1);
			    },
			    fieldTemplate: function (datos) {
				    try {
					    return datos['StrDescripcion'];
				    } catch (e) { }
			    },
			    dropDownOptions: {
			        title: 'Lista de cajas',
			    },
			    itemTemplate: function (datos) {
				    try {
					    return datos['StrIdCaja'] + ' - ' + datos['StrDescripcion'];
				    } catch (e) { }
			    },
		    });
        } else {
            // Consultar cajas asignadas al usuario
            // puntoDeVenta_listaCajas = CargarListaLookup("/api/Cajas/ConsultarAsignado?valida_permiso=false", "modalPuntoDeVenta_Caja", "Lista de cajas", "StrIdCaja", "StrDescripcion", PuntoDeVenta_TabIndex);
            $('#modalPuntoDeVenta_Caja').dxLookup({
			    dataSource: DevExpress.data.AspNet.createStore({
				    key: 'StrIdCaja',
				    loadUrl: sessionStorage.getItem("RutaServicios") + "/api/Cajas/ConsultarAsignado?valida_permiso=false&activas=false&estados=false",
				    loadParams: { select: "[ 'StrIdCaja', 'StrDescripcion', 'IntActiva', 'IntEstado']" },
				    onBeforeSend: function (method, ajaxOptions) {
				        ajaxOptions.data.sort = '[{"selector":' + "'StrDescripcion'" + ', "desc":false}]'
					    ajaxOptions.headers = {
						    'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
					    };
				    }
			    }),
			    onOpened: function (e) {
				    var abriendo = true;

				    if (e.component._customClass == undefined) {
					    $("#" + e.component._popupContentId + " > div.dx-lookup-search-wrapper > div > div > div.dx-texteditor-input-container > input").keyup(function (event) {
						    if (event.char == undefined) {
							    event.char = false;
						    } else {
							    event.char = abriendo;
						    }

						    if (e.component._customClass != undefined) {

							    if (!event.char) {

								    if (event.key == "Enter") {
								        $('#modalPuntoDeVenta_Caja').dxLookup("instance").close();
									    event.char = false;
								    }
							    }
						    } else {
							    e.component._customClass = "";
						    }
					    });
				    } else {
					    e.component._customClass = undefined;
				    }
			    },
			    // Add propiedad ID/class solo si la validación dell focus en Config no funcionó
			    closeOnOutsideClick: true,
			    searchMode: "contains",
			    searchExpr: ['StrIdCaja', 'StrDescripcion'],
			    //value: (cellInfo.value == undefined) ? valor : cellInfo.value,
			    valueExpr: 'StrIdCaja',
			    displayExpr: 'StrDescripcion',
			    showPopupTitle: false,
			    placeholder: "Seleccionar caja",
			    useNativeScrolling: true,
			    cancelButtonText: "Cancelar",
			    showClearButton: true,
			    onClosed: function (e) {
			        // Obtener valor seleccionado en la lista
			        let itemSeleccionado = e.component._options._optionManager._options.value;
                    
			        // Validar seleccionaron un item de la lista
			        if (itemSeleccionado) {
                        // Enfocar el siguiente campo
			            envia_foco_al_siguiente_campo(e.component._options._optionManager._options.tabIndex);

			            return;
			        }

			        // Enfocar el campo actual
			        envia_foco_al_siguiente_campo(e.component._options._optionManager._options.tabIndex -1);
			    },
			    fieldTemplate: function (datos) {
				    try {
					    return datos['StrDescripcion'];
				    } catch (e) { }
			    },
			    dropDownOptions: {
			        title: 'Lista de cajas',
			    },
			    itemTemplate: function (datos) {
				    try {
					    return datos['StrIdCaja'] + ' - ' + datos['StrDescripcion'];
				    } catch (e) { }
			    },
            });

            // Deshabilitar campo Usuario
            $("#modalPuntoDeVenta_Usuario").dxLookup({ disabled: true, readOnly: true, tabIndex: -1 });

            // Actualizar index botón Ingresar
            $("#PuntoDeVenta_ModalSeleccionarCaja_BtnIngresar").dxButton({ tabIndex: 26402131 });
        }

        // Enfocar caja del modal Seleccionar caja
        let index = PuntoDeVenta_TabIndex - 1;
        envia_foco_al_siguiente_campo(index);
    });

    /**
     * Popup Seleccionar caja
     */
    // Caja
    const PuntoDeVenta_ModalSeleccionarCaja_Caja = $("#modalPuntoDeVenta_Caja").dxLookup({
        tabIndex: PuntoDeVenta_TabIndex,
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (e) {
            // Obtener valor del campo
            Datos_PuntoDeVenta_StrIdCaja = e.value;

            // Obtener index
            var index = $("#modalPuntoDeVenta_Caja").dxLookup("instance").option().tabIndex;

            // Validar si el campo está vacío = no han seleccionado una caja
            if (Datos_PuntoDeVenta_StrIdCaja === null || Datos_PuntoDeVenta_StrIdCaja === '') {
                // Enfocar caja del modal Seleccionar caja
                PuntoDeVenta_ModalSeleccionarCaja_Caja.focus();
            } else {
                // Enfocar al siguiente campo			
                envia_foco_al_siguiente_campo(index);
            }
        },
    }).dxValidator({
        validationGroup: validar_modalPuntoDeVenta,
        validationRules: [
            {
                type: 'required',
                message: 'Caja requerido(a)'
            },
        ]
    }).dxLookup('instance');

    // Usuario
    CargarListaLookup("/api/Usuarios/ConsultarNew?valida_permiso=false", "modalPuntoDeVenta_Usuario", "Usuarios", "StrIdUsuario", "StrNombre", PuntoDeVenta_TabIndex);
    const PuntoDeVenta_ModalSeleccionarCaja_Usuario = $("#modalPuntoDeVenta_Usuario").dxLookup({
        //disabled: true,
        //readOnly: true,
        tabIndex: PuntoDeVenta_TabIndex + 1,
        value: Datos_PuntoDeVenta_StrIdUsuario,
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (e) {
            // Obtener valor del campo
            Datos_PuntoDeVenta_StrIdUsuario = e.value;

            // Obtener index del campo
            var index = $("#modalPuntoDeVenta_Usuario").dxLookup("instance").option().tabIndex;

            // Validar campo vacío
            if (Datos_PuntoDeVenta_StrIdUsuario == '' || Datos_PuntoDeVenta_StrIdUsuario == null) {
                // Enfocar Usuario                
                setTimeout(function () {
                    PuntoDeVenta_ModalSeleccionarCaja_Usuario.focus();
                }, 1000);
            } else {
                // Enfocar siguiente campo			
                envia_foco_al_siguiente_campo(index);
            }
        },
    }).dxValidator({
        validationGroup: validar_modalPuntoDeVenta,
        validationRules: [
            {
                type: 'required',
                message: 'Usuario requerido(a)'
            },
        ]
    }).dxLookup('instance');

    // Botón Ingresar
    $("#PuntoDeVenta_ModalSeleccionarCaja_BtnIngresar").dxButton({
        text: "Ingresar",
        type: "success",
        tabIndex: PuntoDeVenta_TabIndex + 2,
        validationGroup: validar_modalPuntoDeVenta,
        onClick: function (e) {
            // Validar si todos los campos del formulario están llenos
            var result = e.validationGroup.validate();
            if (result.isValid) {

                // Ingresar a la caja
                PuntoDeVenta_IrGestion();

                // Enfocar campo Transacciones
                PuntoDeVenta_Transaccion.focus();
            }
        },
    });

    // Botón Cancelar
    $("#PuntoDeVenta_ModalSeleccionarCaja_BtnCancelar").dxButton({
        text: "Cancelar",
        //type: "default",
        tabIndex: -1,
        onClick: function (e) {
            // Cerrar pestaña
            $('#TabsMenu .dx-item.dx-tab.dx-tab-selected .dx-icon-close').click();
        },
    });

    /** PESTAÑA GENERAL **/
    // Transacciones
    let PuntoDeVenta_Transaccion = CargarListaLookup("/api/Transacciones/ObtenerLista?transaccion_tipo_pos=true", "PuntoDeVenta_Transaccion", "Transacciones", "IntIdTransaccion", "StrDescripcion", PuntoDeVenta_TabIndex);
    PuntoDeVenta_Transaccion = $("#PuntoDeVenta_Transaccion").dxLookup({
        tabIndex: PuntoDeVenta_TabIndex + 3,
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (e) {
            // Obtener valor del campo
            txt_hgi_PuntoDeVenta_Transaccion = e.value;

            // Obtener index del campo
            var indexCampo = $("#PuntoDeVenta_Transaccion").dxLookup("instance").option().tabIndex;

            // Validar si el campo está vacío
            if (txt_hgi_PuntoDeVenta_Transaccion == undefined || txt_hgi_PuntoDeVenta_Transaccion == '') {
                // Limpiar documento
                $("#lblPuntoDeVenta_UltimoDocumento").text('');
                Set_PuntoDeVenta_Transaccion('');
                txt_hgi_PuntoDeVenta_Documento = "";
                $("#txtPuntoDeVenta_Documento").val('');
                $("#txtPuntoDeVenta_DocumentoNew").dxNumberBox({ value: '' });
                PuntoDeVenta_LimpiarDocumento();

                // Agregar validación
                $("#PuntoDeVenta_Transaccion").dxLookup({
                    // ...
                    validationMessagePosition: 'right'
                }).dxValidator({
                    validationGroup: ValidarPuntoDeVenta,
                    validationRules: [{
                        type: "required",
                        message: "Debe seleccionar la transacción"
                    }]
                });

                // Enfocar Transacciones
                setTimeout(function () {
                    PuntoDeVenta_Transaccion.focus();
                }, 1000);
            } else {
                //// True para que entre al proceso de consultar la configuración de la transacción
                //Tecla_Enter_Transaccion = true;

                // Limpiar formulario de gestión
                $('#txtPuntoDeVenta_Documento').val("");
                $("#txtPuntoDeVenta_DocumentoNew").dxNumberBox({ value: '' });
                txt_hgi_PuntoDeVenta_Documento = "";                

                // Cargar configuración de la transacción
                //$scope.TeclaEnterDocumentoTransaccionesCtrl(txt_hgi_PuntoDeVenta_Transaccion);
                $scope.PuntoDeVenta_ObtenerConfiguracionTransaccion(txt_hgi_PuntoDeVenta_Transaccion);              

                // Enfocar siguiente campo
                //envia_foco_al_siguiente_campo(indexTransaccion);
                //setTimeout(function () {
                //    PuntoDeVenta_Documento.focus();
                //}, 1000);
            }
        },
    }).dxLookup('instance');

    // Documento
    const PuntoDeVenta_Documento = $("#txtPuntoDeVenta_DocumentoNew").dxNumberBox({
        value: 0,
        //tabIndex: PuntoDeVenta_TabIndex + 4,
        //label: 'Documento',
        //step: 1,
        showSpinButtons: true,
        showClearButton: true,
        inputAttr: {
            'aria-label': 'Documento',
            style: "font-weight: bold; font-size: 14Px;",
        },
        format: '#',
        onInput: function (data) {
            // Obtener valor del campo
            txt_hgi_PuntoDeVenta_Documento = data.value;

            // Desactivar botones de acción del documento si el campo está vacío
            if (txt_hgi_Documento_idSeguridad != "" && txt_hgi_Documento_idSeguridad != undefined) {
                $("#PuntoDeVenta_BtnGuardarDocumento").dxButton({ disabled: true });
                $("#PuntoDeVenta_BtnImprimirDocumento").dxButton({ disabled: true });
                $("#PuntoDeVenta_BtnEliminarDocumento").dxButton({ disabled: true });
                $("#PuntoDeVenta_BtnDian").dxDropDownButton({ disabled: true });
                $("#PuntoDeVenta_BtnPago").dxButton({ disabled: true });
                $("#PuntoDeVenta_BtnAjuste").dxButton({ disabled: true });
                $("#PuntoDeVenta_GridProductos").dxDataGrid({ disabled: true });
            }
        },
        onValueChanged: function (data) {
            // Obtener valor del campo
            txt_hgi_PuntoDeVenta_Documento = data.value;

            // Desactivar botones de acción del documento si el campo está vacío
            if (txt_hgi_Documento_idSeguridad != "" && txt_hgi_Documento_idSeguridad != undefined) {
                $("#PuntoDeVenta_BtnGuardarDocumento").dxButton({ disabled: true });
                $("#PuntoDeVenta_BtnImprimirDocumento").dxButton({ disabled: true });
                $("#PuntoDeVenta_BtnEliminarDocumento").dxButton({ disabled: true });
                $("#PuntoDeVenta_BtnDian").dxDropDownButton({ disabled: true });
                $("#PuntoDeVenta_BtnPago").dxButton({ disabled: true });
                $("#PuntoDeVenta_BtnAjuste").dxButton({ disabled: true });
                $("#PuntoDeVenta_GridProductos").dxDataGrid({ disabled: true });
            }
        },
        onKeyDown: function (data) {
            // Obtener evento
            let teclaPresionada = data.event.key;            

            // Validar si presionaron la tecla Enter
            if (teclaPresionada == "Enter") {
                // Obtener ID del documento
                //txt_hgi_PuntoDeVenta_Documento = $("#txtPuntoDeVenta_Documento").val();
                txt_hgi_PuntoDeVenta_Documento = data.component._formattedValue;

                // Valiar si el documento está vacío
                if (!txt_hgi_PuntoDeVenta_Documento) {
                    // Obtener index del campo actual
                    var indexCampo = $("#txtPuntoDeVenta_DocumentoNew").dxNumberBox("instance").option().tabIndex;

                    // Enfocar siguiente campo
                    envia_foco_al_siguiente_campo(indexCampo);
                    //PuntoDeVenta_Fecha.focus();

                    return;
                }

                // Habilitar botones de acción para el documento
                $("#PuntoDeVenta_BtnGuardarDocumento").dxButton({ disabled: false });
                $("#PuntoDeVenta_BtnImprimirDocumento").dxButton({ disabled: false });
                $("#PuntoDeVenta_BtnEliminarDocumento").dxButton({ disabled: false });
                $("#PuntoDeVenta_BtnDian").dxDropDownButton({ disabled: false });
                $("#PuntoDeVenta_BtnPago").dxButton({ disabled: false });
                $("#PuntoDeVenta_BtnAjuste").dxButton({ disabled: false });

                ////Activamos el tab de General
                //PuntoDeVenta_ActivarTabGeneral();            

                // Consultar documento
                PuntoDeVenta_ConsultarDocumento(txt_hgi_PuntoDeVenta_Documento);
            }

            // Abrir modal Cargar pedido
            if (teclaPresionada == "F9") {
                if (txt_hgi_PuntoDeVenta_Transaccion != "" && configuracion_transaccion_documento.encabezado_maneja_pedido) {
                    abrirModal('modal_Documento_Pedidos');

                    // Limpiar campos modal
                    Set_Documento_Transaccion_Pedido("");
                    $("#Documento_Inicial_Pedido").dxNumberBox({ value: 0 });

                    // Cargar valores campo
                    Set_Documento_Transaccion_Pedido(configuracion_transaccion_documento.encabezado_pedido_transaccion);

                    imagen_de_carga = false;
                    SrvTransacciones.ConsultarDocumentoConsecutivo(configuracion_transaccion_documento.encabezado_pedido_transaccion).then(function (ultimo_consecutivo) {
                        $("#Documento_Inicial_Pedido").dxNumberBox({
                            value: ultimo_consecutivo
                        });
                    });

                    // Enfocar campo Transacción pedido
                    var indexTransPedido = $("#Documento_Transaccion_Pedido").dxLookup("instance").option().tabIndex;
                    indexTransPedido = indexTransPedido - 1;
                    envia_foco_al_siguiente_campo(indexTransPedido);
                }
            }

            // Al presionar F8 abrir modal Cargar documento
            if (teclaPresionada == "F8") {
                if (txt_hgi_PuntoDeVenta_Transaccion != "" && configuracion_transaccion_documento.encabezado_carga_documento_F8) {
                    // Abrir modal
                    abrirModal('PuntoDeVenta_ModalCargarDocumento');

                    ///Actualiza_Maestro_PuntoDeVenta_ModalCargarDocumento_Transaccion(Datos_hgi_Documento_Transaccion);
                    //Set_PuntoDeVenta_ModalCargarDocumento_Transaccion(txt_hgi_PuntoDeVenta_Transaccion);

                    $('#PuntoDeVenta_ModalCargarDocumento_Transaccion').dxLookup({ value: txt_hgi_PuntoDeVenta_Transaccion });
                    imagen_de_carga = false;

                    // Consulta el último documento de la transacción
                    SrvTransacciones.ConsultarDocumentoConsecutivo(txt_hgi_PuntoDeVenta_Transaccion).then(function (ultimo_consecutivo) {
                        $("#PuntoDeVenta_ModalCargarDocumento_Documento").dxNumberBox({ value: ultimo_consecutivo, max: ultimo_consecutivo });
                        txt_hgi_PuntoDeVenta_Documento = ultimo_consecutivo;
                    });

                    // Enfocar campo Transacción del modal Cargar documento
                    var indexTransaccion = $("#PuntoDeVenta_ModalCargarDocumento_Transaccion").dxLookup("instance").option().tabIndex;
                    indexTransaccion = indexTransaccion - 1;
                    envia_foco_al_siguiente_campo(indexTransaccion);
                }
            }
        }
    }).dxNumberBox('instance');
    //.dxValidator({
    //    validationGroup: ValidarPuntoDeVenta,
    //    validationRules: [{
    //        type: "range",
    //        max: 1,
    //        min: 0,
    //        message: "Porcentaje de descuento fuera de rango"
    //    }]
    //});

    // Enter campo Documento
    //$("#txtPuntoDeVenta_Documento").off("keydown");

    // Detectar si presionan cualquier tecla en el campo Documento
    //$("#txtPuntoDeVenta_Documento").keydown(function (data) {
    //    // Validar si presionaron la tecla Enter
    //    if (data.key == "Enter") {
    //        // Obtener ID del documento
    //        txt_hgi_PuntoDeVenta_Documento = $("#txtPuntoDeVenta_Documento").val();

    //        // Valiar si el documento está vacío
    //        if (!txt_hgi_PuntoDeVenta_Documento) {
    //            // Obtener index del campo anterior
    //            var indexCampo = $("#PuntoDeVenta_Transaccion").dxLookup("instance").option().tabIndex;

    //            // Enfocar siguiente campo
    //            envia_foco_al_siguiente_campo(indexCampo);

    //            return;
    //        }

    //        // Habilitar botones de acción para el documento
    //        $("#PuntoDeVenta_BtnGuardarDocumento").dxButton({ disabled: false });
    //        $("#PuntoDeVenta_BtnImprimirDocumento").dxButton({ disabled: false });
    //        $("#PuntoDeVenta_BtnEliminarDocumento").dxButton({ disabled: false });
    //        $("#PuntoDeVenta_BtnDian").dxDropDownButton({ disabled: false });
    //        $("#PuntoDeVenta_BtnPago").dxButton({ disabled: false });
    //        $("#PuntoDeVenta_BtnAjuste").dxButton({ disabled: false });

    //        ////Activamos el tab de General
    //        //PuntoDeVenta_ActivarTabGeneral();            
            
    //        // Consultar documento
    //        PuntoDeVenta_ConsultarDocumento(txt_hgi_PuntoDeVenta_Documento);
    //    }

    //    // Abrir modal Cargar pedido
    //    if (data.key == "F9") {
    //        if (txt_hgi_PuntoDeVenta_Transaccion != "" && configuracion_transaccion_documento.encabezado_maneja_pedido) {
    //            abrirModal('modal_Documento_Pedidos');

    //            // Limpiar campos modal
    //            Set_Documento_Transaccion_Pedido("");
    //            $("#Documento_Inicial_Pedido").dxNumberBox({ value: 0 });

    //            // Cargar valores campo
    //            Set_Documento_Transaccion_Pedido(configuracion_transaccion_documento.encabezado_pedido_transaccion);

    //            imagen_de_carga = false;
    //            SrvTransacciones.ConsultarDocumentoConsecutivo(configuracion_transaccion_documento.encabezado_pedido_transaccion).then(function (ultimo_consecutivo) {
    //                $("#Documento_Inicial_Pedido").dxNumberBox({
    //                    value: ultimo_consecutivo
    //                });
    //            });

    //            // Enfocar campo Transacción pedido
    //            var indexTransPedido = $("#Documento_Transaccion_Pedido").dxLookup("instance").option().tabIndex;
    //            indexTransPedido = indexTransPedido - 1;
    //            envia_foco_al_siguiente_campo(indexTransPedido);
    //        }
    //    }

    //    // Al presionar F8 abrir modal Cargar documento
    //    if (data.key == "F8") {
    //        if (txt_hgi_PuntoDeVenta_Transaccion != "" && configuracion_transaccion_documento.encabezado_carga_documento_F8) {
    //            // Abrir modal
    //            abrirModal('PuntoDeVenta_ModalCargarDocumento');

    //            ///Actualiza_Maestro_PuntoDeVenta_ModalCargarDocumento_Transaccion(Datos_hgi_Documento_Transaccion);
    //            //Set_PuntoDeVenta_ModalCargarDocumento_Transaccion(txt_hgi_PuntoDeVenta_Transaccion);

    //            $('#PuntoDeVenta_ModalCargarDocumento_Transaccion').dxLookup({ value: txt_hgi_PuntoDeVenta_Transaccion });
    //            imagen_de_carga = false;

    //            // Consulta el último documento de la transacción
    //            SrvTransacciones.ConsultarDocumentoConsecutivo(txt_hgi_PuntoDeVenta_Transaccion).then(function (ultimo_consecutivo) {
    //                $("#PuntoDeVenta_ModalCargarDocumento_Documento").dxNumberBox({ value: ultimo_consecutivo, max: ultimo_consecutivo });
    //                txt_hgi_PuntoDeVenta_Documento = ultimo_consecutivo;
    //            });

    //            // Enfocar campo Transacción del modal Cargar documento
    //            var indexTransaccion = $("#PuntoDeVenta_ModalCargarDocumento_Transaccion").dxLookup("instance").option().tabIndex;
    //            indexTransaccion = indexTransaccion - 1;
    //            envia_foco_al_siguiente_campo(indexTransaccion);
    //        }
    //    }
    //});

    //$("#txtPuntoDeVenta_Documento").change(function (data) {
    //    if (txt_hgi_Documento_idSeguridad != "" && txt_hgi_Documento_idSeguridad != undefined) {
    //        $("#PuntoDeVenta_BtnGuardarDocumento").dxButton({ disabled: true });
    //        $("#PuntoDeVenta_BtnImprimirDocumento").dxButton({ disabled: true });
    //        $("#PuntoDeVenta_BtnEliminarDocumento").dxButton({ disabled: true });
    //        $("#PuntoDeVenta_BtnDian").dxDropDownButton({ disabled: true });
    //        $("#PuntoDeVenta_BtnPago").dxButton({ disabled: true });
    //        $("#PuntoDeVenta_BtnAjuste").dxButton({ disabled: true });
    //        $("#PuntoDeVenta_GridProductos").dxDataGrid({ disabled: true });
    //    }
    //});

    // Fecha del documento
    const PuntoDeVenta_Fecha = $("#PuntoDeVenta_txtDocumento_Fecha").dxDateBox({
        //tabIndex: PuntoDeVenta_TabIndex + 5,
        value: txt_hgi_Documento_fecha,
        dataType: "date",
        accessKey: "txtDocumento_Fecha",
        displayFormat: "yyyy-MM-dd",
        label: 'Fecha',
        onValueChanged: function (data) {
            if (data.value == "") {
                txt_hgi_Documento_fecha = "";
            } else {
                txt_hgi_Documento_fecha = new Date(data.value).toDateString();
                $("#PuntoDeVenta_Fecha_Vence").dxDateBox({ min: txt_hgi_Documento_fecha });
            }
        },
        onKeyDown: function (data) {
            if (data.event.key == "Enter") {
                //TeclaEnterDocumento("txtDocumento_Fecha");

                // Obtener index del campo anterior
                var indexCampo = $("#PuntoDeVenta_txtDocumento_Fecha").dxDateBox("instance").option().tabIndex;

                // Enfocar siguiente campo
                envia_foco_al_siguiente_campo(indexCampo);
            }
        }
    }).dxDateBox('instance');

    // Terceros
    CargarListaLookup("api/Terceros/Obtener?valida_permiso=false", "PuntoDeVenta_Tercero", "Terceros", "StrIdTercero", "StrNombre", PuntoDeVenta_TabIndex);
    const PuntoDeVenta_Tercero = $("#PuntoDeVenta_Tercero").dxLookup({
        //tabIndex: PuntoDeVenta_TabIndex + 6,
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        label: 'Tercero',
        onValueChanged: function (e) {
            // Obtener valor del campo
            txt_hgi_PuntoDeVenta_Tercero = e.value;

            // Obtener index del campo
            var indexCampo = $("#PuntoDeVenta_Tercero").dxLookup("instance").option().tabIndex;

            if (txt_hgi_PuntoDeVenta_Tercero == undefined || txt_hgi_PuntoDeVenta_Tercero == '') {
                // Agregar validación
                $("#PuntoDeVenta_Tercero").dxLookup({
                    // ...
                    validationMessagePosition: 'right'
                }).dxValidator({
                    validationGroup: ValidarPuntoDeVenta,
                    validationRules: [{
                        type: "required",
                        message: "Debe seleccionar el tercero"
                    }]
                });

                // Enfocar Tercero
                envia_foco_al_siguiente_campo(indexCampo -1);
            } else {
                $scope.TeclaEnterDocumentoTercerosCtrl(txt_hgi_PuntoDeVenta_Tercero);

                // Enfocar siguiente campo			
                envia_foco_al_siguiente_campo(indexCampo);
            }
        },
    });

    // Vendedores
    CargarListaLookup("api/Vendedores/ObtenerLista?valida_permiso=false", "PuntoDeVenta_Vendedor", "Vendedores", "StrIdVendedor", "StrNombre", PuntoDeVenta_TabIndex);
    const PuntoDeVenta_Vendedor = $("#PuntoDeVenta_Vendedor").dxLookup({
        //tabIndex: PuntoDeVenta_TabIndex + 7,
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        label: 'Vendedor',
        onValueChanged: function (e) {
            // A function that is executed after slecct is changed.
            txt_hgi_PuntoDeVenta_Vendedor = e.value;
            var index = $("#PuntoDeVenta_Vendedor").dxLookup("instance").option().tabIndex;

            if (txt_hgi_PuntoDeVenta_Vendedor == undefined || txt_hgi_PuntoDeVenta_Vendedor == '') {

                // Agregar validación
                $("#PuntoDeVenta_Vendedor").dxLookup({
                    // ...
                    validationMessagePosition: 'right'
                }).dxValidator({
                    validationGroup: ValidarPuntoDeVenta,
                    validationRules: [{
                        type: "required",
                        message: "Debe seleccionar el vendedor"
                    }]
                });

                // Enfocar Vendedor
                PuntoDeVenta_Vendedor.focus();
            } else {
                $scope.TeclaEnterDocumentoVendedorCtrl(txt_hgi_PuntoDeVenta_Vendedor);
            }

            // Enfocar siguiente campo			
            envia_foco_al_siguiente_campo(index);
        },
    });

    // Bodegas
    CargarListaLookup("api/Bodegas/ObtenerLista?valida_permiso=false", "PuntoDeVenta_Bodega", "Bodegas", "IntIdBodega", "StrBodega", PuntoDeVenta_TabIndex);
    const PuntoDeVenta_Bodega = $("#PuntoDeVenta_Bodega").dxLookup({
        //tabIndex: PuntoDeVenta_TabIndex + 8,
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        label: 'Bodega',
        onValueChanged: function (e) {
            // Obtener valor del campo
            txt_hgi_PuntoDeVenta_Bodega = e.value;

            // Obtener index del campo
            var index = $("#PuntoDeVenta_Bodega").dxLookup("instance").option().tabIndex;

            if (txt_hgi_PuntoDeVenta_Bodega == undefined || txt_hgi_PuntoDeVenta_Bodega == '') {
                // Agregar validación
                $("#PuntoDeVenta_Bodega").dxLookup({
                    // ...
                    validationMessagePosition: 'right'
                }).dxValidator({
                    validationGroup: ValidarPuntoDeVenta,
                    validationRules: [{
                        type: "required",
                        message: "Debe seleccionar la bodega"
                    }]
                });

                // Enfocar Bodega
                PuntoDeVenta_Bodega.focus();
            } else {
                $scope.TeclaEnterDocumentoBodegaCtrl(txt_hgi_PuntoDeVenta_Bodega);

                // Enfocar siguiente campo			
                envia_foco_al_siguiente_campo(index);
            }
        },
    });

    // Parámetros 1
    CargarListaLookup("api/DocParametro1/ConsultarNew?valida_permiso=false", "PuntoDeVenta_Parametro1", "Parámetros", "StrIdCodigo", "StrDescripcion", PuntoDeVenta_TabIndex);
    const PuntoDeVenta_Parametro1 = $("#PuntoDeVenta_Parametro1").dxLookup({
        //tabIndex: PuntoDeVenta_TabIndex + 9,
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        label: 'Parámetro 1',
        onValueChanged: function (e) {
            // A function that is executed after slecct is changed.
            txt_hgi_PuntoDeVenta_Parametro1 = e.value;
            var index = $("#PuntoDeVenta_Parametro1").dxLookup("instance").option().tabIndex;

            if (txt_hgi_PuntoDeVenta_Parametro1 == undefined || txt_hgi_PuntoDeVenta_Parametro1 == '' || txt_hgi_PuntoDeVenta_Parametro1 == null) {
                // Agregar validación
                $("#PuntoDeVenta_Parametro1").dxLookup({}).dxValidator({
                    validationGroup: ValidarPuntoDeVenta,
                    validationRules: [{
                        type: "required",
                        message: "Campo requerido."
                    }]
                });

                // Enfocar campo actual
                PuntoDeVenta_Parametro1.focus();
            } else {
                //$scope.TeclaEnterDocumentoBodegaCtrl(txt_hgi_PuntoDeVenta_Parametro1);
                // Enfocar siguiente campo			
                envia_foco_al_siguiente_campo(index);
            }
        },
    });

    // BodegasD
    /* CargarListaLookup("api/Bodegas/ObtenerLista?valida_permiso=false", "PuntoDeVenta_Bodega_D", "Bodegas D", "IntIdBodega", "StrBodega", PuntoDeVenta_TabIndex);
    const PuntoDeVenta_BodegaD = $("#PuntoDeVenta_Bodega_D").dxLookup({
        tabIndex: PuntoDeVenta_TabIndex + 10,
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        label: 'Bodega D',
        onValueChanged: function (e) {
            // Obtener valor del campo
            txt_hgi_PuntoDeVenta_Bodega_D = e.value;

            // Obtener index del campo
            var index = $("#PuntoDeVenta_Bodega_D").dxLookup("instance").option().tabIndex;

            if (txt_hgi_PuntoDeVenta_Bodega_D == undefined || txt_hgi_PuntoDeVenta_Bodega_D == '') {
                // Agregar validación
                $("#PuntoDeVenta_Bodega_D").dxLookup({
                    // ...
                    validationMessagePosition: 'right'
                }).dxValidator({
                    validationGroup: ValidarPuntoDeVenta,
                    validationRules: [{
                        type: "required",
                        message: "Debe seleccionar la Bodega D"
                    }]
                });

                // Enfocar Bodega_D
                PuntoDeVenta_BodegaD.focus();
            } else {
                //$scope.TeclaEnterDocumentoBodega_DCtrl(txt_hgi_PuntoDeVenta_Bodega_D); // No existe la función
                //$scope.TeclaEnterDocumentoBodegaCtrl(txt_hgi_PuntoDeVenta_Bodega_D);

                // Enfocar siguiente campo			
                envia_foco_al_siguiente_campo(index);
            }
        },
    });
    */

    // Pedidos
    /* var listaLookupPedido = CargarListaLookup("", "Documento_Pedido", "Pedidos", "Codigo", "Descripcion", 1);
    var listaDocumentoPedido = $("#Documento_Pedido").dxLookup({
        tabIndex: 7,
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        label: 'Pedidos',
        onValueChanged: function (e) {
            // A function that is executed after slecct is changed.

            txt_hgi_Documento_Pedido = e.value;
            var index = $("#Documento_Pedido").dxLookup("instance").option().tabIndex;

            if (txt_hgi_Documento_Pedido == undefined || txt_hgi_Documento_Pedido == '') {
                // Enfocar Pedido
                listaLookupPedido.focus();
            } else {
                $scope.TeclaEnterDocumentoPedidoCtrl(txt_hgi_Documento_Pedido);
            }

            // Enfocar siguiente campo			
            envia_foco_al_siguiente_campo(index);
        },
    });
    */

    // Transacciones Referencia
    /* //var listaLookupTransaccionR = CargarListaLookup("api/Transacciones/ObtenerLista?valida_permiso=false", "Documento_transaccion_ref", "Transacción de referencia", "IntIdTransaccion", "StrDescripcion", 2);
    var listaLookupTransaccionR = CargarListaLookup("api/Transacciones/ObtenerLista?valida_permiso=false", "Documento_transaccion_ref", "Transacción de referencia", "IntIdTransaccion", "StrDescripcion", 2);
    var listaDocumentoTransaccionR = $("#Documento_transaccion_ref").dxLookup({
        tabIndex: 8,
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        label: 'Transacción de referencia',
        onValueChanged: function (e) {
            // A function that is executed after slecct is changed.
            txt_hgi_Documento_transaccion_ref = e.value;
            var index = $("#Documento_transaccion_ref").dxLookup("instance").option().tabIndex;

            if (txt_hgi_Documento_transaccion_ref == undefined || txt_hgi_Documento_transaccion_ref == '') {
                // Agregar validación
                $("#Documento_transaccion_ref").dxLookup({
                    // ...
                    validationMessagePosition: 'right'
                }).dxValidator({
                    validationGroup: ValidarPuntoDeVenta,
                    validationRules: [{
                        type: "required",
                        message: "Debe seleccionar la transacción de referencia"
                    }]
                });

                // Enfocar Transacción de Referencia
                listaDocumentoTransaccionR.focus();
            } else {
                $scope.TeclaEnterDocumentoTransaccionAuxCtrl(txt_hgi_Documento_transaccion_ref);
            }

            // Enfocar siguiente campo			
            envia_foco_al_siguiente_campo(index);
        },
    });
    */

    // Documento Referencia
    /* $("#txtDocumento_Referencia").dxNumberBox({
        value: 0,
        tabIndex: 9,
        accessKey: "txtDocumento_Referencia",
        inputAttr: {
            style: "text-align: right;",
        },
        label: 'Documento de referencia',
        onValueChanged: function (data) {
            txt_hgi_DocRef = data.value;
        },
        onKeyDown: function (data) {
            if (data.event.key == "Enter") {
                TeclaEnterDocumento("txtDocumento_Referencia");
            }
        }
    }).dxValidator({
        validationGroup: ValidarPuntoDeVenta,
        validationRules: [
            {
                type: "required",
                message: "Debe Indicar el documento Referencia"
            },
            {
                type: "stringLength",
                max: 10,
                min: 0,
                message: "Documento referencia no puede ser mayo a 10 digitos"
            },
            {
                type: "range",
                min: 0,
                message: "Documento referencia no puede ser negativo"
            }
        ]
    });
    */

    // Cartera
    $("#PuntoDeVenta_Cartera").dxCheckBox({
        value: false,
        //tabIndex: PuntoDeVenta_TabIndex + 11,
        accessKey: "PuntoDeVenta_Cartera",
        text: 'Cartera',
        iconSize: 20,
        onKeyDown: function (data) {
            if (data.key == "Enter") {
                TeclaEnterDocumento("PuntoDeVenta_Cartera");
            }
        }
    });

    // Clase
    /* var listaLookupClase = CargarListaLookup("api/Clases/ObtenerLista?valida_permiso=false", "Documento_CboDocumentoClase", "Clases", "StrIdClase", "StrDescripcion", 10);
    var listaDocumentoClase = $("#Documento_CboDocumentoClase").dxLookup({
        tabIndex: 10,
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        label: 'Clase',
        onValueChanged: function (e) {
            // A function that is executed after slecct is changed.
            txt_hgi_Documento_CboDocumentoClase = e.value;
            var index = $("#Documento_CboDocumentoClase").dxLookup("instance").option().tabIndex;

            if (txt_hgi_Documento_CboDocumentoClase == undefined || txt_hgi_Documento_CboDocumentoClase == '') {
                // Agregar validación
                $("#Documento_CboDocumentoClase").dxLookup({
                    // ...
                    validationMessagePosition: 'right'
                }).dxValidator({
                    validationGroup: ValidarPuntoDeVenta,
                    validationRules: [{
                        type: "required",
                        message: "Debe seleccionar la clase"
                    }]
                });

                // Enfocar clase
                listaDocumentoClase.focus();
            } else {
                $scope.TeclaEnterCboDocumentoClaseCtrl(txt_hgi_Documento_CboDocumentoClase);
            }

            // Enfocar siguiente campo			
            envia_foco_al_siguiente_campo(index);
        },
    });
    */

    // Fecha de vencimiento	
    $("#PuntoDeVenta_Fecha_Vence").dxDateBox({
        //tabIndex: PuntoDeVenta_TabIndex + 12,
        value: txt_hgi_Documento_fecha_vence,
        dataType: "date",
        displayFormat: "yyyy-MM-dd",
        accessKey: "PuntoDeVenta_Fecha_Vence",
        label: 'Fecha de vencimiento',
        onValueChanged: function (data) {
            if (data.value == "" || data.value == null) {
                txt_hgi_Documento_fecha_vence = null;
                $("#txtDocumento_Plazo").dxNumberBox({ value: 0 });
            } else {
                txt_hgi_Documento_fecha_vence = new Date(data.value).toDateString();
                $("#txtDocumento_Plazo").dxNumberBox({ value: dateDiff(txt_hgi_Documento_fecha_vence, txt_hgi_Documento_fecha) });
            }
        },
        onKeyDown: function (data) {
            if (data.event.key == "Enter") {
                TeclaEnterDocumento("PuntoDeVenta_Fecha_Vence");
            }
        }
    }).dxValidator({
        validationGroup: ValidarPuntoDeVenta,
    });

    //Plazo
    /* $("#txtDocumento_Plazo").dxNumberBox({
        value: "0",
        tabIndex: 13,
        accessKey: "txtDocumento_Plazo",
        label: 'Plazo',
        inputAttr: {
            style: "text-align: right;",
        },
        onValueChanged: function (data) {
            txt_hgi_Documento_Plazo = data.value;
            if (txt_hgi_Documento_Plazo != '') {
                var fecha = new Date(txt_hgi_Documento_fecha);
                var dias = txt_hgi_Documento_Plazo;
                fecha.setDate(fecha.getDate() + parseInt(dias));
                $("#PuntoDeVenta_Fecha_Vence").dxDateBox({ value: new Date(fecha).toDateString() });
            }

        },
        onKeyDown: function (data) {
            if (data.event.key == "Enter") {
                TeclaEnterDocumento("txtDocumento_Plazo");
            }
        }
    });
    */

    // Descuento
    $("#PuntoDeVenta_Descuento").dxNumberBox({
        value: 0,
        //tabIndex: PuntoDeVenta_TabIndex + 13,
        label: 'Descuento',
        inputAttr: {
            style: "text-align: right;",
        },
        format: {
            type: "percent",
            precision: ptro_gen_porcentaje_decimales,
        },
        accessKey: "PuntoDeVenta_Descuento",
        onValueChanged: function (data) {
            txt_hgi_Documento_Descuento = data.value;
        },
        onKeyDown: function (data) {
            if (data.event.key == "Enter") {
                //TeclaEnterDocumento("PuntoDeVenta_Descuento");

                // Obtener index campo
                var indexCampo = $("#PuntoDeVenta_Descuento").dxNumberBox("instance").option().tabIndex;

                // Enfocar siguiente campo
                envia_foco_al_siguiente_campo(indexCampo);
            }
        }
    }).dxValidator({
        validationGroup: ValidarPuntoDeVenta,
        validationRules: [{
            type: "range",
            max: 1,
            min: 0,
            message: "Porcentaje de descuento fuera de rango"
        }]
    });

    /// PESTAÑA UBICACIÓN
    // Sucursal
    /* var listaLookupSucursal = CargarListaLookup("api/Sucursales/ObtenerLista?valida_permiso=false", "Documento_Sucursal", "Sucursales", "StrIdSucursal", "StrDescripcion", 8);
    //var listaLookupSucursal = CargarListaLookup("api/Sucursales/Consultar?valida_permiso=false", "Documento_Sucursal", "Sucursales", "Codigo", "Descripcion", 8);    
    var listaDocumentoSucursal = $("#Documento_Sucursal").dxLookup({
        tabIndex: 15,
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        label: 'Sucursal',
        onValueChanged: function (e) {
            // A function that is executed after slecct is changed.
            txt_hgi_Documento_Sucursal = e.value;
            var index = $("#Documento_Sucursal").dxLookup("instance").option().tabIndex;

            if (txt_hgi_Documento_Sucursal == undefined || txt_hgi_Documento_Sucursal == '') {
                // Agregar validación
                $("#Documento_Sucursal").dxLookup({
                    // ...
                    validationMessagePosition: 'right'
                }).dxValidator({
                    validationGroup: ValidarPuntoDeVenta,
                    validationRules: [{
                        type: "required",
                        message: "Debe seleccionar la sucursal"
                    }]
                });

                // Enfocar Sucursal
                listaLookupSucursal.focus();
            } else {
                $scope.TeclaEnterDocumentoSucursalCtrl(txt_hgi_Documento_Sucursal);
            }

            // Enfocar siguiente campo			
            envia_foco_al_siguiente_campo(index);
        },
    });
    */

    // Centros de Costo
    /* var listaLookupCcosto = CargarListaLookup("api/CentrosCostos/ObtenerLista?valida_permiso=false", "Documento_Ccosto", "Centros de costo", "StrIdCCosto", "StrDescripcion", 8);
    //var listaLookupCcosto = CargarListaLookup("api/CentrosCostos/Consultar?valida_permiso=false", "Documento_Ccosto", "Centros de costo", "Codigo", "Descripcion", 8);
    var listaDocumentoCcosto = $("#Documento_Ccosto").dxLookup({
        tabIndex: 16,
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        label: 'Centro de costo',
        onValueChanged: function (e) {
            // A function that is executed after slecct is changed.
            txt_hgi_Documento_Ccosto = e.value;
            var index = $("#Documento_Ccosto").dxLookup("instance").option().tabIndex;

            if (txt_hgi_Documento_Ccosto == undefined || txt_hgi_Documento_Ccosto == '') {
                // Agregar validación
                $("#Documento_Ccosto").dxLookup({
                    // ...
                    validationMessagePosition: 'right'
                }).dxValidator({
                    validationGroup: ValidarPuntoDeVenta,
                    validationRules: [{
                        type: "required",
                        message: "Debe seleccionar el centro de costo"
                    }]
                });

                // Enfocar Centro de costo
                listaLookupCcosto.focus();
            } else {
                //$scope.TeclaEnterDocumentoCcostoCtrl(txt_hgi_Documento_Ccosto);
            }

            // Enfocar siguiente campo			
            envia_foco_al_siguiente_campo(index);
        },
    });
    */

    // Subcentros de Costo
    /* var listaLookupSubCcosto = CargarListaLookup("api/SubCentrosCostos/ObtenerLista?valida_permiso=false", "Documento_SubCcosto", "Subcentros de costo", "StrIdSubCCosto", "StrDescripcion", 8);
    var listaDocumentoSubCcosto = $("#Documento_SubCcosto").dxLookup({
        tabIndex: 17,
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        label: 'Subcentro de costo',
        onValueChanged: function (e) {
            // A function that is executed after slecct is changed.
            txt_hgi_Documento_SubCcosto = e.value;
            var index = $("#Documento_SubCcosto").dxLookup("instance").option().tabIndex;

            if (txt_hgi_Documento_SubCcosto == undefined || txt_hgi_Documento_SubCcosto == '') {
                // Agregar validación
                $("#Documento_SubCcosto").dxLookup({
                    // ...
                    validationMessagePosition: 'right'
                }).dxValidator({
                    validationGroup: ValidarPuntoDeVenta,
                    validationRules: [{
                        type: "required",
                        message: "Debe seleccionar el subcentro de costo"
                    }]
                });

                // Enfocar Subcentro de Costo
                listaLookupSubCcosto.focus();
            } else {
                //$scope.TeclaEnterDocumentoSubCcostoCtrl(txt_hgi_Documento_SubCcosto);
            }

            // Enfocar siguiente campo			
            envia_foco_al_siguiente_campo(index);
        },
    });
    */

    // Monedas
    /* var listaLookupMoneda = CargarListaLookup("api/Monedas/ObtenerLista?valida_permiso=false", "Documento_Moneda", "Monedas", "StrIdMoneda", "StrDescripcion", 8);
    //var listaLookupMoneda = CargarListaLookup("api/Monedas/Consultar?valida_permiso=false", "Documento_Moneda", "Monedas", "Codigo", "Descripcion", 8);
    var listaDocumentoMoneda = $("#Documento_Moneda").dxLookup({
        tabIndex: 18,
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        label: 'Moneda',
        onValueChanged: function (e) {
            // A function that is executed after slecct is changed.
            txt_hgi_Documento_Moneda = e.value;
            var index = $("#Documento_Moneda").dxLookup("instance").option().tabIndex;

            if (txt_hgi_Documento_Moneda == undefined || txt_hgi_Documento_Moneda == '') {
                listaLookupMoneda.focus();
            } else {
                $scope.TeclaEnterDocumentoMonedaCtrl(txt_hgi_Documento_Moneda);
            }

            // Enfocar siguiente campo			
            envia_foco_al_siguiente_campo(index);
        },
    }).dxValidator({
        validationGroup: ValidarPuntoDeVenta,
        validationRules: [{
            type: "required",
            message: "Debe seleccionar la moneda"
        }]
    });
    */

    // Notas DIAN
    /* //var listaLookupNotasDIAN = CargarListaLookup("api/ConceptosNotasDIAN/Consultar?valida_permiso=false", "Documento_NotasDIAN", "Notas DIAN", "IntIdCodigo", "StrDescripcion", 8);
    var listaLookupNotasDIAN = CargarListaLookup("", "Documento_NotasDIAN", "Notas DIAN", "Codigo", "Descripcion", 8);
    var listaDocumentoNotasDIAN = $("#Documento_NotasDIAN").dxLookup({
        tabIndex: 19,
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        label: 'Notas DIAN',
        onValueChanged: function (e) {
            // A function that is executed after slecct is changed.
            txt_hgi_Documento_NotasDIAN = e.value;
            var index = $("#Documento_NotasDIAN").dxLookup("instance").option().tabIndex;

            if (txt_hgi_Documento_NotasDIAN == undefined || txt_hgi_Documento_NotasDIAN == '') {
                listaLookupNotasDIAN.focus();
            } else {
                $scope.TeclaEnterDocumentoNotasDIANCtrl(txt_hgi_Documento_NotasDIAN);
            }

            // Enfocar siguiente campo			
            envia_foco_al_siguiente_campo(index);
        },
    }).dxValidator({
        validationGroup: ValidarPuntoDeVenta,
        //validationRules: [{
        //	type: "required",
        //	message: "Debe seleccionar la nota DIAN",
        //}, {
        //	type: 'custom',
        //	validationCallback(params) {
        //		return ValidarReqeuridoNotasDIAN();
        //	},
        //}]
        validationRules: [
		{
		    type: 'custom',
		    validationCallback: function (options) {
		        if (ValidarReqeuridoNotasDIAN()) {
		            options.rule.message = "Debe seleccionar la nota DIAN";
		            return false;
		        } else {
		            return true;
		        }
		    }
		}
        ]
    });
    */

    ///Se hace validaciones para que las notas dian sean requeridas, solo cuando la transaccion es de tipo nota.
    function ValidarReqeuridoNotasDIAN() {
        if (configuracion_transaccion_documento.notas_dian) {
            var valor_notas_dian = $("#Documento_NotasDIAN").dxLookup("instance").option().value;
            if (valor_notas_dian == '' || valor_notas_dian == null || valor_notas_dian == undefined) {
                return true;
            } else {
                return false;
            }
        } else {
            return false;
        }
    }

    // Documento Referencia1
    /* $("#txtDocumento_Referencia1").dxTextBox({
        tabIndex: 20,
        accessKey: "txtDocumento_Referencia1",
        inputAttr: {
            style: "text-align:right;",
            id: "txtDocumento_Referencia1_Index"
        },
        label: 'Referencia 1',
        onValueChanged: function (data) {
            txt_hgi_Documento_Referencia1 = data.value;
        },
        onKeyDown: function (data) {
            if (data.event.key == "Enter") {
                TeclaEnterDocumento("txtDocumento_Referencia1");
            }
        }
    });
    */

    // Formas de pago
    var PuntoDeVenta_FormaPago = CargarListaLookup("api/FEListasApi/ConsultarListaNew?codigo_lista=2", "PuntoDeVenta_FormasPagoDIAN", "Formas de pago DIAN", "CodigoItem", "DescripcionItem", 10);
    PuntoDeVenta_FormaPago = $("#PuntoDeVenta_FormasPagoDIAN").dxLookup({
        //tabIndex: PuntoDeVenta_TabIndex + 14,
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        label: 'Forma de pago',
        onValueChanged: function (e) {
            // Obtener valor campo
            txt_hgi_PuntoDeVenta_FormasPagoDIAN = e.value;
            
            // Obtener index campo
            var indexCampo = $("#PuntoDeVenta_FormasPagoDIAN").dxLookup("instance").option().tabIndex;

            // Validar si el campo está vacío
            if (txt_hgi_PuntoDeVenta_FormasPagoDIAN === null || txt_hgi_PuntoDeVenta_FormasPagoDIAN === '') {
                // Agregar validación
                $("#PuntoDeVenta_FormasPagoDIAN").dxLookup({}).dxValidator({
                    validationGroup: ValidarPuntoDeVenta,
                    validationRules: [{
                        type: "required",
                        message: "Debe seleccionar una forma de pago"
                    }]
                });

                // Enfocar Formaas de Pago
                PuntoDeVenta_FormaPago.focus();
            } else {
                //$scope.TeclaEnterDocumentoFormasPagoDIANCtrl(txt_hgi_PuntoDeVenta_FormasPagoDIAN);

                // Enfocar siguiente campo
                envia_foco_al_siguiente_campo(indexCampo);
            }
        },
    });

    // Conceptos documento adicional
    /* //var listaLookupCptoDocAdicional = CargarListaLookup("api/ConceptosDocAdicionalDIAN/Consultar", "Documento_Cpto_Doc_Adicional", "Conceptos documento adicional", "Codigo", "Descripcion", 11);
    var listaLookupCptoDocAdicional = CargarListaLookup("api/ConceptosDocAdicionalDIAN/ConsultarNew", "Documento_Cpto_Doc_Adicional", "Conceptos documento adicional", "StrIdCodigo", "StrDescripcion", 11);
    var listaDocumentoCptoDocAdicional = $("#Documento_Cpto_Doc_Adicional").dxLookup({
        tabIndex: 22,
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        label: 'Concepto documento adicional',
        onValueChanged: function (e) {
            // A function that is executed after slecct is changed.
            txt_hgi_Documento_CptoDocAdicional = e.value;
            var index = $("#Documento_Cpto_Doc_Adicional").dxLookup("instance").option().tabIndex;

            if (txt_hgi_Documento_CptoDocAdicional == undefined || txt_hgi_Documento_CptoDocAdicional == '') {
                listaLookupCptoDocAdicional.focus();
            } else {
                $scope.TeclaEnterDocumento_Cpto_Doc_AdicionalCtrl(txt_hgi_Documento_CptoDocAdicional);
            }

            // Enfocar siguiente campo			
            envia_foco_al_siguiente_campo(index);
        },
    });
    */

    /*
    $("#txtDocumento_Fecha1").dxDateBox({
        value: txt_hgi_Documento_fecha1,
        dataType: "date",
        displayFormat: "yyyy-MM-dd",
        tabIndex: 23,
        accessKey: "txtDocumento_Fecha1",
        label: 'Fecha 1',
        onValueChanged: function (data) {
            if (data.value == "" || data.value == null) {
                txt_hgi_Documento_fecha1 = null;
            } else {
                txt_hgi_Documento_fecha1 = new Date(data.value).toDateString();
            }
        },
        onKeyDown: function (data) {
            if (data.event.key == "Enter") {
                TeclaEnterDocumento("txtDocumento_Fecha1");
            }
        }
    });

    $("#txtDocumento_Fecha2").dxDateBox({
        value: txt_hgi_Documento_fecha2,
        dataType: "date",
        displayFormat: "yyyy-MM-dd",
        tabIndex: 24,
        accessKey: "txtDocumento_Fecha2",
        label: 'Fecha 2',
        onValueChanged: function (data) {
            if (data.value == "" || data.value == null) {
                txt_hgi_Documento_fecha2 = null;
            } else {
                txt_hgi_Documento_fecha2 = new Date(data.value).toDateString();
            }
        },
        onKeyDown: function (data) {
            if (data.event.key == "Enter") {
                TeclaEnterDocumento("txtDocumento_Fecha2");
            }
        }
    });

    $("#txtDocumento_Fecha3").dxDateBox({
        value: txt_hgi_Documento_fecha3,
        dataType: "date",
        displayFormat: "yyyy-MM-dd",
        tabIndex: 25,
        accessKey: "txtDocumento_Fecha3",
        label: 'Fecha 3',
        onValueChanged: function (data) {
            if (data.value == "" || data.value == null) {
                txt_hgi_Documento_fecha3 = null;
            } else {
                txt_hgi_Documento_fecha3 = new Date(data.value).toDateString();
            }
        },
        onKeyDown: function (data) {
            if (data.event.key == "Enter") {
                TeclaEnterDocumento("txtDocumento_Fecha3");
            }
        }
    });

    $("#txtDocumento_Fecha4").dxDateBox({
        value: txt_hgi_Documento_fecha4,
        dataType: "date",
        displayFormat: "yyyy-MM-dd",
        tabIndex: 26,
        accessKey: "txtDocumento_Fecha4",
        label: 'Fecha 4',
        onValueChanged: function (data) {
            if (data.value == "" || data.value == null) {
                txt_hgi_Documento_fecha4 = null;
            } else {
                txt_hgi_Documento_fecha4 = new Date(data.value).toDateString();
            }
        },
        onKeyDown: function (data) {
            if (data.event.key == "Enter") {
                TeclaEnterDocumento("txtDocumento_Fecha4");
            }
        }
    });
    */

    //Detalle documento			
    //Consultar Detalle de productos
    //ConsultarDetalleProductos("");
    function ConsultarDetalleProductos(data) {
        if (data == undefined || data == "") {
            // Agregar fila vacía al grid
            documento_productos = detalle_en_blanco.detalles;
        } else {
            if (data.detalles.length === 0) {
                // Agregar fila vacía al grid
                documento_productos = detalle_en_blanco.detalles;
            } else {
                documento_productos = data.detalles;
            }
        }

        AlmacenDocumentos = new DevExpress.data.ArrayStore({
            key: "IdSeguridad",
            data: documento_productos
        });

        consecutivoProducto = 0;
        $("#PuntoDeVenta_GridProductos").dxDataGrid({
            dataSource: {
                store: AlmacenDocumentos,
                reshapeOnPush: true
            },
            rowAlternationEnabled: true,
            showRowLines: true,
            showColumnLines: true,
            showBorders: true,
            focusedRowEnabled: false,
            noDataText: "Sin productos para mostrar",
            //keyboardNavigation: {
            //    //enterKeyAction: 'startEdit',
            //    enterKeyAction: 'moveFocus',
            //    enterKeyDirection: 'row',
            //    editOnKeyPress: true,
            //},
            //editing: {
            //mode: "row",
            //mode: "batch",
            //allowUpdating: true,
            //allowAdding: true,
            //allowDeleting: true,
            //useIcons: true,
            //newRowPosition: 'pageBottom',
            //startEditAction: 'dblClick',
            //"texts": {
            //    addRow: "Agregar fila",
            //    cancelAllChanges: "Descartar cambios",
            //    cancelRowChanges: "Cancelar",
            //    confirmDeleteMessage: "¿Está seguro que quiere eliminar este registro?",
            //    deleteRow: "Eliminar",
            //    editRow: "Editar",
            //    saveAllChanges: "Guardar todos los cambios",
            //    saveRowChanges: "Guardar cambios",
            //    undeleteRow: "Recuperar",
            //    validationCancelChanges: "Cancelar cambios"
            //},
            //},
            filterRow: {
                visible: true,
                applyFilter: "auto"
            },
            headerFilter: {
                visible: true
            },
            paging: {
                pageSize: 1000
            },
            //scrolling: {
            //	mode: "virtual"
            //},
            onFocusedCellChanging: function (e) {
                try {
                    detalle_documento_actual = e.rows[e.newRowIndex].data;
                } catch (e) {
                    console.log("Error: ", e);
                }
                var registro_anterior = e.prevRowIndex + 1;
                var registro_actual = e.newRowIndex + 1;
                if (registro_anterior != registro_actual) {
                    var valor = e.rows[e.newRowIndex].data.StrProducto;
                    $rootScope.validaExistencia(valor, registro_actual);
                    if (registro_anterior > 0) {
                        try {
                            var datos = $("#txtDocumento_Detalle_Boton_" + registro_anterior);
                            if (datos[0].accessKey == "si") {
                                ActualizarDocumentoDetalle(e.rows[e.prevRowIndex].data, registro_anterior);
                            }
                        } catch (e) {
                        }
                    }
                }
            },
            onContentReady: function (e) {
                $("input[type=text]").focus(function () {
                    this.select();
                });
                //Texto seleccionado al tener Foco
                $("input[type=number]").focus(function () {
                    this.select();
                });
                $('#PuntoDeVenta_GridProductos tr td').keydown(function (data) {
                    if (data.keyCode == 13 || data.keyCode == 113) {
                        var dato = data.target;
                        var control = dato.querySelector('.dx-texteditor-input');
                        if (control != null) {
                            setTimeout(function () {
                                $('#' + control.id).focus();
                            }, 100);
                        } else {
                            control = dato.querySelector('input');
                            if (control != null) {
                                setTimeout(function () {
                                    $("input[name=" + control.name + "]").parent().focus()
                                }, 100);
                            }
                        }
                    }
                });
            },
            allowColumnResizing: true,
            columns: [
			    //Consecutivo
			    {
			        caption: "ID",
			        width: 30,
			        visible: true,
			        allowFiltering: false,
			        allowSorting: false,
			        alignment: 'center',
			        cellTemplate: function (container, options) {
			            if (!options.row.isNewRow) {
			                // Obtener consecutivo
			                consecutivoProducto = (options.row.loadIndex + 1);

			                // Mostrar consecutivo
			                $('<span>' + (consecutivoProducto) + '</span>').appendTo(container);
			            }
			        },
			        allowEditing: false,
			        cssClass: "centrarTextoVerticalmente"
			    },

			    //IdSeguridad
			    {
			        caption: "",
			        dataField: "IdSeguridad",
			        width: 0,
			        visible: false,
			        cellTemplate: function (container, options) {
			            $('<hidden>')
						    .append($('<hidden  id="txtIdSeguridad_' + consecutivoProducto + '">' + options.data.IdSeguridad + '</hidden>'))
						    .appendTo(container);
			        },
			    },

                ////Producto
                //{
                //    dataField: "StrProducto",
                //    caption: "Producto",
                //    placeholder: "Seleccione un producto",
                //    validationRules: [{ type: "required", message: 'Producto requerido.', }],
                //    //lookup: {
                //    //    //$rootScope.PuntoDeVenta_ConsultarProductos(); 

                //    //    dataSource: DevExpress.data.AspNet.createStore({
                //    //        key: 'StrIdProducto',
                //    //        loadUrl: sessionStorage.getItem("RutaServicios") + '/api/Productos/ConsultarPorListaP?identificacion_tercero=' + txt_hgi_PuntoDeVenta_Tercero + '&bodega=' + txt_hgi_PuntoDeVenta_Bodega + '&transaccion=' + txt_hgi_PuntoDeVenta_Transaccion + '&codigo_producto=*' + '&vinculado=0',
                //    //        onBeforeSend: function (method, ajaxOptions) {
                //    //            ajaxOptions.data.sort = '[{"selector":' + "'Codigo'" + ',"desc":false}]'
                //    //            ajaxOptions.headers = {
                //    //                'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                //    //            };
                //    //        }
                //    //    }),
                //    //    valueExpr: "Codigo",
                //    //    //displayExpr: "Descripcion",
                //    //},
                //    lookup: {
                //        dataSource: lista_productos_documento,
                //        searchExpr: ['Codigo', 'Descripcion'],
    	        //        valueExpr: "Codigo",
                //        //displayExpr: ['Codigo', 'Descripcion'],
    	        //        displayExpr: getDisplayExpr,
    	        //        //dataSource(options) {
    	        //        //    return {
    	        //        //        store: cities,
    	        //        //        filter: options.data ? ['StateID', '=', options.data.StateID] : null,
    	        //        //    };
    	        //        //},
    	        //    },
    	        //    cssClass: "centrarTextoVerticalmente"
                //},

			    //Código Producto
			    {
			        caption: "Producto",
			        dataField: "StrProducto",
			        width: "15%",
			        allowFiltering: true,
			        allowSorting: false,
			        disabled: !data.habilitar_documento,
			        cssClass: 'remover_padding',
			        cellTemplate: function (container, options) {
			            Documento_Indice++;
			            $('<div id="txtDocumento_Detalle_Producto_' + consecutivoProducto + '"></div>').dxTextBox({
			                value: options.data.StrProducto,
			                name: "txtDocumento_Detalle_Producto_" + consecutivoProducto,
			                disabled: !data.habilitar_documento,
			                inputAttr: {
			                    id: "txtDocumento_Detalle_Producto_cursor_" + consecutivoProducto,
			                },
			                tabIndex: Documento_Indice,
			                accessKey: "codigo_producto",
			                format: {
			                    type: "fixedPoint",
			                    precision: ptro_gen_cantidad_decimales
			                },
			                onValueChanged: function (data) {
			                    indice = options.row.rowIndex + 1;
			                    detalle = options.data;
                                detalle.StrProducto = data.value;
			                    ValidarCodigo(indice);
			                    if ($('#txtDocumento_Detalle_Descripcion_' + indice).text() != "") {
			                        //ActualizarDocumentoDetalle(detalle);
			                        Detalle_Pendiente_Por_Actualizar(options.row.rowIndex + 1);
			                    }
			                },
			                onFocusIn: function (data) {
			                    var valor = options.data.StrProducto;
			                    var index = options.row.rowIndex + 1;
			                    //JAFM$rootScope.validaExistencia(valor, index);
			                },
			                onFocusOut: function (data) {
			                    if ($('#txtDocumento_Detalle_Descripcion_' + (options.row.rowIndex + 1)).text() == "" || $('#txtDocumento_Detalle_Descripcion_' + (options.row.rowIndex + 1)).text() == undefined) {
			                        ValidarCodigo(options.row.rowIndex + 1);
			                    }
			                },
			                onKeyDown: function (data) {
			                    if (data.event.key == "F4") {
			                        documento_detalle_activo = options.data;
			                        PuntoDeVenta_AbrirModalDocumentoDetalleProductos(options.row.rowIndex + 1, "");
			                    }
			                },
			                buttons: [{
			                    name: "BtnDocumento_Detalle_Producto_" + consecutivoProducto,
			                    location: "after",
			                    options: {
			                        icon: "search",
			                        onClick: function () {
			                            PuntoDeVenta_AbrirModalDocumentoDetalleProductos(options.row.rowIndex + 1, "Boton");
			                        }
			                    }
			                }]
			            }).dxValidator({
			                validationGroup: "ValidarGestionDocumentoDetalle_" + consecutivoProducto,
			                validationRules: [
						    {
						        type: "required",
						        min: configuracion_transaccion_documento.det_cantidad_minima,
						        message: "La cantidad minima es " + configuracion_transaccion_documento.det_cantidad_minima
						    },
						    {
						        type: "stringLength",
						        max: 50,
						        message: "Producto invalido"
						    }]
			            }).appendTo(container);
			        }
			    },

			    //Nombre Producto
			    {
			        caption: "Descripción",
			        dataField: "StrDescripcion",
			        width: "35%",
			        visible: true,
			        allowFiltering: false,
			        allowSorting: false,
			        cssClass: "centrarTextoVerticalmente",
			        cellTemplate: function (container, options) {
			            var titulo = "title = '" + options.data.StrDescripcion.toString() + "'";
			            $("<span class='ng-pristine ng-untouched ng-valid ng-empty'  id='txtDocumento_Detalle_Descripcion_" + consecutivoProducto + "'" + titulo + "  >" + options.data.StrDescripcion + "</span>").appendTo(container);
			        }
			    },

			    //Producto Gratis
			    {
			        caption: "Gratis",
			        dataField: "IntGratis",
			        width: "7%",
			        visible: configuracion_transaccion_documento.det_mostrar_producto_gratis,
			        allowFiltering: true,
			        allowSorting: false,
			        cssClass: "centrarTextoVerticalmente",
			        disabled: !data.habilitar_documento,
			        alignment: 'center',
			        cellTemplate: function (container, options) {
			            Documento_Indice++;
			            $('<div id="txtDocumento_Detalle_Producto_Gratis_' + consecutivoProducto + '"></div>').dxCheckBox({
			                value: options.data.IntGratis,
			                name: "txtDocumento_Detalle_Producto_Gratis_cursor_" + consecutivoProducto,
			                disabled: !data.habilitar_documento,
			                inputAttr: {
			                    style: "text-align:center;",
			                    accessKey: "txtDocumento_Detalle_Producto_Gratis_" + consecutivoProducto,
			                    id: "txtDocumento_Detalle_Producto_Gratis_" + consecutivoProducto,
			                },
			                tabIndex: Documento_Indice,
			                onValueChanged: function (data) {
			                    detalle = options.data;
			                    detalle.IntGratis = data.value;
			                    options.value = data.component._parsedValue;
			                    Detalle_Pendiente_Por_Actualizar(options.row.rowIndex + 1);
			                },
			                onContentReady: function (data) {
			                    var indice = options.row.rowIndex + 1;
			                    setTimeout(function () {
			                        $("input[name='txtDocumento_Detalle_Producto_Gratis_cursor_" + indice + "']").parent().keydown(function () {
			                            if (configuracion_transaccion_documento.compra_electronica) {
			                                //Valor Costo es el ultimo campo del grid
			                                var datos = $("#txtDocumento_Detalle_Boton_" + (options.row.rowIndex + 1));
			                                detalle = options.data;
			                                detalle.IntGratis = data.component._parsedValue;
			                                ActualizarDocumentoDetalle(detalle, (options.row.rowIndex + 1));
			                            } else {
			                                setTimeout(function () {
			                                    $("#txtDocumento_Detalle_Cantidad_cursor_" + indice).focus()
			                                }, 200);
			                            }
			                        });
			                    }, 1000);
			                },
			            }).appendTo(container);
			        }
			    },

			    //Producto Cubiertos (Dias sin Iva)
			    {
			        caption: "Cubierto",
			        dataField: "IntBienCubierto",
			        width: "6%",
			        visible: configuracion_transaccion_documento.det_producto_cubierto,
			        allowFiltering: false,
			        allowSorting: false,
			        cssClass: "centrarTextoVerticalmente",
			        alignment: 'center',
			        disabled: !data.habilitar_documento,
			        cellTemplate: function (container, options) {
			            Documento_Indice++;
			            $('<div id="txtDocumento_Detalle_Producto_Cubierto_' + consecutivoProducto + '"></div>').dxCheckBox({
			                value: (options.data.IntBienCubierto == 1) ? true : false,
			                name: "txtDocumento_Detalle_Producto_Cubierto_cursor_" + consecutivoProducto,
			                disabled: !data.habilitar_documento,
			                inputAttr: {
			                    style: "text-align:center;",
			                    accessKey: "txtDocumento_Detalle_Producto_Cubierto_" + consecutivoProducto,
			                    id: "txtDocumento_Detalle_Producto_Cubierto_" + consecutivoProducto,
			                },
			                tabIndex: Documento_Indice,
			                onValueChanged: function (data) {
			                    detalle = options.data;
			                    detalle.IntBienCubierto = (data.value) ? 1 : 0;
			                    options.value = data.component._parsedValue;
			                    Detalle_Pendiente_Por_Actualizar(options.row.rowIndex + 1);
			                },
			                onContentReady: function (data) {
			                    var indice = options.row.rowIndex + 1;
			                    setTimeout(function () {
			                        $("input[name='txtDocumento_Detalle_Producto_Cubierto_cursor_" + indice + "']").parent().keydown(function () {
			                            setTimeout(function () { $("#txtDocumento_Detalle_Cantidad_cursor_" + indice).focus() }, 200);
			                        });
			                    }, 1000);
			                }
			            }).appendTo(container);
			        }
			    },

			    //Cantidad
			    {
			        caption: "Cantidad",
			        dataField: "IntCantidad",
			        width: "9%",
			        allowFiltering: true,
			        allowSorting: false,
			        disabled: (!data.habilitar_documento) ? !data.habilitar_documento : (configuracion_transaccion_documento.compra_electronica || configuracion_transaccion_documento.det_asume_cantidad == 1) ? true : false,
			        cssClass: "remover_padding centrarTextoVerticalmente",
			        //format: {
			        //	type: "fixedPoint",
			        //	precision: ptro_gen_cantidad_decimales
			        //},
			        cellTemplate: function (container, options) {
			            if (configuracion_transaccion_documento.det_asume_cantidad != 1) {
			                Documento_Indice++;
			            }
			            $('<div id="txtDocumento_Detalle_Cantidad_' + consecutivoProducto + '"></div>').dxNumberBox({
			                value: options.data.IntCantidad,
			                name: "txtDocumento_Detalle_Cantidad_" + consecutivoProducto,
			                disabled: (!data.habilitar_documento) ? !data.habilitar_documento : (configuracion_transaccion_documento.compra_electronica || configuracion_transaccion_documento.det_asume_cantidad == 1) ? true : false,
			                inputAttr: {
			                    id: "txtDocumento_Detalle_Cantidad_cursor_" + consecutivoProducto,
			                    style: "text-align: right;",
			                },
			                tabIndex: Documento_Indice,
			                format: {
			                    type: "fixedPoint",
			                    precision: ptro_gen_cantidad_decimales
			                },
			                onValueChanged: function (data) {
			                    if (options.value != data.component._parsedValue) {
			                        detalle = options.data;
			                        detalle.IntCantidad = data.component._parsedValue;
			                        options.value = data.component._parsedValue;
			                        Detalle_Pendiente_Por_Actualizar(options.row.rowIndex + 1);
			                        $rootScope.validaExistencia(detalle.StrProducto, options.row.rowIndex + 1);
			                    }
			                },
			                onFocusOut: function (data) {
			                    if (options.value != data.component._parsedValue) {
			                        detalle = options.data;
			                        detalle.IntCantidad = data.component._parsedValue;
			                        options.value = data.component._parsedValue;
			                        Detalle_Pendiente_Por_Actualizar(options.row.rowIndex + 1);
			                    }
			                    //if (txt_hgi_Documento_Descuento > 0 && configuracion_transaccion_documento.impuestos_incluidos == false) {
			                    //	//txtDocumento_Detalle_VrDes_
			                    //	detalle.IntValorDescuento = ($("#txtDocumento_Detalle_ValorUnitario_" + (options.row.rowIndex + 1)).dxNumberBox("instance").option().value * txt_hgi_Documento_Descuento) * detalle.IntCantidad;
			                    //	$("#txtDocumento_Detalle_VrDes_" + documento_idControlProducto).dxNumberBox({ value: detalle.IntValorDescuento });
			                    //}
			                    //else if (configuracion_transaccion_documento.impuestos_incluidos == true) {
			                    //	detalle.IntValorDescuento = ($("#txtDocumento_Detalle_ValorUnitario_Sin_" + (options.row.rowIndex + 1)).dxNumberBox("instance").option().value * txt_hgi_Documento_Descuento) * detalle.IntCantidad;
			                    //	$("#txtDocumento_Detalle_VrDes_" + documento_idControlProducto).dxNumberBox({ value: detalle.IntValorDescuento });
			                    //}
			                },
			                onKeyDown: function (data) {
			                    if (data.event.key == "Enter") {
			                        if ((!configuracion_transaccion_documento.det_mostrar_sucursal) && (!configuracion_transaccion_documento.det_mostrar_ccosto) && (!configuracion_transaccion_documento.det_mostrar_subccosto) && (!configuracion_transaccion_documento.det_capturar_costo) && (!configuracion_transaccion_documento.det_capturar_valordesc) && !configuracion_transaccion_documento.det_capturar_pordesc && configuracion_transaccion_documento.det_capturar_valor_unitario) {
			                            if (options.data.IdSeguridad == "" || options.data.IdSeguridad == undefined) {
			                                detalle = options.data;
			                                detalle.IntCantidad = data.component._parsedValue;
			                                GuardarDocumentoDetalle(detalle, options.row.rowIndex + 1);
			                                $("#txtDocumento_Detalle_Boton_" + (options.row.rowIndex + 1)).hide();
			                            } else {
			                                var datos = $("#txtDocumento_Detalle_Boton_" + (options.row.rowIndex + 1));
			                                if (datos[0].accessKey == "si") {
			                                    detalle = options.data;
			                                    detalle.IntCantidad = data.component._parsedValue;
			                                    ActualizarDocumentoDetalle(detalle, (options.row.rowIndex + 1));
			                                }
			                            }
			                        }
			                    }
			                }
			            }).dxValidator({
			                validationGroup: "ValidarGestionDocumentoDetalle_" + consecutivoProducto,
			                validationRules: [{
			                    type: "range",
			                    min: configuracion_transaccion_documento.det_cantidad_minima,
			                    message: "La cantidad minima es de : " + configuracion_transaccion_documento.det_cantidad_minima
			                }]
			            }).appendTo(container);
			        },
			    },

			    //Vr Unitario
			    {
			        caption: "Valor unitario",
			        dataField: "IntValorUnitario",
			        width: "15%",
			        allowFiltering: false,
			        allowSorting: false,
			        disabled: (!data.habilitar_documento) ? true : (!configuracion_transaccion_documento.compra_electronica) ? false : true,
			        cssClass: "remover_padding centrarTextoVerticalmente",
			        format: {
			            type: "fixedPoint",
			            precision: ptro_gen_valor_decimales_d
			        },
			        cellTemplate: function (container, options) {
			            if (!configuracion_transaccion_documento.det_capturar_valor_unitario) {
			                Documento_Indice++;
			            }
			            $('<div id="txtDocumento_Detalle_ValorUnitario_' + consecutivoProducto + '"></div>').dxNumberBox({
			                value: options.data.IntValorUnitario,
			                name: "txtDocumento_Detalle_ValorUnitario_" + consecutivoProducto,
			                disabled: (!data.habilitar_documento) ? true : (configuracion_transaccion_documento.det_capturar_valor_unitario || configuracion_transaccion_documento.compra_electronica) ? true : false,
			                buttons: [{
			                    name: id = "txtDocumento_Detalle_ValorUnitario_Button_" + consecutivoProducto,
			                    location: 'after',
			                    disabled: (!data.habilitar_documento) ? false : (configuracion_transaccion_documento.det_capturar_valor_unitario || configuracion_transaccion_documento.compra_electronica) ? true : false,
			                    options: {
			                        icon: 'find',
			                        //type: 'default',
			                        onClick() {
			                            var deshabilita = (!data.habilitar_documento) ? true : (configuracion_transaccion_documento.det_capturar_valor_unitario || configuracion_transaccion_documento.compra_electronica) ? true : false;
			                            if (!deshabilita) {
			                                var index = options.row.rowIndex + 1;
			                                MostrarlistadePrecio(index, $('#txtDocumento_Detalle_Producto_' + index).dxTextBox('instance').option('value'));
			                            } else { }
			                        },
			                    },
			                }],
			                inputAttr: {
			                    id: "txtDocumento_Detalle_ValorUnitario_cursor_" + consecutivoProducto,
			                    style: "width: 100%; text-align:right;",
			                },
			                tabIndex: Documento_Indice,
			                format: {
			                    type: "fixedPoint",
			                    precision: ptro_gen_valor_decimales_d
			                },
			                onValueChanged: function (data) {
			                    //if (options.value != data.component._parsedValue) {
			                    //	detalle = options.data;
			                    //	detalle.IntValorUnitario = data.component._parsedValue;
			                    //	options.value = data.component._parsedValue;
			                    //	Detalle_Pendiente_Por_Actualizar(options.row.rowIndex + 1);
			                    //	$rootScope.validaCosto(detalle.StrProducto, detalle.IntValorUnitario, options.row.rowIndex + 1);
			                    //}							
			                    sendRequest(options, data);
			                },
			                onFocusOut: function (data) {
			                    if (options.value != data.component._parsedValue) {
			                        detalle = options.data;
			                        detalle.IntValorUnitario = data.component._parsedValue;
			                        options.value = data.component._parsedValue;
			                        Detalle_Pendiente_Por_Actualizar(options.row.rowIndex + 1);
			                    }
			                    //if (txt_hgi_Documento_Descuento > 0 && configuracion_transaccion_documento.impuestos_incluidos == false) {
			                    //	//txtDocumento_Detalle_VrDes_
			                    //	detalle.IntValorDescuento = (detalle.IntValorUnitario * txt_hgi_Documento_Descuento) * $("#txtDocumento_Detalle_Cantidad_" + (options.row.rowIndex + 1)).dxNumberBox("instance").option().value;
			                    //	$("#txtDocumento_Detalle_VrDes_" + documento_idControlProducto).dxNumberBox({ value: detalle.IntValorDescuento });
			                    //}
			                    //else if (configuracion_transaccion_documento.impuestos_incluidos == true) {
			                    //	detalle.IntValorDescuento = ($("#txtDocumento_Detalle_ValorUnitario_Sin_" + (options.row.rowIndex + 1)).dxNumberBox("instance").option().value * txt_hgi_Documento_Descuento) * $("#txtDocumento_Detalle_Cantidad_" + (options.row.rowIndex + 1)).dxNumberBox("instance").option().value;
			                    //	$("#txtDocumento_Detalle_VrDes_" + documento_idControlProducto).dxNumberBox({ value: detalle.IntValorDescuento });
			                    //}
			                },
			                onKeyDown: function (data) {
			                    if (data.event.key == "Enter") {
			                        //% descuento
			                        if ((!configuracion_transaccion_documento.det_mostrar_sucursal) && (!configuracion_transaccion_documento.det_mostrar_ccosto) && (!configuracion_transaccion_documento.det_mostrar_subccosto) && (!configuracion_transaccion_documento.det_capturar_costo) && (!configuracion_transaccion_documento.det_capturar_valordesc) && !configuracion_transaccion_documento.det_capturar_pordesc) {
			                            if (options.data.IdSeguridad == "" || options.data.IdSeguridad == undefined) {
			                                detalle = options.data;
			                                detalle.IntValorUnitario = data.component._parsedValue;
			                                //GuardarDocumentoDetalle(detalle, options.row.rowIndex + 1);
			                                //$("#txtDocumento_Detalle_Boton_" + (options.row.rowIndex + 1)).hide();
			                                $('#txtDocumento_Detalle_Boton_' + (options.row.rowIndex + 1)).focus();
			                            } else {
			                                var datos = $("#txtDocumento_Detalle_Boton_" + (options.row.rowIndex + 1));
			                                if (datos[0].accessKey == "si") {
			                                    detalle = options.data;
			                                    detalle.IntValorUnitario = data.component._parsedValue;
			                                    $('#txtDocumento_Detalle_Boton_' + (options.row.rowIndex + 1)).focus();
			                                    //ActualizarDocumentoDetalle(detalle, (options.row.rowIndex + 1));
			                                }
			                            }
			                        }
			                    }
			                }
			            }).dxValidator({
			                validationGroup: "ValidarGestionDocumentoDetalle_" + consecutivoProducto,
			                validationRules:
						    [
						    //{
						    //	type: 'async',
						    //	message: "",
						    //	validationCallback: function (n) {
						    //		return sendRequest(options, n);
						    //	}
						    //}
						    ]
			            }).appendTo(container);
			        },
			    },

			    //Vlr. Unitario sin IVA
			    {
			        caption: "",
			        dataField: "IntValorUnitarioSin",
			        width: 0,
			        visible: false,
			        cssClass: "centrarTextoVerticalmente",
			        cellTemplate: function (container, options) {
			            $('<hidden>')
						    .append($('<hidden id="txtDocumento_Detalle_ValorUnitario_Sin_' + consecutivoProducto + '">' + options.data.IntValorUnitarioSin, + '</hidden>'))
						    .appendTo(container);
			        }
			    },

			    //Vr Total
			    {
			        caption: "Valor",
			        dataField: "IntValorTotal",
			        width: "12%",
			        allowFiltering: false,
			        allowSorting: false,
			        cssClass: "centrarTextoVerticalmente",
			        disabled: (!data.habilitar_documento) ? !data.habilitar_documento : (configuracion_transaccion_documento.compra_electronica) ? true : false,
			        cellTemplate: function (container, options) {
			            var titulo = "title = '" + FormatoHgi.monto(options.data.IntValorTotal, ptro_gen_valor_decimales) + "'";
			            $('<span type="text"  ' + titulo + 'class="ng-pristine ng-untouched ng-valid ng-empty"  id="txtDocumento_Detalle_total_' + consecutivoProducto + '">' + FormatoHgi.monto(options.data.IntValorTotal, ptro_gen_valor_decimales) + '</span>').appendTo(container);
			        },
			    },

			    //PDes
			    {
			        caption: "% descuento",
			        dataField: "IntPorDescuento",
			        width: "10%",
			        allowFiltering: false,
			        allowSorting: false,
			        disabled: (!data.habilitar_documento) ? !data.habilitar_documento : (configuracion_transaccion_documento.compra_electronica) ? true : false,
			        visible: configuracion_transaccion_documento.det_mostrar_pordesc,
			        cssClass: "remover_padding centrarTextoVerticalmente",
			        cellTemplate: function (container, options) {
			            var titulo = "";
			            try {
			                titulo = "title = '" + FormatoHgi.monto(options.data.IntPorDescuento, ptro_gen_porcentaje_decimales) + "'";
			            } catch (e) { }
			            if (configuracion_transaccion_documento.det_mostrar_pordesc && configuracion_transaccion_documento.det_capturar_pordesc) {
			                Documento_Indice++;
			            }
			            $('<div id="txtDocumento_Detalle_Porcentaje_Des_' + consecutivoProducto + '"></div>').dxNumberBox({
			                readOnly: !configuracion_transaccion_documento.det_capturar_pordesc,
			                value: options.data.IntPorDescuento,
			                name: "txtDocumento_Detalle_Porcentaje_Des_" + consecutivoProducto,
			                disabled: (!data.habilitar_documento) ? !data.habilitar_documento : (configuracion_transaccion_documento.compra_electronica) ? true : false,
			                inputAttr: {
			                    id: "txtDocumento_Detalle_Porcentaje_Des_cursor_" + consecutivoProducto,
			                    style: "width: 100%; text-align:right;",
			                },
			                tabIndex: Documento_Indice,
			                format: {
			                    type: "percent",
			                    precision: ptro_gen_porcentaje_decimales
			                },
			                onFocusOut: function (data) {
			                    if (options.value != data.component._parsedValue) {
			                        detalle = options.data;
			                        detalle.IntPorDescuento = data.component._parsedValue;
			                        options.value = data.component._parsedValue;
			                        Detalle_Pendiente_Por_Actualizar(options.row.rowIndex + 1);
			                    }
			                },
			                onKeyDown: function (data) {
			                    if (data.event.key == "Enter") {
			                        //% descuento
			                        if ((!configuracion_transaccion_documento.det_mostrar_sucursal) && (!configuracion_transaccion_documento.det_mostrar_ccosto) && (!configuracion_transaccion_documento.det_mostrar_subccosto) && (!configuracion_transaccion_documento.det_capturar_costo) && (!configuracion_transaccion_documento.det_capturar_valordesc)) {
			                            if (options.data.IdSeguridad == "" || options.data.IdSeguridad == undefined) {
			                                detalle = options.data;
			                                detalle.IntPorDescuento = data.component._parsedValue;
			                                GuardarDocumentoDetalle(detalle, options.row.rowIndex + 1);
			                                $("#txtDocumento_Detalle_Boton_" + (options.row.rowIndex + 1)).hide();
			                            } else {
			                                var datos = $("#txtDocumento_Detalle_Boton_" + (options.row.rowIndex + 1));
			                                if (datos[0].accessKey == "si") {
			                                    detalle = options.data;
			                                    detalle.IntPorDescuento = data.component._parsedValue;
			                                    ActualizarDocumentoDetalle(detalle, (options.row.rowIndex + 1));
			                                }
			                            }
			                        }
			                    }
			                }
			            }).dxValidator({
			                validationGroup: "ValidarGestionDocumentoDetalle_" + consecutivoProducto,
			                validationRules: [{
			                    type: "range",
			                    max: 1,
			                    min: 0,
			                    message: "Porcentaje de descuento fuera de rango"
			                }]
			            }).appendTo(container);
			        },
			    },

			    //Vr Des
			    {
			        caption: "Valor descuento",
			        dataField: "IntValorDescuento",
			        width: "12%",
			        allowFiltering: false,
			        allowSorting: false,
			        disabled: (!data.habilitar_documento) ? !data.habilitar_documento : (configuracion_transaccion_documento.compra_electronica) ? true : false,
			        visible: configuracion_transaccion_documento.det_mostrar_valordesc,
			        cssClass: "remover_padding centrarTextoVerticalmente",
			        cellTemplate: function (container, options) {
			            if (configuracion_transaccion_documento.det_mostrar_valordesc && configuracion_transaccion_documento.det_capturar_valordesc) {
			                Documento_Indice++;
			            }
			            $('<div id="txtDocumento_Detalle_VrDes_' + consecutivoProducto + '"></div>').dxNumberBox({
			                readOnly: !configuracion_transaccion_documento.det_capturar_valordesc,
			                value: options.data.IntValorDescuento,
			                name: "txtDocumento_Detalle_VrDes_" + consecutivoProducto,
			                disabled: (!data.habilitar_documento) ? !data.habilitar_documento : (configuracion_transaccion_documento.compra_electronica) ? true : false,
			                inputAttr: {
			                    id: "txtDocumento_Detalle_VrDes_cursor_" + consecutivoProducto,
			                    style: "width: 100%; text-align:right;",
			                },
			                tabIndex: Documento_Indice,
			                format: {
			                    type: "fixedPoint",
			                    precision: ptro_gen_valor_decimales_d
			                },
			                onFocusOut: function (data) {
			                    if (options.value != data.component._parsedValue) {
			                        detalle = options.data;
			                        detalle.IntValorDescuento = data.component._parsedValue;
			                        options.value = data.component._parsedValue;
			                        Detalle_Pendiente_Por_Actualizar(options.row.rowIndex + 1);
			                    }
			                },
			                onKeyDown: function (data) {
			                    if (data.event.key == "Enter") {
			                        if ((!configuracion_transaccion_documento.det_mostrar_sucursal) && (!configuracion_transaccion_documento.det_mostrar_ccosto) && (!configuracion_transaccion_documento.det_mostrar_subccosto) && (!configuracion_transaccion_documento.det_capturar_costo)) {
			                            if (options.data.IdSeguridad == "" || options.data.IdSeguridad == undefined) {
			                                detalle = options.data;
			                                detalle.IntValorDescuento = data.component._parsedValue;
			                                GuardarDocumentoDetalle(detalle, options.row.rowIndex + 1);
			                                $("#txtDocumento_Detalle_Boton_" + (options.row.rowIndex + 1)).hide();
			                            } else {
			                                var datos = $("#txtDocumento_Detalle_Boton_" + (options.row.rowIndex + 1));
			                                if (datos[0].accessKey == "si") {
			                                    detalle = options.data;
			                                    detalle.IntValorDescuento = data.component._parsedValue;
			                                    ActualizarDocumentoDetalle(detalle, (options.row.rowIndex + 1));
			                                }
			                            }
			                        }
			                    }
			                }
			            }).dxValidator({
			                validationGroup: "ValidarGestionDocumentoDetalle_" + consecutivoProducto,
			                validationRules: [
                                {
                                    type: "numeric",
                                    message: "El campo debe ser numerico"
                                },
                                {
                                    type: "range",
                                    min: 0,
                                    message: "Valor de descuento no puede ser negativo"
                                }
			                ]
			            }).appendTo(container);
			        }
			    },

			    //Vr Iva
			    {
			        caption: "IVA",
			        dataField: "IntValorIva",
			        width: "10%",
			        allowFiltering: false,
			        allowSorting: false,
			        disabled: (!data.habilitar_documento) ? !data.habilitar_documento : (configuracion_transaccion_documento.compra_electronica) ? true : false,
			        cssClass: "centrarTextoVerticalmente",
			        cellTemplate: function (container, options) {
			            var titulo = "title = '" + FormatoHgi.monto(options.data.IntValorIva) + "'";
			            $('<span type="number" ' + titulo + ' class="ng-pristine ng-untouched ng-valid ng-empty" id="txtDocumento_Detalle_VrIva_' + consecutivoProducto + '">' + FormatoHgi.monto(options.data.IntValorIva, ptro_gen_valor_decimales_d) + '</span>').appendTo(container);
			        },
			    },

			    //Vr Impuesto1
			    {
			        caption: "Impuesto1",
			        dataField: "IntVrImpuesto1",
			        width: "10%",
			        allowFiltering: false,
			        allowSorting: false,
			        disabled: (!data.habilitar_documento) ? !data.habilitar_documento : (configuracion_transaccion_documento.compra_electronica) ? true : false,
			        visible: configuracion_transaccion_documento.det_mostrar_vrimpuesto1,
			        cssClass: "centrarTextoVerticalmente",
			        cellTemplate: function (container, options) {
			            var titulo = "title = '" + FormatoHgi.monto(options.data.IntVrImpuesto1) + "'";
			            $('<span type="number" ' + titulo + 'class="ng-pristine ng-untouched ng-valid ng-empty" id="txtDocumento_Detalle_VrImpuesto_' + consecutivoProducto + '">' + FormatoHgi.monto(options.data.IntVrImpuesto1, ptro_gen_valor_decimales_d) + '</span>').appendTo(container);
			        },
			    },
                 //Vr Impuesto2
			    {
			        caption: "Impuesto2",
			        dataField: "IntVrImpuesto2",
			        width: "10%",
			        allowFiltering: false,
			        allowSorting: false,
			        disabled: (!data.habilitar_documento) ? !data.habilitar_documento : (configuracion_transaccion_documento.compra_electronica) ? true : false,
			        visible: configuracion_transaccion_documento.det_mostrar_vrimpuesto2,
			        cssClass: "centrarTextoVerticalmente",
			        cellTemplate: function (container, options) {
			            var titulo = "title = '" + FormatoHgi.monto(options.data.IntVrImpuesto2) + "'";
			            $('<span type="number" ' + titulo + 'class="ng-pristine ng-untouched ng-valid ng-empty" id="txtDocumento_Detalle_VrImpuesto2_' + consecutivoProducto + '">' + FormatoHgi.monto(options.data.IntVrImpuesto2, ptro_gen_valor_decimales_d) + '</span>').appendTo(container);
			        },
			    },

			    //Sucursal
			    {
			        caption: "Sucursal",
			        dataField: "StrSucursal",
			        //fixed: true,
			        width: "12%",
			        allowFiltering: false,
			        allowSorting: false,
			        disabled: !data.habilitar_documento,
			        cssClass: "remover_padding centrarTextoVerticalmente",
			        visible: configuracion_transaccion_documento.det_mostrar_sucursal,
			        cellTemplate: function (container, options) {
			            if (configuracion_transaccion_documento.det_mostrar_sucursal) {
			                Documento_Indice++;
			            }
			            //Documento_Indice++;
			            SrvComboTabla.ObtenerFiltro({
			                Titulo: "Sucursal",
			                Nombre: 'Documento_Detalle_Sucursal_' + consecutivoProducto,
			                urlapi2: '/api/Sucursales/Consultar?valida_permiso=false',
			                urlapi3: '/api/Sucursales/ConsultarPorCodigo?valida_permiso=false&codigo_objeto=',
			                ValidarVacio: true,
			                index: Documento_Indice,
			                LargoCodigo: 12,
			                //LargoTexto: 7,
			                Ocultar_Lista: true,
			                Valor: options.data.StrSucursal,
			                Contenedor: "gridDocumentos",
			                //Nombre_Function: "TeclaEnterDocumento_Detalle_Sucursal();",
			                //Grupo_Validacion: "ValidarGestionDocumentoDetallePagos_" + consecutivoPagoPos,
			            }).then(function (Datos) {
			                $('<div>').append(Datos).appendTo(container);
			                var index = (options.row.rowIndex + 1);
			                $("#txt_filtro_Documento_Detalle_Sucursal_" + index).change(function (data) {
			                    if (options.data.IdSeguridad == "" || options.data.IdSeguridad == undefined) {
			                        detalle = options.data;
			                        detalle.StrSucursal = $(this).val();
			                        //GuardarDocumentoDetalle(detalle, options.row.rowIndex + 1);
			                        //$("#txtDocumento_Detalle_Boton_" + (options.row.rowIndex + 1)).hide();
			                        $('#txtDocumento_Detalle_Boton_' + (options.row.rowIndex + 1)).focus();
			                    } else {
			                        var datos = $("#txtDocumento_Detalle_Boton_" + (options.row.rowIndex + 1));
			                        options.data.StrSucursal = $(this).val();
			                        detalle = options.data;
			                        //ActualizarDocumentoDetalle(detalle, (options.row.rowIndex + 1));
			                        $('#txtDocumento_Detalle_Boton_' + (options.row.rowIndex + 1)).focus();
			                    }
			                    if ((!configuracion_transaccion_documento.det_mostrar_ccosto) && (!configuracion_transaccion_documento.det_mostrar_subccosto) && (!configuracion_transaccion_documento.det_capturar_costo)) {
			                        Detalle_Pendiente_Por_Actualizar(options.row.rowIndex + 1);
			                    }
			                    //var datos = $("#txtDocumento_Detalle_Boton_" + (options.row.rowIndex + 1));
			                    //options.data.StrSucursal = $(this).val();
			                    //detalle = options.data;
			                    //ActualizarDocumentoDetalle(detalle, (options.row.rowIndex + 1));
			                });
			            })
			        }
			    },

			    //Ccosto
			    {
			        caption: "Centro de costo",
			        dataField: "StrCCosto",
			        //fixed: true,
			        width: "12%",
			        allowFiltering: false,
			        allowSorting: false,
			        disabled: !data.habilitar_documento,
			        visible: configuracion_transaccion_documento.det_mostrar_ccosto,
			        cssClass: "remover_padding centrarTextoVerticalmente",
			        cellTemplate: function (container, options) {
			            if (configuracion_transaccion_documento.det_mostrar_ccosto) {
			                Documento_Indice++;
			            }
			            //Documento_Indice++;
			            SrvComboTabla.ObtenerFiltro({
			                Titulo: "Centro de costo",
			                Nombre: 'Documento_Detalle_Ccosto_' + consecutivoProducto,
			                urlapi2: '/api/CentrosCostos/Consultar?valida_permiso=false',
			                urlapi3: '/api/CentrosCostos/ConsultarPorCodigo?valida_permiso=false&codigo_objeto=',
			                ValidarVacio: true,
			                index: Documento_Indice,
			                LargoCodigo: 12,
			                //LargoTexto: 7,
			                Ocultar_Lista: true,
			                Valor: options.data.StrCCosto,
			                Contenedor: "gridDocumentos",
			                //Nombre_Function: "TeclaEnterDocumentosPago_Detalle_Tercero();",
			                //Grupo_Validacion: "ValidarGestionDocumentoDetallePagos_" + consecutivoPagoPos,
			            }).then(function (Datos) {
			                $('<div>').append(Datos).appendTo(container);
			                var index = (options.row.rowIndex + 1);
			                $("#txt_filtro_Documento_Detalle_Ccosto_" + index).change(function (data) {
			                    if (options.data.IdSeguridad == "" || options.data.IdSeguridad == undefined) {
			                        detalle = options.data;
			                        detalle.StrCCosto = $(this).val();
			                        //GuardarDocumentoDetalle(detalle, options.row.rowIndex + 1);
			                        //$("#txtDocumento_Detalle_Boton_" + (options.row.rowIndex + 1)).hide();
			                        $('#txtDocumento_Detalle_Boton_' + (options.row.rowIndex + 1)).focus();
			                    } else {
			                        var datos = $("#txtDocumento_Detalle_Boton_" + (options.row.rowIndex + 1));
			                        options.data.StrCCosto = $(this).val();
			                        detalle = options.data;
			                        //ActualizarDocumentoDetalle(detalle, (options.row.rowIndex + 1));
			                        $('#txtDocumento_Detalle_Boton_' + (options.row.rowIndex + 1)).focus();
			                    }
			                    if ((!configuracion_transaccion_documento.det_mostrar_subccosto) && (!configuracion_transaccion_documento.det_capturar_costo)) {
			                        Detalle_Pendiente_Por_Actualizar(options.row.rowIndex + 1);
			                    }
			                    //var datos = $("#txtDocumento_Detalle_Boton_" + (options.row.rowIndex + 1));
			                    ////if (datos[0].accessKey == "si") {
			                    //options.data.StrCCosto = $(this).val();
			                    //detalle = options.data;
			                    //ActualizarDocumentoDetalle(detalle, (options.row.rowIndex + 1));
			                    ////}
			                });
			            })
			        }
			    },

			    //SubCcosto
			    {
			        caption: "Subcentro de costo",
			        dataField: "StrSubCCosto",
			        //fixed: true,
			        width: "12%",
			        allowFiltering: false,
			        allowSorting: false,
			        disabled: !data.habilitar_documento,
			        visible: configuracion_transaccion_documento.det_mostrar_subccosto,
			        cssClass: "remover_padding centrarTextoVerticalmente",
			        cellTemplate: function (container, options) {
			            if (configuracion_transaccion_documento.det_mostrar_subccosto) {
			                Documento_Indice++;
			            }
			            //Documento_Indice++;
			            SrvComboTabla.ObtenerFiltro({
			                Titulo: "Sub Ccosto",
			                Nombre: 'Documento_Detalle_SubCcosto_' + consecutivoProducto,
			                urlapi2: '/api/SubCentrosCostos/Consultar?valida_permiso=false',
			                urlapi3: '/api/SubCentrosCostos/ConsultarPorCodigo?valida_permiso=false&codigo_objeto=',
			                ValidarVacio: true,
			                index: Documento_Indice,
			                LargoCodigo: 12,
			                //LargoTexto: 7,
			                Ocultar_Lista: true,
			                Valor: options.data.StrSubCCosto,
			                Contenedor: "gridDocumentos"
			                //Nombre_Function: "TeclaEnterDocumentosPago_Detalle_Tercero();",
			                //Grupo_Validacion: "ValidarGestionDocumentoDetallePagos_" + consecutivoPagoPos,
			            }).then(function (Datos) {
			                $('<div>').append(Datos).appendTo(container);
			                var index = (options.row.rowIndex + 1);
			                $("#txt_filtro_Documento_Detalle_SubCcosto_" + index).change(function (data) {
			                    if (options.data.IdSeguridad == "" || options.data.IdSeguridad == undefined) {
			                        detalle = options.data;
			                        detalle.StrSubCCosto = $(this).val();
			                        //GuardarDocumentoDetalle(detalle, options.row.rowIndex + 1);
			                        //$("#txtDocumento_Detalle_Boton_" + (options.row.rowIndex + 1)).hide();
			                        $('#txtDocumento_Detalle_Boton_' + (options.row.rowIndex + 1)).focus();
			                    } else {
			                        var datos = $("#txtDocumento_Detalle_Boton_" + (options.row.rowIndex + 1));
			                        options.data.StrSubCCosto = $(this).val();
			                        detalle = options.data;
			                        //ActualizarDocumentoDetalle(detalle, (options.row.rowIndex + 1));
			                        $('#txtDocumento_Detalle_Boton_' + (options.row.rowIndex + 1)).focus();
			                    }
			                    if ((!configuracion_transaccion_documento.det_capturar_costo)) {
			                        Detalle_Pendiente_Por_Actualizar(options.row.rowIndex + 1);
			                    }
			                    //var datos = $("#txtDocumento_Detalle_Boton_" + (options.row.rowIndex + 1));
			                    ////if (datos[0].accessKey == "si") {
			                    //options.data.StrSubCCosto = $(this).val();
			                    //detalle = options.data;
			                    //ActualizarDocumentoDetalle(detalle, (options.row.rowIndex + 1));
			                    ////}
			                });
			            })
			        }
			    },

			    //Vr Costo
			    {
			        caption: "Costo",
			        dataField: "IntValorCosto",
			        width: "12%",
			        allowFiltering: false,
			        allowSorting: false,
			        disabled: (!data.habilitar_documento) ? !data.habilitar_documento : (configuracion_transaccion_documento.compra_electronica) ? true : false,
			        visible: configuracion_transaccion_documento.det_mostrar_costo,
			        cssClass: "remover_padding centrarTextoVerticalmente",
			        cellTemplate: function (container, options) {
			            if (configuracion_transaccion_documento.det_mostrar_costo) {
			                Documento_Indice++;
			            }
			            $('<div id="txtDocumento_Detalle_VrCosto_' + consecutivoProducto + '"></div>').dxNumberBox({
			                readOnly: !configuracion_transaccion_documento.det_capturar_costo,
			                value: options.data.IntValorCosto,
			                name: "txtDocumento_Detalle_VrCosto_" + consecutivoProducto,
			                disabled: (!data.habilitar_documento) ? !data.habilitar_documento : (configuracion_transaccion_documento.compra_electronica) ? true : false,
			                inputAttr: {
			                    id: "txtDocumento_Detalle_VrCosto_cursor_" + consecutivoProducto,
			                    style: "width: 100%; text-align:right;",
			                },
			                tabIndex: Documento_Indice,
			                format: {
			                    type: "fixedPoint",
			                    precision: ptro_gen_valor_decimales_d
			                },
			                onValueChanged: function (data) {
			                    if (options.value != data.component._parsedValue) {
			                        detalle = options.data;
			                        detalle.IntValorCosto = data.component._parsedValue;
			                        options.value = data.component._parsedValue;
			                        Detalle_Pendiente_Por_Actualizar(options.row.rowIndex + 1);
			                    }
			                },
			                onFocusOut: function (data) {
			                    if (options.value != data.component._parsedValue) {
			                        detalle = options.data;
			                        detalle.IntValorCosto = data.component._parsedValue;
			                        options.value = data.component._parsedValue;
			                        Detalle_Pendiente_Por_Actualizar(options.row.rowIndex + 1);
			                    }
			                },
			                onKeyDown: function (data) {
			                    if (data.event.key == "Enter") {
			                        //Valor Costo es el ultimo campo del grid
			                        if (options.data.IdSeguridad == "" || options.data.IdSeguridad == undefined) {
			                            detalle = options.data;
			                            detalle.IntValorCosto = data.component._parsedValue;
			                            GuardarDocumentoDetalle(detalle, options.row.rowIndex + 1);
			                            $("#txtDocumento_Detalle_Boton_" + (options.row.rowIndex + 1)).hide();
			                        } else {
			                            var datos = $("#txtDocumento_Detalle_Boton_" + (options.row.rowIndex + 1));
			                            if (datos[0].accessKey == "si") {
			                                detalle = options.data;
			                                detalle.IntValorCosto = data.component._parsedValue;
			                                ActualizarDocumentoDetalle(detalle, (options.row.rowIndex + 1));
			                            }
			                        }
			                    }
			                }
			            }).dxValidator({
			                validationGroup: "ValidarGestionDocumentoDetalle_" + consecutivoProducto,
			                validationRules: [{
			                    type: "numeric",
			                    message: "El campo debe ser numérico"
			                }, {
			                    type: "range",
			                    min: 0,
			                    message: "Valor del costo no puede ser negativo"
			                }]
			            }).appendTo(container);
			        }
			    },

                // Total
			    {
			        caption: "Total",
			        dataField: "IntTotal",
			        width: "12%",
			        allowFiltering: false,
			        allowSorting: false,
			        cssClass: "centrarTextoVerticalmente",
			        //disabled: (!data.habilitar_documento) ? !data.habilitar_documento : (configuracion_transaccion_documento.compra_electronica) ? true : false,
			        cellTemplate: function (container, options) {
			            var titulo = "title = '" + FormatoHgi.monto(options.data.IntTotal, ptro_gen_valor_decimales) + "'";
			            $('<span type="text"  ' + titulo + 'class="ng-pristine ng-untouched ng-valid ng-empty"  id="txtDocumento_Detalle_totalF_' + consecutivoProducto + '">' + FormatoHgi.monto(options.data.IntTotal, ptro_gen_valor_decimales) + '</span>').appendTo(container);
			        },
			    },

			    //Botón Guardar
			    {
			        width: "7%",
			        disabled: !data.habilitar_documento,
			        alignment: 'center',
			        cssClass: "remover_padding centrarTextoVerticalmente",
			        cellTemplate: function (container, options) {
			            //Documento_Indice++;
			            $("<div id='txtDocumento_Detalle_Boton_" + consecutivoProducto + "' style='display:none;'></div>").dxButton({
			                icon: "check",
			                type: "success",
			                name: "txtDocumento_Detalle_Boton" + consecutivoProducto,
			                id: "txtDocumento_Detalle_Boton" + consecutivoProducto,
			                tabIndex: Documento_Indice + 1,
			                disabled: !data.habilitar_documento,
			                validationGroup: "ValidarGestionDocumentoDetalle_" + consecutivoProducto,
			                inputAttr: {
			                    id: "txtDocumento_Detalle_Boton" + consecutivoProducto,
			                    style: "width: 100%; text-align:center;",
			                },
			                accessKey: "No",
			                onClick: function (e) {
			                    var index = options.row.rowIndex + 1;
			                    var result = e.validationGroup.validate();
			                    if (result.isValid) {
			                        GuardaOActualiza(options);
			                    } else {
			                        var permite_guardar = true;
			                        try {
			                            result.brokenRules.forEach(function (v) {
			                                if (configuracion_transaccion_documento.control_existencias == 2 && v.message == "Saldo Inexistente") {
			                                    permite_guardar = false;
			                                    DevExpress.ui.notify(v.message, 'error', 3000);
			                                    setTimeout(function () {
			                                        $("#txtDocumento_Detalle_Cantidad_cursor_" + index).focus();
			                                    }, 500);
			                                    throw "Salir del forEach";
			                                }
			                                if ((configuracion_transaccion_documento.control_costo == 2 && v.message == " Precio por Debajo Del costo")) {//Bloqueo
			                                    permite_guardar = false;
			                                    DevExpress.ui.notify(v.message, 'error', 3000);
			                                    try {
			                                        DevExpress.ui.notify(result.brokenRules[0].message, 'error', 3000);
			                                    } catch (e) {
			                                        DevExpress.ui.notify("Debe validar los campos que estan en color rojo para poder guardar", 'error', 3000);
			                                    }
			                                    setTimeout(function () {
			                                        switch (v.message) {
			                                            case "Precio por debajo del costo":
			                                                $("#txtDocumento_Detalle_ValorUnitario_cursor_" + index).focus();
			                                                break;
			                                            case " Precio por Debajo Del costo":
			                                                $("#txtDocumento_Detalle_ValorUnitario_cursor_" + index).focus();
			                                                break;
			                                            case "Precio por debajo del Registrado al Producto":
			                                                $("#txtDocumento_Detalle_ValorUnitario_cursor_" + index).focus();
			                                                break;
			                                            case "Saldo Inexistente":
			                                                $("#txtDocumento_Detalle_Cantidad_cursor_" + index).focus();
			                                                break;
			                                            default:
			                                                // code block
			                                        }
			                                    }, 500);
			                                    throw "Salir del forEach";
			                                }
			                            });
			                        } catch (e) { }
			                        if (permite_guardar) {
			                            GuardaOActualiza(options);
			                        }
			                    }
			                },
			                onContentReady: function (e) {
			                    setTimeout(function () {
			                        $("#txtDocumento_Detalle_Boton_" + (options.row.rowIndex + 1)).hide();
			                    }
							    , 200);
			                }
			            }).appendTo(container);
			        },
			    },

                //Botón Eliminar
			    {
			        caption: "",
			        width: "3%",
			        alignment: 'center',
			        cssClass: "centrarTextoVerticalmente",
			        cellTemplate: function (container, options) {
			            Eliminar = (options.data.IdSeguridad != undefined && options.data.IdSeguridad != "" && data.habilitar_documento) ? "visibility" : "hidden";
			            $("<div>")
					    .append($('<a style="visibility:' + Eliminar + '; text-decoration: none;" title="Eliminar Producto" class="dx-link dx-link-delete dx-icon-trash"></a>;').dxButton({
					        onClick: function () {
					            LoadSwalConfirm('error', 'Proceso', '¿Desea eliminar el registro ?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', EliminarDetalle, options.data.IdSeguridad);
					        }
					    }).removeClass("dx-button dx-button-normal dx-widget")
					    ).appendTo(container);
			        }
			    },
            ],
            //Totales
			summary: {
				totalItems: [
				    {
				        column: "IntCantidad",
					    summaryType: "sum",
					    displayFormat: "{0}",
					    customizeText: function (data) {
					        return FormatoHgi.monto(data.value, ptro_gen_valor_decimales);
					    }
				    },
				    {
				        column: "IntValorTotal",
					    summaryType: "sum",
					    displayFormat: "{0}",
					    customizeText: function (data) {
					        return FormatoHgi.monto(data.value, ptro_gen_valor_decimales);
					    }
				    },
                    {
				        column: "IntValorIva",
					    summaryType: "sum",
					    displayFormat: "{0}",
					    customizeText: function (data) {
					        return FormatoHgi.monto(data.value, ptro_gen_valor_decimales);
					    }
                    },
                    {
                        column: "IntVrImpuesto1",
                        summaryType: "sum",
                        displayFormat: "{0}",
                        customizeText: function (data) {
                            return FormatoHgi.monto(data.value, ptro_gen_valor_decimales);
                        }
                    },
				    {
					    name: "diferencia",
					    column: "IntTotal",
					    summaryType: "sum",
					    displayFormat: "$ {0}",
					    cssClass: "DifenciaPagoDocumentos",
					    customizeText: function (data) {
					        return FormatoHgi.monto(data.value, ptro_gen_valor_decimales);
					    }
				    },
				]
			}
            //summary: {
            //    totalItems: [
            //        { name: "customSummary1", summaryType: "custom" },
            //        { name: "customSummary2", summaryType: "custom" }
            //    ],
            //    //calculateCustomSummary: function(options) {
            //    //    // Calculating "customSummary1"
            //    //    if(options.name == "customSummary1") {
            //    //        switch(options.summaryProcess) {
            //    //            case "start":
            //    //                // Initializing "totalValue" here
            //    //                break;
            //    //            case "calculate":
            //    //                // Modifying "totalValue" here
            //    //                break;
            //    //            case "finalize":
            //    //                // Assigning the final value to "totalValue" here
            //    //                break;
            //    //        }
            //    //    }
 
            //    //    // Calculating "customSummary2"
            //    //    if(options.name == "customSummary2") {
            //    //        // ...
            //    //        // Same "switch" statement here
            //    //    }
            //    //}
            //}
        });

        //Crear Nueva linea en blanco
        CrearNuevoDetalle(detalle_en_blanco.detalles);

        //// Agregar fila vacía
        //setTimeout(function () {                
        //    $("#PuntoDeVenta_GridProductos").dxDataGrid("instance").addRow();
        //    //PuntoDeVenta_ModalPagoDocumento_gridMovimientos.addRow();    
        //    // Enfocar línea vacía
        //    //PuntoDeVenta_ModalPagoDocumento_gridMovimientos.option('focusedRowKey', "");
        //}, 200);

        setTimeout(function () {
            $('#PuntoDeVenta_GridProductos input[accesskey="codigo_producto"]:last').focus();
        }, 500);
    }

    //// Función para mostrar el código y nombre del producto al mismo tiempo en el grid de productos
    //function getDisplayExpr(item) {
    //    if (!item) {
    //        return '';
    //    }

    //    return `${item.Codigo} - ${item.Descripcion}`;
    //}

    var popup = null;
    function MostrarlistadePrecio(index, producto) {

        if (producto != '' && producto != undefined) {

            popup = $('#lista_precio').dxPopup({
                //contentTemplate: popupContentTemplate,
                width: 700,
                height: 170,
                container: '.gridDocumentos',
                showTitle: true,
                title: 'Lista de Precios de ' + producto + ' - ' + $('#txtDocumento_Detalle_Descripcion_' + index).text(),
                visible: false,
                dragEnabled: false,
                closeOnOutsideClick: true,
                showCloseButton: true,
                //position: {
                //	at: 'bottom',
                //	my: 'center',
                //},
                toolbarItems: [
				{
				    widget: 'dxButton',
				    toolbar: 'bottom',
				    location: 'before',
				    options: {
				        inputAttr: {
				            title: "Este es el valor del precio 1",
				        },
				        icon: 'money',
				        text: '1',
				        onClick() {
				            ActualizarPrecioDeLista(index, producto, 1);
				        },
				    },
				}, {
				    widget: 'dxButton',
				    toolbar: 'bottom',
				    location: 'before',
				    options: {
				        icon: 'money',
				        text: '2',
				        onClick() {
				            ActualizarPrecioDeLista(index, producto, 2);
				        },
				    },
				}, {
				    widget: 'dxButton',
				    toolbar: 'bottom',
				    location: 'before',
				    options: {
				        icon: 'money',
				        text: '3',
				        onClick() {
				            ActualizarPrecioDeLista(index, producto, 3);
				        },
				    },
				}, {
				    widget: 'dxButton',
				    toolbar: 'bottom',
				    location: 'before',
				    options: {
				        icon: 'money',
				        text: '4',
				        onClick() {
				            ActualizarPrecioDeLista(index, producto, 4);
				        },
				    },
				}, {
				    widget: 'dxButton',
				    toolbar: 'bottom',
				    location: 'before',
				    options: {
				        icon: 'money',
				        text: '5',
				        onClick() {
				            ActualizarPrecioDeLista(index, producto, 5);
				        },
				    },
				}, {
				    widget: 'dxButton',
				    toolbar: 'bottom',
				    location: 'before',
				    options: {
				        icon: 'money',
				        text: '6',
				        onClick() {
				            ActualizarPrecioDeLista(index, producto, 6);
				        },
				    },
				}, {
				    widget: 'dxButton',
				    toolbar: 'bottom',
				    location: 'before',
				    options: {
				        icon: 'money',
				        text: '7',
				        onClick() {
				            ActualizarPrecioDeLista(index, producto, 7);
				        },
				    },
				}, {
				    widget: 'dxButton',
				    toolbar: 'bottom',
				    location: 'before',
				    options: {
				        icon: 'money',
				        text: '8',
				        onClick() {
				            ActualizarPrecioDeLista(index, producto, 8);
				        },
				    },
				}],
            }).dxPopup('instance');

            popup.show();
        }

    }

    function ActualizarPrecioDeLista(index, producto, lista) {

        SrvProductos.ObtenerPrecioLista(producto, lista).then(function (precio) {
            $('#txtDocumento_Detalle_ValorUnitario_' + index).dxNumberBox({ value: precio });
            $('#txtDocumento_Detalle_ValorUnitario_cursor_' + index).focus();

            popup.hide();
        });
    }

    function GuardaOActualiza(options) {
        detalle.IntValorUnitario = $('#txtDocumento_Detalle_ValorUnitario_' + (options.row.rowIndex + 1)).dxNumberBox("instance").option().value;
        if (options.data.IdSeguridad == "" || options.data.IdSeguridad == undefined) {
            //Crear Nuevo Detalle
            detalle = {
                "IntTransaccion": txt_hgi_PuntoDeVenta_Transaccion,
                "IntDocumento": txt_hgi_PuntoDeVenta_Documento,
                "StrProducto": detalle.StrProducto,
                "IntGratis": detalle.IntGratis,
                "IntBienCubierto": detalle.IntBienCubierto,
                "IntCantidad": detalle.IntCantidad,
                "IntValorUnitario": detalle.IntValorUnitario,
                "IdSeguridad": detalle.IdSeguridad,
                "IntPorDescuento": detalle.IntPorDescuento,
                "IntValorDescuento": detalle.IntValorDescuento,
                "CantidadMaxima": detalle.CantidadMaxima,
                "IntValorCosto": detalle.IntValorCosto,
                "StrSucursal": detalle.StrSucursal,
                "StrCCosto": detalle.StrCCosto,
                "StrSubCCosto": detalle.StrSubCCosto,
            }

            angular.element('#PuntoDeVentaController').scope().GuardarDetalleDocumentoCtrl(detalle);

            $("#txtDocumento_Detalle_Boton_" + (options.row.rowIndex + 1)).hide();


        } else {
            //ActualizarDocumentoDetalle(options.data, (options.row.rowIndex + 1));
            //Actualizar
            if (detalle.IdSeguridad != "" && detalle.IdSeguridad != undefined) {

                if (detalle.IdSeguridad == "null") {
                    DevExpress.ui.notify("El detalle actual no tiene id de seguridad", 'error', 3000);
                    return false;
                }
                detalle = {
                    "IdSeguridad": detalle.IdSeguridad,
                    "IntTransaccion": detalle.IntTransaccion,
                    "IntDocumento": detalle.IntDocumento,
                    "StrProducto": detalle.StrProducto,
                    "IntGratis": detalle.IntGratis,
                    "IntBienCubierto": detalle.IntBienCubierto,
                    "IntCantidad": detalle.IntCantidad,
                    "IntValorUnitario": detalle.IntValorUnitario,
                    "IdSeguridad": detalle.IdSeguridad,
                    "IntPorDescuento": detalle.IntPorDescuento,
                    "IntValorDescuento": detalle.IntValorDescuento,
                    "IntValorCosto": detalle.IntValorCosto,
                    "StrSucursal": detalle.StrSucursal,
                    "StrCCosto": detalle.StrCCosto,
                    "StrSubCCosto": detalle.StrSubCCosto,
                }
                angular.element('#PuntoDeVentaController').scope().GuardarDetalleDocumentoCtrl(detalle, options.row.rowIndex + 1);
            }
        }
    }

    //Eliminar Detalle
    function EliminarDetalle(IdSeguridad) {
        $("#lblPuntoDeVenta_existencia").text("");
        SrvDocumentos.EliminarDetalle(IdSeguridad).then(function (data) {
            AlmacenDocumentos.push([{
                type: "remove",
                key: IdSeguridad
            }]);
            try {
                ConsultarDetalleProductos(data);
            } catch (e) { }

            try {
                LlenarEncabezado_Documento(data);
            } catch (e) {

            }

        });
    }

    /// TOTALES
    //Campos de totales y observaciones
    $("#PuntoDeVenta_Observaciones").dxTextArea({
        value: "",
        onValueChanged: function (data) {
            txt_hgi_documento_observaciones = data.value;
        }
    }).dxTextArea("instance");

    $("#PuntoDeVenta_Totales_Manuales").dxRadioGroup({
        items: datos_totales_manuales,
        layout: "horizontal",
        displayExpr: "Descripcion",
        valueExpr: "Codigo",
        disabled: !configuracion_transaccion_documento.encabezado_totales_manuales,
        value: datos_totales_manuales[SeleccionarItem(datos_totales_manuales, txt_hgi_documento_totales_manuales)].Codigo,
        onValueChanged: function (data) {
            txt_hgi_documento_totales_manuales = data.value;

            //if (txt_hgi_documento_totales_manuales == 1) {
            //    $("#txtDocumento_RteFte").dxNumberBox({
            //        readOnly: false,
            //    });

            //    $("#txtDocumento_RetIva").dxNumberBox({
            //        readOnly: false,
            //    });
            //}


        },
        //onContentReady: function (data) {
        //	txt_hgi_documento_totales_manuales = datos_totales_manuales[SeleccionarItem(datos_totales_manuales, datos.IntModoGral)].Codigo;

        //$('#PuntoDeVenta_Totales_Manuales').keydown(function (data) {
        //	if (data.keyCode == 13 || data.keyCode == 113) {
        //		TeclaEnterParametrosGenerales("PuntoDeVenta_Totales_Manuales");
        //	}
        //});
        //},
    });

    //$("#txtDocumento_RteFte").dxNumberBox({
    //    readOnly: true,
    //    value: 0,
    //    format: {
    //        type: "fixedPoint",
    //        precision: ptro_gen_valor_decimales
    //    },
    //    inputAttr: {
    //        style: "width: 100%; text-align:right;",
    //    },
    //});

    //$("#txtDocumento_RetIva").dxNumberBox({
    //    readOnly: true,
    //    value: 0,
    //    format: {
    //        type: "fixedPoint",
    //        precision: ptro_gen_valor_decimales
    //    },
    //    inputAttr: {
    //        style: "width: 100%; text-align:right;",
    //    },
    //});

    //$("#txtDocumento_AutReteF").dxNumberBox({
    //    readOnly: true,
    //    value: 0,
    //    format: {
    //        type: "fixedPoint",
    //        precision: ptro_gen_valor_decimales
    //    },
    //    inputAttr: {
    //        style: "width: 100%; text-align:right;",
    //    },
    //});

    //$("#txtDocumento_RetIca").dxNumberBox({
    //    readOnly: true,
    //    value: 0,
    //    format: {
    //        type: "fixedPoint",
    //        precision: ptro_gen_valor_decimales
    //    },
    //    inputAttr: {
    //        style: "width: 100%; text-align:right;",
    //    },
    //});

    //$("#txtDocumento_Neto").dxNumberBox({
    //    readOnly: true,
    //    value: 0,
    //    format: {
    //        type: "fixedPoint",
    //        precision: ptro_gen_valor_decimales
    //    },
    //    inputAttr: {
    //        style: "width: 100%; text-align:right;",
    //    },
    //});

    $("#PuntoDeVenta_Valor").dxNumberBox({
        readOnly: true,
        value: 0,
        format: {
            type: "fixedPoint",
            precision: ptro_gen_valor_decimales
        },
        inputAttr: {
            style: "width: 100%; text-align:right;",
        },
    });

    $("#PuntoDeVenta_totales_Descuento").dxNumberBox({
        readOnly: true,
        value: 0,
        format: {
            type: "fixedPoint",
            precision: ptro_gen_valor_decimales
        },
        inputAttr: {
            style: "width: 100%; text-align:right;",
        },
    });

    $("#PuntoDeVenta_SubTotal").dxNumberBox({
        readOnly: true,
        value: 0,
        format: {
            type: "fixedPoint",
            precision: ptro_gen_valor_decimales
        },
        inputAttr: {
            style: "width: 100%; text-align:right;",
        },
    });

    $("#PuntoDeVenta_Iva").dxNumberBox({
        readOnly: true,
        value: 0,
        format: {
            type: "fixedPoint",
            precision: ptro_gen_valor_decimales
        },
        inputAttr: {
            style: "width: 100%; text-align:right;",
        },
    });

    $("#PuntoDeVenta_ImpCon").dxNumberBox({
        readOnly: true,
        value: 0,
        format: {
            type: "fixedPoint",
            precision: ptro_gen_valor_decimales
        },
        inputAttr: {
            style: "width: 100%; text-align:right;",
        },
    });

    $("#PuntoDeVenta_Total").dxNumberBox({
        readOnly: true,
        value: 0,
        format: {
            type: "fixedPoint",
            precision: ptro_gen_valor_decimales
        },
        inputAttr: {
            style: "width: 100%; text-align: right; font-weight: bold;",
        },
    });

    //Botón guardar
    $("#PuntoDeVenta_BtnGuardarDocumento").dxButton({
        icon: "save",
        text: "Guardar",
        type: "success",
        validationGroup: ValidarPuntoDeVenta,
        onClick: function (e) {
            var result = e.validationGroup.validate();
            if (result.isValid) {
                GuardarEncabezado();
                //Se debe Validar si se va a colocar dentro del tecla enter del tercero
                $rootScope.PuntoDeVenta_ConsultarProductos();
            } else {
                abrirModal("modal_Documento_validacion");
            }
        },
    });

    $("#PuntoDeVenta_BtnEliminarDocumento").dxButton({
        icon: "close",
        text: "Eliminar",
        type: "danger",
        visible: false,
        validationGroup: ValidarPuntoDeVenta,
        onClick: function (e) {
            var result = e.validationGroup.validate();
            if (result.isValid) {
                LoadSwalConfirm('error', 'Proceso', '¿Desea eliminar el registro ?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', EliminarDocumento, txt_hgi_Documento_idSeguridad);
            } else {
                abrirModal("modal_Documento_validacion");
            }
        }
    });

    //Eliminar Documento
    function EliminarDocumento(IdSeguridad) {
        SrvDocumentos.Eliminar(IdSeguridad).then(function (data) {
            try {
                if (data != "" && data != undefined) {
                    LoadSwalBasic('error', 'Proceso', data, 'btn btn-danger', 'Aceptar');
                }
            } catch (e) {
                //Se coloca esta validación ya que no siempre llega esta propiedad
            }
            PuntoDeVenta_IrGestion();
            $rootScope.ObtenerDocumentos(txtDocumento_Lista_Transacciones, fecha_inicio, fecha_fin, txtDocumento_Numero_Documento, txt_hgi_Filtro_PuntoDeVenta_Tercero);
        });
    }

    // Botón Cerrar
    $("#PuntoDeVenta_BtnSalir").dxButton({
        icon: "close",
        text: "Salir",
        type: "default",
        onClick: function (e) {
            // Salir de la caja e ir al modal de Seleccionar caja
            PuntoDeVenta_IrElegirCaja();
            //$rootScope.ObtenerDocumentos(txtDocumento_Lista_Transacciones, fecha_inicio, fecha_fin, txtDocumento_Numero_Documento, txt_hgi_Filtro_PuntoDeVenta_Tercero);

            // Enfocar campo Caja del modal Seleccionar caja
            PuntoDeVenta_ModalSeleccionarCaja_Caja.focus();
        }
    });

    // Botón Nuevo documento
    $("#PuntoDeVenta_BtnNuevoDocumento").dxButton({
        icon: "add",
        text: "Nuevo",
        //type: "default",
        onClick: function (e) {
            $("#lblPuntoDeVenta_UltimoDocumento").text('');
            Set_PuntoDeVenta_Transaccion('');
            txt_hgi_PuntoDeVenta_Documento = "";
            $("#txtPuntoDeVenta_Documento").val('');
            $("#txtPuntoDeVenta_DocumentoNew").dxNumberBox({ value: '' });

            // Limpiar formulario
            PuntoDeVenta_LimpiarDocumento();

            // 
            DocumentosIrAGestion();

            // Enfocar campo Transacciones
            var indexTransaccion = $("#PuntoDeVenta_Transaccion").dxLookup("instance").option().tabIndex;
            indexTransaccion = indexTransaccion - 1;
            envia_foco_al_siguiente_campo(indexTransaccion);
        }
    });

    // Botón Imprimir documento
    $("#PuntoDeVenta_BtnImprimirDocumento").dxButton({
        icon: "print",
        text: "Imprimir",
        visible: false,
        onClick: function (e) {
            Documento_impreso = true;
            //Actualizar Documento antes de enviar a la DIAN
            try {
                SrvDocumentos.RecalcularValores(txt_hgi_Documento_idSeguridad).then(function (data) {
                    if (configuracion_transaccion_documento.tipo_documento > 0) {

                        if (url_pdf != "" && url_pdf != undefined && url_pdf != null) {
                            $.ajax({
                                url: sessionStorage.getItem("RutaServicios") + '/api/DocumentosElectronicos/ObtenerURLArchivo', type: 'POST',
                                data: {
                                    id_transaccion: txt_hgi_PuntoDeVenta_Transaccion,
                                    doc_idSeguridad: txt_hgi_Documento_idSeguridad,
                                    url_archivo: url_pdf,
                                    tipo: 0
                                },
                                headers:
								{
								    'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
								},
                                success: function (datos) {
                                    //Abrimos url del archivo
                                    window.open(datos);
                                }
                            });
                        } else {
                            SrvDocumentosElectronicos.ObtenerDocumento(txt_hgi_Documento_idSeguridad, txt_hgi_PuntoDeVenta_Transaccion).then(function (data) {

                                //PuntoDeVenta_ConsultarDocumento(txt_hgi_Documento_idSeguridad);
                                if (data.Ruta_Plataforma != "No se encontró una configuración para el ambiente y la versión solicitados.") {
                                    window.open(data.Ruta_Plataforma + "/Views/ReportDesigner/ReportViewer.aspx?Documento=" + data.Documento + "&Configuracion=" + data.Configuracion);
                                } else {
                                    LoadSwalBasic('error', 'Proceso', "Debe configurar un ambiente en la transacción", 'btn btn-danger', 'Aceptar');
                                }
                            });

                        }
                        //$('<form method="post" action="http://habilitacion.mifacturaenlinea.com.co/Views/ReportDesigner/ReportViewer.aspx" target="TheWindow"> <input type="hidden" name="Documento" value="' + data + '"></form>').appendTo('body').submit().remove();			
                    }
                    else {

                        $.ajax({
                            url: sessionStorage.getItem("RutaServicios") + '/api/ObtenerAutenticacion', type: 'GET',
                            headers:
							{
							    'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
							},
                            success: function (datos) {

                                OpenNewWindowPost(sessionStorage.getItem("RutaServicios") + "/Views/ReportViewer.aspx", {
                                    auth: JSON.stringify(datos),
                                    id_seguridad: txt_hgi_Documento_idSeguridad,
                                    tipo_documento: configuracion_transaccion_documento.tipo_transaccion,
                                    codigo_transaccion: txt_hgi_PuntoDeVenta_Transaccion,
                                    numero_documento: txt_hgi_PuntoDeVenta_Documento
                                });


                            }
                        });
                    }
                });
            } catch (e) {
                console.log(" Error en proceso RecalcularValores : ", e);
            }

        }
    });

    //// Botón Abrir cajón
    //$("#PuntoDeVenta_BtnAbrirCajon").dxButton({
    //    icon: "print",
    //    text: "Abrir cajón",
    //    visible: true,
    //    onClick: function (e) {
    //        //Documento_impreso = true;
    //        //Actualizar Documento antes de enviar a la DIAN
    //        //try {
    //        //    SrvDocumentos.RecalcularValores(txt_hgi_Documento_idSeguridad).then(function (data) {
    //        //        if (configuracion_transaccion_documento.tipo_documento > 0) {

    //        //            if (url_pdf != "" && url_pdf != undefined && url_pdf != null) {
    //        //                $.ajax({
    //        //                    url: sessionStorage.getItem("RutaServicios") + '/api/DocumentosElectronicos/ObtenerURLArchivo', type: 'POST',
    //        //                    data: {
    //        //                        id_transaccion: txt_hgi_PuntoDeVenta_Transaccion,
    //        //                        doc_idSeguridad: txt_hgi_Documento_idSeguridad,
    //        //                        url_archivo: url_pdf,
    //        //                        tipo: 0
    //        //                    },
    //        //                    headers:
	//		//					{
	//		//					    'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
	//		//					},
    //        //                    success: function (datos) {
    //        //                        //Abrimos url del archivo
    //        //                        window.open(datos);
    //        //                    }
    //        //                });
    //        //            } else {
    //        //                SrvDocumentosElectronicos.ObtenerDocumento(txt_hgi_Documento_idSeguridad, txt_hgi_PuntoDeVenta_Transaccion).then(function (data) {

    //        //                    //PuntoDeVenta_ConsultarDocumento(txt_hgi_Documento_idSeguridad);
    //        //                    if (data.Ruta_Plataforma != "No se encontró una configuración para el ambiente y la versión solicitados.") {
    //        //                        window.open(data.Ruta_Plataforma + "/Views/ReportDesigner/ReportViewer.aspx?Documento=" + data.Documento + "&Configuracion=" + data.Configuracion);
    //        //                    } else {
    //        //                        LoadSwalBasic('error', 'Proceso', "Debe configurar un ambiente en la transacción", 'btn btn-danger', 'Aceptar');
    //        //                    }
    //        //                });

    //        //            }
    //        //            //$('<form method="post" action="http://habilitacion.mifacturaenlinea.com.co/Views/ReportDesigner/ReportViewer.aspx" target="TheWindow"> <input type="hidden" name="Documento" value="' + data + '"></form>').appendTo('body').submit().remove();			
    //        //        }
    //        //        else {

    //        //            $.ajax({
    //        //                url: sessionStorage.getItem("RutaServicios") + '/api/ObtenerAutenticacion', type: 'GET',
    //        //                headers:
	//		//				{
	//		//				    'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
	//		//				},
    //        //                success: function (datos) {

    //        //                    OpenNewWindowPost(sessionStorage.getItem("RutaServicios") + "/Views/ReportViewer.aspx", {
    //        //                        auth: JSON.stringify(datos),
    //        //                        id_seguridad: txt_hgi_Documento_idSeguridad,
    //        //                        tipo_documento: configuracion_transaccion_documento.tipo_transaccion,
    //        //                        codigo_transaccion: txt_hgi_PuntoDeVenta_Transaccion,
    //        //                        numero_documento: txt_hgi_PuntoDeVenta_Documento
    //        //                    });

    //        //                }
    //        //            });
    //        //        }
    //        //    });
    //        //} catch (e) {
    //        //    console.log(" Error en proceso RecalcularValores : ", e);
    //        //}
    //    }
    //});

    // Botón Estado caja
    $("#BtnPuntoDeVenta_EstadoCaja").dxButton({
        icon: "print",
        text: "Estado caja",
        type: "default",
        visible: true,
        onClick: function (e) { }
    });

    // Botón Recaudos
    //$("#BtnPuntoDeVenta_Recaudos").dxButton({
    //    icon: "print",
    //    text: "Recaudos",
    //    type: "success",
    //    visible: true,
    //    onClick: function (e) { }
    //});

    // Botón Retiro parcial
    $("#BtnPuntoDeVenta_RetiroParcial").dxButton({
        icon: "print",
        text: "Retiro parcial",
        visible: true,
        onClick: function (e) { }
    });

    //Botón Cerrar caja
    $("#BtnPuntoDeVenta_CerrarCaja").dxButton({
        icon: "save",
        text: "Cerrar caja",
        type: "danger",
        //validationGroup: ValidarPuntoDeVenta,
        onClick: function (e) {
            //var result = e.validationGroup.validate();
            //if (result.isValid) {
            //    GuardarEncabezado();
            //    //Se debe Validar si se va a colocar dentro del tecla enter del tercero
            //    $rootScope.PuntoDeVenta_ConsultarProductos();
            //} else {
            //    abrirModal("modal_Documento_validacion");
            //}
        },
    });

    // Imprimir en lote: Inhabilitado temporalmente porque no se ha terminado la funcionalidad
    //// Imprimir documentos en lote
    //$("#BtnImprimirDocumentoLote").dxButton({
    //	icon: "print",
    //	text: "Imprimir en lote",
    //	visible: false,
    //	onClick: function (e) {

    //		if (txt_hgi_PuntoDeVenta_Transaccion != "") {
    //			abrirModal('modal_Impresion_Lote');

    //			// Cargar impresión en lote por defecto con el último documento
    //			var id_Documento = $('#txtPuntoDeVenta_Documento').val();
    //			$("#imprimir_lote_hasta").dxNumberBox({
    //				value: id_Documento,
    //				min: 1,
    //				max: id_Documento,
    //			});

    //			$("#imprimir_lote_desde").dxNumberBox({
    //				value: id_Documento,
    //				min: 1,
    //				max: id_Documento,
    //			});
    //		}
    //	}
    //});
    // Imprimir en lote: Inhabilitado temporalmente porque no se ha terminado la funcionalidad

    // Cargar campo Imprimir lote desde
    $("#imprimir_lote_desde").dxNumberBox({
        placeholder: "Imprimir desde...",
        displayExpr: "Texto",
        value: null,
        min: 1,
        showSpinButtons: true,
        invalidValueMessage: "El valor debe de ser un número",
        dataSource: imprimir_lote_desde,
        onValueChanged: function (data) {
            imprimir_lote_desde = data.value;

            // Validar que el documento inicial no esté vacío
            if (!imprimir_lote_desde) {
                $("#imprimir_lote_desde").dxNumberBox({
                    value: 1,
                });
            }

            // Validar que el documento inicial sea menor al último
            if (imprimir_lote_desde > imprimir_lote_hasta) {
                $("#imprimir_lote_desde").dxNumberBox({
                    value: imprimir_lote_hasta,
                    min: 1,
                    max: imprimir_lote_hasta,
                });
            }
        },
        elementAttr: {
            id: "imprimir_lote_desde",
            title: "Número del documento desde donde se hará la impresión en lote",
            style: "text-align: right; margin-bottom: 10px;",
            //  class: "class-name"
        }
    }).dxValidator({
        validationGroup: formImprimirDocsLote,
        validationRules: [{
            type: 'required',
            message: 'Documento requerido',
        }, {
            type: "range",
            min: 1,
            message: "Documento no válido"
        }]
    });

    // Cargar campo Imprimir lote hasta
    $("#imprimir_lote_hasta").dxNumberBox({
        placeholder: "Imprimir hasta...",
        displayExpr: "Texto",
        value: null,
        min: 1,
        showSpinButtons: true,
        invalidValueMessage: "El valor debe de ser un número",
        dataSource: imprimir_lote_hasta,
        onValueChanged: function (data) {
            imprimir_lote_hasta = data.value;

            // Validar que el documento inicial no esté vacío
            if (!imprimir_lote_hasta) {
                $("#imprimir_lote_hasta").dxNumberBox({
                    value: 1,
                });
            }

            // Validar que el documento inicial sea menor al último
            if (imprimir_lote_desde > imprimir_lote_hasta) {
                $("#imprimir_lote_desde").dxNumberBox({
                    value: imprimir_lote_hasta,
                    min: 1,
                    max: imprimir_lote_hasta,
                });
            }

            // Actualizar nuevo máximo hasta donde Imprimir en lote
            $("#imprimir_lote_desde").dxNumberBox({ max: imprimir_lote_hasta });
        },
        elementAttr: {
            id: "imprimir_lote_hasta",
            title: "Número del documento hasta donde se hará la impresión en lote",
            style: "text-align: right; margin-bottom: 10px;",
            //  class: "class-name"
        }
    }).dxValidator({
        validationGroup: formImprimirDocsLote,
        validationRules: [{
            type: 'required',
            message: 'Documento requerido',
        }, {
            type: "range",
            min: 1,
            message: "Documento no válido"
        }]
    });

    // Cargar campo Formato de impresión
    //SrvComboTabla.ObtenerFiltro({
    //    Titulo: "Formatos de impresión",
    //    Nombre: 'formato_impresion_lote',
    //    urlapi: '/api/FormatosNet/ConsultarTodo?valida_permiso=false',
    //    ValidarVacio: true,
    //    //index: 2000,
    //    //LargoCodigo: 3,
    //    //LargoTexto: 9,
    //    //Nombre_Function: "TeclaEnterFormatosImpresionCarga();",
    //    elementAttr: {
    //        id: "formato_impresion_lote",
    //        title: "Elige el formato de impresión",
    //        style: "margin-bottom: 10px;",
    //        //  class: "class-name"
    //    },
    //    Grupo_Validacion: "formImprimirDocsLote"
    //}).then(function (Datos) {
    //    $scope.formato_impresion_lote = Datos;
    //});

    $("#summaryImpresionLote").dxValidationSummary({
        validationGroup: formImprimirDocsLote
    });

    // Botón Aceptar para confirmar la impresión en lote
    $("#Btn_Imprimir_Lote_Aceptar").dxButton({
        text: "Aceptar",
        type: "success",
        //tabIndex: 2002,
        //ValidarVacio: true,
        validationGroup: formImprimirDocsLote,
        onClick: function (e) {

            var result = e.validationGroup.validate();
            if (result.isValid) {

                // Validar que el documento inicial sea menor al último
                if (imprimir_lote_desde > imprimir_lote_hasta) {
                    $("#imprimir_lote_desde").dxNumberBox({
                        value: imprimir_lote_hasta,
                        min: 1,
                        max: imprimir_lote_hasta,
                    });
                }

                if (imprimir_lote_desde && imprimir_lote_hasta && txt_hgi_formato_impresion_lote) {

                    $.ajax({
                        url: sessionStorage.getItem("RutaServicios") + '/api/ObtenerAutenticacion', type: 'GET',
                        headers:
                        {
                            'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                        },
                        success: function (datos) {
                            OpenNewWindowPost(sessionStorage.getItem("RutaServicios") + "/Views/ReportViewer.aspx", {
                                auth: JSON.stringify(datos),
                                impresionLote: true,
                                codigo_transaccion: txt_hgi_PuntoDeVenta_Transaccion,
                                imprimir_lote_desde: imprimir_lote_desde,
                                imprimir_lote_hasta: imprimir_lote_hasta,
                                formato_impresion_lote: txt_hgi_formato_impresion_lote,
                            });
                        }
                    });
                }
            }
        },
    });

    // Botón Cancelar para cancelar la impresión en lote
    $("#Btn_Imprimir_Lote_Cancelar").dxButton({
        text: "Cancelar",
        type: "danger",
        //tabIndex: 2003,
        //validationGroup: ValidarGestionDocumentoPedido,
        onClick: function (e) {
            cerrarModal('modal_Impresion_Lote');
        },
    });

    $("#PuntoDeVenta_BtnDian").dxDropDownButton({
        items: opciones_btndian,
        splitButton: true,
        onItemClick: function (e) {

            if (e.itemData.id == 1) {
                EnviarDian();
            }
            else if (e.itemData.id == 2) {
                if (url_xml != "" && url_xml != undefined) {
                    window.open(url_xml);
                } else {
                    DevExpress.ui.notify("Documento Invalido", 'error', 3000);
                }
            }
            else if (e.itemData.id == 3) {
                if (url_pdf != "" && url_pdf != undefined) {
                    window.open(url_pdf);
                } else {
                    DevExpress.ui.notify("Documento Invalido", 'error', 3000);
                }
            }
            //DevExpress.ui.notify(e.itemData.id, "success", 600);
        },
        text: "DIAN",
        icon: "fieldchooser",
        displayExpr: "name",
        keyExpr: "id",
        visible: false,
        useSelectMode: false
    });

    // Botón Pago
    $("#PuntoDeVenta_BtnPago").dxButton({
        disabled: true,
        text: "PAGO",
        icon: "money",
        visible: false,
        onClick: function (e) {
            // Validar si el documento está vacío
            if (txt_hgi_PuntoDeVenta_Documento == "" || txt_hgi_PuntoDeVenta_Documento == null) {
                DevExpress.ui.notify("El documento no puede estar vacío.", 'error', 3000);

                return;
            }

            // Abrir modal Documentos pago
            abrirModal('PuntoDeVenta_ModalPagoDocumento');

            // Consultar lista de pagos del documento
            ConsultarPagosDocumentoPOS(txt_hgi_PuntoDeVenta_Transaccion, txt_hgi_PuntoDeVenta_Documento);

            SrvDocumentos.ObtenerPorDocumentoPagoPos(txt_hgi_PuntoDeVenta_Transaccion, txt_hgi_PuntoDeVenta_Documento).then(function (data) {
                // Cargar pagos al grid
                ConsultarDocumentosPagoPos(data);

                //// Enfocar...
                //setTimeout(function (e) {
                //    $('#txt_filtro_DocumentosPagoPos_Detalle_FPago_' + DocumentosPagosPos_Storage.length).focus();
                //}, 2000);
            });
        }
    });

    $("#PuntoDeVenta_BtnAjuste").dxButton({
        text: "AJUSTE",
        icon: "fieldchooser",
        visible: false,
        onClick: function (e) {
            var result = e.validationGroup.validate();
            if (result.isValid) {
                LoadSwalConfirm('error', 'Proceso', '¿Desea Realizar el Ajuste de Inventario ?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', AjusteDocumento, txt_hgi_Documento_idSeguridad);
            } else {
                abrirModal("modal_Documento_validacion");
            }
        }
    });

    //Ajuste Inventario Documento
    function AjusteDocumento(IdSeguridad) {
        SrvDocumentos.AjusteDocumento(IdSeguridad).then(function (data) {
            DevExpress.ui.notify("Documento guardado con exito", 'success', 3000);
            $("#txtPuntoDeVenta_Documento").val(data.IntDocumento);
            $("#txtPuntoDeVenta_DocumentoNew").dxNumberBox({ value: data.IntDocumento });

            txt_hgi_PuntoDeVenta_Documento = data.IntDocumento;
            txt_hgi_Documento_idSeguridad = data.IdSeguridad;
            ConsultarDetalleProductos(data);
        });
    }

    //
    $scope.ConsultarDocumentoCtrl = function () {
        PuntoDeVenta_ConsultarDocumento(txt_hgi_PuntoDeVenta_Documento);
    }

    // Consultar Documento
    PuntoDeVenta_ConsultarDocumento = function (Codigo) {
        // Limpiar campos documento
        PuntoDeVenta_LimpiarDocumento();

        //txt_hgi_PuntoDeVenta_Documento = $('#txtPuntoDeVenta_Documento').val();

        // Validar si la transacción está vacía
        if (txt_hgi_PuntoDeVenta_Transaccion == undefined || txt_hgi_PuntoDeVenta_Transaccion == "") {
            DevExpress.ui.notify("Debe seleccionar la transacción.", 'error', 3000);

            return false;
        }

        if (txt_hgi_PuntoDeVenta_Documento == undefined || txt_hgi_PuntoDeVenta_Documento == "") {
            //DevExpress.ui.notify("Debe ingresar el numero del documento", 'error', 3000);

            return false;
        }

        SrvDocumentos.ObtenerPorDocumento(txt_hgi_PuntoDeVenta_Transaccion, txt_hgi_PuntoDeVenta_Documento).then(function (data) {
          
            //Se debe Validar si se va a colocar dentro del tecla enter del tercero
            txt_hgi_PuntoDeVenta_Tercero = data.StrTercero;
            txt_hgi_PuntoDeVenta_Vendedor = data.StrDVendedor;
            txt_hgi_PuntoDeVenta_Parametro1 = data.StrParametroDoc;
            txt_hgi_PuntoDeVenta_Bodega = data.IntBodega;
            txt_hgi_PuntoDeVenta_Bodega_D = data.IntBodegaDes;
            txt_hgi_Documento_idSeguridad = data.IdSeguridad;
            $rootScope.PuntoDeVenta_ConsultarProductos();

            if (data.facturae.IntEstado == 0) {
                $("#PuntoDeVenta_BtnDian").dxDropDownButton({
                    items: opciones_btndian2,
                });
            } else {
                $("#PuntoDeVenta_BtnDian").dxDropDownButton({
                    items: opciones_btndian,
                    visible: true
                });
            }

            $("#PuntoDeVenta_BtnEliminarDocumento").dxButton({ visible: true });

            $("#txtPuntoDeVenta_Documento").val(data.IntDocumento);
            $("#txtPuntoDeVenta_DocumentoNew").dxNumberBox({ value: data.IntDocumento });

            try {
                ConsultarDetalleProductos(data);
            } catch (e) { }

            try {
                LlenarEncabezado_Documento(data);
            } catch (e) { }

            try {
                ValidaTopeUVT(data.IntSubtotal);
            } catch (e) { }
        });
    }

    function llenarSoloTotales(data) {
        $("#PuntoDeVenta_Observaciones").dxTextArea({ value: data.StrObservaciones });

        $("#PuntoDeVenta_Totales_Manuales").dxRadioGroup({ value: datos_totales_manuales[SeleccionarItem(datos_totales_manuales, data.IntTotalesManual)].Codigo });

        //$("#txtDocumento_RteFte").dxNumberBox({
        //    readOnly: true,
        //    value: data.IntRetFte,
        //    format: {
        //        type: "fixedPoint",
        //        precision: ptro_gen_valor_decimales
        //    },
        //    inputAttr: {
        //        style: "width: 100%; text-align:right;",
        //    },
        //});

        //$("#txtDocumento_RetIva").dxNumberBox({
        //    readOnly: true,
        //    value: data.IntRetIva,
        //    format: {
        //        type: "fixedPoint",
        //        precision: ptro_gen_valor_decimales
        //    },
        //    inputAttr: {
        //        style: "width: 100%; text-align:right;",
        //    },
        //});

        //$("#txtDocumento_AutReteF").dxNumberBox({
        //    readOnly: true,
        //    value: data.IntRetCree,
        //    format: {
        //        type: "fixedPoint",
        //        precision: ptro_gen_valor_decimales
        //    },
        //    inputAttr: {
        //        style: "width: 100%; text-align:right;",
        //    },
        //});

        //$("#txtDocumento_RetIca").dxNumberBox(
		//{
		//    readOnly: true,
		//    value: data.IntRetIca,
		//    format: {
		//        type: "fixedPoint",
		//        precision: ptro_gen_valor_decimales
		//    },
		//    inputAttr: {
		//        style: "width: 100%; text-align:right;",
		//    },
		//});

        //$("#txtDocumento_Neto").dxNumberBox(
		//{
		//    readOnly: true,
		//    value: data.IntNeto,
		//    format: {
		//        type: "fixedPoint",
		//        precision: ptro_gen_valor_decimales
		//    },
		//    inputAttr: {
		//        style: "width: 100%; text-align:right;",
		//    },
		//});

        $("#PuntoDeVenta_Valor").dxNumberBox(
		{
		    readOnly: true,
		    value: data.IntValor,
		    format: {
		        type: "fixedPoint",
		        precision: ptro_gen_valor_decimales
		    },
		    inputAttr: {
		        style: "width: 100%; text-align:right;",
		    },
		});

        $("#PuntoDeVenta_totales_Descuento").dxNumberBox({
            readOnly: true,
            value: data.IntDDescuento,
            format: {
                type: "fixedPoint",
                precision: ptro_gen_valor_decimales
            },
            inputAttr: {
                style: "width: 100%; text-align:right;",
            },
        });

        $("#PuntoDeVenta_SubTotal").dxNumberBox({
            readOnly: true,
            value: data.IntSubtotal,
            format: {
                type: "fixedPoint",
                precision: ptro_gen_valor_decimales
            },
            inputAttr: {
                style: "width: 100%; text-align:right;",
            },
        });

        $("#PuntoDeVenta_Iva").dxNumberBox({
            readOnly: true,
            value: data.IntIva,
            format: {
                type: "fixedPoint",
                precision: ptro_gen_valor_decimales
            },
            inputAttr: {
                style: "width: 100%; text-align:right;",
            },
        });

        $("#PuntoDeVenta_ImpCon").dxNumberBox({
            readOnly: true,
            value: data.IntVrImpuesto1,
            format: {
                type: "fixedPoint",
                precision: ptro_gen_valor_decimales
            },
            inputAttr: {
                style: "width: 100%; text-align:right;",
            },
        });

        $("#PuntoDeVenta_Total").dxNumberBox({
            readOnly: true,
            value: data.IntTotal,
            format: {
                type: "fixedPoint",
                precision: ptro_gen_valor_decimales
            },
            inputAttr: {
                style: "width: 100%; text-align: right; font-weight: bold;",
            },
        });

        ValidaTopeUVT(data.IntSubtotal);
    }

    //LLenar Encabezado = Cargar documento
    function LlenarEncabezado_Documento(data) {

        console.log(data)
        // Imprimir en lote: Inhabilitado temporalmente porque no se ha terminado la funcionalidad
        //// Anexos
        //// Validar si transacción maneja Anexos
        //if (data['IntTransaccion'] != '' && configuracion_transaccion_documento.transaccion_maneja_anexo == true) {
        //	// Habilitar pestaña Anexos
        //	$('#tabs_documento_Anexos').css("display", "block");
        //	//$('#tabs_documento_Anexos').attr('style', 'display: block;');

        //	// Desactivar tab Anexos
        //	$("#tabs_documento_Anexos").removeClass("active");
        //	$("#tabs_documento_content_Anexos").removeClass("active");

        //	// Cargar anexos
        //	if (data['IntDocumento'] != '') {
        //		ConsultarAnexos(data['IntTransaccion'], data['IntDocumento']);
        //	}
        //} else {
        //	// Deshabilitar pestaña Anexos
        //	$('#tabs_documento_Anexos').css("display", "none");

        //	//// Limpiar dataGrid Anexos
        //	//var gridAnexos = $('#gridAnexos').dxDataGrid('instance');
        //	//gridAnexos.option('dataSource', null);
        //	//gridAnexos.refresh();
        //}
        // Imprimir en lote: Inhabilitado temporalmente porque no se ha terminado la funcionalidad

        try {
            if (data.mensaje_contable != "" && data.mensaje_contable != undefined) {
                LoadSwalBasic('error', 'Proceso', data.mensaje_contable, 'btn btn-danger', 'Aceptar');
            }
        } catch (e) {
            //Se coloca esta validación ya que no siempre llega esta propiedad
        }

        $("#PuntoDeVenta_BtnImprimirDocumento").dxButton({ visible: data.Permiso.Imprimir });

        $("#PuntoDeVenta_BtnEliminarDocumento").dxButton({ visible: true });

        //// Validar estado opción Impresión en Lote para de-habilitar botón en consecuencia
        //$("#BtnImprimirDocumentoLote").dxButton({
        //	visible: configuracion_transaccion_documento.permite_impresion_lote
        //});

        url_pdf = data.facturae.StrRutaPDF;
        url_xml = data.facturae.StrRutaXML;
        //url_auditoria = data.facturae.StrUrlAuditoria;

        if (configuracion_transaccion_documento.tipo_documento != 0) {
            if (data.facturae.IntEstado == 0) {
                $("#PuntoDeVenta_BtnDian").dxDropDownButton({
                    items: opciones_btndian2,
                    visible: true
                });
            } else {
                $("#PuntoDeVenta_BtnDian").dxDropDownButton({
                    items: opciones_btndian,
                    visible: true
                });
            }
        }


        if (configuracion_transaccion_documento.punto_venta == true) {
            $("#PuntoDeVenta_BtnPago").dxButton({
                visible: true,
                disabled: !data.habilitar_documento
            });
        }

        if (configuracion_transaccion_documento.permite_ajuste == true) {
            $("#PuntoDeVenta_BtnAjuste").dxButton({
                visible: true,
                disabled: !data.habilitar_documento
            });
        }

        txt_hgi_Documento_idSeguridad = data.IdSeguridad;
        $('#PuntoDeVenta_Tercero').dxLookup({ disabled: true });
        Set_PuntoDeVenta_Tercero(data.StrTercero);

        $("#txtDocumento_Referencia").dxNumberBox({ value: data.IntDocRef });
        if (configuracion_transaccion_documento.documento_referencia) {
            $("#txtDocumento_Referencia").dxNumberBox({ disabled: !data.habilitar_documento });
        }
        //mostrar_documento_referencia(!data.habilitar_documento);

        $("#PuntoDeVenta_txtDocumento_Fecha").dxDateBox({
            type: "date",
            displayFormat: "yyyy-MM-dd",
            value: new Date(data.DatFecha).toDateString(),
            disabled: !data.habilitar_documento
        });

        Set_Documento_transaccion_ref(data.IntTranAux);

        $("#PuntoDeVenta_Fecha_Vence").dxDateBox({
            type: "date",
            displayFormat: "yyyy-MM-dd",
            value: data.DatVencimiento,
            disabled: !data.habilitar_documento
        });

        $("#txtDocumento_Plazo").dxNumberBox({ value: (data.StrPlazo == null) ? "0" : data.StrPlazo, disabled: !data.habilitar_documento });

        $("#PuntoDeVenta_Descuento").dxNumberBox({ value: data.IntPorDescuento, disabled: !data.habilitar_documento });

        $("#lbl_documento_estado_Dian").text(data.facturae.descripcion_estado);

        if (data.StrMoneda != "") {
            Set_Documento_Moneda(data.StrMoneda);
        }

        if (data.IntConceptoNotasDian > 0) {
            Set_Documento_NotasDIAN(data.IntConceptoNotasDian);
            setTimeout(function () {
                Set_Documento_NotasDIAN(data.IntConceptoNotasDian);
            }, 1000);
        }

        $("#txtDocumento_Referencia1").dxTextBox({
            value: (data.StrReferencia1 == null || data.StrReferencia1 == "") ? "" : data.StrReferencia1,
        });

        $("#PuntoDeVenta_Cartera").dxCheckBox({ value: data.IntCartera });

        if (data.StrFormaDePagoDian > 0) {
            Set_PuntoDeVenta_FormasPagoDIAN(data.StrFormaDePagoDian);
        }

        try {
            Set_Documento_CboDocumentoClase(data.StrClase);
        } catch (e) { }

        try {
            Set_Documento_Cpto_Doc_Adicional(data.StrConceptoDocAdicional);
        } catch (e) { }

        try {
            Set_PuntoDeVenta_Bodega(data.IntBodega);
        } catch (e) { }

        try {
            Set_PuntoDeVenta_Bodega_D(data.IntBodegaDes);
        } catch (e) { }

        try {
            Set_Documento_Sucursal(data.StrSucursal);
        } catch (e) { }

        try {
            Set_Documento_Ccosto(data.StrCCosto);
        } catch (e) { }

        try {
            Set_Documento_SubCcosto(data.StrSubCCosto);
        } catch (e) { }

        try {
            Set_PuntoDeVenta_Vendedor(data.StrDVendedor);
        } catch (e) { }

        try {
            Set_PuntoDeVenta_Parametro1Doc(data.StrParametroDoc);
        } catch (e) { }



        $("#txtDocumento_Fecha1").dxDateBox({
            type: "date",
            displayFormat: "yyyy-MM-dd",
            value: (data.DatFecha1 == "1900-01-01T00:00:00") ? "" : data.DatFecha1,
            disabled: !data.habilitar_documento
        });

        $("#txtDocumento_Fecha2").dxDateBox({
            type: "date",
            displayFormat: "yyyy-MM-dd",
            value: (data.DatFecha2 == "1900-01-01T00:00:00") ? "" : data.DatFecha2,
            disabled: !data.habilitar_documento
        });

        $("#txtDocumento_Fecha3").dxDateBox({
            type: "date",
            displayFormat: "yyyy-MM-dd",
            value: (data.DatFecha3 == "1900-01-01T00:00:00") ? "" : data.DatFecha3,
            disabled: !data.habilitar_documento
        });

        $("#txtDocumento_Fecha4").dxDateBox({
            type: "date",
            displayFormat: "yyyy-MM-dd",
            value: (data.DatFecha4 == "1900-01-01T00:00:00") ? "" : data.DatFecha4,
            disabled: !data.habilitar_documento
        });

        //**********************Totales
        $("#PuntoDeVenta_Observaciones").dxTextArea({ value: data.StrObservaciones });

        $("#PuntoDeVenta_Totales_Manuales").dxRadioGroup({ value: datos_totales_manuales[SeleccionarItem(datos_totales_manuales, data.IntTotalesManual)].Codigo });

        //$("#txtDocumento_RteFte").dxNumberBox(
		//{
		//    readOnly: true,
		//    value: data.IntRetFte,
		//    format: {
		//        type: "fixedPoint",
		//        precision: ptro_gen_valor_decimales
		//    },
		//    inputAttr: {
		//        style: "width: 100%; text-align:right;",
		//    },
		//});

        //$("#txtDocumento_RetIva").dxNumberBox(
		//{
		//    readOnly: true,
		//    value: data.IntRetIva,
		//    format: {
		//        type: "fixedPoint",
		//        precision: ptro_gen_valor_decimales
		//    },
		//    inputAttr: {
		//        style: "width: 100%; text-align:right;",
		//    },
		//});

        //$("#txtDocumento_AutReteF").dxNumberBox(
		//{
		//    readOnly: true,
		//    value: data.IntRetCree,
		//    format: {
		//        type: "fixedPoint",
		//        precision: ptro_gen_valor_decimales
		//    },
		//    inputAttr: {
		//        style: "width: 100%; text-align:right;",
		//    },
		//});

        //$("#txtDocumento_RetIca").dxNumberBox(
		//{
		//    readOnly: true,
		//    value: data.IntRetIca,
		//    format: {
		//        type: "fixedPoint",
		//        precision: ptro_gen_valor_decimales
		//    },
		//    inputAttr: {
		//        style: "width: 100%; text-align:right;",
		//    },
		//});

        //$("#txtDocumento_Neto").dxNumberBox(
		//{
		//    readOnly: true,
		//    value: data.IntNeto,
		//    format: {
		//        type: "fixedPoint",
		//        precision: ptro_gen_valor_decimales
		//    },
		//    inputAttr: {
		//        style: "width: 100%; text-align:right;",
		//    },
		//});

        $("#PuntoDeVenta_Valor").dxNumberBox(
		{
		    readOnly: true,
		    value: data.IntValor,
		    format: {
		        type: "fixedPoint",
		        precision: ptro_gen_valor_decimales
		    },
		    inputAttr: {
		        style: "width: 100%; text-align:right;",
		    },
		});

        $("#PuntoDeVenta_totales_Descuento").dxNumberBox(
		{
		    readOnly: true,
		    value: data.IntDDescuento,
		    format: {
		        type: "fixedPoint",
		        precision: ptro_gen_valor_decimales
		    },
		    inputAttr: {
		        style: "width: 100%; text-align:right;",
		    },
		});

        $("#PuntoDeVenta_SubTotal").dxNumberBox(
		{
		    readOnly: true,
		    value: data.IntSubtotal,
		    format: {
		        type: "fixedPoint",
		        precision: ptro_gen_valor_decimales
		    },
		    inputAttr: {
		        style: "width: 100%; text-align:right;",
		    },
		});

        $("#PuntoDeVenta_Iva").dxNumberBox(
		{
		    readOnly: true,
		    value: data.IntIva,
		    format: {
		        type: "fixedPoint",
		        precision: ptro_gen_valor_decimales
		    },
		    inputAttr: {
		        style: "width: 100%; text-align:right;",
		    },
		});

        $("#PuntoDeVenta_ImpCon").dxNumberBox(
		{
		    readOnly: true,
		    value: data.IntVrImpuesto1,
		    format: {
		        type: "fixedPoint",
		        precision: ptro_gen_valor_decimales
		    },
		    inputAttr: {
		        style: "width: 100%; text-align:right;",
		    },
		});

        $("#PuntoDeVenta_Total").dxNumberBox(
		{
		    readOnly: true,
		    value: data.IntTotal,
		    format: {
		        type: "fixedPoint",
		        precision: ptro_gen_valor_decimales
		    },
		    inputAttr: {
		        style: "width: 100%; text-align: right; font-weight: bold;",
		    },
		});
        //**********************Totales
        $("#PuntoDeVenta_BtnGuardarDocumento").dxButton({
            disabled: !data.habilitar_documento
        });

        $("#PuntoDeVenta_BtnEliminarDocumento").dxButton({
            disabled: !data.habilitar_documento
        });

        if (configuracion_transaccion_documento.tipo_documento > 0) {
            $("#PuntoDeVenta_BtnDian").dxButton({
                disabled: !data.habilitar_btndian
            });
        }

        // Para que cargue el valor del campo al cargar el documento
        // Clase
        configuracion_transaccion_documento.StrClase = data.StrClase;
        // Cartera
        configuracion_transaccion_documento.IntCartera = data.IntCartera;
        // Observaciones
        configuracion_transaccion_documento.observaciones = data.StrObservaciones;
        // Transacción auxiliar
        configuracion_transaccion_documento.IntTranAux = data.IntTranAux;
        // Forma de pago
        configuracion_transaccion_documento.StrFormaDePagoDian = data.StrFormaDePagoDian;
        // Concepto documento adicional
        configuracion_transaccion_documento.StrConceptoDocAdicional = data.StrConceptoDocAdicional;

        // Configura campos encabezado según configuración de la transacción
        ConfiguraDocumentoTransaccion(configuracion_transaccion_documento);

        //Bloquear todos los combo tabla si el documento esta deshabilitado
        if (!data.habilitar_documento) {
            // Bloquear campos pestaña General
            $('#PuntoDeVenta_Tercero').dxLookup({ disabled: true });
            $("#PuntoDeVenta_Vendedor").dxLookup({ disabled: true });
            $("#PuntoDeVenta_Bodega").dxLookup({ disabled: true });
            $("#PuntoDeVenta_Bodega_D").dxLookup({ disabled: true });
            $("#PuntoDeVenta_Cartera").dxCheckBox({ disabled: true, tabIndex: -1 });
            $("#Documento_Pedido").dxLookup({ disabled: true });
            $("#Documento_transaccion_ref").dxLookup({ disabled: true });
            $("#txtDocumento_Referencia").dxNumberBox({ disabled: true });
            $("#Documento_CboDocumentoClase").dxLookup({ disabled: true });
            $("#PuntoDeVenta_txtDocumento_Fecha").dxDateBox({ disabled: true });
            $("#PuntoDeVenta_Fecha_Vence").dxDateBox({ disabled: true });
            $("#txtDocumento_Plazo").dxNumberBox({ disabled: true });
            $("#PuntoDeVenta_Descuento").dxNumberBox({ disabled: true });
            $("#PuntoDeVenta_FormasPagoDIAN").dxLookup({ disabled: true });

            // Bloquear campos pestaña Ubicación
            //$("#Documento_Sucursal").dxLookup({ disabled: true });
            //$("#Documento_Ccosto").dxLookup({ disabled: true });
            //$("#Documento_SubCcosto").dxLookup({ disabled: true });
            //$("#Documento_NotasDIAN").dxLookup({ disabled: true });
            //$("#txtDocumento_Referencia1").dxTextBox({ disabled: true });
            //$("#Documento_Moneda").dxLookup({ disabled: true });
            //$("#Documento_Cpto_Doc_Adicional").dxLookup({ disabled: true });
            //$("#txtDocumento_Fecha1").dxDateBox({ disabled: true });
            //$("#txtDocumento_Fecha2").dxDateBox({ disabled: true });
            //$("#txtDocumento_Fecha3").dxDateBox({ disabled: true });
            //$("#txtDocumento_Fecha4").dxDateBox({ disabled: true });

            //setTimeout(function (e) {
                //    $('#PuntoDeVenta_Tercero').dxLookup({ disabled: true });
                //    $("#PuntoDeVenta_Vendedor").dxLookup({ disabled: true });

                //	Bloquear_PuntoDeVenta_Bodega();
                //	Bloquear_PuntoDeVenta_Bodega_D();
                //	$("#PuntoDeVenta_Cartera").dxCheckBox({ disabled: true, tabIndex: -1 });
                //	Bloquear_Documento_Pedido();
                //	Bloquear_Documento_transaccion_ref();
                //  $("#txtDocumento_Referencia").dxNumberBox({ disabled: true });
                //	Bloquear_Documento_CboDocumentoClase();
                //  $("#PuntoDeVenta_txtDocumento_Fecha").dxDateBox({ disabled: true });

                //	Bloquear_Documento_NotasDIAN();
                //$("#PuntoDeVenta_FormasPagoDIAN").dxLookup({ disabled: true });
                //	Bloquear_Documento_Cpto_Doc_Adicional();
                //	Bloquear_Documento_Sucursal();
                //	Bloquear_Documento_Ccosto();
                //	Bloquear_Documento_SubCcosto();
                //	$("#txtDocumento_Referencia").dxNumberBox({ disabled: true });
                //	$("#txtDocumento_Referencia1").dxTextBox({ disabled: true });
            //}, 1000);
        } else {
            // Desbloquear campos pestaña General
            $("#PuntoDeVenta_Vendedor").dxLookup({ disabled: false });
            $("#PuntoDeVenta_Bodega").dxLookup({ disabled: false });
            $("#PuntoDeVenta_Bodega_D").dxLookup({ disabled: false });
            $("#Documento_Pedido").dxLookup({ disabled: false });
            $("#Documento_transaccion_ref").dxLookup({ disabled: false });
            $("#txtDocumento_Referencia").dxNumberBox({ disabled: false });
            $("#Documento_CboDocumentoClase").dxLookup({ disabled: false });
            $("#PuntoDeVenta_txtDocumento_Fecha").dxDateBox({ disabled: false });
            $("#PuntoDeVenta_Fecha_Vence").dxDateBox({ disabled: false });
            $("#txtDocumento_Plazo").dxNumberBox({ disabled: false });
            $("#PuntoDeVenta_Descuento").dxNumberBox({ disabled: false });
            $("#PuntoDeVenta_FormasPagoDIAN").dxLookup({ disabled: false });

            // Desbloquear campos pestaña Ubicación
            //$("#Documento_Sucursal").dxLookup({ disabled: false });
            //$("#Documento_Ccosto").dxLookup({ disabled: false });
            //$("#Documento_SubCcosto").dxLookup({ disabled: false });
            //$("#Documento_NotasDIAN").dxLookup({ disabled: false });
            //$("#txtDocumento_Referencia1").dxTextBox({ disabled: false });
            //$("#Documento_Moneda").dxLookup({ disabled: false });
            //$("#Documento_Cpto_Doc_Adicional").dxLookup({ disabled: false });
            //$("#txtDocumento_Fecha1").dxDateBox({ disabled: false });
            //$("#txtDocumento_Fecha2").dxDateBox({ disabled: false });
            //$("#txtDocumento_Fecha3").dxDateBox({ disabled: false });
            //$("#txtDocumento_Fecha4").dxDateBox({ disabled: false });

            //Se deben validar si realmente se deben habilitar estos campos según la configuración de la transacción                        
            if (configuracion_transaccion_documento.codigo_transaccion_aux) {
                Desbloquear_Documento_transaccion_ref();
            }

            if (configuracion_transaccion_documento.notas_dian) {
                Desbloquear_Documento_NotasDIAN();
            }

            if (configuracion_transaccion_documento.concepto_adicional) {
                Desbloquear_Documento_Cpto_Doc_Adicional();
            }

            if (configuracion_transaccion_documento.encabezado_maneja_Vendedor && configuracion_transaccion_documento.encabezado_maneja_VendedorUsuario == false) {
                Desbloquear_PuntoDeVenta_Vendedor();
            }

            if (configuracion_transaccion_documento.encabezado_maneja_bodega) {
                Desbloquear_PuntoDeVenta_Bodega();
            }

            if (configuracion_transaccion_documento.parametro1) {
                Desbloquear_PuntoDeVenta_Parametro1Doc();
            }

            if (configuracion_transaccion_documento.encabezado_maneja_bodega_d) {
                Desbloquear_PuntoDeVenta_Bodega_D();
            }

            if (configuracion_transaccion_documento.encabezado_maneja_pedido) {
                Desbloquear_Documento_Pedido();
            }

            if (configuracion_transaccion_documento.formas_pago) {
                setTimeout(function (e) { Desbloquear_PuntoDeVenta_FormasPagoDIAN(); }, 1000);
            }
        }

        // Mostrar botón Descargar pedido
        try {
            if (configuracion_transaccion_documento.encabezado_maneja_pedido) {
                if (data.IntPedido != "") {
                    Set_Documento_Pedido(data.IntPedido);
                    txt_hgi_Documento_Pedido = data.IntPedido.toString();

                    setTimeout(function () {
                        //$('#Documento_Pedido > div.dx-lookup-field-wrapper > div.dx-lookup-field').text(data.IntPedido.toString());
                        mostrar_btn_cargar_pedido();
                    }, 1000);

                    setTimeout(function () {
                        //	$('#Documento_Pedido > div.dx-lookup-field-wrapper > div.dx-lookup-field').text(data.IntPedido.toString());
                        mostrar_btn_cargar_pedido();
                    }, 2000);
                }
            }
        } catch (e) { }

        // Función para mostrar botón Cargar pedido
        function mostrar_btn_cargar_pedido() {
            const dxLookup_Documento_Pedido = $("#Documento_Pedido").dxLookup({
                fieldTemplate(data) {
                    if (data != null) {
                        return getTemplateMarkup(data, 'custom-field');
                    }
                },
            }).dxLookup("instance");

            function getTemplateMarkup(data, containerClass) {
                let numero_pedido = data.Descripcion;

                // Obtener número pedido
                if (numero_pedido == undefined) {
                    numero_pedido = data.IntPedido;
                }

                return `<div class='${containerClass}'><div id='Documento_Descargar_Pedido' style='float: right; width: 28px; height: 20px;z-index: 99;position: relative;'></div><div>${numero_pedido}</div></div>`;
            }

            // Botón Descargar pedido
            $("#Documento_Descargar_Pedido").dxButton({
                icon: "download",
                type: "success",
                visible: true,
                onClick: function (e) {
                    // Deshabilitar lista Pedidos
                    $("#Documento_Pedido").dxLookup({ disabled: true });

                    //LoadSwalConfirm('warning', 'Cargar Pedido', '¿Desea cargar el pedido ' + txt_hgi_Documento_Pedido + '?', 'btn btn-success', 'Aceptar', 'btn btn-danger', 'Cancelar', $rootScope.CargarPedido);

                    // Mostrar modal Cargar pedido
                    swal.fire({
                        type: 'warning',
                        title: 'Cargar Pedido',
                        html: '¿Desea cargar el pedido ' + txt_hgi_Documento_Pedido + '?',
                        buttonsStyling: false,
                        confirmButtonClass: 'btn btn-success',
                        confirmButtonText: 'Aceptar',
                        cancelButtonClass: 'btn btn-danger',
                        cancelButtonText: 'Cancelar',
                        showCancelButton: true,
                    }).then(function (result) {
                        // Habilitar lista Pedidos
                        $("#Documento_Pedido").dxLookup({ disabled: false });

                        // Cargar pedido
                        if (result.value) {
                            $rootScope.CargarPedido();
                        }
                    });
                }
            });
        }
    }

    //Cargar Detalle del Pedido
    $rootScope.CargarPedido = function () {
        var transaccion_pedido = configuracion_transaccion_documento.encabezado_pedido_transaccion;
        var txt_hgi_PuntoDeVenta_Documento = $('#txtPuntoDeVenta_Documento').val();
        SrvDocumentos.CargarPedido(transaccion_pedido, txt_hgi_Documento_Pedido, txt_hgi_PuntoDeVenta_Bodega, "119", txt_hgi_PuntoDeVenta_Transaccion, txt_hgi_PuntoDeVenta_Documento, txt_hgi_PuntoDeVenta_Tercero).then(function (data) {
            //Guardamos el documento para recalcularlo
            GuardarEncabezado();
        });
    }

    //Cargar Encabezado del Pedido
    $rootScope.CargarEncabezadoPedido = function () {
        var transaccion_pedido = txt_hgi_PuntoDeVenta_Transaccion_Pedido;
        var documento_pedido = $('#Documento_Inicial_Pedido').dxNumberBox("instance").option().value;
        var txt_hgi_PuntoDeVenta_Documento = $('#txtPuntoDeVenta_Documento').val();
        if (txt_hgi_PuntoDeVenta_Documento == undefined || txt_hgi_PuntoDeVenta_Documento == "") {
            txt_hgi_PuntoDeVenta_Documento = 0;
        }
        SrvDocumentos.CargarEncabezadoPedido(transaccion_pedido, documento_pedido, txt_hgi_PuntoDeVenta_Bodega, "119", txt_hgi_PuntoDeVenta_Transaccion, txt_hgi_PuntoDeVenta_Documento, "0").then(function (data) {
            try {
                if (data.mensaje_contable != "" && data.mensaje_contable != undefined) {
                    LoadSwalBasic('error', 'Proceso', data.mensaje_contable, 'btn btn-danger', 'Aceptar');
                } else {
                    DevExpress.ui.notify("Pedido cargado con exito", 'success', 3000);
                }
            } catch (e) {
                //Se coloca esta validación ya que no siempre llega esta propiedad
            }

            $("#txtPuntoDeVenta_Documento").val(data.IntDocumento);
            $("#txtPuntoDeVenta_DocumentoNew").dxNumberBox({ value: data.IntDocumento });

            txt_hgi_PuntoDeVenta_Documento = data.IntDocumento;
            PuntoDeVenta_ConsultarDocumento(data.IntDocumento);
            //GuardarEncabezado();
        });
    }

    //Cargar Encabezado del Pedido
    $rootScope.PuntoDeVenta_CargarDocumentoF8 = function () {
        var PuntoDeVenta_ModalCargarDocumento_Documento = $('#PuntoDeVenta_ModalCargarDocumento_Documento').dxNumberBox("instance").option().value;
        var transaccion_carga = $('#PuntoDeVenta_ModalCargarDocumento_Transaccion').dxLookup("instance").option().value;
        SrvDocumentos.CargarDocumentoF8(txt_hgi_PuntoDeVenta_Transaccion, txt_hgi_PuntoDeVenta_Documento + 1, transaccion_carga, PuntoDeVenta_ModalCargarDocumento_Documento).then(function (data) {
            try {
                if (data.mensaje_contable != "" && data.mensaje_contable != undefined) {
                    LoadSwalBasic('error', 'Proceso', data.mensaje_contable, 'btn btn-danger', 'Aceptar');
                } else {
                    DevExpress.ui.notify("Documento cargado con exito", 'success', 3000);
                }
            } catch (e) {
                //Se coloca esta validación ya que no siempre llega esta propiedad
            }

            $("#txtPuntoDeVenta_Documento").val(data.IntDocumento);
            $("#txtPuntoDeVenta_DocumentoNew").dxNumberBox({ value: data.IntDocumento });

            txt_hgi_PuntoDeVenta_Documento = data.IntDocumento;
            PuntoDeVenta_ConsultarDocumento(data.IntDocumento);
            //GuardarEncabezado();
        });
    }

    // Consultar anexos
    /*
    function ConsultarAnexos(idTransaccion, numeroDocumento) {
        function logEvent(eventName) {
            //const logList = $('#events ul');
            //const newItem = $('<li>', { text: eventName });


            //logList.prepend(newItem);
        }

        var gridAnexos = $('#gridAnexos').dxDataGrid({
            key: 'IdSeguridad',
            disabled: false,
            dataSource: DevExpress.data.AspNet.createStore({
                key: 'IdSeguridad',
                loadUrl: sessionStorage.getItem("RutaServicios") + 'Api/DocumentosAnexos/Consultar?transaccion=' + idTransaccion + '&documento=' + numeroDocumento + '',
                insertUrl: sessionStorage.getItem("RutaServicios") + 'api/DocumentosAnexos/Insertar',
                //uploadUrl: sessionStorage.getItem("RutaServicios") + "/api/DocumentosAnexos/SubirAnexo?transaccion=" + idTransaccion + "&documento=" + numeroDocumento + "&descripcion=" + 1,
                updateUrl: sessionStorage.getItem("RutaServicios") + 'api/DocumentosAnexos/Actualizar',
                deleteUrl: sessionStorage.getItem("RutaServicios") + 'api/DocumentosAnexos/Eliminar',
                onBeforeSend(method, ajaxOptions) {
                    ajaxOptions.headers = { 'Authorization': 'Bearer ' + sessionStorage.getItem("Token") }
                },
                //onLoadError: function (error) {
                //    // A function that is executed when data loading fails.
                //    console.log(error.message);
                //},
                //onLoadingChanged: function (isLoading) {
                //    // A function that is executed when the data loading status changes.
                //    console.log(isLoading);
                //},
                //postProcess: function (data) {
                //    // Your code goes here
                //    console.log(data);
                //},
                //onChanged: function () {
                //    // A function that is executed after data is loaded.
                //    console.log("Cargado");
                //},
            }),
            //dataSource: datos,
            //height: 725,
            rowAlternationEnabled: true,
            showRowLines: true,
            showColumnLines: true,
            showBorders: true,
            //focusedRowEnabled: true,
            noDataText: "No se encontraron archivos anexos a la transacción.",
            onDataErrorOccurred: function (e) {
                // A function that is executed after data is loaded.
                console.log(e);
            },
            filterRow: {
                visible: true,
                applyFilter: "auto"
            },
            headerFilter: {
                visible: true
            },
            paging: {
                pageSize: 10
            },
            pager: {
                showPageSizeSelector: true,
                allowedPageSizes: [10, 15, 20],
                showInfo: true
            },
            editing: {
                refreshMode: 'reshape',
                mode: 'popup',
                //mode: 'row',
                allowAdding: true,
                allowUpdating: true,
                allowDeleting: true,
                popup: {
                    title: 'Detalles del archivo anexo',
                    showTitle: true,
                    width: 750,
                    height: 300,
                },
                useIcons: true,
                texts: {
                    addRow: "Agregar anexo",
                    cancelAllChanges: "Descartar",
                    cancelRowChanges: "Cancelar",
                    confirmDeleteTitle: 'ADVERTENCIA',
                    confirmDeleteMessage: "Está a punto de eliminar este anexo y esta acción no se puede deshacer. <br></br>¿Está seguro de eliminarlo?",
                    deleteRow: "Eliminar anexo",
                    editRow: "Editar anexo",
                    //saveAllChanges: "Guardar cambios",
                    //saveRowChanges: "Guardar",
                    //undeleteRow: "Recuperar",
                    validationCancelChanges: "Cancelar cambios"
                },
                form: {
                    labelLocation: 'top',
                    elementAttr: {
                        id: "formAnexosId",
                        //class: "class-name"
                    },
                    items: [{
                        itemType: 'group',
                        colCount: 2,
                        colSpan: 2,
                        items: [
                            {
                                dataField: 'IdSeguridad',
                                caption: 'ID de seguridad',
                                dataType: 'string',
                                visible: false,
                            },
                            {
                                dataField: 'IntTransaccion',
                                caption: 'Transacción',
                                visible: true,
                                disable: true,
                                placeholder: 'ID de la transacción',
                                dataType: 'number',
                                validationRules: [{ type: 'required' }],
                            },
                            {
                                dataField: 'IntDocumento',
                                caption: 'Documento',
                                visible: true,
                                disable: true,
                                placeholder: 'ID del documento',
                                dataType: 'number',
                                validationRules: [{ type: 'required' }],
                            },
                            {
                                dataField: 'StrDescripcion',
                                caption: 'Descripción',
                                validationRules: [{ type: 'required' }],
                            },
                            {
                                dataField: 'StrArchivo',
                                editorType: 'dxFileUploader',
                                disable: true,
                                validationRules: [{ type: 'required' }],
                                //editorOptions: {
                                //    selectButtonText: 'Seleccionar archivo',
                                //    labelText: 'o arrástrelo aquí',
                                //    multiple: false,
                                //    //accept: '*',
                                //    allowedFileExtensions: ['.docx', '.jpg', '.png', '.jpeg', '.pdf'], // Specifies the allowed upload file extensions.
                                //    value: [],
                                //    maxFileSize: 2000000,
                                //    uploadMode: 'instantly',
                                //    //uploadMode: 'useForm',
                                //    //uploadUrl: sessionStorage.getItem("RutaServicios") + "/api/DocumentosAnexos/SubirAnexo?transaccion=" + idTransaccion + "&documento=" + numeroDocumento + "&descripcion=" + StrDescripcion,
                                //    uploadUrl: sessionStorage.getItem("RutaServicios") + "/api/DocumentosAnexos/SubirAnexo?transaccion=" + idTransaccion + "&documento=" + numeroDocumento + "&descripcion=" + 1,
                                //    uploadedMessage: "Archivo cargado",
                                //    uploadHeaders: { 'Authorization': 'Bearer ' + sessionStorage.getItem("Token") },
                                //    onUploaded(e) {

                                //        ConsultarAnexos();
                                //        console.log(e);

                                //        //const files = e.value;
                                //        //if (files.length > 0) {
                                //        //    //$('#selected-files .selected-item').remove();
                                //        //    $.each(files, (i, file) => {
                                //        //        const $selectedItem = $('<div />').addClass('selected-item');
                                //        //        $selectedItem.append(
                                //        //          $('<span />').html(`Name: ${file.name}<br/>`),
                                //        //          $('<span />').html(`Size ${file.size} bytes<br/>`),
                                //        //          $('<span />').html(`Type ${file.type}<br/>`),
                                //        //          $('<span />').html(`Last Modified Date: ${file.lastModifiedDate}`),
                                //        //        );
                                //        //        $selectedItem.appendTo($('#selected-files'));
                                //        //    });
                                //        //    $('#selected-files').show();
                                //        //} else { $('#selected-files').hide(); }
                                //    },
                                //},
                            },
                            {
                                dataField: 'StrNombreArchivo',
                                caption: 'Nombre archivo',
                                visible: true,
                                //disable: true,
                                placeholder: 'Nombre del archivo anexo',
                                dataType: 'string',
                                validationRules: [{ type: 'required' }],
                            },
                            {
                                dataField: 'StrTipoArchivo',
                                caption: 'Tipo archivo',
                                visible: true,
                                disable: true,
                                placeholder: 'Tipo de archivo anexo',
                                dataType: 'string',
                                validationRules: [{ type: 'required' }],
                            },
                        ],
                    }],
                },
            },
            columns: [
                {
                    dataField: 'IdSeguridad',
                    caption: 'ID de seguridad',
                    dataType: 'string',
                    visible: false,
                },
                {
                    caption: 'ID',
                    dataType: 'number',
                    width: 40,
                    alignment: 'center',
                    //width: "3%",
                    visible: true,
                    //allowFiltering: false,
                    //allowSorting: false,
                    cellTemplate: function (container, options) {
                        idAnexo = (options.row.rowIndex + 1);
                        //console.log(options.row.rowIndex);
                        $('<div style=\"width: "100%"\">')
                            .append($('<label class="ng-pristine ng-untouched ng-valid ng-empty"  style=\"width: 100%;" >' + idAnexo + '</label>'))
                            .appendTo(container);
                    },
                },
                {
                    dataField: 'IntTransaccion',
                    caption: 'Transacción',
                    visible: false,
                    editCellTemplate: function (rowData, cellInfo) {
                        return $("<div id='IntTransaccion'>").dxTextBox({
                            readOnly: true,
                            visible: true,
                            value: idTransaccion,
                            //disable: true,
                            onContentReady: function (e) {
                                cellInfo.setValue(txt_hgi_PuntoDeVenta_Transaccion);
                            },
                        });
                    }
                },
                {
                    dataField: 'IntDocumento',
                    caption: 'Documento',
                    visible: false,
                    editCellTemplate: function (rowData, cellInfo) {
                        return $("<div id='IntDocumento'>").dxNumberBox({
                            readOnly: true,
                            visible: true,
                            value: numeroDocumento,
                            //disable: true,
                            onContentReady: function (e) {
                                cellInfo.setValue(txt_hgi_PuntoDeVenta_Documento);
                            },
                        });
                    }
                },
                {
                    dataField: 'StrDescripcion',
                    caption: 'Descripción',
                    editCellTemplate: function (rowData, cellInfo) {
                        return $("<div id='StrDescripcion'>").dxTextBox({
                            //disabled: cellInfo.item.disabled,
                            value: cellInfo.value,
                            placeholder: 'Ingresar descripción del archivo anexo',
                            onValueChanged: function (e) {
                                cellInfo.setValue(e.value);
                            },
                            onKeyUp: function (e) {
                                // Validar si el campo Descripción está lleno
                                if ($("#StrDescripcion_input").val() != '' && $("#StrDescripcion_input").val() != undefined) {
                                    //console.log('Activar', $("#StrDescripcion_input").val());

                                    // Habilitar botón para cargar anexos
                                    $('#StrArchivo').dxFileUploader({
                                        disabled: false,
                                        validationRules: [{ type: 'required' }],
                                    });

                                } else {
                                    //console.log('Desactivar', $("#StrDescripcion_input").val());

                                    // Deshabilitar botón para cargar anexos
                                    $('#StrArchivo').dxFileUploader({
                                        disabled: true,
                                    });
                                }
                            },
                            inputAttr: {
                                id: 'StrDescripcion_input',
                            },
                        });
                    }
                },
                {
                    dataField: 'StrArchivo',
                    caption: 'Anexo',
                    //dataType: 'string',
                    cellTemplate(container, options) {
                        $('<div><a href="' + options.value + '" target="_blank" title="Haz clic para ver el archivo">' + options.data.nombre_archivo + '</a>')
                            //.append($('<a>', { href: options.value }))
                            .appendTo(container);
                    },
                    editCellTemplate: function (rowData, cellInfo) {
                        //console.log(cellInfo);
                        //console.log(cellInfo.row.data.nombre_archivo);
                        return $("<div id='StrArchivo'>").dxFileUploader({
                            //caption: '',
                            //OnUploadStarted("onUploadStarted")
                            //.OnUploadError("onUploadError")
                            //.OnProgress("onUploadProgress")

                            multiple: false,
                            accept: "[pdf]",
                            //accept: 'image/*',
                            accessKey: "StrArchivoAnexo",
                            allowedFileExtensions: ['.doc', '.jpg', '.png', '.jpeg', '.pdf'], // Specifies the allowed upload file extensions.
                            //allowedFileExtensions: ['.pdf'], // Specifies the allowed upload file extensions.
                            uploadMode: "form",
                            //uploadMode: 'instantly',
                            //uploadMode: 'useForm',
                            maxFileSize: 2000000,
                            selectButtonText: 'Seleccionar archivo',
                            labelText: 'o arrástrelo aquí',
                            //value: cellInfo.value,                                                      
                            //disabled: cellInfo.item.disabled,
                            disabled: true,
                            uploadedMessage: "Archivo cargado exitosamente.",
                            invalidFileExtensionMessage: "Tipo de archivo no permitido.",
                            invalidMaxFileSizeMessage: "El archivo supera el máximo peso permitido.",
                            validationRules: [{ type: 'required' }],
                            onValueChanged: function (e) {
                                var files = e.value;
                                //console.log(files);

                                var reader = new FileReader();
                                //console.log(reader);

                                reader.onloadend = function () {
                                    cellInfo.setValue(reader.result);
                                }

                                // Validar si cargaron archivo
                                if (files.length != 0) {
                                    //console.log("Nombre: " + files[0].name);

                                    // Asignar nombre archivo al campo
                                    $('#StrNombreArchivo').dxTextBox({
                                        value: files[0].name,
                                    });

                                    //console.log("Tipo: " + files[0].type);
                                    // Asignar tipo archivo al campo
                                    $('#StrTipoArchivo').dxTextBox({
                                        value: files[0].type,
                                    });

                                    //console.log("Peso: " + files[0].size);

                                    reader.readAsDataURL(files[0]);
                                } else {
                                    // Mostrar mensaje
                                    //console.log("Cargue un archivo anexo.");

                                    // Limpiar campo Nombre archivo
                                    $('#StrNombreArchivo').dxTextBox({
                                        value: '',
                                    });

                                    // Limpiar campo Tipo archivo
                                    $('#StrTipoArchivo').dxTextBox({
                                        value: '',
                                    });

                                    // 
                                }
                            },
                            onKeyUp: function (e) {
                                if ($("#StrArchivo_input").val() != '' && $("#StrArchivo_input").val() != undefined) {
                                    $('#StrArchivo').dxTextBox({
                                        disabled: false,
                                    });
                                }
                                //else {
                                //	//console.log('Desactivar', $("#StrArchivo_input").val());
                                //}
                            },
                            inputAttr: {
                                id: 'StrArchivo_input',
                            },
                            //onUploadStarted,
                        });
                    }
                },
                {
                    dataField: 'StrNombreArchivo',
                    caption: 'Nombre archivo',
                    visible: false,
                    editCellTemplate: function (rowData, cellInfo) {
                        return $("<div id='StrNombreArchivo'>").dxTextBox({
                            readOnly: true,
                            visible: true,
                            //value: idTransaccion,
                            //disable: true,
                            onValueChanged: function (e) {
                                cellInfo.setValue($('#StrNombreArchivo').dxTextBox('instance').option('value'));
                            },
                            //onContentReady: function (e) {
                            //    console.log("onContentReady...");
                            //    //cellInfo.setValue( $('#StrNombreArchivo').dxTextBox('instance').option('value') );
                            //},
                        });
                    }
                },
                {
                    dataField: 'StrTipoArchivo',
                    caption: 'Tipo archivo',
                    visible: false,
                    editCellTemplate: function (rowData, cellInfo) {
                        return $("<div id='StrTipoArchivo'>").dxTextBox({
                            readOnly: true,
                            visible: true,
                            //value: idTransaccion,
                            //disable: true,
                            onValueChanged: function (e) {
                                cellInfo.setValue($('#StrTipoArchivo').dxTextBox('instance').option('value'));
                            },
                        });
                    }
                },
            ],
            //onEditingStart() {
            //    logEvent('EditingStart');
            //},
            //onInitNewRow() {
            //    logEvent('InitNewRow');

            //    //LoadSwalConfirm('error', 'Eliminar', '¿Desea eliminar el registro ' + options.data.StrIdBarrio + '?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.EliminarBarrio, options.data.StrIdBarrio);
            //},
            //onRowInserting() {
            //    logEvent('RowInserting');
            //},
            onRowInserted() {
                //logEvent('RowInserted');

                // Mostrar aviso			    
                DevExpress.ui.notify("Anexo agregado correctamente.", 'success', 3000);
            },
            //onRowUpdating() {
            //    logEvent('RowUpdating');
            //},
            onRowUpdated() {
                //logEvent('RowUpdated');

                // Mostrar aviso			    
                DevExpress.ui.notify("Anexo actualizado correctamente.", 'success', 3000);
            },
            //onRowRemoving() {
            //    logEvent('RowRemoving');
            //},
            onRowRemoved() {
                //logEvent('RowRemoved');

                //DevExpress.ui.notify("Documento invalido", 'error', 6000);

                // Mostrar aviso			    
                DevExpress.ui.notify("Anexo eliminado correctamente.", 'success', 3000);
            },
            //onSaving() {
            //    logEvent('Saving');
            //},
            onSaved() {
                //logEvent('Saved');

                //ConsultarAnexos(idTransaccion, numeroDocumento);
                //console.log('Saved');
                //gridAnexos.refresh();
                $("#gridAnexos").dxDataGrid("instance").refresh();
                //console.log('DataGrid refresh');
            },
            //onEditCanceling() {
            //    logEvent('EditCanceling');
            //},
            //onEditCanceled() {
            //    logEvent('EditCanceled');
            //},
            showBorders: true,
        });

        //// Cargar contenido HTML formulario anexos
        //function onUploadStarted() {
        //    getPanelAnexo().innerHTML = '<div>AddContentAnexos</div>';
        //}

        //function addChunkInfo(segmentSize, loaded, total) {
        //    const result = document.createElement('DIV');

        //    result.appendChild(createSpan('Chunk size:'));
        //    result.appendChild(createSpan(getValueInKb(segmentSize), 'segment-size'));
        //    result.appendChild(createSpan(', Uploaded:'));
        //    result.appendChild(createSpan(getValueInKb(loaded), 'loaded-size'));
        //    result.appendChild(createSpan('/'));
        //    result.appendChild(createSpan(getValueInKb(total), 'total-size'));

        //    return result;
        //}
        //function getValueInKb(value) {
        //    return `${(value / 1024).toFixed(0)}kb`;
        //}
        //function createSpan(text, className) {
        //    const result = document.createElement('SPAN');
        //    if (className) { result.className = `${className} dx-theme-accent-as-text-color`; }
        //    result.innerText = text;
        //    return result;
        //}

        //function getPanelAnexo() {
        //    return document.querySelector('#formAnexosId .dx-fileuploader-content .dx-fileuploader-files-container');
        //}
    }
    */

    // Función para limpiar campos formulario 
    PuntoDeVenta_LimpiarDocumento = function () {
        //// Mostrar pestaña Ubicación
        //$("#tabs_documento_Ubicacion").show();

        //// Cambiar a la pestaña General
        //PuntoDeVenta_ActivarTabGeneral();

        // Ocultar botones
        $("#PuntoDeVenta_BtnGuardarDocumento").dxButton({ disabled: false });
        //$("#BtnImprimirDocumentoLote").dxButton({ visible: false }); // Imprimir en lote: Inhabilitado temporalmente porque no se ha terminado la funcionalidad
        $("#PuntoDeVenta_BtnImprimirDocumento").dxButton({ visible: false });
        $("#PuntoDeVenta_BtnEliminarDocumento").dxButton({ visible: false });
        $("#PuntoDeVenta_BtnDian").dxDropDownButton({ visible: false });
        $("#PuntoDeVenta_BtnPago").dxButton({ visible: false, disabled: true });
        $("#PuntoDeVenta_BtnAjuste").dxButton({ visible: false });

        // Cambiar nombre label parámetro1
        $("#PuntoDeVenta_Parametro1").dxLookup({ visivle: true, label: 'Parámetro 1' });

        // 
        $("#Documento_Descargar_Pedido").dxButton({
            icon: "download",
            type: "success",
            visible: false,
            onClick: function (e) {
                LoadSwalConfirm('warning', 'Cargar Pedido', '¿Desea cargar el pedido ' + txt_hgi_Documento_Pedido + '?', 'btn btn-success', 'Aceptar', 'btn btn-danger', 'Cancelar', $rootScope.CargarPedido);
            }
        });

        /**
         * Resetear valores campos formulario
         */
        txt_hgi_Documento_idSeguridad = "";
        $("#lblPuntoDeVenta_existencia").text("");

        // Resetar valores variables
        txt_hgi_Documento_fecha = new Date().toDateString();
        txt_hgi_Documento_fecha_vence = new Date().toDateString();
        txt_hgi_Documento_fecha1 = new Date().toDateString();
        txt_hgi_Documento_fecha2 = new Date().toDateString();
        txt_hgi_Documento_fecha3 = new Date().toDateString();
        txt_hgi_Documento_fecha4 = new Date().toDateString();

        // Pestaña General
        Set_PuntoDeVenta_Tercero(configuracion_transaccion_documento.defecto_tercero);
        Set_PuntoDeVenta_Vendedor("0");
        Set_PuntoDeVenta_Parametro1Doc("0");       
        Set_PuntoDeVenta_Bodega(configuracion_transaccion_documento.defecto_bodega);
        Set_PuntoDeVenta_Bodega_D(configuracion_transaccion_documento.defecto_bodega_d);
        Set_Documento_CboDocumentoClase(configuracion_transaccion_documento.defecto_Clase);
        $("#PuntoDeVenta_Cartera").dxCheckBox({ value: 0 });
        Set_Documento_Pedido("");
        $("#txtDocumento_Referencia").dxNumberBox({ value: 0 });
        txt_hgi_DocRef = "0";
        Set_PuntoDeVenta_FormasPagoDIAN(configuracion_transaccion_documento.defecto_forma_de_pago);
        Set_Documento_transaccion_ref(configuracion_transaccion_documento.defecto_transaccion);
        $("#PuntoDeVenta_txtDocumento_Fecha").dxDateBox({ value: new Date().toDateString() });
        $("#PuntoDeVenta_Fecha_Vence").dxDateBox({ value: new Date().toDateString() });
        $("#txtDocumento_Plazo").dxNumberBox({ value: "0" });
        $("#PuntoDeVenta_Descuento").dxNumberBox({ value: 0 });

        //Pestaña Ubicación
        //Set_Documento_Sucursal(configuracion_transaccion_documento.defecto_sucursales);
        //Set_Documento_Ccosto(configuracion_transaccion_documento.defecto_centro_costo);
        //Set_Documento_SubCcosto(configuracion_transaccion_documento.defecto_sub_centro_costo);
        //Set_Documento_Moneda("0");
        //Set_Documento_NotasDIAN("");
        //$("#txtDocumento_Referencia1").dxTextBox({ value: "" });
        //Set_Documento_Cpto_Doc_Adicional(configuracion_transaccion_documento.defecto_concepto_doc_adicional);
        //$("#txtDocumento_Fecha1").dxDateBox({ value: txt_hgi_Documento_fecha1 });
        //$("#txtDocumento_Fecha2").dxDateBox({ value: txt_hgi_Documento_fecha2 });
        //$("#txtDocumento_Fecha3").dxDateBox({ value: txt_hgi_Documento_fecha3 });
        //$("#txtDocumento_Fecha4").dxDateBox({ value: txt_hgi_Documento_fecha4 });

        /**
         * Desbloquear campos para su edición
         */
        // Pestaña General
        Desbloquear_PuntoDeVenta_Tercero();
        Desbloquear_PuntoDeVenta_Vendedor();
        Desbloquear_PuntoDeVenta_Bodega();
        Desbloquear_PuntoDeVenta_Bodega_D();
        Desbloquear_Documento_CboDocumentoClase();
        mostrar_puntoDeVenta_cartera(false);
        Desbloquear_Documento_Pedido();
        mostrar_documento_referencia(false);
        Desbloquear_PuntoDeVenta_FormasPagoDIAN();
        Desbloquear_Documento_transaccion_ref();
        mostrar_documento_fecha(false);
        mostrar_documento_fecha_vence(false);
        mostrar_documento_plazo(false);
        mostrar_documento_descuento(false);
        // Pestaña Ubicación
        Desbloquear_Documento_Sucursal();
        Desbloquear_Documento_Ccosto();
        Desbloquear_Documento_SubCcosto();
        Desbloquear_Documento_Moneda();
        Desbloquear_Documento_NotasDIAN();
        mostrar_documento_referencia1(false);
        Desbloquear_Documento_Cpto_Doc_Adicional();
        mostrar_documento_fecha1(false);
        mostrar_documento_fecha2(false);
        mostrar_documento_fecha3(false);
        mostrar_documento_fecha4(false);

        //Detalle documento
        ConsultarDetalleProductos("");

        //**********************Totales
        $("#PuntoDeVenta_Observaciones").dxTextArea({ value: "" });
        $("#PuntoDeVenta_Totales_Manuales").dxRadioGroup({ value: datos_totales_manuales[SeleccionarItem(datos_totales_manuales, 0)].Codigo });
        //$("#txtDocumento_RteFte").dxNumberBox(
		//{
		//    readOnly: true,
		//    value: 0,
		//    format: {
		//        type: "fixedPoint",
		//        precision: ptro_gen_valor_decimales
		//    },
		//    inputAttr: {
		//        style: "width: 100%; text-align:right;",
		//    },
		//});

        //$("#txtDocumento_RetIva").dxNumberBox(
		//{
		//    readOnly: true,
		//    value: 0,
		//    format: {
		//        type: "fixedPoint",
		//        precision: ptro_gen_valor_decimales
		//    },
		//    inputAttr: {
		//        style: "width: 100%; text-align:right;",
		//    },
		//});

        //$("#txtDocumento_AutReteF").dxNumberBox(
		//{
		//    readOnly: true,
		//    value: 0,
		//    format: {
		//        type: "fixedPoint",
		//        precision: ptro_gen_valor_decimales
		//    },
		//    inputAttr: {
		//        style: "width: 100%; text-align:right;",
		//    },
		//});

        //$("#txtDocumento_RetIca").dxNumberBox(
		//{
		//    readOnly: true,
		//    value: 0,
		//    format: {
		//        type: "fixedPoint",
		//        precision: ptro_gen_valor_decimales
		//    },
		//    inputAttr: {
		//        style: "width: 100%; text-align:right;",
		//    },
		//});

        //$("#txtDocumento_Neto").dxNumberBox(
		//{
		//    readOnly: true,
		//    value: 0,
		//    format: {
		//        type: "fixedPoint",
		//        precision: ptro_gen_valor_decimales
		//    },
		//    inputAttr: {
		//        style: "width: 100%; text-align:right;",
		//    },
		//});

        $("#PuntoDeVenta_Valor").dxNumberBox(
		{
		    readOnly: true,
		    value: 0,
		    format: {
		        type: "fixedPoint",
		        precision: ptro_gen_valor_decimales
		    },
		    inputAttr: {
		        style: "width: 100%; text-align:right;",
		    },
		});

        $("#PuntoDeVenta_totales_Descuento").dxNumberBox(
		{
		    readOnly: true,
		    value: 0,
		    format: {
		        type: "fixedPoint",
		        precision: ptro_gen_valor_decimales
		    },
		    inputAttr: {
		        style: "width: 100%; text-align:right;",
		    },
		});

        $("#PuntoDeVenta_SubTotal").dxNumberBox(
		{
		    readOnly: true,
		    value: 0,
		    format: {
		        type: "fixedPoint",
		        precision: ptro_gen_valor_decimales
		    },
		    inputAttr: {
		        style: "width: 100%; text-align:right;",
		    },
		});

        $("#PuntoDeVenta_Iva").dxNumberBox(
		{
		    readOnly: true,
		    value: 0,
		    format: {
		        type: "fixedPoint",
		        precision: ptro_gen_valor_decimales
		    },
		    inputAttr: {
		        style: "width: 100%; text-align:right;",
		    },
		});

        $("#PuntoDeVenta_ImpCon").dxNumberBox(
		{
		    readOnly: true,
		    value: 0,
		    format: {
		        type: "fixedPoint",
		        precision: ptro_gen_valor_decimales
		    },
		    inputAttr: {
		        style: "width: 100%; text-align:right;",
		    },
		});

        $("#PuntoDeVenta_Total").dxNumberBox(
		{
		    readOnly: true,
		    value: 0,
		    format: {
		        type: "fixedPoint",
		        precision: ptro_gen_valor_decimales
		    },
		    inputAttr: {
		        style: "width: 100%; text-align: right; font-weight: bold;",
		    },
		});
        //**********************Totales

        // Habilitar grid de productos
        $("#PuntoDeVenta_GridProductos").dxDataGrid({ disabled: false });
    }

    //Guarda Encabezado del documento
    GuardarEncabezado = function () {

        if (documento_maneja_consecutivo == false) {
            //txt_hgi_PuntoDeVenta_Documento = $("#txtPuntoDeVenta_Documento").val();
        }

        var ObjDocumento = ({
            IdSeguridad: txt_hgi_Documento_idSeguridad,
            IntDocumento: txt_hgi_PuntoDeVenta_Documento,
            IntTransaccion: txt_hgi_PuntoDeVenta_Transaccion,
            StrTercero: txt_hgi_PuntoDeVenta_Tercero,
            StrDVendedor: txt_hgi_PuntoDeVenta_Vendedor,
            StrParametroDoc: txt_hgi_PuntoDeVenta_Parametro1,
            IntTranAux: txt_hgi_Documento_transaccion_ref,
            IntDocRef: txt_hgi_DocRef,
            DatFecha: txt_hgi_Documento_fecha,
            DatVencimiento: txt_hgi_Documento_fecha_vence,
            StrPlazo: txt_hgi_Documento_Plazo,
            IntPorDescuento: txt_hgi_Documento_Descuento,
            StrMoneda: txt_hgi_Documento_Moneda,
            IntConceptoNotasDian: txt_hgi_Documento_NotasDIAN,
            StrFormaDePagoDian: txt_hgi_PuntoDeVenta_FormasPagoDIAN,
            StrConceptoDocAdicional: txt_hgi_Documento_CptoDocAdicional,
            DatFecha1: txt_hgi_Documento_fecha1,
            DatFecha2: txt_hgi_Documento_fecha2,
            DatFecha3: txt_hgi_Documento_fecha3,
            DatFecha4: txt_hgi_Documento_fecha4,
            StrObservaciones: txt_hgi_documento_observaciones,
            StrReferencia1: txt_hgi_Documento_Referencia1,
            IntBodega: txt_hgi_PuntoDeVenta_Bodega,
            IntBodegaDes: txt_hgi_PuntoDeVenta_Bodega_D,
            IntPedido: txt_hgi_Documento_Pedido,
            IntCartera: ($("#PuntoDeVenta_Cartera").dxCheckBox("instance").option().value) ? 1 : 0,
            StrSucursal: txt_hgi_Documento_Sucursal,
            StrCCosto: txt_hgi_Documento_Ccosto,
            StrSubCCosto: txt_hgi_Documento_SubCcosto,
            IntTotalesManual: txt_hgi_documento_totales_manuales,
            //IntRetFte: (txt_hgi_documento_totales_manuales == 1) ? $("#txtDocumento_RteFte").dxNumberBox("instance").option().value : 0,
            //IntRetIva: (txt_hgi_documento_totales_manuales == 1) ? $("#txtDocumento_RetIva").dxNumberBox("instance").option().value : 0,
            StrClase: txt_hgi_Documento_CboDocumentoClase
        });

        if (txt_hgi_Documento_idSeguridad == "" || txt_hgi_Documento_idSeguridad == undefined) {
            SrvDocumentos.Guardar(ObjDocumento).then(function (data) {
                DevExpress.ui.notify("Documento guardado con exito", 'success', 3000);
                $("#txtPuntoDeVenta_Documento").val(data.IntDocumento);
                $("#txtPuntoDeVenta_DocumentoNew").dxNumberBox({ value: data.IntDocumento });
                txt_hgi_PuntoDeVenta_Documento = data.IntDocumento;
                txt_hgi_Documento_idSeguridad = data.IdSeguridad;
                txt_hgi_documento_observaciones = data.StrObservaciones;
                $("#PuntoDeVenta_Observaciones").dxTextArea({
                    value: data.StrObservaciones,
                });
                ConsultarDetalleProductos(data);
                LlenarEncabezado_Documento(data);
                ValidaTopeUVT(data.IntSubtotal);
                setTimeout(function () {
                    $('input[accesskey="codigo_producto"]:last').focus();
                }, 500);
            });
        } else {
            if (txt_hgi_PuntoDeVenta_Documento == "" || txt_hgi_PuntoDeVenta_Documento == undefined) {
                DevExpress.ui.notify("Documento invalido", 'error', 6000);
            } else {

                console.log(ObjDocumento)
                SrvDocumentos.Editar(ObjDocumento).then(function (data) {
                    DevExpress.ui.notify("Documento actualizado con exito", 'success', 3000);
                    $("#txtPuntoDeVenta_Documento").val(data.IntDocumento);
                    $("#txtPuntoDeVenta_DocumentoNew").dxNumberBox({ value: data.IntDocumento });
                    txt_hgi_Documento_idSeguridad = data.IdSeguridad;
                    ConsultarDetalleProductos(data);
                    LlenarEncabezado_Documento(data);
                    ValidaTopeUVT(data.IntSubtotal);
                    setTimeout(function () {
                        $('input[accesskey="codigo_producto"]:last').focus();
                    }, 500);
                });
            }
        }
    }

    //Guardar Detalle del documento
    $scope.GuardarDetalleDocumentoCtrl = function (detalle, index) {
        //Validar Maximos y Minimos
        if (detalle.IntCantidad < configuracion_transaccion_documento.det_cantidad_minima) {
            DevExpress.ui.notify("La cantidad minima es de " + configuracion_transaccion_documento.det_cantidad_minima, 'error', 3000);
            return false;
        }

        //if (detalle.IntCantidad > detalle.CantidadMaxima) {
        //	DevExpress.ui.notify("Saldo Inexistente ", 'error', 3000);
        //	return false;
        //}


        if (detalle.IntPorDescuento < 0 || detalle.IntPorDescuento > 1) {
            DevExpress.ui.notify("Porcentaje de descuento errado", 'error', 3000);
            return false;
        }
        if (detalle.StrProducto == "" || detalle.StrProducto == undefined) {
            DevExpress.ui.notify("Debe seleccionar el producto", 'error', 3000);
            return false;
        }

        if (detalle.IdSeguridad == undefined || detalle.IdSeguridad == "") {
            //validación para que no guarde dos veces el mismo detalle
            if (guardando_detalle_en_proceso) {
                DevExpress.ui.notify("El proceso anterior, aun no ha ternimado", 'error', 3000);
                return false;
            } else {
                guardando_detalle_en_proceso = true;
            }
            SrvDocumentos.GuardarDetalle(detalle).then(function (data) {
                consecutivoProducto = 0;
                ConsultarDetalleProductos(data);
                //665347
                //LlenarEncabezado_Documento(data);
                llenarSoloTotales(data);

                setTimeout(function () {
                    $('input[accesskey="codigo_producto"]:last').focus();
                    guardando_detalle_en_proceso = false;
                }
					, 1000);
            }, function (response) {
                guardando_detalle_en_proceso = false;
            });
        } else {
            SrvDocumentos.EditarDetalle(detalle).then(function (data) {
                var lista_detalles_actualizados = data.detalles;
                consecutivoProducto = 0;
                //665347
                //LlenarEncabezado_Documento(data)
                llenarSoloTotales(data);

                documento_detalle_modificado = true;
                documento_detalle_pendiente = data.detalles;
                ActualizarGridDocumento(index);

                setTimeout(function () {
                    $('#PuntoDeVenta_GridProductos').focus();
                }
					, 1000);
            });
        }

        if (configuracion_transaccion_documento.existencia) {
            $("#lblPuntoDeVenta_existencia").text("Existencia ");
        }
    }

    //Enviar documento a la Plataforma de FE
    EnviarDian = function () {

        if (txt_hgi_Documento_idSeguridad != "" || txt_hgi_Documento_idSeguridad != undefined) {

            var datos = txt_hgi_Documento_idSeguridad;
            var list_doc_idSeguridad = [];
            list_doc_idSeguridad.push(datos);

            //Actualizar Documento antes de enviar a la DIAN
            try {
                SrvDocumentos.RecalcularValores(txt_hgi_Documento_idSeguridad).then(function (data) {

                });
            } catch (e) {
                console.log(" Error en proceso RecalcularValores : ", e);
            }

            SrvDocumentosElectronicos.Enviar_FE(list_doc_idSeguridad, txt_hgi_PuntoDeVenta_Transaccion).then(function (data) {
                if (data[0].Enviado == true) {
                    DevExpress.ui.notify("El documento se sincronizó correctamente a la DIAN", 'success', 3000);
                    sessionStorage.setItem("DocEdit", txt_hgi_Documento_idSeguridad);
                    $rootScope.EditarDocumento();

                } else {
                    DevExpress.ui.notify(data[0].Strmensaje, 'error', 6000);
                }

            });


        } else {
            DevExpress.ui.notify("Documento invalido", 'error', 3000);
        }
    }

    //Actualizar Grid
    function ActualizarGridDocumento(index) {
        var fLen = documento_detalle_pendiente.length;
        for (i = 0; i < fLen; i++) {
            if (documento_detalle_pendiente[i].IdSeguridad == detalle.IdSeguridad) {

                $("#txtDocumento_Detalle_Producto_" + index).dxTextBox({ value: documento_detalle_pendiente[i].StrProducto });
                $("#txtDocumento_Detalle_Producto_Gratis_" + index).dxCheckBox({ value: documento_detalle_pendiente[i].IntGratis });
                $("#txtDocumento_Detalle_Producto_Cubierto_" + index).dxCheckBox({ value: documento_detalle_pendiente[i].IntBienCubierto });
                $("#txtDocumento_Detalle_Cantidad_" + index).dxNumberBox({ value: documento_detalle_pendiente[i].IntCantidad });
                $("#txtDocumento_Detalle_ValorUnitario_" + index).dxNumberBox({ value: documento_detalle_pendiente[i].IntValorUnitario });
                $("#txtDocumento_Detalle_ValorUnitario_Sin_" + index).dxNumberBox({ value: documento_detalle_pendiente[i].IntValorUnitarioSin });
                $("#txtDocumento_Detalle_total_" + index).text(FormatoHgi.monto(documento_detalle_pendiente[i].IntValorTotal, ptro_gen_valor_decimales));
                $("#txtDocumento_Detalle_totalF_" + index).text(FormatoHgi.monto(documento_detalle_pendiente[i].IntTotal, ptro_gen_valor_decimales));
                $("#txtDocumento_Detalle_Porcentaje_Des_" + index).dxNumberBox({ value: documento_detalle_pendiente[i].IntPorDescuento });
                $("#txtDocumento_Detalle_VrDes_" + index).dxNumberBox({ value: documento_detalle_pendiente[i].IntValorDescuento });
                $("#txtDocumento_Detalle_VrIva_" + index).text(FormatoHgi.monto(documento_detalle_pendiente[i].IntValorIva, ptro_gen_valor_decimales));
                $("#txtDocumento_Detalle_VrImpuesto_" + index).text(FormatoHgi.monto(documento_detalle_pendiente[i].IntVrImpuesto1, ptro_gen_valor_decimales));
                $("#txtDocumento_Detalle_VrImpuesto2_" + index).text(FormatoHgi.monto(documento_detalle_pendiente[i].IntVrImpuesto2, ptro_gen_valor_decimales));

                Detalle_Documento_actualizado(index);
                break;
            }
        }
    }

    //Configura el documento habilitando y deshabilitando campos según la transacción
    function ConfiguraDocumentoTransaccion(datos) {
        let ocultar_tab_ubicacion = true;

        /// Pestaña General
        // Tercero
        if (datos.codigo_tercero) {
            Desbloquear_PuntoDeVenta_Tercero();
        } else {
            Bloquear_PuntoDeVenta_Tercero();
        }

        // Vendedor
        console.log(configuracion_transaccion_documento.encabezado_maneja_Vendedor)
        if (configuracion_transaccion_documento.encabezado_maneja_Vendedor && configuracion_transaccion_documento.encabezado_maneja_VendedorUsuario == false) {
            Desbloquear_PuntoDeVenta_Vendedor();
        } else {
            Bloquear_PuntoDeVenta_Vendedor();
            Set_PuntoDeVenta_Vendedor("0");
        }

        // Bodega
        if (configuracion_transaccion_documento.encabezado_maneja_bodega) {
            Desbloquear_PuntoDeVenta_Bodega();
        } else {
            Bloquear_PuntoDeVenta_Bodega();
            Set_PuntoDeVenta_Bodega(datos.defecto_bodega);
        }

        // Parametro 1 documento 
        if (configuracion_transaccion_documento.parametro1) {
            Desbloquear_PuntoDeVenta_Parametro1Doc();
        } else {
            Bloquear_PuntoDeVenta_Parametro1Doc();
            Set_PuntoDeVenta_Parametro1Doc("0");
        }



        // BodegaD
        if (configuracion_transaccion_documento.encabezado_maneja_bodega_d) {
            Desbloquear_PuntoDeVenta_Bodega_D();
        } else {
            Bloquear_PuntoDeVenta_Bodega_D();
            Set_PuntoDeVenta_Bodega_D(datos.defecto_bodega_d);
        }


        $("#lblPuntoDeVenta_existencia").text("");
        if (datos.existencia) {
            $("#lblPuntoDeVenta_existencia").attr('style', 'display:block');
            $("#lblPuntoDeVenta_existencia").text("Existencia");
        } else {
            $("#lblPuntoDeVenta_existencia").attr('style', 'display:none');
            $("#lblPuntoDeVenta_existencia").text("");
        }

        $("#PuntoDeVenta_Observaciones").dxTextArea(
		{
		    value: datos.observaciones
		});

        $("#PuntoDeVenta_Totales_Manuales").dxRadioGroup(
		{
		    disabled: !datos.encabezado_totales_manuales
		});

        mostrar_documento_referencia(!datos.documento_referencia);

        // Mostrar/ocultar Clase en encabezado documento según configuración de la transacción
        if (datos.encabezado_maneja_clase) {
            if (!datos.StrClase) {
                Set_Documento_CboDocumentoClase(datos.defecto_Clase);
            } else {
                Set_Documento_CboDocumentoClase(datos.StrClase);
            }

            // Mostrar campo
            Desbloquear_Documento_CboDocumentoClase();
        } else {
            Bloquear_Documento_CboDocumentoClase();
            Set_Documento_CboDocumentoClase("0");
        }

        // Transacción auxiliar
        if (datos.codigo_transaccion_aux) {
            //Por el momento, asigno la misma data de transacciones a transacción aux
            //Actualiza_Maestro_Documento_transaccion_ref(Datos_hgi_Documento_Transaccion); // MIRAR
            if (!datos.IntTranAux) {
                Set_Documento_transaccion_ref(datos.defecto_transaccion);
            } else {
                Set_Documento_transaccion_ref(datos.IntTranAux);
            }
            Desbloquear_Documento_transaccion_ref();
        } else {
            Bloquear_Documento_transaccion_ref();
            Set_Documento_transaccion_ref(datos.defecto_transaccion);
        }

        // Validar si captura cartera está activa para que cargue marcada de forma predeterminada
        if (datos.encabezado_cartera_predeterminada) {
            $("#PuntoDeVenta_Cartera").dxCheckBox({ value: datos.encabezado_cartera_predeterminada });
        } else {
            $("#PuntoDeVenta_Cartera").dxCheckBox({ value: datos.IntCartera ? datos.IntCartera : false });
        }
        //mostrar_puntoDeVenta_cartera(!datos.encabezado_captura_cartera);
        $("#PuntoDeVenta_Cartera").dxCheckBox({ disabled: !datos.encabezado_captura_cartera });

        $("#PuntoDeVenta_txtDocumento_Fecha").dxDateBox({
            min: datos.fecha_inicial_periodo,
            max: datos.fecha_final_periodo,
        }).dxValidator({
            validationGroup: ValidarPuntoDeVenta,
        });

        mostrar_documento_fecha(!datos.fecha_doc);

        $("#PuntoDeVenta_Fecha_Vence").dxDateBox({ min: txt_hgi_Documento_fecha });
        mostrar_documento_fecha_vence(!datos.fecha_vence);

        mostrar_documento_plazo(!datos.plazo_doc);

        mostrar_documento_descuento(!datos.descuento);

        /// Pestaña Ubicación
        // Sucursal
        if (datos.encabezado_maneja_sucursal) {
            Desbloquear_Documento_Sucursal();
            // Habilita pestaña
            ocultar_tab_ubicacion = false;
        } else {
            Bloquear_Documento_Sucursal();
            Set_Documento_Sucursal(datos.defecto_sucursales);
        }

        // Centro de costo
        if (datos.encabezado_maneja_ccosto) {
            Desbloquear_Documento_Ccosto();
            // Habilita pestaña
            ocultar_tab_ubicacion = false;
        } else {
            Bloquear_Documento_Ccosto();
            Set_Documento_Ccosto(datos.defecto_centro_costo);
        }

        // Subcentro de costo
        if (datos.encabezado_maneja_Subccosto) {
            Desbloquear_Documento_SubCcosto();
            // Habilita pestaña
            ocultar_tab_ubicacion = false;
        } else {
            Bloquear_Documento_SubCcosto();
            Set_Documento_SubCcosto(datos.defecto_sub_centro_costo);
        }

        //Moneda
        if (datos.maneja_moneda) {
            Desbloquear_Documento_Moneda();
            // Habilita pestaña
            ocultar_tab_ubicacion = false;
        } else {
            Bloquear_Documento_Moneda();
        }

        //Notas DIAN
        if (datos.notas_dian) {
            Desbloquear_Documento_NotasDIAN();
            // Habilita pestaña
            ocultar_tab_ubicacion = false;
            SrvConceptosNotasDIAN.Obtener(datos.tipo_documento).then(function (data) {
                Actualiza_Maestro_Documento_NotasDIAN(data);
            });
        } else {
            Bloquear_Documento_NotasDIAN();
        }

        $("#Documento_NotasDIAN").dxLookup({}).dxValidator({
            validationGroup: ValidarPuntoDeVenta,
            validationRules: [
			    {
			        type: 'custom',
			        validationCallback: function (options) {
			            if (ValidarReqeuridoNotasDIAN()) {
			                options.rule.message = "Debe seleccionar la nota DIAN";
			                return false;
			            } else {
			                return true;
			            }
			        }
			    }
            ]
        });

        // Concepto documento adicional
        if (datos.concepto_adicional) {
            if (!datos.StrConceptoDocAdicional) {
                Set_Documento_Cpto_Doc_Adicional(datos.defecto_doc_adicional);
            } else {
                Set_Documento_Cpto_Doc_Adicional(datos.StrConceptoDocAdicional);
            }

            // Habilitar campo
            Desbloquear_Documento_Cpto_Doc_Adicional();

            // Habilita pestaña
            ocultar_tab_ubicacion = false;
        } else {
            Bloquear_Documento_Cpto_Doc_Adicional();
            Set_Documento_Cpto_Doc_Adicional(datos.defecto_doc_adicional);
        }

        //Formas de Pago
        if (datos.formas_pago) {
            if (!datos.StrFormaDePagoDian) {
                Set_PuntoDeVenta_FormasPagoDIAN(datos.defecto_forma_de_pago);
            } else {
                Set_PuntoDeVenta_FormasPagoDIAN(datos.StrFormaDePagoDian);
            }

            // Habilitar campo
            setTimeout(function (e) { Desbloquear_PuntoDeVenta_FormasPagoDIAN(); }, 1000);
        } else {
            Bloquear_PuntoDeVenta_FormasPagoDIAN();
            Set_PuntoDeVenta_FormasPagoDIAN(datos.defecto_forma_de_pago);
        }        

        if (configuracion_transaccion_documento.encabezado_maneja_pedido) {
            Desbloquear_Documento_Pedido()
        } else {
            Bloquear_Documento_Pedido();
            Set_Documento_Pedido("0");
        }

        // Fechas
        mostrar_documento_fecha1(!datos.fechas_adicional);
        mostrar_documento_fecha2(!datos.fechas_adicional);
        mostrar_documento_fecha3(!datos.fechas_adicional);
        mostrar_documento_fecha4(!datos.fechas_adicional);

        if (datos.fechas_adicional) {
            // Habilita pestaña
            ocultar_tab_ubicacion = false;
        }

        //Documento Referencia 1
        mostrar_documento_referencia1(!datos.encabezado_referencia1_maneja);
        $("#txtDocumento_Referencia1").dxTextBox({ label: datos.encabezado_referencia1_texto });
        if (datos.encabezado_referencia1_maneja) {
            // Habilita pestaña
            ocultar_tab_ubicacion = false;
        }

        // Cambiar nombre label parámetro1
        $("#PuntoDeVenta_Parametro1").dxLookup({
            label: datos.StrDocParametro1,
            visible: datos.parametro1,
        });

        if (datos.encabezado_referencia1_alfa == false) {

            $("#txtDocumento_Referencia1").dxTextBox({}).dxValidator({
                validationGroup: ValidarPuntoDeVenta,
                validationRules: [{
                    type: "pattern",
                    pattern: "^[0-9]+$",
                    message: "El campo " + datos.encabezado_referencia1_texto + " no debe contener letras ni caracteres especiales."
                }]
            });
        }

        // Mostrar botón de pago
        if (datos.punto_venta == true) {
            $("#PuntoDeVenta_BtnPago").dxButton({ visible: true });
        }

        if (datos.permite_ajuste == true) {
            $("#PuntoDeVenta_BtnAjuste").dxButton({ disabled: false, visible: true });
        }

        // Ocultar pestaña Ubicación si la transacción no maneja ninguno de esos campos
        if (ocultar_tab_ubicacion) {
            // Ocultar pestaña
            $("#tabs_documento_Ubicacion").hide();

            //PuntoDeVenta_ActivarTabGeneral();
        }
    }

    //Función para validar cual es el siguiente campo
    function TeclaEnterDocumento(campo) {
        var intervalo_cambio = 100;
        switch (campo) {
            //case "txt_filtro_PuntoDeVenta_Tercero":

            //	if (configuracion_transaccion_documento.encabezado_maneja_Vendedor) {
            //		setTimeout(function () { $('#txt_filtro_PuntoDeVenta_Vendedor').focus(); }, intervalo_cambio);
            //		break;
            //	}

            //	if (configuracion_transaccion_documento.encabezado_maneja_bodega) {
            //		setTimeout(function () { $('#txt_filtro_PuntoDeVenta_Bodega').focus(); }, intervalo_cambio);
            //		break;
            //	}
            //	if (configuracion_transaccion_documento.encabezado_maneja_bodega_d) {
            //		setTimeout(function () { $('#txt_filtro_PuntoDeVenta_Bodega_D').focus(); }, intervalo_cambio);
            //		break;
            //	}
            //	if (configuracion_transaccion_documento.encabezado_captura_cartera) {
            //		setTimeout(function () { $('#PuntoDeVenta_Cartera').focus(); }, intervalo_cambio);
            //		break;
            //	}
            //	if (configuracion_transaccion_documento.encabezado_maneja_pedido) {
            //		setTimeout(function () { $('#txt_filtro_Documento_Pedido').focus(); }, intervalo_cambio);
            //		break;
            //	}
            //	//Foco a transaccion referencia
            //	if (configuracion_transaccion_documento.codigo_transaccion_aux) {
            //		setTimeout(function () { $('#txt_filtro_Documento_transaccion_ref').focus(); }, intervalo_cambio);
            //		break;
            //	}
            //	//Foco a documento referencia
            //	if (configuracion_transaccion_documento.documento_referencia) {
            //		setTimeout(function () { $('input[accesskey="txtDocumento_Referencia"]').focus(); }, intervalo_cambio);
            //		break;
            //	}
            //	//Foco a fecha documento
            //	if (configuracion_transaccion_documento.fecha_doc) {
            //		setTimeout(function () { $('input[accesskey="txtDocumento_Fecha"]').focus(); }, intervalo_cambio);
            //		break;
            //	}
            //	//Foco a fecha vence
            //	if (configuracion_transaccion_documento.fecha_vence) {
            //		setTimeout(function () { $('input[accesskey="PuntoDeVenta_Fecha_Vence"]').focus(); }, intervalo_cambio);
            //		break;
            //	}
            //	//Foco a plazo
            //	if (configuracion_transaccion_documento.plazo_doc) {
            //		setTimeout(function () { $('input[accesskey="txtDocumento_Plazo"]').focus(); }, intervalo_cambio);
            //		break;
            //	}
            //	//Foco a Descuento
            //	if (configuracion_transaccion_documento.descuento) {
            //		setTimeout(function () { $('input[accesskey="PuntoDeVenta_Descuento"]').focus(); }, intervalo_cambio);
            //		break;
            //	}

            //	break;
            //case "txt_filtro_PuntoDeVenta_Vendedor":

            //	if (configuracion_transaccion_documento.encabezado_maneja_bodega) {
            //		setTimeout(function () { $('#txt_filtro_PuntoDeVenta_Bodega').focus(); }, intervalo_cambio);
            //		break;
            //	}
            //	if (configuracion_transaccion_documento.encabezado_maneja_bodega_d) {
            //		setTimeout(function () { $('#txt_filtro_PuntoDeVenta_Bodega_D').focus(); }, intervalo_cambio);
            //		break;
            //	}
            //	if (configuracion_transaccion_documento.encabezado_captura_cartera) {
            //		setTimeout(function () { $('#PuntoDeVenta_Cartera').focus(); }, intervalo_cambio);
            //		break;
            //	}
            //	if (configuracion_transaccion_documento.encabezado_maneja_pedido) {
            //		setTimeout(function () { $('#txt_filtro_Documento_Pedido').focus(); }, intervalo_cambio);
            //		break;
            //	}
            //	//Foco a transaccion referencia
            //	if (configuracion_transaccion_documento.codigo_transaccion_aux) {
            //		setTimeout(function () { $('#txt_filtro_Documento_transaccion_ref').focus(); }, intervalo_cambio);
            //		break;
            //	}
            //	//Foco a documento referencia
            //	if (configuracion_transaccion_documento.documento_referencia) {
            //		setTimeout(function () { $('input[accesskey="txtDocumento_Referencia"]').focus(); }, intervalo_cambio);
            //		break;
            //	}
            //	//Foco a fecha documento
            //	if (configuracion_transaccion_documento.fecha_doc) {
            //		setTimeout(function () { $('input[accesskey="txtDocumento_Fecha"]').focus(); }, intervalo_cambio);
            //		break;
            //	}
            //	//Foco a fecha vence
            //	if (configuracion_transaccion_documento.fecha_vence) {
            //		setTimeout(function () { $('input[accesskey="PuntoDeVenta_Fecha_Vence"]').focus(); }, intervalo_cambio);
            //		break;
            //	}
            //	//Foco a plazo
            //	if (configuracion_transaccion_documento.plazo_doc) {
            //		setTimeout(function () { $('input[accesskey="txtDocumento_Plazo"]').focus(); }, intervalo_cambio);
            //		break;
            //	}
            //	//Foco a Descuento
            //	if (configuracion_transaccion_documento.descuento) {
            //		setTimeout(function () { $('input[accesskey="PuntoDeVenta_Descuento"]').focus(); }, intervalo_cambio);
            //		break;
            //	}

            //	break;
            //case "txt_filtro_PuntoDeVenta_Bodega":
            //	if (configuracion_transaccion_documento.encabezado_maneja_bodega_d) {
            //		setTimeout(function () { $('#txt_filtro_PuntoDeVenta_Bodega_D').focus(); }, intervalo_cambio);
            //		break;
            //	}
            //	if (configuracion_transaccion_documento.encabezado_captura_cartera) {
            //		setTimeout(function () { $('#PuntoDeVenta_Cartera').focus(); }, intervalo_cambio);
            //		break;
            //	}
            //	if (configuracion_transaccion_documento.encabezado_maneja_pedido) {
            //		setTimeout(function () { $('#txt_filtro_Documento_Pedido').focus(); }, intervalo_cambio);
            //		break;
            //	}
            //	//Foco a transaccion referencia
            //	if (configuracion_transaccion_documento.codigo_transaccion_aux) {
            //		setTimeout(function () { $('#txt_filtro_Documento_transaccion_ref').focus(); }, intervalo_cambio);
            //		break;
            //	}
            //	//Foco a documento referencia
            //	if (configuracion_transaccion_documento.documento_referencia) {
            //		setTimeout(function () { $('input[accesskey="txtDocumento_Referencia"]').focus(); }, intervalo_cambio);
            //		break;
            //	}
            //	//Foco a fecha documento
            //	if (configuracion_transaccion_documento.fecha_doc) {
            //		setTimeout(function () { $('input[accesskey="txtDocumento_Fecha"]').focus(); }, intervalo_cambio);
            //		break;
            //	}
            //	//Foco a fecha vence
            //	if (configuracion_transaccion_documento.fecha_vence) {
            //		setTimeout(function () { $('input[accesskey="PuntoDeVenta_Fecha_Vence"]').focus(); }, intervalo_cambio);
            //		break;
            //	}
            //	//Foco a plazo
            //	if (configuracion_transaccion_documento.plazo_doc) {
            //		setTimeout(function () { $('input[accesskey="txtDocumento_Plazo"]').focus(); }, intervalo_cambio);
            //		break;
            //	}
            //	//Foco a Descuento
            //	if (configuracion_transaccion_documento.descuento) {
            //		setTimeout(function () { $('input[accesskey="PuntoDeVenta_Descuento"]').focus(); }, intervalo_cambio);
            //		break;
            //	}

            //	break;
            //case "PuntoDeVenta_Cartera":
            //	if (configuracion_transaccion_documento.encabezado_maneja_pedido) {
            //		setTimeout(function () { $('#txt_filtro_Documento_Pedido').focus(); }, intervalo_cambio);
            //		break;
            //	}
            //	//Foco a transaccion referencia
            //	if (configuracion_transaccion_documento.codigo_transaccion_aux) {
            //		setTimeout(function () { $('#txt_filtro_Documento_transaccion_ref').focus(); }, intervalo_cambio);
            //		break;
            //	}
            //	//Foco a documento referencia
            //	if (configuracion_transaccion_documento.documento_referencia) {
            //		setTimeout(function () { $('input[accesskey="txtDocumento_Referencia"]').focus(); }, intervalo_cambio);
            //		break;
            //	}
            //	//Foco a fecha documento
            //	if (configuracion_transaccion_documento.fecha_doc) {
            //		setTimeout(function () { $('input[accesskey="txtDocumento_Fecha"]').focus(); }, intervalo_cambio);
            //		break;
            //	}
            //	//Foco a fecha vence
            //	if (configuracion_transaccion_documento.fecha_vence) {
            //		setTimeout(function () { $('input[accesskey="PuntoDeVenta_Fecha_Vence"]').focus(); }, intervalo_cambio);
            //		break;
            //	}
            //	//Foco a plazo
            //	if (configuracion_transaccion_documento.plazo_doc) {
            //		setTimeout(function () { $('input[accesskey="txtDocumento_Plazo"]').focus(); }, intervalo_cambio);
            //		break;
            //	}
            //	//Foco a Descuento
            //	if (configuracion_transaccion_documento.descuento) {
            //		setTimeout(function () { $('input[accesskey="PuntoDeVenta_Descuento"]').focus(); }, intervalo_cambio);
            //		break;
            //	}

            //	break;
            //case "txt_filtro_Documento_Pedido":
            //	//Foco a transaccion referencia
            //	if (configuracion_transaccion_documento.codigo_transaccion_aux) {
            //		setTimeout(function () { $('#txt_filtro_Documento_transaccion_ref').focus(); }, intervalo_cambio);
            //		break;
            //	}
            //	//Foco a documento referencia
            //	if (configuracion_transaccion_documento.documento_referencia) {
            //		setTimeout(function () { $('input[accesskey="txtDocumento_Referencia"]').focus(); }, intervalo_cambio);
            //		break;
            //	}
            //	//Foco a fecha documento
            //	if (configuracion_transaccion_documento.fecha_doc) {
            //		setTimeout(function () { $('input[accesskey="txtDocumento_Fecha"]').focus(); }, intervalo_cambio);
            //		break;
            //	}
            //	//Foco a fecha vence
            //	if (configuracion_transaccion_documento.fecha_vence) {
            //		setTimeout(function () { $('input[accesskey="PuntoDeVenta_Fecha_Vence"]').focus(); }, intervalo_cambio);
            //		break;
            //	}
            //	//Foco a plazo
            //	if (configuracion_transaccion_documento.plazo_doc) {
            //		setTimeout(function () { $('input[accesskey="txtDocumento_Plazo"]').focus(); }, intervalo_cambio);
            //		break;
            //	}
            //	//Foco a Descuento
            //	if (configuracion_transaccion_documento.descuento) {
            //		setTimeout(function () { $('input[accesskey="PuntoDeVenta_Descuento"]').focus(); }, intervalo_cambio);
            //		break;
            //	}

            //	break;
            //case "txt_filtro_Documento_transaccion_ref":
            //	//Foco a documento referencia
            //	if (configuracion_transaccion_documento.documento_referencia) {
            //		setTimeout(function () { $('input[accesskey="txtDocumento_Referencia"]').focus(); }, intervalo_cambio);
            //		break;
            //	}
            //	//Foco a fecha documento
            //	if (configuracion_transaccion_documento.fecha_doc) {
            //		setTimeout(function () { $('input[accesskey="txtDocumento_Fecha"]').focus(); }, intervalo_cambio);
            //		break;
            //	}
            //	//Foco a fecha vence
            //	if (configuracion_transaccion_documento.fecha_vence) {
            //		setTimeout(function () { $('input[accesskey="PuntoDeVenta_Fecha_Vence"]').focus(); }, intervalo_cambio);
            //		break;
            //	}
            //	//Foco a plazo
            //	if (configuracion_transaccion_documento.plazo_doc) {
            //		setTimeout(function () { $('input[accesskey="txtDocumento_Plazo"]').focus(); }, intervalo_cambio);
            //		break;
            //	}
            //	//Foco a Descuento
            //	if (configuracion_transaccion_documento.descuento) {
            //		setTimeout(function () { $('input[accesskey="PuntoDeVenta_Descuento"]').focus(); }, intervalo_cambio);
            //		break;
            //	}

            //	break;
            //case "txtDocumento_Referencia":
            //	//Foco a fecha documento
            //	if (configuracion_transaccion_documento.fecha_doc) {
            //		setTimeout(function () { $('input[accesskey="txtDocumento_Fecha"]').focus(); }, intervalo_cambio);
            //		break;
            //	}
            //	//Foco a fecha vence
            //	if (configuracion_transaccion_documento.fecha_vence) {
            //		setTimeout(function () { $('input[accesskey="PuntoDeVenta_Fecha_Vence"]').focus(); }, intervalo_cambio);
            //		break;
            //	}
            //	//Foco a plazo
            //	if (configuracion_transaccion_documento.plazo_doc) {
            //		setTimeout(function () { $('input[accesskey="txtDocumento_Plazo"]').focus(); }, intervalo_cambio);
            //		break;
            //	}
            //	//Foco a Descuento
            //	if (configuracion_transaccion_documento.descuento) {
            //		setTimeout(function () { $('input[accesskey="PuntoDeVenta_Descuento"]').focus(); }, intervalo_cambio);
            //		break;
            //	}

            //	break;
            //case "txtDocumento_Fecha":
            //	//Foco a fecha vence
            //	if (configuracion_transaccion_documento.fecha_vence) {
            //		setTimeout(function () { $('input[accesskey="PuntoDeVenta_Fecha_Vence"]').focus(); }, intervalo_cambio);
            //		break;
            //	}
            //	//Foco a plazo
            //	if (configuracion_transaccion_documento.plazo_doc) {
            //		setTimeout(function () { $('input[accesskey="txtDocumento_Plazo"]').focus(); }, intervalo_cambio);
            //		break;
            //	}
            //	//Foco a Descuento
            //	if (configuracion_transaccion_documento.descuento) {
            //		setTimeout(function () { $('input[accesskey="PuntoDeVenta_Descuento"]').focus(); }, intervalo_cambio);
            //		break;
            //	}

            //	break;
            //case "PuntoDeVenta_Fecha_Vence":
            //	//Foco a plazo
            //	if (configuracion_transaccion_documento.plazo_doc) {
            //		setTimeout(function () { $('input[accesskey="txtDocumento_Plazo"]').focus(); }, intervalo_cambio);
            //		break;
            //	}
            //	//Foco a Descuento
            //	if (configuracion_transaccion_documento.descuento) {
            //		setTimeout(function () { $('input[accesskey="PuntoDeVenta_Descuento"]').focus(); }, intervalo_cambio);
            //		break;
            //	}

            //	break;
            case "txtDocumento_Plazo":
                //Foco a Descuento
                if (configuracion_transaccion_documento.descuento) {
                    setTimeout(function () { $('input[accesskey="PuntoDeVenta_Descuento"]').focus(); }, intervalo_cambio);
                    break;
                }
                ActivarTabUbicacion();
                TeclaEnterDocumentoUbicacion("");
                break;
            case "PuntoDeVenta_Descuento":
                if (configuracion_transaccion_documento.encabezado_maneja_sucursal) {
                    ActivarTabUbicacion();
                    setTimeout(function () { $('#txt_filtro_Documento_Sucursal').focus(); }, intervalo_cambio);
                    break;
                }

                if (configuracion_transaccion_documento.encabezado_maneja_ccosto) {
                    ActivarTabUbicacion();
                    setTimeout(function () { $('#txt_filtro_Documento_Ccosto').focus(); }, intervalo_cambio);
                    break;
                }

                if (configuracion_transaccion_documento.encabezado_maneja_Subccosto) {
                    ActivarTabUbicacion();
                    setTimeout(function () { $('#txt_filtro_Documento_SubCcosto').focus(); }, intervalo_cambio);
                    break;
                }

                if (configuracion_transaccion_documento.maneja_moneda) {
                    ActivarTabUbicacion();
                    setTimeout(function () { $('#txt_filtro_Documento_Moneda').focus(); }, intervalo_cambio);
                    break;
                }


                if (configuracion_transaccion_documento.notas_dian) {
                    ActivarTabUbicacion();
                    setTimeout(function () { $('#txt_filtro_Documento_NotasDIAN').focus(); }, intervalo_cambio);
                    break;
                }


                if (configuracion_transaccion_documento.encabezado_referencia1_maneja) {
                    ActivarTabUbicacion();
                    setTimeout(function () { $('#txtDocumento_Referencia1_Index').focus(); }, intervalo_cambio);
                    break;
                }

                if (configuracion_transaccion_documento.formas_pago) {
                    ActivarTabUbicacion();
                    setTimeout(function () { $('#txt_filtro_PuntoDeVenta_FormasPagoDIAN').focus(); }, intervalo_cambio);
                    break;
                }

                if (configuracion_transaccion_documento.concepto_adicional) {
                    ActivarTabUbicacion();
                    setTimeout(function () { $('#txt_filtro_Documento_Cpto_Doc_Adicional').focus(); }, intervalo_cambio);
                    break;
                }
                if (configuracion_transaccion_documento.fechas_adicional) {
                    ActivarTabUbicacion();
                    setTimeout(function () { $('input[accesskey="txtDocumento_Fecha1"]').focus(); }, intervalo_cambio);
                    break;
                }
                TeclaEnterDocumentoUbicacion("");
                break;
                //Tab Ubicación 

            case "txt_filtro_Documento_Sucursal":
                TeclaEnterDocumentoUbicacion("txt_filtro_Documento_Sucursal");
                break;

            case "txt_filtro_Documento_Ccosto":
                TeclaEnterDocumentoUbicacion("txt_filtro_Documento_Ccosto");
                break;

            case "txt_filtro_Documento_SubCcosto":
                TeclaEnterDocumentoUbicacion("txt_filtro_Documento_SubCcosto");
                break;

            case "txt_filtro_Documento_Moneda":
                TeclaEnterDocumentoUbicacion("txt_filtro_Documento_Moneda");
                break;
            case "txt_filtro_Documento_NotasDIAN":
                TeclaEnterDocumentoUbicacion("txt_filtro_Documento_NotasDIAN");
                break;
            case "txtDocumento_Referencia1":
                TeclaEnterDocumentoUbicacion("txtDocumento_Referencia1");
                break;
            case "txt_filtro_PuntoDeVenta_FormasPagoDIAN":
                TeclaEnterDocumentoUbicacion("txt_filtro_PuntoDeVenta_FormasPagoDIAN");
                break;
            case "txt_filtro_Documento_Cpto_Doc_Adicional":
                TeclaEnterDocumentoUbicacion("txt_filtro_Documento_Cpto_Doc_Adicional");
                break;
            case "txtDocumento_Fecha1":
                TeclaEnterDocumentoUbicacion("txtDocumento_Fecha1");
                break;
            case "txtDocumento_Fecha2":
                TeclaEnterDocumentoUbicacion("txtDocumento_Fecha2");
                break;
            case "txtDocumento_Fecha3":
                TeclaEnterDocumentoUbicacion("txtDocumento_Fecha3");
                break;
            case "txtDocumento_Fecha4":
                setTimeout(function () { $('#PuntoDeVenta_BtnGuardarDocumento').focus(); }, intervalo_cambio);
                break;
            default:
                //setTimeout(function () { $('#PuntoDeVenta_BtnGuardarDocumento').focus(); }, intervalo_cambio);
        }
    }

    //Valida el siguiente foco en el tab de ubicación
    function TeclaEnterDocumentoUbicacion(campo) {
        var intervalo_cambio = 100;
        switch (campo) {
            //Tab Ubicación 
            case "":

                if (configuracion_transaccion_documento.encabezado_maneja_sucursal) {
                    setTimeout(function () { $('#txt_filtro_Documento_Sucursal').focus(); }, intervalo_cambio);
                    break;
                }

                if (configuracion_transaccion_documento.encabezado_maneja_ccosto) {
                    setTimeout(function () { $('#txt_filtro_Documento_Ccosto').focus(); }, intervalo_cambio);
                    break;
                }

                if (configuracion_transaccion_documento.encabezado_maneja_subccosto) {
                    setTimeout(function () { $('#txt_filtro_Documento_SubCcosto').focus(); }, intervalo_cambio);
                    break;
                }

                if (configuracion_transaccion_documento.maneja_moneda) {
                    setTimeout(function () { $('#txt_filtro_Documento_Moneda').focus(); }, intervalo_cambio);
                    break;
                }
                if (configuracion_transaccion_documento.notas_dian) {
                    setTimeout(function () { $('#txt_filtro_Documento_NotasDIAN').focus(); }, intervalo_cambio);
                    break;
                }

                if (configuracion_transaccion_documento.formas_pago) {
                    setTimeout(function () { $('#txt_filtro_PuntoDeVenta_FormasPagoDIAN').focus(); }, intervalo_cambio);
                    break;
                }

                if (configuracion_transaccion_documento.concepto_adicional) {
                    setTimeout(function () { $('#txt_filtro_Documento_Cpto_Doc_Adicional').focus(); }, intervalo_cambio);
                    break;
                }
                if (configuracion_transaccion_documento.fechas_adicional) {
                    setTimeout(function () { $('input[accesskey="txtDocumento_Fecha1"]').focus(); }, intervalo_cambio);
                    break;
                }
            case "txt_filtro_Documento_Sucursal":
                if (configuracion_transaccion_documento.encabezado_maneja_ccosto) {
                    setTimeout(function () { $('#txt_filtro_Documento_Ccosto').focus(); }, intervalo_cambio);
                    break;
                }
                if (configuracion_transaccion_documento.encabezado_maneja_Subccosto) {
                    setTimeout(function () { $('#txt_filtro_Documento_SubCcosto').focus(); }, intervalo_cambio);
                    break;
                }
                if (configuracion_transaccion_documento.maneja_moneda) {
                    setTimeout(function () { $('#txt_filtro_Documento_Moneda').focus(); }, intervalo_cambio);
                    break;
                }
                if (configuracion_transaccion_documento.notas_dian) {
                    setTimeout(function () { $('#txt_filtro_Documento_NotasDIAN').focus(); }, intervalo_cambio);
                    break;
                }

                if (configuracion_transaccion_documento.encabezado_referencia1_maneja) {
                    setTimeout(function () { $('#txtDocumento_Referencia1_Index').focus(); }, intervalo_cambio);
                    break;
                }

                if (configuracion_transaccion_documento.formas_pago) {
                    setTimeout(function () { $('#txt_filtro_PuntoDeVenta_FormasPagoDIAN').focus(); }, intervalo_cambio);
                    break;
                }

                if (configuracion_transaccion_documento.concepto_adicional) {
                    setTimeout(function () { $('#txt_filtro_Documento_Cpto_Doc_Adicional').focus(); }, intervalo_cambio);
                    break;
                }
                if (configuracion_transaccion_documento.fechas_adicional) {
                    setTimeout(function () { $('input[accesskey="txtDocumento_Fecha1"]').focus(); }, intervalo_cambio);
                    break;
                }
                setTimeout(function () { $('#PuntoDeVenta_BtnGuardarDocumento').focus(); }, intervalo_cambio);
                break;
            case "txt_filtro_Documento_Ccosto":
                if (configuracion_transaccion_documento.encabezado_maneja_Subccosto) {
                    setTimeout(function () { $('#txt_filtro_Documento_SubCcosto').focus(); }, intervalo_cambio);
                    break;
                }
                if (configuracion_transaccion_documento.maneja_moneda) {
                    setTimeout(function () { $('#txt_filtro_Documento_Moneda').focus(); }, intervalo_cambio);
                    break;
                }
                if (configuracion_transaccion_documento.notas_dian) {
                    setTimeout(function () { $('#txt_filtro_Documento_NotasDIAN').focus(); }, intervalo_cambio);
                    break;
                }

                if (configuracion_transaccion_documento.encabezado_referencia1_maneja) {
                    setTimeout(function () { $('#txtDocumento_Referencia1_Index').focus(); }, intervalo_cambio);
                    break;
                }

                if (configuracion_transaccion_documento.formas_pago) {
                    setTimeout(function () { $('#txt_filtro_PuntoDeVenta_FormasPagoDIAN').focus(); }, intervalo_cambio);
                    break;
                }

                if (configuracion_transaccion_documento.concepto_adicional) {
                    setTimeout(function () { $('#txt_filtro_Documento_Cpto_Doc_Adicional').focus(); }, intervalo_cambio);
                    break;
                }
                if (configuracion_transaccion_documento.fechas_adicional) {
                    setTimeout(function () { $('input[accesskey="txtDocumento_Fecha1"]').focus(); }, intervalo_cambio);
                    break;
                }
                setTimeout(function () { $('#PuntoDeVenta_BtnGuardarDocumento').focus(); }, intervalo_cambio);
                break;
            case "txt_filtro_Documento_SubCcosto":
                if (configuracion_transaccion_documento.maneja_moneda) {
                    setTimeout(function () { $('#txt_filtro_Documento_Moneda').focus(); }, intervalo_cambio);
                    break;
                }
                if (configuracion_transaccion_documento.notas_dian) {
                    setTimeout(function () { $('#txt_filtro_Documento_NotasDIAN').focus(); }, intervalo_cambio);
                    break;
                }

                if (configuracion_transaccion_documento.encabezado_referencia1_maneja) {
                    setTimeout(function () { $('#txtDocumento_Referencia1_Index').focus(); }, intervalo_cambio);
                    break;
                }

                if (configuracion_transaccion_documento.formas_pago) {
                    setTimeout(function () { $('#txt_filtro_PuntoDeVenta_FormasPagoDIAN').focus(); }, intervalo_cambio);
                    break;
                }

                if (configuracion_transaccion_documento.concepto_adicional) {
                    setTimeout(function () { $('#txt_filtro_Documento_Cpto_Doc_Adicional').focus(); }, intervalo_cambio);
                    break;
                }
                if (configuracion_transaccion_documento.fechas_adicional) {
                    setTimeout(function () { $('input[accesskey="txtDocumento_Fecha1"]').focus(); }, intervalo_cambio);
                    break;
                }
                setTimeout(function () { $('#PuntoDeVenta_BtnGuardarDocumento').focus(); }, intervalo_cambio);
                break;
            case "txt_filtro_Documento_Moneda":
                if (configuracion_transaccion_documento.notas_dian) {
                    setTimeout(function () { $('#txt_filtro_Documento_NotasDIAN').focus(); }, intervalo_cambio);
                    break;
                }
                if (configuracion_transaccion_documento.encabezado_referencia1_maneja) {
                    setTimeout(function () { $('#txtDocumento_Referencia1_Index').focus(); }, intervalo_cambio);
                    break;
                }
                if (configuracion_transaccion_documento.formas_pago) {
                    setTimeout(function () { $('#txt_filtro_PuntoDeVenta_FormasPagoDIAN').focus(); }, intervalo_cambio);
                    break;
                }

                if (configuracion_transaccion_documento.concepto_adicional) {
                    setTimeout(function () { $('#txt_filtro_Documento_Cpto_Doc_Adicional').focus(); }, intervalo_cambio);
                    break;
                }
                if (configuracion_transaccion_documento.fechas_adicional) {
                    setTimeout(function () { $('input[accesskey="txtDocumento_Fecha1"]').focus(); }, intervalo_cambio);
                    break;
                }
                setTimeout(function () { $('#PuntoDeVenta_BtnGuardarDocumento').focus(); }, intervalo_cambio);
                break;
            case "txt_filtro_Documento_NotasDIAN":
                if (configuracion_transaccion_documento.encabezado_referencia1_maneja) {
                    setTimeout(function () { $('#txtDocumento_Referencia1_Index').focus(); }, intervalo_cambio);
                    break;
                }
                if (configuracion_transaccion_documento.concepto_adicional) {
                    setTimeout(function () { $('#txt_filtro_Documento_Cpto_Doc_Adicional').focus(); }, intervalo_cambio);
                    break;
                }
                if (configuracion_transaccion_documento.fechas_adicional) {
                    setTimeout(function () { $('input[accesskey="txtDocumento_Fecha1"]').focus(); }, intervalo_cambio);
                    break;
                }
                setTimeout(function () { $('#PuntoDeVenta_BtnGuardarDocumento').focus(); }, intervalo_cambio);
                break;

            case "txtDocumento_Referencia1":
                //if (configuracion_transaccion_documento.formas_pago) {
                //	setTimeout(function () { $('#txt_filtro_PuntoDeVenta_FormasPagoDIAN').focus(); }, intervalo_cambio);
                //	break;
                //}
                if (configuracion_transaccion_documento.concepto_adicional) {
                    setTimeout(function () { $('#txt_filtro_Documento_Cpto_Doc_Adicional').focus(); }, intervalo_cambio);
                    break;
                }
                if (configuracion_transaccion_documento.fechas_adicional) {
                    setTimeout(function () { $('input[accesskey="txtDocumento_Fecha1"]').focus(); }, intervalo_cambio);
                    break;
                }
                setTimeout(function () { $('#PuntoDeVenta_BtnGuardarDocumento').focus(); }, intervalo_cambio);
                break;

            case "txt_filtro_PuntoDeVenta_FormasPagoDIAN":
                if (configuracion_transaccion_documento.concepto_adicional) {
                    setTimeout(function () { $('#txt_filtro_Documento_Cpto_Doc_Adicional').focus(); }, intervalo_cambio);
                    break;
                }
                setTimeout(function () { $('#PuntoDeVenta_BtnGuardarDocumento').focus(); }, intervalo_cambio);
                break;

            case "txt_filtro_Documento_Cpto_Doc_Adicional":
                if (configuracion_transaccion_documento.fechas_adicional) {
                    setTimeout(function () { $('input[accesskey="txtDocumento_Fecha1"]').focus(); }, intervalo_cambio);
                    break;
                }
                setTimeout(function () { $('#PuntoDeVenta_BtnGuardarDocumento').focus(); }, intervalo_cambio);
                break;

            case "txtDocumento_Fecha1":
                if (configuracion_transaccion_documento.fechas_adicional) {
                    setTimeout(function () { $('input[accesskey="txtDocumento_Fecha2"]').focus(); }, intervalo_cambio);
                    break;
                }

            case "txtDocumento_Fecha2":
                if (configuracion_transaccion_documento.fechas_adicional) {
                    setTimeout(function () { $('input[accesskey="txtDocumento_Fecha3"]').focus(); }, intervalo_cambio);
                    break;
                }

            case "txtDocumento_Fecha3":
                if (configuracion_transaccion_documento.fechas_adicional) {
                    setTimeout(function () { $('input[accesskey="txtDocumento_Fecha4"]').focus(); }, intervalo_cambio);
                    break;
                }

            case "txtDocumento_Fecha4":
                setTimeout(function () { $('#PuntoDeVenta_BtnGuardarDocumento').focus(); }, intervalo_cambio);
                break;
            default:
                setTimeout(function () { $('#PuntoDeVenta_BtnGuardarDocumento').focus(); }, intervalo_cambio);
        }
    }

    //Tecla Enter Transacciones = Carga transacción
    $scope.TeclaEnterDocumentoTransaccionesCtrl = function (codigo_transaccion, documento) {

        if (Tecla_Enter_Transaccion) {

            // Enfocar campo Lista terceros
            //$('#txt_filtro_PuntoDeVenta_Tercero').focus();                                                           // REMOVED
            //$("#PuntoDeVenta_Tercero").dxLookup({ focus: true });                                                    // ADD
            //var listaDocumentoTercero = $("#PuntoDeVenta_Tercero").dxLookup("instance");
            //listaDocumentoTercero.focus();
            //var indexTransacciones = $("#PuntoDeVenta_Transaccion").dxLookup("instance").option().tabIndex;

            //envia_foco_al_siguiente_campo(indexTransacciones);

            //Validamos que la transacción no este vacia para ir a buscar la configuración
            if (codigo_transaccion != undefined && codigo_transaccion != "") {
                $('#txtPuntoDeVenta_Documento').val("");
                $("#txtPuntoDeVenta_DocumentoNew").dxNumberBox({ value: '' });
                txt_hgi_PuntoDeVenta_Documento = "";
                SrvTransacciones.ConsultarConfiguracion(codigo_transaccion).then(function (datos) {
                    if (datos.mensaje_control_rangos != "" && datos.mensaje_control_rangos != undefined) {
                        LoadSwalBasic('error', 'Notificación', datos.mensaje_control_rangos, 'btn btn-danger', 'Aceptar');
                    }

                    //Coloco el tab de General activo--se debe validar ya que aun tiene un pequeño detalle
                    $("#tabs_documento_Ubicacion").removeClass("active");
                    $("#tabs_documento_content_Ubicacion").removeClass("active");

                    // Desactivar tab Anexos
                    $("#tabs_documento_Anexos").removeClass("active");
                    $("#tabs_documento_content_Anexos").removeClass("active");

                    // Ocultar tab Anexos					
                    $("#tabs_documento_Anexos").css("display", "none");

                    // Limpiar dataGrid anexos
                    //ConsultarAnexos(codigo_transaccion, datos.ultimo_consecutivo);	// Por optimización, cambiar por la función de refresh()

                    $("#tabs_documento_General").addClass("active");
                    $("#tabs_documento_content_General").addClass("active");
                    $('#tabs_documento_General').click();
                    $('#txt_filtro_PuntoDeVenta_Tercero').focus();

                    $("#lblPuntoDeVenta_UltimoDocumento").text(datos.ultimo_consecutivo);
                    //Se valida si manesa control de consecutivo
                    documento_maneja_consecutivo = datos.maneja_consecutivo;
                    //if (datos.maneja_consecutivo) {
                    //$("#txtPuntoDeVenta_Documento").val(datos.ultimo_consecutivo + 1); //datos.ultimo_consecutivo
                    //txt_hgi_PuntoDeVenta_Documento = datos.ultimo_consecutivo + 1;
                    //}					

                    configuracion_transaccion_documento = datos;

                    PuntoDeVenta_LimpiarDocumento();

                    //Envia los datos de configuración al metodo que configura el documento según la trnasacción
                    ConfiguraDocumentoTransaccion(datos);

                    consecutivoProducto = 0;
                    ConsultarDetalleProductos("");

                    ////Edición del formulario desde la lista de documentos
                    //if (documento != "" && documento != undefined) {
                    //	txt_hgi_Documento_idSeguridad = documento.IdSeguridad;
                    //	txt_hgi_PuntoDeVenta_Documento = documento.IntDocumento;

                    //	$("#txtPuntoDeVenta_Documento").val(documento.IntDocumento);
                    //	try {
                    //		ConsultarDetalleProductos(documento);
                    //	} catch (e) { }
                    //	try {
                    //		LlenarEncabezado_Documento(documento);
                    //	} catch (e) { }
                    //}

                    //Configura los indices de los campos
                    PuntoDeVenta_OrdenarIndexCampos();

                    // Enfocar campo lista Terceros
                    //$('#txt_filtro_PuntoDeVenta_Tercero').focus();
                    //setTimeout(function () { $('#txt_filtro_PuntoDeVenta_Tercero').focus(); }, 1000);
                    var indexTransacciones = $("#PuntoDeVenta_Transaccion").dxLookup("instance").option().tabIndex;

                    envia_foco_al_siguiente_campo(indexTransacciones);
                    setTimeout(function () { envia_foco_al_siguiente_campo(indexTransacciones); }, 1000);

                    //$("#PuntoDeVenta_Tercero").dxLookup({ focus: true });
                    //var listaDocumentoTercero = $("#PuntoDeVenta_Tercero").dxLookup("instance");
                    //listaDocumentoTercero.focus();
                });
            }

            //setTimeout(function () { $('#txt_filtro_PuntoDeVenta_Tercero').focus(); }, 1000);
            //envia_foco_al_siguiente_campo(indexTransacciones);
        } else {
            //Se coloca nuevamente esta variable en true para que se pueda consultar la transacción
            Tecla_Enter_Transaccion = true;
        }
    }

    /**
     * Carga la configuración de una transacción por medio del código.
     * 
     * @param   {String}    codigo_transaccion - Código de la transacción
     * @author  Walter Rodriguez Castro
     */
    $scope.PuntoDeVenta_ObtenerConfiguracionTransaccion = function (codigo_transaccion) {
        // Consumir servicio para obtener la configuración de la transacción
        SrvTransacciones.ConsultarConfiguracion(codigo_transaccion).then(function (datos) {
            if (datos.mensaje_control_rangos != "" && datos.mensaje_control_rangos != undefined) {
                LoadSwalBasic('error', 'Notificación', datos.mensaje_control_rangos, 'btn btn-danger', 'Aceptar');
            }
            $("#lblPuntoDeVenta_UltimoDocumento").text(datos.ultimo_consecutivo);
            //Se valida si manesa control de consecutivo
            documento_maneja_consecutivo = datos.maneja_consecutivo;
            //if (datos.maneja_consecutivo) {
            //$("#txtPuntoDeVenta_Documento").val(datos.ultimo_consecutivo + 1); //datos.ultimo_consecutivo
            //txt_hgi_PuntoDeVenta_Documento = datos.ultimo_consecutivo + 1;
            //}					
                       
            configuracion_transaccion_documento = datos;

            if (configuracion_transaccion_documento.det_asume_cantidad == 0) {
                detalle_en_blanco.detalles[0].IntCantidad = 0
            }

            PuntoDeVenta_LimpiarDocumento();

            //Envia los datos de configuración al metodo que configura el documento según la trnasacción
            ConfiguraDocumentoTransaccion(datos);

            consecutivoProducto = 0;
            ConsultarDetalleProductos("");

            //Configura los indices de los campos
            PuntoDeVenta_OrdenarIndexCampos();

            // Enfocar campo lista Terceros
            //$('#txt_filtro_PuntoDeVenta_Tercero').focus();
            //setTimeout(function () { $('#txt_filtro_PuntoDeVenta_Tercero').focus(); }, 1000);
            //var indexTransacciones = $("#PuntoDeVenta_Transaccion").dxLookup("instance").option().tabIndex;

            //envia_foco_al_siguiente_campo(indexTransacciones);
            //setTimeout(function () { envia_foco_al_siguiente_campo(indexTransacciones); }, 1000);

            //$("#PuntoDeVenta_Tercero").dxLookup({ focus: true });
            //var listaDocumentoTercero = $("#PuntoDeVenta_Tercero").dxLookup("instance");
            //listaDocumentoTercero.focus();

            // Enfocar campo Documento
            //$('#txtPuntoDeVenta_Documento').focus();
            setTimeout(function () {
                PuntoDeVenta_Documento.focus();
            }, 1000);
        });
    }    

    // Función para actualizar índice campos gestión documento
    function PuntoDeVenta_OrdenarIndexCampos() {
        var intervalo_cambio = 100;

        // Valor inicial index
        var index = PuntoDeVenta_TabIndex + 3;

        // Transacciones
        Actualiza_TabIndex_PuntoDeVenta_Transaccion(index);
        index += 1;

        // Documento
        $("#txtPuntoDeVenta_DocumentoNew").dxNumberBox({ tabIndex: index });
        index += 1;

        // Fecha documento
        if (configuracion_transaccion_documento.fecha_doc) {
            $("#PuntoDeVenta_txtDocumento_Fecha").dxDateBox({ tabIndex: index });
            index += 1;
        }

        // Tercero
        Actualiza_TabIndex_PuntoDeVenta_Tercero(index);
        index += 1;

        // Vendedor
        if (configuracion_transaccion_documento.encabezado_maneja_Vendedor && configuracion_transaccion_documento.encabezado_maneja_VendedorUsuario == false) {
            Actualiza_TabIndex_PuntoDeVenta_Vendedor(index);
            index += 1;
        }

        // Bodega
        if (configuracion_transaccion_documento.encabezado_maneja_bodega) {
            Actualiza_TabIndex_PuntoDeVenta_Bodega(index);
            index += 1;
        }

        //// BodegaD
        //if (configuracion_transaccion_documento.encabezado_maneja_bodega_d) {
        //    Actualiza_TabIndex_PuntoDeVenta_Bodega_D(index);
        //    index += 1;
        //}

        // Parámetro 1 POS
        if (configuracion_transaccion_documento.parametro1) {
            $("#PuntoDeVenta_Parametro1").dxLookup({ tabIndex: index });
            index += 1;
        }

        // Cartera
        if (configuracion_transaccion_documento.encabezado_captura_cartera) {
            $("#PuntoDeVenta_Cartera").dxCheckBox({ tabIndex: index });
            index += 1;
        }

        //// Pedido
        //if (configuracion_transaccion_documento.encabezado_maneja_pedido) {
        //    Actualiza_TabIndex_Documento_Pedido(index);
        //    index += 1;
        //    ActivarF8Pedido();
        //}

        //// Transacción aúxiliar
        //if (configuracion_transaccion_documento.codigo_transaccion_aux) {
        //    Actualiza_TabIndex_Documento_transaccion_ref(index);
        //    index += 1;
        //}

        ////Documento referencia
        //if (configuracion_transaccion_documento.documento_referencia) {
        //    $("#txtDocumento_Referencia").dxNumberBox({ tabIndex: index });
        //    index += 1;
        //}

        //// Clase
        //if (configuracion_transaccion_documento.encabezado_maneja_clase) {
        //    Actualiza_TabIndex_Documento_CboDocumentoClase(index);
        //    index += 1;
        //}        

        // Fecha de vencimiento
        if (configuracion_transaccion_documento.fecha_vence) {
            $("#PuntoDeVenta_Fecha_Vence").dxDateBox({ tabIndex: index });
            index += 1;
        }

        ////plazo
        //if (configuracion_transaccion_documento.plazo_doc) {
        //    $("#txtDocumento_Plazo").dxNumberBox({ tabIndex: index });
        //    index += 1;
        //}

        //Descuento
        if (configuracion_transaccion_documento.descuento) {
            $("#PuntoDeVenta_Descuento").dxNumberBox({ tabIndex: index });
            index += 1;
        }

        // Pestaña Ubicación
        //// Sucursal
        //if (configuracion_transaccion_documento.encabezado_maneja_sucursal) {
        //    Actualiza_TabIndex_Documento_Sucursal(index);
        //    index += 1;
        //}
        //// Centro de Costo
        //if (configuracion_transaccion_documento.encabezado_maneja_ccosto) {
        //    Actualiza_TabIndex_Documento_Ccosto(index);
        //    index += 1;
        //}
        //// Subcentro de Costo
        //if (configuracion_transaccion_documento.encabezado_maneja_ccosto) {
        //    Actualiza_TabIndex_Documento_SubCcosto(index);
        //    index += 1;
        //}
        //// Moneda
        //if (configuracion_transaccion_documento.maneja_moneda) {
        //    Actualiza_TabIndex_Documento_Moneda(index);
        //    index += 1;
        //}
        //// Notas DIAN
        //if (configuracion_transaccion_documento.notas_dian) {
        //    Actualiza_TabIndex_Documento_NotasDIAN(index);
        //    index += 1;
        //}
        //// Referencia 1
        //if (configuracion_transaccion_documento.encabezado_referencia1_maneja) {
        //    $("#txtDocumento_Referencia1").dxTextBox({ tabIndex: index });
        //    index += 1;
        //}
        // Forma de pago
        if (configuracion_transaccion_documento.formas_pago) {
            Actualiza_TabIndex_PuntoDeVenta_FormasPagoDIAN(index);
            index += 1;
        }
        //// Concepto Doc. Adicional
        //if (configuracion_transaccion_documento.concepto_adicional) {
        //    Actualiza_TabIndex_Documento_Cpto_Doc_Adicional(index);
        //    index += 1;
        //}
        //// Fechas
        //if (configuracion_transaccion_documento.fechas_adicional) {
        //    $("#txtDocumento_Fecha1").dxDateBox({ tabIndex: index });
        //    index += 1;
        //    $("#txtDocumento_Fecha2").dxDateBox({ tabIndex: index });
        //    index += 1;
        //    $("#txtDocumento_Fecha3").dxDateBox({ tabIndex: index });
        //    index += 1;
        //    $("#txtDocumento_Fecha4").dxDateBox({ tabIndex: index });
        //    index += 1;
        //}

        // Botón Guardar
        $("#PuntoDeVenta_BtnGuardarDocumento").attr("tabindex", index);
    }

    function ActivarF8Pedido() {

        //$("#Documento_Pedido").dxLookup({
        //	onKeyDown: function (data) {
        //	console.log("F8 Pedido ", data);
        //		if (data.event.key == "F8") {
        //			LoadSwalConfirm('warning', 'Cargar Pedido', '¿Desea cargar el pedido ' + txt_hgi_Documento_Pedido + '?', 'btn btn-success', 'Aceptar', 'btn btn-danger', 'Cancelar', $rootScope.CargarPedido);
        //		}
        //	}
        //});

        //$("#txt_filtro_Documento_Pedido").off("keydown");
        $("#Documento_Pedido").keydown(function (data) {
            console.log("F8 Pedido ..");
            if (data.key == 'F8') {
                LoadSwalConfirm('warning', 'Cargar Pedido', '¿Desea cargar el pedido ' + txt_hgi_Documento_Pedido + '?', 'btn btn-success', 'Aceptar', 'btn btn-danger', 'Cancelar', $rootScope.CargarPedido);
            }
        });
    }

    $scope.PuntoDeVenta_AsignarUltimoDocumento = function () {
        // Asignar valor al campo documento
        //$("#txtPuntoDeVenta_Documento").val(configuracion_transaccion_documento.ultimo_consecutivo);
        $("#txtPuntoDeVenta_DocumentoNew").dxNumberBox({ value: configuracion_transaccion_documento.ultimo_consecutivo, max: configuracion_transaccion_documento.ultimo_consecutivo });

        // Enfocar campo Documento
        //$("#txtPuntoDeVenta_Documento").focus();
        PuntoDeVenta_Documento.focus();
    }

    //Tecla Enter Terceros
    $scope.TeclaEnterDocumentoTercerosCtrl = function (data) {

        /// Vendedor Usuario en Transacciones y Vendedor en el formulario Usuarios
        var datos_usuario = JSON.parse(sessionStorage.getItem("DatosUsuario"));
        if (txt_hgi_PuntoDeVenta_Transaccion != "") {

            SrvTransacciones.ConsultarPorCodigo(txt_hgi_PuntoDeVenta_Transaccion).then(function (datoss) {

                if (datoss.Datos.IntVendedorUsuario == "1") {
                    SrvUsuarios.ObtenerPorCodigo(datos_usuario[0].StrIdUsuario).then(function (datos) {
                        txt_hgi_PuntoDeVenta_Vendedor = datos.Datos.StrVendedor;
                        Set_PuntoDeVenta_Vendedor(datos.Datos.StrVendedor);
                        Bloquear_PuntoDeVenta_Vendedor();
                        Documento();
                    });
                } else if (data = "0" && txt_hgi_PuntoDeVenta_Documento == "" || txt_hgi_PuntoDeVenta_Documento == undefined || configuracion_transaccion_documento.encabezado_maneja_Vendedor == true) {
                    SrvTerceros.ObtenerIdentificacion(txt_hgi_PuntoDeVenta_Tercero).then(function (datosv) {
                        txt_hgi_PuntoDeVenta_Vendedor = datosv[0].StrVendedor;
                        Set_PuntoDeVenta_Vendedor(datosv[0].StrVendedor);
                        Documento();

                    });
                }

                function Documento() {
                    if (!txt_hgi_PuntoDeVenta_Documento == "") {
                        SrvDocumentos.ObtenerPorDocumento(txt_hgi_PuntoDeVenta_Transaccion, txt_hgi_PuntoDeVenta_Documento).then(function (datos) {
                            txt_hgi_PuntoDeVenta_Vendedor = datos.StrDVendedor;
                            Set_PuntoDeVenta_Vendedor(datos.StrDVendedor);
                        });
                    }
                }
            });

            //if (data != "0" && txt_hgi_PuntoDeVenta_Documento == "" || txt_hgi_PuntoDeVenta_Documento == undefined) {

            //	SrvTerceros.ObtenerIdentificacion(txt_hgi_PuntoDeVenta_Tercero).then(function (datosv) {
            //		txt_hgi_PuntoDeVenta_Vendedor = datosv[0].StrVendedor;
            //		Set_PuntoDeVenta_Vendedor(datosv[0].StrVendedor);
            //	});
            //}

            TeclaEnterDocumento("txt_filtro_PuntoDeVenta_Tercero");

            //if (configuracion_transaccion_documento.encabezado_maneja_bodega) {
            if ((txt_hgi_PuntoDeVenta_Bodega != "" && txt_hgi_PuntoDeVenta_Bodega != undefined) && (txt_hgi_PuntoDeVenta_Tercero != "" && txt_hgi_PuntoDeVenta_Tercero != undefined) && (txt_hgi_PuntoDeVenta_Transaccion != "" && txt_hgi_PuntoDeVenta_Transaccion != undefined)) {
                SrvDocumentos.ConsultarQrySaldoPedidos(txt_hgi_PuntoDeVenta_Bodega, txt_hgi_PuntoDeVenta_Tercero, configuracion_transaccion_documento.encabezado_pedido_transaccion).then(function (data) {
                    Actualiza_Maestro_Documento_Pedido(data);
                });
            }
            //}
        }

    }

    $scope.TeclaEnterDocumentoVendedorCtrl = function (data) {
        TeclaEnterDocumento("txt_filtro_PuntoDeVenta_Vendedor");
    }

    $scope.TeclaEnterDocumentoBodegaCtrl = function (data) {
        TeclaEnterDocumento("txt_filtro_PuntoDeVenta_Bodega");

        //if (configuracion_transaccion_documento.encabezado_maneja_bodega) {
        if ((txt_hgi_PuntoDeVenta_Bodega != "" && txt_hgi_PuntoDeVenta_Bodega != undefined) && (txt_hgi_PuntoDeVenta_Tercero != "" && txt_hgi_PuntoDeVenta_Tercero != undefined) && (txt_hgi_PuntoDeVenta_Transaccion != "" && txt_hgi_PuntoDeVenta_Transaccion != undefined)) {
            SrvDocumentos.ConsultarQrySaldoPedidos(txt_hgi_PuntoDeVenta_Bodega, txt_hgi_PuntoDeVenta_Tercero, configuracion_transaccion_documento.encabezado_pedido_transaccion).then(function (data) {
                Actualiza_Maestro_Documento_Pedido(data);
            });
        }
        //}
    }

    $scope.TeclaEnterDocumentoPedidoCtrl = function (data) {
        TeclaEnterDocumento("txt_filtro_Documento_Pedido");
    }

    //Tecla Enter Transacción aux
    $scope.TeclaEnterDocumentoTransaccionAuxCtrl = function (data) {
        TeclaEnterDocumento("txt_filtro_Documento_transaccion_ref");
    }

    $scope.TeclaEnterDocumentoMonedaCtrl = function (data) {
        TeclaEnterDocumento("txt_filtro_Documento_Moneda");
    }

    $scope.TeclaEnterDocumentoNotasDIANCtrl = function (data) {
        TeclaEnterDocumento("txt_filtro_Documento_NotasDIAN");
    }

    $scope.TeclaEnterDocumentoFormasPagoDIANCtrl = function (data) {
        TeclaEnterDocumento("txt_filtro_PuntoDeVenta_FormasPagoDIAN");
    }

    //Tecla enter en  Documento Cpto Doc Adicional
    $scope.TeclaEnterDocumento_Cpto_Doc_AdicionalCtrl = function (data) {
        TeclaEnterDocumento("txt_filtro_Documento_Cpto_Doc_Adicional");
    }

    //TeclaEnterDocumentoSucursal
    $scope.TeclaEnterDocumentoSucursalCtrl = function (data) {
        TeclaEnterDocumento("txt_filtro_Documento_Sucursal");
    }

    $scope.TeclaEnterCboDocumentoClaseCtrl = function (data) {
        TeclaEnterDocumento("txt_filtro_Documento_CboDocumentoClase");
    }


    $scope.TeclaEnterDocumentoCcostolCtrl = function (data) {
        TeclaEnterDocumento("txt_filtro_Documento_Ccosto");
    }

    $scope.TeclaEnterDocumentoSubCcostolCtrl = function (data) {
        TeclaEnterDocumento("txt_filtro_Documento_SubCcosto");
    }

    //Activa el tab de ubicación
    function ActivarTabUbicacion(tab) {
        $("#tabs_documento_General").removeClass("active");
        $("#tabs_documento_content_General").removeClass("active");
        $("#tabs_documento_Ubicacion").addClass("active");
        $("#tabs_documento_content_Ubicacion").addClass("active");
        $('#tabs_documento_Ubicacion').click();
    }

    //Activa el Tab General
    function PuntoDeVenta_ActivarTabGeneral(tab) {
        $("#tabs_documento_Ubicacion").removeClass("active");
        $("#tabs_documento_content_Ubicacion").removeClass("active");
        $("#tabs_documento_General").addClass("active");
        $("#tabs_documento_content_General").addClass("active");
        $('#tabs_documento_General').click();
    }

    var Tecla_Enter_Transaccion = true;

    $rootScope.EditarDocumento = function () {

        DocumentosIrAGestion();

        var id_doc_edit = sessionStorage.getItem("DocEdit");

        if (id_doc_edit != undefined && id_doc_edit != '') {
            SrvDocumentos.ObtenerPorIdSeguridad(id_doc_edit).then(function (doc) {

                CargarConfiguracionTransaccion(doc).then(function (documento) {
                    //Edición del formulario desde la lista de documentos
                    if (documento != "" && documento != undefined) {
                        txt_hgi_Documento_idSeguridad = documento.IdSeguridad;
                        txt_hgi_PuntoDeVenta_Documento = documento.IntDocumento;
                        //Se debe Validar si se va a colocar dentro del tecla enter del tercero
                        txt_hgi_PuntoDeVenta_Tercero = documento.StrTercero;
                        txt_hgi_PuntoDeVenta_Vendedor = documento.StrDVendedor;
                        txt_hgi_PuntoDeVenta_Parametro1 = documento.StrParametroDoc;
                        txt_hgi_PuntoDeVenta_Bodega = documento.IntBodega;
                        txt_hgi_PuntoDeVenta_Bodega_D = documento.IntBodegaDes;

                        $rootScope.PuntoDeVenta_ConsultarProductos();

                        $("#txtPuntoDeVenta_Documento").val(documento.IntDocumento);
                        $("#txtPuntoDeVenta_DocumentoNew").dxNumberBox({ value: documento.IntDocumento });
                        try {
                            ConsultarDetalleProductos(documento);
                        } catch (e) { }
                        try {
                            LlenarEncabezado_Documento(documento);
                        } catch (e) { }
                    }
                    try {
                        ValidaTopeUVT(doc.IntSubtotal);
                    } catch (e) { }
                    //Configura los indices de los campos
                    PuntoDeVenta_OrdenarIndexCampos();
                }, function (reason) {
                    console.log(reason); // Error!
                    Tecla_Enter_Transaccion = true;
                });
            });
        }

    };

    function CargarConfiguracionTransaccion(documento) {
        return new Promise(function (resolve, reject) {
            //SrvDocumentos.ObtenerPorIdSeguridad($routeParams.IdSeguridad).then(function (documento) {
            Tecla_Enter_Transaccion = false;
            Set_PuntoDeVenta_Transaccion(documento.IntTransaccion);
            txt_hgi_PuntoDeVenta_Transaccion = documento.IntTransaccion;
            var indexTransacciones = $("#PuntoDeVenta_Transaccion").dxLookup("instance").option().tabIndex;

            //Validamos que la transacción no este vacia para ir a buscar la configuración
            if (txt_hgi_PuntoDeVenta_Transaccion != undefined && txt_hgi_PuntoDeVenta_Transaccion != "") {
                $('#txtPuntoDeVenta_Documento').val("");
                $("#txtPuntoDeVenta_DocumentoNew").dxNumberBox({ value: '' });
                txt_hgi_PuntoDeVenta_Documento = "";
                SrvTransacciones.ConsultarConfiguracion(txt_hgi_PuntoDeVenta_Transaccion).then(function (datos) {
                    //Coloco el tab de General activo--se debe validar ya que aun tiene un pequeño detalle
                    $("#tabs_documento_Ubicacion").removeClass("active");
                    $("#tabs_documento_content_Ubicacion").removeClass("active");

                    $("#tabs_documento_General").addClass("active");
                    $("#tabs_documento_content_General").addClass("active");
                    $('#tabs_documento_General').click();

                    //$('#txt_filtro_PuntoDeVenta_Tercero').focus();
                    envia_foco_al_siguiente_campo(indexTransacciones);

                    $("#lblPuntoDeVenta_UltimoDocumento").text(datos.ultimo_consecutivo);
                    //Se valida si manesa control de consecutivo
                    documento_maneja_consecutivo = datos.maneja_consecutivo;
                    //if (datos.maneja_consecutivo) {
                    //$("#txtPuntoDeVenta_Documento").val(datos.ultimo_consecutivo + 1); //datos.ultimo_consecutivo
                    //txt_hgi_PuntoDeVenta_Documento = datos.ultimo_consecutivo + 1;
                    //}

                    configuracion_transaccion_documento = datos;

                    PuntoDeVenta_LimpiarDocumento();

                    //Envia los datos de configuración al metodo que configura el documento según la trnasacción
                    ConfiguraDocumentoTransaccion(datos);

                    consecutivoProducto = 0;
                    ConsultarDetalleProductos("");

                    resolve(documento);
                });
            }

            //setTimeout(function () { $('#txt_filtro_PuntoDeVenta_Tercero').focus(); }, 1000);


            envia_foco_al_siguiente_campo(indexTransacciones);

            //});
        });
    }

    $rootScope.ActualizarCantidadMaxima = function (index, cantidad) {
        if (configuracion_transaccion_documento.control_existencias > 0 && configuracion_transaccion_documento.det_valida_cantidad) { //Bloquea y Alerta
            if (cantidad != undefined) {
                $('#txtDocumento_Detalle_Cantidad_' + index).dxNumberBox().dxValidator({
                    validationGroup: "ValidarGestionDocumentoDetalle_" + index,
                    validationRules: [{
                        type: "numeric",
                        message: "El campo debe ser numerico"
                    }, {
                        type: "range",
                        min: configuracion_transaccion_documento.det_cantidad_minima,
                        message: "La cantidad minima es " + configuracion_transaccion_documento.det_cantidad_minima
                    },
                    {
                        type: "range",
                        min: 1,
                        message: "Debe indicar la cantidad del producto"
                    },
                    {
                        type: "range",
                        max: cantidad,
                        message: "Saldo Inexistente"
                    }
                    ]
                });

                if (configuracion_transaccion_documento.control_existencias == 1) {//Alerta
                    if ($("#txtDocumento_Detalle_Cantidad_" + index).dxNumberBox("instance").option().value > cantidad) {
                        DevExpress.ui.notify("Cantidad Inexistente", 'warning', 3000);
                    }
                }
                if (configuracion_transaccion_documento.control_existencias == 2) {//Bloqueo
                    if ($("#txtDocumento_Detalle_Cantidad_" + index).dxNumberBox("instance").option().value > cantidad) {
                        DevExpress.ui.notify("Cantidad Inexistente", 'error', 3000);
                    }
                }
            }
        }
    }

    $rootScope.validaExistencia = function (Producto, index) {
        if (configuracion_transaccion_documento.existencia || configuracion_transaccion_documento.det_valida_cantidad) {
            if (Producto != "") {
                imagen_de_carga = false;
                SrvProductos.ConsultarExistencia(Producto, txt_hgi_PuntoDeVenta_Bodega).then(function (data) {
                    var existencia = (data == undefined) ? '' : data;
                    $("#lblPuntoDeVenta_existencia").text("Existencia: " + existencia);
                    $rootScope.ActualizarCantidadMaxima(index, data);
                });
            } else {
                $("#lblPuntoDeVenta_existencia").text("Existencia");
            }
        } else {
            $("#lblPuntoDeVenta_existencia").text("");
        }


        if (configuracion_transaccion_documento.det_capturar_costo || configuracion_transaccion_documento.det_mostrar_costo || configuracion_transaccion_documento.det_costo_precio_unitario) {
            if (Producto != "") {
                imagen_de_carga = false;
                SrvProductos.ConsultarCosto(Producto, txt_hgi_PuntoDeVenta_Bodega).then(function (costo) {
                    try {
                        var cantidad_productos = $('#txtDocumento_Detalle_Cantidad_' + index).dxNumberBox("instance").option().value;

                        if (detalle_documento_actual.IdSeguridad == "" || detalle_documento_actual.IdSeguridad == undefined) {
                            $('#txtDocumento_Detalle_VrCosto_' + index).dxNumberBox({ value: (costo * cantidad_productos) });
                            if (configuracion_transaccion_documento.det_costo_precio_unitario) {
                                $('#txtDocumento_Detalle_ValorUnitario_' + index).dxNumberBox({ value: costo });
                            }
                        }
                    } catch (e) {
                        console.log("sendRequest: ", e);
                    }
                });
            }
        }



    }

    var sendRequest = function (options, n) {
        //var d = $.Deferred();

        try {
            if (configuracion_transaccion_documento.control_costo > 0 || valida_precio_minimo == true) {
                var fecha_doc = $("#PuntoDeVenta_txtDocumento_Fecha").dxDateBox("instance").option().value;
                imagen_de_carga = false;
                SrvDocumentos.ValidaVlrUnitario(txt_hgi_PuntoDeVenta_Transaccion, options.data.StrProducto, '0', txt_hgi_PuntoDeVenta_Tercero, fecha_doc, n.value).then(function (data) {
                    if (data.Resultado > 0) {

                        var index = options.rowIndex + 1;
                        $('#txtDocumento_Detalle_ValorUnitario_' + index).dxNumberBox().dxValidator({
                            validationGroup: "ValidarGestionDocumentoDetalle_" + index,
                            validationRules: [
                            {
                                type: "range",
                                max: n.value - 1,
                                message: data.Mensaje
                            },
                            ]
                        });
                        if (data.Resultado == 1) {//Alerta de precio por debajo del Costo o por debajo del precio
                            DevExpress.ui.notify(data.Mensaje, 'warning', 3000);
                        }

                    } else {

                        var index = options.rowIndex + 1;
                        $('#txtDocumento_Detalle_ValorUnitario_' + index).dxNumberBox().dxValidator({
                            validationGroup: "ValidarGestionDocumentoDetalle_" + index,
                            validationRules: [
                            {
                                type: "range",
                                max: n.value + 1,
                                message: data.Mensaje
                            },
                            ]
                        });

                    }
                });
            }
        } catch (e) {
        }

    }

    $rootScope.validaCosto = function (Producto, Precio, index) {
        if (configuracion_transaccion_documento.control_costo > 0 || configuracion_transaccion_documento.preciominimo > 0) {
            if (Producto != "") {

                //transaccion, producto, bodega, tercero, fecha, valor_unitario
                var fecha_doc = $("#PuntoDeVenta_txtDocumento_Fecha").dxDateBox("instance").option().value;
                SrvDocumentos.ValidaVlrUnitario(txt_hgi_PuntoDeVenta_Transaccion, Producto, '0', txt_hgi_PuntoDeVenta_Tercero, fecha_doc, Precio).then(function (data) {
                    //$("#lblPuntoDeVenta_existencia").text("Existencia: " + data);
                    //$rootScope.ActualizarPrecioMinimo(index);					
                    return false;
                });
            }
        }
    }

    $rootScope.ActualizarPrecioMinimo = function (index) {
        if (configuracion_transaccion_documento.control_costo > 0 || configuracion_transaccion_documento.valida_precio_minimo > 0) {
            $('#txtDocumento_Detalle_ValorUnitario_' + index).dxNumberBox().dxValidator({
                validationGroup: "ValidarGestionDocumentoDetalle_" + index,
            }).dxValidator({
                validationGroup: "ValidarGestionDocumentoDetalle_" + consecutivoProducto,
            }).dxValidator({
                validationGroup: "ValidarGestionDocumentoDetalle_" + consecutivoProducto,
                validationRules: [{
                    type: "numeric",
                    message: "El campo debe ser numerico"
                }, {
                    type: "range",
                    min: configuracion_transaccion_documento.det_cantidad_minima,
                    message: "El valor minimo debe ser cero "
                }]
            }).appendTo(container);

            //if (configuracion_transaccion_documento.control_costo == 1) {//Alerta
            //	if ($("#txtDocumento_Detalle_Cantidad_" + index).dxNumberBox("instance").option().value > cantidad) {
            //		DevExpress.ui.notify("Cantidad Inexistente", 'warning', 3000);
            //	}
            //}
            //if (configuracion_transaccion_documento.control_costo == 2) {//Bloqueo
            //	if ($("#txtDocumento_Detalle_Cantidad_" + index).dxNumberBox("instance").option().value > cantidad) {
            //		DevExpress.ui.notify("Cantidad Inexistente", 'error', 3000);
            //	}
            //}
        }
    }

    $scope.TeclaEnterDocumentoTransaccionesPedidosCtrl = function (codigo_transaccion) {

        if ((codigo_transaccion != "" && codigo_transaccion != undefined) && configuracion_transaccion_documento.encabezado_maneja_pedido) {
            imagen_de_carga = false;
            SrvTransacciones.ConsultarDocumentoConsecutivo(codigo_transaccion).then(function (ultimo_consecutivo) {
                $("#Documento_Inicial_Pedido").dxNumberBox({
                    value: ultimo_consecutivo
                });
            });
        }
    }

    $scope.TeclaEnterDocumentoTransaccionesCargaCtrl = function (codigo_transaccion) {
        if ((codigo_transaccion != "" && codigo_transaccion != undefined) && configuracion_transaccion_documento.encabezado_maneja_pedido) {
            imagen_de_carga = false;
            SrvTransacciones.ConsultarDocumentoConsecutivo(codigo_transaccion).then(function (ultimo_consecutivo) {
                $("#PuntoDeVenta_ModalCargarDocumento_Documento").dxNumberBox({  value: ultimo_consecutivo });
            });
        }
    }

    //SrvComboTabla.ObtenerFiltro({
    //	Titulo: "Transacción",
    //	Nombre: 'Documento_Transaccion_Pedido',
    //	ValidarVacio: true,
    //	index: 2000,
    //	LargoCodigo: 3,
    //	LargoTexto: 9,
    //	Nombre_Function: "TeclaEnterDocumentoTransaccionesPedidos();",
    //	Grupo_Validacion: "ValidarGestionDocumentoPedido"
    //}).then(function (Datos) {
    //	$scope.Documento_Transaccion_Pedido = Datos;
    //});

    // Transacción pedido
    CargarListaLookup("/api/Transacciones/ObtenerLista", "Documento_Transaccion_Pedido", "Transacción", "IntIdTransaccion", "StrDescripcion", 2000);
    $("#Documento_Transaccion_Pedido").dxLookup({
        tabIndex: 2000,
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (e) {
            // A function that is executed after slecct is changed.			
            txt_hgi_Documento_Transaccion_Pedido = e.value;
            var indexTransPedido = $("#Documento_Transaccion_Pedido").dxLookup("instance").option().tabIndex;

            if (txt_hgi_Documento_Transaccion_Pedido == undefined || txt_hgi_Documento_Transaccion_Pedido == '') {

                // Limpiar campos modal
                Set_Documento_Transaccion_Pedido("");
                $("#Documento_Inicial_Pedido").dxNumberBox({ value: 0 });

                // Enfocar campo Transacción pedido
                indexTransPedido = indexTransPedido - 1;
                envia_foco_al_siguiente_campo(indexTransPedido);
            } else {
                $scope.TeclaEnterDocumentoTransaccionesPedidosCtrl(txt_hgi_Documento_Transaccion_Pedido);

                // Enfocar siguiente campo
                envia_foco_al_siguiente_campo(indexTransPedido);
            }
        },
    }).dxValidator({
        validationGroup: ValidarGestionDocumentoPedido,
        validationRules: [{
            type: "required",
            message: "Debe seleccionar la transacción del Pedido"
        }]
    });

    // Documento inicial
    $("#Documento_Inicial_Pedido").dxNumberBox({
        value: 0,
        tabIndex: 2001,
        inputAttr: {
            style: "text-align:right;",
        }
    }).dxValidator({
        validationGroup: ValidarGestionDocumentoPedido,
        validationRules: [{
            type: "required",
            message: "Documento Requerido"
        }, {
            type: "range",
            min: 0,
            message: "Documento no Valido"
        }]
    });

    $("#Btn_Documento_Pedido_Aceptar").dxButton({
        text: "Aceptar",
        type: "success",
        tabIndex: 2002,
        validationGroup: ValidarGestionDocumentoPedido,
        onClick: function (e) {


            //Proceso de Pedido
            try {
                var result = e.validationGroup.validate();
                if (result.isValid) {
                    if (configuracion_transaccion_documento.encabezado_maneja_pedido) {
                        var documento = $('#Documento_Inicial_Pedido').dxNumberBox("instance").option().value;
                        LoadSwalConfirm('warning', 'Cargar Pedido', '¿Desea cargar el pedido ' + documento + '?', 'btn btn-success', 'Aceptar', 'btn btn-danger', 'Cancelar', $rootScope.CargarEncabezadoPedido);
                        cerrarModal('modal_Documento_Pedidos');
                    }
                }
            } catch (e) {

            }


        },

    });

    $("#Btn_Documento_Pedido_Cancelar").dxButton({
        text: "Cancelar",
        type: "danger",
        tabIndex: 2003,
        validationGroup: ValidarGestionDocumentoPedido,
        onClick: function (e) {
            // Cerrar modal Cargar pedido
            cerrarModal('modal_Documento_Pedidos');

            // Enfocar campo Documento
            PuntoDeVenta_Documento.focus();
        },
    });

    // Obtener tab index para el modal de Cargar documento
    let PuntoDeVenta_modalCargarDocumento_Index = codPermiso_PuntoDeVenta + "01";
    PuntoDeVenta_modalCargarDocumento_Index = parseInt(PuntoDeVenta_modalCargarDocumento_Index);

    // Cargar lista de transacciones
    CargarListaLookup("/api/Transacciones/ObtenerLista?transaccion_tipo_pos=true", "PuntoDeVenta_ModalCargarDocumento_Transaccion", "Transacción", "IntIdTransaccion", "StrDescripcion", PuntoDeVenta_modalCargarDocumento_Index);

    // Mostrar campo Documento
    $("#PuntoDeVenta_ModalCargarDocumento_Documento").dxNumberBox({
        value: 0,
        tabIndex: PuntoDeVenta_modalCargarDocumento_Index + 1,
        inputAttr: {
            style: "text-align: right;",
        }
    }).dxValidator({
        validationGroup: ValidarGestionDocumentoPedido,
        validationRules: [{
            type: "required",
            message: "Documento requerido"
        }, {
            type: "range",
            min: 0,
            message: "Documento no válido"
        }]
    });

    // Botón para cerrar modal Cargar documento
    $("#PuntoDeVenta_ModalCargarDocumento_BtnAceptar").dxButton({
        text: "Aceptar",
        type: "success",
        tabIndex: PuntoDeVenta_modalCargarDocumento_Index + 2,
        validationGroup: ValidarGestionDocumentoPedido,
        onClick: function (e) {
            // Proceso Cargar documento F8
            try {
                if (configuracion_transaccion_documento.encabezado_carga_documento_F8) {
                    var documento = $('#PuntoDeVenta_ModalCargarDocumento_Documento').dxNumberBox("instance").option().value;
                    LoadSwalConfirm('warning', 'Cargar Documento', '¿Desea cargar el documento ' + documento + '?', 'btn btn-success', 'Aceptar', 'btn btn-danger', 'Cancelar', $rootScope.PuntoDeVenta_CargarDocumentoF8);
                    cerrarModal('PuntoDeVenta_ModalCargarDocumento');
                }
            } catch (e) { }
        },
    });

    // Botón para cerrar modal Cargar documento
    $("#PuntoDeVenta_ModalCargarDocumento_BtnCancelar").dxButton({
        text: "Cancelar",
        type: "danger",
        tabIndex: PuntoDeVenta_modalCargarDocumento_Index + 3,
        validationGroup: ValidarGestionDocumentoPedido,
        onClick: function (e) {
            // Cerrar modal Cargar documento
            cerrarModal('PuntoDeVenta_ModalCargarDocumento');

            // Enfocar campo Documento
            PuntoDeVenta_Documento.focus();
        },
    });

    /**
     * Grid Pagos del documento
     */
    // Consulta y muestra grid con lista de pagos por documento
    function ConsultarPagosDocumentoPOS(txt_hgi_PuntoDeVenta_Transaccion, txt_hgi_PuntoDeVenta_Documento) {
        // DATOS QUEMADO: Se debe validar los permisos
        //data.habilitar_documento = true;
        //data.Ingresar = true;
        //data.Editar = true;
        //data.Eliminar = true;

        //// Obtener permnisos
        //Agregar = data.Ingresar;
        //Editar = data.Editar;
        //Eliminar = data.Eliminar;

        // Cargar grid
        let PuntoDeVenta_ModalPagoDocumento_gridMovimientos = $("#PuntoDeVenta_ModalPagoDocumento_gridMovimientos").dxDataGrid({
            dataSource: DevExpress.data.AspNet.createStore({
                key: 'IdSeguridad',
                loadUrl: sessionStorage.getItem("RutaServicios") + 'api/Documentos/ConsultarPorDocumentoPagoPosNew?codigo_transaccion=' + txt_hgi_PuntoDeVenta_Transaccion + '&codigo_documento=' + txt_hgi_PuntoDeVenta_Documento + '&valida_permiso=false',
                insertUrl: sessionStorage.getItem("RutaServicios") + 'api/DocumentosPago/InsertarNew?transaccion=' + txt_hgi_PuntoDeVenta_Transaccion + '&documento=' + txt_hgi_PuntoDeVenta_Documento + '&valida_permiso=false',
                updateUrl: sessionStorage.getItem("RutaServicios") + 'api/DocumentosPago/ActualizarNew',
                deleteUrl: sessionStorage.getItem("RutaServicios") + 'api/DocumentosPago/EliminarPagoPosNew',
                onBeforeSend: function (method, ajaxOptions) {
                    //ajaxOptions.data.filter = "['StrProducto','" + idProducto + "']"
                    ajaxOptions.headers = {
                        'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                    };
                },
                reshapeOnPush: true
            }),
            sorting: {
                mode: 'multiple',
            },
            scrolling: {
                mode: 'virtual',
            },
            keyboardNavigation: {
                enabled: true,
                enterKeyAction: 'startEdit',
                enterKeyDirection: 'row',
                editOnKeyPress: true,
            },
            editing: {
                //mode: "row",
                mode: "batch",
                newRowPosition: 'last',
                startEditAction: 'dblClick',
                allowUpdating: true,
                allowAdding: true,
                allowDeleting: true,
                useIcons: true,
                "texts": {
                    addRow: "Agregar pago",
                    cancelAllChanges: "Descartar cambios",
                    cancelRowChanges: "Cancelar",
                    confirmDeleteMessage: "¿Está seguro que quiere eliminar este registro?",
                    deleteRow: "Eliminar",
                    editRow: "Editar",
                    saveAllChanges: "Guardar cambios",
                    saveRowChanges: "Guardar",
                    undeleteRow: "Recuperar",
                    validationCancelChanges: "Cancelar cambios"
                },
            },
            rowAlternationEnabled: true,
            showRowLines: true,
            showColumnLines: true,
            showBorders: true,
            focusedRowEnabled: true,
            // PUEDE SERVIR PARA AGREGAR NUEVA FILA SI LA ÚLTIMA NO HAY / QUE CUANDO LLEGUE AL ÚLTIMO CAMPO, PASE A LA SIGUIENTE FILA SI NO ES LA VACÍA
            //onFocusedRowChanging(e) {
            //    const rowsCount = e.component.getVisibleRows().length;
            //    const pageCount = e.component.pageCount();
            //    const pageIndex = e.component.pageIndex();
            //    const key = e.event && e.event.key;

            //    if (key && e.prevRowIndex === e.newRowIndex) {
            //        if (e.newRowIndex === rowsCount - 1 && pageIndex < pageCount - 1) {
            //            e.component.pageIndex(pageIndex + 1).done(() => {
            //                e.component.option('focusedRowIndex', 0);
            //            });
            //        } else if (e.newRowIndex === 0 && pageIndex > 0) {
            //            e.component.pageIndex(pageIndex - 1).done(() => {
            //                e.component.option('focusedRowIndex', rowsCount - 1);
            //            });
            //        }
            //    }
            //},
            //onFocusedRowChanged(e) {
            //    const taskItem = getTaskDataItem(e.row);
            //    const focusedRowKey = e.component.option('focusedRowKey');
            //    $('#taskSubject').html(taskItem.subject);
            //    $('#taskDetails').html(taskItem.description);
            //    $('#taskStatus').html(taskItem.status);
            //    $('#taskProgress').text(taskItem.progress);
            //    $('#taskId').dxNumberBox('instance').option('value', focusedRowKey);
            //},
            keyExpr: 'IdSeguridad',
            //focusedRowKey: 0,
            key: ["IdSeguridad"],
            filterRow: {
                visible: true,
                //applyFilter: "auto"
            },
            headerFilter: {
                visible: true
            },
            //onContentReady: function (e) {
            //    console.log(e);                
            //    //setTimeout(function () {
            //    //    //$("#txtDocumento_Detalle_Boton_" + (options.row.rowIndex + 1)).hide();                    
            //    //    // Agregar fila vacía
            //    //    //$("#PuntoDeVenta_ModalPagoDocumento_gridMovimientos").dxDataGrid("instance").addRow();
            //    //    PuntoDeVenta_ModalPagoDocumento_gridMovimientos.addRow();    
            //    //    // Enfocar línea vacía
            //    //    PuntoDeVenta_ModalPagoDocumento_gridMovimientos.option('focusedRowKey', "");
            //    //}, 200);
            //},
            // Insertado
            onRowInserted: function (e) {
                // Mostrar mensaje
                DevExpress.ui.notify("Registro guardado exitosamente.", 'success', 3000);
            },
            // Actualizando
            //onRowUpdating: function (e) {
            //    // Agregar datos al grid
            //    if (e.newData.IntEstado != undefined) {
            //        if (e.newData.IntEstado != true) {
            //            e.newData.IntEstado = 0;
            //        } else {
            //            e.newData.IntEstado = 1;
            //        }
            //    }
            //},
            //Actualizado
            onRowUpdated: function (e) {
                // Mostrar mensaje
                DevExpress.ui.notify("Registro actualizado exitosamente.", 'success', 3000);
            },
            // Eliminado
            onRowRemoved: function (e) {
                // Mostrar mensaje
                DevExpress.ui.notify("Registro eliminado exitosamente.", 'success', 3000);                
            },
            //onEditorPreparing: function (e) {
            //    if (e.parentType === 'dataRow' && e.dataField === 'StrUnidad') {
            //        if (!e.row.isNewRow)
            //            e.editorOptions.disabled = true;
            //    }
            //},
            //onInitNewRow: function(e) {
            //    //e.data.hireDate = new Date();
            //    //e.promise = getDefaultData().done(function(data) {
            //    //    e.data.ID = data.ID;
            //    //    e.data.position = data.Position;
            //    //});
            //    setTimeout(function () {
            //        //$("#txtDocumento_Detalle_Boton_" + (options.row.rowIndex + 1)).hide();
            //        // Enfocar línea vacía
            //        PuntoDeVenta_ModalPagoDocumento_gridMovimientos.option('focusedRowKey', "");
            //    }, 200);
            //},
            onToolbarPreparing: function (e) {
                var dataGrid = e.component;

                e.toolbarOptions.items.unshift({
                    location: "after",
                    widget: "dxButton",
                    options: {
                        icon: "refresh", elementAttr: { title: "Actualizar" },
                        onClick: function () {
                            // Refrescar grid
                            PuntoDeVenta_ModalPagoDocumento_gridMovimientos.refresh();
                        }
                    }
                })
            },
            columns: [
                // ID de seguridad
                {
                    caption: "ID de seguridad",
                    dataField: "IdSeguridad",
                    //width: 0,
                    visible: false,
                    allowEditing: false,
                    allowFiltering: false,
                    allowSorting: false,
                    //disabled: true,
                },
                // Consecutivo
                {
                    caption: 'ID',
                    width: 30,
                    visible: true,
                    allowEditing: false,
                    allowFiltering: false,
                    allowSorting: false,
                    alignment: 'center',
                    disabled: true,
                    cellTemplate: function (container, options) {
                        consecutivoPagoPos = (options.row.rowIndex + 1);
                        $('<div style="text-align: center;">').append($('<span>' + consecutivoPagoPos + '</span>')).appendTo(container);
                    },
                },
                // Forma de pago
                {
                    dataField: 'IntForPago',
                    caption: 'Forma de pago',
                    //allowFiltering: false,
                    //allowSorting: false,
                    //disabled: !data.habilitar_documento,
                    disabled: false,
                    lookup: {
                        dataSource: DevExpress.data.AspNet.createStore({
                            key: 'IntIdFormaPago',
                            loadUrl: sessionStorage.getItem("RutaServicios") + '/api/FormasPago/ConsultarNew?valida_permiso=false',
                            onBeforeSend(method, ajaxOptions) {
                                ajaxOptions.headers = {
                                    'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                                };
                            },
                        }),
                        valueExpr: 'IntIdFormaPago',
                        displayExpr: 'StrDescripcion',
                        searchExpr: ['IntIdFormaPago', 'StrDescripcion'],
                    },
                    validationRules: [{
                        type: 'required',
                        message: 'Campo requerido',
                    }],
                },
                // Banco
                {
                    dataField: 'StrBanco',
                    caption: 'Banco',
                    //disabled: !data.habilitar_documento,
                    disabled: false,
                    visible: configuracion_transaccion_documento.banco_en_pos,
                    lookup: {
                        dataSource: DevExpress.data.AspNet.createStore({
                            key: 'StrIdBanco',
                            loadUrl: sessionStorage.getItem("RutaServicios") + '/api/Bancos/ConsultarNew?valida_permiso=false',
                            onBeforeSend(method, ajaxOptions) {
                                ajaxOptions.headers = {
                                    'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                                };
                            },
                        }),
                        valueExpr: 'StrIdBanco',
                        displayExpr: 'StrDescripcion',
                        searchExpr: ['StrIdBanco', 'StrDescripcion'],
                    },
                    validationRules: [{
                        type: 'required',
                        message: 'Campo requerido',
                    }],
                },
                // Documento de referencia
                {
                    dataField: 'StrDocref',
                    caption: 'Documento de referencia',
                    dataType: 'number',
                    validationRules: [
                        {
                            type: 'required',
                            message: 'Campo requerido',
                        },
                        {
                            type: "stringLength",
                            max: 50,
                            message: "El documento no puede superar los 50 caractéres"
                        }
                    ],
                },
                // Observaciones
                {
                    dataField: 'StrObservaciones',
                    caption: 'Observaciones',
                    dataType: 'string',
                },
                // Valor
                {
                    caption: 'Valor',
                    dataField: 'IntValor',
                    //dataType: 'number',
                    format: {
                        type: "fixedPoint",
                        precision: ptro_gen_valor_decimales,
                    },
                    editorOptions: {
                        format: {
                            type: "fixedPoint",
                            precision: ptro_gen_valor_decimales,
                        }
                    },
                    validationRules: [
                        {
                            type: 'required',
                            message: 'Campo requerido',
                        },
                        {
                            type: "numeric",
                            message: "El campo debe ser numérico"
                        }
                    ]
                },
            ]
        }).dxDataGrid('instance');

        // Agregar fila vacía
        //$("#PuntoDeVenta_ModalPagoDocumento_gridMovimientos").dxDataGrid("instance").addRow();
        //PuntoDeVenta_ModalPagoDocumento_gridMovimientos.addRow();
    
        //setTimeout(function () {
        //    // Enfocar línea vacía
        //    PuntoDeVenta_ModalPagoDocumento_gridMovimientos.option('focusedRowKey', "");
        //}, 500);        
        
        // Agregar nueva fila y enfocarla
        $('#PuntoDeVenta_ModalPagoDocumento_gridMovimientos .dx-datagrid-header-panel .dx-toolbar-item .dx-icon-edit-button-addrow').click();
    }

    // Función para mostrar y cargar datos al grid de pagos
    function ConsultarDocumentosPagoPos(data) {

        valor_cambio = $('#PuntoDeVenta_Total').dxNumberBox("instance").option().value * -1;

        data.habilitar_documento = true;

        if (data == undefined || data == "") {
            DocumentosPagosPos_Storage = detalle_pagoPos_en_blanco.pago;
        } else {
            DocumentosPagosPos_Storage = data.pago;
            valor_cambio = data.Cambio;
        }

        //AlmacenDocumentosPagosPos = new DevExpress.data.ArrayStore({
        //    key: "IdSeguridad",
        //    data: DocumentosPagosPos_Storage
        //});

        //consecutivoPagoPos = 0;

        ////Cargar Grid Movimiento Bancario
        //$("#PuntoDeVenta_ModalPagoDocumento_gridMovimientosDEL").dxDataGrid({
        //    dataSource: {
        //        store: AlmacenDocumentosPagosPos,
        //        reshapeOnPush: true
        //    },
        //    columnFixing: {
        //        enabled: true
        //    },
        //    focusedRowEnabled: true,
        //    columnAutoWidth: true,
        //    rowAlternationEnabled: true,
        //    showRowLines: true,
        //    showColumnLines: true,
        //    showBorders: true,
        //    scrolling: {
        //        mode: "virtual"
        //    },
        //    onFocusedCellChanging: function (e) {
        //        var registro_anterior = e.prevRowIndex + 1;
        //        var registro_actual = e.newRowIndex + 1;
        //        if (registro_anterior != registro_actual) {
        //            if (registro_anterior > 0) {
        //                try {
        //                    var datos = $("#txtdocumento_banco_pago_Boton_" + registro_anterior);
        //                    if (datos[0].accessKey == "si") {
        //                        ActualizarDocumentoBancoPago(e.rows[e.prevRowIndex].data, registro_anterior);
        //                    }
        //                } catch (e) {
        //                }
        //            }
        //        }
        //    },
        //    onContentReady: function (e) {
        //        $('#txt_filtro_DocumentosPagoPos_Detalle_FPago_' + DocumentosPagosPos_Storage.length).focus();
        //        $("input[type=text]").focus(function () {
        //            this.select();
        //        });
        //        //Texto seleccionado al tener Foco
        //        $("input[type=number]").focus(function () {
        //            this.select();
        //        });
        //        $('#PuntoDeVenta_ModalPagoDocumento_gridMovimientos tr td').keydown(function (data) {
        //            if (data.keyCode == 13 || data.keyCode == 113) {
        //                var dato = data.target;
        //                var control = dato.querySelector('.dx-texteditor-input');
        //                if (control != null) {
        //                    setTimeout(function () {
        //                        $('#' + control.id).focus();
        //                    }, 100);
        //                } else {
        //                    control = dato.querySelector('input');
        //                    if (control != null) {
        //                        setTimeout(function () {
        //                            $("input[name=" + control.name + "]").parent().focus()
        //                        }, 100);
        //                    }
        //                }
        //            }
        //        });
        //    },
        //    allowColumnResizing: true,
        //    columns: [
        //    //Consecutivo
        //    {
        //        width: "auto",
        //        visible: true,
        //        allowFiltering: false,
        //        allowSorting: false,
        //        cellTemplate: function (container, options) {
        //            consecutivoPagoPos = (options.row.rowIndex + 1);
        //            $('<div style=\"width: "100%"\">')
        //                .append($('<label class="ng-pristine ng-untouched ng-valid ng-empty"  style=\"width: 100%;" >' + (options.row.rowIndex + 1) + '</label>'))
        //                .appendTo(container);
        //        },
        //    },
        //    //Id de Seguridad
        //    {
        //        caption: "",
        //        dataField: "IdSeguridad",
        //        width: "1px;",
        //        visible: true,
        //        allowColumnResizing: false,
        //        cellTemplate: function (container, options) {
        //            $('<hidden>')
        //                .append($('<hidden  id="txtIdSeguridad_' + consecutivoPagoPos + '">' + options.data.IdSeguridad + '</hidden>'))
        //                .appendTo(container);
        //        },
        //    },
        //    //Forma de Pago 
        //    {
        //        caption: "Forma de Pago",
        //        dataField: "IntForPago",
        //        //fixed: true,
        //        //width: "160px",
        //        allowFiltering: false,
        //        allowSorting: false,
        //        disabled: !data.habilitar_documento,
        //        cellTemplate: function (container, options) {
        //            Documento_Banco_Pago_Indice++;
        //            SrvComboTabla.ObtenerFiltro({
        //                Titulo: "FormaPago",
        //                Nombre: 'DocumentosPagoPos_Detalle_FPago_' + consecutivoPagoPos,
        //                urlapi2: '/api/FormasPago/Consultar?valida_permiso=false',
        //                urlapi3: '/api/FormasPago/ConsultarPorCodigo?codigo_objeto=',
        //                ValidarVacio: true,
        //                index: Documento_Banco_Pago_Indice,
        //                LargoCodigo: 12,
        //                //LargoTexto: 7,
        //                Ocultar_Lista: true,
        //                Valor: options.data.IntForPago,
        //                Contenedor: "PuntoDeVenta_ModalPagoDocumento_gridMovimientos"
        //                //Nombre_Function: "TeclaEnterDocumentosPago_Detalle_Tercero();",
        //                //Grupo_Validacion: "ValidarGestionDocumentoDetallePagos_" + consecutivoPagoPos,
        //            }).then(function (Datos) {
        //                $('<div>').append(Datos).appendTo(container);
        //                var index = (options.row.rowIndex + 1);
        //                $("#txt_filtro_DocumentosPagoPos_Detalle_FPago_" + index).change(function (data) {
        //                    options.value = $(this).val();
        //                    options.data.IntForPago = options.value;
        //                    documento_banco_pago_pendiente_Por_Actualizar(index);
        //                });
        //            })
        //        }
        //    },
        //    //Banco
        //    {
        //        dataField: "StrBanco",
        //        caption: "Banco",
        //        //fixed: true,
        //        //width: "160px",
        //        allowFiltering: false,
        //        allowSorting: false,
        //        disabled: !data.habilitar_documento,
        //        visible: configuracion_transaccion_documento.banco_en_pos,
        //        cellTemplate: function (container, options) {
        //            Documento_Banco_Pago_Indice++;
        //            SrvComboTabla.ObtenerFiltro({
        //                Titulo: "Banco",
        //                Nombre: 'DocumentosPagoPos_Detalle_Banco_' + consecutivoPagoPos,
        //                urlapi2: '/api/Bancos/Consultar?valida_permiso=false',
        //                urlapi3: '/api/Bancos/ConsultarPorCodigo?codigo=',
        //                ValidarVacio: true,
        //                index: Documento_Banco_Pago_Indice,
        //                LargoCodigo: 12,
        //                //LargoTexto: 7,
        //                Ocultar_Lista: true,
        //                Valor: options.data.StrBanco,
        //                Contenedor: "PuntoDeVenta_ModalPagoDocumento_gridMovimientos"
        //            }).then(function (Datos) {
        //                $('<div>').append(Datos).appendTo(container);
        //                var index = (options.row.rowIndex + 1);
        //                $("#txt_filtro_DocumentosPagoPos_Detalle_Banco_" + index).change(function (data) {
        //                    options.value = $(this).val();
        //                    options.data.StrBanco = options.value;
        //                    documento_banco_pago_pendiente_Por_Actualizar(index);
        //                });
        //                $("#txt_filtro_DocumentosPagoPos_Detalle_Banco_" + index).focus(function (data) {
        //                    var valor = $("#txt_filtro_DocumentosPagoPos_Detalle_FPago_" + (index)).val();
        //                    if (options.data.FPago != valor) {
        //                        documento_banco_pago_pendiente_Por_Actualizar(index);
        //                    }
        //                });
        //            })
        //        }
        //    },
        //    //Documento Referencia
        //    {
        //        caption: "Doc Referencia",
        //        dataField: "StrDocref",
        //        width: "100px",
        //        allowFiltering: false,
        //        allowSorting: false,
        //        //disabled: !data.habilitar_documento,
        //        cellTemplate: function (container, options) {
        //            Documento_Banco_Pago_Indice++;
        //            $('<div id="txtdocumento_DocRef_pagoPos_DocRef_' + consecutivoPagoPos + '"></div>').dxTextBox({
        //                value: options.data.StrDocref,
        //                name: "txtdocumento_DocRef_pagoPos_DocRef_" + consecutivoPagoPos,
        //                //disabled: !data.habilitar_documento,
        //                inputAttr: {
        //                    id: "txtdocumento_DocRef_pagoPos_DocRef_cursor_" + consecutivoPagoPos,
        //                },
        //                tabIndex: Documento_Banco_Pago_Indice,
        //                accessKey: "codigo_DocRef",
        //                format: {
        //                    type: "fixedPoint",
        //                    precision: ptro_gen_cantidad_decimales
        //                },
        //                onFocusIn: function (data) {
        //                    //Valida si cambio
        //                    var index = options.row.rowIndex + 1;
        //                    var valor = $("#txt_filtro_DocumentosPagoPos_Detalle_FPago_" + index).val();
        //                    if (options.data.IntForPago != valor) {
        //                        documento_banco_pago_pendiente_Por_Actualizar(index);
        //                    }
        //                },
        //                onValueChanged: function (data) {
        //                    indice = options.row.rowIndex + 1;
        //                    detalle = options.data;
        //                    detalle.StrDocref = data.value;
        //                    //ValidarConDocumentoTercero(indice);
        //                    //if ($('#txtdocumento_detalle_pago_Descripcion_Tercero_' + indice).text() != "") {
        //                    documento_banco_pago_pendiente_Por_Actualizar(options.row.rowIndex + 1);
        //                    //}
        //                },
        //            }).dxValidator({
        //                validationGroup: "ValidarGestionDocumentoBancoPagos_" + consecutivoPagoPos,
        //                validationRules: [
        //                {
        //                    type: "stringLength",
        //                    max: 50,
        //                    message: "Documento supera tamaño maximo"
        //                }]
        //            }).appendTo(container);
        //        }
        //    },
        //    {
        //        caption: "Observaciones",
        //        dataField: "StrObservaciones",
        //        width: "190px",
        //        //visible: configuracion_recibo_documento_pago.pagos_maneja_detalle,
        //        allowFiltering: false,
        //        allowSorting: false,
        //        cellTemplate: function (container, options) {
        //            Documento_Banco_Pago_Indice++;
        //            $('<div id="txtdocumento_observacion_pagoPos_' + consecutivoPagoPos + '"></div>').dxTextBox({
        //                value: options.data.StrObservaciones,
        //                name: "txtdocumento_observacion_pagoPos_" + consecutivoPagoPos,
        //                //disabled: !data.habilitar_documento,
        //                inputAttr: {
        //                    id: "txtdocumento_observacion_pagoPos_cursor_" + consecutivoPagoPos,
        //                    style: "width: 100%;",
        //                },
        //                tabIndex: Documento_Banco_Pago_Indice,
        //                onValueChanged: function (data) {
        //                    indice = options.row.rowIndex + 1;
        //                    detalle = options.data;
        //                    detalle.StrObservaciones = data.value;
        //                    //if ($('#txtdocumento_detalle_pago_' + indice).text() != "") {								
        //                    documento_banco_pago_pendiente_Por_Actualizar(options.row.rowIndex + 1);
        //                    //}
        //                },
        //                //onFocusOut: function (data) {
        //                //	if (options.value != data.component._parsedValue) {
        //                //		detalle = options.data;
        //                //		detalle.StrDetalle = data.component._parsedValue;
        //                //		options.value = data.component._parsedValue;
        //                //		documento_detalle_pago_pendiente_Por_Actualizar(options.row.rowIndex + 1);
        //                //	}
        //                //},
        //                onKeyDown: function (data) {
        //                    if (data.event.key == "Enter") {
        //                        irAlSiguienteCampoConDocumento("Detalle", $("#txtdocumento_banco_pagoPos_Valor_cursor_" + (options.row.rowIndex + 1)).val(), (options.row.rowIndex + 1));
        //                    }
        //                }
        //            }).appendTo(container);
        //        }
        //    },
        //    {
        //        caption: "Valor",
        //        dataField: "IntValor",
        //        width: "160px",
        //        allowFiltering: false,
        //        allowSorting: false,
        //        //disabled: !data.habilitar_documento,
        //        cellTemplate: function (container, options) {
        //            Documento_Banco_Pago_Indice++;
        //            $('<div id="txtdocumento_banco_pagoPos_Valor_' + consecutivoPagoPos + '"></div>').dxNumberBox({
        //                value: options.data.IntValor,
        //                name: "txtdocumento_banco_pagoPos_Valor_" + consecutivoPagoPos,
        //                //disabled: !data.habilitar_documento,
        //                inputAttr: {
        //                    id: "txtdocumento_banco_pagoPos_Valor_cursor_" + consecutivoPagoPos,
        //                    style: "width: 100%; text-align:right;",
        //                },
        //                tabIndex: Documento_Banco_Pago_Indice,
        //                format: {
        //                    type: "fixedPoint",
        //                    precision: ptro_gen_cantidad_decimales
        //                },
        //                onValueChanged: function (data) {
        //                    indice = options.row.rowIndex + 1;
        //                    detalle = options.data;
        //                    detalle.IntValor = data.value;
        //                    documento_banco_pago_pendiente_Por_Actualizar(options.row.rowIndex + 1);
        //                },
        //                onFocusOut: function (data) {
        //                    if (options.value != data.component._parsedValue) {
        //                        detalle = options.data;
        //                        detalle.IntValor = data.component._parsedValue;
        //                        options.value = data.component._parsedValue;
        //                        documento_banco_pago_pendiente_Por_Actualizar(options.row.rowIndex + 1);
        //                    }
        //                },
        //                onFocusIn: function (data) {
        //                    //Valida si cambio
        //                    var index = options.row.rowIndex + 1;
        //                    var valor = $("#txtdocumento_observacion_pagoPos_cursor_" + index).val();
        //                    if (options.data.StrObservaciones != valor) {
        //                        documento_banco_pago_pendiente_Por_Actualizar(index);
        //                    }
        //                },
        //                onKeyDown: function (data) {
        //                    if (data.event.key == "Enter") {
        //                    }
        //                }
        //            }).dxValidator({
        //                validationGroup: "ValidarGestionDocumentoBancoPagos_" + consecutivoPagoPos,
        //                validationRules: [{
        //                    type: "numeric",
        //                    message: "El campo debe ser numerico"
        //                }]
        //            }).appendTo(container);
        //        },
        //    },
        //    //Botón Eliminar
        //    {
        //        caption: "",
        //        width: "auto",
        //        cellTemplate: function (container, options) {
        //            Eliminar = (options.data.IdSeguridad != undefined && options.data.IdSeguridad != "" && data.habilitar_documento) ? "visibility" : "hidden";
        //            $("<div>")
        //            .append(
        //                    $('<a style="display: inline-block; visibility:' + Eliminar + '; margin-top:10px;" title="Eliminar Cuenta" class="dx-link dx-link-delete dx-icon-trash"></a>;').dxButton({
        //                        onClick: function () {
        //                            LoadSwalConfirm('error', 'Proceso', '¿Desea eliminar la forma de pago  ' + options.data.IntForPago + '?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', EliminarPagoPos, options.data.IdSeguridad);
        //                            //LoadSwalConfirm('error', 'Proceso', '¿Desea eliminar el registro ?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', EliminarConDetalle, options.data.IdSeguridad);
        //                        }
        //                    }).removeClass("dx-button dx-button-normal dx-widget")
        //            )
        //                .append($(""))
        //                .appendTo(container);
        //        }
        //    },
        //    //Botón
        //    {
        //        width: '50px',
        //        //disabled: !data.habilitar_documento,
        //        cellTemplate: function (container, options) {
        //            //Documento_Pago_Indice++;
        //            $("<div id='txtdocumento_banco_pagoPos_Boton_" + consecutivoPagoPos + "' style='display:none;'></div>").dxButton({
        //                icon: "check",
        //                type: "success",
        //                tabIndex: Documento_Banco_Pago_Indice + 1,
        //                name: "txtdocumento_banco_pagoPos_Boton" + consecutivoPagoPos,
        //                id: "txtdocumento_banco_pagoPos_Boton" + consecutivoPagoPos,
        //                //disabled: !data.habilitar_documento,
        //                validationGroup: "ValidarGestionDocumentoBancoPagos_" + consecutivoPagoPos,
        //                inputAttr: {
        //                    id: "txtdocumento_banco_pagoPos_Boton" + consecutivoPagoPos,
        //                    style: "width: 100%; text-align:center;",
        //                },
        //                accessKey: "No",
        //                onClick: function (e) {
        //                    var result = e.validationGroup.validate();
        //                    if (result.isValid) {
        //                        var index = (options.row.rowIndex + 1);
        //                        if ($("#txt_filtro_DocumentosPagoPos_Detalle_FPago_" + index).val() == "" || $("#txt_filtro_DocumentosPagoPos_Detalle_FPago_" + index).val() == undefined) {
        //                            DevExpress.ui.notify("Debe indicar la Forma de Pago", 'error', 6000);
        //                            $("#txt_filtro_DocumentosPagoPos_Detalle_FPago_" + (options.row.rowIndex + 1)).focus();
        //                        } else {
        //                            //******Para la version actual no es necesario el banco
        //                            //if (detalle.StrBanco == "" || detalle.StrBanco == undefined) {
        //                            //	DevExpress.ui.notify("Debe indicar el Banco", 'error', 6000);
        //                            //	$("#txt_filtro_DocumentosPagoPos_Detalle_Banco_" + (options.row.rowIndex + 1)).focus();
        //                            //} else {
        //                            //	ActualizarDocumentoBancoPago(options.data, (options.row.rowIndex + 1));
        //                            //}
        //                            ActualizarDocumentoBancoPago(options.data, (options.row.rowIndex + 1));
        //                        }
        //                    } else {
        //                        DevExpress.ui.notify("Debe validar los campos que estan en color rojo para poder guardar", 'error', 3000);
        //                    }
        //                },
        //                onContentReady: function (e) {
        //                    setTimeout(function () {
        //                        $("#txtdocumento_banco_pagoPos_Boton_" + (options.row.rowIndex + 1)).hide();
        //                    }
        //                    , 200);
        //                }
        //            }).appendTo(container);
        //        }
        //    }
        //    ]
        //    , summary: {
        //        groupItems: [
        //        {
        //            column: "IntValor",
        //            summaryType: "sum",
        //            displayFormat: " {0} Total ",
        //            valueFormat: "currency"
        //        }]
        //, totalItems: [{
        //    name: "Suma",
        //    displayFormat: "{0}",
        //    valueFormat: "currency",
        //    summaryType: "custom"
        //},
        //]
        //, calculateCustomSummary: function (options) {
        //    if (options.name === "Suma") {
        //        if (options.summaryProcess === "start") {
        //            options.totalValue = 0;
        //            $('#PuntoDeVenta_ModalPagoDocumento_TotalBanco').dxNumberBox(0);
        //        }
        //        if (options.summaryProcess === "calculate") {
        //            options.totalValue = options.totalValue + options.value.IntValor;
        //            //$('#PuntoDeVenta_ModalPagoDocumento_TotalBanco').text("PAGO:  " + FormatoHgi.monto(options.totalValue).replace("$-", "-$"));
        //            $("#PuntoDeVenta_ModalPagoDocumento_TotalBanco").dxNumberBox(
        //            {
        //                readOnly: true,
        //                //text: "Cambio",
        //                value: options.totalValue,
        //                format: {
        //                    type: "fixedPoint",
        //                    precision: ptro_gen_valor_decimales
        //                },
        //                inputAttr: {
        //                    style: "text-align: right; font-weight: bold; color: #5cb85c; font-size: 1.1em;",
        //                },
        //            });
        //        }
        //    }
        //}
        //    }
        //});

        //$("#PuntoDeVenta_ModalPagoDocumento_gridMovimientosNew").dxDataGrid({
        //    dataSource: {
        //        store: AlmacenDocumentosPagosPos,
        //        reshapeOnPush: true,
        //        pushAggregationTimeout: 100,
        //    },
        //    sorting: {
        //        mode: 'multiple',
        //    },
        //    keyboardNavigation: {
        //        enterKeyAction: 'startEdit',
        //        enterKeyDirection: 'row',
        //        editOnKeyPress: true,
        //    },
        //    toolbar: {
        //        items: [
        //          {
        //              location: "after",
        //              widget: "dxButton",
        //              visible: Agregar,
        //              options: {
        //                  icon: "add", elementAttr: { title: "Nuevo" },
        //                  onClick: function () {
        //                      $("#PuntoDeVenta_ModalPagoDocumento_gridMovimientosNew").dxDataGrid("instance").addRow();
        //                  }
        //              }
        //          }
        //        ]
        //    },
        //    highlightChanges: false,
        //    editing: {
        //        mode: "batch",
        //        highlightChanges: false,
        //        startEditAction: 'click',
        //        allowUpdating: true,
        //        allowAdding: true,
        //        allowDeleting: true,
        //        useIcons: true,
        //        newRowPosition: 'last',
        //        highlightChanges: false,
        //        "texts": {
        //            addRow: "Agregar una fila",
        //            cancelAllChanges: "Descartar cambios",
        //            cancelRowChanges: "Cancelar",
        //            confirmDeleteMessage: "¿Está seguro que quiere eliminar este registro?",
        //            deleteRow: "Eliminar",
        //            editRow: "Editar",
        //            saveAllChanges: "Salvar cambios",
        //            saveRowChanges: "Salvar",
        //            undeleteRow: "Recuperar",
        //            validationCancelChanges: "Cancelar cambios"
        //        },
        //    },
        //    rowAlternationEnabled: true,
        //    showRowLines: true,
        //    showColumnLines: true,
        //    showBorders: true,
        //    focusedRowEnabled: true,
        //    key: ["IdSeguridad"],
        //    filterRow: {
        //        visible: true,
        //        //applyFilter: "auto"
        //    },
        //    headerFilter: {
        //        visible: true
        //    },
        //    //onFocusedCellChanging: function (e) {
        //    //    if (e.newColumnIndex == 3 && e.prevColumnIndex == 3) {
        //    //        if (e.event.key === "Enter") {
        //    //            var total = saldo_caja;
        //    //            var retiro = retiro_caja;
        //    //            e.rows.forEach(function (valor, indice, array) {
        //    //                total -= (valor.data.IntCant * valor.data.IntValorUni);
        //    //                retiro += (valor.data.IntCant * valor.data.IntValorUni);
        //    //            });
        //    //            $(".EstadoMovimientosCaja_Retiros").dxNumberBox({
        //    //                readOnly: true,
        //    //                value: retiro,
        //    //                format: {
        //    //                    type: "fixedPoint",
        //    //                    precision: ptro_gen_valor_decimales
        //    //                },
        //    //                inputAttr: {
        //    //                    style: "padding: 0; text-align:right; font-size: 16px;",
        //    //                },
        //    //            });
        //    //            $(".EstadoMovimientosCaja_Saldo").dxNumberBox({
        //    //                readOnly: true,
        //    //                value: total,
        //    //                format: {
        //    //                    type: "fixedPoint",
        //    //                    precision: ptro_gen_valor_decimales
        //    //                },
        //    //                inputAttr: {
        //    //                    style: "padding: 0; text-align:right; font-size: 16px;",
        //    //                },
        //    //            });
        //    //            $("#gridDetalleCierre").dxDataGrid("instance").addRow();
        //    //        }
        //    //    }
        //    //},
        //    //onInitNewRow: function (e) {
        //    //    e.data = {
        //    //        IntCant: 0,
        //    //        IntValorUni: 0
        //    //    }
        //    //},
        //    /*onSaving: function (e) {
        //        var lista_rows = e.changes;
        //        var ObjMovimientoCaja = ({
        //            StrIdCaja: Datos_MovimientosCaja_StrIdCaja,
        //            DatFechaC: new Date(),
        //            StrIdUsuarioC: Datos_MovimientosCaja_StrIdUsuario,
        //            IntBase: $(".EstadoMovimientosCaja_Base").dxNumberBox("instance").option().value,
        //            IntVentas: $(".EstadoMovimientosCaja_Ventas").dxNumberBox("instance").option().value,
        //            IntRecaudos: $(".EstadoMovimientosCaja_Recaudos").dxNumberBox("instance").option().value,
        //            IntRetiros: $(".EstadoMovimientosCaja_Retiros").dxNumberBox("instance").option().value,
        //            IntSaldo: $(".EstadoMovimientosCaja_Saldo").dxNumberBox("instance").option().value,
        //            IntEstado: estado_caja
        //        });
        //        var ObjEstadoCaja = ({
        //            IntEstado: bool_estado_caja,
        //            StrIdCaja: Datos_MovimientosCaja_StrIdCaja,
        //            DatFechaC: new Date(),
        //            StrIdUsuarioC: Datos_MovimientosCaja_StrIdUsuario,
        //            IntBase: $(".EstadoMovimientosCaja_Base").dxNumberBox("instance").option().value - $(".EstadoMovimientosCaja_Retiros").dxNumberBox("instance").option().value,
        //            IntVentas: $(".EstadoMovimientosCaja_Ventas").dxNumberBox("instance").option().value,
        //            IntRecaudos: $(".EstadoMovimientosCaja_Recaudos").dxNumberBox("instance").option().value,
        //            IntRetiros: 0,
        //            IntSaldo: $(".EstadoMovimientosCaja_Saldo").dxNumberBox("instance").option().value,
        //        });
        //        SrvMovimientosCaja.Editar(ObjMovimientoCaja).then(function (data) {
        //            var ObjDetalleMovCaja = ({
        //                IntIdRegCaja: data.Datos.IntIdRegistroCaja,
        //                StrIdUsuario: Datos_MovimientosCaja_StrIdUsuario,
        //                DatFecha: new Date(),
        //                IntDocumento: Datos_MovimientosCaja_Detalle_DocRef,
        //                IntTipo: tipo_mov,
        //                IntValor: $(".EstadoMovimientosCaja_Retiros").dxNumberBox("instance").option().value,
        //                StrObs: Datos_MovimientosCaja_Detalle_Observaciones,
        //                IntTurno: 0,
        //            });
        //            SrvCajas.EditarEstadoC(ObjEstadoCaja).then(function (data) {
        //                $("#BtnAbrirCajaMov").dxButton({ disabled: false });
        //                $("#BtnPuntoDeVenta_RetiroParcialMov").dxButton({ disabled: true });
        //                $("#BtnPuntoDeVenta_CerrarCajaMov").dxButton({ disabled: true });
        //                SrvDetalleMovCaja.Guardar(ObjDetalleMovCaja).then(function (data) {
        //                    lista_rows.forEach(function (e) {
        //                        //Cierro la vista modal
        //                        popup_cerrarcaja.hide();
        //                        limpiarmodalcierre();
        //                        LoadSwalBasic('success', 'Notificación', 'Caja cerrada exitosamente', 'btn btn-success', 'Aceptar');
        //                        //DevExpress.ui.notify("Caja abierta exitosamente", 'success', 3000);
        //                        if (e.data.IntFormaPago != null || e.data.IntDenominacion != null || e.data.IntCant != 0 || e.data.IntValorUni != 0) {
        //                            if (e.data.IntFormaPago == null) {
        //                                e.data.IntFormaPago = 0
        //                            }
        //                            if (e.data.IntDenominacion == null) {
        //                                e.data.IntDenominacion = ''
        //                            }
        //                            if (e.data.IntCant == null) {
        //                                e.data.IntCant = 0
        //                            }
        //                            if (e.data.IntValorUni == null) {
        //                                e.data.IntValorUni = 0
        //                            }
        //                            var ObjDetalleMovCaja1 = ({
        //                                IdDetReg: data.Datos.IdDetReg,
        //                                IntFormaPago: e.data.IntFormaPago,
        //                                IntDenominacion: e.data.IntDenominacion,
        //                                IntCant: e.data.IntCant,
        //                                IntValorUni: e.data.IntValorUni,
        //                                IntValor: e.data.IntCant * e.data.IntValorUni,
        //                                IntTurno: 0,
        //                            });
        //                            SrvDetalleMovCaja1.Guardar(ObjDetalleMovCaja1).then(function (data) {
        //                            });
        //                        }
        //                    });
        //                });
        //            });
        //        });
        //    },*/
        //    columns: [
        //        // Consecutivo
        //        {
        //            caption: 'ID',
        //            width: 30,
        //            visible: true,
        //            allowFiltering: false,
        //            allowSorting: false,
        //            alignment: 'center',
        //            cellTemplate: function (container, options) {
        //                consecutivoPagoPos = (options.row.rowIndex + 1);
        //                $('<div style="text-align: center;">').append($('<span>' + consecutivoPagoPos + '</span>')).appendTo(container);
        //            },
        //        },
        //        // Forma de pago
        //        {
        //            dataField: 'IntForPago',
        //            caption: 'Forma de pago',
        //            //allowFiltering: false,
        //            //allowSorting: false,
        //            disabled: !data.habilitar_documento,
        //            lookup: {
        //                dataSource: DevExpress.data.AspNet.createStore({
        //                    key: 'IntIdFormaPago',
        //                    loadUrl: sessionStorage.getItem("RutaServicios") + '/api/FormasPago/ConsultarNew?valida_permiso=false',
        //                    onBeforeSend(method, ajaxOptions) {
        //                        ajaxOptions.headers = {
        //                            'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
        //                        };
        //                    },
        //                }),
        //                valueExpr: 'IntIdFormaPago',
        //                displayExpr: 'StrDescripcion',
        //                searchExpr: ['IntIdFormaPago', 'StrDescripcion'],
        //            },
        //            validationRules: [{
        //                type: 'required',
        //                message: 'Campo requerido',
        //            }],
        //        },
        //        // Banco
        //        {
        //            dataField: 'StrBanco',
        //            caption: 'Banco',
        //            disabled: !data.habilitar_documento,
        //            visible: configuracion_transaccion_documento.banco_en_pos,
        //            lookup: {
        //                dataSource: DevExpress.data.AspNet.createStore({
        //                    key: 'StrIdBanco',
        //                    loadUrl: sessionStorage.getItem("RutaServicios") + '/api/Bancos/ConsultarNew?valida_permiso=false',
        //                    onBeforeSend(method, ajaxOptions) {
        //                        ajaxOptions.headers = {
        //                            'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
        //                        };
        //                    },
        //                }),
        //                valueExpr: 'StrIdBanco',
        //                displayExpr: 'StrDescripcion',
        //                searchExpr: ['StrIdBanco', 'StrDescripcion'],
        //            },
        //            validationRules: [{
        //                type: 'required',
        //                message: 'Campo requerido',
        //            }],
        //        },
        //        // Documento de referencia
        //        {
        //            dataField: 'StrDocref',
        //            caption: 'Documento de referencia',
        //            dataType: 'number',
        //            validationRules: [
        //                {
        //                    type: 'required',
        //                    message: 'Campo requerido',
        //                },
        //                {
        //                    type: "stringLength",
        //                    max: 50,
        //                    message: "El documento no puede superar los 50 caractéres"
        //                }
        //            ],
        //        },
        //        // Observaciones
        //        {
        //            dataField: 'StrObservaciones',
        //            caption: 'Observaciones',
        //            dataType: 'string',
        //        },                
        //        // Valor
        //        {
        //            caption: 'Valor',
        //            dataField: 'IntValor',
        //            dataType: 'number',
        //            format: {
        //                type: "fixedPoint",
        //                precision: ptro_gen_valor_decimales,
        //            },
        //            editorOptions: {
        //                format: {
        //                    type: "fixedPoint",
        //                    precision: ptro_gen_valor_decimales,
        //                }
        //            },
        //            validationRules: [
        //                {
        //                    type: 'required',
        //                    message: 'Campo requerido',
        //                },
        //                {
        //                    type: "numeric",
        //                    message: "El campo debe ser numérico"
        //                }
        //            ]
        //        },
        //        //{
        //        //    caption: 'Total',
        //        //    dataField: 'IntValor',
        //        //    dataType: 'number',
        //        //    calculateCellValue: function (rowData) {
        //        //        if (rowData.IntCant != null && rowData.IntValorUni != null) {
        //        //            return rowData.IntCant * rowData.IntValorUni;
        //        //        }
        //        //    },
        //        //    allowEditing: false,
        //        //    format: {
        //        //        type: "fixedPoint",
        //        //        precision: ptro_gen_valor_decimales,
        //        //    },
        //        //    editorOptions: {
        //        //        format: {
        //        //            type: "fixedPoint",
        //        //            precision: ptro_gen_valor_decimales,
        //        //        },
        //        //    },
        //        //},
        //    ]
        //});

        // Agregar fila vacía
        //CrearNuevoDocumentoPago(detalle_pagoPos_en_blanco.pago);
        //$("#PuntoDeVenta_ModalPagoDocumento_gridMovimientosDEL").dxDataGrid("instance").addRow();
        //$("#PuntoDeVenta_ModalPagoDocumento_gridMovimientosNew").dxDataGrid("instance").addRow();

        // Recibido
        $("#PuntoDeVenta_ModalPagoDocumento_TotalBanco").dxNumberBox(
        {
            readOnly: true,
            //text: "Recibido",
            value: data.Pagado,
            format: {
                type: "fixedPoint",
                precision: ptro_gen_valor_decimales
            },
            inputAttr: {
                style: "text-align: right; font-weight: bold; color: #5cb85c; font-size: 1.2rem;",
            },
        });

        // Cambio
        $("#PuntoDeVenta_ModalPagoDocumento_CambioPos").dxNumberBox(
        {
            readOnly: true,
            //text: "Cambio",
            value: valor_cambio,
            format: {
                type: "fixedPoint",
                precision: ptro_gen_valor_decimales
            },
            inputAttr: {
                style: "text-align: right; font-weight: bold; color: #d9534f; font-size: 1.2rem;",
            },
        });

        // Total
        $("#PuntoDeVenta_ModalPagoDocumento_PagoTotal").dxNumberBox(
        {
            readOnly: true,
            //text: "Total Documento",
            value: $('#PuntoDeVenta_Total').dxNumberBox("instance").option().value,
            format: {
                type: "fixedPoint",
                precision: ptro_gen_valor_decimales
            },
            inputAttr: {
                style: "text-align: right; font-weight: bold; font-size: 1.3em;",
            },
        });

        //Botón Aceptar
        $("#PuntoDeVenta_ModalPagoDocumento_BtnAceptar").dxButton({
            icon: "check",
            text: "Aceptar",
            type: "success",
            onClick: function (e) {
                // Validar si la factura fue pagada totalmente
                if (valor_cambio < 0) {
                    ErrorGeneral('El documento no ha sido cancelado en su totalidad');
                } else {
                    // Imprimir factura
                    $("#PuntoDeVenta_BtnImprimirDocumento").click();
                }

                // Cerrar ventana de Pagos
                cerrarModal('PuntoDeVenta_ModalPagoDocumento');
            },
        });

        //Botón Imprimir 2
        $("#PuntoDeVenta_ModalPagoDocumento_BtnImprimir2").dxButton({
            icon: "print",
            text: "Imprimir 2",
            type: "default",
            onClick: function (e) {
                // Validar si la factura fue pagada totalmente
                if (valor_cambio < 0) {
                    ErrorGeneral('El documento no ha sido cancelado en su totalidad');
                } else {
                    // Imprimir factura
                    $("#PuntoDeVenta_BtnImprimirDocumento").click();
                    $("#PuntoDeVenta_BtnImprimirDocumento").click();
                }
                // Cerrar ventana de Pagos
                cerrarModal('PuntoDeVenta_ModalPagoDocumento');
            },
        });

                //Botón Imprimir 2
        $("#PuntoDeVenta_ModalPagoDocumento_BtnNoImprimir").dxButton({
            icon: "arrowdown",
            text: "No imprimir",
            type: "normal",
            onClick: function (e) {
                // Validar si la factura fue pagada totalmente
                if (valor_cambio < 0) {
                    ErrorGeneral('El documento no ha sido cancelado en su totalidad');
                }                
                // Cerrar ventana de Pagos
                cerrarModal('PuntoDeVenta_ModalPagoDocumento');
            },
        });

        //Botón Cancelar
        $("#PuntoDeVenta_ModalPagoDocumento_BtnCancelar").dxButton({
            icon: "close",
            text: "Cancelar",
            type: "danger",
            onClick: function (e) {
                // Validar si la factura fue pagada totalmente
                if (valor_cambio < 0) {
                    ErrorGeneral('El documento no ha sido cancelado en su totalidad');
                }

                // Cerrar ventana de Pagos
                cerrarModal('PuntoDeVenta_ModalPagoDocumento');
            },
        });        
    }

    //Carga nuevo Detalle Banco de Pago en Blanco
    function CrearNuevoDocumentoPago(data) {
        consecutivoPago = 0;
        if (data != "") {
            data.forEach(function (d) {
                Documentos = d;
                AlmacenDocumentosPagosPos.push([{ type: "insert", data: Documentos }]);
            });
        }
        $('#txt_filtro_DocumentosPagoPos_Detalle_FPago_' + DocumentosPagosPos_Storage.length).focus();

    }

    function documento_banco_pago_pendiente_Por_Actualizar(index) {
        $("#txtdocumento_banco_pagoPos_Boton_" + index).show();
        $("#txtdocumento_banco_pagoPos_Boton_" + index).dxButton({ accessKey: "si" });
    }

    //Actualizar Documento Banco Pago
    function ActualizarDocumentoBancoPago(detalle, index) {

        detalle = {
            "IdSeguridad": detalle.IdSeguridad,
            "IntTransaccion": txt_hgi_PuntoDeVenta_Transaccion,
            "IntDocumento": txt_hgi_PuntoDeVenta_Documento,//$("#TxtDocumentosPago_Documento").dxNumberBox("instance").option().value,
            "IdRegistro": index,
            "IntForPago": $("#txt_filtro_DocumentosPagoPos_Detalle_FPago_" + index).val(),//detalle.FPago,
            "StrDocRef": (detalle.DocRef == undefined || detalle.DocRef == "") ? "0" : detalle.DocRef,
            "StrBanco": $("#txt_filtro_DocumentosPagoPos_Detalle_Banco_" + index).val(),//detalle.StrBanco,
            "IntValor": $('#txtdocumento_banco_pagoPos_Valor_' + index).dxNumberBox("instance").option().value,//detalle.Valor,
            "StrObservaciones": ($("#txtdocumento_observacion_pagoPos_cursor_" + index).val() == undefined || $("#txtdocumento_observacion_pagoPos_cursor_" + index).val() == "") ? "" : $("#txtdocumento_observacion_pagoPos_cursor_" + index).val(),//detalle.StrObservaciones//detalle.N
            "StrTransref": "0",
        }

        //angular.element('#DocumentosPagoController').scope().GuardarDetallePagoDocumentoCtrl(detalle, index);		
        $rootScope.GuardarPagoDocumentoCtrl(detalle, index);
    }

    $rootScope.GuardarPagoDocumentoCtrl = function (detalle, index) {

        if (detalle.IdSeguridad == undefined || detalle.IdSeguridad == "") {
            //validación para que no guarde dos veces el mismo detalle
            if (guardando_doc_pago_en_proceso) {
                DevExpress.ui.notify("El proceso anterior, aun no ha ternimado", 'error', 3000);
                return false;
            } else {
                guardando_doc_pago_en_proceso = true;
            }
            $("#txtdocumento_banco_pago_Boton_" + index).hide();
            SrvDocumentos.GuardarPago(detalle).then(function (data) {
                //$("#txtdocumento_banco_pago_Boton_" + index).hide();
                consecutivoPagoPos = 0;
                valor_cambio = data.Cambio;
                //$('#PuntoDeVenta_ModalPagoDocumento_TotalBanco').text("PAGO:  " + FormatoHgi.monto(data.Pagado).replace("$-", "-$"));
                $('#PuntoDeVenta_ModalPagoDocumento_TotalBanco').dxNumberBox({ value: FormatoHgi.monto(data.Pagado) });
                $("#PuntoDeVenta_ModalPagoDocumento_CambioPos").dxNumberBox({ value: FormatoHgi.monto(data.Cambio) });

                ConsultarDocumentosPagoPos(data);

                setTimeout(function () {

                    $('#txt_filtro_DocumentosPagoPos_Detalle_FPago_' + (index + 1)).focus();
                    guardando_doc_pago_en_proceso = false;
                }, 2000);

            }, function (response) {
                guardando_doc_pago_en_proceso = false;
            });
        } else {
            SrvDocumentos.EditarPago(detalle).then(function (data) {
                //$("#txtdocumento_banco_pago_Boton_" + index).hide();
                var lista_detalles_actualizados = data.detalles;
                consecutivoPagoPos = 0;
                valor_cambio = data.Cambio;
                //$('#PuntoDeVenta_ModalPagoDocumento_TotalBanco').text("PAGO:  " + FormatoHgi.monto(data.Pagado).replace("$-", "-$"));
                $('#PuntoDeVenta_ModalPagoDocumento_TotalBanco').dxNumberBox({ value: FormatoHgi.monto(data.Pagado) });
                $("#PuntoDeVenta_ModalPagoDocumento_CambioPos").dxNumberBox({ value: FormatoHgi.monto(data.Cambio) });

                ConsultarDocumentosPagoPos(data);

                setTimeout(function () {
                    $('#txt_filtro_DocumentosPagoPos_Detalle_FPago_' + (index + 1)).focus();
                    guardando_doc_pago_en_proceso = false;
                }, 2000);
            });
        }

    }

    function EliminarPagoPos(IdSeguridad) {
        SrvDocumentos.EliminarPagoPos(IdSeguridad).then(function (data) {
            valor_cambio = data.Cambio;
            //$('#PuntoDeVenta_ModalPagoDocumento_TotalBanco').text("PAGO:  " + FormatoHgi.monto(data.Pagado).replace("$-", "-$"));
            $('#PuntoDeVenta_ModalPagoDocumento_TotalBanco').dxNumberBox({ value: FormatoHgi.monto(data.Pagado) });
            $("#PuntoDeVenta_ModalPagoDocumento_CambioPos").dxNumberBox({ value: FormatoHgi.monto(data.Cambio) });
            ConsultarDocumentosPagoPos(data);
        });
    }

    function ValidaTopeUVT(total_doc) {
        $("#PuntoDeVenta_BtnImprimirDocumento").dxButton({ disabled: false });
        $("#PuntoDeVenta_BtnPago").dxButton({ disabled: false });

        if (configuracion_transaccion_documento.punto_venta == 1 && configuracion_transaccion_documento.transaccion_control_uvt > 0) {

            var tope_uvt = (configuracion_transaccion_documento.valor_uvt > 0) ? (configuracion_transaccion_documento.valor_uvt * 5) : 0;

            if (total_doc > tope_uvt) {

                if (configuracion_transaccion_documento.transaccion_control_uvt == 1) {
                    LoadSwalBasic('error', 'Notificación', "Total del Documento supera las 5 UVT según Resolución 001092, este Documento debe ser una Factura Electrónica", 'btn btn-danger', 'Aceptar');
                }
                else if (configuracion_transaccion_documento.transaccion_control_uvt == 2) {
                    LoadSwalBasic('error', 'Notificación', "Total del Documento supera las 5 UVT según Resolución 001092, este Documento debe ser una Factura Electrónica", 'btn btn-danger', 'Aceptar');
                    $("#PuntoDeVenta_BtnImprimirDocumento").dxButton({ disabled: true });
                    $("#PuntoDeVenta_BtnPago").dxButton({ disabled: true });
                }
            }
        }

    }

});


//Controlador de Productos
var foco_campo_actual_ = 1;
app.controller('PuntoDeVenta_F4ProductosController', function PuntoDeVenta_F4ProductosController($scope, $rootScope, $location, SrvUnidades, SrvProductos, SrvConceptosNotasDIAN) {

    $rootScope.PuntoDeVenta_ConsultarProductos = function () {
        SrvProductos.ObtenerPorLista(txt_hgi_PuntoDeVenta_Tercero, txt_hgi_PuntoDeVenta_Bodega, txt_hgi_PuntoDeVenta_Transaccion).then(function (data) {
            Datos_F4_Producto = data;

            $("#gridF4Productos").dxDataGrid({
                dataSource: data,
                rowAlternationEnabled: true,
                showRowLines: true,
                showColumnLines: true,
                showBorders: true,
                focusedRowEnabled: true,
                keyExpr: "Codigo",
                filterRow: {
                    visible: true,
                    applyFilter: "auto"
                },
                headerFilter: {
                    visible: true
                },
                paging: {
                    pageSize: 12
                },
                onContentReady: function (e) {
                    //Se coloca el foco en el filtro ya que se pierde cuando se hace una busqueda
                    if (foco_campo_actual_ == 'descripcion') {
                        $('#txtFiltroDescripcion_').focus();
                    } else {
                        $('#txtFiltroCodigo_').focus();
                    }
                },
                onKeyDown: function (data) {
                    if (data.event.originalEvent.key == 'Enter') {
                        Obtener_F4_Prodcuto(CodigoProductoGlobal);
                        cerrarModal('PuntoDeVenta_modalF4Productos');
                        if (configuracion_transaccion_documento.det_mostrar_producto_gratis) {
                            setTimeout(function () { $('input[name="txtDocumento_Detalle_Producto_Gratis_cursor_' + documento_idControlProducto + '"]').parent().focus() }, 200);
                        } else {
                            setTimeout(function () { $('#txtDocumento_Detalle_Cantidad_cursor_' + documento_idControlProducto).focus(); }, 200);
                        }
                        if (configuracion_transaccion_documento.det_producto_cubierto) {
                            setTimeout(function () { $('input[name="txtDocumento_Detalle_Producto_Cubierto_cursor_' + documento_idControlProducto + '"]').parent().focus() }, 200);
                        } else {
                            setTimeout(function () { $('#txtDocumento_Detalle_Cantidad_cursor_' + documento_idControlProducto).focus(); }, 200);
                        }
                    }
                },
                onFocusedRowChanged: function (e) {
                    try {
                        CodigoProductoGlobal = e.row.key;
                    } catch (e) {
                        $("#gridF4Productos").dxDataGrid("instance").refresh();
                    }
                },
                onRowDblClick: function (e) {
                    Obtener_F4_Prodcuto(e.key);
                    cerrarModal('PuntoDeVenta_modalF4Productos');
                    if (configuracion_transaccion_documento.det_mostrar_producto_gratis) {
                        setTimeout(function () { $('input[name="txtDocumento_Detalle_Producto_Gratis_cursor_' + documento_idControlProducto + '"]').parent().focus() }, 200);
                    } else {
                        setTimeout(function () { $('#txtDocumento_Detalle_Cantidad_cursor_' + documento_idControlProducto).focus(); }, 200);
                    }
                    if (configuracion_transaccion_documento.det_producto_cubierto) {
                        setTimeout(function () { $('input[name="txtDocumento_Detalle_Producto_Cubierto_cursor_' + documento_idControlProducto + '"]').parent().focus() }, 200);
                    } else {
                        setTimeout(function () { $('#txtDocumento_Detalle_Cantidad_cursor_' + documento_idControlProducto).focus(); }, 200);
                    }
                },
                columns: [
                {
                    caption: "Codigo",
                    dataField: "Codigo"
                }, {
                    caption: "Descripcion",
                    dataField: "Descripcion"
                }
                //, {
                //	caption: "Precio",
                //	dataField: "Precio"
                //}
                ]
            });


        });
    }

    //Proceso que gestiona el producto seleccionado
    Obtener_F4_Prodcuto = function (Codigo) {
        return seleccionarProducto(Codigo);
    };

    var cant_busquedas = 0;
    function seleccionarProducto(Codigo) {
        fLen = Datos_F4_Producto.length;
        var ProductoExiste = false;
        for (i = 0; i < fLen; i++) {
            if (Datos_F4_Producto[i].Codigo == Codigo) {
                $("#txtDocumento_Detalle_Producto_" + documento_idControlProducto).dxTextBox({ value: Datos_F4_Producto[i].Codigo });
                $('#txtDocumento_Detalle_Descripcion_' + documento_idControlProducto).text(Datos_F4_Producto[i].Descripcion.toString());
                $("#txtDocumento_Detalle_Cantidad_" + documento_idControlProducto).dxNumberBox({ value: (configuracion_transaccion_documento.det_asume_cantidad == 0) ? 0 : configuracion_transaccion_documento.det_cantidad_minima });
                $("#txtDocumento_Detalle_ValorUnitario_" + documento_idControlProducto).dxNumberBox({ value: Datos_F4_Producto[i].Precio });
                $("#txtDocumento_Detalle_ValorUnitario_Sin_" + documento_idControlProducto).dxNumberBox({ value: Datos_F4_Producto[i].PreciosinIva });
                documento_detalle_activo.StrProducto = Codigo;

                if (txt_hgi_Documento_Descuento > 0) {
                    $("#txtDocumento_Detalle_Porcentaje_Des_" + documento_idControlProducto).dxNumberBox({ value: txt_hgi_Documento_Descuento });
                    detalle.IntPorDescuento = txt_hgi_Documento_Descuento;

                    //txtDocumento_Detalle_VrDes_
                    //detalle.IntValorDescuento = (Datos_F4_Producto[i].Precio * txt_hgi_Documento_Descuento) * configuracion_transaccion_documento.det_cantidad_minima;
                    //$("#txtDocumento_Detalle_VrDes_" + documento_idControlProducto).dxNumberBox({ value: detalle.IntValorDescuento });

                }

                $("#txt_filtro_Documento_Detalle_Sucursal_" + documento_idControlProducto).val(txt_hgi_Documento_Sucursal);
                detalle.StrSucursal = txt_hgi_Documento_Sucursal;

                $("#txt_filtro_Documento_Detalle_Ccosto_" + documento_idControlProducto).val(txt_hgi_Documento_Ccosto);
                detalle.StrCCosto = txt_hgi_Documento_Ccosto;

                $("#txt_filtro_Documento_Detalle_SubCcosto_" + documento_idControlProducto).val(txt_hgi_Documento_SubCcosto);
                detalle.StrSubCCosto = txt_hgi_Documento_SubCcosto;


                ProductoExiste = true;
                $rootScope.validaExistencia(Codigo, documento_idControlProducto);
                break;
            }
        }

        if (ProductoExiste == false) {
            //Si el codigo de producto, no existe, entonces se busca en todos los codigos relacionados(EAN,Equivalente)
            SrvProductos.ConsultarProductoItem(Codigo).then(function (item) {
                if (item == "") {
                    $('#txtDocumento_Detalle_Descripcion_' + documento_idControlProducto).text("");
                    $('#txtDocumento_Detalle_Producto_cursor_' + documento_idControlProducto).focus();
                    DevExpress.ui.notify("Producto No Existe.", 'error', 3000);
                    $('#txtDocumento_Detalle_Producto_cursor_' + documento_idControlProducto).val("")

                    //$('#txtDocumento_Detalle_Producto_cursor_' + documento_idControlProducto).attr('placeholder', Codigo);
                    return false;
                } else {
                    cant_busquedas += 1;
                    //Se hace esta validación, ya que si el producto se modifica mientras la vista de documentos
                    //ya esta cargada, entonces no se podria ubicar el producto en la lista local del F4
                    if (cant_busquedas < 2) {
                        seleccionarProducto(item);
                    }
                }
            });
        } else {
            //$('#txtDocumento_Detalle_Producto_cursor_' + documento_idControlProducto).attr('placeholder', '');
            cant_busquedas = 0;
        }
        return true;
    }






});

$(window).focus(function (e) {
    try {
        if (Documento_impreso) {
            angular.element('#PuntoDeVentaController').scope().ConsultarDocumentoCtrl();
            Documento_impreso = false;
        }
    } catch (e) {

    }
});


//Tecla Enter Transacciones
function TeclaEnterDocumentoTransacciones() {
    angular.element('#PuntoDeVentaController').scope().TeclaEnterDocumentoTransaccionesCtrl(txt_hgi_PuntoDeVenta_Transaccion, txt_hgi_PuntoDeVenta_Documento);
}

function TeclaEnterDocumentoTransaccionesPedidos() {
    angular.element('#PuntoDeVentaController').scope().TeclaEnterDocumentoTransaccionesPedidosCtrl(txt_hgi_Documento_Transaccion_Pedido);
}

function TeclaEnterDocumentoTransaccionesCarga() {
    angular.element('#PuntoDeVentaController').scope().TeclaEnterDocumentoTransaccionesCargaCtrl(txt_hgi_PuntoDeVenta_Transaccion);
}



////Tecla Enter Tercero
//function TeclaEnterDocumentoTerceros() {
//	angular.element('#PuntoDeVentaController').scope().TeclaEnterDocumentoTercerosCtrl(txt_hgi_PuntoDeVenta_Tercero);
//}

//Tecla Enter Bodega
function TeclaEnterDocumentoVendedor() {
    angular.element('#PuntoDeVentaController').scope().TeclaEnterDocumentoVendedorCtrl(txt_hgi_PuntoDeVenta_Vendedor);
}

//Tecla Enter Bodega
function TeclaEnterDocumentoBodega() {
    angular.element('#PuntoDeVentaController').scope().TeclaEnterDocumentoBodegaCtrl(txt_hgi_PuntoDeVenta_Bodega);
}
//Tecla Enter Bodega_D
function TeclaEnterDocumentoBodega_D() {
    angular.element('#PuntoDeVentaController').scope().TeclaEnterDocumentoBodega_DCtrl(txt_hgi_PuntoDeVenta_Bodega_D);
}
//Tecla Enter Transacciones
function TeclaEnterDocumentoPedido() {
    angular.element('#PuntoDeVentaController').scope().TeclaEnterDocumentoPedidoCtrl(txt_hgi_Documento_Pedido);
}

//Tecla Enter Transaccion Aux
function TeclaEnterDocumentoTransaccionAux() {
    angular.element('#PuntoDeVentaController').scope().TeclaEnterDocumentoTransaccionAuxCtrl(txt_hgi_Documento_transaccion_ref);
}

function TeclaEnterDocumentoMoneda() {
    angular.element('#PuntoDeVentaController').scope().TeclaEnterDocumentoMonedaCtrl(txt_hgi_Documento_Moneda);
}

//TeclaEnterDocumentoSucursal
function TeclaEnterDocumentoSucursal() {
    angular.element('#PuntoDeVentaController').scope().TeclaEnterDocumentoSucursalCtrl(txt_hgi_Documento_Sucursal);
}

function TeclaEnterCboDocumentoClase() {
    angular.element('#PuntoDeVentaController').scope().TeclaEnterCboDocumentoClaseCtrl(txt_hgi_Documento_CboDocumentoClase);
}



function TeclaEnterDocumentoCcosto() {
    angular.element('#PuntoDeVentaController').scope().TeclaEnterDocumentoCcostoCtrl(txt_hgi_Documento_Ccosto);
}

function TeclaEnterDocumentoSubCcosto() {
    angular.element('#PuntoDeVentaController').scope().TeclaEnterDocumentoSubCcostoCtrl(txt_hgi_Documento_SubCcosto);
}

function TeclaEnterDocumentoNotasDIAN() {

    angular.element('#PuntoDeVentaController').scope().TeclaEnterDocumentoNotasDIANCtrl(txt_hgi_Documento_NotasDIAN);
}

function TeclaEnterDocumentoFormasPagoDIAN() {

    angular.element('#PuntoDeVentaController').scope().TeclaEnterDocumentoFormasPagoDIANCtrl(txt_hgi_PuntoDeVenta_FormasPagoDIAN);
}


function TeclaEnterDocumento_Cpto_Doc_Adicional() {

    angular.element('#PuntoDeVentaController').scope().TeclaEnterDocumento_Cpto_Doc_AdicionalCtrl(txt_filtro_Documento_Cpto_Doc_Adicional);
}

//Carga nuevo Producto
function CrearNuevoDetalle(data) {
    consecutivoProducto = 0;
    if (data != "") {
        data.forEach(function (d) {
            d.StrProducto = "";
            d.StrDescripcion = "";
            d.IntGratis = 0;
            d.IntBienCubierto = 0;
            d.IntCantidad = (configuracion_transaccion_documento.det_asume_cantidad == 0) ? 0 : configuracion_transaccion_documento.det_cantidad_minima;
            d.IntValorUnitario = 0;
            d.IntValorUnitarioSin = 0;
            d.IntValorTotal = 0;
            d.IntTotal = 0;
            d.IntValorIva = 0;
            d.IdSeguridad = "";
            d.IntValorDescuento = 0;
            d.IntVrImpuesto1 = 0;
            d.IntVrImpuesto2 = 0;
            d.IntPorDescuento = 0;
            d.CantidadMaxima = 0;
            d.StrSucursal = "0";
            d.StrCCosto = "0";
            d.StrSubCCosto = "0";
            Documentos = d;
            AlmacenDocumentos.push([{ type: "insert", data: Documentos }]);
        });
    }
}

//GuardarDocumentoDetalle
function GuardarDocumentoDetalle(detalle, id) {

    //$("#txtDocumento_Detalle_Boton_" + id).click();
    $("#txtDocumento_Detalle_Boton_" + id).trigger("dxclick");
    //$("#txtDocumento_Detalle_Boton_" + id).dxButton({
    //	validationGroup: "ValidarGestionDocumentoDetalle_" + id,
    //}).dxButton("instance")._clickAction();
    //validationGroup: "ValidarGestionDocumentoDetalle_" + consecutivoProducto,
    //detalle = {
    //	"IntTransaccion": txt_hgi_PuntoDeVenta_Transaccion,
    //	"IntDocumento": txt_hgi_PuntoDeVenta_Documento,
    //	"StrProducto": detalle.StrProducto,
    //	"IntGratis": detalle.IntGratis,
    //	"IntBienCubierto": detalle.IntBienCubierto,
    //	"IntCantidad": detalle.IntCantidad,
    //	"IntValorUnitario": detalle.IntValorUnitario,
    //	"IdSeguridad": detalle.IdSeguridad,
    //	"IntPorDescuento": detalle.IntPorDescuento,
    //	"IntValorDescuento": detalle.IntValorDescuento,
    //	"CantidadMaxima": detalle.CantidadMaxima
    //}

    //angular.element('#PuntoDeVentaController').scope().GuardarDetalleDocumentoCtrl(detalle);

}

//Actualizar Detalle fuera del controlador
function ActualizarDocumentoDetalle(detalle, id) {

    //if (detalle.IdSeguridad != "" && detalle.IdSeguridad != undefined) {

    //	if (detalle.IdSeguridad == "null") {
    //		DevExpress.ui.notify("El detalle actual no tiene id de seguridad", 'error', 3000);
    //		return false;
    //	}
    //	detalle = {
    //		"IdSeguridad": detalle.IdSeguridad,
    //		"IntTransaccion": detalle.IntTransaccion,
    //		"IntDocumento": detalle.IntDocumento,
    //		"StrProducto": detalle.StrProducto,
    //		"IntGratis": detalle.IntGratis,
    //		"IntBienCubierto": detalle.IntBienCubierto,
    //		"IntCantidad": detalle.IntCantidad,
    //		"IntValorUnitario": detalle.IntValorUnitario,
    //		"IdSeguridad": detalle.IdSeguridad,
    //		"IntPorDescuento": detalle.IntPorDescuento,
    //		"IntValorDescuento": detalle.IntValorDescuento,
    //	}
    //	angular.element('#PuntoDeVentaController').scope().GuardarDetalleDocumentoCtrl(detalle, index);
    //}

    //	$("#txtDocumento_Detalle_Boton_" + index).dxButton("instance")._clickAction();
    //$("#txtDocumento_Detalle_Boton_" + id).dxButton({
    //	validationGroup: "ValidarGestionDocumentoDetalle_" + id,
    //}).dxButton("instance")._clickAction();
    $("#txtDocumento_Detalle_Boton_" + id).trigger("dxclick");
}

function PuntoDeVenta_AbrirModalDocumentoDetalleProductos(control, tipo) {
    //Asignamos el nombre del control que esta solicitando la busqueda del producto
    documento_idControlProducto = control;

    if (event.keyCode == "115" || tipo == "Boton") {

        //Obtener_F4_Prodcuto(0);
        abrirModal("PuntoDeVenta_modalF4Productos");
        //Envio el foco al filtro de busqueda
        $('#txtFiltroCodigo_F4Producto').val("");
        var txtconId = $('#txtFiltroCodigo_F4Producto');
        if (txtconId.length == 0) {
            $('#gridF4Productos :input:first').attr('id', 'txtFiltroCodigo_F4Producto');
        }

        //$('#txtFiltroCodigo_F4Producto').keydown(function (event) {
        //	if (event.keyCode == 40) {
        //		$('#gridF4Productos tr:eq(2)').focus();
        //	}
        //});

        //$('#gridF4Productos').dxDataGrid({ focusedRowIndex: 0 });

        //try {
        //	$('#txtFiltroCodigo_F4Producto').focus();
        //} catch (e) {

        //}

        ////*********Se agrega procedimiento para crear funciones de teclas en el grid
        $('#gridF4Productos :input:eq(1)').focus();
        $('#gridF4Productos :input:first').attr('id', 'txtFiltroCodigo_');
        $('#gridF4Productos :input:first').attr('tabindex', '1000000');
        $('#gridF4Productos :input:eq(1)').attr('tabindex', '1000001');
        $('#gridF4Productos :input:eq(1)').attr('id', 'txtFiltroDescripcion_');
        $('#txtFiltroCodigo_').attr('title', 'Para buscar por la descripción presione la tecla enter o la tecla Tab');
        $('#txtFiltroCodigo_').keydown(function (event) {
            if (event.keyCode == 39) {
                $('#txtFiltroDescripcion_').focus();
            }
            if (event.keyCode == 40) {
                $('#gridF4Productos').dxDataGrid({ focusedRowIndex: 0 });
                $('#gridF4Productos tr:eq(2)').focus();
            }
        });
        $('#txtFiltroDescripcion_').keydown(function (event) {
            if (event.keyCode == 37) {
                $('#txtFiltroCodigo_').focus();
            } if (event.keyCode == 40) {
                $('#gridF4Productos').dxDataGrid({ focusedRowIndex: 0 });
                $('#gridF4Productos tr:eq(2)').focus();
            }
        });
        $('#txtFiltroCodigo_').focus(function () {
            $('#gridF4Productos').dxDataGrid({ focusedRowIndex: -1 });
            foco_campo_actual_ = 'codigo';
        });
        $('#txtFiltroDescripcion_').focus(function () {
            $('#gridF4Productos').dxDataGrid({ focusedRowIndex: -1 });
            foco_campo_actual_ = 'descripcion';
        });

        $('#gridF4Productos').dxDataGrid("instance").clearFilter();
    }
}

//************Validaciones
//Tecla Enter Producto
function ValidarCodigo(indice) {
    documento_idControlProducto = indice;
    var Producto = $('#txtDocumento_Detalle_Producto_cursor_' + indice).val();
    $('#txtDocumento_Detalle_Descripcion_' + indice).text("");
    if (Producto != undefined && Producto != "") {
        Obtener_F4_Prodcuto(Producto);
    }
}

function Detalle_Pendiente_Por_Actualizar(index) {
    $("#txtDocumento_Detalle_Boton_" + index).show();
    $("#txtDocumento_Detalle_Boton_" + index).dxButton({ accessKey: "si" });
    //$("#txtDocumento_Detalle_Boton_" + index).dxButton({ visible: true });
}

function Detalle_Documento_actualizado(index) {
    $("#txtDocumento_Detalle_Boton_" + index).hide();
    $("#txtDocumento_Detalle_Boton_" + index).dxButton({ accessKey: "no" });
    //$("#txtDocumento_Detalle_Boton_" + index).dxButton({ visible: false });
}

var datos_totales_manuales = [
{ Codigo: 0, Descripcion: 'A', },
{ Codigo: 1, Descripcion: 'M', },
{ Codigo: 2, Descripcion: 'NB', },
];

/**
 * Funciones para configurar listas en la vista Punto de Venta
 */
// GENERAL
// Lista Transacciones
function Set_PuntoDeVenta_Transaccion(IntTransaccion) {
    $('#PuntoDeVenta_Transaccion').dxLookup({ value: IntTransaccion });
}
function Actualiza_TabIndex_PuntoDeVenta_Transaccion(index) {
    $("#PuntoDeVenta_Transaccion").dxLookup({ tabIndex: index });
}

// Lista Terceros
function Desbloquear_PuntoDeVenta_Tercero() {
    $('#PuntoDeVenta_Tercero').dxLookup({ disabled: false, visible: true });
}
function Bloquear_PuntoDeVenta_Tercero() {
    $('#PuntoDeVenta_Tercero').dxLookup({ disabled: true, visible: false });
}
function Actualiza_TabIndex_PuntoDeVenta_Tercero(index) {
    $("#PuntoDeVenta_Tercero").dxLookup({ tabIndex: index });
}
function Set_PuntoDeVenta_Tercero(Tercero) {
    $('#PuntoDeVenta_Tercero').dxLookup({ value: Tercero });
}

// Lista Vendedores
function Desbloquear_PuntoDeVenta_Vendedor() {
    $("#PuntoDeVenta_Vendedor").dxLookup({ disabled: false, visible: true });
}
function Bloquear_PuntoDeVenta_Vendedor() {
    $("#PuntoDeVenta_Vendedor").dxLookup({ disabled: true, visible: false });
}
function Actualiza_TabIndex_PuntoDeVenta_Vendedor(index) {
    $("#PuntoDeVenta_Vendedor").dxLookup({ tabIndex: index });
}
function Set_PuntoDeVenta_Vendedor(Vendedor) {
    $("#PuntoDeVenta_Vendedor").dxLookup({ value: Vendedor });
}

// Lista Bodegas
function Desbloquear_PuntoDeVenta_Bodega() {
    $("#PuntoDeVenta_Bodega").dxLookup({ disabled: false, visible: true });
}
function Bloquear_PuntoDeVenta_Bodega() {
    $("#PuntoDeVenta_Bodega").dxLookup({ disabled: true, visible: false });
}
function Actualiza_TabIndex_PuntoDeVenta_Bodega(index) {
    $("#PuntoDeVenta_Bodega").dxLookup({ tabIndex: index });
}
function Set_PuntoDeVenta_Bodega(Bodega) {
    $("#PuntoDeVenta_Bodega").dxLookup({ value: Bodega });
}

//Lista Parametro 1 Doc
function Desbloquear_PuntoDeVenta_Parametro1Doc() {
    $("#PuntoDeVenta_Parametro1").dxLookup({ disabled: false, visible: true });
}
function Bloquear_PuntoDeVenta_Parametro1Doc() {
    $("#PuntoDeVenta_Parametro1").dxLookup({ disabled: true, visible: false });
}
function Actualiza_TabIndex_PuntoDeVenta_Parametro1Doc(index) {
    $("#PuntoDeVenta_Parametro1").dxLookup({ tabIndex: index });
}
function Set_PuntoDeVenta_Parametro1Doc(Parametro) {
    $("#PuntoDeVenta_Parametro1").dxLookup({ value: Parametro });
}


// Lista BodegasD
function Desbloquear_PuntoDeVenta_Bodega_D() {
    $("#PuntoDeVenta_Bodega_D").dxLookup({ disabled: false, visible: true });
}
function Bloquear_PuntoDeVenta_Bodega_D() {
    $("#PuntoDeVenta_Bodega_D").dxLookup({ disabled: true, visible: false });
}
function Actualiza_TabIndex_PuntoDeVenta_Bodega_D(index) {
    $("#PuntoDeVenta_Bodega_D").dxLookup({ tabIndex: index });
}
function Set_PuntoDeVenta_Bodega_D(BodegaD) {
    $("#PuntoDeVenta_Bodega_D").dxLookup({ value: BodegaD });
}

// Documento de referencia
function mostrar_documento_referencia(habilitar_doc_referencia) {
    $("#txtDocumento_Referencia").dxNumberBox({ disabled: habilitar_doc_referencia, visible: !habilitar_doc_referencia });
}

// Fecha de vencimiento
function mostrar_documento_fecha_vence(mostrar_fecha_vence) {
    $("#PuntoDeVenta_Fecha_Vence").dxDateBox({ disabled: mostrar_fecha_vence, visible: !mostrar_fecha_vence });
}

// Lista Transacciones Referencia
function Desbloquear_Documento_transaccion_ref() {
    $("#Documento_transaccion_ref").dxLookup({ disabled: false, visible: true });
}
function Bloquear_Documento_transaccion_ref() {
    $("#Documento_transaccion_ref").dxLookup({ disabled: true, visible: false });
}
function Actualiza_TabIndex_Documento_transaccion_ref(index) {
    $("#Documento_transaccion_ref").dxLookup({ tabIndex: index });
}
function Set_Documento_transaccion_ref(transaccion_ref) {
    $("#Documento_transaccion_ref").dxLookup({ value: transaccion_ref });
}

// Descuento
function mostrar_documento_descuento(mostrar_descuento) {
    $("#PuntoDeVenta_Descuento").dxNumberBox({ disabled: mostrar_descuento, visible: !mostrar_descuento });
}

// Lista Clases
function Desbloquear_Documento_CboDocumentoClase() {
    $("#Documento_CboDocumentoClase").dxLookup({ disabled: false, visible: true });
}
function Bloquear_Documento_CboDocumentoClase() {
    $("#Documento_CboDocumentoClase").dxLookup({ disabled: true, visible: false });
}
function Actualiza_TabIndex_Documento_CboDocumentoClase(index) {
    $("#Documento_CboDocumentoClase").dxLookup({ tabIndex: index });
}
function Set_Documento_CboDocumentoClase(clase) {
    $("#Documento_CboDocumentoClase").dxLookup({ value: clase });
}

// Fecha
function mostrar_documento_fecha(habilitar_fecha_doc) {
    $("#PuntoDeVenta_txtDocumento_Fecha").dxDateBox({ disabled: habilitar_fecha_doc, visible: !habilitar_fecha_doc, });
}

// Lista Formas de pago
function Desbloquear_PuntoDeVenta_FormasPagoDIAN() {
    $("#PuntoDeVenta_FormasPagoDIAN").dxLookup({ disabled: false, visible: true });
}
function Bloquear_PuntoDeVenta_FormasPagoDIAN() {
    $("#PuntoDeVenta_FormasPagoDIAN").dxLookup({ disabled: true, visible: false }).dxValidator({ validationRules: [] });
}
function Actualiza_TabIndex_PuntoDeVenta_FormasPagoDIAN(index) {
    $("#PuntoDeVenta_FormasPagoDIAN").dxLookup({ tabIndex: index });
}
function Set_PuntoDeVenta_FormasPagoDIAN(FormaPagoDIAN) {
    $("#PuntoDeVenta_FormasPagoDIAN").dxLookup({ value: FormaPagoDIAN });
}

// Plazo
function mostrar_documento_plazo(mostrar_plazo) {
    $("#txtDocumento_Plazo").dxNumberBox({ disabled: mostrar_plazo, visible: !mostrar_plazo });
}

// Cartera
function mostrar_puntoDeVenta_cartera(deshabilitar) {
    //$("#PuntoDeVenta_Cartera").dxCheckBox({ disabled: mostrar_cartera, visible: !mostrar_cartera });
    $("#PuntoDeVenta_Cartera").dxCheckBox({ disabled: deshabilitar, tabIndex: -1 });
}

// UBICACIÓN
// Lista Sucursales
function Desbloquear_Documento_Sucursal() {
    $("#Documento_Sucursal").dxLookup({ disabled: false, visible: true });
}
function Bloquear_Documento_Sucursal() {
    $("#Documento_Sucursal").dxLookup({ disabled: true, visible: false });
}
function Actualiza_TabIndex_Documento_Sucursal(index) {
    $("#Documento_Sucursal").dxLookup({ tabIndex: index });
}
function Set_Documento_Sucursal(Sucursal) {
    $("#Documento_Sucursal").dxLookup({ value: Sucursal });
}

// Lista Centros de Costo
function Desbloquear_Documento_Ccosto() {
    $("#Documento_Ccosto").dxLookup({ disabled: false, visible: true });
}
function Bloquear_Documento_Ccosto() {
    $("#Documento_Ccosto").dxLookup({ disabled: true, visible: false });
}
function Actualiza_TabIndex_Documento_Ccosto(index) {
    $("#Documento_Ccosto").dxLookup({ tabIndex: index });
}
function Set_Documento_Ccosto(Ccosto) {
    $("#Documento_Ccosto").dxLookup({ value: Ccosto });
}

// Lista Subcentros de Costo
function Desbloquear_Documento_SubCcosto() {
    $("#Documento_SubCcosto").dxLookup({ disabled: false, visible: true });
}
function Bloquear_Documento_SubCcosto() {
    $("#Documento_SubCcosto").dxLookup({ disabled: true, visible: false });
}
function Actualiza_TabIndex_Documento_SubCcosto(index) {
    $("#Documento_SubCcosto").dxLookup({ tabIndex: index });
}
function Set_Documento_SubCcosto(SubCcosto) {
    $("#Documento_SubCcosto").dxLookup({ value: SubCcosto });
}

// Lista Monedas
function Desbloquear_Documento_Moneda() {
    $("#Documento_Moneda").dxLookup({ disabled: false, visible: true });
}
function Bloquear_Documento_Moneda() {
    $("#Documento_Moneda").dxLookup({ disabled: true, visible: false });
}
function Actualiza_TabIndex_Documento_Moneda(index) {
    $("#Documento_Moneda").dxLookup({ tabIndex: index });
}
function Set_Documento_Moneda(Moneda) {
    $("#Documento_Moneda").dxLookup({ value: Moneda });
}

// Lista Notas DIAN
function Desbloquear_Documento_NotasDIAN() {
    $("#Documento_NotasDIAN").dxLookup({ disabled: false, visible: true });
}
function Bloquear_Documento_NotasDIAN() {
    $("#Documento_NotasDIAN").dxLookup({ disabled: true, visible: false });
}
function Actualiza_TabIndex_Documento_NotasDIAN(index) {
    $("#Documento_NotasDIAN").dxLookup({ tabIndex: index });
}
function Set_Documento_NotasDIAN(NotasDIAN) {
    $("#Documento_NotasDIAN").dxLookup({ value: NotasDIAN.toString() });
}
function Actualiza_Maestro_Documento_NotasDIAN(listaNotasDIAN) {
    $("#Documento_NotasDIAN").dxLookup({ dataSource: listaNotasDIAN });
}

// Referencia 1
function mostrar_documento_referencia1(mostrar_referencia_1) {
    $("#txtDocumento_Referencia1").dxTextBox({ disabled: mostrar_referencia_1, visible: !mostrar_referencia_1 });
}

// Lista Pedidos
function Desbloquear_Documento_Pedido() {
    $("#Documento_Pedido").dxLookup({ disabled: false, visible: true });
    //$("#Documento_Pedido").dxLookup({ disabled: false });
}
function Bloquear_Documento_Pedido() {
    $("#Documento_Pedido").dxLookup({ disabled: true, visible: false });
    //$("#Documento_Pedido").dxLookup({ disabled: true });
}
function Actualiza_TabIndex_Documento_Pedido(index) {
    $("#Documento_Pedido").dxLookup({ tabIndex: index });
}
function Set_Documento_Pedido(Pedido) {
    $("#Documento_Pedido").dxLookup({ value: Pedido });
}
function Actualiza_Maestro_Documento_Pedido(listaPedidos) {
    $("#Documento_Pedido").dxLookup({ dataSource: listaPedidos });
}

// Lista Conceptos documento adicional
function Desbloquear_Documento_Cpto_Doc_Adicional() {
    $("#Documento_Cpto_Doc_Adicional").dxLookup({ disabled: false, visible: true });
}
function Bloquear_Documento_Cpto_Doc_Adicional() {
    $("#Documento_Cpto_Doc_Adicional").dxLookup({ disabled: true, visible: false });
}
function Actualiza_TabIndex_Documento_Cpto_Doc_Adicional(index) {
    $("#Documento_Cpto_Doc_Adicional").dxLookup({ tabIndex: index });
}
function Set_Documento_Cpto_Doc_Adicional(ConceptoDocAdicional) {
    $("#Documento_Cpto_Doc_Adicional").dxLookup({ value: ConceptoDocAdicional });
}
//function Actualiza_Maestro_Documento_Cpto_Doc_Adicional(listaConceptos) {
//    $("#Documento_Cpto_Doc_Adicional").dxLookup({ dataSource: listaConceptos });
//}

// Fecha 1
function mostrar_documento_fecha1(mostrar_fecha1) {
    $("#txtDocumento_Fecha1").dxDateBox({ disabled: mostrar_fecha1, visible: !mostrar_fecha1 });
}

// Fecha 2
function mostrar_documento_fecha2(mostrar_fecha2) {
    $("#txtDocumento_Fecha2").dxDateBox({ disabled: mostrar_fecha2, visible: !mostrar_fecha2 });
}

// Fecha 3
function mostrar_documento_fecha3(mostrar_fecha3) {
    $("#txtDocumento_Fecha3").dxDateBox({ disabled: mostrar_fecha3, visible: !mostrar_fecha3 });
}

// Fecha 4
function mostrar_documento_fecha4(mostrar_fecha4) {
    $("#txtDocumento_Fecha4").dxDateBox({ disabled: mostrar_fecha4, visible: !mostrar_fecha4 });
}

/**
 * Modal Cargar Pedidos
 */
// Transacción pedido
function Set_Documento_Transaccion_Pedido(transaccion) {
    $("#Documento_Transaccion_Pedido").dxLookup({ value: transaccion });
}

// Abrir punto de venta
function PuntoDeVenta_IrGestion() {
    // Cerrar modal
    $("#modal_SeleccionarCaja").hide();

    // Abrir Punto de venta
    $("#frmPuntoDeVenta").show();
}

function PuntoDeVenta_IrElegirCaja() {
    // Cerrar modal
    $("#modal_SeleccionarCaja").show();

    // Abrir Punto de venta
    $("#frmPuntoDeVenta").hide();
}
