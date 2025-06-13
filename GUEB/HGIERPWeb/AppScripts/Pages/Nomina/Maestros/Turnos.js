Turnos_Storage = [];
AlmacenTurnos = new DevExpress.data.ArrayStore({
    key: "IntIdTurno",
    data: Turnos_Storage
});

var Datos_Turnos_IntIdTurno = 0,
    Datos_Turnos_StrDescripcion = "",
    Datos_Turnos_IntHoraI = 0,
    Datos_Turnos_IntHoraF = 0,
    Datos_Turnos_IntHorasBase = 0,
    Datos_Turnos_IntTrabajaFestivos = 0,
    Datos_Turnos_IntCompensaFestivos = 0,
    Datos_Turnos_IdSeguridad = "",
    Proceso = "Nuevo";

//Controlador de Consulta de Grid
app.controller('ConsultaTurnosController', function ConsultaTurnosController($scope, $rootScope, $location, SrvTurnos) {

    ObtenerTurnos();

    function ObtenerTurnos() {

        $("#gridTurnos").dxDataGrid({});
        Turnos_Storage = [];
        AlmacenTurnos = new DevExpress.data.ArrayStore({
            key: "IntIdTurno",
            data: Turnos_Storage,
            onPush: function (changes) {
                $("#gridTurnos").dxDataGrid("instance").refresh();
            },
        });
        SrvTurnos.Obtener().then(function (response) {
            $rootScope.consultarTurnos(response);
        });

    }

    function CargarTurnos(data) {
        if (data != "") {
            data.forEach(function (d) {
                Documentos = d;
                AlmacenTurnos.push([{ type: "insert", data: Documentos }]);
            });
        }
    }
    ////**************************************************************************



    $scope.CodigoTurnos;
    //Consultar Turnos
    $rootScope.consultarTurnos = function (data) {
        Eliminar = data.Eliminar;
        Agregar = data.Ingresar;
        Editar = data.Editar
        AlmacenTurnos = new DevExpress.data.ArrayStore({
            key: "IntIdTurno",
            data: data.Datos
        });

        //Cargar Grid gridTurnos
        $("#gridTurnos").dxDataGrid({
            dataSource: {
                store: AlmacenTurnos,
                reshapeOnPush: true,
                pushAggregationTimeout: 100,
            },
            "export": {
                enabled: true,
                fileName: "Turnos",
                id: "BtnExportar",
                allowExportSelectedData: false, texts: { exportAll: "Exportar a Excel" }
            },
            rowAlternationEnabled: true,
            showRowLines: true,
            showColumnLines: true,
            showBorders: true,
            focusedRowEnabled: true,
            keyExpr: "IntIdTurno",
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
                $("#gridTurnos").dxDataGrid({
                    onToolbarPreparing: function (e) {
                        e.toolbarOptions.items.unshift({

                            location: "after",
                            widget: "dxButton",
                            options: {
                                icon: "refresh", elementAttr: { title: "Actualizar" },
                                onClick: function () {
                                    ObtenerTurnos();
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
                                        TurnosIrAGestion();
                                        $rootScope.nuevoTurno();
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
                            ObtenerTurnos();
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
                            TurnosIrAGestion();
                            $rootscope.nuevoTurno();
                        }
                    }
                })
            },
            onFocusedRowChanged: function (e) {
                try {
                    CodigoTurnosGlobal = e.row.key;
                } catch (e) {
                    $("#gridTurnos").dxDataGrid("instance").refresh();
                }
            },
            columns: [
            {
                caption: "Gestión",
                width: 100,
                cellTemplate: function (container, options) {

                    Editar = (Editar == true || Editar == "inline-block") ? "inline-block" : "none";
                    Eliminar = (Eliminar == true || Eliminar == "inline-block") ? "inline-block" : "none";

                    $("<div style='display: flex; justify-content: space-around; flex-wrap: nowrap;'>")
                    .append(
                        $("<a style='scale: 1.2; text-decoration: none; margin-right:10px; display:inline-block' title='Ver' class='dx-link dx-link-edit dx-icon-info dx-ver-gestion'></a>&nbsp;&nbsp; ").dxButton({
                            elementAttr: { title: "Ver" },
                            onClick: function () {
                                TurnosIrAGestion();
                                $rootScope.editarTurnos(options.data, true);

                            }
                        }).removeClass("dx-button dx-button-normal dx-widget")
                    )
                    .append(
                        $("<a style='scale: 1.2; text-decoration: none; margin-right:10px; display:" + Editar + " ' title='Editar' class='dx-link dx-link-edit dx-icon-edit' ></a>&nbsp;&nbsp; ").dxButton({
                            elementAttr: { title: "Editar" },
                            onClick: function () {
                                TurnosIrAGestion();
                                $rootScope.editarTurnos(options.data);
                            }
                        }).removeClass("dx-button dx-button-normal dx-widget")
                    )
                    .append(
                        $("<a style='scale: 1.2; text-decoration: none; display:" + Eliminar + "' class='dx-link dx-link-delete dx-icon-trash dx-eliminar-gestion'></a>&nbsp;&nbsp;").dxButton({
                            elementAttr: { title: "Eliminar" },
                            onClick: function () {
                                LoadSwalConfirm('error', 'Eliminar', '¿Desea eliminar el registro ' + options.data.IntIdTurno + '?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.EliminarTurno, options.data.IntIdTurno);
                            }
                        }).removeClass("dx-button dx-button-normal dx-widget")
                    )
                        .append($(""))
                        .appendTo(container);
                }
            },

            {
                dataField: "IntIdTurno",
                caption: "Código",
                dataType: "int",

            },
            {
                caption: "Descripción",
                dataField: "StrDescripcion",
                dataType: "string",
                width: "50%",
            },
            {

                caption: "Hora Inicial",
                dataField: "IntHoraI",
                dataType: 'datetime',
                format: "hh:mm a",
            },
            {
                caption: "Hora Final",
                dataField: "IntHoraF",
                dataType: 'datetime',
                format: "hh:mm a",
            },
            {
                caption: "Cantidad Horas",
                dataField: "IntHorasBase",
                format: "#,##0.00000",
                dataType: "decimal"
            }

            ]

        });
    }

    //Eliminar Turnos
    $rootScope.EliminarTurno = function (Turnos) {
        SrvTurnos.Eliminar(Turnos).then(function (dato) {
            AlmacenTurnos.push([{
                type: "remove",
                key: Turnos
            }]);
        });
    }

    //Boton actualizar
    $("#BtnGuardarTurnos").dxButton({
        icon: "refresh", elementAttr: { title: "Actualizar" },
        onClick: function (e) {
            ObtenerTurnos();
        }
    });

    //Carga los Datos al array
    $rootScope.cargarTurnos = function (data) {
        if (data != "") {
            data.forEach(function (d) {
                Turnos_Storage = d;
                AlmacenTurnos.push([{ type: "insert", data: Turnos_Storage }]);
            });
        }
    }

});

//Controlador de gestión del Turnos
app.controller('GestionTurnosController', function GestionTurnosController($scope, $rootScope, $location, SrvTurnos) {

    var ValidarGestionTurnos = "ValidarGestionTurnos";
    $("#summary_Turnos").dxValidationSummary(
	{
	    validationGroup: ValidarGestionTurnos
	});


    $("#txtTurno_Id").dxNumberBox({
        label: "Código",
        tabIndex: 25301170,
        accessKey: "IntIdTurno",
        min: 0,
        onValueChanged: function (data) {
            Datos_Turnos_IntIdTurno = data.value;

            $("#txtTurno_Id").dxNumberBox({}).dxValidator({
                validationGroup: ValidarGestionTurnos,
                validationRules: [
                {
                    type: 'required',
                    message: 'Código requerido.'
                }, {
                    type: 'stringLength',
                    max: 3,
                    min: 1,
                    message: "Código no puede ser mayor a 3 caracteres."
                }, {
                    type: "pattern",
                    pattern: "^[a-zA-Z0-9]+$",
                    message: "Código no permite caracteres especiales."
                }]
            });
        }
    }).dxValidator({
        validationGroup: ValidarGestionTurnos,
        validationRules: [
        {
            type: 'required',
            message: 'Código requerido.'
        }, {
            type: 'stringLength',
            max: 3,
            min: 1,
            message: "Código no puede ser mayor a 3 caracteres."
        }, {
            type: "pattern",
            pattern: "^[a-zA-Z0-9]+$",
            message: "Código no permite caracteres especiales."
        }]
    });


    $("#txtTurno_Descripcion").dxTextBox({
        label: "Descripción",
        tabIndex: 25301171,
        name: "controlDescripcion",
        onValueChanged: function (data) {
            Datos_Turnos_StrDescripcion = data.value;

            $("#txtTurno_Descripcion").dxTextBox({}).dxValidator({
                validationGroup: ValidarGestionTurnos,
                validationRules: [
                {
                    type: 'required',
                    message: 'Descripción requerida.'
                }, {
                    type: 'stringLength',
                    max: 50,
                    min: 1,
                    message: 'Descripción no puede ser mayor a 50 caracteres.'
                }]
            });
        }
    }).dxValidator({
        validationGroup: ValidarGestionTurnos,
        validationRules: [
        {
            type: 'required',
            message: 'Descripción requerida.'
        }, {
            type: 'stringLength',
            max: 50,
            min: 1,
            message: 'Descripción no puede ser mayor a 50 caracteres.'
        }]
    });

    CargarListaLookup("", "txtTurno_HoraInicial", "", "ID", "Descripcion", 25301172);
    $("#txtTurno_HoraInicial").dxLookup({
        label: "Hora Inicial",
        dataSource: new DevExpress.data.ArrayStore({
            key: "ID",
            data: data_Turnos_HoraI
        }),
        displayExpr: "Descripcion",
        valueExpr: "ID",
        tabIndex: 25301172,
        onValueChanged: function (data) {
            Datos_Turnos_IntHoraI = data.value;
        },
        itemTemplate: function (datos) {
            try {
                return datos["ID"];
            } catch (e) { }
        },
    }).dxValidator({
        validationGroup: ValidarGestionTurnos,
        validationRules: [{
            type: "required",
            message: "Hora Inicial requerida."
        }]
    });


    CargarListaLookup("", "txtTurno_HoraFinal", "", "ID", "Descripcion", 25301173);
    $("#txtTurno_HoraFinal").dxLookup({
        label: "Hora Final",
        dataSource: new DevExpress.data.ArrayStore({
            data: data_Turnos_HoraF,
            key: "ID"
        }),
        displayExpr: "Descripcion",
        valueExpr: "ID",
        tabIndex: 25301173,
        onValueChanged: function (data) {
            Datos_Turnos_IntHoraF = data.value;
        },
        itemTemplate: function (datos) {
            try {
                return datos["ID"];
            } catch (e) { }
        },
    })
    .dxValidator({
        validationGroup: ValidarGestionTurnos,
        validationRules: [{
            type: "required",
            message: "Hora Final requerida."
        }]
    });


    $("#txtTurno_HorasBase").dxNumberBox({
        label: "Horas Base",
        tabIndex: 25301174,
        format: {
            type: "fixedPoint",
            precision: 5
        },
        onValueChanged: function (data) {
            Datos_Turnos_IntHorasBase = data.value;
        }
        //}).dxValidator({
        //    validationGroup: ValidarGestionTurnos,
        //    validationRules: [{
        //        type: "required",
        //        message: "Debe indicar la hora base"
        //    }]
    });


    $("#txtTurno_TrabajaFestivos").dxCheckBox({
        tabIndex: -1,
        value: false,
        text: 'Trabaja Festivos',
        onValueChanged: function (data) {
            Datos_Turnos_IntTrabajaFestivos = (data.value) ? 1 : 0;
        }
    });


    $("#txtTurno_CompensaFestivos").dxCheckBox({
        tabIndex: -1,
        value: false,
        text: 'Compensa Festivos',
        onValueChanged: function (data) {
            Datos_Turnos_IntCompensaFestivos = (data.value) ? 1 : 0;
        }
    });

    //Botón guardar
    $("#BtnGuardarTurnos").dxButton({
        tabIndex: 25301175,
        icon: 'save',
        text: "Guardar",
        type: "default",
        validationGroup: ValidarGestionTurnos,
        onClick: function (e) {

            $("#txtTurno_Id").dxNumberBox({}).dxValidator({
                validationGroup: ValidarGestionTurnos,
                validationRules: [
                {
                    type: 'required',
                    message: 'Código requerido.'
                }, {
                    type: 'stringLength',
                    max: 3,
                    min: 1,
                    message: "Código no puede ser mayor a 3 caracteres."
                }, {
                    type: "pattern",
                    pattern: "^[a-zA-Z0-9]+$",
                    message: "Código no permite caracteres especiales."
                }]
            });


            $("#txtTurno_Descripcion").dxTextBox({}).dxValidator({
                validationGroup: ValidarGestionTurnos,
                validationRules: [
                {
                    type: 'required',
                    message: 'Descripción requerida.'
                }, {
                    type: 'stringLength',
                    max: 50,
                    min: 1,
                    message: 'Descripción no puede ser mayor a 50 caracteres.'
                }]
            });


            $("#txtTurno_HoraInicial").dxLookup({}).dxValidator({
                validationGroup: ValidarGestionTurnos,
                validationRules: [{
                    type: "required",
                    message: "Hora Inicial requerida."
                }]
            });


            $("#txtTurno_HoraFinal").dxLookup({}).dxValidator({
                validationGroup: ValidarGestionTurnos,
                validationRules: [{
                    type: "required",
                    message: "Hora Final requerida."
                }]
            });


            var result = e.validationGroup.validate();
            if (result.isValid) {
                GuardarTurnos();
            }
        }
    });

    $("#BtnCancelarTurnos").dxButton({
        icon: "close",
        text: "Cerrar",
        type: "normal",
        onClick: function (e) {
            $("#PnlgridTurnos").show();
            $("#PnlGestionTurnos").hide();
        }
    });


    //Guardar Turnos
    function GuardarTurnos() {
        //Nuevo
        if (Proceso == "Nuevo") {
            var ObjTurnos = ({
                IntIdTurno: Datos_Turnos_IntIdTurno,
                StrDescripcion: Datos_Turnos_StrDescripcion,
                IntHoraI: Datos_Turnos_IntHoraI,
                IntHoraF: Datos_Turnos_IntHoraF,
                IntHorasBase: Datos_Turnos_IntHorasBase,
                IntTrabajaFestivos: Datos_Turnos_IntTrabajaFestivos,
                IntCompensaFestivos: Datos_Turnos_IntCompensaFestivos,
                IdSeguridad: Datos_Turnos_IdSeguridad
            });

            var existe_turno = MaestroExiste(AlmacenTurnos, "IntIdTurno", "StrDescripcion", Datos_Turnos_IntIdTurno);

            if (!existe_turno) {
                SrvTurnos.Guardar(ObjTurnos).then(function (data) {

                    var nuevoTurno = [{
                        IntIdTurno: data.Datos.IntIdTurno,
                        StrDescripcion: data.Datos.StrDescripcion,
                        IntHoraI: data.Datos.IntHoraI,
                        IntHoraF: data.Datos.IntHoraF,
                        IntHorasBase: data.Datos.IntHorasBase,
                        IntTrabajaFestivos: data.Datos.IntTrabajaFestivos,
                        IntCompensaFestivos: data.Datos.IntCompensaFestivos,
                        IdSeguridad: data.Datos.IdSeguridad
                    }];

                    CodigoTurnosGlobal = data.Datos.IntIdTurno;
                    $rootScope.cargarTurnos(nuevoTurno);
                    FocoRegistro(data.Datos.IntIdTurno);
                    TurnosIrAConsulta();
                    DevExpress.ui.notify("Registro almacenado con éxito", 'success', 3000);
                }, function (response) {
                    $('#txtTurno_Id').focus();
                });
            }
        }
        //Editar
        if (Proceso == "Editar") {

            var ObjTurnos = ({
                IntIdTurno: Datos_Turnos_IntIdTurno,
                StrDescripcion: Datos_Turnos_StrDescripcion,
                IntHoraI: Datos_Turnos_IntHoraI,
                IntHoraF: Datos_Turnos_IntHoraF,
                IntHorasBase: Datos_Turnos_IntHorasBase,
                IntTrabajaFestivos: Datos_Turnos_IntTrabajaFestivos,
                IntCompensaFestivos: Datos_Turnos_IntCompensaFestivos,
                IdSeguridad: Datos_Turnos_IdSeguridad
            });

            SrvTurnos.Editar(ObjTurnos, CodigoTurnosGlobal).then(function (data) {

                var TurnosActualizado = {
                    IntIdTurno: data.Datos.IntIdTurno,
                    StrDescripcion: data.Datos.StrDescripcion,
                    IntHoraI: data.Datos.IntHoraI,
                    IntHoraF: data.Datos.IntHoraF,
                    IntHorasBase: data.Datos.IntHorasBase,
                    IntTrabajaFestivos: data.Datos.IntTrabajaFestivos,
                    IntCompensaFestivos: data.Datos.IntCompensaFestivos,
                    IdSeguridad: data.Datos.IdSeguridad
                }

                //Si solo cbio datos del Turnos, entonces solo hacemos update
                AlmacenTurnos.push([{
                    type: "update",
                    key: data.Datos.IntIdTurno,
                    data: TurnosActualizado
                }]);

                CodigoTurnosGlobal = data.Datos.IntIdTurno;
                LimpiarTurnos();
                FocoRegistro(data.Datos.IntIdTurno);

                LoadSwalConfirm('success', 'Actualizar', 'Registro almacenado correctente. ¿Desea actualizar las horas en los empleados que tengan este turno?', 'btn btn-success', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.Actualizarhorasturno, TurnosActualizado);

                TurnosIrAConsulta();

            }, function (response) {
                $('#txtTurno_Id').focus();
            });
        }
    }


    $rootScope.Actualizarhorasturno = function (turno) {
        SrvTurnos.ActualizarHorasEmpleados(turno).then(function (data) {
            LoadSwalBasic('success', 'Notificación', data, 'btn btn-success', 'Aceptar');
        });
    }


    function FocoRegistro(registro) {
        setTimeout(function () {
            $("#gridTurnos").dxDataGrid({ focusedRowKey: registro });
        }, 500);
    }

    //Nuevo
    $rootScope.nuevoTurno = function () {
        LimpiarTurnos();
        Proceso = "Nuevo";
        $('input[accesskey="IntIdTurno"]').attr('id', 'txtTurno_Idfoco');
        setTimeout(function () {
            $('#txtTurno_Idfoco').focus();
        }, 500);
    }

    //Editar
    $rootScope.editarTurnos = function (data, solo_ver) {

        //Se agrega este proceso para validar si el usuario le dio ver o editar
        if (solo_ver == undefined) {
            solo_ver = false;
        }

        CodigoTurnosGlobal = data.IntIdTurno;
        $("#txtTurno_Id").dxNumberBox({ value: data.IntIdTurno, disabled: solo_ver });
        $("#txtTurno_Descripcion").dxTextBox({ value: data.StrDescripcion, disabled: solo_ver });
        $("#txtTurno_HoraInicial").dxLookup({ value: data.IntHoraI, disabled: solo_ver });
        $("#txtTurno_HoraFinal").dxLookup({ value: data.IntHoraF, disabled: solo_ver });
        $("#txtTurno_HorasBase").dxNumberBox({ value: data.IntHorasBase, disabled: solo_ver });
        $("#txtTurno_TrabajaFestivos").dxCheckBox({ value: data.IntTrabajaFestivos, disabled: solo_ver });
        $("#txtTurno_CompensaFestivos").dxCheckBox({ value: data.IntCompensaFestivos, disabled: solo_ver });

        Proceso = "Editar";
        //Deshabilitos el control de cógido
        $("#txtTurno_Id").dxNumberBox({ disabled: true });
        setTimeout(function () {
            //Envios el foco a la descripción del registro
            $('input[name="controlDescripcion"]').focus();
        }, 500);

        $("#BtnGuardarTurnos").dxButton({
            visible: !solo_ver//Se agrega este proceso para validar si el usuario le dio ver o editar
        });
    }



    //Limpia la pantalla para crear nuevo registro
    LimpiarTurnos = function () {
        $("#txtTurno_Id").dxNumberBox({ value: "", disabled: false }).dxValidator({ validationRules: [] });
        $("#txtTurno_Descripcion").dxTextBox({ value: "", disabled: false }).dxValidator({ validationRules: [] });
        $("#txtTurno_HoraInicial").dxLookup({ value: null, disabled: false }).dxValidator({ validationRules: [] });
        $("#txtTurno_HoraFinal").dxLookup({ value: null, disabled: false }).dxValidator({ validationRules: [] });
        $("#txtTurno_HorasBase").dxNumberBox({ value: null, disabled: false });
        $("#txtTurno_TrabajaFestivos").dxCheckBox({ value: "", disabled: false });
        $("#txtTurno_CompensaFestivos").dxCheckBox({ value: "", disabled: false });

        Proceso = "Nuevo";
        $('.validation-summary-errors').remove();

        $("#BtnGuardarTurnos").dxButton({
            visible: true//Se agrega este proceso para validar si el usuario le dio ver o editar
        });
    }

    document.addEventListener('keyup', function (evt) {
        //Validos tecla F2 para actualizar
        if (evt.key == 'F2' && Editar == "visibility") {
            //Validos si la clave primaria del maestro esta llena
            if (CodigoTurnosGlobal != undefined && CodigoTurnosGlobal != "") {
                AlmacenTurnos.byKey(CodigoTurnosGlobal)
                    .done(function (data) {
                        //abrirModal('modal_Turnos');
                        $("#PnlgridTurnos").hide();
                        $("#PnlGestionTurnos").show();
                        $rootScope.editarTurnos(data);
                    })
                    .fail(function (error) {
                        console.log(error);
                    });
            }
        }
    });

});


var data_Turnos_HoraI = [
    { ID: "00:00", Descripcion: "00:00" },
    { ID: "00:30", Descripcion: "00:30" },
    { ID: "01:00", Descripcion: "01:00" },
    { ID: "01:30", Descripcion: "01:30" },
    { ID: "02:00", Descripcion: "02:00" },
    { ID: "02:30", Descripcion: "02:30" },
    { ID: "03:00", Descripcion: "03:00" },
    { ID: "03:30", Descripcion: "03:30" },
    { ID: "04:00", Descripcion: "04:00" },
    { ID: "04:30", Descripcion: "04:30" },
    { ID: "05:00", Descripcion: "05:00" },
    { ID: "05:30", Descripcion: "05:30" },
    { ID: "06:00", Descripcion: "06:00" },
    { ID: "06:30", Descripcion: "06:30" },
    { ID: "07:00", Descripcion: "07:00" },
    { ID: "07:30", Descripcion: "07:30" },
    { ID: "08:00", Descripcion: "08:00" },
    { ID: "08:30", Descripcion: "08:30" },
    { ID: "09:00", Descripcion: "09:00" },
    { ID: "09:30", Descripcion: "09:30" },
    { ID: "10:00", Descripcion: "10:00" },
    { ID: "10:30", Descripcion: "10:30" },
    { ID: "11:00", Descripcion: "11:00" },
    { ID: "11:30", Descripcion: "11:30" },
    { ID: "12:00", Descripcion: "12:00" },
    { ID: "12:30", Descripcion: "12:30" },
    { ID: "13:00", Descripcion: "13:00" },
    { ID: "13:30", Descripcion: "13:30" },
    { ID: "14:00", Descripcion: "14:00" },
    { ID: "14:30", Descripcion: "14:30" },
    { ID: "15:00", Descripcion: "15:00" },
    { ID: "15:30", Descripcion: "15:30" },
    { ID: "16:00", Descripcion: "16:00" },
    { ID: "16:30", Descripcion: "16:30" },
    { ID: "17:00", Descripcion: "17:00" },
    { ID: "17:30", Descripcion: "17:30" },
    { ID: "18:00", Descripcion: "18:00" },
    { ID: "18:30", Descripcion: "18:30" },
    { ID: "19:00", Descripcion: "19:00" },
    { ID: "19:30", Descripcion: "19:30" },
    { ID: "20:00", Descripcion: "20:00" },
    { ID: "20:30", Descripcion: "20:30" },
    { ID: "21:00", Descripcion: "21:00" },
    { ID: "21:30", Descripcion: "21:30" },
    { ID: "22:00", Descripcion: "22:00" },
    { ID: "22:30", Descripcion: "22:30" },
    { ID: "23:00", Descripcion: "23:00" },
    { ID: "23:30", Descripcion: "23:30" }

];

var data_Turnos_HoraF = [
    { ID: "00:00", Descripcion: "00:00" },
    { ID: "00:30", Descripcion: "00:30" },
    { ID: "01:00", Descripcion: "01:00" },
    { ID: "01:30", Descripcion: "01:30" },
    { ID: "02:00", Descripcion: "02:00" },
    { ID: "02:30", Descripcion: "02:30" },
    { ID: "03:00", Descripcion: "03:00" },
    { ID: "03:30", Descripcion: "03:30" },
    { ID: "04:00", Descripcion: "04:00" },
    { ID: "04:30", Descripcion: "04:30" },
    { ID: "05:00", Descripcion: "05:00" },
    { ID: "05:30", Descripcion: "05:30" },
    { ID: "06:00", Descripcion: "06:00" },
    { ID: "06:30", Descripcion: "06:30" },
    { ID: "07:00", Descripcion: "07:00" },
    { ID: "07:30", Descripcion: "07:30" },
    { ID: "08:00", Descripcion: "08:00" },
    { ID: "08:30", Descripcion: "08:30" },
    { ID: "09:00", Descripcion: "09:00" },
    { ID: "09:30", Descripcion: "09:30" },
    { ID: "10:00", Descripcion: "10:00" },
    { ID: "10:30", Descripcion: "10:30" },
    { ID: "11:00", Descripcion: "11:00" },
    { ID: "11:30", Descripcion: "11:30" },
    { ID: "12:00", Descripcion: "12:00" },
    { ID: "12:30", Descripcion: "12:30" },
    { ID: "13:00", Descripcion: "13:00" },
    { ID: "13:30", Descripcion: "13:30" },
    { ID: "14:00", Descripcion: "14:00" },
    { ID: "14:30", Descripcion: "14:30" },
    { ID: "15:00", Descripcion: "15:00" },
    { ID: "15:30", Descripcion: "15:30" },
    { ID: "16:00", Descripcion: "16:00" },
    { ID: "16:30", Descripcion: "16:30" },
    { ID: "17:00", Descripcion: "17:00" },
    { ID: "17:30", Descripcion: "17:30" },
    { ID: "18:00", Descripcion: "18:00" },
    { ID: "18:30", Descripcion: "18:30" },
    { ID: "19:00", Descripcion: "19:00" },
    { ID: "19:30", Descripcion: "19:30" },
    { ID: "20:00", Descripcion: "20:00" },
    { ID: "20:30", Descripcion: "20:30" },
    { ID: "21:00", Descripcion: "21:00" },
    { ID: "21:30", Descripcion: "21:30" },
    { ID: "22:00", Descripcion: "22:00" },
    { ID: "22:30", Descripcion: "22:30" },
    { ID: "23:00", Descripcion: "23:00" },
    { ID: "23:30", Descripcion: "23:30" }
];


//Gestionar consulta y edición
function TurnosIrAConsulta() {
    $("#PnlgridTurnos").show();
    $("#PnlGestionTurnos").hide();
}

function TurnosIrAGestion() {
    $("#PnlgridTurnos").hide();
    $("#PnlGestionTurnos").show();
}
