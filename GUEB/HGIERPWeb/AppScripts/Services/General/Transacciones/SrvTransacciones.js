var AppSrvTransacciones = angular.module('AppSrvTransacciones', ['dx'])
.config(function ($httpProvider) {
    $httpProvider.interceptors.push(myInterceptorToken);
})
.service('SrvTransacciones', function ($http, $location, $q) {

    //Ontener todos los Transacciones
    this.Obtener = function () {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Transacciones/Consultar').then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    this.ObtenerPermiso = function (permiso) {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Transacciones/ObtenerPermiso?permiso=' + permiso).then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    this.ObtenerPermisos = function () {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Transacciones/ObtenerPermisos').then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    //Ontener todos los Transacciones sin permisos
    this.ObtenerSinPermiso = function () {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Transacciones/Consultar?valida_permiso=false').then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    //Obtener Por Tipo
    this.ObtenerPorTipo = function (tipo) {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Transacciones/ConsultarPorTipo?tipo=' + tipo + '&valida_permiso=false').then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    this.ObtenerCausacionesSinPermiso = function () {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Transacciones/ConsultarCausaciones?valida_permiso=false').then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    //Ontener Configuracion de la Transaccion
    this.ConsultarPorCodigo = function (codigo_transaccion) {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Transacciones/ConsultarPorCodigo?codigo_transaccion=' + codigo_transaccion).then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    this.ConsultarPorCodigoLimpio = function (codigo_transaccion) {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Transacciones/ConsultarPorCodigo?codigo_transaccion=' + codigo_transaccion).then(function (response) {
            return response.data;
        }, function (response) {
            return $q.reject(response.data);
        });
    }

    this.ConsultarDocumentoConsecutivo = function (codigo_transaccion) {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Transacciones/ConsultarDocumentoConsecutivo?codigo_transaccion=' + codigo_transaccion).then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }


    //Ontener Configuracion de la Transaccion
    this.ConsultarConfiguracion = function (codigo_transaccion, usuario_caja_pos) {
        if (usuario_caja_pos == undefined) {
            usuario_caja_pos = '';
        }

        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Transacciones/ConsultarConfiguracion?codigo_transaccion=' + codigo_transaccion + '&usuario_caja_pos=' + usuario_caja_pos).then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    //Ontener Configuracion de la Transaccion
    this.TransaccionesPos = function () {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Transacciones/ObtenerListaPos').then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }



    //Guardar Documento
    this.Guardar = function (datos) {
        return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/Transacciones/Insertar/', data: datos, method: 'Post' }).then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    //Editar  Documento
    this.Editar = function (datos) {
        return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/Transacciones/Actualizar/', data: datos, method: 'Put' }).then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    //Eliminar Documento
    this.Eliminar = function (datos) {
        return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/Transacciones/Eliminar?codigo_transaccion=' + datos, method: 'DELETE' }).then(function (response) {
            DevExpress.ui.notify("Registro Eliminado con exito", 'success', 3000);
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }






});