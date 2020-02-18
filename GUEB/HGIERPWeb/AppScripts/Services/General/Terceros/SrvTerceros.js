var AppSrvTerceros = angular.module('AppSrvTerceros', ['dx'])
.config(function ($httpProvider) {
	$httpProvider.interceptors.push(myInterceptorToken);
})
.service('SrvTerceros', function ($http, $location, $q) {

	//Ontener todos los Terceros
	this.Obtener = function () {
		return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Terceros/Consultar').then(function (response) {
			return response.data;
		}, function (response) {
			DevExpress.ui.notify(response.data, 'error', 3000);
			return $q.reject(response.data);
		});
	}

	//Obtener Con Paginacion
	this.ObtenerConPaginacion = function (desde, hasta) {
		return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Terceros/ConsultarConPaginacion?desde=' + desde + '&hasta=' + hasta).then(function (response) {
			return response.data;
		}, function (response) {
			DevExpress.ui.notify(response.data, 'error', 3000);
			return $q.reject(response.data);
		});
	}

	//Ontener todos los Terceros sin permisos
	this.ObtenerSinPermiso = function () {
		return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Terceros/Consultar?valida_permiso=false').then(function (response) {
			return response.data;
		}, function (response) {
			DevExpress.ui.notify(response.data, 'error', 3000);
			return $q.reject(response.data);
		});
	}

	//Guardar Tercero
	this.Guardar = function (datos) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/Terceros/Insertar/', data: datos, method: 'Post' }).then(function (response) {
			DevExpress.ui.notify("Tercero Creado con exito", 'success', 3000);
			return response.data;
		}, function (response) {
			DevExpress.ui.notify(response.data, 'error', 3000);
			return $q.reject(response.data);
		});
	}

	//Editar  Tercero
	this.Editar = function (datos, unidad) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/Terceros/Actualizar?Unidad=' + unidad, data: datos, method: 'Put' }).then(function (response) {
			DevExpress.ui.notify("Tercero Actualizado con exito", 'success', 3000);
			return response.data;
		}, function (response) {
			DevExpress.ui.notify(response.data, 'error', 3000);
			return $q.reject(response.data);
		});
	}

	//Eliminar Tercero
	this.Eliminar = function (datos) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/Terceros/Eliminar?codigo_identificacion=' + datos, method: 'DELETE' }).then(function (response) {
			DevExpress.ui.notify("Tercero Eliminado con exito", 'success', 3000);
			return response.data;
		}, function (response) {
			DevExpress.ui.notify(response.data, 'error', 3000);
			return $q.reject(response.data);
		});
	}


	//Obtener Dv
	this.ObtenerDv = function (datos) {
		return $http.get(sessionStorage.getItem("RutaServicios") + 'api/Terceros/CalcularDv?codigo_identificacion=' + datos).then(function (response) {
			return response.data;
		}, function (response) {
			DevExpress.ui.notify(response.data, 'error', 3000);
			return $q.reject(response.data);
		});
	}






});