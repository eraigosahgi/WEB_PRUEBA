app.controller('ControllerDetalleProdutos', function ControllerDetalleProdutos($scope, $rootScope, $http, $location, SrvProductos) {
	var nombre_control;

	$rootScope.consultarDetalleProducto = function (codigo, plantilla, control) {
		SrvProductos.ObtenerEcommerce(codigo, "*", "*", sessionStorage.getItem("RutaServicios"), 1, 0, false, 0, 0, 0, "*", 0, true).then(function (data) {
			nombre_control = plantilla + control;
			$scope.Datos = data[0];
			$("#ListaProductosEcommerce").hide();
			$("#PnlDetalleProducto").show();
			ObtenerCantidaddelCarrito(data[0].IdSeguridad);
		});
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

	$("#btnCerrarDetalle").dxButton({
		type: 'default',
		icon: 'close',
		useSubmitBehavior: false,
		onClick: function (e) {
			$("#ListaProductosEcommerce").show();
			$("#PnlDetalleProducto").hide();
		}
	});

	$scope.ActicaPrimeraImagen = function () {
		$("#product-0-item").addClass("active");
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