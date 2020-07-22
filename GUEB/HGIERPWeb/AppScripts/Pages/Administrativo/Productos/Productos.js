
////DevExpress.localization.locale(navigator.language);

var Productos = [];
var Agregar = false;
var Editar = false;
var Eliminar = false;
var CodigoProductoGlobal;

var Desde = 0;
var Hasta = 20;
var TotalRegistros = 2000000;
var CantRegCargados = 0;

Productos_Storage = [];
AlmacenProductos = new DevExpress.data.ArrayStore({
	key: "StrIdProducto",
	data: Productos_Storage
});

var Datos_StrIdProducto,
		Datos_StrDescripcion,
		Datos_StrEAN,
		Datos_IntPrecioVenta,
		Proceso = "Nuevo";
Datos_IntImpConsumo = 0;


//Cotrolador de Consulta de Grid
app.controller('ConsultaProductosController', function ConsultaProductosController($scope, $rootScope, $location, SrvProductos) {

	//Se definen titulos para la pagina y su ubicación
	$('#lbltituloPagina').text("Maestro de Productos");
	$('#lblRutaPagina').text("Productos");

	ObtenerProductos();

	function ObtenerProductos() {
		Productos_Storage = [];
		AlmacenProductos = new DevExpress.data.ArrayStore({
			key: "StrIdProducto",
			data: Productos_Storage
		});

		SrvProductos.ObtenerConPaginacion(Desde, Hasta).then(function (response) {
			$rootScope.consultarProductos(response.Datos);
			Eliminar = response.Eliminar;
			Agregar = response.Ingresar;
			Editar = response.Editar
			//*************************************************************************				
			CantRegCargados = AlmacenProductos._array.length;
			CargarAsyn();
			imagen_de_carga = false;
			function CargarAsyn() {
				SrvProductos.ObtenerConPaginacion(CantRegCargados, TotalRegistros).then(function (data) {
					CantRegCargados += data.Datos.length;
					if (data.Datos.length > 0) {
						CargarProductos(data.Datos);
						CargarAsyn();
					} else {
						imagen_de_carga = true;
						$('#waitRegistros').hide();
					}

				});
			}
			//*************************************************************************	
		});
	}
	//Cargar Grid
	$("#gridProductos").dxDataGrid({
		"export": {
			enabled: true,
			fileName: "Productos",
			id: "BtnExportar",
			allowExportSelectedData: false, texts: { exportAll: "Exportar a Excel"}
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
			allowedPageSizes: [10, 15, 20],
			showInfo: true
		},
		columnChooser: {
			enabled: true,
			mode: "select",
			title: "Selector de Columnas"
		}, onCellPrepared: function (options) {
			var fieldData = options.value,
				fieldHtml = "";
			try {

				if (options.column.dataField == "IntPrecio1") {
					if (fieldData != undefined) {
						var resultado = FormatoHgi.monto(fieldData, ptro_gen_valor_decimales);
						options.cellElement.html(resultado);
					}
				}
			} catch (err) {
			}

		},
		onContentReady: function (e) {
			$("#gridProductos").dxDataGrid({
				onToolbarPreparing: function (e) {
					e.toolbarOptions.items.unshift({

						location: "after",
						widget: "dxButton",
						options: {
							icon: "refresh", elementAttr: { title: "Actualizar" },
							onClick: function () {
								ObtenerProductos();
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
									ProductosIrAGestion();
									$rootScope.nuevoProducto();
								}
							}
						})
				}
			});
		},
		onToolbarPreparing: function (e) {
			var dataGrid = e.component;

			e.toolbarOptions.items.unshift({

				location: "after",
				widget: "dxButton",
				options: {
					icon: "refresh", elementAttr: { title: "Actualizar" },
					onClick: function () {
						ObtenerProductos();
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
						ProductosIrAGestion();
						$rootScope.nuevoProducto();
					}
				}
			})
		},
		onFocusedRowChanged: function (e) {
			try {
				CodigoProductoGlobal = e.row.key;
			} catch (e) {
				$("#gridProductos").dxDataGrid("instance").refresh();
			}
		},
		columns: [
		{
			caption: "Gestión",
			width: "auto",
			cellTemplate: function (container, options) {

				//Agregar = options.data.Ingresar;

				Editar = (Editar == true || Editar == "visibility") ? "visibility" : "hidden";
				Eliminar = (Eliminar == true || Eliminar == "visibility") ? "visibility" : "hidden";

				$("<div>")
					.append(
						$("<a style='display: inline-block; text-decoration: none;  margin-right:10px; visibility:" + Editar + " '  title='Editar' class='dx-link dx-link-edit dx-icon-edit' ></a>&nbsp;&nbsp; ").dxButton({ elementAttr: { title: "Editar" },
							onClick: function () {
								ProductosIrAGestion();
								var data =
								{
									StrIdProducto: options.data.StrIdProducto,
									StrDescripcion: options.data.StrDescripcion,
									StrUnidad: options.data.StrUnidad,
									IntIva: options.data.IntIva,
									IntRetencion: options.data.IntRetencion,
									IntImpuesto1: options.data.IntImpuesto1,
									Strauxiliar: options.data.Strauxiliar,
									IntPrecio1: options.data.IntPrecio1,
									IntImpConsumo: options.data.IntImpConsumo,
									IntAIU: options.data.IntAIU
								};
								$rootScope.editarProducto(data);
							}
						}).removeClass("dx-button dx-button-normal dx-widget")
				)
				.append(
						$("<a style='display: inline-block; text-decoration: none; visibility:" + Eliminar + "' class='dx-link dx-link-delete dx-icon-trash'></a>&nbsp;&nbsp;").dxButton({ elementAttr: { title: "Eliminar" },
							onClick: function () {
								LoadSwalConfirm('error', 'Eliminar', '¿Desea eliminar el registro ' + options.data.StrIdProducto + '?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.EliminarProducto, options.data.StrIdProducto);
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
			width: "30%",
			caption: "Descripción",
			dataField: "StrDescripcion",
			dataType: "string"
		}, {
			caption: "Unidad",
			dataField: "StrUnidad",
			dataType: "string"
		}, {
			caption: "Tarifa Iva",
			dataField: "IntIva"
		}, {
			caption: "Tarifa Rte Fte",
			dataField: "IntRetencion",
		}, {
			caption: "Tarifa Impuesto1",
			dataField: "IntImpuesto1",
		}, {
			caption: "EAN",
			dataField: "Strauxiliar",
			dataType: "string"
		}, {
			caption: "Precio 1",
			dataField: "IntPrecio1",			
		}]

	});



	function CargarProductos(data) {
		if (data != "") {
			data.forEach(function (d) {
				Documentos = d;
				AlmacenProductos.push([{ type: "insert", data: Documentos }]);
			});
		}
	}
	////**************************************************************************









	$scope.CodigoProducto;
	//Consultar Productos
	$rootScope.consultarProductos = function (data) {
		Productos = data;
		$rootScope.cargarProductos(Productos);
		$("#gridProductos").dxDataGrid({
			dataSource: {
				store: AlmacenProductos,
				reshapeOnPush: true
			}
		});
		$("#gridProductos").dxDataGrid("instance").refresh();

	}
	//Eliminar Producto
	$rootScope.EliminarProducto = function (Producto) {
		SrvProductos.Eliminar(Producto).then(function (data) {
			AlmacenProductos.push([{
				type: "remove",
				key: Producto
			}]);

			$("#gridProductos").dxDataGrid("instance").refresh();
		});
	}
	//Boton actualizar
	$("#BtnActualizarProducto").dxButton({
		icon: "refresh", elementAttr: { title: "Actualizar" },
		onClick: function (e) {
			ObtenerProductos();
		}
	});
	//Carga los Datos al array
	$rootScope.cargarProductos = function (data) {
		if (data != "") {
			data.forEach(function (d) {
				Productos_Storage = d;
				AlmacenProductos.push([{ type: "insert", data: Productos_Storage }]);
			});
		}
	}

});

//Controlador de gestión del Producto
app.controller('GestionProductosController', function GestionProductosController($scope, $rootScope, $location, SrvProductos, SrvComboTabla) {

	var ValidarGestionProductos = "ValidarGestionProductos";
	$("#summary_productos").dxValidationSummary(
	{
		validationGroup: ValidarGestionProductos
	});

	$("#txtIdProducto").dxTextBox({
		tabIndex: 0,
		accessKey: "StrIdProducto",
		onValueChanged: function (data) {
			Datos_StrIdProducto = data.value;
		}
		, onFocusOut: function (data) {

			if (Proceso == "Nuevo") {
				MaestroExiste(AlmacenProductos, "StrIdProducto", "StrDescripcion", data.component._changedValue);
			}
		}

	}).dxValidator({
		validationGroup: ValidarGestionProductos,
		validationRules: [{
			type: "required",
			message: "Debe Indicar el Código del Producto"
		}, {
			type: "stringLength",
			max: 50,
			min: 1,
			message: "El código del Producto no puede ser mayor a 50 caracteres"
		}]
	});

	$("#txtIdProducto").focus();
	$("#txtDescripcion").dxTextBox({
		tabIndex: 1,
		name: "controlDescripcion",
		onValueChanged: function (data) {
			Datos_StrDescripcion = data.value;
		}
	}).dxValidator({
		validationGroup: ValidarGestionProductos,
		validationRules: [{
			type: "required",
			message: "Debe Indicar la descripción del Producto"
		}, {
			type: "stringLength",
			max: 255,
			min: 0,
			message: "La descripción del Producto no puede ser mayor a 255 caracteres"
		}]
	});
	//Unidades
	SrvComboTabla.ObtenerFiltro({
		Nombre: 'Unidad',
		urlapi: '/api/Unidades/Consultar?valida_permiso=false',
		ValidarVacio: true,
		index: 2,
		LargoCodigo: 3,
		LargoTexto: 9,
		Grupo_Validacion: "ValidarGestionProductos"
	}
		).then(function (Datos) {
			$scope.txtUnidad = Datos;
		});
	//Tarifas Iva
	SrvComboTabla.ObtenerFiltro({
		Nombre: 'TarifaIva',
		urlapi: '/api/TarifasIva/Consultar?valida_permiso=false',
		ValidarVacio: true,
		index: 3,
		LargoCodigo: 3,
		LargoTexto: 9,
		Grupo_Validacion: "ValidarGestionProductos"
	}
	).then(function (Datos) {
		$scope.txtTarifaIva = Datos;
	});
	//TarifasRteFte
	SrvComboTabla.ObtenerFiltro({
		Nombre: 'TarifasRteFte',
		urlapi: '/api/TarifasRetencion/Consultar?valida_permiso=false',
		ValidarVacio: true,
		index: 4,
		LargoCodigo: 3,
		LargoTexto: 9,
		Grupo_Validacion: "ValidarGestionProductos"
	}
	).then(function (Datos) {
		$scope.txtTarifasRteFte = Datos;
	});
	//Tarifas Impuesto1
	SrvComboTabla.ObtenerFiltro({
		Nombre: 'TarifaImpto1',
		urlapi: '/api/TarifasImpto1/Consultar?valida_permiso=false',
		ValidarVacio: true,
		index: 5,
		LargoCodigo: 3,
		LargoTexto: 9,
		Grupo_Validacion: "ValidarGestionProductos"
	}
	).then(function (Datos) {
		$scope.txtTarifasImpuesto1 = Datos;
	});

	$("#txtEAN").dxTextBox({
		tabIndex: 6,
		onValueChanged: function (data) {
			Datos_StrEAN = data.value;
		}
	});


	$("#txtPrecioVenta").dxNumberBox({
		value: 0,
		tabIndex: 7,
		format: {
			type: "fixedPoint",
			precision: ptro_gen_valor_decimales
		},
		onValueChanged: function (data) {
			Datos_IntPrecioVenta = data.value;
		}
	}).dxValidator({
		validationGroup: ValidarGestionProductos,
		validationRules: [{
			type: "required",
			message: "Debe Indicar el precio o ingresar el valor cero(0)"
		}]
	});

	$("#txtImpConsumo").dxNumberBox({
		value: 0,
		tabIndex: 8,
		format: {
			type: "fixedPoint",
			precision: ptro_gen_valor_decimales
		},
		onValueChanged: function (data) {
			Datos_IntImpConsumo = data.value;
		}
	});

	SrvComboTabla.ObtenerFiltro({
		Nombre: 'AIU',
		urlapi: 'api/DatosFijos/AIU/',
		ValidarVacio: true,
		index: 9,
		LargoCodigo: 3,
		LargoTexto: 9,
	}).then(function (Datos) {
		$scope.txtAIU = Datos;
		txt_hgi_AIU = "0";
	});

	//Botoón guardar
	$("#BtnGuardarProducto").dxButton({
		tabIndex: 10,
		icon: 'save',
		text: "Guardar",
		type: "default",
		validationGroup: ValidarGestionProductos,
		onClick: function (e) {
			var result = e.validationGroup.validate();
			if (result.isValid) {
				GuardarProducto();
			}
		}
	});

	//Guardar Producto
	function GuardarProducto() {
		//Nuevo
		if (Proceso == "Nuevo") {
			var ObjProducto = ({
				StrIdProducto: Datos_StrIdProducto,
				StrDescripcion: Datos_StrDescripcion,
				StrUnidad: txt_hgi_Unidad,
				IntIva: txt_hgi_TarifaIva,
				IntRetencion: txt_hgi_TarifasRteFte,
				IntImpuesto1: txt_hgi_TarifaImpto1,
				Strauxiliar: Datos_StrEAN,
				IntPrecio1: Datos_IntPrecioVenta,
				IntImpConsumo: Datos_IntImpConsumo,
				IntAIU: txt_hgi_AIU

			});

			SrvProductos.Guardar(ObjProducto).then(function (data) {


				var NuevoProducto = [
								{
									StrIdProducto: data.Datos.StrIdProducto,
									StrDescripcion: data.Datos.StrDescripcion,
									StrUnidad: data.Datos.StrUnidad,
									IntIva: data.Datos.IntIva,
									IntRetencion: data.Datos.IntRetencion,
									IntImpuesto1: data.Datos.IntImpuesto1,
									Strauxiliar: data.Datos.Strauxiliar,
									IntPrecio1: data.Datos.IntPrecio1,
									IntImpConsumo: data.Datos.IntImpConsumo,
									IntAIU: data.Datos.IntAIU,

								}];
				CodigoProductoGlobal = data.Datos.StrIdProducto;
				$rootScope.cargarProductos(NuevoProducto);
				FocoRegistro(data.Datos.StrIdProducto);
				$("#gridProductos").dxDataGrid("instance").refresh();
				$("#gridProductos").dxDataGrid("instance").focus();

				//Cierro la vista modal
				//cerrarModal('modal_Productos');
				$("#PnlGridProducctos").show();
				$("#PnlGestionProducctos").hide();
				LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
			}, function (response) {
				$('#txtStrIdProducto').focus();
			});
		}
		//Editar
		if (Proceso == "Editar") {

			var ObjProducto = ({
				StrIdProducto: Datos_StrIdProducto,
				StrDescripcion: Datos_StrDescripcion,
				StrUnidad: txt_hgi_Unidad,
				IntIva: txt_hgi_TarifaIva,
				IntRetencion: txt_hgi_TarifasRteFte,
				IntImpuesto1: txt_hgi_TarifaImpto1,
				Strauxiliar: Datos_StrEAN,
				IntPrecio1: Datos_IntPrecioVenta,
				IntImpConsumo: Datos_IntImpConsumo,
				IntAIU: txt_hgi_AIU
			});

			SrvProductos.Editar(ObjProducto, CodigoProductoGlobal).then(function (data) {

				var ProductoActualizado =


								{
									StrIdProducto: data.Datos.StrIdProducto,
									StrDescripcion: data.Datos.StrDescripcion,
									StrUnidad: data.Datos.StrUnidad,
									IntIva: data.Datos.IntIva,
									IntRetencion: data.Datos.IntRetencion,
									IntImpuesto1: data.Datos.IntImpuesto1,
									Strauxiliar: data.Datos.Strauxiliar,
									IntPrecio1: data.Datos.IntPrecio1,
									IntImpConsumo: data.Datos.IntImpConsumo,
									IntAIU: data.Datos.IntAIU,
								}



				//Si solo cambio datos del Producto, entonces solo hacemos update
				AlmacenProductos.push([{
					type: "update",
					key: data.Datos.StrIdProducto,
					data: ProductoActualizado
				}]);

				limpiarProducto();
				FocoRegistro(data.Datos.StrIdProducto);
				$("#gridProductos").dxDataGrid("instance").refresh();
				$("#gridProductos").dxDataGrid("instance").focus();
				//Cierro la vista modal				
				//cerrarModal('modal_Productos');
				$("#PnlGridProducctos").show();
				$("#PnlGestionProducctos").hide();
				LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
			}, function (response) {
				$('#txtStrIdProducto').focus();
			});
		}

	}


	function FocoRegistro(registro) {
		setTimeout(function () {
			$("#gridProductos").dxDataGrid({ focusedRowKey: registro });
		}, 500);
	}

	//Nuevo
	$rootScope.nuevoProducto = function () {
		limpiarProducto();
		Proceso = "Nuevo";
		$('input[accesskey="StrIdProducto"]').attr('id', 'txtStrIdProducto');
		setTimeout(function () {
			$('#txtStrIdProducto').focus();
		}, 500);
	}

	//Editar
	$rootScope.editarProducto = function (data) {
		CodigoProductoGlobal = data.Producto;

		$("#txtIdProducto").dxTextBox({ value: data.StrIdProducto });
		$("#txtDescripcion").dxTextBox({ value: data.StrDescripcion });
		Set_Unidad(data.StrUnidad);
		Set_TarifaIva(data.IntIva);
		Set_TarifasRteFte(data.IntRetencion);
		Set_TarifaImpto1(data.IntImpuesto1)
		$("#txtEAN").dxTextBox({ value: data.Strauxiliar });
		$("#txtPrecioVenta").dxNumberBox({ value: data.IntPrecio1 });
		Proceso = "Editar";
		//Deshabilitamos el control de cogido
		$("#txtIdProducto").dxTextBox({ disabled: true });
		setTimeout(function () {
			//Enviamos el foco a la descripción del registro
			$('input[name="controlDescripcion"]').focus();
		}, 500);
		$("#txtImpConsumo").dxNumberBox({ value: data.IntImpConsumo });
		Set_AIU(data.IntAIU);
	}

	//Limpia la pantalla para crear nuevo registro
	limpiarProducto = function () {
		$("#txtIdProducto").dxTextBox({ disabled: false });
		$("#txtIdProducto").dxTextBox({ value: "" });
		$("#txtDescripcion").dxTextBox({ value: "" });
		Set_Unidad("");
		Set_TarifaIva("");
		Set_TarifasRteFte("");
		Set_TarifaImpto1("");
		$("#txtEAN").dxTextBox({ value: "" });
		$("#txtPrecioVenta").dxNumberBox({ value: "" });
		$("#txtImpConsumo").dxNumberBox({ value: "" });
		Set_AIU("");
		Proceso = "Nuevo";
		$('.validation-summary-errors').remove();
	}

	$("#BtnCancelarProducto").dxButton({
		tabIndex: 4,
		icon: "close",
		text: "Cerrar",
		type: "normal",
		onClick: function (e) {
			$("#PnlGridProducctos").show();
			$("#PnlGestionProducctos").hide();
		}
	});

	document.addEventListener('keyup', function (evt) {
		//Validamos tecla F2 para actualizar
		if (evt.key == 'F2' && Editar == "visibility") {
			//Validamos si la clave primaria del maestro esta llena
			if (CodigoProductoGlobal != undefined && CodigoProductoGlobal != "") {
				AlmacenProductos.byKey(CodigoProductoGlobal)
					.done(function (data) {
						//abrirModal('modal_Productos');
						$("#PnlGridProducctos").hide();
						$("#PnlGestionProducctos").show();
						$rootScope.editarProducto(data);
					})
					.fail(function (error) {
						console.log(error);
					});
			}
		}

	});



});

//Gestionar consulta y edición
function ProductosIrAConsulta() {
	$("#PnlGridProducctos").show();
	$("#PnlGestionProducctos").hide();
}

function ProductosIrAGestion() {
	$("#PnlGridProducctos").hide();
	$("#PnlGestionProducctos").show();
}