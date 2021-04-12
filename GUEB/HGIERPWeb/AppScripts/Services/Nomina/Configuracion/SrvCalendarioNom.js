var AppSrvCalendarioNom = angular.module('AppSrvCalendarioNom', ['dx'])
.config(function ($httpProvider) {
    $httpProvider.interceptors.push(myInterceptorToken);
})
.service('SrvCalendarioNom', function ($http, $location, $q) {

    this.Obtener = function (anyo) {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/CalendarioNom/Consultar?anyo=' + anyo).then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    //Ontener todas las CalendarioNom
    this.ConsultarSinPermiso = function (anyo) {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/CalendarioNom/Consultar?anyo=' + anyo + '&valida_permiso=false').then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    this.ConsultarPorCodigos = function (anyo, periodo) {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/ConsultarPorCodigos/Consultar?anyo=' + anyo + '&periodo=' + periodo).then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    //Insertar
    this.Guardar = function (datos) {
        return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/CalendarioNom/Insertar/', data: datos, method: 'Post' }).then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    //Editar
    this.Editar = function (datos, anyo, periodo) {
        return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/CalendarioNom/Actualizar?anyo=' + anyo + '&periodo=' + periodo, data: datos, method: 'Put' }).then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    //Eliminar
    this.Eliminar = function (IntAno, IntPeriodo) {
        return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/CalendarioNom/Eliminar?IntAno=' + IntAno + '&IntPeriodo=' + IntPeriodo, method: 'DELETE' }).then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    


});