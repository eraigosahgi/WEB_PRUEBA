
var Datos_CampoGeneral = true, Datos_CampoVacaciones = false, Datos_CampoRetirados = false;

app.controller('InfoPlanillaPagoController', function InfoPlanillaPagoController($scope, $rootScope, $location, SrvComboTabla, SrvEmpleados) {

	//Se definen titulos para la pagina y su ubicación

	$('#lblRutaPagina').text("Informes Nómina");
	$('#lbltituloPagina').text("Planilla Pago");

	SrvComboTabla.ObtenerFiltro({
		Nombre: 'InfoPlanillaPagoEmpleado',
		Titulo: 'Empleado',
		urlapi: '/api/Empleados/Consultar?valida_permiso=false',
		ValidarVacio: false,
		LargoCodigo: 3,
		LargoTexto: 9,
		index: 00001,
		Nombre_Function: "TeclaEnterInfoPlanillaPago_Empleado();",
	}).then(function (Datos) {
		$scope.TxtInfoPlanillaPago_Empleado = Datos;
	});

	$("#TxtInfoPlanillaPago_Opcion_General").dxCheckBox({
		text: 'General',
		value: Datos_CampoGeneral,
		accessKey: "TxtInfoPlanillaPago_Opcion_General",
		onValueChanged: function (data) {
			if (data.value == true)
				data.value = 1;
			else
				data.value = 0;
			Datos_CampoGeneral = data.value;
		}, onContentReady: function (e) {
			$('#TxtInfoPlanillaPago_Opcion_General').keydown(function (data) {
				if (data.keyCode == 13 || data.keyCode == 113) {
					$('#TxtInfoPlanillaPago_Opcion_Vacaciones').focus();
				}
			});
		}
	});

	$("#TxtInfoPlanillaPago_Opcion_Vacaciones").dxCheckBox({
		text: 'Vacaciones',
		value: Datos_CampoVacaciones,
		accessKey: "TxtInfoPlanillaPago_Opcion_Vacaciones",
		onValueChanged: function (data) {
			if (data.value == true)
				data.value = 1;
			else
				data.value = 0;
			Datos_CampoVacaciones = data.value;
		}, onContentReady: function (e) {
			$('#TxtInfoPlanillaPago_Opcion_Vacaciones').keydown(function (data) {
				if (data.keyCode == 13 || data.keyCode == 113) {
					$('#TxtInfoPlanillaPago_Opcion_Retirados').focus();
				}
			});
		}
	});

	$("#TxtInfoPlanillaPago_Opcion_Retirados").dxCheckBox({
		text: 'Retirados',
		value: Datos_CampoRetirados,
		accessKey: "TxtInfoPlanillaPago_Opcion_Retirados",
		onValueChanged: function (data) {
			if (data.value == true)
				data.value = 1;
			else
				data.value = 0;
			Datos_CampoRetirados = data.value;
		}, onContentReady: function (e) {
			$('#TxtInfoPlanillaPago_Opcion_Retirados').keydown(function (data) {
				if (data.keyCode == 13 || data.keyCode == 113) {
					$('#txt_filtro_ConceptosNomTipoConcepto').focus();
				}
			});
		}
	});

	$("#BtnGenerarInfoPlanillaPago").dxDropDownButton({
		items: profileSettings,
		splitButton: true,
		onButtonClick: function (e) {
			//Evento principal
		},
		onItemClick: function (e) {
			//Evento opciones
		},
		text: "Generar",
		icon: "print",
		displayExpr: "Descripcion",
		keyExpr: "ID",
		useSelectMode: false
	});

	$scope.TeclaEnterInfoPlanillaPago_EmpleadoCtrl = function () {
		$('#txt_filtro_InfoPlanillaPagoEmpleado').focus();
	}


	function BtnGenerarInfoPlanillaPago(opcion) {
		//0: Genera informe
		//1: Exporta PDF
		//2:Envía E-mail
	}

});

function TeclaEnterInfoPlanillaPago_Empleado() {
	angular.element('#InfoPlanillaPagoController').scope().TeclaEnterInfoPlanillaPago_EmpleadoCtrl();
}

var profileSettings = [
    { ID: 1, Descripcion: "PDF", icon: "exportpdf" },
    { ID: 2, Descripcion: "E-mail", icon: "message" },
];
