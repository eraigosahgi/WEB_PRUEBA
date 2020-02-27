var AppSrvMonedas = angular.module('AppSrvMonedas', ['dx'])
.config(function ($httpProvider) {
	$httpProvider.interceptors.push(myInterceptorToken);
})
.service('SrvMonedas', function ($http, $location, $q) {

	//Obtener todo
	this.Obtener = function () {
		return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Monedas/Consultar').then(function (response) {
			return response.data;
		}, function (response) {
			DevExpress.ui.notify(response.data, 'error', 3000);
			return $q.reject(response.data);
		});
	}

	//Obtener todo
	this.ObtenerSinPermiso = function () {
		return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Monedas/Consultar?valida_permiso=false').then(function (response) {
			return response.data;
		}, function (response) {
			DevExpress.ui.notify(response.data, 'error', 3000);
			return $q.reject(response.data);
		});
	}

	//Obtener lista ISO
	this.ConsultarISO = function () {
		return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Monedas/ConsultarISO').then(function (response) {
			return response.data;
		}, function (response) {
			DevExpress.ui.notify(response.data, 'error', 3000);
			return $q.reject(response.data);
		});
	}

	//Insertar
	this.Guardar = function (datos) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/Monedas/Insertar/', data: datos, method: 'Post' }).then(function (response) {			
			return response.data;
		}, function (response) {
			DevExpress.ui.notify(response.data, 'error', 3000);
			return $q.reject(response.data);
		});
	}

	//Actualizar
	this.Editar = function (datos, codigo) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/Monedas/Actualizar?codigo=' + codigo, data: datos, method: 'Put' }).then(function (response) {			
			return response.data;
		}, function (response) {
			DevExpress.ui.notify(response.data, 'error', 3000);
			return $q.reject(response.data);
		});
	}

	//Eliminar
	this.Eliminar = function (datos) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/Monedas/Eliminar?codigo=' + datos, method: 'DELETE' }).then(function (response) {			
			return response.data;
		}, function (response) {
			DevExpress.ui.notify(response.data, 'error', 3000);
			return $q.reject(response.data);
		});
	}

	//*******************************************************************************************************************
	this.EditarCambioMoneda = function (fecha_cambio,datos) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/CambioMonedas/Actualizar?fecha_cambio=' + fecha_cambio, data: datos, method: 'Put' }).then(function (response) {			
			return response.data;
		}, function (response) {
			DevExpress.ui.notify(response.data, 'error', 3000);
			return $q.reject(response.data);
		});
	}

	//Insertar
	this.GuardarCambioMoneda = function (datos) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/CambioMonedas/Insertar/', data: datos, method: 'Post' }).then(function (response) {			
			return response.data;
		}, function (response) {
			DevExpress.ui.notify(response.data, 'error', 3000);
			return $q.reject(response.data);
		});
	}

	//Eliminar
	this.EliminarCambioMoneda = function (fecha_cambio,moneda) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/CambioMonedas/Eliminar?fecha_cambio=' + fecha_cambio + '&moneda=' + moneda, method: 'DELETE' }).then(function (response) {
			return response.data;
		}, function (response) {
			DevExpress.ui.notify(response.data, 'error', 3000);
			return $q.reject(response.data);
		});
	}

});