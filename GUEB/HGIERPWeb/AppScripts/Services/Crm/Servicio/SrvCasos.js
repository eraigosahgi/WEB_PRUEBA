app.config(function ($httpProvider) {
    $httpProvider.interceptors.push(myInterceptorToken);
})
app.service('SrvCasos', function ($http, $location, $q) {

    // Obtener permisos del usuario actual
	this.ObtenerPermisos = function () {
	    return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Casos/ObtenerPermisos').then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

    // Obtener todos los casos
    this.ObtenerTodos = function () {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Casos/Consultar').then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    // Obtener caso por código
    this.ObtenerPorCodigo = function (caso) {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Casos/ConsultarPorCodigo?codigo_caso=' + caso).then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    //// Obtener casos por tercero
    //this.ObtenerPorTercero = function (codigo_tercero) {
    //    return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Casos/ConsultarPorTercero?codigo_tercero=' + codigo_tercero).then(function (response) {
    //        return response.data;
    //    }, function (response) {
    //        ErrorGeneral(response.data);
    //        return $q.reject(response.data);
    //    });
    //}

    // Insertar
    this.Guardar = function (datos) {
        return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/Casos/Insertar/', data: datos, method: 'Post' }).then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    // Crear caso desde gestion
    this.CrearCaso = function (datos) {
        return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/Casos/CrearCaso/', data: datos, method: 'Post' }).then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    // Editar DetalleEventos
    this.Editar = function (datos) {
        return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/Casos/Actualizar', data: datos, method: 'Put' }).then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    // Cerrar caso
    this.CerrarCaso = function (datos) {
        return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/Casos/CerrarCaso', data: datos, method: 'Put' }).then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    // Eliminar
    this.Eliminar = function (caso) {
        return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/Casos/Eliminar?codigo_caso=' + caso, method: 'DELETE' }).then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    // Obtener lista de contactos del tercero
    this.ContactosReferencia = function (codigo_tercero, codigo_referencia) {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/ContactosReferencia/ConsultarContactos?codigo_tercero=' + codigo_tercero + '&codigo_referencia=' + codigo_referencia).then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    //Atender caso
    this.AtenderCaso = function (codigo_caso) {
        return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/Casos/AtenderCaso?codigo_caso=' + codigo_caso, method: 'Put' }).then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }
});
