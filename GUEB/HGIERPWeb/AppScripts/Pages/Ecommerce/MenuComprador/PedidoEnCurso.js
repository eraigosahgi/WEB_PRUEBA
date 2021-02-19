app.controller('ControllerPedidoEnCurso', function ControllerPedidoEnCurso($scope, $rootScope, $http, $location, SrvEcommerceDoc) {

	function BtnPagarDetalleAuth() {
		SrvEcommerceDoc.IniciarPago(sessionStorage.getItem("IdCompra")).then(function (data) {
			window.location.replace(data);
		});
	}

	function BtnConfirmarDetalleAuth() {
		var TblEcommerceDoc =
				{
					StrDataCarroCompras: JSON.stringify($scope.SeleccionProductos),
					GuidComprador: sessionStorage.getItem("IdUser"),
					StrObservaciones: $("#txtObservacionesCompraAuth").dxTextArea("instance").option().value
				}

		SrvEcommerceDoc.Guardar(TblEcommerceDoc).then(function (data) {

			sessionStorage.setItem("IdCompra", data.Guid);

			sessionStorage.setItem("SeleccionEcommerce", data.StrDataCarroCompras);

			var lista_seleccion = [], total_compra = 0;

			lista_seleccion = lista_seleccion = JSON.parse(data.StrDataCarroCompras);
			$scope.DetallePedidoCurso = lista_seleccion;

			for (var i = 0; i < lista_seleccion.length; i++) {
				if (lista_seleccion[i].ProductoAgotado == false && lista_seleccion[i].CantidadNoDisponible == false)
					total_compra = total_compra + lista_seleccion[i].PrecioTotal;
			}

			$('#PedidoCurso_TotalCompra').text("$ " + FormatoHgi.monto(total_compra, 2));

			$("#BtnPagarDetalleAuth").dxButton({
				visible: true,
			});

			$("#BtnConfirmarDetalleAuth").dxButton({
				visible: false,
			});

		}, function errorCallback(response) {
			$rootScope.OcultarPaneles();
			$('#wait').hide();
			$("#PnlConfirmarCompra").hide();
			$("#ListaProductosEcommerce").show();
			sessionStorage.removeItem("SeleccionEcommerce");
			$rootScope.CargarResumenCarrito();
			swal.fire({
				title: 'Notificación', text: response, type: 'warning', buttonsStyling: false, confirmButtonClass: 'btn btn-warning',
			});
		});
	}

	$("#BtnContinuarDetalleAuth").dxButton({
		tabIndex: 10012,
		type: 'default',
		icon: 'cart',
		text: 'Seguir Comprando',
		onClick: function () {
			$rootScope.CerrarFormulario();
		}
	});

	$("#BtnPagarDetalleAuth").dxButton({
		tabIndex: 10012,
		icon: 'money',
		text: "Pagar",
		type: "default",
		visible: false,
		onClick: function () {
			BtnPagarDetalleAuth();
		}
	});

	$("#BtnConfirmarDetalleAuth").dxButton({
		tabIndex: 10012,
		icon: 'todo',
		text: "Confirmar Pedido",
		type: "default",
		visible: true,
		onClick: function (e) {
			BtnConfirmarDetalleAuth();
		}
	});

	$rootScope.PedidoEnCurso = function () {

		var seleccion_session = sessionStorage.getItem("SeleccionEcommerce");

		if (seleccion_session == null || seleccion_session == undefined || seleccion_session == '') {
			LoadSwalBasic('info', 'Notificación', 'Debe seleccionar al menos un producto para continuar.', 'btn btn-info', 'Aceptar');
			$rootScope.CerrarFormulario();
		} else {
			$rootScope.OcultarPaneles();
			$("#PnlPedidoEnCurso").show();
			$rootScope.CrearMenu();

			var datos_recalcular = {
				id_comprador: sessionStorage.getItem("IdUser"),
				seleccion_carrito: sessionStorage.getItem("SeleccionEcommerce"),
				precio_tercero: true,
				ip_imagenes: sessionStorage.getItem("RutaServicios"),
			};

			SrvEcommerceDoc.RecalcularListaSeleccion(datos_recalcular).then(function (response) {

				if (response != null && response != "") {
					sessionStorage.setItem("SeleccionEcommerce", response);

					var lista_seleccion = [], total_compra = 0;

					lista_seleccion = lista_seleccion = JSON.parse(response);
					$scope.DetallePedidoCurso = lista_seleccion;

					for (var i = 0; i < lista_seleccion.length; i++) {
						if (lista_seleccion[i].ProductoAgotado == false && lista_seleccion[i].CantidadNoDisponible == false)
							total_compra = total_compra + lista_seleccion[i].PrecioTotal;
					}

					$('#PedidoCurso_TotalCompra').text("$ " + FormatoHgi.monto(total_compra, 2));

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

});
