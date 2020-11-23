var AppSrvTarifasCree = angular.module('AppSrvTarifasCree', ['dx'])
.config(function ($httpProvider) {
    $httpProvider.interceptors.push(myInterceptorToken);
})
.service('SrvTarifasCree', function ($http, $location, $q) {

    //Obtener todo
    this.Obtener = function () {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/TarifasCree/Consultar').then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    //Obtener todo
    this.ObtenerSinPermiso = function () {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/TarifasCree/Consultar?valida_permiso=false').then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    //Insertar registro
    this.Guardar = function (datos) {
        return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/TarifasCree/Insertar/', data: datos, method: 'Post' }).then(function (response) {
            //DevExpress.ui.notify("TarifasCree Creada con exito", 'success', 3000);
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    //Actualizar registro
    this.Editar = function (data, TarifaCree) {
        return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/TarifasCree/Actualizar?IntIdTarifaCree=' + TarifaCree, data: data, method: 'Put' }).then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    //Eliminar registro
    this.Eliminar = function (data) {
        return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/TarifasCree/Eliminar?IntIdTarifaCree=' + data, method: 'DELETE' }).then(function (response) {
            //DevExpress.ui.notify("TarifasCree Eliminada con exito", 'success', 3000);
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

});