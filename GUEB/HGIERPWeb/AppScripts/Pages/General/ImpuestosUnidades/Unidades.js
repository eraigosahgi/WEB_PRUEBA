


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



	//$rootScope.CargarMaestroUnidades = function () {
		SrvUnidades.Obtener().then(function (response) {
			$rootScope.consultarUnidades(response);
		});
	//}

	$rootScope.consultarUnidades = function (data) {
		Unidades = data;
		$rootScope.cargarUnidades(Unidades);
		$("#gridUnidades").dxDataGrid({
			dataSource: {
				store: AlmacenUnidades,
				reshapeOnPush: true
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
				pageSize: 15
			},
			pager: {
				showPageSizeSelector: true,
				allowedPageSizes: [10, 15, 20]
			},
			onContentReady: function (e) {
				if (Agregar) {
					$("#BtnAgregar").dxButton({
						icon: "plus",
						onClick: function (e) {
							$rootScope.nuevaUnidad();
						}
					});
				}
			},
			columns: [
			{
				caption: "Gestión",
				width: "auto",
				cellTemplate: function (container, options) {

					Agregar = options.data.Permiso.Agregar;

					Editar = (options.data.Permiso.Editar) ? "visibility" : "hidden";
					Eliminar = (options.data.Permiso.Eliminar) ? "visibility" : "hidden";

					$("<div>")
						.append(
							$("<a style='display: inline-block;  margin-right:10px; visibility:" + Editar + " '  title='Editar' class='dx-link dx-link-edit dx-icon-edit' data-toggle='modal' data-target='#modal_Unidades'></a>&nbsp;&nbsp; ").dxButton({
								onClick: function () {
									$rootScope.editarUnidad(options.data.StrIdUnidad, options.data.StrDescripcion, options.data.StrCodigoDIAN);

								}
							}).removeClass("dx-button dx-button-normal dx-widget")
					)
					.append(
							$("<a style='display: inline-block; visibility:" + Eliminar + "' class='dx-link dx-link-delete dx-icon-trash'></a>&nbsp;&nbsp;").dxButton({
								onClick: function () {


									var r = confirm("Esta seguro de Eliminar la Unidad?");
									if (r == true) {
										SrvUnidades.Eliminar(options.data.StrIdUnidad).then(function (data) {

											AlmacenUnidades.push([{
												type: "remove",
												key: options.data.StrIdUnidad
											}]);

										});
									}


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

	}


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



app.controller('GestionUnidadesController', function GestionUnidadesController($scope, $rootScope, $location, SrvUnidades) {


	var Datos_StrIdUnidad,
		Datos_StrDescripcion,
		Datos_StrCodigoDIAN,
		Proceso = "Nuevo";

	//Nuevo
	//Editar	

	$("#StrIdUnidad").dxTextBox({
		tabIndex: 0,
		accessKey: "StrIdUnidad",
		onValueChanged: function (data) {
			Datos_StrIdUnidad = data.value;
		}
	}).dxValidator({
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

	$("#StrDescripcion").dxTextBox({
		tabIndex: 1,
		onValueChanged: function (data) {
			Datos_StrDescripcion = data.value;
		}
	}).dxValidator({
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

	$("#StrCodigoDIAN").dxTextBox({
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



	$("#Guardar").dxButton({
		tabIndex: 3,
		text: "Guardar",
		type: "default",
		onClick: function (e) {
			//Nuevo
			if (Proceso == "Nuevo") {

				var ObjUnidades = ({
					StrIdUnidad: Datos_StrIdUnidad,
					StrDescripcion: Datos_StrDescripcion,
					StrCodigoDIAN: Datos_StrCodigoDIAN
				});

				SrvUnidades.Guardar(ObjUnidades).then(function (data) {
					limpiarUnidad();
					////Se debe validar si esta vista partial la esta usando otro formulario para que no genere error al llamar estos controles
					////Agrego el nuevo elemento al array					
					//Unidades.push({
					//	StrIdUnidad: data.StrIdUnidad,
					//	StrDescripcion: data.StrDescripcion,
					//	StrCodigoDIAN: data.StrCodigoDIAN,
					//	Permiso: {
					//		Agregar: Agregar,
					//		Editar: Editar,
					//		Eliminar: Eliminar
					//	}
					//});
					////Actualizo el grid con el nuevo elemento
					//$rootScope.consultarUnidades(Unidades);

					var NuevaUnidad = [{
						StrIdUnidad: data.StrIdUnidad,
						StrDescripcion: data.StrDescripcion,
						StrCodigoDIAN: data.StrCodigoDIAN,
						Permiso: {
							Agregar: Agregar,
							Editar: Editar,
							Eliminar: Eliminar
						}
					}];

					$rootScope.cargarUnidades(NuevaUnidad);

					//Cierro la vista modal
					$("#cerrrarModal").click();
				});
			}
			//Editar
			if (Proceso == "Editar") {

				var ObjUnidades = ({
					StrIdUnidad: Datos_StrIdUnidad,
					StrDescripcion: Datos_StrDescripcion,
					StrCodigoDIAN: Datos_StrCodigoDIAN
				});

				SrvUnidades.Editar(ObjUnidades).then(function (data) {

					//Unidades.map(function (dato) {
					//	if (dato.StrIdUnidad == CodigoUnidadGlobal) {
					//		dato.StrIdUnidad = Datos_StrIdUnidad,
					//		dato.StrDescripcion = Datos_StrDescripcion,
					//		dato.StrCodigoDIAN = Datos_StrCodigoDIAN
					//	}
					//	$rootScope.consultarUnidades(Unidades);
					//});

					var UnidadActualizada = {
						StrIdUnidad: data.StrIdUnidad,
						StrDescripcion: data.StrDescripcion,
						StrCodigoDIAN: data.StrCodigoDIAN,
						Permiso: {
							Agregar: Agregar,
							Editar: Editar,
							Eliminar: Eliminar
						}
					};

					AlmacenUnidades.push([{
						type: "update",
						key: CodigoUnidadGlobal,
						data: UnidadActualizada
					}]);


					limpiarUnidad();
					$("#cerrrarModal").click();

				});
			}

		}
	});

	//Nuevo
	$rootScope.nuevaUnidad = function () {
		$("#StrIdUnidad").dxTextBox({ value: "" });
		$("#StrDescripcion").dxTextBox({ value: "" });
		$("#StrCodigoDIAN").dxTextBox({ value: "" });
		Proceso = "Nuevo";
		$('input[accesskey="StrIdUnidad"]').attr('id', 'txtStrIdUnidad');
		setTimeout(function () {
			$('#txtStrIdUnidad').focus();
		}, 100);
	}

	//Editar
	$rootScope.editarUnidad = function (unidad, descripcion, codigoDIAN) {
		CodigoUnidadGlobal = unidad;
		$("#StrIdUnidad").dxTextBox({ value: unidad });
		$("#StrDescripcion").dxTextBox({ value: descripcion });
		$("#StrCodigoDIAN").dxTextBox({ value: codigoDIAN });
		Proceso = "Editar";
		$('input[accesskey="StrIdUnidad"]').attr('id', 'txtStrIdUnidad');
		setTimeout(function () {
			$('#txtStrIdUnidad').focus();
		}, 100);
	}

	limpiarUnidad = function () {
		$("#StrIdUnidad").dxTextBox({ value: "" });
		$("#StrDescripcion").dxTextBox({ value: "" });
		$("#StrCodigoDIAN").dxTextBox({ value: "" });
		Proceso = "Nuevo";
	}

	$("#Cancelar").dxButton({
		tabIndex: 4,
		text: "Cancelar",
		type: "danger",
		onClick: function (e) {
		}
	});

});