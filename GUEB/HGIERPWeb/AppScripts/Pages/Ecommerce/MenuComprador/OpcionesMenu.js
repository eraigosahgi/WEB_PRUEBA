app.controller('ControllerOpcionesMenu', function ControllerOpcionesMenu($scope, $rootScope, $http, $location) {

	$rootScope.CrearMenu = function () {

		$("#PnlMenuComprador").show();

		$("#MenuComprador").dxTabs({
			dataSource: tabs,
			selectedIndex: 0,
			onItemClick: function (e) {

				switch (e.itemData.id) {
					case 0:
						$rootScope.CerrarFormulario();
						break;

					case 1:
						var seleccion_session = sessionStorage.getItem("SeleccionEcommerce");
						if (seleccion_session == null || seleccion_session == undefined || seleccion_session == '')
							LoadSwalBasic('info', 'Notificación', 'Debes seleccionar al menos un producto para continuar.', 'btn btn-info', 'Aceptar');
						else
							$rootScope.PedidoEnCurso();
						break;

					case 2:
						$rootScope.CargarFormRegistrarComprador();
						break;

					case 3:
						$rootScope.SolicitarCambioClave();
						break;

					case 4:
						$rootScope.CargarPedidosComprador();
						break;

					case 5:
						$rootScope.CerrarSesion();
						break;
				}
			}
		});

	}

});


var tabs = [
{ id: 0, text: "Tienda", icon: "cart", },
{ id: 1, text: "Pedido En Curso", icon: "tags", },
{ id: 2, text: "Mis Datos", icon: "tags", },
{ id: 3, text: "Seguridad", icon: "tags", },
{ id: 4, text: "Mis Pedidos", icon: "tags", },
{ id: 5, text: "Cerrar Sesión", icon: "tags", }
];