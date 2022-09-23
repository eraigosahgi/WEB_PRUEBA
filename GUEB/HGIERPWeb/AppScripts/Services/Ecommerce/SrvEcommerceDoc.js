app.config(function ($httpProvider) {
	$httpProvider.interceptors.push(myInterceptorToken);
})
app.service('SrvEcommerceDoc', function ($http, $location, $q) {

	this.Obtener = function (IdSeguridad) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/EcommerceDoc/Obtener?IdSeguridad=' + IdSeguridad, method: 'Get' }).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	this.ObtenerDetallePedido = function (IdPedido) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/EcommerceDoc/ObtenerDetallePedido?id_pedido=' + IdPedido, method: 'Get' }).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	this.ConsultarConEntrega = function (fecha_inicial, fecha_final, tipo_entrega, estado_compra, numero_documento, id_comprador, contiene_entrega) {
		return $http({
			url: sessionStorage.getItem("RutaServicios") + '/api/EcommerceDoc/ConsultarConEntrega?fecha_inicial=' + fecha_inicial + '&fecha_final=' + fecha_final + '&tipo_entrega=' + tipo_entrega
				+ '&estado_compra=' + estado_compra + '&numero_documento=' + numero_documento + '&id_comprador=' + id_comprador + '&contiene_entrega=' + contiene_entrega, method: 'Get'
		}).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	//Guardar
	this.Guardar = function (EcommerceDoc) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/EcommerceDoc/Insertar/', data: EcommerceDoc, method: 'Post' }).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	//Actualizar
	this.Actualizar = function (EcommerceDoc) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/EcommerceDoc/Actualizar/', data: EcommerceDoc, method: 'Put' }).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	this.PagoDirecto = function (EcommerceDoc) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/EcommerceDoc/PagoDirecto/', data: EcommerceDoc, method: 'Post' }).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	this.ConfirmarCompra = function (id_seguridad) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/EcommerceDoc/ConfirmarCompra?id_seguridad=' + id_seguridad, method: 'Post' }).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	this.IniciarPago = function (id_seguridad, tipo_entrega) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/EcommerceDoc/IniciarPago?id_seguridad=' + id_seguridad + '&tipo_entrega=' + tipo_entrega, method: 'Put' }).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	this.VerificarPagoPS = function (GuidEcommerceDoc) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/EcommerceDoc/VerificarPagoPS?GuidEcommerceDoc=' + GuidEcommerceDoc, method: 'Post' }).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}


	this.RecalcularListaSeleccion = function (datos) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/EcommerceDoc/RecalcularListaSeleccion', data: datos, method: 'Post' }).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	this.ObtenerDocumentoComprador = function (id_comprador, estado) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/EcommerceDoc/ObtenerDocumentoComprador?id_comprador=' + id_comprador + '&estado=' + estado, method: 'Get' }).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	this.CancelarPedido = function (id_seguridad) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/EcommerceDoc/CancelarPedido?id_seguridad=' + id_seguridad, method: 'Put' }).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	////Duplicar Comprobante
	//this.DuplicarComprobante = function (comprobante, documento_actual, comprobante_referencia, documento_referencia) {
	//	return $http.get(sessionStorage.getItem("RutaServicios") + '/api/ConDocumentos/DuplicarComprobante?comprobante=' + comprobante + '&documento_actual=' + documento_actual + '&comprobante_referencia=' + comprobante_referencia + '&documento_referencia=' + documento_referencia).then(function (response) {
	//		return response.data;
	//	}, function (response) {
	//		ErrorGeneral(response.data);
	//		return $q.reject(response.data);
	//	});
	//}

	////Editar  ConDocumentos
	//this.Editar = function (datos) {
	//	return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/ConDocumentos/Actualizar/', data: datos, method: 'Put' }).then(function (response) {
	//		return response.data;
	//	}, function (response) {
	//		ErrorGeneral(response.data);
	//		return $q.reject(response.data);
	//	});
	//}

	////Eliminar ConDocumentos
	//this.Eliminar = function (IdSeguridadDoc) {
	//	return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/ConDocumentos/Eliminar?doc_idSeguridad=' + IdSeguridadDoc, method: 'DELETE' }).then(function (response) {
	//		return response.data;
	//	}, function (response) {
	//		ErrorGeneral(response.data);
	//		return $q.reject(response.data);
	//	});
	//}



});