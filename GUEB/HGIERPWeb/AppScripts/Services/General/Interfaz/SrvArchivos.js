app.config(function ($httpProvider) {
    $httpProvider.interceptors.push(myInterceptorToken);
})


app.service('SrvArchivos', function ($http, $location, $q) {

    //this.ObtenerRutaArchivo = function (ruta_archivo) {
    //    return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/Archivos/RutaArchivo?ruta_archivo' + ruta_archivo, method: 'Put' }).then(function (response) {
    //        return response.data;
    //    }, function (response) {
    //        ErrorGeneral(response.data);
    //        return $q.reject(response.data);
    //    });
    //}

    this.Importar = function (Actualiza, tabla_afectar, ruta_archivo) {
        return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/Archivos/Importar?Actualiza=' + Actualiza + '&tabla_afectar=' + tabla_afectar + '&ruta_archivo=' + ruta_archivo, method: 'Put' }).then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

});