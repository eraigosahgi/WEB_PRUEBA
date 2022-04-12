app.config(function ($httpProvider) {
    $httpProvider.interceptors.push(myInterceptorToken);
})

app.service('SrvMovimiento', function ($http, $location, $q) {


    this.Importar = function (ruta_archivo, tipo_archivo) {
        var datos = {
            ruta_archivo: ruta_archivo,
            tipo_archivo: tipo_archivo
        }
        return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/Movimiento/Importar', data: datos, method: 'Post' }).then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }


    this.getfile = function () {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Movimiento/getfile').then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

});