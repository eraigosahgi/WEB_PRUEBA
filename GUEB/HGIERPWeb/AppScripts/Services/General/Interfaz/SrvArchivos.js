app.config(function ($httpProvider) {
    $httpProvider.interceptors.push(myInterceptorToken);
})


app.service('SrvArchivos', function ($http, $location, $q) {

    this.ObtenerRutaArchivo = function (archivo) {
        return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/Archivos/RutaArchivo?archivo=' + archivo, method: 'Post' }).then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    this.Importar = function (Actualiza, tabla_afectar, ruta_archivo) {
        var datos = {
            Actualiza: Actualiza,
            tabla_afectar: tabla_afectar,
            ruta_archivo: ruta_archivo
        }
        return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/Archivos/Importar', data: datos, method: 'Post' }).then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    this.Exportar = function (tabla_afectar) {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Archivos/Exportar?tabla_afectar=' + tabla_afectar).then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }


    this.getfile = function () {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Archivos/getfile').then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

});