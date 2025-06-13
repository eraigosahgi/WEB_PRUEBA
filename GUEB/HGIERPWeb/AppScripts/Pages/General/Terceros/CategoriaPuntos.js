
//DevExpress.localization.locale(navigator.language);

var CategoriaPuntos = [];
var AgregarCategoriaPuntos = false;
var EditarCategoriaPuntos = false;
var EliminarCategoriaPuntos = false;
var CodigoCategoriaPuntosGlobal;
//MODIFICAR CODIGO DE PERMISO SEGUN EL CASO
var codpermiso_CategoriaPuntos = "2310128";

CategoriaPuntos_Storage = [];
AlmacenCategoriaPuntos = new DevExpress.data.ArrayStore({
    key: "StrIdCategoriaPuntos",
    data: CategoriaPuntos_Storage
});

app.controller('ConsultaCategoriaPuntosController', function ConsultaCategoriaPuntosController($scope, $rootScope, $location, SrvCategoriaPuntos) {

    Maestro_CategoriaPuntos_Obtener();

    function Maestro_CategoriaPuntos_Obtener() {

        $("#gridCategoriaPuntos").dxDataGrid({});
        CategoriaPuntos_Storage = [];
        AlmacenCategoriaPuntos = new DevExpress.data.ArrayStore({
            key: "StrIdCategoriaPuntos",
            data: CategoriaPuntos_Storage,
            onPush: function (changes) {
                $("#gridCategoriaPuntos").dxDataGrid("instance").refresh();
            },
        });
        SrvCategoriaPuntos.Obtener().then(function (response) {
            $rootScope.consultarCategoriaPuntos(response);
        });
    }

    $scope.CodigoCategoriaPuntos;
    //Consultar CategoriaPuntos
    $rootScope.consultarCategoriaPuntos = function (data) {

        AgregarCategoriaPuntos = data.Ingresar;
        EditarCategoriaPuntos = data.Editar;
        EliminarCategoriaPuntos = data.Eliminar;

        data = data.Datos;
        CategoriaPuntos = data;
        $rootScope.cargarCategoriaPuntos(CategoriaPuntos);
        $("#gridCategoriaPuntos").dxDataGrid({
            dataSource: {
                store: AlmacenCategoriaPuntos,
                reshapeOnPush: true,
                pushAggregationTimeout: 100,
            },
            "export": {
                enabled: true,
                fileName: "CategoriaPuntos",
                id: "BtnExportar",
                allowExportSelectedData: false, texts: { exportAll: "Exportar a Excel" }
            },
            rowAlternationEnabled: true,
            showRowLines: true,
            showColumnLines: true,
            showBorders: true,
            focusedRowEnabled: true,
            key: ["StrIdCategoriaPuntos"],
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
                            Maestro_CategoriaPuntos_Obtener();
                        }
                    }
                },
				{
				    location: "after",
				    widget: "dxButton",
				    visible: AgregarCategoriaPuntos,
				    options: {
				        icon: "add", elementAttr: { title: "Nuevo" },
				        onClick: function () {
				            CategoriaPuntosIrAGestion();
				            $rootScope.nuevaCategoriaPuntos();
				        }
				    }
				})
            },
            onFocusedRowChanged: function (e) {
                try {
                    CodigoCategoriaPuntosGlobal = e.row.key;
                } catch (e) {
                    $("#gridCategoriaPuntos").dxDataGrid("instance").refresh();
                }
            },
            columns: [
			    {
			        caption: "Gestión",
			        width: 100,
			        showInColumnChooser: false,
			        allowExporting: false,
			        cellTemplate: function (container, options) {

			            EditarCategoriaPuntos = (EditarCategoriaPuntos == true || EditarCategoriaPuntos == "inline-block") ? "inline-block" : "none";
			            EliminarCategoriaPuntos = (EliminarCategoriaPuntos == true || EliminarCategoriaPuntos == "inline-block") ? "inline-block" : "none";

			            $("<div style='display: flex; justify-content: space-around; flex-wrap: nowrap;'>")
                              .append(
                                $("<a style='scale: 1.2; text-decoration: none; margin-right:10px; display:inline-block' title='Ver' class='dx-link dx-link-edit dx-icon-info dx-ver-gestion'></a>&nbsp;&nbsp; ").dxButton({
                                    elementAttr: { title: "Ver" },
                                    onClick: function () {
                                        CategoriaPuntosIrAGestion();
                                        $rootScope.editarCategoriaPuntos(options.data, true);
                                    }
                                }).removeClass("dx-button dx-button-normal dx-widget")
                        )

							.append(
							    $("<a style='scale: 1.2; text-decoration: none; margin-right:10px; display:" + EditarCategoriaPuntos + " '  title='Editar' class='dx-link dx-link-edit dx-icon-edit' ></a>&nbsp;&nbsp; ").dxButton({
							        elementAttr: { title: "Editar" },
							        onClick: function () {
							            CategoriaPuntosIrAGestion();
							            $rootScope.editarCategoriaPuntos(options.data);
							        }
							    }).removeClass("dx-button dx-button-normal dx-widget")
					    )
					    .append(
							    $("<a style='scale: 1.2; text-decoration: none; display:" + EliminarCategoriaPuntos + "' class='dx-eliminar-gestion dx-link dx-link-delete dx-icon-trash'></a>&nbsp;&nbsp;").dxButton({
							        elementAttr: { title: "Eliminar" },
							        onClick: function () {
							            //Eliminar
							            LoadSwalConfirm('error', 'Proceso', '¿Desea eliminar el registro ' + options.data.StrIdCategoriaPuntos + '?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.EliminarCategoriaPuntos, options.data.StrIdCategoriaPuntos);
							        }
							    }).removeClass("dx-button dx-button-normal dx-widget")
					    )
						    .append($(""))
						    .appendTo(container);
			        }
			    },
				{
				    caption: 'Código',
				    dataField: 'StrIdCategoriaPuntos'
				},
                {
                    caption: 'Descripción',
                    dataField: 'StrDescripcion'
                },
            ]
        });
    }

    //Eliminar CategoriaPuntos
    $rootScope.EliminarCategoriaPuntos = function (CategoriaPuntos) {
        SrvCategoriaPuntos.Eliminar(CategoriaPuntos).then(function (data) {
            AlmacenCategoriaPuntos.push([{
                type: "remove",
                key: CategoriaPuntos
            }]);

            DevExpress.ui.notify("Registro eliminado con éxito", 'success', 3000);
        });
    }

    // Botón actualizar
    $("#BtnActualizarCategoriaPuntos").dxButton({
        icon: "refresh", elementAttr: { title: "Actualizar" },
        onClick: function (e) {
            Maestro_CategoriaPuntos_Obtener();
        }
    });

    //Carga los Datos al array
    $rootScope.cargarCategoriaPuntos = function (data) {
        if (data != "") {
            data.forEach(function (d) {
                CategoriaPuntos_Storage = d;
                AlmacenCategoriaPuntos.push([{ type: "insert", data: CategoriaPuntos_Storage }]);
            });
        }
    }
});

//Controlador de gestión de la CategoriaPuntos
app.controller('GestionCategoriaPuntosController', function GestionCategoriaPuntosController($scope, $rootScope, $location, SrvComboTabla, SrvListaGenerica, SrvCategoriaPuntos) {

    var Datos_CategoriaPuntos_StrIdCategoriaPuntos,
        Datos_CategoriaPuntos_StrDescripcion,
        Proceso = "Nuevo";

    var ValidarGestionCategoriaPuntos = "ValidarGestionCategoriaPuntos";
    $("#validacion_CategoriaPuntos").dxValidationSummary(
	{
	    validationGroup: ValidarGestionCategoriaPuntos
	});

    // Código
    $('#txtCategoriaPuntos_StrIdCategoriaPuntos').dxTextBox({
        label: "Código",
        tabIndex: codpermiso_CategoriaPuntos + '0',
        accessKey: 'CategoriaPuntos_StrIdCategoriaPuntos',
        onValueChanged: function (data) {
            Datos_CategoriaPuntos_StrIdCategoriaPuntos = data.value;
            $('#txtCategoriaPuntos_StrIdCategoriaPuntos').dxTextBox({}).dxValidator({
                validationGroup: ValidarGestionCategoriaPuntos,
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
        validationGroup: ValidarGestionCategoriaPuntos,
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

    $('#txtCategoriaPuntos_StrDescripcion').dxTextBox({
        label: "Descripción",
        tabIndex: codpermiso_CategoriaPuntos + '1',
        accessKey: 'CategoriaPuntos_StrDescripcion',
        onValueChanged: function (data) {
            Datos_CategoriaPuntos_StrDescripcion = data.value;
            $('#txtCategoriaPuntos_StrDescripcion').dxTextBox({}).dxValidator({
                validationGroup: ValidarGestionCategoriaPuntos,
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
        validationGroup: ValidarGestionCategoriaPuntos,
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
    $("#BtnGuardarCategoriaPuntos").dxButton({
        tabIndex: codpermiso_CategoriaPuntos + '2',
        icon: 'save',
        text: "Guardar",
        type: "default",
        validationGroup: ValidarGestionCategoriaPuntos,
        onClick: function (e) {

            $('#txtCategoriaPuntos_StrIdCategoriaPuntos').dxTextBox({}).dxValidator({
                validationGroup: ValidarGestionCategoriaPuntos,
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

            $('#txtCategoriaPuntos_StrDescripcion').dxTextBox({}).dxValidator({
                validationGroup: ValidarGestionCategoriaPuntos,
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
                GuardarCategoriaPuntos();
            }
        }
    });

    // Guardar CategoriaPuntos
    function GuardarCategoriaPuntos() {
        //Nuevo
        if (Proceso == "Nuevo") {

            var ObjCategoriaPuntos = ({
                StrIdCategoriaPuntos: Datos_CategoriaPuntos_StrIdCategoriaPuntos,
                StrDescripcion: Datos_CategoriaPuntos_StrDescripcion,

            });

            var existe_CategoriaPuntos = MaestroExiste_v2(AlmacenCategoriaPuntos, 'StrIdCategoriaPuntos', Datos_CategoriaPuntos_StrIdCategoriaPuntos, 'CategoriaPuntos');

            if (!existe_CategoriaPuntos) {
                SrvCategoriaPuntos.Guardar(ObjCategoriaPuntos).then(function (data) {
                    data = data.Datos;
                    var NuevaCategoriaPuntos = [{
                        StrIdCategoriaPuntos: data.StrIdCategoriaPuntos,
                        StrDescripcion: data.StrDescripcion,

                    }];

                    CodigoCategoriaPuntosGlobal = data.StrIdCategoriaPuntos;
                    $rootScope.cargarCategoriaPuntos(NuevaCategoriaPuntos);
                    FocoRegistro(data.StrIdCategoriaPuntos);

                    CategoriaPuntosIrAConsulta();
                    DevExpress.ui.notify("Registro almacenado con éxito", 'success', 3000);
                }
                , function (response) {
                    $('#CategoriaPuntos_StrIdCategoriaPuntos').focus();
                });
            }
        }

        //Editar
        if (Proceso == "Editar") {

            var ObjCategoriaPuntos = ({
                StrIdCategoriaPuntos: Datos_CategoriaPuntos_StrIdCategoriaPuntos,
                StrDescripcion: Datos_CategoriaPuntos_StrDescripcion,

            });

            SrvCategoriaPuntos.Editar(ObjCategoriaPuntos, CodigoCategoriaPuntosGlobal).then(function (data) {
                data = data.Datos;
                var CategoriaPuntosActualizada = {
                    StrIdCategoriaPuntos: data.StrIdCategoriaPuntos,
                    StrDescripcion: data.StrDescripcion,

                };

                //Si solo cambio datos de la CategoriaPuntos, entonces solo hacemos update
                AlmacenCategoriaPuntos.push([{
                    type: "update",
                    key: CodigoCategoriaPuntosGlobal,
                    data: CategoriaPuntosActualizada
                }]);

                CodigoCategoriaPuntosGlobal = data.StrIdCategoriaPuntos;
                limpiarCategoriaPuntos();
                FocoRegistro(data.StrIdCategoriaPuntos);
                DevExpress.ui.notify("Registro actualizado con éxito", 'success', 3000);

                CategoriaPuntosIrAConsulta();
            }, function (response) {
                $('#CategoriaPuntos_StrIdCategoriaPuntos').focus();
            });
        }

    }

    function FocoRegistro(registro) {
        setTimeout(function () {
            $("#gridCategoriaPuntos").dxDataGrid({ focusedRowKey: registro });
        }, 500);
    }

    //Nuevo
    $rootScope.nuevaCategoriaPuntos = function () {
        // Limpiar formulario
        limpiarCategoriaPuntos();

        Proceso = "Nuevo";

        $('input[accesskey="CategoriaPuntos_StrIdCategoriaPuntos"]').attr('id', 'CategoriaPuntos_StrIdCategoriaPuntos');
        $('#CategoriaPuntos_StrIdCategoriaPuntos').focus();

    }

    //Editar
    $rootScope.editarCategoriaPuntos = function (data, solo_ver) {
        //Se agrega este proceso para validar si el usuario le dio ver o editar
        if (solo_ver == undefined) {
            solo_ver = false;
        }

        CodigoCategoriaPuntosGlobal = data.StrIdCategoriaPuntos;
        Set_CategoriaPuntos_StrIdCategoriaPuntos(data.StrIdCategoriaPuntos, true);
        Set_CategoriaPuntos_StrDescripcion(data.StrDescripcion, solo_ver);


        Proceso = "Editar";

        $('input[accesskey="CategoriaPuntos_StrDescripcion"]').attr('id', 'CategoriaPuntos_StrDescripcion');
        $('#CategoriaPuntos_StrDescripcion').focus();

        $("#BtnGuardarCategoriaPuntos").dxButton({
            visible: !solo_ver //Se agrega este proceso para validar si el usuario le dio ver o editar
        });

    }

    // Función para limpiar el formulario de CategoriaPuntos
    limpiarCategoriaPuntos = function () {
        Set_CategoriaPuntos_StrIdCategoriaPuntos('', false);
        Set_CategoriaPuntos_StrDescripcion('', false);


        Proceso = "Nuevo";
        $('.validation-summary-errors').remove();

        $("#BtnGuardarCategoriaPuntos").dxButton({
            visible: true //Se agrega este proceso para validar si el usuario le dio ver o editar
        });
    }

    $("#BtnCancelarCategoriaPuntos").dxButton({
        tabIndex: codpermiso_CategoriaPuntos + '3',
        icon: "close",
        text: "Cerrar",
        type: "normal",
        onClick: function (e) {
            CategoriaPuntosIrAConsulta();
        }
    });
});

// Funciones para asignar valores a los campos
function Set_CategoriaPuntos_StrIdCategoriaPuntos(StrIdCategoriaPuntos_CategoriaPuntos, deshabilitado) {
    $('#txtCategoriaPuntos_StrIdCategoriaPuntos').dxTextBox({ value: StrIdCategoriaPuntos_CategoriaPuntos, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_CategoriaPuntos_StrDescripcion(StrDescripcion_CategoriaPuntos, deshabilitado) {
    $('#txtCategoriaPuntos_StrDescripcion').dxTextBox({ value: StrDescripcion_CategoriaPuntos, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}



// Mostrar lista de CategoriaPuntos
function CategoriaPuntosIrAConsulta() {
    $("#PnlGridCategoriaPuntos").show();
    $("#PnlGestionCategoriaPuntos").hide();
}

// Mostrar formulario de gestión de CategoriaPuntos
function CategoriaPuntosIrAGestion() {
    $("#PnlGridCategoriaPuntos").hide();
    $("#PnlGestionCategoriaPuntos").show();
}
