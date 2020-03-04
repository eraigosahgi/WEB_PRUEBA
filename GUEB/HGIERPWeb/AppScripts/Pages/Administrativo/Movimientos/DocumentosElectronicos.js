
var list_doc_idSeguridad = [];

//Controlador de consulta de documentos
app.controller('DocumentosElectronicosConsultaController', function DocumentosElectronicosConsultaController($scope, $rootScope, $location, SrvComboTabla, SrvDocumentos, SrvTransacciones, SrvDocumentosElectronicos, SrvPSConfiguraciones) {


	$('#lbltituloPagina').text("Facturación Electrónica");
	$('#lblRutaPagina').text("Facturación Electrónica");

	var txtDocumento_Electronico_RutaFE = "";






	///Transacción
	SrvComboTabla.ObtenerFiltro({
		Titulo: "Transacción",
		Nombre: 'Documentos_Electronicos_Transaccion',
		urlapi: '/api/Transacciones/Consultar?valida_permiso=false',
		index: 0,
		LargoCodigo: 3,
		LargoTexto: 9,
		Nombre_Function: "TeclaEnterDocumentoElectronicoTransacciones();",
	}
	).then(function (Datos) {
		$scope.Documentos_Electronicos_Transaccion = Datos;
		setTimeout(function () {
			$("#txt_filtro_Documentos_Electronicos_Transaccion").focus();
		}, 1000);

	});


	$scope.ButtonOptionsConsultar = {
		text: 'Consultar',
		type: 'default',
		icon: "search",
		onClick: function (e) {
			ObtenerPorTransaccion(txt_hgi_Documentos_Electronicos_Transaccion);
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


	$scope.TeclaEnterDocumentoElectronicoTransaccionesCtrl = function (codigo_transaccion) {
		//Validamos que la transacción no este vacia para ir a buscar la configuración
		if (codigo_transaccion != undefined && codigo_transaccion != "") {
			ObtenerPorTransaccion(codigo_transaccion);
		}
	};

	//Obtener lista de documentos Pendientes por Enviar
	function ObtenerPorTransaccion(codigo_transaccion) {
		SrvDocumentosElectronicos.ObtenerPorTransaccion(codigo_transaccion).then(function (Documentos) {
			//Documentos = Documentos.Datos;
			$("#ListagridDocumentosElectronicos").dxDataGrid({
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
					list_doc_idSeguridad = selectedItems.selectedRowKeys;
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
				//columnChooser: {
				//	enabled: true,
				//	mode: "select"
				//},
				onFocusedRowChanged: function (e) {
					try {
						CodigoProductoGlobal = e.row.key;
					} catch (e) {
						$("#ListagridDocumentosElectronicos").dxDataGrid("instance").refresh();
					}
				}, onCellPrepared: function (options) {
					var fieldData = options.value,
						fieldHtml = "";
					try {


						if (options.column.dataField == "IntNeto") {
							if (fieldData) {
								var resultado = FormatoHgi.monto(fieldData, parametro_g_valor);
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
						caption: "Documento",
						dataField: "IntDocumento",
						dataType: "string"
					}, {
						caption: "Fecha Doc",
						dataField: "DatFecha",
						dataType: "date",
						format: "yyyy-MM-dd",
					}, {
						caption: "Identificación Adquiriente",
						dataField: "StrTercero",
					}, {
						caption: "Nombre Adquiriente",
						dataField: "StrNombre",
						dataType: "string"
					},
				{
					caption: "Neto",
					dataField: "IntNeto",
					dataType: "number",
					format: "currency",
					alignment: "right",
				},
				{
					caption: "Mensaje",
					dataField: "Strmensaje",
					dataType: "string"
				}
				]


			});


		});

		SrvTransacciones.ConsultarPorCodigo(codigo_transaccion).then(function (datos) {

			if (datos.Datos.IntEstadoFacturaE > 0) {
				//Aqui consulta la ruta segun el ambiente que tenga la transaccion
				SrvPSConfiguraciones.Obtener(datos.Datos.IntEstadoFacturaE, 2).then(function (datos_ambiente) {
					$("#lbl_documento_electronico_RutaFE").text(datos_ambiente);
				});
			} else {
				DevExpress.ui.notify("Transacción sin configurar el Ambiente", 'error', 6000);
			}

			if (datos.Datos.IntEstadoFacturaE == 0) {
				DevExpress.ui.notify("Transacción sin configurar Tipo de Documento Electrónico", 'error', 6000);
			}

		});
	}

	//Enviar documento a la Plataforma de FE
	EnviarDian = function () {

		if (list_doc_idSeguridad.length > 0 || list_doc_idSeguridad != undefined) {

			SrvDocumentosElectronicos.Enviar_FE(list_doc_idSeguridad, txt_hgi_Documentos_Electronicos_Transaccion).then(function (data) {
				$("#ListagridDocumentosElectronicosRespuesta").dxDataGrid({
					dataSource: data,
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
					//columnChooser: {
					//	enabled: true,
					//	mode: "select"
					//},
					onFocusedRowChanged: function (e) {
						try {
							CodigoProductoGlobal = e.row.key;
						} catch (e) {
							$("#ListagridDocumentosElectronicosRespuesta").dxDataGrid("instance").refresh();
						}
					}, onCellPrepared: function (options) {
						var fieldData = options.value,
							fieldHtml = "";
						try {


							if (options.column.dataField == "IntNeto") {
								if (fieldData) {
									var resultado = FormatoHgi.monto(fieldData, parametro_g_valor);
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
							caption: "Documento",
							dataField: "IntDocumento",
							dataType: "string"
						}, {
							caption: "Fecha Doc",
							dataField: "DatFecha",
							dataType: "date",
							format: "yyyy-MM-dd",
						}, {
							caption: "Fecha Envio",
							dataField: "DatFechaEnvio",
							dataType: "date",
							format: "yyyy-MM-dd",
						}, {
							caption: "Identificación Adquiriente",
							dataField: "StrTercero",
						}, {
							caption: "Nombre Adquiriente",
							dataField: "StrNombre",
							dataType: "string"
						},
					{
						caption: "Estado Plataforma",
						dataField: "descripcion_estado",
						dataType: "string"
					},
					{
						caption: "Mensaje",
						dataField: "Strmensaje",
						dataType: "string"
					}
					]


				});

				ObtenerPorTransaccion(txt_hgi_Documentos_Electronicos_Transaccion);
			});
		} else {
			DevExpress.ui.notify("Documento invalido", 'error', 3000);
		}
	}

});



//Tecla Enter Transacciones
function TeclaEnterDocumentoElectronicoTransacciones() {

	angular.element('#DocumentosElectronicosConsultaController').scope().TeclaEnterDocumentoElectronicoTransaccionesCtrl(txt_hgi_Documentos_Electronicos_Transaccion);
}
