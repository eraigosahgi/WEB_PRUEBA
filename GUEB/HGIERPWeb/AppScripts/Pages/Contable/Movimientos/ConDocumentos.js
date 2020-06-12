

//Controlador de consulta y gestión de ConDocumentos Contables
app.controller('ConDocumentosConsultaController', function ConDocumentosConsultaController($scope, $rootScope, $location, SrvComboTabla, SrvConDocumentos, SrvComprobantes) {

	$('#lbltituloPagina').text("Consulta de Documentos Contables");
	$('#lblRutaPagina').text("Consulta de Documentos Contables");
	var txtConDocumento_Lista_Comprobantes = "";
	var txtConDocumento_Numero_ConDocumento = "";
	var fecha_inicio = new Date().toDateString();
	var fecha_fin = new Date().toDateString();

	var now = new Date().toDateString();

	$("#ConDocumento_Consulta_FechaInicial").dxDateBox({
		value: now,
		width: '100%',
		displayFormat: "yyyy-MM-dd",
		onValueChanged: function (data) {
			fecha_inicio = new Date(data.value).toISOString();
			$("#ConDocumento_Consulta_FechaFinal").dxDateBox({ min: fecha_inicio });
		}

	});

	$("#ConDocumento_Consulta_FechaFinal").dxDateBox({
		value: now,
		width: '100%',
		displayFormat: "yyyy-MM-dd",
		onValueChanged: function (data) {
			fecha_fin = new Date(data.value).toISOString();
			$("#ConDocumento_Consulta_FechaInicial").dxDateBox({ max: fecha_fin });
		}

	});




	$("#filtros_ConDocumento_NumeroConDocumento").dxNumberBox({
		onValueChanged: function (data) {
			txtConDocumento_Numero_ConDocumento = data.value;
		}
	});

	$scope.ButtonOptionsConsultarConDocumento = {
		text: 'Consultar',
		type: 'default',
		tabIndex: 5,
		onClick: function (e) {
			ObtenerConDocumentos(txtConDocumento_Lista_Comprobantes, fecha_inicio, fecha_fin, txtConDocumento_Numero_ConDocumento);

			var filtros = {
				Comprobantes: (txtConDocumento_Lista_Comprobantes == undefined || txtConDocumento_Lista_Comprobantes == "") ? "" : txtConDocumento_Lista_Comprobantes,
				fecha_inicio: new Date(fecha_inicio).toDateString(),
				fecha_fin: new Date(fecha_fin).toDateString(),
				ConDocumento: (txtConDocumento_Numero_ConDocumento == undefined || txtConDocumento_Numero_ConDocumento == "") ? "" : txtConDocumento_Numero_ConDocumento
			};
			var filtrojson = JSON.stringify(filtros);
			sessionStorage.setItem("Filtro_ConDocumentos", filtrojson);
		}
	};


	$scope.ButtonOptionsLimpiarFiltroConDocumento = {
		icon: "clearformat",
		tabIndex: 6,
		onClick: function (e) {
			sessionStorage.removeItem("Filtro_ConDocumentos");
			$("#filtros_ConDocumento_Comprobante").dxDropDownBox({ value: "" });
			txtConDocumento_Lista_Comprobantes = "";
			$("#filtros_ConDocumento_NumeroConDocumento").dxNumberBox({ value: "" });
			$("#ConDocumento_Consulta_FechaInicial").dxDateBox({ value: new Date().toDateString() });
			$("#ConDocumento_Consulta_FechaFinal").dxDateBox({ value: new Date().toDateString() });

		},
		onInitialized: function (e) {
			setTimeout(function () {
				$('div[data-dx-button="ButtonOptionsLimpiarFiltro"]').prop('title', 'Limpiar Filtros');
			}, 1000);
		}
	};


	//Carga de Comprobantes
	SrvComprobantes.ObtenerSinPermiso().then(function (datos) {
		var ConDocumentosDatosComprobantes = function () {
			return new DevExpress.data.CustomStore({
				loadMode: "raw",
				key: "Codigo",
				load: function () {
					return JSON.parse(JSON.stringify(datos));
				}
			});
		};



		$("#filtros_ConDocumento_Comprobante").dxDropDownBox({
			dropDownOptions: { width: 500 },
			valueExpr: "Codigo",
			placeholder: "Seleccione un Item",
			displayExpr: "Descripcion",
			showClearButton: true,
			dataSource: ConDocumentosDatosComprobantes(),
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
							txtConDocumento_Lista_Comprobantes = keys;
						}
					});

				dataGrid = $dataGrid.dxDataGrid("instance");

				e.component.on("valueChanged", function (args) {
					var value = args.value;
					dataGrid.selectRows(value, false);



					$("#filtros_ConDocumento_Comprobante").dxDropDownBox({
						buttons: [{
							name: "btnaceptar",
							location: "before",
							options: {
								icon: "check",
								type: "default",
								visible: true,
								onClick: function () {
									$("#filtros_ConDocumento_Comprobante").dxDropDownBox("instance").close();
									$("#filtros_ConDocumento_Comprobante").dxDropDownBox({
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


		$("#ConDocumento_Consulta_FechaInicial").dxDateBox({ value: new Date().toDateString() });
		$("#ConDocumento_Consulta_FechaFinal").dxDateBox({ value: new Date().toDateString() });
	});


	//Obtener lista de ConDocumentos
	function ObtenerConDocumentos(Comprobantes, f_inicio, f_fin, ConDocumento) {
		SrvConDocumentos.ObtenerGeneral(Comprobantes, f_inicio, f_fin, ConDocumento).then(function (ConDocumentos) {
			Eliminar = ConDocumentos.Eliminar;
			Editar = ConDocumentos.Editar;
			Agregar = ConDocumentos.Ingresar;
			ConDocumentos = ConDocumentos.Datos;
			$("#ListagridConDocumentos").dxDataGrid({
				"export": {
					enabled: true,
					fileName: "ConDocumentos",
					id: "BtnExportar",
					allowExportSelectedData: false
				},
				dataSource: ConDocumentos,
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
							icon: "refresh",
							onClick: function () {
								ObtenerConDocumentos(txtConDocumento_Lista_Comprobantes, fecha_inicio, fecha_fin, txtConDocumento_Numero_ConDocumento);
							}
						}
					},
					{
						location: "after",
						widget: "dxButton",
						visible: Agregar,
						options: {
							icon: "add",
							onClick: function () {
								ConDocumentosIrAGestion();
							}
						}
					})
				},
				onContentReady: function (e) {
					if (Agregar) {
						$("#BtnAgregarConDocumento").dxButton({
							icon: "plus",
							onClick: function (e) {
								ConDocumentosIrAGestion();
							}
						});
					}
				},
				onFocusedRowChanged: function (e) {
					try {
						CodigoProductoGlobal = e.row.key;
					} catch (e) {
						$("#ListagridConDocumentos").dxDataGrid("instance").refresh();
					}
				}, onCellPrepared: function (options) {
					var fieldData = options.value,
						fieldHtml = "";
					try {

						if (options.column.dataField == "Credito" || options.column.dataField == "Debito" || options.column.dataField == "Diferencia") {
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


						//var linkPDF = (options.data.facturae.StrRutaPDF != null && options.data.facturae.StrRutaPDF != "") ? '<a style="margin-top:-15px; margin-left:10px; display: inline-block;"   href="' + options.data.facturae.StrRutaPDF + '" target="_blank"; class="icon-file-pdf" title="ver PDF"></a>' : ""
						var linkPDF = '<a style="margin-top:-15px; margin-left:10px; display: inline-block; cursor:pointer;" title="Imprimir" class="icon-file-pdf" title="ver PDF"></a>';


						try {
							Editar = (Editar == true || Editar == "visibility") ? "visibility" : "hidden";
						} catch (e) { }


						try {
							Eliminar = (Eliminar == true || Eliminar == "visibility") ? "visibility" : "hidden";
						} catch (e) { }


						$("<div>")
							.append(
								$("<a style=' display: inline-block;  margin-right:10px; visibility:" + Editar + " '  title='Editar' class='dx-link dx-link-edit dx-icon-edit' ></a>&nbsp;&nbsp; ").dxButton({
									onClick: function () {
										ConDocumentosIrAGestion();
										//$rootScope.editarTercero(options.data);
									}
								}).removeClass("dx-button dx-button-normal dx-widget")
						)
						.append(
								$("<a style=' display: inline-block; visibility:" + Eliminar + "' class='dx-link dx-link-delete dx-icon-trash'></a>&nbsp;&nbsp;").dxButton({
									onClick: function () {
										LoadSwalConfirm('error', 'Proceso', '¿Desea eliminar el registro ?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', EliminarConDocumento, options.data.IdSeguridad);
									}
								}).removeClass("dx-button dx-button-normal dx-widget")
						).append(
								$(linkPDF).dxButton({
									onClick: function () {
										if (options.data.facturae.StrRutaPDF != null && options.data.facturae.StrRutaPDF) {
											window.open(options.data.facturae.StrRutaPDF);
										} else {

											if (options.data.IdSeguridad == null) {
												LoadSwalBasic('error', 'Proceso', "ConDocumento sin Id de Seguridad", 'btn btn-danger', 'Aceptar');
											} else {
												SrvConDocumentosElectronicos.ObtenerConDocumento(options.data.IdSeguridad, options.data.StrComprobante).then(function (data) {
													if (data.Ruta_Plataforma != "No se encontró una configuración para el ambiente y la versión solicitados.") {
														window.open(data.Ruta_Plataforma + "/Views/ReportDesigner/ReportViewer.aspx?ConDocumento=" + data.ConDocumento + "&Configuracion=" + data.Configuracion);
													} else {
														LoadSwalBasic('error', 'Proceso', "Debe configurar un ambiente en la transacción", 'btn btn-danger', 'Aceptar');
													}
												});
											}

										}
									}
								}).removeClass("dx-button dx-button-normal dx-widget")
						).append()

							.append($(""))
							.appendTo(container);
					}
				},

				{
					dataField: "IdSeguridad",
					visible: false
				},

				 {
				 	caption: "Fecha",
				 	dataField: "DatFecha",
				 	dataType: "date",
				 	format: "yyyy-MM-dd",
				 	width: '100px'
				 },

				{
					caption: "Comprobante",
					dataField: "Comprobante",
					dataType: "string",
					cellTemplate: function (container, options) {
						$("<div> " + options.data.StrComprobante + " - " + options.data.Comprobante + "</div>").append().appendTo(container)
					},
				},

				{
					caption: "Documento",
					dataField: "IntDocumento",
					dataType: "string",
				}
				,
				 {
				 	caption: "Débito",
				 	dataField: "Debito",
				 },
				  {
				  	caption: "Crédito",
				  	dataField: "Credito",
				  },
				   {
				   	caption: "Diferencia",
				   	dataField: "Diferencia",
				   },


				]

				//Totales
				, summary: {
					totalItems: [

					{
						column: "Debito",
						summaryType: "sum",
						displayFormat: "{0}",
						customizeText: function (data) {
							return FormatoHgi.monto(data.value, ptro_gen_valor_decimales);
						}
					},
					{
						column: "Credito",
						summaryType: "sum",
						displayFormat: "{0}",
						customizeText: function (data) {
							return FormatoHgi.monto(data.value, ptro_gen_valor_decimales);
						}
					},
					{
						column: "Diferencia",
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

	if (sessionStorage.getItem("Filtro_ConDocumentos") != undefined) {
		//Consulta la información guarda en cache
		var datos = JSON.parse(sessionStorage.getItem("Filtro_ConDocumentos"));
		ObtenerConDocumentos(datos.Comprobantes, datos.fecha_inicio, datos.fecha_fin, datos.ConDocumento);

		setTimeout(function () {

			txtConDocumento_Lista_Comprobantes = datos.Comprobantes;
			$("#filtros_ConDocumento_Comprobante").dxDropDownBox({ value: datos.Comprobantes });
			$("#ConDocumento_Consulta_FechaInicial").dxDateBox({ value: new Date(datos.fecha_inicio).toDateString() });
			$("#ConDocumento_Consulta_FechaFinal").dxDateBox({ value: new Date(datos.fecha_fin).toDateString() });
			$("#filtros_ConDocumento_NumeroConDocumento").dxNumberBox({ value: datos.ConDocumento });

		}, 1000);
	} else {
		//Consultar con la fecha actual por defecto
		ObtenerConDocumentos("", new Date().toDateString(), new Date().toDateString(), "", "");
	}



	//Eliminar ConDocumento
	function EliminarConDocumento(IdSeguridad) {
		SrvConDocumentos.Eliminar(IdSeguridad).then(function (data) {
			ObtenerConDocumentos(txtConDocumento_Lista_Comprobantes, fecha_inicio, fecha_fin, txtConDocumento_Numero_ConDocumento);
		});
	}


});

app.controller('ConDocumentosGestionController', function ConDocumentosGestionController($scope, $rootScope, $location, SrvComboTabla, SrvConDocumentos) {

	$('#lbltituloPagina').text("Documentos Contables");
	$('#lblRutaPagina').text("Documentos Contables");

	SrvComboTabla.ObtenerFiltro({
		Titulo: "Comprobante",
		Nombre: 'ConDocumento_Gestion_Comprobante',
		urlapi: '/api/Comprobantes/Consultar?valida_permiso=false',
		ValidarVacio: true,
		index: 0,
		LargoCodigo: 3,
		LargoTexto: 9,
		//Nombre_Function: "TeclaEnterDocumentoTransacciones();",
		//Grupo_Validacion: "ValidarGestionDocumento"
	}
		).then(function (Datos) {
			$scope.ConDocumento_Gestion_Comprobante = Datos;
			//setTimeout(function () {
			//	if ($routeParams.IdSeguridad == undefined || $routeParams.IdSeguridad == '') {
			//		$("#txt_filtro_ConDocumento_Gestion_Comprobante").focus();
			//	} else {
			//		//Se puede configurar el foco de algún control para la edición
			//	}
			//}, 1000);

		});

	$("#txtConDocumentoGestion").keydown(function (data) {

		if (data.key == "Enter") {
			//Asignamos el valor del textbox a la variable
			txt_hgi_Documento = $("#txtConDocumentoGestion").val();
			//Activamos el tab de General
			ActivarTabGeneral();
			//Consultamos el documento
			ConsultarDocumento(txt_hgi_Documento);
		}
	});


	var fecha = new Date().toDateString();

	var now = new Date().toDateString();

	$("#Fecha_ConDocumento_Gestion_Comprobante").dxDateBox({
		value: now,
		width: '22%',
		displayFormat: "yyyy-MM-dd",
		onValueChanged: function (data) {
			fecha = new Date(data.value).toISOString();			
		}

	});



	//Botoón guardar
	$("#BtnGuardarConDocumento").dxButton({
		icon: "save",
		text: "Guardar",
		type: "success",
		//validationGroup: ValidarGestionDocumento,
		onClick: function (e) {
			var result = e.validationGroup.validate();
			if (result.isValid) {
				GuardarEncabezado();
			} else {
				abrirModal("modal_Documento_validacion");
			}
		},

	});

	$("#BtnEliminarConDocumento").dxButton({
		icon: "close",
		text: "Eliminar",
		type: "danger",
		//validationGroup: ValidarGestionDocumento,
		onClick: function (e) {
			var result = e.validationGroup.validate();
			if (result.isValid) {
				LoadSwalConfirm('error', 'Proceso', '¿Desea eliminar el registro ?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', EliminarDocumento, txt_hgi_Documento_idSeguridad);
			} else {
				abrirModal("modal_Documento_validacion");
			}
		}
	});

	//Eliminar Documento
	function EliminarDocumento(IdSeguridad) {
		SrvDocumentos.Eliminar(IdSeguridad).then(function (data) {
			window.location.assign("../Masters/Master.html#!/Documentos");
		});
	}

	$("#BtnAtrasConDocumento").dxButton({
		icon: "undo",
		text: "Atras",
		type: "default",
		onClick: function (e) {
			ConDocumentosIrAConsulta();
		}
	});

	$("#BtnImprimirConDocumento").dxButton({
		icon: "print",
		text: "Imprimir",
		//visible: false,
		onClick: function (e) {

		}
	});


});



//Gestionar consulta y edición
function ConDocumentosIrAConsulta() {
	$("#PnlGridConDocumentos").show();
	$("#PnlGestionConDocumentos").hide();
}

function ConDocumentosIrAGestion() {
	$("#PnlGridConDocumentos").hide();
	$("#PnlGestionConDocumentos").show();




}
