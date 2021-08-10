app.config(function ($httpProvider) {
	$httpProvider.interceptors.push(myInterceptorToken);
})
app.service('SrvProcesosGenerales', function ($http, $location, $q) {

	//ProcesarInvetario
	this.ProcesarInvetario = function (saldo_anterior) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/Inventarios/ProcesarInvetario?saldo_anterior=' + saldo_anterior, method: 'Put' }).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}
});