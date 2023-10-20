
//DevExpress.localization.locale(navigator.language);

var FacturaSerie = [];
var Agregar = false;
var Editar = false;
var Eliminar = false;
var CodigoFacturaSerieGlobal;
//MODIFICAR CODIGO DE PERMISO SEGUN EL CASO
var codpermiso_FacturaSerie = "1";

FacturaSerie_Storage = [];
AlmacenFacturaSerie = new DevExpress.data.ArrayStore({
    key: "IdSeguridad",
    data: FacturaSerie_Storage
});

app.controller('ConsultaFacturaSerieController', function ConsultaFacturaSerieController($scope, $rootScope, $location, SrvFacturaSerie) {

    Maestro_FacturaSerie_Obtener();

    function Maestro_FacturaSerie_Obtener() {

        $("#gridFacturaSerie").dxDataGrid({});
        FacturaSerie_Storage = [];
        AlmacenFacturaSerie = new DevExpress.data.ArrayStore({
            key: "IdSeguridad",
            data: FacturaSerie_Storage,
            onPush: function (changes) {
                $("#gridFacturaSerie").dxDataGrid("instance").refresh();
            },
        });
        SrvFacturaSerie.Obtener().then(function (response) {
            $rootScope.consultarFacturaSerie(response);
        });
    }

    $scope.CodigoFacturaSerie;
    //Consultar FacturaSerie
    $rootScope.consultarFacturaSerie = function (data) {

        Agregar = data.Ingresar;
        Editar = data.Editar;
        Eliminar = data.Eliminar;

        data = data.Datos;
        FacturaSerie = data;
        $rootScope.cargarFacturaSerie(FacturaSerie);
        $("#gridFacturaSerie").dxDataGrid({
            dataSource: {
                store: AlmacenFacturaSerie,
                reshapeOnPush: true,
                pushAggregationTimeout: 100,
            },
            "export": {
                enabled: true,
                fileName: "FacturaSerie",
                id: "BtnExportar",
                allowExportSelectedData: false, texts: { exportAll: "Exportar a Excel" }
            },
            rowAlternationEnabled: true,
            showRowLines: true,
            showColumnLines: true,
            showBorders: true,
            focusedRowEnabled: true,
            key: ["IdSeguridad"],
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
                            Maestro_FacturaSerie_Obtener();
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
				            FacturaSerieIrAGestion();
				            $rootScope.nuevaFacturaSerie();
				        }
				    }
				})
            },
            onFocusedRowChanged: function (e) {
                try {
                    CodigoFacturaSerieGlobal = e.row.key;
                } catch (e) {
                    $("#gridFacturaSerie").dxDataGrid("instance").refresh();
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
							            FacturaSerieIrAGestion();
							            $rootScope.editarFacturaSerie(options.data);
							        }
							    }).removeClass("dx-button dx-button-normal dx-widget")
					    )
					    .append(
							    $("<a style='display: inline-block; text-decoration: none; visibility:" + Eliminar + "' class='dx-link dx-link-delete dx-icon-trash'></a>&nbsp;&nbsp;").dxButton({
							        elementAttr: { title: "Eliminar" },
							        elementAttr: { title: "Eliminar" },
							        onClick: function () {
							            //Eliminar
							            LoadSwalConfirm('error', 'Proceso', '¿Desea eliminar el registro ' + options.data.IdSeguridad + '?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.EliminarFacturaSerie, options.data.IdSeguridad);
							        }
							    }).removeClass("dx-button dx-button-normal dx-widget")
					    )
						    .append($(""))
						    .appendTo(container);
			        }
			    },
				{
				    caption: 'StrTercero',
				    dataField: 'StrTercero'
				},
                {
                    caption: 'StrProducto',
                    dataField: 'StrProducto'
                },
                {
                    caption: 'StrLocal',
                    dataField: 'StrLocal'
                },
                {
                    caption: 'StrSerie',
                    dataField: 'StrSerie'
                },
                {
                    caption: 'StrSucursal',
                    dataField: 'StrSucursal'
                },
                {
                    caption: 'StrCCosto',
                    dataField: 'StrCCosto'
                },
                {
                    caption: 'StrSubCCosto',
                    dataField: 'StrSubCCosto'
                },
                {
                    caption: 'DatFechaInicial',
                    dataField: 'DatFechaInicial'
                },
                {
                    caption: 'DatFechaFinal',
                    dataField: 'DatFechaFinal'
                },
                {
                    caption: 'IntCantidad',
                    dataField: 'IntCantidad'
                },
                {
                    caption: 'IntValor',
                    dataField: 'IntValor'
                },
                {
                    caption: 'IntFactor',
                    dataField: 'IntFactor'
                },
                {
                    caption: 'Tipo',
                    dataField: 'Tipo'
                },
                {
                    caption: 'Grupo',
                    dataField: 'Grupo'
                },
                {
                    caption: 'IntDescuento',
                    dataField: 'IntDescuento'
                },
                {
                    caption: 'StrDetalle',
                    dataField: 'StrDetalle'
                },

            ]
        });
    }

    //Eliminar FacturaSerie
    $rootScope.EliminarFacturaSerie = function (FacturaSerie) {
        SrvFacturaSerie.Eliminar(FacturaSerie).then(function (data) {
            AlmacenFacturaSerie.push([{
                type: "remove",
                key: FacturaSerie
            }]);

            DevExpress.ui.notify("Registro eliminado con éxito", 'success', 3000);
        });
    }

    // Botón actualizar
    $("#BtnActualizarFacturaSerie").dxButton({
        icon: "refresh", elementAttr: { title: "Actualizar" },
        onClick: function (e) {
            Maestro_FacturaSerie_Obtener();
        }
    });

    //Carga los Datos al array
    $rootScope.cargarFacturaSerie = function (data) {
        if (data != "") {
            data.forEach(function (d) {
                FacturaSerie_Storage = d;
                AlmacenFacturaSerie.push([{ type: "insert", data: FacturaSerie_Storage }]);
            });
        }
        //$("#gridFacturaSerie").dxDataGrid("instance").refresh();
    }
});

//Controlador de gestión de la FacturaSerie
app.controller('GestionFacturaSerieController', function GestionFacturaSerieController($scope, $rootScope, $location, SrvComboTabla, SrvListaGenerica, SrvFacturaSerie) {

    var Datos_FacturaSerie_StrTercero,
        Datos_FacturaSerie_StrProducto,
        Datos_FacturaSerie_StrLocal,
        Datos_FacturaSerie_StrSerie,
        Datos_FacturaSerie_StrSucursal,
        Datos_FacturaSerie_StrCCosto,
        Datos_FacturaSerie_StrSubCCosto,
        Datos_FacturaSerie_DatFechaInicial,
        Datos_FacturaSerie_DatFechaFinal,
        Datos_FacturaSerie_IntCantidad,
        Datos_FacturaSerie_IntValor,
        Datos_FacturaSerie_IntFactor,
        Datos_FacturaSerie_Tipo,
        Datos_FacturaSerie_Grupo,
        Datos_FacturaSerie_IntDescuento,
        Datos_FacturaSerie_StrDetalle,


		Proceso = "Nuevo";

    var ValidarGestionFacturaSerie = "ValidarGestionFacturaSerie";
    $("#validacion_FacturaSerie").dxValidationSummary(
	{
	    validationGroup: ValidarGestionFacturaSerie
	});

    // Código
    $('#txtFacturaSerie_StrTercero').dxTextBox({
        tabIndex: codpermiso_FacturaSerie + '0',
        accessKey: 'FacturaSerie_StrTercero',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_FacturaSerie_StrTercero = data.value;

            // Validar campo vacío
            if (Datos_FacturaSerie_StrTercero == '' || Datos_FacturaSerie_StrTercero == null) {
                $('#txtFacturaSerie_StrTercero').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionFacturaSerie,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'StrTercero requerido(a)'
                    },
                    ]
                });
            }
        },
        //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
        onFocusOut: function (data) {
            if (Proceso == 'Nuevo') {
                MaestroExiste_v2(AlmacenFacturaSerie, 'StrTercero', data.component._changedValue, 'FacturaSerie');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionFacturaSerie,
        validationRules: [
        {
            type: 'required',
            message: 'StrTercero requerido(a)'
        },
        ]
    });

    $('#txtFacturaSerie_StrProducto').dxTextBox({
        tabIndex: codpermiso_FacturaSerie + '1',
        accessKey: 'FacturaSerie_StrProducto',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_FacturaSerie_StrProducto = data.value;

            // Validar campo vacío
            if (Datos_FacturaSerie_StrProducto == '' || Datos_FacturaSerie_StrProducto == null) {
                $('#txtFacturaSerie_StrProducto').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionFacturaSerie,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'StrProducto requerido(a)'
                    },
                    ]
                });
            }
        },
        //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
        onFocusOut: function (data) {
            if (Proceso == 'Nuevo') {
                MaestroExiste_v2(AlmacenFacturaSerie, 'StrProducto', data.component._changedValue, 'FacturaSerie');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionFacturaSerie,
        validationRules: [
        {
            type: 'required',
            message: 'StrProducto requerido(a)'
        },
        ]
    });

    $('#txtFacturaSerie_StrLocal').dxTextBox({
        tabIndex: codpermiso_FacturaSerie + '2',
        accessKey: 'FacturaSerie_StrLocal',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_FacturaSerie_StrLocal = data.value;

            // Validar campo vacío
            if (Datos_FacturaSerie_StrLocal == '' || Datos_FacturaSerie_StrLocal == null) {
                $('#txtFacturaSerie_StrLocal').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionFacturaSerie,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'StrLocal requerido(a)'
                    },
                    ]
                });
            }
        },
        //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
        onFocusOut: function (data) {
            if (Proceso == 'Nuevo') {
                MaestroExiste_v2(AlmacenFacturaSerie, 'StrLocal', data.component._changedValue, 'FacturaSerie');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionFacturaSerie,
        validationRules: [
        {
            type: 'required',
            message: 'StrLocal requerido(a)'
        },
        ]
    });

    $('#txtFacturaSerie_StrSerie').dxTextBox({
        tabIndex: codpermiso_FacturaSerie + '3',
        accessKey: 'FacturaSerie_StrSerie',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_FacturaSerie_StrSerie = data.value;

            // Validar campo vacío
            if (Datos_FacturaSerie_StrSerie == '' || Datos_FacturaSerie_StrSerie == null) {
                $('#txtFacturaSerie_StrSerie').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionFacturaSerie,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'StrSerie requerido(a)'
                    },
                    ]
                });
            }
        },
        //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
        onFocusOut: function (data) {
            if (Proceso == 'Nuevo') {
                MaestroExiste_v2(AlmacenFacturaSerie, 'StrSerie', data.component._changedValue, 'FacturaSerie');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionFacturaSerie,
        validationRules: [
        {
            type: 'required',
            message: 'StrSerie requerido(a)'
        },
        ]
    });

    $('#txtFacturaSerie_StrSucursal').dxTextBox({
        tabIndex: codpermiso_FacturaSerie + '4',
        accessKey: 'FacturaSerie_StrSucursal',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_FacturaSerie_StrSucursal = data.value;

            // Validar campo vacío
            if (Datos_FacturaSerie_StrSucursal == '' || Datos_FacturaSerie_StrSucursal == null) {
                $('#txtFacturaSerie_StrSucursal').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionFacturaSerie,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'StrSucursal requerido(a)'
                    },
                    ]
                });
            }
        },
        //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
        onFocusOut: function (data) {
            if (Proceso == 'Nuevo') {
                MaestroExiste_v2(AlmacenFacturaSerie, 'StrSucursal', data.component._changedValue, 'FacturaSerie');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionFacturaSerie,
        validationRules: [
        {
            type: 'required',
            message: 'StrSucursal requerido(a)'
        },
        ]
    });

    $('#txtFacturaSerie_StrCCosto').dxTextBox({
        tabIndex: codpermiso_FacturaSerie + '5',
        accessKey: 'FacturaSerie_StrCCosto',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_FacturaSerie_StrCCosto = data.value;

            // Validar campo vacío
            if (Datos_FacturaSerie_StrCCosto == '' || Datos_FacturaSerie_StrCCosto == null) {
                $('#txtFacturaSerie_StrCCosto').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionFacturaSerie,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'StrCCosto requerido(a)'
                    },
                    ]
                });
            }
        },
        //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
        onFocusOut: function (data) {
            if (Proceso == 'Nuevo') {
                MaestroExiste_v2(AlmacenFacturaSerie, 'StrCCosto', data.component._changedValue, 'FacturaSerie');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionFacturaSerie,
        validationRules: [
        {
            type: 'required',
            message: 'StrCCosto requerido(a)'
        },
        ]
    });

    $('#txtFacturaSerie_StrSubCCosto').dxTextBox({
        tabIndex: codpermiso_FacturaSerie + '6',
        accessKey: 'FacturaSerie_StrSubCCosto',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_FacturaSerie_StrSubCCosto = data.value;

            // Validar campo vacío
            if (Datos_FacturaSerie_StrSubCCosto == '' || Datos_FacturaSerie_StrSubCCosto == null) {
                $('#txtFacturaSerie_StrSubCCosto').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionFacturaSerie,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'StrSubCCosto requerido(a)'
                    },
                    ]
                });
            }
        },
        //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
        onFocusOut: function (data) {
            if (Proceso == 'Nuevo') {
                MaestroExiste_v2(AlmacenFacturaSerie, 'StrSubCCosto', data.component._changedValue, 'FacturaSerie');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionFacturaSerie,
        validationRules: [
        {
            type: 'required',
            message: 'StrSubCCosto requerido(a)'
        },
        ]
    });

    $('#txtFacturaSerie_DatFechaInicial').dxTextBox({
        tabIndex: codpermiso_FacturaSerie + '7',
        accessKey: 'FacturaSerie_DatFechaInicial',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_FacturaSerie_DatFechaInicial = data.value;

            // Validar campo vacío
            if (Datos_FacturaSerie_DatFechaInicial == '' || Datos_FacturaSerie_DatFechaInicial == null) {
                $('#txtFacturaSerie_DatFechaInicial').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionFacturaSerie,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'DatFechaInicial requerido(a)'
                    },
                    ]
                });
            }
        },
        //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
        onFocusOut: function (data) {
            if (Proceso == 'Nuevo') {
                MaestroExiste_v2(AlmacenFacturaSerie, 'DatFechaInicial', data.component._changedValue, 'FacturaSerie');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionFacturaSerie,
        validationRules: [
        {
            type: 'required',
            message: 'DatFechaInicial requerido(a)'
        },
        ]
    });

    $('#txtFacturaSerie_DatFechaFinal').dxTextBox({
        tabIndex: codpermiso_FacturaSerie + '8',
        accessKey: 'FacturaSerie_DatFechaFinal',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_FacturaSerie_DatFechaFinal = data.value;

            // Validar campo vacío
            if (Datos_FacturaSerie_DatFechaFinal == '' || Datos_FacturaSerie_DatFechaFinal == null) {
                $('#txtFacturaSerie_DatFechaFinal').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionFacturaSerie,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'DatFechaFinal requerido(a)'
                    },
                    ]
                });
            }
        },
        //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
        onFocusOut: function (data) {
            if (Proceso == 'Nuevo') {
                MaestroExiste_v2(AlmacenFacturaSerie, 'DatFechaFinal', data.component._changedValue, 'FacturaSerie');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionFacturaSerie,
        validationRules: [
        {
            type: 'required',
            message: 'DatFechaFinal requerido(a)'
        },
        ]
    });

    $('#txtFacturaSerie_IntCantidad').dxTextBox({
        tabIndex: codpermiso_FacturaSerie + '9',
        accessKey: 'FacturaSerie_IntCantidad',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_FacturaSerie_IntCantidad = data.value;

            // Validar campo vacío
            if (Datos_FacturaSerie_IntCantidad == '' || Datos_FacturaSerie_IntCantidad == null) {
                $('#txtFacturaSerie_IntCantidad').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionFacturaSerie,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'IntCantidad requerido(a)'
                    },
                    ]
                });
            }
        },
        //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
        onFocusOut: function (data) {
            if (Proceso == 'Nuevo') {
                MaestroExiste_v2(AlmacenFacturaSerie, 'IntCantidad', data.component._changedValue, 'FacturaSerie');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionFacturaSerie,
        validationRules: [
        {
            type: 'required',
            message: 'IntCantidad requerido(a)'
        },
        ]
    });

    $('#txtFacturaSerie_IntValor').dxTextBox({
        tabIndex: codpermiso_FacturaSerie + '10',
        accessKey: 'FacturaSerie_IntValor',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_FacturaSerie_IntValor = data.value;

            // Validar campo vacío
            if (Datos_FacturaSerie_IntValor == '' || Datos_FacturaSerie_IntValor == null) {
                $('#txtFacturaSerie_IntValor').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionFacturaSerie,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'IntValor requerido(a)'
                    },
                    ]
                });
            }
        },
        //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
        onFocusOut: function (data) {
            if (Proceso == 'Nuevo') {
                MaestroExiste_v2(AlmacenFacturaSerie, 'IntValor', data.component._changedValue, 'FacturaSerie');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionFacturaSerie,
        validationRules: [
        {
            type: 'required',
            message: 'IntValor requerido(a)'
        },
        ]
    });

    $('#txtFacturaSerie_IntFactor').dxTextBox({
        tabIndex: codpermiso_FacturaSerie + '11',
        accessKey: 'FacturaSerie_IntFactor',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_FacturaSerie_IntFactor = data.value;

            // Validar campo vacío
            if (Datos_FacturaSerie_IntFactor == '' || Datos_FacturaSerie_IntFactor == null) {
                $('#txtFacturaSerie_IntFactor').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionFacturaSerie,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'IntFactor requerido(a)'
                    },
                    ]
                });
            }
        },
        //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
        onFocusOut: function (data) {
            if (Proceso == 'Nuevo') {
                MaestroExiste_v2(AlmacenFacturaSerie, 'IntFactor', data.component._changedValue, 'FacturaSerie');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionFacturaSerie,
        validationRules: [
        {
            type: 'required',
            message: 'IntFactor requerido(a)'
        },
        ]
    });

    $('#txtFacturaSerie_Tipo').dxTextBox({
        tabIndex: codpermiso_FacturaSerie + '12',
        accessKey: 'FacturaSerie_Tipo',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_FacturaSerie_Tipo = data.value;

            // Validar campo vacío
            if (Datos_FacturaSerie_Tipo == '' || Datos_FacturaSerie_Tipo == null) {
                $('#txtFacturaSerie_Tipo').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionFacturaSerie,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Tipo requerido(a)'
                    },
                    ]
                });
            }
        },
        //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
        onFocusOut: function (data) {
            if (Proceso == 'Nuevo') {
                MaestroExiste_v2(AlmacenFacturaSerie, 'Tipo', data.component._changedValue, 'FacturaSerie');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionFacturaSerie,
        validationRules: [
        {
            type: 'required',
            message: 'Tipo requerido(a)'
        },
        ]
    });

    $('#txtFacturaSerie_Grupo').dxTextBox({
        tabIndex: codpermiso_FacturaSerie + '13',
        accessKey: 'FacturaSerie_Grupo',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_FacturaSerie_Grupo = data.value;

            // Validar campo vacío
            if (Datos_FacturaSerie_Grupo == '' || Datos_FacturaSerie_Grupo == null) {
                $('#txtFacturaSerie_Grupo').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionFacturaSerie,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Grupo requerido(a)'
                    },
                    ]
                });
            }
        },
        //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
        onFocusOut: function (data) {
            if (Proceso == 'Nuevo') {
                MaestroExiste_v2(AlmacenFacturaSerie, 'Grupo', data.component._changedValue, 'FacturaSerie');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionFacturaSerie,
        validationRules: [
        {
            type: 'required',
            message: 'Grupo requerido(a)'
        },
        ]
    });

    $('#txtFacturaSerie_IntDescuento').dxTextBox({
        tabIndex: codpermiso_FacturaSerie + '15',
        accessKey: 'FacturaSerie_IntDescuento',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_FacturaSerie_IntDescuento = data.value;

            // Validar campo vacío
            if (Datos_FacturaSerie_IntDescuento == '' || Datos_FacturaSerie_IntDescuento == null) {
                $('#txtFacturaSerie_IntDescuento').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionFacturaSerie,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'IntDescuento requerido(a)'
                    },
                    ]
                });
            }
        },
        //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
        onFocusOut: function (data) {
            if (Proceso == 'Nuevo') {
                MaestroExiste_v2(AlmacenFacturaSerie, 'IntDescuento', data.component._changedValue, 'FacturaSerie');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionFacturaSerie,
        validationRules: [
        {
            type: 'required',
            message: 'IntDescuento requerido(a)'
        },
        ]
    });

    $('#txtFacturaSerie_StrDetalle').dxTextBox({
        tabIndex: codpermiso_FacturaSerie + '16',
        accessKey: 'FacturaSerie_StrDetalle',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_FacturaSerie_StrDetalle = data.value;

            // Validar campo vacío
            if (Datos_FacturaSerie_StrDetalle == '' || Datos_FacturaSerie_StrDetalle == null) {
                $('#txtFacturaSerie_StrDetalle').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionFacturaSerie,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'StrDetalle requerido(a)'
                    },
                    ]
                });
            }
        },
        //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
        onFocusOut: function (data) {
            if (Proceso == 'Nuevo') {
                MaestroExiste_v2(AlmacenFacturaSerie, 'StrDetalle', data.component._changedValue, 'FacturaSerie');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionFacturaSerie,
        validationRules: [
        {
            type: 'required',
            message: 'StrDetalle requerido(a)'
        },
        ]
    });



    // Botón Guardar
    $("#BtnGuardarFacturaSerie").dxButton({
        tabIndex: codpermiso_FacturaSerie + '16',
        icon: 'save',
        text: "Guardar",
        type: "default",
        validationGroup: ValidarGestionFacturaSerie,
        onClick: function (e) {
            // Validar campo vacío
            if (Datos_FacturaSerie_StrTercero == '' || Datos_FacturaSerie_StrTercero == null) {
                $('#txtFacturaSerie_StrTercero').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionFacturaSerie,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'StrTercero requerido(a)'
                    },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_FacturaSerie_StrProducto == '' || Datos_FacturaSerie_StrProducto == null) {
                $('#txtFacturaSerie_StrProducto').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionFacturaSerie,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'StrProducto requerido(a)'
                    },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_FacturaSerie_StrLocal == '' || Datos_FacturaSerie_StrLocal == null) {
                $('#txtFacturaSerie_StrLocal').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionFacturaSerie,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'StrLocal requerido(a)'
                    },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_FacturaSerie_StrSerie == '' || Datos_FacturaSerie_StrSerie == null) {
                $('#txtFacturaSerie_StrSerie').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionFacturaSerie,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'StrSerie requerido(a)'
                    },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_FacturaSerie_StrSucursal == '' || Datos_FacturaSerie_StrSucursal == null) {
                $('#txtFacturaSerie_StrSucursal').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionFacturaSerie,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'StrSucursal requerido(a)'
                    },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_FacturaSerie_StrCCosto == '' || Datos_FacturaSerie_StrCCosto == null) {
                $('#txtFacturaSerie_StrCCosto').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionFacturaSerie,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'StrCCosto requerido(a)'
                    },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_FacturaSerie_StrSubCCosto == '' || Datos_FacturaSerie_StrSubCCosto == null) {
                $('#txtFacturaSerie_StrSubCCosto').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionFacturaSerie,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'StrSubCCosto requerido(a)'
                    },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_FacturaSerie_DatFechaInicial == '' || Datos_FacturaSerie_DatFechaInicial == null) {
                $('#txtFacturaSerie_DatFechaInicial').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionFacturaSerie,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'DatFechaInicial requerido(a)'
                    },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_FacturaSerie_DatFechaFinal == '' || Datos_FacturaSerie_DatFechaFinal == null) {
                $('#txtFacturaSerie_DatFechaFinal').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionFacturaSerie,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'DatFechaFinal requerido(a)'
                    },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_FacturaSerie_IntCantidad == '' || Datos_FacturaSerie_IntCantidad == null) {
                $('#txtFacturaSerie_IntCantidad').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionFacturaSerie,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'IntCantidad requerido(a)'
                    },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_FacturaSerie_IntValor == '' || Datos_FacturaSerie_IntValor == null) {
                $('#txtFacturaSerie_IntValor').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionFacturaSerie,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'IntValor requerido(a)'
                    },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_FacturaSerie_IntFactor == '' || Datos_FacturaSerie_IntFactor == null) {
                $('#txtFacturaSerie_IntFactor').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionFacturaSerie,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'IntFactor requerido(a)'
                    },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_FacturaSerie_Tipo == '' || Datos_FacturaSerie_Tipo == null) {
                $('#txtFacturaSerie_Tipo').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionFacturaSerie,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Tipo requerido(a)'
                    },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_FacturaSerie_Grupo == '' || Datos_FacturaSerie_Grupo == null) {
                $('#txtFacturaSerie_Grupo').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionFacturaSerie,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Grupo requerido(a)'
                    },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_FacturaSerie_IntDescuento == '' || Datos_FacturaSerie_IntDescuento == null) {
                $('#txtFacturaSerie_IntDescuento').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionFacturaSerie,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'IntDescuento requerido(a)'
                    },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_FacturaSerie_StrDetalle == '' || Datos_FacturaSerie_StrDetalle == null) {
                $('#txtFacturaSerie_StrDetalle').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionFacturaSerie,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'StrDetalle requerido(a)'
                    },
                    ]
                });
            }



            var result = e.validationGroup.validate();
            if (result.isValid) {
                GuardarFacturaSerie();
            }
        }
    });

    // Guardar FacturaSerie
    function GuardarFacturaSerie() {
        //Nuevo
        if (Proceso == "Nuevo") {

            var ObjFacturaSerie = ({
                StrTercero: Datos_FacturaSerie_StrTercero,
                StrProducto: Datos_FacturaSerie_StrProducto,
                StrLocal: Datos_FacturaSerie_StrLocal,
                StrSerie: Datos_FacturaSerie_StrSerie,
                StrSucursal: Datos_FacturaSerie_StrSucursal,
                StrCCosto: Datos_FacturaSerie_StrCCosto,
                StrSubCCosto: Datos_FacturaSerie_StrSubCCosto,
                DatFechaInicial: Datos_FacturaSerie_DatFechaInicial,
                DatFechaFinal: Datos_FacturaSerie_DatFechaFinal,
                IntCantidad: Datos_FacturaSerie_IntCantidad,
                IntValor: Datos_FacturaSerie_IntValor,
                IntFactor: Datos_FacturaSerie_IntFactor,
                Tipo: Datos_FacturaSerie_Tipo,
                Grupo: Datos_FacturaSerie_Grupo,
                IntDescuento: Datos_FacturaSerie_IntDescuento,
                StrDetalle: Datos_FacturaSerie_StrDetalle,

            });

            SrvFacturaSerie.Guardar(ObjFacturaSerie).then(function (data) {
                data = data.Datos;
                var NuevaFacturaSerie = [{
                    StrTercero: data.StrTercero,
                    StrProducto: data.StrProducto,
                    StrLocal: data.StrLocal,
                    StrSerie: data.StrSerie,
                    StrSucursal: data.StrSucursal,
                    StrCCosto: data.StrCCosto,
                    StrSubCCosto: data.StrSubCCosto,
                    DatFechaInicial: data.DatFechaInicial,
                    DatFechaFinal: data.DatFechaFinal,
                    IntCantidad: data.IntCantidad,
                    IntValor: data.IntValor,
                    IntFactor: data.IntFactor,
                    Tipo: data.Tipo,
                    Grupo: data.Grupo,
                    IntDescuento: data.IntDescuento,
                    StrDetalle: data.StrDetalle,

                }];

                CodigoFacturaSerieGlobal = data.IdSeguridad;
                $rootScope.cargarFacturaSerie(NuevaFacturaSerie);
                FocoRegistro(data.IdSeguridad);
                //$("#gridFacturaSerie").dxDataGrid("instance").refresh();
                //$("#gridFacturaSerie").dxDataGrid("instance").focus();

                FacturaSerieIrAConsulta();
                LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
            }
			, function (response) {
			    $('#FacturaSerie_IdSeguridad').focus();
			}
			);
        }

        //Editar
        if (Proceso == "Editar") {

            var ObjFacturaSerie = ({
                StrTercero: Datos_FacturaSerie_StrTercero,
                StrProducto: Datos_FacturaSerie_StrProducto,
                StrLocal: Datos_FacturaSerie_StrLocal,
                StrSerie: Datos_FacturaSerie_StrSerie,
                StrSucursal: Datos_FacturaSerie_StrSucursal,
                StrCCosto: Datos_FacturaSerie_StrCCosto,
                StrSubCCosto: Datos_FacturaSerie_StrSubCCosto,
                DatFechaInicial: Datos_FacturaSerie_DatFechaInicial,
                DatFechaFinal: Datos_FacturaSerie_DatFechaFinal,
                IntCantidad: Datos_FacturaSerie_IntCantidad,
                IntValor: Datos_FacturaSerie_IntValor,
                IntFactor: Datos_FacturaSerie_IntFactor,
                Tipo: Datos_FacturaSerie_Tipo,
                Grupo: Datos_FacturaSerie_Grupo,
                IntDescuento: Datos_FacturaSerie_IntDescuento,
                StrDetalle: Datos_FacturaSerie_StrDetalle,

            });

            SrvFacturaSerie.Editar(ObjFacturaSerie, CodigoFacturaSerieGlobal).then(function (data) {
                data = data.Datos;
                var FacturaSerieActualizada = {
                    StrTercero: data.StrTercero,
                    StrProducto: data.StrProducto,
                    StrLocal: data.StrLocal,
                    StrSerie: data.StrSerie,
                    StrSucursal: data.StrSucursal,
                    StrCCosto: data.StrCCosto,
                    StrSubCCosto: data.StrSubCCosto,
                    DatFechaInicial: data.DatFechaInicial,
                    DatFechaFinal: data.DatFechaFinal,
                    IntCantidad: data.IntCantidad,
                    IntValor: data.IntValor,
                    IntFactor: data.IntFactor,
                    Tipo: data.Tipo,
                    Grupo: data.Grupo,
                    IntDescuento: data.IntDescuento,
                    StrDetalle: data.StrDetalle,

                };

                //Si solo cambio datos de la FacturaSerie, entonces solo hacemos update
                AlmacenFacturaSerie.push([{
                    type: "update",
                    key: CodigoFacturaSerieGlobal,
                    data: FacturaSerieActualizada
                }]);

                CodigoFacturaSerieGlobal = data.IdSeguridad;
                limpiarFacturaSerie();
                FocoRegistro(data.IdSeguridad);
                //$("#gridFacturaSerie").dxDataGrid("instance").refresh();
                //$("#gridFacturaSerie").dxDataGrid("instance").focus();
                LoadSwalBasic('success', 'Notificación', 'Registro actualizado correctamente.', 'btn btn-success', 'Aceptar');

                FacturaSerieIrAConsulta();
            }, function (response) {
                $('#FacturaSerie_IdSeguridad').focus();
            });
        }

    }

    function FocoRegistro(registro) {
        setTimeout(function () {
            $("#gridFacturaSerie").dxDataGrid({ focusedRowKey: registro });
        }, 500);
    }

    //Nuevo
    $rootScope.nuevaFacturaSerie = function () {
        // Limpiar formulario
        limpiarFacturaSerie();

        Proceso = "Nuevo";

        $('input[accesskey="FacturaSerie_IdSeguridad"]').attr('id', 'FacturaSerie_IdSeguridad');
        $('#FacturaSerie_IdSeguridad').focus();

    }

    //Editar
    $rootScope.editarFacturaSerie = function (data) {
        CodigoFacturaSerieGlobal = data.IdSeguridad;
        //MODIFICAR EL SEGUNDO PARAMETRO SEGUN SEA EL CASO (BLOQUEO)
        Set_FacturaSerie_StrTercero(data.StrTercero, true);
        Set_FacturaSerie_StrProducto(data.StrProducto, true);
        Set_FacturaSerie_StrLocal(data.StrLocal, true);
        Set_FacturaSerie_StrSerie(data.StrSerie, true);
        Set_FacturaSerie_StrSucursal(data.StrSucursal, true);
        Set_FacturaSerie_StrCCosto(data.StrCCosto, true);
        Set_FacturaSerie_StrSubCCosto(data.StrSubCCosto, true);
        Set_FacturaSerie_DatFechaInicial(data.DatFechaInicial, true);
        Set_FacturaSerie_DatFechaFinal(data.DatFechaFinal, true);
        Set_FacturaSerie_IntCantidad(data.IntCantidad, true);
        Set_FacturaSerie_IntValor(data.IntValor, true);
        Set_FacturaSerie_IntFactor(data.IntFactor, true);
        Set_FacturaSerie_Tipo(data.Tipo, true);
        Set_FacturaSerie_Grupo(data.Grupo, true);
        Set_FacturaSerie_IntDescuento(data.IntDescuento, true);
        Set_FacturaSerie_StrDetalle(data.StrDetalle, true);


        Proceso = "Editar";

        //MODIFICAR "CONTROLADOR_CAMPO" por el campo siguiente que debe tener el focus al editar
        $('input[accesskey="CONTROLADOR_CAMPO"]').attr('id', 'CONTROLADOR_CAMPO');
        $('#CONTROLADOR_CAMPO').focus();

    }

    // Función para limpiar el formulario de FacturaSerie
    limpiarFacturaSerie = function () {
        //AGREGAR EL PARAMETRO FALSE SI SE DESEA DESBLOQUEAR
        Set_FacturaSerie_StrTercero('', false);
        Set_FacturaSerie_StrProducto('', false);
        Set_FacturaSerie_StrLocal('', false);
        Set_FacturaSerie_StrSerie('', false);
        Set_FacturaSerie_StrSucursal('', false);
        Set_FacturaSerie_StrCCosto('', false);
        Set_FacturaSerie_StrSubCCosto('', false);
        Set_FacturaSerie_DatFechaInicial('', false);
        Set_FacturaSerie_DatFechaFinal('', false);
        Set_FacturaSerie_IntCantidad('', false);
        Set_FacturaSerie_IntValor('', false);
        Set_FacturaSerie_IntFactor('', false);
        Set_FacturaSerie_Tipo('', false);
        Set_FacturaSerie_Grupo('', false);
        Set_FacturaSerie_IntDescuento('', false);
        Set_FacturaSerie_StrDetalle('', false);


        Proceso = "Nuevo";
        $('.validation-summary-errors').remove();
    }

    $("#BtnCancelarFacturaSerie").dxButton({
        tabIndex: codpermiso_FacturaSerie + '17',
        icon: "close",
        text: "Cerrar",
        type: "normal",
        onClick: function (e) {
            FacturaSerieIrAConsulta();
        }
    });

    document.addEventListener('keyup', function (evt) {
        //Validamos tecla F2 para actualizar
        if (evt.key == 'F2' && Editar == "visibility") {
            //Validamos si la clave primaria del maestro esta llena
            if (CodigoFacturaSerieGlobal != undefined && CodigoFacturaSerieGlobal != "") {
                AlmacenFacturaSerie.byKey(CodigoFacturaSerieGlobal).done(function (data) {
                    FacturaSerieIrAGestion();
                    $rootScope.editarFacturaSerie(data);
                }).fail(function (error) {
                    console.log(error);
                });
            }
        }
    });
});

// Funciones para asignar valores a los campos
function Set_FacturaSerie_StrTercero(StrTercero_FacturaSerie, deshabilitado) {
    $('#txtFacturaSerie_StrTercero').dxTextBox({ value: StrTercero_FacturaSerie, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_FacturaSerie_StrProducto(StrProducto_FacturaSerie, deshabilitado) {
    $('#txtFacturaSerie_StrProducto').dxTextBox({ value: StrProducto_FacturaSerie, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_FacturaSerie_StrLocal(StrLocal_FacturaSerie, deshabilitado) {
    $('#txtFacturaSerie_StrLocal').dxTextBox({ value: StrLocal_FacturaSerie, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_FacturaSerie_StrSerie(StrSerie_FacturaSerie, deshabilitado) {
    $('#txtFacturaSerie_StrSerie').dxTextBox({ value: StrSerie_FacturaSerie, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_FacturaSerie_StrSucursal(StrSucursal_FacturaSerie, deshabilitado) {
    $('#txtFacturaSerie_StrSucursal').dxTextBox({ value: StrSucursal_FacturaSerie, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_FacturaSerie_StrCCosto(StrCCosto_FacturaSerie, deshabilitado) {
    $('#txtFacturaSerie_StrCCosto').dxTextBox({ value: StrCCosto_FacturaSerie, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_FacturaSerie_StrSubCCosto(StrSubCCosto_FacturaSerie, deshabilitado) {
    $('#txtFacturaSerie_StrSubCCosto').dxTextBox({ value: StrSubCCosto_FacturaSerie, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_FacturaSerie_DatFechaInicial(DatFechaInicial_FacturaSerie, deshabilitado) {
    $('#txtFacturaSerie_DatFechaInicial').dxTextBox({ value: DatFechaInicial_FacturaSerie, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_FacturaSerie_DatFechaFinal(DatFechaFinal_FacturaSerie, deshabilitado) {
    $('#txtFacturaSerie_DatFechaFinal').dxTextBox({ value: DatFechaFinal_FacturaSerie, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_FacturaSerie_IntCantidad(IntCantidad_FacturaSerie, deshabilitado) {
    $('#txtFacturaSerie_IntCantidad').dxTextBox({ value: IntCantidad_FacturaSerie, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_FacturaSerie_IntValor(IntValor_FacturaSerie, deshabilitado) {
    $('#txtFacturaSerie_IntValor').dxTextBox({ value: IntValor_FacturaSerie, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_FacturaSerie_IntFactor(IntFactor_FacturaSerie, deshabilitado) {
    $('#txtFacturaSerie_IntFactor').dxTextBox({ value: IntFactor_FacturaSerie, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_FacturaSerie_Tipo(Tipo_FacturaSerie, deshabilitado) {
    $('#txtFacturaSerie_Tipo').dxTextBox({ value: Tipo_FacturaSerie, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_FacturaSerie_Grupo(Grupo_FacturaSerie, deshabilitado) {
    $('#txtFacturaSerie_Grupo').dxTextBox({ value: Grupo_FacturaSerie, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_FacturaSerie_IntDescuento(IntDescuento_FacturaSerie, deshabilitado) {
    $('#txtFacturaSerie_IntDescuento').dxTextBox({ value: IntDescuento_FacturaSerie, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_FacturaSerie_StrDetalle(StrDetalle_FacturaSerie, deshabilitado) {
    $('#txtFacturaSerie_StrDetalle').dxTextBox({ value: StrDetalle_FacturaSerie, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}



// Mostrar lista de FacturaSerie
function FacturaSerieIrAConsulta() {
    $("#PnlGridFacturaSerie").show();
    $("#PnlGestionFacturaSerie").hide();
}

// Mostrar formulario de gestión de FacturaSerie
function FacturaSerieIrAGestion() {
    $("#PnlGridFacturaSerie").hide();
    $("#PnlGestionFacturaSerie").show();
}
