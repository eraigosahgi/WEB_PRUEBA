
//DevExpress.localization.locale(navigator.language);

var Citas = [];
var Agregar = false;
var Editar = false;
var Eliminar = false;
var CodigoCitasGlobal;
//MODIFICAR CODIGO DE PERMISO SEGUN EL CASO
var codpermiso_Citas = "1";

Citas_Storage = [];
AlmacenCitas = new DevExpress.data.ArrayStore({
    key: "IdCita",
    data: Citas_Storage
});

app.controller('ConsultaCitasController', function ConsultaCitasController($scope, $rootScope, $location, SrvCitas) {

    Maestro_Citas_Obtener();

    function Maestro_Citas_Obtener() {

        $("#AgendaCitas").dxScheduler({});
        Citas_Storage = [];
        AlmacenCitas = new DevExpress.data.ArrayStore({
            key: "IdCita",
            data: Citas_Storage,
            onPush: function (changes) {
                //$("#AgendaCitas").dxScheduler("instance").refresh();
            },
        });
        SrvCitas.Obtener().then(function (response) {
            $rootScope.consultarCitas(response);
        });
    }

    $scope.CodigoCitas;
    //Consultar Citas
    $rootScope.consultarCitas = function (data) {

        console.log(data)

        Agregar = data.Ingresar;
        Editar = data.Editar;
        Eliminar = data.Eliminar;

        data = data.Datos;
        Citas = data;
        $rootScope.cargarCitas(Citas);

        // Crear una lista dinámica de usuarios a partir de las citas
        var usuariosSet = new Set(Citas.map(cita => cita.StrUsuario));
        var usuarios_citas = Array.from(usuariosSet).map(usuario => ({
            text: usuario,
            id: usuario,
            color: '#' + Math.floor(Math.random() * 16777215).toString(16),
        }));

        $('#AgendaCitas').dxScheduler({
            timeZone: 'America/Bogota',
            dataSource: {
                store: AlmacenCitas,
                reshapeOnPush: true,
                pushAggregationTimeout: 100,
            },
            adaptivityEnabled: true,
            showAllDayPanel: false,
            views: [
                {
                    type: 'day',
                    startDayHour: 9,
                    endDayHour: 18,
                },
                {
                    type: 'week',
                    startDayHour: 9,
                    endDayHour: 18,
                },
                {
                    type: 'workWeek',
                    name: 'Semana Laboral',
                    workWeek: [1, 2],
                    startDayHour: 9,
                    endDayHour: 18,
                },
                'month',
                {
                    type: 'timelineWeek',
                    name: 'Linea de Tiempo',
                    groupOrientation: 'vertical',
                    cellDuration: 60,
                    intervalCount: 1,
                    startDayHour: 9,
                    endDayHour: 18,
                },
                'agenda'
            ],
            currentView: 'day',
            currentDate: new Date(),
            height: 600,
            //textExpr: 'StrUsuario',
            startDateExpr: 'DatInicio',
            endDateExpr: 'DatFinal',
            groups: ['StrUsuario'],
            resources: [
                {
                    fieldExpr: 'StrUsuario',
                    allowMultiple: false,
                    dataSource: usuarios_citas,
                    label: 'Usuario',
                },
            ]
        }).dxScheduler('instance');
    }

    // Botón actualizar
    $("#BtnActualizarCitas").dxButton({
        icon: "refresh", elementAttr: { title: "Actualizar" },
        onClick: function (e) {
            Maestro_Citas_Obtener();
        }
    });

    //Carga los Datos al array
    $rootScope.cargarCitas = function (data) {
        if (data != "") {
            data.forEach(function (d) {
                Citas_Storage = d;
                AlmacenCitas.push([{ type: "insert", data: Citas_Storage }]);
            });
        }
        //$("#gridCitas").dxDataGrid("instance").refresh();
    }
});