app.controller('ControllerDetalleProdutos', function ControllerDetalleProdutos($scope, $rootScope, $http, $location, SrvProductos, SrvLicenciamiento, SrvAutenticacion,SrvEmpresas) {
	var nombre_control = "";
	var scroll = 0;
	var plantilla = '';
	var control_params = '';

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

	var id_producto = location.search.split('ID=')[1];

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

			//Dirección Empresa - FOOTER
			if (response.StrDireccion != null && response.StrDireccion != "") {
				$('#DivDireccionEmpresa').show();
				$('#LblDireccionEmpresa').text(response.StrDireccion);
			} else {
				$('#DivDireccionEmpresa').hide();
			}

			//Email Empresa - FOOTER
			if (response.StrMail != null && response.StrMail != "") {
				$('#DivEmailEmpresa').show();
				$('#LblEmailEmpresa').text(response.StrMail);
			} else {
				$('#DivEmailEmpresa').hide();
			}

			//Telefono Empresa - FOOTER
			if (response.StrTelefono != null && response.StrTelefono != "") {
				$('#DivTelefonoEmpresa').show();
				$('#LblTelefonoEmpresa').text(response.StrTelefono);
			} else {
				$('#DivTelefonoEmpresa').hide();
			}

			//Web Empresa - FOOTER
			if (response.StrWeb != null && response.StrWeb != "") {
				$('#DivWebEmpresa').show();
				$('#LblWebEmpresa').text(response.StrWeb);
				document.getElementById('LinkWebEmpresa').setAttribute('href', response.StrWeb);
			} else {
				$('#DivWebEmpresa').hide();
			}


			if (response.Logo != undefined && response.Logo != "") {
				$('#logo_empresa').attr("src", "data:image/png;base64, " + response.Logo);
				$('#logo_empresa').show();
				$('#logo_empresa_footer').attr("src", "data:image/png;base64, " + response.Logo);
				$('#logo_empresa_footer').show();
			} else {
				$('#logo_empresa').hide();
				$('#logo_empresa_footer').hide();
			}
		});
	}
	

	//**************

	function ConsultarProducto(codigo) {

		SrvProductos.ObtenerEcommerce("00000000-0000-0000-0000-000000000000", "*", "*", "*", sessionStorage.getItem("RutaServicios"), 1, 0, false, 0, 0, 0, "*", 0, true, codigo).then(function (data) {

			if (data.length > 0) {

				$("#pnl_panel_producto_no_encontrado").hide();
				$("#pnl_panel_producto").show();

				try {
					scroll = $(window).scrollTop();
					console.log(data);
					$('#txtDesCortaProductoDet').html(data[0].DescrcipcionCorta);

				} catch (e) {
				}
				try {
					nombre_control = plantilla + control;
				} catch (e) {

				}


				var datos = {
					CodigoControl: "CodigoControl" + data[0].CodigoProducto, //contador,
					CodigoProducto: data[0].CodigoProducto,
					DescripcionProducto: data[0].DescripcionProducto,
					ImagenPresentacion: $rootScope.GestionarImgPresentacion(data[0].Imagenes),
					PorcentajeIva: data[0].PorcentajeIva,
					PrecioLista: data[0].PrecioLista,
					PrecioConIva: data[0].PrecioConIva,
					PrecioSinIva: data[0].PrecioSinIva,
					ValorDescuento: data[0].ValorDescuento,
					ValorIva: data[0].ValorIva,
					CantidadProducto: 0,
					PrecioTotal: 0,
					CodigoUnidadPrincipal: data[0].CodigoUnidadPrincipal,
					IdSeguridad: data[0].IdSeguridad,
					Imagenes: $rootScope.GestionarListaImagenes(data[0].Imagenes),
					ClaveSeguridad: "",
					SaldoInventario: data[0].SaldoInventario,
					ProductoAgotado: data[0].ProductoAgotado,
					CantidadNoDisponible: data[0].CantidadNoDisponible,
					MensajeDisponibilidad: data[0].MensajeDisponibilidad,
					StrDescripcionUrlEcomerce: data[0].StrDescripcionUrlEcomerce
				};

				$scope.Datos = datos;
				//$rootScope.OcultarPaneles();
				$("#ListaProductosEcommerce").hide();
				$("#PnlDetalleProducto").show();
				ObtenerCantidaddelCarrito(data[0].IdSeguridad);

				var lista_imagenes = [];
				var imagenes = $rootScope.GestionarListaImagenes(data[0].Imagenes);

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
			CargarImagenPrincipal();
		});
	}
	//**********************

	$scope.ActivarImagenDetalle = function (index) {
		$("#targetGallery").dxGallery({ selectedIndex: index });
	}

	$("#intcantidad").dxNumberBox({
		min: 1,
		value: 1,
	});

	$("#btnAgregarCarrito").dxButton({
		type: 'default',
		icon: 'cart',
		text: 'Agregar al Carrito',
		useSubmitBehavior: false,
		onClick: function (e) {
			$("#Cant" + nombre_control).dxNumberBox({ value: $("#intcantidad").dxNumberBox('instance').option('value') });
			//$("#BtnAgregar" + nombre_control).click();

			$rootScope.AgregarProducto($scope.Datos);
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

	function ObtenerCantidaddelCarrito(IdSeguridad) {
		var seleccion_session = [], lista_seleccion = [], count;
		seleccion_session = localStorage.getItem("SeleccionEcommerce");
		if (seleccion_session == null || seleccion_session == undefined || seleccion_session == '') {
			count = 0;
		} else {
			count = lista_seleccion.length;
			lista_seleccion = JSON.parse(seleccion_session);
		}

		$("#intcantidad").dxNumberBox({ value: 1 });
		for (var i = 0; i < lista_seleccion.length; i++) {
			if (lista_seleccion[i].IdSeguridad == IdSeguridad) {
				cantidad_item = "";
				$("#intcantidad").dxNumberBox({ value: lista_seleccion[i].CantidadProducto });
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