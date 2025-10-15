var AppSrvConceptosNotasDIAN = angular.module('AppSrvConceptosNotasDIAN', ['dx'])
.config(function ($httpProvider) {
	$httpProvider.interceptors.push(myInterceptorToken);
})
.service('SrvConceptosNotasDIAN', function ($http, $location, $q) {

	
	this.Obtener = function (tipo_documento) {
		return $http.get(sessionStorage.getItem("RutaServicios") + '/api/ConceptosNotasDIAN/Consultar?tipo_documento=' + tipo_documento).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	this.ObtenerSinPermiso = function (tipo_documento) {
		return $http.get(sessionStorage.getItem("RutaServicios") + '/api/ConceptosNotasDIAN/Consultar?tipo_documento=' + tipo_documento + '&validar_permiso=false').then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}


});