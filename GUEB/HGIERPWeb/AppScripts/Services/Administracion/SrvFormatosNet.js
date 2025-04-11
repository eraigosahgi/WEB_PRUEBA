var AppSrvFormatosNet = angular.module('AppSrvFormatosNet', ['dx'])
.config(function ($httpProvider) {
	$httpProvider.interceptors.push(myInterceptorToken);
})
.service('SrvFormatosNet', function ($http, $location, $q) {

    //Metodos para obtener permisos del usuario autenticado
    this.ObtenerPermisos = function () {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/FormatosNet/ObtenerPermisos').then(function (response) {
            return response.data;
        }, function (response) {
            ErrorGeneral(response.data);
            return $q.reject(response.data);
        });
    }

	//Consultar todo, valida permiso
	this.ConsultarTodo = function () {
	    return $http.get(sessionStorage.getItem("RutaServicios") + '/api/FormatosNet/ConsultarTodo').then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	//Consultar todo, no valida permiso
	this.ConsultarTodoSinPermiso = function () {
		return $http.get(sessionStorage.getItem("RutaServicios") + '/api/FormatosNet/ConsultarTodo?valida_permiso=false').then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}


	//Consultar por Código y Tipo, valida permiso
	this.Consultar = function (codigo, tipo) {
		return $http.get(sessionStorage.getItem("RutaServicios") + '/api/FormatosNet/Consultar?codigo=' + codigo + '&tipo=' + tipo).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}


	//Consultar por Código y Tipo, no valida permiso
	this.ConsultarSinPermiso = function (codigo, tipo) {
		return $http.get(sessionStorage.getItem("RutaServicios") + '/api/FormatosNet/Consultar?codigo=' + codigo + '&tipo=' + tipo + '&valida_permiso=false').then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}


	//Consultar por Código
	this.ConsultarPorCodigo = function (codigo) {
		return $http.get(sessionStorage.getItem("RutaServicios") + '/api/FormatosNet/ConsultarPorCodigo?codigo=' + codigo).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}


	//Consultar por Id de Seguridad
	this.ConsultarIdSeguridad = function (IdSeguridad) {
		return $http.get(sessionStorage.getItem("RutaServicios") + '/api/FormatosNet/ConsultarIdSeguridad?IdSeguridad=' + IdSeguridad).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	this.ConsultarFormatoXml = function (IdSeguridad) {
		return $http.get(sessionStorage.getItem("RutaServicios") + '/api/FormatosNet/ConsultarFormatoXml?IdSeguridad=' + IdSeguridad).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}


	//Insertar
	this.Guardar = function (datos) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/FormatosNet/Insertar/', data: datos, method: 'Post' }).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}


	//Editar
	this.Editar = function (datos) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/FormatosNet/Actualizar', data: datos, method: 'Put' }).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	//Eliminar
	this.Eliminar = function (IdSeguridad) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/FormatosNet/Eliminar?IdSeguridad=' + IdSeguridad, method: 'DELETE' }).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

});