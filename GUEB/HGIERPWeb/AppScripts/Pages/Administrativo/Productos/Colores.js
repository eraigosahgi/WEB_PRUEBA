
//DevExpress.localization.locale(navigator.language);

var Colores = [];
var Agregar = false;
var Editar = false;
var Eliminar = false;
var CodigoColoresGlobal;
//MODIFICAR CODIGO DE PERMISO SEGUN EL CASO
var codpermiso_Colores = "23101110";

Colores_Storage = [];
AlmacenColores = new DevExpress.data.ArrayStore({
    key: "StrIdColor",
    data: Colores_Storage
});

app.controller('ConsultaColoresController', function ConsultaColoresController($scope, $rootScope, $location, SrvColores) {

    Maestro_Colores_Obtener();

    function Maestro_Colores_Obtener() {

        $("#gridColores").dxDataGrid({});
        Colores_Storage = [];
        AlmacenColores = new DevExpress.data.ArrayStore({
            key: "StrIdColor",
            data: Colores_Storage,
            onPush: function (changes) {
                $("#gridColores").dxDataGrid("instance").refresh();
            },
        });
        SrvColores.Obtener().then(function (response) {
            $rootScope.consultarColores(response);
        });
    }

    $scope.CodigoColores;
    //Consultar Colores
    $rootScope.consultarColores = function (data) {

        Agregar = data.Ingresar;
        Editar = data.Editar;
        Eliminar = data.Eliminar;

        data = data.Datos;
        Colores = data;
        $rootScope.cargarColores(Colores);
        $("#gridColores").dxDataGrid({
            dataSource: {
                store: AlmacenColores,
                reshapeOnPush: true,
                pushAggregationTimeout: 100,
            },
            "export": {
                enabled: true,
                fileName: "Colores",
                id: "BtnExportar",
                allowExportSelectedData: false, texts: { exportAll: "Exportar a Excel" }
            },
            rowAlternationEnabled: true,
            showRowLines: true,
            showColumnLines: true,
            showBorders: true,
            focusedRowEnabled: true,
            key: ["StrIdColor"],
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
                            Maestro_Colores_Obtener();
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
				            ColoresIrAGestion();
				            $rootScope.nuevaColores();
				        }
				    }
				})
            },
            onFocusedRowChanged: function (e) {
                try {
                    CodigoColoresGlobal = e.row.key;
                } catch (e) {
                    $("#gridColores").dxDataGrid("instance").refresh();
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
                                            ColoresIrAGestion();
                                            var data = {
                                                StrIdColor: options.data.StrIdColor,
                                                StrDescripcion: options.data.StrDescripcion,
                                                Color: options.data.Color,
                                                IntOrden: options.data.IntOrden
                                            };
                                            $rootScope.editarColores(data, true);
                                        }
                                    }).removeClass("dx-button dx-button-normal dx-widget")
                            )
						    .append(
							    $("<a style='display: inline-block; scale: 1.2; padding: 0px 10px 0px 0px; text-decoration: none;  margin-right:10px; text-decoration: none; visibility:" + Editar + " '  title='Editar' class='dx-link dx-link-edit dx-icon-edit' ></a>&nbsp;&nbsp; ").dxButton({
							        elementAttr: { title: "Editar" },
							        onClick: function () {
							            ColoresIrAGestion();
							            $rootScope.editarColores(options.data);
							        }
							    }).removeClass("dx-button dx-button-normal dx-widget")
					    )
					    .append(
							    $("<a style='color:red; scale: 1.2; display: inline-block; text-decoration: none; visibility:" + Eliminar + "' class='dx-link dx-link-delete dx-icon-trash'></a>&nbsp;&nbsp;").dxButton({
							        elementAttr: { title: "Eliminar" },
							        onClick: function () {
							            //Eliminar
							            LoadSwalConfirm('error', 'Proceso', '¿Desea eliminar el registro ' + options.data.StrIdColor + '?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.EliminarColores, options.data.StrIdColor);
							        }
							    }).removeClass("dx-button dx-button-normal dx-widget")
					    )
						    .append($(""))
						    .appendTo(container);
			        }
			    },
				{
				    caption: 'Código',
				    dataField: 'StrIdColor',
                    dataType: 'string'
				},
                {
                    caption: 'Descripción',
                    dataField: 'StrDescripcion',
                    dataType: 'string'
                },
                {
                    caption: 'Color',
                    dataField: 'Color',
                    alignment: 'center',
                    cellTemplate: colorcelda
                },
                {
                    caption: 'Orden',
                    dataField: 'IntOrden',
                    dataType: 'number',
                    visible: false
                },

            ]
        });
    }

    //Eliminar Colores
    $rootScope.EliminarColores = function (Colores) {
        SrvColores.Eliminar(Colores).then(function (data) {
            AlmacenColores.push([{
                type: "remove",
                key: Colores
            }]);

            DevExpress.ui.notify("Registro eliminado con éxito", 'success', 3000);
        });
    }

    // Botón actualizar
    $("#BtnActualizarColores").dxButton({
        icon: "refresh", elementAttr: { title: "Actualizar" },
        onClick: function (e) {
            Maestro_Colores_Obtener();
        }
    });

    //Carga los Datos al array
    $rootScope.cargarColores = function (data) {
        if (data != "") {
            data.forEach(function (d) {
                Colores_Storage = d;
                AlmacenColores.push([{ type: "insert", data: Colores_Storage }]);
            });
        }
        //$("#gridColores").dxDataGrid("instance").refresh();
    }

    var colorcelda = function (container, options) {

        var color = options.data.Color;

        $("<div class='d-inline-flex justify-content-center align-items-center'>")
            .append(
                $("<div title='"+ color + "' style='height: 20px; width: 20px; border-radius: 50%; background-color:" + color + ";'>")
            )
            .appendTo(container);     
    }
});

//Controlador de gestión de la Colores
app.controller('GestionColoresController', function GestionColoresController($scope, $rootScope, $location, SrvComboTabla, SrvListaGenerica, SrvColores) {

    var Datos_Colores_StrIdColor,
        Datos_Colores_StrDescripcion,
        Datos_Colores_Color,
        Datos_Colores_IntOrden,


		Proceso = "Nuevo";

    var ValidarGestionColores = "ValidarGestionColores";
    $("#validacion_Colores").dxValidationSummary(
	{
	    validationGroup: ValidarGestionColores
	});

    // Código
    $('#txtColores_StrIdColor').dxTextBox({
        tabIndex: codpermiso_Colores + '0',
        label: "Código",
        accessKey: 'Colores_StrIdColor',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Colores_StrIdColor = data.value;

            // Validar campo vacío
            if (Datos_Colores_StrIdColor == '' || Datos_Colores_StrIdColor == null || Datos_Colores_StrIdColor > 50) {
                $('#txtColores_StrIdColor').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionColores,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Código requerido(a)'
                    },
                    {
                        type: 'stringLength',
                        max: 50,
                        min: 1,
                        message: 'Código permite máximo 50 caracteres.'
                    }
                    ]
                });
            }
        },
        //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
        //onFocusOut: function (data) {
        //    if (Proceso == 'Nuevo') {
        //        MaestroExiste_v2(AlmacenColores, 'StrIdColor', data.component._changedValue, 'Colores');
        //    }
        //}
    }).dxValidator({
        validationGroup: ValidarGestionColores,
        validationRules: [
        {
            type: 'required',
            message: 'Código requerido(a)'
        },
        {
            type: 'stringLength',
            max: 50,
            min: 1,
            message: 'Código permite máximo 50 caracteres.'
        }
        ]
    });

    $('#txtColores_StrDescripcion').dxTextBox({
        tabIndex: codpermiso_Colores + '1',
        label: "Descripción",
        accessKey: 'Colores_StrDescripcion',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Colores_StrDescripcion = data.value;

            // Validar campo vacío
            if (Datos_Colores_StrDescripcion == '' || Datos_Colores_StrDescripcion == null || Datos_Colores_StrDescripcion > 50) {
                $('#txtColores_StrDescripcion').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionColores,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Descripcion requerido(a)'
                    },
                    {
                        type: 'stringLength',
                        max: 50,
                        min: 1,
                        message: 'Descrpición permite máximo 50 caracteres.'
                    }
                    ]
                });
            }
        },
    }).dxValidator({
        validationGroup: ValidarGestionColores,
        validationRules: [
        {
            type: 'required',
            message: 'Descripcion requerido(a)'
        },
        {
            type: 'stringLength',
            max: 50,
            min: 1,
            message: 'Descrpición permite máximo 50 caracteres.'
        }
        ]
    });

    $('#txtColores_Color').dxColorBox({
        tabIndex: codpermiso_Colores + '2',
        label: "Color",
        accessKey: 'Colores_Color',
        value: 'rgba(255, 255, 255, 1)',
        editAlphaChannel: true,
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Colores_Color = (data.value == "") ? "rgba(255, 255, 255, 1)" : data.value;
            // Validar campo vacío
            if (Datos_Colores_Color == '' || Datos_Colores_Color == null) {
                $('#txtColores_Color').dxColorBox({}).dxValidator({
                    validationGroup: ValidarGestionColores,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Color requerido(a)'
                    },
                    ]
                });
            }
        },
    }).dxValidator({
        validationGroup: ValidarGestionColores,
        validationRules: [
        {
            type: 'required',
            message: 'Color requerido(a)'
        },
        ]
    });

    $('#txtColores_IntOrden').dxTextBox({
        tabIndex: codpermiso_Colores + '3',
        label: "Orden",
        accessKey: 'Colores_IntOrden',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Colores_IntOrden = data.value;

            // Validar campo vacío
            if (Datos_Colores_IntOrden == '' || Datos_Colores_IntOrden == null) {
                $('#txtColores_IntOrden').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionColores,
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
        validationGroup: ValidarGestionColores,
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
    $("#BtnGuardarColores").dxButton({
        tabIndex: codpermiso_Colores + '4',
        icon: 'save',
        text: "Guardar",
        type: "default",
        validationGroup: ValidarGestionColores,
        onClick: function (e) {
            // Validar campo vacío
            if (Datos_Colores_StrIdColor == '' || Datos_Colores_StrIdColor == null) {
                $('#txtColores_StrIdColor').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionColores,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Código requerido(a)'
                    },
                    {
                        type: 'stringLength',
                        max: 50,
                        min: 1,
                        message: 'Código permite máximo 50 caracteres.'
                    }
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_Colores_StrDescripcion == '' || Datos_Colores_StrDescripcion == null) {
                $('#txtColores_StrDescripcion').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionColores,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Descripcion requerido(a)'
                    },
                    {
                        type: 'stringLength',
                        max: 50,
                        min: 1,
                        message: 'Descripción permite máximo 50 caracteres.'
                    }
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_Colores_Color == '' || Datos_Colores_Color == null) {
                $('#txtColores_Color').dxColorBox({}).dxValidator({
                    validationGroup: ValidarGestionColores,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Color requerido(a)'
                    },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_Colores_IntOrden == '' || Datos_Colores_IntOrden == null) {
                $('#txtColores_IntOrden').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionColores,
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



            var result = e.validationGroup.validate();
            if (result.isValid) {
                GuardarColores();
            }
        }
    });

    // Guardar Colores
    function GuardarColores() {
        //Nuevo
        if (Proceso == "Nuevo") {

            var ObjColores = ({
                StrIdColor: Datos_Colores_StrIdColor,
                StrDescripcion: Datos_Colores_StrDescripcion,
                Color: Datos_Colores_Color,
                IntOrden: Datos_Colores_IntOrden,

            });

            var existe_color = MaestroExiste_v2(AlmacenColores, 'StrIdColor', Datos_Colores_StrIdColor, 'Colores');

            if (!existe_color) {
                SrvColores.Guardar(ObjColores).then(function (data) {
                    data = data.Datos;
                    var NuevaColores = [{
                        StrIdColor: data.StrIdColor,
                        StrDescripcion: data.StrDescripcion,
                        Color: data.Color,
                        IntOrden: data.IntOrden,

                    }];

                    CodigoColoresGlobal = data.StrIdColor;
                    $rootScope.cargarColores(NuevaColores);
                    FocoRegistro(data.StrIdColor);
                    //$("#gridColores").dxDataGrid("instance").refresh();
                    //$("#gridColores").dxDataGrid("instance").focus();

                    ColoresIrAConsulta();
                    //LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
                    DevExpress.ui.notify("Registro almacenado con éxito", 'success', 3000);

                }, function (response) {
                    $('#Colores_StrIdColor').focus();
                });
            }
        }

        //Editar
        if (Proceso == "Editar") {

            var ObjColores = ({
                StrIdColor: Datos_Colores_StrIdColor,
                StrDescripcion: Datos_Colores_StrDescripcion,
                Color: Datos_Colores_Color,
                IntOrden: Datos_Colores_IntOrden,

            });

            SrvColores.Editar(ObjColores, CodigoColoresGlobal).then(function (data) {
                data = data.Datos;
                var ColoresActualizada = {
                    StrIdColor: data.StrIdColor,
                    StrDescripcion: data.StrDescripcion,
                    Color: data.Color,
                    IntOrden: data.IntOrden,

                };

                //Si solo cambio datos de la Colores, entonces solo hacemos update
                AlmacenColores.push([{
                    type: "update",
                    key: CodigoColoresGlobal,
                    data: ColoresActualizada
                }]);

                CodigoColoresGlobal = data.StrIdColor;
                limpiarColores();
                FocoRegistro(data.StrIdColor);
                //$("#gridColores").dxDataGrid("instance").refresh();
                //$("#gridColores").dxDataGrid("instance").focus();
                //LoadSwalBasic('success', 'Notificación', 'Registro actualizado correctamente.', 'btn btn-success', 'Aceptar');
                DevExpress.ui.notify("Registro actualizado con éxito", 'success', 3000);

                ColoresIrAConsulta();
            }, function (response) {
                $('#Colores_StrDescripcion').focus();
            });
        }

    }

    function FocoRegistro(registro) {
        setTimeout(function () {
            $("#gridColores").dxDataGrid({ focusedRowKey: registro });
        }, 500);
    }

    //Nuevo
    $rootScope.nuevaColores = function () {
        // Limpiar formulario
        limpiarColores();

        Proceso = "Nuevo";

        $('input[accesskey="Colores_StrIdColor"]').attr('id', 'Colores_StrIdColor');
        $('#Colores_StrIdColor').focus();

    }

    //Editar
    $rootScope.editarColores = function (data, solo_ver) {

        //Se agrega este proceso para validar si el usuario le dio ver o editar
        if (solo_ver == undefined) {
            solo_ver = false;
        }

        CodigoColoresGlobal = data.StrIdColor;
        //MODIFICAR EL SEGUNDO PARAMETRO SEGUN SEA EL CASO (BLOQUEO)
        Set_Colores_StrIdColor(data.StrIdColor, solo_ver);
        Set_Colores_StrDescripcion(data.StrDescripcion, solo_ver);
        Set_Colores_Color(data.Color, solo_ver);
        Set_Colores_IntOrden(data.IntOrden, solo_ver);


        Proceso = "Editar";
        $("#txtColores_StrIdColor").dxTextBox({ disabled: true });
        //MODIFICAR "CONTROLADOR_CAMPO" por el campo siguiente que debe tener el focus al editar
        $('input[accesskey="Colores_StrDescripcion"]').attr('id', 'Colores_StrDescripcion');
        $('#Colores_StrDescripcion').focus();

        $("#BtnGuardarColores").dxButton({
            visible: !solo_ver//Se agrega este proceso para validar si el usuario le dio ver o editar
        });

    }

    // Función para limpiar el formulario de Colores
    limpiarColores = function () {
        //AGREGAR EL PARAMETRO FALSE SI SE DESEA DESBLOQUEAR
        Set_Colores_StrIdColor('', false);
        Set_Colores_StrDescripcion('', false);
        Set_Colores_Color('rgba(255, 255, 255, 1)', false);
        Set_Colores_IntOrden('', false);


        Proceso = "Nuevo";
        $('.validation-summary-errors').remove();
        $("#BtnGuardarColores").dxButton({
            visible: true//Se agrega este proceso para validar si el usuario le dio ver o editar
        });
    }

    $("#BtnCancelarColores").dxButton({
        tabIndex: codpermiso_Colores + '5',
        icon: "close",
        text: "Cerrar",
        type: "normal",
        onClick: function (e) {
            ColoresIrAConsulta();
        }
    });

    document.addEventListener('keyup', function (evt) {
        //Validamos tecla F2 para actualizar
        if (evt.key == 'F2' && Editar == "visibility") {
            //Validamos si la clave primaria del maestro esta llena
            if (CodigoColoresGlobal != undefined && CodigoColoresGlobal != "") {
                AlmacenColores.byKey(CodigoColoresGlobal).done(function (data) {
                    ColoresIrAGestion();
                    $rootScope.editarColores(data);
                }).fail(function (error) {
                    console.log(error);
                });
            }
        }
    });
});

// Funciones para asignar valores a los campos
function Set_Colores_StrIdColor(StrIdColor_Colores, deshabilitado) {
    $('#txtColores_StrIdColor').dxTextBox({ value: StrIdColor_Colores, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Colores_StrDescripcion(StrDescripcion_Colores, deshabilitado) {
    $('#txtColores_StrDescripcion').dxTextBox({ value: StrDescripcion_Colores, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Colores_Color(Color_Colores, deshabilitado) {
    $('#txtColores_Color').dxColorBox({ value: Color_Colores, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Colores_IntOrden(IntOrden_Colores, deshabilitado) {
    $('#txtColores_IntOrden').dxTextBox({ value: IntOrden_Colores, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}



// Mostrar lista de Colores
function ColoresIrAConsulta() {
    $("#PnlGridColores").show();
    $("#PnlGestionColores").hide();
}

// Mostrar formulario de gestión de Colores
function ColoresIrAGestion() {
    $("#PnlGridColores").hide();
    $("#PnlGestionColores").show();
}
