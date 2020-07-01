app.config(function ($httpProvider) {
	$httpProvider.interceptors.push(myInterceptorToken);
})
app.service('SrvConDocumentos', function ($http, $location, $q) {

	/*
		//Obtener todos los Documentos
		this.Obtener = function () {
			return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Documentos/Consultar').then(function (response) {
				return response.data;
			}, function (response) {
				ErrorGeneral(response.data);
				return $q.reject(response.data);
			});
		}
	*/
	//Obtener todos los Documentos
	this.ObtenerGeneral = function (codigo_transaccion, fecha_inicial, fecha_final, numero_documento, tercero) {
		return $http.get(sessionStorage.getItem("RutaServicios") + '/api/ConDocumentos/ConsultaGeneral?codigo_comprobante=' + codigo_transaccion + '&fecha_inicial=' + fecha_inicial + '&fecha_final=' + fecha_final + '&numero_documento=' + numero_documento).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	this.Obtener = function (codigo_comprobante) {
		return $http.get(sessionStorage.getItem("RutaServicios") + '/api/ConDocumentos/Consultar?codigo_comprobante=' + codigo_comprobante).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	this.ObtenerPorDocumento = function (id_seguridad) {
		return $http.get(sessionStorage.getItem("RutaServicios") + '/api/ConDocumentos/ConsultarPorDocumento?id_seguridad=' + id_seguridad).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}


	this.ObtenerPorDocumento = function (codigo_comprobante, codigo_documento) {
		return $http.get(sessionStorage.getItem("RutaServicios") + '/api/ConDocumentos/ConsultarPorDocumento?codigo_comprobante=' + codigo_comprobante + '&codigo_documento=' + codigo_documento).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	//Guardar ConDocumentos
	this.Guardar = function (datos) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/ConDocumentos/Insertar/', data: datos, method: 'Post' }).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}



	//Duplicar Comprobante
	this.DuplicarComprobante = function (comprobante, documento_actual,comprobante_referencia, documento_referencia) {
		return $http.get(sessionStorage.getItem("RutaServicios") + '/api/ConDocumentos/DuplicarComprobante?comprobante=' + comprobante + '&documento_actual=' + documento_actual + '&comprobante_referencia=' + comprobante_referencia + '&documento_referencia=' + documento_referencia).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	//Editar  ConDocumentos
	this.Editar = function (datos) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/ConDocumentos/Actualizar/', data: datos, method: 'Put' }).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	//Eliminar ConDocumentos
	this.Eliminar = function (IdSeguridadDoc) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/ConDocumentos/Eliminar?doc_idSeguridad=' + IdSeguridadDoc, method: 'DELETE' }).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	//**********************************************************************************************************************************************************
	//Guardar Detalle del Documento
	this.GuardarDetalle = function (datos) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/ConDocumentosDetalle/Insertar/', data: datos, method: 'Post' }).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	//Editar  Documento
	this.EditarDetalle = function (datos) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/ConDocumentosDetalle/Actualizar/', data: datos, method: 'Put' }).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	//Eliminar Detalle del Documento
	this.EliminarDetalle = function (IdSeguridad) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/ConDocumentosDetalle/Eliminar?IdSeguridad=' + IdSeguridad, method: 'DELETE' }).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}


});