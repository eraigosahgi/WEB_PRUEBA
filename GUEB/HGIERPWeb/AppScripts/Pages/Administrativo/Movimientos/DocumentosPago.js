var Agregar = false;
var Editar = false;
var Eliminar = false;
var Documento_Pago_Indice = 100;
DocumentosPago_Storage = [];
var guardando_detalle_pago_en_proceso = false;
AlmacenDocumentosPagos = new DevExpress.data.ArrayStore({
	key: "IdSeguridad",
	data: DocumentosPago_Storage
});

var
Datos_DocumentosPago_Fecha,
Datos_DocumentosPago_F_Pago,
Datos_DocumentosPago_Banco,
Datos_DocumentosPago_Pago,
Datos_DocumentosPago_Diferencia,
Datos_DocumentosPago_Observaciones;



var configuracion_recibo_documento_pago = { modo_contable_empresa: "2", modo_contable_usuario: "0" };

app.controller('DocumentosPagoConsultaController', function DocumentosPagoConsultaController($scope, $rootScope, $location, SrvComboTabla, SrvDocPagos, SrvTerceros, SrvTransacciones, SrvConceptosPago, SrvPlanContable, SrvDocPagos) {
	$('#lbltituloPagina').text("Consulta de Pagos");
	$('#lblRutaPagina').text("Consulta de Pagos");

	var txtDocumento_Lista_Transacciones = "";
	var txtDocumento_Numero_Documento = "";
	var fecha_inicio = new Date().toDateString();
	var fecha_fin = new Date().toDateString();

	var now = new Date().toDateString();

	//Tercero
	SrvComboTabla.ObtenerFiltro({
		Titulo: "Tercero",
		Nombre: 'Filtro_Documento_Tercero',
		urlapi2: '/api/Terceros/Consultar?valida_permiso=false',
		urlapi3: '/api/Terceros/ConsultarPorCodigo?codigo_identificacion=',
		ValidarVacio: true,
		index: 4,
		LargoCodigo: 4,
		LargoTexto: 8,
		Campo_Seguridad: "IdSeguridad",
		EsFiltro: true
	}
	).then(function (Datos) {
		$scope.Filtro_Documento_Tercero = Datos;
	});




	$("#Documento_Consulta_FechaInicial").dxDateBox({
		value: now,
		width: '100%',
		displayFormat: "yyyy-MM-dd",
		onValueChanged: function (data) {
			fecha_inicio = new Date(data.value).toISOString();
			$("#Documento_Consulta_FechaFinal").dxDateBox({ min: fecha_inicio });
		}

	});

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



		$("#filtros_Documento_Transaccion").dxDropDownBox({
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



					$("#filtros_Documento_Transaccion").dxDropDownBox({
						buttons: [{
							name: "btnaceptar",
							location: "before",
							options: {
								icon: "check",
								type: "default",
								visible: true,
								onClick: function () {
									$("#filtros_Documento_Transaccion").dxDropDownBox("instance").close();
									$("#filtros_Documento_Transaccion").dxDropDownBox({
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
			ObtenerDocumentos(txtDocumento_Lista_Transacciones, fecha_inicio, fecha_fin, txtDocumento_Numero_Documento, txt_hgi_Filtro_Documento_Tercero);

			var filtros = {
				transacciones: (txtDocumento_Lista_Transacciones == undefined || txtDocumento_Lista_Transacciones == "") ? "" : txtDocumento_Lista_Transacciones,
				fecha_inicio: new Date(fecha_inicio).toDateString(),
				fecha_fin: new Date(fecha_fin).toDateString(),
				documento: (txtDocumento_Numero_Documento == undefined || txtDocumento_Numero_Documento == "") ? "" : txtDocumento_Numero_Documento,
				tercero: (txt_hgi_Filtro_Documento_Tercero == undefined || txt_hgi_Filtro_Documento_Tercero == "") ? "" : txt_hgi_Filtro_Documento_Tercero
			};
			var filtrojson = JSON.stringify(filtros);
			sessionStorage.setItem("Filtro_Documentos", filtrojson);
		}
	};




	//Obtener lista de documentos
	function ObtenerDocumentos(Transacciones, f_inicio, f_fin, Documento, Tercero) {
		SrvDocPagos.ObtenerGeneral(Transacciones, f_inicio, f_fin, Documento, Tercero).then(function (Documentos) {
			Eliminar = Documentos.Eliminar;
			Editar = Documentos.Editar;
			Agregar = Documentos.Ingresar;
			Documentos = Documentos.Datos;
			$("#ListagridDocumentosPago").dxDataGrid({
				"export": {
					enabled: true,
					fileName: "Documentos",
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
								ObtenerDocumentos(txtDocumento_Lista_Transacciones, fecha_inicio, fecha_fin, txtDocumento_Numero_Documento, txt_hgi_Filtro_Documento_Tercero);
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

						if (options.column.dataField == "IntPago" || options.column.dataField == "IntBanco" || options.column.dataField == "IntDiferencia") {
							if (fieldData != undefined) {
								var resultado = FormatoHgi.monto(fieldData, ptro_gen_valor_decimales);
								options.cellElement.html(resultado);
							}
						}
					} catch (err) {
					}

				},
				columns: [
				{
					caption: "Gestión",
					width: "auto",
					cellTemplate: function (container, options) {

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
										console.log(options);
										$rootScope.ConsultarDocumentoPago(options.data.IntRecibo, options.data.StrTransaccion);
										DocumenetosPagoIrAGestion();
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
						).removeClass("dx-button dx-button-normal dx-widget")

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
				{
					caption: "Pago",
					dataField: "IntPago",

				},
				{
					caption: "Banco",
					dataField: "IntBanco",

				},
				{
					caption: "Diferencia",
					dataField: "IntDiferencia",

				},

				]

				//Totales
				, summary: {
					totalItems: [
					{
						column: "IntPago",
						summaryType: "sum",
						displayFormat: "{0}",
						customizeText: function (data) {
							return FormatoHgi.monto(data.value, ptro_gen_valor_decimales);
						}
					},
					{
						column: "IntBanco",
						summaryType: "sum",
						displayFormat: "{0}",
						customizeText: function (data) {
							return FormatoHgi.monto(data.value, ptro_gen_valor_decimales);
						}
					},
					{
						column: "IntDiferencia",
						summaryType: "sum",
						displayFormat: "{0}",
						customizeText: function (data) {
							return FormatoHgi.monto(data.value, ptro_gen_valor_decimales);
						}
					},
					]
				}

			});




		});
	}

	$scope.ButtonOptionsPagoLimpiarFiltro = {
		icon: "clearformat",
		tabIndex: 6,
		onClick: function (e) {
			$("#filtros_Documento_Transaccion").dxDropDownBox({ value: "" });
			Set_Filtro_Documento_Tercero("");
			txtDocumento_Lista_Transacciones = "";
			$("#filtros_Documento_NumeroDocumento").dxNumberBox({ value: "" });
			$("#Documento_Consulta_FechaInicial").dxDateBox({ value: new Date().toDateString() });
			$("#Documento_Consulta_FechaFinal").dxDateBox({ value: new Date().toDateString() });

		},
		onInitialized: function (e) {
			setTimeout(function () {
				$('div[data-dx-button="ButtonOptionsPagoLimpiarFiltro"]').prop('title', 'Limpiar Filtros');
			}, 1000);
		}
	};

	//Eliminar Documento
	function EliminarDocumento(IdSeguridad) {
		SrvDocumentos.Eliminar(IdSeguridad).then(function (data) {
			$("#lbldocumento_existencia").text("");
			try {
				if (data != "" && data != undefined) {
					LoadSwalBasic('error', 'Proceso', data, 'btn btn-danger', 'Aceptar');
				}
			} catch (e) {
				//Se coloca esta validación ya que no siempre llega esta propiedad
			}
			ObtenerDocumentos(txtDocumento_Lista_Transacciones, fecha_inicio, fecha_fin, txtDocumento_Numero_Documento, txt_hgi_Filtro_Documento_Tercero);
		});
	}
	txt_hgi_Filtro_Documento_Tercero = "*";
	//Consulta Inicial de pagos
	ObtenerDocumentos(txtDocumento_Lista_Transacciones, fecha_inicio, fecha_fin, txtDocumento_Numero_Documento, txt_hgi_Filtro_Documento_Tercero);
});
app.controller('DocumentosPagoController', function DocumentosPagoController($scope, $rootScope, $location, SrvComboTabla, SrvDocPagos, SrvTerceros, SrvTransacciones, SrvConceptosPago, SrvPlanContable, SrvDocPagos) {


	var now = new Date().toDateString();

	$('#lbltituloPagina').text("Documentos de Pago");
	$('#lblRutaPagina').text("DocumentosPago");


	var ValidarGestionDocumentosPago = "ValidarGestionDocumentosPago";
	$("#summary_Documentos_Pago").dxValidationSummary(
	{
		validationGroup: ValidarGestionDocumentosPago
	});

	var ValidarGestionDocumentoDetallePagos = "ValidarGestionDocumentoDetallePagos";

	$("#summary_condocumento_detalle").dxValidationSummary({
		validationGroup: ValidarGestionDocumentoDetallePagos,
	});


	//Campos
	SrvComboTabla.ObtenerFiltro({
		Titulo: "Transacción",
		Nombre: 'DocumentosPago_Transaccion',
		urlapi: '/api/Transacciones/Consultar?valida_permiso=false',
		ValidarVacio: true,
		index: 20000,
		LargoCodigo: 3,
		LargoTexto: 9,
		Grupo_Validacion: ValidarGestionDocumentosPago,
		Nombre_Function: "TeclaEnterDocumentoPagosTransacciones();",
	}).then(function (Datos) {
		$scope.TxtDocumentosPago_Transaccion = Datos;
		setTimeout(function () {
			$("#txt_filtro_DocumentosPago_Transaccion").focus();
		}, 500)
	});

	$("#TxtDocumentosPago_Documento").dxNumberBox({
		tabIndex: 0,
		name: "Documento",
		inputAttr: {
			id: "TxtDocumentosPago_Documento_Cursor"
		},
		onKeyDown: function (data) {
			if (data.event.key == "Enter") {
				$rootScope.ConsultarDocumentoPago($("#TxtDocumentosPago_Documento").dxNumberBox("instance").option().value, txt_hgi_DocumentosPago_Transaccion);
			}
		}

	});


	SrvComboTabla.ObtenerFiltro({
		Titulo: "Tercero",
		Nombre: 'DocumentosPago_Tercero',
		urlapi2: '/api/Terceros/Consultar?valida_permiso=false',
		urlapi3: '/api/Terceros/ConsultarPorCodigo?codigo_identificacion=',
		ValidarVacio: true,
		index: 20001,
		LargoCodigo: 5,
		LargoTexto: 7,
		Grupo_Validacion: ValidarGestionDocumentosPago
	}).then(function (Datos) {
		$scope.TxtDocumentosPago_Tercero = Datos;
	})



	$("#TxtDocumentosPago_Fecha").dxDateBox({
		tabIndex: 20002,
		type: "date",
		displayFormat: "yyyy-MM-dd",
		value: new Date(now).toDateString()
	});


	$("#TxtDocumentosPago_F_Pago").dxDateBox({
		tabIndex: 20003,
		type: "date",
		displayFormat: "yyyy-MM-dd",
		value: new Date(now).toDateString()
	});



	$("#BtnGrabarDocumentosPago").dxButton({
		icon: "save",
		text: "Grabar",
		type: "success",
		tabIndex: 20004,
		validationGroup: ValidarGestionDocumentosPago,
		onClick: function (e) {
			var result = e.validationGroup.validate();
			if (result.isValid) {
				GuardarEncabezado();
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
	})


	$("#BtnAnularDocumentosPago").dxButton({
		tabIndex: 14,
		icon: "cut",
		text: "Anular",
		type: "danger",
		//onClick: function (e) {
		//    $("#PnlgridBancos").show();
		//    $("#PnlGestionBancos").hide();
		//}
	})


	$("#BtnImprimirDocumentosPago").dxButton({
		tabIndex: 14,
		icon: "print",
		text: "Imprimir",
		type: "default",
		//onClick: function (e) {
		//    $("#PnlgridBancos").show();
		//    $("#PnlGestionBancos").hide();
		//}
	})



	/*Campos después de las grids*/

	SrvComboTabla.ObtenerFiltro({
		Titulo: "Concepto",
		Nombre: 'DocumentosPago_Concepto',
		urlapi: '/api/ConceptosPago/Consultar?valida_permiso=false',
		ValidarVacio: true,
		index: 6,
		LargoCodigo: 12,
		LargoTexto: 0,
		Ocultar_Lista: true,
	}
).then(function (Datos) {
	$scope.TxtDocumentosPago_Concepto = Datos;
});


	SrvComboTabla.ObtenerFiltro({
		Titulo: "Cuenta",
		Nombre: 'DocumentosPago_Cuenta',
		urlapi: '/api/PlanContable/Consultar?valida_permiso=false',
		ValidarVacio: true,
		index: 7,
		LargoCodigo: 12,
		LargoTexto: 0,
		Ocultar_Lista: true,
	}
        ).then(function (Datos) {
        	$scope.TxtDocumentosPago_Cuenta = Datos;
        });


	SrvComboTabla.ObtenerFiltro({
		Titulo: "Tercero",
		Nombre: 'DocumentosPago_Terceros',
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
		tabIndex: 12,
		placeholder: 'Observaciones',
		name: "DocumentosPago_Observaciones",
		onValueChanged: function (data) {
			Datos_DocumentosPago_Observaciones = data.value;
		}
	});




	/*GRIDS*/




	//Cargar Grid Cartera
	$("#gridCartera").dxDataGrid({
		dataSource: {
			store: DocumentosPago_Storage,
			reshapeOnPush: true
		},
		scrolling: {
			mode: 'infinite'
		},
		selection: {
			mode: "multiple"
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
			} catch (err) {
			}

		},
		columns: [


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
			caption: "Tipo",
			dataField: "Cuota",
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

		}, {
			caption: "Referencia",
			dataField: "Referencia",
		}, {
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
		}


		]
	});






	//Cargar Grid Movimiento Bancario
	$("#gridMovimiento_Bancario").dxDataGrid({
		dataSource: {
			store: DocumentosPago_Storage,
			reshapeOnPush: true
		},
		scrolling: {
			mode: 'infinite'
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
			} catch (err) {
			}

		},
		columns: [


        {
        	caption: "Forma de Pago",
        	dataField: "FPago"
        },
        {

        	dataField: "Banco",
        	caption: "Banco",
        },
        {
        	caption: "Documento Referencia",
        	dataField: "DocRef"

        },
        {
        	caption: "Valor",
        	dataField: "Valor",
        },
        {
        	caption: "Naturaleza",
        	dataField: "N",
        }

		]
	});

	//Consulta de Documento
	$rootScope.ConsultarDocumentoPago = function (documento, transaccion) {

		$rootScope.LimpiarDocumentoPago();

		//$('#TxtDocumentosPago_Documento').dxNumberBox("instance").option().value

		if (transaccion == undefined || transaccion == "") {
			DevExpress.ui.notify("Debe seleccionar la transaccion", 'error', 3000);
			return false;
		}
		if (documento == "") {
			DevExpress.ui.notify("Debe ingresar el numero del documento", 'error', 3000);
			return false;
		}
		SrvDocPagos.ObtenerPorDocumento(transaccion, documento).then(function (data) {
			LlenarEncabezado_Documento(data);
			LlenarCartera_Documento(data.cartera);
		});


	}

	function LlenarEncabezado_Documento(doc) {
		Set_DocumentosPago_Transaccion(doc.IntTipoRecibo);
		Set_DocumentosPago_Tercero(doc.StrTercero);
		$("#TxtDocumentosPago_Fecha").dxDateBox({ value: doc.DatFecha });
		$("#TxtDocumentosPago_F_Pago").dxDateBox({ value: doc.DatFechaPago });
		$("#TxtDocumentosPago_Documento").dxNumberBox({ value: doc.IntRecibo });
		$("#TxtDocumentosPago_Diferencia").dxNumberBox({ value: doc.IntDiferencia });
		$("#TxtDocumentosPago_Pago").dxNumberBox({ value: doc.IntPago });
		$("#TxtDocumentosPago_Observaciones").dxTextArea({ value: doc.StrObservaciones });
		$("#TxtDocumentosPago_Banco").dxNumberBox({ value: doc.IntBanco });

		LlenarCartera_Documento(doc.cartera);
		LlenarDetalle_Documento(doc);
		LlenarBanco_Documento(doc.banco);

		if (doc.IntDiferencia != 0) {
			$("#TxtDocumentosPago_Diferencia").dxNumberBox({
				readOnly: true,
				inputAttr: {
					style: "background-color: red; color:white; text-align:right;"
				}
			});
		}
	}

	function LlenarCartera_Documento(cartera) {
		$("#gridCartera").dxDataGrid({ dataSource: cartera });
	}

	function LlenarDetalle_Documento(det) {
		//$("#gridDocumentos_DetallePago").dxDataGrid({ dataSource: det });
		ConsultarDocumentosDetallePago(det);
	}

	function LlenarBanco_Documento(banco) {
		$("#gridMovimiento_Bancario").dxDataGrid({ dataSource: banco });
	}

	$rootScope.LimpiarDocumentoPago = function () {
		Set_DocumentosPago_Transaccion("");
		Set_DocumentosPago_Tercero("");
		$("#TxtDocumentosPago_Fecha").dxDateBox({ value: now });
		$("#TxtDocumentosPago_F_Pago").dxDateBox({ value: now });
		$("#TxtDocumentosPago_Documento").dxNumberBox({ value: "" });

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
		consecutivo_transaccion = "";

	}


	//Guarda Encabezado del documento
	GuardarEncabezado = function () {


		if (documento_maneja_consecutivo == false) {
			txt_hgi_Documento = $("#txtDocumento").val();
		}

		var ObjDocumento = ({
			IdSeguridad: txt_hgi_Documento_pago_idSeguridad,
			IntTipoRecibo: txt_hgi_DocumentosPago_Transaccion,
			StrTercero: txt_hgi_DocumentosPago_Tercero,
			IntRecibo: $("#TxtDocumentosPago_Documento").dxNumberBox("instance").option().value,
			DatFecha: $("#TxtDocumentosPago_Fecha").dxDateBox("instance").option().value,
			DatFechaPago: $("#TxtDocumentosPago_F_Pago").dxDateBox("instance").option().value,
		});

		if (txt_hgi_Documento_pago_idSeguridad == "" || txt_hgi_Documento_pago_idSeguridad == undefined) {
			SrvDocPagos.Guardar(ObjDocumento).then(function (data) {
				DevExpress.ui.notify("Documento guardado con exito", 'success', 3000);
				LlenarEncabezado_Documento(data);
				//$("#txtDocumento").val(data.IntDocumento);
				//txt_hgi_Documento = data.IntDocumento;
				txt_hgi_Documento_pago_idSeguridad = data.IdSeguridad;
				//ConsultarDetalleProductos(data);
				setTimeout(function () {
					$('input[accesskey="codigo_Tr"]:last').focus();
				}
					, 500);
			});
		} else {
			if (txt_hgi_Documento == "" || txt_hgi_Documento == undefined) {
				DevExpress.ui.notify("Documento invalido", 'error', 6000);
			} else {
				SrvDocPagos.Editar(ObjDocumento).then(function (data) {
					DevExpress.ui.notify("Documento actualizado con exito", 'success', 3000);
					DevExpress.ui.notify("Documento guardado con exito", 'success', 3000);
					LlenarEncabezado_Documento(data);
					//$("#txtDocumento").val(data.IntDocumento);
					//txt_hgi_Documento = data.IntDocumento;
					txt_hgi_Documento_pago_idSeguridad = data.IdSeguridad;
					//ConsultarDetalleProductos(data);
					setTimeout(function () {
						$('input[accesskey="codigo_Tr"]:last').focus();
					}
						, 500);
				});
			}
		}
	}

	var consecutivo_transaccion = "";

	$scope.TeclaEnterDocumentoPagosTransaccionesCtrl = function () {

		SrvDocPagos.ConsultarPagoConsecutivo(txt_hgi_DocumentosPago_Transaccion).then(function (consecutivo) {
			$("#lbl_documento_pago_ultimo_documento").text(consecutivo);
			consecutivo_transaccion = consecutivo;
		});

	}

	$scope.AsignarUltimoDocumento = function () {
		$("#TxtDocumentosPago_Documento").dxNumberBox({ value: consecutivo_transaccion });
		$("#TxtDocumentosPago_Documento_Cursor").focus();
	}


	//Cargar Grid Documentos Pago
	//$("#gridDocumentos_DetallePago").dxDataGrid({
	//	dataSource: {
	//		store: DocumentosPago_Storage,
	//		reshapeOnPush: true
	//	},
	//	onCellPrepared: function (options) {
	//		var fieldData = options.value,
	//			fieldHtml = "";
	//		try {

	//			if (options.column.dataField == "Valor" || options.column.dataField == "Base" || options.column.dataField == "Base2") {
	//				if (fieldData != undefined) {
	//					var resultado = FormatoHgi.monto(fieldData, ptro_gen_valor_decimales);
	//					options.cellElement.html(resultado);
	//				}
	//			}
	//		} catch (err) {
	//		}

	//	},
	//	scrolling: {
	//		mode: 'infinite'
	//	},
	//	columns: [


	//    {
	//    	dataField: "StridSeguridad",
	//    	caption: "Transacción",
	//    },
	//    {
	//    	caption: "Tr",
	//    	dataField: "Tr",
	//    },
	//    {
	//    	caption: "Doc",
	//    	dataField: "Doc",
	//    },
	//    {
	//    	caption: "Tipo",
	//    	dataField: "Tipo",
	//    },
	//    {
	//    	caption: "Grupo",
	//    	dataField: "Grupo",

	//    }
	//	, {
	//		caption: "Cpto",
	//		dataField: "Cpto",
	//	}, {
	//		caption: "Cuenta",
	//		dataField: "Cuenta",
	//	}, {
	//		caption: "CtaPCGA",
	//		dataField: "CtaPCGA",
	//	}, {
	//		caption: "N",
	//		dataField: "N",
	//	}
	//	, {
	//		caption: "Tercero",
	//		dataField: "Tercero",
	//	}, {
	//		caption: "DocRef",
	//		dataField: "DocRef",
	//	}, {
	//		caption: "Valor",
	//		dataField: "Valor",
	//	}, {
	//		caption: "Base",
	//		dataField: "Base",
	//	}, {
	//		caption: "Base2",
	//		dataField: "Base2",
	//	}, {
	//		caption: "Detalle",
	//		dataField: "Detalle",
	//	}
	//	]
	//});

	function ConsultarDocumentosDetallePago(data) {
		if (data == undefined || data == "") {
			documento_detalle_pago = detalle_comprobante_en_blanco.detalles;
		} else {
			documento_detalle_pago = data.detalles;
		}
		AlmacenDocumentosPagos = new DevExpress.data.ArrayStore({
			key: "IdSeguridad",
			data: documento_detalle_pago
		});

		consecutivoPago = 0;
		$("#gridDocumentos_DetallePago").dxDataGrid({
			dataSource: {
				store: AlmacenDocumentosPagos,
				reshapeOnPush: true
			},
			columnFixing: {
				enabled: true
			},
			focusedRowEnabled: true,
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
							var datos = $("#txtdocumento_detalle_pago_Boton_" + registro_anterior);
							if (datos[0].accessKey == "si") {
								ActualizarDocumentoDetallePago(e.rows[e.prevRowIndex].data, registro_anterior);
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

				//JAFM RefrescarComprobanteContable(documento_detalle_pago);
			},
			allowColumnResizing: true,
			columns: [
			//Consecutivo
			{

				width: "auto",
				visible: true,
				allowFiltering: false,
				allowSorting: false,
				cellTemplate: function (container, options) {
					consecutivoPago = (options.row.rowIndex + 1);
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
				visible: true,
				allowColumnResizing: false,
				cellTemplate: function (container, options) {
					$('<hidden>')
						.append($('<hidden  id="txtIdSeguridad_' + consecutivoPago + '">' + options.data.IdSeguridad + '</hidden>'))
						.appendTo(container);
				},
			},
			//Transacción 
			{
				caption: "Tr",
				dataField: "Tr",
				//fixed: true,
				width: "160px",
				allowFiltering: false,
				allowSorting: false,
				disabled: !data.habilitar_documento,
				cellTemplate: function (container, options) {
					Documento_Pago_Indice++;
					$('<div id="txtdocumento_detalle_pago_Tr_' + consecutivoPago + '"></div>').dxTextBox({
						value: options.data.Tr,
						name: "txtdocumento_detalle_pago_Tr_" + consecutivoPago,
						disabled: !data.habilitar_documento,
						inputAttr: {
							id: "txtdocumento_detalle_pago_Tr_cursor_" + consecutivoPago,
						},
						tabIndex: Documento_Pago_Indice,
						accessKey: "codigo_Tr",
						format: {
							type: "fixedPoint",
							precision: ptro_gen_cantidad_decimales
						},
						onValueChanged: function (data) {
							indice = options.row.rowIndex + 1;
							detalle = options.data;
							detalle.Tr = data.value;
							ValidarConDocumentoTercero(indice);
							//if ($('#txtdocumento_detalle_pago_Descripcion_Tercero_' + indice).text() != "") {
							documento_detalle_pago_pendiente_Por_Actualizar(options.row.rowIndex + 1);
							//}
						},
						onFocusOut: function (data) {
							if ($('#txtdocumento_detalle_pago_Descripcion_Tercero_' + (options.row.rowIndex + 1)).text() == "" || $('#txtdocumento_detalle_pago_Descripcion_Tercero_' + (options.row.rowIndex + 1)).text() == undefined) {
								documento_idControlidPago = options.row.rowIndex + 1;
								ValidarConDocumentoTercero(options.row.rowIndex + 1);
							}

						},
						onKeyDown: function (data) {

							if (data.event.key == "F4") {
								documento_idControlidPago = options.row.rowIndex + 1;
								documento_detalle_pago_activo = options.data;
								AbrirModalConDocumentoDetalleTerceros(options.row.rowIndex + 1, "");
							}
							if (data.event.key == "Enter") {
								irAlSiguienteCampoConDocumento("Tercero", $("#txtdocumento_detalle_pago_CuentaContable_cursor_" + (options.row.rowIndex + 1)).val(), (options.row.rowIndex + 1));
							}
						},
						buttons: [{
							name: "BtnDocumento_Detalle_Cuenta_" + consecutivoPago,
							location: "after",
							options: {
								icon: "search",
								onClick: function () {
									documento_idControlidPago = options.row.rowIndex + 1;
									AbrirModalConDocumentoDetalleTerceros(options.row.rowIndex + 1, "Boton");
								}
							}
						}]


					}).dxValidator({
						validationGroup: "ValidarGestionDocumentoDetallePagos_" + consecutivoPago,
						validationRules: [
						{
							type: "required",
							min: configuracion_transaccion_documento.det_Debito_minima,
							message: "La Debito minima es " + configuracion_transaccion_documento.det_Debito_minima
						},
							{
								type: "stringLength",
								max: 50,
								message: "Cuenta invalido"
							}]
					}).appendTo(container);
				}
			},
			//Documento
			{
				caption: "Doc",
				dataField: "Doc",
				//fixed: true,
				width: "100px",
				visible: true,
				allowFiltering: false,
				allowSorting: false,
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
						onKeyDown: function (data) {
							if (data.event.key == "Enter") {
								irAlSiguienteCampoConDocumento("Detalle", $("#txtdocumento_detalle_pago_CuentaContable_cursor_" + (options.row.rowIndex + 1)).val(), (options.row.rowIndex + 1));
							}
						}


					}).appendTo(container);
				}
			},
			//Concepto
			{
				caption: "Concepto",
				dataField: "Cpto",
				//fixed: true,
				width: "160px",
				allowFiltering: false,
				allowSorting: false,
				disabled: !data.habilitar_documento,
				cellTemplate: function (container, options) {
					Documento_Pago_Indice++;
					$('<div id="txtdocumento_detalle_pago_Cpto_' + consecutivoPago + '"></div>').dxTextBox({
						value: options.data.Cpto,
						name: "txtdocumento_detalle_pago_Cpto_" + consecutivoPago,
						disabled: !data.habilitar_documento,
						inputAttr: {
							id: "txtdocumento_detalle_pago_Cpto_cursor_" + consecutivoPago,
						},
						tabIndex: Documento_Pago_Indice,
						accessKey: "codigo_Cpto",
						format: {
							type: "fixedPoint",
							precision: ptro_gen_cantidad_decimales
						},
						onValueChanged: function (data) {
							indice = options.row.rowIndex + 1;
							detalle = options.data;
							detalle.Cpto = data.value;
							ValidarConDocumentoTercero(indice);
							//if ($('#txtdocumento_detalle_pago_Descripcion_Tercero_' + indice).text() != "") {
							documento_detalle_pago_pendiente_Por_Actualizar(options.row.rowIndex + 1);
							//}
						},
						onFocusOut: function (data) {
							if ($('#txtdocumento_detalle_pago_Descripcion_Tercero_' + (options.row.rowIndex + 1)).text() == "" || $('#txtdocumento_detalle_pago_Descripcion_Tercero_' + (options.row.rowIndex + 1)).text() == undefined) {
								documento_idControlidPago = options.row.rowIndex + 1;
								ValidarConDocumentoTercero(options.row.rowIndex + 1);
							}

						},
						onKeyDown: function (data) {

							if (data.event.key == "F4") {
								documento_idControlidPago = options.row.rowIndex + 1;
								documento_detalle_pago_activo = options.data;
								AbrirModalConDocumentoDetalleTerceros(options.row.rowIndex + 1, "");
							}
							if (data.event.key == "Enter") {
								irAlSiguienteCampoConDocumento("Tercero", $("#txtdocumento_detalle_pago_CuentaContable_cursor_" + (options.row.rowIndex + 1)).val(), (options.row.rowIndex + 1));
							}
						},
						buttons: [{
							name: "BtnDocumento_Detalle_Cuenta_" + consecutivoPago,
							location: "after",
							options: {
								icon: "search",
								onClick: function () {
									documento_idControlidPago = options.row.rowIndex + 1;
									AbrirModalConDocumentoDetalleTerceros(options.row.rowIndex + 1, "Boton");
								}
							}
						}]


					}).dxValidator({
						validationGroup: "ValidarGestionDocumentoDetallePagos_" + consecutivoPago,
						validationRules: [
						{
							type: "required",
							min: configuracion_transaccion_documento.det_Debito_minima,
							message: "La Debito minima es " + configuracion_transaccion_documento.det_Debito_minima
						},
							{
								type: "stringLength",
								max: 50,
								message: "Cuenta invalido"
							}]
					}).appendTo(container);
				}
			},
			//Cuenta 
			{
				caption: "Cuenta",
				dataField: (configuracion_recibo_documento_pago.modo_contable_usuario == "0") ? "StrCuentaPCGA" : "StrCuentaNIIF",
				width: "160px",
				allowFiltering: false,
				allowSorting: false,
				disabled: !data.habilitar_documento,
				cellTemplate: function (container, options) {
					Documento_Pago_Indice++;
					$('<div id="txtdocumento_detalle_pago_Cuenta_' + consecutivoPago + '"></div>').dxTextBox({
						value: (configuracion_recibo_documento_pago.modo_contable_usuario == "") ? options.data.StrCuentaPCGA : options.data.StrCuentaNIIF,
						name: "txtdocumento_detalle_pago_Cuenta_" + consecutivoPago,
						disabled: !data.habilitar_documento,
						inputAttr: {
							id: "txtdocumento_detalle_pago_Cuenta_cursor_" + consecutivoPago,
						},
						tabIndex: Documento_Pago_Indice,
						accessKey: "codigo_Cuenta",
						format: {
							type: "fixedPoint",
							precision: ptro_gen_cantidad_decimales
						},
						onValueChanged: function (data) {
							indice = options.row.rowIndex + 1;
							detalle = options.data;
							(configuracion_recibo_documento_pago.modo_contable_usuario == "0") ? detalle.StrCuentaPCGA = data.value : detalle.StrCuentaNIIF = data.value;
							ValidarConDocumentoCodigoCuenta(indice);
							if ($('#txtdocumento_detalle_pago_Cuenta_cursor_' + indice).val() != "") {
								//ActualizarDocumentoDetallePago(detalle);
								documento_detalle_pago_pendiente_Por_Actualizar(options.row.rowIndex + 1);
							}
						},
						onFocusOut: function (data) {
							//	if ($('#txtdocumento_detalle_pago_CuentaContable_cursor_' + (options.row.rowIndex + 1)).val() != "" && $('#txtdocumento_detalle_pago_CuentaContable_cursor_' + (options.row.rowIndex + 1)).val() != undefined) {
							documento_idControlidPago = (options.row.rowIndex + 1);
							//Obtener_F4_PlanContable($('#txtdocumento_detalle_pago_CuentaContable_cursor_' + (options.row.rowIndex + 1)).val());
							ValidarConDocumentoCodigoCuenta(options.row.rowIndex + 1);
							//}

						},
						onKeyDown: function (data) {
							if (data.event.key == "F4") {
								documento_detalle_pago_activo = options.data;
								AbrirModalConDocumentoDetallePlanContable(options.row.rowIndex + 1, "");
							}
							if (data.event.key == "Enter") {
								documento_idControlidPago = (options.row.rowIndex + 1);
								//Obtener_F4_PlanContable($('#txtdocumento_detalle_pago_CuentaContable_cursor_' + (options.row.rowIndex + 1)).val());
							}


						},
						buttons: [{
							name: "BtnDocumento_Detalle_Cuenta_" + consecutivoPago,
							location: "after",
							options: {
								icon: "search",
								onClick: function () {
									AbrirModalConDocumentoDetallePlanContable(options.row.rowIndex + 1, "Boton");
								}
							}
						}]


					}).dxValidator({
						validationGroup: "ValidarGestionDocumentoDetallePagos_" + consecutivoPago,
						validationRules: [
						{
							type: "required",
							message: "La cuenta es requerida "
						},
						]
					}).appendTo(container);
				}
			},
			//Cuenta EQ
			{
				caption: (configuracion_recibo_documento_pago.modo_contable_usuario == "0") ? "Cuenta NIIF" : "Cuenta PCGA",
				dataField: (configuracion_recibo_documento_pago.modo_contable_usuario == "0") ? "StrCuentaNIIF" : "StrCuentaPCGA",
				width: "160px",
				visible: (configuracion_recibo_documento_pago.modo_contable_empresa == "2") ? true : false,
				allowFiltering: false,
				allowSorting: false,
				disabled: !data.habilitar_documento,
				cellTemplate: function (container, options) {
					Documento_Pago_Indice++;
					$('<div id="txtdocumento_detalle_pago_CuentaEQ_' + consecutivoPago + '"></div>').dxTextBox({
						value: (configuracion_recibo_documento_pago.modo_contable_usuario == "") ? options.data.StrCuentaNIIF : options.data.StrCuentaPCGA,
						name: "txtdocumento_detalle_pago_CuentaEQ_" + consecutivoPago,
						disabled: !data.habilitar_documento,
						inputAttr: {
							id: "txtdocumento_detalle_pago_CuentaEQ_cursor_" + consecutivoPago,
						},
						tabIndex: Documento_Pago_Indice,
						accessKey: "codigo_CuentaEQ",
						format: {
							type: "fixedPoint",
							precision: ptro_gen_cantidad_decimales
						},
						onValueChanged: function (data) {
							indice = options.row.rowIndex + 1;
							detalle = options.data;
							(configuracion_recibo_documento_pago.modo_contable_usuario == "0") ? detalle.StrCuentaNIIF = data.value : detalle.StrCuentaPCGA = data.value;
							//ValidarConDocumentoCodigoCuenta(indice);
							if ($('#txtdocumento_detalle_pago_CuentaEQ_cursor_' + indice).val() != "") {
								//ActualizarDocumentoDetallePago(detalle);
								documento_detalle_pago_pendiente_Por_Actualizar(options.row.rowIndex + 1);
							}
						},
						onFocusOut: function (data) {
							if ($('#txtdocumento_detalle_pago_CuentaEQ_cursor_' + (options.row.rowIndex + 1)).val() != "" && $('#txtdocumento_detalle_pago_CuentaEQ_cursor_' + (options.row.rowIndex + 1)).val() != undefined) {
								documento_idControlidPago = (options.row.rowIndex + 1);
								Obtener_F4_PlanContableEquivalente($('#txtdocumento_detalle_pago_CuentaEQ_cursor_' + (options.row.rowIndex + 1)).val());
							}

						},
						onKeyDown: function (data) {
							if (data.event.key == "F4") {
								documento_detalle_pago_activo = options.data;
								AbrirModalConDocumentoDetallePlanContableEquivalente(options.row.rowIndex + 1, "");
							}
							if (data.event.key == "Enter") {
								documento_idControlidPago = (options.row.rowIndex + 1);
								Obtener_F4_PlanContableEquivalente($('#txtdocumento_detalle_pago_CuentaEQ_cursor_' + (options.row.rowIndex + 1)).val());
							}


						},
						buttons: [{
							name: "BtnDocumento_Detalle_Cuenta_" + consecutivoPago,
							location: "after",
							options: {
								icon: "search",
								onClick: function () {
									AbrirModalConDocumentoDetallePlanContableEquivalente(options.row.rowIndex + 1, "Boton");
								}
							}
						}]


					}).dxValidator({
						validationGroup: "ValidarGestionDocumentoDetallePagos_" + consecutivoPago,
						validationRules: [
						{
							type: "required",
							message: "La Cuenta Equivalente es requerida "
						},
						 {
						 	type: "stringLength",
						 	max: 50,
						 	message: "Cuenta invalido"
						 }]
					}).appendTo(container);
				}
			},
			//Naturaleza
			{
				caption: "Naturaleza",
				dataField: "N",
				width: "100px",
				allowFiltering: false,
				allowSorting: false,
				disabled: !data.habilitar_documento,
				cellTemplate: function (container, options) {
					Documento_Pago_Indice++;
					$('<div id="txtdocumento_detalle_pago_N_' + consecutivoPago + '"></div>').dxTextBox({
						value: options.data.N,
						name: "txtdocumento_detalle_pago_N_" + consecutivoPago,
						disabled: !data.habilitar_documento,
						inputAttr: {
							id: "txtdocumento_detalle_pago_N_cursor_" + consecutivoPago,
						},
						tabIndex: Documento_Pago_Indice,
						accessKey: "codigo_N",
						format: {
							type: "fixedPoint",
							precision: ptro_gen_cantidad_decimales
						},
						onValueChanged: function (data) {
							indice = options.row.rowIndex + 1;
							detalle = options.data;
							detalle.N = data.value;
							//JAFM ValidarConDocumentoN(indice);
							//if ($('#txtdocumento_detalle_pago_Descripcion_N_' + indice).text() != "") {
							documento_detalle_pago_pendiente_Por_Actualizar(options.row.rowIndex + 1);
							//}
						},
						onFocusOut: function (data) {
							if ($('#txtdocumento_detalle_pago_Descripcion_N_' + (options.row.rowIndex + 1)).text() == "" || $('#txtdocumento_detalle_pago_Descripcion_Tercero_' + (options.row.rowIndex + 1)).text() == undefined) {
								documento_idControlidPago = options.row.rowIndex + 1;
								//JAFM ValidarConDocumentoN(options.row.rowIndex + 1);
							}

						},
						onKeyDown: function (data) {

							if (data.event.key == "F4") {
								documento_idControlidPago = options.row.rowIndex + 1;
								documento_detalle_pago_activo = options.data;
								AbrirModalConDocumentoDetalleN(options.row.rowIndex + 1, "");
							}
							if (data.event.key == "Enter") {
								irAlSiguienteCampoConDocumento("N", $("#txtdocumento_detalle_pago_CuentaContable_cursor_" + (options.row.rowIndex + 1)).val(), (options.row.rowIndex + 1));
							}
						},
						buttons: [{
							name: "BtnDocumento_Detalle_Cuenta_" + consecutivoPago,
							location: "after",
							options: {
								icon: "search",
								onClick: function () {
									documento_idControlidPago = options.row.rowIndex + 1;
									AbrirModalConDocumentoDetalleN(options.row.rowIndex + 1, "Boton");
								}
							}
						}]


					}).dxValidator({
						validationGroup: "ValidarGestionDocumentoDetallePagos_" + consecutivoPago,
						validationRules: [
						{
							type: "required",
							min: configuracion_transaccion_documento.det_Debito_minima,
							message: "La Debito minima es " + configuracion_transaccion_documento.det_Debito_minima
						},
							{
								type: "stringLength",
								max: 50,
								message: "Cuenta invalido"
							}]
					}).appendTo(container);
				}
			},
			//Tercero
			{
				caption: "Tercero",
				dataField: "Tercero",
				width: "160px",
				allowFiltering: false,
				allowSorting: false,
				disabled: !data.habilitar_documento,
				cellTemplate: function (container, options) {
					Documento_Pago_Indice++;
					$('<div id="txtdocumento_detalle_pago_Tercero_' + consecutivoPago + '"></div>').dxTextBox({
						value: options.data.Tercero,
						name: "txtdocumento_detalle_pago_Tercero_" + consecutivoPago,
						disabled: !data.habilitar_documento,
						inputAttr: {
							id: "txtdocumento_detalle_pago_Tercero_cursor_" + consecutivoPago,
						},
						tabIndex: Documento_Pago_Indice,
						accessKey: "codigo_Tercero",
						format: {
							type: "fixedPoint",
							precision: ptro_gen_cantidad_decimales
						},
						onValueChanged: function (data) {
							indice = options.row.rowIndex + 1;
							detalle = options.data;
							detalle.Tercero = data.value;
							//JAFM ValidarConDocumentoTercero(indice);
							//if ($('#txtdocumento_detalle_pago_Descripcion_Tercero_' + indice).text() != "") {
							documento_detalle_pago_pendiente_Por_Actualizar(options.row.rowIndex + 1);
							//}
						},
						onFocusOut: function (data) {
							if ($('#txtdocumento_detalle_pago_Descripcion_Tercero_' + (options.row.rowIndex + 1)).text() == "" || $('#txtdocumento_detalle_pago_Descripcion_Tercero_' + (options.row.rowIndex + 1)).text() == undefined) {
								documento_idControlidPago = options.row.rowIndex + 1;
								//JAFM ValidarConDocumentoTercero(options.row.rowIndex + 1);
							}

						},
						onKeyDown: function (data) {

							if (data.event.key == "F4") {
								documento_idControlidPago = options.row.rowIndex + 1;
								documento_detalle_pago_activo = options.data;
								AbrirModalConDocumentoDetalleTerceros(options.row.rowIndex + 1, "");
							}
							if (data.event.key == "Enter") {
								irAlSiguienteCampoConDocumento("Tercero", $("#txtdocumento_detalle_pago_CuentaContable_cursor_" + (options.row.rowIndex + 1)).val(), (options.row.rowIndex + 1));
							}
						},
						buttons: [{
							name: "BtnDocumento_Detalle_Cuenta_" + consecutivoPago,
							location: "after",
							options: {
								icon: "search",
								onClick: function () {
									documento_idControlidPago = options.row.rowIndex + 1;
									AbrirModalConDocumentoDetalleTerceros(options.row.rowIndex + 1, "Boton");
								}
							}
						}]


					}).dxValidator({
						validationGroup: "ValidarGestionDocumentoDetallePagos_" + consecutivoPago,
						validationRules: [
						{
							type: "required",
							min: configuracion_transaccion_documento.det_Debito_minima,
							message: "La Debito minima es " + configuracion_transaccion_documento.det_Debito_minima
						},
							{
								type: "stringLength",
								max: 50,
								message: "Cuenta invalido"
							}]
					}).appendTo(container);
				}
			},
			//Documento Referencia
			{
				caption: "DocRef",
				dataField: "DocRef",
				width: "100px",
			},
			//Valor
			{
				caption: "Valor",
				dataField: "Valor",
				width: "160px",
				allowFiltering: false,
				allowSorting: false,
				disabled: !data.habilitar_documento,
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
							detalle = options.data;
							detalle.Valor = data.value;
							documento_detalle_pago_pendiente_Por_Actualizar(options.row.rowIndex + 1);
						},
						onFocusOut: function (data) {
							if (options.value != data.component._parsedValue) {
								detalle = options.data;
								detalle.Valor = data.component._parsedValue;
								options.value = data.component._parsedValue;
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
			//Base
			{
				caption: "Base",
				dataField: "Base",
				width: "100px",
			},
			//Base2
			{
				caption: "Base2",
				dataField: "Base2",
				width: "100px",
			},
			//Detalle
			{
				caption: "Detalle",
				dataField: "Detalle",
				width: "260px",
				visible: true,
				allowFiltering: false,
				allowSorting: false,
				cellTemplate: function (container, options) {
					Documento_Pago_Indice++;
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
							if (data.event.key == "Enter") {
								irAlSiguienteCampoConDocumento("Detalle", $("#txtdocumento_detalle_pago_CuentaContable_cursor_" + (options.row.rowIndex + 1)).val(), (options.row.rowIndex + 1));
							}
						}


					}).appendTo(container);
				}
			},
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
									var cuenta = (configuracion_recibo_documento_pago.modo_contable_usuario == "0") ? options.data.StrCuentaPCGA : options.data.StrCuentaNIIF;

									LoadSwalConfirm('error', 'Proceso', '¿Desea eliminar el registro ' + cuenta + '?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', EliminarConDetalle, options.data.IdSeguridad);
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
					//Documento_Pago_Indice++;
					$("<div id='txtdocumento_detalle_pago_Boton_" + consecutivoPago + "' style='display:none;'></div>").dxButton({
						icon: "check",
						type: "success",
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
								//if (options.data.IdSeguridad == "" || options.data.IdSeguridad == undefined) {
								//	$scope.GuardarDetallePagoDocumentoCtrl(detalle, (options.row.rowIndex + 1));
								//	//$("#txtdocumento_detalle_pago_Boton_" + (options.row.rowIndex + 1)).hide();
								//} else {
								ActualizarDocumentoDetallePago(options.data, (options.row.rowIndex + 1));
								//}
							} else {
								DevExpress.ui.notify("Debe validar los campos que estan en color rojo para poder guardar", 'error', 3000);
							}

						},
						onContentReady: function (e) {

							setTimeout(function () {
								$("#txtdocumento_detalle_pago_Boton_" + (options.row.rowIndex + 1)).hide();
							}
							, 200);

						}
					}).appendTo(container);
				}
			}
			]

		});

		//Crear Nueva linea en blanco
		CrearNuevoDetallePago(detalle_comprobante_en_blanco.detalles);
	}


	function ActualizarDocumentoDetallePago(detalle, index) {

		//if (detalle.IdSeguridad != "" && detalle.IdSeguridad != undefined) {

		//	if (detalle.IdSeguridad == "null") {
		//		DevExpress.ui.notify("El detalle actual no tiene id de seguridad", 'error', 3000);
		//		return false;
		//	}

		detalle = {
			"IdSeguridad": detalle.IdSeguridad,
			"IntTipoRecibo": txt_hgi_DocumentosPago_Transaccion,
			"IntTransaccion": detalle.Tr,
			"IntRecibo": $("#TxtDocumentosPago_Documento").dxNumberBox("instance").option().value,
			"IntDocumento": detalle.Doc,
			"IntRegistro": index,
			"StrConcepto": detalle.Cpto,
			"StrCuentaNIIF": detalle.StrCuentaNIIF,
			"StrCuentaPCGA": detalle.StrCuentaPCGA,
			"StrTercero": detalle.Tercero,
			"IntDocRef": detalle.DocRef,
			"IntPago": detalle.Valor,
			"IntBase": detalle.Base,
			"IntBase2": detalle.Base2,
			"StrDetalle": detalle.Detalle,
			"IntNaturaleza": detalle.N
		}
		angular.element('#DocumentosPagoController').scope().GuardarDetallePagoDocumentoCtrl(detalle, index);
		//}
	}

	//Guardar Detalle del documento
	$scope.GuardarDetallePagoDocumentoCtrl = function (detalle, index) {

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
				LlenarEncabezado_Documento(data);
				txt_hgi_ConDocumento_idSeguridad = data.IdSeguridad;

				setTimeout(function () {
					$('input[accesskey="codigo_Tr"]:last').focus();
					guardando_detalle_pago_en_proceso = false;
				}
					, 500);

			}, function (response) {
				guardando_detalle_pago_en_proceso = false;
			});
		} else {
			SrvDocPagos.EditarDetalle(detalle).then(function (data) {
				$("#txtdocumento_detalle_pago_Boton_" + index).hide();
				var lista_detalles_actualizados = data.detalles;
				consecutivoPago = 0;
				LlenarEncabezado_Documento(data);
				txt_hgi_Documento_pago_idSeguridad = data.IdSeguridad;

			});
		}

	}

	function documento_detalle_pago_pendiente_Por_Actualizar(index) {
		$("#txtdocumento_detalle_pago_Boton_" + index).show();
		$("#txtdocumento_detalle_pago_Boton_" + index).dxButton({ accessKey: "si" });
	}

	//Carga nuevo Producto
	function CrearNuevoDetallePago(data) {
		consecutivoPago = 0;
		if (data != "") {
			data.forEach(function (d) {
				Documentos = d;
				AlmacenDocumentosPagos.push([{ type: "insert", data: Documentos }]);
			});
		}
	}
});

//Tecla Enter Transacciones
function TeclaEnterDocumentoPagosTransacciones() {

	angular.element('#DocumentosPagoController').scope().TeclaEnterDocumentoPagosTransaccionesCtrl();
}


//Gestionar consulta y edición
function DocumenetosPagoIrAConsulta() {
	$("#PnlGestionDocumentosPago").hide();
	$("#PnlConsultaDocumentosPago").show();
}

function DocumenetosPagoIrAGestion() {
	$("#PnlGestionDocumentosPago").show();
	$("#PnlConsultaDocumentosPago").hide();
	$("#txt_filtro_DocumentosPago_Transaccion").focus();
}




