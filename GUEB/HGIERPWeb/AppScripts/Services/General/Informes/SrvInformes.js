app.config(function ($httpProvider) {
	$httpProvider.interceptors.push(myInterceptorToken);
})
app.service('SrvInformes', function ($http, $location, $q) {


	this.ObtenerInformes = function (informe) {
		return $http.get(sessionStorage.getItem("RutaServicios") + '/api/InformeDocumentos/ConsultarInformes?informe=' + informe).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}


	this.ObtenerCampos = function (informe) {
		return $http.get(sessionStorage.getItem("RutaServicios") + '/api/InformeDocumentos/ConsultarCampos?informe=' + informe).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}



	this.ObtenerInformesContables = function (informe) {
		return $http.get(sessionStorage.getItem("RutaServicios") + '/api/InformeContable/ConsultarInformes?informe=' + informe).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}


	this.ObtenerCamposContables = function (informe) {
		return $http.get(sessionStorage.getItem("RutaServicios") + '/api/InformeContable/ConsultarCampos?informe=' + informe).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}


});