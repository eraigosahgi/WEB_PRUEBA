
//DevExpress.localization.locale(navigator.language);

var Diagnosticos = [];
var Agregar = false;
var Editar = false;
var Eliminar = false;
var CodigoDiagnosticosGlobal;
//MODIFICAR CODIGO DE PERMISO SEGUN EL CASO
var codpermiso_Diagnosticos = "2710704";

Diagnosticos_Storage = [];
AlmacenDiagnosticos = new DevExpress.data.ArrayStore({
    key: "StrIdDiagnostico",
    data: Diagnosticos_Storage
});

app.controller('ConsultaDiagnosticosController', function ConsultaDiagnosticosController($scope, $rootScope, $location, SrvDiagnosticos) {

    Maestro_Diagnosticos_Obtener();

    function Maestro_Diagnosticos_Obtener() {

        $("#gridDiagnosticos").dxDataGrid({});
        Diagnosticos_Storage = [];
        AlmacenDiagnosticos = new DevExpress.data.ArrayStore({
            key: "StrIdDiagnostico",
            data: Diagnosticos_Storage,
            onPush: function (changes) {
                $("#gridDiagnosticos").dxDataGrid("instance").refresh();
            },
        });
        SrvDiagnosticos.Obtener().then(function (response) {
            $rootScope.consultarDiagnosticos(response);
        });
    }

    $scope.CodigoDiagnosticos;
    //Consultar Diagnosticos
    $rootScope.consultarDiagnosticos = function (data) {

        Agregar = data.Ingresar;
        Editar = data.Editar;
        Eliminar = data.Eliminar;

        data = data.Datos;
        Diagnosticos = data;
        $rootScope.cargarDiagnosticos(Diagnosticos);
        $("#gridDiagnosticos").dxDataGrid({
            dataSource: {
                store: AlmacenDiagnosticos,
                reshapeOnPush: true,
                pushAggregationTimeout: 100,
            },
            "export": {
                enabled: true,
                fileName: "Diagnosticos",
                id: "BtnExportar",
                allowExportSelectedData: false, texts: { exportAll: "Exportar a Excel" }
            },
            rowAlternationEnabled: true,
            showRowLines: true,
            showColumnLines: true,
            showBorders: true,
            focusedRowEnabled: true,
            key: ["StrIdDiagnostico"],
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
                            Maestro_Diagnosticos_Obtener();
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
				            DiagnosticosIrAGestion();
				            $rootScope.nuevaDiagnosticos();
				        }
				    }
				})
            },
            onFocusedRowChanged: function (e) {
                try {
                    CodigoDiagnosticosGlobal = e.row.key;
                } catch (e) {
                    $("#gridDiagnosticos").dxDataGrid("instance").refresh();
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
							            DiagnosticosIrAGestion();
							            $rootScope.editarDiagnosticos(options.data);
							        }
							    }).removeClass("dx-button dx-button-normal dx-widget")
					    )
					    .append(
							    $("<a style='display: inline-block; text-decoration: none; visibility:" + Eliminar + "' class='dx-link dx-link-delete dx-icon-trash'></a>&nbsp;&nbsp;").dxButton({
							        elementAttr: { title: "Eliminar" },
							        elementAttr: { title: "Eliminar" },
							        onClick: function () {
							            //Eliminar
							            LoadSwalConfirm('error', 'Proceso', '¿Desea eliminar el registro ' + options.data.StrIdDiagnostico + '?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.EliminarDiagnosticos, options.data.StrIdDiagnostico);
							        }
							    }).removeClass("dx-button dx-button-normal dx-widget")
					    )
						    .append($(""))
						    .appendTo(container);
			        }
			    },
				{
				    caption: 'Código',
                    dataType: 'string',
				    dataField: 'StrIdDiagnostico'
				},
                {
                    caption: 'Descripción',
                    dataType: 'string',
                    dataField: 'StrDescripcion'
                },
                {
                    caption: 'IntTipo',
                    dataType: 'number',
                    dataField: 'IntTipo',
                    lookup: {
                        dataSource: listaDiagnosticos,
                        valueExpr: 'ID',
                        displayExpr: 'ID'
                    }
                },
                {
                    caption: 'StrObservacion',
                    dataType: 'string',
                    dataField: 'StrObservacion'
                },

            ]
        });
    }

    //Eliminar Diagnosticos
    $rootScope.EliminarDiagnosticos = function (Diagnosticos) {
        SrvDiagnosticos.Eliminar(Diagnosticos).then(function (data) {
            AlmacenDiagnosticos.push([{
                type: "remove",
                key: Diagnosticos
            }]);

            DevExpress.ui.notify("Registro eliminado con éxito", 'success', 3000);
        });
    }

    // Botón actualizar
    $("#BtnActualizarDiagnosticos").dxButton({
        icon: "refresh", elementAttr: { title: "Actualizar" },
        onClick: function (e) {
            Maestro_Diagnosticos_Obtener();
        }
    });

    //Carga los Datos al array
    $rootScope.cargarDiagnosticos = function (data) {
        if (data != "") {
            data.forEach(function (d) {
                Diagnosticos_Storage = d;
                AlmacenDiagnosticos.push([{ type: "insert", data: Diagnosticos_Storage }]);
            });
        }
        //$("#gridDiagnosticos").dxDataGrid("instance").refresh();
    }
});

//Controlador de gestión de la Diagnosticos
app.controller('GestionDiagnosticosController', function GestionDiagnosticosController($scope, $rootScope, $location, SrvComboTabla, SrvListaGenerica, SrvDiagnosticos) {

    var Datos_Diagnosticos_StrIdDiagnostico,
Datos_Diagnosticos_StrDescripcion,
Datos_Diagnosticos_IntTipo,
Datos_Diagnosticos_StrObservacion,


		Proceso = "Nuevo";

    var ValidarGestionDiagnosticos = "ValidarGestionDiagnosticos";
    $("#validacion_Diagnosticos").dxValidationSummary(
	{
	    validationGroup: ValidarGestionDiagnosticos
	});

    // Código
    $('#txtDiagnosticos_StrIdDiagnostico').dxTextBox({
        tabIndex: codpermiso_Diagnosticos + '0',
        accessKey: 'Diagnosticos_StrIdDiagnostico',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Diagnosticos_StrIdDiagnostico = data.value;

            // Validar campo vacío
            if (Datos_Diagnosticos_StrIdDiagnostico == '' || Datos_Diagnosticos_StrIdDiagnostico == null) {
                $('#txtDiagnosticos_StrIdDiagnostico').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionDiagnosticos,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Código requerido.'
                    },
                    {
                        type: "stringLength",
                        max: 50,
                        min: 1,
                        message: "Código permite máximo 50 caracteres."
                    }
                    ]
                });
            }
        },
        //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
        onFocusOut: function (data) {
            if (Proceso == 'Nuevo') {
                MaestroExiste_v2(AlmacenDiagnosticos, 'StrIdDiagnostico', data.component._changedValue, 'Diagnosticos');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionDiagnosticos,
        validationRules: [
        {
            type: 'required',
            message: 'Código requerido.'
        },
        {
            type: "stringLength",
            max: 50,
            min: 1,
            message: "Código permite máximo 50 caracteres."
        }
        ]
    });

    $('#txtDiagnosticos_StrDescripcion').dxTextBox({
        tabIndex: codpermiso_Diagnosticos + '1',
        accessKey: 'Diagnosticos_StrDescripcion',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Diagnosticos_StrDescripcion = data.value;

            // Validar campo vacío
            if (Datos_Diagnosticos_StrDescripcion == '' || Datos_Diagnosticos_StrDescripcion == null) {
                $('#txtDiagnosticos_StrDescripcion').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionDiagnosticos,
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
    }).dxValidator({
        validationGroup: ValidarGestionDiagnosticos,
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

    $('#txtDiagnosticos_IntTipo').dxLookup({
        dropDownOptions: {
            showTitle: false,
        },
        items: listaDiagnosticos,
        placeholder: '[Vacio]',
        valueExpr: 'ID',
        displayExpr: 'Descripcion',
        tabIndex: codpermiso_Diagnosticos + '2',
        accessKey: 'Diagnosticos_IntTipo',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Diagnosticos_IntTipo = data.value;

            // Validar campo vacío
            if (Datos_Diagnosticos_IntTipo == '' || Datos_Diagnosticos_IntTipo == null) {
                $('#txtDiagnosticos_IntTipo').dxLookup({}).dxValidator({
                    validationGroup: ValidarGestionDiagnosticos,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Tipo requerido.'
                    },
                    ]
                });
            }
        },
        onClosed: function (data) {
            setTimeout(function () { $('#txtDiagnosticos_StrObservacion').focus(); }, 100);
        },
    }).dxValidator({
        validationGroup: ValidarGestionDiagnosticos,
        validationRules: [
        {
            type: 'required',
            message: 'Tipo requerido.'
        },
        ]
    });

    $('#txtDiagnosticos_StrObservacion').dxTextArea({
        tabIndex: codpermiso_Diagnosticos + '3',
        accessKey: 'Diagnosticos_StrObservacion',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Diagnosticos_StrObservacion = data.value;

            // Validar campo vacío
            if (Datos_Diagnosticos_StrObservacion == '' || Datos_Diagnosticos_StrObservacion == null) {
                $('#txtDiagnosticos_StrObservacion').dxTextArea({}).dxValidator({
                    validationGroup: ValidarGestionDiagnosticos,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Observación requerida.'
                    },
                    {
                        type: "stringLength",
                        max: 1000,
                        min: 1,
                        message: "Observación permite máximo 1000 caracteres."
                    }
                    ]
                });
            }
        },
    }).dxValidator({
        validationGroup: ValidarGestionDiagnosticos,
        validationRules: [
        {
            type: 'required',
            message: 'Observación requerida.'
        },
        {
            type: "stringLength",
            max: 1000,
            min: 1,
            message: "Observación permite máximo 1000 caracteres."
        }
        ]
    });



    // Botón Guardar
    $("#BtnGuardarDiagnosticos").dxButton({
        tabIndex: codpermiso_Diagnosticos + '4',
        icon: 'save',
        text: "Guardar",
        type: "default",
        validationGroup: ValidarGestionDiagnosticos,
        onClick: function (e) {
            
            // Validar campo vacío
            if (Datos_Diagnosticos_StrIdDiagnostico == '' || Datos_Diagnosticos_StrIdDiagnostico == null) {
                $('#txtDiagnosticos_StrIdDiagnostico').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionDiagnosticos,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Código requerido.'
                    },
                    {
                        type: "stringLength",
                        max: 50,
                        min: 1,
                        message: "Código permite máximo 50 caracteres."
                    }
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_Diagnosticos_StrDescripcion == '' || Datos_Diagnosticos_StrDescripcion == null) {
                $('#txtDiagnosticos_StrDescripcion').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionDiagnosticos,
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

            // Validar campo vacío
            if (Datos_Diagnosticos_IntTipo == '' || Datos_Diagnosticos_IntTipo == null) {
                $('#txtDiagnosticos_IntTipo').dxLookup({}).dxValidator({
                    validationGroup: ValidarGestionDiagnosticos,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Tipo requerido.'
                    },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_Diagnosticos_StrObservacion == '' || Datos_Diagnosticos_StrObservacion == null) {
                $('#txtDiagnosticos_StrObservacion').dxTextArea({}).dxValidator({
                    validationGroup: ValidarGestionDiagnosticos,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Observación requerida.'
                    },
                    {
                        type: "stringLength",
                        max: 1000,
                        min: 1,
                        message: "Observación permite máximo 1000 caracteres."
                    }
                    ]
                });
            }



            var result = e.validationGroup.validate();
            if (result.isValid) {
                GuardarDiagnosticos();
            }
        }
    });

    // Guardar Diagnosticos
    function GuardarDiagnosticos() {
        //Nuevo
        if (Proceso == "Nuevo") {

            var ObjDiagnosticos = ({
                StrIdDiagnostico: Datos_Diagnosticos_StrIdDiagnostico,
                StrDescripcion: Datos_Diagnosticos_StrDescripcion,
                IntTipo: Datos_Diagnosticos_IntTipo,
                StrObservacion: Datos_Diagnosticos_StrObservacion,

            });

            SrvDiagnosticos.Guardar(ObjDiagnosticos).then(function (data) {
                data = data.Datos;
                var NuevaDiagnosticos = [{
                    StrIdDiagnostico: data.StrIdDiagnostico,
                    StrDescripcion: data.StrDescripcion,
                    IntTipo: data.IntTipo,
                    StrObservacion: data.StrObservacion,

                }];

                CodigoDiagnosticosGlobal = data.StrIdDiagnostico;
                $rootScope.cargarDiagnosticos(NuevaDiagnosticos);
                FocoRegistro(data.StrIdDiagnostico);
                //$("#gridDiagnosticos").dxDataGrid("instance").refresh();
                //$("#gridDiagnosticos").dxDataGrid("instance").focus();

                DiagnosticosIrAConsulta();
                LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
            }
			, function (response) {
			    $('#Diagnosticos_StrIdDiagnostico').focus();
			}
			);
        }

        //Editar
        if (Proceso == "Editar") {

            var ObjDiagnosticos = ({
                StrIdDiagnostico: Datos_Diagnosticos_StrIdDiagnostico,
                StrDescripcion: Datos_Diagnosticos_StrDescripcion,
                IntTipo: Datos_Diagnosticos_IntTipo,
                StrObservacion: Datos_Diagnosticos_StrObservacion,

            });

            SrvDiagnosticos.Editar(ObjDiagnosticos, CodigoDiagnosticosGlobal).then(function (data) {
                data = data.Datos;
                var DiagnosticosActualizada = {
                    StrIdDiagnostico: data.StrIdDiagnostico,
                    StrDescripcion: data.StrDescripcion,
                    IntTipo: data.IntTipo,
                    StrObservacion: data.StrObservacion,

                };

                //Si solo cambio datos de la Diagnosticos, entonces solo hacemos update
                AlmacenDiagnosticos.push([{
                    type: "update",
                    key: CodigoDiagnosticosGlobal,
                    data: DiagnosticosActualizada
                }]);

                CodigoDiagnosticosGlobal = data.StrIdDiagnostico;
                limpiarDiagnosticos();
                FocoRegistro(data.StrIdDiagnostico);
                //$("#gridDiagnosticos").dxDataGrid("instance").refresh();
                //$("#gridDiagnosticos").dxDataGrid("instance").focus();
                LoadSwalBasic('success', 'Notificación', 'Registro actualizado correctamente.', 'btn btn-success', 'Aceptar');

                DiagnosticosIrAConsulta();
            }, function (response) {
                $('#Diagnosticos_StrIdDiagnostico').focus();
            });
        }

    }

    function FocoRegistro(registro) {
        setTimeout(function () {
            $("#gridDiagnosticos").dxDataGrid({ focusedRowKey: registro });
        }, 500);
    }

    //Nuevo
    $rootScope.nuevaDiagnosticos = function () {
        // Limpiar formulario
        limpiarDiagnosticos();

        Proceso = "Nuevo";

        $('input[accesskey="Diagnosticos_StrIdDiagnostico"]').attr('id', 'Diagnosticos_StrIdDiagnostico');
        $('#Diagnosticos_StrIdDiagnostico').focus();

    }

    //Editar
    $rootScope.editarDiagnosticos = function (data) {
        CodigoDiagnosticosGlobal = data.StrIdDiagnostico;
        //MODIFICAR EL SEGUNDO PARAMETRO SEGUN SEA EL CASO (BLOQUEO)
        Set_Diagnosticos_StrIdDiagnostico(data.StrIdDiagnostico, true);
        Set_Diagnosticos_StrDescripcion(data.StrDescripcion, false);
        Set_Diagnosticos_IntTipo(data.IntTipo, false);
        Set_Diagnosticos_StrObservacion(data.StrObservacion, false);


        Proceso = "Editar";

        //MODIFICAR "CONTROLADOR_CAMPO" por el campo siguiente que debe tener el focus al editar
        $('input[accesskey="Diagnosticos_StrDescripcion"]').attr('id', 'Diagnosticos_StrDescripcion');
        $('#Diagnosticos_StrDescripcion').focus();

    }

    // Función para limpiar el formulario de Diagnosticos
    limpiarDiagnosticos = function () {
        //AGREGAR EL PARAMETRO FALSE SI SE DESEA DESBLOQUEAR
        Set_Diagnosticos_StrIdDiagnostico('', false);
        Set_Diagnosticos_StrDescripcion('', false);
        Set_Diagnosticos_IntTipo('', false);
        Set_Diagnosticos_StrObservacion('', false);


        Proceso = "Nuevo";
        $('.validation-summary-errors').remove();
    }

    $("#BtnCancelarDiagnosticos").dxButton({
        tabIndex: codpermiso_Diagnosticos + '5',
        icon: "close",
        text: "Cerrar",
        type: "normal",
        onClick: function (e) {
            DiagnosticosIrAConsulta();
        }
    });

    document.addEventListener('keyup', function (evt) {
        //Validamos tecla F2 para actualizar
        if (evt.key == 'F2' && Editar == "visibility") {
            //Validamos si la clave primaria del maestro esta llena
            if (CodigoDiagnosticosGlobal != undefined && CodigoDiagnosticosGlobal != "") {
                AlmacenDiagnosticos.byKey(CodigoDiagnosticosGlobal).done(function (data) {
                    DiagnosticosIrAGestion();
                    $rootScope.editarDiagnosticos(data);
                }).fail(function (error) {
                    console.log(error);
                });
            }
        }
    });
});

// Funciones para asignar valores a los campos
function Set_Diagnosticos_StrIdDiagnostico(StrIdDiagnostico_Diagnosticos, deshabilitado) {
    $('#txtDiagnosticos_StrIdDiagnostico').dxTextBox({ value: StrIdDiagnostico_Diagnosticos, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Diagnosticos_StrDescripcion(StrDescripcion_Diagnosticos, deshabilitado) {
    $('#txtDiagnosticos_StrDescripcion').dxTextBox({ value: StrDescripcion_Diagnosticos, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Diagnosticos_IntTipo(IntTipo_Diagnosticos, deshabilitado) {
    $('#txtDiagnosticos_IntTipo').dxLookup({ value: IntTipo_Diagnosticos, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Diagnosticos_StrObservacion(StrObservacion_Diagnosticos, deshabilitado) {
    $('#txtDiagnosticos_StrObservacion').dxTextArea({ value: StrObservacion_Diagnosticos, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

const listaDiagnosticos = [{
    ID: 1,
    Descripcion: 'Comunes',
}, {
    ID: 2,
    Descripcion: 'Casos',
}, {
    ID: 3,
    Descripcion: 'Incapacidad',
}];

// Mostrar lista de Diagnosticos
function DiagnosticosIrAConsulta() {
    $("#PnlGridDiagnosticos").show();
    $("#PnlGestionDiagnosticos").hide();
}

// Mostrar formulario de gestión de Diagnosticos
function DiagnosticosIrAGestion() {
    $("#PnlGridDiagnosticos").hide();
    $("#PnlGestionDiagnosticos").show();
}
