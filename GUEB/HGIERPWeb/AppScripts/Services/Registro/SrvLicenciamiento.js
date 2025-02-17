var AppSrvLicenciamiento = angular.module('AppSrvLicenciamiento', ['dx'])
.config(function ($httpProvider) {
	$httpProvider.interceptors.push(Interceptor);
})
.service('SrvLicenciamiento', function ($http, $location, $q) {

	this.ValidacionLicencia = function (identificacion_empresa, eliminar_archivo) {
		return $http.get('/Api/Licenciamiento/ValidacionLicencia?identificacion_empresa=' + identificacion_empresa + '&eliminar_archivo=' + eliminar_archivo).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	};

	this.ELiminarJsonLicencias = function (identificacion_empresa, eliminar_archivo) {
		return $http.get('/Api/Licenciamiento/ELiminarJsonLicencias/').then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	};

	this.ValidacionLicenciaEcommerce = function (identificacion_empresa) {
		return $http.get('/Api/Licenciamiento/ValidacionLicenciaEcommerce?identificacion_empresa=' + identificacion_empresa).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	};

	this.RegistroClienteEcommerce = function (respuesta_licencia) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/Registro/RegistroClienteEcommerce/', data: respuesta_licencia, method: 'Post' }).then(function (response) {
			return response.data;
		}, function (response) {
			var result = (response.data == null) ? "No fue posible establecer conexión con el sitio " + sessionStorage.getItem("RutaServicios") + ".<br>Esto puede deberse a un problema con el servidor o con su conexión a Internet.<br>Por favor, intente nuevamente o verifique la conexión." : response.data;
			return $q.reject(result);
		});
	};

	this.RutaVersionEcommerce = function (version_bd, identificacion_empresa) {
		return $http({ url: '/api/Registro/RutaVersionEcommerce?version_bd=' + version_bd + '&identificacion_empresa=' + identificacion_empresa, method: 'Get' }).then(function (response) {
			return response.data;
		}, function (response) {
			var result = (response.data == null) ? "No fue posible la comunicación con el servidor, por favor intente nuevamente" : response.data;
			return $q.reject(result);
		});
	};

});