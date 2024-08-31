//DevExpress.localization.locale(navigator.language);

var ProdParametro6 = [];
var Agregar = false;
var Editar = false;
var Eliminar = false;
var CodigoProdParametro6Global;

ProdParametro6_Storage = [];
AlmacenProdParametro6 = new DevExpress.data.ArrayStore({
    key: "StrIdPParametro",
    data: ProdParametro6_Storage
});

app.controller('ConsultaProdParametro6Controller', function ConsultaProdParametro6Controller($scope, $rootScope, $location, SrvProdParametro6) {

    Maestro_ProdParametro6_Obtener();

    function Maestro_ProdParametro6_Obtener() {

        $("#gridProdParametro6").dxDataGrid({});
        ProdParametro6_Storage = [];
        AlmacenProdParametro6 = new DevExpress.data.ArrayStore({
            key: "StrIdPParametro",
            data: ProdParametro6_Storage,
            onPush: function (changes) {
                $("#gridProdParametro6").dxDataGrid("instance").refresh();
            },
        });
        SrvProdParametro6.Obtener().then(function (response) {
            $rootScope.consultarProdParametro6(response);
        });
    }

    $scope.CodigoProdParametro6;
    //Consultar ProdParametro6
    $rootScope.consultarProdParametro6 = function (data) {

        Agregar = data.Ingresar;
        Editar = data.Editar;
        Eliminar = data.Eliminar;

        data = data.Datos;
        ProdParametro6 = data;
        $rootScope.cargarProdParametro6(ProdParametro6);
        $("#gridProdParametro6").dxDataGrid({
            dataSource: {
                store: AlmacenProdParametro6,
                reshapeOnPush: true,
                pushAggregationTimeout: 100,
            },
            "export": {
                enabled: true,
                fileName: "ProdParametro6",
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
                            Maestro_ProdParametro6_Obtener();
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
				            ProdParametro6IrAGestion();
				            $rootScope.nuevaProdParametro6();
				        }
				    }
				})
            },
            onFocusedRowChanged: function (e) {
                try {
                    CodigoProdParametro6Global = e.row.key;
                } catch (e) {
                    $("#gridProdParametro6").dxDataGrid("instance").refresh();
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
                                            ProdParametro6IrAGestion();
                                            var data = {
                                                StrIdPParametro: options.data.StrIdPParametro,
                                                StrDescripcion: options.data.StrDescripcion,
                                            };
                                            $rootScope.editarProdParametro6(data, true);
                                        }
                                    }).removeClass("dx-button dx-button-normal dx-widget")
                            )
						    .append(
							    $("<a style='display: inline-block; scale: 1.2; padding: 0px 10px 0px 0px; text-decoration: none;  margin-right:10px; text-decoration: none; visibility:" + Editar + " '  title='Editar' class='dx-link dx-link-edit dx-icon-edit' ></a>&nbsp;&nbsp; ").dxButton({
							        elementAttr: { title: "Editar" },
							        onClick: function () {
							            ProdParametro6IrAGestion();
							            var data = {
							                StrIdPParametro: options.data.StrIdPParametro,
							                StrDescripcion: options.data.StrDescripcion,
							            };
							            $rootScope.editarProdParametro6(data);
							        }
							    }).removeClass("dx-button dx-button-normal dx-widget")
					    )
					    .append(
							    $("<a style='color:red; scale: 1.2; display: inline-block; text-decoration: none; visibility:" + Eliminar + "' class='dx-link dx-link-delete dx-icon-trash'></a>&nbsp;&nbsp;").dxButton({
							        elementAttr: { title: "Eliminar" },
							        onClick: function () {
							            //Eliminar
							            LoadSwalConfirm('error', 'Proceso', '¿Desea eliminar el registro ' + options.data.StrIdPParametro + '?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.EliminarProdParametro6, options.data.StrIdPParametro);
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

    //Eliminar ProdParametro6
    $rootScope.EliminarProdParametro6 = function (ProdParametro6) {
        SrvProdParametro6.Eliminar(ProdParametro6).then(function (data) {
            AlmacenProdParametro6.push([{
                type: "remove",
                key: ProdParametro6
            }]);

            DevExpress.ui.notify("Registro eliminado con éxito", 'success', 3000);
        });
    }

    // Botón actualizar
    $("#BtnActualizarProdParametro6").dxButton({
        icon: "refresh", elementAttr: { title: "Actualizar" },
        onClick: function (e) {
            Maestro_ProdParametro6_Obtener();
        }
    });

    //Carga los Datos al array
    $rootScope.cargarProdParametro6 = function (data) {
        if (data != "") {
            data.forEach(function (d) {
                ProdParametro6_Storage = d;
                AlmacenProdParametro6.push([{ type: "insert", data: ProdParametro6_Storage }]);
            });
        }
        //$("#gridProdParametro6").dxDataGrid("instance").refresh();
    }
});

//Controlador de gestión de la ProdParametro6
app.controller('GestionProdParametro6Controller', function GestionProdParametro6Controller($scope, $rootScope, $location, SrvComboTabla, SrvListaGenerica, SrvProdParametro6) {

    var Datos_ProdParametro6_StrIdPParametro,
		Datos_ProdParametro6_StrDescripcion,

		Proceso = "Nuevo";

    var ValidarGestionProdParametro6 = "ValidarGestionProdParametro6";
    $("#validacion_ProdParametro6").dxValidationSummary(
	{
	    validationGroup: ValidarGestionProdParametro6
	});

    // Código
    $("#txtProdParametro6_Id").dxTextBox({
        tabIndex: 231011751,
        label: "Código",
        accessKey: "StrIdPParametro6",
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_ProdParametro6_StrIdPParametro = data.value;

            // Validar campo vacío
            if (Datos_ProdParametro6_StrIdPParametro == '' || Datos_ProdParametro6_StrIdPParametro == null || Datos_ProdParametro6_StrIdPParametro.length > 50) {
                $("#txtProdParametro6_Id").dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionProdParametro6,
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
        //        MaestroExiste(AlmacenProdParametro6, "StrIdPParametro", "StrDescripcion", data.component._changedValue);
        //    }
        //}
    }).dxValidator({
        validationGroup: ValidarGestionProdParametro6,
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
    $("#txtProdParametro6_Descripcion").dxTextBox({
        tabIndex: 231011752,
        label: "Descripción",
        accessKey: "ProdParametro6_Descripcion",
        onValueChanged: function (data) {
            Datos_ProdParametro6_StrDescripcion = data.value;

            // Validar campo vacío
            if (Datos_ProdParametro6_StrDescripcion == '' || Datos_ProdParametro6_StrDescripcion == null || Datos_ProdParametro6_StrDescripcion.length > 50) {
                $("#txtProdParametro6_Descripcion").dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionProdParametro6,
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
        validationGroup: ValidarGestionProdParametro6,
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
    $("#BtnGuardarProdParametro6").dxButton({
        tabIndex: 231011753,
        icon: 'save',
        text: "Guardar",
        type: "default",
        validationGroup: ValidarGestionProdParametro6,
        onClick: function (e) {
            // Validar campo vacío
            if (Datos_ProdParametro6_StrIdPParametro == '' || Datos_ProdParametro6_StrIdPParametro == null) {
                $("#txtProdParametro6_Id").dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionProdParametro6,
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
            if (!Datos_ProdParametro6_StrDescripcion) {
                $("#txtProdParametro6_Descripcion").dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionProdParametro6,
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
                GuardarProdParametro6();
            }
        }
    });

    // Guardar ProdParametro6
    function GuardarProdParametro6() {
        //Nuevo
        if (Proceso == "Nuevo") {

            var ObjProdParametro6 = ({
                StrIdPParametro: Datos_ProdParametro6_StrIdPParametro,
                StrDescripcion: Datos_ProdParametro6_StrDescripcion,
            });

            var existe_pp6 = MaestroExiste(AlmacenProdParametro6, "StrIdPParametro", "StrDescripcion", Datos_ProdParametro6_StrIdPParametro);

            if (!existe_pp6) {
                SrvProdParametro6.Guardar(ObjProdParametro6).then(function (data) {
                    data = data.Datos;
                    var NuevaProdParametro6 = [{
                        StrIdPParametro: data.StrIdPParametro,
                        StrDescripcion: data.StrDescripcion,
                    }];

                    CodigoProdParametro6Global = data.StrIdPParametro;
                    $rootScope.cargarProdParametro6(NuevaProdParametro6);
                    FocoRegistro(data.StrIdPParametro);
                    //$("#gridProdParametro6").dxDataGrid("instance").refresh();
                    //$("#gridProdParametro6").dxDataGrid("instance").focus();

                    ProdParametro6IrAConsulta();
                    //LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
                    DevExpress.ui.notify("Registro almacenado con éxito", 'success', 3000);
                }, function (response) {
                    $('#txtStrIdPParametro').focus();
                });
            }
        }

        //Editar
        if (Proceso == "Editar") {

            var ObjProdParametro6 = ({
                StrIdPParametro: Datos_ProdParametro6_StrIdPParametro,
                StrDescripcion: Datos_ProdParametro6_StrDescripcion,
            });

            SrvProdParametro6.Editar(ObjProdParametro6, CodigoProdParametro6Global).then(function (data) {
                data = data.Datos;
                var ProdParametro6Actualizada = {
                    StrIdPParametro: data.StrIdPParametro,
                    StrDescripcion: data.StrDescripcion,
                };

                //Si solo cambio datos de la ProdParametro6, entonces solo hacemos update
                AlmacenProdParametro6.push([{
                    type: "update",
                    key: CodigoProdParametro6Global,
                    data: ProdParametro6Actualizada
                }]);

                CodigoProdParametro6Global = data.StrIdPParametro;
                limpiarProdParametro6();
                FocoRegistro(data.StrIdPParametro);
                //$("#gridProdParametro6").dxDataGrid("instance").refresh();
                //$("#gridProdParametro6").dxDataGrid("instance").focus();
                //LoadSwalBasic('success', 'Notificación', 'Registro actualizado correctamente.', 'btn btn-success', 'Aceptar');
                DevExpress.ui.notify("Registro actualizado con éxito", 'success', 3000);

                ProdParametro6IrAConsulta();
            }, function (response) {
                $('#txtStrIdPParametro').focus();
            });
        }

    }

    function FocoRegistro(registro) {
        setTimeout(function () {
            $("#gridProdParametro6").dxDataGrid({ focusedRowKey: registro });
        }, 500);
    }

    //Nuevo
    $rootScope.nuevaProdParametro6 = function () {
        // Limpiar formulario
        limpiarProdParametro6();

        Proceso = "Nuevo";

        $('input[accesskey="StrIdPParametro6"]').attr('id', 'txtStrIdPParametro6');
        $('#txtStrIdPParametro6').focus();
    }

    //Editar
    $rootScope.editarProdParametro6 = function (data, solo_ver) {

        //Se agrega este proceso para validar si el usuario le dio ver o editar
        if (solo_ver == undefined) {
            solo_ver = false;
        }

        CodigoProdParametro6Global = data.StrIdPParametro;

        Set_ProdParametro6ID(data.StrIdPParametro, solo_ver);
        Set_ProdParametro6Descripcion(data.StrDescripcion, solo_ver);

        Proceso = "Editar";
        $("#txtProdParametro6_Id").dxTextBox({ disabled: true });
        $("#BtnGuardarProdParametro6").dxButton({
            visible: !solo_ver//Se agrega este proceso para validar si el usuario le dio ver o editar
        });
        $('input[accesskey="ProdParametro6_Descripcion"]').attr('id', 'ProdParametro6_Descripcion');
        $('#ProdParametro6_Descripcion').focus();

    }

    // Función para limpiar el formulario de ProdParametro6
    limpiarProdParametro6 = function () {
        Set_ProdParametro6ID('', false);
        Set_ProdParametro6Descripcion('', false);

        Proceso = "Nuevo";
        $('.validation-summary-errors').remove();
        $("#BtnGuardarProdParametro6").dxButton({
            visible: true//Se agrega este proceso para validar si el usuario le dio ver o editar
        });
    }

    $("#BtnCancelarProdParametro6").dxButton({
        tabIndex: 231011754,
        icon: "close",
        text: "Cerrar",
        type: "normal",
        onClick: function (e) {
            ProdParametro6IrAConsulta();
        }
    });

    document.addEventListener('keyup', function (evt) {
        //Validamos tecla F2 para actualizar
        if (evt.key == 'F2' && Editar == "visibility") {
            //Validamos si la clave primaria del maestro esta llena
            if (CodigoProdParametro6Global != undefined && CodigoProdParametro6Global != "") {
                AlmacenProdParametro6.byKey(CodigoProdParametro6Global).done(function (data) {
                    ProdParametro6IrAGestion();
                    $rootScope.editarProdParametro6(data);
                }).fail(function (error) {
                    console.log(error);
                });
            }
        }
    });
});

// Funciones para asignar valores a los campos
function Set_ProdParametro6ID(id_ProdParametro6, deshabilitado) {
    $("#txtProdParametro6_Id").dxTextBox({ value: id_ProdParametro6, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}
function Set_ProdParametro6Descripcion(descripcion, deshabilitado) {
    $("#txtProdParametro6_Descripcion").dxTextBox({ value: descripcion, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

// Mostrar lista de ProdParametro6
function ProdParametro6IrAConsulta() {
    $("#PnlGridProdParametro6").show();
    $("#PnlGestionProdParametro6").hide();
}

// Mostrar formulario de gestión de ProdParametro6
function ProdParametro6IrAGestion() {
    $("#PnlGridProdParametro6").hide();
    $("#PnlGestionProdParametro6").show();
}