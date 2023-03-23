
var Datos_CampoGeneral = true, Datos_CampoVacaciones = false, Datos_CampoRetirados = false, Datos_ComboVacaciones = "General", Datos_ComboNovedades = "Todas";

app.controller('InfoPlanillaPagoController', function InfoPlanillaPagoController($scope, $rootScope, $location, SrvComboTabla, SrvListaGenerica, SrvInformes) {

    // Empleado
    SrvListaGenerica.ObtenerFiltro({
		Nombre: 'IPlanillaPagoEmpleado',
		Titulo: 'Empleado',
		urlapi: '/api/Empleados/ConsultarNew?valida_permiso=false',
		ValidarVacio: false,
		LargoCodigo: 3,
		LargoTexto: 9,
		index: 00001,
		Campo_Codigo: "StrIdEmpleado",
		Campo_Descripcion: "StrNombre",
		Nombre_Function: "TeclaEnterInfoPlanillaPago_Empleado();",
		EsFiltro: true,
	}).then(function (Datos) {
		$scope.TxtInfoPlanillaPago_Empleado = Datos;
	});

    // General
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

    // Vacaciones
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

    // Retirados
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

    // Botón Generar
	$("#BtnGenerarInfoPlanillaPago").dxDropDownButton({
		items: profileSettings,
		splitButton: true,
		onButtonClick: function (e) {
			//Evento principal
			BtnGenerarInfoPlanillaPago(0);
		},
		onItemClick: function (e) {
			//Evento opciones
			BtnGenerarInfoPlanillaPago(e.itemData.ID);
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

		data_campos[0].Campo = "Sucursal";
		data_campos[0].Texto = "*";

		data_campos[1].Campo = "CCosto";
		data_campos[1].Texto = "*";

		data_campos[2].Campo = "SubCCosto";
		data_campos[2].Texto = "*";

		data_campos[3].Campo = "Empleado";
		data_campos[3].Texto = (txt_hgi_IPlanillaPagoEmpleado == "") ? "*" : txt_hgi_IPlanillaPagoEmpleado;

		var reporte = {
			InformePadre: "2530422",
			Informe: "2530422",

			Filtro1: Datos_CampoGeneral,
			Filtro2: Datos_CampoVacaciones,
			Filtro3: Datos_CampoRetirados,

			Combo1: Datos_ComboNovedades,
			Combo2: Datos_ComboVacaciones,

			OperacionBoton: opcion,

			AGrupoRep: data_campos
		}

		if (opcion == 0) {
			$.ajax({
				url: sessionStorage.getItem("RutaServicios") + '/api/ObtenerAutenticacion', type: 'GET',
				headers:
				{
					'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
				},
				success: function (datos) {
					OpenNewWindowPost(sessionStorage.getItem("RutaServicios") + "/Views/Informes.aspx", {
						auth: JSON.stringify(datos),
						grupo_reporte: JSON.stringify(reporte)
					});
				}
			});
		}

		else if (opcion == 2) {
			SrvInformes.EmailPlanillaPagoNomina(reporte).then(function (response) {
				console.log(response);

				if (response.lenght > 0) {
					$("#gridResultadoEnvio").dxDataGrid({
						dataSource: response,
						showRowLines: true,
						showColumnLines: true,
						showBorders: true,
						allowColumnResizing: true,
						headerFilter: {
							visible: true
						},
						paging: {
							pageSize: 10
						},
						pager: {
							showPageSizeSelector: true,
							allowedPageSizes: [10, 15, 20],
							showInfo: true
						},
						columns: [
						{
							caption: "Fecha",
							dataField: "Fecha",
							dataType: "date",
							format: "yyyy-MM-dd HH:mm",
						}, {
							caption: "Asunto",
							dataField: "Asunto",
							dataType: "string"
						}, {
							caption: "E-Mail",
							dataField: "Mail",
							dataType: "string"
						},
						{
							caption: "Resultado",
							dataField: "Resultado",
							dataType: "string"
						}]
					});

					abrirModal('modal_info_nom_planilla_pago');
				}				

			}, function (response) {
				$('#wait').hide();
				LoadSwalBasic('warning', 'Notificación', response, 'btn btn-warning', 'Aceptar');
			});
		}

	}

	data_campos = [
	{
		TieneMaestro: false,
		Muestra: false,
		Campo: "",
		Texto: "",
		ID: 1,
		Sp: false,
		Repite: false,
		Alto: "15",
		Borde: 0,
		OrdenC: "Codigo",
		OrdenAsc: true,
		CargaDefecto: false
	},
	{
		TieneMaestro: false,
		Muestra: false,
		Campo: "",
		Texto: "",
		ID: 2,
		Sp: false,
		Repite: false,
		Alto: "15",
		Borde: 0,
		OrdenC: "Codigo",
		OrdenAsc: true,
		CargaDefecto: false
	},
	{
		TieneMaestro: false,
		Muestra: false,
		Campo: "",
		Texto: "",
		ID: 3,
		Sp: false,
		Repite: false,
		Alto: "15",
		Borde: 0,
		OrdenC: "Codigo",
		OrdenAsc: true,
		CargaDefecto: false
	},
	{
		TieneMaestro: false,
		Muestra: false,
		Campo: "",
		Texto: "",
		ID: 4,
		Sp: false,
		Repite: false,
		Alto: "15",
		Borde: 0,
		OrdenC: "Codigo",
		OrdenAsc: true,
		CargaDefecto: false
	},
	{
		TieneMaestro: false,
		Muestra: false,
		Campo: "",
		Texto: "",
		ID: 5,
		Sp: false,
		Repite: false,
		Alto: "15",
		Borde: 0,
		OrdenC: "Codigo",
		OrdenAsc: true,
		CargaDefecto: false
	},
	{
		TieneMaestro: false,
		Muestra: false,
		Campo: "",
		Texto: "",
		ID: 6,
		Sp: false,
		Repite: false,
		Alto: "15",
		Borde: 0,
		OrdenC: "Codigo",
		OrdenAsc: true,
		CargaDefecto: false
	},
	{
		TieneMaestro: false,
		Muestra: false,
		Campo: "",
		Texto: "",
		ID: 7,
		Sp: false,
		Repite: false,
		Alto: "15",
		Borde: 0,
		OrdenC: "Codigo",
		OrdenAsc: true,
		CargaDefecto: false
	}
	];

});

function TeclaEnterInfoPlanillaPago_Empleado() {
	angular.element('#InfoPlanillaPagoController').scope().TeclaEnterInfoPlanillaPago_EmpleadoCtrl();
}

var profileSettings = [
    //{ ID: 1, Descripcion: "PDF", icon: "exportpdf" },
    { ID: 2, Descripcion: "E-mail", icon: "message" },
];
