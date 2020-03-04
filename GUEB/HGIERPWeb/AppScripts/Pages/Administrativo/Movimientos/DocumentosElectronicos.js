

//Controlador de consulta de documentos

app.controller('DocumentosElectronicosConsultaController', function DocumentosElectronicosConsultaController($scope, $rootScope, $location, SrvComboTabla, SrvDocumentos, SrvTransacciones, SrvDocumentosElectronicos, SrvPSConfiguraciones) {


	$('#lbltituloPagina').text("Consulta de Documentos Electrónicos");
	$('#lblRutaPagina').text("Consulta de Documentos Electrónicos");

	var txtDocumento_Electronico_RutaFE = "";
	var list_doc_idSeguridad = [];

	

	///Transacción
	SrvComboTabla.ObtenerFiltro({
			Titulo: "Transacción",
			Nombre: 'Documentos_Electronicos_Transaccion',
			urlapi: '/api/Transacciones/Consultar?valida_permiso=false',
			index: 0,
			LargoCodigo: 3,
			LargoTexto: 9,
		}
	).then(function (Datos) {
		$scope.Documento_Electronico_Transaccion = Datos;
		setTimeout(function () {
				$("#txt_filtro_Documento_Electronico_Transaccion").focus();
		}, 1000);

	});

	$scope.ButtonOptionsConsultar = {
		text: 'Consultar',
		type: 'default',
		onClick: function (e) {
			ObtenerPorTransaccion(txt_filtro_Documento_Electronico_Transaccion);
		}
	};

	$("#BtnEnvioDian").dxDropDownButton({
		text: "ENVIAR",
		type: 'default',
		onClick: function (e) {
			EnviarDian()
			
		}
		
	});

	//Obtener lista de documentos
	function ObtenerPorTransaccion(codigo_transaccion) {
		SrvDocumentos.ObtenerPorTransaccion(codigo_transaccion).then(function (Documentos) {
			Documentos = Documentos.Datos;
			$("#ListagridDocumentosElectronicos").dxDataGrid({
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
				onToolbarPreparing: function (e) {
					var dataGrid = e.component;

					e.toolbarOptions.items.unshift({

						location: "after",
						widget: "dxButton",
						options: {
							icon: "refresh",
							onClick: function () {
								ObtenerPorTransaccion(txt_filtro_Documento_Electronico_Transaccion);
							}
						}
					})
					
				},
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
				}, {
					caption: "Enviar",
					dataField: "IntEnviar",
					width: "6%",
					allowFiltering: false,
					allowSorting: false,
					cellTemplate: function (container, options) {
						$("<div>").append(
							$("<label></label>").dxCheckBox({
								value: true,
								onValueChanged: function (data) {

									if (data.value) {
										list_doc_idSeguridad.push(options.data.IdSeguridad);
										datos_seleccion_pago.push(options.data);
									} else {
										var i = list_doc_idSeguridad.length;

										for (var i = 0; i < list_doc_idSeguridad.length; i++) {

											if (list_doc_idSeguridad[i].IdSeguridad == options.data.IdSeguridad) {
												list_doc_idSeguridad.splice(i, 1);
											}
										}
									}
								}
							})).appendTo(container);
					}
				}, {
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
					dataField: "Nombre_Tercero",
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

			if (datos.IntEstadoFacturaE > 0) {
				//Aqui consulta la ruta segun el ambiente que tenga la transaccion
				SrvPSConfiguraciones.ObtenerUrl(datos.IntEstadoFacturaE,2).then(function (datos_ambiente) {
					$("#lbl_documento_estado_Dian").text(datos_ambiente);
				});
			} else {
				DevExpress.ui.notify("Transacción sin configurar el ambiente", 'error', 6000);
			}
			
		});
	}

	//Enviar documento a la Plataforma de FE
	EnviarDian = function () {

		if (list_doc_idSeguridad.length > 0 || list_doc_idSeguridad != undefined) {

			SrvDocumentosElectronicos.Enviar_FE(list_doc_idSeguridad, txt_filtro_Documento_Electronico_Transaccion).then(function (data) {
				if (data[0].Enviado == true) {
					DevExpress.ui.notify("El documento se sincronizó correctamente a la DIAN", 'success', 3000);
				} else {
					DevExpress.ui.notify(data[0].Strmensaje, 'error', 6000);
				}

			});
		} else {
			DevExpress.ui.notify("Documento invalido", 'error', 3000);
		}
	}

});
