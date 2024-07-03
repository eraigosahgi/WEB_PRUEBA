var AppSrvEmpresas = angular.module('AppSrvEmpresas', ['dx'])
.config(function ($httpProvider) {
	$httpProvider.interceptors.push(myInterceptorToken);
})
.service('SrvEmpresas', function ($http, $location, $q) {

	//Ontener todas las empresas
	this.Obtener = function () {
		return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Empresas/Consultar').then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	this.ConsultarAutenticadaSinPermiso = function (codigo_empresa) {
		return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Empresas/ConsultarAutenticadaSinPermiso').then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	this.ConsultarImagen = function (id_empresa) {
		return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Empresas/ConsultarImagen?id_empresa=' + id_empresa).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	this.EliminarLogo = function (id_empresa) {
	    return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/Empresas/EliminarLogo?id_empresa=' + id_empresa, method: 'Put' }).then(function (response) {
	        return response.data;
	    }, function (response) {
	        ErrorGeneral(response.data);
	        return $q.reject(response.data);
	    });
	}


	//Guardar empresas
	this.Guardar = function (datos) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/Empresas/Insertar/', data: datos, method: 'Post' }).then(function (response) {
			DevExpress.ui.notify("Empresa Creada con exito", 'success', 3000);
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	//Eliminar Empresa
	this.Eliminar = function (datos) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/Empresas/Eliminar?codigo_empresa=' + datos, method: 'DELETE' }).then(function (response) {
			DevExpress.ui.notify("Empresa Eliminada con exito", 'success', 3000);
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	this.Editar = function (datos) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/Empresas/Actualizar/', data: datos, method: 'Put' }).then(function (response) {
			DevExpress.ui.notify("Empresa Actualizada con exito", 'success', 3000);
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

});