app.config(function ($httpProvider) {
	$httpProvider.interceptors.push(myInterceptorToken);
})
app.service('SrvEcommerceComprador', function ($http, $location, $q) {


	this.Insertar = function (datos) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/EcommerceComprador/Insertar', data: datos, method: 'Post' }).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	this.ValidarExistencia = function (correo_comprador) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/EcommerceComprador/ValidarExistencia?correo_comprador=' + correo_comprador, method: 'Put' }).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	this.EnviarCodigoVerificacion = function (correo_comprador) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/EcommerceComprador/ValidarExistencia?correo_comprador=' + correo_comprador, method: 'Put' }).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	this.ValidarCorreo = function (datos) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/EcommerceComprador/ValidarCorreo', data: datos, method: 'Put' }).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	this.Autenticar = function (datos) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/EcommerceComprador/Autenticar', data: datos, method: 'Put' }).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	this.CambiarClave = function (datos) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/EcommerceComprador/CambiarClave', data: datos, method: 'Put' }).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

});