var AppSrvLicenciamiento = angular.module('AppSrvLicenciamiento', ['dx'])
.config(function ($httpProvider) {
	$httpProvider.interceptors.push(Interceptor);
})
.service('SrvLicenciamiento', function ($http, $location, $q) {

	this.ValidacionLicencia = function (identificacion_empresa) {
		return $http.get('/Api/Licenciamiento/ValidacionLicencia?identificacion_empresa=' + identificacion_empresa).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	};

	this.ValidacionLicenciaEcommerce = function () {
		return $http.get('/Api/Licenciamiento/ValidacionLicenciaEcommerce').then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	};

});