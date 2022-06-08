app.controller('ControllerRegistroComprador', function ControllerRegistroComprador($scope, $rootScope, $http, $location, SrvComboTabla, SrvEcommerceComprador, SrvCiudades, SrvDatosFijos) {
	var Proceso = "Nuevo";

	function GestionarComprador() {

		if (Proceso == "Nuevo") {

			var ObjEcommerceComprador = ({
				StrTipoId: $("#txtRegistroCTipoId").dxSelectBox("instance").option().value,
				IntIdentificacion: $("#txtRegistroCIdentificacion").dxNumberBox("instance").option().value,
				StrNombres: $("#txtRegistroCNombres").dxTextBox("instance").option().value,
				StrApellidos: $("#txtRegistroCApellidos").dxTextBox("instance").option().value,
				StrTelefono: $("#txtRegistroCTelefono").dxTextBox("instance").option().value,
				StrMail: $("#txtRegistroCCorreo").dxTextBox("instance").option().value,
				StrDireccion: $("#txtRegistroCDireccion").dxTextArea("instance").option().value,
				StrCodPostal: $("#txtRegistroCCodPostal").dxTextBox("instance").option().value,
				StrCiudad: $("#txtRegistroCCiudad").dxSelectBox("instance").option().value,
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
				StrTipoId: $("#txtRegistroCTipoId").dxSelectBox("instance").option().value,
				IntIdentificacion: $("#txtRegistroCIdentificacion").dxNumberBox("instance").option().value,
				StrNombres: $("#txtRegistroCNombres").dxTextBox("instance").option().value,
				StrApellidos: $("#txtRegistroCApellidos").dxTextBox("instance").option().value,
				StrTelefono: $("#txtRegistroCTelefono").dxTextBox("instance").option().value,
				StrMail: $("#txtRegistroCCorreo").dxTextBox("instance").option().value,
				StrDireccion: $("#txtRegistroCDireccion").dxTextArea("instance").option().value,
				StrCodPostal: $("#txtRegistroCCodPostal").dxTextBox("instance").option().value,
				StrCiudad: $("#txtRegistroCCiudad").dxSelectBox("instance").option().value,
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

			$("#txtRegistroCTipoId").dxSelectBox({ value: data.StrTipoId, disabled: true });
			$("#txtRegistroCIdentificacion").dxNumberBox({ value: data.IntIdentificacion, disabled: true });
			$("#txtRegistroCNombres").dxTextBox({ value: data.StrNombres });
			$("#txtRegistroCApellidos").dxTextBox({ value: data.StrApellidos });
			$("#txtRegistroCTelefono").dxTextBox({ value: data.StrTelefono });
			$("#txtRegistroCCorreo").dxTextBox({ value: data.StrMail });
			$("#txtRegistroCDireccion").dxTextArea({ value: data.StrDireccion });
			$("#txtRegistroCCodPostal").dxTextBox({ value: data.StrCodPostal });
			$("#txtRegistroCDepartamento").dxSelectBox({ value: data.StrDepartamento });
			$("#txtRegistroCCiudad").dxSelectBox({ value: data.StrCiudad });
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

		SrvDatosFijos.ConsultarTipoId().then(function (data) {
			$('#txtRegistroCTipoId').dxSelectBox({
				name: "txtRegistroCTipoId",
				tabIndex: 1000001,
				dataSource: data,
				displayExpr: 'Descripcion',
				valueExpr: 'Codigo',
				searchEnabled: true,
				searchMode: "contains",
				searchExpr: ['Codigo', 'Descripcion'],
				placeholder: "Seleccione el Tipo de Identificación",
			}).dxValidator({
				validationGroup: summary_ValidarCamposRegistro,
				validationRules: [{
					type: "required",
					message: "El Tipo de Identificación es requerido."
				}]
			});
		});

		$("#txtRegistroCIdentificacion").dxNumberBox({
			tabIndex: 1000002,
			value: "",
		}).dxValidator({
			validationGroup: summary_ValidarCamposRegistro,
			validationRules: [{
				type: "required",
				message: "El Número de Identificación es requerido."
			},
			]
		});

		$("#txtRegistroCNombres").dxTextBox({
			tabIndex: 1000003,
		}).dxValidator({
			validationGroup: summary_ValidarCamposRegistro,
			validationRules: [{
				type: "required",
				message: "El Nombre es requerido."
			}, {
				type: "stringLength",
				max: 50,
				min: 1,
				message: "El Nombre no puede ser mayor a 50 caracteres"
			}]
		});

		$("#txtRegistroCApellidos").dxTextBox({
			tabIndex: 1000004,
		}).dxValidator({
			validationGroup: summary_ValidarCamposRegistro,
			validationRules: [{
				type: "required",
				message: "El Apellido es requerido."
			}, {
				type: "stringLength",
				max: 50,
				min: 1,
				message: "El Apellido no puede ser mayor a 50 caracteres"
			}]
		});

		$("#txtRegistroCCorreo").dxTextBox({
			tabIndex: 1000005,
		}).dxValidator({
			validationGroup: summary_ValidarCamposRegistro,
			validationRules: [{
				type: "required",
				message: "El Correo Electrónico es requerido."
			},
			{
				type: "email",
				message: "El Correo es inválido."
			}]
		});

		$("#txtRegistroCTelefono").dxTextBox({
			tabIndex: 1000006,
		}).dxValidator({
			validationGroup: summary_ValidarCamposRegistro,
			validationRules: [{
				type: "required",
				message: "El Teléfono es requerido."
			}]
		});

		$("#txtRegistroCDireccion").dxTextArea({
			tabIndex: 1000009,
		}).dxValidator({
			validationGroup: summary_ValidarCamposRegistro,
			validationRules: [{
				type: "required",
				message: "La Dirección es requerida."
			},
			]
		});

		SrvCiudades.ObtenerDepartamentosEcommerce().then(function (data) {
			$('#txtRegistroCDepartamento').dxSelectBox({
				name: "txtRegistroCDepartamento",
				tabIndex: 1000010,
				dataSource: data,
				displayExpr: 'Descripcion',
				valueExpr: 'Codigo',
				searchEnabled: true,
				searchMode: "contains",
				searchExpr: ['Codigo', 'Descripcion'],
				placeholder: "Seleccione el Departamento",
				onSelectionChanged: function (e) {
					SrvCiudades.ObtenerPorDepartamentos(e.selectedItem.Codigo).then(function (data) {
						$('#txtRegistroCCiudad').dxSelectBox({
							dataSource: data,
							disabled: false,
						});
					});
				},
			}).dxValidator({
				validationGroup: summary_ValidarCamposRegistro,
				validationRules: [{
					type: "required",
					message: "El Departamento es requerido."
				}]
			});
		});

		$('#txtRegistroCCiudad').dxSelectBox({
			name: "txtRegistroCCiudad",
			tabIndex: 1000011,
			disabled: true,
			displayExpr: 'Descripcion',
			valueExpr: 'Codigo',
			searchEnabled: true,
			searchMode: "contains",
			searchExpr: ['Codigo', 'Descripcion'],
			placeholder: "Seleccione la Ciudad",
			onSelectionChanged: function (e) {
				$("#txtRegistroCCodPostal").dxTextBox({ value: e.selectedItem.Divipola });
			},
		}).dxValidator({
			validationGroup: summary_ValidarCamposRegistro,
			validationRules: [{
				type: "required",
				message: "La Ciudad es requerida."
			}]
		});

		$("#txtRegistroCCodPostal").dxTextBox({
			tabIndex: 1000012,
			value: ""
		}).dxValidator({
			validationGroup: summary_ValidarCamposRegistro,
			validationRules: [{
				type: "required",
				message: "El Código Postal es requerido."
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
				message: "Debe aceptar los Términos y Condiciones para continuar."
			},
			]
		});

		if (sessionStorage.getItem("IdUser") != null && sessionStorage.getItem("IdUser") != undefined) {
			$("#BtnRegistrarComprador").dxButton({
				text: "Aplicar Cambios",
			});
			setTimeout(function () {
				Proceso = "Editar";
				$("#PanelClavesRegistro").hide();
				CargarDatosComprador();
			}, 600);
		} else {
			$("#PanelClavesRegistro").show();
			$("#txtRegistroCClave").dxTextBox({
				value: "",
				tabIndex: 1000007,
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
				tabIndex: 1000008,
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
