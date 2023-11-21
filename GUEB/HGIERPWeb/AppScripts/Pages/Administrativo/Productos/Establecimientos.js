
//DevExpress.localization.locale(navigator.language);

var Establecimientos = [];
var Agregar = false;
var Editar = false;
var Eliminar = false;
var CodigoEstablecimientosGlobal;

var codpermiso_Establecimientos = "23101114";

Establecimientos_Storage = [];
AlmacenEstablecimientos = new DevExpress.data.ArrayStore({
    key: "StrIdEstablecimiento",
    data: Establecimientos_Storage
});

app.controller('ConsultaEstablecimientosController', function ConsultaEstablecimientosController($scope, $rootScope, $location, SrvEstablecimientos) {

    Maestro_Establecimientos_Obtener();

    function Maestro_Establecimientos_Obtener() {

        $("#gridEstablecimientos").dxDataGrid({});
        Establecimientos_Storage = [];
        AlmacenEstablecimientos = new DevExpress.data.ArrayStore({
            key: "StrIdEstablecimiento",
            data: Establecimientos_Storage,
            onPush: function (changes) {
                $("#gridEstablecimientos").dxDataGrid("instance").refresh();
            },
        });
        SrvEstablecimientos.Obtener().then(function (response) {
            $rootScope.consultarEstablecimientos(response);
        });
    }

    $scope.CodigoEstablecimientos;
    //Consultar Establecimientos
    $rootScope.consultarEstablecimientos = function (data) {

        Agregar = data.Ingresar;
        Editar = data.Editar;
        Eliminar = data.Eliminar;

        data = data.Datos;
        Establecimientos = data;
        $rootScope.cargarEstablecimientos(Establecimientos);
        $("#gridEstablecimientos").dxDataGrid({
            dataSource: {
                store: AlmacenEstablecimientos,
                reshapeOnPush: true,
                pushAggregationTimeout: 100,
            },
            "export": {
                enabled: true,
                fileName: "Establecimientos",
                id: "BtnExportar",
                allowExportSelectedData: false, texts: { exportAll: "Exportar a Excel" }
            },
            rowAlternationEnabled: true,
            showRowLines: true,
            showColumnLines: true,
            showBorders: true,
            focusedRowEnabled: true,
            key: ["StrIdEstablecimiento"],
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
                            Maestro_Establecimientos_Obtener();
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
				            EstablecimientosIrAGestion();
				            $rootScope.nuevaEstablecimientos();
				        }
				    }
				})
            },
            onFocusedRowChanged: function (e) {
                try {
                    CodigoEstablecimientosGlobal = e.row.key;
                } catch (e) {
                    $("#gridEstablecimientos").dxDataGrid("instance").refresh();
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
							            EstablecimientosIrAGestion();
							            $rootScope.editarEstablecimientos(options.data);
							        }
							    }).removeClass("dx-button dx-button-normal dx-widget")
					    )
					    .append(
							    $("<a style='display: inline-block; text-decoration: none; visibility:" + Eliminar + "' class='dx-link dx-link-delete dx-icon-trash'></a>&nbsp;&nbsp;").dxButton({
							        elementAttr: { title: "Eliminar" },
							        elementAttr: { title: "Eliminar" },
							        onClick: function () {
							            //Eliminar
							            LoadSwalConfirm('error', 'Proceso', '¿Desea eliminar el registro ' + options.data.StrIdEstablecimiento + '?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.EliminarEstablecimientos, options.data.StrIdEstablecimiento);
							        }
							    }).removeClass("dx-button dx-button-normal dx-widget")
					    )
						    .append($(""))
						    .appendTo(container);
			        }
			    },
				{
				    caption: 'Código',
				    dataField: 'StrIdEstablecimiento',
				    dataType: "string",
				},
                {
                    caption: 'Descripción',
                    dataField: 'StrDescripcion',
                    dataType: "string",
                },

            ]
        });
    }

    //Eliminar Establecimientos
    $rootScope.EliminarEstablecimientos = function (Establecimientos) {
        SrvEstablecimientos.Eliminar(Establecimientos).then(function (data) {
            AlmacenEstablecimientos.push([{
                type: "remove",
                key: Establecimientos
            }]);

            DevExpress.ui.notify("Registro eliminado con éxito", 'success', 3000);
        });
    }

    // Botón actualizar
    $("#BtnActualizarEstablecimientos").dxButton({
        icon: "refresh", elementAttr: { title: "Actualizar" },
        onClick: function (e) {
            Maestro_Establecimientos_Obtener();
        }
    });

    //Carga los Datos al array
    $rootScope.cargarEstablecimientos = function (data) {
        if (data != "") {
            data.forEach(function (d) {
                Establecimientos_Storage = d;
                AlmacenEstablecimientos.push([{ type: "insert", data: Establecimientos_Storage }]);
            });
        }
    }
});

//Controlador de gestión de la Establecimientos
app.controller('GestionEstablecimientosController', function GestionEstablecimientosController($scope, $rootScope, $location, SrvComboTabla, SrvListaGenerica, SrvEstablecimientos) {

    var Datos_Establecimientos_StrIdEstablecimiento,
        Datos_Establecimientos_StrDescripcion,


		Proceso = "Nuevo";

    var ValidarGestionEstablecimientos = "ValidarGestionEstablecimientos";
    $("#validacion_Establecimientos").dxValidationSummary(
	{
	    validationGroup: ValidarGestionEstablecimientos
	});

    // Código
    $('#txtEstablecimientos_StrIdEstablecimiento').dxTextBox({
        tabIndex: codpermiso_Establecimientos + '0',
        accessKey: 'Establecimientos_StrIdEstablecimiento',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Establecimientos_StrIdEstablecimiento = data.value;

            // Validar campo
            if (Datos_Establecimientos_StrIdEstablecimiento == '' || Datos_Establecimientos_StrIdEstablecimiento == null || Datos_Establecimientos_StrIdEstablecimiento.length > 50) {
                $('#txtEstablecimientos_StrIdEstablecimiento').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionEstablecimientos,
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
        onFocusOut: function (data) {
            if (Proceso == 'Nuevo') {
                MaestroExiste_v2(AlmacenEstablecimientos, 'StrIdEstablecimiento', data.component._changedValue, 'Establecimientos');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionEstablecimientos,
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

    $('#txtEstablecimientos_StrDescripcion').dxTextBox({
        tabIndex: codpermiso_Establecimientos + '1',
        accessKey: 'Establecimientos_StrDescripcion',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Establecimientos_StrDescripcion = data.value;

            // Validar campo
            if (Datos_Establecimientos_StrDescripcion == '' || Datos_Establecimientos_StrDescripcion == null || Datos_Establecimientos_StrDescripcion.length > 50) {
                $('#txtEstablecimientos_StrDescripcion').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionEstablecimientos,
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
        validationGroup: ValidarGestionEstablecimientos,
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



    // Botón Guardar
    $("#BtnGuardarEstablecimientos").dxButton({
        tabIndex: codpermiso_Establecimientos + '2',
        icon: 'save',
        text: "Guardar",
        type: "default",
        validationGroup: ValidarGestionEstablecimientos,
        onClick: function (e) {
            // Validar campo vacío
            if (Datos_Establecimientos_StrIdEstablecimiento == '' || Datos_Establecimientos_StrIdEstablecimiento == null) {
                $('#txtEstablecimientos_StrIdEstablecimiento').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionEstablecimientos,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Código requerido(a)'
                    }]
                });
            }

            // Validar campo vacío
            if (Datos_Establecimientos_StrDescripcion == '' || Datos_Establecimientos_StrDescripcion == null) {
                $('#txtEstablecimientos_StrDescripcion').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionEstablecimientos,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Descripción requerido(a)'
                    }]
                });
            }
            var result = e.validationGroup.validate();
            if (result.isValid) {
                GuardarEstablecimientos();
            }
        }
    });

    // Guardar Establecimientos
    function GuardarEstablecimientos() {
        //Nuevo
        if (Proceso == "Nuevo") {

            var ObjEstablecimientos = ({
                StrIdEstablecimiento: Datos_Establecimientos_StrIdEstablecimiento,
                StrDescripcion: Datos_Establecimientos_StrDescripcion,

            });

            SrvEstablecimientos.Guardar(ObjEstablecimientos).then(function (data) {
                data = data.Datos;
                var NuevaEstablecimientos = [{
                    StrIdEstablecimiento: data.StrIdEstablecimiento,
                    StrDescripcion: data.StrDescripcion,

                }];

                CodigoEstablecimientosGlobal = data.StrIdEstablecimiento;
                $rootScope.cargarEstablecimientos(NuevaEstablecimientos);
                FocoRegistro(data.StrIdEstablecimiento);

                EstablecimientosIrAConsulta();
                LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
            }
			, function (response) {
			    $('#Establecimientos_StrIdEstablecimiento').focus();
			}
			);
        }

        //Editar
        if (Proceso == "Editar") {

            var ObjEstablecimientos = ({
                StrIdEstablecimiento: Datos_Establecimientos_StrIdEstablecimiento,
                StrDescripcion: Datos_Establecimientos_StrDescripcion,

            });

            SrvEstablecimientos.Editar(ObjEstablecimientos, CodigoEstablecimientosGlobal).then(function (data) {
                data = data.Datos;
                var EstablecimientosActualizada = {
                    StrIdEstablecimiento: data.StrIdEstablecimiento,
                    StrDescripcion: data.StrDescripcion,

                };

                //Si solo cambio datos de la Establecimientos, entonces solo hacemos update
                AlmacenEstablecimientos.push([{
                    type: "update",
                    key: CodigoEstablecimientosGlobal,
                    data: EstablecimientosActualizada
                }]);

                CodigoEstablecimientosGlobal = data.StrIdEstablecimiento;
                limpiarEstablecimientos();
                FocoRegistro(data.StrIdEstablecimiento);

                LoadSwalBasic('success', 'Notificación', 'Registro actualizado correctamente.', 'btn btn-success', 'Aceptar');

                EstablecimientosIrAConsulta();
            }, function (response) {
                $('#Establecimientos_StrIdEstablecimiento').focus();
            });
        }

    }

    function FocoRegistro(registro) {
        setTimeout(function () {
            $("#gridEstablecimientos").dxDataGrid({ focusedRowKey: registro });
        }, 500);
    }

    //Nuevo
    $rootScope.nuevaEstablecimientos = function () {
        // Limpiar formulario
        limpiarEstablecimientos();

        Proceso = "Nuevo";

        $('input[accesskey="Establecimientos_StrIdEstablecimiento"]').attr('id', 'Establecimientos_StrIdEstablecimiento');        
        setTimeout(function () {
            $('#Establecimientos_StrIdEstablecimiento').focus();
        }, 300);
    }

    //Editar
    $rootScope.editarEstablecimientos = function (data) {
        CodigoEstablecimientosGlobal = data.StrIdEstablecimiento;
        Set_Establecimientos_StrIdEstablecimiento(data.StrIdEstablecimiento, true);
        Set_Establecimientos_StrDescripcion(data.StrDescripcion, false);


        Proceso = "Editar";

        //MODIFICAR "CONTROLADOR_CAMPO" por el campo siguiente que debe tener el focus al editar
        $('input[accesskey="Establecimientos_StrDescripcion"]').attr('id', 'Establecimientos_StrDescripcion');       
        setTimeout(function () {
            $('#Establecimientos_StrDescripcion').focus();
        }, 300);

    }

    // Función para limpiar el formulario de Establecimientos
    limpiarEstablecimientos = function () {

        Set_Establecimientos_StrIdEstablecimiento('', false);
        Set_Establecimientos_StrDescripcion('', false);


        Proceso = "Nuevo";
        $('.validation-summary-errors').remove();
    }

    $("#BtnCancelarEstablecimientos").dxButton({
        tabIndex: codpermiso_Establecimientos + '3',
        icon: "close",
        text: "Cerrar",
        type: "normal",
        onClick: function (e) {
            EstablecimientosIrAConsulta();
        }
    });

    document.addEventListener('keyup', function (evt) {
        //Validamos tecla F2 para actualizar
        if (evt.key == 'F2' && Editar == "visibility") {
            //Validamos si la clave primaria del maestro esta llena
            if (CodigoEstablecimientosGlobal != undefined && CodigoEstablecimientosGlobal != "") {
                AlmacenEstablecimientos.byKey(CodigoEstablecimientosGlobal).done(function (data) {
                    EstablecimientosIrAGestion();
                    $rootScope.editarEstablecimientos(data);
                }).fail(function (error) {
                    console.log(error);
                });
            }
        }
    });
});

// Funciones para asignar valores a los campos
function Set_Establecimientos_StrIdEstablecimiento(StrIdEstablecimiento_Establecimientos, deshabilitado) {
    $('#txtEstablecimientos_StrIdEstablecimiento').dxTextBox({ value: StrIdEstablecimiento_Establecimientos, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Establecimientos_StrDescripcion(StrDescripcion_Establecimientos, deshabilitado) {
    $('#txtEstablecimientos_StrDescripcion').dxTextBox({ value: StrDescripcion_Establecimientos, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}



// Mostrar lista de Establecimientos
function EstablecimientosIrAConsulta() {
    $("#PnlGridEstablecimientos").show();
    $("#PnlGestionEstablecimientos").hide();
}

// Mostrar formulario de gestión de Establecimientos
function EstablecimientosIrAGestion() {
    $("#PnlGridEstablecimientos").hide();
    $("#PnlGestionEstablecimientos").show();
}
