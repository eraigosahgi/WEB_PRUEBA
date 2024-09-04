SubCentrosCostos_Storage = [];
AlmacenSubCentrosCostos = new DevExpress.data.ArrayStore({
	key: "StrIdSubCCosto",

	data: SubCentrosCostos_Storage
});
//Cotrolador de Consulta de Grid
app.controller('ConsultaSubCentrosCostosController', function ConsultaSubCentrosCostosController($scope, $rootScope, $location, SrvSubCentrosCostos) {

	ObtenerSubCentrosCostos();

	function ObtenerSubCentrosCostos() {
		SubCentrosCostos_Storage = [];

		SrvSubCentrosCostos.Obtener().then(function (response) {

			Eliminar = response.Eliminar;
			Agregar = response.Ingresar;
			Editar = response.Editar
			AlmacenSubCentrosCostos = new DevExpress.data.ArrayStore({
				key: "StrIdSubCCosto",
				data: response.Datos,
				onPush: function (changes) {
					$("#gridSubCentrosCostos").dxDataGrid("instance").refresh();
				},
			});

			//Cargar Grid
			$("#gridSubCentrosCostos").dxDataGrid({
				dataSource: {
					store: AlmacenSubCentrosCostos,
					reshapeOnPush: true,
					pushAggregationTimeout: 100,
				},
				"export": {
					enabled: true,
					fileName: "SubCentrosCostos",
					id: "BtnExportar",
					allowExportSelectedData: false, texts: { exportAll: "Exportar a Excel" }
				},
				rowAlternationEnabled: true,
				showRowLines: true,
				showColumnLines: true,
				showBorders: true,
				focusedRowEnabled: true,
				key: ["StrIdSubCCosto"],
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
					$("#gridSubCentrosCostos").dxDataGrid({
						onToolbarPreparing: function (e) {
							e.toolbarOptions.items.unshift({
								location: "after",
								widget: "dxButton",
								options: {
									icon: "refresh", elementAttr: { title: "Actualizar" },
									onClick: function () {
										ObtenerSubCentrosCostos();
									}
								}
							}, {
								location: "after",
								widget: "dxButton",
								visible: Agregar,
								options: {
									icon: "add", elementAttr: { title: "Nuevo" },
									onClick: function () {
										SubCentrosCostosIrAGestion();
										$rootScope.nuevoSubCentroCosto();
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
								ObtenerSubCentrosCostos();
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
                    			SubCentrosCostosIrAGestion();
                    			$rootScope.nuevoSubCentroCosto();
                    		}
                    	}
                    })
				},
				onFocusedRowChanged: function (e) {
					try {
						CodigoSubCentroCostoGlobal = e.row.key;
					} catch (e) {
						$("#gridSubCentrosCostos").dxDataGrid("instance").refresh();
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
                                            SubCentrosCostosIrAGestion();
                                            var data = {
                                                StrIdSubCCosto: options.data.StrIdSubCCosto,
                                                StrDescripcion: options.data.StrDescripcion,
                                                IntEstado: options.data.IntEstado,
                                            };
                                            $rootScope.editarSubCentroCosto(data, true);
                                        }
                                    }).removeClass("dx-button dx-button-normal dx-widget")
                            )
                            .append(
                                $("<a style='display: inline-block; scale: 1.2; padding: 0px 10px 0px 0px; text-decoration: none;  margin-right:10px; visibility:" + Editar + " '  title='Editar' class='dx-link dx-link-edit dx-icon-edit' ></a>&nbsp;&nbsp; ").dxButton({
                                	elementAttr: { title: "Editar" },
                                	onClick: function () {
                                		SubCentrosCostosIrAGestion();
                                		var data =
                                        {
                                        	StrIdSubCCosto: options.data.StrIdSubCCosto,
                                        	StrDescripcion: options.data.StrDescripcion,
                                        	IntEstado: options.data.IntEstado,

                                        };
                                		$rootScope.editarSubCentroCosto(data);
                                	}
                                }).removeClass("dx-button dx-button-normal dx-widget")
                        )
                        .append(
                                $("<a style='color:red; scale: 1.2; display: inline-block; text-decoration: none; visibility:" + Eliminar + "' class='dx-link dx-link-delete dx-icon-trash'></a>&nbsp;&nbsp;").dxButton({
                                	elementAttr: { title: "Eliminar" },
                                	onClick: function () {
                                		LoadSwalConfirm('error', 'Eliminar', '¿Desea eliminar el registro ' + options.data.StrIdSubCCosto + '?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.EliminarSubCentroCosto, options.data.StrIdSubCCosto);
                                	}
                                }).removeClass("dx-button dx-button-normal dx-widget")
                        ).append($("")).appendTo(container);
                	}
                },
                {
                    caption: "Código",
                	dataField: "StrIdSubCCosto",
                	dataType: "string",
                	width: "33%",
                },
                {
                	dataField: "StrDescripcion",
                	caption: "Descripción",
                	dataType: "string",
                	width: "33%"
                },
                {
                    caption: 'Estado',
                    dataField: 'IntEstado',
                    dataType: 'boolean',
                    width: "33%"
                }
				]
			});
		});
	}

	function CargarSubCentrosCostos(data) {
		if (data != "") {
			data.forEach(function (d) {
				Documentos = d;
				AlmacenSubCentrosCostos.push([{ type: "insert", data: Documentos }]);
			});
		}
	}

	$scope.CodigoSubCentroCosto;
	//Consultar SubCentrosCostos
	$rootScope.consultarSubCentrosCostos = function (data) {
		SubCentrosCostos = data;
		$rootScope.cargarSubCentrosCostos(SubCentrosCostos);
		$("#gridSubCentrosCostos").dxDataGrid({
			dataSource: {
				store: AlmacenSubCentrosCostos,
				reshapeOnPush: true
			}
		});
		$("#gridSubCentrosCostos").dxDataGrid("instance").refresh();

	}
	//Eliminar SubCentroCosto
	$rootScope.EliminarSubCentroCosto = function (SubCentroCosto) {
		SrvSubCentrosCostos.Eliminar(SubCentroCosto).then(function (data) {
			AlmacenSubCentrosCostos.push([{
				type: "remove",
				key: SubCentroCosto
			}]);
			DevExpress.ui.notify("Registro eliminado con éxito", 'success', 3000);
		});
	}
	//Boton actualizar
	$("#BtnActualizarSubCentroCosto").dxButton({
		icon: "refresh", elementAttr: { title: "Actualizar" },
		onClick: function (e) {
			ObtenerSubCentrosCostos();
		}
	});
	//Carga los Datos al array
	$rootScope.cargarSubCentrosCostos = function (data) {
		if (data != "") {
			data.forEach(function (d) {
				SubCentrosCostos_Storage = d;
				AlmacenSubCentrosCostos.push([{ type: "insert", data: SubCentrosCostos_Storage }]);
			});
		}
	}

});

//Controlador de gestión del SubCentro de Costo
app.controller('GestionSubCentrosCostosController', function GestionSubCentrosCostosController($scope, $rootScope, $location, SrvSubCentrosCostos) {
	var Datos_SubCentroCosto_StrIdSubCCosto;
	var Datos_SubCentroCosto_StrDescripcion;
	var Datos_SubCentroCosto_IntEstado,
        Datos_SubCentroCosto_IdSeguridad = "";

	var ValidarGestionSubCentrosCostos = "ValidarGestionSubCentrosCostos";
	$("#summary_SubCentrosCostos").dxValidationSummary({ validationGroup: ValidarGestionSubCentrosCostos });

	$("#txtSubCentroCosto_Codigo").dxTextBox({
	    tabIndex: 23101390,
        label: "Código",
		accessKey: "StrIdSubCCosto",
		onValueChanged: function (data) {
		    Datos_SubCentroCosto_StrIdSubCCosto = data.value;
		    CodigoSubCentroCostoGlobal = Datos_SubCentroCosto_StrIdSubCCosto;

		    // Validar campo vacío
		    if (Datos_SubCentroCosto_StrIdSubCCosto == '' || Datos_SubCentroCosto_StrIdSubCCosto == null || Datos_SubCentroCosto_StrIdSubCCosto.length > 50) {
		        $('#txtSubCentroCosto_Codigo').dxTextBox({}).dxValidator({
		            validationGroup: ValidarGestionSubCentrosCostos,
		            //VERIFICAR LAS VALIDACIONES DEL CAMPO
		            validationRules: [
                    {
                        type: 'required',
                        message: 'Debe Indicar el código del SubCentro de Costo.'
                    },
                    {
                        type: 'stringLength',
                        max: 50,
                        min: 1,
                        message: 'El código del SubCentro de Costo no puede ser mayor a 50 caracteres.'
                    }
		            ]
		        });
		    }
		},
		//onFocusOut: function (data) {
		//	if (Proceso == "Nuevo") {
		//		MaestroExiste(AlmacenSubCentrosCostos, "StrIdSubCCosto", "StrDescripcion", data.component._changedValue);
		//	}
		//}
	}).dxValidator({
		validationGroup: ValidarGestionSubCentrosCostos,
		validationRules: [{
			type: "required",
			message: "Debe Indicar el código del SubCentro de Costo."
		}, {
			type: "stringLength",
			max: 50,
			min: 1,
			message: "El código del SubCentro de Costo no puede ser mayor a 50 caracteres."
		}]
	});

	$("#txtSubCentroCosto_Codigo").focus();
	$("#txtSubCentroCosto_Descripcion").dxTextBox({
	    tabIndex: 23101391,
        label: "Descripción",
		name: "controlDescripcion",
		onValueChanged: function (data) {
		    Datos_SubCentroCosto_StrDescripcion = data.value;

		    // Validar campo vacío
		    if (Datos_SubCentroCosto_StrDescripcion == '' || Datos_SubCentroCosto_StrDescripcion == null || Datos_SubCentroCosto_StrDescripcion.length > 50) {
		        $('#txtSubCentroCosto_Descripcion').dxTextBox({}).dxValidator({
		            validationGroup: ValidarGestionSubCentrosCostos,
		            //VERIFICAR LAS VALIDACIONES DEL CAMPO
		            validationRules: [
                    {
                        type: 'required',
                        message: 'Debe indicar la descripción del SubCentro de Costo.'
                    },
                    {
                        type: 'stringLength',
                        max: 50,
                        min: 1,
                        message: 'La descripción del SubCentro de Costo no puede ser mayor a 50 caracteres.'
                    }
		            ]
		        });
		    }
		}
	}).dxValidator({
		validationGroup: ValidarGestionSubCentrosCostos,
		validationRules: [{
			type: "required",
			message: "Debe indicar la descripción del SubCentro de Costo."
		}, {
			type: "stringLength",
			max: 50,
			min: 0,
			message: "La descripción del SubCentro de Costo no puede ser mayor a 50 caracteres."
		}]
	});


	$("#txtSubCentroCosto_Estado").dxCheckBox({
		tabIndex: 23101392,
		text: 'Activo',
		onValueChanged: function (data) {
			if (data.value == true)
				data.value = 1;
			else
				data.value = 0;
			Datos_SubCentroCosto_IntEstado = data.value;
		}
	});


	//Botón guardar
	$("#BtnActualizarSubCentroCosto").dxButton({
		tabIndex: 23101393,
		icon: 'save',
		text: "Guardar",
		type: "default",
		validationGroup: ValidarGestionSubCentrosCostos,
		onClick: function (e) {

		    // Validar campo vacío
		    if (Datos_SubCentroCosto_StrIdSubCCosto == '' || Datos_SubCentroCosto_StrIdSubCCosto == null || Datos_SubCentroCosto_StrIdSubCCosto.length > 50) {
		        $('#txtSubCentroCosto_Codigo').dxTextBox({}).dxValidator({
		            validationGroup: ValidarGestionSubCentrosCostos,
		            //VERIFICAR LAS VALIDACIONES DEL CAMPO
		            validationRules: [
                    {
                        type: 'required',
                        message: 'Debe Indicar el código del SubCentro de Costo.'
                    },
                    {
                        type: 'stringLength',
                        max: 50,
                        min: 1,
                        message: 'El código del SubCentro de Costo no puede ser mayor a 50 caracteres.'
                    }
		            ]
		        });
		    }

		    // Validar campo vacío
		    if (Datos_SubCentroCosto_StrDescripcion == '' || Datos_SubCentroCosto_StrDescripcion == null || Datos_SubCentroCosto_StrDescripcion.length > 50) {
		        $('#txtSubCentroCosto_Descripcion').dxTextBox({}).dxValidator({
		            validationGroup: ValidarGestionSubCentrosCostos,
		            //VERIFICAR LAS VALIDACIONES DEL CAMPO
		            validationRules: [
                    {
                        type: 'required',
                        message: 'Debe indicar la descripción del SubCentro de Costo.'
                    },
                    {
                        type: 'stringLength',
                        max: 50,
                        min: 1,
                        message: 'La descripción del SubCentro de Costo no puede ser mayor a 50 caracteres.'
                    }
		            ]
		        });
		    }

			var result = e.validationGroup.validate();
			if (result.isValid) {
				GuardarSubCentroCosto();
			}
		}
	});

	// Botón Cancelar
	$("#BtnCancelarSubCentroCosto").dxButton({
		tabIndex: 23101394,
		icon: "close",
		text: "Cerrar",
		type: "normal",
		onClick: function (e) {
			SubCentrosCostosIrAConsulta();
		}
	});

	//Guardar SubCentroCosto
	function GuardarSubCentroCosto() {
		SrvSubCentrosCostos.Obtener(CodigoSubCentroCostoGlobal).then(function (data) {

			//Nuevo
			if (Proceso == "Nuevo") {
				var ObjSubCentroCosto = ({
					StrIdSubCCosto: Datos_SubCentroCosto_StrIdSubCCosto,
					StrDescripcion: Datos_SubCentroCosto_StrDescripcion,
					IntEstado: Datos_SubCentroCosto_IntEstado,
					IdSeguridad: data.Datos.IdSeguridad

				});

                var existe_subccosto = MaestroExiste(AlmacenSubCentrosCostos, "StrIdSubCCosto", "StrDescripcion", Datos_SubCentroCosto_StrIdSubCCosto);

                if (!existe_subccosto) {
                    SrvSubCentrosCostos.Guardar(ObjSubCentroCosto).then(function (data) {

                        var NuevoSubCentroCosto = [{
                            StrIdSubCCosto: Datos_SubCentroCosto_StrIdSubCCosto,
                            StrDescripcion: Datos_SubCentroCosto_StrDescripcion,
                            IntEstado: Datos_SubCentroCosto_IntEstado,
                            IdSeguridad: data.Datos.IdSeguridad

                        }];

                        CodigoSubCentroCostoGlobal = data.Datos.StrIdSubCCosto;
                        $rootScope.cargarSubCentrosCostos(NuevoSubCentroCosto);
                        FocoRegistro(data.Datos.StrIdSubCCosto);

                        SubCentrosCostosIrAConsulta();
                        $("#PnlGestionSubCentrosCostos").hide();
                        //LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
                        DevExpress.ui.notify("Registro almacenado con éxito", 'success', 3000);

                    }, function (response) {
                        $('#txtSubCentroCosto_Codigo').focus();
                    });
                }
			}
			//Editar
			if (Proceso == "Editar") {

				var ObjSubCentroCosto = ({
					StrIdSubCCosto: Datos_SubCentroCosto_StrIdSubCCosto,
					StrDescripcion: Datos_SubCentroCosto_StrDescripcion,
					IntEstado: Datos_SubCentroCosto_IntEstado,
					IdSeguridad: data.Datos.IdSeguridad

				});

				SrvSubCentrosCostos.Editar(ObjSubCentroCosto, CodigoSubCentroCostoGlobal).then(function (data) {

					var SubCentroCostoActualizado = {
						StrIdSubCCosto: Datos_SubCentroCosto_StrIdSubCCosto,
						StrDescripcion: Datos_SubCentroCosto_StrDescripcion,
						IntEstado: Datos_SubCentroCosto_IntEstado,
						IdSeguridad: data.Datos.IdSeguridad
					};

					//Si solo cambio datos del SubCentro de Costo, entonces solo hacemos update
					AlmacenSubCentrosCostos.push([{
						type: "update",
						key: data.Datos.StrIdSubCCosto,
						data: SubCentroCostoActualizado
					}]);

					limpiarSubCentroCosto();
					FocoRegistro(data.Datos.StrIdSubCCosto);
					
					SubCentrosCostosIrAConsulta();
					$("#PnlGestionSubCentrosCostos").hide();
					//LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
                    DevExpress.ui.notify("Registro actualizado con éxito", 'success', 3000);

				}, function (response) {
					$('#txtSubCentroCosto_Codigo').focus();
				});
			}
		})
	}

	function FocoRegistro(registro) {
		setTimeout(function () {
			$("#gridSubCentrosCostos").dxDataGrid({ focusedRowKey: registro });
		}, 500);
	}

	//Nuevo
	$rootScope.nuevoSubCentroCosto = function () {
		limpiarSubCentroCosto();
		Proceso = "Nuevo";
		$('input[accesskey="StrIdSubCCosto"]').attr('id', 'txtSubCentroCosto_Codigofocus');
		setTimeout(function () {
			$('#txtSubCentroCosto_Codigofocus').focus();
		}, 500);
	}

	//Editar
	$rootScope.editarSubCentroCosto = function (data, solo_ver) {

	    //Se agrega este proceso para validar si el usuario le dio ver o editar
	    if (solo_ver == undefined) {
	        solo_ver = false;
	    }

		CodigoSubCentroCostoGlobal = data.StrIdSubCCosto;
		Set_SubCentrosCostos_StrIdSubCCosto(data.StrIdSubCCosto, solo_ver);
		Set_SubCentrosCostos_StrDescripcion(data.StrDescripcion, solo_ver);
		$("#txtSubCentroCosto_Estado").dxCheckBox({ value: data.IntEstado, disabled: solo_ver });
		Proceso = "Editar";
		//Deshabilitamos el control de cogido
		$("#txtSubCentroCosto_Codigo").dxTextBox({ disabled: true });
		$("#BtnActualizarSubCentroCosto").dxButton({
		    visible: !solo_ver//Se agrega este proceso para validar si el usuario le dio ver o editar
		});
		setTimeout(function () {
			//Enviamos el foco a la descripción del registro
			$('input[name="controlDescripcion"]').focus();
		}, 500);
	}

	//Limpia la pantalla para crear nuevo registro
	limpiarSubCentroCosto = function () {
	    Set_SubCentrosCostos_StrIdSubCCosto('', false);
	    Set_SubCentrosCostos_StrDescripcion('', false);
		$("#txtSubCentroCosto_Estado").dxCheckBox({ value: false, disabled: false });
		Proceso = "Nuevo";
		$('.validation-summary-errors').remove();
		$("#BtnActualizarSubCentroCosto").dxButton({
		    visible: true//Se agrega este proceso para validar si el usuario le dio ver o editar
		});
	}

	document.addEventListener('keyup', function (evt) {
		//Validamos tecla F2 para actualizar
		if (evt.key == 'F2' && Editar == "visibility") {
			//Validamos si la clave primaria del maestro esta llena
			if (CodigoSubCentroCostoGlobal != undefined && CodigoSubCentroCostoGlobal != "") {
				AlmacenSubCentrosCostos.byKey(CodigoSubCentroCostoGlobal)
					.done(function (data) {
						SubCentrosCostosIrAGestion();
						$rootScope.editarSubCentroCosto(data);
					})
					.fail(function (error) {
						console.log(error);
					});
			}
		}

	});

});

// Funciones para asignar valores a los campos
function Set_SubCentrosCostos_StrIdSubCCosto(StrIdSubCCosto_SubCentrosCostos, deshabilitado) {
    $('#txtSubCentroCosto_Codigo').dxTextBox({ value: StrIdSubCCosto_SubCentrosCostos, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_SubCentrosCostos_StrDescripcion(StrDescripcion_SubCentrosCostos, deshabilitado) {
    $('#txtSubCentroCosto_Descripcion').dxTextBox({ value: StrDescripcion_SubCentrosCostos, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

//Gestionar consulta y edición
function SubCentrosCostosIrAConsulta() {
	$("#PnlGridSubCentrosCostos").show();
	$("#PnlGestionSubCentrosCostos").hide();
}

function SubCentrosCostosIrAGestion() {
	$("#PnlGridSubCentrosCostos").hide();
	$("#PnlGestionSubCentrosCostos").show();
}
