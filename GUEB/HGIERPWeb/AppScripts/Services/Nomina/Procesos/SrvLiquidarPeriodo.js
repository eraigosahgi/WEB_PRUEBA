app.config(function ($httpProvider) {
    $httpProvider.interceptors.push(myInterceptorToken);
})

app.service('SrvLiquidarPeriodo', function ($http, $location, $q) {

    //LiquidarPeriodo
    this.LiquidarPeriodo = function (banco, forma_pago, empleado) {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/LiquidarPeriodo/Liquidar?banco=' + banco + '&forma_pago=' + forma_pago + '&empleado=' + empleado).then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    //Eliminar Periodo
    this.Eliminar = function (banco, forma_pago, sucursal, ccosto, subccosto, empleado) {
        return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/LiquidarPeriodo/Eliminar?banco=' + banco + '&forma_pago=' + forma_pago + '&sucursal=' + sucursal + '&ccosto=' + ccosto + '&subccosto=' + subccosto + '&empleado=' + empleado, method: 'DELETE' }).then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

});


