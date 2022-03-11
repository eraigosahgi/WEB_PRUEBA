app.controller('ControllerPedidoEnCurso', function ControllerPedidoEnCurso($scope, $rootScope, $http, $location, SrvEcommerceDoc) {

	var carga_lote = false, carga_talla = false, carga_color = false;
	var descripcion_lote = "Lote", descripcion_talla = "Talla", descripcion_color = "Color";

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

			carga_lote = (localStorage.getItem("carga_lote") == "false") ? false : true;
			carga_talla = (localStorage.getItem("carga_talla") == "false") ? false : true;
			carga_color = (localStorage.getItem("carga_color") == "false") ? false : true;
			descripcion_lote = localStorage.getItem("descripcion_lote"), descripcion_talla = localStorage.getItem("descripcion_talla"), descripcion_color = localStorage.getItem("descripcion_color");

			sessionStorage.setItem("IdCompra", data.Guid);

			localStorage.setItem("SeleccionEcommerce", data.StrDataCarroCompras);

			var lista_seleccion = [], total_compra = 0;

			lista_seleccion = lista_seleccion = JSON.parse(data.StrDataCarroCompras);

			$scope.TxtLoteCarrito = carga_lote;
			$scope.TxtTallaCarrito = carga_talla;
			$scope.TxtColorCarrito = carga_color;

			if (carga_lote) {
				$scope.DescripcionLote = descripcion_lote;
			}

			if (carga_talla) {
				$scope.DescripcionTalla = descripcion_talla;
			}

			if (carga_color) {
				$scope.DescripcionColor = descripcion_color;
			}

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
			localStorage.removeItem("SeleccionEcommerce");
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

});
