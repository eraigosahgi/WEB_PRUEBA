
//DevExpress.localization.locale(navigator.language);

var Resultados = [];
var Agregar = false;
var Editar = false;
var Eliminar = false;
var CodigoResultadosGlobal;
//MODIFICAR CODIGO DE PERMISO SEGUN EL CASO
var codpermiso_Resultados = "27107011";

Resultados_Storage = [];
AlmacenResultados = new DevExpress.data.ArrayStore({
    key: "IdResultado",
    data: Resultados_Storage
});

app.controller('ConsultaResultadosController', function ConsultaResultadosController($scope, $rootScope, $location, SrvResultados) {

    Maestro_Resultados_Obtener();

    function Maestro_Resultados_Obtener() {

        $("#gridResultados").dxDataGrid({});
        Resultados_Storage = [];
        AlmacenResultados = new DevExpress.data.ArrayStore({
            key: "IdResultado",
            data: Resultados_Storage,
            onPush: function (changes) {
                $("#gridResultados").dxDataGrid("instance").refresh();
            },
        });
        SrvResultados.Obtener().then(function (response) {
            $rootScope.consultarResultados(response);
        });
    }

    $scope.CodigoResultados;
    //Consultar Resultados
    $rootScope.consultarResultados = function (data) {

        Agregar = data.Ingresar;
        Editar = data.Editar;
        Eliminar = data.Eliminar;

        data = data.Datos;
        Resultados = data;
        $rootScope.cargarResultados(Resultados);
        $("#gridResultados").dxDataGrid({
            dataSource: {
                store: AlmacenResultados,
                reshapeOnPush: true,
                pushAggregationTimeout: 100,
            },
            "export": {
                enabled: true,
                fileName: "Resultados",
                id: "BtnExportar",
                allowExportSelectedData: false, texts: { exportAll: "Exportar a Excel" }
            },
            rowAlternationEnabled: true,
            showRowLines: true,
            showColumnLines: true,
            showBorders: true,
            focusedRowEnabled: true,
            key: ["IdResultado"],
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
                            Maestro_Resultados_Obtener();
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
				            ResultadosIrAGestion();
				            $rootScope.nuevaResultados();
				        }
				    }
				})
            },
            onFocusedRowChanged: function (e) {
                try {
                    CodigoResultadosGlobal = e.row.key;
                } catch (e) {
                    $("#gridResultados").dxDataGrid("instance").refresh();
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
							            ResultadosIrAGestion();
							            $rootScope.editarResultados(options.data);
							        }
							    }).removeClass("dx-button dx-button-normal dx-widget")
					    )
					    .append(
							    $("<a style='display: inline-block; text-decoration: none; visibility:" + Eliminar + "' class='dx-link dx-link-delete dx-icon-trash'></a>&nbsp;&nbsp;").dxButton({
							        elementAttr: { title: "Eliminar" },
							        elementAttr: { title: "Eliminar" },
							        onClick: function () {
							            //Eliminar
							            LoadSwalConfirm('error', 'Proceso', '¿Desea eliminar el registro ' + options.data.IdResultado + '?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.EliminarResultados, options.data.IdResultado);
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
				    dataField: 'IdResultado'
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
                        dataSource: listaResultados,
                        valueExpr: 'ID',
                        displayExpr: 'ID'
                    }
                },

            ]
        });
    }

    //Eliminar Resultados
    $rootScope.EliminarResultados = function (Resultados) {
        SrvResultados.Eliminar(Resultados).then(function (data) {
            AlmacenResultados.push([{
                type: "remove",
                key: Resultados
            }]);

            DevExpress.ui.notify("Registro eliminado con éxito", 'success', 3000);
        });
    }

    // Botón actualizar
    $("#BtnActualizarResultados").dxButton({
        icon: "refresh", elementAttr: { title: "Actualizar" },
        onClick: function (e) {
            Maestro_Resultados_Obtener();
        }
    });

    //Carga los Datos al array
    $rootScope.cargarResultados = function (data) {
        if (data != "") {
            data.forEach(function (d) {
                Resultados_Storage = d;
                AlmacenResultados.push([{ type: "insert", data: Resultados_Storage }]);
            });
        }
        //$("#gridResultados").dxDataGrid("instance").refresh();
    }
});

//Controlador de gestión de la Resultados
app.controller('GestionResultadosController', function GestionResultadosController($scope, $rootScope, $location, SrvComboTabla, SrvListaGenerica, SrvResultados) {

    var Datos_Resultados_IdResultado,
        Datos_Resultados_StrDescripcion,
        Datos_Resultados_IntTipo,


		Proceso = "Nuevo";

    var ValidarGestionResultados = "ValidarGestionResultados";
    $("#validacion_Resultados").dxValidationSummary(
	{
	    validationGroup: ValidarGestionResultados
	});

    // Código
    $('#txtResultados_IdResultado').dxTextBox({
        tabIndex: codpermiso_Resultados + '0',
        accessKey: 'Resultados_IdResultado',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Resultados_IdResultado = data.value;

            // Validar campo vacío
            if (Datos_Resultados_IdResultado == '' || Datos_Resultados_IdResultado == null) {
                $('#txtResultados_IdResultado').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionResultados,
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
                MaestroExiste_v2(AlmacenResultados, 'IdResultado', data.component._changedValue, 'Resultados');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionResultados,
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

    $('#txtResultados_StrDescripcion').dxTextBox({
        tabIndex: codpermiso_Resultados + '1',
        accessKey: 'Resultados_StrDescripcion',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Resultados_StrDescripcion = data.value;

            // Validar campo vacío
            if (Datos_Resultados_StrDescripcion == '' || Datos_Resultados_StrDescripcion == null) {
                $('#txtResultados_StrDescripcion').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionResultados,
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
        validationGroup: ValidarGestionResultados,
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

    $('#txtResultados_IntTipo').dxLookup({
        dropDownOptions: {
            showTitle: false,
        },
        items: listaResultados,
        placeholder: '[Vacio]',
        valueExpr: 'ID',
        displayExpr: 'Descripcion',
        tabIndex: codpermiso_Resultados + '2',
        accessKey: 'Resultados_IntTipo',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Resultados_IntTipo = data.value;

            // Validar campo vacío
            if (Datos_Resultados_IntTipo == '' || Datos_Resultados_IntTipo == null) {
                $('#txtResultados_IntTipo').dxLookup({}).dxValidator({
                    validationGroup: ValidarGestionResultados,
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
            setTimeout(function () { $('#BtnGuardarResultados').focus(); }, 100);
        },
    }).dxValidator({
        validationGroup: ValidarGestionResultados,
        validationRules: [
        {
            type: 'required',
            message: 'Tipo requerido.'
        },
        ]
    });



    // Botón Guardar
    $("#BtnGuardarResultados").dxButton({
        tabIndex: codpermiso_Resultados + '3',
        icon: 'save',
        text: "Guardar",
        type: "default",
        validationGroup: ValidarGestionResultados,
        onClick: function (e) {
            
            // Validar campo vacío
            if (Datos_Resultados_IdResultado == '' || Datos_Resultados_IdResultado == null) {
                $('#txtResultados_IdResultado').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionResultados,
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
            if (Datos_Resultados_StrDescripcion == '' || Datos_Resultados_StrDescripcion == null) {
                $('#txtResultados_StrDescripcion').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionResultados,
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
            if (Datos_Resultados_IntTipo == '' || Datos_Resultados_IntTipo == null) {
                $('#txtResultados_IntTipo').dxLookup({}).dxValidator({
                    validationGroup: ValidarGestionResultados,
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
                GuardarResultados();
            }
        }
    });

    // Guardar Resultados
    function GuardarResultados() {
        //Nuevo
        if (Proceso == "Nuevo") {

            var ObjResultados = ({
                IdResultado: Datos_Resultados_IdResultado,
                StrDescripcion: Datos_Resultados_StrDescripcion,
                IntTipo: Datos_Resultados_IntTipo,

            });

            SrvResultados.Guardar(ObjResultados).then(function (data) {
                data = data.Datos;
                var NuevaResultados = [{
                    IdResultado: data.IdResultado,
                    StrDescripcion: data.StrDescripcion,
                    IntTipo: data.IntTipo,

                }];

                CodigoResultadosGlobal = data.IdResultado;
                $rootScope.cargarResultados(NuevaResultados);
                FocoRegistro(data.IdResultado);
                //$("#gridResultados").dxDataGrid("instance").refresh();
                //$("#gridResultados").dxDataGrid("instance").focus();

                ResultadosIrAConsulta();
                LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
            }
			, function (response) {
			    $('#Resultados_IdResultado').focus();
			}
			);
        }

        //Editar
        if (Proceso == "Editar") {

            var ObjResultados = ({
                IdResultado: Datos_Resultados_IdResultado,
                StrDescripcion: Datos_Resultados_StrDescripcion,
                IntTipo: Datos_Resultados_IntTipo,

            });

            SrvResultados.Editar(ObjResultados, CodigoResultadosGlobal).then(function (data) {
                data = data.Datos;
                var ResultadosActualizada = {
                    IdResultado: data.IdResultado,
                    StrDescripcion: data.StrDescripcion,
                    IntTipo: data.IntTipo,

                };

                //Si solo cambio datos de la Resultados, entonces solo hacemos update
                AlmacenResultados.push([{
                    type: "update",
                    key: CodigoResultadosGlobal,
                    data: ResultadosActualizada
                }]);

                CodigoResultadosGlobal = data.IdResultado;
                limpiarResultados();
                FocoRegistro(data.IdResultado);
                //$("#gridResultados").dxDataGrid("instance").refresh();
                //$("#gridResultados").dxDataGrid("instance").focus();
                LoadSwalBasic('success', 'Notificación', 'Registro actualizado correctamente.', 'btn btn-success', 'Aceptar');

                ResultadosIrAConsulta();
            }, function (response) {
                $('#Resultados_IdResultado').focus();
            });
        }

    }

    function FocoRegistro(registro) {
        setTimeout(function () {
            $("#gridResultados").dxDataGrid({ focusedRowKey: registro });
        }, 500);
    }

    //Nuevo
    $rootScope.nuevaResultados = function () {
        // Limpiar formulario
        limpiarResultados();

        Proceso = "Nuevo";

        $('input[accesskey="Resultados_IdResultado"]').attr('id', 'Resultados_IdResultado');
        $('#Resultados_IdResultado').focus();

    }

    //Editar
    $rootScope.editarResultados = function (data) {
        CodigoResultadosGlobal = data.IdResultado;
        //MODIFICAR EL SEGUNDO PARAMETRO SEGUN SEA EL CASO (BLOQUEO)
        Set_Resultados_IdResultado(data.IdResultado, true);
        Set_Resultados_StrDescripcion(data.StrDescripcion, false);
        Set_Resultados_IntTipo(data.IntTipo, false);


        Proceso = "Editar";

        //MODIFICAR "CONTROLADOR_CAMPO" por el campo siguiente que debe tener el focus al editar
        $('input[accesskey="Resultados_StrDescripcion"]').attr('id', 'Resultados_StrDescripcion');
        $('#Resultados_StrDescripcion').focus();

    }

    // Función para limpiar el formulario de Resultados
    limpiarResultados = function () {
        //AGREGAR EL PARAMETRO FALSE SI SE DESEA DESBLOQUEAR
        Set_Resultados_IdResultado('', false);
        Set_Resultados_StrDescripcion('', false);
        Set_Resultados_IntTipo('', false);


        Proceso = "Nuevo";
        $('.validation-summary-errors').remove();
    }

    $("#BtnCancelarResultados").dxButton({
        tabIndex: codpermiso_Resultados + '4',
        icon: "close",
        text: "Cerrar",
        type: "normal",
        onClick: function (e) {
            ResultadosIrAConsulta();
        }
    });

    document.addEventListener('keyup', function (evt) {
        //Validamos tecla F2 para actualizar
        if (evt.key == 'F2' && Editar == "visibility") {
            //Validamos si la clave primaria del maestro esta llena
            if (CodigoResultadosGlobal != undefined && CodigoResultadosGlobal != "") {
                AlmacenResultados.byKey(CodigoResultadosGlobal).done(function (data) {
                    ResultadosIrAGestion();
                    $rootScope.editarResultados(data);
                }).fail(function (error) {
                    console.log(error);
                });
            }
        }
    });
});

// Funciones para asignar valores a los campos
function Set_Resultados_IdResultado(IdResultado_Resultados, deshabilitado) {
    $('#txtResultados_IdResultado').dxTextBox({ value: IdResultado_Resultados, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Resultados_StrDescripcion(StrDescripcion_Resultados, deshabilitado) {
    $('#txtResultados_StrDescripcion').dxTextBox({ value: StrDescripcion_Resultados, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Resultados_IntTipo(IntTipo_Resultados, deshabilitado) {
    $('#txtResultados_IntTipo').dxLookup({ value: IntTipo_Resultados, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

const listaResultados = [{
    ID: 0,
    Descripcion: 'Ninguno',
}, {
    ID: 1,
    Descripcion: 'Venta',
}, {
    ID: 2,
    Descripcion: 'Aplazado',
}, {
    ID: 3,
    Descripcion: 'Descartado',
}];

// Mostrar lista de Resultados
function ResultadosIrAConsulta() {
    $("#PnlGridResultados").show();
    $("#PnlGestionResultados").hide();
}

// Mostrar formulario de gestión de Resultados
function ResultadosIrAGestion() {
    $("#PnlGridResultados").hide();
    $("#PnlGestionResultados").show();
}
