var AppSrvProductos = angular.module('AppSrvProductos', ['dx'])
.config(function ($httpProvider) {
	$httpProvider.interceptors.push(myInterceptorToken);
})
.service('SrvProductos', function ($http, $location, $q) {

	//Obtener todos los Productos
	this.Obtener = function () {
		return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Productos/Consultar').then(function (response) {
			return response.data;
		}, function (response) {
			DevExpress.ui.notify(response.data, 'error', 3000);
			return $q.reject(response.data);
		});
	}
	//Obtener Con Paginacion
	this.ObtenerConPaginacion = function (desde,hasta) {
		return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Productos/ConsultarConPaginacion?desde=' + desde + '&hasta=' + hasta).then(function (response) {
			return response.data;
		}, function (response) {
			DevExpress.ui.notify(response.data, 'error', 3000);
			return $q.reject(response.data);
		});
	}

	//Ontener todos los Productos sin permisos
	this.ObtenerSinPermiso = function () {
		return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Productos/Consultar?valida_permiso=false').then(function (response) {
			return response.data;
		}, function (response) {
			DevExpress.ui.notify(response.data, 'error', 3000);
			return $q.reject(response.data);
		});
	}

	//Guardar Producto
	this.Guardar = function (datos) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/Productos/Insertar/', data: datos, method: 'Post' }).then(function (response) {
			//DevExpress.ui.notify("Producto Creado con exito", 'success', 3000);
			return response.data;
		}, function (response) {
			DevExpress.ui.notify(response.data, 'error', 3000);
			return $q.reject(response.data);
		});
	}

	//Editar  Producto
	this.Editar = function (datos) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/Productos/Actualizar' , data: datos, method: 'Put' }).then(function (response) {
			//DevExpress.ui.notify("Producto Actualizado con exito", 'success', 3000);
			return response.data;
		}, function (response) {
			DevExpress.ui.notify(response.data, 'error', 3000);
			return $q.reject(response.data);
		});
	}
	
	//Eliminar Producto
	this.Eliminar = function (datos) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/Productos/Eliminar?codigo_producto=' + datos, method: 'DELETE' }).then(function (response) {
			//DevExpress.ui.notify("Producto Eliminado con exito", 'success', 3000);
			return response.data;
		}, function (response) {
			DevExpress.ui.notify(response.data, 'error', 3000);
			return $q.reject(response.data);
		});
	}

});