
//DevExpress.localization.locale(navigator.language);

var ProdParametro2 = [];
var Agregar = false;
var Editar = false;
var Eliminar = false;
var CodigoProdParametro2Global;

ProdParametro2_Storage = [];
AlmacenProdParametro2 = new DevExpress.data.ArrayStore({
    key: "StrIdPParametro",
    data: ProdParametro2_Storage
});

app.controller('ConsultaProdParametro2Controller', function ConsultaProdParametro2Controller($scope, $rootScope, $location, SrvProdParametro2) {

    Maestro_ProdParametro2_Obtener();

    function Maestro_ProdParametro2_Obtener() {

        $("#gridProdParametro2").dxDataGrid({});
        ProdParametro2_Storage = [];
        AlmacenProdParametro2 = new DevExpress.data.ArrayStore({
            key: "StrIdPParametro",
            data: ProdParametro2_Storage,
            onPush: function (changes) {
                $("#gridProdParametro2").dxDataGrid("instance").refresh();
            },
        });
        SrvProdParametro2.Obtener().then(function (response) {
            $rootScope.consultarProdParametro2(response);
        });
    }

    $scope.CodigoProdParametro2;
    //Consultar ProdParametro2
    $rootScope.consultarProdParametro2 = function (data) {

        Agregar = data.Ingresar;
        Editar = data.Editar;
        Eliminar = data.Eliminar;

        data = data.Datos;
        ProdParametro2 = data;
        $rootScope.cargarProdParametro2(ProdParametro2);
        $("#gridProdParametro2").dxDataGrid({
            dataSource: {
                store: AlmacenProdParametro2,
                reshapeOnPush: true,
                pushAggregationTimeout: 100,
            },
            "export": {
                enabled: true,
                fileName: "ProdParametro2",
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
                            Maestro_ProdParametro2_Obtener();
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
				            ProdParametro2IrAGestion();
				            $rootScope.nuevaProdParametro2();
				        }
				    }
				})
            },
            onFocusedRowChanged: function (e) {
                try {
                    CodigoProdParametro2Global = e.row.key;
                } catch (e) {
                    $("#gridProdParametro2").dxDataGrid("instance").refresh();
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
                                            ProdParametro2IrAGestion();
                                            var data = {
                                                StrIdPParametro: options.data.StrIdPParametro,
                                                StrDescripcion: options.data.StrDescripcion,
                                            };
                                            $rootScope.editarProdParametro2(data, true);
                                        }
                                    }).removeClass("dx-button dx-button-normal dx-widget")
                            )
						    .append(
							    $("<a style='display: inline-block; scale: 1.2; padding: 0px 10px 0px 0px; text-decoration: none;  margin-right:10px; text-decoration: none; visibility:" + Editar + " '  title='Editar' class='dx-link dx-link-edit dx-icon-edit' ></a>&nbsp;&nbsp; ").dxButton({
							        elementAttr: { title: "Editar" },
							        onClick: function () {
							            ProdParametro2IrAGestion();
							            var data = {
							                StrIdPParametro: options.data.StrIdPParametro,
							                StrDescripcion: options.data.StrDescripcion,
							            };
							            $rootScope.editarProdParametro2(data);
							        }
							    }).removeClass("dx-button dx-button-normal dx-widget")
					    )
					    .append(
							    $("<a style='color:red; scale: 1.2; display: inline-block; text-decoration: none; visibility:" + Eliminar + "' class='dx-link dx-link-delete dx-icon-trash'></a>&nbsp;&nbsp;").dxButton({
							        elementAttr: { title: "Eliminar" },
							        onClick: function () {
							            //Eliminar
							            LoadSwalConfirm('error', 'Proceso', '¿Desea eliminar el registro ' + options.data.StrIdPParametro + '?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.EliminarProdParametro2, options.data.StrIdPParametro);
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

    //Eliminar ProdParametro2
    $rootScope.EliminarProdParametro2 = function (ProdParametro2) {
        SrvProdParametro2.Eliminar(ProdParametro2).then(function (data) {
            AlmacenProdParametro2.push([{
                type: "remove",
                key: ProdParametro2
            }]);

            DevExpress.ui.notify("Registro eliminado con éxito", 'success', 3000);
        });
    }

    // Botón actualizar
    $("#BtnActualizarProdParametro2").dxButton({
        icon: "refresh", elementAttr: { title: "Actualizar" },
        onClick: function (e) {
            Maestro_ProdParametro2_Obtener();
        }
    });

    //Carga los Datos al array
    $rootScope.cargarProdParametro2 = function (data) {
        if (data != "") {
            data.forEach(function (d) {
                ProdParametro2_Storage = d;
                AlmacenProdParametro2.push([{ type: "insert", data: ProdParametro2_Storage }]);
            });
        }
        //$("#gridProdParametro2").dxDataGrid("instance").refresh();
    }
});

//Controlador de gestión de la ProdParametro2
app.controller('GestionProdParametro2Controller', function GestionProdParametro2Controller($scope, $rootScope, $location, SrvComboTabla, SrvListaGenerica, SrvProdParametro2) {

    var Datos_ProdParametro2_StrIdPParametro,
		Datos_ProdParametro2_StrDescripcion,

		Proceso = "Nuevo";

    var ValidarGestionProdParametro2 = "ValidarGestionProdParametro2";
    $("#validacion_ProdParametro2").dxValidationSummary(
	{
	    validationGroup: ValidarGestionProdParametro2
	});

    // Código
    $("#txtProdParametro2_Id").dxTextBox({
        tabIndex: 231011711,
        label: "Código",
        accessKey: "StrIdPParametro2",
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_ProdParametro2_StrIdPParametro = data.value;

            // Validar campo vacío
            if (Datos_ProdParametro2_StrIdPParametro == '' || Datos_ProdParametro2_StrIdPParametro == null || Datos_ProdParametro2_StrIdPParametro.length > 50) {
                $("#txtProdParametro2_Id").dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionProdParametro2,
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
        //        MaestroExiste(AlmacenProdParametro2, "StrIdPParametro", "StrDescripcion", data.component._changedValue);
        //    }
        //}
    }).dxValidator({
        validationGroup: ValidarGestionProdParametro2,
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
    $("#txtProdParametro2_Descripcion").dxTextBox({
        tabIndex: 231011712,
        label: "Descripción",
        accessKey: "ProdParametro2_Descripcion",
        onValueChanged: function (data) {
            Datos_ProdParametro2_StrDescripcion = data.value;

            // Validar campo vacío
            if (Datos_ProdParametro2_StrDescripcion == '' || Datos_ProdParametro2_StrDescripcion == null || Datos_ProdParametro2_StrDescripcion.length > 50) {
                $("#txtProdParametro2_Descripcion").dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionProdParametro2,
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
        validationGroup: ValidarGestionProdParametro2,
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
    $("#BtnGuardarProdParametro2").dxButton({
        tabIndex: 231011713,
        icon: 'save',
        text: "Guardar",
        type: "default",
        validationGroup: ValidarGestionProdParametro2,
        onClick: function (e) {
            // Validar campo vacío
            if (Datos_ProdParametro2_StrIdPParametro == '' || Datos_ProdParametro2_StrIdPParametro == null) {
                $("#txtProdParametro2_Id").dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionProdParametro2,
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
            if (!Datos_ProdParametro2_StrDescripcion) {
                $("#txtProdParametro2_Descripcion").dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionProdParametro2,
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
                GuardarProdParametro2();
            }
        }
    });

    // Guardar ProdParametro2
    function GuardarProdParametro2() {
        //Nuevo
        if (Proceso == "Nuevo") {

            var ObjProdParametro2 = ({
                StrIdPParametro: Datos_ProdParametro2_StrIdPParametro,
                StrDescripcion: Datos_ProdParametro2_StrDescripcion,
            });

            var existe_pp2 = MaestroExiste(AlmacenProdParametro2, "StrIdPParametro", "StrDescripcion", Datos_ProdParametro2_StrIdPParametro);

            if (!existe_pp2) {
                    SrvProdParametro2.Guardar(ObjProdParametro2).then(function (data) {
                    data = data.Datos;
                    var NuevaProdParametro2 = [{
                        StrIdPParametro: data.StrIdPParametro,
                        StrDescripcion: data.StrDescripcion,
                    }];

                    CodigoProdParametro2Global = data.StrIdPParametro;
                    $rootScope.cargarProdParametro2(NuevaProdParametro2);
                    FocoRegistro(data.StrIdPParametro);
                    //$("#gridProdParametro2").dxDataGrid("instance").refresh();
                    //$("#gridProdParametro2").dxDataGrid("instance").focus();

                    ProdParametro2IrAConsulta();
                    //LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
                    DevExpress.ui.notify("Registro almacenado con éxito", 'success', 3000);

                }, function (response) {
                    $('#txtStrIdPParametro').focus();
                });
            }
        }

        //Editar
        if (Proceso == "Editar") {

            var ObjProdParametro2 = ({
                StrIdPParametro: Datos_ProdParametro2_StrIdPParametro,
                StrDescripcion: Datos_ProdParametro2_StrDescripcion,
            });

            SrvProdParametro2.Editar(ObjProdParametro2, CodigoProdParametro2Global).then(function (data) {
                data = data.Datos;
                var ProdParametro2Actualizada = {
                    StrIdPParametro: data.StrIdPParametro,
                    StrDescripcion: data.StrDescripcion,
                };

                //Si solo cambio datos de la ProdParametro2, entonces solo hacemos update
                AlmacenProdParametro2.push([{
                    type: "update",
                    key: CodigoProdParametro2Global,
                    data: ProdParametro2Actualizada
                }]);

                CodigoProdParametro2Global = data.StrIdPParametro;
                limpiarProdParametro2();
                FocoRegistro(data.StrIdPParametro);
                //$("#gridProdParametro2").dxDataGrid("instance").refresh();
                //$("#gridProdParametro2").dxDataGrid("instance").focus();
                //LoadSwalBasic('success', 'Notificación', 'Registro actualizado correctamente.', 'btn btn-success', 'Aceptar');
                DevExpress.ui.notify("Registro actualizado con éxito", 'success', 3000);

                ProdParametro2IrAConsulta();
            }, function (response) {
                $('#txtStrIdPParametro').focus();
            });
        }

    }

    function FocoRegistro(registro) {
        setTimeout(function () {
            $("#gridProdParametro2").dxDataGrid({ focusedRowKey: registro });
        }, 500);
    }

    //Nuevo
    $rootScope.nuevaProdParametro2 = function () {
        // Limpiar formulario
        limpiarProdParametro2();

        Proceso = "Nuevo";

        $('input[accesskey="StrIdPParametro2"]').attr('id', 'txtStrIdPParametro2');
        $('#txtStrIdPParametro2').focus();
    }

    //Editar
    $rootScope.editarProdParametro2 = function (data, solo_ver) {

        //Se agrega este proceso para validar si el usuario le dio ver o editar
        if (solo_ver == undefined) {
            solo_ver = false;
        }

        CodigoProdParametro2Global = data.StrIdPParametro;

        Set_ProdParametro2ID(data.StrIdPParametro, solo_ver);
        Set_ProdParametro2Descripcion(data.StrDescripcion, solo_ver);

        Proceso = "Editar";
        $("#txtProdParametro2_Id").dxTextBox({ disabled: true });
        $("#BtnGuardarProdParametro2").dxButton({
            visible: !solo_ver//Se agrega este proceso para validar si el usuario le dio ver o editar
        });
        $('input[accesskey="ProdParametro2_Descripcion"]').attr('id', 'ProdParametro2_Descripcion');
        $('#ProdParametro2_Descripcion').focus();
    }

    // Función para limpiar el formulario de ProdParametro2
    limpiarProdParametro2 = function () {
        Set_ProdParametro2ID('', false);
        Set_ProdParametro2Descripcion('', false);

        Proceso = "Nuevo";
        $('.validation-summary-errors').remove();
        $("#BtnGuardarProdParametro2").dxButton({
            visible: true//Se agrega este proceso para validar si el usuario le dio ver o editar
        });
    }

    $("#BtnCancelarProdParametro2").dxButton({
        tabIndex: 231011714,
        icon: "close",
        text: "Cerrar",
        type: "normal",
        onClick: function (e) {
            ProdParametro2IrAConsulta();
        }
    });

    document.addEventListener('keyup', function (evt) {
        //Validamos tecla F2 para actualizar
        if (evt.key == 'F2' && Editar == "visibility") {
            //Validamos si la clave primaria del maestro esta llena
            if (CodigoProdParametro2Global != undefined && CodigoProdParametro2Global != "") {
                AlmacenProdParametro2.byKey(CodigoProdParametro2Global).done(function (data) {
                    ProdParametro2IrAGestion();
                    $rootScope.editarProdParametro2(data);
                }).fail(function (error) {
                    console.log(error);
                });
            }
        }
    });
});

// Funciones para asignar valores a los campos
function Set_ProdParametro2ID(id_ProdParametro2, deshabilitado) {
    $("#txtProdParametro2_Id").dxTextBox({ value: id_ProdParametro2, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}
function Set_ProdParametro2Descripcion(descripcion, deshabilitado) {
    $("#txtProdParametro2_Descripcion").dxTextBox({ value: descripcion, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

// Mostrar lista de ProdParametro2
function ProdParametro2IrAConsulta() {
    $("#PnlGridProdParametro2").show();
    $("#PnlGestionProdParametro2").hide();
}

// Mostrar formulario de gestión de ProdParametro2
function ProdParametro2IrAGestion() {
    $("#PnlGridProdParametro2").hide();
    $("#PnlGestionProdParametro2").show();
}