//DevExpress.localization.locale(navigator.language);

var TarifasRetenciones = [];
var Agregar = false;
var Editar = false;
var Eliminar = false;
var CodigoTarifasRetencionGlobal;

TarifasRetenciones_Storage = [];
AlmacenTarifasRetenciones = new DevExpress.data.ArrayStore({
	key: "IntIdRetencion",
	data: TarifasRetenciones_Storage
});

var
Datos_TarifaRetencion_IntIdRetencion,
Datos_TarifaRetencion_StrDescripcion,
Datos_TarifaRetencion_IntBase = 0,
Datos_TarifaRetencion_IntPorcentaje = 0,
Datos_TarifaRetencion_IntPorcentajePn = 0,
Datos_TarifaRetencion_IntBaseIca = 0,
Datos_TarifaRetencion_IntPorcentajeIca = 0,
Proceso = "Nuevo";

app.controller('ConsultaTarifasRetencionesController', function ConsultaTarifasRetencionesController($scope, $rootScope, $location, SrvTarifasRetenciones) {

	Maestro_TarifasRetenciones_Obtener();

	function Maestro_TarifasRetenciones_Obtener() {
		$("#gridTarifasRetenciones").dxDataGrid({});
		TarifasRetenciones_Storage = [];
		AlmacenTarifasRetenciones = new DevExpress.data.ArrayStore({
			key: "IntIdRetencion",
			data: TarifasRetenciones_Storage,
			onPush: function (changes) {
				$("#gridTarifasRetenciones").dxDataGrid("instance").refresh();
			},
		});
		SrvTarifasRetenciones.Obtener().then(function (response) {
			$rootScope.consultarTarifasRetenciones(response);
		});
	}

	$scope.CodigoTarifasRetencion;

	//Consultar TarifasRetenciones
	$rootScope.consultarTarifasRetenciones = function (data) {

		Agregar = data.Ingresar;
		Editar = data.Editar;
		Eliminar = data.Eliminar;

		data = data.Datos;
		TarifasRetenciones = data;
		$rootScope.cargarTarifasRetenciones(TarifasRetenciones);
		$("#gridTarifasRetenciones").dxDataGrid({
			dataSource: {
				store: AlmacenTarifasRetenciones,
				reshapeOnPush: true,
				pushAggregationTimeout: 100,
			},
			"export": {
				enabled: true,
				fileName: "TarifasRetenciones",
				id: "BtnExportar",
				allowExportSelectedData: false, texts: { exportAll: "Exportar a Excel" }
			},
			rowAlternationEnabled: true,
			showRowLines: true,
			showColumnLines: true,
			showBorders: true,
			focusedRowEnabled: true,
			key: ["IntIdRetencion"],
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
			onCellPrepared: function (options) {
				var fieldData = options.value,
					fieldHtml = "";
				try {
					if (options.column.dataField == "IntBase" || options.column.dataField == "IntBaseIca") {
						if (fieldData) {
							var resultado = FormatoHgi.monto(fieldData, ptro_gen_valor_decimales);
							options.cellElement.html(resultado);
						}
					}
				} catch (err) {
				}
			},
			onToolbarPreparing: function (e) {
				var dataGrid = e.component;

				e.toolbarOptions.items.unshift({
					location: "after",
					widget: "dxButton",
					options: {
						icon: "refresh", elementAttr: { title: "Actualizar" },
						onClick: function () {
							Maestro_TarifasRetenciones_Obtener();
						}
					}
				},
				{
					location: "after",
					widget: "dxButton",
					visible: Agregar,
					options: {
						icon: "add", elementAttr: { title: "Nuevo" },
						onClick: function () {
							TarifasRetencionesIrAGestion();
							$rootScope.nuevaTarifasRetencion();
						}
					}
				})
			},
			onFocusedRowChanged: function (e) {
				try {
					CodigoTarifasRetencionGlobal = e.row.key;
				} catch (e) {
					$("#gridTarifasRetenciones").dxDataGrid("instance").refresh();
				}
			},
			columns: [
			{
				caption: "Gestión",
				width: 100,
				showInColumnChooser: false,
				cellTemplate: function (container, options) {

					Editar = (Editar == true || Editar == "visibility") ? "visibility" : "hidden";
					Eliminar = (Eliminar == true || Eliminar == "visibility") ? "visibility" : "hidden";

				    $("<div style='text-align: center;'>")
                        .append(
                                    $("<a style='color:#0f0f0f; scale: 1.2; padding: 0px 10px 0px 0px; display: inline-block; text-decoration: none;  margin-right:10px; visibility:visibility'  title='Ver' class='dx-link dx-link-edit dx-icon-info'></a>&nbsp;&nbsp; ").dxButton({
                                        elementAttr: { title: "Ver" },
                                        onClick: function () {
                                            TarifasRetencionesIrAGestion();
                                            var data = {
                                                IntIdRetencion: options.data.IntIdRetencion,
                                                StrDescripcion: options.data.StrDescripcion,
                                                IntBase: options.data.IntBase,
                                                IntPorcentaje: options.data.IntPorcentaje,
                                                IntPorcentajePn: options.data.IntPorcentajePn,
                                                IntBaseIca: options.data.IntBaseIca,
                                                IntPorcentajeIca: options.data.IntPorcentajeIca,
                                            };
                                            $rootScope.editarTarifasRetencion(data, true);
                                        }
                                    }).removeClass("dx-button dx-button-normal dx-widget")
                            )
						.append(
							$("<a style='display: inline-block; scale: 1.2; padding: 0px 10px 0px 0px; text-decoration: none; margin-right:10px; visibility:" + Editar + " '  title='Editar' class='dx-link dx-link-edit dx-icon-edit' ></a>&nbsp;&nbsp; ").dxButton({
								elementAttr: { title: "Editar" },
								onClick: function () {
									TarifasRetencionesIrAGestion();
									$rootScope.editarTarifasRetencion(options.data);
								}
							}).removeClass("dx-button dx-button-normal dx-widget")
					).append(
							$("<a style='color:red; scale: 1.2; display: inline-block; text-decoration: none;  text-decoration: none; visibility:" + Eliminar + "' class='dx-link dx-link-delete dx-icon-trash'></a>&nbsp;&nbsp;").dxButton({
								elementAttr: { title: "Eliminar" },
								onClick: function () {
									//Eliminar
									LoadSwalConfirm('error', 'Proceso', '¿Desea eliminar el registro ' + options.data.IntIdRetencion + '?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.EliminarTarifasRetencion, options.data.IntIdRetencion);
								}
							}).removeClass("dx-button dx-button-normal dx-widget")
					).append($("")).appendTo(container);
				}
			},
			{
				caption: "Tarifa Retención",
				dataField: "IntIdRetencion",
				dataType: "string"
			},
			{
				caption: "Descripción",
				dataField: "StrDescripcion",
				dataType: "string"
			},
			{
				caption: "Base RteFuente",
				dataField: "IntBase",
				format: {
					type: "fixedPoint",
					precision: ptro_gen_valor_decimales
				},
			},
			{
				caption: "Porcentaje ND",
				dataField: "IntPorcentajePn",
				format: {
					type: "percent",
					precision: ptro_gen_porcentaje_decimales,
				},
			},
			]
		});
	}

	//Eliminar TarifasRetencion
	$rootScope.EliminarTarifasRetencion = function (TarifasRetencion) {
		SrvTarifasRetenciones.Eliminar(TarifasRetencion).then(function (data) {
			AlmacenTarifasRetenciones.push([{
				type: "remove",
				key: TarifasRetencion
			}]);
			DevExpress.ui.notify("Registro eliminado con éxito", 'success', 3000);
		});
	}

	//Boton actualizar
	$("#BtnActualizarTarifasRetencion").dxButton({
		icon: "refresh", elementAttr: { title: "Actualizar" },
		onClick: function (e) {
			Maestro_TarifasRetenciones_Obtener();
		}
	});

	//Carga los Datos al array
	$rootScope.cargarTarifasRetenciones = function (data) {
		if (data != "") {
			data.forEach(function (d) {
				TarifasRetenciones_Storage = d;
				AlmacenTarifasRetenciones.push([{ type: "insert", data: TarifasRetenciones_Storage }]);
			});
		}
	}

});


//Controlador de gestión de la TarifasRetencion
app.controller('GestionTarifasRetencionesController', function GestionTarifasRetencionesController($scope, $rootScope, $location, SrvTarifasRetenciones) {

	var ValidarGestionTarifasRetenciones = "ValidarGestionTarifasRetenciones";
	$("#summary_TarifasRetenciones").dxValidationSummary({ validationGroup: ValidarGestionTarifasRetenciones });

	$("#txtTarifasRetencion_Id").dxTextBox({
		name: "controlCodigo",
		tabIndex: 23101420,
        label: "Código",
		accessKey: "IntIdRetencion",
		onValueChanged: function (data) {
			Datos_TarifaRetencion_IntIdRetencion = data.value;

            // Validar campo vacío
			if (Datos_TarifaRetencion_IntIdRetencion == '' || Datos_TarifaRetencion_IntIdRetencion == null || Datos_TarifaRetencion_IntIdRetencion.length > 6) {
			    $('#txtTarifasRetencion_Id').dxTextBox({}).dxValidator({
			        validationGroup: ValidarGestionTarifasRetenciones,
		            //VERIFICAR LAS VALIDACIONES DEL CAMPO
		            validationRules: [
                    {
                        type: 'required',
                        message: 'Debe Indicar el código.'
                    },
                    {
                        type: 'stringLength',
                        max: 6,
                        min: 1,
                        message: 'El código no puede ser mayor a 6 caracteres.'
                    }
		            ]
		        });
		    }
		},
		//onFocusOut: function (data) {
		//	if (Proceso == "Nuevo") {
		//		MaestroExiste(AlmacenTarifasRetenciones, "IntIdRetencion", "StrDescripcion", data.component._changedValue);
		//	}
		//}
	}).dxValidator({
		validationGroup: ValidarGestionTarifasRetenciones,
		validationRules: [{
			type: "required",
			message: "Debe Indicar el código."
		}, {
			type: "stringLength",
			max: 6,
			min: 1,
			message: "El código no puede ser mayor a 6 caracteres."
		}]
	});

	$("#txtTarifasRetencion_Descripcion").dxTextBox({
		name: "controlDescripcion",
		tabIndex: 23101421,
        label: "Descripción",
		onValueChanged: function (data) {
		    Datos_TarifaRetencion_StrDescripcion = data.value;

		    // Validar campo vacío
		    if (Datos_TarifaRetencion_StrDescripcion == '' || Datos_TarifaRetencion_StrDescripcion == null || Datos_TarifaRetencion_StrDescripcion.length > 50) {
		        $('#txtTarifasRetencion_Descripcion').dxTextBox({}).dxValidator({
		            validationGroup: ValidarGestionTarifasRetenciones,
		            //VERIFICAR LAS VALIDACIONES DEL CAMPO
		            validationRules: [
                    {
                        type: 'required',
                        message: 'Debe indicar la descripción.'
                    },
                    {
                        type: 'stringLength',
                        max: 50,
                        min: 1,
                        message: 'La descripción no puede ser mayor a 50 caracteres.'
                    }
		            ]
		        });
		    }
		}
	}).dxValidator({
		validationGroup: ValidarGestionTarifasRetenciones,
		validationRules: [{
			type: "required",
			message: "Debe indicar la descripción."
		}, {
			type: "stringLength",
			max: 50,
			min: 1,
			message: "La descripción no puede ser mayor a 50 caracteres."
		}]
	});

	$("#txtTarifasRetencion_BaseRteFte").dxNumberBox({
	    tabIndex: 23101422,
        label: "Base",
		format: {
			type: "fixedPoint",
			precision: ptro_gen_valor_decimales
		},
		onValueChanged: function (data) {
			Datos_TarifaRetencion_IntBase = data.value;
		}
	});

	$("#txtTarifasRetencion_PorcentajeND").dxNumberBox({
	    tabIndex: 23101423,
        label: "Porcentaje ND",
		format: "#0.##%",
		value: 0,
		max: 1,
		min: 0,
		format: {
			type: "percent",
			precision: ptro_gen_porcentaje_decimales,
		},
		onValueChanged: function (data) {
			Datos_TarifaRetencion_IntPorcentajePn = data.value;
		}
	});

	$("#txtTarifasRetencion_PorcentajeDecl").dxNumberBox({
	    tabIndex: 23101424,
        label: "Porcentaje Decl",
		format: "#0.##%",
		value: 0,
		max: 1,
		min: 0,
		format: {
			type: "percent",
			precision: ptro_gen_porcentaje_decimales,
		},
		onValueChanged: function (data) {
			Datos_TarifaRetencion_IntPorcentaje = data.value;
		}
	});

	$("#txtTarifasRetencion_BaseRteIca").dxNumberBox({
	    tabIndex: 23101425,
        label: "Base",
		format: {
			type: "fixedPoint",
			precision: ptro_gen_valor_decimales
		},
		onValueChanged: function (data) {
			Datos_TarifaRetencion_IntBaseIca = data.value;
		}
	});

	$("#txtTarifasRetencion_Porcentaje").dxNumberBox({
	    tabIndex: 23101426,
        label: "Porcentaje",
		format: "#0.##%",
		value: 0,
		max: 1,
		min: 0,
		format: {
			type: "percent",
			precision: ptro_gen_porcentaje_decimales,
		},
		onValueChanged: function (data) {
			Datos_TarifaRetencion_IntPorcentajeIca = data.value;
		}
	});

	//Botoón guardar
	$("#BtnGuardarTarifasRetencion").dxButton({
		tabIndex: 23101427,
		icon: 'save',
		text: "Guardar",
		type: "default",
		validationGroup: ValidarGestionTarifasRetenciones,
		onClick: function (e) {

		    // Validar campo vacío
		    if (Datos_TarifaRetencion_IntIdRetencion == '' || Datos_TarifaRetencion_IntIdRetencion == null || Datos_TarifaRetencion_IntIdRetencion.length > 6) {
		        $('#txtTarifasRetencion_Id').dxTextBox({}).dxValidator({
		            validationGroup: ValidarGestionTarifasRetenciones,
		            //VERIFICAR LAS VALIDACIONES DEL CAMPO
		            validationRules: [
                    {
                        type: 'required',
                        message: 'Debe Indicar el código.'
                    },
                    {
                        type: 'stringLength',
                        max: 6,
                        min: 1,
                        message: 'El código no puede ser mayor a 6 caracteres.'
                    }
		            ]
		        });
		    }

		    // Validar campo vacío
		    if (Datos_TarifaRetencion_StrDescripcion == '' || Datos_TarifaRetencion_StrDescripcion == null || Datos_TarifaRetencion_StrDescripcion.length > 50) {
		        $('#txtTarifasRetencion_Descripcion').dxTextBox({}).dxValidator({
		            validationGroup: ValidarGestionTarifasRetenciones,
		            //VERIFICAR LAS VALIDACIONES DEL CAMPO
		            validationRules: [
                    {
                        type: 'required',
                        message: 'Debe indicar la descripción.'
                    },
                    {
                        type: 'stringLength',
                        max: 50,
                        min: 1,
                        message: 'La descripción no puede ser mayor a 50 caracteres.'
                    }
		            ]
		        });
		    }

			var result = e.validationGroup.validate();
			if (result.isValid) {
				GuardarTarifasRetencion();
			}
		}
	});

	//Botoón cancelar
	$("#BtnCancelarTarifasRetencion").dxButton({
		tabIndex: 23101428,
		icon: "close",
		text: "Cerrar",
		type: "normal",
		onClick: function (e) {
		    TarifasRetencionesIrAConsulta();
		}
	});

	//Guardar TarifasRetencion
	function GuardarTarifasRetencion() {
		//Nuevo
		if (Proceso == "Nuevo") {

			var ObjTarifasRetenciones = ({
				IntIdRetencion: Datos_TarifaRetencion_IntIdRetencion,
				StrDescripcion: Datos_TarifaRetencion_StrDescripcion,
				IntBase: Datos_TarifaRetencion_IntBase,
				IntPorcentajePn: Datos_TarifaRetencion_IntPorcentajePn,
				IntPorcentaje: Datos_TarifaRetencion_IntPorcentaje,
				IntBaseIca: Datos_TarifaRetencion_IntBaseIca,
				IntPorcentajeIca: Datos_TarifaRetencion_IntPorcentajeIca,
			});

			var existe_tarifarete = MaestroExiste(AlmacenTarifasRetenciones, "IntIdRetencion", "StrDescripcion", Datos_TarifaRetencion_IntIdRetencion);

			if (!existe_tarifarete) {
			    SrvTarifasRetenciones.Guardar(ObjTarifasRetenciones).then(function (data) {
			        data = data.Datos;
			        var NuevaTarifasRetencion = [{
			            IntIdRetencion: data.IntIdRetencion,
			            StrDescripcion: data.StrDescripcion,
			            IntBase: data.IntBase,
			            IntPorcentajePn: data.IntPorcentajePn,
			            IntPorcentaje: data.IntPorcentaje,
			            IntBaseIca: data.IntBaseIca,
			            IntPorcentajeIca: data.IntPorcentajeIca,
			        }];

			        CodigoTarifasRetencionGlobal = data.IntIdRetencion;
			        $rootScope.cargarTarifasRetenciones(NuevaTarifasRetencion);
			        FocoRegistro(data.IntIdRetencion);
			        //LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
                    DevExpress.ui.notify("Registro almacenado con éxito", 'success', 3000);


			        TarifasRetencionesIrAConsulta();
			    }, function (response) {
			        $('#txtIntIdRetencion').focus();
			    });
			}
		}
		//Editar
		if (Proceso == "Editar") {

			var ObjTarifasRetenciones = ({
				IntIdRetencion: Datos_TarifaRetencion_IntIdRetencion,
				StrDescripcion: Datos_TarifaRetencion_StrDescripcion,
				IntBase: Datos_TarifaRetencion_IntBase,
				IntPorcentajePn: Datos_TarifaRetencion_IntPorcentajePn,
				IntPorcentaje: Datos_TarifaRetencion_IntPorcentaje,
				IntBaseIca: Datos_TarifaRetencion_IntBaseIca,
				IntPorcentajeIca: Datos_TarifaRetencion_IntPorcentajeIca,
			});

			SrvTarifasRetenciones.Editar(ObjTarifasRetenciones, CodigoTarifasRetencionGlobal).then(function (data) {
				data = data.Datos;
				var TarifasRetencionActualizada = {
					IntIdRetencion: data.IntIdRetencion,
					StrDescripcion: data.StrDescripcion,
					IntBase: data.IntBase,
					IntPorcentajePn: data.IntPorcentajePn,
					IntPorcentaje: data.IntPorcentaje,
					IntBaseIca: data.IntBaseIca,
					IntPorcentajeIca: data.IntPorcentajeIca,
				};

				//Validamos si cambio la clave primaria del Maestro
				if (data.IntIdRetencion != CodigoTarifasRetencionGlobal) {

					//Eliminamos la TarifasRetencion
					AlmacenTarifasRetenciones.push([{
						type: "remove",
						key: CodigoTarifasRetencionGlobal
					}]);
					//Se carga nuevamente la TarifasRetencion					
					$rootScope.cargarTarifasRetenciones([TarifasRetencionActualizada]);
				} else {
					//Si solo cambio datos de la TarifasRetencion, entonces solo hacemos update
					AlmacenTarifasRetenciones.push([{
						type: "update",
						key: CodigoTarifasRetencionGlobal,
						data: TarifasRetencionActualizada
					}]);
				}
				CodigoTarifasRetencionGlobal = data.IntIdRetencion;
				limpiarTarifasRetencion();
				FocoRegistro(data.IntIdRetencion);

				//LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
                DevExpress.ui.notify("Registro actualizado con éxito", 'success', 3000);

				TarifasRetencionesIrAConsulta();
			}, function (response) {
				$('#txtIntIdRetencion').focus();
			});
		}

	}

	function FocoRegistro(registro) {
		setTimeout(function () {
			$("#gridTarifasRetenciones").dxDataGrid({ focusedRowKey: registro });
		}, 500);
	}

	//Nuevo
	$rootScope.nuevaTarifasRetencion = function () {
		limpiarTarifasRetencion();
		Proceso = "Nuevo";
		$('input[accesskey="IntIdRetencion"]').attr('id', 'txtIntIdRetencion');
		setTimeout(function () {
			$('#txtIntIdRetencion').focus();
		}, 500);
	}

	//Editar
	$rootScope.editarTarifasRetencion = function (data, solo_ver) {

	    //Se agrega este proceso para validar si el usuario le dio ver o editar
	    if (solo_ver == undefined) {
	        solo_ver = false;
	    }

		CodigoTarifasRetencionGlobal = data.IntIdRetencion;

		Set_TarifasRetenciones_IntIdRetencion(data.IntIdRetencion, solo_ver);
		Set_TarifasRetenciones_StrDescripcion(data.StrDescripcion, solo_ver);
		$("#txtTarifasRetencion_BaseRteFte").dxNumberBox({ value: data.IntBase, disabled: solo_ver });
		$("#txtTarifasRetencion_PorcentajeND").dxNumberBox({ value: data.IntPorcentajePn, disabled: solo_ver });
		$("#txtTarifasRetencion_PorcentajeDecl").dxNumberBox({ value: data.IntPorcentaje, disabled: solo_ver });
		$("#txtTarifasRetencion_BaseRteIca").dxNumberBox({ value: data.IntBaseIca, disabled: solo_ver });
		$("#txtTarifasRetencion_Porcentaje").dxNumberBox({ value: data.IntPorcentajeIcam, disabled: solo_ver });

		Proceso = "Editar";
		$("#txtTarifasRetencion_Id").dxTextBox({ disabled: true });
		$("#BtnGuardarTarifasRetencion").dxButton({
		    visible: !solo_ver//Se agrega este proceso para validar si el usuario le dio ver o editar
		});
		setTimeout(function () {
			//Enviamos el foco a la descripción del registro
		    $('input[name="controlDescripcion"]').focus();
		}, 500);

	}

	//Limpiar formulario
	limpiarTarifasRetencion = function () {

	    Set_TarifasRetenciones_IntIdRetencion('', false);
	    Set_TarifasRetenciones_StrDescripcion('', false);
		$("#txtTarifasRetencion_BaseRteFte").dxNumberBox({ value: 0, disabled: false });
		$("#txtTarifasRetencion_PorcentajeND").dxNumberBox({ value: 0, disabled: false });
		$("#txtTarifasRetencion_PorcentajeDecl").dxNumberBox({ value: 0, disabled: false });
		$("#txtTarifasRetencion_BaseRteIca").dxNumberBox({ value: 0, disabled: false });
		$("#txtTarifasRetencion_Porcentaje").dxNumberBox({ value: 0, disabled: false });

		setTimeout(function () {
			//Enviamos el foco a la descripción del registro
			$('input[name="controlCodigo"]').focus();
		}, 500);

		Proceso = "Nuevo";
		$('.validation-summary-errors').remove();
		$("#BtnGuardarTarifasRetencion").dxButton({
		    visible: true//Se agrega este proceso para validar si el usuario le dio ver o editar
		});
	}

	document.addEventListener('keyup', function (evt) {
		//Validamos tecla F2 para actualizar
		if (evt.key == 'F2' && Editar == "visibility") {
			//Validamos si la clave primaria del maestro esta llena
			if (CodigoTarifasRetencionGlobal != undefined && CodigoTarifasRetencionGlobal != "") {
				AlmacenTarifasRetenciones.byKey(CodigoTarifasRetencionGlobal)
					.done(function (data) {
						TarifasRetencionesIrAGestion();
						$rootScope.editarTarifasRetencion(data);
					}).fail(function (error) {
						console.log(error);
					});
			}
		}
	});

});

// Funciones para asignar valores a los campos
function Set_TarifasRetenciones_IntIdRetencion(IntIdRetencion_TarifasRetenciones, deshabilitado) {
    $('#txtTarifasRetencion_Id').dxTextBox({ value: IntIdRetencion_TarifasRetenciones, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_TarifasRetenciones_StrDescripcion(StrDescripcion_TarifasRetenciones, deshabilitado) {
    $('#txtTarifasRetencion_Descripcion').dxTextBox({ value: StrDescripcion_TarifasRetenciones, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

//Gestionar consulta y edición
function TarifasRetencionesIrAConsulta() {
	$("#PnlGridTarifasRetenciones").show();
	$("#PnlGestionTarifasRetenciones").hide();
}

function TarifasRetencionesIrAGestion() {
	$("#PnlGridTarifasRetenciones").hide();
	$("#PnlGestionTarifasRetenciones").show();
}