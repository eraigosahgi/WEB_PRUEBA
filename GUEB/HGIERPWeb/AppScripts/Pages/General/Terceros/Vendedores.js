Vendedores_Storage = [];
AlmacenVendedores = new DevExpress.data.ArrayStore({
    key: "StrIdVendedor",

    data: Vendedores_Storage
});

//Controlador de Consulta de Grid
app.controller('ConsultaVendedoresController', function ConsultaVendedoresController($scope, $rootScope, $location, SrvVendedores, SrvComboTabla) {

    ObtenerVendedores();

    function ObtenerVendedores() {
        Vendedores_Storage = [];

        SrvVendedores.Obtener().then(function (response) {

            Eliminar = response.Eliminar;
            Agregar = response.Ingresar;
            Editar = response.Editar
            AlmacenVendedores = new DevExpress.data.ArrayStore({
                key: "StrIdVendedor",
                data: response.Datos,
                onPush: function (changes) {
                    $("#gridVendedores").dxDataGrid("instance").refresh();
                },
            });

            //Cargar Grid gridVendedores
            $("#gridVendedores").dxDataGrid({
                dataSource: {
                    store: AlmacenVendedores,
                    reshapeOnPush: true,
                    pushAggregationTimeout: 100,
                },
                "export": {
                    enabled: true,
                    fileName: "Vendedores",
                    id: "BtnExportar",
                    allowExportSelectedData: false, texts: { exportAll: "Exportar a Excel" }
                },
                rowAlternationEnabled: true,
                showRowLines: true,
                showColumnLines: true,
                showBorders: true,
                focusedRowEnabled: true,
                key: ["StrIdVendedor"],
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
                    $("#gridVendedores").dxDataGrid({
                        onToolbarPreparing: function (e) {
                            e.toolbarOptions.items.unshift({
                                location: "after",
                                widget: "dxButton",
                                options: {
                                    icon: "refresh", elementAttr: { title: "Actualizar" },
                                    onClick: function () {
                                        ObtenerVendedores();
                                    }
                                }
                            }, {
                                location: "after",
                                widget: "dxButton",
                                visible: Agregar, options: {
                                    icon: "add", elementAttr: { title: "Nuevo" },
                                    onClick: function () {
                                        VendedoresIrAGestion();
                                        $rootScope.nuevoVendedores();
                                    }
                                }
                            })
                        }
                    });
                },
                onFocusedRowChanged: function (e) {
                    try {
                        CodigoVendedoresGlobal = e.row.key;
                    } catch (e) {
                        $("#gridVendedores").dxDataGrid("instance").refresh();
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
                                            VendedoresIrAGestion();
                                            var data = {
                                                StrIdVendedor: options.data.StrIdVendedor,
                                                StrNombre: options.data.StrNombre,
                                                StrCargo: options.data.StrCargo,
                                                StrCedula: options.data.StrCedula,
                                                StrSupervisor: options.data.StrSupervisor,
                                                IntListaPrecios: options.data.IntListaPrecios,
                                                StrReferencia: options.data.StrReferencia,
                                                StrPwd: options.data.StrPwd,
                                                IntEstado: options.data.IntEstado,
                                                StrVendDato1: options.data.StrVendDato1,
                                                StrSucursal: options.data.StrSucursal,
                                            };
                                            $rootScope.editarVendedores(data, true);
                                        }
                                    }).removeClass("dx-button dx-button-normal dx-widget")
                            )
                            .append(
                                $("<a style='display: inline-block; scale: 1.2; padding: 0px 10px 0px 0px; text-decoration: none;  margin-right:10px; visibility:" + Editar + " '  title='Editar' class='dx-link dx-link-edit dx-icon-edit' ></a>&nbsp;&nbsp; ").dxButton({
                                    elementAttr: { title: "Editar" },
                                    onClick: function () {
                                        VendedoresIrAGestion();
                                        var data =
                                        {
                                            StrIdVendedor: options.data.StrIdVendedor,
                                            StrNombre: options.data.StrNombre,
                                            StrCargo: options.data.StrCargo,
                                            StrCedula: options.data.StrCedula,
                                            StrSupervisor: options.data.StrSupervisor,
                                            IntListaPrecios: options.data.IntListaPrecios,
                                            StrReferencia: options.data.StrReferencia,
                                            StrPwd: options.data.StrPwd,
                                            IntEstado: options.data.IntEstado,
                                            StrVendDato1: options.data.StrVendDato1,
                                            StrSucursal: options.data.StrSucursal,
                                            IdSeguridad: options.data.IdSeguridad
                                        };
                                        $rootScope.editarVendedores(data);
                                    }
                                }).removeClass("dx-button dx-button-normal dx-widget")
                        ).append(
                                $("<a style='color:red; scale: 1.2; display: inline-block; text-decoration: none; visibility:" + Eliminar + "' class='dx-link dx-link-delete dx-icon-trash'></a>&nbsp;&nbsp;").dxButton({
                                    elementAttr: { title: "Eliminar" },
                                    onClick: function () {
                                        LoadSwalConfirm('error', 'Eliminar', '¿Desea eliminar el registro ' + options.data.StrIdVendedor + '?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.EliminarVendedores, options.data.StrIdVendedor);
                                    }
                                }).removeClass("dx-button dx-button-normal dx-widget")
                        ).append($("")).appendTo(container);
                    }
                },
                {
                    caption: "Código",
                    dataField: "StrIdVendedor",
                    dataType: "string",
                    width: "20%",
                },
                {
                    caption: "Nombre",
                    dataField: "StrNombre",
                    dataType: "string",
                }, {
                    caption: "Estado",
                    dataField: "IntEstado",
                    dataType: "int",
                    lookup: {
                        dataSource: lista_estados,
                        displayExpr: "descripcion",
                        valueExpr: "codigo"
                    }
                }, {
                    caption: "Sucursal",
                    dataField: "StrSucursal",
                    dataType: "string",
                    lookup: {
                        dataSource: DevExpress.data.AspNet.createStore({
                            key: 'StrIdSucursal',
                            loadUrl: sessionStorage.getItem("RutaServicios") + '/api/Sucursales/ObtenerLista?cuenta_movimiento=true&valida_permiso=false',
                            loadParams: { select: "['StrIdSucursal','StrDescripcion']" },
                            onBeforeSend: function (method, ajaxOptions) {
                                ajaxOptions.headers = {
                                    'Authorization': 'Bearer ' + sessionStorage.getItem("Token")
                                };
                            }
                        }),
                        valueExpr: 'StrIdSucursal',
                        displayExpr: 'StrDescripcion'
                    }
                }
                ]

            });

        });

    }

    function CargarVendedores(data) {
        if (data != "") {
            data.forEach(function (d) {
                Vendedores = d;
                AlmacenVendedores.push([{ type: "insert", data: Vendedores }]);
            });
        }
    }

    $scope.CodigoVendedores;
    //Consultar Vendedores
    $rootScope.consultarVendedores = function (data) {
        Vendedores = data;
        $rootScope.cargarVendedores(Vendedores);
        $("#gridVendedores").dxDataGrid({
            dataSource: {
                store: AlmacenVendedores,
                reshapeOnPush: true
            }
        });
        $("#gridVendedores").dxDataGrid("instance").refresh();

    }
    //Eliminar Vendedores
    $rootScope.EliminarVendedores = function (Vendedores) {
        SrvVendedores.Eliminar(Vendedores).then(function (dato) {
            AlmacenVendedores.push([{
                type: "remove",
                key: Vendedores
            }]);
            DevExpress.ui.notify("Registro eliminado con éxito", 'success', 3000);
        });
    }

    //Boton actualizar
    $("#BtnActualizarVendedor").dxButton({
        icon: "refresh", elementAttr: { title: "Actualizar" },
        onClick: function (e) {
            ObtenerVendedores();
        }
    });

    //Carga los Datos al array
    $rootScope.cargarVendedores = function (data) {
        if (data != "") {
            data.forEach(function (d) {
                Vendedores_Storage = d;
                AlmacenVendedores.push([{ type: "insert", data: Vendedores_Storage }]);
            });
        }
    }

    var lista_estados = [{ codigo: "0", descripcion: "Inactivo" }, { codigo: "1", descripcion: "Activo" }];

});

//Controlador de gestión del Vendedor
app.controller('GestionVendedoresController', function GestionVendedoresController($scope, $rootScope, $location, SrvVendedores, SrvComboTabla, SrvListaGenerica) {
    var

    Datos_Vendedor_StrIdVendedor = "",
    Datos_Vendedor_StrNombre = "",
    Datos_Vendedor_StrCargo = "0",
    Datos_Vendedor_StrCedula = "",
    Datos_Vendedor_StrSupervisor = "",
    Datos_Vendedor_IntListaPrecios = "",
    Datos_Vendedor_StrReferencia = "",
    Datos_Vendedor_StrPwd = "",
    Datos_Vendedor_IntEstado = 0;
    Datos_Vendedor_StrVendDato1 = "",
    Datos_Vendedor_StrSucursal = "",
    Datos_Vendedor_IdSeguridad = "";


    var ValidarGestionVendedores = "ValidarGestionVendedores";
    $("#summary_Vendedores").dxValidationSummary(
	{
	    validationGroup: ValidarGestionVendedores
	});


    /*Campos del maestro con sus validaciones*/
    $("#txtVendedor_Codigo").dxTextBox({
        tabIndex: 23101230,
        label: "Código",
        accessKey: "StrIdVendedor",
        onValueChanged: function (data) {
            Datos_Vendedor_StrIdVendedor = data.value;

            // Validar campo vacío
            if (Datos_Vendedor_StrIdVendedor == '' || Datos_Vendedor_StrIdVendedor == null || Datos_Vendedor_StrIdVendedor.length > 50) {
                $('#txtVendedor_Codigo').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionVendedores,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Debe Indicar el código del Vendedor.'
                    },
                    {
                        type: 'stringLength',
                        max: 50,
                        min: 1,
                        message: 'El código del Vendedor no puede ser mayor a 50 caracteres.'
                    }
                    ]
                });
            }
        },
        //onFocusOut: function (data) {
        //	if (Proceso == "Nuevo") {
        //		MaestroExiste(AlmacenVendedores, "StrIdVendedor", "StrNombre", data.component._changedValue);
        //	}
        //}

    }).dxValidator({
        validationGroup: ValidarGestionVendedores,
        validationRules: [{
            type: "required",
            message: "Debe Indicar el código del Vendedor."
        }, {
            type: "stringLength",
            max: 50,
            min: 1,
            message: "El código del Vendedor no puede ser mayor a 50 caracteres."
        }]
    });

    // Nombre
    $("#txtVendedores_Nombre").dxTextBox({
        tabIndex: 23101231,
        label: "Nombre",
        name: "controlNombre",
        onValueChanged: function (data) {
            Datos_Vendedor_StrNombre = data.value;

            // Validar campo vacío
            if (Datos_Vendedor_StrNombre == '' || Datos_Vendedor_StrNombre == null || Datos_Vendedor_StrNombre.length > 50) {
                $('#txtVendedores_Nombre').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionVendedores,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Debe indicar el nombre del Vendedor.'
                    },
                    {
                        type: 'stringLength',
                        max: 50,
                        min: 1,
                        message: 'El nombre del Vendedor no puede ser mayor a 50 caracteres.'
                    }
                    ]
                });
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionVendedores,
        validationRules: [{
            type: "required",
            message: "Debe indicar el nombre del Vendedor."
        }, {
            type: "stringLength",
            max: 50,
            min: 1,
            message: "El nombre del Vendedor no puede ser mayor a 50 caracteres."
        }]
    });


    /**
     * Pestaña General
     */
    // Cargo
    //SrvListaGenerica.ObtenerFiltro({
    //	Titulo: "Cargos",
    //	Nombre: 'txtMaestroVendedores_Cargo',
    //	urlapi: 'api/Cargos/ObtenerLista?cuenta_movimiento=true&valida_permiso=false',
    //	ValidarVacio: true,
    //	index: 23101232222,
    //	LargoCodigo: 4,
    //	LargoTexto: 8,
    //	Campo_Codigo: "StrIdCargo",
    //	Campo_Descripcion: "StrNombre",
    //	//Grupo_Validacion: "ValidarGestionVendedores"
    //}).then(function (Datos) {
    //	$scope.txtMaestroVendedores_Cargo = Datos;
    //});

    CargarListaLookup("api/Vendedores/ObtenerLista?cuenta_movimiento=true&valida_permiso=false", "txtVendedores_ReporteA", "", "StrIdVendedor", "StrNombre", 23101232);
    $("#txtVendedores_ReporteA").dxLookup({
        label: "Reporte A",
        displayExpr: "StrNombre",
        accessKey: "txtVendedores_ReporteA",
        placeholder: '',
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (data) {
            Datos_Vendedor_StrSupervisor = data.value;

            if (Datos_Vendedor_StrSupervisor == '' || Datos_Vendedor_StrSupervisor == null) {
                $('#txtVendedores_ReporteA').dxLookup({}).dxValidator({
                    validationGroup: ValidarGestionVendedores
                });
            }
        },
        onClosed: function (data) {
            envia_foco_al_siguiente_campo(23101232);
        },
    });

    // Lista Precios
    $("#txtVendedores_ListaPr").dxNumberBox({
        tabIndex: 0000,
        name: "Lista Precios",
        onValueChanged: function (data) {
            Datos_Vendedor_IntListaPrecios = data.value;
        }
    }).dxValidator({
        validationGroup: ValidarGestionVendedores,
        validationRules: [{
            type: "stringLength",
            max: 6,
            min: 0,
            message: "La Lista de Precios no permite más de 6 dígitos."
        }]
    });

    // Referencia
    SrvListaGenerica.ObtenerFiltro({
        Titulo: "Referencias",
        Nombre: 'txtMaestroVendedores_Referencia',
        urlapi: 'api/Referencias/ObtenerLista?cuenta_movimiento=true&valida_permiso=false',
        ValidarVacio: true,
        index: 0000,
        LargoCodigo: 4,
        LargoTexto: 8,
        Campo_Codigo: "StrIdReferencia",
        Campo_Descripcion: "StrDescripcion",
        //Grupo_Validacion: "ValidarGestionVendedores"
    }).then(function (Datos) {
        $scope.txtMaestroVendedores_Referencia = Datos;
    });

    // Dato
    //$("#txtVendedores_Dato").dxTextBox({
    //	tabIndex: 23101234,
    //	name: "Dato",
    //	onValueChanged: function (data) {
    //		Datos_Vendedor_StrVendDato1 = data.value;
    //	}
    //}).dxValidator({
    //	validationGroup: ValidarGestionVendedores,
    //	validationRules: [{
    //		type: "stringLength",
    //		max: 50,
    //		min: 0,
    //		message: "El Dato no puede ser mayor a 50 caracteres"
    //	}]
    //});

    CargarListaLookup("api/Sucursales/ObtenerLista?cuenta_movimiento=true&valida_permiso=false", "txtVendedores_Sucursal", "", "StrIdSucursal", "StrDescripcion", 23101233);
    $("#txtVendedores_Sucursal").dxLookup({
        label: "Sucursal",
        displayExpr: "StrDescripcion",
        accessKey: "txtVendedores_Sucursal",
        placeholder: '',
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (data) {
            Datos_Vendedor_StrSucursal = data.value;

            //Validar campo vacio
            if (Datos_Vendedor_StrSucursal == '' || Datos_Vendedor_StrSucursal == null) {
                $('#txtVendedores_Sucursal').dxLookup({}).dxValidator({
                    validationGroup: ValidarGestionVendedores,
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Debe Indicar la sucursal del Vendedor.'
                    }]
                });
            }
        },
        onClosed: function (data) {
            envia_foco_al_siguiente_campo(23101233);
        },
    });

    // Clave
    //$("#txtVendedores_Clave").dxTextBox({
    //	tabIndex: 23101236,
    //	name: "Clave",
    //	onValueChanged: function (data) {
    //		Datos_Vendedor_StrPwd = data.value;
    //	}
    //}).dxValidator({
    //	validationGroup: ValidarGestionVendedores,
    //	validationRules: [{
    //		type: "stringLength",
    //		max: 50,
    //		min: 0,
    //		message: "La Clave del Vendedor no puede ser mayor a 50 caracteres"
    //	}]
    //});

    // Estado
    $("#txtVendedores_Activo").dxCheckBox({
        tabIndex: 23101234,
        label: "Activo",
        value: false,
        text: 'Activo',
        onValueChanged: function (data) {

            Datos_Vendedor_IntEstado = (data.value) ? 1 : 0;

        }
    });

    //Botón guardar
    $("#BtnActualizarVendedor").dxButton({
        tabIndex: 23101235,
        icon: 'save',
        text: "Guardar",
        type: "default",
        validationGroup: ValidarGestionVendedores,
        onClick: function (e) {

            // Validar campo vacío
            if (Datos_Vendedor_StrIdVendedor == '' || Datos_Vendedor_StrIdVendedor == null || Datos_Vendedor_StrIdVendedor.length > 50) {
                $('#txtVendedor_Codigo').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionVendedores,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Debe Indicar el código del Vendedor.'
                    },
                    {
                        type: 'stringLength',
                        max: 50,
                        min: 1,
                        message: 'El código del Vendedor no puede ser mayor a 50 caracteres.'
                    }
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_Vendedor_StrNombre == '' || Datos_Vendedor_StrNombre == null || Datos_Vendedor_StrNombre.length > 50) {
                $('#txtVendedores_Nombre').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionVendedores,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Debe indicar el nombre del Vendedor.'
                    },
                    {
                        type: 'stringLength',
                        max: 50,
                        min: 1,
                        message: 'El nombre del Vendedor no puede ser mayor a 50 caracteres.'
                    }
                    ]
                });
            }

            //Validar campo vacio
            if (Datos_Vendedor_StrSucursal == '' || Datos_Vendedor_StrSucursal == null) {
                $('#txtVendedores_Sucursal').dxLookup({}).dxValidator({
                    validationGroup: ValidarGestionVendedores,
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Debe Indicar la sucursal del Vendedor.'
                    }]
                });
            }

            var result = e.validationGroup.validate();
            if (result.isValid) {
                GuardarVendedores();
            }
        }
    });

    $("#BtnCancelarVendedor").dxButton({
        tabIndex: 23101236,
        icon: "close",
        text: "Cerrar",
        type: "normal",
        onClick: function (e) {
            VendedoresIrAConsulta();
        }
    });



    //Guardar Vendedores
    function GuardarVendedores() {
        //Nuevo
        if (Proceso == "Nuevo") {

            if (Datos_Vendedor_IntListaPrecios == "") {
                Datos_Vendedor_IntListaPrecios = 0
            } else {
                $("#txtVendedores_ListaPr").dxNumberBox({ value: Datos_Vendedor_IntListaPrecios });
            }

            var ObjVendedores = ({
                StrIdVendedor: Datos_Vendedor_StrIdVendedor,
                StrNombre: Datos_Vendedor_StrNombre,
                //StrCargo: txt_hgi_txtMaestroVendedores_Cargo,
                StrCargo: '0',
                StrSupervisor: Datos_Vendedor_StrSupervisor,
                IntListaPrecios: Datos_Vendedor_IntListaPrecios,
                StrReferencia: txt_hgi_txtMaestroVendedores_Referencia,
                StrVendDato1: Datos_Vendedor_StrVendDato1,
                StrSucursal: Datos_Vendedor_StrSucursal,
                StrPwd: Datos_Vendedor_StrPwd,
                IntEstado: Datos_Vendedor_IntEstado,
                IdSeguridad: Datos_Vendedor_IdSeguridad
            });

            var existe_vendedor = MaestroExiste(AlmacenVendedores, "StrIdVendedor", "StrNombre", Datos_Vendedor_StrIdVendedor);

            if (!existe_vendedor) {
                SrvVendedores.Guardar(ObjVendedores).then(function (data) {

                    var nuevoVendedores = [{
                        StrIdVendedor: data.Datos.StrIdVendedor,
                        StrNombre: data.Datos.StrNombre,
                        //StrCargo: data.Datos.StrCargo,
                        StrCargo: '0',
                        StrSupervisor: data.Datos.StrSupervisor,
                        IntListaPrecios: data.Datos.IntListaPrecios,
                        StrReferencia: data.Datos.StrReferencia,
                        StrVendDato1: data.Datos.StrVendDato1,
                        StrSucursal: data.Datos.StrSucursal,
                        StrPwd: data.Datos.StrPwd,
                        IntEstado: data.Datos.IntEstado,
                        IdSeguridad: data.Datos.IdSeguridad
                    }];

                    CodigoVendedoresGlobal = data.Datos.StrIdVendedor;
                    $rootScope.cargarVendedores(nuevoVendedores);
                    FocoRegistro(data.Datos.StrIdVendedor);

                    $("#PnlgridVendedores").show();
                    $("#PnlGestionVendedores").hide();
                    //LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
                    DevExpress.ui.notify("Registro almacenado con éxito", 'success', 3000);

                }, function (response) {
                    $('#txtVendedor_Codigo').focus();
                });
            }
        }
        //Editar
        if (Proceso == "Editar") {

            if (Datos_Vendedor_IntListaPrecios == "" || Datos_Vendedor_IntListaPrecios == undefined || Datos_Vendedor_IntListaPrecios == null) {
                Datos_Vendedor_IntListaPrecios = 0
            } else {
                $("#txtVendedores_ListaPr").dxNumberBox({ value: Datos_Vendedor_IntListaPrecios });
            }

            var ObjVendedores = ({
                StrIdVendedor: Datos_Vendedor_StrIdVendedor,
                StrNombre: Datos_Vendedor_StrNombre,
                //StrCargo: txt_hgi_txtMaestroVendedores_Cargo,
                StrCargo: '0',
                StrSupervisor: Datos_Vendedor_StrSupervisor,
                IntListaPrecios: Datos_Vendedor_IntListaPrecios,
                StrReferencia: txt_hgi_txtMaestroVendedores_Referencia,
                StrVendDato1: Datos_Vendedor_StrVendDato1,
                StrSucursal: Datos_Vendedor_StrSucursal,
                StrPwd: Datos_Vendedor_StrPwd,
                IntEstado: Datos_Vendedor_IntEstado,
                IdSeguridad: Datos_Vendedor_IdSeguridad
            });

            SrvVendedores.Editar(ObjVendedores, CodigoVendedoresGlobal).then(function (data) {

                var VendedoresActualizado = {
                    StrIdVendedor: data.Datos.StrIdVendedor,
                    StrNombre: data.Datos.StrNombre,
                    //StrCargo: data.Datos.StrCargo,
                    StrCargo: '0',
                    StrSupervisor: data.Datos.StrSupervisor,
                    IntListaPrecios: data.Datos.IntListaPrecios,
                    StrReferencia: data.Datos.StrReferencia,
                    StrVendDato1: data.Datos.StrVendDato1,
                    StrSucursal: data.Datos.StrSucursal,
                    StrPwd: data.Datos.StrPwd,
                    IntEstado: data.Datos.IntEstado,
                    IdSeguridad: data.Datos.IdSeguridad
                };

                //Si solo cambio datos del Vendedor, entonces solo hacemos update
                AlmacenVendedores.push([{
                    type: "update",
                    key: data.Datos.StrIdVendedor,
                    data: VendedoresActualizado
                }]);

                LimpiarVendedores();
                FocoRegistro(data.Datos.StrIdVendedor);

                $("#PnlgridVendedores").show();
                $("#PnlGestionVendedores").hide();
                //LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
                DevExpress.ui.notify("Registro actualizado con éxito", 'success', 3000);

            }, function (response) {
                $('#txtVendedor_Codigo').focus();
            });
        }
    }

    function FocoRegistro(registro) {
        setTimeout(function () {
            $("#gridVendedores").dxDataGrid({ focusedRowKey: registro });
        }, 500);
    }

    //Nuevo
    $rootScope.nuevoVendedores = function () {
        LimpiarVendedores();
        Proceso = "Nuevo";
        $('input[accesskey="StrIdVendedor"]').attr('id', 'txtVendedor_Codigofoco');
        setTimeout(function () {
            $('#txtVendedor_Codigofoco').focus();
        }, 500);
    }

    //Editar
    $rootScope.editarVendedores = function (data, solo_ver) {

        //Se agrega este proceso para validar si el usuario le dio ver o editar
        if (solo_ver == undefined) {
            solo_ver = false;
        }

        CodigoVendedoresGlobal = data.StrIdVendedor;
        Set_Vendedores_StrIdVendedor(data.StrIdVendedor, solo_ver);
        Set_Vendedores_StrNombre(data.StrNombre, solo_ver);
        //Set_txtMaestroVendedores_Cargo(data.StrCargo);
        $("#txtVendedores_ReporteA").dxLookup({ value: data.StrSupervisor, disabled: solo_ver });
        $("#txtVendedores_ListaPr").dxNumberBox({ value: data.IntListaPrecios });
        Set_txtMaestroVendedores_Referencia(data.StrReferencia),
        //$("#txtVendedores_Dato").dxTextBox({ value: data.StrVendDato1 }),
        Set_Vendedores_StrSucursal(data.StrSucursal, solo_ver)
        //$("#txtVendedores_Clave").dxTextBox({ value: data.StrPwd }),
        $("#txtVendedores_Activo").dxCheckBox({ value: data.IntEstado, disabled: solo_ver });


        Proceso = "Editar";
        //Deshabilitamos el control de cógido
        $("#txtVendedor_Codigo").dxTextBox({ disabled: true });
        $("#BtnActualizarVendedor").dxButton({
            visible: !solo_ver//Se agrega este proceso para validar si el usuario le dio ver o editar
        });
        setTimeout(function () {
            //Enviamos el foco a la descripción del registro
            $('input[name="controlNombre"]').focus();
        }, 500);
    }

    //Limpia la pantalla para crear nuevo registro
    LimpiarVendedores = function () {

        Set_Vendedores_StrIdVendedor('', false);
        Set_Vendedores_StrNombre('', false);
        //Set_txtMaestroVendedores_Cargo("");
        $("#txtVendedores_ReporteA").dxLookup({ value: "", disabled: false });
        $("#txtVendedores_ListaPr").dxNumberBox({ value: "" });
        Set_txtMaestroVendedores_Referencia(""),
        //$("#txtVendedores_Dato").dxTextBox({ value: "" }),
        Set_Vendedores_StrSucursal('', false)
        //$("#txtVendedores_Clave").dxTextBox({ value: "" });
        $("#txtVendedores_Activo").dxCheckBox({ value: "", disabled: false });

        Proceso = "Nuevo";
        $('.validation-summary-errors').remove();
        $("#BtnActualizarVendedor").dxButton({
            visible: true//Se agrega este proceso para validar si el usuario le dio ver o editar
        });
    }

    document.addEventListener('keyup', function (evt) {
        //Validamos tecla F2 para actualizar
        if (evt.key == 'F2' && Editar == "visibility") {
            //Validamos si la clave primaria del maestro esta llena
            if (CodigoVendedoresGlobal != undefined && CodigoVendedoresGlobal != "") {
                AlmacenVendedores.byKey(CodigoVendedoresGlobal)
                    .done(function (data) {
                        //abrirModal('modal_Vendedores');
                        $("#PnlgridVendedores").hide();
                        $("#PnlGestionVendedores").show();
                        $rootScope.editarVendedores(data);
                    }).fail(function (error) {
                        console.log(error);
                    });
            }
        }

    });



});

// Funciones para asignar valores a los campos
function Set_Vendedores_StrIdVendedor(StrIdVendedor_Vendedores, deshabilitado) {
    $('#txtVendedor_Codigo').dxTextBox({ value: StrIdVendedor_Vendedores, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Vendedores_StrNombre(StrNombre_Vendedores, deshabilitado) {
    $('#txtVendedores_Nombre').dxTextBox({ value: StrNombre_Vendedores, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Vendedores_StrSucursal(StrSucursal_Vendedores, deshabilitado) {
    $('#txtVendedores_Sucursal').dxLookup({ value: StrSucursal_Vendedores, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

//Gestionar consulta y edición
function VendedoresIrAConsulta() {
    $("#PnlgridVendedores").show();
    $("#PnlGestionVendedores").hide();
}

function VendedoresIrAGestion() {
    $("#PnlgridVendedores").hide();
    $("#PnlGestionVendedores").show();
}
