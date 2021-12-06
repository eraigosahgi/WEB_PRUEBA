app.config(function ($httpProvider) {
    $httpProvider.interceptors.push(myInterceptorToken);
})
.service('SrvNoLiquidables', function ($http, $location, $q) {






    //Obtener todo
    this.Obtener = function () {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/NoLiquidables/Consultar').then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    //ObtenerPorCodigo
    this.ObtenerPorCodigo = function (codigo) {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/NoLiquidables/ConsultarPorCodigo?codigo=' + codigo).then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }


    //Guardar 
    this.Guardar = function (datos) {
        return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/NoLiquidables/Insertar', data: datos, method: 'Post' }).then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    //Editar
    this.Editar = function (IdSeguridad, datos) {
        return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/NoLiquidables/Actualizar?IdSeguridad=' + IdSeguridad, data: datos, method: 'Put' }).then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    //Eliminar
    this.Eliminar = function (IdSeguridad) {
        return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/NoLiquidables/Eliminar?IdSeguridad=' + IdSeguridad, method: 'DELETE' }).then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

});