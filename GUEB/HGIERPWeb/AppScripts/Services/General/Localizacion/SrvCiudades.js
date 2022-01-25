var AppSrvCiudades = angular.module('AppSrvCiudades', ['dx'])
	.config(function ($httpProvider) {
		$httpProvider.interceptors.push(myInterceptorToken);
	})
	.service('SrvCiudades', function ($http, $location, $q) {

		//Obtener todas las Ciudades
		this.Obtener = function (valida_permiso) {
			return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Ciudades/Consultar?valida_permiso=' + valida_permiso).then(function (response) {
				return response.data;
			}, function (response) {
				ErrorGeneral(response.data);
				return $q.reject(response.data);
			});
		}

		//Obtener todo
		this.ObtenerSinPermiso = function () {
			return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Ciudades/Consultar?valida_permiso=false').then(function (response) {
				return response.data;
			}, function (response) {
				ErrorGeneral(response.data);
				return $q.reject(response.data);
			});
		}

		//Obtener por Código
		this.ObtenerPorCodigo = function (codigo_ciudad) {
			return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Ciudades/ConsultarPorCodigo?codigo_ciudad' + codigo_ciudad).then(function (response) {
				return response.data;
			}, function (response) {
				ErrorGeneral(response.data);
				return $q.reject(response.data);
			});
		}

		//Obtener Divisiones Politicas
		this.ObtenerDivisionesPoliticas = function () {
			return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Ciudades/ConsultarDivisionesPoliticas/').then(function (response) {
				return response.data;
			}, function (response) {
				ErrorGeneral(response.data);
				return $q.reject(response.data);
			});
		}

		//Obtener Divisiones Politicas por Código
		this.ConsultarDivipolaPorCodigo = function (codigo_ciudad) {
			return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Ciudades/ConsultarDivipolaPorCodigo?codigo_ciudad=' + codigo_ciudad).then(function (response) {
				return response.data;
			}, function (response) {
				ErrorGeneral(response.data);
				return $q.reject(response.data);
			});
		}



		//Obtener Por departamentos
		this.ObtenerPorDepartamentos = function (departamento) {
			return $http.get(sessionStorage.getItem("RutaServicios") + '/api/CiudadesEcommerce/ConsultarPorDepartamento?departamento=' + departamento).then(function (response) {
				return response.data;
			}, function (response) {
				ErrorGeneral(response.data);
				return $q.reject(response.data);
			});
		}
		

		//Obtener Por departamentos ecommerce
		this.ObtenerDepartamentosEcommerce = function (departamento) {
			return $http.get(sessionStorage.getItem("RutaServicios") + '/api/CiudadesEcommerce/ConsultarDepartamentosEcommerce').then(function (response) {
				return response.data;
			}, function (response) {
				ErrorGeneral(response.data);
				return $q.reject(response.data);
			});
		}

		this.ObtenerCiudadesEcommerce = function () {
			return $http.get(sessionStorage.getItem("RutaServicios") + '/api/CiudadesEcommerce/ConsultarCiudades').then(function (response) {
				return response.data;
			}, function (response) {
				ErrorGeneral(response.data);
				return $q.reject(response.data);
			});
		}

		//Obtener departamentos
		this.ObtenerDepartamentos = function () {
			return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Ciudades/ConsultarDepartamentos/').then(function (response) {
				return response.data;
			}, function (response) {
				ErrorGeneral(response.data);
				return $q.reject(response.data);
			});
		}

		//Guardar Ciudades
		this.Guardar = function (datos) {
			return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/Ciudades/Insertar/', data: datos, method: 'Post' }).then(function (response) {
				DevExpress.ui.notify("Ciudad Creada con exito", 'success', 3000);
				return response.data;
			}, function (response) {
				 ErrorGeneral(response.data);
				return $q.reject(response.data);
			});
		}

		//Insertar
		this.Guardar = function (datos) {
			return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/Ciudades/Insertar/', data: datos, method: 'Post' }).then(function (response) {
				return response.data;
			}, function (response) {
				ErrorGeneral(response.data);
				return $q.reject(response.data);
			});
		}

		this.Editar = function (datos) {
			return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/Ciudades/Actualizar/', data: datos, method: 'Put' }).then(function (response) {
				return response.data;
			}, function (response) {
				ErrorGeneral(response.data);
				return $q.reject(response.data);
			});
		}

		//Eliminar Unidad
		this.Eliminar = function (datos) {
			return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/Ciudades/Eliminar?StrIdCiudad=' + datos, method: 'DELETE' }).then(function (response) {
				return response.data;
			}, function (response) {
				ErrorGeneral(response.data);
				return $q.reject(response.data);
			});
		}


	});