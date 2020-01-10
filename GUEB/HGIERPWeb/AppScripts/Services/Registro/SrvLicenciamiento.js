var AppSrvUnidades = angular.module('AppSrvLicenciamiento', ['dx'])
.config(function ($httpProvider) {
	$httpProvider.interceptors.push(Interceptor);
})
.service('SrvLicenciamiento', function ($http, $location, $q) {

	//Valida la información de la licencia
	this.ValidacionLicencia = function (objeto_peticion, datos_licencia) {
		return $http({
			url: '/Api/Licenciamiento/ValidacionLicencia/', data: { objeto_peticion: objeto_peticion, datos_licencia: datos_licencia }, method: 'Post'
		}).then(function (response) {
			return response.data;
		}, function (response) {
			return $q.reject(response.data);
		});
	}


});