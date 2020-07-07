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
	






});