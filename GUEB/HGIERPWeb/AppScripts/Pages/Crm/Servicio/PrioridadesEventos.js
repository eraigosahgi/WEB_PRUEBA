
//DevExpress.localization.locale(navigator.language);

var PrioridadesEventos = [];
var Agregar = false;
var Editar = false;
var Eliminar = false;
var CodigoPrioridadesEventosGlobal;
//MODIFICAR CODIGO DE PERMISO SEGUN EL CASO
var codpermiso_PrioridadesEventos = "1";

PrioridadesEventos_Storage = [];
AlmacenPrioridadesEventos = new DevExpress.data.ArrayStore({
    key: "IntIdCodigo",
    data: PrioridadesEventos_Storage
});

app.controller('ConsultaPrioridadesEventosController', function ConsultaPrioridadesEventosController($scope, $rootScope, $location, SrvPrioridadesEventos) {

    Maestro_PrioridadesEventos_Obtener();

    function Maestro_PrioridadesEventos_Obtener() {

        $("#gridPrioridadesEventos").dxDataGrid({});
        PrioridadesEventos_Storage = [];
        AlmacenPrioridadesEventos = new DevExpress.data.ArrayStore({
            key: "IntIdCodigo",
            data: PrioridadesEventos_Storage,
            onPush: function (changes) {
                $("#gridPrioridadesEventos").dxDataGrid("instance").refresh();
            },
        });
        SrvPrioridadesEventos.Obtener().then(function (response) {
            $rootScope.consultarPrioridadesEventos(response);
        });
    }

    $scope.CodigoPrioridadesEventos;
    //Consultar PrioridadesEventos
    $rootScope.consultarPrioridadesEventos = function (data) {

        Agregar = data.Ingresar;
        Editar = data.Editar;
        Eliminar = data.Eliminar;

        data = data.Datos;
        PrioridadesEventos = data;
        $rootScope.cargarPrioridadesEventos(PrioridadesEventos);
        $("#gridPrioridadesEventos").dxDataGrid({
            dataSource: {
                store: AlmacenPrioridadesEventos,
                reshapeOnPush: true,
                pushAggregationTimeout: 100,
            },
            "export": {
                enabled: true,
                fileName: "PrioridadesEventos",
                id: "BtnExportar",
                allowExportSelectedData: false, texts: { exportAll: "Exportar a Excel" }
            },
            rowAlternationEnabled: true,
            showRowLines: true,
            showColumnLines: true,
            showBorders: true,
            focusedRowEnabled: true,
            key: ["IntIdCodigo"],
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
            onToolbarPreparing: function (e) {
                var dataGrid = e.component;

                e.toolbarOptions.items.unshift({
                    location: "after",
                    widget: "dxButton",
                    options: {
                        icon: "refresh", elementAttr: { title: "Actualizar" },
                        onClick: function () {
                            Maestro_PrioridadesEventos_Obtener();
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
				            PrioridadesEventosIrAGestion();
				            $rootScope.nuevaPrioridadesEventos();
				        }
				    }
				})
            },
            onFocusedRowChanged: function (e) {
                try {
                    CodigoPrioridadesEventosGlobal = e.row.key;
                } catch (e) {
                    $("#gridPrioridadesEventos").dxDataGrid("instance").refresh();
                }
            },
            columns: [
			    {
			        caption: "Gestión",
			        width: 51,
			        showInColumnChooser: false,
			        allowExporting: false,
			        cellTemplate: function (container, options) {

			            Editar = (Editar == true || Editar == "visibility") ? "visibility" : "hidden";
			            Eliminar = (Eliminar == true || Eliminar == "visibility") ? "visibility" : "hidden";

			            $("<div>")
						    .append(
							    $("<a style='display: inline-block; text-decoration: none;  margin-right:10px; text-decoration: none; visibility:" + Editar + " '  title='Editar' class='dx-link dx-link-edit dx-icon-edit' ></a>&nbsp;&nbsp; ").dxButton({
							        elementAttr: { title: "Editar" },
							        onClick: function () {
							            PrioridadesEventosIrAGestion();
							            $rootScope.editarPrioridadesEventos(options.data);
							        }
							    }).removeClass("dx-button dx-button-normal dx-widget")
					    )
					    .append(
							    $("<a style='display: inline-block; text-decoration: none; visibility:" + Eliminar + "' class='dx-link dx-link-delete dx-icon-trash'></a>&nbsp;&nbsp;").dxButton({
							        elementAttr: { title: "Eliminar" },
							        elementAttr: { title: "Eliminar" },
							        onClick: function () {
							            //Eliminar
							            LoadSwalConfirm('error', 'Proceso', '¿Desea eliminar el registro ' + options.data.IntIdCodigo + '?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.EliminarPrioridadesEventos, options.data.IntIdCodigo);
							        }
							    }).removeClass("dx-button dx-button-normal dx-widget")
					    )
						    .append($(""))
						    .appendTo(container);
			        }
			    },
				{
				    caption: 'Código',
				    dataField: 'IntIdCodigo',
				    dataType: 'string'
				},
                {
                    caption: 'Descripción',
                    dataField: 'StrDescripcion',
                    dataType: 'string'
                },
                {
                    caption: 'Color',
                    dataField: 'IntColor',
                    alignment: 'center',
                    cellTemplate: colorcelda
                }
            ]
        });
    }

    //Eliminar PrioridadesEventos
    $rootScope.EliminarPrioridadesEventos = function (PrioridadesEventos) {
        SrvPrioridadesEventos.Eliminar(PrioridadesEventos).then(function (data) {
            AlmacenPrioridadesEventos.push([{
                type: "remove",
                key: PrioridadesEventos
            }]);

            DevExpress.ui.notify("Registro eliminado con éxito", 'success', 3000);
        });
    }

    // Botón actualizar
    $("#BtnActualizarPrioridadesEventos").dxButton({
        icon: "refresh", elementAttr: { title: "Actualizar" },
        onClick: function (e) {
            Maestro_PrioridadesEventos_Obtener();
        }
    });

    //Carga los Datos al array
    $rootScope.cargarPrioridadesEventos = function (data) {
        if (data != "") {
            data.forEach(function (d) {
                PrioridadesEventos_Storage = d;
                AlmacenPrioridadesEventos.push([{ type: "insert", data: PrioridadesEventos_Storage }]);
            });
        }
        //$("#gridPrioridadesEventos").dxDataGrid("instance").refresh();
    }

    var colorcelda = function (container, options) {

        var color = options.data.IntColor;

        $("<div class='d-inline-flex justify-content-center align-items-center'>")
            .append(
                $("<div title='" + color + "' style='height: 20px; width: 20px; border-radius: 50%; background-color:" + color + ";'>")
            )
            .appendTo(container);
    }
});

//Controlador de gestión de la PrioridadesEventos
app.controller('GestionPrioridadesEventosController', function GestionPrioridadesEventosController($scope, $rootScope, $location, SrvComboTabla, SrvListaGenerica, SrvPrioridadesEventos) {

    var Datos_PrioridadesEventos_IntIdCodigo,
        Datos_PrioridadesEventos_StrDescripcion,
        Datos_PrioridadesEventos_IntColor,


		Proceso = "Nuevo";

    var ValidarGestionPrioridadesEventos = "ValidarGestionPrioridadesEventos";
    $("#validacion_PrioridadesEventos").dxValidationSummary(
	{
	    validationGroup: ValidarGestionPrioridadesEventos
	});

    // Código
    $('#txtPrioridadesEventos_IntIdCodigo').dxNumberBox({
        tabIndex: codpermiso_PrioridadesEventos + '0',
        accessKey: 'PrioridadesEventos_IntIdCodigo',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_PrioridadesEventos_IntIdCodigo = data.value;

            // Validar campo vacío
            if (Datos_PrioridadesEventos_IntIdCodigo == '' || Datos_PrioridadesEventos_IntIdCodigo == null || Datos_PrioridadesEventos_IntIdCodigo > 50) {
                $('#txtPrioridadesEventos_IntIdCodigo').dxNumberBox({}).dxValidator({
                    validationGroup: ValidarGestionPrioridadesEventos,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Código requerido.'
                    }
                    ]
                });
            }
        },
        //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
        onFocusOut: function (data) {
            if (Proceso == 'Nuevo') {
                MaestroExiste_v2(AlmacenPrioridadesEventos, 'IntIdCodigo', data.component._changedValue, 'PrioridadesEventos');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionPrioridadesEventos,
        validationRules: [
        {
            type: 'required',
            message: 'Código requerido.'
        }
        ]
    });

    $('#txtPrioridadesEventos_StrDescripcion').dxTextBox({
        tabIndex: codpermiso_PrioridadesEventos + '1',
        accessKey: 'PrioridadesEventos_StrDescripcion',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_PrioridadesEventos_StrDescripcion = data.value;

            // Validar campo vacío
            if (Datos_PrioridadesEventos_StrDescripcion == '' || Datos_PrioridadesEventos_StrDescripcion == null || Datos_PrioridadesEventos_StrDescripcion > 50) {
                $('#txtPrioridadesEventos_StrDescripcion').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionPrioridadesEventos
                });
            }
        },
    }).dxValidator({
        validationGroup: ValidarGestionPrioridadesEventos
    });

    $('#txtPrioridadesEventos_IntColor').dxColorBox({
        tabIndex: codpermiso_PrioridadesEventos + '2',
        accessKey: 'PrioridadesEventos_Color',
        value: 'rgba(255, 255, 255, 1)',
        editAlphaChannel: true,
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_PrioridadesEventos_IntColor = (data.value == "") ? "rgba(255, 255, 255, 1)" : data.value;
            // Validar campo vacío
            if (Datos_PrioridadesEventos_IntColor == '' || Datos_PrioridadesEventos_IntColor == null) {
                $('#txtPrioridadesEventos_IntColor').dxColorBox({}).dxValidator({
                    validationGroup: ValidarGestionPrioridadesEventos,
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Color requerido.'
                    }
                    ]
                });
            }
        },
    }).dxValidator({
        validationGroup: ValidarGestionPrioridadesEventos,
        validationRules: [
        {
            type: 'required',
            message: 'Color requerido.'
        }
        ]
    });

    // Botón Guardar
    $("#BtnGuardarPrioridadesEventos").dxButton({
        tabIndex: codpermiso_PrioridadesEventos + '4',
        icon: 'save',
        text: "Guardar",
        type: "default",
        validationGroup: ValidarGestionPrioridadesEventos,
        onClick: function (e) {
            // Validar campo vacío
            if (Datos_PrioridadesEventos_IntIdCodigo == '' || Datos_PrioridadesEventos_IntIdCodigo == null) {
                $('#txtPrioridadesEventos_IntIdCodigo').dxNumberBox({}).dxValidator({
                    validationGroup: ValidarGestionPrioridadesEventos,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Código requerido.'
                    }
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_PrioridadesEventos_IntColor == '' || Datos_PrioridadesEventos_IntColor == null) {
                $('#txtPrioridadesEventos_IntColor').dxColorBox({}).dxValidator({
                    validationGroup: ValidarGestionPrioridadesEventos,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Color requerido.'
                    },
                    ]
                });
            }

            var result = e.validationGroup.validate();
            if (result.isValid) {
                GuardarPrioridadesEventos();
            }
        }
    });

    // Guardar PrioridadesEventos
    function GuardarPrioridadesEventos() {
        //Nuevo
        if (Proceso == "Nuevo") {

            var ObjPrioridadesEventos = ({
                IntIdCodigo: Datos_PrioridadesEventos_IntIdCodigo,
                StrDescripcion: Datos_PrioridadesEventos_StrDescripcion,
                IntColor: Datos_PrioridadesEventos_IntColor,

            });

            SrvPrioridadesEventos.Guardar(ObjPrioridadesEventos).then(function (data) {
                data = data.Datos;
                var NuevaPrioridadesEventos = [{
                    IntIdCodigo: data.IntIdCodigo,
                    StrDescripcion: data.StrDescripcion,
                    IntColor: data.IntColor,

                }];

                CodigoPrioridadesEventosGlobal = data.IntIdCodigo;
                $rootScope.cargarPrioridadesEventos(NuevaPrioridadesEventos);
                FocoRegistro(data.IntIdCodigo);
                //$("#gridPrioridadesEventos").dxDataGrid("instance").refresh();
                //$("#gridPrioridadesEventos").dxDataGrid("instance").focus();

                PrioridadesEventosIrAConsulta();
                LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
            }
			, function (response) {
			    $('#PrioridadesEventos_IntIdCodigo').focus();
			}
			);
        }

        //Editar
        if (Proceso == "Editar") {

            var ObjPrioridadesEventos = ({
                IntIdCodigo: Datos_PrioridadesEventos_IntIdCodigo,
                StrDescripcion: Datos_PrioridadesEventos_StrDescripcion,
                IntColor: Datos_PrioridadesEventos_IntColor,

            });

            SrvPrioridadesEventos.Editar(ObjPrioridadesEventos, CodigoPrioridadesEventosGlobal).then(function (data) {
                data = data.Datos;
                var PrioridadesEventosActualizada = {
                    IntIdCodigo: data.IntIdCodigo,
                    StrDescripcion: data.StrDescripcion,
                    IntColor: data.IntColor,
                };

                //Si solo cambio datos de la PrioridadesEventos, entonces solo hacemos update
                AlmacenPrioridadesEventos.push([{
                    type: "update",
                    key: CodigoPrioridadesEventosGlobal,
                    data: PrioridadesEventosActualizada
                }]);

                CodigoPrioridadesEventosGlobal = data.IntIdCodigo;
                limpiarPrioridadesEventos();
                FocoRegistro(data.IntIdCodigo);
                //$("#gridPrioridadesEventos").dxDataGrid("instance").refresh();
                //$("#gridPrioridadesEventos").dxDataGrid("instance").focus();
                LoadSwalBasic('success', 'Notificación', 'Registro actualizado correctamente.', 'btn btn-success', 'Aceptar');

                PrioridadesEventosIrAConsulta();
            }, function (response) {
                $('#PrioridadesEventos_StrDescripcion').focus();
            });
        }

    }

    function FocoRegistro(registro) {
        setTimeout(function () {
            $("#gridPrioridadesEventos").dxDataGrid({ focusedRowKey: registro });
        }, 500);
    }

    //Nuevo
    $rootScope.nuevaPrioridadesEventos = function () {
        // Limpiar formulario
        limpiarPrioridadesEventos();

        Proceso = "Nuevo";

        $('input[accesskey="PrioridadesEventos_IntIdCodigo"]').attr('id', 'PrioridadesEventos_IntIdCodigo');
        $('#PrioridadesEventos_IntIdCodigo').focus();

    }

    //Editar
    $rootScope.editarPrioridadesEventos = function (data) {
        CodigoPrioridadesEventosGlobal = data.IntIdCodigo;
        //MODIFICAR EL SEGUNDO PARAMETRO SEGUN SEA EL CASO (BLOQUEO)
        Set_PrioridadesEventos_IntIdCodigo(data.IntIdCodigo, true);
        Set_PrioridadesEventos_StrDescripcion(data.StrDescripcion, false);
        Set_PrioridadesEventos_IntColor(data.IntColor, false);

        Proceso = "Editar";

        //MODIFICAR "CONTROLADOR_CAMPO" por el campo siguiente que debe tener el focus al editar
        $('input[accesskey="PrioridadesEventos_StrDescripcion"]').attr('id', 'PrioridadesEventos_StrDescripcion');
        $('#PrioridadesEventos_StrDescripcion').focus();

    }

    // Función para limpiar el formulario de PrioridadesEventos
    limpiarPrioridadesEventos = function () {
        //AGREGAR EL PARAMETRO FALSE SI SE DESEA DESBLOQUEAR
        Set_PrioridadesEventos_IntIdCodigo('', false);
        Set_PrioridadesEventos_StrDescripcion('', false);
        Set_PrioridadesEventos_IntColor('rgba(255, 255, 255, 1)', false);

        Proceso = "Nuevo";
        $('.validation-summary-errors').remove();
    }

    $("#BtnCancelarPrioridadesEventos").dxButton({
        tabIndex: codpermiso_PrioridadesEventos + '5',
        icon: "close",
        text: "Cerrar",
        type: "normal",
        onClick: function (e) {
            PrioridadesEventosIrAConsulta();
        }
    });

    document.addEventListener('keyup', function (evt) {
        //Validamos tecla F2 para actualizar
        if (evt.key == 'F2' && Editar == "visibility") {
            //Validamos si la clave primaria del maestro esta llena
            if (CodigoPrioridadesEventosGlobal != undefined && CodigoPrioridadesEventosGlobal != "") {
                AlmacenPrioridadesEventos.byKey(CodigoPrioridadesEventosGlobal).done(function (data) {
                    PrioridadesEventosIrAGestion();
                    $rootScope.editarPrioridadesEventos(data);
                }).fail(function (error) {
                    console.log(error);
                });
            }
        }
    });
});

// Funciones para asignar valores a los campos
function Set_PrioridadesEventos_IntIdCodigo(IntIdCodigo_PrioridadesEventos, deshabilitado) {
    $('#txtPrioridadesEventos_IntIdCodigo').dxNumberBox({ value: IntIdCodigo_PrioridadesEventos, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_PrioridadesEventos_StrDescripcion(StrDescripcion_PrioridadesEventos, deshabilitado) {
    $('#txtPrioridadesEventos_StrDescripcion').dxTextBox({ value: StrDescripcion_PrioridadesEventos, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_PrioridadesEventos_IntColor(Color_PrioridadesEventos, deshabilitado) {
    $('#txtPrioridadesEventos_IntColor').dxColorBox({ value: Color_PrioridadesEventos, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

// Mostrar lista de PrioridadesEventos
function PrioridadesEventosIrAConsulta() {
    $("#PnlGridPrioridadesEventos").show();
    $("#PnlGestionPrioridadesEventos").hide();
}

// Mostrar formulario de gestión de PrioridadesEventos
function PrioridadesEventosIrAGestion() {
    $("#PnlGridPrioridadesEventos").hide();
    $("#PnlGestionPrioridadesEventos").show();
}
