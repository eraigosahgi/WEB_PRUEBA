
//DevExpress.localization.locale(navigator.language);

var EstacionesPos = [];
var Agregar = false;
var Editar = false;
var Eliminar = false;
var CodigoEstacionesPosGlobal;

var codpermiso_EstacionesPos = "23101113";

EstacionesPos_Storage = [];
AlmacenEstacionesPos = new DevExpress.data.ArrayStore({
    key: "StrIdEstacion",
    data: EstacionesPos_Storage
});

app.controller('ConsultaEstacionesPosController', function ConsultaEstacionesPosController($scope, $rootScope, $location, SrvEstacionesPos) {

    Maestro_EstacionesPos_Obtener();

    function Maestro_EstacionesPos_Obtener() {

        $("#gridEstacionesPos").dxDataGrid({});
        EstacionesPos_Storage = [];
        AlmacenEstacionesPos = new DevExpress.data.ArrayStore({
            key: "StrIdEstacion",
            data: EstacionesPos_Storage,
            onPush: function (changes) {
                $("#gridEstacionesPos").dxDataGrid("instance").refresh();
            },
        });
        SrvEstacionesPos.Obtener().then(function (response) {
            $rootScope.consultarEstacionesPos(response);
        });
    }

    $scope.CodigoEstacionesPos;
    //Consultar EstacionesPos
    $rootScope.consultarEstacionesPos = function (data) {

        Agregar = data.Ingresar;
        Editar = data.Editar;
        Eliminar = data.Eliminar;

        data = data.Datos;
        EstacionesPos = data;
        $rootScope.cargarEstacionesPos(EstacionesPos);
        $("#gridEstacionesPos").dxDataGrid({
            dataSource: {
                store: AlmacenEstacionesPos,
                reshapeOnPush: true,
                pushAggregationTimeout: 100,
            },
            "export": {
                enabled: true,
                fileName: "EstacionesPos",
                id: "BtnExportar",
                allowExportSelectedData: false, texts: { exportAll: "Exportar a Excel" }
            },
            rowAlternationEnabled: true,
            showRowLines: true,
            showColumnLines: true,
            showBorders: true,
            focusedRowEnabled: true,
            key: ["StrIdEstacion"],
            filterRow: {
                visible: true,
                applyFilter: "auto"
            },
            headerFilter: {
                visible: true
            },
            paging: {
                pageSize: 10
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
                            Maestro_EstacionesPos_Obtener();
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
				            EstacionesPosIrAGestion();
				            $rootScope.nuevaEstacionesPos();
				        }
				    }
				})
            },
            onFocusedRowChanged: function (e) {
                try {
                    CodigoEstacionesPosGlobal = e.row.key;
                } catch (e) {
                    $("#gridEstacionesPos").dxDataGrid("instance").refresh();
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
							            EstacionesPosIrAGestion();
							            $rootScope.editarEstacionesPos(options.data);
							        }
							    }).removeClass("dx-button dx-button-normal dx-widget")
					    )
					    .append(
							    $("<a style='display: inline-block; text-decoration: none; visibility:" + Eliminar + "' class='dx-link dx-link-delete dx-icon-trash'></a>&nbsp;&nbsp;").dxButton({
							        elementAttr: { title: "Eliminar" },
							        elementAttr: { title: "Eliminar" },
							        onClick: function () {
							            //Eliminar
							            LoadSwalConfirm('error', 'Proceso', '¿Desea eliminar el registro ' + options.data.StrIdEstacion + '?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.EliminarEstacionesPos, options.data.StrIdEstacion);
							        }
							    }).removeClass("dx-button dx-button-normal dx-widget")
					    )
						    .append($(""))
						    .appendTo(container);
			        }
			    },
				{
				    caption: 'Código',
				    dataField: 'StrIdEstacion',
				    dataType: "string",
				},
                {
                    caption: 'Descripción',
                    dataField: 'StrDescripcion',
                    dataType: "string",
                },
                {
                    caption: 'Serial',
                    dataField: 'StrSerial',
                    dataType: "string",
                },
                {
                    caption: 'Ubicación',
                    dataField: 'StrUbicacion',
                    dataType: "string",
                },
                {
                    caption: 'Establecimiento',
                    dataField: 'StrEstablecimiento',
                    lookup: {
                        dataSource: DevExpress.data.AspNet.createStore({
                            key: 'StrIdEstablecimiento',
                            loadUrl: `${sessionStorage.getItem("RutaServicios")}api/Establecimientos/ConsultarNew`,
                            onBeforeSend(method, ajaxOptions) {
                                ajaxOptions.headers = {
                                    'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                                };
                            },
                        }),
                        valueExpr: 'StrIdEstablecimiento',
                        displayExpr: 'StrDescripcion',
                    }
                },

            ]
        });
    }

    //Eliminar EstacionesPos
    $rootScope.EliminarEstacionesPos = function (EstacionesPos) {
        SrvEstacionesPos.Eliminar(EstacionesPos).then(function (data) {
            AlmacenEstacionesPos.push([{
                type: "remove",
                key: EstacionesPos
            }]);

            DevExpress.ui.notify("Registro eliminado con éxito", 'success', 3000);
        });
    }

    // Botón actualizar
    $("#BtnActualizarEstacionesPos").dxButton({
        icon: "refresh", elementAttr: { title: "Actualizar" },
        onClick: function (e) {
            Maestro_EstacionesPos_Obtener();
        }
    });

    //Carga los Datos al array
    $rootScope.cargarEstacionesPos = function (data) {
        if (data != "") {
            data.forEach(function (d) {
                EstacionesPos_Storage = d;
                AlmacenEstacionesPos.push([{ type: "insert", data: EstacionesPos_Storage }]);
            });
        }
    }
});

//Controlador de gestión de la EstacionesPos
app.controller('GestionEstacionesPosController', function GestionEstacionesPosController($scope, $rootScope, $location, SrvComboTabla, SrvListaGenerica, SrvEstacionesPos) {
    
    var Datos_EstacionesPos_StrIdEstacion,
    Datos_EstacionesPos_StrDescripcion,
    Datos_EstacionesPos_StrSerial,
    Datos_EstacionesPos_StrUbicacion,
    Datos_EstacionesPos_StrEstablecimiento

		Proceso = "Nuevo";

    var ValidarGestionEstacionesPos = "ValidarGestionEstacionesPos";
    $("#validacion_EstacionesPos").dxValidationSummary(
	{
	    validationGroup: ValidarGestionEstacionesPos
	});

    // Código
    $('#txtEstacionesPos_StrIdEstacion').dxTextBox({
        tabIndex: codpermiso_EstacionesPos + '0',
        accessKey: 'EstacionesPos_StrIdEstacion',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_EstacionesPos_StrIdEstacion = data.value;

            // Validar campo vacío
            if (Datos_EstacionesPos_StrIdEstacion == '' || Datos_EstacionesPos_StrIdEstacion == null || Datos_EstacionesPos_StrIdEstacion.length > 50) {
                $('#txtEstacionesPos_StrIdEstacion').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionEstacionesPos,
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
                    }]
                });
            }
        },
        onFocusOut: function (data) {
            if (Proceso == 'Nuevo') {
                MaestroExiste_v2(AlmacenEstacionesPos, 'StrIdEstacion', data.component._changedValue, 'EstacionesPos');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionEstacionesPos,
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

    $('#txtEstacionesPos_StrDescripcion').dxTextBox({
        tabIndex: codpermiso_EstacionesPos + '1',
        accessKey: 'EstacionesPos_StrDescripcion',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_EstacionesPos_StrDescripcion = data.value;

            // Validar campo
            if (Datos_EstacionesPos_StrDescripcion == '' || Datos_EstacionesPos_StrDescripcion == null || Datos_EstacionesPos_StrDescripcion.length > 50) {
                $('#txtEstacionesPos_StrDescripcion').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionEstacionesPos,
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
        validationGroup: ValidarGestionEstacionesPos,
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

    $('#txtEstacionesPos_StrSerial').dxTextBox({
        tabIndex: codpermiso_EstacionesPos + '2',
        accessKey: 'EstacionesPos_StrSerial',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_EstacionesPos_StrSerial = data.value;

            // Validar campo
            if (Datos_EstacionesPos_StrSerial.length > 50) {
                $('#txtEstacionesPos_StrSerial').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionEstacionesPos,
                    validationRules: [
                    {
                        type: "stringLength",
                        max: 50,
                        message: "Serial permite máximo 50 caracteres."
                    }
                    ]
                });
            }
        },
    }).dxValidator({
        validationGroup: ValidarGestionEstacionesPos,
        validationRules: [
        {
            type: "stringLength",
            max: 50,
            message: "Serial permite máximo 50 caracteres."
        }]
    });

    $('#txtEstacionesPos_StrUbicacion').dxTextBox({
        tabIndex: codpermiso_EstacionesPos + '3',
        accessKey: 'EstacionesPos_StrUbicacion',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_EstacionesPos_StrUbicacion = data.value;

            // Validar campo
            if (Datos_EstacionesPos_StrUbicacion.length > 50) {
                $('#txtEstacionesPos_StrUbicacion').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionEstacionesPos,
                    validationRules: [
                    {
                        type: "stringLength",
                        max: 50,
                        message: "Ubicación permite máximo 50 caracteres."
                    }]
                });
            }
        },
    }).dxValidator({
        validationGroup: ValidarGestionEstacionesPos,
        validationRules: [
        {
            type: "stringLength",
            max: 50,
            message: "Ubicación permite máximo 50 caracteres."
        }]
    });

    // Cargar lista establecimientos
    var listaLookupEstablecimientos = CargarListaLookup("/api/Establecimientos/ConsultarNew?valida_permiso=false", "txtEstacionesPos_StrEstablecimiento", "Establecimientos", "StrIdEstablecimiento", "StrDescripcion", 1);
    $('#txtEstacionesPos_StrEstablecimiento').dxLookup({
        tabIndex: codpermiso_EstacionesPos + '4',
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        accessKey: 'EstacionesPos_StrEstablecimiento',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_EstacionesPos_StrEstablecimiento = data.value;

            // Validar campo vacío
            if (Datos_EstacionesPos_StrEstablecimiento == '' || Datos_EstacionesPos_StrEstablecimiento == null) {
                $('#txtEstacionesPos_StrEstablecimiento').dxLookup({}).dxValidator({
                    validationGroup: ValidarGestionEstacionesPos,
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Establecimiento requerido(a)'
                    }]
                });
            }

            //Se obtiene el index actual
            var index = $("#txtEstacionesPos_StrEstablecimiento").dxLookup("instance").option().tabIndex;
            envia_foco_al_siguiente_campo(Number(index));
        },
    }).dxValidator({
        validationGroup: ValidarGestionEstacionesPos,
        validationRules: [
        {
            type: 'required',
            message: 'Establecimiento requerido(a)'
        }]
    });



    // Botón Guardar
    $("#BtnGuardarEstacionesPos").dxButton({
        tabIndex: codpermiso_EstacionesPos + '5',
        icon: 'save',
        text: "Guardar",
        type: "default",
        validationGroup: ValidarGestionEstacionesPos,
        onClick: function (e) {
            // Validar campo vacío
            if (Datos_EstacionesPos_StrIdEstacion == '' || Datos_EstacionesPos_StrIdEstacion == null) {
                $('#txtEstacionesPos_StrIdEstacion').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionEstacionesPos,
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Código requerido(a)'
                    }]
                });
            }

            // Validar campo vacío
            if (Datos_EstacionesPos_StrDescripcion == '' || Datos_EstacionesPos_StrDescripcion == null) {
                $('#txtEstacionesPos_StrDescripcion').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionEstacionesPos,
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Descripción requerido(a)'
                    }]
                });
            }


            // Validar campo vacío
            if (Datos_EstacionesPos_StrEstablecimiento == '' || Datos_EstacionesPos_StrEstablecimiento == null) {
                $('#txtEstacionesPos_StrEstablecimiento').dxLookup({}).dxValidator({
                    validationGroup: ValidarGestionEstacionesPos,
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Establecimiento requerido(a)'
                    },
                    ]
                });
            }

            var result = e.validationGroup.validate();
            if (result.isValid) {
                GuardarEstacionesPos();
            }
        }
    });

    // Guardar EstacionesPos
    function GuardarEstacionesPos() {
        //Nuevo
        if (Proceso == "Nuevo") {

            var ObjEstacionesPos = ({
                StrIdEstacion: Datos_EstacionesPos_StrIdEstacion,
                StrDescripcion: Datos_EstacionesPos_StrDescripcion,
                StrSerial: Datos_EstacionesPos_StrSerial,
                StrUbicacion: Datos_EstacionesPos_StrUbicacion,
                StrEstablecimiento: Datos_EstacionesPos_StrEstablecimiento,

            });

            SrvEstacionesPos.Guardar(ObjEstacionesPos).then(function (data) {
                data = data.Datos;
                var NuevaEstacionesPos = [{
                    StrIdEstacion: data.StrIdEstacion,
                    StrDescripcion: data.StrDescripcion,
                    StrSerial: data.StrSerial,
                    StrUbicacion: data.StrUbicacion,
                    StrEstablecimiento: data.StrEstablecimiento,

                }];

                CodigoEstacionesPosGlobal = data.StrIdEstacion;
                $rootScope.cargarEstacionesPos(NuevaEstacionesPos);
                FocoRegistro(data.StrIdEstacion);

                EstacionesPosIrAConsulta();
                LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
            }
			, function (response) {
			    $('#EstacionesPos_StrIdEstacion').focus();
			}
			);
        }

        //Editar
        if (Proceso == "Editar") {

            var ObjEstacionesPos = ({
                StrIdEstacion: Datos_EstacionesPos_StrIdEstacion,
                StrDescripcion: Datos_EstacionesPos_StrDescripcion,
                StrSerial: Datos_EstacionesPos_StrSerial,
                StrUbicacion: Datos_EstacionesPos_StrUbicacion,
                StrEstablecimiento: Datos_EstacionesPos_StrEstablecimiento,

            });

            SrvEstacionesPos.Editar(ObjEstacionesPos, CodigoEstacionesPosGlobal).then(function (data) {
                data = data.Datos;
                var EstacionesPosActualizada = {
                    StrIdEstacion: data.StrIdEstacion,
                    StrDescripcion: data.StrDescripcion,
                    StrSerial: data.StrSerial,
                    StrUbicacion: data.StrUbicacion,
                    StrEstablecimiento: data.StrEstablecimiento,

                };

                //Si solo cambio datos de la EstacionesPos, entonces solo hacemos update
                AlmacenEstacionesPos.push([{
                    type: "update",
                    key: CodigoEstacionesPosGlobal,
                    data: EstacionesPosActualizada
                }]);

                CodigoEstacionesPosGlobal = data.StrIdEstacion;
                limpiarEstacionesPos();
                FocoRegistro(data.StrIdEstacion);
                LoadSwalBasic('success', 'Notificación', 'Registro actualizado correctamente.', 'btn btn-success', 'Aceptar');

                EstacionesPosIrAConsulta();
            }, function (response) {
                $('#EstacionesPos_StrIdEstacion').focus();
            });
        }

    }

    function FocoRegistro(registro) {
        setTimeout(function () {
            $("#gridEstacionesPos").dxDataGrid({ focusedRowKey: registro });
        }, 500);
    }

    //Nuevo
    $rootScope.nuevaEstacionesPos = function () {
        // Limpiar formulario
        limpiarEstacionesPos();

        Proceso = "Nuevo";

        $('input[accesskey="EstacionesPos_StrIdEstacion"]').attr('id', 'EstacionesPos_StrIdEstacion');
        $('#EstacionesPos_StrIdEstacion').focus();

    }

    //Editar
    $rootScope.editarEstacionesPos = function (data) {
        CodigoEstacionesPosGlobal = data.StrIdEstacion;
        //MODIFICAR EL SEGUNDO PARAMETRO SEGUN SEA EL CASO (BLOQUEO)
        Set_EstacionesPos_StrIdEstacion(data.StrIdEstacion, true);
        Set_EstacionesPos_StrDescripcion(data.StrDescripcion, false);
        Set_EstacionesPos_StrSerial(data.StrSerial, false);
        Set_EstacionesPos_StrUbicacion(data.StrUbicacion, false);
        Set_EstacionesPos_StrEstablecimiento(data.StrEstablecimiento, false);


        Proceso = "Editar";

        //MODIFICAR "CONTROLADOR_CAMPO" por el campo siguiente que debe tener el focus al editar
        $('input[accesskey="EstacionesPos_StrDescripcion"]').attr('id', 'EstacionesPos_StrDescripcion');
        $('#EstacionesPos_StrDescripcion').focus();

    }

    // Función para limpiar el formulario de EstacionesPos
    limpiarEstacionesPos = function () {
        //AGREGAR EL PARAMETRO FALSE SI SE DESEA DESBLOQUEAR
        Set_EstacionesPos_StrIdEstacion('', false);
        Set_EstacionesPos_StrDescripcion('', false);
        Set_EstacionesPos_StrSerial('', false);
        Set_EstacionesPos_StrUbicacion('', false);
        Set_EstacionesPos_StrEstablecimiento('', false);


        Proceso = "Nuevo";
        $('.validation-summary-errors').remove();
    }

    $("#BtnCancelarEstacionesPos").dxButton({
        tabIndex: codpermiso_EstacionesPos + '6',
        icon: "close",
        text: "Cerrar",
        type: "normal",
        onClick: function (e) {
            EstacionesPosIrAConsulta();
        }
    });

    document.addEventListener('keyup', function (evt) {
        //Validamos tecla F2 para actualizar
        if (evt.key == 'F2' && Editar == "visibility") {
            //Validamos si la clave primaria del maestro esta llena
            if (CodigoEstacionesPosGlobal != undefined && CodigoEstacionesPosGlobal != "") {
                AlmacenEstacionesPos.byKey(CodigoEstacionesPosGlobal).done(function (data) {
                    EstacionesPosIrAGestion();
                    $rootScope.editarEstacionesPos(data);
                }).fail(function (error) {
                    console.log(error);
                });
            }
        }
    });
});

// Funciones para asignar valores a los campos
function Set_EstacionesPos_StrIdEstacion(StrIdEstacion_EstacionesPos, deshabilitado) {
    $('#txtEstacionesPos_StrIdEstacion').dxTextBox({ value: StrIdEstacion_EstacionesPos, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_EstacionesPos_StrDescripcion(StrDescripcion_EstacionesPos, deshabilitado) {
    $('#txtEstacionesPos_StrDescripcion').dxTextBox({ value: StrDescripcion_EstacionesPos, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_EstacionesPos_StrSerial(StrSerial_EstacionesPos, deshabilitado) {
    $('#txtEstacionesPos_StrSerial').dxTextBox({ value: StrSerial_EstacionesPos, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_EstacionesPos_StrUbicacion(StrUbicacion_EstacionesPos, deshabilitado) {
    $('#txtEstacionesPos_StrUbicacion').dxTextBox({ value: StrUbicacion_EstacionesPos, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_EstacionesPos_StrEstablecimiento(StrEstablecimiento_EstacionesPos, deshabilitado) {
    $('#txtEstacionesPos_StrEstablecimiento').dxLookup({ value: StrEstablecimiento_EstacionesPos, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}



// Mostrar lista de EstacionesPos
function EstacionesPosIrAConsulta() {
    $("#PnlGridEstacionesPos").show();
    $("#PnlGestionEstacionesPos").hide();
}

// Mostrar formulario de gestión de EstacionesPos
function EstacionesPosIrAGestion() {
    $("#PnlGridEstacionesPos").hide();
    $("#PnlGestionEstacionesPos").show();
}
