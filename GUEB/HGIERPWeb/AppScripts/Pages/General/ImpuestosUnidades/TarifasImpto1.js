
//DevExpress.localization.locale(navigator.language);

var TarifasImpto1 = [];
var Agregar = false;
var Editar = false;
var Eliminar = false;
var CodigoTarifaImpto1Global;

TarifasImpto1_Storage = [];
AlmacenTarifasImpto1 = new DevExpress.data.ArrayStore({
	key: "IntIdCodigo",
	data: TarifasImpto1_Storage
});

app.controller('ConsultaTarifasImpto1Controller', function ConsultaTarifasImpto1Controller($scope, $rootScope, $location, SrvTarifasImpto1) {

	Maestro_TarifasImpto1_Obtener();

	function Maestro_TarifasImpto1_Obtener() {
		$("#gridTarifasImpto1").dxDataGrid({});
		TarifasImpto1_Storage = [];
		AlmacenTarifasImpto1 = new DevExpress.data.ArrayStore({
			key: "IntIdCodigo",
			data: TarifasImpto1_Storage,
			onPush: function (changes) {
				$("#gridTarifasImpto1").dxDataGrid("instance").refresh();
			},
		});
		SrvTarifasImpto1.Obtener().then(function (response) {
			$rootScope.consultarTarifasImpto1(response);
		});
	}
	$scope.CodigoTarifaImpto1;
	//Consultar
	$rootScope.consultarTarifasImpto1 = function (data) {
		Agregar = data.Ingresar;
		Editar = data.Editar;
		Eliminar = data.Eliminar;

		data = data.Datos;
		TarifasImpto1 = data;
		$rootScope.cargarTarifasImpto1(TarifasImpto1);
		$("#gridTarifasImpto1").dxDataGrid({
			dataSource: {
				store: AlmacenTarifasImpto1,
				reshapeOnPush: true,
				pushAggregationTimeout: 100,
			},
			"export": {
				enabled: true,
				fileName: "TarifasImpto1",
				id: "BtnExportar",
				allowExportSelectedData: false, texts: { exportAll: "Exportar a Excel" }
			},
			rowAlternationEnabled: true,
			showRowLines: true,
			showColumnLines: true,
			showBorders: true,
			focusedRowEnabled: true,
			key: ["IntIdCodigo"],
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

				e.toolbarOptions.items.unshift({
					location: "after",
					widget: "dxButton",
					options: {
						icon: "refresh", elementAttr: { title: "Actualizar" },
						onClick: function () {
							Maestro_TarifasImpto1_Obtener();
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
							TarifasImpto1IrAGestion();
							$rootScope.nuevaTarifaImpto1();
						}
					}
				})
			},
			onFocusedRowChanged: function (e) {
				try {
					CodigoTarifaImpto1Global = e.row.key;
				} catch (e) {
					$("#gridTarifasImpto1").dxDataGrid("instance").refresh();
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
                                            TarifasImpto1IrAGestion();
                                            var data = {
                                                IntIdCodigo: options.data.IntIdCodigo,
                                                StrDescripcion: options.data.StrDescripcion,
                                                intValor: options.data.intValor,
                                            };
                                            $rootScope.editarTarifaImpto1(data, true);
                                        }
                                    }).removeClass("dx-button dx-button-normal dx-widget")
                            )
						.append(
							$("<a style='display: inline-block; scale: 1.2; padding: 0px 10px 0px 0px; text-decoration: none;  margin-right:10px; visibility:" + Editar + " '  title='Editar' class='dx-link dx-link-edit dx-icon-edit' ></a>&nbsp;&nbsp; ").dxButton({
								elementAttr: { title: "Editar" },
								onClick: function () {
								    TarifasImpto1IrAGestion();
								    var data = {
								        IntIdCodigo: options.data.IntIdCodigo,
								        StrDescripcion: options.data.StrDescripcion,
								        intValor: options.data.intValor,
								    };
								    $rootScope.editarTarifaImpto1(data);
								}
							}).removeClass("dx-button dx-button-normal dx-widget")
					)
					.append(
							$("<a style='color:red; scale: 1.2; display: inline-block; text-decoration: none; visibility:" + Eliminar + "' class='dx-link dx-link-delete dx-icon-trash'></a>&nbsp;&nbsp;").dxButton({
								elementAttr: { title: "Eliminar" },
								onClick: function () {
									//Eliminar
									LoadSwalConfirm('error', 'Proceso', '¿Desea eliminar el registro ' + options.data.IntIdCodigo + '?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.EliminarTarifaImpto1, options.data.IntIdCodigo);
								}
							}).removeClass("dx-button dx-button-normal dx-widget")
					).append($("")).appendTo(container);
				}
			},
			{
				caption: "Código",
				dataField: "IntIdCodigo",
				dataType: "string"
			}, {
				caption: "Descripción",
				dataField: "StrDescripcion",
				dataType: "string"
			}, {
				caption: "Porcentaje",
				dataField: "intValor",
				format: {
					type: "percent",
					precision: ptro_gen_porcentaje_decimales,
				},
			}]
		});
	}

	//Eliminar
	$rootScope.EliminarTarifaImpto1 = function (objeto) {
		SrvTarifasImpto1.Eliminar(objeto).then(function (data) {
			AlmacenTarifasImpto1.push([{
				type: "remove",
				key: objeto
			}]);
			DevExpress.ui.notify("Registro eliminado con éxito", 'success', 3000);
		});
	}

	//Carga los Datos al array
	$rootScope.cargarTarifasImpto1 = function (data) {
		if (data != "") {
			data.forEach(function (d) {
				TarifasImpto1_Storage = d;
				AlmacenTarifasImpto1.push([{ type: "insert", data: TarifasImpto1_Storage }]);
			});
		}
	}

});


//Controlador de gestión
app.controller('GestionTarifasImpto1Controller', function GestionTarifasImpto1Controller($scope, $rootScope, $location, SrvTarifasImpto1) {


	var Datos_TarifaImpuesto_IntIdCodigo,
		Datos_TarifaImpuesto_StrDescripcion,
		Datos_TarifaImpuesto_intValor = 0,
		Proceso = "Nuevo";

	var ValidarGestionTarifasImpto1 = "ValidarGestionTarifasImpto1";
	$("#summary_TarifasImpto1").dxValidationSummary({ validationGroup: ValidarGestionTarifasImpto1 });

	$("#txtTarifaImpto1_Id").dxTextBox({
	    tabIndex: 231014910,
        label: "Código",
		accessKey: "IntIdCodigo",
		onValueChanged: function (data) {
		    Datos_TarifaImpuesto_IntIdCodigo = data.value;

		    // Validar campo vacío
		    if (Datos_TarifaImpuesto_IntIdCodigo == '' || Datos_TarifaImpuesto_IntIdCodigo == null || Datos_TarifaImpuesto_IntIdCodigo.length > 50) {
		        $('#txtTarifaImpto1_Id').dxTextBox({}).dxValidator({
		            validationGroup: ValidarGestionTarifasImpto1,
		            //VERIFICAR LAS VALIDACIONES DEL CAMPO
		            validationRules: [
                    {
                        type: 'required',
                        message: 'Debe indicar el código.'
                    },
                    {
                        type: 'stringLength',
                        max: 50,
                        min: 1,
                        message: 'El código no puede ser mayor a 50 caracteres.'
                    }
		            ]
		        });
		    }
		},
		//onFocusOut: function (data) {
		//	if (Proceso == "Nuevo") {
		//		MaestroExiste(AlmacenTarifasImpto1, "IntIdCodigo", "StrDescripcion", data.component._changedValue);
		//	}
		//}
	}).dxValidator({
		validationGroup: ValidarGestionTarifasImpto1,
		validationRules: [{
			type: "required",
			message: "Debe indicar el código."
		}, {
			type: "stringLength",
			max: 6,
			min: 1,
			message: "El código no puede ser mayor a 6 caracteres."
		}]
	});

	$("#txtTarifaImpto1_Descripcion").dxTextBox({
		tabIndex: 231014911,
		label: "Descripción",
		name: "Descripcion",
		onValueChanged: function (data) {
		    Datos_TarifaImpuesto_StrDescripcion = data.value;

		    // Validar campo vacío
		    if (Datos_TarifaImpuesto_StrDescripcion == '' || Datos_TarifaImpuesto_StrDescripcion == null || Datos_TarifaImpuesto_StrDescripcion.length > 50) {
		        $('#txtTarifaImpto1_Descripcion').dxTextBox({}).dxValidator({
		            validationGroup: ValidarGestionTarifasImpto1,
		            //VERIFICAR LAS VALIDACIONES DEL CAMPO
		            validationRules: [
                    {
                        type: 'required',
                        message: 'Debe indicar la descripción.'
                    },
                    {
                        type: 'stringLength',
                        max: 50,
                        min: 0,
                        message: 'La descripción no puede ser mayor a 50 caracteres.'
                    }
		            ]
		        });
		    }
		}
	}).dxValidator({
		validationGroup: ValidarGestionTarifasImpto1,
		validationRules: [{
			type: "required",
			message: "Debe indicar la descripción."
		}, {
			type: "stringLength",
			max: 50,
			min: 0,
			message: "La descripción no puede ser mayor a 50 caracteres."
		}]
	});

	$("#txtTarifaImpto1_Porcentaje").dxNumberBox({
	    tabIndex: 231014912,
        label: "Porcentaje",
		value: 0,
		max: 100,
		min: 0,
		format: {
			type: "percent",
			precision: ptro_gen_porcentaje_decimales,
		},
		onValueChanged: function (data) {
		    Datos_TarifaImpuesto_intValor = data.value;

		    // Validar campo vacío
		    if (Datos_TarifaImpuesto_intValor == '' || Datos_TarifaImpuesto_intValor == null || Datos_TarifaImpuesto_intValor.length > 17.5) {
		        $('#txtTarifaImpto1_Porcentaje').dxNumberBox({}).dxValidator({
		            validationGroup: ValidarGestionTarifasImpto1,
		            //VERIFICAR LAS VALIDACIONES DEL CAMPO
		            validationRules: [{
                        type: 'stringLength',
                        max: 17.5,
                        min: 0,
                        message: 'El porcentaje no puede ser mayor a 17.5 caracteres.'
                    }
		            ]
		        });
		    }
		}
	}).dxValidator({
	    validationGroup: ValidarGestionTarifasImpto1,
	    validationRules: [{
	        type: "stringLength",
	        max: 17.5,
	        min: 0,
	        message: "El porcentaje no puede ser mayor a 17.5 caracteres."
	    }]
	});

	//Botoón guardar
	$("#BtnGuardarTarifaImpto1").dxButton({
		tabIndex: 231014913,
		icon: 'save',
		text: "Guardar",
		type: "default",
		validationGroup: ValidarGestionTarifasImpto1,
		onClick: function (e) {

		    // Validar campo vacío
		    if (Datos_TarifaImpuesto_IntIdCodigo == '' || Datos_TarifaImpuesto_IntIdCodigo == null || Datos_TarifaImpuesto_IntIdCodigo.length > 50) {
		        $('#txtTarifaImpto1_Id').dxTextBox({}).dxValidator({
		            validationGroup: ValidarGestionTarifasImpto1,
		            //VERIFICAR LAS VALIDACIONES DEL CAMPO
		            validationRules: [
                    {
                        type: 'required',
                        message: 'Debe indicar el código.'
                    },
                    {
                        type: 'stringLength',
                        max: 6,
                        min: 1,
                        message: 'El código no puede ser mayor a 50 caracteres.'
                    }
		            ]
		        });
		    }

		    // Validar campo vacío
		    if (Datos_TarifaImpuesto_StrDescripcion == '' || Datos_TarifaImpuesto_StrDescripcion == null || Datos_TarifaImpuesto_StrDescripcion.length > 50) {
		        $('#txtTarifaImpto1_Descripcion').dxTextBox({}).dxValidator({
		            validationGroup: ValidarGestionTarifasImpto1,
		            //VERIFICAR LAS VALIDACIONES DEL CAMPO
		            validationRules: [
                    {
                        type: 'required',
                        message: 'Debe indicar la descripción.'
                    },
                    {
                        type: 'stringLength',
                        max: 50,
                        min: 0,
                        message: 'La descripción no puede ser mayor a 50 caracteres.'
                    }
		            ]
		        });
		    }

			var result = e.validationGroup.validate();
			if (result.isValid) {
				GuardarTarifaImpto1();
			}
		}

	});

	//Guardar TarifaImpto1
	function GuardarTarifaImpto1() {
		//Nuevo
		if (Proceso == "Nuevo") {

			var ObjTarifasImpto1 = ({
				IntIdCodigo: Datos_TarifaImpuesto_IntIdCodigo,
				StrDescripcion: Datos_TarifaImpuesto_StrDescripcion,
				intValor: Datos_TarifaImpuesto_intValor
			});

            var existe_tarifaimp = MaestroExiste(AlmacenTarifasImpto1, "IntIdCodigo", "StrDescripcion", Datos_TarifaImpuesto_IntIdCodigo);

            if (!existe_tarifaimp) {
                SrvTarifasImpto1.Guardar(ObjTarifasImpto1).then(function (data) {
                    data = data.Datos;
                    var NuevaTarifaImpto1 = [{
                        IntIdCodigo: data.IntIdCodigo,
                        StrDescripcion: data.StrDescripcion,
                        intValor: data.intValor,
                    }];
                    CodigoTarifaImpto1Global = data.IntIdCodigo;
                    $rootScope.cargarTarifasImpto1(NuevaTarifaImpto1);
                    FocoRegistro(data.IntIdCodigo);

                    //LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
                    DevExpress.ui.notify("Registro almacenado con éxito", 'success', 3000);

                    TarifasImpto1IrAConsulta();
                }, function (response) {
                    $('#txtIntIdCodigo').focus();
                });
            }
		}
		//Editar
		if (Proceso == "Editar") {

			var ObjTarifasImpto1 = ({
				IntIdCodigo: Datos_TarifaImpuesto_IntIdCodigo,
				StrDescripcion: Datos_TarifaImpuesto_StrDescripcion,
				intValor: Datos_TarifaImpuesto_intValor
			});

			SrvTarifasImpto1.Editar(ObjTarifasImpto1, CodigoTarifaImpto1Global).then(function (data) {
				data = data.Datos;
				var TarifaImpto1Actualizada = {
					IntIdCodigo: data.IntIdCodigo,
					StrDescripcion: data.StrDescripcion,
					intValor: data.intValor,
				};

				//Validamos si cambio la clave primaria del Maestro
				if (data.IntIdCodigo != CodigoTarifaImpto1Global) {

					//Eliminamos la TarifaImpto1
					AlmacenTarifasImpto1.push([{
						type: "remove",
						key: CodigoTarifaImpto1Global
					}]);
					//Se carga nuevamente la TarifaImpto1					
					$rootScope.cargarTarifasImpto1([TarifaImpto1Actualizada]);
				} else {
					//Si solo cambio datos del maestro, entonces solo hacemos update
					AlmacenTarifasImpto1.push([{
						type: "update",
						key: CodigoTarifaImpto1Global,
						data: TarifaImpto1Actualizada
					}]);
				}
				CodigoTarifaImpto1Global = data.IntIdCodigo;
				limpiarTarifaImpto1();
				FocoRegistro(data.IntIdCodigo);

			    //LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
				DevExpress.ui.notify("Registro actualizado con éxito", 'success', 3000);

				TarifasImpto1IrAConsulta();
			}, function (response) {
				$('#txtIntIdCodigo').focus();
			});
		}
	}

	function FocoRegistro(registro) {
		setTimeout(function () {
			$("#gridTarifasImpto1").dxDataGrid({ focusedRowKey: registro });
		}, 500);
	}

	//Nuevo
	$rootScope.nuevaTarifaImpto1 = function () {
	    limpiarTarifaImpto1();
		Proceso = "Nuevo";
		$('input[accesskey="IntIdCodigo"]').attr('id', 'txtIntIdCodigo');
		setTimeout(function () {
			$('#txtIntIdCodigo').focus();
		}, 500);
	}

	//Editar
	$rootScope.editarTarifaImpto1 = function (data, solo_ver) {

	    //Se agrega este proceso para validar si el usuario le dio ver o editar
	    if (solo_ver == undefined) {
	        solo_ver = false;
	    }

		CodigoTarifaImpto1Global = data.IntIdCodigo;
		Set_TarifasImpto1_IntIdCodigo(data.IntIdCodigo, solo_ver);
		Set_TarifasImpto1_StrDescripcion(data.StrDescripcion, solo_ver);
		$("#txtTarifaImpto1_Porcentaje").dxNumberBox({ value: data.intValor, disabled: solo_ver });
		Proceso = "Editar";
        $("#txtTarifaImpto1_Id").dxTextBox({ disabled: true });
        $("#BtnGuardarTarifaImpto1").dxButton({
		    visible: !solo_ver//Se agrega este proceso para validar si el usuario le dio ver o editar
		});
        setTimeout(function () {
            //Enviamos el foco a la descripción del registro
            $('input[name="Descripcion"]').focus();
        }, 500);
	}

	limpiarTarifaImpto1 = function () {
	    Set_TarifasImpto1_IntIdCodigo('', false);
	    Set_TarifasImpto1_StrDescripcion('', false);
	    $("#txtTarifaImpto1_Porcentaje").dxNumberBox({ value: 0, disabled: false });
		Proceso = "Nuevo";
		$('.validation-summary-errors').remove();
		$("#BtnGuardarTarifaImpto1").dxButton({
		    visible: true//Se agrega este proceso para validar si el usuario le dio ver o editar
		});
	}

	$("#BtnCancelarTarifaImpto1").dxButton({
		tabIndex: 4,
		icon: "close",
		text: "Cerrar",
		type: "normal",
		onClick: function (e) {
		    TarifasImpto1IrAConsulta();
		}
	});

	document.addEventListener('keyup', function (evt) {
		//Validamos tecla F2 para actualizar
		if (evt.key == 'F2' && Editar == "visibility") {
			//Validamos si la clave primaria del maestro esta llena
			if (CodigoTarifaImpto1Global != undefined && CodigoTarifaImpto1Global != "") {
				AlmacenTarifasImpto1.byKey(CodigoTarifaImpto1Global)
					.done(function (data) {
						TarifasImpto1IrAGestion();
						$rootScope.editarTarifaImpto1(CodigoTarifaImpto1Global, data.StrDescripcion, data.intValor);
					})
					.fail(function (error) {
						console.log(error);
					});
			}
		}
	});

});

// Funciones para asignar valores a los campos
function Set_TarifasImpto1_IntIdCodigo(IntIdCodigo_TarifasImpto1, deshabilitado) {
    $('#txtTarifaImpto1_Id').dxTextBox({ value: IntIdCodigo_TarifasImpto1, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_TarifasImpto1_StrDescripcion(StrDescripcion_TarifasImpto1, deshabilitado) {
    $('#txtTarifaImpto1_Descripcion').dxTextBox({ value: StrDescripcion_TarifasImpto1, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

//Gestionar consulta y edición
function TarifasImpto1IrAConsulta() {
	$("#PnlGridTarifasImpto1").show();
	$("#PnlGestionTarifasImpto1").hide();
}

function TarifasImpto1IrAGestion() {
	$("#PnlGridTarifasImpto1").hide();
	$("#PnlGestionTarifasImpto1").show();
}