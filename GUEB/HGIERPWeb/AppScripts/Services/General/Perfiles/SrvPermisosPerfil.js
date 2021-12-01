app.config(function ($httpProvider) {
    $httpProvider.interceptors.push(myInterceptorToken);
})

app.service('SrvPermisosPerfil', function ($http, $location, $q) {


    this.Obtener = function (perfil) {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/PermisosPorPerfil/Consultar?perfil=' + perfil).then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }



    this.GestionarOpciones = function (perfil, datos) {
        return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/PermisosPorPerfil/GestionarOpciones?perfil=' + perfil, data: datos, method: 'Post' }).then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }




});