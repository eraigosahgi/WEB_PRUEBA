var Novedades = [];
var Agregar = false;
var Editar = false;
var Eliminar = false;

Novedades_Storage = [];
AlmacenNovedades = new DevExpress.data.ArrayStore({
	key: "IdSeguridad",
	data: Novedades_Storage
});

//Controlador de Consulta de Grid
app.controller('ConsultaNovedadesController', function ($scope, $rootScope, $location, $routeParams, SrvNovedadesP, SrvComboTabla, SrvConceptosNom, SrvEmpleados) {


	//Se definen titulos para la pagina y su ubicación
	$('#lbltituloPagina').text("Captura de Novedades por " + $routeParams.Tipo);
	$('#lblRutaPagina').text("Novedades por " + $routeParams.Tipo);

	$rootScope.Empleados = ($routeParams.Tipo == "Empleados") ? true : false;

	var Datos_Novedades_Tipo = 0;
	var Lista_Conceptos = [];
	var Lista_Empleados = [];

	SrvConceptosNom.Obtener().then(function (response) {
		Lista_Conceptos = response.Datos;
	});

	SrvEmpleados.Obtener().then(function (response) {
		Lista_Empleados = response.Datos;
	});

	$scope.TeclaEnterNovedadesPorEmpleadoCtrl = function () {
		Maestro_Novedades_Obtener();
	}

	$scope.TeclaEnterNovedadesPorConceptoCtrl = function () {
		Maestro_Novedades_Obtener();
	}




	//Si es novedades por empleado, entonces cargamos lista de empleados
	if ($rootScope.Empleados) {
		SrvComboTabla.ObtenerFiltro({
			Titulo: "Empleado",
			Nombre: 'Novedades_Empleados',
			//urlapi: '/api/Terceros/Consultar?valida_permiso=false',
			urlapi2: '/api/Empleados/Consultar?valida_permiso=false',
			urlapi3: '/api/Empleados/ConsultarPorCodigo?codigo_Empleado=',
			Nombre_Function: "TeclaEnterNovedadesPorEmpleado();",
			ValidarVacio: true,
			index: 4,
			LargoCodigo: 4,
			LargoTexto: 8,
			Campo_Seguridad: "IdSeguridad",
		}
		).then(function (Datos) {
			$scope.TxtNovedades_Empleados = Datos;
		});
	}
	//Si es novedades por concepto, entonces cargamos lista de conceptos
	if (!$rootScope.Empleados) {
		SrvComboTabla.ObtenerFiltro({
			Titulo: "Conceptos",
			Nombre: 'Novedades_Conceptos',
			urlapi: '/api/ConceptosNom/Consultar?valida_permiso=false',
			Grupo_Validacion: "ValidarGestionNovedades",
			Nombre_Function: "TeclaEnterNovedadesPorConcepto();",
			ValidarVacio: true,
			index: 100,
			LargoCodigo: 3,
			LargoTexto: 9,
		}
		).then(function (Datos) {
			$scope.TxtNovedades_Conceptos = Datos;
		});
	}

	var Novedades_tipo = [
		{ Codigo: 0, Descripcion: 'Del Periodo', },
		{ Codigo: 1, Descripcion: 'General', },

	];


	$("#RBNovedadesTipo").dxRadioGroup({
		//tabIndex: opcion_permiso + 1019,
		items: Novedades_tipo,
		layout: "horizontal",
		displayExpr: "Descripcion",
		valueExpr: "Codigo",
		value: 0,
		onValueChanged: function (data) {
			Datos_Novedades_Tipo = data.value;
			Maestro_Novedades_Obtener();
		},
	});

	function Maestro_Novedades_Obtener() {
		Novedades_Storage = [];
		AlmacenNovedades = new DevExpress.data.ArrayStore({
			key: "IdSeguridad",
			data: Novedades_Storage
		});

		if ($rootScope.Empleados) {//Consulta por empleado
			SrvNovedadesP.ObtenerPorEmpleado(txt_hgi_Novedades_Empleados, Datos_Novedades_Tipo).then(function (response) {
				$rootScope.consultarNovedades(response);
			});
		}
		if (!$rootScope.Empleados) {//Consulta por concepto
			SrvNovedadesP.ObtenerPorConcepto(txt_hgi_Novedades_Conceptos, Datos_Novedades_Tipo).then(function (response) {
				$rootScope.consultarNovedades(response);
			});
		}
	}
	$scope.CodigoUnidad;
	//Consultar Novedades
	$rootScope.consultarNovedades = function (data) {

		Agregar = data.Ingresar;
		Editar = data.Editar;
		Eliminar = data.Eliminar;

		data = data.Datos;
		Novedades = data;
		$rootScope.cargarNovedades(Novedades);
		$("#gridNovedades").dxDataGrid({
			dataSource: {
				store: AlmacenNovedades,
				reshapeOnPush: true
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
			keyExpr: "IdSeguridad",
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
			columnChooser: {
				enabled: true,
				mode: "select",
				title: "Selector de Columnas"
			},
			onContentReady: function (e) {

			},
			onToolbarPreparing: function (e) {
				var dataGrid = e.component;

				e.toolbarOptions.items.unshift({

					location: "after",
					widget: "dxButton",
					title: "Actualizar",
					options: {
						icon: "refresh", elementAttr: { title: "Actualizar" }, elementAttr: { title: "Actualizar" },
						onClick: function () {
							Maestro_Novedades_Obtener();
						}
					}
				},
				{
					location: "after",
					widget: "dxButton",
					visible: Agregar,
					title: "Agregar",
					options: {
						icon: "add", elementAttr: { title: "Nuevo" },
						onClick: function () {
							NovedadesIrAGestion();
							$rootScope.nuevaNovedad();
						}
					}
				})
			},
			onFocusedRowChanged: function (e) {
				try {
					CodigoUnidadGlobal = e.row.key;
				} catch (e) {
					$("#gridNovedades").dxDataGrid("instance").refresh();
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
				} catch (err) {
				}

			},
			columns: [
			{
				caption: "Gestión",
				width: "auto",
				cellTemplate: function (container, options) {

					//Agregar = options.data.Ingresar;

					Editar = (Editar == true || Editar == "visibility") ? "visibility" : "hidden";
					Eliminar = (Eliminar == true || Eliminar == "visibility") ? "visibility" : "hidden";

					$("<div>")
						.append(
							$("<a style='display: inline-block; text-decoration: none;  margin-right:10px; visibility:" + Editar + " '  title='Editar' class='dx-link dx-link-edit dx-icon-edit' ></a>&nbsp;&nbsp; ").dxButton({
								elementAttr: { title: "Editar" },
								onClick: function () {
									NovedadesIrAGestion();
									var data = $rootScope.convertir_novedades_a_formulario(options.data);

									$rootScope.editarNovedad(data);
								}
							}).removeClass("dx-button dx-button-normal dx-widget")
					)
					.append(
							$("<a style='display: inline-block; text-decoration: none; visibility:" + Eliminar + "' class='dx-link dx-link-delete dx-icon-trash'></a>&nbsp;&nbsp;").dxButton({
								elementAttr: { title: "Eliminar" },
								onClick: function () {
									LoadSwalConfirm('error', 'Eliminar', '¿Desea eliminar el registro ' + options.data.IdSeguridad + '?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.EliminarNovedad, options.data.IdSeguridad);
								}
							}).removeClass("dx-button dx-button-normal dx-widget")
					)
						.append($(""))
						.appendTo(container);
				}
			},
			{
				dataField: "StrConcepto",
				caption: "Concepto",
				dataType: "string",
				visible: ($rootScope.Empleados) ? true : false
			},
			{
				caption: "Descripción",
				dataField: "StrConcepto",
				visible: ($rootScope.Empleados) ? true : false,
				lookup: {
					dataSource: Lista_Conceptos,
					valueExpr: "StrIdConcepto",
					displayExpr: "StrDescripcion"
				},
			},

			{
				dataField: "StrEmpleado",
				caption: "Empleado",
				dataType: "string",
				visible: (!$rootScope.Empleados) ? true : false
			},
			{
				caption: "Nombres",
				dataField: "StrEmpleado",
				visible: (!$rootScope.Empleados) ? true : false,
				lookup: {
					dataSource: Lista_Empleados,
					valueExpr: "StrIdEmpleado",
					displayExpr: "StrNombre"
				},
			},
			{
				dataField: "IntContrato",
				caption: "Contrato",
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
				dataField: "IntHoras",
				caption: "Cantidad",
				inputAttr: {
					style: "width: 100%; text-align:right;",
				},
			},
			{
				dataField: "IntValor",
				caption: "Valor",
				format: {
					type: "fixedPoint",
					precision: ptro_gen_IntDecimalesNom
				},
				inputAttr: {
					style: "width: 100%; text-align:right;",
				},
			},
			{
				dataField: "DatFechaInicial",
				caption: "Fecha Inicial",
				dataType: "date",
				format: "yyyy-MM-dd",
			},
			{
				dataField: "DatFechaFinal",
				caption: "Fecha Final",
				dataType: "date",
				format: "yyyy-MM-dd",
			},
			]
		});
		$("#gridNovedades").dxDataGrid("instance").refresh();

	}

	//Carga los Datos al array
	$rootScope.cargarNovedades = function (data) {
		if (data != "") {
			data.forEach(function (d) {
				Novedades_Storage = d;
				AlmacenNovedades.push([{ type: "insert", data: Novedades_Storage }]);
			});
		}
	}


	if ($rootScope.Empleados) {
		setTimeout(function () {
			$('#txt_filtro_Novedades_Empleados').focus();
		}, 500);
	}

	if (!$rootScope.Empleados) {
		setTimeout(function () {
			$('#txt_filtro_Novedades_Conceptos').focus();
		}, 500);
	}

});


//Controlador de gestión 
app.controller('GestionNovedadesController', function ($scope, $rootScope, $location, SrvComboTabla, SrvNovedadesP, SrvEmpleados) {


	if ($rootScope.Empleados) {
		SrvComboTabla.ObtenerFiltro({
			Titulo: "Concepto",
			Nombre: 'Novedades_Concepto',
			urlapi: '/api/ConceptosNom/Consultar?valida_permiso=false',
			Grupo_Validacion: "ValidarGestionNovedades",
			Nombre_Function: "TeclaEnterNovedadesConcepto();",
			ValidarVacio: true,
			index: 100,
			LargoCodigo: 3,
			LargoTexto: 9,
		}
		).then(function (Datos) {
			$scope.TxtNovedades_Concepto = Datos;
		});
	}

	if (!$rootScope.Empleados) {
		SrvComboTabla.ObtenerFiltro({
			Titulo: "Empleado",
			Nombre: 'Novedades_Empleado',
			//urlapi: '/api/Terceros/Consultar?valida_permiso=false',
			urlapi2: '/api/Empleados/Consultar?valida_permiso=false',
			urlapi3: '/api/Empleados/ConsultarPorCodigo?codigo_Empleado=',
			Nombre_Function: "TeclaEnterNovedadesEmpleado();",
			ValidarVacio: true,
			index: 100,
			LargoCodigo: 4,
			LargoTexto: 8,
			Campo_Seguridad: "IdSeguridad",
		}
		).then(function (Datos) {
			$scope.TxtNovedades_Empleado = Datos;
		});
	}

	var Proceso = "Nuevo";

	var ValidarGestionNovedades = "ValidarGestionNovedades";
	$("#summary_Novedades").dxValidationSummary(
	{
		validationGroup: ValidarGestionNovedades
	});

	$("#txtNovedades_Contrato").dxNumberBox({
		tabIndex: 101,
		inputAttr: {
			style: "width: 100%; text-align:right;",
		},
	}).dxValidator({
		validationGroup: ValidarGestionNovedades,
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

	$("#txtNovedades_Documento").dxNumberBox({
		tabIndex: 102,
		inputAttr: {
			style: "width: 100%; text-align:right;",
		},
	}).dxValidator({
		validationGroup: ValidarGestionNovedades,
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

	$("#txtNovedades_Cantidad").dxNumberBox({
		tabIndex: 103,
		format: {
			type: "fixedPoint",
			precision: ptro_gen_IntDecimalesNom
		},
		inputAttr: {
			style: "width: 100%; text-align:right;",
		},
	}).dxValidator({
		validationGroup: ValidarGestionNovedades,
		validationRules: [{
			type: "required",
			message: "Debe Indicar la Cantidad"
		}]
	});

	$("#txtNovedades_Valor").dxNumberBox({
		tabIndex: 104,
		value:0,
		format: {
			type: "fixedPoint",
			precision: ptro_gen_IntDecimalesNom
		},
		inputAttr: {
			style: "width: 100%; text-align:right;",
		},
	}).dxValidator({
		validationGroup: ValidarGestionNovedades,
		validationRules: [{
			type: "required",
			message: "Debe Indicar el Valor"
		}]
	});

	$("#txtNovedades_FechaInicial").dxDateBox({
		value: new Date().toDateString(),
		dataType: "date",
		displayFormat: "yyyy-MM-dd",
		tabIndex: 105,
	});

	$("#txtNovedades_FechaFinal").dxDateBox({
		value: new Date().toDateString(),
		dataType: "date",
		displayFormat: "yyyy-MM-dd",
		tabIndex: 106,
	});

	$("#txtNovedades_Observaciones").dxTextArea({
		tabIndex: 107,
		value: ""
	}).dxTextArea("instance");

	//Guardar Novedades
	function GuardarNovedad() {
		//Nuevo
		if (Proceso == "Nuevo") {

			Obj = $rootScope.convertir_novedades_a_Servicio();

			SrvNovedadesP.Guardar($("#RBNovedadesTipo").dxRadioGroup("instance").option().value, Obj).then(function (data) {

				Nuevo = $rootScope.convertir_novedades_a_formulario(data.Datos[0]);
				$rootScope.CargarNovedad(Nuevo);
				FocoRegistro(Nuevo.IdSeguridad);
				$("#gridNovedades").dxDataGrid("instance").refresh();
				$("#gridNovedades").dxDataGrid("instance").focus();

				NovedadesIrAConsulta();
				LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
			}, function (response) {
				$('#txtStrIdProducto').focus();
			});
		}
		//Editar
		if (Proceso == "Editar") {

			Obj = $rootScope.convertir_novedades_a_Servicio();

			SrvNovedadesP.Editar(CodigoNovedadGlobal, $("#RBNovedadesTipo").dxRadioGroup("instance").option().value, Obj).then(function (data) {

				var Registro = $rootScope.convertir_novedades_a_formulario(data.Datos[0]);

				AlmacenNovedades.push([{
					type: "update",
					key: Registro.IdSeguridad,
					data: Registro
				}]);

				limpiarNovedad();
				FocoRegistro(Registro.IdSeguridad);
				$("#gridNovedades").dxDataGrid("instance").refresh();
				$("#gridNovedades").dxDataGrid("instance").focus();
				NovedadesIrAConsulta();
				LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
			}, function (response) {
				$('#txtStrIdProducto').focus();
			});
		}

	}


	function FocoRegistro(registro) {
		setTimeout(function () {
			$("#gridNovedades").dxDataGrid({ focusedRowKey: registro });
		}, 500);
	}



	//Nuevo
	$rootScope.nuevaNovedad = function () {
		limpiarNovedad();
		Proceso = "Nuevo";
		if ($rootScope.Empleados) {
			setTimeout(function () {
				$('#txt_filtro_Novedades_Concepto').focus();
			}, 500);
		}

		if (!$rootScope.Empleados) {
			setTimeout(function () {
				$('#txt_filtro_Novedades_Empleado').focus();
			}, 500);
		}
	}

	//Editar
	$rootScope.editarNovedad = function (data) {
		Proceso = "Editar";

		//Se debe validar si es empleado o concepto
		if ($rootScope.Empleados) {
			try {
				Set_Novedades_Concepto(data.StrConcepto);
			} catch (e) {
			}
			setTimeout(function () {
				$('#txt_filtro_Novedades_Concepto').focus();
			}, 500);
		}

		if (!$rootScope.Empleados) {
			try {
				Set_Novedades_Empleado(data.StrEmpleado);
			} catch (e) {
			}
			setTimeout(function () {
				$('#txt_filtro_Novedades_Empleado').focus();
			}, 500);
		}

		$("#txtNovedades_Contrato").dxNumberBox({ value: data.IntContrato });
		$("#txtNovedades_Documento").dxNumberBox({ value: data.IntDocumento });
		$("#txtNovedades_Cantidad").dxNumberBox({ value: data.IntHoras });
		$("#txtNovedades_Valor").dxNumberBox({ value: data.IntValor });
		$("#txtNovedades_FechaInicial").dxDateBox({ value: data.DatFechaInicial });
		$("#txtNovedades_FechaFinal").dxDateBox({ value: data.DatFechaFinal });
		$("#txtNovedades_Observaciones").dxTextArea({ value: data.StrObservaciones });
		CodigoNovedadGlobal = data.IdSeguridad;
	}

	limpiarNovedad = function () {

		$("#txtNovedades_Contrato").dxNumberBox({ value: "" });
		$("#txtNovedades_Documento").dxNumberBox({ value: "" });
		$("#txtNovedades_Cantidad").dxNumberBox({ value: 0 });
		$("#txtNovedades_Valor").dxNumberBox({ value: 0 });
		$("#txtNovedades_FechaInicial").dxDateBox({ value: new Date().toDateString() });
		$("#txtNovedades_FechaFinal").dxDateBox({ value: new Date().toDateString() });
		$("#txtNovedades_Observaciones").dxTextArea({ value: "" });
		try {
			Set_Novedades_Concepto("");
		} catch (e) {
		}
		try {
			Set_Novedades_Empleado("");
		} catch (e) {
		}
		Proceso = "Nuevo";
		$('.validation-summary-errors').remove();
	}


	///Convertir a Formulario
	$rootScope.convertir_novedades_a_formulario = function (data) {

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
	$rootScope.convertir_novedades_a_Servicio = function (data) {

		var Obj = ({
			StrEmpleado: ($rootScope.Empleados) ? txt_hgi_Novedades_Empleados : txt_hgi_Novedades_Empleado,
			StrConcepto: ($rootScope.Empleados) ? txt_hgi_Novedades_Concepto : txt_hgi_Novedades_Conceptos,
			IntContrato: $("#txtNovedades_Contrato").dxNumberBox("instance").option().value,
			IntDocumento: $("#txtNovedades_Documento").dxNumberBox("instance").option().value,
			IntValor: $("#txtNovedades_Valor").dxNumberBox("instance").option().value,
			IntHoras: $("#txtNovedades_Cantidad").dxNumberBox("instance").option().value,
			DatFechaInicial: new Date($("#txtNovedades_FechaInicial").dxDateBox("instance").option().value).toDateString(),
			DatFechaFinal: new Date($("#txtNovedades_FechaFinal").dxDateBox("instance").option().value).toDateString(),
			StrObservaciones: $("#txtNovedades_Observaciones").dxTextArea("instance").option().value
		});

		return Obj;
	}

	//Eliminar Producto
	$rootScope.EliminarNovedad = function (id) {
		SrvNovedadesP.Eliminar($("#RBNovedadesTipo").dxRadioGroup("instance").option().value, id).then(function (data) {
			AlmacenNovedades.push([{
				type: "remove",
				key: id
			}]);

			$("#gridNovedades").dxDataGrid("instance").refresh();
		});
	}

	//Botoón guardar
	$("#BtnGuardarNovedad").dxButton({
		tabIndex: 108,
		icon: 'save',
		text: "Guardar",
		type: "default",
		validationGroup: ValidarGestionNovedades,
		onClick: function (e) {
			var result = e.validationGroup.validate();
			if (result.isValid) {
				GuardarNovedad();
			}
		}
	});

	$("#BtnCancelarNovedad").dxButton({
		tabIndex: 109,
		icon: "close",
		text: "Cerrar",
		type: "normal",
		onClick: function (e) {
			NovedadesIrAConsulta();
		}
	});

	//Inserta el registro nuevo en el almacen
	$rootScope.CargarNovedad = function (data) {
		if (data != "") {
			try {
				AlmacenNovedades.push([{ type: "insert", data: data }]);
			} catch (e) {

			}
		}
	}

	$scope.TeclaEnterNovedadesEmpleadoCtrl = function () {
		if (txt_hgi_Novedades_Empleado != undefined && txt_hgi_Novedades_Empleado != "") {
			SrvEmpleados.ObtenerPorEmpleado(txt_hgi_Novedades_Empleado).then(function (response) {
				$("#txtNovedades_Contrato").dxNumberBox({ value: response.Contrato });
			});
		}
	}

	$scope.TeclaEnterNovedadesConceptoCtrl = function () {		
		if (txt_hgi_Novedades_Empleados != undefined && txt_hgi_Novedades_Empleados != "") {
			SrvEmpleados.ObtenerPorEmpleado(txt_hgi_Novedades_Empleados).then(function (response) {
				$("#txtNovedades_Contrato").dxNumberBox({ value: response.Contrato });
			});
		}
	}

});


function TeclaEnterNovedadesPorEmpleado() {
	angular.element('#ConsultaNovedadesController').scope().TeclaEnterNovedadesPorEmpleadoCtrl();
}

function TeclaEnterNovedadesPorConcepto() {
	angular.element('#ConsultaNovedadesController').scope().TeclaEnterNovedadesPorConceptoCtrl();
}


function TeclaEnterNovedadesEmpleado() {
	angular.element('#GestionNovedadesController').scope().TeclaEnterNovedadesEmpleadoCtrl();
}

function TeclaEnterNovedadesConcepto() {
	angular.element('#GestionNovedadesController').scope().TeclaEnterNovedadesConceptoCtrl();
}

//Gestionar consulta y edición
function NovedadesIrAConsulta() {
	$("#PnlGridNovedades").show();
	$("#PnlGestionNovedades").hide();
}

function NovedadesIrAGestion() {
	$("#PnlGridNovedades").hide();
	$("#PnlGestionNovedades").show();
}