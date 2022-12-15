app.controller('ControllerConfigurarEnvios', function ControllerConfigurarEnvios($scope, $rootScope, $http, $location, SrvEcommerceDoc, SrvEcommerceComprador, SrvEnvios, SrvCiudades, SrvEcommerceEntrega) {

	var summary_ConfigurarEnvios = "summary_ConfigurarEnvios";
	$("#summary_ConfigurarEnvios").dxValidationSummary({ validationGroup: summary_ConfigurarEnvios });

	$rootScope.ConfigurarEnvios = function () {

		$rootScope.OcultarPaneles();
		$("#PnlConfigurarEnvios").show();
		$rootScope.CrearMenu();

		SrvEnvios.CuentaEnvios().then(function (response) {

			$("#txtConfigurarEnvios_Email").dxTextBox({
				value: "",
				tabIndex: 400000,
				showClearButton: true,
				disabled: false,
			}).dxValidator({
				validationGroup: summary_ConfigurarEnvios,
				validationRules: [{ type: "required", message: "El correo electrónico es requerido." }, { type: "email", message: "El Correo es inválido." }]
			});

			$("#txtConfigurarEnvios_Pass").dxTextBox({
				value: "",
				tabIndex: 400001,
				showClearButton: true,
				mode: "password",
			}).dxValidator({
				validationGroup: summary_ConfigurarEnvios,
				validationRules: [{ type: "required", message: "La contraseña es requerida." }, { type: 'stringLength', min: 9, message: 'La contraseña debe tener al menos 9 caracteres', }]
			});

			$("#txtConfigurarEnvios_PassConfirm").dxTextBox({
				value: "",
				tabIndex: 400002,
				showClearButton: true,
				mode: "password",
			}).dxValidator({
				validationGroup: summary_ConfigurarEnvios,
				validationRules: [{
					type: "compare",
					comparisonTarget: function () {
						var password = $("#txtConfigurarEnvios_Pass").dxTextBox("instance");
						if (password) { return password.option("value"); }
					},
					message: "La confirmación debe coincidir con la contraseña principal."
				}, { type: "required", message: "La confirmación de contraseña es requerida." }, { type: 'stringLength', min: 9, message: 'La contraseña debe tener al menos 9 caracteres', }]
			});

			if (response.email != null && response.email != "") {

				$("#DivInfoCuentaEnvios").hide();

				//$("#txtConfigurarEnvios_Email").dxTextBox({ value: response.email, disabled: true });
				$("#txtConfigurarEnvios_Pass").dxTextBox({ value: response.password, });
				$("#txtConfigurarEnvios_PassConfirm").dxTextBox({ value: response.password, });

				$("#btnConfigurarEnvios_Guardar").dxButton({
					tabIndex: 400010,
					text: "Actualizar",
					type: "default",
					icon: 'save',
					validationGroup: summary_ConfigurarEnvios,
					onClick: function (e) {
						var result = e.validationGroup.validate();
						if (result.isValid) {

							var password = $("#txtConfigurarEnvios_PassConfirm").dxTextBox("instance").option().value;

							SrvEnvios.ActualizarClaveEnvios(password).then(function (response) {
								LoadNoty('success', "Cuenta actualizada con éxito.");
							});

						}
					}
				});

			} else {
				$("#DivInfoCuentaEnvios").show();

				$('#txtConfigurarEnvios_TipoProducto').dxSelectBox({
					tabIndex: 400003,
					dataSource: ["Moda, ropa y textiles", "Tecnología y electrónicos", "Belleza y cuidado personal", "Juguetería", "Papelería, arte y cultura", "Artículos deportivos", "Alimentos no perecederos", "Artículos para vehículos", "Artículos para mascotas", "Artículos de hogar", "Accesorios y bisutería", "Otros", ],
					searchEnabled: true,
					searchMode: "contains",
					showClearButton: true,
				}).dxValidator({
					validationGroup: summary_ConfigurarEnvios,
					validationRules: [{ type: "required", message: "El tipo de identificación del titular es requerido." }]
				});

				$('#txtConfigurarEnvios_BancoTipoId').dxSelectBox({
					value: "",
					tabIndex: 400004,
					dataSource: ["CC", "TI", "PA", "CE", "NIT"],
					searchEnabled: true,
					searchMode: "contains",
					showClearButton: true,
				}).dxValidator({
					validationGroup: summary_ConfigurarEnvios,
					validationRules: [{ type: "required", message: "El tipo de identificación del titular es requerido." }]
				});

				$("#txtConfigurarEnvios_BancoNumId").dxTextBox({
					tabIndex: 400005,
					showClearButton: true,
				}).dxValidator({
					validationGroup: summary_ConfigurarEnvios,
					validationRules: [{ type: "required", message: "El número de identificación del titular es requerido." }, { type: "pattern", pattern: "^[0-9]+$", message: "El número de identificación del titular no debe contener letras ni caracteres especiales." }]
				});

				$("#txtConfigurarEnvios_BancoEmail").dxTextBox({
					value: "",
					tabIndex: 400006,
					showClearButton: true,
				}).dxValidator({
					validationGroup: summary_ConfigurarEnvios,
					validationRules: [{ type: "required", message: "El correo electrónico del titular es requerido." }, { type: "email", message: "El Correo es inválido." }]
				});

				$('#txtConfigurarEnvios_Banco').dxSelectBox({
					value: "",
					tabIndex: 400007,
					dataSource: ["BANCOLOMBIA", "NEQUI", "DAVIPLATA", "BANCO AV VILLAS", "BANCO CAJA SOCIAL", "BANCO DAVIVIENDA", "BANCO DE BOGOTA", "BANCO DE OCCIDENTE", "BANCO FINANDINA", "BANCO GNB SUDAMERIS", "BANCO MULTIBANK", "BANCO POPULAR", "BANCO SANTANDER", "BANCOOMEVA", "BBVA", "CITIBANK", "COLPATRIA", "COLTEFINANCIERA", "FALLABELLA", "ITAU"],
					searchEnabled: true,
					searchMode: "contains",
					showClearButton: true,
				}).dxValidator({
					validationGroup: summary_ConfigurarEnvios,
					validationRules: [{ type: "required", message: "El banco es requerido." }]
				});

				$('#txtConfigurarEnvios_BancoTipoCuenta').dxSelectBox({
					value: "",
					tabIndex: 400008,
					dataSource: ["Ahorros", "Corriente"],
					searchEnabled: true,
					searchMode: "contains",
					showClearButton: true,
				}).dxValidator({
					validationGroup: summary_ConfigurarEnvios,
					validationRules: [{ type: "required", message: "El tipo de cuenta es requerido." }]
				});

				$("#txtConfigurarEnvios_BancoNumCuenta").dxTextBox({
					tabIndex: 400009,
					showClearButton: true,
				}).dxValidator({
					validationGroup: summary_ConfigurarEnvios,
					validationRules: [{ type: "required", message: "El número de cuenta es requerido." }, { type: "pattern", pattern: "^[0-9]+$", message: "El número de cuenta no debe contener letras ni caracteres especiales." }]
				});

				$("#btnConfigurarEnvios_Guardar").dxButton({
					tabIndex: 400010,
					text: "Confirmar",
					type: "default",
					icon: 'save',
					validationGroup: summary_ConfigurarEnvios,
					onClick: function (e) {
						var result = e.validationGroup.validate();
						if (result.isValid) {

							var accountBank = {
								numberId: $("#txtConfigurarEnvios_BancoNumId").dxTextBox("instance").option().value,
								typeId: $("#txtConfigurarEnvios_BancoTipoId").dxSelectBox("instance").option().value,
								beneficiaryName: $("#txtConfigurarEnvios_BancoEmail").dxTextBox("instance").option().value,
								bank: $("#txtConfigurarEnvios_Banco").dxSelectBox("instance").option().value,
								accountType: $("#txtConfigurarEnvios_BancoTipoCuenta").dxSelectBox("instance").option().value,
								accountNumber: $("#txtConfigurarEnvios_BancoNumCuenta").dxTextBox("instance").option().value,
							};

							var datos_cuenta = {
								productType: $("#txtConfigurarEnvios_TipoProducto").dxSelectBox("instance").option().value,
								email: $("#txtConfigurarEnvios_BancoEmail").dxTextBox("instance").option().value,
								password: $("#txtConfigurarEnvios_PassConfirm").dxTextBox("instance").option().value,
								accountBank: accountBank,
							};

							SrvEnvios.CrearCuenta(datos_cuenta).then(function (response) {
								LoadNoty('success', "Cuenta creada con éxito.");
							});



						}
					}
				});
			}

		});





	};


});