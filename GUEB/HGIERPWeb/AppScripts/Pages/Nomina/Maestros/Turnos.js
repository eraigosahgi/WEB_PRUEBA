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
        Turnos_Storage = [];

        SrvTurnos.Obtener().then(function (response) {

            Eliminar = response.Eliminar;
            Agregar = response.Ingresar;
            Editar = response.Editar
            AlmacenTurnos = new DevExpress.data.ArrayStore({
                key: "IntIdTurno",
                data: response.Datos
            });

            //Cargar Grid gridTurnos
            $("#gridTurnos").dxDataGrid({
                dataSource: {
                    store: AlmacenTurnos,
                    reshapeOnPush: true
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
                    width: "auto",
                    cellTemplate: function (container, options) {

                        //Agregar = options.data.Ingresar;

                        Editar = (Editar == true || Editar == "visibility") ? "visibility" : "hidden";
                        Eliminar = (Eliminar == true || Eliminar == "visibility") ? "visibility" : "hidden";

                        $("<div>")
                            .append(
                                $("<a style='display: inline-block; text-decoration: none;  margin-right:10px; visibility:" + Editar + " '  title='Editar' class='dx-link dx-link-edit dx-icon-edit' ></a>&nbsp;&nbsp; ").dxButton({
                                    elementAttr: { title: "Editar" },
                                    onClick: function () {
                                        TurnosIrAGestion();
                                        $rootScope.editarTurnos(options.data);
                                    }
                                }).removeClass("dx-button dx-button-normal dx-widget")
                        )
                        .append(
                                $("<a style='display: inline-block; text-decoration: none; visibility:" + Eliminar + "' class='dx-link dx-link-delete dx-icon-trash'></a>&nbsp;&nbsp;").dxButton({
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
                    caption: "Codigo",
                    dataType: "int",

                },
                {
                    caption: "Descripción",
                    dataField: "StrDescripcion",
                    dataType: "string",
                    width: "50%",
                },
                //{

                //    caption: "Hora Inicial",
                //    dataField: "IntHoraI",
                //    dataType: "string",


                //}, {

                //    caption: "Hora Final",
                //    dataField: "IntHoraF",
                //    dataType: "string",
                //},
                {

                    caption: "Cantidad Horas",
                    dataField: "IntHorasBase",
                    format: "#,##0.00000",
                    dataType: "decimal"
                }

                ]

            });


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
        Turnos = data;
        $rootScope.cargarTurnos(Turnos);
        $("#gridTurnos").dxDataGrid({
            dataSource: {
                store: AlmacenTurnos,
                reshapeOnPush: true
            }
        });
        $("#gridTurnos").dxDataGrid("instance").refresh();

    }
    //Eliminar Turnos
    $rootScope.EliminarTurno = function (Turnos) {
        SrvTurnos.Eliminar(Turnos).then(function (dato) {
            AlmacenTurnos.push([{
                type: "remove",
                key: Turnos
            }]);

            $("#gridTurnos").dxDataGrid("instance").refresh();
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
        tabIndex: 25301170,
        accessKey: "IntIdTurno",
        onValueChanged: function (data) {
            Datos_Turnos_IntIdTurno = data.value;
        }
		, onFocusOut: function (data) {
		    if (Proceso == "Nuevo") {
		        MaestroExiste(AlmacenTurnos, "IntIdTurno", "StrDescripcion", data.component._changedValue);
		    }
		}
    }).dxValidator({
        validationGroup: ValidarGestionTurnos,
        validationRules: [{
            type: "required",
            message: "Debe indicar el código"
        }, {
            type: "stringLength",
            max: 50,
            min: 1,
            message: "El código no puede ser mayor a 50 digitos"
        }]
    });


    $("#txtTurno_Descripcion").dxTextBox({
        tabIndex: 25301171,
        name: "controlDescripcion",
        onValueChanged: function (data) {
            Datos_Turnos_StrDescripcion = data.value;
        }
    }).dxValidator({
        validationGroup: ValidarGestionTurnos,
        validationRules: [{
            type: "required",
            message: "Debe indicar la descripción"
        }, {
            type: "stringLength",
            max: 50,
            min: 0,
            message: "La descripción no puede ser mayor a 50 caracteres"
        }]
    });


    $("#txtTurno_HoraInicial").dxSelectBox({
        dataSource: new DevExpress.data.ArrayStore({
            key: "ID",
            data: data_Turnos_HoraI
        }),
        displayExpr: "Descripcion",
        valueExpr: "ID",
        tabIndex: 25301172,
        onValueChanged: function (data) {
            if (data.value == false) {
                Datos_Turnos_IntHoraI = "00:00";
            } else {
                Datos_Turnos_IntHoraI = data.value;
            }

        }
    //}).dxValidator({
    //    validationGroup: ValidarGestionTurnos,
    //    validationRules: [{
    //        type: "required",
    //        message: "Debe indicar la hora inicial"
    //    }]
    });


    $("#txtTurno_HoraFinal").dxSelectBox({
        dataSource: new DevExpress.data.ArrayStore({
            data: data_Turnos_HoraF,
            key: "ID"
        }),
        displayExpr: "Descripcion",
        valueExpr: "ID",
        tabIndex: 25301173,
        onValueChanged: function (data) {
            if (data.value == false) {
                Datos_Turnos_IntHoraF = "00:00";
            } else {
                Datos_Turnos_IntHoraF = data.value;
            }
        }
    //})
    //.dxValidator({
    //    validationGroup: ValidarGestionTurnos,
    //    validationRules: [{
    //        type: "required",
    //        message: "Debe indicar la hora final"
    //    }]
    });


    $("#txtTurno_HorasBase").dxNumberBox({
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
        tabIndex: 25301175,
        value: false,
        text: 'Trabaja Festivos',
        onValueChanged: function (data) {
            Datos_Turnos_IntTrabajaFestivos = (data.value) ? 1 : 0;
        }
    });


    $("#txtTurno_CompensaFestivos").dxCheckBox({
        tabIndex: 25301176,
        value: false,
        text: 'Compensa Festivos',
        onValueChanged: function (data) {
            Datos_Turnos_IntCompensaFestivos = (data.value) ? 1 : 0;
        }
    });


    //Botón guardar
    $("#BtnGuardarTurnos").dxButton({
        tabIndex: 25301177,
        icon: 'save',
        text: "Guardar",
        type: "default",
        validationGroup: ValidarGestionTurnos,
        onClick: function (e) {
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

            SrvTurnos.Guardar(ObjTurnos).then(function (data) {


                var nuevoTurno = [
                                {
                                    IntIdTurno: Datos_Turnos_IntIdTurno,
                                    StrDescripcion: Datos_Turnos_StrDescripcion,
                                    IntHoraI: Datos_Turnos_IntHoraI,
                                    IntHoraF: Datos_Turnos_IntHoraF,
                                    IntHorasBase: Datos_Turnos_IntHorasBase,
                                    IntTrabajaFestivos: Datos_Turnos_IntTrabajaFestivos,
                                    IntCompensaFestivos: Datos_Turnos_IntCompensaFestivos,
                                    IdSeguridad: Datos_Turnos_IdSeguridad


                                }];

                CodigoTurnosGlobal = data.Datos.IntIdTurno;
                $rootScope.cargarTurnos(nuevoTurno);
                FocoRegistro(data.Datos.IntIdTurno);
                $("#gridTurnos").dxDataGrid("instance").refresh();
                $("#gridTurnos").dxDataGrid("instance").focus();

                //Cierro la vista modal
                //cerrarModal('modal_Turnos');
                $("#PnlgridTurnos").show();
                $("#PnlGestionTurnos").hide();
                LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctente.', 'btn btn-success', 'Aceptar');
            }, function (response) {
                $('#txtTurno_Id').focus();
            });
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

                var TurnosActualizado =


                                {
                                    IntIdTurno: Datos_Turnos_IntIdTurno,
                                    StrDescripcion: Datos_Turnos_StrDescripcion,
                                    IntHoraI: Datos_Turnos_IntHoraI,
                                    IntHoraF: Datos_Turnos_IntHoraF,
                                    IntHorasBase: Datos_Turnos_IntHorasBase,
                                    IntTrabajaFestivos: Datos_Turnos_IntTrabajaFestivos,
                                    IntCompensaFestivos: Datos_Turnos_IntCompensaFestivos,
                                    IdSeguridad: Datos_Turnos_IdSeguridad

                                }



                //Si solo cbio datos del Turnos, entonces solo hacemos update
                AlmacenTurnos.push([{
                    type: "update",
                    key: data.Datos.IntIdTurno,
                    data: TurnosActualizado
                }]);

                LimpiarTurnos();
                FocoRegistro(data.Datos.IntIdTurno);
                $("#gridTurnos").dxDataGrid("instance").refresh();
                $("#gridTurnos").dxDataGrid("instance").focus();
                //Cierro la vista modal				
                //cerrarModal('modal_Turnos');
                $("#PnlgridTurnos").show();
                $("#PnlGestionTurnos").hide();
                //LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctente.', 'btn btn-success', 'Aceptar');

                LoadSwalConfirm('success', 'Actualizar', 'Registro almacenado correctente. ¿Desea actualizar las horas en los empleados que tengan este turno?', 'btn btn-success', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.Actualizarhorasturno, TurnosActualizado);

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
    $rootScope.editarTurnos = function (data) {
        CodigoTurnosGlobal = data.IntIdTurno;
        $("#txtTurno_Id").dxNumberBox({ value: data.IntIdTurno });
        $("#txtTurno_Descripcion").dxTextBox({ value: data.StrDescripcion });
        $("#txtTurno_HoraInicial").dxSelectBox({ value: data.IntHoraI });
        $("#txtTurno_HoraFinal").dxSelectBox({ value: data.IntHoraF });
        $("#txtTurno_HorasBase").dxNumberBox({ value: data.IntHorasBase });
        $("#txtTurno_TrabajaFestivos").dxCheckBox({ value: data.IntTrabajaFestivos });
        $("#txtTurno_CompensaFestivos").dxCheckBox({ value: data.IntCompensaFestivos });



        Proceso = "Editar";
        //Deshabilitos el control de cógido
        $("#txtTurno_Id").dxNumberBox({ disabled: true });
        setTimeout(function () {
            //Envios el foco a la descripción del registro
            $('input[name="controlDescripcion"]').focus();
        }, 500);
    }



    //Limpia la pantalla para crear nuevo registro
    LimpiarTurnos = function () {
        $("#txtTurno_Id").dxNumberBox({ value: "" });
        $("#txtTurno_Id").dxNumberBox({ disabled: false });
        $("#txtTurno_Descripcion").dxTextBox({ value: "" });
        $("#txtTurno_HoraInicial").dxSelectBox({ value: false });
        $("#txtTurno_HoraFinal").dxSelectBox({ value: false });
        $("#txtTurno_HorasBase").dxNumberBox({ value: "" })
        $("#txtTurno_TrabajaFestivos").dxCheckBox({ value: "" });
        $("#txtTurno_CompensaFestivos").dxCheckBox({ value: "" });

        Proceso = "Nuevo";
        $('.validation-summary-errors').remove();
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
