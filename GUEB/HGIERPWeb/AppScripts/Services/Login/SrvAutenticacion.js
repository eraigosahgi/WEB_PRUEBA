//DevExpress.localization.locale(navigator.language);

var AppSrvAutenticacion = angular.module('AppSrvAutenticacion', ['dx'])
.config(function ($httpProvider) {
	$httpProvider.interceptors.push(Interceptor);
})
.service('SrvAutenticacion', function ($http, $location, $q) {

	//Autentica el usuario y genera token
	this.Authentication = function (empresa_identificacion, usuario_codigo, usuario_clave, respuesta_licencia) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/Api/Authentication?empresa_identificacion=' + empresa_identificacion + '&usuario_codigo=' + usuario_codigo + '&usuario_clave=' + usuario_clave, data: respuesta_licencia, method: 'Post' }).then(function (response) {
			return response.data;
		}, function (response) {
			var result = (response.data == null) ? "No fue posible la comunicación con el servidor, por favor intente nuevamente" : response.data;
			return $q.reject(result);
		});
	};

	this.AuthenticationEcommerce = function (identificacion_empresa) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/Api/AuthenticationEcommerce?identificacion_empresa=' + identificacion_empresa, method: 'Post' }).then(function (response) {
			return response.data;
		}, function (response) {
			var result = (response.data == null) ? "No fue posible la comunicación con el servidor, por favor intente nuevamente" : response.data;
			return $q.reject(result);
		});
	};

});