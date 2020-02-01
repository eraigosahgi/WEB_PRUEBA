var AppSrvConceptosNotasDIAN = angular.module('AppSrvConceptosNotasDIAN', ['dx'])
.config(function ($httpProvider) {
	$httpProvider.interceptors.push(myInterceptorToken);
})
.service('SrvConceptosNotasDIAN', function ($http, $location, $q) {

	
	this.Obtener = function (tipo_documento) {
		return $http.get(sessionStorage.getItem("RutaServicios") + '/api/ConceptosNotasDIAN/Consultar?tipo_documento=' + tipo_documento).then(function (response) {
			return response.data;
		}, function (response) {
			DevExpress.ui.notify(response.data, 'error', 3000);
			return $q.reject(response.data);
		});
	}


});