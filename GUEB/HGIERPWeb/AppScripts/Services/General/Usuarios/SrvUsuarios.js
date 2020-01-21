var AppSrvUsuarios = angular.module('AppSrvUsuarios', ['dx'])
.config(function ($httpProvider) {
	$httpProvider.interceptors.push(myInterceptorToken);
})
.service('SrvUsuarios', function ($http, $location, $q) {

	this.CambioEmpresa = function (empresa_codigo, empresa_identificacion) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/Usuarios/CambioEmpresa?empresa_codigo=' + empresa_codigo + '&empresa_identificacion=' + empresa_identificacion, method: 'Post' }).then(function (response) {
			return response.data;
		}, function (response) {
			console.log(response);
			return $q.reject(response.data);
		});
	};

});