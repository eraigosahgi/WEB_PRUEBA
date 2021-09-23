app.config(function ($httpProvider) {
    $httpProvider.interceptors.push(myInterceptorToken);
})
app.service('SrvProcesosPedidos', function ($http, $location, $q) {

    //ProcesarInvetario
    this.ProcesarPedidos = function () {
        return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/Pedidos/ProcesarPedidos', method: 'Put' }).then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }
});