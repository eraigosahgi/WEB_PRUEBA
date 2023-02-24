app.controller('ControllerDetalleProdutos', function ControllerDetalleProdutos($scope, $rootScope, $http, $location, SrvProductos, SrvLicenciamiento, SrvAutenticacion, SrvEmpresas, SrvLotes) {
	var nombre_control = "";
	var scroll = 0;
	var plantilla = '';
	var control_params = '';
	var lista_inventario_producto = [], carga_lote = false, carga_talla = false, carga_color = false;
	var descripcion_lote = "Lote", descripcion_talla = "Talla", descripcion_color = "Color";
	var lista_lotes = [], lista_tallas = [], lista_colores = [];
	var lote_seleccion = "*", talla_seleccion = "*", color_seleccion = "*", precio_seleccion = 0;
	var des_lote_seleccion = "", des_talla_seleccion = "", des_color_seleccion = "";

	//$rootScope.consultarDetalleProducto = function (codigo, plantilla_params, control_params) {
	//	var plantilla = plantilla_params;
	//	var control = control_params;

	//	window.location.assign("DetalleProducto.html?ID=" + codigo);
	//	console.log("consultarDetalleProducto");
	//}

	$rootScope.IrAlaTienda = function () {
		document.location = '/';
		//window.history.back();
	}
	$('#DivCaracteristicasProductos').hide();
	$('#DivLoteSeleccionados').hide();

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

	var id_producto = location.search.split('ID=')[1];

	if (id_producto == undefined || id_producto == "") {
		id_producto = $scope.producto;
	}


	if (id_producto != undefined && id_producto != "") {
		if (sessionStorage.getItem("RutaServicios") != "" && sessionStorage.getItem("RutaServicios") != undefined) {
			ConsultarProducto(id_producto);
		} else {

			//***********************
			SrvLicenciamiento.ValidacionLicenciaEcommerce().then(function (response_lic) {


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
						ConsultarProducto(id_producto);
					}
				});

				//CargarImagenPrincipal();


			});


			//***********************
		}
	}

	function CargarImagenPrincipal() {
		SrvEmpresas.ConsultarAutenticadaSinPermiso().then(function (response) {

			if (response.IntPlantillaEcomerce == null || response.IntPlantillaEcomerce == undefined || response.IntPlantillaEcomerce == '' || response.IntPlantillaEcomerce == 0)
				plantilla_ecommerce = 1;

			plantilla_ecommerce = response.IntPlantillaEcomerce;
			sessionStorage.setItem("PlantillaEcommerce", plantilla_ecommerce);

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

			//Cargar Párametros Selección Lote, Talla, Color
			descripcion_lote = "Lote", descripcion_talla = "Talla", descripcion_color = "Color";
			carga_lote = (response.IntInventarioLote == 1) ? true : false, carga_talla = (response.IntInvTalla == 1) ? true : false, carga_color = (response.IntInvColor == 1) ? true : false;

			$scope.TxtLoteCarrito = carga_lote;
			$scope.TxtTallaCarrito = carga_talla;
			$scope.TxtColorCarrito = carga_color;

			if (carga_lote) {
				$('#DivProductoLotes').show();

				if (response.StrNombreLote != null && response.StrNombreLote != "" && response.StrNombreLote != undefined) {
					descripcion_lote = response.StrNombreLote;
					$scope.DescripcionLote = response.StrNombreLote;
				}

			} else {
				$('#DivProductoLotes').hide();
			}

			if (carga_talla) {

				$('#DivProductoTallas').show();

				if (response.StrInvDesTalla != null && response.StrInvDesTalla != "" && response.StrInvDesTalla != undefined) {
					descripcion_talla = response.StrInvDesTalla;
					$scope.DescripcionTalla = response.StrInvDesTalla;
				}

			} else {
				$('#DivProductoTallas').hide();
			}

			if (carga_color) {
				$('#DivProductoColores').show();

				if (response.StrInvDesColor != null && response.StrInvDesColor != "" && response.StrInvDesColor != undefined) {
					descripcion_color = response.StrInvDesColor
					$scope.DescripcionColor = response.StrInvDesColor;
				}

			}
			else {
				$('#DivProductoColores').hide();
			}

		});
	}


	//**************

	function ConsultarProducto(codigo) {

		CargarImagenPrincipal();

		SrvProductos.ObtenerEcommerce("00000000-0000-0000-0000-000000000000", "*", "*", "*", sessionStorage.getItem("RutaServicios"), 1, 0, false, 0, 0, 0, "*", 0, true, codigo).then(function (data) {

			if (data.length > 0) {

				$("#pnl_panel_producto_no_encontrado").hide();
				$("#pnl_panel_producto").show();

				try {
					scroll = $(window).scrollTop();
					$('#txtDesCortaProductoDet').html(data[0].DescrcipcionCorta);

				} catch (e) {
				}
				try {
					nombre_control = plantilla + control;
				} catch (e) {

				}

				var datos = {
					CodigoControl: "CodigoControl" + data[0].CodigoControl, //contador,
					CodigoProducto: data[0].CodigoProducto,
					CodigoAlterno: data[0].CodigoAlterno,
					TipoCodigoPrducto: data[0].TipoCodigoPrducto,
					DescripcionProducto: data[0].DescripcionProducto,
					ImagenPresentacion: $rootScope.GestionarImgPresentacion(data[0].ImagenPresentacion),
					Precio: data[0].Precio,
					Precio2: data[0].Precio2,
					PrecioSeleccion: data[0].PrecioSeleccion,
					ManejaLote: data[0].ManejaLote,
					CantidadProducto: 0,
					PrecioTotal: 0,
					CodigoUnidadPrincipal: data[0].CodigoUnidadPrincipal,
					IdSeguridad: data[0].IdSeguridad,
					Imagenes: $rootScope.GestionarListaImagenes(data[0].Imagenes, data[0].ImagenPresentacion),
					ClaveSeguridad: "",
					SaldoInventario: data[0].SaldoInventario,
					ProductoAgotado: data[0].ProductoAgotado,
					CantidadNoDisponible: data[0].CantidadNoDisponible,
					MensajeDisponibilidad: data[0].MensajeDisponibilidad,
					StrDescripcionUrlEcomerce: data[0].StrDescripcionUrlEcomerce,
					CodigoLoteSeleccion: data[0].CodigoLoteSeleccion,
					CodigoTallaSeleccion: data[0].CodigoTallaSeleccion,
					CodigoColorSeleccion: data[0].CodigoColorSeleccion,
					InventarioProducto: data[0].InventarioProducto,
					Alto: data[0].Alto,
					Largo: data[0].Largo,
					Ancho: data[0].Ancho,
					Peso: data[0].Peso,
				};


				if (data[0].ManejaLote == 1 && (carga_lote || carga_talla || carga_color)) {

					if (data[0].Precio == data[0].Precio2)
						$("#LblPrecioProd").text("$" + FormatoHgi.monto(data[0].Precio, 2));
					else
						$("#LblPrecioProd").text("$" + FormatoHgi.monto(data[0].Precio, 2) + " - $" + FormatoHgi.monto(data[0].Precio2, 2));

					if (data[0].InventarioProducto == null || data[0].InventarioProducto.length == 0) {
						$('#DivCaracteristicasProductos').hide();
					} else {
						$scope.CargarLotes(data[0].InventarioProducto);
						$scope.CargarTallas(data[0].InventarioProducto);
						$scope.CargarColores(data[0].InventarioProducto);



						lista_inventario_producto = data[0].InventarioProducto;
						$('#DivCaracteristicasProductos').show();
					}


				} else {
					$('#DivCaracteristicasProductos').hide();
					$("#LblPrecioProd").text("$" + FormatoHgi.monto(data[0].Precio, 2));
				}

				$scope.Datos = datos;

				$scope.TxtCodigoProducto = (data[0].TipoCodigoPrducto == 0 || data[0].TipoCodigoPrducto == 2) ? true : false;
				$scope.TxtCodigoAlterno = (data[0].TipoCodigoPrducto == 1 || data[0].TipoCodigoPrducto == 2) ? true : false;

				if (data[0].ManejaLote == 1 && (carga_lote || carga_talla || carga_color))
					$scope.CargarPrecio();

				//$rootScope.OcultarPaneles();
				$("#ListaProductosEcommerce").hide();
				$("#PnlDetalleProducto").show();
				ObtenerCantidaddelCarrito(data[0].CodigoProducto, data[0].ManejaLote);

				var lista_imagenes = [];
				var imagenes = $rootScope.GestionarListaImagenes(data[0].Imagenes, data[0].ImagenPresentacion);

				if (imagenes.length == 0) {
					lista_imagenes.push("../../../assets/img/producto-sin-imagen.png");
				} else {
					for (var i = 0; i < imagenes.length; i++) {
						lista_imagenes.push(imagenes[i].imagen);
					}
				}

				try {
					$rootScope.ActualizarItemTienda(data[0]);
				} catch (e) {

				}

				$("#targetGallery").dxGallery({
					dataSource: new DevExpress.data.DataSource({ store: lista_imagenes }),
					showNavButtons: true,
					width: "100%",
					height: "500",
					swipeEnabled: true,
					showNavButtons: true,
					showIndicator: true,
					onContentReady: function () {
						$('.dx-gallery-item-image')
							.on('dxpinch', function (args) {
								this._currentScale = this._currentScale ? this._currentScale * args.deltaScale : args.scale;
								$(this).css('transform', 'scale(' + this._currentScale + ')');
							});
					}
				});
			} else {
				$("#pnl_panel_producto_no_encontrado").show();
				$("#pnl_panel_producto").hide();
			}
		});

	}
	//**********************

	$scope.CargarLotes = function (inventario_producto) {
		lista_lotes = [];

		for (var i = 0; i < inventario_producto.length; i++) {
			if (lista_lotes == [])
				lista_lotes.push({ Codigo: inventario_producto[i].StrLote, Descripcion: inventario_producto[i].StrLote, Orden: inventario_producto[i].OrdenLote });
			else {
				var anexa_lote = true

				for (var l = 0; l < lista_lotes.length; l++) {
					if (lista_lotes[l].Codigo == inventario_producto[i].StrLote) {
						anexa_lote = false;
						break
					}
				}

				if (anexa_lote)
					lista_lotes.push({ Codigo: inventario_producto[i].StrLote, Descripcion: inventario_producto[i].StrLote, Orden: inventario_producto[i].OrdenLote });
			}
		}

		$scope.ListaLotes = lista_lotes;

		setTimeout(function () {
			var lista_ordenada = lista_lotes.sort((a, b) => {
				return a.Orden - b.Orden;
			});

			if (lote_seleccion != "*" && lote_seleccion != "") {
				$('#Lote' + lote_seleccion).removeClass('border-warning-400 text-dark');
				$('#Lote' + lote_seleccion).addClass('badge-warning border-warning-400 text-white');
			} else {
				lote_seleccion = lista_ordenada[0].Codigo;
				des_lote_seleccion = lista_ordenada[0].Descripcion;
				$('#Lote' + lista_ordenada[0].Codigo).removeClass('border-warning-400 text-dark');
				$('#Lote' + lista_ordenada[0].Codigo).addClass('badge-warning border-warning-400 text-white');
			}
			$scope.CargarPrecio();
		}, 500);
	}

	$scope.CargarTallas = function (inventario_producto) {
		lista_tallas = [];

		for (var i = 0; i < inventario_producto.length; i++) {
			if (lista_tallas == [])
				lista_tallas.push({ Codigo: inventario_producto[i].StrTalla, Descripcion: inventario_producto[i].TallaDescripcion, Orden: inventario_producto[i].OrdenTalla });
			else {
				var anexa_talla = true

				for (var t = 0; t < lista_tallas.length; t++) {
					if (lista_tallas[t].Codigo == inventario_producto[i].StrTalla) {
						anexa_talla = false;
						break
					}
				}

				if (anexa_talla)
					lista_tallas.push({ Codigo: inventario_producto[i].StrTalla, Descripcion: inventario_producto[i].TallaDescripcion, Orden: inventario_producto[i].OrdenTalla });
			}
		}

		$scope.ListaTallas = lista_tallas;

		setTimeout(function () {
			var lista_ordenada = lista_tallas.sort((a, b) => {
				return a.Orden - b.Orden;
			});

			if (talla_seleccion != "*" && talla_seleccion != "") {
				$('#Talla' + talla_seleccion).removeClass('border-warning-400 text-dark');
				$('#Talla' + talla_seleccion).addClass('badge-warning border-warning-400 text-white');
			} else {
				talla_seleccion = lista_ordenada[0].Codigo;
				des_talla_seleccion = lista_ordenada[0].Descripcion;
				$('#Talla' + lista_ordenada[0].Codigo).removeClass('border-warning-400 text-dark');
				$('#Talla' + lista_ordenada[0].Codigo).addClass('badge-warning border-warning-400 text-white');
			}
			$scope.CargarPrecio();
		}, 500);

	}

	$scope.CargarColores = function (inventario_producto) {
		lista_colores = [];

		for (var i = 0; i < inventario_producto.length; i++) {
			if (lista_colores == [])
				lista_colores.push({ Codigo: inventario_producto[i].StrColor, Descripcion: inventario_producto[i].ColorDescripcion, Orden: inventario_producto[i].OrdenColor });
			else {
				var anexa_color = true

				for (var e = 0; e < lista_colores.length; e++) {
					if (lista_colores[e].Codigo == inventario_producto[i].StrColor) {
						anexa_color = false;
						break
					}
				}

				if (anexa_color)
					lista_colores.push({ Codigo: inventario_producto[i].StrColor, Descripcion: inventario_producto[i].ColorDescripcion, Orden: inventario_producto[i].OrdenColor });
			}
		}

		$scope.ListaColores = lista_colores;

		setTimeout(function () {
			var lista_ordenada = lista_colores.sort((a, b) => {
				return a.Orden - b.Orden;
			});

			if (color_seleccion != "*" && color_seleccion != "") {
				$('#Color' + color_seleccion).removeClass('border-warning-400 text-dark');
				$('#Color' + color_seleccion).addClass('badge-warning border-warning-400 text-white');
			} else {
				color_seleccion = lista_ordenada[0].Codigo;
				des_color_seleccion = lista_ordenada[0].Descripcion;
				$('#Color' + lista_ordenada[0].Codigo).removeClass('border-warning-400 text-dark');
				$('#Color' + lista_ordenada[0].Codigo).addClass('badge-warning border-warning-400 text-white');
			}
			$scope.CargarPrecio();
		}, 500);
	}

	$scope.EventoItemLote = function (item) {

		if (item.Codigo == lote_seleccion) {
			$('#Lote' + item.Codigo).removeClass('badge-warning border-warning-400 text-white');
			$('#Lote' + item.Codigo).addClass('border-warning-400 text-dark');
			//lote_seleccion = "*";
			//des_lote_seleccion = "";
			$scope.CargarTallas(lista_inventario_producto);
			$scope.CargarColores(lista_inventario_producto);

		} else {
			for (var i = 0; i < lista_lotes.length; i++) {
				$('#Lote' + lista_lotes[i].Codigo).removeClass('badge-warning text-white');
				$('#Lote' + lista_lotes[i].Codigo).addClass('border-warning-400 text-dark');
			}

			lote_seleccion = item.Codigo;
			des_lote_seleccion = item.Descripcion;

			$('#Lote' + item.Codigo).removeClass('border-warning-400 text-dark');
			$('#Lote' + item.Codigo).addClass('badge-warning border-warning-400 text-white');

			var lista_nueva = [];
			for (var i = 0; i < lista_inventario_producto.length; i++) {
				if (lista_inventario_producto[i].StrLote == item.Codigo)
					lista_nueva.push(lista_inventario_producto[i]);
			}

			if (!carga_talla && !carga_color)
				$scope.CargarPrecio();
			else {
				if (carga_talla)
					$scope.CargarTallas(lista_nueva);

				if (carga_color)
					$scope.CargarColores(lista_nueva);
			}


		}
	}

	$scope.EventoItemTalla = function (item) {

		var procesa_lote = true;

		if (carga_lote) {
			if (lote_seleccion == "*") {
				procesa_lote = false;
				LoadNoty('warning', "Debe Seleccionar un/a " + descripcion_lote + " para continuar.");
			}
		}

		if (procesa_lote) {
			if (item.Codigo == talla_seleccion) {
				$('#Talla' + item.Codigo).removeClass('badge-warning border-warning-400 text-white');
				$('#Talla' + item.Codigo).addClass('border-warning-400 text-dark');
				//talla_seleccion = "*";
				//des_talla_seleccion = "";
				if (carga_lote) {
					var lista_nueva = [];
					for (var i = 0; i < lista_inventario_producto.length; i++) {
						if (lista_inventario_producto[i].StrLote == lote_seleccion)
							lista_nueva.push(lista_inventario_producto[i]);
					}

					if (carga_color)
						$scope.CargarColores(lista_nueva);
				} else {
					$scope.CargarColores(lista_inventario_producto);
				}
			} else {

				for (var i = 0; i < lista_tallas.length; i++) {
					$('#Talla' + lista_tallas[i].Codigo).removeClass('badge-warning text-white');
					$('#Talla' + lista_tallas[i].Codigo).addClass('border-warning-400 text-dark');
				}

				talla_seleccion = item.Codigo;
				des_talla_seleccion = item.Descripcion;

				$('#Talla' + item.Codigo).removeClass('border-warning-400 text-dark');
				$('#Talla' + item.Codigo).addClass('badge-warning border-warning-400 text-white');

				var lista_nueva = [];
				for (var i = 0; i < lista_inventario_producto.length; i++) {
					if (carga_lote) {
						if (lista_inventario_producto[i].StrLote == lote_seleccion && lista_inventario_producto[i].StrTalla == item.Codigo)
							lista_nueva.push(lista_inventario_producto[i]);
					} else {
						if (lista_inventario_producto[i].StrTalla == item.Codigo)
							lista_nueva.push(lista_inventario_producto[i]);
					}
				}

				if (carga_color)
					$scope.CargarColores(lista_nueva);
				else
					$scope.CargarPrecio();
			}
		}

	}

	$scope.EventoItemColor = function (item) {

		var procesa_color = true;

		if (carga_talla) {
			if (talla_seleccion == "*") {
				procesa_color = false;
				LoadNoty('warning', "Debe Seleccionar un/a " + descripcion_talla + " para continuar.");
			}
		} else if (carga_lote) {
			if (lote_seleccion == "*") {
				procesa_color = false;
				LoadNoty('warning', "Debe Seleccionar un/a " + descripcion_lote + " para continuar.");
			}
		}

		if (procesa_color) {
			if (item.Codigo == color_seleccion) {
				$('#Color' + item.Codigo).removeClass('badge-warning border-warning-400 text-white');
				$('#Color' + item.Codigo).addClass('border-warning-400 text-dark');
				color_seleccion = "*";
				des_color_seleccion = "";
			} else {
				for (var i = 0; i < lista_colores.length; i++) {
					$('#Color' + lista_colores[i].Codigo).removeClass('badge-warning text-white');
					$('#Color' + lista_colores[i].Codigo).addClass('border-warning-400 text-dark');
				}

				color_seleccion = item.Codigo;
				des_color_seleccion = item.Descripcion;

				$('#Color' + item.Codigo).removeClass('border-warning-400 text-dark');
				$('#Color' + item.Codigo).addClass('badge-warning border-warning-400 text-white');
			}

			if (color_seleccion != "*")
				$scope.CargarPrecio();

		}

	}

	$scope.CargarPrecio = function () {

		precio_seleccion = 0;

		SrvLotes.PrecioLoteProducto($scope.Datos.CodigoProducto, lote_seleccion, talla_seleccion, color_seleccion).then(function (response) {
			precio_seleccion = response;
			$("#LblPrecioProd").text("$" + FormatoHgi.monto(precio_seleccion, 2));
		});

	}

	$scope.ActivarImagenDetalle = function (index) {
		$("#targetGallery").dxGallery({ selectedIndex: index });
	}

	$scope.EliminarSeleccion = function (item) {
		$rootScope.EliminarItemCarrito(item, false);

		setTimeout(function () {
			ConsultarProducto(id_producto);
		}, 1000);

	}

	$("#intcantidad").dxNumberBox({
		min: 1,
		value: 1,
	});

	$("#btnAgregarCarrito").dxButton({
		type: 'default',
		icon: 'cart',
		text: 'Añadir al Carrito',
		useSubmitBehavior: false,
		onClick: function (e) {
			$("#Cant" + nombre_control).dxNumberBox({ value: $("#intcantidad").dxNumberBox('instance').option('value') });
			//$("#BtnAgregar" + nombre_control).click();

			var continua_proceso = true;

			if ($scope.Datos.ManejaLote == 1) {
				if (lista_lotes.length > 0 || lista_tallas.length > 0 || lista_colores > 0) {
					if (carga_lote && lote_seleccion == "*") {
						continua_proceso = false;
						LoadNoty('warning', "Debe Seleccionar un/a " + descripcion_lote + " para continuar.");
					}
					else if (carga_talla && talla_seleccion == "*") {
						continua_proceso = false;
						LoadNoty('warning', "Debe Seleccionar un/a " + descripcion_talla + " para continuar.");
					}
					else if (carga_color && color_seleccion == "*") {
						continua_proceso = false;
						LoadNoty('warning', "Debe Seleccionar un/a " + descripcion_color + " para continuar.");
					}
				}
			}

			if (continua_proceso) {
				if ($scope.Datos.ManejaLote == 1) {
					$scope.Datos.CodigoLoteSeleccion = lote_seleccion;
					$scope.Datos.DescripcionLoteSeleccion = des_lote_seleccion;

					$scope.Datos.CodigoTallaSeleccion = talla_seleccion;
					$scope.Datos.DescripcionTallaSeleccion = des_talla_seleccion;

					$scope.Datos.CodigoColorSeleccion = color_seleccion;
					$scope.Datos.DescripcionColorSeleccion = des_color_seleccion;
					$scope.Datos.PrecioSeleccion = precio_seleccion;
				} else {
					$scope.Datos.PrecioSeleccion = $scope.Datos.Precio;
				}

				$rootScope.AgregarProducto($scope.Datos);

				setTimeout(function () {
					ConsultarProducto(id_producto);
				}, 1000);
			}

		}
	});

	$scope.ActivaPrimeraImagen = function () {
		$("#product-0-item").addClass("active");


		//imageZoom("imagen-0-item", "myresult");

		//$("#PnlDetalleProducto").mouseover(function () {
		//	$("#myresult").hide();
		//	console.log("Fuera");
		//});

		//$("#imagen-0-item").mouseover(function () {
		//	$("#myresult").show();
		//	console.log("Dentro");
		//});



	}

	function ObtenerCantidaddelCarrito(codigo, maneja_lote) {
		var seleccion_session = [], lista_seleccion = [], count;

		seleccion_session = localStorage.getItem("SeleccionEcommerce");
		if (seleccion_session == null || seleccion_session == undefined || seleccion_session == '') {
			count = 0;
		} else {
			count = lista_seleccion.length;
			lista_seleccion = JSON.parse(seleccion_session);
		}

		if (maneja_lote == 0 || (!carga_lote && !carga_talla && !carga_color)) {
			$("#DivLoteSeleccionados").hide();

			$("#intcantidad").dxNumberBox({ value: 1 });
			for (var i = 0; i < lista_seleccion.length; i++) {
				if (lista_seleccion[i].CodigoProducto == codigo) {
					cantidad_item = "";
					$("#intcantidad").dxNumberBox({ value: lista_seleccion[i].CantidadProducto });
				}
			}

		}
		else {
			var lista_lotes_seleccionados = [];
			$scope.ListaSeleccionados = lista_lotes_seleccionados;

			for (var i = 0; i < lista_seleccion.length; i++) {
				if (lista_seleccion[i].CodigoProducto == codigo) {
					lista_lotes_seleccionados.push(lista_seleccion[i]);
				}
			}

			if (carga_lote) {
				$scope.DescripcionLote = descripcion_lote;
			}

			if (carga_talla) {
				$scope.DescripcionTalla = descripcion_talla;
			}

			if (carga_color) {
				$scope.DescripcionColor = descripcion_color;
			}

			if (lista_lotes_seleccionados.length == 0)
				$("#DivLoteSeleccionados").hide();
			else {
				$scope.ListaSeleccionados = lista_lotes_seleccionados;
				$("#DivLoteSeleccionados").show();
			}
		}

	}

});

function imageZoom(imgID, resultID) {
	var img, lens, result, cx, cy;
	img = document.getElementById(imgID);
	result = document.getElementById(resultID);
	/*create lens:*/
	lens = document.createElement("DIV");
	lens.setAttribute("class", "img-zoom-lens");
	/*insert lens:*/
	img.parentElement.insertBefore(lens, img);
	/*calculate the ratio between result DIV and lens:*/
	cx = result.offsetWidth / lens.offsetWidth;
	cy = result.offsetHeight / lens.offsetHeight;
	/*set background properties for the result DIV:*/
	result.style.backgroundImage = "url('" + img.src + "')";
	result.style.backgroundSize = (img.width * cx) + "px " + (img.height * cy) + "px";
	/*execute a function when someone moves the cursor over the image, or the lens:*/
	lens.addEventListener("mousemove", moveLens);
	img.addEventListener("mousemove", moveLens);
	/*and also for touch screens:*/
	lens.addEventListener("touchmove", moveLens);
	img.addEventListener("touchmove", moveLens);
	function moveLens(e) {
		var pos, x, y;
		/*prevent any other actions that may occur when moving over the image:*/
		e.preventDefault();
		/*get the cursor's x and y positions:*/
		pos = getCursorPos(e);
		/*calculate the position of the lens:*/
		x = pos.x - (lens.offsetWidth / 2);
		y = pos.y - (lens.offsetHeight / 2);
		/*prevent the lens from being positioned outside the image:*/
		if (x > img.width - lens.offsetWidth) { x = img.width - lens.offsetWidth; }
		if (x < 0) { x = 0; }
		if (y > img.height - lens.offsetHeight) { y = img.height - lens.offsetHeight; }
		if (y < 0) { y = 0; }
		/*set the position of the lens:*/
		lens.style.left = x + "px";
		lens.style.top = y + "px";
		/*display what the lens "sees":*/
		result.style.backgroundPosition = "-" + (x * cx) + "px -" + (y * cy) + "px";
	}
	function getCursorPos(e) {
		var a, x = 0, y = 0;
		e = e || window.event;
		/*get the x and y positions of the image:*/
		a = img.getBoundingClientRect();
		/*calculate the cursor's x and y coordinates, relative to the image:*/
		x = e.pageX - a.left;
		y = e.pageY - a.top;
		/*consider any page scrolling:*/
		x = x - window.pageXOffset;
		y = y - window.pageYOffset;
		return { x: x, y: y };
	}
}