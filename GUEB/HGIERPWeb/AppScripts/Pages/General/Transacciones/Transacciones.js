
DevExpress.localization.locale(navigator.language);

var Transacciones = [];
var Agregar = false;
var Editar = false;
var Eliminar = false;
var CodigoTransaccionGlobal;
var GrupoValidarTransaccionGestion = "GrupoValidarTransaccionGestion";


app.controller('TransaccionesConsultaController', function TransaccionesConsultaController($scope, $rootScope, $location, SrvComboTabla, SrvTransacciones) {

	$('#lbltituloPagina').text("Maestro de Transacciones");
	$('#lblRutaPagina').text("Transacciones");

	obtener();

	function obtener() {
		Transacciones_Storage = [];
		AlmacenTransacciones = new DevExpress.data.ArrayStore({
			key: "IntIdTransaccion",
			data: Transacciones_Storage
		});
		SrvTransacciones.Obtener().then(function (response) {
			$rootScope.consultarTransacciones(response);
		});
	}



	$scope.CodigoTransaccion;
	//Consultar Transacciones

	$rootScope.consultarTransacciones = function (data) {
		Transacciones = data;
		$rootScope.cargarTransacciones(Transacciones);
		$("#gridTransacciones").dxDataGrid({
			dataSource: {
				store: AlmacenTransacciones,
				reshapeOnPush: true
			},
			"export": {
				enabled: true,
				fileName: "Transacciones",
				id: "BtnExportar",
				allowExportSelectedData: false
			},
			rowAlternationEnabled: true,
			showRowLines: true,
			showColumnLines: true,
			showBorders: true,
			focusedRowEnabled: true,
			keyExpr: "IntIdTransaccion",
			filterRow: {
				visible: true,
				applyFilter: "auto"
			},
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
			onContentReady: function (e) {
				if (Agregar) {
					$("#BtnAgregarTransaccion").dxButton({
						icon: "plus",
						onClick: function (e) {
							abrirModal('modal_Transacciones');
							$rootScope.nuevaTransaccion();
						}
					});
				}
			},
			onFocusedRowChanged: function (e) {
				try {
					CodigoTransaccionGlobal = e.row.key;
				} catch (e) {
					$("#gridTransacciones").dxDataGrid("instance").refresh();
				}
			},
			columns: [
			{
				caption: "Gestión",
				width: "auto",
				cellTemplate: function (container, options) {

					Agregar = options.data.Permiso.Ingresar;

					Editar = (options.data.Permiso.Editar == true || options.data.Permiso.Editar == "visibility") ? "visibility" : "hidden";
					Eliminar = (options.data.Permiso.Eliminar == true || options.data.Permiso.Eliminar == "visibility") ? "visibility" : "hidden";

					$("<div>")
						.append(
							$("<a style='display: inline-block;  margin-right:10px; visibility:" + Editar + " '  title='Editar' class='dx-link dx-link-edit dx-icon-edit' ></a>&nbsp;&nbsp; ").dxButton({
								onClick: function () {
									abrirModal('modal_Transacciones');
									$rootScope.editarTransaccion(options.data);
								}
							}).removeClass("dx-button dx-button-normal dx-widget")
					)
					.append(
							$("<a style='display: inline-block; visibility:" + Eliminar + "' class='dx-link dx-link-delete dx-icon-trash'></a>&nbsp;&nbsp;").dxButton({
								onClick: function () {

									var r = confirm("Desea eliminar la Transaccion '" + options.data.IntIdTransaccion + "' ?");
									if (r == true) {
										$rootScope.EliminarTransaccion(options.data.IntIdTransaccion);
									}
								}
							}).removeClass("dx-button dx-button-normal dx-widget")
					)
						.append($(""))
						.appendTo(container);
				}
			},

			{
				dataField: "IntIdTransaccion",
				caption: "Transacción",
				dataType: "string"
			}, {
				caption: "Descripción",
				dataField: "StrDescripcion",
				dataType: "string"
			}
			]
		});
		$("#gridTransacciones").dxDataGrid("instance").refresh();

	}





	//Eliminar Transaccion
	$rootScope.EliminarTransaccion = function (Transaccion) {
		SrvTransacciones.Eliminar(Transaccion).then(function (data) {
			AlmacenTransacciones.push([{
				type: "remove",
				key: Transaccion
			}]);

			$("#gridTransacciones").dxDataGrid("instance").refresh();
		});
	}
	//Boton actualizar
	$("#BtnActualizarTransaccion").dxButton({
		icon: "refresh",
		onClick: function (e) {
			obtener();
		}
	});
	//Carga los Datos al array
	$rootScope.cargarTransacciones = function (data) {
		if (data != "") {
			data.forEach(function (d) {
				Transacciones_Storage = d;
				AlmacenTransacciones.push([{ type: "insert", data: Transacciones_Storage }]);
			});
		}
	}



});






app.controller('TransaccionesGestionController', function TransaccionesGestionController($scope, $rootScope, $location, SrvComboTabla) {



	$("#TxtTransaccion_Codigo").dxTextBox({
		tabIndex: 5,
		name: "controlTxtTransaccion_Codigo",
		onValueChanged: function (data) {
			Datos_StrMoneda = data.value;
		}
	}).dxValidator({
		validationGroup: GrupoValidarTransaccionGestion,
		validationRules: [{
			type: "required",
			message: "El código es requerido."
		}, {
			type: "stringLength",
			max: 50,
			min: 0,
			message: "El valor en letras no puede ser mayor a 50 caracteres"
		}]
	});


	$("#TxtTransaccion_Descripcion").dxTextBox({
		tabIndex: 5,
		name: "controlTxtTransaccion_Descripcion",
		onValueChanged: function (data) {
			Datos_StrMoneda = data.value;
		}
	}).dxValidator({
		validationGroup: GrupoValidarTransaccionGestion,
		validationRules: [{
			type: "required",
			message: "La descripción es requerida."
		}, {
			type: "stringLength",
			max: 50,
			min: 0,
			message: "El valor en letras no puede ser mayor a 50 caracteres"
		}]
	});

	$("#TxtTransaccion_PuntoVenta").dxCheckBox({
		value: true,
		text: 'Punto Venta'
	});

	$("#TxtTransaccion_Activa").dxCheckBox({
		value: true,
		text: 'Activa'
	});

	$("#TxtTransaccion_ControlConsecutivo").dxCheckBox({
		value: true,
		text: 'Control Consecutivo'
	});

	$("#TxtTransaccion_Visible").dxCheckBox({
		value: true,
		text: 'Visible'
	});


	$("#TxtTransaccion_Cuadre").dxRadioGroup({
		items: datos_operaciones,
		value: datos_operaciones[0],
		layout: "horizontal",
		displayExpr: "Descripcion",
		valueExpr: "Codigo",
	});

	$("#TxtTransaccion_OperacionDoc").dxRadioGroup({
		items: datos_operaciones,
		value: datos_operaciones[0],
		displayExpr: "Descripcion",
		valueExpr: "Codigo",
		layout: "horizontal"
	});



	SrvComboTabla.ObtenerFiltro({
		Nombre: 'ImpresionTransaccion',
		urlapi: '/api/DatosFijosApi/ConsultarModoCon/',
		ValidarVacio: true,
		index: 4,
		LargoCodigo: 3,
		LargoTexto: 9,
		Grupo_Validacion: GrupoValidarTransaccionGestion
	}).then(function (Datos) {
		$scope.TxtTransaccion_Impresion = Datos;
	});



	SrvComboTabla.ObtenerFiltro({
		Nombre: 'TipoDocElectronico',
		urlapi: '/api/DatosFijosApi/ConsultarModoCon/',
		ValidarVacio: true,
		index: 4,
		LargoCodigo: 3,
		LargoTexto: 9,
		Grupo_Validacion: GrupoValidarTransaccionGestion
	}).then(function (Datos) {
		$scope.TxtTransaccion_TipoDocElectronico = Datos;
	});



	$rootScope.nuevaTransaccion = function () {
		limpiarTransaccion();
		Proceso = "Nuevo";
		$('input[accesskey="IntIdTransaccion"]').attr('id', 'TxtTransaccion_Codigo');
		setTimeout(function () {
			$('#TxtTransaccion_Codigo').focus();
		}, 500);
	}

	$rootScope.editarTransaccion = function (data) {
		CodigoTransaccionGlobal = data.IntIdTransaccion;

		Proceso = "Editar";
		//Deshabilitamos el control de cogido
		$("#TxtTransaccion_Codigo").dxTextBox({ disabled: true });
		setTimeout(function () {
			//Enviamos el foco a la descripción del registro
			$('input[name="controlTxtTransaccion_Descripcion"]').focus();
		}, 100);
	}

	limpiarTransaccion = function () {
		$("#TxtTransaccion_Codigo").dxTextBox({ disabled: false });

		setTimeout(function () {
			//Enviamos el foco a la descripción del registro
			$('input[name="controlTxtTransaccion_Codigo"]').focus();
		}, 100);

		Proceso = "Nuevo";
		$('.validation-summary-errors').remove();
	}

});


var datos_operaciones = [
{ Codigo: 1, Descripcion: 'Suma', },
{ Codigo: 2, Descripcion: 'Resta', },
{ Codigo: 3, Descripcion: 'Ninguna', },
];