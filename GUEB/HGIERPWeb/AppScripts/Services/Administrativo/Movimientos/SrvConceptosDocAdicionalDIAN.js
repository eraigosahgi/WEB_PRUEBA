var AppSrvConceptosDocAdicionalDIAN = angular.module('AppSrvConceptosDocAdicionalDIAN', ['dx'])
.config(function ($httpProvider) {
    $httpProvider.interceptors.push(myInterceptorToken);
})
.service('SrvConceptosDocAdicionalDIAN', function ($http, $location, $q) {


    this.Obtener = function () {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/ConceptosDocAdicionalDIAN/Consultar').then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }


});