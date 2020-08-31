var app = angular.module('app', ['dx', 'AppSrvLicenciamiento', 'AppSrvAutenticacion', "AppSrvProductos"]);
app.controller('ControllerCarroCompras', function ControllerCarroCompras($scope, $rootScope, $http, $location, SrvLicenciamiento, SrvAutenticacion, SrvProdParametro1, SrvCategoriasProd, SrvProductos) {

	//REVISAR ORDERBY EN CONSULTA DE PRODUCTOS.

	var contador = 0;
	var codigo_tercero, lista_productos = [], lista_seleccion = [], codigo_categoria = "*", codigo_parametro1 = "*", numero_pagina = 0, cantidad_omision = 0, cantidad_registros = 30,
	filtra_precios = false, menor_precio = 0, mayor_precio = 0, tipo_filtro = 0, texto_busqueda = "*", orden_datos = 0, codigo_transaccion = "", plantilla_ecommerce;

	SrvLicenciamiento.ValidacionLicenciaEcommerce().then(function (response) {

		try {

			if (response != null) {
				if (response.Notificacion != null) {
					if (response.Notificacion.Codigo != 0) {
						throw new Error(response.Notificacion.Mensaje);
					}
				}

				if (response.DatosAdicionales != null) {
					if (response.DatosAdicionales.RutaServiciosWeb == null || response.DatosAdicionales.RutaServiciosWeb == "")
						throw new Error("No se encontró registrada una dirección IP en la licencia.");
					else {
						sessionStorage.setItem("RutaServicios", response.DatosAdicionales.RutaServiciosWeb);

						SrvAutenticacion.AuthenticationEcommerce(response).then(function (response) {

							sessionStorage.setItem("Token", response.JwtToken);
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

							SrvCategoriasProd.ObtenerSinPermiso(true, true).then(function (response) {
								var lista_categorias = [];

								var data_default = {
									StrDescripcion: "Todos",
									Estado: true,
									StrIdCategoria: "*",
									StrIdCategoriaPadre: -1,
									IntMenu: true,
								};

								lista_categorias.push(data_default);

								for (var i = 0; i < response.length; i++) {

									var id_padre = 0;

									if (response[i].StrIdCategoriaPadre == "0" || (response[i].StrIdCategoria == response[i].StrIdCategoriaPadre))
										id_padre = -1;
									else
										id_padre = response[i].StrIdCategoriaPadre;

									var data = {
										StrDescripcion: response[i].StrDescripcion,
										Estado: response[i].IntEstado,
										StrIdCategoria: response[i].StrIdCategoria,
										StrIdCategoriaPadre: id_padre,
										IntMenu: response[i].IntMenu,
									};

									lista_categorias.push(data);
								}

								$("#ListCategorias").dxTreeList({
									dataSource: lista_categorias,
									keyExpr: "StrIdCategoria",
									parentIdExpr: "StrIdCategoriaPadre",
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
										dataField: "StrDescripcion"
									}
									],
									onSelectionChanged: function (e) {
										codigo_categoria = e.selectedRowsData[0].StrIdCategoria;
										CargarProductos(true);
									}
								});

							});

							SrvProdParametro1.ObtenerSinPermiso().then(function (response) {

								var lista_parametros = [];

								var data_default = {
									Codigo: "*",
									IdCategoriaPadre: -1,
									Descripcion: "Todos",
								};
								lista_parametros.push(data_default);

								for (var i = 0; i < response.length; i++) {
									var data = {
										Codigo: response[i].Codigo,
										IdCategoriaPadre: -1,
										Descripcion: response[i].Descripcion,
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

							});

						}, function errorCallback(response) {
							$('#wait').hide();
							swal.fire({
								title: 'Notificación', text: response, type: 'warning', buttonsStyling: false, confirmButtonClass: 'btn btn-warning',
							});
						});
					}
				}
			}
			else
				throw new Error("No se encontró la licencia de uso del producto.");

		} catch (e) {
			$('#wait').hide();
			swal.fire({
				title: 'Notificación', text: e.message, type: 'warning', buttonsStyling: false, confirmButtonClass: 'btn btn-warning',//cancelButtonClass: 'btn btn-light'
			});
		}

		function CargarFiltros() {
			$("#FiltrosEcommerce").show();
			$("#ListaProductosEcommerce").show();

			//Validar información en sessionStorage para la carga de items en mi carrito

			CargarResumenCarrito();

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
				text: 'Limpiar Carrito',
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
					lista_productos = [];
					lista_seleccion = []
					CargarResumenCarrito();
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

			$("#BotonFinalizarCompra").dxButton({
				type: 'default',
				icon: 'arrowright',
				text: 'Finalizar Compra',
				onClick: function (e) {
					var seleccion_session = sessionStorage.getItem("SeleccionEcommerce");

					if (seleccion_session == null || seleccion_session == undefined || seleccion_session == '') {

						$('#InfoSeleccionProductos').hide();
						LoadSwalBasic('warning', 'Notificación', 'Debe seleccionar al menos un producto para continuar con el proceso', 'btn btn-warning', 'Aceptar');
					} else {
						lista_seleccion = JSON.parse(seleccion_session);
						if (lista_seleccion.length == 0) {
							LoadSwalBasic('warning', 'Notificación', 'Debe seleccionar al menos un producto para continuar con el proceso', 'btn btn-warning', 'Aceptar');
						} else {
							window.location.assign("DocumentoDetalles.aspx");
						}
					}
				}
			});

			$("#BotonContinuar").dxButton({
				type: 'default',
				icon: 'arrowright',
				text: 'Finalizar Compra',
				onClick: function (e) {

					var seleccion_session = sessionStorage.getItem("SeleccionEcommerce");

					if (seleccion_session == null || seleccion_session == undefined || seleccion_session == '') {

						$('#InfoSeleccionProductos').hide();
						LoadSwalBasic('warning', 'Notificación', 'Debe seleccionar al menos un producto para continuar con el proceso', 'btn btn-warning', 'Aceptar');
					} else {
						lista_seleccion = JSON.parse(seleccion_session);
						if (lista_seleccion.length == 0) {
							LoadSwalBasic('warning', 'Notificación', 'Debe seleccionar al menos un producto para continuar con el proceso', 'btn btn-warning', 'Aceptar');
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
			//codigo_producto, codigo_categoria, codigo_parametro1, ruta_ws, calcula_precio, cantidad_registros, cantidad_omision, filtra_precios, menor_precio, mayor_precio, , tipo_filtro, texto_filtro, orden_datos,valida_permiso
			SrvProductos.ObtenerEcommerce("*", codigo_categoria, codigo_parametro1, sessionStorage.getItem("RutaServicios"), cantidad_registros, cantidad_omision, filtra_precios, menor_precio, mayor_precio, tipo_filtro, texto_busqueda, orden_datos, true).then(function (response) {

				$("#BotonCargarMas").dxButton({
					text: 'Más Productos',
					type: 'default',
					icon: 'chevrondown',
					visible: (response.length == 0 || response.length < cantidad_registros) ? false : true,
					onClick: function (e) {
						numero_pagina = numero_pagina + 1;
						CargarProductos();
					}
				});

				if (numero_pagina == 0 && response.length == 0)
					LoadSwalBasic('warning', 'Notificación', 'No se encontraron productos configurados para el carrito de compras', 'btn btn-warning', 'Aceptar');

				if (limpiar_lista == true && response.length == 0) {
					LoadSwalBasic('warning', 'Notificación', 'No se encontraron datos para los filtros especificados', 'btn btn-warning', 'Aceptar');
					$scope.ListaProductos = null;
				} else {

					for (var i = 0; i < response.length; i++) {

						var find = ' ';
						var re = new RegExp(find, 'g');
						contador++;
						var data = {
							CodigoControl: "CodigoControl" + contador,
							CodigoProducto: response[i].CodigoProducto,
							DescripcionProducto: response[i].DescripcionProducto,
							ImagenPresentacion: GestionarImgPresentacion(response[i].imagenes),
							PorcentajeIva: response[i].PorcentajeIva,
							PrecioBase: response[i].PrecioBase,
							PrecioProducto: response[i].PrecioProducto,
							ValorDescuento: response[i].ValorDescuento,
							ValorIva: response[i].ValorIva,
							CantidadProducto: 0,
							PrecioTotal: 0,
							CodigoUnidadPrincipal: response[i].CodigoUnidadPrincipal,
							IdSeguridad: response[i].IdSeguridad,
							Imagenes: response[i].imagenes
						};

						lista_productos.push(data);
					}

					if (plantilla_ecommerce == 1)
						$scope.ListaProductosPlantilla1 = lista_productos;
					else if (plantilla_ecommerce == 2)
						$scope.ListaProductosPlantilla2 = lista_productos;
				}

			}, function errorCallback(response) {
				$('#wait').hide();
				LoadSwalBasic('warning', 'Notificación', response, 'btn btn-warning', 'Aceptar');

				$("#BotonFiltrar").dxButton({
					disabled: true
				});
				$("#BotonContinuar").dxButton({
					disabled: true
				});
			});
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

				CargarResumenCarrito();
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

		function GestionarImgPresentacion(imagenes) {
			var url_img = "../../../assets/img/producto-sin-imagen.png";

			if (imagenes != null && imagenes.length > 0) {
				if (imagenes[0].imagen != "")
					url_img = imagenes[0].imagen
			}

			return url_img;
		}

		function CargarResumenCarrito() {

			var total_compra = 0;

			var seleccion_session = [];
			seleccion_session = sessionStorage.getItem("SeleccionEcommerce");

			if (seleccion_session == null || seleccion_session == undefined || seleccion_session == '') {
				$('#items_carrito').text("Mi Carrito (0)");
				$scope.SeleccionProductos = [];
				$('#PanelCarritoVacio').show();
			} else {
				i = lista_seleccion.length;
				lista_seleccion = JSON.parse(seleccion_session);
				$('#PanelCarritoVacio').hide();
				$('#items_carrito').text("Mi Carrito (" + lista_seleccion.length + ")");
				$scope.SeleccionProductos = lista_seleccion;

				for (var i = 0; i < lista_seleccion.length; i++) {
					total_compra = lista_seleccion[i].PrecioTotal + total_compra;
				}
			}

			$scope.TotalCompra = total_compra;
		}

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
							text: 'La cantidad ingresada para el producto ' + datos_producto.CodigoProducto + " - " + datos_producto.DescripcionProducto + ' es igual a cero, ¿Desea eliminar el producto?',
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

								document.getElementById("PanelAgregadoPlantilla" + plantilla_ecommerce + datos_producto.CodigoProducto).style.visibility = "hidde";

								DevExpress.ui.notify("El producto " + datos_producto.CodigoProducto + " - " + datos_producto.DescripcionProducto + " fue eliminado de su carrito.", 'info', 5000);
							} else
								swal.close();
						});
					} else {
						//Valida si la cantidad es diferente de la actual y actualiza.
						if (datos_producto.CantidadProducto != cantidad_item) {
							lista_seleccion[i].CantidadProducto = cantidad_item;
							lista_seleccion[i].PrecioTotal = cantidad_item * lista_seleccion[i].PrecioProducto;

							sessionStorage.setItem("SeleccionEcommerce", JSON.stringify(lista_seleccion));

							CargarResumenCarrito();

							DevExpress.ui.notify("El producto " + datos_producto.CodigoProducto + " - " + datos_producto.DescripcionProducto + " ha sido actualizado.", 'info', 5000);
						}
					}
					break;
				}
			}

			if (agrega_producto) {

				datos_producto.CantidadProducto = cantidad_item;
				datos_producto.PrecioTotal = cantidad_item * datos_producto.PrecioProducto;

				$("#" + id_dxNumber).dxNumberBox({
					value: datos_producto.CantidadProducto
				});

				lista_seleccion.push(datos_producto);
				sessionStorage.setItem("SeleccionEcommerce", JSON.stringify(lista_seleccion));

				CargarResumenCarrito();

				document.getElementById("PanelAgregadoPlantilla" + plantilla_ecommerce + datos_producto.CodigoProducto).style.visibility = "visible";

				DevExpress.ui.notify("El producto " + datos_producto.CodigoProducto + " - " + datos_producto.DescripcionProducto + " fue agregado a su carrito.", 'warning', 5000);
			}
		}

	}, function errorCallback(response) {
		$('#wait').hide();
		swal.fire({
			title: 'Notificación', text: response, type: 'warning', buttonsStyling: false, confirmButtonClass: 'btn btn-warning',
		});
	});


	/*
	
						$("<div>").append(
						$("<label></label>").dxNumberBox({
							showSpinButtons: true,
							min: 1,
							value: options.data.CantidadProducto,
							disabled: (options.data.SaldoFinal < 0) ? true : false,
							onValueChanged: function (data) {

								var valor_total = options.data.PrecioBase * data.value;
								$('#ValorTotal' + options.data.CodigoProducto).text(fNumber.go(valor_total));

								for (var i = 0; i < lista_seleccion.length; i++) {

									if (lista_seleccion[i].CodigoProducto == options.data.CodigoProducto) {
										lista_seleccion[i].CantidadProducto = data.value;
										sessionStorage.setItem("SeleccionEcommerce", JSON.stringify(lista_seleccion));
										CargarTotales();
										break;
									}
								}
							}
						})).appendTo(container);
	*/


});


var Productos = [
{ CodigoProducto: '0', CodigoControl: '0', DescripcionProducto: 'Descripción Producto', PrecioProducto: 10000, ImagenPresentacion: '' },
{ CodigoProducto: '1', CodigoControl: '1', DescripcionProducto: 'Descripción Producto', PrecioProducto: 10000, ImagenPresentacion: '' },
{ CodigoProducto: '2', CodigoControl: '2', DescripcionProducto: 'Descripción Producto', PrecioProducto: 10000, ImagenPresentacion: '' },
{ CodigoProducto: '3', CodigoControl: '3', DescripcionProducto: 'Descripción Producto', PrecioProducto: 10000, ImagenPresentacion: '' },
{ CodigoProducto: '4', CodigoControl: '4', DescripcionProducto: 'Descripción Producto', PrecioProducto: 10000, ImagenPresentacion: '' },
{ CodigoProducto: '5', CodigoControl: '6', DescripcionProducto: 'Descripción Producto', PrecioProducto: 10000, ImagenPresentacion: '' },
{ CodigoProducto: '6', CodigoControl: '6', DescripcionProducto: 'Descripción Producto', PrecioProducto: 10000, ImagenPresentacion: '' },
{ CodigoProducto: '7', CodigoControl: '7', DescripcionProducto: 'Descripción Producto', PrecioProducto: 10000, ImagenPresentacion: '' },
{ CodigoProducto: '8', CodigoControl: '8', DescripcionProducto: 'Descripción Producto', PrecioProducto: 10000, ImagenPresentacion: '' },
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