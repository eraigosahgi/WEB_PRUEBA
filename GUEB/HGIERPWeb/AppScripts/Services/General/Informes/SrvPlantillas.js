app.config(function ($httpProvider) {
	$httpProvider.interceptors.push(myInterceptorToken);
})
app.service('SrvPlantillas', function ($http, $location, $q) {

	this.ObtenerPlantillasInforme = function (informe) {
		return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Plantillas/ConsultarPlantillasInforme?informe=' + informe).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	this.ObtenerPlantilla = function (informe, plantilla) {
		return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Plantillas/ConsultarPlantilla?informe=' + informe + '&plantilla=' + plantilla).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	this.Guardar = function (datos) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/Plantillas/Insertar/', data: datos, method: 'Post' }).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	this.CopiarPlantilla = function (informe, plantilla, usuario_copia) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/Plantillas/CopiarPlantilla?informe=' + informe + '&plantilla=' + plantilla + '&usuario_copia=' + usuario_copia, method: 'Post' }).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	this.Eliminar = function (informe, plantilla) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/Plantillas/Eliminar?informe=' + informe + '&plantilla=' + plantilla, method: 'DELETE' }).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

});