app.config(function ($httpProvider) {
	$httpProvider.interceptors.push(myInterceptorToken);
})
app.service('SrvGestionTemporales', function ($http, $location, $q) {
    this.Eliminar = function (IdSeguridadDoc) {
        return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/GestionTemporales/Eliminar?doc_idSeguridad=' + IdSeguridadDoc, method: 'DELETE' }).then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    this.EliminarMultiple = function (datos) {
        return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/GestionTemporales/EliminarMultiple/', data: datos, method: 'Post' }).then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

});