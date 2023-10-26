app.config(function ($httpProvider) {
    $httpProvider.interceptors.push(myInterceptorToken);
})
app.service('SrvLocalesApertura', function ($http, $location, $q) {

    // Obtener todo
    this.Obtener = function () {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/LocalesApertura/Consultar').then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    // Obtener lista de LocalesApertura
    this.ObtenerSinPermiso = function () {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/LocalesApertura/Consultar?valida_permiso=false').then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    //Obtener por local
	this.ObtenerLocalHorarios = function (local) {
	    return $http.get(sessionStorage.getItem("RutaServicios") + '/api/LocalesApertura/ConsultaLocalHorarios?local=' + local).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

    //Insertar
    this.Guardar = function (datos) {
        return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/LocalesApertura/Insertar/', data: datos, method: 'Post' }).then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    // Editar LocalesApertura
    this.Editar = function (datos) {
        return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/LocalesApertura/Actualizar', data: datos, method: 'Put' }).then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    // Eliminar LocalesApertura
    this.Eliminar = function (datos) {
        return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/LocalesApertura/Eliminar?codigo_ctrl=' + datos, method: 'DELETE' }).then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    //Validar Periodo
    this.ValidarPeriodo = function (FechaN) {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/LocalesApertura/ValidarPeriodo?FechaN=' + FechaN).then(function (response) {
            return response.data;
        }, function (response) {       
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }
});
