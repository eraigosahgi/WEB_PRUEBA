app.config(function ($httpProvider) {
	$httpProvider.interceptors.push(myInterceptorToken);
})
app.service('SrvConceptosNom', function ($http, $location, $q) {

	//Obtener todos los ConceptosNom
	this.Obtener = function () {
		return $http.get(sessionStorage.getItem("RutaServicios") + '/api/ConceptosNom/Consultar').then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	//Obtener todos los ConceptosNom sin permisos
	this.ObtenerSinPermiso = function () {
		return $http.get(sessionStorage.getItem("RutaServicios") + '/api/ConceptosNom/Consultar?valida_permiso=false').then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	// Obtener por código
	this.ObtenerPorCodigo = function (codigo_objeto) {
		return $http.get(sessionStorage.getItem("RutaServicios") + '/api/ConceptosNom/ConsultarPorCodigo?codigo_objeto=' + codigo_objeto).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}


	// Obtener listas
	this.ObtenerListas = function (codigo_objeto) {
		return $http.get(sessionStorage.getItem("RutaServicios") + '/api/ConceptosNom/ConsultarListas?codigo_objeto=' + codigo_objeto).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	//Guardar ConceptosNom
	this.Guardar = function (datos) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/ConceptosNom/Insertar/', data: datos, method: 'Post' }).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	//Editar  ConceptosNom
	this.Editar = function (datos) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/ConceptosNom/Actualizar?', data: datos, method: 'Put' }).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	//Eliminar ConceptosNom
	this.Eliminar = function (IdSeguridad) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/ConceptosNom/Eliminar?IdSeguridad=' + IdSeguridad, method: 'DELETE' }).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	//
	this.CargarDefecto = function () {
		return $http.get(sessionStorage.getItem("RutaServicios") + '/api/ConceptosNom/CargarDefecto').then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

});