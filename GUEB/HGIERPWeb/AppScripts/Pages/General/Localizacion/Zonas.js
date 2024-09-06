Zonas_Storage = [];
AlmacenZonas = new DevExpress.data.ArrayStore({
	key: "StrIdZona",

	data: Zonas_Storage
});
//Cotrolador de Consulta de Grid
app.controller('ConsultaZonasController', function ConsultaZonasController($scope, $rootScope, $location, SrvZonas) {

	ObtenerZonas();

	function ObtenerZonas() {
		Zonas_Storage = [];

		SrvZonas.Obtener().then(function (response) {

			Eliminar = response.Eliminar;
			Agregar = response.Ingresar;
			Editar = response.Editar
			AlmacenZonas = new DevExpress.data.ArrayStore({
				key: "StrIdZona",
				data: response.Datos,
				onPush: function (changes) {
					$("#gridZonas").dxDataGrid("instance").refresh();
				},
			});

			//Cargar Grid
			$("#gridZonas").dxDataGrid({
				dataSource: {
					store: AlmacenZonas,
					reshapeOnPush: true,
					pushAggregationTimeout: 100,
				},
				"export": {
					enabled: true,
					fileName: "Zonas",
					id: "BtnExportar",
					allowExportSelectedData: false, texts: { exportAll: "Exportar a Excel" }
				},
				rowAlternationEnabled: true,
				showRowLines: true,
				showColumnLines: true,
				showBorders: true,
				focusedRowEnabled: true,
				key: ["StrIdZona"],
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
					$("#gridZonas").dxDataGrid({
						onToolbarPreparing: function (e) {
							e.toolbarOptions.items.unshift({
								location: "after",
								widget: "dxButton",
								options: {
									icon: "refresh", elementAttr: { title: "Actualizar" },
									onClick: function () {
										ObtenerZonas();
									}
								}
							}, {
								location: "after",
								widget: "dxButton",
								visible: Agregar,
								options: {
									icon: "add", elementAttr: { title: "Nuevo" },
									onClick: function () {
										ZonasIrAGestion();
										$rootScope.nuevoZona();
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
								ObtenerZonas();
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
                    			ZonasIrAGestion();
                    			$rootScope.nuevoZona();
                    		}
                    	}
                    })
				},
				onFocusedRowChanged: function (e) {
					try {
						CodigoZonaGlobal = e.row.key;
					} catch (e) {
						$("#gridZonas").dxDataGrid("instance").refresh();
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
                                            ZonasIrAGestion();
                                            var data = {
                                                StrIdZona: options.data.StrIdZona,
                                                StrDescripcion: options.data.StrDescripcion,
                                            };
                                            $rootScope.editarZona(data, true);
                                        }
                                    }).removeClass("dx-button dx-button-normal dx-widget")
                            )
                            .append(
                                $("<a style='display: inline-block; scale: 1.2; padding: 0px 10px 0px 0px; text-decoration: none;  margin-right:10px; visibility:" + Editar + " '  title='Editar' class='dx-link dx-link-edit dx-icon-edit' ></a>&nbsp;&nbsp; ").dxButton({
                                	elementAttr: { title: "Editar" },
                                	onClick: function () {
                                		ZonasIrAGestion();
                                		var data =
                                        {
                                        	StrIdZona: options.data.StrIdZona,
                                        	StrDescripcion: options.data.StrDescripcion,

                                        };
                                		$rootScope.editarZona(data);
                                	}
                                }).removeClass("dx-button dx-button-normal dx-widget")
                        )
                        .append(
                                $("<a style='color:red; scale: 1.2; display: inline-block; text-decoration: none; visibility:" + Eliminar + "' class='dx-link dx-link-delete dx-icon-trash'></a>&nbsp;&nbsp;").dxButton({
                                	elementAttr: { title: "Eliminar" },
                                	onClick: function () {
                                		LoadSwalConfirm('error', 'Eliminar', '¿Desea eliminar el registro ' + options.data.StrIdZona + '?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.EliminarZona, options.data.StrIdZona);
                                	}
                                }).removeClass("dx-button dx-button-normal dx-widget")
                        )
                            .append($(""))
                            .appendTo(container);
                	}
                },
                {
                	caption: "Código",
                	dataField: "StrIdZona",
                	dataType: "string",
                	width: "20%",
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

	function CargarZonas(data) {
		if (data != "") {
			data.forEach(function (d) {
				Documentos = d;
				AlmacenZonas.push([{ type: "insert", data: Documentos }]);
			});
		}
	}

	$scope.CodigoZona;
	//Consultar Zonas
	$rootScope.consultarZonas = function (data) {
		Zonas = data;
		$rootScope.cargarZonas(Zonas);
		$("#gridZonas").dxDataGrid({
			dataSource: {
				store: AlmacenZonas,
				reshapeOnPush: true
			}
		});
		$("#gridZonas").dxDataGrid("instance").refresh();

	}
	//Eliminar Zona
	$rootScope.EliminarZona = function (Zona) {
		SrvZonas.Eliminar(Zona).then(function (data) {
			AlmacenZonas.push([{
				type: "remove",
				key: Zona
			}]);
			DevExpress.ui.notify("Registro eliminado con éxito", 'success', 3000);
		});
	}

	//Boton actualizar
	$("#BtnActualizarZona").dxButton({
		icon: "refresh", elementAttr: { title: "Actualizar" },
		onClick: function (e) {
			ObtenerZonas();
		}
	});
	//Carga los Datos al array
	$rootScope.cargarZonas = function (data) {
		if (data != "") {
			data.forEach(function (d) {
				Zonas_Storage = d;
				AlmacenZonas.push([{ type: "insert", data: Zonas_Storage }]);
			});
		}
	}

});

//Controlador de gestión de el Zona
app.controller('GestionZonasController', function GestionZonasController($scope, $rootScope, $location, SrvZonas) {
	var Datos_Zona_StrIdZona;
	var Datos_Zona_StrDescripcion;

	var ValidarGestionZonas = "ValidarGestionZonas";
	$("#summary_Zonas").dxValidationSummary(
	{
		validationGroup: ValidarGestionZonas
	});

	$("#txtZona_Codigo").dxTextBox({
	    tabIndex: 23101320,
        label: "Código",
		accessKey: "StrIdZona",
		onValueChanged: function (data) {
		    Datos_Zona_StrIdZona = data.value;

		    // Validar campo vacío
		    if (Datos_Zona_StrIdZona == '' || Datos_Zona_StrIdZona == null || Datos_Zona_StrIdZona.length > 50) {
		        $('#txtZona_Codigo').dxTextBox({}).dxValidator({
		            validationGroup: ValidarGestionZonas,
		            //VERIFICAR LAS VALIDACIONES DEL CAMPO
		            validationRules: [
                    {
                        type: 'required',
                        message: 'Debe Indicar el código de el Zona.'
                    },
                    {
                        type: 'stringLength',
                        max: 50,
                        min: 1,
                        message: 'El código de el Zona no puede ser mayor a 50 caracteres.'
                    }
		            ]
		        });
		    }
		},
		//onFocusOut: function (data) {
		//	if (Proceso == "Nuevo") {
		//		MaestroExiste(AlmacenZonas, "StrIdZona", "StrDescripcion", data.component._changedValue);
		//	}
		//}
	}).dxValidator({
		validationGroup: ValidarGestionZonas,
		validationRules: [{
			type: "required",
			message: "Debe Indicar el código de el Zona."
		}, {
			type: "stringLength",
			max: 50,
			min: 1,
			message: "El código de el Zona no puede ser mayor a 50 caracteres."
		}]
	});

	$("#txtZona_Codigo").focus();
	$("#txtZona_Descripcion").dxTextBox({
	    tabIndex: 23101321,
        label: "Descripción",
		name: "controlDescripcion",
		onValueChanged: function (data) {
		    Datos_Zona_StrDescripcion = data.value;

		    // Validar campo vacío
		    if (Datos_Zona_StrDescripcion == '' || Datos_Zona_StrDescripcion == null || Datos_Zona_StrDescripcion.length > 50) {
		        $('#txtZona_Descripcion').dxTextBox({}).dxValidator({
		            validationGroup: ValidarGestionZonas,
		            //VERIFICAR LAS VALIDACIONES DEL CAMPO
		            validationRules: [
                    {
                        type: 'required',
                        message: 'Debe indicar la descripción de el Zona.'
                    },
                    {
                        type: 'stringLength',
                        max: 50,
                        min: 1,
                        message: 'La descripción de el Zona no puede ser mayor a 50 caracteres.'
                    }
		            ]
		        });
		    }
		}
	}).dxValidator({
		validationGroup: ValidarGestionZonas,
		validationRules: [{
			type: "required",
			message: "Debe indicar la descripción de el Zona."
		}, {
			type: "stringLength",
			max: 50,
			min: 0,
			message: "La descripción de el Zona no puede ser mayor a 50 caracteres."
		}]
	});

	//Botón guardar
	$("#BtnActualizarZona").dxButton({
		tabIndex: 23101322,
		icon: 'save',
		text: "Guardar",
		type: "default",
		validationGroup: ValidarGestionZonas,
		onClick: function (e) {

		    // Validar campo vacío
		    if (Datos_Zona_StrIdZona == '' || Datos_Zona_StrIdZona == null || Datos_Zona_StrIdZona.length > 50) {
		        $('#txtZona_Codigo').dxTextBox({}).dxValidator({
		            validationGroup: ValidarGestionZonas,
		            //VERIFICAR LAS VALIDACIONES DEL CAMPO
		            validationRules: [
                    {
                        type: 'required',
                        message: 'Debe Indicar el código de el Zona.'
                    },
                    {
                        type: 'stringLength',
                        max: 50,
                        min: 1,
                        message: 'El código de el Zona no puede ser mayor a 50 caracteres.'
                    }
		            ]
		        });
		    }

		    // Validar campo vacío
		    if (Datos_Zona_StrDescripcion == '' || Datos_Zona_StrDescripcion == null || Datos_Zona_StrDescripcion.length > 50) {
		        $('#txtZona_Descripcion').dxTextBox({}).dxValidator({
		            validationGroup: ValidarGestionZonas,
		            //VERIFICAR LAS VALIDACIONES DEL CAMPO
		            validationRules: [
                    {
                        type: 'required',
                        message: 'Debe indicar la descripción de el Zona.'
                    },
                    {
                        type: 'stringLength',
                        max: 50,
                        min: 1,
                        message: 'La descripción de el Zona no puede ser mayor a 50 caracteres.'
                    }
		            ]
		        });
		    }

			var result = e.validationGroup.validate();
			if (result.isValid) {
				GuardarZona();
			}
		}
	});

	// Botón Cancelar
	$("#BtnCancelarZona").dxButton({
		tabIndex: 4,
		icon: "close",
		text: "Cerrar",
		type: "normal",
		onClick: function (e) {
			ZonasIrAConsulta();
		}
	});

	//Guardar Zona
	function GuardarZona() {
		//Nuevo
		if (Proceso == "Nuevo") {
			var ObjZona = ({
				StrIdZona: Datos_Zona_StrIdZona,
				StrDescripcion: Datos_Zona_StrDescripcion,

			});

            var existe_zona = MaestroExiste(AlmacenZonas, "StrIdZona", "StrDescripcion", Datos_Zona_StrIdZona);

            if (!existe_zona) {
    			SrvZonas.Guardar(ObjZona).then(function (data) {

				    var NuevoZona = [{
				        StrIdZona: data.Datos.StrIdZona,
					    StrDescripcion: data.Datos.StrDescripcion,
				    }];

				    CodigoZonaGlobal = data.Datos.StrIdZona;
				    $rootScope.cargarZonas(NuevoZona);
				    FocoRegistro(data.Datos.StrIdZona);

				    ZonasIrAConsulta();
				    $("#PnlGestionZonas").hide();
				    //LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
                    DevExpress.ui.notify("Registro almacenado con éxito", 'success', 3000);

			    }, function (response) {
				    $('#txtZona_Codigo').focus();
			    });
            }
		}
		//Editar
		if (Proceso == "Editar") {

			var ObjZona = ({
				StrIdZona: Datos_Zona_StrIdZona,
				StrDescripcion: Datos_Zona_StrDescripcion,
			});

			SrvZonas.Editar(ObjZona, CodigoZonaGlobal).then(function (data) {

				var ZonaActualizado = {
					StrIdZona: Datos_Zona_StrIdZona,
					StrDescripcion: Datos_Zona_StrDescripcion,
				};

				//Si solo cambio datos de el Zona, entonces solo hacemos update
				AlmacenZonas.push([{
					type: "update",
					key: data.Datos.StrIdZona,
					data: ZonaActualizado
				}]);

				limpiarZona();
				FocoRegistro(data.Datos.StrIdZona);

				ZonasIrAConsulta();
				$("#PnlGestionZonas").hide();
				//LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
                DevExpress.ui.notify("Registro actualizado con éxito", 'success', 3000);

			}, function (response) {
				$('#txtZona_Codigo').focus();
			});
		}

	}


	function FocoRegistro(registro) {
		setTimeout(function () {
			$("#gridZonas").dxDataGrid({ focusedRowKey: registro });
		}, 500);
	}

	//Nuevo
	$rootScope.nuevoZona = function () {
		limpiarZona();
		Proceso = "Nuevo";
		$('input[accesskey="StrIdZona"]').attr('id', 'txtZona_Codigofocus');
		setTimeout(function () {
			$('#txtZona_Codigofocus').focus();
		}, 500);
	}

	//Editar
	$rootScope.editarZona = function (data, solo_ver) {

	    //Se agrega este proceso para validar si el usuario le dio ver o editar
	    if (solo_ver == undefined) {
	        solo_ver = false;
	    }

		CodigoZonaGlobal = data.Zona;
		Set_Zonas_StrIdZona(data.StrIdZona, solo_ver);
		Set_Zonas_StrDescripcion(data.StrDescripcion, solo_ver);
		Proceso = "Editar";
		//Deshabilitamos el control de cogido
		$("#txtZona_Codigo").dxTextBox({ disabled: true });
		$("#BtnActualizarZona").dxButton({
		    visible: !solo_ver//Se agrega este proceso para validar si el usuario le dio ver o editar
		});
		setTimeout(function () {
			//Enviamos el foco a la descripción del registro
			$('input[name="controlDescripcion"]').focus();
		}, 500);
	}

	//Limpia la pantalla para crear nuevo registro
	limpiarZona = function () {
	    Set_Zonas_StrIdZona('', false);
	    Set_Zonas_StrDescripcion('', false);
		Proceso = "Nuevo";
		$('.validation-summary-errors').remove();
		$("#BtnActualizarZona").dxButton({
		    visible: true//Se agrega este proceso para validar si el usuario le dio ver o editar
		});
	}



	document.addEventListener('keyup', function (evt) {
		//Validamos tecla F2 para actualizar
		if (evt.key == 'F2' && Editar == "visibility") {
			//Validamos si la clave primaria del maestro esta llena
			if (CodigoZonaGlobal != undefined && CodigoZonaGlobal != "") {
				AlmacenZonas.byKey(CodigoZonaGlobal)
					.done(function (data) {
						ZonasIrAGestion();
						$rootScope.editarZona(data);
					})
					.fail(function (error) {
						console.log(error);
					});
			}
		}

	});


});

// Funciones para asignar valores a los campos
function Set_Zonas_StrIdZona(StrIdZona_Zonas, deshabilitado) {
    $('#txtZona_Codigo').dxTextBox({ value: StrIdZona_Zonas, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Zonas_StrDescripcion(StrDescripcion_Zonas, deshabilitado) {
    $('#txtZona_Descripcion').dxTextBox({ value: StrDescripcion_Zonas, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

//Gestionar consulta y edición
function ZonasIrAConsulta() {
	$("#PnlGridZonas").show();
	$("#PnlGestionZonas").hide();
}

function ZonasIrAGestion() {
	$("#PnlGridZonas").hide();
	$("#PnlGestionZonas").show();
}
