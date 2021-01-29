app.controller('ControllerPedidoEnCurso', function ControllerPedidoEnCurso($scope, $rootScope, $http, $location, SrvEcommerceDoc) {

	$rootScope.PedidoEnCurso = function () {

		$rootScope.OcultarPaneles();
		$("#PnlPedidoEnCurso").show();
		$rootScope.CrearMenu();

		var lista_seleccion = [];

		var seleccion_session = sessionStorage.getItem("SeleccionEcommerce");

		if (seleccion_session == null || seleccion_session == undefined || seleccion_session == '') { } else {

			lista_seleccion = lista_seleccion = JSON.parse(seleccion_session);

			$scope.DetallePedidoCurso = lista_seleccion;

			var total_compra = 0;

			for (var i = 0; i < lista_seleccion.length; i++) {
				total_compra = total_compra + lista_seleccion[i].PrecioTotal;
			}
			$('#PedidoCurso_TotalCompra').text("$ " + FormatoHgi.monto(total_compra, 2));
		}

		$("#txtObservacionesCompraAuth").dxTextArea({
			value: "",
		});

		$("#BtnContinuarDetalleAuth").dxButton({
			tabIndex: 10012,
			text: "Seguir Comprando",
			type: "default",
			onClick: function () {
				$rootScope.CerrarFormulario();
			}
		});

		$("#BtnPagarDetalleAuth").dxButton({
			tabIndex: 10012,
			icon: 'money',
			text: "Pagar",
			type: "default",
			onClick: function () {
				var TblEcommerceDoc =
					{
						StrDataCarroCompras: JSON.stringify($scope.SeleccionProductos),
						GuidComprador: sessionStorage.getItem("IdUser"),
						StrObservaciones: $("#txtObservacionesCompraAuth").dxTextArea("instance").option().value
					}

				console.log(TblEcommerceDoc);

				SrvEcommerceDoc.PagoDirecto(TblEcommerceDoc).then(function (data) {
					window.location.assign(data);
				}, function errorCallback(response) {
					$('#wait').hide();
					swal.fire({
						title: 'Notificación', text: response, type: 'warning', buttonsStyling: false, confirmButtonClass: 'btn btn-warning',
					});

				});
			}
		});

	}



});
