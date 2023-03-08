app.controller('DocumentosElectronicosAdquirienteController', function DocumentosElectronicosAdquirienteController($scope, $rootScope, $location, SrvComboTabla, SrvListaGenerica, SrvDatosFijos, SrvDocumentos, SrvTransacciones, SrvDocumentosElectronicos, SrvPSConfiguraciones) {

	var datos_usuario = JSON.parse(sessionStorage.getItem("DatosUsuario"));
	var anyo = datos_usuario[0].IntAnoAd, periodo = datos_usuario[0].IntPeriodoAd;
	var fecha_inicial_periodo = new Date(anyo, periodo - 1, 1).toDateString(), fecha_final_periodo = new Date(anyo, periodo, 0).toDateString();

	var GrupoValidarCargaDocsAdquiriente = "GrupoValidarCargaDocsAdquiriente";
	var GrupoValidarCargaProcesadosAdquiriente = "GrupoValidarCargaProcesadosAdquiriente";
	var tipo_doc_consulta, estado_consulta, fecha_inicio = fecha_inicial_periodo, fecha_fin = fecha_final_periodo, url_fe, fecha_inicio_procesados = fecha_inicial_periodo, fecha_fin_procesados = fecha_final_periodo;
	var lista_items_seleccionados = [];

	$("#summary_DocsAdquirienteFE").dxValidationSummary({ validationGroup: GrupoValidarCargaDocsAdquiriente });
	$("#summary_DocsProcesadosAdquirienteFE").dxValidationSummary({ validationGroup: GrupoValidarCargaProcesadosAdquiriente });

	//Tipo Documento Electrónico
    SrvListaGenerica.ObtenerFiltro({
		Titulo: 'Tipo de documento electrónico',
		Nombre: 'Documentos_Adquiriente_Tipo_Documento',
		urlapi: '/api/DatosFijos/ConsultarTipoDocumentoElectronicoNew/',
		index: 1,
		LargoCodigo: 3,
		LargoTexto: 9,
		Campo_Codigo: "Codigo",
		Campo_Descripcion: "Descripcion",
		Nombre_Function: "ConsultarDocumentosPorGestionar();",
	}).then(function (Datos) {
		$scope.Documentos_Adquiriente_Tipo_Documento = Datos;
		setTimeout(function () {
			$("#txt_filtro_Documentos_Adquiriente_Tipo_Documento").focus();
		}, 1000);
	});

	//Transacción
    SrvListaGenerica.ObtenerFiltro({
		Titulo: "Transacción",
		Nombre: 'Documentos_Adquiriente_Transaccion',
		urlapi: '/api/Transacciones/ObtenerLista?valida_permiso=false',
		index: 2,
		LargoCodigo: 3,
		LargoTexto: 9,
		Campo_Codigo: "IntIdTransaccion",
		Campo_Descripcion: "StrDescripcion",
	}).then(function (Datos) {
		$scope.Documentos_Adquiriente_Transaccion = Datos;
	});

	$('#txt_filtro_Documentos_Adquiriente_Tipo_Documento').focus();

	$scope.ButtonAdquirienteProcesarDocumentos = {
		text: 'Procesar Documentos',
		type: 'normal',
		icon: "rename",
		width: 280,
		tabIndex: 3,
		onClick: function (e) {
			ProcesarDocumentos();
		}
	};

	$scope.ButtonAdquirienteMarcarProcesados = {
		text: 'Marcar Procesados',
		type: 'normal',
		icon: "fieldchooser",
		width: 280,
		onClick: function (e) {
			MarcarProcesados();
		}
	};

	$scope.ButtonAdquirienteConsultarDocFE = {
		text: 'Consultar Doc.FE',
		type: 'normal',
		icon: "search",
		width: 280,
		onClick: function (e) {
			SrvPSConfiguraciones.ObtenerUrlConValidacionFE(1, 2).then(function (datos_ambiente) {
				abrirModal('modal_consultar_doc_fe');
				url_fe = datos_ambiente;
				$("#lbl_RutaFE_Adquiriente_FE").text(datos_ambiente);
			});

		}
	};

	DocumentosGestionados();

	/*FILTROS PROCESADOS*/
	$("#Date_Inicial_Procesados_Adquiriente").dxDateBox({
		value: fecha_inicial_periodo,
		width: '100%',
		displayFormat: "yyyy-MM-dd",
		onValueChanged: function (data) {
			fecha_inicio_procesados = new Date(data.value).toISOString();
			$("#Date_Final_Procesados_Adquiriente").dxDateBox({ min: fecha_inicio_procesados });
		}
	}).dxValidator({
		validationGroup: GrupoValidarCargaProcesadosAdquiriente,
		validationRules: [{
			type: 'required',
			message: 'La Fecha Inicial es requerida.',
		}],
	});

	$("#Date_Final_Procesados_Adquiriente").dxDateBox({
		value: fecha_final_periodo,
		width: '100%',
		displayFormat: "yyyy-MM-dd",
		onValueChanged: function (data) {
			fecha_fin_procesados = new Date(data.value).toISOString();
			$("#Date_Inicial_Procesados_Adquiriente").dxDateBox({ max: fecha_fin_procesados });
		}
	}).dxValidator({
		validationGroup: GrupoValidarCargaProcesadosAdquiriente,
		validationRules: [{
			type: 'required',
			message: 'La Fecha Final es requerida.',
		}],
	});

	$("#BtnAdquirienteDocumentosProcesados").dxButton({
		icon: 'search',
		text: "Consultar",
		type: "normal",
		validationGroup: GrupoValidarCargaProcesadosAdquiriente,
		onClick: function (e) {
			var result = e.validationGroup.validate();
			if (result.isValid) {

				SrvDocumentosElectronicos.ConsultaDocAdquiriente(1, fecha_inicio_procesados, fecha_fin_procesados, 2).then(function (Datos) {
					CargarGridDocumentosProcesados(Datos);
				});

			}
		}
	});

	/*FILTROS MODAL*/
	SrvDatosFijos.ConsultarTipoDocumentoElectronico().then(function (Datos) {
		$("#Documentos_Adquiriente_Tipo_Doc_modal").dxSelectBox({
			//TabIndex: 100,
			dataSource: Datos,
			displayExpr: "Descripcion",
			valueExpr: "Codigo",
			searchEnabled: true,
			onValueChanged: function (data) {
				tipo_doc_consulta = data.value;
			}
		}).dxValidator({
			validationGroup: GrupoValidarCargaDocsAdquiriente,
			validationRules: [{
				type: "required",
				message: "El Tipo de Documento es requerido."
			}]
		});
	});

	SrvDatosFijos.ConsultarEstadosProcesoPagosE().then(function (Datos) {
		estado_consulta = Datos[0].Codigo;
		$("#Documentos_Adquiriente_Estado_Pago_modal").dxSelectBox({
			//TabIndex: 100,
			dataSource: Datos,
			displayExpr: "Descripcion",
			valueExpr: "Codigo",
			value: Datos[0].Codigo,
			searchEnabled: true,
			onValueChanged: function (data) {
				estado_consulta = data.value;
			}
		}).dxValidator({
			validationGroup: GrupoValidarCargaDocsAdquiriente,
			validationRules: [{
				type: "required",
				message: "El Estado es requerido."
			}]
		});
	});

	$("#Date_Inicial_Consulta_Adquiriente").dxDateBox({
		value: fecha_inicial_periodo,
		width: '100%',
		displayFormat: "yyyy-MM-dd",
		onValueChanged: function (data) {
			fecha_inicio = new Date(data.value).toISOString();
			$("#Date_Final_Consulta_Adquiriente").dxDateBox({ min: fecha_inicio });
		}
	}).dxValidator({
		validationGroup: GrupoValidarCargaDocsAdquiriente,
		validationRules: [{
			type: 'required',
			message: 'La Fecha Inicial es requerida.',
		}],
	});

	$("#Date_Final_Consulta_Adquiriente").dxDateBox({
		value: fecha_final_periodo,
		width: '100%',
		displayFormat: "yyyy-MM-dd",
		onValueChanged: function (data) {
			fecha_fin = new Date(data.value).toISOString();
			$("#Date_Inicial_Consulta_Adquiriente").dxDateBox({ max: fecha_fin });
		}
	}).dxValidator({
		validationGroup: GrupoValidarCargaDocsAdquiriente,
		validationRules: [{
			type: 'required',
			message: 'La Fecha Final es requerida.',
		}],
	});

	$("#BtnCargarDocsAdquiriente").dxButton({
		icon: 'download',
		text: "Cargar",
		type: "default",
		validationGroup: GrupoValidarCargaDocsAdquiriente,
		onClick: function (e) {
			var result = e.validationGroup.validate();
			if (result.isValid) {

				SrvDocumentosElectronicos.Adquiriente(tipo_doc_consulta, fecha_inicio, fecha_fin, estado_consulta, url_fe).then(function (Datos) {
					Set_Documentos_Adquiriente_Tipo_Documento(tipo_doc_consulta);
					cerrarModal('modal_consultar_doc_fe');
					CargarGridDocumentos(Datos);
				});

			}
		}
	});

	$("#BtnCancelarConsultaDocAdquiriente").dxButton({
		text: 'Cerrar',
		type: 'normal',
		icon: "close",
		onClick: function (e) {
			cerrarModal('modal_consultar_doc_fe');
		}
	});

	/*CONSULTAR*/
	function DocumentosPorGestionar() {
		SrvDocumentosElectronicos.ConsultaDocAdquiriente(tipo_doc_consulta, fecha_inicial_periodo, fecha_final_periodo, 1).then(function (Datos) {
			CargarGridDocumentos(Datos);
		});
	}

	function DocumentosGestionados() {
		SrvDocumentosElectronicos.ConsultaDocAdquiriente(1, fecha_inicio, fecha_fin, 2).then(function (Datos) {
			CargarGridDocumentosProcesados(Datos);
		});
	}

	/*CARGAR GRIDS*/
	function CargarGridDocumentos(Datos) {
		lista_items_seleccionados = [];
		$("#GridDocumentosAdquiriente").dxDataGrid({
			dataSource: Datos,
			rowAlternationEnabled: true,
			showRowLines: true,
			showColumnLines: true,
			showBorders: true,
			focusedRowEnabled: true,
			allowColumnResizing: true,
			keyExpr: "IdDocumento",
			selection: {
				mode: "multiple"
			},
			//Guarda la seleccion de item.
			onSelectionChanged: function (selectedItems) {
				lista_items_seleccionados = selectedItems.selectedRowsData;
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
			onCellPrepared: function (options) {
				var fieldData = options.value,
					fieldHtml = "";
				try {


					if (options.column.dataField == "IntNeto") {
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
				dataField: "IdDocumento",
				visible: false
			}, {
				caption: "Doc Adquiriente",
				dataField: "DocAdquiriente",
				dataType: "string"
			}, {
				caption: "Tercero",
				dataField: "Tercero",
				dataType: "string"
			}, {
				caption: "Nombre Tercero",
				dataField: "NombreTercero",
				dataType: "string"
			}, {
				caption: "Fecha",
				dataField: "Fecha",
				dataType: "date",
				format: "yyyy-MM-dd",
			}, {
				caption: "Mensaje",
				dataField: "Mensaje",
			}, {
				caption: "Archivos",
				width: "auto",
				cellTemplate: function (container, options) {

					var linkAcuse = (options.data.RutaAcuse != null && options.data.RutaAcuse != "") ? '<a style="margin-left:8px; display: inline-block;"   href="' + options.data.RutaAcuse + '" target="_blank"; class="icon-file-pdf" title="ver Acuse"></a>' : ""
					var linkXML = (options.data.RutaXML != null && options.data.RutaXML != "") ? '<a style="margin-left:8px; display: inline-block;"   href="' + options.data.RutaXML + '" target="_blank"; class="icon-file-xml" title="ver XML"></a>' : ""

					$("<div>").append(
							$(linkAcuse).dxButton({
								elementAttr: { title: "Vista Previa" },
								onClick: function () {

									window.open(options.data.RutaAcuse);

								}
							}).removeClass("dx-button dx-button-normal dx-widget")
					).append(
							$(linkXML).dxButton({
								onClick: function () {
									window.open(options.data.RutaXML);
								}
							}).removeClass("dx-button dx-button-normal dx-widget")
					).append($("")).appendTo(container);
				}
			}
			]
		});

		$("#GridDocumentosAdquiriente").dxDataGrid("instance").clearSelection();
		$("#GridDocumentosAdquiriente").dxDataGrid("instance").refresh();
	}

	function CargarGridDocumentosProcesados(Datos) {
		$("#GridDocumentosProcesadosAdquiriente").dxDataGrid({
			dataSource: Datos,
			rowAlternationEnabled: true,
			showRowLines: true,
			showColumnLines: true,
			showBorders: true,
			focusedRowEnabled: true,
			allowColumnResizing: true,
			keyExpr: "IdDocumento",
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
			columns: [
			{
				dataField: "IdDocumento",
				visible: false
			},
			 {
			 	caption: "Transacción",
			 	dataField: "Transaccion",
			 	dataType: "string"
			 },
			  {
			  	caption: "Documento",
			  	dataField: "Documento",
			  	dataType: "string"
			  }, {
			  	caption: "Doc Adquiriente",
			  	dataField: "DocAdquiriente",
			  	dataType: "string"
			  }, {
			  	caption: "Tercero",
			  	dataField: "Tercero",
			  	dataType: "string"
			  }, {
			  	caption: "Nombre Tercero",
			  	dataField: "NombreTercero",
			  	dataType: "string"
			  }, {
			  	caption: "Fecha",
			  	dataField: "Fecha",
			  	dataType: "date",
			  	format: "yyyy-MM-dd",
			  }, {
			  	caption: "Mensaje",
			  	dataField: "Mensaje",
			  }, {
			  	caption: "Archivos",
			  	width: "auto",
			  	cellTemplate: function (container, options) {

			  		var linkAcuse = (options.data.RutaAcuse != null && options.data.RutaAcuse != "") ? '<a style="margin-left:8px; display: inline-block;"   href="' + options.data.RutaAcuse + '" target="_blank"; class="icon-file-pdf" title="ver Acuse"></a>' : ""
			  		var linkXML = (options.data.RutaXML != null && options.data.RutaXML != "") ? '<a style="margin-left:8px; display: inline-block;"   href="' + options.data.RutaXML + '" target="_blank"; class="icon-file-xml" title="ver XML"></a>' : ""

			  		$("<div>").append(
							$(linkAcuse).dxButton({
								elementAttr: { title: "Vista Previa" },
								onClick: function () {

									window.open(options.data.RutaAcuse);

								}
							}).removeClass("dx-button dx-button-normal dx-widget")
					).append(
							$(linkXML).dxButton({
								onClick: function () {
									window.open(options.data.RutaXML);
								}
							}).removeClass("dx-button dx-button-normal dx-widget")
					).append($("")).appendTo(container);
			  	}
			  }
			]
		});

		$("#GridDocumentosProcesadosAdquiriente").dxDataGrid("instance").refresh();
	}

	/*FUNCIONES BOTONES*/
	function MarcarProcesados() {
		if (lista_items_seleccionados.length == 0)
			LoadSwalBasic('warning', 'Notificación', "Debe seleccionar al menos un item para continuar.", 'btn btn-warning', 'Aceptar');
		else {
			SrvDocumentosElectronicos.MarcarDocsProcesadosAdquiriente(lista_items_seleccionados, txt_hgi_Documentos_Adquiriente_Tipo_Documento, fecha_inicio, fecha_fin).then(function (Datos) {
				CargarGridDocumentos(Datos);
				lista_items_seleccionados = [];
				DocumentosGestionados();
			});
		}
	}

	function ProcesarDocumentos() {
		if (txt_hgi_Documentos_Adquiriente_Transaccion == "")
			LoadSwalBasic('warning', 'Notificación', "Debe seleccionar la Transacción para continuar.", 'btn btn-warning', 'Aceptar');
		else if (lista_items_seleccionados.length == 0)
			LoadSwalBasic('warning', 'Notificación', "Debe seleccionar al menos un item para continuar.", 'btn btn-warning', 'Aceptar');
		else {
			SrvDocumentosElectronicos.ProcesarDocumentosAdquiriente(lista_items_seleccionados, txt_hgi_Documentos_Adquiriente_Transaccion).then(function (Datos) {
				lista_items_seleccionados = [];
				DocumentosPorGestionar();
				DocumentosGestionados();
			});
		}
	}

	/*FUNCIONES COMBO-TABLA*/
	$scope.TeclaEnterConsultarDocumentosPorGestionar = function (Codigo) {
		tipo_doc_consulta = Codigo;
		DocumentosPorGestionar();
	}

});

function ConsultarDocumentosPorGestionar() {
	angular.element('#DocumentosElectronicosAdquirienteController').scope().TeclaEnterConsultarDocumentosPorGestionar(txt_hgi_Documentos_Adquiriente_Tipo_Documento);
}