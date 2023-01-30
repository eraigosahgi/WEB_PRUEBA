
var GrupoValidarRegistroGestion = "GrupoValidarRegistroGestion";

//var app_registro = angular.module("app_registro", ["ngRoute", "AppSrvComboTabla", "AppSrvUnidades", "AppSrvTarifasIva", "AppSrvTarifasImpto1", "AppSrvMonedas", "AppSrvUsuarios", "AppSrvDocumentos", "AppSrvProductos", "AppSrvTransacciones", "AppSrvRegistros", "AppSrvConceptosNotasDIAN", "AppSrvConceptosDocAdicionalDIAN", "AppSrvTerceros", "AppSrvDatosFijos", "AppSrvOpcionesPorUsuario", "AppSrvRegimenTrib", "AppSrvTarifasRetenciones", "AppSrvFormasPago", "AppSrvFEResolucion", "AppSrvPSConfiguraciones", "AppSrvCalendario", "AppSrvDocumentosElectronicos", "AppSrvCiudades", "AppSrvActividadesEconomicas", "AppSrvAyuda", "AppSrvFormatosNet", "AppSrvComprobantes", "AppSrvLicenciamiento", "AppSrvConceptosPago", "AppSrvTiposTerceros", "AppSrvEntidadesFinancieras", "AppSrvTarifasCree", "AppSrvBancos", "AppSrvVendedores", "AppSrvTurnos", "AppSrvEmpleadosContratos", "AppSrvNetos", "AppSrvCalendarioNom", "AppSrvFestivos"]);

var app_registro = angular.module("app_registro", ["AppSrvComboTabla"]);


app_registro.controller('GestionRegistroController', function GestionRegistroController($scope, $rootScope, $location, SrvComboTabla) {

	sessionStorage.setItem("RutaServicios", "http://localhost:58000/");

	$scope.IdRegistro = "";


	$("#summary_Registros").dxValidationSummary(
		{
			validationGroup: GrupoValidarRegistroGestion
		});



	$('#txtRegistro_Tipo_Id').dxSelectBox({
		tabIndex: 2,
		placeholder: 'Seleccione el tipo de identificación',
		dataSource: tipos_identificacion,
		displayExpr: 'Descripcion',
		valueExpr: 'Codigo',
		searchEnabled: true,
	}).dxValidator({
		validationGroup: GrupoValidarRegistroGestion,
		validationRules: [{
			type: "required",
			message: "Seleccione el tipo de identificación."
		}]

	});




	$("#txtRegistro_Identificacion").dxTextBox({
		tabIndex: 0,
		name: "controltxtRegistro_Identificacion",
		onValueChanged: function (data) {
			Datos_Registro_Identificacion = data.value;

		}
	}).dxValidator({
		validationGroup: GrupoValidarRegistroGestion,
		validationRules: [{
			type: "required",
			message: "Bebe ingresar la identificación."
		}]

	});


	$("#txtRegistro_Direccion").dxTextBox({
		tabIndex: 4,
		name: "controltxtRegistro_Direccion",
		onValueChanged: function (data) {
			Datos_Registro_Direccion = data.value;
		}
	}).dxValidator({
		validationGroup: GrupoValidarRegistroGestion,
		validationRules: [{
			type: "required",
			message: "Bebe ingresar la dirección."
		}]

	});


	$("#txtRegistro_Telefono").dxTextBox({
		tabIndex: 5,
		name: "controltxtRegistro_Telefono",
		onValueChanged: function (data) {
			Datos_Registro_StrTelefono = data.value;
		}
	}).dxValidator({
		validationGroup: GrupoValidarRegistroGestion,
		validationRules: [{
			type: "required",
			message: "Bebe ingresar el teléfono."
		}]

	});





	$('#txtRegistro_Tipo_Persona').dxSelectBox({
		tabIndex: 6,
		placeholder: 'Seleccione el tipo de persona',
		dataSource: tipos_persona,
		displayExpr: 'Descripcion',
		valueExpr: 'Codigo',
		searchEnabled: true,
	}).dxValidator({
		validationGroup: GrupoValidarRegistroGestion,
		validationRules: [{
			type: "required",
			message: "Seleccione el tipo de persona."
		}]

	});



	$("#txtRegistro_Razon_Social").dxTextBox({
		tabIndex: 1,
		name: "controltxtRegistro_Razon_Social",
		onValueChanged: function (data) {
			Datos_Registro_Razon_Social = data.value;
		}
	}).dxValidator({
		validationGroup: GrupoValidarRegistroGestion,
		validationRules: [{
			type: "required",
			message: "Bebe ingresar el nombre o razón social."
		}]

	});


	$("#txtRegistro_Email").dxTextBox({
		tabIndex: 3,
		name: "controltxtRegistro_Email",
		onValueChanged: function (data) {
			Datos_Registro_Email = data.value;
		}
	}).dxValidator({
		validationGroup: GrupoValidarRegistroGestion,
		validationRules: [{
			type: "required",
			message: "El Email es requerido."
		}]
	});


	//Botoón guardar
	$("#BtnGuardarRegistro").dxButton({
		tabIndex: 7,
		icon: 'check',
		text: "Registrarme",
		type: "default",
		validationGroup: GrupoValidarRegistroGestion,
		onClick: function (e) {
			var result = e.validationGroup.validate();
			if (result.isValid) {

				if (sessionStorage.getItem("AplicacionCodigo") == 25) {

					$("#gridRegistros_Terceros").dxDataGrid("instance").saveEditData();

				}

				GuardarRegistro();
			}
		}

	});




	$("#BtnCancelarRegistro").dxButton({
		tabIndex: 10,
		icon: "close",
		text: "Cancelar",
		type: "normal",
		onClick: function (e) {
			RegistrosIrAConsulta();
		}
	});







	function GuardarRegistro() {
		//Nuevo

		var ObjRegistro = ({
			StrNit: Datos_Registro_Identificacion,
			StrEmpresa: Datos_Registro_Razon_Social,
			StrTipoId: $('#txtRegistro_Tipo_Id').dxSelectBox("instance").option().value,
			StrMail: Datos_Registro_Email,
			StrDireccion: Datos_Registro_Direccion,
			StrTelefono: Datos_Registro_StrTelefono,
			IntTipoPersona: $('#txtRegistro_Tipo_Persona').dxSelectBox("instance").option().value
		});

		$("#wait").show();
		$.ajax({
			url: sessionStorage.getItem("RutaServicios") + 'Api/CrearClienteNuevo',
			type: 'POST',
			data: ObjRegistro,
			success: function (resp) {
				$("#wait").hide();
				LoadSwalBasic('success', 'Notificación', resp, 'btn btn-success', 'Aceptar');
			}
		});
	}


	limpiarRegistro = function () {



		$("#txtRegistro_Identificacion").dxTextBox({ value: "" });

		$("#txtRegistro_Direccion").dxTextBox({ value: "" });
		$("#txtRegistro_Telefono").dxTextBox({ value: "" });

		$("#txtRegistro_Razon_Social").dxTextBox({ value: "" });
		$("#txtRegistro_Web").dxTextBox({ value: "" });

		$("#txtRegistro_Email").dxTextBox({ value: "" });

	}

});



var tipos_identificacion = [
  {
  	"Codigo": "RC",
  	"Descripcion": "RC - Registro Civil"
  },
  {
  	"Codigo": "TI",
  	"Descripcion": "TI - Tarjeta de Identidad"
  },
  {
  	"Codigo": "CC",
  	"Descripcion": "CC - Cedula de Ciudadania"
  },
  {
  	"Codigo": "TE",
  	"Descripcion": "TE - Tarjeta de Extranjería"
  },
  {
  	"Codigo": "CE",
  	"Descripcion": "CE - Cedula de Extranjería"
  },
  {
  	"Codigo": "NI",
  	"Descripcion": "NI - Numero de Identificación Tributaria"
  },
  {
  	"Codigo": "PA",
  	"Descripcion": "PA - Pasaporte"
  },
  {
  	"Codigo": "DE",
  	"Descripcion": "DE - Tipo de Documento Extranjero"
  },
  {
  	"Codigo": "PT",
  	"Descripcion": "PT - Permiso por Protección Temporal"
  },
  {
  	"Codigo": "PE",
  	"Descripcion": "PE - Permiso Especial de permanencia"
  }
]

var tipos_persona = [
  {
  	"Codigo": "1",
  	"Descripcion": "Natural"
  },
  {
  	"Codigo": "2",
  	"Descripcion": "Jurídica"
  }
]