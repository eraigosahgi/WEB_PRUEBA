app.controller('ControllerDetalleProdutos', function ControllerDetalleProdutos($scope, $rootScope, $http, $location, SrvProductos) {
	var nombre_control;
	var scroll = 0;

	$rootScope.consultarDetalleProducto = function (codigo, plantilla, control) {
		SrvProductos.ObtenerEcommerce("00000000-0000-0000-0000-000000000000", codigo, "*", "*", sessionStorage.getItem("RutaServicios"), 1, 0, false, 0, 0, 0, "*", 0, true, false).then(function (data) {
			try {
				scroll = $(window).scrollTop();
				console.log(data);
				$('#txtDesCortaProductoDet').html(data[0].DescrcipcionCorta);

			} catch (e) {
			}
			nombre_control = plantilla + control;
			$scope.Datos = data[0];
			$rootScope.OcultarPaneles();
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

			$rootScope.ActualizarItemTienda(data[0]);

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
		});
	}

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
			$("#BtnAgregar" + nombre_control).click();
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
		seleccion_session = sessionStorage.getItem("SeleccionEcommerce");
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