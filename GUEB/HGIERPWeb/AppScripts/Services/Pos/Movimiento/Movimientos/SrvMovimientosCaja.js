app.config(function ($httpProvider) {
    $httpProvider.interceptors.push(myInterceptorToken);
})
app.service('SrvMovimientosCaja', function ($http, $location, $q) {

    // Obtener todo
    this.Obtener = function () {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/MovimientosCaja/Consultar').then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

        // Obtener todo
    this.ObtenerFiltrado = function (caja, usuario, fechaInicio, fechaFin) {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/MovimientosCaja/ConsultarFiltrado?caja=' + caja + '&usuario=' + usuario + '&fechaInicio=' + fechaInicio + '&fechaFin=' + fechaFin).then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    // Obtener lista de MovimientosCaja
    this.ObtenerSinPermiso = function () {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/MovimientosCaja/Consultar?valida_permiso=false').then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    //Insertar
    this.Guardar = function (datos) {
        return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/MovimientosCaja/Insertar/', data: datos, method: 'Post' }).then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    // Editar MovimientosCaja
    this.Editar = function (valida, datos) {
        return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/MovimientosCaja/Actualizar?valida_permiso='+ valida, data: datos, method: 'Put' }).then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    
    // Editar MovimientosCaja
    this.EditarRetiro = function (valida, datos) {
        return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/MovimientosCaja/ActualizarRetiro?valida_permiso=' + valida, data: datos, method: 'Put' }).then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    // Editar MovimientosCaja
    this.EditarVenta = function (valida, datos) {
        return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/MovimientosCaja/ActualizarVenta?valida_permiso=' + valida, data: datos, method: 'Put' }).then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    // Eliminar MovimientosCaja
    this.Eliminar = function (datos) {
        return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/MovimientosCaja/Eliminar?codigo_ctrl=' + datos, method: 'DELETE' }).then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

});
