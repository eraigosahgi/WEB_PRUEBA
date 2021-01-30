app.controller('ControllerRegistroComprador', function ControllerRegistroComprador($scope, $rootScope, $http, $location, SrvComboTabla, SrvEcommerceComprador, SrvCiudades, SrvDatosFijos) {
	var Proceso = "Nuevo";
	SrvComboTabla.ObtenerFiltro({
		Nombre: 'Tipo_Identificacion_Registro',
		Titulo: 'Tipo Identificación',
		ValidarVacio: true,
		index: 10000,
		LargoCodigo: 3,
		LargoTexto: 9,
		Grupo_Validacion: summary_ValidarCamposRegistro,
	}).then(function (Datos) {
		$scope.txtRegistroCTipoId = Datos;
	});

	SrvComboTabla.ObtenerFiltro({
		Nombre: 'Departamento_Registro',
		Titulo: 'Dapartamento',
		ValidarVacio: true,
		index: 100009,
		LargoCodigo: 3,
		LargoTexto: 9,
		Nombre_Function: "TeclaEnterRegistroCDepartamento();",
		Grupo_Validacion: summary_ValidarCamposRegistro,
	}).then(function (Datos) {
		$scope.txtRegistroCDepartamento = Datos;
	});

	SrvComboTabla.ObtenerFiltro({
		Nombre: 'Ciudad_Registro',
		Titulo: 'Ciudad',
		ValidarVacio: true,
		index: 1000010,
		LargoCodigo: 3,
		LargoTexto: 9,
		Grupo_Validacion: summary_ValidarCamposRegistro,
	}).then(function (Datos) {
		$scope.txtRegistroCCiudad = Datos;
	});

	function GestionarComprador() {

		if (Proceso == "Nuevo") {

			var ObjEcommerceComprador = ({
				StrTipoId: txt_hgi_Tipo_Identificacion_Registro,
				IntIdentificacion: $("#txtRegistroCIdentificacion").dxNumberBox("instance").option().value,
				StrNombres: $("#txtRegistroCNombres").dxTextBox("instance").option().value,
				StrApellidos: $("#txtRegistroCApellidos").dxTextBox("instance").option().value,
				StrTelefono: $("#txtRegistroCTelefono").dxTextBox("instance").option().value,
				StrMail: $("#txtRegistroCCorreo").dxTextBox("instance").option().value,
				StrDireccion: $("#txtRegistroCDireccion").dxTextArea("instance").option().value,
				StrCodPostal: $("#txtRegistroCCodPostal").dxTextBox("instance").option().value,
				StrCiudad: txt_hgi_Ciudad_Registro,
				StrClave: $("#txtRegistroCConfirmacion").dxTextBox("instance").option().value,
			});

			SrvEcommerceComprador.Insertar(ObjEcommerceComprador).then(function (data) {

				sessionStorage.setItem("CorreoComprador", data.StrMail);
				$rootScope.EnviarCodigoVerificacion();
				$rootScope.CargarFormValidarCuenta();

			}, function errorCallback(response) {
				$('#wait').hide();
				swal.fire({
					title: 'Notificación', text: response, type: 'warning', buttonsStyling: false, confirmButtonClass: 'btn btn-warning',
				});
			});
		}

		if (Proceso == "Editar") {

			var ObjEcommerceComprador = ({
				Guid: sessionStorage.getItem("IdUser"),
				StrTipoId: txt_hgi_Tipo_Identificacion_Registro,
				IntIdentificacion: $("#txtRegistroCIdentificacion").dxNumberBox("instance").option().value,
				StrNombres: $("#txtRegistroCNombres").dxTextBox("instance").option().value,
				StrApellidos: $("#txtRegistroCApellidos").dxTextBox("instance").option().value,
				StrTelefono: $("#txtRegistroCTelefono").dxTextBox("instance").option().value,
				StrMail: $("#txtRegistroCCorreo").dxTextBox("instance").option().value,
				StrDireccion: $("#txtRegistroCDireccion").dxTextArea("instance").option().value,
				StrCodPostal: $("#txtRegistroCCodPostal").dxTextBox("instance").option().value,
				StrCiudad: txt_hgi_Ciudad_Registro,
			});

			SrvEcommerceComprador.Actualizar(ObjEcommerceComprador).then(function (data) {

				LoadSwalBasic('success', 'Notificación', 'Tus datos han sido actualizados.', 'btn btn-info', 'Aceptar');

			}, function errorCallback(response) {
				$('#wait').hide();
				swal.fire({
					title: 'Notificación', text: response, type: 'warning', buttonsStyling: false, confirmButtonClass: 'btn btn-warning',
				});
			});

		}
	}

	function CargarDatosComprador() {

		SrvEcommerceComprador.Obtener(sessionStorage.getItem("IdUser")).then(function (data) {

			Bloquear_Tipo_Identificacion_Registro();
			Set_Tipo_Identificacion_Registro(data.StrTipoId);
			$("#txtRegistroCIdentificacion").dxNumberBox({ value: data.IntIdentificacion, disabled: true });
			$("#txtRegistroCNombres").dxTextBox({ value: data.StrNombres });
			$("#txtRegistroCApellidos").dxTextBox({ value: data.StrApellidos });
			$("#txtRegistroCTelefono").dxTextBox({ value: data.StrTelefono });
			$("#txtRegistroCCorreo").dxTextBox({ value: data.StrMail });
			$("#txtRegistroCDireccion").dxTextArea({ value: data.StrDireccion });
			$("#txtRegistroCCodPostal").dxTextBox({ value: data.StrCodPostal });
			Set_Departamento_Registro(data.StrDepartamento);
			Set_Ciudad_Registro(data.StrCiudad);

		}, function errorCallback(response) {
			$('#wait').hide();
			swal.fire({
				title: 'Notificación', text: response, type: 'warning', buttonsStyling: false, confirmButtonClass: 'btn btn-warning',
			});
		});
	}

	$("#BtnRegistrarComprador").dxButton({
		tabIndex: 1000014,
		text: "Registrarme",
		type: "default",
		icon: 'save',
		validationGroup: summary_ValidarCamposRegistro,
		onClick: function (e) {
			var result = e.validationGroup.validate();
			if (result.isValid) {
				GestionarComprador();
			}
		}
	});

	var summary_ValidarCamposRegistro = "summary_ValidarCamposRegistro";
	$("#summary_ValidarCamposRegistro").dxValidationSummary({ validationGroup: summary_ValidarCamposRegistro });

	$rootScope.CargarFormRegistrarComprador = function () {

		$rootScope.OcultarPaneles();
		$("#PnlRegistroComprador").show();

		if (sessionStorage.getItem("IdUser") != null && sessionStorage.getItem("IdUser") != undefined)
			$rootScope.CrearMenu();
					
		$("#txtRegistroCIdentificacion").dxNumberBox({
			tabIndex: 100001,
			value: "",
		}).dxValidator({
			validationGroup: summary_ValidarCamposRegistro,
			validationRules: [{
				type: "required",
				message: "La Identificación es requerida"
			},
			]
		});

		$("#txtRegistroCNombres").dxTextBox({
			tabIndex: 100002,
		}).dxValidator({
			validationGroup: summary_ValidarCamposRegistro,
			validationRules: [{
				type: "required",
				message: "Debe Indicar el nombre"
			}, {
				type: "stringLength",
				max: 50,
				min: 1,
				message: "El nombre no puede ser mayor a 50 caracteres"
			}]
		});

		$("#txtRegistroCApellidos").dxTextBox({
			tabIndex: 100003,
		}).dxValidator({
			validationGroup: summary_ValidarCamposRegistro,
			validationRules: [{
				type: "required",
				message: "Debe Indicar el nombre"
			}, {
				type: "stringLength",
				max: 50,
				min: 1,
				message: "El nombre no puede ser mayor a 50 caracteres"
			}]
		});

		$("#txtRegistroCCorreo").dxTextBox({
			tabIndex: 100004,
		}).dxValidator({
			validationGroup: summary_ValidarCamposRegistro,
			validationRules: [{
				type: "required",
				message: "El Correo es requerido."
			},
			{
				type: "email",
				message: "Correo invalido"
			}]
		});

		$("#txtRegistroCTelefono").dxTextBox({
			tabIndex: 100005,
		}).dxValidator({
			validationGroup: summary_ValidarCamposRegistro,
			validationRules: [{
				type: "required",
				message: "El Teléfono es requerido."
			}]
		});

		$("#txtRegistroCDireccion").dxTextArea({
			tabIndex: 100008,
		}).dxValidator({
			validationGroup: summary_ValidarCamposRegistro,
			validationRules: [{
				type: "required",
				message: "El Correo es requerido."
			},
			]
		});

		$("#txtRegistroCCodPostal").dxTextBox({
			tabIndex: 1000011,
			value: ""
		}).dxValidator({
			validationGroup: summary_ValidarCamposRegistro,
			validationRules: [{
				type: "required",
				message: "El Codigo Postal es requerido."
			},
			]
		});

		$("#chkRegistroCAceptarTyC").dxCheckBox({
			tabIndex: 1000013,
			text: "Acepto los terminos y condiciones"
		}).dxValidator({
			validationGroup: summary_ValidarCamposRegistro,
			validationRules: [{
				type: "required",
				message: "Debe aceptar los terminos y condiciones"
			},
			]
		});

		//Actualizar lista de departamentos
		SrvCiudades.ObtenerDepartamentosEcommerce().then(function (data) {
			Actualiza_Maestro_Departamento_Registro(data);
		});

		//Actualizar tipo de identificación
		SrvDatosFijos.ConsultarTipoId().then(function (data) {
			Actualiza_Maestro_Tipo_Identificacion_Registro(data);
		});

		//Tecla enter Departamento
		$scope.TeclaEnterRegistroC_DeparamentoCtrl = function (codigo_depto) {

			if (txt_hgi_Departamento_Registro != "") {

				SrvCiudades.ObtenerPorDepartamentos(codigo_depto).then(function (data) {
					Actualiza_Maestro_Ciudad_Registro(data);
				});

			}
		}

		if (sessionStorage.getItem("IdUser") != null && sessionStorage.getItem("IdUser") != undefined) {
			$("#BtnRegistrarComprador").dxButton({
				text: "Aplicar Cambios",
			});
			setTimeout(function () {
				Proceso = "Editar";
				$("#PanelClavesRegistro").hide();
				CargarDatosComprador();
			}, 300);
		} else {
			$("#PanelClavesRegistro").show();
			$("#txtRegistroCClave").dxTextBox({
				value: "",
				tabIndex: 100006,
				mode: "password",
			}).dxValidator({
				validationGroup: summary_ValidarCamposCambioClave,
				validationRules: [{
					type: "required",
					message: "La contraseña es requerida."
				}]
			});

			$("#txtRegistroCConfirmacion").dxTextBox({
				value: "",
				tabIndex: 100007,
				mode: "password",
			}).dxValidator({
				validationGroup: summary_ValidarCamposCambioClave,
				validationRules: [{
					type: "compare",
					comparisonTarget: function () {
						var password = $("#txtRegistroCClave").dxTextBox("instance");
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

			$("#BtnRegistrarComprador").dxButton({
				text: "Registrarme",
			});
		}

	}


});



function TeclaEnterRegistroCDepartamento() {

	angular.element('#ControllerRegistroComprador').scope().TeclaEnterRegistroC_DeparamentoCtrl(txt_hgi_Departamento_Registro);
}