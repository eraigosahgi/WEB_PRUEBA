app.config(function ($httpProvider) {
    $httpProvider.interceptors.push(myInterceptorToken);
})
app.service('SrvCasos', function ($http, $location, $q) {

    // Obtener todos los casos para la grid
    this.Obtener = function () {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Casos/Consultar').then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }
});
