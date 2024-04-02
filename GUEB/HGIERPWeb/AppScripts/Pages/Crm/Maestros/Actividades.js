
//DevExpress.localization.locale(navigator.language);

var Actividades = [];
var Agregar = false;
var Editar = false;
var Eliminar = false;
var CodigoActividadesGlobal;
//MODIFICAR CODIGO DE PERMISO SEGUN EL CASO
var codpermiso_Actividades = "2710703";

Actividades_Storage = [];
AlmacenActividades = new DevExpress.data.ArrayStore({
    key: "StrIdActividad",
    data: Actividades_Storage
});

app.controller('ConsultaActividadesController', function ConsultaActividadesController($scope, $rootScope, $location, SrvActividades) {

    Maestro_Actividades_Obtener();

    function Maestro_Actividades_Obtener() {

        $("#gridActividades").dxDataGrid({});
        Actividades_Storage = [];
        AlmacenActividades = new DevExpress.data.ArrayStore({
            key: "StrIdActividad",
            data: Actividades_Storage,
            onPush: function (changes) {
                $("#gridActividades").dxDataGrid("instance").refresh();
            },
        });
        SrvActividades.Obtener().then(function (response) {
            $rootScope.consultarActividades(response);
        });
    }

    $scope.CodigoActividades;
    //Consultar Actividades
    $rootScope.consultarActividades = function (data) {

        Agregar = data.Ingresar;
        Editar = data.Editar;
        Eliminar = data.Eliminar;

        data = data.Datos;
        Actividades = data;
        $rootScope.cargarActividades(Actividades);
        $("#gridActividades").dxDataGrid({
            dataSource: {
                store: AlmacenActividades,
                reshapeOnPush: true,
                pushAggregationTimeout: 100,
            },
            "export": {
                enabled: true,
                fileName: "Actividades",
                id: "BtnExportar",
                allowExportSelectedData: false, texts: { exportAll: "Exportar a Excel" }
            },
            rowAlternationEnabled: true,
            showRowLines: true,
            showColumnLines: true,
            showBorders: true,
            focusedRowEnabled: true,
            key: ["StrIdActividad"],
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
                            Maestro_Actividades_Obtener();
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
				            ActividadesIrAGestion();
				            $rootScope.nuevaActividades();
				        }
				    }
				})
            },
            onFocusedRowChanged: function (e) {
                try {
                    CodigoActividadesGlobal = e.row.key;
                } catch (e) {
                    $("#gridActividades").dxDataGrid("instance").refresh();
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
							            ActividadesIrAGestion();
							            $rootScope.editarActividades(options.data);
							        }
							    }).removeClass("dx-button dx-button-normal dx-widget")
					    )
					    .append(
							    $("<a style='display: inline-block; text-decoration: none; visibility:" + Eliminar + "' class='dx-link dx-link-delete dx-icon-trash'></a>&nbsp;&nbsp;").dxButton({
							        elementAttr: { title: "Eliminar" },
							        elementAttr: { title: "Eliminar" },
							        onClick: function () {
							            //Eliminar
							            LoadSwalConfirm('error', 'Proceso', '¿Desea eliminar el registro ' + options.data.StrIdActividad + '?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.EliminarActividades, options.data.StrIdActividad);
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
				    dataField: 'StrIdActividad'
				},
                {
                    caption: 'Descripción',
                    dataType: 'string',
                    dataField: 'StrDescripcion'
                },
                {
                    caption: 'Tipo',
                    dataType: 'number',
                    dataField: 'IntTipo',
                    lookup: {
                        dataSource: listaActividades,
                        valueExpr: 'ID',
                        displayExpr: 'ID'
                    }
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

    //Eliminar Actividades
    $rootScope.EliminarActividades = function (Actividades) {
        SrvActividades.Eliminar(Actividades).then(function (data) {
            AlmacenActividades.push([{
                type: "remove",
                key: Actividades
            }]);

            DevExpress.ui.notify("Registro eliminado con éxito", 'success', 3000);
        });
    }

    // Botón actualizar
    $("#BtnActualizarActividades").dxButton({
        icon: "refresh", elementAttr: { title: "Actualizar" },
        onClick: function (e) {
            Maestro_Actividades_Obtener();
        }
    });

    //Carga los Datos al array
    $rootScope.cargarActividades = function (data) {
        if (data != "") {
            data.forEach(function (d) {
                Actividades_Storage = d;
                AlmacenActividades.push([{ type: "insert", data: Actividades_Storage }]);
            });
        }
        //$("#gridActividades").dxDataGrid("instance").refresh();
    }
});

//Controlador de gestión de la Actividades
app.controller('GestionActividadesController', function GestionActividadesController($scope, $rootScope, $location, SrvComboTabla, SrvListaGenerica, SrvActividades) {

    var Datos_Actividades_StrIdActividad,
        Datos_Actividades_StrDescripcion,
        Datos_Actividades_IntTipo,
        Datos_Actividades_IntEstado,
        Datos_Actividades_IntVisibilidad,


		Proceso = "Nuevo";

    var ValidarGestionActividades = "ValidarGestionActividades";
    $("#validacion_Actividades").dxValidationSummary(
	{
	    validationGroup: ValidarGestionActividades
	});

    // Código
    $('#txtActividades_StrIdActividad').dxTextBox({
        tabIndex: codpermiso_Actividades + '0',
        accessKey: 'Actividades_StrIdActividad',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Actividades_StrIdActividad = data.value;

            // Validar campo vacío
            if (Datos_Actividades_StrIdActividad == '' || Datos_Actividades_StrIdActividad == null) {
                $('#txtActividades_StrIdActividad').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionActividades,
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
                MaestroExiste_v2(AlmacenActividades, 'StrIdActividad', data.component._changedValue, 'Actividades');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionActividades,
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

    $('#txtActividades_StrDescripcion').dxTextBox({
        tabIndex: codpermiso_Actividades + '1',
        accessKey: 'Actividades_StrDescripcion',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Actividades_StrDescripcion = data.value;

            // Validar campo vacío
            if (Datos_Actividades_StrDescripcion == '' || Datos_Actividades_StrDescripcion == null) {
                $('#txtActividades_StrDescripcion').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionActividades,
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
        validationGroup: ValidarGestionActividades,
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

    $('#txtActividades_IntTipo').dxLookup({
        dropDownOptions: {
            showTitle: false,
        },
        items: listaActividades,
        placeholder: '[Vacio]',
        valueExpr: 'ID',
        displayExpr: 'Descripcion',
        tabIndex: codpermiso_Actividades + '2',
        accessKey: 'Actividades_IntTipo',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Actividades_IntTipo = data.value;

            // Validar campo vacío
            if (Datos_Actividades_IntTipo == '' || Datos_Actividades_IntTipo == null) {
                $('#txtActividades_IntTipo').dxLookup({}).dxValidator({
                    validationGroup: ValidarGestionActividades,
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
            setTimeout(function () { $('#txtActividades_IntEstado').focus(); }, 100);
        },
    }).dxValidator({
        validationGroup: ValidarGestionActividades,
        validationRules: [
        {
            type: 'required',
            message: 'Tipo requerido.'
        },
        ]
    });

    $('#txtActividades_IntEstado').dxCheckBox({
        tabIndex: codpermiso_Actividades + '3',
        accessKey: 'Actividades_IntEstado',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Actividades_IntEstado = data.value;

            // Validar campo vacío
            if (Datos_Actividades_IntEstado == '' || Datos_Actividades_IntEstado == null) {
                $('#txtActividades_IntEstado').dxCheckBox({}).dxValidator({
                    validationGroup: ValidarGestionActividades
                });
            }
        },
    }).dxValidator({
        validationGroup: ValidarGestionActividades
    });

    $('#txtActividades_IntVisibilidad').dxCheckBox({
        tabIndex: codpermiso_Actividades + '4',
        accessKey: 'Actividades_IntVisibilidad',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Actividades_IntVisibilidad = data.value;

            // Validar campo vacío
            if (Datos_Actividades_IntVisibilidad == '' || Datos_Actividades_IntVisibilidad == null) {
                $('#txtActividades_IntVisibilidad').dxCheckBox({}).dxValidator({
                    validationGroup: ValidarGestionActividades
                });
            }
        },
    }).dxValidator({
        validationGroup: ValidarGestionActividades
    });



    // Botón Guardar
    $("#BtnGuardarActividades").dxButton({
        tabIndex: codpermiso_Actividades + '5',
        icon: 'save',
        text: "Guardar",
        type: "default",
        validationGroup: ValidarGestionActividades,
        onClick: function (e) {
            // Validar campo vacío
            if (Datos_Actividades_StrIdActividad == '' || Datos_Actividades_StrIdActividad == null) {
                $('#txtActividades_StrIdActividad').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionActividades,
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
            if (Datos_Actividades_StrDescripcion == '' || Datos_Actividades_StrDescripcion == null) {
                $('#txtActividades_StrDescripcion').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionActividades,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Descripcion requerida.'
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
            if (Datos_Actividades_IntTipo == '' || Datos_Actividades_IntTipo == null) {
                $('#txtActividades_IntTipo').dxLookup({}).dxValidator({
                    validationGroup: ValidarGestionActividades,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Tipo requerido.'
                    },
                    ]
                });
            }

            var result = e.validationGroup.validate();
            if (result.isValid) {
                GuardarActividades();
            }
        }
    });

    // Guardar Actividades
    function GuardarActividades() {
        //Nuevo
        if (Proceso == "Nuevo") {

            if(Datos_Actividades_IntEstado == true){
                Datos_Actividades_IntEstado = 1;
            } else {
                Datos_Actividades_IntEstado = 0;
            }

            if(Datos_Actividades_IntVisibilidad == true){
                Datos_Actividades_IntVisibilidad = 1;
            } else {
                Datos_Actividades_IntVisibilidad = 0;
            }

            var ObjActividades = ({
                StrIdActividad: Datos_Actividades_StrIdActividad,
                StrDescripcion: Datos_Actividades_StrDescripcion,
                IntTipo: Datos_Actividades_IntTipo,
                IntEstado: Datos_Actividades_IntEstado,
                IntVisibilidad: Datos_Actividades_IntVisibilidad,

            });

            SrvActividades.Guardar(ObjActividades).then(function (data) {
                data = data.Datos;
                var NuevaActividades = [{
                    StrIdActividad: data.StrIdActividad,
                    StrDescripcion: data.StrDescripcion,
                    IntTipo: data.IntTipo,
                    IntEstado: data.IntEstado,
                    IntVisibilidad: data.IntVisibilidad,

                }];

                CodigoActividadesGlobal = data.StrIdActividad;
                $rootScope.cargarActividades(NuevaActividades);
                FocoRegistro(data.StrIdActividad);
                //$("#gridActividades").dxDataGrid("instance").refresh();
                //$("#gridActividades").dxDataGrid("instance").focus();

                ActividadesIrAConsulta();
                LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
            }
			, function (response) {
			    $('#Actividades_StrIdActividad').focus();
			}
			);
        }

        //Editar
        if (Proceso == "Editar") {

            if (Datos_Actividades_IntEstado == true) {
                Datos_Actividades_IntEstado = 1;
            } else {
                Datos_Actividades_IntEstado = 0;
            }

            if (Datos_Actividades_IntVisibilidad == true) {
                Datos_Actividades_IntVisibilidad = 1;
            } else {
                Datos_Actividades_IntVisibilidad = 0;
            }

            var ObjActividades = ({
                StrIdActividad: Datos_Actividades_StrIdActividad,
                StrDescripcion: Datos_Actividades_StrDescripcion,
                IntTipo: Datos_Actividades_IntTipo,
                IntEstado: Datos_Actividades_IntEstado,
                IntVisibilidad: Datos_Actividades_IntVisibilidad,

            });

            SrvActividades.Editar(ObjActividades, CodigoActividadesGlobal).then(function (data) {
                data = data.Datos;
                var ActividadesActualizada = {
                    StrIdActividad: data.StrIdActividad,
                    StrDescripcion: data.StrDescripcion,
                    IntTipo: data.IntTipo,
                    IntEstado: data.IntEstado,
                    IntVisibilidad: data.IntVisibilidad,

                };

                //Si solo cambio datos de la Actividades, entonces solo hacemos update
                AlmacenActividades.push([{
                    type: "update",
                    key: CodigoActividadesGlobal,
                    data: ActividadesActualizada
                }]);

                CodigoActividadesGlobal = data.StrIdActividad;
                limpiarActividades();
                FocoRegistro(data.StrIdActividad);
                //$("#gridActividades").dxDataGrid("instance").refresh();
                //$("#gridActividades").dxDataGrid("instance").focus();
                LoadSwalBasic('success', 'Notificación', 'Registro actualizado correctamente.', 'btn btn-success', 'Aceptar');

                ActividadesIrAConsulta();
            }, function (response) {
                $('#Actividades_StrIdActividad').focus();
            });
        }

    }

    function FocoRegistro(registro) {
        setTimeout(function () {
            $("#gridActividades").dxDataGrid({ focusedRowKey: registro });
        }, 500);
    }

    //Nuevo
    $rootScope.nuevaActividades = function () {
        // Limpiar formulario
        limpiarActividades();

        Proceso = "Nuevo";

        $('input[accesskey="Actividades_StrIdActividad"]').attr('id', 'Actividades_StrIdActividad');
        $('#Actividades_StrIdActividad').focus();

    }

    //Editar
    $rootScope.editarActividades = function (data) {
        CodigoActividadesGlobal = data.StrIdActividad;
        //MODIFICAR EL SEGUNDO PARAMETRO SEGUN SEA EL CASO (BLOQUEO)
        Set_Actividades_StrIdActividad(data.StrIdActividad, true);
        Set_Actividades_StrDescripcion(data.StrDescripcion, false);
        Set_Actividades_IntTipo(data.IntTipo, false);
        Set_Actividades_IntEstado(data.IntEstado, false);
        Set_Actividades_IntVisibilidad(data.IntVisibilidad, false);


        Proceso = "Editar";

        //MODIFICAR "CONTROLADOR_CAMPO" por el campo siguiente que debe tener el focus al editar
        $('input[accesskey="Actividades_StrDescripcion"]').attr('id', 'Actividades_StrDescripcion');
        $('#Actividades_StrDescripcion').focus();

    }

    // Función para limpiar el formulario de Actividades
    limpiarActividades = function () {
        //AGREGAR EL PARAMETRO FALSE SI SE DESEA DESBLOQUEAR
        Set_Actividades_StrIdActividad('', false);
        Set_Actividades_StrDescripcion('', false);
        Set_Actividades_IntTipo('', false);
        Set_Actividades_IntEstado('', false);
        Set_Actividades_IntVisibilidad('', false);


        Proceso = "Nuevo";
        $('.validation-summary-errors').remove();
    }

    $("#BtnCancelarActividades").dxButton({
        tabIndex: codpermiso_Actividades + '6',
        icon: "close",
        text: "Cerrar",
        type: "normal",
        onClick: function (e) {
            ActividadesIrAConsulta();
        }
    });

    document.addEventListener('keyup', function (evt) {
        //Validamos tecla F2 para actualizar
        if (evt.key == 'F2' && Editar == "visibility") {
            //Validamos si la clave primaria del maestro esta llena
            if (CodigoActividadesGlobal != undefined && CodigoActividadesGlobal != "") {
                AlmacenActividades.byKey(CodigoActividadesGlobal).done(function (data) {
                    ActividadesIrAGestion();
                    $rootScope.editarActividades(data);
                }).fail(function (error) {
                    console.log(error);
                });
            }
        }
    });
});

// Funciones para asignar valores a los campos
function Set_Actividades_StrIdActividad(StrIdActividad_Actividades, deshabilitado) {
    $('#txtActividades_StrIdActividad').dxTextBox({ value: StrIdActividad_Actividades, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Actividades_StrDescripcion(StrDescripcion_Actividades, deshabilitado) {
    $('#txtActividades_StrDescripcion').dxTextBox({ value: StrDescripcion_Actividades, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Actividades_IntTipo(IntTipo_Actividades, deshabilitado) {
    $('#txtActividades_IntTipo').dxLookup({ value: IntTipo_Actividades, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Actividades_IntEstado(IntEstado_Actividades, deshabilitado) {
    $('#txtActividades_IntEstado').dxCheckBox({ value: IntEstado_Actividades, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Actividades_IntVisibilidad(IntVisibilidad_Actividades, deshabilitado) {
    $('#txtActividades_IntVisibilidad').dxCheckBox({ value: IntVisibilidad_Actividades, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

const listaActividades = [{
    ID: 1,
    Descripcion: 'Comunes',
}, {
    ID: 2,
    Descripcion: 'Oportunidades',
}, {
    ID: 3,
    Descripcion: 'Casos',
}, {
    ID: 4,
    Descripcion: 'Gestion Terceros',
}];

// Mostrar lista de Actividades
function ActividadesIrAConsulta() {
    $("#PnlGridActividades").show();
    $("#PnlGestionActividades").hide();
}

// Mostrar formulario de gestión de Actividades
function ActividadesIrAGestion() {
    $("#PnlGridActividades").hide();
    $("#PnlGestionActividades").show();
}
