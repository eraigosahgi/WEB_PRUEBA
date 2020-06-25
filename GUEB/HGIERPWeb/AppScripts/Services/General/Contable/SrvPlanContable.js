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

	//Obtiene solo las cuentas de detalle
	this.ObtenerCuentasDetalle = function () {
		return $http.get(sessionStorage.getItem("RutaServicios") + '/api/PlanContable/Consultar?cuenta_movimiento=true').then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	//Obtener el Plan Contable EQ
	this.ObtenerEquivalente = function () {
		return $http.get(sessionStorage.getItem("RutaServicios") + '/api/PlanContable/ConsultarCuentaEquivalente?cuenta_movimiento=true').then(function (response) {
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