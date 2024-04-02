
//DevExpress.localization.locale(navigator.language);

var Versiones = [];
var Agregar = false;
var Editar = false;
var Eliminar = false;
var CodigoVersionesGlobal;
//MODIFICAR CODIGO DE PERMISO SEGUN EL CASO
var codpermiso_Versiones = "2710708";

Versiones_Storage = [];
AlmacenVersiones = new DevExpress.data.ArrayStore({
    key: "StrIdVersion",
    data: Versiones_Storage
});

app.controller('ConsultaVersionesController', function ConsultaVersionesController($scope, $rootScope, $location, SrvVersiones) {

    Maestro_Versiones_Obtener();

    function Maestro_Versiones_Obtener() {

        $("#gridVersiones").dxDataGrid({});
        Versiones_Storage = [];
        AlmacenVersiones = new DevExpress.data.ArrayStore({
            key: "StrIdVersion",
            data: Versiones_Storage,
            onPush: function (changes) {
                $("#gridVersiones").dxDataGrid("instance").refresh();
            },
        });
        SrvVersiones.Obtener().then(function (response) {
            $rootScope.consultarVersiones(response);
        });
    }

    $scope.CodigoVersiones;
    //Consultar Versiones
    $rootScope.consultarVersiones = function (data) {

        Agregar = data.Ingresar;
        Editar = data.Editar;
        Eliminar = data.Eliminar;

        data = data.Datos;
        Versiones = data;
        $rootScope.cargarVersiones(Versiones);
        $("#gridVersiones").dxDataGrid({
            dataSource: {
                store: AlmacenVersiones,
                reshapeOnPush: true,
                pushAggregationTimeout: 100,
            },
            "export": {
                enabled: true,
                fileName: "Versiones",
                id: "BtnExportar",
                allowExportSelectedData: false, texts: { exportAll: "Exportar a Excel" }
            },
            rowAlternationEnabled: true,
            showRowLines: true,
            showColumnLines: true,
            showBorders: true,
            focusedRowEnabled: true,
            key: ["StrIdVersion"],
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
                            Maestro_Versiones_Obtener();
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
				            VersionesIrAGestion();
				            $rootScope.nuevaVersiones();
				        }
				    }
				})
            },
            onFocusedRowChanged: function (e) {
                try {
                    CodigoVersionesGlobal = e.row.key;
                } catch (e) {
                    $("#gridVersiones").dxDataGrid("instance").refresh();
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
							            VersionesIrAGestion();
							            $rootScope.editarVersiones(options.data);
							        }
							    }).removeClass("dx-button dx-button-normal dx-widget")
					    )
					    .append(
							    $("<a style='display: inline-block; text-decoration: none; visibility:" + Eliminar + "' class='dx-link dx-link-delete dx-icon-trash'></a>&nbsp;&nbsp;").dxButton({
							        elementAttr: { title: "Eliminar" },
							        elementAttr: { title: "Eliminar" },
							        onClick: function () {
							            //Eliminar
							            LoadSwalConfirm('error', 'Proceso', '¿Desea eliminar el registro ' + options.data.StrIdVersion + '?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.EliminarVersiones, options.data.StrIdVersion);
							        }
							    }).removeClass("dx-button dx-button-normal dx-widget")
					    )
						    .append($(""))
						    .appendTo(container);
			        }
			    },
				{
				    caption: 'Código',
				    dataField: 'StrIdVersion'
				},
                {
                    caption: 'Descripcion',
                    dataField: 'StrDescripcion'
                },
                {
                    caption: 'Fecha',
                    dataField: 'DatFecha'
                },
                {
                    caption: 'Estado',
                    dataField: 'IntEstado'
                },
                {
                    caption: 'Visibilidad',
                    dataField: 'IntVisibilidad'
                },
            ]
        });
    }

    //Eliminar Versiones
    $rootScope.EliminarVersiones = function (Versiones) {
        SrvVersiones.Eliminar(Versiones).then(function (data) {
            AlmacenVersiones.push([{
                type: "remove",
                key: Versiones
            }]);

            DevExpress.ui.notify("Registro eliminado con éxito", 'success', 3000);
        });
    }

    // Botón actualizar
    $("#BtnActualizarVersiones").dxButton({
        icon: "refresh", elementAttr: { title: "Actualizar" },
        onClick: function (e) {
            Maestro_Versiones_Obtener();
        }
    });

    //Carga los Datos al array
    $rootScope.cargarVersiones = function (data) {
        if (data != "") {
            data.forEach(function (d) {
                Versiones_Storage = d;
                AlmacenVersiones.push([{ type: "insert", data: Versiones_Storage }]);
            });
        }
        //$("#gridVersiones").dxDataGrid("instance").refresh();
    }
});

//Controlador de gestión de la Versiones
app.controller('GestionVersionesController', function GestionVersionesController($scope, $rootScope, $location, SrvComboTabla, SrvListaGenerica, SrvVersiones) {

    var Datos_Versiones_StrIdVersion,
Datos_Versiones_StrDescripcion,
Datos_Versiones_IntEstado,
Datos_Versiones_IntVisibilidad,
Datos_Versiones_DatFecha,


		Proceso = "Nuevo";

    var ValidarGestionVersiones = "ValidarGestionVersiones";
    $("#validacion_Versiones").dxValidationSummary(
	{
	    validationGroup: ValidarGestionVersiones
	});

    // Código
    $('#txtVersiones_StrIdVersion').dxTextBox({
        tabIndex: codpermiso_Versiones + '0',
        accessKey: 'Versiones_StrIdVersion',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Versiones_StrIdVersion = data.value;

            // Validar campo vacío
            if (Datos_Versiones_StrIdVersion == '' || Datos_Versiones_StrIdVersion == null) {
                $('#txtVersiones_StrIdVersion').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionVersiones,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'StrIdVersion requerido(a)'
                    },
                    ]
                });
            }
        },
        //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
        onFocusOut: function (data) {
            if (Proceso == 'Nuevo') {
                MaestroExiste_v2(AlmacenVersiones, 'StrIdVersion', data.component._changedValue, 'Versiones');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionVersiones,
        validationRules: [
        {
            type: 'required',
            message: 'StrIdVersion requerido(a)'
        },
        ]
    });

    $('#txtVersiones_StrDescripcion').dxTextBox({
        tabIndex: codpermiso_Versiones + '1',
        accessKey: 'Versiones_StrDescripcion',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Versiones_StrDescripcion = data.value;

            // Validar campo vacío
            if (Datos_Versiones_StrDescripcion == '' || Datos_Versiones_StrDescripcion == null) {
                $('#txtVersiones_StrDescripcion').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionVersiones,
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
                MaestroExiste_v2(AlmacenVersiones, 'StrDescripcion', data.component._changedValue, 'Versiones');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionVersiones,
        validationRules: [
        {
            type: 'required',
            message: 'StrDescripcion requerido(a)'
        },
        ]
    });

    $('#txtVersiones_IntEstado').dxTextBox({
        tabIndex: codpermiso_Versiones + '2',
        accessKey: 'Versiones_IntEstado',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Versiones_IntEstado = data.value;

            // Validar campo vacío
            if (Datos_Versiones_IntEstado == '' || Datos_Versiones_IntEstado == null) {
                $('#txtVersiones_IntEstado').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionVersiones,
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
                MaestroExiste_v2(AlmacenVersiones, 'IntEstado', data.component._changedValue, 'Versiones');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionVersiones,
        validationRules: [
        {
            type: 'required',
            message: 'IntEstado requerido(a)'
        },
        ]
    });

    $('#txtVersiones_IntVisibilidad').dxTextBox({
        tabIndex: codpermiso_Versiones + '3',
        accessKey: 'Versiones_IntVisibilidad',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Versiones_IntVisibilidad = data.value;

            // Validar campo vacío
            if (Datos_Versiones_IntVisibilidad == '' || Datos_Versiones_IntVisibilidad == null) {
                $('#txtVersiones_IntVisibilidad').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionVersiones,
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
                MaestroExiste_v2(AlmacenVersiones, 'IntVisibilidad', data.component._changedValue, 'Versiones');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionVersiones,
        validationRules: [
        {
            type: 'required',
            message: 'IntVisibilidad requerido(a)'
        },
        ]
    });

    $('#txtVersiones_DatFecha').dxTextBox({
        tabIndex: codpermiso_Versiones + '4',
        accessKey: 'Versiones_DatFecha',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Versiones_DatFecha = data.value;

            // Validar campo vacío
            if (Datos_Versiones_DatFecha == '' || Datos_Versiones_DatFecha == null) {
                $('#txtVersiones_DatFecha').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionVersiones,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'DatFecha requerido(a)'
                    },
                    ]
                });
            }
        },
        //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
        onFocusOut: function (data) {
            if (Proceso == 'Nuevo') {
                MaestroExiste_v2(AlmacenVersiones, 'DatFecha', data.component._changedValue, 'Versiones');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionVersiones,
        validationRules: [
        {
            type: 'required',
            message: 'DatFecha requerido(a)'
        },
        ]
    });



    // Botón Guardar
    $("#BtnGuardarVersiones").dxButton({
        tabIndex: codpermiso_Versiones + '5',
        icon: 'save',
        text: "Guardar",
        type: "default",
        validationGroup: ValidarGestionVersiones,
        onClick: function (e) {
            // Validar campo vacío
            if (Datos_Versiones_StrIdVersion == '' || Datos_Versiones_StrIdVersion == null) {
                $('#txtVersiones_StrIdVersion').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionVersiones,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'StrIdVersion requerido(a)'
                    },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_Versiones_StrDescripcion == '' || Datos_Versiones_StrDescripcion == null) {
                $('#txtVersiones_StrDescripcion').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionVersiones,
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
            if (Datos_Versiones_IntEstado == '' || Datos_Versiones_IntEstado == null) {
                $('#txtVersiones_IntEstado').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionVersiones,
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
            if (Datos_Versiones_IntVisibilidad == '' || Datos_Versiones_IntVisibilidad == null) {
                $('#txtVersiones_IntVisibilidad').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionVersiones,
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
            if (Datos_Versiones_DatFecha == '' || Datos_Versiones_DatFecha == null) {
                $('#txtVersiones_DatFecha').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionVersiones,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'DatFecha requerido(a)'
                    },
                    ]
                });
            }



            var result = e.validationGroup.validate();
            if (result.isValid) {
                GuardarVersiones();
            }
        }
    });

    // Guardar Versiones
    function GuardarVersiones() {
        //Nuevo
        if (Proceso == "Nuevo") {

            var ObjVersiones = ({
                StrIdVersion: Datos_Versiones_StrIdVersion,
                StrDescripcion: Datos_Versiones_StrDescripcion,
                IntEstado: Datos_Versiones_IntEstado,
                IntVisibilidad: Datos_Versiones_IntVisibilidad,
                DatFecha: Datos_Versiones_DatFecha,

            });

            SrvVersiones.Guardar(ObjVersiones).then(function (data) {
                data = data.Datos;
                var NuevaVersiones = [{
                    StrIdVersion: data.StrIdVersion,
                    StrDescripcion: data.StrDescripcion,
                    IntEstado: data.IntEstado,
                    IntVisibilidad: data.IntVisibilidad,
                    DatFecha: data.DatFecha,

                }];

                CodigoVersionesGlobal = data.StrIdVersion;
                $rootScope.cargarVersiones(NuevaVersiones);
                FocoRegistro(data.StrIdVersion);
                //$("#gridVersiones").dxDataGrid("instance").refresh();
                //$("#gridVersiones").dxDataGrid("instance").focus();

                VersionesIrAConsulta();
                LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
            }
			, function (response) {
			    $('#Versiones_StrIdVersion').focus();
			}
			);
        }

        //Editar
        if (Proceso == "Editar") {

            var ObjVersiones = ({
                StrIdVersion: Datos_Versiones_StrIdVersion,
                StrDescripcion: Datos_Versiones_StrDescripcion,
                IntEstado: Datos_Versiones_IntEstado,
                IntVisibilidad: Datos_Versiones_IntVisibilidad,
                DatFecha: Datos_Versiones_DatFecha,

            });

            SrvVersiones.Editar(ObjVersiones, CodigoVersionesGlobal).then(function (data) {
                data = data.Datos;
                var VersionesActualizada = {
                    StrIdVersion: data.StrIdVersion,
                    StrDescripcion: data.StrDescripcion,
                    IntEstado: data.IntEstado,
                    IntVisibilidad: data.IntVisibilidad,
                    DatFecha: data.DatFecha,

                };

                //Si solo cambio datos de la Versiones, entonces solo hacemos update
                AlmacenVersiones.push([{
                    type: "update",
                    key: CodigoVersionesGlobal,
                    data: VersionesActualizada
                }]);

                CodigoVersionesGlobal = data.StrIdVersion;
                limpiarVersiones();
                FocoRegistro(data.StrIdVersion);
                //$("#gridVersiones").dxDataGrid("instance").refresh();
                //$("#gridVersiones").dxDataGrid("instance").focus();
                LoadSwalBasic('success', 'Notificación', 'Registro actualizado correctamente.', 'btn btn-success', 'Aceptar');

                VersionesIrAConsulta();
            }, function (response) {
                $('#Versiones_StrIdVersion').focus();
            });
        }

    }

    function FocoRegistro(registro) {
        setTimeout(function () {
            $("#gridVersiones").dxDataGrid({ focusedRowKey: registro });
        }, 500);
    }

    //Nuevo
    $rootScope.nuevaVersiones = function () {
        // Limpiar formulario
        limpiarVersiones();

        Proceso = "Nuevo";

        $('input[accesskey="Versiones_StrIdVersion"]').attr('id', 'Versiones_StrIdVersion');
        $('#Versiones_StrIdVersion').focus();

    }

    //Editar
    $rootScope.editarVersiones = function (data) {
        CodigoVersionesGlobal = data.StrIdVersion;
        //MODIFICAR EL SEGUNDO PARAMETRO SEGUN SEA EL CASO (BLOQUEO)
        Set_Versiones_StrIdVersion(data.StrIdVersion, true);
        Set_Versiones_StrDescripcion(data.StrDescripcion, true);
        Set_Versiones_IntEstado(data.IntEstado, true);
        Set_Versiones_IntVisibilidad(data.IntVisibilidad, true);
        Set_Versiones_DatFecha(data.DatFecha, true);


        Proceso = "Editar";

        //MODIFICAR "CONTROLADOR_CAMPO" por el campo siguiente que debe tener el focus al editar
        $('input[accesskey="CONTROLADOR_CAMPO"]').attr('id', 'CONTROLADOR_CAMPO');
        $('#CONTROLADOR_CAMPO').focus();

    }

    // Función para limpiar el formulario de Versiones
    limpiarVersiones = function () {
        //AGREGAR EL PARAMETRO FALSE SI SE DESEA DESBLOQUEAR
        Set_Versiones_StrIdVersion('', false);
        Set_Versiones_StrDescripcion('', false);
        Set_Versiones_IntEstado('', false);
        Set_Versiones_IntVisibilidad('', false);
        Set_Versiones_DatFecha('', false);


        Proceso = "Nuevo";
        $('.validation-summary-errors').remove();
    }

    $("#BtnCancelarVersiones").dxButton({
        tabIndex: codpermiso_Versiones + '6',
        icon: "close",
        text: "Cerrar",
        type: "normal",
        onClick: function (e) {
            VersionesIrAConsulta();
        }
    });

    document.addEventListener('keyup', function (evt) {
        //Validamos tecla F2 para actualizar
        if (evt.key == 'F2' && Editar == "visibility") {
            //Validamos si la clave primaria del maestro esta llena
            if (CodigoVersionesGlobal != undefined && CodigoVersionesGlobal != "") {
                AlmacenVersiones.byKey(CodigoVersionesGlobal).done(function (data) {
                    VersionesIrAGestion();
                    $rootScope.editarVersiones(data);
                }).fail(function (error) {
                    console.log(error);
                });
            }
        }
    });
});

// Funciones para asignar valores a los campos
function Set_Versiones_StrIdVersion(StrIdVersion_Versiones, deshabilitado) {
    $('#txtVersiones_StrIdVersion').dxTextBox({ value: StrIdVersion_Versiones, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Versiones_StrDescripcion(StrDescripcion_Versiones, deshabilitado) {
    $('#txtVersiones_StrDescripcion').dxTextBox({ value: StrDescripcion_Versiones, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Versiones_IntEstado(IntEstado_Versiones, deshabilitado) {
    $('#txtVersiones_IntEstado').dxTextBox({ value: IntEstado_Versiones, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Versiones_IntVisibilidad(IntVisibilidad_Versiones, deshabilitado) {
    $('#txtVersiones_IntVisibilidad').dxTextBox({ value: IntVisibilidad_Versiones, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Versiones_DatFecha(DatFecha_Versiones, deshabilitado) {
    $('#txtVersiones_DatFecha').dxTextBox({ value: DatFecha_Versiones, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}



// Mostrar lista de Versiones
function VersionesIrAConsulta() {
    $("#PnlGridVersiones").show();
    $("#PnlGestionVersiones").hide();
}

// Mostrar formulario de gestión de Versiones
function VersionesIrAGestion() {
    $("#PnlGridVersiones").hide();
    $("#PnlGestionVersiones").show();
}
