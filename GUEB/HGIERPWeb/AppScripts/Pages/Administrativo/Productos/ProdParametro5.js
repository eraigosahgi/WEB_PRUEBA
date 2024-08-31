
//DevExpress.localization.locale(navigator.language);

var ProdParametro5 = [];
var Agregar = false;
var Editar = false;
var Eliminar = false;
var CodigoProdParametro5Global;

ProdParametro5_Storage = [];
AlmacenProdParametro5 = new DevExpress.data.ArrayStore({
    key: "StrIdPParametro",
    data: ProdParametro5_Storage
});

app.controller('ConsultaProdParametro5Controller', function ConsultaProdParametro5Controller($scope, $rootScope, $location, SrvProdParametro5) {

    Maestro_ProdParametro5_Obtener();

    function Maestro_ProdParametro5_Obtener() {

        $("#gridProdParametro5").dxDataGrid({});
        ProdParametro5_Storage = [];
        AlmacenProdParametro5 = new DevExpress.data.ArrayStore({
            key: "StrIdPParametro",
            data: ProdParametro5_Storage,
            onPush: function (changes) {
                $("#gridProdParametro5").dxDataGrid("instance").refresh();
            },
        });
        SrvProdParametro5.Obtener().then(function (response) {
            $rootScope.consultarProdParametro5(response);
        });
    }

    $scope.CodigoProdParametro5;
    //Consultar ProdParametro5
    $rootScope.consultarProdParametro5 = function (data) {

        Agregar = data.Ingresar;
        Editar = data.Editar;
        Eliminar = data.Eliminar;

        data = data.Datos;
        ProdParametro5 = data;
        $rootScope.cargarProdParametro5(ProdParametro5);
        $("#gridProdParametro5").dxDataGrid({
            dataSource: {
                store: AlmacenProdParametro5,
                reshapeOnPush: true,
                pushAggregationTimeout: 100,
            },
            "export": {
                enabled: true,
                fileName: "ProdParametro5",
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
                            Maestro_ProdParametro5_Obtener();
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
				            ProdParametro5IrAGestion();
				            $rootScope.nuevaProdParametro5();
				        }
				    }
				})
            },
            onFocusedRowChanged: function (e) {
                try {
                    CodigoProdParametro5Global = e.row.key;
                } catch (e) {
                    $("#gridProdParametro5").dxDataGrid("instance").refresh();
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
                                            ProdParametro5IrAGestion();
                                            var data = {
                                                StrIdPParametro: options.data.StrIdPParametro,
                                                StrDescripcion: options.data.StrDescripcion,
                                            };
                                            $rootScope.editarProdParametro5(data, true);
                                        }
                                    }).removeClass("dx-button dx-button-normal dx-widget")
                            )
						    .append(
							    $("<a style='display: inline-block; scale: 1.2; padding: 0px 10px 0px 0px; text-decoration: none;  margin-right:10px; text-decoration: none; visibility:" + Editar + " '  title='Editar' class='dx-link dx-link-edit dx-icon-edit' ></a>&nbsp;&nbsp; ").dxButton({
							        elementAttr: { title: "Editar" },
							        onClick: function () {
							            ProdParametro5IrAGestion();
							            var data = {
							                StrIdPParametro: options.data.StrIdPParametro,
							                StrDescripcion: options.data.StrDescripcion,
							            };
							            $rootScope.editarProdParametro5(data);
							        }
							    }).removeClass("dx-button dx-button-normal dx-widget")
					    )
					    .append(
							    $("<a style='color:red; scale: 1.2; display: inline-block; text-decoration: none; visibility:" + Eliminar + "' class='dx-link dx-link-delete dx-icon-trash'></a>&nbsp;&nbsp;").dxButton({
							        elementAttr: { title: "Eliminar" },
							        onClick: function () {
							            //Eliminar
							            LoadSwalConfirm('error', 'Proceso', '¿Desea eliminar el registro ' + options.data.StrIdPParametro + '?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.EliminarProdParametro5, options.data.StrIdPParametro);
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

    //Eliminar ProdParametro5
    $rootScope.EliminarProdParametro5 = function (ProdParametro5) {
        SrvProdParametro5.Eliminar(ProdParametro5).then(function (data) {
            AlmacenProdParametro5.push([{
                type: "remove",
                key: ProdParametro5
            }]);

            DevExpress.ui.notify("Registro eliminado con éxito", 'success', 3000);
        });
    }

    // Botón actualizar
    $("#BtnActualizarProdParametro5").dxButton({
        icon: "refresh", elementAttr: { title: "Actualizar" },
        onClick: function (e) {
            Maestro_ProdParametro5_Obtener();
        }
    });

    //Carga los Datos al array
    $rootScope.cargarProdParametro5 = function (data) {
        if (data != "") {
            data.forEach(function (d) {
                ProdParametro5_Storage = d;
                AlmacenProdParametro5.push([{ type: "insert", data: ProdParametro5_Storage }]);
            });
        }
        //$("#gridProdParametro5").dxDataGrid("instance").refresh();
    }
});

//Controlador de gestión de la ProdParametro5
app.controller('GestionProdParametro5Controller', function GestionProdParametro5Controller($scope, $rootScope, $location, SrvComboTabla, SrvListaGenerica, SrvProdParametro5) {

    var Datos_ProdParametro5_StrIdPParametro,
		Datos_ProdParametro5_StrDescripcion,

		Proceso = "Nuevo";

    var ValidarGestionProdParametro5 = "ValidarGestionProdParametro5";
    $("#validacion_ProdParametro5").dxValidationSummary(
	{
	    validationGroup: ValidarGestionProdParametro5
	});

    // Código
    $("#txtProdParametro5_Id").dxTextBox({
        tabIndex: 231011741,
        label: "Código",
        accessKey: "StrIdPParametro5",
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_ProdParametro5_StrIdPParametro = data.value;

            // Validar campo vacío
            if (Datos_ProdParametro5_StrIdPParametro == '' || Datos_ProdParametro5_StrIdPParametro == null || Datos_ProdParametro5_StrIdPParametro.length > 50) {
                $("#txtProdParametro5_Id").dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionProdParametro5,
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
        //        MaestroExiste(AlmacenProdParametro5, "StrIdPParametro", "StrDescripcion", data.component._changedValue);
        //    }
        //}
    }).dxValidator({
        validationGroup: ValidarGestionProdParametro5,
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
    $("#txtProdParametro5_Descripcion").dxTextBox({
        tabIndex: 231011742,
        label: "Descripción",
        accessKey: "ProdParametro5_Descripcion",
        onValueChanged: function (data) {
            Datos_ProdParametro5_StrDescripcion = data.value;

            // Validar campo vacío
            if (Datos_ProdParametro5_StrDescripcion == '' || Datos_ProdParametro5_StrDescripcion == null || Datos_ProdParametro5_StrDescripcion.length > 50) {
                $("#txtProdParametro5_Descripcion").dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionProdParametro5,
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
        validationGroup: ValidarGestionProdParametro5,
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
    $("#BtnGuardarProdParametro5").dxButton({
        tabIndex: 231011743,
        icon: 'save',
        text: "Guardar",
        type: "default",
        validationGroup: ValidarGestionProdParametro5,
        onClick: function (e) {
            // Validar campo vacío
            if (Datos_ProdParametro5_StrIdPParametro == '' || Datos_ProdParametro5_StrIdPParametro == null) {
                $("#txtProdParametro5_Id").dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionProdParametro5,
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
            if (!Datos_ProdParametro5_StrDescripcion) {
                $("#txtProdParametro5_Descripcion").dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionProdParametro5,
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
                GuardarProdParametro5();
            }
        }
    });

    // Guardar ProdParametro5
    function GuardarProdParametro5() {
        //Nuevo
        if (Proceso == "Nuevo") {

            var ObjProdParametro5 = ({
                StrIdPParametro: Datos_ProdParametro5_StrIdPParametro,
                StrDescripcion: Datos_ProdParametro5_StrDescripcion,
            });

            var existe_pp5 = MaestroExiste(AlmacenProdParametro5, "StrIdPParametro", "StrDescripcion", Datos_ProdParametro5_StrIdPParametro);

            if (!existe_pp5) {
                SrvProdParametro5.Guardar(ObjProdParametro5).then(function (data) {
                    data = data.Datos;
                    var NuevaProdParametro5 = [{
                        StrIdPParametro: data.StrIdPParametro,
                        StrDescripcion: data.StrDescripcion,
                    }];

                    CodigoProdParametro5Global = data.StrIdPParametro;
                    $rootScope.cargarProdParametro5(NuevaProdParametro5);
                    FocoRegistro(data.StrIdPParametro);
                    //$("#gridProdParametro5").dxDataGrid("instance").refresh();
                    //$("#gridProdParametro5").dxDataGrid("instance").focus();

                    ProdParametro5IrAConsulta();
                    //LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
                    DevExpress.ui.notify("Registro almacenado con éxito", 'success', 3000);

                }, function (response) {
                    $('#txtStrIdPParametro').focus();
                });
            }
        }

        //Editar
        if (Proceso == "Editar") {

            var ObjProdParametro5 = ({
                StrIdPParametro: Datos_ProdParametro5_StrIdPParametro,
                StrDescripcion: Datos_ProdParametro5_StrDescripcion,
            });

            SrvProdParametro5.Editar(ObjProdParametro5, CodigoProdParametro5Global).then(function (data) {
                data = data.Datos;
                var ProdParametro5Actualizada = {
                    StrIdPParametro: data.StrIdPParametro,
                    StrDescripcion: data.StrDescripcion,
                };

                //Si solo cambio datos de la ProdParametro5, entonces solo hacemos update
                AlmacenProdParametro5.push([{
                    type: "update",
                    key: CodigoProdParametro5Global,
                    data: ProdParametro5Actualizada
                }]);

                CodigoProdParametro5Global = data.StrIdPParametro;
                limpiarProdParametro5();
                FocoRegistro(data.StrIdPParametro);
                //$("#gridProdParametro5").dxDataGrid("instance").refresh();
                //$("#gridProdParametro5").dxDataGrid("instance").focus();
                //LoadSwalBasic('success', 'Notificación', 'Registro actualizado correctamente.', 'btn btn-success', 'Aceptar');
                DevExpress.ui.notify("Registro actualizado con éxito", 'success', 3000);

                ProdParametro5IrAConsulta();
            }, function (response) {
                $('#txtStrIdPParametro').focus();
            });
        }

    }

    function FocoRegistro(registro) {
        setTimeout(function () {
            $("#gridProdParametro5").dxDataGrid({ focusedRowKey: registro });
        }, 500);
    }

    //Nuevo
    $rootScope.nuevaProdParametro5 = function () {
        // Limpiar formulario
        limpiarProdParametro5();

        Proceso = "Nuevo";
        $('input[accesskey="StrIdPParametro5"]').attr('id', 'txtStrIdPParametro5');
        $('#txtStrIdPParametro5').focus();

    }

    //Editar
    $rootScope.editarProdParametro5 = function (data, solo_ver) {

        //Se agrega este proceso para validar si el usuario le dio ver o editar
        if (solo_ver == undefined) {
            solo_ver = false;
        }

        CodigoProdParametro5Global = data.StrIdPParametro;

        Set_ProdParametro5ID(data.StrIdPParametro, solo_ver);
        Set_ProdParametro5Descripcion(data.StrDescripcion, solo_ver);

        Proceso = "Editar";
        $("#txtProdParametro5_Id").dxTextBox({ disabled: true });
        $("#BtnGuardarProdParametro5").dxButton({
            visible: !solo_ver//Se agrega este proceso para validar si el usuario le dio ver o editar
        });
        $('input[accesskey="ProdParametro5_Descripcion"]').attr('id', 'ProdParametro5_Descripcion');
        $('#ProdParametro5_Descripcion').focus();
    }

    // Función para limpiar el formulario de ProdParametro5
    limpiarProdParametro5 = function () {
        Set_ProdParametro5ID('', false);
        Set_ProdParametro5Descripcion('', false);

        Proceso = "Nuevo";
        $('.validation-summary-errors').remove();
        $("#BtnGuardarProdParametro5").dxButton({
            visible: true//Se agrega este proceso para validar si el usuario le dio ver o editar
        });
    }

    $("#BtnCancelarProdParametro5").dxButton({
        tabIndex: 231011744,
        icon: "close",
        text: "Cerrar",
        type: "normal",
        onClick: function (e) {
            ProdParametro5IrAConsulta();
        }
    });

    document.addEventListener('keyup', function (evt) {
        //Validamos tecla F2 para actualizar
        if (evt.key == 'F2' && Editar == "visibility") {
            //Validamos si la clave primaria del maestro esta llena
            if (CodigoProdParametro5Global != undefined && CodigoProdParametro5Global != "") {
                AlmacenProdParametro5.byKey(CodigoProdParametro5Global).done(function (data) {
                    ProdParametro5IrAGestion();
                    $rootScope.editarProdParametro5(data);
                }).fail(function (error) {
                    console.log(error);
                });
            }
        }
    });
});

// Funciones para asignar valores a los campos
function Set_ProdParametro5ID(id_ProdParametro5, deshabilitado) {
    $("#txtProdParametro5_Id").dxTextBox({ value: id_ProdParametro5, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}
function Set_ProdParametro5Descripcion(descripcion, deshabilitado) {
    $("#txtProdParametro5_Descripcion").dxTextBox({ value: descripcion, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

// Mostrar lista de ProdParametro5
function ProdParametro5IrAConsulta() {
    $("#PnlGridProdParametro5").show();
    $("#PnlGestionProdParametro5").hide();
}

// Mostrar formulario de gestión de ProdParametro5
function ProdParametro5IrAGestion() {
    $("#PnlGridProdParametro5").hide();
    $("#PnlGestionProdParametro5").show();
}