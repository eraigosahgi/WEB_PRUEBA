app.config(function ($httpProvider) {
	$httpProvider.interceptors.push(myInterceptorToken);
})
app.service('SrvEnvios', function ($http, $location, $q) {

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

});