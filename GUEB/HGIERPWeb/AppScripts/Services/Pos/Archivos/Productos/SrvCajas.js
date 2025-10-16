app.config(function ($httpProvider) {
    $httpProvider.interceptors.push(myInterceptorToken);
})
app.service('SrvCajas', function ($http, $location, $q) {

    // Obtener todo
    this.Obtener = function () {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Cajas/Consultar').then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    // Obtener lista de Cajas
    this.ObtenerSinPermiso = function () {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Cajas/Consultar?valida_permiso=false').then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    // Obtener estado caja por ID
    this.ConsultarPorId = function (idCaja) {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Cajas/ConsultarPorId?StrIdCaja=' + idCaja + '&valida_permiso=false').then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    // Obtener estado caja por ID sin movimientos
    this.ConsultarSinMovimientos = function (idCaja) {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Cajas/ConsultarPorId?StrIdCaja=' + idCaja + '&valida_permiso=false&estado_caja=false').then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    this.ObtenerAsignado = function (activas, estados) {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Cajas/ConsultarAsignado?activas=' + activas + '&estados=' + estados + '&valida_permiso=false').then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    //Insertar
    this.Guardar = function (datos) {
        return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/Cajas/Insertar/', data: datos, method: 'Post' }).then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    // Editar Cajas
    this.Editar = function (datos) {
        return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/Cajas/Actualizar', data: datos, method: 'Put' }).then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    this.EditarEstado = function (valida, datos) {
        return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/Cajas/ActualizarEstado?valida_permiso=' + valida, data: datos, method: 'Put' }).then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    this.EditarEstadoC = function (valida, datos) {
        return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/Cajas/ActualizarEstadoC?valida_permiso=' + valida, data: datos, method: 'Put' }).then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    this.EditarEstadoR = function (valida, datos) {
        return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/Cajas/ActualizarEstadoR?valida_permiso=' + valida, data: datos, method: 'Put' }).then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    this.EditarEstadoV = function (valida, datos) {
        return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/Cajas/ActualizarEstadoV?valida_permiso=' + valida, data: datos, method: 'Put' }).then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    // Eliminar Cajas
    this.Eliminar = function (datos) {
        return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/Cajas/Eliminar?codigo_ctrl=' + datos, method: 'DELETE' }).then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    this.MovimientosporGrupo = function (StrIdCaja, grupo) {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Cajas/MovimientosporGrupo?StrIdCaja=' + StrIdCaja + '&grupo=' + grupo + '&valida_permiso=false').then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

});
