app.controller('DemoController', function DemoController($scope, $rootScope, $location, SrvComboTabla) {

	$('#lbltituloPagina').text("Maestro de Demos");
	$('#lblRutaPagina').text("Demo");

	SrvComboTabla.ObtenerFiltro(
	{
		Titulo: 'Unidades',
		Nombre: 'Unidades',
		Tecla: 115,
		urlapi: '/api/Unidades/Consultar?valida_permiso=false',
		ValidarVacio: true,
		index: 0,
		LargoCodigo: 4,
		LargoTexto: 8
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
	$("#simple3").dxTextBox({
		value: "",
		tabIndex: 3
	});

});