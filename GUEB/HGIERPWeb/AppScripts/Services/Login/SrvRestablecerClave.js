var AppSrvRestablecerClave = angular.module('AppSrvRestablecerClave', ['dx'])
.config(function ($httpProvider) {
    $httpProvider.interceptors.push(Interceptor);
})
.service('SrvRestablecerClave', function ($http, $location, $q) {

    this.UsuarioSolicitarCambioClave = function (respuesta_licenciamiento, empresa_identificacion, usuario_codigo, url_plataforma, app_origen) {
        return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/Usuarios/SolicitarCambioClave?empresa_identificacion=' + empresa_identificacion + '&usuario_codigo=' + usuario_codigo + '&url_plataforma=' + url_plataforma + '&app_origen=' + app_origen, data: respuesta_licenciamiento, method: 'Put' }).then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    };

    this.ValidarIdCambioClave = function (respuesta_licenciamiento, id_seguridad) {
        return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/Usuarios/ValidarIdCambioClave?id_seguridad=' + id_seguridad, data: respuesta_licenciamiento, method: 'Put' }).then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    };

    this.RestablecerClave = function (respuesta_licenciamiento, id_seguridad, usuario_clave) {
        return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/Usuarios/RestablecerClave?id_seguridad=' + id_seguridad + '&usuario_clave=' + usuario_clave, data: respuesta_licenciamiento, method: 'Put' }).then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    };

});