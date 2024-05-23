
//DevExpress.localization.locale(navigator.language);

var Descuentos = [];
var Agregar = false;
var Editar = false;
var Eliminar = false;
var CodigoDescuentosGlobal;
//MODIFICAR CODIGO DE PERMISO SEGUN EL CASO
var codpermiso_Descuentos = "2710135";

Descuentos_Storage = [];
AlmacenDescuentos = new DevExpress.data.ArrayStore({
    key: "StrIdDescuento",
    data: Descuentos_Storage
});

app.controller('ConsultaDescuentosController', function ConsultaDescuentosController($scope, $rootScope, $location, SrvDescuentos) {

    Maestro_Descuentos_Obtener();

    function Maestro_Descuentos_Obtener() {

        $("#gridDescuentos").dxDataGrid({});
        Descuentos_Storage = [];
        AlmacenDescuentos = new DevExpress.data.ArrayStore({
            key: "StrIdDescuento",
            data: Descuentos_Storage,
            onPush: function (changes) {
                $("#gridDescuentos").dxDataGrid("instance").refresh();
            },
        });
        SrvDescuentos.Obtener().then(function (response) {
            $rootScope.consultarDescuentos(response);
        });
    }

    $scope.CodigoDescuentos;
    //Consultar Descuentos
    $rootScope.consultarDescuentos = function (data) {

        Agregar = data.Ingresar;
        Editar = data.Editar;
        Eliminar = data.Eliminar;

        data = data.Datos;
        Descuentos = data;
        $rootScope.cargarDescuentos(Descuentos);
        $("#gridDescuentos").dxDataGrid({
            dataSource: {
                store: AlmacenDescuentos,
                reshapeOnPush: true,
                pushAggregationTimeout: 100,
            },
            "export": {
                enabled: true,
                fileName: "Descuentos",
                id: "BtnExportar",
                allowExportSelectedData: false, texts: { exportAll: "Exportar a Excel" }
            },
            rowAlternationEnabled: true,
            showRowLines: true,
            showColumnLines: true,
            showBorders: true,
            focusedRowEnabled: true,
            key: ["StrIdDescuento"],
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
                            Maestro_Descuentos_Obtener();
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
				            DescuentosIrAGestion();
				            $rootScope.nuevaDescuentos();
				        }
				    }
				})
            },
            onFocusedRowChanged: function (e) {
                try {
                    CodigoDescuentosGlobal = e.row.key;
                } catch (e) {
                    $("#gridDescuentos").dxDataGrid("instance").refresh();
                }
            },
            columns: [
			    {
			        caption: "Gestión",
			        width: 51,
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
							            DescuentosIrAGestion();
							            $rootScope.editarDescuentos(options.data);
							        }
							    }).removeClass("dx-button dx-button-normal dx-widget")
					    )
					    .append(
							    $("<a style='display: inline-block; text-decoration: none; visibility:" + Eliminar + "' class='dx-link dx-link-delete dx-icon-trash'></a>&nbsp;&nbsp;").dxButton({
							        elementAttr: { title: "Eliminar" },
							        elementAttr: { title: "Eliminar" },
							        onClick: function () {
							            //Eliminar
							            LoadSwalConfirm('error', 'Proceso', '¿Desea eliminar el registro ' + options.data.StrIdDescuento + '?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.EliminarDescuentos, options.data.StrIdDescuento);
							        }
							    }).removeClass("dx-button dx-button-normal dx-widget")
					    )
						    .append($(""))
						    .appendTo(container);
			        }
			    },
				{
				    caption: 'Código',
				    dataType: 'string',
				    dataField: 'StrIdDescuento'
				},
                {
                    caption: 'Descripción',
                    dataType: 'string',
                    dataField: 'StrDescripcion'
                },
                {
                    caption: 'Descuento',
                    dataField: 'IntPorDescuento',
                    format: {
                        type: "percent",
                        precision: ptro_gen_porcentaje_decimales,
                    },
                },
            ]
        });
    }

    //Eliminar Descuentos
    $rootScope.EliminarDescuentos = function (Descuentos) {
        SrvDescuentos.Eliminar(Descuentos).then(function (data) {
            AlmacenDescuentos.push([{
                type: "remove",
                key: Descuentos
            }]);

            DevExpress.ui.notify("Registro eliminado con éxito", 'success', 3000);
        });
    }

    // Botón actualizar
    $("#BtnActualizarDescuentos").dxButton({
        icon: "refresh", elementAttr: { title: "Actualizar" },
        onClick: function (e) {
            Maestro_Descuentos_Obtener();
        }
    });

    //Carga los Datos al array
    $rootScope.cargarDescuentos = function (data) {
        if (data != "") {
            data.forEach(function (d) {
                Descuentos_Storage = d;
                AlmacenDescuentos.push([{ type: "insert", data: Descuentos_Storage }]);
            });
        }
        //$("#gridDescuentos").dxDataGrid("instance").refresh();
    }
});

//Controlador de gestión de la Descuentos
app.controller('GestionDescuentosController', function GestionDescuentosController($scope, $rootScope, $location, SrvComboTabla, SrvListaGenerica, SrvDescuentos) {

    var Datos_Descuentos_StrIdDescuento,
        Datos_Descuentos_StrDescripcion,
        Datos_Descuentos_IntPorDescuento,


		Proceso = "Nuevo";

    var ValidarGestionDescuentos = "ValidarGestionDescuentos";
    $("#validacion_Descuentos").dxValidationSummary(
	{
	    validationGroup: ValidarGestionDescuentos
	});

    // Código
    $('#txtDescuentos_StrIdDescuento').dxTextBox({
        tabIndex: codpermiso_Descuentos + '0',
        accessKey: 'Descuentos_StrIdDescuento',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Descuentos_StrIdDescuento = data.value;

            // Validar campo vacío
            if (Datos_Descuentos_StrIdDescuento == '' || Datos_Descuentos_StrIdDescuento == null) {
                $('#txtDescuentos_StrIdDescuento').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionDescuentos,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Código requerido.'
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
        //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
        onFocusOut: function (data) {
            if (Proceso == 'Nuevo') {
                MaestroExiste_v2(AlmacenDescuentos, 'StrIdDescuento', data.component._changedValue, 'Descuentos');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionDescuentos,
        validationRules: [
        {
            type: 'required',
            message: 'Código requerido.'
        },
        {
            type: "stringLength",
            max: 50,
            min: 1,
            message: "Código permite máximo 50 caracteres."
        }
        ]
    });

    $('#txtDescuentos_StrDescripcion').dxTextBox({
        tabIndex: codpermiso_Descuentos + '1',
        accessKey: 'Descuentos_StrDescripcion',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Descuentos_StrDescripcion = data.value;

            // Validar campo vacío
            if (Datos_Descuentos_StrDescripcion == '' || Datos_Descuentos_StrDescripcion == null) {
                $('#txtDescuentos_StrDescripcion').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionDescuentos
                });
            }
        },
    }).dxValidator({
        validationGroup: ValidarGestionDescuentos
    });

    $('#txtDescuentos_IntPorDescuento').dxNumberBox({
        tabIndex: codpermiso_Descuentos + '2',
        accessKey: 'Descuentos_IntPorDescuento',
        format: {
            type: "percent",
            precision: ptro_gen_porcentaje_decimales,
        },
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Descuentos_IntPorDescuento = data.value;

            // Validar campo vacío
            if (Datos_Descuentos_IntPorDescuento == '' || Datos_Descuentos_IntPorDescuento == null) {
                $('#txtDescuentos_IntPorDescuento').dxNumberBox({}).dxValidator({
                    validationGroup: ValidarGestionDescuentos
                });
            }
        },
    }).dxValidator({
        validationGroup: ValidarGestionDescuentos
    });



    // Botón Guardar
    $("#BtnGuardarDescuentos").dxButton({
        tabIndex: codpermiso_Descuentos + '3',
        icon: 'save',
        text: "Guardar",
        type: "default",
        validationGroup: ValidarGestionDescuentos,
        onClick: function (e) {

            // Validar campo vacío
            if (Datos_Descuentos_StrIdDescuento == '' || Datos_Descuentos_StrIdDescuento == null) {
                $('#txtDescuentos_StrIdDescuento').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionDescuentos,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Código requerido.'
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

            var result = e.validationGroup.validate();
            if (result.isValid) {
                GuardarDescuentos();
            }
        }
    });

    // Guardar Descuentos
    function GuardarDescuentos() {
        //Nuevo
        if (Proceso == "Nuevo") {

            if (Datos_Descuentos_IntPorDescuento == null) {
                Datos_Descuentos_IntPorDescuento = 0;
            }

            var ObjDescuentos = ({
                StrIdDescuento: Datos_Descuentos_StrIdDescuento,
                StrDescripcion: Datos_Descuentos_StrDescripcion,
                IntPorDescuento: Datos_Descuentos_IntPorDescuento

            });

            SrvDescuentos.Guardar(ObjDescuentos).then(function (data) {
                data = data.Datos;
                var NuevaDescuentos = [{
                    StrIdDescuento: data.StrIdDescuento,
                    StrDescripcion: data.StrDescripcion,
                    IntPorDescuento: data.IntPorDescuento
                }];

                CodigoDescuentosGlobal = data.StrIdDescuento;
                $rootScope.cargarDescuentos(NuevaDescuentos);
                FocoRegistro(data.StrIdDescuento);
                //$("#gridDescuentos").dxDataGrid("instance").refresh();
                //$("#gridDescuentos").dxDataGrid("instance").focus();

                DescuentosIrAConsulta();
                LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
            }
			, function (response) {
			    $('#Descuentos_StrIdDescuento').focus();
			}
			);
        }

        //Editar
        if (Proceso == "Editar") {

            var ObjDescuentos = ({
                StrIdDescuento: Datos_Descuentos_StrIdDescuento,
                StrDescripcion: Datos_Descuentos_StrDescripcion,
                IntPorDescuento: Datos_Descuentos_IntPorDescuento
            });

            SrvDescuentos.Editar(ObjDescuentos, CodigoDescuentosGlobal).then(function (data) {
                data = data.Datos;
                var DescuentosActualizada = {
                    StrIdDescuento: data.StrIdDescuento,
                    StrDescripcion: data.StrDescripcion,
                    IntPorDescuento: data.IntPorDescuento
                };

                //Si solo cambio datos de la Descuentos, entonces solo hacemos update
                AlmacenDescuentos.push([{
                    type: "update",
                    key: CodigoDescuentosGlobal,
                    data: DescuentosActualizada
                }]);

                CodigoDescuentosGlobal = data.StrIdDescuento;
                limpiarDescuentos();
                FocoRegistro(data.StrIdDescuento);
                //$("#gridDescuentos").dxDataGrid("instance").refresh();
                //$("#gridDescuentos").dxDataGrid("instance").focus();
                LoadSwalBasic('success', 'Notificación', 'Registro actualizado correctamente.', 'btn btn-success', 'Aceptar');

                DescuentosIrAConsulta();
            }, function (response) {
                $('#Descuentos_StrIdDescuento').focus();
            });
        }

    }

    function FocoRegistro(registro) {
        setTimeout(function () {
            $("#gridDescuentos").dxDataGrid({ focusedRowKey: registro });
        }, 500);
    }

    //Nuevo
    $rootScope.nuevaDescuentos = function () {
        // Limpiar formulario
        limpiarDescuentos();

        Proceso = "Nuevo";

        $('input[accesskey="Descuentos_StrIdDescuento"]').attr('id', 'Descuentos_StrIdDescuento');
        $('#Descuentos_StrIdDescuento').focus();

    }

    //Editar
    $rootScope.editarDescuentos = function (data) {
        CodigoDescuentosGlobal = data.StrIdDescuento;
        //MODIFICAR EL SEGUNDO PARAMETRO SEGUN SEA EL CASO (BLOQUEO)
        Set_Descuentos_StrIdDescuento(data.StrIdDescuento, true);
        Set_Descuentos_StrDescripcion(data.StrDescripcion, false);
        Set_Descuentos_IntPorDescuento(data.IntPorDescuento, false);


        Proceso = "Editar";

        //MODIFICAR "CONTROLADOR_CAMPO" por el campo siguiente que debe tener el focus al editar
        $('input[accesskey="Descuentos_StrDescripcion"]').attr('id', 'Descuentos_StrDescripcion');
        $('#Descuentos_StrDescripcion').focus();

    }

    // Función para limpiar el formulario de Descuentos
    limpiarDescuentos = function () {
        //AGREGAR EL PARAMETRO FALSE SI SE DESEA DESBLOQUEAR
        Set_Descuentos_StrIdDescuento('', false);
        Set_Descuentos_StrDescripcion('', false);
        Set_Descuentos_IntPorDescuento('', false);


        Proceso = "Nuevo";
        $('.validation-summary-errors').remove();
    }

    $("#BtnCancelarDescuentos").dxButton({
        tabIndex: codpermiso_Descuentos + '4',
        icon: "close",
        text: "Cerrar",
        type: "normal",
        onClick: function (e) {
            DescuentosIrAConsulta();
        }
    });

    document.addEventListener('keyup', function (evt) {
        //Validamos tecla F2 para actualizar
        if (evt.key == 'F2' && Editar == "visibility") {
            //Validamos si la clave primaria del maestro esta llena
            if (CodigoDescuentosGlobal != undefined && CodigoDescuentosGlobal != "") {
                AlmacenDescuentos.byKey(CodigoDescuentosGlobal).done(function (data) {
                    DescuentosIrAGestion();
                    $rootScope.editarDescuentos(data);
                }).fail(function (error) {
                    console.log(error);
                });
            }
        }
    });
});

// Funciones para asignar valores a los campos
function Set_Descuentos_StrIdDescuento(StrIdDescuento_Descuentos, deshabilitado) {
    $('#txtDescuentos_StrIdDescuento').dxTextBox({ value: StrIdDescuento_Descuentos, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Descuentos_StrDescripcion(StrDescripcion_Descuentos, deshabilitado) {
    $('#txtDescuentos_StrDescripcion').dxTextBox({ value: StrDescripcion_Descuentos, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Descuentos_IntPorDescuento(IntPorDescuento_Descuentos, deshabilitado) {
    $('#txtDescuentos_IntPorDescuento').dxNumberBox({ value: IntPorDescuento_Descuentos, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}


// Mostrar lista de Descuentos
function DescuentosIrAConsulta() {
    $("#PnlGridDescuentos").show();
    $("#PnlGestionDescuentos").hide();
}

// Mostrar formulario de gestión de Descuentos
function DescuentosIrAGestion() {
    $("#PnlGridDescuentos").hide();
    $("#PnlGestionDescuentos").show();
}