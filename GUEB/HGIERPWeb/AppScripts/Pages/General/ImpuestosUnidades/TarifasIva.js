
//DevExpress.localization.locale(navigator.language);

var TarifasIva = [];
var Agregar = false;
var Editar = false;
var Eliminar = false;
var CodigoTarifaIvaGlobal;

TarifasIva_Storage = [];
AlmacenTarifasIva = new DevExpress.data.ArrayStore({
	key: "IntIdIva",
	data: TarifasIva_Storage
});

app.controller('ConsultaTarifasIvaController', function ConsultaTarifasIvaController($scope, $rootScope, $location, SrvTarifasIva) {

	Maestro_TarifasIva_Obtener();

	function Maestro_TarifasIva_Obtener() {

		$("#gridTarifasIva").dxDataGrid({});
		TarifasIva_Storage = [];
		AlmacenTarifasIva = new DevExpress.data.ArrayStore({
			key: "IntIdIva",
			data: TarifasIva_Storage,
			onPush: function (changes) {
				$("#gridTarifasIva").dxDataGrid("instance").refresh();
			},
		});
		SrvTarifasIva.Obtener().then(function (response) {
			$rootScope.consultarTarifasIva(response);
		});
	}
	$scope.CodigoTarifaIva;
	//Consultar Tarifas de Iva
	$rootScope.consultarTarifasIva = function (data) {

		Agregar = data.Ingresar;
		Editar = data.Editar;
		Eliminar = data.Eliminar;

		data = data.Datos;
		TarifasIva = data;
		$rootScope.cargarTarifasIva(TarifasIva);
		$("#gridTarifasIva").dxDataGrid({
			dataSource: {
				store: AlmacenTarifasIva,
				reshapeOnPush: true,
				pushAggregationTimeout: 100,
			},
			"export": {
				enabled: true,
				fileName: "TarifasIva",
				id: "BtnExportar",
				allowExportSelectedData: false, texts: { exportAll: "Exportar a Excel" }
			},
			rowAlternationEnabled: true,
			showRowLines: true,
			showColumnLines: true,
			showBorders: true,
			focusedRowEnabled: true,
			key: ["IntIdIva"],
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
			onContentReady: function (e) {
			},
			onToolbarPreparing: function (e) {
				var dataGrid = e.component;

				e.toolbarOptions.items.unshift({
					location: "after",
					widget: "dxButton",
					options: {
						icon: "refresh", elementAttr: { title: "Actualizar" },
						onClick: function () {
							Maestro_TarifasIva_Obtener();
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
							TarifasIvaIrAGestion();
							$rootScope.nuevaTarifaIva();
						}
					}
				})
			},
			onFocusedRowChanged: function (e) {
				try {
					CodigoTarifaIvaGlobal = e.row.key;
				} catch (e) {
					$("#gridTarifasIva").dxDataGrid("instance").refresh();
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
                                            TarifasIvaIrAGestion();
                                            var data = {
                                                IntIdIva: options.data.IntIdIva,
                                                StrDescripcion: options.data.StrDescripcion,
                                                intValor: options.data.intValor,
                                                intValor2: options.data.intValor2,
                                            };
                                            $rootScope.editarTarifaIva(data, true);
                                        }
                                    }).removeClass("dx-button dx-button-normal dx-widget")
                            )
						.append(
							$("<a style='display: inline-block; scale: 1.2; padding: 0px 10px 0px 0px; text-decoration: none;  margin-right:10px; visibility:" + Editar + " '  title='Editar' class='dx-link dx-link-edit dx-icon-edit' ></a>&nbsp;&nbsp; ").dxButton({
								elementAttr: { title: "Editar" },
								onClick: function () {
								    TarifasIvaIrAGestion();
								    var data = {
								        IntIdIva: options.data.IntIdIva,
								        StrDescripcion: options.data.StrDescripcion,
								        intValor: options.data.intValor,
								        intValor2: options.data.intValor2,
								    };
									$rootScope.editarTarifaIva(data);
								}
							}).removeClass("dx-button dx-button-normal dx-widget")
					)
					.append(
							$("<a style='color:red; scale: 1.2; display: inline-block; text-decoration: none; visibility:" + Eliminar + "' class='dx-link dx-link-delete dx-icon-trash'></a>&nbsp;&nbsp;").dxButton({
								elementAttr: { title: "Eliminar" },
								onClick: function () {
									LoadSwalConfirm('error', 'Proceso', '¿Desea eliminar el registro ' + options.data.IntIdIva + '?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.EliminarTarifaIva, options.data.IntIdIva);
								}
							}).removeClass("dx-button dx-button-normal dx-widget")
					)
						.append($(""))
						.appendTo(container);
				}
			},
			{
				caption: "Código",
				dataField: "IntIdIva",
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
			}, {
				caption: "Porcentaje 2",
				dataField: "intValor2",
				format: {
					type: "percent",
					precision: ptro_gen_porcentaje_decimales,
				},
			}]
		});

	}

	//Eliminar Tarifa de Iva
	$rootScope.EliminarTarifaIva = function (tarifaIva) {
		SrvTarifasIva.Eliminar(tarifaIva).then(function (data) {
			AlmacenTarifasIva.push([{
				type: "remove",
				key: tarifaIva
			}]);
			DevExpress.ui.notify("Registro eliminado con éxito", 'success', 3000);
		});
	}

	//Carga los Datos al array
	$rootScope.cargarTarifasIva = function (data) {
		if (data != "") {
			data.forEach(function (d) {
				TarifasIva_Storage = d;
				AlmacenTarifasIva.push([{ type: "insert", data: TarifasIva_Storage }]);
			});
		}
	}

});


//Controlador de gestión
app.controller('GestionTarifasIvaController', function GestionTarifasIvaController($scope, $rootScope, $location, SrvTarifasIva) {


	var Datos_TarifaIva_IntIdIva,
		Datos_TarifaIva_StrDescripcion,
		Datos_TarifaIva_intValor = 0,
		Datos_TarifaIva_intValor2 = 0,
		Proceso = "Nuevo";

	var ValidarGestionTarifasIva = "ValidarGestionTarifasIva";
	$("#summary_TarifasIva").dxValidationSummary(
	{
		validationGroup: ValidarGestionTarifasIva
	});

	$("#txtTarifaIva_Id").dxTextBox({
		name: "controlId",
		tabIndex: 23101410,
        label: "Código",
		accessKey: "IntIdIva",
		onValueChanged: function (data) {
			Datos_TarifaIva_IntIdIva = data.value;

            // Validar campo vacío
			if (Datos_TarifaIva_IntIdIva == '' || Datos_TarifaIva_IntIdIva == null || Datos_TarifaIva_IntIdIva.length > 50) {
			    $('#txtTarifaIva_Id').dxTextBox({}).dxValidator({
			        validationGroup: ValidarGestionTarifasIva,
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
                        message: 'El código no puede ser mayor a 6 caracteres.'
                    }
		            ]
		        });
		    }
		},
		//onFocusOut: function (data) {
		//	if (Proceso == "Nuevo") {
		//		MaestroExiste(AlmacenTarifasIva, "IntIdIva", "StrDescripcion", data.component._changedValue);
		//	}
		//}
	}).dxValidator({
		validationGroup: ValidarGestionTarifasIva,
		validationRules: [{
			type: "required",
			message: "Debe indicar el código."
		}, {
			type: "stringLength",
			max: 50,
			min: 1,
			message: "El código no puede ser mayor a 6 caracteres."
		}]
	});

	$("#txtTarifaIva_Descripcion").dxTextBox({
		name: "controlDescripcion",
		tabIndex: 23101411,
        label: "Descripción",
		onValueChanged: function (data) {
		    Datos_TarifaIva_StrDescripcion = data.value;

		    // Validar campo vacío
		    if (Datos_TarifaIva_StrDescripcion == '' || Datos_TarifaIva_StrDescripcion == null || Datos_TarifaIva_StrDescripcion.length > 50) {
		        $('#txtTarifaIva_Descripcion').dxTextBox({}).dxValidator({
		            validationGroup: ValidarGestionTarifasIva,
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
		validationGroup: ValidarGestionTarifasIva,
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

	$("#txtTarifaIva_Porcentaje").dxNumberBox({
	    tabIndex: 23101412,
        label: "Porcentaje",
		value: 0,
		max: 100,
		min: 0,
		format: {
			type: "percent",
			precision: ptro_gen_porcentaje_decimales,
		},
		onValueChanged: function (data) {
			Datos_TarifaIva_intValor = data.value;
		}
	});

	$("#txtTarifaIva_Porcentaje2").dxNumberBox({
	    tabIndex: 23101413,
	    label: "Porcentaje 2",
		value: 0,
		max: 100,
		min: 0,
		format: {
			type: "percent",
			precision: ptro_gen_porcentaje_decimales,
		},
		onValueChanged: function (data) {
			Datos_TarifaIva_intValor2 = data.value;
		}
	});

	//Botoón guardar
	$("#BtnGuardarTarifaIva").dxButton({
		tabIndex: 23101414,
		icon: 'save',
		text: "Guardar",
		type: "default",
		validationGroup: ValidarGestionTarifasIva,
		onClick: function (e) {

		    // Validar campo vacío
		    if (Datos_TarifaIva_IntIdIva == '' || Datos_TarifaIva_IntIdIva == null || Datos_TarifaIva_IntIdIva.length > 50) {
		        $('#txtTarifaIva_Id').dxTextBox({}).dxValidator({
		            validationGroup: ValidarGestionTarifasIva,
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
                        message: 'El código no puede ser mayor a 6 caracteres.'
                    }
		            ]
		        });
		    }

		    // Validar campo vacío
		    if (Datos_TarifaIva_StrDescripcion == '' || Datos_TarifaIva_StrDescripcion == null || Datos_TarifaIva_StrDescripcion.length > 50) {
		        $('#txtTarifaIva_Descripcion').dxTextBox({}).dxValidator({
		            validationGroup: ValidarGestionTarifasIva,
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
				GuardarTarifaIva();
			}
		}

	});

	//Guardar TarifaIva
	function GuardarTarifaIva() {
		//Nuevo
		if (Proceso == "Nuevo") {

			var ObjTarifasIva = ({
				IntIdIva: Datos_TarifaIva_IntIdIva,
				StrDescripcion: Datos_TarifaIva_StrDescripcion,
				intValor: Datos_TarifaIva_intValor,
				intValor2: Datos_TarifaIva_intValor2
			});

            var existe_tarifaiva = MaestroExiste(AlmacenTarifasIva, "IntIdIva", "StrDescripcion", Datos_TarifaIva_IntIdIva);

            if (!existe_tarifaiva) {
                SrvTarifasIva.Guardar(ObjTarifasIva).then(function (data) {
                    data = data.Datos;
                    var NuevaTarifaIva = [{
                        IntIdIva: data.IntIdIva,
                        StrDescripcion: data.StrDescripcion,
                        intValor: data.intValor,
                        intValor2: data.intValor2,
                    }];
                    CodigoTarifaIvaGlobal = data.IntIdIva;
                    $rootScope.cargarTarifasIva(NuevaTarifaIva);
                    FocoRegistro(data.IntIdIva);
                    //LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
                    DevExpress.ui.notify("Registro almacenado con éxito", 'success', 3000);

                    //Cierro la vista modal
                    TarifasIvaIrAConsulta();
                }, function (response) {
                    $('#txtIntIdIva').focus();
                });
            }
		}
		//Editar
		if (Proceso == "Editar") {

			var ObjTarifasIva = ({
				IntIdIva: Datos_TarifaIva_IntIdIva,
				StrDescripcion: Datos_TarifaIva_StrDescripcion,
				intValor: Datos_TarifaIva_intValor,
				intValor2: Datos_TarifaIva_intValor2,
			});

			SrvTarifasIva.Editar(ObjTarifasIva, CodigoTarifaIvaGlobal).then(function (data) {
				data = data.Datos;
				var TarifaIvaActualizada = {
					IntIdIva: data.IntIdIva,
					StrDescripcion: data.StrDescripcion,
					intValor: data.intValor,
					intValor2: data.intValor2,
				};

				//Validamos si cambio la clave primaria del Maestro
				if (data.IntIdIva != CodigoTarifaIvaGlobal) {

					//Eliminamos la TarifaIva
					AlmacenTarifasIva.push([{
						type: "remove",
						key: CodigoTarifaIvaGlobal
					}]);
					//Se carga nuevamente la TarifaIva					
					$rootScope.cargarTarifasIva([TarifaIvaActualizada]);
				} else {
					//Si solo cambio datos del maestro, entonces solo hacemos update
					AlmacenTarifasIva.push([{
						type: "update",
						key: CodigoTarifaIvaGlobal,
						data: TarifaIvaActualizada
					}]);
				}
				CodigoTarifaIvaGlobal = data.IntIdIva;
				limpiarTarifaIva();
				FocoRegistro(data.IntIdIva);
			    //LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
				DevExpress.ui.notify("Registro actualizado con éxito", 'success', 3000);

				TarifasIvaIrAConsulta();
			}, function (response) {
				$('#txtIntIdIva').focus();
			});
		}

	}

	function FocoRegistro(registro) {
		setTimeout(function () {
			$("#gridTarifasIva").dxDataGrid({ focusedRowKey: registro });
		}, 500);
	}



	//Nuevo
	$rootScope.nuevaTarifaIva = function () {
	    limpiarTarifaIva();
		Proceso = "Nuevo";
		$('input[accesskey="IntIdIva"]').attr('id', 'txtIntIdIva');
		setTimeout(function () {
			$('#txtIntIdIva').focus();
		}, 500);
	}

	//Editar
	$rootScope.editarTarifaIva = function (data, solo_ver) {

	    //Se agrega este proceso para validar si el usuario le dio ver o editar
	    if (solo_ver == undefined) {
	        solo_ver = false;
	    }

		CodigoTarifaIvaGlobal = data.IntIdIva;
		Set_TarifasIva_IntIdIva(data.IntIdIva, solo_ver);
		Set_TarifasIva_StrDescripcion(data.StrDescripcion, solo_ver);
		$("#txtTarifaIva_Porcentaje").dxNumberBox({ value: data.intValor, disabled: solo_ver });
		$("#txtTarifaIva_Porcentaje2").dxNumberBox({ value: data.intValor2, disabled: solo_ver });
		Proceso = "Editar";
		$("#txtTarifaIva_Id").dxTextBox({ disabled: true });
		$("#BtnGuardarTarifaIva").dxButton({
		    visible: !solo_ver//Se agrega este proceso para validar si el usuario le dio ver o editar
		});
		setTimeout(function () {
			//Enviamos el foco a la descripción del registro
		    $('input[name="controlDescripcion"]').focus();
		}, 500);

	}

	limpiarTarifaIva = function () {
	    Set_TarifasIva_IntIdIva('', false);
	    Set_TarifasIva_StrDescripcion('', false);
		$("#txtTarifaIva_Porcentaje").dxNumberBox({ value: "0", disabled: false });
		$("#txtTarifaIva_Porcentaje2").dxNumberBox({ value: "0", disabled: false });
		//setTimeout(function () {
		//    $('#txtIntIdIva').focus();
		//}, 500);


		setTimeout(function () {
			//Enviamos el foco a la descripción del registro
			$('input[name="controlId"]').focus();
		}, 500);

		Proceso = "Nuevo";
		$('.validation-summary-errors').remove();
		$("#BtnGuardarTarifaIva").dxButton({
		    visible: true//Se agrega este proceso para validar si el usuario le dio ver o editar
		});
	}

	$("#BtnCancelarTarifaIva").dxButton({
		tabIndex: 23101415,
		icon: "close",
		text: "Cerrar",
		type: "normal",
		onClick: function (e) {
		    TarifasIvaIrAConsulta();
		}
	});

	document.addEventListener('keyup', function (evt) {
		//Validamos tecla F2 para actualizar
		if (evt.key == 'F2' && Editar == "visibility") {
			//Validamos si la clave primaria del maestro esta llena
			if (CodigoTarifaIvaGlobal != undefined && CodigoTarifaIvaGlobal != "") {
				AlmacenTarifasIva.byKey(CodigoTarifaIvaGlobal)
					.done(function (data) {
						TarifasIvaIrAGestion();
						$rootScope.editarTarifaIva(data);
					}).fail(function (error) {
						console.log(error);
					});
			}
		}
	});

});

// Funciones para asignar valores a los campos
function Set_TarifasIva_IntIdIva(IntIdIva_TarifasIva, deshabilitado) {
    $('#txtTarifaIva_Id').dxTextBox({ value: IntIdIva_TarifasIva, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_TarifasIva_StrDescripcion(StrDescripcion_TarifasIva, deshabilitado) {
    $('#txtTarifaIva_Descripcion').dxTextBox({ value: StrDescripcion_TarifasIva, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

//Gestionar consulta y edición
function TarifasIvaIrAConsulta() {
	$("#PnlGridTarifasIva").show();
	$("#PnlGestionTarifasIva").hide();
}

function TarifasIvaIrAGestion() {
	$("#PnlGridTarifasIva").hide();
	$("#PnlGestionTarifasIva").show();
}