app.controller('DemoController', function DemoController($scope, $rootScope, $location, SrvComboTabla) {

	$('#lbltituloPagina').text("Maestro de Demos");
	$('#lblRutaPagina').text("Demo");

	SrvComboTabla.ObtenerFiltro(
	{
		Titulo: 'Unidades',
		Nombre: 'Unidades',		
		urlapi: '/api/Unidades/Consultar?valida_permiso=false',
		ValidarVacio: true,
		index: 0,
		LargoCodigo: 3,
		LargoTexto: 9
	}
		).then(function (Datos) {
			$scope.CboUnidades = Datos;
			setTimeout(function () {
				$("#txt_filtro_Unidades").focus();
			}, 1000);
		});

	$("#simple").dxTextBox({
		value: "",
		tabIndex: 1
	});

	$("#simple2").dxTextBox({
		value: "",
		tabIndex: 2
	});

	SrvComboTabla.ObtenerFiltro(
	{
		Titulo: 'Unidades 2',
		Nombre: 'Unidades2',
		urlapi: '/api/Unidades/Consultar?valida_permiso=false',
		ValidarVacio: true,
		index: 3,
		LargoCodigo: 3,
		LargoTexto: 9
	}
		).then(function (Datos) {
			$scope.CboUnidades2 = Datos;			
		});

	$("#simple3").dxTextBox({
		value: "",
		tabIndex: 4
	});

});