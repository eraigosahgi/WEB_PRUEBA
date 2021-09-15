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



});