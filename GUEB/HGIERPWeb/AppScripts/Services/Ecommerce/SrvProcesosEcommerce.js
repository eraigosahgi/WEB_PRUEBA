app.config(function ($httpProvider) {
	$httpProvider.interceptors.push(Interceptor2);
})
app.service('SrvProcesosEcommerce', function ($http, $location, $q) {

	this.GenerarClave = function (objeto) {
		return $http({ url: '/Api/ProcesosEcommerce/GenerarClave/', data: objeto, method: 'Post' }).then(function (response) {
			return response.data;
		}, function (response) {
			var result = (response.data == null) ? "No fue posible la comunicación con el servidor, por favor intente nuevamente" : response.data;
			return $q.reject(result);
		});
	};

	this.ValidarItems = function (objeto) {
		return $http({ url: '/Api/ProcesosEcommerce/ValidarItems/', data: objeto, method: 'Post' }).then(function (response) {
			return response.data;
		}, function (response) {
			var result = (response.data == null) ? "No fue posible la comunicación con el servidor, por favor intente nuevamente" : response.data;
			return $q.reject(result);
		});
	};

});