app.controller('ControllerPedidoEnCurso', function ControllerPedidoEnCurso($scope, $rootScope, $http, $location, SrvEcommerceComprador) {


	$rootScope.PedidoEnCurso = function () {

		$rootScope.OcultarPaneles();
		$("#PnlPedidoEnCurso").show();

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

			}
		});


		$("#MenuComprador").dxMenu({
			dataSource: menuData,
			hideSubmenuOnMouseLeave: false,
			displayExpr: "name",
			orientation: 'vertical',
			onItemClick: function (data) {

				switch (data.itemData.id) {
					case "0": break;
					case "1": break;
					case "2": break;
					case "3": break;
					case "4":
						$rootScope.CerrarSesion();
						break;
				}

			}
		})

	}


	var menuData = [
	{
		id: "0",
		name: "Pedido En Curso",
	},
	{
		id: "1",
		name: "Mi Cuenta",
	},
	{
		id: "2",
		name: "Mis Pedidos",
	},
	{
		id: "4",
		name: "Cerrar Mi Cuenta",
	}];



});
