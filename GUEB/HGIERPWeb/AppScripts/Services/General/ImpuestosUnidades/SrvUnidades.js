var AppSrvUnidades = angular.module('AppSrvUnidades', ['dx'])
.config(function ($httpProvider) {
	$httpProvider.interceptors.push(Interceptor);
})
.service('SrvUnidades', function ($http, $location, $q) {

	//Ontener todas las unidades
	this.Obtener = function () {
		return $http.get(sessionStorage.getItem("RutaWApi") + '/api/Unidades/Obtener').then(function (response) {
			return response.data;
		}, function (response) {
			DevExpress.ui.notify(response.data, 'error', 3000);
			return $q.reject(response.data);
		});
	}

	//Guardar Unidad
	this.Guardar = function (datos) {
		return $http({ url: sessionStorage.getItem("RutaWApi") + '/api/Unidades/Guardar/', data: datos, method: 'Post' }).then(function (response) {
			DevExpress.ui.notify("Unidad Creada con exito", 'success', 3000);
			return response.data;
		}, function (response) {
			DevExpress.ui.notify(response.data, 'error', 3000);
			return $q.reject(response.data);
		});
	}

	//Editar Unidad
	//this.Editar = function (datos) {
	//	return $http({ url: sessionStorage.getItem("RutaWApi") + '/api/Unidades/Editar/', data: datos, method: 'Put' }).then(function (response) {
	//		DevExpress.ui.notify("Unidad Actualizada con exito", 'success', 3000);
	//		return response.data;
	//	}, function (response) {
	//		DevExpress.ui.notify(response.data, 'error', 3000);
	//		return $q.reject(response.data);
	//	});
	//}

	this.Editar = function (datos,unidad) {
		var headers="";
		headers.Authorization = 'Bearer 123456';
		return $http({ url: sessionStorage.getItem("RutaWApi") + '/api/Unidades/Editar?Unidad=' + unidad, data: datos, method: 'Put' }).then(function (response) {
			DevExpress.ui.notify("Unidad Actualizada con exito", 'success', 3000);
			return response.data;
		}, function (response) {
			DevExpress.ui.notify(response.data, 'error', 3000);
			return $q.reject(response.data);
		});
	}

	//request.Headers.Add("NITProveedor:" + NITProveedor);

	//Eliminar Unidad
	this.Eliminar = function (datos) {
		return $http({ url: sessionStorage.getItem("RutaWApi") + '/api/Unidades/Eliminar?StrIdUnidad=' + datos, method: 'DELETE' }).then(function (response) {
			DevExpress.ui.notify("Unidad Eliminada con exito", 'success', 3000);
			return response.data;
		}, function (response) {
			DevExpress.ui.notify(response.data, 'error', 3000);
			return $q.reject(response.data);
		});
	}
	
});