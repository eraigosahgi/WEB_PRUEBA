var Agregar = false;
var Editar = false;
var Eliminar = false;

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
var Datos_Empleado_Codigo = "",
    Datos_Empleado_Nombre = "",
    Datos_Empleado_PApellido = "",
    Datos_Empleado_SApellido = "",
    Datos_Empleado_PNombre = "",
    Datos_Empleado_SNombre = "",
    Datos_Empleado_Direccion = "",
    Datos_Empleado_Mail = "",
    Datos_Empleado_Estado = 0,
    Datos_Empleado_IntHorasDia = 0,
    Datos_Empleado_StrTipoSalario = "",
    Datos_Empleado_IntContratoActual = 0;
    Datos_Empleado_IntSubTipoCotizante = 0;
    Datos_Empleado_IntSalarioIntegral = 0;
    Datos_Empleado_IntPagaTransporte = 0;
    Datos_Empleado_IntRiesgoAFP = 0;
    Datos_Empleado_Cuenta = "";
    Datos_Empleado_TipoCuenta = 0;
    Datos_IdSeguridad = "";
    Proceso = "Nuevo";


//Cotrolador de Consulta de Grid
app.controller('ConsultaEmpleadosController', function ConsultaEmpleadosController($scope, $rootScope, $location, SrvEmpleados) {

    //Se definen titulos para la pagina y su ubicación
    $('#lbltituloPagina').text("Maestro de Empleados");
    $('#lblRutaPagina').text("Empleados");

    ObtenerEmpleados();

    function ObtenerEmpleados() {
        Empleados_Storage = [];

        SrvEmpleados.Obtener().then(function (response) {

            Eliminar = response.Eliminar;
            Agregar = response.Ingresar;
            Editar = response.Editar
            AlmacenEmpleados = new DevExpress.data.ArrayStore({
                key: "StrIdEmpleado",
                data: response.Datos
            });

            //Cargar Grid
            $("#gridEmpleados").dxDataGrid({
                dataSource: {
                    store: AlmacenEmpleados,
                    reshapeOnPush: true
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
                    title: "Selector de Columnas"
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
                                    visible: Agregar,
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
                    width: "auto",
                    cellTemplate: function (container, options) {



                        Editar = (Editar == true || Editar == "visibility") ? "visibility" : "hidden";
                        Eliminar = (Eliminar == true || Eliminar == "visibility") ? "visibility" : "hidden";

                        $("<div>")
                            .append(
                                $("<a style='display: inline-block; text-decoration: none;  margin-right:10px; visibility:" + Editar + " '  title='Editar' class='dx-link dx-link-edit dx-icon-edit' ></a>&nbsp;&nbsp; ").dxButton({
                                    elementAttr: { title: "Editar" },
                                    onClick: function () {
                                        EmpleadosIrAGestion();
                                        $rootScope.editarEmpleado(options.data);
                                    }
                                }).removeClass("dx-button dx-button-normal dx-widget")
                        )
                        .append(
                                $("<a style='display: inline-block; text-decoration: none; visibility:" + Eliminar + "' class='dx-link dx-link-delete dx-icon-trash'></a>&nbsp;&nbsp;").dxButton({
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
                    caption: "Codigo",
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
            LoadSwalBasic('success', 'Notificación', 'Registro eliminado correctamente.', 'btn btn-success', 'Aceptar');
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
app.controller('GestionEmpleadosController', function GestionEmpleadosController($scope, $rootScope, $location, SrvEmpleados, SrvComboTabla, SrvDatosFijos, SrvEmpleadosContratos, SrvNetos, SrvTiposCotizantes) {


    var GrupoValidarEmpleadoGestion = "ValidarGestionEmpleados";
    $("#summary_Empleados").dxValidationSummary(
	{
	    validationGroup: GrupoValidarEmpleadoGestion
	});


    $("#txtEmpleado_Id").dxTextBox({
        tabIndex: 0,
        name: "controltxtEmpleado_Id",
        onValueChanged: function (data) {
            Datos_Empleado_Codigo = data.value;
        }
    , onFocusOut: function (data) {
        if (Proceso == "Nuevo") {
            MaestroExiste(AlmacenEmpleados, "StrIdEmpleado", "StrNombre", data.component._changedValue);
        }
    }
    }).dxValidator({
        validationGroup: GrupoValidarEmpleadoGestion,
        validationRules: [{
            type: "required",
            message: "La identificación es requerida."
        }, {
            type: "stringLength",
            max: 50,
            min: 6,
            message: "El número de identificación no puede ser mayor a 50 digitos ni menor a 6."
        }]
    });

    $("#txtEmpleado_Nombre").dxTextBox({
        //tabIndex: 1,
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
		    message: "El nombre no permite más de 50 caracteres"
		}]

    });

    SrvComboTabla.ObtenerFiltro({
        Nombre: 'TipoId',
        urlapi: '/api/DatosFijos/TipoIdentificacion/',
        ValidarVacio: true,
        index: 1,
        LargoCodigo: 3,
        LargoTexto: 9,
        Grupo_Validacion: GrupoValidarEmpleadoGestion,
    }).then(function (Datos) {
        $scope.txtEmpleado_Tipo_Id = Datos;
    });


    $("#txtEmpleado_PApellido").dxTextBox({
        tabIndex: 2,
        name: "controltxtEmpleado_Empleado_PApellido",
        onValueChanged: function (data) {
            Datos_Empleado_PApellido = data.value;
            Concatenar();
        }
    }).dxValidator({
        validationGroup: GrupoValidarEmpleadoGestion,
        validationRules: [{
            type: "required",
            message: "El primer apellido es requerido."
        }]
    });

    $("#txtEmpleado_SApellido").dxTextBox({
        tabIndex: 3,
        name: "controltxtEmpleado_Empleado_SApellido",
        onValueChanged: function (data) {
            Datos_Empleado_SApellido = data.value;
            Concatenar();
        }
    });

    $("#txtEmpleado_PNombre").dxTextBox({
        tabIndex: 4,
        name: "controltxtEmpleado_Empleado_PNombre",
        onValueChanged: function (data) {
            Datos_Empleado_PNombre = data.value;
            Concatenar();
        }
    }).dxValidator({
        validationGroup: GrupoValidarEmpleadoGestion,
        validationRules: [{
            type: "required",
            message: "El primer nombre es requerido."
        }]
    });

    $("#txtEmpleado_SNombre").dxTextBox({
        tabIndex: 5,
        name: "controltxtEmpleado_Empleado_SNombre",
        onValueChanged: function (data) {
            Datos_Empleado_SNombre = data.value;
            Concatenar();
        }
    });


    $("#txtEmpleado_Direccion").dxTextBox({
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

    $("#txtEmpleados_Mail").dxTextBox({
        tabIndex: 7,
        name: "controltxtEmpleado_Mail",
        onValueChanged: function (data) {
            Datos_Empleado_Mail = data.value;
        }
    }).dxValidator({
        validationGroup: GrupoValidarEmpleadoGestion,
        validationRules: [{
            type: "stringLength",
            max: 200,
            min: 0,
            message: "El correo electrónico no puede ser menor a 200 caracteres."
        }]
    });


    $("#txtEmpleado_Estado").dxRadioGroup({
        tabIndex: 8,
        items: datos_Empleado_Estado,
        layout: "horizontal",
        displayExpr: "Descripcion",
        valueExpr: "Codigo",
        onValueChanged: function (data) {
            Datos_Empleado_Estado = data.value;
        },
        onContentReady: function (e) {
            $('#txtEmpleado_Estado').keydown(function (data) {
                if (data.keyCode == 13 || data.keyCode == 113) {
                    CambiarTabEmpleados("Laboral");
                    setTimeout(function (e) {
                        $("#txt_filtro_Turno").focus();
                    }, 400);

                }
            });
        }
    });



    /*  LABORAL  */

    SrvComboTabla.ObtenerFiltro({
        Titulo: 'Turno',
        Nombre: 'Turno',
        urlapi: 'api/Turnos/Consultar?valida_permiso=false',
        ValidarVacio: true,
        index: 9,
        LargoCodigo: 3,
        LargoTexto: 9,
        Grupo_Validacion: GrupoValidarEmpleadoGestion,
    }).then(function (Datos) {
        $scope.txtEmpleado_Turno = Datos;

    });


    SrvComboTabla.ObtenerFiltro({
        Nombre: 'Ciudad',
        urlapi: '/api/Ciudades/Consultar?valida_permiso=false',
        ValidarVacio: true,
        index: 10,
        LargoCodigo: 3,
        LargoTexto: 9,
        Grupo_Validacion: GrupoValidarEmpleadoGestion,
    }).then(function (Datos) {
        $scope.txtEmpleado_Ciudad = Datos;
    });



    $("#txtEmpleado_Horas_Diaras").dxNumberBox({
        tabIndex: 11,
        name: "Horas Diaras",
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


    SrvDatosFijos.ConsultarTiposEmpleados().then(function (Datos) {
        $("#txtEmpleado_TipoSalario").dxSelectBox({
            tabIndex: 12,
            dataSource: Datos,
            displayExpr: "Descripcion",
            valueExpr: "Codigo",
            value: 0,
            searchEnabled: true,
            onValueChanged: function (data) {
                Datos_Empleado_StrTipoSalario = data.value;

            }
        });

    });

    $("#txtEmpleado_ContratoActual").dxNumberBox({
        tabIndex: 13,
        name: "Contrato Actual",
        onValueChanged: function (data) {
            Datos_Empleado_IntContratoActual = data.value;
        }
    });

    SrvDatosFijos.ConsultarTipoEmpleado().then(function (Datos) {
        $("#txtEmpleado_SubTipoCotizante").dxSelectBox({
            tabIndex: 14,
            dataSource: Datos,
            displayExpr: "Descripcion",
            valueExpr: "Codigo",
            value: 0,
            searchEnabled: true,
            onValueChanged: function (data) {
                Datos_Empleado_IntSubTipoCotizante = data.value;

            }
        });

    });


    $("#txtEmpleado_SalarioIntegral").dxCheckBox({
        tabIndex: 15,
        value: false,
        text: 'Salario Integral',
        onValueChanged: function (data) {
            Datos_Empleado_IntSalarioIntegral = (data.value) ? 1 : 0;
        }
    });

    $("#txtEmpleado_SubsidioTransporte").dxCheckBox({
        tabIndex: 16,
        value: false,
        text: 'Subsidio Transporte',
        onValueChanged: function (data) {
            Datos_Empleado_IntPagaTransporte = (data.value) ? 1 : 0;
        }
    });


    $("#txtEmpleado_RiesgoAFP").dxCheckBox({
        tabIndex: 17,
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

    /* NOMINA */
    SrvComboTabla.ObtenerFiltro({
        Nombre: 'FormaPago',
        urlapi: '/api/FormasPago/Consultar?valida_permiso=false',
        ValidarVacio: true,
        index: 18,
        LargoCodigo: 3,
        LargoTexto: 9,
        Grupo_Validacion: GrupoValidarEmpleadoGestion,
    }).then(function (Datos) {
        $scope.txtEmpleado_FormaPago = Datos;
    });


    $("#txtEmpleado_Cuenta").dxTextBox({
        tabIndex: 19,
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



    SrvDatosFijos.ConsultarTipoEmpleados().then(function (Datos) {
        $("#txtEmpleado_TipoCuenta").dxSelectBox({
            tabIndex: 20,
            dataSource: Datos,
            displayExpr: "Descripcion",
            valueExpr: "Codigo",
            value: 0,
            searchEnabled: true,
            onValueChanged: function (data) {
                Datos_Empleado_TipoCuenta = data.value;

            }
        });
    });


    SrvComboTabla.ObtenerFiltro({
        Nombre: 'EntidadFinanciera',
        urlapi: '/api/EntidadesFinancieras/Consultar?valida_permiso=false',
        ValidarVacio: true,
        index: 21,
        LargoCodigo: 3,
        LargoTexto: 9,
        Grupo_Validacion: GrupoValidarEmpleadoGestion,
    }).then(function (Datos) {
        $scope.txtEmpleado_EntidadFinanciera = Datos;
    });


    //Botón guardar
    $("#BtnGuardarEmpleado").dxButton({
        tabIndex: 22,
        icon: 'save',
        text: "Guardar",
        type: "default",
        validationGroup: GrupoValidarEmpleadoGestion,
        onClick: function (e) {
            var result = e.validationGroup.validate();
            if (result.isValid) {
                GuardarEmpleado();
            }
        }

    });

    $("#BtnCancelarEmpleado").dxButton({
        icon: "close",
        tabIndex: 23,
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
                StrTipoId: txt_hgi_TipoId,
                StrPApellido: Datos_Empleado_PApellido,
                StrSApellido: Datos_Empleado_SApellido,
                StrPNombre: Datos_Empleado_PNombre,
                StrSNombre: Datos_Empleado_SNombre,
                StrDireccion: Datos_Empleado_Direccion,
                StrMail: Datos_Empleado_Mail,
                IntEstado: Datos_Empleado_Estado,
                IntTurno: txt_hgi_Turno,
                StrCiudadLab: txt_hgi_Ciudad,
                IntHorasDia: Datos_Empleado_IntHorasDia,
                StrTipoSalario: Datos_Empleado_StrTipoSalario,
                IntContratoActual: Datos_Empleado_IntContratoActual,
                IntSubTipoCotizante: Datos_Empleado_IntSubTipoCotizante,
                IntSalarioIntegral: Datos_Empleado_IntSalarioIntegral,
                IntPagaTransporte: Datos_Empleado_IntPagaTransporte,
                IntRiesgoAFP: Datos_Empleado_IntRiesgoAFP,
                InTFormaPago: txt_hgi_FormaPago,
                StrCuentaBancaria: Datos_Empleado_Cuenta,
                IntTipoCuenta: Datos_Empleado_TipoCuenta,
                StrEntidadF: txt_hgi_EntidadFinanciera,
                IdSeguridad: Datos_IdSeguridad


            });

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
                    IdSeguridad: CodigoEmpleadoGlobal


                }];


                CodigoEmpleadoGlobal = data.Datos.IdSeguridad;
                $rootScope.cargarEmpleados(NuevoEmpleado);
                FocoRegistro(data.Datos.StrIdEmpleado);


                $("#gridEmpleados").dxDataGrid("instance").refresh();
                $("#gridEmpleados").dxDataGrid("instance").focus();

                EmpleadosIrAConsulta();
                LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');

            }, function (response) {
                $('#txtEmpleado_Id').focus();
            });
        }
        //Editar
        if (Proceso == "Editar") {

            var ObjActualizarEmpleados = ({

                StrIdEmpleado: Datos_Empleado_Codigo,
                StrNombre: Datos_Empleado_Nombre,
                StrTipoId: txt_hgi_TipoId,
                StrPApellido: Datos_Empleado_PApellido,
                StrSApellido: Datos_Empleado_SApellido,
                StrPNombre: Datos_Empleado_PNombre,
                StrSNombre: Datos_Empleado_SNombre,
                StrDireccion: Datos_Empleado_Direccion,
                StrMail: Datos_Empleado_Mail,
                IntEstado: Datos_Empleado_Estado,
                IntTurno: txt_hgi_Turno,
                StrCiudadLab: txt_hgi_Ciudad,
                IntHorasDia: Datos_Empleado_IntHorasDia,
                StrTipoSalario: Datos_Empleado_StrTipoSalario,
                IntContratoActual: Datos_Empleado_IntContratoActual,
                IntSubTipoCotizante: Datos_Empleado_IntSubTipoCotizante,
                IntSalarioIntegral: Datos_Empleado_IntSalarioIntegral,
                IntPagaTransporte: Datos_Empleado_IntPagaTransporte,
                IntRiesgoAFP: Datos_Empleado_IntRiesgoAFP,
                InTFormaPago: txt_hgi_FormaPago,
                StrCuentaBancaria: Datos_Empleado_Cuenta,
                IntTipoCuenta: Datos_Empleado_TipoCuenta,
                StrEntidadF: txt_hgi_EntidadFinanciera,
                IdSeguridad: Datos_IdSeguridad


            });

            SrvEmpleados.Editar(ObjActualizarEmpleados).then(function (data) {

                var EmpleadoActualizado =


                                {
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
                                    IdSeguridad: CodigoEmpleadoGlobal

                                }



                //Si solo cambio datos de el empleado, entonces solo hacemos update
                AlmacenEmpleados.push([{
                    type: "update",
                    key: data.Datos.StrIdEmpleado,
                    data: EmpleadoActualizado
                }]);

                LimpiarEmpleados();
                FocoRegistro(data.Datos.StrIdEmpleado);
                $("#gridEmpleados").dxDataGrid("instance").refresh();
                $("#gridEmpleados").dxDataGrid("instance").focus();
                //Cierro la vista modal			
                //cerrarModal('modal_Empleados');
                $("#PnlGridEmpleados").show();
                $("#PnlGestionEmpleados").hide();
                LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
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

        //Ocultar grid Contratos (tab Laboral)
        $("#gridEmpleadosContratos").hide();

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

    $rootScope.editarEmpleado = function (data) {

        CodigoEmpleadoGlobal = data.IdSeguridad;

        Proceso = "Editar";
        //Deshabilitamos el control de cogido
        $("#txtEmpleado_Id").dxTextBox({ disabled: true });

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

        LimpiarContratosEmpleados(data.StrIdEmpleado);
        LimpiarNetos(data.StrIdEmpleado, data.IntContratoActual);


        /*Campos*/

        $("#txtEmpleado_Id").dxTextBox({ value: data.StrIdEmpleado });
        $("#txtEmpleado_Nombre").dxTextBox({ value: data.StrNombre });
        $("#txtEmpleado_PApellido").dxTextBox({ value: data.StrPApellido });
        $("#txtEmpleado_SApellido").dxTextBox({ value: data.StrSApellido });
        $("#txtEmpleado_PNombre").dxTextBox({ value: data.StrPNombre });
        $("#txtEmpleado_SNombre").dxTextBox({ value: data.StrSNombre });
        $("#txtEmpleado_Direccion").dxTextBox({ value: data.StrDireccion });
        $("#txtEmpleados_Mail").dxTextBox({ value: data.StrMail });
        $("#txtEmpleado_Estado").dxRadioGroup({ value: data.IntEstado });
        Set_TipoId(data.StrTipoId);
        Set_Turno((data.IntTurno == 0) ? "0" : data.IntTurno);
        Set_Ciudad(data.StrCiudadLab);
        $("#txtEmpleado_Horas_Diaras").dxNumberBox({ value: data.IntHorasDia });
        $("#txtEmpleado_TipoSalario").dxSelectBox({ value: data.StrTipoSalario });
        $("#txtEmpleado_ContratoActual").dxNumberBox({ value: data.IntContratoActual });
        $("#txtEmpleado_SubTipoCotizante").dxSelectBox({ value: data.IntSubTipoCotizante });
        $("#txtEmpleado_SalarioIntegral").dxCheckBox({ value: data.IntSalarioIntegral });
        $("#txtEmpleado_SubsidioTransporte").dxCheckBox({ value: data.IntPagaTransporte });
        $("#txtEmpleado_RiesgoAFP").dxCheckBox({ value: data.IntRiesgoAFP });
        Set_FormaPago((data.InTFormaPago == 0) ? "0" : data.InTFormaPago);
        $("#txtEmpleado_Cuenta").dxTextBox({ value: data.StrCuentaBancaria });
        $("#txtEmpleado_TipoCuenta").dxSelectBox({ value: data.IntTipoCuenta });
        Set_EntidadFinanciera(data.StrEntidadF);

        setTimeout(function () {
            //Enviamos el foco a la descripción del registro
            $("input[name=txt_filtro_TipoId]").focus();
        }, 500);
    }

    LimpiarEmpleados = function () {

        $("#txtEmpleado_Id").dxTextBox({ disabled: false, value: "" });
        $("#txtEmpleado_Nombre").dxTextBox({ value: "" });
        $("#txtEmpleado_PApellido").dxTextBox({ value: "" });
        $("#txtEmpleado_SApellido").dxTextBox({ value: "" });
        $("#txtEmpleado_PNombre").dxTextBox({ value: "" });
        $("#txtEmpleado_SNombre").dxTextBox({ value: "" });
        $("#txtEmpleado_Direccion").dxTextBox({ value: "" });
        $("#txtEmpleados_Mail").dxTextBox({ value: "" });
        $("#txtEmpleado_Estado").dxRadioGroup({ value: false });
        Set_TipoId("");
        Set_Turno("");
        Set_Ciudad("");
        $("#txtEmpleado_Horas_Diaras").dxNumberBox({ value: "" });
        $("#txtEmpleado_TipoSalario").dxSelectBox({ value: false });
        $("#txtEmpleado_ContratoActual").dxNumberBox({ value: "" });
        $("#txtEmpleado_SubTipoCotizante").dxSelectBox({ value: false });
        $("#txtEmpleado_SalarioIntegral").dxCheckBox({ value: "" });
        $("#txtEmpleado_SubsidioTransporte").dxCheckBox({ value: "" });
        $("#txtEmpleado_RiesgoAFP").dxCheckBox({ value: "" });
        Set_FormaPago("");
        $("#txtEmpleado_Cuenta").dxTextBox({ value: "" });
        $("#txtEmpleado_TipoCuenta").dxSelectBox({ value: false });
        Set_EntidadFinanciera("");



        setTimeout(function () {
            //Enviamos el foco a la descripción del registro
            $("input[name=controltxtEmpleado_Id]").focus();
        }, 100);

        Proceso = "Nuevo";
        $('.validation-summary-errors').remove();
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


    /* TAB LABORAL*/
    //Cargar Grid Contratos

    function LimpiarContratosEmpleados(empleado) {
        EmpleadosContratos_Storage = [];

        AlmacenEmpleadosContratos = new DevExpress.data.ArrayStore({
            key: "IdSeguridad",
            data: []
        });
        $("#gridEmpleadosContratos").dxDataGrid({
            dataSource: {
                store: AlmacenEmpleadosContratos,
                reshapeOnPush: true
            },
            "export": {
                enabled: true,
                fileName: "Contratos",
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
                            ObtenerContratos(empleado);
                        }
                    }
                })
            },

            columns: [
                      {
                          caption: "Tipo Contrato",
                          dataField: "IntTipoContrato",
                          dataType: "int",
                          width: "10%"

                      }, {
                          caption: "Cotizante",
                          dataField: "StrTipoCotizante",
                          dataType: "string",
                          width: "10%"

                      }, {

                          caption: "Salario",
                          dataField: "IntSalarioActual",
                          format: "#,##0.00",
                          dataType: "decimal"

                      }, {

                          caption: "Fecha Ingreso",
                          dataField: "datFecIngreso",
                          format: "yyyy-MM-dd",
                          dataType: "date"


                      }, {

                          caption: "Fecha Final",
                          dataField: "DatVenceContrato",
                          format: "yyyy-MM-dd",
                          dataType: "date"

                      }, {

                          caption: "Fecha Retiro",
                          dataField: "DatFecRetiro",
                          format: "yyyy-MM-dd",
                          dataType: "date"

                      }, {

                          caption: "Estado",
                          dataField: "IntEstado",
                          dataType: "int"

                      }, {
                          caption: "Motivo Retiro",
                          dataField: "StrMotivoRetiro",
                          dataType: "string"
                      }]

        });
    }

    function ObtenerContratos(empleado) {
        EmpleadosContratos_Storage = [];

        SrvEmpleadosContratos.ObtenerPorEmpleado(empleado).then(function (response) {


            SrvDatosFijos.ConsultarTipoContrato().then(function (data) {
                Tipos_Contratos = data;

            });

            SrvTiposCotizantes.ObtenerSinPermiso().then(function (data) {
                //Tipos_Cotizantes = data;

            });

            //AlmacenEmpleadosContratos = new DevExpress.data.ArrayStore({
            //    key: "IdSeguridad",
            //    data: response
            //});

            //Cargar Grid gridContratos

            $("#gridEmpleadosContratos").dxDataGrid({
                dataSource: response,
                editing: {

                    mode: "row",
                    allowUpdating: true,
                    allowAdding: true,
                    allowDeleting: true,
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
                    fileName: "Contratos",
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
                // Insertar
                onRowInserting: function (e) {


                    var ObjContratosEmpleados = ({

                        IntTipoContrato: e.data.IntTipoContrato,
                        StrTipoCotizante: e.data.StrTipoCotizante,
                        IntSalarioActual: e.data.IntSalarioActual,
                        datFecIngreso: e.data.datFecIngreso,
                        DatFecRetiro: e.data.DatFecRetiro,
                        DatVenceContrato: e.data.DatVenceContrato,
                        IntEstado: e.data.IntEstado,
                        StrMotivoRetiro: e.data.StrMotivoRetiro,


                    });

                    SrvEmpleadosContratos.Guardar(ObjContratosEmpleados).then(function (data) {

                        var nuevoContratosEmpleados = [
                    {

                        StrTipoCotizante: e.data.StrTipoCotizante,
                        IntSalarioActual: e.data.IntSalarioActual,
                        datFecIngreso: e.data.datFecIngreso,
                        DatFecRetiro: e.data.DatFecRetiro,
                        DatVenceContrato: e.data.DatVenceContrato,
                        IntEstado: e.data.IntEstado,
                        StrMotivoRetiro: e.data.StrMotivoRetiro,

                    }];

                        LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');

                    });
                },

                //Actualizar
                onRowUpdating: function (e) {

                    var ObjContratosEmpleadosActualizar = ({

                        IntTipoContrato: (e.newData.IntTipoContrato == undefined) ? e.oldData.IntTipoContrato : e.newData.IntTipoContrato,
                        StrTipoCotizante: (e.newData.StrTipoCotizante == undefined) ? e.oldData.StrTipoCotizante : e.newData.StrTipoCotizante,
                        IntSalarioActual: (e.newData.IntSalarioActual == undefined) ? e.oldData.IntSalarioActual : e.newData.IntSalarioActual,
                        datFecIngreso: (e.newData.datFecIngreso == undefined) ? e.oldData.datFecIngreso : e.newData.datFecIngreso,
                        DatFecRetiro: (e.newData.DatFecRetiro == undefined) ? e.oldData.DatFecRetiro : e.newData.DatFecRetiro,
                        DatVenceContrato: (e.newData.DatVenceContrato == undefined) ? e.oldData.DatVenceContrato : e.newData.DatVenceContrato,
                        IntEstado: (e.newData.IntEstado == undefined) ? e.oldData.IntEstado : e.newData.IntEstado,
                        StrMotivoRetiro: (e.newData.StrMotivoRetiro == undefined) ? e.oldData.StrMotivoRetiro : e.newData.StrMotivoRetiro,



                    })

                    SrvEmpleadosContratos.Editar(e.oldData.IntTipoContrato, ObjContratosEmpleadosActualizar).then(function (data) {

                        var ContratosEmpleadosActualizado =

                               {

                                   IntTipoContrato: e.newData.IntTipoContrato,
                                   StrTipoCotizante: e.newData.StrTipoCotizante,
                                   IntSalarioActual: e.newData.IntSalarioActual,
                                   datFecIngreso: e.newData.datFecIngreso,
                                   DatVenceContrato: e.newData.DatVenceContrato,
                                   DatFecRetiro: e.newData.DatFecRetiro,
                                   IntEstado: e.newData.IntEstado,
                                   StrMotivoRetiro: e.newData.StrMotivoRetiro,

                               }

                        LoadSwalBasic('success', 'Notificación', 'Registro modificado correctamente.', 'btn btn-success', 'Aceptar');
                    })
                },

                //Eliminar
                onRowRemoved: function (e) {
                    SrvEmpleadosContratos.Eliminar(e.data.IntTipoContrato).then(function (Data) {
                        AlmacenEmpleadosContratos.push([{
                            type: "remove",
                            key: Data.IdSeguridad

                        }]);

                        LoadSwalBasic('success', 'Notificación', 'Registro eliminado correctamente.', 'btn btn-success', 'Aceptar');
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
                                ObtenerContratos(empleado);
                            }
                        }
                    })
                },

                columns: [
                      {
                          caption: "Tipo Contrato",
                          dataField: "IntTipoContrato",
                          dataType: "int",
                          width: "10%",
                          validationRules: [{ type: "required", message: 'Es obligatorio selecconar el tipo de contrato', }],
                          lookup: {
                              dataSource: Tipos_Contratos,
                              displayExpr: "Descripcion",
                              valueExpr: "Codigo"
                          },

                      }, {
                          caption: "Cotizante",
                          dataField: "StrTipoCotizante",
                          dataType: "string",
                          width: "10%",
                          validationRules: [{ type: "required", message: 'Es obligatorio selecconar el tipo de contizante.', }],
                          lookup: {
                              dataSource: Tipos_Cotizantes,
                              displayExpr: "Descripcion",
                              valueExpr: "Codigo"
                          },

                      }, {

                          caption: "Salario",
                          dataField: "IntSalarioActual",
                          format: "#,##0.00",
                          dataType: "decimal",
                          validationRules: [{ type: "required", message: 'Es requerido ingresar el salario.', }],

                      }, {

                          caption: "Fecha Ingreso",
                          dataField: "datFecIngreso",
                          format: "yyyy-MM-dd",
                          dataType: "date",
                          validationRules: [{ type: "required", message: 'Es requerida la fecha de ingreso.', }],


                      }, {

                          caption: "Fecha Final",
                          dataField: "DatVenceContrato",
                          format: "yyyy-MM-dd",
                          dataType: "date"

                      }, {

                          caption: "Fecha Retiro",
                          dataField: "DatFecRetiro",
                          format: "yyyy-MM-dd",
                          dataType: "date"

                      }, {

                          caption: "Estado",
                          dataField: "IntEstado",
                          dataType: "int",
                          validationRules: [{ type: "required", message: 'Es requerido el estado.', }],

                      }, {
                          caption: "Motivo Retiro",
                          dataField: "StrMotivoRetiro",
                          dataType: "string"
                      }]

            });

        });

    }



    /* TAB NOMINA*/
    //Cargar Grid Pagos

    function LimpiarNetos(empleado, contrato) {
        Netos_Storage = [];

        AlmacenNetos = new DevExpress.data.ArrayStore({
            key: "IdSeguridad",
            data: []
        });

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
                            ObtenerNetosPorEmpleado(empleado, contrato);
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

    }

    function ObtenerNetosPorEmpleado(empleado, contrato) {
        Netos_Storage = [];

        SrvNetos.ObtenerNetosPorEmpleado(empleado, contrato).then(function (response) {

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
                                ObtenerNetosPorEmpleado(empleado, contrato);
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

//Campo IntEstado.
var datos_Empleado_Estado = [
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

//Desplegable de Tipo cotizante.
var Tipos_Cotizantes = [
    { Codigo: "01", Descripcion: 'Dependiente', },
    { Codigo: "02", Descripcion: 'Empleada Doméstica', },
    { Codigo: "03", Descripcion: 'Independiente', },
    { Codigo: "04", Descripcion: 'Madre Comunitaria', },
    { Codigo: "12", Descripcion: 'Aprendices del Sena en étapa lectiva', },
    { Codigo: "15", Descripcion: 'Desempleado con subsidio de caja de compensación', },
    { Codigo: "16", Descripcion: 'Independiente agremiado o asociado', },
    { Codigo: "17", Descripcion: 'Afiliado con requisitos cumplidos para pensión', },
    { Codigo: "18", Descripcion: 'Funcionarios públicos sin tome máximo en el IBC', },
    { Codigo: "19", Descripcion: 'Aprendices del Sena en étapa productiva', },
    { Codigo: "20", Descripcion: 'Estudiantes (Régimen especial-Ley 789/2002)', },
    { Codigo: "21", Descripcion: 'Estudiantes de prosgrado en salud', },
    { Codigo: "22", Descripcion: 'Profesor', },
    { Codigo: "23", Descripcion: 'Estudiante decreto 055/2015', },
    { Codigo: "30", Descripcion: 'Dependiente entidades o universidades públicas con régimen  ', },
    { Codigo: "31", Descripcion: 'Cooperados o precooperativas de trabajo asociado', },
    { Codigo: "32", Descripcion: 'Cotizante miembro de la carrera diplomática ', },
    { Codigo: "33", Descripcion: 'Beneficiario del fondo de solidaridad pensional', },
    { Codigo: "34", Descripcion: 'Concejal amparado por póliza de salud', },
    { Codigo: "40", Descripcion: 'Beneficiario UPC adicional', },
    { Codigo: "41", Descripcion: 'Cotizante independiente sin ingresos con pago por un terceroa', },
    { Codigo: "42", Descripcion: 'Cotizante pago solo salud', },
    { Codigo: "43", Descripcion: 'Cotizante independiente no obligado a cotizar a pensiones con pago por tercero', },
    { Codigo: "44", Descripcion: 'Cotizante dependiente del empleado de emergencia mayor a un mes', },
    { Codigo: "45", Descripcion: 'Cotizante dependiente del empleado de emergencia menor a un mes', },
    { Codigo: "47", Descripcion: 'Trabajador dependiente de entidad beneficiaria del SGP', },
    { Codigo: "51", Descripcion: 'Trabajador de tiempo Decreto 2616 de 2013 afiliado al régimen subsidiado en salud', },
    { Codigo: "52", Descripcion: 'Beneficiario del mecanismo de protección al cesante', },
    { Codigo: "53", Descripcion: 'Afiliado participe', },
    { Codigo: "54", Descripcion: 'Prepensionado de entidad en liquidación', },
    { Codigo: "55", Descripcion: 'Afiliado participe dependiente', },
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
