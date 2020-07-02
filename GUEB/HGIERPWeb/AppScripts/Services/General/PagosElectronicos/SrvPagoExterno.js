AppPagoElectronicoExterno.config(function ($httpProvider) {
	$httpProvider.interceptors.push(Interceptor);
})
AppPagoElectronicoExterno.service('SrvPagoExterno', function ($http, $location, $q) {

	this.IniciarPago = function (datos) {
		return $http({ url: '/Api/PagosElectronicos/IniciarPago?completar=true', data: datos, method: 'Post' }).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

});