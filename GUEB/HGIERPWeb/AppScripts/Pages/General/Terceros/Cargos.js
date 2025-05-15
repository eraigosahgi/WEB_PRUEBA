
//DevExpress.localization.locale(navigator.language);

var Cargos = [];
var Agregar = false;
var Editar = false;
var Eliminar = false;
var CodigoCargosGlobal;
var codpermiso_Cargos = "2330114";

Cargos_Storage = [];
AlmacenCargos = new DevExpress.data.ArrayStore({
    key: "StrIdCargo",
    data: Cargos_Storage
});

app.controller('ConsultaCargosController', function ConsultaCargosController($scope, $rootScope, $location, SrvCargos) {

    Maestro_Cargos_Obtener();

    function Maestro_Cargos_Obtener() {

        $("#gridCargos").dxDataGrid({});
        Cargos_Storage = [];
        AlmacenCargos = new DevExpress.data.ArrayStore({
            key: "StrIdCargo",
            data: Cargos_Storage,
            onPush: function (changes) {
                $("#gridCargos").dxDataGrid("instance").refresh();
            },
        });
        SrvCargos.Obtener().then(function (response) {
            $rootScope.consultarCargos(response);
        });
    }

    $scope.CodigoCargos;
    //Consultar Cargos
    $rootScope.consultarCargos = function (data) {

        Agregar = data.Ingresar;
        Editar = data.Editar;
        Eliminar = data.Eliminar;

        data = data.Datos;
        Cargos = data;
        $rootScope.cargarCargos(Cargos);
        $("#gridCargos").dxDataGrid({
            dataSource: {
                store: AlmacenCargos,
                reshapeOnPush: true,
                pushAggregationTimeout: 100,
            },
            "export": {
                enabled: true,
                fileName: "Cargos",
                id: "BtnExportar",
                allowExportSelectedData: false, texts: { exportAll: "Exportar a Excel" }
            },
            rowAlternationEnabled: true,
            showRowLines: true,
            showColumnLines: true,
            showBorders: true,
            focusedRowEnabled: true,
            key: ["StrIdCargo"],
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
                            Maestro_Cargos_Obtener();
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
				            CargosIrAGestion();
				            $rootScope.nuevaCargos();
				        }
				    }
				})
            },
            onFocusedRowChanged: function (e) {
                try {
                    CodigoCargosGlobal = e.row.key;
                } catch (e) {
                    $("#gridCargos").dxDataGrid("instance").refresh();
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
                                        CargosIrAGestion();
                                        $rootScope.editarCargos(options.data, true);
                                    }
                                }).removeClass("dx-button dx-button-normal dx-widget")
                        )
                        .append(
                                $("<a style='scale: 1.2; text-decoration: none; margin-right:10px; display:" + Editar + " ' title='Editar' class='dx-link dx-link-edit dx-icon-edit' ></a>&nbsp;&nbsp; ").dxButton({
							        elementAttr: { title: "Editar" },
							        onClick: function () {
							            CargosIrAGestion();
							            $rootScope.editarCargos(options.data);
							        }
							    }).removeClass("dx-button dx-button-normal dx-widget")
					    )
					    .append(
                                $("<a style='scale: 1.2; text-decoration: none; display:" + Eliminar + "' class='dx-link dx-link-delete dx-icon-trash dx-eliminar-gestion'></a>&nbsp;&nbsp;").dxButton({
							        elementAttr: { title: "Eliminar" },
							        onClick: function () {
							            //Eliminar
							            LoadSwalConfirm('error', 'Proceso', '¿Desea eliminar el registro ' + options.data.StrIdCargo + '?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.EliminarCargos, options.data.StrIdCargo);
							        }
							    }).removeClass("dx-button dx-button-normal dx-widget")
					    )
						    .append($(""))
						    .appendTo(container);
			        }
			    },
				{
				    caption: 'Código',
				    dataField: 'StrIdCargo'
				},
                {
                    caption: 'Descripción',
                    dataField: 'StrNombre'
                },
                {
                    caption: 'Funciones',
                    dataField: 'TxtFunciones',
                    visible: false,
                },
                {
                    caption: 'Perfil',
                    dataField: 'TxtPerfil',
                    visible: false,
                },
            ]
        });
    }

    //Eliminar Cargos
    $rootScope.EliminarCargos = function (Cargos) {
        SrvCargos.Eliminar(Cargos).then(function (data) {
            AlmacenCargos.push([{
                type: "remove",
                key: Cargos
            }]);

            DevExpress.ui.notify("Registro eliminado con éxito", 'success', 3000);
        });
    }

    // Botón actualizar
    $("#BtnActualizarCargos").dxButton({
        icon: "refresh", elementAttr: { title: "Actualizar" },
        onClick: function (e) {
            Maestro_Cargos_Obtener();
        }
    });

    //Carga los Datos al array
    $rootScope.cargarCargos = function (data) {
        if (data != "") {
            data.forEach(function (d) {
                Cargos_Storage = d;
                AlmacenCargos.push([{ type: "insert", data: Cargos_Storage }]);
            });
        }
        //$("#gridCargos").dxDataGrid("instance").refresh();
    }
});

//Controlador de gestión de la Cargos
app.controller('GestionCargosController', function GestionCargosController($scope, $rootScope, $location, SrvComboTabla, SrvListaGenerica, SrvCargos) {

    var Datos_Cargos_StrIdCargo,
        Datos_Cargos_StrNombre,
        Datos_Cargos_TxtFunciones,
        Datos_Cargos_TxtPerfil,
		Proceso = "Nuevo";

    var ValidarGestionCargos = "ValidarGestionCargos";
    $("#validacion_Cargos").dxValidationSummary(
	{
	    validationGroup: ValidarGestionCargos
	});

    // Código
    $('#txtCargos_StrIdCargo').dxTextBox({
        label: "Código",
        tabIndex: codpermiso_Cargos + '0',
        accessKey: 'Cargos_StrIdCargo',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Cargos_StrIdCargo = data.value;

            // Validar campo vacío
            if (Datos_Cargos_StrIdCargo == '' || Datos_Cargos_StrIdCargo == null || Datos_Cargos_StrIdCargo.length > 50) {
                $('#txtCargos_StrIdCargo').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionCargos,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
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
    }).dxValidator({
        validationGroup: ValidarGestionCargos,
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

    $('#txtCargos_StrNombre').dxTextBox({
        label: "Descripción",
        tabIndex: codpermiso_Cargos + '1',
        accessKey: 'Cargos_StrNombre',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Cargos_StrNombre = data.value;

            // Validar campo vacío
            if (Datos_Cargos_StrNombre == '' || Datos_Cargos_StrNombre == null || Datos_Cargos_StrNombre.length > 50) {
                $('#txtCargos_StrNombre').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionCargos,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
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
        validationGroup: ValidarGestionCargos,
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

    $('#txtCargos_TxtFunciones').dxTextArea({
        height: 80,
        label: "Funciones",
        tabIndex: codpermiso_Cargos + '2',
        accessKey: 'Cargos_TxtFunciones',
        onValueChanged: function (data) {
            Datos_Cargos_TxtFunciones = data.value;
        },
    });

    $('#txtCargos_TxtPerfil').dxTextArea({
        height: 80,
        label: "Perfil",
        tabIndex: codpermiso_Cargos + '3',
        accessKey: 'Cargos_TxtPerfil',
        onValueChanged: function (data) {
            Datos_Cargos_TxtPerfil = data.value;
        },
    });

    // Botón Guardar
    $("#BtnGuardarCargos").dxButton({
        tabIndex: codpermiso_Cargos + '4',
        icon: 'save',
        text: "Guardar",
        type: "default",
        validationGroup: ValidarGestionCargos,
        onClick: function (e) {
            // Validar campo vacío
            if (Datos_Cargos_StrIdCargo == '' || Datos_Cargos_StrIdCargo == null) {
                $('#txtCargos_StrIdCargo').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionCargos,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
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

            // Validar campo vacío
            if (Datos_Cargos_StrNombre == '' || Datos_Cargos_StrNombre == null) {
                $('#txtCargos_StrNombre').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionCargos,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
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

            var result = e.validationGroup.validate();
            if (result.isValid) {
                GuardarCargos();
            }
        }
    });

    // Guardar Cargos
    function GuardarCargos() {
        //Nuevo
        if (Proceso == "Nuevo") {

            var ObjCargos = ({
                StrIdCargo: Datos_Cargos_StrIdCargo,
                StrNombre: Datos_Cargos_StrNombre,
                TxtFunciones: Datos_Cargos_TxtFunciones,
                TxtPerfil: Datos_Cargos_TxtPerfil,
            });
            
            var existe_cargo = MaestroExiste_v2(AlmacenCargos, 'StrIdCargo', Datos_Cargos_StrIdCargo, 'Cargos');

            if (!existe_cargo) {
                SrvCargos.Guardar(ObjCargos).then(function (data) {
                    data = data.Datos;
                    var NuevaCargos = [{
                        StrIdCargo: data.StrIdCargo,
                        StrNombre: data.StrNombre,
                        TxtFunciones: data.TxtFunciones,
                        TxtPerfil: data.TxtPerfil,
                    }];

                    CodigoCargosGlobal = data.StrIdCargo;
                    $rootScope.cargarCargos(NuevaCargos);
                    FocoRegistro(data.StrIdCargo);

                    CargosIrAConsulta();
                    LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
                }, function (response) {
                    $('#Cargos_StrIdCargo').focus();
                });
            }
        }

        //Editar
        if (Proceso == "Editar") {

            var ObjCargos = ({
                StrIdCargo: Datos_Cargos_StrIdCargo,
                StrNombre: Datos_Cargos_StrNombre,
                TxtFunciones: Datos_Cargos_TxtFunciones,
                TxtPerfil: Datos_Cargos_TxtPerfil,
            });

            SrvCargos.Editar(ObjCargos, CodigoCargosGlobal).then(function (data) {
                data = data.Datos;
                var CargosActualizada = {
                    StrIdCargo: data.StrIdCargo,
                    StrNombre: data.StrNombre,
                    TxtFunciones: data.TxtFunciones,
                    TxtPerfil: data.TxtPerfil,
                };

                //Si solo cambio datos de la Cargos, entonces solo hacemos update
                AlmacenCargos.push([{
                    type: "update",
                    key: CodigoCargosGlobal,
                    data: CargosActualizada
                }]);

                CodigoCargosGlobal = data.StrIdCargo;
                limpiarCargos();
                FocoRegistro(data.StrIdCargo);
                //$("#gridCargos").dxDataGrid("instance").refresh();
                //$("#gridCargos").dxDataGrid("instance").focus();
                LoadSwalBasic('success', 'Notificación', 'Registro actualizado correctamente.', 'btn btn-success', 'Aceptar');

                CargosIrAConsulta();
            }, function (response) {
                $('#Cargos_StrIdCargo').focus();
            });
        }

    }

    function FocoRegistro(registro) {
        setTimeout(function () {
            $("#gridCargos").dxDataGrid({ focusedRowKey: registro });
        }, 500);
    }

    //Nuevo
    $rootScope.nuevaCargos = function () {
        // Limpiar formulario
        limpiarCargos();

        Proceso = "Nuevo";

        $('input[accesskey="Cargos_StrIdCargo"]').attr('id', 'Cargos_StrIdCargo');
        $('#Cargos_StrIdCargo').focus();
    }

    //Editar
    $rootScope.editarCargos = function (data, solo_ver) {
        //Se agrega este proceso para validar si el usuario le dio ver o editar
        if (solo_ver == undefined) {
            solo_ver = false;
        }

        CodigoCargosGlobal = data.StrIdCargo;
        //MODIFICAR EL SEGUNDO PARAMETRO SEGUN SEA EL CASO (BLOQUEO)
        Set_Cargos_StrIdCargo(data.StrIdCargo, true);
        Set_Cargos_StrNombre(data.StrNombre, solo_ver);
        Set_Cargos_TxtFunciones(data.TxtFunciones, solo_ver);
        Set_Cargos_TxtPerfil(data.TxtPerfil, solo_ver);

        Proceso = "Editar";

        $('input[accesskey="Cargos_StrNombre"]').attr('id', 'Cargos_StrNombre');
        $('#Cargos_StrNombre').focus();

        $("#BtnGuardarCargos").dxButton({
            visible: !solo_ver //Se agrega este proceso para validar si el usuario le dio ver o editar
        });
    }

    // Función para limpiar el formulario de Cargos
    limpiarCargos = function () {
        Set_Cargos_StrIdCargo('', false);
        Set_Cargos_StrNombre('', false);
        Set_Cargos_TxtFunciones('', false);
        Set_Cargos_TxtPerfil('', false);

        Proceso = "Nuevo";
        $('.validation-summary-errors').remove();
        $("#BtnGuardarCargos").dxButton({
            visible: true //Se agrega este proceso para validar si el usuario le dio ver o editar
        });
    }

    $("#BtnCancelarCargos").dxButton({
        tabIndex: codpermiso_Cargos + '5',
        icon: "close",
        text: "Cerrar",
        type: "normal",
        onClick: function (e) {
            CargosIrAConsulta();
        }
    });

    document.addEventListener('keyup', function (evt) {
        //Validamos tecla F2 para actualizar
        if (evt.key == 'F2' && Editar == "visibility") {
            //Validamos si la clave primaria del maestro esta llena
            if (CodigoCargosGlobal != undefined && CodigoCargosGlobal != "") {
                AlmacenCargos.byKey(CodigoCargosGlobal).done(function (data) {
                    CargosIrAGestion();
                    $rootScope.editarCargos(data);
                }).fail(function (error) {
                    console.log(error);
                });
            }
        }
    });
});

// Funciones para asignar valores a los campos
function Set_Cargos_StrIdCargo(StrIdCargo_Cargos, deshabilitado) {
    $('#txtCargos_StrIdCargo').dxTextBox({ value: StrIdCargo_Cargos, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Cargos_StrNombre(StrNombre_Cargos, deshabilitado) {
    $('#txtCargos_StrNombre').dxTextBox({ value: StrNombre_Cargos, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Cargos_TxtFunciones(TxtFunciones_Cargos, deshabilitado) {
    $('#txtCargos_TxtFunciones').dxTextArea({ value: TxtFunciones_Cargos, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Cargos_TxtPerfil(TxtPerfil_Cargos, deshabilitado) {
    $('#txtCargos_TxtPerfil').dxTextArea({ value: TxtPerfil_Cargos, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

// Mostrar lista de Cargos
function CargosIrAConsulta() {
    $("#PnlGridCargos").show();
    $("#PnlGestionCargos").hide();
}

// Mostrar formulario de gestión de Cargos
function CargosIrAGestion() {
    $("#PnlGridCargos").hide();
    $("#PnlGestionCargos").show();
}
