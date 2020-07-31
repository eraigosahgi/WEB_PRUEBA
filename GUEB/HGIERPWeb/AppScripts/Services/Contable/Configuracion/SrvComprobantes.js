var AppSrvComprobantes = angular.module('AppSrvComprobantes', ['dx'])
.config(function ($httpProvider) {
	$httpProvider.interceptors.push(myInterceptorToken);
})
.service('SrvComprobantes', function ($http, $location, $q) {


	//Consultar todo, valida permiso
	this.Obtener = function () {
		return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Comprobantes/Consultar').then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}


	//Consultar consecutivo
	this.ObtenerConsecutivo = function (codigo_comprobante) {
		return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Comprobantes/ConsultarConsecutivo?codigo_comprobante=' + codigo_comprobante).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	//Obtener Configuracion de la Comprobante
	this.ObtenerPorCodigo = function (codigo_comprobante) {
		return $http.get(sessionStorage.getItem("RutaServicios") + 'api/Comprobantes/ConsultarPorCodigo?codigo_comprobante=' + codigo_comprobante).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	//Consultar todo, no valida permiso
	this.ObtenerSinPermiso = function () {
		return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Comprobantes/Consultar?valida_permiso=false').then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	//Ontener Configuracion de la Comprobante
	this.ConsultarConfiguracion = function (codigo_comprobante) {
		return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Comprobantes/ConsultarConfiguracion?codigo_comprobante=' + codigo_comprobante).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	//Editar
	this.Editar = function (codigo_transaccion, comprobante) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/Comprobantes/Actualizar?codigo_transaccion=' + codigo_transaccion, data: comprobante, method: 'Put' }).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	//Insertar
	this.Guardar = function (codigo_transaccion, comprobante) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/Comprobantes/Insertar?codigo_transaccion=' + codigo_transaccion, data: comprobante, method: 'Post' }).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}
	//Eliminar 
	this.Eliminar = function (IdSeguridad) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/Comprobantes/Eliminar?IdSeguridad=' + IdSeguridad, method: 'DELETE' }).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}
	//Detalle Comprobantes
	////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
	//Consulta
	this.ObtenerParametrosContabilidadAdm = function (codigo_transaccion, tipo) {
		return $http.get(sessionStorage.getItem("RutaServicios") + '/api/ParametrosContabilidadAdm/Consultar?codigo_transaccion=' + codigo_transaccion + '&tipo=' + tipo).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}
	//Editar
	this.EditarParametrosContabilidadAdm = function (parametro_contable) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/ParametrosContabilidadAdm/Actualizar/', data: parametro_contable, method: 'Put' }).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}
	//Insertar
	this.GuardarParametrosContabilidadAdm = function (parametro_contable) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/ParametrosContabilidadAdm/Insertar/', data: parametro_contable, method: 'Post' }).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}
	//Eliminar 
	this.EliminarParametrosContabilidadAdm = function (IdSeguridad) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/ParametrosContabilidadAdm/Eliminar?IdSeguridad=' + IdSeguridad, method: 'DELETE' }).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}
});