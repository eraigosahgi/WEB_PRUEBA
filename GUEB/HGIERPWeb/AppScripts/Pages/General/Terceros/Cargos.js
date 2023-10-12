
//DevExpress.localization.locale(navigator.language);

var Cargos = [];
var Agregar = false;
var Editar = false;
var Eliminar = false;
var CodigoCargosGlobal;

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
			        width: 50,
			        showInColumnChooser: false,
			        cellTemplate: function (container, options) {

			            Editar = (Editar == true || Editar == "visibility") ? "visibility" : "hidden";
			            Eliminar = (Eliminar == true || Eliminar == "visibility") ? "visibility" : "hidden";

			            $("<div>")
						    .append(
							    $("<a style='display: inline-block; text-decoration: none;  margin-right:10px; text-decoration: none; visibility:" + Editar + " '  title='Editar' class='dx-link dx-link-edit dx-icon-edit' ></a>&nbsp;&nbsp; ").dxButton({
							        elementAttr: { title: "Editar" },
							        onClick: function () {
							            CargosIrAGestion();
							            $rootScope.editarCargos(options.data);
							        }
							    }).removeClass("dx-button dx-button-normal dx-widget")
					    )
					    .append(
							    $("<a style='display: inline-block; text-decoration: none; visibility:" + Eliminar + "' class='dx-link dx-link-delete dx-icon-trash'></a>&nbsp;&nbsp;").dxButton({
							        elementAttr: { title: "Eliminar" },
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
			        caption: "Código",
			        dataField: "StrIdCargo",
			        dataType: "string"
			    },
                {
			        caption: "Descripción",
			        dataField: "StrNombre",
			        dataType: "string"
			    },
                {
			        caption: "Funciones",
			        dataField: "TxtFunciones",
			        dataType: "string",
                    visible: false,
                },
                {
                    caption: "Perfil",
                    dataField: "TxtPerfil",
                    dataType: "string",
                    visible: false,
                }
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
		Datos_Cargos_StrDescripcion,
        Datos_Cargos_StrFunciones,
        Datos_Cargos_StrPerfil,
		Proceso = "Nuevo";

    var ValidarGestionCargos = "ValidarGestionCargos";
    $("#validacion_Cargos").dxValidationSummary(
	{
	    validationGroup: ValidarGestionCargos
	});

    // Código
    $("#txtCargos_Id").dxTextBox({
        tabIndex: 23301141,
        accessKey: "StrIdCargo",
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Cargos_StrIdCargo = data.value;

            // Validar campo vacío
            if (Datos_Cargos_StrIdCargo == '' || Datos_Cargos_StrIdCargo == null) {
                $("#txtCargos_Id").dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionCargos,
                    validationRules: [
                        {
                            type: "required",
                            message: "Código requerido(a)"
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
        onFocusOut: function (data) {
            if (Proceso == "Nuevo") {
                MaestroExiste(AlmacenCargos, "StrIdCargo", "StrNombre", data.component._changedValue);
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionCargos,
        validationRules: [
            {
                type: "required",
                message: "Código requerido(a)"
            },
            {
                type: "stringLength",
                max: 50,
                min: 1,
                message: "Código permite máximo 50 caracteres."
            }
        ]
    });

    // Descripción
    $("#txtCargos_Descripcion").dxTextBox({
        tabIndex: 23301142,
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Cargos_StrDescripcion = data.value;

            // Validar campo vacío
            if (!Datos_Cargos_StrDescripcion) {
                $("#txtCargos_Descripcion").dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionCargos,
                    validationRules: [
                        {
                            type: "required",
                            message: "Descripción requerido(a)"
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
        }
    }).dxValidator({
        validationGroup: ValidarGestionCargos,
        validationRules: [
            {
                type: "required",
                message: "Descripción requerido(a)"
            },
            {
                type: "stringLength",
                max: 50,
                min: 1,
                message: "Descripción permite máximo 50 caracteres."
            }
        ]
    });

    // Funciones
    $("#txtCargos_Funciones").dxTextArea({
        tabIndex: 23301143,
        height: 90,
        inputAttr: { 'aria-label': 'Funciones' },
        onValueChanged: function (data) {
            Datos_Cargos_StrFunciones = data.value;
        }
    });

    // Perfil
    $("#txtCargos_Perfil").dxTextArea({
        tabIndex: 23301144,
        height: 90,
        inputAttr: { 'aria-label': 'Perfil' },
        onValueChanged: function (data) {
            Datos_Cargos_StrPerfil = data.value;
        }
    });

    // Botón Guardar
    $("#BtnGuardarCargos").dxButton({
        tabIndex: 23301145,
        icon: 'save',
        text: "Guardar",
        type: "default",
        validationGroup: ValidarGestionCargos,
        onClick: function (e) {
            // Validar si el Código está vacío
            if (Datos_Cargos_StrIdCargo == '' || Datos_Cargos_StrIdCargo == null) {
                $("#txtCargos_Id").dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionCargos,
                    validationRules: [
                        {
                            type: "required",
                            message: "Código requerido(a)"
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

            // Validar si Descripción está vacía
            if (!Datos_Cargos_StrDescripcion) {
                $("#txtCargos_Descripcion").dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionCargos,
                    validationRules: [
                        {
                            type: "required",
                            message: "Descripción requerido(a)"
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

    // Botón Cancelar
    $("#BtnCancelarCargos").dxButton({
        tabIndex: 23301146,
        icon: "close",
        text: "Cerrar",
        type: "normal",
        onClick: function (e) {
            CargosIrAConsulta();
        }
    });

    // Guardar Cargos
    function GuardarCargos() {
        //Nuevo
        if (Proceso == "Nuevo") {

            var ObjCargos = ({
                StrIdCargo: Datos_Cargos_StrIdCargo,
                StrNombre: Datos_Cargos_StrDescripcion,
                TxtFunciones: Datos_Cargos_StrFunciones,
                TxtPerfil: Datos_Cargos_StrPerfil,
            });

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
                //$("#gridCargos").dxDataGrid("instance").refresh();
                //$("#gridCargos").dxDataGrid("instance").focus();

                CargosIrAConsulta();
                LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
            }, function (response) {
                $('#txtStrIdCargo').focus();
            });
        }

        //Editar
        if (Proceso == "Editar") {

            var ObjCargos = ({
                StrIdCargo: Datos_Cargos_StrIdCargo,
                StrNombre: Datos_Cargos_StrDescripcion,
                TxtFunciones: Datos_Cargos_StrFunciones,
                TxtPerfil: Datos_Cargos_StrPerfil,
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
                $('#txtStrIdCargo').focus();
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
        $('input[accesskey="StrIdCargo"]').attr('id', 'txtStrIdCargo');
        setTimeout(function () {
            $('#txtStrIdCargo').focus();
        }, 500);
    }

    //Editar
    $rootScope.editarCargos = function (data) {
        CodigoCargosGlobal = data.StrIdCargo;

        Set_CargosID(data.StrIdCargo, true);
        Set_CargosDescripcion(data.StrNombre);
        Set_CargosFunciones(data.TxtFunciones);
        Set_CargosPerfil(data.TxtPerfil);

        Proceso = "Editar";
        //$('input[accesskey="controltxtCargos_Descripcion"]').attr('id', 'txtStrIdCargo');

        setTimeout(function () {
            $('input[name="controltxtCargos_Descripcion"]').focus();
        }, 1000);
    }

    // Función para limpiar el formulario de Cargos
    limpiarCargos = function () {        
        Set_CargosID('', false);
        Set_CargosDescripcion('');
        Set_CargosFunciones('');
        Set_CargosPerfil('');
              
        Proceso = "Nuevo";
        $('.validation-summary-errors').remove();
    }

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
function Set_CargosID(id_cargo, deshabilitado) {
    $("#txtCargos_Id").dxTextBox({ value: id_cargo, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}
function Set_CargosDescripcion(descripcion) {
    $("#txtCargos_Descripcion").dxTextBox({ value: descripcion }).dxValidator({validationRules: []});
}
function Set_CargosFunciones(funciones) {
    $("#txtCargos_Funciones").dxTextArea({ value: funciones });
}
function Set_CargosPerfil(perfil) {
    $("#txtCargos_Perfil").dxTextArea({ value: perfil });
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