app.config(function ($httpProvider) {
    $httpProvider.interceptors.push(myInterceptorToken);
})

app.service('SrvContabilidad', function ($http, $location, $q) {
    this.Obtener = function (Transaccion, Grupo) {
        return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/Contabilidad/InterfazContable?Transaccion=' + Transaccion + '&Grupo=' + Grupo, method: 'Post' }).then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

});