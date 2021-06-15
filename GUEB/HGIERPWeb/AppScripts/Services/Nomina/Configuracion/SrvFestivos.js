var AppSrvFestivos = angular.module('AppSrvFestivos', ['dx'])
.config(function ($httpProvider) {
    $httpProvider.interceptors.push(myInterceptorToken);
})
.service('SrvFestivos', function ($http, $location, $q) {

    //Obtener todo
    this.Obtener = function () {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Festivos/Consultar').then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    //ObtenerFestivoEntreFechas
    this.ObtenerFestivoEntreFechas = function (fechainicial, fechafinal) {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Festivos/ConsultarFestivoEntreFechas?fechainicial=' + fechainicial + '&fechafinal=' + fechafinal).then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    //Obtener todo
    this.ObtenerSinPermiso = function () {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Festivos/ConsultarPorCodigo?valida_permiso=false').then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    //Guardar 
    this.Guardar = function (datos, DatFecha) {
        return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/Festivos/Insertar?DatFecha=' + DatFecha, data: datos, method: 'Post' }).then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    //Editar
    this.Editar = function (IdSeguridad, datos) {
        return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/Festivos/Actualizar?IdSeguridad=' + IdSeguridad, data: datos, method: 'Put' }).then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    //Eliminar
    this.Eliminar = function (IdSeguridad) {
        return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/Festivos/Eliminar?IdSeguridad=' + IdSeguridad, method: 'DELETE' }).then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

});