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

	//Obtener el Plan Contable
	this.ObtenerComboTabla = function () {
		return $http.get(sessionStorage.getItem("RutaServicios") + '/api/PlanContable/Consultar?cuenta_movimiento=true&valida_permiso=false').then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}


	//Obetener Plan contable por codigo
	this.ObtenerPorCodigo = function (codigo) {
		return $http.get(sessionStorage.getItem("RutaServicios") + '/api/PlanContable/ConsultarPorCodigo?ModoActual=true&codigo=' + codigo).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

    //Obetener Plan contable por codigo
	this.ObtenerPorCodigoMovimiento= function (ModoActual, codigo) {
		return $http.get(sessionStorage.getItem("RutaServicios") + '/api/PlanContable/ConsultarPorCodigoMovimiento?ModoActual='+ ModoActual+ '&codigo=' + codigo + '&cuenta_movimiento=true').then(function (response) {
			return response.data;
		}, function (response) {
			return $q.reject(response.data);
		});
	}

	//Obetener Plan contable por codigo
	this.ObtenerPorCodigoCausacion = function (codigo, ModoActual) {
		return $http.get(sessionStorage.getItem("RutaServicios") + '/api/PlanContable/ConsultarPorCodigoCausacion?ModoActual=' + ModoActual + '&codigo=' + codigo).then(function (response) {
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

	//Obtener el Plan Contable EQ
	this.ObtenerEquivalenteComboTabla = function () {
		return $http.get(sessionStorage.getItem("RutaServicios") + '/api/PlanContable/ConsultarCuentaEquivalente?cuenta_movimiento=false&valida_permiso=false').then(function (response) {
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

	//Guardar Cuenta
	this.Guardar = function (datos) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/PlanContable/Insertar/', data: datos, method: 'Post' }).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	//Editar Cuenta
	this.Editar = function (datos) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/PlanContable/Actualizar/', data: datos, method: 'Put' }).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	//Eliminar Documento
	this.Eliminar = function (datos, modo_contable) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/PlanContable/Eliminar?IdCuenta=' + datos + '&modo_contable=' + modo_contable, method: 'DELETE' }).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}



});