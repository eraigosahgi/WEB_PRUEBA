var AppSrvPSConfiguraciones = angular.module('AppSrvPSConfiguraciones', ['dx'])
.config(function ($httpProvider) {
	$httpProvider.interceptors.push(myInterceptorToken);
})
.service('SrvPSConfiguraciones', function ($http, $location, $q) {

	this.Obtener = function (ambiente, version) {
		return $http.get(sessionStorage.getItem("RutaServicios") + '/api/PSConfiguraciones/ObtenerUrl?ambiente=' + ambiente + '&version=' + version).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	this.ObtenerUrlConValidacionFE = function (ambiente, version) {
		return $http.get(sessionStorage.getItem("RutaServicios") + '/api/PSConfiguraciones/ObtenerUrlConValidacionFE?ambiente=' + ambiente + '&version=' + version).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

});