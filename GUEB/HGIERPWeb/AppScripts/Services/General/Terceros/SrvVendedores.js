var AppSrvVendedores = angular.module('AppSrvVendedores', ['dx'])
.config(function ($httpProvider) {
    $httpProvider.interceptors.push(myInterceptorToken);
})
.service('SrvVendedores', function ($http, $location, $q) {

    //Obtener todo
    this.Obtener = function (codigo_objeto) {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Vendedores/Consultar?codigo_objeto=').then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    //Obtener todo
    this.ObtenerSinPermiso = function () {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Vendedores/Consultar?valida_permiso=false').then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    //Insertar registro
    this.Guardar = function (datos) {
        return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/Vendedores/Insertar/', data: datos, method: 'Post' }).then(function (response) {
            //DevExpress.ui.notify("Vendedores Creada con exito", 'success', 3000);
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    //Actualizar registro
    this.Editar = function (data, codigo) {
        return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/Vendedores/Actualizar?codigo=' + codigo, data: data, method: 'Put' }).then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    //Eliminar registro
    this.Eliminar = function (data) {
        return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/Vendedores/Eliminar?StrIdVendedor=' + data, method: 'DELETE' }).then(function (response) {
            //DevExpress.ui.notify("Vendedores Eliminada con exito", 'success', 3000);
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

});