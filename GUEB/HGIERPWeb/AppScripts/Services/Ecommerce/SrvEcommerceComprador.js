app.config(function ($httpProvider) {
	$httpProvider.interceptors.push(myInterceptorToken);
})
app.service('SrvEcommerceComprador', function ($http, $location, $q) {

	this.ObtenerTodos = function () {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/EcommerceComprador/Obtener', method: 'Get' }).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	this.Obtener = function (id_comprador) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/EcommerceComprador/Obtener?id_comprador=' + id_comprador, method: 'Get' }).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	this.Insertar = function (datos) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/EcommerceComprador/Insertar', data: datos, method: 'Post' }).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	this.Actualizar = function (datos) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/EcommerceComprador/Actualizar', data: datos, method: 'Put' }).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	this.ValidarExistencia = function (correo_comprador) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/EcommerceComprador/ValidarExistencia?correo_comprador=' + correo_comprador + '&envia_mail=true', method: 'Put' }).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	this.EnviarCodigoVerificacion = function (correo_comprador, valida_cuenta) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/EcommerceComprador/EnviarCodigoVerificacion?correo_comprador=' + correo_comprador + '&valida_cuenta=' + valida_cuenta, method: 'Put' }).then(function (response) {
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

	this.EnvioFormularioPRQ = function (datos, correo_receptor) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/EcommerceComprador/EnvioFormularioPRQ?correo_receptor=' + correo_receptor, data: datos, method: 'Put' }).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

});