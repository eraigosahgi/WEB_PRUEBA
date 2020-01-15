

var app = angular.module("app", ["AppSrvMenu", "ngRoute", "AppSrvUnidades", "AppSrvComboTabla"]);
//Configuración de posibles rutas de la aplicación
app.config(function ($routeProvider) {
	$routeProvider	
	.when("/Unidades", {
		templateUrl: "/Views/Pages/General/ImpuestosUnidades/UnidadesConsulta.html"
	})
	.when("/Unidades_Consulta.html", {
		templateUrl: "/Views/Pages/General/ImpuestosUnidades/UnidadesGestion.html"
	})
	.when("/Demo", {
		templateUrl: "/Views/Pages/Demo/Demo.html"
	})	
	.when("/",{
		template: '<p>Pagina Inicial</p>'
	})
	.otherwise( {
		template: "<h3>Pagina no existe</h3>"
	});	
});

//Controlador principal del route
app.controller("indexController", function ($scope, $location, $route, $timeout, SrvMenu, SrvComboTabla) {
	//Cargar Menu
	$('#lbltituloPagina').text("Inicio");
	$('#lblRutaPagina').text("Inicio");
	SrvMenu.ObtenerMenu().then(function (Datos) {
		$scope.Menu = Datos;
	});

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
		try {
			next.focus();
		} catch (e) {	}
		
		event.preventDefault();
	} else {
		if (!element.classList.contains('dx-button-content')) {
			next = element.classList.contains('dx-button-content');
			try {
				next.focus();
			} catch(e){}
			event.preventDefault();
		}
	}

});

//Abre ventanas modal
function abrirModal(ventana) {
	$('#' + ventana + '').removeAttr('style');
	$('#' + ventana + '').attr("style", "display:block; padding-right: 17px;");
	$('#' + ventana + '').addClass("modal fade in show");
	$('#panelfondo').addClass("modal-backdrop fade in");
}
//Cierra ventanas modal
function cerrarModal(ventana) {
	$('#' + ventana + '').removeAttr('style');
	$('#panelfondo').removeClass("modal-backdrop fade in");
}