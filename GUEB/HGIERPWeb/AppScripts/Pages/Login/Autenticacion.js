var app_autenticacion = angular.module("AppAutenticacion", ["dx", "AppSrvLicenciamiento", "AppSrvAutenticacion", "AppSrvRestablecerClave", "AppSrvUsuarios"]);


var empresa_identificacion = "", usuario_codigo = "", usuario_clave = "";
app_autenticacion.controller("ControllerAutenticacion", function ($scope, $http, $location, SrvLicenciamiento, SrvAutenticacion, SrvRestablecerClave, SrvUsuarios) {


	$("#summary").dxValidationSummary({});


	$("#TxtEmpresaIdentificacion").dxTextBox({
		tabIndex: 1000,
		mode: "text",
		placeholder: "Identificación Empresa",
		onValueChanged: function (data) {
			empresa_identificacion = data.value;
		},
		onInitialized: function (e) {
			setTimeout(function () {
				e.component.focus();
			}, 0);
		}
	}).dxValidator({
		validationRules: [{
			type: "required",
			message: "La identificación de la empresa es requerida."
		}, {
			//Valida que el campo solo contenga números
			type: "pattern",
			pattern: "^[0-9]+$",
			message: "La identificación de la empresa no debe contener letras ni caracteres especiales."
		}]
	});


	$("#TxtUsuarioCodigo").dxTextBox({
		tabIndex: 1001,
		mode: "text",
		placeholder: "Usuario",
		onValueChanged: function (data) {
			usuario_codigo = data.value;
		}
	}).dxValidator({
		validationRules: [{
			type: "required",
			message: "El usuario es requerido."
		}]
	});


	$("#TxtUsuarioClave").dxTextBox({
		tabIndex: 1002,
		mode: "password",
		placeholder: "Contraseña",
		onValueChanged: function (data) {
			usuario_clave = data.value;
		}
	}).dxValidator({
		validationRules: [{
			type: "required",
			message: "La contraseña es requerida."
		}]
	});


	$("#buttonAutenticar").dxButton({
		tabIndex: 1003,
		icon: "arrowright",
		text: "Ingresar",
		type: "default",
		useSubmitBehavior: true
	});


	$scope.onFormSubmit = function (e) {
		$('#wait').show();

		//empresa_identificacion = $('input:text[name=EmpresaIdentificacion]').val();
		//usuario_codigo = $('input:text[name=UsuarioCodigo]').val();
		//usuario_clave = $('input:password[name=UsuarioClave]').val();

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

										if (response.Notificacion != null) {
											var datos;

											try {
												datos = JSON.parse(response.Notificacion.Mensaje);
												UsuariosConectados(datos.Usuarios);
												console.log(datos.respuesta_token.JwtToken);
												sessionStorage.setItem("Token", datos.respuesta_token.JwtToken);
												abrirModal("modal_No_hay_Conexiones_Disponibles");
											} catch (e) {
												datos = response.Notificacion;
												throw new Error(datos.Mensaje);
											}

										} else {
											if (response.JwtToken != null && response.JwtToken != "") {
												SessionStorageToken(response);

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



	/* MODAL RESTABLECER CONTRASEÑA */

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
						tabIndex: 10,
						onInitialized: function (e) {
							setTimeout(function () {
								e.component.focus();
							}, 0);
						}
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
						tabIndex: 11,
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


		$("#BtnCerrarModal").dxButton({
			icon: "close",
			text: "Cerrar",
			type: "normal",
			onClick: function (e) {
				cerrarModal('modal_solicitar_cambio_clave');
			}
		});


		$scope.BtnSolicitarCambio = {
			text: "Solicitar",
			icon: "check",
			type: "default",
			tabIndex: 12,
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
							}, function errorCallback(response) {
								$('#wait').hide();
								cerrarModal("modal_solicitar_cambio_clave");
								swal.fire({
									title: 'Notificación', text: response, type: 'warning', buttonsStyling: false, confirmButtonClass: 'btn btn-warning',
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


	var AlmacenUsuariosConectados = new DevExpress.data.ArrayStore({
		key: "Codigo"		
	});

	function UsuariosConectados(data) {

		AlmacenUsuariosConectados = new DevExpress.data.ArrayStore({
			key: "Codigo",
			data: data
		});

		$("#Grid_Conexiones_Disponibles").dxDataGrid({
			dataSource: {
				store: AlmacenUsuariosConectados,
				reshapeOnPush: true
			},
			keyExpr: "Codigo",
			showBorders: true,
			selection: {
				mode: "single"
			},
			onSelectionChanged: function (selectedItems) {
				var data = selectedItems.selectedRowsData[0];

				$("#Btn_Descontar_Usuario").dxButton({
					text: "Desconectar",
					onClick: function (e) {
						SrvUsuarios.DesconectarUsuario(data.Codigo).then(function (response) {
							//cerrarModal("modal_No_hay_Conexiones_Disponibles");
							swal.fire({ title: 'Notificación', text: "Usuario " + data.Usuario + " desconectado de manera correcta", type: 'sussess', buttonsStyling: false, confirmButtonClass: 'btn btn-success' });

							AlmacenUsuariosConectados.push([{
								type: "remove",
								key: data.Codigo
							}]);
						});
					}
				});

			},
			columns: [
			{
				dataField: "Codigo",
				caption: "Codigo",
				width: "30%"
			}, {
				caption: "Usuario",
				dataField: "Usuario"
			}]
		});






	}



});
