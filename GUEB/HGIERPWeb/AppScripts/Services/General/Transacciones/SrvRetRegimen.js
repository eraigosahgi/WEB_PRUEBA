app.config(function ($httpProvider) {
    $httpProvider.interceptors.push(myInterceptorToken);
})
app.service('SrvRetRegimen', function ($http, $location, $q) {

    this.ObtenerPorTransaccion = function (codigo) {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/RetRegimen/ConsultarPorTransaccion?codigo=' + codigo).then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

});