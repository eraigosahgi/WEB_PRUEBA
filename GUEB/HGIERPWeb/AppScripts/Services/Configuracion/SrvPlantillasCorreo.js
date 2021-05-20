app.config(function ($httpProvider) {
	$httpProvider.interceptors.push(myInterceptorToken);
})
app.service('SrvPlantillasCorreo', function ($http, $location, $q) {

	//Consultar todo, valida permiso
	this.ConsultarTodo = function () {
		return $http.get(sessionStorage.getItem("RutaServicios") + '/api/PlantillasCorreo/ConsultarTodo').then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	//Insertar
	this.Guardar = function (datos) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/PlantillasCorreo/Insertar/', data: datos, method: 'Post' }).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}


	//Editar
	this.Editar = function (datos) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/PlantillasCorreo/Actualizar', data: datos, method: 'Put' }).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	//Eliminar
	this.Eliminar = function (IdSeguridad) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/PlantillasCorreo/Eliminar?IdSeguridad=' + IdSeguridad, method: 'DELETE' }).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

});