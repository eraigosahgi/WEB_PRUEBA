
//DevExpress.localization.locale(navigator.language);

var ProdParametro4 = [];
var Agregar = false;
var Editar = false;
var Eliminar = false;
var CodigoProdParametro4Global;

ProdParametro4_Storage = [];
AlmacenProdParametro4 = new DevExpress.data.ArrayStore({
    key: "StrIdPParametro",
    data: ProdParametro4_Storage
});

app.controller('ConsultaProdParametro4Controller', function ConsultaProdParametro4Controller($scope, $rootScope, $location, SrvProdParametro4) {

    Maestro_ProdParametro4_Obtener();

    function Maestro_ProdParametro4_Obtener() {

        $("#gridProdParametro4").dxDataGrid({});
        ProdParametro4_Storage = [];
        AlmacenProdParametro4 = new DevExpress.data.ArrayStore({
            key: "StrIdPParametro",
            data: ProdParametro4_Storage,
            onPush: function (changes) {
                $("#gridProdParametro4").dxDataGrid("instance").refresh();
            },
        });
        SrvProdParametro4.Obtener().then(function (response) {
            $rootScope.consultarProdParametro4(response);
        });
    }

    $scope.CodigoProdParametro4;
    //Consultar ProdParametro4
    $rootScope.consultarProdParametro4 = function (data) {

        Agregar = data.Ingresar;
        Editar = data.Editar;
        Eliminar = data.Eliminar;

        data = data.Datos;
        ProdParametro4 = data;
        $rootScope.cargarProdParametro4(ProdParametro4);
        $("#gridProdParametro4").dxDataGrid({
            dataSource: {
                store: AlmacenProdParametro4,
                reshapeOnPush: true,
                pushAggregationTimeout: 100,
            },
            "export": {
                enabled: true,
                fileName: "ProdParametro4",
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
                            Maestro_ProdParametro4_Obtener();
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
				            ProdParametro4IrAGestion();
				            $rootScope.nuevaProdParametro4();
				        }
				    }
				})
            },
            onFocusedRowChanged: function (e) {
                try {
                    CodigoProdParametro4Global = e.row.key;
                } catch (e) {
                    $("#gridProdParametro4").dxDataGrid("instance").refresh();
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
                                            ProdParametro4IrAGestion();
                                            var data = {
                                                StrIdPParametro: options.data.StrIdPParametro,
                                                StrDescripcion: options.data.StrDescripcion,
                                            };
                                            $rootScope.editarProdParametro4(data, true);
                                        }
                                    }).removeClass("dx-button dx-button-normal dx-widget")
                            )
						    .append(
							    $("<a style='display: inline-block; scale: 1.2; padding: 0px 10px 0px 0px; text-decoration: none;  margin-right:10px; text-decoration: none; visibility:" + Editar + " '  title='Editar' class='dx-link dx-link-edit dx-icon-edit' ></a>&nbsp;&nbsp; ").dxButton({
							        elementAttr: { title: "Editar" },
							        onClick: function () {
							            ProdParametro4IrAGestion();
							            var data = {
							                StrIdPParametro: options.data.StrIdPParametro,
							                StrDescripcion: options.data.StrDescripcion,
							            };
							            $rootScope.editarProdParametro4(data);
							        }
							    }).removeClass("dx-button dx-button-normal dx-widget")
					    )
					    .append(
							    $("<a style='color:red; scale: 1.2; display: inline-block; text-decoration: none; visibility:" + Eliminar + "' class='dx-link dx-link-delete dx-icon-trash'></a>&nbsp;&nbsp;").dxButton({
							        elementAttr: { title: "Eliminar" },
							        onClick: function () {
							            //Eliminar
							            LoadSwalConfirm('error', 'Proceso', '¿Desea eliminar el registro ' + options.data.StrIdPParametro + '?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.EliminarProdParametro4, options.data.StrIdPParametro);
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

    //Eliminar ProdParametro4
    $rootScope.EliminarProdParametro4 = function (ProdParametro4) {
        SrvProdParametro4.Eliminar(ProdParametro4).then(function (data) {
            AlmacenProdParametro4.push([{
                type: "remove",
                key: ProdParametro4
            }]);

            DevExpress.ui.notify("Registro eliminado con éxito", 'success', 3000);
        });
    }

    // Botón actualizar
    $("#BtnActualizarProdParametro4").dxButton({
        icon: "refresh", elementAttr: { title: "Actualizar" },
        onClick: function (e) {
            Maestro_ProdParametro4_Obtener();
        }
    });

    //Carga los Datos al array
    $rootScope.cargarProdParametro4 = function (data) {
        if (data != "") {
            data.forEach(function (d) {
                ProdParametro4_Storage = d;
                AlmacenProdParametro4.push([{ type: "insert", data: ProdParametro4_Storage }]);
            });
        }
        //$("#gridProdParametro4").dxDataGrid("instance").refresh();
    }
});

//Controlador de gestión de la ProdParametro4
app.controller('GestionProdParametro4Controller', function GestionProdParametro4Controller($scope, $rootScope, $location, SrvComboTabla, SrvListaGenerica, SrvProdParametro4) {

    var Datos_ProdParametro4_StrIdPParametro,
		Datos_ProdParametro4_StrDescripcion,

		Proceso = "Nuevo";

    var ValidarGestionProdParametro4 = "ValidarGestionProdParametro4";
    $("#validacion_ProdParametro4").dxValidationSummary(
	{
	    validationGroup: ValidarGestionProdParametro4
	});

    // Código
    $("#txtProdParametro4_Id").dxTextBox({
        tabIndex: 231011731,
        label: "Código",
        accessKey: "StrIdPParametro4",
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_ProdParametro4_StrIdPParametro = data.value;

            // Validar campo vacío
            if (Datos_ProdParametro4_StrIdPParametro == '' || Datos_ProdParametro4_StrIdPParametro == null || Datos_ProdParametro4_StrIdPParametro.length > 50) {
                $("#txtProdParametro4_Id").dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionProdParametro4,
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
        //        MaestroExiste(AlmacenProdParametro4, "StrIdPParametro", "StrDescripcion", data.component._changedValue);
        //    }
        //}
    }).dxValidator({
        validationGroup: ValidarGestionProdParametro4,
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
    $("#txtProdParametro4_Descripcion").dxTextBox({
        tabIndex: 231011732,
        label: "Descripción",
        accessKey: "ProdParametro4_Descripcion",
        onValueChanged: function (data) {
            Datos_ProdParametro4_StrDescripcion = data.value;

            // Validar campo vacío
            if (Datos_ProdParametro4_StrDescripcion == '' || Datos_ProdParametro4_StrDescripcion == null || Datos_ProdParametro4_StrDescripcion.length > 50) {
                $("#txtProdParametro4_Descripcion").dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionProdParametro4,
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
        validationGroup: ValidarGestionProdParametro4,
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
    $("#BtnGuardarProdParametro4").dxButton({
        tabIndex: 231011733,
        icon: 'save',
        text: "Guardar",
        type: "default",
        validationGroup: ValidarGestionProdParametro4,
        onClick: function (e) {
            // Validar campo vacío
            if (Datos_ProdParametro4_StrIdPParametro == '' || Datos_ProdParametro4_StrIdPParametro == null) {
                $("#txtProdParametro4_Id").dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionProdParametro4,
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
            if (!Datos_ProdParametro4_StrDescripcion) {
                $("#txtProdParametro4_Descripcion").dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionProdParametro4,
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
                GuardarProdParametro4();
            }
        }
    });

    // Guardar ProdParametro4
    function GuardarProdParametro4() {
        //Nuevo
        if (Proceso == "Nuevo") {

            var ObjProdParametro4 = ({
                StrIdPParametro: Datos_ProdParametro4_StrIdPParametro,
                StrDescripcion: Datos_ProdParametro4_StrDescripcion,
            });

            var existe_pp4 = MaestroExiste(AlmacenProdParametro4, "StrIdPParametro", "StrDescripcion", Datos_ProdParametro4_StrIdPParametro);

            if (!existe_pp4) {
                SrvProdParametro4.Guardar(ObjProdParametro4).then(function (data) {
                    data = data.Datos;
                    var NuevaProdParametro4 = [{
                        StrIdPParametro: data.StrIdPParametro,
                        StrDescripcion: data.StrDescripcion,
                    }];

                    CodigoProdParametro4Global = data.StrIdPParametro;
                    $rootScope.cargarProdParametro4(NuevaProdParametro4);
                    FocoRegistro(data.StrIdPParametro);
                    //$("#gridProdParametro4").dxDataGrid("instance").refresh();
                    //$("#gridProdParametro4").dxDataGrid("instance").focus();

                    ProdParametro4IrAConsulta();
                    //LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
                    DevExpress.ui.notify("Registro almacenado con éxito", 'success', 3000);

                }, function (response) {
                    $('#txtStrIdPParametro').focus();
                });
            }
        }

        //Editar
        if (Proceso == "Editar") {

            var ObjProdParametro4 = ({
                StrIdPParametro: Datos_ProdParametro4_StrIdPParametro,
                StrDescripcion: Datos_ProdParametro4_StrDescripcion,
            });

            SrvProdParametro4.Editar(ObjProdParametro4, CodigoProdParametro4Global).then(function (data) {
                data = data.Datos;
                var ProdParametro4Actualizada = {
                    StrIdPParametro: data.StrIdPParametro,
                    StrDescripcion: data.StrDescripcion,
                };

                //Si solo cambio datos de la ProdParametro4, entonces solo hacemos update
                AlmacenProdParametro4.push([{
                    type: "update",
                    key: CodigoProdParametro4Global,
                    data: ProdParametro4Actualizada
                }]);

                CodigoProdParametro4Global = data.StrIdPParametro;
                limpiarProdParametro4();
                FocoRegistro(data.StrIdPParametro);
                //$("#gridProdParametro4").dxDataGrid("instance").refresh();
                //$("#gridProdParametro4").dxDataGrid("instance").focus();
                //LoadSwalBasic('success', 'Notificación', 'Registro actualizado correctamente.', 'btn btn-success', 'Aceptar');
                DevExpress.ui.notify("Registro actualizado con éxito", 'success', 3000);

                ProdParametro4IrAConsulta();
            }, function (response) {
                $('#txtStrIdPParametro').focus();
            });
        }

    }

    function FocoRegistro(registro) {
        setTimeout(function () {
            $("#gridProdParametro4").dxDataGrid({ focusedRowKey: registro });
        }, 500);
    }

    //Nuevo
    $rootScope.nuevaProdParametro4 = function () {
        // Limpiar formulario
        limpiarProdParametro4();

        Proceso = "Nuevo";
        $('input[accesskey="StrIdPParametro4"]').attr('id', 'txtStrIdPParametro4');
        $('#txtStrIdPParametro4').focus();
    }

    //Editar
    $rootScope.editarProdParametro4 = function (data, solo_ver) {

        //Se agrega este proceso para validar si el usuario le dio ver o editar
        if (solo_ver == undefined) {
            solo_ver = false;
        }

        CodigoProdParametro4Global = data.StrIdPParametro;

        Set_ProdParametro4ID(data.StrIdPParametro, solo_ver);
        Set_ProdParametro4Descripcion(data.StrDescripcion, solo_ver);

        Proceso = "Editar";
        $("#txtProdParametro4_Id").dxTextBox({ disabled: true });
        $("#BtnGuardarProdParametro4").dxButton({
            visible: !solo_ver//Se agrega este proceso para validar si el usuario le dio ver o editar
        });
        $('input[accesskey="ProdParametro4_Descripcion"]').attr('id', 'ProdParametro4_Descripcion');
        $('#ProdParametro4_Descripcion').focus();
    }

    // Función para limpiar el formulario de ProdParametro4
    limpiarProdParametro4 = function () {
        Set_ProdParametro4ID('', false);
        Set_ProdParametro4Descripcion('', false);

        Proceso = "Nuevo";
        $('.validation-summary-errors').remove();
        $("#BtnGuardarProdParametro4").dxButton({
            visible: true//Se agrega este proceso para validar si el usuario le dio ver o editar
        });
    }

    $("#BtnCancelarProdParametro4").dxButton({
        tabIndex: 231011734,
        icon: "close",
        text: "Cerrar",
        type: "normal",
        onClick: function (e) {
            ProdParametro4IrAConsulta();
        }
    });

    document.addEventListener('keyup', function (evt) {
        //Validamos tecla F2 para actualizar
        if (evt.key == 'F2' && Editar == "visibility") {
            //Validamos si la clave primaria del maestro esta llena
            if (CodigoProdParametro4Global != undefined && CodigoProdParametro4Global != "") {
                AlmacenProdParametro4.byKey(CodigoProdParametro4Global).done(function (data) {
                    ProdParametro4IrAGestion();
                    $rootScope.editarProdParametro4(data);
                }).fail(function (error) {
                    console.log(error);
                });
            }
        }
    });
});

// Funciones para asignar valores a los campos
function Set_ProdParametro4ID(id_ProdParametro4, deshabilitado) {
    $("#txtProdParametro4_Id").dxTextBox({ value: id_ProdParametro4, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}
function Set_ProdParametro4Descripcion(descripcion, deshabilitado) {
    $("#txtProdParametro4_Descripcion").dxTextBox({ value: descripcion, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

// Mostrar lista de ProdParametro4
function ProdParametro4IrAConsulta() {
    $("#PnlGridProdParametro4").show();
    $("#PnlGestionProdParametro4").hide();
}

// Mostrar formulario de gestión de ProdParametro4
function ProdParametro4IrAGestion() {
    $("#PnlGridProdParametro4").hide();
    $("#PnlGestionProdParametro4").show();
}