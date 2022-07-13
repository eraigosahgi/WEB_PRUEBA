
var dataGridReporte;

var seleccion;
var indexSeleccionado = 0;
var IdSeleccionado;

var gridDatos;

var txt_hgi_Plantilla_Filtros;

app.controller('ReportesController', function ReportesController($scope, $rootScope, $location, SrvComboTabla, SrvReportes, SrvPlantillasReportes) {


	function LimpiarConsultaReportes() {

		ActivaroInactivarGuardarGrid(false);
		//try {
		//	$('#filterBuilder').dxFilterBuilder('instance').option('value', null);
		//} catch (e) {

		//}
	}




	var txt_hgi_Fecha_Desde_Reporte_Documentos = new Date().toDateString();
	var txt_hgi_Fecha_Hasta_Reporte_Documentos = new Date().toDateString();
	var txt_hgi_Reporte_Documentos;

	var txt_hgi_Titulo_Reporte;
	var Ingresar, Editar, Eliminar, titulo_Reporte_defecto;
	var txt_hgi_Tipo_Fecha_Reporte_Documentos = "Periodo";
	var txt_hgi_Expresado_En = "Pesos";
	var combotablaGenerico;

	//Se definen titulos para la pagina y su ubicación
	$('#lbltituloPagina').text("Reportes");
	$('#lblRutaPagina').text("Reportes");


	$('#Lista_Reportes').dxSelectBox({
		placeholder: "",
	});

	$('#Lista_Plantillas').dxSelectBox({
		placeholder: "Seleccione una Plantilla",
	});

	SrvComboTabla.ObtenerFiltro({
		Nombre: 'Reporte_Usuario',
		Titulo: 'Usuario',
		urlapi: '/api/Usuarios/Consultar?valida_permiso=false',
		ValidarVacio: true,
		index: 1,
		LargoCodigo: 3,
		LargoTexto: 9,
	}).then(function (Datos) {
		$scope.txtPlantillaFiltros_Usuario = Datos;
	});

	$("#BtnCancelarCopiaPlantillaFiltros").dxButton({
		icon: "close",
		text: "Cerrar",
		type: "normal",
		onClick: function (e) {
			cerrarModal('modal_CopiaPlantillaFiltros');
		}
	});

	$("#BtnGuardarCopiaPlantillaFiltros").dxButton({
		icon: "copy",
		text: "Copiar",
		type: "default",
		onClick: function (e) {
			cerrarModal('modal_CopiaPlantillaFiltros');
			SrvPlantillasReportes.CopiarPlantilla(txt_hgi_Reporte_Documentos, txt_hgi_Plantilla_Filtros, txt_hgi_Reporte_Usuario).then(function (result) {
				LoadSwalBasic('success', 'Notificación', "Plantilla copiada con éxito para el usuario " + txt_hgi_Reporte_Usuario, 'btn btn-success', 'Aceptar');
			});
		}
	});

	$("#txtReporteTitulo").dxTextBox({
		value: "",
		showClearButton: true,
		placeholder: "Nombre para guardar la plantilla",
		onValueChanged: function (data) {
			txt_hgi_Titulo_Reporte = data.value;
		}
	});

	//Consultar lista de Reportes a los que tiene permiso	
	SrvReportes.ObtenerReportes("2310411").then(function (result) {
		$('#Lista_Reportes').dxSelectBox({
			placeholder: "Seleccione el Reporte",
			dataSource: new DevExpress.data.ArrayStore({
				data: result.Datos,
				key: "StrIdReporte"
			}),
			displayExpr: "StrDescripcion",
			valueExpr: "StrIdReporte",
			onValueChanged: function (data) {
				txt_hgi_Reporte_Documentos = data.value;
				var datos_item = data.component.option('selectedItem');
				Ingresar = datos_item.Ingresar;
				Editar = datos_item.Editar;
				Eliminar = datos_item.Eliminar;
				titulo_Reporte_defecto = datos_item.StrDescripcion;
				$('#Lista_Plantillas').dxSelectBox({ value: '' });
				//*******************
				Evento_Lista_Reportes();
				//*******************
			}
		})
	});

	//dataGridReporte.option({ disabled: true });
	$("#BtnGuardarPlantillaReporte").dxButton({
		icon: "save",
		hint: "Guardar Plantilla",
		onClick: function (e) {
			if (!txt_hgi_Reporte_Documentos)
				LoadSwalBasic('error', 'Notificación', "Debe seleccionar un Reporte para guardar la plantilla.", 'btn btn-danger', 'Aceptar');
			else if (!$('#SlbListaPlantillas').val())
				LoadSwalBasic('error', 'Notificación', "Debe seleccionar o digitar el nombre de plantilla para continuar.", 'btn btn-danger', 'Aceptar');
			else {


				var filstros = "";

				try {
					filstros = JSON.stringify($('#filterBuilder').dxFilterBuilder('instance').option('value'));
				} catch (e) {

				}


				var plantilla_usuario =
							  {
							  	StrIdReporte: txt_hgi_Reporte_Documentos,
							  	StrPlantilla: $('#SlbListaPlantillas').val(),
							  	StrPlantillaFiltros: filstros,
							  	StrPlantillaCampos: ''
							  };


				SrvPlantillasReportes.Guardar(plantilla_usuario).then(function (result) {
					CargarPlantillasReporte();
					$('#Lista_Plantillas').dxSelectBox({ value: $('#SlbListaPlantillas').val() });
					ActivaroInactivarGuardarGrid(true);
				});
			}
		}
	});
	$("#BtnEliminarPlantillaReporte").dxButton({
		icon: "clear",
		hint: "Eliminar Plantilla",
		onClick: function (e) {
			if (!txt_hgi_Reporte_Documentos)
				LoadSwalBasic('error', 'Notificación', "Debe seleccionar un Reporte para eliminar la plantilla.", 'btn btn-danger', 'Aceptar');
			else if (!txt_hgi_Plantilla_Filtros)
				LoadSwalBasic('error', 'Notificación', "Debe seleccionar una plantilla para continuar.", 'btn btn-danger', 'Aceptar');
			else {
				SrvPlantillasReportes.Eliminar(txt_hgi_Reporte_Documentos, txt_hgi_Plantilla_Filtros).then(function (result) {
					Evento_Lista_Reportes();
					$('#Lista_Plantillas').dxSelectBox({ value: '' });
				});
			}
		}
	});
	$("#BtnCopiarPlantillaReporte").dxButton({
		icon: "copy",
		hint: "Copiar Plantilla",
		onClick: function (e) {
			if (!txt_hgi_Reporte_Documentos)
				LoadSwalBasic('error', 'Notificación', "Debe seleccionar un Reporte para copiar la plantilla.", 'btn btn-danger', 'Aceptar');
			else if (!txt_hgi_Plantilla_Filtros)
				LoadSwalBasic('error', 'Notificación', "Debe seleccionar una plantilla para continuar.", 'btn btn-danger', 'Aceptar');
			else {
				abrirModal("modal_CopiaPlantillaFiltros");
			}
		}
	});
	$("#BtnCargarPlantillaDefectoReporte").dxButton({
		icon: "refresh",
		hint: "Cargar Plantilla Defecto",
		onClick: function (e) {
			if (!txt_hgi_Reporte_Documentos)
				LoadSwalBasic('error', 'Notificación', "Debe seleccionar un Reporte para copiar la plantilla.", 'btn btn-danger', 'Aceptar');
			else {
				Evento_Lista_Reportes();
			}
		}
	});


	var data_fechas = ["Periodo", "Rango", "Fecha"];
	$("#RBFechas").dxRadioGroup({
		items: data_fechas,
		value: data_fechas[0],
		layout: "horizontal",
		onValueChanged: function (data) {
			txt_hgi_Tipo_Fecha_Reporte_Documentos = data.value;
			if (data.value == "Periodo") {
				$("#FechaDesde").dxDateBox({ visible: false });
				$("#FechaHasta").dxDateBox({ visible: false });
			}
			if (data.value == "Rango") {
				$("#FechaDesde").dxDateBox({ visible: true });
				$("#FechaHasta").dxDateBox({ visible: true });
			}
			if (data.value == "Fecha") {
				$("#FechaDesde").dxDateBox({ visible: true });
				$("#FechaHasta").dxDateBox({ visible: false });
			}
		}
	});
	$("#FechaDesde").dxDateBox({
		type: "date",
		visible: false,
		value: new Date().toDateString(),
		displayFormat: "yyyy-MM-dd",
		onValueChanged: function (data) {
			if (data.value == "" || data.value == null) {
				txt_hgi_Fecha_Desde_Reporte_Documentos = null;
			} else {
				txt_hgi_Fecha_Desde_Reporte_Documentos = new Date(data.value).toDateString();
			}
		}
		, onKeyDown: function (data) {
		}
	});
	$("#FechaHasta").dxDateBox({
		type: "date",
		visible: false,
		value: new Date().toDateString(),
		displayFormat: "yyyy-MM-dd",
		onValueChanged: function (data) {
			if (data.value == "" || data.value == null) {
				txt_hgi_Fecha_Hasta_Reporte_Documentos = null;
			} else {
				txt_hgi_Fecha_Hasta_Reporte_Documentos = new Date(data.value).toDateString();
			}
		}
		, onKeyDown: function (data) {
		}
	});

	function Evento_Lista_Reportes() {
		ActivaroInactivarGuardarGrid(false);
		LimpiarConsultaReportes();

		if (txt_hgi_Reporte_Documentos) {
			//Consultar Los filtros
			$.ajax({
				url: sessionStorage.getItem("RutaServicios") + '/api/Reportes/ConsultarFiltros?reporte=' + txt_hgi_Reporte_Documentos, type: 'GET',
				headers:
				{
					'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
				},
				success: function (datos) {

					try {


						$('#filterBuilder').dxFilterBuilder('instance').option('value', null);


					} catch (e) {

					}


					DevExpress.localization.locale('es');

					$("#filterBuilder").dxFilterBuilder({
						fields: datos,
						groupOperationDescriptions: {
							and: "Donde"
						},
						filterOperationDescriptions: {
							equal: "=",
						},
						//customOperations: [{
						//	name: "anyof",
						//	caption: "Is any of",
						//	icon: "check",
						//	editorTemplate: function (conditionInfo) {
						//		return $("<div>").dxTagBox({
						//			value: conditionInfo.value,
						//			items: categories,
						//			onValueChanged: function (e) {
						//				conditionInfo.setValue(e.value && e.value.length ? e.value : null);
						//			},
						//			width: "auto"
						//		});
						//	},
						//	calculateFilterExpression: function (filterValue, field) {
						//		return filterValue && filterValue.length
						//			&& Array.prototype.concat.apply([], filterValue.map(function (value) {
						//				return [[field.dataField, "=", value], "or"];
						//			})).slice(0, -1);
						//	}
						//}]
					});

				}, error: function (error) {
					LoadSwalBasic("error", "Error en el proceso de consulta", error);
				}
			});

			CargarPlantillasReporte();
		}
	}

	function CargarPlantillasReporte() {
		SrvPlantillasReportes.ObtenerPlantillaReportes(txt_hgi_Reporte_Documentos).then(function (result) {
			//$("#BtnGuardarPlantillaReporte").dxButton({ disabled: !Editar});
			//$("#BtnEliminarPlantillaReporte").dxButton({ disabled: !Eliminar});
			//$("#BtnCopiarPlantillaReporte").dxButton({ disabled: !Editar });

			//$('#Lista_Plantillas').dxSelectBox({ value: '' });

			$('#Lista_Plantillas').dxSelectBox({
				placeholder: "Seleccione una Plantilla",
				dataSource: new DevExpress.data.ArrayStore({
					data: result,
					key: "IdSeguridad"
				}),
				displayExpr: "Plantilla",
				valueExpr: "IdSeguridad",
				acceptCustomValue: true,
				searchEnabled: true,
				inputAttr: {
					id: "SlbListaPlantillas",
				},
				onFocusOut: function (data) {
					$('#Lista_Plantillas').dxSelectBox({ placeholder: "" });
					$('#SlbListaPlantillas').val(txt_hgi_Plantilla_Filtros);
				},
				onKeyUp: function (data) {
					txt_hgi_Plantilla_Filtros = $('#SlbListaPlantillas').val();
				},
				onValueChanged: function (data) {
					if (data.value != undefined && data.value != "") {
						var datos_item = data.component.option('selectedItem');
						try {
							txt_hgi_Plantilla_Filtros = datos_item.Plantilla;
						} catch (e) {

						}
						$("#txtReporteTitulo").dxTextBox({ value: txt_hgi_Plantilla_Filtros });

						CargarPlantillaReportes(datos_item);
					} else
						txt_hgi_Plantilla_Filtros = data.component.option('selectedItem');
				}
			});
		});
	}

	function CargarPlantillaReportes(datos_item) {

		//$('#dataGridReporte').dxDataGrid({ dataSource: '', stateStoring: { enabled: false } });

		try {
			var datos = JSON.parse(datos_item.StrPlantillaFiltros);
		} catch (e) {

		}


		$('#filterBuilder').dxFilterBuilder('instance').option('value', datos);




	}




	$("#BtnGenerar").dxButton({
		stylingMode: "contained",
		text: "Generar",
		type: "success",
		width: 120,
		onClick: function (e) {


			if (txt_hgi_Reporte_Documentos != undefined && txt_hgi_Reporte_Documentos != "") {
				const parametros = $('#filterBuilder').dxFilterBuilder('instance').option('value');

				//window.jsPDF = window.jspdf.jsPDF;
				//applyPlugin(window.jsPDF);

				$('#wait').show();
				$.ajax({
					url: sessionStorage.getItem("RutaServicios") + '/api/Reportes/Consultar?parametros=' + parametros + '&tipo_fecha=' + txt_hgi_Tipo_Fecha_Reporte_Documentos + '&fecha_desde=' + txt_hgi_Fecha_Desde_Reporte_Documentos + '&fecha_hasta=' + txt_hgi_Fecha_Hasta_Reporte_Documentos + "&reporte=" + txt_hgi_Reporte_Documentos, type: 'GET',
					headers:
					{
						'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
					},
					success: function (datos) {

						LimpiarConsultaReportes();

						if (txt_hgi_Plantilla_Filtros != "" && txt_hgi_Plantilla_Filtros != undefined) {
							SrvPlantillasReportes.ConsultarCamposPlantilla(txt_hgi_Reporte_Documentos, txt_hgi_Plantilla_Filtros).then(function (filtros_columnas) {
								$('#wait').hide();
								consultadatos(datos, filtros_columnas);
							});
						} else {
							$('#wait').hide();
							consultadatos(datos, '');
						}

					}, error: function (error) {
						$('#wait').hide();
						LoadSwalBasic("error", "Error en el proceso de consulta", error.responseText, 'btn-btn-danger', 'Aceptar');
					}
				});
			} else {

				LoadSwalBasic('error', 'Notificación', "Debe seleccionar un reporte ", 'btn btn-danger', 'Aceptar');
			}
		}
	});

	function ActivaroInactivarGuardarGrid(valor) {
		$('#dataGridReporte').dxDataGrid({
			stateStoring: {
				enabled: valor,
				type: "custom",
				customLoad: function () {
					$('#dataGridReporte').dxDataGrid({ stateStoring: { enabled: false } });
					try {
						if (txt_hgi_Plantilla_Filtros != "" && txt_hgi_Plantilla_Filtros != undefined) {
							return JSON.parse(filtros_columnas);
						}
					} catch (e) {

					}
				},
				customSave: function (state) {
					if (txt_hgi_Plantilla_Filtros != "" && txt_hgi_Plantilla_Filtros != undefined) {
						try {
							sendStorageRequest(txt_hgi_Reporte_Documentos, txt_hgi_Plantilla_Filtros, "text", "PUT", state);
							$('#dataGridReporte').dxDataGrid({ stateStoring: { enabled: false } });
						} catch (e) {

						}
					}
				}
			},
		});
	}


	function consultadatos(datos, filtros_columnas) {
		gridDatos = $('#dataGridReporte').dxDataGrid({
			dataSource: datos,
			onInitialized(e) {
				e.component.option("stateStoring.ignoreColumnOptionNames", ["filterValues"]);
			},

			stateStoring: {
				enabled: true,
				type: "custom",
				customLoad: function () {
					$('#dataGridReporte').dxDataGrid({ stateStoring: { enabled: false } });
					try {
						if (txt_hgi_Plantilla_Filtros != "" && txt_hgi_Plantilla_Filtros != undefined) {
							return JSON.parse(filtros_columnas);
						}
					} catch (e) {

					}
				},
				customSave: function (state) {
					if (txt_hgi_Plantilla_Filtros != "" && txt_hgi_Plantilla_Filtros != undefined) {
						try {
							sendStorageRequest(txt_hgi_Reporte_Documentos, txt_hgi_Plantilla_Filtros, "text", "PUT", state);
							$('#dataGridReporte').dxDataGrid({ stateStoring: { enabled: false } });
						} catch (e) {

						}
					}
				}
			},
			groupPanel: {
				allowColumnDragging: true,
				visible: true
			},
			columnAutoWidth: true,
			rowAlternationEnabled: true,
			showRowLines: true,
			showColumnLines: true,
			showBorders: true, hoverStateEnabled: true
								, headerFilter: {
									visible: true
								}
								, allowColumnResizing: true
								, allowColumnReordering: true,
			scrolling: {
				columnRenderingMode: "virtual",
				//mode: "infinite",
				preloadEnabled: true,
				renderAsync: undefined,
				rowRenderingMode: "virtual",
				scrollByContent: true,
				scrollByThumb: true,
				showScrollbar: "always",
				useNative: "auto"
			},
			columnChooser: {
				enabled: true,
				mode: "select",
				title: "Selector de Columnas"
			},
			"export": {
				enabled: true,
				fileName: "Reporte",
				id: "BtnExportar",
				allowExportSelectedData: false, texts: { exportAll: "Exportar a Excel" }
			},
			searchPanel: {
				visible: true,
			},
			paging: {
				pageSize: 10,
			},
			pager: {
				showPageSizeSelector: true,
				allowedPageSizes: [5, 10, 20],
				showInfo: true
			},

			onToolbarPreparing: function (e) {
				e.toolbarOptions.items.unshift(
				{
					location: "after",
					widget: "dxButton",
					options: {
						icon: 'exportpdf',
						//text: 'Exportar a PDF',
						visible: false,
						onClick() {
							const doc = new jsPDF();
							DevExpress.pdfExporter.exportDataGrid({
								jsPDFDocument: doc,
								component: gridDatos,
							}).then(() => {
								doc.save('Customers.pdf');
							});
						},
					}
				})
			},
		}).dxDataGrid('instance');
	}



	function sendStorageRequest(reporte, plantilla_usuario, dataType, method, data) {
		var deferred = new $.Deferred;
		var storageRequestSettings = {
			url: sessionStorage.getItem("RutaServicios") + '/api/PlantillaReportes/Storage?reporte=' + reporte + '&plantilla_usuario=' + plantilla_usuario,
			headers: {
				//"Accept": "text/html",
				//"Content-Type": "text/html",
				'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
			},
			method: method,
			data: data ? JSON.stringify(data) : null,
			dataType: dataType,
			success: function (data) {
				deferred.resolve(data);
			},
			fail: function (error) {
				deferred.reject();
			}
		};
		$.ajax(storageRequestSettings);
		return deferred.promise();
	}


	//$('#filterBuilder').dxFilterBuilder({
	//	//fields,
	//	//value: filter,
	//});

	//$('#apply').dxButton({
	//	text: 'Aplicar Condiciones',
	//	type: 'default',
	//	onClick() {
	//		const filter = $('#filterBuilder').dxFilterBuilder('instance').option('value');
	//		$('#dataGridReporte').dxDataGrid('instance').option('filterValue', filter);
	//	},
	//});
















	//******************************Estado del Filtro
	function ConsultarCamposPlantilla(reporte, plantilla_usuario, dataType, method, data) {
		//var deferred = new $.Deferred;
		var storageRequestSettings = {
			url: sessionStorage.getItem("RutaServicios") + '/api/PlantillaReportes/Storage?reporte=' + reporte + '&plantilla_usuario=' + plantilla_usuario,
			headers:
				{
					'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
				},
			method: method,
			dataType: dataType,
			success: function (data) {
				//deferred.resolve(data);
				console.log(data);
				return data;
			},
			fail: function (error) {
				//deferred.reject();
				console.log(error);
				return error;
			}
		};
		//if (data) {
		//	storageRequestSettings.data = JSON.stringify(data);
		//}
		$.ajax(storageRequestSettings);
		//return deferred.promise();
	}

	function ActualizarCamposPlantilla(reporte, plantilla_usuario, dataType, method, datos) {

		//var plantilla_usuario =
		//					  {
		//					  	StrIdReporte: txt_hgi_Reporte_Documentos,
		//					  	StrPlantilla: txt_hgi_Titulo_Reporte,
		//					  	StrPlantillaFiltros: filstros,
		//					  	StrPlantillaCampos: ''
		//					  };

		//
		var deferred = new $.Deferred;
		var storageRequestSettings = {
			url: sessionStorage.getItem("RutaServicios") + '/api/PlantillaReportes/Storage?reporte=' + reporte + '&plantilla_usuario=' + plantilla_usuario,
			headers:
				{
					'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
				},
			//data: JSON.stringify(datos),
			method: method,
			dataType: dataType,
			success: function (data) {
				deferred.resolve(data);
			},
			fail: function (error) {
				deferred.reject();
			}
		};
		if (datos) {
			storageRequestSettings.data = JSON.stringify(datos);
		}
		$.ajax(storageRequestSettings);
		return deferred.promise();
	}

	//$(function () {
	//	$("#dataGridContainer").dxDataGrid({
	//		// ...
	//		stateStoring: {
	//			enabled: true,
	//			type: "custom",
	//			customLoad: function () {
	//				return sendStorageRequest('storageKey', 'json', 'GET');;
	//			},
	//			customSave: function (state) {
	//				sendStorageRequest('storageKey', 'text', 'PUT', state);
	//			}
	//		},
	//	});
	//})



	//***********************************************
});



function TeclaEnterReporteDocumentos_1() {

	angular.element('#ReportesController').scope().TeclaEnterReporteDocumentos_1Ctrl(txt_hgi_Lista_Filtro_1);
}

function TeclaEnterReporteDocumentos_2() {

	angular.element('#ReportesController').scope().TeclaEnterReporteDocumentos_2Ctrl(txt_hgi_Lista_Filtro_2);
}
function TeclaEnterReporteDocumentos_3() {

	angular.element('#ReportesController').scope().TeclaEnterReporteDocumentos_3Ctrl(txt_hgi_Lista_Filtro_3);
}
function TeclaEnterReporteDocumentos_4() {

	angular.element('#ReportesController').scope().TeclaEnterReporteDocumentos_4Ctrl(txt_hgi_Lista_Filtro_4);
}
function TeclaEnterReporteDocumentos_5() {

	angular.element('#ReportesController').scope().TeclaEnterReporteDocumentos_5Ctrl(txt_hgi_Lista_Filtro_5);
}
function TeclaEnterReporteDocumentos_6() {

	angular.element('#ReportesController').scope().TeclaEnterReporteDocumentos_6Ctrl(txt_hgi_Lista_Filtro_6);
}
function TeclaEnterReporteDocumentos_7() {

	angular.element('#ReportesController').scope().TeclaEnterReporteDocumentos_7Ctrl(txt_hgi_Lista_Filtro_7);
}
