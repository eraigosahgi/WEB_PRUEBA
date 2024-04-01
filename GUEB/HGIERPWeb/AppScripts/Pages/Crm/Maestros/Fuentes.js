
//DevExpress.localization.locale(navigator.language);

var Fuentes = [];
var Agregar = false;
var Editar = false;
var Eliminar = false;
var CodigoFuentesGlobal;
//MODIFICAR CODIGO DE PERMISO SEGUN EL CASO
var codpermiso_Fuentes = "27107010";

Fuentes_Storage = [];
AlmacenFuentes = new DevExpress.data.ArrayStore({
    key: "IdFuente",
    data: Fuentes_Storage
});

app.controller('ConsultaFuentesController', function ConsultaFuentesController($scope, $rootScope, $location, SrvFuentes) {

    Maestro_Fuentes_Obtener();

    function Maestro_Fuentes_Obtener() {

        $("#gridFuentes").dxDataGrid({});
        Fuentes_Storage = [];
        AlmacenFuentes = new DevExpress.data.ArrayStore({
            key: "IdFuente",
            data: Fuentes_Storage,
            onPush: function (changes) {
                $("#gridFuentes").dxDataGrid("instance").refresh();
            },
        });
        SrvFuentes.Obtener().then(function (response) {
            $rootScope.consultarFuentes(response);
        });
    }

    $scope.CodigoFuentes;
    //Consultar Fuentes
    $rootScope.consultarFuentes = function (data) {

        Agregar = data.Ingresar;
        Editar = data.Editar;
        Eliminar = data.Eliminar;

        data = data.Datos;
        Fuentes = data;
        $rootScope.cargarFuentes(Fuentes);
        $("#gridFuentes").dxDataGrid({
            dataSource: {
                store: AlmacenFuentes,
                reshapeOnPush: true,
                pushAggregationTimeout: 100,
            },
            "export": {
                enabled: true,
                fileName: "Fuentes",
                id: "BtnExportar",
                allowExportSelectedData: false, texts: { exportAll: "Exportar a Excel" }
            },
            rowAlternationEnabled: true,
            showRowLines: true,
            showColumnLines: true,
            showBorders: true,
            focusedRowEnabled: true,
            key: ["IdFuente"],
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
                            Maestro_Fuentes_Obtener();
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
				            FuentesIrAGestion();
				            $rootScope.nuevaFuentes();
				        }
				    }
				})
            },
            onFocusedRowChanged: function (e) {
                try {
                    CodigoFuentesGlobal = e.row.key;
                } catch (e) {
                    $("#gridFuentes").dxDataGrid("instance").refresh();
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
							            FuentesIrAGestion();
							            $rootScope.editarFuentes(options.data);
							        }
							    }).removeClass("dx-button dx-button-normal dx-widget")
					    )
					    .append(
							    $("<a style='display: inline-block; text-decoration: none; visibility:" + Eliminar + "' class='dx-link dx-link-delete dx-icon-trash'></a>&nbsp;&nbsp;").dxButton({
							        elementAttr: { title: "Eliminar" },
							        elementAttr: { title: "Eliminar" },
							        onClick: function () {
							            //Eliminar
							            LoadSwalConfirm('error', 'Proceso', '¿Desea eliminar el registro ' + options.data.IdFuente + '?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.EliminarFuentes, options.data.IdFuente);
							        }
							    }).removeClass("dx-button dx-button-normal dx-widget")
					    )
						    .append($(""))
						    .appendTo(container);
			        }
			    },
				{
				    caption: 'IdFuente',
                    dataType: 'string',
				    dataField: 'IdFuente'
				},
                {
                    caption: 'Descripcion',
                    dataType: 'string',
                    dataField: 'Descripcion'
                },

            ]
        });
    }

    //Eliminar Fuentes
    $rootScope.EliminarFuentes = function (Fuentes) {
        SrvFuentes.Eliminar(Fuentes).then(function (data) {
            AlmacenFuentes.push([{
                type: "remove",
                key: Fuentes
            }]);

            DevExpress.ui.notify("Registro eliminado con éxito", 'success', 3000);
        });
    }

    // Botón actualizar
    $("#BtnActualizarFuentes").dxButton({
        icon: "refresh", elementAttr: { title: "Actualizar" },
        onClick: function (e) {
            Maestro_Fuentes_Obtener();
        }
    });

    //Carga los Datos al array
    $rootScope.cargarFuentes = function (data) {
        if (data != "") {
            data.forEach(function (d) {
                Fuentes_Storage = d;
                AlmacenFuentes.push([{ type: "insert", data: Fuentes_Storage }]);
            });
        }
        //$("#gridFuentes").dxDataGrid("instance").refresh();
    }
});

//Controlador de gestión de la Fuentes
app.controller('GestionFuentesController', function GestionFuentesController($scope, $rootScope, $location, SrvComboTabla, SrvListaGenerica, SrvFuentes) {

    var Datos_Fuentes_IdFuente,
Datos_Fuentes_Descripcion,


		Proceso = "Nuevo";

    var ValidarGestionFuentes = "ValidarGestionFuentes";
    $("#validacion_Fuentes").dxValidationSummary(
	{
	    validationGroup: ValidarGestionFuentes
	});

    // Código
    $('#txtFuentes_IdFuente').dxTextBox({
        tabIndex: codpermiso_Fuentes + '0',
        accessKey: 'Fuentes_IdFuente',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Fuentes_IdFuente = data.value;

            // Validar campo vacío
            if (Datos_Fuentes_IdFuente == '' || Datos_Fuentes_IdFuente == null) {
                $('#txtFuentes_IdFuente').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionFuentes,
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
                MaestroExiste_v2(AlmacenFuentes, 'IdFuente', data.component._changedValue, 'Fuentes');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionFuentes,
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

    $('#txtFuentes_Descripcion').dxTextBox({
        tabIndex: codpermiso_Fuentes + '1',
        accessKey: 'Fuentes_Descripcion',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Fuentes_Descripcion = data.value;

            // Validar campo vacío
            if (Datos_Fuentes_Descripcion == '' || Datos_Fuentes_Descripcion == null) {
                $('#txtFuentes_Descripcion').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionFuentes,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Descripción requerida.'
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
        validationGroup: ValidarGestionFuentes,
        validationRules: [
        {
            type: 'required',
            message: 'Descripción requerida.'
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
    $("#BtnGuardarFuentes").dxButton({
        tabIndex: codpermiso_Fuentes + '2',
        icon: 'save',
        text: "Guardar",
        type: "default",
        validationGroup: ValidarGestionFuentes,
        onClick: function (e) {
            
            // Validar campo vacío
            if (Datos_Fuentes_IdFuente == '' || Datos_Fuentes_IdFuente == null) {
                $('#txtFuentes_IdFuente').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionFuentes,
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

            // Validar campo vacío
            if (Datos_Fuentes_Descripcion == '' || Datos_Fuentes_Descripcion == null) {
                $('#txtFuentes_Descripcion').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionFuentes,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Descripción requerida.'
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

            var result = e.validationGroup.validate();
            if (result.isValid) {
                GuardarFuentes();
            }
        }
    });

    // Guardar Fuentes
    function GuardarFuentes() {
        //Nuevo
        if (Proceso == "Nuevo") {

            var ObjFuentes = ({
                IdFuente: Datos_Fuentes_IdFuente,
                Descripcion: Datos_Fuentes_Descripcion,

            });

            SrvFuentes.Guardar(ObjFuentes).then(function (data) {
                data = data.Datos;
                var NuevaFuentes = [{
                    IdFuente: data.IdFuente,
                    Descripcion: data.Descripcion,

                }];

                CodigoFuentesGlobal = data.IdFuente;
                $rootScope.cargarFuentes(NuevaFuentes);
                FocoRegistro(data.IdFuente);
                //$("#gridFuentes").dxDataGrid("instance").refresh();
                //$("#gridFuentes").dxDataGrid("instance").focus();

                FuentesIrAConsulta();
                LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
            }
			, function (response) {
			    $('#Fuentes_IdFuente').focus();
			}
			);
        }

        //Editar
        if (Proceso == "Editar") {

            var ObjFuentes = ({
                IdFuente: Datos_Fuentes_IdFuente,
                Descripcion: Datos_Fuentes_Descripcion,

            });

            SrvFuentes.Editar(ObjFuentes, CodigoFuentesGlobal).then(function (data) {
                data = data.Datos;
                var FuentesActualizada = {
                    IdFuente: data.IdFuente,
                    Descripcion: data.Descripcion,

                };

                //Si solo cambio datos de la Fuentes, entonces solo hacemos update
                AlmacenFuentes.push([{
                    type: "update",
                    key: CodigoFuentesGlobal,
                    data: FuentesActualizada
                }]);

                CodigoFuentesGlobal = data.IdFuente;
                limpiarFuentes();
                FocoRegistro(data.IdFuente);
                //$("#gridFuentes").dxDataGrid("instance").refresh();
                //$("#gridFuentes").dxDataGrid("instance").focus();
                LoadSwalBasic('success', 'Notificación', 'Registro actualizado correctamente.', 'btn btn-success', 'Aceptar');

                FuentesIrAConsulta();
            }, function (response) {
                $('#Fuentes_IdFuente').focus();
            });
        }

    }

    function FocoRegistro(registro) {
        setTimeout(function () {
            $("#gridFuentes").dxDataGrid({ focusedRowKey: registro });
        }, 500);
    }

    //Nuevo
    $rootScope.nuevaFuentes = function () {
        // Limpiar formulario
        limpiarFuentes();

        Proceso = "Nuevo";

        $('input[accesskey="Fuentes_IdFuente"]').attr('id', 'Fuentes_IdFuente');
        $('#Fuentes_IdFuente').focus();

    }

    //Editar
    $rootScope.editarFuentes = function (data) {
        CodigoFuentesGlobal = data.IdFuente;
        //MODIFICAR EL SEGUNDO PARAMETRO SEGUN SEA EL CASO (BLOQUEO)
        Set_Fuentes_IdFuente(data.IdFuente, true);
        Set_Fuentes_Descripcion(data.Descripcion, false);


        Proceso = "Editar";

        //MODIFICAR "CONTROLADOR_CAMPO" por el campo siguiente que debe tener el focus al editar
        $('input[accesskey="Fuentes_Descripcion"]').attr('id', 'Fuentes_Descripcion');
        $('#Fuentes_Descripcion').focus();

    }

    // Función para limpiar el formulario de Fuentes
    limpiarFuentes = function () {
        //AGREGAR EL PARAMETRO FALSE SI SE DESEA DESBLOQUEAR
        Set_Fuentes_IdFuente('', false);
        Set_Fuentes_Descripcion('', false);


        Proceso = "Nuevo";
        $('.validation-summary-errors').remove();
    }

    $("#BtnCancelarFuentes").dxButton({
        tabIndex: codpermiso_Fuentes + '3',
        icon: "close",
        text: "Cerrar",
        type: "normal",
        onClick: function (e) {
            FuentesIrAConsulta();
        }
    });

    document.addEventListener('keyup', function (evt) {
        //Validamos tecla F2 para actualizar
        if (evt.key == 'F2' && Editar == "visibility") {
            //Validamos si la clave primaria del maestro esta llena
            if (CodigoFuentesGlobal != undefined && CodigoFuentesGlobal != "") {
                AlmacenFuentes.byKey(CodigoFuentesGlobal).done(function (data) {
                    FuentesIrAGestion();
                    $rootScope.editarFuentes(data);
                }).fail(function (error) {
                    console.log(error);
                });
            }
        }
    });
});

// Funciones para asignar valores a los campos
function Set_Fuentes_IdFuente(IdFuente_Fuentes, deshabilitado) {
    $('#txtFuentes_IdFuente').dxTextBox({ value: IdFuente_Fuentes, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Fuentes_Descripcion(Descripcion_Fuentes, deshabilitado) {
    $('#txtFuentes_Descripcion').dxTextBox({ value: Descripcion_Fuentes, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}



// Mostrar lista de Fuentes
function FuentesIrAConsulta() {
    $("#PnlGridFuentes").show();
    $("#PnlGestionFuentes").hide();
}

// Mostrar formulario de gestión de Fuentes
function FuentesIrAGestion() {
    $("#PnlGridFuentes").hide();
    $("#PnlGestionFuentes").show();
}
