
//DevExpress.localization.locale(navigator.language);

var Citas = [];
var AgregarCitas = false;
var EditarCitas = false;
var EliminarCitas = false;
var CodigoCitasGlobal;
var codpermiso_Citas = "2710213";

app.controller('ConsultaCitasController', function ConsultaCitasController($scope, $rootScope, $location, SrvCitas, SrvUsuarios, SrvAgendaEstados, SrvVinculados) {

    DevExpress.config({
        editorStylingMode: 'outlined',
    });

    var Valores_Defecto = JSON.parse(sessionStorage.getItem("Valores_Defecto"));
    const usuario_actual = JSON.parse(sessionStorage.getItem("DatosUsuario"));

    if (Valores_Defecto.StrCrmParametro3 != "" && Valores_Defecto.StrCrmParametro3 != null) {
        $('#label_tooltip_param3crm').text(Valores_Defecto.StrCrmParametro3 + ":")
    } else {
        $('#label_tooltip_param3crm').text("Parámetro 3:")
    }

    var ValidarCitasNew = "ValidarCitasNew";

    $("#Validar_Citas_New").dxValidationSummary(
	{
	    validationGroup: ValidarCitasNew
	});


    //Variables Filtro
    var Datos_Citas_Areas,
        Datos_Citas_Agrupar = 2;

    //Variables New Form
    var Datos_Citas_TerceroNew,
    Datos_Citas_DependenciaNew = "0",
    Datos_Citas_OportunidadNew = "0",
    Datos_Citas_ActividadNew = "0",
    Datos_Citas_Parametro3CrmNew = "0",
    Datos_Citas_FechaINew,
    Datos_Citas_FechaFNew,
    Datos_Citas_ClasificarNew = 0,
    Datos_Citas_EstadoNew = 0,
    Datos_Citas_RecursoNew,
    Datos_Citas_AllDayNew = false,
    Datos_Citas_RecordarNew = false,
    Datos_Citas_HoraINew,
    Datos_Citas_HoraFNew,
    Datos_Citas_ObservacionesNew = "";

    //Variables Actualizar Form
    var Datos_Citas_TerceroAct,
    Datos_Citas_DependenciaAct,
    Datos_Citas_OportunidadAct,
    Datos_Citas_ActividadAct,
    Datos_Citas_Parametro3CrmAct,
    Datos_Citas_FechaIAct,
    Datos_Citas_FechaFAct,
    Datos_Citas_ClasificarAct,
    Datos_Citas_EstadoAct,
    Datos_Citas_RecursoAct,
    Datos_Citas_AllDayAct,
    Datos_Citas_RecordarAct,
    Datos_Citas_HoraIAct,
    Datos_Citas_HoraFAct,
    Datos_Citas_ObservacionesAct;

    var cancela_form = false;
    var usuarios_citas;
    var data_estados;
    var usuarios_area;
    var data_area;

    var control_cambios = [];

    LimpiarAgenda();

    var new_month = new Date().getMonth() +1,
        new_year = new Date().getFullYear(),
        prev_mes = new Date().getMonth() +1,
        prev_año = new Date().getFullYear();

    function LimpiarAgenda() {
        $('#AgendaCitas').dxScheduler({
            views: ['day', 'week', 'workWeek', 'month', { type: 'timelineWeek', name: 'Linea de Tiempo' }, 'agenda'],
            dataSource: [],
            currentDate: new Date(),
            currentView: 'day',
            //height: "480px",
            timeZone: 'America/Bogota',
            adaptivityEnabled: false,
            showAllDayPanel: false,
            startDayHour: 8,
            endDayHour: 18,
            onAppointmentFormOpening: function (e) {
                e.cancel = true;
            },
            onAppointmentTooltipShowing: function (e) {
                e.cancel = true;
            },
        });
    }

    $('#txt_miagenda_citas').hide();
    $('#listaUsuariosCitas').hide();
    $("#BtnGuardarCitas").hide();

    $scope.CodigoCitas;
    //Consultar Citas
    $rootScope.consultarCitas = function (data, agrupacion) {

        const holidays = data.Festivos;
        let diasSeleccionados = getSelectedDays(data.Datos_Area.IntDiasLaborales);

        function isHoliday(date) {
            date = new Date(date).toLocaleDateString();
            const isHoliday = holidays.some(holiday => new Date(holiday.DatFecha).toLocaleDateString() == date);
            return isHoliday;
        }

        function getSelectedDays(IntDiasLaborales) {
            const days = [1, 2, 3, 4, 5, 6, 0];
            let selectedDays = [];

            for (let i = 0; i < days.length; i++) {
                if (IntDiasLaborales & (1 << (i + 1))) {
                    selectedDays.push(days[i]);
                }
            }

            return selectedDays;
        }


        function isWorkday(day) {
            const isWorkday = diasSeleccionados.some(x => x == day);
            return !isWorkday;
        }

        var view = $('#AgendaCitas').dxScheduler('instance').option().currentView;
        var date = $('#AgendaCitas').dxScheduler('instance').option().currentDate;

        $("#txt_listausuarios_citas").dxDropDownBox("instance").option("value", []);

        if ((data.Datos_Usuarios.length == 1) && (data.Datos_Usuarios[0].Codigo == usuario_actual[0].StrIdUsuario)) {

            $("#txt_miagenda_citas").dxCheckBox({
                value: true,
                text: 'Solo mi agenda',
                disabled: true
            });

            $('#txt_miagenda_citas').show();
            $('#listaUsuariosCitas').hide();

        } else {
            if ((data.Datos_Usuarios.length == 0)) {
                $('#txt_miagenda_citas').hide();
                $('#listaUsuariosCitas').hide();
            } else {
                $("#txt_miagenda_citas").dxCheckBox("instance").option("value", false);
                $('#txt_miagenda_citas').show();
                $('#listaUsuariosCitas').show();
            }

        }

        AgregarCitas = data.Ingresar;
        EditarCitas = data.Editar;
        EliminarCitas = data.Eliminar;

        if (EditarCitas) {
            $("#BtnGuardarCitas").show();
        }

        Citas = data.Datos;
        usuarios_area = data.Datos_Usuarios;
        data_usuarios = data.Datos_Usuarios;
        data_area = data.Datos_Area;
        data_estados = data.Datos_Estados;

        hora_inicio = obtenerHora(data_area.DatHoraInicio, true);
        hora_fin = obtenerHora(data_area.DatHoraFinal, true);

        // Crear una lista dinámica de usuarios a partir de las citas
        usuarios_citas = Array.from(data_usuarios).map(usuario => ({
            id: usuario.Codigo,
            text: usuario.Descripcion,
            color: (usuario.Color != "rgba(0, 0, 0, 0)") ? usuario.Color : (generarColorClaro()),
        }));

        $('#AgendaCitas').dxScheduler({
            timeZone: 'America/Bogota',
            dataSource: {
                store: Citas,
                reshapeOnPush: true,
                pushAggregationTimeout: 100,
            },
            //onContentReady: function (e) {
            //    if (e.component.option("currentView") === "day") {
            //        $(".dx-scheduler-cell-sizes-horizontal").css({ width: 300 })
            //        $(".dx-scheduler-group-header").css({ width: 300 });
            //    }
            //},
            showAllDayPanel: true,
            adaptivityEnabled: false,
            allDayPanelMode: 'allDay',
            views: [
                {
                    type: 'day',
                    startDayHour: hora_inicio,
                    endDayHour: hora_fin,
                    groups: (agrupacion == 0) ? [] : ['StrUsuario'],
                    groupByDate: (agrupacion == 1) ? true : false,
                    appointmentTemplate: function (itemData, index, container) {

                        var $container = $(container);
                        var data = itemData.appointmentData;

                        var fecha_inicial = obtenerHora(data.DatInicio, false);
                        var fecha_final = obtenerHora(data.DatFinal, false);

                        var color_c = data_estados.find(color => color.Tipo == 1 && color.Codigo == data.IntClasificacion);
                        var color_categoria = (color_c == undefined) ? ("gray") : (color_c.Color);
                        var color_e = data_estados.find(color => color.Tipo == 2 && color.Codigo == data.IntEstado);
                        var color_estado = (color_e == undefined) ? ("gray") : (color_e.Color);

                        $container.css('background-color', color_categoria);

                        if (fecha_inicial == "00:00" && fecha_final == "00:00") {
                            var html = "<div class='custom-appointment' style='font-size: medium; color: black; font-weight: bold; background-color:" + color_categoria + "'>" +
                                                "<div class='appointment-time' style='display: flex; flex-wrap: wrap'>" +
                                                    "<div style='width: 10px; background-color: " + color_estado + "; margin-right: 5px; height: 2000px; min-width: 5px;'></div>" +
                                                    "<div class='appointment-time mr-1'>Todo el día</div>" +
                                                "</div>" +

                                        "</div>";
                        } else {
                            var html = "<div class='custom-appointment' style='font-size: medium; color: black; font-weight: bold; background-color:" + color_categoria + "'>" +
                                                "<div class='appointment-time' style='display: flex; flex-wrap: wrap'>" +
                                                    "<div style='width: 10px; background-color: " + color_estado + "; margin-right: 5px; height: 2000px; min-width: 5px;'></div>" +
                                                    "<div class='appointment-time mr-1'>" + fecha_inicial + "</div>" +
                                                    "<div class='appointment-time'> - " + fecha_final + "</div>" +
                                                "</div>" +

                                        "</div>";
                        }
                        $container.html(html);
                    },
                },
                {
                    type: 'week',
                    startDayHour: hora_inicio,
                    endDayHour: hora_fin,
                    groups: (agrupacion == 0) ? [] : ['StrUsuario'],
                    groupByDate: (agrupacion == 1) ? true : false,
                    groupOrientation: (agrupacion == 1) ? 'vertical' : 'horizontal',
                    appointmentTemplate: function (itemData, index, container) {
                        if (agrupacion != 2) {
                            var $container = $(container);
                            var data = itemData.appointmentData;

                            var fecha_inicial = obtenerHora(data.DatInicio, false);
                            var fecha_final = obtenerHora(data.DatFinal, false);

                            var color_c = data_estados.find(color => color.Tipo == 1 && color.Codigo == data.IntClasificacion);
                            var color_categoria = (color_c == undefined) ? ("gray") : (color_c.Color);
                            var color_e = data_estados.find(color => color.Tipo == 2 && color.Codigo == data.IntEstado);
                            var color_estado = (color_e == undefined) ? ("gray") : (color_e.Color);

                            $container.css('background-color', color_categoria);

                            if (fecha_inicial == "00:00" && fecha_final == "00:00") {
                                var html = "<div class='custom-appointment' style='font-size: medium; color: black; font-weight: bold; background-color:" + color_categoria + "'>" +
                                                    "<div class='appointment-time' style='display: flex; flex-wrap: wrap'>" +
                                                        "<div style='width: 10px; background-color: " + color_estado + "; margin-right: 5px; height: 2000px; min-width: 5px;'></div>" +
                                                        "<div class='appointment-time mr-1'>Todo el día</div>" +
                                                    "</div>" +

                                            "</div>";
                            } else {
                                var html = "<div class='custom-appointment' style='font-size: medium; color: black; font-weight: bold; background-color:" + color_categoria + "'>" +
                                                    "<div class='appointment-time' style='display: flex; flex-wrap: wrap'>" +
                                                        "<div style='width: 10px; background-color: " + color_estado + "; margin-right: 5px; height: 2000px; min-width: 5px;'></div>" +
                                                        "<div class='appointment-time mr-1'>" + fecha_inicial + "</div>" +
                                                        "<div class='appointment-time'> - " + fecha_final + "</div>" +
                                                    "</div>" +

                                            "</div>";
                            }
                            $container.html(html);
                        } else {
                            var $container = $(container);
                            var data = itemData.appointmentData;

                            var fecha_inicial = obtenerHora(data.DatInicio, false);
                            var fecha_final = obtenerHora(data.DatFinal, false);

                            var color_c = data_estados.find(color => color.Tipo == 1 && color.Codigo == data.IntClasificacion);
                            var color_categoria = (color_c == undefined) ? ("gray") : (color_c.Color);
                            var color_e = data_estados.find(color => color.Tipo == 2 && color.Codigo == data.IntEstado);
                            var color_estado = (color_e == undefined) ? ("gray") : (color_e.Color);

                            $container.css('background-color', color_categoria);

                            var html = "<div class='custom-appointment' style='font-size: medium; color: black; font-weight: bold; background-color:" + color_categoria + "'>" +
                                                "<div class='appointment-time' style='display: flex; flex-wrap: wrap'>" +
                                                    "<div style='width: 10px; background-color: " + color_estado + "; margin-right: 5px; height: 2000px; min-width: 5px;'></div>" +
                                                "</div>" +

                                        "</div>";

                            $container.html(html);
                        }
                    },
                },
                {
                    type: 'week',
                    name: 'Semana Laboral',
                    startDayHour: hora_inicio,
                    endDayHour: hora_fin,
                    groups: (agrupacion == 0) ? [] : ['StrUsuario'],
                    groupByDate: (agrupacion == 1) ? true : false,
                    groupOrientation: (agrupacion == 1) ? 'vertical' : 'horizontal',
                    dataCellTemplate(itemData, itemIndex, itemElement) {

                        const date = itemData.startDate;
                        const element = $('<div />');
                        const day = date.getDay();

                        if (isHoliday(date) && data_area.BitCargarFestivos) {
                            element.addClass('disable-date');
                        } else {
                            if (isWorkday(day)) {
                                element.addClass('disable-date-work');
                            }
                        }

                        return itemElement.append(element);
                    },
                    appointmentTemplate: function (itemData, index, container) {
                        if (agrupacion != 2) {
                            var $container = $(container);
                            var data = itemData.appointmentData;

                            var fecha_inicial = obtenerHora(data.DatInicio, false);
                            var fecha_final = obtenerHora(data.DatFinal, false);

                            var color_c = data_estados.find(color => color.Tipo == 1 && color.Codigo == data.IntClasificacion);
                            var color_categoria = (color_c == undefined) ? ("gray") : (color_c.Color);
                            var color_e = data_estados.find(color => color.Tipo == 2 && color.Codigo == data.IntEstado);
                            var color_estado = (color_e == undefined) ? ("gray") : (color_e.Color);

                            $container.css('background-color', color_categoria);

                            if (fecha_inicial == "00:00" && fecha_final == "00:00") {
                                var html = "<div class='custom-appointment' style='font-size: medium; color: black; font-weight: bold; background-color:" + color_categoria + "'>" +
                                                    "<div class='appointment-time' style='display: flex; flex-wrap: wrap'>" +
                                                        "<div style='width: 10px; background-color: " + color_estado + "; margin-right: 5px; height: 2000px; min-width: 5px;'></div>" +
                                                        "<div class='appointment-time mr-1'>Todo el día</div>" +
                                                    "</div>" +

                                            "</div>";
                            } else {
                                var html = "<div class='custom-appointment' style='font-size: medium; color: black; font-weight: bold; background-color:" + color_categoria + "'>" +
                                                    "<div class='appointment-time' style='display: flex; flex-wrap: wrap'>" +
                                                        "<div style='width: 10px; background-color: " + color_estado + "; margin-right: 5px; height: 2000px; min-width: 5px;'></div>" +
                                                        "<div class='appointment-time mr-1'>" + fecha_inicial + "</div>" +
                                                        "<div class='appointment-time'> - " + fecha_final + "</div>" +
                                                    "</div>" +

                                            "</div>";
                            }


                            $container.html(html);
                        } else {
                            var $container = $(container);
                            var data = itemData.appointmentData;

                            var fecha_inicial = obtenerHora(data.DatInicio, false);
                            var fecha_final = obtenerHora(data.DatFinal, false);

                            var color_c = data_estados.find(color => color.Tipo == 1 && color.Codigo == data.IntClasificacion);
                            var color_categoria = (color_c == undefined) ? ("gray") : (color_c.Color);
                            var color_e = data_estados.find(color => color.Tipo == 2 && color.Codigo == data.IntEstado);
                            var color_estado = (color_e == undefined) ? ("gray") : (color_e.Color);

                            $container.css('background-color', color_categoria);

                            var html = "<div class='custom-appointment' style='font-size: medium; color: black; font-weight: bold; background-color:" + color_categoria + "'>" +
                                                "<div class='appointment-time' style='display: flex; flex-wrap: wrap'>" +
                                                    "<div style='width: 10px; background-color: " + color_estado + "; margin-right: 5px; height: 2000px; min-width: 5px;'></div>" +
                                                "</div>" +

                                        "</div>";

                            $container.html(html);
                        }
                    },
                },
                {
                    type: 'month',
                    startDayHour: hora_inicio,
                    endDayHour: hora_fin,
                    groups: (agrupacion == 0) ? [] : ['StrUsuario'],
                    groupByDate: (agrupacion == 1) ? true : false,
                    groupOrientation: (agrupacion == 1) ? 'vertical' : 'horizontal',
                    appointmentTemplate: function (itemData, index, container) {
                        if (agrupacion != 2) {
                            var $container = $(container);
                            var data = itemData.appointmentData;

                            var fecha_inicial = obtenerHora(data.DatInicio, false);
                            var fecha_final = obtenerHora(data.DatFinal, false);

                            var color_c = data_estados.find(color => color.Tipo == 1 && color.Codigo == data.IntClasificacion);
                            var color_categoria = (color_c == undefined) ? ("gray") : (color_c.Color);
                            var color_e = data_estados.find(color => color.Tipo == 2 && color.Codigo == data.IntEstado);
                            var color_estado = (color_e == undefined) ? ("gray") : (color_e.Color);

                            $container.css('background-color', color_categoria);

                            if (fecha_inicial == "00:00" && fecha_final == "00:00") {
                                var html = "<div class='custom-appointment' style='font-size: medium; color: black; font-weight: bold; background-color:" + color_categoria + "'>" +
                                                    "<div class='appointment-time' style='display: flex; flex-wrap: wrap'>" +
                                                        "<div style='width: 10px; background-color: " + color_estado + "; margin-right: 5px; height: 2000px; min-width: 5px;'></div>" +
                                                        "<div class='appointment-time mr-1'>Todo el día</div>" +
                                                    "</div>" +

                                            "</div>";
                            } else {
                                var html = "<div class='custom-appointment' style='font-size: medium; color: black; font-weight: bold; background-color:" + color_categoria + "'>" +
                                                    "<div class='appointment-time' style='display: flex; flex-wrap: wrap'>" +
                                                        "<div style='width: 10px; background-color: " + color_estado + "; margin-right: 5px; height: 2000px; min-width: 5px;'></div>" +
                                                        "<div class='appointment-time mr-1'>" + fecha_inicial + "</div>" +
                                                        "<div class='appointment-time'> - " + fecha_final + "</div>" +
                                                    "</div>" +

                                            "</div>";
                            }
                            $container.html(html);
                        } else {
                            var $container = $(container);
                            var data = itemData.appointmentData;

                            var fecha_inicial = obtenerHora(data.DatInicio, false);
                            var fecha_final = obtenerHora(data.DatFinal, false);

                            var color_c = data_estados.find(color => color.Tipo == 1 && color.Codigo == data.IntClasificacion);
                            var color_categoria = (color_c == undefined) ? ("gray") : (color_c.Color);
                            var color_e = data_estados.find(color => color.Tipo == 2 && color.Codigo == data.IntEstado);
                            var color_estado = (color_e == undefined) ? ("gray") : (color_e.Color);

                            $container.css('background-color', color_categoria);

                            var html = "<div class='custom-appointment' style='font-size: medium; color: black; font-weight: bold; background-color:" + color_categoria + "'>" +
                                                "<div class='appointment-time' style='display: flex; flex-wrap: wrap'>" +
                                                    "<div style='width: 10px; background-color: " + color_estado + "; margin-right: 5px; height: 2000px; min-width: 5px;'></div>" +
                                                "</div>" +

                                        "</div>";

                            $container.html(html);
                        }
                    },
                    onAppointmentTooltipShowing: function (e) {
                        var data = e.appointments[0].appointmentData;
                    },
                },
                {
                    type: 'timelineWeek',
                    name: 'Linea de Tiempo',
                    groups: (agrupacion == 0) ? [] : ['StrUsuario'],
                    groupByDate: (agrupacion == 1) ? true : false,
                    groupOrientation: 'vertical',
                    cellDuration: 60,
                    intervalCount: 1,
                    startDayHour: hora_inicio,
                    endDayHour: hora_fin,
                    appointmentTemplate: function (itemData, index, container) {
                        var $container = $(container);
                        var data = itemData.appointmentData;

                        var fecha_inicial = obtenerHora(data.DatInicio, false);
                        var fecha_final = obtenerHora(data.DatFinal, false);

                        var color_c = data_estados.find(color => color.Tipo == 1 && color.Codigo == data.IntClasificacion);
                        var color_categoria = (color_c == undefined) ? ("gray") : (color_c.Color);
                        var color_e = data_estados.find(color => color.Tipo == 2 && color.Codigo == data.IntEstado);
                        var color_estado = (color_e == undefined) ? ("gray") : (color_e.Color);

                        $container.css('background-color', color_categoria);

                        if (fecha_inicial == "00:00" && fecha_final == "00:00") {
                            var html = "<div class='custom-appointment' style='font-size: medium; color: black; font-weight: bold; background-color:" + color_categoria + "'>" +
                                            "<div class='appointment-time' style='display: flex; flex-wrap: wrap'>" +
                                                "<div style='width: 10px; background-color: " + color_estado + "; margin-right: 5px; height: 2000px; min-width: 5px;'></div>" +
                                                "<div class='appointment-time mr-1'>Todo el día</div>" +
                                            "</div>" +
                                        "</div>";
                        } else {
                            var html = "<div class='custom-appointment' style='font-size: medium; color: black; font-weight: bold; background-color:" + color_categoria + "'>" +
                                            "<div class='appointment-time' style='display: flex; flex-wrap: wrap'>" +
                                                "<div style='width: 10px; background-color: " + color_estado + "; margin-right: 5px; height: 2000px; min-width: 5px;'></div>" +
                                                "<div class='appointment-time mr-1'>" + fecha_inicial + " - </div>" +
                                                "<div class='appointment-time'>" + fecha_final + "</div>" +
                                            "</div>" +
                                        "</div>";
                        }

                        $container.html(html);
                    },
                },
                {
                    type: 'agenda',
                    appointmentTemplate: function (itemData, index, container) {
                        var $container = $(container);
                        var data = itemData.appointmentData;

                        var fecha_inicial = obtenerHora(data.DatInicio, false);
                        var fecha_final = obtenerHora(data.DatFinal, false);

                        var color_c = data_estados.find(color => color.Tipo == 1 && color.Codigo == data.IntClasificacion);
                        var color_categoria = (color_c == undefined) ? ("gray") : (color_c.Color);
                        var color_e = data_estados.find(color => color.Tipo == 2 && color.Codigo == data.IntEstado);
                        var color_estado = (color_e == undefined) ? ("gray") : (color_e.Color);

                        if (fecha_inicial == "00:00" && fecha_final == "00:00") {
                            var html = "<div class='custom-appointment' style='padding: 5px 5px 5px 5px; display: flex; width:100%; align-items: center;'>" +
                                        "<div style='width: 10px; height: 30px; min-width: 5px; background-color:" + color_estado + "'></div>" +
                                        "<div style='width: 30px; height: 30px; min-width: 30px; margin-right:10px; background-color:" + color_categoria + "'></div>" +
                                        "<div>" +
                                            "<div class='appointment-title' style='font-weight: bold;'>" + (data.StrUsuario ? data.StrUsuario.toUpperCase() : "") + "</div>" +
                                            "<div class='appointment-time' style='display: flex'>" +
                                                "<div class='appointment-time' style='display: flex;'>Todo el día</div>" +
                                            "</div>" +
                                        "</div>" +
                                        "<div style='margin-left:20px;'>" +
                                            "<div class='appointment-title' style='font-weight: bold;'> Observaciones: </div>" +
                                            "<p class='appointment-title' style='white-space: nowrap; overflow: hidden; text-overflow: ellipsis; max-width: 900px;'>" + (data.StrObservaciones ? data.StrObservaciones : "") + "</p>" +
                                        "</div>" +
                                    "</div>";
                        } else {
                            var html = "<div class='custom-appointment' style='padding: 5px 5px 5px 5px; display: flex; width:100%; align-items: center;'>" +
                                        "<div style='width: 10px; height: 30px; min-width: 5px; background-color:" + color_estado + "'></div>" +
                                        "<div style='width: 30px; height: 30px; min-width: 30px; margin-right:10px; background-color:" + color_categoria + "'></div>" +
                                        "<div>" +
                                            "<div class='appointment-title' style='font-weight: bold;'>" + (data.StrUsuario ? data.StrUsuario.toUpperCase() : "") + "</div>" +
                                            "<div class='appointment-time' style='display: flex'>" +
                                                "<div class='appointment-time' style='display: flex;'> <p style='margin-right: 3px; font-style: italic; font-weight: bold;'>Inicio: </p>" + fecha_inicial + " </div>" +
                                                "<div class='appointment-time' style='display: flex;'> <p style='margin-right: 3px; margin-left: 3px; font-style: italic; font-weight: bold;'> - Fin: </p>" + fecha_final + "</div>" +
                                            "</div>" +
                                        "</div>" +
                                        "<div style='margin-left:20px;'>" +
                                            "<div class='appointment-title' style='font-weight: bold;'> Observaciones: </div>" +
                                            "<p class='appointment-title' style='white-space: nowrap; overflow: hidden; text-overflow: ellipsis; max-width: 900px;'>" + (data.StrObservaciones ? data.StrObservaciones : "") + "</p>" +
                                        "</div>" +
                                    "</div>";
                        }

                        $container.html(html);
                    },
                }
            ],
            currentView: (view != null || view != '') ? view : 'day',
            currentDate: (date != null) ? date : new Date(),
            scrolling: {
                mode: 'virtual',
            },
            height: "auto",
            startDateExpr: 'DatInicio',
            endDateExpr: 'DatFinal',
            //allDayExpr: 'BitTodoDia',
            resources: [
                {
                    fieldExpr: 'StrUsuario',
                    allowMultiple: false,
                    dataSource: usuarios_citas,
                    label: 'Usuario',
                    useColorAsDefault: true,
                },
            ],
            dataCellTemplate(itemData, itemIndex, itemElement) {
                const date = itemData.startDate;
                const element = $('<div />');

                if (isHoliday(date) && data_area.BitCargarFestivos) {
                    element.addClass('disable-date');
                }

                const isMonth = this.option('currentView') === 'month';
                if (isMonth) {
                    element.text(date.getDate());
                    element.addClass('dx-scheduler-date-table-cell-text');
                }

                //if (this.option("currentView") === "day") {
                //    $(".dx-scheduler-cell-sizes-horizontal").css({ width: 300 })
                //    $(".dx-scheduler-group-header").css({ width: 300 });
                //}

                return itemElement.append(element);
            },
            resourceCellTemplate(cellData) {

                //if (this.option("currentView") === "day") {
                //    $(".dx-scheduler-cell-sizes-horizontal").css({ width: 300 })
                //    $(".dx-scheduler-group-header").css({ width: 300 });
                //}

                const name = $('<div>')
                  .addClass('name')
                  .css({ backgroundColor: cellData.color })
                  .append($('<h6 class="mt-2 ml-1" style="font-weight: bold;">')
                    .text(cellData.text));

                return $('<div>').append([name]);

            },
            onAppointmentFormOpening: function (e) {
                if (AgregarCitas == false || cancela_form == true) {
                    e.cancel = true;
                } else {
                    e.cancel = true;
                    var data = e.appointmentData;
                    AbrirFormNew(data)
                }
            },
            onAppointmentUpdated: function (e) {

                var data = e.appointmentData;
                var originalDate = new Date(data.DatFinal);

                var IndexExiste = control_cambios.findIndex(function (item) {
                    return item.IdCita === data.IdCita;
                });

                if (data.allDay) {

                    data.BitTodoDia = true;
                    var finalDate = new Date(data.DatFinal);
                    finalDate.setDate(finalDate.getDate() + 1);
                    data.DatFinal = finalDate;

                    if (IndexExiste !== -1) {
                        control_cambios[IndexExiste] = data;
                    } else {
                        control_cambios.push(data);
                    }
                } else {
                    data.BitTodoDia = false;
                    data.DatFinal = originalDate;
                    if (IndexExiste !== -1) {
                        control_cambios[IndexExiste] = data;
                    } else {
                        control_cambios.push(data);
                    }
                }
            },
            onOptionChanged: function (e) {
                if (e.name == 'currentDate') {
                    var new_fecha = new Date(e.value);
                    new_month = new_fecha.getMonth() +1;
                    new_year = new_fecha.getFullYear();

                    var prev_fecha = new Date(e.previousValue);
                    prev_mes = prev_fecha.getMonth() +1;
                    prev_año = prev_fecha.getFullYear();
                   
                    if (new_month != prev_mes || new_year != prev_año) {
                        SrvCitas.ObtenerPorArea(Datos_Citas_Areas, new_month, new_year).then(function (datos) {
                            $rootScope.consultarCitas(datos, Datos_Citas_Agrupar);
                            //$('#AgendaCitas').dxScheduler('instance').repaint()
                        });
                    }                
                }

                //if (e.component.option("currentView") === "day") {
                //    $(".dx-scheduler-cell-sizes-horizontal").css({ width: 300 })
                //    $(".dx-scheduler-group-header").css({ width: 300 });
                //}
            },
            onAppointmentClick: function (e) {

                cancela_form = true;

                var $element = $(e.appointmentElement);

                var data = e.appointmentData;

                var color_c = data_estados.find(color => color.Tipo == 1 && color.Codigo == data.IntClasificacion);
                var color_categoria = (color_c == undefined) ? ("gray") : (color_c.Color);
                var color_e = data_estados.find(color => color.Tipo == 2 && color.Codigo == data.IntEstado);
                var color_estado = (color_e == undefined) ? ("gray") : (color_e.Color);

                AbrirTooltip(data, color_estado, color_categoria)

            },
            appointmentTooltipTemplate: function (e) {

                var data = e.appointmentData;

                var fecha_inicial = obtenerHora(data.DatInicio, false);
                var fecha_final = obtenerHora(data.DatFinal, false);

                var color_c = data_estados.find(color => color.Tipo == 1 && color.Codigo == data.IntClasificacion);
                var color_categoria = (color_c == undefined) ? ("gray") : (color_c.Color);
                var color_e = data_estados.find(color => color.Tipo == 2 && color.Codigo == data.IntEstado);
                var color_estado = (color_e == undefined) ? ("gray") : (color_e.Color);

                var html = "<div class='custom-appointment' style='padding: 5px 5px 5px 5px; display: flex; width:100%; align-items: center;'>" +
                    "<div style='width: 10px; height: 30px; min-width: 5px; background-color:" + color_estado + "'></div>" +
                    "<div style='width: 30px; height: 30px; min-width: 30px; margin-right:10px; background-color:" + color_categoria + "'></div>" +
                    "<div>" +
                        "<div class='appointment-title' style='font-weight: bold; text-align: left;'>" + (data.StrUsuario ? data.StrUsuario.toUpperCase() : "") + "</div>" +
                        "<div class='appointment-time' style='display: flex'>" +
                            "<div class='appointment-time' style='display: flex;'> <p style='margin-right: 3px; font-style: italic; font-weight: bold;'>Inicio: </p>" + fecha_inicial + " </div>" +
                            "<div class='appointment-time' style='display: flex;'> <p style='margin-right: 3px; margin-left: 3px; font-style: italic; font-weight: bold;'> - Fin: </p>" + fecha_final + "</div>" +
                        "</div>" +
                    "</div>" +
                "</div>";

                return html;
            },
            onAppointmentTooltipShowing: function (e) {

                var data = e.appointments[0].appointmentData;
                var scheduler = e.component;

                var currentView = scheduler.option("currentView");

                var fecha_inicial = obtenerHora(data.DatInicio, false);
                var fecha_final = obtenerHora(data.DatFinal, false);

                var color_c = data_estados.find(color => color.Tipo == 1 && color.Codigo == data.IntClasificacion);
                var color_categoria = (color_c == undefined) ? ("gray") : (color_c.Color);
                var color_e = data_estados.find(color => color.Tipo == 2 && color.Codigo == data.IntEstado);
                var color_estado = (color_e == undefined) ? ("gray") : (color_e.Color);

                //if (currentView !== "month") {
                //    e.cancel = true;
                //    AbrirTooltip(data, color_estado, color_categoria)
                //}
            },
        }).dxScheduler('instance');
    }


    CargarListaLookupC("api/Areas/ConsultarNew?valida_permiso=false", "txt_area_citas", "Áreas", "StrIdArea", "StrDescripcion", codpermiso_Citas);
    $('#txt_area_citas').dxLookup({
        tabIndex: codpermiso_Citas + 01,
        accessKey: 'Citas_Area',
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
            width: '250px'
        },
        label: 'Área',
        labelMode: 'static',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Citas_Areas = data.value;

            // Validar campo vacío
            if (Datos_Citas_Areas == '' || Datos_Citas_Areas == null) {
                LimpiarAgenda();
                $('#txt_area_citas').dxLookup({}).dxValidator({
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Área requerido(a)'
                    },
                    ]
                });

                $('#txt_miagenda_citas').hide();
                $('#listaUsuariosCitas').hide();

                if (EditarCitas) {
                    $("#BtnGuardarCitas").hide();
                }
            } else {

                if (EditarCitas) {
                    $("#BtnGuardarCitas").show();
                }

                imagen_de_carga = false;
                SrvCitas.ObtenerPorArea(Datos_Citas_Areas, new_month, new_year).then(function (datos) {

                    if ((datos.Datos_Usuarios.length == 1) && (datos.Datos_Usuarios[0].Codigo == usuario_actual[0].StrIdUsuario)) {

                        $("#txt_miagenda_citas").dxCheckBox({
                            value: true,
                            text: 'Solo mi agenda',
                            disabled: true
                        });

                        $('#txt_miagenda_citas').show();
                        $('#listaUsuariosCitas').hide();

                    } else {
                        if ((datos.Datos_Usuarios.length == 0)) {
                            $('#txt_miagenda_citas').hide();
                            $('#listaUsuariosCitas').hide();
                        } else {
                            $('#txt_miagenda_citas').show();
                            $('#listaUsuariosCitas').show();
                        }

                    }

                    var dataSourceCitasUsuarios = function () {
                        return new DevExpress.data.CustomStore({
                            loadMode: "raw",
                            key: "Codigo",
                            load: function () {
                                return JSON.parse(JSON.stringify(datos.Datos_Usuarios));
                            }
                        });
                    };

                    $("#txt_listausuarios_citas").dxDropDownBox({
                        dropDownOptions: { width: 500, hideOnOutsideClick: true },
                        valueExpr: "Codigo",
                        displayExpr: "Descripcion",
                        placeholder: "",
                        showClearButton: false,
                        dataSource: dataSourceCitasUsuarios(),
                        contentTemplate: function (e) {
                            var value = e.component.option("value");
                            $dataGrid = $("<div>").dxDataGrid({
                                dataSource: e.component.option("dataSource"),
                                allowColumnResizing: true,
                                columns:
                                [{
                                    caption: "Codigo",
                                    dataField: "Codigo",

                                },
                                {
                                    caption: "Descripción",
                                    dataField: "Descripcion",

                                }],
                                hoverStateEnabled: true,
                                paging: { enabled: true, pageSize: 10 },
                                filterRow: { visible: true },
                                scrolling: { mode: 'virtual' },
                                selection: { mode: 'multiple' },
                                selectedRowKeys: value,
                                height: '100%',
                                showBorders: true,
                                onSelectionChanged(selectedItems) {
                                    const keys = selectedItems.selectedRowKeys;
                                    e.component.option('value', keys);

                                    usuarios_citas = Array.from(selectedItems.selectedRowsData).map(usuario => ({
                                        id: usuario.Codigo,
                                        text: usuario.Descripcion,
                                        color: (usuario.Color != "rgba(0, 0, 0, 0)") ? usuario.Color : (generarColorClaro()),
                                    }));

                                    // Actualizar las opciones del scheduler
                                    $('#AgendaCitas').dxScheduler('instance').option({
                                        resources: [{
                                            fieldExpr: 'StrUsuario',
                                            allowMultiple: false,
                                            dataSource: usuarios_citas,
                                            label: 'Usuario',
                                            useColorAsDefault: true,
                                        }]
                                    });

                                    $('#AgendaCitas').dxScheduler('instance').repaint()
                                },
                            });

                            dataGrid = $dataGrid.dxDataGrid('instance');

                            e.component.on('valueChanged', (args) => {
                                dataGrid.selectRows(args.value, false);
                            });

                            return $dataGrid;
                        }
                    });

                    info_area = datos;
                    imagen_de_carga = true;
                    $rootScope.consultarCitas(datos, Datos_Citas_Agrupar);
                });
            }
        },
    }).dxValidator({
        validationRules: [
        {
            type: 'required',
            message: 'Área requerido(a)'
        },
        ]
    });

    $('#txt_agrupar_citas').dxLookup({
        items: agrupar_citas,
        displayExpr: "Descripcion",
        valueExpr: "Codigo",
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
            width: '200px'
        },
        label: 'Agrupar',
        labelMode: 'static',
        placeholder: "",
        showClearButton: false,
        searchExpr: ["Codigo", "Descripcion"],
        value: 2,
        onValueChanged: function (e) {
            // Obtener valor campo
            Datos_Citas_Agrupar = e.value;

            if (Datos_Citas_Areas == '' || Datos_Citas_Areas == null) {
                $('#txt_area_citas').dxLookup({}).dxValidator({
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Área requerido(a)'
                    },
                    ]
                });
            } else {
                imagen_de_carga = false;
                SrvCitas.ObtenerPorArea(Datos_Citas_Areas, new_month, new_year).then(function (datos) {
                    imagen_de_carga = true;
                    $rootScope.consultarCitas(datos, Datos_Citas_Agrupar);
                });
            }
        },
        itemTemplate: function (datos) {
            try {
                return datos.Codigo + ' - ' + datos.Descripcion;
            } catch (e) { }
        },
    });

    $("#txt_miagenda_citas").dxCheckBox({
        value: false,
        text: 'Solo mi agenda',
        onValueChanged: function (e) {
            if (e.value) {
                $('#listaUsuariosCitas').hide();

                if (usuarios_area) {
                    var solo_usuario = usuarios_area.find(item => item.Codigo == usuario_actual[0].StrIdUsuario);

                    if (solo_usuario) {

                        solo_usuario = [{
                            id: solo_usuario.Codigo,
                            text: solo_usuario.Descripcion,
                            color: (solo_usuario.Color != "rgba(0, 0, 0, 0)") ? solo_usuario.Color : (generarColorClaro()),
                        }];

                        //Actualizar las opciones del scheduler
                        $('#AgendaCitas').dxScheduler('instance').option({
                            resources: [{
                                fieldExpr: 'StrUsuario',
                                allowMultiple: false,
                                dataSource: solo_usuario,
                                label: 'Usuario',
                                useColorAsDefault: true,
                            }]
                        });

                        $('#AgendaCitas').dxScheduler('instance').repaint()
                    } else {
                        //Actualizar las opciones del scheduler
                        $('#AgendaCitas').dxScheduler('instance').option({
                            resources: [{
                                fieldExpr: 'StrUsuario',
                                allowMultiple: false,
                                dataSource: [],
                                label: 'Usuario',
                                useColorAsDefault: true,
                            }]
                        });
                    }
                }
            } else {
                $('#listaUsuariosCitas').show();

                // Actualizar las opciones del scheduler
                $('#AgendaCitas').dxScheduler('instance').option({
                    resources: [{
                        fieldExpr: 'StrUsuario',
                        allowMultiple: false,
                        dataSource: usuarios_citas,
                        label: 'Usuario',
                        useColorAsDefault: true,
                    }]
                });

                $('#AgendaCitas').dxScheduler('instance').repaint()
            }
        }
    });

    $("#txt_listausuarios_citas").dxDropDownBox({
        dropDownOptions: { width: 50, hideOnOutsideClick: true },
        valueExpr: "Codigo",
        displayExpr: "Descripcion",
        placeholder: "",
        showClearButton: false,
        label: 'Recursos',
        labelMode: 'static',
        contentTemplate: function (e) {
            $dataGrid = $("<div>").dxDataGrid({
                allowColumnResizing: true,
                columns:
                [{
                    caption: "Codigo",
                    dataField: "Codigo",

                },
                {
                    caption: "Descripción",
                    dataField: "Descripcion",

                }],
                hoverStateEnabled: true,
                paging: { enabled: true, pageSize: 10 },
                filterRow: { visible: true },
                scrolling: { mode: 'virtual' },
                selection: { mode: 'multiple' },
                height: '100%',
                showBorders: true,
            });

            return $dataGrid;
        }
    });


    // Botón Guardar
    $("#BtnGuardarCitas").dxButton({
        icon: "save",
        text: "Guardar",
        type: "success",
        onClick: function (e) {

            var control_cambios_new = [];

            for (var i = 0; i < control_cambios.length; i++) {

                var ObjActCita = ({
                    IdCita: control_cambios[i].IdCita,
                    StrTercero: control_cambios[i].StrTercero,
                    StrVinculado: control_cambios[i].StrVinculado,
                    Oportunidad: control_cambios[i].Oportunidad,
                    StrActividad: control_cambios[i].StrActividad,
                    StrParametro1: control_cambios[i].StrParametro1,
                    IntClasificacion: control_cambios[i].IntClasificacion,
                    IntEstado: control_cambios[i].IntEstado,
                    StrUsuario: control_cambios[i].StrUsuario,
                    BitTodoDia: control_cambios[i].BitTodoDia,
                    BitRecordar: control_cambios[i].BitRecordar,
                    BitAgendar: control_cambios[i].BitAgendar,
                    DatInicio: control_cambios[i].DatInicio,
                    DatFinal: control_cambios[i].DatFinal,
                    StrObservaciones: control_cambios[i].StrObservaciones
                });

                control_cambios_new.push(ObjActCita)
            }
        
            if (control_cambios.length != 0) {
                SrvCitas.EditarMultiple(control_cambios_new).then(function (resp) {
                    control_cambios_new = [];
                    control_cambios = [];

                    DevExpress.ui.notify("Registros actualizados con éxito", 'success', 3000);

                    imagen_de_carga = false;
                    SrvCitas.ObtenerPorArea(Datos_Citas_Areas, new_month, new_year).then(function (datos) {
                        imagen_de_carga = true;
                        $rootScope.consultarCitas(datos, Datos_Citas_Agrupar);
                    });

                });
            }

        }
    });
    // Botón actualizar
    $("#BtnActualizarCitas").dxButton({
        icon: "refresh",
        text: "Actualizar",
        type: "default",
        //validationGroup: ValidarCitasOportunidadesAct,
        onClick: function (e) {
            // Validar campo vacío
            if (Datos_Citas_Areas == '' || Datos_Citas_Areas == null) {
                $('#txt_area_citas').dxLookup({}).dxValidator({
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Área requerido(a)'
                    },
                    ]
                });
            } else {
                //imagen_de_carga = false;
                SrvCitas.ObtenerPorArea(Datos_Citas_Areas, new_month, new_year).then(function (datos) {
                    //imagen_de_carga = true;
                    $rootScope.consultarCitas(datos, Datos_Citas_Agrupar);
                });
            }
        }
    });

    // Botón Imprimir
    $("#BtnImprimirCitas").dxButton({
        icon: "print",
        text: "Imprimir",
        type: "default",
        onClick: function (e) {
            console.log("imprime")
        }
    });

    $('#popup_citas_tooltip').dxScrollView({
        width: '100%',
        height: '100%',
        showScrollbar: 'onScroll',
        direction: 'vertical',
    });

    var popup_tooltip = $('#popup_citas_tooltip').dxPopup({
        width: function () {
            let width = $(window).width() * 0.8;
            return width > 800 ? 800 : width;
        },
        height: 490,
        container: '.content-wrapper',
        showTitle: false,
        title: 'Cita',
        visible: false,
        dragEnabled: false,
        hideOnOutsideClick: false,
        showCloseButton: false,
    }).dxPopup('instance');

    function LimpiarTooltip() {
        $("#txtCitas_Usuario").dxLookup({ value: "" }).dxValidator({ validationRules: [] });
        $("#txtCitas_FechaI").dxDateBox({ value: "" }).dxValidator({ validationRules: [] });
        $("#txtCitas_FechaF").dxDateBox({ value: "" }).dxValidator({ validationRules: [] });
        $("#txtCitas_Actividad").dxLookup({ value: "" }).dxValidator({ validationRules: [] });
        $("#txtCitas_Tercero").dxLookup({ value: "" }).dxValidator({ validationRules: [] });
        $("#txtCitas_Direccion").dxLookup({ value: "" }).dxValidator({ validationRules: [] });
        $("#txtCitas_Telefono").dxLookup({ value: "" }).dxValidator({ validationRules: [] });
        $("#txtCitas_Parametro3Crm").dxLookup({ value: "" }).dxValidator({ validationRules: [] });
        $("#txtCitas_Oportunidad").dxLookup({ value: "" }).dxValidator({ validationRules: [] });
        $("#txtCitas_Contacto").dxLookup({ value: "" }).dxValidator({ validationRules: [] });
        $("#txtCitas_DireccionOp").dxLookup({ value: "" }).dxValidator({ validationRules: [] });
        $("#txtCitas_TelefonoOp").dxLookup({ value: "" }).dxValidator({ validationRules: [] });
        $('#txtCitas_Observaciones').dxTextArea({ value: "" }).dxValidator({ validationRules: [] });
    }

    function AbrirTooltip(data, color_estado, color_categoria) {

        popup_tooltip.show();

        $("#BotonEditarCita").dxButton({
            icon: "edit",
            type: "normal",
            visible: EditarCitas,
            onClick: function (resp) {
                popup_tooltip.hide();
                cancela_form = false;
                setTimeout(function () {
                    AbrirFormAct(data)
                }, 100);

            }
        });

        $("#BotonEliminarCita").dxButton({
            icon: "trash",
            type: "normal",
            visible: EliminarCitas,
            onClick: function (resp) {
                LimpiarTooltip()
                popup_tooltip.hide();
                cancela_form = false;
                setTimeout(function () {
                    LoadSwalConfirm('warning', 'Notificación', '¿Desea eliminar la cita?', 'btn btn-warning', 'Aceptar', 'btn btn-light', 'Cancelar', EliminarCita, data.IdCita);
                }, 200);
            }
        });

        $("#BotonCerrarCita").dxButton({
            icon: "close",
            type: "normal",
            onClick: function (resp) {
                LimpiarTooltip()
                popup_tooltip.hide();
                cancela_form = false;
            }
        });

        $("#ColorEstadoCita").css("background-color", color_estado);
        $("#ColorCategoriaCita").css("background-color", color_categoria);

        $("#txtCitas_Usuario").dxLookup({
            value: data.StrUsuario,
            readOnly: true,
            placeholder: "",
            dataSource: DevExpress.data.AspNet.createStore({
                key: 'StrIdUsuario',
                loadUrl: `${sessionStorage.getItem("RutaServicios")}api/Usuarios/ConsultarNew`,
                onBeforeSend(method, ajaxOptions) {
                    ajaxOptions.headers = {
                        'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                    };
                },
            }),
            valueExpr: 'StrIdUsuario',
            displayExpr: 'StrNombre',
        });

        $('#txtCitas_FechaI').dxDateBox({
            value: data.DatInicio,
            readOnly: true,
            type: "date",
            displayFormat: "yyyy-MM-dd HH:mm a",
        });

        $('#txtCitas_FechaF').dxDateBox({
            value: data.DatFinal,
            readOnly: true,
            type: "date",
            displayFormat: "yyyy-MM-dd HH:mm a",
        });

        $("#txtCitas_Actividad").dxLookup({
            value: data.StrActividad,
            readOnly: true,
            placeholder: "",
            dataSource: DevExpress.data.AspNet.createStore({
                key: 'StrIdActividad',
                loadUrl: `${sessionStorage.getItem("RutaServicios")}api/Actividades/ConsultarNew?valida_permiso=false`,
                onBeforeSend(method, ajaxOptions) {
                    ajaxOptions.headers = {
                        'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                    };
                },
            }),
            valueExpr: 'StrIdActividad',
            displayExpr: 'StrDescripcion',
        });

        $("#txtCitas_Tercero").dxLookup({
            value: data.StrTercero,
            readOnly: true,
            placeholder: "",
            dataSource: DevExpress.data.AspNet.createStore({
                key: 'StrIdTercero',
                loadUrl: `${sessionStorage.getItem("RutaServicios")}api/Terceros/Obtener`,
                onBeforeSend(method, ajaxOptions) {
                    ajaxOptions.headers = {
                        'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                    };
                },
            }),
            valueExpr: 'StrIdTercero',
            displayExpr: 'StrNombre',
        });

        $("#txtCitas_Direccion").dxLookup({
            value: data.StrTercero,
            readOnly: true,
            placeholder: "",
            dataSource: DevExpress.data.AspNet.createStore({
                key: 'StrIdTercero',
                loadUrl: `${sessionStorage.getItem("RutaServicios")}api/Terceros/Obtener`,
                onBeforeSend(method, ajaxOptions) {
                    ajaxOptions.headers = {
                        'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                    };
                },
            }),
            valueExpr: 'StrIdTercero',
            displayExpr: 'StrDireccion',
        });

        $("#txtCitas_Telefono").dxLookup({
            value: data.StrTercero,
            readOnly: true,
            placeholder: "",
            dataSource: DevExpress.data.AspNet.createStore({
                key: 'StrIdTercero',
                loadUrl: `${sessionStorage.getItem("RutaServicios")}api/Terceros/Obtener`,
                onBeforeSend(method, ajaxOptions) {
                    ajaxOptions.headers = {
                        'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                    };
                },
            }),
            valueExpr: 'StrIdTercero',
            displayExpr: 'StrTelefono',
        });

        $("#txtCitas_Parametro3Crm").dxLookup({
            value: data.StrParametro1,
            readOnly: true,
            placeholder: "",
            dataSource: DevExpress.data.AspNet.createStore({
                key: 'StrIdParametro',
                loadUrl: `${sessionStorage.getItem("RutaServicios")}api/CrmParametro3/ConsultarNew?valida_permiso=false`,
                onBeforeSend(method, ajaxOptions) {
                    ajaxOptions.headers = {
                        'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                    };
                },
            }),
            valueExpr: 'StrIdParametro',
            displayExpr: 'StrDescripcion',
        });

        $("#txtCitas_Oportunidad").dxLookup({
            value: data.Oportunidad,
            readOnly: true,
            placeholder: "",
            dataSource: DevExpress.data.AspNet.createStore({
                key: 'IdOportunidad',
                loadUrl: `${sessionStorage.getItem("RutaServicios")}api/Oportunidades/ConsultarNew?valida_permiso=false`,
                onBeforeSend(method, ajaxOptions) {
                    ajaxOptions.headers = {
                        'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                    };
                },
            }),
            valueExpr: 'IdOportunidad',
            displayExpr: 'Nombre'
        });

        $("#txtCitas_Contacto").dxLookup({
            value: data.Oportunidad,
            readOnly: true,
            placeholder: "",
            dataSource: DevExpress.data.AspNet.createStore({
                key: 'IdOportunidad',
                loadUrl: `${sessionStorage.getItem("RutaServicios")}api/Oportunidades/ConsultarNew?valida_permiso=false`,
                onBeforeSend(method, ajaxOptions) {
                    ajaxOptions.headers = {
                        'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                    };
                },
            }),
            valueExpr: 'IdOportunidad',
            displayExpr: 'Contacto'
        });

        $("#txtCitas_DireccionOp").dxLookup({
            value: data.Oportunidad,
            readOnly: true,
            placeholder: "",
            dataSource: DevExpress.data.AspNet.createStore({
                key: 'IdOportunidad',
                loadUrl: `${sessionStorage.getItem("RutaServicios")}api/Oportunidades/ConsultarNew?valida_permiso=false`,
                onBeforeSend(method, ajaxOptions) {
                    ajaxOptions.headers = {
                        'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                    };
                },
            }),
            valueExpr: 'IdOportunidad',
            displayExpr: 'Direccion'
        });

        $("#txtCitas_TelefonoOp").dxLookup({
            value: data.Oportunidad,
            readOnly: true,
            placeholder: "",
            dataSource: DevExpress.data.AspNet.createStore({
                key: 'IdOportunidad',
                loadUrl: `${sessionStorage.getItem("RutaServicios")}api/Oportunidades/ConsultarNew?valida_permiso=false`,
                onBeforeSend(method, ajaxOptions) {
                    ajaxOptions.headers = {
                        'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                    };
                },
            }),
            valueExpr: 'IdOportunidad',
            displayExpr: 'Telefono'
        });

        $('#txtCitas_Observaciones').dxTextArea({
            value: data.StrObservaciones,
            height: 110,
            readOnly: true
        });

    }

    function EliminarCita(Id_Cita) {
        imagen_de_carga = false;
        SrvCitas.Eliminar(Id_Cita).then(function (data) {
            SrvCitas.ObtenerPorArea(Datos_Citas_Areas, new_month, new_year).then(function (datos) {
                imagen_de_carga = true;
                $rootScope.consultarCitas(datos, Datos_Citas_Agrupar);
                DevExpress.ui.notify("Registro eliminado con éxito", 'success', 3000);
            });

        })
    }

    $('#popup_citas_new').dxScrollView({
        width: '100%',
        height: '100%',
        showScrollbar: 'onScroll',
        direction: 'vertical',
    });

    var popup_form_new = $('#popup_citas_new').dxPopup({
        width: function () {
            let width = $(window).width() * 0.8;
            return width > 800 ? 800 : width;
        },
        height: 500,
        container: '.content-wrapper',
        showTitle: false,
        title: 'Nueva Cita',
        visible: false,
        dragEnabled: false,
        hideOnOutsideClick: false,
        showCloseButton: false,
    }).dxPopup('instance');

    function limpiarNewForm() {

        //$("#txtCitas_TerceroNew").dxValidator("instance").reset();
        $('#txtCitas_TerceroNew').dxLookup({}).dxValidator({ validationRules: [] });
        $('#txtCitas_DependenciaNew').dxDropDownBox({}).dxValidator({ validationRules: [] });
        $('#txtCitas_OportunidadNew').dxLookup({}).dxValidator({ validationRules: [] });
        $('#txtCitas_ActividadNew').dxLookup({}).dxValidator({ validationRules: [] });
        $('#txtCitas_Parametro3CrmNew').dxLookup({}).dxValidator({ validationRules: [] });
        $('#txtCitas_FechaINew').dxDateBox({}).dxValidator({ validationRules: [] });
        $('#txtCitas_FechaFNew').dxDateBox({}).dxValidator({ validationRules: [] });
        $('#txtCitas_ClasificarNew').dxLookup({}).dxValidator({ validationRules: [] });
        $('#txtCitas_EstadoNew').dxLookup({}).dxValidator({ validationRules: [] });
        $('#txtCitas_RecursoNew').dxLookup({}).dxValidator({ validationRules: [] });
        $('#txtCitas_HoraINew').dxDateBox({}).dxValidator({ validationRules: [] });
        $('#txtCitas_HoraFNew').dxDateBox({}).dxValidator({ validationRules: [] });
        $('#txtCitas_ObservacionesNew').dxTextArea({}).dxValidator({ validationRules: [] });

    }

    function AbrirFormNew(data) {

        Datos_Citas_FechaINew = data.DatInicio;
        Datos_Citas_FechaFNew = data.DatFinal;
        Datos_Citas_HoraINew = new Date(data.DatInicio);
        Datos_Citas_HoraFNew = new Date(data.DatFinal);
        Datos_Citas_RecursoNew = data.StrUsuario;

        popup_form_new.show();
        hora_inicio = obtenerHora(data.DatInicio, false);
        hora_fin = obtenerHora(data.DatFinal, false);

        $("#BotonCerrarCitaNew").dxButton({
            icon: "close",
            type: "normal",
            onClick: function (resp) {
                limpiarNewForm();
                popup_form_new.hide();
            }
        });

        // Botón Guardar
        $("#BtnGuardarCitasNew").dxButton({
            icon: "save",
            text: "Guardar",
            type: "success",
            validationGroup: ValidarCitasNew,
            onClick: function (e) {

                if (Datos_Citas_TerceroNew == undefined || Datos_Citas_TerceroNew == '') {
                    // Agregar validación
                    $("#txtCitas_TerceroNew").dxLookup({}).dxValidator({
                        validationGroup: ValidarCitasNew,
                        validationRules: [{
                            type: "required",
                            message: 'Tercero es requerido(a).'
                        }]
                    });

                    var lookupInstance = $("#txtCitas_TerceroNew").dxValidator("instance");
                    lookupInstance.validate();
                }

                var result = e.validationGroup.validate();
                if (result.isValid) {
                    GuardarCita(true, "");
                }
            }
        });

        // Botón Cancelar
        $(".BtnCancelarCitas").dxButton({
            icon: "close",
            text: "Cancelar",
            type: "normal",
            onClick: function (e) {
                limpiarNewForm();
                popup_form_new.hide();
            }
        });

        //Tercero
        CargarListaLookupC("api/Terceros/Obtener", "txtCitas_TerceroNew", "Terceros", "StrIdTercero", "StrNombre", codpermiso_Citas);
        $("#txtCitas_TerceroNew").dxLookup({
            label: "Tercero",
            value: null,
            placeholder: "",
            tabIndex: codpermiso_Citas + 20,
            dropDownOptions: {
                hideOnOutsideClick: true,
                showTitle: true,
            },
            onClosed: function (re) {
                var index = Number($("#txtCitas_TerceroNew").dxLookup("instance").option().tabIndex);
                envia_foco_al_siguiente_campo(index)
            },
            onValueChanged: function (res) {
                // Obtener valor campo
                Datos_Citas_TerceroNew = res.value;

                // Validar si el campo está vacío
                if (Datos_Citas_TerceroNew == undefined || Datos_Citas_TerceroNew == '') {
                    // Agregar validación
                    $("#txtCitas_TerceroNew").dxLookup({}).dxValidator({
                        validationGroup: ValidarCitasNew,
                        validationRules: [{
                            type: "required",
                            message: 'Tercero es requerido(a).'
                        }]
                    });

                    var lookupInstance = $("#txtCitas_TerceroNew").dxValidator("instance");
                    lookupInstance.validate();

                    $("#txtCitas_DependenciaNew").dxDropDownBox({
                        valueExpr: "IntIdVinculado",
                        displayExpr: "StrNombre",
                        placeholder: "",
                        showClearButton: true,
                        deferRendering: false,
                        dataSource: "",
                        contentTemplate: function (e) {
                            $dataGrid = $("<div>").dxDataGrid({
                                dataSource: e.component.option("dataSource"),
                                allowColumnResizing: true,
                                columns:
                                    [
                                        {
                                            caption: "Codigo",
                                            dataField: "IntIdVinculado",
                                        },
                                        {
                                            caption: "Descripción",
                                            dataField: "StrNombre",

                                        },
                                        {
                                            caption: "Dirección",
                                            dataField: "StrDireccion",

                                        },
                                        {
                                            caption: "Ciudad",
                                            dataField: "StrZona",
                                        },
                                        {
                                            caption: "Bodega",
                                            dataField: "StrBodega",
                                        }
                                    ],
                                hoverStateEnabled: true,
                                paging: { enabled: true, pageSize: 10 },
                                filterRow: { visible: true },
                                scrolling: { mode: 'virtual' },
                                selection: { mode: 'single' },
                                height: '100%',
                                showBorders: true,
                            });

                            return $dataGrid;
                        }
                    });


                } else {
                    imagen_de_carga = false;
                    SrvVinculados.ObtenerPorTercero(Datos_Citas_TerceroNew).then(function (data) {
                        imagen_de_carga = true;

                        var DependenciasTercero = function () {
                            return new DevExpress.data.CustomStore({
                                loadMode: "raw",
                                key: "IntIdVinculado",
                                load: function () {
                                    return JSON.parse(JSON.stringify(data.Datos));
                                }
                            });
                        };

                        $("#txtCitas_DependenciaNew").dxDropDownBox({
                            value: '0',
                            valueExpr: "IntIdVinculado",
                            displayExpr: "StrNombre",
                            placeholder: "",
                            showClearButton: false,
                            deferRendering: false,
                            dataSource: DependenciasTercero(),
                            contentTemplate: function (e) {
                                var value = e.component.option("value");
                                $dataGrid = $("<div>").dxDataGrid({
                                    dataSource: e.component.option("dataSource"),
                                    allowColumnResizing: true,
                                    columns:
                                        [
                                            {
                                                caption: "Codigo",
                                                dataField: "IntIdVinculado",
                                            },
                                            {
                                                caption: "Descripción",
                                                dataField: "StrNombre",

                                            },
                                            {
                                                caption: "Dirección",
                                                dataField: "StrDireccion",

                                            },
                                            {
                                                caption: "Ciudad",
                                                dataField: "StrZona",
                                                lookup: {
                                                    dataSource: DevExpress.data.AspNet.createStore({
                                                        key: 'StrIdCiudad',
                                                        loadUrl: `${sessionStorage.getItem("RutaServicios")}api/Ciudades/ConsultarNew`,
                                                        onBeforeSend(method, ajaxOptions) {
                                                            ajaxOptions.headers = {
                                                                'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                                                            };
                                                        },
                                                    }),
                                                    valueExpr: 'StrIdCiudad',
                                                    displayExpr: 'StrDescripcion',
                                                }
                                            },
                                            {
                                                caption: "Bodega",
                                                dataField: "StrBodega",
                                                lookup: {
                                                    dataSource: DevExpress.data.AspNet.createStore({
                                                        key: 'IntIdBodega',
                                                        loadUrl: `${sessionStorage.getItem("RutaServicios")}api/Bodegas/ObtenerLista`,
                                                        onBeforeSend(method, ajaxOptions) {
                                                            ajaxOptions.headers = {
                                                                'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                                                            };
                                                        },
                                                    }),
                                                    valueExpr: 'IntIdBodega',
                                                    displayExpr: 'StrBodega',
                                                }
                                            }
                                        ],
                                    hoverStateEnabled: false,
                                    paging: { enabled: true, pageSize: 10 },
                                    filterRow: { visible: true },
                                    scrolling: { mode: 'virtual' },
                                    selection: { mode: 'single' },
                                    selectedRowKeys: [value],
                                    height: '100%',
                                    showBorders: true,
                                    onSelectionChanged(selectedItems) {

                                        const keys = selectedItems.selectedRowKeys;
                                        const hasSelection = keys.length;

                                        e.component.option('value', hasSelection ? keys[0] : null);
                                        e.component.close();
                                    },
                                });

                                dataGrid = $dataGrid.dxDataGrid('instance');

                                e.component.on('valueChanged', function (args) {
                                    dataGrid.selectRows(args.value, false);
                                    e.component.close();
                                    Datos_Citas_DependenciaNew = args.value;
                                });

                                return $dataGrid;
                            }
                        });
                    });
                }
            },
        }).dxValidator({
            validationGroup: ValidarCitasNew
        });

        //Dependencia
        $("#txtCitas_DependenciaNew").dxDropDownBox({
            label: "Dependencia",
            dropDownOptions: { width: 500 },
            tabIndex: codpermiso_Citas + 21,
            valueExpr: "IntIdVinculado",
            displayExpr: "StrNombre",
            placeholder: "",
            showClearButton: true,
            deferRendering: false,
            dataSource: "",
            onClosed: function (re) {
                var index = Number($("#txtCitas_DependenciaNew").dxDropDownBox("instance").option().tabIndex);
                envia_foco_al_siguiente_campo(index)
            },
            contentTemplate: function (e) {
                $dataGrid = $("<div>").dxDataGrid({
                    dataSource: e.component.option("dataSource"),
                    allowColumnResizing: true,
                    columns:
                        [
                            {
                                caption: "Codigo",
                                dataField: "IntIdVinculado",
                            },
                            {
                                caption: "Descripción",
                                dataField: "StrNombre",

                            },
                            {
                                caption: "Dirección",
                                dataField: "StrDireccion",

                            },
                            {
                                caption: "Ciudad",
                                dataField: "StrZona",

                            },
                            {
                                caption: "Bodega",
                                dataField: "StrBodega",
                            }
                        ],
                    hoverStateEnabled: true,
                    paging: { enabled: true, pageSize: 10 },
                    filterRow: { visible: true },
                    scrolling: { mode: 'virtual' },
                    selection: { mode: 'single' },
                    height: '100%',
                    showBorders: true,
                });

                return $dataGrid;
            }
        });

        //Oportunidad
        CargarListaLookupC("api/Oportunidades/ConsultarNew?valida_permiso=false", "txtCitas_OportunidadNew", "Oportunidades", "IdOportunidad", "Nombre", codpermiso_Citas);
        $("#txtCitas_OportunidadNew").dxLookup({
            label: "Oportunidad",
            value: '0',
            placeholder: "",
            tabIndex: codpermiso_Citas + 22,
            dropDownOptions: {
                hideOnOutsideClick: true,
                showTitle: true,
            },
            onClosed: function (re) {
                var index = Number($("#txtCitas_OportunidadNew").dxLookup("instance").option().tabIndex);
                envia_foco_al_siguiente_campo(index)
            },
            onValueChanged: function (data) {
                // Obtener valor campo
                Datos_Citas_OportunidadNew = data.value;

                // Validar si el campo está vacío
                if (Datos_Citas_OportunidadNew == undefined || Datos_Citas_OportunidadNew == '') {
                    // Agregar validación
                    $("#txtCitas_OportunidadNew").dxLookup({}).dxValidator({
                        validationGroup: ValidarCitasNew,
                        validationRules: [{
                            type: "required",
                            message: 'Oportunidad es requerido(a).'
                        }]
                    });

                    var lookupInstance = $("#txtCitas_OportunidadNew").dxValidator("instance");
                    lookupInstance.validate();
                }
            },
        }).dxValidator({
            validationGroup: ValidarCitasNew
        });

        //Actividad
        CargarListaLookupC("api/Actividades/ConsultarNew?valida_permiso=false", "txtCitas_ActividadNew", "Actividades", "StrIdActividad", "StrDescripcion", codpermiso_Citas);
        $("#txtCitas_ActividadNew").dxLookup({
            label: "Actividad",
            value: '0',
            placeholder: "",
            tabIndex: codpermiso_Citas + 23,
            dropDownOptions: {
                hideOnOutsideClick: true,
                showTitle: true,
            },
            onClosed: function (re) {
                var index = Number($("#txtCitas_ActividadNew").dxLookup("instance").option().tabIndex);
                envia_foco_al_siguiente_campo(index)
            },
            onValueChanged: function (data) {
                // Obtener valor campo
                Datos_Citas_ActividadNew = data.value;

                // Validar si el campo está vacío
                if (Datos_Citas_ActividadNew == undefined || Datos_Citas_ActividadNew == '') {
                    // Agregar validación
                    $("#txtCitas_ActividadNew").dxLookup({}).dxValidator({
                        validationGroup: ValidarCitasNew,
                        validationRules: [{
                            type: "required",
                            message: 'Actividad es requerido(a).'
                        }]
                    });

                    var lookupInstance = $("#txtCitas_ActividadNew").dxValidator("instance");
                    lookupInstance.validate();
                }
            },
        }).dxValidator({
            validationGroup: ValidarCitasNew
        });

        //CRM Parametro 3
        CargarListaLookupC("api/CrmParametro3/ConsultarNew?valida_permiso=false", "txtCitas_Parametro3CrmNew", "Parametro 3 Crm", "StrIdParametro", "StrDescripcion", codpermiso_Citas);
        $("#txtCitas_Parametro3CrmNew").dxLookup({
            label: (Valores_Defecto.StrCrmParametro3 == "" || Valores_Defecto.StrCrmParametro3 == null) ? "Parámetro 3" : Valores_Defecto.StrCrmParametro3,
            value: '0',
            placeholder: "",
            tabIndex: codpermiso_Citas + 24,
            dropDownOptions: {
                hideOnOutsideClick: true,
                showTitle: true,
            },
            onClosed: function (re) {
                var index = Number($("#txtCitas_Parametro3CrmNew").dxLookup("instance").option().tabIndex);
                envia_foco_al_siguiente_campo(index)
            },
            onValueChanged: function (data) {
                // Obtener valor campo
                Datos_Citas_Parametro3CrmNew = data.value;

                // Validar si el campo está vacío
                if (Datos_Citas_Parametro3CrmNew == undefined || Datos_Citas_Parametro3CrmNew == '') {
                    // Agregar validación
                    $("#txtCitas_Parametro3CrmNew").dxLookup({}).dxValidator({
                        validationGroup: ValidarCitasNew,
                        validationRules: [{
                            type: "required",
                            message: 'Parametro 3 CRM es requerido(a).'
                        }]
                    });

                    var lookupInstance = $("#txtCitas_Parametro3CrmNew").dxValidator("instance");
                    lookupInstance.validate();
                }
            },
        }).dxValidator({
            validationGroup: ValidarCitasNew
        });

        //Fecha Inicial
        $('#txtCitas_FechaINew').dxDateBox({
            label: "Fecha Inicio",
            tabIndex: codpermiso_Citas + 25,
            value: Datos_Citas_FechaINew,
            type: "date",
            displayFormat: "yyyy-MM-dd",
            onClosed: function (re) {
                var index = Number($("#txtCitas_FechaINew").dxDateBox("instance").option().tabIndex);
                envia_foco_al_siguiente_campo(index)
            },
            onValueChanged: function (data) {

                // Obtener valor campo
                Datos_Citas_FechaINew = data.value;

                // Validar si el campo está vacío
                if (Datos_Citas_FechaINew == null || Datos_Citas_FechaINew == '') {
                    // Agregar validación
                    $("#txtCitas_FechaINew").dxDateBox({}).dxValidator({
                        validationGroup: ValidarCitasNew,
                        validationRules: [{
                            type: "required",
                            message: 'Fecha Inicio es requerido(a).'
                        }]
                    });

                    var lookupInstance = $("#txtCitas_FechaINew").dxValidator("instance");
                    lookupInstance.validate();
                }
            },
        }).dxValidator({
            validationGroup: ValidarCitasNew
        });

        //Fecha Final
        $('#txtCitas_FechaFNew').dxDateBox({
            label: "Fecha Fin",
            tabIndex: codpermiso_Citas + 26,
            value: Datos_Citas_FechaFNew,
            type: "date",
            displayFormat: "yyyy-MM-dd",
            onClosed: function (re) {
                var index = Number($("#txtCitas_FechaFNew").dxDateBox("instance").option().tabIndex);
                envia_foco_al_siguiente_campo(index)
            },
            onValueChanged: function (data) {

                // Obtener valor campo
                Datos_Citas_FechaFNew = data.value;

                // Validar si el campo está vacío
                if (Datos_Citas_FechaFNew == null || Datos_Citas_FechaFNew == '') {
                    // Agregar validación
                    $("#txtCitas_FechaFNew").dxDateBox({}).dxValidator({
                        validationGroup: ValidarCitasNew,
                        validationRules: [{
                            type: "required",
                            message: 'Fecha Fin es requerido(a).'
                        }]
                    });

                    var lookupInstance = $("#txtCitas_FechaFNew").dxValidator("instance");
                    lookupInstance.validate();
                }
            },
        }).dxValidator({
            validationGroup: ValidarCitasNew
        });

        //Categorias
        CargarListaLookupC("api/AgendaEstados/ConsultarListas?area=" + Datos_Citas_Areas + "&tipo=1", "txtCitas_ClasificarNew", "Categoría", "IntCodigo", "StrNombre", codpermiso_Citas);
        $("#txtCitas_ClasificarNew").dxLookup({
            label: "Clasificación",
            value: 0,
            placeholder: "",
            tabIndex: codpermiso_Citas + 27,
            dropDownOptions: {
                hideOnOutsideClick: true,
                showTitle: true,
            },
            onClosed: function (re) {
                var index = Number($("#txtCitas_ClasificarNew").dxLookup("instance").option().tabIndex);
                envia_foco_al_siguiente_campo(index)
            },
            onValueChanged: function (data) {
                // Obtener valor campo
                Datos_Citas_ClasificarNew = data.value;

                // Validar si el campo está vacío
                if (Datos_Citas_ClasificarNew == undefined || Datos_Citas_ClasificarNew == '') {
                    // Agregar validación
                    $("#txtCitas_ClasificarNew").dxLookup({}).dxValidator({
                        validationGroup: ValidarCitasNew,
                        validationRules: [{
                            type: "required",
                            message: 'Clasificación es requerido(a).'
                        }]
                    });

                    var lookupInstance = $("#txtCitas_ClasificarNew").dxValidator("instance");
                    lookupInstance.validate();
                }
            },
            //fieldTemplate(item) {
            //    if (!item) {
            //        return '';
            //    } else {

            //        var color_c = data_estados.find(color => color.Tipo == 1 && color.Codigo == item.IntCodigo);
            //        var color_categoria = (color_c == undefined) ? ("gray") : (color_c.Color);

            //        return `<div class='d-inline-flex justify-content-center align-items-center'><div style='height: 10px; width: 10px; line-height: 20px; background-color: ${color_categoria};'></div><div style="padding-left: 5px;"> - ${item.StrNombre}</div>`;
            //    }
            //},
            itemTemplate: function (template) {

                var descripcion = template.StrNombre;
                var color_c = data_estados.find(color => color.Tipo == 1 && color.Codigo == template.IntCodigo);
                var color_categoria = (color_c == undefined) ? ("gray") : (color_c.Color);

                return $("<div class='custom-field d-inline-flex justify-content-center align-items-center'>")
                .append($("<div style='height: 20px; width: 20px; line-height: 20px; background-color:" + color_categoria + ";'></div>"))
                .append($('<div style="padding-left: 5px;"> - ' + descripcion + '</div>'));

            }
        }).dxValidator({
            validationGroup: ValidarCitasNew
        });

        //Estado
        CargarListaLookupC("api/AgendaEstados/ConsultarListas?area=" + Datos_Citas_Areas + "&tipo=2", "txtCitas_EstadoNew", "Estado", "IntCodigo", "StrNombre", codpermiso_Citas);
        $("#txtCitas_EstadoNew").dxLookup({
            label: "Estado",
            value: 0,
            placeholder: "",
            tabIndex: codpermiso_Citas + 28,
            dropDownOptions: {
                hideOnOutsideClick: true,
                showTitle: true,
            },
            onClosed: function (re) {
                var index = Number($("#txtCitas_EstadoNew").dxLookup("instance").option().tabIndex);
                envia_foco_al_siguiente_campo(index)
            },
            onValueChanged: function (data) {
                // Obtener valor campo
                Datos_Citas_EstadoNew = data.value;

                // Validar si el campo está vacío
                if (Datos_Citas_EstadoNew == undefined || Datos_Citas_EstadoNew == '') {
                    // Agregar validación
                    $("#txtCitas_EstadoNew").dxLookup({}).dxValidator({
                        validationGroup: ValidarCitasNew,
                        validationRules: [{
                            type: "required",
                            message: 'Estado es requerido(a).'
                        }]
                    });

                    var lookupInstance = $("#txtCitas_EstadoNew").dxValidator("instance");
                    lookupInstance.validate();
                }
            },
            //fieldTemplate(item) {
            //    if (!item) {
            //        return '';
            //    } else {

            //        var color_e = data_estados.find(color => color.Tipo == 2 && color.Codigo == item.IntCodigo);
            //        var color_estado = (color_e == undefined) ? ("gray") : (color_e.Color);

            //        return `<div class='d-inline-flex justify-content-center align-items-center'><div style='height: 10px; width: 10px; line-height: 20px; background-color: ${color_estado};'></div><div style="padding-left: 5px;"> - ${item.StrNombre}</div>`;
            //    }
            //},
            itemTemplate: function (template) {

                var descripcion = template.StrNombre;
                var color_e = data_estados.find(color => color.Tipo == 2 && color.Codigo == template.IntCodigo);
                var color_estado = (color_e == undefined) ? ("gray") : (color_e.Color);

                return $("<div class='custom-field d-inline-flex justify-content-center align-items-center'>")
                .append($("<div style='height: 20px; width: 20px; line-height: 20px; background-color:" + color_estado + ";'></div>"))
                .append($('<div style="padding-left: 5px;"> - ' + descripcion + '</div>'));

            }
        }).dxValidator({
            validationGroup: ValidarCitasNew
        });

        //Recurso
        CargarListaLookupC("api/Usuarios/ConsultarActivos?area=" + Datos_Citas_Areas, "txtCitas_RecursoNew", "Recursos", "StrIdUsuario", "StrNombre", codpermiso_Citas);
        $("#txtCitas_RecursoNew").dxLookup({
            label: "Recurso",
            value: Datos_Citas_RecursoNew,
            placeholder: "",
            tabIndex: codpermiso_Citas + 29,
            dropDownOptions: {
                hideOnOutsideClick: true,
                showTitle: true,
            },
            onClosed: function (re) {
                var index = Number($("#txtCitas_RecursoNew").dxLookup("instance").option().tabIndex);
                envia_foco_al_siguiente_campo(index)
            },
            onValueChanged: function (data) {
                // Obtener valor campo
                Datos_Citas_RecursoNew = data.value;

                // Validar si el campo está vacío
                if (Datos_Citas_RecursoNew == undefined || Datos_Citas_RecursoNew == '') {
                    // Agregar validación
                    $("#txtCitas_RecursoNew").dxLookup({}).dxValidator({
                        validationGroup: ValidarCitasNew,
                        validationRules: [{
                            type: "required",
                            message: 'Recurso es requerido(a).'
                        }]
                    });

                    var lookupInstance = $("#txtCitas_RecursoNew").dxValidator("instance");
                    lookupInstance.validate();
                }
            },
        }).dxValidator({
            validationGroup: ValidarCitasNew
        });

        if (!data.StrUsuario) {
            $("#txtCitas_RecursoNew").dxValidator("instance").reset();
        }

        //Todo el día
        $("#txtCitas_AllDayNew").dxCheckBox({
            value: (hora_inicio == "00:00" && hora_fin == "00:00") ? true : false,
            tabIndex: codpermiso_Citas + 30,
            text: 'Todo el día',
            onKeyDown: function (data) {
                if (data.key == "Enter") {
                    var index = Number($("#txtCitas_AllDayNew").dxCheckBox("instance").option().tabIndex);
                    envia_foco_al_siguiente_campo(index)
                }
            },
            onValueChanged: function (e) {
                Datos_Citas_AllDayNew = e.value;

                var index = Number($("#txtCitas_AllDayNew").dxCheckBox("instance").option().tabIndex);
                envia_foco_al_siguiente_campo(index)

                if (e.value) {
                    $("#New_HoraI").hide();
                    $("#New_HoraF").hide();

                    //Hora Inicio
                    $('#txtCitas_HoraINew').dxDateBox({
                        visible: false,
                        type: "time",
                    });

                    //Hora Final
                    $('#txtCitas_HoraFNew').dxDateBox({
                        visible: false,
                        type: "time",
                    });

                    //Fecha Final
                    $('#txtCitas_FechaFNew').dxDateBox({
                        value: new Date(Datos_Citas_FechaFNew).setDate(new Date(Datos_Citas_FechaFNew).getDate() + 1),
                        type: "date",
                    });

                } else {
                    $("#New_HoraI").show();
                    $("#New_HoraF").show();

                    //Hora Inicio
                    $('#txtCitas_HoraINew').dxDateBox({
                        visible: true,
                        value: Datos_Citas_HoraINew,
                        type: "time",
                        displayFormat: "HH:mm a",
                    });

                    //Hora Final
                    $('#txtCitas_HoraFNew').dxDateBox({
                        visible: true,
                        value: Datos_Citas_HoraFNew,
                        type: "time",
                        displayFormat: "HH:mm a",
                    });

                    //Fecha Final
                    $('#txtCitas_FechaFNew').dxDateBox({
                        value: Datos_Citas_FechaINew,
                        type: "date",
                    });
                }
            }
        });

        //Recordar
        $("#txtCitas_RecordarNew").dxCheckBox({
            value: false,
            tabIndex: codpermiso_Citas + 31,
            text: 'Recordar',
            onKeyDown: function (data) {
                if (data.key == "Enter") {
                    if (Datos_Citas_AllDayNew) {
                        var index = Number(codpermiso_Citas + 33);
                        envia_foco_al_siguiente_campo(index)
                    } else {
                        var index = Number($("#txtCitas_RecordarNew").dxCheckBox("instance").option().tabIndex);
                        envia_foco_al_siguiente_campo(index)
                    }
                }
            },
            onValueChanged: function (e) {
                Datos_Citas_RecordarNew = e.value;

                if (Datos_Citas_AllDayNew) {
                    var index = Number(codpermiso_Citas + 33);
                    envia_foco_al_siguiente_campo(index)
                } else {
                    var index = Number($("#txtCitas_RecordarNew").dxCheckBox("instance").option().tabIndex);
                    envia_foco_al_siguiente_campo(index)
                }

            }
        });

        //Validacion para ocultar los campos de hora
        if ((hora_inicio == "00:00" && hora_fin == "00:00") || data.BitTodoDia == true) {

            $("#New_HoraI").hide();
            $("#New_HoraF").hide();

            //Fecha Final
            $('#txtCitas_FechaFNew').dxDateBox({
                value: new Date(Datos_Citas_FechaINew).setDate(new Date(Datos_Citas_FechaINew).getDate() + 1),
                type: "date",
            });
        } else {
            $("#New_HoraI").show();
            $("#New_HoraF").show();

            //Fecha Final
            $('#txtCitas_FechaFNew').dxDateBox({
                value: Datos_Citas_FechaINew,
                type: "date",
            });
        }

        //Hora inicial
        $('#txtCitas_HoraINew').dxDateBox({
            label: "Hora Inicio",
            tabIndex: (hora_inicio == "00:00" && hora_fin == "00:00") ? -1 : (codpermiso_Citas + 32),
            visible: (hora_inicio == "00:00" && hora_fin == "00:00") ? false : true,
            value: new Date(
                Datos_Citas_HoraINew.getFullYear(),
                Datos_Citas_HoraINew.getMonth(),
                Datos_Citas_HoraINew.getDate(),
                Datos_Citas_HoraINew.getHours(),
                Datos_Citas_HoraINew.getMinutes()
            ),
            interval: 15,
            min: new Date(Datos_Citas_HoraINew.getFullYear(), Datos_Citas_HoraINew.getMonth(), Datos_Citas_HoraINew.getDate(), obtenerDate(data_area.DatHoraInicio, 4), obtenerDate(data_area.DatHoraInicio, 5)),
            max: new Date(Datos_Citas_HoraINew.getFullYear(), Datos_Citas_HoraINew.getMonth(), Datos_Citas_HoraINew.getDate(), obtenerDate(data_area.DatHoraFinal, 4), obtenerDate(data_area.DatHoraFinal, 5)),
            type: 'time',
            displayFormat: "HH:mm a",
            onClosed: function (re) {
                var index = Number($("#txtCitas_HoraINew").dxDateBox("instance").option().tabIndex);
                envia_foco_al_siguiente_campo(index)
            },
            onValueChanged: function (e) {
                // Obtener valor campo
                Datos_Citas_HoraINew = e.value;

                // Validar si el campo está vacío
                if (Datos_Citas_HoraINew == undefined || Datos_Citas_HoraINew == '') {
                    // Agregar validación
                    $("#txtCitas_HoraINew").dxDateBox({}).dxValidator({
                        validationGroup: ValidarCitasNew,
                        validationRules: [{
                            type: "required",
                            message: 'Hora Inicial es requerido(a).'
                        }]
                    });

                    var lookupInstance = $("#txtCitas_HoraINew").dxValidator("instance");
                    lookupInstance.validate();
                }
            }
        }).dxValidator({
            validationGroup: ValidarCitasNew
        });

        //Hora Final
        $('#txtCitas_HoraFNew').dxDateBox({
            label: "Hora Fin",
            tabIndex: (hora_inicio == "00:00" && hora_fin == "00:00") ? -1 : (codpermiso_Citas + 33),
            visible: (hora_inicio == "00:00" && hora_fin == "00:00") ? false : true,
            value: new Date(
                Datos_Citas_HoraFNew.getFullYear(),
                Datos_Citas_HoraFNew.getMonth(),
                Datos_Citas_HoraFNew.getDate(),
                Datos_Citas_HoraFNew.getHours(),
                Datos_Citas_HoraFNew.getMinutes()
            ),
            interval: 15,
            min: new Date(Datos_Citas_HoraFNew.getFullYear(), Datos_Citas_HoraFNew.getMonth(), Datos_Citas_HoraFNew.getDate(), obtenerDate(data_area.DatHoraInicio, 4), obtenerDate(data_area.DatHoraInicio, 5)),
            max: new Date(Datos_Citas_HoraFNew.getFullYear(), Datos_Citas_HoraFNew.getMonth(), Datos_Citas_HoraFNew.getDate(), obtenerDate(data_area.DatHoraFinal, 4), obtenerDate(data_area.DatHoraFinal, 5)),
            type: "time",
            displayFormat: "HH:mm a",
            onClosed: function (re) {
                var index = Number($("#txtCitas_HoraFNew").dxDateBox("instance").option().tabIndex);
                envia_foco_al_siguiente_campo(index);
            },
            onValueChanged: function (e) {
                // Obtener valor campo
                Datos_Citas_HoraFNew = e.value;

                // Validar si el campo está vacío
                if (Datos_Citas_HoraFNew == undefined || Datos_Citas_HoraFNew == '') {
                    // Agregar validación
                    $("#txtCitas_HoraFNew").dxDateBox({}).dxValidator({
                        validationGroup: ValidarCitasNew,
                        validationRules: [{
                            type: "required",
                            message: 'Hora Final es requerido(a).'
                        }]
                    });

                    var lookupInstance = $("#txtCitas_HoraFNew").dxValidator("instance");
                    lookupInstance.validate();
                }
            }
        }).dxValidator({
            validationGroup: ValidarCitasNew
        });

        //Observaciones
        $('#txtCitas_ObservacionesNew').dxTextArea({
            label: "Observaciones",
            tabIndex: (hora_inicio == "00:00" && hora_fin == "00:00") ? (codpermiso_Citas + 32) : (codpermiso_Citas + 34),
            value: '',
            height: 80,
            onValueChanged: function (e) {
                // Obtener valor campo
                Datos_Citas_ObservacionesNew = e.value;
            },
            onFocusIn: function (e) {
                $("#txtCitas_ObservacionesNew").dxTextArea({ tabIndex: null });
            },
            onFocusOut: function (e) {
                $("#txtCitas_ObservacionesNew").dxTextArea({ tabIndex: (hora_inicio == "00:00" && hora_fin == "00:00") ? (codpermiso_Citas + 32) : (codpermiso_Citas + 34) });
            }
        });

        setTimeout(function () { $('#txtCitas_TerceroNew').dxLookup('instance').focus() }, 500);
    }

    $('#popup_citas_act').dxScrollView({
        width: '100%',
        height: '100%',
        showScrollbar: 'onScroll',
        direction: 'vertical',
    });

    var popup_form_act = $('#popup_citas_act').dxPopup({
        width: function () {
            let width = $(window).width() * 0.8;
            return width > 800 ? 800 : width;
        },
        height: 500,
        container: '.content-wrapper',
        showTitle: false,
        title: 'Actualizar Cita',
        visible: false,
        dragEnabled: false,
        hideOnOutsideClick: false,
        showCloseButton: false,
    }).dxPopup('instance');

    function limpiarActForm() {

        //$("#txtCitas_TerceroAct").dxValidator("instance").reset();
        $('#txtCitas_TerceroAct').dxLookup({}).dxValidator({ validationRules: [] });
        $('#txtCitas_DependenciaAct').dxDropDownBox({}).dxValidator({ validationRules: [] });
        $('#txtCitas_OportunidadAct').dxLookup({}).dxValidator({ validationRules: [] });
        $('#txtCitas_ActividadAct').dxLookup({}).dxValidator({ validationRules: [] });
        $('#txtCitas_Parametro3CrmAct').dxLookup({}).dxValidator({ validationRules: [] });
        $('#txtCitas_FechaIAct').dxDateBox({}).dxValidator({ validationRules: [] });
        $('#txtCitas_FechaFAct').dxDateBox({}).dxValidator({ validationRules: [] });
        $('#txtCitas_ClasificarAct').dxLookup({}).dxValidator({ validationRules: [] });
        $('#txtCitas_EstadoAct').dxLookup({}).dxValidator({ validationRules: [] });
        $('#txtCitas_RecursoAct').dxLookup({}).dxValidator({ validationRules: [] });
        $('#txtCitas_HoraIAct').dxDateBox({}).dxValidator({ validationRules: [] });
        $('#txtCitas_HoraFAct').dxDateBox({}).dxValidator({ validationRules: [] });
        $('#txtCitas_ObservacionesAct').dxTextArea({}).dxValidator({ validationRules: [] });

    }

    function AbrirFormAct(data) {

        Datos_Citas_TerceroAct = data.StrTercero;
        Datos_Citas_DependenciaAct = data.StrVinculado;
        Datos_Citas_OportunidadAct = data.Oportunidad;
        Datos_Citas_ActividadAct = data.StrActividad;
        Datos_Citas_Parametro3CrmAct = data.StrParametro1;
        Datos_Citas_FechaIAct = data.DatInicio;
        Datos_Citas_FechaFAct = data.DatFinal;
        Datos_Citas_ClasificarAct = data.IntClasificacion;
        Datos_Citas_EstadoAct = data.IntEstado;
        Datos_Citas_RecursoAct = data.StrUsuario;
        Datos_Citas_AllDayAct = data.BitTodoDia;
        Datos_Citas_RecordarAct = data.BitRecordar;
        Datos_Citas_HoraIAct = new Date(data.DatInicio);
        Datos_Citas_HoraFAct = new Date(data.DatFinal);
        Datos_Citas_ObservacionesAct = data.StrObservaciones;

        popup_form_act.show();

        hora_inicio = obtenerHora(data.DatInicio, false);
        hora_fin = obtenerHora(data.DatFinal, false);

        $("#BotonCerrarCitaAct").dxButton({
            icon: "close",
            type: "normal",
            onClick: function (resp) {
                limpiarActForm();
                popup_form_act.hide();
            }
        });

        // Botón Actualizar
        $("#BtnGuardarCitasAct").dxButton({
            icon: "save",
            text: "Guardar",
            type: "success",
            validationGroup: ValidarCitasNew,
            onClick: function (e) {

                if (Datos_Citas_TerceroAct == undefined || Datos_Citas_TerceroNew == '') {
                    // Agregar validación
                    $("#txtCitas_TerceroAct").dxLookup({}).dxValidator({
                        validationGroup: ValidarCitasNew,
                        validationRules: [{
                            type: "required",
                            message: 'Tercero es requerido(a).'
                        }]
                    });

                    var lookupInstance = $("#txtCitas_TerceroAct").dxValidator("instance");
                    lookupInstance.validate();
                }

                var result = e.validationGroup.validate();
                if (result.isValid) {
                    GuardarCita(false, data.IdCita);
                }
            }
        });

        // Botón Cancelar
        $(".BtnCancelarCitas").dxButton({
            icon: "close",
            text: "Cancelar",
            type: "normal",
            onClick: function (e) {
                limpiarActForm();
                popup_form_act.hide();
            }
        });

        //Tercero
        CargarListaLookupC("api/Terceros/Obtener", "txtCitas_TerceroAct", "Terceros", "StrIdTercero", "StrNombre", codpermiso_Citas);
        $("#txtCitas_TerceroAct").dxLookup({
            label: "Tercero",
            value: data.StrTercero,
            placeholder: "",
            tabIndex: codpermiso_Citas + 60,
            dropDownOptions: {
                hideOnOutsideClick: true,
                showTitle: true,
            },
            onClosed: function (re) {
                var index = Number($("#txtCitas_TerceroAct").dxLookup("instance").option().tabIndex);
                envia_foco_al_siguiente_campo(index)
            },
            onValueChanged: function (res) {
                // Obtener valor campo
                Datos_Citas_TerceroAct = res.value;

                // Validar si el campo está vacío
                if (Datos_Citas_TerceroAct == undefined || Datos_Citas_TerceroAct == '') {
                    // Agregar validación
                    $("#txtCitas_TerceroAct").dxLookup({}).dxValidator({
                        validationGroup: ValidarCitasNew,
                        validationRules: [{
                            type: "required",
                            message: 'Tercero es requerido(a).'
                        }]
                    });

                    var lookupInstance = $("#txtCitas_TerceroAct").dxValidator("instance");
                    lookupInstance.validate();

                    $("#txtCitas_DependenciaAct").dxDropDownBox({
                        valueExpr: "IntIdVinculado",
                        displayExpr: "StrNombre",
                        placeholder: "",
                        showClearButton: true,
                        deferRendering: false,
                        dataSource: "",
                        contentTemplate: function (e) {
                            $dataGrid = $("<div>").dxDataGrid({
                                dataSource: e.component.option("dataSource"),
                                allowColumnResizing: true,
                                columns:
                                    [
                                        {
                                            caption: "Codigo",
                                            dataField: "IntIdVinculado",
                                        },
                                        {
                                            caption: "Descripción",
                                            dataField: "StrNombre",

                                        },
                                        {
                                            caption: "Dirección",
                                            dataField: "StrDireccion",

                                        },
                                        {
                                            caption: "Ciudad",
                                            dataField: "StrZona",
                                        },
                                        {
                                            caption: "Bodega",
                                            dataField: "StrBodega",
                                        }
                                    ],
                                hoverStateEnabled: true,
                                paging: { enabled: true, pageSize: 10 },
                                filterRow: { visible: true },
                                scrolling: { mode: 'virtual' },
                                selection: { mode: 'single' },
                                height: '100%',
                                showBorders: true,
                            });

                            return $dataGrid;
                        }
                    });
                } else {
                    imagen_de_carga = false;
                    SrvVinculados.ObtenerPorTercero(Datos_Citas_TerceroAct).then(function (resp) {
                        imagen_de_carga = true;

                        var DependenciasTercero = function () {
                            return new DevExpress.data.CustomStore({
                                loadMode: "raw",
                                key: "IntIdVinculado",
                                load: function () {
                                    return JSON.parse(JSON.stringify(resp.Datos));
                                }
                            });
                        };

                        $("#txtCitas_DependenciaAct").dxDropDownBox({
                            value: '0',
                            valueExpr: "IntIdVinculado",
                            displayExpr: "StrNombre",
                            placeholder: "",
                            showClearButton: false,
                            deferRendering: false,
                            dataSource: DependenciasTercero(),
                            contentTemplate: function (e) {
                                var value = e.component.option("value");
                                $dataGrid = $("<div>").dxDataGrid({
                                    dataSource: e.component.option("dataSource"),
                                    allowColumnResizing: true,
                                    columns:
                                        [
                                            {
                                                caption: "Codigo",
                                                dataField: "IntIdVinculado",
                                            },
                                            {
                                                caption: "Descripción",
                                                dataField: "StrNombre",

                                            },
                                            {
                                                caption: "Dirección",
                                                dataField: "StrDireccion",

                                            },
                                            {
                                                caption: "Ciudad",
                                                dataField: "StrZona",
                                                lookup: {
                                                    dataSource: DevExpress.data.AspNet.createStore({
                                                        key: 'StrIdCiudad',
                                                        loadUrl: `${sessionStorage.getItem("RutaServicios")}api/Ciudades/ConsultarNew`,
                                                        onBeforeSend(method, ajaxOptions) {
                                                            ajaxOptions.headers = {
                                                                'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                                                            };
                                                        },
                                                    }),
                                                    valueExpr: 'StrIdCiudad',
                                                    displayExpr: 'StrDescripcion',
                                                }
                                            },
                                            {
                                                caption: "Bodega",
                                                dataField: "StrBodega",
                                                lookup: {
                                                    dataSource: DevExpress.data.AspNet.createStore({
                                                        key: 'IntIdBodega',
                                                        loadUrl: `${sessionStorage.getItem("RutaServicios")}api/Bodegas/ObtenerLista`,
                                                        onBeforeSend(method, ajaxOptions) {
                                                            ajaxOptions.headers = {
                                                                'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                                                            };
                                                        },
                                                    }),
                                                    valueExpr: 'IntIdBodega',
                                                    displayExpr: 'StrBodega',
                                                }
                                            }
                                        ],
                                    hoverStateEnabled: false,
                                    paging: { enabled: true, pageSize: 10 },
                                    filterRow: { visible: true },
                                    scrolling: { mode: 'virtual' },
                                    selection: { mode: 'single' },
                                    selectedRowKeys: [value],
                                    height: '100%',
                                    showBorders: true,
                                    onSelectionChanged(selectedItems) {

                                        const keys = selectedItems.selectedRowKeys;
                                        const hasSelection = keys.length;

                                        e.component.option('value', hasSelection ? keys[0] : null);
                                        e.component.close();
                                    },
                                });

                                dataGrid = $dataGrid.dxDataGrid('instance');

                                e.component.on('valueChanged', function (args) {
                                    dataGrid.selectRows(args.value, false);
                                    e.component.close();
                                    Datos_Citas_DependenciaAct = args.value;
                                });

                                return $dataGrid;
                            }
                        });
                    });
                }
            },
        }).dxValidator({
            validationGroup: ValidarCitasNew
        });

        //Dependencia
        imagen_de_carga = false;
        SrvVinculados.ObtenerPorTercero(data.StrTercero).then(function (resp) {
            imagen_de_carga = true;
            var DependenciasTercero = function () {
                return new DevExpress.data.CustomStore({
                    loadMode: "raw",
                    key: "IntIdVinculado",
                    load: function () {
                        return JSON.parse(JSON.stringify(resp.Datos));
                    }
                });
            };

            $("#txtCitas_DependenciaAct").dxDropDownBox({
                label: "Dependencia",
                dropDownOptions: { width: 500 },
                tabIndex: codpermiso_Citas + 61,
                value: data.StrVinculado,
                valueExpr: "IntIdVinculado",
                displayExpr: "StrNombre",
                placeholder: "",
                showClearButton: false,
                deferRendering: false,
                dataSource: DependenciasTercero(),
                onClosed: function (re) {
                    var index = Number($("#txtCitas_DependenciaAct").dxDropDownBox("instance").option().tabIndex);
                    envia_foco_al_siguiente_campo(index)
                },
                contentTemplate: function (e) {
                    var value = e.component.option("value");
                    $dataGrid = $("<div>").dxDataGrid({
                        dataSource: e.component.option("dataSource"),
                        allowColumnResizing: true,
                        columns:
                            [
                                {
                                    caption: "Codigo",
                                    dataField: "IntIdVinculado",
                                },
                                {
                                    caption: "Descripción",
                                    dataField: "StrNombre",

                                },
                                {
                                    caption: "Dirección",
                                    dataField: "StrDireccion",

                                },
                                {
                                    caption: "Ciudad",
                                    dataField: "StrZona",
                                    lookup: {
                                        dataSource: DevExpress.data.AspNet.createStore({
                                            key: 'StrIdCiudad',
                                            loadUrl: `${sessionStorage.getItem("RutaServicios")}api/Ciudades/ConsultarNew`,
                                            onBeforeSend(method, ajaxOptions) {
                                                ajaxOptions.headers = {
                                                    'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                                                };
                                            },
                                        }),
                                        valueExpr: 'StrIdCiudad',
                                        displayExpr: 'StrDescripcion',
                                    }
                                },
                                {
                                    caption: "Bodega",
                                    dataField: "StrBodega",
                                    lookup: {
                                        dataSource: DevExpress.data.AspNet.createStore({
                                            key: 'IntIdBodega',
                                            loadUrl: `${sessionStorage.getItem("RutaServicios")}api/Bodegas/ObtenerLista`,
                                            onBeforeSend(method, ajaxOptions) {
                                                ajaxOptions.headers = {
                                                    'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                                                };
                                            },
                                        }),
                                        valueExpr: 'IntIdBodega',
                                        displayExpr: 'StrBodega',
                                    }
                                }
                            ],
                        hoverStateEnabled: false,
                        paging: { enabled: true, pageSize: 10 },
                        filterRow: { visible: true },
                        scrolling: { mode: 'virtual' },
                        selection: { mode: 'single' },
                        selectedRowKeys: [value],
                        height: '100%',
                        showBorders: true,
                        onSelectionChanged(selectedItems) {

                            const keys = selectedItems.selectedRowKeys;
                            const hasSelection = keys.length;

                            e.component.option('value', hasSelection ? keys[0] : null);
                            e.component.close();
                        },
                    });

                    dataGrid = $dataGrid.dxDataGrid('instance');

                    e.component.on('valueChanged', function (args) {
                        dataGrid.selectRows(args.value, false);
                        e.component.close();
                        Datos_Citas_DependenciaAct = args.value;
                    });

                    return $dataGrid;
                }
            });
        });

        //Oportunidad
        CargarListaLookupC("api/Oportunidades/ConsultarNew?valida_permiso=false", "txtCitas_OportunidadAct", "Oportunidades", "IdOportunidad", "Nombre", codpermiso_Citas);
        $("#txtCitas_OportunidadAct").dxLookup({
            label: "Oportunidad",
            value: data.Oportunidad,
            placeholder: "",
            tabIndex: codpermiso_Citas + 62,
            dropDownOptions: {
                hideOnOutsideClick: true,
                showTitle: true,
            },
            onClosed: function (re) {
                var index = Number($("#txtCitas_OportunidadAct").dxLookup("instance").option().tabIndex);
                envia_foco_al_siguiente_campo(index)
            },
            onValueChanged: function (e) {
                // Obtener valor campo
                Datos_Citas_OportunidadAct = e.value;

                // Validar si el campo está vacío
                if (Datos_Citas_OportunidadAct == undefined || Datos_Citas_OportunidadAct == '') {
                    // Agregar validación
                    $("#txtCitas_OportunidadAct").dxLookup({}).dxValidator({
                        validationGroup: ValidarCitasNew,
                        validationRules: [{
                            type: "required",
                            message: 'Oportunidad es requerido(a).'
                        }]
                    });

                    var lookupInstance = $("#txtCitas_OportunidadAct").dxValidator("instance");
                    lookupInstance.validate();
                }
            },
        }).dxValidator({
            validationGroup: ValidarCitasNew
        });

        //Actividad
        CargarListaLookupC("api/Actividades/ConsultarNew?valida_permiso=false", "txtCitas_ActividadAct", "Actividades", "StrIdActividad", "StrDescripcion", codpermiso_Citas);
        $("#txtCitas_ActividadAct").dxLookup({
            label: "Actividad",
            value: data.StrActividad,
            placeholder: "",
            tabIndex: codpermiso_Citas + 63,
            dropDownOptions: {
                hideOnOutsideClick: true,
                showTitle: true,
            },
            onClosed: function (re) {
                var index = Number($("#txtCitas_ActividadAct").dxLookup("instance").option().tabIndex);
                envia_foco_al_siguiente_campo(index)
            },
            onValueChanged: function (e) {
                // Obtener valor campo
                Datos_Citas_ActividadAct = e.value;

                // Validar si el campo está vacío
                if (Datos_Citas_ActividadAct == undefined || Datos_Citas_ActividadAct == '') {
                    // Agregar validación
                    $("#txtCitas_ActividadAct").dxLookup({}).dxValidator({
                        validationGroup: ValidarCitasNew,
                        validationRules: [{
                            type: "required",
                            message: 'Actividad es requerido(a).'
                        }]
                    });

                    var lookupInstance = $("#txtCitas_ActividadAct").dxValidator("instance");
                    lookupInstance.validate();
                }
            },
        }).dxValidator({
            validationGroup: ValidarCitasNew
        });

        //CRM Parametro 3
        CargarListaLookupC("api/CrmParametro3/ConsultarNew?valida_permiso=false", "txtCitas_Parametro3CrmAct", "Parametro 3 Crm", "StrIdParametro", "StrDescripcion", codpermiso_Citas);
        $("#txtCitas_Parametro3CrmAct").dxLookup({
            label: (Valores_Defecto.StrCrmParametro3 == "" || Valores_Defecto.StrCrmParametro3 == null) ? "Parámetro 3" : Valores_Defecto.StrCrmParametro3,
            value: data.StrParametro1,
            placeholder: "",
            tabIndex: codpermiso_Citas + 64,
            dropDownOptions: {
                hideOnOutsideClick: true,
                showTitle: true,
            },
            onClosed: function (re) {
                var index = Number($("#txtCitas_Parametro3CrmAct").dxLookup("instance").option().tabIndex);
                envia_foco_al_siguiente_campo(index)
            },
            onValueChanged: function (e) {
                // Obtener valor campo
                Datos_Citas_Parametro3CrmAct = e.value;

                // Validar si el campo está vacío
                if (Datos_Citas_Parametro3CrmAct == undefined || Datos_Citas_Parametro3CrmAct == '') {
                    // Agregar validación
                    $("#txtCitas_Parametro3CrmAct").dxLookup({}).dxValidator({
                        validationGroup: ValidarCitasNew,
                        validationRules: [{
                            type: "required",
                            message: 'Parametro 3 CRM es requerido(a).'
                        }]
                    });

                    var lookupInstance = $("#txtCitas_Parametro3CrmAct").dxValidator("instance");
                    lookupInstance.validate();
                }
            },
        }).dxValidator({
            validationGroup: ValidarCitasNew
        });

        //Fecha Inicial
        $('#txtCitas_FechaIAct').dxDateBox({
            label: "Fecha Inicio",
            tabIndex: codpermiso_Citas + 65,
            value: Datos_Citas_FechaIAct,
            type: "date",
            displayFormat: "yyyy-MM-dd",
            onClosed: function (re) {
                var index = Number($("#txtCitas_FechaIAct").dxDateBox("instance").option().tabIndex);
                envia_foco_al_siguiente_campo(index)
            },
            onValueChanged: function (e) {

                // Obtener valor campo
                Datos_Citas_FechaIAct = e.value;

                // Validar si el campo está vacío
                if (Datos_Citas_FechaIAct == null || Datos_Citas_FechaIAct == '') {
                    // Agregar validación
                    $("#txtCitas_FechaIAct").dxDateBox({}).dxValidator({
                        validationGroup: ValidarCitasNew,
                        validationRules: [{
                            type: "required",
                            message: 'Fecha Inicio es requerido(a).'
                        }]
                    });

                    var lookupInstance = $("#txtCitas_FechaIAct").dxValidator("instance");
                    lookupInstance.validate();
                }
            },
        }).dxValidator({
            validationGroup: ValidarCitasNew
        });

        //Fecha Final
        $('#txtCitas_FechaFAct').dxDateBox({
            label: "Fecha Fin",
            tabIndex: codpermiso_Citas + 66,
            value: Datos_Citas_FechaFAct,
            type: "date",
            displayFormat: "yyyy-MM-dd",
            onClosed: function (re) {
                var index = Number($("#txtCitas_FechaFAct").dxDateBox("instance").option().tabIndex);
                envia_foco_al_siguiente_campo(index)
            },
            onValueChanged: function (e) {

                // Obtener valor campo
                Datos_Citas_FechaFAct = e.value;

                // Validar si el campo está vacío
                if (Datos_Citas_FechaFAct == null || Datos_Citas_FechaFAct == '') {
                    // Agregar validación
                    $("#txtCitas_FechaFAct").dxDateBox({}).dxValidator({
                        validationGroup: ValidarCitasNew,
                        validationRules: [{
                            type: "required",
                            message: 'Fecha Fin es requerido(a).'
                        }]
                    });

                    var lookupInstance = $("#txtCitas_FechaFAct").dxValidator("instance");
                    lookupInstance.validate();
                }
            },
        }).dxValidator({
            validationGroup: ValidarCitasNew
        });

        //Categorias
        CargarListaLookupC("api/AgendaEstados/ConsultarListas?area=" + Datos_Citas_Areas + "&tipo=1", "txtCitas_ClasificarAct", "Categorías", "IntCodigo", "StrNombre", codpermiso_Citas);
        $("#txtCitas_ClasificarAct").dxLookup({
            label: "Clasificación",
            value: data.IntClasificacion,
            placeholder: "",
            tabIndex: codpermiso_Citas + 67,
            dropDownOptions: {
                hideOnOutsideClick: true,
                showTitle: true,
            },
            onClosed: function (re) {
                var index = Number($("#txtCitas_ClasificarAct").dxLookup("instance").option().tabIndex);
                envia_foco_al_siguiente_campo(index)
            },      
            onValueChanged: function (e) {
                // Obtener valor campo
                Datos_Citas_ClasificarAct = e.value;

                // Validar si el campo está vacío
                if (Datos_Citas_ClasificarAct == undefined || Datos_Citas_ClasificarAct == '') {
                    // Agregar validación
                    $("#txtCitas_ClasificarAct").dxLookup({}).dxValidator({
                        validationGroup: ValidarCitasNew,
                        validationRules: [{
                            type: "required",
                            message: 'Clasificación es requerido(a).'
                        }]
                    });

                    var lookupInstance = $("#txtCitas_ClasificarAct").dxValidator("instance");
                    lookupInstance.validate();
                }
            },
            itemTemplate: function (template) {

                var descripcion = template.StrNombre;
                var color_c = data_estados.find(color => color.Tipo == 1 && color.Codigo == template.IntCodigo);
                var color_categoria = (color_c == undefined) ? ("gray") : (color_c.Color);

                return $("<div class='custom-field d-inline-flex justify-content-center align-items-center'>")
                .append($("<div style='height: 20px; width: 20px; line-height: 20px; background-color:" + color_categoria + ";'></div>"))
                .append($('<div style="padding-left: 5px;"> - ' + descripcion + '</div>'));

            }
        }).dxValidator({
            validationGroup: ValidarCitasNew
        });

        //Estado
        CargarListaLookupC("api/AgendaEstados/ConsultarListas?area=" + Datos_Citas_Areas + "&tipo=2", "txtCitas_EstadoAct", "Estados", "IntCodigo", "StrNombre", codpermiso_Citas);
        $("#txtCitas_EstadoAct").dxLookup({
            label: "Estado",
            value: data.IntEstado,
            placeholder: "",
            tabIndex: codpermiso_Citas + 68,
            dropDownOptions: {
                hideOnOutsideClick: true,
                showTitle: true,
            },
            onClosed: function (re) {
                var index = Number($("#txtCitas_EstadoAct").dxLookup("instance").option().tabIndex);
                envia_foco_al_siguiente_campo(index)
            },
            onValueChanged: function (e) {
                // Obtener valor campo
                Datos_Citas_EstadoAct = e.value;

                // Validar si el campo está vacío
                if (Datos_Citas_EstadoAct == undefined || Datos_Citas_EstadoAct == '') {
                    // Agregar validación
                    $("#txtCitas_EstadoAct").dxLookup({}).dxValidator({
                        validationGroup: ValidarCitasNew,
                        validationRules: [{
                            type: "required",
                            message: 'Estado es requerido(a).'
                        }]
                    });

                    var lookupInstance = $("#txtCitas_EstadoAct").dxValidator("instance");
                    lookupInstance.validate();
                }
            },
            itemTemplate: function (template) {

                var descripcion = template.StrNombre;
                var color_e = data_estados.find(color => color.Tipo == 2 && color.Codigo == template.IntCodigo);
                var color_estado = (color_e == undefined) ? ("gray") : (color_e.Color);

                return $("<div class='custom-field d-inline-flex justify-content-center align-items-center'>")
                .append($("<div style='height: 20px; width: 20px; line-height: 20px; background-color:" + color_estado + ";'></div>"))
                .append($('<div style="padding-left: 5px;"> - ' + descripcion + '</div>'));

            }
        }).dxValidator({
            validationGroup: ValidarCitasNew
        });

        //Recurso
        CargarListaLookupC("api/Usuarios/ConsultarActivos?area=" + Datos_Citas_Areas, "txtCitas_RecursoAct", "Recursos", "StrIdUsuario", "StrNombre", codpermiso_Citas);
        $("#txtCitas_RecursoAct").dxLookup({
            label: "Recurso",
            value: data.StrUsuario.toString(),
            placeholder: "",
            tabIndex: codpermiso_Citas + 69,
            dropDownOptions: {
                hideOnOutsideClick: true,
                showTitle: true,
            },
            //valueExpr: 'StrIdUsuario',
            //displayExpr: 'StrNombre',
            //dataSource: DevExpress.data.AspNet.createStore({
            //    key: 'StrIdUsuario',
            //    loadUrl: sessionStorage.getItem("RutaServicios") + '/api/Usuarios/ConsultarActivos',
            //    onBeforeSend: function (method, ajaxOptions) {

            //        ajaxOptions.data.filter = "['StrArea','" + Datos_Citas_Areas + "']";

            //        ajaxOptions.headers = {
            //            'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
            //        };
            //    }
            //}),
            onClosed: function (re) {
                var index = Number($("#txtCitas_RecursoAct").dxLookup("instance").option().tabIndex);
                envia_foco_al_siguiente_campo(index)
            },
            onValueChanged: function (e) {
                // Obtener valor campo
                Datos_Citas_RecursoAct = e.value;

                // Validar si el campo está vacío
                if (Datos_Citas_RecursoAct == undefined || Datos_Citas_RecursoAct == '') {
                    // Agregar validación
                    $("#txtCitas_RecursoAct").dxLookup({}).dxValidator({
                        validationGroup: ValidarCitasNew,
                        validationRules: [{
                            type: "required",
                            message: 'Recurso es requerido(a).'
                        }]
                    });

                    var lookupInstance = $("#txtCitas_RecursoAct").dxValidator("instance");
                    lookupInstance.validate();
                }
            },
        }).dxValidator({
            validationGroup: ValidarCitasNew
        });

        //Todo el día
        $("#txtCitas_AllDayAct").dxCheckBox({
            value: data.BitTodoDia,
            tabIndex: codpermiso_Citas + 70,
            text: 'Todo el día',
            onKeyDown: function (data) {
                if (data.key == "Enter") {
                    var index = Number($("#txtCitas_AllDayAct").dxCheckBox("instance").option().tabIndex);
                    envia_foco_al_siguiente_campo(index)
                }
            },
            onValueChanged: function (e) {
                Datos_Citas_AllDayAct = e.value;

                var index = Number($("#txtCitas_AllDayAct").dxCheckBox("instance").option().tabIndex);
                envia_foco_al_siguiente_campo(index)

                if (e.value) {
                    $("#Act_HoraI").hide();
                    $("#Act_HoraF").hide();

                    //Hora Inicio
                    $('#txtCitas_HoraIAct').dxDateBox({
                        visible: false,
                        type: "time",
                    });

                    //Hora Final
                    $('#txtCitas_HoraFAct').dxDateBox({
                        visible: false,
                        type: "time",
                    });

                    //Fecha Final
                    $('#txtCitas_FechaFAct').dxDateBox({
                        value: new Date(Datos_Citas_FechaFAct).setDate(new Date(Datos_Citas_FechaFAct).getDate() + 1),
                        type: "date",
                    });

                } else {
                    $("#Act_HoraI").show();
                    $("#Act_HoraF").show();

                    //Hora Inicio
                    $('#txtCitas_HoraIAct').dxDateBox({
                        visible: true,
                        value: Datos_Citas_HoraIAct,
                        type: "time",
                        displayFormat: "HH:mm a",
                    });

                    //Hora Final
                    $('#txtCitas_HoraFAct').dxDateBox({
                        visible: true,
                        value: Datos_Citas_HoraFAct,
                        type: "time",
                        displayFormat: "HH:mm a",
                    });

                    //Fecha Final
                    $('#txtCitas_FechaFAct').dxDateBox({
                        value: Datos_Citas_FechaIAct,
                        type: "date",
                    });
                }
            }
        });

        //Recordar
        $("#txtCitas_RecordarAct").dxCheckBox({
            value: data.BitRecordar,
            tabIndex: codpermiso_Citas + 71,
            text: 'Recordar',
            onKeyDown: function (data) {
                if (data.key == "Enter") {
                    if (Datos_Citas_AllDayAct) {
                        var index = Number(codpermiso_Citas + 73);
                        envia_foco_al_siguiente_campo(index)
                    } else {
                        var index = Number($("#txtCitas_RecordarAct").dxCheckBox("instance").option().tabIndex);
                        envia_foco_al_siguiente_campo(index)
                    }
                }
            },
            onValueChanged: function (e) {
                Datos_Citas_RecordarAct = e.value;

                if (Datos_Citas_AllDayAct) {
                    var index = Number(codpermiso_Citas + 73);
                    envia_foco_al_siguiente_campo(index)
                } else {
                    var index = Number($("#txtCitas_RecordarAct").dxCheckBox("instance").option().tabIndex);
                    envia_foco_al_siguiente_campo(index)
                }
            }
        });

        //Validacion para ocultar los campos de hora
        if ((hora_inicio == "00:00" && hora_fin == "00:00") || data.BitTodoDia == true) {

            $("#Act_HoraI").hide();
            $("#Act_HoraF").hide();

            //Hora Inicio
            $('#txtCitas_HoraIAct').hide();

            //Hora Final
            $('#txtCitas_HoraFAct').hide();

            //Fecha Final
            $('#txtCitas_FechaFAct').dxDateBox({
                value: new Date(Datos_Citas_FechaIAct).setDate(new Date(Datos_Citas_FechaIAct).getDate() + 1),
                type: "date",
            });

        } else {
            $("#Act_HoraI").show();
            $("#Act_HoraF").show();

            //Hora Inicio
            $('#txtCitas_HoraIAct').show();

            //Hora Final
            $('#txtCitas_HoraFAct').show();

            //Fecha Final
            $('#txtCitas_FechaFAct').dxDateBox({
                value: Datos_Citas_FechaIAct,
                type: "date",
            });
        }

        //Hora inicial
        $('#txtCitas_HoraIAct').dxDateBox({
            label: "Hora Inicio",
            visible: (hora_inicio == "00:00" && hora_fin == "00:00") ? false : true,
            tabIndex: (hora_inicio == "00:00" && hora_fin == "00:00") ? -1 : (codpermiso_Citas + 72),
            type: "time",
            value: new Date(
                Datos_Citas_HoraIAct.getFullYear(),
                Datos_Citas_HoraIAct.getMonth(),
                Datos_Citas_HoraIAct.getDate(),
                Datos_Citas_HoraIAct.getHours(),
                Datos_Citas_HoraIAct.getMinutes()
            ),
            interval: 15,
            min: new Date(Datos_Citas_HoraIAct.getFullYear(), Datos_Citas_HoraIAct.getMonth(), Datos_Citas_HoraIAct.getDate(), obtenerDate(data_area.DatHoraInicio, 4), obtenerDate(data_area.DatHoraInicio, 5)),
            max: new Date(Datos_Citas_HoraIAct.getFullYear(), Datos_Citas_HoraIAct.getMonth(), Datos_Citas_HoraIAct.getDate(), obtenerDate(data_area.DatHoraFinal, 4), obtenerDate(data_area.DatHoraFinal, 5)),
            displayFormat: "HH:mm a",
            onValueChanged: function (e) {
                // Obtener valor campo
                Datos_Citas_HoraIAct = e.value;

                // Validar si el campo está vacío
                if (Datos_Citas_HoraIAct == undefined || Datos_Citas_HoraIAct == '') {
                    // Agregar validación
                    $("#txtCitas_HoraIAct").dxDateBox({}).dxValidator({
                        validationGroup: ValidarCitasNew,
                        validationRules: [{
                            type: "required",
                            message: 'Hora Inicial es requerido(a).'
                        }]
                    });

                    var lookupInstance = $("#txtCitas_HoraIAct").dxValidator("instance");
                    lookupInstance.validate();
                }
            }
        }).dxValidator({
            validationGroup: ValidarCitasNew
        });

        //Hora Final
        $('#txtCitas_HoraFAct').dxDateBox({
            label: "Hora Fin",
            visible: (hora_inicio == "00:00" && hora_fin == "00:00") ? false : true,
            tabIndex: (hora_inicio == "00:00" && hora_fin == "00:00") ? -1 : (codpermiso_Citas + 73),
            type: "time",
            value: new Date(
                Datos_Citas_HoraFAct.getFullYear(),
                Datos_Citas_HoraFAct.getMonth(),
                Datos_Citas_HoraFAct.getDate(),
                Datos_Citas_HoraFAct.getHours(),
                Datos_Citas_HoraFAct.getMinutes()
            ),
            interval: 15,
            min: new Date(Datos_Citas_HoraFAct.getFullYear(), Datos_Citas_HoraFAct.getMonth(), Datos_Citas_HoraFAct.getDate(), obtenerDate(data_area.DatHoraInicio, 4), obtenerDate(data_area.DatHoraInicio, 5)),
            max: new Date(Datos_Citas_HoraFAct.getFullYear(), Datos_Citas_HoraFAct.getMonth(), Datos_Citas_HoraFAct.getDate(), obtenerDate(data_area.DatHoraFinal, 4), obtenerDate(data_area.DatHoraFinal, 5)),
            displayFormat: "HH:mm a",
            onValueChanged: function (e) {
                // Obtener valor campo
                Datos_Citas_HoraFAct = e.value;

                // Validar si el campo está vacío
                if (Datos_Citas_HoraFAct == undefined || Datos_Citas_HoraFAct == '') {
                    // Agregar validación
                    $("#txtCitas_HoraFAct").dxDateBox({}).dxValidator({
                        validationGroup: ValidarCitasNew,
                        validationRules: [{
                            type: "required",
                            message: 'Hora Final es requerido(a).'
                        }]
                    });

                    var lookupInstance = $("#txtCitas_HoraFAct").dxValidator("instance");
                    lookupInstance.validate();
                }
            }
        }).dxValidator({
            validationGroup: ValidarCitasNew
        });

        //Observaciones
        $('#txtCitas_ObservacionesAct').dxTextArea({
            label: "Observaciones",
            tabIndex: (hora_inicio == "00:00" && hora_fin == "00:00") ? (codpermiso_Citas + 72) : (codpermiso_Citas + 74),
            value: data.StrObservaciones,
            height: 80,
            onValueChanged: function (e) {
                // Obtener valor campo
                Datos_Citas_ObservacionesAct = e.value;
            },
            onFocusIn: function (e) {
                $("#txtCitas_ObservacionesAct").dxTextArea({ tabIndex: null });
            },
            onFocusOut: function (e) {
                $("#txtCitas_ObservacionesAct").dxTextArea({ tabIndex: (hora_inicio == "00:00" && hora_fin == "00:00") ? (codpermiso_Citas + 72) : (codpermiso_Citas + 74) });
            }
        });

        setTimeout(function () { $('#txtCitas_TerceroAct').dxLookup('instance').focus() }, 500);

    }

    function GuardarCita(nuevo, IdCita) {

        if (nuevo) {

            Datos_Citas_FechaINew = new Date(Datos_Citas_FechaINew);
            Datos_Citas_FechaFNew = new Date(Datos_Citas_FechaFNew);
            Datos_Citas_HoraINew = new Date(Datos_Citas_HoraINew);
            Datos_Citas_HoraFNew = new Date(Datos_Citas_HoraFNew);

            var ObjNewCita = ({
                StrTercero: Datos_Citas_TerceroNew,
                StrVinculado: Datos_Citas_DependenciaNew,
                Oportunidad: Datos_Citas_OportunidadNew,
                StrActividad: Datos_Citas_ActividadNew,
                StrParametro1: Datos_Citas_Parametro3CrmNew,
                IntClasificacion: Datos_Citas_ClasificarNew,
                IntEstado: Datos_Citas_EstadoNew,
                StrUsuario: Datos_Citas_RecursoNew,
                BitTodoDia: Datos_Citas_AllDayNew,
                BitRecordar: Datos_Citas_RecordarNew,
                BitAgendar: true,
                DatInicio: new Date(
                    Datos_Citas_FechaINew.getFullYear(),
                    Datos_Citas_FechaINew.getMonth(),
                    Datos_Citas_FechaINew.getDate(),
                    Datos_Citas_HoraINew.getHours(),
                    Datos_Citas_HoraINew.getMinutes()
                ),
                DatFinal: new Date(
                    Datos_Citas_FechaFNew.getFullYear(),
                    Datos_Citas_FechaFNew.getMonth(),
                    Datos_Citas_FechaFNew.getDate(),
                    Datos_Citas_HoraFNew.getHours(),
                    Datos_Citas_HoraFNew.getMinutes()
                ),
                StrObservaciones: Datos_Citas_ObservacionesNew
            });

            imagen_de_carga = false;
            SrvCitas.Guardar(ObjNewCita).then(function (data) {
                data = data.Datos;
                limpiarNewForm();
                popup_form_new.hide();
                DevExpress.ui.notify("Registro almacenado correctamente.", 'success', 3000);

                SrvCitas.ObtenerPorArea(Datos_Citas_Areas, new_month, new_year).then(function (datos) {
                    imagen_de_carga = true;
                    $rootScope.consultarCitas(datos, Datos_Citas_Agrupar);
                });

            });
        } else {

            Datos_Citas_FechaIAct = new Date(Datos_Citas_FechaIAct);
            Datos_Citas_FechaFAct = new Date(Datos_Citas_FechaFAct);
            Datos_Citas_HoraIAct = new Date(Datos_Citas_HoraIAct);
            Datos_Citas_HoraFAct = new Date(Datos_Citas_HoraFAct);

            var ObjActCita = ({
                IdCita: IdCita,
                StrTercero: Datos_Citas_TerceroAct,
                StrVinculado: Datos_Citas_DependenciaAct,
                Oportunidad: Datos_Citas_OportunidadAct,
                StrActividad: Datos_Citas_ActividadAct,
                StrParametro1: Datos_Citas_Parametro3CrmAct,
                IntClasificacion: Datos_Citas_ClasificarAct,
                IntEstado: Datos_Citas_EstadoAct,
                StrUsuario: Datos_Citas_RecursoAct,
                BitTodoDia: Datos_Citas_AllDayAct,
                BitRecordar: Datos_Citas_RecordarAct,
                BitAgendar: true,
                DatInicio: new Date(
                    Datos_Citas_FechaIAct.getFullYear(),
                    Datos_Citas_FechaIAct.getMonth(),
                    Datos_Citas_FechaIAct.getDate(),
                    Datos_Citas_HoraIAct.getHours(),
                    Datos_Citas_HoraIAct.getMinutes()
                ),
                DatFinal: new Date(
                    Datos_Citas_FechaFAct.getFullYear(),
                    Datos_Citas_FechaFAct.getMonth(),
                    Datos_Citas_FechaFAct.getDate(),
                    Datos_Citas_HoraFAct.getHours(),
                    Datos_Citas_HoraFAct.getMinutes()
                ),
                StrObservaciones: Datos_Citas_ObservacionesAct
            });

            imagen_de_carga = false;
            SrvCitas.Editar(ObjActCita).then(function (resp) {
                data = resp.Datos;
                limpiarActForm();
                popup_form_act.hide();
                DevExpress.ui.notify("Registro actualizado correctamente.", 'success', 3000);

                SrvCitas.ObtenerPorArea(Datos_Citas_Areas, new_month, new_year).then(function (datos) {
                    imagen_de_carga = true;
                    $rootScope.consultarCitas(datos, Datos_Citas_Agrupar);
                });

            });
        }
    }

});

var agrupar_citas = [
    { Codigo: 0, Descripcion: "Ninguno", },
    { Codigo: 1, Descripcion: "Fecha", },
    { Codigo: 2, Descripcion: "Recurso", },
];

function generarColorClaro() {
    var r = Math.floor(Math.random() * (255 - 100 + 1)) + 100;
    var g = Math.floor(Math.random() * (255 - 100 + 1)) + 100;
    var b = Math.floor(Math.random() * (255 - 100 + 1)) + 100;
    var a = Math.random() * (0.7 - 0.1) + 0.1;
    return 'rgba(' + r + ',' + g + ',' + b + ',' + a + ')';
}

function obtenerHora(Fecha, solo_hora) {

    var fechaObjeto = new Date(Fecha);
    var hora = fechaObjeto.getHours();
    var minutos = fechaObjeto.getMinutes();

    if (solo_hora) {
        var resul = (hora < 10 ? '0' + hora : hora);
    } else {
        var resul = (hora < 10 ? '0' + hora : hora) + ':' + (minutos < 10 ? '0' + minutos : minutos);
    }

    return resul;
}


function obtenerDate(Fecha, tipo) {

    var fechaObjeto = new Date(Fecha);
    var resul;

    switch (tipo) {
        case 1:
            resul = fechaObjeto.getFullYear();
            break;
        case 2:
            resul = fechaObjeto.getMonth();
            break;
        case 3:
            resul = fechaObjeto.getDate();
            break;
        case 4:
            resul = fechaObjeto.getHours();
            break;
        case 5:
            resul = fechaObjeto.getMinutes();
            break;
    }

    return resul;
}