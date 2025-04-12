var AgregarEmpleados = false;
var EditarEmpleados = false;
var EliminarEmpleados = false;
var codpermiso_empleados = 30118;

Empleados_Storage = [];
AlmacenEmpleados = new DevExpress.data.ArrayStore({
    key: "IdSeguridad",
    data: Empleados_Storage
});

EmpleadosContratos_Storage = [], Tipos_Contratos = [];
AlmacenEmpleadosContratos = new DevExpress.data.ArrayStore({
    key: "IdSeguridad",
    data: EmpleadosContratos_Storage
});

Netos_Storage = [];
AlmacenNetos = new DevExpress.data.ArrayStore({
    key: "IdSeguridad",
    data: Netos_Storage
});

var CodigoEmpleadoGlobal;

var Datos_Empleado_TipoIden = "",
    Datos_Empleado_Codigo = "",
    Datos_Empleado_Nombre = "",
    Datos_Empleado_PApellido = "",
    Datos_Empleado_SApellido = "",
    Datos_Empleado_PNombre = "",
    Datos_Empleado_SNombre = "",
    Datos_Empleado_Direccion = "",
    Datos_Empleado_Mail = "",
    Datos_Empleado_Turno = "",
    Datos_Empleado_Ciudad = "",
    Datos_Empleado_IntEstado = 0,
    Datos_Empleado_BolSexo = 0,
    Datos_Empleado_IntHorasDia = 0,
    Datos_Empleado_StrTipoSalario = "",
    Datos_Empleado_IntContratoActual = 0,
    Datos_Empleado_IntSubTipoCotizante = 0,
    Datos_Empleado_IntSalarioIntegral = 0,
    Datos_Empleado_IntPagaTransporte = 0,
    Datos_Empleado_IntRiesgoAFP = 0,
    Datos_Empleado_FormaPago = "0",
    Datos_Empleado_Cuenta = "",
    Datos_Empleado_TipoCuenta = 0,
    Datos_Empleado_EntidadFinanciera = "0",
    Datos_Empleado_MailCorp = "",
    Datos_Empleado_CiudadDoc = "",
    Datos_Empleado_FechaExp = "",
    Datos_IdSeguridad = "",
    Proceso = "Nuevo";

//Cotrolador de Consulta de Grid
app.controller('ConsultaEmpleadosController', function ConsultaEmpleadosController($scope, $rootScope, $location, SrvEmpleados) {

    var lista_modulos = JSON.parse(sessionStorage.getItem("ListadoModulos"));
    if (lista_modulos != undefined || lista_modulos != null) {

        for (var i = 0; i < lista_modulos.length; i++) {
            if (lista_modulos[i].AplicacionCodigo == sessionStorage.getItem("AplicacionCodigo")) {
                $rootScope.Edicion = lista_modulos[i].EdicionAplicativo;
                break;
            }
        }
        setTimeout(function (e) {
            $rootScope.ValidaEdicionAplicativoEmpleado($rootScope.Edicion);
        }, 1000);
    }

    ObtenerEmpleados();

    function ObtenerEmpleados() {
        Empleados_Storage = [];

        SrvEmpleados.Obtener().then(function (response) {

            EliminarEmpleados = response.Eliminar;
            AgregarEmpleados = response.Ingresar;
            EditarEmpleados = response.Editar
            AlmacenEmpleados = new DevExpress.data.ArrayStore({
                key: "StrIdEmpleado",
                data: response.Datos,
                onPush: function (changes) {
                    $("#gridEmpleados").dxDataGrid("instance").refresh();
                },
            });

            //Cargar Grid
            $("#gridEmpleados").dxDataGrid({
                dataSource: {
                    store: AlmacenEmpleados,
                    reshapeOnPush: true,
                    pushAggregationTimeout: 100,
                },
                "export": {
                    enabled: true,
                    fileName: "Empleados",
                    id: "BtnExportar",
                    allowExportSelectedData: false, texts: { exportAll: "Exportar a Excel" }
                },
                rowAlternationEnabled: true,
                showRowLines: true,
                showColumnLines: true,
                showBorders: true,
                focusedRowEnabled: true,
                keyExpr: "StrIdEmpleado",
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
                columnChooser: {
                    enabled: true,
                    mode: "select",
                    title: "Selector de columnas"
                },
                onContentReady: function (e) {
                    $("#gridEmpleados").dxDataGrid({
                        onToolbarPreparing: function (e) {
                            e.toolbarOptions.items.unshift({

                                location: "after",
                                widget: "dxButton",
                                options: {
                                    icon: "refresh", elementAttr: { title: "Actualizar" },
                                    onClick: function () {
                                        ObtenerEmpleados();
                                    }
                                }
                            },
                            {
                                location: "after",
                                widget: "dxButton",
                                visible: AgregarEmpleados,
                                options: {
                                    icon: "add", elementAttr: { title: "Nuevo" },
                                    onClick: function () {
                                        EmpleadosIrAGestion();
                                        $rootScope.NuevoEmpleado();
                                    }
                                }
                            })
                        }
                    });
                },
                onFocusedRowChanged: function (e) {
                    try {
                        CodigoEmpleadoGlobal = e.row.key;
                    } catch (e) {
                        $("#gridEmpleados").dxDataGrid("instance").refresh();
                    }
                },
                columns: [
                    {
                        caption: "Gestión",
                        width: 100,
                        cellTemplate: function (container, options) {

                            EditarEmpleados = (EditarEmpleados == true || EditarEmpleados == "inline-block") ? "inline-block" : "none";
                            EliminarEmpleados = (EliminarEmpleados == true || EliminarEmpleados == "inline-block") ? "inline-block" : "none";


                            $("<div style='display: flex; justify-content: space-around; flex-wrap: nowrap;'>")
                            .append(
                                $("<a style='scale: 1.2; text-decoration: none; margin-right:10px; display:inline-block' title='Ver' class='dx-link dx-link-edit dx-icon-info dx-ver-gestion'></a>&nbsp;&nbsp; ").dxButton({
                                    elementAttr: { title: "Ver" },
                                    onClick: function () {
                                        EmpleadosIrAGestion();
                                        $rootScope.editarEmpleado(options.data, true);
                                    }
                                }).removeClass("dx-button dx-button-normal dx-widget")
                            )
                            .append(
							    $("<a style='scale: 1.2; text-decoration: none; margin-right:10px; display:" + EditarEmpleados + " '  title='Editar' class='dx-link dx-link-edit dx-icon-edit' ></a>&nbsp;&nbsp; ").dxButton({
							        elementAttr: { title: "Editar" },
							        onClick: function () {
							            EmpleadosIrAGestion();
							            $rootScope.editarEmpleado(options.data);
							        }
							    }).removeClass("dx-button dx-button-normal dx-widget")
                            )
                            .append(
							        $("<a style='scale: 1.2; text-decoration: none; display:" + EliminarEmpleados + "' class='dx-eliminar-gestion dx-link dx-link-delete dx-icon-trash'></a>&nbsp;&nbsp;").dxButton({
							            elementAttr: { title: "Eliminar" },
							            onClick: function () {
							                LoadSwalConfirm('error', 'Eliminar', '¿Desea eliminar el registro ' + options.data.StrIdEmpleado + '?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.EliminarEmpleado, options.data.StrIdEmpleado);
							            }
							        }).removeClass("dx-button dx-button-normal dx-widget")
                            )
                            .append($(""))
                            .appendTo(container);
                        }
                    },
                    {
                        dataField: "StrIdEmpleado",
                        caption: "Código",
                        dataType: "string",
                        width: "50%",
                    },
                    {
                        caption: "Nombre",
                        dataField: "StrNombre",
                        dataType: "string",
                        width: "50%",
                    }
                ]
            });
        });
    }

    function cargarEmpleados(data) {
        if (data != "") {
            data.forEach(function (d) {
                Documentos = d;
                AlmacenEmpleados.push([{ type: "insert", data: Documentos }]);
            });
        }
    }
    ////**************************************************************************

    $scope.CodigoEmpleado;
    //Consultar Empleados
    $rootScope.consultarEmpleados = function (data) {
        Empleados = data;
        $rootScope.cargarEmpleados(Empleados);
        $("#gridEmpleados").dxDataGrid({
            dataSource: {
                store: AlmacenEmpleados,
                reshapeOnPush: true
            }
        });
        $("#gridEmpleados").dxDataGrid("instance").refresh();

    }

    //Eliminar Empleado
    $rootScope.EliminarEmpleado = function (Empleado) {
        SrvEmpleados.Eliminar(Empleado).then(function (data) {
            AlmacenEmpleados.push([{
                type: "remove",
                key: Empleado
            }]);
            DevExpress.ui.notify("Registro eliminado con éxito", 'success', 3000);
            $("#gridEmpleados").dxDataGrid("instance").refresh();
        });
    }

    //Boton actualizar
    $("#BtnActualizarEmpleado").dxButton({
        icon: "refresh", elementAttr: { title: "Actualizar" },
        onClick: function (e) {
            ObtenerEmpleados();
        }
    });

    //Carga los Datos al array
    $rootScope.cargarEmpleados = function (data) {
        if (data != "") {
            data.forEach(function (d) {
                Empleados_Storage = d;
                AlmacenEmpleados.push([{ type: "insert", data: Empleados_Storage }]);
            });
        }
    }

});

//Controlador de gestión del Empleado
app.controller('GestionEmpleadosController', function GestionEmpleadosController($scope, $rootScope, $location, SrvEmpleados, SrvComboTabla, SrvListaGenerica, SrvDatosFijos, SrvEmpleadosContratos, SrvNetos, SrvTiposCotizantes) {

    $scope.Edicion;

    //Validar Edición
    $rootScope.ValidaEdicionAplicativoEmpleado = function (edicion) {
        $scope.Edicion = edicion;
        //Controlar Tab según la edición del aplicativo		
        switch (edicion) {
            case -1: //Happgi Lite	
                $("#txtEmpleado_Id").dxTextBox({ tabIndex: codpermiso_empleados + 01 });
                $("#txtEmpleado_Nombre").dxTextBox({ tabIndex: -1 });
                $("#txtEmpleado_TipoId").dxLookup({ tabIndex: codpermiso_empleados + 02 });
                $("#txtEmpleado_PNombre").dxTextBox({ tabIndex: codpermiso_empleados + 03 });
                $("#txtEmpleado_SNombre").dxTextBox({ tabIndex: codpermiso_empleados + 04 });
                $("#txtEmpleado_PApellido").dxTextBox({ tabIndex: codpermiso_empleados + 05 });
                $("#txtEmpleado_SApellido").dxTextBox({ tabIndex: codpermiso_empleados + 06 });
                $("#txtEmpleado_Direccion").dxTextBox({ tabIndex: codpermiso_empleados + 07 });
                $("#txtEmpleados_Mail").dxTextBox({ tabIndex: codpermiso_empleados + 08 });
                $("#txtEmpleado_Sexo").dxRadioGroup({ tabIndex: codpermiso_empleados + 09 });
                $("#txtEmpleado_Estado").dxRadioGroup({ tabIndex: codpermiso_empleados + 10 });
                $("#txtEmpleado_Turno").dxLookup({ tabIndex: codpermiso_empleados + 11 });
                $("#txtEmpleado_Ciudad").dxLookup({ tabIndex: codpermiso_empleados + 12 });
                $("#txtEmpleado_Horas_Diaras").dxNumberBox({ tabIndex: codpermiso_empleados + 13 });
                $("#txtEmpleado_TipoSalario").dxLookup({ tabIndex: codpermiso_empleados + 14 });
                $("#txtEmpleado_ContratoActual").dxNumberBox({ tabIndex: codpermiso_empleados + 15 });
                $("#txtEmpleado_SubTipoCotizante").dxLookup({ tabIndex: codpermiso_empleados + 16 });
                $("#txtEmpleado_SalarioIntegral").dxCheckBox({ tabIndex: codpermiso_empleados + 17 });
                $("#txtEmpleado_SubsidioTransporte").dxCheckBox({ tabIndex: codpermiso_empleados + 18 });
                $("#txtEmpleado_RiesgoAFP").dxCheckBox({ tabIndex: codpermiso_empleados + 19 });
                $("#txtEmpleado_FormaPago").dxLookup({ tabIndex: codpermiso_empleados + 20 });
                $("#txtEmpleado_Cuenta").dxTextBox({ tabIndex: codpermiso_empleados + 21 });
                $("#txtEmpleado_TipoCuenta").dxLookup({ tabIndex: codpermiso_empleados + 22 });
                $("#txtEmpleado_EntidadFinanciera").dxLookup({ tabIndex: codpermiso_empleados + 23 });
                $("#BtnGuardarEmpleado").dxButton({ tabIndex: codpermiso_empleados + 24 });

                $("#txtEmpleados_FechaExp").dxDateBox({ tabIndex: -1 }).dxValidator({ validationRules: [] });
                $("#txtEmpleado_CiudadDoc").dxLookup({ tabIndex: -1 }).dxValidator({ validationRules: [] });
                $("#txtEmpleados_MailCorp").dxTextBox({ tabIndex: -1 }).dxValidator({ validationRules: [] });
                break;

            case 1://Happgi Plus
                $("#txtEmpleado_Id").dxTextBox({ tabIndex: codpermiso_empleados + 01 });
                $("#txtEmpleado_Nombre").dxTextBox({ tabIndex: -1 });
                $("#txtEmpleado_TipoId").dxLookup({ tabIndex: codpermiso_empleados + 02 });
                $("#txtEmpleado_PNombre").dxTextBox({ tabIndex: codpermiso_empleados + 03 });
                $("#txtEmpleado_SNombre").dxTextBox({ tabIndex: codpermiso_empleados + 04 });
                $("#txtEmpleado_PApellido").dxTextBox({ tabIndex: codpermiso_empleados + 05 });
                $("#txtEmpleado_SApellido").dxTextBox({ tabIndex: codpermiso_empleados + 06 });
                $("#txtEmpleado_Direccion").dxTextBox({ tabIndex: codpermiso_empleados + 07 });
                $("#txtEmpleados_Mail").dxTextBox({ tabIndex: codpermiso_empleados + 08 });
                $("#txtEmpleado_Sexo").dxRadioGroup({ tabIndex: codpermiso_empleados + 09 });
                $("#txtEmpleado_Estado").dxRadioGroup({ tabIndex: codpermiso_empleados + 10 });
                $("#txtEmpleado_Turno").dxLookup({ tabIndex: codpermiso_empleados + 11 });
                $("#txtEmpleado_Ciudad").dxLookup({ tabIndex: codpermiso_empleados + 12 });
                $("#txtEmpleado_Horas_Diaras").dxNumberBox({ tabIndex: codpermiso_empleados + 13 });
                $("#txtEmpleado_TipoSalario").dxLookup({ tabIndex: codpermiso_empleados + 14 });
                $("#txtEmpleado_ContratoActual").dxNumberBox({ tabIndex: codpermiso_empleados + 15 });
                $("#txtEmpleado_SubTipoCotizante").dxLookup({ tabIndex: codpermiso_empleados + 16 });
                $("#txtEmpleado_SalarioIntegral").dxCheckBox({ tabIndex: codpermiso_empleados + 17 });
                $("#txtEmpleado_SubsidioTransporte").dxCheckBox({ tabIndex: codpermiso_empleados + 18 });
                $("#txtEmpleado_RiesgoAFP").dxCheckBox({ tabIndex: codpermiso_empleados + 19 });
                $("#txtEmpleado_FormaPago").dxLookup({ tabIndex: codpermiso_empleados + 20 });
                $("#txtEmpleado_Cuenta").dxTextBox({ tabIndex: codpermiso_empleados + 21 });
                $("#txtEmpleado_TipoCuenta").dxLookup({ tabIndex: codpermiso_empleados + 22 });
                $("#txtEmpleado_EntidadFinanciera").dxLookup({ tabIndex: codpermiso_empleados + 23 });
                $("#BtnGuardarEmpleado").dxButton({ tabIndex: codpermiso_empleados + 24 });


                $("#txtEmpleados_FechaExp").dxDateBox({ tabIndex: -1 }).dxValidator({ validationRules: [] });
                $("#txtEmpleado_CiudadDoc").dxLookup({ tabIndex: -1 }).dxValidator({ validationRules: [] });
                $("#txtEmpleados_MailCorp").dxTextBox({ tabIndex: -1 }).dxValidator({ validationRules: [] });
                break;

            case 3://ERP Web
                $("#txtEmpleado_Id").dxTextBox({ tabIndex: codpermiso_empleados + 01 });
                $("#txtEmpleado_Nombre").dxTextBox({ tabIndex: -1 });
                $("#txtEmpleado_TipoId").dxLookup({ tabIndex: codpermiso_empleados + 02 });
                $("#txtEmpleado_PNombre").dxTextBox({ tabIndex: codpermiso_empleados + 03 });
                $("#txtEmpleado_SNombre").dxTextBox({ tabIndex: codpermiso_empleados + 04 });
                $("#txtEmpleado_PApellido").dxTextBox({ tabIndex: codpermiso_empleados + 05 });
                $("#txtEmpleado_SApellido").dxTextBox({ tabIndex: codpermiso_empleados + 06 });
                $("#txtEmpleado_Direccion").dxTextBox({ tabIndex: codpermiso_empleados + 07 });
                $("#txtEmpleados_Mail").dxTextBox({ tabIndex: codpermiso_empleados + 08 });
                $("#txtEmpleados_FechaExp").dxDateBox({ tabIndex: codpermiso_empleados + 09 });
                $("#txtEmpleado_CiudadDoc").dxLookup({ tabIndex: codpermiso_empleados + 10 });
                $("#txtEmpleados_MailCorp").dxTextBox({ tabIndex: codpermiso_empleados + 11 });
                $("#txtEmpleado_Sexo").dxRadioGroup({ tabIndex: codpermiso_empleados + 12 });
                $("#txtEmpleado_Estado").dxRadioGroup({ tabIndex: codpermiso_empleados + 13 });
                $("#txtEmpleado_Turno").dxLookup({ tabIndex: codpermiso_empleados + 14 });
                $("#txtEmpleado_Ciudad").dxLookup({ tabIndex: codpermiso_empleados + 15 });
                $("#txtEmpleado_Horas_Diaras").dxNumberBox({ tabIndex: codpermiso_empleados + 16 });
                $("#txtEmpleado_TipoSalario").dxLookup({ tabIndex: codpermiso_empleados + 17 });
                $("#txtEmpleado_ContratoActual").dxNumberBox({ tabIndex: codpermiso_empleados + 18 });
                $("#txtEmpleado_SubTipoCotizante").dxLookup({ tabIndex: codpermiso_empleados + 19 });
                $("#txtEmpleado_SalarioIntegral").dxCheckBox({ tabIndex: codpermiso_empleados + 20 });
                $("#txtEmpleado_SubsidioTransporte").dxCheckBox({ tabIndex: codpermiso_empleados + 21 });
                $("#txtEmpleado_RiesgoAFP").dxCheckBox({ tabIndex: codpermiso_empleados + 22 });
                $("#txtEmpleado_FormaPago").dxLookup({ tabIndex: codpermiso_empleados + 23 });
                $("#txtEmpleado_Cuenta").dxTextBox({ tabIndex: codpermiso_empleados + 24 });
                $("#txtEmpleado_TipoCuenta").dxLookup({ tabIndex: codpermiso_empleados + 25 });
                $("#txtEmpleado_EntidadFinanciera").dxLookup({ tabIndex: codpermiso_empleados + 26 });
                $("#BtnGuardarEmpleado").dxButton({ tabIndex: codpermiso_empleados + 27 });

                break;

            default:
                break;
        }

    }

    var GrupoValidarEmpleadoGestion = "ValidarGestionEmpleados";
    $("#summary_Empleados").dxValidationSummary({
        validationGroup: GrupoValidarEmpleadoGestion
    });

    // Número de identificación
    $("#txtEmpleado_Id").dxTextBox({
        label: "Número de identificación",
        hint: "Número de cédula o identificación del empleado.",
        tabIndex: 0,
        name: "controltxtEmpleado_Id",
        onValueChanged: function (data) {
            Datos_Empleado_Codigo = data.value;

            envia_foco_al_siguiente_campo(data.component._options._optionManager._options.tabIndex);

            $("#txtEmpleado_Id").dxTextBox({}).dxValidator({
                validationGroup: GrupoValidarEmpleadoGestion,
                validationRules: [{
                    type: "required",
                    message: "El número de identificación es requerido."
                },
                {
                    type: "stringLength",
                    max: 50,
                    min: 6,
                    message: "El número de identificación no puede ser mayor a 50 digitos ni menor a 6."
                },
                {
                    type: "pattern",
                    pattern: "^[a-zA-Z0-9]+$",
                    message: "El número de identificación no debe contener caracteres especiales."
                }]
            });
        },
    }).dxValidator({
        validationGroup: GrupoValidarEmpleadoGestion,
        validationRules: [{
            type: "required",
            message: "El número de identificación es requerido."
        },
		{
		    type: "stringLength",
		    max: 50,
		    min: 6,
		    message: "El número de identificación no puede ser mayor a 50 digitos ni menor a 6."
		},
        {
            type: "pattern",
            pattern: "^[a-zA-Z0-9]+$",
            message: "El número de identificación no debe contener caracteres especiales."
        }]
    });

    // Nombre
    $("#txtEmpleado_Nombre").dxTextBox({
        label: "Nombre",
        readOnly: true,
        name: "controltxtEmpleado_Nombre",
        onValueChanged: function (data) {
            Datos_Empleado_Nombre = data.value;
        }
    }).dxValidator({
        validationGroup: GrupoValidarEmpleadoGestion,
        validationRules: [{
            type: "required",
            message: "El nombre es requerido."
        },
		{
		    type: "stringLength",
		    max: 50,
		    min: 6,
		    message: "El nombre no puede tener más de 50 caracteres."
		}]
    });

    // Tipo de identificación
    CargarListaLookup("api/DatosFijos/TipoIdentificacionNew/", "txtEmpleado_TipoId", "Tipo de identificación", "Codigo", "Descripcion", 1);
    $("#txtEmpleado_TipoId").dxLookup({
        label: "Tipo de identificación",
        placeholder: '',
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (e) {
            Datos_Empleado_TipoIden = e.value;

            if (Datos_Empleado_TipoIden == '' || Datos_Empleado_TipoIden == null) {
                $('#txtEmpleado_TipoId').dxLookup({}).dxValidator({
                    validationGroup: GrupoValidarEmpleadoGestion,
                    validationRules: [{
                        type: "required",
                        message: "Tipo de identificación requerido."
                    }]
                });
            }
        },
    }).dxValidator({
        validationGroup: GrupoValidarEmpleadoGestion,
        validationRules: [{
            type: "required",
            message: "Tipo de identificación requerido."
        }]
    });

    // Primer nombre
    $("#txtEmpleado_PNombre").dxTextBox({
        label: "Primer nombre",
        tabIndex: 2,
        name: "controltxtEmpleado_Empleado_PNombre",
        onValueChanged: function (data) {
            Datos_Empleado_PNombre = data.value;
            Concatenar();

            $('#txtEmpleado_PNombre').dxTextBox({}).dxValidator({
                validationGroup: GrupoValidarEmpleadoGestion,
                validationRules: [{
                    type: "required",
                    message: "El primer nombre es requerido."
                }, {
                    type: "stringLength",
                    max: 12,
                    min: 1,
                    message: "El primer nombre no puede tener más de 12 caracteres."
                },
                {
                    type: "pattern",
                    pattern: "^[a-zA-Z0-9]+$",
                    message: "El primer nombre no debe contener caracteres especiales."
                }]
            });
        }
    }).dxValidator({
        validationGroup: GrupoValidarEmpleadoGestion,
        validationRules: [{
            type: "required",
            message: "El primer nombre es requerido."
        },
        {
            type: "stringLength",
            max: 12,
            min: 1,
            message: "El primer nombre no puede tener más de 12 caracteres."
        },
        {
            type: "pattern",
            pattern: "^[a-zA-Z0-9]+$",
            message: "El primer nombre no debe contener caracteres especiales."
        }]
    });

    // Segundo nombre
    $("#txtEmpleado_SNombre").dxTextBox({
        label: "Segundo nombre",
        tabIndex: 3,
        name: "controltxtEmpleado_Empleado_SNombre",
        onValueChanged: function (data) {
            Datos_Empleado_SNombre = data.value;
            Concatenar();

            $("#txtEmpleado_SNombre").dxTextBox({}).dxValidator({
                validationGroup: GrupoValidarEmpleadoGestion,
                validationRules: [
                {
                    type: "stringLength",
                    max: 12,
                    min: 0,
                    message: "El segundo nombre no puede tener más de 12 caracteres."
                },
                {
                    type: "pattern",
                    pattern: "^[a-zA-Z0-9]+$",
                    message: "El segundo nombre no debe contener caracteres especiales."
                }]
            });

        }
    }).dxValidator({
        validationGroup: GrupoValidarEmpleadoGestion,
        validationRules: [
        {
            type: "stringLength",
            max: 12,
            min: 0,
            message: "El segundo nombre no puede tener más de 12 caracteres."
        },
        {
            type: "pattern",
            pattern: "^[a-zA-Z0-9]+$",
            message: "El segundo nombre no debe contener caracteres especiales."
        }]
    });

    // Primer apellido
    $("#txtEmpleado_PApellido").dxTextBox({
        label: "Primer apellido",
        tabIndex: 4,
        name: "controltxtEmpleado_Empleado_PApellido",
        onValueChanged: function (data) {
            Datos_Empleado_PApellido = data.value;
            Concatenar();

            $('#txtEmpleado_PApellido').dxTextBox({}).dxValidator({
                validationGroup: GrupoValidarEmpleadoGestion,
                validationRules: [{
                    type: "required",
                    message: "El primer apellido es requerido."
                }, {
                    type: "stringLength",
                    max: 12,
                    min: 1,
                    message: "El primer apellido no puede tener más de 12 caracteres."
                },
                {
                    type: "pattern",
                    pattern: "^[a-zA-Z0-9]+$",
                    message: "El primer apellido no debe contener caracteres especiales."
                }]
            });
        }
    }).dxValidator({
        validationGroup: GrupoValidarEmpleadoGestion,
        validationRules: [{
            type: "required",
            message: "El primer apellido es requerido."
        },
        {
            type: "stringLength",
            max: 12,
            min: 1,
            message: "El primer apellido no puede tener más de 12 caracteres."
        },
        {
            type: "pattern",
            pattern: "^[a-zA-Z0-9]+$",
            message: "El primer apellido no debe contener caracteres especiales."
        }]
    });

    // Segundo apellido
    $("#txtEmpleado_SApellido").dxTextBox({
        label: "Segundo apellido",
        tabIndex: 5,
        name: "controltxtEmpleado_Empleado_SApellido",
        onValueChanged: function (data) {
            Datos_Empleado_SApellido = data.value;
            Concatenar();

            $("#txtEmpleado_SApellido").dxTextBox({}).dxValidator({
                validationGroup: GrupoValidarEmpleadoGestion,
                validationRules: [
                {
                    type: "stringLength",
                    max: 12,
                    min: 0,
                    message: "El segundo apellido no puede tener más de 12 caracteres."
                },
                {
                    type: "pattern",
                    pattern: "^[a-zA-Z0-9]+$",
                    message: "El segundo apellido no debe contener caracteres especiales."
                }]
            });
        }
    }).dxValidator({
        validationGroup: GrupoValidarEmpleadoGestion,
        validationRules: [
        {
            type: "stringLength",
            max: 12,
            min: 0,
            message: "El segundo apellido no puede tener más de 12 caracteres."
        },
        {
            type: "pattern",
            pattern: "^[a-zA-Z0-9]+$",
            message: "El segundo apellido no debe contener caracteres especiales."
        }]
    });

    // Dirección
    $("#txtEmpleado_Direccion").dxTextBox({
        label: "Dirección",
        hint: "Dirección donde se encuentra ubicado el empleado.",
        tabIndex: 6,
        name: "controltxtEmpleado_Direccion",
        onValueChanged: function (data) {
            Datos_Empleado_Direccion = data.value;
        }
    }).dxValidator({
        validationGroup: GrupoValidarEmpleadoGestion,
        validationRules: [{
            type: "required",
            message: "La dirección es requerida."
        }, {
            type: "stringLength",
            max: 50,
            min: 9,
            message: "La dirección no puede ser menor a 9 caracteres."
        }]
    });

    // Correo electrónico
    $("#txtEmpleados_Mail").dxTextBox({
        label: "Correo electrónico",
        tabIndex: 7,
        name: "controltxtEmpleado_Mail",
        onValueChanged: function (data) {
            Datos_Empleado_Mail = data.value;

            $("#txtEmpleados_Mail").dxTextBox({}).dxValidator({
                validationGroup: GrupoValidarEmpleadoGestion,
                validationRules: [
                    {
                        type: "email",
                        message: "Correo electrónico inválido."
                    },
                    {
                        type: "stringLength",
                        max: 200,
                        min: 0,
                        message: "El correo electrónico no puede ser mayor a 200 caracteres."
                    }]
            });
        }
    }).dxValidator({
        validationGroup: GrupoValidarEmpleadoGestion,
        validationRules: [
            {
                type: "email",
                message: "Correo electrónico inválido."
            },
            {
                type: "stringLength",
                max: 200,
                min: 0,
                message: "El correo electrónico no puede ser mayor a 200 caracteres."
            }]
    });

    //Fecha expedicion documento 
    $("#txtEmpleados_FechaExp").dxDateBox({
        tabIndex: 25301342,
        label: "Fecha Exp. Doc.",
        width: '100%',
        displayFormat: "yyyy-MM-dd",
        onValueChanged: function (e) {
            Datos_Empleado_FechaExp = e.value;
        }
    });

    // Ciudad Documento
    CargarListaLookup("/api/Ciudades/ConsultarNew?valida_permiso=false", "txtEmpleado_CiudadDoc", "", "StrIdCiudad", "StrDescripcion", 9);
    $("#txtEmpleado_CiudadDoc").dxLookup({
        hint: "Ciudad donde labora el empleado.",
        label: "Ciudad Documento",
        placeholder: '',
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (e) {
            Datos_Empleado_CiudadDoc = e.value;

            if (Datos_Empleado_CiudadDoc == '' || Datos_Empleado_CiudadDoc == null) {
                $('#txtEmpleado_CiudadDoc').dxLookup({}).dxValidator({
                    validationGroup: GrupoValidarEmpleadoGestion,
                    validationRules: [{
                        type: "required",
                        message: "Ciudad del documento es requerido."
                    }]
                });
            }
        },
    }).dxValidator({
        validationGroup: GrupoValidarEmpleadoGestion,
        validationRules: [{
            type: "required",
            message: "Ciudad Documento requerido."
        }]
    });

    //Correo corporativo
    $("#txtEmpleados_MailCorp").dxTextBox({
        label: "Correo corporativo",
        tabIndex: 10,
        onValueChanged: function (data) {
            Datos_Empleado_MailCorp = data.value;

            $("#txtEmpleados_MailCorp").dxTextBox({}).dxValidator({
                validationGroup: GrupoValidarEmpleadoGestion,
                validationRules: [
                {
                    type: "email",
                    message: "Correo corporativo inválido."
                }, {
                    type: "stringLength",
                    max: 200,
                    min: 0,
                    message: "El correo corporativo no puede ser mayor a 200 caracteres."
                }]
            });
        }
    }).dxValidator({
        validationGroup: GrupoValidarEmpleadoGestion,
        validationRules: [
        {
            type: "email",
            message: "Correo corporativo inválido."
        }, {
            type: "stringLength",
            max: 200,
            min: 0,
            message: "El correo corporativo no puede ser mayor a 200 caracteres."
        }]
    });

    // Sexo
    $("#txtEmpleado_Sexo").dxRadioGroup({
        tabIndex: 8,
        items: sexo_empleado,
        layout: "horizontal",
        displayExpr: "Descripcion",
        valueExpr: "Codigo",
        onValueChanged: function (data) {
            Datos_Empleado_BolSexo = data.value;

            envia_foco_al_siguiente_campo(data.component._options._optionManager._options.tabIndex);
        },
    });

    // Estado
    $("#txtEmpleado_Estado").dxRadioGroup({
        tabIndex: 11,
        items: datos_estado,
        layout: "horizontal",
        displayExpr: "Descripcion",
        valueExpr: "Codigo",
        onValueChanged: function (data) {
            Datos_Empleado_IntEstado = data.value;

            envia_foco_al_siguiente_campo(data.component._options._optionManager._options.tabIndex);
        },
        onContentReady: function (e) {
            $('#txtEmpleado_Estado').keydown(function (data) {
                if (data.keyCode == 13 || data.keyCode == 113) {
                    CambiarTabEmpleados("Laboral");
                    setTimeout(function (e) {
                        $("#txt_filtro_Ciudad").focus();
                    }, 400);
                }
            });
        }
    });

    /* Pestaña Laboral */
    //Turno 
    CargarListaLookup("api/Turnos/ConsultarNew?valida_permiso=false", "txtEmpleado_Turno", "", "IntIdTurno", "StrDescripcion", 12);
    $("#txtEmpleado_Turno").dxLookup({
        hint: "Turno al que pertenece el empleado.",
        label: "Turno",
        placeholder: '',
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (e) {
            Datos_Empleado_Turno = e.value;

            if (Datos_Empleado_Turno == '' || Datos_Empleado_Turno == null) {
                $('#txtEmpleado_Turno').dxLookup({}).dxValidator({
                    validationGroup: GrupoValidarEmpleadoGestion,
                    validationRules: [{
                        type: "required",
                        message: "Turno requerido."
                    }]
                });
            }
        },
    }).dxValidator({
        validationGroup: GrupoValidarEmpleadoGestion,
        validationRules: [{
            type: "required",
            message: "Turno requerido."
        }]
    });

    // Ciudad
    CargarListaLookup("/api/Ciudades/ConsultarNew?valida_permiso=false", "txtEmpleado_Ciudad", "", "StrIdCiudad", "StrDescripcion", 13);
    $("#txtEmpleado_Ciudad").dxLookup({
        hint: "Ciudad donde labora el empleado.",
        label: "Ciudad",
        placeholder: '',
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (e) {
            Datos_Empleado_Ciudad = e.value;

            if (Datos_Empleado_Ciudad == '' || Datos_Empleado_Ciudad == null) {
                $('#txtEmpleado_Ciudad').dxLookup({}).dxValidator({
                    validationGroup: GrupoValidarEmpleadoGestion,
                    validationRules: [{
                        type: "required",
                        message: "Ciudad requerido."
                    }]
                });
            }
        },
    }).dxValidator({
        validationGroup: GrupoValidarEmpleadoGestion,
        validationRules: [{
            type: "required",
            message: "Ciudad requerido."
        }]
    });

    // Horas diarias
    $("#txtEmpleado_Horas_Diaras").dxNumberBox({
        min: 0,
        label: "Horas diarias",
        hint: "Número de horas a laborar por dia. Ejemplo: 8 horas.",
        tabIndex: 12,
        name: "Horas diarias",
        onValueChanged: function (data) {
            Datos_Empleado_IntHorasDia = data.value;
        }
    }).dxValidator({
        validationGroup: GrupoValidarEmpleadoGestion,
        validationRules: [{
            type: "required",
            message: "La horas diarias es requerida."
        }, {
            type: "stringLength",
            min: 1
        }]
    });

    // Tipo de salario
    CargarListaLookup("api/DatosFijos/ConsultarTiposEmpleados", "txtEmpleado_TipoSalario", "", "Codigo", "Descripcion", 13);
    $("#txtEmpleado_TipoSalario").dxLookup({
        hint: "Tipo de salario fijo (F) o variable (V).",
        label: "Tipo de salario",
        placeholder: '',
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (e) {
            Datos_Empleado_StrTipoSalario = e.value;
        },
    });

    // Contrato actual
    $("#txtEmpleado_ContratoActual").dxNumberBox({
        min: 0,
        hint: "Número del contrato activo.",
        label: "Contrato actual",
        tabIndex: 14,
        name: "Contrato actual",
        onValueChanged: function (data) {
            Datos_Empleado_IntContratoActual = data.value;
        }
    });

    // Subtipo de cotizante
    CargarListaLookup("api/DatosFijos/ConsultarTipoEmpleado", "txtEmpleado_SubTipoCotizante", "", "Codigo", "Descripcion", 15);
    $("#txtEmpleado_SubTipoCotizante").dxLookup({
        label: "Subtipo de cotizante",
        placeholder: '',
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (e) {
            Datos_Empleado_IntSubTipoCotizante = e.value;
        },
    });

    // Salario integral
    $("#txtEmpleado_SalarioIntegral").dxCheckBox({
        tabIndex: 16,
        value: false,
        text: 'Salario integral',
        onValueChanged: function (data) {
            Datos_Empleado_IntSalarioIntegral = (data.value) ? 1 : 0;
        }
    });

    // Subsidio de transporte
    $("#txtEmpleado_SubsidioTransporte").dxCheckBox({
        tabIndex: 17,
        value: false,
        text: 'Subsidio de transporte',
        onValueChanged: function (data) {
            Datos_Empleado_IntPagaTransporte = (data.value) ? 1 : 0;
        }
    });

    // Riesgo AFP
    $("#txtEmpleado_RiesgoAFP").dxCheckBox({
        tabIndex: 18,
        value: false,
        text: 'Riesgo AFP',
        onValueChanged: function (data) {
            Datos_Empleado_IntRiesgoAFP = (data.value) ? 1 : 0;
        },
        onContentReady: function (e) {
            $('#txtEmpleado_RiesgoAFP').keydown(function (data) {
                if (data.keyCode == 13 || data.keyCode == 113) {
                    CambiarTabEmpleados("Nomina");
                    setTimeout(function (e) {
                        $("#txt_filtro_FormaPago").focus();
                    }, 400);
                }
            });
        }
    });

    /* Pestaña Nómina */
    // Forma de pago
    CargarListaLookup("/api/FormasPago/ConsultarNew?valida_permiso=false", "txtEmpleado_FormaPago", "", "IntIdFormaPago", "StrDescripcion", 19);
    $("#txtEmpleado_FormaPago").dxLookup({
        label: "Forma de pago",
        placeholder: '',
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (e) {
            Datos_Empleado_FormaPago = e.value;

            if (Datos_Empleado_FormaPago == '' || Datos_Empleado_FormaPago == null) {
                $('#txtEmpleado_FormaPago').dxLookup({}).dxValidator({
                    validationGroup: GrupoValidarEmpleadoGestion,
                    validationRules: [{
                        type: "required",
                        message: "Forma de pago requerido."
                    }]
                });
            }
        },
    }).dxValidator({
        validationGroup: GrupoValidarEmpleadoGestion,
        validationRules: [{
            type: "required",
            message: "Forma de pago requerido."
        }]
    });

    // Cuenta
    $("#txtEmpleado_Cuenta").dxTextBox({
        label: "Cuenta",
        tabIndex: 20,
        name: "Cuenta",
        onValueChanged: function (data) {
            Datos_Empleado_Cuenta = data.value;
        }
    }).dxValidator({
        validationGroup: GrupoValidarEmpleadoGestion,
        validationRules: [{
            type: "stringLength",
            max: 20,
            min: 0,
            message: "La cuenta no permite más de 20 caracteres"
        }]
    });

    // Tipo de cuenta
    CargarListaLookup("", "txtEmpleado_TipoCuenta", "", "Codigo", "Descripcion", 21);
    $("#txtEmpleado_TipoCuenta").dxLookup({
        label: "Tipo de cuenta",
        dataSource: lista_tipos_cuenta,
        placeholder: '',
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (e) {
            Datos_Empleado_TipoCuenta = e.value;
        },
    });

    // Entidad financiera
    CargarListaLookup("/api/EntidadesFinancieras/ConsultarNew?valida_permiso=false", "txtEmpleado_EntidadFinanciera", "", "StrIdEntidad", "StrDescripcion", 22);
    $("#txtEmpleado_EntidadFinanciera").dxLookup({
        label: "Entidad financiera",
        placeholder: '',
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (e) {
            Datos_Empleado_EntidadFinanciera = e.value;

            if (Datos_Empleado_EntidadFinanciera == '' || Datos_Empleado_EntidadFinanciera == null) {
                $('#txtEmpleado_EntidadFinanciera').dxLookup({}).dxValidator({
                    validationGroup: GrupoValidarEmpleadoGestion,
                    validationRules: [{
                        type: "required",
                        message: "Entidad financiera requerido."
                    }]
                });
            }
        },
    }).dxValidator({
        validationGroup: GrupoValidarEmpleadoGestion,
        validationRules: [{
            type: "required",
            message: "Entidad financiera requerido."
        }]
    });

    //Botón guardar
    $("#BtnGuardarEmpleado").dxButton({
        tabIndex: 23,
        icon: 'save',
        text: "Guardar",
        type: "default",
        validationGroup: GrupoValidarEmpleadoGestion,
        onClick: function (e) {

            // Número de identificación
            if (Datos_Empleado_Codigo == '' || Datos_Empleado_Codigo == null || Datos_Empleado_Codigo.length < 6 || Datos_Empleado_Codigo.length > 50) {
                $('#txtEmpleado_Id').dxTextBox({}).dxValidator({
                    validationGroup: GrupoValidarEmpleadoGestion,
                    validationRules: [{
                        type: "required",
                        message: "El número de identificación es requerido."
                    },
                    {
                        type: "stringLength",
                        max: 50,
                        min: 6,
                        message: "El número de identificación no puede ser mayor a 50 digitos ni menor a 6."
                    },
                    {
                        type: "pattern",
                        pattern: "^[a-zA-Z0-9]+$",
                        message: "El número de identificación no debe contener caracteres especiales."
                    }]
                });
            }

            // Tipo de identificación
            if (Datos_Empleado_TipoIden == '' || Datos_Empleado_TipoIden == null) {
                $('#txtEmpleado_TipoId').dxLookup({}).dxValidator({
                    validationGroup: GrupoValidarEmpleadoGestion,
                    validationRules: [{
                        type: "required",
                        message: "Tipo de identificación es requerido."
                    }]
                });
            }

            // Primer nombre
            $('#txtEmpleado_PNombre').dxTextBox({}).dxValidator({
                validationGroup: GrupoValidarEmpleadoGestion,
                validationRules: [{
                    type: "required",
                    message: "El primer nombre es requerido."
                }, {
                    type: "stringLength",
                    max: 12,
                    min: 1,
                    message: "El primer nombre no puede tener más de 12 caracteres."
                }, {
                    type: "pattern",
                    pattern: "^[a-zA-Z0-9]+$",
                    message: "El primer nombre no debe contener caracteres especiales."
                }]
            });

            // Segundo nombre
            $("#txtEmpleado_SNombre").dxTextBox({}).dxValidator({
                validationGroup: GrupoValidarEmpleadoGestion,
                validationRules: [
                {
                    type: "stringLength",
                    max: 12,
                    min: 0,
                    message: "El segundo nombre no puede tener más de 12 caracteres."
                }, {
                    type: "pattern",
                    pattern: "^[a-zA-Z0-9]+$",
                    message: "El segundo nombre no debe contener caracteres especiales."
                }]
            });

            // Primer apellido
            $('#txtEmpleado_PApellido').dxTextBox({}).dxValidator({
                validationGroup: GrupoValidarEmpleadoGestion,
                validationRules: [{
                    type: "required",
                    message: "El primer apellido es requerido."
                }, {
                    type: "stringLength",
                    max: 12,
                    min: 1,
                    message: "El primer apellido no puede tener más de 12 caracteres."
                }, {
                    type: "pattern",
                    pattern: "^[a-zA-Z0-9]+$",
                    message: "El primer apellido no debe contener caracteres especiales."
                }]
            });

            //Segundo apellido 
            $("#txtEmpleado_SApellido").dxTextBox({}).dxValidator({
                validationGroup: GrupoValidarEmpleadoGestion,
                validationRules: [
                {
                    type: "stringLength",
                    max: 12,
                    min: 0,
                    message: "El segundo apellido no puede tener más de 12 caracteres."
                }, {
                    type: "pattern",
                    pattern: "^[a-zA-Z0-9]+$",
                    message: "El segundo apellido no debe contener caracteres especiales."
                }]
            });


            // Dirección
            $('#txtEmpleado_Direccion').dxTextBox({}).dxValidator({
                validationGroup: GrupoValidarEmpleadoGestion,
                validationRules: [{
                    type: "required",
                    message: "La dirección es requerida."
                }, {
                    type: "stringLength",
                    max: 50,
                    min: 9,
                    message: "La dirección no puede ser menor a 9 caracteres."
                }]
            });


            // Correo electrónico
            $('#txtEmpleados_Mail').dxTextBox({}).dxValidator({
                validationGroup: GrupoValidarEmpleadoGestion,
                validationRules: [{
                    type: "required",
                    message: "El correo electrónico es requerido."
                },{
                    type: "email",
                    message: "Correo electrónico inválido."
                },{
                    type: "stringLength",
                    max: 200,
                    min: 0,
                    message: "El correo electrónico no puede ser menor a 200 caracteres."
                }]
            });

            if ($scope.Edicion > 1) {
                $('#txtEmpleados_FechaExp').dxDateBox({}).dxValidator({
                    validationGroup: GrupoValidarEmpleadoGestion,
                    validationRules: [{
                        type: "required",
                        message: "Fecha expedición es requerido."
                    }]
                });


                $('#txtEmpleado_CiudadDoc').dxLookup({}).dxValidator({
                    validationGroup: GrupoValidarEmpleadoGestion,
                    validationRules: [{
                        type: "required",
                        message: "Ciudad Documento es requerido."
                    }]
                });
            }

            //Turno 
            if (Datos_Empleado_Turno == '' || Datos_Empleado_Turno == null) {
                $('#txtEmpleado_Turno').dxLookup({}).dxValidator({
                    validationGroup: GrupoValidarEmpleadoGestion,
                    validationRules: [{
                        type: "required",
                        message: "Turno es requerido."
                    }]
                });
            }

            // Ciudad
            if (Datos_Empleado_Ciudad == '' || Datos_Empleado_Ciudad == null) {
                $('#txtEmpleado_Ciudad').dxLookup({}).dxValidator({
                    validationGroup: GrupoValidarEmpleadoGestion,
                    validationRules: [{
                        type: "required",
                        message: "Ciudad es requerido."
                    }]
                });
            }

            // Horas diarias
            if (Datos_Empleado_IntHorasDia == '' || Datos_Empleado_IntHorasDia == null || Datos_Empleado_IntHorasDia == undefined) {
                $('#txtEmpleado_Horas_Diaras').dxNumberBox({}).dxValidator({
                    validationGroup: GrupoValidarEmpleadoGestion,
                    validationRules: [{
                        type: "required",
                        message: "Las horas diarias son requeridas."
                    }]
                });
            }

            // Forma de pago
            if (Datos_Empleado_FormaPago == '' || Datos_Empleado_FormaPago == null) {
                $('#txtEmpleado_FormaPago').dxLookup({}).dxValidator({
                    validationGroup: GrupoValidarEmpleadoGestion,
                    validationRules: [{
                        type: "required",
                        message: "Forma de pago es requerido."
                    }]
                });
            }

            // Entidad Financiera
            if (Datos_Empleado_EntidadFinanciera == '' || Datos_Empleado_EntidadFinanciera == null) {
                $('#txtEmpleado_EntidadFinanciera').dxLookup({}).dxValidator({
                    validationGroup: GrupoValidarEmpleadoGestion,
                    validationRules: [{
                        type: "required",
                        message: "Entidad financiera es requerido."
                    }]
                });
            }


            var result = e.validationGroup.validate();
            if (result.isValid) {
                GuardarEmpleado();
            }
        }
    });

    // Botón Cerrar
    $("#BtnCancelarEmpleado").dxButton({
        icon: "close",
        tabIndex: 24,
        text: "Cerrar",
        type: "normal",
        onClick: function (e) {
            EmpleadosIrAConsulta();
        }
    });

    function Concatenar() {
        var nombre_Empleado = Datos_Empleado_PApellido + " " + Datos_Empleado_SApellido + " " + Datos_Empleado_PNombre + " " + Datos_Empleado_SNombre;

        $("#txtEmpleado_Nombre").dxTextBox({
            value: nombre_Empleado
        });
    }

    function GuardarEmpleado() {
        //Nuevo
        if (Proceso == "Nuevo") {

            var ObjEmpleado = ({
                StrIdEmpleado: Datos_Empleado_Codigo,
                StrNombre: Datos_Empleado_Nombre,
                StrTipoId: Datos_Empleado_TipoIden,
                StrPApellido: Datos_Empleado_PApellido,
                StrSApellido: Datos_Empleado_SApellido,
                StrPNombre: Datos_Empleado_PNombre,
                StrSNombre: Datos_Empleado_SNombre,
                StrDireccion: Datos_Empleado_Direccion,
                StrMail: Datos_Empleado_Mail,
                IntEstado: Datos_Empleado_IntEstado,
                BolSexo: Datos_Empleado_BolSexo,
                IntTurno: Datos_Empleado_Turno,
                StrCiudadLab: Datos_Empleado_Ciudad,
                IntHorasDia: Datos_Empleado_IntHorasDia,
                StrTipoSalario: Datos_Empleado_StrTipoSalario,
                IntContratoActual: Datos_Empleado_IntContratoActual,
                IntSubTipoCotizante: Datos_Empleado_IntSubTipoCotizante,
                IntSalarioIntegral: Datos_Empleado_IntSalarioIntegral,
                IntPagaTransporte: Datos_Empleado_IntPagaTransporte,
                IntRiesgoAFP: Datos_Empleado_IntRiesgoAFP,
                InTFormaPago: Datos_Empleado_FormaPago,
                StrCuentaBancaria: Datos_Empleado_Cuenta,
                IntTipoCuenta: Datos_Empleado_TipoCuenta,
                StrEntidadF: Datos_Empleado_EntidadFinanciera,
                StrMailCorporativo: Datos_Empleado_MailCorp,
                StrCiudadDoc: Datos_Empleado_CiudadDoc,
                DatFechaExpedicionDoc: Datos_Empleado_FechaExp,
                IdSeguridad: Datos_IdSeguridad
            });

            var existe_empleado = MaestroExiste(AlmacenEmpleados, "StrIdEmpleado", "StrNombre", Datos_Empleado_Codigo);

            if (!existe_empleado) {
                SrvEmpleados.Guardar(ObjEmpleado).then(function (data) {

                    var NuevoEmpleado = [{
                        StrIdEmpleado: data.Datos.StrIdEmpleado,
                        StrNombre: data.Datos.StrNombre,
                        StrTipoId: data.Datos.StrTipoId,
                        StrPApellido: data.Datos.StrPApellido,
                        StrSApellido: data.Datos.StrSApellido,
                        StrPNombre: data.Datos.StrPNombre,
                        StrSNombre: data.Datos.StrSNombre,
                        StrDireccion: data.Datos.StrDireccion,
                        StrMail: data.Datos.StrMail,
                        IntEstado: data.Datos.IntEstado,
                        BolSexo: Datos_Empleado_BolSexo,
                        IntTurno: data.Datos.IntTurno,
                        StrCiudadLab: data.Datos.StrCiudadLab,
                        IntHorasDia: data.Datos.IntHorasDia,
                        StrTipoSalario: data.Datos.StrTipoSalario,
                        IntContratoActual: data.Datos.IntContratoActual,
                        IntSubTipoCotizante: data.Datos.IntSubTipoCotizante,
                        IntSalarioIntegral: data.Datos.IntSalarioIntegral,
                        IntPagaTransporte: data.Datos.IntPagaTransporte,
                        IntRiesgoAFP: data.Datos.IntRiesgoAFP,
                        InTFormaPago: data.Datos.InTFormaPago,
                        StrCuentaBancaria: data.Datos.StrCuentaBancaria,
                        IntTipoCuenta: data.Datos.IntTipoCuenta,
                        StrEntidadF: data.Datos.StrEntidadF,
                        StrMailCorporativo: data.Datos.StrMailCorporativo,
                        StrCiudadDoc: data.Datos.StrCiudadDoc,
                        DatFechaExpedicionDoc: data.Datos.DatFechaExpedicionDoc,
                        IdSeguridad: CodigoEmpleadoGlobal
                    }];

                    // Habilitar grid contratos empleado
                    $("#gridEmpleadosContratos").dxDataGrid({
                        visible: true,
                        disabled: false,
                        editing: {
                            mode: "row",
                            allowUpdating: true,
                            allowAdding: true,
                            allowDeleting: true,
                            useIcons: true,
                        },
                    });


                    // Cambiar a pestaña Laboral
                    //CambiarTabEmpleados("Laboral");
                    $("#tabs_Empleado_Laboral").click();

                    $("#tabs_Empleado_Laboral").addClass("active");
                    $("#tabs_Empleado_General").removeClass("active");
                    $("#tabs_Empleado_Nomina").removeClass("active");

                    CodigoEmpleadoGlobal = data.Datos.IdSeguridad;
                    $rootScope.cargarEmpleados(NuevoEmpleado);
                    enfocarRegistro(data.Datos.StrIdEmpleado);

                    $("#gridEmpleados").dxDataGrid("instance").refresh();
                    $("#gridEmpleados").dxDataGrid("instance").focus();

                    Proceso = "Editar";
                    DevExpress.ui.notify("Registro almacenado con éxito", 'success', 3000);

                }, function (response) {
                    $('#txtEmpleado_Id').focus();
                });
            }
        }
        //Editar
        if (Proceso == "Editar") {

            var ObjActualizarEmpleados = ({
                StrIdEmpleado: Datos_Empleado_Codigo,
                StrNombre: Datos_Empleado_Nombre,
                StrTipoId: Datos_Empleado_TipoIden,
                StrPApellido: Datos_Empleado_PApellido,
                StrSApellido: Datos_Empleado_SApellido,
                StrPNombre: Datos_Empleado_PNombre,
                StrSNombre: Datos_Empleado_SNombre,
                StrDireccion: Datos_Empleado_Direccion,
                StrMail: Datos_Empleado_Mail,
                IntEstado: Datos_Empleado_IntEstado,
                BolSexo: Datos_Empleado_BolSexo,
                IntTurno: Datos_Empleado_Turno,
                StrCiudadLab: Datos_Empleado_Ciudad,
                IntHorasDia: Datos_Empleado_IntHorasDia,
                StrTipoSalario: Datos_Empleado_StrTipoSalario,
                IntContratoActual: Datos_Empleado_IntContratoActual,
                IntSubTipoCotizante: Datos_Empleado_IntSubTipoCotizante,
                IntSalarioIntegral: Datos_Empleado_IntSalarioIntegral,
                IntPagaTransporte: Datos_Empleado_IntPagaTransporte,
                IntRiesgoAFP: Datos_Empleado_IntRiesgoAFP,
                InTFormaPago: Datos_Empleado_FormaPago,
                StrCuentaBancaria: Datos_Empleado_Cuenta,
                IntTipoCuenta: Datos_Empleado_TipoCuenta,
                StrEntidadF: Datos_Empleado_EntidadFinanciera,
                StrMailCorporativo: Datos_Empleado_MailCorp,
                StrCiudadDoc: Datos_Empleado_CiudadDoc,
                DatFechaExpedicionDoc: Datos_Empleado_FechaExp,
                IdSeguridad: Datos_IdSeguridad
            });

            SrvEmpleados.Editar(ObjActualizarEmpleados).then(function (data) {

                var EmpleadoActualizado = {
                    StrIdEmpleado: data.Datos.StrIdEmpleado,
                    StrNombre: data.Datos.StrNombre,
                    StrTipoId: data.Datos.StrTipoId,
                    StrPApellido: data.Datos.StrPApellido,
                    StrSApellido: data.Datos.StrSApellido,
                    StrPNombre: data.Datos.StrPNombre,
                    StrSNombre: data.Datos.StrSNombre,
                    StrDireccion: data.Datos.StrDireccion,
                    StrMail: data.Datos.StrMail,
                    IntEstado: data.Datos.IntEstado,
                    BolSexo: data.Datos.BolSexo,
                    IntTurno: data.Datos.IntTurno,
                    StrCiudadLab: data.Datos.StrCiudadLab,
                    IntHorasDia: data.Datos.IntHorasDia,
                    StrTipoSalario: data.Datos.StrTipoSalario,
                    IntContratoActual: data.Datos.IntContratoActual,
                    IntSubTipoCotizante: data.Datos.IntSubTipoCotizante,
                    IntSalarioIntegral: data.Datos.IntSalarioIntegral,
                    IntPagaTransporte: data.Datos.IntPagaTransporte,
                    IntRiesgoAFP: data.Datos.IntRiesgoAFP,
                    InTFormaPago: data.Datos.InTFormaPago,
                    StrCuentaBancaria: data.Datos.StrCuentaBancaria,
                    IntTipoCuenta: data.Datos.IntTipoCuenta,
                    StrEntidadF: data.Datos.StrEntidadF,
                    StrMailCorporativo: data.Datos.StrMailCorporativo,
                    StrCiudadDoc: data.Datos.StrCiudadDoc,
                    DatFechaExpedicionDoc: data.Datos.DatFechaExpedicionDoc,
                    IdSeguridad: CodigoEmpleadoGlobal
                }

                //Si solo cambio datos de el empleado, entonces solo hacemos update
                AlmacenEmpleados.push([{
                    type: "update",
                    key: data.Datos.StrIdEmpleado,
                    data: EmpleadoActualizado
                }]);

                LimpiarEmpleados();
                enfocarRegistro(data.Datos.StrIdEmpleado);
                $("#gridEmpleados").dxDataGrid("instance").refresh();
                $("#gridEmpleados").dxDataGrid("instance").focus();
                //Cierro la vista modal			
                //cerrarModal('modal_Empleados');
                $("#PnlGridEmpleados").show();
                $("#PnlGestionEmpleados").hide();
                DevExpress.ui.notify("Registro actualizado con éxito", 'success', 3000);
            }, function (response) {
                $('#txtEmpleado_Id').focus();
            });
        }
    }

    $rootScope.NuevoEmpleado = function () {
        LimpiarEmpleados();
        Proceso = "Nuevo";
        $('input[accesskey="StrIdEmpleado"]').attr('id', 'txtEmpleado_Id');
        setTimeout(function () {
            $("input[name=controltxtEmpleado_Id]").focus();
        }, 300);

        // Cargar grid contratos empleado
        cargarGridContratosEmpleado("", true);
        // Deshabilitar grid contratos empleado
        $("#gridEmpleadosContratos").dxDataGrid({
            visible: false,
        });

        // Ocultar Tab Pagos
        $("#tabs_Empleado_Pagos").hide();

        /*Tabs*/
        $("#tabs_Empleado_General").click();

        $("#tabs_Empleado_Laboral").removeClass("active");
        $("#tabs_Empleado_General").addClass("active");

        $("#tabs_Empleado_Nomina").removeClass("active");
        $("#tabs_Empleado_General").addClass("active");

        $("#tabs_Empleado_Pagos").removeClass("active");
        $("#tabs_Empleado_General").addClass("active");
    }

    $rootScope.editarEmpleado = function (data, solo_ver) {

        //Se agrega este proceso para validar si el usuario le dio ver o editar
        if (solo_ver == undefined) {
            solo_ver = false;
        }

        CodigoEmpleadoGlobal = data.IdSeguridad;
        
        Proceso = "Editar";

        // Mostrar grid Contratos(tab Laboral)
        $("#gridEmpleadosContratos").show();

        // Mostrar Tab Pagos
        $("#tabs_Empleado_Pagos").show();

        //Tabs
        $("#tabs_Empleado_General").click();

        $("#tabs_Empleado_Laboral").removeClass("active");
        $("#tabs_Empleado_General").addClass("active");

        $("#tabs_Empleado_Nomina").removeClass("active");
        $("#tabs_Empleado_General").addClass("active");

        $("#tabs_Empleado_Pagos").removeClass("active");
        $("#tabs_Empleado_General").addClass("active");

        /*Limpiar Grids*/
        ObtenerContratos(data.StrIdEmpleado, solo_ver);
        ObtenerNetosPorEmpleado(data.StrIdEmpleado);

        /*Campos*/
        $("#txtEmpleado_Id").dxTextBox({ value: data.StrIdEmpleado, disabled: true }).dxValidator({ validationRules: [] });
        $("#txtEmpleado_Nombre").dxTextBox({ value: data.StrNombre, disabled: solo_ver });
        $("#txtEmpleado_PApellido").dxTextBox({ value: data.StrPApellido, disabled: solo_ver });
        $("#txtEmpleado_SApellido").dxTextBox({ value: data.StrSApellido, disabled: solo_ver });
        $("#txtEmpleado_PNombre").dxTextBox({ value: data.StrPNombre, disabled: solo_ver });
        $("#txtEmpleado_SNombre").dxTextBox({ value: data.StrSNombre, disabled: solo_ver });
        $("#txtEmpleado_Direccion").dxTextBox({ value: data.StrDireccion, disabled: solo_ver });
        $("#txtEmpleados_Mail").dxTextBox({ value: data.StrMail, disabled: solo_ver });

        $("#txtEmpleados_FechaExp").dxDateBox({ value: data.DatFechaExpedicionDoc, disabled: solo_ver });
        $("#txtEmpleado_CiudadDoc").dxLookup({ value: data.StrCiudadDoc, disabled: solo_ver });
        $("#txtEmpleados_MailCorp").dxTextBox({ value: data.StrMailCorporativo, disabled: solo_ver });

        $("#txtEmpleado_Estado").dxRadioGroup({ value: datos_estado[SeleccionarItem(datos_estado, data.IntEstado)].Codigo, disabled: solo_ver });
        $("#txtEmpleado_Sexo").dxRadioGroup({ value: sexo_empleado[SeleccionarItem(sexo_empleado, data.BolSexo)].Codigo, disabled: solo_ver });
        $("#txtEmpleado_TipoId").dxLookup({ value: data.StrTipoId, disabled: solo_ver });
        $("#txtEmpleado_Turno").dxLookup({ value: data.IntTurno, disabled: solo_ver });
        $("#txtEmpleado_Ciudad").dxLookup({ value: data.StrCiudadLab, disabled: solo_ver });
        $("#txtEmpleado_Horas_Diaras").dxNumberBox({ value: data.IntHorasDia, disabled: solo_ver });
        $("#txtEmpleado_TipoSalario").dxLookup({ value: data.StrTipoSalario, disabled: solo_ver });
        $("#txtEmpleado_ContratoActual").dxNumberBox({ value: data.IntContratoActual, disabled: solo_ver });
        $("#txtEmpleado_SubTipoCotizante").dxLookup({ value: data.IntSubTipoCotizante, disabled: solo_ver });
        $("#txtEmpleado_SalarioIntegral").dxCheckBox({ value: data.IntSalarioIntegral, disabled: solo_ver });
        $("#txtEmpleado_SubsidioTransporte").dxCheckBox({ value: data.IntPagaTransporte, disabled: solo_ver });
        $("#txtEmpleado_RiesgoAFP").dxCheckBox({ value: data.IntRiesgoAFP, disabled: solo_ver });
        $("#txtEmpleado_FormaPago").dxLookup({ value: (data.InTFormaPago == 0) ? "0" : data.InTFormaPago, disabled: solo_ver });
        $("#txtEmpleado_Cuenta").dxTextBox({ value: data.StrCuentaBancaria, disabled: solo_ver });
        $("#txtEmpleado_TipoCuenta").dxLookup({ value: lista_tipos_cuenta[SeleccionarItem(lista_tipos_cuenta, data.IntTipoCuenta)].Codigo, disabled: solo_ver });
        $("#txtEmpleado_EntidadFinanciera").dxLookup({ value: data.StrEntidadF, disabled: solo_ver });

        setTimeout(function () {
            //Enviamos el foco a la descripción del registro
            $("#txtEmpleado_TipoId").focus();
        }, 500);

        $("#BtnGuardarEmpleado").dxButton({
            visible: !solo_ver //Se agrega este proceso para validar si el usuario le dio ver o editar
        });
    }

    LimpiarEmpleados = function () {

        $("#txtEmpleado_Id").dxTextBox({ value: "", disabled: false }).dxValidator({ validationRules: [] });
        $("#txtEmpleado_Nombre").dxTextBox({ value: "", disabled: false }).dxValidator({ validationRules: [] });
        $("#txtEmpleado_PApellido").dxTextBox({ value: "", disabled: false }).dxValidator({ validationRules: [] });
        $("#txtEmpleado_SApellido").dxTextBox({ value: "", disabled: false }).dxValidator({ validationRules: [] });
        $("#txtEmpleado_PNombre").dxTextBox({ value: "", disabled: false }).dxValidator({ validationRules: [] });
        $("#txtEmpleado_SNombre").dxTextBox({ value: "", disabled: false }).dxValidator({ validationRules: [] });
        $("#txtEmpleado_Direccion").dxTextBox({ value: "", disabled: false }).dxValidator({ validationRules: [] });
        $("#txtEmpleados_Mail").dxTextBox({ value: "", disabled: false }).dxValidator({ validationRules: [] });

        $("#txtEmpleados_FechaExp").dxDateBox({ value: "", disabled: false }).dxValidator({ validationRules: [] });
        $("#txtEmpleado_CiudadDoc").dxLookup({ value: "", disabled: false }).dxValidator({ validationRules: [] });
        $("#txtEmpleados_MailCorp").dxTextBox({ value: "", disabled: false }).dxValidator({ validationRules: [] });

        $("#txtEmpleado_Estado").dxRadioGroup({ value: "", disabled: false }).dxValidator({ validationRules: [] });
        $("#txtEmpleado_Sexo").dxRadioGroup({ value: "", disabled: false }).dxValidator({ validationRules: [] });
        $("#txtEmpleado_TipoId").dxLookup({ value: "", disabled: false }).dxValidator({ validationRules: [] });
        $("#txtEmpleado_Turno").dxLookup({ value: "", disabled: false }).dxValidator({ validationRules: [] });
        $("#txtEmpleado_Ciudad").dxLookup({ value: "", disabled: false }).dxValidator({ validationRules: [] });
        $("#txtEmpleado_Horas_Diaras").dxNumberBox({ value: "", disabled: false }).dxValidator({ validationRules: [] });
        $("#txtEmpleado_TipoSalario").dxLookup({ value: "", disabled: false }).dxValidator({ validationRules: [] });
        $("#txtEmpleado_ContratoActual").dxNumberBox({ value: "", disabled: false }).dxValidator({ validationRules: [] });
        $("#txtEmpleado_SubTipoCotizante").dxLookup({ value: "", disabled: false }).dxValidator({ validationRules: [] });
        $("#txtEmpleado_SalarioIntegral").dxCheckBox({ value: "", disabled: false }).dxValidator({ validationRules: [] });
        $("#txtEmpleado_SubsidioTransporte").dxCheckBox({ value: "", disabled: false }).dxValidator({ validationRules: [] });
        $("#txtEmpleado_RiesgoAFP").dxCheckBox({ value: "", disabled: false }).dxValidator({ validationRules: [] });
        $("#txtEmpleado_FormaPago").dxLookup({ value: "", disabled: false }).dxValidator({ validationRules: [] });
        $("#txtEmpleado_Cuenta").dxTextBox({ value: "", disabled: false }).dxValidator({ validationRules: [] });
        $("#txtEmpleado_TipoCuenta").dxLookup({ value: "", disabled: false }).dxValidator({ validationRules: [] });
        $("#txtEmpleado_EntidadFinanciera").dxLookup({ value: "", disabled: false }).dxValidator({ validationRules: [] });

        setTimeout(function () {
            //Enviamos el foco a la descripción del registro
            $("#txtEmpleado_Id").focus();
        }, 100);

        Proceso = "Nuevo";
        $('.validation-summary-errors').remove();

        $("#BtnGuardarEmpleado").dxButton({
            visible: true //Se agrega este proceso para validar si el usuario le dio ver o editar
        });
    }

    document.addEventListener('keyup', function (evt) {
        //Validamos tecla F2 para actualizar
        if (evt.key == 'F2' && Editar == "visibility") {
            //Validamos si la clave primaria del maestro esta llena
            if (CodigoEmpleadoGlobal != undefined && CodigoEmpleadoGlobal != "") {
                AlmacenEmpleados.byKey(CodigoEmpleadoGlobal)
					.done(function (data) {
					    EmpleadosIrAGestion();
					    $rootScope.editarEmpleado(data);
					})
					.fail(function (error) {
					    console.log(error);
					});
            }
        }
    });

    function CambiarTabEmpleados(Tab) {
        cerrarModal("panelfondoComboTabla");
        $("#tabs_Empleado_General").removeClass("active");
        $("#tabs_Empleado_content_General").removeClass("active");

        $("#tabs_Empleado_Laboral").removeClass("active");
        $("#tabs_Empleado_content_Laboral").removeClass("active");

        $("#tabs_Empleado_Pagos").removeClass("active");
        $("#tabs_Empleado_content_Pagos").removeClass("active");

        $("#tabs_Empleado_" + Tab).addClass("active");
        $("#tabs_Empleado_content_" + Tab).addClass("active");
        $("#tabs_Empleado_" + Tab).click();
    }

    SrvTiposCotizantes.ObtenerSinPermiso().then(function (cotizantes) {
        Tipos_Cotizantes = cotizantes;
    });

    /* TAB LABORAL*/
    //Cargar Grid Contratos
    //ObtenerContratos(true)
    function ObtenerContratos(empleado, solo_ver) {
        EmpleadosContratos_Storage = [];

        SrvEmpleadosContratos.ObtenerPorEmpleado(empleado).then(function (contratosEmpleado) {

            SrvDatosFijos.ConsultarTipoContrato().then(function (data) {
                Tipos_Contratos = data;
            });

            //Cargar contratos empleado en el grid
            cargarGridContratosEmpleado(contratosEmpleado, solo_ver);

            // Habilitar grid contratos empleado
            $("#gridEmpleadosContratos").dxDataGrid({
                visible: true,
                disabled: false,
            });

        });
    }

    // Función para cargar grid de listado de contratos del empleado
    function cargarGridContratosEmpleado(contratosEmpleado, solo_ver) {
        AlmacenEmpleadosContratos = new DevExpress.data.ArrayStore({
            key: "IdSeguridad",
            data: contratosEmpleado
        });

        $("#gridEmpleadosContratos").dxDataGrid({
            dataSource: AlmacenEmpleadosContratos,
            editing: {
                mode: "row",
                allowUpdating: !solo_ver,
                allowAdding: !solo_ver,
                allowDeleting: !solo_ver,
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
                fileName: "Contratos empleado",
                id: "BtnExportar",
                allowExportSelectedData: false, texts: { exportAll: "Exportar a Excel" }
            },
            rowAlternationEnabled: true,
            showRowLines: true,
            showColumnLines: true,
            showBorders: true,
            focusedRowEnabled: true,
            allowColumnResizing: true,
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
                if (e.data.IntEstado == undefined) {
                    e.data.IntEstado = 1
                }

                var ObjContratosEmpleados = ({
                    IntContrato: e.data.IntContrato,
                    StrEmpleado: Datos_Empleado_Codigo,
                    IntTipoContrato: e.data.IntTipoContrato,
                    StrTipoCotizante: e.data.StrTipoCotizante,
                    IntSalarioActual: e.data.IntSalarioActual,
                    datFecIngreso: e.data.datFecIngreso,
                    DatFecRetiro: e.data.DatFecRetiro,
                    DatVenceContrato: e.data.DatVenceContrato,
                    IntEstado: e.data.IntEstado,
                    StrMotivoRetiro: e.data.StrMotivoRetiro,
                });

                SrvEmpleadosContratos.Guardar(ObjContratosEmpleados, e.data.IntContrato).then(function (data) {
                    var nuevoContratosEmpleados = [{
                        IntContrato: e.data.IntContrato,
                        StrEmpleado: Datos_Empleado_Codigo,
                        IntTipoContrato: e.data.IntTipoContrato,
                        StrTipoCotizante: e.data.StrTipoCotizante,
                        IntSalarioActual: e.data.IntSalarioActual,
                        datFecIngreso: e.data.datFecIngreso,
                        DatFecRetiro: e.data.DatFecRetiro,
                        DatVenceContrato: e.data.DatVenceContrato,
                        IntEstado: e.data.IntEstado,
                        StrMotivoRetiro: e.data.StrMotivoRetiro,
                    }];
                });
            },
            //Actualizar
            onRowUpdating: function (e) {
                var ObjContratosEmpleadosActualizar = ({
                    IntContrato: (e.newData.IntContrato == undefined) ? e.oldData.IntContrato : e.newData.IntContrato,
                    StrEmpleado: Datos_Empleado_Codigo,
                    IntTipoContrato: (e.newData.IntTipoContrato == undefined) ? e.oldData.IntTipoContrato : e.newData.IntTipoContrato,
                    StrTipoCotizante: (e.newData.StrTipoCotizante == undefined) ? e.oldData.StrTipoCotizante : e.newData.StrTipoCotizante,
                    IntSalarioActual: (e.newData.IntSalarioActual == undefined) ? e.oldData.IntSalarioActual : e.newData.IntSalarioActual,
                    datFecIngreso: (e.newData.datFecIngreso == undefined) ? e.oldData.datFecIngreso : e.newData.datFecIngreso,
                    DatFecRetiro: (e.newData.DatFecRetiro == undefined) ? e.oldData.DatFecRetiro : e.newData.DatFecRetiro,
                    DatVenceContrato: (e.newData.DatVenceContrato == undefined) ? e.oldData.DatVenceContrato : e.newData.DatVenceContrato,
                    IntEstado: (e.newData.IntEstado == undefined) ? e.oldData.IntEstado : e.newData.IntEstado,
                    StrMotivoRetiro: (e.newData.StrMotivoRetiro == undefined) ? e.oldData.StrMotivoRetiro : e.newData.StrMotivoRetiro,
                });

                SrvEmpleadosContratos.Editar(e.oldData.IntContrato, ObjContratosEmpleadosActualizar).then(function (data) {
                    var ContratosEmpleadosActualizado = {
                        IntContrato: e.newData.IntContrato,
                        StrEmpleado: Datos_Empleado_Codigo,
                        IntTipoContrato: e.newData.IntTipoContrato,
                        StrTipoCotizante: e.newData.StrTipoCotizante,
                        IntSalarioActual: e.newData.IntSalarioActual,
                        datFecIngreso: e.newData.datFecIngreso,
                        DatVenceContrato: e.newData.DatVenceContrato,
                        DatFecRetiro: e.newData.DatFecRetiro,
                        IntEstado: e.newData.IntEstado,
                        StrMotivoRetiro: e.newData.StrMotivoRetiro,
                    }
                })
            },
            //Eliminar
            onRowRemoved: function (e) {
                SrvEmpleadosContratos.Eliminar(e.data.IntContrato, Datos_Empleado_Codigo).then(function (Data) {
                    AlmacenEmpleadosContratos.push([{
                        type: "remove",
                        key: Data.IdSeguridad
                    }]);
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
                            ObtenerContratos(Datos_Empleado_Codigo, solo_ver);
                        }
                    }
                })
            },
            columns: [
                {
                    caption: "Contrato",
                    dataField: "IntContrato",
                    dataType: "int",
                    width: "10%",
                    validationRules: [{ type: "required", message: 'Contrato requerido.', }],
                },
                {
                    caption: "Tipo de contrato",
                    dataField: "IntTipoContrato",
                    dataType: "int",
                    width: "10%",
                    placeholder: "Seleccione un contrato",
                    validationRules: [{ type: "required", message: 'Tipo de contrato requerido.', }],
                    lookup: {
                        dataSource: Tipos_Contratos,
                        displayExpr: "Descripcion",
                        valueExpr: "Codigo"
                    },
                },
                {
                    caption: "Cotizante",
                    dataField: "StrTipoCotizante",
                    dataType: "string",
                    width: "15%",
                    validationRules: [{ type: "required", message: 'Tipo de contizante requerido.', }],
                    editCellTemplate: PlantillaEditorCuadroDesplegable,
                    lookup: {
                        dataSource: Tipos_Cotizantes,
                        valueExpr: "Codigo",
                        displayExpr: "Descripcion",
                    },
                },
                {
                    caption: "Salario",
                    dataField: "IntSalarioActual",
                    format: "#,##0.00",
                    dataType: "decimal",
                    width: "10%",
                    validationRules: [{ type: "required", message: 'El salario es requerido.', }],
                },
                {
                    caption: "Fecha de ingreso",
                    dataField: "datFecIngreso",
                    format: "yyyy-MM-dd",
                    dataType: "date",
                    width: "10%",
                    validationRules: [{ type: "required", message: 'Fecha de ingreso requerida.', }],
                },
                {
                    caption: "Fecha final",
                    dataField: "DatVenceContrato",
                    format: "yyyy-MM-dd",
                    dataType: "date",
                    width: "10%",
                },
                {
                    caption: "Fecha de retiro",
                    dataField: "DatFecRetiro",
                    format: "yyyy-MM-dd",
                    dataType: "date",
                    width: "10%",
                },
                {
                    caption: "Estado",
                    dataField: "IntEstado",
                    dataType: "int",
                    width: "10%",
                    value: 1,
                    //validationRules: [{ type: "required", message: 'Es requerido el estado.', }],
                },
                {
                    caption: "Motivo de retiro",
                    dataField: "StrMotivoRetiro",
                    dataType: "string",
                    width: "10%",
                }
            ]
        });
    }

    function PlantillaEditorCuadroDesplegable(cellElement, cellInfo) {
        return $("<div>").dxDropDownBox({
            dropDownOptions: { width: 500 },
            placeholder: "Seleccione un cotizante",
            dataSource: Tipos_Cotizantes,
            value: cellInfo.value,
            displayExpr: "Descripcion",
            valueExpr: "Codigo",
            contentTemplate: function (e) {
                return $("<div>").dxDataGrid({
                    keyExpr: "Codigo",
                    dataSource: Tipos_Cotizantes,
                    remoteOperations: true,
                    columns: ["Descripcion"],
                    hoverStateEnabled: true,
                    scrolling: { mode: "virtual" },
                    height: 230,
                    selection: { mode: "single" },
                    selectedRowKeys: [cellInfo.value],
                    focusedRowEnabled: true,
                    focusedRowKey: cellInfo.value,
                    onSelectionChanged: function (selectionChangedArgs) {
                        e.component.option("value", selectionChangedArgs.selectedRowKeys[0]);
                        cellInfo.setValue(selectionChangedArgs.selectedRowKeys[0]);
                        if (selectionChangedArgs.selectedRowKeys.length > 0) {
                            e.component.close();
                        }
                    }

                });
            },
        });

    }

    /* TAB NOMINA*/
    //Cargar Grid Pagos

    function ObtenerNetosPorEmpleado(empleado) {
        Netos_Storage = [];

        SrvNetos.ObtenerNetosPorEmpleado(empleado).then(function (response) {

            AlmacenNetos = new DevExpress.data.ArrayStore({
                key: "IdSeguridad",
                data: response
            });

            //Cargar Grid gridPagos
            $("#gridEmpleadosPagos").dxDataGrid({
                dataSource: {
                    store: AlmacenNetos,
                    reshapeOnPush: true
                },
                "export": {
                    enabled: true,
                    fileName: "Pagos",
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
                onToolbarPreparing: function (e) {
                    var dataGrid = e.component;

                    e.toolbarOptions.items.unshift({

                        location: "after",
                        widget: "dxButton",
                        options: {
                            icon: "refresh", elementAttr: { title: "Actualizar" },
                            onClick: function () {
                                ObtenerNetosPorEmpleado(empleado);
                            }
                        }
                    })
                },

                columns: [

                    {
                        caption: "Contrato",
                        dataField: "IntContrato",
                        dataType: "int"

                    }, {
                        caption: "Año",
                        dataField: "IntAno",
                        dataType: "int"

                    }, {
                        caption: "Periodo",
                        dataField: "IntPeriodo",
                        dataType: "int"

                    }, {
                        caption: "Devengados",
                        dataField: "intValorPagos",
                        format: "#,##0.00",
                        dataType: "decimal"

                    }, {

                        caption: "Deducciones",
                        dataField: "intValorDeducciones",
                        format: "#,##0.00",
                        dataType: "decimal"

                    }, {

                        caption: "Neto",
                        dataField: "intValorNetos",
                        format: "#,##0.00",
                        dataType: "decimal"

                    }]
            });


        });

    }
});

// Enfocar registro agregado
function enfocarRegistro(registro) {
    setTimeout(function () {
        $("#gridEmpleados").dxDataGrid({ focusedRowKey: registro });
    }, 500);
}

var lista_tipos_cuenta = [
    { Codigo: 1, Descripcion: 'Corriente', },
    { Codigo: 2, Descripcion: 'Ahorros', },
    { Codigo: 3, Descripcion: 'Virtual', },
];

// Datos campo Sexo.
var sexo_empleado = [
    { Codigo: 1, Descripcion: 'Hombre', },
    { Codigo: 0, Descripcion: 'Mujer', }
];

//Campo IntEstado.
var datos_estado = [
    { Codigo: 1, Descripcion: 'Activo', },
    { Codigo: 0, Descripcion: 'Inactivo', }
];

/*Desplegables de la grid contratos*/
//Desplegable de Tipo de contrato.
var Tipos_Contratos = [
    { Codigo: 1, Descripcion: 'Indefinido', },
    { Codigo: 2, Descripcion: 'Fijo', },
    { Codigo: 3, Descripcion: 'Terminación de Obra', },
    { Codigo: 4, Descripcion: 'Convenio ejecución sindical', },
];

//Gestionar consulta y edición
function EmpleadosIrAConsulta() {
    $("#PnlGridEmpleados").show();
    $("#PnlGestionEmpleados").hide();
}

function EmpleadosIrAGestion() {
    $("#PnlGridEmpleados").hide();
    $("#PnlGestionEmpleados").show();
}
