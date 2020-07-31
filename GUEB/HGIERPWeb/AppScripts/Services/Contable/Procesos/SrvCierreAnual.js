app.config(function ($httpProvider) {
	$httpProvider.interceptors.push(myInterceptorToken);
})
app.service('SrvCierreAnual', function ($http, $location, $q) {


	//Ontener todo
	this.Obtener = function () {
		return $http.get(sessionStorage.getItem("RutaServicios") + '/api/CierreAnual/Consultar').then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}


	this.ObtenerPorGrupo = function (grupo) {
		return $http.get(sessionStorage.getItem("RutaServicios") + '/api/CierreAnual/ConsultarPorGrupo?grupo=' + grupo).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	//Ontener todo
	this.ObtenerSinPermiso = function () {
		return $http.get(sessionStorage.getItem("RutaServicios") + '/api/CierreAnual/Consultar?valida_permiso=false').then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	//Obtiene por ID de seguridad
	this.ObtenerPorIdSeguridad = function (IdSeguridad) {
		return $http.get(sessionStorage.getItem("RutaServicios") + '/api/CierreAnual/ConsultarPorIdSeguridad?IdSeguridad=' + IdSeguridad).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	//Insertar
	this.Guardar = function (datos) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/CierreAnual/Insertar/', data: datos, method: 'Post' }).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	//Actualizar
	this.Editar = function (datos) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/CierreAnual/Actualizar/', data: datos, method: 'Put' }).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	//Eliminar
	this.Eliminar = function (datos) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/CierreAnual/Eliminar?IdSeguridad=' + datos, method: 'DELETE' }).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	//Cierre Anual
	this.CierreAnual = function (grupo, comprobante, documento, fecha, detalle, tercero, detalle_descripcion) {		
		return $http.get(sessionStorage.getItem("RutaServicios") + '/api/CierreAnual/Cierre?grupo=' + grupo + '&comprobante=' + comprobante + '&documento=' + documento + '&fecha=' + fecha + '&detalle=' + detalle + '&tercero=' + tercero + '&detalle_descripcion=' + detalle_descripcion).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

});