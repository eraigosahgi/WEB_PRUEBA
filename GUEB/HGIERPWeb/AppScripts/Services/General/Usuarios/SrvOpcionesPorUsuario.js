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



	this.GestionarOpciones = function (usuario,datos) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/OpcionesPorUsuario/GestionarOpciones?usuario=' + usuario, data: datos, method: 'Post' }).then(function (response) {
			return response.data;
		}, function (response) {
			DevExpress.ui.notify(response.data, 'error', 3000);
			return $q.reject(response.data);
		});
	}
	
	

});