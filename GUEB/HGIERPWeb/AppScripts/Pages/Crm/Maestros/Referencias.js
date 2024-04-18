
//DevExpress.localization.locale(navigator.language);

var Referencias = [];
var Agregar = false;
var Editar = false;
var Eliminar = false;
var CodigoReferenciasGlobal;
//MODIFICAR CODIGO DE PERMISO SEGUN EL CASO
var codpermiso_Referencias = "2710706";

Referencias_Storage = [];
AlmacenReferencias = new DevExpress.data.ArrayStore({
    key: "StrIdReferencia",
    data: Referencias_Storage
});

var Datos_Referencias_StrIdReferencia,
        Datos_Referencias_Concatena,
        Datos_Referencias_StrDescripcion,
        Datos_Referencias_StrMarca,
        Datos_Referencias_StrModelo,
        Datos_Referencias_StrSerie,
        Datos_Referencias_StrMotor,
        Datos_Referencias_StrChasis,
        Datos_Referencias_StrCapacidad,
        Datos_Referencias_StrMastil,
        Datos_Referencias_DatFecha,
        Datos_Referencias_StrProveedor,
        Datos_Referencias_IntValidacion,
        Datos_Referencias_StrTipoCombustible,
        Datos_Referencias_IntControl,
        Datos_Referencias_IntControlActual,
        Datos_Referencias_IntControlMes,
        Datos_Referencias_DatFechaControl,
        Datos_Referencias_StrLinea,
        Datos_Referencias_StrAnoFab,
        Datos_Referencias_DatFecha1,
        Datos_Referencias_DatFecha2,
        Datos_Referencias_DatFecha3,
        Datos_Referencias_DatFecha4,
        Datos_Referencias_IntMarcado

app.controller('ConsultaReferenciasController', function ConsultaReferenciasController($scope, $rootScope, $location, SrvReferencias) {

    Maestro_Referencias_Obtener();

    function Maestro_Referencias_Obtener() {

        $("#gridReferencias").dxDataGrid({});
        Referencias_Storage = [];
        AlmacenReferencias = new DevExpress.data.ArrayStore({
            key: "StrIdReferencia",
            data: Referencias_Storage,
            onPush: function (changes) {
                $("#gridReferencias").dxDataGrid("instance").refresh();
            },
        });
        SrvReferencias.Obtener().then(function (response) {
            $rootScope.consultarReferencias(response);
        });
    }

    $scope.CodigoReferencias;
    //Consultar Referencias
    $rootScope.consultarReferencias = function (data) {

        Agregar = data.Ingresar;
        Editar = data.Editar;
        Eliminar = data.Eliminar;

        data = data.Datos;
        Referencias = data;
        $rootScope.cargarReferencias(Referencias);
        $("#gridReferencias").dxDataGrid({
            dataSource: {
                store: AlmacenReferencias,
                reshapeOnPush: true,
                pushAggregationTimeout: 100,
            },
            sorting: {
                mode: 'multiple',
            },
            columnWidth: 150,
            scrolling: {
                columnRenderingMode: 'virtual',
            },
            "export": {
                enabled: true,
                fileName: "Referencias",
                id: "BtnExportar",
                allowExportSelectedData: false, texts: { exportAll: "Exportar a Excel" }
            },
            rowAlternationEnabled: true,
            showRowLines: true,
            showColumnLines: true,
            showBorders: true,
            focusedRowEnabled: true,
            key: ["StrIdReferencia"],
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
            onContentReady: function (e) { },
            onToolbarPreparing: function (e) {
                var dataGrid = e.component;

                e.toolbarOptions.items.unshift({
                    location: "after",
                    widget: "dxButton",
                    options: {
                        icon: "refresh", elementAttr: { title: "Actualizar" },
                        onClick: function () {
                            Maestro_Referencias_Obtener();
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
				            ReferenciasIrAGestion();
				            $rootScope.nuevaReferencias();
				        }
				    }
				})
            },
            onFocusedRowChanged: function (e) {
                try {
                    CodigoReferenciasGlobal = e.row.key;
                } catch (e) {
                    $("#gridReferencias").dxDataGrid("instance").refresh();
                }
            },
            columns: [
			    {
			        caption: "Gestión",
			        width: 51,
			        showInColumnChooser: false,
			        allowExporting: false,
			        cellTemplate: function (container, options) {

			            Editar = (Editar == true || Editar == "visibility") ? "visibility" : "hidden";
			            Eliminar = (Eliminar == true || Eliminar == "visibility") ? "visibility" : "hidden";

			            $("<div>")
						    .append(
							    $("<a style='display: inline-block; text-decoration: none;  margin-right:10px; text-decoration: none; visibility:" + Editar + " '  title='Editar' class='dx-link dx-link-edit dx-icon-edit' ></a>&nbsp;&nbsp; ").dxButton({
							        elementAttr: { title: "Editar" },
							        onClick: function () {
							            ReferenciasIrAGestion();
							            $rootScope.editarReferencias(options.data);
							        }
							    }).removeClass("dx-button dx-button-normal dx-widget")
					    )
					    .append(
							    $("<a style='display: inline-block; text-decoration: none; visibility:" + Eliminar + "' class='dx-link dx-link-delete dx-icon-trash'></a>&nbsp;&nbsp;").dxButton({
							        elementAttr: { title: "Eliminar" },
							        elementAttr: { title: "Eliminar" },
							        onClick: function () {
							            //Eliminar
							            LoadSwalConfirm('error', 'Proceso', '¿Desea eliminar el registro ' + options.data.StrIdReferencia + '?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.EliminarReferencias, options.data.StrIdReferencia);
							        }
							    }).removeClass("dx-button dx-button-normal dx-widget")
					    )
						    .append($(""))
						    .appendTo(container);
			        }
			    },
				{
				    caption: 'Código',
                    dataType: 'string',
				    dataField: 'StrIdReferencia'
				},
                {
                    caption: 'Descripcion',
                    dataType: 'string',
                    dataField: 'StrDescripcion'
                },
                {
                    caption: 'Marca',
                    dataType: 'string',
                    dataField: 'StrMarca',
                    lookup: {
                        dataSource: DevExpress.data.AspNet.createStore({
                            loadUrl: sessionStorage.getItem("RutaServicios") + '/api/ReferenciaMarca/ConsultarNew?valida_permiso=false',
                            loadParams: { select: "['StrIdReferenciaMarca','StrDescripcion']" },
                            onBeforeSend: function (method, ajaxOptions) {
                                ajaxOptions.headers = {
                                    'Authorization': 'Bearer ' + sessionStorage.getItem("Token")
                                };
                            }
                        }),
                        valueExpr: 'StrIdReferenciaMarca',
                        displayExpr: 'StrIdReferenciaMarca'
                    }
                },
                {
                    caption: 'Linea',
                    dataType: 'string',
                    dataField: 'StrLinea',
                    lookup: {
                        dataSource: DevExpress.data.AspNet.createStore({
                            loadUrl: sessionStorage.getItem("RutaServicios") + '/api/ReferenciaLinea/ConsultarNew?valida_permiso=false',
                            loadParams: { select: "['StrIdReferenciaLinea','StrDescripcion']" },
                            onBeforeSend: function (method, ajaxOptions) {
                                ajaxOptions.headers = {
                                    'Authorization': 'Bearer ' + sessionStorage.getItem("Token")
                                };
                            }
                        }),
                        valueExpr: 'StrIdReferenciaLinea',
                        displayExpr: 'StrIdReferenciaLinea'
                    }
                },
                {
                    caption: 'Tercero',
                    dataType: 'string',
                    dataField: 'StrProveedor',
                    lookup: {
                        dataSource: DevExpress.data.AspNet.createStore({
                            loadUrl: sessionStorage.getItem("RutaServicios") + '/api/Terceros/Obtener?valida_permiso=false',
                            loadParams: { select: "['StrIdTercero','StrNombre']" },
                            onBeforeSend: function (method, ajaxOptions) {
                                ajaxOptions.headers = {
                                    'Authorization': 'Bearer ' + sessionStorage.getItem("Token")
                                };
                            }
                        }),
                        valueExpr: 'StrIdTercero',
                        displayExpr: 'StrIdTercero'
                    }
                },
                {
                    caption: 'Modelo',
                    dataType: 'string',
                    dataField: 'StrModelo'
                },
                {
                    caption: 'Serie',
                    dataType: 'string',
                    dataField: 'StrSerie'
                },
                {
                    caption: 'Motor',
                    dataType: 'string',
                    dataField: 'StrMotor'
                },
                {
                    caption: 'Chasis',
                    dataType: 'string',
                    dataField: 'StrChasis'
                },
                {
                    caption: 'Capacidad',
                    dataType: 'string',
                    dataField: 'StrCapacidad'
                },
                {
                    caption: 'Validación',
                    dataType: 'boolean',
                    dataField: 'IntValidacion',
                    lookup: {
                        dataSource: listaValidaciones,
                        valueExpr: 'ID',
                        displayExpr: 'ID'
                    }
                },
                {
                    caption: 'C. Actual',
                    dataType: 'number',
                    dataField: 'IntControlActual'
                },
                {
                    caption: 'Mastil',
                    dataType: 'string',
                    dataField: 'StrMastil'
                },
                {
                    caption: 'Control',
                    dataType: 'number',
                    dataField: 'IntControl'
                },
                //{
                //    caption: 'DatFecha',
                //    dataField: 'DatFecha'
                //},
                {
                    caption: 'T. Combustible',
                    dataType: 'string',
                    dataField: 'StrTipoCombustible'
                },
                //{
                //    caption: 'IntControlMes',
                //    dataField: 'IntControlMes'
                //},
                {
                    caption: 'Fecha',
                    dataType: 'date',
                    dataField: 'DatFechaControl',
                    format: "yyyy-MM-dd"
                },
                {
                    caption: 'Marcado',
                    dataType: 'boolean',
                    dataField: 'IntMarcado'
                },
                //{
                //    caption: 'StrAnoFab',
                //    dataField: 'StrAnoFab'
                //},
                {
                    caption: 'Fecha 1',
                    dataType: 'date',
                    dataField: 'DatFecha1',
                    format: "yyyy-MM-dd"
                },
                {
                    caption: 'Fecha 2',
                    dataType: 'date',
                    dataField: 'DatFecha2',
                    format: "yyyy-MM-dd"
                },
                {
                    caption: 'Fecha 3',
                    dataType: 'date',
                    dataField: 'DatFecha3',
                    format: "yyyy-MM-dd"
                },
                {
                    caption: 'Fecha 4',
                    dataType: 'date',
                    dataField: 'DatFecha4',
                    format: "yyyy-MM-dd"
                },

            ]
        });
    }

    //Eliminar Referencias
    $rootScope.EliminarReferencias = function (Referencias) {
        SrvReferencias.Eliminar(Referencias).then(function (data) {
            AlmacenReferencias.push([{
                type: "remove",
                key: Referencias
            }]);

            DevExpress.ui.notify("Registro eliminado con éxito", 'success', 3000);
        });
    }

    // Botón actualizar
    $("#BtnActualizarReferencias").dxButton({
        icon: "refresh", elementAttr: { title: "Actualizar" },
        onClick: function (e) {
            Maestro_Referencias_Obtener();
        }
    });

    //Carga los Datos al array
    $rootScope.cargarReferencias = function (data) {
        if (data != "") {
            data.forEach(function (d) {
                Referencias_Storage = d;
                AlmacenReferencias.push([{ type: "insert", data: Referencias_Storage }]);
            });
        }
        //$("#gridReferencias").dxDataGrid("instance").refresh();
    }
});

//Controlador de gestión de la Referencias
app.controller('GestionReferenciasController', function GestionReferenciasController($scope, $rootScope, $location, SrvComboTabla, SrvListaGenerica, SrvReferencias, SrvReferenciaMarca) {


		Proceso = "Nuevo";

    var ValidarGestionReferencias = "ValidarGestionReferencias";
    $("#validacion_Referencias").dxValidationSummary(
	{
	    validationGroup: ValidarGestionReferencias
	});

    // Código
    $('#txtReferencias_StrIdReferencia').dxTextBox({
        tabIndex: codpermiso_Referencias + '00',
        accessKey: 'Referencias_StrIdReferencia',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Referencias_StrIdReferencia = data.value;

            // Validar campo vacío
            if (Datos_Referencias_StrIdReferencia == '' || Datos_Referencias_StrIdReferencia == null) {
                $('#txtReferencias_StrIdReferencia').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionReferencias,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Código requerido.'
                    },
                    {
                        type: "stringLength",
                        max: 50,
                        min: 1,
                        message: "Código permite máximo 50 caracteres."
                    }
                    ]
                });
            }
        },
        //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
        onFocusOut: function (data) {
            if (Proceso == 'Nuevo') {
                MaestroExiste_v2(AlmacenReferencias, 'StrIdReferencia', data.component._changedValue, 'Referencias');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionReferencias,
        validationRules: [
        {
            type: 'required',
            message: 'Código requerido.'
        },
        {
            type: "stringLength",
            max: 50,
            min: 1,
            message: "Código permite máximo 50 caracteres."
        }
        ]
    });

    $('#txtReferencias_Concatena').dxCheckBox({
        text: 'Concatena',
        tabIndex: codpermiso_Referencias + '01',
        accessKey: 'Referencias_Concatena',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Referencias_Concatena = data.value;
            var marca = $('#txtReferencias_StrMarca').dxLookup("instance").option().displayValue
            var linea = $('#txtReferencias_StrLinea').dxLookup("instance").option().displayValue


            if (data.value == true) {
                $('#txtReferencias_StrDescripcion').dxTextBox({
                    value: ((marca != undefined) ? marca : "") + " " + ((linea != undefined) ? linea : "") + " " + ((Datos_Referencias_StrModelo != undefined) ? Datos_Referencias_StrModelo : "")
                });
            }
            // Validar campo vacío
            if (Datos_Referencias_Concatena == '' || Datos_Referencias_Concatena == null) {
                $('#txtReferencias_Concatena').dxCheckBox({}).dxValidator({
                    validationGroup: ValidarGestionReferencias
                });
            }
        }
    })

    $('#txtReferencias_StrDescripcion').dxTextBox({
        tabIndex: codpermiso_Referencias + '02',
        accessKey: 'Referencias_StrDescripcion',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Referencias_StrDescripcion = data.value;

            // Validar campo vacío
            if (Datos_Referencias_StrDescripcion == '' || Datos_Referencias_StrDescripcion == null) {
                $('#txtReferencias_StrDescripcion').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionReferencias
                });
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionReferencias
    });

    CargarListaLookup("/api/ReferenciaMarca/ConsultarNew?valida_permiso=false", "txtReferencias_StrMarca", "", "StrIdReferenciaMarca", "StrDescripcion", 271070603);
    $('#txtReferencias_StrMarca').dxLookup({
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        accessKey: 'Referencias_StrMarca',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Referencias_StrMarca = data.value;
            // Validar campo vacío
            if (Datos_Referencias_StrMarca == '' || Datos_Referencias_StrMarca == null) {
                $('#txtReferencias_StrMarca').dxLookup({}).dxValidator({
                    validationGroup: ValidarGestionReferencias
                });
            }

            var marca = $('#txtReferencias_StrMarca').dxLookup("instance").option().displayValue
            var linea = $('#txtReferencias_StrLinea').dxLookup("instance").option().displayValue


            if (Datos_Referencias_Concatena == true) {
                $('#txtReferencias_StrDescripcion').dxTextBox({
                    value: ((marca != undefined) ? marca : "") + " " + ((linea != undefined) ? linea : "") + " " + ((Datos_Referencias_StrModelo != undefined) ? Datos_Referencias_StrModelo : "")
                });
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionReferencias
    });

    $('#txtReferencias_StrModelo').dxTextBox({
        tabIndex: codpermiso_Referencias + '06',
        accessKey: 'Referencias_StrModelo',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Referencias_StrModelo = data.value;

            // Validar campo vacío
            if (Datos_Referencias_StrModelo == '' || Datos_Referencias_StrModelo == null) {
                $('#txtReferencias_StrModelo').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionReferencias,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Modelo requerido.'
                    },
                    {
                        type: "stringLength",
                        max: 50,
                        min: 1,
                        message: "Modelo permite máximo 50 caracteres."
                    }
                    ]
                });
            }

            var marca = $('#txtReferencias_StrMarca').dxLookup("instance").option().displayValue
            var linea = $('#txtReferencias_StrLinea').dxLookup("instance").option().displayValue


            if (Datos_Referencias_Concatena == true) {
                $('#txtReferencias_StrDescripcion').dxTextBox({
                    value: ((marca != undefined) ? marca : "") + " " + ((linea != undefined) ? linea : "") + " " + ((Datos_Referencias_StrModelo != undefined) ? Datos_Referencias_StrModelo : "")
                });
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionReferencias,
        validationRules: [
        {
            type: 'required',
            message: 'Modelo requerido.'
        },
        {
            type: "stringLength",
            max: 50,
            min: 1,
            message: "Modelo permite máximo 50 caracteres."
        }
        ]
    });

    $('#txtReferencias_StrSerie').dxTextBox({
        tabIndex: codpermiso_Referencias + '07',
        accessKey: 'Referencias_StrSerie',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Referencias_StrSerie = data.value;

            // Validar campo vacío
            if (Datos_Referencias_StrSerie == '' || Datos_Referencias_StrSerie == null) {
                $('#txtReferencias_StrSerie').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionReferencias,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Serie requerida.'
                    },
                    {
                        type: "stringLength",
                        max: 50,
                        min: 1,
                        message: "Serie permite máximo 50 caracteres."
                    }
                    ]
                });
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionReferencias,
        validationRules: [
        {
            type: 'required',
            message: 'Serie requerida.'
        },
        {
            type: "stringLength",
            max: 50,
            min: 1,
            message: "Serie permite máximo 50 caracteres."
        }
        ]
    });

    $('#txtReferencias_StrMotor').dxTextBox({
        tabIndex: codpermiso_Referencias + '08',
        accessKey: 'Referencias_StrMotor',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Referencias_StrMotor = data.value;

            // Validar campo vacío
            if (Datos_Referencias_StrMotor == '' || Datos_Referencias_StrMotor == null) {
                $('#txtReferencias_StrMotor').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionReferencias,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Motor requerido.'
                    },
                    {
                        type: "stringLength",
                        max: 50,
                        min: 1,
                        message: "Motor permite máximo 50 caracteres."
                    }
                    ]
                });
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionReferencias,
        validationRules: [
        {
            type: 'required',
            message: 'Motor requerido.'
        },
        {
            type: "stringLength",
            max: 50,
            min: 1,
            message: "Motor permite máximo 50 caracteres."
        }
        ]
    });

    $('#txtReferencias_StrChasis').dxTextBox({
        tabIndex: codpermiso_Referencias + '09',
        accessKey: 'Referencias_StrChasis',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Referencias_StrChasis = data.value;

            // Validar campo vacío
            if (Datos_Referencias_StrChasis == '' || Datos_Referencias_StrChasis == null) {
                $('#txtReferencias_StrChasis').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionReferencias,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Chasis requerido.'
                    },
                    {
                        type: "stringLength",
                        max: 50,
                        min: 1,
                        message: "Chasis permite máximo 50 caracteres."
                    }
                    ]
                });
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionReferencias,
        validationRules: [
        {
            type: 'required',
            message: 'Chasis requerido.'
        },
        {
            type: "stringLength",
            max: 50,
            min: 1,
            message: "Chasis permite máximo 50 caracteres."
        }
        ]
    });

    $('#txtReferencias_StrCapacidad').dxTextBox({
        tabIndex: codpermiso_Referencias + '10',
        accessKey: 'Referencias_StrCapacidad',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Referencias_StrCapacidad = data.value;

            // Validar campo vacío
            if (Datos_Referencias_StrCapacidad == '' || Datos_Referencias_StrCapacidad == null) {
                $('#txtReferencias_StrCapacidad').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionReferencias,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Capacidad requerida.'
                    },
                    {
                        type: "stringLength",
                        max: 50,
                        min: 1,
                        message: "Capacidad permite máximo 50 caracteres."
                    }
                    ]
                });
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionReferencias,
        validationRules: [
        {
            type: 'required',
            message: 'Capacidad requerida.'
        },
        {
            type: "stringLength",
            max: 50,
            min: 1,
            message: "Capacidad permite máximo 50 caracteres."
        }
        ]
    });

    $('#txtReferencias_StrMastil').dxTextBox({
        tabIndex: codpermiso_Referencias + '14',
        accessKey: 'Referencias_StrMastil',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Referencias_StrMastil = data.value;

            // Validar campo vacío
            if (Datos_Referencias_StrMastil == '' || Datos_Referencias_StrMastil == null) {
                $('#txtReferencias_StrMastil').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionReferencias,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Mastil requerido.'
                    },
                    {
                        type: "stringLength",
                        max: 50,
                        min: 1,
                        message: "Mastil permite máximo 50 caracteres."
                    }
                    ]
                });
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionReferencias,
        validationRules: [
        {
            type: 'required',
            message: 'Mastil requerido.'
        },
        {
            type: "stringLength",
            max: 50,
            min: 1,
            message: "Mastil permite máximo 50 caracteres."
        }
        ]
    });

    //$('#txtReferencias_DatFecha').dxTextBox({
    //    tabIndex: codpermiso_Referencias + '9',
    //    accessKey: 'Referencias_DatFecha',
    //    onValueChanged: function (data) {
    //        // Obtener valor campo
    //        Datos_Referencias_DatFecha = data.value;

    //        // Validar campo vacío
    //        if (Datos_Referencias_DatFecha == '' || Datos_Referencias_DatFecha == null) {
    //            $('#txtReferencias_DatFecha').dxTextBox({}).dxValidator({
    //                validationGroup: ValidarGestionReferencias,
    //                //VERIFICAR LAS VALIDACIONES DEL CAMPO
    //                validationRules: [
    //                {
    //                    type: 'required',
    //                    message: 'DatFecha requerido(a)'
    //                },
    //                ]
    //            });
    //        }
    //    },
    //    //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
    //    onFocusOut: function (data) {
    //        if (Proceso == 'Nuevo') {
    //            MaestroExiste_v2(AlmacenReferencias, 'DatFecha', data.component._changedValue, 'Referencias');
    //        }
    //    }
    //}).dxValidator({
    //    validationGroup: ValidarGestionReferencias,
    //    validationRules: [
    //    {
    //        type: 'required',
    //        message: 'DatFecha requerido(a)'
    //    },
    //    ]
    //});

    CargarListaLookup("/api/Terceros/Obtener?valida_permiso=false", "txtReferencias_StrProveedor", "", "StrIdTercero", "StrNombre", 271070605);
    $('#txtReferencias_StrProveedor').dxLookup({
        accessKey: 'Referencias_StrProveedor',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Referencias_StrProveedor = data.value;

            // Validar campo vacío
            if (Datos_Referencias_StrProveedor == '' || Datos_Referencias_StrProveedor == null) {
                $('#txtReferencias_StrProveedor').dxLookup({}).dxValidator({
                    validationGroup: ValidarGestionReferencias,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Proveedor requerido.'
                    },
                    {
                        type: "stringLength",
                        max: 50,
                        min: 1,
                        message: "Proveedor permite máximo 50 caracteres."
                    }
                    ]
                });
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionReferencias,
        validationRules: [
        {
            type: 'required',
            message: 'Proveedor requerido.'
        },
        {
            type: "stringLength",
            max: 50,
            min: 1,
            message: "Proveedor permite máximo 50 caracteres."
        }
        ]
    });

    $('#txtReferencias_IntValidacion').dxLookup({
        dropDownOptions: {
            showTitle: false,
        },
        items: listaValidaciones,
        //placeholder: '[Vacio]',
        valueExpr: 'ID',
        displayExpr: 'Descripcion',
        tabIndex: codpermiso_Referencias + '11',
        accessKey: 'Referencias_IntValidacion',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Referencias_IntValidacion = data.value;

            // Validar campo vacío
            if (Datos_Referencias_IntValidacion == '' || Datos_Referencias_IntValidacion == null) {
                $('#txtReferencias_IntValidacion').dxLookup({}).dxValidator({
                    validationGroup: ValidarGestionReferencias
                });
            }
        },
        onClosed: function (data) {
            setTimeout(function () { $('input[accesskey="Referencias_IntControlActual"]').focus(); }, 100);
        },
    }).dxValidator({
        validationGroup: ValidarGestionReferencias
    });

    $('#txtReferencias_StrTipoCombustible').dxTextBox({
        tabIndex: codpermiso_Referencias + '16',
        accessKey: 'Referencias_StrTipoCombustible',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Referencias_StrTipoCombustible = data.value;

            // Validar campo vacío
            if (Datos_Referencias_StrTipoCombustible == '' || Datos_Referencias_StrTipoCombustible == null) {
                $('#txtReferencias_StrTipoCombustible').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionReferencias,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'T. Combustible requerido.'
                    },
                    {
                        type: "stringLength",
                        max: 50,
                        min: 1,
                        message: "T. Combustible permite máximo 50 caracteres."
                    }
                    ]
                });
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionReferencias,
        validationRules: [
        {
            type: 'required',
            message: 'T. Combustible requerido.'
        },
        {
            type: "stringLength",
            max: 50,
            min: 1,
            message: "T. Combustible permite máximo 50 caracteres."
        }
        ]
    });

    $('#txtReferencias_IntControl').dxNumberBox({
        tabIndex: codpermiso_Referencias + '15',
        accessKey: 'Referencias_IntControl',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Referencias_IntControl = data.value;

            // Validar campo vacío
            if (Datos_Referencias_IntControl == '' || Datos_Referencias_IntControl == null) {
                $('#txtReferencias_IntControl').dxNumberBox({}).dxValidator({
                    validationGroup: ValidarGestionReferencias,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Control requerido.'
                    },
                    ]
                });
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionReferencias,
        validationRules: [
        {
            type: 'required',
            message: 'Control requerido.'
        },
        ]
    });

    $('#txtReferencias_IntControlActual').dxNumberBox({
        tabIndex: codpermiso_Referencias + '13',
        accessKey: 'Referencias_IntControlActual',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Referencias_IntControlActual = data.value;

            // Validar campo vacío
            if (Datos_Referencias_IntControlActual == '' || Datos_Referencias_IntControlActual == null) {
                $('#txtReferencias_IntControlActual').dxNumberBox({}).dxValidator({
                    validationGroup: ValidarGestionReferencias,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'C. Actual requerido.'
                    },
                    ]
                });
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionReferencias,
        validationRules: [
        {
            type: 'required',
            message: 'C. Actual requerido.'
        },
        ]
    });

    //$('#txtReferencias_IntControlMes').dxTextBox({
    //    tabIndex: codpermiso_Referencias + '15',
    //    accessKey: 'Referencias_IntControlMes',
    //    onValueChanged: function (data) {
    //        // Obtener valor campo
    //        Datos_Referencias_IntControlMes = data.value;

    //        // Validar campo vacío
    //        if (Datos_Referencias_IntControlMes == '' || Datos_Referencias_IntControlMes == null) {
    //            $('#txtReferencias_IntControlMes').dxTextBox({}).dxValidator({
    //                validationGroup: ValidarGestionReferencias,
    //                //VERIFICAR LAS VALIDACIONES DEL CAMPO
    //                validationRules: [
    //                {
    //                    type: 'required',
    //                    message: 'IntControlMes requerido(a)'
    //                },
    //                ]
    //            });
    //        }
    //    },
    //    //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
    //    onFocusOut: function (data) {
    //        if (Proceso == 'Nuevo') {
    //            MaestroExiste_v2(AlmacenReferencias, 'IntControlMes', data.component._changedValue, 'Referencias');
    //        }
    //    }
    //}).dxValidator({
    //    validationGroup: ValidarGestionReferencias,
    //    validationRules: [
    //    {
    //        type: 'required',
    //        message: 'IntControlMes requerido(a)'
    //    },
    //    ]
    //});

    $('#txtReferencias_DatFechaControl').dxDateBox({
        tabIndex: codpermiso_Referencias + '17',
        accessKey: 'Referencias_DatFechaControl',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Referencias_DatFechaControl = data.value;

            // Validar campo vacío
            if (Datos_Referencias_DatFechaControl == '' || Datos_Referencias_DatFechaControl == null) {
                $('#txtReferencias_DatFechaControl').dxDateBox({}).dxValidator({
                    validationGroup: ValidarGestionReferencias
                });
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionReferencias
    });

    CargarListaLookup("/api/ReferenciaLinea/ConsultarNew?valida_permiso=false", "txtReferencias_StrLinea", "", "StrIdReferenciaLinea", "StrDescripcion", 271070604);
    $('#txtReferencias_StrLinea').dxLookup({
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        accessKey: 'Referencias_StrLinea',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Referencias_StrLinea = data.value;

            // Validar campo vacío
            if (Datos_Referencias_StrLinea == '' || Datos_Referencias_StrLinea == null) {
                $('#txtReferencias_StrLinea').dxLookup({}).dxValidator({
                    validationGroup: ValidarGestionReferencias
                });
            }

            var marca = $('#txtReferencias_StrMarca').dxLookup("instance").option().displayValue
            var linea = $('#txtReferencias_StrLinea').dxLookup("instance").option().displayValue


            if (Datos_Referencias_Concatena == true) {
                $('#txtReferencias_StrDescripcion').dxTextBox({
                    value: ((marca != undefined) ? marca : "") + " " + ((linea != undefined) ? linea : "") + " " + ((Datos_Referencias_StrModelo != undefined) ? Datos_Referencias_StrModelo : "")
                });
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionReferencias
    });

    //$('#txtReferencias_StrAnoFab').dxTextBox({
    //    tabIndex: codpermiso_Referencias + '18',
    //    accessKey: 'Referencias_StrAnoFab',
    //    onValueChanged: function (data) {
    //        // Obtener valor campo
    //        Datos_Referencias_StrAnoFab = data.value;

    //        // Validar campo vacío
    //        if (Datos_Referencias_StrAnoFab == '' || Datos_Referencias_StrAnoFab == null) {
    //            $('#txtReferencias_StrAnoFab').dxTextBox({}).dxValidator({
    //                validationGroup: ValidarGestionReferencias,
    //                //VERIFICAR LAS VALIDACIONES DEL CAMPO
    //                validationRules: [
    //                {
    //                    type: 'required',
    //                    message: 'StrAnoFab requerido(a)'
    //                },
    //                ]
    //            });
    //        }
    //    },
    //    //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
    //    onFocusOut: function (data) {
    //        if (Proceso == 'Nuevo') {
    //            MaestroExiste_v2(AlmacenReferencias, 'StrAnoFab', data.component._changedValue, 'Referencias');
    //        }
    //    }
    //}).dxValidator({
    //    validationGroup: ValidarGestionReferencias,
    //    validationRules: [
    //    {
    //        type: 'required',
    //        message: 'StrAnoFab requerido(a)'
    //    },
    //    ]
    //});

    $('#txtReferencias_DatFecha1').dxDateBox({
        tabIndex: codpermiso_Referencias + '19',
        accessKey: 'Referencias_DatFecha1',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Referencias_DatFecha1 = data.value;

            // Validar campo vacío
            if (Datos_Referencias_DatFecha1 == '' || Datos_Referencias_DatFecha1 == null) {
                $('#txtReferencias_DatFecha1').dxDateBox({}).dxValidator({
                    validationGroup: ValidarGestionReferencias,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Fecha 1 requerida.'
                    },
                    ]
                });
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionReferencias,
        validationRules: [
        {
            type: 'required',
            message: 'Fecha 1 requerida.'
        },
        ]
    });

    $('#txtReferencias_DatFecha2').dxDateBox({
        tabIndex: codpermiso_Referencias + '20',
        accessKey: 'Referencias_DatFecha2',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Referencias_DatFecha2 = data.value;

            // Validar campo vacío
            if (Datos_Referencias_DatFecha2 == '' || Datos_Referencias_DatFecha2 == null) {
                $('#txtReferencias_DatFecha2').dxDateBox({}).dxValidator({
                    validationGroup: ValidarGestionReferencias,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Fecha 2 requerida.'
                    },
                    ]
                });
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionReferencias,
        validationRules: [
        {
            type: 'required',
            message: 'Fecha 2 requerida.'
        },
        ]
    });

    $('#txtReferencias_DatFecha3').dxDateBox({
        tabIndex: codpermiso_Referencias + '21',
        accessKey: 'Referencias_DatFecha3',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Referencias_DatFecha3 = data.value;

            // Validar campo vacío
            if (Datos_Referencias_DatFecha3 == '' || Datos_Referencias_DatFecha3 == null) {
                $('#txtReferencias_DatFecha3').dxDateBox({}).dxValidator({
                    validationGroup: ValidarGestionReferencias,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Fecha 3 requerida.'
                    },
                    ]
                });
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionReferencias,
        validationRules: [
        {
            type: 'required',
            message: 'Fecha 3 requerida.'
        },
        ]
    });

    $('#txtReferencias_DatFecha4').dxDateBox({
        tabIndex: codpermiso_Referencias + '22',
        accessKey: 'Referencias_DatFecha4',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Referencias_DatFecha4 = data.value;

            // Validar campo vacío
            if (Datos_Referencias_DatFecha4 == '' || Datos_Referencias_DatFecha4 == null) {
                $('#txtReferencias_DatFecha4').dxDateBox({}).dxValidator({
                    validationGroup: ValidarGestionReferencias,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Fecha 4 requerida.'
                    },
                    ]
                });
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionReferencias,
        validationRules: [
        {
            type: 'required',
            message: 'Fecha 4 requerida.'
        },
        ]
    });

    $('#txtReferencias_IntMarcado').dxCheckBox({
        text: 'Marcado',
        tabIndex: codpermiso_Referencias + '18',
        accessKey: 'Referencias_IntMarcado',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Referencias_IntMarcado = data.value;

            // Validar campo vacío
            if (Datos_Referencias_IntMarcado == '' || Datos_Referencias_IntMarcado == null) {
                $('#txtReferencias_IntMarcado').dxCheckBox({}).dxValidator({
                    validationGroup: ValidarGestionReferencias
                });
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionReferencias
    });



    // Botón Guardar
    $("#BtnGuardarReferencias").dxButton({
        tabIndex: codpermiso_Referencias + '23',
        icon: 'save',
        text: "Guardar",
        type: "default",
        validationGroup: ValidarGestionReferencias,
        onClick: function (e) {
            
            // Validar campo vacío
            if (Datos_Referencias_StrIdReferencia == '' || Datos_Referencias_StrIdReferencia == null) {
                $('#txtReferencias_StrIdReferencia').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionReferencias,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Código requerido.'
                    },
                    {
                        type: "stringLength",
                        max: 50,
                        min: 1,
                        message: "Código permite máximo 50 caracteres."
                    }
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_Referencias_StrModelo == '' || Datos_Referencias_StrModelo == null) {
                $('#txtReferencias_StrModelo').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionReferencias,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Modelo requerido.'
                    },
                    {
                        type: "stringLength",
                        max: 50,
                        min: 1,
                        message: "Modelo permite máximo 50 caracteres."
                    }
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_Referencias_StrSerie == '' || Datos_Referencias_StrSerie == null) {
                $('#txtReferencias_StrSerie').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionReferencias,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Serie requerida.'
                    },
                    {
                        type: "stringLength",
                        max: 50,
                        min: 1,
                        message: "Serie permite máximo 50 caracteres."
                    }
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_Referencias_StrMotor == '' || Datos_Referencias_StrMotor == null) {
                $('#txtReferencias_StrMotor').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionReferencias,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Motor requerido.'
                    },
                    {
                        type: "stringLength",
                        max: 50,
                        min: 1,
                        message: "Motor permite máximo 50 caracteres."
                    }
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_Referencias_StrChasis == '' || Datos_Referencias_StrChasis == null) {
                $('#txtReferencias_StrChasis').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionReferencias,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Chasis requerido.'
                    },
                    {
                        type: "stringLength",
                        max: 50,
                        min: 1,
                        message: "Chasis permite máximo 50 caracteres."
                    }
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_Referencias_StrCapacidad == '' || Datos_Referencias_StrCapacidad == null) {
                $('#txtReferencias_StrCapacidad').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionReferencias,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Capacidad requerida.'
                    },
                    {
                        type: "stringLength",
                        max: 50,
                        min: 1,
                        message: "Capacidad permite máximo 50 caracteres."
                    }
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_Referencias_StrMastil == '' || Datos_Referencias_StrMastil == null) {
                $('#txtReferencias_StrMastil').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionReferencias,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Mastil requerido.'
                    },
                    {
                        type: "stringLength",
                        max: 50,
                        min: 1,
                        message: "Mastil permite máximo 50 caracteres."
                    }
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_Referencias_StrProveedor == '' || Datos_Referencias_StrProveedor == null) {
                $('#txtReferencias_StrProveedor').dxLookup({}).dxValidator({
                    validationGroup: ValidarGestionReferencias,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Proveedor requerido.'
                    },
                    {
                        type: "stringLength",
                        max: 50,
                        min: 1,
                        message: "Proveedor permite máximo 50 caracteres."
                    }
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_Referencias_StrTipoCombustible == '' || Datos_Referencias_StrTipoCombustible == null) {
                $('#txtReferencias_StrTipoCombustible').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionReferencias,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'T. Combustible requerido.'
                    },
                    {
                        type: "stringLength",
                        max: 50,
                        min: 1,
                        message: "T. Combustible permite máximo 50 caracteres."
                    }
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_Referencias_IntControl == '' || Datos_Referencias_IntControl == null) {
                $('#txtReferencias_IntControl').dxNumberBox({}).dxValidator({
                    validationGroup: ValidarGestionReferencias,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Control requerido.'
                    },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_Referencias_IntControlActual == '' || Datos_Referencias_IntControlActual == null) {
                $('#txtReferencias_IntControlActual').dxNumberBox({}).dxValidator({
                    validationGroup: ValidarGestionReferencias,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'C. Actual requerido.'
                    },
                    ]
                });
            }

            //// Validar campo vacío
            //if (Datos_Referencias_DatFechaControl == '' || Datos_Referencias_DatFechaControl == null) {
            //    $('#txtReferencias_DatFechaControl').dxDateBox({}).dxValidator({
            //        validationGroup: ValidarGestionReferencias,
            //        //VERIFICAR LAS VALIDACIONES DEL CAMPO
            //        validationRules: [
            //        {
            //            type: 'required',
            //            message: 'Fecha requerida.'
            //        },
            //        ]
            //    });
            //}

            // Validar campo vacío
            if (Datos_Referencias_DatFecha1 == '' || Datos_Referencias_DatFecha1 == null) {
                $('#txtReferencias_DatFecha1').dxDateBox({}).dxValidator({
                    validationGroup: ValidarGestionReferencias,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Fecha 1 requerida.'
                    },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_Referencias_DatFecha2 == '' || Datos_Referencias_DatFecha2 == null) {
                $('#txtReferencias_DatFecha2').dxDateBox({}).dxValidator({
                    validationGroup: ValidarGestionReferencias,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Fecha 2 requeridq.'
                    },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_Referencias_DatFecha3 == '' || Datos_Referencias_DatFecha3 == null) {
                $('#txtReferencias_DatFecha3').dxDateBox({}).dxValidator({
                    validationGroup: ValidarGestionReferencias,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Fecha 3 requerida.'
                    },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_Referencias_DatFecha4 == '' || Datos_Referencias_DatFecha4 == null) {
                $('#txtReferencias_DatFecha4').dxDateBox({}).dxValidator({
                    validationGroup: ValidarGestionReferencias,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Fecha 4 requerida.'
                    },
                    ]
                });
            }

            var result = e.validationGroup.validate();
            if (result.isValid) {
                GuardarReferencias();
            }
        }
    });

    // Guardar Referencias
    function GuardarReferencias() {
        //Nuevo
        if (Proceso == "Nuevo") {

            if (Datos_Referencias_IntMarcado == true) {
                Datos_Referencias_IntMarcado = 1;
            } else {
                Datos_Referencias_IntMarcado = 0;
            }

            if (Datos_Referencias_IntControlMes == null) {
                Datos_Referencias_IntControlMes = 0;
            }
            
            if (Datos_Referencias_StrAnoFab == null || Datos_Referencias_StrAnoFab == "") {
                Datos_Referencias_StrAnoFab = "0000";
            }

            //Concatenar descripcion del registro
            if (Datos_Referencias_Concatena == true) {
                Datos_Referencias_StrDescripcion = $('#txtReferencias_StrMarca').dxLookup("instance").option().displayValue + " " + $('#txtReferencias_StrLinea').dxLookup("instance").option().displayValue
                + " " + Datos_Referencias_StrModelo;
            } else {
                if (Datos_Referencias_StrDescripcion == null) {
                    Datos_Referencias_StrDescripcion = "Agregue una descripción";
                } else {
                    Datos_Referencias_StrDescripcion = Datos_Referencias_StrDescripcion;
                }
            }

            var ObjReferencias = ({
                StrIdReferencia: Datos_Referencias_StrIdReferencia,
                StrDescripcion: Datos_Referencias_StrDescripcion,
                StrMarca: Datos_Referencias_StrMarca,
                StrModelo: Datos_Referencias_StrModelo,
                StrSerie: Datos_Referencias_StrSerie,
                StrMotor: Datos_Referencias_StrMotor,
                StrChasis: Datos_Referencias_StrChasis,
                StrCapacidad: Datos_Referencias_StrCapacidad,
                StrMastil: Datos_Referencias_StrMastil,
                DatFecha: Datos_Referencias_DatFecha,
                StrProveedor: Datos_Referencias_StrProveedor,
                IntValidacion: Datos_Referencias_IntValidacion,
                StrTipoCombustible: Datos_Referencias_StrTipoCombustible,
                IntControl: Datos_Referencias_IntControl,
                IntControlActual: Datos_Referencias_IntControlActual,
                IntControlMes: Datos_Referencias_IntControlMes,
                DatFechaControl: Datos_Referencias_DatFechaControl,
                StrLinea: Datos_Referencias_StrLinea,
                StrAnoFab: Datos_Referencias_StrAnoFab,
                DatFecha1: Datos_Referencias_DatFecha1,
                DatFecha2: Datos_Referencias_DatFecha2,
                DatFecha3: Datos_Referencias_DatFecha3,
                DatFecha4: Datos_Referencias_DatFecha4,
                IntMarcado: Datos_Referencias_IntMarcado,

            });

            SrvReferencias.Guardar(ObjReferencias).then(function (data) {
                data = data.Datos;
                var NuevaReferencias = [{
                    StrIdReferencia: data.StrIdReferencia,
                    StrDescripcion: data.StrDescripcion,
                    StrMarca: data.StrMarca,
                    StrModelo: data.StrModelo,
                    StrSerie: data.StrSerie,
                    StrMotor: data.StrMotor,
                    StrChasis: data.StrChasis,
                    StrCapacidad: data.StrCapacidad,
                    StrMastil: data.StrMastil,
                    DatFecha: data.DatFecha,
                    StrProveedor: data.StrProveedor,
                    IntValidacion: data.IntValidacion,
                    StrTipoCombustible: data.StrTipoCombustible,
                    IntControl: data.IntControl,
                    IntControlActual: data.IntControlActual,
                    IntControlMes: data.IntControlMes,
                    DatFechaControl: data.DatFechaControl,
                    StrLinea: data.StrLinea,
                    StrAnoFab: data.StrAnoFab,
                    DatFecha1: data.DatFecha1,
                    DatFecha2: data.DatFecha2,
                    DatFecha3: data.DatFecha3,
                    DatFecha4: data.DatFecha4,
                    IntMarcado: data.IntMarcado,

                }];

                CodigoReferenciasGlobal = data.StrIdReferencia;
                $rootScope.cargarReferencias(NuevaReferencias);
                FocoRegistro(data.StrIdReferencia);
                //$("#gridReferencias").dxDataGrid("instance").refresh();
                //$("#gridReferencias").dxDataGrid("instance").focus();

                ReferenciasIrAConsulta();
                LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
            }
			, function (response) {
			    $('#Referencias_StrIdReferencia').focus();
			}
			);
        }

        //Editar
        if (Proceso == "Editar") {

            if (Datos_Referencias_IntMarcado == true) {
                Datos_Referencias_IntMarcado = 1;
            } else {
                Datos_Referencias_IntMarcado = 0;
            }

            if (Datos_Referencias_IntControlMes == null) {
                Datos_Referencias_IntControlMes = 0;
            }

            if (Datos_Referencias_StrAnoFab == null || Datos_Referencias_StrAnoFab == "") {
                Datos_Referencias_StrAnoFab = "0000";
            }

            //Concatenar descripcion del registro
            if (Datos_Referencias_Concatena == true) {
                Datos_Referencias_StrDescripcion = $('#txtReferencias_StrMarca').dxLookup("instance").option().displayValue + " " + $('#txtReferencias_StrLinea').dxLookup("instance").option().displayValue
                + " " + Datos_Referencias_StrModelo;
            } else {
                if (Datos_Referencias_StrDescripcion == null) {
                    Datos_Referencias_StrDescripcion = "Agregue una descripción";
                } else {
                    Datos_Referencias_StrDescripcion = Datos_Referencias_StrDescripcion;
                }
            }

            var ObjReferencias = ({
                StrIdReferencia: Datos_Referencias_StrIdReferencia,
                StrDescripcion: Datos_Referencias_StrDescripcion,
                StrMarca: Datos_Referencias_StrMarca,
                StrModelo: Datos_Referencias_StrModelo,
                StrSerie: Datos_Referencias_StrSerie,
                StrMotor: Datos_Referencias_StrMotor,
                StrChasis: Datos_Referencias_StrChasis,
                StrCapacidad: Datos_Referencias_StrCapacidad,
                StrMastil: Datos_Referencias_StrMastil,
                DatFecha: Datos_Referencias_DatFecha,
                StrProveedor: Datos_Referencias_StrProveedor,
                IntValidacion: Datos_Referencias_IntValidacion,
                StrTipoCombustible: Datos_Referencias_StrTipoCombustible,
                IntControl: Datos_Referencias_IntControl,
                IntControlActual: Datos_Referencias_IntControlActual,
                IntControlMes: Datos_Referencias_IntControlMes,
                DatFechaControl: Datos_Referencias_DatFechaControl,
                StrLinea: Datos_Referencias_StrLinea,
                StrAnoFab: Datos_Referencias_StrAnoFab,
                DatFecha1: Datos_Referencias_DatFecha1,
                DatFecha2: Datos_Referencias_DatFecha2,
                DatFecha3: Datos_Referencias_DatFecha3,
                DatFecha4: Datos_Referencias_DatFecha4,
                IntMarcado: Datos_Referencias_IntMarcado,

            });
            SrvReferencias.Editar(ObjReferencias, CodigoReferenciasGlobal).then(function (data) {
                data = data.Datos;
                var ReferenciasActualizada = {
                    StrIdReferencia: data.StrIdReferencia,
                    StrDescripcion: data.StrDescripcion,
                    StrMarca: data.StrMarca,
                    StrModelo: data.StrModelo,
                    StrSerie: data.StrSerie,
                    StrMotor: data.StrMotor,
                    StrChasis: data.StrChasis,
                    StrCapacidad: data.StrCapacidad,
                    StrMastil: data.StrMastil,
                    DatFecha: data.DatFecha,
                    StrProveedor: data.StrProveedor,
                    IntValidacion: data.IntValidacion,
                    StrTipoCombustible: data.StrTipoCombustible,
                    IntControl: data.IntControl,
                    IntControlActual: data.IntControlActual,
                    IntControlMes: data.IntControlMes,
                    DatFechaControl: data.DatFechaControl,
                    StrLinea: data.StrLinea,
                    StrAnoFab: data.StrAnoFab,
                    DatFecha1: data.DatFecha1,
                    DatFecha2: data.DatFecha2,
                    DatFecha3: data.DatFecha3,
                    DatFecha4: data.DatFecha4,
                    IntMarcado: data.IntMarcado,

                };

                //Si solo cambio datos de la Referencias, entonces solo hacemos update
                AlmacenReferencias.push([{
                    type: "update",
                    key: CodigoReferenciasGlobal,
                    data: ReferenciasActualizada
                }]);

                CodigoReferenciasGlobal = data.StrIdReferencia;
                limpiarReferencias();
                FocoRegistro(data.StrIdReferencia);
                //$("#gridReferencias").dxDataGrid("instance").refresh();
                //$("#gridReferencias").dxDataGrid("instance").focus();
                LoadSwalBasic('success', 'Notificación', 'Registro actualizado correctamente.', 'btn btn-success', 'Aceptar');

                ReferenciasIrAConsulta();
            }, function (response) {
                $('#Referencias_StrIdReferencia').focus();
            });
        }

    }

    function FocoRegistro(registro) {
        setTimeout(function () {
            $("#gridReferencias").dxDataGrid({ focusedRowKey: registro });
        }, 500);
    }

    //Nuevo
    $rootScope.nuevaReferencias = function () {
        // Limpiar formulario
        limpiarReferencias();

        Proceso = "Nuevo";

        $('input[accesskey="Referencias_StrIdReferencia"]').attr('id', 'Referencias_StrIdReferencia');
        $('#Referencias_StrIdReferencia').focus();

    }

    //Editar
    $rootScope.editarReferencias = function (data) {
        CodigoReferenciasGlobal = data.StrIdReferencia;
        //MODIFICAR EL SEGUNDO PARAMETRO SEGUN SEA EL CASO (BLOQUEO)
        Set_Referencias_StrIdReferencia(data.StrIdReferencia, true);
        Set_Referencias_StrDescripcion(data.StrDescripcion, false);
        Set_Referencias_StrMarca(data.StrMarca, false);
        Set_Referencias_StrModelo(data.StrModelo, false);
        Set_Referencias_StrSerie(data.StrSerie, false);
        Set_Referencias_StrMotor(data.StrMotor, false);
        Set_Referencias_StrChasis(data.StrChasis, false);
        Set_Referencias_StrCapacidad(data.StrCapacidad, false);
        Set_Referencias_StrMastil(data.StrMastil, false);
        Set_Referencias_DatFecha(data.DatFecha, false);
        Set_Referencias_StrProveedor(data.StrProveedor, false);
        Set_Referencias_IntValidacion(data.IntValidacion, false);
        Set_Referencias_StrTipoCombustible(data.StrTipoCombustible, false);
        Set_Referencias_IntControl(data.IntControl, false);
        Set_Referencias_IntControlActual(data.IntControlActual, false);
        Set_Referencias_IntControlMes(data.IntControlMes, false);
        Set_Referencias_DatFechaControl(data.DatFechaControl, false);
        Set_Referencias_StrLinea(data.StrLinea, false);
        Set_Referencias_StrAnoFab(data.StrAnoFab, false);
        Set_Referencias_DatFecha1(data.DatFecha1, false);
        Set_Referencias_DatFecha2(data.DatFecha2, false);
        Set_Referencias_DatFecha3(data.DatFecha3, false);
        Set_Referencias_DatFecha4(data.DatFecha4, false);
        Set_Referencias_IntMarcado(data.IntMarcado, false);


        Proceso = "Editar";

        //MODIFICAR "CONTROLADOR_CAMPO" por el campo siguiente que debe tener el focus al editar
        $('input[accesskey="Referencias_StrDescripcion"]').attr('id', 'Referencias_StrDescripcion');
        $('#Referencias_StrDescripcion').focus();

    }

    // Función para limpiar el formulario de Referencias
    limpiarReferencias = function () {
        //AGREGAR EL PARAMETRO FALSE SI SE DESEA DESBLOQUEAR
        Set_Referencias_StrIdReferencia('', false);
        Set_Referencias_Concatena('', false);
        Set_Referencias_StrDescripcion('', false);
        Set_Referencias_StrMarca('', false);
        Set_Referencias_StrModelo('', false);
        Set_Referencias_StrSerie('', false);
        Set_Referencias_StrMotor('', false);
        Set_Referencias_StrChasis('', false);
        Set_Referencias_StrCapacidad('', false);
        Set_Referencias_StrMastil('', false);
        Set_Referencias_DatFecha('', false);
        Set_Referencias_StrProveedor('', false);
        Set_Referencias_IntValidacion('', false);
        Set_Referencias_StrTipoCombustible('', false);
        Set_Referencias_IntControl('', false);
        Set_Referencias_IntControlActual('', false);
        Set_Referencias_IntControlMes('', false);
        Set_Referencias_DatFechaControl('', false);
        Set_Referencias_StrLinea('', false);
        Set_Referencias_StrAnoFab('', false);
        Set_Referencias_DatFecha1('', false);
        Set_Referencias_DatFecha2('', false);
        Set_Referencias_DatFecha3('', false);
        Set_Referencias_DatFecha4('', false);
        Set_Referencias_IntMarcado('', false);


        Proceso = "Nuevo";
        $('.validation-summary-errors').remove();
    }

    $("#BtnCancelarReferencias").dxButton({
        tabIndex: codpermiso_Referencias + '25',
        icon: "close",
        text: "Cerrar",
        type: "normal",
        onClick: function (e) {
            ReferenciasIrAConsulta();
        }
    });

    document.addEventListener('keyup', function (evt) {
        //Validamos tecla F2 para actualizar
        if (evt.key == 'F2' && Editar == "visibility") {
            //Validamos si la clave primaria del maestro esta llena
            if (CodigoReferenciasGlobal != undefined && CodigoReferenciasGlobal != "") {
                AlmacenReferencias.byKey(CodigoReferenciasGlobal).done(function (data) {
                    ReferenciasIrAGestion();
                    $rootScope.editarReferencias(data);
                }).fail(function (error) {
                    console.log(error);
                });
            }
        }
    });
});

// Funciones para asignar valores a los campos
function Set_Referencias_StrIdReferencia(StrIdReferencia_Referencias, deshabilitado) {
    $('#txtReferencias_StrIdReferencia').dxTextBox({ value: StrIdReferencia_Referencias, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Referencias_Concatena(Concatena_Referencias, deshabilitado) {
    $('#txtReferencias_Concatena').dxCheckBox({ value: Concatena_Referencias, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Referencias_StrDescripcion(StrDescripcion_Referencias, deshabilitado) {
    $('#txtReferencias_StrDescripcion').dxTextBox({ value: StrDescripcion_Referencias, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Referencias_StrMarca(StrMarca_Referencias, deshabilitado) {
    $('#txtReferencias_StrMarca').dxLookup({ value: StrMarca_Referencias, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Referencias_StrModelo(StrModelo_Referencias, deshabilitado) {
    $('#txtReferencias_StrModelo').dxTextBox({ value: StrModelo_Referencias, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Referencias_StrSerie(StrSerie_Referencias, deshabilitado) {
    $('#txtReferencias_StrSerie').dxTextBox({ value: StrSerie_Referencias, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Referencias_StrMotor(StrMotor_Referencias, deshabilitado) {
    $('#txtReferencias_StrMotor').dxTextBox({ value: StrMotor_Referencias, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Referencias_StrChasis(StrChasis_Referencias, deshabilitado) {
    $('#txtReferencias_StrChasis').dxTextBox({ value: StrChasis_Referencias, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Referencias_StrCapacidad(StrCapacidad_Referencias, deshabilitado) {
    $('#txtReferencias_StrCapacidad').dxTextBox({ value: StrCapacidad_Referencias, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Referencias_StrMastil(StrMastil_Referencias, deshabilitado) {
    $('#txtReferencias_StrMastil').dxTextBox({ value: StrMastil_Referencias, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Referencias_DatFecha(DatFecha_Referencias, deshabilitado) {
    $('#txtReferencias_DatFecha').dxTextBox({ value: DatFecha_Referencias, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Referencias_StrProveedor(StrProveedor_Referencias, deshabilitado) {
    $('#txtReferencias_StrProveedor').dxLookup({ value: StrProveedor_Referencias, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Referencias_IntValidacion(IntValidacion_Referencias, deshabilitado) {
    $('#txtReferencias_IntValidacion').dxLookup({ value: IntValidacion_Referencias, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Referencias_StrTipoCombustible(StrTipoCombustible_Referencias, deshabilitado) {
    $('#txtReferencias_StrTipoCombustible').dxTextBox({ value: StrTipoCombustible_Referencias, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Referencias_IntControl(IntControl_Referencias, deshabilitado) {
    $('#txtReferencias_IntControl').dxNumberBox({ value: IntControl_Referencias, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Referencias_IntControlActual(IntControlActual_Referencias, deshabilitado) {
    $('#txtReferencias_IntControlActual').dxNumberBox({ value: IntControlActual_Referencias, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Referencias_IntControlMes(IntControlMes_Referencias, deshabilitado) {
    $('#txtReferencias_IntControlMes').dxNumberBox({ value: IntControlMes_Referencias, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Referencias_DatFechaControl(DatFechaControl_Referencias, deshabilitado) {
    $('#txtReferencias_DatFechaControl').dxDateBox({ value: DatFechaControl_Referencias, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Referencias_StrLinea(StrLinea_Referencias, deshabilitado) {
    $('#txtReferencias_StrLinea').dxLookup({ value: StrLinea_Referencias, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Referencias_StrAnoFab(StrAnoFab_Referencias, deshabilitado) {
    $('#txtReferencias_StrAnoFab').dxTextBox({ value: StrAnoFab_Referencias, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Referencias_DatFecha1(DatFecha1_Referencias, deshabilitado) {
    $('#txtReferencias_DatFecha1').dxDateBox({ value: DatFecha1_Referencias, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Referencias_DatFecha2(DatFecha2_Referencias, deshabilitado) {
    $('#txtReferencias_DatFecha2').dxDateBox({ value: DatFecha2_Referencias, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Referencias_DatFecha3(DatFecha3_Referencias, deshabilitado) {
    $('#txtReferencias_DatFecha3').dxDateBox({ value: DatFecha3_Referencias, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Referencias_DatFecha4(DatFecha4_Referencias, deshabilitado) {
    $('#txtReferencias_DatFecha4').dxDateBox({ value: DatFecha4_Referencias, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Referencias_IntMarcado(IntMarcado_Referencias, deshabilitado) {
    $('#txtReferencias_IntMarcado').dxCheckBox({ value: IntMarcado_Referencias, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

const listaValidaciones = [{
    ID: 0,
    Descripcion: 'Ninguna',
}, {
    ID: 1,
    Descripcion: 'Contacto',
}, {
    ID: 2,
    Descripcion: 'Registro',
}];

// Mostrar lista de Referencias
function ReferenciasIrAConsulta() {
    $("#PnlGridReferencias").show();
    $("#PnlGestionReferencias").hide();
}

// Mostrar formulario de gestión de Referencias
function ReferenciasIrAGestion() {
    $("#PnlGridReferencias").hide();
    $("#PnlGestionReferencias").show();
}
