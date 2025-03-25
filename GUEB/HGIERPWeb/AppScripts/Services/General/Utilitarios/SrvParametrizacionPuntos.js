app.config(function ($httpProvider) {
	$httpProvider.interceptors.push(myInterceptorToken);
})
app.service('SrvParametrizacionPuntos', function ($http, $location, $q) {

	// Por Forma de Pago

	this.ObtenerPrmFormaPago = function (tipo_registro) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/PrmPuntosFormaPago/Consultar?tipo_registro=' + tipo_registro, method: 'Get' }).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	this.InsertarPrmFormaPago = function (objetoPrmPuntos) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + 'api/PrmPuntosPorProducto/Insertar', data: objetoPrmPuntos, method: 'Post' }).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	this.ActualizarPrmFormaPago = function (objetoPrmPuntos) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/PrmPuntosFormaPago/Actualizar', data: objetoPrmPuntos, method: 'Put' }).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	this.EliminarPrmFormaPago = function (IdSeguridad) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/Parametrizacion/Eliminacion_Individual?IdSeguridad=' + IdSeguridad, method: 'DELETE' }).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	// Por Producto

	this.ObtenerPrmProducto = function (codigo_linea, codigo_grupo) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/PrmPuntosPorProducto/Consultar?codigo_linea=' + codigo_linea + "&codigo_grupo=" + codigo_grupo, method: 'Get' }).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	this.InsertarPrmProducto = function (objetoPrmPuntos) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/PrmPuntosPorProducto/Insertar', data: objetoPrmPuntos, method: 'Post' }).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	this.ActualizarPrmProducto = function (objetoPrmPuntos) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/PrmPuntosPorProducto/Actualizar', data: objetoPrmPuntos, method: 'Put' }).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	this.EliminarPrmProducto = function (IdSeguridad) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/PrmPuntosPorProducto/Eliminacion_Individual?IdSeguridad=' + IdSeguridad, method: 'DELETE' }).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

});