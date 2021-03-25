var AppSrvNetos = angular.module('AppSrvNetos', ['dx'])
.config(function ($httpProvider) {
    $httpProvider.interceptors.push(myInterceptorToken);
})
.service('SrvNetos', function ($http, $location, $q) {

    //Obtener todo
    this.Obtener = function () {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Netos/Consultar').then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    //ObtenerEmpleado
    this.ObtenerNetosPorEmpleado = function (empleado, contrato) {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Netos/ConsultarPorEmpleado?empleado=' + empleado + '&contrato=' + contrato).then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    //Obtener todo
    //this.ObtenerSinPermiso = function () {
    //    return $http.get(sessionStorage.getItem("RutaServicios") + '/api/EmpleadosContratos/Consultar?valida_permiso=false').then(function (response) {
    //        return response.data;
    //    }, function (response) {
    //        ErrorGeneral(response.data);
    //        return $q.reject(response.data);
    //    });
    //}

    

});