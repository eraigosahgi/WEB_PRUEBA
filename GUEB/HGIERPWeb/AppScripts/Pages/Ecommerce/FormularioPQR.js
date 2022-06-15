app.controller('ControllerFormularioPQR', function ControllerFormularioPQR($scope, $rootScope, $http, $location, SrvCiudades, SrvEcommerceComprador) {

	var descripcion_depto = "", descripcion_ciudad = "";
	
	$rootScope.CargarFormularioPQR = function (detalle_producto) {

		$rootScope.OcultarPaneles();

		if (detalle_producto) {
			$("#BtnCerrarPQR").hide();
			$("#pnl_panel_producto").hide();
		}
			$("#pnl_panel_producto").hide();

		$("#PnlFormularioPQR").show();

		$(document).ready(function () {
			$('html, body').animate({ scrollTop: 0 }, 800);
			return false;
		});

		var summary_ValidarCamposPQR = "summary_ValidarCamposPQR";
		$("#summary_ValidarCamposPQR").dxValidationSummary({ validationGroup: summary_ValidarCamposPQR });

		$("#DivIdentificacionPQR").hide();
		$("#DivNumPedidoPQR").hide();

		$('#txtTipoSolicitudPQR').dxSelectBox({
			value: "",
			tabIndex: 3000001,
			dataSource: ["Petición", "Quejas", "Reclamos", "Felicitaciones", "Tratamiento de datos personales", "Garantías", "Formulario de reversión de pagos"],
			searchEnabled: true,
			searchMode: "contains",
			placeholder: "Seleccione el Tipo de Solicitud",
			onSelectionChanged: function (e) {

				if (e.selectedItem == "Felicitaciones" || e.selectedItem == "Tratamiento de datos personales") {
					$("#DivNumPedidoPQR").hide();
					$("#txtNumeroPedidoPQR").dxNumberBox({ visible: false });

					$("#DivIdentificacionPQR").hide();
					$('#txtTipoIdentificacionPQR').dxSelectBox({ visible: false });
					$('#txtNumeroIdentificacionPQR').dxNumberBox({ visible: false });
				} else {
					$("#DivNumPedidoPQR").show();
					$("#txtNumeroPedidoPQR").dxNumberBox({ visible: true });

					$("#DivIdentificacionPQR").show();
					$('#txtTipoIdentificacionPQR').dxSelectBox({ visible: true });
					$('#txtNumeroIdentificacionPQR').dxNumberBox({ visible: true });
				}

			},
		}).dxValidator({
			validationGroup: summary_ValidarCamposPQR,
			validationRules: [{
				type: "required",
				message: "El Tipo de Solicitud es requerido."
			}]
		});

		$("#txtNumeroPedidoPQR").dxNumberBox({
			value: "",
			tabIndex: 3000002,
			placeholder: "Ingrese el Número de Pedido",
		});

		$("#txtMotivoPQR").dxTextArea({
			value: "",
			tabIndex: 3000003,
			placeholder: "Ingrese el Motivo de la Solicitud",
		}).dxValidator({
			validationGroup: summary_ValidarCamposPQR,
			validationRules: [{
				type: "required",
				message: "El Motivo de la Solicitud es requerido."
			},
			]
		});

		$("#txtNombrePQR").dxTextBox({
			value: "",
			name: "txtNombrePQR",
			tabIndex: 3000004,
			placeholder: "Ingrese el Nombre",
		}).dxValidator({
			validationGroup: summary_ValidarCamposPQR,
			validationRules: [{
				type: "required",
				message: "El Nombre es requerido."
			}]
		});

		$("#txtApellidoPQR").dxTextBox({
			value: "",
			tabIndex: 3000005,
			placeholder: "Ingrese del Apellido",
		}).dxValidator({
			validationGroup: summary_ValidarCamposPQR,
			validationRules: [{
				type: "required",
				message: "El Apellido es requerido."
			}]
		});

		$('#txtTipoIdentificacionPQR').dxSelectBox({
			value: "",
			tabIndex: 3000006,
			dataSource: ["Cédula de Ciudadanía", "NIT", "Cédula de Extranjería"],
			searchEnabled: true,
			visible: false,
			searchMode: "contains",
			placeholder: "Seleccione el Tipo de Identificación",
		});

		$("#txtNumeroIdentificacionPQR").dxNumberBox({
			value: "",
			visible: false,
			tabIndex: 3000007,
			placeholder: "Ingrese el Número de Identificación",
		});

		$("#txtTelefonoPQR").dxTextBox({
			value: "",
			tabIndex: 3000008,
			placeholder: "Ingrese el Número de Télefono",
		}).dxValidator({
			validationGroup: summary_ValidarCamposPQR,
			validationRules: [{
				type: "required",
				message: "El Número de Teléfono es requerido."
			}]
		});

		$("#txtEmailPQR").dxTextBox({
			value: "",
			tabIndex: 3000009,
			placeholder: "Ingrese el E-mail",
		}).dxValidator({
			validationGroup: summary_ValidarCamposPQR,
			validationRules: [{
				type: "required",
				message: "El E-mail es requerido."
			},
			{
				type: "email",
				message: "El E-mail es inválido."
			}]
		});

		SrvCiudades.ObtenerDepartamentosEcommerce().then(function (data) {
			$('#txtDepartamentoPQR').dxSelectBox({
				value: "",
				name: "txtDepartamentoPQR",
				tabIndex: 3000010,
				dataSource: data,
				displayExpr: 'Descripcion',
				valueExpr: 'Codigo',
				searchEnabled: true,
				searchMode: "contains",
				searchExpr: 'Descripcion',
				placeholder: "Seleccione el Departamento",
				onSelectionChanged: function (e) {
					if (e.selectedItem != null && e.selectedItem != undefined) {
						descripcion_depto = e.selectedItem.Descripcion;

						SrvCiudades.ObtenerPorDepartamentos(e.selectedItem.Codigo).then(function (data) {
							$('#txtCiudadPQR').dxSelectBox({
								dataSource: data,
								disabled: false,
							});
						});
					}

				},
			}).dxValidator({
				validationGroup: summary_ValidarCamposPQR,
				validationRules: [{
					type: "required",
					message: "El Departamento es requerido."
				}]
			});
		});

		$('#txtCiudadPQR').dxSelectBox({
			value: "",
			name: "txtCiudadPQR",
			tabIndex: 3000011,
			disabled: true,
			displayExpr: 'Descripcion',
			valueExpr: 'Codigo',
			searchEnabled: true,
			searchMode: "contains",
			searchExpr: ['Codigo', 'Descripcion'],
			placeholder: "Seleccione la Ciudad",
			onSelectionChanged: function (e) {
				if (e.selectedItem != null && e.selectedItem != undefined)
					descripcion_ciudad = e.selectedItem.Descripcion;
			},
		}).dxValidator({
			validationGroup: summary_ValidarCamposPQR,
			validationRules: [{
				type: "required",
				message: "La Ciudad es requerida."
			}]
		});

		$("#txtDireccionPQR").dxTextArea({
			value: "",
			tabIndex: 3000012,
			placeholder: "Ingrese la Dirección",
		}).dxValidator({
			validationGroup: summary_ValidarCamposPQR,
			validationRules: [{
				type: "required",
				message: "La Dirección es requerida."
			},
			]
		});

		$("#txtTerminosCondicionesPQR").dxCheckBox({
			value: "",
			tabIndex: 3000013,
		}).dxValidator({
			validationGroup: summary_ValidarCamposPQR,
			validationRules: [{
				type: "required",
				message: "Debe aceptar los Términos y Condiciones para continuar."
			},
			]
		});

		$("#txtTratamientoDatosPQR").dxCheckBox({
			value: "",
			tabIndex: 3000014,
		}).dxValidator({
			validationGroup: summary_ValidarCamposPQR,
			validationRules: [{
				type: "required",
				message: "Debe aceptar el Tratamiento de Datos Personales para continuar."
			},
			]
		});

		$("#BtnEnviarSolicitudPQR").dxButton({
			tabIndex: 3000015,
			text: "Enviar Solicitud",
			type: "default",
			validationGroup: summary_ValidarCamposPQR,
			onClick: function (e) {
				var result = e.validationGroup.validate();
				if (result.isValid) {
					EnviarPQR();
				}
			}
		});
	}

	function EnviarPQR() {

		var formulario_prq = ({
			TipoSolicitud: $("#txtTipoSolicitudPQR").dxSelectBox("instance").option().value,
			NumeroPedido: $("#txtNumeroPedidoPQR").dxNumberBox("instance").option().value,
			MotivoSolicitud: $("#txtMotivoPQR").dxTextArea("instance").option().value,
			Nombre: $("#txtNombrePQR").dxTextBox("instance").option().value,
			Apellido: $("#txtApellidoPQR").dxTextBox("instance").option().value,
			TipoIdentificacion: $("#txtTipoIdentificacionPQR").dxSelectBox("instance").option().value,
			NumeroIdentificacion: $("#txtNumeroIdentificacionPQR").dxNumberBox("instance").option().value,
			NumeroTelefono: $("#txtTelefonoPQR").dxTextBox("instance").option().value,
			Email: $("#txtEmailPQR").dxTextBox("instance").option().value,
			Departamento: descripcion_depto,
			Ciudad: descripcion_ciudad,
			Direccion: $("#txtDireccionPQR").dxTextArea("instance").option().value,
		});

		var correo_pqr = $("#LblMailFooter").text();

		SrvEcommerceComprador.EnvioFormularioPRQ(formulario_prq, correo_pqr).then(function (data) {
			LoadSwalBasic('success', 'Notificación', 'Información enviada con éxito.', 'btn btn-success', 'Aceptar');
			LimpiarFormularioPQR();
		}, function errorCallback(response) {
			$('#wait').hide();
			swal.fire({
				title: 'Notificación', text: response, type: 'warning', buttonsStyling: false, confirmButtonClass: 'btn btn-warning',
			});
		});
	}

	function LimpiarFormularioPQR() {

		$("#DivNumPedidoPQR").hide();
		$("#txtNumeroPedidoPQR").dxNumberBox({ visible: false });

		$("#DivIdentificacionPQR").hide();
		$('#txtTipoIdentificacionPQR').dxSelectBox({ visible: false });
		$('#txtNumeroIdentificacionPQR').dxNumberBox({ visible: false });

		$("#txtTipoSolicitudPQR").dxSelectBox({ value: "", });
		$("#txtNumeroPedidoPQR").dxNumberBox({ value: "", });
		$("#txtMotivoPQR").dxTextArea({ value: "", });
		$("#txtNombrePQR").dxTextBox({ value: "", });
		$("#txtApellidoPQR").dxTextBox({ value: "", });
		$("#txtTipoIdentificacionPQR").dxSelectBox({ value: "", });
		$("#txtNumeroIdentificacionPQR").dxNumberBox({ value: "", });
		$("#txtTelefonoPQR").dxTextBox({ value: "", });
		$("#txtEmailPQR").dxTextBox({ value: "", });
		$('#txtDepartamentoPQR').dxSelectBox({ value: "", });
		$('#txtCiudadPQR').dxSelectBox({ value: "", });
		$("#txtDireccionPQR").dxTextArea({ value: "", });
		$("#txtTerminosCondicionesPQR").dxCheckBox({ value: false, });
		$("#txtTratamientoDatosPQR").dxCheckBox({ value: false, });
	}

});