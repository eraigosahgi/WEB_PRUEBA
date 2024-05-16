
//DevExpress.localization.locale(navigator.language);

var TerParametro2 = [];
var Agregar = false;
var Editar = false;
var Eliminar = false;
var CodigoTerParametro2Global;
//MODIFICAR CODIGO DE PERMISO SEGUN EL CASO
var codpermiso_TerParametro2 = "10126";

TerParametro2_Storage = [];
AlmacenTerParametro2 = new DevExpress.data.ArrayStore({
    key: "StrIdParametro",
    data: TerParametro2_Storage
});

app.controller('ConsultaTerParametro2Controller', function ConsultaTerParametro2Controller($scope, $rootScope, $location, SrvTerParametro2) {

    Maestro_TerParametro2_Obtener();

    function Maestro_TerParametro2_Obtener() {

        $("#gridTerParametro2").dxDataGrid({});
        TerParametro2_Storage = [];
        AlmacenTerParametro2 = new DevExpress.data.ArrayStore({
            key: "StrIdParametro",
            data: TerParametro2_Storage,
            onPush: function (changes) {
                $("#gridTerParametro2").dxDataGrid("instance").refresh();
            },
        });
        SrvTerParametro2.Obtener().then(function (response) {
            $rootScope.consultarTerParametro2(response);
        });
    }

    $scope.CodigoTerParametro2;
    //Consultar TerParametro2
    $rootScope.consultarTerParametro2 = function (data) {

        Agregar = data.Ingresar;
        Editar = data.Editar;
        Eliminar = data.Eliminar;

        data = data.Datos;
        TerParametro2 = data;
        $rootScope.cargarTerParametro2(TerParametro2);
        $("#gridTerParametro2").dxDataGrid({
            dataSource: {
                store: AlmacenTerParametro2,
                reshapeOnPush: true,
                pushAggregationTimeout: 100,
            },
            "export": {
                enabled: true,
                fileName: "TerParametro2",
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
                            Maestro_TerParametro2_Obtener();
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
				            TerParametro2IrAGestion();
				            $rootScope.nuevaTerParametro2();
				        }
				    }
				})
            },
            onFocusedRowChanged: function (e) {
                try {
                    CodigoTerParametro2Global = e.row.key;
                } catch (e) {
                    $("#gridTerParametro2").dxDataGrid("instance").refresh();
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
							            TerParametro2IrAGestion();
							            $rootScope.editarTerParametro2(options.data);
							        }
							    }).removeClass("dx-button dx-button-normal dx-widget")
					    )
					    .append(
							    $("<a style='display: inline-block; text-decoration: none; visibility:" + Eliminar + "' class='dx-link dx-link-delete dx-icon-trash'></a>&nbsp;&nbsp;").dxButton({
							        elementAttr: { title: "Eliminar" },
							        elementAttr: { title: "Eliminar" },
							        onClick: function () {
							            //Eliminar
							            LoadSwalConfirm('error', 'Proceso', '¿Desea eliminar el registro ' + options.data.StrIdParametro + '?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.EliminarTerParametro2, options.data.StrIdParametro);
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

    //Eliminar TerParametro2
    $rootScope.EliminarTerParametro2 = function (TerParametro2) {
        SrvTerParametro2.Eliminar(TerParametro2).then(function (data) {
            AlmacenTerParametro2.push([{
                type: "remove",
                key: TerParametro2
            }]);

            DevExpress.ui.notify("Registro eliminado con éxito", 'success', 3000);
        });
    }

    // Botón actualizar
    $("#BtnActualizarTerParametro2").dxButton({
        icon: "refresh", elementAttr: { title: "Actualizar" },
        onClick: function (e) {
            Maestro_TerParametro2_Obtener();
        }
    });

    //Carga los Datos al array
    $rootScope.cargarTerParametro2 = function (data) {
        if (data != "") {
            data.forEach(function (d) {
                TerParametro2_Storage = d;
                AlmacenTerParametro2.push([{ type: "insert", data: TerParametro2_Storage }]);
            });
        }
        //$("#gridTerParametro2").dxDataGrid("instance").refresh();
    }
});

//Controlador de gestión de la TerParametro2
app.controller('GestionTerParametro2Controller', function GestionTerParametro2Controller($scope, $rootScope, $location, SrvComboTabla, SrvListaGenerica, SrvTerParametro2) {

    var Datos_TerParametro2_StrIdParametro,
        Datos_TerParametro2_StrDescripcion,
		Proceso = "Nuevo";

    var ValidarGestionTerParametro2 = "ValidarGestionTerParametro2";
    $("#validacion_TerParametro2").dxValidationSummary(
	{
	    validationGroup: ValidarGestionTerParametro2
	});

    // Código
    $('#txtTerParametro2_StrIdParametro').dxTextBox({
        tabIndex: codpermiso_TerParametro2 + '0',
        accessKey: 'TerParametro2_StrIdParametro',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_TerParametro2_StrIdParametro = data.value;

            // Validar campo vacío
            if (Datos_TerParametro2_StrIdParametro == '' || Datos_TerParametro2_StrIdParametro == null) {
                $('#txtTerParametro2_StrIdParametro').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionTerParametro2,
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
                MaestroExiste_v2(AlmacenTerParametro2, 'StrIdParametro', data.component._changedValue, 'TerParametro2');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionTerParametro2,
        validationRules: [
        {
            type: 'required',
            message: 'Código requerido(a)'
        },
        ]
    });

    $('#txtTerParametro2_StrDescripcion').dxTextBox({
        tabIndex: codpermiso_TerParametro2 + '1',
        accessKey: 'TerParametro2_StrDescripcion',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_TerParametro2_StrDescripcion = data.value;

            // Validar campo vacío
            if (Datos_TerParametro2_StrDescripcion == '' || Datos_TerParametro2_StrDescripcion == null) {
                $('#txtTerParametro2_StrDescripcion').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionTerParametro2,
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
        validationGroup: ValidarGestionTerParametro2,
        validationRules: [
        {
            type: 'required',
            message: 'Descripción requerido(a)'
        },
        ]
    });



    // Botón Guardar
    $("#BtnGuardarTerParametro2").dxButton({
        tabIndex: codpermiso_TerParametro2 + '2',
        icon: 'save',
        text: "Guardar",
        type: "default",
        validationGroup: ValidarGestionTerParametro2,
        onClick: function (e) {
            // Validar campo vacío
            if (Datos_TerParametro2_StrIdParametro == '' || Datos_TerParametro2_StrIdParametro == null) {
                $('#txtTerParametro2_StrIdParametro').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionTerParametro2,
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
            if (Datos_TerParametro2_StrDescripcion == '' || Datos_TerParametro2_StrDescripcion == null) {
                $('#txtTerParametro2_StrDescripcion').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionTerParametro2,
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
                GuardarTerParametro2();
            }
        }
    });

    // Guardar TerParametro2
    function GuardarTerParametro2() {
        //Nuevo
        if (Proceso == "Nuevo") {

            var ObjTerParametro2 = ({
                StrIdParametro: Datos_TerParametro2_StrIdParametro,
                StrDescripcion: Datos_TerParametro2_StrDescripcion,

            });

            SrvTerParametro2.Guardar(ObjTerParametro2).then(function (data) {
                data = data.Datos;
                var NuevaTerParametro2 = [{
                    StrIdParametro: data.StrIdParametro,
                    StrDescripcion: data.StrDescripcion,

                }];

                CodigoTerParametro2Global = data.StrIdParametro;
                $rootScope.cargarTerParametro2(NuevaTerParametro2);
                FocoRegistro(data.StrIdParametro);
                //$("#gridTerParametro2").dxDataGrid("instance").refresh();
                //$("#gridTerParametro2").dxDataGrid("instance").focus();

                TerParametro2IrAConsulta();
                LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
            }
			, function (response) {
			    $('#TerParametro2_StrIdParametro').focus();
			}
			);
        }

        //Editar
        if (Proceso == "Editar") {

            var ObjTerParametro2 = ({
                StrIdParametro: Datos_TerParametro2_StrIdParametro,
                StrDescripcion: Datos_TerParametro2_StrDescripcion,

            });

            SrvTerParametro2.EditarNew(ObjTerParametro2).then(function (data) {
                data = data.Datos;
                var TerParametro2Actualizada = {
                    StrIdParametro: data.StrIdParametro,
                    StrDescripcion: data.StrDescripcion,

                };

                //Si solo cambio datos de la TerParametro2, entonces solo hacemos update
                AlmacenTerParametro2.push([{
                    type: "update",
                    key: CodigoTerParametro2Global,
                    data: TerParametro2Actualizada
                }]);

                CodigoTerParametro2Global = data.StrIdParametro;
                limpiarTerParametro2();
                FocoRegistro(data.StrIdParametro);
                //$("#gridTerParametro2").dxDataGrid("instance").refresh();
                //$("#gridTerParametro2").dxDataGrid("instance").focus();
                LoadSwalBasic('success', 'Notificación', 'Registro actualizado correctamente.', 'btn btn-success', 'Aceptar');

                TerParametro2IrAConsulta();
            }, function (response) {
                $('#TerParametro2_StrIdParametro').focus();
            });
        }

    }

    function FocoRegistro(registro) {
        setTimeout(function () {
            $("#gridTerParametro2").dxDataGrid({ focusedRowKey: registro });
        }, 500);
    }

    //Nuevo
    $rootScope.nuevaTerParametro2 = function () {
        // Limpiar formulario
        limpiarTerParametro2();

        Proceso = "Nuevo";

        $('input[accesskey="TerParametro2_StrIdParametro"]').attr('id', 'TerParametro2_StrIdParametro');
        $('#TerParametro2_StrIdParametro').focus();

    }

    //Editar
    $rootScope.editarTerParametro2 = function (data) {
        CodigoTerParametro2Global = data.StrIdParametro;
        Set_TerParametro2_StrIdParametro(data.StrIdParametro, true);
        Set_TerParametro2_StrDescripcion(data.StrDescripcion, false);

        Proceso = "Editar";

        $('input[accesskey="TerParametro2_StrDescripcion"]').attr('id', 'TerParametro2_StrDescripcion');
        $('#TerParametro2_StrDescripcion').focus();

    }

    // Función para limpiar el formulario de TerParametro2
    limpiarTerParametro2 = function () {
        Set_TerParametro2_StrIdParametro('', false);
        Set_TerParametro2_StrDescripcion('', false);

        Proceso = "Nuevo";
        $('.validation-summary-errors').remove();
    }

    $("#BtnCancelarTerParametro2").dxButton({
        tabIndex: codpermiso_TerParametro2 + '3',
        icon: "close",
        text: "Cerrar",
        type: "normal",
        onClick: function (e) {
            TerParametro2IrAConsulta();
        }
    });

    document.addEventListener('keyup', function (evt) {
        //Validamos tecla F2 para actualizar
        if (evt.key == 'F2' && Editar == "visibility") {
            //Validamos si la clave primaria del maestro esta llena
            if (CodigoTerParametro2Global != undefined && CodigoTerParametro2Global != "") {
                AlmacenTerParametro2.byKey(CodigoTerParametro2Global).done(function (data) {
                    TerParametro2IrAGestion();
                    $rootScope.editarTerParametro2(data);
                }).fail(function (error) {
                    console.log(error);
                });
            }
        }
    });
});

// Funciones para asignar valores a los campos
function Set_TerParametro2_StrIdParametro(StrIdParametro_TerParametro2, deshabilitado) {
    $('#txtTerParametro2_StrIdParametro').dxTextBox({ value: StrIdParametro_TerParametro2, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_TerParametro2_StrDescripcion(StrDescripcion_TerParametro2, deshabilitado) {
    $('#txtTerParametro2_StrDescripcion').dxTextBox({ value: StrDescripcion_TerParametro2, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}


// Mostrar lista de TerParametro2
function TerParametro2IrAConsulta() {
    $("#PnlGridTerParametro2").show();
    $("#PnlGestionTerParametro2").hide();
}

// Mostrar formulario de gestión de TerParametro2
function TerParametro2IrAGestion() {
    $("#PnlGridTerParametro2").hide();
    $("#PnlGestionTerParametro2").show();
}
