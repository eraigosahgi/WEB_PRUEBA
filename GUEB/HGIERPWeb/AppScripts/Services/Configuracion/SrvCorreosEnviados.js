app.config(function ($httpProvider) {
    $httpProvider.interceptors.push(myInterceptorToken);
})

app.service('SrvCorreosEnviados', function ($http, $location, $q) {
    //Obtener TrazaEmail de gestion de terceros 
  
    this.ConsultarTrazaEmail = function (codigo_Tercero) {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/CorreosEnviados/ConsultarTrazaEmail?codigo_Tercero=' + codigo_Tercero).then(function (response) {
  
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }
});