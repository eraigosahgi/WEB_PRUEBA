app.config(function ($httpProvider) {
	$httpProvider.interceptors.push(myInterceptorToken);
})
app.service('SrvInformes', function ($http, $location, $q) {

	/*Admin*/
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

	//Campos ICostos
	this.ObtenerCamposCostos = function (informe) {
		return $http.get(sessionStorage.getItem("RutaServicios") + '/api/InformeCostos/ConsultarCamposCostos?informe=' + informe).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	//Campos Inventarios
	this.ObtenerCamposInventarios = function (informe) {
		return $http.get(sessionStorage.getItem("RutaServicios") + '/api/InformeInventarios/ConsultarCamposInventarios?informe=' + informe).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	//Campos ICartera
	this.ObtenerCamposCartera = function (informe) {
		return $http.get(sessionStorage.getItem("RutaServicios") + '/api/InformeCartera/ConsultarCamposCartera?informe=' + informe).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	//Campos ITesoreria
	this.ObtenerCamposTesoreria = function (informe) {
		return $http.get(sessionStorage.getItem("RutaServicios") + '/api/InformeTesoreria/ConsultarCamposTesoreria?informe=' + informe).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	//Campos IPedidos
	this.ObtenerCamposPedidos = function (informe) {
		return $http.get(sessionStorage.getItem("RutaServicios") + '/api/InformePedidos/ConsultarCamposPedidos?informe=' + informe).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	/*Contable*/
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


	/*Nómina*/
	this.ObtenerInformesNomina = function (informe) {
		return $http.get(sessionStorage.getItem("RutaServicios") + '/api/InformeNomina/ConsultarInformes?informe=' + informe).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}


	this.ObtenerCamposNominaLiquidacion = function (informe) {
		return $http.get(sessionStorage.getItem("RutaServicios") + '/api/InformeNomina/ConsultarCamposLiquidacion?informe=' + informe).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	this.EmailPlanillaPagoNomina = function (datos) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/InformeNomina/EmailPlanillaPago/', data: datos, method: 'Post' }).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}


});