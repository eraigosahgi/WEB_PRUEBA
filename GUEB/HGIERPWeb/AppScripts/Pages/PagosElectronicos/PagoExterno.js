var AppPagoElectronicoExterno = angular.module('AppPagoElectronicoExterno', ['dx']);
AppPagoElectronicoExterno.controller('ControllerPagoElectronicoExterno', function ControllerPagoElectronicoExterno($scope, $http, $location, SrvPagoExterno) {

	$("#summary").dxValidationSummary({});

	var Dato_ClienteTipoId = "",
	Dato_ClienteIdentificacion = "",
	Dato_ClienteNombre = "",
	Dato_ClienteMail = "",
	Dato_ClienteTelefono = "",
	Dato_Observaciones = "",
	Dato_ValorPago = 0;


	$("#TxtClienteTipoId").dxSelectBox({
		tabIndex: 100001,
		items: Datos_TipoId,
		valueExpr: "Codigo",
		displayExpr: "Descripcion",
		searchEnabled: true,
		placeholder: "",
		onValueChanged: function (data) {
			Dato_ClienteTipoId = data.value;
		}
	}).dxValidator({
		validationRules: [{
			type: "required",
			message: "El campo Tipo de Identificación es requerido."
		}]
	});

	$("#TxtClienteIdentificacion").dxTextBox({
		tabIndex: 100002,
		mode: "text",
		onValueChanged: function (data) {
			Dato_ClienteIdentificacion = data.value;
		}
	}).dxValidator({
		validationRules: [{
			type: "required",
			message: "El campo Número de Identificación es requerido."
		}]
	});

	$("#TxtClienteNombre").dxTextBox({
		tabIndex: 100003,
		mode: "text",
		onValueChanged: function (data) {
			Dato_ClienteNombre = data.value;
		}
	}).dxValidator({
		validationRules: [{
			type: "required",
			message: "El campo Nombre es requerido."
		}]
	});

	$("#TxtClienteMail").dxTextBox({
		tabIndex: 100004,
		mode: "text",
		onValueChanged: function (data) {
			Dato_ClienteMail = data.value;
		}
	}).dxValidator({
		validationRules: [{
			type: "email",
			message: "Email invalido"
		}, {
			type: "required",
			message: "El campo E-mail es requerido."
		}]
	});

	$("#TxtClienteTelefono").dxTextBox({
		tabIndex: 100005,
		mode: "text",
		onValueChanged: function (data) {
			Dato_ClienteTelefono = data.value;
		}
	}).dxValidator({
		validationRules: [{
			type: "required",
			message: "El campo Teléfono/Celular es requerido."
		}, {
			type: 'stringLength',
			min: 7,
			message: 'Teléfono invalido, debe tener minimo 7 caracteres',
		}, {
			type: 'stringLength',
			max: 10,
			message: 'Teléfono invalido, debe tener maximo 10 caracteres',
		}]
	});

	$("#TxtObservaciones").dxTextArea({
		tabIndex: 100006,
		mode: "text",
		onValueChanged: function (data) {
			Dato_Observaciones = data.value;
		}
	}).dxValidator({
		validationRules: [
		{
			type: "required",
			message: "El campo Observaciones es requerido."
		}, {
			type: "stringLength",
			max: 60,
			message: "Maximo 60 caracteres en la descripción"
		}]
	});

	$("#TxtValorPago").dxNumberBox({
		value: 0,
		tabIndex: 100007,
		format: {
			type: "fixedPoint",
		},
		onValueChanged: function (data) {
			Dato_ValorPago = data.value;
		}
	}).dxValidator({
		validationRules: [{
			type: "required",
			message: "El campo Valor es requerido."
		}, {
			type: "range",
			min: 1,
			message: "El valor del pago no puede ser menor o igual a 0 (cero)."
		}]
	});

	$("#BtnIniciarPago").dxButton({
		tabIndex: 100008,
		icon: 'money',
		text: "Iniciar Pago",
		useSubmitBehavior: true
	});

	$scope.onFormSubmit = function (e) {

		var DatosPago = ({
			StrClienteTipoId: Dato_ClienteTipoId,
			StrClienteIdentificacion: Dato_ClienteIdentificacion,
			StrClienteNombre: Dato_ClienteNombre,
			StrClienteTelefono: Dato_ClienteTelefono,
			StrClienteEmail: Dato_ClienteMail,
			StrRutaSync: Dato_ClienteMail,
			StrDescripcionPago: Dato_Observaciones,
			IntValor: Dato_ValorPago,
		});


		SrvPagoExterno.IniciarPago(DatosPago).then(function (response) {

			window.location.assign(response);

		}, function errorCallback(response) {
			$('#wait').hide();
			swal.fire({
				title: 'Notificación', text: response, type: 'warning', buttonsStyling: false, confirmButtonClass: 'btn btn-warning',
			});
		});


	}

});


var Datos_TipoId = [
{ Codigo: 'NI', Descripcion: 'NI - Número de Identificación Tributaria' },
{ Codigo: 'CC', Descripcion: 'CC - Cédula de Ciudadanía' },
{ Codigo: 'CE', Descripcion: 'CE - Cédula de Extranjería' },
{ Codigo: 'TI', Descripcion: 'TI - Tarjeta de Identidad' },
{ Codigo: 'TE', Descripcion: 'TE - Tarjeta de Extranjería' },
{ Codigo: 'RC', Descripcion: 'RC - Registro Civil' },
{ Codigo: 'PA', Descripcion: 'PA - Pasaporte' },
{ Codigo: 'DE', Descripcion: 'DE - Tipo de Documento Extranjero' },
{ Codigo: 'NIO', Descripcion: 'NIO - NIT de otro país' },
];
