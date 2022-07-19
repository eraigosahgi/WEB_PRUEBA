app.config(function ($httpProvider) {
	$httpProvider.interceptors.push(myInterceptorToken);
})
app.service('SrvEnvios', function ($http, $location, $q) {

	this.CotizarEnvio = function (carro_de_compras, id_compra) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/Envios/CotizarEnvio?id_compra=' + id_compra, data: carro_de_compras, method: 'Post' }).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

});