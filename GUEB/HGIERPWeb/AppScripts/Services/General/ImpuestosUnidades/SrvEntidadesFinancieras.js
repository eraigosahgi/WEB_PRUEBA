var AppSrvEntidadesFinancieras = angular.module('AppSrvEntidadesFinancieras', ['dx'])
.config(function ($httpProvider) {
    $httpProvider.interceptors.push(myInterceptorToken);
})
.service('SrvEntidadesFinancieras', function ($http, $location, $q) {

    //Obtener todo
    this.Obtener = function () {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/EntidadesFinancieras/Consultar').then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    //Obtener todo
    this.ObtenerSinPermiso = function () {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/EntidadesFinancieras/Consultar?valida_permiso=false').then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    //Insertar registro
    this.Guardar = function (datos) {
        return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/EntidadesFinancieras/Insertar/', data: datos, method: 'Post' }).then(function (response) {
            //DevExpress.ui.notify("EntidadesFinancieras Creada con exito", 'success', 3000);
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    //Actualizar registro
    this.Editar = function (data, Entidad) {
        return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/EntidadesFinancieras/Actualizar?StrIdEntidad=' + Entidad, data: data, method: 'Put' }).then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    //Eliminar registro
    this.Eliminar = function (data) {
        return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/EntidadesFinancieras/Eliminar?StrIdEntidad=' + data, method: 'DELETE' }).then(function (response) {
            //DevExpress.ui.notify("EntidadesFinancieras Eliminada con exito", 'success', 3000);
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

});