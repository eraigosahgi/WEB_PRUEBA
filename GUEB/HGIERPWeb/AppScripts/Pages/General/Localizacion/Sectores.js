Sectores_Storage = [];
AlmacenSectores = new DevExpress.data.ArrayStore({
	key: "StrIdSector",

	data: Sectores_Storage
});
//Cotrolador de Consulta de Grid
app.controller('ConsultaSectoresController', function ConsultaSectoresController($scope, $rootScope, $location, SrvSectores) {

	ObtenerSectores();

	function ObtenerSectores() {
		Sectores_Storage = [];

		SrvSectores.Obtener().then(function (response) {

			Eliminar = response.Eliminar;
			Agregar = response.Ingresar;
			Editar = response.Editar
			AlmacenSectores = new DevExpress.data.ArrayStore({
				key: "StrIdSector",
				data: response.Datos,
				onPush: function (changes) {
					$("#gridSectores").dxDataGrid("instance").refresh();
				},
			});

			//Cargar Grid
			$("#gridSectores").dxDataGrid({
				dataSource: {
					store: AlmacenSectores,
					reshapeOnPush: true,
					pushAggregationTimeout: 100,
				},
				"export": {
					enabled: true,
					fileName: "Sectores",
					id: "BtnExportar",
					allowExportSelectedData: false, texts: { exportAll: "Exportar a Excel" }
				},
				rowAlternationEnabled: true,
				showRowLines: true,
				showColumnLines: true,
				showBorders: true,
				focusedRowEnabled: true,
				key: ["StrIdSector"],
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
					$("#gridSectores").dxDataGrid({
						onToolbarPreparing: function (e) {
							e.toolbarOptions.items.unshift({
								location: "after",
								widget: "dxButton",
								options: {
									icon: "refresh", elementAttr: { title: "Actualizar" },
									onClick: function () {
										ObtenerSectores();
									}
								}
							}, {
								location: "after",
								widget: "dxButton",
								visible: Agregar,
								options: {
									icon: "add", elementAttr: { title: "Nuevo" },
									onClick: function () {
										SectoresIrAGestion();
										$rootScope.nuevoSector();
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
								ObtenerSectores();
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
                    			SectoresIrAGestion();
                    			$rootScope.nuevoSector();
                    		}
                    	}
                    })
				},
				onFocusedRowChanged: function (e) {
					try {
						CodigoSectorGlobal = e.row.key;
					} catch (e) {
						$("#gridSectores").dxDataGrid("instance").refresh();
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
                                            SectoresIrAGestion();
                                            var data = {
                                                StrIdSector: options.data.StrIdSector,
                                                StrDescripcion: options.data.StrDescripcion,
                                            };
                                            $rootScope.editarSector(data, true);
                                        }
                                    }).removeClass("dx-button dx-button-normal dx-widget")
                            )
                            .append(
                                $("<a style='display: inline-block; scale: 1.2; padding: 0px 10px 0px 0px; text-decoration: none;  margin-right:10px; visibility:" + Editar + " '  title='Editar' class='dx-link dx-link-edit dx-icon-edit' ></a>&nbsp;&nbsp; ").dxButton({
                                	elementAttr: { title: "Editar" },
                                	onClick: function () {
                                		SectoresIrAGestion();
                                		var data =
                                        {
                                        	StrIdSector: options.data.StrIdSector,
                                        	StrDescripcion: options.data.StrDescripcion,

                                        };
                                		$rootScope.editarSector(data);
                                	}
                                }).removeClass("dx-button dx-button-normal dx-widget")
                        )
                        .append(
                                $("<a style='color:red; scale: 1.2; display: inline-block; text-decoration: none; visibility:" + Eliminar + "' class='dx-link dx-link-delete dx-icon-trash'></a>&nbsp;&nbsp;").dxButton({
                                	elementAttr: { title: "Eliminar" },
                                	onClick: function () {
                                		LoadSwalConfirm('error', 'Eliminar', '¿Desea eliminar el registro ' + options.data.StrIdSector + '?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.EliminarSector, options.data.StrIdSector);
                                	}
                                }).removeClass("dx-button dx-button-normal dx-widget")
                        ).append($("")).appendTo(container);
                	}
                },
                {
                	caption: "Código",
                	dataField: "StrIdSector",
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

	function CargarSectores(data) {
		if (data != "") {
			data.forEach(function (d) {
				Documentos = d;
				AlmacenSectores.push([{ type: "insert", data: Documentos }]);
			});
		}
	}

	$scope.CodigoSector;
	//Consultar Sectores
	$rootScope.consultarSectores = function (data) {
		Sectores = data;
		$rootScope.cargarSectores(Sectores);
		$("#gridSectores").dxDataGrid({
			dataSource: {
				store: AlmacenSectores,
				reshapeOnPush: true
			}
		});
		$("#gridSectores").dxDataGrid("instance").refresh();
	}

	//Eliminar Sector
	$rootScope.EliminarSector = function (Sector) {
		SrvSectores.Eliminar(Sector).then(function (data) {
			AlmacenSectores.push([{
				type: "remove",
				key: Sector
			}]);
			DevExpress.ui.notify("Registro eliminado con éxito", 'success', 3000);
		});
	}

	//Boton actualizar
	$("#BtnActualizarSector").dxButton({
		icon: "refresh", elementAttr: { title: "Actualizar" },
		onClick: function (e) {
			ObtenerSectores();
		}
	});

	//Carga los Datos al array
	$rootScope.cargarSectores = function (data) {
		if (data != "") {
			data.forEach(function (d) {
				Sectores_Storage = d;
				AlmacenSectores.push([{ type: "insert", data: Sectores_Storage }]);
			});
		}
	}

});

//Controlador de gestión de el Sector
app.controller('GestionSectoresController', function GestionSectoresController($scope, $rootScope, $location, SrvSectores) {
	var Datos_Sector_StrIdSector;
	var Datos_Sector_StrDescripcion;

	var ValidarGestionSectores = "ValidarGestionSectores";
	$("#summary_Sectores").dxValidationSummary({ validationGroup: ValidarGestionSectores });

	$("#txtSector_Codigo").dxTextBox({
	    tabIndex: 23101350,
        label: "Código",
		accessKey: "StrIdSector",
		onValueChanged: function (data) {
			Datos_Sector_StrIdSector = data.value;

            // Validar campo vacío
			if (Datos_Sector_StrIdSector == '' || Datos_Sector_StrIdSector == null || Datos_Sector_StrIdSector.length > 50) {
			    $('#txtSector_Codigo').dxTextBox({}).dxValidator({
			        validationGroup: ValidarGestionSectores,
		            //VERIFICAR LAS VALIDACIONES DEL CAMPO
		            validationRules: [
                    {
                        type: 'required',
                        message: 'Debe Indicar el código de el Sector.'
                    },
                    {
                        type: 'stringLength',
                        max: 50,
                        min: 1,
                        message: 'El código de el Sector no puede ser mayor a 50 caracteres.'
                    }
		            ]
		        });
		    }
		},
		//onFocusOut: function (data) {
		//	if (Proceso == "Nuevo") {
		//		MaestroExiste(AlmacenSectores, "StrIdSector", "StrDescripcion", data.component._changedValue);
		//	}
		//}
	}).dxValidator({
		validationGroup: ValidarGestionSectores,
		validationRules: [{
			type: "required",
			message: "Debe Indicar el código de el Sector."
		}, {
			type: "stringLength",
			max: 50,
			min: 1,
			message: "El código de el Sector no puede ser mayor a 50 caracteres."
		}]
	});

	$("#txtSector_Codigo").focus();
	$("#txtSector_Descripcion").dxTextBox({
	    tabIndex: 23101351,
        label: "Descripción",
		name: "controlDescripcion",
		onValueChanged: function (data) {
		    Datos_Sector_StrDescripcion = data.value;

		    // Validar campo vacío
		    if (Datos_Sector_StrDescripcion == '' || Datos_Sector_StrDescripcion == null || Datos_Sector_StrDescripcion.length > 50) {
		        $('#txtSector_Descripcion').dxTextBox({}).dxValidator({
		            validationGroup: ValidarGestionSectores,
		            //VERIFICAR LAS VALIDACIONES DEL CAMPO
		            validationRules: [
                    {
                        type: 'required',
                        message: 'Debe indicar la descripción de el Sector.'
                    },
                    {
                        type: 'stringLength',
                        max: 50,
                        min: 1,
                        message: 'La descripción de el Sector no puede ser mayor a 50 caracteres.'
                    }
		            ]
		        });
		    }
		}
	}).dxValidator({
		validationGroup: ValidarGestionSectores,
		validationRules: [{
			type: "required",
			message: "Debe indicar la descripción de el Sector."
		}, {
			type: "stringLength",
			max: 50,
			min: 0,
			message: "La descripción de el Sector no puede ser mayor a 50 caracteres."
		}]
	});

	//Botón guardar
	$("#BtnActualizarSector").dxButton({
		tabIndex: 23101352,
		icon: 'save',
		text: "Guardar",
		type: "default",
		validationGroup: ValidarGestionSectores,
		onClick: function (e) {

		    // Validar campo vacío
		    if (Datos_Sector_StrIdSector == '' || Datos_Sector_StrIdSector == null || Datos_Sector_StrIdSector.length > 50) {
		        $('#txtSector_Codigo').dxTextBox({}).dxValidator({
		            validationGroup: ValidarGestionSectores,
		            //VERIFICAR LAS VALIDACIONES DEL CAMPO
		            validationRules: [
                    {
                        type: 'required',
                        message: 'Debe Indicar el código de el Sector.'
                    },
                    {
                        type: 'stringLength',
                        max: 50,
                        min: 1,
                        message: 'El código de el Sector no puede ser mayor a 50 caracteres.'
                    }
		            ]
		        });
		    }

		    // Validar campo vacío
		    if (Datos_Sector_StrDescripcion == '' || Datos_Sector_StrDescripcion == null || Datos_Sector_StrDescripcion.length > 50) {
		        $('#txtSector_Descripcion').dxTextBox({}).dxValidator({
		            validationGroup: ValidarGestionSectores,
		            //VERIFICAR LAS VALIDACIONES DEL CAMPO
		            validationRules: [
                    {
                        type: 'required',
                        message: 'Debe indicar la descripción de el Sector.'
                    },
                    {
                        type: 'stringLength',
                        max: 50,
                        min: 1,
                        message: 'La descripción de el Sector no puede ser mayor a 50 caracteres.'
                    }
		            ]
		        });
		    }

			var result = e.validationGroup.validate();
			if (result.isValid) {
				GuardarSector();
			}
		}
	});

	// Botón Cancelar
	$("#BtnCancelarSector").dxButton({
		tabIndex: 4,
		icon: "close",
		text: "Cerrar",
		type: "normal",
		onClick: function (e) {
			SectoresIrAConsulta();
		}
	});

	//Guardar Sector
	function GuardarSector() {
		//Nuevo
		if (Proceso == "Nuevo") {
			var ObjSector = ({
				StrIdSector: Datos_Sector_StrIdSector,
				StrDescripcion: Datos_Sector_StrDescripcion,

			});

			var existe_sector = MaestroExiste(AlmacenSectores, "StrIdSector", "StrDescripcion", Datos_Sector_StrIdSector);

			if (!existe_sector) {
			    SrvSectores.Guardar(ObjSector).then(function (data) {

			        var NuevoSector = [{
			            StrIdSector: Datos_Sector_StrIdSector,
			            StrDescripcion: Datos_Sector_StrDescripcion,

			        }];

			        CodigoSectorGlobal = data.Datos.StrIdSector;
			        $rootScope.cargarSectores(NuevoSector);
			        FocoRegistro(data.Datos.StrIdSector);

			        SectoresIrAConsulta();
			        $("#PnlGestionSectores").hide();
			        //LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
			        DevExpress.ui.notify("Registro almacenado con éxito", 'success', 3000);

			    }, function (response) {
			        $('#txtSector_Codigo').focus();
			    });
			}
		}
		//Editar
		if (Proceso == "Editar") {

			var ObjSector = ({
				StrIdSector: Datos_Sector_StrIdSector,
				StrDescripcion: Datos_Sector_StrDescripcion,

			});

			SrvSectores.Editar(ObjSector, CodigoSectorGlobal).then(function (data) {

				var SectorActualizado = {
					StrIdSector: Datos_Sector_StrIdSector,
					StrDescripcion: Datos_Sector_StrDescripcion,
				};

				//Si solo cambio datos de el Sector, entonces solo hacemos update
				AlmacenSectores.push([{
					type: "update",
					key: data.Datos.StrIdSector,
					data: SectorActualizado
				}]);

				limpiarSector();
				FocoRegistro(data.Datos.StrIdSector);

				SectoresIrAConsulta();
				$("#PnlGestionSectores").hide();
				//LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
                DevExpress.ui.notify("Registro actualizado con éxito", 'success', 3000);

			}, function (response) {
				$('#txtSector_Codigo').focus();
			});
		}
	}


	function FocoRegistro(registro) {
		setTimeout(function () {
			$("#gridSectores").dxDataGrid({ focusedRowKey: registro });
		}, 500);
	}

	//Nuevo
	$rootScope.nuevoSector = function () {
		limpiarSector();
		Proceso = "Nuevo";
		$('input[accesskey="StrIdSector"]').attr('id', 'txtSector_Codigofocus');
		setTimeout(function () {
			$('#txtSector_Codigofocus').focus();
		}, 500);
	}

	//Editar
	$rootScope.editarSector = function (data, solo_ver) {

	    //Se agrega este proceso para validar si el usuario le dio ver o editar
	    if (solo_ver == undefined) {
	        solo_ver = false;
	    }

		CodigoSectorGlobal = data.Sector;
		Set_Sectores_StrIdSector(data.StrIdSector, solo_ver);
		Set_Sectores_StrDescripcion(data.StrDescripcion, solo_ver);
		Proceso = "Editar";
		//Deshabilitamos el control de cogido
		$("#txtSector_Codigo").dxTextBox({ disabled: true });
		$("#BtnActualizarSector").dxButton({
		    visible: !solo_ver//Se agrega este proceso para validar si el usuario le dio ver o editar
		});
		setTimeout(function () {
			//Enviamos el foco a la descripción del registro
			$('input[name="controlDescripcion"]').focus();
		}, 500);
	}

	//Limpia la pantalla para crear nuevo registro
	limpiarSector = function () {
	    Set_Sectores_StrIdSector('', false);
	    Set_Sectores_StrDescripcion('', false);
		Proceso = "Nuevo";
		$('.validation-summary-errors').remove();
		$("#BtnActualizarSector").dxButton({
		    visible: true//Se agrega este proceso para validar si el usuario le dio ver o editar
		});
	}

	document.addEventListener('keyup', function (evt) {
		//Validamos tecla F2 para actualizar
		if (evt.key == 'F2' && Editar == "visibility") {
			//Validamos si la clave primaria del maestro esta llena
			if (CodigoSectorGlobal != undefined && CodigoSectorGlobal != "") {
				AlmacenSectores.byKey(CodigoSectorGlobal)
					.done(function (data) {
						SectoresIrAGestion();
						$rootScope.editarSector(data);
					}).fail(function (error) {
						console.log(error);
					});
			}
		}

	});

});

// Funciones para asignar valores a los campos
function Set_Sectores_StrIdSector(StrIdSector_Sectores, deshabilitado) {
    $('#txtSector_Codigo').dxTextBox({ value: StrIdSector_Sectores, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Sectores_StrDescripcion(StrDescripcion_Sectores, deshabilitado) {
    $('#txtSector_Descripcion').dxTextBox({ value: StrDescripcion_Sectores, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

//Gestionar consulta y edición
function SectoresIrAConsulta() {
	$("#PnlGridSectores").show();
	$("#PnlGestionSectores").hide();
}

function SectoresIrAGestion() {
	$("#PnlGridSectores").hide();
	$("#PnlGestionSectores").show();
}
