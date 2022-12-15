app.controller('ControllerVerificarCuentaComprador', function ControllerVerificarCuentaComprador($scope, $rootScope, $http, $location, SrvEcommerceComprador) {

	var summary_ValidarCorreoComprador = "summary_ValidarCorreoComprador";
	$("#summary_ValidarCorreoComprador").dxValidationSummary({ validationGroup: summary_ValidarCorreoComprador });

	var ValidarExitenciaCorreoComprador = "ValidarExitenciaCorreoComprador", correo_comprador = "";
	$("#summary_ValidarExitenciaCorreoComprador").dxValidationSummary({ validationGroup: ValidarExitenciaCorreoComprador });

	var correo_comprador = "", codigo_verificacion = "";

	function BtnValidarCuenta() {
		var datos = {
			correo_comprador: correo_comprador,
			codigo_verificacion: codigo_verificacion
		};

		SrvEcommerceComprador.ValidarCorreo(datos).then(function (data) {

			LoadSwalBasic('info', 'Notificación', 'Tu cuenta ha sido validada con éxito.', 'btn btn-info', 'Aceptar');

			$rootScope.SessionComprador(data);

			setTimeout(function () {
				//window.location.assign('/Views/Pages/Ecommerce/Tienda.html');
				window.location.assign('/');
			}, 1000);

		}, function errorCallback(response) {
			$('#wait').hide();
			swal.fire({
				title: 'Notificación', text: response, type: 'warning', buttonsStyling: false, confirmButtonClass: 'btn btn-warning',
			});
		});
	}

	function BtnValidarExistenciaComprador() {
		SrvEcommerceComprador.ValidarExistencia(correo_comprador).then(function (data) {

			sessionStorage.setItem("CorreoComprador", correo_comprador);

			/// 1: Cuenta validada, carga formulario de Autenticación.
			/// 2: No se encuentra validado el correo, envía mail con código de seguridad y carga formulario de verificación de cuenta.
			/// 3: no se encuentra registrado, carga formulario de registro.
			if (data == 1) {
				LoadSwalBasic('info', 'Notificación', 'Tu cuenta ya ha sido validada.', 'btn btn-info', 'Aceptar');
				$rootScope.CargarFormAutenticacion();
			}
			else if (data == 2) {
				$rootScope.CargarFormValidarCuenta();
			}
			else if (data == 3) {
				LoadSwalBasic('info', 'Notificación', 'No te encuentras registrado.', 'btn btn-info', 'Aceptar');
				$rootScope.CargarFormRegistrarComprador();
			}

		}, function errorCallback(response) {
			$('#wait').hide();
			swal.fire({
				title: 'Notificación', text: response, type: 'warning', buttonsStyling: false, confirmButtonClass: 'btn btn-warning',
			});
		});
	}

	$("#BtnValidarCuenta").dxButton({
		type: 'default',
		text: 'Verificar',
		useSubmitBehavior: false,
		validationGroup: summary_ValidarCorreoComprador,
		onClick: function (e) {
			var result = e.validationGroup.validate();
			if (result.isValid) {
				BtnValidarCuenta();
			}
		}
	});

	

	//Carga el formulario para ingresar el código de validación y verificar la cuenta.
	$rootScope.CargarFormValidarCuenta = function () {

		$rootScope.OcultarPaneles();
		$("#PnlVerificarCuentaComprador").show();

		correo_comprador = sessionStorage.getItem("CorreoComprador");
		$scope.CorreoCompradorValidarCuenta = sessionStorage.getItem("CorreoComprador");

		$rootScope.CargarFormRestablecerClave(2);

	};

	//Valida si el comprador ya existe, si se encuentra sin validar o si debe ser registrado.
	$rootScope.ValidarExitenciaComprador = function () {
		$rootScope.OcultarPaneles();
		$("#PnlDetalleOrden").show();
		$("#PanelFinalizarOrden").hide();
		$("#PanelValidarExistenciaComprador").show();

		$("#TxtCorreoCompradorContinuar").dxTextBox({
			value: null,
			placeholder: 'Correo Electrónico',
			onValueChanged: function (data) {
				correo_comprador = data.value;
			}
		}).dxValidator({
			validationGroup: ValidarExitenciaCorreoComprador,
			validationRules: [{
				type: "required",
				message: "El campo es obligatorio."
			}, {
				type: "email",
				message: "El campo no tiene el formato correcto."
			}]
		});

		$("#BtnValidarExistenciaComprador").dxButton({
			type: 'default',
			text: 'Continuar',
			icon: 'arrowright',
			useSubmitBehavior: false,
			validationGroup: ValidarExitenciaCorreoComprador,
			onClick: function (e) {
				var result = e.validationGroup.validate();
				if (result.isValid) {
					BtnValidarExistenciaComprador();
				}
			}
		});
	}

	//Carga el formulario de comprador y el detalle de la compra, no requiere autenticación.
	$rootScope.ContinuarSinRegistro = function () {
		var seleccion_session = localStorage.getItem("SeleccionEcommerce");
		if (seleccion_session == null || seleccion_session == undefined || seleccion_session == '') {

			LoadSwalBasic('info', 'Notificación', 'Debe seleccionar al menos un producto para continuar.', 'btn btn-info', 'Aceptar');
		}
		else {
			$rootScope.OcultarPaneles();
			$("#PnlConfirmarCompra").show();
			$("#PnlDetalleOrden").hide();
			$rootScope.ConfirmarCompraCargarResumenCarrito();
		}
	}

	//Realiza el envío de la notificación de validación de la cuenta.
	$rootScope.EnviarCodigoVerificacion = function (valida_cuenta) {

		var correo_comprador = sessionStorage.getItem("CorreoComprador");

		SrvEcommerceComprador.EnviarCodigoVerificacion(correo_comprador, valida_cuenta).then(function (data) {
			LoadSwalBasic('info', 'Notificación', 'Se ha enviado el código de verificación a ' + correo_comprador + ".", 'btn btn-info', 'Aceptar');
		}, function errorCallback(response) {
			$('#wait').hide();
			swal.fire({
				title: 'Notificación', text: response, type: 'warning', buttonsStyling: false, confirmButtonClass: 'btn btn-warning',
			});
		});
	}

});