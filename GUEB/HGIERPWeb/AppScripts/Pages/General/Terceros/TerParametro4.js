
//DevExpress.localization.locale(navigator.language);

var TerParametro4 = [];
var AgregarTerParametro4 = false;
var EditarTerParametro4 = false;
var EliminarTerParametro4 = false;
var CodigoTerParametro4Global;
var codpermiso_TerParametro4 = "101262";

TerParametro4_Storage = [];
AlmacenTerParametro4 = new DevExpress.data.ArrayStore({
    key: "StrIdParametro",
    data: TerParametro4_Storage
});

app.controller('ConsultaTerParametro4Controller', function ConsultaTerParametro4Controller($scope, $rootScope, $location, SrvTerParametro4) {

    Maestro_TerParametro4_Obtener();

    function Maestro_TerParametro4_Obtener() {

        $("#gridTerParametro4").dxDataGrid({});
        TerParametro4_Storage = [];
        AlmacenTerParametro4 = new DevExpress.data.ArrayStore({
            key: "StrIdParametro",
            data: TerParametro4_Storage,
            onPush: function (changes) {
                $("#gridTerParametro4").dxDataGrid("instance").refresh();
            },
        });
        SrvTerParametro4.Obtener().then(function (response) {
            $rootScope.consultarTerParametro4(response);
        });
    }

    $scope.CodigoTerParametro4;
    //Consultar TerParametro4
    $rootScope.consultarTerParametro4 = function (data) {

        AgregarTerParametro4 = data.Ingresar;
        EditarTerParametro4 = data.Editar;
        EliminarTerParametro4 = data.Eliminar;

        data = data.Datos;
        TerParametro4 = data;
        $rootScope.cargarTerParametro4(TerParametro4);
        $("#gridTerParametro4").dxDataGrid({
            dataSource: {
                store: AlmacenTerParametro4,
                reshapeOnPush: true,
                pushAggregationTimeout: 100,
            },
            "export": {
                enabled: true,
                fileName: "TerParametro4",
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
                            Maestro_TerParametro4_Obtener();
                        }
                    }
                },
				{
				    location: "after",
				    widget: "dxButton",
				    visible: AgregarTerParametro4,
				    options: {
				        icon: "add", elementAttr: { title: "Nuevo" },
				        onClick: function () {
				            TerParametro4IrAGestion();
				            $rootScope.nuevaTerParametro4();
				        }
				    }
				})
            },
            onFocusedRowChanged: function (e) {
                try {
                    CodigoTerParametro4Global = e.row.key;
                } catch (e) {
                    $("#gridTerParametro4").dxDataGrid("instance").refresh();
                }
            },
            columns: [
			    {
			        caption: "Gestión",
			        width: 100,
			        showInColumnChooser: false,
			        allowExporting: false,
			        cellTemplate: function (container, options) {

			            EditarTerParametro4 = (EditarTerParametro4 == true || EditarTerParametro4 == "inline-block") ? "inline-block" : "none";
			            EliminarTerParametro4 = (EliminarTerParametro4 == true || EliminarTerParametro4 == "inline-block") ? "inline-block" : "none";

			            $("<div style='display: flex; justify-content: space-around; flex-wrap: nowrap;'>")
                              .append(
                                $("<a style='scale: 1.2; text-decoration: none; margin-right:10px; display:inline-block' title='Ver' class='dx-link dx-link-edit dx-icon-info dx-ver-gestion'></a>&nbsp;&nbsp; ").dxButton({
                                    elementAttr: { title: "Ver" },
                                    onClick: function () {
                                        TerParametro4IrAGestion();
                                        $rootScope.editarTerParametro4(options.data, true);
                                    }
                                }).removeClass("dx-button dx-button-normal dx-widget")
                        )

							.append(
							    $("<a style='scale: 1.2; text-decoration: none; margin-right:10px; display:" + EditarTerParametro4 + " '  title='Editar' class='dx-link dx-link-edit dx-icon-edit' ></a>&nbsp;&nbsp; ").dxButton({
							        elementAttr: { title: "Editar" },
							        onClick: function () {
							            TerParametro4IrAGestion();
							            $rootScope.editarTerParametro4(options.data);
							        }
							    }).removeClass("dx-button dx-button-normal dx-widget")
					    )
					    .append(
							    $("<a style='scale: 1.2; text-decoration: none; display:" + EliminarTerParametro4 + "' class='dx-eliminar-gestion dx-link dx-link-delete dx-icon-trash'></a>&nbsp;&nbsp;").dxButton({
							        elementAttr: { title: "Eliminar" },
							        onClick: function () {
							            //Eliminar
							            LoadSwalConfirm('error', 'Proceso', '¿Desea eliminar el registro ' + options.data.StrIdParametro + '?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.EliminarTerParametro4, options.data.StrIdParametro);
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

    //Eliminar TerParametro4
    $rootScope.EliminarTerParametro4 = function (TerParametro4) {
        SrvTerParametro4.Eliminar(TerParametro4).then(function (data) {
            AlmacenTerParametro4.push([{
                type: "remove",
                key: TerParametro4
            }]);

            DevExpress.ui.notify("Registro eliminado con éxito", 'success', 3000);
        });
    }

    // Botón actualizar
    $("#BtnActualizarTerParametro4").dxButton({
        icon: "refresh", elementAttr: { title: "Actualizar" },
        onClick: function (e) {
            Maestro_TerParametro4_Obtener();
        }
    });

    //Carga los Datos al array
    $rootScope.cargarTerParametro4 = function (data) {
        if (data != "") {
            data.forEach(function (d) {
                TerParametro4_Storage = d;
                AlmacenTerParametro4.push([{ type: "insert", data: TerParametro4_Storage }]);
            });
        }
        //$("#gridTerParametro4").dxDataGrid("instance").refresh();
    }
});

//Controlador de gestión de la TerParametro4
app.controller('GestionTerParametro4Controller', function GestionTerParametro4Controller($scope, $rootScope, $location, SrvComboTabla, SrvListaGenerica, SrvTerParametro4) {

    var Datos_TerParametro4_StrIdParametro,
        Datos_TerParametro4_StrDescripcion,

		Proceso = "Nuevo";

    var ValidarGestionTerParametro4 = "ValidarGestionTerParametro4";
    $("#validacion_TerParametro4").dxValidationSummary(
	{
	    validationGroup: ValidarGestionTerParametro4
	});

    // Código
    $('#txtTerParametro4_StrIdParametro').dxTextBox({
        label: "Código",
        tabIndex: codpermiso_TerParametro4 + '0',
        accessKey: 'TerParametro4_StrIdParametro',
        onValueChanged: function (data) {
            Datos_TerParametro4_StrIdParametro = data.value;

            $('#txtTerParametro4_StrIdParametro').dxTextBox({}).dxValidator({
                validationGroup: ValidarGestionTerParametro4,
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
        validationGroup: ValidarGestionTerParametro4,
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

    $('#txtTerParametro4_StrDescripcion').dxTextBox({
        label: "Descripción",
        tabIndex: codpermiso_TerParametro4 + '1',
        accessKey: 'TerParametro4_StrDescripcion',
        onValueChanged: function (data) {
            Datos_TerParametro4_StrDescripcion = data.value;
            $('#txtTerParametro4_StrDescripcion').dxTextBox({}).dxValidator({
                validationGroup: ValidarGestionTerParametro4,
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
        validationGroup: ValidarGestionTerParametro4,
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
    $("#BtnGuardarTerParametro4").dxButton({
        tabIndex: codpermiso_TerParametro4 + '2',
        icon: 'save',
        text: "Guardar",
        type: "default",
        validationGroup: ValidarGestionTerParametro4,
        onClick: function (e) {
            $('#txtTerParametro4_StrIdParametro').dxTextBox({}).dxValidator({
                validationGroup: ValidarGestionTerParametro4,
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

            $('#txtTerParametro4_StrDescripcion').dxTextBox({}).dxValidator({
                validationGroup: ValidarGestionTerParametro4,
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
                GuardarTerParametro4();
            }
        }
    });

    // Guardar TerParametro4
    function GuardarTerParametro4() {
        //Nuevo
        if (Proceso == "Nuevo") {

            var ObjTerParametro4 = ({
                StrIdParametro: Datos_TerParametro4_StrIdParametro,
                StrDescripcion: Datos_TerParametro4_StrDescripcion,

            });

            var existe_TerParametro4 = MaestroExiste_v2(AlmacenTerParametro4, 'StrIdParametro', Datos_TerParametro4_StrIdParametro, 'TerParametro4');

            if (!existe_TerParametro4) {
                SrvTerParametro4.Guardar(ObjTerParametro4).then(function (data) {
                    data = data.Datos;
                    var NuevaTerParametro4 = [{
                        StrIdParametro: data.StrIdParametro,
                        StrDescripcion: data.StrDescripcion,

                    }];

                    CodigoTerParametro4Global = data.StrIdParametro;
                    $rootScope.cargarTerParametro4(NuevaTerParametro4);
                    FocoRegistro(data.StrIdParametro);

                    TerParametro4IrAConsulta();
                    DevExpress.ui.notify("Registro almacenado con éxito", 'success', 3000);
                }
                , function (response) {
                    $('#TerParametro4_StrIdParametro').focus();
                });
            }
        }

        //Editar
        if (Proceso == "Editar") {

            var ObjTerParametro4 = ({
                StrIdParametro: Datos_TerParametro4_StrIdParametro,
                StrDescripcion: Datos_TerParametro4_StrDescripcion,

            });

            SrvTerParametro4.Editar(ObjTerParametro4, CodigoTerParametro4Global).then(function (data) {
                data = data.Datos;
                var TerParametro4Actualizada = {
                    StrIdParametro: data.StrIdParametro,
                    StrDescripcion: data.StrDescripcion,

                };

                //Si solo cambio datos de la TerParametro4, entonces solo hacemos update
                AlmacenTerParametro4.push([{
                    type: "update",
                    key: CodigoTerParametro4Global,
                    data: TerParametro4Actualizada
                }]);

                CodigoTerParametro4Global = data.StrIdParametro;
                limpiarTerParametro4();
                FocoRegistro(data.StrIdParametro);
                DevExpress.ui.notify("Registro actualizado con éxito", 'success', 3000);

                TerParametro4IrAConsulta();

            }, function (response) {
                $('#TerParametro4_StrIdParametro').focus();
            });
        }

    }

    function FocoRegistro(registro) {
        setTimeout(function () {
            $("#gridTerParametro4").dxDataGrid({ focusedRowKey: registro });
        }, 500);
    }

    //Nuevo
    $rootScope.nuevaTerParametro4 = function () {
        // Limpiar formulario
        limpiarTerParametro4();

        Proceso = "Nuevo";

        $('input[accesskey="TerParametro4_StrIdParametro"]').attr('id', 'TerParametro4_StrIdParametro');
        $('#TerParametro4_StrIdParametro').focus();

    }

    //Editar
    $rootScope.editarTerParametro4 = function (data, solo_ver) {
        //Se agrega este proceso para validar si el usuario le dio ver o editar
        if (solo_ver == undefined) {
            solo_ver = false;
        }

        CodigoTerParametro4Global = data.StrIdParametro;
        Set_TerParametro4_StrIdParametro(data.StrIdParametro, true);
        Set_TerParametro4_StrDescripcion(data.StrDescripcion, solo_ver);

        Proceso = "Editar";

        $('input[accesskey="TerParametro4_StrDescripcion"]').attr('id', 'TerParametro4_StrDescripcion');
        $('#TerParametro4_StrDescripcion').focus();

        $("#BtnGuardarTerParametro4").dxButton({
            visible: !solo_ver //Se agrega este proceso para validar si el usuario le dio ver o editar
        });

    }

    // Función para limpiar el formulario de TerParametro4
    limpiarTerParametro4 = function () {
        //AGREGAR EL PARAMETRO FALSE SI SE DESEA DESBLOQUEAR
        Set_TerParametro4_StrIdParametro('', false);
        Set_TerParametro4_StrDescripcion('', false);

        Proceso = "Nuevo";
        $('.validation-summary-errors').remove();

        $("#BtnGuardarTerParametro4").dxButton({
            visible: true //Se agrega este proceso para validar si el usuario le dio ver o editar
        });
    }

    $("#BtnCancelarTerParametro4").dxButton({
        tabIndex: codpermiso_TerParametro4 + '3',
        icon: "close",
        text: "Cerrar",
        type: "normal",
        onClick: function (e) {
            TerParametro4IrAConsulta();
        }
    });
});

// Funciones para asignar valores a los campos
function Set_TerParametro4_StrIdParametro(StrIdParametro_TerParametro4, deshabilitado) {
    $('#txtTerParametro4_StrIdParametro').dxTextBox({ value: StrIdParametro_TerParametro4, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_TerParametro4_StrDescripcion(StrDescripcion_TerParametro4, deshabilitado) {
    $('#txtTerParametro4_StrDescripcion').dxTextBox({ value: StrDescripcion_TerParametro4, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}



// Mostrar lista de TerParametro4
function TerParametro4IrAConsulta() {
    $("#PnlGridTerParametro4").show();
    $("#PnlGestionTerParametro4").hide();
}

// Mostrar formulario de gestión de TerParametro4
function TerParametro4IrAGestion() {
    $("#PnlGridTerParametro4").hide();
    $("#PnlGestionTerParametro4").show();
}
