var app_restablecer_clave = angular.module("AppRestablecerClave", ["dx", "AppSrvLicenciamiento", "AppSrvRestablecerClave"]);


var empresa_identificacion = "", usuario_id_seguridad = "", usuario_codigo = "", usuario_clave = "", usuario_clave_confirmacion = "";
var datos_licencia;
app_restablecer_clave.controller("ControllerRestablecerClave", function ($scope, $http, $location, SrvLicenciamiento, SrvRestablecerClave) {

	$('#wait').show();
	$('#ContenidoFrmCambioClave').hide();

	var clave = "";
	var formInstance;

	var formData = {
		"TxtClave": ""
	};

	try {

		if (location.search.indexOf("Nit") > -1)
			empresa_identificacion = ObtenerParametroGet('Nit');
		else
			throw new Error("Identificación de la empresa inválida");



		if (location.search.indexOf("Id") > -1) {
			usuario_id_seguridad = ObtenerParametroGet('Id');

			SrvLicenciamiento.ValidacionLicencia(empresa_identificacion).then(function (response) {

				try {

					if (response != null) {
						if (response.Notificacion != null) {
							if (response.Notificacion.Codigo != 0) {
								throw new Error(response.Notificacion.Mensaje);
							}
						}

						if (response.IP == null || response.IP == "")
							throw new Error("No se encontró registrada una dirección IP en la licencia.");
						else {

							sessionStorage.setItem("RutaServicios", response.IP);
							datos_licencia = response;

							SrvRestablecerClave.ValidarIdCambioClave(response, usuario_id_seguridad).then(function (response) {

								try {
									if (response == true) {

										$('#ContenidoFrmCambioClave').show();

										$("#summary").dxValidationSummary({});

										$("#TxtClavePrincipal").dxTextBox({
											tabIndex: 0,
											mode: "password",
											inputAttr: {
												id: "TxtClavePrincipal_cursor_",												
											},
											placeholder: "Contraseña",
											onValueChanged: function (data) {
												usuario_clave = data.value;
											},
											onInitialized: function (e) {
												setTimeout(function () {
													e.component.focus();
												}, 0);
											},
											onKeyUp: function (data) {											
												var datos = $('#TxtClavePrincipal_cursor_').val();
												if (datos.includes('+')) {
													$('#TxtClavePrincipal_cursor_').val("");
													DevExpress.ui.notify("El caracter '+' no esta permitido", 'error', 6000);													
												}
												if (datos.includes('&')) {
													$('#TxtClavePrincipal_cursor_').val("");
													DevExpress.ui.notify("El caracter '&' no esta permitido", 'error', 6000);
												}
											}
										}).dxValidator({
											validationRules: [{
												type: "required",
												message: "La contraseña es requerida."
											}]
										});

										$("#TxtClaveConfirmacion").dxTextBox({
											tabIndex: 1,
											mode: "password",
											placeholder: "Confirmación",
											onValueChanged: function (data) {
												usuario_clave_confirmacion = data.value;
											}
										}).dxValidator({
											validationRules: [{
												type: "compare",
												comparisonTarget: function () {
													var password = $("#TxtClavePrincipal").dxTextBox("instance");
													if (password) {
														return password.option("value");
													}
												},
												message: "La confirmación debe coincidir con la contraseña principal."
											},
											{
												type: "required",
												message: "La confirmación es requerida."
											}]
										});

										$("#buttonCambiarClave").dxButton({
											tabIndex: 2,
											icon: "check",
											text: "Aplicar Cambio",
											type: "default",
											useSubmitBehavior: true
										});

										$scope.onFormSubmit = function (e) {

											SrvRestablecerClave.RestablecerClave(datos_licencia, usuario_id_seguridad, usuario_clave_confirmacion).then(function (response) {

												var mensaje_notificacion = "";

												if (response == true)
													mensaje_notificacion = "La contraseña ha sido restablecida exitosamente.";
												else
													mensaje_notificacion = "La contraseña no fue restablecida, por favor intente nuevamente";

												CargarAlerta('Solicitud Éxitosa', mensaje_notificacion, 'success', 'btn btn-success');
											});

										};

									}
								} catch (e) {

									CargarAlerta('Notificación', e.message, 'warning', 'btn btn-warning');
								}

							}, function errorCallback(response) {
								CargarAlerta('Notificación', response, 'warning', 'btn btn-warning');
							});
						}
					}
					else
						throw new Error("No se encontró la licencia de uso del producto.");

				} catch (e) {
					CargarAlerta('Notificación', e.message, 'warning', 'btn btn-warning');
				}


			}, function errorCallback(response) {
				CargarAlerta('Notificación', response, 'warning', 'btn btn-warning');
			});

		} else
			throw new Error("ID de seguridad inválido");

	} catch (e) {
		CargarAlerta('Notificación', e.message, 'warning', 'btn btn-warning');
	}



	function CargarAlerta(titulo_alerta, mensaje_alerta, tipo_alerta, clase_boton) {
		$('#wait').hide();

		swal.fire({
			title: titulo_alerta,
			text: mensaje_alerta,
			type: tipo_alerta,
			buttonsStyling: false,
			confirmButtonClass: clase_boton,
			confirmButtonText: 'Aceptar',
		}).then(function (result) {
			if (result.value) {
				window.location.assign("Autenticacion.html");
			}
		});
	}


});