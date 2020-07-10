

////variables globales del documento
//var Comprobante_idControlidCuenta = "";
//var Comprobante_detalle_activo = {};
//var Comprobante_detalle_pendiente = [];
//var guardando_condetalle_en_proceso = false;
var Comprobante_Indice = 100;
//var EditandoDocumentoContable = false;
var detalle_comprobante_encabezado_en_blanco = {
	habilitar_documento: true,
	detalles: [{
		"StrComprobante": "",
		"IntDocumento": "",
		"StrCuentaPCGA": "",
		"DescripcionPCGA": "",
		"StrCuentaNIIF": "",
		"DescripcionNIIF": "",
		"StrDetalle": "",
		"StrTercero": "0",
		"StrNombre": "",
		"StrReferencia": "0",
		"IntDebito": 0,
		"IntCredito": 0,
		"IntBase": 0,
		"IntBase2": 0,
		"IdSeguridad": "",
		"IntId": 0
	}]
};
//var txt_hgi_Comprobante_fecha = new Date().toDateString();
//var configuracion_comprobante_Comprobante = { modo_contable_empresa: "0", modo_contable_usuario: "0", configuracion_comprobante_Comprobante: 0, fecha_inicial_periodo: txt_hgi_Comprobante_fecha };
//var Comprobante_maneja_consecutivo = false;
//var txt_hgi_Comprobante = "";
//var txt_hgi_Comprobante_idSeguridad = "";
//var Datos_F4_PlanContable = [];

var ComprobantesGeneral = [];
AlmacenComprobantesGestionEncabezadoGeneral = new DevExpress.data.ArrayStore({
	key: "IdSeguridad",
	data: ComprobantesGeneral
});

//Controlador de consulta y gestión de Comprobantes Contables
app.controller('ComprobantesConsultaController', function ComprobantesConsultaController($scope, $rootScope, $location, SrvComboTabla, SrvComprobantes) {

	$('#lbltituloPagina').text("Maestro de Comprobantes");
	$('#lblRutaPagina').text("Maestro de Comprobantes");

	ObtenerComprobantes();

	//Obtener lista de Comprobantes
	function ObtenerComprobantes() {
		SrvComprobantes.Obtener().then(function (Comprobantes) {

			var Eliminar = Comprobantes.Eliminar;
			var Editar = Comprobantes.Editar;
			var Agregar = Comprobantes.Ingresar;
			var Imprimir = Comprobantes.Imprimir;

			Comprobantes = Comprobantes.Datos;

			AlmacenComprobantesGestionEncabezadoGeneral = new DevExpress.data.ArrayStore({
				key: "IdSeguridad",
				data: Comprobantes
			});

			$("#ListagridComprobantes").dxDataGrid({
				"export": {
					enabled: true,
					fileName: "Comprobantes",
					id: "BtnExportar",
					allowExportSelectedData: false
				},
				dataSource: {
					store: AlmacenComprobantesGestionEncabezadoGeneral,
					reshapeOnPush: true
				},
				//dataSource: Comprobantes,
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
								ObtenerComprobantes();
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
								ComprobantesMaestroIrAGestion();
							}
						}
					})
				},
				onContentReady: function (e) {

				},
				onFocusedRowChanged: function (e) {
					try {
						CodigoCuentaGlobal = e.row.key;
					} catch (e) {
						$("#ListagridComprobantes").dxDataGrid("instance").refresh();
					}
				},
				columns: [
				{
					caption: "Gestión",
					width: "auto",
					cellTemplate: function (container, options) {


						//var linkPDF = (options.data.facturae.StrRutaPDF != null && options.data.facturae.StrRutaPDF != "") ? '<a style="margin-top:-15px; margin-left:10px; display: inline-block;"   href="' + options.data.facturae.StrRutaPDF + '" target="_blank"; class="icon-file-pdf" title="ver PDF"></a>' : ""
						var linkPDF;

						if (Imprimir) {
							linkPDF = '<a style="margin-top:-15px; margin-left:10px; display: inline-block; cursor:pointer;" title="Imprimir" class="icon-file-pdf" title="ver PDF"></a>';
						}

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
										//LimpiarComprobante();
										//Set_Comprobante_Gestion_Comprobante("");
										ComprobantesMaestroIrAGestion();
										ConsultarComprobante(options.data.StrIdComprobante);
										EditandoDocumentoContable = true;
										//Set_Comprobante_Gestion_Comprobante(options.data.StrComprobante);

										$("#txtComprobanteGestion").focus();
										$("#txtComprobanteGestion").val(options.data.IntDocumento);

									}
								}).removeClass("dx-button dx-button-normal dx-widget")
						)
						.append(
								$("<a style=' display: inline-block; visibility:" + Eliminar + "' class='dx-link dx-link-delete dx-icon-trash'></a>&nbsp;&nbsp;").dxButton({
									onClick: function () {

										LoadSwalConfirm('error', 'Proceso', '¿Desea eliminar el Comprobante: ' + options.data.Comprobante + ' Número: ' + options.data.IntDocumento + " ?", 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', EliminarComprobante, options.data.IdSeguridad);
									}
								}).removeClass("dx-button dx-button-normal dx-widget")
						).append(
								$(linkPDF).dxButton({
									onClick: function () {
										//imprimir comprobante
										if (options.data.IdSeguridad == null) {
											LoadSwalBasic('error', 'Proceso', "Documento sin Id de Seguridad", 'btn btn-danger', 'Aceptar');
										} else {
											$.ajax({
												url: sessionStorage.getItem("RutaServicios") + '/api/ObtenerAutenticacion', type: 'GET',
												headers:
												{
													'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
												},
												success: function (datos) {

													OpenNewWindowPost(sessionStorage.getItem("RutaServicios") + "/Views/ReportViewer.aspx", {
														auth: JSON.stringify(datos),
														id_seguridad: options.data.IdSeguridad,
														tipo_documento: 4
													});

												}
											});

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
				//StrIdComprobante
				{
					width: "10%",
					caption: "Comprobante",
					dataField: "StrIdComprobante",
					dataType: "string",
				},
				{
					caption: "Descripcion",
					dataField: "StrDescripcion",
					dataType: "string",
				},
				//Maneja Consecutivo
				{
					width: "10%",
					caption: "Maneja Consecutivo",
					dataField: "IntManConsecutivo",
					dataType: "boolean",
				}

				],




			});



		});
	}

	//if (sessionStorage.getItem("Filtro_Comprobantes") != undefined) {
	//	//Consulta la información guarda en cache
	//	var datos = JSON.parse(sessionStorage.getItem("Filtro_Comprobantes"));
	//	ObtenerComprobantes(datos.Comprobantes, datos.fecha_inicio, datos.fecha_fin, datos.Comprobante);

	//	setTimeout(function () {

	//		txtMaestroComprobante_Lista_Comprobantes = datos.Comprobantes;
	//		$("#filtros_Comprobante_Comprobante").dxDropDownBox({ value: datos.Comprobantes });
	//		$("#Comprobante_Consulta_FechaInicial").dxDateBox({ value: new Date(datos.fecha_inicio).toDateString() });
	//		$("#Comprobante_Consulta_FechaFinal").dxDateBox({ value: new Date(datos.fecha_fin).toDateString() });
	//		$("#filtros_Comprobante_NumeroComprobante").dxNumberBox({ value: datos.Comprobante });

	//	}, 1000);
	//} else {
	//	//Consultar con la fecha actual por defecto
	ObtenerComprobantes("", new Date().toDateString(), new Date().toDateString(), "", "");
	//}



	//Eliminar Comprobante
	function EliminarComprobante(IdSeguridad) {
		SrvComprobantes.Eliminar(IdSeguridad).then(function (data) {
			ObtenerComprobantes(txtMaestroComprobante_Lista_Comprobantes, fecha_inicio, fecha_fin, txtMaestroComprobante_Numero_Comprobante);
		});
	}


});

app.controller('ComprobantesGestionController', function ComprobantesGestionController($scope, $rootScope, $location, SrvComboTabla, SrvComprobantes) {

	var
	Datos_Codigo = "",
	Datos_Descripcion = "",
	Datos_ControlConsecutivo = false;
	opcion_permiso = 1015;

	var GrupoValidarComprobanteGestion = "GrupoValidarComprobanteGestion";

	$("#txtMaestroComprobante_Codigo").dxTextBox({
		tabIndex: opcion_permiso + 999,
		name: "controltxtMaestroComprobante_Codigo",
		accessKey: "IntIdComprobante",
		inputAttr: {
			id: "txtMaestroComprobante_Codigo_Cursor",
		},
		onValueChanged: function (data) {
			Datos_Codigo = data.value;
		}
			, onFocusOut: function (data) {
				if (Proceso == "Nuevo") {
					MaestroExiste(AlmacenComprobantesGestionEncabezadoGeneral, "IntIdComprobante", "StrDescripcion", data.component._changedValue);
				}
			}
	}).dxValidator({
		validationGroup: GrupoValidarComprobanteGestion,
		validationRules: [{
			type: "required",
			message: "El código es requerido."
		}, {
			type: "stringLength",
			max: 50,
			min: 0,
			message: "El valor en letras no puede ser mayor a 50 caracteres."
		}]
	});

	$("#txtMaestroComprobante_Descripcion").dxTextBox({
		tabIndex: opcion_permiso + 1000,
		name: "controltxtMaestroComprobante_Descripcion",
		onValueChanged: function (data) {
			Datos_Descripcion = data.value;
		},
		onKeyDown: function (data) {
			if (data.event.keyCode == "13") {
				CambiarTab("General");
			}
		},

	}).dxValidator({
		validationGroup: GrupoValidarComprobanteGestion,
		validationRules: [{
			type: "required",
			message: "La descripción es requerida."
		}, {
			type: "stringLength",
			max: 50,
			min: 0,
			message: "El valor en letras no puede ser mayor a 50 caracteres"
		}]
	});




	$("#txtMaestroComprobante_ControlConsecutivo").dxCheckBox({
		tabIndex: opcion_permiso + 1001,
		text: '',
		onValueChanged: function (data) {
			Datos_ControlConsecutivo = (data.value) ? 1 : 0;
		},
		onContentReady: function (e) {
			$('#txtMaestroComprobante_ControlConsecutivo').keydown(function (data) {
				if (data.keyCode == 13 || data.keyCode == 113) {
					//cambiar a transacción
				}
			});
		}
	});


	SrvComboTabla.ObtenerFiltro({
		Titulo: "Transacción",
		Nombre: 'Comprobante_Transaccion',
		urlapi: '/api/Transacciones/Consultar?valida_permiso=false',
		ValidarVacio: true,
		index: opcion_permiso + 1002,
		LargoCodigo: 3,
		LargoTexto: 9,
		Nombre_Function: "TeclaEnterComprobanteTransacciones();",
		//Grupo_Validacion: "ValidarGestionDocumento"
	}
		).then(function (Datos) {
			$scope.Documento_Transaccion = Datos;
		});




	/*BOTONES FORMULARIO*/
	$("#BtnGuardarComprobante").dxButton({
		tabIndex: 1043,
		icon: 'save',
		text: "Guardar",
		type: "default",
		validationGroup: GrupoValidarComprobanteGestion,
		onClick: function (e) {
			var result = e.validationGroup.validate();
			if (result.isValid) {
				//GuardarComprobante();
			}
		}
	});

	$("#BtnCancelarComprobante").dxButton({
		tabIndex: 1044,
		icon: "close",
		text: "Cerrar",
		type: "normal",
		onClick: function (e) {
			ComprobantesMaestroIrAConsulta();
		}
	});




	$scope.TeclaEnterComprobanteTransaccionesCtrl = function (transaccion) {


		setTimeout(function () {
			$("#BtnGuardarComprobante").focus();
		}, 500);
	}



	datos_naturaleza = [
	{
		TEXTO: "Crédito",
		ID: "2",
	}, {
		TEXTO: "=",
		ID: "0",
	}, {
		TEXTO: "Débito",
		ID: "1",
	}]

	//Grid de gestión
	ConsultarComprobantesDetalle("");
	function ConsultarComprobantesDetalle(data) {
		if (data == undefined || data == "") {
			Comprobante_detalle = detalle_comprobante_encabezado_en_blanco.detalles;
		} else {
			Comprobante_detalle = data.encabezado;
		}
		AlmacenComprobantesGestionEncabezado = new DevExpress.data.ArrayStore({
			key: "IdSeguridad",
			data: Comprobante_detalle
		});

		consecutivoMaestroComprobante = 0;
		$("#gridParametrosComprobantesEncabezado").dxDataGrid({
			dataSource: {
				store: AlmacenComprobantesGestionEncabezado,
				reshapeOnPush: true
			},
			columnAutoWidth: true,
			rowAlternationEnabled: true,
			showRowLines: true,
			showColumnLines: true,
			showBorders: true,
			scrolling: {
				mode: "virtual"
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
							ObtenerComprobantes();
						}
					}
				},
				{
					location: "after",
					widget: "dxButton",
					visible: true,
					options: {
						icon: "add",
						onClick: function () {
							ComprobantesMaestroIrAGestion();
						}
					}
				})
			},
			onFocusedCellChanging: function (e) {

				var registro_anterior = e.prevRowIndex + 1;
				var registro_actual = e.newRowIndex + 1;
				if (registro_anterior != registro_actual) {


					actualizar_descripcion_campos_encabezado(registro_actual);
					if (registro_anterior > 0) {

						try {
							var datos = $("#txtMaestroComprobante_Detalle_Boton_" + registro_anterior);
							if (datos[0].accessKey == "si") {
								ActualizarComprobanteDetalle(e.rows[e.prevRowIndex].data, registro_anterior);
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
				$('#gridComprobantes tr td').keydown(function (data) {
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

				//RefrescarComprobanteContable(Comprobante_detalle);
			},
			columnFixing: {
				enabled: true
			},
			allowColumnResizing: true,
			columns: [{
				caption: "Gestión",
				width: "50px",
				fixed: true,
				cellTemplate: function (container, options) {


					//var linkPDF = (options.data.facturae.StrRutaPDF != null && options.data.facturae.StrRutaPDF != "") ? '<a style="margin-top:-15px; margin-left:10px; display: inline-block;"   href="' + options.data.facturae.StrRutaPDF + '" target="_blank"; class="icon-file-pdf" title="ver PDF"></a>' : ""
					var linkPDF;


					Editar = true;
					Eliminar = true;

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
									$rootScope.LLenarDetalleComprobantes(options.data);
									ComprobantesMaestroIrAGestionFormulario();


								}
							}).removeClass("dx-button dx-button-normal dx-widget")
					)
					.append(
							$("<a style=' display: inline-block; visibility:" + Eliminar + "' class='dx-link dx-link-delete dx-icon-trash'></a>&nbsp;&nbsp;").dxButton({
								onClick: function () {

									LoadSwalConfirm('error', 'Proceso', '¿Desea eliminar el Comprobante: ' + options.data.Comprobante + ' Número: ' + options.data.IntDocumento + " ?", 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', EliminarComprobante, options.data.IdSeguridad);
								}
							}).removeClass("dx-button dx-button-normal dx-widget")
					).append(
							$(linkPDF).dxButton({
								onClick: function () {
									//imprimir comprobante
									if (options.data.IdSeguridad == null) {
										LoadSwalBasic('error', 'Proceso', "Documento sin Id de Seguridad", 'btn btn-danger', 'Aceptar');
									} else {
										$.ajax({
											url: sessionStorage.getItem("RutaServicios") + '/api/ObtenerAutenticacion', type: 'GET',
											headers:
											{
												'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
											},
											success: function (datos) {

												OpenNewWindowPost(sessionStorage.getItem("RutaServicios") + "/Views/ReportViewer.aspx", {
													auth: JSON.stringify(datos),
													id_seguridad: options.data.IdSeguridad,
													tipo_documento: 4
												});

											}
										});

									}


								}
							}).removeClass("dx-button dx-button-normal dx-widget")
					).append()

						.append($(""))
						.appendTo(container);
				}
			},
			//Consecutivo
			{

				width: "0%",
				visible: true,
				allowFiltering: false,
				allowSorting: false,
				cellTemplate: function (container, options) {
					consecutivoMaestroComprobante = (options.row.rowIndex + 1);
					$('<div style=\"width: "100%"\">')
						.append($('<label class="ng-pristine ng-untouched ng-valid ng-empty"  style=\"width: 100%;" >' + (options.row.rowIndex + 1) + '</label>'))
						.appendTo(container);
				},
			},
			//Id de Seguridad
			{
				caption: "",
				dataField: "IdSeguridad",
				width: "0%",
				visible: true,
				allowColumnResizing: false,
				cellTemplate: function (container, options) {
					$('<hidden>')
						.append($('<hidden  id="txtIdSeguridad_' + consecutivoMaestroComprobante + '">' + options.data.IdSeguridad + '</hidden>'))
						.appendTo(container);
				},
			},
			//Valor			
			{
				caption: "Valor",
				dataField: "IntValor",
				visible: true,
				width: "150px",
				allowFiltering: false,
				allowSorting: false,
				fixed: true,
			},
			//Resp05			
			{
				caption: "Resp05",
				dataField: "IntResp05",
				visible: true,
				width: "150px",
				allowFiltering: false,
				allowSorting: false,
				fixed: true,
			},
			//RegimenTercero			
			{
				caption: "RegimenTercero",
				dataField: "IntRegimenTercero",
				visible: true,
				width: "150px",
				allowFiltering: false,
				allowSorting: false,
				fixed: true,
			},
			//Naturaleza			
			{
				caption: "Naturaleza",
				dataField: "StrNaturaleza",
				width: "150px",
				visible: true,
				allowFiltering: false,
				allowSorting: false,
				lookup: {
					dataSource: datos_naturaleza,
					displayExpr: "TEXTO",
					valueExpr: "ID"
				}
			},
			//Porcentaje			
			{
				caption: "Porcentaje",
				dataField: "IntPorcentaje",
				width: "150px",
				visible: true,
				allowFiltering: false,
				allowSorting: false,
			},
			//Cuenta 
			{
				caption: "Cuenta",
				//dataField: (configuracion_comprobante_Comprobante.modo_contable_usuario == "0") ? "StrCuentaPCGA" : "StrCuentaNIIF",
				dataField: "StrCuentaPCGA",
				width: "200",
				allowFiltering: false,
				allowSorting: false,
			},
			//Cuenta EQ
			{
				caption: "Cuenta NIIF",
				dataField: "StrCuentaPCGA",
				//caption: (configuracion_comprobante_Comprobante.modo_contable_usuario == "0") ? "Cuenta NIIF" : "Cuenta PCGA",
				//dataField: (configuracion_comprobante_Comprobante.modo_contable_usuario == "0") ? "StrCuentaNIIF" : "StrCuentaPCGA",
				width: "200px",
				//visible: (configuracion_comprobante_Comprobante.modo_contable_empresa == "2") ? true : false,
				allowFiltering: false,
				allowSorting: false,
			},
			//Documento			
			{
				caption: "Documento",
				dataField: "StrDocumento",
				width: "150px",
				visible: true,
				allowFiltering: false,
				allowSorting: false,
			},
			//DocRef			
			{
				caption: "DocRef",
				dataField: "StrDocRef",
				width: "150px",
				visible: true,
				allowFiltering: false,
				allowSorting: false,
			},
			//Tercero
			{
				caption: "Tercero",
				dataField: "StrNit",
				allowFiltering: false,
				allowSorting: false,
			},
			//Base
			{
				caption: "Base",
				dataField: "IntBase",
				allowFiltering: false,
				allowSorting: false,
			},
			//Detalle
			{
				caption: "Detalle",
				dataField: "StrDetalle",
				visible: true,
				width: "300px",
				allowFiltering: false,
				allowSorting: false,
			},
			//Agrupar			
			{
				caption: "Agrupar",
				dataField: "StrAgrupar",
				width: "150px",
				visible: true,
				allowFiltering: false,
				allowSorting: false,
			},

			]

		});

		//Crear Nueva linea en blanco
		//CrearNuevoConDetalle(detalle_comprobante_encabezado_en_blanco.detalles);
	}

	//Consultar Comprobante
	ConsultarComprobante = function (Codigo) {

		SrvComprobantes.ObtenerPorCodigo(Codigo).then(function (data) {
			console.log(data);



			$("#txtMaestroComprobante_Codigo").dxTextBox({ value: data.Datos.StrIdComprobante });
			$("#txtMaestroComprobante_Descripcion").dxTextBox({ value: data.Datos.StrDescripcion });


			$("#txtMaestroComprobante_ControlConsecutivo").dxCheckBox({ value: data.Datos.IntManConsecutivo });

			Set_Comprobante_Transaccion(data.Datos.transaccion);

			ConsultarComprobantesDetalle(data.Datos);

			//LimpiarComprobante();
			//$("#txtComprobanteGestion").val(data.IntDocumento);
			//try {
			//	ConsultarComprobantesDetalle(data);

			//} catch (e) { }

			//try {
			//	LlenarEncabezado_Comprobante(data);

			//} catch (e) { }
		});

	}


});

app.controller('ComprobantesGestionFormularioController', function ComprobantesGestionFormularioController($scope, $rootScope, $location, SrvComboTabla, SrvComprobantes) {


	var GrupoValidarComprobanteGestionFormulario = "GrupoValidarComprobanteGestionFormulario";
	$("#summary_Comprobante_Formulario").dxValidationSummary(
	{
		validationGroup: GrupoValidarComprobanteGestionFormulario
	});

	//Valor
	SrvComboTabla.ObtenerFiltro({
		Titulo: "Valor",
		Nombre: 'txtMaestroGestionFormulario_Valor',
		urlapi: '/api/DatosFijos/InterfazAdmTrValor',
		ValidarVacio: true,
		index: opcion_permiso + 3000,
		LargoCodigo: 3,
		LargoTexto: 9,
		//Nombre_Function: "TeclaEnterComprobanteTransacciones();",
		Grupo_Validacion: "GrupoValidarComprobanteGestionFormulario"
	}).then(function (Datos) {
		$scope.txtMaestroGestionFormulario_Valor = Datos;
	});

	//Resp05
	$("#txtMaestroGestionFormulario_Resp05").dxTextBox({
		tabIndex: opcion_permiso + 3001,
		name: "controltxtMaestroComprobante_Codigo",
		accessKey: "IntIdComprobante",
		inputAttr: {
			id: "txtMaestroComprobante_Codigo_Cursor",
		},
		onValueChanged: function (data) {
			Datos_Codigo = data.value;
		}
	}).dxValidator({
		validationGroup: GrupoValidarComprobanteGestionFormulario,
		validationRules: [{
			type: "required",
			message: "La Resp05 es requerida."
		}, {
			type: "stringLength",
			max: 50,
			min: 0,
			message: "El Resp05 no puede ser mayor a 50 caracteres."
		}]
	});

	//Regimen Tercero
	SrvComboTabla.ObtenerFiltro({
		Titulo: "Regimen Tercero",
		Nombre: 'txtMaestroGestionFormulario_RegimenTercero',
		urlapi: "api/RegimenVentas/Consultar",
		ValidarVacio: true,
		index: opcion_permiso + 3002,
		LargoCodigo: 3,
		LargoTexto: 9,
		//Nombre_Function: "TeclaEnterComprobanteTransacciones();",
		Grupo_Validacion: "GrupoValidarComprobanteGestionFormulario"
	}).then(function (Datos) {
		$scope.txtMaestroGestionFormulario_RegimenTercero = Datos;
	});

	//Naturaleza
	SrvComboTabla.ObtenerFiltro({
		Titulo: "Naturaleza",
		Nombre: 'txtMaestroGestionFormulario_Naturaleza',
		urlapi: '/api/DatosFijos/Naturaleza',
		ValidarVacio: true,
		index: opcion_permiso + 3003,
		LargoCodigo: 3,
		LargoTexto: 9,
		//Nombre_Function: "TeclaEnterComprobanteTransacciones();",
		Grupo_Validacion: "GrupoValidarComprobanteGestionFormulario"
	}).then(function (Datos) {
		$scope.txtMaestroGestionFormulario_Naturaleza = Datos;
	});

	//Porcentaje
	$("#txtMaestroGestionFormulario_Porcentaje").dxNumberBox({
		tabIndex: opcion_permiso + 3004,
		value: 0,
		max: 100,
		min: 0,
		inputAttr: {
			style: "text-align: right;",
		},
		format: {
			type: "percent",
			precision: ptro_gen_porcentaje_decimales,
		},
		onValueChanged: function (data) {
			Datos_intValor = data.value;
		}
	}).dxValidator({
		validationGroup: GrupoValidarComprobanteGestionFormulario,
		validationRules: [{
			type: "required",
			message: "La Porcentaje es requerida."
		}, {
			type: "stringLength",
			max: 10,
			min: 0,
			message: "El Porcentaje no puede ser mayor a 10 caracteres."
		}]
	});


	//Cuenta
	SrvComboTabla.ObtenerFiltro({
		Titulo: "Cuenta",
		Nombre: 'txtMaestroGestionFormulario_Cuenta',
		urlapi: '/api/PlanContable/Consultar?cuenta_movimiento=false&valida_permiso=false',
		ValidarVacio: true,
		index: opcion_permiso + 3005,
		LargoCodigo: 3,
		LargoTexto: 9,
		//Nombre_Function: "TeclaEnterComprobanteTransacciones();",
		Grupo_Validacion: "GrupoValidarComprobanteGestionFormulario"
	}).then(function (Datos) {
		$scope.txtMaestroGestionFormulario_Cuenta = Datos;
	});

	//Cuenta EQ
	SrvComboTabla.ObtenerFiltro({
		Titulo: "Cuenta Equivalente",
		Nombre: 'txtMaestroGestionFormulario_CuentaEQ',
		urlapi: '/api/PlanContable/ConsultarCuentaEquivalente?cuenta_movimiento=false&valida_permiso=false',
		ValidarVacio: true,
		index: opcion_permiso + 3006,
		LargoCodigo: 3,
		LargoTexto: 9,
		//Nombre_Function: "TeclaEnterComprobanteTransacciones();",
		Grupo_Validacion: "GrupoValidarComprobanteGestionFormulario"
	}).then(function (Datos) {
		$scope.txtMaestroGestionFormulario_CuentaEQ = Datos;
	});


	//Documento
	SrvComboTabla.ObtenerFiltro({
		Titulo: "Documento",
		Nombre: 'txtMaestroGestionFormulario_Documento',
		urlapi: '/api/DatosFijos/InterfazDocumento',
		ValidarVacio: true,
		index: opcion_permiso + 3007,
		LargoCodigo: 3,
		LargoTexto: 9,
		//Nombre_Function: "TeclaEnterComprobanteTransacciones();",
		Grupo_Validacion: "GrupoValidarComprobanteGestionFormulario"
	}).then(function (Datos) {
		$scope.txtMaestroGestionFormulario_Documento = Datos;
	});

	//Documento Referencia
	SrvComboTabla.ObtenerFiltro({
		Titulo: "Documento Referencia",
		Nombre: 'txtMaestroGestionFormulario_DocRef',
		urlapi: '/api/DatosFijos/InterfazDocumento',
		ValidarVacio: true,
		index: opcion_permiso + 3008,
		LargoCodigo: 3,
		LargoTexto: 9,
		//Nombre_Function: "TeclaEnterComprobanteTransacciones();",
		Grupo_Validacion: "GrupoValidarComprobanteGestionFormulario"
	}).then(function (Datos) {
		$scope.txtMaestroGestionFormulario_DocRef = Datos;
	});


	//Tercero
	SrvComboTabla.ObtenerFiltro({
		Titulo: "Tercero",
		Nombre: 'txtMaestroGestionFormulario_Tercero',
		urlapi: '/api/DatosFijos/InterfazAdmTercero',
		ValidarVacio: true,
		index: opcion_permiso + 3009,
		LargoCodigo: 3,
		LargoTexto: 9,
		//Nombre_Function: "TeclaEnterComprobanteTransacciones();",
		Grupo_Validacion: "GrupoValidarComprobanteGestionFormulario"
	}).then(function (Datos) {
		$scope.txtMaestroGestionFormulario_Tercero = Datos;
	});

	//Detalle
	SrvComboTabla.ObtenerFiltro({
		Titulo: "Detalle",
		Nombre: 'txtMaestroGestionFormulario_Detalle',
		urlapi: '/api/DatosFijos/InterfazDetalle',
		ValidarVacio: true,
		index: opcion_permiso + 3010,
		LargoCodigo: 10,
		LargoTexto: 2,
		//Nombre_Function: "TeclaEnterComprobanteTransacciones();",
		Grupo_Validacion: "GrupoValidarComprobanteGestionFormulario"
	}).then(function (Datos) {
		$scope.txtMaestroGestionFormulario_Detalle = Datos;
	});

	//Base
	SrvComboTabla.ObtenerFiltro({
		Titulo: "Base",
		Nombre: 'txtMaestroGestionFormulario_Base',
		urlapi: '/api/DatosFijos/InterfazBase',
		ValidarVacio: true,
		index: opcion_permiso + 3010,
		LargoCodigo: 3,
		LargoTexto: 9,
		//Nombre_Function: "TeclaEnterComprobanteTransacciones();",
		Grupo_Validacion: "GrupoValidarComprobanteGestionFormulario"
	}).then(function (Datos) {
		$scope.txtMaestroGestionFormulario_Base = Datos;
	});


	//Agrupar
	SrvComboTabla.ObtenerFiltro({
		Titulo: "Agrupar por",
		Nombre: 'txtMaestroGestionFormulario_Agrupar',
		urlapi: '/api/DatosFijos/InterfazAgrupar',
		ValidarVacio: true,
		index: opcion_permiso + 3011,
		LargoCodigo: 3,
		LargoTexto: 9,
		//Nombre_Function: "TeclaEnterComprobanteTransacciones();",
		Grupo_Validacion: "GrupoValidarComprobanteGestionFormulario"
	}).then(function (Datos) {
		$scope.txtMaestroGestionFormulario_Agrupar = Datos;
	});


	/*BOTONES FORMULARIO*/
	$("#BtnGuardarComprobanteFormulario").dxButton({
		tabIndex: opcion_permiso + 3012,
		icon: 'save',
		text: "Guardar",
		type: "default",
		validationGroup: GrupoValidarComprobanteGestionFormulario,
		onClick: function (e) {
			var result = e.validationGroup.validate();
			if (result.isValid) {
				//GuardarComprobante();
			}
		}
	});

	$("#BtnCancelarComprobanteFormulario").dxButton({
		tabIndex: opcion_permiso + 3013,
		icon: "close",
		text: "Cerrar",
		type: "normal",
		onClick: function (e) {
			ComprobantesMaestroIrAGestion();
		}
	});


	//llenar el formulario detalle de parametrizacion
	$rootScope.LLenarDetalleComprobantes = function (data) {
		console.log(data);
		Set_txtMaestroGestionFormulario_Valor(data.IntValor);
		$("#txtMaestroGestionFormulario_Resp05").dxTextBox({ value: data.IntResp05 });
		Set_txtMaestroGestionFormulario_RegimenTercero(data.IntRegimenTercero);
		Set_txtMaestroGestionFormulario_Naturaleza(data.StrNaturaleza);
		$("#txtMaestroGestionFormulario_Porcentaje").dxNumberBox({ value: data.IntPorcentaje });
		Set_txtMaestroGestionFormulario_Cuenta(data.StrCuentaPCGA);
		Set_txtMaestroGestionFormulario_CuentaEQ(data.StrCuentaNIIF);
		Set_txtMaestroGestionFormulario_Documento(data.StrDocumento);
		Set_txtMaestroGestionFormulario_DocRef(data.StrDocRef);
		Set_txtMaestroGestionFormulario_Tercero(data.StrNit);
		Set_txtMaestroGestionFormulario_Base(data.IntBase);
		Set_txtMaestroGestionFormulario_Detalle(data.StrDetalle);
		Set_txtMaestroGestionFormulario_Agrupar(data.StrAgrupar);

	}

});

//Limpia el formulario 
LimpiarComprobante = function () {

	txt_hgi_Comprobante_idSeguridad = "";

	$("#lbl_Comprobante_ultimo_Comprobante").text("")
	$("#txtComprobanteGestion").val("");
	$("#Fecha_Comprobante_Gestion_Comprobante").dxDateBox({ value: txt_hgi_Comprobante_fecha });
	//Detalle Comprobante
	ConsultarComprobantesDetalle("");

	$("#txtComprobanteDescripcionCuenta").dxSelectBox({ value: "" });
	$("#txtComprobanteDescripcionTercero").dxSelectBox({ value: "" });

	$("#txtComprobanteDescripcionCredito").dxNumberBox({
		format: {
			type: "fixedPoint",
			precision: ptro_gen_valor_decimales_d
		},
		value: 0
	});
	$("#txtComprobanteDescripcionDebito").dxNumberBox({
		format: {
			type: "fixedPoint",
			precision: ptro_gen_valor_decimales_d
		},
		value: 0
	});
	$("#txtComprobanteDescripcionDiferencia").dxNumberBox({
		format: {
			type: "fixedPoint",
			precision: ptro_gen_valor_decimales_d
		},
		inputAttr: {
			style: "background-color: white; color:black; text-align:right;"
		},
		value: 0
	});

	$("#gridComprobantes").dxDataGrid({ disabled: false });
}



////Gestionar consulta y edición
function ComprobantesMaestroIrAConsulta() {
	$("#ListagridComprobantes").dxDataGrid("instance").refresh();
	$("#PnlMaestroGridComprobantes").show();
	$("#PnlMaestroGestionComprobantes").hide();
	$("#PnlMaestroGestionComprobantesFormulario").hide();
}

function ComprobantesMaestroIrAGestion() {
	$("#PnlMaestroGestionComprobantesFormulario").hide();
	$("#PnlMaestroGridComprobantes").hide();
	$("#PnlMaestroGestionComprobantes").show();
	$("#txtMaestroComprobante_Codigo_Cursor").focus();
}


function ComprobantesMaestroIrAGestionFormulario() {
	$("#PnlMaestroGridComprobantes").hide();
	$("#PnlMaestroGestionComprobantes").hide();
	$("#PnlMaestroGestionComprobantesFormulario").show();

	$("#txt_filtro_txtMaestroGestionFormulario_Valor").focus();
}




////Tecla Enter Comprobante
function TeclaEnterComprobanteTransacciones() {
	angular.element('#ComprobantesGestionController').scope().TeclaEnterComprobanteTransaccionesCtrl(txt_hgi_Comprobante_Transaccion);
}

