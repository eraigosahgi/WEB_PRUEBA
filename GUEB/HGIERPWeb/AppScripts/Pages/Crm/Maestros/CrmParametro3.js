
//DevExpress.localization.locale(navigator.language);

var CrmParametro3 = [];
var Agregar = false;
var Editar = false;
var Eliminar = false;
var CodigoCrmParametro3Global;
var codpermiso_CrmParametro3 = "2710133";

CrmParametro3_Storage = [];
AlmacenCrmParametro3 = new DevExpress.data.ArrayStore({
    key: "StrIdParametro",
    data: CrmParametro3_Storage
});

app.controller('ConsultaCrmParametro3Controller', function ConsultaCrmParametro3Controller($scope, $rootScope, $location, SrvCrmParametro3) {

    Maestro_CrmParametro3_Obtener();

    function Maestro_CrmParametro3_Obtener() {

        $("#gridCrmParametro3").dxDataGrid({});
        CrmParametro3_Storage = [];
        AlmacenCrmParametro3 = new DevExpress.data.ArrayStore({
            key: "StrIdParametro",
            data: CrmParametro3_Storage,
            onPush: function (changes) {
                $("#gridCrmParametro3").dxDataGrid("instance").refresh();
            },
        });
        SrvCrmParametro3.Obtener().then(function (response) {
            $rootScope.consultarCrmParametro3(response);
        });
    }

    $scope.CodigoCrmParametro3;
    //Consultar CrmParametro3
    $rootScope.consultarCrmParametro3 = function (data) {

        Agregar = data.Ingresar;
        Editar = data.Editar;
        Eliminar = data.Eliminar;

        data = data.Datos;
        CrmParametro3 = data;
        $rootScope.cargarCrmParametro3(CrmParametro3);
        $("#gridCrmParametro3").dxDataGrid({
            dataSource: {
                store: AlmacenCrmParametro3,
                reshapeOnPush: true,
                pushAggregationTimeout: 100,
            },
            "export": {
                enabled: true,
                fileName: "CrmParametro3",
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
                            Maestro_CrmParametro3_Obtener();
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
				            CrmParametro3IrAGestion();
				            $rootScope.nuevaCrmParametro3();
				        }
				    }
				})
            },
            onFocusedRowChanged: function (e) {
                try {
                    CodigoCrmParametro3Global = e.row.key;
                } catch (e) {
                    $("#gridCrmParametro3").dxDataGrid("instance").refresh();
                }
            },
            columns: [
			    {
			        caption: "Gestión",
			        width: "auto",
			        showInColumnChooser: false,
			        allowExporting: false,
			        cellTemplate: function (container, options) {

			            Editar = (Editar == true || Editar == "visibility") ? "visibility" : "hidden";
			            Eliminar = (Eliminar == true || Eliminar == "visibility") ? "visibility" : "hidden";

			            $("<div>")
						    .append(
							    $("<a style='display: inline-block; text-decoration: none;  margin-right:10px; text-decoration: none; visibility:" + Editar + " '  title='Editar' class='dx-link dx-link-edit dx-icon-edit' ></a>&nbsp;&nbsp; ").dxButton({
							        elementAttr: { title: "Editar" },
							        onClick: function () {
							            CrmParametro3IrAGestion();
							            $rootScope.editarCrmParametro3(options.data);
							        }
							    }).removeClass("dx-button dx-button-normal dx-widget")
					    )
					    .append(
							    $("<a style='display: inline-block; text-decoration: none; visibility:" + Eliminar + "' class='dx-link dx-link-delete dx-icon-trash'></a>&nbsp;&nbsp;").dxButton({
							        elementAttr: { title: "Eliminar" },
							        elementAttr: { title: "Eliminar" },
							        onClick: function () {
							            //Eliminar
							            LoadSwalConfirm('error', 'Proceso', '¿Desea eliminar el registro ' + options.data.StrIdParametro + '?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.EliminarCrmParametro3, options.data.StrIdParametro);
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

    //Eliminar CrmParametro3
    $rootScope.EliminarCrmParametro3 = function (CrmParametro3) {
        SrvCrmParametro3.Eliminar(CrmParametro3).then(function (data) {
            AlmacenCrmParametro3.push([{
                type: "remove",
                key: CrmParametro3
            }]);

            DevExpress.ui.notify("Registro eliminado con éxito", 'success', 3000);
        });
    }

    // Botón actualizar
    $("#BtnActualizarCrmParametro3").dxButton({
        icon: "refresh", elementAttr: { title: "Actualizar" },
        onClick: function (e) {
            Maestro_CrmParametro3_Obtener();
        }
    });

    //Carga los Datos al array
    $rootScope.cargarCrmParametro3 = function (data) {
        if (data != "") {
            data.forEach(function (d) {
                CrmParametro3_Storage = d;
                AlmacenCrmParametro3.push([{ type: "insert", data: CrmParametro3_Storage }]);
            });
        }
        //$("#gridCrmParametro3").dxDataGrid("instance").refresh();
    }
});

//Controlador de gestión de la CrmParametro3
app.controller('GestionCrmParametro3Controller', function GestionCrmParametro3Controller($scope, $rootScope, $location, SrvComboTabla, SrvListaGenerica, SrvCrmParametro3) {

    var Datos_CrmParametro3_StrIdParametro,
        Datos_CrmParametro3_StrDescripcion,
		Proceso = "Nuevo";

    var ValidarGestionCrmParametro3 = "ValidarGestionCrmParametro3";

    $("#validacion_CrmParametro3").dxValidationSummary(
	{
	    validationGroup: ValidarGestionCrmParametro3
	});

    // Código
    $('#txtCrmParametro3_StrIdParametro').dxTextBox({
        tabIndex: codpermiso_CrmParametro3 + '0',
        accessKey: 'CrmParametro3_StrIdParametro',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_CrmParametro3_StrIdParametro = data.value;

            // Validar campo vacío
            if (Datos_CrmParametro3_StrIdParametro == '' || Datos_CrmParametro3_StrIdParametro == null) {
                $('#txtCrmParametro3_StrIdParametro').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionCrmParametro3,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Código requerido(a)'
                    },
                    ]
                });
            }
        },
        //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
        onFocusOut: function (data) {
            if (Proceso == 'Nuevo') {
                MaestroExiste_v2(AlmacenCrmParametro3, 'StrIdParametro', data.component._changedValue, 'CrmParametro3');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionCrmParametro3,
        validationRules: [
        {
            type: 'required',
            message: 'Código requerido(a)'
        },
        ]
    });

    $('#txtCrmParametro3_StrDescripcion').dxTextBox({
        tabIndex: codpermiso_CrmParametro3 + '1',
        accessKey: 'CrmParametro3_StrDescripcion',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_CrmParametro3_StrDescripcion = data.value;

            // Validar campo vacío
            if (Datos_CrmParametro3_StrDescripcion == '' || Datos_CrmParametro3_StrDescripcion == null) {
                $('#txtCrmParametro3_StrDescripcion').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionCrmParametro3,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Descripción requerido(a)'
                    },
                    ]
                });
            }
        },
    }).dxValidator({
        validationGroup: ValidarGestionCrmParametro3,
        validationRules: [
        {
            type: 'required',
            message: 'Descripción requerido(a)'
        },
        ]
    });



    // Botón Guardar
    $("#BtnGuardarCrmParametro3").dxButton({
        tabIndex: codpermiso_CrmParametro3 + '2',
        icon: 'save',
        text: "Guardar",
        type: "default",
        validationGroup: ValidarGestionCrmParametro3,
        onClick: function (e) {
            // Validar campo vacío
            if (Datos_CrmParametro3_StrIdParametro == '' || Datos_CrmParametro3_StrIdParametro == null) {
                $('#txtCrmParametro3_StrIdParametro').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionCrmParametro3,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Código requerido(a)'
                    },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_CrmParametro3_StrDescripcion == '' || Datos_CrmParametro3_StrDescripcion == null) {
                $('#txtCrmParametro3_StrDescripcion').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionCrmParametro3,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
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
                GuardarCrmParametro3();
            }
        }
    });

    // Guardar CrmParametro3
    function GuardarCrmParametro3() {
        //Nuevo
        if (Proceso == "Nuevo") {

            var ObjCrmParametro3 = ({
                StrIdParametro: Datos_CrmParametro3_StrIdParametro,
                StrDescripcion: Datos_CrmParametro3_StrDescripcion,

            });

            SrvCrmParametro3.Guardar(ObjCrmParametro3).then(function (data) {
                data = data.Datos;
                var NuevaCrmParametro3 = [{
                    StrIdParametro: data.StrIdParametro,
                    StrDescripcion: data.StrDescripcion,

                }];

                CodigoCrmParametro3Global = data.StrIdParametro;
                $rootScope.cargarCrmParametro3(NuevaCrmParametro3);
                FocoRegistro(data.StrIdParametro);
                //$("#gridCrmParametro3").dxDataGrid("instance").refresh();
                //$("#gridCrmParametro3").dxDataGrid("instance").focus();

                CrmParametro3IrAConsulta();
                LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
            }
			, function (response) {
			    $('#CrmParametro3_StrIdParametro').focus();
			}
			);
        }

        //Editar
        if (Proceso == "Editar") {

            var ObjCrmParametro3 = ({
                StrIdParametro: Datos_CrmParametro3_StrIdParametro,
                StrDescripcion: Datos_CrmParametro3_StrDescripcion,

            });

            SrvCrmParametro3.Editar(ObjCrmParametro3, CodigoCrmParametro3Global).then(function (data) {
                data = data.Datos;
                var CrmParametro3Actualizada = {
                    StrIdParametro: data.StrIdParametro,
                    StrDescripcion: data.StrDescripcion,

                };

                //Si solo cambio datos de la CrmParametro3, entonces solo hacemos update
                AlmacenCrmParametro3.push([{
                    type: "update",
                    key: CodigoCrmParametro3Global,
                    data: CrmParametro3Actualizada
                }]);

                CodigoCrmParametro3Global = data.StrIdParametro;
                limpiarCrmParametro3();
                FocoRegistro(data.StrIdParametro);
                //$("#gridCrmParametro3").dxDataGrid("instance").refresh();
                //$("#gridCrmParametro3").dxDataGrid("instance").focus();
                LoadSwalBasic('success', 'Notificación', 'Registro actualizado correctamente.', 'btn btn-success', 'Aceptar');

                CrmParametro3IrAConsulta();
            }, function (response) {
                $('#CrmParametro3_StrIdParametro').focus();
            });
        }

    }

    function FocoRegistro(registro) {
        setTimeout(function () {
            $("#gridCrmParametro3").dxDataGrid({ focusedRowKey: registro });
        }, 500);
    }

    //Nuevo
    $rootScope.nuevaCrmParametro3 = function () {
        // Limpiar formulario
        limpiarCrmParametro3();

        Proceso = "Nuevo";

        $('input[accesskey="CrmParametro3_StrIdParametro"]').attr('id', 'CrmParametro3_StrIdParametro');
        $('#CrmParametro3_StrIdParametro').focus();

    }

    //Editar
    $rootScope.editarCrmParametro3 = function (data) {
        CodigoCrmParametro3Global = data.StrIdParametro;
        //MODIFICAR EL SEGUNDO PARAMETRO SEGUN SEA EL CASO (BLOQUEO)
        Set_CrmParametro3_StrIdParametro(data.StrIdParametro, true);
        Set_CrmParametro3_StrDescripcion(data.StrDescripcion, false);


        Proceso = "Editar";

        //MODIFICAR "CONTROLADOR_CAMPO" por el campo siguiente que debe tener el focus al editar
        $('input[accesskey="CrmParametro3_StrDescripcion"]').attr('id', 'CrmParametro3_StrDescripcion');
        $('#CrmParametro3_StrDescripcion').focus();

    }

    // Función para limpiar el formulario de CrmParametro3
    limpiarCrmParametro3 = function () {
        //AGREGAR EL PARAMETRO FALSE SI SE DESEA DESBLOQUEAR
        Set_CrmParametro3_StrIdParametro('', false);
        Set_CrmParametro3_StrDescripcion('', false);


        Proceso = "Nuevo";
        $('.validation-summary-errors').remove();
    }

    $("#BtnCancelarCrmParametro3").dxButton({
        tabIndex: codpermiso_CrmParametro3 + '3',
        icon: "close",
        text: "Cerrar",
        type: "normal",
        onClick: function (e) {
            CrmParametro3IrAConsulta();
        }
    });

    document.addEventListener('keyup', function (evt) {
        //Validamos tecla F2 para actualizar
        if (evt.key == 'F2' && Editar == "visibility") {
            //Validamos si la clave primaria del maestro esta llena
            if (CodigoCrmParametro3Global != undefined && CodigoCrmParametro3Global != "") {
                AlmacenCrmParametro3.byKey(CodigoCrmParametro3Global).done(function (data) {
                    CrmParametro3IrAGestion();
                    $rootScope.editarCrmParametro3(data);
                }).fail(function (error) {
                    console.log(error);
                });
            }
        }
    });
});

// Funciones para asignar valores a los campos
function Set_CrmParametro3_StrIdParametro(StrIdParametro_CrmParametro3, deshabilitado) {
    $('#txtCrmParametro3_StrIdParametro').dxTextBox({ value: StrIdParametro_CrmParametro3, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_CrmParametro3_StrDescripcion(StrDescripcion_CrmParametro3, deshabilitado) {
    $('#txtCrmParametro3_StrDescripcion').dxTextBox({ value: StrDescripcion_CrmParametro3, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}



// Mostrar lista de CrmParametro3
function CrmParametro3IrAConsulta() {
    $("#PnlGridCrmParametro3").show();
    $("#PnlGestionCrmParametro3").hide();
}

// Mostrar formulario de gestión de CrmParametro3
function CrmParametro3IrAGestion() {
    $("#PnlGridCrmParametro3").hide();
    $("#PnlGestionCrmParametro3").show();
}
