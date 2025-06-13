
//DevExpress.localization.locale(navigator.language);

var TerParametro3 = [];
var AgregarTerParametro3 = false;
var EditarTerParametro3 = false;
var EliminarTerParametro3 = false;
var CodigoTerParametro3Global;
var codpermiso_TerParametro3 = "101261";

TerParametro3_Storage = [];
AlmacenTerParametro3 = new DevExpress.data.ArrayStore({
    key: "StrIdParametro",
    data: TerParametro3_Storage
});

app.controller('ConsultaTerParametro3Controller', function ConsultaTerParametro3Controller($scope, $rootScope, $location, SrvTerParametro3) {

    Maestro_TerParametro3_Obtener();

    function Maestro_TerParametro3_Obtener() {

        $("#gridTerParametro3").dxDataGrid({});
        TerParametro3_Storage = [];
        AlmacenTerParametro3 = new DevExpress.data.ArrayStore({
            key: "StrIdParametro",
            data: TerParametro3_Storage,
            onPush: function (changes) {
                $("#gridTerParametro3").dxDataGrid("instance").refresh();
            },
        });
        SrvTerParametro3.Obtener().then(function (response) {
            $rootScope.consultarTerParametro3(response);
        });
    }

    $scope.CodigoTerParametro3;
    //Consultar TerParametro3
    $rootScope.consultarTerParametro3 = function (data) {

        AgregarTerParametro3 = data.Ingresar;
        EditarTerParametro3 = data.Editar;
        EliminarTerParametro3 = data.Eliminar;

        data = data.Datos;
        TerParametro3 = data;
        $rootScope.cargarTerParametro3(TerParametro3);
        $("#gridTerParametro3").dxDataGrid({
            dataSource: {
                store: AlmacenTerParametro3,
                reshapeOnPush: true,
                pushAggregationTimeout: 100,
            },
            "export": {
                enabled: true,
                fileName: "TerParametro3",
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
                            Maestro_TerParametro3_Obtener();
                        }
                    }
                },
				{
				    location: "after",
				    widget: "dxButton",
				    visible: AgregarTerParametro3,
				    options: {
				        icon: "add", elementAttr: { title: "Nuevo" },
				        onClick: function () {
				            TerParametro3IrAGestion();
				            $rootScope.nuevaTerParametro3();
				        }
				    }
				})
            },
            onFocusedRowChanged: function (e) {
                try {
                    CodigoTerParametro3Global = e.row.key;
                } catch (e) {
                    $("#gridTerParametro3").dxDataGrid("instance").refresh();
                }
            },
            columns: [
			    {
			        caption: "Gestión",
			        width: 100,
			        showInColumnChooser: false,
			        allowExporting: false,
			        cellTemplate: function (container, options) {

			            EditarTerParametro3 = (EditarTerParametro3 == true || EditarTerParametro3 == "inline-block") ? "inline-block" : "none";
			            EliminarTerParametro3 = (EliminarTerParametro3 == true || EliminarTerParametro3 == "inline-block") ? "inline-block" : "none";

			            $("<div style='display: flex; justify-content: space-around; flex-wrap: nowrap;'>")
                              .append(
                                $("<a style='scale: 1.2; text-decoration: none; margin-right:10px; display:inline-block' title='Ver' class='dx-link dx-link-edit dx-icon-info dx-ver-gestion'></a>&nbsp;&nbsp; ").dxButton({
                                    elementAttr: { title: "Ver" },
                                    onClick: function () {
                                        TerParametro3IrAGestion();
                                        $rootScope.editarTerParametro3(options.data, true);
                                    }
                                }).removeClass("dx-button dx-button-normal dx-widget")
                        )
						.append(
							    $("<a style='scale: 1.2; text-decoration: none; margin-right:10px; display:" + EditarTerParametro3 + " '  title='Editar' class='dx-link dx-link-edit dx-icon-edit' ></a>&nbsp;&nbsp; ").dxButton({
							        elementAttr: { title: "Editar" },
							        onClick: function () {
							            TerParametro3IrAGestion();
							            $rootScope.editarTerParametro3(options.data);
							        }
							    }).removeClass("dx-button dx-button-normal dx-widget")
					    )
					    .append(
							    $("<a style='scale: 1.2; text-decoration: none; display:" + EliminarTerParametro3 + "' class='dx-eliminar-gestion dx-link dx-link-delete dx-icon-trash'></a>&nbsp;&nbsp;").dxButton({
							        elementAttr: { title: "Eliminar" },
							        onClick: function () {
							            //Eliminar
							            LoadSwalConfirm('error', 'Proceso', '¿Desea eliminar el registro ' + options.data.StrIdParametro + '?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.EliminarTerParametro3, options.data.StrIdParametro);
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

    //Eliminar TerParametro3
    $rootScope.EliminarTerParametro3 = function (TerParametro3) {
        SrvTerParametro3.Eliminar(TerParametro3).then(function (data) {
            AlmacenTerParametro3.push([{
                type: "remove",
                key: TerParametro3
            }]);

            DevExpress.ui.notify("Registro eliminado con éxito", 'success', 3000);
        });
    }

    // Botón actualizar
    $("#BtnActualizarTerParametro3").dxButton({
        icon: "refresh", elementAttr: { title: "Actualizar" },
        onClick: function (e) {
            Maestro_TerParametro3_Obtener();
        }
    });

    //Carga los Datos al array
    $rootScope.cargarTerParametro3 = function (data) {
        if (data != "") {
            data.forEach(function (d) {
                TerParametro3_Storage = d;
                AlmacenTerParametro3.push([{ type: "insert", data: TerParametro3_Storage }]);
            });
        }
        //$("#gridTerParametro3").dxDataGrid("instance").refresh();
    }
});

//Controlador de gestión de la TerParametro3
app.controller('GestionTerParametro3Controller', function GestionTerParametro3Controller($scope, $rootScope, $location, SrvComboTabla, SrvListaGenerica, SrvTerParametro3) {

    var Datos_TerParametro3_StrIdParametro,
        Datos_TerParametro3_StrDescripcion,

		Proceso = "Nuevo";

    var ValidarGestionTerParametro3 = "ValidarGestionTerParametro3";

    $("#validacion_TerParametro3").dxValidationSummary(
	{
	    validationGroup: ValidarGestionTerParametro3
	});

    // Código
    $('#txtTerParametro3_StrIdParametro').dxTextBox({
        label: "Código",
        tabIndex: codpermiso_TerParametro3 + '0',
        accessKey: 'TerParametro3_StrIdParametro',
        onValueChanged: function (data) {
            Datos_TerParametro3_StrIdParametro = data.value;
            $('#txtTerParametro3_StrIdParametro').dxTextBox({}).dxValidator({
                validationGroup: ValidarGestionTerParametro3,
                validationRules: [
                {
                    type: 'required',
                    message: 'Código requerido.'
                }, {
                    type: 'stringLength',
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
        validationGroup: ValidarGestionTerParametro3,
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

    $('#txtTerParametro3_StrDescripcion').dxTextBox({
        label: "Descripción",
        tabIndex: codpermiso_TerParametro3 + '1',
        accessKey: 'TerParametro3_StrDescripcion',
        onValueChanged: function (data) {
            Datos_TerParametro3_StrDescripcion = data.value;
            $('#txtTerParametro3_StrDescripcion').dxTextBox({}).dxValidator({
                validationGroup: ValidarGestionTerParametro3,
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
        validationGroup: ValidarGestionTerParametro3,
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
    $("#BtnGuardarTerParametro3").dxButton({
        tabIndex: codpermiso_TerParametro3 + '2',
        icon: 'save',
        text: "Guardar",
        type: "default",
        validationGroup: ValidarGestionTerParametro3,
        onClick: function (e) {

            $('#txtTerParametro3_StrIdParametro').dxTextBox({}).dxValidator({
                validationGroup: ValidarGestionTerParametro3,
                validationRules: [
                {
                    type: 'required',
                    message: 'Código requerido.'
                }, {
                    type: 'stringLength',
                    max: 50,
                    min: 1,
                    message: "Código no puede ser mayor a 50 caracteres."
                }, {
                    type: "pattern",
                    pattern: "^[a-zA-Z0-9]+$",
                    message: "Código no permite caracteres especiales."
                }]
            });

            $('#txtTerParametro3_StrDescripcion').dxTextBox({}).dxValidator({
                validationGroup: ValidarGestionTerParametro3,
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
                GuardarTerParametro3();
            }
        }
    });

    // Guardar TerParametro3
    function GuardarTerParametro3() {
        //Nuevo
        if (Proceso == "Nuevo") {

            var ObjTerParametro3 = ({
                StrIdParametro: Datos_TerParametro3_StrIdParametro,
                StrDescripcion: Datos_TerParametro3_StrDescripcion,

            });

            var existe_TerParametro3 = MaestroExiste_v2(AlmacenTerParametro3, 'StrIdParametro', Datos_TerParametro3_StrIdParametro, 'TerParametro3');

            if (!existe_TerParametro3) {
                SrvTerParametro3.Guardar(ObjTerParametro3).then(function (data) {
                    data = data.Datos;
                    var NuevaTerParametro3 = [{
                        StrIdParametro: data.StrIdParametro,
                        StrDescripcion: data.StrDescripcion,

                    }];

                    CodigoTerParametro3Global = data.StrIdParametro;
                    $rootScope.cargarTerParametro3(NuevaTerParametro3);
                    FocoRegistro(data.StrIdParametro);

                    TerParametro3IrAConsulta();
                    DevExpress.ui.notify("Registro almacenado con éxito", 'success', 3000);
                }
                , function (response) {
                    $('#TerParametro3_StrIdParametro').focus();
                });
            }
        }

        //Editar
        if (Proceso == "Editar") {

            var ObjTerParametro3 = ({
                StrIdParametro: Datos_TerParametro3_StrIdParametro,
                StrDescripcion: Datos_TerParametro3_StrDescripcion,
            });

            SrvTerParametro3.Editar(ObjTerParametro3, CodigoTerParametro3Global).then(function (data) {
                data = data.Datos;
                var TerParametro3Actualizada = {
                    StrIdParametro: data.StrIdParametro,
                    StrDescripcion: data.StrDescripcion,

                };

                //Si solo cambio datos de la TerParametro3, entonces solo hacemos update
                AlmacenTerParametro3.push([{
                    type: "update",
                    key: CodigoTerParametro3Global,
                    data: TerParametro3Actualizada
                }]);

                CodigoTerParametro3Global = data.StrIdParametro;
                limpiarTerParametro3();
                FocoRegistro(data.StrIdParametro);
                DevExpress.ui.notify("Registro actualizado con éxito", 'success', 3000);

                TerParametro3IrAConsulta();

            }, function (response) {
                $('#TerParametro3_StrIdParametro').focus();
            });
        }

    }

    function FocoRegistro(registro) {
        setTimeout(function () {
            $("#gridTerParametro3").dxDataGrid({ focusedRowKey: registro });
        }, 500);
    }

    //Nuevo
    $rootScope.nuevaTerParametro3 = function () {
        // Limpiar formulario
        limpiarTerParametro3();

        Proceso = "Nuevo";

        $('input[accesskey="TerParametro3_StrIdParametro"]').attr('id', 'TerParametro3_StrIdParametro');
        $('#TerParametro3_StrIdParametro').focus();

    }

    //Editar
    $rootScope.editarTerParametro3 = function (data, solo_ver) {
        //Se agrega este proceso para validar si el usuario le dio ver o editar
        if (solo_ver == undefined) {
            solo_ver = false;
        }

        CodigoTerParametro3Global = data.StrIdParametro;
        Set_TerParametro3_StrIdParametro(data.StrIdParametro, true);
        Set_TerParametro3_StrDescripcion(data.StrDescripcion, solo_ver);

        Proceso = "Editar";

        $('input[accesskey="TerParametro3_StrDescripcion"]').attr('id', 'TerParametro3_StrDescripcion');
        $('#TerParametro3_StrDescripcion').focus();

        $("#BtnGuardarTerParametro3").dxButton({
            visible: !solo_ver //Se agrega este proceso para validar si el usuario le dio ver o editar
        });

    }

    // Función para limpiar el formulario de TerParametro3
    limpiarTerParametro3 = function () {
        //AGREGAR EL PARAMETRO FALSE SI SE DESEA DESBLOQUEAR
        Set_TerParametro3_StrIdParametro('', false);
        Set_TerParametro3_StrDescripcion('', false);

        Proceso = "Nuevo";
        $('.validation-summary-errors').remove();

        $("#BtnGuardarTerParametro3").dxButton({
            visible: true //Se agrega este proceso para validar si el usuario le dio ver o editar
        });
    }

    $("#BtnCancelarTerParametro3").dxButton({
        tabIndex: codpermiso_TerParametro3 + '3',
        icon: "close",
        text: "Cerrar",
        type: "normal",
        onClick: function (e) {
            TerParametro3IrAConsulta();
        }
    });
});

// Funciones para asignar valores a los campos
function Set_TerParametro3_StrIdParametro(StrIdParametro_TerParametro3, deshabilitado) {
    $('#txtTerParametro3_StrIdParametro').dxTextBox({ value: StrIdParametro_TerParametro3, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_TerParametro3_StrDescripcion(StrDescripcion_TerParametro3, deshabilitado) {
    $('#txtTerParametro3_StrDescripcion').dxTextBox({ value: StrDescripcion_TerParametro3, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}



// Mostrar lista de TerParametro3
function TerParametro3IrAConsulta() {
    $("#PnlGridTerParametro3").show();
    $("#PnlGestionTerParametro3").hide();
}

// Mostrar formulario de gestión de TerParametro3
function TerParametro3IrAGestion() {
    $("#PnlGridTerParametro3").hide();
    $("#PnlGestionTerParametro3").show();
}
