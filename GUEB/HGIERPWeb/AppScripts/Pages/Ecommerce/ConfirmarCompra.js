app.controller('ControllerConfirmarCompra', function ControllerConfirmarCompra($scope, $rootScope, $http, $location, SrvComboTabla, SrvEcommerceDoc, SrvCiudades, SrvDatosFijos, SrvProcesosEcommerce) {

	var valor_envio = 0, descripcion_depto = "", descripcion_ciudad = "";

	var ValidarConfirmarCompra = "ValidarConfirmarCompra";

	$("#txtConfirmarCompraIdentificacion").dxNumberBox({
		tabIndex: 10002,
		value: "",
	}).dxValidator({
		validationGroup: ValidarConfirmarCompra,
		validationRules: [{
			type: "required",
			message: "El Número de Identificación es requerido."
		},
		]
	});

	$("#txtConfirmarCompraNombres").dxTextBox({
		tabIndex: 10003,
	}).dxValidator({
		validationGroup: ValidarConfirmarCompra,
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

	$("#txtConfirmarCompraApellidos").dxTextBox({
		tabIndex: 10004,
	}).dxValidator({
		validationGroup: ValidarConfirmarCompra,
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

	$("#txtConfirmarCompraCorreo").dxTextBox({
		tabIndex: 10005,
	}).dxValidator({
		validationGroup: ValidarConfirmarCompra,
		validationRules: [{
			type: "required",
			message: "El Correo Electrónico es requerido."
		},
		{
			type: "email",
			message: "El Correo es inválido."
		}]
	});

	$("#txtConfirmarCompraTelefono").dxTextBox({

		tabIndex: 10006,
	}).dxValidator({
		validationGroup: ValidarConfirmarCompra,
		validationRules: [{
			type: "required",
			message: "El Teléfono es requerido."
		}]
	});

	$("#txtConfirmarCompraDireccion").dxTextArea({
		tabIndex: 10007,
	}).dxValidator({
		validationGroup: ValidarConfirmarCompra,
		validationRules: [{
			type: "required",
			message: "La Dirección es requerida."
		},
		]
	});

	$('#txtConfirmarCompraCiudades').dxSelectBox({
		name: "txtConfirmarCompraCiudades",
		tabIndex: 10009,
		disabled: true,
		displayExpr: 'Descripcion',
		valueExpr: 'Codigo',
		searchEnabled: true,
		searchMode: "contains",
		searchExpr: ['Codigo', 'Descripcion'],
		placeholder: "Seleccione la Ciudad",
		onSelectionChanged: function (e) {
			descripcion_ciudad = e.selectedItem.Descripcion;
			$("#txtConfirmarCompraCodigoPostal").dxTextBox({ value: e.selectedItem.Divipola });
		},
	}).dxValidator({
		validationGroup: ValidarConfirmarCompra,
		validationRules: [{
			type: "required",
			message: "La Ciudad es requerida."
		}]
	});

	$("#txtConfirmarCompraCodigoPostal").dxTextBox({
		tabIndex: 10010,
		value: ""
	}).dxValidator({
		validationGroup: ValidarConfirmarCompra,
		validationRules: [{
			type: "required",
			message: "El Código Postal es requerido."
		},
		]
	});

	$("#txtConfirmarCompraObservaciones").dxTextArea({
		tabIndex: 10011,
	});

	$("#chkAceptoTerminosYCondiciones").dxCheckBox({
		tabIndex: 10012,
		text: "Acepto los terminos y condiciones"
	}).dxValidator({
		validationGroup: ValidarConfirmarCompra,
		validationRules: [{
			type: "required",
			message: "Debe aceptar los Términos y Condiciones para continuar."
		},
		]
	});

	$("#btnIniciarPago").dxButton({
		tabIndex: 10012,
		icon: 'money',
		text: "Generar Pago",
		type: "default",
		visible: false,
		onClick: function () {
			IniciarPagoElectronico();
		}
	});

	$("#btnConfirmarCompraContinuar").dxButton({
		tabIndex: 10013,
		icon: 'todo',
		text: "Confirmar Pedido",
		type: "default",
		validationGroup: ValidarConfirmarCompra,
		onClick: function (e) {
			var result = e.validationGroup.validate();
			if (result.isValid) {

				var ObjEcommerceComprador = ({
					StrTipoId: $("#txtConfirmarCompraTipoIdentificacion").dxSelectBox("instance").option().value,
					IntIdentificacion: $("#txtConfirmarCompraIdentificacion").dxNumberBox("instance").option().value,
					StrNombres: $("#txtConfirmarCompraNombres").dxTextBox("instance").option().value,
					StrApellidos: $("#txtConfirmarCompraApellidos").dxTextBox("instance").option().value,
					StrMail: $("#txtConfirmarCompraCorreo").dxTextBox("instance").option().value,
					StrTelefono: $("#txtConfirmarCompraTelefono").dxTextBox("instance").option().value,
					StrDireccion: $("#txtConfirmarCompraDireccion").dxTextArea("instance").option().value,
					StrCiudad: $("#txtConfirmarCompraCiudades").dxSelectBox("instance").option().value,
					StrCodPostal: $("#txtConfirmarCompraCodigoPostal").dxTextBox("instance").option().value,
					StrDescripcionDepto: descripcion_depto,
					StrDescripcionCiudad: descripcion_ciudad,
				});

				var TblEcommerceDoc =
				{
					StrDataComprador: JSON.stringify(ObjEcommerceComprador),
					StrDataCarroCompras: JSON.stringify($scope.SeleccionProductos),
					StrObservaciones: $("#txtConfirmarCompraObservaciones").dxTextArea("instance").option().value
				}

				SrvEcommerceDoc.Guardar(TblEcommerceDoc).then(function (data) {

					sessionStorage.setItem("DatosComprador", JSON.stringify(ObjEcommerceComprador));

					//Ocultar panel de botones
					$("#PnlConfirmarCompraBotonesContinuar").hide();
					//Guardar Guid en Session
					sessionStorage.setItem("IdCompra", data.Guid);

					CargarDatosComprador(sessionStorage.getItem("DatosComprador"));

					$("#btnIniciarPago").dxButton({
						visible: true,
					});

					localStorage.setItem("SeleccionEcommerce", data.StrDataCarroCompras);
					$rootScope.CargarResumenCarrito();

					lista_seleccion = JSON.parse(data.StrDataCarroCompras);
					$scope.SeleccionProductos = lista_seleccion;
					CargarValores(lista_seleccion);

				}, function errorCallback(response) {
					$rootScope.OcultarPaneles();
					$('#wait').hide();
					$("#PnlConfirmarCompra").hide();
					$("#ListaProductosEcommerce").show();
					localStorage.removeItem("SeleccionEcommerce");
					$rootScope.CargarResumenCarrito();
					swal.fire({
						title: 'Notificación', text: response, type: 'warning', buttonsStyling: false, confirmButtonClass: 'btn btn-warning',
					});
				});
			}
		}
	});

	function CargarDatosComprador(objeto) {
		var ObjEcommerceComprador = JSON.parse(objeto);
		$("#DivConfirmarCompra_DatosComprador").show();
		$("#DivConfirmarCompra_DatosEntrega").show();
		$("#DivConfirmarCompra_Formulario").hide();

		$('#ConfirmarCompra_LblNombreComprador').text(ObjEcommerceComprador.StrNombres + " " + ObjEcommerceComprador.StrApellidos);
		$('#ConfirmarCompra_LblIdComprador').text(ObjEcommerceComprador.StrTipoId + " " + ObjEcommerceComprador.IntIdentificacion);
		$('#ConfirmarCompra_LblTelComprador').text(ObjEcommerceComprador.StrTelefono);
		$('#ConfirmarCompra_LblEmailComprador').text(ObjEcommerceComprador.StrMail);

		$('#ConfirmarCompra_LblDireccionComprador').text(ObjEcommerceComprador.StrDireccion);
		$('#ConfirmarCompra_LblDeptoComprador').text(ObjEcommerceComprador.StrDescripcionDepto);
		$('#ConfirmarCompra_LblCiudadComprador').text(ObjEcommerceComprador.StrDescripcionCiudad);
	}

	$("#btnConfirmarCompraVerDetalle").dxButton({
		tabIndex: 10015,
		icon: 'back',
		text: "Detalle",
		type: "default",
		onClick: function (e) {
			$rootScope.OcultarPaneles();
			$("#PnlConfirmarCompra").hide();
			$rootScope.ConsultarDetalleOrden();
		}
	});

	$("#btnConfirmarCompraVSeguirComprando").dxButton({
		tabIndex: 10015,
		text: "Seguir Comprando",
		type: "default",
		icon: 'cart',
		onClick: function (e) {
			$rootScope.OcultarPaneles();
			$("#PnlConfirmarCompra").hide();
			$("#ListaProductosEcommerce").show();
		}
	});

	function IniciarPagoElectronico() {
		SrvEcommerceDoc.IniciarPago(sessionStorage.getItem("IdCompra")).then(function (data) {
			//window.location.assign(data);
			window.location.replace(data);
		});
	}

	$rootScope.ConfirmarCompraCargarResumenCarrito = function () {

		var total_compra = 0;

		var seleccion_session = [];
		var lista_seleccion;
		seleccion_session = localStorage.getItem("SeleccionEcommerce");

		if (sessionStorage.getItem("IdCompra") == undefined || sessionStorage.getItem("IdCompra") == null) {
			$("#DivConfirmarCompra_DatosComprador").hide();
			$("#DivConfirmarCompra_DatosEntrega").hide();
			$("#DivConfirmarCompra_Formulario").show();
		} else {
			CargarDatosComprador(sessionStorage.getItem("DatosComprador"));
		}

		if (seleccion_session == null || seleccion_session == undefined || seleccion_session == '') {
			$scope.SeleccionProductos = [];
		} else {

			var datos_recalcular = {
				id_comprador: sessionStorage.getItem("IdUser"),
				seleccion_carrito: localStorage.getItem("SeleccionEcommerce"),
				precio_tercero: true,
				ip_imagenes: sessionStorage.getItem("RutaServicios"),
			};

			SrvEcommerceDoc.RecalcularListaSeleccion(datos_recalcular).then(function (data) {

				localStorage.setItem("SeleccionEcommerce", data);
				$rootScope.CargarResumenCarrito();

				lista_seleccion = JSON.parse(data);
				$scope.SeleccionProductos = lista_seleccion;
				CargarValores(lista_seleccion);

			}, function errorCallback(response) {
				$rootScope.OcultarPaneles();
				$('#wait').hide();
				$("#PnlConfirmarCompra").hide();
				$("#ListaProductosEcommerce").show();
				localStorage.removeItem("SeleccionEcommerce");
				$rootScope.CargarResumenCarrito();
				swal.fire({
					title: 'Notificación', text: response, type: 'warning', buttonsStyling: false, confirmButtonClass: 'btn btn-warning',
				});
			});
		}

		SrvDatosFijos.ConsultarTipoId().then(function (data) {
			$('#txtConfirmarCompraTipoIdentificacion').dxSelectBox({
				name: "txtConfirmarCompraTipoIdentificacion",
				tabIndex: 10001,
				dataSource: data,
				displayExpr: 'Descripcion',
				valueExpr: 'Codigo',
				searchEnabled: true,
				searchMode: "contains",
				searchExpr: ['Codigo', 'Descripcion'],
				placeholder: "Seleccione el Tipo de Identificación",
			}).dxValidator({
				validationGroup: ValidarConfirmarCompra,
				validationRules: [{
					type: "required",
					message: "El Tipo de Identificación es requerido."
				}]
			});
		});

		SrvCiudades.ObtenerDepartamentosEcommerce().then(function (data) {
			$('#txtConfirmarCompraDepartamento').dxSelectBox({
				name: "txtConfirmarCompraDepartamento",
				tabIndex: 10008,
				dataSource: data,
				displayExpr: 'Descripcion',
				valueExpr: 'Codigo',
				searchEnabled: true,
				searchMode: "contains",
				searchExpr: ['Codigo', 'Descripcion'],
				placeholder: "Seleccione el Departamento",
				onSelectionChanged: function (e) {
					descripcion_depto = e.selectedItem.Descripcion;
					SrvCiudades.ObtenerPorDepartamentos(e.selectedItem.Codigo).then(function (data) {
						$('#txtConfirmarCompraCiudades').dxSelectBox({
							dataSource: data,
							disabled: false,
						});
					});
				},
			}).dxValidator({
				validationGroup: ValidarConfirmarCompra,
				validationRules: [{
					type: "required",
					message: "El Departamento es requerido."
				}]
			});
		});
	}

	function CargarValores(lista_seleccion) {

		var total_compra = 0;

		for (var i = 0; i < lista_seleccion.length; i++) {
			if (lista_seleccion[i].ProductoAgotado == false && lista_seleccion[i].CantidadNoDisponible == false)
				total_compra = total_compra + lista_seleccion[i].PrecioTotal;
		}

		if (sessionStorage.getItem("ManejaEnvio")) {
			if (sessionStorage.getItem("EnvioGratis")) {
				$('#ConfirmarCompra_ValorEnvio').addClass('text-danger');
				$('#ConfirmarCompra_ValorEnvio').text("Envío Gratis");
			} else {
				$('#ConfirmarCompra_ValorEnvio').removeClass('text-danger');
				$('#ConfirmarCompra_ValorEnvio').text(0);
			}

			$("#ConfirmarCompra_VlrEnvio").show();
		} else {
			$("#ConfirmarCompra_VlrEnvio").hide();
		}



		$('#ConfirmarCompra_TotalArticulos').text(FormatoHgi.monto(total_compra, 2));

		var valor_total_compra = total_compra + valor_envio;
		$('#ConfirmarCompra_TotalCompra').text(FormatoHgi.monto(valor_total_compra, 2));
	}

	$scope.CerrarConfirmacion = function () {
		$rootScope.OcultarPaneles();
		$("#ListaProductosEcommerce").show();
	}

});