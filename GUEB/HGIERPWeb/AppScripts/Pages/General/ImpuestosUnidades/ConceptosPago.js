ConceptosPago_Storage = [];
AlmacenConceptosPago = new DevExpress.data.ArrayStore({
	key: "StrIdUnidad",

	data: ConceptosPago_Storage
});
//Controlador de Consulta de Grid
app.controller('ConsultaConceptosPagoController', function ConsultaConceptosPagoController($scope, $rootScope, $location, SrvConceptosPago, SrvComboTabla) {

	ObtenerConceptosPago();

	function ObtenerConceptosPago() {
		ConceptosPago_Storage = [];

		SrvConceptosPago.Obtener().then(function (response) {

			Eliminar = response.Eliminar;
			Agregar = response.Ingresar;
			Editar = response.Editar
			AlmacenConceptosPago = new DevExpress.data.ArrayStore({
				key: "StrIdConceptoPago",
				data: response.Datos,
				onPush: function (changes) {
					$("#gridConceptosPago").dxDataGrid("instance").refresh();
				},
			});

			//Cargar Grid gridConceptosPago
			$("#gridConceptosPago").dxDataGrid({
				dataSource: {
					store: AlmacenConceptosPago,
					reshapeOnPush: true,
					pushAggregationTimeout: 100,
				},
				"export": {
					enabled: true,
					fileName: "ConceptosPago",
					id: "BtnExportar",
					allowExportSelectedData: false, texts: { exportAll: "Exportar a Excel" }
				},
				rowAlternationEnabled: true,
				showRowLines: true,
				showColumnLines: true,
				showBorders: true,
				focusedRowEnabled: true,
				key: ["StrIdConceptoPago"],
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
					$("#gridConceptosPago").dxDataGrid({
						onToolbarPreparing: function (e) {
							e.toolbarOptions.items.unshift({

								location: "after",
								widget: "dxButton",
								options: {
									icon: "refresh", elementAttr: { title: "Actualizar" },
									onClick: function () {
										ObtenerConceptosPago();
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
                                			ConceptosPagoIrAGestion();
                                			$rootScope.nuevoConceptosPago();
                                		}
                                	}
                                })
						}
					});
				},
				onToolbarPreparing: function (e) {
					var dataGrid = e.component;

					e.toolbarOptions.items.unshift({
						location: "after",
						widget: "dxButton",
						options: {
							icon: "refresh", elementAttr: { title: "Actualizar" },
							onClick: function () {
								ObtenerConceptosPago();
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
                    			ConceptosPagoIrAGestion();
                    			$rootscope.nuevoConceptosPago();
                    		}
                    	}
                    })
				},
				onFocusedRowChanged: function (e) {
					try {
						CodigoConceptosPagoGlobal = e.row.key;
					} catch (e) {
						$("#gridConceptosPago").dxDataGrid("instance").refresh();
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
                                            ConceptosPagoIrAGestion();
                                            var data = {
                                                StrIdConceptoPago: options.data.StrIdConceptoPago,
                                                StrDescripcion: options.data.StrDescripcion,
                                                IntTipoConcepto: options.data.IntTipoConcepto,
                                                StrCuentaNIIF: options.data.StrCuentaNIIF,
                                                StrCuentaPCGA: options.data.StrCuentaPCGA,
                                                IntValor: options.data.IntValor,
                                                IntCartera: options.data.IntCartera,
                                                IntActualizaValor: options.data.IntActualizaValor,
                                                IntValidasaldocartera: options.data.IntValidasaldocartera,
                                                IntOperacion: options.data.IntOperacion,
                                                IntComision: options.data.IntComision,
                                            };
                                            $rootScope.editarConceptosPago(data, true);
                                        }
                                    }).removeClass("dx-button dx-button-normal dx-widget")
                            )
                            .append(
                                $("<a style='display: inline-block; scale: 1.2; padding: 0px 10px 0px 0px; text-decoration: none;  margin-right:10px; visibility:" + Editar + " '  title='Editar' class='dx-link dx-link-edit dx-icon-edit' ></a>&nbsp;&nbsp; ").dxButton({
                                	elementAttr: { title: "Editar" },
                                	onClick: function () {
                                		ConceptosPagoIrAGestion();
                                		var data = {
                                			StrIdConceptoPago: options.data.StrIdConceptoPago,
                                			StrDescripcion: options.data.StrDescripcion,
                                			IntTipoConcepto: options.data.IntTipoConcepto,
                                			StrCuentaNIIF: options.data.StrCuentaNIIF,
                                			StrCuentaPCGA: options.data.StrCuentaPCGA,
                                			IntValor: options.data.IntValor,
                                			IntCartera: options.data.IntCartera,
                                			IntActualizaValor: options.data.IntActualizaValor,
                                			IntValidasaldocartera: options.data.IntValidasaldocartera,
                                			IntOperacion: options.data.IntOperacion,
                                			IntComision: options.data.IntComision,
                                			IdSeguridad: options.data.IdSeguridad
                                		};
                                		$rootScope.editarConceptosPago(data);
                                	}
                                }).removeClass("dx-button dx-button-normal dx-widget")
                        )
                        .append(
                                $("<a style='color:red; scale: 1.2; display: inline-block; text-decoration: none; visibility:" + Eliminar + "' class='dx-link dx-link-delete dx-icon-trash'></a>&nbsp;&nbsp;").dxButton({
                                	elementAttr: { title: "Eliminar" },
                                	onClick: function () {
                                		LoadSwalConfirm('error', 'Eliminar', '¿Desea eliminar el registro ' + options.data.StrIdConceptoPago + '?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.EliminarConceptosPago, options.data.StrIdConceptoPago);
                                	}
                                }).removeClass("dx-button dx-button-normal dx-widget")
                        ).append($("")).appendTo(container);
                	}
                },
                {
                	caption: "Código",
                	dataField: "StrIdConceptoPago",
                	dataType: "string",
                	width: "20%",
                },
                {
                	caption: "Descripción",
                	dataField: "StrDescripcion",
                	dataType: "string"
                },
                {
                	dataField: "IntTipoConcepto",
                	caption: "Tipo",
                	dataType: "int",
                	width: "20%",
                	lookup: {
                	    dataSource: listaTiposCP,
                	    valueExpr: 'ID',
                	    displayExpr: 'ID'
                	}
                }, {
                	caption: "Valor",
                	dataField: "IntValor",
                	dataType: "int",
                    format: {
                        type: "fixedPoint",
                        precision: ptro_gen_porcentaje_decimales,
                    },
                    editorOptions: {
                        format: {
                            type: "fixedPoint",
                            precision: ptro_gen_porcentaje_decimales,
                        }
                    }
                }
				]
			});
		});
	}

	function CargarConceptosPago(data) {
		if (data != "") {
			data.forEach(function (d) {
				Documentos = d;
				AlmacenConceptosPago.push([{ type: "insert", data: Documentos }]);
			});
		}
	}

	$scope.CodigoConceptosPago;
	//Consultar ConceptosPago
	$rootScope.consultarConceptosPago = function (data) {
		ConceptosPago = data;
		$rootScope.cargarConceptosPago(ConceptosPago);
		$("#gridConceptosPago").dxDataGrid({
			dataSource: {
				store: AlmacenConceptosPago,
				reshapeOnPush: true
			}
		});
		$("#gridConceptosPago").dxDataGrid("instance").refresh();

	}
	//Eliminar ConceptosPago
	$rootScope.EliminarConceptosPago = function (ConceptosPago) {
		SrvConceptosPago.Eliminar(ConceptosPago).then(function (dato) {
			AlmacenConceptosPago.push([{
				type: "remove",
				key: ConceptosPago
			}]);
			DevExpress.ui.notify("Registro eliminado con éxito", 'success', 3000);
		});
	}

	//Boton actualizar
	$("#BtnActualizarConceptosPago").dxButton({
		icon: "refresh", elementAttr: { title: "Actualizar" },
		onClick: function (e) {
			ObtenerConceptosPago();
		}
	});

	//Carga los Datos al array
	$rootScope.cargarConceptosPago = function (data) {
		if (data != "") {
			data.forEach(function (d) {
				ConceptosPago_Storage = d;
				AlmacenConceptosPago.push([{ type: "insert", data: ConceptosPago_Storage }]);
			});
		}
	}

});

//Controlador de gestión del ConceptosPago
app.controller('GestionConceptosPagoController', function GestionConceptosPagoController($scope, $rootScope, $location, SrvConceptosPago, SrvComboTabla, SrvListaGenerica, SrvDatosFijos) {
	
    var Datos_ConceptoPago_StrIdConceptoPago = "",
        Datos_ConceptoPago_StrDescripcion = "",
        Datos_ConceptoPago_IntTipoConcepto = 0,
        Datos_ConceptoPago_StrCuentaNIIF = "",
        Datos_ConceptoPago_StrCuentaPCGA = "",
	    Datos_ConceptoPago_IntValor = 0,
	    Datos_ConceptoPago_IntCartera = 0,
	    Datos_ConceptoPago_IntActualizaValor = 0,
	    Datos_ConceptoPago_IntValidasaldocartera = 0;
	    Datos_ConceptoPago_IntComision = 0,
	    Datos_ConceptoPago_IntOperacion = 0,
	    Datos_ConceptoPago_IdSeguridad = "";


	var ValidarGestionConceptosPago = "ValidarGestionConceptosPago";
	$("#summary_ConceptosPago").dxValidationSummary({ validationGroup: ValidarGestionConceptosPago });

	/*Campos del maestro con sus validaciones*/
	$("#txtStrIdConceptoPago").dxTextBox({
	    tabIndex: 23101440,
        label: "Código",
		accessKey: "StrIdConceptoPago",
		onValueChanged: function (data) {
			Datos_ConceptoPago_StrIdConceptoPago = data.value;

		    // Validar campo vacío
			if (Datos_ConceptoPago_StrIdConceptoPago == '' || Datos_ConceptoPago_StrIdConceptoPago == null || Datos_ConceptoPago_StrIdConceptoPago.length > 50) {
			    $('#txtStrIdConceptoPago').dxTextBox({}).dxValidator({
			        validationGroup: ValidarGestionConceptosPago,
			        //VERIFICAR LAS VALIDACIONES DEL CAMPO
			        validationRules: [
                    {
                        type: 'required',
                        message: 'Debe Indicar el código de Conceptos de Pago.'
                    },
                    {
                        type: 'stringLength',
                        max: 50,
                        min: 1,
                        message: 'El código de Conceptos de Pago no puede ser mayor a 50 caracteres.'
                    }
			        ]
			    });
			}
		},
		//onFocusOut: function (data) {
		//	if (Proceso == "Nuevo") {
		//		MaestroExiste(AlmacenConceptosPago, "StrIdConceptoPago", "StrDescripcion", data.component._changedValue);
		//	}
		//}
	}).dxValidator({
		validationGroup: ValidarGestionConceptosPago,
		validationRules: [{
			type: "required",
			message: "Debe Indicar el código de Conceptos de Pago."
		}, {
			type: "stringLength",
			max: 50,
			min: 1,
			message: "El código de Conceptos de Pago no puede ser mayor a 50 caracteres."
		}]
	});

    // Descripción
	$("#txtConceptoPago_Descripcion").dxTextBox({
	    tabIndex: 23101441,
        label: "Descripción",
		name: "Descripcion",
		onValueChanged: function (data) {
		    Datos_ConceptoPago_StrDescripcion = data.value;

		    // Validar campo vacío
		    if (Datos_ConceptoPago_StrDescripcion == '' || Datos_ConceptoPago_StrDescripcion == null || Datos_ConceptoPago_StrDescripcion.length > 50) {
		        $('#txtConceptoPago_Descripcion').dxTextBox({}).dxValidator({
		            validationGroup: ValidarGestionConceptosPago,
		            //VERIFICAR LAS VALIDACIONES DEL CAMPO
		            validationRules: [
                    {
                        type: 'required',
                        message: 'Debe indicar la descripción de Conceptos de Pago.'
                    },
                    {
                        type: 'stringLength',
                        max: 50,
                        min: 1,
                        message: 'La descripción de Conceptos de Pago no puede ser mayor a 50 caracteres.'
                    }
		            ]
		        });
		    }
		}
	}).dxValidator({
		validationGroup: ValidarGestionConceptosPago,
		validationRules: [{
			type: "required",
			message: "Debe indicar la descripción del Conceptos de Pago."
		}, {
			type: "stringLength",
			max: 50,
			min: 0,
			message: "La descripción del Conceptos de Pago no puede ser mayor a 50 caracteres."
		}]
	});

	CargarListaLookup("", "txtConceptoPago_Tipo", "", "ID", "Descripcion");
    $('#txtConceptoPago_Tipo').dxLookup({
	    dropDownOptions: {
	        showTitle: false,
	    },
	    items: listaTiposCP,
	    placeholder: '[Vacío]',
	    valueExpr: 'ID',
	    displayExpr: 'Descripcion',
	    tabIndex: 23101442,
	    label: "Tipo",
	    accessKey: 'txtConceptoPago_Tipo',
	    onValueChanged: function (data) {
	        // Obtener valor campo
	        Datos_ConceptoPago_IntTipoConcepto = data.value;
	        // Validar campo vacío
	        if (Datos_ConceptoPago_IntTipoConcepto == '' || Datos_ConceptoPago_IntTipoConcepto == null) {
	            $('#txtConceptoPago_Tipo').dxLookup({}).dxValidator({
	                validationGroup: ValidarGestionConceptosPago,
	                validationRules: [
                    {
                        type: 'required',
                        message: 'Debe indicar el tipo de Conceptos de Pago.'
                    }]
	            });
	        }
	    },
	    onClosed: function (data) {
	        envia_foco_al_siguiente_campo(23101442);
	    },
	}).dxValidator({
	    validationGroup: ValidarGestionConceptosPago,
	    validationRules: [
        {
            type: 'required',
            message: 'Debe indicar el tipo de Conceptos de Pago.'
        }]
	});

    // Valor
	$("#txtConceptoPago_Valor").dxNumberBox({
	    tabIndex: 23101443,
        label: "Valor",
		format: {
		    type: "fixedPoint",
		    precision: ptro_gen_valor_decimales
		},
		inputAttr: {
			style: "text-align: left;",
		},
		onValueChanged: function (data) {
			Datos_ConceptoPago_IntValor = data.value;
		}
	});

    CargarListaLookup("/api/PlanContable/ConsultarPCGANew?cuenta_movimiento=true&valida_permiso=false", "txtMaestroConceptosPago_CuentaPCGA", "", "IdCuenta", "Descripcion");
    $("#txtMaestroConceptosPago_CuentaPCGA").dxLookup({
        tabIndex: 23101444,
        label: "Cuenta PCGA",
        accessKey: "txtMaestroConceptosPago_CuentaPCGA",
        placeholder: '',
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (data) {
            Datos_ConceptoPago_StrCuentaPCGA = data.value;

            //Validar campo vacio
            if (Datos_ConceptoPago_StrCuentaPCGA == '' || Datos_ConceptoPago_StrCuentaPCGA == null || Datos_ConceptoPago_StrCuentaPCGA.length > 50) {
                $('#txtMaestroConceptosPago_CuentaPCGA').dxLookup({}).dxValidator({
                    validationGroup: ValidarGestionConceptosPago,
                    validationRules: [{
                        type: "required",
                        message: "Cuenta PCGA requerida."
                    },
                    {
                        type: "stringLength",
                        max: 50,
                        min: 1,
                        message: "Cuenta PCGA permite máximo 50 caracteres."
                    }]
                });
            }
        },
        onClosed: function (data) {
            envia_foco_al_siguiente_campo(23101444);
        },
    }).dxValidator({
        validationGroup: ValidarGestionConceptosPago,
        validationRules: [{
            type: "required",
            message: "Cuenta PCGA requerida."
        },
                    {
                        type: "stringLength",
                        max: 50,
                        min: 1,
                        message: "Cuenta PCGA permite máximo 50 caracteres."
                    }]
    });

    CargarListaLookup("/api/PlanContable/ConsultarNIIFNew?cuenta_movimiento=true&valida_permiso=false", "txtMaestroConceptosPago_CuentaNIIF", "", "IdCuenta", "Descripcion");
    $("#txtMaestroConceptosPago_CuentaNIIF").dxLookup({
        tabIndex: 23101445,
        label: "Cuenta NIIF",
        accessKey: "txtMaestroConceptosPago_CuentaNIIF",
        placeholder: '',
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (data) {
            Datos_ConceptoPago_StrCuentaNIIF = data.value;

            //Validar campo vacio
            if (Datos_ConceptoPago_StrCuentaNIIF == '' || Datos_ConceptoPago_StrCuentaNIIF == null || Datos_ConceptoPago_StrCuentaNIIF.length > 50) {
                $('#txtMaestroConceptosPago_CuentaNIIF').dxLookup({}).dxValidator({
                    validationGroup: ValidarGestionConceptosPago,
                    validationRules: [{
	                    type: "required",
	                    message: "Cuenta NIIF requerida."
	                },
                    {
                        type: "stringLength",
                        max: 50,
                        min: 1,
                        message: "Cuenta NIIF permite máximo 50 caracteres."
                    }]
                });
            }
        },
        onClosed: function (data) {
            envia_foco_al_siguiente_campo(23101445);
        },
    }).dxValidator({
        validationGroup: ValidarGestionConceptosPago,
        validationRules: [{
            type: "required",
            message: "Cuenta NIIF requerida."
        },
                    {
                        type: "stringLength",
                        max: 50,
                        min: 1,
                        message: "Cuenta NIIF permite máximo 50 caracteres."
                    }]
    });

	$("#txtConceptosPago_IntCartera").dxCheckBox({
		tabIndex: 23101446,
		text: 'Actualiza Cartera',
		onValueChanged: function (data) {
			if (data.value == true)
				data.value = 1;
			else
				data.value = 0;
			Datos_ConceptoPago_IntCartera = data.value;
		}
	});

	$("#txtConceptosPago_ActualizaValor").dxCheckBox({
		tabIndex: 23101447,
		text: 'Actualiza Valor',
		onValueChanged: function (data) {
			if (data.value == true)
				data.value = 1;
			else
				data.value = 0;
			Datos_ConceptoPago_IntActualizaValor = data.value;
		}
	});

	$("#txtConceptosPago_ValidaSaldoCartera").dxCheckBox({
		tabIndex: 23101448,
		text: 'Valida Saldo Cartera',
		onValueChanged: function (data) {
			if (data.value == true)
				data.value = 1;
			else
				data.value = 0;
			Datos_ConceptoPago_IntValidasaldocartera = data.value;
		}
	});

	$("#txtConceptoPago_Comision").dxRadioGroup({
		tabIndex: 00000,
		items: datos_IntComision,
		layout: "vertical",
		displayExpr: "Descripcion",
		valueExpr: "Codigo",
		onValueChanged: function (data) {
			if (!data.value) {
				$("#txtConceptoPago_Comision").dxRadioGroup({ value: 3 });
			} else {
				Datos_ConceptoPago_IntComision = (!data.value) ? 3 : data.value;
			}
		},
		onContentReady: function (e) {
			$('#txtConceptoPago_Comision').keydown(function (data) {
				if (data.keyCode == 13 || data.keyCode == 113) {
					$("#txtConceptoPago_Operacion").focus();
				}
			});
		}
	});

	$("#txtConceptoPago_Operacion").dxRadioGroup({
	    tabIndex: 23101449,
		items: datos_IntOperacion,
		layout: "vertical",
		displayExpr: "Descripcion",
		valueExpr: "Codigo",
		onValueChanged: function (data) {
			if (!data.value) {
				$("#txtConceptoPago_Operacion").dxRadioGroup({ value: 0 });
			} else {
				Datos_ConceptoPago_IntOperacion = (!data.value) ? 0 : data.value;
			}
		},
		onContentReady: function (e) {
			$('#txtConceptoPago_Operacion').keydown(function (data) {
				if (data.keyCode == 13 || data.keyCode == 113) {
					$('textarea[name="controlTxtTransaccion_Observaciones"]').focus();
				}
			});
		}
	});

	//Botón guardar
	$("#BtnActualizarConceptosPago").dxButton({
		tabIndex: 231014410,
		icon: 'save',
		text: "Guardar",
		type: "default",
		validationGroup: ValidarGestionConceptosPago,
		onClick: function (e) {

		    // Validar campo vacío
		    if (Datos_ConceptoPago_StrIdConceptoPago == '' || Datos_ConceptoPago_StrIdConceptoPago == null || Datos_ConceptoPago_StrIdConceptoPago.length > 50) {
		        $('#txtStrIdConceptoPago').dxTextBox({}).dxValidator({
		            validationGroup: ValidarGestionConceptosPago,
		            //VERIFICAR LAS VALIDACIONES DEL CAMPO
		            validationRules: [
                    {
                        type: 'required',
                        message: 'Debe Indicar el código de Conceptos de Pago.'
                    },
                    {
                        type: 'stringLength',
                        max: 50,
                        min: 1,
                        message: 'El código de Conceptos de Pago no puede ser mayor a 50 caracteres.'
                    }
		            ]
		        });
		    }

		    // Validar campo vacío
		    if (Datos_ConceptoPago_StrDescripcion == '' || Datos_ConceptoPago_StrDescripcion == null || Datos_ConceptoPago_StrDescripcion.length > 50) {
		        $('#txtConceptoPago_Descripcion').dxTextBox({}).dxValidator({
		            validationGroup: ValidarGestionConceptosPago,
		            //VERIFICAR LAS VALIDACIONES DEL CAMPO
		            validationRules: [
                    {
                        type: 'required',
                        message: 'Debe indicar la descripción de Conceptos de Pago.'
                    },
                    {
                        type: 'stringLength',
                        max: 50,
                        min: 1,
                        message: 'La descripción de Conceptos de Pago no puede ser mayor a 50 caracteres.'
                    }
		            ]
		        });
		    }

		    if (Datos_ConceptoPago_IntTipoConcepto == '' || Datos_ConceptoPago_IntTipoConcepto == null) {
		        $('#txtConceptoPago_Tipo').dxLookup({}).dxValidator({
		            validationGroup: ValidarGestionConceptosPago,
		            validationRules: [
                    {
                        type: 'required',
                        message: 'Debe indicar el tipo de Conceptos de Pago.'
                    }]
		        });
		    }

		    //Validar campo vacio
		    if (Datos_ConceptoPago_StrCuentaPCGA == '' || Datos_ConceptoPago_StrCuentaPCGA == null || Datos_ConceptoPago_StrCuentaPCGA.length > 50) {
		        $('#txtMaestroConceptosPago_CuentaPCGA').dxLookup({}).dxValidator({
		            validationGroup: ValidarGestionConceptosPago,
		            validationRules: [{
		                type: "required",
		                message: "Cuenta PCGA requerida."
		            },
                    {
                        type: "stringLength",
                        max: 50,
                        min: 1,
                        message: "Cuenta PCGA permite máximo 50 caracteres."
                    }]
		        });
		    }

		    //Validar campo vacio
		    if (Datos_ConceptoPago_StrCuentaNIIF == '' || Datos_ConceptoPago_StrCuentaNIIF == null || Datos_ConceptoPago_StrCuentaNIIF.length > 50) {
		        $('#txtMaestroConceptosPago_CuentaNIIF').dxLookup({}).dxValidator({
		            validationGroup: ValidarGestionConceptosPago,
		            validationRules: [{
		                type: "required",
		                message: "Cuenta NIIF requerida."
		            },
                    {
                        type: "stringLength",
                        max: 50,
                        min: 1,
                        message: "Cuenta NIIF permite máximo 50 caracteres."
                    }]
		        });
		    }

			var result = e.validationGroup.validate();
			if (result.isValid) {
				GuardarConceptosPago();
			}
		}
	});

	$("#BtnCancelarConceptosPago").dxButton({
		tabIndex: 231014411,
		icon: "close",
		text: "Cerrar",
		type: "normal",
		onClick: function (e) {
			ConceptosPagoIrAConsulta();
		}
	});

	//Guardar ConceptosPago
	function GuardarConceptosPago() {
		//Nuevo
		if (Proceso == "Nuevo") {
			var ObjConceptosPago = ({

				StrIdConceptoPago: Datos_ConceptoPago_StrIdConceptoPago,
				StrDescripcion: Datos_ConceptoPago_StrDescripcion,
				IntTipoConcepto: Datos_ConceptoPago_IntTipoConcepto,
				StrCuentaNIIF: Datos_ConceptoPago_StrCuentaNIIF,
				StrCuentaPCGA: Datos_ConceptoPago_StrCuentaPCGA,
				IntValor: Datos_ConceptoPago_IntValor,
				IntCartera: Datos_ConceptoPago_IntCartera,
				IntActualizaValor: Datos_ConceptoPago_IntActualizaValor,
				IntValidasaldocartera: Datos_ConceptoPago_IntValidasaldocartera,
				IntOperacion: Datos_ConceptoPago_IntOperacion,
				IntComision: Datos_ConceptoPago_IntComision,
				IdSeguridad: Datos_ConceptoPago_IdSeguridad

			});

            var existe_concepto = MaestroExiste(AlmacenConceptosPago, "StrIdConceptoPago", "StrDescripcion", Datos_ConceptoPago_StrIdConceptoPago);

            if (!existe_concepto) {
                SrvConceptosPago.Guardar(ObjConceptosPago).then(function (data) {
                    var nuevoConceptosPago = [{
                        StrIdConceptoPago: data.Datos.StrIdConceptoPago,
                        StrDescripcion: data.Datos.StrDescripcion,
                        IntTipoConcepto: data.Datos.IntTipoConcepto,
                        StrCuentaNIIF: data.Datos.StrCuentaNIIF,
                        StrCuentaPCGA: data.Datos.StrCuentaPCGA,
                        IntValor: data.Datos.IntValor,
                        IntCartera: data.Datos.IntCartera,
                        IntActualizaValor: data.Datos.IntActualizaValor,
                        IntValidasaldocartera: data.Datos.IntValidasaldocartera,
                        IntOperacion: data.Datos.IntOperacion,
                        IntComision: data.Datos.IntComision,
                        IdSeguridad: data.Datos.IdSeguridad
                    }];

                    CodigoConceptosPagoGlobal = data.Datos.StrIdConceptoPago;
                    $rootScope.cargarConceptosPago(nuevoConceptosPago);
                    FocoRegistro(data.Datos.StrIdConceptoPago);

                    ConceptosPagoIrAConsulta();
                    $("#PnlGestionConceptosPago").hide();
                    //LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
                    DevExpress.ui.notify("Registro almacenado con éxito", 'success', 3000);

                }, function (response) {
                    $('#txtStrIdConceptoPago').focus();
                });
            }
		}
		//Editar
		if (Proceso == "Editar") {

			var ObjConceptosPago = ({
				StrIdConceptoPago: Datos_ConceptoPago_StrIdConceptoPago,
				StrDescripcion: Datos_ConceptoPago_StrDescripcion,
				IntTipoConcepto: Datos_ConceptoPago_IntTipoConcepto,
				StrCuentaNIIF: Datos_ConceptoPago_StrCuentaNIIF,
				StrCuentaPCGA: Datos_ConceptoPago_StrCuentaPCGA,
				IntValor: Datos_ConceptoPago_IntValor,
				IntCartera: Datos_ConceptoPago_IntCartera,
				IntActualizaValor: Datos_ConceptoPago_IntActualizaValor,
				IntValidasaldocartera: Datos_ConceptoPago_IntValidasaldocartera,
				IntOperacion: Datos_ConceptoPago_IntOperacion,
				IntComision: Datos_ConceptoPago_IntComision,
				IdSeguridad: Datos_ConceptoPago_IdSeguridad
			});

			SrvConceptosPago.Editar(ObjConceptosPago, CodigoConceptosPagoGlobal).then(function (data) {

				var ConceptosPagoActualizado = {
					StrIdConceptoPago: Datos_ConceptoPago_StrIdConceptoPago,
					StrDescripcion: Datos_ConceptoPago_StrDescripcion,
					IntTipoConcepto: Datos_ConceptoPago_IntTipoConcepto,
					StrCuentaNIIF: Datos_ConceptoPago_StrCuentaNIIF,
					StrCuentaPCGA: Datos_ConceptoPago_StrCuentaPCGA,
					IntValor: Datos_ConceptoPago_IntValor,
					IntCartera: Datos_ConceptoPago_IntCartera,
					IntActualizaValor: Datos_ConceptoPago_IntActualizaValor,
					IntValidasaldocartera: Datos_ConceptoPago_IntValidasaldocartera,
					IntOperacion: Datos_ConceptoPago_IntOperacion,
					IntComision: Datos_ConceptoPago_IntComision,
					IdSeguridad: Datos_ConceptoPago_IdSeguridad
				};

				//Si solo cambio datos del ConceptosPago, entonces solo hacemos update
				AlmacenConceptosPago.push([{
					type: "update",
					key: data.Datos.StrIdConceptoPago,
					data: ConceptosPagoActualizado
				}]);

				LimpiarConceptosPago();
				FocoRegistro(data.Datos.StrIdConceptoPago);

				ConceptosPagoIrAConsulta();
				$("#PnlGestionConceptosPago").hide();
				//LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
                DevExpress.ui.notify("Registro actualizado con éxito", 'success', 3000);

			}, function (response) {
				$('#txtStrIdConceptoPago').focus();
			});
		}

	}


	function FocoRegistro(registro) {
		setTimeout(function () {
			$("#gridConceptosPago").dxDataGrid({ focusedRowKey: registro });
		}, 500);
	}

	//Nuevo
	$rootScope.nuevoConceptosPago = function () {
		LimpiarConceptosPago();
		Proceso = "Nuevo";
		$('input[accesskey="StrIdConceptoPago"]').attr('id', 'txtStrIdConceptoPagofoco');
		setTimeout(function () {
			$('#txtStrIdConceptoPagofoco').focus();
		}, 500);
	}

	//Editar
	$rootScope.editarConceptosPago = function (data, solo_ver) {

	    //Se agrega este proceso para validar si el usuario le dio ver o editar
	    if (solo_ver == undefined) {
	        solo_ver = false;
	    }

		CodigoConceptosPagoGlobal = data.StrIdConceptoPago;
		Set_ConceptosPago_StrIdConceptoPago(data.StrIdConceptoPago, solo_ver);
        Set_ConceptosPago_StrDescripcion(data.StrDescripcion, solo_ver)
		$("#txtConceptoPago_Tipo").dxLookup({ value: data.IntTipoConcepto, disabled: solo_ver });
		$("#txtConceptoPago_Valor").dxNumberBox({ value: data.IntValor, disabled:solo_ver });
		Set_ConceptosPago_StrCuentaPCGA(data.StrCuentaPCGA, solo_ver);
		Set_ConceptosPago_StrCuentaNIIF(data.StrCuentaNIIF, solo_ver);
		$("#txtConceptosPago_IntCartera").dxCheckBox({ value: data.IntCartera, disabled: solo_ver });
		$("#txtConceptosPago_ActualizaValor").dxCheckBox({ value: data.IntActualizaValor, disabled: solo_ver });
		$("#txtConceptosPago_ValidaSaldoCartera").dxCheckBox({ value: data.IntValidasaldocartera, disabled: solo_ver });

		try {
			//$("#txtConceptoPago_Comision").dxRadioGroup({ value: Datos_ConceptoPago_IntComision[SeleccionarItem(Datos_ConceptoPago_IntComision, data.IntComision)].Codigo });
			//$("#txtConceptoPago_Operacion").dxRadioGroup({ value: Datos_ConceptoPago_IntOperacion[SeleccionarItem(Datos_ConceptoPago_IntOperacion, data.IntOperacion)].Codigo });
			$("#txtConceptoPago_Comision").dxRadioGroup({ value: data.IntComision });
			$("#txtConceptoPago_Operacion").dxRadioGroup({ value: data.IntOperacion, disabled: solo_ver });
		} catch (e) {

		}
		Proceso = "Editar";
		//Deshabilitamos el control de cógido
		$("#txtStrIdConceptoPago").dxTextBox({ disabled: true });
		$("#BtnActualizarConceptosPago").dxButton({
		    visible: !solo_ver//Se agrega este proceso para validar si el usuario le dio ver o editar
		});
		setTimeout(function () {
			//Enviamos el foco a la descripción del registro
			$('input[name="Descripcion"]').focus();
		}, 500);
	}



	//Limpia la pantalla para crear nuevo registro
	LimpiarConceptosPago = function () {
	    Set_ConceptosPago_StrIdConceptoPago('', false);
	    Set_ConceptosPago_StrDescripcion('', false)
	    $("#txtConceptoPago_Tipo").dxLookup({ value: "", disabled: false }).dxValidator({ validationRules: [] });
	    $("#txtConceptoPago_Valor").dxNumberBox({ value: "", disabled: false });
	    Set_ConceptosPago_StrCuentaPCGA('', false);
	    Set_ConceptosPago_StrCuentaNIIF('', false);
	    $("#txtConceptosPago_IntCartera").dxCheckBox({ value: "", disabled: false });
	    $("#txtConceptosPago_ActualizaValor").dxCheckBox({ value: "", disabled: false });
	    $("#txtConceptosPago_ValidaSaldoCartera").dxCheckBox({ value: "", disabled: false });
		$("#txtConceptoPago_Comision").dxRadioGroup({ value: false });
		$("#txtConceptoPago_Operacion").dxRadioGroup({ value: false, disabled: false });


		Proceso = "Nuevo";
		$('.validation-summary-errors').remove();
		$("#BtnActualizarConceptosPago").dxButton({
		    visible: true//Se agrega este proceso para validar si el usuario le dio ver o editar
		});
	}


	document.addEventListener('keyup', function (evt) {
		//Validamos tecla F2 para actualizar
		if (evt.key == 'F2' && Editar == "visibility") {
			//Validamos si la clave primaria del maestro esta llena
			if (CodigoConceptosPagoGlobal != undefined && CodigoConceptosPagoGlobal != "") {
				AlmacenConceptosPago.byKey(CodigoConceptosPagoGlobal)
                    .done(function (data) {
                    	ConceptosPagoIrAGestion();
                    	$rootScope.editarConceptosPago(data);
                    }).fail(function (error) {
                    	console.log(error);
                    });
			}
		}
	});

});


var datos_IntComision = [
{ Codigo: 0, Descripcion: 'Suma', },
{ Codigo: 1, Descripcion: 'Suma Iva', },
{ Codigo: 2, Descripcion: 'Resta', },
{ Codigo: 3, Descripcion: 'Ninguna', },
];

var datos_IntOperacion = [
{ Codigo: 0, Descripcion: 'Suma', },
{ Codigo: 1, Descripcion: 'Resta', },
{ Codigo: 2, Descripcion: 'Ninguna', },
];

const listaTiposCP = [{
    ID: 1,
    Descripcion: 'Pago',
}, {
    ID: 2,
    Descripcion: 'ReteIva',
}, {
    ID: 3,
    Descripcion: 'ReteFte',
}, {
    ID: 4,
    Descripcion: 'Nota',
}, {
    ID: 5,
    Descripcion: 'Descuento',
}, {
    ID: 6,
    Descripcion: 'Otro',
}, {
    ID: 7,
    Descripcion: 'Deducción',
}, {
    ID: 8,
    Descripcion: 'Anticipos',
}, {
    ID: 9,
    Descripcion: 'Retenido',
}];

// Funciones para asignar valores a los campos
function Set_ConceptosPago_StrIdConceptoPago(StrIdConceptoPago_ConceptosPago, deshabilitado) {
    $('#txtStrIdConceptoPago').dxTextBox({ value: StrIdConceptoPago_ConceptosPago, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_ConceptosPago_StrDescripcion(StrDescripcion_ConceptosPago, deshabilitado) {
    $('#txtConceptoPago_Descripcion').dxTextBox({ value: StrDescripcion_ConceptosPago, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_ConceptosPago_StrCuentaPCGA(StrCuentaPCGA_ConceptosPago, deshabilitado) {
    $('#txtMaestroConceptosPago_CuentaPCGA').dxLookup({ value: StrCuentaPCGA_ConceptosPago, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_ConceptosPago_StrCuentaNIIF(StrCuentaNIIF_ConceptosPago, deshabilitado) {
    $('#txtMaestroConceptosPago_CuentaNIIF').dxLookup({ value: StrCuentaNIIF_ConceptosPago, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

//Gestionar consulta y edición
function ConceptosPagoIrAConsulta() {
	$("#PnlgridConceptosPago").show();
	$("#PnlGestionConceptosPago").hide();
}

function ConceptosPagoIrAGestion() {
	$("#PnlgridConceptosPago").hide();
	$("#PnlGestionConceptosPago").show();
}
