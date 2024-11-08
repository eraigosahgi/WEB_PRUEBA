var Agregar = false;
var Editar = false;
var Eliminar = false;
var Documento_Pago_Indice = 100;
var Documento_Banco_Pago_Indice = 2000;
var DocumentosPago_Storage = [];
var DocumentosBancoPago_Storage = [];
var guardando_detalle_pago_en_proceso = false;
var guardando_banco_pago_en_proceso = false;
var txt_hgi_Documento_pago_idSeguridad = "";
AlmacenDocumentosPagos = new DevExpress.data.ArrayStore({
    key: "IdSeguridad",
    data: DocumentosPago_Storage
});

var AlmacenDocumentosbancoPagos = new DevExpress.data.ArrayStore({
    key: "IdSeguridad",
    data: DocumentosBancoPago_Storage
});

var
Datos_DocumentosPago_Fecha,
Datos_DocumentosPago_F_Pago,
Datos_DocumentosPago_Banco,
Datos_DocumentosPago_Pago,
Datos_DocumentosPago_Diferencia,
Datos_DocumentosPago_Observaciones;

var detalle_pago_en_blanco = {
    habilitar_documento: true,
    detalles: [{
        "IdSeguridad": "",
        "IntTipoRecibo": "",
        "Tr": "",
        "IntRecibo": "",
        "Doc": "",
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
        "Grupo": "",
        "Cuota": ""
    }]
}
var detalle_banco_en_blanco = {
    habilitar_documento: true,
    banco: [{
        "IdSeguridad": "",
        "IntTipoRecibo": "",
        "IntRecibo": "",
        "IntRegistro": "",
        "FPago": "",
        "Banco": "",
        "DocRef": "",
        "Valor": "",
        "N": ""
    }]
};

var configuracion_recibo_documento_pago = { pagos_tipo_pago: false, pagos_maneja_tercero: false, pagos_maneja_cuenta: false, pagos_maneja_base: false, modo_contable_empresa: "0", modo_contable_usuario: "0" };

app.controller('DocumentosPagoConsultaController', function DocumentosPagoConsultaController($scope, $rootScope, $location, SrvComboTabla, SrvListaGenerica, SrvDocPagos, SrvTerceros, SrvTransacciones, SrvConceptosPago, SrvPlanContable, SrvDocPagos, SrvDocumentosElectronicos) {


    //window.onload = function () {
    //	var pos = window.name || 0;
    //	window.scrollTo(0, pos);
    //}
    //window.onunload = function () {
    //	window.name = self.pageYOffset || (document.documentElement.scrollTop + document.body.scrollTop);
    //}

    $(document).ready(function () {
        if (document.location.hash) $('a[href="' + document.location.hash + '"]').addClass('select');
    });

    var txtDocumento_Lista_Transacciones = "";
    var txtDocumento_Numero_Documento = "";
    var fecha_inicio = new Date().toDateString();
    var fecha_fin = new Date().toDateString();
    var txt_hgi_Filtro_Documento_Pago_Tercero = "";

    var now = new Date().toDateString();

    //Tercero
    CargarListaLookup("/api/Terceros/Obtener?valida_permiso=false", "Filtro_Documento_Pago_Tercero", "Tercero", "StrIdTercero", "StrNombre", 4);
    $("#Filtro_Documento_Pago_Tercero").dxLookup({
        label: "Tercero",
        tabIndex: 4,
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (e) {
            txt_hgi_Filtro_Documento_Pago_Tercero = e.value;
        },
    });

    //SrvListaGenerica.ObtenerFiltro({
    //    Titulo: "Tercero",
    //    Nombre: 'Filtro_Documento_Pago_Tercero',
    //    urlapi: '/api/Terceros/Obtener?valida_permiso=false',
    //    ValidarVacio: true,
    //    index: 4,
    //    LargoCodigo: 4,
    //    LargoTexto: 8,
    //    Campo_Codigo: "StrIdTercero",
    //    Campo_Descripcion: "StrNombre",
    //    Campo_Seguridad: "IdSeguridad",
    //    EsFiltro: true
    //}).then(function (Datos) {
    //    $scope.Filtro_Documento_Pago_Tercero = Datos;
    //});

    // Fecha Inicial
    $("#DocumentoPago_Consulta_FechaInicial").dxDateBox({
        label: "Fecha Inicial",
        value: now,
        width: '100%',
        displayFormat: "yyyy-MM-dd",
        onValueChanged: function (data) {
            fecha_inicio = new Date(data.value).toDateString();
            $("#DocumentoPago_Consulta_FechaFinal").dxDateBox({ min: fecha_inicio });
        }

    });

    $("#DocumentoPago_Consulta_FechaFinal").dxDateBox({
        label: "Fecha Final",
        value: now,
        width: '100%',
        displayFormat: "yyyy-MM-dd",
        onValueChanged: function (data) {
            fecha_fin = new Date(data.value).toDateString();
            $("#DocumentoPago_Consulta_FechaInicial").dxDateBox({ max: fecha_fin });
        }

    });

    //Carga de transacciones
    SrvTransacciones.ObtenerPorTipo(2).then(function (datos) {
        var DocumentosDatosTransacciones = function () {
            return new DevExpress.data.CustomStore({
                loadMode: "raw",
                key: "Codigo",
                load: function () {
                    return JSON.parse(JSON.stringify(datos));
                }
            });
        };



        $("#filtros_DocumentoPago_Transaccion").dxDropDownBox({
            label: "Transacción",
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



                    $("#filtros_DocumentoPago_Transaccion").dxDropDownBox({
                        buttons: [{
                            name: "btnaceptar",
                            location: "before",
                            options: {
                                icon: "check",
                                type: "default",
                                visible: true,
                                onClick: function () {
                                    $("#filtros_DocumentoPago_Transaccion").dxDropDownBox("instance").close();
                                    $("#filtros_DocumentoPago_Transaccion").dxDropDownBox({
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


        $("#DocumentoPago_Consulta_FechaInicial").dxDateBox({ value: new Date().toDateString() });
        $("#DocumentoPago_Consulta_FechaFinal").dxDateBox({ value: new Date().toDateString() });
    });


    $("#filtros_DocumentoPago_NumeroDocumento").dxNumberBox({
        label: "Número Documento",
        onValueChanged: function (data) {
            txtDocumento_Numero_Documento = data.value;
        }
    });

    $scope.ButtonOptionsConsultar = {
        text: 'Consultar',
        type: 'default',
        tabIndex: 5,
        onClick: function (e) {
            ObtenerDocumentos(txtDocumento_Lista_Transacciones, fecha_inicio, fecha_fin, txtDocumento_Numero_Documento, txt_hgi_Filtro_Documento_Pago_Tercero);

            var filtros = {
                transacciones: (txtDocumento_Lista_Transacciones == undefined || txtDocumento_Lista_Transacciones == "") ? "" : txtDocumento_Lista_Transacciones,
                fecha_inicio: new Date(fecha_inicio).toDateString(),
                fecha_fin: new Date(fecha_fin).toDateString(),
                documento: (txtDocumento_Numero_Documento == undefined || txtDocumento_Numero_Documento == "") ? "" : txtDocumento_Numero_Documento,
                tercero: (txt_hgi_Filtro_Documento_Pago_Tercero == undefined || txt_hgi_Filtro_Documento_Pago_Tercero == "") ? "" : txt_hgi_Filtro_Documento_Pago_Tercero
            };
            var filtrojson = JSON.stringify(filtros);
            sessionStorage.setItem("Filtro_Documentos", filtrojson);
        }
    };




    //Obtener lista de documentos
    function ObtenerDocumentos(Transacciones, f_inicio, f_fin, Documento, Tercero) {
        var existe_diferencia = false;

        SrvDocPagos.ObtenerGeneral(Transacciones, f_inicio, f_fin, Documento, Tercero).then(function (Documentos) {
            Eliminar = Documentos.Eliminar;
            Editar = Documentos.Editar;
            Agregar = Documentos.Ingresar;
            Documentos = Documentos.Datos;
            $("#ListagridDocumentosPago").dxDataGrid({
                "export": {
                    enabled: true,
                    fileName: "DocumentosPagos",
                    id: "BtnExportar",
                    allowExportSelectedData: false, texts: { exportAll: "Exportar a Excel" }
                },
                groupPanel: {
                    visible: true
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
                //    pageSize: 10
                //},
                //pager: {
                //    showPageSizeSelector: true,
                //    allowedPageSizes: [10, 15, 20],
                //    showInfo: true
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
                                ObtenerDocumentos(txtDocumento_Lista_Transacciones, fecha_inicio, fecha_fin, txtDocumento_Numero_Documento, txt_hgi_Filtro_Documento_Pago_Tercero);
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
					            $rootScope.LimpiarDocumentoPago();
					            DocumenetosPagoIrAGestion();
					        }
					    }
					})
                },
                onContentReady: function (e) {
                    if (existe_diferencia) {
                        $(".DifenciaPagoDocumentos").attr("class", "ExisteDifenciaPagoDocumentos");
                    } else {
                        $(".DifenciaPagoDocumentos").removeClass("ExisteDifenciaPagoDocumentos");
                    }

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
                        $("#ListagridDocumentosPago").dxDataGrid("instance").refresh();
                    }
                }
				, onCellPrepared: function (options) {
				    var fieldData = options.value,
						fieldHtml = "";
				    try {

				        /*if (options.column.dataField == "IntPago" || options.column.dataField == "IntBanco" || options.column.dataField == "IntDiferencia") {
				            if (fieldData != undefined) {
				                var resultado = FormatoHgi.monto(fieldData, ptro_gen_valor_decimales);
				                options.cellElement.html(resultado);
				            }
				        }*/
				        if (options.column.dataField == "IntDiferencia") {
				            if (fieldData != undefined) {
				                if (fieldData != 0) {
				                    existe_diferencia = true;
				                }
				            }
				        }
				    } catch (err) {
				    }

				},
                columns: [
				{
				    caption: "Gestión",
				    width: "auto",
				    showInColumnChooser: false,
				    cellTemplate: function (container, options) {

				        try {
				            Editar = (Editar == true || Editar == "visibility") ? "visibility" : "hidden";
				        } catch (e) { }


				        try {
				            Eliminar = (Eliminar == true || Eliminar == "visibility") ? "visibility" : "hidden";
				        } catch (e) { }


				        $("<div style='display: flex; justify-content: space-around; flex-wrap: nowrap;'>")
                        .append(
                            $("<a style='scale: 1.2; text-decoration: none; display:inline-block' title='Ver' class='dx-link dx-link-edit dx-icon-info dx-ver-gestion'></a>&nbsp;&nbsp; ").dxButton({
                                elementAttr: { title: "Ver" },
                                onClick: function () {
                                    $rootScope.ConsultarDocumentoPago(options.data.IntRecibo, options.data.StrTransaccion);
                                    DocumenetosPagoIrAGestion();
                                }
                            }).removeClass("dx-button dx-button-normal dx-widget")
                        )
						//.append(
						//	$("<a style=' display: inline-block;  margin-right:10px; visibility:" + Editar + " '  title='Editar' class='dx-link dx-link-edit dx-icon-edit' ></a>&nbsp;&nbsp; ").dxButton({
						//		elementAttr: { title: "Editar" },
						//		onClick: function () {
						//		    $rootScope.ConsultarDocumentoPago(options.data.IntRecibo, options.data.StrTransaccion);
						//		    DocumenetosPagoIrAGestion();
						//		}
						//	}).removeClass("dx-button dx-button-normal dx-widget")
						//)
						//.append(
						//		$("<a style=' display: inline-block; visibility:" + Eliminar + "' class='dx-link dx-link-delete dx-icon-trash'></a>&nbsp;&nbsp;").dxButton({
						//		    elementAttr: { title: "Eliminar" },
						//		    onClick: function () {
						//		        LoadSwalConfirm('error', 'Proceso', '¿Desea eliminar el registro ?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.EliminarDocumentoPago, options.data.IdSeguridad);
						//		    }
						//		}).removeClass("dx-button dx-button-normal dx-widget")
						//).removeClass("dx-button dx-button-normal dx-widget")

							.append($(""))
							.appendTo(container);
				    }
				}, {
				    caption: "Transacción",
				    dataField: "IntTransaccion",
				    dataType: "string",
				}, {
				    caption: "Recibo",
				    dataField: "IntRecibo",
				    dataType: "string",
				},
				//{
				//	caption: "Doc. Ref",
				//	dataField: "IntDocRef",
				//	dataType: "string",
				//	visible: false
				//}
				//,
				{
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
				//{
				//    caption: "Pago",
				//    dataField: "IntPago",

				//},
				//{
				//    caption: "Banco",
				//    dataField: "IntBanco",

				//},
				//{
				//    caption: "Diferencia",
				//    dataField: "IntDiferencia",
				//    //cellTemplate: function (container, options) {

				//    //	if (options.value != 0) {
				//    //		options.value = FormatoHgi.monto(options.value, ptro_gen_valor_decimales);
				//    //		$("<div style='font-weight: 700; color: red;  padding:2px;'>")
				//    //		//$("<div style='background-color: red; color: white;  padding:2px;'>")
				//    //		.append(options.value)
				//    //		.appendTo(container);
				//    //	} else {
				//    //		options.value = FormatoHgi.monto(options.value, ptro_gen_valor_decimales);
				//    //		$("<div>")
				//    //		.append(options.value)
				//    //		.appendTo(container);
				//    //	}



				//    //},
				//}

                ]

                //Totales
                //, summary: {
                //    totalItems: [
                //	{
                //	    column: "IntPago",
                //	    summaryType: "sum",
                //	    displayFormat: "{0}",
                //	    customizeText: function (data) {
                //	        return FormatoHgi.monto(data.value, ptro_gen_valor_decimales);
                //	    }
                //	},
                //	{
                //	    column: "IntBanco",
                //	    summaryType: "sum",
                //	    displayFormat: "{0}",
                //	    customizeText: function (data) {
                //	        return FormatoHgi.monto(data.value, ptro_gen_valor_decimales);
                //	    }
                //	},
                //	{
                //	    name: "diferencia",
                //	    column: "IntDiferencia",
                //	    summaryType: "sum",
                //	    displayFormat: "$ {0}",
                //	    cssClass: "DifenciaPagoDocumentos",
                //	    customizeText: function (data) {
                //	        return FormatoHgi.monto(data.value, ptro_gen_valor_decimales);
                //	    }
                //	},
                //    ]
                //}

            });




        });
    }

    $scope.ButtonOptionsPagoLimpiarFiltro = {
        icon: "clearformat",
        tabIndex: 6,
        onClick: function (e) {
            $("#filtros_DocumentoPago_Transaccion").dxDropDownBox({ value: "" });
            $("#Filtro_Documento_Pago_Tercero").dxLookup({ value: "" });
            txtDocumento_Lista_Transacciones = "";
            $("#filtros_DocumentoPago_NumeroDocumento").dxNumberBox({ value: "" });
            $("#DocumentoPago_Consulta_FechaInicial").dxDateBox({ value: new Date().toDateString() });
            $("#DocumentoPago_Consulta_FechaFinal").dxDateBox({ value: new Date().toDateString() });

        },
        onInitialized: function (e) {
            setTimeout(function () {
                $('div[data-dx-button="ButtonOptionsPagoLimpiarFiltro"]').prop('title', 'Limpiar Filtros');
            }, 1000);
        }
    };

    //Eliminar Documento
    $rootScope.EliminarDocumentoPago = function (IdSeguridad) {
        SrvDocPagos.Eliminar(IdSeguridad).then(function (data) {
            $("#lbldocumento_existencia").text("");
            try {
                if (data != "" && data != undefined) {
                    LoadSwalBasic('error', 'Proceso', data, 'btn btn-danger', 'Aceptar');
                }
            } catch (e) {
                //Se coloca esta validación ya que no siempre llega esta propiedad
            }
            ObtenerDocumentos(txtDocumento_Lista_Transacciones, fecha_inicio, fecha_fin, txtDocumento_Numero_Documento, txt_hgi_Filtro_Documento_Pago_Tercero);
        });
    }
    txt_hgi_Filtro_Documento_Pago_Tercero = "*";
    //Consulta Inicial de pagos
    ObtenerDocumentos(txtDocumento_Lista_Transacciones, fecha_inicio, fecha_fin, txtDocumento_Numero_Documento, txt_hgi_Filtro_Documento_Pago_Tercero);
});
app.controller('DocumentosPagoController', function DocumentosPagoController($scope, $rootScope, $location, SrvComboTabla, SrvListaGenerica, SrvDocPagos, SrvTerceros, SrvTransacciones, SrvConceptosPago, SrvPlanContable, SrvDocPagos, SrvDatosFijos, SrvFormasPago, SrvBancos, SrvDocumentos) {

    var Valores_Defecto = JSON.parse(sessionStorage.getItem("Valores_Defecto"));

    var now = new Date().toDateString();

    var txt_hgi_DocumentosPago_Tercero = "";
    var txt_hgi_DocumentosPago_Transaccion = "";

    $('#lbltituloPagina').text("Documentos de Pago");
    $('#lblRutaPagina').text("DocumentosPago");

    var ValidarGestionDocumentosPago = "ValidarGestionDocumentosPago";
    $("#summary_Documentos_Pago").dxValidationSummary({
        validationGroup: ValidarGestionDocumentosPago
    });

    var ValidarGestionDocumentoDetallePagos = "ValidarGestionDocumentoDetallePagos";

    $("#summary_condocumento_detalle").dxValidationSummary({
        validationGroup: ValidarGestionDocumentoDetallePagos,
    });

    // Transacción
    CargarListaLookup("/api/Transacciones/ConsultarPagosNew", "TxtDocumentosPago_Transaccion", "Transacciones", "IntIdTransaccion", "StrDescripcion", 20000);
    $("#TxtDocumentosPago_Transaccion").dxLookup({
        label: "Transacción",
        tabIndex: 20000,
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (e) {
            txt_hgi_DocumentosPago_Transaccion = e.value;

            // Validar campo vacío
            if (txt_hgi_DocumentosPago_Transaccion == "" || txt_hgi_DocumentosPago_Transaccion == null) {
                $("#TxtDocumentosPago_Transaccion").dxLookup({}).dxValidator({
                    validationGroup: ValidarGestionDocumentosPago,
                    validationRules: [
                    {
                        type: 'required',
                        message: 'El campo Transacción es requerido'
                    }]
                });
            }

            $scope.TeclaEnterDocumentoPagosTransaccionesCtrl();
        },
    }).dxValidator({
        validationGroup: ValidarGestionDocumentosPago,
        validationRules: [
        {
            type: 'required',
            message: 'El campo Transacción es requerido'
        }]
    });

    //SrvListaGenerica.ObtenerFiltro({
    //    Titulo: "Transacción",
    //    Nombre: 'DocumentosPago_Transaccion',
    //    urlapi: '/api/Transacciones/ConsultarPagosNew',
    //    ValidarVacio: true,
    //    index: 20000,
    //    LargoCodigo: 3,
    //    LargoTexto: 9,
    //    Campo_Codigo: "IntIdTransaccion",
    //    Campo_Descripcion: "StrDescripcion",
    //    Grupo_Validacion: ValidarGestionDocumentosPago,
    //    Nombre_Function: "TeclaEnterDocumentoPagosTransacciones();",
    //}).then(function (Datos) {
    //    $scope.TxtDocumentosPago_Transaccion = Datos;
    //    setTimeout(function () {
    //        $("#txt_filtro_DocumentosPago_Transaccion").focus();
    //    }, 500)
    //});


    // Documento
    $("#TxtDocumentosPago_Documento").dxNumberBox({
        label: "Documento",
        tabIndex: 0,
        name: "Documento",
        inputAttr: {
            id: "TxtDocumentosPago_Documento_Cursor"
        },
        onKeyDown: function (data) {
            if (data.event.key == "Enter") {
                $rootScope.ConsultarDocumentoPago($("#TxtDocumentosPago_Documento_Cursor").val(), txt_hgi_DocumentosPago_Transaccion);
            }
        }
    });

    // Tercero
    CargarListaLookup("/api/Terceros/Obtener?valida_permiso=false", "TxtDocumentosPago_Tercero", "Tercero", "StrIdTercero", "StrNombre", 20001);
    $("#TxtDocumentosPago_Tercero").dxLookup({
        label: "Tercero",
        tabIndex: 20001,
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (e) {
            txt_hgi_DocumentosPago_Tercero = e.value;

            transaccion = txt_hgi_DocumentosPago_Transaccion;
            documento = $("#TxtDocumentosPago_Documento_Cursor").val();

            // Validar campo vacío
            if (txt_hgi_DocumentosPago_Tercero == '' || txt_hgi_DocumentosPago_Tercero == null) {
                $("#TxtDocumentosPago_Tercero").dxLookup({}).dxValidator({
                    validationGroup: ValidarGestionDocumentosPago,
                    validationRules: [
                    {
                        type: 'required',
                        message: 'El campo Tercero es requerido'
                    }]
                });
            }

            if (txt_hgi_Documento_pago_idSeguridad != "" && txt_hgi_Documento_pago_idSeguridad != undefined && (transaccion != undefined || transaccion != "")) {

                if (documento == "") {
                    if (e.previousValue != null && e.previousValue != "") {
                        $("#gridCartera").dxDataGrid({ dataSource: "" });
                        DevExpress.ui.notify("Debe ingresar el numero del documento o guardarlo", 'error', 3000);
                    }
                } else {
                    if (e.value != null || e.value != '') {
                        setTimeout(function () {
                            GuardarEncabezadoPago(false);
                        }, 500);
                    }
                }




            }
        },
    }).dxValidator({
        validationGroup: ValidarGestionDocumentosPago,
        validationRules: [
        {
            type: 'required',
            message: 'El campo Tercero es requerido'
        }]
    });

    //SrvListaGenerica.ObtenerFiltro({
    //    Titulo: "Tercero",
    //    Nombre: 'DocumentosPago_Tercero',
    //    urlapi: '/api/Terceros/Obtener?valida_permiso=false',
    //    //urlapi2: '/api/Terceros/Consultar?valida_permiso=false',
    //    //urlapi3: '/api/Terceros/ConsultarPorCodigo?codigo_identificacion=',
    //    ValidarVacio: true,
    //    index: 20001,
    //    LargoCodigo: 5,
    //    LargoTexto: 7,
    //    Campo_Codigo: "StrIdTercero",
    //    Campo_Descripcion: "StrNombre",
    //    Grupo_Validacion: ValidarGestionDocumentosPago
    //}).then(function (Datos) {
    //    $scope.TxtDocumentosPago_Tercero = Datos;
    //});

    // Fecha
    $("#TxtDocumentosPago_Fecha").dxDateBox({
        label: "Fecha",
        tabIndex: 20002,
        type: "date",
        displayFormat: "yyyy-MM-dd",
        value: new Date(now).toDateString()
    });

    // Fecha de pago
    $("#TxtDocumentosPago_F_Pago").dxDateBox({
        label: "Fecha de pago",
        tabIndex: 20003,
        type: "date",
        displayFormat: "yyyy-MM-dd",
        value: new Date(now).toDateString()
    });

    // Botón Grabar
    $("#BtnGrabarDocumentosPago").dxButton({
        icon: "save",
        text: "Grabar",
        type: "success",
        tabIndex: 20004,
        disabled: true,
        validationGroup: ValidarGestionDocumentosPago,
        onClick: function (e) {

            // Validar campo vacío
            if (txt_hgi_DocumentosPago_Transaccion == "" || txt_hgi_DocumentosPago_Transaccion == null) {
                $("#TxtDocumentosPago_Transaccion").dxLookup({}).dxValidator({
                    validationGroup: ValidarGestionDocumentosPago,
                    validationRules: [
                    {
                        type: 'required',
                        message: 'El campo Transacción es requerido'
                    }]
                });
            }

            // Validar campo vacío
            if (txt_hgi_DocumentosPago_Tercero == '' || txt_hgi_DocumentosPago_Tercero == null) {
                $("#TxtDocumentosPago_Tercero").dxLookup({}).dxValidator({
                    validationGroup: ValidarGestionDocumentosPago,
                    validationRules: [
                    {
                        type: 'required',
                        message: 'El campo Tercero es requerido'
                    }]
                });
            }

            var result = e.validationGroup.validate();
            if (result.isValid) {
                GuardarEncabezadoPago();
            } else {
                abrirModal("modal_Documento_validacion");
            }
        },
    });


    $("#BtnCerrarDocumentosPago").dxButton({
        tabIndex: 14,
        icon: "undo",
        text: "Atras",
        type: "default",
        onClick: function (e) {
            DocumenetosPagoIrAConsulta();
        }
    });

    $("#BtnNuevoDocumentosPago").dxButton({
        icon: "add",
        text: "Nuevo",
        //type: "default",
        onClick: function (e) {
            //window.location.assign("../Masters/Master.html#!/DocumentosPago");
            $rootScope.LimpiarDocumentoPago();
            DocumenetosPagoIrAGestion();
        }
    });

    $("#BtnAnularDocumentosPago").dxButton({
        tabIndex: 14,
        icon: "close",
        text: "Eliminar",
        type: "danger",
        disabled: true,
        onClick: function (e) {
            $rootScope.EliminarDocumentoPago(txt_hgi_Documento_pago_idSeguridad);
            $rootScope.LimpiarDocumentoPago();
        }
    });

    $("#BtnImprimirDocumentosPago").dxButton({
        tabIndex: 14,
        icon: "print",
        text: "Imprimir",
        type: "default",
        disabled: true,
        onClick: function (e) {
            if (configuracion_recibo_documento_pago.tipo_documento > 0) {
                if (url_pdf != "" && url_pdf != undefined && url_pdf != null) {
                    window.open(url_pdf);
                } else {
                    SrvDocumentosElectronicos.ObtenerDocumento(txt_hgi_Documento_pago_idSeguridad, txt_hgi_DocumentosPago_Transaccion).then(function (data) {
                        if (data.Ruta_Plataforma != "No se encontró una configuración para el ambiente y la versión solicitados.") {
                            window.open(data.Ruta_Plataforma + "/Views/ReportDesigner/ReportViewer.aspx?Documento=" + data.Documento + "&Configuracion=" + data.Configuracion);
                        } else {
                            LoadSwalBasic('error', 'Proceso', "Debe configurar un ambiente en la transacción", 'btn btn-danger', 'Aceptar');
                        }
                    });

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
                            id_seguridad: txt_hgi_Documento_pago_idSeguridad,
                            tipo_documento: configuracion_recibo_documento_pago.tipo_transaccion,
                            codigo_transaccion: txt_hgi_DocumentosPago_Transaccion,
                            numero_documento: $("#TxtDocumentosPago_Documento").dxNumberBox("instance").option().value
                        });
                    }
                });
            }
        }
    })

    SrvComboTabla.ObtenerFiltro({
        Titulo: "Tercero",
        Nombre: 'TxtDocumentosPago_Terceros',
        urlapi: '/api/Terceros/Consultar?valida_permiso=false',
        ValidarVacio: true,
        index: 8,
        LargoCodigo: 12,
        LargoTexto: 0,
        Ocultar_Lista: true,
    }
	).then(function (Datos) {
	    $scope.TxtDocumentosPago_Terceros = Datos;
	});

    $("#TxtDocumentosPago_Banco").dxNumberBox({
        label: "Banco",
        tabIndex: 11,
        readOnly: true,
        name: "Banco",
        format: "#,##0.00",
        inputAttr: {
            style: "text-align:right;",
        },
        onValueChanged: function (data) {
            Datos_DocumentosPago_Banco = data.value;
        }
    });

    $("#TxtDocumentosPago_Pago").dxNumberBox({
        label: "Pago",
        tabIndex: 9,
        readOnly: true,
        name: "Pago",
        format: "#,##0.00",
        inputAttr: {
            style: "text-align:right;",
        },
        onValueChanged: function (data) {
            Datos_DocumentosPago_Pago = data.value;
        }
    });

    $("#TxtDocumentosPago_Diferencia").dxNumberBox({
        label: "Diferencia",
        readOnly: true,
        tabIndex: 10000,
        name: "Diferencia",
        format: "#,##0.00",
        inputAttr: {
            style: "text-align:right;",
        },
        inputAttr: {
            style: "background-color: white; color:black; text-align:right;"
        },
    });

    $("#TxtDocumentosPago_Observaciones").dxTextArea({
        label: "Observaciones",
        tabIndex: 12,
        name: "DocumentosPago_Observaciones",
        onValueChanged: function (data) {
            Datos_DocumentosPago_Observaciones = data.value;
        }
    });



    //Cargar Grid Cartera

    $("#gridCartera").dxDataGrid({
        dataSource: {
            store: DocumentosPago_Storage,
            reshapeOnPush: true
        },
        paging: {
            enabled: false
        },
        onCellPrepared: function (options) {
            var fieldData = options.value,
                fieldHtml = "";
            try {

                if (options.column.dataField == "Valor") {
                    if (fieldData != undefined) {
                        var resultado = FormatoHgi.monto(fieldData, ptro_gen_valor_decimales);
                        options.cellElement.html(resultado);
                    }
                }
            } catch (err) { }

        },
        rowAlternationEnabled: true,
        showRowLines: true,
        showColumnLines: true,
        showBorders: true,
        //rowDragging: {
        //	data: index,
        //	//group: "tasksGroup",
        //	onAdd: onAdd
        //},
        columns: [
         {
             caption: "Seleccionar",
             //cssClass: "col-md-1 col-xs-2",
             width: 'auto',
             alignment: 'center',
             cellTemplate: function (container, options) {
                 $('<div id="chkCartera_' + options.rowIndex + '"></div>').dxCheckBox({
                     name: "chkCartera_" + options.rowIndex,
                     onValueChanged: function (data) {
                         validarSeleccion();
                     }
                 })
                 .appendTo(container);
             },
         },
        {
            dataField: "Tr",
            caption: "Transacción",

        },
        {
            caption: "Des",
            dataField: "Des",
        },
        {
            caption: "Doc",
            dataField: "Doc",
        },
        {
            caption: "Cuota",
            dataField: "Cuota",
            visible: false
        },
        //{
        //	caption: "Grupo",
        //	dataField: "Grupo",
        //},
        //{
        //	dataField: "Tc",
        //	caption: "Tc",

        //}, {
        //	caption: "Inmueble",
        //	dataField: "Inmueble",

        //}, {
        //	caption: "Fecha",
        //	dataField: "Fecha",

        //}, 
        {
            caption: "DocRef",
            dataField: "DocRef",

        },
        //{
        //	caption: "Referencia",
        //	dataField: "Referencia",
        //},
        {
            caption: "Fecha",
            dataField: "Fecha",
            dataType: "date",
            format: "yyyy-MM-dd",
        }, {
            caption: "Edad",
            dataField: "Edad",
        }, {
            caption: "Valor",
            dataField: "Valor",
        },
        {
            ///Opción de Cartera			
            caption: "Descargar",
            width: "120px",
            alignment: "center",
            cellTemplate: function (container, options) {
                $("<div>")
                    .append(
                            $('<a style="margin-top:10px;" title="Descargar Documento" class="dx-link dx-link-download dx-icon-download"></a>;').dxButton({
                                onClick: function () {
                                    lista_pago_descarga = [];
                                    AgregarPagosADescargar(options.data);

                                    GuardarListaDetalles();
                                }
                            }).removeClass("dx-button dx-button-normal dx-widget")
                    ).append($(""))
                    .appendTo(container);
            }
        },

        ],
        summary: {
            groupItems: [
            {
                column: "Valor",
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
                    $('#Total').text("Total: " + 0);
                }
                if (options.summaryProcess === "calculate") {
                    options.totalValue = options.totalValue + options.value.Valor;
                    $('#Total').text("Total: $" + FormatoHgi.monto(options.totalValue).replace("$-", "-$"));
                }
            }
        }
        }
    });


    function GuardarListaDetalles() {
        SrvDocPagos.GuardarLista(lista_pago_descarga).then(function (d) {

            LlenarEncabezado_DocumentoPago(d);
            LlenarCartera_Documento(d.cartera, false);
        });
    }

    $("#Btn_Descargar_Multiples_Documentos").dxButton({
        icon: "download",
        text: "Descargar",
        type: "default",
        visible: false,
        tabIndex: 20004,
        onClick: function (e) {
            validarSeleccion();
            if (lista_pago_descarga.length) {
                GuardarListaDetalles();
            }
            //Ocultamos Boton de descargar
            $("#Btn_Descargar_Multiples_Documentos").dxButton({ visible: false });
            //Mostramos la columna de descarga			
            $("#gridCartera").dxDataGrid("columnOption", "Descargar", "visible", true);
        },
    });

    var lista_pago_descarga = [];
    function AgregarPagosADescargar(data) {
        detalle_pago_descarga = {
            "IntTipoRecibo": txt_hgi_DocumentosPago_Transaccion,
            "IntRecibo": $('#TxtDocumentosPago_Documento').dxNumberBox("instance").option().value,
            "IntTransaccion": data.Tr,
            "IntDocumento": data.Doc,
            "IntPago": data.Valor,
            "IntCuota": data.Cuota,
            "StrTercero": txt_hgi_DocumentosPago_Tercero,
            "StrGrupo": data.Grupo,
            "IntDocRef": data.DocRef
        }
        lista_pago_descarga.push(detalle_pago_descarga);
    }


    function validarSeleccion() {
        //var data = $("#gridCartera").dxDataGrid("instance").option().dataSource;
        var gridInstance = $("#gridCartera").dxDataGrid("instance");
        var data = gridInstance.getVisibleRows();
        var total_documentos_seleccionados = 0;
        lista_pago_descarga = [];
        for (var i = 0; i < data.length; i++) {

            var valor = $("#chkCartera_" + i).dxCheckBox("instance").option().value;
            if (valor) {
                AgregarPagosADescargar(data[i].data);
                total_documentos_seleccionados += 1;
            }
        }

        if (total_documentos_seleccionados > 0) {
            $("#Btn_Descargar_Multiples_Documentos").dxButton({ visible: true });
            //$("#gridCartera").dxDataGrid("instance").columnOption("Descargar", "visible", false);
        } else {
            $("#Btn_Descargar_Multiples_Documentos").dxButton({ visible: false });
            //$("#gridCartera").dxDataGrid("instance").columnOption("Descargar", "visible", true);
        }
    }

    //Consulta de Documento
    $rootScope.ConsultarDocumentoPago = function (documento, transaccion) {

        // Limpiar documento pago
        $rootScope.LimpiarDocumentoPago();

        txt_hgi_DocumentosPago_Transaccion = transaccion;
        $scope.TeclaEnterDocumentoPagosTransaccionesCtrl();

        if (transaccion == undefined || transaccion == "") {
            DevExpress.ui.notify("Debe seleccionar la transacción", 'error', 3000);
            return false;
        }
        if (documento == "") {
            DevExpress.ui.notify("Debe ingresar el numero del documento", 'error', 3000);
            return false;
        }
        SrvDocPagos.ObtenerPorDocumento(transaccion, documento).then(function (data) {
            LlenarEncabezado_DocumentoPago(data);
            $("#TxtDocumentosPago_Documento_Cursor").focus();
        });
    }

    function LlenarEncabezado_DocumentoPago(doc) {

        //$rootScope.LimpiarDocumentoPago();
        Documento_Pago_Indice = 100;
        Documento_Banco_Pago_Indice = 2000;
        consecutivoBancoPago = 0;
        consecutivoPago = 0;
        txt_hgi_Documento_pago_idSeguridad = doc.IdSeguridad;
        $("#TxtDocumentosPago_Transaccion").dxLookup({ value: doc.IntTipoRecibo });
        $("#TxtDocumentosPago_Tercero").dxLookup({ value: doc.StrTercero, disabled: !doc.habilitar_documento })
        $("#TxtDocumentosPago_Fecha").dxDateBox({ value: doc.DatFecha, disabled: !doc.habilitar_documento });
        $("#TxtDocumentosPago_F_Pago").dxDateBox({ value: doc.DatFechaPago, disabled: !doc.habilitar_documento });
        $("#TxtDocumentosPago_Documento").dxNumberBox({ value: doc.IntRecibo });
        $("#TxtDocumentosPago_Diferencia").dxNumberBox({ value: doc.IntDiferencia });
        $("#TxtDocumentosPago_Pago").dxNumberBox({ value: doc.IntPago });
        $('#TotalDetalle').text("Total: $" + FormatoHgi.monto(doc.IntPago).replace("$-", "-$"));
        $("#TxtDocumentosPago_Observaciones").dxTextArea({ value: doc.StrObservaciones, disabled: !doc.habilitar_documento });
        $("#TxtDocumentosPago_Banco").dxNumberBox({ value: doc.IntBanco });
        $('#TotalBanco').text("Total: $" + FormatoHgi.monto(doc.IntBanco).replace("$-", "-$"));

        $("#BtnAnularDocumentosPago").dxButton({ disabled: !doc.habilitar_documento });
        $("#BtnGrabarDocumentosPago").dxButton({ disabled: !doc.habilitar_documento });
        $("#BtnImprimirDocumentosPago").dxButton({ disabled: false });


        LlenarCartera_Documento(doc.cartera, !doc.habilitar_documento);
        LlenarDetalle_Documento(doc);
        LlenarBanco_Documento(doc);

        if (doc.IntDiferencia != 0) {
            $("#TxtDocumentosPago_Diferencia").dxNumberBox({
                readOnly: true,
                inputAttr: {
                    style: "background-color: white; color:red; text-align:right; border: 1px solid red"
                }
            });
        } else {
            $("#TxtDocumentosPago_Diferencia").dxNumberBox({
                readOnly: true,
                inputAttr: {
                    style: "background-color: white; color:black; text-align:right; border: none"
                }
            });

        }
    }

    function LlenarCartera_Documento(cartera, bloquea) {
        $("#gridCartera").dxDataGrid({ dataSource: cartera, disabled: bloquea });
    }

    function LlenarDetalle_Documento(det) {
        //$("#gridDocumentos_DetallePago").dxDataGrid({ dataSource: det });
        ConsultarDocumentosDetallePago(det);
    }

    function LlenarBanco_Documento(documento) {
        ConsultarDocumentosBancoPago(documento);
    }

    // Función para limpiar datos del documento de pago
    $rootScope.LimpiarDocumentoPago = function () {
        txt_hgi_Documento_pago_idSeguridad = "";
        $("#TxtDocumentosPago_Transaccion").dxLookup({ value: "" }).dxValidator({ validationRules: [] });
        $("#TxtDocumentosPago_Tercero").dxLookup({ value: "", disabled: false }).dxValidator({ validationRules: [] });
        $("#TxtDocumentosPago_Fecha").dxDateBox({ value: now });
        $("#TxtDocumentosPago_F_Pago").dxDateBox({ value: now });
        $("#TxtDocumentosPago_Documento").dxNumberBox({ value: "" });

        $("#BtnAnularDocumentosPago").dxButton({ disabled: true });
        $("#BtnGrabarDocumentosPago").dxButton({ disabled: false });
        $("#BtnImprimirDocumentosPago").dxButton({ disabled: true });

        $("#TxtDocumentosPago_Diferencia").dxNumberBox({
            readOnly: true,
            inputAttr: {
                style: "background-color: white; color:black; text-align:right;"
            },
            value: 0
        });

        $("#TxtDocumentosPago_Pago").dxNumberBox({ value: 0 });
        $("#TxtDocumentosPago_Observaciones").dxTextArea({ value: "" });
        $("#TxtDocumentosPago_Banco").dxNumberBox({ value: 0 });
        $("#gridCartera").dxDataGrid({ dataSource: "" });
        $("#gridDocumentos_DetallePago").dxDataGrid({ dataSource: "" });
        $("#gridMovimiento_Bancario").dxDataGrid({ dataSource: "" });

        // Último documento
        $("#lbl_documento_pago_ultimo_documento").text("");
        consecutivo_transaccion = "";

        // Totales
        $('#Total').text("Total: $" + 0);
        $('#TotalDetalle').text("Total: $" + 0);
        $('#TotalBanco').text("Total: $" + 0);
    }

    //Guarda Encabezado del documento
    GuardarEncabezadoPago = function (alerta) {

        if (alerta == null) {
            alerta = true
        }

        /*if (documento_maneja_consecutivo == false) {
			txt_hgi_Documento = $("#txtDocumento").val();
		}*/

        var ObjDocumento = ({
            IdSeguridad: txt_hgi_Documento_pago_idSeguridad,
            IntTipoRecibo: txt_hgi_DocumentosPago_Transaccion,
            StrTercero: txt_hgi_DocumentosPago_Tercero,
            IntRecibo: $("#TxtDocumentosPago_Documento").dxNumberBox("instance").option().value,
            DatFecha: $("#TxtDocumentosPago_Fecha").dxDateBox("instance").option().value,
            DatFechaPago: $("#TxtDocumentosPago_F_Pago").dxDateBox("instance").option().value,
            StrObservaciones: $("#TxtDocumentosPago_Observaciones").dxTextArea("instance").option().value
        });

        if (txt_hgi_Documento_pago_idSeguridad == "" || txt_hgi_Documento_pago_idSeguridad == undefined) {
            SrvDocPagos.Guardar(ObjDocumento).then(function (data) {
                if (alerta) {
                    DevExpress.ui.notify("Documento guardado con exito", 'success', 3000);
                }
                LlenarEncabezado_DocumentoPago(data);
                //$("#txtDocumento").val(data.IntDocumento);
                //txt_hgi_Documento = data.IntDocumento;
                txt_hgi_Documento_pago_idSeguridad = data.IdSeguridad;
                //ConsultarDetalleProductos(data);
                setTimeout(function () {
                    $('input[accesskey="codigo_Tr"]:last').focus();
                }, 500);
            });
        } else {
            //if (txt_hgi_Documento == "" || txt_hgi_Documento == undefined) {
            //	DevExpress.ui.notify("Documento invalido", 'error', 6000);
            //} else {
            SrvDocPagos.Editar(ObjDocumento).then(function (data) {
                if (alerta) {
                    DevExpress.ui.notify("Documento actualizado con exito", 'success', 3000);
                }
                LlenarEncabezado_DocumentoPago(data);
                //$("#txtDocumento").val(data.IntDocumento);
                //txt_hgi_Documento = data.IntDocumento;
                txt_hgi_Documento_pago_idSeguridad = data.IdSeguridad;
                //ConsultarDetalleProductos(data);
                setTimeout(function () {
                    $('input[accesskey="codigo_Tr"]:last').focus();
                }, 500);
            });
            //}
        }
    }

    var consecutivo_transaccion = "";

    $scope.TeclaEnterDocumentoPagosTransaccionesCtrl = function () {

        Valores_Defecto = JSON.parse(sessionStorage.getItem("Valores_Defecto"));

        if (txt_hgi_DocumentosPago_Transaccion != "" && txt_hgi_DocumentosPago_Transaccion != null && txt_hgi_DocumentosPago_Transaccion != undefined) {
            $("#lbl_documento_pago_ultimo_documento").text('0');
            SrvTransacciones.ConsultarConfiguracion(txt_hgi_DocumentosPago_Transaccion).then(function (datos) {
                $("#lbl_documento_pago_ultimo_documento").text(datos.ultimo_consecutivo);
                consecutivo_transaccion = datos.ultimo_consecutivo;
                configuracion_recibo_documento_pago = datos;

                if (datos.pagos_tipo_pago) {
                    switch (Valores_Defecto.IntCalculaCartera) {
                        case 1:
                            $("#gridCartera").dxDataGrid("instance").columnOption("Cuota", "visible", true);
                            break;

                        default:
                            $("#gridCartera").dxDataGrid("instance").columnOption("Cuota", "visible", false);
                            break;
                    }
                } else {
                    switch (Valores_Defecto.IntFormaCarteraCXP) {
                        case 1:
                            $("#gridCartera").dxDataGrid("instance").columnOption("Cuota", "visible", true);
                            break;

                        default:
                            $("#gridCartera").dxDataGrid("instance").columnOption("Cuota", "visible", false);
                            break;
                    }

                }
            });
        }
        else {
            $rootScope.LimpiarDocumentoPago()
        }
    }

    $scope.TeclaEnterDocumentoDocumentoConceptoCtrl = function (index, valor) {
        //SrvConceptosPago.ObtenerPorCodigo(valor).then(function (data) {
        //	window["Set_DocumentosPago_Detalle_Cuenta_" + index](data.Cuenta);
        //	window["Set_DocumentosPago_Detalle_CuentaEQ_" + index](data.CuentaEquivalente);

        //});
    }

    $scope.TeclaEnterDocumentoPagoDocumentoTerceroCtrl = function (index, valor) {
        //$('#txt_filtro_DocumentosPago_Detalle_Tercero_' + index).change();
        //console.log("Tecla Enter Tercero");
        CambioTercero(index, valor);
    }

    $scope.TeclaEnterDocumentoPagoFormaDePagoBancoCtrl = function (index, valor) {
        var naturaleza = (configuracion_recibo_documento_pago.pagos_tipo_pago) ? "1" : "2";
        window["Set_DocumentosPago_Banco_Naturaleza_" + index](naturaleza);
    }

    $scope.TeclaEnterDocumentoTransaccionMovimientoCtrl = function (index, valor) {
        //window["Set_DocumentosPago_Detalle_Concepto_" + index](configuracion_recibo_documento_pago.concepto_pago);

        //var naturaleza = (configuracion_recibo_documento_pago.pagos_tipo_pago) ? "1" : "2";
        //window["Set_DocumentosPago_Detalle_Naturaleza_" + index](naturaleza);

        //$('#txtdocumento_detalle_pago_' + index).dxNumberBox({ value: 0 });
        //setTimeout(function () {
        //    $("#txtdocumento_detalle_pago_cursor_" + index).focus();
        //}, 1000);
    }

    $scope.AsignarUltimoDocumento = function () {
        $("#TxtDocumentosPago_Documento").dxNumberBox({ value: consecutivo_transaccion });
        $("#TxtDocumentosPago_Documento_Cursor").focus();
    }

    function ConsultarDocumentosDetallePago(data) {

        Valores_Defecto = JSON.parse(sessionStorage.getItem("Valores_Defecto"));

        if (data == undefined || data == "") {
            documento_detalle_pago = detalle_pago_en_blanco.detalles;
        } else {
            documento_detalle_pago = data.detalles;
        }
        AlmacenDocumentosPagos = new DevExpress.data.ArrayStore({
            key: "IdSeguridad",
            data: documento_detalle_pago
        });

        consecutivoPago = 0;
        $("#gridDocumentos_DetallePago").dxDataGrid({
            paging: { enabled: false },
            dataSource: {
                store: AlmacenDocumentosPagos,
                reshapeOnPush: true
            },
            disabled: !data.habilitar_documento,
            //columnFixing: {
            //    enabled: true
            //},
            //focusedRowEnabled: true,
            //columnAutoWidth: true,
            rowAlternationEnabled: true,
            showRowLines: true,
            showColumnLines: true,
            showBorders: true,
            //scrolling: {
            //	mode: "virtual"
            //},
            onFocusedCellChanging: function (e) {

                var registro_anterior = e.prevRowIndex + 1;
                var registro_actual = e.newRowIndex + 1;
                if (registro_anterior != registro_actual) {


                    actualizar_descripcion_campos_encabezado(registro_actual);
                    if (registro_anterior > 0) {

                        try {
                            var datos = $("#txtdocumento_detalle_pago_Boton_" + registro_anterior);
                            if (datos[0].accessKey == "si") {

                                if (e.rows[e.prevRowIndex].data.Doc > 0) {
                                    ActualizarDocumentoDetallePago(e.rows[e.prevRowIndex].data, registro_anterior);
                                }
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
                $('#gridDocumentos_DetallePago tr td').keydown(function (data) {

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
			            // Obtener consecutivo
			            consecutivoPago = (options.row.loadIndex + 1);

			            // Mostrar consecutivo
			            $('<span>' + (consecutivoPago) + '</span>').appendTo(container);
			        },
			    },
			    // ID de Seguridad
			    {
			        caption: "",
			        dataField: "IdSeguridad",
			        width: "1px;",
			        visible: false,
			        allowColumnResizing: false,
			        cellTemplate: function (container, options) {
			            $('<hidden style="color:white;">')
						    .append($('<hidden  id="txtIdSeguridad_' + consecutivoPago + '">' + options.data.IdSeguridad + '</hidden>'))
						    .appendTo(container);
			        },
			    },
			    //Transacción 
			    {
			        caption: "Transacción",
			        dataField: "Tr",
			        alignment: 'center',
			        //fixed: true,
			        //width: "100px",
			        allowFiltering: false,
			        allowSorting: false,
			        disabled: !data.habilitar_documento,
			        cssClass: "remover_padding centrarTextoVerticalmente",
			        cellTemplate: function (container, options) {
			            Documento_Pago_Indice++;

			            SrvComboTabla.ObtenerFiltro({
			                Titulo: "Transaccion",
			                Nombre: 'DocumentosPago_Detalle_Transaccion_' + consecutivoPago,
			                urlapi2: '/api/Transacciones/Consultar?valida_permiso=false',
			                urlapi3: '/api/Transacciones/ConsultarPorCodigo?codigo_transaccion=',
			                ValidarVacio: true,
			                index: Documento_Pago_Indice,
			                LargoCodigo: 12,
			                //LargoTexto: 7,
			                Ocultar_Lista: true,
			                //Valor: options.data.Tr,
			                Contenedor: "gridDocumentos_DetallePago",
			                Nombre_Function: "TeclaEnterDocumentoTransaccionMovimiento();",
			                Parametro: (options.row.rowIndex + 1)
			            }).then(function (Datos) {
			                $('<div>').append(Datos).appendTo(container);
			                var index = (options.row.rowIndex + 1);
			                //Asignar Valor
			                try {
			                    $("#txt_filtro_DocumentosPago_Detalle_Transaccion_" + index).val(options.data.Tr);
			                    window["txt_hgi_DocumentosPago_Detalle_Transaccion_" + index] = options.data.Tr;
			                } catch (e) { }

			                $("#txt_filtro_DocumentosPago_Detalle_Transaccion_" + index).change(function (data) {

			                    options.value = $(this).val();
			                    options.data.Tr = $(this).val();

			                    window["Set_DocumentosPago_Detalle_Concepto_" + index](configuracion_recibo_documento_pago.concepto_pago);
			                    window["Set_DocumentosPago_Detalle_Naturaleza_" + index](configuracion_recibo_documento_pago.naturaleza_new);
			                    try {
			                        window["Set_DocumentosPago_Detalle_Tercero_" + index](txt_hgi_DocumentosPago_Tercero);
			                    } catch (e) {

			                    }
			                    $('#txtdocumento_detalle_pago_DocRef_' + index).dxTextBox({ value: "0" });
			                    $("#txtdocumento_detalle_cuota_" + index).dxNumberBox({ value: 1 });
			                    options.data.Cuota = 1;
			                    $('#txtdocumento_detalle_pago_' + index).dxNumberBox({ value: 0 });
			                    $scope.TeclaEnterDocumentoTransaccionMovimientoCtrl(index, configuracion_recibo_documento_pago.naturaleza_new);
			                    documento_detalle_pago_pendiente_Por_Actualizar(index);

			                });

			                $("#txt_filtro_DocumentosPago_Detalle_Transaccion_" + index).blur(function (data) {
			                    if (options.value != $(this).val()) {
			                        options.value = $(this).val();
			                        documento_detalle_pago_pendiente_Por_Actualizar(index);
			                    }
			                });
			            })
			        }
			    },
			    //Documento
			    {
			        caption: "Documento",
			        dataField: "Doc",
			        alignment: 'center',
			        //fixed: true,
			        //width: "100px",
			        visible: true,
			        allowFiltering: false,
			        allowSorting: false,
			        cssClass: "remover_padding centrarTextoVerticalmente",
			        cellTemplate: function (container, options) {
			            Documento_Pago_Indice++;
			            $('<div id="txtdocumento_detalle_pago_' + consecutivoPago + '"></div>').dxNumberBox({
			                value: options.data.Doc,
			                name: "txtdocumento_detalle_pago_" + consecutivoPago,
			                disabled: !data.habilitar_documento,
			                inputAttr: {
			                    id: "txtdocumento_detalle_pago_cursor_" + consecutivoPago,
			                    style: "width: 100%;",
			                },
			                tabIndex: Documento_Pago_Indice,
			                onValueChanged: function (data) {
			                    indice = options.row.rowIndex + 1;
			                    detalle = options.data;
			                    detalle.Doc = data.value;
			                    //if ($('#txtdocumento_detalle_pago_' + indice).text() != "") {								
			                    documento_detalle_pago_pendiente_Por_Actualizar(options.row.rowIndex + 1);
			                    //}
			                },
			                //onFocusOut: function (data) {
			                //	if (options.value != data.component._parsedValue) {
			                //		detalle = options.data;
			                //		detalle.StrDetalle = data.component._parsedValue;
			                //		options.value = data.component._parsedValue;
			                //		documento_detalle_pago_pendiente_Por_Actualizar(options.row.rowIndex + 1);
			                //	}
			                //},
			                onFocusIn: function (data) {
			                    ////Valida si el tercero cambio
			                    var index = (options.row.rowIndex + 1);
			                    var Doc = $("#txtdocumento_detalle_pago_cursor_" + index).val();
			                    if (options.data.Doc != Doc) {
			                        documento_detalle_pago_pendiente_Por_Actualizar(index);
			                    }
			                },
			                onKeyDown: function (data) {
			                    //if (data.event.key == "Enter") {
			                    //    irAlSiguienteCampoConDocumento("Detalle", $("#txtdocumento_detalle_pago_CuentaContable_cursor_" + (options.row.rowIndex + 1)).val(), (options.row.rowIndex + 1));
			                    //}
			                }
			            }).dxValidator({
			                validationGroup: "ValidarGestionDocumentoDetallePagos_" + consecutivoPago,
			                validationRules: [
						        {
						            type: "required",
						            message: "El documento es requerido"
						        },
							    {
							        type: "stringLength",
							        max: 15,
							        message: "El campo Documento no puede tener mas de 15 digitos"
							    }
			                ]
			            }).appendTo(container);
			        }
			    },
                //Cuota
			    {
			        caption: "Cuota",
			        dataField: "Cuota",
			        alignment: 'center',
			        //width: "70px",
			        visible: ((configuracion_recibo_documento_pago.pagos_tipo_pago == true && Valores_Defecto.IntCalculaCartera == 1) || (configuracion_recibo_documento_pago.pagos_tipo_pago == false && Valores_Defecto.IntFormaCarteraCXP == 1)) ? true : false,
			        allowFiltering: false,
			        allowSorting: false,
			        cssClass: "remover_padding centrarTextoVerticalmente",
			        cellTemplate: function (container, options) {
			            if ((configuracion_recibo_documento_pago.pagos_tipo_pago == true && Valores_Defecto.IntCalculaCartera == 1) || (configuracion_recibo_documento_pago.pagos_tipo_pago == false && Valores_Defecto.IntFormaCarteraCXP == 1)) {
			                Documento_Pago_Indice++;
			            }
			            $('<div id="txtdocumento_detalle_cuota_' + consecutivoPago + '"></div>').dxNumberBox({
			                value: options.data.Cuota,
			                name: "txtdocumento_detalle_cuota_" + consecutivoPago,
			                disabled: !data.habilitar_documento,
			                inputAttr: {
			                    id: "txtdocumento_detalle_cuota_cursor_" + consecutivoPago,
			                    style: "width: 100%;",
			                },
			                tabIndex: Documento_Pago_Indice,
			                onValueChanged: function (data) {
			                    indice = options.row.rowIndex + 1;
			                    detalle = options.data;
			                    detalle.Cuota = data.value;
			                    //if ($('#txtdocumento_detalle_pago_' + indice).text() != "") {								
			                    documento_detalle_pago_pendiente_Por_Actualizar(options.row.rowIndex + 1);
			                    //}
			                },
			                onFocusIn: function (data) {
			                    ////Valida si el tercero cambio
			                    var index = (options.row.rowIndex + 1);
			                    var Cuota = $("#txtdocumento_detalle_cuota_cursor_" + index).val();
			                    if (options.data.Cuota != Cuota) {
			                        documento_detalle_pago_pendiente_Por_Actualizar(index);
			                    }
			                },
			            }).dxValidator({
			                validationGroup: "ValidarGestionDocumentoDetallePagos_" + consecutivoPago,
			                validationRules: [
						        {
						            type: "required",
						            message: "La cuota es requerido"
						        },
			                ]
			            }).appendTo(container);
			        }
			    },
			    //Concepto
			    {
			        caption: "Concepto",
			        dataField: "Cpto",
			        //fixed: true,
			        //width: "100px",
			        allowFiltering: false,
			        allowSorting: false,
			        disabled: !data.habilitar_documento,
			        cssClass: "remover_padding centrarTextoVerticalmente",
			        cellTemplate: function (container, options) {
			            Documento_Pago_Indice++;
			            SrvComboTabla.ObtenerFiltro({
			                Titulo: "Concepto",
			                Nombre: 'DocumentosPago_Detalle_Concepto_' + consecutivoPago,
			                urlapi2: '/api/ConceptosPago/Consultar?valida_permiso=false',
			                urlapi3: '/api/ConceptosPago/ConsultarPorCodigo?codigo=',
			                ValidarVacio: true,
			                index: Documento_Pago_Indice,
			                LargoCodigo: 12,
			                Ocultar_Lista: true,
			                Valor: options.data.Cpto,
			                Contenedor: "gridDocumentos_DetallePago",
			                Parametro: (options.row.rowIndex + 1)
			            }).then(function (Datos) {
			                $('<div>').append(Datos).appendTo(container);
			                var index = (options.row.rowIndex + 1);

			                $("#txt_filtro_DocumentosPago_Detalle_Concepto_" + index).on("hgiComboTabla", function (event) {

			                    if (options.value != $(this).val()) {

			                        SrvConceptosPago.ObtenerPorCodigo($(this).val()).then(function (data) {

			                            try {
			                                window["Set_DocumentosPago_Detalle_Cuenta_" + index](data.Cuenta);
			                                window["Set_DocumentosPago_Detalle_CuentaEQ_" + index](data.CuentaEquivalente);
			                            } catch (e) {

			                            }

			                            if (data.ActualizaValor == 1) {
			                                options.data.Valor = data.Valor;
			                                $('#txtdocumento_detalle_pago_Valor_' + index).dxNumberBox({ value: data.Valor });
			                            } else {
			                                if ($('#txtdocumento_detalle_pago_Valor_' + index).dxNumberBox("option", "value") == null || $('#txtdocumento_detalle_pago_Valor_' + index).dxNumberBox("option", "value") == '') {
			                                    $("#txt_filtro_DocumentosPago_Detalle_Concepto_" + index).on('keydown', function (e) {
			                                        if (e.key === 'Enter') {
			                                            SrvDocPagos.ObtenerCarteraTercero(options.data.Tr, options.data.Doc, txt_hgi_DocumentosPago_Tercero).then(function (data) {
			                                                const resultadoFiltrado = data.find(item =>
			                                                    item.Tr === options.data.Tr &&
                                                                item.Doc === options.data.Doc &&
                                                                item.Cuota === options.data.Cuota);

			                                                if (resultadoFiltrado) {
			                                                    $('#txtdocumento_detalle_pago_DocRef_' + index).dxTextBox({ value: resultadoFiltrado.DocRef });
			                                                    $('#txtdocumento_detalle_pago_Valor_' + index).dxNumberBox({ value: resultadoFiltrado.Valor });
			                                                }

			                                            })
			                                        }
			                                    });
			                                }
			                            }
			                        });

			                        options.value = $(this).val();
			                        documento_detalle_pago_pendiente_Por_Actualizar(index);
			                    }
			                });
			            })
			        }
			    },
			    //Cuenta 
			    {
			        caption: "Cuenta",
			        dataField: (configuracion_recibo_documento_pago.modo_contable_usuario == "0") ? "StrCuentaPCGA" : "StrCuentaNIIF",
			        //width: "160px",
			        allowFiltering: false,
			        allowSorting: false,
			        disabled: !data.habilitar_documento,
			        visible: configuracion_recibo_documento_pago.pagos_maneja_cuenta,
			        cssClass: "remover_padding centrarTextoVerticalmente",
			        cellTemplate: function (container, options) {
			            Documento_Pago_Indice++;
			            SrvComboTabla.ObtenerFiltro({
			                Titulo: "Cuenta",
			                Nombre: 'DocumentosPago_Detalle_Cuenta_' + consecutivoPago,
			                urlapi2: '/api/PlanContable/Consultar?cuenta_movimiento=true&valida_permiso=false',
			                urlapi3: '/api/PlanContable/ConsultarPorCodigo?ModoActual=true&codigo=',
			                ValidarVacio: true,
			                index: Documento_Pago_Indice,
			                LargoCodigo: 12,
			                Ocultar_Lista: true,
			                Valor: (configuracion_recibo_documento_pago.modo_contable_usuario == "0") ? options.data.StrCuentaPCGA : options.data.StrCuentaNIIF,
			                Contenedor: "gridDocumentos_DetallePago",
			                Accesskey: "codigo_cuenta",
			                //Nombre_Function: "TeclaEnterDocumentoPagosCuenta();",
			                Parametro: (options.row.rowIndex + 1)
			            }).then(function (Datos) {
			                $('<div>').append(Datos).appendTo(container);
			                var index = (options.row.rowIndex + 1);

			                $("#txt_filtro_DocumentosPago_Detalle_Cuenta_" + index).on("hgiComboTabla", function (event) {

			                    if (options.value != $(this).val()) {

			                        options.value = $(this).val();
			                        if (configuracion_recibo_documento_pago.modo_contable_usuario == "0") {
			                            options.data.StrCuentaPCGA = options.value;
			                        } else {
			                            options.data.StrCuentaNIIF = options.value;
			                        }
			                        documento_detalle_pago_pendiente_Por_Actualizar(index);
			                        //$scope.TeclaEnterDocumentoPagosCuentaMovimientoCtrl(index, $(this).val());
			                    }
			                });
			            })
			        }
			    },
			    //Cuenta EQ
			    {
			        caption: (configuracion_recibo_documento_pago.modo_contable_usuario == "0") ? "Cuenta NIIF" : "Cuenta PCGA",
			        dataField: (configuracion_recibo_documento_pago.modo_contable_usuario == "0") ? "StrCuentaNIIF" : "StrCuentaPCGA",
			        alignment: 'center',
			        //width: "160px",
			        visible: (configuracion_recibo_documento_pago.modo_contable_empresa == "2" && configuracion_recibo_documento_pago.pagos_maneja_cuenta) ? true : false,
			        allowFiltering: false,
			        allowSorting: false,
			        disabled: !data.habilitar_documento,
			        cssClass: "remover_padding centrarTextoVerticalmente",
			        cellTemplate: function (container, options) {
			            Documento_Pago_Indice++;
			            SrvComboTabla.ObtenerFiltro({
			                Titulo: (configuracion_recibo_documento_pago.modo_contable_usuario == "0") ? "CuentaNIIF" : "CuentaPCGA",
			                Nombre: 'DocumentosPago_Detalle_CuentaEQ_' + consecutivoPago,
			                urlapi2: '/api/PlanContable/ConsultarCuentaEquivalente?cuenta_movimiento=true&valida_permiso=false',
			                urlapi3: '/api/PlanContable/ConsultarPorCodigo?ModoActual=false&codigo=',
			                ValidarVacio: true,
			                index: Documento_Pago_Indice,
			                LargoCodigo: 12,
			                Ocultar_Lista: true,
			                Valor: (configuracion_recibo_documento_pago.modo_contable_usuario == "0") ? options.data.StrCuentaNIIF : options.data.StrCuentaPCGA,
			                Contenedor: "gridDocumentos_DetallePago"
			            }).then(function (Datos) {
			                $('<div>').append(Datos).appendTo(container);
			                var index = (options.row.rowIndex + 1);

			                ////Asignar Valor
			                //try {
			                //	$("#txt_filtro_DocumentosPago_Detalle_CuentaEQ_" + index).val((configuracion_recibo_documento_pago.modo_contable_usuario == "0") ? options.data.StrCuentaNIIF : options.data.StrCuentaPCGA);
			                //} catch (e) {}
			                //setTimeout(function () {
			                //	window["Set_DocumentosPago_Detalle_CuentaEQ_" + index]((configuracion_recibo_documento_pago.modo_contable_usuario == "0") ? options.data.StrCuentaNIIF : options.data.StrCuentaPCGA);
			                //}
			                //, 2000);

			                $("#txt_filtro_DocumentosPago_Detalle_CuentaEQ_" + index).on("hgiComboTabla", function (event) {
			                    //$("#txt_filtro_DocumentosPago_Detalle_CuentaEQ_" + index).change(function (data) {
			                    if (options.value != $(this).val()) {
			                        options.value = $(this).val();
			                        if (configuracion_recibo_documento_pago.modo_contable_usuario == "0") {
			                            options.data.StrCuentaNIIF = options.value;
			                        } else {
			                            options.data.StrCuentaPCGA = options.value;
			                        }
			                        documento_detalle_pago_pendiente_Por_Actualizar(index);
			                    }
			                });

			                //$("#txt_filtro_DocumentosPago_Detalle_CuentaEQ_" + index).blur(function (data) {
			                //	if (options.value != $(this).val()) {
			                //		options.value = $(this).val();
			                //		if (configuracion_recibo_documento_pago.modo_contable_usuario == "0") {
			                //			options.data.StrCuentaNIIF = options.value;
			                //		} else {
			                //			options.data.StrCuentaPCGA = options.value;
			                //		}
			                //		documento_detalle_pago_pendiente_Por_Actualizar(index);
			                //	}
			                //});
			            })
			        }
			    },
			    //Naturaleza
			    {
			        caption: "Naturaleza",
			        dataField: "N",
			        alignment: 'center',
			        //width: "100px",
			        allowFiltering: false,
			        allowSorting: false,
			        disabled: !data.habilitar_documento,
			        cssClass: "remover_padding centrarTextoVerticalmente",
			        cellTemplate: function (container, options) {
			            Documento_Pago_Indice++;
			            SrvComboTabla.ObtenerFiltro({
			                Titulo: "Naturaleza",
			                Nombre: 'DocumentosPago_Detalle_Naturaleza_' + consecutivoPago,
			                urlapi2: '/api/DatosFijos/Naturaleza',
			                urlapi3: '/api/DatosFijos/NaturalezaPorCodigo?codigo=',
			                ValidarVacio: true,
			                index: Documento_Pago_Indice,
			                LargoCodigo: 12,
			                Ocultar_Lista: true,
			                Valor: options.data.N,
			                Contenedor: "gridDocumentos_DetallePago",
			            }).then(function (Datos) {
			                $('<div>').append(Datos).appendTo(container);
			                var index = (options.row.rowIndex + 1);

			                $("#txt_filtro_DocumentosPago_Detalle_Naturaleza_" + index).on("hgiComboTabla", function (event) {
			                    if (options.value != $(this).val()) {
			                        options.value = $(this).val();
			                        documento_detalle_pago_pendiente_Por_Actualizar(index);
			                    }
			                });

			                $("#txt_filtro_DocumentosPago_Detalle_Naturaleza_" + index).keydown(function (data) {
			                    if (data.keyCode == 13 || data.keyCode == 113) {
			                        //Doc Ref
			                        if (!configuracion_recibo_documento_pago.pagos_maneja_tercero && $('#txtdocumento_detalle_pago_DocRef_cursor_' + index)[0].disabled) {

			                            setTimeout(function () {
			                                $('#txtdocumento_detalle_pago_Valor_cursor_' + index).focus();
			                            }, 100);
			                        }
			                    }
			                });
			            })
			        }
			    },
			    //Tercero
			    {
			        caption: "Tercero",
			        dataField: "Tercero",
			        alignment: 'center',
			        //width: "200px",
			        allowFiltering: false,
			        allowSorting: false,
			        disabled: !data.habilitar_documento,
			        visible: configuracion_recibo_documento_pago.pagos_maneja_tercero,
			        cssClass: "remover_padding centrarTextoVerticalmente",
			        cellTemplate: function (container, options) {
			            if (configuracion_recibo_documento_pago.pagos_maneja_tercero) {
			                Documento_Pago_Indice++;

			                SrvComboTabla.ObtenerFiltro({
			                    Titulo: "Tercero",
			                    Nombre: 'DocumentosPago_Detalle_Tercero_' + consecutivoPago,
			                    urlapi2: '/api/Terceros/Consultar?valida_permiso=false',
			                    urlapi3: '/api/Terceros/ConsultarPorCodigo?codigo_identificacion=',
			                    ValidarVacio: true,
			                    index: Documento_Pago_Indice,
			                    LargoCodigo: 12,
			                    Ocultar_Lista: true,
			                    Valor: options.data.Tercero,
			                    Contenedor: "gridDocumentos_DetallePago",
			                }).then(function (Datos) {
			                    $('<div>').append(Datos).appendTo(container);

			                    var index = (options.row.rowIndex + 1);

			                    $("#txt_filtro_DocumentosPago_Detalle_Tercero_" + index).blur(function (data) {
			                        if (options.row.data.Tercero != $(this).val()) {
			                            options.value = $(this).val();
			                            documento_detalle_pago_pendiente_Por_Actualizar(index);
			                        }
			                    });

			                    $("#txt_filtro_DocumentosPago_Detalle_Tercero_" + index).change(function (data) {
			                        options.value = $(this).val();
			                        documento_detalle_pago_pendiente_Por_Actualizar(index);
			                    });

			                    $("#txt_filtro_DocumentosPago_Detalle_Tercero_" + index).keydown(function (data) {
			                        if (data.keyCode == 13 || data.keyCode == 113) {
			                            //Doc Ref
			                            if ($('#txtdocumento_detalle_pago_DocRef_cursor_' + index)[0].disabled) {

			                                setTimeout(function () {
			                                    $('#txtdocumento_detalle_pago_Valor_cursor_' + index).focus();
			                                }, 100);
			                            }
			                        }
			                    });
			                })
			            }
			        }
			    },
				//Documento Referencia
			    {
			        caption: "Documento referencia",
			        dataField: "DocRef",
			        //width: "160px",
			        allowFiltering: false,
			        allowSorting: false,
			        disabled: !data.habilitar_documento,
			        alignment: 'center',
			        cssClass: "remover_padding centrarTextoVerticalmente",
			        cellTemplate: function (container, options) {

			            Documento_Pago_Indice++;
			            $('<div id="txtdocumento_detalle_pago_DocRef_' + consecutivoPago + '"></div>').dxTextBox({
			                value: options.data.DocRef,
			                name: "txtdocumento_detalle_pago_DocRef_" + consecutivoPago,
			                disabled: !data.habilitar_documento,
			                inputAttr: {
			                    id: "txtdocumento_detalle_pago_DocRef_cursor_" + consecutivoPago,
			                    //style: "width: 100%; text-align:right;",
			                },
			                tabIndex: Documento_Pago_Indice,
			                //format: {
			                //	type: "fixedPoint",
			                //	precision: ptro_gen_cantidad_decimales
			                //},
			                onValueChanged: function (data) {
			                    indice = options.row.rowIndex + 1;
			                    detalle = options.data;
			                    detalle.DocRef = data.value;
			                    documento_detalle_pago_pendiente_Por_Actualizar(options.row.rowIndex + 1);
			                },
			                //onFocusOut: function (data) {
			                //	if (options.value != data.component._parsedValue) {
			                //		detalle = options.data;
			                //		detalle.DocRef = data.component._parsedValue;
			                //		options.value = data.component._parsedValue;
			                //		documento_detalle_pago_pendiente_Por_Actualizar(options.row.rowIndex + 1);
			                //	}
			                //},
			                onFocusIn: function (data) {
			                    //Valida si el tercero cambio
			                    var DocRef = $("#txtdocumento_detalle_pago_DocRef_cursor_" + (options.row.rowIndex + 1)).val();
			                    if (options.data.DocRef != DocRef) {
			                        documento_detalle_pago_pendiente_Por_Actualizar(options.row.rowIndex + 1);
			                    }
			                },
			                onKeyDown: function (data) {
			                    if (data.event.key == "Enter") {

			                    }
			                }
			            }).dxValidator({
			                validationGroup: "ValidarGestionDocumentoDetallePagos_" + consecutivoPago,
			                validationRules: [{
			                    type: "numeric",
			                    message: "El campo debe ser numerico"
			                }]
			            }).appendTo(container);
			        },
			    },
			    //Valor
			    {
			        caption: "Valor",
			        dataField: "Valor",
			        //width: "160px",
			        alignment: 'center',
			        allowFiltering: false,
			        allowSorting: false,
			        disabled: !data.habilitar_documento,
			        cssClass: "remover_padding centrarTextoVerticalmente",
			        cellTemplate: function (container, options) {
			            Documento_Pago_Indice++;
			            $('<div id="txtdocumento_detalle_pago_Valor_' + consecutivoPago + '"></div>').dxNumberBox({
			                value: options.data.Valor,
			                name: "txtdocumento_detalle_pago_Valor_" + consecutivoPago,
			                disabled: !data.habilitar_documento,
			                inputAttr: {
			                    id: "txtdocumento_detalle_pago_Valor_cursor_" + consecutivoPago,
			                    style: "width: 100%; text-align:right;",
			                },
			                tabIndex: Documento_Pago_Indice,
			                format: {
			                    type: "fixedPoint",
			                    precision: ptro_gen_cantidad_decimales
			                },
			                onValueChanged: function (data) {
			                    indice = options.row.rowIndex + 1;

			                    var concepto = $("#txt_filtro_DocumentosPago_Detalle_Concepto_" + indice).val();
			                    $("#txtdocumento_detalle_pago_Boton_" + (options.row.rowIndex + 1)).show();

			                    SrvConceptosPago.ObtenerPorCodigo(concepto).then(function (datos_concepto) {

			                        detalle = options.data;

			                        if (datos_concepto.SaldoCartera == 1) {

			                            if (detalle.Doc != null || detalle.Doc != "") {
			                                $("#txtdocumento_detalle_pago_cursor_" + indice).focus();
			                            } else {

			                                SrvDocumentos.ObtenerPorDocumento(options.data.Tr, options.data.Doc).then(function (doc_cartera) {

			                                    if (data.value > doc_cartera.IntTotal) {
			                                        $('#txtdocumento_detalle_pago_Valor_cursor_' + indice).focus();
			                                        $("#txtdocumento_detalle_pago_Boton_" + (options.row.rowIndex + 1)).hide();
			                                        LoadSwalBasic('error', 'Proceso', 'El valor a pagar es superior al saldo en cartera.', 'btn btn-danger', 'Aceptar');
			                                    } else {
			                                        detalle.Valor = data.value;
			                                        documento_detalle_pago_pendiente_Por_Actualizar(options.row.rowIndex + 1);
			                                    }
			                                });
			                            }
			                        } else {
			                            detalle.Valor = data.value;
			                            documento_detalle_pago_pendiente_Por_Actualizar(options.row.rowIndex + 1);
			                        }
			                    });
			                },
			                //onFocusOut: function (data) {
			                //	if (options.value != data.component._parsedValue) {
			                //		detalle = options.data;
			                //		detalle.Valor = data.component._parsedValue;
			                //		options.value = data.component._parsedValue;
			                //		documento_detalle_pago_pendiente_Por_Actualizar(options.row.rowIndex + 1);
			                //	}
			                //},
			                //onFocusIn: function (data) {
			                //	//Valida si el tercero cambio
			                //	var Valor = $("#txtdocumento_detalle_pago_Valor_cursor_" + (options.row.rowIndex + 1)).val();
			                //	if (options.data.Valor != Valor) {
			                //		documento_detalle_pago_pendiente_Por_Actualizar(options.row.rowIndex + 1);
			                //	}
			                //},
			                onKeyDown: function (data) {
			                    if (data.event.key == "Enter") {

			                    }
			                }
			            }).dxValidator({
			                validationGroup: "ValidarGestionDocumentoDetallePagos_" + consecutivoPago,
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
			        dataField: "Base",
			        alignment: 'center',
			        //width: "100px",
			        visible: configuracion_recibo_documento_pago.pagos_maneja_base,
			    },
			    //Base2
			    {
			        caption: "Base2",
			        dataField: "Base2",
			        alignment: 'center',
			        //width: "100px",
			        visible: configuracion_recibo_documento_pago.pagos_maneja_base,
			    },
			    //Detalle
			    {
			        caption: "Detalle",
			        dataField: "Detalle",
			        //width: "260px",
			        visible: configuracion_recibo_documento_pago.pagos_maneja_detalle,
			        allowFiltering: false,
			        allowSorting: false,
			        cssClass: "remover_padding centrarTextoVerticalmente",
			        cellTemplate: function (container, options) {
			            if (configuracion_recibo_documento_pago.pagos_maneja_detalle) {
			                Documento_Pago_Indice++;
			            }

			            $('<div id="txtdocumento_detalle_pago_' + consecutivoPago + '"></div>').dxTextBox({
			                value: options.data.Detalle,
			                name: "txtdocumento_detalle_pago_" + consecutivoPago,
			                disabled: !data.habilitar_documento,
			                inputAttr: {
			                    id: "txtdocumento_detalle_pago_cursor_" + consecutivoPago,
			                    style: "width: 100%;",
			                },
			                tabIndex: Documento_Pago_Indice,
			                onValueChanged: function (data) {
			                    indice = options.row.rowIndex + 1;
			                    detalle = options.data;
			                    detalle.Detalle = data.value;
			                    //if ($('#txtdocumento_detalle_pago_' + indice).text() != "") {								
			                    documento_detalle_pago_pendiente_Por_Actualizar(options.row.rowIndex + 1);
			                    //}
			                },
			                //onFocusOut: function (data) {
			                //	if (options.value != data.component._parsedValue) {
			                //		detalle = options.data;
			                //		detalle.StrDetalle = data.component._parsedValue;
			                //		options.value = data.component._parsedValue;
			                //		documento_detalle_pago_pendiente_Por_Actualizar(options.row.rowIndex + 1);
			                //	}
			                //},
			                onKeyDown: function (data) {
			                    //if (data.event.key == "Enter") {
			                    //    irAlSiguienteCampoConDocumento("Detalle", $("#txtdocumento_detalle_pago_CuentaContable_cursor_" + (options.row.rowIndex + 1)).val(), (options.row.rowIndex + 1));
			                    //}
			                }
			            }).appendTo(container);
			        }
			    },
			    //Botón Eliminar
			    {
			        caption: "Eliminar",
			        width: 65,
			        alignment: 'center',
			        cellTemplate: function (container, options) {
			            Eliminar = (options.data.IdSeguridad != undefined && options.data.IdSeguridad != "" && data.habilitar_documento) ? "visible" : "hidden";
			            $("<div>").append(
						    $('<a style="visibility:' + Eliminar + ';" title="Eliminar Cuenta" class="dx-link dx-link-delete dx-icon-trash"></a>;').dxButton({
						        onClick: function () {
						            LoadSwalConfirm('error', 'Proceso', '¿Desea eliminar el documento ' + options.data.Doc + '?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', EliminarDetallePago, options.data.IdSeguridad);
						        }
						    }).removeClass("dx-button dx-button-normal dx-widget")
					    ).append($("")).appendTo(container);
			        }
			    },
			    //Botón Guardar
			    {
			        caption: "Guardar",
			        width: 65,
			        disabled: !data.habilitar_documento,
			        alignment: 'center',
			        cssClass: "remover_padding centrarTextoVerticalmente",
			        cellTemplate: function (container, options) {
			            //Documento_Pago_Indice++;
			            $("<div id='txtdocumento_detalle_pago_Boton_" + consecutivoPago + "' style='display: none;'></div>").dxButton({
			                icon: "check",
			                type: "success",
			                tabIndex: Documento_Pago_Indice + 1,
			                name: "txtdocumento_detalle_pago_Boton" + consecutivoPago,
			                id: "txtdocumento_detalle_pago_Boton" + consecutivoPago,
			                disabled: !data.habilitar_documento,
			                validationGroup: "ValidarGestionDocumentoDetallePagos_" + consecutivoPago,
			                inputAttr: {
			                    id: "txtdocumento_detalle_pago_Boton" + consecutivoPago,
			                    style: "width: 100%; text-align:center;",
			                },
			                accessKey: "No",
			                onClick: function (e) {
			                    var result = e.validationGroup.validate();
			                    if (result.isValid) {
			                        ActualizarDocumentoDetallePago(options.data, (options.row.rowIndex + 1));
			                    } else {
			                        DevExpress.ui.notify("Debe validar los campos que estan en color rojo para poder guardar", 'error', 3000);
			                    }
			                },
			                onContentReady: function (e) {
			                    setTimeout(function () {
			                        $("#txtdocumento_detalle_pago_Boton_" + (options.row.rowIndex + 1)).hide();
			                    }, 200);
			                }
			            }).appendTo(container);
			        }
			    }
            ],
            summary: {
                groupItems: [
				    {
				        column: "Valor",
				        summaryType: "sum",
				        displayFormat: " {0} Total ",
				        valueFormat: "currency"
				    }
                ],
                totalItems: [
                    {
                        name: "Suma",
                        displayFormat: "{0}",
                        valueFormat: "currency",
                        summaryType: "custom"
                    },
                ],
                calculateCustomSummary: function (options) {
                    //if (options.name === "Suma") {
                    //	if (options.summaryProcess === "start") {
                    //		options.totalValue = 0;
                    //		$('#TotalDetalle').text("");
                    //	}
                    //	//if (options.summaryProcess === "calculate") {
                    //	//	options.totalValue = options.totalValue + options.value.Valor;

                    //	//}
                    //}
                }
            }
        });

        //Crear Nueva linea en blanco
        CrearNuevoDetallePago(detalle_pago_en_blanco.detalles);
    }

    function ConsultarDocumentosBancoPago(data) {

        //SrvDatosFijos.Naturaleza().then(function (data) {
        var Data_Naturaleza = data;
        //data.habilitar_documento = true;//JAFM Se debe quitar
        if (data == undefined || data == "") {
            DocumentosBancoPago_Storage = detalle_banco_en_blanco.banco;
        } else {
            DocumentosBancoPago_Storage = data.banco;
        }

        AlmacenDocumentosbancoPagos = new DevExpress.data.ArrayStore({
            key: "IdSeguridad",
            data: DocumentosBancoPago_Storage
        });

        consecutivoBancoPago = 0;

        // Cargar Grid Movimiento Bancario
        $("#gridMovimiento_Bancario").dxDataGrid({
            dataSource: {
                store: AlmacenDocumentosbancoPagos,
                reshapeOnPush: true
            },
            //columnFixing: {
            //    enabled: true
            //},
            //focusedRowEnabled: true,
            //columnAutoWidth: true,
            rowAlternationEnabled: true,
            showRowLines: true,
            showColumnLines: true,
            showBorders: true,
            scrolling: {
                mode: "virtual"
            },
            disabled: !data.habilitar_documento,
            onFocusedCellChanging: function (e) {

                var registro_anterior = e.prevRowIndex + 1;
                var registro_actual = e.newRowIndex + 1;
                if (registro_anterior != registro_actual) {


                    actualizar_descripcion_campos_banco(registro_actual);
                    if (registro_anterior > 0) {

                        try {
                            var datos = $("#txtdocumento_banco_pago_Boton_" + registro_anterior);
                            if (datos[0].accessKey == "si") {
                                //ActualizarDocumentoBancoPago(e.rows[e.prevRowIndex].data, registro_anterior);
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
                $('#gridMovimiento_Bancario tr td').keydown(function (data) {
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
			            // Obtener consecutivo
			            consecutivoBancoPago = (options.row.loadIndex + 1);

			            // Mostrar consecutivo
			            $('<span>' + (consecutivoBancoPago) + '</span>').appendTo(container);
			        },
			    },
			    // ID de Seguridad
			    {
			        caption: "",
			        dataField: "IdSeguridad",
			        width: 0,
			        visible: false,
			        allowColumnResizing: false,
			        cellTemplate: function (container, options) {
			            $('<hidden>')
						    .append($('<hidden  id="txtIdSeguridad_' + consecutivoBancoPago + '">' + options.data.IdSeguridad + '</hidden>'))
						    .appendTo(container);
			        },
			    },
			    //Forma de Pago 
			    {
			        caption: "Forma de pago",
			        dataField: "FPago",
			        //fixed: true,
			        //width: "160px",
			        allowFiltering: false,
			        allowSorting: false,
			        disabled: !data.habilitar_documento,
			        cssClass: "remover_padding centrarTextoVerticalmente",
			        cellTemplate: function (container, options) {
			            Documento_Banco_Pago_Indice++;
			            SrvComboTabla.ObtenerFiltro({
			                Titulo: "FormaPago",
			                Nombre: 'DocumentosPago_Detalle_FPago_' + consecutivoBancoPago,
			                urlapi2: '/api/FormasPago/ConsultarActivas?valida_permiso=false',
			                urlapi3: '/api/FormasPago/ConsultarPorCodigoActivas?codigo_objeto=',
			                ValidarVacio: true,
			                index: Documento_Banco_Pago_Indice,
			                LargoCodigo: 12,
			                //LargoTexto: 7,
			                Ocultar_Lista: true,
			                //Valor: options.data.FPago,
			                Contenedor: "gridMovimiento_Bancario",
			                Nombre_Function: "TeclaEnterDocumentoPagoFormaDePagoBanco();",
			                Parametro: (options.row.rowIndex + 1)
			            }).then(function (Datos) {
			                $('<div>').append(Datos).appendTo(container);
			                var index = (options.row.rowIndex + 1);
			                //Asignar Valor
			                try {
			                    $("#txt_filtro_DocumentosPago_Detalle_FPago_" + index).val(options.data.FPago);
			                } catch (e) { }

			                $("#txt_filtro_DocumentosPago_Detalle_FPago_" + index).change(function (data) {
			                    options.value = $(this).val();
			                    options.data.FPago = options.value;
			                    documento_banco_pago_pendiente_Por_Actualizar(index);
			                    var naturaleza = (configuracion_recibo_documento_pago.pagos_tipo_pago) ? "2" : "1";
			                    window["Set_DocumentosPago_Banco_Naturaleza_" + index](naturaleza);
			                });
			            })
			        }
			    },
			    //Banco
			    {
			        dataField: "Banco",
			        caption: "Banco",
			        //fixed: true,
			        //width: "160px",
			        allowFiltering: false,
			        allowSorting: false,
			        disabled: !data.habilitar_documento,
			        cssClass: "remover_padding centrarTextoVerticalmente",
			        cellTemplate: function (container, options) {
			            Documento_Banco_Pago_Indice++;
			            SrvComboTabla.ObtenerFiltro({
			                Titulo: "Banco",
			                Nombre: 'DocumentosPago_Detalle_Banco_' + consecutivoBancoPago,
			                urlapi2: '/api/Bancos/Consultar?valida_permiso=false',
			                urlapi3: '/api/Bancos/ConsultarPorCodigo?codigo=',
			                ValidarVacio: true,
			                index: Documento_Banco_Pago_Indice,
			                LargoCodigo: 12,
			                //LargoTexto: 7,
			                Ocultar_Lista: true,
			                //Valor: options.data.Banco,
			                Contenedor: "gridMovimiento_Bancario"
			            }).then(function (Datos) {
			                $('<div>').append(Datos).appendTo(container);
			                var index = (options.row.rowIndex + 1);
			                //Asignar Valor
			                try {
			                    $("#txt_filtro_DocumentosPago_Detalle_Banco_" + index).val(options.data.Banco);
			                } catch (e) { }

			                $("#txt_filtro_DocumentosPago_Detalle_Banco_" + index).change(function (data) {
			                    options.value = $(this).val();
			                    options.data.Banco = options.value;
			                    documento_banco_pago_pendiente_Por_Actualizar(index);

			                });

			                $("#txt_filtro_DocumentosPago_Detalle_Banco_" + index).focus(function (data) {
			                    var valor = $("#txt_filtro_DocumentosPago_Detalle_FPago_" + (index)).val();
			                    if (options.data.FPago != valor) {
			                        documento_banco_pago_pendiente_Por_Actualizar(index);
			                    }
			                });
			            })
			        }
			    },
			    //Documento Referencia
			    {
			        caption: "Documento referencia",
			        //width: "160px",
			        allowFiltering: false,
			        allowSorting: false,
			        disabled: !data.habilitar_documento,
			        cssClass: "remover_padding centrarTextoVerticalmente",
			        cellTemplate: function (container, options) {
			            Documento_Banco_Pago_Indice++;
			            $('<div id="txtdocumento_DocRef_pago_DocRef_' + consecutivoBancoPago + '"></div>').dxTextBox({
			                value: options.data.DocRef,
			                name: "txtdocumento_DocRef_pago_DocRef_" + consecutivoBancoPago,
			                disabled: !data.habilitar_documento,
			                inputAttr: {
			                    id: "txtdocumento_DocRef_pago_DocRef_cursor_" + consecutivoBancoPago,
			                },
			                tabIndex: Documento_Banco_Pago_Indice,
			                accessKey: "codigo_DocRef",
			                format: {
			                    type: "fixedPoint",
			                    precision: ptro_gen_cantidad_decimales
			                },
			                onFocusIn: function (data) {
			                    //Valida si cambio
			                    var index = options.row.rowIndex + 1;
			                    var valor = $("#txt_filtro_DocumentosPago_Detalle_Banco_" + index).val();
			                    if (options.data.Banco != valor) {
			                        documento_banco_pago_pendiente_Por_Actualizar(index);
			                    }
			                },
			                onValueChanged: function (data) {
			                    indice = options.row.rowIndex + 1;
			                    detalle = options.data;
			                    detalle.DocRef = data.value;
			                    ValidarConDocumentoTercero(indice);
			                    //if ($('#txtdocumento_detalle_pago_Descripcion_Tercero_' + indice).text() != "") {
			                    documento_banco_pago_pendiente_Por_Actualizar(options.row.rowIndex + 1);
			                    //}
			                },
			            }).dxValidator({
			                validationGroup: "ValidarGestionDocumentoBancoPagos_" + consecutivoBancoPago,
			                validationRules: [
			    			    {
			    			        type: "required",
			    			        min: configuracion_recibo_documento_pago.det_Debito_minima,
			    			        message: "La Debito minima es " + configuracion_recibo_documento_pago.det_Debito_minima
			    			    },
			    				{
			    				    type: "stringLength",
			    				    max: 50,
			    				    message: "Cuenta inválido."
			    				}
			                ]
			            }).appendTo(container);
			        }
			    },
			    //Naturaleza
			    {
			        dataField: "N",
			        caption: "Naturaleza",
			        //fixed: true,
			        //width: "160px",
			        allowFiltering: false,
			        allowSorting: false,
			        disabled: !data.habilitar_documento,
			        cssClass: "remover_padding centrarTextoVerticalmente",
			        cellTemplate: function (container, options) {
			            Documento_Banco_Pago_Indice++;
			            SrvComboTabla.ObtenerFiltro({
			                Titulo: "Naturaleza",
			                Nombre: 'DocumentosPago_Banco_Naturaleza_' + consecutivoBancoPago,
			                urlapi2: '/api/DatosFijos/Naturaleza',
			                urlapi3: '/api/DatosFijos/NaturalezaPorCodigo?codigo=',
			                ValidarVacio: true,
			                index: Documento_Banco_Pago_Indice,
			                LargoCodigo: 12,
			                Ocultar_Lista: true,
			                //Valor: options.data.N,
			                Contenedor: "gridMovimiento_Bancario"
			            }).then(function (Datos) {
			                $('<div>').append(Datos).appendTo(container);
			                var index = (options.row.rowIndex + 1);
			                //Asigna el valor que viene de base de datos
			                //Asignar Valor
			                try {
			                    $("#txt_filtro_DocumentosPago_Banco_Naturaleza_" + index).val(options.data.N);
			                } catch (e) { }

			                $("#txt_filtro_DocumentosPago_Banco_Naturaleza_" + index).change(function (data) {
			                    options.value = $(this).val();
			                    options.data.N = options.value;
			                    documento_banco_pago_pendiente_Por_Actualizar(index);
			                });
			            })
			        }
			    },
			    //Valor
			    {
			        caption: "Valor",
			        dataField: "Valor",
			        //width: "160px",
			        allowFiltering: false,
			        allowSorting: false,
			        disabled: !data.habilitar_documento,
			        cssClass: "remover_padding centrarTextoVerticalmente",
			        cellTemplate: function (container, options) {
			            Documento_Banco_Pago_Indice++;
			            $('<div id="txtdocumento_banco_pago_Valor_' + consecutivoBancoPago + '"></div>').dxNumberBox({
			                value: options.data.Valor,
			                name: "txtdocumento_banco_pago_Valor_" + consecutivoBancoPago,
			                disabled: !data.habilitar_documento,
			                inputAttr: {
			                    id: "txtdocumento_banco_pago_Valor_cursor_" + consecutivoBancoPago,
			                    style: "width: 100%; text-align:right;",
			                },
			                tabIndex: Documento_Banco_Pago_Indice,
			                format: {
			                    type: "fixedPoint",
			                    precision: ptro_gen_cantidad_decimales
			                },
			                onValueChanged: function (data) {
			                    indice = options.row.rowIndex + 1;
			                    detalle = options.data;
			                    detalle.Valor = data.value;
			                    documento_banco_pago_pendiente_Por_Actualizar(options.row.rowIndex + 1);
			                },
			                onFocusOut: function (data) {
			                    if (options.value != data.component._parsedValue) {
			                        detalle = options.data;
			                        detalle.Valor = data.component._parsedValue;
			                        options.value = data.component._parsedValue;
			                        documento_banco_pago_pendiente_Por_Actualizar(options.row.rowIndex + 1);
			                    }
			                },
			                onFocusIn: function (data) {
			                    //Valida si cambio
			                    var index = options.row.rowIndex + 1;
			                    var valor = $("#txt_filtro_DocumentosPago_Banco_Naturaleza_" + index).val();
			                    if (options.data.N != valor) {
			                        documento_banco_pago_pendiente_Por_Actualizar(index);
			                    }
			                },
			                onKeyDown: function (data) { if (data.event.key == "Enter") { } }
			            }).dxValidator({
			                validationGroup: "ValidarGestionDocumentoBancoPagos_" + consecutivoBancoPago,
			                validationRules: [
                                {
                                    type: "numeric",
                                    message: "El campo debe ser numérico."
                                }
			                ]
			            }).appendTo(container);
			        },
			    },
			    //Botón Eliminar
			    {
			        caption: "Eliminar",
			        width: 65,
			        alignment: 'center',
			        cssClass: "remover_padding centrarTextoVerticalmente",
			        cellTemplate: function (container, options) {
			            Eliminar = (options.data.IdSeguridad != undefined && options.data.IdSeguridad != "" && data.habilitar_documento) ? "visible" : "hidden";
			            $("<div>").append($('<a style="visibility:' + Eliminar + ';" title="Eliminar Cuenta" class="dx-link dx-link-delete dx-icon-trash"></a>;').dxButton({
			                onClick: function () {
			                    LoadSwalConfirm('error', 'Proceso', '¿Desea eliminar la forma de pago  ' + options.data.FPago + ' del Banco' + options.data.Banco + '?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', EliminarBancoPago, options.data.IdSeguridad);
			                }
			            }).removeClass("dx-button dx-button-normal dx-widget")).append($("")).appendTo(container);
			        }
			    },
			    //Botón
			    {
			        caption: "Guardar",
			        width: 65,
			        disabled: !data.habilitar_documento,
			        alignment: 'center',
			        cssClass: "remover_padding centrarTextoVerticalmente",
			        cellTemplate: function (container, options) {
			            //Documento_Pago_Indice++;
			            $("<div id='txtdocumento_banco_pago_Boton_" + consecutivoBancoPago + "' style='display:none;'></div>").dxButton({
			                icon: "check",
			                type: "success",
			                tabIndex: Documento_Banco_Pago_Indice + 1,
			                name: "txtdocumento_banco_pago_Boton" + consecutivoBancoPago,
			                id: "txtdocumento_banco_pago_Boton" + consecutivoBancoPago,
			                disabled: !data.habilitar_documento,
			                validationGroup: "ValidarGestionDocumentoBancoPagos_" + consecutivoBancoPago,
			                inputAttr: {
			                    id: "txtdocumento_banco_pago_Boton" + consecutivoBancoPago,
			                    style: "width: 100%; text-align:center;",
			                },
			                accessKey: "No",
			                onClick: function (e) {
			                    var result = e.validationGroup.validate();
			                    if (result.isValid) {

			                        var index = (options.row.rowIndex + 1);

			                        detalle = {

			                            //"IntTipoRecibo": txt_hgi_DocumentosPago_Transaccion,
			                            "IntRecibo": $("#TxtDocumentosPago_Documento").dxNumberBox("instance").option().value,
			                            "IntRegistro": index,
			                            "IntForPago": $("#txt_filtro_DocumentosPago_Detalle_FPago_" + index).val(),
			                            "StrBanco": $("#txt_filtro_DocumentosPago_Detalle_Banco_" + index).val(),
			                            //"StrDocumento": detalle.DocRef,
			                            //"IntValor": detalle.Valor,
			                            "IntNaturaleza": $("#txt_filtro_DocumentosPago_Banco_Naturaleza_" + index).val()
			                        }

			                        if (detalle.IntForPago == "" || detalle.IntForPago == undefined) {
			                            DevExpress.ui.notify("Debe indicar la Forma de Pago", 'error', 6000);
			                            $("#txt_filtro_DocumentosPago_Detalle_FPago_" + (options.row.rowIndex + 1)).focus();
			                        } else {

			                            if (detalle.StrBanco == "" || detalle.StrBanco == undefined) {
			                                DevExpress.ui.notify("Debe indicar el Banco", 'error', 6000);
			                                $("#txt_filtro_DocumentosPago_Detalle_Banco_" + (options.row.rowIndex + 1)).focus();
			                            } else {

			                                if (detalle.IntNaturaleza == "" || detalle.IntNaturaleza == undefined) {
			                                    DevExpress.ui.notify("Debe indicar la Naturaleza", 'error', 6000);
			                                    $("#txt_filtro_DocumentosPago_Banco_Naturaleza_" + (options.row.rowIndex + 1)).focus();
			                                } else {
			                                    ActualizarDocumentoBancoPago(options.data, (options.row.rowIndex + 1));
			                                }
			                            }
			                        }

			                    } else {
			                        DevExpress.ui.notify("Debe validar los campos que estan en color rojo para poder guardar", 'error', 3000);
			                    }

			                },
			                onContentReady: function (e) {

			                    setTimeout(function () {
			                        $("#txtdocumento_banco_pago_Boton_" + (options.row.rowIndex + 1)).hide();
			                    }
			    				, 200);

			                }
			            }).appendTo(container);
			        }
			    }
            ],
            summary: {
                groupItems: [
				    {
				        column: "Valor",
				        summaryType: "sum",
				        displayFormat: " {0} Total ",
				        valueFormat: "currency"
				    }
                ],
                totalItems: [
                    {
                        name: "Suma",
                        displayFormat: "{0}",
                        valueFormat: "currency",
                        summaryType: "custom"
                    },
                ],
                calculateCustomSummary: function (options) {
                    //if (options.name === "Suma") {
                    //	if (options.summaryProcess === "start") {
                    //		options.totalValue = 0;
                    //		$('#TotalBanco').text("");
                    //	}
                    //	if (options.summaryProcess === "calculate") {
                    //		options.totalValue = options.totalValue + options.value.Valor;

                    //	}
                    //}
                }
            }
        });

        //Crear Nueva linea en blanco
        CrearNuevoBancoPago(detalle_banco_en_blanco.banco);

        //});
    }

    //Eliminar Detalle Documento Pago
    function EliminarDetallePago(IdSeguridad) {
        SrvDocPagos.EliminarDetalle(IdSeguridad).then(function (data) {
            LlenarEncabezado_DocumentoPago(data);
        });
    }

    function EliminarBancoPago(IdSeguridad) {
        SrvDocPagos.EliminarBanco(IdSeguridad).then(function (data) {
            LlenarEncabezado_DocumentoPago(data);
        });
    }

    function ActualizarDocumentoDetallePago(detalle, index) {

        detalle = {
            "IdSeguridad": detalle.IdSeguridad,
            "IntTipoRecibo": txt_hgi_DocumentosPago_Transaccion,
            "IntTransaccion": $("#txt_filtro_DocumentosPago_Detalle_Transaccion_" + index).val(),//detalle.Tr,
            "IntRecibo": $("#TxtDocumentosPago_Documento").dxNumberBox("instance").option().value,
            "IntDocumento": detalle.Doc,
            "IntRegistro": index,

            "StrConcepto": $("#txt_filtro_DocumentosPago_Detalle_Concepto_" + index).val(),//detalle.Cpto,
            "StrCuentaNIIF": (configuracion_recibo_documento_pago.modo_contable_usuario == "1") ? $("#txt_filtro_DocumentosPago_Detalle_Cuenta_" + index).val() : $("#txt_filtro_DocumentosPago_Detalle_CuentaEQ_" + index).val(),
            "StrCuentaPCGA": (configuracion_recibo_documento_pago.modo_contable_usuario == "0") ? $("#txt_filtro_DocumentosPago_Detalle_Cuenta_" + index).val() : $("#txt_filtro_DocumentosPago_Detalle_CuentaEQ_" + index).val(),
            "IntNaturaleza": $("#txt_filtro_DocumentosPago_Detalle_Naturaleza_" + index).val(),//detalle.N

            "StrTercero": $("#txt_filtro_DocumentosPago_Detalle_Tercero_" + index).val(),  // detalle.Tercero,
            "IntDocRef": detalle.DocRef,
            "IntPago": detalle.Valor,
            "IntBase": detalle.Base,
            "IntBase2": detalle.Base2,
            "StrDetalle": detalle.Detalle,
            "IntCuota": detalle.Cuota

        }
        //angular.element('#DocumentosPagoController').scope().GuardarDetallePagoDocumentoCtrl(detalle, index);		
        $rootScope.GuardarDetallePagoDocumentoCtrl(detalle, index);
    }

    //Guardar Detalle del documento
    $rootScope.GuardarDetallePagoDocumentoCtrl = function (detalle, index) {

        if (detalle.IdSeguridad == undefined || detalle.IdSeguridad == "") {
            //validación para que no guarde dos veces el mismo detalle
            if (guardando_detalle_pago_en_proceso) {
                DevExpress.ui.notify("El proceso anterior, aun no ha ternimado", 'error', 3000);
                return false;
            } else {
                guardando_detalle_pago_en_proceso = true;
            }
            SrvDocPagos.GuardarDetalle(detalle).then(function (data) {
                $("#txtdocumento_detalle_pago_Boton_" + index).hide();
                consecutivoPago = 0;
                LlenarEncabezado_DocumentoPago(data);
                txt_hgi_ConDocumento_idSeguridad = data.IdSeguridad;

                setTimeout(function () {
                    $('#txt_filtro_DocumentosPago_Detalle_Transaccion_' + (index + 1)).focus();
                    guardando_detalle_pago_en_proceso = false;
                }
					, 1000);

            }, function (response) {
                if (response.indexOf("desea crearlo") > -1) {
                    LoadSwalConfirm('error', 'Proceso', 'Documento no existe, desea crearlo?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', CrearDocumentoNuevo, detalle);
                } else {
                    ErrorGeneral(response);
                }
                guardando_detalle_pago_en_proceso = false;
            });
        } else {
            SrvDocPagos.EditarDetalle(detalle).then(function (data) {
                $("#txtdocumento_detalle_pago_Boton_" + index).hide();
                var lista_detalles_actualizados = data.detalles;
                consecutivoPago = 0;
                LlenarEncabezado_DocumentoPago(data);
                txt_hgi_Documento_pago_idSeguridad = data.IdSeguridad;
                setTimeout(function () {
                    $('#txt_filtro_DocumentosPago_Detalle_Transaccion_' + (index + 1)).focus();
                    guardando_detalle_pago_en_proceso = false;
                }
					, 1000);
            });
        }

    }

    //Crear Documento
    function CrearDocumentoNuevo(documento) {
        //console.log("Creando documento.....", documento);

        documento.StrTercero = txt_hgi_DocumentosPago_Tercero;
        documento.DatFecha = $("#TxtDocumentosPago_Fecha").dxDateBox("instance").option().value;
        documento.DatVencimiento = $("#TxtDocumentosPago_Fecha").dxDateBox("instance").option().value;
        SrvDocumentos.GuardarDesdeDetallePago(documento).then(function (data) {
            //console.log("Creo documento.....", documento);
        });
    }

    //Actualizar Documento Banco Pago
    function ActualizarDocumentoBancoPago(detalle, index) {

        detalle = {
            "IdSeguridad": detalle.IdSeguridad,
            "IntTipoRecibo": txt_hgi_DocumentosPago_Transaccion,
            "IntRecibo": $("#TxtDocumentosPago_Documento").dxNumberBox("instance").option().value,
            "IntRegistro": index,
            "IntForPago": $("#txt_filtro_DocumentosPago_Detalle_FPago_" + index).val(),//detalle.FPago,
            "StrBanco": $("#txt_filtro_DocumentosPago_Detalle_Banco_" + index).val(),//detalle.Banco,
            "StrDocumento": detalle.DocRef,
            "IntValor": detalle.Valor,
            "IntNaturaleza": $("#txt_filtro_DocumentosPago_Banco_Naturaleza_" + index).val()//detalle.N
        }
        //angular.element('#DocumentosPagoController').scope().GuardarDetallePagoDocumentoCtrl(detalle, index);		
        $rootScope.GuardarBancoPagoDocumentoCtrl(detalle, index);
    }

    $rootScope.GuardarBancoPagoDocumentoCtrl = function (detalle, index) {

        if (detalle.IdSeguridad == undefined || detalle.IdSeguridad == "") {
            //validación para que no guarde dos veces el mismo detalle
            if (guardando_banco_pago_en_proceso) {
                DevExpress.ui.notify("El proceso anterior, aun no ha ternimado", 'error', 3000);
                return false;
            } else {
                guardando_banco_pago_en_proceso = true;
            }
            $("#txtdocumento_banco_pago_Boton_" + index).hide();
            SrvDocPagos.GuardarBanco(detalle).then(function (data) {
                //$("#txtdocumento_banco_pago_Boton_" + index).hide();
                consecutivoBancoPago = 0;
                LlenarEncabezado_DocumentoPago(data);
                txt_hgi_ConDocumento_idSeguridad = data.IdSeguridad;

                setTimeout(function () {
                    $('#txt_filtro_DocumentosPago_Detalle_FPago_' + (index + 1)).focus();
                    guardando_banco_pago_en_proceso = false;
                }, 2000);

            }, function (response) {
                guardando_banco_pago_en_proceso = false;
            });
        } else {
            SrvDocPagos.EditarBanco(detalle).then(function (data) {
                //$("#txtdocumento_banco_pago_Boton_" + index).hide();
                var lista_detalles_actualizados = data.detalles;
                consecutivoBancoPago = 0;
                LlenarEncabezado_DocumentoPago(data);
                txt_hgi_Documento_pago_idSeguridad = data.IdSeguridad;
                setTimeout(function () {
                    $('#txt_filtro_DocumentosPago_Detalle_FPago_' + (index + 1)).focus();
                    guardando_banco_pago_en_proceso = false;
                }, 2000);
            });
        }

    }
    //

    //Detalle
    function documento_detalle_pago_pendiente_Por_Actualizar(index) {
        $("#txtdocumento_detalle_pago_Boton_" + index).show();
        $("#txtdocumento_detalle_pago_Boton_" + index).dxButton({ accessKey: "si" });
    }
    //Banco
    function documento_banco_pago_pendiente_Por_Actualizar(index) {
        $("#txtdocumento_banco_pago_Boton_" + index).show();
        $("#txtdocumento_banco_pago_Boton_" + index).dxButton({ accessKey: "si" });
    }

    //Carga nuevo Detalle pago en Blanco
    function CrearNuevoDetallePago(data) {
        consecutivoPago = 0;
        if (data != "") {
            data.forEach(function (d) {
                Documentos = d;
                AlmacenDocumentosPagos.push([{ type: "insert", data: Documentos }]);
            });
        }
    }

    //Carga nuevo Detalle Banco de Pago en Blanco
    function CrearNuevoBancoPago(data) {
        consecutivoPago = 0;
        if (data != "") {
            data.forEach(function (d) {
                Documentos = d;
                AlmacenDocumentosbancoPagos.push([{ type: "insert", data: Documentos }]);
            });
        }
    }




    //Campos de solo lectura para mostrar descripción
    //Detalle
    function actualizar_descripcion_campos_encabezado(registro_actual) {

        $("#PnlDescripcionDetallePago").show();
        $("#PnlDescripcionBancoPago").hide();

        var Cpto = $("#txt_filtro_DocumentosPago_Detalle_Concepto_" + registro_actual).val();
        if (Cpto != undefined) {
            $("#TxtDocumentosPago_Concepto").dxSelectBox({ value: Cpto });
        } else {
            $("#TxtDocumentosPago_Concepto").dxSelectBox({ value: "" });
        }

        var Cuenta = $("#txt_filtro_DocumentosPago_Detalle_Cuenta_" + registro_actual).val();
        if (Cuenta != undefined) {
            $("#TxtDocumentosPago_Cuenta").dxSelectBox({ value: Cuenta });
        } else {
            $("#TxtDocumentosPago_Cuenta").dxSelectBox({ value: "" });
        }

        var Tercero = $("#txt_filtro_DocumentosPago_Detalle_Tercero_" + registro_actual).val();
        if (Tercero != undefined) {
            $("#TxtDocumentosPago_Terceros").dxSelectBox({ value: Tercero });
        } else {
            $("#TxtDocumentosPago_Terceros").dxSelectBox({ value: "" });
        }
    }

    //Detalle
    function actualizar_descripcion_campos_banco(registro_actual) {
        $("#PnlDescripcionDetallePago").hide();
        $("#PnlDescripcionBancoPago").show();
        var Cuenta = $("#txt_filtro_DocumentosPago_Detalle_FPago_" + registro_actual).val();
        if (Cuenta != undefined) {
            $("#TxtDocumentosPago_FPago").dxSelectBox({ value: Cuenta });
        } else {
            $("#TxtDocumentosPago_FPago").dxSelectBox({ value: "" });
        }

        var Tercero = $("#txt_filtro_DocumentosPago_Detalle_Banco_" + registro_actual).val();
        if (Tercero != undefined) {
            $("#TxtDocumentosPago_DescBanco").dxSelectBox({ value: Tercero });
        } else {
            $("#TxtDocumentosPago_DescBanco").dxSelectBox({ value: "" });
        }
    }

    SrvPlanContable.ObtenerSinPermiso().then(function (data) {
        $("#TxtDocumentosPago_Cuenta").dxSelectBox({
            label: "Cuenta",
            dataSource: new DevExpress.data.ArrayStore({
                data: data,
                key: "Codigo"
            }),
            displayExpr: "Descripcion",
            valueExpr: "Codigo",
            value: 0,
            readOnly: true,
            placeholder: ""
        });
    });

    SrvConceptosPago.ObtenerSinPermiso().then(function (data) {
        $("#TxtDocumentosPago_Concepto").dxSelectBox({
            label: "Concepto",
            dataSource: new DevExpress.data.ArrayStore({
                data: data,
                key: "Codigo"
            }),
            displayExpr: "Descripcion",
            valueExpr: "Codigo",
            value: 0,
            readOnly: true,
            placeholder: ""
        });
    });



    SrvTerceros.ObtenerSinPermiso().then(function (data) {
        $("#TxtDocumentosPago_Terceros").dxSelectBox({
            label: "Tercero",
            dataSource: new DevExpress.data.ArrayStore({
                data: data,
                key: "Codigo"
            }),
            displayExpr: "Descripcion",
            valueExpr: "Codigo",
            value: 0,
            readOnly: true,
            placeholder: ""
        });
    });


    /////banco


    SrvFormasPago.ObtenerSinPermiso().then(function (data) {
        $("#TxtDocumentosPago_FPago").dxSelectBox({
            label: "Forma de pago",
            dataSource: new DevExpress.data.ArrayStore({
                data: data,
                key: "Codigo"
            }),
            displayExpr: "Descripcion",
            valueExpr: "Codigo",
            value: 0,
            readOnly: true,
            placeholder: ""
        });
    });


    SrvBancos.ObtenerSinPermiso().then(function (data) {
        $("#TxtDocumentosPago_DescBanco").dxSelectBox({
            label: "Banco",
            dataSource: new DevExpress.data.ArrayStore({
                data: data,
                key: "Codigo"
            }),
            displayExpr: "Descripcion",
            valueExpr: "Codigo",
            value: 0,
            readOnly: true,
            placeholder: ""
        });
    });
    //**************************************************



    /*$scope.TeclaEnterDocumentoPagosCuentaMovimientoCtrl = function (index, valor) {
        SrvPlanContable.ObtenerPorCodigoCausacion(valor, true).then(function (data) {

            if (data.CuentaMovimiento) {

                if (data.Referencia == 1) {
                    $('#txtdocumento_detalle_pago_DocRef_' + index).dxTextBox({ disabled: false });
                } else {
                    $('#txtdocumento_detalle_pago_DocRef_' + index).dxTextBox({ value: '' });
                    $('#txtdocumento_detalle_pago_DocRef_' + index).dxTextBox({ disabled: true });
                }
            } else {
                try {

                    DevExpress.ui.notify("La cuenta no es de nivel de detalle", 'error', 3000);
                    window["Set_DocumentosPago_Detalle_Cuenta_" + index]('');
                    $("#txt_filtro_DocumentosPago_Detalle_Cuenta_" + index).focus();
                } catch (e) {

                }
            }

        });
    }*/


});


//Gestionar consulta y edición
function DocumenetosPagoIrAConsulta() {
    $("#PnlGestionDocumentosPago").hide();
    $("#PnlConsultaDocumentosPago").show();
}

function DocumenetosPagoIrAGestion() {
    $("#BtnGrabarDocumentosPago").dxButton({ disabled: false });

    $("#TxtDocumentosPago_Tercero").dxLookup({ disabled: false })

    $("#PnlGestionDocumentosPago").show();
    $("#PnlConsultaDocumentosPago").hide();

    setTimeout(function () {
        //Enviamos el foco a la descripción del registro
        $("#TxtDocumentosPago_Transaccion").dxLookup("instance").focus();
    }, 500);
}


//Tecla Enter Documento Pago Documento Concepto
function TeclaEnterDocumentoPagoDocumentoConcepto(parametro, valor) {

    angular.element('#DocumentosPagoController').scope().TeclaEnterDocumentoDocumentoConceptoCtrl(parametro, valor);
}

function TeclaEnterDocumentoPagoFormaDePagoBanco(parametro, valor) {
    angular.element('#DocumentosPagoController').scope().TeclaEnterDocumentoPagoFormaDePagoBancoCtrl(parametro, valor);
}


function TeclaEnterDocumentoTransaccionMovimiento(parametro, valor) {
    angular.element('#DocumentosPagoController').scope().TeclaEnterDocumentoTransaccionMovimientoCtrl(parametro, valor);
}


/*function TeclaEnterDocumentoPagosCuenta(parametro, valor) {

    angular.element('#DocumentosPagoController').scope().TeclaEnterDocumentoPagosCuentaMovimientoCtrl(parametro, valor);
}*/

//********************************

function TeclaEnterDocumentoPagoDocumentoTercero(parametro, valor) {

    angular.element('#DocumentosPagoController').scope().TeclaEnterDocumentoPagoDocumentoTerceroCtrl(parametro, valor);
}