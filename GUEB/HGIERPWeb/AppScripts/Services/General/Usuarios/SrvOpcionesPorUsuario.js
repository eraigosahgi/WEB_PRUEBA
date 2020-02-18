var AppSrvOpcionesPorUsuario = angular.module('AppSrvOpcionesPorUsuario', ['dx'])
.config(function ($httpProvider) {
	$httpProvider.interceptors.push(myInterceptorToken);
})
.service('SrvOpcionesPorUsuario', function ($http, $location, $q) {


	this.Obtener = function (usuario) {
		return $http.get(sessionStorage.getItem("RutaServicios") + '/api/OpcionesPorUsuario/Consultar?usuario='+usuario).then(function (response) {
			return response.data;
		}, function (response) {
			DevExpress.ui.notify(response.data, 'error', 3000);
			return $q.reject(response.data);
		});
	}

	

});