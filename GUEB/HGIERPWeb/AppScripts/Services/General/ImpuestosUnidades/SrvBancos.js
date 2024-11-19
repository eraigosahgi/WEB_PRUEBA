var AppSrvBancos = angular.module('AppSrvBancos', ['dx'])
.config(function ($httpProvider) {
    $httpProvider.interceptors.push(myInterceptorToken);
})
.service('SrvBancos', function ($http, $location, $q) {

    //Obtener todo
    this.Obtener = function () {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Bancos/Consultar').then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    //Obtener Saldos
    this.ObtenerSaldos = function (id_banco) {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Bancos/ConsultarSaldos?id_banco=' + id_banco).then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    //Obtener todo
    this.ObtenerSinPermiso = function () {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Bancos/Consultar?valida_permiso=false').then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    //Obtener por codigo
    this.ConsultarPorCodigo = function (codigo) {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Bancos/ConsultarPorCodigo?codigo=' + codigo + '&valida_permiso=false').then(function (response) {
            return response.data;
        }, function (response) {
            return $q.reject(response.data);
        });
    }

    //Insertar registro
    this.Guardar = function (datos) {
        return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/Bancos/Insertar/', data: datos, method: 'Post' }).then(function (response) {
            //DevExpress.ui.notify("Bancos Creada con exito", 'success', 3000);
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    //Actualizar registro
    this.Editar = function (data, Banco) {
        return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/Bancos/Actualizar?StrIdBanco=' + Banco, data: data, method: 'Put' }).then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    //Eliminar registro
    this.Eliminar = function (data) {
        return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/Bancos/Eliminar?StrIdBanco=' + data, method: 'DELETE' }).then(function (response) {
            //DevExpress.ui.notify("Bancos Eliminada con exito", 'success', 3000);
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

});