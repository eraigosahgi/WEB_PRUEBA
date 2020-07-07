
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
				}, onCellPrepared: function (options) {
					var fieldData = options.value,
						fieldHtml = "";
					try {

						if (options.column.dataField == "credito" || options.column.dataField == "debito") {
							if (fieldData != undefined) {
								var resultado = FormatoHgi.monto(fieldData, ptro_gen_valor_decimales);
								options.cellElement.html(resultado);
							}
						}

						if (options.column.dataField == "diferencia") {
							if (fieldData != undefined) {
								console.log(fieldData);
								if (fieldData != 0) {
									existe_diferencia = true;
								}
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

	//		txtComprobante_Lista_Comprobantes = datos.Comprobantes;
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
			ObtenerComprobantes(txtComprobante_Lista_Comprobantes, fecha_inicio, fecha_fin, txtComprobante_Numero_Comprobante);
		});
	}


});

app.controller('ComprobantesGestionController', function ComprobantesGestionController($scope, $rootScope, $location, SrvComboTabla, SrvComprobantes) {


	var GrupoValidarComprobanteGestion = "GrupoValidarComprobanteGestion";

	$("#TxtComprobante_Codigo").dxTextBox({
		tabIndex: opcion_permiso + 999,
		name: "controlTxtComprobante_Codigo",
		accessKey: "IntIdComprobante",
		inputAttr: {
			id: "TxtComprobante_Codigo_Cursor",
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

	$("#TxtComprobante_Descripcion").dxTextBox({
		tabIndex: opcion_permiso + 1000,
		name: "controlTxtComprobante_Descripcion",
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


	SrvComboTabla.ObtenerFiltro({
		Titulo: "Transacción",
		Nombre: 'Comprobante_Transaccion',
		urlapi: '/api/Transacciones/Consultar?valida_permiso=false',
		ValidarVacio: true,
		index: opcion_permiso + 1001,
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




	function TeclaEnterComprobanteTransaccionesCtrl(transaccion) {

		$("#BtnGuardarComprobante").focus();
	}


	ConsultarComprobantesDetalle("");
	function ConsultarComprobantesDetalle(data) {
		if (data == undefined || data == "") {
			Comprobante_detalle = detalle_comprobante_encabezado_en_blanco.detalles;
		} else {
			Comprobante_detalle = data.detalles;
		}
		AlmacenComprobantesGestionEncabezado = new DevExpress.data.ArrayStore({
			key: "IdSeguridad",
			data: Comprobante_detalle
		});

		consecutivoComprobante = 0;
		$("#gridParametrosComprobantesEncabezado").dxDataGrid({
			dataSource: {
				store: AlmacenComprobantesGestionEncabezado,
				reshapeOnPush: true
			},
			rowAlternationEnabled: true,
			showRowLines: true,
			showColumnLines: true,
			showBorders: true,
			scrolling: {
				mode: "virtual"
			},
			//onFocusedCellChanging: function (e) {

			//	var registro_anterior = e.prevRowIndex + 1;
			//	var registro_actual = e.newRowIndex + 1;
			//	if (registro_anterior != registro_actual) {


			//		actualizar_descripcion_campos_encabezado(registro_actual);
			//		if (registro_anterior > 0) {

			//			try {
			//				var datos = $("#txtComprobante_Detalle_Boton_" + registro_anterior);
			//				if (datos[0].accessKey == "si") {
			//					ActualizarComprobanteDetalle(e.rows[e.prevRowIndex].data, registro_anterior);
			//				}
			//			} catch (e) {
			//			}
			//		}
			//	}
			//},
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
			allowColumnResizing: true,
			columns: [
			//Consecutivo
			{

				width: "0%",
				visible: true,
				allowFiltering: false,
				allowSorting: false,
				cellTemplate: function (container, options) {
					consecutivoComprobante = (options.row.rowIndex + 1);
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
						.append($('<hidden  id="txtIdSeguridad_' + consecutivoComprobante + '">' + options.data.IdSeguridad + '</hidden>'))
						.appendTo(container);
				},
			},
			////Cuenta 
			//{
			//	caption: "Cuenta",
			//	dataField: (configuracion_comprobante_Comprobante.modo_contable_usuario == "0") ? "StrCuentaPCGA" : "StrCuentaNIIF",
			//	width: "15%",
			//	allowFiltering: false,
			//	allowSorting: false,
			//	disabled: !data.habilitar_documento,
			//	cellTemplate: function (container, options) {
			//		Comprobante_Indice++;
			//		$('<div id="txtComprobante_Detalle_CuentaContable_' + consecutivoComprobante + '"></div>').dxTextBox({
			//			value: (configuracion_comprobante_Comprobante.modo_contable_usuario == "") ? options.data.StrCuentaPCGA : options.data.StrCuentaNIIF,
			//			name: "txtComprobante_Detalle_CuentaContable_" + consecutivoComprobante,
			//			disabled: !data.habilitar_documento,
			//			inputAttr: {
			//				id: "txtComprobante_Detalle_CuentaContable_cursor_" + consecutivoComprobante,
			//			},
			//			tabIndex: Comprobante_Indice,
			//			accessKey: "codigo_Cuenta",
			//			format: {
			//				type: "fixedPoint",
			//				precision: ptro_gen_cantidad_decimales
			//			},
			//			onValueChanged: function (data) {
			//				indice = options.row.rowIndex + 1;
			//				detalle = options.data;
			//				(configuracion_comprobante_Comprobante.modo_contable_usuario == "0") ? detalle.StrCuentaPCGA = data.value : detalle.StrCuentaNIIF = data.value;
			//				ValidarComprobanteCodigoCuenta(indice);
			//				if ($('#txtComprobante_Detalle_CuentaContable_cursor_' + indice).val() != "") {
			//					//ActualizarComprobanteDetalle(detalle);
			//					Comprobante_detalle_pendiente_Por_Actualizar(options.row.rowIndex + 1);
			//				}
			//			},
			//			onFocusOut: function (data) {
			//				//	if ($('#txtComprobante_Detalle_CuentaContable_cursor_' + (options.row.rowIndex + 1)).val() != "" && $('#txtComprobante_Detalle_CuentaContable_cursor_' + (options.row.rowIndex + 1)).val() != undefined) {
			//				Comprobante_idControlidCuenta = (options.row.rowIndex + 1);
			//				//Obtener_F4_PlanContable($('#txtComprobante_Detalle_CuentaContable_cursor_' + (options.row.rowIndex + 1)).val());
			//				ValidarComprobanteCodigoCuenta(options.row.rowIndex + 1);
			//				//}

			//			},
			//			onKeyDown: function (data) {
			//				if (data.event.key == "F4") {
			//					Comprobante_detalle_activo = options.data;
			//					AbrirModalComprobanteDetallePlanContable(options.row.rowIndex + 1, "");
			//				}
			//				if (data.event.key == "Enter") {
			//					Comprobante_idControlidCuenta = (options.row.rowIndex + 1);
			//					//Obtener_F4_PlanContable($('#txtComprobante_Detalle_CuentaContable_cursor_' + (options.row.rowIndex + 1)).val());
			//				}


			//			},
			//			buttons: [{
			//				name: "BtnDocumento_Detalle_Cuenta_" + consecutivoComprobante,
			//				location: "after",
			//				options: {
			//					icon: "search",
			//					onClick: function () {
			//						AbrirModalComprobanteDetallePlanContable(options.row.rowIndex + 1, "Boton");
			//					}
			//				}
			//			}]


			//		}).dxValidator({
			//			validationGroup: "ValidarGestionComprobanteDetalle_" + consecutivoComprobante,
			//			validationRules: [
			//			{
			//				type: "required",
			//				message: "La cuenta es requerida "
			//			},
			//			]
			//		}).appendTo(container);
			//	}
			//},
			////Cuenta EQ
			//{
			//	caption: (configuracion_comprobante_Comprobante.modo_contable_usuario == "0") ? "Cuenta NIIF" : "Cuenta PCGA",
			//	dataField: (configuracion_comprobante_Comprobante.modo_contable_usuario == "0") ? "StrCuentaNIIF" : "StrCuentaPCGA",
			//	width: "15%",
			//	visible: (configuracion_comprobante_Comprobante.modo_contable_empresa == "2") ? true : false,
			//	allowFiltering: false,
			//	allowSorting: false,
			//	disabled: !data.habilitar_documento,
			//	cellTemplate: function (container, options) {
			//		Comprobante_Indice++;
			//		$('<div id="txtComprobante_Detalle_CuentaEQ_' + consecutivoComprobante + '"></div>').dxTextBox({
			//			value: (configuracion_comprobante_Comprobante.modo_contable_usuario == "") ? options.data.StrCuentaNIIF : options.data.StrCuentaPCGA,
			//			name: "txtComprobante_Detalle_CuentaEQ_" + consecutivoComprobante,
			//			disabled: !data.habilitar_documento,
			//			inputAttr: {
			//				id: "txtComprobante_Detalle_CuentaEQ_cursor_" + consecutivoComprobante,
			//			},
			//			tabIndex: Comprobante_Indice,
			//			accessKey: "codigo_CuentaEQ",
			//			format: {
			//				type: "fixedPoint",
			//				precision: ptro_gen_cantidad_decimales
			//			},
			//			onValueChanged: function (data) {
			//				indice = options.row.rowIndex + 1;
			//				detalle = options.data;
			//				(configuracion_comprobante_Comprobante.modo_contable_usuario == "0") ? detalle.StrCuentaNIIF = data.value : detalle.StrCuentaPCGA = data.value;
			//				//ValidarComprobanteCodigoCuenta(indice);
			//				if ($('#txtComprobante_Detalle_CuentaEQ_cursor_' + indice).val() != "") {
			//					//ActualizarComprobanteDetalle(detalle);
			//					Comprobante_detalle_pendiente_Por_Actualizar(options.row.rowIndex + 1);
			//				}
			//			},
			//			onFocusOut: function (data) {
			//				if ($('#txtComprobante_Detalle_CuentaEQ_cursor_' + (options.row.rowIndex + 1)).val() != "" && $('#txtComprobante_Detalle_CuentaEQ_cursor_' + (options.row.rowIndex + 1)).val() != undefined) {
			//					Comprobante_idControlidCuenta = (options.row.rowIndex + 1);
			//					Obtener_F4_PlanContableEquivalente($('#txtComprobante_Detalle_CuentaEQ_cursor_' + (options.row.rowIndex + 1)).val());
			//				}

			//			},
			//			onKeyDown: function (data) {
			//				if (data.event.key == "F4") {
			//					Comprobante_detalle_activo = options.data;
			//					AbrirModalComprobanteDetallePlanContableEquivalente(options.row.rowIndex + 1, "");
			//				}
			//				if (data.event.key == "Enter") {
			//					Comprobante_idControlidCuenta = (options.row.rowIndex + 1);
			//					Obtener_F4_PlanContableEquivalente($('#txtComprobante_Detalle_CuentaEQ_cursor_' + (options.row.rowIndex + 1)).val());
			//				}


			//			},
			//			buttons: [{
			//				name: "BtnDocumento_Detalle_Cuenta_" + consecutivoComprobante,
			//				location: "after",
			//				options: {
			//					icon: "search",
			//					onClick: function () {
			//						AbrirModalComprobanteDetallePlanContableEquivalente(options.row.rowIndex + 1, "Boton");
			//					}
			//				}
			//			}]


			//		}).dxValidator({
			//			validationGroup: "ValidarGestionComprobanteDetalle_" + consecutivoComprobante,
			//			validationRules: [
			//			{
			//				type: "required",
			//				message: "La Cuenta Equivalente es requerida "
			//			},
			//			 {
			//			 	type: "stringLength",
			//			 	max: 50,
			//			 	message: "Cuenta invalido"
			//			 }]
			//		}).appendTo(container);
			//	}
			//},
			//Detalle
			{
				caption: "Detalle",
				dataField: "StrDetalle",
				width: "35%",
				visible: true,
				allowFiltering: false,
				allowSorting: false,
				cellTemplate: function (container, options) {
					Comprobante_Indice++;
					$('<div id="txtComprobante_Detalle_' + consecutivoComprobante + '"></div>').dxTextBox({
						value: options.data.StrDetalle,
						name: "txtComprobante_Detalle_" + consecutivoComprobante,
						disabled: !data.habilitar_documento,
						inputAttr: {
							id: "txtComprobante_Detalle_cursor_" + consecutivoComprobante,
							style: "width: 100%;",
						},

						tabIndex: Comprobante_Indice,
						onValueChanged: function (data) {
							indice = options.row.rowIndex + 1;
							detalle = options.data;
							detalle.StrDetalle = data.value;
							//if ($('#txtComprobante_Detalle_' + indice).text() != "") {								
							Comprobante_detalle_pendiente_Por_Actualizar(options.row.rowIndex + 1);
							//}
						},
						//onFocusOut: function (data) {
						//	if (options.value != data.component._parsedValue) {
						//		detalle = options.data;
						//		detalle.StrDetalle = data.component._parsedValue;
						//		options.value = data.component._parsedValue;
						//		Comprobante_detalle_pendiente_Por_Actualizar(options.row.rowIndex + 1);
						//	}
						//},
						onKeyDown: function (data) {
							if (data.event.key == "Enter") {
								irAlSiguienteCampoComprobante("Detalle", $("#txtComprobante_Detalle_CuentaContable_cursor_" + (options.row.rowIndex + 1)).val(), (options.row.rowIndex + 1));
							}
						}


					}).appendTo(container);
				}
			},
			//Tercero
			{
				caption: "Tercero",
				dataField: "StrTercero",
				width: "15%",
				allowFiltering: false,
				allowSorting: false,
				disabled: !data.habilitar_documento,
				cellTemplate: function (container, options) {
					Comprobante_Indice++;
					$('<div id="txtComprobante_Detalle_Tercero_' + consecutivoComprobante + '"></div>').dxTextBox({
						value: options.data.StrTercero,
						name: "txtComprobante_Detalle_Tercero_" + consecutivoComprobante,
						disabled: !data.habilitar_documento,
						inputAttr: {
							id: "txtComprobante_Detalle_Tercero_cursor_" + consecutivoComprobante,
						},
						tabIndex: Comprobante_Indice,
						accessKey: "codigo_Tercero",
						format: {
							type: "fixedPoint",
							precision: ptro_gen_cantidad_decimales
						},
						onValueChanged: function (data) {
							indice = options.row.rowIndex + 1;
							detalle = options.data;
							detalle.StrTercero = data.value;
							ValidarComprobanteTercero(indice);
							//if ($('#txtComprobante_Detalle_Descripcion_Tercero_' + indice).text() != "") {
							Comprobante_detalle_pendiente_Por_Actualizar(options.row.rowIndex + 1);
							//}
						},
						onFocusOut: function (data) {
							if ($('#txtComprobante_Detalle_Descripcion_Tercero_' + (options.row.rowIndex + 1)).text() == "" || $('#txtComprobante_Detalle_Descripcion_Tercero_' + (options.row.rowIndex + 1)).text() == undefined) {
								Comprobante_idControlidCuenta = options.row.rowIndex + 1;
								ValidarComprobanteTercero(options.row.rowIndex + 1);
							}

						},
						onKeyDown: function (data) {

							if (data.event.key == "F4") {
								Comprobante_idControlidCuenta = options.row.rowIndex + 1;
								Comprobante_detalle_activo = options.data;
								AbrirModalComprobanteDetalleTerceros(options.row.rowIndex + 1, "");
							}
							if (data.event.key == "Enter") {
								irAlSiguienteCampoComprobante("Tercero", $("#txtComprobante_Detalle_CuentaContable_cursor_" + (options.row.rowIndex + 1)).val(), (options.row.rowIndex + 1));
							}
						},
						buttons: [{
							name: "BtnDocumento_Detalle_Cuenta_" + consecutivoComprobante,
							location: "after",
							options: {
								icon: "search",
								onClick: function () {
									Comprobante_idControlidCuenta = options.row.rowIndex + 1;
									AbrirModalComprobanteDetalleTerceros(options.row.rowIndex + 1, "Boton");
								}
							}
						}]


					}).dxValidator({
						validationGroup: "ValidarGestionComprobanteDetalle_" + consecutivoComprobante,
						validationRules: [
						//{
						//	type: "required",
						//	//min: configuracion_Comprobante_documento.det_Debito_minima,
						//	message: "La Debito minima es " + configuracion_Comprobante_documento.det_Debito_minima
						//},
							{
								type: "stringLength",
								max: 50,
								message: "Cuenta invalido"
							}]
					}).appendTo(container);
				}
			},
			//Referencia
			{
				caption: "Referencia",
				dataField: "StrReferencia",
				width: "9%",
				allowFiltering: false,
				allowSorting: false,
				disabled: !data.habilitar_documento,
				cellTemplate: function (container, options) {
					Comprobante_Indice++;
					$('<div id="txtComprobante_Detalle_Referencia_' + consecutivoComprobante + '"></div>').dxTextBox({
						value: options.data.StrReferencia,
						name: "txtComprobante_Detalle_Referencia_" + consecutivoComprobante,
						disabled: !data.habilitar_documento,
						inputAttr: {
							id: "txtComprobante_Detalle_Referencia_cursor_" + consecutivoComprobante,
							style: "width: 100%; text-align:right;",
						},

						tabIndex: Comprobante_Indice,
						onValueChanged: function (data) {
							indice = options.row.rowIndex + 1;
							detalle = options.data;
							detalle.StrReferencia = data.value;
							Comprobante_detalle_pendiente_Por_Actualizar(options.row.rowIndex + 1);
						},
						//onFocusOut: function (data) {
						//	if (options.value != data.component._parsedValue) {
						//		detalle = options.data;
						//		detalle.StrReferencia = data.component._parsedValue;
						//		options.value = data.component._parsedValue;
						//		Comprobante_detalle_pendiente_Por_Actualizar(options.row.rowIndex + 1);
						//	}
						//},
						//onKeyDown: function (data) {
						//	if (data.event.key == "Enter") {

						//	}
						//}


					}).appendTo(container);
				},


			},

			//Base
			{
				caption: "Base",
				dataField: "IntBase",
				width: "9%",
				allowFiltering: false,
				allowSorting: false,
				disabled: !data.habilitar_documento,
				cellTemplate: function (container, options) {
					Comprobante_Indice++;
					$('<div id="txtComprobante_Detalle_Base_' + consecutivoComprobante + '"></div>').dxNumberBox({
						value: options.data.IntBase,
						name: "txtComprobante_Detalle_Base_" + consecutivoComprobante,
						disabled: !data.habilitar_documento,
						inputAttr: {
							id: "txtComprobante_Detalle_Base_cursor_" + consecutivoComprobante,
							style: "width: 100%; text-align:right;",
						},

						tabIndex: Comprobante_Indice,
						format: {
							type: "fixedPoint",
							precision: ptro_gen_cantidad_decimales
						},
						onValueChanged: function (data) {
							indice = options.row.rowIndex + 1;
							detalle = options.data;
							detalle.IntBase = data.value;
							Comprobante_detalle_pendiente_Por_Actualizar(options.row.rowIndex + 1);
						},
						//onFocusOut: function (data) {
						//	if (options.value != data.component._parsedValue) {
						//		detalle = options.data;
						//		detalle.IntBase = data.component._parsedValue;
						//		options.value = data.component._parsedValue;
						//		Comprobante_detalle_pendiente_Por_Actualizar(options.row.rowIndex + 1);
						//	}
						//},
						onKeyDown: function (data) {
							if (data.event.key == "Enter") {
								if (options.data.IdSeguridad == "" || options.data.IdSeguridad == undefined) {
									detalle = options.data;
									detalle.IntBase = data.component._parsedValue;
									GuardarComprobanteDetalle(detalle);
									//$("#txtComprobante_Detalle_Boton_" + (options.row.rowIndex + 1)).hide();

								} else {
									var datos = $("#txtComprobante_Detalle_Boton_" + (options.row.rowIndex + 1));
									if (datos[0].accessKey == "si") {
										detalle = options.data;
										detalle.IntBase = data.component._parsedValue;
										ActualizarComprobanteDetalle(detalle, (options.row.rowIndex + 1));
									}
								}



							}
						}


					})
					//.dxValidator({
					//	validationGroup: ValidarGestionComprobanteDetalle,
					//	validationRules: [{
					//		type: "numeric",
					//		message: "El campo debe ser numerico"
					//	}]
					//})
					.appendTo(container);
				},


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
									var cuenta = (configuracion_comprobante_Comprobante.modo_contable_usuario == "0") ? options.data.StrCuentaPCGA : options.data.StrCuentaNIIF;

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
				width: "5%",
				disabled: !data.habilitar_documento,
				cellTemplate: function (container, options) {
					//Comprobante_Indice++;
					$("<div id='txtComprobante_Detalle_Boton_" + consecutivoComprobante + "' style='display:none;'></div>").dxButton({
						icon: "check",
						type: "success",
						name: "txtComprobante_Detalle_Boton" + consecutivoComprobante,
						id: "txtComprobante_Detalle_Boton" + consecutivoComprobante,
						disabled: !data.habilitar_documento,
						validationGroup: "ValidarGestionComprobanteDetalle_" + consecutivoComprobante,
						inputAttr: {
							id: "txtComprobante_Detalle_Boton" + consecutivoComprobante,
							style: "width: 100%; text-align:center;",
						},
						accessKey: "No",
						onClick: function (e) {
							var result = e.validationGroup.validate();
							if (result.isValid) {
								if (options.data.IdSeguridad == "" || options.data.IdSeguridad == undefined) {
									GuardarComprobanteDetalle(detalle);
									//$("#txtComprobante_Detalle_Boton_" + (options.row.rowIndex + 1)).hide();
								} else {
									ActualizarComprobanteDetalle(options.data, (options.row.rowIndex + 1));
								}
							} else {
								DevExpress.ui.notify("Debe validar los campos que estan en color rojo para poder guardar", 'error', 3000);
							}

						},
						onContentReady: function (e) {

							setTimeout(function () {
								$("#txtComprobante_Detalle_Boton_" + (options.row.rowIndex + 1)).hide();
							}
							, 200);

						}
					}).appendTo(container);
				}
			}
			]
			//Totales	

			//, summary: {
			//	totalItems: [
			//	{
			//		column: "IntDebito",
			//		summaryType: "sum",
			//		displayFormat: "{0}",
			//		customizeText: function (data) {
			//			return FormatoHgi.monto(data.value, ptro_gen_valor_decimales);
			//		}
			//	},
			//	{
			//		column: "IntCredito",
			//		summaryType: "sum",
			//		displayFormat: "{0}",
			//		customizeText: function (data) {
			//			return FormatoHgi.monto(data.value, ptro_gen_valor_decimales);
			//		}
			//	}
			//	]
			//}
		});

		//Crear Nueva linea en blanco
		//CrearNuevoConDetalle(detalle_comprobante_encabezado_en_blanco.detalles);
	}








	//Consultar Comprobante
	ConsultarComprobante = function (Codigo) {

		SrvComprobantes.ObtenerPorCodigo(Codigo).then(function (data) {
			console.log(data);



			$("#TxtComprobante_Codigo").dxTextBox({ value: data.Datos.StrIdComprobante });
			$("#TxtComprobante_Descripcion").dxTextBox({ value: data.Datos.StrDescripcion });
			
			Set_Comprobante_Transaccion(data.Datos.transaccion);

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


//	//******************************Duplicar Comprobante
//	$scope.ButtonOptionsDuplicarComprobante = {
//		icon: "repeat",
//		tabIndex: 6,
//		onClick: function (e) {
//			AbrirModalDuplicarComprobante();
//		},
//		onInitialized: function (e) {
//			setTimeout(function () {
//				$('div[data-dx-button="ButtonOptionsDuplicarComprobante"]').prop('title', 'Duplicar Comprobante');
//			}, 1000);
//		}
//	};


//	SrvComboTabla.ObtenerFiltro({
//		Titulo: "Comprobante",
//		Nombre: 'Duplicar_Comprobante_Gestion_Comprobante',
//		urlapi: '/api/Comprobantes/Consultar?valida_permiso=false',
//		ValidarVacio: true,
//		index: 90000,
//		LargoCodigo: 3,
//		LargoTexto: 9,
//		//Grupo_Validacion: "ValidarGestionDuplicarComprobante"
//	}).then(function (Datos) {
//		$scope.Duplicar_Comprobante_Gestion_Comprobante = Datos;
//	});

//	$("#Duplicar_Comprobante_Gestion_Documento").keydown(function (data) {

//	});



//	$("#BtnGuardarComprobante_Duplicar_Comprobante").dxButton({
//		tabIndex: 90002,
//		icon: "save",
//		text: "Aceptar",
//		type: "default",
//		onClick: function (e) {
//			if (txt_hgi_Duplicar_Comprobante_Gestion_Comprobante) {
//				if ($("#Duplicar_Comprobante_Gestion_Documento").val()) {
//					SrvComprobantes.DuplicarComprobante(txt_hgi_Comprobante_Gestion_Comprobante, $("#txtComprobanteGestion").val(), txt_hgi_Duplicar_Comprobante_Gestion_Comprobante, $("#Duplicar_Comprobante_Gestion_Documento").val()).then(function (data) {
//						DevExpress.ui.notify("Documento duplicado con exito", 'success', 3000);
//						$("#txtComprobanteGestion").val(data.IntDocumento);
//						txt_hgi_Comprobante = data.IntDocumento;
//						txt_hgi_Comprobante_idSeguridad = data.IdSeguridad;
//						ConsultarComprobantesDetalle(data);
//						LlenarEncabezado_Comprobante(data);
//						setTimeout(function () {
//							$('input[accesskey="codigo_Cuenta"]:last').focus();
//						}
//							, 500);

//						//Actualiza el grid de lista de documentos
//						AlmacenComprobantesGestionEncabezadoGeneral.push([{
//							type: "update",
//							key: txt_hgi_Comprobante_idSeguridad,
//							data: data
//						}]);

//						$("#ListagridComprobantes").dxDataGrid("instance").refresh();

//						cerrarModal('modal_Comprobante_Duplicar_Comprobante');
//					});
//				} else {
//					DevExpress.ui.notify("Debe seleccionar el documento referecencia", 'error', 3000);
//				}
//			} else {
//				DevExpress.ui.notify("Debe seleccionar el comprobante referecencia", 'error', 3000);
//			}

//		},

//	});


//	$("#BtnCancelarComprobante_Duplicar_Comprobante").dxButton({
//		tabIndex: 503,
//		icon: "close",
//		text: "Cancelar",
//		type: "normal",
//		onClick: function (e) {
//		}
//	});



//	function AbrirModalDuplicarComprobante() {

//		if (txt_hgi_Comprobante_Gestion_Comprobante) {
//			if ($("#txtComprobanteGestion").val()) {
//				if (txt_hgi_Comprobante_idSeguridad) {
//					Set_Duplicar_Comprobante_Gestion_Comprobante(txt_hgi_Comprobante_Gestion_Comprobante);
//					$("#Duplicar_Comprobante_Gestion_Documento").val($("#txtComprobanteGestion").val());
//					abrirModal('modal_Comprobante_Duplicar_Comprobante');
//					$("#txt_filtro_Duplicar_Comprobante_Gestion_Comprobante").focus();
//				} else {
//					DevExpress.ui.notify("Para duplicar un comprobante, debe crear el encabezado del documento", 'error', 3000);
//				}
//			} else {
//				DevExpress.ui.notify("Para duplicar un comprobante, debe crear el encabezado del documento", 'error', 3000);
//			}

//		} else {
//			DevExpress.ui.notify("Para duplicar un comprobante, debe crear el encabezado del documento", 'error', 3000);
//		}


//	}

//	//***************************************Duplicar Comprobante



//	//Eliminar Comprobante
//	function EliminarComprobante(IdSeguridad) {
//		SrvComprobantes.Eliminar(IdSeguridad).then(function (data) {
//			ComprobantesIrAConsulta();

//			AlmacenComprobantesGestionEncabezadoGeneral.push([{
//				type: "remove",
//				key: IdSeguridad
//			}]);

//			$("#ListagridComprobantes").dxDataGrid("instance").refresh();

//		});
//	}

//	function RefrescarComprobanteContableNivel2(Codigo, Comprobante_idControlidCuenta) {
//		fLen = Datos_F4_PlanContable.length;
//		var CuentaExiste = false;
//		for (i = 0; i < fLen; i++) {
//			if (Datos_F4_PlanContable[i].IdCuenta == Codigo) {

//				if (Datos_F4_PlanContable[i].CuentaMovimiento) {

//					//Activar Campos
//					//Tercero
//					if (Datos_F4_PlanContable[i].Tercero == 0) {
//						$('#txtComprobante_Detalle_Tercero_' + Comprobante_idControlidCuenta).dxTextBox({ disabled: true });
//					} else {
//						$('#txtComprobante_Detalle_Tercero_' + Comprobante_idControlidCuenta).dxTextBox({ disabled: false });
//					}

//					//Documento Referencia
//					if (Datos_F4_PlanContable[i].Referencia == 0) {
//						$('#txtComprobante_Detalle_Referencia_' + Comprobante_idControlidCuenta).dxTextBox({ disabled: true });
//					} else {
//						$('#txtComprobante_Detalle_Referencia_' + Comprobante_idControlidCuenta).dxTextBox({ disabled: false });
//					}

//					//Documento Base
//					if (Datos_F4_PlanContable[i].Base == 0) {
//						$('#txtComprobante_Detalle_Base_' + Comprobante_idControlidCuenta).dxNumberBox({ disabled: true });
//					} else {
//						$('#txtComprobante_Detalle_Base_' + Comprobante_idControlidCuenta).dxNumberBox({ disabled: false });
//					}
//				}
//				break;
//			}
//		}
//		return true;
//	}

//	function RefrescarComprobanteContable(Comprobante_detalle) {

//		var cant = Comprobante_detalle.length;
//		for (z = 0; z < cant; z++) {
//			if (configuracion_comprobante_Comprobante.modo_contable_usuario == "0") {

//				try {
//					RefrescarComprobanteContableNivel2(Comprobante_detalle[z].StrCuentaPCGA, (z + 1));
//				} catch (e) {

//				}
//			} else {
//				RefrescarComprobanteContableNivel2(Comprobante_detalle[z].StrCuentaNIIF, (z + 1));
//			}
//		}


//	}


//	var ValidarGestionComprobante = "ValidarGestionComprobante";
//	$("#summary_Comprobante").dxValidationSummary({
//		validationGroup: ValidarGestionComprobante
//	});

//	var ValidarGestionComprobanteDetalle = "ValidarGestionComprobanteDetalle";

//	$("#summary_Comprobante_detalle").dxValidationSummary({
//		validationGroup: ValidarGestionComprobanteDetalle,
//	});

//	$('#lbltituloPagina').text("Documentos Contables");
//	$('#lblRutaPagina').text("Documentos Contables");



//	$("#txtComprobanteDescripcionCredito").dxNumberBox({
//		readOnly: true,
//		value: 0,
//		inputAttr: {
//			style: "text-align:right;",
//		}
//	});
//	$("#txtComprobanteDescripcionDebito").dxNumberBox({
//		readOnly: true,
//		value: 0,
//		inputAttr: {
//			style: "text-align:right;",
//		}
//	});
//	$("#txtComprobanteDescripcionDiferencia").dxNumberBox({
//		readOnly: true,
//		value: 0,
//		inputAttr: {
//			style: "text-align:right;",
//		}
//	});

//	SrvComboTabla.ObtenerFiltro({
//		Titulo: "Comprobante",
//		Nombre: 'Comprobante_Gestion_Comprobante',
//		urlapi: '/api/Comprobantes/Consultar?valida_permiso=false',
//		ValidarVacio: true,
//		index: 0,
//		LargoCodigo: 3,
//		LargoTexto: 9,
//		Nombre_Function: "TeclaEnterComprobanteComprobantes();",
//		Grupo_Validacion: "ValidarGestionComprobante"
//	}
//		).then(function (Datos) {
//			$scope.Comprobante_Gestion_Comprobante = Datos;
//			//setTimeout(function () {
//			//	if ($routeParams.IdSeguridad == undefined || $routeParams.IdSeguridad == '') {
//			//		$("#txt_filtro_Comprobante_Gestion_Comprobante").focus();
//			//	} else {
//			//		//Se puede configurar el foco de algún control para la edición
//			//	}
//			//}, 1000);

//		});

//	$("#txtComprobanteGestion").keydown(function (data) {

//		if (data.key == "Enter") {
//			//Asignamos el valor del textbox a la variable
//			txt_hgi_Comprobante = $("#txtComprobanteGestion").val();

//			//Consultamos el documento
//			if (txt_hgi_Comprobante != "") {
//				ConsultarComprobante(txt_hgi_Comprobante);
//			} else {
//				$("#Fecha_Comprobante_Gestion_Comprobante_cursor").focus();
//			}

//		}
//		if (data.key == "F8") {
//			AbrirModalDuplicarComprobante();
//		}
//	});

//	var now = new Date().toDateString();

//	$("#Fecha_Comprobante_Gestion_Comprobante").dxDateBox({
//		value: now,
//		width: '30%',
//		displayFormat: "yyyy-MM-dd",
//		inputAttr: {
//			id: "Fecha_Comprobante_Gestion_Comprobante_cursor",
//		},
//		onValueChanged: function (data) {
//			txt_hgi_Comprobante_fecha = new Date(data.value).toDateString();
//		},
//		onKeyDown: function (data) {
//			if (data.event.key == "Enter") {
//				$("#BtnGuardarComprobante").focus();
//			}
//		},
//	}).dxValidator({
//		validationGroup: "ValidarGestionComprobante",
//		validationRules: [
//		{
//			type: "required",
//			message: "La fecha es requerida para crear o actualizar el documento"
//		},
//		]
//	})



//	//Botoón guardar
//	$("#BtnGuardarComprobante").dxButton({
//		icon: "save",
//		text: "Guardar",
//		type: "success",
//		validationGroup: ValidarGestionComprobante,
//		onClick: function (e) {
//			var result = e.validationGroup.validate();
//			if (result.isValid) {
//				GuardarEncabezadoComprobante();
//			} else {
//				abrirModal("modal_Comprobante_validacion");
//			}
//		},

//	});

//	$("#BtnEliminarComprobante").dxButton({
//		icon: "close",
//		text: "Eliminar",
//		type: "danger",
//		visible: false,
//		validationGroup: ValidarGestionComprobante,
//		onClick: function (e) {
//			var result = e.validationGroup.validate();
//			if (result.isValid) {
//				LoadSwalConfirm('error', 'Proceso', '¿Desea eliminar el documento: ' + $("#txtComprobanteGestion").val() + ' ?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', EliminarComprobante, txt_hgi_Comprobante_idSeguridad);
//			} else {
//				abrirModal("modal_Comprobante_validacion");
//			}
//		}
//	});

//	//Eliminar Documento
//	function EliminarDocumento(IdSeguridad) {
//		SrvComprobantes.Eliminar(IdSeguridad).then(function (data) {
//			window.location.assign("../Masters/Master.html#!/Documentos");
//		});
//	}

//	$("#BtnAtrasComprobante").dxButton({
//		icon: "undo",
//		text: "Atras",
//		type: "default",
//		onClick: function (e) {
//			ComprobantesIrAConsulta();
//		}
//	});

//	$("#BtnImprimirComprobante").dxButton({
//		icon: "print",
//		text: "Imprimir",
//		visible: false,
//		onClick: function (e) {
//			$.ajax({
//				url: sessionStorage.getItem("RutaServicios") + '/api/ObtenerAutenticacion', type: 'GET',
//				headers:
//				{
//					'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
//				},
//				success: function (datos) {
//					if (txt_hgi_Comprobante_idSeguridad != undefined && txt_hgi_Comprobante_idSeguridad != "") {
//						OpenNewWindowPost(sessionStorage.getItem("RutaServicios") + "/Views/ReportViewer.aspx", {
//							auth: JSON.stringify(datos),
//							id_seguridad: txt_hgi_Comprobante_idSeguridad,
//							tipo_documento: 4
//						});
//					}
//				}
//			});

//		}
//	});


//	ConsultarComprobantesDetalle("");

//	function ConsultarComprobantesDetalle(data) {
//		if (data == undefined || data == "") {
//			Comprobante_detalle = detalle_comprobante_encabezado_en_blanco.detalles;
//		} else {
//			Comprobante_detalle = data.detalles;
//		}
//		AlmacenComprobantesGestionEncabezado = new DevExpress.data.ArrayStore({
//			key: "IdSeguridad",
//			data: Comprobante_detalle
//		});

//		consecutivoComprobante = 0;
//		$("#gridComprobantes").dxDataGrid({
//			dataSource: {
//				store: AlmacenComprobantesGestionEncabezado,
//				reshapeOnPush: true
//			},
//			rowAlternationEnabled: true,
//			showRowLines: true,
//			showColumnLines: true,
//			showBorders: true,
//			scrolling: {
//				mode: "virtual"
//			},
//			onFocusedCellChanging: function (e) {

//				var registro_anterior = e.prevRowIndex + 1;
//				var registro_actual = e.newRowIndex + 1;
//				if (registro_anterior != registro_actual) {


//					actualizar_descripcion_campos_encabezado(registro_actual);
//					if (registro_anterior > 0) {

//						try {
//							var datos = $("#txtComprobante_Detalle_Boton_" + registro_anterior);
//							if (datos[0].accessKey == "si") {
//								ActualizarComprobanteDetalle(e.rows[e.prevRowIndex].data, registro_anterior);
//							}
//						} catch (e) {
//						}
//					}
//				}
//			},
//			onContentReady: function (e) {

//				$("input[type=text]").focus(function () {
//					this.select();
//				});
//				//Texto seleccionado al tener Foco
//				$("input[type=number]").focus(function () {
//					this.select();
//				});
//				$('#gridComprobantes tr td').keydown(function (data) {
//					if (data.keyCode == 13 || data.keyCode == 113) {
//						var dato = data.target;
//						var control = dato.querySelector('.dx-texteditor-input');
//						if (control != null) {
//							setTimeout(function () {
//								$('#' + control.id).focus();
//							}, 100);
//						} else {
//							control = dato.querySelector('input');
//							if (control != null) {
//								setTimeout(function () {
//									$("input[name=" + control.name + "]").parent().focus()
//								}, 100);
//							}
//						}
//					}
//				});

//				RefrescarComprobanteContable(Comprobante_detalle);
//			},
//			allowColumnResizing: true,
//			columns: [
//			//Consecutivo
//			{

//				width: "0%",
//				visible: true,
//				allowFiltering: false,
//				allowSorting: false,
//				cellTemplate: function (container, options) {
//					consecutivoComprobante = (options.row.rowIndex + 1);
//					$('<div style=\"width: "100%"\">')
//						.append($('<label class="ng-pristine ng-untouched ng-valid ng-empty"  style=\"width: 100%;" >' + (options.row.rowIndex + 1) + '</label>'))
//						.appendTo(container);
//				},
//			},
//			//Id de Seguridad
//			{
//				caption: "",
//				dataField: "IdSeguridad",
//				width: "0%",
//				visible: true,
//				allowColumnResizing: false,
//				cellTemplate: function (container, options) {
//					$('<hidden>')
//						.append($('<hidden  id="txtIdSeguridad_' + consecutivoComprobante + '">' + options.data.IdSeguridad + '</hidden>'))
//						.appendTo(container);
//				},
//			},
//			//Cuenta 
//			{
//				caption: "Cuenta",
//				dataField: (configuracion_comprobante_Comprobante.modo_contable_usuario == "0") ? "StrCuentaPCGA" : "StrCuentaNIIF",
//				width: "15%",
//				allowFiltering: false,
//				allowSorting: false,
//				disabled: !data.habilitar_documento,
//				cellTemplate: function (container, options) {
//					Comprobante_Indice++;
//					$('<div id="txtComprobante_Detalle_CuentaContable_' + consecutivoComprobante + '"></div>').dxTextBox({
//						value: (configuracion_comprobante_Comprobante.modo_contable_usuario == "") ? options.data.StrCuentaPCGA : options.data.StrCuentaNIIF,
//						name: "txtComprobante_Detalle_CuentaContable_" + consecutivoComprobante,
//						disabled: !data.habilitar_documento,
//						inputAttr: {
//							id: "txtComprobante_Detalle_CuentaContable_cursor_" + consecutivoComprobante,
//						},
//						tabIndex: Comprobante_Indice,
//						accessKey: "codigo_Cuenta",
//						format: {
//							type: "fixedPoint",
//							precision: ptro_gen_cantidad_decimales
//						},
//						onValueChanged: function (data) {
//							indice = options.row.rowIndex + 1;
//							detalle = options.data;
//							(configuracion_comprobante_Comprobante.modo_contable_usuario == "0") ? detalle.StrCuentaPCGA = data.value : detalle.StrCuentaNIIF = data.value;
//							ValidarComprobanteCodigoCuenta(indice);
//							if ($('#txtComprobante_Detalle_CuentaContable_cursor_' + indice).val() != "") {
//								//ActualizarComprobanteDetalle(detalle);
//								Comprobante_detalle_pendiente_Por_Actualizar(options.row.rowIndex + 1);
//							}
//						},
//						onFocusOut: function (data) {
//							//	if ($('#txtComprobante_Detalle_CuentaContable_cursor_' + (options.row.rowIndex + 1)).val() != "" && $('#txtComprobante_Detalle_CuentaContable_cursor_' + (options.row.rowIndex + 1)).val() != undefined) {
//							Comprobante_idControlidCuenta = (options.row.rowIndex + 1);
//							//Obtener_F4_PlanContable($('#txtComprobante_Detalle_CuentaContable_cursor_' + (options.row.rowIndex + 1)).val());
//							ValidarComprobanteCodigoCuenta(options.row.rowIndex + 1);
//							//}

//						},
//						onKeyDown: function (data) {
//							if (data.event.key == "F4") {
//								Comprobante_detalle_activo = options.data;
//								AbrirModalComprobanteDetallePlanContable(options.row.rowIndex + 1, "");
//							}
//							if (data.event.key == "Enter") {
//								Comprobante_idControlidCuenta = (options.row.rowIndex + 1);
//								//Obtener_F4_PlanContable($('#txtComprobante_Detalle_CuentaContable_cursor_' + (options.row.rowIndex + 1)).val());
//							}


//						},
//						buttons: [{
//							name: "BtnDocumento_Detalle_Cuenta_" + consecutivoComprobante,
//							location: "after",
//							options: {
//								icon: "search",
//								onClick: function () {
//									AbrirModalComprobanteDetallePlanContable(options.row.rowIndex + 1, "Boton");
//								}
//							}
//						}]


//					}).dxValidator({
//						validationGroup: "ValidarGestionComprobanteDetalle_" + consecutivoComprobante,
//						validationRules: [
//						{
//							type: "required",
//							message: "La cuenta es requerida "
//						},
//						]
//					}).appendTo(container);
//				}
//			},
//			//Cuenta EQ
//			{
//				caption: (configuracion_comprobante_Comprobante.modo_contable_usuario == "0") ? "Cuenta NIIF" : "Cuenta PCGA",
//				dataField: (configuracion_comprobante_Comprobante.modo_contable_usuario == "0") ? "StrCuentaNIIF" : "StrCuentaPCGA",
//				width: "15%",
//				visible: (configuracion_comprobante_Comprobante.modo_contable_empresa == "2") ? true : false,
//				allowFiltering: false,
//				allowSorting: false,
//				disabled: !data.habilitar_documento,
//				cellTemplate: function (container, options) {
//					Comprobante_Indice++;
//					$('<div id="txtComprobante_Detalle_CuentaEQ_' + consecutivoComprobante + '"></div>').dxTextBox({
//						value: (configuracion_comprobante_Comprobante.modo_contable_usuario == "") ? options.data.StrCuentaNIIF : options.data.StrCuentaPCGA,
//						name: "txtComprobante_Detalle_CuentaEQ_" + consecutivoComprobante,
//						disabled: !data.habilitar_documento,
//						inputAttr: {
//							id: "txtComprobante_Detalle_CuentaEQ_cursor_" + consecutivoComprobante,
//						},
//						tabIndex: Comprobante_Indice,
//						accessKey: "codigo_CuentaEQ",
//						format: {
//							type: "fixedPoint",
//							precision: ptro_gen_cantidad_decimales
//						},
//						onValueChanged: function (data) {
//							indice = options.row.rowIndex + 1;
//							detalle = options.data;
//							(configuracion_comprobante_Comprobante.modo_contable_usuario == "0") ? detalle.StrCuentaNIIF = data.value : detalle.StrCuentaPCGA = data.value;
//							//ValidarComprobanteCodigoCuenta(indice);
//							if ($('#txtComprobante_Detalle_CuentaEQ_cursor_' + indice).val() != "") {
//								//ActualizarComprobanteDetalle(detalle);
//								Comprobante_detalle_pendiente_Por_Actualizar(options.row.rowIndex + 1);
//							}
//						},
//						onFocusOut: function (data) {
//							if ($('#txtComprobante_Detalle_CuentaEQ_cursor_' + (options.row.rowIndex + 1)).val() != "" && $('#txtComprobante_Detalle_CuentaEQ_cursor_' + (options.row.rowIndex + 1)).val() != undefined) {
//								Comprobante_idControlidCuenta = (options.row.rowIndex + 1);
//								Obtener_F4_PlanContableEquivalente($('#txtComprobante_Detalle_CuentaEQ_cursor_' + (options.row.rowIndex + 1)).val());
//							}

//						},
//						onKeyDown: function (data) {
//							if (data.event.key == "F4") {
//								Comprobante_detalle_activo = options.data;
//								AbrirModalComprobanteDetallePlanContableEquivalente(options.row.rowIndex + 1, "");
//							}
//							if (data.event.key == "Enter") {
//								Comprobante_idControlidCuenta = (options.row.rowIndex + 1);
//								Obtener_F4_PlanContableEquivalente($('#txtComprobante_Detalle_CuentaEQ_cursor_' + (options.row.rowIndex + 1)).val());
//							}


//						},
//						buttons: [{
//							name: "BtnDocumento_Detalle_Cuenta_" + consecutivoComprobante,
//							location: "after",
//							options: {
//								icon: "search",
//								onClick: function () {
//									AbrirModalComprobanteDetallePlanContableEquivalente(options.row.rowIndex + 1, "Boton");
//								}
//							}
//						}]


//					}).dxValidator({
//						validationGroup: "ValidarGestionComprobanteDetalle_" + consecutivoComprobante,
//						validationRules: [
//						{
//							type: "required",
//							message: "La Cuenta Equivalente es requerida "
//						},
//						 {
//						 	type: "stringLength",
//						 	max: 50,
//						 	message: "Cuenta invalido"
//						 }]
//					}).appendTo(container);
//				}
//			},
//			//Detalle
//			{
//				caption: "Detalle",
//				dataField: "StrDetalle",
//				width: "35%",
//				visible: true,
//				allowFiltering: false,
//				allowSorting: false,
//				cellTemplate: function (container, options) {
//					Comprobante_Indice++;
//					$('<div id="txtComprobante_Detalle_' + consecutivoComprobante + '"></div>').dxTextBox({
//						value: options.data.StrDetalle,
//						name: "txtComprobante_Detalle_" + consecutivoComprobante,
//						disabled: !data.habilitar_documento,
//						inputAttr: {
//							id: "txtComprobante_Detalle_cursor_" + consecutivoComprobante,
//							style: "width: 100%;",
//						},

//						tabIndex: Comprobante_Indice,
//						onValueChanged: function (data) {
//							indice = options.row.rowIndex + 1;
//							detalle = options.data;
//							detalle.StrDetalle = data.value;
//							//if ($('#txtComprobante_Detalle_' + indice).text() != "") {								
//							Comprobante_detalle_pendiente_Por_Actualizar(options.row.rowIndex + 1);
//							//}
//						},
//						//onFocusOut: function (data) {
//						//	if (options.value != data.component._parsedValue) {
//						//		detalle = options.data;
//						//		detalle.StrDetalle = data.component._parsedValue;
//						//		options.value = data.component._parsedValue;
//						//		Comprobante_detalle_pendiente_Por_Actualizar(options.row.rowIndex + 1);
//						//	}
//						//},
//						onKeyDown: function (data) {
//							if (data.event.key == "Enter") {
//								irAlSiguienteCampoComprobante("Detalle", $("#txtComprobante_Detalle_CuentaContable_cursor_" + (options.row.rowIndex + 1)).val(), (options.row.rowIndex + 1));
//							}
//						}


//					}).appendTo(container);
//				}
//			},
//			//Tercero
//			{
//				caption: "Tercero",
//				dataField: "StrTercero",
//				width: "15%",
//				allowFiltering: false,
//				allowSorting: false,
//				disabled: !data.habilitar_documento,
//				cellTemplate: function (container, options) {
//					Comprobante_Indice++;
//					$('<div id="txtComprobante_Detalle_Tercero_' + consecutivoComprobante + '"></div>').dxTextBox({
//						value: options.data.StrTercero,
//						name: "txtComprobante_Detalle_Tercero_" + consecutivoComprobante,
//						disabled: !data.habilitar_documento,
//						inputAttr: {
//							id: "txtComprobante_Detalle_Tercero_cursor_" + consecutivoComprobante,
//						},
//						tabIndex: Comprobante_Indice,
//						accessKey: "codigo_Tercero",
//						format: {
//							type: "fixedPoint",
//							precision: ptro_gen_cantidad_decimales
//						},
//						onValueChanged: function (data) {
//							indice = options.row.rowIndex + 1;
//							detalle = options.data;
//							detalle.StrTercero = data.value;
//							ValidarComprobanteTercero(indice);
//							//if ($('#txtComprobante_Detalle_Descripcion_Tercero_' + indice).text() != "") {
//							Comprobante_detalle_pendiente_Por_Actualizar(options.row.rowIndex + 1);
//							//}
//						},
//						onFocusOut: function (data) {
//							if ($('#txtComprobante_Detalle_Descripcion_Tercero_' + (options.row.rowIndex + 1)).text() == "" || $('#txtComprobante_Detalle_Descripcion_Tercero_' + (options.row.rowIndex + 1)).text() == undefined) {
//								Comprobante_idControlidCuenta = options.row.rowIndex + 1;
//								ValidarComprobanteTercero(options.row.rowIndex + 1);
//							}

//						},
//						onKeyDown: function (data) {

//							if (data.event.key == "F4") {
//								Comprobante_idControlidCuenta = options.row.rowIndex + 1;
//								Comprobante_detalle_activo = options.data;
//								AbrirModalComprobanteDetalleTerceros(options.row.rowIndex + 1, "");
//							}
//							if (data.event.key == "Enter") {
//								irAlSiguienteCampoComprobante("Tercero", $("#txtComprobante_Detalle_CuentaContable_cursor_" + (options.row.rowIndex + 1)).val(), (options.row.rowIndex + 1));
//							}
//						},
//						buttons: [{
//							name: "BtnDocumento_Detalle_Cuenta_" + consecutivoComprobante,
//							location: "after",
//							options: {
//								icon: "search",
//								onClick: function () {
//									Comprobante_idControlidCuenta = options.row.rowIndex + 1;
//									AbrirModalComprobanteDetalleTerceros(options.row.rowIndex + 1, "Boton");
//								}
//							}
//						}]


//					}).dxValidator({
//						validationGroup: "ValidarGestionComprobanteDetalle_" + consecutivoComprobante,
//						validationRules: [
//						{
//							type: "required",
//							min: configuracion_Comprobante_documento.det_Debito_minima,
//							message: "La Debito minima es " + configuracion_Comprobante_documento.det_Debito_minima
//						},
//							{
//								type: "stringLength",
//								max: 50,
//								message: "Cuenta invalido"
//							}]
//					}).appendTo(container);
//				}
//			},
//			//Referencia
//			{
//				caption: "Referencia",
//				dataField: "StrReferencia",
//				width: "9%",
//				allowFiltering: false,
//				allowSorting: false,
//				disabled: !data.habilitar_documento,
//				cellTemplate: function (container, options) {
//					Comprobante_Indice++;
//					$('<div id="txtComprobante_Detalle_Referencia_' + consecutivoComprobante + '"></div>').dxTextBox({
//						value: options.data.StrReferencia,
//						name: "txtComprobante_Detalle_Referencia_" + consecutivoComprobante,
//						disabled: !data.habilitar_documento,
//						inputAttr: {
//							id: "txtComprobante_Detalle_Referencia_cursor_" + consecutivoComprobante,
//							style: "width: 100%; text-align:right;",
//						},

//						tabIndex: Comprobante_Indice,
//						onValueChanged: function (data) {
//							indice = options.row.rowIndex + 1;
//							detalle = options.data;
//							detalle.StrReferencia = data.value;
//							Comprobante_detalle_pendiente_Por_Actualizar(options.row.rowIndex + 1);
//						},
//						//onFocusOut: function (data) {
//						//	if (options.value != data.component._parsedValue) {
//						//		detalle = options.data;
//						//		detalle.StrReferencia = data.component._parsedValue;
//						//		options.value = data.component._parsedValue;
//						//		Comprobante_detalle_pendiente_Por_Actualizar(options.row.rowIndex + 1);
//						//	}
//						//},
//						//onKeyDown: function (data) {
//						//	if (data.event.key == "Enter") {

//						//	}
//						//}


//					}).appendTo(container);
//				},


//			},
//			//Debito
//			{
//				caption: "Débito",
//				dataField: "IntDebito",
//				width: "9%",
//				allowFiltering: false,
//				allowSorting: false,
//				disabled: !data.habilitar_documento,
//				cellTemplate: function (container, options) {
//					Comprobante_Indice++;
//					$('<div id="txtComprobante_Detalle_Debito_' + consecutivoComprobante + '"></div>').dxNumberBox({
//						value: options.data.IntDebito,
//						name: "txtComprobante_Detalle_Debito_" + consecutivoComprobante,
//						disabled: !data.habilitar_documento,
//						inputAttr: {
//							id: "txtComprobante_Detalle_Debito_cursor_" + consecutivoComprobante,
//							style: "width: 100%; text-align:right;",
//						},

//						tabIndex: Comprobante_Indice,
//						format: {
//							type: "fixedPoint",
//							precision: ptro_gen_cantidad_decimales
//						},
//						onValueChanged: function (data) {
//							indice = options.row.rowIndex + 1;
//							detalle = options.data;
//							detalle.IntDebito = data.value;
//							Comprobante_detalle_pendiente_Por_Actualizar(options.row.rowIndex + 1);
//						},
//						onFocusOut: function (data) {
//							if (options.value != data.component._parsedValue) {
//								detalle = options.data;
//								detalle.IntDebito = data.component._parsedValue;
//								options.value = data.component._parsedValue;
//								Comprobante_detalle_pendiente_Por_Actualizar(options.row.rowIndex + 1);
//							}
//						},
//						onKeyDown: function (data) {
//							if (data.event.key == "Enter") {

//							}
//						}


//					}).dxValidator({
//						validationGroup: "ValidarGestionComprobanteDetalle_" + consecutivoComprobante,
//						validationRules: [{
//							type: "numeric",
//							message: "El campo debe ser numerico"
//						}]
//					}).appendTo(container);
//				},


//			},
//			//Credito
//			{
//				caption: "Crédito",
//				dataField: "IntCredito",
//				width: "9%",
//				allowFiltering: false,
//				allowSorting: false,
//				disabled: !data.habilitar_documento,
//				cellTemplate: function (container, options) {
//					Comprobante_Indice++;
//					$('<div id="txtComprobante_Detalle_Credito_' + consecutivoComprobante + '"></div>').dxNumberBox({
//						value: options.data.IntCredito,
//						name: "txtComprobante_Detalle_Credito_" + consecutivoComprobante,
//						disabled: !data.habilitar_documento,
//						inputAttr: {
//							id: "txtComprobante_Detalle_Credito_cursor_" + consecutivoComprobante,
//							style: "width: 100%; text-align:right;",
//						},

//						tabIndex: Comprobante_Indice,
//						format: {
//							type: "fixedPoint",
//							precision: ptro_gen_cantidad_decimales
//						},
//						onValueChanged: function (data) {
//							indice = options.row.rowIndex + 1;
//							detalle = options.data;
//							detalle.IntCredito = data.value;
//							Comprobante_detalle_pendiente_Por_Actualizar(options.row.rowIndex + 1);
//						},
//						onFocusOut: function (data) {
//							if (options.value != data.component._parsedValue) {
//								detalle = options.data;
//								detalle.IntCredito = data.component._parsedValue;
//								options.value = data.component._parsedValue;
//								Comprobante_detalle_pendiente_Por_Actualizar(options.row.rowIndex + 1);
//							}
//						},
//						onKeyDown: function (data) {
//							if (data.event.key == "Enter") {

//								var resultado = irAlSiguienteCampoComprobante("Credito", $("#txtComprobante_Detalle_CuentaContable_cursor_" + (options.row.rowIndex + 1)).val(), (options.row.rowIndex + 1));

//								if (resultado) {

//									if (options.data.IdSeguridad == "" || options.data.IdSeguridad == undefined) {
//										detalle = options.data;
//										detalle.IntCredito = data.component._parsedValue;
//										GuardarComprobanteDetalle(detalle);


//										setTimeout(function () {
//											$("#txtComprobante_Detalle_CuentaContable_cursor_" + (options.row.rowIndex + 2)).focus();
//										}
//										, 200);

//									} else {
//										var datos = $("#txtComprobante_Detalle_Boton_" + (options.row.rowIndex + 1));
//										if (datos[0].accessKey == "si") {
//											detalle = options.data;
//											detalle.IntCredito = data.component._parsedValue;
//											ActualizarComprobanteDetalle(detalle, (options.row.rowIndex + 1));
//											setTimeout(function () {
//												$("#txtComprobante_Detalle_CuentaContable_cursor_" + (options.row.rowIndex + 2)).focus();
//											}
//										, 200);
//										}
//										else {
//											setTimeout(function () {
//												$("#txtComprobante_Detalle_CuentaContable_cursor_" + (options.row.rowIndex + 2)).focus();
//											}
//										, 200);
//										}
//									}


//								}
//							}
//						}


//					}).dxValidator({
//						validationGroup: "ValidarGestionComprobanteDetalle_" + consecutivoComprobante,
//						validationRules: [{
//							type: "numeric",
//							message: "El campo debe ser numerico"
//						}]
//					}).appendTo(container);
//				},


//			},
//			//Base
//			{
//				caption: "Base",
//				dataField: "IntBase",
//				width: "9%",
//				allowFiltering: false,
//				allowSorting: false,
//				disabled: !data.habilitar_documento,
//				cellTemplate: function (container, options) {
//					Comprobante_Indice++;
//					$('<div id="txtComprobante_Detalle_Base_' + consecutivoComprobante + '"></div>').dxNumberBox({
//						value: options.data.IntBase,
//						name: "txtComprobante_Detalle_Base_" + consecutivoComprobante,
//						disabled: !data.habilitar_documento,
//						inputAttr: {
//							id: "txtComprobante_Detalle_Base_cursor_" + consecutivoComprobante,
//							style: "width: 100%; text-align:right;",
//						},

//						tabIndex: Comprobante_Indice,
//						format: {
//							type: "fixedPoint",
//							precision: ptro_gen_cantidad_decimales
//						},
//						onValueChanged: function (data) {
//							indice = options.row.rowIndex + 1;
//							detalle = options.data;
//							detalle.IntBase = data.value;
//							Comprobante_detalle_pendiente_Por_Actualizar(options.row.rowIndex + 1);
//						},
//						//onFocusOut: function (data) {
//						//	if (options.value != data.component._parsedValue) {
//						//		detalle = options.data;
//						//		detalle.IntBase = data.component._parsedValue;
//						//		options.value = data.component._parsedValue;
//						//		Comprobante_detalle_pendiente_Por_Actualizar(options.row.rowIndex + 1);
//						//	}
//						//},
//						onKeyDown: function (data) {
//							if (data.event.key == "Enter") {
//								if (options.data.IdSeguridad == "" || options.data.IdSeguridad == undefined) {
//									detalle = options.data;
//									detalle.IntBase = data.component._parsedValue;
//									GuardarComprobanteDetalle(detalle);
//									//$("#txtComprobante_Detalle_Boton_" + (options.row.rowIndex + 1)).hide();

//								} else {
//									var datos = $("#txtComprobante_Detalle_Boton_" + (options.row.rowIndex + 1));
//									if (datos[0].accessKey == "si") {
//										detalle = options.data;
//										detalle.IntBase = data.component._parsedValue;
//										ActualizarComprobanteDetalle(detalle, (options.row.rowIndex + 1));
//									}
//								}



//							}
//						}


//					}).dxValidator({
//						validationGroup: ValidarGestionComprobanteDetalle,
//						validationRules: [{
//							type: "numeric",
//							message: "El campo debe ser numerico"
//						}]
//					}).appendTo(container);
//				},


//			},
//			//Botón Eliminar
//			{
//				caption: "",
//				width: "auto",
//				cellTemplate: function (container, options) {
//					Eliminar = (options.data.IdSeguridad != undefined && options.data.IdSeguridad != "" && data.habilitar_documento) ? "visibility" : "hidden";
//					$("<div>")
//					.append(
//							$('<a style="display: inline-block; visibility:' + Eliminar + '; margin-top:10px;" title="Eliminar Cuenta" class="dx-link dx-link-delete dx-icon-trash"></a>;').dxButton({
//								onClick: function () {
//									var cuenta = (configuracion_comprobante_Comprobante.modo_contable_usuario == "0") ? options.data.StrCuentaPCGA : options.data.StrCuentaNIIF;

//									LoadSwalConfirm('error', 'Proceso', '¿Desea eliminar el registro ' + cuenta + '?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', EliminarConDetalle, options.data.IdSeguridad);
//									//LoadSwalConfirm('error', 'Proceso', '¿Desea eliminar el registro ?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', EliminarConDetalle, options.data.IdSeguridad);
//								}
//							}).removeClass("dx-button dx-button-normal dx-widget")
//					)
//						.append($(""))
//						.appendTo(container);
//				}
//			},
//			//Botón
//			{
//				width: "5%",
//				disabled: !data.habilitar_documento,
//				cellTemplate: function (container, options) {
//					//Comprobante_Indice++;
//					$("<div id='txtComprobante_Detalle_Boton_" + consecutivoComprobante + "' style='display:none;'></div>").dxButton({
//						icon: "check",
//						type: "success",
//						name: "txtComprobante_Detalle_Boton" + consecutivoComprobante,
//						id: "txtComprobante_Detalle_Boton" + consecutivoComprobante,
//						disabled: !data.habilitar_documento,
//						validationGroup: "ValidarGestionComprobanteDetalle_" + consecutivoComprobante,
//						inputAttr: {
//							id: "txtComprobante_Detalle_Boton" + consecutivoComprobante,
//							style: "width: 100%; text-align:center;",
//						},
//						accessKey: "No",
//						onClick: function (e) {
//							var result = e.validationGroup.validate();
//							if (result.isValid) {
//								if (options.data.IdSeguridad == "" || options.data.IdSeguridad == undefined) {
//									GuardarComprobanteDetalle(detalle);
//									//$("#txtComprobante_Detalle_Boton_" + (options.row.rowIndex + 1)).hide();
//								} else {
//									ActualizarComprobanteDetalle(options.data, (options.row.rowIndex + 1));
//								}
//							} else {
//								DevExpress.ui.notify("Debe validar los campos que estan en color rojo para poder guardar", 'error', 3000);
//							}

//						},
//						onContentReady: function (e) {

//							setTimeout(function () {
//								$("#txtComprobante_Detalle_Boton_" + (options.row.rowIndex + 1)).hide();
//							}
//							, 200);

//						}
//					}).appendTo(container);
//				}
//			}
//			]
//			//Totales	

//			//, summary: {
//			//	totalItems: [
//			//	{
//			//		column: "IntDebito",
//			//		summaryType: "sum",
//			//		displayFormat: "{0}",
//			//		customizeText: function (data) {
//			//			return FormatoHgi.monto(data.value, ptro_gen_valor_decimales);
//			//		}
//			//	},
//			//	{
//			//		column: "IntCredito",
//			//		summaryType: "sum",
//			//		displayFormat: "{0}",
//			//		customizeText: function (data) {
//			//			return FormatoHgi.monto(data.value, ptro_gen_valor_decimales);
//			//		}
//			//	}
//			//	]
//			//}
//		});

//		//Crear Nueva linea en blanco
//		CrearNuevoConDetalle(detalle_comprobante_encabezado_en_blanco.detalles);
//	}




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



//	//Guarda Encabezado del documento
//	GuardarEncabezadoComprobante = function () {


//		if (Comprobante_maneja_consecutivo == false) {
//			txt_hgi_Comprobante = $("#txtComprobanteGestion").val();
//		}

//		var ObjDocumento = ({
//			IdSeguridad: txt_hgi_Comprobante_idSeguridad,
//			IntDocumento: txt_hgi_Comprobante,
//			StrComprobante: txt_hgi_Comprobante_Gestion_Comprobante,
//			DatFecha: txt_hgi_Comprobante_fecha
//		});

//		if (txt_hgi_Comprobante_idSeguridad == "" || txt_hgi_Comprobante_idSeguridad == undefined) {
//			SrvComprobantes.Guardar(ObjDocumento).then(function (data) {
//				DevExpress.ui.notify("Documento guardado con exito", 'success', 3000);
//				$("#txtComprobanteGestion").val(data.IntDocumento);
//				txt_hgi_Comprobante = data.IntDocumento;
//				txt_hgi_Comprobante_idSeguridad = data.IdSeguridad;
//				ConsultarComprobantesDetalle(data);
//				LlenarEncabezado_Comprobante(data);

//				setTimeout(function () {
//					$('input[accesskey="codigo_Cuenta"]:last').focus();
//				}
//					, 500);


//				//Actualiza el grid de lista de documentos
//				AlmacenComprobantesGestionEncabezadoGeneral.push([{
//					type: "insert",
//					data: data
//				}]);

//				$("#ListagridComprobantes").dxDataGrid("instance").refresh();

//			});
//		} else {
//			if (txt_hgi_Comprobante == "" || txt_hgi_Comprobante == undefined) {
//				DevExpress.ui.notify("Documento invalido", 'error', 6000);
//			} else {
//				SrvComprobantes.Editar(ObjDocumento).then(function (data) {
//					DevExpress.ui.notify("Documento actualizado con exito", 'success', 3000);
//					$("#txtComprobanteGestion").val(data.IntDocumento);
//					txt_hgi_Comprobante_idSeguridad = data.IdSeguridad;
//					ConsultarComprobantesDetalle(data);
//					LlenarEncabezado_Comprobante(data);



//					setTimeout(function () {
//						$('input[accesskey="codigo_Cuenta"]:last').focus();
//					}
//					, 500);

//					//Actualiza el grid de lista de documentos
//					AlmacenComprobantesGestionEncabezadoGeneral.push([{
//						type: "update",
//						key: txt_hgi_Comprobante_idSeguridad,
//						data: data
//					}]);

//					$("#ListagridComprobantes").dxDataGrid("instance").refresh();

//				});
//			}
//		}
//	}


//	//Guardar Detalle del documento
//	$scope.GuardarDetalleComprobanteCtrl = function (detalle, index) {




//		if (detalle.IntCredito > 0 && detalle.IntDebito > 0) {
//			DevExpress.ui.notify("Débito y crédito contienen valores", 'error', 3000);
//			return false;
//		}


//		if (detalle.IdSeguridad == undefined || detalle.IdSeguridad == "") {
//			//validación para que no guarde dos veces el mismo detalle
//			if (guardando_condetalle_en_proceso) {
//				DevExpress.ui.notify("El proceso anterior, aun no ha ternimado", 'error', 3000);
//				return false;
//			} else {
//				guardando_condetalle_en_proceso = true;
//			}
//			SrvComprobantes.GuardarDetalle(detalle).then(function (data) {
//				$("#txtComprobante_Detalle_Boton_" + index).hide();
//				consecutivoComprobante = 0;
//				ConsultarComprobantesDetalle(data);
//				LlenarEncabezado_Comprobante(data);
//				txt_hgi_Comprobante_idSeguridad = data.IdSeguridad;

//				setTimeout(function () {
//					$('input[accesskey="codigo_Cuenta"]:last').focus();
//					guardando_condetalle_en_proceso = false;
//				}
//					, 500);


//				//Actualiza el grid de lista de documentos
//				AlmacenComprobantesGestionEncabezadoGeneral.push([{
//					type: "update",
//					key: txt_hgi_Comprobante_idSeguridad,
//					data: data
//				}]);

//				$("#ListagridComprobantes").dxDataGrid("instance").refresh();


//			}, function (response) {
//				guardando_condetalle_en_proceso = false;
//			});
//		} else {
//			SrvComprobantes.EditarDetalle(detalle).then(function (data) {
//				$("#txtComprobante_Detalle_Boton_" + index).hide();
//				var lista_detalles_actualizados = data.detalles;
//				consecutivoComprobante = 0;
//				LlenarEncabezado_Comprobante(data)
//				Comprobante_detalle_modificado = true;
//				Comprobante_detalle_pendiente = data.detalles;
//				ActualizarGrid_DocumentoContable(index);
//				txt_hgi_Comprobante_idSeguridad = data.IdSeguridad;

//				setTimeout(function () {
//					$('#gridComprobantes').focus();
//				}
//					, 1000);

//				//Actualiza el grid de lista de documentos
//				AlmacenComprobantesGestionEncabezadoGeneral.push([{
//					type: "update",
//					key: txt_hgi_Comprobante_idSeguridad,
//					data: data
//				}]);

//				$("#ListagridComprobantes").dxDataGrid("instance").refresh();

//			});
//		}

//	}



//	//Eliminar Detalle Documento Contable
//	function EliminarConDetalle(IdSeguridad) {
//		SrvComprobantes.EliminarDetalle(IdSeguridad).then(function (data) {
//			LlenarEncabezado_Comprobante(data);
//			ConsultarComprobantesDetalle(data);

//			//Actualiza el grid de lista de documentos
//			AlmacenComprobantesGestionEncabezadoGeneral.push([{
//				type: "update",
//				key: data.IdSeguridad,
//				data: data
//			}]);

//			$("#ListagridComprobantes").dxDataGrid("instance").refresh();
//		});
//	}



//	//Actualizar Grid
//	function ActualizarGrid_DocumentoContable(index) {
//		var fLen = Comprobante_detalle_pendiente.length;
//		for (i = 0; i < fLen; i++) {
//			if (Comprobante_detalle_pendiente[i].IdSeguridad == detalle.IdSeguridad) {


//				ConDetalle_actualizado(index);
//				break;
//			}
//		}
//	}





//	//LLenar Encabezado Comprobante
//	function LlenarEncabezado_Comprobante(data) {

//		$("#BtnImprimirComprobante").dxButton({ visible: data.Permiso.Imprimir });

//		$("#BtnEliminarComprobante").dxButton({ visible: data.Permiso.Eliminar });

//		txt_hgi_Comprobante_idSeguridad = data.IdSeguridad;
//		txt_hgi_Comprobante_fecha = data.DatFecha;
//		txt_hgi_Comprobante = data.IntDocumento;

//		$("#txtComprobanteDescripcionCredito").dxNumberBox({
//			readOnly: true,
//			format: {
//				type: "fixedPoint",
//				precision: ptro_gen_valor_decimales_d
//			},
//			value: data.credito
//		});
//		$("#txtComprobanteDescripcionDebito").dxNumberBox({
//			readOnly: true,
//			format: {
//				type: "fixedPoint",
//				precision: ptro_gen_valor_decimales_d
//			},
//			value: data.debito
//		});
//		$("#txtComprobanteDescripcionDiferencia").dxNumberBox({
//			readOnly: true,
//			format: {
//				type: "fixedPoint",
//				precision: ptro_gen_valor_decimales_d
//			},
//			inputAttr: {
//				style: "background-color: white; color:black; text-align:right;"
//			},
//			value: data.diferencia
//		});


//		if (data.diferencia != 0) {
//			$("#txtComprobanteDescripcionDiferencia").dxNumberBox({
//				readOnly: true,
//				inputAttr: {
//					style: "background-color: red; color:white; text-align:right;"
//				}
//			});
//		}


//		$("#Fecha_Comprobante_Gestion_Comprobante").dxDateBox({
//			type: "date",
//			displayFormat: "yyyy-MM-dd",
//			value: data.DatFecha
//			, disabled: !data.habilitar_documento
//		});
//	}



//	$scope.AsignarUltimoComprobante = function () {
//		$("#txtComprobanteGestion").val(configuracion_comprobante_Comprobante.ultimo_consecutivo);
//		$("#txtComprobanteGestion").focus();
//	}
//	//Tecla Enter Comprobante
//	$scope.TeclaEnterComprobanteComprobantesCtrl = function (codigo_comprobante) {
//		//Validamos que el comprobante no este vacio para ir a buscar la configuración
//		if (codigo_comprobante != undefined && codigo_comprobante != "") {

//			LimpiarComprobante();

//			$('#txtComprobanteGestion').val("");
//			txt_hgi_Comprobante = "";
//			SrvComprobantes.ConsultarConfiguracion(codigo_comprobante).then(function (datos) {

//				$("#lbl_Comprobante_ultimo_Comprobante").text(datos.ultimo_consecutivo);
//				configuracion_comprobante_Comprobante.ultimo_consecutivo = datos.ultimo_consecutivo;
//				//Se valida si manesa control de consecutivo
//				Comprobante_maneja_consecutivo = datos.maneja_consecutivo;



//				configuracion_comprobante_Comprobante = datos;

//				ConsultarComprobantesDetalle(detalle_en_blanco);

//				if (EditandoDocumentoContable) {
//					try {
//						txt_hgi_Comprobante = $('#txtComprobanteGestion').val();
//						ConsultarComprobante(txt_hgi_Comprobante);
//						EditandoDocumentoContable = false;
//					} catch (e) {
//						EditandoDocumentoContable = false;
//					}
//				}


//				////Edición del formulario desde la lista de documentos
//				//if (documento != "" && documento != undefined) {
//				//	txt_hgi_Comprobante_idSeguridad = documento.IdSeguridad;
//				//	txt_hgi_Comprobante = documento.IntDocumento;


//				//	$("#txtComprobanteGestion").val(documento.IntDocumento);
//				//	try {
//				//		ConsultarComprobantesDetalle(documento);
//				//	} catch (e) { }
//				//	try {
//				//		LlenarEncabezado_Comprobante(documento);
//				//	} catch (e) { }

//				//	setTimeout(function () {
//				//		//Si aun no cargo el tercero, entonces la ejecucón no fue secuencial
//				//		if ($("#txt_filtro_Documento_Tercero").val() == "" || $("#txt_filtro_Documento_Tercero").val() == undefined) {
//				//			//Creamos recursividad para que carge nuevamente los datos del documento.
//				//			$scope.TeclaEnterDocumentoComprobanteesCtrl(codigo_comprobante, documento);
//				//		}
//				//	}, 200);


//				//}

//			});



//			setTimeout(function () { $('#txtComprobanteGestion').focus(); }, 1000);
//		}


//	}

//});




//app.controller('F4PlanContableController', function F4PlanContableController($scope, $rootScope, $location, SrvPlanContable) {


//	//$rootScope.ConsultarCuentas = function () {
//	SrvPlanContable.ObtenerCuentasDetalle().then(function (data) {
//		Datos_F4_PlanContable = data.Datos;
//		$("#gridF4PlanContable").dxDataGrid({
//			dataSource: data.Datos,
//			rowAlternationEnabled: true,
//			showRowLines: true,
//			showColumnLines: true,
//			showBorders: true,
//			focusedRowEnabled: true,
//			keyExpr: "IdCuenta",
//			filterRow: {
//				visible: true,
//				applyFilter: "auto"
//			},
//			headerFilter: {
//				visible: true
//			},
//			paging: {
//				pageSize: 12
//			},
//			onContentReady: function (e) {
//				//Se coloca el foco en el filtro ya que se pierde cuando se hace una busqueda
//				if (foco_campo_actual_ == 'descripcion') {
//					$('#txtFiltroDescripcion_').focus();
//				} else {
//					$('#txtFiltroCodigo_').focus();
//				}
//			},
//			onKeyDown: function (data) {
//				if (data.event.originalEvent.key == 'Enter') {
//					Obtener_F4_PlanContable(CodigoCuentaGlobal);
//					cerrarModal('modal_F4_PlanContable');
//					//Se debe buscar el foco del siguiente campo
//					if (configuracion_comprobante_Comprobante.modo_contable_empresa == "2") { //Mixto						
//						setTimeout(function () { $('#txtComprobante_Detalle_CuentaEQ_cursor_' + Comprobante_idControlidCuenta).focus() }, 200);
//					} else {
//						setTimeout(function () { $('#txtComprobante_Detalle_cursor_' + Comprobante_idControlidCuenta).focus() }, 200);
//					}
//				}
//			}
//			, onFocusedRowChanged: function (e) {
//				try {
//					CodigoCuentaGlobal = e.row.key;
//				} catch (e) {
//					$("#gridF4PlanContable").dxDataGrid("instance").refresh();
//				}
//			},
//			onRowDblClick: function (e) {
//				Obtener_F4_PlanContable(e.key);
//				cerrarModal('modal_F4_PlanContable');
//				//Se debe buscar el foco del siguiente campo
//				if (configuracion_comprobante_Comprobante.modo_contable_empresa == "2") { //Mixto						
//					setTimeout(function () { $('#txtComprobante_Detalle_CuentaEQ_cursor_' + Comprobante_idControlidCuenta).focus() }, 200);
//				} else {
//					setTimeout(function () { $('#txtComprobante_Detalle_cursor_' + Comprobante_idControlidCuenta).focus() }, 200);
//				}
//			},
//			columns: [
//			{
//				caption: "Codigo",
//				dataField: "IdCuenta"
//			}, {
//				caption: "Descripcion",
//				dataField: "Descripcion"
//			}
//			//, {
//			//	caption: "Precio",
//			//	dataField: "Precio"
//			//}
//			]
//		});

//		$("#txtComprobanteDescripcionCuenta").dxSelectBox({
//			dataSource: new DevExpress.data.ArrayStore({
//				data: Datos_F4_PlanContable,
//				key: "IdCuenta"
//			}),
//			displayExpr: "Descripcion",
//			valueExpr: "IdCuenta",
//			value: 0,
//			readOnly: true,
//			placeholder: ""
//		});

//	});
//	//}


//	////Se debe Validar si se va a colocar dentro del tecla enter del tercero
//	//$rootScope.ConsultarCuentas();


//	//Proceso que gestiona el comprobante seleccionado
//	Obtener_F4_PlanContable = function (Codigo) {
//		return SeleccionarComprobanteContable(Codigo);
//	};

//	function SeleccionarComprobanteContable(Codigo) {
//		fLen = Datos_F4_PlanContable.length;
//		var CuentaExiste = false;
//		for (i = 0; i < fLen; i++) {
//			if (Datos_F4_PlanContable[i].IdCuenta == Codigo) {

//				if (Datos_F4_PlanContable[i].CuentaMovimiento) {
//					$("#txtComprobante_Detalle_CuentaContable_" + Comprobante_idControlidCuenta).dxTextBox({ value: Datos_F4_PlanContable[i].IdCuenta });
//					//$('#txtComprobante_Detalle_CuentaContable_cursor_' + Comprobante_idControlidCuenta).val(Datos_F4_PlanContable[i].IdCuenta);
//					//Cuenta Equivalente
//					if (configuracion_comprobante_Comprobante.modo_contable_empresa == "2") {
//						if ($('#txtComprobante_Detalle_CuentaEQ_cursor_' + Comprobante_idControlidCuenta).val() == "" || $('#txtComprobante_Detalle_CuentaEQ_cursor_' + Comprobante_idControlidCuenta).val() == undefined) {
//							$('#txtComprobante_Detalle_CuentaEQ_' + Comprobante_idControlidCuenta).dxTextBox({ value: Datos_F4_PlanContable[i].CuentaEQ });
//						}
//					}

//					//Activar Campos
//					//Tercero
//					if (Datos_F4_PlanContable[i].Tercero == 0) {
//						$('#txtComprobante_Detalle_Tercero_' + Comprobante_idControlidCuenta).dxTextBox({ value: "0" });
//						$("#txtComprobanteDescripcionTercero").dxSelectBox({ value: 0 });
//						$('#txtComprobante_Detalle_Tercero_' + Comprobante_idControlidCuenta).dxTextBox({ disabled: true });
//					} else {
//						$('#txtComprobante_Detalle_Tercero_' + Comprobante_idControlidCuenta).dxTextBox({ disabled: false });
//					}

//					//Documento Referencia
//					if (Datos_F4_PlanContable[i].Referencia == 0) {
//						$('#txtComprobante_Detalle_Referencia_' + Comprobante_idControlidCuenta).dxTextBox({ value: "0" });
//						$('#txtComprobante_Detalle_Referencia_' + Comprobante_idControlidCuenta).dxTextBox({ disabled: true });
//					} else {
//						$('#txtComprobante_Detalle_Referencia_' + Comprobante_idControlidCuenta).dxTextBox({ disabled: false });
//					}

//					//Documento Base
//					if (Datos_F4_PlanContable[i].Base == 0) {
//						$('#txtComprobante_Detalle_Base_' + Comprobante_idControlidCuenta).dxNumberBox({ value: 0 });
//						$('#txtComprobante_Detalle_Base_' + Comprobante_idControlidCuenta).dxNumberBox({ disabled: true });
//					} else {
//						$('#txtComprobante_Detalle_Base_' + Comprobante_idControlidCuenta).dxNumberBox({ disabled: false });
//					}



//					//Comprobante_detalle_activo.StrCuenta = Codigo;

//					CuentaExiste = true;

//					//Asignar codigo a la lista inferior de cuenta
//					$("#txtComprobanteDescripcionCuenta").dxSelectBox({ value: Codigo });
//				} else {
//					DevExpress.ui.notify("Cuenta no existe o no es de nivel de detalle", 'error', 3000);
//				}
//				break;
//			}

//		}

//		if (CuentaExiste == false) {

//			$("#txtComprobanteDescripcionCuenta").dxSelectBox({ value: "" });

//			$('#txtComprobante_Detalle_CuentaContable_cursor_' + Comprobante_idControlidCuenta).focus();
//			DevExpress.ui.notify("Cuenta no existe o no es de nivel de detalle", 'error', 3000);
//			return false;
//		}
//		return true;
//	}






//});



//function AbrirModalComprobanteDetallePlanContable(control, tipo) {
//	//Asignamos el nombre del control que esta solicitando la busqueda del Cuenta
//	Comprobante_idControlidCuenta = control;

//	if (event.keyCode == "115" || tipo == "Boton") {


//		//Obtener_F4_PlanContable(0);
//		abrirModal("modal_F4_PlanContable");
//		//Envio el foco al filtro de busqueda
//		$('#txtFiltroCodigo_F4PlanContable').val("");
//		var txtconId = $('#txtFiltroCodigo_F4PlanContable');
//		if (txtconId.length == 0) {
//			$('#gridF4PlanContable :input:first').attr('id', 'txtFiltroCodigo_F4PlanContable');
//		}

//		////*********Se agrega procedimiento para crear funciones de teclas en el grid
//		$('#gridF4PlanContable :input:eq(1)').focus();
//		$('#gridF4PlanContable :input:first').attr('id', 'txtFiltroCodigo_');
//		$('#gridF4PlanContable :input:first').attr('tabindex', '1000000');
//		$('#gridF4PlanContable :input:eq(1)').attr('tabindex', '1000001');
//		$('#gridF4PlanContable :input:eq(1)').attr('id', 'txtFiltroDescripcion_');
//		$('#txtFiltroCodigo_').attr('title', 'Para buscar por la descripción presione la tecla enter o la tecla Tab');
//		$('#txtFiltroCodigo_').keydown(function (event) {
//			if (event.keyCode == 39) {
//				$('#txtFiltroDescripcion_').focus();
//			}
//			if (event.keyCode == 40) {
//				$('#gridF4PlanContable').dxDataGrid({ focusedRowIndex: 0 });
//				$('#gridF4PlanContable tr:eq(2)').focus();
//			}
//		});
//		$('#txtFiltroDescripcion_').keydown(function (event) {
//			if (event.keyCode == 37) {
//				$('#txtFiltroCodigo_').focus();
//			} if (event.keyCode == 40) {
//				$('#gridF4PlanContable').dxDataGrid({ focusedRowIndex: 0 });
//				$('#gridF4PlanContable tr:eq(2)').focus();
//			}
//		});
//		$('#txtFiltroCodigo_').focus(function () {
//			$('#gridF4PlanContable').dxDataGrid({ focusedRowIndex: -1 });
//			foco_campo_actual_ = 'codigo';
//		});
//		$('#txtFiltroDescripcion_').focus(function () {
//			$('#gridF4PlanContable').dxDataGrid({ focusedRowIndex: -1 });
//			foco_campo_actual_ = 'descripcion';
//		});

//		$('#gridF4PlanContable').dxDataGrid("instance").clearFilter();


//	}
//}

////************Validaciones
////Tecla Enter Cuenta principal
//function ValidarComprobanteCodigoCuenta(indice) {
//	documento_idControlProducto = indice;
//	var Cuenta = $('#txtComprobante_Detalle_CuentaContable_cursor_' + indice).val();
//	$("#txtComprobanteDescripcionCuenta").dxSelectBox({ value: "" });
//	if (Cuenta != undefined && Cuenta != "") {
//		Obtener_F4_PlanContable(Cuenta);
//	}
//}

////Tecla Enter Tercero
//function ValidarComprobanteTercero(indice) {
//	documento_idControlComprobanteDetalle = indice;
//	var Tercero = $('#txtComprobante_Detalle_Tercero_cursor_' + indice).val();
//	$("#txtComprobanteDescripcionTercero").dxSelectBox({ value: "" });
//	if (Tercero != undefined && Tercero != "") {
//		Obtener_F4_ComprobantesTercero(Tercero);
//	}
//}

//app.controller('F4ComprobanteTerceroController', function F4ComprobanteTerceroController($scope, $rootScope, $location, SrvTerceros) {


//	//$rootScope.ConsultarCuentas = function () {
//	imagen_de_carga = false;
//	SrvTerceros.ObtenerSinPermiso().then(function (data) {
//		imagen_de_carga = true;
//		Datos_F4_ComprobantesTercero = data;
//		$("#gridF4ComprobanteTercero").dxDataGrid({
//			dataSource: data,
//			rowAlternationEnabled: true,
//			showRowLines: true,
//			showColumnLines: true,
//			showBorders: true,
//			focusedRowEnabled: true,
//			keyExpr: "Codigo",
//			filterRow: {
//				visible: true,
//				applyFilter: "auto"
//			},
//			headerFilter: {
//				visible: true
//			},
//			paging: {
//				pageSize: 12
//			},
//			onContentReady: function (e) {
//				//Se coloca el foco en el filtro ya que se pierde cuando se hace una busqueda
//				if (foco_campo_actual_ == 'descripcion') {
//					$('#txtFiltroDescripcion_Tercero').focus();
//				} else {
//					$('#txtFiltroCodigo_Tercero').focus();
//				}
//			},
//			onKeyDown: function (data) {
//				if (data.event.originalEvent.key == 'Enter') {
//					Obtener_F4_ComprobantesTercero(CodigoCuentaGlobal);
//					cerrarModal('modal_F4_ComprobanteTercero');

//					if (configuracion_comprobante_Comprobante.Referencia == 1) {
//						setTimeout(function () { $('#txtComprobante_Detalle_Referencia_cursor_' + Comprobante_idControlidCuenta).focus() }, 200);
//					} else {
//						setTimeout(function () { $('#txtComprobante_Detalle_Debito_cursor_' + Comprobante_idControlidCuenta).focus(); }, 200);
//					}
//				}
//			}
//			, onFocusedRowChanged: function (e) {
//				try {
//					CodigoCuentaGlobal = e.row.key;
//				} catch (e) {
//					$("#gridF4ComprobanteTercero").dxDataGrid("instance").refresh();
//				}
//			},
//			onRowDblClick: function (e) {
//				Obtener_F4_ComprobantesTercero(e.key);
//				cerrarModal('modal_F4_ComprobanteTercero');
//				if (configuracion_comprobante_Comprobante.Referencia == 1) {
//					setTimeout(function () { $('#txtComprobante_Detalle_Referencia_cursor_' + Comprobante_idControlidCuenta).focus() }, 200);
//				} else {
//					setTimeout(function () { $('#txtComprobante_Detalle_Debito_cursor_' + Comprobante_idControlidCuenta).focus(); }, 200);
//				}
//			},
//			columns: [
//			{
//				caption: "Codigo",
//				dataField: "Codigo"
//			}, {
//				caption: "Descripcion",
//				dataField: "Descripcion"
//			}

//			]
//		});


//		$("#txtComprobanteDescripcionTercero").dxSelectBox({
//			dataSource: new DevExpress.data.ArrayStore({
//				data: Datos_F4_ComprobantesTercero,
//				key: "Codigo"
//			}),
//			displayExpr: "Descripcion",
//			valueExpr: "Codigo",
//			value: 0,
//			readOnly: true,
//			placeholder: ""
//		});

//	});


//	//Tercero

//	//Proceso que gestiona el comprobante seleccionado
//	Obtener_F4_ComprobantesTercero = function (Codigo) {
//		return SeleccionarComprobantesTercero(Codigo);
//	};

//	function SeleccionarComprobantesTercero(Codigo) {
//		fLen = Datos_F4_ComprobantesTercero.length;
//		var CuentaExiste = false;
//		for (i = 0; i < fLen; i++) {
//			if (Datos_F4_ComprobantesTercero[i].Codigo == Codigo) {
//				$("#txtComprobante_Detalle_Tercero_" + Comprobante_idControlidCuenta).dxTextBox({ value: Datos_F4_ComprobantesTercero[i].Codigo });
//				//Comprobante_detalle_activo.StrTercero = Codigo;

//				CuentaExiste = true;

//				//Asignar codigo a la lista inferior de Tercero
//				$("#txtComprobanteDescripcionTercero").dxSelectBox({ value: Codigo });

//				break;
//			}
//		}

//		if (CuentaExiste == false) {

//			$("#txtComprobanteDescripcionTercero").dxSelectBox({ value: "" });

//			$('#txtComprobante_Detalle_Tercero_cursor_' + Comprobante_idControlidCuenta).focus();
//			DevExpress.ui.notify("Tercero No Existe", 'error', 3000);
//			return false;
//		}
//		return true;
//	}


//});

//function AbrirModalComprobanteDetalleTerceros(control, tipo) {
//	//Asignamos el nombre del control que esta solicitando la busqueda del Tercero
//	documento_idControlTercero = control;

//	if (event.keyCode == "115" || tipo == "Boton") {


//		//Obtener_F4_ComprobanteTercero(0);
//		abrirModal("modal_F4_ComprobanteTercero");
//		//Envio el foco al filtro de busqueda
//		$('#txtFiltroCodigo_F4ComprobanteTercero').val("");
//		var txtconId = $('#txtFiltroCodigo_F4ComprobanteTercero');
//		if (txtconId.length == 0) {
//			$('#gridF4ComprobanteTercero :input:first').attr('id', 'txtFiltroCodigo_F4ComprobanteTercero');
//		}

//		////*********Se agrega procedimiento para crear funciones de teclas en el grid
//		$('#gridF4ComprobanteTercero :input:eq(1)').focus();
//		$('#gridF4ComprobanteTercero :input:first').attr('id', 'txtFiltroCodigo_Tercero');
//		$('#gridF4ComprobanteTercero :input:first').attr('tabindex', '1100000');
//		$('#gridF4ComprobanteTercero :input:eq(1)').attr('tabindex', '1100001');
//		$('#gridF4ComprobanteTercero :input:eq(1)').attr('id', 'txtFiltroDescripcion_Tercero');
//		$('#txtFiltroCodigo_Tercero').attr('title', 'Para buscar por la descripción presione la tecla enter o la tecla Tab');
//		$('#txtFiltroCodigo_Tercero').keydown(function (event) {
//			if (event.keyCode == 39) {
//				$('#txtFiltroDescripcion_Tercero').focus();
//			}
//			if (event.keyCode == 40) {
//				$('#gridF4ComprobanteTercero').dxDataGrid({ focusedRowIndex: 0 });
//				$('#gridF4ComprobanteTercero tr:eq(2)').focus();
//			}
//		});
//		$('#txtFiltroDescripcion_Tercero').keydown(function (event) {
//			if (event.keyCode == 37) {
//				$('#txtFiltroCodigo_Tercero').focus();
//			} if (event.keyCode == 40) {
//				$('#gridF4ComprobanteTercero').dxDataGrid({ focusedRowIndex: 0 });
//				$('#gridF4ComprobanteTercero tr:eq(2)').focus();
//			}
//		});
//		$('#txtFiltroCodigo_Tercero').focus(function () {
//			$('#gridF4ComprobanteTercero').dxDataGrid({ focusedRowIndex: -1 });
//			foco_campo_actual_ = 'codigo';
//		});
//		$('#txtFiltroDescripcion_Tercero').focus(function () {
//			$('#gridF4ComprobanteTercero').dxDataGrid({ focusedRowIndex: -1 });
//			foco_campo_actual_ = 'descripcion';
//		});

//		$('#gridF4ComprobanteTercero').dxDataGrid("instance").clearFilter();


//	}
//}

////Gestionar consulta y edición
function ComprobantesMaestroIrAConsulta() {
	$("#ListagridComprobantes").dxDataGrid("instance").refresh();
	$("#PnlMaestroGridComprobantes").show();
	$("#PnlMaestroGestionComprobantes").hide();
}

function ComprobantesMaestroIrAGestion() {
	$("#PnlMaestroGridComprobantes").hide();
	$("#PnlMaestroGestionComprobantes").show();
	$("#TxtComprobante_Codigo_Cursor").focus();
}

////Tecla Enter Comprobante
function TeclaEnterComprobanteTransacciones() {
	angular.element('#ComprobantesGestionController').scope().TeclaEnterComprobanteTransaccionesCtrl(txt_hgi_Comprobante_Transaccion);
}

////Carga nuevo Producto
//function CrearNuevoConDetalle(data) {
//	consecutivoComprobante = 0;
//	if (data != "") {
//		data.forEach(function (d) {
//			Documentos = d;
//			AlmacenComprobantesGestionEncabezado.push([{ type: "insert", data: Documentos }]);
//		});
//	}
//}

////GuardarComprobanteDetalle
//function GuardarComprobanteDetalle(detalle) {


//	detalle = {
//		"StrComprobante": txt_hgi_Comprobante_Gestion_Comprobante,
//		"IntDocumento": txt_hgi_Comprobante,
//		"StrCuentaPCGA": detalle.StrCuentaPCGA,
//		"StrCuentaNIIF": detalle.StrCuentaNIIF,
//		"StrDetalle": detalle.StrDetalle,
//		"StrTercero": detalle.StrTercero,
//		"StrReferencia": (detalle.StrReferencia == undefined) ? "0" : detalle.StrReferencia,
//		"IntDebito": detalle.IntDebito,
//		"IntCredito": detalle.IntCredito,
//		"IntBase": detalle.IntBase,
//	}
//	angular.element('#ComprobantesGestionController').scope().GuardarDetalleComprobanteCtrl(detalle);

//}

////Actualizar Detalle fuera del controlador
//function ActualizarComprobanteDetalle(detalle, index) {

//	if (detalle.IdSeguridad != "" && detalle.IdSeguridad != undefined) {

//		if (detalle.IdSeguridad == "null") {
//			DevExpress.ui.notify("El detalle actual no tiene id de seguridad", 'error', 3000);
//			return false;
//		}

//		detalle = {
//			"IdSeguridad": detalle.IdSeguridad,
//			"StrComprobante": txt_hgi_Comprobante_Gestion_Comprobante,
//			"IntDocumento": txt_hgi_Comprobante,
//			"StrCuentaPCGA": detalle.StrCuentaPCGA,
//			"StrCuentaNIIF": detalle.StrCuentaNIIF,
//			"StrDetalle": detalle.StrDetalle,
//			"StrTercero": detalle.StrTercero,
//			"StrReferencia": (detalle.StrReferencia == undefined) ? "0" : detalle.StrReferencia,
//			"IntDebito": detalle.IntDebito,
//			"IntCredito": detalle.IntCredito,
//			"IntBase": detalle.IntBase,
//		}
//		angular.element('#ComprobantesGestionController').scope().GuardarDetalleComprobanteCtrl(detalle, index);
//	}
//}

//function irAlSiguienteCampoComprobante(campo, Codigo, index) {

//	fLen = Datos_F4_PlanContable.length;
//	var CuentaExiste = false;
//	for (i = 0; i < fLen; i++) {
//		if (Datos_F4_PlanContable[i].IdCuenta == Codigo) {

//			switch (campo) {
//				case "Detalle":
//					//Tercero
//					if (Datos_F4_PlanContable[i].Tercero == 1) {
//						setTimeout(function () { $('#txtComprobante_Detalle_Tercero_cursor' + index).focus(); }, 200);
//						break;
//					}
//					//Documento Referencia
//					if (Datos_F4_PlanContable[i].Referencia == 1) {
//						setTimeout(function () { $('#txtComprobante_Detalle_Referencia_cursor' + index).focus(); }, 200);
//						break;
//					}
//					setTimeout(function () { $('#txtComprobante_Detalle_Debito_cursor_' + index).focus(); }, 200);

//					break;
//				case "Tercero":
//					//Documento Referencia
//					if (Datos_F4_PlanContable[i].Referencia == 1) {
//						setTimeout(function () { $('#txtComprobante_Detalle_Referencia_cursor' + index).focus(); }, 200);
//						break;
//					}
//					setTimeout(function () { $('#txtComprobante_Detalle_Debito_cursor_' + index).focus(); }, 200);

//					break;
//				case "Referencia":
//					setTimeout(function () { $('#txtComprobante_Detalle_Debito_cursor_' + index).focus(); }, 200);
//					break;
//				case "Debito":
//					setTimeout(function () { $('#txtComprobante_Detalle_Credito_cursor_' + index).focus(); }, 200);
//					break;
//				case "Credito":
//					if (Datos_F4_PlanContable[i].Base == 1) {
//						setTimeout(function () { $('#txtComprobante_Detalle_Base_cursor_' + index).focus(); }, 200);
//						break;
//					} else {
//						return true;
//						break;
//					}
//					break;
//			}

//			break;
//		}

//	}


//}

/////Actualiza en las listas inferiores, la descripción de la cuenta y el tercero
//function actualizar_descripcion_campos_encabezado(registro_actual) {


//	var cuenta = $("#txtComprobante_Detalle_CuentaContable_cursor_" + registro_actual).val();
//	if (cuenta != undefined) {
//		$("#txtComprobanteDescripcionCuenta").dxSelectBox({ value: cuenta });
//	} else {
//		$("#txtComprobanteDescripcionCuenta").dxSelectBox({ value: "" });
//	}

//	var tercero = $("#txtComprobante_Detalle_Tercero_cursor_" + registro_actual).val();
//	if (tercero != undefined) {
//		$("#txtComprobanteDescripcionTercero").dxSelectBox({ value: tercero });
//	} else {
//		$("#txtComprobanteDescripcionTercero").dxSelectBox({ value: "" });
//	}
//}

//function Comprobante_detalle_pendiente_Por_Actualizar(index) {
//	$("#txtComprobante_Detalle_Boton_" + index).show();
//	$("#txtComprobante_Detalle_Boton_" + index).dxButton({ accessKey: "si" });
//}

//function ConDetalle_actualizado(index) {
//	$("#txtComprobante_Detalle_Boton_" + index).hide();
//	$("#txtComprobante_Detalle_Boton_" + index).dxButton({ accessKey: "no" });
//}

//app.controller('F4PlanContableEquivalenteController', function F4PlanContableEquivalenteController($scope, $rootScope, $location, SrvPlanContable) {



//	SrvPlanContable.ObtenerEquivalente().then(function (data) {
//		Datos_F4_PlanContableEquivalente = data;
//		$("#gridF4PlanContableEquivalente").dxDataGrid({
//			dataSource: data,
//			rowAlternationEnabled: true,
//			showRowLines: true,
//			showColumnLines: true,
//			showBorders: true,
//			focusedRowEnabled: true,
//			keyExpr: "IdCuenta",
//			filterRow: {
//				visible: true,
//				applyFilter: "auto"
//			},
//			headerFilter: {
//				visible: true
//			},
//			paging: {
//				pageSize: 12
//			},
//			onContentReady: function (e) {
//				//Se coloca el foco en el filtro ya que se pierde cuando se hace una busqueda
//				if (foco_campo_actual_ == 'descripcion') {
//					$('#txtFiltroDescripcion_Equivalente_').focus();
//				} else {
//					$('#txtFiltroCodigo_Equivalente_').focus();
//				}
//			},
//			onKeyDown: function (data) {
//				if (data.event.originalEvent.key == 'Enter') {
//					Obtener_F4_PlanContableEquivalente(CodigoCuentaGlobal);
//					cerrarModal('modal_F4_PlanContableEquivalente');
//					//Se debe buscar el foco del siguiente campo

//					setTimeout(function () { $('#txtComprobante_Detalle_cursor_' + Comprobante_idControlidCuenta).focus() }, 200);

//				}
//			}
//			, onFocusedRowChanged: function (e) {
//				try {
//					CodigoCuentaGlobal = e.row.key;
//				} catch (e) {
//					$("#gridF4PlanContableEquivalente").dxDataGrid("instance").refresh();
//				}
//			},
//			onRowDblClick: function (e) {
//				Obtener_F4_PlanContableEquivalente(e.key);
//				cerrarModal('modal_F4_PlanContableEquivalente');
//				//Se debe buscar el foco del siguiente campo
//				if (configuracion_comprobante_Comprobante.modo_contable_empresa == "2") { //Mixto						
//					setTimeout(function () { $('#txtComprobante_Detalle_CuentaEQ_cursor_' + Comprobante_idControlidCuenta).focus() }, 200);
//				} else {
//					setTimeout(function () { $('#txtComprobante_Detalle_cursor_' + Comprobante_idControlidCuenta).focus() }, 200);
//				}
//			},
//			columns: [
//			{
//				caption: "Codigo",
//				dataField: "IdCuenta"
//			}, {
//				caption: "Descripcion",
//				dataField: "Descripcion"
//			}
//			//, {
//			//	caption: "Precio",
//			//	dataField: "Precio"
//			//}
//			]
//		});

//		$("#txtComprobanteDescripcionCuenta").dxSelectBox({
//			dataSource: new DevExpress.data.ArrayStore({
//				data: Datos_F4_PlanContableEquivalente,
//				key: "IdCuenta"
//			}),
//			displayExpr: "Descripcion",
//			valueExpr: "IdCuenta",
//			value: 0,
//			readOnly: true,
//			placeholder: ""
//		});

//	});

//	//Proceso que gestiona el comprobante seleccionado
//	Obtener_F4_PlanContableEquivalente = function (Codigo) {
//		return SeleccionarComprobanteContableEquivalente(Codigo);
//	};

//	function SeleccionarComprobanteContableEquivalente(Codigo) {
//		var total = Datos_F4_PlanContableEquivalente.length;
//		var CuentaExiste = false;
//		for (i = 0; i < total; i++) {
//			if (Datos_F4_PlanContableEquivalente[i].IdCuenta == Codigo) {

//				if (Datos_F4_PlanContableEquivalente[i].CuentaMovimiento) {
//					$("#txtComprobante_Detalle_CuentaEQ_" + Comprobante_idControlidCuenta).dxTextBox({ value: Datos_F4_PlanContableEquivalente[i].IdCuenta });


//					CuentaExiste = true;


//				} else {
//					DevExpress.ui.notify("Cuenta no existe o no es de nivel de detalle", 'error', 3000);
//				}
//				break;
//			}

//		}

//		if (CuentaExiste == false) {
//			$('#txtComprobante_Detalle_CuentaEQ_cursor_' + Comprobante_idControlidCuenta).focus();
//			DevExpress.ui.notify("Cuenta no existe o no es de nivel de detalle", 'error', 3000);
//			return false;
//		}
//		return true;
//	}






//});

//function AbrirModalComprobanteDetallePlanContableEquivalente(control, tipo) {
//	//Asignamos el nombre del control que esta solicitando la busqueda del Cuenta
//	Comprobante_idControlidCuenta = control;

//	if (event.keyCode == "115" || tipo == "Boton") {


//		//Obtener_F4_PlanContableEquivalente(0);
//		abrirModal("modal_F4_PlanContableEquivalente");
//		//Envio el foco al filtro de busqueda
//		$('#txtFiltroCodigo_Equivalente_F4PlanContableEquivalente').val("");
//		var txtconId = $('#txtFiltroCodigo_Equivalente_F4PlanContableEquivalente');
//		if (txtconId.length == 0) {
//			$('#gridF4PlanContableEquivalente :input:first').attr('id', 'txtFiltroCodigo_Equivalente_F4PlanContableEquivalente');
//		}

//		////*********Se agrega procedimiento para crear funciones de teclas en el grid
//		$('#gridF4PlanContableEquivalente :input:eq(1)').focus();
//		$('#gridF4PlanContableEquivalente :input:first').attr('id', 'txtFiltroCodigo_Equivalente_');
//		$('#gridF4PlanContableEquivalente :input:first').attr('tabindex', '4000000');
//		$('#gridF4PlanContableEquivalente :input:eq(1)').attr('tabindex', '4000001');
//		$('#gridF4PlanContableEquivalente :input:eq(1)').attr('id', 'txtFiltroDescripcion_Equivalente_');
//		$('#txtFiltroCodigo_Equivalente_').attr('title', 'Para buscar por la descripción presione la tecla enter o la tecla Tab');
//		$('#txtFiltroCodigo_Equivalente_').keydown(function (event) {
//			if (event.keyCode == 39) {
//				$('#txtFiltroDescripcion_Equivalente_').focus();
//			}
//			if (event.keyCode == 40) {
//				$('#gridF4PlanContableEquivalente').dxDataGrid({ focusedRowIndex: 0 });
//				$('#gridF4PlanContableEquivalente tr:eq(2)').focus();
//			}
//		});
//		$('#txtFiltroDescripcion_Equivalente_').keydown(function (event) {
//			if (event.keyCode == 37) {
//				$('#txtFiltroCodigo_Equivalente_').focus();
//			} if (event.keyCode == 40) {
//				$('#gridF4PlanContableEquivalente').dxDataGrid({ focusedRowIndex: 0 });
//				$('#gridF4PlanContableEquivalente tr:eq(2)').focus();
//			}
//		});
//		$('#txtFiltroCodigo_Equivalente_').focus(function () {
//			$('#gridF4PlanContableEquivalente').dxDataGrid({ focusedRowIndex: -1 });
//			foco_campo_actual_ = 'codigo';
//		});
//		$('#txtFiltroDescripcion_Equivalente_').focus(function () {
//			$('#gridF4PlanContableEquivalente').dxDataGrid({ focusedRowIndex: -1 });
//			foco_campo_actual_ = 'descripcion';
//		});

//		$('#gridF4PlanContableEquivalente').dxDataGrid("instance").clearFilter();


//	}
//}