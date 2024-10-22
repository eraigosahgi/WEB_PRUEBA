
//DevExpress.localization.locale(navigator.language);

var TerParametro1 = [];
var AgregarTerParametro1 = false;
var EditarTerParametro1 = false;
var EliminarTerParametro1 = false;
var CodigoTerParametro1Global;
var codpermiso_TerParametro1 = "10125";

TerParametro1_Storage = [];
AlmacenTerParametro1 = new DevExpress.data.ArrayStore({
    key: "StrIdParametro",
    data: TerParametro1_Storage
});

app.controller('ConsultaTerParametro1Controller', function ConsultaTerParametro1Controller($scope, $rootScope, $location, SrvTerParametro1) {

    Maestro_TerParametro1_Obtener();

    function Maestro_TerParametro1_Obtener() {

        $("#gridTerParametro1").dxDataGrid({});
        TerParametro1_Storage = [];
        AlmacenTerParametro1 = new DevExpress.data.ArrayStore({
            key: "StrIdParametro",
            data: TerParametro1_Storage,
            onPush: function (changes) {
                $("#gridTerParametro1").dxDataGrid("instance").refresh();
            },
        });
        SrvTerParametro1.Obtener().then(function (response) {
            $rootScope.consultarTerParametro1(response);
        });
    }

    $scope.CodigoTerParametro1;
    //Consultar TerParametro1
    $rootScope.consultarTerParametro1 = function (data) {

        AgregarTerParametro1 = data.Ingresar;
        EditarTerParametro1 = data.Editar;
        EliminarTerParametro1 = data.Eliminar;

        data = data.Datos;
        TerParametro1 = data;
        $rootScope.cargarTerParametro1(TerParametro1);
        $("#gridTerParametro1").dxDataGrid({
            dataSource: {
                store: AlmacenTerParametro1,
                reshapeOnPush: true,
                pushAggregationTimeout: 100,
            },
            "export": {
                enabled: true,
                fileName: "TerParametro1",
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
                            Maestro_TerParametro1_Obtener();
                        }
                    }
                },
				{
				    location: "after",
				    widget: "dxButton",
				    visible: AgregarTerParametro1,
				    options: {
				        icon: "add", elementAttr: { title: "Nuevo" },
				        onClick: function () {
				            TerParametro1IrAGestion();
				            $rootScope.nuevaTerParametro1();
				        }
				    }
				})
            },
            onFocusedRowChanged: function (e) {
                try {
                    CodigoTerParametro1Global = e.row.key;
                } catch (e) {
                    $("#gridTerParametro1").dxDataGrid("instance").refresh();
                }
            },
            columns: [
			    {
			        caption: "Gestión",
			        width: 100,
			        showInColumnChooser: false,
			        allowExporting: false,
			        cellTemplate: function (container, options) {

			            EditarTerParametro1 = (EditarTerParametro1 == true || EditarTerParametro1 == "inline-block") ? "inline-block" : "none";
			            EliminarTerParametro1 = (EliminarTerParametro1 == true || EliminarTerParametro1 == "inline-block") ? "inline-block" : "none";

			            $("<div style='display: flex; justify-content: space-around; flex-wrap: nowrap;'>")
                            .append(
                                $("<a style='scale: 1.2; text-decoration: none; margin-right:10px; display:inline-block' title='Ver' class='dx-link dx-link-edit dx-icon-info dx-ver-gestion'></a>&nbsp;&nbsp; ").dxButton({
                                    elementAttr: { title: "Ver" },
                                    onClick: function () {
                                        TerParametro1IrAGestion();
                                        $rootScope.editarTerParametro1(options.data, true);
                                    }
                                }).removeClass("dx-button dx-button-normal dx-widget")
                            )
						.append(
							    $("<a style='scale: 1.2; text-decoration: none; margin-right:10px; display:" + EditarTerParametro1 + " '  title='Editar' class='dx-link dx-link-edit dx-icon-edit' ></a>&nbsp;&nbsp; ").dxButton({
							        elementAttr: { title: "Editar" },
							        onClick: function () {
							            TerParametro1IrAGestion();
							            $rootScope.editarTerParametro1(options.data);
							        }
							    }).removeClass("dx-button dx-button-normal dx-widget")
					    )
					    .append(
							    $("<a style='scale: 1.2; text-decoration: none; display:" + EliminarTerParametro1 + "' class='dx-eliminar-gestion dx-link dx-link-delete dx-icon-trash'></a>&nbsp;&nbsp;").dxButton({
							        elementAttr: { title: "Eliminar" },
							        onClick: function () {
							            //Eliminar
							            LoadSwalConfirm('error', 'Proceso', '¿Desea eliminar el registro ' + options.data.StrIdParametro + '?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.EliminarTerParametro1, options.data.StrIdParametro);
							        }
							    }).removeClass("dx-button dx-button-normal dx-widget")
					    )
						    .append($(""))
						    .appendTo(container);
			        }
			    },
				{
				    caption: 'Código',
				    dataField: 'StrIdParametro',
                    dataType: 'String'
				},
{
                    caption: 'Descripción',
                    dataField: 'StrDescripcion',
                    dataType: 'String'
                },

            ]
        });
    }

    //Eliminar TerParametro1
    $rootScope.EliminarTerParametro1 = function (TerParametro1) {
        SrvTerParametro1.Eliminar(TerParametro1).then(function (data) {
            AlmacenTerParametro1.push([{
                type: "remove",
                key: TerParametro1
            }]);

            DevExpress.ui.notify("Registro eliminado con éxito", 'success', 3000);
        });
    }

    // Botón actualizar
    $("#BtnActualizarTerParametro1").dxButton({
        icon: "refresh", elementAttr: { title: "Actualizar" },
        onClick: function (e) {
            Maestro_TerParametro1_Obtener();
        }
    });

    //Carga los Datos al array
    $rootScope.cargarTerParametro1 = function (data) {
        if (data != "") {
            data.forEach(function (d) {
                TerParametro1_Storage = d;
                AlmacenTerParametro1.push([{ type: "insert", data: TerParametro1_Storage }]);
            });
        }
        //$("#gridTerParametro1").dxDataGrid("instance").refresh();
    }
});

//Controlador de gestión de la TerParametro1
app.controller('GestionTerParametro1Controller', function GestionTerParametro1Controller($scope, $rootScope, $location, SrvComboTabla, SrvListaGenerica, SrvTerParametro1) {

    var Datos_TerParametro1_StrIdParametro,
        Datos_TerParametro1_StrDescripcion

		Proceso = "Nuevo";

    var ValidarGestionTerParametro1 = "ValidarGestionTerParametro1";
    $("#validacion_TerParametro1").dxValidationSummary(
	{
	    validationGroup: ValidarGestionTerParametro1
	});

    // Código
    $('#txtTerParametro1_StrIdParametro').dxTextBox({
        label: "Código",
        tabIndex: codpermiso_TerParametro1 + '0',
        accessKey: 'TerParametro1_StrIdParametro',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_TerParametro1_StrIdParametro = data.value;

            // Validar campo vacío
            if (Datos_TerParametro1_StrIdParametro == '' || Datos_TerParametro1_StrIdParametro == null) {
                $('#txtTerParametro1_StrIdParametro').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionTerParametro1,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Código requerido'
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
    }).dxValidator({
        validationGroup: ValidarGestionTerParametro1,
        validationRules: [
        {
            type: 'required',
            message: 'Código requerido'
        },
        {
            type: "stringLength",
            max: 50,
            min: 1,
            message: "Código permite máximo 50 caracteres."
        }
        ]
    });

    $('#txtTerParametro1_StrDescripcion').dxTextBox({
        label: "Descripción",
        tabIndex: codpermiso_TerParametro1 + '1',
        accessKey: 'TerParametro1_StrDescripcion',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_TerParametro1_StrDescripcion = data.value;

            // Validar campo vacío
            if (Datos_TerParametro1_StrDescripcion == '' || Datos_TerParametro1_StrDescripcion == null) {
                $('#txtTerParametro1_StrDescripcion').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionTerParametro1,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Descripción requerida'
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
        validationGroup: ValidarGestionTerParametro1,
        validationRules: [
        {
            type: 'required',
            message: 'Descripcion requerida'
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
    $("#BtnGuardarTerParametro1").dxButton({
        tabIndex: codpermiso_TerParametro1 + '2',
        icon: 'save',
        text: "Guardar",
        type: "default",
        validationGroup: ValidarGestionTerParametro1,
        onClick: function (e) {
            // Validar campo vacío
            if (Datos_TerParametro1_StrIdParametro == '' || Datos_TerParametro1_StrIdParametro == null) {
                $('#txtTerParametro1_StrIdParametro').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionTerParametro1,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Código requerido'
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
            if (Datos_TerParametro1_StrDescripcion == '' || Datos_TerParametro1_StrDescripcion == null) {
                $('#txtTerParametro1_StrDescripcion').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionTerParametro1,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Descripción requerida'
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



            var result = e.validationGroup.validate();
            if (result.isValid) {
                GuardarTerParametro1();
            }
        }
    });

    // Guardar TerParametro1
    function GuardarTerParametro1() {
        //Nuevo
        if (Proceso == "Nuevo") {

            var ObjTerParametro1 = ({
                StrIdParametro: Datos_TerParametro1_StrIdParametro,
                StrDescripcion: Datos_TerParametro1_StrDescripcion,

            });

            var existe_TerParametro1 = MaestroExiste_v2(AlmacenTerParametro1, 'StrIdParametro', Datos_TerParametro1_StrIdParametro, 'TerParametro1');

            if (!existe_TerParametro1) {
                SrvTerParametro1.Guardar(ObjTerParametro1).then(function (data) {
                    data = data.Datos;
                    var NuevaTerParametro1 = [{
                        StrIdParametro: data.StrIdParametro,
                        StrDescripcion: data.StrDescripcion,

                    }];

                    CodigoTerParametro1Global = data.StrIdParametro;
                    $rootScope.cargarTerParametro1(NuevaTerParametro1);
                    FocoRegistro(data.StrIdParametro);

                    TerParametro1IrAConsulta();
                    DevExpress.ui.notify("Registro almacenado con éxito", 'success', 3000);
                }, function (response) {
                    $('#TerParametro1_StrIdParametro').focus();
                });
            }
        }

        //Editar
        if (Proceso == "Editar") {

            var ObjTerParametro1 = ({
                StrIdParametro: Datos_TerParametro1_StrIdParametro,
                StrDescripcion: Datos_TerParametro1_StrDescripcion,

            });

            SrvTerParametro1.Editar(ObjTerParametro1, CodigoTerParametro1Global).then(function (data) {
                data = data.Datos;
                var TerParametro1Actualizada = {
                    StrIdParametro: data.StrIdParametro,
                    StrDescripcion: data.StrDescripcion,

                };

                //Si solo cambio datos de la TerParametro1, entonces solo hacemos update
                AlmacenTerParametro1.push([{
                    type: "update",
                    key: CodigoTerParametro1Global,
                    data: TerParametro1Actualizada
                }]);

                CodigoTerParametro1Global = data.StrIdParametro;
                limpiarTerParametro1();
                FocoRegistro(data.StrIdParametro);
                DevExpress.ui.notify("Registro actualizado con éxito", 'success', 3000);

                TerParametro1IrAConsulta();
            }, function (response) {
                $('#TerParametro1_StrIdParametro').focus();
            });
        }

    }

    function FocoRegistro(registro) {
        setTimeout(function () {
            $("#gridTerParametro1").dxDataGrid({ focusedRowKey: registro });
        }, 500);
    }

    //Nuevo
    $rootScope.nuevaTerParametro1 = function () {
        // Limpiar formulario
        limpiarTerParametro1();

        Proceso = "Nuevo";

        $('input[accesskey="TerParametro1_StrIdParametro"]').attr('id', 'TerParametro1_StrIdParametro');
        setTimeout(function () {
            $('#TerParametro1_StrIdParametro').focus();
        }, 300);

    }

    //Editar
    $rootScope.editarTerParametro1 = function (data, solo_ver) {
        //Se agrega este proceso para validar si el usuario le dio ver o editar
        if (solo_ver == undefined) {
            solo_ver = false;
        }

        CodigoTerParametro1Global = data.StrIdParametro;
        Set_TerParametro1_StrIdParametro(data.StrIdParametro, true);
        Set_TerParametro1_StrDescripcion(data.StrDescripcion, solo_ver);

        Proceso = "Editar";

        $('input[accesskey="TerParametro1_StrDescripcion"]').attr('id', 'TerParametro1_StrDescripcion');
        setTimeout(function () {
            $('#TerParametro1_StrDescripcion').focus();
        }, 300);

        $("#BtnGuardarTerParametro1").dxButton({
            visible: !solo_ver //Se agrega este proceso para validar si el usuario le dio ver o editar
        });

    }

    // Función para limpiar el formulario de TerParametro1
    limpiarTerParametro1 = function () {
        //AGREGAR EL PARAMETRO FALSE SI SE DESEA DESBLOQUEAR
        Set_TerParametro1_StrIdParametro('', false);
        Set_TerParametro1_StrDescripcion('', false);

        Proceso = "Nuevo";
        $('.validation-summary-errors').remove();

        $("#BtnGuardarTerParametro1").dxButton({
            visible: true //Se agrega este proceso para validar si el usuario le dio ver o editar
        });
    }

    $("#BtnCancelarTerParametro1").dxButton({
        tabIndex: codpermiso_TerParametro1 + '3',
        icon: "close",
        text: "Cerrar",
        type: "normal",
        onClick: function (e) {
            TerParametro1IrAConsulta();
        }
    });

    document.addEventListener('keyup', function (evt) {
        //Validamos tecla F2 para actualizar
        if (evt.key == 'F2' && Editar == "visibility") {
            //Validamos si la clave primaria del maestro esta llena
            if (CodigoTerParametro1Global != undefined && CodigoTerParametro1Global != "") {
                AlmacenTerParametro1.byKey(CodigoTerParametro1Global).done(function (data) {
                    TerParametro1IrAGestion();
                    $rootScope.editarTerParametro1(data);
                }).fail(function (error) {
                    console.log(error);
                });
            }
        }
    });
});

// Funciones para asignar valores a los campos
function Set_TerParametro1_StrIdParametro(StrIdParametro_TerParametro1, deshabilitado) {
    $('#txtTerParametro1_StrIdParametro').dxTextBox({ value: StrIdParametro_TerParametro1, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_TerParametro1_StrDescripcion(StrDescripcion_TerParametro1, deshabilitado) {
    $('#txtTerParametro1_StrDescripcion').dxTextBox({ value: StrDescripcion_TerParametro1, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}



// Mostrar lista de TerParametro1
function TerParametro1IrAConsulta() {
    $("#PnlGridTerParametro1").show();
    $("#PnlGestionTerParametro1").hide();
}

// Mostrar formulario de gestión de TerParametro1
function TerParametro1IrAGestion() {
    $("#PnlGridTerParametro1").hide();
    $("#PnlGestionTerParametro1").show();
}
