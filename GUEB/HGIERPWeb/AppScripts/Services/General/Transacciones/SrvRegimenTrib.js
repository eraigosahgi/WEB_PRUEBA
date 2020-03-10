var AppSrvRegimenTrib = angular.module('AppSrvRegimenTrib', ['dx'])
.config(function ($httpProvider) {
	$httpProvider.interceptors.push(myInterceptorToken);
})
.service('SrvRegimenTrib', function ($http, $location, $q) {

	//Ontener todos los registros
	this.Obtener = function () {
		return $http.get(sessionStorage.getItem("RutaServicios") + '/api/RegimenTribApi/Consultar').then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

});