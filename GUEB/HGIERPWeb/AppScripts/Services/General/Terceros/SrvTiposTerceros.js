var AppSrvTiposTerceros = angular.module('AppSrvTiposTerceros', ['dx'])
.config(function ($httpProvider) {
    $httpProvider.interceptors.push(myInterceptorToken);
})
.service('SrvTiposTerceros', function ($http, $location, $q) {

    //Obtener todo
    this.Obtener = function () {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/TiposTerceros/Consultar').then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    //Obtener todo
    this.ObtenerSinPermiso = function () {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/TiposTerceros/Consultar?valida_permiso=false').then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    //Insertar registro
    this.Guardar = function (datos) {
        return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/TiposTerceros/Insertar/', data: datos, method: 'Post' }).then(function (response) {
            //DevExpress.ui.notify("TiposTerceros Creada con exito", 'success', 3000);
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    //Actualizar registro
    this.Editar = function (data, Unidad) {
        return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/TiposTerceros/Actualizar?Unidad=' + Unidad, data: data, method: 'Put' }).then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    //Eliminar registro
    this.Eliminar = function (data) {
        return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/TiposTerceros/Eliminar?StrIdUnidad=' + data, method: 'DELETE' }).then(function (response) {
            //DevExpress.ui.notify("TiposTerceros Eliminada con exito", 'success', 3000);
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

});