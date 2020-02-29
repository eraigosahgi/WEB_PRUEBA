
var AppSrvTarifasRetencion = angular.module('AppSrvTarifasRetenciones', ['dx'])
.config(function ($httpProvider) {
	$httpProvider.interceptors.push(myInterceptorToken);
})
.service('SrvTarifasRetenciones', function ($http, $location, $q) {

	//Obtiene todo con permiso
	this.Obtener = function () {
		return $http.get(sessionStorage.getItem("RutaServicios") + '/api/TarifasRetencion/Consultar').then(function (response) {
			return response.data;
		}, function (response) {
			DevExpress.ui.notify(response.data, 'error', 3000);
			return $q.reject(response.data);
		});
	}

	//Obtiene todo sin permiso
	this.ObtenerSinPermiso = function () {
		return $http.get(sessionStorage.getItem("RutaServicios") + '/api/TarifasRetencion/Consultar?valida_permiso=false').then(function (response) {
			return response.data;
		}, function (response) {
			DevExpress.ui.notify(response.data, 'error', 3000);
			return $q.reject(response.data);
		});
	}

	//Obtiene la información por código
	this.ObtenerPorCodigo = function (codigo) {
		return $http.get(sessionStorage.getItem("RutaServicios") + '/api/TarifasRetencion/ConsultarPorCodigo?codigo=' + codigo).then(function (response) {
			return response.data;
		}, function (response) {
			DevExpress.ui.notify(response.data, 'error', 3000);
			return $q.reject(response.data);
		});
	}


	//Insertar
	this.Guardar = function (datos) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/TarifasRetencion/Insertar/', data: datos, method: 'Post' }).then(function (response) {
			//DevExpress.ui.notify("Unidad Creada con exito", 'success', 3000);
			return response.data;
		}, function (response) {
			DevExpress.ui.notify(response.data, 'error', 3000);
			return $q.reject(response.data);
		});
	}

	this.Editar = function (datos, codigo) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/TarifasRetencion/Actualizar?codigo=' + codigo, data: datos, method: 'Put' }).then(function (response) {
			//DevExpress.ui.notify("Unidad Actualizada con exito", 'success', 3000);
			return response.data;
		}, function (response) {
			DevExpress.ui.notify(response.data, 'error', 3000);
			return $q.reject(response.data);
		});
	}

	//Eliminar Unidad
	this.Eliminar = function (codigo) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/TarifasRetencion/Eliminar?codigo=' + codigo, method: 'DELETE' }).then(function (response) {
			//DevExpress.ui.notify("Unidad Eliminada con exito", 'success', 3000);
			return response.data;
		}, function (response) {
			DevExpress.ui.notify(response.data, 'error', 3000);
			return $q.reject(response.data);
		});
	}

});