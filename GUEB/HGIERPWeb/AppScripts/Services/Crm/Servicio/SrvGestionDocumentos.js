app.config(function ($httpProvider) {
    $httpProvider.interceptors.push(myInterceptorToken);
})
app.service('SrvGestionDocumentos', function ($http, $location, $q) {

    // Obtener todo
    this.Obtener = function () {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/GestionDocumentos/Consultar').then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    // Obtener lista de GestionDocumentos
    this.ObtenerSinPermiso = function () {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/GestionDocumentos/Consultar?valida_permiso=false').then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    // Obtener lista de GestionDocumentos
    this.ObtenerSeguridad = function (IdSeguridad) {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/GestionDocumentos/ConsultarSeguridad?valida_permiso=false&IdSeguridad=' + IdSeguridad).then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    //Insertar
    this.Guardar = function (datos) {
        return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/GestionDocumentos/Insertar/', data: datos, method: 'Post' }).then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    // Editar GestionDocumentos
    this.Editar = function (datos) {
        return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/GestionDocumentos/Actualizar', data: datos, method: 'Put' }).then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    // Eliminar GestionDocumentos
    this.Eliminar = function (datos) {
        return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/GestionDocumentos/Eliminar?codigo_ctrl=' + datos, method: 'DELETE' }).then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

});
