app.config(function ($httpProvider) {
	$httpProvider.interceptors.push(myInterceptorToken);
})
app.service('SrvUtilidadesGenerales', function ($http, $location, $q) {

	this.ObtenerProcesosUtilidad = function (opcion_utilidad) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/UtilidadesGenerales/ObtenerProcesosUtilidad', method: 'Get' }).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}


	this.UtilidadesGenerales = function (opcion_utilidad) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/UtilidadesGenerales/UtilidadesGenerales?opcion_utilidad=' + opcion_utilidad, method: 'Put' }).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

});