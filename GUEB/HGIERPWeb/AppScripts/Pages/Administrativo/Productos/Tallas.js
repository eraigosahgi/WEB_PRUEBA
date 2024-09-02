
//DevExpress.localization.locale(navigator.language);

var Tallas = [];
var Agregar = false;
var Editar = false;
var Eliminar = false;
var CodigoTallasGlobal;
//MODIFICAR CODIGO DE PERMISO SEGUN EL CASO
var codpermiso_Tallas = "2310119";

Tallas_Storage = [];
AlmacenTallas = new DevExpress.data.ArrayStore({
    key: "StrIdTalla",
    data: Tallas_Storage
});

app.controller('ConsultaTallasController', function ConsultaTallasController($scope, $rootScope, $location, SrvTallas) {

    Maestro_Tallas_Obtener();

    function Maestro_Tallas_Obtener() {

        $("#gridTallas").dxDataGrid({});
        Tallas_Storage = [];
        AlmacenTallas = new DevExpress.data.ArrayStore({
            key: "StrIdTalla",
            data: Tallas_Storage,
            onPush: function (changes) {
                $("#gridTallas").dxDataGrid("instance").refresh();
            },
        });
        SrvTallas.Obtener().then(function (response) {
            $rootScope.consultarTallas(response);
        });
    }

    $scope.CodigoTallas;
    //Consultar Tallas
    $rootScope.consultarTallas = function (data) {

        Agregar = data.Ingresar;
        Editar = data.Editar;
        Eliminar = data.Eliminar;

        data = data.Datos;
        Tallas = data;
        $rootScope.cargarTallas(Tallas);
        $("#gridTallas").dxDataGrid({
            dataSource: {
                store: AlmacenTallas,
                reshapeOnPush: true,
                pushAggregationTimeout: 100,
            },
            "export": {
                enabled: true,
                fileName: "Tallas",
                id: "BtnExportar",
                allowExportSelectedData: false, texts: { exportAll: "Exportar a Excel" }
            },
            rowAlternationEnabled: true,
            showRowLines: true,
            showColumnLines: true,
            showBorders: true,
            focusedRowEnabled: true,
            key: ["StrIdTalla"],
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
                            Maestro_Tallas_Obtener();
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
				            TallasIrAGestion();
				            $rootScope.nuevaTallas();
				        }
				    }
				})
            },
            onFocusedRowChanged: function (e) {
                try {
                    CodigoTallasGlobal = e.row.key;
                } catch (e) {
                    $("#gridTallas").dxDataGrid("instance").refresh();
                }
            },
            columns: [
			    {
			        caption: "Gestión",
			        width: 100,
			        showInColumnChooser: false,
			        allowExporting: false,
			        cellTemplate: function (container, options) {

			            Editar = (Editar == true || Editar == "visibility") ? "visibility" : "hidden";
			            Eliminar = (Eliminar == true || Eliminar == "visibility") ? "visibility" : "hidden";

			            $("<div style='text-align: center;'>")
                            .append(
                                    $("<a style='color:#0f0f0f; scale: 1.2; padding: 0px 10px 0px 0px; display: inline-block; text-decoration: none;  margin-right:10px; visibility:visibility'  title='Ver' class='dx-link dx-link-edit dx-icon-info'></a>&nbsp;&nbsp; ").dxButton({
                                        elementAttr: { title: "Ver" },
                                        onClick: function () {
                                            TallasIrAGestion();
                                            var data = {
                                                StrIdTalla: options.data.StrIdTalla,
                                                StrDescripcion: options.data.StrDescripcion,
                                                IntOrden: options.data.IntOrden,
                                            };
                                            $rootScope.editarTallas(data, true);
                                        }
                                    }).removeClass("dx-button dx-button-normal dx-widget")
                            )
						    .append(
							    $("<a style='display: inline-block; scale: 1.2; padding: 0px 10px 0px 0px; text-decoration: none;  margin-right:10px; text-decoration: none; visibility:" + Editar + " '  title='Editar' class='dx-link dx-link-edit dx-icon-edit' ></a>&nbsp;&nbsp; ").dxButton({
							        elementAttr: { title: "Editar" },
							        onClick: function () {
							            TallasIrAGestion();
							            var data = {
							                StrIdTalla: options.data.StrIdTalla,
							                StrDescripcion: options.data.StrDescripcion,
							                IntOrden: options.data.IntOrden,
							            };
							            $rootScope.editarTallas(data);
							        }
							    }).removeClass("dx-button dx-button-normal dx-widget")
					    )
					    .append(
							    $("<a style='color:red; scale: 1.2; display: inline-block; text-decoration: none; visibility:" + Eliminar + "' class='dx-link dx-link-delete dx-icon-trash'></a>&nbsp;&nbsp;").dxButton({
							        elementAttr: { title: "Eliminar" },
							        onClick: function () {
							            //Eliminar
							            LoadSwalConfirm('error', 'Proceso', '¿Desea eliminar el registro ' + options.data.StrIdTalla + '?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.EliminarTallas, options.data.StrIdTalla);
							        }
							    }).removeClass("dx-button dx-button-normal dx-widget")
					    )
						    .append($(""))
						    .appendTo(container);
			        }
			    },
				    {
				        caption: 'Código',
				        dataField: 'StrIdTalla',
				        dataType: 'string'
				    },
                    {
                        caption: 'Descripcion',
                        dataField: 'StrDescripcion',
                        dataType: 'string'
                    },
                    {
                        caption: 'Orden',
                        dataField: 'IntOrden',
                        dataType: 'number'
                    },

            ]
        });
    }

    //Eliminar Tallas
    $rootScope.EliminarTallas = function (Tallas) {
        SrvTallas.Eliminar(Tallas).then(function (data) {
            AlmacenTallas.push([{
                type: "remove",
                key: Tallas
            }]);

            DevExpress.ui.notify("Registro eliminado con éxito", 'success', 3000);
        });
    }

    // Botón actualizar
    $("#BtnActualizarTallas").dxButton({
        icon: "refresh", elementAttr: { title: "Actualizar" },
        onClick: function (e) {
            Maestro_Tallas_Obtener();
        }
    });

    //Carga los Datos al array
    $rootScope.cargarTallas = function (data) {
        if (data != "") {
            data.forEach(function (d) {
                Tallas_Storage = d;
                AlmacenTallas.push([{ type: "insert", data: Tallas_Storage }]);
            });
        }
        //$("#gridTallas").dxDataGrid("instance").refresh();
    }
});

//Controlador de gestión de la Tallas
app.controller('GestionTallasController', function GestionTallasController($scope, $rootScope, $location, SrvComboTabla, SrvListaGenerica, SrvTallas) {

    var Datos_Tallas_StrIdTalla,
        Datos_Tallas_StrDescripcion,
        Datos_Tallas_IntOrden,


		Proceso = "Nuevo";

    var ValidarGestionTallas = "ValidarGestionTallas";
    $("#validacion_Tallas").dxValidationSummary(
	{
	    validationGroup: ValidarGestionTallas
	});

    // Código
    $('#txtTallas_StrIdTalla').dxTextBox({
        tabIndex: codpermiso_Tallas + '0',
        label: "Código",
        accessKey: 'Tallas_StrIdTalla',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Tallas_StrIdTalla = data.value;

            // Validar campo vacío
            if (Datos_Tallas_StrIdTalla == '' || Datos_Tallas_StrIdTalla == null || Datos_Tallas_StrIdTalla.length > 50) {
                $('#txtTallas_StrIdTalla').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionTallas,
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
        //onFocusOut: function (data) {
        //    if (Proceso == 'Nuevo') {
        //        MaestroExiste_v2(AlmacenTallas, 'StrIdTalla', data.component._changedValue, 'Tallas');
        //    }
        //}
    }).dxValidator({
        validationGroup: ValidarGestionTallas,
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

    $('#txtTallas_StrDescripcion').dxTextBox({
        tabIndex: codpermiso_Tallas + '1',
        label: "Descripción",
        accessKey: 'Tallas_StrDescripcion',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Tallas_StrDescripcion = data.value;

            // Validar campo vacío
            if (Datos_Tallas_StrDescripcion == '' || Datos_Tallas_StrDescripcion == null || Datos_Tallas_StrDescripcion.length > 50) {
                $('#txtTallas_StrDescripcion').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionTallas,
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
        validationGroup: ValidarGestionTallas,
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

    $('#txtTallas_IntOrden').dxTextBox({
        tabIndex: codpermiso_Tallas + '2',
        label: "Orden",
        accessKey: 'Tallas_IntOrden',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Tallas_IntOrden = data.value;

            // Validar campo vacío
            if (Datos_Tallas_IntOrden == '' || Datos_Tallas_IntOrden == null) {
                $('#txtTallas_IntOrden').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionTallas,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Orden requerido(a)'
                    },
                    {
                        type: 'numeric'
                    }
                    ]
                });
            }
        },
    }).dxValidator({
        validationGroup: ValidarGestionTallas,
        validationRules: [
        {
            type: 'required',
            message: 'Orden requerido(a)'
        },
        {
            type: 'numeric'
        }
        ]
    });



    // Botón Guardar
    $("#BtnGuardarTallas").dxButton({
        tabIndex: codpermiso_Tallas + '3',
        icon: 'save',
        text: "Guardar",
        type: "default",
        validationGroup: ValidarGestionTallas,
        onClick: function (e) {
            // Validar campo vacío
            if (Datos_Tallas_StrIdTalla == '' || Datos_Tallas_StrIdTalla == null) {
                $('#txtTallas_StrIdTalla').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionTallas,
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
            if (Datos_Tallas_StrDescripcion == '' || Datos_Tallas_StrDescripcion == null) {
                $('#txtTallas_StrDescripcion').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionTallas,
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

            // Validar campo vacío
            if (Datos_Tallas_IntOrden == '' || Datos_Tallas_IntOrden == null) {
                $('#txtTallas_IntOrden').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionTallas,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Orden requerido(a)'
                    },
                    {
                        type: "numeric"
                    }
                    ]
                });
            }



            var result = e.validationGroup.validate();
            if (result.isValid) {
                GuardarTallas();
            }
        }
    });

    // Guardar Tallas
    function GuardarTallas() {
        //Nuevo
        if (Proceso == "Nuevo") {

            var ObjTallas = ({
                StrIdTalla: Datos_Tallas_StrIdTalla,
                StrDescripcion: Datos_Tallas_StrDescripcion,
                IntOrden: Datos_Tallas_IntOrden,

            });

            var existe_talla = MaestroExiste_v2(AlmacenTallas, 'StrIdTalla', Datos_Tallas_StrIdTalla, 'Tallas');

            if (!existe_talla) {
                SrvTallas.Guardar(ObjTallas).then(function (data) {
                    data = data.Datos;
                    var NuevaTallas = [{
                        StrIdTalla: data.StrIdTalla,
                        StrDescripcion: data.StrDescripcion,
                        IntOrden: data.IntOrden,

                    }];

                    CodigoTallasGlobal = data.StrIdTalla;
                    $rootScope.cargarTallas(NuevaTallas);
                    FocoRegistro(data.StrIdTalla);
                    //$("#gridTallas").dxDataGrid("instance").refresh();
                    //$("#gridTallas").dxDataGrid("instance").focus();

                    TallasIrAConsulta();
                    //LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
                    DevExpress.ui.notify("Registro almacenado con éxito", 'success', 3000);

                }, function (response) {
			        $('#Tallas_StrIdTalla').focus();
			    });
            }
        }

        //Editar
        if (Proceso == "Editar") {

            var ObjTallas = ({
                StrIdTalla: Datos_Tallas_StrIdTalla,
                StrDescripcion: Datos_Tallas_StrDescripcion,
                IntOrden: Datos_Tallas_IntOrden,

            });

            SrvTallas.Editar(ObjTallas, CodigoTallasGlobal).then(function (data) {
                data = data.Datos;
                var TallasActualizada = {
                    StrIdTalla: data.StrIdTalla,
                    StrDescripcion: data.StrDescripcion,
                    IntOrden: data.IntOrden,

                };

                //Si solo cambio datos de la Tallas, entonces solo hacemos update
                AlmacenTallas.push([{
                    type: "update",
                    key: CodigoTallasGlobal,
                    data: TallasActualizada
                }]);

                CodigoTallasGlobal = data.StrIdTalla;
                limpiarTallas();
                FocoRegistro(data.StrIdTalla);
                //$("#gridTallas").dxDataGrid("instance").refresh();
                //$("#gridTallas").dxDataGrid("instance").focus();
                //LoadSwalBasic('success', 'Notificación', 'Registro actualizado correctamente.', 'btn btn-success', 'Aceptar');
                DevExpress.ui.notify("Registro actualizado con éxito", 'success', 3000);

                TallasIrAConsulta();
            }, function (response) {
                $('#Tallas_StrIdTalla').focus();
            });
        }

    }

    function FocoRegistro(registro) {
        setTimeout(function () {
            $("#gridTallas").dxDataGrid({ focusedRowKey: registro });
        }, 500);
    }

    //Nuevo
    $rootScope.nuevaTallas = function () {
        // Limpiar formulario
        limpiarTallas();

        Proceso = "Nuevo";

        $('input[accesskey="Tallas_StrIdTalla"]').attr('id', 'Tallas_StrIdTalla');
        $('#Tallas_StrIdTalla').focus();

    }

    //Editar
    $rootScope.editarTallas = function (data, solo_ver) {

        //Se agrega este proceso para validar si el usuario le dio ver o editar
        if (solo_ver == undefined) {
            solo_ver = false;
        }

        CodigoTallasGlobal = data.StrIdTalla;
        //MODIFICAR EL SEGUNDO PARAMETRO SEGUN SEA EL CASO (BLOQUEO)
        Set_Tallas_StrIdTalla(data.StrIdTalla, solo_ver);
        Set_Tallas_StrDescripcion(data.StrDescripcion, solo_ver);
        Set_Tallas_IntOrden(data.IntOrden, solo_ver);


        Proceso = "Editar";
        $("#txtTallas_StrIdTalla").dxTextBox({ disabled: true });
        $("#BtnGuardarTallas").dxButton({
            visible: !solo_ver//Se agrega este proceso para validar si el usuario le dio ver o editar
        });
        //MODIFICAR "CONTROLADOR_CAMPO" por el campo siguiente que debe tener el focus al editar
        $('input[accesskey="Tallas_StrDescripcion"]').attr('id', 'Tallas_StrDescripcion');
        $('#Tallas_StrDescripcion').focus();

    }

    // Función para limpiar el formulario de Tallas
    limpiarTallas = function () {
        //AGREGAR EL PARAMETRO FALSE SI SE DESEA DESBLOQUEAR
        Set_Tallas_StrIdTalla('', false);
        Set_Tallas_StrDescripcion('', false);
        Set_Tallas_IntOrden('', false);


        Proceso = "Nuevo";
        $('.validation-summary-errors').remove();
        $("#BtnGuardarTallas").dxButton({
            visible: true//Se agrega este proceso para validar si el usuario le dio ver o editar
        });
    }

    $("#BtnCancelarTallas").dxButton({
        tabIndex: codpermiso_Tallas + '4',
        icon: "close",
        text: "Cerrar",
        type: "normal",
        onClick: function (e) {
            TallasIrAConsulta();
        }
    });

    document.addEventListener('keyup', function (evt) {
        //Validamos tecla F2 para actualizar
        if (evt.key == 'F2' && Editar == "visibility") {
            //Validamos si la clave primaria del maestro esta llena
            if (CodigoTallasGlobal != undefined && CodigoTallasGlobal != "") {
                AlmacenTallas.byKey(CodigoTallasGlobal).done(function (data) {
                    TallasIrAGestion();
                    $rootScope.editarTallas(data);
                }).fail(function (error) {
                    console.log(error);
                });
            }
        }
    });
});

// Funciones para asignar valores a los campos
function Set_Tallas_StrIdTalla(StrIdTalla_Tallas, deshabilitado) {
    $('#txtTallas_StrIdTalla').dxTextBox({ value: StrIdTalla_Tallas, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Tallas_StrDescripcion(StrDescripcion_Tallas, deshabilitado) {
    $('#txtTallas_StrDescripcion').dxTextBox({ value: StrDescripcion_Tallas, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Tallas_IntOrden(IntOrden_Tallas, deshabilitado) {
    $('#txtTallas_IntOrden').dxTextBox({ value: IntOrden_Tallas, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}



// Mostrar lista de Tallas
function TallasIrAConsulta() {
    $("#PnlGridTallas").show();
    $("#PnlGestionTallas").hide();
}

// Mostrar formulario de gestión de Tallas
function TallasIrAGestion() {
    $("#PnlGridTallas").hide();
    $("#PnlGestionTallas").show();
}
