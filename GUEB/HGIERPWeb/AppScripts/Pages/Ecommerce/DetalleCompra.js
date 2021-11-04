
app.controller('ControllerDetalleCompra', function ControllerDetalleCompra($scope, $rootScope, $http, $location, SrvEcommerceDoc) {

	$("#BotonNuevaCompra").dxButton({
		type: 'default',
		icon: 'arrowright',
		text: 'Nueva Compra',
		onClick: function (e) {
			sessionStorage.removeItem("ref_doc");
			//window.location.replace('/Views/Pages/Ecommerce/Tienda.html');
			window.location.replace('/');
		}
	});

	$("#BotonRefescarDatos").dxButton({
		type: 'default',
		icon: 'check',
		text: 'Validar Pago',
		onClick: function (e) {
			$rootScope.VerificarPago();
		}
	});

	$rootScope.VerificarPago = function () {
		SrvEcommerceDoc.VerificarPagoPS(sessionStorage.getItem("ref_doc")).then(function (data) {
			$rootScope.CargarInformacion(data);
		});
	}

});

