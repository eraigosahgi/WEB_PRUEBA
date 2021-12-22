app.config(function ($httpProvider) {
	$httpProvider.interceptors.push(myInterceptorToken);
})
app.service('SrvDocumentosNominaElectronica', function ($http, $location, $q) {

	//Obtener documentos pendientes por transaccion
	this.Obtener = function (codigo_transaccion) {
		return $http
			.get(sessionStorage.getItem("RutaServicios") + 'api/DocumentosNominaElectronica/ConsultarPendientes?codigo_transaccion=' + codigo_transaccion).then(function (response) {
				return response.data;
			},
				function (response) {
					ErrorGeneral(response.data);
					return $q.reject(response.data);
				});
	}

	this.ObtenerEnviados = function () {
		return $http
			.get(sessionStorage.getItem("RutaServicios") + 'api/DocumentosNominaElectronica/ConsultarEnviados').then(function (response) {
				return response.data;
			},
				function (response) {
					ErrorGeneral(response.data);
					return $q.reject(response.data);
				});
	}



	this.MensajedeInconsistencia = function () {
		return $http
			.get(sessionStorage.getItem("RutaServicios") + 'api/DocumentosNominaElectronica/MensajedeInconsistencia').then(function (response) {
				return response.data;
			},
				function (response) {
					ErrorGeneral(response.data);
					return $q.reject(response.data);
				});
	}

	//Enviar Documento a Plataforma FE
	this.Enviar_FE = function (list_doc_idSeguridad, tipo_doc, ambiente, IdsetDian) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + 'api/DocumentosNominaElectronica/Enviar_List_FE?tipo_doc=' + tipo_doc + '&ambiente=' + ambiente + '&IdsetDian=' + IdsetDian, data: list_doc_idSeguridad, method: 'Put' }).then(function (response) {
			//return $http.get(sessionStorage.getItem("RutaServicios") + 'api/DocumentosNominaElectronica/Enviar_List_FE?list_doc_idSeguridad=' + list_doc_idSeguridad + '&id_transaccion=' + codigo_transaccion,data: datos, method: 'Put' ).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}


	//Obtiene el objeto documento para luego enviar a la previsualización
	this.ObtenerDocumento = function (id_documento, id_transaccion) {
		return $http.get(sessionStorage.getItem("RutaServicios") + 'api/DocumentosNominaElectronica/ObtenerDocumento?id_documento=' + id_documento + '&id_transaccion=' + id_transaccion + "&token=" + sessionStorage.getItem("Token") + "&ruta_servicio=" + sessionStorage.getItem("RutaServicios")).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	//Obtener documentos enviados por fechas
	this.ObtenerPorFechas = function (codigo_transaccion, fecha_inicial, fecha_final) {
		return $http.get(sessionStorage.getItem("RutaServicios") + 'api/DocumentosNominaElectronica/ConsultarPorFechas?codigo_transaccion=' + codigo_transaccion + '&fecha_ini=' + fecha_inicial + '&fecha_fin=' + fecha_final).then(function (response) {
			return response.data;
		},
				function (response) {
					ErrorGeneral(response.data);
					return $q.reject(response.data);
				});
	}

	//Actualizar Estado Documento FE
	this.ActualizarEstados = function (list_doc_idSeguridad, codigo_transaccion) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + 'api/DocumentosNominaElectronica/ActualizarEstados?id_transaccion=' + codigo_transaccion, data: list_doc_idSeguridad, method: 'Put' }).then(function (response) {
			//return $http.get(sessionStorage.getItem("RutaServicios") + 'api/DocumentosNominaElectronica/Enviar_List_FE?list_doc_idSeguridad=' + list_doc_idSeguridad + '&id_transaccion=' + codigo_transaccion,data: datos, method: 'Put' ).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	//Enviar Documento a Plataforma FE
	this.ActualizaAjuste = function (list_doc_idSeguridad) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + 'api/DocumentosNominaElectronica/ActualizarAjuste', data: list_doc_idSeguridad, method: 'Put' }).then(function (response) {
			//return $http.get(sessionStorage.getItem("RutaServicios") + 'api/DocumentosNominaElectronica/Enviar_List_FE?list_doc_idSeguridad=' + list_doc_idSeguridad + '&id_transaccion=' + codigo_transaccion,data: datos, method: 'Put' ).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}


});
