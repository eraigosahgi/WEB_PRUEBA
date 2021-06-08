app.config(function ($httpProvider) {
    $httpProvider.interceptors.push(myInterceptorToken);
})
.service('SrvTiposCotizantes', function ($http, $location, $q) {

    //Obtener sin permiso
    this.ObtenerSinPermiso = function () {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/TiposCotizantes/Consultar?valida_permiso=false').then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    //Obtener por el código
    this.ObtenerPorCodigo = function () {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/TiposCotizantes/ConsultarPorCodigo?codigo_TipoCotizante=' + codigo_TipoCotizante).then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }


});