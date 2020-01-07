

var app = angular.module("app", ["ngRoute", "AppSrvUnidades"]);
//Configuración de posibles rutas de la aplicación
app.config(function ($routeProvider) {
	$routeProvider
	.when("/", {
		templateUrl: "/Views/Pages/General/ImpuestosUnidades/UnidadesGestion.html",		
	})
	.when("/Unidades_Gestion.html", {
		templateUrl: "/Views/Pages/General/ImpuestosUnidades/UnidadesGestion.html",		
	})
	.when("/Unidades_Consulta.html", {
		templateUrl: "/Views/Pages/General/ImpuestosUnidades/UnidadesConsulta.html",		
	})	
	.otherwise('/Prueba', {
		template: '<p>Prueba</p>'
	});	
});

//Controlador principal del route
app.controller("indexController", function ($rootScope, $scope, $location, $route, $timeout) {

	//Se quema la ruta de los Webapi mientras definimos el servicio de autenticación por token
	sessionStorage.setItem("RutaWApi", 'http://localhost:54065');
	

});