var Agregar = false;
var Editar = false;
var Eliminar = false;
var CodigoParametroAnoGlobal;
var ValidarGestionParametrosAno = "ValidarGestionParametrosAno";


ParametrosAno_Storage = [];
AlmacenParametrosAno = new DevExpress.data.ArrayStore({
    key: "IdSeguridad",
    data: ParametrosAno_Storage
});


var Datos_ParametrosAno_IntIdAno = 0,
    Datos_ParametrosAno_IntPeriodosAdm = 0,
    Datos_ParametrosAno_IntPeriodosCon = 0,
    Datos_ParametrosAno_IntSalarioMinimo = 0,
    Datos_ParametrosAno_IntSubTransporte = 0,
    Datos_ParametrosAno_IntUvt = 0,
    Datos_ParametrosAno_IntValPension = 0,
    Datos_ParametrosAno_IntValSalud = 0,
    Datos_ParametrosAno_IntValCC = 0,
    Datos_ParametrosAno_IntValICBF = 0,
    Datos_ParametrosAno_IntValSena = 0,
    Datos_ParametrosAno_IntValEsap = 0,
    Datos_ParametrosAno_IntValMinE = 0,
    Datos_ParametrosAno_IntValPensionE = 0,
    Datos_ParametrosAno_IntValSaludE = 0,
    Datos_ParametrosAno_IdSeguridad = ""



//Controlador de Consulta de Grid
app.controller('ConsultaParametrosAnoController', function ConsultaParametrosAnoController($scope, $rootScope, $location, SrvParametrosAno) {

    ObtenerParametrosAno();

    function ObtenerParametrosAno() {
        ParametrosAno_Storage = [];

        SrvParametrosAno.Obtener().then(function (response) {

            Eliminar = response.Eliminar;
            Agregar = response.Ingresar;
            Editar = response.Editar;

            CargarParametrosAno(response.Datos)

            AlmacenParametrosAno = new DevExpress.data.ArrayStore({
                key: "IntIdAno",
                data: response.Datos,
                onPush: function (changes) {
                    $("#gridParametrosAno").dxDataGrid("instance").refresh();
                },
            });

            //Cargar Grid
            $("#gridParametrosAno").dxDataGrid({
                dataSource: {
                    store: AlmacenParametrosAno,
                    reshapeOnPush: true,
                    pushAggregationTimeout: 100,
                },
                "export": {
                    enabled: true,
                    fileName: "Parametros Año",
                    id: "BtnExportar",
                    allowExportSelectedData: false, texts: { exportAll: "Exportar a Excel" }
                },
                rowAlternationEnabled: true,
                showRowLines: true,
                showColumnLines: true,
                showBorders: true,
                focusedRowEnabled: true,
                keyExpr: "IntIdAno",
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
                    $("#gridParametrosAno").dxDataGrid({
                        onToolbarPreparing: function (e) {
                            e.toolbarOptions.items.unshift({

                                location: "after",
                                widget: "dxButton",
                                options: {
                                    icon: "refresh", elementAttr: { title: "Actualizar" },
                                    onClick: function () {
                                        ObtenerParametrosAno();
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
                                            ParametrosAnoIrAGestion();
                                            $rootScope.nuevoParametrosAno();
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
                                ObtenerParametrosAno();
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
                                ParametrosAnoIrAGestion();
                                $rootScope.nuevoParametrosAno();
                            }
                        }
                    })
                },
                onFocusedRowChanged: function (e) {
                    try {
                        CodigoParametrosAnoGlobal = e.row.key;
                    } catch (e) {
                        $("#gridParametrosAno").dxDataGrid("instance").refresh();
                    }
                },
                columns: [
                {
                    caption: "Gestión",
                    width: 100,
                    showInColumnChooser: false,
                    cellTemplate: function (container, options) {

                        Editar = (Editar == true || Editar == "inline-block") ? "inline-block" : "none";
                        Eliminar = (Eliminar == true || Eliminar == "inline-block") ? "inline-block" : "none";

                        $("<div style='display: flex; justify-content: space-around; flex-wrap: nowrap;'>")
                        .append(
                            $("<a style='scale: 1.2; text-decoration: none; margin-right:10px; display:inline-block' title='Ver' class='dx-link dx-link-edit dx-icon-info dx-ver-gestion'></a>&nbsp;&nbsp; ").dxButton({
                                elementAttr: { title: "Ver" },
                                onClick: function () {
                                    ParametrosAnoIrAGestion();
                                    $rootScope.editarParametroAno(options.data, true);
                                }
                            }).removeClass("dx-button dx-button-normal dx-widget")
                        )
                        .append(
                            $("<a style='scale: 1.2; text-decoration: none; margin-right:10px; display:" + Editar + " ' title='Editar' class='dx-link dx-link-edit dx-icon-edit' ></a>&nbsp;&nbsp; ").dxButton({
                                elementAttr: { title: "Editar" },
                                onClick: function () {
                                    ParametrosAnoIrAGestion();
                                    $rootScope.editarParametroAno(options.data);
                                }
                            }).removeClass("dx-button dx-button-normal dx-widget")
                        )
                        .append(
                            $("<a style='scale: 1.2; text-decoration: none; display:" + Eliminar + "' class='dx-link dx-link-delete dx-icon-trash dx-eliminar-gestion'></a>&nbsp;&nbsp;").dxButton({
                                elementAttr: { title: "Eliminar" },
                                onClick: function () {
                                    LoadSwalConfirm('error', 'Eliminar', '¿Desea eliminar el registro ' + options.data.IntIdAno + '?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.EliminarParametrosAno, options.data.IntIdAno);
                                }
                            }).removeClass("dx-button dx-button-normal dx-widget")
                        )
                            .append($(""))
                            .appendTo(container);
                    }
                },

                {
                    dataField: "IntIdAno",
                    caption: "Código",
                    dataType: "string",
                    width: "20%",
                },
                {
                    caption: "Periodos Administrativos",
                    dataField: "IntPeriodosAdm",
                    dataType: "int"
                },
                 {
                     caption: "Periodos Contables",
                     dataField: "IntPeriodosCon",
                     dataType: "Int"
                 }
                ]



            });


        });



    }

    function CargarParametrosAno(data) {
        if (data != "") {
            data.forEach(function (d) {
                Documentos = d;
                AlmacenParametrosAno.push([{ type: "insert", data: Documentos }]);
            });
        }
    }
    ////**************************************************************************



    $scope.CodigoParametrosAno;
    //Consultar ParametrosAno
    $rootScope.consultarParametrosAno = function (data) {
        ParametrosAno = data;
        $rootScope.cargarParametrosAno(ParametrosAno);
        $("#gridParametrosAno").dxDataGrid({
            dataSource: {
                store: AlmacenParametrosAno,
                reshapeOnPush: true
            }
        });
        $("#gridParametrosAno").dxDataGrid("instance").refresh();

    }
    //Eliminar ParametrosAno
    $rootScope.EliminarParametrosAno = function (ParametrosAno) {
        SrvParametrosAno.Eliminar(ParametrosAno).then(function (data) {
            AlmacenParametrosAno.push([{
                type: "remove",
                key: ParametrosAno
            }]);

            $("#gridParametrosAno").dxDataGrid("instance").refresh();
        });
    }
    //Boton actualizar
    $("#BtnActualizarParametrosAno").dxButton({
        icon: "refresh", elementAttr: { title: "Actualizar" },
        onClick: function (e) {
            ObtenerParametrosAno();
        }
    });
    //Carga los Datos al array
    $rootScope.cargarParametrosAno = function (data) {
        if (data != "") {
            data.forEach(function (d) {
                ParametrosAno_Storage = d;
                AlmacenParametrosAno.push([{ type: "insert", data: ParametrosAno_Storage }]);
            });
        }
    }

});

//Controlador de gestión del ParametroAno
app.controller('GestionParametrosAnoController', function GestionParametrosAnoController($scope, $rootScope, $location, SrvParametrosAno) {

    var ValidarGestionParametrosAno = "ValidarGestionParametrosAno";
    $("#summary_ParametrosAno").dxValidationSummary(
	{
	    validationGroup: ValidarGestionParametrosAno
	});


    $("#txtParametrosAno_Año").dxNumberBox({
        label: "Año",
        min: 0,
        tabIndex: 0,
        accessKey: "IntIdAno",
        LargoCodigo: 3,
        LargoTexto: 3,
        onValueChanged: function (data) {
            Datos_ParametrosAno_IntIdAno = data.value;
        }, onFocusOut: function (data) {
            if (Proceso == "Nuevo") {
                MaestroExiste(AlmacenParametrosAno, "IntIdAno", "IntIdAno", data.component._changedValue);
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionParametrosAno,
        validationRules: [{
            type: "required",
            message: "Debe indicar el año."
        }, {
            type: "stringLength",
            max: 4,
            min: 1,
            message: "El año no puede ser mayor a 4 digitos."
        }]
    });


    $("#BtnCargarParametrosAno").dxButton({
        //tabIndex: 1,
        text: "Cargar",
        type: "normal",
        onClick: function (e) {
            var result = e.validationGroup.validate();
            if (result.isValid) {
                ObtenerParametrosAnyo();
            }
        }

    });


    //Periodos Año
    $("#txtParametrosAno_Adm").dxNumberBox({
        label: "Administrativo",
        min: 0,
        accessKey: "controltxtParametrosAno_Adm",
        //format: "#,##0.00",
        tabIndex: 1,
        inputAttr: {
            style: "text-align:right;",
        },
        onValueChanged: function (data) {
            Datos_ParametrosAno_IntPeriodosAdm = data.value;
        }
    }).dxValidator({
        validationGroup: ValidarGestionParametrosAno,
        validationRules: [{
            type: "required",
            message: "Debe indicar el periodo administrativo."
        }]
    });


    $("#txtParametrosAno_Con").dxNumberBox({
        label: "Contable",
        min: 0,
        accessKey: "txtParametrosAno_Con",
        //format: "#,##0.00",
        tabIndex: 2,
        inputAttr: {
            style: "text-align:right;",
        },
        onValueChanged: function (data) {
            Datos_ParametrosAno_IntPeriodosCon = data.value;
        }
    }).dxValidator({
        validationGroup: ValidarGestionParametrosAno,
        validationRules: [{
            type: "required",
            message: "Debe indicar el periodo contable."
        }]
    });




    $("#txtParametrosAno_SalaMini").dxNumberBox({
        label: "Salaria mínimo",
        min: 0,
        tabIndex: 3,
        format: {
            type: "fixedPoint",
            precision: ptro_gen_valor_decimales
        },
        inputAttr: {
            style: "text-align:right;",
        },
        onValueChanged: function (data) {
            Datos_ParametrosAno_IntSalarioMinimo = data.value;
        }
    }).dxValidator({
        validationGroup: ValidarGestionParametrosAno,
        validationRules: [{
            type: "required",
            message: "Debe indicar el salario mínimo."
        }]
    });


    $("#txtParametrosAno_AuxTransporte").dxNumberBox({
        label: "Auxilio de transporte",
        min: 0,
        tabIndex: 4,
        format: {
            type: "fixedPoint",
            precision: ptro_gen_valor_decimales
        },
        inputAttr: {
            style: "text-align:right;",
        },
        onValueChanged: function (data) {
            Datos_ParametrosAno_IntSubTransporte = data.value;
        }
    }).dxValidator({
        validationGroup: ValidarGestionParametrosAno,
        validationRules: [{
            type: "required",
            message: "Debe indicar el auxiliar de transporte."
        }]
    });


    $("#txtParametrosAno_ValorUVT").dxNumberBox({
        label: "Valor UVT",
        min: 0,
        tabIndex: 5,
        format: {
            type: "fixedPoint",
            precision: ptro_gen_valor_decimales
        },
        inputAttr: {
            style: "text-align:right;",
        },
        onValueChanged: function (data) {
            Datos_ParametrosAno_IntUvt = data.value;
        }
    }).dxValidator({
        validationGroup: ValidarGestionParametrosAno,
        validationRules: [{
            type: "stringLength",
            max: 17,
            min: 1,
            message: "El periodo no permite más de 17.",

        }]
    });


    // Tarifas Seguridad Social

    $("#txtParametrosAno_Pension").dxNumberBox({
        label: "Pensión",
        min: 0,
        max: 1,
        tabIndex: 6,
        step: 0.01,
        format: "#,##0.00%",
        inputAttr: {
            style: "text-align:right;",
        },
        onValueChanged: function (data) {
            Datos_ParametrosAno_IntValPension = data.value;
        }
    }).dxValidator({
        validationGroup: ValidarGestionParametrosAno,
        validationRules: [{
            type: "stringLength",
            max: 17,
            min: 1,
            message: "La pensión no permite más de 17.",

        }]
    });


    $("#txtParametrosAno_Salud").dxNumberBox({
        label: "Salud",
        min: 0,
        max: 1,
        tabIndex: 7,
        step: 0.01,
        format: "#,##0.00%",
        inputAttr: {
            style: "text-align:right;",
        },
        onValueChanged: function (data) {
            Datos_ParametrosAno_IntValSalud = data.value;
        }
    }).dxValidator({
        validationGroup: "ValidarGestionParametrosAno",
        validationRules: [{
            type: "stringLength",
            max: 17,
            min: 1,
            message: "La salud no permite más de 17.",

        }]
    });



    $("#txtParametrosAno_Ccf").dxNumberBox({
        label: "CCF",
        hint: "CCF - Caja de Compensación Familiar",
        min: 0,
        max: 1,
        tabIndex: 8,
        step: 0.01,
        format: "#,##0.00%",
        inputAttr: {
            style: "text-align:right;",
        },
        onValueChanged: function (data) {
            Datos_ParametrosAno_IntValCC = data.value;
        }
    }).dxValidator({
        validationGroup: ValidarGestionParametrosAno,
        validationRules: [{
            type: "stringLength",
            max: 17,
            min: 1,
            message: "El ccf no permite más de 17.",

        }]
    });



    $("#txtParametrosAno_Ibcf").dxNumberBox({
        label: "ICBF",
        hint: "ICBF - Instituto Colombiano de Bienestar Familiar",
        min: 0,
        max: 1,
        tabIndex: 9,
        step: 0.01,
        format: "#,##0.00%",
        inputAttr: {
            style: "text-align:right;",
        },
        onValueChanged: function (data) {
            Datos_ParametrosAno_IntValICBF = data.value;
        }
    }).dxValidator({
        validationGroup: ValidarGestionParametrosAno,
        validationRules: [{
            type: "stringLength",
            max: 17,
            min: 1,
            message: "El icbf no permite más de 17. ",

        }]
    });


    $("#txtParametrosAno_Sena").dxNumberBox({
        label: "Sena",
        min: 0,
        max: 1,
        tabIndex: 10,
        step: 0.01,
        format: "#,##0.00%",
        inputAttr: {
            style: "text-align:right;",
        },
        onValueChanged: function (data) {
            Datos_ParametrosAno_IntValSena = data.value;
        }
    }).dxValidator({
        validationGroup: ValidarGestionParametrosAno,
        validationRules: [{
            type: "stringLength",
            max: 17,
            min: 1,
            message: "El sena no permite más de 17. ",

        }]
    });


    $("#txtParametrosAno_Esap").dxNumberBox({
        label: "ESAP",
        hint: "ESAP - Escuela Superior de Administración Pública",
        min: 0,
        max: 1,
        tabIndex: 11,
        step: 0.01,
        format: "#,##0.00%",
        inputAttr: {
            style: "text-align:right;",
        },
        onValueChanged: function (data) {
            Datos_ParametrosAno_IntValEsap = data.value;
        }
    }).dxValidator({
        validationGroup: ValidarGestionParametrosAno,
        validationRules: [{
            type: "stringLength",
            max: 17,
            min: 1,
            message: "El Esap no permite más de 17. ",

        }]
    });


    $("#txtParametrosAno_MinEdu").dxNumberBox({
        label: "Ministerio de Educación",
        min: 0,
        max: 1,
        tabIndex: 12,
        step: 0.01,
        format: "#,##0.00%",
        inputAttr: {
            style: "text-align:right;",
        },
        onValueChanged: function (data) {
            Datos_ParametrosAno_IntValMinE = data.value;
        }
    }).dxValidator({
        validationGroup: ValidarGestionParametrosAno,
        validationRules: [{
            type: "stringLength",
            max: 17,
            min: 1,
            message: "El Min. Edu no permite más de 17. ",

        }]
    });

    //Empleado

    $("#txtParametrosAno_PensionE").dxNumberBox({
        label: "Pensión",
        min: 0,
        max: 1,
        tabIndex: 13,
        step: 0.01,
        format: "#,##0.00%",
        inputAttr: {
            style: "text-align:right;",
        },
        onValueChanged: function (data) {
            Datos_ParametrosAno_IntValPensionE = data.value;
        }
    }).dxValidator({
        validationGroup: ValidarGestionParametrosAno,
        validationRules: [{
            type: "stringLength",
            max: 17,
            min: 1,
            message: "La pensión del empleado no permite más de 17. ",

        }]
    });



    $("#txtParametrosAno_SaludE").dxNumberBox({
        label: "Salud",
        min: 0,
        max: 1,
        tabIndex: 14,
        step: 0.01,
        format: "#,##0.00%",
        inputAttr: {
            style: "text-align:right;",
        },
        onValueChanged: function (data) {
            Datos_ParametrosAno_IntValSaludE = data.value;
        }
    }).dxValidator({
        validationGroup: ValidarGestionParametrosAno,
        validationRules: [{
            type: "stringLength",
            max: 17,
            min: 1,
            message: "La salud del empleado no permite más de 17. ",

        }]
    });


    //Botón guardar
    $("#BtnGuardarParametrosAno").dxButton({
        tabIndex: 15,
        icon: 'save',
        text: "Guardar",
        type: "default",
        validationGroup: ValidarGestionParametrosAno,
        onClick: function (e) {
            var result = e.validationGroup.validate();
            if (result.isValid) {
                GuardarParametroAno();
            }
        }
    });


    $("#BtnCancelarParametrosAno").dxButton({
        tabIndex: 16,
        icon: "close",
        text: "Cerrar",
        type: "normal",
        onClick: function (e) {
            $("#PnlGridParametrosAno").show();
            $("#PnlGestionParametrosAno").hide();
        }
    });


    function ObtenerParametrosAnyo() {

        var url_plataforma = "https://cloudservices.hginet.co/"


        SrvParametrosAno.ObtenerPrmAnyoApi(url_plataforma, Datos_ParametrosAno_IntIdAno).then(function (data) {

            var ConsultarPrmAnyoApi = [
            {

                Anyo: data.Datos.Anyo,
                PeriodosAdmin: data.Datos.PeriodosAdmin,
                PeriodosCont: data.Datos.PeriodosCont,
                SalarioMinimo: data.Datos.SalarioMinimo,
                SubsidioTransporte: data.Datos.SubsidioTransporte,
                Uvt: data.Datos.Uvt,
                ValPensionE: data.Datos.ValPensionE,
                ValSaludE: data.Datos.ValSaludE,
                ValSalud: data.Datos.ValSalud,
                ValPension: data.Datos.ValPension,
                ValCC: data.Datos.ValCC,
                ValICBF: data.Datos.ValICBF,
                ValSena: data.Datos.ValSena,
                ValEsap: data.Datos.ValEsap,
                ValMinE: data.Datos.ValMinE,




            }];

            if (BtnCargarParametrosAno.addEventListener) {

                $("#txtParametrosAno_Año").dxNumberBox({ value: data.Datos.Anyo });
                $("#txtParametrosAno_Adm").dxNumberBox({ value: data.Datos.PeriodosAdmin });
                $("#txtParametrosAno_Con").dxNumberBox({ value: data.Datos.PeriodosCont });
                $("#txtParametrosAno_SalaMini").dxNumberBox({ value: data.Datos.SalarioMinimo });
                $("#txtParametrosAno_AuxTransporte").dxNumberBox({ value: data.Datos.SubsidioTransporte });
                $("#txtParametrosAno_ValorUVT").dxNumberBox({ value: data.Datos.Uvt });
                $("#txtParametrosAno_Pension").dxNumberBox({ value: data.Datos.ValPension });
                $("#txtParametrosAno_Salud").dxNumberBox({ value: data.Datos.ValSalud });
                $("#txtParametrosAno_Ccf").dxNumberBox({ value: data.Datos.ValCC });
                $("#txtParametrosAno_Ibcf").dxNumberBox({ value: data.Datos.ValICBF });
                $("#txtParametrosAno_Sena").dxNumberBox({ value: data.Datos.ValSena });
                $("#txtParametrosAno_Esap").dxNumberBox({ value: data.Datos.ValEsap });
                $("#txtParametrosAno_MinEdu").dxNumberBox({ value: data.Datos.ValMinE });
                $("#txtParametrosAno_PensionE").dxNumberBox({ value: data.Datos.ValPensionE });
                $("#txtParametrosAno_SaludE").dxNumberBox({ value: data.Datos.ValSaludE });


            }




        });

    }



    //Guardar ParametroAno
    function GuardarParametroAno() {
        //Nuevo
        if (Proceso == "Nuevo") {

            var ObjParametrosAno = ({

                IntIdAno: Datos_ParametrosAno_IntIdAno,
                IntPeriodosAdm: Datos_ParametrosAno_IntPeriodosAdm,
                IntPeriodosCon: Datos_ParametrosAno_IntPeriodosCon,
                IntSalarioMinimo: Datos_ParametrosAno_IntSalarioMinimo,
                IntSubTransporte: Datos_ParametrosAno_IntSubTransporte,
                IntUvt: Datos_ParametrosAno_IntUvt,
                IntValPension: Datos_ParametrosAno_IntValPension,
                IntValSalud: Datos_ParametrosAno_IntValSalud,
                IntValCC: Datos_ParametrosAno_IntValCC,
                IntValICBF: Datos_ParametrosAno_IntValICBF,
                IntValSena: Datos_ParametrosAno_IntValSena,
                IntValEsap: Datos_ParametrosAno_IntValEsap,
                IntValMinE: Datos_ParametrosAno_IntValMinE,
                IntValPensionE: Datos_ParametrosAno_IntValPensionE,
                IntValSaludE: Datos_ParametrosAno_IntValSaludE,
                IdSeguridad: Datos_ParametrosAno_IdSeguridad

            });

            SrvParametrosAno.Guardar(ObjParametrosAno).then(function (data) {

                var NuevoParametroAno = [
								{

								    IntIdAno: data.Datos.IntIdAno,
								    IntPeriodosAdm: data.Datos.IntPeriodosAdm,
								    IntPeriodosCon: data.Datos.IntPeriodosCon,
								    IntSalarioMinimo: data.Datos.IntSalarioMinimo,
								    IntSubTransporte: data.Datos.IntSubTransporte,
								    IntUvt: data.Datos.IntUvt,
								    IntValPension: data.Datos.IntValPension,
								    IntValSalud: data.Datos.IntValSalud,
								    IntValCC: data.Datos.IntValCC,
								    IntValICBF: data.Datos.IntValICBF,
								    IntValSena: data.Datos.IntValSena,
								    IntValEsap: data.Datos.IntValEsap,
								    IntValMinE: data.Datos.IntValMinE,
								    IntValPensionE: data.Datos.IntValPensionE,
								    IntValSaludE: data.Datos.IntValSaludE,
								    IdSeguridad: CodigoParametroAnoGlobal

								}];


                CodigoParametroAnoGlobal = data.Datos.IntIdAno;
                $rootScope.cargarParametrosAno(NuevoParametroAno);
                FocoRegistro(data.Datos.IntIdAno);
                $("#gridParametrosAno").dxDataGrid("instance").refresh();
                $("#gridParametrosAno").dxDataGrid("instance").focus();

                //Cierro la vista modal
                //cerrarModal('modal_ParametrosAno');
                $("#PnlGridParametrosAno").show();
                $("#PnlGestionParametrosAno").hide();
                LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
            }, function (response) {
                $('#txtParametrosAno_Año').focus();
            });
        }
        //Editar
        if (Proceso == "Editar") {

            var ObjParametroAno = ({

                IntIdAno: Datos_ParametrosAno_IntIdAno,
                IntPeriodosAdm: Datos_ParametrosAno_IntPeriodosAdm,
                IntPeriodosCon: Datos_ParametrosAno_IntPeriodosCon,
                IntSalarioMinimo: Datos_ParametrosAno_IntSalarioMinimo,
                IntSubTransporte: Datos_ParametrosAno_IntSubTransporte,
                IntUvt: Datos_ParametrosAno_IntUvt,
                IntValPension: Datos_ParametrosAno_IntValPension,
                IntValSalud: Datos_ParametrosAno_IntValSalud,
                IntValCC: Datos_ParametrosAno_IntValCC,
                IntValICBF: Datos_ParametrosAno_IntValICBF,
                IntValSena: Datos_ParametrosAno_IntValSena,
                IntValEsap: Datos_ParametrosAno_IntValEsap,
                IntValMinE: Datos_ParametrosAno_IntValMinE,
                IntValPensionE: Datos_ParametrosAno_IntValPensionE,
                IntValSaludE: Datos_ParametrosAno_IntValSaludE,
                IdSeguridad: Datos_ParametrosAno_IdSeguridad

            });

            SrvParametrosAno.Editar(ObjParametroAno, CodigoParametroAnoGlobal).then(function (data) {

                var ParametroAnoActualizado =

								{

								    IntIdAno: data.Datos.IntIdAno,
								    IntPeriodosAdm: data.Datos.IntPeriodosAdm,
								    IntPeriodosCon: data.Datos.IntPeriodosCon,
								    IntSalarioMinimo: data.Datos.IntSalarioMinimo,
								    IntSubTransporte: data.Datos.IntSubTransporte,
								    IntUvt: data.Datos.IntUvt,
								    IntValPension: data.Datos.IntValPension,
								    IntValSalud: data.Datos.IntValSalud,
								    IntValCC: data.Datos.IntValCC,
								    IntValICBF: data.Datos.IntValICBF,
								    IntValSena: data.Datos.IntValSena,
								    IntValEsap: data.Datos.IntValEsap,
								    IntValMinE: data.Datos.IntValMinE,
								    IntValPensionE: data.Datos.IntValPensionE,
								    IntValSaludE: data.Datos.IntValSaludE,
								    IdSeguridad: CodigoParametroAnoGlobal

								}


                //Si solo cambio datos del ParametroAno, entonces solo hacemos update
                AlmacenParametrosAno.push([{
                    type: "update",
                    key: data.Datos.IntIdAno,
                    data: ParametroAnoActualizado
                }]);

                limpiarParametroAno();
                FocoRegistro(data.Datos.IntIdAno);
                $("#gridParametrosAno").dxDataGrid("instance").refresh();
                $("#gridParametrosAno").dxDataGrid("instance").focus();
                //Cierro la vista modal				
                //cerrarModal('modal_ParametrosAno');
                $("#PnlGridParametrosAno").show();
                $("#PnlGestionParametrosAno").hide();
                LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
            }, function (response) {
                $('#txtParametrosAno_Adm').focus();
            });
        }

    }


    function FocoRegistro(registro) {
        setTimeout(function () {
            $("#gridParametrosAno").dxDataGrid({ focusedRowKey: registro });
        }, 500);
    }

    //Nuevo
    $rootScope.nuevoParametrosAno = function () {
        limpiarParametroAno();
        Proceso = "Nuevo";
        $('input[accesskey="IntIdAno"]').attr('id', 'txtParametrosAno_Año');
        setTimeout(function () {
            $('#txtParametrosAno_Año').focus();
        }, 500);
    }

    //Editar
    $rootScope.editarParametroAno = function (data, solo_ver) {
        //Se agrega este proceso para validar si el usuario le dio ver o editar
        if (solo_ver == undefined) {
            solo_ver = false;
        }

        CodigoParametroAnoGlobal = data.IntIdAno;

        $("#txtParametrosAno_Año").dxNumberBox({ value: data.IntIdAno, disabled: true });
        $("#txtParametrosAno_Adm").dxNumberBox({ value: data.IntPeriodosAdm, disabled: solo_ver });
        $("#txtParametrosAno_Con").dxNumberBox({ value: data.IntPeriodosCon, disabled: solo_ver });
        $("#txtParametrosAno_SalaMini").dxNumberBox({ value: data.IntSalarioMinimo, disabled: solo_ver });
        $("#txtParametrosAno_AuxTransporte").dxNumberBox({ value: data.IntSubTransporte, disabled: solo_ver });
        $("#txtParametrosAno_ValorUVT").dxNumberBox({ value: data.IntUvt, disabled: solo_ver });
        $("#txtParametrosAno_Pension").dxNumberBox({ value: data.IntValPension, disabled: solo_ver });
        $("#txtParametrosAno_Salud").dxNumberBox({ value: data.IntValSalud, disabled: solo_ver });
        $("#txtParametrosAno_Ccf").dxNumberBox({ value: data.IntValCC, disabled: solo_ver });
        $("#txtParametrosAno_Ibcf").dxNumberBox({ value: data.IntValICBF, disabled: solo_ver });
        $("#txtParametrosAno_Sena").dxNumberBox({ value: data.IntValSena, disabled: solo_ver });
        $("#txtParametrosAno_Esap").dxNumberBox({ value: data.IntValEsap, disabled: solo_ver });
        $("#txtParametrosAno_MinEdu").dxNumberBox({ value: data.IntValMinE, disabled: solo_ver });
        $("#txtParametrosAno_PensionE").dxNumberBox({ value: data.IntValPensionE, disabled: solo_ver });
        $("#txtParametrosAno_SaludE").dxNumberBox({ value: data.IntValSaludE, disabled: solo_ver });

        $("#BtnCargarParametrosAno").dxButton({
            disabled: solo_ver//Se agrega este proceso para validar si el usuario le dio ver o editar
        });

        $("#BtnGuardarParametrosAno").dxButton({
            visible: !solo_ver//Se agrega este proceso para validar si el usuario le dio ver o editar
        });

        Proceso = "Editar";
        setTimeout(function () {
            //Enviamos el foco a la descripción del registro
            $("#txtParametrosAno_Adm").dxNumberBox("instance").focus();
        }, 500);
    }

    //Limpia la pantalla para crear nuevo registro
    limpiarParametroAno = function () {

        $("#txtParametrosAno_Año").dxNumberBox({ value: "", disabled: false });
        $("#txtParametrosAno_Adm").dxNumberBox({ value: "0", disabled: false });
        $("#txtParametrosAno_Con").dxNumberBox({ value: "0", disabled: false });
        $("#txtParametrosAno_SalaMini").dxNumberBox({ value: 0, disabled: false });
        $("#txtParametrosAno_AuxTransporte").dxNumberBox({ value: 0, disabled: false });
        $("#txtParametrosAno_ValorUVT").dxNumberBox({ value: "0", disabled: false });
        $("#txtParametrosAno_Pension").dxNumberBox({ value: "0", disabled: false });
        $("#txtParametrosAno_Salud").dxNumberBox({ value: "0", disabled: false });
        $("#txtParametrosAno_Ccf").dxNumberBox({ value: "0", disabled: false });
        $("#txtParametrosAno_Ibcf").dxNumberBox({ value: "0", disabled: false });
        $("#txtParametrosAno_Sena").dxNumberBox({ value: "0", disabled: false });
        $("#txtParametrosAno_Esap").dxNumberBox({ value: "0", disabled: false });
        $("#txtParametrosAno_MinEdu").dxNumberBox({ value: "0", disabled: false });
        $("#txtParametrosAno_PensionE").dxNumberBox({ value: "0", disabled: false });
        $("#txtParametrosAno_SaludE").dxNumberBox({ value: "0", disabled: false });

        $("#BtnCargarParametrosAno").dxButton({
            disabled: false//Se agrega este proceso para validar si el usuario le dio ver o editar
        });

        $("#BtnGuardarParametrosAno").dxButton({
            visible: true//Se agrega este proceso para validar si el usuario le dio ver o editar
        });

        Proceso == "Nuevo";
        $('.validation-summary-errors').remove();
    }


    document.addEventListener('keyup', function (evt) {
        //Validamos tecla F2 para actualizar
        if (evt.key == 'F2' && Editar == "visibility") {
            //Validamos si la clave primaria del maestro esta llena
            if (CodigoParametroAnoGlobal != undefined && CodigoParametroAnoGlobal != "") {
                AlmacenParametrosAno.byKey(CodigoParametroAnoGlobal)
					.done(function (data) {
					    //abrirModal('modal_ParametrosAno');
					    $("#PnlGridParametrosAno").hide();
					    $("#PnlGestionParametrosAno").show();
					    $rootScope.editarParametroAno(data);
					})
					.fail(function (error) {
					    console.log(error);
					});
            }
        }

    });



});


//Gestionar consulta y edición
function ParametrosAnoIrAConsulta() {
    $("#PnlGridParametrosAno").show();
    $("#PnlGestionParametrosAno").hide();
}

function ParametrosAnoIrAGestion() {
    $("#PnlGridParametrosAno").hide();
    $("#PnlGestionParametrosAno").show();
}