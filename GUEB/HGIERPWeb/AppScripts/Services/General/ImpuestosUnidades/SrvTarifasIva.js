var AppSrvUnidades = angular.module('AppSrvTarifasIva', ['dx'])
.config(function ($httpProvider) {
	$httpProvider.interceptors.push(myInterceptorToken);
})
.service('SrvTarifasIva', function ($http, $location, $q) {

	// Obtener todo
	this.Obtener = function () {
		return $http.get(sessionStorage.getItem("RutaServicios") + '/api/TarifasIva/Consultar').then(function (response) {
			return response.data;
		}, function (response) {
			DevExpress.ui.notify(response.data, 'error', 3000);
			return $q.reject(response.data);
		});
	}

	// Obtener todo
	this.ObtenerSinPermiso = function () {
		return $http.get(sessionStorage.getItem("RutaServicios") + '/api/TarifasIva/Consultar?valida_permiso=false').then(function (response) {
			return response.data;
		}, function (response) {
			DevExpress.ui.notify(response.data, 'error', 3000);
			return $q.reject(response.data);
		});
	}

	// Insertar
	this.Guardar = function (datos) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/TarifasIva/Insertar/', data: datos, method: 'Post' }).then(function (response) {
			DevExpress.ui.notify("Tarifa de IVA creada con éxito", 'success', 3000);
			return response.data;
		}, function (response) {
			DevExpress.ui.notify(response.data, 'error', 3000);
			return $q.reject(response.data);
		});
	}

	// Actualizar
	this.Editar = function (datos, codigo) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/TarifasIva/Actualizar?codigo=' + codigo, data: datos, method: 'Put' }).then(function (response) {
			DevExpress.ui.notify("Tarifa de IVA actualizada con éxito", 'success', 3000);
			return response.data;
		}, function (response) {
			DevExpress.ui.notify(response.data, 'error', 3000);
			return $q.reject(response.data);
		});
	}

	// Eliminar
	this.Eliminar = function (datos) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/TarifasIva/Eliminar?codigo=' + datos, method: 'DELETE' }).then(function (response) {
			DevExpress.ui.notify("Tarifa de IVA eliminada con éxito", 'success', 3000);
			return response.data;
		}, function (response) {
			DevExpress.ui.notify(response.data, 'error', 3000);
			return $q.reject(response.data);
		});
	}

});