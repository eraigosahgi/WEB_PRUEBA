var AppSrvConceptosPago = angular.module('AppSrvConceptosPago', ['dx'])
.config(function ($httpProvider) {
	$httpProvider.interceptors.push(myInterceptorToken);
})
.service('SrvConceptosPago', function ($http, $location, $q) {

	//Obtener todo
	this.Obtener = function () {
		return $http.get(sessionStorage.getItem("RutaServicios") + '/api/ConceptosPago/Consultar').then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	//Obtener por codigo con permiso
	this.ObtenerPorCodigo = function (codigo) {
		return $http.get(sessionStorage.getItem("RutaServicios") + '/api/ConceptosPago/ConsultarPorCodigo?codigo=' + codigo).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

    //Obtener por codigo sin permiso
	this.ObtenerPorCodigoSinPermiso = function (codigo) {
	    return $http.get(sessionStorage.getItem("RutaServicios") + '/api/ConceptosPago/ConsultarPorCodigo?codigo=' + codigo + '&valida_permiso=false').then(function (response) {
	        return response.data;
	    }, function (response) {
	        ErrorGeneral(response.data);
	        return $q.reject(response.data);
	    });
	}

	this.ObtenerPorCodigoNew = function (codigo) {
	    return $http.get(sessionStorage.getItem("RutaServicios") + '/api/ConceptosPago/ConsultarPorCodigo?codigo=' + codigo + '&valida_permiso=false').then(function (response) {
	        return response.data;
	    }, function (response) {
	        return $q.reject(response.data);
	    });
	}

	//Obtener todo
	this.ObtenerSinPermiso = function () {
		return $http.get(sessionStorage.getItem("RutaServicios") + '/api/ConceptosPago/Consultar?valida_permiso=false').then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	//Insertar registro
	this.Guardar = function (datos) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/ConceptosPago/Insertar/', data: datos, method: 'Post' }).then(function (response) {
			//DevExpress.ui.notify("ConceptosPago Creada con exito", 'success', 3000);
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	//Actualizar registro
	this.Editar = function (data, ConceptoPago) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/ConceptosPago/Actualizar?StrIdConceptoPago=' + ConceptoPago, data: data, method: 'Put' }).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	//Eliminar registro
	this.Eliminar = function (data) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/ConceptosPago/Eliminar?StrIdConceptoPago=' + data, method: 'DELETE' }).then(function (response) {
			//DevExpress.ui.notify("ConceptosPago Eliminada con exito", 'success', 3000);
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

});