//DevExpress.localization.locale(navigator.language);

var Calendario = [];
var Agregar = false;
var Editar = false;
var Eliminar = false;
var CodigoCalendarioGlobal;

Calendario_Storage = [];
AlmacenCalendario = new DevExpress.data.ArrayStore({
    key: "IdCalendario",
    data: Calendario_Storage
});

app.controller('ConsultaCalendarioController', function ConsultaCalendarioController($scope, $rootScope, $location, SrvCalendario) {

    var Datos_Calendario_usuario = JSON.parse(sessionStorage.getItem("DatosUsuario"));

    Maestro_Calendario_Obtener();

    function Maestro_Calendario_Obtener() {
        $("#gridCalendario").dxDataGrid({});
        Calendario_Storage = [];
        AlmacenCalendario = new DevExpress.data.ArrayStore({
            key: "IdCalendario",
            data: Calendario_Storage,
            onPush: function (changes) {
                $("#gridCalendario").dxDataGrid("instance").refresh();
            },
        });
        SrvCalendario.Consultar(Datos_Calendario_usuario[0].IntAnoAd).then(function (response) {
            $rootScope.consultarCalendario(response);
        });
    }

    $scope.CodigoCalendario;

    //Consultar Calendario
    $rootScope.consultarCalendario = function (data) {

        Agregar = data.Ingresar;
        Editar = data.Editar;
        Eliminar = data.Eliminar;

        data = data.Datos;
        Calendario = data;
        $rootScope.cargarCalendario(Calendario);
        $("#gridCalendario").dxDataGrid({
            dataSource: {
                store: AlmacenCalendario,
                reshapeOnPush: true,
                pushAggregationTimeout: 100,
            },
            "export": {
                enabled: true,
                fileName: "Calendario",
                id: "BtnExportar",
                allowExportSelectedData: false, texts: { exportAll: "Exportar a Excel" }
            },
            rowAlternationEnabled: true,
            showRowLines: true,
            showColumnLines: true,
            showBorders: true,
            focusedRowEnabled: true,
            key: ["IdCalendario"],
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
                title: "Selector de columnas"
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
                            Maestro_Calendario_Obtener();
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
				            CalendarioIrAGestion();
				            $rootScope.nuevaCalendario();
				        }
				    }
				})
            },
            onFocusedRowChanged: function (e) {
                try {
                    CodigoCalendarioGlobal = e.row.key;
                } catch (e) {
                    $("#gridCalendario").dxDataGrid("instance").refresh();
                }
            },
            columns: [
			    {
			        caption: "Gestión",
			        width: "auto",
			        showInColumnChooser: false,
			        cellTemplate: function (container, options) {

			            Editar = (Editar == true || Editar == "visibility") ? "visibility" : "hidden";
			            Eliminar = (Eliminar == true || Eliminar == "visibility") ? "visibility" : "hidden";

			            $("<div>")
						    .append(
							    $("<a style='display: inline-block; text-decoration: none; margin-right:10px; visibility:" + Editar + " '  title='Editar' class='dx-link dx-link-edit dx-icon-edit' ></a>&nbsp;&nbsp; ").dxButton({
							        elementAttr: { title: "Editar" },
							        onClick: function () {
							            CalendarioIrAGestion();
							            $rootScope.editarCalendario(options.data);
							        }
							    }).removeClass("dx-button dx-button-normal dx-widget")
					    )
					    .append(
							    $("<a style='display: inline-block; text-decoration: none; visibility:" + Eliminar + "' class='dx-link dx-link-delete dx-icon-trash'></a>&nbsp;&nbsp;").dxButton({
							        elementAttr: { title: "Eliminar" },
							        onClick: function () {
							            //Eliminar
							            LoadSwalConfirm('error', 'Proceso', '¿Desea eliminar el registro ' + options.data.IdCalendario + '?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.EliminarCalendario, options.data.IdCalendario);
							        }
							    }).removeClass("dx-button dx-button-normal dx-widget")
					    ).append($("")).appendTo(container);
			        }
			    },
			    {
			        caption: "Año",
			        dataField: "IntAno",
			        dataType: "string"
			    },
			    {
			        caption: "Periodo",
			        dataField: "IntPeriodo",
			        dataType: "string"
			    },
			    {
			        caption: "Fecha inicial",
			        dataField: "DatFechaInicial",
			        dataType: "date",
			        format: "yyyy-MM-dd",
			    },
			    {
			        caption: "Fecha fin",
			        dataField: "DatFechaFinal",
			        dataType: "date",
			        format: "yyyy-MM-dd",
			    },
                {
                    caption: "Festivos",
                    dataField: "IntFestivos",
                    dataType: "number",
                }
            ]
        });
    }

    //Eliminar Calendario
    $rootScope.EliminarCalendario = function (Calendario) {
        var datos = Calendario.split("-");
        var anyo = datos[0], periodo = datos[1];

        SrvCalendario.Eliminar(anyo, periodo).then(function (data) {
            AlmacenCalendario.push([{
                type: "remove",
                key: Calendario
            }]);
            DevExpress.ui.notify("Registro eliminado con éxito", 'success', 3000);
        });
    }

    //Boton actualizar
    $("#BtnActualizarCalendario").dxButton({
        icon: "refresh", elementAttr: { title: "Actualizar" },
        onClick: function (e) {
            Maestro_Calendario_Obtener();
        }
    });

    //Carga los Datos al array
    $rootScope.cargarCalendario = function (data) {
        if (data != "") {
            data.forEach(function (d) {
                Calendario_Storage = d;
                AlmacenCalendario.push([{ type: "insert", data: Calendario_Storage }]);
            });
        }
    }

});

// Inicializar variables para el calendario
var Datos_Calendario_DatFechaInicial,
    Datos_Calendario_DatFechaFinal,
	Datos_Calendario_IntAno,
	Datos_Calendario_IntDias,
	Datos_Calendario_IntFestivos,
	Datos_Calendario_IntPeriodo,
	Datos_Calendario_IntTasa;

app.controller('GestionCalendarioController', function GestionCalendarioController($scope, $rootScope, $location, SrvCalendario) {

    var ValidarGestionCalendario = "ValidarGestionCalendario";
    $("#summary_Calendario").dxValidationSummary({ validationGroup: ValidarGestionCalendario });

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

    // Periodo
    $("#txtCalendario_Periodo").dxNumberBox({
        min: 1,
        tabIndex: 23101520,
        accessKey: "IdCalendario",
        onValueChanged: function (data) {
            Datos_Calendario_IntPeriodo = data.value;
        }
    }).dxValidator({
        validationGroup: ValidarGestionCalendario,
        validationRules: [{
            type: "required",
            message: "Debe indicar el periodo."
        }]
    });

    // Año
    $("#txtCalendario_Anyo").dxNumberBox({
        min: 1,
        tabIndex: 23101521,
        onValueChanged: function (data) {
            Datos_Calendario_IntAno = data.value;
        }
    }).dxValidator({
        validationGroup: ValidarGestionCalendario,
        validationRules: [{
            type: "required",
            message: "Debe indicar el año."
        }]
    });

    // Fecha inicial
    $("#txtCalendario_FechaInicial").dxDateBox({
        tabIndex: 23101522,
        width: '100%',
        displayFormat: "yyyy-MM-dd",
        onValueChanged: function (data) {
            if (data.value) {
                Datos_Calendario_DatFechaInicial = new Date(data.value).toDateString();

                $("#txtCalendario_FechaFinal").dxDateBox({ min: Datos_Calendario_DatFechaInicial });
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionCalendario,
        validationRules: [{
            type: "required",
            message: "Debe indicar la fecha inicial."
        }]
    });

    // Fecha final
    $("#txtCalendario_FechaFinal").dxDateBox({
        tabIndex: 23101523,
        width: '100%',
        displayFormat: "yyyy-MM-dd",
        onValueChanged: function (data) {
            if (data.value) {
                Datos_Calendario_DatFechaFinal = new Date(data.value).toDateString();

                $("#txtCalendario_FechaInicial").dxDateBox({ max: Datos_Calendario_DatFechaFinal });
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionCalendario,
        validationRules: [{
            type: "required",
            message: "Debe indicar la fecha final."
        }]
    });

    // Tasa = INACTIVO
    $("#txtCalendario_Tasa").dxNumberBox({
        //tabIndex: 23101523,
        format: "#0,##%",
        onValueChanged: function (data) {
            Datos_Calendario_IntTasa = data.value;
        }
    });

    // Días = INACTIVO
    $("#txtCalendario_Dias").dxNumberBox({
        //tabIndex: 23101524,
        onValueChanged: function (data) {
            Datos_Calendario_IntDias = data.value;
        }
    });

    // Festivos = INACTIVO
    $("#txtCalendario_Festivos").dxNumberBox({
        tabIndex: 23101524,
        onValueChanged: function (data) {
            Datos_Calendario_IntFestivos = data.value;
        }
    });

    //Botón guardar
    $("#BtnGuardarCalendario").dxButton({
        tabIndex: 23101525,
        icon: 'save',
        text: "Guardar",
        type: "default",
        validationGroup: ValidarGestionCalendario,
        onClick: function (e) {
            var result = e.validationGroup.validate();
            if (result.isValid) {
                GuardarCalendario();
            }
        }
    });

    //Botón cancelar
    $("#BtnCancelarCalendario").dxButton({
        tabIndex: 23101526,
        icon: "close",
        text: "Cerrar",
        type: "normal",
        onClick: function (e) {
            CalendarioIrAConsulta();
        }
    });

    //Guardar Calendario
    function GuardarCalendario() {
        //Nuevo
        if (Proceso == "Nuevo") {

            var ObjCalendario = ({
                DatFechaFinal: Datos_Calendario_DatFechaFinal,
                DatFechaInicial: Datos_Calendario_DatFechaInicial,
                IntAno: Datos_Calendario_IntAno,
                IntDias: Datos_Calendario_IntDias,
                IntFestivos: Datos_Calendario_IntFestivos,
                IntPeriodo: Datos_Calendario_IntPeriodo,
                IntTasa: Datos_Calendario_IntTasa,
            });

            SrvCalendario.Guardar(ObjCalendario).then(function (data) {
                data = data.Datos;
                var NuevaCalendario = [{
                    IdCalendario: data.IdCalendario,
                    DatFechaFinal: data.DatFechaFinal,
                    DatFechaInicial: data.DatFechaInicial,
                    IntAno: data.IntAno,
                    IntDias: data.IntDias,
                    IntFestivos: data.IntFestivos,
                    IntPeriodo: data.IntPeriodo,
                    IntTasa: data.IntTasa,
                }];

                CodigoCalendarioGlobal = data.IdCalendario;
                $rootScope.cargarCalendario(NuevaCalendario);
                FocoRegistro(data.IdCalendario);

                DevExpress.ui.notify("Registro almacenado correctamente.", 'success', 3000);
                $rootScope.editarCalendario(data);
            }, function (response) {
                $('#txtIdCalendario').focus();
            });
        }

        //Editar
        if (Proceso == "Editar") {

            var ObjCalendario = ({
                DatFechaFinal: Datos_Calendario_DatFechaFinal,
                DatFechaInicial: Datos_Calendario_DatFechaInicial,
                IntAno: Datos_Calendario_IntAno,
                IntDias: Datos_Calendario_IntDias,
                IntFestivos: Datos_Calendario_IntFestivos,
                IntPeriodo: Datos_Calendario_IntPeriodo,
                IntTasa: Datos_Calendario_IntTasa,
            });

            SrvCalendario.Editar(ObjCalendario, Datos_Calendario_IntAno, Datos_Calendario_IntPeriodo).then(function (data) {
                data = data.Datos;
                var CalendarioActualizada = {
                    IdCalendario: data.IdCalendario,
                    DatFechaFinal: data.DatFechaFinal,
                    DatFechaInicial: data.DatFechaInicial,
                    IntAno: data.IntAno,
                    IntDias: data.IntDias,
                    IntFestivos: data.IntFestivos,
                    IntPeriodo: data.IntPeriodo,
                    IntTasa: data.IntTasa,
                };

                //Si solo cambio datos de la Calendario, entonces solo hacemos update
                AlmacenCalendario.push([{
                    type: "update",
                    key: CodigoCalendarioGlobal,
                    data: CalendarioActualizada
                }]);

                CodigoCalendarioGlobal = data.IdCalendario;
                limpiarCalendario();
                FocoRegistro(data.IdCalendario);

                LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
                CalendarioIrAConsulta();
            }, function (response) {
                $('#txtIdCalendario').focus();
            });
        }

    }

    function FocoRegistro(registro) {
        setTimeout(function () {
            $("#gridCalendario").dxDataGrid({ focusedRowKey: registro });
        }, 500);
    }

    //Nuevo
    $rootScope.nuevaCalendario = function () {

        limpiarCalendario();

        Proceso = "Nuevo";
        $('input[accesskey="IdCalendario"]').attr('id', 'txtIdCalendario');
        setTimeout(function () {
            $('#txtIdCalendario').focus();
        }, 500);

        $("#gridFestivos").hide();
    }

    //Editar
    $rootScope.editarCalendario = function (data) {
        CodigoCalendarioGlobal = data.IdCalendario;

        $("#txtCalendario_Periodo").dxNumberBox({ value: data.IntPeriodo, disabled: true });
        $("#txtCalendario_FechaInicial").dxDateBox({ value: data.DatFechaInicial });
        $("#txtCalendario_FechaFinal").dxDateBox({ value: data.DatFechaFinal });
        $("#txtCalendario_Tasa").dxNumberBox({ value: data.IntTasa });
        $("#txtCalendario_Dias").dxNumberBox({ value: data.IntDias, disabled: true });
        $("#txtCalendario_Festivos").dxNumberBox({ value: data.IntFestivos });
        $("#txtCalendario_Anyo").dxNumberBox({ value: data.IntAno, disabled: true });

        Proceso = "Editar";

        ConsultarFestivos(data.DatFechaInicial, data.DatFechaFinal);

        setTimeout(function () {
            $("#txtCalendario_FechaInicial").dxDateBox("instance").focus();
        }, 100);

        $("#gridFestivos").show();
    }

    //Limpiar formulario
    limpiarCalendario = function () {
        var Datos_Calendario_usuario = JSON.parse(sessionStorage.getItem("DatosUsuario"));

        var fechaActual = new Date();
        fechaActual.setMonth(fechaActual.getMonth() - 12);
        const fechaMinima = '' + fechaActual.getFullYear() + '-01-01';
        fechaActual.setMonth(fechaActual.getMonth() + 24);
        const fechaMaxima = '' + fechaActual.getFullYear() + '-12-31';

        $("#txtCalendario_Periodo").dxNumberBox({ value: "", disabled: false });
        $("#txtCalendario_FechaInicial").dxDateBox({ value: "" /*, min: fechaMinima, max: fechaMaxima*/ });
        $("#txtCalendario_FechaFinal").dxDateBox({ value: "" /*, min: fechaMinima, max: fechaMaxima*/ });
        $("#txtCalendario_Tasa").dxNumberBox({ value: 0 });
        $("#txtCalendario_Dias").dxNumberBox({ value: 0, disabled: true });
        $("#txtCalendario_Festivos").dxNumberBox({ value: 0, disabled: false });
        $("#txtCalendario_Anyo").dxNumberBox({ value: Datos_Calendario_usuario[0].IntAnoAd, disabled: false });

        Proceso = "Nuevo";
        $('.validation-summary-errors').remove();
    }

    document.addEventListener('keyup', function (evt) {
        //Validamos tecla F2 para actualizar
        if (evt.key == 'F2' && Editar == "visibility") {
            //Validamos si la clave primaria del maestro esta llena
            if (CodigoCalendarioGlobal != undefined && CodigoCalendarioGlobal != "") {
                AlmacenCalendario.byKey(CodigoCalendarioGlobal)
					.done(function (data) {
					    CalendarioIrAGestion();
					    $rootScope.editarCalendario(data);
					}).fail(function (error) {
					    console.log(error);
					});
            }
        }
    });
});

//Gestionar consulta y edición
function CalendarioIrAConsulta() {
    $("#PnlGridCalendario").show();
    $("#PnlGestionCalendario").hide();
}

function CalendarioIrAGestion() {
    $("#PnlGridCalendario").hide();
    $("#PnlGestionCalendario").show();
}