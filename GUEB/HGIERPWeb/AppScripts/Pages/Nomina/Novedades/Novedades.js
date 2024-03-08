var Novedades = [];
var Agregar = false;
var Editar = false;
var Eliminar = false;
var estadoPeriodo = 1; // 1 = Cerrado / 0 = Abierto

Novedades_Storage = [];
AlmacenNovedades = new DevExpress.data.ArrayStore({
	key: "IdSeguridad",
	data: Novedades_Storage
});

//Controlador de Consulta de Grid
app.controller('ConsultaNovedadesController', function ($scope, $rootScope, $location, $routeParams, SrvNovedadesP, SrvListaGenerica, SrvComboTabla, SrvConceptosNom, SrvEmpleados, SrvCalendario) {
    
    // Obtener datos del usuario
    var datos_usuario = JSON.parse(sessionStorage.getItem("DatosUsuario"));

    // Consultar periodo
	SrvCalendario.ConsultarEstado(datos_usuario[0].IntAnoAd, datos_usuario[0].IntPeriodoAd, datos_usuario[0].IntEmpresaAd).then(function (data) {
	    // Obtener estado periodo
	    estadoPeriodo = data.Datos.IntCerrado;
	});

	var Datos_Novedades_Tipo = 0;
	var Lista_Conceptos = [];

	SrvConceptosNom.Obtener().then(function (response) {
		Lista_Conceptos = response.Datos;
	});

	$scope.TeclaEnterNovedadesPorEmpleadoCtrl = function () {
		Maestro_Novedades_Obtener();
	}

	SrvListaGenerica.ObtenerFiltro({
		Titulo: "Empleado",
		Nombre: 'Novedades_Empleados',
		urlapi: '/api/Empleados/ConsultarNew?valida_permiso=false',
		Nombre_Function: "TeclaEnterNovedadesPorEmpleado();",
		ValidarVacio: true,
		index: 4,
		LargoCodigo: 4,
		LargoTexto: 8,
		Campo_Seguridad: "IdSeguridad",
		Campo_Codigo: "StrIdEmpleado",
		Campo_Descripcion: "StrNombre",
	}).then(function (Datos) {
		$scope.TxtNovedades_Empleados = Datos;
	});

	var Novedades_tipo = [{ Codigo: 0, Descripcion: 'Del Periodo', }, { Codigo: 1, Descripcion: 'General', }, ];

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
		$("#gridNovedades").dxDataGrid({});
		AlmacenNovedades = new DevExpress.data.ArrayStore({
			key: "IdSeguridad",
			data: Novedades_Storage,
			onPush: function (changes) {
				$("#gridNovedades").dxDataGrid("instance").refresh();
			},
		});

		SrvNovedadesP.ObtenerPorEmpleado(txt_hgi_Novedades_Empleados, Datos_Novedades_Tipo).then(function (response) {
			$rootScope.consultarNovedades(response);
		});
	}

	$scope.CodigoNovedadE;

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
							    Maestro_Novedades_Obtener();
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
							    NovedadesIrAGestion();
							    $rootScope.nuevaNovedad();
						    }
					    }
                    }
                )
			},
			onFocusedRowChanged: function (e) {
				try {
					CodigoNovedadEGlobal = e.row.key;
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
				} catch (err) { }
			},
			columns: [
			{
				caption: "Gestión",
				width: "auto",
				visible: (estadoPeriodo == 1) ? false : true,
				cellTemplate: function (container, options) {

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
				caption: "Concepto",
				dataField: "StrConcepto",
				lookup: {
					dataSource: Lista_Conceptos,
					valueExpr: "StrIdConcepto",
					displayExpr: "StrDescripcion"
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
				caption: "Documento",
				dataField: "IntDocumento",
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
			}]
		});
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

	setTimeout(function () {
		$('#txt_filtro_Novedades_Empleados').focus();
	}, 500);

});

//Controlador de gestión 
app.controller('GestionNovedadesController', function ($scope, $rootScope, $location, SrvListaGenerica, SrvComboTabla, SrvNovedadesP, SrvEmpleados) {

	SrvListaGenerica.ObtenerFiltro({
		Titulo: "Concepto",
		Nombre: 'Novedades_Concepto',
		urlapi: '/api/ConceptosNom/ConsultarNew?valida_permiso=false',
		Grupo_Validacion: "ValidarGestionNovedades",
		Nombre_Function: "TeclaEnterNovedadesConcepto();",
		ValidarVacio: true,
		index: 100,
		LargoCodigo: 3,
		LargoTexto: 9,
		Campo_Codigo: "StrIdConcepto",
		Campo_Descripcion: "StrDescripcion",
	}).then(function (Datos) {
		$scope.TxtNovedades_Concepto = Datos;
	});

	var Proceso = "Nuevo";

	var ValidarGestionNovedades = "ValidarGestionNovedades";
	$("#summary_Novedades").dxValidationSummary({ validationGroup: ValidarGestionNovedades });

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
		value: 0,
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

				NovedadesIrAConsulta();
				LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
			}, function (response) {
				//$('#txtStrIdProducto').focus();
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
		setTimeout(function () {
			$('#txt_filtro_Novedades_Concepto').focus();
		}, 500);
	}

	//Editar
	$rootScope.editarNovedad = function (data) {
		Proceso = "Editar";

		try {
			Set_Novedades_Concepto(data.StrConcepto);
		} catch (e) {
		}
		setTimeout(function () {
			$('#txt_filtro_Novedades_Concepto').focus();
		}, 500);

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
		Proceso = "Nuevo";
		$('.validation-summary-errors').remove();
	}

	///Convertir a Formulario
	$rootScope.convertir_novedades_a_formulario = function (data) {

		var datos = {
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
			StrEmpleado: txt_hgi_Novedades_Empleados,
			StrConcepto: txt_hgi_Novedades_Concepto,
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
			} catch (e) { }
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