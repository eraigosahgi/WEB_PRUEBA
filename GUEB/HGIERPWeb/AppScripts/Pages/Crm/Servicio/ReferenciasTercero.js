
//DevExpress.localization.locale(navigator.language);

var ReferenciasTercero = [];
var AgregarRefTercero = false;
var EditarRefTercero = false;
var EliminarRefTercero = false;
var CodigoReferenciasTerceroGlobal;
var codpermiso_ReferenciasTercero = "10211";

ReferenciasTercero_Storage = [];
AlmacenReferenciasTercero = new DevExpress.data.ArrayStore({
    key: "IdSeguridad",
    data: ReferenciasTercero_Storage
});

var Datos_RefTercero_Tercero,
    Datos_RefTercero_Vigentes;

app.controller('ConsultaReferenciasTerceroController', function ConsultaReferenciasTerceroController($scope, $rootScope, $location, SrvReferenciasTercero) {

    Datos_RefTercero_Tercero = "";
    Datos_RefTercero_Vigentes = true;

    CargarListaLookup("api/Terceros/Obtener?valida_permiso=false", "ReferenciasTercero_Tercero", "Terceros", "StrIdTercero", "StrNombre", codpermiso_ReferenciasTercero);
    $("#ReferenciasTercero_Tercero").dxLookup({
        tabIndex: codpermiso_ReferenciasTercero + "01",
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
        tabIndex: codpermiso_ReferenciasTercero + "02",
        value: Datos_RefTercero_Vigentes,
        text: 'Vigentes',
        onValueChanged: function (e) {
            Datos_RefTercero_Vigentes = e.value;
            Maestro_ReferenciasTercero_Obtener(Datos_RefTercero_Tercero, Datos_RefTercero_Vigentes);

        }
    });

    Maestro_ReferenciasTercero_Obtener(Datos_RefTercero_Tercero, Datos_RefTercero_Vigentes);

    function Maestro_ReferenciasTercero_Obtener(Tercero, vigentes) {

        $("#gridReferenciasTercero").dxDataGrid({
            loadPanel: {
                enabled: false,
            },
        });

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

        $('#wait').show();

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
            allowColumnResizing: true,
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
            loadPanel: {
                enabled: false,
            },
            onContentReady: function (e) {
                $('#wait').hide();
            },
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
			            EliminarRefTercero = (EliminarRefTercero == true || EliminarRefTercero == "visibility") ? "visibility" : "hidden";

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
							            LoadSwalConfirm('error', 'Proceso', '¿Desea eliminar el registro?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.EliminarReferenciasTercero, options.data.IdSeguridad);
							        }
							    }).removeClass("dx-button dx-button-normal dx-widget")
					    )
						    .append($(""))
						    .appendTo(container);
			        }
			    },
				//{
				//    caption: 'Empresa',
				//    dataField: 'IntEmpresa',
				//    lookup: {
				//        dataSource: DevExpress.data.AspNet.createStore({
				//            key: 'IntIdEmpresa',
				//            loadUrl: `${sessionStorage.getItem("RutaServicios")}api/Empresas/ConsultarNew`,
				//            onBeforeSend(method, ajaxOptions) {
				//                ajaxOptions.headers = {
				//                    'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
				//                };
				//            },
				//        }),
				//        valueExpr: 'IntIdEmpresa',
				//        displayExpr: 'StrEmpresa',
				//    }
				//},
                {
                    caption: 'Código Licencia',
                    dataField: 'StrCodLic'
                },
                {
                    caption: 'Referencia',
                    dataField: 'StrReferencia',
                    lookup: {
                        dataSource: DevExpress.data.AspNet.createStore({
                            key: 'StrIdReferencia',
                            loadUrl: `${sessionStorage.getItem("RutaServicios")}api/Referencias/ObtenerLista?valida_permiso=false`,
                            onBeforeSend(method, ajaxOptions) {
                                ajaxOptions.headers = {
                                    'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                                };
                            },
                        }),
                        valueExpr: 'StrIdReferencia',
                        displayExpr: 'StrDescripcion',
                    }
                },
                {
                    caption: 'Producto',
                    dataField: 'StrProducto',
                    //lookup: {
                    //    dataSource: DevExpress.data.AspNet.createStore({
                    //        key: 'StrIdProducto',
                    //        loadUrl: `${sessionStorage.getItem("RutaServicios")}api/Productos/Obtener?valida_permiso=false`,
                    //        onBeforeSend(method, ajaxOptions) {
                    //            ajaxOptions.headers = {
                    //                'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                    //            };
                    //        },
                    //    }),
                    //    valueExpr: 'StrIdProducto',
                    //    displayExpr: 'StrDescripcion',
                    //}
                },
                {
                    caption: 'Vendedor',
                    dataField: 'StrVendedor',
                    lookup: {
                        dataSource: DevExpress.data.AspNet.createStore({
                            key: 'StrIdVendedor',
                            loadUrl: `${sessionStorage.getItem("RutaServicios")}api/Vendedores/ObtenerListaActivos`,
                            onBeforeSend(method, ajaxOptions) {
                                ajaxOptions.headers = {
                                    'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                                };
                            },
                        }),
                        valueExpr: 'StrIdVendedor',
                        displayExpr: 'StrNombre',
                    }
                },
                {
                    caption: 'Vendedor Externo',
                    dataField: 'StrVendedorExterno',
                    lookup: {
                        dataSource: DevExpress.data.AspNet.createStore({
                            key: 'StrIdTercero',
                            loadUrl: `${sessionStorage.getItem("RutaServicios")}api/Terceros/Obtener?valida_permiso=false`,
                            loadParams: { select: "['StrIdTercero', 'StrNombre']" },
                            onBeforeSend(method, ajaxOptions) {
                                ajaxOptions.headers = {
                                    'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                                };
                            },
                        }),
                        searchMode: "contains",
                        searchExpr: ['StrIdTercero', 'StrNombre'],
                        valueExpr: 'StrIdTercero',
                        displayExpr: function (item) {
                            if (!item) {
                                return '';
                            }
                            return `${item.StrIdTercero} - ${item.StrNombre}`;
                        },
                    },
                },
                //{
                //    caption: 'Tercero',
                //    dataField: 'StrTercero',
                //    lookup: {
                //        dataSource: DevExpress.data.AspNet.createStore({
                //            key: 'StrIdTercero',
                //            loadUrl: `${sessionStorage.getItem("RutaServicios")}api/Terceros/Obtener?valida_permiso=false`,
                //            loadParams: { select: "['StrIdTercero', 'StrNombre']" },
                //            onBeforeSend(method, ajaxOptions) {
                //                ajaxOptions.headers = {
                //                    'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                //                };
                //            },
                //        }),
                //        searchMode: "contains",
                //        searchExpr: ['StrIdTercero', 'StrNombre'],
                //        valueExpr: 'StrIdTercero',
                //        displayExpr: function (item) {
                //            if (!item) {
                //                return '';
                //            }
                //            return `${item.StrIdTercero} - ${item.StrNombre}`;
                //        },
                //    },
                //},
                {
                    caption: 'Inicia',
                    dataField: 'DatFechaI',
                    format: "yyyy-MM-dd",
                    dataType: "date",
                },              
                {
                    caption: 'Termina',
                    dataField: 'DatFechaF',
                    format: "yyyy-MM-dd",
                    dataType: "date",
                },
                {
                    caption: "Lista Precios",
                    dataField: "IntListaPrecio",
                    dataType: "number",
                },
                {
                    caption: 'Documento',
                    dataField: 'IntDocumento',
                    visible: false
                },
                {
                    caption: 'Renovación',
                    dataField: 'IntRenovacion',
                    dataType: "boolean",
                    value: false,
                },
                {
                    caption: 'Cantidad',
                    dataField: 'IntCantidad',
                    visible: false
                },
                {
                    caption: 'Meses',
                    dataField: 'IntMes',
                    visible: false
                },
                {
                    caption: 'Dependencia',
                    dataField: 'IntVinculado',
                    visible: false
                },
                //{
                //    caption: 'StrEspecificaciones',
                //    dataField: 'StrEspecificaciones'
                //},
                {
                    caption: 'Porcentaje',
                    dataField: 'IntPorcentaje',
                    format: {
                        type: "percent",
                        precision: ptro_gen_porcentaje_decimales
                    },
                    visible: false
                },
                {
                    caption: 'Observaciones',
                    dataField: 'StrComentario',
                    visible: false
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

    const listaPreciosB = [{
        ID : 0,
        Descripcion: 'Ninguno',
    }, {
        ID : 1,
        Descripcion: 'Precio 1',
    }, {
        ID : 2,
        Descripcion: 'Precio 2',
    }, {
        ID : 3,
        Descripcion: 'Precio 3',
    }, {
        ID : 4,
        Descripcion: 'Precio 4',
    }, {
        ID : 5,
        Descripcion: 'Precio 5',
    }, {
        ID : 6,
        Descripcion: 'Precio 6',
    }, {
        ID : 7,
        Descripcion: 'Precio 7',
    }, {
        ID : 8,
        Descripcion: 'Precio 8',
    }];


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
        Datos_ReferenciasTercero_IntMes = 12,
        Datos_ReferenciasTercero_IntPorcentaje,
        Datos_ReferenciasTercero_IntRenovacion,
        Datos_ReferenciasTercero_StrVendedor,
        Datos_ReferenciasTercero_IntVinculado,
        Datos_ReferenciasTercero_IntValorContrato,
        Datos_ReferenciasTercero_StrVendedorExterno,
        Datos_ReferenciasTercero_IntListaPrecio,

		Proceso = "Nuevo";

    var ValidarGestionReferenciasTercero = "ValidarGestionReferenciasTercero";
    $("#validacion_ReferenciasTercero").dxValidationSummary(
	{
	    validationGroup: ValidarGestionReferenciasTercero
	});

    CargarListaLookup("api/Terceros/Obtener?valida_permiso=false", "txtReferenciasTercero_StrTercero", "Terceros", "StrIdTercero", "StrNombre", codpermiso_ReferenciasTercero);
    $('#txtReferenciasTercero_StrTercero').dxLookup({
        tabIndex: codpermiso_ReferenciasTercero + '03',
        label: 'Tercero',
        accessKey: 'ReferenciasTercero_StrTercero',
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_ReferenciasTercero_StrTercero = data.value;

            // Validar campo vacío
            if (Datos_ReferenciasTercero_StrTercero == '' || Datos_ReferenciasTercero_StrTercero == null) {
                $('#txtReferenciasTercero_StrTercero').dxLookup({}).dxValidator({
                    validationGroup: ValidarGestionReferenciasTercero,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Tercero requerido(a)'
                    },
                    ]
                });
            }
        },
        onClosed: function (re) {
            var index = Number($("#txtReferenciasTercero_StrTercero").dxLookup("instance").option().tabIndex);
            envia_foco_al_siguiente_campo(index)
        }
    }).dxValidator({
        validationGroup: ValidarGestionReferenciasTercero,
        validationRules: [
        {
            type: 'required',
            message: 'Tercero requerido(a)'
        },
        ]
    });

    $('#txtReferenciasTercero_StrCodLic').dxTextBox({
        tabIndex: codpermiso_ReferenciasTercero + '05',
        label: 'Código Licencia',
        accessKey: 'ReferenciasTercero_StrCodLic',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_ReferenciasTercero_StrCodLic = data.value;
        },
    });

    $('#txtReferenciasTercero_IntDocumento').dxNumberBox({
        tabIndex: codpermiso_ReferenciasTercero + '06',
        label: 'Documento',
        accessKey: 'ReferenciasTercero_IntDocumento',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_ReferenciasTercero_IntDocumento = data.value;
        },
    });

    CargarListaLookup("api/Referencias/ObtenerLista?valida_permiso=false", "txtReferenciasTercero_StrReferencia", "Referencias", "StrIdReferencia", "StrDescripcion", codpermiso_ReferenciasTercero);
    $('#txtReferenciasTercero_StrReferencia').dxLookup({
        tabIndex: codpermiso_ReferenciasTercero + '07',
        label: 'Referencia',
        accessKey: 'ReferenciasTercero_StrReferencia',
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_ReferenciasTercero_StrReferencia = data.value;

            // Validar campo vacío
            if (Datos_ReferenciasTercero_StrReferencia == '' || Datos_ReferenciasTercero_StrReferencia == null) {
                $('#txtReferenciasTercero_StrReferencia').dxLookup({}).dxValidator({
                    validationGroup: ValidarGestionReferenciasTercero,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Referencia requerido(a)'
                    },
                    ]
                });
            }
        },
        onClosed: function (re) {
            var index = Number($("#txtReferenciasTercero_StrReferencia").dxLookup("instance").option().tabIndex);
            envia_foco_al_siguiente_campo(index)
        }
    }).dxValidator({
        validationGroup: ValidarGestionReferenciasTercero,
        validationRules: [
        {
            type: 'required',
            message: 'Referencia requerido(a)'
        },
        ]
    });

    CargarListaLookup("api/Productos/Obtener?valida_permiso=false", "txtReferenciasTercero_StrProducto", "Productos", "StrIdProducto", "StrDescripcion", codpermiso_ReferenciasTercero);
    $('#txtReferenciasTercero_StrProducto').dxLookup({
        tabIndex: codpermiso_ReferenciasTercero + '08',
        label: 'Producto',
        accessKey: 'ReferenciasTercero_StrProducto',
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_ReferenciasTercero_StrProducto = data.value;

            // Validar campo vacío
            if (Datos_ReferenciasTercero_StrProducto == '' || Datos_ReferenciasTercero_StrProducto == null) {
                $('#txtReferenciasTercero_StrProducto').dxLookup({}).dxValidator({
                    validationGroup: ValidarGestionReferenciasTercero,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Producto requerido(a)'
                    },
                    ]
                });
            }
        },
        onClosed: function (re) {
            var index = Number($("#txtReferenciasTercero_StrProducto").dxLookup("instance").option().tabIndex);
            envia_foco_al_siguiente_campo(index)
        }
    }).dxValidator({
        validationGroup: ValidarGestionReferenciasTercero,
        validationRules: [
        {
            type: 'required',
            message: 'Producto requerido(a)'
        },
        ]
    });

    CargarListaLookup("api/Vendedores/ObtenerListaActivos", "txtReferenciasTercero_StrVendedor", "Vendedores", "StrIdVendedor", "StrNombre", codpermiso_ReferenciasTercero);
    $('#txtReferenciasTercero_StrVendedor').dxLookup({
        tabIndex: codpermiso_ReferenciasTercero + '09',
        label: 'Vendedor',
        accessKey: 'ReferenciasTercero_StrVendedor',
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_ReferenciasTercero_StrVendedor = data.value;

            // Validar campo vacío
            if (Datos_ReferenciasTercero_StrVendedor == '' || Datos_ReferenciasTercero_StrVendedor == null) {
                $('#txtReferenciasTercero_StrVendedor').dxLookup({}).dxValidator({
                    validationGroup: ValidarGestionReferenciasTercero,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Vendedor requerido(a)'
                    },
                    ]
                });
            }
        },
        onClosed: function (re) {
            var index = Number($("#txtReferenciasTercero_StrVendedor").dxLookup("instance").option().tabIndex);
            envia_foco_al_siguiente_campo(index)
        }
    }).dxValidator({
        validationGroup: ValidarGestionReferenciasTercero,
        validationRules: [
        {
            type: 'required',
            message: 'Vendedor requerido(a)'
        },
        ]
    });

    CargarListaLookup("api/Terceros/Obtener?valida_permiso=false", "txtReferenciasTercero_StrVendedorExterno", "Terceros", "StrIdTercero", "StrNombre", codpermiso_ReferenciasTercero);
    $('#txtReferenciasTercero_StrVendedorExterno').dxLookup({
        tabIndex: codpermiso_ReferenciasTercero + '10',
        label: 'Vendedor Externo',
        accessKey: 'ReferenciasTercero_StrVendedorExterno',
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_ReferenciasTercero_StrVendedorExterno = data.value;

            // Validar campo vacío
            if (Datos_ReferenciasTercero_StrVendedorExterno == '' || Datos_ReferenciasTercero_StrVendedorExterno == null) {
                $('#txtReferenciasTercero_StrVendedorExterno').dxLookup({}).dxValidator({
                    validationGroup: ValidarGestionReferenciasTercero,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Vendedor Externo requerido(a)'
                    },
                    ]
                });
            }
        },
        onClosed: function (re) {
            var index = Number($("#txtReferenciasTercero_StrVendedorExterno").dxLookup("instance").option().tabIndex);
            envia_foco_al_siguiente_campo(index)
        }
    }).dxValidator({
        validationGroup: ValidarGestionReferenciasTercero,
        validationRules: [
        {
            type: 'required',
            message: 'Vendedor Externo requerido(a)'
        },
        ]
    });

    $('#txtReferenciasTercero_IntListaPrecio').dxLookup({
        dropDownOptions: {
            showTitle: false,
            hideOnOutsideClick: true,
        },
        items: listaPreciosB,
        placeholder: '[Vacío]',
        valueExpr: 'ID',
        displayExpr: 'Descripcion',
        tabIndex: codpermiso_ReferenciasTercero + '14',
        label: "Lista de Precios",
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_ReferenciasTercero_IntListaPrecio = data.value;

            // Validar campo vacío
            if (Datos_ReferenciasTercero_IntListaPrecio == '' || Datos_ReferenciasTercero_IntListaPrecio == null) {
                $('#txtReferenciasTercero_IntListaPrecio').dxLookup({}).dxValidator({
                    validationGroup: ValidarGestionReferenciasTercero,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Lista precios requerido(a)'
                    },
                    ]
                });
            }
        },
        onClosed: function (re) {
            var index = Number($("#txtReferenciasTercero_IntListaPrecio").dxLookup("instance").option().tabIndex);
            envia_foco_al_siguiente_campo(index)
        }
    }).dxValidator({
        validationGroup: ValidarGestionReferenciasTercero,
        validationRules: [
        {
            type: 'required',
            message: 'Lista precios requerido(a)'
        },
        ]
    });

    $('#txtReferenciasTercero_IntCantidad').dxNumberBox({
        tabIndex: codpermiso_ReferenciasTercero + '11',
        label: 'Cantidad',
        accessKey: 'ReferenciasTercero_IntCantidad',
        min: 0,
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_ReferenciasTercero_IntCantidad = data.value;
        },
    });

    $('#txtReferenciasTercero_IntPorcentaje').dxNumberBox({
        tabIndex: codpermiso_ReferenciasTercero + '12',
        label: 'Porcentaje',
        accessKey: 'ReferenciasTercero_IntPorcentaje',
        min: 0,
        format: {
            type: "percent",
            precision: ptro_gen_porcentaje_decimales,
        },
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_ReferenciasTercero_IntPorcentaje = data.value;
        },
    });

    $('#txtReferenciasTercero_IntMes').dxNumberBox({
        tabIndex: codpermiso_ReferenciasTercero + '13',
        label: 'Meses',
        min: 0,
        accessKey: 'ReferenciasTercero_IntMes',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_ReferenciasTercero_IntMes = data.value;
        },
    });

    $('#txtReferenciasTercero_IntRenovacion').dxCheckBox({
        tabIndex: codpermiso_ReferenciasTercero + '04',
        accessKey: 'ReferenciasTercero_IntRenovacion',
        text: "Renovación",
        value: false,
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_ReferenciasTercero_IntRenovacion = data.value;
        },
    });

    $('#txtReferenciasTercero_DatFechaI').dxDateBox({
        tabIndex: codpermiso_ReferenciasTercero + '15',
        label: 'Inicia',
        accessKey: 'ReferenciasTercero_DatFechaI',
        dataType: "date",
        displayFormat: "yyyy-MM-dd",
        useMaskBehavior: true,
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_ReferenciasTercero_DatFechaI = data.value;

            // Validar campo vacío
            if (Datos_ReferenciasTercero_DatFechaI == '' || Datos_ReferenciasTercero_DatFechaI == null) {
                $('#txtReferenciasTercero_DatFechaI').dxDateBox({}).dxValidator({
                    validationGroup: ValidarGestionReferenciasTercero,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Fecha Inicial requerido(a)'
                    },
                    ]
                });
            }
        },
        onKeyDown: function (e) {
            if (e.event.key === "Enter") {
                const dateBox = e.component;
                const inputElement = e.event.target;
                const caretPosition = inputElement.selectionStart;
                var index = Number($("#txtReferenciasTercero_DatFechaI").dxDateBox("instance").option().tabIndex);

                if (caretPosition == 10 || caretPosition == 8) {
                    envia_foco_al_siguiente_campo(index)
                    e.event.preventDefault();
                }
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionReferenciasTercero,
        validationRules: [
        {
            type: 'required',
            message: 'Fecha Inicial requerido(a)'
        },
        ]
    });

    $('#txtReferenciasTercero_DatFechaF').dxDateBox({
        tabIndex: codpermiso_ReferenciasTercero + '16',
        label: 'Termina',
        accessKey: 'ReferenciasTercero_DatFechaF',
        dataType: "date",
        displayFormat: "yyyy-MM-dd",
        useMaskBehavior: true,
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_ReferenciasTercero_DatFechaF = data.value;

            // Validar campo vacío
            if (Datos_ReferenciasTercero_DatFechaF == '' || Datos_ReferenciasTercero_DatFechaF == null) {
                $('#txtReferenciasTercero_DatFechaF').dxDateBox({}).dxValidator({
                    validationGroup: ValidarGestionReferenciasTercero,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Fecha Final requerido(a)'
                    },
                    ]
                });
            }
        },
        onKeyDown: function (e) {
            if (e.event.key === "Enter") {
                const dateBox = e.component;
                const inputElement = e.event.target;
                const caretPosition = inputElement.selectionStart;
                var index = Number($("#txtReferenciasTercero_DatFechaF").dxDateBox("instance").option().tabIndex);

                if (caretPosition == 10 || caretPosition == 8) {
                    envia_foco_al_siguiente_campo(index)
                    e.event.preventDefault();
                }
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionReferenciasTercero,
        validationRules: [
        {
            type: 'required',
            message: 'Fecha Final requerido(a)'
        },
        ]
    });


    $('#txtReferenciasTercero_StrComentario').dxTextArea({
        tabIndex: codpermiso_ReferenciasTercero + '17',
        label: 'Observaciones',
        accessKey: 'ReferenciasTercero_StrComentario',
        height: 70,
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_ReferenciasTercero_StrComentario = data.value;

            if (Datos_ReferenciasTercero_StrComentario != null) {
                if (Datos_ReferenciasTercero_StrComentario.length > 50) {
                    $('#txtReferenciasTercero_StrComentario').dxTextArea({}).dxValidator({
                        validationGroup: ValidarGestionReferenciasTercero,
                        //VERIFICAR LAS VALIDACIONES DEL CAMPO
                        validationRules: [
                        {
                            type: "stringLength",
                            max: 50,
                            message: "La observación no puede ser mayor a 50 caracteres"
                        },
                        ]
                    });
                }
            }
        },
    }).dxValidator({
        validationGroup: ValidarGestionReferenciasTercero,
        validationRules: [
        {
            type: "stringLength",
            max: 50,
            message: "La observación no puede ser mayor a 50 caracteres"
        }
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
            if (Datos_ReferenciasTercero_StrTercero == '' || Datos_ReferenciasTercero_StrTercero == null) {
                $('#txtReferenciasTercero_StrTercero').dxLookup({}).dxValidator({
                    validationGroup: ValidarGestionReferenciasTercero,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Tercero requerido(a)'
                    },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_ReferenciasTercero_StrReferencia == '' || Datos_ReferenciasTercero_StrReferencia == null) {
                $('#txtReferenciasTercero_StrReferencia').dxLookup({}).dxValidator({
                    validationGroup: ValidarGestionReferenciasTercero,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Referencia requerido(a)'
                    },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_ReferenciasTercero_StrProducto == '' || Datos_ReferenciasTercero_StrProducto == null) {
                $('#txtReferenciasTercero_StrProducto').dxLookup({}).dxValidator({
                    validationGroup: ValidarGestionReferenciasTercero,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Producto requerido(a)'
                    },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_ReferenciasTercero_StrVendedor == '' || Datos_ReferenciasTercero_StrVendedor == null) {
                $('#txtReferenciasTercero_StrVendedor').dxLookup({}).dxValidator({
                    validationGroup: ValidarGestionReferenciasTercero,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Vendedor requerido(a)'
                    },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_ReferenciasTercero_StrVendedorExterno == '' || Datos_ReferenciasTercero_StrVendedorExterno == null) {
                $('#txtReferenciasTercero_StrVendedorExterno').dxLookup({}).dxValidator({
                    validationGroup: ValidarGestionReferenciasTercero,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Vendedor Externo requerido(a)'
                    },
                    ]
                });
            }


            // Validar campo vacío
            if (Datos_ReferenciasTercero_IntListaPrecio == '' || Datos_ReferenciasTercero_IntListaPrecio == null) {
                $('#txtReferenciasTercero_IntListaPrecio').dxLookup({ }).dxValidator({
                    validationGroup: ValidarGestionReferenciasTercero,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Lista Precios requerido(a)'
                    },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_ReferenciasTercero_DatFechaI == '' || Datos_ReferenciasTercero_DatFechaI == null) {
                $('#txtReferenciasTercero_DatFechaI').dxDateBox({}).dxValidator({
                    validationGroup: ValidarGestionReferenciasTercero,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Fecha Inicial requerido(a)'
                    },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_ReferenciasTercero_DatFechaF == '' || Datos_ReferenciasTercero_DatFechaF == null) {
                $('#txtReferenciasTercero_DatFechaF').dxDateBox({}).dxValidator({
                    validationGroup: ValidarGestionReferenciasTercero,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Fecha Final requerido(a)'
                    },
                    ]
                });
            }
            
            // Validar longitud de campo
            if (Datos_ReferenciasTercero_StrComentario != null) {
                if (Datos_ReferenciasTercero_StrComentario.length > 50) {
                    $('#txtReferenciasTercero_StrComentario').dxTextArea({}).dxValidator({
                        validationGroup: ValidarGestionReferenciasTercero,
                        //VERIFICAR LAS VALIDACIONES DEL CAMPO
                        validationRules: [
                        {
                            type: "stringLength",
                            max: 50,
                            message: "La observación no puede ser mayor a 50 caracteres"
                        },
                        ]
                    });
                }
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
                IntListaPrecio: Datos_ReferenciasTercero_IntListaPrecio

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
                    IntListaPrecio: data.IntListaPrecio,
                    IdSeguridad: data.IdSeguridad
                }];

                CodigoReferenciasTerceroGlobal = data.IdSeguridad;
                $rootScope.cargarReferenciasTercero(NuevaReferenciasTercero);
                FocoRegistro(data.IdSeguridad);
                //$("#gridReferenciasTercero").dxDataGrid("instance").refresh();
                //$("#gridReferenciasTercero").dxDataGrid("instance").focus();

                ReferenciasTerceroIrAConsulta();
                //LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
                DevExpress.ui.notify("Registro almacenado con éxito", 'success', 3000);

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
                IntListaPrecio: Datos_ReferenciasTercero_IntListaPrecio,
                IdSeguridad: CodigoReferenciasTerceroGlobal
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
                    IntListaPrecio: data.IntListaPrecio,
                };

                CodigoReferenciasTerceroGlobal = data.IdSeguridad;

                //Si solo cambio datos de la ReferenciasTercero, entonces solo hacemos update
                AlmacenReferenciasTercero.push([{
                    type: "update",
                    key: CodigoReferenciasTerceroGlobal,
                    data: ReferenciasTerceroActualizada
                }]);

                limpiarReferenciasTercero();
                FocoRegistro(data.IdSeguridad);
                //$("#gridReferenciasTercero").dxDataGrid("instance").refresh();
                //$("#gridReferenciasTercero").dxDataGrid("instance").focus();
                //LoadSwalBasic('success', 'Notificación', 'Registro actualizado correctamente.', 'btn btn-success', 'Aceptar');
                DevExpress.ui.notify("Registro actualizado con éxito", 'success', 3000);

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

        var index = Number($("#txtReferenciasTercero_StrTercero").dxLookup("instance").option().tabIndex - 1);
        envia_foco_al_siguiente_campo(index)

    }

    //Editar
    $rootScope.editarReferenciasTercero = function (data) {
        CodigoReferenciasTerceroGlobal = data.IdSeguridad;
        Set_ReferenciasTercero_IntEmpresa(data.IntEmpresa, true);
        Set_ReferenciasTercero_StrReferencia(data.StrReferencia, false);
        Set_ReferenciasTercero_StrTercero(data.StrTercero, true);
        Set_ReferenciasTercero_DatFechaI(data.DatFechaI, false);
        Set_ReferenciasTercero_StrCodLic(data.StrCodLic, false);
        Set_ReferenciasTercero_StrProducto(data.StrProducto, false);
        Set_ReferenciasTercero_DatFechaF(data.DatFechaF, false);
        Set_ReferenciasTercero_IntDocumento(data.IntDocumento, false);
        Set_ReferenciasTercero_StrComentario(data.StrComentario, false);
        Set_ReferenciasTercero_StrEspecificaciones(data.StrEspecificaciones, true);
        Set_ReferenciasTercero_IntCantidad(data.IntCantidad, false);
        Set_ReferenciasTercero_IntMes(data.IntMes, false);
        Set_ReferenciasTercero_IntPorcentaje(data.IntPorcentaje, false);
        Set_ReferenciasTercero_IntRenovacion(data.IntRenovacion, false);
        Set_ReferenciasTercero_StrVendedor(data.StrVendedor, false);
        Set_ReferenciasTercero_IntVinculado(data.IntVinculado, true);
        Set_ReferenciasTercero_IntValorContrato(data.IntValorContrato, true);
        Set_ReferenciasTercero_StrVendedorExterno(data.StrVendedorExterno, false);
        Set_ReferenciasTercero_IntListaPrecio(data.IntListaPrecio, false);


        Proceso = "Editar";

        $('input[accesskey="ReferenciasTercero_StrCodLic"]').attr('id', 'ReferenciasTercero_StrCodLic');
        $('#ReferenciasTercero_StrCodLic').focus();

    }

    // Función para limpiar el formulario de ReferenciasTercero
    limpiarReferenciasTercero = function () {
        Set_ReferenciasTercero_IntEmpresa('', false);
        Set_ReferenciasTercero_StrReferencia('', false);
        Set_ReferenciasTercero_StrTercero(Datos_RefTercero_Tercero, false);
        Set_ReferenciasTercero_DatFechaI(new Date(), false);
        Set_ReferenciasTercero_StrCodLic('', false);
        Set_ReferenciasTercero_StrProducto('', false);
        Set_ReferenciasTercero_DatFechaF('', false);
        Set_ReferenciasTercero_IntDocumento('', false);
        Set_ReferenciasTercero_StrComentario('', false);
        Set_ReferenciasTercero_StrEspecificaciones('', false);
        Set_ReferenciasTercero_IntCantidad('', false);
        Set_ReferenciasTercero_IntMes(12, false);
        Set_ReferenciasTercero_IntPorcentaje('', false);
        Set_ReferenciasTercero_IntRenovacion('', false);
        Set_ReferenciasTercero_StrVendedor('', false);
        Set_ReferenciasTercero_IntVinculado('', false);
        Set_ReferenciasTercero_IntValorContrato('', false);
        Set_ReferenciasTercero_StrVendedorExterno('', false);
        Set_ReferenciasTercero_IntListaPrecio('', false);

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
    $('#txtReferenciasTercero_StrReferencia').dxLookup({ value: StrReferencia_ReferenciasTercero, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_ReferenciasTercero_StrTercero(StrTercero_ReferenciasTercero, deshabilitado) {
    $('#txtReferenciasTercero_StrTercero').dxLookup({ value: StrTercero_ReferenciasTercero, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_ReferenciasTercero_DatFechaI(DatFechaI_ReferenciasTercero, deshabilitado) {
    $('#txtReferenciasTercero_DatFechaI').dxDateBox({ value: DatFechaI_ReferenciasTercero, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_ReferenciasTercero_StrCodLic(StrCodLic_ReferenciasTercero, deshabilitado) {
    $('#txtReferenciasTercero_StrCodLic').dxTextBox({ value: StrCodLic_ReferenciasTercero, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_ReferenciasTercero_StrProducto(StrProducto_ReferenciasTercero, deshabilitado) {
    $('#txtReferenciasTercero_StrProducto').dxLookup({ value: StrProducto_ReferenciasTercero, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_ReferenciasTercero_DatFechaF(DatFechaF_ReferenciasTercero, deshabilitado) {
    $('#txtReferenciasTercero_DatFechaF').dxDateBox({ value: DatFechaF_ReferenciasTercero, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_ReferenciasTercero_IntDocumento(IntDocumento_ReferenciasTercero, deshabilitado) {
    $('#txtReferenciasTercero_IntDocumento').dxNumberBox({ value: IntDocumento_ReferenciasTercero, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_ReferenciasTercero_StrComentario(StrComentario_ReferenciasTercero, deshabilitado) {
    $('#txtReferenciasTercero_StrComentario').dxTextArea({ value: StrComentario_ReferenciasTercero, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_ReferenciasTercero_StrEspecificaciones(StrEspecificaciones_ReferenciasTercero, deshabilitado) {
    $('#txtReferenciasTercero_StrEspecificaciones').dxTextBox({ value: StrEspecificaciones_ReferenciasTercero, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_ReferenciasTercero_IntCantidad(IntCantidad_ReferenciasTercero, deshabilitado) {
    $('#txtReferenciasTercero_IntCantidad').dxNumberBox({ value: IntCantidad_ReferenciasTercero, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_ReferenciasTercero_IntMes(IntMes_ReferenciasTercero, deshabilitado) {
    $('#txtReferenciasTercero_IntMes').dxNumberBox({ value: IntMes_ReferenciasTercero, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_ReferenciasTercero_IntPorcentaje(IntPorcentaje_ReferenciasTercero, deshabilitado) {
    $('#txtReferenciasTercero_IntPorcentaje').dxNumberBox({ value: IntPorcentaje_ReferenciasTercero, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_ReferenciasTercero_IntRenovacion(IntRenovacion_ReferenciasTercero, deshabilitado) {
    $('#txtReferenciasTercero_IntRenovacion').dxCheckBox({ value: IntRenovacion_ReferenciasTercero, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_ReferenciasTercero_StrVendedor(StrVendedor_ReferenciasTercero, deshabilitado) {
    $('#txtReferenciasTercero_StrVendedor').dxLookup({ value: StrVendedor_ReferenciasTercero, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_ReferenciasTercero_IntVinculado(IntVinculado_ReferenciasTercero, deshabilitado) {
    $('#txtReferenciasTercero_IntVinculado').dxTextBox({ value: IntVinculado_ReferenciasTercero, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_ReferenciasTercero_IntValorContrato(IntValorContrato_ReferenciasTercero, deshabilitado) {
    $('#txtReferenciasTercero_IntValorContrato').dxTextBox({ value: IntValorContrato_ReferenciasTercero, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_ReferenciasTercero_StrVendedorExterno(StrVendedorExterno_ReferenciasTercero, deshabilitado) {
    $('#txtReferenciasTercero_StrVendedorExterno').dxLookup({ value: StrVendedorExterno_ReferenciasTercero, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_ReferenciasTercero_IntListaPrecio(IntListaPrecio_ReferenciasTercero, deshabilitado) {
    $('#txtReferenciasTercero_IntListaPrecio').dxLookup({ value: IntListaPrecio_ReferenciasTercero, disabled: deshabilitado }).dxValidator({ validationRules: []});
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