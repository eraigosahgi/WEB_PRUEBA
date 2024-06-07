
//DevExpress.localization.locale(navigator.language);

var Citas = [];
var AgregarCitas = false;
var EditarCitas = false;
var EliminarCitas = false;
var CodigoCitasGlobal;
var codpermiso_Citas = "1";

app.controller('ConsultaCitasController', function ConsultaCitasController($scope, $rootScope, $location, SrvCitas, SrvUsuarios, SrvAgendaEstados) {

    var Datos_Citas_Areas,
        Datos_Citas_Agrupar = 2;

    var cancela_form = false;

    var data_estados;

    $('#AgendaCitas').dxScheduler({
        views: ['day', 'week', 'workWeek', 'month', 'timelineWeek', 'agenda'],
        dataSource: [],
        currentDate: new Date(),
        currentView: 'day',
        height: "480px",
        timeZone: 'America/Bogota',
        adaptivityEnabled: true,
        showAllDayPanel: false,
        startDayHour: 8,
        endDayHour: 18,
    });


    $scope.CodigoCitas;
    //Consultar Citas
    $rootScope.consultarCitas = function (data, agrupacion) {

        var view = $('#AgendaCitas').dxScheduler('instance').option().currentView;
        var date = $('#AgendaCitas').dxScheduler('instance').option().currentDate;

        AgregarCitas = data.Ingresar;
        EditarCitas = data.Editar;
        EliminarCitas = data.Eliminar;

        Citas = data.Datos;
        data_usuarios = data.Datos_Usuarios;
        data_area = data.Datos_Area;
        data_estados = data.Datos_Estados;

        hora_inicio = obtenerHora(data_area.DatHoraInicio, true);
        hora_fin = obtenerHora(data_area.DatHoraFinal, true);

        // Crear una lista dinámica de usuarios a partir de las citas
        var usuarios_citas = Array.from(data_usuarios).map(usuario => ({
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
                    type: 'workWeek',
                    name: 'Semana Laboral',
                    workWeek: [1, 2],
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
                        console.log("sss")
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
            height: "480px",
            scrolling: {
                mode: 'virtual',
            },
            startDateExpr: 'DatInicio',
            endDateExpr: 'DatFinal',
            resources: [
                {
                    fieldExpr: 'StrUsuario',
                    allowMultiple: false,
                    dataSource: usuarios_citas,
                    label: 'Usuario',
                    useColorAsDefault: true,
                },
            ],
            resourceCellTemplate(cellData) {
                const name = $('<div>')
                  .addClass('name')
                  .css({ backgroundColor: cellData.color })
                  .append($('<h6 class="mt-2 ml-1">')
                    .text(cellData.text.toUpperCase()));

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

                if (currentView !== "month") {
                    e.cancel = true;
                    AbrirTooltip(data, color_estado, color_categoria)
                }
            },
        }).dxScheduler('instance');
    }


    CargarListaLookup("api/Areas/ConsultarNew?valida_permiso=false", "txt_area_citas", "Áreas", "StrIdArea", "StrDescripcion", codpermiso_Citas);
    $('#txt_area_citas').dxLookup({
        tabIndex: codpermiso_Citas + 01,
        accessKey: 'Citas_Area',
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Citas_Areas = data.value;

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
                imagen_de_carga = false;
                SrvCitas.ObtenerPorArea(Datos_Citas_Areas).then(function (datos) {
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
        },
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
                SrvCitas.ObtenerPorArea(Datos_Citas_Areas).then(function (datos) {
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

    // Botón actualizar
    $("#BtnActualizarCitas").dxButton({
        icon: "refresh",
        text: "Actualizar",
        type: "success",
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
                imagen_de_carga = false;
                SrvCitas.ObtenerPorArea(Datos_Citas_Areas).then(function (datos) {
                    imagen_de_carga = true;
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
        //validationGroup: ValidarCitasOportunidadesAct,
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

    function AbrirTooltip(data, color_estado, color_categoria) {

        console.log(data)
        popup_tooltip.show();

        $("#BotonEditarCita").dxButton({
            icon: "edit",
            type: "normal",
            visible: EditarCitas,
            onClick: function (resp) {
                popup_tooltip.hide();
                cancela_form = false;
            }
        });

        $("#BotonEliminarCita").dxButton({
            icon: "trash",
            type: "normal",
            visible: EliminarCitas,
            onClick: function (resp) {
                //resp.event.stopPropagation();
                //$('#AgendaCitas').dxScheduler('instance').hideAppointmentTooltip();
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
            //displayExpr: 'StrNombre',
            displayExpr: function (item) {
                if (!item) {
                    return '';
                }

                return `${item.StrIdTercero} - ${item.StrNombre}`;
            },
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
        SrvCitas.Eliminar(Id_Cita).then(function (data) {
            SrvCitas.ObtenerPorArea(Datos_Citas_Areas).then(function (datos) {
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
        height: 470,
        container: '.content-wrapper',
        showTitle: false,
        title: 'Nueva Cita',
        visible: false,
        dragEnabled: false,
        hideOnOutsideClick: false,
        showCloseButton: false,
    }).dxPopup('instance');


    function AbrirFormNew(data) {

        popup_form_new.show();

        $("#BotonCerrarCitaNew").dxButton({
            icon: "close",
            type: "normal",
            onClick: function (resp) {
                popup_form_new.hide();
            }
        });

        // Botón actualizar
        $("#BtnGuardarCitasNew").dxButton({
            icon: "save",
            text: "Guardar",
            type: "success",
            //validationGroup: ValidarCitasOportunidadesAct,
            onClick: function (e) {

            }
        });

        // Botón Imprimir
        $(".BtnCancelarCitas").dxButton({
            icon: "close",
            text: "Cancelar",
            type: "normal",
            onClick: function (e) {
                popup_form_new.hide();
            }
        });

        //Tercero
        CargarListaLookup("api/Terceros/Obtener", "txtCitas_TerceroNew", "Terceros", "StrIdTercero", "StrNombre", codpermiso_Citas);
        $("#txtCitas_TerceroNew").dxLookup({
            tabIndex: codpermiso_Citas + 01,
            dropDownOptions: {
                hideOnOutsideClick: true,
                showTitle: true,
            },
            onValueChanged: function (data) {

            },
        });

        //Dependencia
        CargarListaLookup("api/Terceros/Obtener", "txtCitas_DependenciaNew", "Dependencias", "StrIdTercero", "StrNombre", codpermiso_Citas);
        $("#txtCitas_DependenciaNew").dxLookup({
            tabIndex: codpermiso_Citas + 01,
            dropDownOptions: {
                hideOnOutsideClick: true,
                showTitle: true,
            },
            onValueChanged: function (data) {

            },
        });

        //Oportunidad
        CargarListaLookup("api/Oportunidades/ConsultarNew?valida_permiso=false", "txtCitas_OportunidadNew", "Oportunidades", "IdOportunidad", "Nombre", codpermiso_Citas);
        $("#txtCitas_OportunidadNew").dxLookup({
            tabIndex: codpermiso_Citas + 01,
            dropDownOptions: {
                hideOnOutsideClick: true,
                showTitle: true,
            },
            onValueChanged: function (data) {

            },
        });

        //Actividad
        CargarListaLookup("api/Actividades/ConsultarNew?valida_permiso=false", "txtCitas_ActividadNew", "Actividades", "StrIdActividad", "StrDescripcion", codpermiso_Citas);
        $("#txtCitas_ActividadNew").dxLookup({
            tabIndex: codpermiso_Citas + 01,
            dropDownOptions: {
                hideOnOutsideClick: true,
                showTitle: true,
            },
            onValueChanged: function (data) {

            },
        });

        //CRM Parametro 3
        CargarListaLookup("api/CrmParametro3/ConsultarNew?valida_permiso=false", "txtCitas_Parametro3CrmNew", "Actividades", "StrIdParametro", "StrDescripcion", codpermiso_Citas);
        $("#txtCitas_Parametro3CrmNew").dxLookup({
            tabIndex: codpermiso_Citas + 01,
            dropDownOptions: {
                hideOnOutsideClick: true,
                showTitle: true,
            },
            onValueChanged: function (data) {

            },
        });

        //Fecha Inicial
        $('#txtCitas_FechaINew').dxDateBox({
            value: data.DatInicio,
            type: "date",
            displayFormat: "yyyy-MM-dd",
        });

        //Fecha Final
        $('#txtCitas_FechaFNew').dxDateBox({
            value: data.DatFinal,
            type: "date",
            displayFormat: "yyyy-MM-dd",
        });

        //Categorias
        $("#txtCitas_ClasificarNew").dxLookup({
            placeholder: "",
            tabIndex: codpermiso_Citas + 01,
            dropDownOptions: {
                hideOnOutsideClick: true,
                showTitle: true,
            },
            valueExpr: 'IntCodigo',
            displayExpr: 'StrNombre',
            dataSource: DevExpress.data.AspNet.createStore({
                key: 'IdSeguridad',
                loadUrl: sessionStorage.getItem("RutaServicios") + '/api/AgendaEstados/ConsultarNew?valida_permiso=false',
                onBeforeSend: function (method, ajaxOptions) {

                    ajaxOptions.data.sort = "[{ 'selector': 'IntCodigo', 'desc': false }]";

                    var filtros = [];

                    filtros.push(["IntTipo", "=", 1]);

                    filtros.push("and");

                    filtros.push(["StrIdArea", "=", Datos_Citas_Areas]);

                    ajaxOptions.data.filter = JSON.stringify(filtros);

                    ajaxOptions.headers = {
                        'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                    };
                }
            }),
            onValueChanged: function (data) {

            },
            fieldTemplate(item) {
                if (!item) {
                    return '';
                } else {

                    var color_c = data_estados.find(color => color.Tipo == 1 && color.Codigo == item.IntCodigo);
                    var color_categoria = (color_c == undefined) ? ("gray") : (color_c.Color);

                    return `<div class='d-inline-flex justify-content-center align-items-center'><div style='height: 10px; width: 10px; line-height: 20px; background-color: ${color_categoria};'></div><div style="padding-left: 5px;"> - ${item.StrNombre}</div>`;
                }
            },
            itemTemplate: function (template) {

                var descripcion = template.StrNombre;
                var color_c = data_estados.find(color => color.Tipo == 1 && color.Codigo == template.IntCodigo);
                var color_categoria = (color_c == undefined) ? ("gray") : (color_c.Color);
                //var color_e = data_estados.find(color => color.Tipo == 2 && color.Codigo == data.IntEstado);
                //var color_estado = (color_e == undefined) ? ("gray") : (color_e.Color);

                return $("<div class='custom-field d-inline-flex justify-content-center align-items-center'>")
                .append($("<div style='height: 20px; width: 20px; line-height: 20px; background-color:" + color_categoria + ";'></div>"))
                .append($('<div style="padding-left: 5px;"> - ' + descripcion + '</div>'));

            }
        });

        //Estado
        $("#txtCitas_EstadoNew").dxLookup({
            placeholder: "",
            tabIndex: codpermiso_Citas + 01,
            dropDownOptions: {
                hideOnOutsideClick: true,
                showTitle: true,
            },
            valueExpr: 'IntCodigo',
            displayExpr: 'StrNombre',
            dataSource: DevExpress.data.AspNet.createStore({
                key: 'IdSeguridad',
                loadUrl: sessionStorage.getItem("RutaServicios") + '/api/AgendaEstados/ConsultarNew?valida_permiso=false',
                onBeforeSend: function (method, ajaxOptions) {

                    ajaxOptions.data.sort = "[{ 'selector': 'IntCodigo', 'desc': false }]";

                    var filtros = [];

                    filtros.push(["IntTipo", "=", 2]);

                    filtros.push("and");

                    filtros.push(["StrIdArea", "=", Datos_Citas_Areas]);

                    ajaxOptions.data.filter = JSON.stringify(filtros);

                    ajaxOptions.headers = {
                        'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                    };
                }
            }),
            onValueChanged: function (data) {

            },
            fieldTemplate(item) {
                if (!item) {
                    return '';
                } else {

                    var color_e = data_estados.find(color => color.Tipo == 2 && color.Codigo == item.IntCodigo);
                    var color_estado = (color_e == undefined) ? ("gray") : (color_e.Color);

                    return `<div class='d-inline-flex justify-content-center align-items-center'><div style='height: 10px; width: 10px; line-height: 20px; background-color: ${color_estado};'></div><div style="padding-left: 5px;"> - ${item.StrNombre}</div>`;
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
        });


        //Recurso
        CargarListaLookup("api/Usuarios/ConsultarActivos", "txtCitas_RecursoNew", "Terceros", "StrIdUsuario", "StrNombre", codpermiso_Citas);
        $("#txtCitas_RecursoNew").dxLookup({
            tabIndex: codpermiso_Citas + 01,
            dropDownOptions: {
                hideOnOutsideClick: true,
                showTitle: true,
            },
            onValueChanged: function (data) {

            },
        });

        //Todo el día
        $("#txtCitas_AllDayNew").dxCheckBox({
            value: false,
            tabIndex: codpermiso_Citas + 01,
            text: 'Todo el día',
            onKeyDown: function (data) {
                if (data.key == "Enter") {

                }
            },
            onValueChanged: function (e) {

            }
        });

        //Recordar
        $("#txtCitas_RecordarNew").dxCheckBox({
            value: false,
            tabIndex: codpermiso_Citas + 01,
            text: 'Recordar',
            onKeyDown: function (data) {
                if (data.key == "Enter") {

                }
            },
            onValueChanged: function (e) {

            }
        });

        //Hora inicial
        $('#txtCitas_HoraINew').dxDateBox({
            value: data.DatInicio,
            type: "time",
            displayFormat: "HH:mm a",
        });

        //Hora Final
        $('#txtCitas_HoraFNew').dxDateBox({
            value: data.DatFinal,
            type: "time",
            displayFormat: "HH:mm a",
        });

        //Observaciones
        $('#txtCitas_ObservacionesNew').dxTextArea({
            value: data.StrObservaciones,
            height: 110,
        });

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