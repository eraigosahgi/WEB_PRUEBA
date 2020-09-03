app.controller('ControllerConfirmarCompra', function ControllerConfirmarCompra($scope, $http, $location, SrvComboTabla, SrvEcommerceDoc) {


	var ValidarConfirmarCompra = "ValidarConfirmarCompra";

	SrvComboTabla.ObtenerFiltro({
		Nombre: 'Tipo_Identificacion',
		urlapi: '/api/DatosFijos/TipoIdentificacion',
		ValidarVacio: true,
		index: 10000,
		LargoCodigo: 3,
		LargoTexto: 9,
		Grupo_Validacion: ValidarConfirmarCompra,
	}).then(function (Datos) {
		$scope.txtConfirmarCompraTipoIdentificacion = Datos;
	});


	$("#txtConfirmarCompraIdentificacion").dxNumberBox({
		tabIndex: 10001,
		value: "",
		inputAttr: {
			style: "text-align: right;",
		},
	}).dxValidator({
		validationGroup: ValidarConfirmarCompra,
		validationRules: [{
			type: "required",
			message: "El Codigo Postal es requerido."
		},
		]
	});

	$("#txtConfirmarCompraNombres").dxTextBox({
		tabIndex: 10002,
	}).dxValidator({
		validationGroup: ValidarConfirmarCompra,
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

	$("#txtConfirmarCompraApellidos").dxTextBox({
		tabIndex: 10003,
	}).dxValidator({
		validationGroup: ValidarConfirmarCompra,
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

	$("#txtConfirmarCompraCorreo").dxTextBox({
		tabIndex: 10004,
	}).dxValidator({
		validationGroup: ValidarConfirmarCompra,
		validationRules: [{
			type: "required",
			message: "El Correo es requerido."
		},
		{
			type: "email",
			message: "Correo invalido"
		}]
	});

	$("#txtConfirmarCompraTelefono").dxTextBox({
		mask: "(X00) 000-0000",
		maskRules: { "X": /[02-9]/ },
		tabIndex: 10005,
	}).dxValidator({
		validationGroup: ValidarConfirmarCompra,
		validationRules: [{
			type: "required",
			message: "El Teléfono es requerido."
		}]
	});

	$("#txtConfirmarCompraDireccion").dxTextArea({
		tabIndex: 10006,
	}).dxValidator({
		validationGroup: ValidarConfirmarCompra,
		validationRules: [{
			type: "required",
			message: "El Correo es requerido."
		},
		]
	});

	SrvComboTabla.ObtenerFiltro({
		Nombre: 'Pais',
		urlapi: '/api/CiudadesEcommerce/ConsultarCiudades',
		ValidarVacio: true,
		index: 10007,
		LargoCodigo: 3,
		LargoTexto: 9,
		Grupo_Validacion: ValidarConfirmarCompra,
	}).then(function (Datos) {
		$scope.txtConfirmarCompraPais = Datos;
	});

	SrvComboTabla.ObtenerFiltro({
		Nombre: 'Departamento',
		urlapi: '/api/CiudadesEcommerce/ConsultarCiudades',
		ValidarVacio: true,
		index: 10008,
		LargoCodigo: 3,
		LargoTexto: 9,
		Grupo_Validacion: ValidarConfirmarCompra,
	}).then(function (Datos) {
		$scope.txtConfirmarCompraDepartamento = Datos;
	});



	SrvComboTabla.ObtenerFiltro({
		Nombre: 'Ciudad',
		urlapi: '/api/CiudadesEcommerce/ConsultarCiudades',
		ValidarVacio: true,
		index: 10009,
		LargoCodigo: 3,
		LargoTexto: 9,
		Grupo_Validacion: ValidarConfirmarCompra,
	}).then(function (Datos) {
		$scope.txtConfirmarCompraCiudades = Datos;
	});


	$("#txtConfirmarCompraCodigoPostal").dxNumberBox({
		tabIndex: 10010,
		value: ""
	}).dxValidator({
		validationGroup: ValidarConfirmarCompra,
		validationRules: [{
			type: "required",
			message: "El Codigo Postal es requerido."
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
			message: "Debe aceptar los terminos y condiciones"
		},
		]
	});


	$("#btnConfirmarCompraContinuar").dxButton({
		tabIndex: 10013,
		icon: 'todo',
		text: "Continuar",
		type: "default",
		validationGroup: ValidarConfirmarCompra,
		onClick: function (e) {
			var result = e.validationGroup.validate();
			if (result.isValid) {

				var ObjEcommerceComprador = ({
					StrTipoId: txt_hgi_Tipo_Identificacion,
					StrIdentificacion: $("#txtConfirmarCompraIdentificacion").dxNumberBox("instance").option().value,
					StrNombres: $("#txtConfirmarCompraNombres").dxTextBox("instance").option().value,
					StrApellidos: $("#txtConfirmarCompraApellidos").dxTextBox("instance").option().value,
					StrMail: $("#txtConfirmarCompraCorreo").dxTextBox("instance").option().value,
					StrTelefono: $("#txtConfirmarCompraTelefono").dxTextBox("instance").option().value,
					StrDireccion: $("#txtConfirmarCompraDireccion").dxTextArea("instance").option().value,
					StrPais: txt_hgi_Pais,
					StrDepartamento: txt_hgi_Departamento,
					StrCiudad: txt_hgi_Ciudad,
					StrCodigoPostal: $("#txtConfirmarCompraCodigoPostal").dxNumberBox("instance").option().value,
					StrObservaciones: $("#txtConfirmarCompraObservaciones").dxTextArea("instance").option().value
				});

				var ObjEcommerceDoc = [
				{
					StrDataComprador: ObjEcommerceComprador,
					StrDataCarroCompras: $scope.SeleccionProductos
				}]
				
				SrvEcommerceDoc.Guardar(ObjEcommerceDoc).then(function (data) {

				});
			}
		}
	});

	CargarResumenCarrito();
	function CargarResumenCarrito() {

		var total_compra = 0;

		var seleccion_session = [];
		var lista_seleccion;
		seleccion_session = sessionStorage.getItem("SeleccionEcommerce");



		if (seleccion_session == null || seleccion_session == undefined || seleccion_session == '') {
			$scope.SeleccionProductos = [];
		} else {

			lista_seleccion = JSON.parse(seleccion_session);
			$scope.SeleccionProductos = lista_seleccion;

			i = lista_seleccion.length;

			for (var i = 0; i < lista_seleccion.length; i++) {
				total_compra = lista_seleccion[i].PrecioTotal + total_compra;
			}
		}

		$scope.TotalCompra = total_compra;//FormatoHgi.monto(total_compra, 2);


	}



});