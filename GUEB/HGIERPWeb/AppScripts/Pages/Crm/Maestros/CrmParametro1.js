
//DevExpress.localization.locale(navigator.language);

var CrmParametro1 = [];
var Agregar = false;
var Editar = false;
var Eliminar = false;
var CodigoCrmParametro1Global;
var codpermiso_CrmParametro1 = "2710131";

CrmParametro1_Storage = [];
AlmacenCrmParametro1 = new DevExpress.data.ArrayStore({
    key: "StrIdParametro",
    data: CrmParametro1_Storage
});

app.controller('ConsultaCrmParametro1Controller', function ConsultaCrmParametro1Controller($scope, $rootScope, $location, SrvCrmParametro1) {

    Maestro_CrmParametro1_Obtener();

    function Maestro_CrmParametro1_Obtener() {

        $("#gridCrmParametro1").dxDataGrid({});
        CrmParametro1_Storage = [];
        AlmacenCrmParametro1 = new DevExpress.data.ArrayStore({
            key: "StrIdParametro",
            data: CrmParametro1_Storage,
            onPush: function (changes) {
                $("#gridCrmParametro1").dxDataGrid("instance").refresh();
            },
        });
        SrvCrmParametro1.Obtener().then(function (response) {
            $rootScope.consultarCrmParametro1(response);
        });
    }

    $scope.CodigoCrmParametro1;
    //Consultar CrmParametro1
    $rootScope.consultarCrmParametro1 = function (data) {

        Agregar = data.Ingresar;
        Editar = data.Editar;
        Eliminar = data.Eliminar;

        data = data.Datos;
        CrmParametro1 = data;
        $rootScope.cargarCrmParametro1(CrmParametro1);
        $("#gridCrmParametro1").dxDataGrid({
            dataSource: {
                store: AlmacenCrmParametro1,
                reshapeOnPush: true,
                pushAggregationTimeout: 100,
            },
            "export": {
                enabled: true,
                fileName: "CrmParametro1",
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
                            Maestro_CrmParametro1_Obtener();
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
				            CrmParametro1IrAGestion();
				            $rootScope.nuevaCrmParametro1();
				        }
				    }
				})
            },
            onFocusedRowChanged: function (e) {
                try {
                    CodigoCrmParametro1Global = e.row.key;
                } catch (e) {
                    $("#gridCrmParametro1").dxDataGrid("instance").refresh();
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
							            CrmParametro1IrAGestion();
							            $rootScope.editarCrmParametro1(options.data);
							        }
							    }).removeClass("dx-button dx-button-normal dx-widget")
					    )
					    .append(
							    $("<a style='display: inline-block; text-decoration: none; visibility:" + Eliminar + "' class='dx-link dx-link-delete dx-icon-trash'></a>&nbsp;&nbsp;").dxButton({
							        elementAttr: { title: "Eliminar" },
							        elementAttr: { title: "Eliminar" },
							        onClick: function () {
							            //Eliminar
							            LoadSwalConfirm('error', 'Proceso', '¿Desea eliminar el registro ' + options.data.StrIdParametro + '?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.EliminarCrmParametro1, options.data.StrIdParametro);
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

    //Eliminar CrmParametro1
    $rootScope.EliminarCrmParametro1 = function (CrmParametro1) {
        SrvCrmParametro1.Eliminar(CrmParametro1).then(function (data) {
            AlmacenCrmParametro1.push([{
                type: "remove",
                key: CrmParametro1
            }]);

            DevExpress.ui.notify("Registro eliminado con éxito", 'success', 3000);
        });
    }

    // Botón actualizar
    $("#BtnActualizarCrmParametro1").dxButton({
        icon: "refresh", elementAttr: { title: "Actualizar" },
        onClick: function (e) {
            Maestro_CrmParametro1_Obtener();
        }
    });

    //Carga los Datos al array
    $rootScope.cargarCrmParametro1 = function (data) {
        if (data != "") {
            data.forEach(function (d) {
                CrmParametro1_Storage = d;
                AlmacenCrmParametro1.push([{ type: "insert", data: CrmParametro1_Storage }]);
            });
        }
        //$("#gridCrmParametro1").dxDataGrid("instance").refresh();
    }
});

//Controlador de gestión de la CrmParametro1
app.controller('GestionCrmParametro1Controller', function GestionCrmParametro1Controller($scope, $rootScope, $location, SrvComboTabla, SrvListaGenerica, SrvCrmParametro1) {

    var Datos_CrmParametro1_StrIdParametro,
        Datos_CrmParametro1_StrDescripcion,
		Proceso = "Nuevo";

    var ValidarGestionCrmParametro1 = "ValidarGestionCrmParametro1";
    $("#validacion_CrmParametro1").dxValidationSummary(
	{
	    validationGroup: ValidarGestionCrmParametro1
	});

    // Código
    $('#txtCrmParametro1_StrIdParametro').dxTextBox({
        tabIndex: codpermiso_CrmParametro1 + '0',
        accessKey: 'CrmParametro1_StrIdParametro',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_CrmParametro1_StrIdParametro = data.value;

            // Validar campo vacío
            if (Datos_CrmParametro1_StrIdParametro == '' || Datos_CrmParametro1_StrIdParametro == null) {
                $('#txtCrmParametro1_StrIdParametro').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionCrmParametro1,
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
        onFocusOut: function (data) {
            if (Proceso == 'Nuevo') {
                MaestroExiste_v2(AlmacenCrmParametro1, 'StrIdParametro', data.component._changedValue, 'CrmParametro1');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionCrmParametro1,
        validationRules: [
        {
            type: 'required',
            message: 'Código requerido(a)'
        },
        ]
    });

    $('#txtCrmParametro1_StrDescripcion').dxTextBox({
        tabIndex: codpermiso_CrmParametro1 + '1',
        accessKey: 'CrmParametro1_StrDescripcion',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_CrmParametro1_StrDescripcion = data.value;

            // Validar campo vacío
            if (Datos_CrmParametro1_StrDescripcion == '' || Datos_CrmParametro1_StrDescripcion == null) {
                $('#txtCrmParametro1_StrDescripcion').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionCrmParametro1,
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
        validationGroup: ValidarGestionCrmParametro1,
        validationRules: [
        {
            type: 'required',
            message: 'Descripción requerido(a)'
        },
        ]
    });



    // Botón Guardar
    $("#BtnGuardarCrmParametro1").dxButton({
        tabIndex: codpermiso_CrmParametro1 + '2',
        icon: 'save',
        text: "Guardar",
        type: "default",
        validationGroup: ValidarGestionCrmParametro1,
        onClick: function (e) {
            // Validar campo vacío
            if (Datos_CrmParametro1_StrIdParametro == '' || Datos_CrmParametro1_StrIdParametro == null) {
                $('#txtCrmParametro1_StrIdParametro').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionCrmParametro1,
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
            if (Datos_CrmParametro1_StrDescripcion == '' || Datos_CrmParametro1_StrDescripcion == null) {
                $('#txtCrmParametro1_StrDescripcion').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionCrmParametro1,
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
                GuardarCrmParametro1();
            }
        }
    });

    // Guardar CrmParametro1
    function GuardarCrmParametro1() {
        //Nuevo
        if (Proceso == "Nuevo") {

            var ObjCrmParametro1 = ({
                StrIdParametro: Datos_CrmParametro1_StrIdParametro,
                StrDescripcion: Datos_CrmParametro1_StrDescripcion,

            });

            SrvCrmParametro1.Guardar(ObjCrmParametro1).then(function (data) {
                data = data.Datos;
                var NuevaCrmParametro1 = [{
                    StrIdParametro: data.StrIdParametro,
                    StrDescripcion: data.StrDescripcion,

                }];

                CodigoCrmParametro1Global = data.StrIdParametro;
                $rootScope.cargarCrmParametro1(NuevaCrmParametro1);
                FocoRegistro(data.StrIdParametro);
                //$("#gridCrmParametro1").dxDataGrid("instance").refresh();
                //$("#gridCrmParametro1").dxDataGrid("instance").focus();

                CrmParametro1IrAConsulta();
                LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
            }
			, function (response) {
			    $('#CrmParametro1_StrIdParametro').focus();
			}
			);
        }

        //Editar
        if (Proceso == "Editar") {

            var ObjCrmParametro1 = ({
                StrIdParametro: Datos_CrmParametro1_StrIdParametro,
                StrDescripcion: Datos_CrmParametro1_StrDescripcion,

            });

            SrvCrmParametro1.Editar(ObjCrmParametro1, CodigoCrmParametro1Global).then(function (data) {
                data = data.Datos;
                var CrmParametro1Actualizada = {
                    StrIdParametro: data.StrIdParametro,
                    StrDescripcion: data.StrDescripcion,

                };

                //Si solo cambio datos de la CrmParametro1, entonces solo hacemos update
                AlmacenCrmParametro1.push([{
                    type: "update",
                    key: CodigoCrmParametro1Global,
                    data: CrmParametro1Actualizada
                }]);

                CodigoCrmParametro1Global = data.StrIdParametro;
                limpiarCrmParametro1();
                FocoRegistro(data.StrIdParametro);
                //$("#gridCrmParametro1").dxDataGrid("instance").refresh();
                //$("#gridCrmParametro1").dxDataGrid("instance").focus();
                LoadSwalBasic('success', 'Notificación', 'Registro actualizado correctamente.', 'btn btn-success', 'Aceptar');

                CrmParametro1IrAConsulta();
            }, function (response) {
                $('#CrmParametro1_StrIdParametro').focus();
            });
        }

    }

    function FocoRegistro(registro) {
        setTimeout(function () {
            $("#gridCrmParametro1").dxDataGrid({ focusedRowKey: registro });
        }, 500);
    }

    //Nuevo
    $rootScope.nuevaCrmParametro1 = function () {
        // Limpiar formulario
        limpiarCrmParametro1();

        Proceso = "Nuevo";

        $('input[accesskey="CrmParametro1_StrIdParametro"]').attr('id', 'CrmParametro1_StrIdParametro');
        $('#CrmParametro1_StrIdParametro').focus();

    }

    //Editar
    $rootScope.editarCrmParametro1 = function (data) {
        CodigoCrmParametro1Global = data.StrIdParametro;
        //MODIFICAR EL SEGUNDO PARAMETRO SEGUN SEA EL CASO (BLOQUEO)
        Set_CrmParametro1_StrIdParametro(data.StrIdParametro, true);
        Set_CrmParametro1_StrDescripcion(data.StrDescripcion, false);


        Proceso = "Editar";

        //MODIFICAR "CONTROLADOR_CAMPO" por el campo siguiente que debe tener el focus al editar
        $('input[accesskey="CrmParametro1_StrDescripcion"]').attr('id', 'CrmParametro1_StrDescripcion');
        $('#CrmParametro1_StrDescripcion').focus();

    }

    // Función para limpiar el formulario de CrmParametro1
    limpiarCrmParametro1 = function () {
        //AGREGAR EL PARAMETRO FALSE SI SE DESEA DESBLOQUEAR
        Set_CrmParametro1_StrIdParametro('', false);
        Set_CrmParametro1_StrDescripcion('', false);


        Proceso = "Nuevo";
        $('.validation-summary-errors').remove();
    }

    $("#BtnCancelarCrmParametro1").dxButton({
        tabIndex: codpermiso_CrmParametro1 + '3',
        icon: "close",
        text: "Cerrar",
        type: "normal",
        onClick: function (e) {
            CrmParametro1IrAConsulta();
        }
    });

    document.addEventListener('keyup', function (evt) {
        //Validamos tecla F2 para actualizar
        if (evt.key == 'F2' && Editar == "visibility") {
            //Validamos si la clave primaria del maestro esta llena
            if (CodigoCrmParametro1Global != undefined && CodigoCrmParametro1Global != "") {
                AlmacenCrmParametro1.byKey(CodigoCrmParametro1Global).done(function (data) {
                    CrmParametro1IrAGestion();
                    $rootScope.editarCrmParametro1(data);
                }).fail(function (error) {
                    console.log(error);
                });
            }
        }
    });
});

// Funciones para asignar valores a los campos
function Set_CrmParametro1_StrIdParametro(StrIdParametro_CrmParametro1, deshabilitado) {
    $('#txtCrmParametro1_StrIdParametro').dxTextBox({ value: StrIdParametro_CrmParametro1, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_CrmParametro1_StrDescripcion(StrDescripcion_CrmParametro1, deshabilitado) {
    $('#txtCrmParametro1_StrDescripcion').dxTextBox({ value: StrDescripcion_CrmParametro1, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}



// Mostrar lista de CrmParametro1
function CrmParametro1IrAConsulta() {
    $("#PnlGridCrmParametro1").show();
    $("#PnlGestionCrmParametro1").hide();
}

// Mostrar formulario de gestión de CrmParametro1
function CrmParametro1IrAGestion() {
    $("#PnlGridCrmParametro1").hide();
    $("#PnlGestionCrmParametro1").show();
}
