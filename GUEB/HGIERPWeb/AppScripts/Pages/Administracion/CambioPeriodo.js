app.controller('CambioPeriodoController', function CambioPeriodoController($scope, $rootScope, $location, SrvComboTabla, SrvUsuarios) {


	var datos_usuario = JSON.parse(sessionStorage.getItem("DatosUsuario"));

	var fecha_nueva = new Date(datos_usuario[0].IntAnoAd, datos_usuario[0].IntPeriodoAd, 01);

	var Datos_StrMoneda;


	$("#summary").dxValidationSummary({});


	$("#TxtAnyo").dxDateBox({
		value: fecha_nueva,
		width: '80%',
		displayFormat: 'Year',
		maxZoomLevel: 'decade',
		minZoomLevel: 'century',
		min: undefined,
		max: undefined,
		disabled: false,
		onValueChanged: function (data) {

		}
	});

	$("#TxtPeriodo").dxDateBox({
		value: fecha_nueva,
		width: '80%',
		displayFormat: 'Month',
		maxZoomLevel: 'decade',
		minZoomLevel: 'century',
		min: undefined,
		max: undefined,
		disabled: false,
		onValueChanged: function (data) {

		}
	});


	SrvComboTabla.ObtenerFiltro({
		Nombre: 'Anyo',
		urlapi: '/api/ParametrosAnyo/Consultar?valida_permiso=false',
		ValidarVacio: true,
		index: 2,
		LargoCodigo: 3,
		LargoTexto: 9,
		Requerido: true
	}).then(function (Datos) {
		$scope.TxtAnyo = Datos;
	});


	SrvComboTabla.ObtenerFiltro({
		Nombre: 'Periodo',
		urlapi: '/api/CalendarioAdmin/Consultar?anyo=' + datos_usuario[0].IntAnoAd + '&valida_permiso=false',
		ValidarVacio: true,
		index: 2,
		LargoCodigo: 3,
		LargoTexto: 9,
		Requerido: true
	}).then(function (Datos) {
		$scope.TxtPeriodo = Datos;
	});


	SrvComboTabla.ObtenerFiltro({
		Nombre: 'Empresa',
		urlapi: '/api/Empresas/Consultar?valida_permiso=false',
		ValidarVacio: true,
		index: 2,
		LargoCodigo: 3,
		LargoTexto: 9,
		Requerido: true
	}).then(function (Datos) {
		$scope.TxtEmpresa = Datos;
	});



	$("#TxtValorLetras").dxTextBox({
		tabIndex: 1,
		name: "controlValorLetras",
		onValueChanged: function (data) {
			Datos_StrMoneda = data.value;
		}
	}).dxValidator({
		validationRules: [{
			type: "stringLength",
			max: 50,
			min: 0,
			message: "La descripción del Producto no puede ser mayor a 255 caracteres"
		}]
	});



	$("#frmCambioPeriodo").on("submit", function (e) {
		GuardarPeriodo();
		e.preventDefault();
	});



	//Guardar cambio periodo.
	function GuardarPeriodo() {


	}


});