app.config(function ($httpProvider) {
    $httpProvider.interceptors.push(myInterceptorToken);
})
.service('SrvActivarDocumentos', function ($http, $location, $q) {

    this.Activar = function (Tipotransaccion, Transaccion, DocumentoI, DocumentoF) {
        return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/ActivarDocumentos/Activar?Tipotransaccion=' + Tipotransaccion + '&Transaccion=' + Transaccion + '&DocumentoI=' + DocumentoI + '&DocumentoF=' + DocumentoF, method: 'Put' }).then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

});