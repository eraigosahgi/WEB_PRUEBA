app.config(function ($httpProvider) {
	$httpProvider.interceptors.push(myInterceptorToken);
})
app.service('SrvParametrosGenerales', function ($http, $location, $q) {


	//Ontener todo
	this.Obtener = function () {
		return $http.get(sessionStorage.getItem("RutaServicios") + '/api/ParametrosGenerales/Consultar').then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	//Actualizar
	this.Editar = function (datos) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/ParametrosGenerales/Actualizar', data: datos, method: 'Put' }).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

    //Actualizar Empresas Formato
	this.EditarFormato = function (datoss) {
	    return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/ParametrosGenerales/Actualizar_EmpresasFormato', data: datoss, method: 'Put' }).then(function (response) {
	        return response.data;
	    }, function (response) {
	        ErrorGeneral(response.data);
	        return $q.reject(response.data);
	    });
	}

	//Insertar temporales masivos
	this.InsertarTempMasivo = function (cantidad) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/Pendientes/InsertarMasivo?cantidad=' + cantidad, method: 'Post' }).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}



});