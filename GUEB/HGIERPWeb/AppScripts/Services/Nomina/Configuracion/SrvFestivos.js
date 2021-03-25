var AppSrvFestivos = angular.module('AppSrvFestivos', ['dx'])
.config(function ($httpProvider) {
    $httpProvider.interceptors.push(myInterceptorToken);
})
.service('SrvFestivos', function ($http, $location, $q) {

    //Obtener todo
    this.Obtener = function () {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Festivos/Consultar').then(function (response) {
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