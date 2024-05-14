
//DevExpress.localization.locale(navigator.language);

var Competidores = [];
var Agregar = false;
var Editar = false;
var Eliminar = false;
var CodigoCompetidoresGlobal;
var codpermiso_Competidores = "2710115";

Competidores_Storage = [];
AlmacenCompetidores = new DevExpress.data.ArrayStore({
    key: "IdCompetidor",
    data: Competidores_Storage
});

app.controller('ConsultaCompetidoresController', function ConsultaCompetidoresController($scope, $rootScope, $location, SrvCompetidores) {

    Maestro_Competidores_Obtener();

    function Maestro_Competidores_Obtener() {

        $("#gridCompetidores").dxDataGrid({});
        Competidores_Storage = [];
        AlmacenCompetidores = new DevExpress.data.ArrayStore({
            key: "IdCompetidor",
            data: Competidores_Storage,
            onPush: function (changes) {
                $("#gridCompetidores").dxDataGrid("instance").refresh();
            },
        });
        SrvCompetidores.Obtener().then(function (response) {
            $rootScope.consultarCompetidores(response);
        });
    }

    $scope.CodigoCompetidores;
    //Consultar Competidores
    $rootScope.consultarCompetidores = function (data) {

        Agregar = data.Ingresar;
        Editar = data.Editar;
        Eliminar = data.Eliminar;

        data = data.Datos;
        Competidores = data;
        $rootScope.cargarCompetidores(Competidores);
        $("#gridCompetidores").dxDataGrid({
            dataSource: {
                store: AlmacenCompetidores,
                reshapeOnPush: true,
                pushAggregationTimeout: 100,
            },
            "export": {
                enabled: true,
                fileName: "Competidores",
                id: "BtnExportar",
                allowExportSelectedData: false, texts: { exportAll: "Exportar a Excel" }
            },
            rowAlternationEnabled: true,
            showRowLines: true,
            showColumnLines: true,
            showBorders: true,
            focusedRowEnabled: true,
            key: ["IdCompetidor"],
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
                            Maestro_Competidores_Obtener();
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
				            CompetidoresIrAGestion();
				            $rootScope.nuevaCompetidores();
				        }
				    }
				})
            },
            onFocusedRowChanged: function (e) {
                try {
                    CodigoCompetidoresGlobal = e.row.key;
                } catch (e) {
                    $("#gridCompetidores").dxDataGrid("instance").refresh();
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
							            CompetidoresIrAGestion();
							            $rootScope.editarCompetidores(options.data);
							        }
							    }).removeClass("dx-button dx-button-normal dx-widget")
					    )
					    .append(
							    $("<a style='display: inline-block; text-decoration: none; visibility:" + Eliminar + "' class='dx-link dx-link-delete dx-icon-trash'></a>&nbsp;&nbsp;").dxButton({
							        elementAttr: { title: "Eliminar" },
							        elementAttr: { title: "Eliminar" },
							        onClick: function () {
							            //Eliminar
							            LoadSwalConfirm('error', 'Proceso', '¿Desea eliminar el registro ' + options.data.IdCompetidor + '?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.EliminarCompetidores, options.data.IdCompetidor);
							        }
							    }).removeClass("dx-button dx-button-normal dx-widget")
					    )
						    .append($(""))
						    .appendTo(container);
			        }
			    },
				{
				    caption: 'Código',
				    dataField: 'IdCompetidor'
				},
                {
                    caption: 'Descripción',
                    dataField: 'StrDescripcion'
                },

            ]
        });
    }

    //Eliminar Competidores
    $rootScope.EliminarCompetidores = function (Competidores) {
        SrvCompetidores.Eliminar(Competidores).then(function (data) {
            AlmacenCompetidores.push([{
                type: "remove",
                key: Competidores
            }]);

            DevExpress.ui.notify("Registro eliminado con éxito", 'success', 3000);
        });
    }

    // Botón actualizar
    $("#BtnActualizarCompetidores").dxButton({
        icon: "refresh", elementAttr: { title: "Actualizar" },
        onClick: function (e) {
            Maestro_Competidores_Obtener();
        }
    });

    //Carga los Datos al array
    $rootScope.cargarCompetidores = function (data) {
        if (data != "") {
            data.forEach(function (d) {
                Competidores_Storage = d;
                AlmacenCompetidores.push([{ type: "insert", data: Competidores_Storage }]);
            });
        }
        //$("#gridCompetidores").dxDataGrid("instance").refresh();
    }
});

//Controlador de gestión de la Competidores
app.controller('GestionCompetidoresController', function GestionCompetidoresController($scope, $rootScope, $location, SrvComboTabla, SrvListaGenerica, SrvCompetidores) {

    var Datos_Competidores_IdCompetidor,
        Datos_Competidores_StrDescripcion,
		Proceso = "Nuevo";

    var ValidarGestionCompetidores = "ValidarGestionCompetidores";

    $("#validacion_Competidores").dxValidationSummary({
        validationGroup: ValidarGestionCompetidores
    });

    // Código
    $('#txtCompetidores_IdCompetidor').dxTextBox({
        tabIndex: codpermiso_Competidores + '0',
        accessKey: 'Competidores_IdCompetidor',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Competidores_IdCompetidor = data.value;

            // Validar campo vacío
            if (Datos_Competidores_IdCompetidor == '' || Datos_Competidores_IdCompetidor == null) {
                $('#txtCompetidores_IdCompetidor').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionCompetidores,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Código requerido(a)'
                    },
                    ]
                });
            }
        },
        //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
        onFocusOut: function (data) {
            if (Proceso == 'Nuevo') {
                MaestroExiste_v2(AlmacenCompetidores, 'IdCompetidor', data.component._changedValue, 'Competidores');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionCompetidores,
        validationRules: [
        {
            type: 'required',
            message: 'Código requerido(a)'
        },
        ]
    });

    $('#txtCompetidores_StrDescripcion').dxTextBox({
        tabIndex: codpermiso_Competidores + '1',
        accessKey: 'Competidores_StrDescripcion',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Competidores_StrDescripcion = data.value;

            // Validar campo vacío
            if (Datos_Competidores_StrDescripcion == '' || Datos_Competidores_StrDescripcion == null) {
                $('#txtCompetidores_StrDescripcion').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionCompetidores,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Descripción requerido(a)'
                    },
                    ]
                });
            }
        },
    }).dxValidator({
        validationGroup: ValidarGestionCompetidores,
        validationRules: [
        {
            type: 'required',
            message: 'Descripción requerido(a)'
        },
        ]
    });



    // Botón Guardar
    $("#BtnGuardarCompetidores").dxButton({
        tabIndex: codpermiso_Competidores + '2',
        icon: 'save',
        text: "Guardar",
        type: "default",
        validationGroup: ValidarGestionCompetidores,
        onClick: function (e) {
            // Validar campo vacío
            if (Datos_Competidores_IdCompetidor == '' || Datos_Competidores_IdCompetidor == null) {
                $('#txtCompetidores_IdCompetidor').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionCompetidores,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Código requerido(a)'
                    },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_Competidores_StrDescripcion == '' || Datos_Competidores_StrDescripcion == null) {
                $('#txtCompetidores_StrDescripcion').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionCompetidores,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Descripción requerido(a)'
                    },
                    ]
                });
            }



            var result = e.validationGroup.validate();
            if (result.isValid) {
                GuardarCompetidores();
            }
        }
    });

    // Guardar Competidores
    function GuardarCompetidores() {
        //Nuevo
        if (Proceso == "Nuevo") {

            var ObjCompetidores = ({
                IdCompetidor: Datos_Competidores_IdCompetidor,
                StrDescripcion: Datos_Competidores_StrDescripcion,

            });

            SrvCompetidores.Guardar(ObjCompetidores).then(function (data) {
                data = data.Datos;
                var NuevaCompetidores = [{
                    IdCompetidor: data.IdCompetidor,
                    StrDescripcion: data.StrDescripcion,

                }];

                CodigoCompetidoresGlobal = data.IdCompetidor;
                $rootScope.cargarCompetidores(NuevaCompetidores);
                FocoRegistro(data.IdCompetidor);
                //$("#gridCompetidores").dxDataGrid("instance").refresh();
                //$("#gridCompetidores").dxDataGrid("instance").focus();

                CompetidoresIrAConsulta();
                LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
            }
			, function (response) {
			    $('#Competidores_IdCompetidor').focus();
			}
			);
        }

        //Editar
        if (Proceso == "Editar") {

            var ObjCompetidores = ({
                IdCompetidor: Datos_Competidores_IdCompetidor,
                StrDescripcion: Datos_Competidores_StrDescripcion,
            });

            SrvCompetidores.Editar(ObjCompetidores, CodigoCompetidoresGlobal).then(function (data) {
                data = data.Datos;
                var CompetidoresActualizada = {
                    IdCompetidor: data.IdCompetidor,
                    StrDescripcion: data.StrDescripcion,

                };

                //Si solo cambio datos de la Competidores, entonces solo hacemos update
                AlmacenCompetidores.push([{
                    type: "update",
                    key: CodigoCompetidoresGlobal,
                    data: CompetidoresActualizada
                }]);

                CodigoCompetidoresGlobal = data.IdCompetidor;
                limpiarCompetidores();
                FocoRegistro(data.IdCompetidor);
                //$("#gridCompetidores").dxDataGrid("instance").refresh();
                //$("#gridCompetidores").dxDataGrid("instance").focus();
                LoadSwalBasic('success', 'Notificación', 'Registro actualizado correctamente.', 'btn btn-success', 'Aceptar');

                CompetidoresIrAConsulta();
            }, function (response) {
                $('#Competidores_IdCompetidor').focus();
            });
        }

    }

    function FocoRegistro(registro) {
        setTimeout(function () {
            $("#gridCompetidores").dxDataGrid({ focusedRowKey: registro });
        }, 500);
    }

    //Nuevo
    $rootScope.nuevaCompetidores = function () {
        // Limpiar formulario
        limpiarCompetidores();

        Proceso = "Nuevo";

        $('input[accesskey="Competidores_IdCompetidor"]').attr('id', 'Competidores_IdCompetidor');
        $('#Competidores_IdCompetidor').focus();

    }

    //Editar
    $rootScope.editarCompetidores = function (data) {
        CodigoCompetidoresGlobal = data.IdCompetidor;
        Set_Competidores_IdCompetidor(data.IdCompetidor, true);
        Set_Competidores_StrDescripcion(data.StrDescripcion, false);


        Proceso = "Editar";

        $('input[accesskey="Competidores_StrDescripcion"]').attr('id', 'Competidores_StrDescripcion');
        $('#Competidores_StrDescripcion').focus();

    }

    // Función para limpiar el formulario de Competidores
    limpiarCompetidores = function () {
        Set_Competidores_IdCompetidor('', false);
        Set_Competidores_StrDescripcion('', false);


        Proceso = "Nuevo";
        $('.validation-summary-errors').remove();
    }

    $("#BtnCancelarCompetidores").dxButton({
        tabIndex: codpermiso_Competidores + '3',
        icon: "close",
        text: "Cerrar",
        type: "normal",
        onClick: function (e) {
            CompetidoresIrAConsulta();
        }
    });

    document.addEventListener('keyup', function (evt) {
        //Validamos tecla F2 para actualizar
        if (evt.key == 'F2' && Editar == "visibility") {
            //Validamos si la clave primaria del maestro esta llena
            if (CodigoCompetidoresGlobal != undefined && CodigoCompetidoresGlobal != "") {
                AlmacenCompetidores.byKey(CodigoCompetidoresGlobal).done(function (data) {
                    CompetidoresIrAGestion();
                    $rootScope.editarCompetidores(data);
                }).fail(function (error) {
                    console.log(error);
                });
            }
        }
    });
});

// Funciones para asignar valores a los campos
function Set_Competidores_IdCompetidor(IdCompetidor_Competidores, deshabilitado) {
    $('#txtCompetidores_IdCompetidor').dxTextBox({ value: IdCompetidor_Competidores, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Competidores_StrDescripcion(StrDescripcion_Competidores, deshabilitado) {
    $('#txtCompetidores_StrDescripcion').dxTextBox({ value: StrDescripcion_Competidores, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}



// Mostrar lista de Competidores
function CompetidoresIrAConsulta() {
    $("#PnlGridCompetidores").show();
    $("#PnlGestionCompetidores").hide();
}

// Mostrar formulario de gestión de Competidores
function CompetidoresIrAGestion() {
    $("#PnlGridCompetidores").hide();
    $("#PnlGestionCompetidores").show();
}
