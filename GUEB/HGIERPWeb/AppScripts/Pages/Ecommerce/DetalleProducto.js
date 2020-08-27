var AppCarroComprasDetalle = angular.module('AppCarroComprasDetalle', ["dx", "ngRoute", "AppSrvProductos"]);
AppCarroComprasDetalle.controller('ControllerCarroComprasDetalle', function ControllerCarroComprasDetalle($scope, $http, $location, SrvProductos) {

	consultarDetalleProducto("0001");

	function consultarDetalleProducto(codigo) {
		SrvProductos.ObtenerPorId(codigo).then(function (data) {
			console.log(data);
			$scope.Datos = data.Datos;
			$scope.ListaImagenes = data.Datos.imagenes;
			$scope.IntPrecio1 = data.Datos.IntPrecio1
			$scope.StrDescripcion = data.Datos.StrDescripcion
			$scope.StrDescripcionCorta = data.Datos.StrDescripcionCorta

		});
	}

	$("#intcantidad").dxNumberBox({
		min: 1,
		value: 1,
	});

	$("#btnAgregarCarrito").dxButton({
		//type: 'success',
		icon: 'cart',
		text: 'Agregar al Carrito',
		useSubmitBehavior: false,
		onClick: function (e) {

		}
	});

	
	$scope.ActicaPrimeraImagen = function () {
		$("#product-0-item").addClass("active");
	}


});