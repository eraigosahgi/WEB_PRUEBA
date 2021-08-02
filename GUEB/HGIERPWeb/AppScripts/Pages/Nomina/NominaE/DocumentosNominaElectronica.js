
//Controlador de consulta de documentos
app.controller('DocumentosNominaElectronicaConsultaController', function DocumentosNominaElectronicaConsultaController($scope, $rootScope, $location, SrvComboTabla, SrvDocumentos, SrvDocumentosNominaElectronica, SrvPSConfiguraciones, SrvTransacciones) {


	SrvDocumentosNominaElectronica.MensajedeInconsistencia().then(function (Documentos) {

	});


	$('#lbltituloPagina').text("Envío Nomina Electrónica");
	$('#lblRutaPagina').text("Envío Nomina Electrónica");

	var txtDocumento_Electronico_RutaFE = "";
	var fecha_inicio = new Date().toDateString();
	var fecha_fin = new Date().toDateString();
	var list_doc_idSeguridad = [];
	var list_guid_estado = [];

	var now = new Date().toDateString();


	function cargarMensaje(data) {
		abrirModal("modal_Documentos_Electronico_Mensaje");
		$("#lbl_documento_electronico_IdSeguridad").text(data.IdSeguridad);
		$("#lbl_documento_electronico_NumeroDocumento").text(data.Documento);
		$("#lbl_documento_electronico_Adquiriente").text(data.Nombre);
		$("#lbl_documento_electronico_mensajeFE").text(data.Mensaje);
	}


	///Ambiente
	SrvComboTabla.ObtenerFiltro({
		Titulo: "Ambiente",
		Nombre: 'Documentos_Electronicos_Ambiente',
		urlapi: '/api/DatosFijos/ConsultarFacturacionElectronica',
		index: 0,
		LargoCodigo: 3,
		LargoTexto: 9,
		Nombre_Function: "TeclaEnterDocumentoNominaElectronicaAmbientes();",
	}
	).then(function (Datos) {
		$scope.Documentos_Electronicos_Ambiente = Datos;
		setTimeout(function () {
			$("#txt_filtro_Documentos_Electronicos_Ambiente").focus();
		}, 1000);

	});

	///Tipo Ajuste
	SrvComboTabla.ObtenerFiltro({
		Titulo: "Tipo Ajuste",
		Nombre: 'Documentos_Electronicos_TipoAjuste',
		//urlapi: '/api/DatosFijos/ConsultarFacturacionElectronica',
		index: 0,
		LargoCodigo: 3,
		LargoTexto: 9,
		Nombre_Function: "TeclaEnterDocumentoNominaElectronicaTipoAjuste();",
	}
	).then(function (Datos) {
		$scope.Documentos_Electronicos_TipoAjuste = Datos;

		var datos = [
			{ Codigo: "0", Descripcion: "Ninguno" },
			{ Codigo: "1", Descripcion: "Reemplazar" },
			{ Codigo: "2", Descripcion: "Eliminar" }
		];
		//setTimeout(function () {
		try {
			setTimeout(function () {
				Actualiza_Maestro_Documentos_Electronicos_TipoAjuste(datos);
				Set_Documentos_Electronicos_TipoAjuste('0')
			}, 500);
		} catch (e) {
			try {
				setTimeout(function () {
					Actualiza_Maestro_Documentos_Electronicos_TipoAjuste(datos);
					Set_Documentos_Electronicos_TipoAjuste('0')
				}, 500);
			} catch (e) {

			}
		}



	});




	$("#Documentos_NominaElectronica_IdSetDian").dxNumberBox({
		value: "",
		tabIndex: 1,
		visible: false,
		accessKey: "Documentos_NominaElectronica_IdSetDian",
		inputAttr: {
			style: "text-align:right;",
			id: "Documentos_NominaElectronica_IdSetDian_Cursor"
		}
		//, onValueChanged: function (data) {
		//	txt_hgi_DocRef = data.value;
		//}
		, onKeyDown: function (data) {
			if (data.event.key == "Enter") {
				//	TeclaEnterDocumento("txtDocumento_Referencia");
			}
		}
	});


	$scope.ButtonOptionsConsultar = {
		text: 'Cargar',
		type: 'default',
		icon: "search",
		onClick: function (e) {
			ObtenerPorAmbiente(txt_hgi_Documentos_Electronicos_Ambiente);

			//ListagridDocumentosNominaElectronicaEnviados
		}
	};


	$scope.BtnEnvioDian = {
		text: "ENVIAR",
		icon: "fieldchooser",
		type: 'success',
		onClick: function (e) {
			EnviarDian();
		}

	};


	$scope.TeclaEnterDocumentoNominaElectronicaAmbientesCtrl = function (codigo_Ambiente) {

		if (codigo_Ambiente == 2) { //Habilitacion
			$("#Documentos_NominaElectronica_IdSetDian").dxNumberBox({ visible: true });
			$('#lblIdSetDian').attr("style", "display:block");
			setTimeout(function () {
				$('#Documentos_NominaElectronica_IdSetDian_Cursor').focus();
			}, 500);

			$("#Documentos_NominaElectronica_IdSetDian").dxNumberBox({ value: "" });
		} else {
			$("#Documentos_NominaElectronica_IdSetDian").dxNumberBox({ visible: false });
			$('#lblIdSetDian').attr("style", "display:none");
		}

	};
	$scope.TeclaEnterDocumentoNominaElectronicaTipoAjusteCtrl = function (tipo_ajuste) {

		if (tipo_ajuste == 0) {
			$("#ListagridDocumentosNominaElectronicaEnviados").dxDataGrid({ selection: { mode: "single" } });
		} else {
			$("#ListagridDocumentosNominaElectronicaEnviados").dxDataGrid({ selection: { mode: "multiple" } });
		}

	};



	//Obtener lista de documentos Pendientes por Enviar
	function ObtenerPorAmbiente(codigo_Ambiente) {
		SrvDocumentosNominaElectronica.Obtener(codigo_Ambiente).then(function (Documentos) {
			//Documentos = Documentos.Datos;
			$("#ListagridDocumentosNominaElectronica").dxDataGrid({
				dataSource: Documentos,
				rowAlternationEnabled: true,
				showRowLines: true,
				showColumnLines: true,
				showBorders: true,
				focusedRowEnabled: true,
				allowColumnResizing: true,
				keyExpr: "IdSeguridad",
				selection: {
					mode: "multiple"
				},
				//Guarda la seleccion de item.
				onSelectionChanged: function (selectedItems) {
					list_doc_idSeguridad = selectedItems.selectedRowsData;
				},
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
				onFocusedRowChanged: function (e) {
					try {
						CodigoProductoGlobal = e.row.key;
					} catch (e) {
						$("#ListagridDocumentosNominaElectronica").dxDataGrid("instance").refresh();
					}
				}, onCellPrepared: function (options) {
					var fieldData = options.value,
						fieldHtml = "";
					try {


						if (options.column.dataField == "Pagos" || options.column.dataField == "Deducciones" || options.column.dataField == "NetoPagado") {
							if (fieldData) {
								var resultado = FormatoHgi.monto(fieldData, ptro_gen_valor_decimales);
								options.cellElement.html(resultado);
							}
						}
					} catch (err) {
					}

				},
				columns: [
				{
					dataField: "IdSeguridad",
					visible: false
				},
					{
						caption: "Empleado",
						dataField: "Empleado",
						dataType: "string"
					},
					{
						caption: "Nombre",
						dataField: "Nombre",
						dataType: "string",
						width: "auto"
					},
					{
						caption: "Documento",
						dataField: "Documento",
						dataType: "string"
					},
					{
						caption: "FechaEnv",
						dataField: "FechaEnv",
						dataType: "date",
						format: "yyyy-MM-dd",
					},
				{
					caption: "Pagos",
					dataField: "Pagos",
					dataType: "number",
					format: "currency",
					alignment: "right",
				},
				{
					caption: "Deducciones",
					dataField: "Deducciones",
					dataType: "number",
					format: "currency",
					alignment: "right",
				},
				{
					caption: "NetoPagado",
					dataField: "NetoPagado",
					dataType: "number",
					format: "currency",
					alignment: "right",
				},
				{
					caption: "Mensaje",
					dataField: "Mensaje",
					//dataType: "string",
					cellTemplate: function (container, options) {

						//$("<a  style='cursor:pointer;' onClick='cargarMensaje('" + options.data.Strmensaje + "');>")

						$("<div style='margin-top: 10px;'> <a title='" + options.data.Mensaje + "' style='cursor:pointer;'>" + options.data.Mensaje + " </a>").dxButton({
							onClick: function () {
								cargarMensaje(options.data);
							}
						}).removeClass("dx-button dx-button-normal dx-widget dx-button-mode-contained")
						.appendTo(container);
					}
				}
				]


			});

		});



		//if (datos.Datos.IntEstadoFacturaE > 0) {
		//Aqui consulta la ruta segun el ambiente que tenga la Ambiente
		SrvPSConfiguraciones.Obtener(txt_hgi_Documentos_Electronicos_Ambiente, 2).then(function (datos_ambiente) {
			$("#lbl_documento_electronico_RutaFE").text(datos_ambiente);
		});

	}


	ObtenerEnviados();

	function ObtenerEnviados() {
		SrvDocumentosNominaElectronica.ObtenerEnviados().then(function (Documentos) {
			//Documentos = Documentos.Datos;
			$("#ListagridDocumentosNominaElectronicaEnviados").dxDataGrid({
				dataSource: Documentos,
				rowAlternationEnabled: true,
				showRowLines: true,
				showColumnLines: true,
				showBorders: true,
				focusedRowEnabled: true,
				allowColumnResizing: true,
				keyExpr: "IdSeguridad",
				//selection: {
				//	mode: "multiple"
				//},
				//Guarda la seleccion de item.
				onSelectionChanged: function (selectedItems) {
					list_doc_idSeguridad = selectedItems.selectedRowsData;
				},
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
				onFocusedRowChanged: function (e) {
					try {
						CodigoProductoGlobal = e.row.key;
					} catch (e) {
						$("#ListagridDocumentosNominaElectronica").dxDataGrid("instance").refresh();
					}
				}, onCellPrepared: function (options) {
					var fieldData = options.value,
						fieldHtml = "";
					try {


						if (options.column.dataField == "Pagos" || options.column.dataField == "Deducciones" || options.column.dataField == "NetoPagado") {
							if (fieldData) {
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
							icon: "refresh",
							onClick: function () {
								ObtenerEnviados();
							}
						}
					})
				},
				columns: [
				{
					dataField: "IdSeguridad",
					visible: false
				},
					{
						caption: "Empleado",
						dataField: "Empleado",
						dataType: "string"
					},
					{
						caption: "Nombre",
						dataField: "Nombre",
						dataType: "string",
						width: "auto"
					},
					{
						caption: "Documento",
						dataField: "Documento",
						dataType: "string"
					},
					{
						caption: "FechaEnv",
						dataField: "FechaEnv",
						//dataType: "date",
						format: "yyyy-MM-dd",
					},
				{
					caption: "Pagos",
					dataField: "Pagos",
					dataType: "number",
					format: "currency",
					alignment: "right",
				},
				{
					caption: "Deducciones",
					dataField: "Deducciones",
					dataType: "number",
					format: "currency",
					alignment: "right",
				},
				{
					caption: "NetoPagado",
					dataField: "NetoPagado",
					dataType: "number",
					format: "currency",
					alignment: "right",
				},
				{
					caption: "Mensaje",
					dataField: "Mensaje",
					//dataType: "string",
					cellTemplate: function (container, options) {

						//$("<a  style='cursor:pointer;' onClick='cargarMensaje('" + options.data.Strmensaje + "');>")

						$("<div style='margin-top: 10px;'> <a title='" + options.data.Mensaje + "' style='cursor:pointer;'>" + options.data.Mensaje + " </a>").dxButton({
							onClick: function () {
								cargarMensaje(options.data);
							}
						}).removeClass("dx-button dx-button-normal dx-widget dx-button-mode-contained")
						.appendTo(container);
					}
				}
				]


			});

		});
	}



	//Enviar documento a la Plataforma de FE
	EnviarDian = function () {
		if (txt_hgi_Documentos_Electronicos_Ambiente != "") {

			if (txt_hgi_Documentos_Electronicos_Ambiente == "2" && $("#Documentos_NominaElectronica_IdSetDian").dxNumberBox("instance").option().value == "") {
				DevExpress.ui.notify("Debe indicar el IdSetDIAN", 'error', 6000);
			} else {
				console.log("list_doc_idSeguridad.length:  ", list_doc_idSeguridad.length);
				if (list_doc_idSeguridad.length > 0) {

					SrvDocumentosNominaElectronica.Enviar_FE(list_doc_idSeguridad, 0, txt_hgi_Documentos_Electronicos_Ambiente, $("#Documentos_NominaElectronica_IdSetDian").dxNumberBox("instance").option().value).then(function (data) {
						$("#ListagridDocumentosNominaElectronica").dxDataGrid({
							dataSource: data,
							rowAlternationEnabled: true,
							showRowLines: true,
							showColumnLines: true,
							showBorders: true,
							focusedRowEnabled: true,
							allowColumnResizing: true,
							keyExpr: "IdSeguridad",
							selection: {
								mode: "multiple"
							},
							//Guarda la seleccion de item.
							onSelectionChanged: function (selectedItems) {
								list_doc_idSeguridad = selectedItems.selectedRowsData;
							},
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
							onFocusedRowChanged: function (e) {
								try {
									CodigoProductoGlobal = e.row.key;
								} catch (e) {
									$("#ListagridDocumentosNominaElectronica").dxDataGrid("instance").refresh();
								}
							}, onCellPrepared: function (options) {
								var fieldData = options.value,
									fieldHtml = "";
								try {


									if (options.column.dataField == "Pagos" || options.column.dataField == "Deducciones" || options.column.dataField == "NetoPagado") {
										if (fieldData) {
											var resultado = FormatoHgi.monto(fieldData, ptro_gen_valor_decimales);
											options.cellElement.html(resultado);
										}
									}
								} catch (err) {
								}

							},
							columns: [
							{
								dataField: "IdSeguridad",
								visible: false
							},
								{
									caption: "Empleado",
									dataField: "Empleado",
									dataType: "string"
								},
								{
									caption: "Nombre",
									dataField: "Nombre",
									dataType: "string",
									width: "auto"
								},
								{
									caption: "Documento",
									dataField: "Documento",
									dataType: "string"
								},
								{
									caption: "FechaEnv",
									dataField: "FechaEnv",
									dataType: "date",
									format: "yyyy-MM-dd",
								},
							{
								caption: "Pagos",
								dataField: "Pagos",
								dataType: "number",
								format: "currency",
								alignment: "right",
							},
							{
								caption: "Deducciones",
								dataField: "Deducciones",
								dataType: "number",
								format: "currency",
								alignment: "right",
							},
							{
								caption: "NetoPagado",
								dataField: "NetoPagado",
								dataType: "number",
								format: "currency",
								alignment: "right",
							},
							{
								caption: "Mensaje",
								dataField: "Mensaje",
								//dataType: "string",
								cellTemplate: function (container, options) {

									//$("<a  style='cursor:pointer;' onClick='cargarMensaje('" + options.data.Strmensaje + "');>")

									$("<div style='margin-top: 10px;'> <a title='" + options.data.Mensaje + "' style='color: white; cursor:pointer;'>" + options.data.Mensaje + " </a>").dxButton({
										onClick: function () {
											cargarMensaje(options.data);
										}
									}).removeClass("dx-button dx-button-normal dx-widget dx-button-mode-contained")
									.appendTo(container);
								}
							}
							]


						});
					});
				} else {
					DevExpress.ui.notify("Debe seleccionar los documentos que desea enviar", 'error', 3000);
				}
			}
		} else {
			DevExpress.ui.notify("Debe indicar el Ambiente", 'error', 3000);
		}
	}

	//-----Pestaña Consulta Documentos Enviados

	//Obtener lista de documentos Procesados por Fechas
	function ObtenerPorFechas(codigo_Ambiente, fecha_incial, fecha_final) {
		SrvDocumentosElectronicos.ObtenerPorFechas(codigo_Ambiente, fecha_incial, fecha_final).then(function (DocumentosE) {
			//Documentos = Documentos.Datos;
			LlenarGridConsulta(DocumentosE);
		});

		$("#Documento_Electronico_Consulta_FechaInicial").dxDateBox({ value: fecha_incial });
		$("#Documento_Electronico_Consulta_FechaFinal").dxDateBox({ value: fecha_final });
	}

	$("#Documento_Electronico_Consulta_FechaInicial").dxDateBox({
		value: now,
		width: '100%',
		displayFormat: "yyyy-MM-dd",
		onValueChanged: function (data) {
			fecha_inicio = new Date(data.value).toISOString();
			$("#Documento_Electronico_Consulta_FechaFinal").dxDateBox({ min: fecha_inicio });
		}

	});

	$("#Documento_Electronico_Consulta_FechaFinal").dxDateBox({
		value: now,
		width: '100%',
		displayFormat: "yyyy-MM-dd",
		onValueChanged: function (data) {
			fecha_fin = new Date(data.value).toISOString();
			$("#Documento_Electronico_Consulta_FechaInicial").dxDateBox({ max: fecha_fin });
		}

	});

	$scope.ButtonOptionsCargar = {
		text: 'Consultar',
		type: 'default',
		onClick: function (e) {
			ObtenerPorFechas(txt_hgi_Documentos_Electronicos_Ambiente, fecha_inicio, fecha_fin);
			//ObtenerDocumentos(txtDocumento_Lista_Ambientees, fecha_inicio, fecha_fin, txtDocumento_Numero_Documento, txt_hgi_Filtro_Documento_Tercero);
		}
	};


	$("#btnEnviarConsulta").dxButton({
		tabIndex: 23101112,
		icon: 'fieldchooser',
		text: "Enviar",
		type: "success",
		onClick: function (e) {
			GuardarGrupos();
		}
	});


	

	$scope.ButtonOptionsActualizar = {
		text: 'Enviar',
		icon: "fieldchooser",
		elementAttr: { title: "Enviar" },
		type: 'success',
		onClick: function (e) {
			SrvDocumentosElectronicos.ActualizarEstados(list_guid_estado, txt_hgi_Documentos_Electronicos_Ambiente).then(function (data) {
				list_guid_estado = [];
				LlenarGridConsulta(data);
			});
		}
	};


	//LlenarGridConsulta = function (datos) {
	//	list_guid_estado = [];
	//	//datos.forEach(function callback(item) {
	//	//	list_guid_estado.push(item.IdSeguridad);
	//	//});
	//	$("#ListagridDocumentosNominaElectronicaEnviados").dxDataGrid({
	//		dataSource: datos,
	//		rowAlternationEnabled: true,
	//		showRowLines: true,
	//		showColumnLines: true,
	//		showBorders: true,
	//		focusedRowEnabled: true,
	//		allowColumnResizing: true,
	//		keyExpr: "IdSeguridad",
	//		onToolbarPreparing: function (e) {
	//			var dataGrid = e.component;

	//			e.toolbarOptions.items.unshift({

	//				location: "after",
	//				widget: "dxButton",
	//				options: {
	//					icon: "refresh",
	//					onClick: function () {
	//						//consultar();
	//					}
	//				}
	//			})
	//		},
	//		filterRow: {
	//			visible: true,
	//			applyFilter: "auto"
	//		},
	//		headerFilter: {
	//			visible: Agregar
	//		},
	//		paging: {
	//			pageSize: 10
	//		},
	//		pager: {
	//			showPageSizeSelector: true,
	//			allowedPageSizes: [10, 15, 20],
	//			showInfo: true
	//		},
	//		columnChooser: {
	//			enabled: true,
	//			mode: "select",
	//			title: "Selector de Columnas"
	//		},
	//		onFocusedRowChanged: function (e) {
	//			try {
	//				CodigoProductoGlobal = e.row.key;
	//			} catch (e) {
	//				$("#ListagridDocumentosNominaElectronicaEnviados").dxDataGrid("instance").refresh();
	//			}
	//		},
	//		columns: [
	//			{
	//				dataField: "IdSeguridad",
	//				visible: false
	//			}, {
	//				caption: "Gestión",
	//				width: "auto",
	//				cellTemplate: function (container, options) {

	//					var linkPDF = (options.data.StrRutaPDF != null && options.data.StrRutaPDF != "") ? '<a style="margin-top:2px; margin-left:10px; display: inline-block;"   href="' + options.data.StrRutaPDF + '" target="_blank"; class="icon-file-pdf" title="ver PDF"></a>' : ""

	//					var linkXML = (options.data.StrRutaXML != null && options.data.StrRutaXML != "") ? '<a style="margin-top:2px; margin-left:10px; display: inline-block;"   href="' + options.data.StrRutaXML + '" target="_blank"; class="icon-file-xml" title="ver XML"></a>' : ""

	//					var linkAud = (options.data.StrUrlAuditoria != null && options.data.StrUrlAuditoria != "") ? '<a style="margin-top:2px; margin-left:10px; display: inline-block;"   href="' + options.data.StrUrlAuditoria + '" target="_blank"; class="icon-copy" title="ver Auditoria"></a>' : ""


	//					$("<div>")
	//						.append(
	//							$(linkPDF).dxButton({
	//								onClick: function () {

	//								}
	//							}).removeClass("dx-button dx-button-normal dx-widget")
	//						).append(
	//							$(linkXML).dxButton({
	//								onClick: function () {

	//								}
	//							}).removeClass("dx-button dx-button-normal dx-widget")
	//						).append(
	//							$(linkAud).dxButton({
	//								onClick: function () {

	//								}
	//							}).removeClass("dx-button dx-button-normal dx-widget")
	//						)

	//						.append($(""))
	//						.appendTo(container);
	//				}
	//			},
	//			{
	//				caption: "Documento",
	//				dataField: "IntDocumento",
	//				dataType: "string"
	//			}, {
	//				caption: "Estado",
	//				dataField: "descripcion_estado",
	//				cellTemplate: function (container, options) {

	//					$("<div>")

	//						.append($(ColocarEstado(options.data.IntEstado, options.data.descripcion_estado)))
	//						.appendTo(container);
	//				}
	//			}, {
	//				caption: "Fecha Doc",
	//				dataField: "DatFecha",
	//				dataType: "date",
	//				format: "yyyy-MM-dd",
	//			}, {
	//				caption: "Fecha Envío",
	//				dataField: "DatFechaEnvio",
	//				dataType: "date",
	//				format: "yyyy-MM-dd",
	//			}, {
	//				caption: "Fecha Proceso",
	//				dataField: "DatFechaProceso",
	//				dataType: "date",
	//				format: "yyyy-MM-dd",
	//				visible: false,
	//			}, {
	//				caption: "Identificación Adquiriente",
	//				dataField: "StrTercero",
	//			}, {
	//				caption: "Nombre Adquiriente",
	//				dataField: "StrNombre",
	//				dataType: "string"
	//			}, {
	//				caption: "Aceptación",
	//				dataField: "IntAceptacionAdquiriente",
	//				dataType: "string"
	//			}, {
	//				caption: "Observación",
	//				dataField: "StrMotivoRechazo",
	//				dataType: "string"
	//			}
	//		]


	//	});

	//}


});






//Tecla Enter Ambientees
function TeclaEnterDocumentoNominaElectronicaAmbientes() {
	angular.element('#DocumentosNominaElectronicaConsultaController').scope().TeclaEnterDocumentoNominaElectronicaAmbientesCtrl(txt_hgi_Documentos_Electronicos_Ambiente);
}

function TeclaEnterDocumentoNominaElectronicaTipoAjuste() {
	angular.element('#DocumentosNominaElectronicaConsultaController').scope().TeclaEnterDocumentoNominaElectronicaTipoAjusteCtrl(txt_hgi_Documentos_Electronicos_TipoAjuste);
}




