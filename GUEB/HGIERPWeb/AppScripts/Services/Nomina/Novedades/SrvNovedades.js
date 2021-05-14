app.config(function ($httpProvider) {
	$httpProvider.interceptors.push(myInterceptorToken);
})
app.service('SrvNovedadesP', function ($http, $location, $q) {


	//Ontener todo
	this.Obtener = function () {
		return $http.get(sessionStorage.getItem("RutaServicios") + '/api/NovedadesP/Consultar').then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	this.ObtenerPorEmpleado = function (empleado, tipo) {
		return $http.get(sessionStorage.getItem("RutaServicios") + '/api/NovedadesP/ConsultarPorEmpleado?Empleado=' + empleado + '&tipo=' + tipo).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	this.ObtenerPorConcepto = function (concepto, tipo) {
		return $http.get(sessionStorage.getItem("RutaServicios") + '/api/NovedadesP/ConsultarPorConcepto?concepto=' + concepto + '&tipo=' + tipo).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}	

	//Ontener todo
	this.ObtenerSinPermiso = function () {
		return $http.get(sessionStorage.getItem("RutaServicios") + '/api/NovedadesP/Consultar?valida_permiso=false').then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	//Obtiene por ID de seguridad
	this.ObtenerPorIdSeguridad = function (IdSeguridad) {
		return $http.get(sessionStorage.getItem("RutaServicios") + '/api/NovedadesP/ConsultarPorIdSeguridad?IdSeguridad=' + IdSeguridad).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	//Insertar
	this.Guardar = function (tipo, datos) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/NovedadesP/Insertar?tipo=' + tipo, data: datos, method: 'Post' }).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	//Actualizar
	this.Editar = function (idseguridad, tipo, datos) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/NovedadesP/Actualizar?idseguridad=' + idseguridad + '&tipo=' + tipo, data: datos, method: 'Put' }).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	//Eliminar
	this.Eliminar = function (tipo, datos) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/NovedadesP/Eliminar?tipo=' + tipo + '&IdSeguridad=' + datos, method: 'DELETE' }).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	//Cierre Anual
	this.NovedadesP = function (grupo, comprobante, documento, fecha, detalle, tercero, detalle_descripcion) {
		return $http.get(sessionStorage.getItem("RutaServicios") + '/api/NovedadesP/Cierre?grupo=' + grupo + '&comprobante=' + comprobante + '&documento=' + documento + '&fecha=' + fecha + '&detalle=' + detalle + '&tercero=' + tercero + '&detalle_descripcion=' + detalle_descripcion).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

});