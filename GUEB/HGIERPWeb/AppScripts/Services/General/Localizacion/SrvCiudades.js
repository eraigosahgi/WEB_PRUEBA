var AppSrvCiudades = angular.module('AppSrvCiudades', ['dx'])
	.config(function ($httpProvider) {
		$httpProvider.interceptors.push(myInterceptorToken);
	})
	.service('SrvCiudades', function ($http, $location, $q) {

		//Ontener todas las Ciudades
		this.Obtener = function () {
			return $http.get(sessionStorage.getItem("RutaServicios") + '/api/Ciudades/Consultar').then(function (response) {
				return response.data;
			}, function (response) {
				DevExpress.ui.notify(response.data, 'error', 3000);
				return $q.reject(response.data);
			});
		}

		//Guardar Ciudades
		this.Guardar = function (datos) {
			return $http({ url: sessionStorage.getItem("RutaServicios") + '/api/Ciudades/Insertar/', data: datos, method: 'Post' }).then(function (response) {
				DevExpress.ui.notify("Ciudad Creada con exito", 'success', 3000);
				return response.data;
			}, function (response) {
				DevExpress.ui.notify(response.data, 'error', 3000);
				return $q.reject(response.data);
			});
		}

	});