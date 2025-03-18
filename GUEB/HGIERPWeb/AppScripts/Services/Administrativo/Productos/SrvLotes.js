app.config(function ($httpProvider) {
	$httpProvider.interceptors.push(myInterceptorToken);
})
app.service('SrvLotes', function ($http, $location, $q) {

	this.Obtener = function () {
		return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Lotes/Consultar').then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	this.ObtenerPorProducto = function (codigo_producto) {
		return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Lotes/ConsultarPorProducto?codigo_producto=' + codigo_producto).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	this.ObtenerLoteVencimiento = function (codigo_producto, codigo_bodega, tipo_consulta) {
	    return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Lotes/ConsultarLoteVencimiento?codigo_producto=' + codigo_producto + '&codigo_bodega=' + codigo_bodega + '&tipo_consulta=' + tipo_consulta).then(function (response) {
	        return response.data;
	    }, function (response) {
	        ErrorGeneral(response.data);
	        return $q.reject(response.data);
	    });
	}

	this.ObtenerPorProductoDoc = function (codigo_producto) {
	    return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Lotes/ConsultarPorProductoDoc?codigo_producto=' + codigo_producto).then(function (response) {
	        return response.data;
	    }, function (response) {
	        ErrorGeneral(response.data);
	        return $q.reject(response.data);
	    });
	}

    this.ObtenerPorProductoLote = function (producto, lote) {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Lotes/ConsultarPorProductoLote?codigo_producto=' + producto + '&codigo_lote=' + lote).then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    this.ObtenerPorProductoLoteTalla = function (producto, lote, talla) {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Lotes/ConsultarPorProductoLoteTalla?codigo_producto=' + producto + '&codigo_lote=' + lote +  '&codigo_talla=' + talla).then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

	this.ObtenerLote = function (codigo_producto, codigo_lote, codigo_talla, codigo_color) {
		return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Lotes/ConsultarLote?codigo_producto=' + codigo_producto + '&codigo_lote=' + codigo_lote + '&codigo_talla=' + codigo_talla + '&codigo_color=' + codigo_color).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	this.PrecioLoteProducto = function (codigo_producto, codigo_lote, codigo_talla, codigo_color) {
		return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Lotes/PrecioLoteProducto?codigo_producto=' + codigo_producto + '&codigo_lote=' + codigo_lote + '&codigo_talla=' + codigo_talla + '&codigo_color=' + codigo_color).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	this.ObtenerExistencia = function (codigo_producto, codigo_lote) {
	    return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Lotes/ConsultarExistencia?codigo_producto=' + codigo_producto + '&codigo_lote=' + codigo_lote).then(function (response) {
	        return response.data;
	    }, function (response) {
	        ErrorGeneral(response.data);
	        return $q.reject(response.data);
	    });
	}

	this.ObtenerSaldosLotes = function (codigo_producto, codigo_bodega) {
	    return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Lotes/ConsultarSaldosLotes?codigo_producto=' + codigo_producto + '&codigo_bodega=' + codigo_bodega).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}
	
	this.ObtenerExistenciaTalla = function (codigo_producto, codigo_lote, codigo_talla) {
	    return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Lotes/ConsultarExistenciaTalla?codigo_producto=' + codigo_producto + '&codigo_lote=' + codigo_lote + '&codigo_talla=' + codigo_talla).then(function (response) {
	        return response.data;
	    }, function (response) {
	        ErrorGeneral(response.data);
	        return $q.reject(response.data);
	    });
	}

	this.ObtenerExistenciaColor = function (codigo_producto, codigo_lote, codigo_talla, codigo_color) {
	    return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Lotes/ConsultarExistenciaColor?codigo_producto=' + codigo_producto + '&codigo_lote=' + codigo_lote + '&codigo_talla=' + codigo_talla + '&codigo_color=' + codigo_color).then(function (response) {
	        return response.data;
	    }, function (response) {
	        ErrorGeneral(response.data);
	        return $q.reject(response.data);
	    });
	}

    //Insertar
	this.Guardar = function (datos) {
	    return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/Lotes/Insertar/', data: datos, method: 'Post' }).then(function (response) {
	        return response.data;
	    }, function (response) {
	        ErrorGeneral(response.data);
	        return $q.reject(response.data);
	    });
	}

});