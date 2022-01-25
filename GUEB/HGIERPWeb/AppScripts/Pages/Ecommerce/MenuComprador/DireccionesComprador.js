app.controller('ControllerDireccionesComprador', function ControllerDireccionesComprador($scope, $rootScope, $http, $location, SrvComboTabla, SrvCiudades, SrvDireccionesComprador) {

	var summary_ValidarCamposDireccion = "summary_ValidarCamposDireccion";
	$("#summary_ValidarCamposDireccion").dxValidationSummary({ validationGroup: summary_ValidarCamposDireccion });

	var operacion = "Insertar", IdSeguridadRegistro = "00000000-0000-0000-0000-000000000000";

	SrvComboTabla.ObtenerFiltro({
		Nombre: 'CiudadDireccion',
		Titulo: 'Ciudad',
		ValidarVacio: true,
		index: 1000001,
		LargoCodigo: 3,
		LargoTexto: 9,
		Grupo_Validacion: summary_ValidarCamposDireccion,
	}).then(function (Datos) {
		$scope.txtRegistroDCiudad = Datos;
	});

	$rootScope.CargarFormRegistrarDireccion = function () {

		$rootScope.OcultarPaneles();
		$("#PnlRegistroDirecciones").show();
		$rootScope.CrearMenu();

		CargarDirecciones();

		$("#txtRegistroDDireccion").dxTextArea({
			tabIndex: 1000002,
		}).dxValidator({
			validationGroup: summary_ValidarCamposDireccion,
			validationRules: [{
				type: "required",
				message: "La Dirección es requerida."
			},
			]
		});

		$("#txtRegistroDObservaciones").dxTextArea({
			tabIndex: 1000003,
			placeholder: "Ej: Torre 1, Apto 110"
		});

		SrvCiudades.ObtenerCiudadesEcommerce().then(function (data) {
			Actualiza_Maestro_CiudadDireccion(data);
		});

		$("#BtnRegistrarDireccion").dxButton({
			tabIndex: 1000004,
			text: "Guardar",
			type: "default",
			icon: 'save',
			validationGroup: summary_ValidarCamposDireccion,
			onClick: function (e) {
				var result = e.validationGroup.validate();
				if (result.isValid) {
					GestionarDireccion();
				}
			}
		});
	};

	function CargarDirecciones() {
		SrvDireccionesComprador.ObtenerPorComprador(sessionStorage.getItem("IdUser")).then(function (data) {
			$scope.ListaDireccionesComprador = data;
		});
	}

	function GestionarDireccion() {

		var datos_registro = {
			IdSeguridad: IdSeguridadRegistro,
			IdComprador: sessionStorage.getItem("IdUser"),
			StrCiudad: txt_hgi_CiudadDireccion,
			StrDireccion: $("#txtRegistroDDireccion").dxTextArea("instance").option().value,
			StrObservaciones: $("#txtRegistroDObservaciones").dxTextArea("instance").option().value
		};
		console.log(datos_registro);
		if (operacion == "Insertar") {
			SrvDireccionesComprador.Guardar(datos_registro).then(function (data) {
				LimpiarFormulario();
				CargarDirecciones();
			});
		} else {
			SrvDireccionesComprador.Actualizar(datos_registro).then(function (data) {				
				LimpiarFormulario();
				CargarDirecciones();
			});
		}
	}

	function LimpiarFormulario() {
		operacion = "Insertar";
		IdSeguridadRegistro = "00000000-0000-0000-0000-000000000000";
		Set_CiudadDireccion('');
		$("#txtRegistroDDireccion").dxTextArea({ value: '' });
		$("#txtRegistroDObservaciones").dxTextArea({ value: '' });
	}

	$scope.EliminarDireccion = function (item) {
		SrvDireccionesComprador.Eliminar(item.IdSeguridad).then(function (data) {
			CargarDirecciones();
		});
	}

	$scope.EditarDireccion = function (item) {
		operacion = "Editar";
		IdSeguridadRegistro = item.IdSeguridad;
		Set_CiudadDireccion(item.StrCiudad);
		$("#txtRegistroDDireccion").dxTextArea({ value: item.StrDireccion });
		$("#txtRegistroDObservaciones").dxTextArea({ value: item.StrObservaciones });
	}

});
