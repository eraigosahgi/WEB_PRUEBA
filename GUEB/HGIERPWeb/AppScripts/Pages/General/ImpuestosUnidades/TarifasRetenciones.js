//DevExpress.localization.locale(navigator.language);

var TarifasRetenciones = [];
var Agregar = false;
var Editar = false;
var Eliminar = false;
var CodigoTarifasRetencionGlobal;

TarifasRetenciones_Storage = [];
AlmacenTarifasRetenciones = new DevExpress.data.ArrayStore({
	key: "IntIdRetencion",
	data: TarifasRetenciones_Storage
});

var
Datos_TarifaRetencion_IntIdRetencion,
Datos_TarifaRetencion_StrDescripcion,
Datos_TarifaRetencion_IntBase=0,
Datos_TarifaRetencion_IntPorcentaje=0,
Datos_TarifaRetencion_IntPorcentajePn=0,
Datos_TarifaRetencion_IntBaseIca=0,
Datos_TarifaRetencion_IntPorcentajeIca=0,
Proceso = "Nuevo";

app.controller('ConsultaTarifasRetencionesController', function ConsultaTarifasRetencionesController($scope, $rootScope, $location, SrvTarifasRetenciones) {

	//Se definen titulos para la pagina y su ubicación
	$('#lbltituloPagina').text("Maestro de Retenciones");
	$('#lblRutaPagina').text("Retenciones");

	Maestro_TarifasRetenciones_Obtener();

	function Maestro_TarifasRetenciones_Obtener() {
		TarifasRetenciones_Storage = [];
		AlmacenTarifasRetenciones = new DevExpress.data.ArrayStore({
			key: "IntIdRetencion",
			data: TarifasRetenciones_Storage
		});
		SrvTarifasRetenciones.Obtener().then(function (response) {
			$rootScope.consultarTarifasRetenciones(response);
		});
	}

	$scope.CodigoTarifasRetencion;

	//Consultar TarifasRetenciones
	$rootScope.consultarTarifasRetenciones = function (data) {

		Agregar = data.Ingresar;
		Editar = data.Editar;
		Eliminar = data.Eliminar;

		data = data.Datos;
		TarifasRetenciones = data;
		$rootScope.cargarTarifasRetenciones(TarifasRetenciones);
		$("#gridTarifasRetenciones").dxDataGrid({
			dataSource: {
				store: AlmacenTarifasRetenciones,
				reshapeOnPush: true
			},
			"export": {
				enabled: true,
				fileName: "TarifasRetenciones",
				id: "BtnExportar",
				allowExportSelectedData: false, texts: { exportAll: "Exportar a Excel"}
			},
			rowAlternationEnabled: true,
			showRowLines: true,
			showColumnLines: true,
			showBorders: true,
			focusedRowEnabled: true,
			keyExpr: "IntIdRetencion",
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
			onCellPrepared: function (options) {
				var fieldData = options.value,
					fieldHtml = "";
				try {
					if (options.column.dataField == "IntBase" || options.column.dataField == "IntBaseIca") {
						if (fieldData) {
							var resultado = FormatoHgi.monto(fieldData, ptro_gen_valor_decimales);
							options.cellElement.html(resultado);
						}
					}
				} catch (err) {
				}

			},
			onToolbarPreparing: function (e) {
				var dataGrid = e.component;

				e.toolbarOptions.items.unshift({

					location: "after",
					widget: "dxButton",
					options: {
						icon: "refresh", elementAttr: { title: "Actualizar" },
						onClick: function () {
							Maestro_TarifasRetenciones_Obtener();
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
							abrirModal('modal_TarifasRetenciones');
							$rootScope.nuevaTarifasRetencion();
						}
					}
				})
			},
			onFocusedRowChanged: function (e) {
				try {
					CodigoTarifasRetencionGlobal = e.row.key;
				} catch (e) {
					$("#gridTarifasRetenciones").dxDataGrid("instance").refresh();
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
							$("<a style='display: inline-block; text-decoration: none; margin-right:10px; visibility:" + Editar + " '  title='Editar' class='dx-link dx-link-edit dx-icon-edit' ></a>&nbsp;&nbsp; ").dxButton({ elementAttr: { title: "Editar" },
								onClick: function () {
									abrirModal('modal_TarifasRetenciones');
									$rootScope.editarTarifasRetencion(options.data);
								}
							}).removeClass("dx-button dx-button-normal dx-widget")
					)
					.append(
							$("<a style='display: inline-block; text-decoration: none;  text-decoration: none; visibility:" + Eliminar + "' class='dx-link dx-link-delete dx-icon-trash'></a>&nbsp;&nbsp;").dxButton({ elementAttr: { title: "Eliminar" },
								onClick: function () {
									//Eliminar
									LoadSwalConfirm('error', 'Proceso', '¿Desea eliminar el registro ' + options.data.IntIdRetencion + '?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.EliminarTarifasRetencion, options.data.IntIdRetencion);
								}
							}).removeClass("dx-button dx-button-normal dx-widget")
					)
						.append($(""))
						.appendTo(container);
				}
			},
			{
				dataField: "IntIdRetencion",
				caption: "TarifasRetencion",
				dataType: "string"
			},
			{
				caption: "Descripción",
				dataField: "StrDescripcion",
				dataType: "string"
			},
			{
				caption: "Base RteFuente",
				dataField: "IntBase",
				format: {
					type: "fixedPoint",
					precision: ptro_gen_valor_decimales
				},
			},
			{
				caption: "Porcentaje ND",
				dataField: "IntPorcentajePn",
				format: {
					type: "percent",
					precision: ptro_gen_porcentaje_decimales,
				},
			},
			//{
			//	caption: "Base RteFuente",
			//	dataField: "IntBaseIca",
			//	format: {
			//		type: "fixedPoint",
			//		precision: ptro_gen_valor_decimales
			//	},
			//},
			//{
			//	caption: "Porcentaje Decl",
			//	dataField: "IntPorcentaje",
			//	format: {
			//		type: "percent",
			//		precision: ptro_gen_porcentaje_decimales,
			//	},
			//}
			]
		});
		$("#gridTarifasRetenciones").dxDataGrid("instance").refresh();

	}

	//Eliminar TarifasRetencion
	$rootScope.EliminarTarifasRetencion = function (TarifasRetencion) {
		SrvTarifasRetenciones.Eliminar(TarifasRetencion).then(function (data) {
			AlmacenTarifasRetenciones.push([{
				type: "remove",
				key: TarifasRetencion
			}]);

			$("#gridTarifasRetenciones").dxDataGrid("instance").refresh();
		});
	}

	//Boton actualizar
	$("#BtnActualizarTarifasRetencion").dxButton({
		icon: "refresh", elementAttr: { title: "Actualizar" },
		onClick: function (e) {
			Maestro_TarifasRetenciones_Obtener();
		}
	});

	//Carga los Datos al array
	$rootScope.cargarTarifasRetenciones = function (data) {
		if (data != "") {
			data.forEach(function (d) {
				TarifasRetenciones_Storage = d;
				AlmacenTarifasRetenciones.push([{ type: "insert", data: TarifasRetenciones_Storage }]);
			});
		}
	}

});


//Controlador de gestión de la TarifasRetencion
app.controller('GestionTarifasRetencionesController', function GestionTarifasRetencionesController($scope, $rootScope, $location, SrvTarifasRetenciones) {

	var ValidarGestionTarifasRetenciones = "ValidarGestionTarifasRetenciones";
	$("#summary_TarifasRetenciones").dxValidationSummary({ validationGroup: ValidarGestionTarifasRetenciones });

    $("#txtTarifasRetencion_Id").dxTextBox({
        name: "controlCodigo",
		tabIndex: 23101420,
		accessKey: "IntIdRetencion",
		onValueChanged: function (data) {
			Datos_TarifaRetencion_IntIdRetencion = data.value;
		}
		, onFocusOut: function (data) {
			if (Proceso == "Nuevo") {
				MaestroExiste(AlmacenTarifasRetenciones, "IntIdRetencion", "StrDescripcion", data.component._changedValue);
			}
		}
	}).dxValidator({
		validationGroup: ValidarGestionTarifasRetenciones,
		validationRules: [{
			type: "required",
			message: "Debe Indicar el código."
		}, {
			type: "stringLength",
			max: 6,
			min: 1,
			message: "El código no puede ser mayor a 6 caracteres."
		}]
	});

    $("#txtTarifasRetencion_Descripcion").dxTextBox({
        name: "controlDescripcion",
		tabIndex: 23101421,
		onValueChanged: function (data) {
			Datos_TarifaRetencion_StrDescripcion = data.value;
		}
	}).dxValidator({
		validationGroup: ValidarGestionTarifasRetenciones,
		validationRules: [{
			type: "required",
			message: "Debe indicar la descripción."
		}, {
			type: "stringLength",
			max: 50,
			min: 0,
			message: "La descripción no puede ser mayor a 50 caracteres."
		}]
	});

	$("#txtTarifasRetencion_BaseRteFte").dxNumberBox({
		tabIndex: 23101422,
		format: {
			type: "fixedPoint",
			precision: ptro_gen_valor_decimales
		},
		onValueChanged: function (data) {
			Datos_TarifaRetencion_IntBase = data.value;
		}
	});

	$("#txtTarifasRetencion_PorcentajeND").dxNumberBox({
		tabIndex: 23101423,
		format: "#0.##%",
		value: 0,
		max: 1,
		min: 0,
		format: {
			type: "percent",
			precision: ptro_gen_porcentaje_decimales,
		},
		onValueChanged: function (data) {
			Datos_TarifaRetencion_IntPorcentajePn = data.value;
		}
	});

	$("#txtTarifasRetencion_PorcentajeDecl").dxNumberBox({
		tabIndex: 23101424,
		format: "#0.##%",
		value: 0,
		max: 1,
		min: 0,
		format: {
			type: "percent",
			precision: ptro_gen_porcentaje_decimales,
		},
		onValueChanged: function (data) {
			Datos_TarifaRetencion_IntPorcentaje = data.value;
		}
	});

	$("#txtTarifasRetencion_BaseRteIca").dxNumberBox({
		tabIndex: 23101425,
		format: {
			type: "fixedPoint",
			precision: ptro_gen_valor_decimales
		},
		onValueChanged: function (data) {
			Datos_TarifaRetencion_IntBaseIca = data.value;
		}
	});

	$("#txtTarifasRetencion_Porcentaje").dxNumberBox({
		tabIndex: 23101426,
		format: "#0.##%",
		value: 0,
		max: 1,
		min: 0,
		format: {
			type: "percent",
			precision: ptro_gen_porcentaje_decimales,
		},
		onValueChanged: function (data) {
			Datos_TarifaRetencion_IntPorcentajeIca = data.value;
		}
	});

	//Botoón guardar
	$("#BtnGuardarTarifasRetencion").dxButton({
		tabIndex: 23101427,
		icon: 'save',
		text: "Guardar",
		type: "default",
		validationGroup: ValidarGestionTarifasRetenciones,
		onClick: function (e) {
			var result = e.validationGroup.validate();
			if (result.isValid) {
				GuardarTarifasRetencion();
			}
		}

	});

	//Botoón cancelar
	$("#BtnCancelarTarifasRetencion").dxButton({
	    tabIndex: 23101428,
		icon: "close",
		text: "Cerrar",
		type: "normal",
		onClick: function (e) {
		}
	});

	//Guardar TarifasRetencion
	function GuardarTarifasRetencion() {
		//Nuevo
		if (Proceso == "Nuevo") {

			var ObjTarifasRetenciones = ({
				IntIdRetencion: Datos_TarifaRetencion_IntIdRetencion,
				StrDescripcion: Datos_TarifaRetencion_StrDescripcion,
				IntBase: Datos_TarifaRetencion_IntBase,
				IntPorcentajePn: Datos_TarifaRetencion_IntPorcentajePn,
				IntPorcentaje: Datos_TarifaRetencion_IntPorcentaje,
				IntBaseIca: Datos_TarifaRetencion_IntBaseIca,
				IntPorcentajeIca: Datos_TarifaRetencion_IntPorcentajeIca,
			});

			SrvTarifasRetenciones.Guardar(ObjTarifasRetenciones).then(function (data) {
				data = data.Datos;
				var NuevaTarifasRetencion = [{
					IntIdRetencion: data.IntIdRetencion,
					StrDescripcion: data.StrDescripcion,
					IntBase: data.IntBase,
					IntPorcentajePn: data.IntPorcentajePn,
					IntPorcentaje: data.IntPorcentaje,
					IntBaseIca: data.IntBaseIca,
					IntPorcentajeIca: data.IntPorcentajeIca,
				}];

				CodigoTarifasRetencionGlobal = data.IntIdRetencion;
				$rootScope.cargarTarifasRetenciones(NuevaTarifasRetencion);
				FocoRegistro(data.IntIdRetencion);

				$("#gridTarifasRetenciones").dxDataGrid("instance").refresh();
				$("#gridTarifasRetenciones").dxDataGrid("instance").focus();
				LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');

				//Cierro la vista modal
				cerrarModal('modal_TarifasRetenciones');
			}, function (response) {
				$('#txtIntIdRetencion').focus();
			});
		}
		//Editar
		if (Proceso == "Editar") {

			var ObjTarifasRetenciones = ({
				IntIdRetencion: Datos_TarifaRetencion_IntIdRetencion,
				StrDescripcion: Datos_TarifaRetencion_StrDescripcion,
				IntBase: Datos_TarifaRetencion_IntBase,
				IntPorcentajePn: Datos_TarifaRetencion_IntPorcentajePn,
				IntPorcentaje: Datos_TarifaRetencion_IntPorcentaje,
				IntBaseIca: Datos_TarifaRetencion_IntBaseIca,
				IntPorcentajeIca: Datos_TarifaRetencion_IntPorcentajeIca,
			});

			SrvTarifasRetenciones.Editar(ObjTarifasRetenciones, CodigoTarifasRetencionGlobal).then(function (data) {
				data = data.Datos;
				var TarifasRetencionActualizada = {
					IntIdRetencion: data.IntIdRetencion,
					StrDescripcion: data.StrDescripcion,
					IntBase: data.IntBase,
					IntPorcentajePn: data.IntPorcentajePn,
					IntPorcentaje: data.IntPorcentaje,
					IntBaseIca: data.IntBaseIca,
					IntPorcentajeIca: data.IntPorcentajeIca,
				};

				//Validamos si cambio la clave primaria del Maestro
				if (data.IntIdRetencion != CodigoTarifasRetencionGlobal) {

					//Eliminamos la TarifasRetencion
					AlmacenTarifasRetenciones.push([{
						type: "remove",
						key: CodigoTarifasRetencionGlobal
					}]);
					//Se carga nuevamente la TarifasRetencion					
					$rootScope.cargarTarifasRetenciones([TarifasRetencionActualizada]);
				} else {
					//Si solo cambio datos de la TarifasRetencion, entonces solo hacemos update
					AlmacenTarifasRetenciones.push([{
						type: "update",
						key: CodigoTarifasRetencionGlobal,
						data: TarifasRetencionActualizada
					}]);
				}
				CodigoTarifasRetencionGlobal = data.IntIdRetencion;
				limpiarTarifasRetencion();
				FocoRegistro(data.IntIdRetencion);
				$("#gridTarifasRetenciones").dxDataGrid("instance").refresh();
				$("#gridTarifasRetenciones").dxDataGrid("instance").focus();

				LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
				//Cierro la vista modal				
				cerrarModal('modal_TarifasRetenciones');
			}, function (response) {
				$('#txtIntIdRetencion').focus();
			});
		}

	}

	function FocoRegistro(registro) {
		setTimeout(function () {
			$("#gridTarifasRetenciones").dxDataGrid({ focusedRowKey: registro });
		}, 500);
	}

	//Nuevo
	$rootScope.nuevaTarifasRetencion = function () {
		limpiarTarifasRetencion();
		Proceso = "Nuevo";
		$('input[accesskey="IntIdRetencion"]').attr('id', 'txtIntIdRetencion');
		setTimeout(function () {
			$('#txtIntIdRetencion').focus();
		}, 500);
	}

	//Editar
	$rootScope.editarTarifasRetencion = function (data) {
		CodigoTarifasRetencionGlobal = data.IntIdRetencion;

		$("#txtTarifasRetencion_Id").dxTextBox({ value: data.IntIdRetencion });
		$("#txtTarifasRetencion_Descripcion").dxTextBox({ value: data.StrDescripcion });
		$("#txtTarifasRetencion_BaseRteFte").dxNumberBox({ value: data.IntBase });
		$("#txtTarifasRetencion_PorcentajeND").dxNumberBox({ value: data.IntPorcentajePn });
		$("#txtTarifasRetencion_PorcentajeDecl").dxNumberBox({ value: data.IntPorcentaje });
		$("#txtTarifasRetencion_BaseRteIca").dxNumberBox({ value: data.IntBaseIca });
		$("#txtTarifasRetencion_Porcentaje").dxNumberBox({ value: data.IntPorcentajeIca });

		Proceso = "Editar";

		$('input[accesskey="IntIdRetencion"]').attr('id', 'txtIntIdRetencion');

		//setTimeout(function () {
		//	$('#txtIntIdRetencion').focus();
	    //}, 100);

		setTimeout(function () {
		    //Enviamos el foco a la descripción del registro
		    $('input[name="controlCodigo"]').focus();
		}, 500);

	}

	//Limpiar formulario
	limpiarTarifasRetencion = function () {

	    $("#txtTarifasRetencion_Id").dxTextBox({ value: "" });
		$("#txtTarifasRetencion_Descripcion").dxTextBox({ value: "" });
		$("#txtTarifasRetencion_BaseRteFte").dxNumberBox({ value: 0 });
		$("#txtTarifasRetencion_PorcentajeND").dxNumberBox({ value: 0 });
		$("#txtTarifasRetencion_PorcentajeDecl").dxNumberBox({ value: 0 });
		$("#txtTarifasRetencion_BaseRteIca").dxNumberBox({ value: 0 });
		$("#txtTarifasRetencion_Porcentaje").dxNumberBox({ value: 0 });

		setTimeout(function () {
		    //Enviamos el foco a la descripción del registro
		    $('input[name="controlCodigo"]').focus();
		}, 500);

		Proceso = "Nuevo";
		$('.validation-summary-errors').remove();
	}

	document.addEventListener('keyup', function (evt) {
		//Validamos tecla F2 para actualizar
		if (evt.key == 'F2' && Editar == "visibility") {
			//Validamos si la clave primaria del maestro esta llena
			if (CodigoTarifasRetencionGlobal != undefined && CodigoTarifasRetencionGlobal != "") {
				AlmacenTarifasRetenciones.byKey(CodigoTarifasRetencionGlobal)
					.done(function (data) {
						abrirModal('modal_TarifasRetenciones');
						$rootScope.editarTarifasRetencion(data);
					})
					.fail(function (error) {
						console.log(error);
					});
			}
		}
	});

});