var CalendarioNom = [];
var Agregar = false;
var Editar = false;
var Eliminar = false;
var CodigoCalendarioNomGlobal;

CalendarioNom_Storage = [];
AlmacenCalendarioNom = new DevExpress.data.ArrayStore({
    key: "IdCalendarioNom",
    data: CalendarioNom_Storage
});

//Controlador de Consulta de Grid
app.controller('ConsultaCalendarioNomController', function ConsultaCalendarioNomController($scope, $rootScope, $location, SrvCalendarioNom) {

    var Datos_CalendarioNom_usuario = JSON.parse(sessionStorage.getItem("DatosUsuario"));

    Maestro_CalendarioNom_Obtener();

    function Maestro_CalendarioNom_Obtener() {
        $("#gridCalendarioNom").dxDataGrid({});
        CalendarioNom_Storage = [];
        AlmacenCalendarioNom = new DevExpress.data.ArrayStore({
            key: "IdCalendarioNom",
            data: CalendarioNom_Storage,
            onPush: function (changes) {
                $("#gridCalendarioNom").dxDataGrid("instance").refresh();
            },
        });
        SrvCalendarioNom.Obtener(Datos_CalendarioNom_usuario[0].IntAnoAd).then(function (response) {
            $rootScope.consultarCalendarioNom(response);
        });
    }

    $scope.CodigoCalendarioNom;

    //Consultar Calendario Nomina
    $rootScope.consultarCalendarioNom = function (data) {

        Agregar = data.Ingresar;
        Editar = data.Editar
        Eliminar = data.Eliminar;

        data = data.Datos;
        CalendarioNom = data;
        $rootScope.cargarCalendarioNom(CalendarioNom);
        $("#gridCalendarioNom").dxDataGrid({
            dataSource: {
                store: AlmacenCalendarioNom,
                reshapeOnPush: true,
                pushAggregationTimeout: 100,
            },
            "export": {
                enabled: true,
                fileName: "Calendario Nómina",
                id: "BtnExportar",
                allowExportSelectedData: false, texts: { exportAll: "Exportar a Excel" }
            },
            rowAlternationEnabled: true,
            showRowLines: true,
            showColumnLines: true,
            showBorders: true,
            focusedRowEnabled: true,
            key: ["IdCalendarioNom"],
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
                title: "Selector de Columnas"
            },
            onContentReady: function (e) { },
            onCellPrepared: function (options) {
                var fieldData = options.value,
					fieldHtml = "";
            },
            onToolbarPreparing: function (e) {
                var dataGrid = e.component;

                e.toolbarOptions.items.unshift({

                    location: "after",
                    widget: "dxButton",
                    options: {
                        icon: "refresh", elementAttr: { title: "Actualizar" },
                        onClick: function () {
                            Maestro_CalendarioNom_Obtener();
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
				            CalendarioNomIrAGestion();
				            $rootScope.nuevaCalendarioNom();
				        }
				    }
				})
            },
            onFocusedRowChanged: function (e) {
                try {
                    CodigoCalendarioNomGlobal = e.row.key;
                } catch (e) {
                    $("#gridCalendarioNom").dxDataGrid("instance").refresh();
                }
            },
            columns: [
            {
                caption: "Gestión",
                width: 100,
                cellTemplate: function (container, options) {

                    Editar = (Editar == true || Editar == "visibility") ? "visibility" : "hidden";
                    Eliminar = (Eliminar == true || Eliminar == "visibility") ? "visibility" : "hidden";

                    $("<div style='text-align: center;'>")
                        .append(
                                    $("<a style='color:#0f0f0f; scale: 1.2; padding: 0px 10px 0px 0px; display: inline-block; text-decoration: none;  margin-right:10px; visibility:visibility'  title='Ver' class='dx-link dx-link-edit dx-icon-info'></a>&nbsp;&nbsp; ").dxButton({
                                        elementAttr: { title: "Ver" },
                                        onClick: function () {
                                            CalendarioNomIrAGestion();
                                            var data = {
                                                IntPeriodo: options.data.IntPeriodo,
                                                IntAno: options.data.IntAno,
                                                DatFechaInicial: options.data.DatFechaInicial,
                                                DatFechaFinal: options.data.DatFechaFinal,
                                                IntFestivos: options.data.IntFestivos,
                                                IntDias: options.data.IntDias,
                                                IntHotas: options.data.IntHotas,
                                                IntMes: options.data.IntMes,
                                                IntEvento: options.data.IntEvento,
                                                StrTexto1: options.data.StrTexto1,
                                                IntNovedadesP: options.data.IntNovedadesP,
                                            };
                                            $rootScope.editarCalendarioNom(data, true);
                                        }
                                    }).removeClass("dx-button dx-button-normal dx-widget")
                            )
                        .append(
                            $("<a style='display: inline-block; scale: 1.2; padding: 0px 10px 0px 0px; text-decoration: none;  margin-right:10px; visibility:" + Editar + " '  title='Editar' class='dx-link dx-link-edit dx-icon-edit' ></a>&nbsp;&nbsp; ").dxButton({
                                elementAttr: { title: "Editar" },
                                onClick: function () {
                                    CalendarioNomIrAGestion();
                                    $rootScope.editarCalendarioNom(options.data);
                                }
                            }).removeClass("dx-button dx-button-normal dx-widget")
                    )
                    .append(
                            $("<a style='color:red; scale: 1.2; display: inline-block; text-decoration: none; visibility:" + Eliminar + "' class='dx-link dx-link-delete dx-icon-trash'></a>&nbsp;&nbsp;").dxButton({
                                elementAttr: { title: "Eliminar" },
                                onClick: function () {
                                    //Eliminar
                                    LoadSwalConfirm('error', 'Proceso', '¿Desea eliminar el registro ' + options.data.IdCalendarioNom + '?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.EliminarCalendarioNom, options.data.IdCalendarioNom);
                                }
                            }).removeClass("dx-button dx-button-normal dx-widget")
                    )
                        .append($(""))
                        .appendTo(container);
                }
            },

            {
                dataField: "IntPeriodo",
                caption: "Periodo",
                dataType: "int",
            },
            {
                caption: "Fecha Inicial",
                dataField: "DatFechaInicial",
                format: "yyyy-MM-dd",
                dataType: "date",

            }, {
                caption: "Fecha Final",
                dataField: "DatFechaFinal",
                format: "yyyy-MM-dd",
                dataType: "date",

            }, {
                caption: "Mes",
                dataField: "IntMes",
                dataType: "int",

            }, {
                caption: "Festivos",
                dataField: "IntFestivos",
                dataType: "number",
            }

            ]

        });
    }
                  
    //Eliminar CalendarioNom
    $rootScope.EliminarCalendarioNom = function (CalendarioNom) {
        var datos = CalendarioNom.split("-");
        var anyo = datos[0], periodo = datos[1];

        SrvCalendarioNom.Eliminar(anyo, periodo).then(function (data) {
            AlmacenCalendarioNom.push([{
                type: "remove",
                key: CalendarioNom
            }]);
            DevExpress.ui.notify("Registro eliminado con éxito", 'success', 3000);
        });
    }

    //Boton actualizar
    $("#BtnActualizarCalendarioNom").dxButton({
        icon: "refresh", elementAttr: { title: "Actualizar" },
        onClick: function (e) {
            Maestro_CalendarioNom_Obtener();
        }
    });

    //Carga los Datos al array
    $rootScope.cargarCalendarioNom = function (data) {
        if (data != "") {
            data.forEach(function (d) {
                CalendarioNom_Storage = d;
                AlmacenCalendarioNom.push([{ type: "insert", data: CalendarioNom_Storage }]);
            });
        }
    }

});

// Inicializar variables para el calendario
var Datos_CalendarioNom_DatFechaInicial,
    Datos_CalendarioNom_DatFechaFinal,
	Datos_CalendarioNom_IntAno,
    Datos_CalendarioNom_IntPeriodo,
    Datos_CalendarioNom_IntHoras,
    Datos_CalendarioNom_IntMes,
    Datos_CalendarioNom_IntEvento,
    Datos_CalendarioNom_IntDias,
    Datos_CalendarioNom_IntFestivos,
    Datos_CalendarioNom_StrTexto1,
    Datos_CalendarioNom_IntNovedadesP;

//Controlador de gestión del CalendarioNom
app.controller('GestionCalendarioNomController', function GestionCalendarioNomController($scope, $rootScope, $location, SrvCalendarioNom) {

    var ValidarGestionCalendarioNom = "ValidarGestionCalendarioNom";
    $("#summary_CalendarioNom").dxValidationSummary({ validationGroup: ValidarGestionCalendarioNom });

    $("#txtCalendarioNom_Periodo").dxNumberBox({
        tabIndex: 25301340,
        label: "Periodo",
        min: 1,
        accessKey: "IdCalendarioNom",
        onValueChanged: function (data) {
            Datos_CalendarioNom_IntPeriodo = data.value;
        },
    }).dxValidator({
        validationGroup: ValidarGestionCalendarioNom,
        validationRules: [{
            type: "required",
            message: "El periodo es requerido."
        }, {
            type: "stringLength",
            max: 2,
            min: 1,
            message: "El periodo sólo permite 2 dígitos",

        }]

    });

    $("#txtCalendarioNom_Años").dxNumberBox({
        min: 1,
        tabIndex: 25301341,
        label: "Año",
        onValueChanged: function (data) {
            Datos_CalendarioNom_IntAno = data.value;
        }
    }).dxValidator({
        validationGroup: ValidarGestionCalendarioNom,
        validationRules: [{
            type: "required",
            message: "Debe Indicar el año."
        }]
    });

    $("#txtCalendarioNom_FechaInicial").dxDateBox({
        tabIndex: 25301342,
        label: "Fecha Inicial",
        width: '100%',
        displayFormat: "yyyy-MM-dd",
        onValueChanged: function (data) {
            if (data.value) {
                Datos_CalendarioNom_DatFechaInicial = new Date(data.value).toDateString();
                $("#txtCalendarioNom_FechaFinal").dxDateBox({ min: Datos_CalendarioNom_DatFechaInicial });
                //$("#txtCalendarioNom_FechaInicial").dxDateBox({ min: Datos_CalendarioNom_DatFechaInicial });
            }

            // Validar campo vacío
            if (Datos_CalendarioNom_DatFechaInicial == '' || Datos_CalendarioNom_DatFechaInicial == null) {
                $('#txtCalendarioNom_FechaInicial').dxDateBox({}).dxValidator({
                    validationGroup: ValidarGestionCalendarioNom,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'La fecha inicial es requerida.'
                    }]
                });
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionCalendarioNom,
        validationRules: [{
            type: "required",
            message: "La fecha inicial es requerida."
        }]

    });


    $("#txtCalendarioNom_FechaFinal").dxDateBox({
        tabIndex: 25301344,
        label: "Fecha Final",
        width: '100%',
        displayFormat: "yyyy-MM-dd",
        onValueChanged: function (data) {
            if (data.value) {
                Datos_CalendarioNom_DatFechaFinal = new Date(data.value).toDateString();

                //$("#txtCalendarioNom_FechaFinal").dxDateBox({ min: Datos_CalendarioNom_DatFechaInicial });
            }

            // Validar campo vacío
            if (Datos_CalendarioNom_DatFechaFinal == '' || Datos_CalendarioNom_DatFechaFinal == null) {
                $('#txtCalendarioNom_FechaFinal').dxDateBox({}).dxValidator({
                    validationGroup: ValidarGestionCalendarioNom,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'La fecha final es requerida.'
                    }]
                });
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionCalendarioNom,
        validationRules: [{
            type: "required",
            message: "La fecha final es requerida."
        }]

    });


    $("#txtCalendarioNom_Dias").dxNumberBox({
        tabIndex: 25301345,
        label: "Días",
        onValueChanged: function (data) {
            Datos_CalendarioNom_IntDias = data.value;

            // Validar campo vacío
            if (Datos_CalendarioNom_IntDias == '' || Datos_CalendarioNom_IntDias == null) {
                $('#txtCalendarioNom_Dias').dxNumberBox({}).dxValidator({
                    validationGroup: ValidarGestionCalendarioNom,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'El día es requerido.'
                    }]
                });
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionCalendarioNom,
        validationRules: [{
            type: "required",
            message: "El día es requerido."
        }]

    });


    $("#txtCalendarioNom_Horas").dxNumberBox({
        tabIndex: 25301346,
        label: "Horas",
        onValueChanged: function (data) {
            Datos_CalendarioNom_IntHoras = data.value;

            // Validar campo vacío
            if (Datos_CalendarioNom_IntHoras == '' || Datos_CalendarioNom_IntHoras == null) {
                $('#txtCalendarioNom_Horas').dxNumberBox({}).dxValidator({
                    validationGroup: ValidarGestionCalendarioNom,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'La hora es requerida.'
                    }]
                });
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionCalendarioNom,
        validationRules: [{
            type: "required",
            message: "La hora es requerida."
        }]

    });


    $("#txtCalendarioNom_Mes").dxNumberBox({
        tabIndex: 25301347,
        label: "Mes",
        max: 12,
        min: 1,
        onValueChanged: function (data) {
            Datos_CalendarioNom_IntMes = data.value;

            // Validar campo vacío
            if (Datos_CalendarioNom_IntMes == '' || Datos_CalendarioNom_IntMes == null) {
                $('#txtCalendarioNom_Mes').dxNumberBox({}).dxValidator({
                    validationGroup: ValidarGestionCalendarioNom,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'El mes es requerido.'
                    }]
                });
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionCalendarioNom,
        validationRules: [{
            type: "required",
            message: "El mes es requerido."
        }]

    });


    $("#txtCalendarioNom_Numero").dxNumberBox({
        tabIndex: 25301348,
        label: "Número",
        min: 1,
        max: 5,
        onValueChanged: function (data) {
            Datos_CalendarioNom_IntEvento = data.value;

            // Validar campo vacío
            if (Datos_CalendarioNom_IntEvento == '' || Datos_CalendarioNom_IntEvento == null) {
                $('#txtCalendarioNom_Numero').dxNumberBox({}).dxValidator({
                    validationGroup: ValidarGestionCalendarioNom,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'El número es requerido.'
                    }, {
                        type: "stringLength",
                        max: 1,
                        min: 1,
                        message: "El campo número sólo permite un digito.",

                    }]
                });
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionCalendarioNom,
        validationRules: [{
            type: "required",
            message: "El número es requerido.",

        }, {
            type: "stringLength",
            max: 1,
            min: 1,
            message: "El campo número sólo permite un digito.",

        }]
    });


    $("#txtCalendarioNom_Festivos").dxNumberBox({
        tabIndex: 25301343,
        label: "Festivos",
        onValueChanged: function (data) {
            Datos_CalendarioNom_IntFestivos = data.value;
        }
    });


    $("#txtCalendarioNom_Descipcion").dxTextBox({
        tabIndex: 25301349,
        label: "Descripción",
        onValueChanged: function (data) {
            Datos_CalendarioNom_StrTexto1 = data.value;
        }
    }).dxValidator({
        validationGroup: ValidarGestionCalendarioNom,
        validationRules: [{
            type: "stringLength",
            max: 100,
            min: 0,
            message: "La descripción no puede ser mayor a los 100 caracteres."

        }]
    });

    $("#txtCalendarioNom_NovedadesPeriodo").dxCheckBox({
        tabIndex: 25301350,
        value: false,
        text: 'Novedades Periodo',
        onValueChanged: function (data) {
            Datos_CalendarioNom_IntNovedadesP = (data.value) ? 1 : 0;
        }
    });

    //Botón guardar
    $("#BtnGuardarCalendarioNom").dxButton({
        tabIndex: 25301351,
        icon: 'save',
        text: "Guardar",
        type: "default",
        validationGroup: ValidarGestionCalendarioNom,
        onClick: function (e) {

            // Validar campo vacío
            if (Datos_CalendarioNom_DatFechaInicial == '' || Datos_CalendarioNom_DatFechaInicial == null) {
                $('#txtCalendarioNom_FechaInicial').dxDateBox({}).dxValidator({
                    validationGroup: ValidarGestionCalendarioNom,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'La fecha inicial es requerida.'
                    }]
                });
            }

            // Validar campo vacío
            if (Datos_CalendarioNom_DatFechaFinal == '' || Datos_CalendarioNom_DatFechaFinal == null) {
                $('#txtCalendarioNom_FechaFinal').dxDateBox({}).dxValidator({
                    validationGroup: ValidarGestionCalendarioNom,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'La fecha final es requerida.'
                    }]
                });
            }

            // Validar campo vacío
            if (Datos_CalendarioNom_IntDias == '' || Datos_CalendarioNom_IntDias == null) {
                $('#txtCalendarioNom_Dias').dxNumberBox({}).dxValidator({
                    validationGroup: ValidarGestionCalendarioNom,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'El día es requerido.'
                    }]
                });
            }

            // Validar campo vacío
            if (Datos_CalendarioNom_IntHoras == '' || Datos_CalendarioNom_IntHoras == null) {
                $('#txtCalendarioNom_Horas').dxNumberBox({}).dxValidator({
                    validationGroup: ValidarGestionCalendarioNom,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'La hora es requerida.'
                    }]
                });
            }

            // Validar campo vacío
            if (Datos_CalendarioNom_IntMes == '' || Datos_CalendarioNom_IntMes == null) {
                $('#txtCalendarioNom_Mes').dxNumberBox({}).dxValidator({
                    validationGroup: ValidarGestionCalendarioNom,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'El mes es requerido.'
                    }]
                });
            }

            // Validar campo vacío
            if (Datos_CalendarioNom_IntEvento == '' || Datos_CalendarioNom_IntEvento == null) {
                $('#txtCalendarioNom_Numero').dxNumberBox({}).dxValidator({
                    validationGroup: ValidarGestionCalendarioNom,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'El número es requerido.'
                    }, {
                        type: "stringLength",
                        max: 1,
                        min: 1,
                        message: "El campo número sólo permite un digito.",

                    }]
                });
            }

            var result = e.validationGroup.validate();
            if (result.isValid) {
                GuardarCalendarioNom();
            }
        }

    });

    $("#BtnCancelarCalendarioNom").dxButton({
        tabIndex: 25301352,
        icon: "close",
        text: "Cerrar",
        type: "normal",
        onClick: function (e) {
            CalendarioNomIrAConsulta();
        }
    });


    //Guardar CalendarioNom
    function GuardarCalendarioNom() {
        //Nuevo
        if (Proceso == "Nuevo") {
            var ObjCalendarioNom = ({

                DatFechaInicial: Datos_CalendarioNom_DatFechaInicial,
                DatFechaFinal: Datos_CalendarioNom_DatFechaFinal,
                IntAno: Datos_CalendarioNom_IntAno,
                IntPeriodo: Datos_CalendarioNom_IntPeriodo,
                IntHoras: Datos_CalendarioNom_IntHoras,
                IntMes: Datos_CalendarioNom_IntMes,
                IntEvento: Datos_CalendarioNom_IntEvento,
                IntDias: Datos_CalendarioNom_IntDias,
                IntFestivos: Datos_CalendarioNom_IntFestivos,
                StrTexto1: Datos_CalendarioNom_StrTexto1,
                IntNovedadesP: Datos_CalendarioNom_IntNovedadesP,

            });

            SrvCalendarioNom.Guardar(ObjCalendarioNom).then(function (data) {
                data = data.Datos;
                var nuevaCalendarioNom = [
                                {

                                    IdCalendarioNom: data.IdCalendarioNom,
                                    DatFechaInicial: data.DatFechaInicial,
                                    DatFechaFinal: data.DatFechaFinal,
                                    IntAno: data.IntAno,
                                    IntPeriodo: data.IntPeriodo,
                                    IntHoras: data.IntHoras,
                                    IntMes: data.IntMes,
                                    IntEvento: data.IntEvento,
                                    IntDias: data.IntDias,
                                    IntFestivos: data.IntFestivos,
                                    StrTexto1: data.StrTexto1,
                                    IntNovedadesP: data.IntNovedadesP,


                                }];



                CodigoCalendarioNomGlobal = data.IdCalendarioNom;
                $rootScope.cargarCalendarioNom(nuevaCalendarioNom);
                FocoRegistro(data.IdCalendarioNom);

                DevExpress.ui.notify("Registro almacenado correctamente.", 'success', 3000);
                $rootScope.editarCalendarioNom(data);
            }, function (response) {
                $('#txtIdCalendarioNom').focus();
            });
        }
        //Editar
        if (Proceso == "Editar") {

            var ObjCalendarioNom = ({

                DatFechaInicial: Datos_CalendarioNom_DatFechaInicial,
                DatFechaFinal: Datos_CalendarioNom_DatFechaFinal,
                IntAno: Datos_CalendarioNom_IntAno,
                IntPeriodo: Datos_CalendarioNom_IntPeriodo,
                IntHoras: Datos_CalendarioNom_IntHoras,
                IntMes: Datos_CalendarioNom_IntMes,
                IntEvento: Datos_CalendarioNom_IntEvento,
                IntDias: Datos_CalendarioNom_IntDias,
                IntFestivos: Datos_CalendarioNom_IntFestivos,
                StrTexto1: Datos_CalendarioNom_StrTexto1,
                IntNovedadesP: Datos_CalendarioNom_IntNovedadesP,

            });

            SrvCalendarioNom.Editar(ObjCalendarioNom, Datos_CalendarioNom_IntAno, Datos_CalendarioNom_IntPeriodo).then(function (data) {
                data = data.Datos;
                var CalendarioNomActualizado =


                                {

                                    IdCalendarioNom: data.IdCalendarioNom,
                                    DatFechaInicial: data.DatFechaInicial,
                                    DatFechaFinal: data.DatFechaFinal,
                                    IntAno: data.IntAno,
                                    IntPeriodo: data.IntPeriodo,
                                    IntHoras: data.IntHoras,
                                    IntMes: data.IntMes,
                                    IntEvento: data.IntEvento,
                                    IntDias: data.IntDias,
                                    IntFestivos: data.IntFestivos,
                                    StrTexto1: data.StrTexto1,
                                    IntNovedadesP: data.IntNovedadesP,

                                }



                //Si solo cbio datos del CalendarioNom, entonces solo hacemos update
                AlmacenCalendarioNom.push([{
                    type: "update",
                    key: CodigoCalendarioNomGlobal,
                    data: CalendarioNomActualizado
                }]);

                CodigoCalendarioNomGlobal = data.IdCalendarioNom;
                LimpiarCalendarioNom();
                FocoRegistro(data.IdCalendarioNom);

                LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
                CalendarioNomIrAConsulta();
            }, function (response) {
                $('#txtIdCalendarioNom').focus();
            });
        }

    }


    function FocoRegistro(registro) {
        setTimeout(function () {
            $("#gridCalendarioNom").dxDataGrid({ focusedRowKey: registro });
        }, 500);
    }

    //Nuevo
    $rootScope.nuevaCalendarioNom = function () {
        LimpiarCalendarioNom();

        Proceso = "Nuevo";
        $('input[accesskey="IdCalendarioNom"]').attr('id', 'txtIdCalendarioNom');
        setTimeout(function () {
            $('#txtIdCalendarioNom').focus();
        }, 300);


        $("#gridFestivos").hide();
        
    }

    //Editar
    $rootScope.editarCalendarioNom = function (data, solo_ver) {

        //Se agrega este proceso para validar si el usuario le dio ver o editar
        if (solo_ver == undefined) {
            solo_ver = false;
        }

        if (solo_ver == true) {

            function ConsultarFestivos(FechaInicial, FechaFinal) {

                //Grid Festivos
                $("#gridFestivos").dxDataGrid({
                    dataSource: DevExpress.data.AspNet.createStore({
                        key: 'IdSeguridad',
                        loadUrl: sessionStorage.getItem("RutaServicios") + 'api/Festivos/ConsultarFestivoEntreFechas?fechainicial=' + FechaInicial + '&fechafinal=' + FechaFinal,
                        insertUrl: sessionStorage.getItem("RutaServicios") + 'api/Festivos/InsertarGrid',
                        updateUrl: sessionStorage.getItem("RutaServicios") + 'api/Festivos/ActualizarNew',
                        deleteUrl: sessionStorage.getItem("RutaServicios") + 'api/Festivos/EliminarGrid',
                        onBeforeSend: function (method, ajaxOptions) {

                            ajaxOptions.data.filter = "['fechainicial','" + FechaInicial + "']"

                            ajaxOptions.data.filter = "['fechafinal','" + FechaFinal + "']"

                            ajaxOptions.headers = {
                                'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                            };
                        }
                    }),
                    sorting: {
                        mode: 'multiple',
                    },
                    keyboardNavigation: {
                        enterKeyAction: 'startEdit',
                        enterKeyDirection: 'row',
                        editOnKeyPress: true,
                    },
                    editing: {
                        mode: "row",
                        startEditAction: 'dblClick',
                        allowUpdating: false,
                        allowAdding: false,
                        allowDeleting: false,
                        useIcons: true,
                        newRowPosition: 'last',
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
                    rowAlternationEnabled: true,
                    showRowLines: true,
                    showColumnLines: true,
                    showBorders: true,
                    focusedRowEnabled: true,
                    key: ["IdSeguridad"],
                    filterRow: {
                        visible: true,
                        //applyFilter: "auto"
                    },
                    headerFilter: {
                        visible: true
                    },

                    // Insertar
                    onRowInserting: function (e) {
                        $("#gridFestivos").dxDataGrid({ focusedRowKey: "" });
                        DevExpress.ui.notify("Registro guardado", 'success', 3000);
                    },

                    //Actualizar
                    onRowUpdating: function (e) {
                        DevExpress.ui.notify("Registro actualizado", 'success', 3000);
                    },

                    //Eliminar
                    onRowRemoved: function (e) {
                        DevExpress.ui.notify("Registro eliminado con éxito", 'success', 3000);
                    },

                    onToolbarPreparing: function (e) {
                        var dataGrid = e.component;

                        e.toolbarOptions.items.unshift({
                            location: 'before',
                            template() {
                                return $('<div style="font-size: 15px;">')
                                  .append(
                                    $('<span>')
                                      .text('Festivos')
                                  );
                            },
                        }),

                        e.toolbarOptions.items.unshift({
                            location: "after",
                            widget: "dxButton",
                            options: {
                                icon: "refresh", elementAttr: { title: "Actualizar" },
                                onClick: function () {
                                    $("#gridFestivos").dxDataGrid("instance").refresh();
                                }
                            }
                        })
                    },
                    columns: [
                            {
                                caption: 'Día Festivo',
                                dataField: 'DatFecha',
                                dataType: 'date',
                                validationRules: [{
                                    type: 'required',
                                    message: 'Este campo es requerido',
                                }],
                            },
                            {
                                caption: 'Descripción',
                                dataField: 'StrDescripcion',
                                dataType: 'string',
                                validationRules: [
                                    {
                                        type: "stringLength",
                                        max: 50,
                                        message: "Descripción no puede ser mayor a 100 caracteres."
                                    }
                                ],
                            },
                    ]
                });
            }

        } else {

            function ConsultarFestivos(FechaInicial, FechaFinal) {

                //Grid Festivos
                $("#gridFestivos").dxDataGrid({
                    dataSource: DevExpress.data.AspNet.createStore({
                        key: 'IdSeguridad',
                        loadUrl: sessionStorage.getItem("RutaServicios") + 'api/Festivos/ConsultarFestivoEntreFechas?fechainicial=' + FechaInicial + '&fechafinal=' + FechaFinal,
                        insertUrl: sessionStorage.getItem("RutaServicios") + 'api/Festivos/InsertarGrid',
                        updateUrl: sessionStorage.getItem("RutaServicios") + 'api/Festivos/ActualizarNew',
                        deleteUrl: sessionStorage.getItem("RutaServicios") + 'api/Festivos/EliminarGrid',
                        onBeforeSend: function (method, ajaxOptions) {

                            ajaxOptions.data.filter = "['fechainicial','" + FechaInicial + "']"

                            ajaxOptions.data.filter = "['fechafinal','" + FechaFinal + "']"

                            ajaxOptions.headers = {
                                'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                            };
                        }
                    }),
                    sorting: {
                        mode: 'multiple',
                    },
                    keyboardNavigation: {
                        enterKeyAction: 'startEdit',
                        enterKeyDirection: 'row',
                        editOnKeyPress: true,
                    },
                    editing: {
                        mode: "row",
                        startEditAction: 'dblClick',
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
                            saveAllChanges: "Salvar cambios",
                            saveRowChanges: "Salvar",
                            undeleteRow: "Recuperar",
                            validationCancelChanges: "Cancelar cambios"
                        },
                    },
                    rowAlternationEnabled: true,
                    showRowLines: true,
                    showColumnLines: true,
                    showBorders: true,
                    focusedRowEnabled: true,
                    key: ["IdSeguridad"],
                    filterRow: {
                        visible: true,
                        //applyFilter: "auto"
                    },
                    headerFilter: {
                        visible: true
                    },

                    // Insertar
                    onRowInserting: function (e) {
                        $("#gridFestivos").dxDataGrid({ focusedRowKey: "" });
                        DevExpress.ui.notify("Registro guardado", 'success', 3000);
                    },

                    //Actualizar
                    onRowUpdating: function (e) {
                        DevExpress.ui.notify("Registro actualizado", 'success', 3000);
                    },

                    //Eliminar
                    onRowRemoved: function (e) {
                        DevExpress.ui.notify("Registro eliminado con éxito", 'success', 3000);
                    },

                    onToolbarPreparing: function (e) {
                        var dataGrid = e.component;

                        e.toolbarOptions.items.unshift({
                            location: 'before',
                            template() {
                                return $('<div style="font-size: 15px;">')
                                  .append(
                                    $('<span>')
                                      .text('Festivos')
                                  );
                            },
                        }),

                        e.toolbarOptions.items.unshift({
                            location: "after",
                            widget: "dxButton",
                            options: {
                                icon: "refresh", elementAttr: { title: "Actualizar" },
                                onClick: function () {
                                    $("#gridFestivos").dxDataGrid("instance").refresh();
                                }
                            }
                        })
                    },
                    columns: [
                            {
                                caption: 'Día Festivo',
                                dataField: 'DatFecha',
                                dataType: 'date',
                                validationRules: [{
                                    type: 'required',
                                    message: 'Este campo es requerido',
                                }],
                            },
                            {
                                caption: 'Descripción',
                                dataField: 'StrDescripcion',
                                dataType: 'string',
                                validationRules: [
                                    {
                                        type: "stringLength",
                                        max: 50,
                                        message: "Descripción no puede ser mayor a 100 caracteres."
                                    }
                                ],
                            },
                    ]
                });
            }

        }

        CodigoCalendarioNomGlobal = data.IdCalendarioNom;

        $("#txtCalendarioNom_Periodo").dxNumberBox({ value: data.IntPeriodo, disabled: solo_ver });
        Set_CalendarioNom_DatFechaInicial(data.DatFechaInicial, solo_ver);
        Set_CalendarioNom_DatFechaFinal(data.DatFechaFinal, solo_ver);
        Set_CalendarioNom_Dias(data.IntDias, solo_ver);
        Set_CalendarioNom_Horas(data.IntHoras, solo_ver);
        Set_CalendarioNom_Mes(data.IntMes, solo_ver);
        Set_CalendarioNom_Numero(data.IntEvento, solo_ver);
        $("#txtCalendarioNom_Descipcion").dxTextBox({ value: data.StrTexto1, disabled: solo_ver });
        $("#txtCalendarioNom_Festivos").dxNumberBox({ value: data.IntFestivos, disabled: solo_ver });
        $("#txtCalendarioNom_Años").dxNumberBox({ value: data.IntAno, disabled: true });
        $("#txtCalendarioNom_NovedadesPeriodo").dxCheckBox({ value: data.IntNovedadesP, disabled: solo_ver });


        Proceso = "Editar";

        ConsultarFestivos(data.DatFechaInicial, data.DatFechaFinal);
        $("#txtCalendarioNom_Periodo").dxNumberBox({ disabled: true });
        $("#BtnGuardarCalendarioNom").dxButton({
            visible: !solo_ver//Se agrega este proceso para validar si el usuario le dio ver o editar
        });
        setTimeout(function () {
            $("#txtCalendarioNom_FechaInicial").dxDateBox("instance").focus();
        }, 500);

        $("#gridFestivos").show();
    }



    //Limpia la pantalla para crear nuevo registro
    LimpiarCalendarioNom = function () {

        var Datos_CalendarioNom_usuario = JSON.parse(sessionStorage.getItem("DatosUsuario"));

        $("#txtCalendarioNom_Periodo").dxNumberBox({ value: "", disabled: false });
        Set_CalendarioNom_DatFechaInicial('', false);
        Set_CalendarioNom_DatFechaFinal('', false);
        Set_CalendarioNom_Dias('', false);
        Set_CalendarioNom_Horas('', false);
        Set_CalendarioNom_Mes('', false);
        Set_CalendarioNom_Numero('', false);
        $("#txtCalendarioNom_Descipcion").dxTextBox({ value: "", disabled: false });
        $("#txtCalendarioNom_Festivos").dxNumberBox({ value: 0, disabled: false });
        $("#txtCalendarioNom_Años").dxNumberBox({ value: Datos_CalendarioNom_usuario[0].IntAnoAd, disabled: false });
        $("#txtCalendarioNom_NovedadesPeriodo").dxCheckBox({ value: "", disabled: false });


        Proceso = "Nuevo";
        $('.validation-summary-errors').remove();
        $("#BtnGuardarCalendarioNom").dxButton({
            visible: true//Se agrega este proceso para validar si el usuario le dio ver o editar
        });
    }


    document.addEventListener('keyup', function (evt) {
        //Validos tecla F2 para actualizar
        if (evt.key == 'F2' && Editar == "visibility") {
            //Validos si la clave primaria del maestro esta llena
            if (CodigoCalendarioNomGlobal != undefined && CodigoCalendarioNomGlobal != "") {
                AlmacenCalendarioNom.byKey(CodigoCalendarioNomGlobal)
                    .done(function (data) {
                        CalendarioNomIrAGestion();
                        $rootScope.editarCalendarioNom(data);
                    })
                    .fail(function (error) {
                        console.log(error);
                    });
            }
        }

    });

});


// Funciones para asignar valores a los campos
function Set_CalendarioNom_DatFechaInicial(DatFechaInicial_CalendarioNom, deshabilitado) {
    $('#txtCalendarioNom_FechaInicial').dxDateBox({ value: DatFechaInicial_CalendarioNom, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_CalendarioNom_DatFechaFinal(DatFechaFinal_CalendarioNom, deshabilitado) {
    $('#txtCalendarioNom_FechaFinal').dxDateBox({ value: DatFechaFinal_CalendarioNom, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_CalendarioNom_Dias(Dias_CalendarioNom, deshabilitado) {
    $('#txtCalendarioNom_Dias').dxNumberBox({ value: Dias_CalendarioNom, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_CalendarioNom_Horas(Horas_CalendarioNom, deshabilitado) {
    $('#txtCalendarioNom_Horas').dxNumberBox({ value: Horas_CalendarioNom, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_CalendarioNom_Mes(Mes_CalendarioNom, deshabilitado) {
    $('#txtCalendarioNom_Mes').dxNumberBox({ value: Mes_CalendarioNom, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_CalendarioNom_Numero(Numero_CalendarioNom, deshabilitado) {
    $('#txtCalendarioNom_Numero').dxNumberBox({ value: Numero_CalendarioNom, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

//Gestionar consulta y edición
function CalendarioNomIrAConsulta() {
    $("#PnlGridCalendarioNom").show();
    $("#PnlGestionCalendarioNom").hide();
}

function CalendarioNomIrAGestion() {
    $("#PnlGridCalendarioNom").hide();
    $("#PnlGestionCalendarioNom").show();
}
