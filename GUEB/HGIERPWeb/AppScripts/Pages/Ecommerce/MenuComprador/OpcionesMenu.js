app.controller('ControllerOpcionesMenu', function ControllerOpcionesMenu($scope, $rootScope, $http, $location) {

	$rootScope.CrearMenu = function () {

		$("#PnlMenuComprador").show();

		$("#MenuComprador").dxMenu({
			dataSource: MenuOptions,
			hideSubmenuOnMouseLeave: false,
			displayExpr: "name",
			orientation: 'horizontal',
			onItemClick: function (data) {

				switch (data.itemData.id) {
					case "0":
						var seleccion_session = sessionStorage.getItem("SeleccionEcommerce");
						if (seleccion_session == null || seleccion_session == undefined || seleccion_session == '')
							LoadSwalBasic('info', 'Notificación', 'Debes seleccionar al menos un producto para continuar.', 'btn btn-info', 'Aceptar');
						else
							$rootScope.PedidoEnCurso();
						break;
					case "1":
						$rootScope.CargarFormRegistrarComprador();
						break;
					case "2":
						$rootScope.CargarFormRestablecerClave(); break;
					case "3": break;
					case "4":
						$rootScope.CerrarSesion();
						break;
				}

			}
		});

	}

});

var MenuOptions = [
	{ id: "0", name: "Pedido En Curso", },
	{ id: "1", name: "Mis Datos", },
	{ id: "2", name: "Seguridad", },
	{ id: "3", name: "Mis Pedidos", },
	{ id: "4", name: "Cerrar Mi Cuenta", }];
