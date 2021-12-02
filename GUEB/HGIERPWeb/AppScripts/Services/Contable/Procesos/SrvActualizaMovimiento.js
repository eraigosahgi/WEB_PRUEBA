app.config(function ($httpProvider) {
	$httpProvider.interceptors.push(myInterceptorToken);
})
app.service('SrvActualizaMovimiento', function ($http, $location, $q) {

	//Procesar Actualiza movimiento contable
	this.Actualizar = function () {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/ActualizaMovimiento/Actualizar', method: 'Put' }).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

});