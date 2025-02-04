app.config(function ($httpProvider) {
    $httpProvider.interceptors.push(myInterceptorToken);
})


app.service('SrvProcesosGeneralesERP', function ($http, $location, $q) {
   

    this.ConsultarCartera = function (PTercero, PDependencia, PTransaccion, PAplicaA, Porigen) {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/FuncionesBD/GetCartera?PTercero=' + PTercero + '&PDependencia=' + PDependencia + '&PTransaccion=' + PTransaccion + '&PAplicaA=' + PAplicaA + '&Porigen=' + Porigen).then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }
 

  
});