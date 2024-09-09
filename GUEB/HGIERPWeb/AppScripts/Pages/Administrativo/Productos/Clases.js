Clases_Storage = [];
AlmacenClases = new DevExpress.data.ArrayStore({
	key: "StrIdClase",
	data: Clases_Storage
});
//Cotrolador de Consulta de Grid
app.controller('ConsultaClasesController', function ConsultaClasesController($scope, $rootScope, $location, SrvClases, SrvComboTabla, SrvConceptosPago) {

	var lista_conceptos;

	SrvConceptosPago.ObtenerSinPermiso().then(function (Datos) {
		lista_conceptos = Datos;
		ObtenerClases();
	});

	function ObtenerClases() {
		Clases_Storage = [];

		SrvClases.Obtener().then(function (response) {

			Eliminar = response.Eliminar;
			Agregar = response.Ingresar;
			Editar = response.Editar
			AlmacenClases = new DevExpress.data.ArrayStore({
				key: "StrIdClase",
				data: response.Datos,
				onPush: function (changes) {
					$("#gridClases").dxDataGrid("instance").refresh();
				},
			});

			//Cargar Grid
			$("#gridClases").dxDataGrid({
				dataSource: {
					store: AlmacenClases,
					reshapeOnPush: true,
					pushAggregationTimeout: 100,
				},
				"export": {
					enabled: true,
					fileName: "Clases",
					id: "BtnExportar",
					allowExportSelectedData: false, texts: { exportAll: "Exportar a Excel" }
				},
				rowAlternationEnabled: true,
				showRowLines: true,
				showColumnLines: true,
				showBorders: true,
				focusedRowEnabled: true,
				key: ["StrIdClase"],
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
					$("#gridClases").dxDataGrid({
						onToolbarPreparing: function (e) {
							e.toolbarOptions.items.unshift({

								location: "after",
								widget: "dxButton",
								options: {
									icon: "refresh", elementAttr: { title: "Actualizar" },
									onClick: function () {
										ObtenerClases();
									}
								}
							}, {
								location: "after",
								widget: "dxButton",
								visible: Agregar,
								options: {
									icon: "add", elementAttr: { title: "Nuevo" },
									onClick: function () {
										ClasesIrAGestion();
										$rootScope.nuevoClase();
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
								ObtenerClases();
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
                    			ClasesIrAGestion();
                    			$rootScope.nuevoClase();
                    		}
                    	}
                    })
				},
				onFocusedRowChanged: function (e) {
					try {
						CodigoClaseGlobal = e.row.key;
					} catch (e) {
						$("#gridClases").dxDataGrid("instance").refresh();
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
                                            ClasesIrAGestion();
                                            var data = {
                                                StrIdClase: options.data.StrIdClase,
                                                StrDescripcion: options.data.StrDescripcion,
                                                StrConcepto: options.data.StrConcepto,
                                                StrCuentaPCGA: options.data.StrCuentaPCGA,
                                                IntTipo: options.data.IntTipo,
                                                StrIdBanco: options.data.StrIdBanco,
                                                StrIdBancoTCredito: options.data.StrIdBancoTCredito
                                            };
                                            $rootScope.editarClase(data, true);
                                        }
                                    }).removeClass("dx-button dx-button-normal dx-widget")
                            )
                            .append(
                                $("<a style='display: inline-block; scale: 1.2; padding: 0px 10px 0px 0px; text-decoration: none;  margin-right:10px; visibility:" + Editar + " '  title='Editar' class='dx-link dx-link-edit dx-icon-edit' ></a>&nbsp;&nbsp; ").dxButton({
                                	elementAttr: { title: "Editar" },
                                	onClick: function () {
                                		ClasesIrAGestion();
                                		var data =
                                        {
                                        	StrIdClase: options.data.StrIdClase,
                                        	StrDescripcion: options.data.StrDescripcion,
                                        	StrConcepto: options.data.StrConcepto,
                                        	StrCuentaPCGA: options.data.StrCuentaPCGA,
                                        	IntTipo: options.data.IntTipo,
                                        	StrIdBanco: options.data.StrIdBanco,
                                        	StrIdBancoTCredito: options.data.StrIdBancoTCredito,
                                        	IdSeguridad: options.data.IdSeguridad

                                        };
                                		$rootScope.editarClase(data);
                                	}
                                }).removeClass("dx-button dx-button-normal dx-widget")
                        )
                        .append(
                                $("<a style='color:red; scale: 1.2; display: inline-block; text-decoration: none; visibility:" + Eliminar + "' class='dx-link dx-link-delete dx-icon-trash'></a>&nbsp;&nbsp;").dxButton({
                                	elementAttr: { title: "Eliminar" },
                                	onClick: function () {
                                		LoadSwalConfirm('error', 'Eliminar', '¿Desea eliminar el registro ' + options.data.StrIdClase + '?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.EliminarClase, options.data.StrIdClase);
                                	}
                                }).removeClass("dx-button dx-button-normal dx-widget")
                        )
                            .append($(""))
                            .appendTo(container);
                	}
                },
                {
                	caption: "Código",
                	dataField: "StrIdClase",
                	dataType: "string",
                	width: "20%",
                },
                {
                	caption: "Descripción",
                	dataField: "StrDescripcion",
                	dataType: "string",
                },
                {
                	caption: "Concepto",
                	dataField: "StrConcepto",
                	dataType: "String",
                	lookup: {
                	    dataSource: DevExpress.data.AspNet.createStore({
                	        key: 'StrIdConceptoPago',
                	        loadUrl: sessionStorage.getItem("RutaServicios") + '/api/ConceptosPago/ConsultarNew?valida_permiso=false',
                	        loadParams: { select: "['StrIdConceptoPago','StrDescripcion']" },
                	        onBeforeSend: function (method, ajaxOptions) {
                	            ajaxOptions.headers = {
                	                'Authorization': 'Bearer ' + sessionStorage.getItem("Token")
                	            };
                	        }
                	    }),
                	    valueExpr: 'StrIdConceptoPago',
                	    displayExpr: 'StrDescripcion'
                	}
                },
				{
				    caption: 'Tipo',
				    dataType: 'number',
				    dataField: 'IntTipo',
				    lookup: {
				        dataSource: listaTipos,
				        valueExpr: 'ID',
				        displayExpr: 'Descripcion'
				    }
				}
				]
			});

		});

	}

	function CargarClases(data) {
		if (data != "") {
			data.forEach(function (d) {
				Documentos = d;
				AlmacenClases.push([{ type: "insert", data: Documentos }]);
			});
		}
	}
	////**************************************************************************



	$scope.CodigoClase;
	//Consultar Clases
	$rootScope.ConsultarTipoClase = function (data) {
		Clases = data;
		$rootScope.cargarClases(Clases);
		$("#gridClases").dxDataGrid({
			dataSource: {
				store: AlmacenClases,
				reshapeOnPush: true
			}
		});
		$("#gridClases").dxDataGrid("instance").refresh();
	}

	//Eliminar Clase
	$rootScope.EliminarClase = function (Clase) {
		SrvClases.Eliminar(Clase).then(function (data) {
			AlmacenClases.push([{
				type: "remove",
				key: Clase
			}]);
			DevExpress.ui.notify("Registro eliminado con éxito", 'success', 3000);
		});
	}

	//Boton actualizar
	$("#BtnActualizarClase").dxButton({
		icon: "refresh", elementAttr: { title: "Actualizar" },
		onClick: function (e) {
			ObtenerClases();
		}
	});

	//Carga los Datos al array
	$rootScope.cargarClases = function (data) {
		if (data != "") {
			data.forEach(function (d) {
				Clases_Storage = d;
				AlmacenClases.push([{ type: "insert", data: Clases_Storage }]);
			});
		}
	}

});

//Controlador de gestión del Clase
app.controller('GestionClasesController', function GestionClasesController($scope, $rootScope, $location, SrvClases, SrvComboTabla, SrvListaGenerica, SrvDatosFijos) {
	var Datos_Clase_StrIdClase = "";
	var Datos_Clase_StrDescripcion = "";
	var Datos_Clase_StrConcepto = "";
	var Datos_Clase_StrCuentaPCGA = "";
	var Datos_Clase_IntTipo = 0;
	var Datos_Clase_StrIdBanco = "";
	var Datos_Clase_StrIdBancoTCredito = "";
	var Datos_Clase_IdSeguridad = "";


	var ValidarGestionClases = "ValidarGestionClases";
	$("#summary_Clases").dxValidationSummary(
	{
		validationGroup: ValidarGestionClases
	});

    // Código
	$("#txtStrIdClase").dxTextBox({
	    tabIndex: 23101130,
        label: "Código",
		accessKey: "StrIdClase",
		onValueChanged: function (data) {
		    Datos_Clase_StrIdClase = data.value;

		    // Validar campo vacío
		    if (Datos_Clase_StrIdClase == '' || Datos_Clase_StrIdClase == null || Datos_Clase_StrIdClase.length > 50) {
		        $('#txtStrIdClase').dxTextBox({}).dxValidator({
		            validationGroup: ValidarGestionClases,
		            //VERIFICAR LAS VALIDACIONES DEL CAMPO
		            validationRules: [
                    {
                        type: 'required',
                        message: 'Debe indicar el código de la Clase'
                    },
                    {
                        type: 'stringLength',
                        max: 50,
                        min: 1,
                        message: 'El código de la Clase no puede ser mayor a 50 caracteres'
                    }
		            ]
		        });
		    }
		},
		//onFocusOut: function (data) {
		//	if (Proceso == "Nuevo") {
		//		MaestroExiste(AlmacenClases, "StrIdClase", "StrDescripcion", data.component._changedValue);
		//	}
		//}
	}).dxValidator({
		validationGroup: ValidarGestionClases,
		validationRules: [{
			type: "required",
			message: "Debe indicar el código de la Clase"
		}, {
			type: "stringLength",
			max: 50,
			min: 1,
			message: "El código de la Clase no puede ser mayor a 50 caracteres"
		}]
	});

    // Descripción
	$("#txtClase_Descripcion").dxTextBox({
	    tabIndex: 23101131,
	    label: "Descripción",
		name: "controlDescripcion",
		onValueChanged: function (data) {
		    Datos_Clase_StrDescripcion = data.value;

		    // Validar campo vacío
		    if (Datos_Clase_StrDescripcion == '' || Datos_Clase_StrDescripcion == null || Datos_Clase_StrDescripcion.length > 50) {
		        $('#txtClase_Descripcion').dxTextBox({}).dxValidator({
		            validationGroup: ValidarGestionClases,
		            //VERIFICAR LAS VALIDACIONES DEL CAMPO
		            validationRules: [
                    {
                        type: 'required',
                        message: 'Debe indicar la descripción de la Clase'
                    },
                    {
                        type: 'stringLength',
                        max: 50,
                        min: 1,
                        message: 'La descripción de la Clase no puede ser mayor a 50 caracteres'
                    }
		            ]
		        });
		    }
		}
	}).dxValidator({
		validationGroup: ValidarGestionClases,
		validationRules: [{
			type: "required",
			message: "Debe indicar la descripción de la Clase"
		}, {
			type: "stringLength",
			max: 50,
			min: 0,
			message: "La descripción de la Clase no puede ser mayor a 50 caracteres"
		}]
	});

	CargarListaLookup("/api/ConceptosPago/ConsultarNew?valida_permiso=false", "txtClases_StrConcepto", "", "StrIdConceptoPago", "StrDescripcion", 23101132);
	$("#txtClases_StrConcepto").dxLookup({
	    label: "Concepto",
	    displayExpr: "StrDescripcion",
	    accessKey: "txtClases_StrConcepto",
	    placeholder: '',
	    dropDownOptions: {
	        hideOnOutsideClick: true,
	        showTitle: true,
	    },
	    onValueChanged: function (data) {
	        Datos_Clase_StrConcepto = data.value;

	        if (Datos_Clase_StrConcepto == '' || Datos_Clase_StrConcepto == null) {
	            $('#txtClases_StrConcepto').dxLookup({}).dxValidator({
	                validationGroup: ValidarGestionClases
	            });
	        }
	    },
	    onClosed: function (data) {
	        envia_foco_al_siguiente_campo(23101132);
	    },
	});

	// Cuenta
	SrvListaGenerica.ObtenerFiltro({
		Titulo: "Cuentas",
		Nombre: 'txtMaestroClases_Cuenta',
		urlapi: '/api/PlanContable/ConsultarNew?valida_permiso=false',
		ValidarVacio: true,
		//index: 23101133,
		LargoCodigo: 4,
		LargoTexto: 8,
		Campo_Codigo: "StrIdCuenta",
		Campo_Descripcion: "StrDescripcion",
		//Grupo_Validacion: "ValidarGestionClases"
	}).then(function (Datos) {
		$scope.txtMaestroClases_Cuenta = Datos;
	});

	// Banco
	SrvListaGenerica.ObtenerFiltro({
		Titulo: "Bancos",
		Nombre: 'txtMaestroClases_Banco',
		urlapi: 'api/Bancos/ConsultarNew?valida_permiso=false',
		ValidarVacio: true,
		//index: 23101134,
		LargoCodigo: 4,
		LargoTexto: 8,
		Campo_Codigo: "StrIdBanco",
		Campo_Descripcion: "StrDescripcion",
		//Grupo_Validacion: "ValidarGestionClases"
	}).then(function (Datos) {
		$scope.txtMaestroClases_Banco = Datos;
	});

	// Banco TCredito
	SrvListaGenerica.ObtenerFiltro({
		Titulo: "Banco TCredito",
		Nombre: 'txtMaestroClases_BancoTCredito',
		urlapi: '/api/Bancos/ConsultarNew?valida_permiso=false',
		ValidarVacio: true,
		//index: 23101135,
		LargoCodigo: 4,
		LargoTexto: 8,
		Campo_Codigo: "StrIdBanco",
		Campo_Descripcion: "StrDescripcion",
		//Grupo_Validacion: "ValidarGestionClases"
	}).then(function (Datos) {
		$scope.txtMaestroClases_BancoTCredito = Datos;
	});

    //Tipo
	//SrvDatosFijos.ConsultarTipoClase().then(function (Datos) {
	//	//Datos_Clase_IntTipo = Datos;
	//	$("#txtClase_Tipo").dxSelectBox({
	//	    tabIndex: 23101133,
	//	    dataSource: Datos,
	//	    accessKey: "txtClase_Tipo",
	//		displayExpr: "Descripcion",
	//		valueExpr: "Codigo",
	//		value: 0,
	//		searchEnabled: true,
	//		onValueChanged: function (data) {
	//		    Datos_Clase_IntTipo = data.value;
	//		},
	//		onClosed: function (data) {
	//		    setTimeout(function () { $('#BtnActualizarClases').focus(); }, 100);
	//		},
	//	});
	//});

    CargarListaLookup("", "txtClases_IntTipo", "", "ID", "Descripcion");
	$('#txtClases_IntTipo').dxLookup({
	    dropDownOptions: {
	        showTitle: false,
	    },
	    items: listaTipos,
	    placeholder: '[Vacío]',
	    valueExpr: 'ID',
	    displayExpr: 'Descripcion',
	    tabIndex: 23101133,
	    label: "Tipo",
	    onValueChanged: function (data) {
	        // Obtener valor campo
	        Datos_Clase_IntTipo = data.value;
	        // Validar campo vacío
	        if (Datos_Clase_IntTipo == '' || Datos_Clase_IntTipo == null) {
	            $('#txtClases_IntTipo').dxLookup({}).dxValidator({
	                validationGroup: ValidarGestionClases,
	                //VERIFICAR LAS VALIDACIONES DEL CAMPO
	                validationRules: [
                    {
                        type: 'required',
                        message: 'Tipo requerido.'
                    },
	                ]
	            });
	        }
	    },
	    onClosed: function (data) {
            envia_foco_al_siguiente_campo(23101133);
	    },
	}).dxValidator({
	    validationGroup: ValidarGestionClases,
	    validationRules: [
        {
            type: 'required',
            message: 'Tipo requerido.'
        },
	    ]
	});

	//Botón guardar
	$("#BtnActualizarClases").dxButton({
	    tabIndex: 23101134,
		icon: 'save',
		text: "Guardar",
		type: "default",
		validationGroup: ValidarGestionClases,
		onClick: function (e) {

		    // Validar campo vacío
		    if (Datos_Clase_StrIdClase == '' || Datos_Clase_StrIdClase == null || Datos_Clase_StrIdClase.length > 50) {
		        $('#txtStrIdClase').dxTextBox({}).dxValidator({
		            validationGroup: ValidarGestionClases,
		            //VERIFICAR LAS VALIDACIONES DEL CAMPO
		            validationRules: [
                    {
                        type: 'required',
                        message: 'Debe indicar el código de la Clase'
                    },
                    {
                        type: 'stringLength',
                        max: 50,
                        min: 1,
                        message: 'El código de la Clase no puede ser mayor a 50 caracteres'
                    }
		            ]
		        });
		    }

		    // Validar campo vacío
		    if (Datos_Clase_StrDescripcion == '' || Datos_Clase_StrDescripcion == null || Datos_Clase_StrDescripcion.length > 50) {
		        $('#txtClase_Descripcion').dxTextBox({}).dxValidator({
		            validationGroup: ValidarGestionClases,
		            //VERIFICAR LAS VALIDACIONES DEL CAMPO
		            validationRules: [
                    {
                        type: 'required',
                        message: 'Debe indicar la descripción de la Clase'
                    },
                    {
                        type: 'stringLength',
                        max: 50,
                        min: 1,
                        message: 'La descripción de la Clase no puede ser mayor a 50 caracteres'
                    }
		            ]
		        });
		    }

		    // Validar campo vacío
		    if (Datos_Clase_IntTipo == '' || Datos_Clase_IntTipo == null) {
		        $('#txtClases_IntTipo').dxLookup({}).dxValidator({
		            validationGroup: ValidarGestionClases,
		            //VERIFICAR LAS VALIDACIONES DEL CAMPO
		            validationRules: [
                    {
                        type: 'required',
                        message: 'Tipo requerido.'
                    },
		            ]
		        });
		    }

			var result = e.validationGroup.validate();
			if (result.isValid) {
				GuardarClase();
			}
		}
	});

	$("#BtnCancelarClases").dxButton({
		tabIndex: 23101135,
		icon: "close",
		text: "Cerrar",
		type: "normal",
		onClick: function (e) {
			ClasesIrAConsulta();
		}
	});

	//Guardar Clase
	function GuardarClase() {
		//Nuevo
		if (Proceso == "Nuevo") {
			var ObjClase = ({

				StrIdClase: Datos_Clase_StrIdClase,
				StrDescripcion: Datos_Clase_StrDescripcion,
				StrConcepto: Datos_Clase_StrConcepto,
				StrCuentaPCGA: txt_hgi_txtMaestroClases_Cuenta,
				IntTipo: Datos_Clase_IntTipo,
				StrIdBanco: txt_hgi_txtMaestroClases_Banco,
				StrIdBancoTCredito: txt_hgi_txtMaestroClases_BancoTCredito,
				IdSeguridad: Datos_Clase_IdSeguridad
			});

			var existe_clase = MaestroExiste(AlmacenClases, "StrIdClase", "StrDescripcion", Datos_Clase_StrIdClase);

            if (!existe_clase) {
    			SrvClases.Guardar(ObjClase).then(function (data) {

				var nuevoClase = [{
				    StrIdClase: data.Datos.StrIdClase,
					StrDescripcion: data.Datos.StrDescripcion,
					StrConcepto: data.Datos.StrConcepto,
					StrCuentaPCGA: data.Datos.StrCuentaPCGA,
					IntTipo: data.Datos.IntTipo,
					StrIdBanco: data.Datos.StrIdBanco,
					StrIdBancoTCredito: data.Datos.StrIdBancoTCredito,
					IdSeguridad: data.Datos.IdSeguridad
				}];

				CodigoClaseGlobal = data.Datos.StrIdClase;
				$rootScope.cargarClases(nuevoClase);
				FocoRegistro(data.Datos.StrIdClase);
				$("#gridClases").dxDataGrid("instance").refresh();

				ClasesIrAConsulta();
				//LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
				DevExpress.ui.notify("Registro almacenado con éxito", 'success', 3000);

			    }, function (response) {
				    $('#txtStrIdClase').focus();
			    });
            }
		}
		//Editar
		if (Proceso == "Editar") {

			var ObjClase = ({
				StrIdClase: Datos_Clase_StrIdClase,
				StrDescripcion: Datos_Clase_StrDescripcion,
				StrConcepto: Datos_Clase_StrConcepto,
				StrCuentaPCGA: txt_hgi_txtMaestroClases_Cuenta,
				IntTipo: Datos_Clase_IntTipo,
				StrIdBanco: txt_hgi_txtMaestroClases_Banco,
				StrIdBancoTCredito: txt_hgi_txtMaestroClases_BancoTCredito,
				IdSeguridad: Datos_Clase_IdSeguridad
			});

            console.log(ObjClase)

			SrvClases.Editar(ObjClase, Datos_Clase_StrIdClase).then(function (data) {

				var ClaseActualizado = {
					StrIdClase: Datos_Clase_StrIdClase,
					StrDescripcion: Datos_Clase_StrDescripcion,
					StrConcepto: Datos_Clase_StrConcepto,
					StrCuentaPCGA: txt_hgi_txtMaestroClases_Cuenta,
					IntTipo: Datos_Clase_IntTipo,
					StrIdBanco: txt_hgi_txtMaestroClases_Banco,
					StrIdBancoTCredito: txt_hgi_txtMaestroClases_BancoTCredito,
					IdSeguridad: Datos_Clase_IdSeguridad
				};

				//Si solo cambio datos del Clase, entonces solo hacemos update
				AlmacenClases.push([{
					type: "update",
					key: data.Datos.StrIdClase,
					data: ClaseActualizado
				}]);

				limpiarClase();
				FocoRegistro(data.Datos.StrIdClase);

				ClasesIrAConsulta();
			    //LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
				DevExpress.ui.notify("Registro actualizado con éxito", 'success', 3000);

			}, function (response) {
				$('#txtStrIdClase').focus();
			});
		}
	}


	function FocoRegistro(registro) {
		setTimeout(function () {
			$("#gridClases").dxDataGrid({ focusedRowKey: registro });
		}, 500);
	}

	//Nuevo
	$rootScope.nuevoClase = function () {
		limpiarClase();
		Proceso = "Nuevo";
		$('input[accesskey="StrIdClase"]').attr('id', 'txtStrIdClasefocus');
		setTimeout(function () {
			$('#txtStrIdClasefocus').focus();
		}, 500);
	}

	//Editar
	$rootScope.editarClase = function (data, solo_ver) {

	    //Se agrega este proceso para validar si el usuario le dio ver o editar
	    if (solo_ver == undefined) {
	        solo_ver = false;
	    }

		CodigoClaseGlobal = data.Clase;
		Set_Clases_StrIdClase(data.StrIdClase, solo_ver);
		Set_Clases_StrDescripcion(data.StrDescripcion, solo_ver);
		Set_Clases_StrConcepto(data.StrConcepto, solo_ver);
		Set_Clases_IntTipo(data.IntTipo, solo_ver);
		Proceso = "Editar";
		//Deshabilitamos el control de cogido
		$("#txtStrIdClase").dxTextBox({ disabled: true });

		$("#BtnActualizarClases").dxButton({
		    visible: !solo_ver//Se agrega este proceso para validar si el usuario le dio ver o editar
		});

		setTimeout(function () {
			//Enviamos el foco a la descripción del registro
			$('input[name="controlDescripcion"]').focus();
		}, 500);
	}

	//Limpia la pantalla para crear nuevo registro
	limpiarClase = function () {
	    Set_Clases_StrIdClase('', false);
	    Set_Clases_StrDescripcion('', false);
	    Set_Clases_StrConcepto('', false);
	    Set_Clases_IntTipo('', false);


		Proceso = "Nuevo";
		$('.validation-summary-errors').remove();

		$("#BtnActualizarClases").dxButton({
		    visible: true//Se agrega este proceso para validar si el usuario le dio ver o editar
		});
	}

	document.addEventListener('keyup', function (evt) {
		//Validamos tecla F2 para actualizar
		if (evt.key == 'F2' && Editar == "visibility") {
			//Validamos si la clave primaria del maestro esta llena
			if (CodigoClaseGlobal != undefined && CodigoClaseGlobal != "") {
				AlmacenClases.byKey(CodigoClaseGlobal)
					.done(function (data) {
						ClasesIrAGestion();
						$rootScope.editarClase(data);
					}).fail(function (error) {
						console.log(error);
					});
			}
		}
	});



});

// Funciones para asignar valores a los campos
function Set_Clases_StrIdClase(StrIdClase_Clases, deshabilitado) {
    $('#txtStrIdClase').dxTextBox({ value: StrIdClase_Clases, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Clases_StrDescripcion(StrDescripcion_Clases, deshabilitado) {
    $('#txtClase_Descripcion').dxTextBox({ value: StrDescripcion_Clases, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Clases_StrConcepto(StrConcepto_Clases, deshabilitado) {
    $('#txtClases_StrConcepto').dxLookup({ value: StrConcepto_Clases, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Clases_IntTipo(IntTipo_Clases, deshabilitado) {
    $('#txtClases_IntTipo').dxLookup({ value: IntTipo_Clases, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

const listaTipos = [{
    ID: 0,
    Descripcion: 'Comunes',
}, {
    ID: 1,
    Descripcion: 'Causaciones',
}, {
    ID: 2   ,
    Descripcion: 'Productos',
}];

//Gestionar consulta y edición
function ClasesIrAConsulta() {
	$("#PnlGridClases").show();
	$("#PnlGestionClases").hide();
}

function ClasesIrAGestion() {
	$("#PnlGridClases").hide();
	$("#PnlGestionClases").show();
}
