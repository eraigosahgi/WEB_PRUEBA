var app_autenticacion = angular.module("AppAutenticacion", ["dx", "AppSrvLicenciamiento", "AppSrvAutenticacion"]);


var empresa_identificacion = "", usuario_codigo = "", usuario_clave = "";
app_autenticacion.controller("ControllerAutenticacion", function ($scope, $http, $location, SrvLicenciamiento, SrvAutenticacion) {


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
		text: "INGRESAR",
		stylingMode: "outlined",
		type: "danger",
		useSubmitBehavior: true,
		validationGroup: "DatosAutenticacion"
	};


	$scope.onFormSubmit = function (e) {
		$('#wait').show();

		empresa_identificacion = $('input:text[name=EmpresaIdentificacion]').val();
		usuario_codigo = $('input:text[name=UsuarioCodigo]').val();
		usuario_clave = $('input:password[name=UsuarioClave]').val();

		//ValidarLicencia
		//Validar respuesta licencia (Notificacion)
		//Almacenar ruta api.
		//Validar
		//Consumir Api para generar token
		//almacenar token


		var tzoffset = (new Date()).getTimezoneOffset() * 60000;
		var fecha_actual = (new Date(Date.now() - tzoffset)).toISOString().slice(0, -1);

		var objeto_peticion = {
			//CodigoAplicativo: "14",
			IdentificacionEmpresa: empresa_identificacion,
			EdicionAplicativo: 0
		};

		var datos_licencia = {
			//Version: "202014",
			CodigoCompania: "1",
			//CodigoAplicativo: "14",
			FechaConsulta: fecha_actual,
			IdentificacionEmpresa: empresa_identificacion,
		};

		SrvLicenciamiento.ValidacionLicencia(objeto_peticion, datos_licencia).then(function (response) {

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
									console.log(response);

									if (response != null) {

										if (response.Notificacion != null)
											throw new Error(response.Notificacion.Mensaje);
										else {
											if (response.JwtToken != null && response.JwtToken != "") {
												sessionStorage.setItem("Token", response.JwtToken);
												sessionStorage.setItem("Menu", response.Menu);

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


});
