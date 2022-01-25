app.config(function ($httpProvider) {
	$httpProvider.interceptors.push(myInterceptorToken);
})
app.service('SrvDireccionesComprador', function ($http, $location, $q) {

	this.Obtener = function (id_seguridad) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/EcommerceDoc/Obtener?id_seguridad=' + id_seguridad, method: 'Get' }).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	this.ObtenerPorComprador = function (id_comprador) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/DireccionesComprador/ObtenerPorComprador?id_comprador=' + id_comprador, method: 'Get' }).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	this.Guardar = function (TblDireccionesComprador) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/DireccionesComprador/Insertar/', data: TblDireccionesComprador, method: 'Post' }).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	this.Actualizar = function (TblDireccionesComprador) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/DireccionesComprador/Actualizar/', data: TblDireccionesComprador, method: 'Put' }).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	this.Eliminar = function (id_seguridad) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/DireccionesComprador/Eliminar?id_seguridad=' + id_seguridad, method: 'DELETE' }).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

});