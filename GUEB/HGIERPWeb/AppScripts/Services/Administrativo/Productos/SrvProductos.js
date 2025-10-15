var AppSrvProductos = angular.module('AppSrvProductos', ['dx'])
.config(function ($httpProvider) {
    $httpProvider.interceptors.push(myInterceptorToken);
})
.service('SrvProductos', function ($http, $location, $q) {

    //Metodos para obtener permisos del usuario autenticado
    this.ObtenerPermisos = function () {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Productos/ObtenerPermisos').then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }
    //Obtener 
    this.ObtenerPorId = function (codigo_producto) {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Productos/ConsultarPorId?codigo_producto=' + codigo_producto).then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    this.ConsultaProductosGeneral = function (codigo_producto, muestraImagen, puedeVerExistTotal, noMuestraBodega, listaPrecio) {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Productos/ConsultaProductosGeneral?codigo_producto=' + codigo_producto + '&muestraImagen=' + muestraImagen + '&puedeVerExistTotal=' + puedeVerExistTotal + '&noMuestraBodega=' + noMuestraBodega + '&listaPrecio=' + listaPrecio).then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    this.ConsultaProductosConCampos = function (bodega) {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Productos/ConsultarListaConCampos?bodega=' + bodega).then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    //Obtener 
    this.ConsultarExistencia = function (codigo_producto, transaccion, bodega) {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Productos/ConsultarExistenciaAdmin?codigo_producto=' + codigo_producto + '&transaccion=' + transaccion + '&bodega=' + bodega).then(function (response) {
            return response.data;
            imagen_de_carga = true;
        }, function (response) {
            imagen_de_carga = true;
            if (response.data != "Producto no maneja kardex") {
                ErrorGeneral(response.data);
                return $q.reject(response.data);
            }
        });
    }

    this.ConsultarExistenciaxlotes = function (codigo_producto, transaccion, bodega, lote, talla, color) {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Productos/ConsultarExistenciaAdmin?codigo_producto=' + codigo_producto + '&transaccion=' + transaccion + '&bodega=' + bodega + '&lote=' + lote + '&talla=' + talla + '&color=' + color + '&Pxlotes=1').then(function (response) {
            return response.data;
            imagen_de_carga = true;
        }, function (response) {
            imagen_de_carga = true;
            if (response.data != "Producto no maneja kardex") {
                ErrorGeneral(response.data);
                return $q.reject(response.data);
            }
        });
    }
    //
    this.ConsultarCosto = function (codigo_producto, bodega, lote) {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Productos/ConsultarCosto?producto=' + codigo_producto + '&bodega=' + bodega + '&lote=' + lote).then(function (response) {
            return response.data;
            imagen_de_carga = true;
        }, function (response) {
            imagen_de_carga = true;
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    this.ConsultarImagenPresentacion = function (codigo_producto) {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Productos/ConsultarImagenPresentacion?producto=' + codigo_producto).then(function (response) {
            return response.data;
            imagen_de_carga = true;
        }, function (response) {
            imagen_de_carga = true;
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    //Obtener Saldos
    this.ObtenerSaldos = function (id_producto) {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Productos/ConsultarSaldos?id_producto=' + id_producto + '&valida_permiso=false').then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    //Obtener Entradas
    this.ObtenerEntradas = function (id_producto) {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Productos/ConsultarEntradas?id_producto=' + id_producto).then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    //Obtener Salidas
    this.ObtenerSalidas = function (id_producto) {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Productos/ConsultarSalidas?id_producto=' + id_producto).then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    //Obtener todos los Productos
    this.Obtener = function () {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Productos/Consultar').then(function (response) {
            return response.data;
        }, function (response) {
            rrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }
    //Obtener Con Paginacion
    this.ObtenerConPaginacion = function (desde, hasta) {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Productos/ConsultarConPaginacion?desde=' + desde + '&hasta=' + hasta).then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    //Obtener todos los Productos sin permisos
    this.ObtenerSinPermiso = function () {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Productos/Consultar?valida_permiso=false').then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    //Obtiene los productos que seleccionaron kardex

    this.ConsultarProductoKardex = function (bodega, cantidad) {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Productos/ConsultarProductoKardex?bodega=' + bodega + "&cantidad=" + cantidad).then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }
    //


    this.ObtenerEcommerce = function (id_comprador, codigo_producto, codigo_categoria, codigo_parametro1, ip_imagenes, cantidad_registros, cantidad_omision, filtra_precios,
	menor_precio, mayor_precio, tipo_filtro, texto_filtro, orden_datos, precio_tercero, descripcion_url_ecomerce) {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Productos/ConsultarEcommerce?id_comprador=' + id_comprador + '&codigo_producto=' + codigo_producto + '&codigo_categoria=' + codigo_categoria
	+ '&codigo_parametro1=' + codigo_parametro1 + '&ip_imagenes=' + ip_imagenes + '&cantidad_registros=' + cantidad_registros + '&cantidad_omision=' + cantidad_omision + '&filtra_precios=' + filtra_precios
	+ '&menor_precio=' + menor_precio + '&mayor_precio=' + mayor_precio + '&tipo_filtro=' + tipo_filtro
	+ '&texto_filtro=' + texto_filtro + '&orden_datos=' + orden_datos + '&precio_tercero=' + precio_tercero + '&descripcion_url_ecomerce=' + descripcion_url_ecomerce).then(function (response) {
	    return response.data;
	}, function (response) {
	    ErrorGeneral(response.data);
	    return $q.reject(response.data);
	});
    }

    this.ValidarCantProductoEcommerce = function (objeto) {
        return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/Productos/ValidarCantProductoEcommerce/', data: objeto, method: 'Post' }).then(function (response) {
            return response.data;
        }, function (response) {
            var result = (response.data == null) ? "No fue posible establecer conexión con el sitio " + sessionStorage.getItem("RutaServicios") + ".<br>Esto puede deberse a un problema con el servidor o con su conexión a Internet.<br>Por favor, intente nuevamente o verifique la conexión." : response.data;
            return $q.reject(result);
        });
    };

    this.ValidarListaEcommerce = function (objeto) {
        return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/Productos/ValidarListaEcommerce/', data: objeto, method: 'Post' }).then(function (response) {
            return response.data;
        }, function (response) {
            var result = (response.data == null) ? "No fue posible establecer conexión con el sitio " + sessionStorage.getItem("RutaServicios") + ".<br>Esto puede deberse a un problema con el servidor o con su conexión a Internet.<br>Por favor, intente nuevamente o verifique la conexión." : response.data;
            return $q.reject(result);
        });
    };

    //Guardar Producto
    this.Guardar = function (datos) {
        return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/Productos/Insertar/', data: datos, method: 'Post' }).then(function (response) {
            //DevExpress.ui.notify("Producto Creado con exito", 'success', 3000);
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    //Editar  Producto
    this.Editar = function (datos) {
        return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/Productos/Actualizar', data: datos, method: 'Put' }).then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    //Eliminar Producto
    this.Eliminar = function (datos) {
        return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/Productos/Eliminar?codigo_producto=' + datos, method: 'DELETE' }).then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }


    //Eliminar Imagen Presentación
    this.EliminarImagenPresentacion = function (codigo) {
        return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/Productos/EliminarImagenPresentacion?codigo_producto=' + codigo, method: 'DELETE' }).then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    //Obtener todos los Productos sin permisos
    this.ObtenerPorLista = function (identificacion_tercero, bodega, transaccion) {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Productos/ConsultarPorListaP?identificacion_tercero=' + identificacion_tercero + "&bodega=" + bodega + "&transaccion=" + transaccion + "&codigo_producto=*" + "&vinculado=0").then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }


    //GetProductoItem
    this.ConsultarProductoItem = function (item, tercero) {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Productos/ConsultarProductoItem?item=' + item + '&tercero=' + tercero).then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    //Obtener Precio de lista
    this.ObtenerPrecioLista = function (item, lista) {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Productos/ConsultarPrecioLista?item=' + item + '&lista=' + lista).then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

    //Obtener valor unitario
    this.ObtenerValorUnitario = function (bodega, tercero, vinculado, producto, lote, talla, color, cantidad, fecha, transaccion) {
    	return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Productos/ConsultarValorUnitario?bodega=' + bodega + '&tercero=' + tercero + '&vinculado=' + vinculado + '&producto=' + producto + '&lote=' + lote + '&talla=' + talla + '&color=' + color + '&cantidad=' + cantidad + '&fecha=' + fecha + '&transaccion=' + transaccion).then(function (response) {
    		return response.data;
    		imagen_de_carga = true;
    	}, function (response) {
    		imagen_de_carga = true;
    		ErrorGeneral(response.data);
    		return $q.reject(response.data);
    	});
    }

	this.ObtenerPorcentajeDescuento = function (tercero, vinculado, producto, transaccion, descuento_doc, descuento_detalle, bodega) {
    	return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Productos/ConsultarPorcentajeDescuento?tercero=' + tercero + '&vinculado=' + vinculado + '&producto=' + producto + '&transaccion=' + transaccion + '&descuento_doc=' + descuento_doc + '&descuento_detalle=' + descuento_detalle + '&bodega=' + bodega).then(function (response) {
            return response.data;
            imagen_de_carga = true;
        }, function (response) {
            imagen_de_carga = true;
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

		this.ValidaDescuentoMaximo = function (valida_descuento, porcentaje, tercero, producto, lote, transaccion) {
    	return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Productos/ConsultarValidaDescuentoMaximo?valida_descuento=' + valida_descuento + '&porcentaje=' + porcentaje + '&tercero=' + tercero + '&producto=' + producto + '&lote=' + lote + '&transaccion=' + transaccion).then(function (response) {
            return response.data;
            imagen_de_carga = true;
        }, function (response) {
            imagen_de_carga = true;
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }


});