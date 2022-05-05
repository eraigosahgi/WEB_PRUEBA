
var dataGridReporte;

var seleccion;
var indexSeleccionado = 0;
var IdSeleccionado;

var gridDatos;

app.controller('ReportesController', function ReportesController($scope, $rootScope, $location, SrvComboTabla, SrvPlantillas) {

	var txt_hgi_Fecha_Desde_Reporte_Documentos = new Date().toDateString();
	var txt_hgi_Fecha_Hasta_Reporte_Documentos = new Date().toDateString();
	var txt_hgi_Reporte_Documentos;
	var txt_hgi_Plantilla_Filtros;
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
		Nombre: 'Usuario',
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
			SrvPlantillas.CopiarPlantilla(txt_hgi_Reporte_Documentos, txt_hgi_Plantilla_Filtros, txt_hgi_Usuario).then(function (result) {
				LoadSwalBasic('success', 'Notificación', "Plantilla copiada con éxito para el usuario " + txt_hgi_Usuario, 'btn btn-success', 'Aceptar');
			});
		}
	});

	$("#txtReporteTitulo").dxTextBox({
		value: "",
		showClearButton: true,
		placeholder: "Título del Reporte",
		onValueChanged: function (data) {
			txt_hgi_Titulo_Reporte = data.value;
		}
	});

	//Consultar lista de Reportes a los que tiene permiso	
	//SrvReportes.ObtenerReportes("2310411").then(function (result) {
	$('#Lista_Reportes').dxSelectBox({
		placeholder: "Seleccione el Reporte",
		dataSource: new DevExpress.data.ArrayStore({
			//data: result,
			key: "Opcion"
		}),
		displayExpr: "Descripcion",
		valueExpr: "Opcion",
		onValueChanged: function (data) {
			txt_hgi_Reporte_Documentos = data.value;
			var datos_item = data.component.option('selectedItem');
			Ingresar = datos_item.Ingresar;
			Editar = datos_item.Editar;
			Eliminar = datos_item.Eliminar;
			titulo_Reporte_defecto = datos_item.Descripcion;
			$("#txtReporteTitulo").dxTextBox({
				value: titulo_Reporte_defecto,
			});
			//*******************
			Evento_Lista_Reportes();
			//*******************
		}
	})

	//dataGridReporte.option({ disabled: true });
	$("#BtnGuardarPlantillaReporte").dxButton({
		icon: "save",
		hint: "Guardar Plantilla",
		onClick: function (e) {
			if (!txt_hgi_Reporte_Documentos)
				LoadSwalBasic('error', 'Notificación', "Debe seleccionar un Reporte para guardar la plantilla.", 'btn btn-danger', 'Aceptar');
			else if (!txt_hgi_Plantilla_Filtros)
				LoadSwalBasic('error', 'Notificación', "Debe seleccionar o digitar el nombre de plantilla para continuar.", 'btn btn-danger', 'Aceptar');
			else {
				var filtros = ConstruirFiltros();
				SrvPlantillas.Guardar(filtros).then(function (result) {
					CargarPlantillasReporte();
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
				SrvPlantillas.Eliminar(txt_hgi_Reporte_Documentos, txt_hgi_Plantilla_Filtros).then(function (result) {
					Evento_Lista_Reportes();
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
		if (txt_hgi_Reporte_Documentos) {
			SrvReportes.ObtenerCampos(txt_hgi_Reporte_Documentos).then(function (result) {
				$("#txtReporteTitulo").dxTextBox({
					value: titulo_Reporte_defecto,
				});
				CargarFiltros(result);
				dataGridReporte.option({ disabled: false });
				$('#Lista_Plantillas').dxSelectBox({ value: null });
				CargarPlantillasReporte();
			});
		}
	}

	//function CargarPlantillasReporte() {
	//	SrvPlantillas.ObtenerPlantillasReporte(txt_hgi_Reporte_Documentos).then(function (result) {
	//		$("#BtnGuardarPlantillaReporte").dxButton({ disabled: (Editar) ? false : true });
	//		$("#BtnEliminarPlantillaReporte").dxButton({ disabled: (Eliminar) ? false : true });
	//		$("#BtnCopiarPlantillaReporte").dxButton({ disabled: (Editar) ? false : true });
	//		$('#Lista_Plantillas').dxSelectBox({
	//			placeholder: "Seleccione una Plantilla",
	//			dataSource: new DevExpress.data.ArrayStore({
	//				data: result,
	//				key: "IdSeguridad"
	//			}),
	//			displayExpr: "Plantilla",
	//			valueExpr: "IdSeguridad",
	//			acceptCustomValue: true,
	//			searchEnabled: true,
	//			inputAttr: {
	//				id: "SlbListaPlantillas",
	//			},
	//			onFocusOut: function (data) {
	//				$('#Lista_Plantillas').dxSelectBox({ placeholder: "" });
	//				$('#SlbListaPlantillas').val(txt_hgi_Plantilla_Filtros);
	//			},
	//			onKeyUp: function (data) {
	//				txt_hgi_Plantilla_Filtros = $('#SlbListaPlantillas').val();
	//			},
	//			onValueChanged: function (data) {
	//				if (data.value != undefined) {
	//					var datos_item = data.component.option('selectedItem');
	//					txt_hgi_Plantilla_Filtros = datos_item.Plantilla;
	//					CargarPlantillaFiltros(datos_item);
	//				} else
	//					txt_hgi_Plantilla_Filtros = data.component.option('selectedItem');
	//			}
	//		});
	//	});
	//}




	$("#BtnGenerar").dxButton({
		stylingMode: "contained",
		text: "Generar",
		type: "success",
		width: 120,
		onClick: function (e) {
			const parametros = $('#filterBuilder').dxFilterBuilder('instance').option('value');

			window.jsPDF = window.jspdf.jsPDF;
			applyPlugin(window.jsPDF);

			$('#wait').show();
			$.ajax({
				url: sessionStorage.getItem("RutaServicios") + '/api/Reportes/Consultar?parametros=' + parametros + '&tipo_fecha=' + txt_hgi_Tipo_Fecha_Reporte_Documentos + '&fecha_desde=' + txt_hgi_Fecha_Desde_Reporte_Documentos + '&fecha_hasta=' + txt_hgi_Fecha_Hasta_Reporte_Documentos, type: 'GET',
				headers:
				{
					'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
				},
				success: function (datos) {
					$('#wait').hide();
					console.log(datos);
					gridDatos = $('#dataGridReporte').dxDataGrid({
						dataSource: datos,
						onInitialized(e) {
							e.component.option("stateStoring.ignoreColumnOptionNames", ["filterValues"]);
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



				}, error: function (error) {
					$('#wait').hide();
					LoadSwalBasic("error", "Error en el proceso de consulta", error.responseText, 'btn-btn-danger', 'Aceptar');
				}
			});
		}
	});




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



	//Consultar Los filtros
	$.ajax({
		url: sessionStorage.getItem("RutaServicios") + '/api/Reportes/ConsultarFiltros', type: 'GET',
		headers:
		{
			'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
		},
		success: function (datos) {




			DevExpress.localization.locale('es');

			$("#filterBuilder").dxFilterBuilder({
				fields: datos,
				groupOperationDescriptions: {
					and: "Donde"
				},
				filterOperationDescriptions: {
					equal: "=",
				},
			});

		}, error: function (error) {
			LoadSwalBasic("error", "Error en el proceso de consulta", error);
		}
	});
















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
