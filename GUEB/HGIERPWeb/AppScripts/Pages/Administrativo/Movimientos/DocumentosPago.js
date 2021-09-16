var Agregar = false;
var Editar = false;
var Eliminar = false;

DocumentosPago_Storage = [];
AlmacenDocumentosPago = new DevExpress.data.ArrayStore({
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

app.controller('DocumentosPagoConsultaController', function DocumentosPagoConsultaController($scope, $rootScope, $location, SrvComboTabla, SrvDocPagos, SrvTerceros, SrvTransacciones, SrvConceptosPago, SrvPlanContable, SrvConDocumentos) {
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
app.controller('DocumentosPagoController', function DocumentosPagoController($scope, $rootScope, $location, SrvComboTabla, SrvDocPagos, SrvTerceros, SrvTransacciones, SrvConceptosPago, SrvPlanContable, SrvConDocumentos) {


	var now = new Date().toDateString();

	$('#lbltituloPagina').text("Documentos de Pago");
	$('#lblRutaPagina').text("DocumentosPago");


	var ValidarGestionDocumentosPago = "ValidarGestionDocumentosPago";
	$("#summary_Documentos_Pago").dxValidationSummary(
	{
		validationGroup: ValidarGestionDocumentosPago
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
		tabIndex: 10,
		name: "Diferencia",
		format: "#,##0.00",
		inputAttr: {
			style: "text-align:right;",
		},
		onValueChanged: function (data) {
			Datos_DocumentosPago_Diferencia = data.value;
		}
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
		}
		, onCellPrepared: function (options) {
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

	//Cargar Grid Documentos Pago
	$("#gridDocumentos_DetallePago").dxDataGrid({
		dataSource: {
			store: DocumentosPago_Storage,
			reshapeOnPush: true
		},
		onCellPrepared: function (options) {
			var fieldData = options.value,
				fieldHtml = "";
			try {

				if (options.column.dataField == "Valor" || options.column.dataField == "Base" || options.column.dataField == "Base2") {
					if (fieldData != undefined) {
						var resultado = FormatoHgi.monto(fieldData, ptro_gen_valor_decimales);
						options.cellElement.html(resultado);
					}
				}
			} catch (err) {
			}

		},
		scrolling: {
			mode: 'infinite'
		},
		columns: [


        {
        	dataField: "StridSeguridad",
        	caption: "Transacción",
        },
        {
        	caption: "Tr",
        	dataField: "Tr",
        },
        {
        	caption: "Doc",
        	dataField: "Doc",
        },
        {
        	caption: "Tipo",
        	dataField: "Tipo",
        },
        {
        	caption: "Grupo",
        	dataField: "Grupo",

        }
		, {
			caption: "Cpto",
			dataField: "Cpto",
		}, {
			caption: "Cuenta",
			dataField: "Cuenta",
		}, {
			caption: "CtaPCGA",
			dataField: "CtaPCGA",
		}, {
			caption: "N",
			dataField: "N",
		}
		, {
			caption: "Tercero",
			dataField: "Tercero",
		}, {
			caption: "DocRef",
			dataField: "DocRef",
		}, {
			caption: "Valor",
			dataField: "Valor",
		}, {
			caption: "Base",
			dataField: "Base",
		}, {
			caption: "Base2",
			dataField: "Base2",
		}, {
			caption: "Detalle",
			dataField: "Detalle",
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
		LlenarDetalle_Documento(doc.detalles);
		LlenarBanco_Documento(doc.banco);
	}

	function LlenarCartera_Documento(cartera) {
		$("#gridCartera").dxDataGrid({ dataSource: cartera });
	}

	function LlenarDetalle_Documento(det) {
		$("#gridDocumentos_DetallePago").dxDataGrid({ dataSource: det });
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
		$("#TxtDocumentosPago_Diferencia").dxNumberBox({ value: 0 });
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
			IdSeguridad: txt_hgi_Documento_idSeguridad,
			IntTipoRecibo: txt_hgi_DocumentosPago_Transaccion,
			StrTercero: txt_hgi_DocumentosPago_Tercero,
			IntRecibo: $("#TxtDocumentosPago_Documento").dxNumberBox("instance").option().value,
			DatFecha: $("#TxtDocumentosPago_Fecha").dxDateBox("instance").option().value,
			DatFechaPago: $("#TxtDocumentosPago_F_Pago").dxDateBox("instance").option().value,
		});

		if (txt_hgi_Documento_idSeguridad == "" || txt_hgi_Documento_idSeguridad == undefined) {
			SrvDocPagos.Guardar(ObjDocumento).then(function (data) {
				DevExpress.ui.notify("Documento guardado con exito", 'success', 3000);
				LlenarEncabezado_Documento(data);
				//$("#txtDocumento").val(data.IntDocumento);
				//txt_hgi_Documento = data.IntDocumento;
				//txt_hgi_Documento_idSeguridad = data.IdSeguridad;
				//ConsultarDetalleProductos(data);
				//setTimeout(function () {
				//	$('input[accesskey="codigo_producto"]:last').focus();
				//}
				//	, 500);
			});
		} else {
			if (txt_hgi_Documento == "" || txt_hgi_Documento == undefined) {
				DevExpress.ui.notify("Documento invalido", 'error', 6000);
			} else {
				SrvDocPagos.Editar(ObjDocumento).then(function (data) {
					DevExpress.ui.notify("Documento actualizado con exito", 'success', 3000);
					//$("#txtDocumento").val(data.IntDocumento);
					//txt_hgi_Documento_idSeguridad = data.IdSeguridad;
					//ConsultarDetalleProductos(data);
					//LlenarEncabezado_Documento(data);
					//setTimeout(function () {
					//	$('input[accesskey="codigo_producto"]:last').focus();
					//}
					//, 500);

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




