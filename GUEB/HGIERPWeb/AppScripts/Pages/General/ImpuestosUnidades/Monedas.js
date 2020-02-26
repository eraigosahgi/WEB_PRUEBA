
DevExpress.localization.locale(navigator.language);

var Monedas = [];
var Agregar = false;
var Editar = false;
var Eliminar = false;
var CodigoMonedaGlobal;

Monedas_Storage = [];
AlmacenMonedas = new DevExpress.data.ArrayStore({
	key: "StrIdMoneda",
	data: Monedas_Storage
});

CambiosMoneda_Storage = [];
AlmacenCambiosMoneda = new DevExpress.data.ArrayStore({
	key: "DatFecha",
	data: CambiosMoneda_Storage
});


app.controller('ConsultaMonedasController', function ConsultaMonedasController($scope, $rootScope, $location, SrvComboTabla, SrvMonedas) {

	//Se definen titulos para la pagina y su ubicación
	$('#lbltituloPagina').text("Maestro de Monedas");
	$('#lblRutaPagina').text("Monedas");

	Maestro_Monedas_Obtener();

	function Maestro_Monedas_Obtener() {
		Monedas_Storage = [];
		AlmacenMonedas = new DevExpress.data.ArrayStore({
			key: "StrIdMoneda",
			data: Monedas_Storage
		});
		SrvMonedas.Obtener().then(function (response) {
			$rootScope.consultarMonedas(response);
		});
	}
	$scope.CodigoMoneda;
	//Consultar Monedas
	$rootScope.consultarMonedas = function (data) {

		Agregar = data.Ingresar;
		Editar = data.Editar;
		Eliminar = data.Eliminar;

		data = data.Datos;
		Monedas = data;
		$rootScope.cargarMonedas(Monedas);
		$("#gridMonedas").dxDataGrid({
			dataSource: {
				store: AlmacenMonedas,
				reshapeOnPush: true
			},
			"export": {
				enabled: true,
				fileName: "Monedas",
				id: "BtnExportar",
				allowExportSelectedData: false
			},
			rowAlternationEnabled: true,
			showRowLines: true,
			showColumnLines: true,
			showBorders: true,
			focusedRowEnabled: true,
			keyExpr: "StrIdMoneda",
			filterRow: {
				visible: true,
				applyFilter: "auto"
			},
			headerFilter: {
				visible: true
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
			onContentReady: function (e) {

			},
			onToolbarPreparing: function (e) {
				var dataGrid = e.component;

				e.toolbarOptions.items.unshift({

					location: "after",
					widget: "dxButton",
					options: {
						icon: "refresh",
						onClick: function () {
							Maestro_Monedas_Obtener();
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
							abrirModal('modal_Monedas');
							$rootScope.nuevaMoneda();
						}
					}
				})
			},
			onFocusedRowChanged: function (e) {
				try {
					CodigoMonedaGlobal = e.row.key;
				} catch (e) {
					$("#gridMonedas").dxDataGrid("instance").refresh();
				}
			},
			columns: [
			{
				caption: "Gestión",
				width: "auto",
				cellTemplate: function (container, options) {

					//Agregar = options.data.Permiso.Ingresar;

					Editar = (Editar == true || Editar == "visibility") ? "visibility" : "hidden";
					Eliminar = (Eliminar == true || Eliminar == "visibility") ? "visibility" : "hidden";

					$("<div>")
						.append(
							$("<a style='display: inline-block;  margin-right:10px; visibility:" + Editar + " '  title='Editar' class='dx-link dx-link-edit dx-icon-edit' ></a>&nbsp;&nbsp; ").dxButton({
								onClick: function () {
									abrirModal('modal_Monedas');
									$rootScope.editarMoneda(options.data);
									CargarCambiosMoneda(options.data.CambiosMoneda);
								}
							}).removeClass("dx-button dx-button-normal dx-widget")
					)
					.append(
							$("<a style='display: inline-block; visibility:" + Eliminar + "' class='dx-link dx-link-delete dx-icon-trash'></a>&nbsp;&nbsp;").dxButton({
								onClick: function () {
									//Eliminar
									LoadSwalConfirm('error', 'Proceso', '¿Desea eliminar el registro ' + options.data.StrIdMoneda + '?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.EliminarMoneda, options.data.StrIdMoneda);
								}
							}).removeClass("dx-button dx-button-normal dx-widget")
					)
						.append($(""))
						.appendTo(container);
				}
			},

			{
				dataField: "StrIdMoneda",
				caption: "Moneda",
				dataType: "string"
			}, {
				caption: "Descripción",
				dataField: "StrDescripcion",
				dataType: "string"
			}, {
				caption: "Código ISO",
				dataField: "StrCodigoMonedaIso",
				dataType: "string"
			},
			{
				caption: "Fecha",
				dataField: "DatCambioMoneda",
				dataType: "date",
				format: "yyyy-MM-dd"
			},
			{
				caption: "Valor",
				dataField: "IntCambioMoneda",
				dataType: "number",
				format: "currency",
				alignment: "right",
			}]
		});
		$("#gridMonedas").dxDataGrid("instance").refresh();

	}

	// Carga la grid del formulario con los detalles del objeto
	CargarCambiosMoneda = function (data) {

		AlmacenCambiosMoneda = new DevExpress.data.ArrayStore({
			key: "DatFecha",
			data: data
		});

		$("#gridMonedaCambio").dxDataGrid({
			dataSource: {
				store: AlmacenCambiosMoneda,
				reshapeOnPush: true
			},
			
			rowAlternationEnabled: true,
			showRowLines: true,
			showColumnLines: true,
			showBorders: true,
			focusedRowEnabled: true,
			keyExpr: "DatCambioMoneda",

			scrolling: {
				mode: "virtual"
			},
			
			onFocusedRowChanged: function (e) {
				try {
					CodigoMonedaGlobal = e.row.key;
				} catch (e) {
					$("#gridMonedaCambio").dxDataGrid("instance").refresh();
				}
			},
			columns: [
			{
				dataField: "StrMoneda",
				caption: "Moneda",
				dataType: "string",
				//visible: false
			},
			{
				caption: "Fecha",
				dataField: "DatFecha",
				dataType: "date",
				format: "yyyy-MM-dd"
			},
			{
				caption: "Valor",
				dataField: "IntCambio",
				dataType: "number",
				format: "currency",
				alignment: "right",
			},
			/*
			{
				caption: "Valor",
				dataField: "IntCambio",
				width: "11%",
				allowFiltering: false,
				allowSorting: false,
				cellTemplate: function (container, options) {
					if (configuracion_transaccion_documento.det_capturar_valor_unitario) {
						Documento_Indice++;
					}
					$('<div id="txtDocumento_Detalle_ValorUnitario_' + consecutivoProducto + '"></div>').dxNumberBox({
						value: options.data.IntValorUnitario,
						name: "txtDocumento_Detalle_ValorUnitario_" + consecutivoProducto,
						disabled: !data.habilitar_documento,
						inputAttr: {
							id: "txtDocumento_Detalle_ValorUnitario_cursor_" + consecutivoProducto,
							style: "width: 100%; text-align:right;",
						},

						tabIndex: Documento_Indice,
						format: {
							type: "fixedPoint",
							precision: parametro_g_valor_d
						},
						onFocusOut: function (data) {
							if (options.value != data.component._parsedValue) {
								detalle = options.data;
								detalle.IntValorUnitario = data.component._parsedValue;
								options.value = data.component._parsedValue;
								Detalle_Pendiente_Por_Actualizar(options.row.rowIndex + 1);
							}
						},
						onKeyDown: function (data) {
							if (data.event.key == "Enter") {
								//% descuento
								if (!configuracion_transaccion_documento.det_capturar_valordesc && !configuracion_transaccion_documento.det_capturar_pordesc) {
									if (options.data.IdSeguridad == "" || options.data.IdSeguridad == undefined) {
										detalle = options.data;
										detalle.IntValorUnitario = data.component._parsedValue;
										GuardarDocumentoDetalle(detalle);
										$("#txtDocumento_Detalle_Boton_" + (options.row.rowIndex + 1)).hide();
									} else {
										var datos = $("#txtDocumento_Detalle_Boton_" + (options.row.rowIndex + 1));
										if (datos[0].accessKey == "si") {
											detalle = options.data;
											detalle.IntValorUnitario = data.component._parsedValue;
											ActualizarDocumentoDetalle(detalle, (options.row.rowIndex + 1));
										}
									}
								}
							}
						}

						//****************************************************
					}).dxValidator({
						validationGroup: "ValidarGestionDocumentoDetalle_" + consecutivoProducto,
						validationRules: [{
							type: "numeric",
							message: "El campo debe ser numerico"
						}, {
							type: "range",
							min: configuracion_transaccion_documento.det_cantidad_minima,
							message: "El valor minimo debe ser cero "
						}]
					}).appendTo(container);
				},
				

			}*/]
		});
		$("#gridMonedas").dxDataGrid("instance").refresh();

	};

	//Eliminar Moneda
	$rootScope.EliminarMoneda = function (codigo) {
		SrvMonedas.Eliminar(codigo).then(function (data) {
			AlmacenMonedas.push([{
				type: "remove",
				key: codigo
			}]);

			$("#gridMonedas").dxDataGrid("instance").refresh();
		});
	}
	//Boton actualizar
	$("#BtnActualizarMoneda").dxButton({
		icon: "refresh",
		onClick: function (e) {
			Maestro_Monedas_Obtener();
		}
	});
	//Carga los Datos al array
	$rootScope.cargarMonedas = function (data) {
		if (data != "") {
			data.forEach(function (d) {
				Monedas_Storage = d;
				AlmacenMonedas.push([{ type: "insert", data: Monedas_Storage }]);
			});
		}
	}

});

//Controlador de gestión
app.controller('GestionMonedasController', function GestionMonedasController($scope, $rootScope, $location, SrvComboTabla, SrvMonedas) {


	var Datos_StrIdMoneda,
		Datos_StrDescripcion,
		Datos_StrCodigoMonedaIso,
		Proceso = "Nuevo";

	var ValidarGestionMonedas = "ValidarGestionMonedas";
	$("#summary_monedas").dxValidationSummary(
	{
		validationGroup: ValidarGestionMonedas
	});

	$("#txtMoneda_Id").dxTextBox({
		tabIndex: 0,
		accessKey: "StrIdMoneda",
		onValueChanged: function (data) {
			Datos_StrIdMoneda = data.value;
		}
	}).dxValidator({
		validationGroup: ValidarGestionMonedas,
		validationRules: [{
			type: "required",
			message: "Ingrese el campo código"
		}, {
			type: "stringLength",
			max: 50,
			min: 1,
			message: "El campo código no permite más 50 caracteres"
		}]
	});

	$("#txtMoneda_Descripcion").dxTextBox({
		tabIndex: 1,
		onValueChanged: function (data) {
			Datos_StrDescripcion = data.value;
		}
	}).dxValidator({
		validationGroup: ValidarGestionMonedas,
		validationRules: [{
			type: "required",
			message: "Ingrese el campo descripción"
		}, {
			type: "stringLength",
			max: 50,
			min: 0,
			message: "El campo descripción no permite más 50 caracteres"
		}]
	});
	
	//Monedas ISO
	SrvComboTabla.ObtenerFiltro({
		Nombre: 'MonedasISO',
		urlapi: '/api/Monedas/ConsultarISO?valida_permiso=false',
		ValidarVacio: true,
		index: 2,
		LargoCodigo: 3,
		LargoTexto: 9,
		Grupo_Validacion: "ValidarGestionMonedas"
	}
	).then(function (Datos) {
		$scope.txtMoneda_CodigoFE_ISO = Datos;
	});

	//Botón guardar
	$("#BtnGuardarMoneda").dxButton({
		tabIndex: 3,
		icon: 'save',
		text: "Guardar",
		type: "default",
		validationGroup: ValidarGestionMonedas,
		onClick: function (e) {
			var result = e.validationGroup.validate();
			if (result.isValid) {
				GuardarMoneda();
			}
		}

	});

	//Guardar Moneda
	function GuardarMoneda() {
		//Nuevo
		if (Proceso == "Nuevo") {

			var ObjMonedas = ({
				StrIdMoneda: Datos_StrIdMoneda,
				StrDescripcion: Datos_StrDescripcion,
				StrCodigoMonedaIso: txt_hgi_MonedasISO
			});

			SrvMonedas.Guardar(ObjMonedas).then(function (data) {
				data = data.Datos;
				var NuevaMoneda = [{
					StrIdMoneda: data.StrIdMoneda,
					StrDescripcion: data.StrDescripcion,
					StrCodigoMonedaIso: data.StrCodigoMonedaIso,
				}];
				CodigoMonedaGlobal = data.StrIdMoneda;
				$rootScope.cargarMonedas(NuevaMoneda);
				FocoRegistro(data.StrIdMoneda);
				$("#gridMonedas").dxDataGrid("instance").refresh();
				$("#gridMonedas").dxDataGrid("instance").focus();
				LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
				//Cierro la vista modal
				cerrarModal('modal_Monedas');
			}, function (response) {
				$('#txtStrIdMoneda').focus();
			});
		}
		//Editar
		if (Proceso == "Editar") {

			var ObjMonedas = ({
				StrIdMoneda: Datos_StrIdMoneda,
				StrDescripcion: Datos_StrDescripcion,
				StrCodigoMonedaIso: txt_hgi_MonedasISO
			});

			SrvMonedas.Editar(ObjMonedas, CodigoMonedaGlobal).then(function (data) {
				data = data.Datos;
				var MonedaActualizada = {
					StrIdMoneda: data.StrIdMoneda,
					StrDescripcion: data.StrDescripcion,
					StrCodigoMonedaIso: data.StrCodigoMonedaIso
				};

				//Validamos si cambió la clave primaria del maestro
				if (data.StrIdMoneda != CodigoMonedaGlobal) {

					//Eliminar
					AlmacenMonedas.push([{
						type: "remove",
						key: CodigoMonedaGlobal
					}]);
					//Se carga nuevamente el registro actualizado			
					$rootScope.cargarMonedas([MonedaActualizada]);
				} else {
					//Si cambió datos realiza update
					AlmacenMonedas.push([{
						type: "update",
						key: CodigoMonedaGlobal,
						data: MonedaActualizada
					}]);
				}
				CodigoMonedaGlobal = data.StrIdMoneda;
				limpiarMoneda();
				FocoRegistro(data.StrIdMoneda);
				$("#gridMonedas").dxDataGrid("instance").refresh();
				$("#gridMonedas").dxDataGrid("instance").focus();
				LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
				//Cierro la vista modal				
				cerrarModal('modal_Monedas');
			}, function (response) {
				$('#txtStrIdMoneda').focus();
			});
		}

	}


	function FocoRegistro(registro) {
		setTimeout(function () {
			$("#gridMonedas").dxDataGrid({ focusedRowKey: registro });
		}, 500);
	}



	//Nuevo
	$rootScope.nuevaMoneda = function () {
		$("#txtMoneda_Id").dxTextBox({ value: "" });
		$("#txtMoneda_Descripcion").dxTextBox({ value: "" });
		Set_MonedasISO("");
		Proceso = "Nuevo";
		$('input[accesskey="StrIdMoneda"]').attr('id', 'txtStrIdMoneda');
		setTimeout(function () {
			$('#txtStrIdMoneda').focus();
		}, 500);
	}
	//Editar
	$rootScope.editarMoneda = function (data) {
		CodigoMonedaGlobal = data.StrIdMoneda;
		$("#txtMoneda_Id").dxTextBox({ value: data.StrIdMoneda });
		$("#txtMoneda_Descripcion").dxTextBox({ value: data.StrDescripcion });
		Set_MonedasISO(data.StrCodigoMonedaIso);
		Proceso = "Editar";
		$('input[accesskey="StrIdMoneda"]').attr('id', 'txtStrIdMoneda');
		setTimeout(function () {
			$('#txtStrIdMoneda').focus();
		}, 100);
	}

	limpiarMoneda = function () {
		$("#txtMoneda_Id").dxTextBox({ value: "" });
		$("#txtMoneda_Descripcion").dxTextBox({ value: "" });
		$("#txtMoneda_Codigo_ISO").dxTextBox({ value: "" });
		Proceso = "Nuevo";
		$('.validation-summary-errors').remove();
	}

	$("#BtnCancelarMoneda").dxButton({
		tabIndex: 4,
		icon: "close",
		text: "Cerrar",
		type: "normal",
		onClick: function (e) {
		}
	});

	document.addEventListener('keyup', function (evt) {
		//Validamos tecla F2 para actualizar
		if (evt.key == 'F2' && Editar == "visibility") {
			//Validamos si la clave primaria del maestro esta llena
			if (CodigoMonedaGlobal != undefined && CodigoMonedaGlobal != "") {
				AlmacenMonedas.byKey(CodigoMonedaGlobal)
					.done(function (data) {
						abrirModal('modal_Monedas');
						$rootScope.editarMoneda(CodigoMonedaGlobal, data.StrDescripcion, data.StrCodigoMonedaIso);
					})
					.fail(function (error) {
						console.log(error);
					});
			}
		}
	});



});