app.config(function ($httpProvider) {
	$httpProvider.interceptors.push(myInterceptorToken);
})
app.service('SrvEcommerceEntrega', function ($http, $location, $q) {

	this.ConsultarPorDoc = function (id_asociado, tipo_dependencia) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/EcommerceEntrega/ConsultarPorDoc?id_asociado=' + id_asociado + '&tipo_dependencia=' + tipo_dependencia, method: 'Get' }).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}


});