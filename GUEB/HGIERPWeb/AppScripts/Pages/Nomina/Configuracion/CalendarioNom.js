CalendarioNom_Storage = [];
AlmacenCalendarioNom = new DevExpress.data.ArrayStore({
    key: "IntEmpresa",
    data: CalendarioNom_Storage
});

var CodigoCalendarioNomGlobal;

var Datos_CalendarioNom_IntAno = 0,
    Datos_CalendarioNom_IntPeriodo = 0,
    txt_hgi_CalendarioNom_DatFechaInicial = new Date().toDateString();
    txt_hgi_CalendarioNom_DatFechaFinal = new Date().toDateString();
    Datos_CalendarioNom_IntHoras = 0,
    Datos_CalendarioNom_IntMes = 0,
    Datos_CalendarioNom_IntEvento = 0,
    Datos_CalendarioNom_IntDias = 0,
    Datos_CalendarioNom_IntFestivos = 0,
    Datos_CalendarioNom_StrTexto1 = "0",
    Datos_CalendarioNom_IntNovedadesP = 0,
    Datos_CalendarioNom_IdSeguridad = "",
    Proceso = "Nuevo";


//Controlador de Consulta de Grid
app.controller('ConsultaCalendarioNomController', function ConsultaCalendarioNomController($scope, $rootScope, $location, SrvCalendarioNom) {

    //Se definen titulos para la pagina y su ubicación
    $('#lbltituloPagina').text("Maestro de Calendario");
    $('#lblRutaPagina').text("CalendarioNomina");

    ObtenerCalendarioNom();

    function ObtenerCalendarioNom() {
        CalendarioNom_Storage = [];

        SrvCalendarioNom.Obtener().then(function (response) {

            Eliminar = response.Eliminar;
            Agregar = response.Ingresar;
            Editar = response.Editar
            AlmacenCalendarioNom = new DevExpress.data.ArrayStore({
                key: "IntEmpresa",
                data: response.Datos
            });

            //Cargar Grid gridCalendarioNom
            $("#gridCalendarioNom").dxDataGrid({
                dataSource: {
                    store: AlmacenCalendarioNom,
                    reshapeOnPush: true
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
                focusedRowEnabled: false,
                keyExpr: "IntEmpresa",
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
                    $("#gridCalendarioNom").dxDataGrid({
                        onToolbarPreparing: function (e) {
                            e.toolbarOptions.items.unshift({

                                location: "after",
                                widget: "dxButton",
                                options: {
                                    icon: "refresh", elementAttr: { title: "Actualizar" },
                                    onClick: function () {
                                        ObtenerCalendarioNom();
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
                                            $rootScope.nuevoCalendarioNom();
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
                                ObtenerCalendarioNom();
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
                                $rootscope.nuevoCalendarioNom();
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
                    width: "auto",
                    cellTemplate: function (container, options) {

                        Agregar = options.data.Ingresar;

                        Editar = (Editar == true || Editar == "visibility") ? "visibility" : "hidden";
                        Eliminar = (Eliminar == true || Eliminar == "visibility") ? "visibility" : "hidden";

                        $("<div>")
                            .append(
                                $("<a style='display: inline-block; text-decoration: none;  margin-right:10px; visibility:" + Editar + " '  title='Editar' class='dx-link dx-link-edit dx-icon-edit' ></a>&nbsp;&nbsp; ").dxButton({
                                    elementAttr: { title: "Editar" },
                                    onClick: function () {
                                        CalendarioNomIrAGestion();
                                        $rootScope.editarCalendarioNom(options.data);
                                    }
                                }).removeClass("dx-button dx-button-normal dx-widget")
                        )
                        .append(
                                $("<a style='display: inline-block; text-decoration: none; visibility:" + Eliminar + "' class='dx-link dx-link-delete dx-icon-trash'></a>&nbsp;&nbsp;").dxButton({
                                    elementAttr: { title: "Eliminar" },
                                    onClick: function () {
                                        LoadSwalConfirm('error', 'Eliminar', '¿Desea eliminar el registro ' + options.data.IntPeriodo + '?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.EliminarCalendarioNom, options.data.IntPeriodo);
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
                    Format: "yyyy-MM-dd",
                    dataType: "date",

                }, {
                    caption: "Fecha Final",
                    dataField: "DatFechaFinal",
                    Format: "yyyy-MM-dd",
                    dataType: "date",

                }, {
                    caption: "Mes",
                    dataField: "IntMes",
                    dataType: "int",

                }

                ]

            });


        });

    }

    function CargarCalendarioNom(data) {
        if (data != "") {
            data.forEach(function (d) {
                Documentos = d;
                AlmacenCalendarioNom.push([{ type: "insert", data: Documentos }]);
            });
        }
    }
    ////**************************************************************************



    $scope.CodigoCalendarioNom;
    //Consultar CalendarioNom
    $rootScope.consultarCalendarioNom = function (data) {
        CalendarioNom = data;
        $rootScope.cargarCalendarioNom(CalendarioNom);
        $("#gridCalendarioNom").dxDataGrid({
            dataSource: {
                store: AlmacenCalendarioNom,
                reshapeOnPush: true
            }
        });
        $("#gridCalendarioNom").dxDataGrid("instance").refresh();

    }
    //Eliminar CalendarioNom
    $rootScope.EliminarCalendarioNom = function (CalendarioNom) {
        SrvCalendarioNom.Eliminar(CalendarioNom).then(function (dato) {
            AlmacenCalendarioNom.push([{
                type: "remove",
                key: CalendarioNom
            }]);

            $("#gridCalendarioNom").dxDataGrid("instance").refresh();
        });
    }

    //Boton actualizar
    $("#BtnGuardarCalendarioNom").dxButton({
        icon: "refresh", elementAttr: { title: "Actualizar" },
        onClick: function (e) {
            ObtenerCalendarioNom();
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

//Controlador de gestión del CalendarioNom
app.controller('GestionCalendarioNomController', function GestionCalendarioNomController($scope, $rootScope, $location, SrvCalendarioNom, SrvFestivos) {

    var ValidarGestionCalendarioNom = "ValidarGestionCalendarioNom";
    $("#summary_CalendarioNom").dxValidationSummary(
	{
	    validationGroup: ValidarGestionCalendarioNom
	});


    $("#txtCalendarioNom_Periodo").dxNumberBox({
        tabIndex: 0,
        name: "controltxtCalendarioNom_Periodo",
        onValueChanged: function (data) {
            Datos_CalendarioNom_IntPeriodo = data.value;
        }
    }).dxValidator({
        validationGroup: ValidarGestionCalendarioNom,
        validationRules: [{
            type: "required",
            message: "El periodo es requerida."
        }, {
            type: "stringLength",
            max: 4,
            min: 1,
            message: "El periodo no permite más de 4 caracteres"


        }]

    });


    $("#txtCalendarioNom_FechaInicial").dxDateBox({
        value: txt_hgi_CalendarioNom_DatFechaInicial,
        dataType: "date",
        accessKey: "controltxtCalendarioNom_FechaInicial",
        displayFormat: "yyyy-MM-dd",
        tabIndex: 1
        , onValueChanged: function (data) {
            if (data.value == "") {
                txt_hgi_CalendarioNom_DatFechaInicial = "";
            } else {
                txt_hgi_CalendarioNom_DatFechaInicial = new Date(data.value).toDateString();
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
        value: txt_hgi_CalendarioNom_DatFechaFinal,
        dataType: "date",
        accessKey: "txtCalendarioNom_FechaFinal",
        displayFormat: "yyyy-MM-dd",
        tabIndex: 2
        , onValueChanged: function (data) {
            if (data.value == "") {
                txt_hgi_CalendarioNom_DatFechaFinal = "";
            } else {
                txt_hgi_CalendarioNom_DatFechaFinal = new Date(data.value).toDateString();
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
        tabIndex: 3,
        name: "Dias",
        onValueChanged: function (data) {
            Datos_CalendarioNom_IntDias = data.value;
        }
    }).dxValidator({
        validationGroup: ValidarGestionCalendarioNom,
        validationRules: [{
            type: "required",
            message: "El día es requerido."
        }]

    });;


    $("#txtCalendarioNom_Horas").dxNumberBox({
        tabIndex: 4,
        name: "Horas",
        onValueChanged: function (data) {
            Datos_CalendarioNom_IntHoras = data.value;
        }
    }).dxValidator({
        validationGroup: ValidarGestionCalendarioNom,
        validationRules: [{
            type: "required",
            message: "La hora es requerida."
        }]

    });

    $("#txtCalendarioNom_Mes").dxNumberBox({
        tabIndex: 5,
        name: "Mes",
        onValueChanged: function (data) {
            Datos_CalendarioNom_IntMes = data.value;
        }
    }).dxValidator({
        validationGroup: ValidarGestionCalendarioNom,
        validationRules: [{
            type: "required",
            message: "El mes es requerido."
        }]

    });

    $("#txtCalendarioNom_Numero").dxNumberBox({
        tabIndex: 6,
        name: "Número",
        onValueChanged: function (data) {
            Datos_CalendarioNom_IntEvento = data.value;
        }
    }).dxValidator({
        validationGroup: ValidarGestionCalendarioNom,
        validationRules: [{
            type: "required",
            message: "El número es requerido"
        }, {
            type: "stringLength",
            max: 1,
            min: 0,
            message: "El número sólo permite un digito."
        }]
    });


    $("#txtCalendarioNom_Descipcion").dxTextBox({
        tabIndex: 7,
        name: "controltxtCalendarioNom_Descipcion",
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
        tabIndex: 8,
        value: false,
        text: 'Novedades Periodo',
        onValueChanged: function (data) {
            Datos_CalendarioNom_IntNovedadesP = (data.value) ? 1 : 0;
        }
    });


    $("#txtCalendarioNom_Festivos").dxNumberBox({
        tabIndex: 9,
        name: "Festivos",
        onValueChanged: function (data) {
             Datos_CalendarioNom_IntFestivos = data.value;
        }
    }).dxValidator({
        validationGroup: ValidarGestionCalendarioNom,
        validationRules: [{
            type: "required",
            message: "El festivo es requerido"
        }]
    });


    $("#txtCalendarioNom_Años").dxNumberBox({
        tabIndex: 10,
        name: "Año",
        onValueChanged: function (data) {
            Datos_CalendarioNom_IntAno = data.value;
        }
    }).dxValidator({
        validationGroup: ValidarGestionCalendarioNom,
        validationRules: [{
            type: "required",
            message: "El año es requerido"
        }]
    });

    //Botón guardar
    $("#BtnGuardarCalendarioNom").dxButton({
        tabIndex: 11,
        icon: 'save',
        text: "Guardar",
        type: "default",
        validationGroup: ValidarGestionCalendarioNom,
        onClick: function (e) {
            var result = e.validationGroup.validate();
            if (result.isValid) {
                GuardarCalendarioNom();
            }
        }

    });

    $("#BtnCancelarCalendarioNom").dxButton({
        icon: "close",
        text: "Cerrar",
        type: "normal",
        onClick: function (e) {
            $("#PnlGridCalendarioNom").show();
            $("#PnlGestionCalendarioNom").hide();
        }
    });


    //Guardar CalendarioNom
    function GuardarCalendarioNom() {
        //Nuevo
        if (Proceso == "Nuevo") {
            var ObjCalendarioNom = ({

                IdSeguridad: CodigoCalendarioNomGlobal,
                IntAno: Datos_CalendarioNom_IntAno,
                IntPeriodo: Datos_CalendarioNom_IntPeriodo,
                DatFechaInicial: txt_hgi_CalendarioNom_DatFechaInicial,
                DatFechaFinal: txt_hgi_CalendarioNom_DatFechaFinal,
                IntHoras: Datos_CalendarioNom_IntHoras,
                IntMes: Datos_CalendarioNom_IntMes,
                IntEvento: Datos_CalendarioNom_IntEvento,
                IntDias: Datos_CalendarioNom_IntDias,
                IntFestivos: Datos_CalendarioNom_IntFestivos,
                StrTexto1: Datos_CalendarioNom_StrTexto1,
                IntNovedadesP: Datos_CalendarioNom_IntNovedadesP

            });

            SrvCalendarioNom.Guardar(ObjCalendarioNom).then(function (data) {


                var nuevoCalendarioNom = [
                                {
                                    IdSeguridad: data.IdSeguridad,
                                    IntAno: data.IntAno,
                                    IntPeriodo: data.IntPeriodo,
                                    DatFechaInicial: data.DatFechaInicial,
                                    DatFechaFinal: data.DatFechaFinal,
                                    IntHoras: data.IntHoras,
                                    IntMes: data.IntMes,
                                    IntEvento: data.IntEvento,
                                    IntDias: data.IntDias,
                                    IntFestivos: data.IntFestivos,
                                    StrTexto1: data.StrTexto1,
                                    IntNovedadesP: data.IntNovedadesP


                                }];

                CodigoCalendarioNomGlobal = data.Datos.IntEmpresa;
                $rootScope.cargarCalendarioNom(nuevoCalendarioNom);
                FocoRegistro(data.Datos.IntEmpresa);
                $("#gridCalendarioNom").dxDataGrid("instance").refresh();
                $("#gridCalendarioNom").dxDataGrid("instance").focus();

                //Cierro la vista modal
                //cerrarModal('modal_CalendarioNom');
                $("#PnlGridCalendarioNom").show();
                $("#PnlGestionCalendarioNom").hide();
                LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctente.', 'btn btn-success', 'Aceptar');
            }, function (response) {
                $('#txtCalendarioNom_Id').focus();
            });
        }
        //Editar
        if (Proceso == "Editar") {

            var ObjCalendarioNom = ({

                IdSeguridad: CodigoCalendarioNomGlobal,
                IntAno: Datos_CalendarioNom_IntAno,
                IntPeriodo: Datos_CalendarioNom_IntPeriodo,
                DatFechaInicial: txt_hgi_CalendarioNom_DatFechaInicial,
                DatFechaFinal: txt_hgi_CalendarioNom_DatFechaFinal,
                IntHoras: Datos_CalendarioNom_IntHoras,
                IntMes: Datos_CalendarioNom_IntMes,
                IntEvento: Datos_CalendarioNom_IntEvento,
                IntDias: Datos_CalendarioNom_IntDias,
                IntFestivos: Datos_CalendarioNom_IntFestivos,
                StrTexto1: Datos_CalendarioNom_StrTexto1,
                IntNovedadesP: Datos_CalendarioNom_IntNovedadesP


            });

            SrvCalendarioNom.Editar(ObjCalendarioNom, CodigoCalendarioNomGlobal).then(function (data) {

                var CalendarioNomActualizado =


                                {
                                    IdSeguridad: data.IdSeguridad,
                                    IntAno: data.IntAno,
                                    IntPeriodo: data.IntPeriodo,
                                    DatFechaInicial: data.DatFechaInicial,
                                    DatFechaFinal: data.DatFechaFinal,
                                    IntHoras: data.IntHoras,
                                    IntMes: data.IntMes,
                                    IntEvento: data.IntEvento,
                                    IntDias: data.IntDias,
                                    IntFestivos: data.IntFestivos,
                                    StrTexto1: data.StrTexto1,
                                    IntNovedadesP: data.IntNovedadesP

                                }



                //Si solo cbio datos del CalendarioNom, entonces solo hacemos update
                AlmacenCalendarioNom.push([{
                    type: "update",
                    key: data.Datos.IntEmpresa,
                    data: CalendarioNomActualizado
                }]);

                LimpiarCalendarioNom();
                FocoRegistro(data.Datos.IntEmpresa);
                $("#gridCalendarioNom").dxDataGrid("instance").refresh();
                $("#gridCalendarioNom").dxDataGrid("instance").focus();
                //Cierro la vista modal				
                //cerrarModal('modal_CalendarioNom');
                $("#PnlGridCalendarioNom").show();
                $("#PnlGestionCalendarioNom").hide();
                LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctente.', 'btn btn-success', 'Aceptar');
            }, function (response) {
                $('#Periodofocus').focus();
            });
        }

    }


    function FocoRegistro(registro) {
        setTimeout(function () {
            $("#gridCalendarioNom").dxDataGrid({ focusedRowKey: registro });
        }, 500);
    }

    //Nuevo
    $rootScope.nuevoCalendarioNom = function () {
        LimpiarCalendarioNom();
        Proceso = "Nuevo";
        $('input[accesskey="IntPeriodo"]').attr('id', 'txtCalendarioNom_Periodo');
        setTimeout(function () {
            $("input[name=controltxtCalendarioNom_Periodo]").focus();
        }, 300);



        // Ocultar la grid de festivos

        $("#CalendarioNomFestivos").hide();
    }

    //Editar
    $rootScope.editarCalendarioNom = function (data) {
        CodigoCalendarioNomGlobal = data.IntPeriodo;

        $("#txtCalendarioNom_Periodo").dxNumberBox({ value: data.IntPeriodo });
        $("#txtCalendarioNom_Periodo").dxNumberBox({ disabled: false });
        $("#txtCalendarioNom_FechaInicial").dxDateBox({ value: data.DatFechaInicial });
        $("#txtCalendarioNom_FechaFinal").dxDateBox({ value: data.DatFechaFinal });
        $("#txtCalendarioNom_Dias").dxNumberBox({ value: data.IntDias });
        $("#txtCalendarioNom_Horas").dxNumberBox({ value: data.IntHoras });
        $("#txtCalendarioNom_Mes").dxNumberBox({ value: data.IntMes });
        $("#txtCalendarioNom_Numero").dxNumberBox({ value: data.IntEvento });
        $("#txtCalendarioNom_Descipcion").dxTextBox({ value: data.StrTexto1});
        $("#txtCalendarioNom_Festivos").dxNumberBox({ value: data.IntFestivos});
        $("#txtCalendarioNom_Años").dxNumberBox({ value: data.IntAno });
        $("#txtCalendarioNom_NovedadesPeriodo").dxCheckBox({ value: data.IntNovedadesP });


        Proceso = "Editar";
        setTimeout(function () {
            // Bloqueamos los campos que no se pueden modificar
            $("#txtCalendarioNom_Periodo").dxNumberBox({ disabled: true });
            $("#txtCalendarioNom_Años").dxNumberBox({ disabled: true });
            //Envios el foco a la Fecha Inicial del registro
            $('input[name="controltxtCalendarioNom_Periodo"]').focus();
        }, 500);


        //Mostrar la grid

        $("#CalendarioNomFestivos").show();
    }



    //Limpia la pantalla para crear nuevo registro
    LimpiarCalendarioNom = function () {
        $("#txtCalendarioNom_Periodo").dxNumberBox({ value: "" });
        $("#txtCalendarioNom_Periodo").dxNumberBox({ disabled: false });
        $("#txtCalendarioNom_FechaInicial").dxDateBox({ value: "" });
        $("#txtCalendarioNom_FechaFinal").dxDateBox({ value: "" });
        $("#txtCalendarioNom_Dias").dxNumberBox({ value: "" });
        $("#txtCalendarioNom_Horas").dxNumberBox({ value: "" });
        $("#txtCalendarioNom_Mes").dxNumberBox({ value: "" });
        $("#txtCalendarioNom_Numero").dxNumberBox({ value: "" });
        $("#txtCalendarioNom_Descipcion").dxTextBox({ value: "" });
        $("#txtCalendarioNom_Festivos").dxNumberBox({ value: "" });
        $("#txtCalendarioNom_Años").dxNumberBox({ value: "" });
        $("#txtCalendarioNom_Años").dxNumberBox({ disabled: false });
        $("#txtCalendarioNom_NovedadesPeriodo").dxCheckBox({ value: "" });


        Proceso = "Nuevo";
        $('.validation-summary-errors').remove();
    }


    document.addEventListener('keyup', function (evt) {
        //Validos tecla F2 para actualizar
        if (evt.key == 'F2' && Editar == "visibility") {
            //Validos si la clave primaria del maestro esta llena
            if (CodigoCalendarioNomGlobal != undefined && CodigoCalendarioNomGlobal != "") {
                AlmacenCalendarioNom.byKey(CodigoCalendarioNomGlobal)
                    .done(function (data) {
                        //abrirModal('modal_CalendarioNom');
                        $("#PnlGridCalendarioNom").hide();
                        $("#PnlGestionCalendarioNom").show();
                        $rootScope.editarCalendarioNom(data);
                    })
                    .fail(function (error) {
                        console.log(error);
                    });
            }
        }

    });




    /*Cargar Grid de Festivos*/
    $("#CalendarioNomFestivos").dxDataGrid({
        dataSource: {
            store: AlmacenCalendarioNom,
            reshapeOnPush: true
        },
        "export": {
            enabled: true,
            fileName: "Festivos",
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
                        ObtenerCalendarioNom();
                    }
                }
            })
        },

        columns: [

            {
                caption: "Día Festivo",
                dataField: "DatFecha",
                Format: "yyyy-MM-dd",
                dataType: "date"

            }


            ]
    });

});


//Gestionar consulta y edición
function CalendarioNomIrAConsulta() {
    $("#PnlGridCalendarioNom").show();
    $("#PnlGestionCalendarioNom").hide();
}

function CalendarioNomIrAGestion() {
    $("#PnlGridCalendarioNom").hide();
    $("#PnlGestionCalendarioNom").show();
}
