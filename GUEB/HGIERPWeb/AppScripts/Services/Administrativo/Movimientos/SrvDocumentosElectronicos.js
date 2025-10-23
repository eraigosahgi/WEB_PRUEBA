var AppSrvDocumentosElectronicos = angular.module('AppSrvDocumentosElectronicos', ['dx']).config(function ($httpProvider) {
	$httpProvider.interceptors.push(myInterceptorToken);
}).service('SrvDocumentosElectronicos', function ($http, $location, $q) {

	//Obtener documentos pendientes por transaccion
	this.ObtenerPorTransaccion = function (codigo_transaccion) {
		return $http
			.get(sessionStorage.getItem("RutaServicios") + 'api/DocumentosElectronicos/ConsultarPendientes?codigo_transaccion=' + codigo_transaccion).then(function (response) {
				return response.data;
			},
				function (response) {
					ErrorGeneral(response.data);
					return $q.reject(response.data);
				});
	}


	//Enviar Documento a Plataforma FE
	this.Enviar_FE = function (list_doc_idSeguridad, codigo_transaccion) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + 'api/DocumentosElectronicos/Enviar_List_FE?id_transaccion=' + codigo_transaccion, data: list_doc_idSeguridad, method: 'Put' }).then(function (response) {
			//return $http.get(sessionStorage.getItem("RutaServicios") + 'api/DocumentosElectronicos/Enviar_List_FE?list_doc_idSeguridad=' + list_doc_idSeguridad + '&id_transaccion=' + codigo_transaccion,data: datos, method: 'Put' ).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	this.Enviar_List_FE_Pos = function (list_doc_idSeguridad, codigo_transaccion) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + 'api/DocumentosElectronicos/Enviar_List_FE_Pos?id_transaccion=' + codigo_transaccion, data: list_doc_idSeguridad, method: 'Put' }).then(function (response) {
			//return $http.get(sessionStorage.getItem("RutaServicios") + 'api/DocumentosElectronicos/Enviar_List_FE?list_doc_idSeguridad=' + list_doc_idSeguridad + '&id_transaccion=' + codigo_transaccion,data: datos, method: 'Put' ).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	this.Enviar_List_FE_Doc = function (list_doc_idSeguridad, codigo_transaccion) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + 'api/DocumentosElectronicos/Enviar_List_FE_Doc?id_transaccion=' + codigo_transaccion, data: list_doc_idSeguridad, method: 'Put' }).then(function (response) {
			//return $http.get(sessionStorage.getItem("RutaServicios") + 'api/DocumentosElectronicos/Enviar_List_FE?list_doc_idSeguridad=' + list_doc_idSeguridad + '&id_transaccion=' + codigo_transaccion,data: datos, method: 'Put' ).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});

	}


	//Obtiene el objeto documento para luego enviar a la previsualización
	this.ObtenerDocumento = function (id_documento, id_transaccion) {
		return $http.get(sessionStorage.getItem("RutaServicios") + 'api/DocumentosElectronicos/ObtenerDocumento?id_documento=' + id_documento + '&id_transaccion=' + id_transaccion + "&token=" + sessionStorage.getItem("Token") + "&ruta_servicio=" + sessionStorage.getItem("RutaServicios")).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	//Obtener documentos enviados por fechas
	this.ObtenerPorFechas = function (codigo_transaccion, fecha_inicial, fecha_final) {
		return $http.get(sessionStorage.getItem("RutaServicios") + 'api/DocumentosElectronicos/ConsultarPorFechas?codigo_transaccion=' + codigo_transaccion + '&fecha_ini=' + fecha_inicial + '&fecha_fin=' + fecha_final).then(function (response) {
			return response.data;
		},
				function (response) {
					ErrorGeneral(response.data);
					return $q.reject(response.data);
				});
	}

	//Actualizar Estado Documento FE
	this.ActualizarEstados = function (list_doc_idSeguridad, codigo_transaccion) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + 'api/DocumentosElectronicos/ActualizarEstados?id_transaccion=' + codigo_transaccion, data: list_doc_idSeguridad, method: 'Put' }).then(function (response) {
			//return $http.get(sessionStorage.getItem("RutaServicios") + 'api/DocumentosElectronicos/Enviar_List_FE?list_doc_idSeguridad=' + list_doc_idSeguridad + '&id_transaccion=' + codigo_transaccion,data: datos, method: 'Put' ).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	//Documentos de Adquiriente
	this.Adquiriente = function (tipo_documento, fecha_inicio, fecha_fin, estado, url_fe) {
		return $http.get(sessionStorage.getItem("RutaServicios") + 'api/DocumentosElectronicos/Adquiriente?tipo_documento=' + tipo_documento + '&fecha_inicio=' + fecha_inicio + '&fecha_fin=' + fecha_fin + '&estado=' + estado + '&url_fe=' + url_fe).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	this.ConsultaDocAdquiriente = function (tipo_documento, fecha_inicio, fecha_fin, estado) {
		return $http.get(sessionStorage.getItem("RutaServicios") + 'api/DocumentosElectronicos/ConsultaDocAdquiriente?tipo_documento=' + tipo_documento + '&fecha_inicio=' + fecha_inicio + '&fecha_fin=' + fecha_fin + '&estado=' + estado).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	this.ConsultaGestionDocAdquiriente = function (tipo_documento, fecha_inicio, fecha_fin, estado) {
	    return $http.get(sessionStorage.getItem("RutaServicios") + 'api/DocumentosElectronicos/ConsultaGestionDocAdquiriente?tipo_documento=' + tipo_documento + '&fecha_inicio=' + fecha_inicio + '&fecha_fin=' + fecha_fin + '&estado=' + estado).then(function (response) {
	        return response.data;
	    }, function (response) {
	        ErrorGeneral(response.data);
	        return $q.reject(response.data);
	    });
	}

	this.MarcarDocsProcesadosAdquiriente = function (datos, tipo_documento, fecha_inicio, fecha_fin) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + 'api/DocumentosElectronicos/MarcarDocsProcesadosAdquiriente?tipo_documento=' + tipo_documento + '&fecha_inicio=' + fecha_inicio + '&fecha_fin=' + fecha_fin, data: datos, method: 'Put' }).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	this.ProcesarDocumentosAdquiriente = function (datos, codigo_transaccion) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + 'api/DocumentosElectronicos/ProcesarDocumentosAdquiriente?codigo_transaccion=' + codigo_transaccion, data: datos, method: 'Post' }).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	this.EliminarConsultadosAdquiriente = function (datos, tipo_documento, fecha_inicio, fecha_fin, estado) {
	    return $http({ url: sessionStorage.getItem("RutaServicios") + 'api/DocumentosElectronicos/EliminarConsultadosAdquiriente?tipo_documento=' + tipo_documento + '&fecha_inicio=' + fecha_inicio + '&fecha_fin=' + fecha_fin + '&estado=' + estado, data: datos, method: 'Post' }).then(function (response) {
	        return response.data;
	    }, function (response) {
	        ErrorGeneral(response.data);
	        return $q.reject(response.data);
	    });
	}


});
