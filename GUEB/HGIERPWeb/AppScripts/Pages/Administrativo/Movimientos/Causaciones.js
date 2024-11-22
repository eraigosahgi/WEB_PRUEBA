
//variables globales del documento
var causacion_idControlProducto = "";
var causacion_detalle_activo = {};
var causacion_detalle_pendiente = [];
var Datos_F4_Producto = [];
var consecutivoCausacion = 0;
var documento_detalle_modificado = false;

var Documento_Causacion_Indice = 100;

var documento_productos = [];

var AlmacenDocumentosDetalleCausaciones = new DevExpress.data.ArrayStore({
    key: "IdSeguridad",
    data: documento_productos,
});

var guardando_detalle_causacion_en_proceso = false;

//Variables del formulario
var UltimoDocumentoConsultado = "";
var txt_hgi_Causacion_idSeguridad = "";
var txt_hgi_Causacion_fecha = new Date().toDateString();
var txt_hgi_Causacion_DocRef = "0";
var txt_hgi_Causacion = "";
var txt_hgi_Documento_Plazo = "0";
var txt_hgi_Documento_Descuento = "0";
var txt_hgi_Causacion_fecha_vence = new Date().toDateString();
//var txt_hgi_Documento_fecha1 = new Date().toDateString();
//var txt_hgi_Documento_fecha2 = new Date().toDateString();
//var txt_hgi_Documento_fecha3 = new Date().toDateString();
//var txt_hgi_Documento_fecha4 = new Date().toDateString();
var txt_hgi_documento_observaciones = "";
var txt_hgi_documento_totales_manuales = 0;
var txt_hgi_Causacion_Clase = "0";
var configuracion_transaccion_documento_causacion = {
    configuracion_transaccion_documento_causacion: 0,
    fecha_inicial_periodo: txt_hgi_Causacion_fecha,
    existencia: false,
    control_existencias: 0,
    costo: false,
    control_costo: 0,
    cantidad_minima: 1,
    valida_precio_minimo: false,
    det_mostrar_costo: false,
    det_capturar_costo: false,
    det_valida_cantidad: false,
    det_cantidad_minima: 0,
    det_mostrar_valordesc: false,
    det_mostrar_pordesc: false,
    det_mostrar_sucursal: false,
    det_mostrar_ccosto: false,
    det_mostrar_subccosto: false,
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
    encabezado_maneja_Clase: false,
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
    naturaleza: ""

};
var documento_maneja_consecutivo = false;
var txt_hgi_Documento_Referencia1 = "";

var
Datos_DocumentosCausacionesPago_Fecha,
Datos_DocumentosCausacionesPago_F_Pago,
Datos_DocumentosCausacionesPago_Banco,
Datos_DocumentosCausacionesPago_Pago,
Datos_DocumentosCausacionesPago_Diferencia,
Datos_DocumentosCausacionesPago_Observaciones;

var guardando_detalle_causacion_en_proceso = false;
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

var detalle_causacion_en_blanco = {
    habilitar_documento: true,
    detalles: [{
        "IdSeguridad": "",
        "IntTipoRecibo": "",
        "IntRecibo": "",
        "IntRegistro": "",
        "Cpto": "",
        "StrCuentaNIIF": "",
        "StrCuentaPCGA": "",
        "Tercero": "",
        "DocRef": "",
        "Valor": "",
        "Base": "",
        "Base2": "",
        "Detalle": "",
        "N": "",
        "Tipo": "",
        "Grupo": ""
    }]
}

var txtDocumentoCausacion_Lista_Transacciones = "";
var txtDocumentoCausacion_Numero_Documento = "";
var fecha_inicio = new Date().toDateString();
var fecha_fin = new Date().toDateString();
var now = new Date().toDateString();

//Controlador de consulta de DocumentosCausaciones
app.controller('DocumentosCausacionesConsultaController', function DocumentosCausacionesConsultaController($scope, $rootScope, $location, SrvComboTabla, SrvDocumentosCausaciones, SrvTransacciones) {

    txtDocumentoCausacion_Lista_Transacciones = "";
    txtDocumentoCausacion_Numero_Documento = "";
    fecha_inicio = new Date().toDateString();
    fecha_fin = new Date().toDateString();
    now = new Date().toDateString();

    //Tercero
    SrvComboTabla.ObtenerFiltro({
        Titulo: "Tercero",
        Nombre: 'Filtro_Causacion_Tercero',
        //urlapi: '/api/Terceros/Consultar?valida_permiso=false',
        urlapi2: '/api/Terceros/Consultar?valida_permiso=false',
        urlapi3: '/api/Terceros/ConsultarPorCodigo?codigo_identificacion=',
        ValidarVacio: true,
        index: 4,
        LargoCodigo: 4,
        LargoTexto: 8,
        Campo_Seguridad: "IdSeguridad",
        EsFiltro: true
    }).then(function (Datos) {
        $scope.Filtro_Causacion_Tercero = Datos;
    });

    // Fecha inicial
    $("#Causacion_Consulta_FechaInicial").dxDateBox({
        value: now,
        width: '100%',
        displayFormat: "yyyy-MM-dd",
        onValueChanged: function (data) {
            fecha_inicio = new Date(data.value).toDateString();
            $("#Causacion_Consulta_FechaFinal").dxDateBox({ min: fecha_inicio });
        }
    });

    // Fecha final
    $("#Causacion_Consulta_FechaFinal").dxDateBox({
        value: now,
        width: '100%',
        displayFormat: "yyyy-MM-dd",
        onValueChanged: function (data) {
            fecha_fin = new Date(data.value).toDateString();
            $("#Causacion_Consulta_FechaInicial").dxDateBox({ max: fecha_fin });
        }
    });

    //Carga de transacciones
    SrvTransacciones.ObtenerCausacionesSinPermiso().then(function (datos) {
        var DocumentosCausacionesDatosTransacciones = function () {
            return new DevExpress.data.CustomStore({
                loadMode: "raw",
                key: "Codigo",
                load: function () {
                    return JSON.parse(JSON.stringify(datos));
                }
            });
        };

        // Transacción
        $("#Causacion_Transaccion").dxDropDownBox({
            dropDownOptions: { width: 500 },
            valueExpr: "Codigo",
            placeholder: "Seleccionar transacción",
            displayExpr: "Descripcion",
            showClearButton: true,
            dataSource: DocumentosCausacionesDatosTransacciones(),
            contentTemplate: function (e) {
                var value = e.component.option("value"),
					$dataGrid = $("<div>").dxDataGrid({
					    dataSource: e.component.option("dataSource"),
					    allowColumnResizing: true,
					    columns: [
						    {
						        caption: "ID",
						        dataField: "Codigo",
						        width: "15%"
						    },
						    {
						        caption: "Descripción",
						        dataField: "Descripcion",
						        title: "Descripcion",
						    }
					    ],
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
					        txtDocumentoCausacion_Lista_Transacciones = keys;
					    }
					});

                dataGrid = $dataGrid.dxDataGrid("instance");

                e.component.on("valueChanged", function (args) {
                    var value = args.value;
                    dataGrid.selectRows(value, false);
                    $("#Causacion_Transaccion").dxDropDownBox({
                        buttons: [{
                            name: "btnaceptar",
                            location: "before",
                            options: {
                                icon: "check",
                                type: "default",
                                visible: true,
                                onClick: function () {
                                    $("#Causacion_Transaccion").dxDropDownBox("instance").close();
                                    $("#Causacion_Transaccion").dxDropDownBox({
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
        // Fecha inicial
        $("#Causacion_Consulta_FechaInicial").dxDateBox({ value: new Date().toDateString() });
        // Fecha final
        $("#Causacion_Consulta_FechaFinal").dxDateBox({ value: new Date().toDateString() });
    });

    // Número de documento
    $("#Causacion_NumeroDocumento").dxNumberBox({
        onValueChanged: function (data) {
            txtDocumentoCausacion_Numero_Documento = data.value;
        }
    });

    // Botón Consultar
    $scope.ButtonOptionsConsultar = {
        text: 'Consultar',
        type: 'default',
        tabIndex: 5,
        onClick: function (e) {
            $rootScope.ObtenerDocumentosCausaciones(txtDocumentoCausacion_Lista_Transacciones, fecha_inicio, fecha_fin, txtDocumentoCausacion_Numero_Documento, txt_hgi_Filtro_Causacion_Tercero);

            var filtros = {
                transacciones: (txtDocumentoCausacion_Lista_Transacciones == undefined || txtDocumentoCausacion_Lista_Transacciones == "") ? "" : txtDocumentoCausacion_Lista_Transacciones,
                fecha_inicio: new Date(fecha_inicio).toDateString(),
                fecha_fin: new Date(fecha_fin).toDateString(),
                documento: (txtDocumentoCausacion_Numero_Documento == undefined || txtDocumentoCausacion_Numero_Documento == "") ? "" : txtDocumentoCausacion_Numero_Documento,
                tercero: (txt_hgi_Filtro_Causacion_Tercero == undefined || txt_hgi_Filtro_Causacion_Tercero == "") ? "" : txt_hgi_Filtro_Causacion_Tercero
            };

            var filtrojson = JSON.stringify(filtros);
            sessionStorage.setItem("Filtro_DocumentosCausaciones", filtrojson);
        }
    };

    //Obtener lista de DocumentosCausaciones
    $rootScope.ObtenerDocumentosCausaciones = function (Transacciones, f_inicio, f_fin, Documento, Tercero) {
        SrvDocumentosCausaciones.ObtenerGeneral(Transacciones, f_inicio, f_fin, Documento, Tercero).then(function (DocumentosCausaciones) {
            EliminarCausacion = DocumentosCausaciones.Eliminar;
            Editar = DocumentosCausaciones.Editar;
            Agregar = DocumentosCausaciones.Ingresar;
            DocumentosCausaciones = DocumentosCausaciones.Datos;
            $("#ListagridDocumentosCausaciones").dxDataGrid({
                "export": {
                    enabled: true,
                    fileName: "DocumentosCausaciones",
                    id: "BtnExportar",
                    allowExportSelectedData: false, texts: { exportAll: "Exportar a Excel" }
                },
                dataSource: DocumentosCausaciones,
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
                paging: {
                    pageSize: 10
                },
                pager: {
                    showPageSizeSelector: true,
                    allowedPageSizes: [10, 15, 20],
                    showInfo: true
                },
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
                                $rootScope.ObtenerDocumentosCausaciones(txtDocumentoCausacion_Lista_Transacciones, fecha_inicio, fecha_fin, txtDocumentoCausacion_Numero_Documento, txt_hgi_Filtro_Causacion_Tercero);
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

					            // Limpiar datos formulario
					            $("#lbl_causacion_ultimo_documento").text('');
					            Set_Causacion_Transaccion('');
					            txt_hgi_Causacion = "";
					            LimpiarCausacion();

					            // Mostrar formulario de gestión
					            DocumentosCausacionesIrAGestion();

					            // Enfocar campo Transacciones
					            //var indexTransaccion = $("#txt_lista_Causacion_Transaccion").dxLookup("instance").option().tabIndex;
					            //indexTransaccion = indexTransaccion - 1;
					            //envia_foco_al_siguiente_campo(indexTransaccion);
					            $("#txt_filtro_Causacion_Transaccion").focus();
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
                        $("#ListagridDocumentosCausaciones").dxDataGrid("instance").refresh();
                    }
                },
                onCellPrepared: function (options) {
                    var fieldData = options.value,
						fieldHtml = "";
                    try {
                        if (options.column.dataField == "IntTotal" || options.column.dataField == "IntValor" || options.column.dataField == "IntSubtotal" || options.column.dataField == "IntDDescuento" || options.column.dataField == "IntVrImpuesto1" || options.column.dataField == "IntIva" || options.column.dataField == "IntNeto" || options.column.dataField == "IntRetFte") {
                            if (fieldData != undefined) {
                                var resultado = FormatoHgi.monto(fieldData, ptro_gen_valor_decimales);
                                options.cellElement.html(resultado);
                            }
                        }
                    } catch (err) { }
                },
                columns: [
				    {
				        caption: "Gestión",
				        width: 70,
				        showInColumnChooser: false,
				        cellTemplate: function (container, options) {

				            //var linkPDF = (options.data.facturae.StrRutaPDF != null && options.data.facturae.StrRutaPDF != "") ? '<a style="margin-top:-15px; margin-left:10px; display: inline-block;"   href="' + options.data.facturae.StrRutaPDF + '" target="_blank"; class="icon-file-pdf" title="ver PDF"></a>' : ""
				            var linkPDF = '<a style="margin-left:10px; display: inline-block; cursor:pointer;" title="Imprimir" class="icon-file-pdf" title="ver PDF"></a>';

				            try {
				                Editar = (Editar == true || Editar == "visibility") ? "visibility" : "hidden";
				            } catch (e) { }

				            try {
				                EliminarCausacion = (EliminarCausacion == true || EliminarCausacion == "visibility") ? "visibility" : "hidden";
				            } catch (e) { }

				            $("<div style='display: flex; justify-content: space-around; flex-wrap: nowrap;'>")
                            .append(
                                $("<a style='scale: 1.2; text-decoration: none; display:inline-block' title='Ver' class='dx-link dx-link-edit dx-icon-info dx-ver-gestion'></a>&nbsp;&nbsp; ").dxButton({
                                    elementAttr: { title: "Ver" },
                                    onClick: function () {
                                        sessionStorage.setItem("DocCausacionEdit", options.data.IdSeguridad);
                                        $rootScope.EditarCausacion();
                                    }
                                }).removeClass("dx-button dx-button-normal dx-widget")
                            )
                            //.append(
							//    $("<a style=' display: inline-block;  margin-right:10px; visibility:" + Editar + " '  title='Editar' class='dx-link dx-link-edit dx-icon-edit' ></a>&nbsp;&nbsp; ").dxButton({
							//        elementAttr: { title: "Editar" },
							//        onClick: function () {
							//            sessionStorage.setItem("DocCausacionEdit", options.data.IdSeguridad);
							//            $rootScope.EditarCausacion();
							//        }
							//    }).removeClass("dx-button dx-button-normal dx-widget")
						    //).append(
							//    $("<a style=' display: inline-block; visibility:" + EliminarCausacion + "' class='dx-link dx-link-delete dx-icon-trash'></a>&nbsp;&nbsp;").dxButton({
							//        elementAttr: { title: "Eliminar" },
							//        onClick: function () {
							//            LoadSwalConfirm('error', 'Proceso', '¿Desea eliminar el registro ?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', EliminarDocumento, options.data.IdSeguridad);
							//        }
							//    }).removeClass("dx-button dx-button-normal dx-widget")
						    //)
                            .append(
								    $(linkPDF).dxButton({
								        elementAttr: { title: "Vista Previa" },
								        onClick: function () {

								            if (options.data.tipo_documento > 0) {
								                if (options.data.facturae.StrRutaPDF != null && options.data.facturae.StrRutaPDF) {
								                    window.open(options.data.facturae.StrRutaPDF);
								                } else {

								                    if (options.data.IdSeguridad == null) {
								                        LoadSwalBasic('error', 'Proceso', "Documento sin Id de Seguridad", 'btn btn-danger', 'Aceptar');
								                    } else {
								                        //SrvDocumentosCausacionesElectronicos.ObtenerDocumento(options.data.IdSeguridad, options.data.StrTransaccion).then(function (data) {
								                        //	if (data.Ruta_Plataforma != "No se encontró una configuración para el ambiente y la versión solicitados.") {
								                        //		window.open(data.Ruta_Plataforma + "/Views/ReportDesigner/ReportViewer.aspx?Documento=" + data.Documento + "&Configuracion=" + data.Configuracion);
								                        //	} else {
								                        //		LoadSwalBasic('error', 'Proceso', "Debe configurar un ambiente en la transacción", 'btn btn-danger', 'Aceptar');
								                        //	}
								                        //});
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
						    ).append($("")).appendTo(container);
				        }
				    },
                    {
                        caption: "Transacción",
                        dataField: "IntTransaccion",
                        dataType: "string",
                    },
                    {
                        caption: "Documento",
                        dataField: "IntDocumento",
                        dataType: "string",
                    },
                    {
                        caption: "Doc. Ref",
                        dataField: "IntDocRef",
                        dataType: "string",
                        visible: false
                    },
                    {
                        caption: "Fecha",
                        dataField: "DatFecha",
                        dataType: "date",
                        format: "yyyy-MM-dd",
                    },
                    {
                        caption: "Vencimiento",
                        dataField: "DatVencimiento",
                        dataType: "date",
                        format: "yyyy-MM-dd",
                        visible: false
                    },
                    {
                        caption: "Identificación",
                        dataField: "StrTercero",
                    },
                    {
                        caption: "Nombre",
                        dataField: "Nombre_Tercero",
                        dataType: "string"
                    },
				    {
				        caption: "Total",
				        dataField: "IntTotal",
				    },
                    {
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
                ],
                //Totales
                summary: {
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
            if (sessionStorage.getItem("Filtro_DocumentosCausaciones") != undefined) {
                //Consulta la información guarda en cache
                var datos = JSON.parse(sessionStorage.getItem("Filtro_DocumentosCausaciones"));
                if (datos.tercero != "") {
                    try {
                        Set_Filtro_Causacion_Tercero(datos.tercero);
                    } catch (e) {

                    }
                }
            }


        });
    }

    if (sessionStorage.getItem("Filtro_DocumentosCausaciones") != undefined) {
        //Consulta la información guarda en cache
        var datos = JSON.parse(sessionStorage.getItem("Filtro_DocumentosCausaciones"));
        $rootScope.ObtenerDocumentosCausaciones(datos.transacciones, datos.fecha_inicio, datos.fecha_fin, datos.documento, datos.tercero);

        setTimeout(function () {

            txtDocumentoCausacion_Lista_Transacciones = datos.transacciones;
            $("#Causacion_Transaccion").dxDropDownBox({ value: datos.transacciones });
            $("#Causacion_Consulta_FechaInicial").dxDateBox({ value: new Date(datos.fecha_inicio).toDateString() });
            $("#Causacion_Consulta_FechaFinal").dxDateBox({ value: new Date(datos.fecha_fin).toDateString() });
            $("#Causacion_NumeroDocumento").dxNumberBox({ value: datos.documento });
            if (datos.tercero != "") {
                try {
                    Set_Filtro_Causacion_Tercero(datos.tercero);
                } catch (e) { }
            }
        }, 1000);
    } else {
        //Consultar con la fecha actual por defecto
        $rootScope.ObtenerDocumentosCausaciones("", new Date().toDateString(), new Date().toDateString(), "", "");
    }

    //Eliminar Causación
    function EliminarDocumento(IdSeguridad) {
        SrvDocumentosCausaciones.Eliminar(IdSeguridad).then(function (data) {
            $("#lbldocumento_existencia").text("");
            try {
                if (data != "" && data != undefined) {
                    LoadSwalBasic('error', 'Proceso', data, 'btn btn-danger', 'Aceptar');
                }
            } catch (e) {
                //Se coloca esta validación ya que no siempre llega esta propiedad
            }
            DocumentosCausacionesIrAConsulta();
            $rootScope.ObtenerDocumentosCausaciones(txtDocumentoCausacion_Lista_Transacciones, fecha_inicio, fecha_fin, txtDocumentoCausacion_Numero_Documento, txt_hgi_Filtro_Causacion_Tercero);
        });
    }

    // Ajuste Inventario Documento
    //function AjusteDocumento(IdSeguridad) {
    //	SrvDocumentosCausaciones.AjusteDocumento(IdSeguridad).then(function (data) {
    //		DevExpress.ui.notify("Documento guardado con exito", 'success', 3000);
    //		$("#txtDocumentoCausacion").val(data.IntDocumento);
    //		txt_hgi_Causacion = data.IntDocumento;
    //		txt_hgi_Causacion_idSeguridad = data.IdSeguridad;
    //		ConsultarDetalleCausacion(data);
    //	});
    //}
});

var ValidarGestionDocumentoDetalleCausacion_ = "ValidarGestionDocumentoDetalleCausacion_";

//Controlador de gestión del documento(Crear, Editar)
app.controller('DocumentosCausacionesGestionController', function DocumentosCausacionesGestionController($scope, $routeParams, $rootScope, $location, SrvComboTabla, SrvDocumentosCausaciones, SrvTransacciones, SrvTerceros, SrvPlanContable) {

    var url_pdf = '';
    var url_xml = '';
    var url_auditoria = '';
    $('#lbltituloPagina').text("Causaciones");
    $('#lblRutaPagina').text("Causaciones");

    var ValidarGestionCausacion = "ValidarGestionCausacion";
    $("#summary_causacion").dxValidationSummary({
        validationGroup: ValidarGestionCausacion
    });

    var ValidarGestionDocumentoPedido = "ValidarGestionDocumentoPedido";
    $("#summary_causacion_Pedido").dxValidationSummary({
        validationGroup: ValidarGestionDocumentoPedido
    });

    $("#summary_causacion_detalle").dxValidationSummary({
        validationGroup: ValidarGestionDocumentoDetalleCausacion_,
    });

    //Carga inicial General******************************************************************************************
    // Transacción
    SrvComboTabla.ObtenerFiltro({
        Titulo: "Transacción",
        Nombre: 'Causacion_Transaccion',
        urlapi2: '/api/Transacciones/ConsultarCausaciones',
        ValidarVacio: true,
        index: 0,
        LargoCodigo: 3,
        LargoTexto: 9,
        Nombre_Function: "TeclaEnterDocumentoCausacionTransacciones();",
        Grupo_Validacion: "ValidarGestionCausacion"
    }).then(function (Datos) {
        $scope.Causacion_Transaccion = Datos;
        setTimeout(function () {

            var id_doc_causacion_edit = sessionStorage.getItem("DocCausacionEdit");
            if (id_doc_causacion_edit == undefined || id_doc_causacion_edit == '') {
                DocumentosCausacionesIrAConsulta();
                $("#txt_filtro_Causacion_Transaccion").focus();
            } else {
                //Se puede configurar el foco de algún control para la edición
            }
        }, 1000);
    });

    $("#txtDocumentoCausacion").off("keydown");

    // Documento
    $("#txtDocumentoCausacion").keydown(function (data) {
        //
        if (data.key == "Enter") {
            $("#BtnGuardarCausacion").dxButton({ disabled: false });
            $("#BtnImprimirCausacion").dxButton({ disabled: false });
            $("#BtnEliminarCausacion").dxButton({ disabled: false });

            //Asignamos el valor del textbox a la variable
            txt_hgi_Causacion = $("#txtDocumentoCausacion").val();
            //Activamos el tab de General

            //Consultamos el documento
            ConsultarCausacionPorDocumento(txt_hgi_Causacion);
        }

        //
        //if (data.key == "F9") {
        //	if (txt_hgi_Causacion_Transaccion != "" && configuracion_transaccion_documento_causacion.encabezado_maneja_pedido) {
        //		abrirModal('modal_Documento_Pedidos');
        //		Actualiza_Maestro_Causacion_Transaccion_Pedido(Datos_hgi_Causacion_Transaccion);
        //		Set_Causacion_Transaccion_Pedido(configuracion_transaccion_documento_causacion.encabezado_pedido_transaccion);
        //		imagen_de_carga = false;
        //		SrvTransacciones.ConsultarDocumentoConsecutivo(configuracion_transaccion_documento_causacion.encabezado_pedido_transaccion).then(function (ultimo_consecutivo) {
        //			$("#Documento_Inicial_Pedido").dxNumberBox({
        //				value: ultimo_consecutivo
        //			});
        //		});

        //		$('#txt_filtro_Causacion_Transaccion_Pedido').focus();
        //	}
        //}

        //if (data.key == "F8") {
        //	if (txt_hgi_Causacion_Transaccion != "" && configuracion_transaccion_documento_causacion.encabezado_carga_documento_F8) {
        //		abrirModal('modal_Documento_Carga');
        //		Actualiza_Maestro_Causacion_Transaccion_Carga(Datos_hgi_Causacion_Transaccion);
        //		Set_Causacion_Transaccion_Carga(txt_hgi_Causacion_Transaccion);
        //		imagen_de_carga = false;
        //		SrvTransacciones.ConsultarDocumentoConsecutivo(txt_hgi_Causacion_Transaccion).then(function (ultimo_consecutivo) {
        //			$("#Documento_Carga").dxNumberBox({
        //				value: ultimo_consecutivo
        //			});
        //			txt_hgi_Causacion = ultimo_consecutivo;
        //		});

        //		$('#txt_filtro_Causacion_Transaccion_Carga').focus();
        //	}
        //}
    });

    // Validar cambio en Documento
    $("#txtDocumentoCausacion").change(function (data) {
        if (txt_hgi_Causacion_idSeguridad != "" && txt_hgi_Causacion_idSeguridad != undefined) {
            $("#BtnGuardarCausacion").dxButton({ disabled: true });
            $("#BtnImprimirCausacion").dxButton({ disabled: true });
            $("#BtnEliminarCausacion").dxButton({ disabled: true });
            $("#gridDocumentosCausaciones").dxDataGrid({ disabled: true });
        }
    });

    // Tercero
    SrvComboTabla.ObtenerFiltro({
        Titulo: "Tercero",
        Nombre: 'Causacion_Tercero',
        urlapi2: '/api/Terceros/Consultar?valida_permiso=false',
        urlapi3: '/api/Terceros/ConsultarPorCodigo?codigo_identificacion=',
        ValidarVacio: true,
        index: 1,
        LargoCodigo: 4,
        LargoTexto: 8,
        Campo_Seguridad: "IdSeguridad",
        Nombre_Function: "TeclaEnterDocumentoCausacionesTerceros();",
        Grupo_Validacion: "ValidarGestionCausacion"
    }).then(function (Datos) {
        $scope.Causacion_Tercero = Datos;
    });

    // Clase
    SrvComboTabla.ObtenerFiltro({
        Titulo: "Clase",
        Nombre: 'Causacion_Clase',
        urlapi2: '/api/Clases/ConsultarCausaciones?valida_permiso=false',
        ValidarVacio: true,
        index: 2,
        LargoCodigo: 4,
        LargoTexto: 8,
        //Campo_Seguridad: "IdSeguridad",
        //Nombre_Function: "TeclaEnterDocumentoClase();",
        Grupo_Validacion: "ValidarGestionCausacion"
    }).then(function (Datos) {
        $scope.Causacion_Clase = Datos;
    });

    // Sucursal
    SrvComboTabla.ObtenerFiltro({
        Titulo: "Sucursal",
        Nombre: 'Causacion_Sucursal',
        urlapi2: '/api/Sucursales/Consultar?valida_permiso=false',
        ValidarVacio: true,
        index: 3,
        LargoCodigo: 3,
        LargoTexto: 9,
        Nombre_Function: "TeclaEnterDocumentosCausacionesucursal();",
        Grupo_Validacion: "ValidarGestionCausacion"
    }).then(function (Datos) {
        $scope.Causacion_Sucursal = Datos;
        //setTimeout(function () {
        //	Bloquear_Causacion_Sucursal();
        //}, 1000);
    });

    // C.Costo
    SrvComboTabla.ObtenerFiltro({
        Titulo: "C. Costo",
        Nombre: 'Causacion_Ccosto',
        urlapi2: '/api/CentrosCostos/Consultar?valida_permiso=false',
        ValidarVacio: true,
        index: 4,
        LargoCodigo: 3,
        LargoTexto: 9,
        Nombre_Function: "TeclaEnterDocumentoCcosto();",
        Grupo_Validacion: "ValidarGestionCausacion"
    }).then(function (Datos) {
        $scope.Causacion_Ccosto = Datos;
        //setTimeout(function () {
        //	Bloquear_Causacion_Ccosto();
        //}, 1000);
    });

    // Sub CCosto
    SrvComboTabla.ObtenerFiltro({
        Titulo: "Sub CCosto",
        Nombre: 'Causacion_SubCcosto',
        urlapi2: '/api/SubCentrosCostos/Consultar?valida_permiso=false',
        ValidarVacio: true,
        index: 5,
        LargoCodigo: 3,
        LargoTexto: 9,
        Nombre_Function: "TeclaEnterDocumentosCausacionesubCcosto();",
        Grupo_Validacion: "ValidarGestionCausacion"
    }).then(function (Datos) {
        $scope.Causacion_SubCcosto = Datos;
        setTimeout(function () {
            Bloquear_Causacion_SubCcosto();
        }, 1000);
    });

    //Fecha del documento
    $("#txtDocumentoCausacion_Fecha").dxDateBox({
        value: txt_hgi_Causacion_fecha,
        dataType: "date",
        accessKey: "txtDocumentoCausacion_Fecha",
        displayFormat: "yyyy-MM-dd",
        tabIndex: 6,
        onValueChanged: function (data) {
            if (data.value == "") {
                txt_hgi_Causacion_fecha = "";
            } else {
                txt_hgi_Causacion_fecha = new Date(data.value).toDateString();
                $("#txtDocumentoCausacion_Fecha_Vence").dxDateBox({ min: txt_hgi_Causacion_fecha });
            }
        },
        onKeyDown: function (data) {
            if (data.event.key == "Enter") {
                TeclaEnterDocumento("txtDocumentoCausacion_Fecha");
            }
        }
    });

    //Fecha vence	
    $("#txtDocumentoCausacion_Fecha_Vence").dxDateBox({
        value: txt_hgi_Causacion_fecha_vence,
        dataType: "date",
        displayFormat: "yyyy-MM-dd",
        accessKey: "txtDocumentoCausacion_Fecha_Vence",
        tabIndex: 7,
        onValueChanged: function (data) {
            if (data.value == "" || data.value == null) {
                txt_hgi_Causacion_fecha_vence = null;
                $("#txtDocumentoCausacion_Plazo").dxNumberBox({ value: 0 });
            } else {
                txt_hgi_Causacion_fecha_vence = new Date(data.value).toDateString();
                $("#txtDocumentoCausacion_Plazo").dxNumberBox({ value: dateDiff(txt_hgi_Causacion_fecha_vence, txt_hgi_Causacion_fecha) });
            }
        },
        onKeyDown: function (data) {
            if (data.event.key == "Enter") {
                TeclaEnterDocumento("txtDocumentoCausacion_Fecha_Vence");
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionCausacion,
    });

    //Documento Referencia
    $("#txtDocumentoCausacion_Referencia").dxNumberBox({
        value: 0,
        tabIndex: 8,
        accessKey: "txtDocumentoCausacion_Referencia",
        inputAttr: {
            style: "text-align:right;",
        },
        onValueChanged: function (data) {
            txt_hgi_Causacion_DocRef = data.value;
        },
        onKeyDown: function (data) {
            if (data.event.key == "Enter") {
                TeclaEnterDocumento("txtDocumentoCausacion_Referencia");
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionCausacion,
        validationRules: [{
            type: "required",
            message: "Debe Indicar el documento Referencia"
        }, {
            type: "stringLength",
            max: 255,
            min: 0,
            message: "Documento referencia invalido"
        }, {
            type: "range",
            min: 0,
            message: "Documento referencia no puede ser negativo"
        }]
    });

    // Consultar detalles de la causación
    ConsultarDetalleCausacion("");
    function ConsultarDetalleCausacion(data) {
        if (data == undefined || data == "") {
            documento_detalle_pago = detalle_causacion_en_blanco.detalles;
        } else {
            documento_detalle_pago = data.detalles;
        }
        AlmacenDocumentosDetalleCausaciones = new DevExpress.data.ArrayStore({
            key: "IdSeguridad",
            data: documento_detalle_pago
        });

        consecutivoDocumentoCausacion = 0;
        $("#gridDocumentos_DetalleCausacion").dxDataGrid({
            dataSource: {
                store: AlmacenDocumentosDetalleCausaciones,
                reshapeOnPush: true
            },
            columnFixing: {
                enabled: true
            },
            focusedRowEnabled: false,
            columnAutoWidth: true,
            rowAlternationEnabled: true,
            showRowLines: true,
            showColumnLines: true,
            showBorders: true,
            scrolling: {
                mode: "virtual"
            },
            onFocusedCellChanging: function (e) {

                var registro_anterior = e.prevRowIndex + 1;
                var registro_actual = e.newRowIndex + 1;

                if (registro_anterior != registro_actual) {
                    actualizar_descripcion_campos_encabezado(registro_actual);
                    if (registro_anterior > 0) {

                        try {
                            var datos = $("#txtdocumento_detalle_causacion_Boton_" + registro_anterior);
                            setTimeout(function () {
                                if (datos[0].accessKey == "si") {
                                    if (e.rows[e.prevRowIndex].data.Doc > 0) {
                                        ActualizarDocumentoDetalleCausacion(e.rows[e.prevRowIndex].data, registro_anterior);
                                    }
                                }
                            }, 10);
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
                $('#gridDocumentos_DetalleCausacion tr td').keydown(function (data) {

                    if (data.keyCode == 13 || data.keyCode == 113) {
                        var dato = data.target;
                        var control = dato.querySelector('.form-control');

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

                //setTimeout(function () {
                $('input[accesskey="codigo_cuenta"]:last').focus();
                //}, 500);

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
			        consecutivoDocumentoCausacion = (options.row.rowIndex + 1);
			        $('<div style=\"width: "100%"\">')
						.append($('<label class="ng-pristine ng-untouched ng-valid ng-empty"  style=\"width: 100%;" >' + (options.row.rowIndex + 1) + '</label>'))
						.appendTo(container);
			    },
			},
			//Id de Seguridad
			{
			    caption: "",
			    dataField: "IdSeguridad",
			    width: "1px;",
			    visible: false,
			    allowColumnResizing: false,
			    cellTemplate: function (container, options) {
			        $('<hidden style="color:white;">')
						.append($('<hidden  id="txtIdSeguridad_' + consecutivoDocumentoCausacion + '">' + options.data.IdSeguridad + '</hidden>'))
						.appendTo(container);
			    },
			},
			//Cuenta 
			{
			    caption: "Cuenta",
			    dataField: (configuracion_transaccion_documento_causacion.modo_contable_usuario == "0") ? "StrCuentaPCGA" : "StrCuentaNIIF",
			    width: "100px",
			    allowFiltering: false,
			    allowSorting: false,
			    disabled: !data.habilitar_documento,
			    //visible: configuracion_transaccion_documento_causacion.pagos_maneja_cuenta,
			    cellTemplate: function (container, options) {
			        Documento_Causacion_Indice++;

			        SrvComboTabla.ObtenerFiltro({
			            Titulo: "Cuenta",
			            Nombre: 'DocumentosCausacion_Detalle_Cuenta_' + consecutivoDocumentoCausacion,
			            urlapi2: '/api/PlanContable/Consultar?cuenta_movimiento=true&valida_permiso=false',
			            urlapi3: '/api/PlanContable/ConsultarPorCodigoCausacion?ModoActual=true&codigo=',
			            ValidarVacio: true,
			            index: Documento_Causacion_Indice,
			            LargoCodigo: 12,
			            Ocultar_Lista: true,
			            //Valor: (configuracion_transaccion_documento_causacion.modo_contable_usuario == "0") ? options.data.StrCuentaPCGA : options.data.StrCuentaNIIF,
			            Contenedor: "gridDocumentos_DetalleCausacion",
			            Accesskey: "codigo_cuenta",
			            //Nombre_Function: "TeclaEnterDocumentoCausacionCuenta();",
			            Parametro: (options.row.rowIndex + 1)
			        }).then(function (Datos) {
			            $('<div>').append(Datos).appendTo(container);
			            var index = (options.row.rowIndex + 1);

			            //Asignar Valor
			            try {
			                var valor = (configuracion_transaccion_documento_causacion.modo_contable_usuario == "0") ? options.data.StrCuentaPCGA : options.data.StrCuentaNIIF;
			                $("#txt_filtro_DocumentosCausacion_Detalle_Cuenta_" + index).val(valor);
			                window["txt_hgi_DocumentosCausacion_Detalle_Cuenta_" + index] = valor;
			                $scope.TeclaEnterDocumentoCausacionCuentaCtrl(index, valor, false);
			            } catch (e) {

			            }

			            //setTimeout(function () {
			            //	window["Set_DocumentosCausacion_Detalle_Cuenta_" + index]((configuracion_transaccion_documento_causacion.modo_contable_usuario == "0") ? options.data.StrCuentaPCGA : options.data.StrCuentaNIIF);
			            //}
			            //, 2000);
			            $("#txt_filtro_DocumentosCausacion_Detalle_Cuenta_" + index).change(function (data) {
			                console.log("ejecuta el change")
			                options.value = $(this).val();

			                if (configuracion_transaccion_documento_causacion.modo_contable_usuario == "0") {
			                    options.data.StrCuentaPCGA = options.value;
			                } else {
			                    options.data.StrCuentaNIIF = options.value;
			                }
			                documento_detalle_causacion_pendiente_por_actualizar(index);
			            });

			            ///Shift + F8 para copiar
			            $("#txt_filtro_DocumentosCausacion_Detalle_Cuenta_" + index).on("keydown", function (e) {

			                if (e.shiftKey && e.which == 13) {
			                    if (options.row.rowIndex) {
			                        window["Set_DocumentosCausacion_Detalle_Cuenta_" + index]($('#txt_filtro_DocumentosCausacion_Detalle_Cuenta_' + options.row.rowIndex).val());
			                    }
			                }
			            });

			            //Evento tecla enter o campo Valido del combo tabla
			            $("#txt_filtro_DocumentosCausacion_Detalle_Cuenta_" + index).on("hgiComboTabla", function (event) {
			                //console.log("event : ", event);
			                var valor = $(this).val();
			                //console.log("valor : ", valor);
			                //var valor2 = options.value;
			                //console.log("valor2 : ", valor2);
			                //if (options.value != $(this).val()) {
			                $scope.TeclaEnterDocumentoCausacionCuentaCtrl(index, valor, true);
			                //}
			            });


			        })
			    }
			},
			//Cuenta EQ
			{
			    caption: (configuracion_transaccion_documento_causacion.modo_contable_usuario == "0") ? "Cuenta NIIF" : "Cuenta PCGA",
			    dataField: (configuracion_transaccion_documento_causacion.modo_contable_usuario == "0") ? "StrCuentaNIIF" : "StrCuentaPCGA",
			    width: "100px",
			    //visible: (configuracion_transaccion_documento_causacion.modo_contable_empresa == "2" && configuracion_transaccion_documento_causacion.pagos_maneja_cuenta) ? true : false,
			    allowFiltering: false,
			    allowSorting: false,
			    disabled: !data.habilitar_documento,
			    cellTemplate: function (container, options) {
			        Documento_Causacion_Indice++;
			        SrvComboTabla.ObtenerFiltro({
			            Titulo: (configuracion_transaccion_documento_causacion.modo_contable_usuario == "0") ? "CuentaNIIF" : "CuentaPCGA",
			            Nombre: 'DocumentosCausacion_Detalle_CuentaEQ_' + consecutivoDocumentoCausacion,
			            urlapi2: '/api/PlanContable/ConsultarCuentaEquivalente?cuenta_movimiento=true&valida_permiso=false',
			            urlapi3: '/api/PlanContable/ConsultarPorCodigoCausacion?ModoActual=false&codigo=',
			            ValidarVacio: true,
			            index: Documento_Causacion_Indice,
			            LargoCodigo: 12,
			            Ocultar_Lista: true,
			            Valor: (configuracion_transaccion_documento_causacion.modo_contable_usuario == "0") ? options.data.StrCuentaNIIF : options.data.StrCuentaPCGA,
			            Contenedor: "gridDocumentos_DetalleCausacion",
			            Nombre_Function: "TeclaEnterDocumentoCausacionCuentaEQ();",
			            Parametro: (options.row.rowIndex + 1)
			        }).then(function (Datos) {
			            $('<div>').append(Datos).appendTo(container);
			            var index = (options.row.rowIndex + 1);

			            //Asignar Valor
			            try {
			                $("#txt_filtro_DocumentosCausacion_Detalle_CuentaEQ_" + index).val((configuracion_transaccion_documento_causacion.modo_contable_usuario == "0") ? options.data.StrCuentaNIIF : options.data.StrCuentaPCGA);
			            } catch (e) {

			            }
			            //setTimeout(function () {
			            //	window["Set_DocumentosCausacion_Detalle_CuentaEQ_" + index]((configuracion_transaccion_documento_causacion.modo_contable_usuario == "0") ? options.data.StrCuentaNIIF : options.data.StrCuentaPCGA);
			            //}
			            //, 2000);

			            $("#txt_filtro_DocumentosCausacion_Detalle_CuentaEQ_" + index).change(function (data) {
			                options.value = $(this).val();
			                if (configuracion_transaccion_documento_causacion.modo_contable_usuario == "0") {
			                    options.data.StrCuentaNIIF = options.value;
			                } else {
			                    options.data.StrCuentaPCGA = options.value;
			                }
			                documento_detalle_causacion_pendiente_por_actualizar(index);
			            });

			            ///Shift + F8 para copiar
			            $("#txt_filtro_DocumentosCausacion_Detalle_CuentaEQ_" + index).on("keydown", function (e) {
			                if (e.shiftKey && e.which == 13) {
			                    if (options.row.rowIndex) {
			                        window["Set_DocumentosCausacion_Detalle_CuentaEQ_" + index]($('#txt_filtro_DocumentosCausacion_Detalle_CuentaEQ_' + options.row.rowIndex).val());
			                    }
			                }
			            });
			        })
			    }
			},
			//Detalle
			{
			    caption: "Detalle",
			    dataField: "Detalle",
			    width: "260px",
			    //visible: configuracion_transaccion_documento_causacion.pagos_maneja_detalle,
			    allowFiltering: false,
			    allowSorting: false,
			    cellTemplate: function (container, options) {
			        //if (configuracion_transaccion_documento_causacion.pagos_maneja_detalle) {
			        Documento_Causacion_Indice++;
			        //}

			        $('<div id="txtdocumento_detalle_causacion_' + consecutivoDocumentoCausacion + '"></div>').dxTextBox({
			            value: options.data.StrDetalle,
			            name: "txtdocumento_detalle_causacion_" + consecutivoDocumentoCausacion,
			            disabled: !data.habilitar_documento,
			            inputAttr: {
			                id: "txtdocumento_detalle_causacion_cursor_" + consecutivoDocumentoCausacion,
			                style: "width: 100%;",
			            },

			            tabIndex: Documento_Causacion_Indice,
			            onValueChanged: function (data) {
			                indice = options.row.rowIndex + 1;
			                detalle = options.data;
			                detalle.StrDetalle = data.value;
			                //if ($('#txtdocumento_detalle_causacion_' + indice).text() != "") {								
			                documento_detalle_causacion_pendiente_por_actualizar(options.row.rowIndex + 1);
			                //}
			            },
			            //onFocusOut: function (data) {
			            //	if (options.value != data.component._parsedValue) {
			            //		detalle = options.data;
			            //		detalle.StrDetalle = data.component._parsedValue;
			            //		options.value = data.component._parsedValue;
			            //		documento_detalle_causacion_pendiente_por_actualizar(options.row.rowIndex + 1);
			            //	}
			            //},
			            onKeyDown: function (data) {
			                indice = options.row.rowIndex + 1;
			                ///Shift + F8 para copiar
			                $("#txtdocumento_detalle_causacion_" + indice).on("keydown", function (e) {
			                    if (e.shiftKey && e.which == 13) {
			                        if (options.row.rowIndex) {
			                            var valor = $("#txtdocumento_detalle_causacion_" + (options.row.rowIndex)).dxTextBox("instance").option().value;
			                            $('#txtdocumento_detalle_causacion_' + indice).dxTextBox({ value: valor });
			                        }
			                    }
			                });
			            }


			        }).appendTo(container);
			    }
			},
			//Naturaleza
			{
			    caption: "Naturaleza",
			    dataField: "IntNaturaleza",
			    width: "80px",
			    allowFiltering: false,
			    allowSorting: false,
			    disabled: !data.habilitar_documento,
			    cellTemplate: function (container, options) {
			        Documento_Causacion_Indice++;
			        SrvComboTabla.ObtenerFiltro({
			            Titulo: "Naturaleza",
			            Nombre: 'DocumentosCausacion_Detalle_Naturaleza_' + consecutivoDocumentoCausacion,
			            urlapi2: '/api/DatosFijos/Naturaleza',
			            urlapi3: '/api/DatosFijos/NaturalezaPorCodigo?codigo=',
			            ValidarVacio: true,
			            index: Documento_Causacion_Indice,
			            LargoCodigo: 12,
			            Ocultar_Lista: true,
			            Valor: options.data.IntNaturaleza,
			            Contenedor: "gridDocumentos_DetalleCausacion"
			        }).then(function (Datos) {
			            $('<div>').append(Datos).appendTo(container);
			            var index = (options.row.rowIndex + 1);
			            //Asignar Valor
			            try {
			                $("#txt_filtro_DocumentosCausacion_Detalle_Naturaleza_" + index).val(options.data.IntNaturaleza);
			            } catch (e) {

			            }
			            $("#txt_filtro_DocumentosCausacion_Detalle_Naturaleza_" + index).change(function (data) {
			                options.value = $(this).val();
			                options.data.IntNaturaleza = options.value;
			                documento_detalle_causacion_pendiente_por_actualizar(index);
			            });

			            $("#txt_filtro_DocumentosCausacion_Detalle_Naturaleza_" + index).keydown(function (e) {
			                //Tecla Enter
			                if (event.which == 13) {
			                    TeclaEnterDocumentoDetalleCausacion("txt_filtro_DocumentosCausacion_Detalle_Naturaleza", index);
			                }
			                ///Shift + F8 para copiar
			                if (e.shiftKey && e.which == 13) {
			                    if (options.row.rowIndex) {
			                        window["Set_DocumentosCausacion_Detalle_Naturaleza_" + index]($('#txt_filtro_DocumentosCausacion_Detalle_Naturaleza_' + options.row.rowIndex).val());
			                    }
			                }
			            });
			        })
			    }
			},
			//Tercero
			{
			    caption: "Tercero",
			    dataField: "StrTercero",
			    width: "120px",
			    allowFiltering: false,
			    allowSorting: false,
			    disabled: !data.habilitar_documento,
			    //visible: configuracion_transaccion_documento_causacion.pagos_maneja_tercero,
			    cellTemplate: function (container, options) {
			        //if (configuracion_transaccion_documento_causacion.pagos_maneja_tercero) {
			        Documento_Causacion_Indice++;

			        SrvComboTabla.ObtenerFiltro({
			            Titulo: "Tercero",
			            Nombre: 'DocumentosCausacion_Detalle_Tercero_' + consecutivoDocumentoCausacion,
			            urlapi2: '/api/Terceros/Consultar?valida_permiso=false',
			            urlapi3: '/api/Terceros/ConsultarPorCodigo?codigo_identificacion=',
			            ValidarVacio: true,
			            index: Documento_Causacion_Indice,
			            LargoCodigo: 12,
			            Ocultar_Lista: true,
			            Valor: options.data.StrTercero,
			            Contenedor: "gridDocumentos_DetalleCausacion"
			        }).then(function (Datos) {
			            $('<div>').append(Datos).appendTo(container);

			            var index = (options.row.rowIndex + 1);
			            $("#txt_filtro_DocumentosCausacion_Detalle_Tercero_" + index).change(function (data) {
			                options.value = $(this).val();
			                documento_detalle_causacion_pendiente_por_actualizar(index);

			            });

			            $("#txt_filtro_DocumentosCausacion_Detalle_Tercero_" + index).keydown(function (e) {
			                if (event.which == 13) {
			                    TeclaEnterDocumentoDetalleCausacion("txt_filtro_DocumentosCausacion_Detalle_Tercero", index);
			                }

			                ///Shift + F8 para copiar
			                if (e.shiftKey && e.which == 13) {
			                    if (options.row.rowIndex) {
			                        window["Set_DocumentosCausacion_Detalle_Tercero_" + index]($('#txt_filtro_DocumentosCausacion_Detalle_Tercero_' + options.row.rowIndex).val());
			                    }
			                }
			            });
			        })
			    }
			    //}
			},
			//Documento Referencia
			{
			    caption: "Referencia",
			    dataField: "StrReferencia",
			    width: "80px",
			    allowFiltering: false,
			    allowSorting: false,
			    cellTemplate: function (container, options) {
			        Documento_Causacion_Indice++;
			        $('<div id="txtdocumento_detalle_referencia_' + consecutivoDocumentoCausacion + '"></div>').dxTextBox({
			            value: options.data.StrReferencia,
			            name: "txtdocumento_detalle_referencia_" + consecutivoDocumentoCausacion,
			            disabled: !data.habilitar_documento,
			            inputAttr: {
			                id: "txtdocumento_detalle_referencia_cursor_" + consecutivoDocumentoCausacion,
			                style: "width: 100%;",
			            },

			            tabIndex: Documento_Causacion_Indice,
			            onValueChanged: function (data) {
			                indice = options.row.rowIndex + 1;
			                detalle = options.data;
			                detalle.StrReferencia = data.value;
			                //if ($('#txtdocumento_detalle_causacion_' + indice).text() != "") {								
			                documento_detalle_causacion_pendiente_por_actualizar(options.row.rowIndex + 1);
			                //}
			            },

			            onKeyDown: function (data) {

			                if (data.event.key == "Enter") {
			                    TeclaEnterDocumentoDetalleCausacion("txtdocumento_detalle_referencia", (options.row.rowIndex + 1));
			                }

			                indice = options.row.rowIndex + 1;
			                ///Shift + F8 para copiar
			                if (data.event.shiftKey && data.event.which == 13) {
			                    if (options.row.rowIndex) {
			                        var valor = $("#txtdocumento_detalle_referencia_" + (options.row.rowIndex)).dxTextBox("instance").option().value;
			                        $('#txtdocumento_detalle_referencia_' + indice).dxTextBox({ value: valor });
			                    }
			                }
			            }


			        }).appendTo(container);
			    }
			},
			//Sucursal
			{
			    caption: "Sucursal",
			    dataField: "StrSucursal",
			    width: "80px",
			    allowFiltering: false,
			    allowSorting: false,
			    disabled: !data.habilitar_documento,
			    cellTemplate: function (container, options) {
			        Documento_Causacion_Indice++;
			        SrvComboTabla.ObtenerFiltro({
			            Titulo: "Sucursal",
			            Nombre: 'DocumentosCausacion_Detalle_Sucursal_' + consecutivoDocumentoCausacion,
			            urlapi2: '/api/Sucursales/Consultar?valida_permiso=false',
			            urlapi3: '/api/Sucursales/ConsultarPorCodigo?valida_permiso=false&codigo_objeto=',
			            ValidarVacio: true,
			            index: Documento_Causacion_Indice,
			            LargoCodigo: 12,
			            Ocultar_Lista: true,
			            Valor: options.data.StrSucursal,
			            Contenedor: "gridDocumentos_DetalleCausacion",
			        }).then(function (Datos) {
			            $('<div>').append(Datos).appendTo(container);
			            var index = (options.row.rowIndex + 1);
			            //Asignar Valor
			            try {
			                $("#txt_filtro_DocumentosCausacion_Detalle_Sucursal_" + index).val(options.data.StrSucursal);
			            } catch (e) {

			            }
			            $("#txt_filtro_DocumentosCausacion_Detalle_Sucursal_" + index).change(function (data) {
			                options.value = $(this).val();
			                options.data.StrSucursal = options.value;
			                documento_detalle_causacion_pendiente_por_actualizar(index);
			            });

			            $("#txt_filtro_DocumentosCausacion_Detalle_Sucursal_" + index).keydown(function (data) {
			                if (event.which == 13) {
			                    TeclaEnterDocumentoDetalleCausacion("txt_filtro_DocumentosCausacion_Detalle_Sucursal", index);
			                }

			                ///Shift + F8 para copiar
			                if (data.shiftKey && data.which == 13) {
			                    if (options.row.rowIndex) {
			                        window["Set_DocumentosCausacion_Detalle_Sucursal_" + index]($('#txt_filtro_DocumentosCausacion_Detalle_Sucursal_' + options.row.rowIndex).val());
			                    }
			                }

			            });

			        })
			    }
			},
			//Ccosto
			{
			    caption: "Ccosto",
			    dataField: "StrCcosto",
			    width: "80px",
			    allowFiltering: false,
			    allowSorting: false,
			    disabled: !data.habilitar_documento,
			    cellTemplate: function (container, options) {
			        Documento_Causacion_Indice++;
			        SrvComboTabla.ObtenerFiltro({
			            Titulo: "Ccosto",
			            Nombre: 'DocumentosCausacion_Detalle_Ccosto_' + consecutivoDocumentoCausacion,
			            urlapi2: '/api/CentrosCostos/Consultar?valida_permiso=false',
			            urlapi3: '/api/CentrosCostos/ConsultarPorCodigo?valida_permiso=false&codigo_objeto=',
			            ValidarVacio: true,
			            index: Documento_Causacion_Indice,
			            LargoCodigo: 12,
			            Ocultar_Lista: true,
			            Valor: options.data.StrCcosto,
			            Contenedor: "gridDocumentos_DetalleCausacion",
			        }).then(function (Datos) {
			            $('<div>').append(Datos).appendTo(container);
			            var index = (options.row.rowIndex + 1);
			            //Asignar Valor
			            try {
			                $("#txt_filtro_DocumentosCausacion_Detalle_Ccosto_" + index).val(options.data.StrCcosto);
			            } catch (e) {

			            }
			            $("#txt_filtro_DocumentosCausacion_Detalle_Ccosto_" + index).change(function (data) {
			                options.value = $(this).val();
			                options.data.StrCcosto = options.value;
			                documento_detalle_causacion_pendiente_por_actualizar(index);
			            });

			            $("#txt_filtro_DocumentosCausacion_Detalle_Ccosto_" + index).keydown(function (data) {
			                if (event.which == 13) {
			                    TeclaEnterDocumentoDetalleCausacion("txt_filtro_DocumentosCausacion_Detalle_Ccosto", index);
			                }

			                ///Shift + F8 para copiar
			                if (data.shiftKey && data.which == 13) {
			                    if (options.row.rowIndex) {
			                        window["Set_DocumentosCausacion_Detalle_Ccosto_" + index]($('#txt_filtro_DocumentosCausacion_Detalle_Ccosto_' + options.row.rowIndex).val());
			                    }
			                }
			            });
			        })
			    }
			},
			//SubCcosto
			{
			    caption: "Sub Ccosto",
			    dataField: "StrSubCcosto",
			    width: "120px",
			    allowFiltering: false,
			    allowSorting: false,
			    disabled: !data.habilitar_documento,
			    cellTemplate: function (container, options) {
			        Documento_Causacion_Indice++;
			        SrvComboTabla.ObtenerFiltro({
			            Titulo: "SubCcosto",
			            Nombre: 'DocumentosCausacion_Detalle_SubCcosto_' + consecutivoDocumentoCausacion,
			            urlapi2: '/api/SubCentrosCostos/Consultar?valida_permiso=false',
			            urlapi3: '/api/SubCentrosCostos/ConsultarPorCodigo?valida_permiso=false&codigo_objeto=',
			            ValidarVacio: true,
			            index: Documento_Causacion_Indice,
			            LargoCodigo: 12,
			            Ocultar_Lista: true,
			            Valor: options.data.StrSubCcosto,
			            Contenedor: "gridDocumentos_DetalleCausacion",
			        }).then(function (Datos) {
			            $('<div>').append(Datos).appendTo(container);
			            var index = (options.row.rowIndex + 1);
			            //Asignar Valor
			            try {
			                $("#txt_filtro_DocumentosCausacion_Detalle_SubCcosto_" + index).val(options.data.StrSubCcosto);
			            } catch (e) {

			            }
			            $("#txt_filtro_DocumentosCausacion_Detalle_SubCcosto_" + index).change(function (data) {
			                options.value = $(this).val();
			                options.data.StrSubCcosto = options.value;
			                documento_detalle_causacion_pendiente_por_actualizar(index);
			            });

			            $("#txt_filtro_DocumentosCausacion_Detalle_SubCcosto_" + index).keydown(function (data) {
			                if (event.which == 13) {
			                    TeclaEnterDocumentoDetalleCausacion("txt_filtro_DocumentosCausacion_Detalle_SubCcosto", index);
			                }

			                ///Shift + F8 para copiar
			                if (data.shiftKey && data.which == 13) {
			                    if (options.row.rowIndex) {
			                        window["Set_DocumentosCausacion_Detalle_SubCcosto_" + index]($('#txt_filtro_DocumentosCausacion_Detalle_SubCcosto_' + options.row.rowIndex).val());
			                    }
			                }
			            });
			        })
			    }
			},
			//Valor
			{
			    caption: "Valor",
			    dataField: "IntValor",
			    //width: "160px",
			    allowFiltering: false,
			    allowSorting: false,
			    disabled: !data.habilitar_documento,
			    cellTemplate: function (container, options) {
			        Documento_Causacion_Indice++;
			        $('<div id="txtdocumento_detalle_causacion_Valor_' + consecutivoDocumentoCausacion + '"></div>').dxNumberBox({
			            value: options.data.IntValor,
			            name: "txtdocumento_detalle_causacion_Valor_" + consecutivoDocumentoCausacion,
			            disabled: !data.habilitar_documento,
			            inputAttr: {
			                id: "txtdocumento_detalle_causacion_Valor_cursor_" + consecutivoDocumentoCausacion,
			                style: "width: 100%; text-align:right;",
			            },

			            tabIndex: Documento_Causacion_Indice,
			            format: {
			                type: "fixedPoint",
			                precision: ptro_gen_cantidad_decimales
			            },
			            onValueChanged: function (data) {
			                indice = options.row.rowIndex + 1;
			                detalle = options.data;
			                detalle.IntValor = data.value;
			                documento_detalle_causacion_pendiente_por_actualizar(options.row.rowIndex + 1);

			                var cuenta = $("#txt_filtro_DocumentosCausacion_Detalle_Cuenta_" + indice).val();//(configuracion_transaccion_documento_causacion.modo_contable_usuario == "0") ? options.data.StrCuentaPCGA : options.data.StrCuentaNIIF;
			                SrvDocumentosCausaciones.ObtenerValorBaseCuenta(cuenta, detalle.IntValor).then(function (data) {
			                    $('#txtdocumento_detalle_causacion_Base_' + indice).dxNumberBox({ value: data });
			                });
			            },
			            onFocusOut: function (data) {
			                if (options.value != data.component._parsedValue) {
			                    detalle = options.data;
			                    detalle.IntValor = data.component._parsedValue;
			                    options.value = data.component._parsedValue;
			                    documento_detalle_causacion_pendiente_por_actualizar(options.row.rowIndex + 1);
			                }
			            },
			            //onFocusIn: function (data) {
			            //	//Valida si el tercero cambio
			            //	var tercero = $("#txt_filtro_DocumentosCausacion_Detalle_Tercero_" + (options.row.rowIndex + 1)).val();
			            //	if (options.data.Tercero != tercero) {
			            //		documento_detalle_causacion_pendiente_por_actualizar(options.row.rowIndex + 1);
			            //	}
			            //},
			            onKeyDown: function (data) {
			                if (data.event.key == "Enter") {
			                    TeclaEnterDocumentoDetalleCausacion("txtdocumento_detalle_causacion_Valor", (options.row.rowIndex + 1));
			                }

			                ///Shift + F8 para copiar
			                if (data.event.shiftKey && data.event.which == 13) {
			                    if (options.row.rowIndex) {
			                        var valor = $("#txtdocumento_detalle_causacion_Valor_" + (options.row.rowIndex)).dxNumberBox("instance").option().value;
			                        $('#txtdocumento_detalle_causacion_Valor_' + (options.row.rowIndex + 1)).dxNumberBox({ value: valor });
			                    }
			                }
			            }


			        }).dxValidator({
			            validationGroup: "ValidarGestionDocumentoDetalleCausacion_" + consecutivoDocumentoCausacion,
			            validationRules: [{
			                type: "required",
			                message: "Debe indicar el valor"
			            }, {
			                type: "numeric",
			                message: "El campo debe ser numerico"
			            }]
			        }).appendTo(container);
			    },


			},
			//Base
			{
			    caption: "Base",
			    dataField: "IntBase",
			    //width: "160px",
			    allowFiltering: false,
			    allowSorting: false,
			    disabled: !data.habilitar_documento,
			    cellTemplate: function (container, options) {
			        Documento_Causacion_Indice++;
			        $('<div id="txtdocumento_detalle_causacion_Base_' + consecutivoDocumentoCausacion + '"></div>').dxNumberBox({
			            value: options.data.IntBase,
			            name: "txtdocumento_detalle_causacion_Base_" + consecutivoDocumentoCausacion,
			            disabled: !data.habilitar_documento,
			            inputAttr: {
			                id: "txtdocumento_detalle_causacion_Base_cursor_" + consecutivoDocumentoCausacion,
			                style: "width: 100%; text-align:right;",
			            },

			            tabIndex: Documento_Causacion_Indice,
			            format: {
			                type: "fixedPoint",
			                precision: ptro_gen_cantidad_decimales
			            },
			            onValueChanged: function (data) {
			                indice = options.row.rowIndex + 1;
			                detalle = options.data;
			                detalle.IntBase = data.value;
			                documento_detalle_causacion_pendiente_por_actualizar(options.row.rowIndex + 1);
			            },
			            onFocusOut: function (data) {
			                if (options.value != data.component._parsedValue) {
			                    detalle = options.data;
			                    detalle.IntBase = data.component._parsedValue;
			                    options.value = data.component._parsedValue;
			                    documento_detalle_causacion_pendiente_por_actualizar(options.row.rowIndex + 1);
			                }
			            },
			            //onFocusIn: function (data) {
			            //	//Valida si el tercero cambio
			            //	var tercero = $("#txt_filtro_DocumentosCausacion_Detalle_Tercero_" + (options.row.rowIndex + 1)).val();
			            //	if (options.data.Tercero != tercero) {
			            //		documento_detalle_causacion_pendiente_por_actualizar(options.row.rowIndex + 1);
			            //	}
			            //},
			            onKeyDown: function (data) {
			                if (data.event.key == "Enter") {
			                    TeclaEnterDocumentoDetalleCausacion("txtdocumento_detalle_causacion_Base", (options.row.rowIndex + 1));
			                }

			                ///Shift + F8 para copiar
			                if (data.event.shiftKey && data.event.which == 13) {
			                    if (options.row.rowIndex) {
			                        var valor = $("#txtdocumento_detalle_causacion_Base_" + (options.row.rowIndex)).dxNumberBox("instance").option().value;
			                        $('#txtdocumento_detalle_causacion_Base_' + (options.row.rowIndex + 1)).dxNumberBox({ value: valor });
			                    }
			                }
			            }


			        }).dxValidator({
			            validationGroup: "ValidarGestionDocumentoDetalleCausacion_" + consecutivoDocumentoCausacion,
			            validationRules: [{
			                type: "required",
			                message: "Debe indicar el Base"
			            }, {
			                type: "numeric",
			                message: "El campo debe ser numerico"
			            }]
			        }).appendTo(container);
			    },


			},
			//Base2
			{
			    caption: "Base2",
			    dataField: "IntBase2",
			    //width: "160px",
			    allowFiltering: false,
			    allowSorting: false,
			    disabled: !data.habilitar_documento,
			    cellTemplate: function (container, options) {
			        Documento_Causacion_Indice++;
			        $('<div id="txtdocumento_detalle_causacion_Base2_' + consecutivoDocumentoCausacion + '"></div>').dxNumberBox({
			            value: options.data.IntBase2,
			            name: "txtdocumento_detalle_causacion_Base2_" + consecutivoDocumentoCausacion,
			            disabled: !data.habilitar_documento,
			            inputAttr: {
			                id: "txtdocumento_detalle_causacion_Base2_cursor_" + consecutivoDocumentoCausacion,
			                style: "width: 100%; text-align:right;",
			            },

			            tabIndex: Documento_Causacion_Indice,
			            format: {
			                type: "fixedPoint",
			                precision: ptro_gen_cantidad_decimales
			            },
			            onValueChanged: function (data) {
			                indice = options.row.rowIndex + 1;
			                detalle = options.data;
			                detalle.IntBase2 = data.value;
			                documento_detalle_causacion_pendiente_por_actualizar(options.row.rowIndex + 1);
			            },
			            onFocusOut: function (data) {
			                if (options.value != data.component._parsedValue) {
			                    detalle = options.data;
			                    detalle.IntBase2 = data.component._parsedValue;
			                    options.value = data.component._parsedValue;
			                    documento_detalle_causacion_pendiente_por_actualizar(options.row.rowIndex + 1);
			                }
			            },
			            //onFocusIn: function (data) {
			            //	//Valida si el tercero cambio
			            //	var tercero = $("#txt_filtro_DocumentosCausacion_Detalle_Tercero_" + (options.row.rowIndex + 1)).val();
			            //	if (options.data.Tercero != tercero) {
			            //		documento_detalle_causacion_pendiente_por_actualizar(options.row.rowIndex + 1);
			            //	}
			            //},
			            onKeyDown: function (data) {
			                if (data.event.key == "Enter") {
			                    TeclaEnterDocumentoDetalleCausacion("txtdocumento_detalle_causacion_Base2", (options.row.rowIndex + 1));
			                }

			                ///Shift + F8 para copiar
			                if (data.event.shiftKey && data.event.which == 13) {
			                    if (options.row.rowIndex) {
			                        var valor = $("#txtdocumento_detalle_causacion_Base2_" + (options.row.rowIndex)).dxNumberBox("instance").option().value;
			                        $('#txtdocumento_detalle_causacion_Base2_' + (options.row.rowIndex + 1)).dxNumberBox({ value: valor });
			                    }
			                }
			            }


			        }).dxValidator({
			            validationGroup: "ValidarGestionDocumentoDetalleCausacion_" + consecutivoDocumentoCausacion,
			            validationRules: [{
			                type: "required",
			                message: "Debe indicar el Base2"
			            }, {
			                type: "numeric",
			                message: "El campo debe ser numerico"
			            }]
			        }).appendTo(container);
			    },


			},
			////Ret 
			//{
			//	caption: "Ret",
			//	dataField: "IntTRet",
			//	width: "80px",
			//	allowFiltering: false,
			//	allowSorting: false,
			//	disabled: !data.habilitar_documento,
			//	//visible: configuracion_transaccion_documento_causacion.pagos_maneja_cuenta,
			//	cellTemplate: function (container, options) {
			//		Documento_Causacion_Indice++;
			//		SrvComboTabla.ObtenerFiltro({
			//			Titulo: "Ret",
			//			Nombre: 'DocumentosCausacion_Detalle_Ret_' + consecutivoDocumentoCausacion,
			//			urlapi: '/api/TarifasRetencion/Consultar?valida_permiso=false',
			//			ValidarVacio: true,
			//			index: Documento_Causacion_Indice,
			//			LargoCodigo: 12,
			//			Ocultar_Lista: true,
			//			Valor: options.data.IntTRet,
			//			Contenedor: "gridDocumentos_DetalleCausacion"
			//		}).then(function (Datos) {
			//			$('<div>').append(Datos).appendTo(container);
			//			var index = (options.row.rowIndex + 1);
			//			//Asignar Valor
			//			try {
			//				$("#txt_filtro_DocumentosCausacion_Detalle_Ret_" + index).val(options.data.IntTRet);
			//			} catch (e) {
			//			}
			//			$("#txt_filtro_DocumentosCausacion_Detalle_Ret_" + index).change(function (data) {
			//				options.value = $(this).val();
			//				options.data.IntTRet = options.value;
			//				documento_detalle_causacion_pendiente_por_actualizar(index);
			//			});
			//		})
			//	}
			//},
			////Iva 
			//{
			//	caption: "Iva",
			//	dataField: "IntTIva",
			//	width: "80px",
			//	allowFiltering: false,
			//	allowSorting: false,
			//	disabled: !data.habilitar_documento,
			//	visible: configuracion_transaccion_documento_causacion.pagos_maneja_cuenta,
			//	cellTemplate: function (container, options) {
			//		Documento_Causacion_Indice++;
			//		SrvComboTabla.ObtenerFiltro({
			//			Titulo: "Ret",
			//			Nombre: 'DocumentosCausacion_Detalle_TIva_' + consecutivoDocumentoCausacion,
			//			urlapi: '/api/TarifasIva/Consultar?valida_permiso=false',
			//			ValidarVacio: true,
			//			index: Documento_Causacion_Indice,
			//			LargoCodigo: 12,
			//			Ocultar_Lista: true,
			//			Valor: options.data.IntTIva,
			//			Contenedor: "gridDocumentos_DetalleCausacion"
			//		}).then(function (Datos) {
			//			$('<div>').append(Datos).appendTo(container);
			//			var index = (options.row.rowIndex + 1);
			//			//Asignar Valor
			//			try {
			//				$("#txt_filtro_DocumentosCausacion_Detalle_TIva_" + index).val(options.data.IntTIva);
			//			} catch (e) {
			//			}
			//			$("#txt_filtro_DocumentosCausacion_Detalle_TIva_" + index).change(function (data) {
			//				options.value = $(this).val();
			//				options.data.IntTIva = options.value;
			//				documento_detalle_causacion_pendiente_por_actualizar(index);
			//			});
			//		})
			//	}
			//},
			////Vr Ret
			//{
			//	caption: "Vr Ret",
			//	dataField: "IntVrRet",
			//	//width: "160px",
			//	allowFiltering: false,
			//	allowSorting: false,
			//	disabled: !data.habilitar_documento,
			//	cellTemplate: function (container, options) {
			//		Documento_Causacion_Indice++;
			//		$('<div id="txtdocumento_detalle_causacion_VrRet_' + consecutivoDocumentoCausacion + '"></div>').dxNumberBox({
			//			value: options.data.IntVrRet,
			//			name: "txtdocumento_detalle_causacion_VrRet_" + consecutivoDocumentoCausacion,
			//			disabled: !data.habilitar_documento,
			//			inputAttr: {
			//				id: "txtdocumento_detalle_causacion_VrRet_cursor_" + consecutivoDocumentoCausacion,
			//				style: "width: 100%; text-align:right;",
			//			},
			//			tabIndex: Documento_Causacion_Indice,
			//			format: {
			//				type: "fixedPoint",
			//				precision: ptro_gen_cantidad_decimales
			//			},
			//			onValueChanged: function (data) {
			//				indice = options.row.rowIndex + 1;
			//				detalle = options.data;
			//				detalle.IntVrRet = data.value;
			//				documento_detalle_causacion_pendiente_por_actualizar(options.row.rowIndex + 1);
			//			},
			//			onFocusOut: function (data) {
			//				if (options.value != data.component._parsedValue) {
			//					detalle = options.data;
			//					detalle.IntVrRet = data.component._parsedValue;
			//					options.value = data.component._parsedValue;
			//					documento_detalle_causacion_pendiente_por_actualizar(options.row.rowIndex + 1);
			//				}
			//			},
			//			//onFocusIn: function (data) {
			//			//	//Valida si el tercero cambio
			//			//	var tercero = $("#txt_filtro_DocumentosCausacion_Detalle_Tercero_" + (options.row.rowIndex + 1)).val();
			//			//	if (options.data.Tercero != tercero) {
			//			//		documento_detalle_causacion_pendiente_por_actualizar(options.row.rowIndex + 1);
			//			//	}
			//			//},
			//			//onKeyDown: function (data) {
			//			//	if (data.event.key == "Enter") {
			//			//	}
			//			//}
			//		}).dxValidator({
			//			validationGroup: "ValidarGestionDocumentoDetalleCausacion_" + consecutivoDocumentoCausacion,
			//			validationRules: [{
			//				type: "required",
			//				message: "Debe indicar el valor"
			//			}, {
			//				type: "numeric",
			//				message: "El campo debe ser numerico"
			//			}]
			//		}).appendTo(container);
			//	},
			//},
			////VrIva
			//{
			//	caption: "Vr Iva",
			//	dataField: "IntVrIva",
			//	//width: "160px",
			//	allowFiltering: false,
			//	allowSorting: false,
			//	disabled: !data.habilitar_documento,
			//	cellTemplate: function (container, options) {
			//		Documento_Causacion_Indice++;
			//		$('<div id="txtdocumento_detalle_causacion_VrIva_' + consecutivoDocumentoCausacion + '"></div>').dxNumberBox({
			//			value: options.data.IntVrIva,
			//			name: "txtdocumento_detalle_causacion_VrIva_" + consecutivoDocumentoCausacion,
			//			disabled: !data.habilitar_documento,
			//			inputAttr: {
			//				id: "txtdocumento_detalle_causacion_VrIva_cursor_" + consecutivoDocumentoCausacion,
			//				style: "width: 100%; text-align:right;",
			//			},
			//			tabIndex: Documento_Causacion_Indice,
			//			format: {
			//				type: "fixedPoint",
			//				precision: ptro_gen_cantidad_decimales
			//			},
			//			onValueChanged: function (data) {
			//				indice = options.row.rowIndex + 1;
			//				detalle = options.data;
			//				detalle.IntVrIva = data.value;
			//				documento_detalle_causacion_pendiente_por_actualizar(options.row.rowIndex + 1);
			//			},
			//			onFocusOut: function (data) {
			//				if (options.value != data.component._parsedValue) {
			//					detalle = options.data;
			//					detalle.IntVrIva = data.component._parsedValue;
			//					options.value = data.component._parsedValue;
			//					documento_detalle_causacion_pendiente_por_actualizar(options.row.rowIndex + 1);
			//				}
			//			},
			//			//onFocusIn: function (data) {
			//			//	//Valida si el tercero cambio
			//			//	var tercero = $("#txt_filtro_DocumentosCausacion_Detalle_Tercero_" + (options.row.rowIndex + 1)).val();
			//			//	if (options.data.Tercero != tercero) {
			//			//		documento_detalle_causacion_pendiente_por_actualizar(options.row.rowIndex + 1);
			//			//	}
			//			//},
			//			//onKeyDown: function (data) {
			//			//	if (data.event.key == "Enter") {
			//			//	}
			//			//}
			//		}).dxValidator({
			//			validationGroup: "ValidarGestionDocumentoDetalleCausacion_" + consecutivoDocumentoCausacion,
			//			validationRules: [{
			//				type: "required",
			//				message: "Debe indicar el valor"
			//			}, {
			//				type: "numeric",
			//				message: "El campo debe ser numerico"
			//			}]
			//		}).appendTo(container);
			//	},
			//},
			////Vr RIva
			//{
			//	caption: "Vr RIva",
			//	dataField: "IntVrRIva",
			//	//width: "160px",
			//	allowFiltering: false,
			//	allowSorting: false,
			//	disabled: !data.habilitar_documento,
			//	cellTemplate: function (container, options) {
			//		Documento_Causacion_Indice++;
			//		$('<div id="txtdocumento_detalle_causacion_VrRIva_' + consecutivoDocumentoCausacion + '"></div>').dxNumberBox({
			//			value: options.data.IntVrRIva,
			//			name: "txtdocumento_detalle_causacion_VrRIva_" + consecutivoDocumentoCausacion,
			//			disabled: !data.habilitar_documento,
			//			inputAttr: {
			//				id: "txtdocumento_detalle_causacion_VrRIva_cursor_" + consecutivoDocumentoCausacion,
			//				style: "width: 100%; text-align:right;",
			//			},
			//			tabIndex: Documento_Causacion_Indice,
			//			format: {
			//				type: "fixedPoint",
			//				precision: ptro_gen_cantidad_decimales
			//			},
			//			onValueChanged: function (data) {
			//				indice = options.row.rowIndex + 1;
			//				detalle = options.data;
			//				detalle.IntVrRIva = data.value;
			//				documento_detalle_causacion_pendiente_por_actualizar(options.row.rowIndex + 1);
			//			},
			//			onFocusOut: function (data) {
			//				if (options.value != data.component._parsedValue) {
			//					detalle = options.data;
			//					detalle.IntVrRIva = data.component._parsedValue;
			//					options.value = data.component._parsedValue;
			//					documento_detalle_causacion_pendiente_por_actualizar(options.row.rowIndex + 1);
			//				}
			//			},
			//			//onFocusIn: function (data) {
			//			//	//Valida si el tercero cambio
			//			//	var tercero = $("#txt_filtro_DocumentosCausacion_Detalle_Tercero_" + (options.row.rowIndex + 1)).val();
			//			//	if (options.data.Tercero != tercero) {
			//			//		documento_detalle_causacion_pendiente_por_actualizar(options.row.rowIndex + 1);
			//			//	}
			//			//},
			//			//onKeyDown: function (data) {
			//			//	if (data.event.key == "Enter") {
			//			//	}
			//			//}
			//		}).dxValidator({
			//			validationGroup: "ValidarGestionDocumentoDetalleCausacion_" + consecutivoDocumentoCausacion,
			//			validationRules: [{
			//				type: "required",
			//				message: "Debe indicar el valor"
			//			}, {
			//				type: "numeric",
			//				message: "El campo debe ser numerico"
			//			}]
			//		}).appendTo(container);
			//	},
			//},
			//Botón Eliminar
			{
			    caption: "",
			    width: "auto",
			    cellTemplate: function (container, options) {
			        Eliminar = (options.data.IdSeguridad != undefined && options.data.IdSeguridad != "" && data.habilitar_documento) ? "visibility" : "hidden";
			        $("<div>")
					.append(
							$('<a style="display: inline-block; visibility:' + Eliminar + '; margin-top:10px;" title="Eliminar Cuenta" class="dx-link dx-link-delete dx-icon-trash"></a>;').dxButton({
							    onClick: function () {


							        LoadSwalConfirm('error', 'Proceso', '¿Desea eliminar el documento registro?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', EliminarDetalleCausacion, options.data.IdSeguridad);
							        //LoadSwalConfirm('error', 'Proceso', '¿Desea eliminar el registro ?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', EliminarConDetalle, options.data.IdSeguridad);
							    }
							}).removeClass("dx-button dx-button-normal dx-widget")
					)
						.append($(""))
						.appendTo(container);
			    }
			},
			//Botón
			{
			    width: '100px',
			    disabled: !data.habilitar_documento,
			    cellTemplate: function (container, options) {
			        //Documento_Causacion_Indice++;
			        $("<div id='txtdocumento_detalle_causacion_Boton_" + consecutivoDocumentoCausacion + "' style='display:none;'></div>").dxButton({
			            icon: "check",
			            type: "success",
			            tabIndex: Documento_Causacion_Indice + 1,
			            name: "txtdocumento_detalle_causacion_Boton" + consecutivoDocumentoCausacion,
			            id: "txtdocumento_detalle_causacion_Boton" + consecutivoDocumentoCausacion,
			            disabled: !data.habilitar_documento,
			            validationGroup: "ValidarGestionDocumentoDetalleCausacion_" + consecutivoDocumentoCausacion,
			            inputAttr: {
			                id: "txtdocumento_detalle_causacion_Boton" + consecutivoDocumentoCausacion,
			                style: "width: 100%; text-align:center;",
			            },
			            accessKey: "No",
			            onClick: function (e) {
			                var result = e.validationGroup.validate();
			                if (result.isValid) {

			                    ActualizarDocumentoDetalleCausacion(options.data, (options.row.rowIndex + 1));

			                } else {
			                    DevExpress.ui.notify("Debe validar los campos que estan en color rojo para poder guardar", 'error', 3000);
			                }

			            },
			            onContentReady: function (e) {

			                setTimeout(function () {
			                    $("#txtdocumento_detalle_causacion_Boton_" + (options.row.rowIndex + 1)).hide();
			                }
							, 200);

			            }
			        }).appendTo(container);
			    }
			}
            ]
			, summary: {
			    groupItems: [
				{
				    column: "IntValor",
				    summaryType: "sum",
				    displayFormat: " {0} Total ",
				    valueFormat: "currency"
				}]
, totalItems: [{
    name: "Suma",
    displayFormat: "{0}",
    valueFormat: "currency",
    summaryType: "custom"

},
]
, calculateCustomSummary: function (options) {
    if (options.name === "Suma") {
        if (options.summaryProcess === "start") {
            options.totalValue = 0;
            $('#TotalDetalle').text("");
        }
        if (options.summaryProcess === "calculate") {
            options.totalValue = options.totalValue + options.value.Valor;
            $('#TotalDetalle').text("Total:  " + FormatoHgi.monto(options.totalValue).replace("$-", "-$"));
        }
    }
}
			}

        });

        //Crear Nueva linea en blanco
        CrearNuevoDetalleCausacion(detalle_causacion_en_blanco.detalles);
    }

    function ActualizarDocumentoDetalleCausacion(detalle, index) {

        detalle = {
            "IdSeguridad": detalle.IdSeguridad,
            "IntTransaccion": txt_hgi_Causacion_Transaccion,
            "IntDocumento": $('#txtDocumentoCausacion').val(),
            "IntRegistro": index,
            "StrCuentaNIIF": (configuracion_transaccion_documento_causacion.modo_contable_usuario == "1") ? $("#txt_filtro_DocumentosCausacion_Detalle_Cuenta_" + index).val() : $("#txt_filtro_DocumentosCausacion_Detalle_CuentaEQ_" + index).val(),
            "StrCuentaPCGA": (configuracion_transaccion_documento_causacion.modo_contable_usuario == "0") ? $("#txt_filtro_DocumentosCausacion_Detalle_Cuenta_" + index).val() : $("#txt_filtro_DocumentosCausacion_Detalle_CuentaEQ_" + index).val(),
            "StrDetalle": $("#txtdocumento_detalle_causacion_" + (index)).dxTextBox("instance").option().value,
            "IntNaturaleza": $("#txt_filtro_DocumentosCausacion_Detalle_Naturaleza_" + index).val(),
            "StrTercero": $("#txt_filtro_DocumentosCausacion_Detalle_Tercero_" + index).val(),
            "StrReferencia": $("#txtdocumento_detalle_referencia_" + (index)).dxTextBox("instance").option().value,
            "IntValor": $("#txtdocumento_detalle_causacion_Valor_" + (index)).dxNumberBox("instance").option().value,

            "StrSucursal": $("#txt_filtro_DocumentosCausacion_Detalle_Sucursal_" + index).val(),
            "StrCcosto": $("#txt_filtro_DocumentosCausacion_Detalle_Ccosto_" + index).val(),
            "StrSubCcosto": $("#txt_filtro_DocumentosCausacion_Detalle_SubCcosto_" + index).val(),
            "IntBase": $("#txtdocumento_detalle_causacion_Base_" + (index)).dxNumberBox("instance").option().value,
            "IntBase2": $("#txtdocumento_detalle_causacion_Base2_" + (index)).dxNumberBox("instance").option().value,
            //"IntTRet": $("#txt_filtro_DocumentosCausacion_Detalle_Ret_" + index).val(),
            //"IntTIva": $("#txt_filtro_DocumentosCausacion_Detalle_TIva_" + index).val(),
            //"IntVrRet": $("#txtdocumento_detalle_causacion_VrRet_" + (index)).dxNumberBox("instance").option().value,
            //"IntVrIva": $("#txtdocumento_detalle_causacion_VrIva_" + (index)).dxNumberBox("instance").option().value,
            //"IntVrRIva": $("#txtdocumento_detalle_causacion_VrRIva_" + (index)).dxNumberBox("instance").option().value,

        }
        //angular.element('#DocumentosPagoController').scope().GuardarDetalleCausacionDocumentoCtrl(detalle, index);		
        $scope.GuardarDetalleCausacionDocumentoCtrl(detalle, index);
    }

    //Eliminar Detalle
    function EliminarDetalleCausacion(IdSeguridad) {

        SrvDocumentosCausaciones.EliminarDetalle(IdSeguridad).then(function (data) {
            //AlmacenDocumentosDetalleCausaciones.push([{
            //	type: "remove",
            //	key: IdSeguridad
            //}]);
            //LlenarEncabezado_DocumentoCausacion(data);
            ////$("#gridDocumentosCausaciones").dxDataGrid("instance").refresh();
            ConsultarCausacion(data.IdSeguridad);
        });
    }

    //Campos de totales y observaciones
    $("#txtDocumentoCausacion_Observaciones").dxTextArea({
        value: "",
        onValueChanged: function (data) {
            txt_hgi_documento_observaciones = data.value;
        }
    }).dxTextArea("instance");

    //$("#txtDocumentoCausacion_Totales_Manuales").dxRadioGroup({
    //	items: datos_totales_manuales,
    //	layout: "horizontal",
    //	displayExpr: "Descripcion",
    //	valueExpr: "Codigo",
    //	disabled: !configuracion_transaccion_documento_causacion.encabezado_totales_manuales,
    //	value: datos_totales_manuales[SeleccionarItem(datos_totales_manuales, txt_hgi_documento_totales_manuales)].Codigo,
    //	onValueChanged: function (data) {
    //		txt_hgi_documento_totales_manuales = data.value;
    //		if (txt_hgi_documento_totales_manuales == 1) {
    //			$("#txtDocumentoCausacion_RteFte").dxNumberBox({
    //				readOnly: false,
    //			});
    //			$("#txtDocumentoCausacion_RetIva").dxNumberBox({
    //				readOnly: false,
    //			});
    //		}
    //	},
    //	//onContentReady: function (data) {
    //	//	txt_hgi_documento_totales_manuales = datos_totales_manuales[SeleccionarItem(datos_totales_manuales, datos.IntModoGral)].Codigo;
    //	//$('#txtDocumentoCausacion_Totales_Manuales').keydown(function (data) {
    //	//	if (data.keyCode == 13 || data.keyCode == 113) {
    //	//		TeclaEnterParametrosGenerales("txtDocumentoCausacion_Totales_Manuales");
    //	//	}
    //	//});
    //	//},
    //});

    $("#txtDocumentoCausacion_RteFte").dxNumberBox({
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

    $("#txtDocumentoCausacion_RetIva").dxNumberBox({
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

    $("#txtDocumentoCausacion_RCree").dxNumberBox({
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

    $("#txtDocumentoCausacion_RetIca").dxNumberBox({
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

    $("#txtDocumentoCausacion_Neto").dxNumberBox({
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

    $("#txtDocumentoCausacion_Valor").dxNumberBox({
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

    $("#txt_documento_totales_Descuento").dxNumberBox({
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

    $("#txtDocumentoCausacion_SubTotal").dxNumberBox({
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

    $("#txtDocumentoCausacion_Iva").dxNumberBox({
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

    $("#txtDocumentoCausacion_IntOtrosCobros").dxNumberBox({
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

    $("#txtDocumentoCausacion_Total").dxNumberBox({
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

    // Botón Guardar
    $("#BtnGuardarCausacion").dxButton({
        icon: "save",
        text: "Guardar",
        type: "success",
        validationGroup: ValidarGestionCausacion,
        onClick: function (e) {
            var result = e.validationGroup.validate();
            if (result.isValid) {
                GuardarEncabezadoCausacion();
                //Se debe Validar si se va a colocar dentro del tecla enter del tercero
                ConsultarDetalleCausacion("");
            } else {
                abrirModal("modal_CausacionValidacion");
            }
        },
    });

    // Botón Eliminar
    $("#BtnEliminarCausacion").dxButton({
        icon: "close",
        text: "Eliminar",
        type: "danger",
        validationGroup: ValidarGestionCausacion,
        onClick: function (e) {
            var result = e.validationGroup.validate();
            if (result.isValid) {
                LoadSwalConfirm('error', 'Proceso', '¿Desea eliminar el registro ?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', EliminarDocumento, txt_hgi_Causacion_idSeguridad);
                //LoadSwalConfirm('error', 'Proceso', '¿Desea eliminar el usuario ' + options.data.StrIdUsuario + '?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.EliminarUsuario, options.data.IdSeguridad);
            } else {
                abrirModal("modal_CausacionValidacion");
            }
        }
    });

    //Eliminar Causación
    function EliminarDocumento(IdSeguridad) {
        SrvDocumentosCausaciones.Eliminar(IdSeguridad).then(function (data) {
            $("#lbldocumento_existencia").text("");
            try {
                if (data != "" && data != undefined) {
                    LoadSwalBasic('error', 'Proceso', data, 'btn btn-danger', 'Aceptar');
                }
            } catch (e) {
                //Se coloca esta validación ya que no siempre llega esta propiedad
            }
            DocumentosCausacionesIrAConsulta();
            $rootScope.ObtenerDocumentosCausaciones(txtDocumentoCausacion_Lista_Transacciones, fecha_inicio, fecha_fin, txtDocumentoCausacion_Numero_Documento, txt_hgi_Filtro_Causacion_Tercero);
        });
    }

    // Botón Atrás
    $("#BtnAtrasCausacion").dxButton({
        icon: "undo",
        text: "Atrás",
        type: "default",
        onClick: function (e) {
            DocumentosCausacionesIrAConsulta();
            $rootScope.ObtenerDocumentosCausaciones(txtDocumentoCausacion_Lista_Transacciones, fecha_inicio, fecha_fin, txtDocumentoCausacion_Numero_Documento, txt_hgi_Filtro_Causacion_Tercero);
        }
    });

    // Botón Nuevo
    $("#BtnNuevoCausacion").dxButton({
        icon: "add",
        text: "Nuevo",
        //type: "default",
        onClick: function (e) {

            // Limpiar formulario
            $("#lbl_causacion_ultimo_documento").text('');
            Set_Causacion_Transaccion('');
            txt_hgi_Causacion = "";
            LimpiarCausacion();

            DocumentosCausacionesIrAGestion();

            // Enfocar campo Transacciones
            //var indexTransaccion = $("#Causacion_Transaccion").dxLookup("instance").option().tabIndex;
            //indexTransaccion = indexTransaccion - 1;
            //envia_foco_al_siguiente_campo(indexTransaccion);
            $("#txt_filtro_Causacion_Transaccion").focus();
        }
    });

    // Botón Imprimir
    $("#BtnImprimirCausacion").dxButton({
        icon: "print",
        text: "Imprimir",
        visible: false,
        onClick: function (e) {
            if (configuracion_transaccion_documento_causacion.tipo_documento > 0) {
                if (url_pdf != "" && url_pdf != undefined && url_pdf != null) {
                    window.open(url_pdf);
                } else {
                    SrvDocumentosCausacionesElectronicos.ObtenerDocumento(txt_hgi_Causacion_idSeguridad, txt_hgi_Causacion_Transaccion).then(function (data) {
                        if (data.Ruta_Plataforma != "No se encontró una configuración para el ambiente y la versión solicitados.") {
                            window.open(data.Ruta_Plataforma + "/Views/ReportDesigner/ReportViewer.aspx?Documento=" + data.Documento + "&Configuracion=" + data.Configuracion);
                        } else {
                            LoadSwalBasic('error', 'Proceso', "Debe configurar un ambiente en la transacción", 'btn btn-danger', 'Aceptar');
                        }
                    });
                }
                //$('<form method="post" action="http://habilitacion.mifacturaenlinea.com.co/Views/ReportDesigner/ReportViewer.aspx" target="TheWindow"> <input type="hidden" name="Documento" value="' + data + '"></form>').appendTo('body').submit().remove();			
            } else {

                $.ajax({
                    url: sessionStorage.getItem("RutaServicios") + '/api/ObtenerAutenticacion', type: 'GET',
                    headers:
					{
					    'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
					},
                    success: function (datos) {
                        OpenNewWindowPost(sessionStorage.getItem("RutaServicios") + "/Views/ReportViewer.aspx", {
                            auth: JSON.stringify(datos),
                            id_seguridad: txt_hgi_Causacion_idSeguridad,
                            tipo_documento: configuracion_transaccion_documento_causacion.tipo_transaccion,
                            codigo_transaccion: txt_hgi_Causacion_Transaccion,
                            numero_documento: txt_hgi_Causacion
                        });
                    }
                });
            }

            //Consultamos el documento
            //ConsultarCausacion(txt_hgi_Causacion);
        }
    });

    //$("#BtnAjuste").dxButton({
    //	text: "AJUSTE",
    //	icon: "fieldchooser",
    //	visible: false,
    //	onClick: function (e) {
    //		var result = e.validationGroup.validate();
    //		if (result.isValid) {
    //			LoadSwalConfirm('error', 'Proceso', '¿Desea Realizar el Ajuste de Inventario ?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', AjusteDocumento, txt_hgi_Causacion_idSeguridad);
    //		} else {
    //			abrirModal("modal_CausacionValidacion");
    //		}
    //	}
    //});

    ////Ajuste Inventario Documento
    //function AjusteDocumento(IdSeguridad) {
    //	SrvDocumentosCausaciones.AjusteDocumento(IdSeguridad).then(function (data) {
    //		DevExpress.ui.notify("Documento guardado con exito", 'success', 3000);
    //		$("#txtDocumentoCausacion").val(data.IntDocumento);
    //		txt_hgi_Causacion = data.IntDocumento;
    //		txt_hgi_Causacion_idSeguridad = data.IdSeguridad;
    //		ConsultarDetalleCausacion(data);
    //	});
    //}

    // Consultar Causación por documento
    ConsultarCausacionPorDocumento = function (Codigo) {
        //ConsultarCausacion = function (Codigo) {
        LimpiarCausacion();

        if (txt_hgi_Causacion_Transaccion == undefined || txt_hgi_Causacion_Transaccion == "") {
            DevExpress.ui.notify("Debe seleccionar la transaccion", 'error', 3000);
            return false;
        }
        if (txt_hgi_Causacion == undefined || txt_hgi_Causacion == "") {
            //DevExpress.ui.notify("Debe ingresar el numero del documento", 'error', 3000);
            return false;
        }

        SrvDocumentosCausaciones.ObtenerPorDocumento(txt_hgi_Causacion_Transaccion, txt_hgi_Causacion).then(function (data) {

            //Se debe Validar si se va a colocar dentro del tecla enter del tercero
            txt_hgi_Causacion_Tercero = data.StrTercero
            txt_hgi_Causacion_Clase = data.StrClase
            txt_hgi_Causacion_idSeguridad = data.IdSeguridad
            //$rootScope.ConsultarProductos();

            //$("#lbl_causacion_ultimo_documento").text(data.IntDocumento);
            $("#txtDocumentoCausacion").val(data.IntDocumento);
            try {
                ConsultarDetalleCausacion(data);
            } catch (e) { }

            try {
                LlenarEncabezado_DocumentoCausacion(data);
            } catch (e) { }
        });

    }

    //LLenar Encabezado
    function LlenarEncabezado_DocumentoCausacion(data) {

        try {
            if (data.mensaje_contable != "" && data.mensaje_contable != undefined) {
                LoadSwalBasic('error', 'Proceso', data.mensaje_contable, 'btn btn-danger', 'Aceptar');
            }
        } catch (e) {
            //Se coloca esta validación ya que no siempre llega esta propiedad
        }

        $("#BtnImprimirCausacion").dxButton({ visible: data.Permiso.Imprimir });


        //if (configuracion_transaccion_documento_causacion.punto_venta == true) {
        //	$("#BtnPago").dxButton({
        //		visible: true,
        //		disabled: !data.habilitar_documento
        //	});
        //}

        //if (configuracion_transaccion_documento_causacion.permite_ajuste == true) {
        //	$("#BtnAjuste").dxButton({
        //		visible: true,
        //		disabled: !data.habilitar_documento
        //	});
        //}


        txt_hgi_Causacion_idSeguridad = data.IdSeguridad;
        Bloquear_Causacion_Tercero();
        $("#txt_filtro_Causacion_Tercero").attr("readOnly", "true");
        Set_Causacion_Tercero(data.StrTercero);


        $("#txtDocumentoCausacion_Referencia").dxNumberBox({ value: data.IntDocRef });
        if (configuracion_transaccion_documento_causacion.documento_referencia) {
            $("#txtDocumentoCausacion_Referencia").dxNumberBox({ disabled: !data.habilitar_documento });
        }

        $("#txtDocumentoCausacion_Fecha").dxDateBox({
            type: "date",
            displayFormat: "yyyy-MM-dd",
            value: new Date(data.DatFecha).toDateString()
			, disabled: !data.habilitar_documento
        });



        $("#txtDocumentoCausacion_Fecha_Vence").dxDateBox({
            type: "date",
            displayFormat: "yyyy-MM-dd",
            value: data.DatVencimiento
			, disabled: !data.habilitar_documento
        });



        $("#txtDocumentoCausacion_Referencia1").dxTextBox({
            value: (data.StrReferencia1 == null || data.StrReferencia1 == "") ? "" : data.StrReferencia1,
        });

        $("#txtDocumentoCausacion_Cartera").dxCheckBox({ value: data.IntCartera });



        try {
            Set_Causacion_Sucursal(data.StrSucursal);
        } catch (e) {

        }

        try {
            Set_Causacion_Ccosto(data.StrCCosto);
        } catch (e) {

        }

        try {
            Set_Causacion_SubCcosto(data.StrSubCCosto);
        } catch (e) {

        }

        try {

            if (data.StrClase != "") {
                Set_Causacion_Clase(data.StrClase);
            }
        } catch (e) {

        }

        //Bloquear todos los combo tabla si el documento esta deshabilitado
        //if (!data.habilitar_documento) {
        //	Bloquear_Causacion_Clase();
        //} else {
        //	if (configuracion_transaccion_documento_causacion.encabezado_maneja_Clase) {
        //		Desbloquear_Causacion_Clase();
        //	}
        //}

        //**********************Totales
        $("#txtDocumentoCausacion_Observaciones").dxTextArea({ value: data.StrObservaciones });

        //$("#txtDocumentoCausacion_Totales_Manuales").dxRadioGroup({ value: datos_totales_manuales[SeleccionarItem(datos_totales_manuales, data.IntTotalesManual)].Codigo });

        $("#txtDocumentoCausacion_RteFte").dxNumberBox(
		{
		    readOnly: true,
		    value: data.IntRetFte,
		    format: {
		        type: "fixedPoint",
		        precision: ptro_gen_valor_decimales
		    },
		    inputAttr: {
		        style: "width: 100%; text-align:right;",
		    },
		});

        $("#txtDocumentoCausacion_RetIva").dxNumberBox(
		{
		    readOnly: true,
		    value: data.IntRetIva,
		    format: {
		        type: "fixedPoint",
		        precision: ptro_gen_valor_decimales
		    },
		    inputAttr: {
		        style: "width: 100%; text-align:right;",
		    },
		});

        $("#txtDocumentoCausacion_RCree").dxNumberBox(
		{
		    readOnly: true,
		    value: data.IntRetCree,
		    format: {
		        type: "fixedPoint",
		        precision: ptro_gen_valor_decimales
		    },
		    inputAttr: {
		        style: "width: 100%; text-align:right;",
		    },
		});

        $("#txtDocumentoCausacion_RetIca").dxNumberBox(
		{
		    readOnly: true,
		    value: data.IntRetIca,
		    format: {
		        type: "fixedPoint",
		        precision: ptro_gen_valor_decimales
		    },
		    inputAttr: {
		        style: "width: 100%; text-align:right;",
		    },
		});

        //$("#txt_documento_totales_Descuento").dxNumberBox(
        //{
        //	readOnly: true,
        //	value: data.IntDDescuento,
        //	format: {
        //		type: "fixedPoint",
        //		precision: ptro_gen_valor_decimales
        //	},
        //	inputAttr: {
        //		style: "width: 100%; text-align:right;",
        //	},
        //});

        $("#txtDocumentoCausacion_SubTotal").dxNumberBox(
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

        $("#txtDocumentoCausacion_Iva").dxNumberBox(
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

        $("#txtDocumentoCausacion_IntOtrosCobros").dxNumberBox(
		{
		    readOnly: true,
		    value: data.IntOtrosCobros,
		    format: {
		        type: "fixedPoint",
		        precision: ptro_gen_valor_decimales
		    },
		    inputAttr: {
		        style: "width: 100%; text-align:right;",
		    },
		});

        $("#txtDocumentoCausacion_Total").dxNumberBox(
		{
		    readOnly: true,
		    value: data.IntTotal,
		    format: {
		        type: "fixedPoint",
		        precision: ptro_gen_valor_decimales
		    },
		    inputAttr: {
		        style: "width: 100%; text-align:right;",
		    },
		});


        $("#txtDocumentoCausacion_Neto").dxNumberBox(
		{
		    readOnly: true,
		    value: data.IntNeto,
		    format: {
		        type: "fixedPoint",
		        precision: ptro_gen_valor_decimales
		    },
		    inputAttr: {
		        style: "width: 100%; text-align:right;",
		    },
		});

        //**********************Totales
        $("#BtnGuardarCausacion").dxButton({
            disabled: !data.habilitar_documento
        });

        $("#BtnEliminarCausacion").dxButton({
            disabled: !data.habilitar_documento
        });

        if (configuracion_transaccion_documento_causacion.tipo_documento > 0) {
            $("#BtnDian").dxButton({
                disabled: !data.habilitar_btndian
            });
        }

        setTimeout(function () {
            $('input[accesskey="codigo_cuenta"]:last').focus();
        }, 500);

    }

    ////Cargar Detalle del Pedido
    //$rootScope.CargarPedido = function () {
    //	var transaccion_pedido = configuracion_transaccion_documento_causacion.encabezado_pedido_transaccion;
    //	SrvDocumentosCausaciones.CargarPedido(transaccion_pedido, txt_hgi_Documento_Pedido, txt_hgi_Documento_Bodega, "119", txt_hgi_Causacion_Transaccion, txt_hgi_Causacion, txt_hgi_Causacion_Tercero).then(function (data) {
    //		//Guardamos el documento para recalcularlo
    //		GuardarEncabezadoCausacion();
    //	});
    //}

    ////Cargar Encabezado del Pedido
    //$rootScope.CargarEncabezadoPedido = function () {
    //	var transaccion_pedido = txt_hgi_Causacion_Transaccion_Pedido;
    //	var documento_pedido = $('#Documento_Inicial_Pedido').dxNumberBox("instance").option().value;
    //	SrvDocumentosCausaciones.CargarEncabezadoPedido(transaccion_pedido, documento_pedido, txt_hgi_Documento_Bodega, "119", txt_hgi_Causacion_Transaccion, "0", "0").then(function (data) {
    //		try {
    //			if (data.mensaje_contable != "" && data.mensaje_contable != undefined) {
    //				LoadSwalBasic('error', 'Proceso', data.mensaje_contable, 'btn btn-danger', 'Aceptar');
    //			} else {
    //				DevExpress.ui.notify("Pedido cargado con exito", 'success', 3000);
    //			}
    //		} catch (e) {
    //			//Se coloca esta validación ya que no siempre llega esta propiedad
    //		}

    //		$("#txtDocumentoCausacion").val(data.IntDocumento);
    //		txt_hgi_Causacion = data.IntDocumento;
    //		ConsultarCausacion(data.IntDocumento);
    //		//GuardarEncabezadoCausacion();
    //	});
    //}

    ////Cargar Encabezado del Pedido
    //$rootScope.CargarDocumentoF8 = function () {
    //	var documento_carga = $('#Documento_Carga').dxNumberBox("instance").option().value;
    //	//var transaccion_carga = $('#Causacion_Transaccion_Carga').dxNumberBox("instance").option().value;
    //	SrvDocumentosCausaciones.CargarDocumentoF8(txt_hgi_Causacion_Transaccion, txt_hgi_Causacion + 1, txt_hgi_Causacion_Transaccion_Carga, documento_carga).then(function (data) {
    //		try {
    //			if (data.mensaje_contable != "" && data.mensaje_contable != undefined) {
    //				LoadSwalBasic('error', 'Proceso', data.mensaje_contable, 'btn btn-danger', 'Aceptar');
    //			} else {
    //				DevExpress.ui.notify("Documento cargado con exito", 'success', 3000);
    //			}
    //		} catch (e) {
    //			//Se coloca esta validación ya que no siempre llega esta propiedad
    //		}

    //		$("#txtDocumentoCausacion").val(data.IntDocumento);
    //		txt_hgi_Causacion = data.IntDocumento;
    //		ConsultarCausacion(data.IntDocumento);
    //		//GuardarEncabezadoCausacion();
    //	});
    //}

    // Resetear campos formulario
    LimpiarCausacion = function () {

        // Deshabilitar botones
        $("#BtnImprimirCausacion").dxButton({ visible: false });
        $("#BtnGuardarCausacion").dxButton({ disabled: false });
        $("#BtnDian").dxDropDownButton({ visible: false });
        $("#BtnPago").dxButton({ visible: false });
        $("#BtnAjuste").dxButton({ visible: false });

        /**
        * Pestaña General
        **/
        // Asignar valores
        txt_hgi_Causacion_idSeguridad = "";
        $("#lbldocumento_existencia").text("");
        $("#txtDocumentoCausacion").val('');
        ConsultarDetalleCausacion("");

        Set_Causacion_Tercero(configuracion_transaccion_documento_causacion.defecto_tercero);
        Set_Causacion_Clase("0");
        Set_Causacion_Sucursal(configuracion_transaccion_documento_causacion.defecto_sucursales);
        Set_Causacion_Ccosto(configuracion_transaccion_documento_causacion.defecto_centro_costo);
        Set_Causacion_SubCcosto(configuracion_transaccion_documento_causacion.defecto_sub_centro_costo);
        $("#txtDocumentoCausacion_Fecha").dxDateBox({ value: new Date().toDateString(), disabled: false });
        $("#txtDocumentoCausacion_Fecha_Vence").dxDateBox({ value: new Date().toDateString(), disabled: false });
        $("#txtDocumentoCausacion_Referencia").dxNumberBox({ value: 0, disabled: false });

        //txt_hgi_Causacion_fecha = new Date().toDateString();
        //txt_hgi_Causacion_fecha_vence = new Date().toDateString();

        // No se están usando
        //txt_hgi_Documento_fecha1 = new Date().toDateString();
        //txt_hgi_Documento_fecha2 = new Date().toDateString();
        //txt_hgi_Documento_fecha3 = new Date().toDateString();
        //txt_hgi_Documento_fecha4 = new Date().toDateString();

        // Desbloquear campos
        Desbloquear_Causacion_Tercero();
        Desbloquear_Causacion_Clase();
        Desbloquear_Causacion_Sucursal();
        Desbloquear_Causacion_Ccosto();
        Desbloquear_Causacion_SubCcosto();

        //**********************Totales
        $("#txtDocumentoCausacion_Observaciones").dxTextArea({ value: "" });
        //$("#txtDocumentoCausacion_Totales_Manuales").dxRadioGroup({ value: datos_totales_manuales[SeleccionarItem(datos_totales_manuales, 0)].Codigo });
        $("#txtDocumentoCausacion_RteFte").dxNumberBox({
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

        $("#txtDocumentoCausacion_RetIva").dxNumberBox({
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

        $("#txtDocumentoCausacion_RCree").dxNumberBox({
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

        $("#txtDocumentoCausacion_RetIca").dxNumberBox({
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

        $("#txtDocumentoCausacion_Neto").dxNumberBox({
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

        $("#txtDocumentoCausacion_Valor").dxNumberBox({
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

        $("#txt_documento_totales_Descuento").dxNumberBox({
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

        $("#txtDocumentoCausacion_SubTotal").dxNumberBox({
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

        $("#txtDocumentoCausacion_Iva").dxNumberBox({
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

        $("#txtDocumentoCausacion_IntOtrosCobros").dxNumberBox({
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

        $("#txtDocumentoCausacion_Total").dxNumberBox({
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
        //**********************Totales

        $("#gridDocumentosCausaciones").dxDataGrid({ disabled: false });
    }

    //Guarda Encabezado del documento
    GuardarEncabezadoCausacion = function () {

        if (documento_maneja_consecutivo == false) {
            txt_hgi_Causacion = $("#txtDocumentoCausacion").val();
        }

        var ObjDocumento = ({
            IdSeguridad: txt_hgi_Causacion_idSeguridad,
            IntDocumento: txt_hgi_Causacion,
            IntTransaccion: txt_hgi_Causacion_Transaccion,
            StrTercero: txt_hgi_Causacion_Tercero,
            StrClase: txt_hgi_Causacion_Clase,

            IntDocRef: txt_hgi_Causacion_DocRef,
            DatFecha: txt_hgi_Causacion_fecha,
            DatVencimiento: txt_hgi_Causacion_fecha_vence,
            StrPlazo: txt_hgi_Documento_Plazo,
            IntPorDescuento: txt_hgi_Documento_Descuento,
            //StrMoneda: txt_hgi_Documento_Moneda,
            //IntConceptoNotasDian: txt_hgi_Documento_NotasDIAN,
            //StrFormaDePagoDian: txt_hgi_Documento_FormasPagoDIAN,
            //StrConceptoDocAdicional: txt_hgi_Documento_Cpto_Doc_Adicional,
            //DatFecha1: txt_hgi_Documento_fecha1,
            //DatFecha2: txt_hgi_Documento_fecha2,
            //DatFecha3: txt_hgi_Documento_fecha3,
            //DatFecha4: txt_hgi_Documento_fecha4,
            StrObservaciones: txt_hgi_documento_observaciones,
            StrReferencia1: txt_hgi_Documento_Referencia1,
            //IntBodega: txt_hgi_Documento_Bodega,
            //IntBodegaDes: txt_hgi_Documento_Bodega_D,
            //IntPedido: txt_hgi_Documento_Pedido,
            //IntCartera: ($("#txtDocumentoCausacion_Cartera").dxCheckBox("instance").option().value) ? 1 : 0,
            StrSucursal: txt_hgi_Causacion_Sucursal,
            StrCCosto: txt_hgi_Causacion_Ccosto,
            StrSubCCosto: txt_hgi_Causacion_SubCcosto,
            //IntTotalesManual: txt_hgi_documento_totales_manuales,
            IntRetFte: (txt_hgi_documento_totales_manuales == 1) ? $("#txtDocumentoCausacion_RteFte").dxNumberBox("instance").option().value : 0,
            IntRetIva: (txt_hgi_documento_totales_manuales == 1) ? $("#txtDocumentoCausacion_RetIva").dxNumberBox("instance").option().value : 0,
        });

        if (txt_hgi_Causacion_idSeguridad == "" || txt_hgi_Causacion_idSeguridad == undefined) {
            SrvDocumentosCausaciones.Guardar(ObjDocumento).then(function (data) {
                DevExpress.ui.notify("Documento guardado con exito", 'success', 3000);
                $("#txtDocumentoCausacion").val(data.IntDocumento);
                txt_hgi_Causacion = data.IntDocumento;
                txt_hgi_Causacion_idSeguridad = data.IdSeguridad;
                txt_hgi_documento_observaciones = data.StrObservaciones;
                $("#txtDocumentoCausacion_Observaciones").dxTextArea({
                    value: data.StrObservaciones,
                });
                ConsultarDetalleCausacion(data);
                setTimeout(function () {
                    $('input[accesskey="codigo_cuenta"]:last').focus();
                }, 500);
            });
        } else {
            if (txt_hgi_Causacion == "" || txt_hgi_Causacion == undefined) {
                DevExpress.ui.notify("Documento invalido", 'error', 6000);
            } else {
                SrvDocumentosCausaciones.Editar(ObjDocumento).then(function (data) {
                    DevExpress.ui.notify("Documento actualizado con exito", 'success', 3000);
                    $("#txtDocumentoCausacion").val(data.IntDocumento);
                    txt_hgi_Causacion_idSeguridad = data.IdSeguridad;
                    ConsultarDetalleCausacion(data);
                    LlenarEncabezado_DocumentoCausacion(data);
                    setTimeout(function () {
                        $('input[accesskey="codigo_cuenta"]:last').focus();
                    }, 500);
                });
            }
        }
    }

    //Guardar Detalle del documento
    $scope.GuardarDetalleCausacionDocumentoCtrl = function (detalle, index) {

        if (detalle.IdSeguridad == undefined || detalle.IdSeguridad == "") {
            //validación para que no guarde dos veces el mismo detalle

            if (detalle.StrCuentaNIIF == "" || detalle.StrCuentaNIIF == undefined) {
                DevExpress.ui.notify("El Debe seleccionar la cuenta", 'error', 3000);
                return false;
            }

            if (detalle.StrCuentaPCGA == "" || detalle.StrCuentaPCGA == undefined) {
                DevExpress.ui.notify("El Debe seleccionar la cuenta", 'error', 3000);
                return false;
            }

            if (guardando_detalle_causacion_en_proceso) {
                DevExpress.ui.notify("El proceso anterior, aun no ha ternimado", 'error', 3000);
                return false;
            } else {
                guardando_detalle_causacion_en_proceso = true;
            }
            SrvDocumentosCausaciones.GuardarDetalle(detalle).then(function (data) {
                consecutivoCausacion = 0;
                ConsultarDetalleCausacion(data);
                LlenarEncabezado_DocumentoCausacion(data);

                $('input[accesskey="codigo_cuenta"]:last').focus();

                setTimeout(function () {
                    $('input[accesskey="codigo_cuenta"]:last').focus();
                    guardando_detalle_causacion_en_proceso = false;
                }, 1000);
            }, function (response) {
                guardando_detalle_causacion_en_proceso = false;
            });
        } else {
            SrvDocumentosCausaciones.EditarDetalle(detalle).then(function (data) {
                var lista_detalles_actualizados = data.detalles;
                consecutivoCausacion = 0;
                LlenarEncabezado_DocumentoCausacion(data)
                documento_detalle_modificado = true;
                causacion_detalle_pendiente = data.detalles;
                ActualizarGrid(index);

                setTimeout(function () {
                    $('#gridDocumentosCausaciones').focus();
                }, 1000);
            });
        }
    }

    //Actualizar Grid
    function ActualizarGrid(index) {
        var fLen = causacion_detalle_pendiente.length;
        for (i = 0; i < fLen; i++) {
            if (causacion_detalle_pendiente[i].IdSeguridad == detalle.IdSeguridad) {

                //$("#txtDocumentoCausacion_Detalle_Producto_" + index).dxTextBox({ value: causacion_detalle_pendiente[i].StrProducto });
                //$("#txtDocumentoCausacion_Detalle_Producto_Gratis_" + index).dxCheckBox({ value: causacion_detalle_pendiente[i].IntGratis });
                //$("#txtDocumentoCausacion_Detalle_Producto_Cubierto_" + index).dxCheckBox({ value: causacion_detalle_pendiente[i].IntBienCubierto });
                //$("#txtDocumentoCausacion_Detalle_Cantidad_" + index).dxNumberBox({ value: causacion_detalle_pendiente[i].IntCantidad });
                //$("#txtDocumentoCausacion_Detalle_ValorUnitario_" + index).dxNumberBox({ value: causacion_detalle_pendiente[i].IntValorUnitario });
                //$("#txtDocumentoCausacion_Detalle_ValorUnitario_Sin_" + index).dxNumberBox({ value: causacion_detalle_pendiente[i].IntValorUnitarioSin });
                //$("#txtDocumentoCausacion_Detalle_total_" + index).text(FormatoHgi.monto(causacion_detalle_pendiente[i].IntValorTotal, ptro_gen_valor_decimales));
                //$("#txtDocumentoCausacion_Detalle_Porcentaje_Des_" + index).dxNumberBox({ value: causacion_detalle_pendiente[i].IntPorDescuento });
                //$("#txtDocumentoCausacion_Detalle_VrDes_" + index).dxNumberBox({ value: causacion_detalle_pendiente[i].IntValorDescuento });
                //$("#txtDocumentoCausacion_Detalle_VrIva_" + index).text(FormatoHgi.monto(causacion_detalle_pendiente[i].IntValorIva, ptro_gen_valor_decimales));
                //$("#txtDocumentoCausacion_Detalle_VrImpuesto_" + index).text(FormatoHgi.monto(causacion_detalle_pendiente[i].IntVrImpuesto1, ptro_gen_valor_decimales));

                Detalle_actualizado(index);
                break;
            }
        }
    }

    //Configura el documento habilitando y deshabilitando campos según la transacción
    function ConfiguraDocumentoTransaccion(datos) {

        //General
        if (datos.codigo_tercero) {
            Desbloquear_Causacion_Tercero();
        } else {
            Bloquear_Causacion_Tercero();
        }

        $("#txtDocumentoCausacion_Observaciones").dxTextArea({ value: datos.observaciones });

        $("#txtDocumentoCausacion_Referencia").dxNumberBox({ disabled: !datos.documento_referencia });

        $("#txtDocumentoCausacion_Fecha").dxDateBox({
            disabled: !datos.fecha_doc,
            min: datos.fecha_inicial_periodo,
            max: datos.fecha_final_periodo,
        }).dxValidator({
            validationGroup: ValidarGestionCausacion,
        });

        $("#txtDocumentoCausacion_Fecha_Vence").dxDateBox({
            disabled: !datos.fecha_vence,
            min: txt_hgi_Causacion_fecha,
        });

        if (datos.encabezado_maneja_sucursal) {
            Desbloquear_Causacion_Sucursal();
        } else {
            Bloquear_Causacion_Sucursal();
            Set_Causacion_Sucursal(datos.defecto_sucursales);
        }

        if (datos.encabezado_maneja_ccosto) {
            Desbloquear_Causacion_Ccosto();
        } else {
            Bloquear_Causacion_Ccosto();
            Set_Causacion_Ccosto(datos.defecto_centro_costo);
        }

        if (datos.encabezado_maneja_Subccosto) {
            Desbloquear_Causacion_SubCcosto();
        } else {
            Bloquear_Causacion_SubCcosto();
            Set_Causacion_SubCcosto(datos.defecto_sub_centro_costo);
        }

        //Referencia 1 Encabezado
        $("#txtDocumentoCausacion_Referencia1").dxTextBox({ disabled: !datos.encabezado_referencia1_maneja });
        $("#lblDocumento_Referencia1_texto").text(datos.encabezado_referencia1_texto);

        if (datos.encabezado_referencia1_alfa == false) {

            $("#txtDocumentoCausacion_Referencia1").dxTextBox({}).dxValidator({
                validationGroup: ValidarGestionCausacion,
                validationRules: [{
                    type: "pattern",
                    pattern: "^[0-9]+$",
                    message: "El campo " + datos.encabezado_referencia1_texto + " no debe contener letras ni caracteres especiales."
                }]
            });
        }
    }

    //Función para validar cual es el siguiente campo
    function TeclaEnterDocumento(campo) {
        //var intervalo_cambio = 100;
        //switch (campo) {
        //	case "txt_filtro_Causacion_Tercero":
        //		setTimeout(function () {
        //			$('#txt_filtro_Causacion_Clase').focus();
        //		}, intervalo_cambio);
        //		break;
        //	case "txt_filtro_Causacion_Clase":
        //		//Foco a documento sucursal
        //		if (configuracion_transaccion_documento_causacion.encabezado_maneja_sucursal) {
        //			setTimeout(function () { $('#txt_filtro_Causacion_Sucursal').focus(); }, intervalo_cambio);
        //			break;
        //		}
        //		//Foco a Centro de Costo
        //		if (configuracion_transaccion_documento_causacion.encabezado_maneja_ccosto) {
        //			setTimeout(function () { $('#txt_filtro_Causacion_Ccosto').focus(); }, intervalo_cambio);
        //			break;
        //		}
        //		//Foco a fecha vence
        //		if (configuracion_transaccion_documento_causacion.encabezado_maneja_Subccosto) {
        //			setTimeout(function () { $('#txt_filtro_Causacion_SubCcosto').focus(); }, intervalo_cambio);
        //			break;
        //		}

        //		break;

        //	case "txtDocumentoCausacion_Referencia":
        //		//Foco a fecha documento
        //		if (configuracion_transaccion_documento_causacion.fecha_doc) {
        //			setTimeout(function () { $('input[accesskey="txtDocumentoCausacion_Fecha"]').focus(); }, intervalo_cambio);
        //			break;
        //		}
        //		//Foco a fecha vence
        //		if (configuracion_transaccion_documento_causacion.fecha_vence) {
        //			setTimeout(function () { $('input[accesskey="txtDocumentoCausacion_Fecha_Vence"]').focus(); }, intervalo_cambio);
        //			break;
        //		}

        //		break;
        //	case "txtDocumentoCausacion_Fecha":
        //		//Foco a fecha vence
        //		if (configuracion_transaccion_documento_causacion.fecha_vence) {
        //			setTimeout(function () { $('input[accesskey="txtDocumentoCausacion_Fecha_Vence"]').focus(); }, intervalo_cambio);
        //			break;
        //		}

        //		break;

        //	case "txt_filtro_Causacion_Sucursal":
        //		TeclaEnterDocumentoUbicacion("txt_filtro_Causacion_Sucursal");
        //		break;

        //	case "txt_filtro_Causacion_Ccosto":
        //		TeclaEnterDocumentoUbicacion("txt_filtro_Causacion_Ccosto");
        //		break;

        //	case "txt_filtro_Causacion_SubCcosto":
        //		TeclaEnterDocumentoUbicacion("txt_filtro_Causacion_SubCcosto");
        //		break;
        //	default:
        //		setTimeout(function () { $('#BtnGuardarCausacion').focus(); }, intervalo_cambio);
        //}
    }

    //Tecla Enter Transacciones
    $scope.TeclaEnterDocumentoCausacionTransaccionesCtrl = function (codigo_transaccion, documento) {

        if (Tecla_Enter_Transaccion) {
            $("#txt_filtro_Causacion_Tercero").focus();
            //Validamos que la transacción no este vacia para ir a buscar la configuración
            if (codigo_transaccion != undefined && codigo_transaccion != "") {

                $("#lbl_causacion_ultimo_documento").text('');
                $('#txtDocumentoCausacion').val("");
                txt_hgi_Causacion = "";

                SrvTransacciones.ConsultarConfiguracion(codigo_transaccion).then(function (datos) {

                    // Limpiar datos del formulario
                    LimpiarCausacion();

                    //Coloco el tab de General activo--se debe validar ya que aun tiene un pequeño detalle

                    $('#txt_filtro_Causacion_Tercero').focus();

                    $("#lbl_causacion_ultimo_documento").text(datos.ultimo_consecutivo);
                    //Se valida si manesa control de consecutivo
                    documento_maneja_consecutivo = datos.maneja_consecutivo;
                    //if (datos.maneja_consecutivo) {
                    //$("#txtDocumentoCausacion").val(datos.ultimo_consecutivo + 1); //datos.ultimo_consecutivo
                    //txt_hgi_Causacion = datos.ultimo_consecutivo + 1;
                    //}

                    configuracion_transaccion_documento_causacion = datos;

                    //Envia los datos de configuración al metodo que configura el documento según la trnasacción
                    ConfiguraDocumentoTransaccion(datos);

                    consecutivoCausacion = 0;
                    ConsultarDetalleCausacion("");

                    //Configura los indices de los campos
                    ConfigurarIndexDocumento();

                    $('#txt_filtro_Causacion_Tercero').focus();
                    setTimeout(function () { $('#txt_filtro_Causacion_Tercero').focus(); }, 1000);
                });
            }

            setTimeout(function () { $('#txt_filtro_Causacion_Tercero').focus(); }, 1000);
        } else {
            //Se coloca nuevamente esta variable en true para que se pueda consultar la transacción
            Tecla_Enter_Transaccion = true;
        }
    }

    function ConfigurarIndexDocumento() {
        var intervalo_cambio = 100;
        var index = 1000;
        Actualiza_TabIndex_Causacion_Transaccion(999);
        Actualiza_TabIndex_Causacion_Tercero(index);

        index += 1;
        Actualiza_TabIndex_Causacion_Clase(index);
        index += 1;

        //Ubicación
        if (configuracion_transaccion_documento_causacion.encabezado_maneja_sucursal) {
            Actualiza_TabIndex_Causacion_Sucursal(index);
            index += 1;
        }
        if (configuracion_transaccion_documento_causacion.encabezado_maneja_ccosto) {
            Actualiza_TabIndex_Causacion_Ccosto(index);
            index += 1;
        }
        if (configuracion_transaccion_documento_causacion.encabezado_maneja_ccosto) {
            Actualiza_TabIndex_Causacion_SubCcosto(index);
            index += 1;
        }

        if (configuracion_transaccion_documento_causacion.concepto_adicional) {
            Actualiza_TabIndex_Documento_Cpto_Doc_Adicional(index);
            index += 1;
        }

        //fecha documento
        if (configuracion_transaccion_documento_causacion.fecha_doc) {
            $("#txtDocumentoCausacion_Fecha").dxDateBox({ tabIndex: index });
            index += 1;
        }
        //fecha vence
        if (configuracion_transaccion_documento_causacion.fecha_vence) {
            $("#txtDocumentoCausacion_Fecha_Vence").dxDateBox({ tabIndex: index });
            index += 1;
        }
        //Documento referencia
        if (configuracion_transaccion_documento_causacion.documento_referencia) {
            $("#txtDocumentoCausacion_Referencia").dxNumberBox({ tabIndex: index });
            index += 1;
        }

        $("#BtnGuardarCausacion").attr("tabindex", index);
    }

    $scope.AsignarUltimoDocumento = function () {
        $("#txtDocumentoCausacion").val(configuracion_transaccion_documento_causacion.ultimo_consecutivo);
        $("#txtDocumentoCausacion").focus();
    }

    //Tecla Enter Terceros
    $scope.TeclaEnterDocumentoCausacionesTercerosCtrl = function (data) {

        if (data != "0" && txt_hgi_Causacion == "" || txt_hgi_Causacion == undefined) {
            SrvTerceros.ObtenerIdentificacion(txt_hgi_Causacion_Tercero).then(function (datosv) {
                txt_hgi_Causacion_Clase = datosv[0].StrClase;
                Set_Causacion_Clase(datosv[0].StrClase);
            });
        }

        TeclaEnterDocumento("txt_filtro_Causacion_Tercero");

        //if (configuracion_transaccion_documento_causacion.encabezado_maneja_bodega) {
        //	if ((txt_hgi_Documento_Bodega != "" && txt_hgi_Documento_Bodega != undefined) && (txt_hgi_Causacion_Tercero != "" && txt_hgi_Causacion_Tercero != undefined) && (txt_hgi_Causacion_Transaccion != "" && txt_hgi_Causacion_Transaccion != undefined)) {
        //		SrvDocumentosCausaciones.ConsultarQrySaldoPedidos(txt_hgi_Documento_Bodega, txt_hgi_Causacion_Tercero, configuracion_transaccion_documento_causacion.encabezado_pedido_transaccion).then(function (data) {
        //			Actualiza_Maestro_Documento_Pedido(data);
        //		});
        //	}
        //}

    }

    //TeclaEnterDocumentosCausacionesucursal
    $scope.TeclaEnterDocumentosCausacionesucursalCtrl = function (data) {
        TeclaEnterDocumento("txt_filtro_Causacion_Sucursal");
    }

    $scope.TeclaEnterDocumentoCcostolCtrl = function (data) {
        TeclaEnterDocumento("txt_filtro_Causacion_Ccosto");
    }

    $scope.TeclaEnterDocumentosCausacionesubCcostolCtrl = function (data) {
        TeclaEnterDocumento("txt_filtro_Causacion_SubCcosto");
    }

    function ConsultarCausacion(IdSeguridad) {
        SrvDocumentosCausaciones.ObtenerPorIdSeguridad(IdSeguridad).then(function (doc) {

            CargarConfiguracionTransaccion(doc).then(function (documento) {
                //Edición del formulario desde la lista de DocumentosCausaciones
                if (documento != "" && documento != undefined) {
                    txt_hgi_Causacion_idSeguridad = documento.IdSeguridad;
                    txt_hgi_Causacion = documento.IntDocumento;
                    //Se debe Validar si se va a colocar dentro del tecla enter del tercero
                    txt_hgi_Causacion_Tercero = documento.StrTercero
                    txt_hgi_Causacion_Clase = documento.StrClase

                    //$rootScope.ConsultarProductos();

                    $("#txtDocumentoCausacion").val(documento.IntDocumento);
                    try {
                        ConsultarDetalleCausacion(documento);
                    } catch (e) { }
                    try {
                        LlenarEncabezado_DocumentoCausacion(documento);
                    } catch (e) { }
                }

                //Configura los indices de los campos
                ConfigurarIndexDocumento();
            }, function (reason) {
                console.log(reason); // Error!
                Tecla_Enter_Transaccion = true;
            });
        });
    }

    var Tecla_Enter_Transaccion = true;
    $rootScope.EditarCausacion = function () {

        var id_doc_causacion_edit = sessionStorage.getItem("DocCausacionEdit");

        if (id_doc_causacion_edit != undefined && id_doc_causacion_edit != '') {
            DocumentosCausacionesIrAGestion();
            ConsultarCausacion(id_doc_causacion_edit);
        }
    };

    function CargarConfiguracionTransaccion(documento) {
        return new Promise(function (resolve, reject) {
            //SrvDocumentosCausaciones.ObtenerPorIdSeguridad($routeParams.IdSeguridad).then(function (documento) {
            Tecla_Enter_Transaccion = false;
            Set_Causacion_Transaccion(documento.IntTransaccion);
            //Validamos que la transacción no este vacia para ir a buscar la configuración
            if (txt_hgi_Causacion_Transaccion != undefined && txt_hgi_Causacion_Transaccion != "") {
                $('#txtDocumentoCausacion').val("");
                txt_hgi_Causacion = "";
                SrvTransacciones.ConsultarConfiguracion(txt_hgi_Causacion_Transaccion).then(function (datos) {

                    // Limpiar datos formulario
                    LimpiarCausacion();

                    //Coloco el tab de General activo--se debe validar ya que aun tiene un pequeño detalle
                    $('#txt_filtro_Causacion_Tercero').focus();

                    $("#lbl_causacion_ultimo_documento").text(datos.ultimo_consecutivo);
                    //Se valida si manesa control de consecutivo
                    documento_maneja_consecutivo = datos.maneja_consecutivo;
                    //if (datos.maneja_consecutivo) {
                    //$("#txtDocumentoCausacion").val(datos.ultimo_consecutivo + 1); //datos.ultimo_consecutivo
                    //txt_hgi_Causacion = datos.ultimo_consecutivo + 1;
                    //}

                    configuracion_transaccion_documento_causacion = datos;

                    //Envia los datos de configuración al metodo que configura el documento según la trnasacción
                    ConfiguraDocumentoTransaccion(datos);

                    consecutivoCausacion = 0;
                    ConsultarDetalleCausacion("");

                    resolve(documento);
                });
            }

            setTimeout(function () { $('#txt_filtro_Causacion_Tercero').focus(); }, 1000);

            //});
        });
    }

    $scope.TeclaEnterDocumentoCausacionTransaccionesPedidosCtrl = function (codigo_transaccion) {

        if ((codigo_transaccion != "" && codigo_transaccion != undefined) && configuracion_transaccion_documento_causacion.encabezado_maneja_pedido) {
            imagen_de_carga = false;
            SrvTransacciones.ConsultarDocumentoConsecutivo(codigo_transaccion).then(function (ultimo_consecutivo) {
                $("#Documento_Inicial_Pedido").dxNumberBox({
                    value: ultimo_consecutivo
                });
            });
        }
    }

    $scope.TeclaEnterDocumentoCausacionTransaccionesCargaCtrl = function (codigo_transaccion) {

        if ((codigo_transaccion != "" && codigo_transaccion != undefined) && configuracion_transaccion_documento_causacion.encabezado_maneja_pedido) {
            imagen_de_carga = false;
            SrvTransacciones.ConsultarDocumentoConsecutivo(codigo_transaccion).then(function (ultimo_consecutivo) {
                $("#Documento_Carga").dxNumberBox({
                    value: ultimo_consecutivo
                });
            });
        }
    }

    SrvComboTabla.ObtenerFiltro({
        Titulo: "Transacción",
        Nombre: 'Causacion_Transaccion_Pedido',
        ValidarVacio: true,
        index: 2000,
        LargoCodigo: 3,
        LargoTexto: 9,
        Nombre_Function: "TeclaEnterDocumentoCausacionTransaccionesPedidos();",
        Grupo_Validacion: "ValidarGestionDocumentoPedido"
    }
	).then(function (Datos) {
	    $scope.Causacion_Transaccion_Pedido = Datos;
	});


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
                if (configuracion_transaccion_documento_causacion.encabezado_maneja_pedido) {
                    var documento = $('#Documento_Inicial_Pedido').dxNumberBox("instance").option().value;
                    LoadSwalConfirm('warning', 'Cargar Pedido', '¿Desea cargar el pedido ' + documento + '?', 'btn btn-success', 'Aceptar', 'btn btn-danger', 'Cancelar', $rootScope.CargarEncabezadoPedido);
                    cerrarModal('modal_Documento_Pedidos');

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
            cerrarModal('modal_Documento_Pedidos');
        },

    });

    $("#Btn_Documento_Carga_Aceptar").dxButton({
        text: "Aceptar",
        type: "success",
        tabIndex: 2002,
        validationGroup: ValidarGestionDocumentoPedido,
        onClick: function (e) {


            //Proceso Cargar documento F8
            try {
                if (configuracion_transaccion_documento_causacion.encabezado_carga_documento_F8) {
                    var documento = $('#Documento_Carga').dxNumberBox("instance").option().value;
                    LoadSwalConfirm('warning', 'Cargar Documento', '¿Desea cargar el documento ' + documento + '?', 'btn btn-success', 'Aceptar', 'btn btn-danger', 'Cancelar', $rootScope.CargarDocumentoF8);
                    cerrarModal('modal_Documento_Carga');

                }
            } catch (e) {

            }


        },

    });

    $("#Btn_Documento_Carga_Cancelar").dxButton({
        text: "Cancelar",
        type: "danger",
        tabIndex: 2003,
        validationGroup: ValidarGestionDocumentoPedido,
        onClick: function (e) {
            cerrarModal('modal_Documento_Carga');
        },

    });


    SrvComboTabla.ObtenerFiltro({
        Titulo: "Transacción",
        Nombre: 'Causacion_Transaccion_Carga',
        urlapi: '/api/Transacciones/Consultar?valida_permiso=false',
        ValidarVacio: true,
        index: 2000,
        LargoCodigo: 3,
        LargoTexto: 9,
        Nombre_Function: "TeclaEnterDocumentoCausacionTransaccionesCarga();",
        //Grupo_Validacion: "ValidarGestionCausacion"
    }
	).then(function (Datos) {
	    $scope.Causacion_Transaccion_Carga = Datos;
	});


    $("#Documento_Carga").dxNumberBox({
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

    //Cargar Lista de Pie de Pagina	
    //Cuenta
    SrvComboTabla.ObtenerFiltro({
        Titulo: "Cuenta",
        Nombre: 'Documento_Causacion_Pie_Cuenta',
        urlapi2: '/api/PlanContable/Consultar?cuenta_movimiento=true&valida_permiso=false',
        urlapi3: '/api/PlanContable/ConsultarPorCodigo?ModoActual=true&codigo=',
        ValidarVacio: true,
        index: 4,
        LargoCodigo: 4,
        LargoTexto: 8,
    }).then(function (Datos) {
        $scope.Documento_Causacion_Pie_Cuenta = Datos;
        setTimeout(function () {
            Bloquear_Documento_Causacion_Pie_Cuenta();
        }, 1000);
    });

    //Tercero
    SrvComboTabla.ObtenerFiltro({
        Titulo: "Tercero",
        Nombre: 'Documento_Causacion_Pie_Tercero',
        urlapi2: '/api/Terceros/Consultar?valida_permiso=false',
        urlapi3: '/api/Terceros/ConsultarPorCodigo?codigo_identificacion=',
        ValidarVacio: true,
        index: 4,
        LargoCodigo: 4,
        LargoTexto: 8,
    }).then(function (Datos) {
        $scope.Documento_Causacion_Pie_Tercero = Datos;
        setTimeout(function () {
            Bloquear_Documento_Causacion_Pie_Tercero();
        }, 1000);
    });

    // Centro de Cost
    SrvComboTabla.ObtenerFiltro({
        Titulo: "Centro de Costo",
        Nombre: 'Documento_Causacion_Pie_CCosto',
        urlapi: '/api/CentrosCostos/Consultar?valida_permiso=false',
        ValidarVacio: true,
        index: 8,
        LargoCodigo: 4,
        LargoTexto: 8,
    }).then(function (Datos) {
        $scope.Documento_Causacion_Pie_CCosto = Datos;
        setTimeout(function () {
            Bloquear_Documento_Causacion_Pie_CCosto();
        }, 1000);
    });

    // Sub Centro de Costo
    SrvComboTabla.ObtenerFiltro({
        Titulo: "Sub Centro de Costo",
        Nombre: 'Documento_Causacion_Pie_SCCosto',
        urlapi: '/api/SubCentrosCostos/Consultar?valida_permiso=false',
        ValidarVacio: true,
        index: 8,
        LargoCodigo: 4,
        LargoTexto: 8
    }).then(function (Datos) {
        $scope.Documento_Causacion_Pie_SCCosto = Datos;
        setTimeout(function () {
            Bloquear_Documento_Causacion_Pie_SCCosto();
        }, 1000);
    });

    function actualizar_descripcion_campos_encabezado(registro_actual) {

        var Cuenta = $("#txt_filtro_DocumentosCausacion_Detalle_Cuenta_" + registro_actual).val();
        if (Cuenta != undefined) {
            Set_Documento_Causacion_Pie_Cuenta(Cuenta);
        } else {
            Set_Documento_Causacion_Pie_Cuenta('');
        }

        var Tercero = $("#txt_filtro_DocumentosCausacion_Detalle_Tercero_" + registro_actual).val();
        if (Tercero != undefined) {
            Set_Documento_Causacion_Pie_Tercero(Tercero);
        } else {
            Set_Documento_Causacion_Pie_Tercero('');
        }

        var CCosto = $("#txt_filtro_DocumentosCausacion_Detalle_Ccosto_" + registro_actual).val();
        if (CCosto != undefined) {
            Set_Documento_Causacion_Pie_CCosto(CCosto);
        } else {
            Set_Documento_Causacion_Pie_CCosto('');
        }

        var SCCosto = $("#txt_filtro_DocumentosCausacion_Detalle_SubCcosto_" + registro_actual).val();
        if (SCCosto != undefined) {
            Set_Documento_Causacion_Pie_SCCosto(SCCosto);
        } else {
            Set_Documento_Causacion_Pie_SCCosto('');
        }
    }

    $scope.TeclaEnterDocumentoCausacionNaturalezaCtrl = function (index, valor) {
        TeclaEnterDocumentoDetalleCausacion("txt_filtro_DocumentosCausacion_Detalle_Naturaleza", index);
    }

    $scope.TeclaEnterDocumentoCausacionCuentaCtrl = function (index, valor, Asig_Valor) {
        if (valor != "") {
            SrvPlanContable.ObtenerPorCodigoCausacion(valor, true).then(function (data) {

                if (data.CuentaMovimiento) {
                    if (Asig_Valor) {
                        window["Set_DocumentosCausacion_Detalle_Naturaleza_" + index](configuracion_transaccion_documento_causacion.naturaleza);
                    }
                    //Validaciones
                    //Tercero
                    var Campo = "DocumentosCausacion_Detalle_Tercero_" + index;
                    if (data.Tercero == 0) {
                        window["Bloquear_" + Campo]();
                        //window["Set_" + Campo]("0");
                        if (Asig_Valor) {
                            window["Set_" + Campo](txt_hgi_Causacion_Tercero);
                        }
                    } else {
                        window["Desbloquear_" + Campo]();
                        if (Asig_Valor) {
                            window["Set_" + Campo](txt_hgi_Causacion_Tercero);
                        }
                    }

                    //Documento Referencia
                    if (data.Referencia == 0) {
                        $("#txtdocumento_detalle_referencia_" + (index)).dxTextBox({ disabled: true });
                    } else {
                        $("#txtdocumento_detalle_referencia_" + (index)).dxTextBox({ disabled: false });
                    }

                    //Sucursal
                    Campo = "DocumentosCausacion_Detalle_Sucursal_" + index;
                    if (data.Sucursal == 0) {
                        window["Bloquear_" + Campo]();
                        if (Asig_Valor) {
                            window["Set_" + Campo]("0");
                        }
                    } else {
                        window["Desbloquear_" + Campo]();
                    }

                    //Centro de Costo
                    Campo = "DocumentosCausacion_Detalle_Ccosto_" + index;
                    if (data.CCosto == 0) {
                        window["Bloquear_" + Campo]();
                        if (Asig_Valor) {
                            window["Set_" + Campo]("0");
                        }
                    } else {
                        window["Desbloquear_" + Campo]();
                    }

                    //Sub Centro de Costo
                    Campo = "DocumentosCausacion_Detalle_SubCcosto_" + index;
                    if (data.SubCCosto == 0) {
                        window["Bloquear_" + Campo]();
                        if (Asig_Valor) {
                            window["Set_" + Campo]("0");
                        }
                    } else {
                        window["Desbloquear_" + Campo]();
                    }

                    //Base
                    if (data.Base == 0) {
                        $("#txtdocumento_detalle_causacion_Base_" + (index)).dxNumberBox({ disabled: true });
                    } else {
                        $("#txtdocumento_detalle_causacion_Base_" + (index)).dxNumberBox({ disabled: false });
                    }

                    //Base2
                    if (data.Base2 == 0) {
                        $("#txtdocumento_detalle_causacion_Base2_" + (index)).dxNumberBox({ disabled: true });
                    } else {
                        $("#txtdocumento_detalle_causacion_Base2_" + (index)).dxNumberBox({ disabled: false });
                    }
                    if (Asig_Valor) {
                        //Cuenta Equivalente
                        if ($("#txt_filtro_DocumentosCausacion_Detalle_CuentaEQ_" + index).val() == "" || $("#txt_filtro_DocumentosCausacion_Detalle_CuentaEQ_" + index).val() == undefined) {
                            window["Set_DocumentosCausacion_Detalle_CuentaEQ_" + index](data.CuentaEQ);
                        }
                        $("#txt_filtro_DocumentosCausacion_Detalle_CuentaEQ_" + index).focus();
                    }
                } else {
                    DevExpress.ui.notify("La cuenta no es de nivel de detalle", 'error', 3000);
                    window["Set_DocumentosCausacion_Detalle_Cuenta_" + index]('');
                    $("#txt_filtro_DocumentosCausacion_Detalle_Cuenta_" + index).focus();
                }

            });
        }
    }

    $scope.TeclaEnterDocumentoCausacionCuentaEQCtrl = function (index, valor) {
        SrvPlanContable.ObtenerPorCodigoCausacion(valor, false).then(function (data) {

            if (data.CuentaMovimiento) {
                //$("#txtdocumento_detalle_causacion_cursor_" + index).focus();
            } else {
                DevExpress.ui.notify("La cuenta no es de nivel de detalle", 'error', 3000);
                window["Set_DocumentosCausacion_Detalle_CuentaEQ_" + index]('');
                $("#txt_filtro_DocumentosCausacion_Detalle_CuentaEQ_" + index).focus();
            }

        });
    }

    function TeclaEnterDocumentoDetalleCausacion(campo, index) {
        console.log("Tecla Enter ", campo);
        var intervalo = 0;
        switch (campo) {
            //Naturaleza
            case "txt_filtro_DocumentosCausacion_Detalle_Naturaleza":
                //Sucursal
                if (!$('#txt_filtro_DocumentosCausacion_Detalle_Tercero_' + index)[0].disabled) {
                    setTimeout(function () {
                        $('#txt_filtro_DocumentosCausacion_Detalle_Tercero_' + index).focus();
                    }, intervalo);
                    break;
                }
                //Doc Ref
                if (!$('#txtdocumento_detalle_referencia_cursor_' + index)[0].disabled) {

                    setTimeout(function () {
                        $('#txtdocumento_detalle_referencia_cursor_' + index).focus();
                    }, intervalo);
                    break;
                }
                //Doc Ref
                if (!$('#txt_filtro_DocumentosCausacion_Detalle_Sucursal_' + index)[0].disabled) {
                    setTimeout(function () {
                        $('#txt_filtro_DocumentosCausacion_Detalle_Sucursal_' + index).focus();
                    }, intervalo);
                    break;
                }
                //Centro de Costo
                if (!$('#txt_filtro_DocumentosCausacion_Detalle_Ccosto_' + index)[0].disabled) {
                    setTimeout(function () {
                        $('#txt_filtro_DocumentosCausacion_Detalle_Ccosto_' + index).focus();
                    }, intervalo);
                    break;
                }
                //Sub Centro de Costo
                if (!$('#txt_filtro_DocumentosCausacion_Detalle_SubCcosto_' + index)[0].disabled) {
                    setTimeout(function () {
                        $('#txt_filtro_DocumentosCausacion_Detalle_SubCcosto_' + index).focus();
                    }, intervalo);
                    break;
                }
                //Valor
                if (!$('#txtdocumento_detalle_causacion_Valor_cursor_' + index)[0].disabled) {
                    setTimeout(function () {
                        $('#txtdocumento_detalle_causacion_Valor_cursor_' + index).focus();
                    }, intervalo);
                    break;
                }
                //Base
                if (!$('#txtdocumento_detalle_causacion_Base_cursor_' + index)[0].disabled) {
                    setTimeout(function () {
                        $('#txtdocumento_detalle_causacion_Base_cursor_' + index).focus();
                    }, intervalo);
                    break;
                }
                //Base2
                if (!$('#txtdocumento_detalle_causacion_Base2_cursor_' + index)[0].disabled) {
                    setTimeout(function () {
                        $('#txtdocumento_detalle_causacion_Base2_cursor_' + index).focus();
                    }, intervalo);
                    break;
                }
                //Tercero
            case "txt_filtro_DocumentosCausacion_Detalle_Tercero":
                //Doc Ref
                if (!$('#txtdocumento_detalle_referencia_cursor_' + index)[0].disabled) {

                    setTimeout(function () {
                        $('#txtdocumento_detalle_referencia_cursor_' + index).focus();
                    }, intervalo);
                    break;
                }
                //Doc Sucursal
                if (!$('#txt_filtro_DocumentosCausacion_Detalle_Sucursal_' + index)[0].disabled) {
                    setTimeout(function () {
                        $('#txt_filtro_DocumentosCausacion_Detalle_Sucursal_' + index).focus();
                    }, intervalo);
                    break;
                }
                //Centro de Costo
                if (!$('#txt_filtro_DocumentosCausacion_Detalle_Ccosto_' + index)[0].disabled) {
                    setTimeout(function () {
                        $('#txt_filtro_DocumentosCausacion_Detalle_Ccosto_' + index).focus();
                    }, intervalo);
                    break;
                }
                //Sub Centro de Costo
                if (!$('#txt_filtro_DocumentosCausacion_Detalle_SubCcosto_' + index)[0].disabled) {
                    setTimeout(function () {
                        $('#txt_filtro_DocumentosCausacion_Detalle_SubCcosto_' + index).focus();
                    }, intervalo);
                    break;
                }
                //Valor
                if (!$('#txtdocumento_detalle_causacion_Valor_cursor_' + index)[0].disabled) {
                    setTimeout(function () {
                        $('#txtdocumento_detalle_causacion_Valor_cursor_' + index).focus();
                    }, intervalo);
                    break;
                }
                //Base
                if (!$('#txtdocumento_detalle_causacion_Base_cursor_' + index)[0].disabled) {
                    setTimeout(function () {
                        $('#txtdocumento_detalle_causacion_Base_cursor_' + index).focus();
                    }, intervalo);
                    break;
                }
                //Base2
                if (!$('#txtdocumento_detalle_causacion_Base2_cursor_' + index)[0].disabled) {
                    setTimeout(function () {
                        $('#txtdocumento_detalle_causacion_Base2_cursor_' + index).focus();
                    }, intervalo);
                    break;
                }
                //Referencia
            case "txtdocumento_detalle_referencia":
                //Sucursal
                if (!$('#txt_filtro_DocumentosCausacion_Detalle_Sucursal_' + index)[0].disabled) {
                    setTimeout(function () {
                        $('#txt_filtro_DocumentosCausacion_Detalle_Sucursal_' + index).focus();
                    }, intervalo);
                    break;
                }
                //Centro de Costo
                if (!$('#txt_filtro_DocumentosCausacion_Detalle_Ccosto_' + index)[0].disabled) {
                    setTimeout(function () {
                        $('#txt_filtro_DocumentosCausacion_Detalle_Ccosto_' + index).focus();
                    }, intervalo);
                    break;
                }
                //Sub Centro de Costo
                if (!$('#txt_filtro_DocumentosCausacion_Detalle_SubCcosto_' + index)[0].disabled) {
                    setTimeout(function () {
                        $('#txt_filtro_DocumentosCausacion_Detalle_SubCcosto_' + index).focus();
                    }, intervalo);
                    break;
                }
                //Valor
                if (!$('#txtdocumento_detalle_causacion_Valor_cursor_' + index)[0].disabled) {
                    setTimeout(function () {
                        $('#txtdocumento_detalle_causacion_Valor_cursor_' + index).focus();
                    }, intervalo);
                    break;
                }
                //Base
                if (!$('#txtdocumento_detalle_causacion_Base_cursor_' + index)[0].disabled) {
                    setTimeout(function () {
                        $('#txtdocumento_detalle_causacion_Base_cursor_' + index).focus();
                    }, intervalo);
                    break;
                }
                //Base2
                if (!$('#txtdocumento_detalle_causacion_Base2_cursor_' + index)[0].disabled) {
                    setTimeout(function () {
                        $('#txtdocumento_detalle_causacion_Base2_cursor_' + index).focus();
                    }, intervalo);
                    break;
                }
                //Sucursal
            case "txt_filtro_DocumentosCausacion_Detalle_Sucursal":
                //Centro de Costo
                if (!$('#txt_filtro_DocumentosCausacion_Detalle_Ccosto_' + index)[0].disabled) {
                    setTimeout(function () {
                        $('#txt_filtro_DocumentosCausacion_Detalle_Ccosto_' + index).focus();
                    }, intervalo);
                    break;
                }
                //Sub Centro de Costo
                if (!$('#txt_filtro_DocumentosCausacion_Detalle_SubCcosto_' + index)[0].disabled) {
                    setTimeout(function () {
                        $('#txt_filtro_DocumentosCausacion_Detalle_SubCcosto_' + index).focus();
                    }, intervalo);
                    break;
                }
                //Valor
                if (!$('#txtdocumento_detalle_causacion_Valor_cursor_' + index)[0].disabled) {
                    setTimeout(function () {
                        $('#txtdocumento_detalle_causacion_Valor_cursor_' + index).focus();
                    }, intervalo);
                    break;
                }
                //Base
                if (!$('#txtdocumento_detalle_causacion_Base_cursor_' + index)[0].disabled) {
                    setTimeout(function () {
                        $('#txtdocumento_detalle_causacion_Base_cursor_' + index).focus();
                    }, intervalo);
                    break;
                }
                //Base2
                if (!$('#txtdocumento_detalle_causacion_Base2_cursor_' + index)[0].disabled) {
                    setTimeout(function () {
                        $('#txtdocumento_detalle_causacion_Base2_cursor_' + index).focus();
                    }, intervalo);
                    break;
                }
                //Centro de Costo
            case "txt_filtro_DocumentosCausacion_Detalle_Ccosto":
                //Sub Centro de Costo
                if (!$('#txt_filtro_DocumentosCausacion_Detalle_SubCcosto_' + index)[0].disabled) {
                    setTimeout(function () {
                        $('#txt_filtro_DocumentosCausacion_Detalle_SubCcosto_' + index).focus();
                    }, intervalo);
                    break;
                }
                //Valor
                if (!$('#txtdocumento_detalle_causacion_Valor_cursor_' + index)[0].disabled) {
                    setTimeout(function () {
                        $('#txtdocumento_detalle_causacion_Valor_cursor_' + index).focus();
                    }, intervalo);
                    break;
                }
                //Base
                if (!$('#txtdocumento_detalle_causacion_Base_cursor_' + index)[0].disabled) {
                    setTimeout(function () {
                        $('#txtdocumento_detalle_causacion_Base_cursor_' + index).focus();
                    }, intervalo);
                    break;
                }
                //Base2
                if (!$('#txtdocumento_detalle_causacion_Base2_cursor_' + index)[0].disabled) {
                    setTimeout(function () {
                        $('#txtdocumento_detalle_causacion_Base2_cursor_' + index).focus();
                    }, intervalo);
                    break;
                }
                //Sub Centro de Costo
            case "txt_filtro_DocumentosCausacion_Detalle_SubCcosto":
                //Valor
                if (!$('#txtdocumento_detalle_causacion_Valor_cursor_' + index)[0].disabled) {
                    setTimeout(function () {
                        $('#txtdocumento_detalle_causacion_Valor_cursor_' + index).focus();
                    }, intervalo);
                    break;
                }
                //Base
                if (!$('#txtdocumento_detalle_causacion_Base_cursor_' + index)[0].disabled) {
                    setTimeout(function () {
                        $('#txtdocumento_detalle_causacion_Base_cursor_' + index).focus();
                    }, intervalo);
                    break;
                }
                //Base2
                if (!$('#txtdocumento_detalle_causacion_Base2_cursor_' + index)[0].disabled) {
                    setTimeout(function () {
                        $('#txtdocumento_detalle_causacion_Base2_cursor_' + index).focus();
                    }, intervalo);
                    break;
                }
                //Valor
            case "txtdocumento_detalle_causacion_Valor":
                //Base
                if (!$('#txtdocumento_detalle_causacion_Base_cursor_' + index)[0].disabled) {
                    setTimeout(function () {
                        $('#txtdocumento_detalle_causacion_Base_cursor_' + index).focus();
                    }, intervalo);
                    break;
                }
                //Base2
                if (!$('#txtdocumento_detalle_causacion_Base2_cursor_' + index)[0].disabled) {
                    setTimeout(function () {
                        $('#txtdocumento_detalle_causacion_Base2_cursor_' + index).focus();
                    }, intervalo);
                    break;
                }
                //Base
            case "txtdocumento_detalle_causacion_Base":
                //Base2
                if (!$('#txtdocumento_detalle_causacion_Base2_cursor_' + index)[0].disabled) {
                    setTimeout(function () {
                        $('#txtdocumento_detalle_causacion_Base2_cursor_' + index).focus();
                    }, intervalo);
                    break;
                }

                $('#txtdocumento_detalle_causacion_Boton_' + index).focus();
        }
    }

    $("#txt_filtro_Causacion_Transaccion").focus();

});

//Tecla Enter Transacciones
function TeclaEnterDocumentoCausacionTransacciones() {
    angular.element('#DocumentosCausacionesGestionController').scope().TeclaEnterDocumentoCausacionTransaccionesCtrl(txt_hgi_Causacion_Transaccion, txt_hgi_Causacion);
}

//Tecla Enter Tercero
function TeclaEnterDocumentoCausacionesTerceros() {
    angular.element('#DocumentosCausacionesGestionController').scope().TeclaEnterDocumentoCausacionesTercerosCtrl(txt_hgi_Causacion_Tercero);
}

//TeclaEnterDocumentosCausacionesucursal
function TeclaEnterDocumentosCausacionesucursal() {
    angular.element('#DocumentosCausacionesGestionController').scope().TeclaEnterDocumentosCausacionesucursalCtrl(txt_hgi_Causacion_Sucursal);
}

function TeclaEnterDocumentoCcosto() {
    angular.element('#DocumentosCausacionesGestionController').scope().TeclaEnterDocumentoCcostoCtrl(txt_hgi_Causacion_Ccosto);
}

function TeclaEnterDocumentosCausacionesubCcosto() {
    angular.element('#DocumentosCausacionesGestionController').scope().TeclaEnterDocumentosCausacionesubCcostoCtrl(txt_hgi_Causacion_SubCcosto);
}

function TeclaEnterDocumentoCausacionCuenta(parametro, valor) {
    angular.element('#DocumentosCausacionesGestionController').scope().TeclaEnterDocumentoCausacionCuentaCtrl(parametro, valor);
}

function TeclaEnterDocumentoCausacionCuentaEQ(parametro, valor) {
    angular.element('#DocumentosCausacionesGestionController').scope().TeclaEnterDocumentoCausacionCuentaEQCtrl(parametro, valor);
}

//function TeclaEnterDocumentoCausacionNaturaleza(parametro, valor) {
//	angular.element('#DocumentosCausacionesGestionController').scope().TeclaEnterDocumentoCausacionNaturalezaCtrl(parametro, valor);
//}

//Carga nuevo Detalle Causacion
function CrearNuevoDetalleCausacion(data) {
    consecutivoCausacion = 0;
    if (data != "") {
        data.forEach(function (d) {
            DocumentosCausaciones = d;
            AlmacenDocumentosDetalleCausaciones.push([{ type: "insert", data: DocumentosCausaciones }]);
        });
    }
}

//************Validaciones
function documento_detalle_causacion_pendiente_por_actualizar(index) {
    $("#txtdocumento_detalle_causacion_Boton_" + index).show();
    $("#txtdocumento_detalle_causacion_Boton_" + index).dxButton({ accessKey: "si" });
    //$("#txtdocumento_detalle_causacion_Boton_" + index).dxButton({ visible: true });
}

function Detalle_actualizado(index) {
    $("#txtdocumento_detalle_causacion_Boton_" + index).hide();
    $("#txtdocumento_detalle_causacion_Boton_" + index).dxButton({ accessKey: "no" });
    //$("#txtdocumento_detalle_causacion_Boton_" + index).dxButton({ visible: false });
}

//Gestionar consulta y edición
function DocumentosCausacionesIrAConsulta() {
    sessionStorage.removeItem("DocCausacionEdit");
    $("#PnlConsultaDocumentosCausaciones").show();
    $("#PnlGestionDocumentosCausaciones").hide();
}

function DocumentosCausacionesIrAGestion() {
    $("#PnlConsultaDocumentosCausaciones").hide();
    $("#PnlGestionDocumentosCausaciones").show();
}
