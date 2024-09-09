var Agregar = false;
var Editar = false;
var Eliminar = false;

Bancos_Storage = [];
AlmacenBancos = new DevExpress.data.ArrayStore({
    key: "StrIdUnidad",

    data: Bancos_Storage
});


var CodigoBancosGlobal;
Datos_Bancos_StrIdBanco = "",
Datos_Bancos_StrDescripcion = "",
Datos_Bancos_StrCuentaNIIF = "",
Datos_Bancos_StrCuentaPCGA = "",
Datos_Bancos_StrNumCuenta = "",
Datos_Bancos_IntTipoCuenta = 0,
Datos_Bancos_StrCCosto = "",
Datos_Bancos_IntConsecutivo = 0;
Datos_Bancos_IntIncrementa = 0,
Datos_Bancos_IntConsElectronica = 0,
Datos_Bancos_StrEntidad = "",
Datos_Bancos_IntAch = "",
Datos_Bancos_StrTercero = "",
Datos_Bancos_IdSeguridad = "";

//Controlador de Consulta de Grid
app.controller('ConsultaBancosController', function ConsultaBancosController($scope, $rootScope, $location, SrvBancos, SrvComboTabla, SrvDatosFijos, SrvEntidadesFinancieras) {

    var lista_entidades;

    SrvEntidadesFinancieras.ObtenerSinPermiso().then(function (Datos) {
        lista_entidades = Datos;
        ObtenerBancos();
    });

    function ObtenerBancos() {
        Bancos_Storage = [];

        SrvBancos.Obtener().then(function (response) {

            Eliminar = response.Eliminar;
            Agregar = response.Ingresar;
            Editar = response.Editar
            AlmacenBancos = new DevExpress.data.ArrayStore({
                key: "StrIdBanco",
                data: response.Datos,
                onPush: function (changes) {
                    $("#gridBancos").dxDataGrid("instance").refresh();
                },
            });

            //Cargar Grid gridBancos
            $("#gridBancos").dxDataGrid({
                dataSource: {
                    store: AlmacenBancos,
                    reshapeOnPush: true,
                    pushAggregationTimeout: 100,
                },
                "export": {
                    enabled: true,
                    fileName: "Bancos",
                    id: "BtnExportar",
                    allowExportSelectedData: false, texts: { exportAll: "Exportar a Excel" }
                },
                rowAlternationEnabled: true,
                showRowLines: true,
                showColumnLines: true,
                showBorders: true,
                focusedRowEnabled: true,
                key: ["StrIdBanco"],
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
                    $("#gridBancos").dxDataGrid({
                        onToolbarPreparing: function (e) {
                            e.toolbarOptions.items.unshift({
                                location: "after",
                                widget: "dxButton",
                                options: {
                                    icon: "refresh", elementAttr: { title: "Actualizar" },
                                    onClick: function () {
                                        ObtenerBancos();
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
                                            BancosIrAGestion();
                                            $rootScope.nuevoBancos();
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
                                ObtenerBancos();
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
                                BancosIrAGestion();
                                $rootscope.nuevoBancos();
                            }
                        }
                    })
                },
                onFocusedRowChanged: function (e) {
                    try {
                        CodigoBancosGlobal = e.row.key;
                    } catch (e) {
                        $("#gridBancos").dxDataGrid("instance").refresh();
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
                                            BancosIrAGestion();
                                            var data = {
                                                StrIdBanco: options.data.StrIdBanco,
                                                StrDescripcion: options.data.StrDescripcion,
                                                IntConsecutivo: options.data.IntConsecutivo,
                                                IntIncrementa: options.data.IntIncrementa,
                                                StrCuentaPCGA: options.data.StrCuentaPCGA,
                                                StrCuentaNIIF: options.data.StrCuentaNIIF,
                                                StrNumCuenta: options.data.StrNumCuenta,
                                                IntTipoCuenta: options.data.IntTipoCuenta,
                                                StrEntidad: options.data.StrEntidad,
                                                StrTercero: options.data.StrTercero,
                                                IntConsElectronica: options.data.IntConsElectronica,
                                                StrCCosto: options.data.StrCCosto,
                                                IntAch: options.data.IntAch,
                                            };
                                            $rootScope.editarBancos(data, true);
                                        }
                                    }).removeClass("dx-button dx-button-normal dx-widget")
                            )
                            .append(
                                $("<a style='display: inline-block; scale: 1.2; padding: 0px 10px 0px 0px; text-decoration: none;  margin-right:10px; visibility:" + Editar + " '  title='Editar' class='dx-link dx-link-edit dx-icon-edit' ></a>&nbsp;&nbsp; ").dxButton({
                                    elementAttr: { title: "Editar" },
                                    onClick: function () {
                                        BancosIrAGestion();
                                        var data =
                                        {
                                            StrIdBanco: options.data.StrIdBanco,
                                            StrDescripcion: options.data.StrDescripcion,
                                            IntConsecutivo: options.data.IntConsecutivo,
                                            IntIncrementa: options.data.IntIncrementa,
                                            StrCuentaPCGA: options.data.StrCuentaPCGA,
                                            StrCuentaNIIF: options.data.StrCuentaNIIF,
                                            StrNumCuenta: options.data.StrNumCuenta,
                                            IntTipoCuenta: options.data.IntTipoCuenta,
                                            StrEntidad: options.data.StrEntidad,
                                            StrTercero: options.data.StrTercero,
                                            IntConsElectronica: options.data.IntConsElectronica,
                                            StrCCosto: options.data.StrCCosto,
                                            IntAch: options.data.IntAch,
                                            IdSeguridad: options.data.IdSeguridad
                                        };
                                        $rootScope.editarBancos(data);
                                    }
                                }).removeClass("dx-button dx-button-normal dx-widget")
                        )
                        .append(
                                $("<a style='color:red; scale: 1.2; display: inline-block; text-decoration: none; visibility:" + Eliminar + "' class='dx-link dx-link-delete dx-icon-trash'></a>&nbsp;&nbsp;").dxButton({
                                    elementAttr: { title: "Eliminar" },
                                    onClick: function () {
                                        LoadSwalConfirm('error', 'Eliminar', '¿Desea eliminar el registro ' + options.data.StrIdBanco + '?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.EliminarBancos, options.data.StrIdBanco);
                                    }
                                }).removeClass("dx-button dx-button-normal dx-widget")
                        ).append($("")).appendTo(container);
                    }
                }, {
                    caption: "Código",
                    dataField: "StrIdBanco",
                    dataType: "string",
                }, {
                    caption: "Descripción",
                    dataField: "StrDescripcion",
                    dataType: "string"
                }, {

                    caption: "Consecutivo",
                    dataField: "IntConsecutivo",
                    dataType: "int"
                }, {

                    caption: "Cuenta PCGA",
                    dataField: "StrCuentaPCGA",
                }, {

                    caption: "Cuenta NIFF",
                    dataField: "StrCuentaNIIF",

                }, {

                    caption: "Tipo de Cuenta",
                    dataField: "IntTipoCuenta",
                    dataType: "Int",
                    lookup: {
                        dataSource: listaTiposB,
                        valueExpr: 'ID',
                        displayExpr: 'ID'
                    }
                }, {
                    caption: "Entidad Financiera",
                    dataField: "StrEntidad",
                    dataType: "string",
                    lookup: {
                        dataSource: lista_entidades,
                        displayExpr: "Descripcion",
                        valueExpr: "Codigo"
                    }
                }
                ]
            });
        });
    }

    function CargarBancos(data) {
        if (data != "") {
            data.forEach(function (d) {
                Documentos = d;
                AlmacenBancos.push([{ type: "insert", data: Documentos }]);
            });
        }
    }

    $scope.CodigoBancos;
    //Consultar Bancos
    $rootScope.consultarBancos = function (data) {
        Bancos = data;
        $rootScope.cargarBancos(Bancos);
        $("#gridBancos").dxDataGrid({
            dataSource: {
                store: AlmacenBancos,
                reshapeOnPush: true
            }
        });
        $("#gridBancos").dxDataGrid("instance").refresh();

    }
    //Eliminar Bancos
    $rootScope.EliminarBancos = function (Bancos) {
        SrvBancos.Eliminar(Bancos).then(function (dato) {
            AlmacenBancos.push([{
                type: "remove",
                key: Bancos
            }]);
            DevExpress.ui.notify("Registro eliminado con éxito", 'success', 3000);
        });
    }

    //Boton actualizar
    $("#BtnActualizarBanco").dxButton({
        icon: "refresh", elementAttr: { title: "Actualizar" },
        onClick: function (e) {
            ObtenerBancos();
        }
    });

    //Carga los Datos al array
    $rootScope.cargarBancos = function (data) {
        if (data != "") {
            data.forEach(function (d) {
                Bancos_Storage = d;
                AlmacenBancos.push([{ type: "insert", data: Bancos_Storage }]);
            });
        }
    }

});

//Controlador de gestión del banco
app.controller('GestionBancosController', function GestionBancosController($scope, $rootScope, $location, SrvBancos, SrvComboTabla, SrvListaGenerica, SrvDatosFijos, SrvEntidadesFinancieras) {

    var ValidarGestionBancos = "ValidarGestionBancos";
    $("#summary_Bancos").dxValidationSummary({ validationGroup: ValidarGestionBancos });


    /*Campos del maestro con sus validaciones*/
    // Código
    $("#txtBancos_Codigo").dxTextBox({
        tabIndex: 1014900,
        label: "Código",
        accessKey: "StrIdBanco",
        onValueChanged: function (data) {
            Datos_Bancos_StrIdBanco = data.value;

            // Validar campo vacío
            if (Datos_Bancos_StrIdBanco == '' || Datos_Bancos_StrIdBanco == null || Datos_Bancos_StrIdBanco.length > 50) {
                $('#txtBancos_Codigo').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionBancos,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Debe Indicar el código del banco.'
                    },
                    {
                        type: 'stringLength',
                        max: 50,
                        min: 1,
                        message: 'El código del banco no puede ser mayor a 50 caracteres.'
                    }
                    ]
                });
            }
        },
        //onFocusOut: function (data) {
        //    if (Proceso == "Nuevo") {
        //        MaestroExiste(AlmacenBancos, "StrIdBanco", "StrDescripcion", data.component._changedValue);
        //    }
        //}
    }).dxValidator({
        validationGroup: ValidarGestionBancos,
        validationRules: [{
            type: "required",
            message: "Debe Indicar el código del banco."
        }, {
            type: "stringLength",
            max: 50,
            min: 1,
            message: "El código del banco no puede ser mayor a 50 caracteres."
        }]
    });

    // Descripción
    $("#txtBancos_Descripcion").dxTextBox({
        tabIndex: 1014901,
        label: "Descripción",
        name: "controlDescripcion",
        onValueChanged: function (data) {
            Datos_Bancos_StrDescripcion = data.value;

            // Validar campo vacío
            if (Datos_Bancos_StrDescripcion == '' || Datos_Bancos_StrDescripcion == null || Datos_Bancos_StrDescripcion.length > 50) {
                $('#txtBancos_Descripcion').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionBancos,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Debe Indicar la descripción del banco.'
                    },
                    {
                        type: 'stringLength',
                        max: 50,
                        min: 1,
                        message: 'La descripción del banco no puede ser mayor a 50 caracteres.'
                    }
                    ]
                });
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionBancos,
        validationRules: [
            {
                type: 'required',
                message: 'Debe Indicar la descripción del banco.'
            },
            {
                type: "stringLength",
                max: 50,
                min: 1,
                message: "La descripción del banco no puede ser mayor a 50 caracteres."
            }]
    });

    /////////////// Bancos //////////////////
    // Consecutivo
    $("#txtBancos_Consecutivo").dxNumberBox({
        tabIndex: 1014902,
        name: "Consecutivo",
        label: "Consecutivo",
        onValueChanged: function (data) {
            Datos_Bancos_IntConsecutivo = data.value;
        }
    }).dxValidator({
        validationGroup: ValidarGestionBancos,
        validationRules: [{
            type: "stringLength",
            max: 50,
            min: 0,
            message: "El consecutivo del banco no puede ser mayor a 50 caracteres"
        }]
    });

    // Autoincremento
    $("#txtBancos_AutoIncremento").dxCheckBox({
        tabIndex: 1014903,
        text: 'AutoIncremento',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;
            Datos_Bancos_IntIncrementa = data.value;
        }
    });

    CargarListaLookup("/api/PlanContable/ConsultarPCGANew?cuenta_movimiento=true&valida_permiso=false", "txtMaestroBancos_CuentaPCGA", "", "IdCuenta", "Descripcion");
    $("#txtMaestroBancos_CuentaPCGA").dxLookup({
        tabIndex: 1014904,
        label: "Cuenta PCGA",
        accessKey: "txtMaestroBancos_CuentaPCGA",
        placeholder: '',
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (data) {
            Datos_Bancos_StrCuentaPCGA = data.value;

            //Validar campo vacio
            if (Datos_Bancos_StrCuentaPCGA == '' || Datos_Bancos_StrCuentaPCGA == null || Datos_Bancos_StrCuentaPCGA.length > 50) {
                $('#txtMaestroBancos_CuentaPCGA').dxLookup({}).dxValidator({
                    validationGroup: ValidarGestionBancos,
                    validationRules: [{
                        type: "stringLength",
                        max: 50,
                        min: 1,
                        message: "Cuenta PCGA permite máximo 50 caracteres."
                    }]
                });
            }
        },
        onClosed: function (data) {
            envia_foco_al_siguiente_campo(1014904);
        },
    }).dxValidator({
        validationGroup: ValidarGestionBancos,
        validationRules: [{
            type: "required",
            message: "Cuenta PCGA requerida."
        },
        {
            type: "stringLength",
            max: 50,
            min: 1,
            message: "Cuenta PCGA permite máximo 50 caracteres."
        }]
    });

    CargarListaLookup("/api/PlanContable/ConsultarNIIFNew?cuenta_movimiento=true&valida_permiso=false", "txtMaestroBancos_CuentaNIIF", "", "IdCuenta", "Descripcion");
    $("#txtMaestroBancos_CuentaNIIF").dxLookup({
        tabIndex: 1014905,
        label: "Cuenta NIIF",
        accessKey: "txtMaestroBancos_CuentaNIIF",
        placeholder: '',
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (data) {
            Datos_Bancos_StrCuentaNIIF = data.value;

            //Validar campo vacio
            if (Datos_Bancos_StrCuentaNIIF == '' || Datos_Bancos_StrCuentaNIIF == null || Datos_Bancos_StrCuentaNIIF.length > 50) {
                $('#txtMaestroBancos_CuentaNIIF').dxLookup({}).dxValidator({
                    validationGroup: ValidarGestionBancos,
                    validationRules: [{
                        type: "stringLength",
                        max: 50,
                        min: 1,
                        message: "Cuenta NIIF permite máximo 50 caracteres."
                    }]
                });
            }
        },
        onClosed: function (data) {
            envia_foco_al_siguiente_campo(1014905);
        },
    }).dxValidator({
        validationGroup: ValidarGestionBancos,
        validationRules: [{
            type: "required",
            message: "Cuenta NIIF requerida."
        },
                    {
                        type: "stringLength",
                        max: 50,
                        min: 1,
                        message: "Cuenta NIIF permite máximo 50 caracteres."
                    }]
    });

    CargarListaLookup("", "txtBancos_Tipo", "", "ID", "Descripcion");
    $('#txtBancos_Tipo').dxLookup({
        dropDownOptions: {
            showTitle: false,
        },
        items: listaTiposB,
        placeholder: '[Vacío]',
        valueExpr: 'ID',
        displayExpr: 'Descripcion',
        tabIndex: 1014906,
        label: "Tipo de Cuenta",
        accessKey: 'txtBancos_Tipo',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Bancos_IntTipoCuenta = data.value;
            // Validar campo vacío
            if (Datos_Bancos_IntTipoCuenta == '' || Datos_Bancos_IntTipoCuenta == null) {
                $('#txtBancos_Tipo').dxLookup({}).dxValidator({
                    validationGroup: ValidarGestionBancos
                });
            }
        },
        onClosed: function (data) {
            envia_foco_al_siguiente_campo(1014906);
        },
    }).dxValidator({
        validationGroup: ValidarGestionBancos
    });

    // Número Cuenta
    $("#txtBancos_NroCuenta").dxNumberBox({
        tabIndex: 1014907,
        label: "Número Cuenta",
        name: "Número Cuenta",
        onValueChanged: function (data) {
            Datos_Bancos_StrNumCuenta = data.value;
        }
    }).dxValidator({
        validationGroup: ValidarGestionBancos,
        validationRules: [{
            type: "stringLength",
            max: 50,
            min: 0,
            message: "El número de cuenta no puede ser mayor a 50 caracteres"
        }]
    });

    CargarListaLookup("api/EntidadesFinancieras/ConsultarNew?cuenta_movimiento=true&valida_permiso=false", "txtMaestroBancos_EntidadFin", "", "StrIdEntidad", "StrDescripcion");
    $("#txtMaestroBancos_EntidadFin").dxLookup({
        tabIndex: 1014908,
        label: "Entidad Financiera",
        accessKey: "txtMaestroBancos_EntidadFin",
        placeholder: '',
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (data) {
            Datos_Bancos_StrEntidad = data.value;

            //Validar campo vacio
            if (Datos_Bancos_StrEntidad == '' || Datos_Bancos_StrEntidad == null || Datos_Bancos_StrEntidad.length > 50) {
                $('#txtMaestroBancos_EntidadFin').dxLookup({}).dxValidator({
                    validationGroup: ValidarGestionBancos,
                    validationRules: [{
                        type: "stringLength",
                        max: 50,
                        min: 0,
                        message: "La entidad financiera no puede ser mayor a 50 caracteres"
                    }]
                });
            }
        },
        onClosed: function (data) {
            envia_foco_al_siguiente_campo(1014908);
        },
    }).dxValidator({
        validationGroup: ValidarGestionBancos,
        validationRules: [{
            type: "stringLength",
            max: 50,
            min: 0,
            message: "La entidad financiera no puede ser mayor a 50 caracteres"
        }]
    });

    CargarListaLookup("api/Terceros/Obtener?cuenta_movimiento=true&valida_permiso=false", "txtMaestroBancos_Tercero", "", "StrIdTercero", "StrNombre");
    $("#txtMaestroBancos_Tercero").dxLookup({
        tabIndex: 1014909,
        label: "Tercero",
        accessKey: "txtMaestroBancos_Tercero",
        placeholder: '',
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (data) {
            Datos_Bancos_StrTercero = data.value;

            //Validar campo vacio
            if (Datos_Bancos_StrTercero == '' || Datos_Bancos_StrTercero == null || Datos_Bancos_StrTercero.length > 50) {
                $('#txtMaestroBancos_Tercero').dxLookup({}).dxValidator({
                    validationGroup: ValidarGestionBancos,
                    validationRules: [{
                        type: "stringLength",
                        max: 50,
                        min: 0,
                        message: "El tercero no puede ser mayor a 50 caracteres"
                    }]
                });
            }
        },
        onClosed: function (data) {
            envia_foco_al_siguiente_campo(1014909);
        },
    }).dxValidator({
        validationGroup: ValidarGestionBancos,
        validationRules: [{
            type: "stringLength",
            max: 50,
            min: 0,
            message: "El tercero no puede ser mayor a 50 caracteres"
        }]
    });

    CargarListaLookup("", "txtBancos_Formato", "", "ID", "Descripcion");
    $('#txtBancos_Formato').dxLookup({
        dropDownOptions: {
            showTitle: false,
        },
        items: listaFormatosB,
        placeholder: '[Vacío]',
        valueExpr: 'ID',
        displayExpr: 'Descripcion',
        tabIndex: 1014910,
        label: "Formato",
        accessKey: 'txtBancos_Formato',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Bancos_IntConsElectronica = data.value;
            // Validar campo vacío
            if (Datos_Bancos_IntConsElectronica == '' || Datos_Bancos_IntConsElectronica == null) {
                $('#txtBancos_Formato').dxLookup({}).dxValidator({
                    validationGroup: ValidarGestionBancos
                });
            }
        },
        onClosed: function (data) {
            envia_foco_al_siguiente_campo(1014910);
        },
    }).dxValidator({
        validationGroup: ValidarGestionBancos
    });

    CargarListaLookup("api/CentrosCostos/ObtenerLista?cuenta_movimiento=true&valida_permiso=false", "txtMaestroBancos_CCosto", "", "StrIdCCosto", "StrDescripcion");
    $("#txtMaestroBancos_CCosto").dxLookup({
        tabIndex: 1014911,
        label: "Centro de costo",
        accessKey: "txtMaestroBancos_CCosto",
        placeholder: '',
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (data) {
            Datos_Bancos_StrCCosto = data.value;

            //Validar campo vacio
            if (Datos_Bancos_StrCCosto == '' || Datos_Bancos_StrCCosto == null || Datos_Bancos_StrCCosto.length > 50) {
                $('#txtMaestroBancos_CCosto').dxLookup({}).dxValidator({
                    validationGroup: ValidarGestionBancos,
                    validationRules: [{
                        type: "stringLength",
                        max: 50,
                        min: 0,
                        message: "El centro de costo no puede ser mayor a 50 caracteres"
                    }]
                });
            }
        },
        onClosed: function (data) {
            envia_foco_al_siguiente_campo(1014911);
        },
    }).dxValidator({
        validationGroup: ValidarGestionBancos,
        validationRules: [{
            type: "stringLength",
            max: 50,
            min: 0,
            message: "El centro de costo no puede ser mayor a 50 caracteres"
        }]
    });

    //// RED
    $("#txtBancos_Red").dxRadioGroup({
        tabIndex: 1014912,
        items: datos_bancos_IntAch,
        layout: "vertical",
        displayExpr: "Descripcion",
        valueExpr: "Codigo",
        onValueChanged: function (data) {
            Datos_Bancos_IntAch = data.value;
        },
        onContentReady: function (e) {
            $('#txtBancos_Red').keydown(function (data) {
                if (data.keyCode == 13 || data.keyCode == 113) {
                    $("#BtnActualizarBanco").focus();
                }
            });
        }
    });

    //Botón guardar
    $("#BtnActualizarBanco").dxButton({
        tabIndex: 1014913,
        icon: 'save',
        text: "Guardar",
        type: "default",
        validationGroup: ValidarGestionBancos,
        onClick: function (e) {

            // Validar campo vacío
            if (Datos_Bancos_StrIdBanco == '' || Datos_Bancos_StrIdBanco == null || Datos_Bancos_StrIdBanco.length > 50) {
                $('#txtBancos_Codigo').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionBancos,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Debe Indicar el código del banco.'
                    },
                    {
                        type: 'stringLength',
                        max: 50,
                        min: 1,
                        message: 'El código del banco no puede ser mayor a 50 caracteres.'
                    }
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_Bancos_StrDescripcion == '' || Datos_Bancos_StrDescripcion == null || Datos_Bancos_StrDescripcion.length > 50) {
                $('#txtBancos_Descripcion').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionBancos,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Debe Indicar la descripción del banco.'
                    },
                    {
                        type: 'stringLength',
                        max: 50,
                        min: 1,
                        message: 'La descripción del banco no puede ser mayor a 50 caracteres.'
                    }
                    ]
                });
            }

            var result = e.validationGroup.validate();
            if (result.isValid) {
                GuardarBancos();
            }
        }
    });

    $("#BtnCancelarBanco").dxButton({
        tabIndex: 1014914,
        icon: "close",
        text: "Cerrar",
        type: "normal",
        onClick: function (e) {
            BancosIrAConsulta();
        }
    });

    //Guardar Bancos
    function GuardarBancos() {
        //Nuevo
        if (Proceso == "Nuevo") {

            if (Datos_Bancos_StrNumCuenta == "") {
                Datos_Bancos_StrNumCuenta = 0
            }

            if (Datos_Bancos_StrCuentaPCGA == "") {
                Datos_Bancos_StrCuentaPCGA = 0
            }

            if (Datos_Bancos_StrCuentaNIIF == "") {
                Datos_Bancos_StrCuentaNIIF = 0
            }

            if (Datos_Bancos_StrCCosto == "") {
                Datos_Bancos_StrCCosto = 0
            }

            if (Datos_Bancos_StrEntidad == "") {
                Datos_Bancos_StrEntidad = 0
            }

            if (Datos_Bancos_StrTercero == "") {
                Datos_Bancos_StrTercero = 0
            }

            var ObjBancos = ({
                StrIdBanco: Datos_Bancos_StrIdBanco,
                StrDescripcion: Datos_Bancos_StrDescripcion,
                StrCuentaNIIF: Datos_Bancos_StrCuentaNIIF,
                StrCuentaPCGA: Datos_Bancos_StrCuentaPCGA,
                StrNumCuenta: Datos_Bancos_StrNumCuenta,
                StrCCosto: Datos_Bancos_StrCCosto,
                IntConsecutivo: Datos_Bancos_IntConsecutivo,
                IntIncrementa: Datos_Bancos_IntIncrementa,
                IntConsElectronica: Datos_Bancos_IntConsElectronica,
                StrEntidad: Datos_Bancos_StrEntidad,
                IntAch: Datos_Bancos_IntAch,
                IntTipoCuenta: Datos_Bancos_IntTipoCuenta,
                StrTercero: Datos_Bancos_StrTercero,
                IdSeguridad: Datos_Bancos_IdSeguridad
            });

            var existe_banco = MaestroExiste(AlmacenBancos, "StrIdBanco", "StrDescripcion", Datos_Bancos_StrIdBanco);

            if (!existe_banco) {
                SrvBancos.Guardar(ObjBancos).then(function (data) {
                    var nuevoBancos = [{
                        StrIdBanco: data.Datos.StrIdBanco,
                        StrDescripcion: data.Datos.StrDescripcion,
                        StrCuentaNIIF: data.Datos.StrCuentaNIIF,
                        StrCuentaPCGA: data.Datos.StrCuentaPCGA,
                        StrNumCuenta: data.Datos.StrNumCuenta,
                        StrCCosto: data.Datos.StrCCosto,
                        IntConsecutivo: data.Datos.IntConsecutivo,
                        IntIncrementa: data.Datos.IntIncrementa,
                        IntConsElectronica: data.Datos.IntConsElectronica,
                        StrEntidad: data.Datos.StrEntidad,
                        IntAch: data.Datos.IntAch,
                        IntTipoCuenta: data.Datos.IntTipoCuenta,
                        StrTercero: data.Datos.StrTercero,
                        IdSeguridad: CodigoBancosGlobal
                    }];

                    CodigoBancosGlobal = data.Datos.StrIdBanco;
                    $rootScope.cargarBancos(nuevoBancos);
                    FocoRegistro(data.Datos.StrIdBanco);

                    BancosIrAConsulta();
                    //LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
                    DevExpress.ui.notify("Registro almacenado con éxito", 'success', 3000);

                }, function (response) {
                    $('#txtBancos_Codigo').focus();
                });
            }
        }
        //Editar
        if (Proceso == "Editar") {

            if (Datos_Bancos_StrNumCuenta == "" || Datos_Bancos_StrNumCuenta == undefined || Datos_Bancos_StrNumCuenta == null) {
                Datos_Bancos_StrNumCuenta = 0;
            } else {
                Datos_Bancos_StrNumCuenta = Datos_Bancos_StrNumCuenta;
            }

            if (Datos_Bancos_StrCuentaPCGA == "" || Datos_Bancos_StrCuentaPCGA == undefined || Datos_Bancos_StrCuentaPCGA == null) {
                Datos_Bancos_StrCuentaPCGA = 0;
            } else {
                Datos_Bancos_StrCuentaPCGA = Datos_Bancos_StrCuentaPCGA;
            }

            if (Datos_Bancos_StrCuentaNIIF == "" || Datos_Bancos_StrCuentaNIIF == undefined || Datos_Bancos_StrCuentaNIIF == null) {
                Datos_Bancos_StrCuentaNIIF = 0;
            } else {
                Datos_Bancos_StrCuentaNIIF = Datos_Bancos_StrCuentaNIIF;
            }

            if (Datos_Bancos_StrCCosto == "" || Datos_Bancos_StrCCosto == undefined || Datos_Bancos_StrCCosto == null) {
                Datos_Bancos_StrCCosto = 0;
            } else {
                Datos_Bancos_StrCCosto = Datos_Bancos_StrCCosto;
            }

            if (Datos_Bancos_StrEntidad == "" || Datos_Bancos_StrEntidad == undefined || Datos_Bancos_StrEntidad == null) {
                Datos_Bancos_StrEntidad = 0;
            } else {
                Datos_Bancos_StrEntidad = Datos_Bancos_StrEntidad;
            }

            if (Datos_Bancos_StrTercero == "" || Datos_Bancos_StrTercero == undefined || Datos_Bancos_StrTercero == null) {
                Datos_Bancos_StrTercero = 0;
            } else {
                Datos_Bancos_StrTercero = Datos_Bancos_StrTercero;
            }

            var ObjBancos = ({
                StrIdBanco: Datos_Bancos_StrIdBanco,
                StrDescripcion: Datos_Bancos_StrDescripcion,
                StrCuentaNIIF: Datos_Bancos_StrCuentaNIIF,
                StrCuentaPCGA: Datos_Bancos_StrCuentaPCGA,
                StrNumCuenta: Datos_Bancos_StrNumCuenta,
                StrCCosto: Datos_Bancos_StrCCosto,
                IntConsecutivo: Datos_Bancos_IntConsecutivo,
                IntIncrementa: Datos_Bancos_IntIncrementa,
                IntConsElectronica: Datos_Bancos_IntConsElectronica,
                StrEntidad: Datos_Bancos_StrEntidad,
                IntAch: Datos_Bancos_IntAch,
                IntTipoCuenta: Datos_Bancos_IntTipoCuenta,
                StrTercero: Datos_Bancos_StrTercero,
                IdSeguridad: Datos_Bancos_IdSeguridad
            });

            SrvBancos.Editar(ObjBancos, CodigoBancosGlobal).then(function (data) {

                var BancosActualizado = {
                    StrIdBanco: data.Datos.StrIdBanco,
                    StrDescripcion: data.Datos.StrDescripcion,
                    StrCuentaNIIF: data.Datos.StrCuentaNIIF,
                    StrCuentaPCGA: data.Datos.StrCuentaPCGA,
                    StrNumCuenta: data.Datos.StrNumCuenta,
                    StrCCosto: data.Datos.StrCCosto,
                    IntConsecutivo: data.Datos.IntConsecutivo,
                    IntIncrementa: data.Datos.IntIncrementa,
                    IntConsElectronica: data.Datos.IntConsElectronica,
                    StrEntidad: data.Datos.StrEntidad,
                    IntAch: data.Datos.IntAch,
                    IntTipoCuenta: data.Datos.IntTipoCuenta,
                    StrTercero: data.Datos.StrTercero,
                    IdSeguridad: CodigoBancosGlobal
                };

                //Si solo cambio datos del banco, entonces solo hacemos update
                AlmacenBancos.push([{
                    type: "update",
                    key: data.Datos.StrIdBanco,
                    data: BancosActualizado
                }]);

                LimpiarBancos();
                FocoRegistro(data.Datos.StrIdBanco);

                BancosIrAConsulta();
                //LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
                DevExpress.ui.notify("Registro actualizado con éxito", 'success', 3000);

            }, function (response) {
                $('#txtBancos_Codigo').focus();
            });
        }
    }


    function FocoRegistro(registro) {
        setTimeout(function () {
            $("#gridBancos").dxDataGrid({ focusedRowKey: registro });
        }, 500);
    }

    //Nuevo
    $rootScope.nuevoBancos = function () {
        LimpiarBancos();
        Proceso = "Nuevo";
        $('input[accesskey="StrIdBanco"]').attr('id', 'txtBancos_Codigofoco');
        setTimeout(function () {
            $('#txtBancos_Codigofoco').focus();
        }, 500);
        LimpiarSaldos("");
        //Aqui debe ocultar el tab de saldos

        $("#tabs_documento_Saldos").hide();
        $("#tabs_bancos_content_Saldos").removeClass("active");
        $("#tabs_documento_Datos").addClass("active");
        $("#tabs_documento_Datos").click();
    }

    //Editar
    $rootScope.editarBancos = function (data, solo_ver) {

        //Se agrega este proceso para validar si el usuario le dio ver o editar
        if (solo_ver == undefined) {
            solo_ver = false;
        }

        CodigoBancosGlobal = data.StrIdBanco;

        Set_Bancos_StrIdBanco(data.StrIdBanco, solo_ver);
        Set_Bancos_StrDescripcion(data.StrDescripcion, solo_ver);
        $("#txtBancos_NroCuenta").dxNumberBox({ value: data.StrNumCuenta, disabled: solo_ver });
        $("#txtBancos_Consecutivo").dxNumberBox({ value: data.IntConsecutivo, disabled: solo_ver });
        $("#txtBancos_AutoIncremento").dxCheckBox({ value: data.IntIncrementa, disabled: solo_ver });
        Set_Bancos_StrCuentaPCGA(data.StrCuentaPCGA, solo_ver);
        Set_Bancos_StrCuentaNIIF(data.StrCuentaNIIF, solo_ver);
        $("#txtBancos_Tipo").dxLookup({ value: data.IntTipoCuenta, disabled: solo_ver });
        Set_Bancos_StrEntidad(data.StrEntidad, solo_ver);
        Set_Bancos_StrTercero(data.StrTercero, solo_ver);
        $("#txtBancos_Formato").dxLookup({ value: data.IntConsElectronica, disabled: solo_ver });
        Set_Bancos_StrCCosto(data.StrCCosto, solo_ver);
        $("#txtBancos_Red").dxRadioGroup({ value: data.IntAch, disabled: solo_ver });
        //$("#txtBancos_Red").dxRadioGroup({ value: Datos_Bancos_IntAch[SeleccionarItem(Datos_Bancos_IntAch, data.IntAch)].Codigo });

        Proceso = "Editar";
        //Deshabilitamos el control de cógido
        $("#txtBancos_Codigo").dxTextBox({ disabled: true });
        $("#BtnActualizarBanco").dxButton({
            visible: !solo_ver//Se agrega este proceso para validar si el usuario le dio ver o editar
        });
        setTimeout(function () {
            //Enviamos el foco a la descripción del registro
            $('input[name="controlDescripcion"]').focus();
        }, 500);

        // Proceso para limpiar el saldo
        LimpiarSaldos(data.StrIdBanco);
        //Aqui debe mostrar el tab de saldos
        $("#tabs_documento_Saldos").show();
        $("#tabs_documento_Datos").click();
        $("#tabs_documento_Saldos").removeClass("active");
        $("#tabs_documento_Datos").addClass("active");
    }

    //Limpia la pantalla para crear nuevo registro
    LimpiarBancos = function () {

        Set_Bancos_StrIdBanco('', false);
        Set_Bancos_StrDescripcion('', false);
        $("#txtBancos_NroCuenta").dxNumberBox({ value: "", disabled: false });
        $("#txtBancos_Consecutivo").dxNumberBox({ value: "", disabled: false });
        $("#txtBancos_AutoIncremento").dxCheckBox({ value: "", disabled: false });
        Set_Bancos_StrCuentaPCGA('', false);
        Set_Bancos_StrCuentaNIIF('', false);
        $("#txtBancos_Tipo").dxLookup({ value: "", disabled: false });
        Set_Bancos_StrEntidad('', false);
        Set_Bancos_StrTercero('', false);
        $("#txtBancos_Formato").dxLookup({ value: "", disabled: false });
        Set_Bancos_StrCCosto('', false);
        $("#txtBancos_Red").dxRadioGroup({ value: "", disabled: false });


        Proceso = "Nuevo";
        $('.validation-summary-errors').remove();
        $("#BtnActualizarBanco").dxButton({
            visible: true//Se agrega este proceso para validar si el usuario le dio ver o editar
        });
    }

    document.addEventListener('keyup', function (evt) {
        //Validamos tecla F2 para actualizar
        if (evt.key == 'F2' && Editar == "visibility") {
            //Validamos si la clave primaria del maestro esta llena
            if (CodigoBancosGlobal != undefined && CodigoBancosGlobal != "") {
                AlmacenBancos.byKey(CodigoBancosGlobal)
                    .done(function (data) {
                        BancosIrAGestion();
                        $rootScope.editarBancos(data);
                    }).fail(function (error) {
                        console.log(error);
                    });
            }
        }
    });

    /// Saldos ///
    function LimpiarSaldos(idBanco) {
        Saldos_Storage = [];

        AlmacenSaldos = new DevExpress.data.ArrayStore({
            key: "StridSeguridad",
            data: []
        });



        //Cargar Grid gridBancos
        $("#gridBancosSaldos").dxDataGrid({
            dataSource: {
                store: AlmacenSaldos,
                reshapeOnPush: true
            },
            onToolbarPreparing: function (e) {
                var dataGrid = e.component;

                e.toolbarOptions.items.unshift({

                    location: "after",
                    widget: "dxButton",
                    options: {
                        icon: "refresh", elementAttr: { title: "Actualizar" },
                        onClick: function () {
                            ObtenerSaldos(idBanco);
                        }
                    }
                })
            },


            columns: [


            {
                dataField: "StridSeguridad",
                caption: "StridSeguridad",
                visible: false
            },
            {
                caption: "Año",
                dataField: "Ano",
            },
            {
                caption: "Periodo",
                dataField: "Periodo",
            },
            {
                caption: "Saldo Inicial",
                dataField: "SaldoI",
            },
            {
                caption: "Saldo Final",
                dataField: "SaldoF",
            }

            ]
        });


    }

    function ObtenerSaldos(idBanco) {
        Saldos_Storage = [];

        SrvBancos.ObtenerSaldos(idBanco).then(function (response) {

            AlmacenSaldos = new DevExpress.data.ArrayStore({
                key: "IdSeguridad",
                data: response
            });

            //Cargar Grid gridBancos
            $("#gridBancosSaldos").dxDataGrid({
                dataSource: {
                    store: AlmacenSaldos,
                    reshapeOnPush: true
                },
                "export": {
                    enabled: true,
                    fileName: "Saldo Banco",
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

                onCellPrepared: function (options) {
                    var fieldData = options.value,
                    fieldHtml = "";
                    try {

                        if (options.column.dataField == "SaldoI" || options.column.dataField == "SaldoF") {
                            if (fieldData != undefined) {
                                var resultado = FormatoHgi.monto(fieldData, ptro_gen_valor_decimales);
                                options.cellElement.html(resultado);
                            }
                        }
                    } catch (error) {
                    }

                },
                onToolbarPreparing: function (e) {
                    var dataGrid = e.component;

                    e.toolbarOptions.items.unshift({

                        location: "after",
                        widget: "dxButton",
                        options: {
                            icon: "refresh", elementAttr: { title: "Actualizar" },
                            onClick: function () {
                                ObtenerSaldos(idBanco);
                            }
                        }
                    })
                },





                columns: [


                {
                    dataField: "StridSeguridad",
                    caption: "StridSeguridad",
                    visible: false
                },
                {
                    caption: "Año",
                    dataField: "Ano",
                },
                {
                    caption: "Periodo",
                    dataField: "Periodo",
                },
                {
                    caption: "Saldo Inicial",
                    dataField: "SaldoI",
                },
                {
                    caption: "Saldo Final",
                    dataField: "SaldoF",
                }

                ]

            });


        });

    }

    $scope.TeclaEnterBancos_TerceroCtrl = function (data) {
        setTimeout(function () {
            //Enviamos el foco a la descripción del registro
            $('input[name="controlFormato"]').focus();
        }, 500);
    }

});

//Tecla Enter Bodegas
function TeclaEnterBancos_Tercero() {
    angular.element('#GestionBancosController').scope().TeclaEnterBancos_TerceroCtrl();
}

var datos_bancos_IntAch = [
{ Codigo: 0, Descripcion: 'ACH CENIT', },
{ Codigo: 1, Descripcion: 'ACH Colombia', },
];

const listaTiposB = [{
    ID: 0,
    Descripcion: 'Corriente',
}, {
    ID: 1,
    Descripcion: 'Ahorros',
}, {
    ID: 2,
    Descripcion: 'Virtual',
}];

const listaFormatosB = [{
    ID: 0,
    Descripcion: 'Occidente',
}, {
    ID: 1,
    Descripcion: 'BancolombiaPAB',
}, {
    ID: 2,
    Descripcion: 'Bogotá',
}, {
    ID: 3,
    Descripcion: 'Bancafé',
}, {
    ID: 4,
    Descripcion: 'BancolombiaSAP',
}, {
    ID: 5,
    Descripcion: 'Caja Social',
}, {
    ID: 6,
    Descripcion: 'Davivienda',
}, {
    ID: 7,
    Descripcion: 'Santander',
}, {
    ID: 8,
    Descripcion: 'AvVillas',
}, {
    ID: 9,
    Descripcion: 'Colpatria',
}, {
    ID: 10,
    Descripcion: 'BBVA',
}, {
    ID: 11,
    Descripcion: 'GNB Sudameris',
}, {
    ID: 12,
    Descripcion: 'CorpBanca',
}];

// Funciones para asignar valores a los campos
function Set_Bancos_StrIdBanco(StrIdBanco_Bancos, deshabilitado) {
    $('#txtBancos_Codigo').dxTextBox({ value: StrIdBanco_Bancos, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Bancos_StrDescripcion(StrDescripcion_Bancos, deshabilitado) {
    $('#txtBancos_Descripcion').dxTextBox({ value: StrDescripcion_Bancos, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Bancos_StrCuentaPCGA(StrCuentaPCGA_Bancos, deshabilitado) {
    $('#txtMaestroBancos_CuentaPCGA').dxLookup({ value: StrCuentaPCGA_Bancos, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Bancos_StrCuentaNIIF(StrCuentaNIIF_Bancos, deshabilitado) {
    $('#txtMaestroBancos_CuentaNIIF').dxLookup({ value: StrCuentaNIIF_Bancos, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Bancos_StrEntidad(StrEntidad_Bancos, deshabilitado) {
    $('#txtMaestroBancos_EntidadFin').dxLookup({ value: StrEntidad_Bancos, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Bancos_StrTercero(StrTercero_Bancos, deshabilitado) {
    $('#txtMaestroBancos_Tercero').dxLookup({ value: StrTercero_Bancos, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Bancos_StrCCosto(StrCCosto_Bancos, deshabilitado) {
    $('#txtMaestroBancos_CCosto').dxLookup({ value: StrCCosto_Bancos, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

//Gestionar consulta y edición
function BancosIrAConsulta() {
    $("#PnlgridBancos").show();
    $("#PnlGestionBancos").hide();
}

function BancosIrAGestion() {
    $("#PnlgridBancos").hide();
    $("#PnlGestionBancos").show();
}