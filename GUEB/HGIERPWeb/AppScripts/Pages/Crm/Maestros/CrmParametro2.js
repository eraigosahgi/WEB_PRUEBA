
//DevExpress.localization.locale(navigator.language);

var CrmParametro2 = [];
var Agregar = false;
var Editar = false;
var Eliminar = false;
var CodigoCrmParametro2Global;
var codpermiso_CrmParametro2 = "2710132";

CrmParametro2_Storage = [];
AlmacenCrmParametro2 = new DevExpress.data.ArrayStore({
    key: "StrIdParametro",
    data: CrmParametro2_Storage
});

app.controller('ConsultaCrmParametro2Controller', function ConsultaCrmParametro2Controller($scope, $rootScope, $location, SrvCrmParametro2) {

    Maestro_CrmParametro2_Obtener();

    function Maestro_CrmParametro2_Obtener() {

        $("#gridCrmParametro2").dxDataGrid({});
        CrmParametro2_Storage = [];
        AlmacenCrmParametro2 = new DevExpress.data.ArrayStore({
            key: "StrIdParametro",
            data: CrmParametro2_Storage,
            onPush: function (changes) {
                $("#gridCrmParametro2").dxDataGrid("instance").refresh();
            },
        });
        SrvCrmParametro2.Obtener().then(function (response) {
            $rootScope.consultarCrmParametro2(response);
        });
    }

    $scope.CodigoCrmParametro2;
    //Consultar CrmParametro2
    $rootScope.consultarCrmParametro2 = function (data) {

        Agregar = data.Ingresar;
        Editar = data.Editar;
        Eliminar = data.Eliminar;

        data = data.Datos;
        CrmParametro2 = data;
        $rootScope.cargarCrmParametro2(CrmParametro2);
        $("#gridCrmParametro2").dxDataGrid({
            dataSource: {
                store: AlmacenCrmParametro2,
                reshapeOnPush: true,
                pushAggregationTimeout: 100,
            },
            "export": {
                enabled: true,
                fileName: "CrmParametro2",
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
                            Maestro_CrmParametro2_Obtener();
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
				            CrmParametro2IrAGestion();
				            $rootScope.nuevaCrmParametro2();
				        }
				    }
				})
            },
            onFocusedRowChanged: function (e) {
                try {
                    CodigoCrmParametro2Global = e.row.key;
                } catch (e) {
                    $("#gridCrmParametro2").dxDataGrid("instance").refresh();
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
							            CrmParametro2IrAGestion();
							            $rootScope.editarCrmParametro2(options.data);
							        }
							    }).removeClass("dx-button dx-button-normal dx-widget")
					    )
					    .append(
							    $("<a style='display: inline-block; text-decoration: none; visibility:" + Eliminar + "' class='dx-link dx-link-delete dx-icon-trash'></a>&nbsp;&nbsp;").dxButton({
							        elementAttr: { title: "Eliminar" },
							        elementAttr: { title: "Eliminar" },
							        onClick: function () {
							            //Eliminar
							            LoadSwalConfirm('error', 'Proceso', '¿Desea eliminar el registro ' + options.data.StrIdParametro + '?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.EliminarCrmParametro2, options.data.StrIdParametro);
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

    //Eliminar CrmParametro2
    $rootScope.EliminarCrmParametro2 = function (CrmParametro2) {
        SrvCrmParametro2.Eliminar(CrmParametro2).then(function (data) {
            AlmacenCrmParametro2.push([{
                type: "remove",
                key: CrmParametro2
            }]);

            DevExpress.ui.notify("Registro eliminado con éxito", 'success', 3000);
        });
    }

    // Botón actualizar
    $("#BtnActualizarCrmParametro2").dxButton({
        icon: "refresh", elementAttr: { title: "Actualizar" },
        onClick: function (e) {
            Maestro_CrmParametro2_Obtener();
        }
    });

    //Carga los Datos al array
    $rootScope.cargarCrmParametro2 = function (data) {
        if (data != "") {
            data.forEach(function (d) {
                CrmParametro2_Storage = d;
                AlmacenCrmParametro2.push([{ type: "insert", data: CrmParametro2_Storage }]);
            });
        }
        //$("#gridCrmParametro2").dxDataGrid("instance").refresh();
    }
});

//Controlador de gestión de la CrmParametro2
app.controller('GestionCrmParametro2Controller', function GestionCrmParametro2Controller($scope, $rootScope, $location, SrvComboTabla, SrvListaGenerica, SrvCrmParametro2) {

    var Datos_CrmParametro2_StrIdParametro,
        Datos_CrmParametro2_StrDescripcion,
		Proceso = "Nuevo";

    var ValidarGestionCrmParametro2 = "ValidarGestionCrmParametro2";

    $("#validacion_CrmParametro2").dxValidationSummary(
	{
	    validationGroup: ValidarGestionCrmParametro2
	});

    // Código
    $('#txtCrmParametro2_StrIdParametro').dxTextBox({
        tabIndex: codpermiso_CrmParametro2 + '0',
        accessKey: 'CrmParametro2_StrIdParametro',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_CrmParametro2_StrIdParametro = data.value;

            // Validar campo vacío
            if (Datos_CrmParametro2_StrIdParametro == '' || Datos_CrmParametro2_StrIdParametro == null) {
                $('#txtCrmParametro2_StrIdParametro').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionCrmParametro2,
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
                MaestroExiste_v2(AlmacenCrmParametro2, 'StrIdParametro', data.component._changedValue, 'CrmParametro2');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionCrmParametro2,
        validationRules: [
        {
            type: 'required',
            message: 'Código requerido(a)'
        },
        ]
    });

    $('#txtCrmParametro2_StrDescripcion').dxTextBox({
        tabIndex: codpermiso_CrmParametro2 + '1',
        accessKey: 'CrmParametro2_StrDescripcion',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_CrmParametro2_StrDescripcion = data.value;

            // Validar campo vacío
            if (Datos_CrmParametro2_StrDescripcion == '' || Datos_CrmParametro2_StrDescripcion == null) {
                $('#txtCrmParametro2_StrDescripcion').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionCrmParametro2,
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
        validationGroup: ValidarGestionCrmParametro2,
        validationRules: [
        {
            type: 'required',
            message: 'Descripción requerido(a)'
        },
        ]
    });



    // Botón Guardar
    $("#BtnGuardarCrmParametro2").dxButton({
        tabIndex: codpermiso_CrmParametro2 + '2',
        icon: 'save',
        text: "Guardar",
        type: "default",
        validationGroup: ValidarGestionCrmParametro2,
        onClick: function (e) {
            // Validar campo vacío
            if (Datos_CrmParametro2_StrIdParametro == '' || Datos_CrmParametro2_StrIdParametro == null) {
                $('#txtCrmParametro2_StrIdParametro').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionCrmParametro2,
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
            if (Datos_CrmParametro2_StrDescripcion == '' || Datos_CrmParametro2_StrDescripcion == null) {
                $('#txtCrmParametro2_StrDescripcion').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionCrmParametro2,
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
                GuardarCrmParametro2();
            }
        }
    });

    // Guardar CrmParametro2
    function GuardarCrmParametro2() {
        //Nuevo
        if (Proceso == "Nuevo") {

            var ObjCrmParametro2 = ({
                StrIdParametro: Datos_CrmParametro2_StrIdParametro,
                StrDescripcion: Datos_CrmParametro2_StrDescripcion,

            });

            SrvCrmParametro2.Guardar(ObjCrmParametro2).then(function (data) {
                data = data.Datos;
                var NuevaCrmParametro2 = [{
                    StrIdParametro: data.StrIdParametro,
                    StrDescripcion: data.StrDescripcion,

                }];

                CodigoCrmParametro2Global = data.StrIdParametro;
                $rootScope.cargarCrmParametro2(NuevaCrmParametro2);
                FocoRegistro(data.StrIdParametro);
                //$("#gridCrmParametro2").dxDataGrid("instance").refresh();
                //$("#gridCrmParametro2").dxDataGrid("instance").focus();

                CrmParametro2IrAConsulta();
                LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
            }
			, function (response) {
			    $('#CrmParametro2_StrIdParametro').focus();
			}
			);
        }

        //Editar
        if (Proceso == "Editar") {

            var ObjCrmParametro2 = ({
                StrIdParametro: Datos_CrmParametro2_StrIdParametro,
                StrDescripcion: Datos_CrmParametro2_StrDescripcion,

            });

            SrvCrmParametro2.Editar(ObjCrmParametro2, CodigoCrmParametro2Global).then(function (data) {
                data = data.Datos;
                var CrmParametro2Actualizada = {
                    StrIdParametro: data.StrIdParametro,
                    StrDescripcion: data.StrDescripcion,

                };

                //Si solo cambio datos de la CrmParametro2, entonces solo hacemos update
                AlmacenCrmParametro2.push([{
                    type: "update",
                    key: CodigoCrmParametro2Global,
                    data: CrmParametro2Actualizada
                }]);

                CodigoCrmParametro2Global = data.StrIdParametro;
                limpiarCrmParametro2();
                FocoRegistro(data.StrIdParametro);
                //$("#gridCrmParametro2").dxDataGrid("instance").refresh();
                //$("#gridCrmParametro2").dxDataGrid("instance").focus();
                LoadSwalBasic('success', 'Notificación', 'Registro actualizado correctamente.', 'btn btn-success', 'Aceptar');

                CrmParametro2IrAConsulta();
            }, function (response) {
                $('#CrmParametro2_StrIdParametro').focus();
            });
        }

    }

    function FocoRegistro(registro) {
        setTimeout(function () {
            $("#gridCrmParametro2").dxDataGrid({ focusedRowKey: registro });
        }, 500);
    }

    //Nuevo
    $rootScope.nuevaCrmParametro2 = function () {
        // Limpiar formulario
        limpiarCrmParametro2();

        Proceso = "Nuevo";

        $('input[accesskey="CrmParametro2_StrIdParametro"]').attr('id', 'CrmParametro2_StrIdParametro');
        $('#CrmParametro2_StrIdParametro').focus();

    }

    //Editar
    $rootScope.editarCrmParametro2 = function (data) {
        CodigoCrmParametro2Global = data.StrIdParametro;
        //MODIFICAR EL SEGUNDO PARAMETRO SEGUN SEA EL CASO (BLOQUEO)
        Set_CrmParametro2_StrIdParametro(data.StrIdParametro, true);
        Set_CrmParametro2_StrDescripcion(data.StrDescripcion, false);


        Proceso = "Editar";

        //MODIFICAR "CONTROLADOR_CAMPO" por el campo siguiente que debe tener el focus al editar
        $('input[accesskey="CrmParametro2_StrDescripcion"]').attr('id', 'CrmParametro2_StrDescripcion');
        $('#CrmParametro2_StrDescripcion').focus();

    }

    // Función para limpiar el formulario de CrmParametro2
    limpiarCrmParametro2 = function () {
        //AGREGAR EL PARAMETRO FALSE SI SE DESEA DESBLOQUEAR
        Set_CrmParametro2_StrIdParametro('', false);
        Set_CrmParametro2_StrDescripcion('', false);


        Proceso = "Nuevo";
        $('.validation-summary-errors').remove();
    }

    $("#BtnCancelarCrmParametro2").dxButton({
        tabIndex: codpermiso_CrmParametro2 + '3',
        icon: "close",
        text: "Cerrar",
        type: "normal",
        onClick: function (e) {
            CrmParametro2IrAConsulta();
        }
    });

    document.addEventListener('keyup', function (evt) {
        //Validamos tecla F2 para actualizar
        if (evt.key == 'F2' && Editar == "visibility") {
            //Validamos si la clave primaria del maestro esta llena
            if (CodigoCrmParametro2Global != undefined && CodigoCrmParametro2Global != "") {
                AlmacenCrmParametro2.byKey(CodigoCrmParametro2Global).done(function (data) {
                    CrmParametro2IrAGestion();
                    $rootScope.editarCrmParametro2(data);
                }).fail(function (error) {
                    console.log(error);
                });
            }
        }
    });
});

// Funciones para asignar valores a los campos
function Set_CrmParametro2_StrIdParametro(StrIdParametro_CrmParametro2, deshabilitado) {
    $('#txtCrmParametro2_StrIdParametro').dxTextBox({ value: StrIdParametro_CrmParametro2, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_CrmParametro2_StrDescripcion(StrDescripcion_CrmParametro2, deshabilitado) {
    $('#txtCrmParametro2_StrDescripcion').dxTextBox({ value: StrDescripcion_CrmParametro2, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}



// Mostrar lista de CrmParametro2
function CrmParametro2IrAConsulta() {
    $("#PnlGridCrmParametro2").show();
    $("#PnlGestionCrmParametro2").hide();
}

// Mostrar formulario de gestión de CrmParametro2
function CrmParametro2IrAGestion() {
    $("#PnlGridCrmParametro2").hide();
    $("#PnlGestionCrmParametro2").show();
}
