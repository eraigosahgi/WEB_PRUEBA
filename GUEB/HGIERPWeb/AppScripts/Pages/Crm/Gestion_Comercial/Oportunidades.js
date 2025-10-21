
//DevExpress.localization.locale(navigator.language);

var Oportunidades = [];
var Agregar = false;
var Editar = false;
var Eliminar = false;
var CodigoOportunidadesGlobal;
var codpermiso_Oportunidades = 2710221;

Oportunidades_Storage = [];
AlmacenOportunidades = new DevExpress.data.ArrayStore({
    key: "IdOportunidad",
    data: Oportunidades_Storage
});

var bloquear_usuario = false;

app.controller('ConsultaOportunidadesController', function ConsultaOportunidadesController($scope, $rootScope, $location, SrvOportunidades, SrvUsuarios) {

    var Permisos_Oportunidades;

    SrvOportunidades.ObtenerPermisos().then(function (permisos) {

        Permisos_Oportunidades = permisos[0];
        if (Permisos_Oportunidades.Activado) {
            Maestro_Oportunidades_Obtener();
        } else {
            LoadSwalBasic('error', 'Notificación', " Acceso Denegado", 'btn btn-danger', 'Aceptar');
        }
    });

    function Maestro_Oportunidades_Obtener() {

        $("#gridOportunidades").dxDataGrid({});
        Oportunidades_Storage = [];
        AlmacenOportunidades = new DevExpress.data.ArrayStore({
            key: "IdOportunidad",
            data: Oportunidades_Storage,
            onPush: function (changes) {
                $("#gridOportunidades").dxDataGrid("instance").refresh();
            },
        });

        SrvUsuarios.ObtenerPorCodigoPermiso("", false).then(function (params) {
            if (params.Datos.OtrosUsuarios) {
                bloquear_usuario = false;
                $rootScope.consultarOportunidades(true);
            } else {
                bloquear_usuario = true;
                $rootScope.consultarOportunidades(false);
            }

        });

    }

    $scope.CodigoOportunidades;
    //Consultar Oportunidades
    $rootScope.consultarOportunidades = function (otros_usuarios) {
        $("#gridOportunidades").dxDataGrid({
            //dataSource: {
            //    store: AlmacenOportunidades,
            //    reshapeOnPush: true,
            //    pushAggregationTimeout: 100,
            //},
            dataSource: DevExpress.data.AspNet.createStore({
                key: 'IdSeguridad',
                loadUrl: sessionStorage.getItem("RutaServicios") + '/api/Oportunidades/ConsultarGrid?otros_usuarios=' + otros_usuarios,
                onBeforeSend: function (method, ajaxOptions) {
                    ajaxOptions.headers = {
                        'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                    };
                }
            }),
            "export": {
                enabled: true,
                fileName: "Oportunidades",
                id: "BtnExportar",
                allowExportSelectedData: false, texts: { exportAll: "Exportar a Excel" }
            },
            rowAlternationEnabled: true,
            showRowLines: true,
            showColumnLines: true,
            showBorders: true,
            allowColumnResizing: true,
            focusedRowEnabled: true,
            remoteOperations: true,
            key: ["IdOportunidad"],
            filterRow: {
                visible: true,
                applyFilter: "auto"
            },
            sorting: {
                mode: 'multiple',
            },
            grouping: {
                autoExpandAll: false
            },
            groupPanel: {
                allowColumnDragging: true,
                visible: true
            },
            columnWidth: 100,
            headerFilter: {
                visible: true
            },
            paging: {
                pageSize: 20
            },
            pager: {
                showPageSizeSelector: true,
                allowedPageSizes: [20, 50, 100],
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
                            $("#gridOportunidades").dxDataGrid("instance").refresh();
                        }
                    }
                },
                    {
                        location: "after",
                        widget: "dxButton",
                        visible: Permisos_Oportunidades.Ingresar,
                        options: {
                            icon: "add", elementAttr: { title: "Nuevo" },
                            onClick: function () {
                                OportunidadesIrAGestion();
                                $rootScope.nuevaOportunidades();
                            }
                        }
                    })
            },
            onFocusedRowChanged: function (e) {
                try {
                    CodigoOportunidadesGlobal = e.row.key;
                } catch (e) {
                    $("#gridOportunidades").dxDataGrid("instance").refresh();
                }
            },
            columns: [
                {
                    caption: "Gestión",
                    width: 52,
                    showInColumnChooser: false,
                    allowExporting: false,
                    cellTemplate: function (container, options) {

                        Editar = Permisos_Oportunidades.Editar;
                        Eliminar = Permisos_Oportunidades.Eliminar;

                        Editar = (Editar == true || Editar == "inline-block") ? "inline-block" : "none";
                        Eliminar = (Eliminar == true || Eliminar == "inline-block") ? "inline-block" : "none";

                        $("<div style='display: flex; justify-content: space-around; flex-wrap: nowrap;'>")
                            .append(
                                $("<a style='scale: 1.2; text-decoration: none; margin-right:10px; display:" + Editar + " ' title='Editar' class='dx-link dx-link-edit dx-icon-edit' ></a>&nbsp;&nbsp; ").dxButton({
                                    elementAttr: { title: "Editar" },
                                    onClick: function () {
                                        OportunidadesIrAGestion();
                                        $rootScope.editarOportunidades(options.data);
                                    }
                                }).removeClass("dx-button dx-button-normal dx-widget")
                            )
                            .append(
                                $("<a style='scale: 1.2; text-decoration: none; display:" + Eliminar + "' class='dx-link dx-link-delete dx-icon-trash dx-eliminar-gestion'></a>&nbsp;&nbsp;").dxButton({
                                    elementAttr: { title: "Eliminar" },
                                    elementAttr: { title: "Eliminar" },
                                    onClick: function () {
                                        //Eliminar
                                        LoadSwalConfirm('error', 'Proceso', '¿Desea eliminar el registro ' + options.data.IdOportunidad + '?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.EliminarOportunidades, options.data.IdOportunidad);
                                    }
                                }).removeClass("dx-button dx-button-normal dx-widget")
                            )
                            .append($(""))
                            .appendTo(container);
                    }
                },
                {
                    caption: 'Código',
                    dataField: 'IdOportunidad'
                },
                {
                    caption: 'Nombre',
                    dataField: 'Nombre',
                    width: 150
                },
                {
                    caption: 'Dirección',
                    dataField: 'Direccion',
                    width: 150
                },
                {
                    caption: 'Teléfono',
                    dataField: 'Telefono'
                },
                {
                    caption: 'Celular',
                    dataField: 'StrCelular'
                },
                {
                    caption: 'Email',
                    dataField: 'Email',
                    width: 150
                },
                {
                    caption: 'Contacto',
                    dataField: 'Contacto'
                },
                {
                    caption: 'Cargo',
                    dataField: 'Cargo',
                    lookup: {
                        dataSource: DevExpress.data.AspNet.createStore({
                            key: 'StrIdCargo',
                            loadUrl: `${sessionStorage.getItem("RutaServicios")}api/Cargos/ConsultarNew?valida_permiso=false`,
                            onBeforeSend(method, ajaxOptions) {
                                ajaxOptions.headers = {
                                    'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                                };
                            },
                        }),
                        valueExpr: 'StrIdCargo',
                        displayExpr: 'StrNombre',
                    }
                },
                //{
                //    caption: 'Emailcontacto',
                //    dataField: 'Emailcontacto'
                //},
                //{
                //    caption: 'StrTercero',
                //    dataField: 'StrTercero'
                //},
                {
                    caption: 'Usuario',
                    dataField: 'Usuario'
                },
                {
                    caption: 'Interes',
                    dataField: 'Interes'
                },
                {
                    caption: 'Fecha',
                    dataField: 'Fecha',
                    dataType: 'date',
                    format: "yyyy-MM-dd",
                },
                {
                    caption: 'Fecha Control',
                    dataField: 'CierreEst',
                    dataType: 'date',
                    format: "yyyy-MM-dd",
                },
                {
                    caption: 'Pr Actual',
                    dataField: 'PrActual',
                    lookup: {
                        dataSource: DevExpress.data.AspNet.createStore({
                            key: 'IdCompetidor',
                            loadUrl: `${sessionStorage.getItem("RutaServicios")}api/Competidores/ConsultarNew?valida_permiso=false`,
                            onBeforeSend(method, ajaxOptions) {
                                ajaxOptions.headers = {
                                    'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                                };
                            },
                        }),
                        valueExpr: 'IdCompetidor',
                        displayExpr: 'StrDescripcion',
                    }
                },
                {
                    caption: 'Satisfacción',
                    dataField: 'Satisfaccion'
                },
                {
                    caption: 'Fuente',
                    dataField: 'Fuente',
                    lookup: {
                        dataSource: DevExpress.data.AspNet.createStore({
                            key: 'IdFuente',
                            loadUrl: `${sessionStorage.getItem("RutaServicios")}api/Fuentes/ConsultarNew?valida_permiso=false`,
                            onBeforeSend(method, ajaxOptions) {
                                ajaxOptions.headers = {
                                    'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                                };
                            },
                        }),
                        valueExpr: 'IdFuente',
                        displayExpr: 'Descripcion',
                    }
                },
                {
                    caption: 'Parametro 1',
                    dataField: 'Parametro1',
                    lookup: {
                        dataSource: DevExpress.data.AspNet.createStore({
                            key: 'StrIdParametro',
                            loadUrl: `${sessionStorage.getItem("RutaServicios")}api/TerParametro1/ObtenerLista?valida_permiso=false`,
                            onBeforeSend(method, ajaxOptions) {
                                ajaxOptions.headers = {
                                    'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                                };
                            },
                        }),
                        valueExpr: 'StrIdParametro',
                        displayExpr: 'StrDescripcion',
                    }
                },
                {
                    caption: 'Parametro 2',
                    dataField: 'Parametro2',
                    lookup: {
                        dataSource: DevExpress.data.AspNet.createStore({
                            key: 'StrIdParametro',
                            loadUrl: `${sessionStorage.getItem("RutaServicios")}api/Parametro2Terceros/ConsultarNew?valida_permiso=false`,
                            onBeforeSend(method, ajaxOptions) {
                                ajaxOptions.headers = {
                                    'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                                };
                            },
                        }),
                        valueExpr: 'StrIdParametro',
                        displayExpr: 'StrDescripcion',
                    }
                },
                {
                    caption: 'Vendedor',
                    dataField: 'Vendedor',
                    lookup: {
                        dataSource: DevExpress.data.AspNet.createStore({
                            key: 'StrIdVendedor',
                            loadUrl: `${sessionStorage.getItem("RutaServicios")}api/Vendedores/ObtenerLista`,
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
                    caption: 'Presupuesto',
                    dataField: 'Presupuesto',
                    format: {
                        type: "fixedPoint",
                        precision: ptro_gen_valor_decimales
                    },
                },
                {
                    caption: 'Pr Competidor',
                    dataField: 'PrCompetidor',
                    lookup: {
                        dataSource: DevExpress.data.AspNet.createStore({
                            key: 'IdCompetidor',
                            loadUrl: `${sessionStorage.getItem("RutaServicios")}api/Competidores/ConsultarNew?valida_permiso=false`,
                            onBeforeSend(method, ajaxOptions) {
                                ajaxOptions.headers = {
                                    'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                                };
                            },
                        }),
                        valueExpr: 'IdCompetidor',
                        displayExpr: 'StrDescripcion',
                    }
                },
                {
                    caption: 'Estado',
                    dataField: 'Estado',
                    lookup: {
                        dataSource: DevExpress.data.AspNet.createStore({
                            key: 'IntIdEstado',
                            loadUrl: `${sessionStorage.getItem("RutaServicios")}api/Estados/ObtenerLista?valida_permiso=false`,
                            onBeforeSend(method, ajaxOptions) {
                                ajaxOptions.headers = {
                                    'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                                };
                            },
                        }),
                        valueExpr: 'IntIdEstado',
                        displayExpr: 'StrDescripcion',
                    }
                },
                {
                    caption: 'Fecha Cierre',
                    dataField: 'FechaCierre',
                    dataType: 'date',
                    format: "yyyy-MM-dd",
                },
                {
                    caption: 'Resultado',
                    dataField: 'Resultado',
                    lookup: {
                        dataSource: DevExpress.data.AspNet.createStore({
                            key: 'IdResultado',
                            loadUrl: `${sessionStorage.getItem("RutaServicios")}api/Resultados/ConsultarNew?valida_permiso=false`,
                            onBeforeSend(method, ajaxOptions) {
                                ajaxOptions.headers = {
                                    'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                                };
                            },
                        }),
                        valueExpr: 'IdResultado',
                        displayExpr: 'StrDescripcion',
                    }
                },
                {
                    caption: 'Causa',
                    dataField: 'Causa',
                    lookup: {
                        dataSource: DevExpress.data.AspNet.createStore({
                            key: 'StrIdCausa',
                            loadUrl: `${sessionStorage.getItem("RutaServicios")}api/Causas/ConsultarNew`,
                            onBeforeSend(method, ajaxOptions) {
                                ajaxOptions.headers = {
                                    'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                                };
                            },
                        }),
                        valueExpr: 'StrIdCausa',
                        displayExpr: 'StrDescripcion',
                    }
                },
                {
                    caption: 'Observaciones',
                    dataField: 'Observaciones',
                    //visible: false
                },
                {
                    caption: 'Empresa',
                    dataField: 'Empresa',
                    //visible: false
                },
                {
                    caption: 'Contacto 2',
                    dataField: 'Contacto2',
                    //visible: false
                },
                {
                    caption: 'Tel Contacto 2',
                    dataField: 'TelContacto2',
                    //visible: false
                },
                {
                    caption: 'Crm Parametro1',
                    dataField: 'StrCrmParametro1',
                    lookup: {
                        dataSource: DevExpress.data.AspNet.createStore({
                            key: 'StrIdParametro',
                            loadUrl: `${sessionStorage.getItem("RutaServicios")}api/CrmParametro1/ConsultarNew?valida_permiso=false`,
                            onBeforeSend(method, ajaxOptions) {
                                ajaxOptions.headers = {
                                    'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                                };
                            },
                        }),
                        valueExpr: 'StrIdParametro',
                        displayExpr: 'StrDescripcion',
                    }

                },
                {
                    caption: 'Crm Parametro2',
                    dataField: 'StrCrmParametro2',
                    lookup: {
                        dataSource: DevExpress.data.AspNet.createStore({
                            key: 'StrIdParametro',
                            loadUrl: `${sessionStorage.getItem("RutaServicios")}api/CrmParametro2/ConsultarNew?valida_permiso=false`,
                            onBeforeSend(method, ajaxOptions) {
                                ajaxOptions.headers = {
                                    'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                                };
                            },
                        }),
                        valueExpr: 'StrIdParametro',
                        displayExpr: 'StrDescripcion',
                    }
                },

            ]
        });
    }

    //Eliminar Oportunidades
    $rootScope.EliminarOportunidades = function (Oportunidades) {
        SrvOportunidades.Eliminar(Oportunidades).then(function (data) {
            AlmacenOportunidades.push([{
                type: "remove",
                key: Oportunidades
            }]);

            DevExpress.ui.notify("Registro eliminado con éxito", 'success', 3000);
        });
    }

    // Botón actualizar
    $("#BtnActualizarOportunidades").dxButton({
        icon: "refresh", elementAttr: { title: "Actualizar" },
        onClick: function (e) {
            $("#gridOportunidades").dxDataGrid("instance").refresh();
        }
    });

    //Carga los Datos al array
    $rootScope.cargarOportunidades = function (data) {
        try {
            if (data != "" && data.lenght != 0) {
                data.forEach(function (d) {
                    Oportunidades_Storage = d;
                    AlmacenOportunidades.push([{ type: "insert", data: Oportunidades_Storage }]);
                });
            }
        } catch (e) {

        }
        //$("#gridOportunidades").dxDataGrid("instance").refresh();
    }
});

//Controlador de gestión de la Oportunidades
app.controller('GestionOportunidadesController', function GestionOportunidadesController($scope, $rootScope, $location, SrvComboTabla, SrvListaGenerica, SrvOportunidades, SrvCitas, SrvUsuarios) {

    var Valores_Defecto = JSON.parse(sessionStorage.getItem("Valores_Defecto"));
    var Usuario_Actual = JSON.parse(sessionStorage.getItem("DatosUsuario"))[0].StrIdUsuario;

    var Datos_Oportunidades_IdOportunidad,
        Datos_Oportunidades_Nombre,
        Datos_Oportunidades_Direccion,
        Datos_Oportunidades_Telefono,
        Datos_Oportunidades_StrCelular,
        Datos_Oportunidades_Email,
        Datos_Oportunidades_Contacto,
        Datos_Oportunidades_Cargo,
        Datos_Oportunidades_Emailcontacto,
        Datos_Oportunidades_StrTercero = '0',
        Datos_Oportunidades_Usuario,
        Datos_Oportunidades_Interes,
        Datos_Oportunidades_Fecha,
        Datos_Oportunidades_CierreEst,
        Datos_Oportunidades_PrActual,
        Datos_Oportunidades_Satisfaccion,
        Datos_Oportunidades_Fuente,
        Datos_Oportunidades_Vendedor,
        Datos_Oportunidades_Parametro1,
        Datos_Oportunidades_Parametro2,
        Datos_Oportunidades_PrCompetidor,
        Datos_Oportunidades_Presupuesto,
        Datos_Oportunidades_Estado,
        Datos_Oportunidades_FechaCierre,
        Datos_Oportunidades_Resultado,
        Datos_Oportunidades_Causa,
        Datos_Oportunidades_Observaciones,
        Datos_Oportunidades_Contacto2,
        Datos_Oportunidades_TelContacto2,
        Datos_Oportunidades_StrCrmParametro1,
        Datos_Oportunidades_StrCrmParametro2,

        Proceso = "Nuevo";

    var Datos_Oportunidades_Citas_Usuario = "",
        Datos_Oportunidades_Citas_Actividad = "",
        Datos_Oportunidades_Citas_Estado = "",
        Datos_Oportunidades_Citas_FechaI,
        Datos_Oportunidades_Citas_FechaF,
        Datos_Oportunidades_Citas_Recordar = false,
        Datos_Oportunidades_Citas_Agendar = false,
        Datos_Oportunidades_Citas_Observaciones = "";

    var ValidarGestionOportunidades = "ValidarGestionOportunidades";

    $("#validacion_Oportunidades").dxValidationSummary(
        {
            validationGroup: ValidarGestionOportunidades
        });

    var ValidarCitasOportunidades = "ValidarCitasOportunidades";

    $("#validacion_Citas_Oportunidades").dxValidationSummary(
        {
            validationGroup: ValidarCitasOportunidades
        });

    var ValidarCitasOportunidadesAct = "ValidarCitasOportunidadesAct";

    $("#validacion_Citas_Oportunidades_Act").dxValidationSummary(
        {
            validationGroup: ValidarCitasOportunidadesAct
        });

    // Código
    $('#txtOportunidades_IdOportunidad').dxTextBox({
        label: "Código",
        tabIndex: codpermiso_Oportunidades + 01,
        accessKey: 'Oportunidades_IdOportunidad',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Oportunidades_IdOportunidad = data.value;

            // Validar campo vacío
            if (Datos_Oportunidades_IdOportunidad == '' || Datos_Oportunidades_IdOportunidad == null) {
                $('#txtOportunidades_IdOportunidad').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionOportunidades,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                        {
                            type: 'required',
                            message: 'IdOportunidad requerido(a)'
                        },
                    ]
                });
            }
        },
        //onFocusOut: function (data) {
        //	if (Proceso == 'Nuevo') {
        //		MaestroExiste_v2(AlmacenOportunidades, 'IdOportunidad', data.component._changedValue, 'Oportunidades');
        //	}
        //}
    }).dxValidator({
        validationGroup: ValidarGestionOportunidades,
        validationRules: [
            {
                type: 'required',
                message: 'Código requerido(a)'
            },
        ]
    });

    $('#txtOportunidades_Nombre').dxTextBox({
        label: "Nombre",
        tabIndex: codpermiso_Oportunidades + 02,
        accessKey: 'Oportunidades_Nombre',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Oportunidades_Nombre = data.value;

            // Validar campo vacío
            if (Datos_Oportunidades_Nombre == '' || Datos_Oportunidades_Nombre == null) {
                $('#txtOportunidades_Nombre').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionOportunidades,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                        {
                            type: 'required',
                            message: 'Nombre requerido(a)'
                        },
                    ]
                });
            }
        },
    }).dxValidator({
        validationGroup: ValidarGestionOportunidades,
        validationRules: [
            {
                type: 'required',
                message: 'Nombre requerido(a)'
            },
        ]
    });

    $('#txtOportunidades_Direccion').dxTextBox({
        label: "Dirección",
        tabIndex: codpermiso_Oportunidades + 07,
        accessKey: 'Oportunidades_Direccion',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Oportunidades_Direccion = data.value;
        },
    });

    $('#txtOportunidades_Contacto').dxTextBox({
        label: "Contacto",
        tabIndex: codpermiso_Oportunidades + 11,
        accessKey: 'Oportunidades_Contacto',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Oportunidades_Contacto = data.value;
        },
    });

    $('#txtOportunidades_Contacto2').dxTextBox({
        label: "Contacto 2",
        tabIndex: codpermiso_Oportunidades + 13,
        accessKey: 'Oportunidades_Contacto2',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Oportunidades_Contacto2 = data.value;
        },
    });

    CargarListaLookup("api/Competidores/ConsultarNew?valida_permiso=false", "txtOportunidades_PrActual", "Proveedores", "IdCompetidor", "StrDescripcion", codpermiso_Oportunidades);
    $('#txtOportunidades_PrActual').dxLookup({
        label: "Prov. Act",
        tabIndex: codpermiso_Oportunidades + 20,
        accessKey: 'Oportunidades_PrActual',
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Oportunidades_PrActual = data.value;

            // Validar campo vacío
            if (Datos_Oportunidades_PrActual == '' || Datos_Oportunidades_PrActual == null) {
                $('#txtOportunidades_PrActual').dxLookup({}).dxValidator({
                    validationGroup: ValidarGestionOportunidades,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                        {
                            type: 'required',
                            message: 'Prov. Actual requerido(a)'
                        },
                    ]
                });
            }
        },
    }).dxValidator({
        validationGroup: ValidarGestionOportunidades,
        validationRules: [
            {
                type: 'required',
                message: 'Prov. Actual requerido(a)'
            },
        ]
    });

    CargarListaLookup("api/Competidores/ConsultarNew?valida_permiso=false", "txtOportunidades_PrCompetidor", "Proveedores", "IdCompetidor", "StrDescripcion", codpermiso_Oportunidades);
    $('#txtOportunidades_PrCompetidor').dxLookup({
        label: "Prov. Comp",
        tabIndex: codpermiso_Oportunidades + 21,
        accessKey: 'Oportunidades_PrCompetidor',
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Oportunidades_PrCompetidor = data.value;

            // Validar campo vacío
            if (Datos_Oportunidades_PrCompetidor == '' || Datos_Oportunidades_PrCompetidor == null) {
                $('#txtOportunidades_PrCompetidor').dxLookup({}).dxValidator({
                    validationGroup: ValidarGestionOportunidades,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                        {
                            type: 'required',
                            message: 'Prov. Competidor requerido(a)'
                        },
                    ]
                });
            }
        },
    }).dxValidator({
        validationGroup: ValidarGestionOportunidades,
        validationRules: [
            {
                type: 'required',
                message: 'Prov. Competidor requerido(a)'
            },
        ]
    });


    CargarListaLookup("api/Usuarios/ConsultarActivos?valida_permiso=false", "txtOportunidades_Usuario", "Usuarios", "StrIdUsuario", "StrNombre", codpermiso_Oportunidades);
    $('#txtOportunidades_Usuario').dxLookup({
        label: "Usuario",
        tabIndex: codpermiso_Oportunidades + 16,
        accessKey: 'Oportunidades_Usuario',
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Oportunidades_Usuario = data.value;

            // Validar campo vacío
            if (Datos_Oportunidades_Usuario == '' || Datos_Oportunidades_Usuario == null) {
                $('#txtOportunidades_Usuario').dxLookup({}).dxValidator({
                    validationGroup: ValidarGestionOportunidades,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                        {
                            type: 'required',
                            message: 'Usuario requerido(a)'
                        },
                    ]
                });
            }
        },
    }).dxValidator({
        validationGroup: ValidarGestionOportunidades,
        validationRules: [
            {
                type: 'required',
                message: 'Usuario requerido(a)'
            },
        ]
    });


    CargarListaLookup("api/Estados/ObtenerLista?valida_permiso=false", "txtOportunidades_Estado", "Estados", "IntIdEstado", "StrDescripcion", codpermiso_Oportunidades);
    $('#txtOportunidades_Estado').dxLookup({
        label: "Estado",
        tabIndex: codpermiso_Oportunidades + 10,
        accessKey: 'Oportunidades_Estado',
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Oportunidades_Estado = data.value;

            // Validar campo vacío
            if (Datos_Oportunidades_Estado == '' || Datos_Oportunidades_Estado == null) {
                $('#txtOportunidades_Estado').dxLookup({}).dxValidator({
                    validationGroup: ValidarGestionOportunidades,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                        {
                            type: 'required',
                            message: 'Estado requerido(a)'
                        },
                    ]
                });
            }
        },
    }).dxValidator({
        validationGroup: ValidarGestionOportunidades,
        validationRules: [
            {
                type: 'required',
                message: 'Estado requerido(a)'
            },
        ]
    });

    $('#txtOportunidades_Fecha').dxDateBox({
        label: "Fecha Inicio",
        tabIndex: codpermiso_Oportunidades + 04,
        type: "date",
        displayFormat: "yyyy-MM-dd",
        accessKey: 'Oportunidades_Fecha',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Oportunidades_Fecha = data.value;
        },
    });

    $('#txtOportunidades_CierreEst').dxDateBox({
        label: "Fecha Control",
        tabIndex: codpermiso_Oportunidades + 05,
        type: "date",
        displayFormat: "yyyy-MM-dd",
        accessKey: 'Oportunidades_CierreEst',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Oportunidades_CierreEst = data.value;
        },
    });

    $('#txtOportunidades_FechaCierre').dxDateBox({
        label: "Fecha Cierre",
        tabIndex: codpermiso_Oportunidades + 06,
        type: "date",
        displayFormat: "yyyy-MM-dd",
        accessKey: 'Oportunidades_FechaCierre',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Oportunidades_FechaCierre = data.value;
        },
    });

    $('#txtOportunidades_Telefono').dxTextBox({
        label: "Teléfono",
        tabIndex: codpermiso_Oportunidades + 08,
        accessKey: 'Oportunidades_Telefono',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Oportunidades_Telefono = data.value;
        },
    });

    $('#txtOportunidades_StrCelular').dxTextBox({
        label: "Celular",
        tabIndex: codpermiso_Oportunidades + 09,
        accessKey: 'Oportunidades_StrCelular',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Oportunidades_StrCelular = data.value;
        },
    });

    CargarListaLookup("api/Cargos/ConsultarNew?valida_permiso=false", "txtOportunidades_Cargo", "Cargos", "StrIdCargo", "StrNombre", codpermiso_Oportunidades);
    $('#txtOportunidades_Cargo').dxLookup({
        label: "Cargo",
        tabIndex: codpermiso_Oportunidades + 12,
        accessKey: 'Oportunidades_Cargo',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Oportunidades_Cargo = data.value;

            // Validar campo vacío
            if (Datos_Oportunidades_Cargo == '' || Datos_Oportunidades_Cargo == null) {
                $('#txtOportunidades_Cargo').dxLookup({}).dxValidator({
                    validationGroup: ValidarGestionOportunidades,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                        {
                            type: 'required',
                            message: 'Cargo requerido(a)'
                        },
                    ]
                });
            }
        },
    }).dxValidator({
        validationGroup: ValidarGestionOportunidades,
        validationRules: [
            {
                type: 'required',
                message: 'Cargo requerido(a)'
            },
        ]
    });

    $('#txtOportunidades_TelContacto2').dxTextBox({
        label: "Datos 2",
        tabIndex: codpermiso_Oportunidades + 14,
        accessKey: 'Oportunidades_TelContacto2',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Oportunidades_TelContacto2 = data.value;
        },
    });

    //$('#txtOportunidades_Satisfaccion').dxNumberBox({ 
    //    tabIndex: codpermiso_Oportunidades + 17,
    //    accessKey: 'Oportunidades_Satisfaccion',
    //    min: 0,
    //    max: 5,
    //    showSpinButtons: true,
    //    onValueChanged: function (data) {
    //        // Obtener valor campo
    //        Datos_Oportunidades_Satisfaccion = data.value;
    //    },
    //});

    $('#txtOportunidades_Satisfaccion').dxSlider({
        min: 0,
        max: 5,
        value: 0,
        tooltip: {
            enabled: true,
            format(value) {
                return `${value}`;
            },
            showMode: 'always',
            position: 'bottom',
        },
        onValueChanged: function (e) {
            // Obtener valor campo
            Datos_Oportunidades_Satisfaccion = e.value;

            //Cambiar color barra de progreso
            if (Datos_Oportunidades_Satisfaccion == 0) {
                $("#txtOportunidades_Satisfaccion .dx-slider-range.dx-slider-range-visible").css({ "background": "red", "border-color": "red" });
                $("#txtOportunidades_Satisfaccion .dx-slider-range.dx-slider-range-visible .dx-widget.dx-slider-handle").css("background-color", "red");
            } else if (Datos_Oportunidades_Satisfaccion == 1) {
                $("#txtOportunidades_Satisfaccion .dx-slider-range.dx-slider-range-visible").css({ "background": "red", "border-color": "red" });
                $("#txtOportunidades_Satisfaccion .dx-slider-range.dx-slider-range-visible .dx-widget.dx-slider-handle").css("background-color", "red");
            } else if (Datos_Oportunidades_Satisfaccion == 2) {
                $("#txtOportunidades_Satisfaccion .dx-slider-range.dx-slider-range-visible").css({ "background": "orange", "border-color": "orange" });
                $("#txtOportunidades_Satisfaccion .dx-slider-range.dx-slider-range-visible .dx-widget.dx-slider-handle").css("background-color", "orange");
            } else if (Datos_Oportunidades_Satisfaccion == 3) {
                $("#txtOportunidades_Satisfaccion .dx-slider-range.dx-slider-range-visible").css({ "background": "yellow", "border-color": "yellow" });
                $("#txtOportunidades_Satisfaccion .dx-slider-range.dx-slider-range-visible .dx-widget.dx-slider-handle").css("background-color", "yellow");
            } else if (Datos_Oportunidades_Satisfaccion == 4) {
                $("#txtOportunidades_Satisfaccion .dx-slider-range.dx-slider-range-visible").css({ "background": "#60db65", "border-color": "#60db65" });
                $("#txtOportunidades_Satisfaccion .dx-slider-range.dx-slider-range-visible .dx-widget.dx-slider-handle").css("background-color", "#60db65");
            } else {
                $("#txtOportunidades_Satisfaccion .dx-slider-range.dx-slider-range-visible").css({ "background": "green", "border-color": "green" });
                $("#txtOportunidades_Satisfaccion .dx-slider-range.dx-slider-range-visible .dx-widget.dx-slider-handle").css("background-color", "green");
            }

        },
    });

    $('#txtOportunidades_Interes').dxTextBox({
        label: "Interés",
        tabIndex: codpermiso_Oportunidades + 18,
        accessKey: 'Oportunidades_Interes',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Oportunidades_Interes = data.value;
        },
    });

    $('#txtOportunidades_Presupuesto').dxNumberBox({
        label: "Presupuesto",
        tabIndex: codpermiso_Oportunidades + 19,
        accessKey: 'Oportunidades_Presupuesto',
        format: {
            type: "fixedPoint",
            precision: ptro_gen_valor_decimales
        },
        inputAttr: {
            style: "width: 100%; text-align:right;",
        },
        min: 0,
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Oportunidades_Presupuesto = data.value;
        },
    });

    CargarListaLookup("api/CrmParametro1/ConsultarNew?valida_permiso=false", "txtOportunidades_StrCrmParametro1", "Parametro 1 CRM", "StrIdParametro", "StrDescripcion", codpermiso_Oportunidades);
    $('#txtOportunidades_StrCrmParametro1').dxLookup({
        label: (Valores_Defecto.StrCrmParametro1 == "" || Valores_Defecto.StrCrmParametro1 == null) ? "Parámetro 1 CRM" : Valores_Defecto.StrCrmParametro1,
        tabIndex: codpermiso_Oportunidades + 22,
        accessKey: 'Oportunidades_StrCrmParametro1',
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Oportunidades_StrCrmParametro1 = data.value;

            // Validar campo vacío
            if (Datos_Oportunidades_StrCrmParametro1 == '' || Datos_Oportunidades_StrCrmParametro1 == null) {
                $('#txtOportunidades_StrCrmParametro1').dxLookup({}).dxValidator({
                    validationGroup: ValidarGestionOportunidades,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                        {
                            type: 'required',
                            message: 'StrCrmParametro1 requerido(a)'
                        },
                    ]
                });
            }
        },
    }).dxValidator({
        validationGroup: ValidarGestionOportunidades,
        validationRules: [
            {
                type: 'required',
                message: 'StrCrmParametro1 requerido(a)'
            },
        ]
    });

    CargarListaLookup("api/CrmParametro2/ConsultarNew?valida_permiso=false", "txtOportunidades_StrCrmParametro2", "Parametro 2 CRM", "StrIdParametro", "StrDescripcion", codpermiso_Oportunidades);
    $('#txtOportunidades_StrCrmParametro2').dxLookup({
        label: (Valores_Defecto.StrCrmParametro2 == "" || Valores_Defecto.StrCrmParametro2 == null) ? "Parámetro 2 CRM" : Valores_Defecto.StrCrmParametro2,
        tabIndex: codpermiso_Oportunidades + 23,
        accessKey: 'Oportunidades_StrCrmParametro2',
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Oportunidades_StrCrmParametro2 = data.value;

            // Validar campo vacío
            if (Datos_Oportunidades_StrCrmParametro2 == '' || Datos_Oportunidades_StrCrmParametro2 == null) {
                $('#txtOportunidades_StrCrmParametro2').dxLookup({}).dxValidator({
                    validationGroup: ValidarGestionOportunidades,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                        {
                            type: 'required',
                            message: 'StrCrmParametro2 requerido(a)'
                        },
                    ]
                });
            }
        },
    }).dxValidator({
        validationGroup: ValidarGestionOportunidades,
        validationRules: [
            {
                type: 'required',
                message: 'StrCrmParametro2 requerido(a)'
            },
        ]
    });

    $('#txtOportunidades_Email').dxTextBox({
        label: "Email",
        tabIndex: codpermiso_Oportunidades + 03,
        accessKey: 'Oportunidades_Email',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Oportunidades_Email = data.value;

            // Validar campo vacío
            if (Datos_Oportunidades_Email == '' || Datos_Oportunidades_Email == null) {
                $('#txtOportunidades_Email').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionOportunidades,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                        {
                            type: 'required',
                            message: 'Email requerido(a)'
                        },
                    ]
                });
            }
        },
    }).dxValidator({
        validationGroup: ValidarGestionOportunidades,
        validationRules: [
            {
                type: 'required',
                message: 'Email requerido(a)'
            },
            {
                type: "email",
                message: "Dirección de correo inválida"
            },
            {
                type: "stringLength",
                max: 50,
                min: 0,
                message: "El correo no puede ser mayor a 50 caracteres"
            }
        ]
    });

    CargarListaLookup("api/Vendedores/ObtenerListaActivos?valida_permiso=false", "txtOportunidades_Vendedor", "Vendedores", "StrIdVendedor", "StrNombre", codpermiso_Oportunidades);
    $('#txtOportunidades_Vendedor').dxLookup({
        label: "Vendedor",
        tabIndex: codpermiso_Oportunidades + 15,
        accessKey: 'Oportunidades_Vendedor',
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Oportunidades_Vendedor = data.value;

            // Validar campo vacío
            if (Datos_Oportunidades_Vendedor == '' || Datos_Oportunidades_Vendedor == null) {
                $('#txtOportunidades_Vendedor').dxLookup({}).dxValidator({
                    validationGroup: ValidarGestionOportunidades,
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
    }).dxValidator({
        validationGroup: ValidarGestionOportunidades,
        validationRules: [
            {
                type: 'required',
                message: 'Vendedor requerido(a)'
            },
        ]
    });

    CargarListaLookup("api/Fuentes/ConsultarNew?valida_permiso=false", "txtOportunidades_Fuente", "Fuentes", "IdFuente", "Descripcion", codpermiso_Oportunidades);
    $('#txtOportunidades_Fuente').dxLookup({
        label: "Fuente",
        tabIndex: codpermiso_Oportunidades + 26,
        accessKey: 'Oportunidades_Fuente',
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Oportunidades_Fuente = data.value;

            // Validar campo vacío
            if (Datos_Oportunidades_Fuente == '' || Datos_Oportunidades_Fuente == null) {
                $('#txtOportunidades_Fuente').dxLookup({}).dxValidator({
                    validationGroup: ValidarGestionOportunidades,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                        {
                            type: 'required',
                            message: 'Fuente requerido(a)'
                        },
                    ]
                });
            }
        },
    }).dxValidator({
        validationGroup: ValidarGestionOportunidades,
        validationRules: [
            {
                type: 'required',
                message: 'Fuente requerido(a)'
            },
        ]
    });

    CargarListaLookup("api/Resultados/ConsultarNew?valida_permiso=false", "txtOportunidades_Resultado", "Resultados", "IdResultado", "StrDescripcion", codpermiso_Oportunidades);
    $('#txtOportunidades_Resultado').dxLookup({
        label: "Resultado",
        tabIndex: codpermiso_Oportunidades + 28,
        accessKey: 'Oportunidades_Resultado',
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Oportunidades_Resultado = data.value;

            // Validar campo vacío
            if (Datos_Oportunidades_Resultado == '' || Datos_Oportunidades_Resultado == null) {
                $('#txtOportunidades_Resultado').dxLookup({}).dxValidator({
                    validationGroup: ValidarGestionOportunidades,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                        {
                            type: 'required',
                            message: 'Resultado requerido(a)'
                        },
                    ]
                });
            }
        },
    }).dxValidator({
        validationGroup: ValidarGestionOportunidades,
        validationRules: [
            {
                type: 'required',
                message: 'Resultado requerido(a)'
            },
        ]
    });

    CargarListaLookup("api/Causas/ConsultarNew?valida_permiso=false", "txtOportunidades_Causa", "Causas", "StrIdCausa", "StrDescripcion", codpermiso_Oportunidades);
    $('#txtOportunidades_Causa').dxLookup({
        label: "Causa",
        tabIndex: codpermiso_Oportunidades + 27,
        accessKey: 'Oportunidades_Causa',
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Oportunidades_Causa = data.value;

            // Validar campo vacío
            if (Datos_Oportunidades_Causa == '' || Datos_Oportunidades_Causa == null) {
                $('#txtOportunidades_Causa').dxLookup({}).dxValidator({
                    validationGroup: ValidarGestionOportunidades,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                        {
                            type: 'required',
                            message: 'Causa requerido(a)'
                        },
                    ]
                });
            }
        },
    }).dxValidator({
        validationGroup: ValidarGestionOportunidades,
        validationRules: [
            {
                type: 'required',
                message: 'Causa requerido(a)'
            },
        ]
    });

    CargarListaLookup("api/TerParametro1/ConsultarNew?valida_permiso=false", "txtOportunidades_Parametro1", "Parametro 1 Tercero", "StrIdParametro", "StrDescripcion", codpermiso_Oportunidades);
    $('#txtOportunidades_Parametro1').dxLookup({
        label: (Valores_Defecto.StrTerceroParametro1 == "" || Valores_Defecto.StrTerceroParametro1 == null) ? "Parámetro 1" : Valores_Defecto.StrTerceroParametro1,
        tabIndex: codpermiso_Oportunidades + 24,
        accessKey: 'Oportunidades_Parametro1',
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Oportunidades_Parametro1 = data.value;

            // Validar campo vacío
            if (Datos_Oportunidades_Parametro1 == '' || Datos_Oportunidades_Parametro1 == null) {
                $('#txtOportunidades_Parametro1').dxLookup({}).dxValidator({
                    validationGroup: ValidarGestionOportunidades,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                        {
                            type: 'required',
                            message: 'Parametro1 requerido(a)'
                        },
                    ]
                });
            }
        },
    }).dxValidator({
        validationGroup: ValidarGestionOportunidades,
        validationRules: [
            {
                type: 'required',
                message: 'Parametro1 requerido(a)'
            },
        ]
    });

    CargarListaLookup("api/Parametro2Terceros/ConsultarNew?valida_permiso=false", "txtOportunidades_Parametro2", "Parametro 2 Tercero", "StrIdParametro", "StrDescripcion", codpermiso_Oportunidades);
    $('#txtOportunidades_Parametro2').dxLookup({
        label: (Valores_Defecto.StrTerceroParametro2 == "" || Valores_Defecto.StrTerceroParametro2 == null) ? "Parámetro 2" : Valores_Defecto.StrTerceroParametro2,
        tabIndex: codpermiso_Oportunidades + 25,
        accessKey: 'Oportunidades_Parametro2',
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Oportunidades_Parametro2 = data.value;

            // Validar campo vacío
            if (Datos_Oportunidades_Parametro2 == '' || Datos_Oportunidades_Parametro2 == null) {
                $('#txtOportunidades_Parametro2').dxLookup({}).dxValidator({
                    validationGroup: ValidarGestionOportunidades,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                        {
                            type: 'required',
                            message: 'Parametro2 requerido(a)'
                        },
                    ]
                });
            }
        },
    }).dxValidator({
        validationGroup: ValidarGestionOportunidades,
        validationRules: [
            {
                type: 'required',
                message: 'Parametro2 requerido(a)'
            },
        ]
    });

    /*
    $('#txtOportunidades_Emailcontacto').dxTextBox({
        tabIndex: codpermiso_Oportunidades + 9,
        accessKey: 'Oportunidades_Emailcontacto',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Oportunidades_Emailcontacto = data.value;

            // Validar campo vacío
            if (Datos_Oportunidades_Emailcontacto == '' || Datos_Oportunidades_Emailcontacto == null) {
                $('#txtOportunidades_Emailcontacto').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionOportunidades,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Emailcontacto requerido(a)'
                    },
                    ]
                });
            }
        },
    }).dxValidator({
        validationGroup: ValidarGestionOportunidades,
        validationRules: [
        {
            type: 'required',
            message: 'Emailcontacto requerido(a)'
        },
        ]
    });

    $('#txtOportunidades_StrTercero').dxTextBox({
        tabIndex: codpermiso_Oportunidades + 10,
        accessKey: 'Oportunidades_StrTercero',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Oportunidades_StrTercero = data.value;

            // Validar campo vacío
            if (Datos_Oportunidades_StrTercero == '' || Datos_Oportunidades_StrTercero == null) {
                $('#txtOportunidades_StrTercero').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionOportunidades,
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
    }).dxValidator({
        validationGroup: ValidarGestionOportunidades,
        validationRules: [
        {
            type: 'required',
            message: 'StrTercero requerido(a)'
        },
        ]
    });
    */

    $('#txtOportunidades_Observaciones').dxTextArea({
        label: "Observaciones",
        //tabIndex: codpermiso_Oportunidades + 17,
        height: 198,
        accessKey: 'Oportunidades_Observaciones',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Oportunidades_Observaciones = data.value;
        },
    }).dxValidator({
        validationGroup: ValidarGestionOportunidades,
        validationRules: [
            {
                type: "stringLength",
                max: 2000,
                message: "Las observaciones no pueden tener mas de 2000 caracteres"
            }
        ]
    });


    // Botón Guardar
    $("#BtnGuardarOportunidades").dxButton({
        tabIndex: codpermiso_Oportunidades + 30,
        icon: 'save',
        text: "Guardar",
        type: "default",
        validationGroup: ValidarGestionOportunidades,
        onClick: function (e) {
            // Validar campo vacío
            if (Datos_Oportunidades_IdOportunidad == '' || Datos_Oportunidades_IdOportunidad == null) {
                $('#txtOportunidades_IdOportunidad').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionOportunidades,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                        {
                            type: 'required',
                            message: 'Código requerido(a)'
                        },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_Oportunidades_Nombre == '' || Datos_Oportunidades_Nombre == null) {
                $('#txtOportunidades_Nombre').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionOportunidades,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                        {
                            type: 'required',
                            message: 'Nombre requerido(a)'
                        },
                    ]
                });
            }
            /*
            // Validar campo vacío
            if (Datos_Oportunidades_Direccion == '' || Datos_Oportunidades_Direccion == null) {
                $('#txtOportunidades_Direccion').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionOportunidades,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Direccion requerido(a)'
                    },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_Oportunidades_Telefono == '' || Datos_Oportunidades_Telefono == null) {
                $('#txtOportunidades_Telefono').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionOportunidades,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Telefono requerido(a)'
                    },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_Oportunidades_StrCelular == '' || Datos_Oportunidades_StrCelular == null) {
                $('#txtOportunidades_StrCelular').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionOportunidades,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'StrCelular requerido(a)'
                    },
                    ]
                });
            }
            */

            // Validar campo vacío
            if (Datos_Oportunidades_Email == '' || Datos_Oportunidades_Email == null) {
                $('#txtOportunidades_Email').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionOportunidades,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                        {
                            type: 'required',
                            message: 'Email requerido(a)'
                        },
                        {
                            type: "email",
                            message: "Dirección de correo inválida"
                        },
                        {
                            type: "stringLength",
                            max: 50,
                            min: 0,
                            message: "El correo no puede ser mayor a 50 caracteres"
                        }
                    ]
                });
            }

            //// Validar campo vacío
            //if (Datos_Oportunidades_Contacto == '' || Datos_Oportunidades_Contacto == null) {
            //    $('#txtOportunidades_Contacto').dxTextBox({}).dxValidator({
            //        validationGroup: ValidarGestionOportunidades,
            //        //VERIFICAR LAS VALIDACIONES DEL CAMPO
            //        validationRules: [
            //        {
            //            type: 'required',
            //            message: 'Contacto requerido(a)'
            //        },
            //        ]
            //    });
            //}


            // Validar campo vacío
            if (Datos_Oportunidades_Cargo == '' || Datos_Oportunidades_Cargo == null) {
                $('#txtOportunidades_Cargo').dxLookup({}).dxValidator({
                    validationGroup: ValidarGestionOportunidades,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                        {
                            type: 'required',
                            message: 'Cargo requerido(a)'
                        },
                    ]
                });
            }

            //// Validar campo vacío
            //if (Datos_Oportunidades_Emailcontacto == '' || Datos_Oportunidades_Emailcontacto == null) {
            //    $('#txtOportunidades_Emailcontacto').dxTextBox({}).dxValidator({
            //        validationGroup: ValidarGestionOportunidades,
            //        //VERIFICAR LAS VALIDACIONES DEL CAMPO
            //        validationRules: [
            //        {
            //            type: 'required',
            //            message: 'Emailcontacto requerido(a)'
            //        },
            //        ]
            //    });
            //}

            // Validar campo vacío
            if (Datos_Oportunidades_Usuario == '' || Datos_Oportunidades_Usuario == null) {
                $('#txtOportunidades_Usuario').dxLookup({}).dxValidator({
                    validationGroup: ValidarGestionOportunidades,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                        {
                            type: 'required',
                            message: 'Usuario requerido(a)'
                        },
                    ]
                });
            }

            //// Validar campo vacío
            //if (Datos_Oportunidades_Interes == '' || Datos_Oportunidades_Interes == null) {
            //    $('#txtOportunidades_Interes').dxTextBox({}).dxValidator({
            //        validationGroup: ValidarGestionOportunidades,
            //        //VERIFICAR LAS VALIDACIONES DEL CAMPO
            //        validationRules: [
            //        {
            //            type: 'required',
            //            message: 'Interes requerido(a)'
            //        },
            //        ]
            //    });
            //}

            // Validar campo vacío
            if (Datos_Oportunidades_PrActual == '' || Datos_Oportunidades_PrActual == null) {
                $('#txtOportunidades_PrActual').dxLookup({}).dxValidator({
                    validationGroup: ValidarGestionOportunidades,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                        {
                            type: 'required',
                            message: 'Prov. Actual requerido(a)'
                        },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_Oportunidades_Fuente == '' || Datos_Oportunidades_Fuente == null) {
                $('#txtOportunidades_Fuente').dxLookup({}).dxValidator({
                    validationGroup: ValidarGestionOportunidades,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                        {
                            type: 'required',
                            message: 'Fuente requerido(a)'
                        },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_Oportunidades_Vendedor == '' || Datos_Oportunidades_Vendedor == null) {
                $('#txtOportunidades_Vendedor').dxLookup({}).dxValidator({
                    validationGroup: ValidarGestionOportunidades,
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
            if (Datos_Oportunidades_Parametro1 == '' || Datos_Oportunidades_Parametro1 == null) {
                $('#txtOportunidades_Parametro1').dxLookup({}).dxValidator({
                    validationGroup: ValidarGestionOportunidades,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                        {
                            type: 'required',
                            message: 'Parametro1 requerido(a)'
                        },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_Oportunidades_Parametro2 == '' || Datos_Oportunidades_Parametro2 == null) {
                $('#txtOportunidades_Parametro2').dxLookup({}).dxValidator({
                    validationGroup: ValidarGestionOportunidades,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                        {
                            type: 'required',
                            message: 'Parametro2 requerido(a)'
                        },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_Oportunidades_PrCompetidor == '' || Datos_Oportunidades_PrCompetidor == null) {
                $('#txtOportunidades_PrCompetidor').dxLookup({}).dxValidator({
                    validationGroup: ValidarGestionOportunidades,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                        {
                            type: 'required',
                            message: 'Prov. Competidor requerido(a)'
                        },
                    ]
                });
            }

            //// Validar campo vacío
            //if (Datos_Oportunidades_Presupuesto == '' || Datos_Oportunidades_Presupuesto == null) {
            //    $('#txtOportunidades_Presupuesto').dxNumberBox({}).dxValidator({
            //        validationGroup: ValidarGestionOportunidades,
            //        //VERIFICAR LAS VALIDACIONES DEL CAMPO
            //        validationRules: [
            //        {
            //            type: 'required',
            //            message: 'Presupuesto requerido(a)'
            //        },
            //        ]
            //    });
            //}

            // Validar campo vacío
            if (Datos_Oportunidades_Estado == '' || Datos_Oportunidades_Estado == null) {
                $('#txtOportunidades_Estado').dxLookup({}).dxValidator({
                    validationGroup: ValidarGestionOportunidades,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                        {
                            type: 'required',
                            message: 'Estado requerido(a)'
                        },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_Oportunidades_Resultado == '' || Datos_Oportunidades_Resultado == null) {
                $('#txtOportunidades_Resultado').dxLookup({}).dxValidator({
                    validationGroup: ValidarGestionOportunidades,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                        {
                            type: 'required',
                            message: 'Resultado requerido(a)'
                        },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_Oportunidades_Causa == '' || Datos_Oportunidades_Causa == null) {
                $('#txtOportunidades_Causa').dxLookup({}).dxValidator({
                    validationGroup: ValidarGestionOportunidades,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                        {
                            type: 'required',
                            message: 'Causa requerido(a)'
                        },
                    ]
                });
            }

            /*
            // Validar campo vacío
            if (Datos_Oportunidades_Contacto2 == '' || Datos_Oportunidades_Contacto2 == null) {
                $('#txtOportunidades_Contacto2').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionOportunidades,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Contacto2 requerido(a)'
                    },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_Oportunidades_TelContacto2 == '' || Datos_Oportunidades_TelContacto2 == null) {
                $('#txtOportunidades_TelContacto2').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionOportunidades,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'TelContacto2 requerido(a)'
                    },
                    ]
                });
            }
            */

            // Validar campo vacío
            if (Datos_Oportunidades_StrCrmParametro1 == '' || Datos_Oportunidades_StrCrmParametro1 == null) {
                $('#txtOportunidades_StrCrmParametro1').dxLookup({}).dxValidator({
                    validationGroup: ValidarGestionOportunidades,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                        {
                            type: 'required',
                            message: 'StrCrmParametro1 requerido(a)'
                        },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_Oportunidades_StrCrmParametro2 == '' || Datos_Oportunidades_StrCrmParametro2 == null) {
                $('#txtOportunidades_StrCrmParametro2').dxLookup({}).dxValidator({
                    validationGroup: ValidarGestionOportunidades,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                        {
                            type: 'required',
                            message: 'StrCrmParametro2 requerido(a)'
                        },
                    ]
                });
            }



            var result = e.validationGroup.validate();
            if (result.isValid) {
                GuardarOportunidades();
            }
        }
    });



    //** MODAL AGRGAR CITA**//
    $('#popup_oportunidades_actualizar').dxScrollView({
        width: '100%',
        height: '100%',
        showScrollbar: 'onScroll',
        direction: 'vertical',
    });

    const popup_oportunidades_actualizar = $('#popup_oportunidades_actualizar').dxPopup({
        width: function () {
            let width = $(window).width() * 0.8;
            return width > 800 ? 600 : width;
        },
        height: 410,
        container: '.content-wrapper',
        showTitle: true,
        title: 'Cita',
        visible: false,
        dragEnabled: false,
        hideOnOutsideClick: false,
        showCloseButton: false,
    }).dxPopup('instance');
    //** FINALIZA MODAL AGREGAR CITA **//

    //** MODAL AGRGAR CITA**//
    $('#popup_oportunidades_agregar').dxScrollView({
        width: '100%',
        height: '100%',
        showScrollbar: 'onScroll',
        direction: 'vertical',
    });

    const popup_oportunidades_agregar = $('#popup_oportunidades_agregar').dxPopup({
        width: function () {
            let width = $(window).width() * 0.8;
            return width > 800 ? 600 : width;
        },
        height: 410,
        container: '.content-wrapper',
        showTitle: true,
        title: 'Agendar Cita',
        visible: false,
        dragEnabled: false,
        hideOnOutsideClick: false,
        showCloseButton: false,
    }).dxPopup('instance');
    //** FINALIZA MODAL AGREGAR CITA **//

    var estados_citas = [
        { Codigo: 0, Descripcion: "Libre", },
        { Codigo: 1, Descripcion: "Sin Acción", },
        { Codigo: 2, Descripcion: "Trabajo", },
        { Codigo: 3, Descripcion: "Proceso", },
        { Codigo: 4, Descripcion: "Confirmada", },
        { Codigo: 5, Descripcion: "Sin Confirmar", },
        { Codigo: 6, Descripcion: "Eficaz", },
        { Codigo: 7, Descripcion: "Cancelada", },
        { Codigo: 8, Descripcion: "Estado 3", },
        { Codigo: 9, Descripcion: "Estado 4", },
        { Codigo: 10, Descripcion: "Estado 5", },
        { Codigo: 11, Descripcion: "No Eficaz", }
    ];

    // Cargar Citas
    function CargarGridCitas(Oportunidad) {
        function enableEnterToAdvance(rootEl) {
            const root = rootEl instanceof jQuery ? rootEl.get(0) : rootEl;

            // limpia handler previo
            if (root.__enterNavHandler) {
                root.removeEventListener('keydown', root.__enterNavHandler, true);
            }

            // inputs + textarea + checkbox
            const selector = 'input.dx-texteditor-input, textarea.dx-texteditor-input, .dx-checkbox';

            const getFocusables = () =>
                $(root)
                    .find(selector)
                    .filter(':visible')
                    .filter(function () { return !this.disabled; });

            const handler = function (ev) {
                if (ev.key !== 'Enter') return;

                // deja Enter como salto de línea dentro del TextArea
                if ($(ev.target).closest('.dx-textarea').length) return;

                // si un dropdown REALMENTE está abierto, deja que Enter seleccione/cierre
                const $combo = $(ev.target).closest('[role="combobox"]'); // selectbox/lookup/datebox
                if ($combo.length && $combo.attr('aria-expanded') === 'true') return;

                ev.preventDefault();
                ev.stopPropagation();

                const $focusables = getFocusables();

                // normaliza el elemento actual (input/textarea/checkbox)
                const $current = $(ev.target).closest(selector);
                let idx = $focusables.index($current);

                idx = ev.shiftKey ? idx - 1 : idx + 1;

                const $next = $focusables.eq(idx);
                if ($next.length) {
                    // asegúrate de que los checkbox puedan recibir foco
                    if ($next.is('.dx-checkbox') && !$next.attr('tabindex')) $next.attr('tabindex', 0);
                    $next.focus();
                }
            };

            root.addEventListener('keydown', handler, true);
            root.__enterNavHandler = handler;
        }


        $("#gridOportunidadesCitas").dxDataGrid({
            dataSource: DevExpress.data.AspNet.createStore({
                key: 'IdSeguridad',
                loadUrl: sessionStorage.getItem("RutaServicios") + '/api/Citas/ConsultarNew',
                insertUrl: sessionStorage.getItem("RutaServicios") + 'api/Citas/InsertarNew?param_filtro=' + Oportunidad,
                updateUrl: sessionStorage.getItem("RutaServicios") + 'api/Citas/ActualizarNew',
                deleteUrl: sessionStorage.getItem("RutaServicios") + 'api/Citas/EliminarNew',
                onBeforeSend: function (method, ajaxOptions) {

                    if (ajaxOptions.data.sort == '[{"selector":"IdSeguridad","desc":false}]') {
                        ajaxOptions.data.sort = "[{ 'selector': 'DatInicio', 'desc': true }]";
                    };

                    // Array para almacenar los filtros
                    var filtros = [];

                    filtros.push(["Oportunidad", "=", Oportunidad]);

                    if (ajaxOptions.data.filter != '' && ajaxOptions.data.filter != undefined) {
                        filtros.push("and");
                        filtros.push(JSON.parse(ajaxOptions.data.filter));
                        ajaxOptions.data.filter = JSON.stringify(filtros);
                    } else {
                        ajaxOptions.data.filter = JSON.stringify(filtros);
                    }

                    ajaxOptions.headers = {
                        'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                    };
                }
            }),
            keyboardNavigation: {
                enterKeyAction: 'moveFocus',
                enterKeyDirection: 'row',
                editOnKeyPress: false,
            },
            sorting: {
                mode: 'multiple',
            },
            editing: {
                mode: "popup",
                allowUpdating: true,
                allowAdding: true,
                allowDeleting: true,
                useIcons: true,
                newRowPosition: 'last',
                "texts": {
                    addRow: "Agregar una fila",
                    cancelAllChanges: "Descartar cambios",
                    cancelRowChanges: "Cancelar",
                    confirmDeleteMessage: "¿Está seguro que quiere eliminar este registro?",
                    deleteRow: "Eliminar",
                    editRow: "Editar",
                    saveAllChanges: "Guardar cambios",
                    saveRowChanges: "Guardar",
                    undeleteRow: "Recuperar",
                    validationCancelChanges: "Cancelar cambios"
                },
                popup: {
                    showTitle: false,
                    width: "auto",
                    height: "auto",
                    wrapperAttr: { class: "popup-citas" },
                    onShown: function (e) {
                        enableEnterToAdvance(e.component.content());
                    },
                    onHidden: function (e) {
                        $(e.component.content()).off('keydown.enterNav');
                    }
                },
                form: {
                    labelLocation: "top", 
                    showColonAfterLabel: false, 
                    onContentReady: function (e) {
                        $(e.element).addClass("form-citas");
                        enableEnterToAdvance(e.element);
                    },
                    items: [{
                        itemType: 'group',
                        colCount: 2,
                        colSpan: 2,
                        items: [
                            {
                                dataField: 'StrActividad',
                                label: { text: 'Actividad' },
                                cssClass: 'on-border-label',
                                editorOptions: {
                                    placeholder: '',
                                    showClearButton: false
                                },
                                validationRules: [{ type: 'required', message: 'Actividad es requerida' }]
                            },
                            {
                                dataField: 'StrUsuario',
                                label: { text: 'Usuario' },
                                cssClass: 'on-border-label2',
                                editorOptions: {
                                    placeholder: '',
                                    showClearButton: false,
                                },
                                validationRules: [{ type: 'required', message: 'Usuario es requerido' }]
                            },
                            {
                                dataField: 'DatInicio',
                                label: { text: 'Fecha Inicial', id: "label_fecha" },
                                cssClass: 'on-border-label3',
                                editorOptions: {
                                    type: 'datetime',
                                    showClearButton: false,
                                },
                                validationRules: [{ type: 'required', message: 'Fecha inicial es requerida' }]
                            },
                            {
                                dataField: 'DatFinal',
                                label: { text: 'Fecha Final' },
                                cssClass: 'on-border-label4',
                                editorOptions: {
                                    type: 'datetime',
                                    showClearButton: false
                                }
                            },
                            {
                                dataField: 'IntEstado',
                                label: { text: 'Estado' },
                                cssClass: 'on-border-label5',
                                editorOptions: {
                                    placeholder: '',
                                    showClearButton: false
                                },
                                validationRules: [{ type: 'required', message: 'Estado es requerido' }]
                            },
                            {
                                itemType: "group",
                                colSpan: 1,
                                colCount: 2,
                                items: [
                                    {
                                        dataField: "BitRecordar",
                                        cssClass: 'on-border-label',
                                        editorType: "dxCheckBox",
                                        label: { visible: false },
                                        editorOptions: { text: "Recordar" }
                                    },
                                    {
                                        dataField: "BitAgendar",
                                        cssClass: 'on-border-label',
                                        editorType: "dxCheckBox",
                                        label: { visible: false },
                                        editorOptions: { text: "Agendar" }
                                    }
                                ]
                            },
                            {
                                label: { text: "Detalle" },
                                cssClass: 'on-border-label6',
                                dataField: 'StrObservaciones',
                                editorType: 'dxTextArea',
                                colSpan: 2,
                                editorOptions: {
                                    height: 100,
                                }
                            }]
                    }],
                },
            },
            rowAlternationEnabled: true,
            showRowLines: true,
            showColumnLines: true,
            showBorders: true,
            focusedRowEnabled: true,
            remoteOperations: true,
            key: ["IdCita"],
            filterRow: {
                visible: true,
            },
            headerFilter: {
                visible: true
            },
            onInitNewRow: function (e) {
                e.data.StrUsuario = Usuario_Actual;
                e.data.DatInicio = new Date();
            },
            // Insertar
            onRowInserted: function (e) {
                DevExpress.ui.notify("Registro guardado", 'success', 3000);
            },
            //Actualizar
            onRowUpdated: function (e) {
                DevExpress.ui.notify("Registro actualizado", 'success', 3000);
            },
            //Eliminar
            onRowRemoved: function (e) {
                DevExpress.ui.notify("Registro eliminado con éxito", 'success', 3000);
            },
            onToolbarPreparing: function (e) {
                var dataGrid = e.component;

                e.toolbarOptions.items.unshift({
                    location: "after",
                    widget: "dxButton",
                    options: {
                        icon: "refresh", elementAttr: { title: "Actualizar" },
                        onClick: function () {
                            $("#gridOportunidadesCitas").dxDataGrid("instance").refresh();
                        }
                    }
                })
            },

            columns: [
                {
                    caption: 'Actividad',
                    dataField: 'StrActividad',
                    lookup: {
                        dataSource: DevExpress.data.AspNet.createStore({
                            key: 'StrIdActividad',
                            loadUrl: sessionStorage.getItem("RutaServicios") + '/api/Actividades/ConsultarNew?valida_permiso=false',
                            onBeforeSend(method, ajaxOptions) {
                                ajaxOptions.headers = {
                                    'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                                };

                                // Array para almacenar los filtros
                                var filtros = [];

                                filtros.push(["IntTipo", "=", 0]);
                                filtros.push("or");
                                filtros.push(["IntTipo", "=", 1]);

                                ajaxOptions.data.filter = JSON.stringify(filtros);
                            },
                        }),
                        placeholder: '',
                        valueExpr: 'StrIdActividad',
                        displayExpr: 'StrDescripcion',
                        searchExpr: ['StrIdActividad', 'StrDescripcion']
                    },
                },
                {
                    caption: 'Usuario',
                    dataField: 'StrUsuario',
                    lookup: {
                        dataSource: DevExpress.data.AspNet.createStore({
                            key: 'StrIdUsuario',
                            loadUrl: sessionStorage.getItem("RutaServicios") + 'api/Usuarios/ConsultarNew',
                            onBeforeSend(method, ajaxOptions) {
                                ajaxOptions.headers = {
                                    'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                                };
                            },
                        }),
                        placeholder: '',
                        valueExpr: 'StrIdUsuario',
                        displayExpr: 'StrNombre',
                        searchExpr: ['StrIdUsuario', 'StrNombre']
                    },
                },
                {
                    caption: 'Fecha Inicial',
                    dataField: 'DatInicio',
                    dataType: 'datetime',
                    format: "yyyy-MM-dd hh:mm a",
                },
                {
                    caption: 'Fecha Final',
                    dataField: 'DatFinal',
                    dataType: 'datetime',
                    format: "yyyy-MM-dd hh:mm a",
                },
                {
                    caption: 'Detalle',
                    dataField: 'StrObservaciones',
                },
                {
                    caption: 'Recordar',
                    dataField: 'BitRecordar',
                    dataType: 'boolean',
                    value: 0,
                },
                {
                    caption: 'Agendar',
                    dataField: 'BitAgendar',
                    dataType: 'boolean',
                    value: 0,
                },
                {
                    caption: 'Estado',
                    dataField: 'IntEstado',
                    lookup: {
                        dataSource: estados_citas,
                        placeholder: '',
                        valueExpr: 'Codigo',
                        displayExpr: 'Descripcion',
                        searchExpr: ['Codigo', 'Descripcion']
                    },
                },


            ]
        });

    }

    function getRandomColor() {

        var r = Math.floor(Math.random() * 156) + 100;
        var g = Math.floor(Math.random() * 156) + 100;
        var b = Math.floor(Math.random() * 156) + 100;

        // Convertir los valores a formato hexadecimal y asegurarse de que tengan 2 dígitos
        var rHex = (r < 0x10 ? '0' : '') + r.toString(16);
        var gHex = (g < 0x10 ? '0' : '') + g.toString(16);
        var bHex = (b < 0x10 ? '0' : '') + b.toString(16);

        // Construir el color en formato hexadecimal (#RRGGBB)
        var color = "#" + rHex + gHex + bHex;

        return color;
    }

    function pintarAgenda(Datos) {

        $('#agendaOportunidades').dxScheduler({
            timeZone: 'America/Bogota',
            adaptivityEnabled: true,
            dataSource: Datos,
            resources: [{
                allowMultiple: true,
                fieldExpr: "text",
                dataSource: Datos,
                label: "Cita"
            }],
            views: ['agenda'],
            currentView: 'agenda',
            currentDate: new Date(),
            height: 290,
            appointmentTemplate: function (itemData, index, container) {
                var $container = $(container);
                var data = itemData.appointmentData;
                var color = getRandomColor();
                var html = "<div class='custom-appointment' style='padding: 5px 5px 5px 5px; display: flex; width:100%; align-items: center;'>" +
                    "<div style='width: 30px; height: 30px; min-width: 30px; margin-right:10px; border-radius: 100%; background-color:" + color + "'></div>" +
                    "<div>" +
                    "<div class='appointment-title' style='font-weight: bold;'>" + (data.text ? data.text.toUpperCase() : "") + "</div>" +
                    "<div class='appointment-time' style='display: flex'>" +
                    "<div class='appointment-time' style='display: flex;'> <p style='margin-right: 3px; font-style: italic; font-weight: bold;'>Inicio: </p>" + data.hora_inicio + " </div>" +
                    "<div class='appointment-time' style='display: flex;'> <p style='margin-right: 3px; margin-left: 3px; font-style: italic; font-weight: bold;'> - Fin: </p>" + data.hora_fin + "</div>" +
                    "</div>" +
                    "</div>" +
                    "<div style='margin-left:20px;'>" +
                    "<div class='appointment-title' style='font-weight: bold;'> Observaciones: </div>" +
                    "<p class='appointment-title' style='white-space: nowrap; overflow: hidden; text-overflow: ellipsis; max-width: 900px;'>" + (data.observaciones ? data.observaciones : "") + "</p>" +
                    "</div>" +
                    "<a class='delete-appointment-btn dx-link dx-link-delete dx-icon-trash' data-id='" + data.id + "' style='margin-left: auto; scale: 1.5;'></a>" +
                    "</div>";
                $container.html(html);
                $container.find('.delete-appointment-btn').on('click', function (e) {
                    e.stopPropagation();
                    LoadSwalConfirm('warning', 'Notificación', '¿Desea eliminar la cita?', 'btn btn-warning', 'Aceptar', 'btn btn-light', 'Cancelar', EliminarCitaOportunidad, data.id);
                });
            },
            appointmentTooltipTemplate: function (e) {
                e.cancel = true;
            },
            onAppointmentFormOpening: function (e) {
                e.cancel = true;
            },
            onAppointmentTooltipShowing: function (e) {
                e.cancel = true;
            },
            onAppointmentDblClick: function (e) {
            },
            onAppointmentClick: function (e) {
                $(e.appointmentElement).focus();
                abrirModalCitasActualizar(e.appointmentData)
            },
        });
        var Boton_AgregarCita = $('<div id="AgregarCita" class="dx-widget dx-button dx-button-mode-contained dx-button-success dx-button-has-text dx-button-has-icon" role="button" aria-label="Agregar" tabindex="-1"><div class="dx-button-content"><i class="dx-icon dx-icon-plus"></i><span class="dx-button-text">Agregar</span></div></div>')
            .appendTo($("#agendaOportunidades .dx-toolbar-after"));
        Boton_AgregarCita.on("click", function () {
            abrirModalCitas();
        });

    };

    function abrirModalCitasActualizar(Datos_Cita) {

        Datos_Oportunidades_Citas_Usuario = Datos_Cita.text;
        Datos_Oportunidades_Citas_Actividad = Datos_Cita.actividad;
        Datos_Oportunidades_Citas_Estado = Datos_Cita.estado;
        Datos_Oportunidades_Citas_FechaI = Datos_Cita.startDate;
        Datos_Oportunidades_Citas_FechaF = Datos_Cita.endDate;
        Datos_Oportunidades_Citas_Recordar = Datos_Cita.recordar;
        Datos_Oportunidades_Citas_Agendar = Datos_Cita.agendar;
        Datos_Oportunidades_Citas_Observaciones = Datos_Cita.observaciones;

        popup_oportunidades_actualizar.show();

        // Usuario
        CargarListaLookup("api/Usuarios/ConsultarActivos?valida_permiso=false", "txtOportunidades_Citas_Usuario_Act", "Usuarios", "StrIdUsuario", "StrNombre", codpermiso_Oportunidades);
        $("#txtOportunidades_Citas_Usuario_Act").dxLookup({
            label: "Usuario",
            tabIndex: codpermiso_Oportunidades + 90,
            dropDownOptions: {
                hideOnOutsideClick: true,
                showTitle: true,
            },
            value: Datos_Cita.text,
            onValueChanged: function (e) {
                // Obtener valor campo
                Datos_Oportunidades_Citas_Usuario = e.value;

                // Validar si el campo está vacío
                if (Datos_Oportunidades_Citas_Usuario == undefined || Datos_Oportunidades_Citas_Usuario == '') {
                    // Agregar validación
                    $("#txtOportunidades_Citas_Usuario_Act").dxLookup({}).dxValidator({
                        validationGroup: ValidarCitasOportunidadesAct,
                        validationRules: [{
                            type: "required",
                            message: 'Usuario es requerido(a).'
                        }]
                    });
                }
            },
        });

        //Actividad
        CargarListaLookup("api/Actividades/ConsultarActCasos?valida_permiso=false&oportunidad=true", "txtOportunidades_Citas_Actividad_Act", "Actividades", "StrIdActividad", "StrDescripcion", codpermiso_Oportunidades);
        $("#txtOportunidades_Citas_Actividad_Act").dxLookup({
            label: "Actividad",
            loadParams: { select: "[ 'StrIdActividad', 'StrDescripcion', 'IntTipo']" },
            tabIndex: codpermiso_Oportunidades + 91,
            dropDownOptions: {
                hideOnOutsideClick: true,
                showTitle: true,
            },
            value: Datos_Cita.actividad,
            onValueChanged: function (e) {
                // Obtener valor campo
                Datos_Oportunidades_Citas_Actividad = e.value;

                // Validar si el campo está vacío
                if (Datos_Oportunidades_Citas_Actividad == undefined || Datos_Oportunidades_Citas_Actividad == '') {
                    // Agregar validación
                    $("#txtOportunidades_Citas_Actividad_Act").dxLookup({}).dxValidator({
                        validationGroup: ValidarCitasOportunidadesAct,
                        validationRules: [{
                            type: "required",
                            message: 'Actividad es requerido(a).'
                        }]
                    });
                }
            },
        });

        //Estado
        $("#txtOportunidades_Citas_Estado_Act").dxLookup({
            label: "Estado",
            items: estados_citas,
            displayExpr: "Descripcion",
            valueExpr: "Codigo",
            placeholder: "",
            tabIndex: codpermiso_Oportunidades + 92,
            dropDownOptions: {
                hideOnOutsideClick: true,
                showTitle: true,
            },
            showClearButton: true,
            searchExpr: ["Codigo", "Descripcion"],
            value: Datos_Cita.estado,
            onValueChanged: function (e) {
                // Obtener valor campo
                Datos_Oportunidades_Citas_Estado = e.value;

                // Validar si el campo está vacío
                if (Datos_Oportunidades_Citas_Estado == undefined || Datos_Oportunidades_Citas_Estado == '') {
                    // Agregar validación
                    $("#txtOportunidades_Citas_Estado_Act").dxLookup({}).dxValidator({
                        validationGroup: ValidarCitasOportunidadesAct,
                        validationRules: [{
                            type: "required",
                            message: 'Estado es requerido(a).'
                        }]
                    });
                }
            },
            onClosed: function (e) {
                envia_foco_al_siguiente_campo(codpermiso_Oportunidades + 92);
            },
            itemTemplate: function (datos) {
                try {
                    return datos.Codigo + ' - ' + datos.Descripcion;
                } catch (e) { }
            },
        });

        $('#txtOportunidades_Citas_FechaI_Act').dxDateBox({
            label: "Fecha Inicial",
            tabIndex: codpermiso_Oportunidades + 93,
            value: Datos_Cita.startDate,
            type: "datetime",
            displayFormat: "yyyy-MM-dd hh:mm a",
            onValueChanged: function (data) {
                // Obtener valor campo
                Datos_Oportunidades_Citas_FechaI = data.value;
            },
        });

        $('#txtOportunidades_Citas_FechaF_Act').dxDateBox({
            label: "Fecha Final",
            tabIndex: codpermiso_Oportunidades + 94,
            value: Datos_Cita.endDate,
            type: "datetime",
            displayFormat: "yyyy-MM-dd hh:mm a",
            onValueChanged: function (data) {
                // Obtener valor campo
                Datos_Oportunidades_Citas_FechaF = data.value;
            },
        });

        $('.txtOportunidades_Citas_Recordar').dxCheckBox({
            text: "Recordar",
            tabIndex: codpermiso_Oportunidades + 95,
            value: Datos_Cita.recordar,
            onValueChanged: function (data) {
                // Obtener valor campo
                Datos_Oportunidades_Citas_Recordar = data.value;
            }
        });


        $('.txtOportunidades_Citas_Agendar').dxCheckBox({
            text: "Agendar",
            tabIndex: codpermiso_Oportunidades + 96,
            value: Datos_Cita.agendar,
            onValueChanged: function (data) {
                // Obtener valor campo
                Datos_Oportunidades_Citas_Agendar = data.value;
            }
        });

        //Citas Observaciones
        $('.txtOportunidades_Citas_Observaciones').dxTextArea({
            label: "Observaciones",
            value: Datos_Cita.observaciones,
            tabIndex: codpermiso_Oportunidades + 97,
            height: 90,
            accessKey: 'Oportunidades_Citas_Observaciones',
            onValueChanged: function (data) {
                // Obtener valor campo
                Datos_Oportunidades_Citas_Observaciones = data.value;
            },
        }).dxValidator({
            validationGroup: ValidarCitasOportunidadesAct,
            validationRules: [
                {
                    type: "stringLength",
                    max: 1000,
                    message: "Las observaciones no pueden tener mas de 1000 caracteres"
                }
            ]
        });

        $("#BtnActualizarCitasOportunidades").dxButton({
            tabIndex: codpermiso_Oportunidades + 98,
            icon: "save",
            text: "Actualizar",
            type: "success",
            validationGroup: ValidarCitasOportunidadesAct,
            onClick: function (e) {

                // Validar campo vacío
                if (Datos_Oportunidades_Citas_Usuario == '' || Datos_Oportunidades_Citas_Usuario == null) {
                    $('#txtOportunidades_Citas_Usuario').dxLookup({}).dxValidator({
                        validationGroup: ValidarCitasOportunidadesAct,
                        //VERIFICAR LAS VALIDACIONES DEL CAMPO
                        validationRules: [
                            {
                                type: 'required',
                                message: 'Usuario es requerido(a)'
                            },
                        ]
                    });
                }

                // Validar campo vacío
                if (Datos_Oportunidades_Citas_Actividad == '' || Datos_Oportunidades_Citas_Actividad == null) {
                    $('#txtOportunidades_Citas_Actividad').dxLookup({}).dxValidator({
                        validationGroup: ValidarCitasOportunidadesAct,
                        //VERIFICAR LAS VALIDACIONES DEL CAMPO
                        validationRules: [
                            {
                                type: 'required',
                                message: 'Actividad es requerido(a)'
                            },
                        ]
                    });
                }

                // Validar campo vacío
                if (Datos_Oportunidades_Citas_Estado == '' || Datos_Oportunidades_Citas_Estado == null) {
                    $('#txtOportunidades_Citas_Estado').dxLookup({}).dxValidator({
                        validationGroup: ValidarCitasOportunidadesAct,
                        //VERIFICAR LAS VALIDACIONES DEL CAMPO
                        validationRules: [
                            {
                                type: 'required',
                                message: 'Estado es requerido(a)'
                            },
                        ]
                    });
                }

                // Validar campo vacío
                if (Datos_Oportunidades_Citas_FechaI == '' || Datos_Oportunidades_Citas_FechaI == null) {
                    $('#txtOportunidades_Citas_FechaI').dxDateBox({}).dxValidator({
                        validationGroup: ValidarCitasOportunidadesAct,
                        //VERIFICAR LAS VALIDACIONES DEL CAMPO
                        validationRules: [
                            {
                                type: 'required',
                                message: 'Fecha Inicial es requerido(a)'
                            },
                        ]
                    });
                }

                // Validar campo vacío
                if (Datos_Oportunidades_Citas_FechaF == '' || Datos_Oportunidades_Citas_FechaF == null) {
                    $('#txtOportunidades_Citas_FechaF').dxDateBox({}).dxValidator({
                        validationGroup: ValidarCitasOportunidadesAct,
                        //VERIFICAR LAS VALIDACIONES DEL CAMPO
                        validationRules: [
                            {
                                type: 'required',
                                message: 'Fecha Final es requerido(a)'
                            },
                        ]
                    });
                }


                var result = e.validationGroup.validate();
                if (result.isValid) {
                    GuardarCitaOportunidades(false, Datos_Cita.id);
                }


            }
        });

        $(".BtnCancelarCitasOportunidades").dxButton({
            tabIndex: codpermiso_Oportunidades + 99,
            icon: "close",
            text: "Cerrar",
            type: "normal",
            onClick: function (e) {
                popup_oportunidades_actualizar.hide();
            }
        });

        setTimeout(function () {
            $("#txtOportunidades_Citas_Usuario_Act").dxLookup("instance").focus();
        }, 500);

    };

    function limpiarModalCitas() {

        var fecha_actual = new Date();

        $("#txtOportunidades_Citas_Usuario").dxLookup({ value: Usuario_Actual }).dxValidator({ validationRules: [] });
        $("#txtOportunidades_Citas_Actividad").dxLookup({ value: Valores_Defecto.TblActividadDef }).dxValidator({ validationRules: [] });
        $("#txtOportunidades_Citas_Estado").dxLookup({ value: 3 }).dxValidator({ validationRules: [] });
        $("#txtOportunidades_Citas_FechaI").dxDateBox({ value: fecha_actual }).dxValidator({ validationRules: [] });
        $("#txtOportunidades_Citas_FechaF").dxDateBox({ value: fecha_actual }).dxValidator({ validationRules: [] });
        $(".txtOportunidades_Citas_Recordar").dxCheckBox({ value: false }).dxValidator({ validationRules: [] });
        $(".txtOportunidades_Citas_Agendar").dxCheckBox({ value: true }).dxValidator({ validationRules: [] });
        $(".txtOportunidades_Citas_Observaciones").dxTextArea({ value: "" }).dxValidator({ validationRules: [] });

        Datos_Oportunidades_Citas_Usuario = Usuario_Actual,
            Datos_Oportunidades_Citas_Actividad = Valores_Defecto.TblActividadDef,
            Datos_Oportunidades_Citas_Estado = 3,
            Datos_Oportunidades_Citas_FechaI = fecha_actual,
            Datos_Oportunidades_Citas_FechaF = fecha_actual,
            Datos_Oportunidades_Citas_Recordar = false,
            Datos_Oportunidades_Citas_Agendar = true,
            Datos_Oportunidades_Citas_Observaciones = "";

        $('.validation-summary-errors').remove();
    };

    function abrirModalCitas() {
        popup_oportunidades_agregar.show();

        limpiarModalCitas();

        // Usuario
        CargarListaLookup("api/Usuarios/ConsultarActivos?valida_permiso=false", "txtOportunidades_Citas_Usuario", "Usuarios", "StrIdUsuario", "StrNombre", codpermiso_Oportunidades);
        $("#txtOportunidades_Citas_Usuario").dxLookup({
            label: "Usuario",
            tabIndex: codpermiso_Oportunidades + 80,
            dropDownOptions: {
                hideOnOutsideClick: true,
                showTitle: true,
            },
            onValueChanged: function (e) {
                // Obtener valor campo
                Datos_Oportunidades_Citas_Usuario = e.value;

                // Validar si el campo está vacío
                if (Datos_Oportunidades_Citas_Usuario == undefined || Datos_Oportunidades_Citas_Usuario == '') {
                    // Agregar validación
                    $("#txtOportunidades_Citas_Usuario").dxLookup({}).dxValidator({
                        validationGroup: ValidarCitasOportunidades,
                        validationRules: [{
                            type: "required",
                            message: 'Usuario es requerido(a).'
                        }]
                    });
                }
            },
        });

        //Actividad
        CargarListaLookup("api/Actividades/ConsultarActCasos?valida_permiso=false&oportunidad=true", "txtOportunidades_Citas_Actividad", "Actividades", "StrIdActividad", "StrDescripcion", codpermiso_Oportunidades);
        $("#txtOportunidades_Citas_Actividad").dxLookup({
            label: "Actividad",
            loadParams: { select: "[ 'StrIdActividad', 'StrDescripcion', 'IntTipo']" },
            tabIndex: codpermiso_Oportunidades + 81,
            dropDownOptions: {
                hideOnOutsideClick: true,
                showTitle: true,
            },
            onValueChanged: function (e) {
                // Obtener valor campo
                Datos_Oportunidades_Citas_Actividad = e.value;

                // Validar si el campo está vacío
                if (Datos_Oportunidades_Citas_Actividad == undefined || Datos_Oportunidades_Citas_Actividad == '') {
                    // Agregar validación
                    $("#txtOportunidades_Citas_Actividad").dxLookup({}).dxValidator({
                        validationGroup: ValidarCitasOportunidades,
                        validationRules: [{
                            type: "required",
                            message: 'Actividad es requerido(a).'
                        }]
                    });
                }
            },
        });

        //Estado
        $("#txtOportunidades_Citas_Estado").dxLookup({
            label: "Estado",
            items: estados_citas,
            displayExpr: "Descripcion",
            valueExpr: "Codigo",
            placeholder: "",
            tabIndex: codpermiso_Oportunidades + 82,
            dropDownOptions: {
                hideOnOutsideClick: true,
                showTitle: true,
            },
            showClearButton: true,
            searchExpr: ["Codigo", "Descripcion"],
            onValueChanged: function (e) {
                // Obtener valor campo
                Datos_Oportunidades_Citas_Estado = e.value;

                // Validar si el campo está vacío
                if (Datos_Oportunidades_Citas_Estado == undefined || Datos_Oportunidades_Citas_Estado == '') {
                    // Agregar validación
                    $("#txtOportunidades_Citas_Estado").dxLookup({}).dxValidator({
                        validationGroup: ValidarCitasOportunidades,
                        validationRules: [{
                            type: "required",
                            message: 'Estado es requerido(a).'
                        }]
                    });
                }
            },
            onClosed: function (e) {
                envia_foco_al_siguiente_campo(codpermiso_Oportunidades + 82);
            },
            itemTemplate: function (datos) {
                try {
                    return datos.Codigo + ' - ' + datos.Descripcion;
                } catch (e) { }
            },
        });

        //Fecha Inicial
        $('#txtOportunidades_Citas_FechaI').dxDateBox({
            label: "Fecha Inicial",
            tabIndex: codpermiso_Oportunidades + 83,
            type: "datetime",
            displayFormat: "yyyy-MM-dd hh:mm a",
            onValueChanged: function (data) {
                // Obtener valor campo
                Datos_Oportunidades_Citas_FechaI = data.value;

                envia_foco_al_siguiente_campo(codpermiso_Oportunidades + 83);
            },
        });

        //Fecha Final
        $('#txtOportunidades_Citas_FechaF').dxDateBox({
            label: "Fecha Final",
            tabIndex: codpermiso_Oportunidades + 84,
            type: "datetime",
            displayFormat: "yyyy-MM-dd hh:mm a",
            onValueChanged: function (data) {
                // Obtener valor campo
                Datos_Oportunidades_Citas_FechaF = data.value;

                envia_foco_al_siguiente_campo(codpermiso_Oportunidades + 84);
            },
        });

        //Recordar
        $('.txtOportunidades_Citas_Recordar').dxCheckBox({
            text: "Recordar",
            tabIndex: codpermiso_Oportunidades + 85,
            value: false,
            onValueChanged: function (data) {
                // Obtener valor campo
                Datos_Oportunidades_Citas_Recordar = data.value;

                envia_foco_al_siguiente_campo(codpermiso_Oportunidades + 85);
            }
        });

        //Agendar
        $('.txtOportunidades_Citas_Agendar').dxCheckBox({
            text: "Agendar",
            tabIndex: codpermiso_Oportunidades + 86,
            value: true,
            onValueChanged: function (data) {
                // Obtener valor campo
                Datos_Oportunidades_Citas_Agendar = data.value;

                envia_foco_al_siguiente_campo(codpermiso_Oportunidades + 86);
            }
        });

        //Citas Observaciones
        $('.txtOportunidades_Citas_Observaciones').dxTextArea({
            label: "Observaciones",
            tabIndex: codpermiso_Oportunidades + 87,
            height: 100,
            accessKey: 'Oportunidades_Citas_Observaciones',
            onValueChanged: function (data) {
                // Obtener valor campo
                Datos_Oportunidades_Citas_Observaciones = data.value;
            },
        }).dxValidator({
            validationGroup: ValidarCitasOportunidades,
            validationRules: [
                {
                    type: "stringLength",
                    max: 1000,
                    message: "Las observaciones no pueden tener mas de 1000 caracteres"
                }
            ]
        });

        $("#BtnGuardarCitasOportunidades").dxButton({
            tabIndex: codpermiso_Oportunidades + 88,
            icon: "save",
            text: "Guardar",
            type: "success",
            validationGroup: ValidarCitasOportunidades,
            onClick: function (e) {
                // Validar campo vacío
                if (Datos_Oportunidades_Citas_Usuario == '' || Datos_Oportunidades_Citas_Usuario == null) {
                    $('#txtOportunidades_Citas_Usuario').dxLookup({}).dxValidator({
                        validationGroup: ValidarCitasOportunidades,
                        //VERIFICAR LAS VALIDACIONES DEL CAMPO
                        validationRules: [
                            {
                                type: 'required',
                                message: 'Usuario es requerido(a)'
                            },
                        ]
                    });
                }

                // Validar campo vacío
                if (Datos_Oportunidades_Citas_Actividad == '' || Datos_Oportunidades_Citas_Actividad == null) {
                    $('#txtOportunidades_Citas_Actividad').dxLookup({}).dxValidator({
                        validationGroup: ValidarCitasOportunidades,
                        //VERIFICAR LAS VALIDACIONES DEL CAMPO
                        validationRules: [
                            {
                                type: 'required',
                                message: 'Actividad es requerido(a)'
                            },
                        ]
                    });
                }

                // Validar campo vacío
                if (Datos_Oportunidades_Citas_Estado == '' || Datos_Oportunidades_Citas_Estado == null) {
                    $('#txtOportunidades_Citas_Estado').dxLookup({}).dxValidator({
                        validationGroup: ValidarCitasOportunidades,
                        //VERIFICAR LAS VALIDACIONES DEL CAMPO
                        validationRules: [
                            {
                                type: 'required',
                                message: 'Estado es requerido(a)'
                            },
                        ]
                    });
                }

                // Validar campo vacío
                if (Datos_Oportunidades_Citas_FechaI == '' || Datos_Oportunidades_Citas_FechaI == null) {
                    $('#txtOportunidades_Citas_FechaI').dxDateBox({}).dxValidator({
                        validationGroup: ValidarCitasOportunidades,
                        //VERIFICAR LAS VALIDACIONES DEL CAMPO
                        validationRules: [
                            {
                                type: 'required',
                                message: 'Fecha Inicial es requerido(a)'
                            },
                        ]
                    });
                }

                // Validar campo vacío
                if (Datos_Oportunidades_Citas_FechaF == '' || Datos_Oportunidades_Citas_FechaF == null) {
                    $('#txtOportunidades_Citas_FechaF').dxDateBox({}).dxValidator({
                        validationGroup: ValidarCitasOportunidades,
                        //VERIFICAR LAS VALIDACIONES DEL CAMPO
                        validationRules: [
                            {
                                type: 'required',
                                message: 'Fecha Final es requerido(a)'
                            },
                        ]
                    });
                }


                var result = e.validationGroup.validate();
                if (result.isValid) {
                    GuardarCitaOportunidades(true, "");
                }

            }
        });

        $(".BtnCancelarCitasOportunidades").dxButton({
            tabIndex: codpermiso_Oportunidades + 89,
            icon: "close",
            text: "Cerrar",
            type: "normal",
            onClick: function (e) {
                popup_oportunidades_agregar.hide();
            }
        });

        setTimeout(function () {
            $("#txtOportunidades_Citas_Usuario").dxLookup("instance").focus();
        }, 500);
    };

    // Guardar Cita Oportunidades
    function GuardarCitaOportunidades(Guardar_Cita, Id_Cita) {
        //Nuevo
        if (Guardar_Cita) {

            var ObjCitaOportunidades = ({
                Oportunidad: Datos_Oportunidades_IdOportunidad,
                StrUsuario: Datos_Oportunidades_Citas_Usuario,
                StrActividad: Datos_Oportunidades_Citas_Actividad,
                IntEstado: Datos_Oportunidades_Citas_Estado,
                DatInicio: Datos_Oportunidades_Citas_FechaI,
                DatFinal: Datos_Oportunidades_Citas_FechaF,
                BitRecordar: Datos_Oportunidades_Citas_Recordar,
                BitAgendar: Datos_Oportunidades_Citas_Agendar,
                StrObservaciones: Datos_Oportunidades_Citas_Observaciones
            });

            SrvCitas.Guardar(ObjCitaOportunidades).then(function (data) {
                popup_oportunidades_agregar.hide();
                DevExpress.ui.notify("Registro almacenado correctamente.", 'success', 3000);
                CargarGridCitas(data.Datos.Oportunidad)
                //LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
            });
        } else {

            var ObjCitaOportunidades = ({
                Oportunidad: Datos_Oportunidades_IdOportunidad,
                IdCita: Id_Cita,
                StrUsuario: Datos_Oportunidades_Citas_Usuario,
                StrActividad: Datos_Oportunidades_Citas_Actividad,
                IntEstado: Datos_Oportunidades_Citas_Estado,
                DatInicio: Datos_Oportunidades_Citas_FechaI,
                DatFinal: Datos_Oportunidades_Citas_FechaF,
                BitRecordar: Datos_Oportunidades_Citas_Recordar,
                BitAgendar: Datos_Oportunidades_Citas_Agendar,
                StrObservaciones: Datos_Oportunidades_Citas_Observaciones
            });

            SrvCitas.Editar(ObjCitaOportunidades).then(function (data) {
                popup_oportunidades_actualizar.hide();
                DevExpress.ui.notify("Registro actualizado correctamente.", 'success', 3000);
                CargarGridCitas(data.Datos.Oportunidad)
            });
        }

    }

    function EliminarCitaOportunidad(Id_Cita) {
        SrvCitas.Eliminar(Id_Cita).then(function (data) {
            CargarGridCitas(Datos_Oportunidades_IdOportunidad)
            DevExpress.ui.notify("Registro eliminado con éxito", 'success', 3000);
        })
    }



    // Guardar Oportunidades
    function GuardarOportunidades() {
        //Nuevo
        if (Proceso == "Nuevo") {

            var ObjOportunidades = ({
                IdOportunidad: Datos_Oportunidades_IdOportunidad,
                Nombre: Datos_Oportunidades_Nombre,
                Direccion: Datos_Oportunidades_Direccion,
                Telefono: Datos_Oportunidades_Telefono,
                StrCelular: Datos_Oportunidades_StrCelular,
                Email: Datos_Oportunidades_Email,
                Contacto: Datos_Oportunidades_Contacto,
                Cargo: Datos_Oportunidades_Cargo,
                Emailcontacto: Datos_Oportunidades_Emailcontacto,
                StrTercero: Datos_Oportunidades_StrTercero,
                Usuario: Datos_Oportunidades_Usuario,
                Interes: Datos_Oportunidades_Interes,
                Fecha: Datos_Oportunidades_Fecha,
                CierreEst: Datos_Oportunidades_CierreEst,
                PrActual: Datos_Oportunidades_PrActual,
                Satisfaccion: Datos_Oportunidades_Satisfaccion,
                Fuente: Datos_Oportunidades_Fuente,
                Vendedor: Datos_Oportunidades_Vendedor,
                Parametro1: Datos_Oportunidades_Parametro1,
                Parametro2: Datos_Oportunidades_Parametro2,
                PrCompetidor: Datos_Oportunidades_PrCompetidor,
                Presupuesto: Datos_Oportunidades_Presupuesto,
                Estado: Datos_Oportunidades_Estado,
                FechaCierre: Datos_Oportunidades_FechaCierre,
                Resultado: Datos_Oportunidades_Resultado,
                Causa: Datos_Oportunidades_Causa,
                Observaciones: Datos_Oportunidades_Observaciones,
                Contacto2: Datos_Oportunidades_Contacto2,
                TelContacto2: Datos_Oportunidades_TelContacto2,
                StrCrmParametro1: Datos_Oportunidades_StrCrmParametro1,
                StrCrmParametro2: Datos_Oportunidades_StrCrmParametro2,

            });

            var existe_opor = MaestroExiste_v2(AlmacenOportunidades, 'IdOportunidad', Datos_Oportunidades_IdOportunidad, 'Oportunidades');

            if (!existe_opor) {
                SrvOportunidades.Guardar(ObjOportunidades).then(function (data) {

                    data = data.Datos;
                    var NuevaOportunidades = [{
                        IdOportunidad: data.IdOportunidad,
                        Empresa: data.Empresa,
                        Nombre: data.Nombre,
                        Direccion: data.Direccion,
                        Telefono: data.Telefono,
                        StrCelular: data.StrCelular,
                        Email: data.Email,
                        Contacto: data.Contacto,
                        Cargo: data.Cargo,
                        Emailcontacto: data.Emailcontacto,
                        StrTercero: data.StrTercero,
                        Usuario: data.Usuario,
                        Interes: data.Interes,
                        Fecha: data.Fecha,
                        CierreEst: data.CierreEst,
                        PrActual: data.PrActual,
                        Satisfaccion: data.Satisfaccion,
                        Fuente: data.Fuente,
                        Vendedor: data.Vendedor,
                        Parametro1: data.Parametro1,
                        Parametro2: data.Parametro2,
                        PrCompetidor: data.PrCompetidor,
                        Presupuesto: data.Presupuesto,
                        Estado: data.Estado,
                        FechaCierre: data.FechaCierre,
                        Resultado: data.Resultado,
                        Causa: data.Causa,
                        Observaciones: data.Observaciones,
                        Contacto2: data.Contacto2,
                        TelContacto2: data.TelContacto2,
                        StrCrmParametro1: data.StrCrmParametro1,
                        StrCrmParametro2: data.StrCrmParametro2,

                    }];

                    LoadSwalConfirm('success', 'Notificación', 'Registro almacenado correctamente. <br /><br /> <b style="font-size: large;"> ¿Desea registrar una actividad? </b>', 'btn btn-success', 'Aceptar', 'btn btn-light', 'Cancelar', AceptaCrearAgenda, NuevaOportunidades, CancelaCrearAgenda, NuevaOportunidades);
                }, function (response) {
                    $('#Oportunidades_IdOportunidad').focus();
                });
            }
        }

        //Editar
        if (Proceso == "Editar") {

            var ObjOportunidades = ({
                IdOportunidad: Datos_Oportunidades_IdOportunidad,
                Nombre: Datos_Oportunidades_Nombre,
                Direccion: Datos_Oportunidades_Direccion,
                Telefono: Datos_Oportunidades_Telefono,
                StrCelular: Datos_Oportunidades_StrCelular,
                Email: Datos_Oportunidades_Email,
                Contacto: Datos_Oportunidades_Contacto,
                Cargo: Datos_Oportunidades_Cargo,
                Emailcontacto: Datos_Oportunidades_Emailcontacto,
                StrTercero: Datos_Oportunidades_StrTercero,
                Usuario: Datos_Oportunidades_Usuario,
                Interes: Datos_Oportunidades_Interes,
                Fecha: Datos_Oportunidades_Fecha,
                CierreEst: Datos_Oportunidades_CierreEst,
                PrActual: Datos_Oportunidades_PrActual,
                Satisfaccion: Datos_Oportunidades_Satisfaccion,
                Fuente: Datos_Oportunidades_Fuente,
                Vendedor: Datos_Oportunidades_Vendedor,
                Parametro1: Datos_Oportunidades_Parametro1,
                Parametro2: Datos_Oportunidades_Parametro2,
                PrCompetidor: Datos_Oportunidades_PrCompetidor,
                Presupuesto: Datos_Oportunidades_Presupuesto,
                Estado: Datos_Oportunidades_Estado,
                FechaCierre: Datos_Oportunidades_FechaCierre,
                Resultado: Datos_Oportunidades_Resultado,
                Causa: Datos_Oportunidades_Causa,
                Observaciones: Datos_Oportunidades_Observaciones,
                Contacto2: Datos_Oportunidades_Contacto2,
                TelContacto2: Datos_Oportunidades_TelContacto2,
                StrCrmParametro1: Datos_Oportunidades_StrCrmParametro1,
                StrCrmParametro2: Datos_Oportunidades_StrCrmParametro2,

            });

            SrvOportunidades.Editar(ObjOportunidades, CodigoOportunidadesGlobal).then(function (data) {
                pintarAgenda('');
                data = data.Datos;
                var OportunidadesActualizada = {
                    IdOportunidad: data.IdOportunidad,
                    Empresa: data.Empresa,
                    Nombre: data.Nombre,
                    Direccion: data.Direccion,
                    Telefono: data.Telefono,
                    StrCelular: data.StrCelular,
                    Email: data.Email,
                    Contacto: data.Contacto,
                    Cargo: data.Cargo,
                    Emailcontacto: data.Emailcontacto,
                    StrTercero: data.StrTercero,
                    Usuario: data.Usuario,
                    Interes: data.Interes,
                    Fecha: data.Fecha,
                    CierreEst: data.CierreEst,
                    PrActual: data.PrActual,
                    Satisfaccion: data.Satisfaccion,
                    Fuente: data.Fuente,
                    Vendedor: data.Vendedor,
                    Parametro1: data.Parametro1,
                    Parametro2: data.Parametro2,
                    PrCompetidor: data.PrCompetidor,
                    Presupuesto: data.Presupuesto,
                    Estado: data.Estado,
                    FechaCierre: data.FechaCierre,
                    Resultado: data.Resultado,
                    Causa: data.Causa,
                    Observaciones: data.Observaciones,
                    Contacto2: data.Contacto2,
                    TelContacto2: data.TelContacto2,
                    StrCrmParametro1: data.StrCrmParametro1,
                    StrCrmParametro2: data.StrCrmParametro2,

                };

                //Si solo cambio datos de la Oportunidades, entonces solo hacemos update
                AlmacenOportunidades.push([{
                    type: "update",
                    key: CodigoOportunidadesGlobal,
                    data: OportunidadesActualizada
                }]);

                CodigoOportunidadesGlobal = data.IdOportunidad;
                limpiarOportunidades();
                FocoRegistro(data.IdOportunidad);
                //$("#gridOportunidades").dxDataGrid("instance").refresh();
                //$("#gridOportunidades").dxDataGrid("instance").focus();

                //LoadSwalBasic('success', 'Notificación', 'Registro actualizado correctamente.', 'btn btn-success', 'Aceptar');
                DevExpress.ui.notify("Registro actualizado correctamente.", 'success', 3000);

                OportunidadesIrAConsulta();
            }, function (response) {
                $('#Oportunidades_IdOportunidad').focus();
            });
        }

    }

    function AceptaCrearAgenda(NuevaOportunidades) {

        $("#gridOportunidades").dxDataGrid("instance").refresh();
        $rootScope.editarOportunidades(NuevaOportunidades[0]);

        CodigoOportunidadesGlobal = NuevaOportunidades[0].IdOportunidad;
        $rootScope.cargarOportunidades(NuevaOportunidades);
        FocoRegistro(NuevaOportunidades[0].IdOportunidad);

        $("#Oportunidades_Tabs_General_link").removeClass("active");

        $("#Oportunidades_Tabs_Interes_link").removeClass("active");

        $("#Oportunidades_Tabs_Citas_link").show();
        $("#Oportunidades_Tabs_Citas_link").addClass("active");
        $("#Oportunidades_Tabs_Citas_link").click();

        //pintarAgenda('');

    }

    function CancelaCrearAgenda(NuevaOportunidades) {

        //CodigoOportunidadesGlobal = NuevaOportunidades[0].IdOportunidad;
        //$rootScope.cargarOportunidades(NuevaOportunidades);
        //FocoRegistro(NuevaOportunidades[0].IdOportunidad);

        $("#gridOportunidades").dxDataGrid("instance").refresh();
        $("#gridOportunidades").dxDataGrid("instance").focus();

        OportunidadesIrAConsulta();
    }

    function FocoRegistro(registro) {
        setTimeout(function () {
            $("#gridOportunidades").dxDataGrid({ focusedRowKey: registro });
        }, 500);
    }

    //Nuevo
    $rootScope.nuevaOportunidades = function () {
        // Limpiar formulario
        limpiarOportunidades();

        Proceso = "Nuevo";

        $('input[accesskey="Oportunidades_IdOportunidad"]').attr('id', 'Oportunidades_IdOportunidad');
        $('#Oportunidades_IdOportunidad').focus();

        $("#Oportunidades_Tabs_General_link").addClass("active");
        $("#Oportunidades_Tabs_General_link").click();

        $("#Oportunidades_Tabs_Interes_link").removeClass("active");

        $("#Oportunidades_Tabs_Citas_link").hide();
        $("#Oportunidades_Tabs_Citas_link").removeClass("active");

    }

    //Editar
    $rootScope.editarOportunidades = function (data) {

        $("#Oportunidades_Tabs_General_link").addClass("active");
        $("#Oportunidades_Tabs_General_link").click();

        $("#Oportunidades_Tabs_Interes_link").removeClass("active");

        $("#Oportunidades_Tabs_Citas_link").show();
        $("#Oportunidades_Tabs_Citas_link").removeClass("active");
        $('#Oportunidades_Tabs_Citas_link').one('click', function () {
            CargarGridCitas(data.IdOportunidad);
        });

        CodigoOportunidadesGlobal = data.IdOportunidad;
        Set_Oportunidades_IdOportunidad(data.IdOportunidad, true);
        Set_Oportunidades_Empresa(data.Empresa, true);
        Set_Oportunidades_Nombre(data.Nombre, false);
        Set_Oportunidades_Direccion(data.Direccion, false);
        Set_Oportunidades_Telefono(data.Telefono, false);
        Set_Oportunidades_StrCelular(data.StrCelular, false);
        Set_Oportunidades_Email(data.Email, false);
        Set_Oportunidades_Contacto(data.Contacto, false);
        Set_Oportunidades_Cargo(data.Cargo, false);
        Set_Oportunidades_Emailcontacto(data.Emailcontacto, false);
        Set_Oportunidades_StrTercero(data.StrTercero, false);
        Set_Oportunidades_Usuario(data.Usuario, bloquear_usuario);
        Set_Oportunidades_Interes(data.Interes, false);
        Set_Oportunidades_Fecha(data.Fecha, false);
        Set_Oportunidades_CierreEst(data.CierreEst, false);
        Set_Oportunidades_PrActual(data.PrActual, false);
        Set_Oportunidades_Satisfaccion(data.Satisfaccion, false);
        Set_Oportunidades_Fuente(data.Fuente, false);
        Set_Oportunidades_Vendedor(data.Vendedor, false);
        Set_Oportunidades_Parametro1(data.Parametro1, false);
        Set_Oportunidades_Parametro2(data.Parametro2, false);
        Set_Oportunidades_PrCompetidor(data.PrCompetidor, false);
        Set_Oportunidades_Presupuesto(data.Presupuesto, false);
        Set_Oportunidades_Estado(data.Estado, false);
        Set_Oportunidades_FechaCierre(data.FechaCierre, false);
        Set_Oportunidades_Resultado(data.Resultado, false);
        Set_Oportunidades_Causa(data.Causa, false);
        Set_Oportunidades_Observaciones(data.Observaciones, false);
        Set_Oportunidades_Contacto2(data.Contacto2, false);
        Set_Oportunidades_TelContacto2(data.TelContacto2, false);
        Set_Oportunidades_StrCrmParametro1(data.StrCrmParametro1, false);
        Set_Oportunidades_StrCrmParametro2(data.StrCrmParametro2, false);


        Proceso = "Editar";

        $('input[accesskey="Oportunidades_Nombre"]').attr('id', 'Oportunidades_Nombre');
        $('#Oportunidades_Nombre').focus();

    }

    // Función para limpiar el formulario de Oportunidades
    limpiarOportunidades = function () {
        //AGREGAR EL PARAMETRO FALSE SI SE DESEA DESBLOQUEAR
        Set_Oportunidades_IdOportunidad('', false);
        Set_Oportunidades_Empresa('', false);
        Set_Oportunidades_Nombre('', false);
        Set_Oportunidades_Direccion('', false);
        Set_Oportunidades_Telefono('', false);
        Set_Oportunidades_StrCelular('', false);
        Set_Oportunidades_Email('', false);
        Set_Oportunidades_Contacto('', false);
        Set_Oportunidades_Cargo('0', false);
        Set_Oportunidades_Emailcontacto('', false);
        Set_Oportunidades_StrTercero('', false);
        Set_Oportunidades_Usuario(Usuario_Actual, bloquear_usuario);
        Set_Oportunidades_Interes('', false);
        Set_Oportunidades_Fecha('', false);
        Set_Oportunidades_CierreEst('', false);
        Set_Oportunidades_PrActual('0', false);
        Set_Oportunidades_Satisfaccion(0, false);
        Set_Oportunidades_Fuente('0', false);
        Set_Oportunidades_Vendedor('0', false);
        Set_Oportunidades_Parametro1('0', false);
        Set_Oportunidades_Parametro2('0', false);
        Set_Oportunidades_PrCompetidor('0', false);
        Set_Oportunidades_Presupuesto(0, false);
        Set_Oportunidades_Estado('0', false);
        Set_Oportunidades_FechaCierre('', false);
        Set_Oportunidades_Resultado('0', false);
        Set_Oportunidades_Causa('0', false);
        Set_Oportunidades_Observaciones('', false);
        Set_Oportunidades_Contacto2('', false);
        Set_Oportunidades_TelContacto2('', false);
        Set_Oportunidades_StrCrmParametro1('0', false);
        Set_Oportunidades_StrCrmParametro2('0', false);


        Proceso = "Nuevo";
        $('.validation-summary-errors').remove();
    }

    $("#BtnCancelarOportunidades").dxButton({
        tabIndex: codpermiso_Oportunidades + 33,
        icon: "close",
        text: "Cerrar",
        type: "normal",
        onClick: function (e) {
            pintarAgenda('');
            OportunidadesIrAConsulta();
        }
    });

    document.addEventListener('keyup', function (evt) {
        //Validamos tecla F2 para actualizar
        if (evt.key == 'F2' && Editar == "visibility") {
            //Validamos si la clave primaria del maestro esta llena
            if (CodigoOportunidadesGlobal != undefined && CodigoOportunidadesGlobal != "") {
                AlmacenOportunidades.byKey(CodigoOportunidadesGlobal).done(function (data) {
                    OportunidadesIrAGestion();
                    $rootScope.editarOportunidades(data);
                }).fail(function (error) {
                    console.log(error);
                });
            }
        }
    });
});

// Funciones para asignar valores a los campos
function Set_Oportunidades_IdOportunidad(IdOportunidad_Oportunidades, deshabilitado) {
    $('#txtOportunidades_IdOportunidad').dxTextBox({ value: IdOportunidad_Oportunidades, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Oportunidades_Empresa(Empresa_Oportunidades, deshabilitado) {
    $('#txtOportunidades_Empresa').dxTextBox({ value: Empresa_Oportunidades, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Oportunidades_Nombre(Nombre_Oportunidades, deshabilitado) {
    $('#txtOportunidades_Nombre').dxTextBox({ value: Nombre_Oportunidades, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Oportunidades_Direccion(Direccion_Oportunidades, deshabilitado) {
    $('#txtOportunidades_Direccion').dxTextBox({ value: Direccion_Oportunidades, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Oportunidades_Telefono(Telefono_Oportunidades, deshabilitado) {
    $('#txtOportunidades_Telefono').dxTextBox({ value: Telefono_Oportunidades, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Oportunidades_StrCelular(StrCelular_Oportunidades, deshabilitado) {
    $('#txtOportunidades_StrCelular').dxTextBox({ value: StrCelular_Oportunidades, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Oportunidades_Email(Email_Oportunidades, deshabilitado) {
    $('#txtOportunidades_Email').dxTextBox({ value: Email_Oportunidades, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Oportunidades_Contacto(Contacto_Oportunidades, deshabilitado) {
    $('#txtOportunidades_Contacto').dxTextBox({ value: Contacto_Oportunidades, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Oportunidades_Cargo(Cargo_Oportunidades, deshabilitado) {
    $('#txtOportunidades_Cargo').dxLookup({ value: Cargo_Oportunidades, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Oportunidades_Emailcontacto(Emailcontacto_Oportunidades, deshabilitado) {
    $('#txtOportunidades_Emailcontacto').dxTextBox({ value: Emailcontacto_Oportunidades, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Oportunidades_StrTercero(StrTercero_Oportunidades, deshabilitado) {
    $('#txtOportunidades_StrTercero').dxTextBox({ value: StrTercero_Oportunidades, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Oportunidades_Usuario(Usuario_Oportunidades, deshabilitado) {
    $('#txtOportunidades_Usuario').dxLookup({ value: Usuario_Oportunidades, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Oportunidades_Interes(Interes_Oportunidades, deshabilitado) {
    $('#txtOportunidades_Interes').dxTextBox({ value: Interes_Oportunidades, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Oportunidades_Fecha(Fecha_Oportunidades, deshabilitado) {
    $('#txtOportunidades_Fecha').dxDateBox({ value: Fecha_Oportunidades, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Oportunidades_CierreEst(CierreEst_Oportunidades, deshabilitado) {
    $('#txtOportunidades_CierreEst').dxDateBox({ value: CierreEst_Oportunidades, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Oportunidades_PrActual(PrActual_Oportunidades, deshabilitado) {
    $('#txtOportunidades_PrActual').dxLookup({ value: PrActual_Oportunidades, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Oportunidades_Satisfaccion(Satisfaccion_Oportunidades, deshabilitado) {
    $('#txtOportunidades_Satisfaccion').dxSlider({ value: Satisfaccion_Oportunidades, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Oportunidades_Fuente(Fuente_Oportunidades, deshabilitado) {
    $('#txtOportunidades_Fuente').dxLookup({ value: Fuente_Oportunidades, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Oportunidades_Vendedor(Vendedor_Oportunidades, deshabilitado) {
    $('#txtOportunidades_Vendedor').dxLookup({ value: Vendedor_Oportunidades, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Oportunidades_Parametro1(Parametro1_Oportunidades, deshabilitado) {
    $('#txtOportunidades_Parametro1').dxLookup({ value: Parametro1_Oportunidades, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Oportunidades_Parametro2(Parametro2_Oportunidades, deshabilitado) {
    $('#txtOportunidades_Parametro2').dxLookup({ value: Parametro2_Oportunidades, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Oportunidades_PrCompetidor(PrCompetidor_Oportunidades, deshabilitado) {
    $('#txtOportunidades_PrCompetidor').dxLookup({ value: PrCompetidor_Oportunidades, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Oportunidades_Presupuesto(Presupuesto_Oportunidades, deshabilitado) {
    $('#txtOportunidades_Presupuesto').dxNumberBox({ value: Presupuesto_Oportunidades, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Oportunidades_Estado(Estado_Oportunidades, deshabilitado) {
    $('#txtOportunidades_Estado').dxLookup({ value: Estado_Oportunidades, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Oportunidades_FechaCierre(FechaCierre_Oportunidades, deshabilitado) {
    $('#txtOportunidades_FechaCierre').dxDateBox({ value: FechaCierre_Oportunidades, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Oportunidades_Resultado(Resultado_Oportunidades, deshabilitado) {
    $('#txtOportunidades_Resultado').dxLookup({ value: Resultado_Oportunidades, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Oportunidades_Causa(Causa_Oportunidades, deshabilitado) {
    $('#txtOportunidades_Causa').dxLookup({ value: Causa_Oportunidades, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Oportunidades_Observaciones(Observaciones_Oportunidades, deshabilitado) {
    $('#txtOportunidades_Observaciones').dxTextArea({ value: Observaciones_Oportunidades, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Oportunidades_Contacto2(Contacto2_Oportunidades, deshabilitado) {
    $('#txtOportunidades_Contacto2').dxTextBox({ value: Contacto2_Oportunidades, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Oportunidades_TelContacto2(TelContacto2_Oportunidades, deshabilitado) {
    $('#txtOportunidades_TelContacto2').dxTextBox({ value: TelContacto2_Oportunidades, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Oportunidades_StrCrmParametro1(StrCrmParametro1_Oportunidades, deshabilitado) {
    $('#txtOportunidades_StrCrmParametro1').dxLookup({ value: StrCrmParametro1_Oportunidades, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Oportunidades_StrCrmParametro2(StrCrmParametro2_Oportunidades, deshabilitado) {
    $('#txtOportunidades_StrCrmParametro2').dxLookup({ value: StrCrmParametro2_Oportunidades, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}



// Mostrar lista de Oportunidades
function OportunidadesIrAConsulta() {
    $("#PnlGridOportunidades").show();
    $("#PnlGestionOportunidades").hide();
}

// Mostrar formulario de gestión de Oportunidades
function OportunidadesIrAGestion() {
    $("#PnlGridOportunidades").hide();
    $("#PnlGestionOportunidades").show();
}




