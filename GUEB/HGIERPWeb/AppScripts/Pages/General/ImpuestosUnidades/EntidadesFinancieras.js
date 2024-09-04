EntidadesFinancieras_Storage = [];
AlmacenEntidadesFinancieras = new DevExpress.data.ArrayStore({
	key: "StrIdEntidad",

	data: EntidadesFinancieras_Storage
});
//Controlador de Consulta de Grid
app.controller('ConsultaEntidadesFinancierasController', function ConsultaEntidadesFinancierasController($scope, $rootScope, $location, SrvEntidadesFinancieras) {

	ObtenerEntidadesFinancieras();

	function ObtenerEntidadesFinancieras() {
		EntidadesFinancieras_Storage = [];

		SrvEntidadesFinancieras.Obtener().then(function (response) {

			Eliminar = response.Eliminar;
			Agregar = response.Ingresar;
			Editar = response.Editar
			AlmacenEntidadesFinancieras = new DevExpress.data.ArrayStore({
				key: "StrIdEntidad",
				data: response.Datos,
				onPush: function (changes) {
					$("#gridEntidadesFinancieras").dxDataGrid("instance").refresh();
				},
			});

			//Cargar Grid gridEntidadesFinancieras
			$("#gridEntidadesFinancieras").dxDataGrid({
				dataSource: {
					store: AlmacenEntidadesFinancieras,
					reshapeOnPush: true,
					pushAggregationTimeout: 100,
				},
				"export": {
					enabled: true,
					fileName: "EntidadesFinancieras",
					id: "BtnExportar",
					allowExportSelectedData: false, texts: { exportAll: "Exportar a Excel" }
				},
				rowAlternationEnabled: true,
				showRowLines: true,
				showColumnLines: true,
				showBorders: true,
				focusedRowEnabled: true,
				key: ["StrIdEntidad"],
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
					$("#gridEntidadesFinancieras").dxDataGrid({
						onToolbarPreparing: function (e) {
							e.toolbarOptions.items.unshift({
								location: "after",
								widget: "dxButton",
								options: {
									icon: "refresh", elementAttr: { title: "Actualizar" },
									onClick: function () {
										ObtenerEntidadesFinancieras();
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
                                			EntidadesFinancierasIrAGestion();
                                			$rootScope.nuevoEntidadFinanciera();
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
								ObtenerEntidadesFinancieras();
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
                    			EntidadesFinancierasIrAGestion();
                    			$rootscope.nuevoEntidadFinanciera();
                    		}
                    	}
                    })
				},
				onFocusedRowChanged: function (e) {
					try {
						CodigoEntidadesFinancierasGlobal = e.row.key;
					} catch (e) {
						$("#gridEntidadesFinancieras").dxDataGrid("instance").refresh();
					}
				},
				columns: [
                {
                	caption: "Gestión",
                	width: 100,
                	cellTemplate: function (container, options) {

                		Editar = (Editar == true || Editar == "visibility") ? "visibility" : "hidden";
                		Eliminar = (Eliminar == true || Eliminar == "visibility") ? "visibility" : "hidden";

                	    $("<div style='text-align: center;'>")
                            .append(
                                    $("<a style='color:#0f0f0f; scale: 1.2; padding: 0px 10px 0px 0px; display: inline-block; text-decoration: none;  margin-right:10px; visibility:visibility'  title='Ver' class='dx-link dx-link-edit dx-icon-info'></a>&nbsp;&nbsp; ").dxButton({
                                        elementAttr: { title: "Ver" },
                                        onClick: function () {
                                            EntidadesFinancierasIrAGestion();
                                            var data = {
                                                StrIdEntidad: options.data.StrIdEntidad,
                                                StrDescripcion: options.data.StrDescripcion,
                                                StrCodigoAch: options.data.StrCodigoAch,
                                                StrCodigoAch1: options.data.StrCodigoAch1,
                                            };
                                            $rootScope.editarEntidadesFinancieras(data, true);
                                        }
                                    }).removeClass("dx-button dx-button-normal dx-widget")
                            )
                            .append(
                                $("<a style='display: inline-block; scale: 1.2; padding: 0px 10px 0px 0px; text-decoration: none;  margin-right:10px; visibility:" + Editar + " '  title='Editar' class='dx-link dx-link-edit dx-icon-edit' ></a>&nbsp;&nbsp; ").dxButton({
                                	elementAttr: { title: "Editar" },
                                	onClick: function () {
                                		EntidadesFinancierasIrAGestion();
                                		var data =
                                        {
                                        	StrIdEntidad: options.data.StrIdEntidad,
                                        	StrDescripcion: options.data.StrDescripcion,
                                        	StrCodigoAch: options.data.StrCodigoAch,
                                        	StrCodigoAch1: options.data.StrCodigoAch1,
                                        	IdSeguridad: options.data.IdSeguridad

                                        };
                                		$rootScope.editarEntidadesFinancieras(data);
                                	}
                                }).removeClass("dx-button dx-button-normal dx-widget")
                        )
                        .append(
                                $("<a style='color:red; scale: 1.2; display: inline-block; text-decoration: none; visibility:" + Eliminar + "' class='dx-link dx-link-delete dx-icon-trash'></a>&nbsp;&nbsp;").dxButton({
                                	elementAttr: { title: "Eliminar" },
                                	onClick: function () {
                                		LoadSwalConfirm('error', 'Eliminar', '¿Desea eliminar el registro ' + options.data.StrIdEntidad + '?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.EliminarEntidadFinanciera, options.data.StrIdEntidad);
                                	}
                                }).removeClass("dx-button dx-button-normal dx-widget")
                        )
                            .append($(""))
                            .appendTo(container);
                	}
                },
                {
                	caption: "Código",
                	dataField: "StrIdEntidad",
                	dataType: "string",
                	width: "50%",
                },
                {
                	caption: "Descripción",
                	dataField: "StrDescripcion",
                	dataType: "string"
                }
				]
			});
		});
	}

	function CargarEntidadesFinancieras(data) {
		if (data != "") {
			data.forEach(function (d) {
				Documentos = d;
				AlmacenEntidadesFinancieras.push([{ type: "insert", data: Documentos }]);
			});
		}
	}

	$scope.CodigoEntidadesFinancieras;
	//Consultar EntidadesFinancieras
	$rootScope.consultarEntidadesFinancieras = function (data) {
		EntidadesFinancieras = data;
		$rootScope.cargarEntidadesFinancieras(EntidadesFinancieras);
		$("#gridEntidadesFinancieras").dxDataGrid({
			dataSource: {
				store: AlmacenEntidadesFinancieras,
				reshapeOnPush: true
			}
		});
		$("#gridEntidadesFinancieras").dxDataGrid("instance").refresh();

	}
	//Eliminar EntidadesFinancieras
	$rootScope.EliminarEntidadFinanciera = function (EntidadesFinancieras) {
		SrvEntidadesFinancieras.Eliminar(EntidadesFinancieras).then(function (dato) {
			AlmacenEntidadesFinancieras.push([{
				type: "remove",
				key: EntidadesFinancieras
			}]);
            DevExpress.ui.notify("Registro eliminado con éxito", 'success', 3000);
		});
	}

	//Boton actualizar
	$("#BtnActualizarEntidadFinanciera").dxButton({
		icon: "refresh", elementAttr: { title: "Actualizar" },
		onClick: function (e) {
			ObtenerEntidadesFinancieras();
		}
	});

	//Carga los Datos al array
	$rootScope.cargarEntidadesFinancieras = function (data) {
		if (data != "") {
			data.forEach(function (d) {
				EntidadesFinancieras_Storage = d;
				AlmacenEntidadesFinancieras.push([{ type: "insert", data: EntidadesFinancieras_Storage }]);
			});
		}
	}

});

//Controlador de gestión del EntidadesFinancieras
app.controller('GestionEntidadesFinancierasController', function GestionEntidadesFinancierasController($scope, $rootScope, $location, SrvEntidadesFinancieras) {
	var
        Datos_EntidadFinanciera_StrIdEntidad = "",
        Datos_EntidadFinanciera_StrDescripcion = "",
        Datos_EntidadFinanciera_StrCodigoAch = "",
        Datos_EntidadFinanciera_StrCodigoAch1 = "",
        Datos_EntidadFinanciera_IdSeguridad = "";


	var ValidarGestionEntidadesFinancieras = "ValidarGestionEntidadesFinancieras";
	$("#summary_EntidadesFinancieras").dxValidationSummary({ validationGroup: ValidarGestionEntidadesFinancieras });


	$("#txtIdEntidad").dxTextBox({
	    tabIndex: 23101480,
        label: "Código",
		accessKey: "StrIdEntidad",
		onValueChanged: function (data) {
			Datos_EntidadFinanciera_StrIdEntidad = data.value;

            // Validar campo vacío
			if (Datos_EntidadFinanciera_StrIdEntidad == '' || Datos_EntidadFinanciera_StrIdEntidad == null || Datos_EntidadFinanciera_StrIdEntidad.length > 50) {
			    $('#txtStrIdSucursaltxtIdEntidad').dxTextBox({}).dxValidator({
		            validationGroup: ValidarGestionEntidadesFinancieras,
		            //VERIFICAR LAS VALIDACIONES DEL CAMPO
		            validationRules: [
                    {
                        type: 'required',
                        message: 'Debe indicar el código de la Entidad Financiera.'
                    },
                    {
                        type: 'stringLength',
                        max: 50,
                        min: 1,
                        message: 'El código de la Entidad Financiera no puede ser mayor a 50 caracteres.'
                    }
		            ]
		        });
		    }
		}, 
        //onFocusOut: function (data) {
		//	if (Proceso == "Nuevo") {
		//		MaestroExiste(AlmacenEntidadesFinancieras, "StrIdEntidad", "StrDescripcion", data.component._changedValue);
		//	}
		//}

	}).dxValidator({
		validationGroup: ValidarGestionEntidadesFinancieras,
		validationRules: [{
			type: "required",
			message: "Debe indicar el código de la Entidad Financiera."
		}, {
			type: "stringLength",
			max: 50,
			min: 1,
			message: "El código de la Entidad Financiera no puede ser mayor a 50 caracteres."
		}]
	});


	$("#txtEntidadFinanciera_Descripcion").dxTextBox({
	    tabIndex: 23101481,
        label: "Descripción",
		name: "controlDescripcion",
		onValueChanged: function (data) {
		    Datos_EntidadFinanciera_StrDescripcion = data.value;

		    // Validar campo vacío
		    if (Datos_EntidadFinanciera_StrDescripcion == '' || Datos_EntidadFinanciera_StrDescripcion == null || Datos_EntidadFinanciera_StrDescripcion.length > 50) {
		        $('#txtEntidadFinanciera_Descripcion').dxTextBox({}).dxValidator({
		            validationGroup: ValidarGestionEntidadesFinancieras,
		            //VERIFICAR LAS VALIDACIONES DEL CAMPO
		            validationRules: [
                    {
                        type: 'required',
                        message: 'Debe indicar la descripción del a Entidad Financiera.'
                    },
                    {
                        type: 'stringLength',
                        max: 50,
                        min: 0,
                        message: 'La descripción de la Entidad Financiera no puede ser mayor a 50 caracteres.'
                    }
		            ]
		        });
		    }
		}
	}).dxValidator({
		validationGroup: ValidarGestionEntidadesFinancieras,
		validationRules: [{
			type: "required",
			message: "Debe indicar la descripción del a Entidad Financiera."
		}, {
			type: "stringLength",
			max: 50,
			min: 0,
			message: "La descripción de la Entidad Financiera no puede ser mayor a 50 caracteres."
		}]
	});

	$("#txtEntidadFinanciera_CodigoAch").dxTextBox({
	    tabIndex: 23101482,
        label: "ACN CENIT",
		name: "ACH CENIT",
		onValueChanged: function (data) {
			Datos_EntidadFinanciera_StrCodigoAch = data.value;
		}
	}).dxValidator({
		validationGroup: ValidarGestionEntidadesFinancieras,
		validationRules: [{
			type: "stringLength",
			max: 50,
			min: 0,
			message: "El Ach Cenit de la Entidades Financieras no puede ser mayor a 50 caracteres"
		}]
	});

	$("#txtEntidadFinanciera_CodigoAch1").dxTextBox({
	    tabIndex: 23101483,
        label: "ACH Colombia",
		name: "ACH Colombia",
		onValueChanged: function (data) {
			Datos_EntidadFinanciera_StrCodigoAch1 = data.value;
		}
	}).dxValidator({
		validationGroup: ValidarGestionEntidadesFinancieras,
		validationRules: [{
			type: "stringLength",
			max: 50,
			min: 0,
			message: "El Ach Colombia de la Entidades Financieras no puede ser mayor a 50 caracteres"
		}]
	});


	////Botón guardar
	$("#BtnActualizarEntidadFinanciera").dxButton({
		tabIndex: 23101484,
		icon: 'save',
		text: "Guardar",
		type: "default",
		validationGroup: ValidarGestionEntidadesFinancieras,
		onClick: function (e) {

		    // Validar campo vacío
		    if (Datos_EntidadFinanciera_StrIdEntidad == '' || Datos_EntidadFinanciera_StrIdEntidad == null || Datos_EntidadFinanciera_StrIdEntidad.length > 50) {
		        $('#txtIdEntidad').dxTextBox({}).dxValidator({
		            validationGroup: ValidarGestionEntidadesFinancieras,
		            //VERIFICAR LAS VALIDACIONES DEL CAMPO
		            validationRules: [
                    {
                        type: 'required',
                        message: 'Debe indicar el código de la Entidad Financiera.'
                    },
                    {
                        type: 'stringLength',
                        max: 50,
                        min: 1,
                        message: 'El código de la Entidad Financiera no puede ser mayor a 50 caracteres.'
                    }
		            ]
		        });
		    }

		    // Validar campo vacío
		    if (Datos_EntidadFinanciera_StrDescripcion == '' || Datos_EntidadFinanciera_StrDescripcion == null || Datos_EntidadFinanciera_StrDescripcion.length > 50) {
		        $('#txtEntidadFinanciera_Descripcion').dxTextBox({}).dxValidator({
		            validationGroup: ValidarGestionEntidadesFinancieras,
		            //VERIFICAR LAS VALIDACIONES DEL CAMPO
		            validationRules: [
                    {
                        type: 'required',
                        message: 'Debe indicar la descripción del a Entidad Financiera.'
                    },
                    {
                        type: 'stringLength',
                        max: 50,
                        min: 0,
                        message: 'La descripción de la Entidad Financiera no puede ser mayor a 50 caracteres.'
                    }
		            ]
		        });
		    }

			var result = e.validationGroup.validate();
			if (result.isValid) {
				GuardarEntidadesFinancieras();
			}
		}
	});

	$("#BtnCancelarEntidadFinanciera").dxButton({
		tabIndex: 23101485,
		icon: "close",
		text: "Cerrar",
		type: "normal",
		onClick: function (e) {
			EntidadesFinancierasIrAConsulta();
		}
	});


	//Guardar EntidadesFinancieras
	function GuardarEntidadesFinancieras() {
		//Nuevo
		if (Proceso == "Nuevo") {
			var ObjEntidadesFinancieras = ({

				StrIdEntidad: Datos_EntidadFinanciera_StrIdEntidad,
				StrDescripcion: Datos_EntidadFinanciera_StrDescripcion,
				StrCodigoAch: Datos_EntidadFinanciera_StrCodigoAch,
				StrCodigoAch1: Datos_EntidadFinanciera_StrCodigoAch1,
				IdSeguridad: Datos_EntidadFinanciera_IdSeguridad
			});

			var existe_entidad = MaestroExiste(AlmacenEntidadesFinancieras, "StrIdEntidad", "StrDescripcion", Datos_EntidadFinanciera_StrIdEntidad);

			if (!existe_entidad) {
			    SrvEntidadesFinancieras.Guardar(ObjEntidadesFinancieras).then(function (data) {

			        var nuevoEntidadFinanciera = [{
			            StrIdEntidad: Datos_EntidadFinanciera_StrIdEntidad,
			            StrDescripcion: Datos_EntidadFinanciera_StrDescripcion,
			            StrCodigoAch: Datos_EntidadFinanciera_StrCodigoAch,
			            StrCodigoAch1: Datos_EntidadFinanciera_StrCodigoAch1,
			            IdSeguridad: Datos_EntidadFinanciera_IdSeguridad
			        }];

			        CodigoEntidadesFinancierasGlobal = data.Datos.StrIdEntidad;
			        $rootScope.cargarEntidadesFinancieras(nuevoEntidadFinanciera);
			        FocoRegistro(data.Datos.StrIdEntidad);

			        EntidadesFinancierasIrAConsulta();
			        //LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
                    DevExpress.ui.notify("Registro almacenado con éxito", 'success', 3000);

			    }, function (response) {
			        $('#txtIdEntidad').focus();
			    });
			}
		}
		//Editar
		if (Proceso == "Editar") {

			var ObjEntidadesFinancieras = ({

				StrIdEntidad: Datos_EntidadFinanciera_StrIdEntidad,
				StrDescripcion: Datos_EntidadFinanciera_StrDescripcion,
				StrCodigoAch: Datos_EntidadFinanciera_StrCodigoAch,
				StrCodigoAch1: Datos_EntidadFinanciera_StrCodigoAch1,
				IdSeguridad: Datos_EntidadFinanciera_IdSeguridad

			});

			SrvEntidadesFinancieras.Editar(ObjEntidadesFinancieras, CodigoEntidadesFinancierasGlobal).then(function (data) {

				var EntidadesFinancierasActualizado = {
					StrIdEntidad: Datos_EntidadFinanciera_StrIdEntidad,
					StrDescripcion: Datos_EntidadFinanciera_StrDescripcion,
					StrCodigoAch: Datos_EntidadFinanciera_StrCodigoAch,
					StrCodigoAch1: Datos_EntidadFinanciera_StrCodigoAch1,
					IdSeguridad: Datos_EntidadFinanciera_IdSeguridad
				};

				//Si solo cambio datos del EntidadesFinancieras, entonces solo hacemos update
				AlmacenEntidadesFinancieras.push([{
					type: "update",
					key: data.Datos.StrIdEntidad,
					data: EntidadesFinancierasActualizado
				}]);

				LimpiarEntidadesFinancieras();
				FocoRegistro(data.Datos.StrIdEntidad);

				EntidadesFinancierasIrAConsulta();
				//LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
                DevExpress.ui.notify("Registro actualizado con éxito", 'success', 3000);

			}, function (response) {
				$('#txtIdEntidad').focus();
			});
		}
	}

	function FocoRegistro(registro) {
		setTimeout(function () {
			$("#gridEntidadesFinancieras").dxDataGrid({ focusedRowKey: registro });
		}, 500);
	}

	//Nuevo
	$rootScope.nuevoEntidadFinanciera = function () {
		LimpiarEntidadesFinancieras();
		Proceso = "Nuevo";
		$('input[accesskey="StrIdEntidad"]').attr('id', 'txtIdEntidadfoco');
		setTimeout(function () {
			$('#txtIdEntidadfoco').focus();
		}, 500);
	}

	//Editar
	$rootScope.editarEntidadesFinancieras = function (data, solo_ver) {

	    //Se agrega este proceso para validar si el usuario le dio ver o editar
	    if (solo_ver == undefined) {
	        solo_ver = false;
	    }

		CodigoEntidadesFinancierasGlobal = data.StrIdEntidad;
		Set_EntidadesFinancieras_StrIdEntidad(data.StrIdEntidad, solo_ver);
        Set_EntidadesFinancieras_StrDescripcion(data.StrDescripcion, solo_ver);
		$("#txtEntidadFinanciera_CodigoAch").dxTextBox({ value: data.StrCodigoAch, disabled: solo_ver });
		$("#txtEntidadFinanciera_CodigoAch1").dxTextBox({ value: data.StrCodigoAch1, disabled: solo_ver });


		Proceso = "Editar";
		//Deshabilitamos el control de cógido
		$("#txtIdEntidad").dxTextBox({ disabled: true });
		$("#BtnActualizarEntidadFinanciera").dxButton({
		    visible: !solo_ver//Se agrega este proceso para validar si el usuario le dio ver o editar
		});
		setTimeout(function () {
			//Enviamos el foco a la descripción del registro
			$('input[name="controlDescripcion"]').focus();
		}, 500);
	}

	//Limpia la pantalla para crear nuevo registro
	LimpiarEntidadesFinancieras = function () {
	    Set_EntidadesFinancieras_StrIdEntidad('', false);
	    Set_EntidadesFinancieras_StrDescripcion('', false);
		$("#txtEntidadFinanciera_CodigoAch").dxTextBox({ value: "", disabled: false });
		$("#txtEntidadFinanciera_CodigoAch1").dxTextBox({ value: "", disabled: false });

		Proceso = "Nuevo";
		$('.validation-summary-errors').remove();
		$("#BtnActualizarEntidadFinanciera").dxButton({
		    visible: true//Se agrega este proceso para validar si el usuario le dio ver o editar
		});
	}

	document.addEventListener('keyup', function (evt) {
		//Validamos tecla F2 para actualizar
		if (evt.key == 'F2' && Editar == "visibility") {
			//Validamos si la clave primaria del maestro esta llena
			if (CodigoEntidadesFinancierasGlobal != undefined && CodigoEntidadesFinancierasGlobal != "") {
				AlmacenEntidadesFinancieras.byKey(CodigoEntidadesFinancierasGlobal)
                    .done(function (data) {
                    	EntidadesFinancierasIrAGestion();
                    	$rootScope.editarEntidadesFinancieras(data);
                    }).fail(function (error) {
                    	console.log(error);
                    });
			}
		}
	});

});

// Funciones para asignar valores a los campos
function Set_EntidadesFinancieras_StrIdEntidad(StrIdEntidad_EntidadesFinancieras, deshabilitado) {
    $('#txtIdEntidad').dxTextBox({ value: StrIdEntidad_EntidadesFinancieras, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_EntidadesFinancieras_StrDescripcion(StrDescripcion_EntidadesFinancieras, deshabilitado) {
    $('#txtEntidadFinanciera_Descripcion').dxTextBox({ value: StrDescripcion_EntidadesFinancieras, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

//Gestionar consulta y edición
function EntidadesFinancierasIrAConsulta() {
	$("#PnlgridEntidadesFinancieras").show();
	$("#PnlGestionEntidadesFinancieras").hide();
}

function EntidadesFinancierasIrAGestion() {
	$("#PnlgridEntidadesFinancieras").hide();
	$("#PnlGestionEntidadesFinancieras").show();
}
