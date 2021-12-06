app.config(function ($httpProvider) {
    $httpProvider.interceptors.push(myInterceptorToken);
})
app.service('SrvCorreos', function ($http, $location, $q) {


    //Obtener todo
    this.ObtenerTodo = function () {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Correos/Consultar/').then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }
    //Guardar 
    this.Guardar = function (datos) {
        return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/Correos/Insertar/', data: datos, method: 'Post' }).then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    //Editar
    this.Editar = function (IdSeguridad, datos) {
        return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/Correos/Actualizar?IdSeguridad=' + IdSeguridad, data: datos, method: 'Put' }).then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    //Eliminar
    this.Eliminar = function (IdSeguridad) {
        return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/Correos/Eliminar?IdSeguridad=' + IdSeguridad, method: 'DELETE' }).then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }


    this.ObtenerTiposCorreo = function () {
    	return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Correos/ConsultarTiposCorreo/').then(function (response) {
    		return response.data;
    	}, function (response) {
    		ErrorGeneral(response.data);
    		return $q.reject(response.data);
    	});
    }


});