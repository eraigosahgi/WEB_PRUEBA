
//DevExpress.localization.locale(navigator.language);

var TerParametro5 = [];
var AgregarTerParametro5 = false;
var EditarTerParametro5 = false;
var EliminarTerParametro5 = false;
var CodigoTerParametro5Global;
var codpermiso_TerParametro5 = "101263";

TerParametro5_Storage = [];
AlmacenTerParametro5 = new DevExpress.data.ArrayStore({
    key: "StrIdParametro",
    data: TerParametro5_Storage
});

app.controller('ConsultaTerParametro5Controller', function ConsultaTerParametro5Controller($scope, $rootScope, $location, SrvTerParametro5) {

    Maestro_TerParametro5_Obtener();

    function Maestro_TerParametro5_Obtener() {

        $("#gridTerParametro5").dxDataGrid({});
        TerParametro5_Storage = [];
        AlmacenTerParametro5 = new DevExpress.data.ArrayStore({
            key: "StrIdParametro",
            data: TerParametro5_Storage,
            onPush: function (changes) {
                $("#gridTerParametro5").dxDataGrid("instance").refresh();
            },
        });
        SrvTerParametro5.Obtener().then(function (response) {
            $rootScope.consultarTerParametro5(response);
        });
    }

    $scope.CodigoTerParametro5;
    //Consultar TerParametro5
    $rootScope.consultarTerParametro5 = function (data) {

        AgregarTerParametro5 = data.Ingresar;
        EditarTerParametro5 = data.Editar;
        EliminarTerParametro5 = data.Eliminar;

        data = data.Datos;
        TerParametro5 = data;
        $rootScope.cargarTerParametro5(TerParametro5);
        $("#gridTerParametro5").dxDataGrid({
            dataSource: {
                store: AlmacenTerParametro5,
                reshapeOnPush: true,
                pushAggregationTimeout: 100,
            },
            "export": {
                enabled: true,
                fileName: "TerParametro5",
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
                            Maestro_TerParametro5_Obtener();
                        }
                    }
                },
				{
				    location: "after",
				    widget: "dxButton",
				    visible: AgregarTerParametro5,
				    options: {
				        icon: "add", elementAttr: { title: "Nuevo" },
				        onClick: function () {
				            TerParametro5IrAGestion();
				            $rootScope.nuevaTerParametro5();
				        }
				    }
				})
            },
            onFocusedRowChanged: function (e) {
                try {
                    CodigoTerParametro5Global = e.row.key;
                } catch (e) {
                    $("#gridTerParametro5").dxDataGrid("instance").refresh();
                }
            },
            columns: [
			    {
			        caption: "Gestión",
			        width: 100,
			        showInColumnChooser: false,
			        allowExporting: false,
			        cellTemplate: function (container, options) {

			            EditarTerParametro5 = (EditarTerParametro5 == true || EditarTerParametro5 == "inline-block") ? "inline-block" : "none";
			            EliminarTerParametro5 = (EliminarTerParametro5 == true || EliminarTerParametro5 == "inline-block") ? "inline-block" : "none";

			            $("<div style='display: flex; justify-content: space-around; flex-wrap: nowrap;'>")
                            .append(
                                $("<a style='scale: 1.2; text-decoration: none; margin-right:10px; display:inline-block' title='Ver' class='dx-link dx-link-edit dx-icon-info dx-ver-gestion'></a>&nbsp;&nbsp; ").dxButton({
                                    elementAttr: { title: "Ver" },
                                    onClick: function () {
                                        TerParametro5IrAGestion();
                                        $rootScope.editarTerParametro5(options.data, true);
                                    }
                                }).removeClass("dx-button dx-button-normal dx-widget")
                            )
							.append(
							    $("<a style='scale: 1.2; text-decoration: none; margin-right:10px; display:" + EditarTerParametro5 + " '  title='Editar' class='dx-link dx-link-edit dx-icon-edit' ></a>&nbsp;&nbsp; ").dxButton({
							        elementAttr: { title: "Editar" },
							        onClick: function () {
							            TerParametro5IrAGestion();
							            $rootScope.editarTerParametro5(options.data);
							        }
							    }).removeClass("dx-button dx-button-normal dx-widget")
					        )
					        .append(
							        $("<a style='scale: 1.2; text-decoration: none; display:" + EliminarTerParametro5 + "' class='dx-eliminar-gestion dx-link dx-link-delete dx-icon-trash'></a>&nbsp;&nbsp;").dxButton({
							            elementAttr: { title: "Eliminar" },
							            onClick: function () {
							                //Eliminar
							                LoadSwalConfirm('error', 'Proceso', '¿Desea eliminar el registro ' + options.data.StrIdParametro + '?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.EliminarTerParametro5, options.data.StrIdParametro);
							            }
							        }).removeClass("dx-button dx-button-normal dx-widget")
					        )
						    .append($(""))
						    .appendTo(container);
			        }
			    },
				{
				    caption: 'StrIdParametro',
				    dataField: 'StrIdParametro'
				},
                {
                    caption: 'StrDescripcion',
                    dataField: 'StrDescripcion'
                },
            ]
        });
    }

    //Eliminar TerParametro5
    $rootScope.EliminarTerParametro5 = function (TerParametro5) {
        SrvTerParametro5.Eliminar(TerParametro5).then(function (data) {
            AlmacenTerParametro5.push([{
                type: "remove",
                key: TerParametro5
            }]);

            DevExpress.ui.notify("Registro eliminado con éxito", 'success', 3000);
        });
    }

    // Botón actualizar
    $("#BtnActualizarTerParametro5").dxButton({
        icon: "refresh", elementAttr: { title: "Actualizar" },
        onClick: function (e) {
            Maestro_TerParametro5_Obtener();
        }
    });

    //Carga los Datos al array
    $rootScope.cargarTerParametro5 = function (data) {
        if (data != "") {
            data.forEach(function (d) {
                TerParametro5_Storage = d;
                AlmacenTerParametro5.push([{ type: "insert", data: TerParametro5_Storage }]);
            });
        }
        //$("#gridTerParametro5").dxDataGrid("instance").refresh();
    }
});

//Controlador de gestión de la TerParametro5
app.controller('GestionTerParametro5Controller', function GestionTerParametro5Controller($scope, $rootScope, $location, SrvComboTabla, SrvListaGenerica, SrvTerParametro5) {

    var Datos_TerParametro5_StrIdParametro,
        Datos_TerParametro5_StrDescripcion,

		Proceso = "Nuevo";

    var ValidarGestionTerParametro5 = "ValidarGestionTerParametro5";
    $("#validacion_TerParametro5").dxValidationSummary(
	{
	    validationGroup: ValidarGestionTerParametro5
	});

    // Código
    $('#txtTerParametro5_StrIdParametro').dxTextBox({
        label: "Código",
        tabIndex: codpermiso_TerParametro5 + '0',
        accessKey: 'TerParametro5_StrIdParametro',
        onValueChanged: function (data) {
            Datos_TerParametro5_StrIdParametro = data.value;

            $('#txtTerParametro5_StrIdParametro').dxTextBox({}).dxValidator({
                validationGroup: ValidarGestionTerParametro5,
                validationRules: [
                {
                    type: "required",
                    message: "Código requerido."
                }, {
                    type: "stringLength",
                    max: 50,
                    min: 1,
                    message: "Código no puede ser mayor a 50 caracteres."
                }, {
                    type: "pattern",
                    pattern: "^[a-zA-Z0-9]+$",
                    message: "Código no permite caracteres especiales."
                }]
            });
        },
    }).dxValidator({
        validationGroup: ValidarGestionTerParametro5,
        validationRules: [
        {
            type: "required",
            message: "Código requerido."
        }, {
            type: "stringLength",
            max: 50,
            min: 1,
            message: "Código no puede ser mayor a 50 caracteres."
        }, {
            type: "pattern",
            pattern: "^[a-zA-Z0-9]+$",
            message: "Código no permite caracteres especiales."
        }]
    });

    $('#txtTerParametro5_StrDescripcion').dxTextBox({
        label: "Descripción",
        tabIndex: codpermiso_TerParametro5 + '1',
        accessKey: 'TerParametro5_StrDescripcion',
        onValueChanged: function (data) {
            Datos_TerParametro5_StrDescripcion = data.value;
            $('#txtTerParametro5_StrDescripcion').dxTextBox({}).dxValidator({
                validationGroup: ValidarGestionTerParametro5,
                validationRules: [
                {
                    type: 'required',
                    message: 'Descripción requerida.'
                }, {
                    type: 'stringLength',
                    max: 50,
                    min: 1,
                    message: 'Descripción no puede ser mayor a 50 caracteres.'
                }]
            });
        },
    }).dxValidator({
        validationGroup: ValidarGestionTerParametro5,
        validationRules: [
        {
            type: 'required',
            message: 'Descripción requerida.'
        }, {
            type: 'stringLength',
            max: 50,
            min: 1,
            message: 'Descripción no puede ser mayor a 50 caracteres.'
        }]
    });



    // Botón Guardar
    $("#BtnGuardarTerParametro5").dxButton({
        tabIndex: codpermiso_TerParametro5 + '2',
        icon: 'save',
        text: "Guardar",
        type: "default",
        validationGroup: ValidarGestionTerParametro5,
        onClick: function (e) {
                $('#txtTerParametro5_StrIdParametro').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionTerParametro5,
                    validationRules: [
                    {
                        type: "required",
                        message: "Código requerido."
                    }, {
                        type: "stringLength",
                        max: 50,
                        min: 1,
                        message: "Código no puede ser mayor a 50 caracteres."
                    }, {
                        type: "pattern",
                        pattern: "^[a-zA-Z0-9]+$",
                        message: "Código no permite caracteres especiales."
                    }]
                });

                $('#txtTerParametro5_StrDescripcion').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionTerParametro5,
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Descripción requerida.'
                    }, {
                        type: 'stringLength',
                        max: 50,
                        min: 1,
                        message: 'Descripción no puede ser mayor a 50 caracteres.'
                    }]
                });



            var result = e.validationGroup.validate();
            if (result.isValid) {
                GuardarTerParametro5();
            }
        }
    });

    // Guardar TerParametro5
    function GuardarTerParametro5() {
        //Nuevo
        if (Proceso == "Nuevo") {

            var ObjTerParametro5 = ({
                StrIdParametro: Datos_TerParametro5_StrIdParametro,
                StrDescripcion: Datos_TerParametro5_StrDescripcion,

            });

            var existe_TerParametro5 = MaestroExiste_v2(AlmacenTerParametro5, 'StrIdParametro', Datos_TerParametro5_StrIdParametro, 'TerParametro5');

            if (!existe_TerParametro5) {
                SrvTerParametro5.Guardar(ObjTerParametro5).then(function (data) {
                    data = data.Datos;
                    var NuevaTerParametro5 = [{
                        StrIdParametro: data.StrIdParametro,
                        StrDescripcion: data.StrDescripcion,

                    }];

                    CodigoTerParametro5Global = data.StrIdParametro;
                    $rootScope.cargarTerParametro5(NuevaTerParametro5);
                    FocoRegistro(data.StrIdParametro);
                    TerParametro5IrAConsulta();
                    DevExpress.ui.notify("Registro almacenado con éxito", 'success', 3000);
                }
                , function (response) {
                    $('#TerParametro5_StrIdParametro').focus();
                });
            }
        }

        //Editar
        if (Proceso == "Editar") {

            var ObjTerParametro5 = ({
                StrIdParametro: Datos_TerParametro5_StrIdParametro,
                StrDescripcion: Datos_TerParametro5_StrDescripcion,

            });

            SrvTerParametro5.Editar(ObjTerParametro5, CodigoTerParametro5Global).then(function (data) {
                data = data.Datos;
                var TerParametro5Actualizada = {
                    StrIdParametro: data.StrIdParametro,
                    StrDescripcion: data.StrDescripcion,

                };

                //Si solo cambio datos de la TerParametro5, entonces solo hacemos update
                AlmacenTerParametro5.push([{
                    type: "update",
                    key: CodigoTerParametro5Global,
                    data: TerParametro5Actualizada
                }]);

                CodigoTerParametro5Global = data.StrIdParametro;
                limpiarTerParametro5();
                FocoRegistro(data.StrIdParametro);
                DevExpress.ui.notify("Registro actualizado con éxito", 'success', 3000);

                TerParametro5IrAConsulta();

            }, function (response) {
                $('#TerParametro5_StrIdParametro').focus();
            });
        }

    }

    function FocoRegistro(registro) {
        setTimeout(function () {
            $("#gridTerParametro5").dxDataGrid({ focusedRowKey: registro });
        }, 500);
    }

    //Nuevo
    $rootScope.nuevaTerParametro5 = function () {
        // Limpiar formulario
        limpiarTerParametro5();

        Proceso = "Nuevo";

        $('input[accesskey="TerParametro5_StrIdParametro"]').attr('id', 'TerParametro5_StrIdParametro');
        $('#TerParametro5_StrIdParametro').focus();

    }

    //Editar
    $rootScope.editarTerParametro5 = function (data, solo_ver) {
        //Se agrega este proceso para validar si el usuario le dio ver o editar
        if (solo_ver == undefined) {
            solo_ver = false;
        }

        CodigoTerParametro5Global = data.StrIdParametro;
        Set_TerParametro5_StrIdParametro(data.StrIdParametro, true);
        Set_TerParametro5_StrDescripcion(data.StrDescripcion, solo_ver);

        Proceso = "Editar";

        $('input[accesskey="TerParametro5_StrDescripcion"]').attr('id', 'TerParametro5_StrDescripcion');
        $('#TerParametro5_StrDescripcion').focus();

        $("#BtnGuardarTerParametro5").dxButton({
            visible: !solo_ver //Se agrega este proceso para validar si el usuario le dio ver o editar
        });

    }

    // Función para limpiar el formulario de TerParametro5
    limpiarTerParametro5 = function () {
        Set_TerParametro5_StrIdParametro('', false);
        Set_TerParametro5_StrDescripcion('', false);


        Proceso = "Nuevo";
        $('.validation-summary-errors').remove();

        $("#BtnGuardarTerParametro5").dxButton({
            visible: true //Se agrega este proceso para validar si el usuario le dio ver o editar
        });
    }

    $("#BtnCancelarTerParametro5").dxButton({
        tabIndex: codpermiso_TerParametro5 + '3',
        icon: "close",
        text: "Cerrar",
        type: "normal",
        onClick: function (e) {
            TerParametro5IrAConsulta();
        }
    });
});

// Funciones para asignar valores a los campos
function Set_TerParametro5_StrIdParametro(StrIdParametro_TerParametro5, deshabilitado) {
    $('#txtTerParametro5_StrIdParametro').dxTextBox({ value: StrIdParametro_TerParametro5, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_TerParametro5_StrDescripcion(StrDescripcion_TerParametro5, deshabilitado) {
    $('#txtTerParametro5_StrDescripcion').dxTextBox({ value: StrDescripcion_TerParametro5, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}



// Mostrar lista de TerParametro5
function TerParametro5IrAConsulta() {
    $("#PnlGridTerParametro5").show();
    $("#PnlGestionTerParametro5").hide();
}

// Mostrar formulario de gestión de TerParametro5
function TerParametro5IrAGestion() {
    $("#PnlGridTerParametro5").hide();
    $("#PnlGestionTerParametro5").show();
}
