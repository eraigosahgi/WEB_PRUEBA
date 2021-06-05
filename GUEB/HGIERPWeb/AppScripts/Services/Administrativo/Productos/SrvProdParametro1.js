
app.config(function ($httpProvider) {
	$httpProvider.interceptors.push(myInterceptorToken);
})
app.service('SrvProdParametro1', function ($http, $location, $q) {

	//Obtener todos los ProdParametro1
	this.Obtener = function () {
		return $http.get(sessionStorage.getItem("RutaServicios") + '/api/ProdParametro1/Consultar').then(function (response) {
			return response.data;
		}, function (response) {
			rrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	//Ontener todos los ProdParametro1 sin permisos
	this.ObtenerSinPermiso = function () {
		return $http.get(sessionStorage.getItem("RutaServicios") + '/api/ProdParametro1/Consultar?valida_permiso=false').then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	//Obtiene los datos de parametro1 según lista de productos
	this.ObtenerPorProductos = function (lista_productos) {
		return $http.get(sessionStorage.getItem("RutaServicios") + '/api/ProdParametro1/ConsultarPorProductos?lista_productos=' + lista_productos).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	//Guardar Parametro1
	this.Guardar = function (datos) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/ProdParametro1/Insertar/', data: datos, method: 'Post' }).then(function (response) {
			//DevExpress.ui.notify("Producto Creado con exito", 'success', 3000);
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	//Editar  Parametro1
	this.Editar = function (datos) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/ProdParametro1/Actualizar', data: datos, method: 'Put' }).then(function (response) {
			//DevExpress.ui.notify("Producto Actualizado con exito", 'success', 3000);
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	//Eliminar Parametro1
	this.Eliminar = function (datos) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/ProdParametro1/Eliminar?codigo_producto=' + datos, method: 'DELETE' }).then(function (response) {
			//DevExpress.ui.notify("Producto Eliminado con exito", 'success', 3000);
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

});