
//DevExpress.localization.locale(navigator.language);

var ReferenciaMarca = [];
var Agregar = false;
var Editar = false;
var Eliminar = false;
var CodigoReferenciaMarcaGlobal;
//MODIFICAR CODIGO DE PERMISO SEGUN EL CASO
var codpermiso_ReferenciaMarca = "2710125";

ReferenciaMarca_Storage = [];
AlmacenReferenciaMarca = new DevExpress.data.ArrayStore({
    key: "StrIdReferenciaMarca",
    data: ReferenciaMarca_Storage
});

app.controller('ConsultaReferenciaMarcaController', function ConsultaReferenciaMarcaController($scope, $rootScope, $location, SrvReferenciaMarca) {

    Maestro_ReferenciaMarca_Obtener();

    function Maestro_ReferenciaMarca_Obtener() {

        $("#gridReferenciaMarca").dxDataGrid({});
        ReferenciaMarca_Storage = [];
        AlmacenReferenciaMarca = new DevExpress.data.ArrayStore({
            key: "StrIdReferenciaMarca",
            data: ReferenciaMarca_Storage,
            onPush: function (changes) {
                $("#gridReferenciaMarca").dxDataGrid("instance").refresh();
            },
        });
        SrvReferenciaMarca.Obtener().then(function (response) {
            $rootScope.consultarReferenciaMarca(response);
        });
    }

    $scope.CodigoReferenciaMarca;
    //Consultar ReferenciaMarca
    $rootScope.consultarReferenciaMarca = function (data) {

        Agregar = data.Ingresar;
        Editar = data.Editar;
        Eliminar = data.Eliminar;

        data = data.Datos;
        ReferenciaMarca = data;
        $rootScope.cargarReferenciaMarca(ReferenciaMarca);
        $("#gridReferenciaMarca").dxDataGrid({
            dataSource: {
                store: AlmacenReferenciaMarca,
                reshapeOnPush: true,
                pushAggregationTimeout: 100,
            },
            "export": {
                enabled: true,
                fileName: "ReferenciaMarca",
                id: "BtnExportar",
                allowExportSelectedData: false, texts: { exportAll: "Exportar a Excel" }
            },
            rowAlternationEnabled: true,
            showRowLines: true,
            showColumnLines: true,
            showBorders: true,
            focusedRowEnabled: true,
            key: ["StrIdReferenciaMarca"],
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
                            Maestro_ReferenciaMarca_Obtener();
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
				            ReferenciaMarcaIrAGestion();
				            $rootScope.nuevaReferenciaMarca();
				        }
				    }
				})
            },
            onFocusedRowChanged: function (e) {
                try {
                    CodigoReferenciaMarcaGlobal = e.row.key;
                } catch (e) {
                    $("#gridReferenciaMarca").dxDataGrid("instance").refresh();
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
							            ReferenciaMarcaIrAGestion();
							            $rootScope.editarReferenciaMarca(options.data);
							        }
							    }).removeClass("dx-button dx-button-normal dx-widget")
					    )
					    .append(
							    $("<a style='display: inline-block; text-decoration: none; visibility:" + Eliminar + "' class='dx-link dx-link-delete dx-icon-trash'></a>&nbsp;&nbsp;").dxButton({
							        elementAttr: { title: "Eliminar" },
							        elementAttr: { title: "Eliminar" },
							        onClick: function () {
							            //Eliminar
							            LoadSwalConfirm('error', 'Proceso', '¿Desea eliminar el registro ' + options.data.StrIdReferenciaMarca + '?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.EliminarReferenciaMarca, options.data.StrIdReferenciaMarca);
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
				    dataField: 'StrIdReferenciaMarca'
				},
                {
                    caption: 'Descripción',
                    dataType: 'string',
                    dataField: 'StrDescripcion'
                },

            ]
        });
    }

    //Eliminar ReferenciaMarca
    $rootScope.EliminarReferenciaMarca = function (ReferenciaMarca) {
        SrvReferenciaMarca.Eliminar(ReferenciaMarca).then(function (data) {
            AlmacenReferenciaMarca.push([{
                type: "remove",
                key: ReferenciaMarca
            }]);

            DevExpress.ui.notify("Registro eliminado con éxito", 'success', 3000);
        });
    }

    // Botón actualizar
    $("#BtnActualizarReferenciaMarca").dxButton({
        icon: "refresh", elementAttr: { title: "Actualizar" },
        onClick: function (e) {
            Maestro_ReferenciaMarca_Obtener();
        }
    });

    //Carga los Datos al array
    $rootScope.cargarReferenciaMarca = function (data) {
        if (data != "") {
            data.forEach(function (d) {
                ReferenciaMarca_Storage = d;
                AlmacenReferenciaMarca.push([{ type: "insert", data: ReferenciaMarca_Storage }]);
            });
        }
        //$("#gridReferenciaMarca").dxDataGrid("instance").refresh();
    }
});

//Controlador de gestión de la ReferenciaMarca
app.controller('GestionReferenciaMarcaController', function GestionReferenciaMarcaController($scope, $rootScope, $location, SrvComboTabla, SrvListaGenerica, SrvReferenciaMarca) {

    var Datos_ReferenciaMarca_StrIdReferenciaMarca,
        Datos_ReferenciaMarca_StrDescripcion,


		Proceso = "Nuevo";

    var ValidarGestionReferenciaMarca = "ValidarGestionReferenciaMarca";
    $("#validacion_ReferenciaMarca").dxValidationSummary(
	{
	    validationGroup: ValidarGestionReferenciaMarca
	});

    // Código
    $('#txtReferenciaMarca_StrIdReferenciaMarca').dxTextBox({
        tabIndex: codpermiso_ReferenciaMarca + '0',
        accessKey: 'ReferenciaMarca_StrIdReferenciaMarca',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_ReferenciaMarca_StrIdReferenciaMarca = data.value;

            // Validar campo vacío
            if (Datos_ReferenciaMarca_StrIdReferenciaMarca == '' || Datos_ReferenciaMarca_StrIdReferenciaMarca == null) {
                $('#txtReferenciaMarca_StrIdReferenciaMarca').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionReferenciaMarca,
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
                MaestroExiste_v2(AlmacenReferenciaMarca, 'StrIdReferenciaMarca', data.component._changedValue, 'ReferenciaMarca');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionReferenciaMarca,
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

    $('#txtReferenciaMarca_StrDescripcion').dxTextBox({
        tabIndex: codpermiso_ReferenciaMarca + '1',
        accessKey: 'ReferenciaMarca_StrDescripcion',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_ReferenciaMarca_StrDescripcion = data.value;

            // Validar campo vacío
            if (Datos_ReferenciaMarca_StrDescripcion == '' || Datos_ReferenciaMarca_StrDescripcion == null) {
                $('#txtReferenciaMarca_StrDescripcion').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionReferenciaMarca
                });
            }
        },
    }).dxValidator({
        validationGroup: ValidarGestionReferenciaMarca
    });



    // Botón Guardar
    $("#BtnGuardarReferenciaMarca").dxButton({
        tabIndex: codpermiso_ReferenciaMarca + '2',
        icon: 'save',
        text: "Guardar",
        type: "default",
        validationGroup: ValidarGestionReferenciaMarca,
        onClick: function (e) {

            // Validar campo vacío
            if (Datos_ReferenciaMarca_StrIdReferenciaMarca == '' || Datos_ReferenciaMarca_StrIdReferenciaMarca == null) {
                $('#txtReferenciaMarca_StrIdReferenciaMarca').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionReferenciaMarca,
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
                GuardarReferenciaMarca();
            }
        }
    });

    // Guardar ReferenciaMarca
    function GuardarReferenciaMarca() {
        //Nuevo
        if (Proceso == "Nuevo") {

            var ObjReferenciaMarca = ({
                StrIdReferenciaMarca: Datos_ReferenciaMarca_StrIdReferenciaMarca,
                StrDescripcion: Datos_ReferenciaMarca_StrDescripcion,

            });

            SrvReferenciaMarca.Guardar(ObjReferenciaMarca).then(function (data) {
                data = data.Datos;
                var NuevaReferenciaMarca = [{
                    StrIdReferenciaMarca: data.StrIdReferenciaMarca,
                    StrDescripcion: data.StrDescripcion,

                }];

                CodigoReferenciaMarcaGlobal = data.StrIdReferenciaMarca;
                $rootScope.cargarReferenciaMarca(NuevaReferenciaMarca);
                FocoRegistro(data.StrIdReferenciaMarca);
                //$("#gridReferenciaMarca").dxDataGrid("instance").refresh();
                //$("#gridReferenciaMarca").dxDataGrid("instance").focus();

                ReferenciaMarcaIrAConsulta();
                LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
            }
			, function (response) {
			    $('#ReferenciaMarca_StrIdReferenciaMarca').focus();
			}
			);
        }

        //Editar
        if (Proceso == "Editar") {

            var ObjReferenciaMarca = ({
                StrIdReferenciaMarca: Datos_ReferenciaMarca_StrIdReferenciaMarca,
                StrDescripcion: Datos_ReferenciaMarca_StrDescripcion,

            });

            SrvReferenciaMarca.Editar(ObjReferenciaMarca, CodigoReferenciaMarcaGlobal).then(function (data) {
                data = data.Datos;
                var ReferenciaMarcaActualizada = {
                    StrIdReferenciaMarca: data.StrIdReferenciaMarca,
                    StrDescripcion: data.StrDescripcion,

                };

                //Si solo cambio datos de la ReferenciaMarca, entonces solo hacemos update
                AlmacenReferenciaMarca.push([{
                    type: "update",
                    key: CodigoReferenciaMarcaGlobal,
                    data: ReferenciaMarcaActualizada
                }]);

                CodigoReferenciaMarcaGlobal = data.StrIdReferenciaMarca;
                limpiarReferenciaMarca();
                FocoRegistro(data.StrIdReferenciaMarca);
                //$("#gridReferenciaMarca").dxDataGrid("instance").refresh();
                //$("#gridReferenciaMarca").dxDataGrid("instance").focus();
                LoadSwalBasic('success', 'Notificación', 'Registro actualizado correctamente.', 'btn btn-success', 'Aceptar');

                ReferenciaMarcaIrAConsulta();
            }, function (response) {
                $('#ReferenciaMarca_StrIdReferenciaMarca').focus();
            });
        }

    }

    function FocoRegistro(registro) {
        setTimeout(function () {
            $("#gridReferenciaMarca").dxDataGrid({ focusedRowKey: registro });
        }, 500);
    }

    //Nuevo
    $rootScope.nuevaReferenciaMarca = function () {
        // Limpiar formulario
        limpiarReferenciaMarca();

        Proceso = "Nuevo";

        $('input[accesskey="ReferenciaMarca_StrIdReferenciaMarca"]').attr('id', 'ReferenciaMarca_StrIdReferenciaMarca');
        $('#ReferenciaMarca_StrIdReferenciaMarca').focus();

    }

    //Editar
    $rootScope.editarReferenciaMarca = function (data) {
        CodigoReferenciaMarcaGlobal = data.StrIdReferenciaMarca;
        //MODIFICAR EL SEGUNDO PARAMETRO SEGUN SEA EL CASO (BLOQUEO)
        Set_ReferenciaMarca_StrIdReferenciaMarca(data.StrIdReferenciaMarca, true);
        Set_ReferenciaMarca_StrDescripcion(data.StrDescripcion, false);


        Proceso = "Editar";

        //MODIFICAR "CONTROLADOR_CAMPO" por el campo siguiente que debe tener el focus al editar
        $('input[accesskey="ReferenciaMarca_StrDescripcion"]').attr('id', 'ReferenciaMarca_StrDescripcion');
        $('#ReferenciaMarca_StrDescripcion').focus();

    }

    // Función para limpiar el formulario de ReferenciaMarca
    limpiarReferenciaMarca = function () {
        //AGREGAR EL PARAMETRO FALSE SI SE DESEA DESBLOQUEAR
        Set_ReferenciaMarca_StrIdReferenciaMarca('', false);
        Set_ReferenciaMarca_StrDescripcion('', false);


        Proceso = "Nuevo";
        $('.validation-summary-errors').remove();
    }

    $("#BtnCancelarReferenciaMarca").dxButton({
        tabIndex: codpermiso_ReferenciaMarca + '3',
        icon: "close",
        text: "Cerrar",
        type: "normal",
        onClick: function (e) {
            ReferenciaMarcaIrAConsulta();
        }
    });

    document.addEventListener('keyup', function (evt) {
        //Validamos tecla F2 para actualizar
        if (evt.key == 'F2' && Editar == "visibility") {
            //Validamos si la clave primaria del maestro esta llena
            if (CodigoReferenciaMarcaGlobal != undefined && CodigoReferenciaMarcaGlobal != "") {
                AlmacenReferenciaMarca.byKey(CodigoReferenciaMarcaGlobal).done(function (data) {
                    ReferenciaMarcaIrAGestion();
                    $rootScope.editarReferenciaMarca(data);
                }).fail(function (error) {
                    console.log(error);
                });
            }
        }
    });
});

// Funciones para asignar valores a los campos
function Set_ReferenciaMarca_StrIdReferenciaMarca(StrIdReferenciaMarca_ReferenciaMarca, deshabilitado) {
    $('#txtReferenciaMarca_StrIdReferenciaMarca').dxTextBox({ value: StrIdReferenciaMarca_ReferenciaMarca, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_ReferenciaMarca_StrDescripcion(StrDescripcion_ReferenciaMarca, deshabilitado) {
    $('#txtReferenciaMarca_StrDescripcion').dxTextBox({ value: StrDescripcion_ReferenciaMarca, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}



// Mostrar lista de ReferenciaMarca
function ReferenciaMarcaIrAConsulta() {
    $("#PnlGridReferenciaMarca").show();
    $("#PnlGestionReferenciaMarca").hide();
}

// Mostrar formulario de gestión de ReferenciaMarca
function ReferenciaMarcaIrAGestion() {
    $("#PnlGridReferenciaMarca").hide();
    $("#PnlGestionReferenciaMarca").show();
}