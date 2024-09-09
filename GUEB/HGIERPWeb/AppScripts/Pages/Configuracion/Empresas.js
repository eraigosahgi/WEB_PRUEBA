
//DevExpress.localization.locale(navigator.language);

var Empresas = [];
var Agregar = false;
var Editar = false;
var Eliminar = false;
var CodigoEmpresaGlobal;

var GrupoValidarEmpresaGestion = "GrupoValidarEmpresaGestion";

Empresas_Storage = [];
AlmacenEmpresas = new DevExpress.data.ArrayStore({
	key: "IntIdEmpresa",
	data: Empresas_Storage
});

Terceros_Storage = [];
AlmacenTerceros = new DevExpress.data.ArrayStore({
	key: "IdSeguridad",
	data: Terceros_Storage
});


var Datos_Empresa_IntIdEmpresa,
	Datos_Empresa_StrEmpresa,
	Datos_Empresa_StrEAN,
	Datos_Empresa_StrFax,
	Datos_Empresa_StrMail,
	Datos_Empresa_StrNit,
	Datos_Empresa_StrSerialCloudServices,
	Datos_Empresa_StrSerialFacturaE,
	Datos_Empresa_StrTelefono,
	Datos_Empresa_StrWeb,
	Proceso = "Nuevo";





app.controller('ConsultaEmpresasController', function ConsultaEmpresasController($scope, $rootScope, $location, SrvEmpresas, SrvTerceros) {

	Maestro_Empresas_Obtener();

	function Maestro_Empresas_Obtener() {
		$("#gridEmpresas").dxDataGrid({});
		Empresas_Storage = [];
		AlmacenEmpresas = new DevExpress.data.ArrayStore({
			key: "IntIdEmpresa",
			data: Empresas_Storage,
			onPush: function (changes) {
				$("#gridEmpresas").dxDataGrid("instance").refresh();
			},
		});

		SrvEmpresas.Obtener().then(function (response) {
			$rootScope.consultarEmpresas(response);
			$rootScope.Edicion = response.Edicion;
			$rootScope.ValidaEdicionAplicativoEmpresa($rootScope.Edicion);
		});
	}


	$scope.CodigoEmpresa;
	//Consultar Empresas

	$rootScope.consultarEmpresas = function (data) {
        Edicion = data.Edicion;
		Agregar = data.Ingresar;
		Editar = data.Editar;
		Eliminar = data.Eliminar;
		data = data.Datos;
		Empresas = data;


		$rootScope.cargarEmpresas(Empresas);
		$("#gridEmpresas").dxDataGrid({
			dataSource: {
				store: AlmacenEmpresas,
				reshapeOnPush: true,
				pushAggregationTimeout: 100,
			},
			"export": {
				enabled: true,
				fileName: "Empresas",
				id: "BtnExportar",
				allowExportSelectedData: false, texts: { exportAll: "Exportar a Excel" }
			},
			rowAlternationEnabled: true,
			showRowLines: true,
			showColumnLines: true,
			showBorders: true,
			focusedRowEnabled: true,
			key: ["IntIdEmpresa"],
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
							Maestro_Empresas_Obtener();
						}
					}
				}, {
					location: "after",
					widget: "dxButton",
					visible: Edicion = (Edicion > 1) ? Agregar : false,
					options: {
						icon: "add", elementAttr: { title: "Nuevo" },
						onClick: function () {
							EmpresasIrAGestion();
							$rootScope.nuevaEmpresa();
						}
					}
				})
			},
			onFocusedRowChanged: function (e) {
				try {
					CodigoEmpresaGlobal = e.row.key;
				} catch (e) {
					$("#gridEmpresas").dxDataGrid("instance").refresh();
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
                                    $("<a style='color:#0f0f0f; scale: 1.2; padding: 0px 10px 0px 0px; display: inline-block; text-decoration: none;  margin-right:10px; visibility:visibility '  title='Ver' class='dx-link dx-link-edit dx-icon-info'></a>&nbsp;&nbsp; ").dxButton({
                                        elementAttr: { title: "Ver" },
                                        onClick: function () {
                                            EmpresasIrAGestion();
                                            var data = {
                                                IntIdEmpresa: options.data.IntIdEmpresa,
                                                StrEmpresa: options.data.StrEmpresa,
                                                StrTipoId: options.data.StrTipoId,
                                                StrNit: options.data.StrNit,
                                                StrDV: options.data.StrDV,
                                                StrDireccion: options.data.StrDireccion,
                                                StrTelefono: options.data.StrTelefono,
                                                IntTipoPersona: options.data.IntTipoPersona,
                                                StrFax: options.data.StrFax,
                                                StrWeb: options.data.StrWeb,
                                                StrMail: options.data.StrMail,
                                                StrEan: options.data.StrEan,
                                                StrActividad: options.data.StrActividad,
                                                StrSerialFacturaE: options.data.StrSerialFacturaE,
                                                StrSerialCloudServices: options.data.StrSerialCloudServices,
                                                IntRegimen: options.data.IntRegimen,
                                                IntResp05: options.data.IntResp05,
                                                IntResp07: options.data.IntResp07,
                                                IntResp09: options.data.IntResp09,
                                                IntGranContribuyente: options.data.IntGranContribuyente,
                                                IntAutoRetenedor: options.data.IntAutoRetenedor,
                                                IntResp35: options.data.IntResp35,
                                                Logo: options.data.Logo
                                            };
                                            $rootScope.editarEmpresa(data, true);
                                        }
                                    }).removeClass("dx-button dx-button-normal dx-widget")
                            )
						.append(
							$("<a style='display: inline-block; scale: 1.2; padding: 0px 10px 0px 0px; text-decoration: none;  margin-right:10px; visibility:" + Editar + " '  title='Editar' class='dx-link dx-link-edit dx-icon-edit' ></a>&nbsp;&nbsp; ").dxButton({
								elementAttr: { title: "Editar" },
								onClick: function () {
									EmpresasIrAGestion();
									$rootScope.editarEmpresa(options.data);
								}
							}).removeClass("dx-button dx-button-normal dx-widget")
					)
					.append(
							$("<a style='color:red; scale: 1.2; display: inline-block; text-decoration: none; visibility:" + Eliminar + "' class='dx-link dx-link-delete dx-icon-trash'></a>&nbsp;&nbsp;").dxButton({
								elementAttr: { title: "Eliminar" },
								onClick: function () {
									LoadSwalConfirm('error', 'Proceso', '¿Desea eliminar el registro ' + options.data.IntIdEmpresa + '?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.EliminarEmpresa, options.data.IntIdEmpresa);
								}
							}).removeClass("dx-button dx-button-normal dx-widget")
					).append($("")).appendTo(container);
				}
			},
			{
				caption: "Código",
				dataField: "IntIdEmpresa",
				dataType: "string"
			}, {
				caption: "Nombre",
				dataField: "StrEmpresa",
				dataType: "string"
			}, {
				caption: "Nit",
				dataField: "StrNit",
				dataType: "string"
			}, {
				caption: "Serial FE",
				dataField: "StrSerialFacturaE",
				dataType: "string"
			}, {
				caption: "SerialCloud",
				dataField: "StrSerialCloudServices",
				dataType: "string"
			}
			]
		});
	}

	//Eliminar Empresa
	$rootScope.EliminarEmpresa = function (Empresa) {
		SrvEmpresas.Eliminar(Empresa).then(function (data) {
			AlmacenEmpresas.push([{
				type: "remove",
				key: Empresa
			}]);
			DevExpress.ui.notify("Registro eliminado con éxito", 'success', 3000);
		});
	}

	//Carga los Datos al array
	$rootScope.cargarEmpresas = function (data) {
		if (data != "") {
			data.forEach(function (d) {
				Empresas_Storage = d;
				AlmacenEmpresas.push([{ type: "insert", data: Empresas_Storage }]);
			});
		}
	}


});


var Datos_Empresa_Codigo,
	Datos_Empresa_Descripcion,
	Datos_Empresa_Identificacion,
    Datos_Empresa_StrTipoId,
	Datos_Empresa_Dv,
	Datos_Empresa_Direccion,
	Datos_Empresa_StrTelefono,
    Datos_Empresa_IntTipoPersona,
	Datos_Empresa_Fax,
	Datos_Empresa_Web,
    Datos_Empresa_Ciudad,
	Datos_Empresa_Email,
	Datos_Empresa_Ean,
    Datos_Empresa_StrActividad,
	Datos_Empresa_SerialFE,
	Datos_Empresa_SerialCloud,
    Datos_Empresa_IntRegimen,
	Datos_Empresa_Resp05,
	Datos_Empresa_Resp07,
	Datos_Empresa_Resp09,
	Datos_Empresa_Resp13,
	Datos_Empresa_Resp15,
	Datos_Empresa_Resp35,
	Datos_Empresa_Apl1,
	Datos_Empresa_Apl2,
	Datos_Empresa_Apl3,
	Datos_Empresa_Apl4



app.controller('GestionEmpresasController', function GestionEmpresasController($scope, $rootScope, $location, SrvComboTabla, SrvListaGenerica, SrvEmpresas, SrvTerceros) {

	$scope.IdEmpresa = "";

	$("#summary_Empresas").dxValidationSummary({ validationGroup: GrupoValidarEmpresaGestion });

	$scope.Edicion;
	//Validar Edición
	$rootScope.ValidaEdicionAplicativoEmpresa = function (edicion) {

		$scope.Edicion = edicion;
		//Controlar Tab según la edición del aplicativo		
		switch (edicion) {
			case -1: //Happgi Lite
				break;

			case 1://Happgi Plus
				setTimeout(function () {

					if (sessionStorage.getItem("AplicacionCodigo") == 25) {

						$("#txtEmpresa_Resp35").dxCheckBox({ tabIndex: 23101512 });

						$('#txtEmpresa_Resp35').keydown(function (data) {
							if (data.keyCode == 13 || data.keyCode == 113) {
								CambiarTabEmpresas("Tercero");

							}
						});
						$("#BtnGuardarEmpresa").dxButton({ tabIndex: 23101513 });
					}
				}, 500);
				break;
			case 3:
			default:
		}
	}

    // Código 
	$("#txtEmpresa_Id").dxTextBox({
	    tabIndex: 23101511,
        label: "Código",
		name: "controlTxtEmpresa_Codigo",
		onValueChanged: function (data) {
		    Datos_Empresa_Codigo = data.value;

		    // Validar campo vacío
		    if (Datos_Empresa_Codigo == '' || Datos_Empresa_Codigo == null || Datos_Empresa_Codigo > 50) {
		        $('#txtEmpresa_Id').dxTextBox({}).dxValidator({
		            validationGroup: GrupoValidarEmpresaGestion,
		            //VERIFICAR LAS VALIDACIONES DEL CAMPO
		            validationRules: [
                    {
                        type: 'required',
                        message: 'El código es requerido.'
                    },
                    {
                        type: "pattern",
                        pattern: "^[0-9]+$",
                        message: "El código no debe contener letras ni caracteres especiales."
                    }
		            ]
		        });
		    }
		}
	}).dxValidator({
		validationGroup: GrupoValidarEmpresaGestion,
		validationRules: [{
			type: "required",
			message: "El código es requerido."
		}, {
			//Valida que el campo solo contenga números
			type: "pattern",
			pattern: "^[0-9]+$",
			message: "El código no debe contener letras ni caracteres especiales."
		}]
	});

    // Descripción
	$("#txtEmpresa_Descripcion").dxTextBox({
	    tabIndex: 23101512,
        label: "Descripción",
		name: "controlDescripcion",
		onValueChanged: function (data) {
			Datos_Empresa_Descripcion = data.value;
		}
	});

    $("#txtEmpresa_Tipo_Id").dxLookup({
        dropDownOptions: {
            showTitle: false,
        },
        items: listaTipoIDE,
        placeholder: '[Vacío]',
        valueExpr: 'ID',
        displayExpr: 'Descripcion',
        tabIndex: 23101513,
        label: "Tipo de identificación",
        accessKey: 'txtEmpresa_Tipo_Id',
        onValueChanged: function (e) {

            Datos_Empresa_StrTipoId = e.value;

            if (Datos_Empresa_StrTipoId == '' || Datos_Empresa_StrTipoId == null) {
                $('#txtEmpresa_Tipo_Id').dxLookup({}).dxValidator({
                    validationGroup: GrupoValidarEmpresaGestion
                });
            }
        },
        onClosed: function (data) {
            envia_foco_al_siguiente_campo(23101513);
        },
    }).dxValidator({
        validationGroup: GrupoValidarEmpresaGestion
    });
    
    // Número de identificación
	$("#txtEmpresa_Identificacion").dxTextBox({
	    tabIndex: 23101514,
        label: "Número de Identificación",
		name: "controltxtEmpresa_Identificacion",
		onValueChanged: function (data) {
			Datos_Empresa_Identificacion = data.value;
			if (Datos_Empresa_Identificacion != "" && Datos_Empresa_Identificacion != undefined) {
				CalcularDV();
			}
		}
	});

    // DV
	$("#txtEmpresa_Dv").dxTextBox({
	    //tabIndex: 23101515,
        label: "DV",
		disabled: true,
		name: "controltxtEmpresa_Dv",
		onValueChanged: function (data) {
			Datos_Empresa_Dv = data.value;
		}
	});

    // Dirección
	$("#txtEmpresa_Direccion").dxTextBox({
	    tabIndex: 23101515,
        label: "Dirección",
		name: "controltxtEmpresa_Direccion",
		onValueChanged: function (data) {
			Datos_Empresa_Direccion = data.value;
		}
	});

    // Teléfono
	$("#txtEmpresa_Telefono").dxTextBox({
	    tabIndex: 23101516,
        label: "Teléfono",
		name: "controltxtEmpresa_Telefono",
		onValueChanged: function (data) {
			Datos_Empresa_StrTelefono = data.value;
		}
	});

    $("#txtEmpresa_Tipo_Persona").dxLookup({
        dropDownOptions: {
            showTitle: false,
        },
        items: listaTipoPersonaE,
        placeholder: '[Vacío]',
        valueExpr: 'ID',
        displayExpr: 'Descripcion',
        tabIndex: 23101517,
        label: "Tipo de persona",
        //name: "controlTipoID",
        accessKey: 'txtEmpresa_Tipo_Persona',
        onValueChanged: function (e) {

            Datos_Empresa_IntTipoPersona = e.value;

            if (Datos_Empresa_IntTipoPersona == '' || Datos_Empresa_IntTipoPersona == null) {
                $('#txtEmpresa_Tipo_Persona').dxLookup({}).dxValidator({
                    validationGroup: GrupoValidarEmpresaGestion
                });
            }
        },
        onClosed: function (data) {
            envia_foco_al_siguiente_campo(23101517);
        },
    }).dxValidator({
        validationGroup: GrupoValidarEmpresaGestion
    });

    // Fax
	$("#txtEmpresa_Fax").dxTextBox({
	    tabIndex: 23101518,
        label: "Fax",
		name: "controltxtEmpresa_Fax",
		onValueChanged: function (data) {
			Datos_Empresa_Fax = data.value;
		}
	});

    // Sitio web
	$("#txtEmpresa_Web").dxTextBox({
	    tabIndex: 23101519,
        label: "Sitio Web",
		name: "controltxtEmpresa_Web",
		onValueChanged: function (data) {
			Datos_Empresa_StrWeb = data.value;
		}
	});

    CargarListaLookup("/api/Ciudades/ConsultarNew?valida_permiso=false", "txtEmpresa_Ciudad", "", "StrIdCiudad", "StrDescripcion");
    $("#txtEmpresa_Ciudad").dxLookup({
        tabIndex: 23101520,
        label: "Ciudad",
        accessKey: "txtEmpresa_Ciudad",
        placeholder: '',
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (data) {
            Datos_Empresa_Ciudad = data.value;

            ////Validar campo vacio
            //if (Datos_Empresa_Ciudad == '' || Datos_Empresa_Ciudad == null || Datos_Empresa_Ciudad > 50) {
            //    $('#txtEmpresa_Ciudad').dxLookup({}).dxValidator({
            //        validationGroup: GrupoValidarEmpresaGestion,
            //        validationRules: [{
            //            type: "required",
            //            message: "Ciudad requerida."
            //        }, {
            //            type: "stringLength",
            //            max: 50,
            //            min: 1,
            //            message: "Ciudad permite máximo 50 caracteres."
            //        }]
            //    });
            //}
        },
        onClosed: function (data) {
            envia_foco_al_siguiente_campo(23101520);
        },
    }).dxValidator({
        validationGroup: GrupoValidarEmpresaGestion,
        //validationRules: [{
        //    type: "required",
        //    message: "Ciudad requerida."
        //}, {
        //    type: "stringLength",
        //    max: 50,
        //    min: 1,
        //    message: "Ciudad permite máximo 50 caracteres."
        //}]
    });

    // Correo electrónico
	$("#txtEmpresa_Email").dxTextBox({
	    tabIndex: 23101521,
        label: "Correo Electrónico",
		name: "controltxtEmpresa_Email",
		onValueChanged: function (data) {
		    Datos_Empresa_Email = data.value;

		    //Validar campo vacio
		    if (Datos_Empresa_Email == '' || Datos_Empresa_Email == null || Datos_Empresa_Email > 50) {
		        $('#txtEmpresa_Email').dxTextBox({}).dxValidator({
		            validationGroup: GrupoValidarEmpresaGestion,
		            validationRules: [{
		                type: "required",
		                message: "El correo electrónico es requerido."
		            }, {
		                type: "stringLength",
		                max: 50,
		                min: 1,
		                message: "El correo electrónico permite máximo 50 caracteres."
		            }]
		        });
		    }
		}
	}).dxValidator({
		validationGroup: GrupoValidarEmpresaGestion,
		validationRules: [{
			type: "required",
			message: "El correo electrónico es requerido."
		}, {
		    type: "stringLength",
		    max: 50,
		    min: 1,
		    message: "El correo electrónico permite máximo 50 caracteres."
		}]
	});

    // EAN
	$("#txtEmpresa_Ean").dxTextBox({
	    tabIndex: 23101522,
        label: "EAN",
		name: "controltxtEmpresa_Ean",
		onValueChanged: function (data) {
			Datos_Empresa_Ean = data.value;
		}
	});

    CargarListaLookup("/api/ActividadesEconomicas/ConsultarNew?valida_permiso=false", "txtEmpresa_Actividad_Economica", "", "StrIdActividadEco", "StrDescripcion");
    $("#txtEmpresa_Actividad_Economica").dxLookup({
        tabIndex: 23101523,
        label: "Actividad Económica",
        accessKey: "txtEmpresa_Actividad_Economica",
        placeholder: '',
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (data) {
            Datos_Empresa_StrActividad = data.value;

            //Validar campo vacio
            if (Datos_Empresa_StrActividad == '' || Datos_Empresa_StrActividad == null || Datos_Empresa_StrActividad > 50) {
                $('#txtEmpresa_Actividad_Economica').dxLookup({}).dxValidator({
                    validationGroup: GrupoValidarEmpresaGestion,
                    validationRules: [{
                        type: "required",
                        message: "Actividad económica es requerida."
                    }, {
                        type: "stringLength",
                        max: 50,
                        min: 1,
                        message: "Actividad económica permite máximo 50 caracteres."
                    }]
                });
            }
        },
        onClosed: function (data) {
            envia_foco_al_siguiente_campo(23101523);
        },
    }).dxValidator({
        validationGroup: GrupoValidarEmpresaGestion,
        validationRules: [{
            type: "required",
            message: "Actividad económica es requerida."
        }, {
            type: "stringLength",
            max: 50,
            min: 1,
            message: "Actividad económica permite máximo 50 caracteres."
        }]
    });

    // Serial Factura Electrónica
	$("#txtEmpresa_Serial").dxTextBox({
	    tabIndex: 23101524,
        label: "Serial Factura Electrónica",
		name: "controltxtEmpresa_Serial",
		onValueChanged: function (data) {
			Datos_Empresa_SerialFE = data.value;
		}
	});

    // Serial Cloud
	$("#txtEmpresa_Serial_Cloud").dxTextBox({
	    tabIndex: 23101525,
        label: "Serial Cloud",
		name: "controltxtEmpresa_Serial_Cloud",
		onValueChanged: function (data) {
			Datos_Empresa_SerialCloud = data.value;
		}
	});

    CargarListaLookup("api/RegimenVentas/ConsultarNew?valida_permiso=false", "txtEmpresa_Regimen_Ventas", "", "IntIdRegimen", "StrDescripcion");
    $("#txtEmpresa_Regimen_Ventas").dxLookup({
        tabIndex: 23101526,
        label: "Régimen de Venta",
        accessKey: "txtEmpresa_Regimen_Ventas",
        placeholder: '',
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (data) {
            Datos_Empresa_IntRegimen = data.value;

            //Validar campo vacio
            if (Datos_Empresa_IntRegimen == '' || Datos_Empresa_IntRegimen == null || Datos_Empresa_IntRegimen > 50) {
                $('#txtEmpresa_Regimen_Ventas').dxLookup({}).dxValidator({
                    validationGroup: GrupoValidarEmpresaGestion
                });
            }
        },
        onClosed: function (data) {
            envia_foco_al_siguiente_campo(23101526);
        },
    }).dxValidator({
        validationGroup: GrupoValidarEmpresaGestion
    });

	$("#txtEmpresa_Resp05").dxCheckBox({
		tabIndex: 23101527,
		value: false,
		text: '05 - Impto. renta y compl. régimen ordinario',
		onValueChanged: function (data) {
			Datos_Empresa_Resp05 = (data.value) ? 1 : 0;
		}
	});

	$("#txtEmpresa_Resp07").dxCheckBox({
	    tabIndex: 23101528,
		value: false,
		text: '07 - Retención en la fuente a título de renta',
		onValueChanged: function (data) {
			Datos_Empresa_Resp07 = (data.value) ? 1 : 0;
		}
	});

	$("#txtEmpresa_Resp09").dxCheckBox({
	    tabIndex: 23101529,
		value: false,
		text: '09 - Retención en la fuente en el IVA',
		onValueChanged: function (data) {
			Datos_Empresa_Resp09 = (data.value) ? 1 : 0;
		}
	});

	$("#txtEmpresa_Resp13").dxCheckBox({
	    tabIndex: 23101530,
		value: false,
		text: '13 - Gran Contribuyente',
		onValueChanged: function (data) {
			Datos_Empresa_Resp13 = (data.value) ? 1 : 0;
		}
	});

	$("#txtEmpresa_Resp15").dxCheckBox({
	    tabIndex: 23101531,
		value: false,
		text: '15 - Auto Retenedor',
		onValueChanged: function (data) {
			Datos_Empresa_Resp15 = (data.value) ? 1 : 0;
		}
	});

	$("#txtEmpresa_Resp35").dxCheckBox({
		tabIndex: 23101532,
		value: false,
		text: '35 - Impuesto sobre la renta para la equidad CREE',
		onValueChanged: function (data) {
			Datos_Empresa_Resp35 = (data.value) ? 1 : 0;
		}
	});

	//Botoón guardar
	$("#BtnGuardarEmpresa").dxButton({
		tabIndex: 23101533,
		icon: 'save',
		text: "Guardar",
		type: "default",
		validationGroup: GrupoValidarEmpresaGestion,
		onClick: function (e) {

            // Validar campo vacío
		    if (Datos_Empresa_Codigo == '' || Datos_Empresa_Codigo == null || Datos_Empresa_Codigo > 50) {
		        $('#txtEmpresa_Id').dxTextBox({}).dxValidator({
		            validationGroup: GrupoValidarEmpresaGestion,
		            //VERIFICAR LAS VALIDACIONES DEL CAMPO
		            validationRules: [
                    {
                        type: 'required',
                        message: 'El código es requerido.'
                    },
                    {
                        type: "pattern",
                        pattern: "^[0-9]+$",
                        message: "El código no debe contener letras ni caracteres especiales."
                    }
		            ]
		        });
		    }

		    //Validar campo vacio
		    if (Datos_Empresa_Ciudad == '' || Datos_Empresa_Ciudad == null || Datos_Empresa_Ciudad > 50) {
		        $('#txtEmpresa_Ciudad').dxLookup({}).dxValidator({
		            validationGroup: GrupoValidarEmpresaGestion,
		            validationRules: [{
		                type: "required",
		                message: "Ciudad requerida."
		            }, {
		                type: "stringLength",
		                max: 50,
		                min: 1,
		                message: "Ciudad permite máximo 50 caracteres."
		            }]
		        });
		    }

		    //Validar campo vacio
		    if (Datos_Empresa_Email == '' || Datos_Empresa_Email == null || Datos_Empresa_Email > 50) {
		        $('#txtEmpresa_Email').dxTextBox({}).dxValidator({
		            validationGroup: GrupoValidarEmpresaGestion,
		            validationRules: [{
		                type: "required",
		                message: "El correo electrónico es requerido."
		            }, {
		                type: "stringLength",
		                max: 50,
		                min: 1,
		                message: "El correo electrónico permite máximo 50 caracteres."
		            }]
		        });
		    }

		    //Validar campo vacio
		    if (Datos_Empresa_StrActividad == '' || Datos_Empresa_StrActividad == null || Datos_Empresa_StrActividad > 50) {
		        $('#txtEmpresa_Actividad_Economica').dxLookup({}).dxValidator({
		            validationGroup: GrupoValidarEmpresaGestion,
		            validationRules: [{
		                type: "required",
		                message: "Actividad económica es requerida."
		            }, {
		                type: "stringLength",
		                max: 50,
		                min: 1,
		                message: "Actividad económica permite máximo 50 caracteres."
		            }]
		        });
		    }

			var result = e.validationGroup.validate();
			if (result.isValid) {

				if (sessionStorage.getItem("AplicacionCodigo") == 25) {
					$("#gridEmpresas_Terceros").dxDataGrid("instance").saveEditData();
				}
				GuardarEmpresa
				();
			}
		}
	});

	$("#BtnCancelarEmpresa").dxButton({
		icon: "close",
		text: "Cerrar",
		type: "normal",
		onClick: function (e) {
			EmpresasIrAConsulta();
		}
	});

	//Solo las pestañas General y Tercero se mostrará para Happgi Plus en el aplicativo de Happgi Nómina

	if (sessionStorage.getItem("AplicacionCodigo") == 23) {

		$("#tabs_empresas_General").hide();
		$("#tabs_empresas_Tercero").hide();
		$("#tabs_empresas_content_Tercero").hide();

	} else if (sessionStorage.getItem("AplicacionCodigo") == 24) {

		$("#tabs_empresas_General").hide();
		$("#tabs_empresas_Tercero").hide();
		$("#tabs_empresas_content_Tercero").hide();

	} else if (sessionStorage.getItem("AplicacionCodigo") == 25) {

		$("#tabs_empresas_General").show();
		$("#tabs_empresas_Tercero").show();
		$("#tabs_empresas_content_Tercero").show();

	}


	function CalcularDV() {
		SrvTerceros.ObtenerDv(Datos_Empresa_Identificacion).then(function (response) {
			$("#txtEmpresa_Dv").dxTextBox({
				value: response.dv
			});
		});
	}

	function GuardarEmpresa() {
		//Nuevo
		if (Proceso == "Nuevo") {

			var ObjEmpresa = ({
				IntApl1: 0,
				IntApl2: 0,
				IntApl3: 0,
				IntApl4: 0,
				IntAutoRetenedor: Datos_Empresa_Resp15,
				IntIdEmpresa: Datos_Empresa_Codigo,
				IntGranContribuyente: Datos_Empresa_Resp13,
				IntRegimen: Datos_Empresa_IntRegimen,
				IntResp05: Datos_Empresa_Resp05,
				IntResp07: Datos_Empresa_Resp07,
				IntResp09: Datos_Empresa_Resp09,
				IntResp35: Datos_Empresa_Resp35,
				IntTipoPersona: Datos_Empresa_IntTipoPersona,
				StrActividad: Datos_Empresa_StrActividad,
				StrCiudad: Datos_Empresa_Ciudad,
				StrDireccion: Datos_Empresa_Direccion,
				StrDV: Datos_Empresa_Dv,
				StrEan: Datos_Empresa_Ean,
				StrEmpresa: Datos_Empresa_Descripcion,
				StrFax: Datos_Empresa_Fax,
				StrMail: Datos_Empresa_Email,
				StrNit: Datos_Empresa_Identificacion,
				StrSerialCloudServices: Datos_Empresa_SerialCloud,
				StrSerialFacturaE: Datos_Empresa_SerialFE,
				StrTelefono: Datos_Empresa_StrTelefono,
				StrTipoId: Datos_Empresa_StrTipoId,
				StrWeb: Datos_Empresa_Web,
			});

			SrvEmpresas.Guardar(ObjEmpresa).then(function (data) {

				data = data.Datos;

				var NuevaEmpresa = [{
					IntIdEmpresa: data.IntIdEmpresa,
					StrEmpresa: data.StrEmpresa,
					StrNit: data.StrNit,
					StrSerialFacturaE: data.StrSerialFacturaE,
					StrSerialCloudServices: data.StrSerialCloudServices,

					IntAutoRetenedor: data.IntAutoRetenedor,
					IntGranContribuyente: data.IntGranContribuyente,
					IntRegimen: data.IntRegimen,
					IntResp05: data.IntResp05,
					IntResp07: data.IntResp07,
					IntResp09: data.IntResp09,
					IntResp35: data.IntResp35,
					IntTipoPersona: data.IntTipoPersona,
					StrActividad: data.StrActividad,
					StrCiudad: data.StrCiudad,
					StrDireccion: data.StrDireccion,
					StrDV: data.StrDV,
					StrEan: data.StrEan,
					StrFax: data.StrFax,
					StrMail: data.StrMail,
					StrTelefono: data.StrTelefono,
					StrTipoId: data.StrTipoId,
					StrWeb: data.StrWeb,
					IntApl1: data.IntApl1,
					IntApl2: data.IntApl2,
					IntApl3: data.IntApl3,
					IntApl4: data.IntApl4,
				}];
				CodigoEmpresaGlobal = data.IntIdEmpresa;
				$rootScope.cargarEmpresas(NuevaEmpresa);
				FocoRegistro(data.IntIdEmpresa);

				EmpresasIrAConsulta();
				LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
			}, function (response) {
				$('#txtEmpresa_Id').focus();
			});
		}
		//Editar
		if (Proceso == "Editar") {

			var ObjEmpresa = ({
				IntApl1: Datos_Empresa_Apl1,
				IntApl2: Datos_Empresa_Apl2,
				IntApl3: Datos_Empresa_Apl3,
				IntApl4: Datos_Empresa_Apl4,
				IntAutoRetenedor: Datos_Empresa_Resp15,
				IntIdEmpresa: Datos_Empresa_Codigo,
				IntGranContribuyente: Datos_Empresa_Resp13,
				IntRegimen: Datos_Empresa_IntRegimen,
				IntResp05: Datos_Empresa_Resp05,
				IntResp07: Datos_Empresa_Resp07,
				IntResp09: Datos_Empresa_Resp09,
				IntResp35: Datos_Empresa_Resp35,
				IntTipoPersona: Datos_Empresa_IntTipoPersona,
				StrActividad: Datos_Empresa_StrActividad,
				StrCiudad: Datos_Empresa_Ciudad,
				StrDireccion: Datos_Empresa_Direccion,
				StrDV: Datos_Empresa_Dv,
				StrEan: Datos_Empresa_Ean,
				StrEmpresa: Datos_Empresa_Descripcion,
				StrFax: Datos_Empresa_Fax,
				StrMail: Datos_Empresa_Email,
				StrNit: Datos_Empresa_Identificacion,
				StrSerialCloudServices: Datos_Empresa_SerialCloud,
				StrSerialFacturaE: Datos_Empresa_SerialFE,
				StrTelefono: Datos_Empresa_StrTelefono,
				StrTipoId: Datos_Empresa_StrTipoId,
				StrWeb: Datos_Empresa_Web,
			});

			SrvEmpresas.Editar(ObjEmpresa).then(function (data) {

				data = data.Datos;

				var EmpresaActualizada = {
					IntIdEmpresa: data.IntIdEmpresa,
					StrEmpresa: data.StrEmpresa,
					StrNit: data.StrNit,
					StrSerialFacturaE: data.StrSerialFacturaE,
					StrSerialCloudServices: data.StrSerialCloudServices,

					IntAutoRetenedor: data.IntAutoRetenedor,
					IntGranContribuyente: data.IntGranContribuyente,
					IntRegimen: data.IntRegimen,
					IntResp05: data.IntResp05,
					IntResp07: data.IntResp07,
					IntResp09: data.IntResp09,
					IntResp35: data.IntResp35,
					IntTipoPersona: data.IntTipoPersona,
					StrActividad: data.StrActividad,
					StrCiudad: data.StrCiudad,
					StrDireccion: data.StrDireccion,
					StrDV: data.StrDV,
					StrEan: data.StrEan,
					StrFax: data.StrFax,
					StrMail: data.StrMail,
					StrTelefono: data.StrTelefono,
					StrTipoId: data.StrTipoId,
					StrWeb: data.StrWeb,
					IntApl1: data.IntApl1,
					IntApl2: data.IntApl2,
					IntApl3: data.IntApl3,
					IntApl4: data.IntApl4,
				};

				//Validamos si cambio la clave primaria del Maestro
				if (data.IntIdEmpresa != CodigoEmpresaGlobal) {

					//Eliminamos la Unidad
					AlmacenEmpresas.push([{
						type: "remove",
						key: CodigoEmpresaGlobal
					}]);
					//Se carga nuevamente la Unidad					
					$rootScope.cargarEmpresas(EmpresaActualizada);
				} else {
					//Si solo cambio datos de la unidad, entonces solo hacemos update
					AlmacenEmpresas.push([{
						type: "update",
						key: CodigoEmpresaGlobal,
						data: EmpresaActualizada
					}]);
				}
				CodigoEmpresaGlobal = data.IntIdEmpresa;
				limpiarEmpresa();
				FocoRegistro(data.IntIdEmpresa);

				EmpresasIrAConsulta();
				LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
			}, function (response) {
				$('#txtEmpresa_Id').focus();
			});
		}
	}


	$rootScope.nuevaEmpresa = function () {
		limpiarEmpresa();
		Proceso = "Nuevo";
		$('#panel_imagen_empresa').hide();
		$('input[accesskey="IntIdEmpresa"]').attr('id', 'txtEmpresa_Id');
		setTimeout(function () {
		    $('#txtEmpresa_Id').focus();
		}, 500);

		if (sessionStorage.getItem("AplicacionCodigo") == 25) {

			$("#tabs_empresas_General").removeClass("active");
			$("#tabs_empresas_General").addClass("active");

			$("#tabs_empresas_Tercero").removeClass("active");
			$("#tabs_empresas_General").addClass("active");
			$("#tabs_empresas_General").click();

			$("#tabs_empresas_Tercero").hide();
		}
	}

	$rootScope.editarEmpresa = function (data, solo_ver) {

	    //Se agrega este proceso para validar si el usuario le dio ver o editar
	    if (solo_ver == undefined) {
	        solo_ver = false;
	    }
        
        if(solo_ver == true) {
            
            //Grid Terceros para Nómina y Happgi Plus
	        if (sessionStorage.getItem("AplicacionCodigo") == 25) {

		        //Definir variable para guardar el id de seguridad del tercero
		        var
                txt_id_seguridad_tercero = "",
                txt_tercero_Apellido1 = "",
                txt_tercero_Apellido2 = "",
                txt_tercero_Nombre1 = "",
                txt_tercero_Nombre2 = "",
                txt_tercero_NombreComercial = "",
                txt_tercero_EmailFE = "";

		        //Grid Terceros
		        ObtenerTerceros(true);


		        // Obtener información
		        function ObtenerTerceros(Datos_Empresa_Identificacion) {

			        Terceros_Storage = [];

			        SrvTerceros.ObtenerIdentificacion(Datos_Empresa_Identificacion).then(function (response) {

				        AlmacenTerceros = new DevExpress.data.ArrayStore({
					        key: "IdSeguridad",
					        data: response
				        });

				        try {
					        txt_id_seguridad_tercero = response[0].IdSeguridad;
					        txt_tercero_Apellido1 = response[0].StrApellido1;
					        txt_tercero_Apellido2 = response[0].StrApellido2;
					        txt_tercero_Nombre1 = response[0].StrNombre1;
					        txt_tercero_Nombre2 = response[0].StrNombre2;
					        txt_tercero_NombreComercial = response[0].StrNombreComercial;
					        txt_tercero_EmailFE = response[0].StrMailFE;
				        } catch (e) {

				        }

				        //Cargar Grid Terceros
				        $("#gridEmpresas_Terceros").dxDataGrid({
					        dataSource: response,
					        editing: {
						        mode: "row",
						        allowUpdating: false,
						        allowAdding: false,
						        allowDeleting: false,
						        useIcons: true,
						        "texts": {
							        addRow: "Agregar una fila",
							        cancelAllChanges: "Descartar cambios",
							        cancelRowChanges: "Cancelar",
							        confirmDeleteMessage: "¿Está seguro que quiere eliminar este registro?",
							        deleteRow: "Eliminar",
							        editRow: "Editar",
							        saveAllChanges: "Salvar cambios",
							        saveRowChanges: "Salvar",
							        undeleteRow: "Recuperar",
							        validationCancelChanges: "Cancelar cambios"

						        },

					        },
					        "export": {
						        enabled: true,
						        fileName: "Terceros",
						        id: "BtnExportar",
						        allowExportSelectedData: false, texts: { exportAll: "Exportar a Excel" }
					        },
					        rowAlternationEnabled: true,
					        showRowLines: true,
					        showColumnLines: true,
					        showBorders: true,
					        focusedRowEnabled: true,
					        keyExpr: "IdSeguridad",
					        filterRow: {
						        visible: true,
						        applyFilter: "auto"
					        },
					        headerFilter: {
						        visible: true
					        },
					        paging: {
						        pageSize: 10
					        },
					        pager: {
						        showPageSizeSelector: true,
						        allowedPageSizes: [10, 15, 20],
						        showInfo: true
					        },
					        // Insertar
					        onRowInserting: function (e) {
						        if (e.data.StrNombre2 == undefined) {
							        e.data.StrNombre2 = ""
						        }

						        if (e.data.StrApellido2 == undefined) {
							        e.data.StrApellido2 = ""
						        }
						        var ObjTerceros = ({
							        StrIdTercero: Datos_Empresa_Identificacion,
							        IntDv: Datos_Empresa_Dv,
							        IntIdentificacion: Datos_Empresa_Identificacion,
							        StrTelefono: Datos_Empresa_StrTelefono,
							        StrDireccion: Datos_Empresa_Direccion,
							        IntTipoPersona: Datos_Empresa_IntTipoPersona,
							        StrCiudad: Datos_Empresa_Ciudad,
							        StrApellido1: e.data.StrApellido1,
							        StrApellido2: e.data.StrApellido2,
							        StrNombre1: e.data.StrNombre1,
							        StrNombre2: e.data.StrNombre2,
							        StrNombreComercial: e.data.StrNombreComercial,
							        StrMailFE: e.data.StrMailFE,
							        ////////////////////////////
							        StrTipoId: Datos_Empresa_StrTipoId,
							        StrNombre: e.data.StrApellido1 + "   " + e.data.StrApellido2 + "   " + e.data.StrNombre1 + "   " + e.data.StrNombre2,
						        });

						        SrvTerceros.Guardar(ObjTerceros).then(function (data) {

							        var nuevoTerceros = [{
								        StrApellido1: e.data.StrApellido1,
								        StrApellido2: e.data.StrApellido2,
								        StrNombre1: e.data.StrNombre1,
								        StrNombre2: e.data.StrNombre2,
								        StrNombreComercial: e.data.StrNombreComercial,
								        StrMailFE: e.data.StrMailFE,
								        ///////////////////////////
								        StrIdTercero: e.data.StrIdTercero,
								        IntDv: e.data.IntDv,
								        IntIdentificacion: e.data.IntIdentificacion,
								        IntTipoPersona: e.IntTipoPersona,
								        StrTipoId: e.data.StrTipoId,
								        IntTipoTercero: e.data.IntTipoTercero,
								        StrNombre: e.data.StrApellido1 + e.data.StrApellido2 + e.data.StrNombre1 + e.data.StrNombre2,
								        StrVendedor: e.data.StrVendedor,
								        StrDireccion: e.data.StrDireccion,
								        StrTelefono: e.data.StrTelefono,
								        StrCelular: e.data.StrCelular,
								        DatFechaIngreso: e.data.DatFechaIngreso,
								        StrFax: e.data.StrFax,
								        StrWeb: e.data.StrWeb,
								        StrCiudad: e.data.StrCiudad,
								        StrMailFE: e.data.StrMailFE,
								        StrActividadEco: e.data.StrActividadEco,
								        StrCodPostal: e.data.StrCodPostal,
								        IntRegimen: e.data.IntRegimen,
								        IntResp05: e.data.IntResp05,
								        IntResp07: e.data.IntResp07,
								        IntResp09: e.data.IntResp09,
								        IntGranContribuyente: e.data.IntGranContribuyente,
								        IntAutoRetenedor: e.data.IntAutoRetenedor,
								        IntResp35: e.data.IntResp35,
								        IntTEstado: e.data.IntTEstado,
								        StrLineaNegocio: e.data.StrLineaNegocio,
								        StrSector: e.data.StrSector,
								        StrSucursal: e.data.StrSucursal,
								        StrBarrio: e.data.StrBarrio,
								        StrEntidad: e.data.StrEntidad,
								        StrCiudadBanco: e.data.StrCiudadBanco,
								        StrCausaRetiro: e.data.StrCausaRetiro,
								        IntTipoCuenta: e.data.IntTipoCuenta,
								        StrCodigoBanco: e.data.StrCodigoBanco,
								        StrCuenta: e.data.StrCuenta,
								        IntDescuento: e.data.IntDescuento,
								        IntPorGenDocAux: e.data.IntPorGenDocAux,
								        StrDireccion2: e.data.StrDireccion2,
								        DatFechaRetiro: e.data.DatFechaRetiro,
								        IntRetenedorIca: e.data.IntRetenedorIca,
								        IntNoManejaBasesReteIva: e.data.IntNoManejaBasesReteIva,
								        IntNoManejaBases: e.data.IntNoManejaBases,
								        IntContratoEstabilidad: e.data.IntContratoEstabilidad,
								        StrOtrosDatos: e.data.StrOtrosDatos,
								        IdSeguridad: e.data.IdSeguridad
							        }];
							        LoadSwalBasic('success', 'Notificación', 'Tercero almacenado correctamente.', 'btn btn-success', 'Aceptar');

						        });
					        },

					        //Actualizar
					        onRowUpdating: function (e) {

						        var ObjTercerosActualizar = ({
							        StrIdTercero: Datos_Empresa_Identificacion,
							        IntDv: Datos_Empresa_Dv,
							        IntIdentificacion: Datos_Empresa_Identificacion,
							        StrTelefono: Datos_Empresa_StrTelefono,
							        StrDireccion: Datos_Empresa_Direccion,
							        IntTipoPersona: Datos_Empresa_IntTipoPersona,
							        StrCiudad: Datos_Empresa_Ciudad,
							        /////////////////////////////////////////////////////
							        StrIdTercero: (e.newData.StrIdTercero == undefined) ? e.oldData.StrIdTercero : e.newData.StrIdTercero,
							        StrApellido1: (e.newData.StrApellido1 == undefined) ? e.oldData.StrApellido1 : e.newData.StrApellido1,
							        StrApellido2: (e.newData.StrApellido2 == undefined) ? e.oldData.StrApellido2 : e.newData.StrApellido2,
							        StrNombre1: (e.newData.StrNombre1 == undefined) ? e.oldData.StrNombre1 : e.newData.StrNombre1,
							        StrNombre2: (e.newData.StrNombre2 == undefined) ? e.oldData.StrNombre2 : e.newData.StrNombre2,
							        StrNombreComercial: (e.newData.StrNombreComercial == undefined) ? e.oldData.StrNombreComercial : e.newData.StrNombreComercial,
							        StrMailFE: (e.newData.StrMailFE == undefined) ? e.oldData.StrMailFE : e.newData.StrMailFE,
							        StrTipoId: (e.newData.StrTipoId == undefined) ? e.oldData.StrTipoId : e.newData.StrTipoId,
							        StrNombre: (e.newData.StrNombre == undefined) ? e.oldData.StrNombre : e.newData.StrNombre,
							        ////////////////////////////////////////////////////////////////////////////////////////////
							        //IntTipoPersona: (e.newData.IntTipoPersona == undefined) ? e.oldData.IntTipoPersona : e.newData.IntTipoPersona,
							        StrVendedor: (e.newData.StrVendedor == undefined) ? e.oldData.StrVendedor : e.newData.StrVendedor,
							        IntTipoTercero: (e.newData.IntTipoTercero == undefined) ? e.oldData.IntTipoTercero : e.newData.IntTipoTercero,
							        //StrDireccion: (e.newData.StrDireccion == undefined) ? e.oldData.StrDireccion : e.newData.StrDireccion,
							        //StrTelefono: (e.newData.StrTelefono == undefined) ? e.oldData.StrTelefono : e.newData.StrTelefono,
							        StrCelular: (e.newData.StrCelular == undefined) ? e.oldData.StrCelular : e.newData.StrCelular,
							        DatFechaIngreso: (e.newData.DatFechaIngreso == undefined) ? e.oldData.DatFechaIngreso : e.newData.DatFechaIngreso,
							        StrFax: (e.newData.StrFax == undefined) ? e.oldData.StrFax : e.newData.StrFax,
							        StrWeb: (e.newData.StrWeb == undefined) ? e.oldData.StrWeb : e.newData.StrWeb,
							        //StrCiudad: (e.newData.StrCiudad == undefined) ? e.oldData.StrCiudad : e.newData.StrCiudad,
							        StrActividadEco: (e.newData.StrActividadEco == undefined) ? e.oldData.StrActividadEco : e.newData.StrActividadEco,
							        StrCodPostal: (e.newData.StrCodPostal == undefined) ? e.oldData.StrCodPostal : e.newData.StrCodPostal,
							        IntRegimen: (e.newData.IntRegimen == undefined) ? e.oldData.IntRegimen : e.newData.IntRegimen,
							        IntResp05: (e.newData.IntResp05 == undefined) ? e.oldData.IntResp05 : e.newData.IntResp05,
							        IntResp07: (e.newData.IntResp07 == undefined) ? e.oldData.IntResp07 : e.newData.IntResp07,
							        IntResp09: (e.newData.IntResp09 == undefined) ? e.oldData.IntResp09 : e.newData.IntResp09,
							        IntGranContribuyente: (e.newData.IntGranContribuyente == undefined) ? e.oldData.IntGranContribuyente : e.newData.IntGranContribuyente,
							        IntAutoRetenedor: (e.newData.IntAutoRetenedor == undefined) ? e.oldData.IntAutoRetenedor : e.newData.IntAutoRetenedor,
							        IntResp35: (e.newData.IntResp35 == undefined) ? e.oldData.IntResp35 : e.newData.IntResp35,
							        IntTEstado: (e.newData.IntTEstado == undefined) ? e.oldData.IntTEstado : e.newData.IntTEstado,
							        StrLineaNegocio: (e.newData.StrLineaNegocio == undefined) ? e.oldData.StrLineaNegocio : e.newData.StrLineaNegocio,
							        StrSector: (e.newData.StrSector == undefined) ? e.oldData.StrSector : e.newData.StrSector,
							        StrSucursal: (e.newData.StrSucursal == undefined) ? e.oldData.StrSucursal : e.newData.StrSucursal,
							        StrBarrio: (e.newData.StrBarrio == undefined) ? e.oldData.StrBarrio : e.newData.StrBarrio,
							        StrEntidad: (e.newData.StrEntidad == undefined) ? e.oldData.StrEntidad : e.newData.StrEntidad,
							        StrCiudadBanco: (e.newData.StrCiudadBanco == undefined) ? e.oldData.StrCiudadBanco : e.newData.StrCiudadBanco,
							        StrCausaRetiro: (e.newData.StrCausaRetiro == undefined) ? e.oldData.StrCausaRetiro : e.newData.StrCausaRetiro,
							        IntTipoCuenta: (e.newData.IntTipoCuenta == undefined) ? e.oldData.IntTipoCuenta : e.newData.IntTipoCuenta,
							        StrCodigoBanco: (e.newData.StrCodigoBanco == undefined) ? e.oldData.StrCodigoBanco : e.newData.StrCodigoBanco,
							        StrCuenta: (e.newData.StrCuenta == undefined) ? e.oldData.StrCuenta : e.newData.StrCuenta,
							        IntDescuento: (e.newData.IntDescuento == undefined) ? e.oldData.IntDescuento : e.newData.IntDescuento,
							        IntPorGenDocAux: (e.newData.IntPorGenDocAux == undefined) ? e.oldData.IntPorGenDocAux : e.newData.IntPorGenDocAux,
							        StrDireccion2: (e.newData.StrDireccion2 == undefined) ? e.oldData.StrDireccion2 : e.newData.StrDireccion2,
							        DatFechaRetiro: (e.newData.DatFechaRetiro == undefined) ? e.oldData.DatFechaRetiro : e.newData.DatFechaRetiro,
							        IntRetenedorIca: (e.newData.IntRetenedorIca == undefined) ? e.oldData.IntRetenedorIca : e.newData.IntRetenedorIca,
							        IntNoManejaBasesReteIva: (e.newData.IntNoManejaBasesReteIva == undefined) ? e.oldData.IntNoManejaBasesReteIva : e.newData.IntNoManejaBasesReteIva,
							        IntNoManejaBases: (e.newData.IntNoManejaBases == undefined) ? e.oldData.IntNoManejaBases : e.newData.IntNoManejaBases,
							        IntContratoEstabilidad: (e.newData.undefined == undefined) ? e.oldData.IntContratoEstabilidad : e.newData.IntContratoEstabilidad,
							        StrOtrosDatos: (e.newData.StrOtrosDatos == undefined) ? e.oldData.StrOtrosDatos : e.newData.StrOtrosDatos,
							        IdSeguridad: (e.newData.IdSeguridad == undefined) ? e.oldData.IdSeguridad : e.newData.IdSeguridad,
						        });

						        SrvTerceros.Editar(ObjTercerosActualizar).then(function (data) {

							        var TercerosActualizado = {
								        StrIdTercero: e.newData.StrIdTercero,
								        IntDv: e.newData.IntDv,
								        IntIdentificacion: e.newData.IntIdentificacion,
								        StrApellido1: e.newData.StrApellido1,
								        StrApellido2: e.newData.StrApellido2,
								        StrNombre1: e.newData.StrNombre1,
								        StrNombre2: e.newData.StrNombre2,
								        StrNombreComercial: e.newData.StrNombreComercial,
								        StrMailFE: e.newData.StrMailFE,
								        StrTipoId: e.newData.StrTipoId,
								        IntTipoTercero: e.newData.IntTipoTercero,
								        StrNombre: e.newData.StrApellido1 + e.newData.StrApellido2 + e.newData.StrNombre1 + e.newData.StrNombre2,
								        StrVendedor: e.newData.StrVendedor,
								        StrDireccion: e.newData.StrDireccion,
								        StrTelefono: e.newData.StrTelefono,
								        StrCelular: e.newData.StrCelular,
								        DatFechaIngreso: e.newData.DatFechaIngreso,
								        IntTipoPersona: e.newData.IntTipoPersona,
								        StrFax: e.newData.StrFax,
								        StrWeb: e.newData.StrWeb,
								        StrCiudad: e.newData.StrCiudad,
								        StrActividadEco: e.newData.StrActividadEco,
								        StrCodPostal: e.newData.StrCodPostal,
								        IntRegimen: e.newData.IntRegimen,
								        IntResp05: e.newData.IntResp05,
								        IntResp07: e.newData.IntResp07,
								        IntResp09: e.newData.IntResp09,
								        IntGranContribuyente: e.newData.IntGranContribuyente,
								        IntAutoRetenedor: e.newData.IntAutoRetenedor,
								        IntResp35: e.newData.IntResp35,
								        IntTEstado: e.newData.IntTEstado,
								        StrLineaNegocio: e.newData.StrLineaNegocio,
								        StrSector: e.newData.StrSector,
								        StrSucursal: e.newData.StrSucursal,
								        StrBarrio: e.newData.StrBarrio,
								        StrEntidad: e.newData.StrEntidad,
								        StrCiudadBanco: e.newData.StrCiudadBanco,
								        StrCausaRetiro: e.newData.StrCausaRetiro,
								        IntTipoCuenta: e.newData.IntTipoCuenta,
								        StrCodigoBanco: e.newData.StrCodigoBanco,
								        StrCuenta: e.newData.StrCuenta,
								        IntDescuento: e.newData.IntDescuento,
								        IntPorGenDocAux: e.newData.IntPorGenDocAux,
								        StrDireccion2: e.newData.StrDireccion2,
								        DatFechaRetiro: e.newData.DatFechaRetiro,
								        IntRetenedorIca: e.newData.IntRetenedorIca,
								        IntNoManejaBasesReteIva: e.newData.IntNoManejaBasesReteIva,
								        IntNoManejaBases: e.newData.IntNoManejaBases,
								        IntContratoEstabilidad: e.newData.IntContratoEstabilidad,
								        StrOtrosDatos: e.newData.StrOtrosDatos,
								        IdSeguridad: e.newData.IdSeguridad,
							        }
						        })

					        },

					        //Eliminar
					        onRowRemoved: function (e) {
						        SrvTerceros.Eliminar(e.data.IdSeguridad).then(function (Data) {
							        AlmacenTerceros.push([{
								        type: "remove",
								        key: Data.IdSeguridad
							        }]);
							        LoadSwalBasic('success', 'Notificación', 'Tercero eliminado correctamente.', 'btn btn-success', 'Aceptar');
						        })
					        },

					        onToolbarPreparing: function (e) {
						        var dataGrid = e.component;

						        e.toolbarOptions.items.unshift({

							        location: "after",
							        widget: "dxButton",
							        options: {
								        icon: "refresh", elementAttr: { title: "Actualizar" },
								        onClick: function () {
									        ObtenerTerceros(Datos_Empresa_Identificacion);
								        }
							        }
						        })
					        },
					        columns: [
					        {
						        dataField: "StrApellido1",
						        caption: "Apellido1",
						        dataType: "string",
						        validationRules: [{ type: "required", message: 'El primer apellido es obligatorio.', }]

					        }, {
						        caption: "Apellido2",
						        dataField: "StrApellido2",
						        dataType: "string"

					        }, {
						        caption: "Nombre1",
						        dataField: "StrNombre1",
						        dataType: "string",
						        //validationRules: [{ type: "required", message: 'El primer nombre es obligatorio.', }]

					        }, {
						        caption: "Nombre2",
						        dataField: "StrNombre2",
						        dataType: "string"
					        }, {
						        caption: "Nombre Comercial",
						        dataField: "StrNombreComercial",
						        dataType: "string",

					        }, {
						        caption: "Email FE",
						        dataField: "StrMailFE",
						        dataType: "string",
						        placeholder: "correo@hgi.com.co",
						        validationRules: [{ type: "required", message: 'El Email FE es obligatorio.', type: "email", message: "El Email no tiene el formato correcto." }],
					        }]
				        });
			        });
		        }
	        }

        } else {

            if (sessionStorage.getItem("AplicacionCodigo") == 25) {

                //Definir variable para guardar el id de seguridad del tercero
                var
                txt_id_seguridad_tercero = "",
                txt_tercero_Apellido1 = "",
                txt_tercero_Apellido2 = "",
                txt_tercero_Nombre1 = "",
                txt_tercero_Nombre2 = "",
                txt_tercero_NombreComercial = "",
                txt_tercero_EmailFE = "";

                //Grid Terceros
                ObtenerTerceros(true);


                // Obtener información
                function ObtenerTerceros(Datos_Empresa_Identificacion) {

                    Terceros_Storage = [];

                    SrvTerceros.ObtenerIdentificacion(Datos_Empresa_Identificacion).then(function (response) {

                        AlmacenTerceros = new DevExpress.data.ArrayStore({
                            key: "IdSeguridad",
                            data: response
                        });

                        try {
                            txt_id_seguridad_tercero = response[0].IdSeguridad;
                            txt_tercero_Apellido1 = response[0].StrApellido1;
                            txt_tercero_Apellido2 = response[0].StrApellido2;
                            txt_tercero_Nombre1 = response[0].StrNombre1;
                            txt_tercero_Nombre2 = response[0].StrNombre2;
                            txt_tercero_NombreComercial = response[0].StrNombreComercial;
                            txt_tercero_EmailFE = response[0].StrMailFE;
                        } catch (e) {

                        }

                        //Cargar Grid Terceros
                        $("#gridEmpresas_Terceros").dxDataGrid({
                            dataSource: response,
                            editing: {
                                mode: "row",
                                allowUpdating: true,
                                allowAdding: true,
                                allowDeleting: true,
                                useIcons: true,
                                "texts": {
                                    addRow: "Agregar una fila",
                                    cancelAllChanges: "Descartar cambios",
                                    cancelRowChanges: "Cancelar",
                                    confirmDeleteMessage: "¿Está seguro que quiere eliminar este registro?",
                                    deleteRow: "Eliminar",
                                    editRow: "Editar",
                                    saveAllChanges: "Salvar cambios",
                                    saveRowChanges: "Salvar",
                                    undeleteRow: "Recuperar",
                                    validationCancelChanges: "Cancelar cambios"

                                },

                            },
                            "export": {
                                enabled: true,
                                fileName: "Terceros",
                                id: "BtnExportar",
                                allowExportSelectedData: false, texts: { exportAll: "Exportar a Excel" }
                            },
                            rowAlternationEnabled: true,
                            showRowLines: true,
                            showColumnLines: true,
                            showBorders: true,
                            focusedRowEnabled: true,
                            keyExpr: "IdSeguridad",
                            filterRow: {
                                visible: true,
                                applyFilter: "auto"
                            },
                            headerFilter: {
                                visible: true
                            },
                            paging: {
                                pageSize: 10
                            },
                            pager: {
                                showPageSizeSelector: true,
                                allowedPageSizes: [10, 15, 20],
                                showInfo: true
                            },
                            // Insertar
                            onRowInserting: function (e) {
                                if (e.data.StrNombre2 == undefined) {
                                    e.data.StrNombre2 = ""
                                }

                                if (e.data.StrApellido2 == undefined) {
                                    e.data.StrApellido2 = ""
                                }
                                var ObjTerceros = ({
                                    StrIdTercero: Datos_Empresa_Identificacion,
                                    IntDv: Datos_Empresa_Dv,
                                    IntIdentificacion: Datos_Empresa_Identificacion,
                                    StrTelefono: Datos_Empresa_StrTelefono,
                                    StrDireccion: Datos_Empresa_Direccion,
                                    IntTipoPersona: Datos_Empresa_IntTipoPersona,
                                    StrCiudad: Datos_Empresa_Ciudad,
                                    StrApellido1: e.data.StrApellido1,
                                    StrApellido2: e.data.StrApellido2,
                                    StrNombre1: e.data.StrNombre1,
                                    StrNombre2: e.data.StrNombre2,
                                    StrNombreComercial: e.data.StrNombreComercial,
                                    StrMailFE: e.data.StrMailFE,
                                    ////////////////////////////
                                    StrTipoId: Datos_Empresa_StrTipoId,
                                    StrNombre: e.data.StrApellido1 + "   " + e.data.StrApellido2 + "   " + e.data.StrNombre1 + "   " + e.data.StrNombre2,
                                });

                                SrvTerceros.Guardar(ObjTerceros).then(function (data) {

                                    var nuevoTerceros = [{
                                        StrApellido1: e.data.StrApellido1,
                                        StrApellido2: e.data.StrApellido2,
                                        StrNombre1: e.data.StrNombre1,
                                        StrNombre2: e.data.StrNombre2,
                                        StrNombreComercial: e.data.StrNombreComercial,
                                        StrMailFE: e.data.StrMailFE,
                                        ///////////////////////////
                                        StrIdTercero: e.data.StrIdTercero,
                                        IntDv: e.data.IntDv,
                                        IntIdentificacion: e.data.IntIdentificacion,
                                        IntTipoPersona: e.IntTipoPersona,
                                        StrTipoId: e.data.StrTipoId,
                                        IntTipoTercero: e.data.IntTipoTercero,
                                        StrNombre: e.data.StrApellido1 + e.data.StrApellido2 + e.data.StrNombre1 + e.data.StrNombre2,
                                        StrVendedor: e.data.StrVendedor,
                                        StrDireccion: e.data.StrDireccion,
                                        StrTelefono: e.data.StrTelefono,
                                        StrCelular: e.data.StrCelular,
                                        DatFechaIngreso: e.data.DatFechaIngreso,
                                        StrFax: e.data.StrFax,
                                        StrWeb: e.data.StrWeb,
                                        StrCiudad: e.data.StrCiudad,
                                        StrMailFE: e.data.StrMailFE,
                                        StrActividadEco: e.data.StrActividadEco,
                                        StrCodPostal: e.data.StrCodPostal,
                                        IntRegimen: e.data.IntRegimen,
                                        IntResp05: e.data.IntResp05,
                                        IntResp07: e.data.IntResp07,
                                        IntResp09: e.data.IntResp09,
                                        IntGranContribuyente: e.data.IntGranContribuyente,
                                        IntAutoRetenedor: e.data.IntAutoRetenedor,
                                        IntResp35: e.data.IntResp35,
                                        IntTEstado: e.data.IntTEstado,
                                        StrLineaNegocio: e.data.StrLineaNegocio,
                                        StrSector: e.data.StrSector,
                                        StrSucursal: e.data.StrSucursal,
                                        StrBarrio: e.data.StrBarrio,
                                        StrEntidad: e.data.StrEntidad,
                                        StrCiudadBanco: e.data.StrCiudadBanco,
                                        StrCausaRetiro: e.data.StrCausaRetiro,
                                        IntTipoCuenta: e.data.IntTipoCuenta,
                                        StrCodigoBanco: e.data.StrCodigoBanco,
                                        StrCuenta: e.data.StrCuenta,
                                        IntDescuento: e.data.IntDescuento,
                                        IntPorGenDocAux: e.data.IntPorGenDocAux,
                                        StrDireccion2: e.data.StrDireccion2,
                                        DatFechaRetiro: e.data.DatFechaRetiro,
                                        IntRetenedorIca: e.data.IntRetenedorIca,
                                        IntNoManejaBasesReteIva: e.data.IntNoManejaBasesReteIva,
                                        IntNoManejaBases: e.data.IntNoManejaBases,
                                        IntContratoEstabilidad: e.data.IntContratoEstabilidad,
                                        StrOtrosDatos: e.data.StrOtrosDatos,
                                        IdSeguridad: e.data.IdSeguridad
                                    }];
                                    LoadSwalBasic('success', 'Notificación', 'Tercero almacenado correctamente.', 'btn btn-success', 'Aceptar');

                                });
                            },

                            //Actualizar
                            onRowUpdating: function (e) {

                                var ObjTercerosActualizar = ({
                                    StrIdTercero: Datos_Empresa_Identificacion,
                                    IntDv: Datos_Empresa_Dv,
                                    IntIdentificacion: Datos_Empresa_Identificacion,
                                    StrTelefono: Datos_Empresa_StrTelefono,
                                    StrDireccion: Datos_Empresa_Direccion,
                                    IntTipoPersona: Datos_Empresa_IntTipoPersona,
                                    StrCiudad: Datos_Empresa_Ciudad,
                                    /////////////////////////////////////////////////////
                                    StrIdTercero: (e.newData.StrIdTercero == undefined) ? e.oldData.StrIdTercero : e.newData.StrIdTercero,
                                    StrApellido1: (e.newData.StrApellido1 == undefined) ? e.oldData.StrApellido1 : e.newData.StrApellido1,
                                    StrApellido2: (e.newData.StrApellido2 == undefined) ? e.oldData.StrApellido2 : e.newData.StrApellido2,
                                    StrNombre1: (e.newData.StrNombre1 == undefined) ? e.oldData.StrNombre1 : e.newData.StrNombre1,
                                    StrNombre2: (e.newData.StrNombre2 == undefined) ? e.oldData.StrNombre2 : e.newData.StrNombre2,
                                    StrNombreComercial: (e.newData.StrNombreComercial == undefined) ? e.oldData.StrNombreComercial : e.newData.StrNombreComercial,
                                    StrMailFE: (e.newData.StrMailFE == undefined) ? e.oldData.StrMailFE : e.newData.StrMailFE,
                                    StrTipoId: (e.newData.StrTipoId == undefined) ? e.oldData.StrTipoId : e.newData.StrTipoId,
                                    StrNombre: (e.newData.StrNombre == undefined) ? e.oldData.StrNombre : e.newData.StrNombre,
                                    ////////////////////////////////////////////////////////////////////////////////////////////
                                    //IntTipoPersona: (e.newData.IntTipoPersona == undefined) ? e.oldData.IntTipoPersona : e.newData.IntTipoPersona,
                                    StrVendedor: (e.newData.StrVendedor == undefined) ? e.oldData.StrVendedor : e.newData.StrVendedor,
                                    IntTipoTercero: (e.newData.IntTipoTercero == undefined) ? e.oldData.IntTipoTercero : e.newData.IntTipoTercero,
                                    //StrDireccion: (e.newData.StrDireccion == undefined) ? e.oldData.StrDireccion : e.newData.StrDireccion,
                                    //StrTelefono: (e.newData.StrTelefono == undefined) ? e.oldData.StrTelefono : e.newData.StrTelefono,
                                    StrCelular: (e.newData.StrCelular == undefined) ? e.oldData.StrCelular : e.newData.StrCelular,
                                    DatFechaIngreso: (e.newData.DatFechaIngreso == undefined) ? e.oldData.DatFechaIngreso : e.newData.DatFechaIngreso,
                                    StrFax: (e.newData.StrFax == undefined) ? e.oldData.StrFax : e.newData.StrFax,
                                    StrWeb: (e.newData.StrWeb == undefined) ? e.oldData.StrWeb : e.newData.StrWeb,
                                    //StrCiudad: (e.newData.StrCiudad == undefined) ? e.oldData.StrCiudad : e.newData.StrCiudad,
                                    StrActividadEco: (e.newData.StrActividadEco == undefined) ? e.oldData.StrActividadEco : e.newData.StrActividadEco,
                                    StrCodPostal: (e.newData.StrCodPostal == undefined) ? e.oldData.StrCodPostal : e.newData.StrCodPostal,
                                    IntRegimen: (e.newData.IntRegimen == undefined) ? e.oldData.IntRegimen : e.newData.IntRegimen,
                                    IntResp05: (e.newData.IntResp05 == undefined) ? e.oldData.IntResp05 : e.newData.IntResp05,
                                    IntResp07: (e.newData.IntResp07 == undefined) ? e.oldData.IntResp07 : e.newData.IntResp07,
                                    IntResp09: (e.newData.IntResp09 == undefined) ? e.oldData.IntResp09 : e.newData.IntResp09,
                                    IntGranContribuyente: (e.newData.IntGranContribuyente == undefined) ? e.oldData.IntGranContribuyente : e.newData.IntGranContribuyente,
                                    IntAutoRetenedor: (e.newData.IntAutoRetenedor == undefined) ? e.oldData.IntAutoRetenedor : e.newData.IntAutoRetenedor,
                                    IntResp35: (e.newData.IntResp35 == undefined) ? e.oldData.IntResp35 : e.newData.IntResp35,
                                    IntTEstado: (e.newData.IntTEstado == undefined) ? e.oldData.IntTEstado : e.newData.IntTEstado,
                                    StrLineaNegocio: (e.newData.StrLineaNegocio == undefined) ? e.oldData.StrLineaNegocio : e.newData.StrLineaNegocio,
                                    StrSector: (e.newData.StrSector == undefined) ? e.oldData.StrSector : e.newData.StrSector,
                                    StrSucursal: (e.newData.StrSucursal == undefined) ? e.oldData.StrSucursal : e.newData.StrSucursal,
                                    StrBarrio: (e.newData.StrBarrio == undefined) ? e.oldData.StrBarrio : e.newData.StrBarrio,
                                    StrEntidad: (e.newData.StrEntidad == undefined) ? e.oldData.StrEntidad : e.newData.StrEntidad,
                                    StrCiudadBanco: (e.newData.StrCiudadBanco == undefined) ? e.oldData.StrCiudadBanco : e.newData.StrCiudadBanco,
                                    StrCausaRetiro: (e.newData.StrCausaRetiro == undefined) ? e.oldData.StrCausaRetiro : e.newData.StrCausaRetiro,
                                    IntTipoCuenta: (e.newData.IntTipoCuenta == undefined) ? e.oldData.IntTipoCuenta : e.newData.IntTipoCuenta,
                                    StrCodigoBanco: (e.newData.StrCodigoBanco == undefined) ? e.oldData.StrCodigoBanco : e.newData.StrCodigoBanco,
                                    StrCuenta: (e.newData.StrCuenta == undefined) ? e.oldData.StrCuenta : e.newData.StrCuenta,
                                    IntDescuento: (e.newData.IntDescuento == undefined) ? e.oldData.IntDescuento : e.newData.IntDescuento,
                                    IntPorGenDocAux: (e.newData.IntPorGenDocAux == undefined) ? e.oldData.IntPorGenDocAux : e.newData.IntPorGenDocAux,
                                    StrDireccion2: (e.newData.StrDireccion2 == undefined) ? e.oldData.StrDireccion2 : e.newData.StrDireccion2,
                                    DatFechaRetiro: (e.newData.DatFechaRetiro == undefined) ? e.oldData.DatFechaRetiro : e.newData.DatFechaRetiro,
                                    IntRetenedorIca: (e.newData.IntRetenedorIca == undefined) ? e.oldData.IntRetenedorIca : e.newData.IntRetenedorIca,
                                    IntNoManejaBasesReteIva: (e.newData.IntNoManejaBasesReteIva == undefined) ? e.oldData.IntNoManejaBasesReteIva : e.newData.IntNoManejaBasesReteIva,
                                    IntNoManejaBases: (e.newData.IntNoManejaBases == undefined) ? e.oldData.IntNoManejaBases : e.newData.IntNoManejaBases,
                                    IntContratoEstabilidad: (e.newData.undefined == undefined) ? e.oldData.IntContratoEstabilidad : e.newData.IntContratoEstabilidad,
                                    StrOtrosDatos: (e.newData.StrOtrosDatos == undefined) ? e.oldData.StrOtrosDatos : e.newData.StrOtrosDatos,
                                    IdSeguridad: (e.newData.IdSeguridad == undefined) ? e.oldData.IdSeguridad : e.newData.IdSeguridad,
                                });

                                SrvTerceros.Editar(ObjTercerosActualizar).then(function (data) {

                                    var TercerosActualizado = {
                                        StrIdTercero: e.newData.StrIdTercero,
                                        IntDv: e.newData.IntDv,
                                        IntIdentificacion: e.newData.IntIdentificacion,
                                        StrApellido1: e.newData.StrApellido1,
                                        StrApellido2: e.newData.StrApellido2,
                                        StrNombre1: e.newData.StrNombre1,
                                        StrNombre2: e.newData.StrNombre2,
                                        StrNombreComercial: e.newData.StrNombreComercial,
                                        StrMailFE: e.newData.StrMailFE,
                                        StrTipoId: e.newData.StrTipoId,
                                        IntTipoTercero: e.newData.IntTipoTercero,
                                        StrNombre: e.newData.StrApellido1 + e.newData.StrApellido2 + e.newData.StrNombre1 + e.newData.StrNombre2,
                                        StrVendedor: e.newData.StrVendedor,
                                        StrDireccion: e.newData.StrDireccion,
                                        StrTelefono: e.newData.StrTelefono,
                                        StrCelular: e.newData.StrCelular,
                                        DatFechaIngreso: e.newData.DatFechaIngreso,
                                        IntTipoPersona: e.newData.IntTipoPersona,
                                        StrFax: e.newData.StrFax,
                                        StrWeb: e.newData.StrWeb,
                                        StrCiudad: e.newData.StrCiudad,
                                        StrActividadEco: e.newData.StrActividadEco,
                                        StrCodPostal: e.newData.StrCodPostal,
                                        IntRegimen: e.newData.IntRegimen,
                                        IntResp05: e.newData.IntResp05,
                                        IntResp07: e.newData.IntResp07,
                                        IntResp09: e.newData.IntResp09,
                                        IntGranContribuyente: e.newData.IntGranContribuyente,
                                        IntAutoRetenedor: e.newData.IntAutoRetenedor,
                                        IntResp35: e.newData.IntResp35,
                                        IntTEstado: e.newData.IntTEstado,
                                        StrLineaNegocio: e.newData.StrLineaNegocio,
                                        StrSector: e.newData.StrSector,
                                        StrSucursal: e.newData.StrSucursal,
                                        StrBarrio: e.newData.StrBarrio,
                                        StrEntidad: e.newData.StrEntidad,
                                        StrCiudadBanco: e.newData.StrCiudadBanco,
                                        StrCausaRetiro: e.newData.StrCausaRetiro,
                                        IntTipoCuenta: e.newData.IntTipoCuenta,
                                        StrCodigoBanco: e.newData.StrCodigoBanco,
                                        StrCuenta: e.newData.StrCuenta,
                                        IntDescuento: e.newData.IntDescuento,
                                        IntPorGenDocAux: e.newData.IntPorGenDocAux,
                                        StrDireccion2: e.newData.StrDireccion2,
                                        DatFechaRetiro: e.newData.DatFechaRetiro,
                                        IntRetenedorIca: e.newData.IntRetenedorIca,
                                        IntNoManejaBasesReteIva: e.newData.IntNoManejaBasesReteIva,
                                        IntNoManejaBases: e.newData.IntNoManejaBases,
                                        IntContratoEstabilidad: e.newData.IntContratoEstabilidad,
                                        StrOtrosDatos: e.newData.StrOtrosDatos,
                                        IdSeguridad: e.newData.IdSeguridad,
                                    }
                                })

                            },

                            //Eliminar
                            onRowRemoved: function (e) {
                                SrvTerceros.Eliminar(e.data.IdSeguridad).then(function (Data) {
                                    AlmacenTerceros.push([{
                                        type: "remove",
                                        key: Data.IdSeguridad
                                    }]);
                                    LoadSwalBasic('success', 'Notificación', 'Tercero eliminado correctamente.', 'btn btn-success', 'Aceptar');
                                })
                            },

                            onToolbarPreparing: function (e) {
                                var dataGrid = e.component;

                                e.toolbarOptions.items.unshift({

                                    location: "after",
                                    widget: "dxButton",
                                    options: {
                                        icon: "refresh", elementAttr: { title: "Actualizar" },
                                        onClick: function () {
                                            ObtenerTerceros(Datos_Empresa_Identificacion);
                                        }
                                    }
                                })
                            },
                            columns: [
					        {
					            dataField: "StrApellido1",
					            caption: "Apellido1",
					            dataType: "string",
					            validationRules: [{ type: "required", message: 'El primer apellido es obligatorio.', }]

					        }, {
					            caption: "Apellido2",
					            dataField: "StrApellido2",
					            dataType: "string"

					        }, {
					            caption: "Nombre1",
					            dataField: "StrNombre1",
					            dataType: "string",
					            //validationRules: [{ type: "required", message: 'El primer nombre es obligatorio.', }]

					        }, {
					            caption: "Nombre2",
					            dataField: "StrNombre2",
					            dataType: "string"
					        }, {
					            caption: "Nombre Comercial",
					            dataField: "StrNombreComercial",
					            dataType: "string",

					        }, {
					            caption: "Email FE",
					            dataField: "StrMailFE",
					            dataType: "string",
					            placeholder: "correo@hgi.com.co",
					            validationRules: [{ type: "required", message: 'El Email FE es obligatorio.', type: "email", message: "El Email no tiene el formato correcto." }],
					        }]
                        });
                    });
                }
            }

        }

		CodigoEmpresaGlobal = data.IntIdEmpresa;
		Datos_Empresa_Apl1 = data.IntApl1;
		Datos_Empresa_Apl2 = data.IntApl2;
		Datos_Empresa_Apl3 = data.IntApl3;
		Datos_Empresa_Apl4 = data.IntApl4;

		Proceso = "Editar";
        
		$("#BtnGuardarEmpresa").dxButton({
		    visible: !solo_ver//Se agrega este proceso para validar si el usuario le dio ver o editar
		});

		setTimeout(function () {
			//Enviamos el foco a la descripción del registro
			$('input[name="controlDescripcion"]').focus();
		}, 5000);

		if (sessionStorage.getItem("AplicacionCodigo") == 25) {
			$("#tabs_empresas_General").removeClass("active");
			$("#tabs_empresas_General").addClass("active");

			$("#tabs_empresas_Tercero").removeClass("active");
			$("#tabs_empresas_General").addClass("active");
			$("#tabs_empresas_General").click();

			$("#tabs_empresas_Tercero").show();

			ObtenerTerceros(data.StrNit);
		}

		//Deshabilitamos el control de cogido

		//if (sessionStorage.getItem("AplicacionCodigo") == 25) {

		//$("#txtEmpresa_Id").dxTextBox({ disabled: true, value: data.StrIdTercero });

	    //} else {
		Set_Empresas_IndIdEmpresa(data.IntIdEmpresa, true);
		$scope.IdEmpresa = data.IntIdEmpresa;
		$("#txtEmpresa_Descripcion").dxTextBox({ value: data.StrEmpresa, disabled: solo_ver });
		$("#txtEmpresa_Tipo_Id").dxLookup({ value: data.StrTipoId, disabled: solo_ver });
		$("#txtEmpresa_Identificacion").dxTextBox({ value: data.StrNit, disabled: solo_ver });
		$("#txtEmpresa_Dv").dxTextBox({ value: data.StrDV, disabled: true });
		$("#txtEmpresa_Direccion").dxTextBox({ value: data.StrDireccion, disabled: solo_ver });
		$("#txtEmpresa_Telefono").dxTextBox({ value: data.StrTelefono, disabled: solo_ver });
		$("#txtEmpresa_Tipo_Persona").dxLookup({ value: data.IntTipoPersona, disabled: solo_ver });
		$("#txtEmpresa_Fax").dxTextBox({ value: data.StrFax, disabled: solo_ver });
		$("#txtEmpresa_Web").dxTextBox({ value: data.StrWeb, disabled: solo_ver });
		Set_Empresas_StrCiudad(data.StrCiudad, solo_ver);
		Set_Empresas_StrMail(data.StrMail, solo_ver);
		$("#txtEmpresa_Ean").dxTextBox({ value: data.StrEan, disabled: solo_ver });
		Set_Empresas_StrActividad(data.StrActividad, solo_ver);
		$("#txtEmpresa_Serial").dxTextBox({ value: data.StrSerialFacturaE, disabled: solo_ver });
		$("#txtEmpresa_Serial_Cloud").dxTextBox({ value: data.StrSerialCloudServices, disabled: solo_ver });
		$("#txtEmpresa_Regimen_Ventas").dxLookup({ value: data.IntRegimen, disabled: solo_ver });
		$("#txtEmpresa_Resp05").dxCheckBox({ value: data.IntResp05, disabled: solo_ver });
		$("#txtEmpresa_Resp07").dxCheckBox({ value: data.IntResp07, disabled: solo_ver });
		$("#txtEmpresa_Resp09").dxCheckBox({ value: data.IntResp09, disabled: solo_ver });
		$("#txtEmpresa_Resp13").dxCheckBox({ value: data.IntGranContribuyente, disabled: solo_ver });
		$("#txtEmpresa_Resp15").dxCheckBox({ value: data.IntAutoRetenedor, disabled: solo_ver });
		$("#txtEmpresa_Resp35").dxCheckBox({ value: data.IntResp35, disabled: solo_ver });

		$('#panel_imagen_empresa').show();
		if (data.Logo != undefined && data.Logo != "") {
			$('#imagen_empresa').attr("src", "data:image/png;base64, " + data.Logo);
			$('#imagen_empresa').show();
			$('#imagen_empresa_blanco').hide();
		} else {
			$('#imagen_empresa').hide();
			$('#imagen_empresa_blanco').show();
		}

	    //Botoón Eliminar Logo
		$("#BtnEliminar_Logo").dxButton({
		    icon: 'trash',
		    type: "normal",
            disabled: solo_ver,
		    onClick: function (e) {
                SrvEmpresas.EliminarLogo(CodigoEmpresaGlobal).then(function (data) {
                    $('#imagen_empresa').removeAttr("src");
                    $('#imagen_empresa_blanco').show();
                    $('#imagen_empresa').hide();

                    SrvEmpresas.Obtener().then(function (data) {
                        AlmacenEmpresas = new DevExpress.data.ArrayStore({
                            key: "IntIdEmpresa",
                            data: data.Datos
                        });
                        $rootScope.consultarEmpresas(data);
                    });
                });
		    }
		});

		$("#logo_empresa").dxFileUploader({
		    multiple: false,
            disabled: solo_ver,
			allowedFileExtensions: [".png"],
			uploadMode: "instantly",
			selectButtonText: "Seleccione la imagen de su empresa",
			uploadedMessage: "Imagen actualizada de manera correcta",
			uploadUrl: sessionStorage.getItem("RutaServicios") + "/api/Empresas/SubirLogo?id_empresa=" + CodigoEmpresaGlobal,
			uploadHeaders: { 'Authorization': 'Bearer ' + sessionStorage.getItem("Token") },
			onUploaded: function (e) {
              
				SrvEmpresas.ConsultarImagen(CodigoEmpresaGlobal).then(function (data) {

					$('#panel_imagen_empresa').show();
					$('#imagen_empresa').removeAttr("src");
					$('#imagen_empresa').attr("src", "data:image/png;base64, " + data.Logo);
					if (data.Logo != undefined && data.Logo != "") {
						$('#imagen_empresa').attr("src", "data:image/png;base64, " + data.Logo);
						$('#imagen_empresa').show();
						$('#BtnEliminar_Logo').show();
						$('#imagen_empresa_blanco').hide();
					} else {
					    $('#imagen_empresa').hide();
					    $('#BtnEliminar_Logo').hide();					    
						$('#imagen_empresa_blanco').show();
					}

					SrvEmpresas.Obtener().then(function (data) {
						AlmacenEmpresas = new DevExpress.data.ArrayStore({
							key: "IntIdEmpresa",
							data: data.Datos
						});
						$rootScope.consultarEmpresas(data);
					});

				});
			},
			onUploadError: function (e) {
				DevExpress.ui.notify("Error al guardar la imagen, verifique la clave", 'error', 6000);
			}
		});

		$("#logo_empresa").dxFileUploader("instance").reset();

	}

	limpiarEmpresa = function () {

		Set_Empresas_IndIdEmpresa('', false);
		$("#txtEmpresa_Descripcion").dxTextBox({ value: "", disabled: false });
		$("#txtEmpresa_Tipo_Id").dxLookup({ value: "", disabled: false });
		$("#txtEmpresa_Identificacion").dxTextBox({ value: "", disabled: false });
		$("#txtEmpresa_Dv").dxTextBox({ value: "", disabled: true });
		$("#txtEmpresa_Direccion").dxTextBox({ value: "", disabled: false });
		$("#txtEmpresa_Telefono").dxTextBox({ value: "", disabled: false });
		$("#txtEmpresa_Tipo_Persona").dxLookup({ value: "", disabled: false });
		$("#txtEmpresa_Fax").dxTextBox({ value: "", disabled: false });
		$("#txtEmpresa_Web").dxTextBox({ value: "", disabled: false });
		Set_Empresas_StrCiudad('', false);
		Set_Empresas_StrMail('', false);
		$("#txtEmpresa_Ean").dxTextBox({ value: "", disabled: false });
		Set_Empresas_StrActividad('', false);
		$("#txtEmpresa_Serial").dxTextBox({ value: "", disabled: false });
		$("#txtEmpresa_Serial_Cloud").dxTextBox({ value: "", disabled: false });
		$("#txtEmpresa_Regimen_Ventas").dxLookup({ value: "", disabled: false });
		$("#txtEmpresa_Resp05").dxCheckBox({ value: "", disabled: false });
		$("#txtEmpresa_Resp07").dxCheckBox({ value: "", disabled: false });
		$("#txtEmpresa_Resp09").dxCheckBox({ value: "", disabled: false });
		$("#txtEmpresa_Resp13").dxCheckBox({ value: "", disabled: false });
		$("#txtEmpresa_Resp15").dxCheckBox({ value: "", disabled: false });
		$("#txtEmpresa_Resp35").dxCheckBox({ value: "", disabled: false });

		setTimeout(function () {
			//Enviamos el foco a la descripción del registro
			$('input[name="controlTxtEmpresa_Codigo"]').focus();
		}, 500);

		Proceso = "Nuevo";
		$('.validation-summary-errors').remove();
		$("#BtnGuardarEmpresa").dxButton({
		    visible: true//Se agrega este proceso para validar si el usuario le dio ver o editar
		});
	}

	function FocoRegistro(registro) {
		setTimeout(function () {
			$("#gridEmpresas").dxDataGrid({ focusedRowKey: registro });
		}, 500);
	}


	document.addEventListener('keyup', function (evt) {
		//Validamos tecla F2 para actualizar
		if (evt.key == 'F2' && Editar == "visibility") {
			//Validamos si la clave primaria del maestro esta llena
			if (CodigoEmpresaGlobal != undefined && CodigoEmpresaGlobal != "") {
				AlmacenEmpresas.byKey(CodigoEmpresaGlobal)
                    .done(function (data) {
                    	EmpresasIrAGestion();
                    	$rootScope.editarEmpresa(data);
                    }).fail(function (error) {
                    	console.log(error);
                    });
			}
		}
	});

	function CambiarTabEmpresas(Tab) {

		if (sessionStorage.getItem("AplicacionCodigo") == 25) {

			cerrarModal("panelfondoComboTabla");
			$("#tabs_empresas_General").removeClass("active");
			$("#tabs_empresas_content_General").removeClass("active");

			$("#tabs_empresas_Tercero").removeClass("active");
			$("#tabs_empresas_content_Tercero").removeClass("active");

			$("#tabs_empresas_" + Tab).addClass("active");
			$("#tabs_empresas_content_" + Tab).addClass("active");
			$("#tabs_empresas_" + Tab).click();
		}
	}


});

const listaTipoIDE = [{
    ID: 'CC',
    Descripcion: 'Cédula de Ciudadania',
}, {
    ID: 'CE',
    Descripcion: 'Cédula de extranjería',
}, {
    ID: 'NI',
    Descripcion: 'Número de Identificación Tributaria',
}, {
    ID: 'PA',
    Descripcion: 'Pasaporte',
}, {
    ID: 'PE',
    Descripcion: 'Permiso especial de permanencia',
}, {
    ID: 'PT',
    Descripcion: 'Permiso por Protección Temporal',
}, {
    ID: 'RC',
    Descripcion: 'Registro Civil',
}, {
    ID: 'TE',
    Descripcion: 'Tarjeta de Extranjería',
}, {
    ID: 'TI',
    Descripcion: 'Tarjeta de Identidad',
}, {
    ID: 'DE',
    Descripcion: 'Tipo de Documento Extranjero',
}];

const listaTipoPersonaE = [{
    ID: 1,
    Descripcion: 'Natural',
}, {
    ID: 2,
    Descripcion: 'Jurídica',
}];

// Funciones para asignar valores a los campos
function Set_Empresas_IndIdEmpresa(IntIdEmpresa_Empresas, deshabilitado) {
    $('#txtEmpresa_Id').dxTextBox({ value: IntIdEmpresa_Empresas, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Empresas_StrCiudad(StrCiudad_Empresas, deshabilitado) {
    $('#txtEmpresa_Ciudad').dxLookup({ value: StrCiudad_Empresas, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Empresas_StrMail(StrMail_Empresas, deshabilitado) {
    $('#txtEmpresa_Email').dxTextBox({ value: StrMail_Empresas, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Empresas_StrActividad(StrActividad_Empresas, deshabilitado) {
    $('#txtEmpresa_Actividad_Economica').dxLookup({ value: StrActividad_Empresas, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

//Gestionar consulta y edición
function EmpresasIrAConsulta() {
	$("#PnlGridEmpresas").show();
	$("#PnlGestionEmpresas").hide();
}

function EmpresasIrAGestion() {
	$("#PnlGridEmpresas").hide();
	$("#PnlGestionEmpresas").show();
}