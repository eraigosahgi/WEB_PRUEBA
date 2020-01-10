

var app = angular.module("app", ["AppSrvMenu", "ngRoute", "AppSrvUnidades"]);
//Configuración de posibles rutas de la aplicación
app.config(function ($routeProvider) {
	$routeProvider	
	.when("/Unidades", {
		templateUrl: "/Views/Pages/General/ImpuestosUnidades/UnidadesConsulta.html"
	})
	.when("/Unidades_Consulta.html", {
		templateUrl: "/Views/Pages/General/ImpuestosUnidades/UnidadesGestion.html"
	})	
	.otherwise( {
		template: '<p>Pagina no Encontrada</p>'
	});	
});

//Controlador principal del route
app.controller("indexController", function ($scope, $location, $route, $timeout, SrvMenu) {



	SrvMenu.AlmacenarMenu().then(function (Datos) {		
		
	});
	SrvMenu.ObtenerMenu().then(function (Datos) {
		$scope.Menu = Datos;
	});
	

	//Se quema la ruta de los Webapi mientras definimos el servicio de autenticación por token
	sessionStorage.setItem("RutaWApi", 'http://localhost:54034');

	sessionStorage.setItem("Menu", "<ul class='navbar-nav' id='MenuPrincipal'><li class='nav-item nav-item-levels mega-menu-full'  id='menu_101'> <a href = '#' class='navbar-nav-link dropdown-toggle' data-toggle='dropdown'><i class='icon-primitive-dot mr-2'></i>Archivos</a>  <div class='dropdown-menu dropdown-content'> <div class='dropdown-content-body'><div class='row'><div class='col-md-3'><div class='font-size-sm line-height-sm font-weight-semibold text-uppercase mt-1'>Productos y/o Servicios<div><div class='dropdown-divider mb-2'></div><div class='dropdown-item-group mb-3 mb-md-0'><ul class='list-unstyled'><li  id='menu_10111'><a id='link_10111' class='dropdown-item rounded' href='Lineas'><i class='icon-primitive-dot'></i><span style = 'margin: -10px'>Lineas</span></a></li><li  id='menu_101111'><a id='link_101111' class='dropdown-item rounded' href='Característica'><i class='icon-primitive-dot'></i><span style = 'margin: -10px'>Característica</span></a></li></ul></div></div></div></div><div class='col-md-3'><div class='font-size-sm line-height-sm font-weight-semibold text-uppercase mt-1'>Terceros<div><div class='dropdown-divider mb-2'></div><div class='dropdown-item-group mb-3 mb-md-0'><ul class='list-unstyled'><li  id='menu_10121'><a id='link_10121' class='dropdown-item rounded' href='Tipos Tercero'><i class='icon-primitive-dot'></i><span style = 'margin: -10px'>Tipos Tercero</span></a></li></ul></div></div></div></div><div class='col-md-3'><div class='font-size-sm line-height-sm font-weight-semibold text-uppercase mt-1'>Localización<div><div class='dropdown-divider mb-2'></div><div class='dropdown-item-group mb-3 mb-md-0'><ul class='list-unstyled'><li  id='menu_10133'><a id='link_10133' class='dropdown-item rounded' href='Ciudades'><i class='icon-primitive-dot'></i><span style = 'margin: -10px'>Ciudades</span></a></li></ul></div></div></div></div></div></div></div></li><li class='nav-item nav-item-levels mega-menu-full'  id='menu_102'> <a href = '#' class='navbar-nav-link dropdown-toggle' data-toggle='dropdown'><i class='icon-primitive-dot mr-2'></i>Movimiento</a>  <div class='dropdown-menu dropdown-content'> <div class='dropdown-content-body'><div class='row'><div class='col-md-3'><div class='font-size-sm line-height-sm font-weight-semibold text-uppercase mt-1'>Movimiento<div><div class='dropdown-divider mb-2'></div><div class='dropdown-item-group mb-3 mb-md-0'><ul class='list-unstyled'><li  id='menu_10211'><a id='link_10211' class='dropdown-item rounded' href='Documentos'><i class='icon-primitive-dot'></i><span style = 'margin: -10px'>Documentos</span></a></li><li  id='menu_10212'><a id='link_10212' class='dropdown-item rounded' href='Pagos'><i class='icon-primitive-dot'></i><span style = 'margin: -10px'>Pagos</span></a></li><li  id='menu_10213'><a id='link_10213' class='dropdown-item rounded' href='Causaciones'><i class='icon-primitive-dot'></i><span style = 'margin: -10px'>Causaciones</span></a></li></ul></div></div></div></div><div class='col-md-3'><div class='font-size-sm line-height-sm font-weight-semibold text-uppercase mt-1'>Herramientas<div><div class='dropdown-divider mb-2'></div><div class='dropdown-item-group mb-3 mb-md-0'><ul class='list-unstyled'><li  id='menu_10221'><a id='link_10221' class='dropdown-item rounded' href='Inventario - Toma Física'><i class='icon-primitive-dot'></i><span style = 'margin: -10px'>Inventario - Toma Física</span></a></li></div></div></div></div></div></div></div></li></ul>");



});


//Tecla Enter
document.addEventListener('keypress', function (evt) {
	// Si el evento NO es una tecla Enter
	if (evt.key !== 'Enter') {
		return;
	}
	let element = evt.target;
	// Si el evento NO fue lanzado por un elemento con class "focusNext"
	if (!element.classList.contains('dx-Next')) {
		if (!element.classList.contains('dx-texteditor-input')) {
			if (!element.classList.contains('dx-Grid-Next')) {
				return;
			}
		}
	}
	// AQUI logica para encontrar el siguiente
	let tabIndex = element.tabIndex + 1;
	var next = document.querySelector('[tabindex="' + tabIndex + '"]');

	// Si encontramos un elemento
	if (next) {
		next.focus();
		event.preventDefault();
	} else {
		if (!element.classList.contains('dx-button-content')) {
			next = element.classList.contains('dx-button-content');
			next.focus();
			event.preventDefault();
		}
	}

});