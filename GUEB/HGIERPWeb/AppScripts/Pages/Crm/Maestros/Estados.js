
//DevExpress.localization.locale(navigator.language);

var Estado = [];
var Agregar = false;
var Editar = false;
var Eliminar = false;
var CodigoEstadoGlobal;
//MODIFICAR CODIGO DE PERMISO SEGUN EL CASO
var codpermiso_Estado = "1";

Estado_Storage = [];
AlmacenEstado = new DevExpress.data.ArrayStore({
    key: "IntIdEstado",
    data: Estado_Storage
});

app.controller('ConsultaEstadosController', function ConsultaEstadosController($scope, $rootScope, $location, SrvEstados) {

    Maestro_Estado_Obtener();

    function Maestro_Estado_Obtener() {

        $("#gridEstados").dxDataGrid({});
        Estado_Storage = [];
        AlmacenEstado = new DevExpress.data.ArrayStore({
            key: "IntIdEstado",
            data: Estado_Storage,
            onPush: function (changes) {
                $("#gridEstados").dxDataGrid("instance").refresh();
            },
        });
        SrvEstados.Obtener().then(function (response) {
            $rootScope.consultarEstado(response);
        });
    }

    $scope.CodigoEstado;
    //Consultar Estado
    $rootScope.consultarEstado = function (data) {

        Agregar = data.Ingresar;
        Editar = data.Editar;
        Eliminar = data.Eliminar;

        data = data.Datos;
        Estado = data;
        $rootScope.cargarEstado(Estado);
        $("#gridEstados").dxDataGrid({
            dataSource: {
                store: AlmacenEstado,
                reshapeOnPush: true,
                pushAggregationTimeout: 100,
            },
            "export": {
                enabled: true,
                fileName: "Estado",
                id: "BtnExportar",
                allowExportSelectedData: false, texts: { exportAll: "Exportar a Excel" }
            },
            rowAlternationEnabled: true,
            showRowLines: true,
            showColumnLines: true,
            showBorders: true,
            focusedRowEnabled: true,
            key: ["IntIdEstado"],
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
                            Maestro_Estado_Obtener();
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
				            EstadoIrAGestion();
				            $rootScope.nuevaEstado();
				        }
				    }
				})
            },
            onFocusedRowChanged: function (e) {
                try {
                    CodigoEstadoGlobal = e.row.key;
                } catch (e) {
                    $("#gridEstados").dxDataGrid("instance").refresh();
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
							            EstadoIrAGestion();
							            $rootScope.editarEstado(options.data);
							        }
							    }).removeClass("dx-button dx-button-normal dx-widget")
					    )
					    .append(
							    $("<a style='display: inline-block; text-decoration: none; visibility:" + Eliminar + "' class='dx-link dx-link-delete dx-icon-trash'></a>&nbsp;&nbsp;").dxButton({
							        elementAttr: { title: "Eliminar" },
							        elementAttr: { title: "Eliminar" },
							        onClick: function () {
							            //Eliminar
							            LoadSwalConfirm('error', 'Proceso', '¿Desea eliminar el registro ' + options.data.IntIdEstado + '?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.EliminarEstado, options.data.IntIdEstado);
							        }
							    }).removeClass("dx-button dx-button-normal dx-widget")
					    )
						    .append($(""))
						    .appendTo(container);
			        }
			    },
				{
				    caption: 'IntIdEstado',
				    dataField: 'IntIdEstado'
				},
                {
                    caption: 'StrDescripcion',
                    dataField: 'StrDescripcion'
                },
                {
                    caption: 'IntEstado',
                    dataField: 'IntEstado'
                },
                {
                    caption: 'IntVisibilidad',
                    dataField: 'IntVisibilidad'
                },
                {
                    caption: 'IntEditar',
                    dataField: 'IntEditar'
                },
                {
                    caption: 'IntFecha',
                    dataField: 'IntFecha'
                },
                {
                    caption: 'IntColor',
                    dataField: 'IntColor'
                },

            ]
        });
    }

    //Eliminar Estado
    $rootScope.EliminarEstado = function (Estado) {
        SrvEstados.Eliminar(Estado).then(function (data) {
            AlmacenEstado.push([{
                type: "remove",
                key: Estado
            }]);

            DevExpress.ui.notify("Registro eliminado con éxito", 'success', 3000);
        });
    }

    // Botón actualizar
    $("#BtnActualizarEstado").dxButton({
        icon: "refresh", elementAttr: { title: "Actualizar" },
        onClick: function (e) {
            Maestro_Estado_Obtener();
        }
    });

    //Carga los Datos al array
    $rootScope.cargarEstado = function (data) {
        if (data != "") {
            data.forEach(function (d) {
                Estado_Storage = d;
                AlmacenEstado.push([{ type: "insert", data: Estado_Storage }]);
            });
        }
        //$("#gridEstados").dxDataGrid("instance").refresh();
    }
});

//Controlador de gestión de la Estado
app.controller('GestionEstadosController', function GestionEstadosController($scope, $rootScope, $location, SrvComboTabla, SrvListaGenerica, SrvEstados) {

    var Datos_Estado_IntIdEstado,
        Datos_Estado_StrDescripcion,
        Datos_Estado_IntEstado,
        Datos_Estado_IntVisibilidad,
        Datos_Estado_IntEditar,
        Datos_Estado_IntFecha,
        Datos_Estado_IntColor,


		Proceso = "Nuevo";

    var ValidarGestionEstado = "ValidarGestionEstado";
    $("#validacion_Estado").dxValidationSummary(
	{
	    validationGroup: ValidarGestionEstado
	});

    // Código
    $('#txtEstado_IntIdEstado').dxTextBox({
        tabIndex: codpermiso_Estado + '0',
        accessKey: 'Estado_IntIdEstado',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Estado_IntIdEstado = data.value;

            // Validar campo vacío
            if (Datos_Estado_IntIdEstado == '' || Datos_Estado_IntIdEstado == null) {
                $('#txtEstado_IntIdEstado').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionEstado,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'IntIdEstado requerido(a)'
                    },
                    ]
                });
            }
        },
        //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
        onFocusOut: function (data) {
            if (Proceso == 'Nuevo') {
                MaestroExiste_v2(AlmacenEstado, 'IntIdEstado', data.component._changedValue, 'Estado');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionEstado,
        validationRules: [
        {
            type: 'required',
            message: 'IntIdEstado requerido(a)'
        },
        ]
    });

    $('#txtEstado_StrDescripcion').dxTextBox({
        tabIndex: codpermiso_Estado + '1',
        accessKey: 'Estado_StrDescripcion',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Estado_StrDescripcion = data.value;

            // Validar campo vacío
            if (Datos_Estado_StrDescripcion == '' || Datos_Estado_StrDescripcion == null) {
                $('#txtEstado_StrDescripcion').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionEstado,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'StrDescripcion requerido(a)'
                    },
                    ]
                });
            }
        },
        //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
        onFocusOut: function (data) {
            if (Proceso == 'Nuevo') {
                MaestroExiste_v2(AlmacenEstado, 'StrDescripcion', data.component._changedValue, 'Estado');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionEstado,
        validationRules: [
        {
            type: 'required',
            message: 'StrDescripcion requerido(a)'
        },
        ]
    });

    $('#txtEstado_IntEstado').dxTextBox({
        tabIndex: codpermiso_Estado + '2',
        accessKey: 'Estado_IntEstado',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Estado_IntEstado = data.value;

            // Validar campo vacío
            if (Datos_Estado_IntEstado == '' || Datos_Estado_IntEstado == null) {
                $('#txtEstado_IntEstado').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionEstado,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'IntEstado requerido(a)'
                    },
                    ]
                });
            }
        },
        //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
        onFocusOut: function (data) {
            if (Proceso == 'Nuevo') {
                MaestroExiste_v2(AlmacenEstado, 'IntEstado', data.component._changedValue, 'Estado');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionEstado,
        validationRules: [
        {
            type: 'required',
            message: 'IntEstado requerido(a)'
        },
        ]
    });

    $('#txtEstado_IntVisibilidad').dxTextBox({
        tabIndex: codpermiso_Estado + '3',
        accessKey: 'Estado_IntVisibilidad',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Estado_IntVisibilidad = data.value;

            // Validar campo vacío
            if (Datos_Estado_IntVisibilidad == '' || Datos_Estado_IntVisibilidad == null) {
                $('#txtEstado_IntVisibilidad').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionEstado,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'IntVisibilidad requerido(a)'
                    },
                    ]
                });
            }
        },
        //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
        onFocusOut: function (data) {
            if (Proceso == 'Nuevo') {
                MaestroExiste_v2(AlmacenEstado, 'IntVisibilidad', data.component._changedValue, 'Estado');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionEstado,
        validationRules: [
        {
            type: 'required',
            message: 'IntVisibilidad requerido(a)'
        },
        ]
    });

    $('#txtEstado_IntEditar').dxTextBox({
        tabIndex: codpermiso_Estado + '4',
        accessKey: 'Estado_IntEditar',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Estado_IntEditar = data.value;

            // Validar campo vacío
            if (Datos_Estado_IntEditar == '' || Datos_Estado_IntEditar == null) {
                $('#txtEstado_IntEditar').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionEstado,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'IntEditar requerido(a)'
                    },
                    ]
                });
            }
        },
        //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
        onFocusOut: function (data) {
            if (Proceso == 'Nuevo') {
                MaestroExiste_v2(AlmacenEstado, 'IntEditar', data.component._changedValue, 'Estado');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionEstado,
        validationRules: [
        {
            type: 'required',
            message: 'IntEditar requerido(a)'
        },
        ]
    });

    $('#txtEstado_IntFecha').dxTextBox({
        tabIndex: codpermiso_Estado + '5',
        accessKey: 'Estado_IntFecha',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Estado_IntFecha = data.value;

            // Validar campo vacío
            if (Datos_Estado_IntFecha == '' || Datos_Estado_IntFecha == null) {
                $('#txtEstado_IntFecha').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionEstado,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'IntFecha requerido(a)'
                    },
                    ]
                });
            }
        },
        //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
        onFocusOut: function (data) {
            if (Proceso == 'Nuevo') {
                MaestroExiste_v2(AlmacenEstado, 'IntFecha', data.component._changedValue, 'Estado');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionEstado,
        validationRules: [
        {
            type: 'required',
            message: 'IntFecha requerido(a)'
        },
        ]
    });

    $('#txtEstado_IntColor').dxTextBox({
        tabIndex: codpermiso_Estado + '6',
        accessKey: 'Estado_IntColor',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Estado_IntColor = data.value;

            // Validar campo vacío
            if (Datos_Estado_IntColor == '' || Datos_Estado_IntColor == null) {
                $('#txtEstado_IntColor').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionEstado,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'IntColor requerido(a)'
                    },
                    ]
                });
            }
        },
        //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
        onFocusOut: function (data) {
            if (Proceso == 'Nuevo') {
                MaestroExiste_v2(AlmacenEstado, 'IntColor', data.component._changedValue, 'Estado');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionEstado,
        validationRules: [
        {
            type: 'required',
            message: 'IntColor requerido(a)'
        },
        ]
    });



    // Botón Guardar
    $("#BtnGuardarEstado").dxButton({
        tabIndex: codpermiso_Estado + '7',
        icon: 'save',
        text: "Guardar",
        type: "default",
        validationGroup: ValidarGestionEstado,
        onClick: function (e) {
            // Validar campo vacío
            if (Datos_Estado_IntIdEstado == '' || Datos_Estado_IntIdEstado == null) {
                $('#txtEstado_IntIdEstado').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionEstado,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'IntIdEstado requerido(a)'
                    },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_Estado_StrDescripcion == '' || Datos_Estado_StrDescripcion == null) {
                $('#txtEstado_StrDescripcion').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionEstado,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'StrDescripcion requerido(a)'
                    },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_Estado_IntEstado == '' || Datos_Estado_IntEstado == null) {
                $('#txtEstado_IntEstado').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionEstado,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'IntEstado requerido(a)'
                    },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_Estado_IntVisibilidad == '' || Datos_Estado_IntVisibilidad == null) {
                $('#txtEstado_IntVisibilidad').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionEstado,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'IntVisibilidad requerido(a)'
                    },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_Estado_IntEditar == '' || Datos_Estado_IntEditar == null) {
                $('#txtEstado_IntEditar').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionEstado,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'IntEditar requerido(a)'
                    },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_Estado_IntFecha == '' || Datos_Estado_IntFecha == null) {
                $('#txtEstado_IntFecha').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionEstado,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'IntFecha requerido(a)'
                    },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_Estado_IntColor == '' || Datos_Estado_IntColor == null) {
                $('#txtEstado_IntColor').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionEstado,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'IntColor requerido(a)'
                    },
                    ]
                });
            }



            var result = e.validationGroup.validate();
            if (result.isValid) {
                GuardarEstado();
            }
        }
    });

    // Guardar Estado
    function GuardarEstado() {
        //Nuevo
        if (Proceso == "Nuevo") {

            var ObjEstado = ({
                IntIdEstado: Datos_Estado_IntIdEstado,
                StrDescripcion: Datos_Estado_StrDescripcion,
                IntEstado: Datos_Estado_IntEstado,
                IntVisibilidad: Datos_Estado_IntVisibilidad,
                IntEditar: Datos_Estado_IntEditar,
                IntFecha: Datos_Estado_IntFecha,
                IntColor: Datos_Estado_IntColor,

            });

            SrvEstados.Guardar(ObjEstado).then(function (data) {
                data = data.Datos;
                var NuevaEstado = [{
                    IntIdEstado: data.IntIdEstado,
                    StrDescripcion: data.StrDescripcion,
                    IntEstado: data.IntEstado,
                    IntVisibilidad: data.IntVisibilidad,
                    IntEditar: data.IntEditar,
                    IntFecha: data.IntFecha,
                    IntColor: data.IntColor,

                }];

                CodigoEstadoGlobal = data.IntIdEstado;
                $rootScope.cargarEstado(NuevaEstado);
                FocoRegistro(data.IntIdEstado);
                //$("#gridEstados").dxDataGrid("instance").refresh();
                //$("#gridEstados").dxDataGrid("instance").focus();

                EstadoIrAConsulta();
                LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
            }
			, function (response) {
			    $('#Estado_IntIdEstado').focus();
			}
			);
        }

        //Editar
        if (Proceso == "Editar") {

            var ObjEstado = ({
                IntIdEstado: Datos_Estado_IntIdEstado,
                StrDescripcion: Datos_Estado_StrDescripcion,
                IntEstado: Datos_Estado_IntEstado,
                IntVisibilidad: Datos_Estado_IntVisibilidad,
                IntEditar: Datos_Estado_IntEditar,
                IntFecha: Datos_Estado_IntFecha,
                IntColor: Datos_Estado_IntColor,

            });

            SrvEstados.Editar(ObjEstado, CodigoEstadoGlobal).then(function (data) {
                data = data.Datos;
                var EstadoActualizada = {
                    IntIdEstado: data.IntIdEstado,
                    StrDescripcion: data.StrDescripcion,
                    IntEstado: data.IntEstado,
                    IntVisibilidad: data.IntVisibilidad,
                    IntEditar: data.IntEditar,
                    IntFecha: data.IntFecha,
                    IntColor: data.IntColor,

                };

                //Si solo cambio datos de la Estado, entonces solo hacemos update
                AlmacenEstado.push([{
                    type: "update",
                    key: CodigoEstadoGlobal,
                    data: EstadoActualizada
                }]);

                CodigoEstadoGlobal = data.IntIdEstado;
                limpiarEstado();
                FocoRegistro(data.IntIdEstado);
                //$("#gridEstados").dxDataGrid("instance").refresh();
                //$("#gridEstados").dxDataGrid("instance").focus();
                LoadSwalBasic('success', 'Notificación', 'Registro actualizado correctamente.', 'btn btn-success', 'Aceptar');

                EstadoIrAConsulta();
            }, function (response) {
                $('#Estado_IntIdEstado').focus();
            });
        }

    }

    function FocoRegistro(registro) {
        setTimeout(function () {
            $("#gridEstados").dxDataGrid({ focusedRowKey: registro });
        }, 500);
    }

    //Nuevo
    $rootScope.nuevaEstado = function () {
        // Limpiar formulario
        limpiarEstado();

        Proceso = "Nuevo";

        $('input[accesskey="Estado_IntIdEstado"]').attr('id', 'Estado_IntIdEstado');
        $('#Estado_IntIdEstado').focus();

    }

    //Editar
    $rootScope.editarEstado = function (data) {
        CodigoEstadoGlobal = data.IntIdEstado;
        //MODIFICAR EL SEGUNDO PARAMETRO SEGUN SEA EL CASO (BLOQUEO)
        Set_Estado_IntIdEstado(data.IntIdEstado, true);
        Set_Estado_StrDescripcion(data.StrDescripcion, true);
        Set_Estado_IntEstado(data.IntEstado, true);
        Set_Estado_IntVisibilidad(data.IntVisibilidad, true);
        Set_Estado_IntEditar(data.IntEditar, true);
        Set_Estado_IntFecha(data.IntFecha, true);
        Set_Estado_IntColor(data.IntColor, true);


        Proceso = "Editar";

        //MODIFICAR "CONTROLADOR_CAMPO" por el campo siguiente que debe tener el focus al editar
        $('input[accesskey="CONTROLADOR_CAMPO"]').attr('id', 'CONTROLADOR_CAMPO');
        $('#CONTROLADOR_CAMPO').focus();

    }

    // Función para limpiar el formulario de Estado
    limpiarEstado = function () {
        //AGREGAR EL PARAMETRO FALSE SI SE DESEA DESBLOQUEAR
        Set_Estado_IntIdEstado('', false);
        Set_Estado_StrDescripcion('', false);
        Set_Estado_IntEstado('', false);
        Set_Estado_IntVisibilidad('', false);
        Set_Estado_IntEditar('', false);
        Set_Estado_IntFecha('', false);
        Set_Estado_IntColor('', false);


        Proceso = "Nuevo";
        $('.validation-summary-errors').remove();
    }

    $("#BtnCancelarEstado").dxButton({
        tabIndex: codpermiso_Estado + '8',
        icon: "close",
        text: "Cerrar",
        type: "normal",
        onClick: function (e) {
            EstadoIrAConsulta();
        }
    });

    document.addEventListener('keyup', function (evt) {
        //Validamos tecla F2 para actualizar
        if (evt.key == 'F2' && Editar == "visibility") {
            //Validamos si la clave primaria del maestro esta llena
            if (CodigoEstadoGlobal != undefined && CodigoEstadoGlobal != "") {
                AlmacenEstado.byKey(CodigoEstadoGlobal).done(function (data) {
                    EstadoIrAGestion();
                    $rootScope.editarEstado(data);
                }).fail(function (error) {
                    console.log(error);
                });
            }
        }
    });
});

// Funciones para asignar valores a los campos
function Set_Estado_IntIdEstado(IntIdEstado_Estado, deshabilitado) {
    $('#txtEstado_IntIdEstado').dxTextBox({ value: IntIdEstado_Estado, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Estado_StrDescripcion(StrDescripcion_Estado, deshabilitado) {
    $('#txtEstado_StrDescripcion').dxTextBox({ value: StrDescripcion_Estado, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Estado_IntEstado(IntEstado_Estado, deshabilitado) {
    $('#txtEstado_IntEstado').dxTextBox({ value: IntEstado_Estado, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Estado_IntVisibilidad(IntVisibilidad_Estado, deshabilitado) {
    $('#txtEstado_IntVisibilidad').dxTextBox({ value: IntVisibilidad_Estado, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Estado_IntEditar(IntEditar_Estado, deshabilitado) {
    $('#txtEstado_IntEditar').dxTextBox({ value: IntEditar_Estado, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Estado_IntFecha(IntFecha_Estado, deshabilitado) {
    $('#txtEstado_IntFecha').dxTextBox({ value: IntFecha_Estado, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Estado_IntColor(IntColor_Estado, deshabilitado) {
    $('#txtEstado_IntColor').dxTextBox({ value: IntColor_Estado, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}



// Mostrar lista de Estado
function EstadoIrAConsulta() {
    $("#PnlGridEstados").show();
    $("#PnlGestionEstados").hide();
}

// Mostrar formulario de gestión de Estado
function EstadoIrAGestion() {
    $("#PnlGridEstados").hide();
    $("#PnlGestionEstados").show();
}
