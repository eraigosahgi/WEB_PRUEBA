app.controller('ControllerAutenticacionComprador', function ControllerAutenticacionComprador($scope, $rootScope, $http, $location, SrvEcommerceComprador) {

	//Carga el formulario para autenticar los compradores
	$rootScope.CargarFormAutenticacion = function () {

		var summary_ValidarCamposAutenticacion = "summary_ValidarCamposAutenticacion";
		$("#summary_ValidarCamposAutenticacion").dxValidationSummary({ validationGroup: summary_ValidarCamposAutenticacion });

		var correo_comprador = "", clave_comprador = "";

		$rootScope.OcultarPaneles();
		$("#PnlAutenticacionComprador").show();

		$("#TxtCorreoAutenticacion").dxTextBox({
			value: null,
			tabIndex: 0,
			placeholder: 'Correo Electrónico',
			onValueChanged: function (data) {
				correo_comprador = data.value;
			},
			onInitialized: function (e) {
				setTimeout(function () {
					e.component.focus();
				}, 0);
			}
		}).dxValidator({
			validationGroup: summary_ValidarCamposAutenticacion,
			validationRules: [{
				type: "required",
				message: "El campo es obligatorio."
			}, {
				type: "email",
				message: "El campo no tiene el formato correcto."
			}]
		});

		$("#TxtClaveAutenticacion").dxTextBox({
			value: null,
			tabIndex: 1,
			mode: "password",
			placeholder: "Contraseña",
			onValueChanged: function (data) {
				clave_comprador = data.value;
			},
		}).dxValidator({
			validationGroup: summary_ValidarCamposAutenticacion,
			validationRules: [{
				type: "required",
				message: "La contraseña es requerida."
			}]
		});

		$("#BtnAutenticarComprador").dxButton({
			tabIndex: 2,
			type: 'default',
			text: 'Acceder',
			useSubmitBehavior: false,
			validationGroup: summary_ValidarCamposAutenticacion,
			onClick: function (e) {
				var result = e.validationGroup.validate();
				if (result.isValid) {

					var datos = {
						correo_comprador: correo_comprador,
						clave_comprador: clave_comprador
					};

					SrvEcommerceComprador.Autenticar(datos).then(function (data) {

						$rootScope.OcultarPaneles();
						$rootScope.RecargarCarrito(data, true);
						window.location.assign('/Views/Pages/Ecommerce/Tienda.html');

					}, function errorCallback(response) {
						$('#wait').hide();
						swal.fire({
							title: 'Notificación', text: response, type: 'warning', buttonsStyling: false, confirmButtonClass: 'btn btn-warning',
						});
					});

				}
			}
		});

	}

});