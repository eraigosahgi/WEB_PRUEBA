
//DevExpress.localization.locale(navigator.language);

var ClasesDoc = [];
var Agregar = false;
var Editar = false;
var Eliminar = false;
var CodigoClasesDocGlobal;
//MODIFICAR CODIGO DE PERMISO SEGUN EL CASO
var codpermiso_ClasesDoc = "2710242";

ClasesDoc_Storage = [];
AlmacenClasesDoc = new DevExpress.data.ArrayStore({
    key: "StrIdClaseDoc",
    data: ClasesDoc_Storage
});

app.controller('ConsultaClasesDocController', function ConsultaClasesDocController($scope, $rootScope, $location, SrvClasesDoc) {

    Maestro_ClasesDoc_Obtener();

    function Maestro_ClasesDoc_Obtener() {

        $("#gridClasesDoc").dxDataGrid({});
        ClasesDoc_Storage = [];
        AlmacenClasesDoc = new DevExpress.data.ArrayStore({
            key: "StrIdClaseDoc",
            data: ClasesDoc_Storage,
            onPush: function (changes) {
                $("#gridClasesDoc").dxDataGrid("instance").refresh();
            },
        });
        SrvClasesDoc.Obtener().then(function (response) {
            $rootScope.consultarClasesDoc(response);
        });
    }

    $scope.CodigoClasesDoc;
    //Consultar ClasesDoc
    $rootScope.consultarClasesDoc = function (data) {

        Agregar = data.Ingresar;
        Editar = data.Editar;
        Eliminar = data.Eliminar;

        data = data.Datos;
        ClasesDoc = data;
        $rootScope.cargarClasesDoc(ClasesDoc);
        $("#gridClasesDoc").dxDataGrid({
            dataSource: {
                store: AlmacenClasesDoc,
                reshapeOnPush: true,
                pushAggregationTimeout: 100,
            },
            "export": {
                enabled: true,
                fileName: "ClasesDoc",
                id: "BtnExportar",
                allowExportSelectedData: false, texts: { exportAll: "Exportar a Excel" }
            },
            rowAlternationEnabled: true,
            showRowLines: true,
            showColumnLines: true,
            showBorders: true,
            focusedRowEnabled: true,
            key: ["StrIdClaseDoc"],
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
                            Maestro_ClasesDoc_Obtener();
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
				            ClasesDocIrAGestion();
				            $rootScope.nuevaClasesDoc();
				        }
				    }
				})
            },
            onFocusedRowChanged: function (e) {
                try {
                    CodigoClasesDocGlobal = e.row.key;
                } catch (e) {
                    $("#gridClasesDoc").dxDataGrid("instance").refresh();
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
							            ClasesDocIrAGestion();
							            $rootScope.editarClasesDoc(options.data);
							        }
							    }).removeClass("dx-button dx-button-normal dx-widget")
					    )
					    .append(
							    $("<a style='display: inline-block; text-decoration: none; visibility:" + Eliminar + "' class='dx-link dx-link-delete dx-icon-trash'></a>&nbsp;&nbsp;").dxButton({
							        elementAttr: { title: "Eliminar" },
							        elementAttr: { title: "Eliminar" },
							        onClick: function () {
							            //Eliminar
							            LoadSwalConfirm('error', 'Proceso', '¿Desea eliminar el registro ' + options.data.StrIdClaseDoc + '?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.EliminarClasesDoc, options.data.StrIdClaseDoc);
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
				    dataField: 'StrIdClaseDoc'
				},
                {
                    caption: 'Descripción',
                    dataType: 'string',
                    dataField: 'StrDescripcion'
                },

            ]
        });
    }

    //Eliminar ClasesDoc
    $rootScope.EliminarClasesDoc = function (ClasesDoc) {
        SrvClasesDoc.Eliminar(ClasesDoc).then(function (data) {
            AlmacenClasesDoc.push([{
                type: "remove",
                key: ClasesDoc
            }]);

            DevExpress.ui.notify("Registro eliminado con éxito", 'success', 3000);
        });
    }

    // Botón actualizar
    $("#BtnActualizarClasesDoc").dxButton({
        icon: "refresh", elementAttr: { title: "Actualizar" },
        onClick: function (e) {
            Maestro_ClasesDoc_Obtener();
        }
    });

    //Carga los Datos al array
    $rootScope.cargarClasesDoc = function (data) {
        if (data != "") {
            data.forEach(function (d) {
                ClasesDoc_Storage = d;
                AlmacenClasesDoc.push([{ type: "insert", data: ClasesDoc_Storage }]);
            });
        }
        //$("#gridClasesDoc").dxDataGrid("instance").refresh();
    }
});

//Controlador de gestión de la ClasesDoc
app.controller('GestionClasesDocController', function GestionClasesDocController($scope, $rootScope, $location, SrvComboTabla, SrvListaGenerica, SrvClasesDoc) {

    var Datos_ClasesDoc_StrIdClaseDoc,
        Datos_ClasesDoc_StrDescripcion,


		Proceso = "Nuevo";

    var ValidarGestionClasesDoc = "ValidarGestionClasesDoc";
    $("#validacion_ClasesDoc").dxValidationSummary(
	{
	    validationGroup: ValidarGestionClasesDoc
	});

    // Código
    $('#txtClasesDoc_StrIdClaseDoc').dxTextBox({
        tabIndex: codpermiso_ClasesDoc + '0',
        accessKey: 'ClasesDoc_StrIdClaseDoc',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_ClasesDoc_StrIdClaseDoc = data.value;

            // Validar campo vacío
            if (Datos_ClasesDoc_StrIdClaseDoc == '' || Datos_ClasesDoc_StrIdClaseDoc == null) {
                $('#txtClasesDoc_StrIdClaseDoc').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionClasesDoc,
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
                MaestroExiste_v2(AlmacenClasesDoc, 'StrIdClaseDoc', data.component._changedValue, 'ClasesDoc');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionClasesDoc,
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

    $('#txtClasesDoc_StrDescripcion').dxTextBox({
        tabIndex: codpermiso_ClasesDoc + '1',
        accessKey: 'ClasesDoc_StrDescripcion',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_ClasesDoc_StrDescripcion = data.value;

            // Validar campo vacío
            if (Datos_ClasesDoc_StrDescripcion == '' || Datos_ClasesDoc_StrDescripcion == null) {
                $('#txtClasesDoc_StrDescripcion').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionClasesDoc,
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
        validationGroup: ValidarGestionClasesDoc,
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
    $("#BtnGuardarClasesDoc").dxButton({
        tabIndex: codpermiso_ClasesDoc + '2',
        icon: 'save',
        text: "Guardar",
        type: "default",
        validationGroup: ValidarGestionClasesDoc,
        onClick: function (e) {

            // Validar campo vacío
            if (Datos_ClasesDoc_StrIdClaseDoc == '' || Datos_ClasesDoc_StrIdClaseDoc == null) {
                $('#txtClasesDoc_StrIdClaseDoc').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionClasesDoc,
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
                GuardarClasesDoc();
            }
        }
    });

    // Guardar ClasesDoc
    function GuardarClasesDoc() {
        //Nuevo
        if (Proceso == "Nuevo") {

            var ObjClasesDoc = ({
                StrIdClaseDoc: Datos_ClasesDoc_StrIdClaseDoc,
                StrDescripcion: Datos_ClasesDoc_StrDescripcion,

            });

            SrvClasesDoc.Guardar(ObjClasesDoc).then(function (data) {
                data = data.Datos;
                var NuevaClasesDoc = [{
                    StrIdClaseDoc: data.StrIdClaseDoc,
                    StrDescripcion: data.StrDescripcion,

                }];

                CodigoClasesDocGlobal = data.StrIdClaseDoc;
                $rootScope.cargarClasesDoc(NuevaClasesDoc);
                FocoRegistro(data.StrIdClaseDoc);
                //$("#gridClasesDoc").dxDataGrid("instance").refresh();
                //$("#gridClasesDoc").dxDataGrid("instance").focus();

                ClasesDocIrAConsulta();
                LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
            }
			, function (response) {
			    $('#ClasesDoc_StrIdClaseDoc').focus();
			}
			);
        }

        //Editar
        if (Proceso == "Editar") {

            var ObjClasesDoc = ({
                StrIdClaseDoc: Datos_ClasesDoc_StrIdClaseDoc,
                StrDescripcion: Datos_ClasesDoc_StrDescripcion,

            });

            SrvClasesDoc.Editar(ObjClasesDoc, CodigoClasesDocGlobal).then(function (data) {
                data = data.Datos;
                var ClasesDocActualizada = {
                    StrIdClaseDoc: data.StrIdClaseDoc,
                    StrDescripcion: data.StrDescripcion,

                };

                //Si solo cambio datos de la ClasesDoc, entonces solo hacemos update
                AlmacenClasesDoc.push([{
                    type: "update",
                    key: CodigoClasesDocGlobal,
                    data: ClasesDocActualizada
                }]);

                CodigoClasesDocGlobal = data.StrIdClaseDoc;
                limpiarClasesDoc();
                FocoRegistro(data.StrIdClaseDoc);
                //$("#gridClasesDoc").dxDataGrid("instance").refresh();
                //$("#gridClasesDoc").dxDataGrid("instance").focus();
                LoadSwalBasic('success', 'Notificación', 'Registro actualizado correctamente.', 'btn btn-success', 'Aceptar');

                ClasesDocIrAConsulta();
            }, function (response) {
                $('#ClasesDoc_StrIdClaseDoc').focus();
            });
        }

    }

    function FocoRegistro(registro) {
        setTimeout(function () {
            $("#gridClasesDoc").dxDataGrid({ focusedRowKey: registro });
        }, 500);
    }

    //Nuevo
    $rootScope.nuevaClasesDoc = function () {
        // Limpiar formulario
        limpiarClasesDoc();

        Proceso = "Nuevo";

        $('input[accesskey="ClasesDoc_StrIdClaseDoc"]').attr('id', 'ClasesDoc_StrIdClaseDoc');
        $('#ClasesDoc_StrIdClaseDoc').focus();

    }

    //Editar
    $rootScope.editarClasesDoc = function (data) {
        CodigoClasesDocGlobal = data.StrIdClaseDoc;
        //MODIFICAR EL SEGUNDO PARAMETRO SEGUN SEA EL CASO (BLOQUEO)
        Set_ClasesDoc_StrIdClaseDoc(data.StrIdClaseDoc, true);
        Set_ClasesDoc_StrDescripcion(data.StrDescripcion, false);


        Proceso = "Editar";

        //MODIFICAR "CONTROLADOR_CAMPO" por el campo siguiente que debe tener el focus al editar
        $('input[accesskey="ClasesDoc_StrDescripcion"]').attr('id', 'ClasesDoc_StrDescripcion');
        $('#ClasesDoc_StrDescripcion').focus();

    }

    // Función para limpiar el formulario de ClasesDoc
    limpiarClasesDoc = function () {
        //AGREGAR EL PARAMETRO FALSE SI SE DESEA DESBLOQUEAR
        Set_ClasesDoc_StrIdClaseDoc('', false);
        Set_ClasesDoc_StrDescripcion('', false);


        Proceso = "Nuevo";
        $('.validation-summary-errors').remove();
    }

    $("#BtnCancelarClasesDoc").dxButton({
        tabIndex: codpermiso_ClasesDoc + '3',
        icon: "close",
        text: "Cerrar",
        type: "normal",
        onClick: function (e) {
            ClasesDocIrAConsulta();
        }
    });

    document.addEventListener('keyup', function (evt) {
        //Validamos tecla F2 para actualizar
        if (evt.key == 'F2' && Editar == "visibility") {
            //Validamos si la clave primaria del maestro esta llena
            if (CodigoClasesDocGlobal != undefined && CodigoClasesDocGlobal != "") {
                AlmacenClasesDoc.byKey(CodigoClasesDocGlobal).done(function (data) {
                    ClasesDocIrAGestion();
                    $rootScope.editarClasesDoc(data);
                }).fail(function (error) {
                    console.log(error);
                });
            }
        }
    });
});

// Funciones para asignar valores a los campos
function Set_ClasesDoc_StrIdClaseDoc(StrIdClaseDoc_ClasesDoc, deshabilitado) {
    $('#txtClasesDoc_StrIdClaseDoc').dxTextBox({ value: StrIdClaseDoc_ClasesDoc, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_ClasesDoc_StrDescripcion(StrDescripcion_ClasesDoc, deshabilitado) {
    $('#txtClasesDoc_StrDescripcion').dxTextBox({ value: StrDescripcion_ClasesDoc, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}



// Mostrar lista de ClasesDoc
function ClasesDocIrAConsulta() {
    $("#PnlGridClasesDoc").show();
    $("#PnlGestionClasesDoc").hide();
}

// Mostrar formulario de gestión de ClasesDoc
function ClasesDocIrAGestion() {
    $("#PnlGridClasesDoc").hide();
    $("#PnlGestionClasesDoc").show();
}