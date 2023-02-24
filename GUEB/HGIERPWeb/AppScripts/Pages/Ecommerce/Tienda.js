var app = angular.module('app', ['dx', "ngRoute", "AppSrvComboTabla", 'AppSrvLicenciamiento', 'AppSrvAutenticacion', "AppSrvProductos", "AppSrvCiudades", "AppSrvDatosFijos", "AppSrvEmpresas"]);
app.controller('ControllerCarroCompras', function ControllerCarroCompras($scope, $rootScope, $http, $location, SrvLicenciamiento, SrvAutenticacion, SrvProdParametro1, SrvCategoriasProd, SrvProductos, SrvDatosFijos, SrvProcesosEcommerce, SrvEmpresas, SrvEcommerceComprador, SrvEcommerceDoc, SrvEcommerceEntrega) {

	//REVISAR ORDERBY EN CONSULTA DE PRODUCTOS.
	$('#DivRedesSocialesFooter').hide();
	$('#DivTerminosFooter').hide();

	$rootScope.consultarDetalleProducto = function (codigo, plantilla_params, control_params) {
		var plantilla = plantilla_params;
		var control_params = control_params;
		//document.location = "/Views/Pages/Ecommerce/Producto.html?ID=" + codigo				
		window.open("/Producto.html?ID=" + codigo, "_blank");
	}

	var contador = 0;
	var id_comprador = "00000000-0000-0000-0000-000000000000", lista_productos = [], lista_seleccion = [], codigo_categoria = "*", codigo_parametro1 = "*", numero_pagina = 0, cantidad_omision = 0, cantidad_registros = 18,
	filtra_precios = false, menor_precio = 0, mayor_precio = 0, tipo_filtro = 0, texto_busqueda = "*", orden_datos = 0, codigo_transaccion = "", plantilla_ecommerce, precio_tercero = false, actualiza_prm1 = true;

	var carga_lote = false, carga_talla = false, carga_color = false;
	var descripcion_lote = "Lote", descripcion_talla = "Talla", descripcion_color = "Color";

	if (ObtenerParametroGet("ref_doc") != "") {
		sessionStorage.setItem("ref_doc", ObtenerParametroGet("ref_doc"));
		window.location.assign('/');
	}

	$scope.CargarMenu = function () {
		SrvLicenciamiento.ValidacionLicenciaEcommerce().then(function (response_lic) {
			try {

				sessionStorage.setItem("RutaServicios", response_lic.DatosAdicionales.RutaServiciosWeb);

				SrvAutenticacion.AuthenticationEcommerce(response_lic).then(function (response) {

					if (response.JwtToken == null || response.JwtToken == "") {
						try {
							if (response.Notificacion != null)
								throw new Error(response.Notificacion.Mensaje);
							else
								throw new Error("Ha ocurrido un error en la carga de productos.");
						} catch (e) {
							$("#ListaProductosEcommerce").hide();
							$('#wait').hide();
							swal.fire({
								title: 'Notificación', text: e.message, type: 'warning', buttonsStyling: false, confirmButtonClass: 'btn btn-warning',//cancelButtonClass: 'btn btn-light'
							});
						}

					}
					else {
						sessionStorage.setItem("Token", response.JwtToken);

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

							$('.scrollToTopMenu').click(function () {
								$('html, body').animate({ scrollTop: 0 }, 800);

								var x = document.getElementById("PanelFiltrosAdicionales");
								if (x.style.display === "none") {
									x.style.display = "block";
								} else {
									x.style.display = "none";
								}

								return false;
							});
						});

						$('#DivMenu').animate({
							width: 'toggle'
						});

						if (sessionStorage.getItem("ref_doc") == null && sessionStorage.getItem("ref_doc") == undefined)
							$rootScope.RecalcularSeleccion();

						$rootScope.CargarProductos(false);
						CargarFiltros();

						SrvEmpresas.ConsultarAutenticadaSinPermiso().then(function (response) {

							if (response.IntPlantillaEcomerce == null || response.IntPlantillaEcomerce == undefined || response.IntPlantillaEcomerce == '' || response.IntPlantillaEcomerce == 0)
								plantilla_ecommerce = 1;

							plantilla_ecommerce = response.IntPlantillaEcomerce;
							sessionStorage.setItem("PlantillaEcommerce", plantilla_ecommerce);

							//0: no maneja envío - 1: maneja envío
							sessionStorage.setItem("ManejaEnvio", response.IntManejaEnvio);

							//0: cobra envío - 1: maneja envio gratis
							sessionStorage.setItem("EnvioGratis", response.IntEnvioGratis);

							//0: no pago contra entrega - 1: pago contra entrega
							sessionStorage.setItem("PagoContraEntrega", response.IntPagoContraEntrega);

							//0: permite recoger pedido en tienda por comprador - 1: no permite recoger pedido en tienda por comprador
							sessionStorage.setItem("RecoleccionTienda", response.IntPaqueteTienda);


							if (response.StrProductoParametro1 != null || response.StrProductoParametro1 != undefined || response.StrProductoParametro1 != '')
								$scope.TextoPrm1 = response.StrProductoParametro1;
							else
								$scope.TextoPrm1 = "Parámetro 1";

							////Dirección Empresa - FOOTER
							//if (response.StrDireccion != null && response.StrDireccion != "") {
							//	$('#DivDireccionEmpresa').show();
							//	$('#LblDireccionEmpresa').text(response.StrDireccion);
							//} else {
							//	$('#DivDireccionEmpresa').hide();
							//}

							////Email Empresa - FOOTER
							//if (response.StrMail != null && response.StrMail != "") {
							//	$('#DivEmailEmpresa').show();
							//	$('#LblEmailEmpresa').text(response.StrMail);
							//} else {
							//	$('#DivEmailEmpresa').hide();
							//}

							////Telefono Empresa - FOOTER
							//if (response.StrTelefono != null && response.StrTelefono != "") {
							//	$('#DivTelefonoEmpresa').show();
							//	$('#LblTelefonoEmpresa').text(response.StrTelefono);
							//} else {
							//	$('#DivTelefonoEmpresa').hide();
							//}

							////Web Empresa - FOOTER
							//if (response.StrWeb != null && response.StrWeb != "") {
							//	$('#DivWebEmpresa').show();
							//	$('#LblWebEmpresa').text(response.StrWeb);
							//	document.getElementById('LinkWebEmpresa').setAttribute('href', response.StrWeb);
							//} else {
							//	$('#DivWebEmpresa').hide();
							//}

							//var carga_aviso_privacidad = (response.StrAvisoPrivacidadEcommerce != null && response.StrAvisoPrivacidadEcommerce != "") ? true : false;
							//var carga_terminos = (response.StrTerminosEcommerce != null && response.StrTerminosEcommerce != "") ? true : false;
							//var carga_guia_uso = (response.StrGuiaUsoEcomerce != null && response.StrGuiaUsoEcomerce != "") ? true : false;

							//if (carga_aviso_privacidad || carga_terminos || carga_guia_uso)
							//	$('#DivTerminosFooter').show();
							//else
							//	$('#DivTerminosFooter').hide();

							////Aviso Privacidad
							//if (carga_aviso_privacidad) {
							//	$('#DivAvisoPrivacidad').show();
							//	var link_aviso_privacidad = document.getElementById("LinkAvisoPrivacidad");
							//	link_aviso_privacidad.href = response.StrAvisoPrivacidadEcommerce;
							//} else {
							//	$('#DivAvisoPrivacidad').hide();
							//}

							////Aviso Privacidad
							//if (carga_aviso_privacidad) {
							//	$('#DivTerminosCondiciones').show();
							//	var link_terminos_condiciones = document.getElementById("LinkTerminosCondiciones");
							//	link_terminos_condiciones.href = response.StrTerminosEcommerce;
							//} else {
							//	$('#DivTerminosCondiciones').hide();
							//}

							////Guía de Uso
							//if (carga_guia_uso) {
							//	$('#DivGuiaUso').show();
							//	var link_terminos_condiciones = document.getElementById("LinkGuiaUso");
							//	link_terminos_condiciones.href = response.StrGuiaUsoEcomerce;
							//} else {
							//	$('#DivGuiaUso').hide();
							//}

							var carga_whatsapp = (response.StrWhatsapp != null && response.StrWhatsapp != "") ? true : false;
							//var carga_facebook = (response.StrFacebook != null && response.StrFacebook != "") ? true : false;
							//var carga_youtube = (response.StrYouTube != null && response.StrYouTube != "") ? true : false;
							//var carga_twitter = (response.StrTwitter != null && response.StrTwitter != "") ? true : false;
							//var carga_instagram = (response.StrInstagram != null && response.StrInstagram != "") ? true : false;
							//var carga_linkedin = (response.StrLinkedIn != null && response.StrLinkedIn != "") ? true : false;

							//if (carga_whatsapp || carga_facebook || carga_twitter || carga_instagram || carga_linkedin)
							//	$('#DivRedesSocialesFooter').show();
							//else
							//	$('#DivRedesSocialesFooter').hide();

							////WhatsApp
							if (carga_whatsapp) {

								var link_whatsapp = "https://api.whatsapp.com/send/?phone=" + response.StrWhatsapp;

								if (response.StrTextowhatsapp != null && response.StrTextowhatsapp != "")
									link_whatsapp = link_whatsapp + "&text=" + response.StrTextowhatsapp + "&app_absent=0";

								$('#LiWhatsAppFlotante').show();

								var link_whatsapp_flotante = document.getElementById("LinkWhatsAppFlotante");
								link_whatsapp_flotante.href = link_whatsapp;


								//$('#DivWhatsAppFooter').show();
								//var link_whatsapp_footer = document.getElementById("LinkWhatsAppFooter");
								//link_whatsapp_footer.href = link_whatsapp;

							} else {
								$('#LiWhatsAppFlotante').hide();
								$('#DivWhatsAppFooter').hide();
							}

							////Facebook
							//if (carga_facebook) {
							//	$('#DivFacebookFooter').show();
							//	var link_facebook_footer = document.getElementById("LinkFacebookFooter");
							//	link_facebook_footer.href = response.StrFacebook;
							//} else {
							//	$('#DivFacebookFooter').hide();
							//}

							////YouTube
							//if (carga_youtube) {
							//	$('#DivYouTubeFooter').show();
							//	var link_youtube_footer = document.getElementById("LinkYouTubeFooter");
							//	link_youtube_footer.href = response.StrYouTube;
							//} else {
							//	$('#DivYouTubeFooter').hide();
							//}

							////Twitter
							//if (carga_twitter) {
							//	$('#DivTwitterFooter').show();
							//	var link_twitter_footer = document.getElementById("LinkTwitterFooter");
							//	link_twitter_footer.href = response.StrTwitter;
							//} else {
							//	$('#DivTwitterFooter').hide();
							//}

							////Instagram
							//if (carga_instagram) {
							//	$('#DivInstagramFooter').show();
							//	var link_instagram_footer = document.getElementById("LinkInstagramFooter");
							//	link_instagram_footer.href = response.StrInstagram;
							//} else {
							//	$('#DivInstagramFooter').hide();
							//}

							////LinkedIn
							//if (carga_linkedin) {
							//	$('#DivLinkedInFooter').show();
							//	var link_linkedinfooter = document.getElementById("LinkLinkedInFooter");
							//	link_linkedinfooter.href = response.StrLinkedIn;
							//} else {
							//	$('#DivLinkedInFooter').hide();
							//}

							//Logo Empresa
							if (response.Logo != undefined && response.Logo != "") {
								$('#logo_empresa').attr("src", "data:image/png;base64, " + response.Logo);
								$('#logo_empresa').show();
								$('#logo_empresa_footer').attr("src", "data:image/png;base64, " + response.Logo);
								$('#logo_empresa_footer').show();
							} else {
								$('#logo_empresa').hide();
								$('#logo_empresa_footer').hide();
							}

							descripcion_lote = "Lote", descripcion_talla = "Talla", descripcion_color = "Color";
							carga_lote = response.IntInventarioLote, carga_talla = response.IntInvTalla, carga_color = response.IntInvColor;

							if (carga_lote) {
								$scope.TxtLoteCarrito = carga_lote;
								localStorage.setItem("carga_lote", true);

								if (response.StrNombreLote != null && response.StrNombreLote != "" && response.StrNombreLote != undefined) {
									descripcion_lote = response.StrNombreLote;
									$scope.DescripcionLote = descripcion_lote;
								}

								localStorage.setItem("descripcion_lote", descripcion_lote);
							} else
								localStorage.setItem("carga_lote", false);

							if (carga_talla) {
								$scope.TxtTallaCarrito = carga_talla;
								localStorage.setItem("carga_talla", true);

								if (response.StrInvDesTalla != null && response.StrInvDesTalla != "" && response.StrInvDesTalla != undefined) {
									descripcion_talla = response.StrInvDesTalla;
									$scope.DescripcionTalla = descripcion_talla;
								}

								localStorage.setItem("descripcion_talla", descripcion_talla);
							}
							else
								localStorage.setItem("carga_talla", false);

							if (carga_color) {
								$scope.TxtColorCarrito = carga_color;
								localStorage.setItem("carga_color", true);

								if (response.StrInvDesColor != null && response.StrInvDesColor != "" && response.StrInvDesColor != undefined) {
									descripcion_color = response.StrInvDesColor
									$scope.DescripcionColor = descripcion_color;
								}

								localStorage.setItem("descripcion_color", descripcion_color);

							} else
								localStorage.setItem("carga_color", false);

						});

						CargarCategorias();

					}

				}, function errorCallback(response) {
					$("#ListaProductosEcommerce").hide();
					$('#wait').hide();
					swal.fire({
						title: 'Notificación', text: response, type: 'warning', buttonsStyling: false, confirmButtonClass: 'btn btn-warning',
					});
				});

			} catch (e) {
				$("#ListaProductosEcommerce").hide();
				$('#wait').hide();
				swal.fire({
					title: 'Notificación', text: e.message, type: 'warning', buttonsStyling: false, confirmButtonClass: 'btn btn-warning',//cancelButtonClass: 'btn btn-light'
				});
			}

			function CargarFiltros() {

				$rootScope.OcultarPaneles();
				$("#FiltrosEcommerce").show();
				$("#ListaProductosEcommerce").show();

				if (sessionStorage.getItem("ref_doc") != null && sessionStorage.getItem("ref_doc") != undefined) {
					if (sessionStorage.getItem("IdUser") != null && sessionStorage.getItem("IdUser") != undefined) {
						$('#ItemAutenticarComprador').hide();
						$('#ItemMenuComprador').show();

						$('#LblNombreComprador').text("¡Hola " + sessionStorage.getItem("NameUser") + "!");
					}
					$rootScope.CargarDetalleCompra();
				} else if (sessionStorage.getItem("IdUser") != null && sessionStorage.getItem("IdUser") != undefined) {
					$rootScope.RecargarCarrito();
				}

				//Validar información en sessionStorage para la carga de items en mi carrito

				$rootScope.CargarResumenCarrito();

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
							$rootScope.CargarProductos(true);
						}
					}
				});

				$("#txtBuscarProductos").dxTextBox({
					name: "txtBuscarProductos",
					placeholder: "Buscar en Tienda",
					stylingMode: "filled",
					width: '150%',
					buttons: [{
						name: "buscar",
						location: "after",
						options: {
							icon: "search",
							type: "default",
							onClick: function () {
								numero_pagina = 0;
								cantidad_omision = 0;
								codigo_categoria = "*";
								codigo_parametro1 = "*";
								orden_datos = 0;
								$rootScope.CargarProductos(true);
							}
						}
					}],
					onValueChanged: function (data) {
						texto_busqueda = data.value;
					},
					onKeyDown: function (data) {
						if (data.event.key == "Enter") {
							texto_busqueda = $('input:text[name=txtBuscarProductos]').val();
							numero_pagina = 0;
							cantidad_omision = 0;
							codigo_categoria = "*";
							codigo_parametro1 = "*";
							orden_datos = 0;
							$rootScope.CargarProductos(true);
						}
					}
				});

				$("#txtBuscarProductosMovil").dxTextBox({
					placeholder: "Buscar en Tienda",
					stylingMode: "filled",
					width: '100%',
					buttons: [{
						name: "buscar",
						location: "after",
						options: {
							icon: "search",
							type: "default",
							onClick: function () {
								numero_pagina = 0;
								cantidad_omision = 0;
								codigo_categoria = "*";
								codigo_parametro1 = "*";
								orden_datos = 0;
								$('html, body').animate({ scrollTop: 0 }, 800);
								$rootScope.CargarProductos(true);
							}
						}
					}],
					onValueChanged: function (data) {
						texto_busqueda = data.value;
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

						$rootScope.CargarProductos(true);
						CargarCategorias();
						CargarPrm1("*");
					}
				});

				$("#BotonVerDetalle").dxButton({
					type: 'default',
					icon: 'arrowright',
					text: 'Ver Detalle',
					onClick: function (e) {
						$rootScope.ConsultarDetalleOrden();
					}
				});
			}

			//Carga la lista de productos, según los filtros.
			$rootScope.CargarProductos = function (limpiar_lista) {

				$rootScope.OcultarPaneles();
				$("#FiltrosEcommerce").show();
				$("#ListaProductosEcommerce").show();

				if (limpiar_lista == true) {
					lista_productos = [];
					contador = 0;
				}

				if (numero_pagina > 0)
					cantidad_omision = numero_pagina * cantidad_registros;


				if (sessionStorage.getItem("IdUser") != null && sessionStorage.getItem("IdUser") != undefined) {
					precio_tercero = true;
					id_comprador = sessionStorage.getItem("IdUser");
				} else {
					precio_tercero = false;
					id_comprador = "00000000-0000-0000-0000-000000000000";
				}

				//console.log(sessionStorage.getItem("Menu"));

				//$scope.ListaProductosPlantilla1 = [];
				//$scope.ListaProductosPlantilla2 = [];

				//if (sessionStorage.getItem("Menu") == [] || sessionStorage.getItem("Menu") == "" || sessionStorage.getItem("Menu") == undefined) {
				//calcula_precio: indica si debe calcular o no el precio de los productos.
				//filtra_precios: indica si se filtra por rango de precios.
				//tipo_filtro: indica el filtro de búsqueda 1-> Código - 2->Descripción
				//orden_datos orden ascendente 1: codigo, 2: descripción, 3: precio
				//Código de la transacción, para calculo de valores
				//codigo_producto, codigo_categoria, codigo_parametro1, ruta_ws, calcula_precio, cantidad_registros, cantidad_omision, filtra_precios, menor_precio, mayor_precio, , tipo_filtro, texto_filtro, orden_datos,valida_permiso
				SrvProductos.ObtenerEcommerce(id_comprador, "*", codigo_categoria, codigo_parametro1, sessionStorage.getItem("RutaServicios"), cantidad_registros, cantidad_omision, filtra_precios, menor_precio, mayor_precio, tipo_filtro, texto_busqueda, orden_datos, precio_tercero).then(function (response) {


					$("#BotonCargarMas").dxButton({
						text: 'Más Productos',
						type: 'default',
						icon: 'chevrondown',
						visible: (response.length == 0 || response.length < cantidad_registros) ? false : true,
						onClick: function (e) {
							numero_pagina = numero_pagina + 1;
							$rootScope.CargarProductos();
						}
					});

					$("#txtBuscarProductos").dxTextBox({ value: "" });
					texto_busqueda = "*";

					if (numero_pagina == 0 && response.length == 0)
						LoadSwalBasic('info', 'Notificación', 'No se encontraron productos configurados para la tienda de compras.', 'btn btn-info', 'Aceptar');
					if (limpiar_lista == true && response.length == 0) {
						LoadSwalBasic('info', 'Notificación', 'No se encontraron datos para los filtros especificados.', 'btn btn-info', 'Aceptar');
						$scope.ListaProductos = null;
					} else {

						var codigos_productos = "";

						for (var i = 0; i < response.length; i++) {

							var find = ' ';
							var re = new RegExp(find, 'g');
							contador++;

							codigos_productos += response[i].CodigoProducto + ",";

							var data = {
								CodigoControl: "CodigoControl" + response[i].CodigoControl, //contador,
								CodigoProducto: response[i].CodigoProducto,
								CodigoAlterno: response[i].CodigoAlterno,
								TipoCodigoPrducto: response[i].TipoCodigoPrducto,
								DescripcionProducto: response[i].DescripcionProducto,
								ImagenPresentacion: $rootScope.GestionarImgPresentacion(response[i].ImagenPresentacion),
								Precio: response[i].Precio,
								Precio2: response[i].Precio2,
								PrecioSeleccion: response[i].PrecioSeleccion,
								ManejaLote: response[i].ManejaLote,
								CantidadProducto: 0,
								PrecioTotal: 0,
								CodigoUnidadPrincipal: response[i].CodigoUnidadPrincipal,
								IdSeguridad: response[i].IdSeguridad,
								Imagenes: $rootScope.GestionarListaImagenes(response[i].Imagenes, response[i].ImagenPresentacion),
								ClaveSeguridad: "",
								SaldoInventario: response[i].SaldoInventario,
								ProductoAgotado: response[i].ProductoAgotado,
								CantidadNoDisponible: response[i].CantidadNoDisponible,
								MensajeDisponibilidad: response[i].MensajeDisponibilidad,
								StrDescripcionUrlEcomerce: response[i].StrDescripcionUrlEcomerce,
								CodigoLoteSeleccion: response[i].CodigoLoteSeleccion,
								DescripcionLoteSeleccion: response[i].DescripcionLoteSeleccion,
								CodigoTallaSeleccion: response[i].CodigoTallaSeleccion,
								DescripcionTallaSeleccion: response[i].DescripcionTallaSeleccion,
								CodigoColorSeleccion: response[i].CodigoColorSeleccion,
								DescripcionColorSeleccion: response[i].DescripcionColorSeleccion,
								Alto: response[i].Alto,
								Largo: response[i].Largo,
								Ancho: response[i].Ancho,
								Peso: response[i].Peso,
							};

							lista_productos.push(data);
						}

						if (plantilla_ecommerce == 1)
							$scope.ListaProductosPlantilla1 = lista_productos;
						else if (plantilla_ecommerce == 2)
							$scope.ListaProductosPlantilla2 = lista_productos;

						if (codigo_categoria == "*" && actualiza_prm1 == false) {
							CargarPrm1("*");
						} else {
							if (actualiza_prm1 == true) {
								if (limpiar_lista == true) {
									CargarPrm1(codigos_productos);
								} else
									CargarPrm1("*");
							}
						}
					}

				}, function errorCallback(response) {
					$('#wait').hide();
					LoadSwalBasic('warning', 'Notificación', response, 'btn btn-warning', 'Aceptar');

					$("#BotonFiltrar").dxButton({
						disabled: true
					});

					$("#BotonFinalizarCompra").dxButton({
						disabled: true
					});
				});
			}
			//else {
			//	CargarMenu(JSON.parse(sessionStorage.getItem("Menu")));
			//}

			$rootScope.CargarControlesCantidad = function () {

				var id_dxNumber = "CantPlantilla" + plantilla_ecommerce, cantidad_item;

				var seleccion_session = [], lista_seleccion = [], count;
				seleccion_session = localStorage.getItem("SeleccionEcommerce");

				if (seleccion_session == null || seleccion_session == undefined || seleccion_session == '') {
					count = 0;
				} else {
					count = lista_seleccion.length;
					lista_seleccion = JSON.parse(seleccion_session);
					$rootScope.CargarResumenCarrito();
				}

				for (var i = 0; i < lista_productos.length; i++) {

					cantidad_item = "", prod_existe = false, item_existente = null;

					document.getElementById("PanelAgregadoPlantilla" + plantilla_ecommerce + lista_productos[i].CodigoControl).style.visibility = "hidden";

					for (var count = 0; count < lista_seleccion.length; count++) {
						if (lista_seleccion[count].CodigoProducto == lista_productos[i].CodigoProducto) {
							cantidad_item = lista_seleccion[count].CantidadProducto;

							document.getElementById("PanelAgregadoPlantilla" + plantilla_ecommerce + lista_productos[i].CodigoControl).style.visibility = "visible";
							prod_existe = true;
							item_existente = lista_seleccion[count];
							break;
						}
					}

					if (item_existente == null) {
						prod_existe = false;
						item_existente = lista_productos[i];
					}

					$rootScope.ProductoSeleccionado(item_existente, prod_existe);

					var nombre_control_precio = "#LblPrecioProd" + plantilla_ecommerce + lista_productos[i].CodigoControl;

					if (lista_productos[i].ManejaLote == 0)
						$(nombre_control_precio).text("$" + FormatoHgi.monto(lista_productos[i].Precio, 0));
					else {
						if (lista_productos[i].Precio == lista_productos[i].Precio2)
							$(nombre_control_precio).text("$" + FormatoHgi.monto(lista_productos[i].Precio, 0));
						else
							$(nombre_control_precio).text("$" + FormatoHgi.monto(lista_productos[i].Precio, 0) + " - $" + FormatoHgi.monto(lista_productos[i].Precio2, 0));
					}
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

		});
	};

	$scope.VerTienda = function () {
		$rootScope.OcultarPaneles();
		$("#ListaProductosEcommerce").show();
	};

	//*************************

	$rootScope.ProductoSeleccionado = function (datos_producto, producto_agregado) {

		var id_dxNumber = "CantPlantilla" + plantilla_ecommerce + datos_producto.CodigoControl;
		var id_pnl_btn = "PnlBotonesCant" + plantilla_ecommerce + datos_producto.CodigoControl;

		$('#BtnAgregarPlantilla' + plantilla_ecommerce + datos_producto.CodigoControl).hide();
		$("#" + id_dxNumber).hide();
		$("#" + id_pnl_btn).hide();

		if (producto_agregado == true) {
			$('#BtnAgregarPlantilla' + plantilla_ecommerce + datos_producto.CodigoControl).hide();

			$("#" + id_dxNumber).show();

			try {
				if (datos_producto.ManejaLote == 1 && (carga_lote || carga_talla || carga_color)) {
					$("#" + id_pnl_btn).hide();
					$('#BtnAgregarPlantilla' + plantilla_ecommerce + datos_producto.CodigoControl).show();

				} else {
					document.getElementById(id_dxNumber).value = datos_producto.CantidadProducto;
					$("#" + id_pnl_btn).show();
				}
			} catch (e) { }



		}
		else {
			$('#BtnAgregarPlantilla' + plantilla_ecommerce + datos_producto.CodigoControl).show();

			$("#" + id_dxNumber).hide();
			try {
				if (datos_producto.ManejaLote == 0)
					document.getElementById(id_dxNumber).value = 1;
			} catch (e) { }

			$("#" + id_pnl_btn).hide();
		}
	}

	$rootScope.GestionarImgPresentacion = function (imagenes) {
		var url_img = "../../../assets/img/producto-sin-imagen.png";

		if (imagenes != null && imagenes != "") {

			var estado = $rootScope.ValidarRutasWeb(imagenes);

			if (estado != 404)
				url_img = imagenes;

		}
		return url_img;
	}
	
	$rootScope.GestionarListaImagenes = function (imagenes, imagen_presentacion) {

		var lista_imagenes = [];

		for (var i = 0; i < imagenes.length; i++) {

			var estado = $rootScope.ValidarRutasWeb(imagenes[i].imagen);

			if (estado != 404) {
				lista_imagenes.push(imagenes[i]);
			}
		}

		if (lista_imagenes.length == []) {
			lista_imagenes.push({ IntOrden: 1, imagen: $rootScope.GestionarImgPresentacion(imagen_presentacion) });
		}
		return lista_imagenes;
	}

	$rootScope.ValidarRutasWeb = function (url) {
		var http = new XMLHttpRequest();
		http.open('HEAD', url, false);
		http.send();

		return http.status;
	}

	$rootScope.CargarResumenCarrito = function () {

		var total_compra = 0;

		var seleccion_session = [];
		seleccion_session = localStorage.getItem("SeleccionEcommerce");

		if (seleccion_session == null || seleccion_session == undefined || seleccion_session == '') {
			$('#items_carrito').text(0);
			$scope.SeleccionProductos = [];
			$('#PanelCarritoVacio').show();
		} else {
			i = lista_seleccion.length;
			lista_seleccion = JSON.parse(seleccion_session);

			if (lista_seleccion.length == 0) {
				$('#items_carrito').text(0);
				$scope.SeleccionProductos = [];
				$('#PanelCarritoVacio').show();
			} else {

				$('#PanelCarritoVacio').hide();
				$('#items_carrito').text(lista_seleccion.length);

				$scope.SeleccionProductos = lista_seleccion;

				for (var i = 0; i < lista_seleccion.length; i++) {
					total_compra = total_compra + lista_seleccion[i].PrecioTotal;
				}
			}
		}
		if (!$scope.$$phase) $scope.$apply();
		$('#TotalCompra').text("Total: $" + FormatoHgi.monto(total_compra, 2));
	}

	$rootScope.AgregarProducto = function (datos_producto) {

		if (sessionStorage.getItem("IdCompra") == undefined || sessionStorage.getItem("IdCompra") == null) {

			carga_lote = (localStorage.getItem("carga_lote") == "false") ? false : true;
			carga_talla = (localStorage.getItem("carga_talla") == "false") ? false : true;
			carga_color = (localStorage.getItem("carga_color") == "false") ? false : true;

			var i, agrega_producto = true;
			var seleccion_session = [];
			seleccion_session = localStorage.getItem("SeleccionEcommerce");

			var cantidad_item = 1;
			try {
				var id_dxNumber = "CantPlantilla" + plantilla_ecommerce + datos_producto.CodigoControl;
				cantidad_item = document.getElementById(id_dxNumber).value;
			} catch (e) { }

			if (seleccion_session == null || seleccion_session == undefined || seleccion_session == '') {
				i = 0;
			} else {
				i = lista_seleccion.length;
				lista_seleccion = JSON.parse(seleccion_session);
			}

			var item_procesar = null;
			for (var i = 0; i < lista_seleccion.length; i++) {

				agrega_producto = false;

				if (lista_seleccion[i].ManejaLote == 0) {
					if (lista_seleccion[i].CodigoProducto == datos_producto.CodigoProducto) {
						item_procesar = lista_seleccion[i];
						break;
					}
				}
				else if (lista_seleccion[i].ManejaLote == 1) {
					if (lista_seleccion[i].CodigoProducto == datos_producto.CodigoProducto
					&& lista_seleccion[i].CodigoLoteSeleccion == datos_producto.CodigoLoteSeleccion
					&& lista_seleccion[i].CodigoTallaSeleccion == datos_producto.CodigoTallaSeleccion
					&& lista_seleccion[i].CodigoColorSeleccion == datos_producto.CodigoColorSeleccion) {
						item_procesar = lista_seleccion[i];
						break;
					}
				}
			}

			if (item_procesar != null) {
				if (item_procesar.CantidadProducto == 0) {

					try {
						document.getElementById("CantPlantilla" + sessionStorage.getItem("PlantillaEcommerce") + item_procesar.CodigoControl).value = 1;
					} catch (e) {
						$("#intcantidad").dxNumberBox({ value: 1, });
					}

					lista_seleccion.splice(i, 1);
					localStorage.setItem("SeleccionEcommerce", JSON.stringify(lista_seleccion));

					try {
						document.getElementById("PanelAgregadoPlantilla" + plantilla_ecommerce + datos_producto.CodigoControl).style.visibility = "hidden";
					} catch (e) {
					}

					$rootScope.CargarResumenCarrito();
					LoadNoty('warning', "El producto " + datos_producto.CodigoProducto + " - " + datos_producto.DescripcionProducto + " ha sido eliminado de su bolsa.");

				} else {

					//Valida si la cantidad es diferente de la actual y actualiza.
					var cantidad_anterior = item_procesar.CantidadProducto;

					item_procesar.CantidadProducto = cantidad_item;
					item_procesar.PrecioTotal = cantidad_item * item_procesar.PrecioSeleccion;

					SrvProductos.ValidarCantProductoEcommerce(item_procesar).then(function (data) {
						{
							if (data.ProductoAgotado) {

								document.getElementById("PanelAgregadoPlantilla" + plantilla_ecommerce + datos_producto.CodigoControl).style.visibility = "hidden";

								item_procesar.CantidadProducto = cantidad_anterior;
								item_procesar.PrecioTotal = cantidad_anterior * item_procesar.PrecioSeleccion;
								item_procesar.ProductoAgotado = data.ProductoAgotado;
								item_procesar.CantidadNoDisponible = data.CantidadNoDisponible;
								item_procesar.MensajeDisponibilidad = data.MensajeDisponibilidad;
								item_procesar.SaldoInventario = data.SaldoInventario;

								localStorage.setItem("SeleccionEcommerce", JSON.stringify(lista_seleccion));

								document.getElementById(id_dxNumber).value = 1;

								$("#intcantidad").dxNumberBox({ value: 1 });

								$rootScope.ActualizarItemTienda(data);
								$rootScope.CargarResumenCarrito();

								LoadNoty('danger', "El producto " + datos_producto.CodigoProducto + " - " + datos_producto.DescripcionProducto + " se encuentra AGOTADO.");

							} else if (data.CantidadNoDisponible) {

								item_procesar.CantidadProducto = cantidad_anterior;
								item_procesar.PrecioTotal = cantidad_anterior * item_procesar.PrecioSeleccion;

								try {
									document.getElementById(id_dxNumber).value = cantidad_anterior;
								} catch (e) {
									$("#intcantidad").dxNumberBox({ value: cantidad_anterior });
								}

								localStorage.setItem("SeleccionEcommerce", JSON.stringify(lista_seleccion));
								$rootScope.CargarResumenCarrito();
								LoadNoty('warning', "El producto " + datos_producto.CodigoProducto + " - " + datos_producto.DescripcionProducto + " no se encuentra disponible en la cantidad ingresada.");

							} else {

								item_procesar.ClaveSeguridad = data.ClaveSeguridad;
								item_procesar.MensajeDisponibilidad = data.MensajeDisponibilidad;
								item_procesar.PrecioTotal = cantidad_item * item_procesar.PrecioSeleccion;

								localStorage.setItem("SeleccionEcommerce", JSON.stringify(lista_seleccion));
								$rootScope.CargarResumenCarrito();

								LoadNoty('info', "La cantidad del producto " + datos_producto.CodigoProducto + " - " + datos_producto.DescripcionProducto + " ha sido actualizado.");

							}
						}
					});

				}

			} else {
				agrega_producto = true;
			}


			if (agrega_producto) {

				datos_producto.CantidadProducto = cantidad_item;

				if (datos_producto.ManejaLote == 1 && (!carga_lote && !carga_talla && !carga_color)) {
					datos_producto.PrecioSeleccion = datos_producto.Precio;
				}

				if (datos_producto.ManejaLote == 0) {
					datos_producto.CodigoLoteSeleccion = "*";
					datos_producto.CodigoTallaSeleccion = "*";
					datos_producto.CodigoColorSeleccion = "*";
					datos_producto.PrecioSeleccion = datos_producto.Precio;
				}

				datos_producto.PrecioTotal = datos_producto.PrecioSeleccion * cantidad_item;

				try {
					document.getElementById(id_dxNumber).value = datos_producto.CantidadProducto;
				} catch (e) {
					cantidad_item = document.getElementById("intcantidad").value;
				}

				SrvProductos.ValidarCantProductoEcommerce(datos_producto).then(function (data) {
					datos_producto.ClaveSeguridad = data.ClaveSeguridad;
					datos_producto.CodigoControl = data.CodigoControl;
					datos_producto.ImagenPresentacion = data.ImagenPresentacion;

					var continua_proceso = true;

					if (datos_producto.CodigoLoteSeleccion == null && datos_producto.CodigoTallaSeleccion == null && datos_producto.CodigoColorSeleccion == null) {
						continua_proceso = false;

						if (data.ManejaLote == 1) {
							if (data.ProductoAgotado == true) {
								LoadNoty('danger', "El producto " + data.CodigoProducto + " - " + data.DescripcionProducto + " se encuentra AGOTADO.");
							}
							else {
								if (!carga_lote && !carga_talla && !carga_color)
									continua_proceso = true;
								else
									$rootScope.consultarDetalleProducto(data.StrDescripcionUrlEcomerce, 'Plantilla' + plantilla_ecommerce, data.CodigoControl);
							}
						}
					}

					if (continua_proceso) {
						if (data.ProductoAgotado) {

							try {
								document.getElementById(id_dxNumber).value = 1;
							} catch (e) {
								$("#intcantidad").dxNumberBox({ value: 1 });
							}

							LoadNoty('danger', "El producto " + datos_producto.CodigoProducto + " - " + datos_producto.DescripcionProducto + " se encuentra AGOTADO.");
						}
						else if (data.CantidadNoDisponible) {

							try {
								document.getElementById(id_dxNumber).value = 1;
							} catch (e) {
								$("#intcantidad").dxNumberBox({ value: 1 });
							}

							$rootScope.ProductoSeleccionado(datos_producto, true);
							LoadNoty('warning', "El producto " + datos_producto.CodigoProducto + " - " + datos_producto.DescripcionProducto + " no se encuentra disponible en la cantidad ingresada.");
						}
						else {
							lista_seleccion.push(datos_producto);
							localStorage.setItem("SeleccionEcommerce", JSON.stringify(lista_seleccion));
							$rootScope.CargarResumenCarrito();

							try {
								document.getElementById("PanelAgregadoPlantilla" + plantilla_ecommerce + datos_producto.CodigoControl).style.visibility = "visible";
							} catch (e) {

							}

							$rootScope.ProductoSeleccionado(datos_producto, true);
							LoadNoty('info', "El producto " + datos_producto.CodigoProducto + " - " + datos_producto.DescripcionProducto + " ha sido agregado a su bolsa.");
						}
					}

				});
			}

			if (lista_seleccion.length == 0)
				localStorage.removeItem("SeleccionEcommerce");

		} else {
			LoadNoty('warning', "El producto " + datos_producto.CodigoProducto + " - " + datos_producto.DescripcionProducto + " NO ha sido agregado a su bolsa. \n\n La compra ya se encuentra en proceso.");
		}
	}

	$rootScope.OcultarPaneles = function () {

		$("#ListaProductosEcommerce").hide();
		$("#PnlDetalleProducto").hide();
		$("#PnlDetalleOrden").hide();
		$("#PnlConfirmarCompra").hide();
		$("#PnlDetalleCompra").hide();
		$("#PnlAutenticacionComprador").hide();
		$("#PnlVerificarCuentaComprador").hide();
		$("#PnlRestablecerClaveComprador").hide();
		$("#PnlRegistroComprador").hide();
		$("#PnlMenuComprador").hide();
		$("#PnlMenuAdmin").hide();
		$("#PnlMenuMicuenta").hide();
		$("#PnlMenuMisPedidos").hide();
		$("#PnlPedidoEnCurso").hide();
		$("#PnlRegistroDirecciones").hide();
		$("#PnlCotizadorPaquetes").hide();
		$("#PnlProgramacionEnvios").hide();
		$("#PnlConfigurarEnvios").hide();
		$("#PnlHistorialCompras").hide();
		$("#PnlFormularioPQR").hide();
	}

	$rootScope.CerrarSesion = function () {

		sessionStorage.removeItem("IdUser");
		sessionStorage.removeItem("IdCompra");
		sessionStorage.removeItem("NameUser");
		sessionStorage.removeItem("CorreoComprador");
		sessionStorage.removeItem("ref_doc");
		sessionStorage.removeItem("TipoEntrega"); 
		sessionStorage.removeItem("DatosComprador");
		
		window.location.reload();
	}

	$rootScope.RecargarCarrito = function () {
		$('#ItemAutenticarComprador').hide();
		$('#ItemMenuComprador').show();

		$('#LblNombreComprador').text("¡Hola " + sessionStorage.getItem("NameUser") + "!");

		$rootScope.OcultarPaneles();

		var seleccion_session = [], lista_seleccion = [], count;
		seleccion_session = localStorage.getItem("SeleccionEcommerce");

		if (sessionStorage.getItem("ref_doc") == null && sessionStorage.getItem("ref_doc") == undefined) {

			SrvEcommerceComprador.Obtener(sessionStorage.getItem("IdUser")).then(function (response) {
				tipo_usuario = response.IntPerfil;

				switch (tipo_usuario) {
					case 0:

						$('#OpcMenuAdmin').hide();
						$('#OpcMenuMisPedidos').show();

						if (seleccion_session == null || seleccion_session == undefined || seleccion_session == '') {
							$("#ListaProductosEcommerce").show();
						} else {
							$rootScope.PedidoEnCurso();
						}
						break;

					case 1:
						$('#OpcMenuAdmin').show();
						$('#OpcMenuMisPedidos').hide();
						$("#ListaProductosEcommerce").show();
						break;
				}

			});

		}
	}

	$rootScope.SessionComprador = function (data) {
		sessionStorage.setItem("IdUser", data.Guid);
		sessionStorage.setItem("NameUser", data.StrNombres);
		sessionStorage.setItem("CorreoComprador", data.StrMail);
	}

	$rootScope.CerrarFormulario = function () {
		$rootScope.OcultarPaneles();
		$("#ListaProductosEcommerce").show();

		$rootScope.CargarControlesCantidad();
	}

	$rootScope.RecalcularSeleccion = function () {

		var seleccion_session = [];
		seleccion_session = localStorage.getItem("SeleccionEcommerce");

		if (seleccion_session != null || seleccion_session != undefined || seleccion_session != '') {
			var id_comprador = "00000000-0000-0000-0000-000000000000", precio_tercero = false;

			if (sessionStorage.getItem("IdUser") != null && sessionStorage.getItem("IdUser") != undefined) {
				id_comprador = sessionStorage.getItem("IdUser");
				precio_tercero = true;
			}

			var datos_recalcular = {
				id_comprador: id_comprador,
				seleccion_carrito: localStorage.getItem("SeleccionEcommerce"),
				precio_tercero: precio_tercero,
				ip_imagenes: sessionStorage.getItem("RutaServicios"),
			};

			SrvEcommerceDoc.RecalcularListaSeleccion(datos_recalcular).then(function (response) {

				if (response != null && response != "")
					localStorage.setItem("SeleccionEcommerce", response);

			}, function errorCallback(response) {
				$("#ListaProductosEcommerce").hide();
				$('#wait').hide();
				swal.fire({
					title: 'Notificación', text: response, type: 'warning', buttonsStyling: false, confirmButtonClass: 'btn btn-warning',
				});
			});
		}
	}

	$scope.ClassProductoAgotado = function (producto_agotado) {
		if (!producto_agotado)
			return "ng-hide"
		else
			return "ng-show"
	}

	$scope.ClassProductoDisponible = function (producto_agotado) {
		if (producto_agotado)
			return "ng-hide"
		else
			return "ng-show"
	}

	$rootScope.ActualizarItemTienda = function (datos_item) {

		var lista_repeater = [];

		if (plantilla_ecommerce == 1)
			lista_repeater = $scope.ListaProductosPlantilla1;
		else if (plantilla_ecommerce == 2)
			lista_repeater = $scope.ListaProductosPlantilla2;

		for (var i = 0; i < lista_repeater.length; i++) {

			if (lista_repeater[i].IdSeguridad == datos_item.IdSeguridad) {

				lista_repeater[i].ClaveSeguridad = datos_item.ClaveSeguridad;
				lista_repeater[i].ProductoAgotado = datos_item.ProductoAgotado;
				lista_repeater[i].CantidadNoDisponible = datos_item.CantidadNoDisponible;
				lista_repeater[i].MensajeDisponibilidad = datos_item.MensajeDisponibilidad;
				lista_repeater[i].SaldoInventario = datos_item.SaldoInventario;

				if (plantilla_ecommerce == 1)
					$scope.ListaProductosPlantilla1 = lista_repeater;
				else if (plantilla_ecommerce == 2)
					$scope.ListaProductosPlantilla2 = lista_repeater;

				break;
			}
		}

	}

	$rootScope.EliminarItemCarrito = function (data, ir_detalle_orden) {

		swal.fire({
			title: 'Edición de Compra',
			text: '¿Desea eliminar el producto del carrito de compras?',
			type: 'warning',
			buttonsStyling: false,
			showCancelButton: true,
			confirmButtonText: 'Aceptar',
			cancelButtonText: 'Cancelar',
			confirmButtonClass: 'btn btn-warning',
			cancelButtonClass: 'btn btn-light',
		}).then(function (result) {
			if (result.value) {

				var i;
				var seleccion_session = [];
				seleccion_session = localStorage.getItem("SeleccionEcommerce");

				if (seleccion_session == null || seleccion_session == undefined || seleccion_session == '') {
					i = 0;
				} else {
					i = lista_seleccion.length;
					lista_seleccion = JSON.parse(seleccion_session);
				}

				var item_procesar = null;

				for (var i = 0; i < lista_seleccion.length; i++) {

					if (data.ManejaLote == 0) {
						if (lista_seleccion[i].CodigoProducto == data.CodigoProducto) {
							item_procesar = lista_seleccion[i];
							break;
						}
					} else {
						if (lista_seleccion[i].CodigoProducto == data.CodigoProducto
						&& lista_seleccion[i].CodigoLoteSeleccion == data.CodigoLoteSeleccion
						&& lista_seleccion[i].CodigoTallaSeleccion == data.CodigoTallaSeleccion
						&& lista_seleccion[i].CodigoColorSeleccion == data.CodigoColorSeleccion) {
							item_procesar = lista_seleccion[i];
							break;
						}
					}
				}

				if (item_procesar == null) {
					for (var i = 0; i < lista_seleccion.length; i++) {

						if (data.ManejaLote == 1) {
							if (lista_seleccion[i].CodigoProducto == data.CodigoProducto) {
								item_procesar = lista_seleccion[i];
								break;
							}
						}
					}
				}

				item_procesar.CantidadProducto = 0;
				item_procesar.PrecioTotal = 0 * item_procesar.PrecioSeleccion;

				localStorage.setItem("SeleccionEcommerce", JSON.stringify(lista_seleccion));

				var nombre_control = "Plantilla" + sessionStorage.getItem("PlantillaEcommerce") + item_procesar.CodigoControl;

				$rootScope.AgregarProducto(item_procesar);

				if (ir_detalle_orden)
					$rootScope.ConsultarDetalleOrden();
				else {
					$rootScope.ProductoSeleccionado(item_procesar, false);
				}

				swal.close();

			}
		});
	}

	function CargarCategorias() {
		SrvCategoriasProd.ObtenerEstadoSinPermiso(true, true).then(function (response) {
			var lista_categorias = [];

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

			var data_default = {
				StrDescripcion: "Todos",
				Estado: true,
				StrIdCategoria: "*",
				StrIdCategoriaPadre: -1,
				IntMenu: true,
			};

			lista_categorias.push(data_default);

			const treeList_Categorias = $("#ListCategorias").dxTreeList({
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
					mode: "multiple",
					recursive: false
				},
				columns: [{
					dataField: "StrDescripcion"
				}
				],
				onSelectionChanged: function (e) {
					codigo_categoria = "";
					for (var i = 0; i < e.selectedRowsData.length; i++) {

						if (e.selectedRowsData[i].StrIdCategoria == "*") {
							codigo_categoria = "*";
							break;
						} else {
							codigo_categoria += e.selectedRowsData[i].StrIdCategoria;
							if (e.selectedRowsData.length != (i + 1))
								codigo_categoria += ",";
						}
					}

					if (e.selectedRowsData.length == 0)
						codigo_categoria = "*";

					actualiza_prm1 = true;
					tipo_filtro = 0;
					texto_busqueda = "*";

					if (codigo_categoria == "*")
						treeList_Categorias.clearSelection();

					$rootScope.CargarProductos(true);
				}
			}).dxTreeList('instance');

			treeList_Categorias.clearSelection();
		});
	}

	function CargarPrm1(lista_productos) {

		if (lista_productos == "*") {
			SrvProdParametro1.ObtenerSinPermiso().then(function (response) {
				ConsultarPrm1(response);
			});
		} else {
			SrvProdParametro1.ObtenerPorProductos(lista_productos).then(function (response) {
				ConsultarPrm1(response);
			});
		}
	}

	function ConsultarPrm1(response) {
		var lista_parametros = [];
		actualiza_prm1 = false;

		for (var i = 0; i < response.length; i++) {
			var data = {
				Codigo: response[i].Codigo,
				IdCategoriaPadre: -1,
				Descripcion: response[i].Descripcion,
			}
			lista_parametros.push(data);
		}

		var data_default = {
			Codigo: "*",
			IdCategoriaPadre: -1,
			Descripcion: "Todos",
		};
		lista_parametros.push(data_default);

		$("#ListParametro1Producto").dxTreeList({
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
				mode: "multiple",
				recursive: false
			},
			columns: [{
				dataField: "Descripcion"
			},
			],
			onSelectionChanged: function (e) {
				codigo_parametro1 = "";
				for (var i = 0; i < e.selectedRowsData.length; i++) {

					if (e.selectedRowsData[i].Codigo == "*") {
						codigo_parametro1 = "*";
						break;
					} else {
						codigo_parametro1 += e.selectedRowsData[i].Codigo;
						if (e.selectedRowsData.length != (i + 1))
							codigo_parametro1 += ",";
					}
				}

				if (e.selectedRowsData.length == 0)
					codigo_parametro1 = "*";

				tipo_filtro = 0;
				texto_busqueda = "*";
				$rootScope.CargarProductos(true);
			}
		});

	}

	//PEDIDO EN CURSO
	$rootScope.PedidoEnCurso = function () {

		var seleccion_session = localStorage.getItem("SeleccionEcommerce");

		if (seleccion_session == null || seleccion_session == undefined || seleccion_session == '') {
			LoadSwalBasic('info', 'Notificación', 'Debe seleccionar al menos un producto para continuar.', 'btn btn-info', 'Aceptar');
			$rootScope.CerrarFormulario();
		} else {
			$rootScope.OcultarPaneles();
			$("#PnlPedidoEnCurso").show();
			$rootScope.CrearMenu();

			var idCompra = sessionStorage.getItem("IdCompra");

			if (idCompra == null || idCompra == undefined) {
				$("#DivPedidoCurso_SeleccionarEnvio").hide();
			} else {
				$("#DivPedidoCurso_SeleccionarEnvio").show();
			}

			var datos_recalcular = {
				id_comprador: sessionStorage.getItem("IdUser"),
				seleccion_carrito: localStorage.getItem("SeleccionEcommerce"),
				precio_tercero: true,
				ip_imagenes: sessionStorage.getItem("RutaServicios"),
			};

			SrvEcommerceDoc.RecalcularListaSeleccion(datos_recalcular).then(function (response) {

				if (response != null && response != "") {
					localStorage.setItem("SeleccionEcommerce", response);

					var lista_seleccion = [], total_compra = 0;

					lista_seleccion = lista_seleccion = JSON.parse(response);
					$scope.DetallePedidoCurso = lista_seleccion;

					for (var i = 0; i < lista_seleccion.length; i++) {
						if (lista_seleccion[i].ProductoAgotado == false && lista_seleccion[i].CantidadNoDisponible == false)
							total_compra = total_compra + lista_seleccion[i].PrecioTotal;
					}

					$('#PedidoCurso_TotalArticulos').text("$ " + FormatoHgi.monto(total_compra, 2));
					$('#PedidoCurso_TotalCompra').text("$ " + FormatoHgi.monto(total_compra, 2));

					$rootScope.SeleccionEnvioPedidoCurso(sessionStorage.getItem("TipoEntrega"));

					$("#txtObservacionesCompraAuth").dxTextArea({
						value: "",
					});
				}

			}, function errorCallback(response) {
				$("#ListaProductosEcommerce").hide();
				$('#wait').hide();
				swal.fire({
					title: 'Notificación', text: response, type: 'warning', buttonsStyling: false, confirmButtonClass: 'btn btn-warning',
				});
			});
		}


	}

	//MENÚ TIENDA
	$rootScope.CrearMenu = function () {

		if (sessionStorage.getItem("IdUser") != null && sessionStorage.getItem("IdUser") != undefined) {
			var tipo_usuario = 0;

			SrvEcommerceComprador.Obtener(sessionStorage.getItem("IdUser")).then(function (response) {
				tipo_usuario = response.IntPerfil;

				switch (tipo_usuario) {
					case 0:
						$("#PnlMenuComprador").show();
						$("#MenuComprador").dxTabs({
							dataSource: tabsMenuComprador,
							selectedIndex: 0,
							onItemClick: function (e) {
								OperacionesMenu(e.itemData.id);
							}
						});
						break;

					case 1:
						$("#PnlMenuAdmin").show();
						$("#MenuAdmin").dxTabs({
							dataSource: ListaMenuAdmin(),
							selectedIndex: 0,
							onItemClick: function (e) {
								OperacionesMenu(e.itemData.id);
							}
						});
						break;
				}

			});
		}

	}

	function OperacionesMenu(opcion) {
		switch (opcion) {
			case 0:
				$rootScope.CerrarFormulario();
				break;

			case 1:
				var seleccion_session = localStorage.getItem("SeleccionEcommerce");
				if (seleccion_session == null || seleccion_session == undefined || seleccion_session == '')
					LoadSwalBasic('info', 'Notificación', 'Debes seleccionar al menos un producto para continuar.', 'btn btn-info', 'Aceptar');
				else
					$rootScope.PedidoEnCurso();
				break;

			case 2:
				$rootScope.CargarFormRegistrarComprador();
				break;

			case 3:
				$rootScope.CargarFormRegistrarDireccion();
				break;

			case 4:
				$rootScope.SolicitarCambioClave();
				break;

			case 5:
				$rootScope.CargarPedidosComprador();
				break;

			case 6:
				$rootScope.CerrarSesion();
				break;

				//Cotizador
			case 100:
				$rootScope.CargarFormCotizador();
				break;

				//Programar Envío
			case 101:
				$rootScope.ProgramacionEnvios();
				break;

				//Configuración Envios
			case 102:
				$rootScope.ConfigurarEnvios();
				break;

				//Historial
			case 103:
				$rootScope.HistorialCompras();
				break;
		}
	}

	function ListaMenuAdmin() {
		var opciones_menu = [];
		var tabsMenuAdmin = [{ id: 103, text: "Historial", icon: "inactivefolder", }, { id: 2, text: "Mis Datos", icon: "user", }, { id: 4, text: "Seguridad", icon: "mention", }, { id: 6, text: "Cerrar Sesión", icon: "close", }];
		var tabsMenuAdminFletes = [{ id: 100, text: "Cotizar Envío", icon: "money", }, { id: 101, text: "Programar Envío", icon: "exportselected", }, { id: 102, text: "Configurar Envíos", icon: "preferences", }];

		for (var i = 0; i < tabsMenuAdminFletes.length; i++) {
			if (sessionStorage.getItem("ManejaEnvio") == "true") {
				opciones_menu.push(tabsMenuAdminFletes[i]);
			}
		}

		for (var i = 0; i < tabsMenuAdmin.length; i++) {
			opciones_menu.push(tabsMenuAdmin[i]);
		}

		return opciones_menu;
	}

	//DETALLE COMPRA
	$rootScope.CargarDetalleCompra = function () {

		sessionStorage.removeItem("IdCompra");
		sessionStorage.removeItem("TipoEntrega");
		sessionStorage.removeItem("DatosComprador");
		localStorage.removeItem("SeleccionEcommerce");

		$rootScope.OcultarPaneles();
		$("#PnlDetalleCompra").show();

		if (sessionStorage.getItem("IdUser") != null && sessionStorage.getItem("IdUser") != undefined)
			$rootScope.CrearMenu();

		$rootScope.CargarResumenCarrito();

		SrvEcommerceDoc.Obtener(sessionStorage.getItem("ref_doc")).then(function (data) {
			$rootScope.CargarInformacion(data);
		});
	}

	$rootScope.CargarInformacion = function (data) {

		//Carga la información del comprador.
		if (data.StrDataComprador) {
			var datos_comprador = JSON.parse(data.StrDataComprador);
			$('#DetalleCompra_IdComprador').text(datos_comprador.StrTipoId + " - " + datos_comprador.IntIdentificacion);
			$('#DetalleCompra_NombreComprador').text(datos_comprador.StrNombres + " " + datos_comprador.StrApellidos);
			$('#DetalleCompra_IdMail').text(datos_comprador.StrMail);
			$('#DetalleCompra_IdTelefono').text(datos_comprador.StrTelefono);
			$('#DetalleCompra_IdDireccion').text(datos_comprador.StrDireccion);
		}


		//Carga la información de la compra
		if (data.DatosPago != null) {
			var datos_pago = data.DatosPago;

			if (datos_pago.StrIdSeguridadPago != null)
				$('#DetalleCompra_IdPago').text(datos_pago.StrIdSeguridadPago);
			else
				$('#DetalleCompra_IdPago').text("N/A");

			if (datos_pago.StrPagoTransaccionCUS != "")
				$('#DetalleCompra_NTransaccion').text(datos_pago.StrPagoTransaccionCUS);
			else
				$('#DetalleCompra_NTransaccion').text("N/A");

			if (datos_pago.StrPagoDesBanco != null)
				$('#DetalleCompra_DesBanco').text(datos_pago.StrPagoDesBanco);
			else
				$('#DetalleCompra_DesBanco').text("N/A");

			$('#DetalleCompra_ValorPago').text(FormatoHgi.monto(datos_pago.IntValor, 2));
			$('#DetalleCompra_MensajePago').text(datos_pago.StrMensajeVerificacion);
		}

		if (data.IntTransaccion != null && data.IntDocumento != null)
			$('#DetalleCompra_DocumentoGenerado').text(data.IntTransaccion + " - " + data.IntDocumento);
		else
			$('#DetalleCompra_DocumentoGenerado').text("N/A");

		$('#DetalleCompra_Observaciones').text(data.StrObservaciones);

		//Si el pago se encuentra aprobado Carga los detalles de la compra
		if (data.IntEstadoPagoE == 1 || data.IntEstadoPagoE == 0) {
			sessionStorage.removeItem("ref_doc");
			$("#BotonRefescarDatos").dxButton({ visible: false });
		}


		//Si el pago se encuentra aprobado Carga los detalles de la compra
		if (data.IntEstadoPagoE == 1) {
			$("#PnlDatosCompra").show();

			var lista_productos = JSON.parse(data.StrDataCarroCompras);
			$scope.SeleccionProductos = lista_productos;

			var subtotal = 0, total_iva = 0, total_compra = 0, total_dto = 0;

			if (data.DatosDocumento != null) {
				subtotal = data.DatosDocumento.IntSubtotal;
				total_iva = data.DatosDocumento.IntIva;
				total_compra = data.DatosDocumento.IntTotal;
			} else {
				for (var i = 0; i < lista_productos.length; i++) {
					if (lista_productos[i].ProductoAgotado == false && lista_productos[i].CantidadNoDisponible == false) {
						total_compra = total_compra + lista_productos[i].PrecioTotal;
						subtotal = lista_productos[i].PrecioSeleccion * lista_productos[i].CantidadProducto;
					}
				}

				total_iva = total_compra - subtotal;
			}


			$('#DetalleCompra_SubtotalCompra').text(FormatoHgi.monto(subtotal, 2));
			$('#DetalleCompra_IvaCompra').text(FormatoHgi.monto(total_iva, 2));
			$('#DetalleCompra_TotalCompra').text(FormatoHgi.monto(total_compra, 2));

		} else {
			$("#PnlDatosCompra").hide();
		}
	}
	//****************************
});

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

var tabsMenuComprador = [
{ id: 0, text: "Tienda", icon: "cart", },
{ id: 1, text: "Pedido En Curso", icon: "tags", },
{ id: 2, text: "Mis Datos", icon: "user", },
{ id: 3, text: "Mis Direcciones", icon: "map", },
{ id: 4, text: "Seguridad", icon: "mention", },
{ id: 5, text: "Mis Pedidos", icon: "inactivefolder", },
{ id: 6, text: "Cerrar Sesión", icon: "close", }
];





var imagenes_banner = ["../../../assets/img/banner-ecommerce-2.jpg", "../../../assets/img/banner-ecommerce-3.jpg", "../../../assets/img/banner-ecommerce-4.jpg"]

function nobackbutton() {
	//window.location.hash = "Ecommerce";

	//window.location.hash = "Again-No-back-button"; //chrome

	//window.onhashchange = function () {
	//	window.location.hash = "Ecommerce";
	//}

}

$(window).focus(function (e) {
	try {
		angular.element('#ControllerCarroCompras').scope().CargarResumenCarrito();
	} catch (e) {

	}
});

