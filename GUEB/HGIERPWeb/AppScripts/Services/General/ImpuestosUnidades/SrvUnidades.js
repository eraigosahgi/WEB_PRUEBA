var AppSrvUnidades = angular.module('AppSrvUnidades', ['dx'])
.config(function ($httpProvider) {
	$httpProvider.interceptors.push(myInterceptorToken);
})
.service('SrvUnidades', function ($http, $location, $q) {

	//Ontener todas las unidades
	this.Obtener = function () {
		return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Unidades/Consultar').then(function (response) {
			return response.data;
		}, function (response) {
			DevExpress.ui.notify(response.data, 'error', 3000);
			return $q.reject(response.data);
		});
	}

	//Ontener todas las unidades
	this.ObtenerSinPermiso = function () {
		return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Unidades/Consultar?valida_permiso=false').then(function (response) {
			return response.data;
		}, function (response) {
			DevExpress.ui.notify(response.data, 'error', 3000);
			return $q.reject(response.data);
		});
	}

	//Guardar Unidad
	this.Guardar = function (datos) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/Unidades/Insertar/', data: datos, method: 'Post' }).then(function (response) {
			//DevExpress.ui.notify("Unidad Creada con exito", 'success', 3000);
			return response.data;
		}, function (response) {
			DevExpress.ui.notify(response.data, 'error', 3000);
			return $q.reject(response.data);
		});
	}

	this.Editar = function (datos,unidad) {		
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/Unidades/Actualizar?Unidad=' + unidad, data: datos, method: 'Put' }).then(function (response) {
			//DevExpress.ui.notify("Unidad Actualizada con exito", 'success', 3000);
			return response.data;
		}, function (response) {
			DevExpress.ui.notify(response.data, 'error', 3000);
			return $q.reject(response.data);
		});
	}

	//request.Headers.Add("NITProveedor:" + NITProveedor);

	//Eliminar Unidad
	this.Eliminar = function (datos) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/Unidades/Eliminar?StrIdUnidad=' + datos, method: 'DELETE' }).then(function (response) {
			//DevExpress.ui.notify("Unidad Eliminada con exito", 'success', 3000);
			return response.data;
		}, function (response) {
			DevExpress.ui.notify(response.data, 'error', 3000);
			return $q.reject(response.data);
		});
	}
	
});