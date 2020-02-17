var AppSrvUsuarios = angular.module('AppSrvUsuarios', ['dx'])
.config(function ($httpProvider) {
	$httpProvider.interceptors.push(myInterceptorToken);
})
.service('SrvUsuarios', function ($http, $location, $q) {

	this.CambioEmpresa = function (anyo, periodo, empresa_codigo, modo, valor_letras) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/Usuarios/CambioEmpresa?anyo=' + anyo + '&periodo=' + periodo + '&empresa_codigo=' + empresa_codigo + '&modo=' + modo + '&valor_letras=' + valor_letras, method: 'Put' }).then(function (response) {
			return response.data;
		}, function (response) {
			console.log(response);
			return $q.reject(response.data);
		});
	};

	this.Obtener = function () {
		return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Usuarios/Consultar').then(function (response) {
			return response.data;
		}, function (response) {
			DevExpress.ui.notify(response.data, 'error', 3000);
			return $q.reject(response.data);
		});
	}
	
	this.Guardar = function (datos) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/Usuarios/Insertar/', data: datos, method: 'Post' }).then(function (response) {
			DevExpress.ui.notify("Usuario Creado con exito", 'success', 3000);
			return response.data;
		}, function (response) {
			DevExpress.ui.notify(response.data, 'error', 3000);
			return $q.reject(response.data);
		});
	}

	this.Editar = function (datos) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + "/api/Usuarios/ActualizarGeneral", data: datos, method: 'Put' }).then(function (response) {
			DevExpress.ui.notify("Usuario Actualizado con exito", 'success', 3000);
			return response.data;
		}, function (response) {
			DevExpress.ui.notify(response.data, 'error', 3000);
			return $q.reject(response.data);
		});
	}

	this.Eliminar = function (datos) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/Usuarios/Eliminar?IdSeguridad=' + datos, method: 'DELETE' }).then(function (response) {
			DevExpress.ui.notify("Usuarios Eliminado con exito", 'success', 3000);
			return response.data;
		}, function (response) {
			DevExpress.ui.notify(response.data, 'error', 3000);
			return $q.reject(response.data);
		});
	}


});