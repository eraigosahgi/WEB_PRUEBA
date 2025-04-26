var AppSrvTerceros = angular.module('AppSrvTerceros', ['dx'])
.config(function ($httpProvider) {
    $httpProvider.interceptors.push(myInterceptorToken);
})
.service('SrvTerceros', function ($http, $location, $q) {


	//Metodos para obtener permisos del usuario autenticado
	this.ObtenerPermisos = function () {
		return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Terceros/ObtenerPermisos').then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

    //Ontener todos los Terceros
    this.Obtener = function () {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Terceros/Consultar').then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    //Obtener Con Paginacion
    this.ObtenerConPaginacion = function (desde, hasta) {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Terceros/ConsultarConPaginacion?desde=' + desde + '&hasta=' + hasta).then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    //Ontener todos los Terceros sin permisos
    this.ObtenerSinPermiso = function () {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Terceros/Consultar?valida_permiso=false').then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    //Obtener Observaciones
    this.ObtenerObservacion = function (id_tercero) {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Terceros/ConsultarObservaciones?id_tercero=' + id_tercero).then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    //Obtener puntos tercero   
    this.ObtenerDatosPuntos = function (tercero, solo_dispo, valida_permiso) {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/PuntosTercero/ObtenerDatosPuntos?tercero=' + tercero + '&solo_dispo=' + solo_dispo + '&valida_permiso=' + valida_permiso).then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    //Obtener datos Dian
    this.ObtenerDatosDian = function (IdentificacionAdquiriente, TipoIdentificacionAdquiriente) {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Terceros/ObtenerDatosDian?IdentificacionAdquiriente=' + IdentificacionAdquiriente + '&TipoIdentificacionAdquiriente=' + TipoIdentificacionAdquiriente).then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    // Servicios de los Grids en el tab Movimiento

    //Obtener Movimientos
    this.ObtenerMovimientos = function (id_tercero) {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Terceros/ConsultarMovimientos?id_tercero=' + id_tercero).then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }


    //Obtener Productos
    this.ObtenerProductos = function (transaccion, documento) {
    	return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Terceros/ConsultarProductos?transaccion=' + transaccion + '&documento=' + documento).then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }


    //Obtener Pagos
    this.ObtenerPagos = function (transaccion, documento) {
    	return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Terceros/ConsultarPagos?transaccion=' + transaccion + '&documento=' + documento).then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }


    //Obtener Identificación : Formulario del maestro Empresas
    this.ObtenerIdentificacion = function (Codigo_Tercero) {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Terceros/ConsultarIdentificacion?Codigo_Tercero=' + Codigo_Tercero).then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    //Obtener Por codigo
    this.ObtenerPorCodigo = function (Codigo_Tercero, valida_permiso) {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Terceros/ConsultarPorCodigo?codigo_identificacion=' + Codigo_Tercero + '&valida_permiso=' + valida_permiso).then(function (response) {
            return response.data;
        }, function (response) {
            return $q.reject(response.data);
        });
    }


    //*****************************


    //Guardar Tercero
    this.Guardar = function (datos) {
        return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/Terceros/Insertar/', data: datos, method: 'Post' }).then(function (response) {
            DevExpress.ui.notify("Tercero Creado con exito", 'success', 3000);
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    //Editar  Tercero
    this.Editar = function (datos) {
        return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/Terceros/Actualizar', data: datos, method: 'Put' }).then(function (response) {
            //DevExpress.ui.notify("Tercero Actualizado con exito", 'success', 3000);
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    //Eliminar Tercero
    this.Eliminar = function (codigo_identificacion) {
        return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/Terceros/Eliminar?codigo_identificacion=' + codigo_identificacion, method: 'DELETE' }).then(function (response) {
            DevExpress.ui.notify("Tercero Eliminado con exito", 'success', 3000);
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }


    //Obtener Dv
    this.ObtenerDv = function (datos) {
        return $http.get(sessionStorage.getItem("RutaServicios") + 'api/Terceros/CalcularDv?codigo_identificacion=' + datos).then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    // Validar estado cartera
    this.ValidarEstadoCartera = function (tercero) {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Terceros/ValidarEstadoCartera?codigo_tercero=' + tercero).then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }
});