var AppSrvOpcionesPorUsuario = angular.module('AppSrvOpcionesPorUsuario', ['dx'])
.config(function ($httpProvider) {
	$httpProvider.interceptors.push(myInterceptorToken);
})
.service('SrvOpcionesPorUsuario', function ($http, $location, $q) {


	this.Obtener = function (usuario) {
		return $http.get(sessionStorage.getItem("RutaServicios") + '/api/OpcionesPorUsuario/Consultar?usuario='+usuario).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	this.ObtenerSinPermiso = function (usuario) {
	    return $http.get(sessionStorage.getItem("RutaServicios") + '/api/OpcionesPorUsuario/Consultar?usuario=' + usuario + '&valida_permiso=false').then(function (response) {
	        return response.data;
	    }, function (response) {
	        ErrorGeneral(response.data);
	        return $q.reject(response.data);
	    });
	}


	this.GestionarOpciones = function (usuario,datos) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/OpcionesPorUsuario/GestionarOpciones?usuario=' + usuario, data: datos, method: 'Post' }).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}
	
	this.ConsultarPorDependencia = function (codigo_dependencia) {
		return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Permisos/ConsultarPorDependencia?codigo_dependencia=' + codigo_dependencia).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	this.ConsultarPorCodigo = function (codigo) {
	    return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Permisos/ConsultarPorCodigo?codigo=' + codigo).then(function (response) {
	        return response.data;
	    }, function (response) {
	        ErrorGeneral(response.data);
	        return $q.reject(response.data);
	    });
	}

});