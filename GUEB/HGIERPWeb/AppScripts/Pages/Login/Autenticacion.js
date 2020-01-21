var app_autenticacion = angular.module("AppAutenticacion", ["dx", "AppSrvLicenciamiento", "AppSrvAutenticacion", "AppSrvRestablecerClave"]);


var empresa_identificacion = "", usuario_codigo = "", usuario_clave = "";
app_autenticacion.controller("ControllerAutenticacion", function ($scope, $http, $location, SrvLicenciamiento, SrvAutenticacion, SrvRestablecerClave) {


	//Configuración del formulario de autenticación
	$scope.formAutenticacion = {
		readOnly: false,
		showColonAfterLabel: true,
		showValidationSummary: true,
		validationGroup: "DatosAutenticacion",
		onInitialized: function (e) {
			formInstance = e.component;
		},
		//Fomulario Autenticación
		items: [{
			itemType: "group",
			items: [
				//Configuración campo de identificación de la empresa.
				{
					dataField: "EmpresaIdentificacion",
					editorType: "dxTextBox",
					label: {
						visible: false
					},
					editorOptions: {
						placeholder: 'Identificación Empresa',
						showClearButton: true,
					},
					validationRules: [{
						type: "required",
						message: "La identificación de la empresa es requerida."
					}, {
						//Valida que el campo solo contenga números
						type: "pattern",
						pattern: "^[0-9]+$",
						message: "La identificación de la empresa no debe contener letras ni caracteres especiales."
					}]
				},
				//Configuración campo de usuario.
				{
					dataField: "UsuarioCodigo",
					editorType: "dxTextBox",
					label: {
						visible: false
					},
					editorOptions: {
						placeholder: 'Usuario',
						showClearButton: true,
					},
					validationRules: [{
						type: "required",
						message: "El usuario es requerido."
					}]
				},
				//Configuración campo clave de acceso.
				{
					dataField: "UsuarioClave",
					editorType: "dxTextBox",
					label: {
						visible: false
					},
					editorOptions: {
						mode: "password",
						showClearButton: true,
						placeholder: 'Contraseña'
					},
					validationRules: [{
						type: "required",
						message: "La contraseña es requerida."
					}]
				},
			]
		}
		]
	};

	$scope.buttonAutenticar = {
		text: "Ingresar",
		icon: "arrowright",
		type: "default",
		useSubmitBehavior: true,
		validationGroup: "DatosAutenticacion"
	};


	$scope.onFormSubmit = function (e) {
		$('#wait').show();

		empresa_identificacion = $('input:text[name=EmpresaIdentificacion]').val();
		usuario_codigo = $('input:text[name=UsuarioCodigo]').val();
		usuario_clave = $('input:password[name=UsuarioClave]').val();

		SrvLicenciamiento.ValidacionLicencia(empresa_identificacion).then(function (response) {

			try {

				if (response != null) {
					if (response.Notificacion != null) {
						if (response.Notificacion.Codigo != 0) {
							throw new Error(response.Notificacion.Mensaje);
						}
					}

					if (response.DatosAdicionales != null) {
						if (response.DatosAdicionales.RutaServiciosWeb == null || response.DatosAdicionales.RutaServiciosWeb == "")
							throw new Error("No se encontró registrada una dirección IP en la licencia.");
						else {

							sessionStorage.setItem("RutaServicios", response.DatosAdicionales.RutaServiciosWeb);


							SrvAutenticacion.Authentication(empresa_identificacion, usuario_codigo, usuario_clave, response).then(function (response) {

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

												window.location.assign("../../Masters/Master.html");

											} else
												throw new Error("Autenticación inválida.");
										}

									}
								} catch (e) {
									$('#wait').hide();
									swal.fire({
										title: 'Notificación', text: e.message, type: 'warning', buttonsStyling: false, confirmButtonClass: 'btn btn-warning',//cancelButtonClass: 'btn btn-light'
									});
								}

							}, function errorCallback(response) {
								$('#wait').hide();
								swal.fire({
									title: 'Notificación', text: response, type: 'warning', buttonsStyling: false, confirmButtonClass: 'btn btn-warning',
								});
							});
						}
					}
				}
				else
					throw new Error("No se encontró la licencia de uso del producto.");

			} catch (e) {
				$('#wait').hide();
				swal.fire({
					title: 'Notificación', text: e.message, type: 'warning', buttonsStyling: false, confirmButtonClass: 'btn btn-warning',//cancelButtonClass: 'btn btn-light'
				});
			}


		}, function errorCallback(response) {
			$('#wait').hide();
			swal.fire({
				title: 'Notificación', text: response, type: 'warning', buttonsStyling: false, confirmButtonClass: 'btn btn-warning',
			});
		});



	};



	$scope.AbirModalCambioClave = function () {

		abrirModal('modal_solicitar_cambio_clave');

		$scope.formRestablecerClave = {

			readOnly: false,
			showColonAfterLabel: true,
			showValidationSummary: true,
			validationGroup: "DatosRestablecerClave",
			onInitialized: function (e) {
				formInstance = e.component;
			},
			items: [{
				itemType: "group",
				items: [
				//Configuración campo de identificación de la empresa.
				{
					dataField: "EmpresaIdentificacionRestablecer",
					editorType: "dxTextBox",
					label: {
						visible: false
					},
					editorOptions: {
						placeholder: 'Identificación Empresa',
						showClearButton: true,
					},
					validationRules: [{
						type: "required",
						message: "La identificación de la empresa es requerida."
					}, {
						//Valida que el campo solo contenga números
						type: "pattern",
						pattern: "^[0-9]+$",
						message: "La identificación de la empresa no debe contener letras ni caracteres especiales."
					}]
				},
				//Configuración campo de usuario.
				{
					dataField: "UsuarioCodigoRestablecer",
					editorType: "dxTextBox",
					label: {
						visible: false
					},
					editorOptions: {
						placeholder: 'Usuario',
						showClearButton: true,
					},
					validationRules: [{
						type: "required",
						message: "El usuario es requerido."
					}]
				},
				]
			}

			]
		};

		$scope.BtnCerrarModal = {
			text: "Cerrar",
		};

		$scope.BtnSolicitarCambio = {
			text: "Solicitar",
			icon: "arrowright",
			type: "default",
			useSubmitBehavior: true,
			validationGroup: "DatosRestablecerClave"
		};
	};

	$scope.onFormSubmitClave = function (e) {
		$('#wait').show();

		var doc_empresa = $('input:text[name=EmpresaIdentificacionRestablecer]').val();
		var cod_usuario = $('input:text[name=UsuarioCodigoRestablecer]').val();

		SrvLicenciamiento.ValidacionLicencia(doc_empresa).then(function (response) {

			try {

				if (response != null) {
					if (response.Notificacion != null) {
						if (response.Notificacion.Codigo != 0) {
							throw new Error(response.Notificacion.Mensaje);
						}
					}

					if (response.DatosAdicionales != null) {
						if (response.DatosAdicionales.RutaServiciosWeb == null || response.DatosAdicionales.RutaServiciosWeb == "")
							throw new Error("No se encontró registrada una dirección IP en la licencia.");
						else {

							sessionStorage.setItem("RutaServicios", response.DatosAdicionales.RutaServiciosWeb);

							var url_redireccion = location.origin + '/Views/Pages/Login/RestablecerClave.Html';

							SrvRestablecerClave.UsuarioSolicitarCambioClave(response, doc_empresa, cod_usuario, url_redireccion).then(function (response) {
								cerrarModal("modal_solicitar_cambio_clave");
								swal.fire({
									title: 'Solicitud Éxitosa', text: 'Se ha enviado un correo electrónico a la siguiente dirección: "' + response[0].StrMail + '" para el restablecimiento de la contraseña de su cuenta.', type: 'success', buttonsStyling: false, confirmButtonClass: 'btn btn-success',
								});
							});


						}
					}
				}
			} catch (e) {
				$('#wait').hide();
				cerrarModal("modal_solicitar_cambio_clave");
				swal.fire({
					title: 'Notificación', text: e.message, type: 'warning', buttonsStyling: false, confirmButtonClass: 'btn btn-warning',
				});
			}

		}, function errorCallback(response) {
			$('#wait').hide();
			cerrarModal("modal_solicitar_cambio_clave");
			swal.fire({
				title: 'Notificación', text: response, type: 'warning', buttonsStyling: false, confirmButtonClass: 'btn btn-warning',
			});
		});

	};


});
