app.config(function ($httpProvider) {
	$httpProvider.interceptors.push(myInterceptorToken);
})
app.service('SrvImpresionEtiquetas', function ($http, $location, $q) {

	this.ConsultarxProducto = function (objetoProductosEtiq) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/ImpresionEtiquetas/ConsultarProducto', data: objetoProductosEtiq, method: 'Post' }).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	this.ConsultaxLineaGrupo = function (datos) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + 'api/ImpresionEtiquetas/ConsultaxLineaGrupo', data: datos, method: 'Post' }).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	this.ObtenerDatosDetalle = function (codigo_transaccion, codigo_documento) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/ImpresionEtiquetas/ConsultarDetalleDocumento?codigo_transaccion=' + codigo_transaccion + "&codigo_documento=" + codigo_documento, method: 'Get' }).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}
});