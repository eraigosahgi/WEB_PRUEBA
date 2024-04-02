
//DevExpress.localization.locale(navigator.language);

var Causas = [];
var Agregar = false;
var Editar = false;
var Eliminar = false;
var CodigoCausasGlobal;
//MODIFICAR CODIGO DE PERMISO SEGUN EL CASO
var codpermiso_Causas = "2710707";

Causas_Storage = [];
AlmacenCausas = new DevExpress.data.ArrayStore({
    key: "StrIdCausa",
    data: Causas_Storage
});

app.controller('ConsultaCausasController', function ConsultaCausasController($scope, $rootScope, $location, SrvCausas) {

    Maestro_Causas_Obtener();

    function Maestro_Causas_Obtener() {

        $("#gridCausas").dxDataGrid({});
        Causas_Storage = [];
        AlmacenCausas = new DevExpress.data.ArrayStore({
            key: "StrIdCausa",
            data: Causas_Storage,
            onPush: function (changes) {
                $("#gridCausas").dxDataGrid("instance").refresh();
            },
        });
        SrvCausas.Obtener().then(function (response) {
            $rootScope.consultarCausas(response);
        });
    }

    $scope.CodigoCausas;
    //Consultar Causas
    $rootScope.consultarCausas = function (data) {

        Agregar = data.Ingresar;
        Editar = data.Editar;
        Eliminar = data.Eliminar;

        data = data.Datos;
        Causas = data;
        $rootScope.cargarCausas(Causas);
        $("#gridCausas").dxDataGrid({
            dataSource: {
                store: AlmacenCausas,
                reshapeOnPush: true,
                pushAggregationTimeout: 100,
            },
            "export": {
                enabled: true,
                fileName: "Causas",
                id: "BtnExportar",
                allowExportSelectedData: false, texts: { exportAll: "Exportar a Excel" }
            },
            rowAlternationEnabled: true,
            showRowLines: true,
            showColumnLines: true,
            showBorders: true,
            focusedRowEnabled: true,
            key: ["StrIdCausa"],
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
                            Maestro_Causas_Obtener();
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
				            CausasIrAGestion();
				            $rootScope.nuevaCausas();
				        }
				    }
				})
            },
            onFocusedRowChanged: function (e) {
                try {
                    CodigoCausasGlobal = e.row.key;
                } catch (e) {
                    $("#gridCausas").dxDataGrid("instance").refresh();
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
							            CausasIrAGestion();
							            $rootScope.editarCausas(options.data);
							        }
							    }).removeClass("dx-button dx-button-normal dx-widget")
					    )
					    .append(
							    $("<a style='display: inline-block; text-decoration: none; visibility:" + Eliminar + "' class='dx-link dx-link-delete dx-icon-trash'></a>&nbsp;&nbsp;").dxButton({
							        elementAttr: { title: "Eliminar" },
							        elementAttr: { title: "Eliminar" },
							        onClick: function () {
							            //Eliminar
							            LoadSwalConfirm('error', 'Proceso', '¿Desea eliminar el registro ' + options.data.StrIdCausa + '?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.EliminarCausas, options.data.StrIdCausa);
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
				    dataField: 'StrIdCausa'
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
                        dataSource: listaCausas,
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

    //Eliminar Causas
    $rootScope.EliminarCausas = function (Causas) {
        SrvCausas.Eliminar(Causas).then(function (data) {
            AlmacenCausas.push([{
                type: "remove",
                key: Causas
            }]);

            DevExpress.ui.notify("Registro eliminado con éxito", 'success', 3000);
        });
    }

    // Botón actualizar
    $("#BtnActualizarCausas").dxButton({
        icon: "refresh", elementAttr: { title: "Actualizar" },
        onClick: function (e) {
            Maestro_Causas_Obtener();
        }
    });

    //Carga los Datos al array
    $rootScope.cargarCausas = function (data) {
        if (data != "") {
            data.forEach(function (d) {
                Causas_Storage = d;
                AlmacenCausas.push([{ type: "insert", data: Causas_Storage }]);
            });
        }
        //$("#gridCausas").dxDataGrid("instance").refresh();
    }
});

//Controlador de gestión de la Causas
app.controller('GestionCausasController', function GestionCausasController($scope, $rootScope, $location, SrvComboTabla, SrvListaGenerica, SrvCausas) {

    var Datos_Causas_StrIdCausa,
        Datos_Causas_StrDescripcion,
        Datos_Causas_IntTipo,
        Datos_Causas_IntEstado,
        Datos_Causas_IntVisibilidad,


		Proceso = "Nuevo";

    var ValidarGestionCausas = "ValidarGestionCausas";
    $("#validacion_Causas").dxValidationSummary(
	{
	    validationGroup: ValidarGestionCausas
	});

    // Código
    $('#txtCausas_StrIdCausa').dxTextBox({
        tabIndex: codpermiso_Causas + '0',
        accessKey: 'Causas_StrIdCausa',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Causas_StrIdCausa = data.value;

            // Validar campo vacío
            if (Datos_Causas_StrIdCausa == '' || Datos_Causas_StrIdCausa == null) {
                $('#txtCausas_StrIdCausa').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionCausas,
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
                MaestroExiste_v2(AlmacenCausas, 'StrIdCausa', data.component._changedValue, 'Causas');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionCausas,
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

    $('#txtCausas_StrDescripcion').dxTextBox({
        tabIndex: codpermiso_Causas + '1',
        accessKey: 'Causas_StrDescripcion',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Causas_StrDescripcion = data.value;

            // Validar campo vacío
            if (Datos_Causas_StrDescripcion == '' || Datos_Causas_StrDescripcion == null) {
                $('#txtCausas_StrDescripcion').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionCausas,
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
        validationGroup: ValidarGestionCausas,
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

    $('#txtCausas_IntTipo').dxLookup({
        dropDownOptions: {
            showTitle: false,
        },
        items: listaCausas,
        placeholder: '[Vacio]',
        valueExpr: 'ID',
        displayExpr: 'Descripcion',
        tabIndex: codpermiso_Causas + '2',
        accessKey: 'Causas_IntTipo',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Causas_IntTipo = data.value;

            // Validar campo vacío
            if (Datos_Causas_IntTipo == '' || Datos_Causas_IntTipo == null) {
                $('#txtCausas_IntTipo').dxLookup({}).dxValidator({
                    validationGroup: ValidarGestionCausas,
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
            setTimeout(function () { $('#txtCausas_IntEstado').focus(); }, 100);
        },
    }).dxValidator({
        validationGroup: ValidarGestionCausas,
        validationRules: [
        {
            type: 'required',
            message: 'Tipo requerido.'
        },
        ]
    });

    $('#txtCausas_IntEstado').dxCheckBox({
        tabIndex: codpermiso_Causas + '3',
        accessKey: 'Causas_IntEstado',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Causas_IntEstado = data.value;

            // Validar campo vacío
            if (Datos_Causas_IntEstado == '' || Datos_Causas_IntEstado == null) {
                $('#txtCausas_IntEstado').dxCheckBox({}).dxValidator({
                    validationGroup: ValidarGestionCausas
                });
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionCausas
    });

    $('#txtCausas_IntVisibilidad').dxCheckBox({
        tabIndex: codpermiso_Causas + '4',
        accessKey: 'Causas_IntVisibilidad',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Causas_IntVisibilidad = data.value;

            // Validar campo vacío
            if (Datos_Causas_IntVisibilidad == '' || Datos_Causas_IntVisibilidad == null) {
                $('#txtCausas_IntVisibilidad').dxCheckBox({}).dxValidator({
                    validationGroup: ValidarGestionCausas
                });
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionCausas
    });

    // Botón Guardar
    $("#BtnGuardarCausas").dxButton({
        tabIndex: codpermiso_Causas + '5',
        icon: 'save',
        text: "Guardar",
        type: "default",
        validationGroup: ValidarGestionCausas,
        onClick: function (e) {
            
            // Validar campo vacío
            if (Datos_Causas_StrIdCausa == '' || Datos_Causas_StrIdCausa == null) {
                $('#txtCausas_StrIdCausa').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionCausas,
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
            if (Datos_Causas_StrDescripcion == '' || Datos_Causas_StrDescripcion == null) {
                $('#txtCausas_StrDescripcion').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionCausas,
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
            if (Datos_Causas_IntTipo == '' || Datos_Causas_IntTipo == null) {
                $('#txtCausas_IntTipo').dxLookup({}).dxValidator({
                    validationGroup: ValidarGestionCausas,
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
                GuardarCausas();
            }
        }
    });

    // Guardar Causas
    function GuardarCausas() {
        //Nuevo
        if (Proceso == "Nuevo") {

            if (Datos_Causas_IntEstado == true) {
                Datos_Causas_IntEstado = 1;
            } else {
                Datos_Causas_IntEstado = 0;
            }
            
            if (Datos_Causas_IntVisibilidad == true) {
                Datos_Causas_IntVisibilidad = 1;
            } else {
                Datos_Causas_IntVisibilidad = 0;
            }

            var ObjCausas = ({
                StrIdCausa: Datos_Causas_StrIdCausa,
                StrDescripcion: Datos_Causas_StrDescripcion,
                IntTipo: Datos_Causas_IntTipo,
                IntEstado: Datos_Causas_IntEstado,
                IntVisibilidad: Datos_Causas_IntVisibilidad,

            });

            SrvCausas.Guardar(ObjCausas).then(function (data) {
                data = data.Datos;
                var NuevaCausas = [{
                    StrIdCausa: data.StrIdCausa,
                    StrDescripcion: data.StrDescripcion,
                    IntTipo: data.IntTipo,
                    IntEstado: data.IntEstado,
                    IntVisibilidad: data.IntVisibilidad,

                }];

                CodigoCausasGlobal = data.StrIdCausa;
                $rootScope.cargarCausas(NuevaCausas);
                FocoRegistro(data.StrIdCausa);
                //$("#gridCausas").dxDataGrid("instance").refresh();
                //$("#gridCausas").dxDataGrid("instance").focus();

                CausasIrAConsulta();
                LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
            }
			, function (response) {
			    $('#Causas_StrIdCausa').focus();
			}
			);
        }

        //Editar
        if (Proceso == "Editar") {

            if (Datos_Causas_IntEstado == true) {
                Datos_Causas_IntEstado = 1;
            } else {
                Datos_Causas_IntEstado = 0;
            }

            if (Datos_Causas_IntVisibilidad == true) {
                Datos_Causas_IntVisibilidad = 1;
            } else {
                Datos_Causas_IntVisibilidad = 0;
            }

            var ObjCausas = ({
                StrIdCausa: Datos_Causas_StrIdCausa,
                StrDescripcion: Datos_Causas_StrDescripcion,
                IntTipo: Datos_Causas_IntTipo,
                IntEstado: Datos_Causas_IntEstado,
                IntVisibilidad: Datos_Causas_IntVisibilidad,

            });

            SrvCausas.Editar(ObjCausas, CodigoCausasGlobal).then(function (data) {
                data = data.Datos;
                var CausasActualizada = {
                    StrIdCausa: data.StrIdCausa,
                    StrDescripcion: data.StrDescripcion,
                    IntTipo: data.IntTipo,
                    IntEstado: data.IntEstado,
                    IntVisibilidad: data.IntVisibilidad,

                };

                //Si solo cambio datos de la Causas, entonces solo hacemos update
                AlmacenCausas.push([{
                    type: "update",
                    key: CodigoCausasGlobal,
                    data: CausasActualizada
                }]);

                CodigoCausasGlobal = data.StrIdCausa;
                limpiarCausas();
                FocoRegistro(data.StrIdCausa);
                //$("#gridCausas").dxDataGrid("instance").refresh();
                //$("#gridCausas").dxDataGrid("instance").focus();
                LoadSwalBasic('success', 'Notificación', 'Registro actualizado correctamente.', 'btn btn-success', 'Aceptar');

                CausasIrAConsulta();
            }, function (response) {
                $('#Causas_StrIdCausa').focus();
            });
        }

    }

    function FocoRegistro(registro) {
        setTimeout(function () {
            $("#gridCausas").dxDataGrid({ focusedRowKey: registro });
        }, 500);
    }

    //Nuevo
    $rootScope.nuevaCausas = function () {
        // Limpiar formulario
        limpiarCausas();

        Proceso = "Nuevo";

        $('input[accesskey="Causas_StrIdCausa"]').attr('id', 'Causas_StrIdCausa');
        $('#Causas_StrIdCausa').focus();

    }

    //Editar
    $rootScope.editarCausas = function (data) {
        CodigoCausasGlobal = data.StrIdCausa;
        //MODIFICAR EL SEGUNDO PARAMETRO SEGUN SEA EL CASO (BLOQUEO)
        Set_Causas_StrIdCausa(data.StrIdCausa, true);
        Set_Causas_StrDescripcion(data.StrDescripcion, false);
        Set_Causas_IntTipo(data.IntTipo, false);
        Set_Causas_IntEstado(data.IntEstado, false);
        Set_Causas_IntVisibilidad(data.IntVisibilidad, false);


        Proceso = "Editar";

        //MODIFICAR "CONTROLADOR_CAMPO" por el campo siguiente que debe tener el focus al editar
        $('input[accesskey="Causas_StrDescripcion"]').attr('id', 'Causas_StrDescripcion');
        $('#Causas_StrDescripcion').focus();

    }

    // Función para limpiar el formulario de Causas
    limpiarCausas = function () {
        //AGREGAR EL PARAMETRO FALSE SI SE DESEA DESBLOQUEAR
        Set_Causas_StrIdCausa('', false);
        Set_Causas_StrDescripcion('', false);
        Set_Causas_IntTipo('', false);
        Set_Causas_IntEstado('', false);
        Set_Causas_IntVisibilidad('', false);


        Proceso = "Nuevo";
        $('.validation-summary-errors').remove();
    }

    $("#BtnCancelarCausas").dxButton({
        tabIndex: codpermiso_Causas + '6',
        icon: "close",
        text: "Cerrar",
        type: "normal",
        onClick: function (e) {
            CausasIrAConsulta();
        }
    });

    document.addEventListener('keyup', function (evt) {
        //Validamos tecla F2 para actualizar
        if (evt.key == 'F2' && Editar == "visibility") {
            //Validamos si la clave primaria del maestro esta llena
            if (CodigoCausasGlobal != undefined && CodigoCausasGlobal != "") {
                AlmacenCausas.byKey(CodigoCausasGlobal).done(function (data) {
                    CausasIrAGestion();
                    $rootScope.editarCausas(data);
                }).fail(function (error) {
                    console.log(error);
                });
            }
        }
    });
});

// Funciones para asignar valores a los campos
function Set_Causas_StrIdCausa(StrIdCausa_Causas, deshabilitado) {
    $('#txtCausas_StrIdCausa').dxTextBox({ value: StrIdCausa_Causas, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Causas_StrDescripcion(StrDescripcion_Causas, deshabilitado) {
    $('#txtCausas_StrDescripcion').dxTextBox({ value: StrDescripcion_Causas, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Causas_IntTipo(IntTipo_Causas, deshabilitado) {
    $('#txtCausas_IntTipo').dxLookup({ value: IntTipo_Causas, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Causas_IntEstado(IntEstado_Causas, deshabilitado) {
    $('#txtCausas_IntEstado').dxCheckBox({ value: IntEstado_Causas, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Causas_IntVisibilidad(IntVisibilidad_Causas, deshabilitado) {
    $('#txtCausas_IntVisibilidad').dxCheckBox({ value: IntVisibilidad_Causas, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

const listaCausas = [{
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
    Descripcion: 'Retiros',
}];

// Mostrar lista de Causas
function CausasIrAConsulta() {
    $("#PnlGridCausas").show();
    $("#PnlGestionCausas").hide();
}

// Mostrar formulario de gestión de Causas
function CausasIrAGestion() {
    $("#PnlGridCausas").hide();
    $("#PnlGestionCausas").show();
}
