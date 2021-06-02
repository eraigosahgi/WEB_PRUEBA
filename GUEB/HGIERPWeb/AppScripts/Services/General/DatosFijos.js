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

	this.ConsultarTipoCotizanteEmpleado = function () {
	    return $http.get(sessionStorage.getItem("RutaServicios") + '/api/DatosFijos/ConsultarTipoCotizanteEmpleado/').then(function (response) {
	        return response.data;
	    }, function (response) {
	        ErrorGeneral(response.data);
	        return $q.reject(response.data);
	    });
	}

});