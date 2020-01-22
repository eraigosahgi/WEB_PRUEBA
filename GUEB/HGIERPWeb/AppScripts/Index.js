

var app = angular.module("app", ["AppSrvMenu", "ngRoute", "AppSrvUnidades", "AppSrvComboTabla", "AppSrvUsuarios", "AppSrvDocumentos", "AppSrvProductos", "AppSrvTransacciones"]);
//Configuración de posibles rutas de la aplicación
app.config(function ($routeProvider) {
	$routeProvider
	.when("/Unidades", {
		templateUrl: "/Views/Pages/General/ImpuestosUnidades/UnidadesConsulta.html"
	})
	.when("/Productos", {
		templateUrl: "/Views/Pages/Administrativo/Productos/ProductosConsulta.html"
	})
	.when("/ProductosGestion", {
		templateUrl: "/Views/Pages/Administrativo/Productos/ProductosGestion.html"
	})
	.when("/Unidades_Consulta.html", {
		templateUrl: "/Views/Pages/General/ImpuestosUnidades/UnidadesGestion.html"
	})
	.when("/Demo", {
		templateUrl: "/Views/Pages/Demo/Demo.html"
	})
	.when("/", {
		template: '<p>Pagina Inicial</p>'
	})
	.when("/Documentos", {
		templateUrl: '/Views/Pages/Administrativo/Documentos/DocumentosGestion.html'
	})
	.otherwise({
		template: "<h3>Pagina no existe</h3>"
	});
});

//Controlador principal del route
app.controller("indexController", function ($scope, $location, $route, $timeout, SrvMenu, SrvComboTabla, SrvUsuarios) {
	//Cargar Menu
	$('#lbltituloPagina').text("Inicio");
	$('#lblRutaPagina').text("Inicio");
	SrvMenu.ObtenerMenu().then(function (Datos) {
		$scope.Menu = Datos;
		CargarDatosMaster();
	});






	$scope.CambiarEmpresa = function AgregarProducto(datos_empresa) {

		SrvUsuarios.CambioEmpresa(datos_empresa.IntIdEmpresa, datos_empresa.StrNit).then(function (response) {

			try {
				if (response != null) {

					if (response.Notificacion != null)
						throw new Error(response.Notificacion.Mensaje);
					else {
						if (response.JwtToken != null && response.JwtToken != "") {
							sessionStorage.setItem("Token", response.JwtToken);
							sessionStorage.setItem("Menu", response.Menu);
							sessionStorage.setItem("DatosUsuario", response.DatosUsuario);
							sessionStorage.setItem("ListadoEmpresas", response.ListadoEmpresas);

							CargarDatosMaster();

						} else {
							swal.fire({
								title: 'Notificación',
								text: 'Autenticación inválida.',
								type: 'warning',
								buttonsStyling: false,
								confirmButtonClass: clase_boton,
								confirmButtonText: 'Aceptar',
							}).then(function (result) {
								if (result.value) {
									window.location.assign("Autenticacion.html");
								}
							});
						}
					}

				}
			} catch (e) {
				$('#wait').hide();
				swal.fire({
					title: 'Notificación', text: e.message, type: 'warning', buttonsStyling: false, confirmButtonClass: 'btn btn-warning',
				});
			}

		}, function errorCallback(response) {
			$('#wait').hide();
			swal.fire({
				title: 'Notificación', text: response, type: 'warning', buttonsStyling: false, confirmButtonClass: 'btn btn-warning',
			});
		});

	};

	function CargarDatosMaster(lista_datos, CodigoItem) {

		var lista_empresas = JSON.parse(sessionStorage.getItem("ListadoEmpresas"));
		var datos_usuario = JSON.parse(sessionStorage.getItem("DatosUsuario"));

		if (lista_empresas != undefined || lista_empresas != null) {
			$scope.ListadoEmpresas = lista_empresas;

			if (datos_usuario != undefined || datos_usuario != null) {
				$('#LblUsuarioNombre').text(datos_usuario[0].StrNombre);
				$('#LblUsuarioCodigo').text(datos_usuario[0].StrIdUsuario);
				$('#LblUsuarioMail').text(datos_usuario[0].StrMail);

				for (var i = 0; i < lista_empresas.length; i++) {
					if (datos_usuario[0].IntEmpresaAd == lista_empresas[i].IntIdEmpresa)
						$('#LblEmpresaAutenticada').text(lista_empresas[i].StrEmpresa);
				}
			}
		}
	};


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
		} catch (e) { }

		event.preventDefault();
	} else {
		if (!element.classList.contains('dx-button-content')) {
			next = element.classList.contains('dx-button-content');
			try {
				next.focus();
			} catch (e) { }
			event.preventDefault();
		}
	}

});
