
app.controller('CierreAnualGestionController', function CierreAnualGestionController($scope, $rootScope, $location, SrvComboTabla) {


	var ValidarGestionCierreAnual = "ValidarGestionCierreAnual";
	$("#summary_documento").dxValidationSummary({
		validationGroup: ValidarGestionCierreAnual
	});

	SrvComboTabla.ObtenerFiltro({
		Titulo: "Grupo",
		Nombre: 'CierreAnualGrupo',
		urlapi: '/api/GruposContables/Consultar?valida_permiso=false',
		ValidarVacio: true,
		index: 90000,
		LargoCodigo: 3,
		LargoTexto: 9,
		Grupo_Validacion: "ValidarGestionCierreAnual"
	}).then(function (Datos) {
		$scope.CierreAnualGrupo = Datos;
	});


	SrvComboTabla.ObtenerFiltro({
		Titulo: "Comprobante",
		Nombre: 'CierreAnualComprobante',
		urlapi: '/api/Comprobantes/Consultar?valida_permiso=false',
		ValidarVacio: true,
		index: 90000,
		LargoCodigo: 3,
		LargoTexto: 9,
		Grupo_Validacion: "ValidarGestionCierreAnual"
	}).then(function (Datos) {
		$scope.CierreAnualComprobante = Datos;
	});


	$("#txtCierreAnual_Documento").dxTextBox({
		tabIndex: 0,
		onValueChanged: function (data) {
			Datos_StrIdProducto = data.value;
		}

	}).dxValidator({
		validationGroup: ValidarGestionCierreAnual,
		validationRules: [{
			type: "required",
			message: "Debe Indicar el Documento"
		}, {
			type: "stringLength",
			max: 50,
			min: 1,
			message: "El Documento no puede ser mayor a 50 caracteres"
		}]
	});

	$("#txtCierreAnual_Fecha").dxDateBox({
		value: txt_hgi_Documento_fecha,
		dataType: "date",
		displayFormat: "yyyy-MM-dd",
		tabIndex: 4,
		onValueChanged: function (data) {
			txt_hgi_Documento_fecha = new Date(data.value).toDateString();
		}
	}).dxValidator({
		validationGroup: ValidarGestionCierreAnual,
		validationRules: [{
			type: "required",
			message: "Debe Indicar la Fecha"
		}]
	});

	$("#chkCierreAnual_Detalle").dxCheckBox({
		value: 0,
		text:"Detalle"
	});


	SrvComboTabla.ObtenerFiltro({
		Titulo: "Terceros",
		Nombre: 'CierreAnualTercero',
		urlapi: '/api/Terceros/Consultar?valida_permiso=false',
		ValidarVacio: true,
		index: 90000,
		LargoCodigo: 3,
		LargoTexto: 9,
		Grupo_Validacion: "ValidarGestionCierreAnual"
	}).then(function (Datos) {
		$scope.CierreAnualTercero = Datos;
	});


	$("#txtCierreAnual_Detalle").dxTextBox({
		tabIndex: 0,
		onValueChanged: function (data) {
			Datos_StrIdProducto = data.value;
		}

	}).dxValidator({
		validationGroup: ValidarGestionCierreAnual,
		validationRules: [{
			type: "required",
			message: "Debe Indicar el Detalle"
		}, {
			type: "stringLength",
			max: 256,
			min: 1,
			message: "El Detalle no puede ser mayor a 256 caracteres"
		}]
	});







});