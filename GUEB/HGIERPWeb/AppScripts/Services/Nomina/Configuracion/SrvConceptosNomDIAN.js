app.config(function ($httpProvider) {
	$httpProvider.interceptors.push(myInterceptorToken);
})
app.service('SrvConceptosNomDIAN', function ($http, $location, $q) {

	//Obtener todos los ConceptosNomDIAN
	this.Obtener = function (operacion) {
		return $http.get(sessionStorage.getItem("RutaServicios") + '/api/ConceptosNomDIAN/Consultar?operacion=' + operacion).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	//Obtener todos los ConceptosNomDIAN sin permisos
	this.ObtenerSinPermiso = function (operacion) {
		return $http.get(sessionStorage.getItem("RutaServicios") + '/api/ConceptosNomDIAN/Consultar?operacion=' + operacion + '&valida_permiso=false').then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}




});