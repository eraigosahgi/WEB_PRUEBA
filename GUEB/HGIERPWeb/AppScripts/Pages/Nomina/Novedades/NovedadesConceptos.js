var Novedades = [];
var Agregar = false;
var Editar = false;
var Eliminar = false;
var estadoPeriodo = 1; // 1 = Cerrado / 0 = Abierto

NovedadesConceptos_Storage = [];
AlmacenNovedadesConceptos = new DevExpress.data.ArrayStore({
	key: "IdSeguridad",
	data: NovedadesConceptos_Storage
});

//Controlador de Consulta de Grid
app.controller('ConsultaNovedadesConceptosController', function ($scope, $rootScope, $location, $routeParams, SrvNovedadesP, SrvListaGenerica, SrvComboTabla, SrvConceptosNom, SrvEmpleados, SrvCalendario) {

    // Obtener datos del usuario
    var datos_usuario = JSON.parse(sessionStorage.getItem("DatosUsuario"));

    // Consultar periodo
    SrvCalendario.ConsultarEstado(datos_usuario[0].IntAnoAd, datos_usuario[0].IntPeriodoAd, datos_usuario[0].IntEmpresaAd).then(function (data) {
        // Obtener estado periodo
        estadoPeriodo = data.Datos.IntCerrado;
    });

	var Datos_Novedades_Conceptos_Tipo = 0;
	var Lista_Empleados = [];

	SrvEmpleados.Obtener().then(function (response) {
		Lista_Empleados = response.Datos;
	});

	$scope.TeclaEnterNovedadesPorConceptoCtrl = function () {
		Maestro_Novedades_Conceptos_Obtener();
	}

	SrvListaGenerica.ObtenerFiltro({
		Titulo: "Conceptos",
		Nombre: 'NovedadesC_Conceptos',
		urlapi: '/api/ConceptosNom/ConsultarNew?valida_permiso=false',
		Nombre_Function: "TeclaEnterNovedadesPorConcepto();",
		Grupo_Validacion: "ValidarGestionNovedadesC",
		ValidarVacio: true,
		index: 100,
		LargoCodigo: 3,
		LargoTexto: 9,
		Campo_Codigo: "StrIdConcepto",
		Campo_Descripcion: "StrDescripcion",
	}).then(function (Datos) {
		$scope.TxtNovedadesC_Conceptos = Datos;
	});

	var NovedadesConceptos_tipo = [
		{ Codigo: 0, Descripcion: 'Del Periodo', },
		{ Codigo: 1, Descripcion: 'General', },

	];

	$("#RBNovedadesConceptosTipo").dxRadioGroup({
		//tabIndex: opcion_permiso + 1019,
		items: NovedadesConceptos_tipo,
		layout: "horizontal",
		displayExpr: "Descripcion",
		valueExpr: "Codigo",
		value: 0,
		onValueChanged: function (data) {
			Datos_Novedades_Conceptos_Tipo = data.value;
			Maestro_Novedades_Conceptos_Obtener();
		},
	});

	function Maestro_Novedades_Conceptos_Obtener() {
		NovedadesConceptos_Storage = [];
		$("#gridNovedadesConceptos").dxDataGrid({});
		AlmacenNovedadesConceptos = new DevExpress.data.ArrayStore({
			key: "IdSeguridad",
			data: NovedadesConceptos_Storage,
			onPush: function (changes) {
				$("#gridNovedadesConceptos").dxDataGrid("instance").refresh();
			},
		});

		SrvNovedadesP.ObtenerPorConcepto(txt_hgi_NovedadesC_Conceptos, Datos_Novedades_Conceptos_Tipo).then(function (response) {
			$rootScope.consultarNovedadesConceptos(response);
		});
	}

	$scope.CodigoNovedadC;
	//Consultar Novedades
	$rootScope.consultarNovedadesConceptos = function (data) {

		Agregar = data.Ingresar;
		Editar = data.Editar;
		Eliminar = data.Eliminar;

		data = data.Datos;
		NovedadesConceptos = data;
		$rootScope.CargarNovedadConceptoesConceptos(NovedadesConceptos);
	
		$("#gridNovedadesConceptos").dxDataGrid({
			dataSource: {
				store: AlmacenNovedadesConceptos,
				reshapeOnPush: true,
				pushAggregationTimeout: 100,
			},
			"export": {
				enabled: true,
				fileName: "Novedades",
				id: "BtnExportar",
				allowExportSelectedData: false, texts: { exportAll: "Exportar a Excel" }
			},
			rowAlternationEnabled: true,
			showRowLines: true,
			showColumnLines: true,
			showBorders: true,
			focusedRowEnabled: true,
			key: ["IdSeguridad"],
			filterRow: {
				visible: true,
				applyFilter: "auto"
			},
			headerFilter: {
				visible: true
			},
			paging: {
				pageSize: 20
			},
			pager: {
				showPageSizeSelector: true,
				allowedPageSizes: [15, 20, 25],
				showInfo: true
			},
			columnChooser: {
				enabled: true,
				mode: "select",
				title: "Selector de columnas"
			},
			onContentReady: function (e) { },
			onToolbarPreparing: function (e) {
				var dataGrid = e.component;

				e.toolbarOptions.items.unshift(
                    {
					    location: "after",
					    widget: "dxButton",
					    title: "Actualizar",
					    options: {
						    icon: "refresh", elementAttr: { title: "Actualizar" }, elementAttr: { title: "Actualizar" },
						    onClick: function () {
							    Maestro_Novedades_Conceptos_Obtener();
						    }
					    }
				    },
				    {
					    location: "after",
					    widget: "dxButton",
					    visible: (estadoPeriodo == 1) ? false : Agregar,
					    title: "Agregar",
					    options: {
						    icon: "add", elementAttr: { title: "Nuevo" },
						    onClick: function () {
							    NovedadesConceptosIrAGestion();
							    $rootScope.nuevaNovedadConcepto();
						    }
					    }
				    }
                )
			},
			onFocusedRowChanged: function (e) {
				try {
					CodigoNovedadCGlobal = e.row.key;
				} catch (e) {
					$("#gridNovedadesConceptos").dxDataGrid("instance").refresh();
				}
			},
			onCellPrepared: function (options) {
				var fieldData = options.value,
					fieldHtml = "";
				try {

					if (options.column.dataField == "IntValor") {
						if (fieldData != undefined) {
							var resultado = FormatoHgi.monto(fieldData, ptro_gen_IntDecimalesNom);
							options.cellElement.html(resultado);
						}
					}
				} catch (err) { }
			},
			columns: [
			{
			    caption: "Gestión",
			    visible: (estadoPeriodo == 1) ? false : true,
				width: "auto",
				cellTemplate: function (container, options) {

					Editar = (Editar == true || Editar == "visibility") ? "visibility" : "hidden";
					Eliminar = (Eliminar == true || Eliminar == "visibility") ? "visibility" : "hidden";

					$("<div>")
						.append(
							$("<a style='display: inline-block; text-decoration: none;  margin-right:10px; visibility:" + Editar + " '  title='Editar' class='dx-link dx-link-edit dx-icon-edit' ></a>&nbsp;&nbsp; ").dxButton({
								elementAttr: { title: "Editar" },
								onClick: function () {
									NovedadesConceptosIrAGestion();
									var data = $rootScope.convertir_novedadesc_a_formulario(options.data);

									$rootScope.editarNovedadConcepto(data);
								}
							}).removeClass("dx-button dx-button-normal dx-widget")
					).append($("<a style='display: inline-block; text-decoration: none; visibility:" + Eliminar + "' class='dx-link dx-link-delete dx-icon-trash'></a>&nbsp;&nbsp;").dxButton({
						elementAttr: { title: "Eliminar" },
						onClick: function () {
							LoadSwalConfirm('error', 'Eliminar', '¿Desea eliminar el registro ' + options.data.IdSeguridad + '?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.EliminarNovedad, options.data.IdSeguridad);
						}
					}).removeClass("dx-button dx-button-normal dx-widget")
					).append($("")).appendTo(container);
				}
			},
			{
				caption: "Empleado",
				dataField: "StrEmpleado",
				dataType: "string",
			},
			{
				caption: "Nombre",
				dataField: "StrEmpleado",
				lookup: {
					dataSource: Lista_Empleados,
					valueExpr: "StrIdEmpleado",
					displayExpr: "StrNombre"
				},
			},
			{
				caption: "Contrato",
				dataField: "IntContrato",
				inputAttr: {
					style: "width: 100%; text-align:right;",
				},
			},
			{
				dataField: "IntDocumento",
				caption: "Documento",
				inputAttr: {
					style: "width: 100%; text-align:right;",
				},
			},
			{
				caption: "Cantidad",
				dataField: "IntHoras",
				inputAttr: {
					style: "width: 100%; text-align:right;",
				},
			},
			{
				caption: "Valor",
				dataField: "IntValor",
				format: {
					type: "fixedPoint",
					precision: ptro_gen_IntDecimalesNom
				},
				inputAttr: {
					style: "width: 100%; text-align:right;",
				},
			},
			{
				caption: "Fecha Inicial",
				dataField: "DatFechaInicial",
				dataType: "date",
				format: "yyyy-MM-dd",
			},
			{
				caption: "Fecha Final",
				dataField: "DatFechaFinal",
				dataType: "date",
				format: "yyyy-MM-dd",
			},
			]
		});
	}

	//Carga los Datos al array
	$rootScope.CargarNovedadConceptoesConceptos = function (data) {
		if (data != "") {
			data.forEach(function (d) {
				NovedadesConceptos_Storage = d;
				AlmacenNovedadesConceptos.push([{ type: "insert", data: NovedadesConceptos_Storage }]);
			});
		}
	}

	setTimeout(function () {
		$('#txt_filtro_Novedades_Conceptos').focus();
	}, 500);

});

//Controlador de gestión 
app.controller('GestionNovedadesConceptosController', function ($scope, $rootScope, $location, SrvListaGenerica, SrvComboTabla, SrvNovedadesP, SrvEmpleados) {

	SrvListaGenerica.ObtenerFiltro({
		Titulo: "Empleado",
		Nombre: 'NovedadesC_Empleados',
		urlapi: '/api/Empleados/ConsultarNew?valida_permiso=false',
		Grupo_Validacion: "ValidarGestionNovedadesC",
		Nombre_Function: "TeclaEnterNovedadesEmpleado();",
		ValidarVacio: true,
		index: 4,
		LargoCodigo: 4,
		LargoTexto: 8,
		Campo_Seguridad: "IdSeguridad",
		Campo_Codigo: "StrIdEmpleado",
		Campo_Descripcion: "StrNombre",
	}).then(function (Datos) {
		$scope.TxtNovedadesConceptos_Empleado = Datos;
	});

	var Proceso = "Nuevo";

	var ValidarGestionNovedadesC = "ValidarGestionNovedadesC";
	$("#summary_NovedadesConceptos").dxValidationSummary({ validationGroup: ValidarGestionNovedadesC });

	$("#txtNovedades_Conceptos_Contrato").dxNumberBox({
		tabIndex: 101,
		inputAttr: {
			style: "width: 100%; text-align:right;",
		},
	}).dxValidator({
		validationGroup: ValidarGestionNovedadesC,
		validationRules: [{
			type: "required",
			message: "Debe Indicar el Numero de Contrato"
		}, {
			type: "stringLength",
			max: 6,
			min: 1,
			message: "El código del Contrato no puede ser mayor a 6 caracteres"
		}]
	});

	$("#txtNovedades_Conceptos_Documento").dxNumberBox({
		tabIndex: 102,
		inputAttr: {
			style: "width: 100%; text-align:right;",
		},
	}).dxValidator({
		validationGroup: ValidarGestionNovedadesC,
		validationRules: [{
			type: "required",
			message: "Debe Indicar el Numero de Contrato"
		}, {
			type: "stringLength",
			max: 6,
			min: 1,
			message: "El código del Contrato no puede ser mayor a 6 caracteres"
		}]
	});

	$("#txtNovedades_Conceptos_Cantidad").dxNumberBox({
		tabIndex: 103,
		format: {
			type: "fixedPoint",
			precision: ptro_gen_IntDecimalesNom
		},
		inputAttr: {
			style: "width: 100%; text-align:right;",
		},
	}).dxValidator({
		validationGroup: ValidarGestionNovedadesC,
		validationRules: [{
			type: "required",
			message: "Debe Indicar la Cantidad"
		}]
	});

	$("#txtNovedades_Conceptos_Valor").dxNumberBox({
		tabIndex: 104,
		value: 0,
		format: {
			type: "fixedPoint",
			precision: ptro_gen_IntDecimalesNom
		},
		inputAttr: {
			style: "width: 100%; text-align:right;",
		},
	}).dxValidator({
		validationGroup: ValidarGestionNovedadesC,
		validationRules: [{
			type: "required",
			message: "Debe Indicar el Valor"
		}]
	});

	$("#txtNovedades_Conceptos_FechaInicial").dxDateBox({
		value: new Date().toDateString(),
		dataType: "date",
		displayFormat: "yyyy-MM-dd",
		tabIndex: 105,
	});

	$("#txtNovedades_Conceptos_FechaFinal").dxDateBox({
		value: new Date().toDateString(),
		dataType: "date",
		displayFormat: "yyyy-MM-dd",
		tabIndex: 106,
	});

	$("#txtNovedades_Conceptos_Observaciones").dxTextArea({
		tabIndex: 107,
		value: ""
	}).dxTextArea("instance");

	//Guardar Novedades
	function GuardarNovedadConcepto() {
		//Nuevo
		if (Proceso == "Nuevo") {

			Obj = $rootScope.convertir_novedadesc_a_Servicio();

			SrvNovedadesP.Guardar($("#RBNovedadesConceptosTipo").dxRadioGroup("instance").option().value, Obj).then(function (data) {

				Nuevo = $rootScope.convertir_novedadesc_a_formulario(data.Datos[0]);
				$rootScope.CargarNovedadConcepto(Nuevo);
				FocoRegistro(Nuevo.IdSeguridad);

				NovedadesConceptosIrAConsulta();
				LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
			}, function (response) {
				//$('#txtStrIdProducto').focus();
			});
		}
		//Editar
		if (Proceso == "Editar") {

			Obj = $rootScope.convertir_novedadesc_a_Servicio();

			SrvNovedadesP.Editar(CodigoNovedadConceptoGlobal, $("#RBNovedadesConceptosTipo").dxRadioGroup("instance").option().value, Obj).then(function (data) {

				var Registro = $rootScope.convertir_novedadesc_a_formulario(data.Datos[0]);

				AlmacenNovedadesConceptos.push([{
					type: "update",
					key: Registro.IdSeguridad,
					data: Registro
				}]);

				limpiarNovedad();
				FocoRegistro(Registro.IdSeguridad);

				NovedadesConceptosIrAConsulta();
				LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
			}, function (response) {
				$('#txtStrIdProducto').focus();
			});
		}
	}

	function FocoRegistro(registro) {
		setTimeout(function () {
			$("#gridNovedadesConceptos").dxDataGrid({ focusedRowKey: registro });
		}, 500);
	}

	//Nuevo
	$rootScope.nuevaNovedadConcepto = function () {
		limpiarNovedad();
		Proceso = "Nuevo";
		setTimeout(function () {
			$('#txt_filtro_NovedadesC_Empleado').focus();
		}, 500);
	}

	//Editar
	$rootScope.editarNovedadConcepto = function (data) {
		Proceso = "Editar";

		try {
			Set_NovedadesC_Empleados(data.StrEmpleado);
		} catch (e) {
		}
		setTimeout(function () {
			$('#txt_filtro_NovedadesC_Empleado').focus();
		}, 500);

		$("#txtNovedades_Conceptos_Contrato").dxNumberBox({ value: data.IntContrato });
		$("#txtNovedades_Conceptos_Documento").dxNumberBox({ value: data.IntDocumento });
		$("#txtNovedades_Conceptos_Cantidad").dxNumberBox({ value: data.IntHoras });
		$("#txtNovedades_Conceptos_Valor").dxNumberBox({ value: data.IntValor });
		$("#txtNovedades_Conceptos_FechaInicial").dxDateBox({ value: data.DatFechaInicial });
		$("#txtNovedades_Conceptos_FechaFinal").dxDateBox({ value: data.DatFechaFinal });
		$("#txtNovedades_Conceptos_Observaciones").dxTextArea({ value: data.StrObservaciones });
		CodigoNovedadConceptoGlobal = data.IdSeguridad;
	}

	limpiarNovedad = function () {

		$("#txtNovedades_Conceptos_Contrato").dxNumberBox({ value: "" });
		$("#txtNovedades_Conceptos_Documento").dxNumberBox({ value: "" });
		$("#txtNovedades_Conceptos_Cantidad").dxNumberBox({ value: 0 });
		$("#txtNovedades_Conceptos_Valor").dxNumberBox({ value: 0 });
		$("#txtNovedades_Conceptos_FechaInicial").dxDateBox({ value: new Date().toDateString() });
		$("#txtNovedades_Conceptos_FechaFinal").dxDateBox({ value: new Date().toDateString() });
		$("#txtNovedades_Conceptos_Observaciones").dxTextArea({ value: "" });

		try {
			Set_NovedadesC_Empleados("");
		} catch (e) {
		}
		Proceso = "Nuevo";
		$('.validation-summary-errors').remove();
	}

	///Convertir a Formulario
	$rootScope.convertir_novedadesc_a_formulario = function (data) {

		var datos =
			{
				IdSeguridad: data.IdSeguridad,
				StrConcepto: data.StrConcepto,
				StrEmpleado: data.StrEmpleado,
				IntContrato: data.IntContrato,
				IntDocumento: data.IntDocumento,
				IntValor: data.IntValor,
				IntHoras: data.IntHoras,
				DatFechaInicial: data.DatFechaInicial,
				DatFechaFinal: data.DatFechaFinal,
				StrObservaciones: data.StrObservaciones
			};
		return datos;
	}

	//Convertir a Servicio para enviarlo a las Apis
	$rootScope.convertir_novedadesc_a_Servicio = function (data) {

		var Obj = ({
			StrEmpleado: txt_hgi_NovedadesC_Empleados,
			StrConcepto: txt_hgi_NovedadesC_Conceptos,
			IntContrato: $("#txtNovedades_Conceptos_Contrato").dxNumberBox("instance").option().value,
			IntDocumento: $("#txtNovedades_Conceptos_Documento").dxNumberBox("instance").option().value,
			IntValor: $("#txtNovedades_Conceptos_Valor").dxNumberBox("instance").option().value,
			IntHoras: $("#txtNovedades_Conceptos_Cantidad").dxNumberBox("instance").option().value,
			DatFechaInicial: new Date($("#txtNovedades_Conceptos_FechaInicial").dxDateBox("instance").option().value).toDateString(),
			DatFechaFinal: new Date($("#txtNovedades_Conceptos_FechaFinal").dxDateBox("instance").option().value).toDateString(),
			StrObservaciones: $("#txtNovedades_Conceptos_Observaciones").dxTextArea("instance").option().value
		});

		return Obj;
	}

	//Eliminar Producto
	$rootScope.EliminarNovedad = function (id) {
		SrvNovedadesP.Eliminar($("#RBNovedadesConceptosTipo").dxRadioGroup("instance").option().value, id).then(function (data) {
			AlmacenNovedadesConceptos.push([{
				type: "remove",
				key: id
			}]);

			$("#gridNovedadesConceptos").dxDataGrid("instance").refresh();
		});
	}

	//Botoón guardar
	$("#BtnGuardarNovedadConcepto").dxButton({
		tabIndex: 108,
		icon: 'save',
		text: "Guardar",
		type: "default",
		validationGroup: ValidarGestionNovedadesC,
		onClick: function (e) {
			var result = e.validationGroup.validate();
			if (result.isValid) {
				GuardarNovedadConcepto();
			}
		}
	});

	$("#BtnCancelarNovedadConcepto").dxButton({
		tabIndex: 109,
		icon: "close",
		text: "Cerrar",
		type: "normal",
		onClick: function (e) {
			NovedadesConceptosIrAConsulta();
		}
	});

	//Inserta el registro nuevo en el almacen
	$rootScope.CargarNovedadConcepto = function (data) {
		if (data != "") {
			try {
				AlmacenNovedadesConceptos.push([{ type: "insert", data: data }]);
			} catch (e) {

			}
		}
	}

	$scope.TeclaEnterNovedadesEmpleadoCtrl = function () {
		if (txt_hgi_NovedadesC_Empleados != undefined && txt_hgi_NovedadesC_Empleados != "") {
			SrvEmpleados.ObtenerPorEmpleado(txt_hgi_NovedadesC_Empleados).then(function (response) {
				$("#txtNovedades_Conceptos_Contrato").dxNumberBox({ value: response.Contrato });
			});
		}
	}

});

function TeclaEnterNovedadesPorConcepto() {
	angular.element('#ConsultaNovedadesConceptosController').scope().TeclaEnterNovedadesPorConceptoCtrl();
}

function TeclaEnterNovedadesEmpleado() {
	angular.element('#GestionNovedadesConceptosController').scope().TeclaEnterNovedadesEmpleadoCtrl();
}

//Gestionar consulta y edición
function NovedadesConceptosIrAConsulta() {
	$("#PnlGridNovedadesConceptos").show();
	$("#PnlGestionNovedadesConceptos").hide();
}

function NovedadesConceptosIrAGestion() {
	$("#PnlGridNovedadesConceptos").hide();
	$("#PnlGestionNovedadesConceptos").show();
}