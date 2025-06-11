
//DevExpress.localization.locale(navigator.language);

var POSParametro1 = [];
var Agregar = false;
var Editar = false;
var Eliminar = false;
var CodigoPOSParametro1Global;

var codpermiso_POSParametro1 = "26401196";

POSParametro1_Storage = [];
AlmacenPOSParametro1 = new DevExpress.data.ArrayStore({
    key: "StrIdParametro",
    data: POSParametro1_Storage
});

app.controller('ConsultaPOSParametro1Controller', function ConsultaPOSParametro1Controller($scope, $rootScope, $location, SrvPOSParametro1) {

    Maestro_POSParametro1_Obtener();

    function Maestro_POSParametro1_Obtener() {

        $("#gridPOSParametro1").dxDataGrid({});
        POSParametro1_Storage = [];
        AlmacenPOSParametro1 = new DevExpress.data.ArrayStore({
            key: "StrIdParametro",
            data: POSParametro1_Storage,
            onPush: function (changes) {
                $("#gridPOSParametro1").dxDataGrid("instance").refresh();
            },
        });
        SrvPOSParametro1.Obtener().then(function (response) {
            $rootScope.consultarPOSParametro1(response);
        });
    }

    $scope.CodigoPOSParametro1;
    //Consultar POSParametro1
    $rootScope.consultarPOSParametro1 = function (data) {

        Agregar = data.Ingresar;
        Editar = data.Editar;
        Eliminar = data.Eliminar;

        data = data.Datos;
        POSParametro1 = data;
        $rootScope.cargarPOSParametro1(POSParametro1);
        $("#gridPOSParametro1").dxDataGrid({
            dataSource: {
                store: AlmacenPOSParametro1,
                reshapeOnPush: true,
                pushAggregationTimeout: 100,
            },
            "export": {
                enabled: true,
                fileName: "POSParametro1",
                id: "BtnExportar",
                allowExportSelectedData: false, texts: { exportAll: "Exportar a Excel" }
            },
            rowAlternationEnabled: true,
            showRowLines: true,
            showColumnLines: true,
            showBorders: true,
            focusedRowEnabled: true,
            key: ["StrIdParametro"],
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
                            Maestro_POSParametro1_Obtener();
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
				            POSParametro1IrAGestion();
				            $rootScope.nuevaPOSParametro1();
				        }
				    }
				})
            },
            onFocusedRowChanged: function (e) {
                try {
                    CodigoPOSParametro1Global = e.row.key;
                } catch (e) {
                    $("#gridPOSParametro1").dxDataGrid("instance").refresh();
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
                                            POSParametro1IrAGestion();
                                            $rootScope.editarPOSParametro1(options.data, true);
                                        }
                                    }).removeClass("dx-button dx-button-normal dx-widget")
                            )
						    .append(
                                $("<a style='scale: 1.2; text-decoration: none;  margin-right:10px; display:" + Editar + " '  title='Editar' class='dx-link dx-link-edit dx-icon-edit' ></a>&nbsp;&nbsp; ").dxButton({
							        elementAttr: { title: "Editar" },
							        onClick: function () {
							            POSParametro1IrAGestion();
							            $rootScope.editarPOSParametro1(options.data);
							        }
							    }).removeClass("dx-button dx-button-normal dx-widget")
					    )
					    .append(
                                $("<a style='scale: 1.2; text-decoration: none; display:" + Eliminar + "' class='dx-link dx-link-delete dx-icon-trash dx-eliminar-gestion'></a>&nbsp;&nbsp;").dxButton({
							        elementAttr: { title: "Eliminar" },
							        elementAttr: { title: "Eliminar" },
							        onClick: function () {
							            //Eliminar
							            LoadSwalConfirm('error', 'Proceso', '¿Desea eliminar el registro ' + options.data.StrIdParametro + '?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.EliminarPOSParametro1, options.data.StrIdParametro);
							        }
							    }).removeClass("dx-button dx-button-normal dx-widget")
					    )
						    .append($(""))
						    .appendTo(container);
			        }
			    },
				{
				    caption: 'Código',
				    dataField: 'StrIdParametro'
				},
                {
                    caption: 'Descripción',
                    dataField: 'StrDescripcion'
                },

            ]
        });
    }

    //Eliminar POSParametro1
    $rootScope.EliminarPOSParametro1 = function (POSParametro1) {
        SrvPOSParametro1.Eliminar(POSParametro1).then(function (data) {
            AlmacenPOSParametro1.push([{
                type: "remove",
                key: POSParametro1
            }]);

            DevExpress.ui.notify("Registro eliminado con éxito", 'success', 3000);
        });
    }

    // Botón actualizar
    $("#BtnActualizarPOSParametro1").dxButton({
        icon: "refresh", elementAttr: { title: "Actualizar" },
        onClick: function (e) {
            Maestro_POSParametro1_Obtener();
        }
    });

    //Carga los Datos al array
    $rootScope.cargarPOSParametro1 = function (data) {
        if (data != "") {
            data.forEach(function (d) {
                POSParametro1_Storage = d;
                AlmacenPOSParametro1.push([{ type: "insert", data: POSParametro1_Storage }]);
            });
        }
        //$("#gridPOSParametro1").dxDataGrid("instance").refresh();
    }
});

//Controlador de gestión de la POSParametro1
app.controller('GestionPOSParametro1Controller', function GestionPOSParametro1Controller($scope, $rootScope, $location, SrvComboTabla, SrvListaGenerica, SrvPOSParametro1) {

    var Datos_POSParametro1_StrIdParametro,
        Datos_POSParametro1_StrDescripcion,


	Proceso = "Nuevo";

    var ValidarGestionPOSParametro1 = "ValidarGestionPOSParametro1";
    $("#validacion_POSParametro1").dxValidationSummary(
	{
	    validationGroup: ValidarGestionPOSParametro1
	});

    // Código
    $('#txtPOSParametro1_StrIdParametro').dxTextBox({
        label: "Código",
        tabIndex: codpermiso_POSParametro1 + '0',
        accessKey: 'POSParametro1_StrIdParametro',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_POSParametro1_StrIdParametro = data.value;

            // Validar campos
            if (Datos_POSParametro1_StrIdParametro == '' || Datos_POSParametro1_StrIdParametro == null || Datos_POSParametro1_StrIdParametro.length > 50) {
                $('#txtPOSParametro1_StrIdParametro').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionPOSParametro1,
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Código requerido(a)'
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
        //onFocusOut: function (data) {
        //    if (Proceso == 'Nuevo') {
        //        MaestroExiste_v2(AlmacenPOSParametro1, 'StrIdParametro', data.component._changedValue, 'POSParametro1');
        //    }
        //}
    }).dxValidator({
        validationGroup: ValidarGestionPOSParametro1,
        validationRules: [
        {
            type: 'required',
            message: 'Código requerido(a)'
        },
        {
            type: "stringLength",
            max: 50,
            min: 1,
            message: "Código permite máximo 50 caracteres."
        }
        ]
    });

    $('#txtPOSParametro1_StrDescripcion').dxTextBox({
        label: "Descripción",
        tabIndex: codpermiso_POSParametro1 + '1',
        accessKey: 'POSParametro1_StrDescripcion',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_POSParametro1_StrDescripcion = data.value;

            // Validar campo vacío
            if (Datos_POSParametro1_StrDescripcion == '' || Datos_POSParametro1_StrDescripcion == null || Datos_POSParametro1_StrDescripcion.length > 50) {
                $('#txtPOSParametro1_StrDescripcion').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionPOSParametro1,
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Descripción requerido(a)'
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
        validationGroup: ValidarGestionPOSParametro1,
        validationRules: [
        {
            type: 'required',
            message: 'Descripción requerido(a)'
        },
        {
            type: "stringLength",
            max: 50,
            min: 1,
            message: "Descripción permite máximo 50 caracteres."
        }
        ]
    });



    // Botón Guardar
    $("#BtnGuardarPOSParametro1").dxButton({
        tabIndex: codpermiso_POSParametro1 + '2',
        icon: 'save',
        text: "Guardar",
        type: "default",
        validationGroup: ValidarGestionPOSParametro1,
        onClick: function (e) {
            // Validar campo vacío
            if (Datos_POSParametro1_StrIdParametro == '' || Datos_POSParametro1_StrIdParametro == null) {
                $('#txtPOSParametro1_StrIdParametro').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionPOSParametro1,
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Código requerido(a)'
                    },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_POSParametro1_StrDescripcion == '' || Datos_POSParametro1_StrDescripcion == null) {
                $('#txtPOSParametro1_StrDescripcion').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionPOSParametro1,
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Descripción requerido(a)'
                    },
                    ]
                });
            }



            var result = e.validationGroup.validate();
            if (result.isValid) {
                GuardarPOSParametro1();
            }
        }
    });

    // Guardar POSParametro1
    function GuardarPOSParametro1() {
        //Nuevo
        if (Proceso == "Nuevo") {

            var ObjPOSParametro1 = ({
                StrIdParametro: Datos_POSParametro1_StrIdParametro,
                StrDescripcion: Datos_POSParametro1_StrDescripcion,

            });

            var existe_param1pos = MaestroExiste_v2(AlmacenPOSParametro1, 'StrIdParametro', Datos_POSParametro1_StrIdParametro, 'POSParametro1');

            if (!existe_param1pos) {
                SrvPOSParametro1.Guardar(ObjPOSParametro1).then(function (data) {
                    data = data.Datos;
                    var NuevaPOSParametro1 = [{
                        StrIdParametro: data.StrIdParametro,
                        StrDescripcion: data.StrDescripcion,

                    }];

                    CodigoPOSParametro1Global = data.StrIdParametro;
                    $rootScope.cargarPOSParametro1(NuevaPOSParametro1);
                    FocoRegistro(data.StrIdParametro);

                    POSParametro1IrAConsulta();
                    //LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
                    DevExpress.ui.notify("Registro almacenado con éxito", 'success', 3000);

                }, function (response) {
                    $('#POSParametro1_StrIdParametro').focus();
                });
            }
        }

        //Editar
        if (Proceso == "Editar") {

            var ObjPOSParametro1 = ({
                StrIdParametro: Datos_POSParametro1_StrIdParametro,
                StrDescripcion: Datos_POSParametro1_StrDescripcion,

            });

            SrvPOSParametro1.Editar(ObjPOSParametro1, CodigoPOSParametro1Global).then(function (data) {
                data = data.Datos;
                var POSParametro1Actualizada = {
                    StrIdParametro: data.StrIdParametro,
                    StrDescripcion: data.StrDescripcion,

                };

                //Si solo cambio datos de la POSParametro1, entonces solo hacemos update
                AlmacenPOSParametro1.push([{
                    type: "update",
                    key: CodigoPOSParametro1Global,
                    data: POSParametro1Actualizada
                }]);

                CodigoPOSParametro1Global = data.StrIdParametro;
                limpiarPOSParametro1();
                FocoRegistro(data.StrIdParametro);
                POSParametro1IrAConsulta();

                //LoadSwalBasic('success', 'Notificación', 'Registro actualizado correctamente.', 'btn btn-success', 'Aceptar');
                DevExpress.ui.notify("Registro actualizado con éxito", 'success', 3000);

            }, function (response) {
                $('#POSParametro1_StrIdParametro').focus();
            });
        }

    }

    function FocoRegistro(registro) {
        setTimeout(function () {
            $("#gridPOSParametro1").dxDataGrid({ focusedRowKey: registro });
        }, 500);
    }

    //Nuevo
    $rootScope.nuevaPOSParametro1 = function () {
        // Limpiar formulario
        limpiarPOSParametro1();

        Proceso = "Nuevo";

        $('input[accesskey="POSParametro1_StrIdParametro"]').attr('id', 'POSParametro1_StrIdParametro');
        $('#POSParametro1_StrIdParametro').focus();

    }

    //Editar
    $rootScope.editarPOSParametro1 = function (data, solo_ver) {
        //Se agrega este proceso para validar si el usuario le dio ver o editar
        if (solo_ver == undefined) {
            solo_ver = false;
        }

        CodigoPOSParametro1Global = data.StrIdParametro;
        Set_POSParametro1_StrIdParametro(data.StrIdParametro, true);
        Set_POSParametro1_StrDescripcion(data.StrDescripcion, solo_ver);

        Proceso = "Editar";

        $('input[accesskey="POSParametro1_StrDescripcion"]').attr('id', 'POSParametro1_StrDescripcion');
        $('#POSParametro1_StrDescripcion').focus();

        $("#BtnGuardarPOSParametro1").dxButton({
            visible: !solo_ver//Se agrega este proceso para validar si el usuario le dio ver o editar
        });
    }

    // Función para limpiar el formulario de POSParametro1
    limpiarPOSParametro1 = function () {
        Set_POSParametro1_StrIdParametro('', false);
        Set_POSParametro1_StrDescripcion('', false);

        Proceso = "Nuevo";
        $('.validation-summary-errors').remove();

        $("#BtnGuardarPOSParametro1").dxButton({
            visible: true//Se agrega este proceso para validar si el usuario le dio ver o editar
        });
    }

    $("#BtnCancelarPOSParametro1").dxButton({
        tabIndex: codpermiso_POSParametro1 + '3',
        icon: "close",
        text: "Cerrar",
        type: "normal",
        onClick: function (e) {
            POSParametro1IrAConsulta();
        }
    });

    document.addEventListener('keyup', function (evt) {
        //Validamos tecla F2 para actualizar
        if (evt.key == 'F2' && Editar == "visibility") {
            //Validamos si la clave primaria del maestro esta llena
            if (CodigoPOSParametro1Global != undefined && CodigoPOSParametro1Global != "") {
                AlmacenPOSParametro1.byKey(CodigoPOSParametro1Global).done(function (data) {
                    POSParametro1IrAGestion();
                    $rootScope.editarPOSParametro1(data);
                }).fail(function (error) {
                    console.log(error);
                });
            }
        }
    });
});

// Funciones para asignar valores a los campos
function Set_POSParametro1_StrIdParametro(StrIdParametro_POSParametro1, deshabilitado) {
    $('#txtPOSParametro1_StrIdParametro').dxTextBox({ value: StrIdParametro_POSParametro1, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_POSParametro1_StrDescripcion(StrDescripcion_POSParametro1, deshabilitado) {
    $('#txtPOSParametro1_StrDescripcion').dxTextBox({ value: StrDescripcion_POSParametro1, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}



// Mostrar lista de POSParametro1
function POSParametro1IrAConsulta() {
    $("#PnlGridPOSParametro1").show();
    $("#PnlGestionPOSParametro1").hide();
}

// Mostrar formulario de gestión de POSParametro1
function POSParametro1IrAGestion() {
    $("#PnlGridPOSParametro1").hide();
    $("#PnlGestionPOSParametro1").show();
}
