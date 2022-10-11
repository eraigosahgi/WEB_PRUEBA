app.config(function ($httpProvider) {
	$httpProvider.interceptors.push(myInterceptorToken);
})
app.service('SrvEnvios', function ($http, $location, $q) {

	this.ActualizarEntregas = function (id_asociado, tipo_dependencia) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/Envios/ActualizarEntregas?id_asociado=' + id_asociado + '&tipo_dependencia=' + tipo_dependencia, method: 'Put' }).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	this.CrearCuenta = function (datos_peticion) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/Envios/CrearCuenta', data: datos_peticion, method: 'Post' }).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	this.CuentaEnvios = function () {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/Envios/CuentaEnvios', method: 'Get' }).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	this.ActualizarClaveEnvios = function (clave) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/Envios/ActualizarClaveEnvios?clave=' + clave, method: 'Put' }).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	this.CotizarEnvio = function (carro_de_compras, id_asociado, tipo_dependencia, ciudad_destino) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/Envios/CotizarEnvio?id_asociado=' + id_asociado + '&tipo_dependencia=' + tipo_dependencia + '&ciudad_destino=' + ciudad_destino, data: carro_de_compras, method: 'Post' }).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	this.CotizadorPaquetes = function (datos_cotizacion) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/Envios/CotizadorPaquetes', data: datos_cotizacion, method: 'Post' }).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	this.ProgramarEnvio = function (lista_entregas, tipo_dependencia) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/Envios/ProgramarEnvio?tipo_dependencia=' + tipo_dependencia, data: lista_entregas, method: 'Put' }).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	this.CancelarEnvio = function (id_entrega, tipo_dependencia, id_usuario) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/Envios/CancelarEnvio?id_entrega=' + id_entrega + '&tipo_dependencia=' + tipo_dependencia + '&id_usuario=' + id_usuario, method: 'Put' }).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	this.ReprogramarEnvio = function (id_entrega, tipo_dependencia, id_usuario) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/Envios/ReprogramarEnvio?id_entrega=' + id_entrega + '&tipo_dependencia=' + tipo_dependencia + '&id_usuario=' + id_usuario, method: 'Put' }).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	this.ProgramarRecogerTienda = function (id_asociado, tipo_dependencia, id_usuario) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/Envios/ProgramarRecogerTienda?id_asociado=' + id_asociado + '&tipo_dependencia=' + tipo_dependencia + '&id_usuario=' + id_usuario, method: 'Put' }).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	this.ValidarProgramacionEnvio = function (id_entrega, tipo_dependencia, id_usuario) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/Envios/ValidarProgramacionEnvio?id_entrega=' + id_entrega + '&tipo_dependencia=' + tipo_dependencia + '&id_usuario=' + id_usuario, method: 'Put' }).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

});