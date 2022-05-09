var GrupoValidarRegistroHgi = "GrupoValidarRegistroHgi";

app.controller('RegistroHgiController', function RegistroHgiController($scope, $rootScope, $location, SrvComboTabla, SrvLicenciamiento) {

	//Se definen titulos para la pagina y su ubicación
	$('#lbltituloPagina').text("Registro de Aplicativos");
	$('#lblRutaPagina').text("Registro");

	var ValidarUtilitariosRegistro = "ValidarGestionFormatos";
	$("#summary_RegistroHgi").dxValidationSummary({ validationGroup: ValidarUtilitariosRegistro });

	var identificacion_tercero = "";


	$('#txtIdEmpresa_Registro').dxTextBox({
		placeholder: "Ingrese la identificación del Tercero",
		showClearButton: true,
		onValueChanged(data) {
			identificacion_tercero = data.value;
		}
	}).dxValidator({
		validationGroup: ValidarUtilitariosRegistro,
		validationRules: [{
			type: "required",
			message: "El campo es requerido."
		}]
	});


	$("#BtnActualizarLicencia").dxButton({
		tabIndex: 2,
		icon: 'user',
		text: "Actualizar por Tercero",
		type: "default",
		validationGroup: ValidarUtilitariosRegistro,
		onClick: function (e) {
			var result = e.validationGroup.validate();
			if (result.isValid) {
				ActualizarLicencia();
			}
		}
	});

	$("#BtnActualizarLicenciaTodos").dxButton({
		tabIndex: 2,
		icon: 'download',
		text: "Actualizar Todos",
		type: "default",
		onClick: function (e) {
			ActualizarLicenciaTodos();
		}
	});

	function ActualizarLicencia() {

		SrvLicenciamiento.ValidacionLicencia(identificacion_tercero, true).then(function (response) {
			LoadSwalBasic('success', 'Notificación', 'Licencia actualizada correctamente.', 'btn btn-success', 'Aceptar');
		}, function errorCallback(response) {
			$('#wait').hide();
			swal.fire({
				title: 'Notificación', text: response, type: 'warning', buttonsStyling: false, confirmButtonClass: 'btn btn-warning',
			});
		});

	}

	function ActualizarLicenciaTodos() {
		SrvLicenciamiento.ELiminarJsonLicencias().then(function (response) {
			LoadSwalBasic('success', 'Notificación', 'Licencias actualizadas correctamente.', 'btn btn-success', 'Aceptar');
		}, function errorCallback(response) {
			$('#wait').hide();
			swal.fire({
				title: 'Notificación', text: response, type: 'warning', buttonsStyling: false, confirmButtonClass: 'btn btn-warning',
			});
		});

	}

});