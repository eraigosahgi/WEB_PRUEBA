
//DevExpress.localization.locale(navigator.language);

var NivelEvento = [];
var Agregar = false;
var Editar = false;
var Eliminar = false;
var CodigoNivelEventoGlobal;
//MODIFICAR CODIGO DE PERMISO SEGUN EL CASO
var codpermiso_NivelEvento = "27107014";

NivelEvento_Storage = [];
AlmacenNivelEvento = new DevExpress.data.ArrayStore({
    key: "IntIdNivel",
    data: NivelEvento_Storage
});

app.controller('ConsultaNivelEventoController', function ConsultaNivelEventoController($scope, $rootScope, $location, SrvNivelEvento) {

    Maestro_NivelEvento_Obtener();

    function Maestro_NivelEvento_Obtener() {

        $("#gridNivelEvento").dxDataGrid({});
        NivelEvento_Storage = [];
        AlmacenNivelEvento = new DevExpress.data.ArrayStore({
            key: "IntIdNivel",
            data: NivelEvento_Storage,
            onPush: function (changes) {
                $("#gridNivelEvento").dxDataGrid("instance").refresh();
            },
        });
        SrvNivelEvento.Obtener().then(function (response) {
            $rootScope.consultarNivelEvento(response);
        });
    }

    $scope.CodigoNivelEvento;
    //Consultar NivelEvento
    $rootScope.consultarNivelEvento = function (data) {

        Agregar = data.Ingresar;
        Editar = data.Editar;
        Eliminar = data.Eliminar;

        data = data.Datos;
        NivelEvento = data;
        $rootScope.cargarNivelEvento(NivelEvento);
        $("#gridNivelEvento").dxDataGrid({
            dataSource: {
                store: AlmacenNivelEvento,
                reshapeOnPush: true,
                pushAggregationTimeout: 100,
            },
            "export": {
                enabled: true,
                fileName: "NivelEvento",
                id: "BtnExportar",
                allowExportSelectedData: false, texts: { exportAll: "Exportar a Excel" }
            },
            rowAlternationEnabled: true,
            showRowLines: true,
            showColumnLines: true,
            showBorders: true,
            focusedRowEnabled: true,
            key: ["IntIdNivel"],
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
                            Maestro_NivelEvento_Obtener();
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
				            NivelEventoIrAGestion();
				            $rootScope.nuevaNivelEvento();
				        }
				    }
				})
            },
            onFocusedRowChanged: function (e) {
                try {
                    CodigoNivelEventoGlobal = e.row.key;
                } catch (e) {
                    $("#gridNivelEvento").dxDataGrid("instance").refresh();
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
							            NivelEventoIrAGestion();
							            $rootScope.editarNivelEvento(options.data);
							        }
							    }).removeClass("dx-button dx-button-normal dx-widget")
					    )
					    .append(
							    $("<a style='display: inline-block; text-decoration: none; visibility:" + Eliminar + "' class='dx-link dx-link-delete dx-icon-trash'></a>&nbsp;&nbsp;").dxButton({
							        elementAttr: { title: "Eliminar" },
							        elementAttr: { title: "Eliminar" },
							        onClick: function () {
							            //Eliminar
							            LoadSwalConfirm('error', 'Proceso', '¿Desea eliminar el registro ' + options.data.IntIdNivel + '?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.EliminarNivelEvento, options.data.IntIdNivel);
							        }
							    }).removeClass("dx-button dx-button-normal dx-widget")
					    )
						    .append($(""))
						    .appendTo(container);
			        }
			    },
				{
				    caption: 'Código',
                    dataType: 'number',
				    dataField: 'IntIdNivel'
				},
                {
                    caption: 'Descripción',
                    dataType: 'string',
                    dataField: 'StrDescripcion'
                },
                {
                    caption: 'Activo',
                    dataType: 'boolean',
                    dataField: 'IntEstado'
                },
                {
                    caption: 'Visible',
                    dataType: 'boolean',
                    dataField: 'IntVisibilidad'
                },

            ]
        });
    }

    //Eliminar NivelEvento
    $rootScope.EliminarNivelEvento = function (NivelEvento) {
        SrvNivelEvento.Eliminar(NivelEvento).then(function (data) {
            AlmacenNivelEvento.push([{
                type: "remove",
                key: NivelEvento
            }]);

            DevExpress.ui.notify("Registro eliminado con éxito", 'success', 3000);
        });
    }

    // Botón actualizar
    $("#BtnActualizarNivelEvento").dxButton({
        icon: "refresh", elementAttr: { title: "Actualizar" },
        onClick: function (e) {
            Maestro_NivelEvento_Obtener();
        }
    });

    //Carga los Datos al array
    $rootScope.cargarNivelEvento = function (data) {
        if (data != "") {
            data.forEach(function (d) {
                NivelEvento_Storage = d;
                AlmacenNivelEvento.push([{ type: "insert", data: NivelEvento_Storage }]);
            });
        }
        //$("#gridNivelEvento").dxDataGrid("instance").refresh();
    }
});

//Controlador de gestión de la NivelEvento
app.controller('GestionNivelEventoController', function GestionNivelEventoController($scope, $rootScope, $location, SrvComboTabla, SrvListaGenerica, SrvNivelEvento) {

    var Datos_NivelEvento_IntIdNivel,
        Datos_NivelEvento_StrDescripcion,
        Datos_NivelEvento_IntEstado,
        Datos_NivelEvento_IntVisibilidad,


		Proceso = "Nuevo";

    var ValidarGestionNivelEvento = "ValidarGestionNivelEvento";
    $("#validacion_NivelEvento").dxValidationSummary(
	{
	    validationGroup: ValidarGestionNivelEvento
	});

    // Código
    $('#txtNivelEvento_IntIdNivel').dxNumberBox({
        tabIndex: codpermiso_NivelEvento + '0',
        accessKey: 'NivelEvento_IntIdNivel',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_NivelEvento_IntIdNivel = data.value;

            // Validar campo vacío
            if (Datos_NivelEvento_IntIdNivel == '' || Datos_NivelEvento_IntIdNivel == null) {
                $('#txtNivelEvento_IntIdNivel').dxNumberBox({}).dxValidator({
                    validationGroup: ValidarGestionNivelEvento,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Código requerido.'
                    },
                    ]
                });
            }
        },
        //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
        onFocusOut: function (data) {
            if (Proceso == 'Nuevo') {
                MaestroExiste_v2(AlmacenNivelEvento, 'IntIdNivel', data.component._changedValue, 'NivelEvento');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionNivelEvento,
        validationRules: [
        {
            type: 'required',
            message: 'Código requerido.'
        },
        ]
    });

    $('#txtNivelEvento_StrDescripcion').dxTextBox({
        tabIndex: codpermiso_NivelEvento + '1',
        accessKey: 'NivelEvento_StrDescripcion',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_NivelEvento_StrDescripcion = data.value;

            // Validar campo vacío
            if (Datos_NivelEvento_StrDescripcion == '' || Datos_NivelEvento_StrDescripcion == null) {
                $('#txtNivelEvento_StrDescripcion').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionNivelEvento,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Descripción requerida.'
                    },
                    {
                        type: "stringLength",
                        max: 50,
                        min: 1,
                        message: "Descripción permite máximo 50 caracteres."
                    }
                    ]
                });
            }
        },
        //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
        onFocusOut: function (data) {
            if (Proceso == 'Nuevo') {
                MaestroExiste_v2(AlmacenNivelEvento, 'StrDescripcion', data.component._changedValue, 'NivelEvento');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionNivelEvento,
        validationRules: [
        {
            type: 'required',
            message: 'Descripción requerida.'
        },
        {
            type: "stringLength",
            max: 50,
            min: 1,
            message: "Descripción permite máximo 50 caracteres."
        }
        ]
    });

    $('#txtNivelEvento_IntEstado').dxCheckBox({
        tabIndex: codpermiso_NivelEvento + '2',
        accessKey: 'NivelEvento_IntEstado',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_NivelEvento_IntEstado = data.value;

            // Validar campo vacío
            if (Datos_NivelEvento_IntEstado == '' || Datos_NivelEvento_IntEstado == null) {
                $('#txtNivelEvento_IntEstado').dxCheckBox({}).dxValidator({
                    validationGroup: ValidarGestionNivelEvento
                });
            }
        },
        //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
        onFocusOut: function (data) {
            if (Proceso == 'Nuevo') {
                MaestroExiste_v2(AlmacenNivelEvento, 'IntEstado', data.component._changedValue, 'NivelEvento');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionNivelEvento
    });

    $('#txtNivelEvento_IntVisibilidad').dxCheckBox({
        tabIndex: codpermiso_NivelEvento + '3',
        accessKey: 'NivelEvento_IntVisibilidad',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_NivelEvento_IntVisibilidad = data.value;

            // Validar campo vacío
            if (Datos_NivelEvento_IntVisibilidad == '' || Datos_NivelEvento_IntVisibilidad == null) {
                $('#txtNivelEvento_IntVisibilidad').dxCheckBox({}).dxValidator({
                    validationGroup: ValidarGestionNivelEvento
                });
            }
        },
        //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
        onFocusOut: function (data) {
            if (Proceso == 'Nuevo') {
                MaestroExiste_v2(AlmacenNivelEvento, 'IntVisibilidad', data.component._changedValue, 'NivelEvento');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionNivelEvento
    });



    // Botón Guardar
    $("#BtnGuardarNivelEvento").dxButton({
        tabIndex: codpermiso_NivelEvento + '4',
        icon: 'save',
        text: "Guardar",
        type: "default",
        validationGroup: ValidarGestionNivelEvento,
        onClick: function (e) {
            // Validar campo vacío
            if (Datos_NivelEvento_IntIdNivel == '' || Datos_NivelEvento_IntIdNivel == null) {
                $('#txtNivelEvento_IntIdNivel').dxNumberBox({}).dxValidator({
                    validationGroup: ValidarGestionNivelEvento,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Código requerido.'
                    },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_NivelEvento_StrDescripcion == '' || Datos_NivelEvento_StrDescripcion == null) {
                $('#txtNivelEvento_StrDescripcion').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionNivelEvento,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Descripción requerida.'
                    },
                    {
                        type: "stringLength",
                        max: 50,
                        min: 1,
                        message: "Descripción permite máximo 50 caracteres."
                    }
                    ]
                });
            }

            var result = e.validationGroup.validate();
            if (result.isValid) {
                GuardarNivelEvento();
            }
        }
    });

    // Guardar NivelEvento
    function GuardarNivelEvento() {
        //Nuevo
        if (Proceso == "Nuevo") {

            if (Datos_NivelEvento_IntEstado == true) {
                Datos_NivelEvento_IntEstado = 1;
            } else {
                Datos_NivelEvento_IntEstado = 0;
            }

            if (Datos_NivelEvento_IntVisibilidad == true) {
                Datos_NivelEvento_IntVisibilidad = 1;
            } else {
                Datos_NivelEvento_IntVisibilidad = 0;
            }

            var ObjNivelEvento = ({
                IntIdNivel: Datos_NivelEvento_IntIdNivel,
                StrDescripcion: Datos_NivelEvento_StrDescripcion,
                IntEstado: Datos_NivelEvento_IntEstado,
                IntVisibilidad: Datos_NivelEvento_IntVisibilidad,

            });

            SrvNivelEvento.Guardar(ObjNivelEvento).then(function (data) {
                data = data.Datos;
                var NuevaNivelEvento = [{
                    IntIdNivel: data.IntIdNivel,
                    StrDescripcion: data.StrDescripcion,
                    IntEstado: data.IntEstado,
                    IntVisibilidad: data.IntVisibilidad,

                }];

                CodigoNivelEventoGlobal = data.IntIdNivel;
                $rootScope.cargarNivelEvento(NuevaNivelEvento);
                FocoRegistro(data.IntIdNivel);
                //$("#gridNivelEvento").dxDataGrid("instance").refresh();
                //$("#gridNivelEvento").dxDataGrid("instance").focus();

                NivelEventoIrAConsulta();
                LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
            }
			, function (response) {
			    $('#NivelEvento_IntIdNivel').focus();
			}
			);
        }

        //Editar
        if (Proceso == "Editar") {

            if (Datos_NivelEvento_IntEstado == true) {
                Datos_NivelEvento_IntEstado = 1;
            } else {
                Datos_NivelEvento_IntEstado = 0;
            }

            if (Datos_NivelEvento_IntVisibilidad == true) {
                Datos_NivelEvento_IntVisibilidad = 1;
            } else {
                Datos_NivelEvento_IntVisibilidad = 0;
            }

            var ObjNivelEvento = ({
                IntIdNivel: Datos_NivelEvento_IntIdNivel,
                StrDescripcion: Datos_NivelEvento_StrDescripcion,
                IntEstado: Datos_NivelEvento_IntEstado,
                IntVisibilidad: Datos_NivelEvento_IntVisibilidad,

            });

            SrvNivelEvento.Editar(ObjNivelEvento, CodigoNivelEventoGlobal).then(function (data) {
                data = data.Datos;
                var NivelEventoActualizada = {
                    IntIdNivel: data.IntIdNivel,
                    StrDescripcion: data.StrDescripcion,
                    IntEstado: data.IntEstado,
                    IntVisibilidad: data.IntVisibilidad,

                };

                //Si solo cambio datos de la NivelEvento, entonces solo hacemos update
                AlmacenNivelEvento.push([{
                    type: "update",
                    key: CodigoNivelEventoGlobal,
                    data: NivelEventoActualizada
                }]);

                CodigoNivelEventoGlobal = data.IntIdNivel;
                limpiarNivelEvento();
                FocoRegistro(data.IntIdNivel);
                //$("#gridNivelEvento").dxDataGrid("instance").refresh();
                //$("#gridNivelEvento").dxDataGrid("instance").focus();
                LoadSwalBasic('success', 'Notificación', 'Registro actualizado correctamente.', 'btn btn-success', 'Aceptar');

                NivelEventoIrAConsulta();
            }, function (response) {
                $('#NivelEvento_IntIdNivel').focus();
            });
        }

    }

    function FocoRegistro(registro) {
        setTimeout(function () {
            $("#gridNivelEvento").dxDataGrid({ focusedRowKey: registro });
        }, 500);
    }

    //Nuevo
    $rootScope.nuevaNivelEvento = function () {
        // Limpiar formulario
        limpiarNivelEvento();

        Proceso = "Nuevo";

        $('input[accesskey="NivelEvento_IntIdNivel"]').attr('id', 'NivelEvento_IntIdNivel');
        $('#NivelEvento_IntIdNivel').focus();

    }

    //Editar
    $rootScope.editarNivelEvento = function (data) {
        CodigoNivelEventoGlobal = data.IntIdNivel;
        //MODIFICAR EL SEGUNDO PARAMETRO SEGUN SEA EL CASO (BLOQUEO)
        Set_NivelEvento_IntIdNivel(data.IntIdNivel, true);
        Set_NivelEvento_StrDescripcion(data.StrDescripcion, false);
        Set_NivelEvento_IntEstado(data.IntEstado, false);
        Set_NivelEvento_IntVisibilidad(data.IntVisibilidad, false);


        Proceso = "Editar";

        //MODIFICAR "CONTROLADOR_CAMPO" por el campo siguiente que debe tener el focus al editar
        $('input[accesskey="NivelEvento_StrDescripcion"]').attr('id', 'NivelEvento_StrDescripcion');
        $('#NivelEvento_StrDescripcion').focus();

    }

    // Función para limpiar el formulario de NivelEvento
    limpiarNivelEvento = function () {
        //AGREGAR EL PARAMETRO FALSE SI SE DESEA DESBLOQUEAR
        Set_NivelEvento_IntIdNivel('', false);
        Set_NivelEvento_StrDescripcion('', false);
        Set_NivelEvento_IntEstado('', false);
        Set_NivelEvento_IntVisibilidad('', false);


        Proceso = "Nuevo";
        $('.validation-summary-errors').remove();
    }

    $("#BtnCancelarNivelEvento").dxButton({
        tabIndex: codpermiso_NivelEvento + '5',
        icon: "close",
        text: "Cerrar",
        type: "normal",
        onClick: function (e) {
            NivelEventoIrAConsulta();
        }
    });

    document.addEventListener('keyup', function (evt) {
        //Validamos tecla F2 para actualizar
        if (evt.key == 'F2' && Editar == "visibility") {
            //Validamos si la clave primaria del maestro esta llena
            if (CodigoNivelEventoGlobal != undefined && CodigoNivelEventoGlobal != "") {
                AlmacenNivelEvento.byKey(CodigoNivelEventoGlobal).done(function (data) {
                    NivelEventoIrAGestion();
                    $rootScope.editarNivelEvento(data);
                }).fail(function (error) {
                    console.log(error);
                });
            }
        }
    });
});

// Funciones para asignar valores a los campos
function Set_NivelEvento_IntIdNivel(IntIdNivel_NivelEvento, deshabilitado) {
    $('#txtNivelEvento_IntIdNivel').dxNumberBox({ value: IntIdNivel_NivelEvento, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_NivelEvento_StrDescripcion(StrDescripcion_NivelEvento, deshabilitado) {
    $('#txtNivelEvento_StrDescripcion').dxTextBox({ value: StrDescripcion_NivelEvento, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_NivelEvento_IntEstado(IntEstado_NivelEvento, deshabilitado) {
    $('#txtNivelEvento_IntEstado').dxCheckBox({ value: IntEstado_NivelEvento, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_NivelEvento_IntVisibilidad(IntVisibilidad_NivelEvento, deshabilitado) {
    $('#txtNivelEvento_IntVisibilidad').dxCheckBox({ value: IntVisibilidad_NivelEvento, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}



// Mostrar lista de NivelEvento
function NivelEventoIrAConsulta() {
    $("#PnlGridNivelEvento").show();
    $("#PnlGestionNivelEvento").hide();
}

// Mostrar formulario de gestión de NivelEvento
function NivelEventoIrAGestion() {
    $("#PnlGridNivelEvento").hide();
    $("#PnlGestionNivelEvento").show();
}
