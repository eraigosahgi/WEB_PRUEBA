app.config(function ($httpProvider) {
	$httpProvider.interceptors.push(myInterceptorToken);
})
app.service('SrvProductosTercero', function ($http, $location, $q) {

	//Consultar
	//this.Obtener = function (codigo_tercero, codigo_producto, maestro) {
	//	return $http.get(sessionStorage.getItem("RutaServicios") + '/api/ProductosTercero/Consultar?codigo_tercero=' + codigo_tercero + '&codigo_producto=' + codigo_producto + '&maestro=' + maestro).then(function (response) {
	//		return response.data;
	//	}, function (response) {
	//		ErrorGeneral(response.data);
	//		return $q.reject(response.data);
	//	});
	//}

	this.Obtener = function (codigo_tercero, codigo_producto, maestro) {

		var productos_tercero = {
			codigo_tercero: codigo_tercero,
			codigo_producto: codigo_producto,
			maestro: maestro
		}
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/ProductosTercero/Consultar', data: productos_tercero, method: 'Post' }).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	//Insertar
	this.Guardar = function (datos, maestro, completar) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/ProductosTercero/Insertar?maestro=' + maestro + '&completar=' + completar, data: datos, method: 'Post' }).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	//Editar
	this.Editar = function (datos, maestro, completar) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/ProductosTercero/Actualizar?maestro=' + maestro + '&completar=' + completar, data: datos, method: 'Put' }).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	//Eliminar
	this.Eliminar = function (IdSeguridad, maestro) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/ProductosTercero/Eliminar?IdSeguridad=' + IdSeguridad + '&maestro=' + maestro, method: 'DELETE' }).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

});