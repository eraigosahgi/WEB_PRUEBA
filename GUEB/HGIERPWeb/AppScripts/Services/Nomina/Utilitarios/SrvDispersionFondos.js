app.config(function ($httpProvider) {
	$httpProvider.interceptors.push(myInterceptorToken);
})
app.service('SrvDispersionFondos', function ($http, $location, $q) {

	// Consultar pagos de dispersión de fondos
	this.Obtener = function (objConsultarDispersionFondos) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/DispersionFondos/Consultar/', data: objConsultarDispersionFondos, method: 'Post' }).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	//Consulta la información actualregistrada en base de datos
	this.ObtenerTablaActual = function (origen, id_registro, codigo_banco) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/DispersionFondos/ConsultarTablaActual?origen=' + origen + '&id_registro=' + id_registro + '&codigo_banco=' + codigo_banco, method: 'Get' }).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}


	this.GetPagoDocI = function (PTransaccion, PFecha) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/DispersionFondos/GetPagoDocI?PTransaccion=' + PTransaccion + '&PFecha=' + PFecha, method: 'Get' }).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	this.GetPagoDocF = function (PTransaccion, PFecha) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/DispersionFondos/GetPagoDocF?PTransaccion=' + PTransaccion + '&PFecha=' + PFecha, method: 'Get' }).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}


	// Insertar pago de la dispersión de fondos
	this.Insertar = function (objPagoNuevo) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/DispersionFondos/Insertar', data: objPagoNuevo, method: 'Post' }).then(function (response) {
			//DevExpress.ui.notify("Producto Creado con exito", 'success', 3000);
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	// Actualizar pago de la dispersión de fondos
	this.Actualizar = function (intIdPago, objDatosPago) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/DispersionFondos/Actualizar?intIdPago=' + intIdPago, data: objDatosPago, method: 'Put' }).then(function (response) {
			//DevExpress.ui.notify("Pago actualizado", 'success', 3000);
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	// Eliminar pago de la dispersión de fondos
	this.Eliminar = function (intIdPago) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/DispersionFondos/Eliminar?intIdPago=' + intIdPago, method: 'DELETE' }).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	this.EliminarCodigos = function (lista_codigos) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/DispersionFondos/EliminarCodigos', data: lista_codigos, method: 'Put' }).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	// Generar archivo plano
	this.GenerarArchivoPlano = function (objDatosArchivoPlano) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/DispersionFondos/GenerarArchivoPlano', data: objDatosArchivoPlano, method: 'Post' }).then(function (response) {
			//DevExpress.ui.notify("Producto Creado con exito", 'success', 3000);
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}


	this.EnvioMails = function (ObjEnvioMails) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/DispersionFondos/EnvioMails', data: ObjEnvioMails, method: 'Post' }).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}


	this.GestionarAnexo = function (ObjAnexo) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/DispersionFondos/GestionarAnexo', data: ObjAnexo, method: 'Post' }).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

});