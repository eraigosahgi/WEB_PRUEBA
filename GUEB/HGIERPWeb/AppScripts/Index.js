

var app = angular.module("app", ["ngRoute"]);
//Configuración de posibles rutas de la aplicación
app.config(function ($routeProvider) {
	$routeProvider
	.when("/", {
		templateUrl: "/Views/Pages/General/ImpuestosUnidades/GestionImpuestosUnidades.html",
		//controller: "GestionUnidadesController"
	})
	.when("/GestionImpuestosUnidades.html", {
		templateUrl: "/Views/Pages/General/ImpuestosUnidades/GestionImpuestosUnidades.html",
		controller: "GestionUnidadesController"
	})
	.when("/ConsultaImpuestosUnidades.html", {
		templateUrl: "/Views/Pages/General/ImpuestosUnidades/ConsultaImpuestosUnidades.html",
		controller: "ConsultaUnidadesController"
	})	
	.otherwise('/Prueba', {
		template: '<p>Prueba</p>'
	});	
});

//Controlador principal del route
app.controller("indexController", function ($rootScope, $scope, $location, $route, $timeout) {
	
});