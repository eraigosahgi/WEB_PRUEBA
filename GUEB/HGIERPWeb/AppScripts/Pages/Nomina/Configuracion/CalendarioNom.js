var Agregar = false;
var Editar = false;
var Eliminar = false;
var CodigoCalendarioNomGlobal;
var ValidarGestionCalendarioNom = "ValidarGestionCalendarioNom";

CalendarioNom_Storage = [];
AlmacenCalendarioNom = new DevExpress.data.ArrayStore({
    key: "IdSeguridad",
    data: CalendarioNom_Storage
});

Festivos_Storage = [];
AlmacenFestivos = new DevExpress.data.ArrayStore({
    key: "IdSeguridad",
    data: Festivos_Storage
});

var Datos_CalendarioNom_IntAno = 0,
    Datos_CalendarioNom_IntPeriodo = 0,
    Datos_CalendarioNom_IntHoras = 0,
    Datos_CalendarioNom_IntMes = 0,
    Datos_CalendarioNom_IntEvento = 0,
    Datos_CalendarioNom_IntDias = 0,
    Datos_CalendarioNom_IntFestivos = 0,
    Datos_CalendarioNom_StrTexto1 = "0",
    Datos_CalendarioNom_IntNovedadesP = 0,
    Datos_CalendarioNom_IdSeguridad = "",
    txt_hgi_CalendarioNom_DatFechaInicial = new Date().toDateString();
txt_hgi_CalendarioNom_DatFechaFinal = new Date().toDateString();

//Controlador de Consulta de Grid
app.controller('ConsultaCalendarioNomController', function ConsultaCalendarioNomController($scope, $rootScope, $location, SrvCalendarioNom, SrvFestivos) {

    var datos_usuario = JSON.parse(sessionStorage.getItem("DatosUsuario"));

    //Se definen titulos para la pagina y su ubicación
    $('#lbltituloPagina').text("Calendario " + datos_usuario[0].IntAnoAd);
    $('#lblRutaPagina').text("Calendario Nómina");

    ObtenerCalendarioNom();

    function ObtenerCalendarioNom() {
        CalendarioNom_Storage = [];

        SrvCalendarioNom.Obtener(datos_usuario[0].IntAnoAd).then(function (response) {

            Eliminar = response.Eliminar;
            Agregar = response.Ingresar;
            Editar = response.Editar
            AlmacenCalendarioNom = new DevExpress.data.ArrayStore({
                key: "IdSeguridad",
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
                                        LoadSwalConfirm('error', 'Eliminar', '¿Desea eliminar el registro ' + (options.data.IntAno + "-" + options.data.IntPeriodo) + '?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.EliminarCalendarioNom, (options.data.IntAno + "-" + options.data.IntPeriodo));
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
    $rootScope.EliminarCalendarioNom = function (Calendario) {
        var datos = Calendario.split("-");
        var anyo = datos[0], periodo = datos[1];

        SrvCalendarioNom.Eliminar(anyo, periodo).then(function (data) {
            AlmacenCalendarioNom.push([{
                type: "remove",
                key: data.Datos.IdSeguridad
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

    $("#summary_CalendarioNom").dxValidationSummary(
	{
	    validationGroup: ValidarGestionCalendarioNom
	});

    $("#txtCalendarioNom_Periodo").dxNumberBox({
        tabIndex: 0,
        min: 1,
        accessKey: "IdSeguridad",
        onValueChanged: function (data) {
            Datos_CalendarioNom_IntPeriodo = data.value;
        },
        onFocusOut: function (data) {

            if (Proceso == "Nuevo") {
                MaestroExiste(AlmacenCalendarioNom, "IntPeriodo", "IntAno", data.component._changedValue);
            }
        }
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
        name: "Días",
        onValueChanged: function (data) {
            Datos_CalendarioNom_IntDias = data.value;
        }
    }).dxValidator({
        validationGroup: ValidarGestionCalendarioNom,
        validationRules: [{
            type: "required",
            message: "El día es requerido."
        }]

    });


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
        max: 12,
        min: 1,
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
        min: 1,
        max: 5,
        name: "Número",
        onValueChanged: function (data) {
            Datos_CalendarioNom_IntEvento = data.value;
        }
    }).dxValidator({
        validationGroup: ValidarGestionCalendarioNom,
        validationRules: [{
            type: "required",
            message: "El número es requerido",

        }, {
            type: "stringLength",
            max: 1,
            min: 1,
            message: "El campo número sólo permite un digito.",

        }]
    });


    $("#txtCalendarioNom_Festivos").dxNumberBox({
        tabIndex: 7,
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


    $("#txtCalendarioNom_Descipcion").dxTextBox({
        tabIndex: 8,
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
        tabIndex: 9,
        value: false,
        text: 'Novedades Periodo',
        onValueChanged: function (data) {
            Datos_CalendarioNom_IntNovedadesP = (data.value) ? 1 : 0;
        }
    });

    $("#txtCalendarioNom_Años").dxNumberBox({
        //tabIndex: 10,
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

    //Botón guardar
    $("#BtnGuardarCalendarioNom").dxButton({
        tabIndex: 10,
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

                IdSeguridad: Datos_CalendarioNom_IdSeguridad,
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

                                    IdSeguridad: data.Datos.IdSeguridad,
                                    IntAno: data.Datos.IntAno,
                                    IntPeriodo: data.Datos.IntPeriodo,
                                    DatFechaInicial: data.Datos.DatFechaInicial,
                                    DatFechaFinal: data.Datos.DatFechaFinal,
                                    IntHoras: data.Datos.IntHoras,
                                    IntMes: data.Datos.IntMes,
                                    IntEvento: data.Datos.IntEvento,
                                    IntDias: data.Datos.IntDias,
                                    IntFestivos: data.Datos.IntFestivos,
                                    StrTexto1: data.Datos.StrTexto1,
                                    IntNovedadesP: data.Datos.IntNovedadesP


                                }];

                CodigoCalendarioNomGlobal = data.Datos.IdSeguridad;
                $rootScope.cargarCalendarioNom(nuevoCalendarioNom);
                FocoRegistro(data.Datos.IdSeguridad);
                $("#gridCalendarioNom").dxDataGrid("instance").refresh();
                $("#gridCalendarioNom").dxDataGrid("instance").focus();

                //Cierro la vista modal
                //cerrarModal('modal_CalendarioNom');
                $("#PnlGridCalendarioNom").show();
                $("#PnlGestionCalendarioNom").hide();
                LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctente.', 'btn btn-success', 'Aceptar');
            }, function (response) {
                $('#txtIdSeguridad').focus();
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

            SrvCalendarioNom.Editar(ObjCalendarioNom, Datos_CalendarioNom_IntAno, Datos_CalendarioNom_IntPeriodo).then(function (data) {

                var CalendarioNomActualizado =


                                {
                                    IdSeguridad: data.Datos.IdSeguridad,
                                    IntAno: data.Datos.IntAno,
                                    IntPeriodo: data.Datos.IntPeriodo,
                                    DatFechaInicial: data.Datos.DatFechaInicial,
                                    DatFechaFinal: data.Datos.DatFechaFinal,
                                    IntHoras: data.Datos.IntHoras,
                                    IntMes: data.Datos.IntMes,
                                    IntEvento: data.Datos.IntEvento,
                                    IntDias: data.Datos.IntDias,
                                    IntFestivos: data.Datos.IntFestivos,
                                    StrTexto1: data.Datos.StrTexto1,
                                    IntNovedadesP: data.Datos.IntNovedadesP

                                }



                //Si solo cbio datos del CalendarioNom, entonces solo hacemos update
                AlmacenCalendarioNom.push([{
                    type: "update",
                    key: data.Datos.IdSeguridad,
                    data: CalendarioNomActualizado
                }]);

                LimpiarCalendarioNom();
                FocoRegistro(data.Datos.IdSeguridad);
                $("#gridCalendarioNom").dxDataGrid("instance").refresh();
                $("#gridCalendarioNom").dxDataGrid("instance").focus();
                //Cierro la vista modal				
                //cerrarModal('modal_CalendarioNom');
                $("#PnlGridCalendarioNom").show();
                $("#PnlGestionCalendarioNom").hide();
                LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctente.', 'btn btn-success', 'Aceptar');
            }, function (response) {
                $('#txtIdSeguridad').focus();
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
        $('input[accesskey="IdSeguridad"]').attr('id', 'txtIdSeguridad');
        setTimeout(function () {
            $('#txtIdSeguridad').focus();
        }, 300);



        // Ocultar la grid de festivos

        $("#CalendarioNomFestivos").hide();
    }

    //Editar
    $rootScope.editarCalendarioNom = function (data) {
        CodigoCalendarioNomGlobal = data.IdSeguridad;

        $("#txtCalendarioNom_Periodo").dxNumberBox({ value: data.IntPeriodo });
        $("#txtCalendarioNom_Periodo").dxNumberBox({ disabled: false });
        $("#txtCalendarioNom_FechaInicial").dxDateBox({ value: data.DatFechaInicial });
        $("#txtCalendarioNom_FechaFinal").dxDateBox({ value: data.DatFechaFinal });
        $("#txtCalendarioNom_Dias").dxNumberBox({ value: data.IntDias });
        $("#txtCalendarioNom_Horas").dxNumberBox({ value: data.IntHoras });
        $("#txtCalendarioNom_Mes").dxNumberBox({ value: data.IntMes });
        $("#txtCalendarioNom_Numero").dxNumberBox({ value: data.IntEvento });
        $("#txtCalendarioNom_Descipcion").dxTextBox({ value: data.StrTexto1 });
        $("#txtCalendarioNom_Festivos").dxNumberBox({ value: data.IntFestivos });
        $("#txtCalendarioNom_Años").dxNumberBox({ value: data.IntAno });
        $("#txtCalendarioNom_NovedadesPeriodo").dxCheckBox({ value: data.IntNovedadesP });


        Proceso = "Editar";
        setTimeout(function () {
            // Bloqueamos los campos que no se pueden modificar
            $("#txtCalendarioNom_Periodo").dxNumberBox({ disabled: true });
            $("#txtCalendarioNom_Años").dxNumberBox({ disabled: true });
            //Envios el foco a la Fecha Inicial del registro
            $("#txtCalendarioNom_FechaInicial").dxDateBox("instance").focus();
        }, 500);


        //Mostrar la grid

        $("#CalendarioNomFestivos").show();
        LimpiarFestivos(data.DatFecha);
    }



    //Limpia la pantalla para crear nuevo registro
    LimpiarCalendarioNom = function () {

        var datos_usuario = JSON.parse(sessionStorage.getItem("DatosUsuario"));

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
        $("#txtCalendarioNom_Años").dxNumberBox({ value: datos_usuario[0].IntAnoAd });
        $("#txtCalendarioNom_Años").dxNumberBox({ disabled: true });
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


    /* FESTIVOS */

    function LimpiarFestivos(fechainicial, fechafinal) {
        Festivos_Storage = [];

        AlmacenFestivos = new DevExpress.data.ArrayStore({
            key: "IdSeguridad",
            data: []
        });

        // Obtener la grid
        $("#CalendarioNomFestivos").dxDataGrid({
            dataSource: {
                store: AlmacenFestivos,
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
                            ObtenerFestivoEntreFechas(fechainicial, fechafinal);
                        }
                    }
                })
            },

            columns: [

                {
                    caption: "Día Festivo",
                    dataField: "DatFecha",
                    format: "yyyy-MM-dd",
                    dataType: "date",
                }]
        });

    }

    // Obtener información
    function ObtenerFestivoEntreFechas(fechainicial, fechafinal) {
        Festivos_Storage = [];

        SrvFestivos.ObtenerFestivoEntreFechas(txt_hgi_CalendarioNom_DatFechaInicial, txt_hgi_CalendarioNom_DatFechaFinal).then(function (response) {

            //AlmacenFestivos = new DevExpress.data.ArrayStore({
            //    key: "IdSeguridad",
            //    data: response
            //});

            //Cargar Grid Festivos
            $("#CalendarioNomFestivos").dxDataGrid({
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

                // Insertar
                onRowInserting: function (e) {
                    console.log("Insertando " + e.data.DatFecha);

                    var ObjFestivos = ({


                        DatFecha: e.data.DatFecha,

                    });

                    SrvFestivos.Guardar(ObjFestivos).then(function (data) {

                        var nuevoFestivos = [
                    {

                        IdSeguridad: e.data.IdSeguridad,
                        DatFecha: e.data.DatFecha,

                    }];

                    });
                },

                //Actualizar
                onRowUpdating: function (e) {
                    console.log("Actualizando " + e.newData.DatFecha);

                    var ObjFestivosActualizar = ({


                        DatFecha: e.newData.DatFecha,

                    })


                    SrvFestivos.Editar(e.key, ObjFestivosActualizar).then(function (data) {

                        var FestivosActualizado =

                               {
                                   DatFecha: e.newData.DatFecha,
                               }
                    })
                },

                //Eliminar
                onRowRemoved: function (e) {
                    SrvFestivos.Eliminar(e.data.IdSeguridad).then(function (Data) {
                        AlmacenFestivos.push([{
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
                                ObtenerFestivoEntreFechas(fechainicial, fechafinal);
                            }
                        }
                    })
                },

                columns: [

                    {
                        caption: "Día Festivo",
                        dataField: "DatFecha",
                        format: "yyyy-MM-dd",
                        dataType: "date",
                    }]
            });


        });

    }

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
