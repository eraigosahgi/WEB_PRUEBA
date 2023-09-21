
//DevExpress.localization.locale(navigator.language);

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

var CambioMonedas_NuevaMoneda = {
	"StrMoneda": "0",
	"DatFecha": "",
	"IntCambio": ""
}

var CambioMoneda_Indice = 100;
app.controller('ConsultaMonedasController', function ConsultaMonedasController($scope, $rootScope, $location, SrvComboTabla, SrvMonedas) {

	$rootScope.Maestro_Monedas_Obtener = function () {
		$("#gridMonedas").dxDataGrid({});
		Monedas_Storage = [];
		AlmacenMonedas = new DevExpress.data.ArrayStore({
			key: "StrIdMoneda",
			data: Monedas_Storage,
			onPush: function (changes) {
				$("#gridMonedas").dxDataGrid("instance").refresh();
			},
		});
		SrvMonedas.Obtener().then(function (response) {
			$rootScope.consultarMonedas(response);
		});
	}

	$rootScope.Maestro_Monedas_Obtener();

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
				reshapeOnPush: true,
				pushAggregationTimeout: 100,
			},
			"export": {
				enabled: true,
				fileName: "Monedas",
				id: "BtnExportar",
				allowExportSelectedData: false, texts: { exportAll: "Exportar a Excel" }
			},
			rowAlternationEnabled: true,
			showRowLines: true,
			showColumnLines: true,
			showBorders: true,
			focusedRowEnabled: true,
			key: ["StrIdMoneda"],
			filterRow: {
				visible: true,
				applyFilter: "auto"
			},
			headerFilter: {
				visible: true
			},
			paging: {
				pageSize: 20
			},
			pager: {
				showPageSizeSelector: true,
				allowedPageSizes: [15, 20, 25],
				showInfo: true
			},
			columnChooser: {
				enabled: true,
				mode: "select",
				title: "Selector de columnas"
			},
			onContentReady: function (e) { },
			onToolbarPreparing: function (e) {
				var dataGrid = e.component;

				e.toolbarOptions.items.unshift({
					location: "after",
					widget: "dxButton",
					options: {
						icon: "refresh", elementAttr: { title: "Actualizar" },
						onClick: function () {
							$rootScope.Maestro_Monedas_Obtener();
						}
					}
				},
				{
					location: "after",
					widget: "dxButton",
					visible: Agregar,
					options: {
						icon: "add", elementAttr: { title: "Nuevo" },
						onClick: function () {
							MonedasIrAGestion();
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
			}, onCellPrepared: function (options) {
				var fieldData = options.value,
					fieldHtml = "";
				try {

					if (options.column.dataField == "IntCambioMoneda") {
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

					Editar = (Editar == true || Editar == "visibility") ? "visibility" : "hidden";
					Eliminar = (Eliminar == true || Eliminar == "visibility") ? "visibility" : "hidden";

					$("<div>")
						.append(
							$("<a style='display: inline-block; text-decoration: none;  margin-right:10px; visibility:" + Editar + " '  title='Editar' class='dx-link dx-link-edit dx-icon-edit' ></a>&nbsp;&nbsp; ").dxButton({
								elementAttr: { title: "Editar" },
								onClick: function () {
									MonedasIrAGestion();

									try {
										if (txt_Error_hgi_MonedasISO != "") {
											$("#lbl_MonedasISO_Error_Serial_Factura").text(txt_Error_hgi_MonedasISO);
										}
									} catch (e) {
										$("#lbl_MonedasISO_Error_Serial_Factura").text(txt_Error_hgi_MonedasISO);
									}

									$rootScope.editarMoneda(options.data);
									$rootScope.CargarCambiosMoneda(options.data.CambiosMoneda);
									CambioMonedas_NuevaMoneda.StrMoneda = options.data.StrIdMoneda;
									AlmacenCambiosMoneda.push([{ type: "insert", data: CambioMonedas_NuevaMoneda }]);
									$("#tabs_CambioMonedas_Cambio").removeClass("active");
									$("#tabs_CambioMonedas_content_Cambio").removeClass("active");

									$("#tabs_CambioMonedas_General").addClass("active");
									$("#tabs_CambioMonedas_content_General").addClass("active");
									$('#tabs_CambioMonedas_General').click();
								}
							}).removeClass("dx-button dx-button-normal dx-widget")
					)
					.append(
							$("<a style='display: inline-block; text-decoration: none; visibility:" + Eliminar + "' class='dx-link dx-link-delete dx-icon-trash'></a>&nbsp;&nbsp;").dxButton({
								elementAttr: { title: "Eliminar" },
								onClick: function () {
									//Eliminar
									LoadSwalConfirm('error', 'Proceso', '¿Desea eliminar el registro ' + options.data.StrIdMoneda + '?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.EliminarMoneda, options.data.StrIdMoneda);
								}
							}).removeClass("dx-button dx-button-normal dx-widget")
					).append($("")).appendTo(container);
				}
			},
			{
				caption: "Moneda",
				dataField: "StrIdMoneda",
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
			}]
		});
	}

	//Eliminar Moneda
	$rootScope.EliminarMoneda = function (codigo) {
		SrvMonedas.Eliminar(codigo).then(function (data) {
			AlmacenMonedas.push([{
				type: "remove",
				key: codigo
			}]);
		});
	}

	//Boton actualizar
	$("#BtnActualizarMoneda").dxButton({
		icon: "refresh", elementAttr: { title: "Actualizar" },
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
app.controller('GestionMonedasController', function GestionMonedasController($scope, $rootScope, $location, SrvComboTabla, SrvListaGenerica, SrvMonedas) {


	var Datos_Moneda_StrIdMoneda,
		Datos_Moneda_StrDescripcion,
		Datos_Moneda_StrCodigoMonedaIso,
		Proceso = "Nuevo";

	var ValidarGestionMonedas = "ValidarGestionMonedas";
	$("#summary_monedas").dxValidationSummary(
	{
		validationGroup: ValidarGestionMonedas
	});

    // Código
	$("#txtMoneda_Id").dxTextBox({
		tabIndex: 23101450,
		name: "controlCodigo",
		accessKey: "StrIdMoneda",
		onValueChanged: function (data) {
			Datos_Moneda_StrIdMoneda = data.value;
		}, onFocusOut: function (data) {
			if (Proceso == "Nuevo") {
				MaestroExiste(AlmacenMonedas, "StrIdMoneda", "StrDescripcion", data.component._changedValue);
			}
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

    // Descripción
	$("#txtMoneda_Descripcion").dxTextBox({
		tabIndex: 23101451,
		onValueChanged: function (data) {
			Datos_Moneda_StrDescripcion = data.value;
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
    SrvListaGenerica.ObtenerFiltro({
        Titulo: "Monedas",
        Nombre: 'MonedasISO',
		urlapi: '/api/FEListasApi/ConsultarListaNew?codigo_lista=7',
		ValidarVacio: true,
		index: 23101452,
		LargoCodigo: 3,
		LargoTexto: 9,
		Campo_Codigo: "CodigoItem",
		Campo_Descripcion: "DescripcionItem",
		Grupo_Validacion: "ValidarGestionMonedas"
	}
	).then(function (Datos) {
		$scope.txtMoneda_CodigoFE_ISO = Datos;
	});

	//Botón guardar
	$("#BtnGuardarMoneda").dxButton({
		tabIndex: 23101453,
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
				StrIdMoneda: Datos_Moneda_StrIdMoneda,
				StrDescripcion: Datos_Moneda_StrDescripcion,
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

				LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
				MonedasIrAConsulta();
			}, function (response) {
				$('#txtStrIdMoneda').focus();
			});
		}
		//Editar
		if (Proceso == "Editar") {

			var ObjMonedas = ({
				StrIdMoneda: Datos_Moneda_StrIdMoneda,
				StrDescripcion: Datos_Moneda_StrDescripcion,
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

				LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
				MonedasIrAConsulta();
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
			//Enviamos el foco a la descripción del registro
			$('input[name="controlCodigo"]').focus();
		}, 500);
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
				AlmacenMonedas.byKey(CodigoMonedaGlobal).done(function (data) {
					MonedasIrAGestion();

					try {
						if (txt_Error_hgi_MonedasISO != "") {
							$("#lbl_MonedasISO_Error_Serial_Factura").text(txt_Error_hgi_MonedasISO);
						}
					} catch (e) {
						$("#lbl_MonedasISO_Error_Serial_Factura").text(txt_Error_hgi_MonedasISO);
					}

					$rootScope.editarMoneda(data);
					$rootScope.CargarCambiosMoneda(data.CambiosMoneda);
					CambioMonedas_NuevaMoneda.StrMoneda = data.StrIdMoneda;
					AlmacenCambiosMoneda.push([{ type: "insert", data: CambioMonedas_NuevaMoneda }]);
					$("#tabs_CambioMonedas_Cambio").removeClass("active");
					$("#tabs_CambioMonedas_content_Cambio").removeClass("active");

					$("#tabs_CambioMonedas_General").addClass("active");
					$("#tabs_CambioMonedas_content_General").addClass("active");
					$('#tabs_CambioMonedas_General').click();

				}).fail(function (error) {
					console.log(error);
				});
			}
		}
	});



	// Carga la grid del formulario con los detalles del objeto
	$rootScope.CargarCambiosMoneda = function (data) {

		AlmacenCambiosMoneda = new DevExpress.data.ArrayStore({
			key: "DatFecha",
			data: data,
			onPush: function (changes) {
			    $("#gridMonedaCambio").dxDataGrid("instance").refresh();
			},
		});

		$("#gridMonedaCambio").dxDataGrid({
			dataSource: {
				store: AlmacenCambiosMoneda,
				reshapeOnPush: true,
				pushAggregationTimeout: 100,
			},
			rowAlternationEnabled: true,
			showRowLines: true,
			showColumnLines: true,
			showBorders: true,
			focusedRowEnabled: true,
			keyExpr: "DatCambioMoneda",
			paging: {
			    pageSize: 10,
			},
			pager: {
			    visible: true,
			    allowedPageSizes: [5, 10, 'all'],
			    showPageSizeSelector: true,
			    showInfo: true,
			    showNavigationButtons: true,
			},
			onContentReady: function (e) {

				$("input[type=text]").focus(function () {
					this.select();
				});
				//Texto seleccionado al tener Foco
				$("input[type=number]").focus(function () {
					this.select();
				});
				$('#gridMonedaCambio tr td').keydown(function (data) {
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
			},
			allowColumnResizing: true,
			onFocusedCellChanging: function (e) {
				e.isHighlighted = true;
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
					caption: "Gestión",
					width: "10%",
					alignment: "center",
					cellTemplate: function (container, options) {
						Eliminar = (options.key != "") ? "visibility" : "hidden";
						$("<div>")
						.append(
								$("<a style='display: inline-block; text-decoration: none; margin-top:10px; text-align:center; visibility:" + Eliminar + "' class='dx-link dx-link-delete dx-icon-trash'></a>").dxButton({
									onClick: function () {
										//Eliminar
										LoadSwalConfirm('error', 'Proceso', '¿Desea eliminar el registro el registro seleccionado?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', EliminarCambiodeMoneda, options.data);
									}
								}).removeClass("dx-button dx-button-normal dx-widget")
						)
							.append($(""))
							.appendTo(container);
					}
				},

			{
				dataField: "StrMoneda",
				caption: "Moneda",
				dataType: "string",
				visible: false
			},
			{
				caption: "Fecha",
				dataField: "DatFecha",

				cellTemplate: function (container, options) {
					CambioMoneda_Indice++;
					$('<div id="txtCambioMoneda_Fecha_' + (options.row.rowIndex + 1) + '"></div>').dxDateBox({
						value: options.data.DatFecha,
						name: "txtCambioMoneda_Fecha_" + (options.row.rowIndex + 1),
						inputAttr: {
							id: "txtCambioMoneda_Fecha_cursor_" + (options.row.rowIndex + 1),
						},

						tabIndex: CambioMoneda_Indice,
						displayFormat: "yyyy-MM-dd",
						onFocusOut: function (data) {
							if (data.component._changedValue != undefined) {
								if (options.value != new Date(data.component._changedValue).toDateString()) {
									detalle = options.data;
									detalle.DatFecha = data.component._changedValue;
									options.value = data.component._changedValue;
									Cambio_Moneda_Pendiente_Por_Actualizar((options.row.rowIndex + 1));
								}
							}
						},
					}).dxValidator({
						validationGroup: "ValidarCambioMonedas_" + (options.row.rowIndex + 1),
					}).appendTo(container);
				},


			},

			{
				caption: "Valor",
				dataField: "IntCambio",

				cellTemplate: function (container, options) {
					CambioMoneda_Indice++;
					$('<div id="txtCambioMoneda_Valor_' + (options.row.rowIndex + 1) + '"></div>').dxNumberBox({
						value: options.data.IntCambio,
						name: "txtCambioMoneda_Valor_" + (options.row.rowIndex + 1),
						inputAttr: {
							id: "txtCambioMoneda_Valor_cursor_" + (options.row.rowIndex + 1),
							style: "width: 100%; text-align:right;",
						},

						tabIndex: CambioMoneda_Indice,
						format: {
							type: "fixedPoint",
							precision: ptro_gen_valor_decimales_d
						},
						onFocusOut: function (data) {
							if (options.value != data.component._parsedValue) {
								var Fecha_Actual = options.key;
								detalle = options.data;
								detalle.IntCambio = data.component._parsedValue;
								options.value = data.component._parsedValue;
								Cambio_Moneda_Pendiente_Por_Actualizar((options.row.rowIndex + 1));
							}
						},
						onKeyDown: function (data) {
							if (data.event.key == "Enter") {
								var Fecha_Actual = options.key;
								if (options.value != data.component._parsedValue) {

									detalle = options.data;
									detalle.IntCambio = data.component._parsedValue;
									options.value = data.component._parsedValue;

									if (Fecha_Actual == "") {
										InsertarNuevoCambiodeMoneda(detalle);
									} else {
										ActualizarDatos(Fecha_Actual, detalle);
									}
									$("#txtCambio_Moneda_Boton_" + ((options.row.rowIndex + 1))).hide();
								} else {
									var datos = $("#txtCambio_Moneda_Boton_" + (options.row.rowIndex + 1));
									if (datos[0].accessKey == "si") {
										ActualizarDatos(Fecha_Actual, detalle);
									}
								}
							}
						}
						//****************************************************
					}).dxValidator({
						validationGroup: "ValidarCambioMonedas_" + (options.row.rowIndex + 1),
						validationRules: [{
							type: "numeric",
							message: "El campo debe ser numerico"
						}, {
							type: "range",
							min: 0,
							message: "El valor minimo debe ser cero "
						}]
					}).appendTo(container);
				},


			}, {
				width: "10%",
				cellTemplate: function (container, options) {
					$("<div id='txtCambio_Moneda_Boton_" + (options.row.rowIndex + 1) + "' style='display:none;'></div>").dxButton({
						icon: "check",
						type: "success",
						name: "txtCambio_Moneda_Boton_" + (options.row.rowIndex + 1),
						id: "txtCambio_Moneda_Boton_" + (options.row.rowIndex + 1),
						validationGroup: "ValidarCambioMonedas_" + (options.row.rowIndex + 1),
						inputAttr: {
							id: "txtCambio_Moneda_Boton_cursor_" + (options.row.rowIndex + 1),
							style: "width: 100%; text-align:center;",
						},
						accessKey: "No",
						onClick: function (e) {
							var result = e.validationGroup.validate();
							if (result.isValid) {
								var Fecha_Actual = options.key;
								detalle = options.data;

								if (Fecha_Actual == "") {
									InsertarNuevoCambiodeMoneda(detalle);
								} else {
									ActualizarDatos(Fecha_Actual, detalle);
								}
								$("#txtCambio_Moneda_Boton_" + ((options.row.rowIndex + 1))).hide();
							} else {
								DevExpress.ui.notify("Datos invalidos", 'error', 3000);
							}
						},
						onContentReady: function (e) {

							setTimeout(function () {
								$("#txtCambio_Moneda_Boton_" + ((options.row.rowIndex + 1))).hide();
							}
							, 200);

						}
					}).appendTo(container);
				},

			}]
		});

		$("#gridMonedaCambio").dxDataGrid("instance").refresh();

	};



	//Actualiza el cambio de moneda
	function ActualizarDatos(fecha, datos) {

		var detalle = {
			"StrMoneda": datos.StrMoneda,
			"DatFecha": datos.DatFecha,
			"IntCambio": datos.IntCambio
		}

		SrvMonedas.EditarCambioMoneda(fecha, detalle).then(function (data) {
			$rootScope.Maestro_Monedas_Obtener();
			LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
		}, function (response) {
			//Si falla por alguna razón (Duplicado)			
			$rootScope.Maestro_Monedas_Obtener();
			CambioMonedas_NuevaMoneda.StrMoneda = detalle.StrMoneda;
			$("#gridMonedaCambio").dxDataGrid("instance").refresh();
			AlmacenCambiosMoneda.push([{ type: "insert", data: CambioMonedas_NuevaMoneda }]);
		});
	}

	//Guardar un nuevo registro en cambio de moneda
	function InsertarNuevoCambiodeMoneda(datos) {

		var detalle = {
			"StrMoneda": datos.StrMoneda,
			"DatFecha": datos.DatFecha,
			"IntCambio": datos.IntCambio
		}
		var registro_pendiente = datos.DatFecha;
		SrvMonedas.GuardarCambioMoneda(detalle).then(function (data) {
			$("#gridMonedaCambio").dxDataGrid("instance").refresh();
			CambioMonedas_NuevaMoneda.StrMoneda = data.Datos.StrMoneda;
			AlmacenCambiosMoneda.push([{ type: "insert", data: CambioMonedas_NuevaMoneda }]);
			$rootScope.Maestro_Monedas_Obtener();
			LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
		}, function (response) {
			//Si falla por alguna razón (Duplicado)			
			$rootScope.Maestro_Monedas_Obtener();
			$("#gridMonedaCambio").dxDataGrid("instance").refresh();
			CambioMonedas_NuevaMoneda.StrMoneda = detalle.StrMoneda;
			AlmacenCambiosMoneda.push([{ type: "insert", data: CambioMonedas_NuevaMoneda }]);
		});
	}


	function EliminarCambiodeMoneda(datos) {

		SrvMonedas.EliminarCambioMoneda(datos.DatFecha, datos.StrMoneda).then(function (data) {
			AlmacenCambiosMoneda.push([{
				type: "remove",
				key: data.Datos.DatFecha
			}]);
			$rootScope.Maestro_Monedas_Obtener();
		});
	}





});

//Gestionar consulta y edición
function MonedasIrAConsulta() {
	$("#PnlGridMonedas").show();
	$("#PnlGestionMonedas").hide();
}

function MonedasIrAGestion() {
	$("#PnlGridMonedas").hide();
	$("#PnlGestionMonedas").show();
}

function Cambio_Moneda_Pendiente_Por_Actualizar(index) {
	$("#txtCambio_Moneda_Boton_" + index).show();
	$("#txtCambio_Moneda_Boton_" + index).dxButton({ accessKey: "si" });
}

function Cambio_Moneda_actualizado(index) {
	$("#txtCambio_Moneda_Boton_" + index).hide();
	$("#txtCambio_Moneda_Boton_" + index).dxButton({ accessKey: "no" });
}