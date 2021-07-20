app.config(function ($httpProvider) {
    $httpProvider.interceptors.push(myInterceptorToken);
})
.service('SrvTomaFisica', function ($http, $location, $q) {

    //Obtener todos los TomaFisica
    this.Obtener = function () {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/TomaFisica/Consultar').then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }


});