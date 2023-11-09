
//DevExpress.localization.locale(navigator.language);

var Cajas = [];
var Agregar = false;
var Editar = false;
var Eliminar = false;
var CodigoCajasGlobal;
//MODIFICAR CODIGO DE PERMISO SEGUN EL CASO
var codpermiso_Cajas = "2640117";

Cajas_Storage = [];
AlmacenCajas = new DevExpress.data.ArrayStore({
    key: "StrIdCaja",
    data: Cajas_Storage
});

app.controller('ConsultaCajasController', function ConsultaCajasController($scope, $rootScope, $location, SrvCajas) {

    Maestro_Cajas_Obtener();

    function Maestro_Cajas_Obtener() {

        $("#gridCajas").dxDataGrid({});
        Cajas_Storage = [];
        AlmacenCajas = new DevExpress.data.ArrayStore({
            key: "StrIdCaja",
            data: Cajas_Storage,
            onPush: function (changes) {
                $("#gridCajas").dxDataGrid("instance").refresh();
            },
        });
        SrvCajas.Obtener().then(function (response) {
            $rootScope.consultarCajas(response);
        });
    }

    $scope.CodigoCajas;
    //Consultar Cajas
    $rootScope.consultarCajas = function (data) {

        Agregar = data.Ingresar;
        Editar = data.Editar;
        Eliminar = data.Eliminar;

        data = data.Datos;
        Cajas = data;
        $rootScope.cargarCajas(Cajas);
        $("#gridCajas").dxDataGrid({
            dataSource: {
                store: AlmacenCajas,
                reshapeOnPush: true,
                pushAggregationTimeout: 100,
            },
            "export": {
                enabled: true,
                fileName: "Cajas",
                id: "BtnExportar",
                allowExportSelectedData: false, texts: { exportAll: "Exportar a Excel" }
            },
            rowAlternationEnabled: true,
            showRowLines: true,
            showColumnLines: true,
            showBorders: true,
            focusedRowEnabled: true,
            key: ["StrIdCaja"],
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
                            Maestro_Cajas_Obtener();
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
				            CajasIrAGestion();
				            $rootScope.nuevaCajas();
				        }
				    }
				})
            },
            onFocusedRowChanged: function (e) {
                try {
                    CodigoCajasGlobal = e.row.key;
                } catch (e) {
                    $("#gridCajas").dxDataGrid("instance").refresh();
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
							            CajasIrAGestion();
							            $rootScope.editarCajas(options.data);
							        }
							    }).removeClass("dx-button dx-button-normal dx-widget")
					    )
					    .append(
							    $("<a style='display: inline-block; text-decoration: none; visibility:" + Eliminar + "' class='dx-link dx-link-delete dx-icon-trash'></a>&nbsp;&nbsp;").dxButton({
							        elementAttr: { title: "Eliminar" },
							        elementAttr: { title: "Eliminar" },
							        onClick: function () {
							            //Eliminar
							            LoadSwalConfirm('error', 'Proceso', '¿Desea eliminar el registro ' + options.data.StrIdCaja + '?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.EliminarCajas, options.data.StrIdCaja);
							        }
							    }).removeClass("dx-button dx-button-normal dx-widget")
					    )
						    .append($(""))
						    .appendTo(container);
			        }
			    },
				{
				    caption: 'Código',
				    dataField: 'StrIdCaja',
                    dataType: 'string'
				},
                {
                    caption: 'Descripción',
                    dataField: 'StrDescripcion',
                    dataType: 'string'
                },
                {
                    caption: 'Activa',
                    dataField: 'IntActiva',
                    dataType: 'number',
                    visible: false
                },
                {
                    caption: 'Estado',
                    dataField: 'IntEstado',
                    dataType: 'number',
                    visible: false
                },
                {
                    caption: 'ActivaTope',
                    dataField: 'IntActivaTope',
                    dataType: 'number',
                    visible: false
                },
                {
                    caption: 'ValorTope',
                    dataField: 'IntValorTope',
                    dataType: 'number',
                    visible: false
                },
                {
                    caption: 'Base',
                    dataField: 'IntBase',
                    dataType: 'number',
                    visible: false
                },
                {
                    caption: 'Ventas',
                    dataField: 'IntVentas',
                    dataType: 'number',
                    visible: false
                },
                {
                    caption: 'Recaudos',
                    dataField: 'IntRecaudos',
                    dataType: 'number',
                    visible: false
                },
                {
                    caption: 'Retiros',
                    dataField: 'IntRetiros',
                    dataType: 'number',
                    visible: false
                },
                {
                    caption: 'Saldo',
                    dataField: 'IntSaldo',
                    dataType: 'number',
                    visible: false
                },
                {
                    caption: 'FechaA',
                    dataField: 'DatFechaA',
                    dataType: 'date',
                    visible: false
                },
                {
                    caption: 'IdUsuarioA',
                    dataField: 'StrIdUsuarioA',
                    dataType: 'String',
                    visible: false
                },
                {
                    caption: 'FechaC',
                    dataField: 'DatFechaC',
                    dataType: 'date',
                    visible: false
                },
                {
                    caption: 'IdUsuarioC',
                    dataField: 'StrIdUsuarioC',
                    dataType: 'string',
                    visible: false
                },
                {
                    caption: 'Estado2',
                    dataField: 'IntEstado2',
                    dataType: 'number',
                    visible: false
                },
                {
                    caption: 'IdUsuarioO',
                    dataField: 'StrIdUsuarioO',
                    dataType: 'string',
                    visible: false
                },
                {
                    caption: 'turno',
                    dataField: 'Intturno',
                    dataType: 'number',
                    visible: false
                },
                {
                    caption: 'FechaO',
                    dataField: 'DatFechaO',
                    dataType: 'date',
                    visible: false
                },
                {
                    caption: 'PermiteCierreSaldo',
                    dataField: 'IntPermiteCierreSaldo',
                    dataType: 'number',
                    visible: false
                },
                {
                    caption: 'TopeRetiro',
                    dataField: 'IntTopeRetiro',
                    dataType: 'number',
                    visible: false
                },
            ]
        });
    }

    //Eliminar Cajas
    $rootScope.EliminarCajas = function (Cajas) {
        SrvCajas.Eliminar(Cajas).then(function (data) {
            AlmacenCajas.push([{
                type: "remove",
                key: Cajas
            }]);

            DevExpress.ui.notify("Registro eliminado con éxito", 'success', 3000);
        });
    }

    // Botón actualizar
    $("#BtnActualizarCajas").dxButton({
        icon: "refresh", elementAttr: { title: "Actualizar" },
        onClick: function (e) {
            Maestro_Cajas_Obtener();
        }
    });

    //Carga los Datos al array
    $rootScope.cargarCajas = function (data) {
        if (data != "") {
            data.forEach(function (d) {
                Cajas_Storage = d;
                AlmacenCajas.push([{ type: "insert", data: Cajas_Storage }]);
            });
        }
        //$("#gridCajas").dxDataGrid("instance").refresh();
    }
});

//Controlador de gestión de la Cajas
app.controller('GestionCajasController', function GestionCajasController($scope, $rootScope, $location, SrvComboTabla, SrvListaGenerica, SrvCajas) {

    var Datos_Cajas_StrIdCaja,
Datos_Cajas_StrDescripcion,
Datos_Cajas_IntActiva,
Datos_Cajas_IntEstado,
Datos_Cajas_IntActivaTope,
Datos_Cajas_IntValorTope,
Datos_Cajas_IntBase,
Datos_Cajas_IntVentas,
Datos_Cajas_IntRecaudos,
Datos_Cajas_IntRetiros,
Datos_Cajas_IntSaldo,
Datos_Cajas_DatFechaA,
Datos_Cajas_StrIdUsuarioA,
Datos_Cajas_DatFechaC,
Datos_Cajas_StrIdUsuarioC,
Datos_Cajas_IntEstado2,
Datos_Cajas_StrIdUsuarioO,
Datos_Cajas_Intturno,
Datos_Cajas_DatFechaO,
Datos_Cajas_IntPermiteCierreSaldo,
Datos_Cajas_IntTopeRetiro,


		Proceso = "Nuevo";

    var ValidarGestionCajas = "ValidarGestionCajas";
    $("#validacion_Cajas").dxValidationSummary(
	{
	    validationGroup: ValidarGestionCajas
	});

    // Código
    $('#txtCajas_StrIdCaja').dxTextBox({
        tabIndex: codpermiso_Cajas + '0',
        accessKey: 'Cajas_StrIdCaja',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Cajas_StrIdCaja = data.value;

            // Validar campo vacío
            if (Datos_Cajas_StrIdCaja == '' || Datos_Cajas_StrIdCaja == null || Datos_Cajas_StrIdCaja.length > 50) {
                $('#txtCajas_StrIdCaja').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionCajas,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'StrIdCaja requerido(a)'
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
                MaestroExiste_v2(AlmacenCajas, 'StrIdCaja', data.component._changedValue, 'Cajas');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionCajas,
        validationRules: [
        {
            type: 'required',
            message: 'StrIdCaja requerido(a)'
        },
        ]
    });

    $('#txtCajas_StrDescripcion').dxTextBox({
        tabIndex: codpermiso_Cajas + '1',
        accessKey: 'Cajas_StrDescripcion',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Cajas_StrDescripcion = data.value;

            // Validar campo vacío
            if (Datos_Cajas_StrDescripcion == '' || Datos_Cajas_StrDescripcion == null || Datos_Cajas_StrDescripcion.length > 50) {
                $('#txtCajas_StrDescripcion').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionCajas,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'StrDescripcion requerido(a)'
                    },
                    {
                        type: "stringLength",
                        max: 50,
                        min: 1,
                        message: "Descripción permite máximo 50 caracteres."
                    }
                    ]
                });
            }
        },
        //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
        onFocusOut: function (data) {
            if (Proceso == 'Nuevo') {
                MaestroExiste_v2(AlmacenCajas, 'StrDescripcion', data.component._changedValue, 'Cajas');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionCajas,
        validationRules: [
        {
            type: 'required',
            message: 'StrDescripcion requerido(a)'
        },
        ]
    });

    $('#txtCajas_IntActiva').dxTextBox({
        tabIndex: codpermiso_Cajas + '2',
        accessKey: 'Cajas_IntActiva',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Cajas_IntActiva = data.value;

            // Validar campo vacío
            if (Datos_Cajas_IntActiva == '' || Datos_Cajas_IntActiva == null) {
                $('#txtCajas_IntActiva').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionCajas,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'IntActiva requerido(a)'
                    },
                    ]
                });
            }
        },
        //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
        onFocusOut: function (data) {
            if (Proceso == 'Nuevo') {
                MaestroExiste_v2(AlmacenCajas, 'IntActiva', data.component._changedValue, 'Cajas');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionCajas,
        validationRules: [
        {
            type: 'required',
            message: 'IntActiva requerido(a)'
        },
        ]
    });

    $('#txtCajas_IntEstado').dxTextBox({
        tabIndex: codpermiso_Cajas + '3',
        accessKey: 'Cajas_IntEstado',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Cajas_IntEstado = data.value;

            // Validar campo vacío
            if (Datos_Cajas_IntEstado == '' || Datos_Cajas_IntEstado == null) {
                $('#txtCajas_IntEstado').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionCajas,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'IntEstado requerido(a)'
                    },
                    ]
                });
            }
        },
        //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
        onFocusOut: function (data) {
            if (Proceso == 'Nuevo') {
                MaestroExiste_v2(AlmacenCajas, 'IntEstado', data.component._changedValue, 'Cajas');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionCajas,
        validationRules: [
        {
            type: 'required',
            message: 'IntEstado requerido(a)'
        },
        ]
    });

    $('#txtCajas_IntActivaTope').dxTextBox({
        tabIndex: codpermiso_Cajas + '4',
        accessKey: 'Cajas_IntActivaTope',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Cajas_IntActivaTope = data.value;

            // Validar campo vacío
            if (Datos_Cajas_IntActivaTope == '' || Datos_Cajas_IntActivaTope == null) {
                $('#txtCajas_IntActivaTope').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionCajas,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'IntActivaTope requerido(a)'
                    },
                    ]
                });
            }
        },
        //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
        onFocusOut: function (data) {
            if (Proceso == 'Nuevo') {
                MaestroExiste_v2(AlmacenCajas, 'IntActivaTope', data.component._changedValue, 'Cajas');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionCajas,
        validationRules: [
        {
            type: 'required',
            message: 'IntActivaTope requerido(a)'
        },
        ]
    });

    $('#txtCajas_IntValorTope').dxTextBox({
        tabIndex: codpermiso_Cajas + '5',
        accessKey: 'Cajas_IntValorTope',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Cajas_IntValorTope = data.value;

            // Validar campo vacío
            if (Datos_Cajas_IntValorTope == '' || Datos_Cajas_IntValorTope == null) {
                $('#txtCajas_IntValorTope').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionCajas,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'IntValorTope requerido(a)'
                    },
                    ]
                });
            }
        },
        //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
        onFocusOut: function (data) {
            if (Proceso == 'Nuevo') {
                MaestroExiste_v2(AlmacenCajas, 'IntValorTope', data.component._changedValue, 'Cajas');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionCajas,
        validationRules: [
        {
            type: 'required',
            message: 'IntValorTope requerido(a)'
        },
        ]
    });

    $('#txtCajas_IntBase').dxTextBox({
        tabIndex: codpermiso_Cajas + '6',
        accessKey: 'Cajas_IntBase',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Cajas_IntBase = data.value;

            // Validar campo vacío
            if (Datos_Cajas_IntBase == '' || Datos_Cajas_IntBase == null) {
                $('#txtCajas_IntBase').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionCajas,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'IntBase requerido(a)'
                    },
                    ]
                });
            }
        },
        //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
        onFocusOut: function (data) {
            if (Proceso == 'Nuevo') {
                MaestroExiste_v2(AlmacenCajas, 'IntBase', data.component._changedValue, 'Cajas');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionCajas,
        validationRules: [
        {
            type: 'required',
            message: 'IntBase requerido(a)'
        },
        ]
    });

    $('#txtCajas_IntVentas').dxTextBox({
        tabIndex: codpermiso_Cajas + '7',
        accessKey: 'Cajas_IntVentas',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Cajas_IntVentas = data.value;

            // Validar campo vacío
            if (Datos_Cajas_IntVentas == '' || Datos_Cajas_IntVentas == null) {
                $('#txtCajas_IntVentas').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionCajas,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'IntVentas requerido(a)'
                    },
                    ]
                });
            }
        },
        //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
        onFocusOut: function (data) {
            if (Proceso == 'Nuevo') {
                MaestroExiste_v2(AlmacenCajas, 'IntVentas', data.component._changedValue, 'Cajas');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionCajas,
        validationRules: [
        {
            type: 'required',
            message: 'IntVentas requerido(a)'
        },
        ]
    });

    $('#txtCajas_IntRecaudos').dxTextBox({
        tabIndex: codpermiso_Cajas + '8',
        accessKey: 'Cajas_IntRecaudos',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Cajas_IntRecaudos = data.value;

            // Validar campo vacío
            if (Datos_Cajas_IntRecaudos == '' || Datos_Cajas_IntRecaudos == null) {
                $('#txtCajas_IntRecaudos').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionCajas,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'IntRecaudos requerido(a)'
                    },
                    ]
                });
            }
        },
        //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
        onFocusOut: function (data) {
            if (Proceso == 'Nuevo') {
                MaestroExiste_v2(AlmacenCajas, 'IntRecaudos', data.component._changedValue, 'Cajas');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionCajas,
        validationRules: [
        {
            type: 'required',
            message: 'IntRecaudos requerido(a)'
        },
        ]
    });

    $('#txtCajas_IntRetiros').dxTextBox({
        tabIndex: codpermiso_Cajas + '9',
        accessKey: 'Cajas_IntRetiros',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Cajas_IntRetiros = data.value;

            // Validar campo vacío
            if (Datos_Cajas_IntRetiros == '' || Datos_Cajas_IntRetiros == null) {
                $('#txtCajas_IntRetiros').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionCajas,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'IntRetiros requerido(a)'
                    },
                    ]
                });
            }
        },
        //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
        onFocusOut: function (data) {
            if (Proceso == 'Nuevo') {
                MaestroExiste_v2(AlmacenCajas, 'IntRetiros', data.component._changedValue, 'Cajas');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionCajas,
        validationRules: [
        {
            type: 'required',
            message: 'IntRetiros requerido(a)'
        },
        ]
    });

    $('#txtCajas_IntSaldo').dxTextBox({
        tabIndex: codpermiso_Cajas + '10',
        accessKey: 'Cajas_IntSaldo',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Cajas_IntSaldo = data.value;

            // Validar campo vacío
            if (Datos_Cajas_IntSaldo == '' || Datos_Cajas_IntSaldo == null) {
                $('#txtCajas_IntSaldo').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionCajas,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'IntSaldo requerido(a)'
                    },
                    ]
                });
            }
        },
        //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
        onFocusOut: function (data) {
            if (Proceso == 'Nuevo') {
                MaestroExiste_v2(AlmacenCajas, 'IntSaldo', data.component._changedValue, 'Cajas');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionCajas,
        validationRules: [
        {
            type: 'required',
            message: 'IntSaldo requerido(a)'
        },
        ]
    });

    $('#txtCajas_DatFechaA').dxTextBox({
        tabIndex: codpermiso_Cajas + '11',
        accessKey: 'Cajas_DatFechaA',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Cajas_DatFechaA = data.value;

            // Validar campo vacío
            if (Datos_Cajas_DatFechaA == '' || Datos_Cajas_DatFechaA == null) {
                $('#txtCajas_DatFechaA').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionCajas,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'DatFechaA requerido(a)'
                    },
                    ]
                });
            }
        },
        //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
        onFocusOut: function (data) {
            if (Proceso == 'Nuevo') {
                MaestroExiste_v2(AlmacenCajas, 'DatFechaA', data.component._changedValue, 'Cajas');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionCajas,
        validationRules: [
        {
            type: 'required',
            message: 'DatFechaA requerido(a)'
        },
        ]
    });

    $('#txtCajas_StrIdUsuarioA').dxTextBox({
        tabIndex: codpermiso_Cajas + '12',
        accessKey: 'Cajas_StrIdUsuarioA',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Cajas_StrIdUsuarioA = data.value;

            // Validar campo vacío
            if (Datos_Cajas_StrIdUsuarioA == '' || Datos_Cajas_StrIdUsuarioA == null) {
                $('#txtCajas_StrIdUsuarioA').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionCajas,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'StrIdUsuarioA requerido(a)'
                    },
                    ]
                });
            }
        },
        //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
        onFocusOut: function (data) {
            if (Proceso == 'Nuevo') {
                MaestroExiste_v2(AlmacenCajas, 'StrIdUsuarioA', data.component._changedValue, 'Cajas');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionCajas,
        validationRules: [
        {
            type: 'required',
            message: 'StrIdUsuarioA requerido(a)'
        },
        ]
    });

    $('#txtCajas_DatFechaC').dxTextBox({
        tabIndex: codpermiso_Cajas + '13',
        accessKey: 'Cajas_DatFechaC',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Cajas_DatFechaC = data.value;

            // Validar campo vacío
            if (Datos_Cajas_DatFechaC == '' || Datos_Cajas_DatFechaC == null) {
                $('#txtCajas_DatFechaC').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionCajas,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'DatFechaC requerido(a)'
                    },
                    ]
                });
            }
        },
        //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
        onFocusOut: function (data) {
            if (Proceso == 'Nuevo') {
                MaestroExiste_v2(AlmacenCajas, 'DatFechaC', data.component._changedValue, 'Cajas');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionCajas,
        validationRules: [
        {
            type: 'required',
            message: 'DatFechaC requerido(a)'
        },
        ]
    });

    $('#txtCajas_StrIdUsuarioC').dxTextBox({
        tabIndex: codpermiso_Cajas + '14',
        accessKey: 'Cajas_StrIdUsuarioC',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Cajas_StrIdUsuarioC = data.value;

            // Validar campo vacío
            if (Datos_Cajas_StrIdUsuarioC == '' || Datos_Cajas_StrIdUsuarioC == null) {
                $('#txtCajas_StrIdUsuarioC').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionCajas,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'StrIdUsuarioC requerido(a)'
                    },
                    ]
                });
            }
        },
        //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
        onFocusOut: function (data) {
            if (Proceso == 'Nuevo') {
                MaestroExiste_v2(AlmacenCajas, 'StrIdUsuarioC', data.component._changedValue, 'Cajas');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionCajas,
        validationRules: [
        {
            type: 'required',
            message: 'StrIdUsuarioC requerido(a)'
        },
        ]
    });

    $('#txtCajas_IntEstado2').dxTextBox({
        tabIndex: codpermiso_Cajas + '15',
        accessKey: 'Cajas_IntEstado2',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Cajas_IntEstado2 = data.value;

            // Validar campo vacío
            if (Datos_Cajas_IntEstado2 == '' || Datos_Cajas_IntEstado2 == null) {
                $('#txtCajas_IntEstado2').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionCajas,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'IntEstado2 requerido(a)'
                    },
                    ]
                });
            }
        },
        //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
        onFocusOut: function (data) {
            if (Proceso == 'Nuevo') {
                MaestroExiste_v2(AlmacenCajas, 'IntEstado2', data.component._changedValue, 'Cajas');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionCajas,
        validationRules: [
        {
            type: 'required',
            message: 'IntEstado2 requerido(a)'
        },
        ]
    });

    $('#txtCajas_StrIdUsuarioO').dxTextBox({
        tabIndex: codpermiso_Cajas + '16',
        accessKey: 'Cajas_StrIdUsuarioO',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Cajas_StrIdUsuarioO = data.value;

            // Validar campo vacío
            if (Datos_Cajas_StrIdUsuarioO == '' || Datos_Cajas_StrIdUsuarioO == null) {
                $('#txtCajas_StrIdUsuarioO').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionCajas,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'StrIdUsuarioO requerido(a)'
                    },
                    ]
                });
            }
        },
        //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
        onFocusOut: function (data) {
            if (Proceso == 'Nuevo') {
                MaestroExiste_v2(AlmacenCajas, 'StrIdUsuarioO', data.component._changedValue, 'Cajas');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionCajas,
        validationRules: [
        {
            type: 'required',
            message: 'StrIdUsuarioO requerido(a)'
        },
        ]
    });

    $('#txtCajas_Intturno').dxTextBox({
        tabIndex: codpermiso_Cajas + '17',
        accessKey: 'Cajas_Intturno',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Cajas_Intturno = data.value;

            // Validar campo vacío
            if (Datos_Cajas_Intturno == '' || Datos_Cajas_Intturno == null) {
                $('#txtCajas_Intturno').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionCajas,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Intturno requerido(a)'
                    },
                    ]
                });
            }
        },
        //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
        onFocusOut: function (data) {
            if (Proceso == 'Nuevo') {
                MaestroExiste_v2(AlmacenCajas, 'Intturno', data.component._changedValue, 'Cajas');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionCajas,
        validationRules: [
        {
            type: 'required',
            message: 'Intturno requerido(a)'
        },
        ]
    });

    $('#txtCajas_DatFechaO').dxTextBox({
        tabIndex: codpermiso_Cajas + '18',
        accessKey: 'Cajas_DatFechaO',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Cajas_DatFechaO = data.value;

            // Validar campo vacío
            if (Datos_Cajas_DatFechaO == '' || Datos_Cajas_DatFechaO == null) {
                $('#txtCajas_DatFechaO').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionCajas,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'DatFechaO requerido(a)'
                    },
                    ]
                });
            }
        },
        //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
        onFocusOut: function (data) {
            if (Proceso == 'Nuevo') {
                MaestroExiste_v2(AlmacenCajas, 'DatFechaO', data.component._changedValue, 'Cajas');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionCajas,
        validationRules: [
        {
            type: 'required',
            message: 'DatFechaO requerido(a)'
        },
        ]
    });

    $('#txtCajas_IntPermiteCierreSaldo').dxTextBox({
        tabIndex: codpermiso_Cajas + '19',
        accessKey: 'Cajas_IntPermiteCierreSaldo',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Cajas_IntPermiteCierreSaldo = data.value;

            // Validar campo vacío
            if (Datos_Cajas_IntPermiteCierreSaldo == '' || Datos_Cajas_IntPermiteCierreSaldo == null) {
                $('#txtCajas_IntPermiteCierreSaldo').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionCajas,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'IntPermiteCierreSaldo requerido(a)'
                    },
                    ]
                });
            }
        },
        //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
        onFocusOut: function (data) {
            if (Proceso == 'Nuevo') {
                MaestroExiste_v2(AlmacenCajas, 'IntPermiteCierreSaldo', data.component._changedValue, 'Cajas');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionCajas,
        validationRules: [
        {
            type: 'required',
            message: 'IntPermiteCierreSaldo requerido(a)'
        },
        ]
    });

    $('#txtCajas_IntTopeRetiro').dxTextBox({
        tabIndex: codpermiso_Cajas + '21',
        accessKey: 'Cajas_IntTopeRetiro',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Cajas_IntTopeRetiro = data.value;

            // Validar campo vacío
            if (Datos_Cajas_IntTopeRetiro == '' || Datos_Cajas_IntTopeRetiro == null) {
                $('#txtCajas_IntTopeRetiro').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionCajas,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'IntTopeRetiro requerido(a)'
                    },
                    ]
                });
            }
        },
        //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
        onFocusOut: function (data) {
            if (Proceso == 'Nuevo') {
                MaestroExiste_v2(AlmacenCajas, 'IntTopeRetiro', data.component._changedValue, 'Cajas');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionCajas,
        validationRules: [
        {
            type: 'required',
            message: 'IntTopeRetiro requerido(a)'
        },
        ]
    });



    // Botón Guardar
    $("#BtnGuardarCajas").dxButton({
        tabIndex: codpermiso_Cajas + '21',
        icon: 'save',
        text: "Guardar",
        type: "default",
        validationGroup: ValidarGestionCajas,
        onClick: function (e) {
            // Validar campo vacío
            if (Datos_Cajas_StrIdCaja == '' || Datos_Cajas_StrIdCaja == null) {
                $('#txtCajas_StrIdCaja').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionCajas,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'StrIdCaja requerido(a)'
                    },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_Cajas_StrDescripcion == '' || Datos_Cajas_StrDescripcion == null) {
                $('#txtCajas_StrDescripcion').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionCajas,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'StrDescripcion requerido(a)'
                    },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_Cajas_IntActiva == '' || Datos_Cajas_IntActiva == null) {
                $('#txtCajas_IntActiva').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionCajas,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'IntActiva requerido(a)'
                    },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_Cajas_IntEstado == '' || Datos_Cajas_IntEstado == null) {
                $('#txtCajas_IntEstado').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionCajas,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'IntEstado requerido(a)'
                    },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_Cajas_IntActivaTope == '' || Datos_Cajas_IntActivaTope == null) {
                $('#txtCajas_IntActivaTope').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionCajas,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'IntActivaTope requerido(a)'
                    },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_Cajas_IntValorTope == '' || Datos_Cajas_IntValorTope == null) {
                $('#txtCajas_IntValorTope').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionCajas,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'IntValorTope requerido(a)'
                    },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_Cajas_IntBase == '' || Datos_Cajas_IntBase == null) {
                $('#txtCajas_IntBase').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionCajas,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'IntBase requerido(a)'
                    },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_Cajas_IntVentas == '' || Datos_Cajas_IntVentas == null) {
                $('#txtCajas_IntVentas').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionCajas,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'IntVentas requerido(a)'
                    },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_Cajas_IntRecaudos == '' || Datos_Cajas_IntRecaudos == null) {
                $('#txtCajas_IntRecaudos').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionCajas,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'IntRecaudos requerido(a)'
                    },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_Cajas_IntRetiros == '' || Datos_Cajas_IntRetiros == null) {
                $('#txtCajas_IntRetiros').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionCajas,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'IntRetiros requerido(a)'
                    },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_Cajas_IntSaldo == '' || Datos_Cajas_IntSaldo == null) {
                $('#txtCajas_IntSaldo').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionCajas,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'IntSaldo requerido(a)'
                    },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_Cajas_DatFechaA == '' || Datos_Cajas_DatFechaA == null) {
                $('#txtCajas_DatFechaA').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionCajas,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'DatFechaA requerido(a)'
                    },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_Cajas_StrIdUsuarioA == '' || Datos_Cajas_StrIdUsuarioA == null) {
                $('#txtCajas_StrIdUsuarioA').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionCajas,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'StrIdUsuarioA requerido(a)'
                    },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_Cajas_DatFechaC == '' || Datos_Cajas_DatFechaC == null) {
                $('#txtCajas_DatFechaC').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionCajas,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'DatFechaC requerido(a)'
                    },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_Cajas_StrIdUsuarioC == '' || Datos_Cajas_StrIdUsuarioC == null) {
                $('#txtCajas_StrIdUsuarioC').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionCajas,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'StrIdUsuarioC requerido(a)'
                    },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_Cajas_IntEstado2 == '' || Datos_Cajas_IntEstado2 == null) {
                $('#txtCajas_IntEstado2').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionCajas,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'IntEstado2 requerido(a)'
                    },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_Cajas_StrIdUsuarioO == '' || Datos_Cajas_StrIdUsuarioO == null) {
                $('#txtCajas_StrIdUsuarioO').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionCajas,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'StrIdUsuarioO requerido(a)'
                    },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_Cajas_Intturno == '' || Datos_Cajas_Intturno == null) {
                $('#txtCajas_Intturno').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionCajas,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Intturno requerido(a)'
                    },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_Cajas_DatFechaO == '' || Datos_Cajas_DatFechaO == null) {
                $('#txtCajas_DatFechaO').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionCajas,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'DatFechaO requerido(a)'
                    },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_Cajas_IntPermiteCierreSaldo == '' || Datos_Cajas_IntPermiteCierreSaldo == null) {
                $('#txtCajas_IntPermiteCierreSaldo').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionCajas,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'IntPermiteCierreSaldo requerido(a)'
                    },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_Cajas_IntTopeRetiro == '' || Datos_Cajas_IntTopeRetiro == null) {
                $('#txtCajas_IntTopeRetiro').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionCajas,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'IntTopeRetiro requerido(a)'
                    },
                    ]
                });
            }



            var result = e.validationGroup.validate();
            if (result.isValid) {
                GuardarCajas();
            }
        }
    });

    // Guardar Cajas
    function GuardarCajas() {
        //Nuevo
        if (Proceso == "Nuevo") {

            var ObjCajas = ({
                StrIdCaja: Datos_Cajas_StrIdCaja,
                StrDescripcion: Datos_Cajas_StrDescripcion,
                IntActiva: Datos_Cajas_IntActiva,
                IntEstado: Datos_Cajas_IntEstado,
                IntActivaTope: Datos_Cajas_IntActivaTope,
                IntValorTope: Datos_Cajas_IntValorTope,
                IntBase: Datos_Cajas_IntBase,
                IntVentas: Datos_Cajas_IntVentas,
                IntRecaudos: Datos_Cajas_IntRecaudos,
                IntRetiros: Datos_Cajas_IntRetiros,
                IntSaldo: Datos_Cajas_IntSaldo,
                DatFechaA: Datos_Cajas_DatFechaA,
                StrIdUsuarioA: Datos_Cajas_StrIdUsuarioA,
                DatFechaC: Datos_Cajas_DatFechaC,
                StrIdUsuarioC: Datos_Cajas_StrIdUsuarioC,
                IntEstado2: Datos_Cajas_IntEstado2,
                StrIdUsuarioO: Datos_Cajas_StrIdUsuarioO,
                Intturno: Datos_Cajas_Intturno,
                DatFechaO: Datos_Cajas_DatFechaO,
                IntPermiteCierreSaldo: Datos_Cajas_IntPermiteCierreSaldo,
                IntTopeRetiro: Datos_Cajas_IntTopeRetiro,

            });

            SrvCajas.Guardar(ObjCajas).then(function (data) {
                data = data.Datos;
                var NuevaCajas = [{
                    StrIdCaja: data.StrIdCaja,
                    StrDescripcion: data.StrDescripcion,
                    IntActiva: data.IntActiva,
                    IntEstado: data.IntEstado,
                    IntActivaTope: data.IntActivaTope,
                    IntValorTope: data.IntValorTope,
                    IntBase: data.IntBase,
                    IntVentas: data.IntVentas,
                    IntRecaudos: data.IntRecaudos,
                    IntRetiros: data.IntRetiros,
                    IntSaldo: data.IntSaldo,
                    DatFechaA: data.DatFechaA,
                    StrIdUsuarioA: data.StrIdUsuarioA,
                    DatFechaC: data.DatFechaC,
                    StrIdUsuarioC: data.StrIdUsuarioC,
                    IntEstado2: data.IntEstado2,
                    StrIdUsuarioO: data.StrIdUsuarioO,
                    Intturno: data.Intturno,
                    DatFechaO: data.DatFechaO,
                    IntPermiteCierreSaldo: data.IntPermiteCierreSaldo,
                    IntTopeRetiro: data.IntTopeRetiro,

                }];

                CodigoCajasGlobal = data.StrIdCaja;
                $rootScope.cargarCajas(NuevaCajas);
                FocoRegistro(data.StrIdCaja);
                //$("#gridCajas").dxDataGrid("instance").refresh();
                //$("#gridCajas").dxDataGrid("instance").focus();

                CajasIrAConsulta();
                LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
            }
			, function (response) {
			    $('#Cajas_StrIdCaja').focus();
			}
			);
        }

        //Editar
        if (Proceso == "Editar") {

            var ObjCajas = ({
                StrIdCaja: Datos_Cajas_StrIdCaja,
                StrDescripcion: Datos_Cajas_StrDescripcion,
                IntActiva: Datos_Cajas_IntActiva,
                IntEstado: Datos_Cajas_IntEstado,
                IntActivaTope: Datos_Cajas_IntActivaTope,
                IntValorTope: Datos_Cajas_IntValorTope,
                IntBase: Datos_Cajas_IntBase,
                IntVentas: Datos_Cajas_IntVentas,
                IntRecaudos: Datos_Cajas_IntRecaudos,
                IntRetiros: Datos_Cajas_IntRetiros,
                IntSaldo: Datos_Cajas_IntSaldo,
                DatFechaA: Datos_Cajas_DatFechaA,
                StrIdUsuarioA: Datos_Cajas_StrIdUsuarioA,
                DatFechaC: Datos_Cajas_DatFechaC,
                StrIdUsuarioC: Datos_Cajas_StrIdUsuarioC,
                IntEstado2: Datos_Cajas_IntEstado2,
                StrIdUsuarioO: Datos_Cajas_StrIdUsuarioO,
                Intturno: Datos_Cajas_Intturno,
                DatFechaO: Datos_Cajas_DatFechaO,
                IntPermiteCierreSaldo: Datos_Cajas_IntPermiteCierreSaldo,
                IntTopeRetiro: Datos_Cajas_IntTopeRetiro,

            });

            SrvCajas.Editar(ObjCajas, CodigoCajasGlobal).then(function (data) {
                data = data.Datos;
                var CajasActualizada = {
                    StrIdCaja: data.StrIdCaja,
                    StrDescripcion: data.StrDescripcion,
                    IntActiva: data.IntActiva,
                    IntEstado: data.IntEstado,
                    IntActivaTope: data.IntActivaTope,
                    IntValorTope: data.IntValorTope,
                    IntBase: data.IntBase,
                    IntVentas: data.IntVentas,
                    IntRecaudos: data.IntRecaudos,
                    IntRetiros: data.IntRetiros,
                    IntSaldo: data.IntSaldo,
                    DatFechaA: data.DatFechaA,
                    StrIdUsuarioA: data.StrIdUsuarioA,
                    DatFechaC: data.DatFechaC,
                    StrIdUsuarioC: data.StrIdUsuarioC,
                    IntEstado2: data.IntEstado2,
                    StrIdUsuarioO: data.StrIdUsuarioO,
                    Intturno: data.Intturno,
                    DatFechaO: data.DatFechaO,
                    IntPermiteCierreSaldo: data.IntPermiteCierreSaldo,
                    IntTopeRetiro: data.IntTopeRetiro,

                };

                //Si solo cambio datos de la Cajas, entonces solo hacemos update
                AlmacenCajas.push([{
                    type: "update",
                    key: CodigoCajasGlobal,
                    data: CajasActualizada
                }]);

                CodigoCajasGlobal = data.StrIdCaja;
                limpiarCajas();
                FocoRegistro(data.StrIdCaja);
                //$("#gridCajas").dxDataGrid("instance").refresh();
                //$("#gridCajas").dxDataGrid("instance").focus();
                LoadSwalBasic('success', 'Notificación', 'Registro actualizado correctamente.', 'btn btn-success', 'Aceptar');

                CajasIrAConsulta();
            }, function (response) {
                $('#Cajas_StrIdCaja').focus();
            });
        }

    }

    function FocoRegistro(registro) {
        setTimeout(function () {
            $("#gridCajas").dxDataGrid({ focusedRowKey: registro });
        }, 500);
    }

    //Nuevo
    $rootScope.nuevaCajas = function () {
        // Limpiar formulario
        limpiarCajas();

        Proceso = "Nuevo";

        $('input[accesskey="Cajas_StrIdCaja"]').attr('id', 'Cajas_StrIdCaja');
        $('#Cajas_StrIdCaja').focus();

    }

    //Editar
    $rootScope.editarCajas = function (data) {
        CodigoCajasGlobal = data.StrIdCaja;
        //MODIFICAR EL SEGUNDO PARAMETRO SEGUN SEA EL CASO (BLOQUEO)
        Set_Cajas_StrIdCaja(data.StrIdCaja, true);
        Set_Cajas_StrDescripcion(data.StrDescripcion, true);
        Set_Cajas_IntActiva(data.IntActiva, true);
        Set_Cajas_IntEstado(data.IntEstado, true);
        Set_Cajas_IntActivaTope(data.IntActivaTope, true);
        Set_Cajas_IntValorTope(data.IntValorTope, true);
        Set_Cajas_IntBase(data.IntBase, true);
        Set_Cajas_IntVentas(data.IntVentas, true);
        Set_Cajas_IntRecaudos(data.IntRecaudos, true);
        Set_Cajas_IntRetiros(data.IntRetiros, true);
        Set_Cajas_IntSaldo(data.IntSaldo, true);
        Set_Cajas_DatFechaA(data.DatFechaA, true);
        Set_Cajas_StrIdUsuarioA(data.StrIdUsuarioA, true);
        Set_Cajas_DatFechaC(data.DatFechaC, true);
        Set_Cajas_StrIdUsuarioC(data.StrIdUsuarioC, true);
        Set_Cajas_IntEstado2(data.IntEstado2, true);
        Set_Cajas_StrIdUsuarioO(data.StrIdUsuarioO, true);
        Set_Cajas_Intturno(data.Intturno, true);
        Set_Cajas_DatFechaO(data.DatFechaO, true);
        Set_Cajas_IntPermiteCierreSaldo(data.IntPermiteCierreSaldo, true);
        Set_Cajas_IntTopeRetiro(data.IntTopeRetiro, true);


        Proceso = "Editar";

        //MODIFICAR "CONTROLADOR_CAMPO" por el campo siguiente que debe tener el focus al editar
        $('input[accesskey="CONTROLADOR_CAMPO"]').attr('id', 'CONTROLADOR_CAMPO');
        $('#CONTROLADOR_CAMPO').focus();

    }

    // Función para limpiar el formulario de Cajas
    limpiarCajas = function () {
        //AGREGAR EL PARAMETRO FALSE SI SE DESEA DESBLOQUEAR
        Set_Cajas_StrIdCaja('', false);
        Set_Cajas_StrDescripcion('', false);
        Set_Cajas_IntActiva('', false);
        Set_Cajas_IntEstado('', false);
        Set_Cajas_IntActivaTope('', false);
        Set_Cajas_IntValorTope('', false);
        Set_Cajas_IntBase('', false);
        Set_Cajas_IntVentas('', false);
        Set_Cajas_IntRecaudos('', false);
        Set_Cajas_IntRetiros('', false);
        Set_Cajas_IntSaldo('', false);
        Set_Cajas_DatFechaA('', false);
        Set_Cajas_StrIdUsuarioA('', false);
        Set_Cajas_DatFechaC('', false);
        Set_Cajas_StrIdUsuarioC('', false);
        Set_Cajas_IntEstado2('', false);
        Set_Cajas_StrIdUsuarioO('', false);
        Set_Cajas_Intturno('', false);
        Set_Cajas_DatFechaO('', false);
        Set_Cajas_IntPermiteCierreSaldo('', false);
        Set_Cajas_IntTopeRetiro('', false);


        Proceso = "Nuevo";
        $('.validation-summary-errors').remove();
    }

    $("#BtnCancelarCajas").dxButton({
        tabIndex: codpermiso_Cajas + '22',
        icon: "close",
        text: "Cerrar",
        type: "normal",
        onClick: function (e) {
            CajasIrAConsulta();
        }
    });

    document.addEventListener('keyup', function (evt) {
        //Validamos tecla F2 para actualizar
        if (evt.key == 'F2' && Editar == "visibility") {
            //Validamos si la clave primaria del maestro esta llena
            if (CodigoCajasGlobal != undefined && CodigoCajasGlobal != "") {
                AlmacenCajas.byKey(CodigoCajasGlobal).done(function (data) {
                    CajasIrAGestion();
                    $rootScope.editarCajas(data);
                }).fail(function (error) {
                    console.log(error);
                });
            }
        }
    });
});

// Funciones para asignar valores a los campos
function Set_Cajas_StrIdCaja(StrIdCaja_Cajas, deshabilitado) {
    $('#txtCajas_StrIdCaja').dxTextBox({ value: StrIdCaja_Cajas, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Cajas_StrDescripcion(StrDescripcion_Cajas, deshabilitado) {
    $('#txtCajas_StrDescripcion').dxTextBox({ value: StrDescripcion_Cajas, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Cajas_IntActiva(IntActiva_Cajas, deshabilitado) {
    $('#txtCajas_IntActiva').dxTextBox({ value: IntActiva_Cajas, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Cajas_IntEstado(IntEstado_Cajas, deshabilitado) {
    $('#txtCajas_IntEstado').dxTextBox({ value: IntEstado_Cajas, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Cajas_IntActivaTope(IntActivaTope_Cajas, deshabilitado) {
    $('#txtCajas_IntActivaTope').dxTextBox({ value: IntActivaTope_Cajas, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Cajas_IntValorTope(IntValorTope_Cajas, deshabilitado) {
    $('#txtCajas_IntValorTope').dxTextBox({ value: IntValorTope_Cajas, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Cajas_IntBase(IntBase_Cajas, deshabilitado) {
    $('#txtCajas_IntBase').dxTextBox({ value: IntBase_Cajas, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Cajas_IntVentas(IntVentas_Cajas, deshabilitado) {
    $('#txtCajas_IntVentas').dxTextBox({ value: IntVentas_Cajas, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Cajas_IntRecaudos(IntRecaudos_Cajas, deshabilitado) {
    $('#txtCajas_IntRecaudos').dxTextBox({ value: IntRecaudos_Cajas, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Cajas_IntRetiros(IntRetiros_Cajas, deshabilitado) {
    $('#txtCajas_IntRetiros').dxTextBox({ value: IntRetiros_Cajas, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Cajas_IntSaldo(IntSaldo_Cajas, deshabilitado) {
    $('#txtCajas_IntSaldo').dxTextBox({ value: IntSaldo_Cajas, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Cajas_DatFechaA(DatFechaA_Cajas, deshabilitado) {
    $('#txtCajas_DatFechaA').dxTextBox({ value: DatFechaA_Cajas, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Cajas_StrIdUsuarioA(StrIdUsuarioA_Cajas, deshabilitado) {
    $('#txtCajas_StrIdUsuarioA').dxTextBox({ value: StrIdUsuarioA_Cajas, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Cajas_DatFechaC(DatFechaC_Cajas, deshabilitado) {
    $('#txtCajas_DatFechaC').dxTextBox({ value: DatFechaC_Cajas, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Cajas_StrIdUsuarioC(StrIdUsuarioC_Cajas, deshabilitado) {
    $('#txtCajas_StrIdUsuarioC').dxTextBox({ value: StrIdUsuarioC_Cajas, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Cajas_IntEstado2(IntEstado2_Cajas, deshabilitado) {
    $('#txtCajas_IntEstado2').dxTextBox({ value: IntEstado2_Cajas, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Cajas_StrIdUsuarioO(StrIdUsuarioO_Cajas, deshabilitado) {
    $('#txtCajas_StrIdUsuarioO').dxTextBox({ value: StrIdUsuarioO_Cajas, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Cajas_Intturno(Intturno_Cajas, deshabilitado) {
    $('#txtCajas_Intturno').dxTextBox({ value: Intturno_Cajas, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Cajas_DatFechaO(DatFechaO_Cajas, deshabilitado) {
    $('#txtCajas_DatFechaO').dxTextBox({ value: DatFechaO_Cajas, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Cajas_IntPermiteCierreSaldo(IntPermiteCierreSaldo_Cajas, deshabilitado) {
    $('#txtCajas_IntPermiteCierreSaldo').dxTextBox({ value: IntPermiteCierreSaldo_Cajas, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Cajas_IntTopeRetiro(IntTopeRetiro_Cajas, deshabilitado) {
    $('#txtCajas_IntTopeRetiro').dxTextBox({ value: IntTopeRetiro_Cajas, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}



// Mostrar lista de Cajas
function CajasIrAConsulta() {
    $("#PnlGridCajas").show();
    $("#PnlGestionCajas").hide();
}

// Mostrar formulario de gestión de Cajas
function CajasIrAGestion() {
    $("#PnlGridCajas").hide();
    $("#PnlGestionCajas").show();
}
