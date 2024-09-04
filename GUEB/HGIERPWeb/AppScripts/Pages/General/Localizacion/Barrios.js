Barrios_Storage = [];
AlmacenBarrios = new DevExpress.data.ArrayStore({
	key: "StrIdBarrio",

	data: Barrios_Storage
});
//Cotrolador de Consulta de Grid
app.controller('ConsultaBarriosController', function ConsultaBarriosController($scope, $rootScope, $location, SrvBarrios) {

	ObtenerBarrios();

	function ObtenerBarrios() {
		Barrios_Storage = [];

		SrvBarrios.Obtener().then(function (response) {

			Eliminar = response.Eliminar;
			Agregar = response.Ingresar;
			Editar = response.Editar
			AlmacenBarrios = new DevExpress.data.ArrayStore({
				key: "StrIdBarrio",
				data: response.Datos,
				onPush: function (changes) {
					$("#gridBarrios").dxDataGrid("instance").refresh();
				},
			});

			//Cargar Grid
			$("#gridBarrios").dxDataGrid({
				dataSource: {
					store: AlmacenBarrios,
					reshapeOnPush: true,
					pushAggregationTimeout: 100,
				},
				"export": {
					enabled: true,
					fileName: "Barrios",
					id: "BtnExportar",
					allowExportSelectedData: false, texts: { exportAll: "Exportar a Excel" }
				},
				rowAlternationEnabled: true,
				showRowLines: true,
				showColumnLines: true,
				showBorders: true,
				focusedRowEnabled: true,
				key: ["StrIdBarrio"],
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
					$("#gridBarrios").dxDataGrid({
						onToolbarPreparing: function (e) {
							e.toolbarOptions.items.unshift({

								location: "after",
								widget: "dxButton",
								options: {
									icon: "refresh", elementAttr: { title: "Actualizar" },
									onClick: function () {
										ObtenerBarrios();
									}
								}
							}, {
								location: "after",
								widget: "dxButton",
								visible: Agregar,
								options: {
									icon: "add", elementAttr: { title: "Nuevo" },
									onClick: function () {
										BarriosIrAGestion();
										$rootScope.nuevoBarrio();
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
								ObtenerBarrios();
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
                    			BarriosIrAGestion();
                    			$rootScope.nuevoBarrio();
                    		}
                    	}
                    })
				},
				onFocusedRowChanged: function (e) {
					try {
						CodigoBarrioGlobal = e.row.key;
					} catch (e) {
						$("#gridBarrios").dxDataGrid("instance").refresh();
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
                                            BarriosIrAGestion();
                                            var data = {
                                                StrIdBarrio: options.data.StrIdBarrio,
                                                StrDescripcion: options.data.StrDescripcion,
                                            };
                                            $rootScope.editarBarrio(data, true);
                                        }
                                    }).removeClass("dx-button dx-button-normal dx-widget")
                            )
                            .append(
                                $("<a style='display: inline-block; scale: 1.2; padding: 0px 10px 0px 0px; text-decoration: none;  margin-right:10px; visibility:" + Editar + " '  title='Editar' class='dx-link dx-link-edit dx-icon-edit' ></a>&nbsp;&nbsp; ").dxButton({
                                	elementAttr: { title: "Editar" },
                                	onClick: function () {
                                		BarriosIrAGestion();
                                		var data =
                                        {
                                        	StrIdBarrio: options.data.StrIdBarrio,
                                        	StrDescripcion: options.data.StrDescripcion,

                                        };
                                		$rootScope.editarBarrio(data);
                                	}
                                }).removeClass("dx-button dx-button-normal dx-widget")
                        )
                        .append(
                                $("<a style='color:red; scale: 1.2; display: inline-block; text-decoration: none; visibility:" + Eliminar + "' class='dx-link dx-link-delete dx-icon-trash'></a>&nbsp;&nbsp;").dxButton({
                                	elementAttr: { title: "Eliminar" },
                                	onClick: function () {
                                		LoadSwalConfirm('error', 'Eliminar', '¿Desea eliminar el registro ' + options.data.StrIdBarrio + '?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.EliminarBarrio, options.data.StrIdBarrio);
                                	}
                                }).removeClass("dx-button dx-button-normal dx-widget")
                        ).append($("")).appendTo(container);
                	}
                },
                {
                	caption: "Código",
                	dataField: "StrIdBarrio",
                	dataType: "string",
                	width: "20%",
                },
                {
                	caption: "Descripción",
                	dataField: "StrDescripcion",
                	dataType: "string"
                }]
			});
		});

	}

	function CargarBarrios(data) {
		if (data != "") {
			data.forEach(function (d) {
				Documentos = d;
				AlmacenBarrios.push([{ type: "insert", data: Documentos }]);
			});
		}
	}

	$scope.CodigoBarrio;
	//Consultar Barrios
	$rootScope.consultarBarrios = function (data) {
		Barrios = data;
		$rootScope.cargarBarrios(Barrios);
		$("#gridBarrios").dxDataGrid({
			dataSource: {
				store: AlmacenBarrios,
				reshapeOnPush: true
			}
		});
		$("#gridBarrios").dxDataGrid("instance").refresh();

	}
	//Eliminar Barrio
	$rootScope.EliminarBarrio = function (Barrio) {
		SrvBarrios.Eliminar(Barrio).then(function (data) {
			AlmacenBarrios.push([{
				type: "remove",
				key: Barrio
			}]);
			DevExpress.ui.notify("Registro eliminado con éxito", 'success', 3000);
		});
	}

	//Boton actualizar
	$("#BtnActualizarBarrio").dxButton({
		icon: "refresh", elementAttr: { title: "Actualizar" },
		onClick: function (e) {
			ObtenerBarrios();
		}
	});

	//Carga los Datos al array
	$rootScope.cargarBarrios = function (data) {
		if (data != "") {
			data.forEach(function (d) {
				Barrios_Storage = d;
				AlmacenBarrios.push([{ type: "insert", data: Barrios_Storage }]);
			});
		}
	}

});

//Controlador de gestión de el Barrio
app.controller('GestionBarriosController', function GestionBarriosController($scope, $rootScope, $location, SrvBarrios) {
	var Datos_Barrio_StrIdBarrio;
	var Datos_Barrio_StrDescripcion;

	var ValidarGestionBarrios = "ValidarGestionBarrios";
	$("#summary_Barrios").dxValidationSummary(
	{
		validationGroup: ValidarGestionBarrios
	});

	$("#txtBarrio_Codigo").dxTextBox({
	    tabIndex: 23101340,
        label: "Código",
		accessKey: "StrIdBarrio",
		onValueChanged: function (data) {
		    Datos_Barrio_StrIdBarrio = data.value;

		    // Validar campo vacío
		    if (Datos_Barrio_StrIdBarrio == '' || Datos_Barrio_StrIdBarrio == null || Datos_Barrio_StrIdBarrio.length > 50) {
		        $('#txtBarrio_Codigo').dxTextBox({}).dxValidator({
		            validationGroup: ValidarGestionBarrios,
		            //VERIFICAR LAS VALIDACIONES DEL CAMPO
		            validationRules: [
                    {
                        type: 'required',
                        message: 'Debe Indicar el código de el Barrio.'
                    },
                    {
                        type: 'stringLength',
                        max: 50,
                        min: 1,
                        message: 'El código de el Barrio no puede ser mayor a 50 caracteres.'
                    }
		            ]
		        });
		    }
		},
		//onFocusOut: function (data) {
		//	if (Proceso == "Nuevo") {
		//		MaestroExiste(AlmacenBarrios, "StrIdBarrio", "StrDescripcion", data.component._changedValue);
		//	}
		//}

	}).dxValidator({
		validationGroup: ValidarGestionBarrios,
		validationRules: [{
			type: "required",
			message: "Debe Indicar el código de el Barrio."
		}, {
			type: "stringLength",
			max: 50,
			min: 1,
			message: "El código de el Barrio no puede ser mayor a 50 caracteres."
		}]
	});

	$("#txtBarrio_Codigo").focus();
	$("#txtBarrio_Descripcion").dxTextBox({
	    tabIndex: 23101341,
        label: "Descripción",
		name: "controlDescripcion",
		onValueChanged: function (data) {
		    Datos_Barrio_StrDescripcion = data.value;

		    // Validar campo vacío
		    if (Datos_Barrio_StrDescripcion == '' || Datos_Barrio_StrDescripcion == null || Datos_Barrio_StrDescripcion.length > 50) {
		        $('#txtBarrio_Descripcion').dxTextBox({}).dxValidator({
		            validationGroup: ValidarGestionBarrios,
		            //VERIFICAR LAS VALIDACIONES DEL CAMPO
		            validationRules: [
                    {
                        type: 'required',
                        message: 'Debe indicar la descripción de el Barrio.'
                    },
                    {
                        type: 'stringLength',
                        max: 50,
                        min: 1,
                        message: 'La descripción de el Barrio no puede ser mayor a 50 caracteres.'
                    }
		            ]
		        });
		    }
		}
	}).dxValidator({
		validationGroup: ValidarGestionBarrios,
		validationRules: [{
			type: "required",
			message: "Debe indicar la descripción de el Barrio."
		}, {
			type: "stringLength",
			max: 50,
			min: 0,
			message: "La descripción de el Barrio no puede ser mayor a 50 caracteres."
		}]
	});

	//Botón guardar
	$("#BtnActualizarBarrio").dxButton({
		tabIndex: 23101342,
		icon: 'save',
		text: "Guardar",
		type: "default",
		validationGroup: ValidarGestionBarrios,
		onClick: function (e) {

		    // Validar campo vacío
		    if (Datos_Barrio_StrIdBarrio == '' || Datos_Barrio_StrIdBarrio == null || Datos_Barrio_StrIdBarrio.length > 50) {
		        $('#txtBarrio_Codigo').dxTextBox({}).dxValidator({
		            validationGroup: ValidarGestionBarrios,
		            //VERIFICAR LAS VALIDACIONES DEL CAMPO
		            validationRules: [
                    {
                        type: 'required',
                        message: 'Debe Indicar el código de el Barrio.'
                    },
                    {
                        type: 'stringLength',
                        max: 50,
                        min: 1,
                        message: 'El código de el Barrio no puede ser mayor a 50 caracteres.'
                    }
		            ]
		        });
		    }

		    // Validar campo vacío
		    if (Datos_Barrio_StrDescripcion == '' || Datos_Barrio_StrDescripcion == null || Datos_Barrio_StrDescripcion.length > 50) {
		        $('#txtBarrio_Descripcion').dxTextBox({}).dxValidator({
		            validationGroup: ValidarGestionBarrios,
		            //VERIFICAR LAS VALIDACIONES DEL CAMPO
		            validationRules: [
                    {
                        type: 'required',
                        message: 'Debe indicar la descripción de el Barrio.'
                    },
                    {
                        type: 'stringLength',
                        max: 50,
                        min: 1,
                        message: 'La descripción de el Barrio no puede ser mayor a 50 caracteres.'
                    }
		            ]
		        });
		    }

			var result = e.validationGroup.validate();
			if (result.isValid) {
				GuardarBarrio();
			}
		}
	});

	// Botón Cancelar
	$("#BtnCancelarBarrio").dxButton({
		tabIndex: 23101343,
		icon: "close",
		text: "Cerrar",
		type: "normal",
		onClick: function (e) {
			BarriosIrAConsulta();
		}
	});

	//Guardar Barrio
	function GuardarBarrio() {
		//Nuevo
		if (Proceso == "Nuevo") {
			var ObjBarrio = ({
				StrIdBarrio: Datos_Barrio_StrIdBarrio,
				StrDescripcion: Datos_Barrio_StrDescripcion,

			});

            var existe_barrio = MaestroExiste(AlmacenBarrios, "StrIdBarrio", "StrDescripcion", Datos_Barrio_StrIdBarrio);

            if (!existe_barrio) {
                SrvBarrios.Guardar(ObjBarrio).then(function (data) {

                    var NuevoBarrio = [{
                        StrIdBarrio: Datos_Barrio_StrIdBarrio,
                        StrDescripcion: Datos_Barrio_StrDescripcion,

                    }];

                    CodigoBarrioGlobal = data.Datos.StrIdBarrio;
                    $rootScope.cargarBarrios(NuevoBarrio);
                    FocoRegistro(data.Datos.StrIdBarrio);

                    BarriosIrAConsulta();
                    $("#PnlGestionBarrios").hide();
                    //LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
                    DevExpress.ui.notify("Registro almacenado con éxito", 'success', 3000);

                }, function (response) {
                    $('#txtBarrio_Codigo').focus();
                });
            }
		}
		//Editar
		if (Proceso == "Editar") {

			var ObjBarrio = ({
				StrIdBarrio: Datos_Barrio_StrIdBarrio,
				StrDescripcion: Datos_Barrio_StrDescripcion,

			});

			SrvBarrios.Editar(ObjBarrio, CodigoBarrioGlobal).then(function (data) {

				var BarrioActualizado = {
					StrIdBarrio: Datos_Barrio_StrIdBarrio,
					StrDescripcion: Datos_Barrio_StrDescripcion,
				};

				//Si solo cambio datos de el Barrio, entonces solo hacemos update
				AlmacenBarrios.push([{
					type: "update",
					key: data.Datos.StrIdBarrio,
					data: BarrioActualizado
				}]);

				limpiarBarrio();
				FocoRegistro(data.Datos.StrIdBarrio);

				BarriosIrAConsulta();
				$("#PnlGestionBarrios").hide();
			    //LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
				DevExpress.ui.notify("Registro actualizado con éxito", 'success', 3000);

			}, function (response) {
				$('#txtBarrio_Codigo').focus();
			});
		}
	}

	function FocoRegistro(registro) {
		setTimeout(function () {
			$("#gridBarrios").dxDataGrid({ focusedRowKey: registro });
		}, 500);
	}

	//Nuevo
	$rootScope.nuevoBarrio = function () {
		limpiarBarrio();
		Proceso = "Nuevo";
		$('input[accesskey="StrIdBarrio"]').attr('id', 'txtBarrio_Codigofocus');
		setTimeout(function () {
			$('#txtBarrio_Codigofocus').focus();
		}, 500);
	}

	//Editar
	$rootScope.editarBarrio = function (data, solo_ver) {

	    //Se agrega este proceso para validar si el usuario le dio ver o editar
	    if (solo_ver == undefined) {
	        solo_ver = false;
	    }

		CodigoBarrioGlobal = data.Barrio;
		Set_Barrios_StrIdBarrio(data.StrIdBarrio, solo_ver);
		Set_Barrios_StrDescripcion(data.StrDescripcion, solo_ver);
		Proceso = "Editar";
		//Deshabilitamos el control de cogido
		$("#txtBarrio_Codigo").dxTextBox({ disabled: true });
		$("#BtnActualizarBarrio").dxButton({
		    visible: !solo_ver//Se agrega este proceso para validar si el usuario le dio ver o editar
		});
		setTimeout(function () {
			//Enviamos el foco a la descripción del registro
			$('input[name="controlDescripcion"]').focus();
		}, 500);
	}

	//Limpia la pantalla para crear nuevo registro
	limpiarBarrio = function () {
	    Set_Barrios_StrIdBarrio('', false);
	    Set_Barrios_StrDescripcion('', false);
		Proceso = "Nuevo";
		$('.validation-summary-errors').remove();
		$("#BtnActualizarBarrio").dxButton({
		    visible: true//Se agrega este proceso para validar si el usuario le dio ver o editar
		});
	}

	document.addEventListener('keyup', function (evt) {
		//Validamos tecla F2 para actualizar
		if (evt.key == 'F2' && Editar == "visibility") {
			//Validamos si la clave primaria del maestro esta llena
			if (CodigoBarrioGlobal != undefined && CodigoBarrioGlobal != "") {
				AlmacenBarrios.byKey(CodigoBarrioGlobal)
					.done(function (data) {
						BarriosIrAGestion();
						$rootScope.editarBarrio(data);
					}).fail(function (error) {
						console.log(error);
					});
			}
		}

	});



});

// Funciones para asignar valores a los campos
function Set_Barrios_StrIdBarrio(StrIdBarrio_Barrios, deshabilitado) {
    $('#txtBarrio_Codigo').dxTextBox({ value: StrIdBarrio_Barrios, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Barrios_StrDescripcion(StrDescripcion_Barrios, deshabilitado) {
    $('#txtBarrio_Descripcion').dxTextBox({ value: StrDescripcion_Barrios, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

//Gestionar consulta y edición
function BarriosIrAConsulta() {
	$("#PnlGridBarrios").show();
	$("#PnlGestionBarrios").hide();
}

function BarriosIrAGestion() {
	$("#PnlGridBarrios").hide();
	$("#PnlGestionBarrios").show();
}
