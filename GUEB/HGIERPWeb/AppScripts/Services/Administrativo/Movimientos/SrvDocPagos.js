app.config(function ($httpProvider) {
	$httpProvider.interceptors.push(myInterceptorToken);
})
app.service('SrvDocPagos', function ($http, $location, $q) {


	//Obtener todos los Documentos de Pago
	this.ObtenerGeneral = function (codigo_transaccion, fecha_inicial, fecha_final, numero_documento, tercero) {
		return $http.get(sessionStorage.getItem("RutaServicios") + '/api/DocPagos/ConsultaGeneral?codigo_transaccion=' + codigo_transaccion + '&fecha_inicial=' + fecha_inicial + '&fecha_final=' + fecha_final + '&numero_documento=' + numero_documento + '&tercero=' + tercero).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	//Obtener Pago
	this.ObtenerPorDocumento = function (codigo_transaccion, codigo_documento) {
		return $http.get(sessionStorage.getItem("RutaServicios") + '/api/DocPagos/ConsultarPorDocumento?codigo_transaccion=' + codigo_transaccion + '&codigo_documento=' + codigo_documento).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	this.ObtenerCarteraTercero = function (codigo_transaccion, codigo_documento, codigo_tercero, valida_permiso) {
		return $http.get(sessionStorage.getItem("RutaServicios") + '/api/DocPagos/ConsultarCarteraTercero?codigo_transaccion=' + codigo_transaccion + '&codigo_documento=' + codigo_documento + '&codigo_tercero=' + codigo_tercero + '&valida_permiso=' + valida_permiso).then(function (response) {
	        return response.data;
	    }, function (response) {
	        ErrorGeneral(response.data);
	        return $q.reject(response.data);
	    });
	}

	//Obtener Consecutivo
	this.ConsultarPagoConsecutivo = function (codigo_transaccion) {
		return $http.get(sessionStorage.getItem("RutaServicios") + '/api/DocPagos/ConsultarPagoConsecutivo?codigo_transaccion=' + codigo_transaccion).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	//Guardar Documento
	this.Guardar = function (datos) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/DocPagos/Insertar/', data: datos, method: 'Post' }).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}		

	//Editar  Documento
	this.Editar = function (datos) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/DocPagos/Actualizar/', data: datos, method: 'Put' }).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	this.Eliminar = function (IdSeguridad) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/DocPagos/Eliminar?doc_idSeguridad=' + IdSeguridad, method: 'DELETE' }).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	///Detalle Documentos Pagos///////////////////////////////

	//Guardar Detalle del Pago
	this.GuardarDetalle = function (datos) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/DetallePago/Insertar/', data: datos, method: 'Post' }).then(function (response) {
			return response.data;
		}, function (response) {
			
			return $q.reject(response.data);
		});
	}

	//Guardar Lista de Detalles de Pago
	this.GuardarLista = function (datos) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/DetallePago/InsertarLista/', data: datos, method: 'Post' }).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	//Editar  Pago
	this.EditarDetalle = function (datos) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/DetallePago/Actualizar/', data: datos, method: 'Put' }).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	//Eliminar Detalle del Documento
	this.EliminarDetalle = function (IdSeguridad) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/DetallePago/Eliminar?codigo=' + IdSeguridad, method: 'DELETE' }).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	///Banco Documentos Pagos///////////////////////////////

	//Guardar Detalle del Pago
	this.GuardarBanco = function (datos, caja) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/MovimientoBancario/Insertar?caja=' + caja, data: datos, method: 'Post' }).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	//Editar  Banco
	this.EditarBanco = function (datos, caja) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/MovimientoBancario/Actualizar?caja=' + caja, data: datos, method: 'Put' }).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	//Eliminar Detalle del Documento
	this.EliminarBanco = function (IdSeguridad) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/MovimientoBancario/Eliminar?codigo=' + IdSeguridad, method: 'DELETE' }).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}


	/// Recaudos Punto de Venta ///
	//Pago Completo
	this.InsertarPagoCompleto = function (datos) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/DocPagos/InsertarPagoCompleto/', data: datos, method: 'Post' }).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

});