var AppSrvAyuda = angular.module('AppSrvAyuda', ['dx'])
.config(function ($httpProvider) {
	$httpProvider.interceptors.push(myInterceptorToken);
})
.service('SrvAyuda', function ($http, $location, $q) {

	this.ObtenerDiccionarioAyuda = function () {
		return $http.get(sessionStorage.getItem("RutaServicios") + '/api/ObtenerDiccionarioAyuda').then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}
});