var AppSrvUsuarios = angular.module('AppSrvUsuarios', ['dx'])
.config(function ($httpProvider) {
	$httpProvider.interceptors.push(myInterceptorToken);
})
.service('SrvUsuarios', function ($http, $location, $q) {

	this.CambioEmpresa = function (anyo, periodo, empresa_codigo, modo, valor_letras) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/Usuarios/CambioEmpresa?anyo=' + anyo + '&periodo=' + periodo + '&empresa_codigo=' + empresa_codigo + '&modo=' + modo + '&valor_letras=' + valor_letras, method: 'Put' }).then(function (response) {
			return response.data;
		}, function (response) {
			console.log(response);
			return $q.reject(response.data);
		});
	};

});