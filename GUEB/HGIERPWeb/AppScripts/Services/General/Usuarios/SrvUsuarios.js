var AppSrvUsuarios = angular.module('AppSrvUsuarios', ['dx'])
.config(function ($httpProvider) {
	$httpProvider.interceptors.push(myInterceptorToken);
})
.service('SrvUsuarios', function ($http, $location, $q) {

	this.CambioEmpresa = function (anyo, periodo, empresa_codigo, modo, valor_letras, empresa_identificacion) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/Usuarios/CambioEmpresa?anyo=' + anyo + '&periodo=' + periodo + '&empresa_codigo=' + empresa_codigo + '&modo=' + modo + '&valor_letras=' + valor_letras + '&empresa_identificacion=' + empresa_identificacion, method: 'Post' }).then(function (response) {
			return response.data;
		}, function (response) {
			console.log(response);
			return $q.reject(response.data);
		});
	};

});