
//DevExpress.localization.locale(navigator.language);

var Denominaciones = [];
var Agregar = false;
var Editar = false;
var Eliminar = false;
var CodigoDenominacionesGlobal;
//MODIFICAR CODIGO DE PERMISO SEGUN EL CASO
var codpermiso_Denominaciones = "1";

Denominaciones_Storage = [];
AlmacenDenominaciones = new DevExpress.data.ArrayStore({
    key: "StrIdDenominacion",
    data: Denominaciones_Storage
});

app.controller('ConsultaDenominacionesController', function ConsultaDenominacionesController($scope, $rootScope, $location, SrvDenominaciones) {

    Maestro_Denominaciones_Obtener();

    function Maestro_Denominaciones_Obtener() {

        $("#gridDenominaciones").dxDataGrid({});
        Denominaciones_Storage = [];
        AlmacenDenominaciones = new DevExpress.data.ArrayStore({
            key: "StrIdDenominacion",
            data: Denominaciones_Storage,
            onPush: function (changes) {
                $("#gridDenominaciones").dxDataGrid("instance").refresh();
            },
        });
        SrvDenominaciones.Obtener().then(function (response) {
            $rootScope.consultarDenominaciones(response);
        });
    }

    $scope.CodigoDenominaciones;
    //Consultar Denominaciones
    $rootScope.consultarDenominaciones = function (data) {

        Agregar = data.Ingresar;
        Editar = data.Editar;
        Eliminar = data.Eliminar;

        data = data.Datos;
        Denominaciones = data;
        $rootScope.cargarDenominaciones(Denominaciones);
        $("#gridDenominaciones").dxDataGrid({
            dataSource: {
                store: AlmacenDenominaciones,
                reshapeOnPush: true,
                pushAggregationTimeout: 100,
            },
            "export": {
                enabled: true,
                fileName: "Denominaciones",
                id: "BtnExportar",
                allowExportSelectedData: false, texts: { exportAll: "Exportar a Excel" }
            },
            rowAlternationEnabled: true,
            showRowLines: true,
            showColumnLines: true,
            showBorders: true,
            focusedRowEnabled: true,
            key: ["StrIdDenominacion"],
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
                            Maestro_Denominaciones_Obtener();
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
				            DenominacionesIrAGestion();
				            $rootScope.nuevaDenominaciones();
				        }
				    }
				})
            },
            onFocusedRowChanged: function (e) {
                try {
                    CodigoDenominacionesGlobal = e.row.key;
                } catch (e) {
                    $("#gridDenominaciones").dxDataGrid("instance").refresh();
                }
            },
            columns: [
			    {
			        caption: "Gestión",
			        width: 100,
			        showInColumnChooser: false,
			        allowExporting: false,
			        cellTemplate: function (container, options) {

                        Editar = (Editar == true || Editar == "inline-block") ? "inline-block" : "none";
                        Eliminar = (Eliminar == true || Eliminar == "inline-block") ? "inline-block" : "none";

			            $("<div style='display: flex; justify-content: space-around; flex-wrap: nowrap;'>")
                        .append(
                            $("<a style='scale: 1.2; text-decoration: none; margin-right:10px; display:inline-block' title='Ver' class='dx-link dx-link-edit dx-icon-info dx-ver-gestion'></a>&nbsp;&nbsp; ").dxButton({
                                elementAttr: { title: "Ver" },
                                onClick: function () {
							        DenominacionesIrAGestion();
							        $rootScope.editarDenominaciones(options.data, true);
                                }
                            }).removeClass("dx-button dx-button-normal dx-widget")
                        )
						.append(
                            $("<a style='scale: 1.2; text-decoration: none;  margin-right:10px; display:" + Editar + " '  title='Editar' class='dx-link dx-link-edit dx-icon-edit' ></a>&nbsp;&nbsp; ").dxButton({
							elementAttr: { title: "Editar" },
							onClick: function () {
							    DenominacionesIrAGestion();
							    $rootScope.editarDenominaciones(options.data);
							}
						}).removeClass("dx-button dx-button-normal dx-widget")
					    )
					    .append(
                            $("<a style='scale: 1.2; text-decoration: none; display:" + Eliminar + "' class='dx-link dx-link-delete dx-icon-trash dx-eliminar-gestion'></a>&nbsp;&nbsp;").dxButton({
							    elementAttr: { title: "Eliminar" },
							    elementAttr: { title: "Eliminar" },
							    onClick: function () {
							        //Eliminar
							        LoadSwalConfirm('error', 'Proceso', '¿Desea eliminar el registro ' + options.data.StrIdDenominacion + '?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.EliminarDenominaciones, options.data.StrIdDenominacion);
							    }
							}).removeClass("dx-button dx-button-normal dx-widget")
					    )
						    .append($(""))
						    .appendTo(container);
			        }
			    },
				{
				    caption: 'Código',
				    dataField: 'StrIdDenominacion',
                    dataType: 'string'
				},
                {
                    caption: 'Descripción',
                    dataField: 'StrDescripcion',
                    dataType: 'string'
                },
                {
                    caption: 'Valor',
                    dataField: 'IntValor',
                    dataType: 'number',
                    format: {
                        type: "fixedPoint",
                        precision: ptro_gen_porcentaje_decimales,
                    },
                    editorOptions: {
                        format: {
                            type: "fixedPoint",
                            precision: ptro_gen_porcentaje_decimales,
                        }
                    }
                },
            ]
        });
    }

    //Eliminar Denominaciones
    $rootScope.EliminarDenominaciones = function (Denominaciones) {
        SrvDenominaciones.Eliminar(Denominaciones).then(function (data) {
            AlmacenDenominaciones.push([{
                type: "remove",
                key: Denominaciones
            }]);

            DevExpress.ui.notify("Registro eliminado con éxito.", 'success', 3000);
        });
    }

    // Botón actualizar
    $("#BtnActualizarDenominaciones").dxButton({
        icon: "refresh", elementAttr: { title: "Actualizar" },
        onClick: function (e) {
            Maestro_Denominaciones_Obtener();
        }
    });

    //Carga los Datos al array
    $rootScope.cargarDenominaciones = function (data) {
        if (data != "") {
            data.forEach(function (d) {
                Denominaciones_Storage = d;
                AlmacenDenominaciones.push([{ type: "insert", data: Denominaciones_Storage }]);
            });
        }
        //$("#gridDenominaciones").dxDataGrid("instance").refresh();
    }
});

//Controlador de gestión de la Denominaciones
app.controller('GestionDenominacionesController', function GestionDenominacionesController($scope, $rootScope, $location, SrvComboTabla, SrvListaGenerica, SrvDenominaciones) {

    var Datos_Denominaciones_StrIdDenominacion,
        Datos_Denominaciones_StrDescripcion,
        Datos_Denominaciones_IntValor,


		Proceso = "Nuevo";

    var ValidarGestionDenominaciones = "ValidarGestionDenominaciones";
    $("#validacion_Denominaciones").dxValidationSummary(
	{
	    validationGroup: ValidarGestionDenominaciones
	});

    // Código
    $('#txtDenominaciones_StrIdDenominacion').dxTextBox({
        label: "Código",
        tabIndex: codpermiso_Denominaciones + '0',
        accessKey: 'Denominaciones_StrIdDenominacion',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Denominaciones_StrIdDenominacion = data.value;

            // Validar campo vacío
            if (Datos_Denominaciones_StrIdDenominacion == '' || Datos_Denominaciones_StrIdDenominacion == null) {
                $('#txtDenominaciones_StrIdDenominacion').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionDenominaciones,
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
                        message: "El código no permite más de 50 caracteres."
                    }
                    ]
                });
            }
        },
        //onFocusOut: function (data) {
        //    if (Proceso == 'Nuevo') {
        //        MaestroExiste_v2(AlmacenDenominaciones, 'StrIdDenominacion', data.component._changedValue, 'Denominaciones');
        //    }
        //}
    }).dxValidator({
        validationGroup: ValidarGestionDenominaciones,
        validationRules: [
        {
            type: 'required',
            message: 'Código requerido.'
        },
        {
            type: "stringLength",
            max: 50,
            min: 1,
            message: "El código no permite más de 50 caracteres."
        }
        ]
    });

    $('#txtDenominaciones_StrDescripcion').dxTextBox({
        label: "Descripción",
        tabIndex: codpermiso_Denominaciones + '1',
        accessKey: 'Denominaciones_StrDescripcion',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Denominaciones_StrDescripcion = data.value;

            // Validar campo vacío
            if (Datos_Denominaciones_StrDescripcion == '' || Datos_Denominaciones_StrDescripcion == null) {
                $('#txtDenominaciones_StrDescripcion').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionDenominaciones,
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
                        message: "La descripción no permite más de 50 caracteres."
                    }
                    ]
                });
            }
        },
    }).dxValidator({
        validationGroup: ValidarGestionDenominaciones,
        validationRules: [
        {
            type: 'required',
            message: 'Descripción requerida.'
        },
        {
            type: "stringLength",
            max: 50,
            min: 1,
            message: "La descripción no permite más de 50 caracteres."
        }
        ]
    });

    $('#txtDenominaciones_IntValor').dxNumberBox({
        label: "Valor",
        tabIndex: codpermiso_Denominaciones + '2',
        accessKey: 'Denominaciones_IntValor',
        format: {
            type: "fixedPoint",
            precision: ptro_gen_porcentaje_decimales,
        },
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Denominaciones_IntValor = data.value;

            // Validar campo vacío
            if (Datos_Denominaciones_IntValor == '' || Datos_Denominaciones_IntValor == null) {
                $('#txtDenominaciones_IntValor').dxNumberBox({}).dxValidator({
                    validationGroup: ValidarGestionDenominaciones,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Valor requerido.'
                    },
                    ]
                });
            }
        },
    }).dxValidator({
        validationGroup: ValidarGestionDenominaciones,
        validationRules: [
        {
            type: 'required',
            message: 'Valor requerido.'
        },
        ]
    });



    // Botón Guardar
    $("#BtnGuardarDenominaciones").dxButton({
        tabIndex: codpermiso_Denominaciones + '3',
        icon: 'save',
        text: "Guardar",
        type: "default",
        validationGroup: ValidarGestionDenominaciones,
        onClick: function (e) {
            // Validar campo vacío
            if (Datos_Denominaciones_StrIdDenominacion == '' || Datos_Denominaciones_StrIdDenominacion == null) {
                $('#txtDenominaciones_StrIdDenominacion').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionDenominaciones,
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
                        message: "El código no permite más de 50 caracteres."
                    }
                    ]
                });
            }

            if (Datos_Denominaciones_StrDescripcion == '' || Datos_Denominaciones_StrDescripcion == null) {
                $('#txtDenominaciones_StrDescripcion').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionDenominaciones,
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
                        message: "La descripción no permite más de 50 caracteres."
                    }
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_Denominaciones_IntValor == '' || Datos_Denominaciones_IntValor == null) {
                $('#txtDenominaciones_IntValor').dxNumberBox({}).dxValidator({
                    validationGroup: ValidarGestionDenominaciones,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Valor requerido.'
                    },
                    ]
                });
            }

            var result = e.validationGroup.validate();
            if (result.isValid) {
                GuardarDenominaciones();
            }
        }
    });

    // Guardar Denominaciones
    function GuardarDenominaciones() {
        //Nuevo
        if (Proceso == "Nuevo") {

            var ObjDenominaciones = ({
                StrIdDenominacion: Datos_Denominaciones_StrIdDenominacion,
                StrDescripcion: Datos_Denominaciones_StrDescripcion,
                IntValor: Datos_Denominaciones_IntValor,

            });

            var existe_denominacion = MaestroExiste_v2(AlmacenDenominaciones, 'StrIdDenominacion', Datos_Denominaciones_StrIdDenominacion, 'Denominaciones');

            if (!existe_denominacion) {
                SrvDenominaciones.Guardar(ObjDenominaciones).then(function (data) {
                    data = data.Datos;
                    var NuevaDenominaciones = [{
                        StrIdDenominacion: data.StrIdDenominacion,
                        StrDescripcion: data.StrDescripcion,
                        IntValor: data.IntValor,

                    }];

                    CodigoDenominacionesGlobal = data.StrIdDenominacion;
                    $rootScope.cargarDenominaciones(NuevaDenominaciones);
                    FocoRegistro(data.StrIdDenominacion);
                    DenominacionesIrAConsulta();

                    DevExpress.ui.notify("Registro almacenado con éxito.", 'success', 3000);

                }, function (response) {
                    $('#Denominaciones_StrIdDenominacion').focus();
                });
            }
        }

        //Editar
        if (Proceso == "Editar") {

            var ObjDenominaciones = ({
                StrIdDenominacion: Datos_Denominaciones_StrIdDenominacion,
                StrDescripcion: Datos_Denominaciones_StrDescripcion,
                IntValor: Datos_Denominaciones_IntValor,

            });

            SrvDenominaciones.Editar(ObjDenominaciones, CodigoDenominacionesGlobal).then(function (data) {
                data = data.Datos;
                var DenominacionesActualizada = {
                    StrIdDenominacion: data.StrIdDenominacion,
                    StrDescripcion: data.StrDescripcion,
                    IntValor: data.IntValor,

                };

                //Si solo cambio datos de la Denominaciones, entonces solo hacemos update
                AlmacenDenominaciones.push([{
                    type: "update",
                    key: CodigoDenominacionesGlobal,
                    data: DenominacionesActualizada
                }]);

                CodigoDenominacionesGlobal = data.StrIdDenominacion;
                limpiarDenominaciones();
                FocoRegistro(data.StrIdDenominacion);
                DenominacionesIrAConsulta();

                DevExpress.ui.notify("Registro actualizado con éxito.", 'success', 3000);

            }, function (response) {
                $('#Denominaciones_StrIdDenominacion').focus();
            });
        }

    }

    function FocoRegistro(registro) {
        setTimeout(function () {
            $("#gridDenominaciones").dxDataGrid({ focusedRowKey: registro });
        }, 500);
    }

    //Nuevo
    $rootScope.nuevaDenominaciones = function () {
        // Limpiar formulario
        limpiarDenominaciones();

        Proceso = "Nuevo";

        setTimeout(function () {
            //Enviamos el foco a la descripción del registro
            $('input[accessKey="Denominaciones_StrIdDenominacion"]').focus();
        }, 500);

    }

    //Editar
    $rootScope.editarDenominaciones = function (data, solo_ver) {
        //Se agrega este proceso para validar si el usuario le dio ver o editar
        if (solo_ver == undefined) {
            solo_ver = false;
        }

        CodigoDenominacionesGlobal = data.StrIdDenominacion;
        Set_Denominaciones_StrIdDenominacion(data.StrIdDenominacion, true);
        Set_Denominaciones_StrDescripcion(data.StrDescripcion, solo_ver);
        Set_Denominaciones_IntValor(data.IntValor, solo_ver);

        Proceso = "Editar";

        setTimeout(function () {
            $('input[accessKey="Denominaciones_StrDescripcion"]').focus();
        }, 500);

        $("#BtnGuardarDenominaciones").dxButton({
            visible: !solo_ver//Se agrega este proceso para validar si el usuario le dio ver o editar
        });

    }

    limpiarDenominaciones = function () {
        Set_Denominaciones_StrIdDenominacion('', false);
        Set_Denominaciones_StrDescripcion('', false);
        Set_Denominaciones_IntValor('', false);

        Proceso = "Nuevo";
        $('.validation-summary-errors').remove();

        $("#BtnGuardarDenominaciones").dxButton({
            visible: true//Se agrega este proceso para validar si el usuario le dio ver o editar
        });
    }

    $("#BtnCancelarDenominaciones").dxButton({
        tabIndex: codpermiso_Denominaciones + '4',
        icon: "close",
        text: "Cerrar",
        type: "normal",
        onClick: function (e) {
            DenominacionesIrAConsulta();
        }
    });

    document.addEventListener('keyup', function (evt) {
        //Validamos tecla F2 para actualizar
        if (evt.key == 'F2' && Editar == "visibility") {
            //Validamos si la clave primaria del maestro esta llena
            if (CodigoDenominacionesGlobal != undefined && CodigoDenominacionesGlobal != "") {
                AlmacenDenominaciones.byKey(CodigoDenominacionesGlobal).done(function (data) {
                    DenominacionesIrAGestion();
                    $rootScope.editarDenominaciones(data);
                }).fail(function (error) {
                    console.log(error);
                });
            }
        }
    });
});

// Funciones para asignar valores a los campos
function Set_Denominaciones_StrIdDenominacion(StrIdDenominacion_Denominaciones, deshabilitado) {
    $('#txtDenominaciones_StrIdDenominacion').dxTextBox({ value: StrIdDenominacion_Denominaciones, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Denominaciones_StrDescripcion(StrDescripcion_Denominaciones, deshabilitado) {
    $('#txtDenominaciones_StrDescripcion').dxTextBox({ value: StrDescripcion_Denominaciones, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Denominaciones_IntValor(IntValor_Denominaciones, deshabilitado) {
    $('#txtDenominaciones_IntValor').dxNumberBox({ value: IntValor_Denominaciones, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}



// Mostrar lista de Denominaciones
function DenominacionesIrAConsulta() {
    $("#PnlGridDenominaciones").show();
    $("#PnlGestionDenominaciones").hide();
}

// Mostrar formulario de gestión de Denominaciones
function DenominacionesIrAGestion() {
    $("#PnlGridDenominaciones").hide();
    $("#PnlGestionDenominaciones").show();
}
