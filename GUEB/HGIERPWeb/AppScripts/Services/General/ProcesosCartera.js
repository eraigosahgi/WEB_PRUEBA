app.config(function ($httpProvider) {
    $httpProvider.interceptors.push(myInterceptorToken);
})
app.service('SrvProcesosCartera', function ($http, $location, $q) {

    //Procesar cartera
    this.ProcesarCartera = function () {
        return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/Cartera/ProcesarCartera', method: 'Put' }).then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

});