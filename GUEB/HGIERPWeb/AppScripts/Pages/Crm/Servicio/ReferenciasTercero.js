
//DevExpress.localization.locale(navigator.language);

var ReferenciasTercero = [];
var AgregarRefTercero = false;
var EditarRefTercero = false;
var EliminarRefTercero = false;
var CodigoReferenciasTerceroGlobal;
var codpermiso_ReferenciasTercero = "1";

ReferenciasTercero_Storage = [];
AlmacenReferenciasTercero = new DevExpress.data.ArrayStore({
    key: "IdSeguridad",
    data: ReferenciasTercero_Storage
});

app.controller('ConsultaReferenciasTerceroController', function ConsultaReferenciasTerceroController($scope, $rootScope, $location, SrvReferenciasTercero) {

    var Datos_RefTercero_Tercero,
        Datos_RefTercero_Vigentes = true;

    CargarListaLookup("api/Terceros/Obtener?valida_permiso=false", "ReferenciasTercero_Tercero", "Terceros", "StrIdTercero", "StrNombre", codpermiso_ReferenciasTercero);
    $("#ReferenciasTercero_Tercero").dxLookup({
        tabIndex: codpermiso_ReferenciasTercero + 01,
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        label: 'Tercero',
        onValueChanged: function (e) {
            Datos_RefTercero_Tercero = e.value;
            var index = $("#ReferenciasTercero_Tercero").dxLookup("instance").option().tabIndex;
            Maestro_ReferenciasTercero_Obtener(Datos_RefTercero_Tercero, Datos_RefTercero_Vigentes);
        },
    });

    $('#ReferenciasTercero_Vigentes').dxCheckBox({
        tabIndex: codpermiso_ReferenciasTercero + 02,
        value: Datos_RefTercero_Vigentes,
        text: 'Vigentes',
        onValueChanged: function (e) {
            Datos_RefTercero_Vigentes = e.value;
            Maestro_ReferenciasTercero_Obtener(Datos_RefTercero_Tercero, Datos_RefTercero_Vigentes);

        }
    });

    Maestro_ReferenciasTercero_Obtener(Datos_RefTercero_Tercero, Datos_RefTercero_Vigentes);

    function Maestro_ReferenciasTercero_Obtener(Tercero, vigentes) {

        $("#gridReferenciasTercero").dxDataGrid({ });       

        ReferenciasTercero_Storage = [];
        AlmacenReferenciasTercero = new DevExpress.data.ArrayStore({
            key: "IdSeguridad",
            data: ReferenciasTercero_Storage,
            onPush: function (changes) {
                $("#gridReferenciasTercero").dxDataGrid("instance").refresh();
            },
        });

        SrvReferenciasTercero.ObtenerPorTercero(Tercero, vigentes).then(function (response) {
            $rootScope.consultarReferenciasTercero(response);
        });

    }

    $scope.CodigoReferenciasTercero;
    //Consultar ReferenciasTercero
    $rootScope.consultarReferenciasTercero = function (data) {

        if (Datos_RefTercero_Tercero == undefined || Datos_RefTercero_Tercero == '') {
            AgregarRefTercero = false;
            EditarRefTercero = false;
            EliminarRefTercero = false;
        } else {
            AgregarRefTercero = data.Ingresar ? data.Ingresar : false;
            EditarRefTercero = data.Editar ? data.Editar : false;
            EliminarRefTercero = data.Eliminar ? data.Eliminar : false;
        }

        data = data.Datos ? data.Datos : [];
        ReferenciasTercero = data;

        $rootScope.cargarReferenciasTercero(ReferenciasTercero);
        $("#gridReferenciasTercero").dxDataGrid({
            dataSource: {
                store: AlmacenReferenciasTercero,
                reshapeOnPush: true,
                pushAggregationTimeout: 100,
            },
            "export": {
                enabled: true,
                fileName: "ReferenciasTercero",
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
                            Maestro_ReferenciasTercero_Obtener(Datos_RefTercero_Tercero, Datos_RefTercero_Vigentes);
                        }
                    }
                },
				{
				    location: "after",
				    widget: "dxButton",
				    visible: AgregarRefTercero,
				    options: {
				        icon: "add", elementAttr: { title: "Nuevo" },
				        onClick: function () {
				            ReferenciasTerceroIrAGestion();
				            $rootScope.nuevaReferenciasTercero();
				        }
				    }
				})
            },
            onFocusedRowChanged: function (e) {
                try {
                    CodigoReferenciasTerceroGlobal = e.row.key;
                } catch (e) {
                    $("#gridReferenciasTercero").dxDataGrid("instance").refresh();
                }
            },
            columns: [
			    {
			        caption: "Gestión",
			        width: "auto",
			        showInColumnChooser: false,
			        allowExporting: false,
			        cellTemplate: function (container, options) {

			            EditarRefTercero = (EditarRefTercero == true || EditarRefTercero == "visibility") ? "visibility" : "hidden";
			            EliminaRefTerceror = (EliminarRefTercero == true || EliminarRefTercero == "visibility") ? "visibility" : "hidden";

			            $("<div>")
						    .append(
							    $("<a style='display: inline-block; text-decoration: none;  margin-right:10px; text-decoration: none; visibility:" + EditarRefTercero + " '  title='Editar' class='dx-link dx-link-edit dx-icon-edit' ></a>&nbsp;&nbsp; ").dxButton({
							        elementAttr: { title: "Editar" },
							        onClick: function () {
							            ReferenciasTerceroIrAGestion();
							            $rootScope.editarReferenciasTercero(options.data);
							        }
							    }).removeClass("dx-button dx-button-normal dx-widget")
					    )
					    .append(
							    $("<a style='display: inline-block; text-decoration: none; visibility:" + EliminarRefTercero + "' class='dx-link dx-link-delete dx-icon-trash'></a>&nbsp;&nbsp;").dxButton({
							        elementAttr: { title: "Eliminar" },
							        elementAttr: { title: "Eliminar" },
							        onClick: function () {
							            //Eliminar
							            LoadSwalConfirm('error', 'Proceso', '¿Desea eliminar el registro ' + options.data.IdSeguridad + '?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.EliminarReferenciasTercero, options.data.IdSeguridad);
							        }
							    }).removeClass("dx-button dx-button-normal dx-widget")
					    )
						    .append($(""))
						    .appendTo(container);
			        }
			    },
				{
				    caption: 'Empresa',
				    dataField: 'IntEmpresa'
				},
                {
                    caption: 'Código Licencia',
                    dataField: 'StrCodLic'
                },
                {
                    caption: 'Referencia',
                    dataField: 'StrReferencia',
                },
                {
                    caption: 'Producto',
                    dataField: 'StrProducto'
                },
                {
                    caption: 'Vendedor',
                    dataField: 'StrVendedor'
                },
                {
                    caption: 'Vendedor Externo',
                    dataField: 'StrVendedorExterno'
                },
                {
                    caption: 'Tercero',
                    dataField: 'StrTercero'
                },
                {
                    caption: 'Inicia',
                    dataField: 'DatFechaI'
                },              
                {
                    caption: 'Termina',
                    dataField: 'DatFechaF'
                },
                {
                    caption: 'Documento',
                    dataField: 'IntDocumento'
                },
                {
                    caption: 'Renovación',
                    dataField: 'IntRenovacion'
                },
                {
                    caption: 'Cantidad',
                    dataField: 'IntCantidad'
                },
                {
                    caption: 'Meses',
                    dataField: 'IntMes'
                },
                {
                    caption: 'Dependencia',
                    dataField: 'IntVinculado'
                },
                //{
                //    caption: 'StrEspecificaciones',
                //    dataField: 'StrEspecificaciones'
                //},
                {
                    caption: 'Porcentaje',
                    dataField: 'IntPorcentaje'
                },
                {
                    caption: 'Observaciones',
                    dataField: 'StrComentario'
                },                

                //{
                //    caption: 'IntValorContrato',
                //    dataField: 'IntValorContrato'
                //},
            ]
        });
    }

    //Eliminar ReferenciasTercero
    $rootScope.EliminarReferenciasTercero = function (ReferenciasTercero) {
        SrvReferenciasTercero.Eliminar(ReferenciasTercero).then(function (data) {
            AlmacenReferenciasTercero.push([{
                type: "remove",
                key: ReferenciasTercero
            }]);

            DevExpress.ui.notify("Registro eliminado con éxito", 'success', 3000);
        });
    }

    // Botón actualizar
    $("#BtnActualizarReferenciasTercero").dxButton({
        icon: "refresh", elementAttr: { title: "Actualizar" },
        onClick: function (e) {
            Maestro_ReferenciasTercero_Obtener(Datos_RefTercero_Tercero, Datos_RefTercero_Vigentes);
        }
    });

    //Carga los Datos al array
    $rootScope.cargarReferenciasTercero = function (data) {
        if (data != "") {
            data.forEach(function (d) {
                ReferenciasTercero_Storage = d;
                AlmacenReferenciasTercero.push([{ type: "insert", data: ReferenciasTercero_Storage }]);
            });
        }
    }
});

//Controlador de gestión de la ReferenciasTercero
app.controller('GestionReferenciasTerceroController', function GestionReferenciasTerceroController($scope, $rootScope, $location, SrvComboTabla, SrvListaGenerica, SrvReferenciasTercero) {

    var Datos_ReferenciasTercero_IntEmpresa,
        Datos_ReferenciasTercero_StrReferencia,
        Datos_ReferenciasTercero_StrTercero,
        Datos_ReferenciasTercero_DatFechaI,
        Datos_ReferenciasTercero_StrCodLic,
        Datos_ReferenciasTercero_StrProducto,
        Datos_ReferenciasTercero_DatFechaF,
        Datos_ReferenciasTercero_IntDocumento,
        Datos_ReferenciasTercero_StrComentario,
        Datos_ReferenciasTercero_StrEspecificaciones,
        Datos_ReferenciasTercero_IntCantidad,
        Datos_ReferenciasTercero_IntMes,
        Datos_ReferenciasTercero_IntPorcentaje,
        Datos_ReferenciasTercero_IntRenovacion,
        Datos_ReferenciasTercero_StrVendedor,
        Datos_ReferenciasTercero_IntVinculado,
        Datos_ReferenciasTercero_IntValorContrato,
        Datos_ReferenciasTercero_StrVendedorExterno,

		Proceso = "Nuevo";

    var ValidarGestionReferenciasTercero = "ValidarGestionReferenciasTercero";
    $("#validacion_ReferenciasTercero").dxValidationSummary(
	{
	    validationGroup: ValidarGestionReferenciasTercero
	});

    // Código
    $('#txtReferenciasTercero_IntEmpresa').dxTextBox({
        tabIndex: codpermiso_ReferenciasTercero + '0',
        accessKey: 'ReferenciasTercero_IntEmpresa',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_ReferenciasTercero_IntEmpresa = data.value;

            // Validar campo vacío
            if (Datos_ReferenciasTercero_IntEmpresa == '' || Datos_ReferenciasTercero_IntEmpresa == null) {
                $('#txtReferenciasTercero_IntEmpresa').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionReferenciasTercero,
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
                MaestroExiste_v2(AlmacenReferenciasTercero, 'IntEmpresa', data.component._changedValue, 'ReferenciasTercero');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionReferenciasTercero,
        validationRules: [
        {
            type: 'required',
            message: 'IntEmpresa requerido(a)'
        },
        ]
    });

    $('#txtReferenciasTercero_StrReferencia').dxTextBox({
        tabIndex: codpermiso_ReferenciasTercero + '1',
        accessKey: 'ReferenciasTercero_StrReferencia',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_ReferenciasTercero_StrReferencia = data.value;

            // Validar campo vacío
            if (Datos_ReferenciasTercero_StrReferencia == '' || Datos_ReferenciasTercero_StrReferencia == null) {
                $('#txtReferenciasTercero_StrReferencia').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionReferenciasTercero,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'StrReferencia requerido(a)'
                    },
                    ]
                });
            }
        },
        //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
        onFocusOut: function (data) {
            if (Proceso == 'Nuevo') {
                MaestroExiste_v2(AlmacenReferenciasTercero, 'StrReferencia', data.component._changedValue, 'ReferenciasTercero');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionReferenciasTercero,
        validationRules: [
        {
            type: 'required',
            message: 'StrReferencia requerido(a)'
        },
        ]
    });

    $('#txtReferenciasTercero_StrTercero').dxTextBox({
        tabIndex: codpermiso_ReferenciasTercero + '2',
        accessKey: 'ReferenciasTercero_StrTercero',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_ReferenciasTercero_StrTercero = data.value;

            // Validar campo vacío
            if (Datos_ReferenciasTercero_StrTercero == '' || Datos_ReferenciasTercero_StrTercero == null) {
                $('#txtReferenciasTercero_StrTercero').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionReferenciasTercero,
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
                MaestroExiste_v2(AlmacenReferenciasTercero, 'StrTercero', data.component._changedValue, 'ReferenciasTercero');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionReferenciasTercero,
        validationRules: [
        {
            type: 'required',
            message: 'StrTercero requerido(a)'
        },
        ]
    });

    $('#txtReferenciasTercero_DatFechaI').dxTextBox({
        tabIndex: codpermiso_ReferenciasTercero + '3',
        accessKey: 'ReferenciasTercero_DatFechaI',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_ReferenciasTercero_DatFechaI = data.value;

            // Validar campo vacío
            if (Datos_ReferenciasTercero_DatFechaI == '' || Datos_ReferenciasTercero_DatFechaI == null) {
                $('#txtReferenciasTercero_DatFechaI').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionReferenciasTercero,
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
                MaestroExiste_v2(AlmacenReferenciasTercero, 'DatFechaI', data.component._changedValue, 'ReferenciasTercero');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionReferenciasTercero,
        validationRules: [
        {
            type: 'required',
            message: 'DatFechaI requerido(a)'
        },
        ]
    });

    $('#txtReferenciasTercero_StrCodLic').dxTextBox({
        tabIndex: codpermiso_ReferenciasTercero + '4',
        accessKey: 'ReferenciasTercero_StrCodLic',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_ReferenciasTercero_StrCodLic = data.value;

            // Validar campo vacío
            if (Datos_ReferenciasTercero_StrCodLic == '' || Datos_ReferenciasTercero_StrCodLic == null) {
                $('#txtReferenciasTercero_StrCodLic').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionReferenciasTercero,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'StrCodLic requerido(a)'
                    },
                    ]
                });
            }
        },
        //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
        onFocusOut: function (data) {
            if (Proceso == 'Nuevo') {
                MaestroExiste_v2(AlmacenReferenciasTercero, 'StrCodLic', data.component._changedValue, 'ReferenciasTercero');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionReferenciasTercero,
        validationRules: [
        {
            type: 'required',
            message: 'StrCodLic requerido(a)'
        },
        ]
    });

    $('#txtReferenciasTercero_StrProducto').dxTextBox({
        tabIndex: codpermiso_ReferenciasTercero + '5',
        accessKey: 'ReferenciasTercero_StrProducto',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_ReferenciasTercero_StrProducto = data.value;

            // Validar campo vacío
            if (Datos_ReferenciasTercero_StrProducto == '' || Datos_ReferenciasTercero_StrProducto == null) {
                $('#txtReferenciasTercero_StrProducto').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionReferenciasTercero,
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
                MaestroExiste_v2(AlmacenReferenciasTercero, 'StrProducto', data.component._changedValue, 'ReferenciasTercero');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionReferenciasTercero,
        validationRules: [
        {
            type: 'required',
            message: 'StrProducto requerido(a)'
        },
        ]
    });

    $('#txtReferenciasTercero_DatFechaF').dxTextBox({
        tabIndex: codpermiso_ReferenciasTercero + '6',
        accessKey: 'ReferenciasTercero_DatFechaF',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_ReferenciasTercero_DatFechaF = data.value;

            // Validar campo vacío
            if (Datos_ReferenciasTercero_DatFechaF == '' || Datos_ReferenciasTercero_DatFechaF == null) {
                $('#txtReferenciasTercero_DatFechaF').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionReferenciasTercero,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'DatFechaF requerido(a)'
                    },
                    ]
                });
            }
        },
        //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
        onFocusOut: function (data) {
            if (Proceso == 'Nuevo') {
                MaestroExiste_v2(AlmacenReferenciasTercero, 'DatFechaF', data.component._changedValue, 'ReferenciasTercero');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionReferenciasTercero,
        validationRules: [
        {
            type: 'required',
            message: 'DatFechaF requerido(a)'
        },
        ]
    });

    $('#txtReferenciasTercero_IntDocumento').dxTextBox({
        tabIndex: codpermiso_ReferenciasTercero + '7',
        accessKey: 'ReferenciasTercero_IntDocumento',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_ReferenciasTercero_IntDocumento = data.value;

            // Validar campo vacío
            if (Datos_ReferenciasTercero_IntDocumento == '' || Datos_ReferenciasTercero_IntDocumento == null) {
                $('#txtReferenciasTercero_IntDocumento').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionReferenciasTercero,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'IntDocumento requerido(a)'
                    },
                    ]
                });
            }
        },
        //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
        onFocusOut: function (data) {
            if (Proceso == 'Nuevo') {
                MaestroExiste_v2(AlmacenReferenciasTercero, 'IntDocumento', data.component._changedValue, 'ReferenciasTercero');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionReferenciasTercero,
        validationRules: [
        {
            type: 'required',
            message: 'IntDocumento requerido(a)'
        },
        ]
    });

    $('#txtReferenciasTercero_StrComentario').dxTextBox({
        tabIndex: codpermiso_ReferenciasTercero + '8',
        accessKey: 'ReferenciasTercero_StrComentario',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_ReferenciasTercero_StrComentario = data.value;

            // Validar campo vacío
            if (Datos_ReferenciasTercero_StrComentario == '' || Datos_ReferenciasTercero_StrComentario == null) {
                $('#txtReferenciasTercero_StrComentario').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionReferenciasTercero,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'StrComentario requerido(a)'
                    },
                    ]
                });
            }
        },
        //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
        onFocusOut: function (data) {
            if (Proceso == 'Nuevo') {
                MaestroExiste_v2(AlmacenReferenciasTercero, 'StrComentario', data.component._changedValue, 'ReferenciasTercero');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionReferenciasTercero,
        validationRules: [
        {
            type: 'required',
            message: 'StrComentario requerido(a)'
        },
        ]
    });

    $('#txtReferenciasTercero_StrEspecificaciones').dxTextBox({
        tabIndex: codpermiso_ReferenciasTercero + '9',
        accessKey: 'ReferenciasTercero_StrEspecificaciones',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_ReferenciasTercero_StrEspecificaciones = data.value;

            // Validar campo vacío
            if (Datos_ReferenciasTercero_StrEspecificaciones == '' || Datos_ReferenciasTercero_StrEspecificaciones == null) {
                $('#txtReferenciasTercero_StrEspecificaciones').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionReferenciasTercero,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'StrEspecificaciones requerido(a)'
                    },
                    ]
                });
            }
        },
        //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
        onFocusOut: function (data) {
            if (Proceso == 'Nuevo') {
                MaestroExiste_v2(AlmacenReferenciasTercero, 'StrEspecificaciones', data.component._changedValue, 'ReferenciasTercero');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionReferenciasTercero,
        validationRules: [
        {
            type: 'required',
            message: 'StrEspecificaciones requerido(a)'
        },
        ]
    });

    $('#txtReferenciasTercero_IntCantidad').dxTextBox({
        tabIndex: codpermiso_ReferenciasTercero + '10',
        accessKey: 'ReferenciasTercero_IntCantidad',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_ReferenciasTercero_IntCantidad = data.value;

            // Validar campo vacío
            if (Datos_ReferenciasTercero_IntCantidad == '' || Datos_ReferenciasTercero_IntCantidad == null) {
                $('#txtReferenciasTercero_IntCantidad').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionReferenciasTercero,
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
                MaestroExiste_v2(AlmacenReferenciasTercero, 'IntCantidad', data.component._changedValue, 'ReferenciasTercero');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionReferenciasTercero,
        validationRules: [
        {
            type: 'required',
            message: 'IntCantidad requerido(a)'
        },
        ]
    });

    $('#txtReferenciasTercero_IntMes').dxTextBox({
        tabIndex: codpermiso_ReferenciasTercero + '11',
        accessKey: 'ReferenciasTercero_IntMes',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_ReferenciasTercero_IntMes = data.value;

            // Validar campo vacío
            if (Datos_ReferenciasTercero_IntMes == '' || Datos_ReferenciasTercero_IntMes == null) {
                $('#txtReferenciasTercero_IntMes').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionReferenciasTercero,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'IntMes requerido(a)'
                    },
                    ]
                });
            }
        },
        //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
        onFocusOut: function (data) {
            if (Proceso == 'Nuevo') {
                MaestroExiste_v2(AlmacenReferenciasTercero, 'IntMes', data.component._changedValue, 'ReferenciasTercero');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionReferenciasTercero,
        validationRules: [
        {
            type: 'required',
            message: 'IntMes requerido(a)'
        },
        ]
    });

    $('#txtReferenciasTercero_IntPorcentaje').dxTextBox({
        tabIndex: codpermiso_ReferenciasTercero + '12',
        accessKey: 'ReferenciasTercero_IntPorcentaje',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_ReferenciasTercero_IntPorcentaje = data.value;

            // Validar campo vacío
            if (Datos_ReferenciasTercero_IntPorcentaje == '' || Datos_ReferenciasTercero_IntPorcentaje == null) {
                $('#txtReferenciasTercero_IntPorcentaje').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionReferenciasTercero,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'IntPorcentaje requerido(a)'
                    },
                    ]
                });
            }
        },
        //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
        onFocusOut: function (data) {
            if (Proceso == 'Nuevo') {
                MaestroExiste_v2(AlmacenReferenciasTercero, 'IntPorcentaje', data.component._changedValue, 'ReferenciasTercero');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionReferenciasTercero,
        validationRules: [
        {
            type: 'required',
            message: 'IntPorcentaje requerido(a)'
        },
        ]
    });

    $('#txtReferenciasTercero_IntRenovacion').dxTextBox({
        tabIndex: codpermiso_ReferenciasTercero + '13',
        accessKey: 'ReferenciasTercero_IntRenovacion',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_ReferenciasTercero_IntRenovacion = data.value;

            // Validar campo vacío
            if (Datos_ReferenciasTercero_IntRenovacion == '' || Datos_ReferenciasTercero_IntRenovacion == null) {
                $('#txtReferenciasTercero_IntRenovacion').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionReferenciasTercero,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'IntRenovacion requerido(a)'
                    },
                    ]
                });
            }
        },
        //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
        onFocusOut: function (data) {
            if (Proceso == 'Nuevo') {
                MaestroExiste_v2(AlmacenReferenciasTercero, 'IntRenovacion', data.component._changedValue, 'ReferenciasTercero');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionReferenciasTercero,
        validationRules: [
        {
            type: 'required',
            message: 'IntRenovacion requerido(a)'
        },
        ]
    });

    $('#txtReferenciasTercero_StrVendedor').dxTextBox({
        tabIndex: codpermiso_ReferenciasTercero + '15',
        accessKey: 'ReferenciasTercero_StrVendedor',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_ReferenciasTercero_StrVendedor = data.value;

            // Validar campo vacío
            if (Datos_ReferenciasTercero_StrVendedor == '' || Datos_ReferenciasTercero_StrVendedor == null) {
                $('#txtReferenciasTercero_StrVendedor').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionReferenciasTercero,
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
                MaestroExiste_v2(AlmacenReferenciasTercero, 'StrVendedor', data.component._changedValue, 'ReferenciasTercero');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionReferenciasTercero,
        validationRules: [
        {
            type: 'required',
            message: 'StrVendedor requerido(a)'
        },
        ]
    });

    $('#txtReferenciasTercero_IntVinculado').dxTextBox({
        tabIndex: codpermiso_ReferenciasTercero + '16',
        accessKey: 'ReferenciasTercero_IntVinculado',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_ReferenciasTercero_IntVinculado = data.value;

            // Validar campo vacío
            if (Datos_ReferenciasTercero_IntVinculado == '' || Datos_ReferenciasTercero_IntVinculado == null) {
                $('#txtReferenciasTercero_IntVinculado').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionReferenciasTercero,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'IntVinculado requerido(a)'
                    },
                    ]
                });
            }
        },
        //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
        onFocusOut: function (data) {
            if (Proceso == 'Nuevo') {
                MaestroExiste_v2(AlmacenReferenciasTercero, 'IntVinculado', data.component._changedValue, 'ReferenciasTercero');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionReferenciasTercero,
        validationRules: [
        {
            type: 'required',
            message: 'IntVinculado requerido(a)'
        },
        ]
    });

    $('#txtReferenciasTercero_IntValorContrato').dxTextBox({
        tabIndex: codpermiso_ReferenciasTercero + '17',
        accessKey: 'ReferenciasTercero_IntValorContrato',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_ReferenciasTercero_IntValorContrato = data.value;

            // Validar campo vacío
            if (Datos_ReferenciasTercero_IntValorContrato == '' || Datos_ReferenciasTercero_IntValorContrato == null) {
                $('#txtReferenciasTercero_IntValorContrato').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionReferenciasTercero,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'IntValorContrato requerido(a)'
                    },
                    ]
                });
            }
        },
        //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
        onFocusOut: function (data) {
            if (Proceso == 'Nuevo') {
                MaestroExiste_v2(AlmacenReferenciasTercero, 'IntValorContrato', data.component._changedValue, 'ReferenciasTercero');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionReferenciasTercero,
        validationRules: [
        {
            type: 'required',
            message: 'IntValorContrato requerido(a)'
        },
        ]
    });

    $('#txtReferenciasTercero_StrVendedorExterno').dxTextBox({
        tabIndex: codpermiso_ReferenciasTercero + '18',
        accessKey: 'ReferenciasTercero_StrVendedorExterno',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_ReferenciasTercero_StrVendedorExterno = data.value;

            // Validar campo vacío
            if (Datos_ReferenciasTercero_StrVendedorExterno == '' || Datos_ReferenciasTercero_StrVendedorExterno == null) {
                $('#txtReferenciasTercero_StrVendedorExterno').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionReferenciasTercero,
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
                MaestroExiste_v2(AlmacenReferenciasTercero, 'StrVendedorExterno', data.component._changedValue, 'ReferenciasTercero');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionReferenciasTercero,
        validationRules: [
        {
            type: 'required',
            message: 'StrVendedorExterno requerido(a)'
        },
        ]
    });



    // Botón Guardar
    $("#BtnGuardarReferenciasTercero").dxButton({
        tabIndex: codpermiso_ReferenciasTercero + '18',
        icon: 'save',
        text: "Guardar",
        type: "default",
        validationGroup: ValidarGestionReferenciasTercero,
        onClick: function (e) {
            // Validar campo vacío
            if (Datos_ReferenciasTercero_IntEmpresa == '' || Datos_ReferenciasTercero_IntEmpresa == null) {
                $('#txtReferenciasTercero_IntEmpresa').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionReferenciasTercero,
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
            if (Datos_ReferenciasTercero_StrReferencia == '' || Datos_ReferenciasTercero_StrReferencia == null) {
                $('#txtReferenciasTercero_StrReferencia').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionReferenciasTercero,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'StrReferencia requerido(a)'
                    },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_ReferenciasTercero_StrTercero == '' || Datos_ReferenciasTercero_StrTercero == null) {
                $('#txtReferenciasTercero_StrTercero').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionReferenciasTercero,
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
            if (Datos_ReferenciasTercero_DatFechaI == '' || Datos_ReferenciasTercero_DatFechaI == null) {
                $('#txtReferenciasTercero_DatFechaI').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionReferenciasTercero,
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
            if (Datos_ReferenciasTercero_StrCodLic == '' || Datos_ReferenciasTercero_StrCodLic == null) {
                $('#txtReferenciasTercero_StrCodLic').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionReferenciasTercero,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'StrCodLic requerido(a)'
                    },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_ReferenciasTercero_StrProducto == '' || Datos_ReferenciasTercero_StrProducto == null) {
                $('#txtReferenciasTercero_StrProducto').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionReferenciasTercero,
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
            if (Datos_ReferenciasTercero_DatFechaF == '' || Datos_ReferenciasTercero_DatFechaF == null) {
                $('#txtReferenciasTercero_DatFechaF').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionReferenciasTercero,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'DatFechaF requerido(a)'
                    },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_ReferenciasTercero_IntDocumento == '' || Datos_ReferenciasTercero_IntDocumento == null) {
                $('#txtReferenciasTercero_IntDocumento').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionReferenciasTercero,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'IntDocumento requerido(a)'
                    },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_ReferenciasTercero_StrComentario == '' || Datos_ReferenciasTercero_StrComentario == null) {
                $('#txtReferenciasTercero_StrComentario').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionReferenciasTercero,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'StrComentario requerido(a)'
                    },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_ReferenciasTercero_StrEspecificaciones == '' || Datos_ReferenciasTercero_StrEspecificaciones == null) {
                $('#txtReferenciasTercero_StrEspecificaciones').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionReferenciasTercero,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'StrEspecificaciones requerido(a)'
                    },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_ReferenciasTercero_IntCantidad == '' || Datos_ReferenciasTercero_IntCantidad == null) {
                $('#txtReferenciasTercero_IntCantidad').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionReferenciasTercero,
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
            if (Datos_ReferenciasTercero_IntMes == '' || Datos_ReferenciasTercero_IntMes == null) {
                $('#txtReferenciasTercero_IntMes').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionReferenciasTercero,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'IntMes requerido(a)'
                    },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_ReferenciasTercero_IntPorcentaje == '' || Datos_ReferenciasTercero_IntPorcentaje == null) {
                $('#txtReferenciasTercero_IntPorcentaje').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionReferenciasTercero,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'IntPorcentaje requerido(a)'
                    },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_ReferenciasTercero_IntRenovacion == '' || Datos_ReferenciasTercero_IntRenovacion == null) {
                $('#txtReferenciasTercero_IntRenovacion').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionReferenciasTercero,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'IntRenovacion requerido(a)'
                    },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_ReferenciasTercero_StrVendedor == '' || Datos_ReferenciasTercero_StrVendedor == null) {
                $('#txtReferenciasTercero_StrVendedor').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionReferenciasTercero,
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
            if (Datos_ReferenciasTercero_IntVinculado == '' || Datos_ReferenciasTercero_IntVinculado == null) {
                $('#txtReferenciasTercero_IntVinculado').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionReferenciasTercero,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'IntVinculado requerido(a)'
                    },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_ReferenciasTercero_IntValorContrato == '' || Datos_ReferenciasTercero_IntValorContrato == null) {
                $('#txtReferenciasTercero_IntValorContrato').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionReferenciasTercero,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'IntValorContrato requerido(a)'
                    },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_ReferenciasTercero_StrVendedorExterno == '' || Datos_ReferenciasTercero_StrVendedorExterno == null) {
                $('#txtReferenciasTercero_StrVendedorExterno').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionReferenciasTercero,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'StrVendedorExterno requerido(a)'
                    },
                    ]
                });
            }



            var result = e.validationGroup.validate();
            if (result.isValid) {
                GuardarReferenciasTercero();
            }
        }
    });

    // Guardar ReferenciasTercero
    function GuardarReferenciasTercero() {
        //Nuevo
        if (Proceso == "Nuevo") {

            var ObjReferenciasTercero = ({
                IntEmpresa: Datos_ReferenciasTercero_IntEmpresa,
                StrReferencia: Datos_ReferenciasTercero_StrReferencia,
                StrTercero: Datos_ReferenciasTercero_StrTercero,
                DatFechaI: Datos_ReferenciasTercero_DatFechaI,
                StrCodLic: Datos_ReferenciasTercero_StrCodLic,
                StrProducto: Datos_ReferenciasTercero_StrProducto,
                DatFechaF: Datos_ReferenciasTercero_DatFechaF,
                IntDocumento: Datos_ReferenciasTercero_IntDocumento,
                StrComentario: Datos_ReferenciasTercero_StrComentario,
                StrEspecificaciones: Datos_ReferenciasTercero_StrEspecificaciones,
                IntCantidad: Datos_ReferenciasTercero_IntCantidad,
                IntMes: Datos_ReferenciasTercero_IntMes,
                IntPorcentaje: Datos_ReferenciasTercero_IntPorcentaje,
                IntRenovacion: Datos_ReferenciasTercero_IntRenovacion,
                StrVendedor: Datos_ReferenciasTercero_StrVendedor,
                IntVinculado: Datos_ReferenciasTercero_IntVinculado,
                IntValorContrato: Datos_ReferenciasTercero_IntValorContrato,
                StrVendedorExterno: Datos_ReferenciasTercero_StrVendedorExterno,

            });

            SrvReferenciasTercero.Guardar(ObjReferenciasTercero).then(function (data) {
                data = data.Datos;
                var NuevaReferenciasTercero = [{
                    IntEmpresa: data.IntEmpresa,
                    StrReferencia: data.StrReferencia,
                    StrTercero: data.StrTercero,
                    DatFechaI: data.DatFechaI,
                    StrCodLic: data.StrCodLic,
                    StrProducto: data.StrProducto,
                    DatFechaF: data.DatFechaF,
                    IntDocumento: data.IntDocumento,
                    StrComentario: data.StrComentario,
                    StrEspecificaciones: data.StrEspecificaciones,
                    IntCantidad: data.IntCantidad,
                    IntMes: data.IntMes,
                    IntPorcentaje: data.IntPorcentaje,
                    IntRenovacion: data.IntRenovacion,
                    StrVendedor: data.StrVendedor,
                    IntVinculado: data.IntVinculado,
                    IntValorContrato: data.IntValorContrato,
                    StrVendedorExterno: data.StrVendedorExterno,

                }];

                CodigoReferenciasTerceroGlobal = data.IdSeguridad;
                $rootScope.cargarReferenciasTercero(NuevaReferenciasTercero);
                FocoRegistro(data.IdSeguridad);
                //$("#gridReferenciasTercero").dxDataGrid("instance").refresh();
                //$("#gridReferenciasTercero").dxDataGrid("instance").focus();

                ReferenciasTerceroIrAConsulta();
                LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
            }
			, function (response) {
			    $('#ReferenciasTercero_IdSeguridad').focus();
			}
			);
        }

        //Editar
        if (Proceso == "Editar") {

            var ObjReferenciasTercero = ({
                IntEmpresa: Datos_ReferenciasTercero_IntEmpresa,
                StrReferencia: Datos_ReferenciasTercero_StrReferencia,
                StrTercero: Datos_ReferenciasTercero_StrTercero,
                DatFechaI: Datos_ReferenciasTercero_DatFechaI,
                StrCodLic: Datos_ReferenciasTercero_StrCodLic,
                StrProducto: Datos_ReferenciasTercero_StrProducto,
                DatFechaF: Datos_ReferenciasTercero_DatFechaF,
                IntDocumento: Datos_ReferenciasTercero_IntDocumento,
                StrComentario: Datos_ReferenciasTercero_StrComentario,
                StrEspecificaciones: Datos_ReferenciasTercero_StrEspecificaciones,
                IntCantidad: Datos_ReferenciasTercero_IntCantidad,
                IntMes: Datos_ReferenciasTercero_IntMes,
                IntPorcentaje: Datos_ReferenciasTercero_IntPorcentaje,
                IntRenovacion: Datos_ReferenciasTercero_IntRenovacion,
                StrVendedor: Datos_ReferenciasTercero_StrVendedor,
                IntVinculado: Datos_ReferenciasTercero_IntVinculado,
                IntValorContrato: Datos_ReferenciasTercero_IntValorContrato,
                StrVendedorExterno: Datos_ReferenciasTercero_StrVendedorExterno,

            });

            SrvReferenciasTercero.Editar(ObjReferenciasTercero, CodigoReferenciasTerceroGlobal).then(function (data) {
                data = data.Datos;
                var ReferenciasTerceroActualizada = {
                    IntEmpresa: data.IntEmpresa,
                    StrReferencia: data.StrReferencia,
                    StrTercero: data.StrTercero,
                    DatFechaI: data.DatFechaI,
                    StrCodLic: data.StrCodLic,
                    StrProducto: data.StrProducto,
                    DatFechaF: data.DatFechaF,
                    IntDocumento: data.IntDocumento,
                    StrComentario: data.StrComentario,
                    StrEspecificaciones: data.StrEspecificaciones,
                    IntCantidad: data.IntCantidad,
                    IntMes: data.IntMes,
                    IntPorcentaje: data.IntPorcentaje,
                    IntRenovacion: data.IntRenovacion,
                    StrVendedor: data.StrVendedor,
                    IntVinculado: data.IntVinculado,
                    IntValorContrato: data.IntValorContrato,
                    StrVendedorExterno: data.StrVendedorExterno,

                };

                //Si solo cambio datos de la ReferenciasTercero, entonces solo hacemos update
                AlmacenReferenciasTercero.push([{
                    type: "update",
                    key: CodigoReferenciasTerceroGlobal,
                    data: ReferenciasTerceroActualizada
                }]);

                CodigoReferenciasTerceroGlobal = data.IdSeguridad;
                limpiarReferenciasTercero();
                FocoRegistro(data.IdSeguridad);
                //$("#gridReferenciasTercero").dxDataGrid("instance").refresh();
                //$("#gridReferenciasTercero").dxDataGrid("instance").focus();
                LoadSwalBasic('success', 'Notificación', 'Registro actualizado correctamente.', 'btn btn-success', 'Aceptar');

                ReferenciasTerceroIrAConsulta();
            }, function (response) {
                $('#ReferenciasTercero_IdSeguridad').focus();
            });
        }

    }

    function FocoRegistro(registro) {
        setTimeout(function () {
            $("#gridReferenciasTercero").dxDataGrid({ focusedRowKey: registro });
        }, 500);
    }

    //Nuevo
    $rootScope.nuevaReferenciasTercero = function () {
        // Limpiar formulario
        limpiarReferenciasTercero();

        Proceso = "Nuevo";

        $('input[accesskey="ReferenciasTercero_IdSeguridad"]').attr('id', 'ReferenciasTercero_IdSeguridad');
        $('#ReferenciasTercero_IdSeguridad').focus();

    }

    //Editar
    $rootScope.editarReferenciasTercero = function (data) {
        CodigoReferenciasTerceroGlobal = data.IdSeguridad;
        Set_ReferenciasTercero_IntEmpresa(data.IntEmpresa, true);
        Set_ReferenciasTercero_StrReferencia(data.StrReferencia, true);
        Set_ReferenciasTercero_StrTercero(data.StrTercero, true);
        Set_ReferenciasTercero_DatFechaI(data.DatFechaI, true);
        Set_ReferenciasTercero_StrCodLic(data.StrCodLic, true);
        Set_ReferenciasTercero_StrProducto(data.StrProducto, true);
        Set_ReferenciasTercero_DatFechaF(data.DatFechaF, true);
        Set_ReferenciasTercero_IntDocumento(data.IntDocumento, true);
        Set_ReferenciasTercero_StrComentario(data.StrComentario, true);
        Set_ReferenciasTercero_StrEspecificaciones(data.StrEspecificaciones, true);
        Set_ReferenciasTercero_IntCantidad(data.IntCantidad, true);
        Set_ReferenciasTercero_IntMes(data.IntMes, true);
        Set_ReferenciasTercero_IntPorcentaje(data.IntPorcentaje, true);
        Set_ReferenciasTercero_IntRenovacion(data.IntRenovacion, true);
        Set_ReferenciasTercero_StrVendedor(data.StrVendedor, true);
        Set_ReferenciasTercero_IntVinculado(data.IntVinculado, true);
        Set_ReferenciasTercero_IntValorContrato(data.IntValorContrato, true);
        Set_ReferenciasTercero_StrVendedorExterno(data.StrVendedorExterno, true);


        Proceso = "Editar";

        //MODIFICAR "CONTROLADOR_CAMPO" por el campo siguiente que debe tener el focus al editar
        $('input[accesskey="CONTROLADOR_CAMPO"]').attr('id', 'CONTROLADOR_CAMPO');
        $('#CONTROLADOR_CAMPO').focus();

    }

    // Función para limpiar el formulario de ReferenciasTercero
    limpiarReferenciasTercero = function () {
        Set_ReferenciasTercero_IntEmpresa('', false);
        Set_ReferenciasTercero_StrReferencia('', false);
        Set_ReferenciasTercero_StrTercero('', false);
        Set_ReferenciasTercero_DatFechaI('', false);
        Set_ReferenciasTercero_StrCodLic('', false);
        Set_ReferenciasTercero_StrProducto('', false);
        Set_ReferenciasTercero_DatFechaF('', false);
        Set_ReferenciasTercero_IntDocumento('', false);
        Set_ReferenciasTercero_StrComentario('', false);
        Set_ReferenciasTercero_StrEspecificaciones('', false);
        Set_ReferenciasTercero_IntCantidad('', false);
        Set_ReferenciasTercero_IntMes('', false);
        Set_ReferenciasTercero_IntPorcentaje('', false);
        Set_ReferenciasTercero_IntRenovacion('', false);
        Set_ReferenciasTercero_StrVendedor('', false);
        Set_ReferenciasTercero_IntVinculado('', false);
        Set_ReferenciasTercero_IntValorContrato('', false);
        Set_ReferenciasTercero_StrVendedorExterno('', false);


        Proceso = "Nuevo";
        $('.validation-summary-errors').remove();
    }

    $("#BtnCancelarReferenciasTercero").dxButton({
        tabIndex: codpermiso_ReferenciasTercero + '19',
        icon: "close",
        text: "Cerrar",
        type: "normal",
        onClick: function (e) {
            ReferenciasTerceroIrAConsulta();
        }
    });

    document.addEventListener('keyup', function (evt) {
        //Validamos tecla F2 para actualizar
        if (evt.key == 'F2' && Editar == "visibility") {
            //Validamos si la clave primaria del maestro esta llena
            if (CodigoReferenciasTerceroGlobal != undefined && CodigoReferenciasTerceroGlobal != "") {
                AlmacenReferenciasTercero.byKey(CodigoReferenciasTerceroGlobal).done(function (data) {
                    ReferenciasTerceroIrAGestion();
                    $rootScope.editarReferenciasTercero(data);
                }).fail(function (error) {
                    console.log(error);
                });
            }
        }
    });
});

// Funciones para asignar valores a los campos
function Set_ReferenciasTercero_IntEmpresa(IntEmpresa_ReferenciasTercero, deshabilitado) {
    $('#txtReferenciasTercero_IntEmpresa').dxTextBox({ value: IntEmpresa_ReferenciasTercero, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_ReferenciasTercero_StrReferencia(StrReferencia_ReferenciasTercero, deshabilitado) {
    $('#txtReferenciasTercero_StrReferencia').dxTextBox({ value: StrReferencia_ReferenciasTercero, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_ReferenciasTercero_StrTercero(StrTercero_ReferenciasTercero, deshabilitado) {
    $('#txtReferenciasTercero_StrTercero').dxTextBox({ value: StrTercero_ReferenciasTercero, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_ReferenciasTercero_DatFechaI(DatFechaI_ReferenciasTercero, deshabilitado) {
    $('#txtReferenciasTercero_DatFechaI').dxTextBox({ value: DatFechaI_ReferenciasTercero, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_ReferenciasTercero_StrCodLic(StrCodLic_ReferenciasTercero, deshabilitado) {
    $('#txtReferenciasTercero_StrCodLic').dxTextBox({ value: StrCodLic_ReferenciasTercero, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_ReferenciasTercero_StrProducto(StrProducto_ReferenciasTercero, deshabilitado) {
    $('#txtReferenciasTercero_StrProducto').dxTextBox({ value: StrProducto_ReferenciasTercero, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_ReferenciasTercero_DatFechaF(DatFechaF_ReferenciasTercero, deshabilitado) {
    $('#txtReferenciasTercero_DatFechaF').dxTextBox({ value: DatFechaF_ReferenciasTercero, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_ReferenciasTercero_IntDocumento(IntDocumento_ReferenciasTercero, deshabilitado) {
    $('#txtReferenciasTercero_IntDocumento').dxTextBox({ value: IntDocumento_ReferenciasTercero, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_ReferenciasTercero_StrComentario(StrComentario_ReferenciasTercero, deshabilitado) {
    $('#txtReferenciasTercero_StrComentario').dxTextBox({ value: StrComentario_ReferenciasTercero, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_ReferenciasTercero_StrEspecificaciones(StrEspecificaciones_ReferenciasTercero, deshabilitado) {
    $('#txtReferenciasTercero_StrEspecificaciones').dxTextBox({ value: StrEspecificaciones_ReferenciasTercero, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_ReferenciasTercero_IntCantidad(IntCantidad_ReferenciasTercero, deshabilitado) {
    $('#txtReferenciasTercero_IntCantidad').dxTextBox({ value: IntCantidad_ReferenciasTercero, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_ReferenciasTercero_IntMes(IntMes_ReferenciasTercero, deshabilitado) {
    $('#txtReferenciasTercero_IntMes').dxTextBox({ value: IntMes_ReferenciasTercero, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_ReferenciasTercero_IntPorcentaje(IntPorcentaje_ReferenciasTercero, deshabilitado) {
    $('#txtReferenciasTercero_IntPorcentaje').dxTextBox({ value: IntPorcentaje_ReferenciasTercero, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_ReferenciasTercero_IntRenovacion(IntRenovacion_ReferenciasTercero, deshabilitado) {
    $('#txtReferenciasTercero_IntRenovacion').dxTextBox({ value: IntRenovacion_ReferenciasTercero, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_ReferenciasTercero_StrVendedor(StrVendedor_ReferenciasTercero, deshabilitado) {
    $('#txtReferenciasTercero_StrVendedor').dxTextBox({ value: StrVendedor_ReferenciasTercero, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_ReferenciasTercero_IntVinculado(IntVinculado_ReferenciasTercero, deshabilitado) {
    $('#txtReferenciasTercero_IntVinculado').dxTextBox({ value: IntVinculado_ReferenciasTercero, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_ReferenciasTercero_IntValorContrato(IntValorContrato_ReferenciasTercero, deshabilitado) {
    $('#txtReferenciasTercero_IntValorContrato').dxTextBox({ value: IntValorContrato_ReferenciasTercero, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_ReferenciasTercero_StrVendedorExterno(StrVendedorExterno_ReferenciasTercero, deshabilitado) {
    $('#txtReferenciasTercero_StrVendedorExterno').dxTextBox({ value: StrVendedorExterno_ReferenciasTercero, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}



// Mostrar lista de ReferenciasTercero
function ReferenciasTerceroIrAConsulta() {
    $("#PnlGridReferenciasTercero").show();
    $("#PnlGestionReferenciasTercero").hide();
}

// Mostrar formulario de gestión de ReferenciasTercero
function ReferenciasTerceroIrAGestion() {
    $("#PnlGridReferenciasTercero").hide();
    $("#PnlGestionReferenciasTercero").show();
}
