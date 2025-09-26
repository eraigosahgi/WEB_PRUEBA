var AppSrvUsuarios = angular.module('AppSrvUsuarios', ['dx'])
.config(function ($httpProvider) {
	$httpProvider.interceptors.push(myInterceptorToken);
})
.service('SrvUsuarios', function ($http, $location, $q) {

	this.CambioEmpresa = function (anyo, periodo, empresa_codigo, modo, valor_letras, aplicacion) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/Usuarios/CambioEmpresa?anyo=' + anyo + '&periodo=' + periodo + '&empresa_codigo=' + empresa_codigo + '&modo=' + modo + '&valor_letras=' + valor_letras + '&aplicacion=' + aplicacion, method: 'Put' }).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	};

	this.CambioModulo = function (codigo_app) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/Usuarios/CambioModulo?codigo_app=' + codigo_app, method: 'Put' }).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	};

	this.CambioSupervisor = function (usuario, pass) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/Usuarios/CambioSupervisor?usuario=' + usuario + '&pass=' + pass, method: 'Put' }).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	};

	this.Obtener = function () {
		return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Usuarios/Consultar').then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}


	//Ontener todos los Usuarios sin permisos
	this.ObtenerSinPermiso = function () {
		return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Usuarios/Consultar?valida_permiso=false').then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	this.ObtenerPorCodigo = function (codigo_usuario) {
		return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Usuarios/ConsultarPorCodigo?codigo_usuario=' + codigo_usuario).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	this.ObtenerPorCodigoPermiso = function (codigo_usuario, valida_permiso) {
		return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Usuarios/ConsultarPorCodigo?codigo_usuario=' + codigo_usuario + '&valida_permiso=' + valida_permiso).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	this.ObtenerUsuarioCP = function () {
		return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Usuarios/ObtenerUsuarioCP?valida_permiso=false').then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	this.Guardar = function (datos) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/Usuarios/Insertar/', data: datos, method: 'Post' }).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	this.Editar = function (datos) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + "/api/Usuarios/ActualizarGeneral", data: datos, method: 'Put' }).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	this.Eliminar = function (datos) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/Usuarios/Eliminar?IdSeguridad=' + datos, method: 'DELETE' }).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	this.CerrarSession = function () {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/Usuarios/CerrarSession', method: 'Put' }).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	this.DesconectarUsuario = function (usuario) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/Usuarios/DesconectarUsuario?usuario=' + usuario, method: 'Put' }).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	this.NumUsuariosConectados = function () {
		return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Usuarios/NumUsuariosConectados').then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}


});