
//DevExpress.localization.locale(navigator.language);

var ReferenciaLinea = [];
var Agregar = false;
var Editar = false;
var Eliminar = false;
var CodigoReferenciaLineaGlobal;
//MODIFICAR CODIGO DE PERMISO SEGUN EL CASO
var codpermiso_ReferenciaLinea = "2710126";

ReferenciaLinea_Storage = [];
AlmacenReferenciaLinea = new DevExpress.data.ArrayStore({
    key: "StrIdReferenciaLinea",
    data: ReferenciaLinea_Storage
});

app.controller('ConsultaReferenciaLineaController', function ConsultaReferenciaLineaController($scope, $rootScope, $location, SrvReferenciaLinea) {

    Maestro_ReferenciaLinea_Obtener();

    function Maestro_ReferenciaLinea_Obtener() {

        $("#gridReferenciaLinea").dxDataGrid({});
        ReferenciaLinea_Storage = [];
        AlmacenReferenciaLinea = new DevExpress.data.ArrayStore({
            key: "StrIdReferenciaLinea",
            data: ReferenciaLinea_Storage,
            onPush: function (changes) {
                $("#gridReferenciaLinea").dxDataGrid("instance").refresh();
            },
        });
        SrvReferenciaLinea.Obtener().then(function (response) {
            $rootScope.consultarReferenciaLinea(response);
        });
    }

    $scope.CodigoReferenciaLinea;
    //Consultar ReferenciaLinea
    $rootScope.consultarReferenciaLinea = function (data) {

        Agregar = data.Ingresar;
        Editar = data.Editar;
        Eliminar = data.Eliminar;

        data = data.Datos;
        ReferenciaLinea = data;
        $rootScope.cargarReferenciaLinea(ReferenciaLinea);
        $("#gridReferenciaLinea").dxDataGrid({
            dataSource: {
                store: AlmacenReferenciaLinea,
                reshapeOnPush: true,
                pushAggregationTimeout: 100,
            },
            "export": {
                enabled: true,
                fileName: "ReferenciaLinea",
                id: "BtnExportar",
                allowExportSelectedData: false, texts: { exportAll: "Exportar a Excel" }
            },
            rowAlternationEnabled: true,
            showRowLines: true,
            showColumnLines: true,
            showBorders: true,
            focusedRowEnabled: true,
            key: ["StrIdReferenciaLinea"],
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
                            Maestro_ReferenciaLinea_Obtener();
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
				            ReferenciaLineaIrAGestion();
				            $rootScope.nuevaReferenciaLinea();
				        }
				    }
				})
            },
            onFocusedRowChanged: function (e) {
                try {
                    CodigoReferenciaLineaGlobal = e.row.key;
                } catch (e) {
                    $("#gridReferenciaLinea").dxDataGrid("instance").refresh();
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
							            ReferenciaLineaIrAGestion();
							            $rootScope.editarReferenciaLinea(options.data);
							        }
							    }).removeClass("dx-button dx-button-normal dx-widget")
					    )
					    .append(
							    $("<a style='display: inline-block; text-decoration: none; visibility:" + Eliminar + "' class='dx-link dx-link-delete dx-icon-trash'></a>&nbsp;&nbsp;").dxButton({
							        elementAttr: { title: "Eliminar" },
							        elementAttr: { title: "Eliminar" },
							        onClick: function () {
							            //Eliminar
							            LoadSwalConfirm('error', 'Proceso', '¿Desea eliminar el registro ' + options.data.StrIdReferenciaLinea + '?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.EliminarReferenciaLinea, options.data.StrIdReferenciaLinea);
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
				    dataField: 'StrIdReferenciaLinea'
				},
                {
                    caption: 'Descripción',
                    dataType: 'string',
                    dataField: 'StrDescripcion'
                },

            ]
        });
    }

    //Eliminar ReferenciaLinea
    $rootScope.EliminarReferenciaLinea = function (ReferenciaLinea) {
        SrvReferenciaLinea.Eliminar(ReferenciaLinea).then(function (data) {
            AlmacenReferenciaLinea.push([{
                type: "remove",
                key: ReferenciaLinea
            }]);

            DevExpress.ui.notify("Registro eliminado con éxito", 'success', 3000);
        });
    }

    // Botón actualizar
    $("#BtnActualizarReferenciaLinea").dxButton({
        icon: "refresh", elementAttr: { title: "Actualizar" },
        onClick: function (e) {
            Maestro_ReferenciaLinea_Obtener();
        }
    });

    //Carga los Datos al array
    $rootScope.cargarReferenciaLinea = function (data) {
        if (data != "") {
            data.forEach(function (d) {
                ReferenciaLinea_Storage = d;
                AlmacenReferenciaLinea.push([{ type: "insert", data: ReferenciaLinea_Storage }]);
            });
        }
        //$("#gridReferenciaLinea").dxDataGrid("instance").refresh();
    }
});

//Controlador de gestión de la ReferenciaLinea
app.controller('GestionReferenciaLineaController', function GestionReferenciaLineaController($scope, $rootScope, $location, SrvComboTabla, SrvListaGenerica, SrvReferenciaLinea) {

    var Datos_ReferenciaLinea_StrIdReferenciaLinea,
        Datos_ReferenciaLinea_StrDescripcion,


		Proceso = "Nuevo";

    var ValidarGestionReferenciaLinea = "ValidarGestionReferenciaLinea";
    $("#validacion_ReferenciaLinea").dxValidationSummary(
	{
	    validationGroup: ValidarGestionReferenciaLinea
	});

    // Código
    $('#txtReferenciaLinea_StrIdReferenciaLinea').dxTextBox({
        tabIndex: codpermiso_ReferenciaLinea + '0',
        accessKey: 'ReferenciaLinea_StrIdReferenciaLinea',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_ReferenciaLinea_StrIdReferenciaLinea = data.value;

            // Validar campo vacío
            if (Datos_ReferenciaLinea_StrIdReferenciaLinea == '' || Datos_ReferenciaLinea_StrIdReferenciaLinea == null) {
                $('#txtReferenciaLinea_StrIdReferenciaLinea').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionReferenciaLinea,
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
                MaestroExiste_v2(AlmacenReferenciaLinea, 'StrIdReferenciaLinea', data.component._changedValue, 'ReferenciaLinea');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionReferenciaLinea,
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

    $('#txtReferenciaLinea_StrDescripcion').dxTextBox({
        tabIndex: codpermiso_ReferenciaLinea + '1',
        accessKey: 'ReferenciaLinea_StrDescripcion',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_ReferenciaLinea_StrDescripcion = data.value;

            // Validar campo vacío
            if (Datos_ReferenciaLinea_StrDescripcion == '' || Datos_ReferenciaLinea_StrDescripcion == null) {
                $('#txtReferenciaLinea_StrDescripcion').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionReferenciaLinea
                });
            }
        },
    }).dxValidator({
        validationGroup: ValidarGestionReferenciaLinea
    });



    // Botón Guardar
    $("#BtnGuardarReferenciaLinea").dxButton({
        tabIndex: codpermiso_ReferenciaLinea + '2',
        icon: 'save',
        text: "Guardar",
        type: "default",
        validationGroup: ValidarGestionReferenciaLinea,
        onClick: function (e) {

            // Validar campo vacío
            if (Datos_ReferenciaLinea_StrIdReferenciaLinea == '' || Datos_ReferenciaLinea_StrIdReferenciaLinea == null) {
                $('#txtReferenciaLinea_StrIdReferenciaLinea').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionReferenciaLinea,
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
                GuardarReferenciaLinea();
            }
        }
    });

    // Guardar ReferenciaLinea
    function GuardarReferenciaLinea() {
        //Nuevo
        if (Proceso == "Nuevo") {

            var ObjReferenciaLinea = ({
                StrIdReferenciaLinea: Datos_ReferenciaLinea_StrIdReferenciaLinea,
                StrDescripcion: Datos_ReferenciaLinea_StrDescripcion,

            });

            SrvReferenciaLinea.Guardar(ObjReferenciaLinea).then(function (data) {
                data = data.Datos;
                var NuevaReferenciaLinea = [{
                    StrIdReferenciaLinea: data.StrIdReferenciaLinea,
                    StrDescripcion: data.StrDescripcion,

                }];

                CodigoReferenciaLineaGlobal = data.StrIdReferenciaLinea;
                $rootScope.cargarReferenciaLinea(NuevaReferenciaLinea);
                FocoRegistro(data.StrIdReferenciaLinea);
                //$("#gridReferenciaLinea").dxDataGrid("instance").refresh();
                //$("#gridReferenciaLinea").dxDataGrid("instance").focus();

                ReferenciaLineaIrAConsulta();
                LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
            }
			, function (response) {
			    $('#ReferenciaLinea_StrIdReferenciaLinea').focus();
			}
			);
        }

        //Editar
        if (Proceso == "Editar") {

            var ObjReferenciaLinea = ({
                StrIdReferenciaLinea: Datos_ReferenciaLinea_StrIdReferenciaLinea,
                StrDescripcion: Datos_ReferenciaLinea_StrDescripcion,

            });

            SrvReferenciaLinea.Editar(ObjReferenciaLinea, CodigoReferenciaLineaGlobal).then(function (data) {
                data = data.Datos;
                var ReferenciaLineaActualizada = {
                    StrIdReferenciaLinea: data.StrIdReferenciaLinea,
                    StrDescripcion: data.StrDescripcion,

                };

                //Si solo cambio datos de la ReferenciaLinea, entonces solo hacemos update
                AlmacenReferenciaLinea.push([{
                    type: "update",
                    key: CodigoReferenciaLineaGlobal,
                    data: ReferenciaLineaActualizada
                }]);

                CodigoReferenciaLineaGlobal = data.StrIdReferenciaLinea;
                limpiarReferenciaLinea();
                FocoRegistro(data.StrIdReferenciaLinea);
                //$("#gridReferenciaLinea").dxDataGrid("instance").refresh();
                //$("#gridReferenciaLinea").dxDataGrid("instance").focus();
                LoadSwalBasic('success', 'Notificación', 'Registro actualizado correctamente.', 'btn btn-success', 'Aceptar');

                ReferenciaLineaIrAConsulta();
            }, function (response) {
                $('#ReferenciaLinea_StrIdReferenciaLinea').focus();
            });
        }

    }

    function FocoRegistro(registro) {
        setTimeout(function () {
            $("#gridReferenciaLinea").dxDataGrid({ focusedRowKey: registro });
        }, 500);
    }

    //Nuevo
    $rootScope.nuevaReferenciaLinea = function () {
        // Limpiar formulario
        limpiarReferenciaLinea();

        Proceso = "Nuevo";

        $('input[accesskey="ReferenciaLinea_StrIdReferenciaLinea"]').attr('id', 'ReferenciaLinea_StrIdReferenciaLinea');
        $('#ReferenciaLinea_StrIdReferenciaLinea').focus();

    }

    //Editar
    $rootScope.editarReferenciaLinea = function (data) {
        CodigoReferenciaLineaGlobal = data.StrIdReferenciaLinea;
        //MODIFICAR EL SEGUNDO PARAMETRO SEGUN SEA EL CASO (BLOQUEO)
        Set_ReferenciaLinea_StrIdReferenciaLinea(data.StrIdReferenciaLinea, true);
        Set_ReferenciaLinea_StrDescripcion(data.StrDescripcion, false);


        Proceso = "Editar";

        //MODIFICAR "CONTROLADOR_CAMPO" por el campo siguiente que debe tener el focus al editar
        $('input[accesskey="ReferenciaLinea_StrDescripcion"]').attr('id', 'ReferenciaLinea_StrDescripcion');
        $('#ReferenciaLinea_StrDescripcion').focus();

    }

    // Función para limpiar el formulario de ReferenciaLinea
    limpiarReferenciaLinea = function () {
        //AGREGAR EL PARAMETRO FALSE SI SE DESEA DESBLOQUEAR
        Set_ReferenciaLinea_StrIdReferenciaLinea('', false);
        Set_ReferenciaLinea_StrDescripcion('', false);


        Proceso = "Nuevo";
        $('.validation-summary-errors').remove();
    }

    $("#BtnCancelarReferenciaLinea").dxButton({
        tabIndex: codpermiso_ReferenciaLinea + '3',
        icon: "close",
        text: "Cerrar",
        type: "normal",
        onClick: function (e) {
            ReferenciaLineaIrAConsulta();
        }
    });

    document.addEventListener('keyup', function (evt) {
        //Validamos tecla F2 para actualizar
        if (evt.key == 'F2' && Editar == "visibility") {
            //Validamos si la clave primaria del maestro esta llena
            if (CodigoReferenciaLineaGlobal != undefined && CodigoReferenciaLineaGlobal != "") {
                AlmacenReferenciaLinea.byKey(CodigoReferenciaLineaGlobal).done(function (data) {
                    ReferenciaLineaIrAGestion();
                    $rootScope.editarReferenciaLinea(data);
                }).fail(function (error) {
                    console.log(error);
                });
            }
        }
    });
});

// Funciones para asignar valores a los campos
function Set_ReferenciaLinea_StrIdReferenciaLinea(StrIdReferenciaLinea_ReferenciaLinea, deshabilitado) {
    $('#txtReferenciaLinea_StrIdReferenciaLinea').dxTextBox({ value: StrIdReferenciaLinea_ReferenciaLinea, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_ReferenciaLinea_StrDescripcion(StrDescripcion_ReferenciaLinea, deshabilitado) {
    $('#txtReferenciaLinea_StrDescripcion').dxTextBox({ value: StrDescripcion_ReferenciaLinea, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}



// Mostrar lista de ReferenciaLinea
function ReferenciaLineaIrAConsulta() {
    $("#PnlGridReferenciaLinea").show();
    $("#PnlGestionReferenciaLinea").hide();
}

// Mostrar formulario de gestión de ReferenciaLinea
function ReferenciaLineaIrAGestion() {
    $("#PnlGridReferenciaLinea").hide();
    $("#PnlGestionReferenciaLinea").show();
}