app.controller('ControllerCambioClaveComprador', function ControllerCambioClaveComprador($scope, $rootScope, $http, $location, SrvEcommerceComprador) {

	var correo_comprador = null;

	var correo_comprador = sessionStorage.getItem("CorreoComprador"), codigo_verificacion = "", clave_comprador = "";

	var summary_ValidarCamposSolicitarClave = "summary_ValidarCamposSolicitarClave", correo_comprador = "";
	$("#summary_ValidarCamposSolicitarClave").dxValidationSummary({ validationGroup: summary_ValidarCamposSolicitarClave });

	var summary_ValidarCamposCambioClave = "summary_ValidarCamposCambioClave";
	$("#summary_ValidarCamposCambioClave").dxValidationSummary({ validationGroup: summary_ValidarCamposCambioClave });

	function BtnCambioClaveComprador() {
		var datos = {
			correo_comprador: correo_comprador,
			codigo_verificacion: codigo_verificacion,
			clave_comprador: clave_comprador,
		};

		SrvEcommerceComprador.CambiarClave(datos).then(function (data) {

			LoadSwalBasic('info', 'Notificación', 'Tu clave ha sido actualizada con éxito.', 'btn btn-info', 'Aceptar');

			if (sessionStorage.getItem("IdUser") != null && sessionStorage.getItem("IdUser") != undefined)
				$rootScope.CerrarFormulario();
			else
				$rootScope.CargarFormAutenticacion();

		}, function errorCallback(response) {
			$('#wait').hide();
			swal.fire({
				title: 'Notificación', text: response, type: 'warning', buttonsStyling: false, confirmButtonClass: 'btn btn-warning',
			});
		});
	}

	function BtnSolicitarCambioClaveComprador() {
		SrvEcommerceComprador.EnviarCodigoVerificacion(correo_comprador, false).then(function (data) {

			sessionStorage.setItem("CorreoComprador", correo_comprador);

			LoadSwalBasic('info', 'Notificación', 'Se ha enviado el código de verificación a ' + correo_comprador + ".", 'btn btn-info', 'Aceptar');
			$rootScope.CargarFormRestablecerClave(1);

		}, function errorCallback(response) {
			$('#wait').hide();
			swal.fire({
				title: 'Notificación', text: response, type: 'warning', buttonsStyling: false, confirmButtonClass: 'btn btn-warning',
			});
		});
	}

	$("#BtnCambioClaveComprador").dxButton({
		value: null,
		tabIndex: 2,
		type: 'default',
		text: 'Aplicar Cambios',
		icon: 'save',
		useSubmitBehavior: false,
		validationGroup: summary_ValidarCamposCambioClave,
		onClick: function (e) {
			var result = e.validationGroup.validate();
			if (result.isValid) {
				BtnCambioClaveComprador();
			}
		}
	});

	$("#BtnSolicitarCambioClaveComprador").dxButton({
		tabIndex: 2,
		type: 'default',
		text: 'Solicitar Cambio',
		icon: 'message',
		useSubmitBehavior: false,
		validationGroup: summary_ValidarCamposSolicitarClave,
		onClick: function (e) {
			var result = e.validationGroup.validate();
			if (result.isValid) {
				BtnSolicitarCambioClaveComprador();
			}
		}
	});

	//Carga el formulario para el cambio de contraseña
	//1: restablecer contraseña - 2: validar cuenta
	$rootScope.CargarFormRestablecerClave = function (tipo_proceso) {

		correo_comprador = sessionStorage.getItem("CorreoComprador");

		if (tipo_proceso == 1) {
			$('#LblTituloRestablecerClave').text("Restablecer Mi Contraseña");
			$('#LblTxtRestablecerClave').text("");
		} else if (tipo_proceso == 2) {
			$('#LblTituloRestablecerClave').text("Valida tu Cuenta");
			$('#LblTxtRestablecerClave').text("Verifica tu identidad para mantener la seguridad de la cuenta. Hemos enviado el código de Verificación a " + correo_comprador);
		}

		$rootScope.OcultarPaneles();
		$("#PnlRestablecerClaveComprador").show();

		if (sessionStorage.getItem("IdUser") != null && sessionStorage.getItem("IdUser") != undefined)
			$rootScope.CrearMenu();

		$("#PanelSolicitarCambioClave").hide();
		$("#PanelCambiarClave").show();

		$("#TxtCorreoCambioClave").dxTextBox({
			value: null,
			tabIndex: 0,
			value: (correo_comprador != undefined) ? correo_comprador : "",
			placeholder: 'Correo Electrónico',
			onValueChanged: function (data) {
				correo_comprador = data.value;
			},
		}).dxValidator({
			validationGroup: summary_ValidarCamposCambioClave,
			validationRules: [{
				type: "required",
				message: "El campo es obligatorio."
			}, {
				type: "email",
				message: "El campo no tiene el formato correcto."
			}]
		});

		$("#TxtClaveCambio").dxTextBox({
			value: null,
			tabIndex: 1,
			mode: "password",
			placeholder: "Contraseña",
			onValueChanged: function (data) {
				clave_comprador = data.value;
			},
			onInitialized: function (e) {
				setTimeout(function () {
					e.component.focus();
				}, 0);
			}
		}).dxValidator({
			validationGroup: summary_ValidarCamposCambioClave,
			validationRules: [{
				type: "required",
				message: "La contraseña es requerida."
			}]
		});

		$("#TxtClaveConfirmacionCambio").dxTextBox({
			value: null,
			tabIndex: 1,
			mode: "password",
			placeholder: "Confirmación Contraseña",
			onValueChanged: function (data) {
				clave_comprador = data.value;
			},
		}).dxValidator({
			validationGroup: summary_ValidarCamposCambioClave,
			validationRules: [{
				type: "compare",
				comparisonTarget: function () {
					var password = $("#TxtClaveCambio").dxTextBox("instance");
					if (password) {
						return password.option("value");
					}
				},
				message: "La confirmación debe coincidir con la contraseña principal."
			}, {
				type: "required",
				message: "La Confirmación es requerida."
			}]
		});

		$("#TxtCodigoCambioClave").dxTextBox({
			value: null,
			placeholder: 'Código de Verificación',
			onValueChanged: function (data) {
				codigo_verificacion = data.value;
			}
		}).dxValidator({
			validationGroup: summary_ValidarCamposCambioClave,
			validationRules: [{
				type: "required",
				message: "El campo es obligatorio."
			}]
		});

	}

	//Envía el correo con el código de verificación y carga el formulario para el cambio de clave.
	$rootScope.SolicitarCambioClave = function () {

		$rootScope.OcultarPaneles();
		$("#PnlRestablecerClaveComprador").show();

		if (sessionStorage.getItem("IdUser") != null && sessionStorage.getItem("IdUser") != undefined)
			$rootScope.CrearMenu();

		$("#PanelSolicitarCambioClave").show();
		$("#PanelCambiarClave").hide();

		if (sessionStorage.getItem("CorreoComprador") != null && sessionStorage.getItem("CorreoComprador") != undefined)
			correo_comprador = sessionStorage.getItem("CorreoComprador");

		$("#TxtCorreoSolicitarCambioClave").dxTextBox({
			value: correo_comprador,
			tabIndex: 1,
			placeholder: 'Correo Electrónico',
			onValueChanged: function (data) {
				correo_comprador = data.value;
			}
		}).dxValidator({
			validationGroup: summary_ValidarCamposSolicitarClave,
			validationRules: [{
				type: "required",
				message: "El campo es obligatorio."
			}, {
				type: "email",
				message: "El campo no tiene el formato correcto."
			}]
		});

	}


});