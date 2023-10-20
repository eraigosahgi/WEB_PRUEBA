
//DevExpress.localization.locale(navigator.language);

var NovedadesDocumentos = [];
var Agregar = false;
var Editar = false;
var Eliminar = false;
var CodigoNovedadesDocumentosGlobal;
//MODIFICAR CODIGO DE PERMISO SEGUN EL CASO
var codpermiso_NovedadesDocumentos = "1";

NovedadesDocumentos_Storage = [];
AlmacenNovedadesDocumentos = new DevExpress.data.ArrayStore({
    key: "IdSeguridad",
    data: NovedadesDocumentos_Storage
});

app.controller('ConsultaNovedadesDocumentosController', function ConsultaNovedadesDocumentosController($scope, $rootScope, $location, SrvNovedadesDocumentos) {

    Maestro_NovedadesDocumentos_Obtener();

    function Maestro_NovedadesDocumentos_Obtener() {

        $("#gridNovedadesDocumentos").dxDataGrid({});
        NovedadesDocumentos_Storage = [];
        AlmacenNovedadesDocumentos = new DevExpress.data.ArrayStore({
            key: "IdSeguridad",
            data: NovedadesDocumentos_Storage,
            onPush: function (changes) {
                $("#gridNovedadesDocumentos").dxDataGrid("instance").refresh();
            },
        });
        SrvNovedadesDocumentos.Obtener().then(function (response) {
            $rootScope.consultarNovedadesDocumentos(response);
        });
    }

    $scope.CodigoNovedadesDocumentos;
    //Consultar NovedadesDocumentos
    $rootScope.consultarNovedadesDocumentos = function (data) {

        Agregar = data.Ingresar;
        Editar = data.Editar;
        Eliminar = data.Eliminar;

        data = data.Datos;
        NovedadesDocumentos = data;
        $rootScope.cargarNovedadesDocumentos(NovedadesDocumentos);
        $("#gridNovedadesDocumentos").dxDataGrid({
            dataSource: {
                store: AlmacenNovedadesDocumentos,
                reshapeOnPush: true,
                pushAggregationTimeout: 100,
            },
            "export": {
                enabled: true,
                fileName: "NovedadesDocumentos",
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
                            Maestro_NovedadesDocumentos_Obtener();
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
				            NovedadesDocumentosIrAGestion();
				            $rootScope.nuevaNovedadesDocumentos();
				        }
				    }
				})
            },
            onFocusedRowChanged: function (e) {
                try {
                    CodigoNovedadesDocumentosGlobal = e.row.key;
                } catch (e) {
                    $("#gridNovedadesDocumentos").dxDataGrid("instance").refresh();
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
							            NovedadesDocumentosIrAGestion();
							            $rootScope.editarNovedadesDocumentos(options.data);
							        }
							    }).removeClass("dx-button dx-button-normal dx-widget")
					    )
					    .append(
							    $("<a style='display: inline-block; text-decoration: none; visibility:" + Eliminar + "' class='dx-link dx-link-delete dx-icon-trash'></a>&nbsp;&nbsp;").dxButton({
							        elementAttr: { title: "Eliminar" },
							        elementAttr: { title: "Eliminar" },
							        onClick: function () {
							            //Eliminar
							            LoadSwalConfirm('error', 'Proceso', '¿Desea eliminar el registro ' + options.data.IdSeguridad + '?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.EliminarNovedadesDocumentos, options.data.IdSeguridad);
							        }
							    }).removeClass("dx-button dx-button-normal dx-widget")
					    )
						    .append($(""))
						    .appendTo(container);
			        }
			    },
				{
				    caption: 'Tipo',
				    dataField: 'Tipo'
				},
                {
                    caption: 'IntEmpresa',
                    dataField: 'IntEmpresa'
                },
                {
                    caption: 'StrTercero',
                    dataField: 'StrTercero'
                },
                {
                    caption: 'StrVinculado',
                    dataField: 'StrVinculado'
                },
                {
                    caption: 'StrDoc',
                    dataField: 'StrDoc'
                },
                {
                    caption: 'StrProducto',
                    dataField: 'StrProducto'
                },
                {
                    caption: 'StrLote',
                    dataField: 'StrLote'
                },
                {
                    caption: 'StrSerie',
                    dataField: 'StrSerie'
                },
                {
                    caption: 'StrSerie1',
                    dataField: 'StrSerie1'
                },
                {
                    caption: 'StrDocumentoRef',
                    dataField: 'StrDocumentoRef'
                },
                {
                    caption: 'IntCantidad',
                    dataField: 'IntCantidad'
                },
                {
                    caption: 'IntFactor',
                    dataField: 'IntFactor'
                },
                {
                    caption: 'IntCantidadAgrupada',
                    dataField: 'IntCantidadAgrupada'
                },
                {
                    caption: 'IntValorUnitario',
                    dataField: 'IntValorUnitario'
                },
                {
                    caption: 'IntBase',
                    dataField: 'IntBase'
                },
                {
                    caption: 'IntEdad',
                    dataField: 'IntEdad'
                },
                {
                    caption: 'DatFecha',
                    dataField: 'DatFecha'
                },
                {
                    caption: 'DatFechaI',
                    dataField: 'DatFechaI'
                },
                {
                    caption: 'DatFechaf',
                    dataField: 'DatFechaf'
                },
                {
                    caption: 'StrVendedor',
                    dataField: 'StrVendedor'
                },
                {
                    caption: 'StrDescripcion',
                    dataField: 'StrDescripcion'
                },
                {
                    caption: 'IntOrigen',
                    dataField: 'IntOrigen'
                },
                {
                    caption: 'StrMoneda',
                    dataField: 'StrMoneda'
                },
                {
                    caption: 'IntDescuento',
                    dataField: 'IntDescuento'
                },
                {
                    caption: 'StrObservaciones',
                    dataField: 'StrObservaciones'
                },
                {
                    caption: 'StrVendedorExterno',
                    dataField: 'StrVendedorExterno'
                },
                {
                    caption: 'IntSubTotal',
                    dataField: 'IntSubTotal'
                },
                {
                    caption: 'IntIva',
                    dataField: 'IntIva'
                },

            ]
        });
    }

    //Eliminar NovedadesDocumentos
    $rootScope.EliminarNovedadesDocumentos = function (NovedadesDocumentos) {
        SrvNovedadesDocumentos.Eliminar(NovedadesDocumentos).then(function (data) {
            AlmacenNovedadesDocumentos.push([{
                type: "remove",
                key: NovedadesDocumentos
            }]);

            DevExpress.ui.notify("Registro eliminado con éxito", 'success', 3000);
        });
    }

    // Botón actualizar
    $("#BtnActualizarNovedadesDocumentos").dxButton({
        icon: "refresh", elementAttr: { title: "Actualizar" },
        onClick: function (e) {
            Maestro_NovedadesDocumentos_Obtener();
        }
    });

    //Carga los Datos al array
    $rootScope.cargarNovedadesDocumentos = function (data) {
        if (data != "") {
            data.forEach(function (d) {
                NovedadesDocumentos_Storage = d;
                AlmacenNovedadesDocumentos.push([{ type: "insert", data: NovedadesDocumentos_Storage }]);
            });
        }
        //$("#gridNovedadesDocumentos").dxDataGrid("instance").refresh();
    }
});

//Controlador de gestión de la NovedadesDocumentos
app.controller('GestionNovedadesDocumentosController', function GestionNovedadesDocumentosController($scope, $rootScope, $location, SrvComboTabla, SrvListaGenerica, SrvNovedadesDocumentos) {

    var Datos_NovedadesDocumentos_Tipo,
        Datos_NovedadesDocumentos_IntEmpresa,
        Datos_NovedadesDocumentos_StrTercero,
        Datos_NovedadesDocumentos_StrVinculado,
        Datos_NovedadesDocumentos_StrDoc,
        Datos_NovedadesDocumentos_StrProducto,
        Datos_NovedadesDocumentos_StrLote,
        Datos_NovedadesDocumentos_StrSerie,
        Datos_NovedadesDocumentos_StrSerie1,
        Datos_NovedadesDocumentos_StrDocumentoRef,
        Datos_NovedadesDocumentos_IntCantidad,
        Datos_NovedadesDocumentos_IntFactor,
        Datos_NovedadesDocumentos_IntCantidadAgrupada,
        Datos_NovedadesDocumentos_IntValorUnitario,
        Datos_NovedadesDocumentos_IntBase,
        Datos_NovedadesDocumentos_IntEdad,
        Datos_NovedadesDocumentos_DatFecha,
        Datos_NovedadesDocumentos_DatFechaI,
        Datos_NovedadesDocumentos_DatFechaf,
        Datos_NovedadesDocumentos_StrVendedor,
        Datos_NovedadesDocumentos_StrDescripcion,
        Datos_NovedadesDocumentos_IntOrigen,
        Datos_NovedadesDocumentos_StrMoneda,
        Datos_NovedadesDocumentos_IntDescuento,
        Datos_NovedadesDocumentos_StrObservaciones,
        Datos_NovedadesDocumentos_StrVendedorExterno,
        Datos_NovedadesDocumentos_IntSubTotal,
        Datos_NovedadesDocumentos_IntIva,


		Proceso = "Nuevo";

    var ValidarGestionNovedadesDocumentos = "ValidarGestionNovedadesDocumentos";
    $("#validacion_NovedadesDocumentos").dxValidationSummary(
	{
	    validationGroup: ValidarGestionNovedadesDocumentos
	});

    // Código
    $('#txtNovedadesDocumentos_Tipo').dxTextBox({
        tabIndex: codpermiso_NovedadesDocumentos + '0',
        accessKey: 'NovedadesDocumentos_Tipo',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_NovedadesDocumentos_Tipo = data.value;

            // Validar campo vacío
            if (Datos_NovedadesDocumentos_Tipo == '' || Datos_NovedadesDocumentos_Tipo == null) {
                $('#txtNovedadesDocumentos_Tipo').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionNovedadesDocumentos,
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
                MaestroExiste_v2(AlmacenNovedadesDocumentos, 'Tipo', data.component._changedValue, 'NovedadesDocumentos');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionNovedadesDocumentos,
        validationRules: [
        {
            type: 'required',
            message: 'Tipo requerido(a)'
        },
        ]
    });

    $('#txtNovedadesDocumentos_IntEmpresa').dxTextBox({
        tabIndex: codpermiso_NovedadesDocumentos + '1',
        accessKey: 'NovedadesDocumentos_IntEmpresa',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_NovedadesDocumentos_IntEmpresa = data.value;

            // Validar campo vacío
            if (Datos_NovedadesDocumentos_IntEmpresa == '' || Datos_NovedadesDocumentos_IntEmpresa == null) {
                $('#txtNovedadesDocumentos_IntEmpresa').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionNovedadesDocumentos,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'IntEmpresa requerido(a)'
                    },
                    ]
                });
            }
        },
        //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
        onFocusOut: function (data) {
            if (Proceso == 'Nuevo') {
                MaestroExiste_v2(AlmacenNovedadesDocumentos, 'IntEmpresa', data.component._changedValue, 'NovedadesDocumentos');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionNovedadesDocumentos,
        validationRules: [
        {
            type: 'required',
            message: 'IntEmpresa requerido(a)'
        },
        ]
    });

    $('#txtNovedadesDocumentos_StrTercero').dxTextBox({
        tabIndex: codpermiso_NovedadesDocumentos + '2',
        accessKey: 'NovedadesDocumentos_StrTercero',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_NovedadesDocumentos_StrTercero = data.value;

            // Validar campo vacío
            if (Datos_NovedadesDocumentos_StrTercero == '' || Datos_NovedadesDocumentos_StrTercero == null) {
                $('#txtNovedadesDocumentos_StrTercero').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionNovedadesDocumentos,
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
                MaestroExiste_v2(AlmacenNovedadesDocumentos, 'StrTercero', data.component._changedValue, 'NovedadesDocumentos');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionNovedadesDocumentos,
        validationRules: [
        {
            type: 'required',
            message: 'StrTercero requerido(a)'
        },
        ]
    });

    $('#txtNovedadesDocumentos_StrVinculado').dxTextBox({
        tabIndex: codpermiso_NovedadesDocumentos + '3',
        accessKey: 'NovedadesDocumentos_StrVinculado',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_NovedadesDocumentos_StrVinculado = data.value;

            // Validar campo vacío
            if (Datos_NovedadesDocumentos_StrVinculado == '' || Datos_NovedadesDocumentos_StrVinculado == null) {
                $('#txtNovedadesDocumentos_StrVinculado').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionNovedadesDocumentos,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'StrVinculado requerido(a)'
                    },
                    ]
                });
            }
        },
        //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
        onFocusOut: function (data) {
            if (Proceso == 'Nuevo') {
                MaestroExiste_v2(AlmacenNovedadesDocumentos, 'StrVinculado', data.component._changedValue, 'NovedadesDocumentos');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionNovedadesDocumentos,
        validationRules: [
        {
            type: 'required',
            message: 'StrVinculado requerido(a)'
        },
        ]
    });

    $('#txtNovedadesDocumentos_StrDoc').dxTextBox({
        tabIndex: codpermiso_NovedadesDocumentos + '4',
        accessKey: 'NovedadesDocumentos_StrDoc',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_NovedadesDocumentos_StrDoc = data.value;

            // Validar campo vacío
            if (Datos_NovedadesDocumentos_StrDoc == '' || Datos_NovedadesDocumentos_StrDoc == null) {
                $('#txtNovedadesDocumentos_StrDoc').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionNovedadesDocumentos,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'StrDoc requerido(a)'
                    },
                    ]
                });
            }
        },
        //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
        onFocusOut: function (data) {
            if (Proceso == 'Nuevo') {
                MaestroExiste_v2(AlmacenNovedadesDocumentos, 'StrDoc', data.component._changedValue, 'NovedadesDocumentos');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionNovedadesDocumentos,
        validationRules: [
        {
            type: 'required',
            message: 'StrDoc requerido(a)'
        },
        ]
    });

    $('#txtNovedadesDocumentos_StrProducto').dxTextBox({
        tabIndex: codpermiso_NovedadesDocumentos + '5',
        accessKey: 'NovedadesDocumentos_StrProducto',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_NovedadesDocumentos_StrProducto = data.value;

            // Validar campo vacío
            if (Datos_NovedadesDocumentos_StrProducto == '' || Datos_NovedadesDocumentos_StrProducto == null) {
                $('#txtNovedadesDocumentos_StrProducto').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionNovedadesDocumentos,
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
                MaestroExiste_v2(AlmacenNovedadesDocumentos, 'StrProducto', data.component._changedValue, 'NovedadesDocumentos');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionNovedadesDocumentos,
        validationRules: [
        {
            type: 'required',
            message: 'StrProducto requerido(a)'
        },
        ]
    });

    $('#txtNovedadesDocumentos_StrLote').dxTextBox({
        tabIndex: codpermiso_NovedadesDocumentos + '6',
        accessKey: 'NovedadesDocumentos_StrLote',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_NovedadesDocumentos_StrLote = data.value;

            // Validar campo vacío
            if (Datos_NovedadesDocumentos_StrLote == '' || Datos_NovedadesDocumentos_StrLote == null) {
                $('#txtNovedadesDocumentos_StrLote').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionNovedadesDocumentos,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'StrLote requerido(a)'
                    },
                    ]
                });
            }
        },
        //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
        onFocusOut: function (data) {
            if (Proceso == 'Nuevo') {
                MaestroExiste_v2(AlmacenNovedadesDocumentos, 'StrLote', data.component._changedValue, 'NovedadesDocumentos');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionNovedadesDocumentos,
        validationRules: [
        {
            type: 'required',
            message: 'StrLote requerido(a)'
        },
        ]
    });

    $('#txtNovedadesDocumentos_StrSerie').dxTextBox({
        tabIndex: codpermiso_NovedadesDocumentos + '7',
        accessKey: 'NovedadesDocumentos_StrSerie',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_NovedadesDocumentos_StrSerie = data.value;

            // Validar campo vacío
            if (Datos_NovedadesDocumentos_StrSerie == '' || Datos_NovedadesDocumentos_StrSerie == null) {
                $('#txtNovedadesDocumentos_StrSerie').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionNovedadesDocumentos,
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
                MaestroExiste_v2(AlmacenNovedadesDocumentos, 'StrSerie', data.component._changedValue, 'NovedadesDocumentos');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionNovedadesDocumentos,
        validationRules: [
        {
            type: 'required',
            message: 'StrSerie requerido(a)'
        },
        ]
    });

    $('#txtNovedadesDocumentos_StrSerie1').dxTextBox({
        tabIndex: codpermiso_NovedadesDocumentos + '8',
        accessKey: 'NovedadesDocumentos_StrSerie1',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_NovedadesDocumentos_StrSerie1 = data.value;

            // Validar campo vacío
            if (Datos_NovedadesDocumentos_StrSerie1 == '' || Datos_NovedadesDocumentos_StrSerie1 == null) {
                $('#txtNovedadesDocumentos_StrSerie1').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionNovedadesDocumentos,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'StrSerie1 requerido(a)'
                    },
                    ]
                });
            }
        },
        //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
        onFocusOut: function (data) {
            if (Proceso == 'Nuevo') {
                MaestroExiste_v2(AlmacenNovedadesDocumentos, 'StrSerie1', data.component._changedValue, 'NovedadesDocumentos');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionNovedadesDocumentos,
        validationRules: [
        {
            type: 'required',
            message: 'StrSerie1 requerido(a)'
        },
        ]
    });

    $('#txtNovedadesDocumentos_StrDocumentoRef').dxTextBox({
        tabIndex: codpermiso_NovedadesDocumentos + '9',
        accessKey: 'NovedadesDocumentos_StrDocumentoRef',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_NovedadesDocumentos_StrDocumentoRef = data.value;

            // Validar campo vacío
            if (Datos_NovedadesDocumentos_StrDocumentoRef == '' || Datos_NovedadesDocumentos_StrDocumentoRef == null) {
                $('#txtNovedadesDocumentos_StrDocumentoRef').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionNovedadesDocumentos,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'StrDocumentoRef requerido(a)'
                    },
                    ]
                });
            }
        },
        //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
        onFocusOut: function (data) {
            if (Proceso == 'Nuevo') {
                MaestroExiste_v2(AlmacenNovedadesDocumentos, 'StrDocumentoRef', data.component._changedValue, 'NovedadesDocumentos');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionNovedadesDocumentos,
        validationRules: [
        {
            type: 'required',
            message: 'StrDocumentoRef requerido(a)'
        },
        ]
    });

    $('#txtNovedadesDocumentos_IntCantidad').dxTextBox({
        tabIndex: codpermiso_NovedadesDocumentos + '10',
        accessKey: 'NovedadesDocumentos_IntCantidad',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_NovedadesDocumentos_IntCantidad = data.value;

            // Validar campo vacío
            if (Datos_NovedadesDocumentos_IntCantidad == '' || Datos_NovedadesDocumentos_IntCantidad == null) {
                $('#txtNovedadesDocumentos_IntCantidad').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionNovedadesDocumentos,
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
                MaestroExiste_v2(AlmacenNovedadesDocumentos, 'IntCantidad', data.component._changedValue, 'NovedadesDocumentos');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionNovedadesDocumentos,
        validationRules: [
        {
            type: 'required',
            message: 'IntCantidad requerido(a)'
        },
        ]
    });

    $('#txtNovedadesDocumentos_IntFactor').dxTextBox({
        tabIndex: codpermiso_NovedadesDocumentos + '11',
        accessKey: 'NovedadesDocumentos_IntFactor',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_NovedadesDocumentos_IntFactor = data.value;

            // Validar campo vacío
            if (Datos_NovedadesDocumentos_IntFactor == '' || Datos_NovedadesDocumentos_IntFactor == null) {
                $('#txtNovedadesDocumentos_IntFactor').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionNovedadesDocumentos,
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
                MaestroExiste_v2(AlmacenNovedadesDocumentos, 'IntFactor', data.component._changedValue, 'NovedadesDocumentos');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionNovedadesDocumentos,
        validationRules: [
        {
            type: 'required',
            message: 'IntFactor requerido(a)'
        },
        ]
    });

    $('#txtNovedadesDocumentos_IntCantidadAgrupada').dxTextBox({
        tabIndex: codpermiso_NovedadesDocumentos + '12',
        accessKey: 'NovedadesDocumentos_IntCantidadAgrupada',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_NovedadesDocumentos_IntCantidadAgrupada = data.value;

            // Validar campo vacío
            if (Datos_NovedadesDocumentos_IntCantidadAgrupada == '' || Datos_NovedadesDocumentos_IntCantidadAgrupada == null) {
                $('#txtNovedadesDocumentos_IntCantidadAgrupada').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionNovedadesDocumentos,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'IntCantidadAgrupada requerido(a)'
                    },
                    ]
                });
            }
        },
        //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
        onFocusOut: function (data) {
            if (Proceso == 'Nuevo') {
                MaestroExiste_v2(AlmacenNovedadesDocumentos, 'IntCantidadAgrupada', data.component._changedValue, 'NovedadesDocumentos');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionNovedadesDocumentos,
        validationRules: [
        {
            type: 'required',
            message: 'IntCantidadAgrupada requerido(a)'
        },
        ]
    });

    $('#txtNovedadesDocumentos_IntValorUnitario').dxTextBox({
        tabIndex: codpermiso_NovedadesDocumentos + '13',
        accessKey: 'NovedadesDocumentos_IntValorUnitario',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_NovedadesDocumentos_IntValorUnitario = data.value;

            // Validar campo vacío
            if (Datos_NovedadesDocumentos_IntValorUnitario == '' || Datos_NovedadesDocumentos_IntValorUnitario == null) {
                $('#txtNovedadesDocumentos_IntValorUnitario').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionNovedadesDocumentos,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'IntValorUnitario requerido(a)'
                    },
                    ]
                });
            }
        },
        //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
        onFocusOut: function (data) {
            if (Proceso == 'Nuevo') {
                MaestroExiste_v2(AlmacenNovedadesDocumentos, 'IntValorUnitario', data.component._changedValue, 'NovedadesDocumentos');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionNovedadesDocumentos,
        validationRules: [
        {
            type: 'required',
            message: 'IntValorUnitario requerido(a)'
        },
        ]
    });

    $('#txtNovedadesDocumentos_IntBase').dxTextBox({
        tabIndex: codpermiso_NovedadesDocumentos + '14',
        accessKey: 'NovedadesDocumentos_IntBase',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_NovedadesDocumentos_IntBase = data.value;

            // Validar campo vacío
            if (Datos_NovedadesDocumentos_IntBase == '' || Datos_NovedadesDocumentos_IntBase == null) {
                $('#txtNovedadesDocumentos_IntBase').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionNovedadesDocumentos,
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
                MaestroExiste_v2(AlmacenNovedadesDocumentos, 'IntBase', data.component._changedValue, 'NovedadesDocumentos');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionNovedadesDocumentos,
        validationRules: [
        {
            type: 'required',
            message: 'IntBase requerido(a)'
        },
        ]
    });

    $('#txtNovedadesDocumentos_IntEdad').dxTextBox({
        tabIndex: codpermiso_NovedadesDocumentos + '15',
        accessKey: 'NovedadesDocumentos_IntEdad',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_NovedadesDocumentos_IntEdad = data.value;

            // Validar campo vacío
            if (Datos_NovedadesDocumentos_IntEdad == '' || Datos_NovedadesDocumentos_IntEdad == null) {
                $('#txtNovedadesDocumentos_IntEdad').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionNovedadesDocumentos,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'IntEdad requerido(a)'
                    },
                    ]
                });
            }
        },
        //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
        onFocusOut: function (data) {
            if (Proceso == 'Nuevo') {
                MaestroExiste_v2(AlmacenNovedadesDocumentos, 'IntEdad', data.component._changedValue, 'NovedadesDocumentos');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionNovedadesDocumentos,
        validationRules: [
        {
            type: 'required',
            message: 'IntEdad requerido(a)'
        },
        ]
    });

    $('#txtNovedadesDocumentos_DatFecha').dxTextBox({
        tabIndex: codpermiso_NovedadesDocumentos + '16',
        accessKey: 'NovedadesDocumentos_DatFecha',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_NovedadesDocumentos_DatFecha = data.value;

            // Validar campo vacío
            if (Datos_NovedadesDocumentos_DatFecha == '' || Datos_NovedadesDocumentos_DatFecha == null) {
                $('#txtNovedadesDocumentos_DatFecha').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionNovedadesDocumentos,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'DatFecha requerido(a)'
                    },
                    ]
                });
            }
        },
        //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
        onFocusOut: function (data) {
            if (Proceso == 'Nuevo') {
                MaestroExiste_v2(AlmacenNovedadesDocumentos, 'DatFecha', data.component._changedValue, 'NovedadesDocumentos');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionNovedadesDocumentos,
        validationRules: [
        {
            type: 'required',
            message: 'DatFecha requerido(a)'
        },
        ]
    });

    $('#txtNovedadesDocumentos_DatFechaI').dxTextBox({
        tabIndex: codpermiso_NovedadesDocumentos + '17',
        accessKey: 'NovedadesDocumentos_DatFechaI',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_NovedadesDocumentos_DatFechaI = data.value;

            // Validar campo vacío
            if (Datos_NovedadesDocumentos_DatFechaI == '' || Datos_NovedadesDocumentos_DatFechaI == null) {
                $('#txtNovedadesDocumentos_DatFechaI').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionNovedadesDocumentos,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'DatFechaI requerido(a)'
                    },
                    ]
                });
            }
        },
        //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
        onFocusOut: function (data) {
            if (Proceso == 'Nuevo') {
                MaestroExiste_v2(AlmacenNovedadesDocumentos, 'DatFechaI', data.component._changedValue, 'NovedadesDocumentos');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionNovedadesDocumentos,
        validationRules: [
        {
            type: 'required',
            message: 'DatFechaI requerido(a)'
        },
        ]
    });

    $('#txtNovedadesDocumentos_DatFechaf').dxTextBox({
        tabIndex: codpermiso_NovedadesDocumentos + '18',
        accessKey: 'NovedadesDocumentos_DatFechaf',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_NovedadesDocumentos_DatFechaf = data.value;

            // Validar campo vacío
            if (Datos_NovedadesDocumentos_DatFechaf == '' || Datos_NovedadesDocumentos_DatFechaf == null) {
                $('#txtNovedadesDocumentos_DatFechaf').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionNovedadesDocumentos,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'DatFechaf requerido(a)'
                    },
                    ]
                });
            }
        },
        //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
        onFocusOut: function (data) {
            if (Proceso == 'Nuevo') {
                MaestroExiste_v2(AlmacenNovedadesDocumentos, 'DatFechaf', data.component._changedValue, 'NovedadesDocumentos');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionNovedadesDocumentos,
        validationRules: [
        {
            type: 'required',
            message: 'DatFechaf requerido(a)'
        },
        ]
    });

    $('#txtNovedadesDocumentos_StrVendedor').dxTextBox({
        tabIndex: codpermiso_NovedadesDocumentos + '19',
        accessKey: 'NovedadesDocumentos_StrVendedor',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_NovedadesDocumentos_StrVendedor = data.value;

            // Validar campo vacío
            if (Datos_NovedadesDocumentos_StrVendedor == '' || Datos_NovedadesDocumentos_StrVendedor == null) {
                $('#txtNovedadesDocumentos_StrVendedor').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionNovedadesDocumentos,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'StrVendedor requerido(a)'
                    },
                    ]
                });
            }
        },
        //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
        onFocusOut: function (data) {
            if (Proceso == 'Nuevo') {
                MaestroExiste_v2(AlmacenNovedadesDocumentos, 'StrVendedor', data.component._changedValue, 'NovedadesDocumentos');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionNovedadesDocumentos,
        validationRules: [
        {
            type: 'required',
            message: 'StrVendedor requerido(a)'
        },
        ]
    });

    $('#txtNovedadesDocumentos_StrDescripcion').dxTextBox({
        tabIndex: codpermiso_NovedadesDocumentos + '20',
        accessKey: 'NovedadesDocumentos_StrDescripcion',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_NovedadesDocumentos_StrDescripcion = data.value;

            // Validar campo vacío
            if (Datos_NovedadesDocumentos_StrDescripcion == '' || Datos_NovedadesDocumentos_StrDescripcion == null) {
                $('#txtNovedadesDocumentos_StrDescripcion').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionNovedadesDocumentos,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'StrDescripcion requerido(a)'
                    },
                    ]
                });
            }
        },
        //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
        onFocusOut: function (data) {
            if (Proceso == 'Nuevo') {
                MaestroExiste_v2(AlmacenNovedadesDocumentos, 'StrDescripcion', data.component._changedValue, 'NovedadesDocumentos');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionNovedadesDocumentos,
        validationRules: [
        {
            type: 'required',
            message: 'StrDescripcion requerido(a)'
        },
        ]
    });

    $('#txtNovedadesDocumentos_IntOrigen').dxTextBox({
        tabIndex: codpermiso_NovedadesDocumentos + '21',
        accessKey: 'NovedadesDocumentos_IntOrigen',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_NovedadesDocumentos_IntOrigen = data.value;

            // Validar campo vacío
            if (Datos_NovedadesDocumentos_IntOrigen == '' || Datos_NovedadesDocumentos_IntOrigen == null) {
                $('#txtNovedadesDocumentos_IntOrigen').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionNovedadesDocumentos,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'IntOrigen requerido(a)'
                    },
                    ]
                });
            }
        },
        //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
        onFocusOut: function (data) {
            if (Proceso == 'Nuevo') {
                MaestroExiste_v2(AlmacenNovedadesDocumentos, 'IntOrigen', data.component._changedValue, 'NovedadesDocumentos');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionNovedadesDocumentos,
        validationRules: [
        {
            type: 'required',
            message: 'IntOrigen requerido(a)'
        },
        ]
    });

    $('#txtNovedadesDocumentos_StrMoneda').dxTextBox({
        tabIndex: codpermiso_NovedadesDocumentos + '22',
        accessKey: 'NovedadesDocumentos_StrMoneda',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_NovedadesDocumentos_StrMoneda = data.value;

            // Validar campo vacío
            if (Datos_NovedadesDocumentos_StrMoneda == '' || Datos_NovedadesDocumentos_StrMoneda == null) {
                $('#txtNovedadesDocumentos_StrMoneda').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionNovedadesDocumentos,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'StrMoneda requerido(a)'
                    },
                    ]
                });
            }
        },
        //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
        onFocusOut: function (data) {
            if (Proceso == 'Nuevo') {
                MaestroExiste_v2(AlmacenNovedadesDocumentos, 'StrMoneda', data.component._changedValue, 'NovedadesDocumentos');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionNovedadesDocumentos,
        validationRules: [
        {
            type: 'required',
            message: 'StrMoneda requerido(a)'
        },
        ]
    });

    $('#txtNovedadesDocumentos_IntDescuento').dxTextBox({
        tabIndex: codpermiso_NovedadesDocumentos + '23',
        accessKey: 'NovedadesDocumentos_IntDescuento',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_NovedadesDocumentos_IntDescuento = data.value;

            // Validar campo vacío
            if (Datos_NovedadesDocumentos_IntDescuento == '' || Datos_NovedadesDocumentos_IntDescuento == null) {
                $('#txtNovedadesDocumentos_IntDescuento').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionNovedadesDocumentos,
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
                MaestroExiste_v2(AlmacenNovedadesDocumentos, 'IntDescuento', data.component._changedValue, 'NovedadesDocumentos');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionNovedadesDocumentos,
        validationRules: [
        {
            type: 'required',
            message: 'IntDescuento requerido(a)'
        },
        ]
    });

    $('#txtNovedadesDocumentos_StrObservaciones').dxTextBox({
        tabIndex: codpermiso_NovedadesDocumentos + '24',
        accessKey: 'NovedadesDocumentos_StrObservaciones',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_NovedadesDocumentos_StrObservaciones = data.value;

            // Validar campo vacío
            if (Datos_NovedadesDocumentos_StrObservaciones == '' || Datos_NovedadesDocumentos_StrObservaciones == null) {
                $('#txtNovedadesDocumentos_StrObservaciones').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionNovedadesDocumentos,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'StrObservaciones requerido(a)'
                    },
                    ]
                });
            }
        },
        //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
        onFocusOut: function (data) {
            if (Proceso == 'Nuevo') {
                MaestroExiste_v2(AlmacenNovedadesDocumentos, 'StrObservaciones', data.component._changedValue, 'NovedadesDocumentos');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionNovedadesDocumentos,
        validationRules: [
        {
            type: 'required',
            message: 'StrObservaciones requerido(a)'
        },
        ]
    });

    $('#txtNovedadesDocumentos_StrVendedorExterno').dxTextBox({
        tabIndex: codpermiso_NovedadesDocumentos + '26',
        accessKey: 'NovedadesDocumentos_StrVendedorExterno',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_NovedadesDocumentos_StrVendedorExterno = data.value;

            // Validar campo vacío
            if (Datos_NovedadesDocumentos_StrVendedorExterno == '' || Datos_NovedadesDocumentos_StrVendedorExterno == null) {
                $('#txtNovedadesDocumentos_StrVendedorExterno').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionNovedadesDocumentos,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'StrVendedorExterno requerido(a)'
                    },
                    ]
                });
            }
        },
        //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
        onFocusOut: function (data) {
            if (Proceso == 'Nuevo') {
                MaestroExiste_v2(AlmacenNovedadesDocumentos, 'StrVendedorExterno', data.component._changedValue, 'NovedadesDocumentos');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionNovedadesDocumentos,
        validationRules: [
        {
            type: 'required',
            message: 'StrVendedorExterno requerido(a)'
        },
        ]
    });

    $('#txtNovedadesDocumentos_IntSubTotal').dxTextBox({
        tabIndex: codpermiso_NovedadesDocumentos + '27',
        accessKey: 'NovedadesDocumentos_IntSubTotal',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_NovedadesDocumentos_IntSubTotal = data.value;

            // Validar campo vacío
            if (Datos_NovedadesDocumentos_IntSubTotal == '' || Datos_NovedadesDocumentos_IntSubTotal == null) {
                $('#txtNovedadesDocumentos_IntSubTotal').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionNovedadesDocumentos,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'IntSubTotal requerido(a)'
                    },
                    ]
                });
            }
        },
        //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
        onFocusOut: function (data) {
            if (Proceso == 'Nuevo') {
                MaestroExiste_v2(AlmacenNovedadesDocumentos, 'IntSubTotal', data.component._changedValue, 'NovedadesDocumentos');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionNovedadesDocumentos,
        validationRules: [
        {
            type: 'required',
            message: 'IntSubTotal requerido(a)'
        },
        ]
    });

    $('#txtNovedadesDocumentos_IntIva').dxTextBox({
        tabIndex: codpermiso_NovedadesDocumentos + '28',
        accessKey: 'NovedadesDocumentos_IntIva',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_NovedadesDocumentos_IntIva = data.value;

            // Validar campo vacío
            if (Datos_NovedadesDocumentos_IntIva == '' || Datos_NovedadesDocumentos_IntIva == null) {
                $('#txtNovedadesDocumentos_IntIva').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionNovedadesDocumentos,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'IntIva requerido(a)'
                    },
                    ]
                });
            }
        },
        //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
        onFocusOut: function (data) {
            if (Proceso == 'Nuevo') {
                MaestroExiste_v2(AlmacenNovedadesDocumentos, 'IntIva', data.component._changedValue, 'NovedadesDocumentos');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionNovedadesDocumentos,
        validationRules: [
        {
            type: 'required',
            message: 'IntIva requerido(a)'
        },
        ]
    });



    // Botón Guardar
    $("#BtnGuardarNovedadesDocumentos").dxButton({
        tabIndex: codpermiso_NovedadesDocumentos + '28',
        icon: 'save',
        text: "Guardar",
        type: "default",
        validationGroup: ValidarGestionNovedadesDocumentos,
        onClick: function (e) {
            // Validar campo vacío
            if (Datos_NovedadesDocumentos_Tipo == '' || Datos_NovedadesDocumentos_Tipo == null) {
                $('#txtNovedadesDocumentos_Tipo').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionNovedadesDocumentos,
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
            if (Datos_NovedadesDocumentos_IntEmpresa == '' || Datos_NovedadesDocumentos_IntEmpresa == null) {
                $('#txtNovedadesDocumentos_IntEmpresa').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionNovedadesDocumentos,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'IntEmpresa requerido(a)'
                    },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_NovedadesDocumentos_StrTercero == '' || Datos_NovedadesDocumentos_StrTercero == null) {
                $('#txtNovedadesDocumentos_StrTercero').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionNovedadesDocumentos,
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
            if (Datos_NovedadesDocumentos_StrVinculado == '' || Datos_NovedadesDocumentos_StrVinculado == null) {
                $('#txtNovedadesDocumentos_StrVinculado').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionNovedadesDocumentos,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'StrVinculado requerido(a)'
                    },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_NovedadesDocumentos_StrDoc == '' || Datos_NovedadesDocumentos_StrDoc == null) {
                $('#txtNovedadesDocumentos_StrDoc').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionNovedadesDocumentos,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'StrDoc requerido(a)'
                    },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_NovedadesDocumentos_StrProducto == '' || Datos_NovedadesDocumentos_StrProducto == null) {
                $('#txtNovedadesDocumentos_StrProducto').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionNovedadesDocumentos,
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
            if (Datos_NovedadesDocumentos_StrLote == '' || Datos_NovedadesDocumentos_StrLote == null) {
                $('#txtNovedadesDocumentos_StrLote').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionNovedadesDocumentos,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'StrLote requerido(a)'
                    },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_NovedadesDocumentos_StrSerie == '' || Datos_NovedadesDocumentos_StrSerie == null) {
                $('#txtNovedadesDocumentos_StrSerie').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionNovedadesDocumentos,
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
            if (Datos_NovedadesDocumentos_StrSerie1 == '' || Datos_NovedadesDocumentos_StrSerie1 == null) {
                $('#txtNovedadesDocumentos_StrSerie1').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionNovedadesDocumentos,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'StrSerie1 requerido(a)'
                    },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_NovedadesDocumentos_StrDocumentoRef == '' || Datos_NovedadesDocumentos_StrDocumentoRef == null) {
                $('#txtNovedadesDocumentos_StrDocumentoRef').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionNovedadesDocumentos,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'StrDocumentoRef requerido(a)'
                    },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_NovedadesDocumentos_IntCantidad == '' || Datos_NovedadesDocumentos_IntCantidad == null) {
                $('#txtNovedadesDocumentos_IntCantidad').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionNovedadesDocumentos,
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
            if (Datos_NovedadesDocumentos_IntFactor == '' || Datos_NovedadesDocumentos_IntFactor == null) {
                $('#txtNovedadesDocumentos_IntFactor').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionNovedadesDocumentos,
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
            if (Datos_NovedadesDocumentos_IntCantidadAgrupada == '' || Datos_NovedadesDocumentos_IntCantidadAgrupada == null) {
                $('#txtNovedadesDocumentos_IntCantidadAgrupada').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionNovedadesDocumentos,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'IntCantidadAgrupada requerido(a)'
                    },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_NovedadesDocumentos_IntValorUnitario == '' || Datos_NovedadesDocumentos_IntValorUnitario == null) {
                $('#txtNovedadesDocumentos_IntValorUnitario').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionNovedadesDocumentos,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'IntValorUnitario requerido(a)'
                    },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_NovedadesDocumentos_IntBase == '' || Datos_NovedadesDocumentos_IntBase == null) {
                $('#txtNovedadesDocumentos_IntBase').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionNovedadesDocumentos,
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
            if (Datos_NovedadesDocumentos_IntEdad == '' || Datos_NovedadesDocumentos_IntEdad == null) {
                $('#txtNovedadesDocumentos_IntEdad').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionNovedadesDocumentos,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'IntEdad requerido(a)'
                    },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_NovedadesDocumentos_DatFecha == '' || Datos_NovedadesDocumentos_DatFecha == null) {
                $('#txtNovedadesDocumentos_DatFecha').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionNovedadesDocumentos,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'DatFecha requerido(a)'
                    },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_NovedadesDocumentos_DatFechaI == '' || Datos_NovedadesDocumentos_DatFechaI == null) {
                $('#txtNovedadesDocumentos_DatFechaI').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionNovedadesDocumentos,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'DatFechaI requerido(a)'
                    },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_NovedadesDocumentos_DatFechaf == '' || Datos_NovedadesDocumentos_DatFechaf == null) {
                $('#txtNovedadesDocumentos_DatFechaf').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionNovedadesDocumentos,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'DatFechaf requerido(a)'
                    },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_NovedadesDocumentos_StrVendedor == '' || Datos_NovedadesDocumentos_StrVendedor == null) {
                $('#txtNovedadesDocumentos_StrVendedor').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionNovedadesDocumentos,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'StrVendedor requerido(a)'
                    },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_NovedadesDocumentos_StrDescripcion == '' || Datos_NovedadesDocumentos_StrDescripcion == null) {
                $('#txtNovedadesDocumentos_StrDescripcion').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionNovedadesDocumentos,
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
            if (Datos_NovedadesDocumentos_IntOrigen == '' || Datos_NovedadesDocumentos_IntOrigen == null) {
                $('#txtNovedadesDocumentos_IntOrigen').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionNovedadesDocumentos,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'IntOrigen requerido(a)'
                    },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_NovedadesDocumentos_StrMoneda == '' || Datos_NovedadesDocumentos_StrMoneda == null) {
                $('#txtNovedadesDocumentos_StrMoneda').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionNovedadesDocumentos,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'StrMoneda requerido(a)'
                    },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_NovedadesDocumentos_IntDescuento == '' || Datos_NovedadesDocumentos_IntDescuento == null) {
                $('#txtNovedadesDocumentos_IntDescuento').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionNovedadesDocumentos,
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
            if (Datos_NovedadesDocumentos_StrObservaciones == '' || Datos_NovedadesDocumentos_StrObservaciones == null) {
                $('#txtNovedadesDocumentos_StrObservaciones').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionNovedadesDocumentos,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'StrObservaciones requerido(a)'
                    },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_NovedadesDocumentos_StrVendedorExterno == '' || Datos_NovedadesDocumentos_StrVendedorExterno == null) {
                $('#txtNovedadesDocumentos_StrVendedorExterno').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionNovedadesDocumentos,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'StrVendedorExterno requerido(a)'
                    },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_NovedadesDocumentos_IntSubTotal == '' || Datos_NovedadesDocumentos_IntSubTotal == null) {
                $('#txtNovedadesDocumentos_IntSubTotal').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionNovedadesDocumentos,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'IntSubTotal requerido(a)'
                    },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_NovedadesDocumentos_IntIva == '' || Datos_NovedadesDocumentos_IntIva == null) {
                $('#txtNovedadesDocumentos_IntIva').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionNovedadesDocumentos,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'IntIva requerido(a)'
                    },
                    ]
                });
            }



            var result = e.validationGroup.validate();
            if (result.isValid) {
                GuardarNovedadesDocumentos();
            }
        }
    });

    // Guardar NovedadesDocumentos
    function GuardarNovedadesDocumentos() {
        //Nuevo
        if (Proceso == "Nuevo") {

            var ObjNovedadesDocumentos = ({
                Tipo: Datos_NovedadesDocumentos_Tipo,
                IntEmpresa: Datos_NovedadesDocumentos_IntEmpresa,
                StrTercero: Datos_NovedadesDocumentos_StrTercero,
                StrVinculado: Datos_NovedadesDocumentos_StrVinculado,
                StrDoc: Datos_NovedadesDocumentos_StrDoc,
                StrProducto: Datos_NovedadesDocumentos_StrProducto,
                StrLote: Datos_NovedadesDocumentos_StrLote,
                StrSerie: Datos_NovedadesDocumentos_StrSerie,
                StrSerie1: Datos_NovedadesDocumentos_StrSerie1,
                StrDocumentoRef: Datos_NovedadesDocumentos_StrDocumentoRef,
                IntCantidad: Datos_NovedadesDocumentos_IntCantidad,
                IntFactor: Datos_NovedadesDocumentos_IntFactor,
                IntCantidadAgrupada: Datos_NovedadesDocumentos_IntCantidadAgrupada,
                IntValorUnitario: Datos_NovedadesDocumentos_IntValorUnitario,
                IntBase: Datos_NovedadesDocumentos_IntBase,
                IntEdad: Datos_NovedadesDocumentos_IntEdad,
                DatFecha: Datos_NovedadesDocumentos_DatFecha,
                DatFechaI: Datos_NovedadesDocumentos_DatFechaI,
                DatFechaf: Datos_NovedadesDocumentos_DatFechaf,
                StrVendedor: Datos_NovedadesDocumentos_StrVendedor,
                StrDescripcion: Datos_NovedadesDocumentos_StrDescripcion,
                IntOrigen: Datos_NovedadesDocumentos_IntOrigen,
                StrMoneda: Datos_NovedadesDocumentos_StrMoneda,
                IntDescuento: Datos_NovedadesDocumentos_IntDescuento,
                StrObservaciones: Datos_NovedadesDocumentos_StrObservaciones,
                StrVendedorExterno: Datos_NovedadesDocumentos_StrVendedorExterno,
                IntSubTotal: Datos_NovedadesDocumentos_IntSubTotal,
                IntIva: Datos_NovedadesDocumentos_IntIva,

            });

            SrvNovedadesDocumentos.Guardar(ObjNovedadesDocumentos).then(function (data) {
                data = data.Datos;
                var NuevaNovedadesDocumentos = [{
                    Tipo: data.Tipo,
                    IntEmpresa: data.IntEmpresa,
                    StrTercero: data.StrTercero,
                    StrVinculado: data.StrVinculado,
                    StrDoc: data.StrDoc,
                    StrProducto: data.StrProducto,
                    StrLote: data.StrLote,
                    StrSerie: data.StrSerie,
                    StrSerie1: data.StrSerie1,
                    StrDocumentoRef: data.StrDocumentoRef,
                    IntCantidad: data.IntCantidad,
                    IntFactor: data.IntFactor,
                    IntCantidadAgrupada: data.IntCantidadAgrupada,
                    IntValorUnitario: data.IntValorUnitario,
                    IntBase: data.IntBase,
                    IntEdad: data.IntEdad,
                    DatFecha: data.DatFecha,
                    DatFechaI: data.DatFechaI,
                    DatFechaf: data.DatFechaf,
                    StrVendedor: data.StrVendedor,
                    StrDescripcion: data.StrDescripcion,
                    IntOrigen: data.IntOrigen,
                    StrMoneda: data.StrMoneda,
                    IntDescuento: data.IntDescuento,
                    StrObservaciones: data.StrObservaciones,
                    StrVendedorExterno: data.StrVendedorExterno,
                    IntSubTotal: data.IntSubTotal,
                    IntIva: data.IntIva,

                }];

                CodigoNovedadesDocumentosGlobal = data.IdSeguridad;
                $rootScope.cargarNovedadesDocumentos(NuevaNovedadesDocumentos);
                FocoRegistro(data.IdSeguridad);
                //$("#gridNovedadesDocumentos").dxDataGrid("instance").refresh();
                //$("#gridNovedadesDocumentos").dxDataGrid("instance").focus();

                NovedadesDocumentosIrAConsulta();
                LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
            }
			, function (response) {
			    $('#NovedadesDocumentos_IdSeguridad').focus();
			}
			);
        }

        //Editar
        if (Proceso == "Editar") {

            var ObjNovedadesDocumentos = ({
                Tipo: Datos_NovedadesDocumentos_Tipo,
                IntEmpresa: Datos_NovedadesDocumentos_IntEmpresa,
                StrTercero: Datos_NovedadesDocumentos_StrTercero,
                StrVinculado: Datos_NovedadesDocumentos_StrVinculado,
                StrDoc: Datos_NovedadesDocumentos_StrDoc,
                StrProducto: Datos_NovedadesDocumentos_StrProducto,
                StrLote: Datos_NovedadesDocumentos_StrLote,
                StrSerie: Datos_NovedadesDocumentos_StrSerie,
                StrSerie1: Datos_NovedadesDocumentos_StrSerie1,
                StrDocumentoRef: Datos_NovedadesDocumentos_StrDocumentoRef,
                IntCantidad: Datos_NovedadesDocumentos_IntCantidad,
                IntFactor: Datos_NovedadesDocumentos_IntFactor,
                IntCantidadAgrupada: Datos_NovedadesDocumentos_IntCantidadAgrupada,
                IntValorUnitario: Datos_NovedadesDocumentos_IntValorUnitario,
                IntBase: Datos_NovedadesDocumentos_IntBase,
                IntEdad: Datos_NovedadesDocumentos_IntEdad,
                DatFecha: Datos_NovedadesDocumentos_DatFecha,
                DatFechaI: Datos_NovedadesDocumentos_DatFechaI,
                DatFechaf: Datos_NovedadesDocumentos_DatFechaf,
                StrVendedor: Datos_NovedadesDocumentos_StrVendedor,
                StrDescripcion: Datos_NovedadesDocumentos_StrDescripcion,
                IntOrigen: Datos_NovedadesDocumentos_IntOrigen,
                StrMoneda: Datos_NovedadesDocumentos_StrMoneda,
                IntDescuento: Datos_NovedadesDocumentos_IntDescuento,
                StrObservaciones: Datos_NovedadesDocumentos_StrObservaciones,
                StrVendedorExterno: Datos_NovedadesDocumentos_StrVendedorExterno,
                IntSubTotal: Datos_NovedadesDocumentos_IntSubTotal,
                IntIva: Datos_NovedadesDocumentos_IntIva,

            });

            SrvNovedadesDocumentos.Editar(ObjNovedadesDocumentos, CodigoNovedadesDocumentosGlobal).then(function (data) {
                data = data.Datos;
                var NovedadesDocumentosActualizada = {
                    Tipo: data.Tipo,
                    IntEmpresa: data.IntEmpresa,
                    StrTercero: data.StrTercero,
                    StrVinculado: data.StrVinculado,
                    StrDoc: data.StrDoc,
                    StrProducto: data.StrProducto,
                    StrLote: data.StrLote,
                    StrSerie: data.StrSerie,
                    StrSerie1: data.StrSerie1,
                    StrDocumentoRef: data.StrDocumentoRef,
                    IntCantidad: data.IntCantidad,
                    IntFactor: data.IntFactor,
                    IntCantidadAgrupada: data.IntCantidadAgrupada,
                    IntValorUnitario: data.IntValorUnitario,
                    IntBase: data.IntBase,
                    IntEdad: data.IntEdad,
                    DatFecha: data.DatFecha,
                    DatFechaI: data.DatFechaI,
                    DatFechaf: data.DatFechaf,
                    StrVendedor: data.StrVendedor,
                    StrDescripcion: data.StrDescripcion,
                    IntOrigen: data.IntOrigen,
                    StrMoneda: data.StrMoneda,
                    IntDescuento: data.IntDescuento,
                    StrObservaciones: data.StrObservaciones,
                    StrVendedorExterno: data.StrVendedorExterno,
                    IntSubTotal: data.IntSubTotal,
                    IntIva: data.IntIva,

                };

                //Si solo cambio datos de la NovedadesDocumentos, entonces solo hacemos update
                AlmacenNovedadesDocumentos.push([{
                    type: "update",
                    key: CodigoNovedadesDocumentosGlobal,
                    data: NovedadesDocumentosActualizada
                }]);

                CodigoNovedadesDocumentosGlobal = data.IdSeguridad;
                limpiarNovedadesDocumentos();
                FocoRegistro(data.IdSeguridad);
                //$("#gridNovedadesDocumentos").dxDataGrid("instance").refresh();
                //$("#gridNovedadesDocumentos").dxDataGrid("instance").focus();
                LoadSwalBasic('success', 'Notificación', 'Registro actualizado correctamente.', 'btn btn-success', 'Aceptar');

                NovedadesDocumentosIrAConsulta();
            }, function (response) {
                $('#NovedadesDocumentos_IdSeguridad').focus();
            });
        }

    }

    function FocoRegistro(registro) {
        setTimeout(function () {
            $("#gridNovedadesDocumentos").dxDataGrid({ focusedRowKey: registro });
        }, 500);
    }

    //Nuevo
    $rootScope.nuevaNovedadesDocumentos = function () {
        // Limpiar formulario
        limpiarNovedadesDocumentos();

        Proceso = "Nuevo";

        $('input[accesskey="NovedadesDocumentos_IdSeguridad"]').attr('id', 'NovedadesDocumentos_IdSeguridad');
        $('#NovedadesDocumentos_IdSeguridad').focus();

    }

    //Editar
    $rootScope.editarNovedadesDocumentos = function (data) {
        CodigoNovedadesDocumentosGlobal = data.IdSeguridad;
        //MODIFICAR EL SEGUNDO PARAMETRO SEGUN SEA EL CASO (BLOQUEO)
        Set_NovedadesDocumentos_Tipo(data.Tipo, true);
        Set_NovedadesDocumentos_IntEmpresa(data.IntEmpresa, true);
        Set_NovedadesDocumentos_StrTercero(data.StrTercero, true);
        Set_NovedadesDocumentos_StrVinculado(data.StrVinculado, true);
        Set_NovedadesDocumentos_StrDoc(data.StrDoc, true);
        Set_NovedadesDocumentos_StrProducto(data.StrProducto, true);
        Set_NovedadesDocumentos_StrLote(data.StrLote, true);
        Set_NovedadesDocumentos_StrSerie(data.StrSerie, true);
        Set_NovedadesDocumentos_StrSerie1(data.StrSerie1, true);
        Set_NovedadesDocumentos_StrDocumentoRef(data.StrDocumentoRef, true);
        Set_NovedadesDocumentos_IntCantidad(data.IntCantidad, true);
        Set_NovedadesDocumentos_IntFactor(data.IntFactor, true);
        Set_NovedadesDocumentos_IntCantidadAgrupada(data.IntCantidadAgrupada, true);
        Set_NovedadesDocumentos_IntValorUnitario(data.IntValorUnitario, true);
        Set_NovedadesDocumentos_IntBase(data.IntBase, true);
        Set_NovedadesDocumentos_IntEdad(data.IntEdad, true);
        Set_NovedadesDocumentos_DatFecha(data.DatFecha, true);
        Set_NovedadesDocumentos_DatFechaI(data.DatFechaI, true);
        Set_NovedadesDocumentos_DatFechaf(data.DatFechaf, true);
        Set_NovedadesDocumentos_StrVendedor(data.StrVendedor, true);
        Set_NovedadesDocumentos_StrDescripcion(data.StrDescripcion, true);
        Set_NovedadesDocumentos_IntOrigen(data.IntOrigen, true);
        Set_NovedadesDocumentos_StrMoneda(data.StrMoneda, true);
        Set_NovedadesDocumentos_IntDescuento(data.IntDescuento, true);
        Set_NovedadesDocumentos_StrObservaciones(data.StrObservaciones, true);
        Set_NovedadesDocumentos_StrVendedorExterno(data.StrVendedorExterno, true);
        Set_NovedadesDocumentos_IntSubTotal(data.IntSubTotal, true);
        Set_NovedadesDocumentos_IntIva(data.IntIva, true);


        Proceso = "Editar";

        //MODIFICAR "CONTROLADOR_CAMPO" por el campo siguiente que debe tener el focus al editar
        $('input[accesskey="CONTROLADOR_CAMPO"]').attr('id', 'CONTROLADOR_CAMPO');
        $('#CONTROLADOR_CAMPO').focus();

    }

    // Función para limpiar el formulario de NovedadesDocumentos
    limpiarNovedadesDocumentos = function () {
        //AGREGAR EL PARAMETRO FALSE SI SE DESEA DESBLOQUEAR
        Set_NovedadesDocumentos_Tipo('', false);
        Set_NovedadesDocumentos_IntEmpresa('', false);
        Set_NovedadesDocumentos_StrTercero('', false);
        Set_NovedadesDocumentos_StrVinculado('', false);
        Set_NovedadesDocumentos_StrDoc('', false);
        Set_NovedadesDocumentos_StrProducto('', false);
        Set_NovedadesDocumentos_StrLote('', false);
        Set_NovedadesDocumentos_StrSerie('', false);
        Set_NovedadesDocumentos_StrSerie1('', false);
        Set_NovedadesDocumentos_StrDocumentoRef('', false);
        Set_NovedadesDocumentos_IntCantidad('', false);
        Set_NovedadesDocumentos_IntFactor('', false);
        Set_NovedadesDocumentos_IntCantidadAgrupada('', false);
        Set_NovedadesDocumentos_IntValorUnitario('', false);
        Set_NovedadesDocumentos_IntBase('', false);
        Set_NovedadesDocumentos_IntEdad('', false);
        Set_NovedadesDocumentos_DatFecha('', false);
        Set_NovedadesDocumentos_DatFechaI('', false);
        Set_NovedadesDocumentos_DatFechaf('', false);
        Set_NovedadesDocumentos_StrVendedor('', false);
        Set_NovedadesDocumentos_StrDescripcion('', false);
        Set_NovedadesDocumentos_IntOrigen('', false);
        Set_NovedadesDocumentos_StrMoneda('', false);
        Set_NovedadesDocumentos_IntDescuento('', false);
        Set_NovedadesDocumentos_StrObservaciones('', false);
        Set_NovedadesDocumentos_StrVendedorExterno('', false);
        Set_NovedadesDocumentos_IntSubTotal('', false);
        Set_NovedadesDocumentos_IntIva('', false);


        Proceso = "Nuevo";
        $('.validation-summary-errors').remove();
    }

    $("#BtnCancelarNovedadesDocumentos").dxButton({
        tabIndex: codpermiso_NovedadesDocumentos + '29',
        icon: "close",
        text: "Cerrar",
        type: "normal",
        onClick: function (e) {
            NovedadesDocumentosIrAConsulta();
        }
    });

    document.addEventListener('keyup', function (evt) {
        //Validamos tecla F2 para actualizar
        if (evt.key == 'F2' && Editar == "visibility") {
            //Validamos si la clave primaria del maestro esta llena
            if (CodigoNovedadesDocumentosGlobal != undefined && CodigoNovedadesDocumentosGlobal != "") {
                AlmacenNovedadesDocumentos.byKey(CodigoNovedadesDocumentosGlobal).done(function (data) {
                    NovedadesDocumentosIrAGestion();
                    $rootScope.editarNovedadesDocumentos(data);
                }).fail(function (error) {
                    console.log(error);
                });
            }
        }
    });
});

// Funciones para asignar valores a los campos
function Set_NovedadesDocumentos_Tipo(Tipo_NovedadesDocumentos, deshabilitado) {
    $('#txtNovedadesDocumentos_Tipo').dxTextBox({ value: Tipo_NovedadesDocumentos, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_NovedadesDocumentos_IntEmpresa(IntEmpresa_NovedadesDocumentos, deshabilitado) {
    $('#txtNovedadesDocumentos_IntEmpresa').dxTextBox({ value: IntEmpresa_NovedadesDocumentos, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_NovedadesDocumentos_StrTercero(StrTercero_NovedadesDocumentos, deshabilitado) {
    $('#txtNovedadesDocumentos_StrTercero').dxTextBox({ value: StrTercero_NovedadesDocumentos, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_NovedadesDocumentos_StrVinculado(StrVinculado_NovedadesDocumentos, deshabilitado) {
    $('#txtNovedadesDocumentos_StrVinculado').dxTextBox({ value: StrVinculado_NovedadesDocumentos, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_NovedadesDocumentos_StrDoc(StrDoc_NovedadesDocumentos, deshabilitado) {
    $('#txtNovedadesDocumentos_StrDoc').dxTextBox({ value: StrDoc_NovedadesDocumentos, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_NovedadesDocumentos_StrProducto(StrProducto_NovedadesDocumentos, deshabilitado) {
    $('#txtNovedadesDocumentos_StrProducto').dxTextBox({ value: StrProducto_NovedadesDocumentos, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_NovedadesDocumentos_StrLote(StrLote_NovedadesDocumentos, deshabilitado) {
    $('#txtNovedadesDocumentos_StrLote').dxTextBox({ value: StrLote_NovedadesDocumentos, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_NovedadesDocumentos_StrSerie(StrSerie_NovedadesDocumentos, deshabilitado) {
    $('#txtNovedadesDocumentos_StrSerie').dxTextBox({ value: StrSerie_NovedadesDocumentos, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_NovedadesDocumentos_StrSerie1(StrSerie1_NovedadesDocumentos, deshabilitado) {
    $('#txtNovedadesDocumentos_StrSerie1').dxTextBox({ value: StrSerie1_NovedadesDocumentos, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_NovedadesDocumentos_StrDocumentoRef(StrDocumentoRef_NovedadesDocumentos, deshabilitado) {
    $('#txtNovedadesDocumentos_StrDocumentoRef').dxTextBox({ value: StrDocumentoRef_NovedadesDocumentos, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_NovedadesDocumentos_IntCantidad(IntCantidad_NovedadesDocumentos, deshabilitado) {
    $('#txtNovedadesDocumentos_IntCantidad').dxTextBox({ value: IntCantidad_NovedadesDocumentos, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_NovedadesDocumentos_IntFactor(IntFactor_NovedadesDocumentos, deshabilitado) {
    $('#txtNovedadesDocumentos_IntFactor').dxTextBox({ value: IntFactor_NovedadesDocumentos, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_NovedadesDocumentos_IntCantidadAgrupada(IntCantidadAgrupada_NovedadesDocumentos, deshabilitado) {
    $('#txtNovedadesDocumentos_IntCantidadAgrupada').dxTextBox({ value: IntCantidadAgrupada_NovedadesDocumentos, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_NovedadesDocumentos_IntValorUnitario(IntValorUnitario_NovedadesDocumentos, deshabilitado) {
    $('#txtNovedadesDocumentos_IntValorUnitario').dxTextBox({ value: IntValorUnitario_NovedadesDocumentos, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_NovedadesDocumentos_IntBase(IntBase_NovedadesDocumentos, deshabilitado) {
    $('#txtNovedadesDocumentos_IntBase').dxTextBox({ value: IntBase_NovedadesDocumentos, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_NovedadesDocumentos_IntEdad(IntEdad_NovedadesDocumentos, deshabilitado) {
    $('#txtNovedadesDocumentos_IntEdad').dxTextBox({ value: IntEdad_NovedadesDocumentos, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_NovedadesDocumentos_DatFecha(DatFecha_NovedadesDocumentos, deshabilitado) {
    $('#txtNovedadesDocumentos_DatFecha').dxTextBox({ value: DatFecha_NovedadesDocumentos, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_NovedadesDocumentos_DatFechaI(DatFechaI_NovedadesDocumentos, deshabilitado) {
    $('#txtNovedadesDocumentos_DatFechaI').dxTextBox({ value: DatFechaI_NovedadesDocumentos, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_NovedadesDocumentos_DatFechaf(DatFechaf_NovedadesDocumentos, deshabilitado) {
    $('#txtNovedadesDocumentos_DatFechaf').dxTextBox({ value: DatFechaf_NovedadesDocumentos, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_NovedadesDocumentos_StrVendedor(StrVendedor_NovedadesDocumentos, deshabilitado) {
    $('#txtNovedadesDocumentos_StrVendedor').dxTextBox({ value: StrVendedor_NovedadesDocumentos, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_NovedadesDocumentos_StrDescripcion(StrDescripcion_NovedadesDocumentos, deshabilitado) {
    $('#txtNovedadesDocumentos_StrDescripcion').dxTextBox({ value: StrDescripcion_NovedadesDocumentos, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_NovedadesDocumentos_IntOrigen(IntOrigen_NovedadesDocumentos, deshabilitado) {
    $('#txtNovedadesDocumentos_IntOrigen').dxTextBox({ value: IntOrigen_NovedadesDocumentos, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_NovedadesDocumentos_StrMoneda(StrMoneda_NovedadesDocumentos, deshabilitado) {
    $('#txtNovedadesDocumentos_StrMoneda').dxTextBox({ value: StrMoneda_NovedadesDocumentos, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_NovedadesDocumentos_IntDescuento(IntDescuento_NovedadesDocumentos, deshabilitado) {
    $('#txtNovedadesDocumentos_IntDescuento').dxTextBox({ value: IntDescuento_NovedadesDocumentos, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_NovedadesDocumentos_StrObservaciones(StrObservaciones_NovedadesDocumentos, deshabilitado) {
    $('#txtNovedadesDocumentos_StrObservaciones').dxTextBox({ value: StrObservaciones_NovedadesDocumentos, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_NovedadesDocumentos_StrVendedorExterno(StrVendedorExterno_NovedadesDocumentos, deshabilitado) {
    $('#txtNovedadesDocumentos_StrVendedorExterno').dxTextBox({ value: StrVendedorExterno_NovedadesDocumentos, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_NovedadesDocumentos_IntSubTotal(IntSubTotal_NovedadesDocumentos, deshabilitado) {
    $('#txtNovedadesDocumentos_IntSubTotal').dxTextBox({ value: IntSubTotal_NovedadesDocumentos, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_NovedadesDocumentos_IntIva(IntIva_NovedadesDocumentos, deshabilitado) {
    $('#txtNovedadesDocumentos_IntIva').dxTextBox({ value: IntIva_NovedadesDocumentos, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}



// Mostrar lista de NovedadesDocumentos
function NovedadesDocumentosIrAConsulta() {
    $("#PnlGridNovedadesDocumentos").show();
    $("#PnlGestionNovedadesDocumentos").hide();
}

// Mostrar formulario de gestión de NovedadesDocumentos
function NovedadesDocumentosIrAGestion() {
    $("#PnlGridNovedadesDocumentos").hide();
    $("#PnlGestionNovedadesDocumentos").show();
}
