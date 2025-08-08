var AppSrvFormasPago = angular.module('AppSrvFormasPago', ['dx'])
    .config(function ($httpProvider) {
        $httpProvider.interceptors.push(myInterceptorToken);
    })
    .service('SrvFormasPago', function ($http, $location, $q) {

        //Ontener todo
        this.Obtener = function () {
            return $http.get(sessionStorage.getItem("RutaServicios") + '/api/FormasPago/Consultar').then(function (response) {
                return response.data;
            }, function (response) {
                ErrorGeneral(response.data);
                return $q.reject(response.data);
            });
        }

        //Ontener todo
        this.ObtenerSinPermiso = function () {
            return $http.get(sessionStorage.getItem("RutaServicios") + '/api/FormasPago/Consultar?valida_permiso=false').then(function (response) {
                return response.data;
            }, function (response) {
                ErrorGeneral(response.data);
                return $q.reject(response.data);
            });
        }

        //Ontener todo
        this.ObtenerActivas = function () {
            return $http.get(sessionStorage.getItem("RutaServicios") + '/api/FormasPago/ConsultarActivas?valida_permiso=false').then(function (response) {
                return response.data;
            }, function (response) {
                ErrorGeneral(response.data);
                return $q.reject(response.data);
            });
        }

        //Obtener Activas segun cupo tercero
        this.ObtenerActivasTercero = function (tercero) {
            return $http.get(sessionStorage.getItem("RutaServicios") + '/api/FormasPago/ConsultarActivasTercero?tercero=' + tercero + '&valida_permiso=false').then(function (response) {
                return response.data;
            }, function (response) {
                ErrorGeneral(response.data);
                return $q.reject(response.data);
            });
        }


        // Obtener lista de Denominaciones
        this.ConsultarPorCodigo = function (value) {
            return $http.get(sessionStorage.getItem("RutaServicios") + '/api/FormasPago/ConsultarPorCodigo?codigo_objeto=' + value + '&valida_permiso=false').then(function (response) {
                return response.data;
            }, function (response) {
                ErrorGeneral(response.data);
                return $q.reject(response.data);
            });
        }

        this.ConsultarPorCodigoActivas = function (value) {
            return $http.get(sessionStorage.getItem("RutaServicios") + '/api/FormasPago/ConsultarPorCodigoActivas?codigo_objeto=' + value + '&valida_permiso=false').then(function (response) {
                return response.data;
            }, function (response) {
                return $q.reject(response.data);
            });
        }


        this.ConsultarPorCodigoActivasTercero = function (value, tercero) {
            return $http.get(sessionStorage.getItem("RutaServicios") + '/api/FormasPago/ConsultarPorCodigoActivasTercero?codigo_objeto=' + value + '&tercero=' + tercero + '&valida_permiso=false').then(function (response) {
                return response.data;
            }, function (response) {
                return $q.reject(response.data);
            });
        }

        //Insertar registro
        this.Guardar = function (datos) {
            return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/FormasPago/Insertar/', data: datos, method: 'Post' }).then(function (response) {
                //DevExpress.ui.notify("FormasPago Creada con exito", 'success', 3000);
                return response.data;
            }, function (response) {
                ErrorGeneral(response.data);
                return $q.reject(response.data);
            });
        }

        //Editar registro
        this.Editar = function (datos, FormaPago) {
            return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/FormasPago/Actualizar?FormaPago=' + FormaPago, data: datos, method: 'Put' }).then(function (response) {
                //DevExpress.ui.notify("FormasPago Actualizada con exito", 'success', 3000);
                return response.data;
            }, function (response) {
                ErrorGeneral(response.data);
                return $q.reject(response.data);
            });
        }

        //Eliminar registro
        this.Eliminar = function (datos) {
            return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/FormasPago/Eliminar?IntIdFormaPago=' + datos, method: 'DELETE' }).then(function (response) {
                //DevExpress.ui.notify("FormasPago Eliminada con exito", 'success', 3000);
                return response.data;
            }, function (response) {
                ErrorGeneral(response.data);
                return $q.reject(response.data);
            });
        }

    });