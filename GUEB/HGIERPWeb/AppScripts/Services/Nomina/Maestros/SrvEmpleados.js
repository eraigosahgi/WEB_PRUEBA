app.config(function ($httpProvider) {
	$httpProvider.interceptors.push(myInterceptorToken);
})
app.service('SrvEmpleados', function ($http, $location, $q) {

	//Obtener todos los Empleados
	this.Obtener = function () {
		return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Empleados/Consultar').then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	//Obtener por empleado
	this.ObtenerPorEmpleado = function (empleado) {
		return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Empleados/ConsultarPorCodigo?codigo_Empleado=' + empleado + '&valida_permiso=false').then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	//Ontener todos los Empleado sin permisos
	this.ObtenerSinPermiso = function () {
		return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Empleados/Consultar?valida_permiso=false').then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}


	this.ObtenerCodigo_Descripcion = function () {
	    return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Empleados/ObtenerCodigo_Descripcion?valida_permiso=false').then(function (response) {
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}






	//Guardar Empleado
	this.Guardar = function (datos) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/Empleados/Insertar/', data: datos, method: 'Post' }).then(function (response) {
			//DevExpress.ui.notify("Producto Creado con exito", 'success', 3000);
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	//Editar  Empleado
	this.Editar = function (datos) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/Empleados/Actualizar', data: datos, method: 'Put' }).then(function (response) {
			//DevExpress.ui.notify("Producto Actualizado con exito", 'success', 3000);
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

	//Eliminar Empleado
	this.Eliminar = function (datos) {
		return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/Empleados/Eliminar?codigo_empleado=' + datos, method: 'DELETE' }).then(function (response) {
			//DevExpress.ui.notify("Producto Eliminado con exito", 'success', 3000);
			return response.data;
		}, function (response) {
			ErrorGeneral(response.data);
			return $q.reject(response.data);
		});
	}

});
