app.controller('ControllerDireccionesComprador', function ControllerDireccionesComprador($scope, $rootScope, $http, $location, SrvComboTabla, SrvCiudades, SrvDireccionesComprador) {

	var summary_ValidarCamposDireccion = "summary_ValidarCamposDireccion";
	$("#summary_ValidarCamposDireccion").dxValidationSummary({ validationGroup: summary_ValidarCamposDireccion });

	var operacion = "Insertar", IdSeguridadRegistro = "00000000-0000-0000-0000-000000000000";

	$rootScope.CargarFormRegistrarDireccion = function () {

		$rootScope.OcultarPaneles();
		$("#PnlRegistroDirecciones").show();
		$rootScope.CrearMenu();

		CargarDirecciones();

		SrvCiudades.ObtenerCiudadesEcommerce().then(function (data) {

			$('#txtRegistroDCiudad').dxSelectBox({
				name: "txtRegistroDCiudad",
				tabIndex: 1000001,
				dataSource: data,
				displayExpr: 'Descripcion',
				valueExpr: 'Codigo',
				searchEnabled: true,
				searchMode: "contains",
				searchExpr: ['Codigo', 'Descripcion'],
				placeholder: "Seleccione la Ciudad",
			}).dxValidator({
				validationGroup: summary_ValidarCamposDireccion,
				validationRules: [{
					type: "required",
					message: "La Ciudad es requerida."
				}]
			});

		});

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
			StrCiudad: $("#txtRegistroDCiudad").dxSelectBox("instance").option().value,
			StrDireccion: $("#txtRegistroDDireccion").dxTextArea("instance").option().value,
			StrObservaciones: $("#txtRegistroDObservaciones").dxTextArea("instance").option().value
		};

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
		$('#txtRegistroDCiudad').dxSelectBox({ value: null });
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
		$('#txtRegistroDCiudad').dxSelectBox({ value: item.StrCiudad });
		$("#txtRegistroDDireccion").dxTextArea({ value: item.StrDireccion });
		$("#txtRegistroDObservaciones").dxTextArea({ value: item.StrObservaciones });
	}

});
