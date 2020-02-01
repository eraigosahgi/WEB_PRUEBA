var AppSrvConceptosDocAdicionalDIAN = angular.module('AppSrvConceptosDocAdicionalDIAN', ['dx'])
.config(function ($httpProvider) {
	$httpProvider.interceptors.push(myInterceptorToken);
})
.service('SrvConceptosDocAdicionalDIAN', function ($http, $location, $q) {


	this.Obtener = function () {
		return $http.get(sessionStorage.getItem("RutaServicios") + '/api/ConceptosDocAdicionalDIAN').then(function (response) {
			return response.data;
		}, function (response) {
			DevExpress.ui.notify(response.data, 'error', 3000);
			return $q.reject(response.data);
		});
	}


});