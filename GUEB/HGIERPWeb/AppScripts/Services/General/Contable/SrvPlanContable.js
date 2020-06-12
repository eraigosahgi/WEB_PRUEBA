app.config(function ($httpProvider) {
	$httpProvider.interceptors.push(myInterceptorToken);
})
app.service('SrvPlanContable', function ($http, $location, $q) {


	//Obtener el Plan Contable
	this.Obtener = function () {
		return $http.get(sessionStorage.getItem("RutaServicios") + '/api/PlanContable/Consultar').then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	//Obtener el Plan Contable EQ
	this.Obtener = function () {
		return $http.get(sessionStorage.getItem("RutaServicios") + '/api/PlanContable/ConsultarEQ').then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}


	//Ontener codigo y descipcion del plan contable
	this.ObtenerSinPermiso = function () {
		return $http.get(sessionStorage.getItem("RutaServicios") + '/api/PlanContable/Consultar?valida_permiso=false').then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}



});