var AppSrvFEResolucion = angular.module('AppSrvFEResolucion', ['dx'])
.config(function ($httpProvider) {
	$httpProvider.interceptors.push(myInterceptorToken);
})
.service('SrvFEResolucion', function ($http, $location, $q) {

	//Obtener configuración
	this.Consultar = function (datos) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/FEResolucion/Consultar/', data: datos, method: 'Post' }).then(function (response) {
			return response.data;
		}, function (response) {
			DevExpress.ui.notify(response.data, 'error', 3000);
			return $q.reject(response.data);
		});
	}

});