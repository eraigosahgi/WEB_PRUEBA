
DevExpress.localization.locale(navigator.language);

var Unidades = [];
var Agregar = false;
var Editar = false;
var Eliminar = false;
var CodigoUnidadGlobal;

Unidades_Storage = [];
AlmacenUnidades = new DevExpress.data.ArrayStore({
	key: "StrIdUnidad",
	data: Unidades_Storage
});

app.controller('ConsultaUnidadesController', function ConsultaUnidadesController($scope, $rootScope, $location, SrvUnidades) {

	//Se definen titulos para la pagina y su ubicación
	$('#lbltituloPagina').text("Maestro de Unidades");
	$('#lblRutaPagina').text("Unidades");

	Maestro_Unidades_Obtener();

	function Maestro_Unidades_Obtener() {
		Unidades_Storage = [];
		AlmacenUnidades = new DevExpress.data.ArrayStore({
			key: "StrIdUnidad",
			data: Unidades_Storage
		});
		SrvUnidades.Obtener().then(function (response) {
			$rootScope.consultarUnidades(response);
		});
	}
	$scope.CodigoUnidad;
	//Consultar Unidades
	$rootScope.consultarUnidades = function (data) {

		Agregar = data.Ingresar;
		Editar = data.Editar;
		Eliminar = data.Eliminar;

		data = data.Datos;
		Unidades = data;
		$rootScope.cargarUnidades(Unidades);
		$("#gridUnidades").dxDataGrid({
			dataSource: {
				store: AlmacenUnidades,
				reshapeOnPush: true
			},
			"export": {
				enabled: true,
				fileName: "Unidades",
				id: "BtnExportar",
				allowExportSelectedData: false
			},
			rowAlternationEnabled: true,
			showRowLines: true,
			showColumnLines: true,
			showBorders: true,
			focusedRowEnabled: true,
			keyExpr: "StrIdUnidad",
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
							Maestro_Unidades_Obtener();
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
							abrirModal('modal_Unidades');
							$rootScope.nuevaUnidad();
						}
					}
				})
			},
			onFocusedRowChanged: function (e) {
				try {
					CodigoUnidadGlobal = e.row.key;
				} catch (e) {
					$("#gridUnidades").dxDataGrid("instance").refresh();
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
									abrirModal('modal_Unidades');
									$rootScope.editarUnidad(options.data.StrIdUnidad, options.data.StrDescripcion, options.data.StrCodigoDIAN);
								}
							}).removeClass("dx-button dx-button-normal dx-widget")
					)
					.append(
							$("<a style='display: inline-block; visibility:" + Eliminar + "' class='dx-link dx-link-delete dx-icon-trash'></a>&nbsp;&nbsp;").dxButton({
								onClick: function () {
									//Eliminar
									LoadSwalConfirm('error', 'Proceso', '¿Desea eliminar el registro ' + options.data.StrIdUnidad + '?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.EliminarUnidad, options.data.StrIdUnidad);																											
								}
							}).removeClass("dx-button dx-button-normal dx-widget")
					)
						.append($(""))
						.appendTo(container);
				}
			},

			{
				dataField: "StrIdUnidad",
				caption: "Unidad",
				dataType: "string"
			}, {
				caption: "Descripción",
				dataField: "StrDescripcion",
				dataType: "string"
			}, {
				caption: "Código DIAN",
				dataField: "StrCodigoDIAN",
				dataType: "string"
			}]
		});
		$("#gridUnidades").dxDataGrid("instance").refresh();

	}
	//Eliminar Unidad
	$rootScope.EliminarUnidad = function (unidad) {
		SrvUnidades.Eliminar(unidad).then(function (data) {
			AlmacenUnidades.push([{
				type: "remove",
				key: unidad
			}]);

			$("#gridUnidades").dxDataGrid("instance").refresh();
		});
	}
	//Boton actualizar
	$("#BtnActualizarUnidad").dxButton({
		icon: "refresh",
		onClick: function (e) {
			Maestro_Unidades_Obtener();
		}
	});
	//Carga los Datos al array
	$rootScope.cargarUnidades = function (data) {
		if (data != "") {
			data.forEach(function (d) {
				Unidades_Storage = d;
				AlmacenUnidades.push([{ type: "insert", data: Unidades_Storage }]);
			});
		}
	}

});

//Controlador de gestión de la unidad
app.controller('GestionUnidadesController', function GestionUnidadesController($scope, $rootScope, $location, SrvUnidades) {


	var Datos_StrIdUnidad,
		Datos_StrDescripcion,
		Datos_StrCodigoDIAN,
		Proceso = "Nuevo";

	var ValidarGestionUnidades = "ValidarGestionUnidades";
	$("#summary_unidades").dxValidationSummary(
	{
		validationGroup: ValidarGestionUnidades
	});

	$("#txtUnidad_Id").dxTextBox({
		tabIndex: 0,
		accessKey: "StrIdUnidad",
		onValueChanged: function (data) {
			Datos_StrIdUnidad = data.value;
		}
	}).dxValidator({
		validationGroup: ValidarGestionUnidades,
		validationRules: [{
			type: "required",
			message: "Debe Indicar el Código de la unidad"
		}, {
			type: "stringLength",
			max: 6,
			min: 1,
			message: "El código de la unidad no puede ser mayor a 6 caracteres"
		}]
	});

	$("#txtUnidad_Descripcion").dxTextBox({
		tabIndex: 1,
		onValueChanged: function (data) {
			Datos_StrDescripcion = data.value;
		}
	}).dxValidator({
		validationGroup: ValidarGestionUnidades,
		validationRules: [{
			type: "required",
			message: "Debe Indicar la descripción de la unidad"
		}, {
			type: "stringLength",
			max: 50,
			min: 0,
			message: "La descripción de la unidad no puede ser mayor a 50 caracteres"
		}]
	});

	$("#txtUnidad_Codigo_DIAN").dxTextBox({
		tabIndex: 2,
		onValueChanged: function (data) {
			Datos_StrCodigoDIAN = data.value;
		}
	}).dxValidator({
		validationRules: [{
			type: "stringLength",
			max: 6,
			min: 0,
			message: "La descripción de la unidad no puede ser mayor a 6 caracteres"
		}]
	});

	//Botoón guardar
	$("#BtnGuardarUnidad").dxButton({
		tabIndex: 3,
		icon: 'save',
		text: "Guardar",
		type: "default",
		validationGroup: ValidarGestionUnidades,
		onClick: function (e) {
			var result = e.validationGroup.validate();
			if (result.isValid) {
				GuardarUnidad();
			}
		}

	});

	//Guardar Unidad
	function GuardarUnidad() {
		//Nuevo
		if (Proceso == "Nuevo") {

			var ObjUnidades = ({
				StrIdUnidad: Datos_StrIdUnidad,
				StrDescripcion: Datos_StrDescripcion,
				StrCodigoDIAN: Datos_StrCodigoDIAN
			});

			SrvUnidades.Guardar(ObjUnidades).then(function (data) {
				data = data.Datos;
				var NuevaUnidad = [{
					StrIdUnidad: data.StrIdUnidad,
					StrDescripcion: data.StrDescripcion,
					StrCodigoDIAN: data.StrCodigoDIAN,					
				}];
				CodigoUnidadGlobal = data.StrIdUnidad;
				$rootScope.cargarUnidades(NuevaUnidad);
				FocoRegistro(data.StrIdUnidad);
				$("#gridUnidades").dxDataGrid("instance").refresh();
				$("#gridUnidades").dxDataGrid("instance").focus();
				LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
				//Cierro la vista modal
				cerrarModal('modal_Unidades');
			}, function (response) {
				$('#txtStrIdUnidad').focus();
			});
		}
		//Editar
		if (Proceso == "Editar") {

			var ObjUnidades = ({
				StrIdUnidad: Datos_StrIdUnidad,
				StrDescripcion: Datos_StrDescripcion,
				StrCodigoDIAN: Datos_StrCodigoDIAN
			});

			SrvUnidades.Editar(ObjUnidades, CodigoUnidadGlobal).then(function (data) {
				data = data.Datos;
				var UnidadActualizada = {
					StrIdUnidad: data.StrIdUnidad,
					StrDescripcion: data.StrDescripcion,
					StrCodigoDIAN: data.StrCodigoDIAN,					
				};

				//Validamos si cambio la clave primaria del Maestro
				if (data.StrIdUnidad != CodigoUnidadGlobal) {

					//Eliminamos la Unidad
					AlmacenUnidades.push([{
						type: "remove",
						key: CodigoUnidadGlobal
					}]);
					//Se carga nuevamente la Unidad					
					$rootScope.cargarUnidades([UnidadActualizada]);
				} else {
					//Si solo cambio datos de la unidad, entonces solo hacemos update
					AlmacenUnidades.push([{
						type: "update",
						key: CodigoUnidadGlobal,
						data: UnidadActualizada
					}]);
				}
				CodigoUnidadGlobal = data.StrIdUnidad;
				limpiarUnidad();
				FocoRegistro(data.StrIdUnidad);
				$("#gridUnidades").dxDataGrid("instance").refresh();
				$("#gridUnidades").dxDataGrid("instance").focus();
				LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
				//Cierro la vista modal				
				cerrarModal('modal_Unidades');
			}, function (response) {
				$('#txtStrIdUnidad').focus();
			});
		}
		
	}


	function FocoRegistro(registro) {
		setTimeout(function () {
			$("#gridUnidades").dxDataGrid({ focusedRowKey: registro });
		}, 500);
	}



	//Nuevo
	$rootScope.nuevaUnidad = function () {
		$("#txtUnidad_Id").dxTextBox({ value: "" });
		$("#txtUnidad_Descripcion").dxTextBox({ value: "" });
		$("#txtUnidad_Codigo_DIAN").dxTextBox({ value: "" });
		Proceso = "Nuevo";
		$('input[accesskey="StrIdUnidad"]').attr('id', 'txtStrIdUnidad');
		setTimeout(function () {
			$('#txtStrIdUnidad').focus();
		}, 500);
	}

	//Editar
	$rootScope.editarUnidad = function (unidad, descripcion, codigoDIAN) {
		CodigoUnidadGlobal = unidad;
		$("#txtUnidad_Id").dxTextBox({ value: unidad });
		$("#txtUnidad_Descripcion").dxTextBox({ value: descripcion });
		$("#txtUnidad_Codigo_DIAN").dxTextBox({ value: codigoDIAN });
		Proceso = "Editar";
		$('input[accesskey="StrIdUnidad"]').attr('id', 'txtStrIdUnidad');
		setTimeout(function () {
			$('#txtStrIdUnidad').focus();
		}, 100);
	}

	limpiarUnidad = function () {
		$("#txtUnidad_Id").dxTextBox({ value: "" });
		$("#txtUnidad_Descripcion").dxTextBox({ value: "" });
		$("#txtUnidad_Codigo_DIAN").dxTextBox({ value: "" });
		Proceso = "Nuevo";
		$('.validation-summary-errors').remove();
	}

	$("#BtnCancelarUnidad").dxButton({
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
			if (CodigoUnidadGlobal != undefined && CodigoUnidadGlobal != "") {
				AlmacenUnidades.byKey(CodigoUnidadGlobal)
					.done(function (data) {
						abrirModal('modal_Unidades');
						$rootScope.editarUnidad(CodigoUnidadGlobal, data.StrDescripcion, data.StrCodigoDIAN);
					})
					.fail(function (error) {
						console.log(error);
					});
			}
		}
		////Validamos tecla Delete para eliminar
		//if (evt.key == 'Delete' && Eliminar == "visibility") {
		//	if (CodigoUnidadGlobal != undefined && CodigoUnidadGlobal != "") {
		//		var r = confirm("Desea eliminar la unidad '" + CodigoUnidadGlobal + "' ?");
		//		if (r == true) {
		//			$rootScope.EliminarUnidad(CodigoUnidadGlobal);
		//		}
		//	}
		//}
	});



});