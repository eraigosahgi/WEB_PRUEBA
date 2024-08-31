//DevExpress.localization.locale(navigator.language);

var ProdParametro3 = [];
var Agregar = false;
var Editar = false;
var Eliminar = false;
var CodigoProdParametro3Global;

ProdParametro3_Storage = [];
AlmacenProdParametro3 = new DevExpress.data.ArrayStore({
    key: "StrIdPParametro",
    data: ProdParametro3_Storage
});

app.controller('ConsultaProdParametro3Controller', function ConsultaProdParametro3Controller($scope, $rootScope, $location, SrvProdParametro3) {

    Maestro_ProdParametro3_Obtener();

    function Maestro_ProdParametro3_Obtener() {

        $("#gridProdParametro3").dxDataGrid({});
        ProdParametro3_Storage = [];
        AlmacenProdParametro3 = new DevExpress.data.ArrayStore({
            key: "StrIdPParametro",
            data: ProdParametro3_Storage,
            onPush: function (changes) {
                $("#gridProdParametro3").dxDataGrid("instance").refresh();
            },
        });
        SrvProdParametro3.Obtener().then(function (response) {
            $rootScope.consultarProdParametro3(response);
        });
    }

    $scope.CodigoProdParametro3;
    //Consultar ProdParametro3
    $rootScope.consultarProdParametro3 = function (data) {

        Agregar = data.Ingresar;
        Editar = data.Editar;
        Eliminar = data.Eliminar;

        data = data.Datos;
        ProdParametro3 = data;
        $rootScope.cargarProdParametro3(ProdParametro3);
        $("#gridProdParametro3").dxDataGrid({
            dataSource: {
                store: AlmacenProdParametro3,
                reshapeOnPush: true,
                pushAggregationTimeout: 100,
            },
            "export": {
                enabled: true,
                fileName: "ProdParametro3",
                id: "BtnExportar",
                allowExportSelectedData: false, texts: { exportAll: "Exportar a Excel" }
            },
            rowAlternationEnabled: true,
            showRowLines: true,
            showColumnLines: true,
            showBorders: true,
            focusedRowEnabled: true,
            key: ["StrIdPParametro"],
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
                            Maestro_ProdParametro3_Obtener();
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
				            ProdParametro3IrAGestion();
				            $rootScope.nuevaProdParametro3();
				        }
				    }
				})
            },
            onFocusedRowChanged: function (e) {
                try {
                    CodigoProdParametro3Global = e.row.key;
                } catch (e) {
                    $("#gridProdParametro3").dxDataGrid("instance").refresh();
                }
            },
            columns: [
			    {
			        caption: "Gestión",
			        width: 100,
			        showInColumnChooser: false,
			        cellTemplate: function (container, options) {

			            Editar = (Editar == true || Editar == "visibility") ? "visibility" : "hidden";
			            Eliminar = (Eliminar == true || Eliminar == "visibility") ? "visibility" : "hidden";

			            $("<div style='text-align: center;'>")
                            .append(
                                    $("<a style='color:#0f0f0f; scale: 1.2; padding: 0px 10px 0px 0px; display: inline-block; text-decoration: none;  margin-right:10px; visibility:visibility'  title='Ver' class='dx-link dx-link-edit dx-icon-info'></a>&nbsp;&nbsp; ").dxButton({
                                        elementAttr: { title: "Ver" },
                                        onClick: function () {
                                            ProdParametro3IrAGestion();
                                            var data = {
                                                StrIdPParametro: options.data.StrIdPParametro,
                                                StrDescripcion: options.data.StrDescripcion,
                                            };
                                            $rootScope.editarProdParametro3(data, true);
                                        }
                                    }).removeClass("dx-button dx-button-normal dx-widget")
                            )
						    .append(
							    $("<a style='display: inline-block; scale: 1.2; padding: 0px 10px 0px 0px; text-decoration: none;  margin-right:10px; text-decoration: none; visibility:" + Editar + " '  title='Editar' class='dx-link dx-link-edit dx-icon-edit' ></a>&nbsp;&nbsp; ").dxButton({
							        elementAttr: { title: "Editar" },
							        onClick: function () {
							            ProdParametro3IrAGestion();
							            var data = {
							                StrIdPParametro: options.data.StrIdPParametro,
							                StrDescripcion: options.data.StrDescripcion,
							            };
							            $rootScope.editarProdParametro3(data);
							        }
							    }).removeClass("dx-button dx-button-normal dx-widget")
					    )
					    .append(
							    $("<a style='color:red; scale: 1.2; display: inline-block; text-decoration: none; visibility:" + Eliminar + "' class='dx-link dx-link-delete dx-icon-trash'></a>&nbsp;&nbsp;").dxButton({
							        elementAttr: { title: "Eliminar" },
							        onClick: function () {
							            //Eliminar
							            LoadSwalConfirm('error', 'Proceso', '¿Desea eliminar el registro ' + options.data.StrIdPParametro + '?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.EliminarProdParametro3, options.data.StrIdPParametro);
							        }
							    }).removeClass("dx-button dx-button-normal dx-widget")
					    )
						    .append($(""))
						    .appendTo(container);
			        }
			    },
			    {
			        caption: "Código",
			        dataField: "StrIdPParametro",
			        dataType: "string"
			    },
                {
                    caption: "Descripción",
                    dataField: "StrDescripcion",
                    dataType: "string"
                },
            ]
        });
    }

    //Eliminar ProdParametro3
    $rootScope.EliminarProdParametro3 = function (ProdParametro3) {
        SrvProdParametro3.Eliminar(ProdParametro3).then(function (data) {
            AlmacenProdParametro3.push([{
                type: "remove",
                key: ProdParametro3
            }]);

            DevExpress.ui.notify("Registro eliminado con éxito", 'success', 3000);
        });
    }

    // Botón actualizar
    $("#BtnActualizarProdParametro3").dxButton({
        icon: "refresh", elementAttr: { title: "Actualizar" },
        onClick: function (e) {
            Maestro_ProdParametro3_Obtener();
        }
    });

    //Carga los Datos al array
    $rootScope.cargarProdParametro3 = function (data) {
        if (data != "") {
            data.forEach(function (d) {
                ProdParametro3_Storage = d;
                AlmacenProdParametro3.push([{ type: "insert", data: ProdParametro3_Storage }]);
            });
        }
        //$("#gridProdParametro3").dxDataGrid("instance").refresh();
    }
});

//Controlador de gestión de la ProdParametro3
app.controller('GestionProdParametro3Controller', function GestionProdParametro3Controller($scope, $rootScope, $location, SrvComboTabla, SrvListaGenerica, SrvProdParametro3) {

    var Datos_ProdParametro3_StrIdPParametro,
		Datos_ProdParametro3_StrDescripcion,

		Proceso = "Nuevo";

    var ValidarGestionProdParametro3 = "ValidarGestionProdParametro3";
    $("#validacion_ProdParametro3").dxValidationSummary(
	{
	    validationGroup: ValidarGestionProdParametro3
	});

    // Código
    $("#txtProdParametro3_Id").dxTextBox({
        tabIndex: 231011721,
        label: "Código",
        accessKey: "StrIdPParametro3",
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_ProdParametro3_StrIdPParametro = data.value;

            // Validar campo vacío
            if (Datos_ProdParametro3_StrIdPParametro == '' || Datos_ProdParametro3_StrIdPParametro == null || Datos_ProdParametro3_StrIdPParametro.length > 50) {
                $("#txtProdParametro3_Id").dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionProdParametro3,
                    validationRules: [
                        {
                            type: "required",
                            message: "Código requerido(a)"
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
        //    if (Proceso == "Nuevo") {
        //        MaestroExiste(AlmacenProdParametro3, "StrIdPParametro", "StrDescripcion", data.component._changedValue);
        //    }
        //}
    }).dxValidator({
        validationGroup: ValidarGestionProdParametro3,
        validationRules: [
            {
                type: "required",
                message: "Código requerido(a)"
            },
            {
                type: "stringLength",
                max: 50,
                min: 1,
                message: "Código permite máximo 50 caracteres."
            }
        ]
    });

    // Descripción
    $("#txtProdParametro3_Descripcion").dxTextBox({
        tabIndex: 231011722,
        label: "Descripción",
        accessKey: "ProdParametro3_Descripcion",
        onValueChanged: function (data) {
            Datos_ProdParametro3_StrDescripcion = data.value;

            // Validar campo vacío
            if (Datos_ProdParametro3_StrDescripcion == '' || Datos_ProdParametro3_StrDescripcion == null || Datos_ProdParametro3_StrDescripcion.length > 50) {
                $("#txtProdParametro3_Descripcion").dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionProdParametro3,
                    validationRules: [
                        {
                            type: "required",
                            message: "Descripción requerido(a)"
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
        }
    }).dxValidator({
        validationGroup: ValidarGestionProdParametro3,
        validationRules: [
            {
                type: "required",
                message: "Descripción requerido(a)"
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
    $("#BtnGuardarProdParametro3").dxButton({
        tabIndex: 231011723,
        icon: 'save',
        text: "Guardar",
        type: "default",
        validationGroup: ValidarGestionProdParametro3,
        onClick: function (e) {
            // Validar campo vacío
            if (Datos_ProdParametro3_StrIdPParametro == '' || Datos_ProdParametro3_StrIdPParametro == null) {
                $("#txtProdParametro3_Id").dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionProdParametro3,
                    validationRules: [
                        {
                            type: "required",
                            message: "Código requerido(a)"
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
            if (!Datos_ProdParametro3_StrDescripcion) {
                $("#txtProdParametro3_Descripcion").dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionProdParametro3,
                    validationRules: [
                        {
                            type: "required",
                            message: "Descripción requerido(a)"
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
                GuardarProdParametro3();
            }
        }
    });

    // Guardar ProdParametro3
    function GuardarProdParametro3() {
        //Nuevo
        if (Proceso == "Nuevo") {

            var ObjProdParametro3 = ({
                StrIdPParametro: Datos_ProdParametro3_StrIdPParametro,
                StrDescripcion: Datos_ProdParametro3_StrDescripcion,
            });

            var existe_pp3 =MaestroExiste(AlmacenProdParametro3, "StrIdPParametro", "StrDescripcion", Datos_ProdParametro3_StrIdPParametro);

            if (!existe_pp3) {
                SrvProdParametro3.Guardar(ObjProdParametro3).then(function (data) {
                    data = data.Datos;
                    var NuevaProdParametro3 = [{
                        StrIdPParametro: data.StrIdPParametro,
                        StrDescripcion: data.StrDescripcion,
                    }];

                    CodigoProdParametro3Global = data.StrIdPParametro;
                    $rootScope.cargarProdParametro3(NuevaProdParametro3);
                    FocoRegistro(data.StrIdPParametro);
                    //$("#gridProdParametro3").dxDataGrid("instance").refresh();
                    //$("#gridProdParametro3").dxDataGrid("instance").focus();

                    ProdParametro3IrAConsulta();
                    //LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
                    DevExpress.ui.notify("Registro almacenado con éxito", 'success', 3000);

                }, function (response) {
                    $('#txtStrIdPParametro').focus();
                });
            }
        }

        //Editar
        if (Proceso == "Editar") {

            var ObjProdParametro3 = ({
                StrIdPParametro: Datos_ProdParametro3_StrIdPParametro,
                StrDescripcion: Datos_ProdParametro3_StrDescripcion,
            });

            SrvProdParametro3.Editar(ObjProdParametro3, CodigoProdParametro3Global).then(function (data) {
                data = data.Datos;
                var ProdParametro3Actualizada = {
                    StrIdPParametro: data.StrIdPParametro,
                    StrDescripcion: data.StrDescripcion,
                };

                //Si solo cambio datos de la ProdParametro3, entonces solo hacemos update
                AlmacenProdParametro3.push([{
                    type: "update",
                    key: CodigoProdParametro3Global,
                    data: ProdParametro3Actualizada
                }]);

                CodigoProdParametro3Global = data.StrIdPParametro;
                limpiarProdParametro3();
                FocoRegistro(data.StrIdPParametro);
                //$("#gridProdParametro3").dxDataGrid("instance").refresh();
                //$("#gridProdParametro3").dxDataGrid("instance").focus();
                //LoadSwalBasic('success', 'Notificación', 'Registro actualizado correctamente.', 'btn btn-success', 'Aceptar');
                DevExpress.ui.notify("Registro actualizado con éxito", 'success', 3000);

                ProdParametro3IrAConsulta();
            }, function (response) {
                $('#txtStrIdPParametro').focus();
            });
        }

    }

    function FocoRegistro(registro) {
        setTimeout(function () {
            $("#gridProdParametro3").dxDataGrid({ focusedRowKey: registro });
        }, 500);
    }

    //Nuevo
    $rootScope.nuevaProdParametro3 = function () {
        // Limpiar formulario
        limpiarProdParametro3();

        Proceso = "Nuevo";

        $('input[accesskey="StrIdPParametro3"]').attr('id', 'txtStrIdPParametro3');
        $('#txtStrIdPParametro3').focus();

    }

    //Editar
    $rootScope.editarProdParametro3 = function (data, solo_ver) {

        //Se agrega este proceso para validar si el usuario le dio ver o editar
        if (solo_ver == undefined) {
            solo_ver = false;
        }

        CodigoProdParametro3Global = data.StrIdPParametro;

        Set_ProdParametro3ID(data.StrIdPParametro, solo_ver);
        Set_ProdParametro3Descripcion(data.StrDescripcion, solo_ver);

        Proceso = "Editar";
        $("#txtProdParametro3_Id").dxTextBox({ disabled: true });
        $("#BtnGuardarProdParametro3").dxButton({
            visible: !solo_ver//Se agrega este proceso para validar si el usuario le dio ver o editar
        });
        $('input[accesskey="ProdParametro3_Descripcion"]').attr('id', 'ProdParametro3_Descripcion');
        $('#ProdParametro3_Descripcion').focus();
    }

    // Función para limpiar el formulario de ProdParametro3
    limpiarProdParametro3 = function () {
        Set_ProdParametro3ID('', false);
        Set_ProdParametro3Descripcion('', false);

        Proceso = "Nuevo";
        $('.validation-summary-errors').remove();
        $("#BtnGuardarProdParametro3").dxButton({
            visible: true//Se agrega este proceso para validar si el usuario le dio ver o editar
        });
    }

    $("#BtnCancelarProdParametro3").dxButton({
        tabIndex: 231011724,
        icon: "close",
        text: "Cerrar",
        type: "normal",
        onClick: function (e) {
            ProdParametro3IrAConsulta();
        }
    });

    document.addEventListener('keyup', function (evt) {
        //Validamos tecla F2 para actualizar
        if (evt.key == 'F2' && Editar == "visibility") {
            //Validamos si la clave primaria del maestro esta llena
            if (CodigoProdParametro3Global != undefined && CodigoProdParametro3Global != "") {
                AlmacenProdParametro3.byKey(CodigoProdParametro3Global).done(function (data) {
                    ProdParametro3IrAGestion();
                    $rootScope.editarProdParametro3(data);
                }).fail(function (error) {
                    console.log(error);
                });
            }
        }
    });
});

// Funciones para asignar valores a los campos
function Set_ProdParametro3ID(id_ProdParametro3, deshabilitado) {
    $("#txtProdParametro3_Id").dxTextBox({ value: id_ProdParametro3, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}
function Set_ProdParametro3Descripcion(descripcion, deshabilitado) {
    $("#txtProdParametro3_Descripcion").dxTextBox({ value: descripcion, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

// Mostrar lista de ProdParametro3
function ProdParametro3IrAConsulta() {
    $("#PnlGridProdParametro3").show();
    $("#PnlGestionProdParametro3").hide();
}

// Mostrar formulario de gestión de ProdParametro3
function ProdParametro3IrAGestion() {
    $("#PnlGridProdParametro3").hide();
    $("#PnlGestionProdParametro3").show();
}