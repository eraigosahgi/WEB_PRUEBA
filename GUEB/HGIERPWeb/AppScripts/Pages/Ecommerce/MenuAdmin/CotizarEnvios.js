app.controller('ControllerCotizadorEnvios', function ControllerCotizadorEnvios($scope, $rootScope, $http, $location, SrvEnvios, SrvCiudades) {


	var summary_ValidarCotizadorEnvios = "summary_ValidarCotizadorEnvios";
	$("#summary_ValidarCotizadorEnvios").dxValidationSummary({ validationGroup: summary_ValidarCotizadorEnvios });

	$rootScope.CargarFormCotizador = function () {
		$rootScope.OcultarPaneles();
		$("#PnlCotizadorPaquetes").show();
		$rootScope.CrearMenu();

		SrvCiudades.ObtenerCiudadesEcommerce().then(function (data) {
			$('#txtCotizacionEnvio_Origen').dxSelectBox({
				name: "txtCotizacionEnvio_Origen",
				tabIndex: 200001,
				dataSource: data,
				displayExpr: 'Descripcion',
				valueExpr: 'Codigo',
				searchEnabled: true,
				searchMode: "contains",
				searchExpr: ['Codigo', 'Descripcion'],
				placeholder: "Ciudad Origen",
			}).dxValidator({
				validationGroup: summary_ValidarCotizadorEnvios,
				validationRules: [{
					type: "required",
					message: "La Ciudad de Origen es requerida."
				}]
			});

			$('#txtCotizacionEnvio_Destino').dxSelectBox({
				name: "txtCotizacionEnvio_Destino",
				tabIndex: 200002,
				dataSource: data,
				displayExpr: 'Descripcion',
				valueExpr: 'Codigo',
				searchEnabled: true,
				searchMode: "contains",
				searchExpr: ['Codigo', 'Descripcion'],
				placeholder: "Ciudad Destino",
			}).dxValidator({
				validationGroup: summary_ValidarCotizadorEnvios,
				validationRules: [{
					type: "required",
					message: "La Ciudad de Destino es requerida."
				}]
			});
		});

		$("#txtCotizacionEnvio_Alto").dxNumberBox({
			tabIndex: 200003,
			format: '## cm',
			value: "0 cm",
		}).dxValidator({
			validationGroup: summary_ValidarCotizadorEnvios,
			validationRules: [{
				type: "required",
				message: "El Alto es requerido."
			},
			{
				type: 'range',
				min: 1,
				max: 200,
				message: "Ingresa un valor entre 1 y 200 centímetros."
			}
			]
		});

		$("#txtCotizacionEnvio_Ancho").dxNumberBox({
			tabIndex: 200004,
			format: '## cm',
			value: "0 cm",
		}).dxValidator({
			validationGroup: summary_ValidarCotizadorEnvios,
			validationRules: [{
				type: "required",
				message: "El Ancho es requerido."
			},
			{
				type: 'range',
				min: 1,
				max: 200,
				message: "Ingresa un valor entre 1 y 200 centímetros."
			}
			]
		});

		$("#txtCotizacionEnvio_Largo").dxNumberBox({
			tabIndex: 200005,
			format: '## cm',
			value: "0 cm",
		}).dxValidator({
			validationGroup: summary_ValidarCotizadorEnvios,
			validationRules: [{
				type: "required",
				message: "El Largo es requerido."
			},
			{
				type: 'range',
				min: 1,
				max: 200,
				message: "Ingresa un valor entre 1 y 200 centímetros."
			}
			]
		});

		$("#txtCotizacionEnvio_Peso").dxNumberBox({
			tabIndex: 200006,
			format: '## kg',
			value: "0 Kg",
		}).dxValidator({
			validationGroup: summary_ValidarCotizadorEnvios,
			validationRules: [{
				type: "required",
				message: "El Peso es requerido."
			},
			{
				type: 'range',
				min: 1,
				max: 200,
				message: "Ingresa un valor entre 1 y 150 Kilos."
			}
			]
		});

		$("#txtCotizacionEnvio_CantPaquetes").dxNumberBox({
			tabIndex: 200007,
			value: "0",
		}).dxValidator({
			validationGroup: summary_ValidarCotizadorEnvios,
			validationRules: [{
				type: "required",
				message: "La Cantidad de Paquetes es requerida."
			},
			{
				type: 'range',
				min: 1,
				message: "Debe ingresar al menos un Paquete."
			}
			]
		});

		$("#txtCotizacionEnvio_VlrDeclarado").dxNumberBox({
			tabIndex: 200008,
			format: '$ #,##0.##',
			value: "$ 0",
		}).dxValidator({
			validationGroup: summary_ValidarCotizadorEnvios,
			validationRules: [{
				type: "required",
				message: "El Valor Declarado es requerido."
			},
			{
				type: 'range',
				min: 10000,
				max: 2000000,
				message: "Ingresa un valor entre $10.000 y $2.000.000."
			}
			]
		});

		$("#btnCotizarPaquete").dxButton({
			tabIndex: 200009,
			text: "Cotizar",
			type: "default",
			icon: 'money',
			validationGroup: summary_ValidarCotizadorEnvios,
			onClick: function (e) {
				var result = e.validationGroup.validate();
				if (result.isValid) {
					RealizarCotizacion();
				}
			}
		});

	}

	function RealizarCotizacion() {

		var formulario_cotizacion = ({
			originLocationCode: $("#txtCotizacionEnvio_Origen").dxSelectBox("instance").option().value,
			destinyLocationCode: $("#txtCotizacionEnvio_Destino").dxSelectBox("instance").option().value,

			height: $("#txtCotizacionEnvio_Alto").dxNumberBox("instance").option().value,
			width: $("#txtCotizacionEnvio_Ancho").dxNumberBox("instance").option().value,
			length: $("#txtCotizacionEnvio_Largo").dxNumberBox("instance").option().value,
			weight: $("#txtCotizacionEnvio_Peso").dxNumberBox("instance").option().value,
			quantity: $("#txtCotizacionEnvio_CantPaquetes").dxNumberBox("instance").option().value,
			declaredValue: $("#txtCotizacionEnvio_VlrDeclarado").dxNumberBox("instance").option().value,
		});

		SrvEnvios.CotizadorPaquetes(formulario_cotizacion).then(function (response) {
			console.log(response);
			$scope.CotizacionesAdmin = response;
		});


	}


});