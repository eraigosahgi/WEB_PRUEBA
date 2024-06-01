
//DevExpress.localization.locale(navigator.language);

var Citas = [];
var Agregar = false;
var Editar = false;
var Eliminar = false;
var CodigoCitasGlobal;
var codpermiso_Citas = "1";

app.controller('ConsultaCitasController', function ConsultaCitasController($scope, $rootScope, $location, SrvCitas, SrvUsuarios) {

    var Datos_Citas_Areas,
        Datos_Citas_Agrupar = 2;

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

        Agregar = data.Ingresar;
        Editar = data.Editar;
        Eliminar = data.Eliminar;

        Citas = data.Datos;
        data_usuarios = data.Datos_Usuarios;
        data_area = data.Datos_Area;
        data_estados = data.Datos_Estados;

        console.log(data_estados)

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
            adaptivityEnabled: true,
            showAllDayPanel: false,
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
                        var color_categoria = (color_c == undefined) ? (gray) : (color_c.Color);
                        var color_e = data_estados.find(color => color.Tipo == 2 && color.Codigo == data.IntEstado);
                        var color_estado = (color_e == undefined) ? (gray) : (color_e.Color);

                        $container.css('background-color', color_categoria);

                        var html = "<div class='custom-appointment' style='font-size: medium; color: black; font-weight: bold; background-color:" + color_categoria + "'>" +
                                            "<div class='appointment-time' style='display: flex; flex-wrap: wrap'>" +
                                                "<div style='width: 10px; background-color: " + color_estado + "; margin-right: 5px; height: 2000px; min-width: 5px;'></div>" +
                                                "<div class='appointment-time mr-1'>" + fecha_inicial + "</div>" +
                                                "<div class='appointment-time'> - " + fecha_final + "</div>" +
                                            "</div>" +

                                    "</div>";

                        $container.html(html);
                    },
                },
                {
                    type: 'week',
                    startDayHour: 9,
                    endDayHour: 18,
                    groups: (agrupacion == 0) ? [] : ['StrUsuario'],
                    groupByDate: (agrupacion == 1) ? true : false,
                    groupOrientation: (agrupacion == 1) ? 'vertical' : 'horizontal',
                },
                {
                    type: 'workWeek',
                    name: 'Semana Laboral',
                    workWeek: [1, 2],
                    startDayHour: 9,
                    endDayHour: 18,
                    groups: (agrupacion == 0) ? [] : ['StrUsuario'],
                    groupByDate: (agrupacion == 1) ? true : false,
                    groupOrientation: (agrupacion == 1) ? 'vertical' : 'horizontal',
                },
                {
                    type: 'month',
                    startDayHour: 9,
                    endDayHour: 18,
                    groups: (agrupacion == 0) ? [] : ['StrUsuario'],
                    groupByDate: (agrupacion == 1) ? true : false,
                    groupOrientation: (agrupacion == 1) ? 'vertical' : 'horizontal',
                },
                {
                    type: 'timelineWeek',
                    name: 'Linea de Tiempo',
                    groups: (agrupacion == 0) ? [] : ['StrUsuario'],
                    groupByDate: (agrupacion == 1) ? true : false,
                    groupOrientation: 'vertical',
                    cellDuration: 60,
                    intervalCount: 1,
                    startDayHour: 9,
                    endDayHour: 18,
                },
                'agenda'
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
            appointmentTooltipTemplate(e) {
                data = e.targetedAppointmentData;

                console.log(data.StrTercero)

                var vendedor = $("<div id='TerceroCita'>").dxLookup({
                    tabIndex: codpermiso_Citas + 01,
                    value: data.StrTercero,
                    readOnly: true,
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
                }).addClass('citas-custom-lookup');


                var eliminar = $("<div id='BotonEliminarCita'>").dxButton({
                    icon: "trash",
                    type: "normal",
                    onClick: function (resp) {
                        resp.event.stopPropagation();
                        $('#AgendaCitas').dxScheduler('instance').hideAppointmentTooltip();
                        setTimeout(function () {
                            LoadSwalConfirm('warning', 'Notificación', '¿Desea eliminar la cita?', 'btn btn-warning', 'Aceptar', 'btn btn-light', 'Cancelar', EliminarCita, data.IdCita);                       
                        }, 200);
                    }
                });

                return $('<div>').append([vendedor, eliminar]);
            },
            //onAppointmentDblClick: function (re) {
            //    console.log("dbl: ", re)
            //},
            //onAppointmentClick: function (e) {
            //    console.log("one: ", e)
            //},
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


    function EliminarCita(Id_Cita) {
        SrvCitas.Eliminar(Id_Cita).then(function (data) {
            SrvCitas.ObtenerPorArea(Datos_Citas_Areas).then(function (datos) {
                $rootScope.consultarCitas(datos, Datos_Citas_Agrupar);
                DevExpress.ui.notify("Registro eliminado con éxito", 'success', 3000);
            });

        })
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
        var resul = hora;
    } else {
        var resul = hora + ':' + (minutos < 10 ? '0' + minutos : minutos);
    }

    return resul;
}