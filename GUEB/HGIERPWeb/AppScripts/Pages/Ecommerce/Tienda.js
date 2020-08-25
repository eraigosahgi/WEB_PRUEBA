var AppCarroCompras = angular.module('AppCarroCompras', ['dx']);
AppCarroCompras.controller('ControllerCarroCompras', function ControllerCarroCompras($scope, $http, $location) {

	var contador = 0;
	var codigo_tercero, lista_productos = [], lista_seleccion = [], codigo_categoria = "*", codigo_parametro1 = "*", numero_pagina = 0, cantidad_omision = 0, cantidad_registros = 20,
	filtra_precios = false, menor_precio = 0, mayor_precio = 0, tipo_filtro = 0, texto_busqueda = "*", orden_datos = 0, codigo_transaccion = "", plantilla_ecommerce;

	sessionStorage.setItem("PlantillaEcommerce", 2);

	$(document).ready(function () {
		//Check to see if the window is top if not then display button
		$(window).scroll(function () {
			if ($(this).scrollTop() > 100) {
				$('.scrollToTop').fadeIn();
			} else {
				$('.scrollToTop').fadeOut();
			}
		});
		//Click event to scroll to top
		$('.scrollToTop').click(function () {
			$('html, body').animate({ scrollTop: 0 }, 800);
			return false;
		});
	});

	$('#DivMenu').animate({
		width: 'toggle'
	});

	plantilla_ecommerce = sessionStorage.getItem("PlantillaEcommerce");

	if (plantilla_ecommerce == null || plantilla_ecommerce == undefined || plantilla_ecommerce == '')
		plantilla_ecommerce = 1;

	CargarProductos(false);

	CargarFiltros();

	//SrvCategoriasProducto.ObtenerCategoriasProd(true, true).then(function (response) {

	var lista_categorias = [];

	var data_default = {
		Descripcion: "Todos",
		Estado: true,
		IdCategoria: "*",
		IdCategoriaPadre: -1,
		Menu: true,
	};

	lista_categorias.push(data_default);

	for (var i = 0; i < Categorias.length; i++) {

		var id_padre = 0;

		if (Categorias[i].IdCategoriaPadre == "0" || (Categorias[i].IdCategoria == Categorias[i].IdCategoriaPadre))
			id_padre = -1;
		else
			id_padre = Categorias[i].IdCategoriaPadre;

		var data = {
			Descripcion: Categorias[i].Descripcion,
			Estado: Categorias[i].Estado,
			IdCategoria: Categorias[i].IdCategoria,
			IdCategoriaPadre: id_padre,
			Menu: Categorias[i].Menu,
		};

		lista_categorias.push(data);
	}

	$("#ListCategorias").dxTreeList({
		dataSource: lista_categorias,
		keyExpr: "IdCategoria",
		parentIdExpr: "IdCategoriaPadre",
		autoExpandAll: false,
		rootValue: -1,
		showBorders: false,
		showColumnHeaders: false,
		showColumnLines: false,
		showRowLines: false,
		wordWrapEnabled: true,
		selection: {
			mode: "single",
			recursive: false
		},
		columns: [{
			dataField: "Descripcion"
		}
		],
		onSelectionChanged: function (e) {
			codigo_categoria = e.selectedRowsData[0].IdCategoria;
			CargarProductos(true);
		}
	});

	//});

	//SrvParametrosProducto.ObtenerPrm1Producto("*").then(function (response) {

	var lista_parametros = [];

	var data_default = {
		Codigo: "*",
		IdCategoriaPadre: -1,
		Descripcion: "Todos",
	};
	lista_parametros.push(data_default);

	for (var i = 0; i < Parametro1.length; i++) {
		var data = {
			Codigo: Parametro1[i].Codigo,
			IdCategoriaPadre: -1,
			Descripcion: Parametro1[i].Descripcion,
		}
		lista_parametros.push(data);
	}

	$("#ListParametros").dxTreeList({
		dataSource: lista_parametros,
		keyExpr: "Codigo",
		parentIdExpr: "IdCategoriaPadre",
		autoExpandAll: false,
		rootValue: -1,
		showBorders: false,
		showColumnHeaders: false,
		showColumnLines: false,
		showRowLines: false,
		wordWrapEnabled: true,
		selection: {
			mode: "single",
			recursive: false
		},
		columns: [{
			dataField: "Descripcion"
		},
		],
		onSelectionChanged: function (e) {
			codigo_parametro1 = e.selectedRowsData[0].Codigo;
			CargarProductos(true);
		}
	});

	//});


	function CargarFiltros() {
		$("#FiltrosEcommerce").show();
		$("#ListaProductosEcommerce").show();

		$('#items_carrito').text("Mi Carrito (0)");

		//Filtro Ordenar.
		$("#SelectOrdenBusqueda").dxSelectBox({
			placeholder: "Ordenar por",
			displayExpr: "Texto",
			dataSource: OrdenBusqueda,
			onValueChanged: function (data) {
				numero_pagina = 0;
				cantidad_omision = 0;
				orden_datos = data.value.Codigo;
				if (data.value.Codigo != undefined) {
					CargarProductos(true);
				}
			}
		});
		$scope.TextoPrm1 = "Marca";
		/*SrvDatosSesion.ObtenerEmpresaSesion().then(function (response) {

			if (response.ProductoDescripcionPrm1 == null || response.ProductoDescripcionPrm1 == '') {
				$scope.TextoPrm1 = "Parámetros";
			} else {
				$scope.TextoPrm1 = response.ProductoDescripcionPrm1;
			}

		}, function errorCallback(response) {
			$('#wait').hide();
			CargarAlerta('Alerta', response, 'warning', 'Aceptar');
		});*/

		//Filtros de búsqueda.
		$("#SelectTipoFiltro").dxSelectBox({
			placeholder: "Seleccione un Item",
			displayExpr: "Texto",
			dataSource: TipoFiltro,
			onValueChanged: function (data) {
				tipo_filtro = data.value.Codigo;
				ValidarCampo('SelectTipoFiltro', false);
			}
		});

		$("#TextoBusqueda").dxTextBox({
			placeholder: 'Ingrese el filtro de búsqueda',
			showClearButton: true,
			onValueChanged: function (data) {
				texto_busqueda = data.value;
				ValidarCampo('TextoBusqueda', false);
			}
		});


		$("#BotonLimpiarSeleccion").dxButton({
			type: 'default',
			icon: 'trash',
			text: 'Vaciar Carrito',
			useSubmitBehavior: false,
			onClick: function (e) {

				$("#SelectOrdenBusqueda").dxSelectBox({
					value: ''
				});
				$("#SelectTipoFiltro").dxSelectBox({
					value: ''
				});
				$("#TextoBusqueda").dxTextBox({
					value: ''
				});

				codigo_categoria = "*";
				codigo_parametro1 = "*";
				numero_pagina = 0;
				cantidad_omision = 0;

				tipo_filtro = 0;
				texto_busqueda = "*";
				orden_datos = 0;

				sessionStorage.removeItem("SeleccionEcommerce");
				$('#items_carrito').text("Mi Carrito (0)");

				lista_productos = [];

				CargarProductos(true);
			}
		});

		//Botones panel de filtros.
		$("#BotonLimpiarFiltros").dxButton({
			type: 'default',
			icon: 'clear',
			text: 'Limpiar Filtros',
			useSubmitBehavior: false,
			onClick: function (e) {

				$("#SelectOrdenBusqueda").dxSelectBox({
					value: ''
				});
				$("#SelectTipoFiltro").dxSelectBox({
					value: ''
				});
				$("#TextoBusqueda").dxTextBox({
					value: ''
				});
				codigo_categoria = "*";
				codigo_parametro1 = "*";
				numero_pagina = 0;
				cantidad_omision = 0;
				tipo_filtro = 0;
				texto_busqueda = "*";
				orden_datos = 0;

				lista_productos = [];

				CargarProductos(true);

			}
		});

		$("#BotonFiltrar").dxButton({
			type: 'default',
			icon: 'filter',
			text: 'Filtrar',
			onClick: function (e) {

				if (ValidarCamposbusqueda()) {

					numero_pagina = 0;
					cantidad_omision = 0;

					CargarProductos(true);
				}
			}
		});

		$("#BotonContinuar").dxButton({
			type: 'default',
			icon: 'arrowright',
			text: 'Continuar',
			onClick: function (e) {

				var seleccion_session = sessionStorage.getItem("SeleccionEcommerce");

				if (seleccion_session == null || seleccion_session == undefined || seleccion_session == '') {

					$('#InfoSeleccionProductos').hide();
					CargarAlerta('Alerta', "Debe seleccionar al menos un producto para continuar con el proceso.", 'info', 'Aceptar');
				} else {
					lista_seleccion = JSON.parse(seleccion_session);
					if (lista_seleccion.length == 0) {
						CargarAlerta('Alerta', "Debe seleccionar al menos un producto para continuar con el proceso.", 'info', 'Aceptar');
					} else {
						window.location.assign("DocumentoDetalles.aspx");
					}
				}
			}
		});
	}

	//Carga la lista de productos, según los filtros.
	function CargarProductos(limpiar_lista) {

		if (limpiar_lista == true) {
			lista_productos = [];
			contador = 0;
		}

		if (numero_pagina > 0)
			cantidad_omision = numero_pagina * cantidad_registros;

		if ((texto_busqueda == null || texto_busqueda == undefined || texto_busqueda == "*") && tipo_filtro > 0) {
			$("#SelectTipoFiltro").dxSelectBox({
				value: ''
			});
			tipo_filtro = 0;
			texto_busqueda = "*";
		}

		//calcula_precio: indica si debe calcular o no el precio de los productos.
		//filtra_precios: indica si se filtra por rango de precios.
		//tipo_filtro: indica el filtro de búsqueda 1-> Código - 2->Descripción
		//orden_datos orden ascendente 1: codigo, 2: descripción, 3: precio
		//Código de la transacción, para calculo de valores
		//codigo_producto, codigo_categoria, codigo_parametro1, ruta_ws, codigo_tercero, tipo_tercero, calcula_precio, cantidad_registros, cantidad_omision, filtra_precios, menor_precio, mayor_precio, cargar_todo, tipo_filtro, texto_filtro, orden_datos, codigo_transaccion
		//SrvEcommerce.ObtenerResumenEcommerce().then(function (response) {

			$("#BotonCargarMas").dxButton({
				text: 'Más Productos',
				type: 'default',
				icon: 'chevrondown',
				visible: (Productos.length == 0 || Productos.length < cantidad_registros) ? false : true,
				onClick: function (e) {
					numero_pagina = numero_pagina + 1;
					CargarProductos();
				}
			});

			if (numero_pagina == 0 && Productos.length == 0)
				CargarAlerta('Alerta', 'No se encontraron productos configurados para el carrito de compras', 'info', 'Aceptar');

			if (limpiar_lista == true && Productos.length == 0) {
				CargarAlerta('Alerta', 'No se encontraron datos para los filtros especificados', 'info', 'Aceptar');
				$scope.ListaProductos = null;
			} else {

				for (var i = 0; i < Productos.length; i++) {

					var find = ' ';
					var re = new RegExp(find, 'g');
					contador++;
					var data = {
						Categorias: Productos[i].Categorias,
						CodigoProducto: Productos[i].CodigoProducto,
						CodigoControl: "CodigoControl" + contador,
						DescripcionProducto: Productos[i].DescripcionProducto,
						ImagenPrincipalUrl: (Productos[i].ImagenPrincipalUrl == null || Productos[i].ImagenPrincipalUrl == "") ? "../../../assets/img/producto-sin-imagen.png" : response[i].ImagenPrincipalUrl,
						IvaProducto: Productos[i].IvaProducto,
						Parametro1Codigo: Productos[i].Parametro1Codigo,
						Parametro1Descripcion: Productos[i].Parametro1Descripcion,
						PrecioBase: Productos[i].PrecioBase,
						PrecioProducto: Productos[i].PrecioProducto,
						ProductosImagenUrl: Productos[i].ProductosImagenUrl,
						ValorDescuento: Productos[i].ValorDescuento,
						ValorIva: Productos[i].ValorIva,
						CantidadProducto: 0,
						CodigoUnidadPrincipal: Productos[i].CodigoUnidadPrincipal
					};

					lista_productos.push(data);
				}

				if (plantilla_ecommerce == 1)
					$scope.ListaProductosPlantilla1 = lista_productos;
				else if (plantilla_ecommerce == 2)
					$scope.ListaProductosPlantilla2 = lista_productos;

			}

		
		/*}, function errorCallback(response) {
			$('#wait').hide();
			CargarAlerta('Alerta', response, 'warning', 'Aceptar');

			$("#BotonFiltrar").dxButton({
				disabled: true
			});
			$("#BotonContinuar").dxButton({
				disabled: true
			});

		});*/


	}


	$scope.CargarControlesCantidad = function () {

		var id_dxNumber = "CantPlantilla" + plantilla_ecommerce, cantidad_item;


		var seleccion_session = [], lista_seleccion = [], count;
		seleccion_session = sessionStorage.getItem("SeleccionEcommerce");

		if (seleccion_session == null || seleccion_session == undefined || seleccion_session == '') {
			count = 0;
		} else {
			count = lista_seleccion.length;
			lista_seleccion = JSON.parse(seleccion_session);
		}

		for (var i = 0; i < lista_productos.length; i++) {

			cantidad_item = "";

			document.getElementById("PanelAgregadoPlantilla" + plantilla_ecommerce + lista_productos[i].CodigoProducto).style.visibility = "hidden";

			for (var count = 0; count < lista_seleccion.length; count++) {
				if (lista_seleccion[count].CodigoProducto == lista_productos[i].CodigoProducto) {
					cantidad_item = lista_seleccion[count].CantidadProducto;
					document.getElementById("PanelAgregadoPlantilla" + plantilla_ecommerce + lista_productos[i].CodigoProducto).style.visibility = "visible";

					break;
				}
			}


			$("#" + id_dxNumber + lista_productos[i].CodigoControl).dxNumberBox({
				min: 1,
				value: (cantidad_item > 0) ? cantidad_item : 1,				
				name: "id_dxNumber" + lista_productos[i].CodigoControl,
			});
		}
	}

	function ValidarCamposbusqueda() {

		if (tipo_filtro == 0 || tipo_filtro == undefined || tipo_filtro == null) {
			ValidarCampo('SelectTipoFiltro', true);
			return false;
		}

		if (texto_busqueda == "*" || texto_busqueda == undefined || texto_busqueda == null || texto_busqueda == '') {
			ValidarCampo('TextoBusqueda', true);
			return false;
		}

		return true;
	}

	function ValidarCamposPrecios() {

		if (mayor_precio == 0 || mayor_precio == undefined || mayor_precio == null) {
			ValidarCampo('SelectPrecioMayor', true);
			return false;
		}

		return true;
	}

	function ValidarCampo(nombre_control, invalido) {

		if (invalido == true) {
			$('#' + nombre_control).addClass('dx-invalid');
			return false;
		} else {
			$('#' + nombre_control).removeClass('dx-invalid');
			return true;
		}
	};

	$scope.AgregarProducto = function AgregarProducto(datos_producto) {

		var i, agrega_producto = true;
		var seleccion_session = [];
		seleccion_session = sessionStorage.getItem("SeleccionEcommerce");

		var id_dxNumber = "CantPlantilla" + plantilla_ecommerce + datos_producto.CodigoControl;
		var cantidad_item = $("#" + id_dxNumber).dxNumberBox('instance').option('value');

		if (seleccion_session == null || seleccion_session == undefined || seleccion_session == '') {
			i = 0;
		} else {
			i = lista_seleccion.length;
			lista_seleccion = JSON.parse(seleccion_session);
		}

		for (var i = 0; i < lista_seleccion.length; i++) {

			if (lista_seleccion[i].CodigoProducto == datos_producto.CodigoProducto) {
				agrega_producto = false;

				if (cantidad_item == 0) {
					//Cargar alerta para eliminar producto

					swal({
						title: 'Actualización Producto',
						text: 'LA cantidad ingresada para el producto ' + datos_producto.CodigoProducto + " - " + datos_producto.DescripcionProducto + ' es igual a cero, ¿Desea eliminar el producto?',
						type: 'info',
						showCancelButton: true,
						confirmButtonText: 'Aceptar',
						cancelButtonText: 'Cancelar',
						animation: 'pop',
						html: true,
						closeOnConfirm: false
					}, function (isConfirm) {
						if (isConfirm) {
							swal.close();
							lista_seleccion.splice(i, 1);
							sessionStorage.setItem("SeleccionEcommerce", JSON.stringify(lista_seleccion));
							$('#items_carrito').text("Mi Carrito (" + lista_seleccion.length + ")");

							document.getElementById("PanelAgregadoPlantilla" + plantilla_ecommerce + datos_producto.CodigoProducto).style.visibility = "hidde";

							DevExpress.ui.notify("El producto " + datos_producto.CodigoProducto + " - " + datos_producto.DescripcionProducto + " fue eliminado de su carrito.", 'info', 3000);
						} else
							swal.close();
					});


				} else {
					//Valida si la cantidad es diferente de la actual y actualiza.
					if (datos_producto.CantidadProducto != cantidad_item) {
						lista_seleccion[i].CantidadProducto = cantidad_item;
						sessionStorage.setItem("SeleccionEcommerce", JSON.stringify(lista_seleccion));

						DevExpress.ui.notify("El producto " + datos_producto.CodigoProducto + " - " + datos_producto.DescripcionProducto + " ha sido actualizado.", 'info', 3000);

					}
				}
				break;
			}
		}

		if (agrega_producto) {

			datos_producto.CantidadProducto = cantidad_item;

			$("#" + id_dxNumber).dxNumberBox({
				value: datos_producto.CantidadProducto
			});

			lista_seleccion.push(datos_producto);
			sessionStorage.setItem("SeleccionEcommerce", JSON.stringify(lista_seleccion));
			$('#items_carrito').text("Mi Carrito (" + lista_seleccion.length + ")");

			$scope.SeleccionProductos = lista_seleccion;

			document.getElementById("PanelAgregadoPlantilla" + plantilla_ecommerce + datos_producto.CodigoProducto).style.visibility = "visible";

			DevExpress.ui.notify("El producto " + datos_producto.CodigoProducto + " - " + datos_producto.DescripcionProducto + " fue agregado a su carrito.", 'warning', 3000);
		}
	}

});


var Productos = [
{ CodigoProducto: '0', CodigoControl: '0', DescripcionProducto: 'Descripción Producto', PrecioProducto: 10000, ImagenPrincipalUrl: '' },
{ CodigoProducto: '1', CodigoControl: '1', DescripcionProducto: 'Descripción Producto', PrecioProducto: 10000, ImagenPrincipalUrl: '' },
{ CodigoProducto: '2', CodigoControl: '2', DescripcionProducto: 'Descripción Producto', PrecioProducto: 10000, ImagenPrincipalUrl: '' },
{ CodigoProducto: '3', CodigoControl: '3', DescripcionProducto: 'Descripción Producto', PrecioProducto: 10000, ImagenPrincipalUrl: '' },
{ CodigoProducto: '4', CodigoControl: '4', DescripcionProducto: 'Descripción Producto', PrecioProducto: 10000, ImagenPrincipalUrl: '' },
{ CodigoProducto: '5', CodigoControl: '6', DescripcionProducto: 'Descripción Producto', PrecioProducto: 10000, ImagenPrincipalUrl: '' },
{ CodigoProducto: '6', CodigoControl: '6', DescripcionProducto: 'Descripción Producto', PrecioProducto: 10000, ImagenPrincipalUrl: '' },
{ CodigoProducto: '7', CodigoControl: '7', DescripcionProducto: 'Descripción Producto', PrecioProducto: 10000, ImagenPrincipalUrl: '' },
{ CodigoProducto: '8', CodigoControl: '8', DescripcionProducto: 'Descripción Producto', PrecioProducto: 10000, ImagenPrincipalUrl: '' },
]

var Categorias = [
{ IdCategoria: '0', IdCategoriaPadre: '0', Descripcion: 'No Categoria', Estado: true, Menu: true },
{ IdCategoria: '1', IdCategoriaPadre: '0', Descripcion: 'Canasta Familiar', Estado: true, Menu: true },
{ IdCategoria: '10', IdCategoriaPadre: '1', Descripcion: 'Enlatados', Estado: true, Menu: true },
{ IdCategoria: '101', IdCategoriaPadre: '1', Descripcion: 'Confitería', Estado: true, Menu: true },
{ IdCategoria: '1020', IdCategoriaPadre: '1020', Descripcion: 'Accesorios', Estado: true, Menu: true },
{ IdCategoria: '1021', IdCategoriaPadre: '1020', Descripcion: 'Relojería', Estado: true, Menu: true },
{ IdCategoria: '1022', IdCategoriaPadre: '1020', Descripcion: 'Joyería', Estado: true, Menu: true },
{ IdCategoria: '1023', IdCategoriaPadre: '1020', Descripcion: 'Repuestos', Estado: true, Menu: true },
{ IdCategoria: '1024', IdCategoriaPadre: '1020', Descripcion: 'Hombre', Estado: true, Menu: true },
{ IdCategoria: '1025', IdCategoriaPadre: '1020', Descripcion: 'Mujer', Estado: true, Menu: true },
{ IdCategoria: '1026', IdCategoriaPadre: '1020', Descripcion: 'Unisex', Estado: true, Menu: true },
{ IdCategoria: '11', IdCategoriaPadre: '1', Descripcion: 'Congelados', Estado: true, Menu: true },
{ IdCategoria: '12', IdCategoriaPadre: '1', Descripcion: 'Pastas', Estado: true, Menu: true },
{ IdCategoria: '13', IdCategoriaPadre: '1', Descripcion: 'Granos', Estado: true, Menu: true },
{ IdCategoria: '14', IdCategoriaPadre: '1', Descripcion: 'Carnes frías', Estado: true, Menu: true },
{ IdCategoria: '15', IdCategoriaPadre: '1', Descripcion: 'Lácteos', Estado: true, Menu: true },
];

var Parametro1 = [
{ Codigo: '0', Descripcion: 'General' },
{ Codigo: '1', Descripcion: 'Marca 1' },
{ Codigo: '2', Descripcion: 'Marca 2' },
{ Codigo: '3', Descripcion: 'Marca 3' },
{ Codigo: '4', Descripcion: 'Marca 4' },
{ Codigo: '5', Descripcion: 'Marca 5' },
{ Codigo: '6', Descripcion: 'Marca 6' },
];

var OrdenBusqueda =
[
{ Codigo: "1", Texto: 'Código' },
{ Codigo: "2", Texto: 'Descripción' },
{ Codigo: "3", Texto: 'Precio' }
];

var TipoFiltro =
[
{ Codigo: "1", Texto: 'Código' },
{ Codigo: "2", Texto: 'Descripción' }
];