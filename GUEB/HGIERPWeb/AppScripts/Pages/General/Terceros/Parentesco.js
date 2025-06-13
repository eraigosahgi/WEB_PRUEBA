
//DevExpress.localization.locale(navigator.language);

var Parentesco = [];
var Agregar = false;
var Editar = false;
var Eliminar = false;
var CodigoParentescoGlobal;
//MODIFICAR CODIGO DE PERMISO SEGUN EL CASO
var codpermiso_Parentesco = "27101011";

Parentesco_Storage = [];
AlmacenParentesco = new DevExpress.data.ArrayStore({
    key: "StrIdParentesco",
    data: Parentesco_Storage
});

app.controller('ConsultaParentescoController', function ConsultaParentescoController($scope, $rootScope, $location, SrvParentesco) {

    Maestro_Parentesco_Obtener();

    function Maestro_Parentesco_Obtener() {

        $("#gridParentesco").dxDataGrid({});
        Parentesco_Storage = [];
        AlmacenParentesco = new DevExpress.data.ArrayStore({
            key: "StrIdParentesco",
            data: Parentesco_Storage,
            onPush: function (changes) {
                $("#gridParentesco").dxDataGrid("instance").refresh();
            },
        });
        SrvParentesco.Obtener().then(function (response) {
            $rootScope.consultarParentesco(response);
        });
    }

    $scope.CodigoParentesco;
    //Consultar Parentesco
    $rootScope.consultarParentesco = function (data) {

        Agregar = data.Ingresar;
        Editar = data.Editar;
        Eliminar = data.Eliminar;

        data = data.Datos;
        Parentesco = data;
        $rootScope.cargarParentesco(Parentesco);
        $("#gridParentesco").dxDataGrid({
            dataSource: {
                store: AlmacenParentesco,
                reshapeOnPush: true,
                pushAggregationTimeout: 100,
            },
            "export": {
                enabled: true,
                fileName: "Parentesco",
                id: "BtnExportar",
                allowExportSelectedData: false, texts: { exportAll: "Exportar a Excel" }
            },
            rowAlternationEnabled: true,
            showRowLines: true,
            showColumnLines: true,
            showBorders: true,
            focusedRowEnabled: true,
            key: ["StrIdParentesco"],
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
                            Maestro_Parentesco_Obtener();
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
				            ParentescoIrAGestion();
				            $rootScope.nuevaParentesco();
				        }
				    }
				})
            },
            onFocusedRowChanged: function (e) {
                try {
                    CodigoParentescoGlobal = e.row.key;
                } catch (e) {
                    $("#gridParentesco").dxDataGrid("instance").refresh();
                }
            },
            columns: [
			    {
			        caption: "Gestión",
			        width: 100,
			        showInColumnChooser: false,
			        allowExporting: false,
			        cellTemplate: function (container, options) {

			            Editar = (Editar == true || Editar == "inline-block") ? "inline-block" : "none";
			            Eliminar = (Eliminar == true || Eliminar == "inline-block") ? "inline-block" : "none";

			            $("<div style='display: flex; justify-content: space-around; flex-wrap: nowrap;'>")
                        .append(
                                $("<a style='scale: 1.2; text-decoration: none; margin-right:10px; display:inline-block' title='Ver' class='dx-link dx-link-edit dx-icon-info dx-ver-gestion'></a>&nbsp;&nbsp; ").dxButton({
                                        elementAttr: { title: "Ver" },
                                        onClick: function () {
                                            ParentescoIrAGestion();
                                            var data = {
                                                StrIdParentesco: options.data.StrIdParentesco,
                                                StrDescripcion: options.data.StrDescripcion,
                                            };
                                            $rootScope.editarParentesco(data, true);
                                        }
                                    }).removeClass("dx-button dx-button-normal dx-widget")
                            )
						    .append(
                                $("<a style='scale: 1.2; text-decoration: none; margin-right:10px; display:" + Editar + " ' title='Editar' class='dx-link dx-link-edit dx-icon-edit' ></a>&nbsp;&nbsp; ").dxButton({
							        elementAttr: { title: "Editar" },
							        onClick: function () {
							            ParentescoIrAGestion();
							            $rootScope.editarParentesco(options.data);
							        }
							    }).removeClass("dx-button dx-button-normal dx-widget")
					    )
					    .append(
                                $("<a style='scale: 1.2; text-decoration: none; display:" + Eliminar + "' class='dx-link dx-link-delete dx-icon-trash dx-eliminar-gestion'></a>&nbsp;&nbsp;").dxButton({
							        elementAttr: { title: "Eliminar" },
							        onClick: function () {
							            //Eliminar
							            LoadSwalConfirm('error', 'Proceso', '¿Desea eliminar el registro ' + options.data.StrIdParentesco + '?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.EliminarParentesco, options.data.StrIdParentesco);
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
				    dataField: 'StrIdParentesco'
				},
                {
                    caption: 'Descripción',
                    dataType: 'string',
                    dataField: 'StrDescripcion'
                },

            ]
        });
    }

    //Eliminar Parentesco
    $rootScope.EliminarParentesco = function (Parentesco) {
        SrvParentesco.Eliminar(Parentesco).then(function (data) {
            AlmacenParentesco.push([{
                type: "remove",
                key: Parentesco
            }]);

            DevExpress.ui.notify("Registro eliminado con éxito", 'success', 3000);
        });
    }

    // Botón actualizar
    $("#BtnActualizarParentesco").dxButton({
        icon: "refresh", elementAttr: { title: "Actualizar" },
        onClick: function (e) {
            Maestro_Parentesco_Obtener();
        }
    });

    //Carga los Datos al array
    $rootScope.cargarParentesco = function (data) {
        if (data != "") {
            data.forEach(function (d) {
                Parentesco_Storage = d;
                AlmacenParentesco.push([{ type: "insert", data: Parentesco_Storage }]);
            });
        }
        //$("#gridParentesco").dxDataGrid("instance").refresh();
    }
});

//Controlador de gestión de la Parentesco
app.controller('GestionParentescoController', function GestionParentescoController($scope, $rootScope, $location, SrvComboTabla, SrvListaGenerica, SrvParentesco) {

    var Datos_Parentesco_StrIdParentesco,
        Datos_Parentesco_StrDescripcion,
		Proceso = "Nuevo";

    var ValidarGestionParentesco = "ValidarGestionParentesco";
    $("#validacion_Parentesco").dxValidationSummary(
	{
	    validationGroup: ValidarGestionParentesco
	});

    // Código
    $('#txtParentesco_StrIdParentesco').dxTextBox({
        tabIndex: codpermiso_Parentesco + '0',
        label: "Código",
        accessKey: 'Parentesco_StrIdParentesco',
        onValueChanged: function (data) {
            Datos_Parentesco_StrIdParentesco = data.value;
            $('#txtParentesco_StrIdParentesco').dxTextBox({}).dxValidator({
                validationGroup: ValidarGestionParentesco,
                validationRules: [
                {
                    type: 'required',
                    message: 'Código requerido.'
                }, {
                    type: 'stringLength',
                    max: 50,
                    min: 1,
                    message: "Código no puede ser mayor a 50 caracteres."
                }, {
                    type: "pattern",
                    pattern: "^[a-zA-Z0-9]+$",
                    message: "Código no permite caracteres especiales."
                }]
            });
        },
    }).dxValidator({
        validationGroup: ValidarGestionParentesco,
        validationRules: [
        {
            type: "required",
            message: "Código requerido."
        }, {
            type: "stringLength",
            max: 50,
            min: 1,
            message: "Código no puede ser mayor a 50 caracteres."
        }, {
            type: "pattern",
            pattern: "^[a-zA-Z0-9]+$",
            message: "Código no permite caracteres especiales."
        }]
    });

    $('#txtParentesco_StrDescripcion').dxTextBox({
        tabIndex: codpermiso_Parentesco + '1',
        label: "Descripción",
        accessKey: 'Parentesco_StrDescripcion',
        onValueChanged: function (data) {
            Datos_Parentesco_StrDescripcion = data.value;
            $('#txtParentesco_StrDescripcion').dxTextBox({}).dxValidator({
                validationGroup: ValidarGestionParentesco,
                validationRules: [
                {
                    type: 'required',
                    message: 'Descripción requerida.'
                }, {
                    type: 'stringLength',
                    max: 50,
                    min: 1,
                    message: 'Descripción no puede ser mayor a 50 caracteres.'
                }]
            });
        },
    }).dxValidator({
        validationGroup: ValidarGestionParentesco,
        validationRules: [
        {
            type: 'required',
            message: 'Descripción requerida.'
        }, {
            type: 'stringLength',
            max: 50,
            min: 1,
            message: 'Descripción no puede ser mayor a 50 caracteres.'
        }]
    });

    // Botón Guardar
    $("#BtnGuardarParentesco").dxButton({
        tabIndex: codpermiso_Parentesco + '2',
        icon: 'save',
        text: "Guardar",
        type: "default",
        validationGroup: ValidarGestionParentesco,
        onClick: function (e) {

            $('#txtParentesco_StrIdParentesco').dxTextBox({}).dxValidator({
                validationGroup: ValidarGestionParentesco,
                validationRules: [
                {
                    type: "required",
                    message: "Código requerido."
                }, {
                    type: "stringLength",
                    max: 50,
                    min: 1,
                    message: "Código no puede ser mayor a 50 caracteres."
                }, {
                    type: "pattern",
                    pattern: "^[a-zA-Z0-9]+$",
                    message: "Código no permite caracteres especiales."
                }]
            });

            $('#txtParentesco_StrDescripcion').dxTextBox({}).dxValidator({
                validationGroup: ValidarGestionParentesco,
                validationRules: [
                {
                    type: 'required',
                    message: 'Descripción requerida.'
                }, {
                    type: 'stringLength',
                    max: 50,
                    min: 1,
                    message: 'Descripción no puede ser mayor a 50 caracteres.'
                }]
            });

            var result = e.validationGroup.validate();
            if (result.isValid) {
                GuardarParentesco();
            }
        }
    });

    // Guardar Parentesco
    function GuardarParentesco() {
        //Nuevo
        if (Proceso == "Nuevo") {

            var ObjParentesco = ({
                StrIdParentesco: Datos_Parentesco_StrIdParentesco,
                StrDescripcion: Datos_Parentesco_StrDescripcion,

            });

            var existe_parentesco = MaestroExiste_v2(AlmacenParentesco, 'StrIdParentesco', Datos_Parentesco_StrIdParentesco, 'Parentesco');

            if (!existe_parentesco) {
                SrvParentesco.Guardar(ObjParentesco).then(function (data) {
                    data = data.Datos;
                    var NuevaParentesco = [{
                        StrIdParentesco: data.StrIdParentesco,
                        StrDescripcion: data.StrDescripcion,

                    }];

                    CodigoParentescoGlobal = data.StrIdParentesco;
                    $rootScope.cargarParentesco(NuevaParentesco);
                    FocoRegistro(data.StrIdParentesco);
                    //$("#gridParentesco").dxDataGrid("instance").refresh();
                    //$("#gridParentesco").dxDataGrid("instance").focus();

                    ParentescoIrAConsulta();
                    //LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
                    DevExpress.ui.notify("Registro almacenado con éxito", 'success', 3000);

                }, function (response) {
			        $('#Parentesco_StrIdParentesco').focus();
			    });
            }
        }

        //Editar
        if (Proceso == "Editar") {

            var ObjParentesco = ({
                StrIdParentesco: Datos_Parentesco_StrIdParentesco,
                StrDescripcion: Datos_Parentesco_StrDescripcion,

            });

            SrvParentesco.Editar(ObjParentesco, CodigoParentescoGlobal).then(function (data) {
                data = data.Datos;
                var ParentescoActualizada = {
                    StrIdParentesco: data.StrIdParentesco,
                    StrDescripcion: data.StrDescripcion,

                };

                //Si solo cambio datos de la Parentesco, entonces solo hacemos update
                AlmacenParentesco.push([{
                    type: "update",
                    key: CodigoParentescoGlobal,
                    data: ParentescoActualizada
                }]);

                CodigoParentescoGlobal = data.StrIdParentesco;
                limpiarParentesco();
                FocoRegistro(data.StrIdParentesco);
                //$("#gridParentesco").dxDataGrid("instance").refresh();
                //$("#gridParentesco").dxDataGrid("instance").focus();
                //LoadSwalBasic('success', 'Notificación', 'Registro actualizado correctamente.', 'btn btn-success', 'Aceptar');
                DevExpress.ui.notify("Registro actualizado con éxito", 'success', 3000);

                ParentescoIrAConsulta();
            }, function (response) {
                $('#Parentesco_StrIdParentesco').focus();
            });
        }

    }

    function FocoRegistro(registro) {
        setTimeout(function () {
            $("#gridParentesco").dxDataGrid({ focusedRowKey: registro });
        }, 500);
    }

    //Nuevo
    $rootScope.nuevaParentesco = function () {
        // Limpiar formulario
        limpiarParentesco();

        Proceso = "Nuevo";

        $('input[accesskey="Parentesco_StrIdParentesco"]').attr('id', 'Parentesco_StrIdParentesco');
        $('#Parentesco_StrIdParentesco').focus();

    }

    //Editar
    $rootScope.editarParentesco = function (data, solo_ver) {

        //Se agrega este proceso para validar si el usuario le dio ver o editar
        if (solo_ver == undefined) {
            solo_ver = false;
        }

        CodigoParentescoGlobal = data.StrIdParentesco;
        //MODIFICAR EL SEGUNDO PARAMETRO SEGUN SEA EL CASO (BLOQUEO)
        Set_Parentesco_StrIdParentesco(data.StrIdParentesco, solo_ver);
        Set_Parentesco_StrDescripcion(data.StrDescripcion, solo_ver);


        Proceso = "Editar";
        $("#txtParentesco_StrIdParentesco").dxTextBox({ disabled: true });
        $("#BtnGuardarParentesco").dxButton({
            visible: !solo_ver//Se agrega este proceso para validar si el usuario le dio ver o editar
        });
        //MODIFICAR "CONTROLADOR_CAMPO" por el campo siguiente que debe tener el focus al editar
        $('input[accesskey="Parentesco_StrDescripcion"]').attr('id', 'Parentesco_StrDescripcion');
        $('#Parentesco_StrDescripcion').focus();

    }

    // Función para limpiar el formulario de Parentesco
    limpiarParentesco = function () {
        //AGREGAR EL PARAMETRO FALSE SI SE DESEA DESBLOQUEAR
        Set_Parentesco_StrIdParentesco('', false);
        Set_Parentesco_StrDescripcion('', false);


        Proceso = "Nuevo";
        $('.validation-summary-errors').remove();
        $("#BtnGuardarParentesco").dxButton({
            visible: true//Se agrega este proceso para validar si el usuario le dio ver o editar
        });
    }

    $("#BtnCancelarParentesco").dxButton({
        tabIndex: codpermiso_Parentesco + '3',
        icon: "close",
        text: "Cerrar",
        type: "normal",
        onClick: function (e) {
            ParentescoIrAConsulta();
        }
    });

    document.addEventListener('keyup', function (evt) {
        //Validamos tecla F2 para actualizar
        if (evt.key == 'F2' && Editar == "visibility") {
            //Validamos si la clave primaria del maestro esta llena
            if (CodigoParentescoGlobal != undefined && CodigoParentescoGlobal != "") {
                AlmacenParentesco.byKey(CodigoParentescoGlobal).done(function (data) {
                    ParentescoIrAGestion();
                    $rootScope.editarParentesco(data);
                }).fail(function (error) {
                    console.log(error);
                });
            }
        }
    });
});

// Funciones para asignar valores a los campos
function Set_Parentesco_StrIdParentesco(StrIdParentesco_Parentesco, deshabilitado) {
    $('#txtParentesco_StrIdParentesco').dxTextBox({ value: StrIdParentesco_Parentesco, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Parentesco_StrDescripcion(StrDescripcion_Parentesco, deshabilitado) {
    $('#txtParentesco_StrDescripcion').dxTextBox({ value: StrDescripcion_Parentesco, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}



// Mostrar lista de Parentesco
function ParentescoIrAConsulta() {
    $("#PnlGridParentesco").show();
    $("#PnlGestionParentesco").hide();
}

// Mostrar formulario de gestión de Parentesco
function ParentescoIrAGestion() {
    $("#PnlGridParentesco").hide();
    $("#PnlGestionParentesco").show();
}