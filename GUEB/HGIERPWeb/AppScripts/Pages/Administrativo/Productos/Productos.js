
DevExpress.localization.locale(navigator.language);

var Productos = [];
var Agregar = false;
var Editar = false;
var Eliminar = false;
var CodigoUnidadGlobal;

Productos_Storage = [];
AlmacenUnidades = new DevExpress.data.ArrayStore({
	key: "StrIdProducto",
	data: Productos_Storage
});

app.controller('ConsultaProductosController', function ConsultaProductosController($scope, $rootScope, $location, SrvUnidades) {

	//Se definen titulos para la pagina y su ubicación
	$('#lbltituloPagina').text("Maestro de Productos");
	$('#lblRutaPagina').text("Productos");

	obtener();

	function obtener() {
		Productos_Storage = [];
		AlmacenUnidades = new DevExpress.data.ArrayStore({
			key: "StrIdProducto",
			data: Productos_Storage
		});
		SrvUnidades.Obtener().then(function (response) {
			$rootScope.consultarUnidades(response);
		});
	}
	$scope.CodigoUnidad;
	//Consultar Productos
	$rootScope.consultarUnidades = function (data) {
		Productos = data;
		$rootScope.cargarUnidades(Productos);
		$("#gridProductos").dxDataGrid({
			dataSource: {
				store: AlmacenUnidades,
				reshapeOnPush: true
			},
			"export": {
				enabled: true,
				fileName: "Productos",
				id: "BtnExportar",
				allowExportSelectedData: false
			},
			rowAlternationEnabled: true,
			showRowLines: true,
			showColumnLines: true,
			showBorders: true,
			focusedRowEnabled: true,
			keyExpr: "StrIdProducto",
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
				allowedPageSizes: [10, 15, 20]
			},
			onContentReady: function (e) {
				if (Agregar) {
					$("#BtnAgregar").dxButton({
						icon: "plus",
						onClick: function (e) {
							abrirModal('modal_Unidades');
							$rootScope.nuevaUnidad();
						}
					});
				}
			},
			onFocusedRowChanged: function (e) {
				try {
					CodigoUnidadGlobal = e.row.key;
				} catch (e) {
					$("#gridProductos").dxDataGrid("instance").refresh();
				}
			},
			columns: [
			{
				caption: "Gestión",
				width: "auto",
				cellTemplate: function (container, options) {

					Agregar = options.data.Permiso.Ingresar;

					Editar = (options.data.Permiso.Editar == true || options.data.Permiso.Editar == "visibility") ? "visibility" : "hidden";
					Eliminar = (options.data.Permiso.Eliminar == true || options.data.Permiso.Eliminar == "visibility") ? "visibility" : "hidden";

					$("<div>")
						.append(
							$("<a style='display: inline-block;  margin-right:10px; visibility:" + Editar + " '  title='Editar' class='dx-link dx-link-edit dx-icon-edit' ></a>&nbsp;&nbsp; ").dxButton({
								onClick: function () {
									abrirModal('modal_Unidades');
									$rootScope.editarUnidad(options.data.StrIdProducto, options.data.StrDescripcion, options.data.StrCodigoDIAN);
								}
							}).removeClass("dx-button dx-button-normal dx-widget")
					)
					.append(
							$("<a style='display: inline-block; visibility:" + Eliminar + "' class='dx-link dx-link-delete dx-icon-trash'></a>&nbsp;&nbsp;").dxButton({
								onClick: function () {

									var r = confirm("Desea eliminar la Producto '" + options.data.StrIdProducto + "' ?");
									if (r == true) {
										$rootScope.EliminarUnidad(options.data.StrIdProducto);
									}
								}
							}).removeClass("dx-button dx-button-normal dx-widget")
					)
						.append($(""))
						.appendTo(container);
				}
			},

			{
				dataField: "StrIdProducto",
				caption: "Producto",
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
		$("#gridProductos").dxDataGrid("instance").refresh();

	}
	//Eliminar Producto
	$rootScope.EliminarUnidad = function (Producto) {
		SrvUnidades.Eliminar(Producto).then(function (data) {
			AlmacenUnidades.push([{
				type: "remove",
				key: Producto
			}]);

			$("#gridProductos").dxDataGrid("instance").refresh();
		});
	}
	//Boton actualizar
	$("#BtnActualizar").dxButton({
		icon: "refresh",
		onClick: function (e) {
			obtener();
		}
	});
	//Carga los Datos al array
	$rootScope.cargarUnidades = function (data) {
		if (data != "") {
			data.forEach(function (d) {
				Productos_Storage = d;
				AlmacenUnidades.push([{ type: "insert", data: Productos_Storage }]);
			});
		}
	}

});

//Controlador de gestión de la Producto
app.controller('GestionProductosController', function GestionProductosController($scope, $rootScope, $location, SrvUnidades) {


	var Datos_StrIdProducto,
		Datos_StrDescripcion,
		Datos_StrCodigoDIAN,
		Proceso = "Nuevo";

	$("#summary").dxValidationSummary({});

	$("#StrIdProducto").dxTextBox({
		tabIndex: 0,
		accessKey: "StrIdProducto",
		onValueChanged: function (data) {
			Datos_StrIdProducto = data.value;
		}
	}).dxValidator({
		validationRules: [{
			type: "required",
			message: "Debe Indicar el Código de la Producto"
		}, {
			type: "stringLength",
			max: 6,
			min: 1,
			message: "El código de la Producto no puede ser mayor a 6 caracteres"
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
			message: "Debe Indicar la descripción de la Producto"
		}, {
			type: "stringLength",
			max: 50,
			min: 0,
			message: "La descripción de la Producto no puede ser mayor a 50 caracteres"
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
			message: "La descripción de la Producto no puede ser mayor a 6 caracteres"
		}]
	});
	//Formulario que envia datos al servidor luego de validar campos requeridos
	$("#frmUnidad").on("submit", function (e) {
		GuardarUnidad();
		e.preventDefault();
	});
	//Botoón guardar
	$("#Guardar").dxButton({
		tabIndex: 3,
		text: "Guardar",
		type: "default",
		useSubmitBehavior: true
	});

	//Guardar Producto
	function GuardarUnidad() {
		//Nuevo
		if (Proceso == "Nuevo") {

			var ObjUnidades = ({
				StrIdProducto: Datos_StrIdProducto,
				StrDescripcion: Datos_StrDescripcion,
				StrCodigoDIAN: Datos_StrCodigoDIAN
			});

			SrvUnidades.Guardar(ObjUnidades).then(function (data) {
				var NuevaUnidad = [{
					StrIdProducto: data.StrIdProducto,
					StrDescripcion: data.StrDescripcion,
					StrCodigoDIAN: data.StrCodigoDIAN,
					Permiso: {
						Agregar: Agregar,
						Editar: Editar,
						Eliminar: Eliminar
					}
				}];
				CodigoUnidadGlobal = data.StrIdProducto;
				$rootScope.cargarUnidades(NuevaUnidad);
				FocoRegistro(data.StrIdProducto);
				$("#gridProductos").dxDataGrid("instance").refresh();
				$("#gridProductos").dxDataGrid("instance").focus();

				//Cierro la vista modal
				cerrarModal('modal_Unidades');
			}, function (response) {
				$('#txtStrIdProducto').focus();
			});
		}
		//Editar
		if (Proceso == "Editar") {

			var ObjUnidades = ({
				StrIdProducto: Datos_StrIdProducto,
				StrDescripcion: Datos_StrDescripcion,
				StrCodigoDIAN: Datos_StrCodigoDIAN
			});

			SrvUnidades.Editar(ObjUnidades, CodigoUnidadGlobal).then(function (data) {

				var UnidadActualizada = {
					StrIdProducto: data.StrIdProducto,
					StrDescripcion: data.StrDescripcion,
					StrCodigoDIAN: data.StrCodigoDIAN,
					Permiso: {
						Agregar: Agregar,
						Editar: Editar,
						Eliminar: Eliminar
					}
				};

				//Validamos si cambio la clave primaria del Maestro
				if (data.StrIdProducto != CodigoUnidadGlobal) {

					//Eliminamos la Producto
					AlmacenUnidades.push([{
						type: "remove",
						key: CodigoUnidadGlobal
					}]);
					//Se carga nuevamente la Producto					
					$rootScope.cargarUnidades([UnidadActualizada]);
				} else {
					//Si solo cambio datos de la Producto, entonces solo hacemos update
					AlmacenUnidades.push([{
						type: "update",
						key: CodigoUnidadGlobal,
						data: UnidadActualizada
					}]);
				}
				CodigoUnidadGlobal = data.StrIdProducto;
				limpiarUnidad();
				FocoRegistro(data.StrIdProducto);
				$("#gridProductos").dxDataGrid("instance").refresh();
				$("#gridProductos").dxDataGrid("instance").focus();
				//Cierro la vista modal				
				cerrarModal('modal_Unidades');
			}, function (response) {
				$('#txtStrIdProducto').focus();
			});
		}

	}


	function FocoRegistro(registro) {
		setTimeout(function () {
			$("#gridProductos").dxDataGrid({ focusedRowKey: registro });
			console.log(registro);
		}, 500);
	}



	//Nuevo
	$rootScope.nuevaUnidad = function () {
		$("#StrIdProducto").dxTextBox({ value: "" });
		$("#StrDescripcion").dxTextBox({ value: "" });
		$("#StrCodigoDIAN").dxTextBox({ value: "" });
		Proceso = "Nuevo";
		$('input[accesskey="StrIdProducto"]').attr('id', 'txtStrIdProducto');
		setTimeout(function () {
			$('#txtStrIdProducto').focus();
		}, 500);
	}

	//Editar
	$rootScope.editarUnidad = function (Producto, descripcion, codigoDIAN) {
		CodigoUnidadGlobal = Producto;
		$("#StrIdProducto").dxTextBox({ value: Producto });
		$("#StrDescripcion").dxTextBox({ value: descripcion });
		$("#StrCodigoDIAN").dxTextBox({ value: codigoDIAN });
		Proceso = "Editar";
		$('input[accesskey="StrIdProducto"]').attr('id', 'txtStrIdProducto');
		setTimeout(function () {
			$('#txtStrIdProducto').focus();
		}, 100);
	}

	limpiarUnidad = function () {
		$("#StrIdProducto").dxTextBox({ value: "" });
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
		//Validamos tecla Delete para eliminar
		if (evt.key == 'Delete' && Eliminar == "visibility") {
			if (CodigoUnidadGlobal != undefined && CodigoUnidadGlobal != "") {
				var r = confirm("Desea eliminar la Producto '" + CodigoUnidadGlobal + "' ?");
				if (r == true) {
					$rootScope.EliminarUnidad(CodigoUnidadGlobal);
				}
			}
		}
	});



});