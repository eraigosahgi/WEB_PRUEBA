var AppSrvCalendario = angular.module('AppSrvCalendario', ['dx'])
.config(function ($httpProvider) {
	$httpProvider.interceptors.push(myInterceptorToken);
})
.service('SrvCalendario', function ($http, $location, $q) {

	this.Consultar = function (anyo) {
		return $http.get(sessionStorage.getItem("RutaServicios") + '/api/CalendarioAdmin/Consultar?anyo=' + anyo).then(function (response) {
			return response.data;
		}, function (response) {
			DevExpress.ui.notify(response.data, 'error', 3000);
			return $q.reject(response.data);
		});
	}

	//Ontener todas las CalendarioAdmin
	this.ConsultarSinPermiso = function (anyo) {
		return $http.get(sessionStorage.getItem("RutaServicios") + '/api/CalendarioAdmin/Consultar?anyo=' + anyo + '&valida_permiso=false').then(function (response) {
			return response.data;
		}, function (response) {
			DevExpress.ui.notify(response.data, 'error', 3000);
			return $q.reject(response.data);
		});
	}

	this.ConsultarPorCodigos = function (anyo, periodo) {
		return $http.get(sessionStorage.getItem("RutaServicios") + '/api/ConsultarPorCodigos/Consultar?anyo=' + anyo + '&periodo=' + periodo).then(function (response) {
			return response.data;
		}, function (response) {
			DevExpress.ui.notify(response.data, 'error', 3000);
			return $q.reject(response.data);
		});
	}

	//Insertar
	this.Guardar = function (datos) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/CalendarioAdmin/Insertar/', data: datos, method: 'Post' }).then(function (response) {
			return response.data;
		}, function (response) {
			DevExpress.ui.notify(response.data, 'error', 3000);
			return $q.reject(response.data);
		});
	}

	//Editar
	this.Editar = function (datos, anyo, periodo) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/CalendarioAdmin/Actualizar?anyo=' + anyo + '&periodo=' + periodo, data: datos, method: 'Put' }).then(function (response) {
			return response.data;
		}, function (response) {
			DevExpress.ui.notify(response.data, 'error', 3000);
			return $q.reject(response.data);
		});
	}

	//Eliminar
	this.Eliminar = function (IntAno, IntPeriodo) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/CalendarioAdmin/Eliminar?IntAno=' + IntAno + '&IntPeriodo=' + IntPeriodo, method: 'DELETE' }).then(function (response) {
			return response.data;
		}, function (response) {
			DevExpress.ui.notify(response.data, 'error', 3000);
			return $q.reject(response.data);
		});
	}

	/********************* CALENDARIO ESTADO *********************/


	this.ConsultarEstado = function (anyo, periodo, empresa) {
		return $http.get(sessionStorage.getItem("RutaServicios") + '/api/CalendarioEstado/Consultar?anyo=' + anyo + '&periodo=' + periodo + '&empresa=' + empresa).then(function (response) {
			return response.data;
		}, function (response) {
			DevExpress.ui.notify(response.data, 'error', 3000);
			return $q.reject(response.data);
		});
	}

	//Editar
	this.CerrarCalendario = function (datos) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/CalendarioEstado/CerrarCalendario', data: datos, method: 'Put' }).then(function (response) {
			return response.data;
		}, function (response) {
			DevExpress.ui.notify(response.data, 'error', 3000);
			return $q.reject(response.data);
		});
	}



});