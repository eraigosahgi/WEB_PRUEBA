app.config(function ($httpProvider) {
	$httpProvider.interceptors.push(myInterceptorToken);
})
app.service('SrvDocumentosCausaciones', function ($http, $location, $q) {

	//Obtener todos los Documentos
	this.Obtener = function () {
		return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Documentos/ConsultarCausaciones').then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	//ConsultarQrySaldoPedidos
	this.ConsultarQrySaldoPedidos = function (bodega, tercero, transaccion) {
		return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Documentos/ConsultarQrySaldoPedidos?bodega=' + bodega + '&tercero=' + tercero + '&transaccion=' + transaccion).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	//Obtener todos los Documentos
	this.ObtenerGeneral = function (codigo_transaccion, fecha_inicial, fecha_final, numero_documento, tercero) {
		return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Documentos/ConsultaCausacionesGeneral?codigo_transaccion=' + codigo_transaccion + '&fecha_inicial=' + fecha_inicial + '&fecha_final=' + fecha_final + '&numero_documento=' + numero_documento + '&tercero=' + tercero).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}


	//Obtener documento
	this.ObtenerPorDocumento = function (codigo_transaccion, codigo_documento) {
		return $http.get(sessionStorage.getItem("RutaServicios") + '/api/DocumentosCausacion/ConsultarPorDocumentoCausacion?codigo_transaccion=' + codigo_transaccion + '&codigo_documento=' + codigo_documento).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	//Obtener documento
	this.ObtenerPorIdSeguridad = function (id_seguridad) {
		return $http.get(sessionStorage.getItem("RutaServicios") + '/api/DocumentosCausacion/ConsultarPorDocumentoCausacion?id_seguridad=' + id_seguridad).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}


	//Ontener todos los Documentos sin permisos
	this.ObtenerSinPermiso = function () {
		return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Documentos/Consultar?valida_permiso=false').then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	//Guardar Documento
	this.Guardar = function (datos) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/DocumentosCausacion/InsertarCausacion/', data: datos, method: 'Post' }).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	//Guardar Documento
	this.GuardarDesdeDetalleCausaciones = function (datos) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/Documentos/InsertarDesdeDetalleCausaciones/', data: datos, method: 'Post' }).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}



	//Editar  Documento
	this.Editar = function (datos) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/DocumentosCausacion/ActualizarCausacion/', data: datos, method: 'Put' }).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	//Eliminar Documento
	this.Eliminar = function (IdSeguridadDoc) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/Documentos/Eliminar?doc_idSeguridad=' + IdSeguridadDoc, method: 'DELETE' }).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	//Enviar Documento a Plataforma FE
	//Se hace desde el serviciode documentos electronicos
	/*
	this.Enviar_FE = function (id_seguridad, codigo_transaccion) {
		return $http.get(sessionStorage.getItem("RutaServicios") + 'api/Documentos/Enviar_FE?doc_idSeguridad=' + id_seguridad + '&id_transaccion=' + codigo_transaccion).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}*/

	//**********************************************************************************************************************************************************
	//Guardar Detalle del Documento
	this.GuardarDetalle = function (datos) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/DocumentosDetalleGastos/Insertar/', data: datos, method: 'Post' }).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	//Editar  Documento
	this.EditarDetalle = function (datos) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/DocumentosDetalleGastos/Actualizar/', data: datos, method: 'Put' }).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	//Eliminar Detalle del Documento
	this.EliminarDetalle = function (IdSeguridad) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/DocumentosDetalleGastos/Eliminar?IdSeguridad=' + IdSeguridad, method: 'DELETE' }).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}


	

	

	//Guardar Detalle del Causaciones del Documento
	this.GuardarCausaciones = function (datos) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/DocumentosCausaciones/Insertar/', data: datos, method: 'Post' }).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	//Editar Documento de Causaciones
	this.EditarCausaciones = function (datos) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/DocumentosCausaciones/Actualizar/', data: datos, method: 'Put' }).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	//Eliminar Detalle del Documento
	this.EliminarCausacionesPos = function (IdSeguridad) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/DocumentosCausaciones/EliminarCausacionesPos?IdSeguridad=' + IdSeguridad, method: 'DELETE' }).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	//Eliminar Detalle del Documento
	this.AjusteDocumento = function (id_seguridad) {
		return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Documentos/AjusteDocumento?doc_idSeguridad=' + id_seguridad).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}



});