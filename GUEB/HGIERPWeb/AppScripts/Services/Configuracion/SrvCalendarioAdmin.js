var AppSrvCalendarioAdmin = angular.module('AppSrvCalendarioAdmin', ['dx'])
.config(function ($httpProvider) {
	$httpProvider.interceptors.push(myInterceptorToken);
})
.service('SrvCalendarioAdmin', function ($http, $location, $q) {

	this.Consultar = function (anyo) {
		return $http.get(sessionStorage.getItem("RutaServicios") + '/api/CalendarioAdmin/Consultar?anyo=' + anyo).then(function (response) {
			return response.data;
		}, function (response) {
			DevExpress.ui.notify(response.data, 'error', 3000);
			return $q.reject(response.data);
		});
	}

	//Ontener todas las CalendarioAdmin
	this.ConsultarSinPermiso = function (anyo) {
		return $http.get(sessionStorage.getItem("RutaServicios") + '/api/CalendarioAdmin/Consultar?anyo=' + anyo + '&valida_permiso=false').then(function (response) {
			return response.data;
		}, function (response) {
			DevExpress.ui.notify(response.data, 'error', 3000);
			return $q.reject(response.data);
		});
	}

});