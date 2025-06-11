
//DevExpress.localization.locale(navigator.language);

var POSParametro2 = [];
var Agregar = false;
var Editar = false;
var Eliminar = false;
var CodigoPOSParametro2Global;

var codpermiso_POSParametro2 = "26401197";

POSParametro2_Storage = [];
AlmacenPOSParametro2 = new DevExpress.data.ArrayStore({
    key: "StrIdParametro",
    data: POSParametro2_Storage
});

app.controller('ConsultaPOSParametro2Controller', function ConsultaPOSParametro2Controller($scope, $rootScope, $location, SrvPOSParametro2) {

    Maestro_POSParametro2_Obtener();

    function Maestro_POSParametro2_Obtener() {

        $("#gridPOSParametro2").dxDataGrid({});
        POSParametro2_Storage = [];
        AlmacenPOSParametro2 = new DevExpress.data.ArrayStore({
            key: "StrIdParametro",
            data: POSParametro2_Storage,
            onPush: function (changes) {
                $("#gridPOSParametro2").dxDataGrid("instance").refresh();
            },
        });
        SrvPOSParametro2.Obtener().then(function (response) {
            $rootScope.consultarPOSParametro2(response);
        });
    }

    $scope.CodigoPOSParametro2;
    //Consultar POSParametro2
    $rootScope.consultarPOSParametro2 = function (data) {

        Agregar = data.Ingresar;
        Editar = data.Editar;
        Eliminar = data.Eliminar;

        data = data.Datos;
        POSParametro2 = data;
        $rootScope.cargarPOSParametro2(POSParametro2);
        $("#gridPOSParametro2").dxDataGrid({
            dataSource: {
                store: AlmacenPOSParametro2,
                reshapeOnPush: true,
                pushAggregationTimeout: 100,
            },
            "export": {
                enabled: true,
                fileName: "POSParametro2",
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
                            Maestro_POSParametro2_Obtener();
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
				            POSParametro2IrAGestion();
				            $rootScope.nuevaPOSParametro2();
				        }
				    }
				})
            },
            onFocusedRowChanged: function (e) {
                try {
                    CodigoPOSParametro2Global = e.row.key;
                } catch (e) {
                    $("#gridPOSParametro2").dxDataGrid("instance").refresh();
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
							        POSParametro2IrAGestion();
							        $rootScope.editarPOSParametro2(options.data, true);
                                    }
                                }).removeClass("dx-button dx-button-normal dx-widget")
                        )
						.append(
                                $("<a style='scale: 1.2; text-decoration: none;  margin-right:10px; display:" + Editar + " '  title='Editar' class='dx-link dx-link-edit dx-icon-edit' ></a>&nbsp;&nbsp; ").dxButton({
							    elementAttr: { title: "Editar" },
							    onClick: function () {
							        POSParametro2IrAGestion();
							        $rootScope.editarPOSParametro2(options.data);
							    }
							}).removeClass("dx-button dx-button-normal dx-widget")
					    )
					    .append(
                                $("<a style='scale: 1.2; text-decoration: none; display:" + Eliminar + "' class='dx-link dx-link-delete dx-icon-trash dx-eliminar-gestion'></a>&nbsp;&nbsp;").dxButton({
							        elementAttr: { title: "Eliminar" },
							        elementAttr: { title: "Eliminar" },
							        onClick: function () {
							            //Eliminar
							            LoadSwalConfirm('error', 'Proceso', '¿Desea eliminar el registro ' + options.data.StrIdParametro + '?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.EliminarPOSParametro2, options.data.StrIdParametro);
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

    //Eliminar POSParametro2
    $rootScope.EliminarPOSParametro2 = function (POSParametro2) {
        SrvPOSParametro2.Eliminar(POSParametro2).then(function (data) {
            AlmacenPOSParametro2.push([{
                type: "remove",
                key: POSParametro2
            }]);

            DevExpress.ui.notify("Registro eliminado con éxito", 'success', 3000);
        });
    }

    // Botón actualizar
    $("#BtnActualizarPOSParametro2").dxButton({
        icon: "refresh", elementAttr: { title: "Actualizar" },
        onClick: function (e) {
            Maestro_POSParametro2_Obtener();
        }
    });

    //Carga los Datos al array
    $rootScope.cargarPOSParametro2 = function (data) {
        if (data != "") {
            data.forEach(function (d) {
                POSParametro2_Storage = d;
                AlmacenPOSParametro2.push([{ type: "insert", data: POSParametro2_Storage }]);
            });
        }
        //$("#gridPOSParametro2").dxDataGrid("instance").refresh();
    }
});

//Controlador de gestión de la POSParametro2
app.controller('GestionPOSParametro2Controller', function GestionPOSParametro2Controller($scope, $rootScope, $location, SrvComboTabla, SrvListaGenerica, SrvPOSParametro2) {

    var Datos_POSParametro2_StrIdParametro,
Datos_POSParametro2_StrDescripcion,


		Proceso = "Nuevo";

    var ValidarGestionPOSParametro2 = "ValidarGestionPOSParametro2";
    $("#validacion_POSParametro2").dxValidationSummary(
	{
	    validationGroup: ValidarGestionPOSParametro2
	});

    // Código
    $('#txtPOSParametro2_StrIdParametro').dxTextBox({
        label: "Código",
        tabIndex: codpermiso_POSParametro2 + '0',
        accessKey: 'POSParametro2_StrIdParametro',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_POSParametro2_StrIdParametro = data.value;

            // Validar campo vacío
            if (Datos_POSParametro2_StrIdParametro == '' || Datos_POSParametro2_StrIdParametro == null || Datos_POSParametro2_StrIdParametro.length > 50) {
                $('#txtPOSParametro2_StrIdParametro').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionPOSParametro2,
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
        //        MaestroExiste_v2(AlmacenPOSParametro2, 'StrIdParametro', data.component._changedValue, 'POSParametro2');
        //    }
        //}
    }).dxValidator({
        validationGroup: ValidarGestionPOSParametro2,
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

    $('#txtPOSParametro2_StrDescripcion').dxTextBox({
        label: "Descripción",
        tabIndex: codpermiso_POSParametro2 + '1',
        accessKey: 'POSParametro2_StrDescripcion',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_POSParametro2_StrDescripcion = data.value;

            // Validar campos
            if (Datos_POSParametro2_StrDescripcion == '' || Datos_POSParametro2_StrDescripcion == null || Datos_POSParametro2_StrDescripcion.length > 50) {
                $('#txtPOSParametro2_StrDescripcion').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionPOSParametro2,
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
        validationGroup: ValidarGestionPOSParametro2,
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
    $("#BtnGuardarPOSParametro2").dxButton({
        tabIndex: codpermiso_POSParametro2 + '2',
        icon: 'save',
        text: "Guardar",
        type: "default",
        validationGroup: ValidarGestionPOSParametro2,
        onClick: function (e) {
            // Validar campo vacío
            if (Datos_POSParametro2_StrIdParametro == '' || Datos_POSParametro2_StrIdParametro == null) {
                $('#txtPOSParametro2_StrIdParametro').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionPOSParametro2,
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Código requerido(a)'
                    },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_POSParametro2_StrDescripcion == '' || Datos_POSParametro2_StrDescripcion == null) {
                $('#txtPOSParametro2_StrDescripcion').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionPOSParametro2,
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
                GuardarPOSParametro2();
            }
        }
    });

    // Guardar POSParametro2
    function GuardarPOSParametro2() {
        //Nuevo
        if (Proceso == "Nuevo") {

            var ObjPOSParametro2 = ({
                StrIdParametro: Datos_POSParametro2_StrIdParametro,
                StrDescripcion: Datos_POSParametro2_StrDescripcion,

            });

            var existe_param2pos = MaestroExiste_v2(AlmacenPOSParametro2, 'StrIdParametro', Datos_POSParametro2_StrIdParametro, 'POSParametro2');

            if (!existe_param2pos) {
                SrvPOSParametro2.Guardar(ObjPOSParametro2).then(function (data) {
                    data = data.Datos;
                    var NuevaPOSParametro2 = [{
                        StrIdParametro: data.StrIdParametro,
                        StrDescripcion: data.StrDescripcion,

                    }];

                    CodigoPOSParametro2Global = data.StrIdParametro;
                    $rootScope.cargarPOSParametro2(NuevaPOSParametro2);
                    FocoRegistro(data.StrIdParametro);
                    POSParametro2IrAConsulta();

                    //LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
                    DevExpress.ui.notify("Registro almacenado con éxito", 'success', 3000);

                }, function (response) {
                    $('#POSParametro2_StrIdParametro').focus();
                });
            }
        }

        //Editar
        if (Proceso == "Editar") {

            var ObjPOSParametro2 = ({
                StrIdParametro: Datos_POSParametro2_StrIdParametro,
                StrDescripcion: Datos_POSParametro2_StrDescripcion,

            });

            SrvPOSParametro2.Editar(ObjPOSParametro2, CodigoPOSParametro2Global).then(function (data) {
                data = data.Datos;
                var POSParametro2Actualizada = {
                    StrIdParametro: data.StrIdParametro,
                    StrDescripcion: data.StrDescripcion,

                };

                //Si solo cambio datos de la POSParametro2, entonces solo hacemos update
                AlmacenPOSParametro2.push([{
                    type: "update",
                    key: CodigoPOSParametro2Global,
                    data: POSParametro2Actualizada
                }]);

                CodigoPOSParametro2Global = data.StrIdParametro;
                limpiarPOSParametro2();
                FocoRegistro(data.StrIdParametro);
                POSParametro2IrAConsulta();

                //LoadSwalBasic('success', 'Notificación', 'Registro actualizado correctamente.', 'btn btn-success', 'Aceptar');
                DevExpress.ui.notify("Registro actualizado con éxito", 'success', 3000);

            }, function (response) {
                $('#POSParametro2_StrIdParametro').focus();
            });
        }

    }

    function FocoRegistro(registro) {
        setTimeout(function () {
            $("#gridPOSParametro2").dxDataGrid({ focusedRowKey: registro });
        }, 500);
    }

    //Nuevo
    $rootScope.nuevaPOSParametro2 = function () {
        // Limpiar formulario
        limpiarPOSParametro2();

        Proceso = "Nuevo";

        $('input[accesskey="POSParametro2_StrIdParametro"]').attr('id', 'POSParametro2_StrIdParametro');
        $('#POSParametro2_StrIdParametro').focus();

    }

    //Editar
    $rootScope.editarPOSParametro2 = function (data, solo_ver) {
        //Se agrega este proceso para validar si el usuario le dio ver o editar
        if (solo_ver == undefined) {
            solo_ver = false;
        }

        CodigoPOSParametro2Global = data.StrIdParametro;
        Set_POSParametro2_StrIdParametro(data.StrIdParametro, true);
        Set_POSParametro2_StrDescripcion(data.StrDescripcion, solo_ver);

        Proceso = "Editar";

        $('input[accesskey="POSParametro2_StrDescripcion"]').attr('id', 'POSParametro2_StrDescripcion');
        $('#POSParametro2_StrDescripcion').focus();

        $("#BtnGuardarPOSParametro2").dxButton({
            visible: !solo_ver//Se agrega este proceso para validar si el usuario le dio ver o editar
        });
    }

    // Función para limpiar el formulario de POSParametro2
    limpiarPOSParametro2 = function () {
        Set_POSParametro2_StrIdParametro('', false);
        Set_POSParametro2_StrDescripcion('', false);

        Proceso = "Nuevo";
        $('.validation-summary-errors').remove();

        $("#BtnGuardarPOSParametro2").dxButton({
            visible: true//Se agrega este proceso para validar si el usuario le dio ver o editar
        });
    }

    $("#BtnCancelarPOSParametro2").dxButton({
        tabIndex: codpermiso_POSParametro2 + '3',
        icon: "close",
        text: "Cerrar",
        type: "normal",
        onClick: function (e) {
            POSParametro2IrAConsulta();
        }
    });

    document.addEventListener('keyup', function (evt) {
        //Validamos tecla F2 para actualizar
        if (evt.key == 'F2' && Editar == "visibility") {
            //Validamos si la clave primaria del maestro esta llena
            if (CodigoPOSParametro2Global != undefined && CodigoPOSParametro2Global != "") {
                AlmacenPOSParametro2.byKey(CodigoPOSParametro2Global).done(function (data) {
                    POSParametro2IrAGestion();
                    $rootScope.editarPOSParametro2(data);
                }).fail(function (error) {
                    console.log(error);
                });
            }
        }
    });
});

// Funciones para asignar valores a los campos
function Set_POSParametro2_StrIdParametro(StrIdParametro_POSParametro2, deshabilitado) {
    $('#txtPOSParametro2_StrIdParametro').dxTextBox({ value: StrIdParametro_POSParametro2, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_POSParametro2_StrDescripcion(StrDescripcion_POSParametro2, deshabilitado) {
    $('#txtPOSParametro2_StrDescripcion').dxTextBox({ value: StrDescripcion_POSParametro2, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

// Mostrar lista de POSParametro2
function POSParametro2IrAConsulta() {
    $("#PnlGridPOSParametro2").show();
    $("#PnlGestionPOSParametro2").hide();
}

// Mostrar formulario de gestión de POSParametro2
function POSParametro2IrAGestion() {
    $("#PnlGridPOSParametro2").hide();
    $("#PnlGestionPOSParametro2").show();
}
