app.config(function ($httpProvider) {
	$httpProvider.interceptors.push(myInterceptorToken);
})
app.service('SrvCategoriasProd', function ($http, $location, $q) {

	//Obtener todos los CategoriasProd
	this.Obtener = function () {
		return $http.get(sessionStorage.getItem("RutaServicios") + '/api/CategoriasProd/Consultar').then(function (response) {
			return response.data;
		}, function (response) {
			rrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	//Ontener todos los CategoriasProd sin permisos
	this.ObtenerSinPermiso = function () {
		return $http.get(sessionStorage.getItem("RutaServicios") + '/api/CategoriasProd/Consultar?valida_permiso=false').then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

});