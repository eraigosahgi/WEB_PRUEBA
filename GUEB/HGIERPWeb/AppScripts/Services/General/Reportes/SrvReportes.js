app.config(function ($httpProvider) {
	$httpProvider.interceptors.push(myInterceptorToken);
})
app.service('SrvReportes', function ($http, $location, $q) {

	//Obtener todos los Reportes
	//Solo activos
	this.ObtenerReportes = function () {
		return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Reportes/ConsultarReportes').then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	this.ObtenerGrupos = function (aplicativo) {
	    return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Reportes/ConsultarGruposReportes?aplicativo=' + aplicativo).then(function (response) {
	        return response.data;
	    }, function (response) {
	        ErrorGeneral(response.data);
	        return $q.reject(response.data);
	    });
	}

	this.ObtenerSubgrupos = function (grupo) {
	    return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Reportes/ConsultarSubgruposReportes?grupo=' + grupo).then(function (response) {
	        return response.data;
	    }, function (response) {
	        ErrorGeneral(response.data);
	        return $q.reject(response.data);
	    });
	}

     this.ObtenerReportesXSubGrupo = function (SubGrupo) {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Reportes/ConsultarReportesXSubGrupo?sub_grupo=' + SubGrupo).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
     }

      this.ObtenerOrigen = function (origen) {
        return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Reportes/ConsultarOrigen?origen=' + origen).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
     }

     

	//Obtener todos los Reportes
	this.ObtenerReportesTodos = function () {
		return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Reportes/ConsultarReportesTodos').then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	//Ontener todos los Reportes sin permisos
	this.ObtenerSinPermiso = function () {
		return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Reportes/Consultar?valida_permiso=false').then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	//Guardar Clase
	this.Guardar = function (datos) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/Reportes/Insertar/', data: datos, method: 'Post' }).then(function (response) {
			//DevExpress.ui.notify("Producto Creado con exito", 'success', 3000);
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	//Editar  Reportes
	this.Editar = function (datos) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/Reportes/Actualizar/', data: datos, method: 'Put' }).then(function (response) {
			//DevExpress.ui.notify("Producto Actualizado con exito", 'success', 3000);
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	//Eliminar Reportes
	this.Eliminar = function (reporte) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/Reportes/Eliminar?reporte=' + reporte, method: 'DELETE' }).then(function (response) {
			//DevExpress.ui.notify("Producto Eliminado con exito", 'success', 3000);
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}




	////////Campos

	//Obtener todos los campos del Reportes desde el origen de datos
	this.ObtenerCamposdelReporte = function (reporte) {
		return $http.get(sessionStorage.getItem("RutaServicios") + '/api/srvReportesCampos/srvObtenerColumnasdelReporte?reporte=' + reporte).then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	this.EditarOrden = function (reporte) {
	    return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/srvReportesCampos/ActualizarOrden?reporte=' + reporte, method: 'Put' }).then(function (response) {
	        return response.data;
	    }, function (response) {
	        ErrorGeneral(response.data);
	        return $q.reject(response.data);
	    });
	}

});

