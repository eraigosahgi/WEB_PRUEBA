Sucursales_Storage = [];
AlmacenSucursales = new DevExpress.data.ArrayStore({
	key: "StrIdSucursal",

	data: Sucursales_Storage
});
//Cotrolador de Consulta de Grid
app.controller('ConsultaSucursalesController', function ConsultaSucursalesController($scope, $rootScope, $location, SrvSucursales) {

	ObtenerSucursales();

	function ObtenerSucursales() {
		Sucursales_Storage = [];

		SrvSucursales.Obtener().then(function (response) {

			Eliminar = response.Eliminar;
			Agregar = response.Ingresar;
			Editar = response.Editar
			AlmacenSucursales = new DevExpress.data.ArrayStore({
				key: "StrIdSucursal",
				data: response.Datos,
				onPush: function (changes) {
					$("#gridSucursales").dxDataGrid("instance").refresh();
				},
			});

			//Cargar Grid
			$("#gridSucursales").dxDataGrid({
				dataSource: {
					store: AlmacenSucursales,
					reshapeOnPush: true,
					pushAggregationTimeout: 100,
				},
				"export": {
					enabled: true,
					fileName: "Sucursales",
					id: "BtnExportar",
					allowExportSelectedData: false, texts: { exportAll: "Exportar a Excel" }
				},
				rowAlternationEnabled: true,
				showRowLines: true,
				showColumnLines: true,
				showBorders: true,
				focusedRowEnabled: true,
				key: ["StrIdSucursal"],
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
					$("#gridSucursales").dxDataGrid({
						onToolbarPreparing: function (e) {
							e.toolbarOptions.items.unshift({
								location: "after",
								widget: "dxButton",
								options: {
									icon: "refresh", elementAttr: { title: "Actualizar" },
									onClick: function () {
										ObtenerSucursales();
									}
								}
							}, {
								location: "after",
								widget: "dxButton",
								visible: Agregar,
								options: {
									icon: "add", elementAttr: { title: "Nuevo" },
									onClick: function () {
										SucursalesIrAGestion();
										$rootScope.nuevoSucursal();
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
								ObtenerSucursales();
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
                    			SucursalesIrAGestion();
                    			$rootScope.nuevoSucursal();
                    		}
                    	}
                    })
				},
				onFocusedRowChanged: function (e) {
					try {
						CodigoSucursalGlobal = e.row.key;
					} catch (e) {
						$("#gridSucursales").dxDataGrid("instance").refresh();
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
                                            SucursalesIrAGestion();
                                            var data = {
                                                StrIdSucursal: options.data.StrIdSucursal,
                                                StrDescripcion: options.data.StrDescripcion,
                                                IntEstado: options.data.IntEstado,
                                            };
                                            $rootScope.editarSucursal(data, true);
                                        }
                                    }).removeClass("dx-button dx-button-normal dx-widget")
                            )
                            .append(
                                $("<a style='display: inline-block; scale: 1.2; padding: 0px 10px 0px 0px; text-decoration: none;  margin-right:10px; visibility:" + Editar + " '  title='Editar' class='dx-link dx-link-edit dx-icon-edit' ></a>&nbsp;&nbsp; ").dxButton({
                                	elementAttr: { title: "Editar" },
                                	onClick: function () {
                                		SucursalesIrAGestion();
                                		var data =
                                        {
                                        	StrIdSucursal: options.data.StrIdSucursal,
                                        	StrDescripcion: options.data.StrDescripcion,
                                        	IntEstado: options.data.IntEstado,

                                        };
                                		$rootScope.editarSucursal(data);
                                	}
                                }).removeClass("dx-button dx-button-normal dx-widget")
                        )
                        .append(
                                $("<a style='color:red; scale: 1.2; display: inline-block; text-decoration: none; visibility:" + Eliminar + "' class='dx-link dx-link-delete dx-icon-trash'></a>&nbsp;&nbsp;").dxButton({
                                	elementAttr: { title: "Eliminar" },
                                	onClick: function () {
                                		LoadSwalConfirm('error', 'Eliminar', '¿Desea eliminar el registro ' + options.data.StrIdSucursal + '?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.EliminarSucursal, options.data.StrIdSucursal);
                                	}
                                }).removeClass("dx-button dx-button-normal dx-widget")
                        ).append($("")).appendTo(container);
                	}
                },
                {
                	caption: "Código",
                	dataField: "StrIdSucursal",
                	dataType: "string",
                	width: "33%",
                },
                {
                	dataField: "StrDescripcion",
                	caption: "Descripcion",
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

	function CargarSucursales(data) {
		if (data != "") {
			data.forEach(function (d) {
				Documentos = d;
				AlmacenSucursales.push([{ type: "insert", data: Documentos }]);
			});
		}
	}

	$scope.CodigoSucursal;
	//Consultar Sucursales
	$rootScope.consultarSucursales = function (data) {
		Sucursales = data;
		$rootScope.cargarSucursales(Sucursales);
		$("#gridSucursales").dxDataGrid({
			dataSource: {
				store: AlmacenSucursales,
				reshapeOnPush: true
			}
		});
		$("#gridSucursales").dxDataGrid("instance").refresh();

	}
	//Eliminar Sucursal
	$rootScope.EliminarSucursal = function (Sucursal) {
		SrvSucursales.Eliminar(Sucursal).then(function (data) {
			AlmacenSucursales.push([{
				type: "remove",
				key: Sucursal
			}]);
			DevExpress.ui.notify("Registro eliminado con éxito", 'success', 3000);
		});
	}
	//Boton actualizar
	$("#BtnActualizarSucursal").dxButton({
		icon: "refresh", elementAttr: { title: "Actualizar" },
		onClick: function (e) {
			ObtenerSucursales();
		}
	});

	//Carga los Datos al array
	$rootScope.cargarSucursales = function (data) {
		if (data != "") {
			data.forEach(function (d) {
				Sucursales_Storage = d;
				AlmacenSucursales.push([{ type: "insert", data: Sucursales_Storage }]);
			});
		}
	}

});

//Controlador de gestión de la Sucursal
app.controller('GestionSucursalesController', function GestionSucursalesController($scope, $rootScope, $location, SrvSucursales) {
	var Datos_Sucursal_StrIdSucursal;
	var Datos_Sucursal_StrDescripcion;
	var Datos_Sucursal_IntEstado;

	var ValidarGestionSucursales = "ValidarGestionSucursales";
	$("#summary_Sucursales").dxValidationSummary({ validationGroup: ValidarGestionSucursales });

	$("#txtStrIdSucursal").dxTextBox({
	    tabIndex: 23101360,
        label: "Código",
		accessKey: "StrIdSucursal",
		onValueChanged: function (data) {
		    Datos_Sucursal_StrIdSucursal = data.value;

		    // Validar campo vacío
		    if (Datos_Sucursal_StrIdSucursal == '' || Datos_Sucursal_StrIdSucursal == null || Datos_Sucursal_StrIdSucursal.length > 50) {
		        $('#txtStrIdSucursal').dxTextBox({}).dxValidator({
		            validationGroup: ValidarGestionSucursales,
		            //VERIFICAR LAS VALIDACIONES DEL CAMPO
		            validationRules: [
                    {
                        type: 'required',
                        message: 'Debe Indicar el código de la Sucursal.'
                    },
                    {
                        type: 'stringLength',
                        max: 50,
                        min: 1,
                        message: 'El código de la Sucursal no puede ser mayor a 50 caracteres.'
                    }
		            ]
		        });
		    }
		},
		//onFocusOut: function (data) {
		//	if (Proceso == "Nuevo") {
		//		MaestroExiste(AlmacenSucursales, "StrIdSucursal", "StrDescripcion", data.component._changedValue);
		//	}
		//}
	}).dxValidator({
		validationGroup: ValidarGestionSucursales,
		validationRules: [{
			type: "required",
			message: "Debe Indicar el código de la Sucursal."
		}, {
			type: "stringLength",
			max: 50,
			min: 1,
			message: "El código de la Sucursal no puede ser mayor a 50 caracteres."
		}]
	});

	$("#txtStrIdSucursal").focus();
	$("#txtSucursales_Descripcion").dxTextBox({
	    tabIndex: 23101361,
        label: "Descripción",
		name: "controlDescripcion",
		onValueChanged: function (data) {
		    Datos_Sucursal_StrDescripcion = data.value;

		    // Validar campo vacío
		    if (Datos_Sucursal_StrDescripcion == '' || Datos_Sucursal_StrDescripcion == null || Datos_Sucursal_StrDescripcion.length > 50) {
		        $('#txtSucursales_Descripcion').dxTextBox({}).dxValidator({
		            validationGroup: ValidarGestionSucursales,
		            //VERIFICAR LAS VALIDACIONES DEL CAMPO
		            validationRules: [
                    {
                        type: 'required',
                        message: 'Debe indicar la descripción de la Sucursal.'
                    },
                    {
                        type: 'stringLength',
                        max: 50,
                        min: 1,
                        message: 'La descripción de la Sucursal no puede ser mayor a 50 caracteres.'
                    }
		            ]
		        });
		    }
		}
	}).dxValidator({
		validationGroup: ValidarGestionSucursales,
		validationRules: [{
			type: "required",
			message: "Debe indicar la descripción de la Sucursal."
		}, {
			type: "stringLength",
			max: 50,
			min: 1,
			message: "La descripción de la Sucursal no puede ser mayor a 50 caracteres."
		}]
	});


	$("#txtSucursales_IntEstado").dxCheckBox({
		tabIndex: 23101362,
		text: 'Activo',
		onValueChanged: function (data) {
			if (data.value == true)
				data.value = 1;
			else
				data.value = 0;
			Datos_Sucursal_IntEstado = data.value;
		}
	});


	//Botón guardar
	$("#BtnActualizarSucursal").dxButton({
		tabIndex: 23101363,
		icon: 'save',
		text: "Guardar",
		type: "default",
		validationGroup: ValidarGestionSucursales,
		onClick: function (e) {

		    // Validar campo vacío
		    if (Datos_Sucursal_StrIdSucursal == '' || Datos_Sucursal_StrIdSucursal == null || Datos_Sucursal_StrIdSucursal.length > 50) {
		        $('#txtStrIdSucursal').dxTextBox({}).dxValidator({
		            validationGroup: ValidarGestionSucursales,
		            //VERIFICAR LAS VALIDACIONES DEL CAMPO
		            validationRules: [
                    {
                        type: 'required',
                        message: 'Debe Indicar el código de la Sucursal.'
                    },
                    {
                        type: 'stringLength',
                        max: 50,
                        min: 1,
                        message: 'El código de la Sucursal no puede ser mayor a 50 caracteres.'
                    }
		            ]
		        });
		    }

		    // Validar campo vacío
		    if (Datos_Sucursal_StrDescripcion == '' || Datos_Sucursal_StrDescripcion == null || Datos_Sucursal_StrDescripcion.length > 50) {
		        $('#txtSucursales_Descripcion').dxTextBox({}).dxValidator({
		            validationGroup: ValidarGestionSucursales,
		            //VERIFICAR LAS VALIDACIONES DEL CAMPO
		            validationRules: [
                    {
                        type: 'required',
                        message: 'Debe indicar la descripción de la Sucursal.'
                    },
                    {
                        type: 'stringLength',
                        max: 50,
                        min: 1,
                        message: 'La descripción de la Sucursal no puede ser mayor a 50 caracteres.'
                    }
		            ]
		        });
		    }

			var result = e.validationGroup.validate();
			if (result.isValid) {
				GuardarSucursal();
			}
		}
	});

	// Botón Cancelar
	$("#BtnCancelarSucursal").dxButton({
		tabIndex: 23101364,
		icon: "close",
		text: "Cerrar",
		type: "normal",
		onClick: function (e) {
			SucursalesIrAConsulta();
		}
	});

	//Guardar Sucursal
	function GuardarSucursal() {
		//Nuevo
		if (Proceso == "Nuevo") {
			var ObjSucursal = ({
				StrIdSucursal: Datos_Sucursal_StrIdSucursal,
				StrDescripcion: Datos_Sucursal_StrDescripcion,
				IntEstado: Datos_Sucursal_IntEstado,

			});

            var existe_sucursal = MaestroExiste(AlmacenSucursales, "StrIdSucursal", "StrDescripcion", Datos_Sucursal_StrIdSucursal);

            if (!existe_sucursal) {
    			SrvSucursales.Guardar(ObjSucursal).then(function (data) {

				    var NuevoSucursal = [{
					    StrIdSucursal: Datos_Sucursal_StrIdSucursal,
					    StrDescripcion: Datos_Sucursal_StrDescripcion,
					    IntEstado: Datos_Sucursal_IntEstado,

				    }];
				    CodigoSucursalGlobal = data.Datos.StrIdSucursal;
				    $rootScope.cargarSucursales(NuevoSucursal);
				    FocoRegistro(data.Datos.StrIdSucursal);

				    SucursalesIrAConsulta();
				    $("#PnlGestionSucursales").hide();
				    //LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
                    DevExpress.ui.notify("Registro almacenado con éxito", 'success', 3000);

			    }, function (response) {
				    $('#txtStrIdSucursal').focus();
			    });
            }
		}
		//Editar
		if (Proceso == "Editar") {

			var ObjSucursal = ({
				StrIdSucursal: Datos_Sucursal_StrIdSucursal,
				StrDescripcion: Datos_Sucursal_StrDescripcion,
				IntEstado: Datos_Sucursal_IntEstado,

			});

			SrvSucursales.Editar(ObjSucursal, CodigoSucursalGlobal).then(function (data) {

				var SucursalActualizado = {
					StrIdSucursal: Datos_Sucursal_StrIdSucursal,
					StrDescripcion: Datos_Sucursal_StrDescripcion,
					IntEstado: Datos_Sucursal_IntEstado,
				};

				//Si solo cambio datos de la Sucursal, entonces solo hacemos update
				AlmacenSucursales.push([{
					type: "update",
					key: data.Datos.StrIdSucursal,
					data: SucursalActualizado
				}]);

				limpiarSucursal();
				FocoRegistro(data.Datos.StrIdSucursal);

				SucursalesIrAConsulta();
				$("#PnlGestionSucursales").hide();
				//LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
                DevExpress.ui.notify("Registro actualizado con éxito", 'success', 3000);

			}, function (response) {
				$('#txtStrIdSucursal').focus();
			});
		}

	}


	function FocoRegistro(registro) {
		setTimeout(function () {
			$("#gridSucursales").dxDataGrid({ focusedRowKey: registro });
		}, 500);
	}

	//Nuevo
	$rootScope.nuevoSucursal = function () {
		limpiarSucursal();
		Proceso = "Nuevo";
		$('input[accesskey="StrIdSucursal"]').attr('id', 'txtStrIdSucursalfocus');
		setTimeout(function () {
			$('#txtStrIdSucursalfocus').focus();
		}, 500);
	}

	//Editar
	$rootScope.editarSucursal = function (data, solo_ver) {

	    //Se agrega este proceso para validar si el usuario le dio ver o editar
	    if (solo_ver == undefined) {
	        solo_ver = false;
	    }

		CodigoSucursalGlobal = data.StrIdSucursal;
		Set_Sucursales_StrIdSucursal(data.StrIdSucursal, solo_ver);
		Set_Sucursales_StrDescripcion(data.StrDescripcion, solo_ver);
		$("#txtSucursales_IntEstado").dxCheckBox({ value: data.IntEstado, disabled: solo_ver });
		Proceso = "Editar";
		//Deshabilitamos el control de cogido
		$("#txtStrIdSucursal").dxTextBox({ disabled: true });
		$("#BtnActualizarSucursal").dxButton({
		    visible: !solo_ver//Se agrega este proceso para validar si el usuario le dio ver o editar
		});
		setTimeout(function () {
			//Enviamos el foco a la descripción del registro
			$('input[name="controlDescripcion"]').focus();
		}, 500);
	}

	//Limpia la pantalla para crear nuevo registro
	limpiarSucursal = function () {
	    Set_Sucursales_StrIdSucursal('', false);
	    Set_Sucursales_StrDescripcion('', false);
		$("#txtSucursales_IntEstado").dxCheckBox({ value: false, disabled: false });
		Proceso = "Nuevo";
		$('.validation-summary-errors').remove();
		$("#BtnActualizarSucursal").dxButton({
		    visible: true//Se agrega este proceso para validar si el usuario le dio ver o editar
		});
	}



	document.addEventListener('keyup', function (evt) {
		//Validamos tecla F2 para actualizar
		if (evt.key == 'F2' && Editar == "visibility") {
			//Validamos si la clave primaria del maestro esta llena
			if (CodigoSucursalGlobal != undefined && CodigoSucursalGlobal != "") {
				AlmacenSucursales.byKey(CodigoSucursalGlobal)
					.done(function (data) {
						SucursalesIrAGestion();
						$rootScope.editarSucursal(data);
					}).fail(function (error) {
						console.log(error);
					});
			}
		}

	});



});

// Funciones para asignar valores a los campos
function Set_Sucursales_StrIdSucursal(StrIdSucursal_Sucursales, deshabilitado) {
    $('#txtStrIdSucursal').dxTextBox({ value: StrIdSucursal_Sucursales, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Sucursales_StrDescripcion(StrDescripcion_Sucursales, deshabilitado) {
    $('#txtSucursales_Descripcion').dxTextBox({ value: StrDescripcion_Sucursales, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

//Gestionar consulta y edición
function SucursalesIrAConsulta() {
	$("#PnlGridSucursales").show();
	$("#PnlGestionSucursales").hide();
}

function SucursalesIrAGestion() {
	$("#PnlGridSucursales").hide();
	$("#PnlGestionSucursales").show();
}
