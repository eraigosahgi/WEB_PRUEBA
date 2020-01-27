var AppSrvEmpresas = angular.module('AppSrvEmpresas', ['dx'])
.config(function ($httpProvider) {
	$httpProvider.interceptors.push(myInterceptorToken);
})
.service('SrvEmpresas', function ($http, $location, $q) {

	//Ontener todas las empresas
	this.Obtener = function () {
		return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Empresas/Consultar').then(function (response) {
			return response.data;
		}, function (response) {
			DevExpress.ui.notify(response.data, 'error', 3000);
			return $q.reject(response.data);
		});
	}

});