var columnaCierreAunalActiva = 1;
var CierreAnual_idControlidCuenta = 1;
var Datos_F4_PlanContableCierreAnual;
var detalle_cierreanual_en_blanco = [{
	IdSeguridad: "",
	IntId: "",
	IntModo: "",
	IntEmpresa: "",
	StrCFinal: "",
	StrCInicial: "",
	IntTipo: "",
	StrCDestino: "",
	IntVisible: 1,
	IntGrupo: "",
}];

app.controller('CierreAnualGestionController', function CierreAnualGestionController($scope, $rootScope, $location, SrvComboTabla, SrvListaGenerica, SrvCierreAnual, SrvComprobantes) {

	var guardando_cierreanual_en_proceso = false;
	var CierreAnual_Indice = 2000;
	var txt_hgi_CierreAnual_Documento;
	var txt_hgi_CierreAnual_Detalle;
	var txt_hgi_CierreAnual_fecha = new Date().toDateString();
	var txt_hgi_CierreAnual_chkDetalle = false;

	var ValidarGestionCierreAnual = "ValidarGestionCierreAnual";
	$("#summary_documento").dxValidationSummary({
		validationGroup: ValidarGestionCierreAnual
	});

    // Grupo
    SrvListaGenerica.ObtenerFiltro({
		Titulo: "Grupo",
		Nombre: 'CierreAnualGrupo',
		urlapi: '/api/GruposContables/ConsultarNew?valida_permiso=false',
		ValidarVacio: true,
		index: 90000,
		LargoCodigo: 3,
		LargoTexto: 9,
		Campo_Codigo: "IntIdConGrupo",
		Campo_Descripcion: "StrDescripcion",
		Grupo_Validacion: "ValidarGestionCierreAnual",
		Nombre_Function: "TeclaEnterCierreAnualGrupo();"
	}).then(function (Datos) {
		$scope.CierreAnualGrupo = Datos;
		setTimeout(function () {
			$('#txt_filtro_CierreAnualGrupo').focus();
		}, 500);
	});

	//Tecla Enter Grupo
	$scope.TeclaEnterCierreAnualGrupoCtrl = function (codigo_grupo) {
		ActualizarParametrosCierreAnual(txt_hgi_CierreAnualGrupo);
	}

    // Comprobante
    SrvListaGenerica.ObtenerFiltro({
		Titulo: "Comprobante",
		Nombre: 'CierreAnualComprobante',
		urlapi: '/api/Comprobantes/ConsultarNew?valida_permiso=false',
		ValidarVacio: true,
		index: 90001,
		LargoCodigo: 3,
		LargoTexto: 9,
		Campo_Codigo: "StrIdComprobante",
		Campo_Descripcion: "StrDescripcion",
		Nombre_Function: "TeclaEnterCierreAnualComprobante();",
		Grupo_Validacion: "ValidarGestionCierreAnual"
	}).then(function (Datos) {
		$scope.CierreAnualComprobante = Datos;
		setTimeout(function () {
			LimpiarCierreAnual();
		}, 500);
	});

	//Tecla Enter Comprobante
	$scope.TeclaEnterCierreAnualComprobanteCtrl = function (codigo_comprobante) {

		SrvComprobantes.ObtenerConsecutivo(codigo_comprobante).then(function (data) {
			$("#txtCierreAnual_Documento").dxNumberBox({ value: data + 1 });
		});
	}

    // Documento
	$("#txtCierreAnual_Documento").dxNumberBox({
		tabIndex: 90002,
		onValueChanged: function (data) {
			txt_hgi_CierreAnual_Documento = data.value;
		}
	}).dxValidator({
		validationGroup: ValidarGestionCierreAnual,
		validationRules: [{
			type: "required",
			message: "Debe Indicar el Documento"
		},
        {
			type: "stringLength",
			max: 50,
			min: 1,
			message: "El Documento no puede ser mayor a 50 caracteres"
		}]
	});

    // Fecha
	$("#txtCierreAnual_Fecha").dxDateBox({
		value: txt_hgi_CierreAnual_fecha,
		dataType: "date",
		displayFormat: "yyyy-MM-dd",
		tabIndex: 90003,
		onValueChanged: function (data) {
			txt_hgi_CierreAnual_fecha = new Date(data.value).toDateString();
		}
	}).dxValidator({
		validationGroup: ValidarGestionCierreAnual,
		validationRules: [{
			type: "required",
			message: "Debe indicar la Fecha"
		}]
	});

    // Detalle
	$("#chkCierreAnual_Detalle").dxCheckBox({
		value: 0,
		tabIndex: 90004,
		text: "Detalle",
		onValueChanged: function (data) {
			txt_hgi_CierreAnual_chkDetalle = data.value;
		}
	});

    // Terceros
    SrvListaGenerica.ObtenerFiltro({
		Titulo: "Terceros",
		Nombre: 'CierreAnualTercero',
		urlapi: '/api/Terceros/Obtener?valida_permiso=false',
		//urlapi2: '/api/Terceros/Consultar?valida_permiso=false',
		//urlapi3: '/api/Terceros/ConsultarPorCodigo?codigo_identificacion=',
		ValidarVacio: true,
		index: 90005,
		LargoCodigo: 3,
		LargoTexto: 9,
		Campo_Codigo: "StrIdTercero",
		Campo_Descripcion: "StrNombre",
		Grupo_Validacion: "ValidarGestionCierreAnual"
	}).then(function (Datos) {
		$scope.CierreAnualTercero = Datos;
	});

    // Detalle
	$("#txtCierreAnual_Detalle").dxTextBox({
		tabIndex: 90006,
		onValueChanged: function (data) {
			txt_hgi_CierreAnual_Detalle = data.value;
		}
	}).dxValidator({
		validationGroup: ValidarGestionCierreAnual,
		validationRules: [{
			type: "required",
			message: "Debe indicar el Detalle"
		}, {
			type: "stringLength",
			max: 256,
			min: 1,
			message: "El Detalle no puede ser mayor a 256 caracteres"
		}]
	});

	// Botón Generar
	$("#BtnGenerarCierreAnual").dxButton({
		tabIndex: 90007,
		icon: 'save',
		text: "Generar",
		type: "default",
		validationGroup: ValidarGestionCierreAnual,
		onClick: function (e) {
			var result = e.validationGroup.validate();
			if (result.isValid) {
				SrvCierreAnual.CierreAnual(txt_hgi_CierreAnualGrupo, txt_hgi_CierreAnualComprobante, txt_hgi_CierreAnual_Documento, txt_hgi_CierreAnual_fecha, txt_hgi_CierreAnual_chkDetalle, txt_hgi_CierreAnualTercero, txt_hgi_CierreAnual_Detalle).then(function (result) {
					DevExpress.ui.notify(result, 'success', 3000);
				});
			}
		}
	});

    // Limpiar formulario gestión y grid
	function LimpiarCierreAnual() {

		try {
            // Campos formulario
			Set_CierreAnualComprobante("");
			$("#txtCierreAnual_Documento").dxNumberBox({ value: "" });
			$("#txtCierreAnual_Detalle").dxTextBox({ value: "" });
			Set_CierreAnualTercero("");
			$("#chkCierreAnual_Detalle").dxCheckBox({ value: 0 });

            // Variables
			txt_hgi_CierreAnual_Documento = "";
			txt_hgi_CierreAnual_Detalle = "";
			txt_hgi_CierreAnual_fecha = new Date().toDateString();
			txt_hgi_CierreAnual_chkDetalle;

            // Grid
			var gridCierreAnual = $('#gridCierreAnual').dxDataGrid('instance');
			gridCierreAnual.option('dataSource', []);
			gridCierreAnual.refresh();
			$("#gridCierreAnual").dxDataGrid({ disabled: true });
		} catch (e) {

		}
		Set_CierreAnualGrupo("");
	}

	ConsultarCierreAnualDetalle();
	$("#gridCierreAnual").dxDataGrid({ disabled: true });

	function ConsultarCierreAnualDetalle(data) {
		$("#gridCierreAnual").dxDataGrid({ disabled: false });
		guardando_cierreanual_en_proceso = false;
		if (data == undefined || data == "") {
			cierrenanual_detalle = detalle_cierreanual_en_blanco;
		} else {
			cierrenanual_detalle = data;
		}
		AlmacenCierreAnual = new DevExpress.data.ArrayStore({
			key: "IdSeguridad",
			data: cierrenanual_detalle
		});

		consecutivoCierreAnual = 0;
		$("#gridCierreAnual").dxDataGrid({
			dataSource: {
				store: AlmacenCierreAnual,
				reshapeOnPush: true
			},
			rowAlternationEnabled: true,
			showRowLines: true,
			showColumnLines: true,
			showBorders: true,
			scrolling: {
				mode: "virtual"
			},
			onFocusedCellChanging: function (e) {

				var registro_anterior = e.prevRowIndex + 1;
				var registro_actual = e.newRowIndex + 1;
				if (registro_anterior != registro_actual) {


					//actualizar_descripcion_campos_encabezado(registro_actual);
					if (registro_anterior > 0) {

						try {
							var datos = $("#txtcierrenanual_detalle_Boton_" + registro_anterior);
							if (datos[0].accessKey == "si") {
								ActualizarCierreAnualDetalle(e.rows[e.prevRowIndex].data, registro_anterior);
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
				$('#gridCierreAnual tr td').keydown(function (data) {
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

				//RefrescarComprobanteContable(cierrenanual_detalle);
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
					consecutivoCierreAnual = (options.row.rowIndex + 1);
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
						.append($('<hidden  id="txtIdSeguridad_' + consecutivoCierreAnual + '">' + options.data.IdSeguridad + '</hidden>'))
						.appendTo(container);
				},
			},
			//Cuenta Inicial
			{
				caption: "Cuenta Inicial",
				dataField: "StrCInicial",
				width: "20%",
				allowFiltering: false,
				allowSorting: false,
				cellTemplate: function (container, options) {
					CierreAnual_Indice++;
					$('<div id="txtcierrenanual_detalle_StrCInicial_' + consecutivoCierreAnual + '"></div>').dxTextBox({
						value: options.data.StrCInicial,
						name: "txtcierrenanual_detalle_StrCInicial_" + consecutivoCierreAnual,
						inputAttr: {
							id: "txtcierrenanual_detalle_StrCInicial_cursor_" + consecutivoCierreAnual,
						},
						tabIndex: CierreAnual_Indice,
						accessKey: "codigo_StrCInicial",
						onValueChanged: function (data) {
							CierreAnual_idControlidCuenta = options.row.rowIndex + 1;
							detalle = options.data;
							detalle.StrCInicial = data.value;
							columnaCierreAunalActiva = 1;
							ValidarCierreAnualPlanContable(detalle.StrCInicial);
							if ($('#txtcierrenanual_detalle_StrCInicial_cursor_' + CierreAnual_idControlidCuenta).val() != "") {
								cierrenanual_detalle_pendiente_Por_Actualizar(CierreAnual_idControlidCuenta);
							}
						},
						//onFocusOut: function (data) {
						//	columnaCierreAunalActiva = 1;
						//	if ($('#txtcierrenanual_detalle_StrCInicial_cursor_' + (options.row.rowIndex + 1)).val() != "" && $('#txtcierrenanual_detalle_StrCInicial_cursor_' + (options.row.rowIndex + 1)).val() != undefined) {
						//	//	CierreAnual_idControlidCuenta = (options.row.rowIndex + 1);
						//	//	Obtener_F4_PlanContableCierreAnual($('#txtcierrenanual_detalle_StrCInicial_cursor_' + (options.row.rowIndex + 1)).val());
						//		ValidarCierreAnualPlanContable($('#txtcierrenanual_detalle_StrCInicial_cursor_' + CierreAnual_idControlidCuenta).val());
						//	}
						//},
						onKeyDown: function (data) {
							columnaCierreAunalActiva = 1;
							if (data.event.key == "F4") {
								cierrenanual_detalle_activo = options.data;
								AbrirModalCierreAnualDetallePlanContable(options.row.rowIndex + 1, "", 1);
							}
						},
						buttons: [{
							name: "BtnDocumento_Detalle_Cuenta_" + consecutivoCierreAnual,
							location: "after",
							options: {
								icon: "search",
								onClick: function () {
									columnaCierreAunalActiva = 1;
									AbrirModalCierreAnualDetallePlanContable(options.row.rowIndex + 1, "Boton", 1);
								}
							}
						}]
					}).dxValidator({
						validationGroup: "ValidarGestionCierreAnualDetalle_" + consecutivoCierreAnual,
						validationRules: [
						{
							type: "required",
							message: "La cuenta inicial es requerida "
						},
						]
					}).appendTo(container);
				}
			},
			//Cuenta Final
			{
				caption: "Cuenta Final",
				dataField: "StrCFinal",
				width: "20%",
				allowFiltering: false,
				allowSorting: false,
				cellTemplate: function (container, options) {
					CierreAnual_Indice++;
					$('<div id="txtcierrenanual_detalle_StrCFinal_' + consecutivoCierreAnual + '"></div>').dxTextBox({
						value: options.data.StrCFinal,
						name: "txtcierrenanual_detalle_StrCFinal_" + consecutivoCierreAnual,
						inputAttr: {
							id: "txtcierrenanual_detalle_StrCFinal_cursor_" + consecutivoCierreAnual,
						},
						tabIndex: CierreAnual_Indice,
						accessKey: "codigo_StrCFinal",
						onValueChanged: function (data) {
							CierreAnual_idControlidCuenta = options.row.rowIndex + 1;
							detalle = options.data;
							detalle.StrCFinal = data.value;
							columnaCierreAunalActiva = 2;
							ValidarCierreAnualPlanContable(detalle.StrCFinal);
							if ($('#txtcierrenanual_detalle_StrCFinal_cursor_' + CierreAnual_idControlidCuenta).val() != "") {
								cierrenanual_detalle_pendiente_Por_Actualizar(options.row.rowIndex + 1);
							}
						},
						//onFocusOut: function (data) {
						//	columnaCierreAunalActiva = 2;
						//	if ($('#txtcierrenanual_detalle_StrCFinal_cursor_' + (options.row.rowIndex + 1)).val() != "" && $('#txtcierrenanual_detalle_StrCFinal_cursor_' + (options.row.rowIndex + 1)).val() != undefined) {
						//		CierreAnual_idControlidCuenta = (options.row.rowIndex + 1);
						//		Obtener_F4_PlanContableCierreAnual($('#txtcierrenanual_detalle_StrCFinal_cursor_' + (options.row.rowIndex + 1)).val());
						//		ValidarCierreAnualPlanContable($('#txtcierrenanual_detalle_StrCFinal_cursor_' + (options.row.rowIndex + 1)).val());
						//	}
						//},
						onKeyDown: function (data) {
							columnaCierreAunalActiva = 1;
							if (data.event.key == "F4") {
								cierrenanual_detalle_activo = options.data;
								AbrirModalCierreAnualDetallePlanContable(options.row.rowIndex + 1, "", 2);
							}
						},
						buttons: [{
							name: "BtnDocumento_Detalle_Cuenta_" + consecutivoCierreAnual,
							location: "after",
							options: {
								icon: "search",
								onClick: function () {
									columnaCierreAunalActiva = 1;
									AbrirModalCierreAnualDetallePlanContable(options.row.rowIndex + 1, "Boton", 2);
								}
							}
						}]
					}).dxValidator({
						validationGroup: "ValidarGestionCierreAnualDetalle_" + consecutivoCierreAnual,
						validationRules: [
						{
							type: "required",
							message: "La cuenta final es requerida "
						},
						]
					}).appendTo(container);
				}
			},
			//Naturaleza
			{
				caption: "Naturaleza",
				dataField: "IntTipo",
				width: "20%",
				visible: true,
				allowFiltering: false,
				allowSorting: false,
				cellTemplate: function (container, options) {
					CierreAnual_Indice++;
					$('<div id="CierreAnual_Naturaleza"' + options.data.IntId + '></div>').dxSelectBox({
						dataSource: new DevExpress.data.ArrayStore({
							data: data_naturaleza,
							key: "ID"
						}),
						inputAttr: {
							id: "txtcierrenanual_detalle_IntTipo_cursor_" + consecutivoCierreAnual,
						},
						tabIndex: CierreAnual_Indice,
						displayExpr: "DESCRCIPCION",
						valueExpr: "ID",
						value: options.data.IntTipo,
						onValueChanged: function (data) {
							options.data.IntTipo = data.value;
							cierrenanual_detalle_pendiente_Por_Actualizar(options.row.rowIndex + 1);
						}
					}).dxValidator({
						validationGroup: "ValidarGestionCierreAnualDetalle_" + consecutivoCierreAnual,
						validationRules: [
						{
							type: "required",
							message: "El campo Naturaleza es requerido"
						},
						]
					}).appendTo(container);
				}
			},
			//Cuenta Destino
			{
				caption: "Cuenta Destino",
				dataField: "StrCDestino",
				width: "20%",
				allowFiltering: false,
				allowSorting: false,
				cellTemplate: function (container, options) {
					CierreAnual_Indice++;
					$('<div id="txtcierrenanual_detalle_StrCDestino_' + consecutivoCierreAnual + '"></div>').dxTextBox({
						value: options.data.StrCDestino,
						name: "txtcierrenanual_detalle_StrCDestino_" + consecutivoCierreAnual,
						inputAttr: {
							id: "txtcierrenanual_detalle_StrCDestino_cursor_" + consecutivoCierreAnual,
						},
						tabIndex: CierreAnual_Indice,
						accessKey: "codigo_StrCDestino",
						onValueChanged: function (data) {
							CierreAnual_idControlidCuenta = options.row.rowIndex + 1;
							detalle = options.data;
							detalle.StrCDestino = data.value;
							columnaCierreAunalActiva = 3;
							ValidarCierreAnualPlanContable(detalle.StrCDestino);
							if ($('#txtcierrenanual_detalle_StrCDestino_cursor_' + CierreAnual_idControlidCuenta).val() != "") {
								cierrenanual_detalle_pendiente_Por_Actualizar(options.row.rowIndex + 1);
							}
						},
						//onFocusOut: function (data) {
						//	columnaCierreAunalActiva = 3;
						//	if ($('#txtcierrenanual_detalle_StrCDestino_cursor_' + (options.row.rowIndex + 1)).val() != "" && $('#txtcierrenanual_detalle_StrCDestino_cursor_' + (options.row.rowIndex + 1)).val() != undefined) {
						//		CierreAnual_idControlidCuenta = (options.row.rowIndex + 1);
						//		Obtener_F4_PlanContableCierreAnual($('#txtcierrenanual_detalle_StrCDestino_cursor_' + (options.row.rowIndex + 1)).val());
						//		ValidarCierreAnualPlanContable($('#txtcierrenanual_detalle_StrCDestino_cursor_' + (options.row.rowIndex + 1)).val());
						//	}
						//},
						onKeyDown: function (data) {
							columnaCierreAunalActiva = 3;
							if (data.event.key == "F4") {
								cierrenanual_detalle_activo = options.data;
								AbrirModalCierreAnualDetallePlanContable(options.row.rowIndex + 1, "", 3);
							}
						},
						buttons: [{
							name: "BtnDocumento_Detalle_Cuenta_" + consecutivoCierreAnual,
							location: "after",
							options: {
								icon: "search",
								onClick: function () {
									columnaCierreAunalActiva = 1;
									AbrirModalCierreAnualDetallePlanContable(options.row.rowIndex + 1, "Boton", 3);
								}
							}
						}]
					}).dxValidator({
						validationGroup: "ValidarGestionCierreAnualDetalle_" + consecutivoCierreAnual,
						validationRules: [
						{
							type: "required",
							message: "La cuenta destino es requerida "
						},
						]
					}).appendTo(container);
				}
			},
			//Visible
			{
				caption: "Visible",
				dataField: "IntVisible",
				width: "20%",
				allowFiltering: false,
				allowSorting: false,
				cellTemplate: function (container, options) {
					CierreAnual_Indice++;
					$('<div id="CierreAnual_Visible"' + options.data.IntId + '></div>').dxSelectBox({
						dataSource: new DevExpress.data.ArrayStore({
							data: data_visible,
							key: "ID"
						}),
						inputAttr: {
							id: "txtcierrenanual_detalle_IntVisible_cursor_" + consecutivoCierreAnual,
						},
						tabIndex: CierreAnual_Indice,
						displayExpr: "DESCRCIPCION",
						valueExpr: "ID",
						value: options.data.IntVisible,
						onValueChanged: function (data) {
							options.data.IntVisible = data.value;
							cierrenanual_detalle_pendiente_Por_Actualizar(options.row.rowIndex + 1);
						},
						onKeyDown: function (data) {
							if (data.event.key == "Enter") {
								$("#txtcierrenanual_detalle_Boton_" + (options.row.rowIndex + 1)).focus();
							}
						},
					}).dxValidator({
						validationGroup: "ValidarGestionCierreAnualDetalle_" + consecutivoCierreAnual,
						validationRules: [
						{
							type: "required",
							message: "El campo Visible es requerido"
						},
						]
					}).appendTo(container);
				}
			},
			//Botón Eliminar
			{
				caption: "",
				width: "auto",
				cellTemplate: function (container, options) {
					Eliminar = (options.data.IdSeguridad != undefined && options.data.IdSeguridad != "") ? "visibility" : "hidden";
					$("<div>")
					.append(
							$('<a style="display: inline-block; visibility:' + Eliminar + '; margin-top:10px;" title="Eliminar Cuenta" class="dx-link dx-link-delete dx-icon-trash"></a>;').dxButton({
								onClick: function () {

									LoadSwalConfirm('error', 'Proceso', '¿Desea eliminar el registro ?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', EliminarCierreAnualDetalle, options.data.IdSeguridad);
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
				cellTemplate: function (container, options) {
					//CierreAnual_Indice++;
					$("<div id='txtcierrenanual_detalle_Boton_" + consecutivoCierreAnual + "' style='display:none;'></div>").dxButton({
						icon: "check",
						type: "success",
						name: "txtcierrenanual_detalle_Boton" + consecutivoCierreAnual,
						id: "txtcierrenanual_detalle_Boton" + consecutivoCierreAnual,
						validationGroup: "ValidarGestionCierreAnualDetalle_" + consecutivoCierreAnual,
						inputAttr: {
							id: "txtcierrenanual_detalle_Boton" + consecutivoCierreAnual,
							style: "width: 100%; text-align:center;",
						},
						accessKey: "No",
						onClick: function (e) {
							var result = e.validationGroup.validate();
							if (result.isValid) {
								GuardarCierreAnualDetalle(options.data);
							} else {
								DevExpress.ui.notify("Debe validar los campos requeridos", 'error', 3000);
							}

						},
						onContentReady: function (e) {

							setTimeout(function () {
								$("#txtcierrenanual_detalle_Boton_" + (options.row.rowIndex + 1)).hide();
							}
							, 200);

						}
					}).appendTo(container);
				}
			}
			]
		});

		//Crear Nueva linea en blanco
		CrearNuevoDetalleCierreAnual(detalle_cierreanual_en_blanco);
	}

	//Carga nueva linea en el cierre anual
	function CrearNuevoDetalleCierreAnual(data) {
		//consecutivoComprobante = 0;
		if (data != "") {
			data.forEach(function (d) {
				Parametro = d;
				AlmacenCierreAnual.push([{ type: "insert", data: Parametro }]);
			});
		}
	}

	//Lista de Naturaleza
	data_naturaleza = [
	{
		ID: 0,
		DESCRCIPCION: "Sistema"
	},
	{
		ID: 1,
		DESCRCIPCION: "Débito"
	},
	{
		ID: 2,
		DESCRCIPCION: "Crédito"
	}
	];

	//Lista de visible
	data_visible = [
	{
		ID: 0,
		DESCRCIPCION: "Inactivo"
	},
	{
		ID: 1,
		DESCRCIPCION: "Activo"
	}
	];

	//Eliminar Cierre Anual Detalle 
	function EliminarCierreAnualDetalle(IdSeguridad) {
		SrvCierreAnual.Eliminar(IdSeguridad).then(function (data) {
			DevExpress.ui.notify("Registro eliminado correctamente.", 'success', 3000);
			//Actualiza el grid de lista de Cierre Anual
			AlmacenCierreAnual.push([{
				type: "remove",
				key: data.Datos.IdSeguridad,
				//data: data
			}]);

			$("#gridCierreAnual").dxDataGrid("instance").refresh();
		});
	}

	GuardarCierreAnualDetalle = function (detalle, index) {
		detalle.IntGrupo = txt_hgi_CierreAnualGrupo;

		detalleCierre = {
			"IdSeguridad": detalle.IdSeguridad,
			"IntEmpresa": detalle.IntEmpresa,
			"IntGrupo": detalle.IntGrupo,
			"IntId": detalle.IntId,
			"IntModo": detalle.IntModo,
			"IntTipo": detalle.IntTipo,
			"IntVisible": detalle.IntVisible,
			"StrCDestino": detalle.StrCDestino,
			"StrCFinal": detalle.StrCFinal,
			"StrCInicial": detalle.StrCInicial,
		}

		if (detalle.IdSeguridad == undefined || detalle.IdSeguridad == "") {
			if (guardando_cierreanual_en_proceso) {
				DevExpress.ui.notify("El proceso anterior, aun no ha ternimado", 'error', 3000);
				return false;
			} else {
				guardando_cierreanual_en_proceso = true;
			}
			SrvCierreAnual.Guardar(detalleCierre).then(function (data) {
				DevExpress.ui.notify("Registro almacenado correctamente.", 'success', 3000);
				ActualizarParametrosCierreAnual(txt_hgi_CierreAnualGrupo);
			}, function (response) {
				guardando_cierreanual_en_proceso = false;
			});
		} else {
			SrvCierreAnual.Editar(detalleCierre).then(function (data) {
				DevExpress.ui.notify("Registro actualizado correctamente.", 'success', 3000);
				ActualizarParametrosCierreAnual(txt_hgi_CierreAnualGrupo);
			}, function (response) {
				guardando_cierreanual_en_proceso = false;
			});
		}

	}

    // Cargar datos Cierre anual
	function ActualizarParametrosCierreAnual(grupo) {

        // Validar si código del grupo viene vacío
	    if (grupo === "" || grupo === undefined || grupo === null) {
	        LimpiarCierreAnual();
	    } else {
	        // Actualizar datos del grid
	        SrvCierreAnual.ObtenerPorGrupo(grupo).then(function (data) {
	            ConsultarCierreAnualDetalle(data.Datos);
	            setTimeout(function () {
	                $('input[accesskey="codigo_StrCInicial"]:last').focus();
	            }, 1000);
	        });
	    }
	}
});

function ValidarCierreAnualPlanContable(valor) {
	Obtener_F4_PlanContableCierreAnual(valor);
}

app.controller('F4PlanContableCierreAnualController', function F4PlanContableCierreAnualController($scope, $rootScope, $location, SrvPlanContable) {

	SrvPlanContable.ObtenerCuentasDetalle().then(function (data) {

		Datos_F4_PlanContableCierreAnual = data.Datos;
		$("#gridF4PlanContableCierreAnual").dxDataGrid({
			dataSource: data.Datos,
			rowAlternationEnabled: true,
			showRowLines: true,
			showColumnLines: true,
			showBorders: true,
			focusedRowEnabled: true,
			keyExpr: "IdCuenta",
			filterRow: {
				visible: true,
				applyFilter: "auto"
			},
			headerFilter: {
				visible: true
			},
			paging: {
				pageSize: 12
			},
			onContentReady: function (e) {
				//Se coloca el foco en el filtro ya que se pierde cuando se hace una busqueda
				if (foco_campo_actual_ == 'descripcion') {
					$('#txtFiltroDescripcion_').focus();
				} else {
					$('#txtFiltroCodigo_').focus();
				}
			},
			onKeyDown: function (data) {
				if (data.event.originalEvent.key == 'Enter') {
					Obtener_F4_PlanContableCierreAnual(CodigoCuentaGlobal);
					cerrarModal('modal_F4_PlanContable_CierreAnual');
					//Se debe buscar el foco del siguiente campo
					if (columnaCierreAunalActiva == "1") { //Cuenta Inicial
						setTimeout(function () { $('#txtcierrenanual_detalle_StrCFinal_' + CierreAnual_idControlidCuenta).focus() }, 200);
					}
				}
			}
			, onFocusedRowChanged: function (e) {
				try {
					CodigoCuentaGlobal = e.row.key;
				} catch (e) {
					$("#gridF4PlanContableCierreAnual").dxDataGrid("instance").refresh();
				}
			},
			onRowDblClick: function (e) {
				Obtener_F4_PlanContableCierreAnual(e.key);
				cerrarModal('modal_F4_PlanContable_CierreAnual');
				//Se debe buscar el foco del siguiente campo
				if (columnaCierreAunalActiva == "1") { //Cuenta Inicial
					setTimeout(function () { $('#txtcierrenanual_detalle_StrCFinal_' + CierreAnual_idControlidCuenta).focus() }, 200);
				}
			},
			columns: [
			{
				caption: "Codigo",
				dataField: "IdCuenta"
			}, {
				caption: "Descripcion",
				dataField: "Descripcion"
			}
			//, {
			//	caption: "Precio",
			//	dataField: "Precio"
			//}
			]
		});

		$("#txtCierreAnualDescripcionCuenta").dxSelectBox({
			dataSource: new DevExpress.data.ArrayStore({
				data: Datos_F4_PlanContableCierreAnual,
				key: "IdCuenta"
			}),
			displayExpr: "Descripcion",
			valueExpr: "IdCuenta",
			value: 0,
			readOnly: true,
			placeholder: ""
		});

	});

	//Proceso que gestiona el comprobante seleccionado
	Obtener_F4_PlanContableCierreAnual = function (Codigo) {
		return SeleccionarComprobanteContable(Codigo);
	};

	function SeleccionarComprobanteContable(Codigo) {
		//columnaCierreAunalActiva 1: Cuenta Inicial
		//columnaCierreAunalActiva 2: Cuenta Final
		//columnaCierreAunalActiva 3: Cuenta Destino
		if (Datos_F4_PlanContableCierreAnual == undefined) {
			if (columnaCierreAunalActiva == 1) {
				$('#txtcierrenanual_detalle_StrCInicial_' + CierreAnual_idControlidCuenta).dxTextBox({ value: "" });
			}

			if (columnaCierreAunalActiva == 2) {
				$('#txtcierrenanual_detalle_StrCFinal_' + CierreAnual_idControlidCuenta).dxTextBox({ value: "" });
			}

			if (columnaCierreAunalActiva == 3) {
				$('#txtcierrenanual_detalle_StrCDestino_' + CierreAnual_idControlidCuenta).dxTextBox({ value: "" });
			}
			DevExpress.ui.notify("Espere unos segunos, mientras se carga el plan contable", 'error', 3000);
			return false;
		}
		fLen = Datos_F4_PlanContableCierreAnual.length;
		var CuentaExiste = false;
		for (i = 0; i < fLen; i++) {
			if (Datos_F4_PlanContableCierreAnual[i].IdCuenta == Codigo) {

				if (Datos_F4_PlanContableCierreAnual[i].CuentaMovimiento) {
					if (columnaCierreAunalActiva == 1) {
						$('#txtcierrenanual_detalle_StrCInicial_' + CierreAnual_idControlidCuenta).dxTextBox({ value: Codigo });
						setTimeout(function (e) {
							$('#txtcierrenanual_detalle_StrCFinal_cursor_' + CierreAnual_idControlidCuenta).focus();
						}, 500);
					}

					if (columnaCierreAunalActiva == 2) {
						$('#txtcierrenanual_detalle_StrCFinal_' + CierreAnual_idControlidCuenta).dxTextBox({ value: Codigo });
						setTimeout(function (e) {
							$('#txtcierrenanual_detalle_IntTipo_cursor_' + CierreAnual_idControlidCuenta).focus();
						}, 500);
					}

					if (columnaCierreAunalActiva == 3) {
						$('#txtcierrenanual_detalle_StrCDestino_' + CierreAnual_idControlidCuenta).dxTextBox({ value: Codigo });
						setTimeout(function (e) {
							$('#txtcierrenanual_detalle_IntVisible_cursor_' + CierreAnual_idControlidCuenta).focus();
						}, 500);
					}

					CuentaExiste = true;
				} else {
					//***************************************
					if (columnaCierreAunalActiva == 1) {
						$('#txtcierrenanual_detalle_StrCInicial_' + CierreAnual_idControlidCuenta).dxTextBox({ value: "" });						
					}

					if (columnaCierreAunalActiva == 2) {
						$('#txtcierrenanual_detalle_StrCFinal_' + CierreAnual_idControlidCuenta).dxTextBox({ value: "" });						
					}

					if (columnaCierreAunalActiva == 3) {
						$('#txtcierrenanual_detalle_StrCDestino_' + CierreAnual_idControlidCuenta).dxTextBox({ value: "" });						
					}
					//***************************************
					DevExpress.ui.notify("Cuenta no existe o no es de nivel de detalle", 'error', 3000);
				}
				break;
			}

		}

		if (CuentaExiste == false) {

			if (columnaCierreAunalActiva == 1) {
				$("#txtcierrenanual_detalle_StrCInicial_" + CierreAnual_idControlidCuenta).dxTextBox({ value: "" });
				$('#txtcierrenanual_detalle_StrCInicial_cursor_' + CierreAnual_idControlidCuenta).focus();
				setTimeout(function (e) {
					$('#txtcierrenanual_detalle_StrCInicial_cursor_' + CierreAnual_idControlidCuenta).focus();
				}, 500);

			}

			if (columnaCierreAunalActiva == 2) {
				$("#txtcierrenanual_detalle_StrCFinal_" + CierreAnual_idControlidCuenta).dxTextBox({ value: "" });
				$('#txtcierrenanual_detalle_StrCFinal_cursor_' + CierreAnual_idControlidCuenta).focus();
				setTimeout(function (e) {
					$('#txtcierrenanual_detalle_StrCFinal_cursor_' + CierreAnual_idControlidCuenta).focus();
				}, 500);
			}

			if (columnaCierreAunalActiva == 3) {
				$("#txtcierrenanual_detalle_StrCDestino_" + CierreAnual_idControlidCuenta).dxTextBox({ value: "" });
				$('#txtcierrenanual_detalle_StrCDestino_cursor_' + CierreAnual_idControlidCuenta).focus();
				setTimeout(function (e) {
					$('#txtcierrenanual_detalle_StrCDestino_cursor_' + CierreAnual_idControlidCuenta).focus();
				}, 500);
			}

			DevExpress.ui.notify("Cuenta no existe o no es de nivel de detalle", 'error', 3000);
			return false;
		}
		return true;
	}






});

function AbrirModalCierreAnualDetallePlanContable(control, tipo, columnaActiva) {
	columnaCierreAunalActiva = columnaActiva;
	//Asignamos el nombre del control que esta solicitando la busqueda del Cuenta
	CierreAnual_idControlidCuenta = control;

	if (event.keyCode == "115" || tipo == "Boton") {


		//Obtener_F4_PlanContableCierreAnual(0);
		abrirModal("modal_F4_PlanContable_CierreAnual");
		//Envio el foco al filtro de busqueda
		$('#txtFiltroCodigo_F4PlanContable').val("");
		var txtconId = $('#txtFiltroCodigo_F4PlanContable');
		if (txtconId.length == 0) {
			$('#gridF4PlanContableCierreAnual :input:first').attr('id', 'txtFiltroCodigo_F4PlanContable');
		}

		////*********Se agrega procedimiento para crear funciones de teclas en el grid
		$('#gridF4PlanContableCierreAnual :input:eq(1)').focus();
		$('#gridF4PlanContableCierreAnual :input:first').attr('id', 'txtFiltroCodigo_');
		$('#gridF4PlanContableCierreAnual :input:first').attr('tabindex', '1000000');
		$('#gridF4PlanContableCierreAnual :input:eq(1)').attr('tabindex', '1000001');
		$('#gridF4PlanContableCierreAnual :input:eq(1)').attr('id', 'txtFiltroDescripcion_');
		$('#txtFiltroCodigo_').attr('title', 'Para buscar por la descripción presione la tecla enter o la tecla Tab');
		$('#txtFiltroCodigo_').keydown(function (event) {
			if (event.keyCode == 39) {
				$('#txtFiltroDescripcion_').focus();
			}
			if (event.keyCode == 40) {
				$('#gridF4PlanContableCierreAnual').dxDataGrid({ focusedRowIndex: 0 });
				$('#gridF4PlanContableCierreAnual tr:eq(2)').focus();
			}
		});
		$('#txtFiltroDescripcion_').keydown(function (event) {
			if (event.keyCode == 37) {
				$('#txtFiltroCodigo_').focus();
			} if (event.keyCode == 40) {
				$('#gridF4PlanContableCierreAnual').dxDataGrid({ focusedRowIndex: 0 });
				$('#gridF4PlanContableCierreAnual tr:eq(2)').focus();
			}
		});
		$('#txtFiltroCodigo_').focus(function () {
			$('#gridF4PlanContableCierreAnual').dxDataGrid({ focusedRowIndex: -1 });
			foco_campo_actual_ = 'codigo';
		});
		$('#txtFiltroDescripcion_').focus(function () {
			$('#gridF4PlanContableCierreAnual').dxDataGrid({ focusedRowIndex: -1 });
			foco_campo_actual_ = 'descripcion';
		});

		try {
			$('#gridF4PlanContableCierreAnual').dxDataGrid("instance").clearFilter();
		} catch (e) {

		}

	}
}

//Tecla Enter Grupo
function TeclaEnterCierreAnualGrupo() {
	angular.element('#CierreAnualGestionController').scope().TeclaEnterCierreAnualGrupoCtrl(txt_hgi_CierreAnualGrupo);
}

//Tecla Enter Comprobante
function TeclaEnterCierreAnualComprobante() {
	angular.element('#CierreAnualGestionController').scope().TeclaEnterCierreAnualComprobanteCtrl(txt_hgi_CierreAnualComprobante);
}

function cierrenanual_detalle_pendiente_Por_Actualizar(index) {
	$("#txtcierrenanual_detalle_Boton_" + index).show();
	$("#txtcierrenanual_detalle_Boton_" + index).dxButton({ accessKey: "si" });
}

function cierrenanual_detalle_actualizado(index) {
	$("#txtcierrenanual_detalle_Boton_" + index).hide();
	$("#txtcierrenanual_detalle_Boton_" + index).dxButton({ accessKey: "no" });
}