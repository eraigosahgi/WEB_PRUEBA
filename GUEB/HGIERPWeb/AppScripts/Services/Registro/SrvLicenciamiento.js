var AppSrvUnidades = angular.module('AppSrvLicenciamiento', ['dx'])
.config(function ($httpProvider) {
	$httpProvider.interceptors.push(Interceptor);
})
.service('SrvLicenciamiento', function ($http, $location, $q) {

	this.ValidacionLicencia = function (identificacion_empresa) {
		return $http.get('/Api/Licenciamiento/ValidacionLicencia?identificacion_empresa=' + identificacion_empresa).then(function (response) {
			return response.data;
		}, function (response) {
			DevExpress.ui.notify(response.data, 'error', 3000);
			return $q.reject(response.data);
		});
	};

});