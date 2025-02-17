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
			var result = (response.data == null) ? "No fue posible establecer conexión con el sitio " + sessionStorage.getItem("RutaServicios") + ".<br>Esto puede deberse a un problema con el servidor o con su conexión a Internet.<br>Por favor, intente nuevamente o verifique la conexión." : response.data;
			return $q.reject(result);
		});
	};

	this.AuthenticationEcommerce = function (respuesta_licencia) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/Api/AuthenticationEcommerce', data: respuesta_licencia, method: 'Post' }).then(function (response) {
			return response.data;
		}, function (response) {
			var result = (response.data == null) ? "No fue posible establecer conexión con el sitio " + sessionStorage.getItem("RutaServicios") + ".<br>Esto puede deberse a un problema con el servidor o con su conexión a Internet.<br>Por favor, intente nuevamente o verifique la conexión." : response.data;
			return $q.reject(result);
		});
	};

});