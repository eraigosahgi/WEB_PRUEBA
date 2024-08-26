
//DevExpress.localization.locale(navigator.language);

var TiposDoc = [];
var Agregar = false;
var Editar = false;
var Eliminar = false;
var CodigoTiposDocGlobal;
//MODIFICAR CODIGO DE PERMISO SEGUN EL CASO
var codpermiso_TiposDoc = "2710162";

TiposDoc_Storage = [];
AlmacenTiposDoc = new DevExpress.data.ArrayStore({
    key: "StrIdTipoDoc",
    data: TiposDoc_Storage
});

app.controller('ConsultaTiposDocController', function ConsultaTiposDocController($scope, $rootScope, $location, SrvTiposDoc) {

    Maestro_TiposDoc_Obtener();

    function Maestro_TiposDoc_Obtener() {

        $("#gridTiposDoc").dxDataGrid({});
        TiposDoc_Storage = [];
        AlmacenTiposDoc = new DevExpress.data.ArrayStore({
            key: "StrIdTipoDoc",
            data: TiposDoc_Storage,
            onPush: function (changes) {
                $("#gridTiposDoc").dxDataGrid("instance").refresh();
            },
        });
        SrvTiposDoc.Obtener().then(function (response) {
            $rootScope.consultarTiposDoc(response);
        });
    }

    $scope.CodigoTiposDoc;
    //Consultar TiposDoc
    $rootScope.consultarTiposDoc = function (data) {

        Agregar = data.Ingresar;
        Editar = data.Editar;
        Eliminar = data.Eliminar;

        data = data.Datos;
        TiposDoc = data;
        $rootScope.cargarTiposDoc(TiposDoc);
        $("#gridTiposDoc").dxDataGrid({
            dataSource: {
                store: AlmacenTiposDoc,
                reshapeOnPush: true,
                pushAggregationTimeout: 100,
            },
            "export": {
                enabled: true,
                fileName: "TiposDoc",
                id: "BtnExportar",
                allowExportSelectedData: false, texts: { exportAll: "Exportar a Excel" }
            },
            rowAlternationEnabled: true,
            showRowLines: true,
            showColumnLines: true,
            showBorders: true,
            focusedRowEnabled: true,
            key: ["StrIdTipoDoc"],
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
                            Maestro_TiposDoc_Obtener();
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
				            TiposDocIrAGestion();
				            $rootScope.nuevaTiposDoc();
				        }
				    }
				})
            },
            onFocusedRowChanged: function (e) {
                try {
                    CodigoTiposDocGlobal = e.row.key;
                } catch (e) {
                    $("#gridTiposDoc").dxDataGrid("instance").refresh();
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
							            TiposDocIrAGestion();
							            $rootScope.editarTiposDoc(options.data);
							        }
							    }).removeClass("dx-button dx-button-normal dx-widget")
					    )
					    .append(
							    $("<a style='display: inline-block; text-decoration: none; visibility:" + Eliminar + "' class='dx-link dx-link-delete dx-icon-trash'></a>&nbsp;&nbsp;").dxButton({
							        elementAttr: { title: "Eliminar" },
							        elementAttr: { title: "Eliminar" },
							        onClick: function () {
							            //Eliminar
							            LoadSwalConfirm('error', 'Proceso', '¿Desea eliminar el registro ' + options.data.StrIdTipoDoc + '?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.EliminarTiposDoc, options.data.StrIdTipoDoc);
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
				    dataField: 'StrIdTipoDoc'
				},
                {
                    caption: 'Descripción',
                    dataType: 'string',
                    dataField: 'StrDescripcion'
                },

            ]
        });
    }

    //Eliminar TiposDoc
    $rootScope.EliminarTiposDoc = function (TiposDoc) {
        SrvTiposDoc.Eliminar(TiposDoc).then(function (data) {
            AlmacenTiposDoc.push([{
                type: "remove",
                key: TiposDoc
            }]);

            DevExpress.ui.notify("Registro eliminado con éxito", 'success', 3000);
        });
    }

    // Botón actualizar
    $("#BtnActualizarTiposDoc").dxButton({
        icon: "refresh", elementAttr: { title: "Actualizar" },
        onClick: function (e) {
            Maestro_TiposDoc_Obtener();
        }
    });

    //Carga los Datos al array
    $rootScope.cargarTiposDoc = function (data) {
        if (data != "") {
            data.forEach(function (d) {
                TiposDoc_Storage = d;
                AlmacenTiposDoc.push([{ type: "insert", data: TiposDoc_Storage }]);
            });
        }
        //$("#gridTiposDoc").dxDataGrid("instance").refresh();
    }
});

//Controlador de gestión de la TiposDoc
app.controller('GestionTiposDocController', function GestionTiposDocController($scope, $rootScope, $location, SrvComboTabla, SrvListaGenerica, SrvTiposDoc) {

    var Datos_TiposDoc_StrIdTipoDoc,
        Datos_TiposDoc_StrDescripcion,


		Proceso = "Nuevo";

    var ValidarGestionTiposDoc = "ValidarGestionTiposDoc";
    $("#validacion_TiposDoc").dxValidationSummary(
	{
	    validationGroup: ValidarGestionTiposDoc
	});

    // Código
    $('#txtTiposDoc_StrIdTipoDoc').dxTextBox({
        tabIndex: codpermiso_TiposDoc + '0',
        accessKey: 'TiposDoc_StrIdTipoDoc',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_TiposDoc_StrIdTipoDoc = data.value;

            // Validar campo vacío
            if (Datos_TiposDoc_StrIdTipoDoc == '' || Datos_TiposDoc_StrIdTipoDoc == null) {
                $('#txtTiposDoc_StrIdTipoDoc').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionTiposDoc,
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
                MaestroExiste_v2(AlmacenTiposDoc, 'StrIdTipoDoc', data.component._changedValue, 'TiposDoc');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionTiposDoc,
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

    $('#txtTiposDoc_StrDescripcion').dxTextBox({
        tabIndex: codpermiso_TiposDoc + '1',
        accessKey: 'TiposDoc_StrDescripcion',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_TiposDoc_StrDescripcion = data.value;

            // Validar campo vacío
            if (Datos_TiposDoc_StrDescripcion == '' || Datos_TiposDoc_StrDescripcion == null) {
                $('#txtTiposDoc_StrDescripcion').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionTiposDoc,
                    validationRules: [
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
        validationGroup: ValidarGestionTiposDoc,
        validationRules: [
        {
            type: "stringLength",
            max: 50,
            min: 1,
            message: "Descripción permite máximo 50 caracteres."
        }
        ]
    });



    // Botón Guardar
    $("#BtnGuardarTiposDoc").dxButton({
        tabIndex: codpermiso_TiposDoc + '2',
        icon: 'save',
        text: "Guardar",
        type: "default",
        validationGroup: ValidarGestionTiposDoc,
        onClick: function (e) {

            // Validar campo vacío
            if (Datos_TiposDoc_StrIdTipoDoc == '' || Datos_TiposDoc_StrIdTipoDoc == null) {
                $('#txtTiposDoc_StrIdTipoDoc').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionTiposDoc,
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
                GuardarTiposDoc();
            }
        }
    });

    // Guardar TiposDoc
    function GuardarTiposDoc() {
        //Nuevo
        if (Proceso == "Nuevo") {

            var ObjTiposDoc = ({
                StrIdTipoDoc: Datos_TiposDoc_StrIdTipoDoc,
                StrDescripcion: Datos_TiposDoc_StrDescripcion,

            });

            SrvTiposDoc.Guardar(ObjTiposDoc).then(function (data) {
                data = data.Datos;
                var NuevaTiposDoc = [{
                    StrIdTipoDoc: data.StrIdTipoDoc,
                    StrDescripcion: data.StrDescripcion,

                }];

                CodigoTiposDocGlobal = data.StrIdTipoDoc;
                $rootScope.cargarTiposDoc(NuevaTiposDoc);
                FocoRegistro(data.StrIdTipoDoc);
                //$("#gridTiposDoc").dxDataGrid("instance").refresh();
                //$("#gridTiposDoc").dxDataGrid("instance").focus();

                TiposDocIrAConsulta();
                LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
            }
			, function (response) {
			    $('#TiposDoc_StrIdTipoDoc').focus();
			}
			);
        }

        //Editar
        if (Proceso == "Editar") {

            var ObjTiposDoc = ({
                StrIdTipoDoc: Datos_TiposDoc_StrIdTipoDoc,
                StrDescripcion: Datos_TiposDoc_StrDescripcion,

            });

            SrvTiposDoc.Editar(ObjTiposDoc, CodigoTiposDocGlobal).then(function (data) {
                data = data.Datos;
                var TiposDocActualizada = {
                    StrIdTipoDoc: data.StrIdTipoDoc,
                    StrDescripcion: data.StrDescripcion,

                };

                //Si solo cambio datos de la TiposDoc, entonces solo hacemos update
                AlmacenTiposDoc.push([{
                    type: "update",
                    key: CodigoTiposDocGlobal,
                    data: TiposDocActualizada
                }]);

                CodigoTiposDocGlobal = data.StrIdTipoDoc;
                limpiarTiposDoc();
                FocoRegistro(data.StrIdTipoDoc);
                //$("#gridTiposDoc").dxDataGrid("instance").refresh();
                //$("#gridTiposDoc").dxDataGrid("instance").focus();
                LoadSwalBasic('success', 'Notificación', 'Registro actualizado correctamente.', 'btn btn-success', 'Aceptar');

                TiposDocIrAConsulta();
            }, function (response) {
                $('#TiposDoc_StrIdTipoDoc').focus();
            });
        }

    }

    function FocoRegistro(registro) {
        setTimeout(function () {
            $("#gridTiposDoc").dxDataGrid({ focusedRowKey: registro });
        }, 500);
    }

    //Nuevo
    $rootScope.nuevaTiposDoc = function () {
        // Limpiar formulario
        limpiarTiposDoc();

        Proceso = "Nuevo";

        $('input[accesskey="TiposDoc_StrIdTipoDoc"]').attr('id', 'TiposDoc_StrIdTipoDoc');
        $('#TiposDoc_StrIdTipoDoc').focus();

    }

    //Editar
    $rootScope.editarTiposDoc = function (data) {
        CodigoTiposDocGlobal = data.StrIdTipoDoc;
        //MODIFICAR EL SEGUNDO PARAMETRO SEGUN SEA EL CASO (BLOQUEO)
        Set_TiposDoc_StrIdTipoDoc(data.StrIdTipoDoc, true);
        Set_TiposDoc_StrDescripcion(data.StrDescripcion, false);


        Proceso = "Editar";

        //MODIFICAR "CONTROLADOR_CAMPO" por el campo siguiente que debe tener el focus al editar
        $('input[accesskey="TiposDoc_StrDescripcion"]').attr('id', 'TiposDoc_StrDescripcion');
        $('#TiposDoc_StrDescripcion').focus();

    }

    // Función para limpiar el formulario de TiposDoc
    limpiarTiposDoc = function () {
        //AGREGAR EL PARAMETRO FALSE SI SE DESEA DESBLOQUEAR
        Set_TiposDoc_StrIdTipoDoc('', false);
        Set_TiposDoc_StrDescripcion('', false);


        Proceso = "Nuevo";
        $('.validation-summary-errors').remove();
    }

    $("#BtnCancelarTiposDoc").dxButton({
        tabIndex: codpermiso_TiposDoc + '3',
        icon: "close",
        text: "Cerrar",
        type: "normal",
        onClick: function (e) {
            TiposDocIrAConsulta();
        }
    });

    document.addEventListener('keyup', function (evt) {
        //Validamos tecla F2 para actualizar
        if (evt.key == 'F2' && Editar == "visibility") {
            //Validamos si la clave primaria del maestro esta llena
            if (CodigoTiposDocGlobal != undefined && CodigoTiposDocGlobal != "") {
                AlmacenTiposDoc.byKey(CodigoTiposDocGlobal).done(function (data) {
                    TiposDocIrAGestion();
                    $rootScope.editarTiposDoc(data);
                }).fail(function (error) {
                    console.log(error);
                });
            }
        }
    });
});

// Funciones para asignar valores a los campos
function Set_TiposDoc_StrIdTipoDoc(StrIdTipoDoc_TiposDoc, deshabilitado) {
    $('#txtTiposDoc_StrIdTipoDoc').dxTextBox({ value: StrIdTipoDoc_TiposDoc, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_TiposDoc_StrDescripcion(StrDescripcion_TiposDoc, deshabilitado) {
    $('#txtTiposDoc_StrDescripcion').dxTextBox({ value: StrDescripcion_TiposDoc, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}



// Mostrar lista de TiposDoc
function TiposDocIrAConsulta() {
    $("#PnlGridTiposDoc").show();
    $("#PnlGestionTiposDoc").hide();
}

// Mostrar formulario de gestión de TiposDoc
function TiposDocIrAGestion() {
    $("#PnlGridTiposDoc").hide();
    $("#PnlGestionTiposDoc").show();
}