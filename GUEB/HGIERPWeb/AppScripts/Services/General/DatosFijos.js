var AppSrvDatosFijos = angular.module('AppSrvDatosFijos', ['dx'])
.config(function ($httpProvider) {
    $httpProvider.interceptors.push(myInterceptorToken);
})
.service('SrvDatosFijos', function ($http, $location, $q) {


    this.ConsultarModoCon = function () {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/DatosFijos/ConsultarModoCon/').then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }


    this.ConsultarTipoDocumentoElectronico = function () {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/DatosFijos/ConsultarTipoDocumentoElectronico/').then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    this.ConsultarTipoIva = function () {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/DatosFijos/ConsultarTipoIva/').then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    this.ConsultarFactura = function () {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/DatosFijos/ConsultarFactura/').then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    this.ConsultarFacturacionElectronica = function () {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/DatosFijos/ConsultarFacturacionElectronica/').then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    this.ConsultarTipoId = function () {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/DatosFijos/TipoIdentificacion/').then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    this.ConsultarTipoPersona = function () {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/DatosFijos/TipoPersona/').then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    this.ConsultarAIU = function () {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/DatosFijos/AIU/').then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    this.ConsultarTipoUsuario = function () {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/DatosFijos/ConsultarTipoUsuario/').then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    this.ConsultarConsecutivo = function () {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/DatosFijos/ConsultarConsecutivo/').then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    this.ConsultarPlazo = function () {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/DatosFijos/ConsultarPlazo/').then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    this.ConsultarOperaciones = function () {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/DatosFijos/ConsultarOperaciones/').then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }


    this.ConsultarManejaDescuento = function () {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/DatosFijos/ManejaDescuento/').then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }


    this.ConsultarCapturaPorcentajeDescuento = function () {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/DatosFijos/CapturaPorcentajeDescuento/').then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    this.ConsultarTipoConceptoPago = function () {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/DatosFijos/TipoConceptoPago/').then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    this.ConsultarTipoClase = function () {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/DatosFijos/ConsultarTipoClase/').then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    this.ConsultarTiposTerceros = function () {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/DatosFijos/ConsultarTiposTerceros/').then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    this.ConsultarTiposBodegas = function () {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/DatosFijos/ConsultarTiposBodegas/').then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    this.ConsultarTiposBancos = function () {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/DatosFijos/ConsultarTiposBancos/').then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    this.ConsultarTipoBancos = function () {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/DatosFijos/ConsultarTipoBancos/').then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    this.ConsultarTiposEmpleados = function () {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/DatosFijos/ConsultarTiposEmpleados/').then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    this.ConsultarTipoEmpleado = function () {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/DatosFijos/ConsultarTipoEmpleado/').then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    this.ConsultarTipoEmpleados = function () {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/DatosFijos/ConsultarTipoEmpleados/').then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    this.ConsultarTipoContrato = function () {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/DatosFijos/ConsultarTipoContrato/').then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    this.ConsultarTipoAusentismo = function () {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/DatosFijos/ConsultarTipoAusentismo/').then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    this.ConsultarGrupoLiquidacion = function () {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/DatosFijos/ConsultarGrupoLiquidacion/').then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    this.ConsultarPeriodicidad = function () {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/DatosFijos/ConsultarPeriodicidad/').then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    this.ConsultarTipoConcepto = function () {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/DatosFijos/ConsultarTipoConcepto/').then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    this.ConsultarTipoLiquidacion = function () {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/DatosFijos/ConsultarTipoLiquidacion/').then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    this.ConsultarValorBaseConceptoNom = function () {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/DatosFijos/ConsultarValorBaseConceptoNom/').then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    this.ConsultarPlantillaCorreo = function () {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/DatosFijos/ConsultarPlantillaCorreo/').then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    this.ConsultarEstadosCompra = function () {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/DatosFijos/ConsultarEstadosCompra/').then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }



    this.ConsultarEstadosCompra = function () {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/DatosFijos/ConsultarEstadosCompra/').then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    this.TipoTercero = function () {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/DatosFijos/TipoTercero/').then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    this.RegimenFiscal = function () {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/DatosFijos/RegimenFiscal/').then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    this.ConsultarTipoCausacion = function () {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/DatosFijos/ConsultarTipoCausacion/').then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    this.ConsultarTipoMvto = function () {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/DatosFijos/ConsultarTipoMvto/').then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    this.ConsultarValidacionF3 = function () {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/DatosFijos/ConsultarValidacionF3/').then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    this.ConsultarMvto = function () {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/DatosFijos/ConsultarMvto/').then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    this.ConsultarCosteo = function () {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/DatosFijos/ConsultarCosteo/').then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    this.ConsultarOrConcepto = function () {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/DatosFijos/ConsultarOrConcepto/').then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    this.ConsultarDocRefF9 = function () {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/DatosFijos/ConsultarDocRefF9/').then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    this.ConsultarPedido = function () {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/DatosFijos/ConsultarPedido/').then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    this.AsumeCantidad = function () {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/DatosFijos/AsumeCantidad/').then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    this.Naturaleza = function () {
    	return $http.get(sessionStorage.getItem("RutaServicios") + '/api/DatosFijos/Naturaleza/').then(function (response) {
    		return response.data;
    	}, function (response) {
    		ErrorGeneral(response.data);
    		return $q.reject(response.data);
    	});
    }

    this.ConsultarTipoPrecioUnitario = function () {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/DatosFijos/ConsultarTipoPrecioUnitario/').then(function (response) {
    		return response.data;
    	}, function (response) {
    		ErrorGeneral(response.data);
    		return $q.reject(response.data);
    	});
    }

    this.ConsultarEstadosProcesoPagosE = function () {
    	return $http.get(sessionStorage.getItem("RutaServicios") + '/api/DatosFijos/ConsultarEstadosProcesoPagosE/').then(function (response) {
    		return response.data;
    	}, function (response) {
    		ErrorGeneral(response.data);
    		return $q.reject(response.data);
    	});
    }

    this.ConsultarTipoAnexoFormato = function () {
    	return $http.get(sessionStorage.getItem("RutaServicios") + '/api/DatosFijos/ConsultarTipoAnexoFormato/').then(function (response) {
    		return response.data;
    	}, function (response) {
    		ErrorGeneral(response.data);
    		return $q.reject(response.data);
    	});
    }

});