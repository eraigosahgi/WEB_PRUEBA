
var ProdParametro1 = [];
var Agregar = false;
var Editar = false;
var Eliminar = false;
var CodigoProdParametro1Global;

ProdParametro1_Storage = [];
AlmacenProdParametro1 = new DevExpress.data.ArrayStore({
    key: "StrIdPParametro1",
    data: ProdParametro1_Storage
});

// Controlador de Consulta de Grid
app.controller('ConsultaProdParametro1Controller', function ConsultaProdParametro1Controller($scope, $rootScope, $location, SrvProdParametro1) {

    Maestro_ProdParametro1_Obtener();

    function Maestro_ProdParametro1_Obtener() {

        SrvProdParametro1.Obtener().then(function (response) {

            Eliminar = response.Eliminar;
            Agregar = response.Ingresar;
            Editar = response.Editar
            AlmacenProdParametro1 = new DevExpress.data.ArrayStore({
                key: "StrIdPParametro1",
                data: response.Datos,
                onPush: function (changes) {
                    $("#gridProdParametro1").dxDataGrid("instance").refresh();
                },
            });

            //Cargar Grid
            $("#gridProdParametro1").dxDataGrid({
                dataSource: {
                    store: AlmacenProdParametro1,
                    reshapeOnPush: true,
                    pushAggregationTimeout: 100,
                },
                "export": {
                    enabled: true,
                    fileName: "ProdParametro1",
                    id: "BtnExportar",
                    allowExportSelectedData: false, texts: { exportAll: "Exportar a Excel" }
                },
                rowAlternationEnabled: true,
                showRowLines: true,
                showColumnLines: true,
                showBorders: true,
                focusedRowEnabled: true,
                key: ["StrIdPParametro1"],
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
                onContentReady: function (e) {
                    $("#gridProdParametro1").dxDataGrid({
                        onToolbarPreparing: function (e) {
                            e.toolbarOptions.items.unshift({

                                location: "after",
                                widget: "dxButton",
                                options: {
                                    icon: "refresh", elementAttr: { title: "Actualizar" },
                                    onClick: function () {
                                        Maestro_ProdParametro1_Obtener();
                                    }
                                }
                            }, {
                                location: "after",
                                widget: "dxButton",
                                visible: Agregar,
                                options: {
                                    icon: "add", elementAttr: { title: "Nuevo" },
                                    onClick: function () {
                                        ProdParametro1IrAGestion();
                                        $rootScope.nuevoProdParametro1();
                                    }
                                }
                            })
                        }
                    });
                },
                onToolbarPreparing: function (e) {
                    var dataGrid = e.component;

                    e.toolbarOptions.items.unshift({

                        location: "after",
                        widget: "dxButton",
                        options: {
                            icon: "refresh", elementAttr: { title: "Actualizar" },
                            onClick: function () {
                                Maestro_ProdParametro1_Obtener();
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
                                ProdParametro1IrAGestion();
                                $rootScope.nuevoProdParametro1();
                            }
                        }
                    })
                },
                onFocusedRowChanged: function (e) {
                    try {
                        CodigoProdParametro1Global = e.row.key;
                    } catch (e) {
                        $("#gridProdParametro1").dxDataGrid("instance").refresh();
                    }
                },
                columns:
                    [
                        {
                            caption: "Gestión",
                            width: 100,
                            showInColumnChooser: false,
                            cellTemplate: function (container, options) {

                                Editar = (Editar == true || Editar == "inline-block") ? "inline-block" : "none";
                                Eliminar = (Eliminar == true || Eliminar == "inline-block") ? "inline-block" : "none";

                                $("<div style='display: flex; justify-content: space-around; flex-wrap: nowrap;'>")
                                            .append(
                                $("<a style='scale: 1.2; text-decoration: none; margin-right:10px; display:inline-block' title='Ver' class='dx-link dx-link-edit dx-icon-info dx-ver-gestion'></a>&nbsp;&nbsp; ").dxButton({
                                    elementAttr: { title: "Ver" },
                                    onClick: function () {
                                        ProdParametro1IrAGestion();
                                        var data = {
                                            StrIdPParametro1: options.data.StrIdPParametro1,
                                            StrDescripcion: options.data.StrDescripcion,
                                        };
                                        $rootScope.editarProdParametro1(data, true);
                                    }
                                }).removeClass("dx-button dx-button-normal dx-widget")
                                    )
                                        .append(
                                        $("<a style='scale: 1.2; text-decoration: none; margin-right:10px; display:" + Editar + " ' title='Editar' class='dx-link dx-link-edit dx-icon-edit' ></a>&nbsp;&nbsp; ").dxButton({
                                            elementAttr: { title: "Editar" },
                                            onClick: function () {
                                                ProdParametro1IrAGestion();
                                                var data =
                                                {
                                                    StrIdPParametro1: options.data.StrIdPParametro1,
                                                    StrDescripcion: options.data.StrDescripcion
                                                };
                                                $rootScope.editarProdParametro1(data);
                                            }
                                        }).removeClass("dx-button dx-button-normal dx-widget")
                                        ).append(
                                        $("<a style='scale: 1.2; text-decoration: none; display:" + Eliminar + "' class='dx-link dx-link-delete dx-icon-trash dx-eliminar-gestion'></a>&nbsp;&nbsp;").dxButton({
                                            elementAttr: { title: "Eliminar" },
                                            onClick: function () {
                                                LoadSwalConfirm('error', 'Eliminar', '¿Desea eliminar el registro ' + options.data.StrIdPParametro1 + '?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.EliminarProdParametro1, options.data.StrIdPParametro1);
                                            }
                                        }).removeClass("dx-button dx-button-normal dx-widget")
                                        ).append($("")).appendTo(container);
                            }
                        },
                        {
                            caption: "Código",
                            dataField: "StrIdPParametro1",
                            dataType: "string",
                            width: "20%",
                        },
                        {
                            caption: "Descripción",
                            dataField: "StrDescripcion",
                            dataType: "string"
                        }
                    ]
            });
        });
    }

    function CargarProdParametro1(data) {
        if (data != "") {
            data.forEach(function (d) {
                Documentos = d;
                AlmacenProdParametro1.push([{ type: "insert", data: Documentos }]);
            });
        }
    }

    $scope.CodigoProdParametro1;
    //Consultar ProdParametro1
    $rootScope.consultarProdParametro1 = function (data) {
        ProdParametro1 = data;
        $rootScope.cargarProdParametro1(ProdParametro1);
        $("#gridProdParametro1").dxDataGrid({
            dataSource: {
                store: AlmacenProdParametro1,
                reshapeOnPush: true
            }
        });
        $("#gridProdParametro1").dxDataGrid("instance").refresh();

    }
    //Eliminar Producto
    $rootScope.EliminarProdParametro1 = function (ProdParametro1) {
        SrvProdParametro1.Eliminar(ProdParametro1).then(function (data) {
            AlmacenProdParametro1.push([{
                type: "remove",
                key: ProdParametro1
            }]);
        });

        DevExpress.ui.notify("Registro eliminado exitosamente.", 'success', 3000);
    }

    //Boton actualizar
    $("#BtnActualizarProducto").dxButton({
        icon: "refresh", elementAttr: { title: "Actualizar" },
        onClick: function (e) {
            Maestro_ProdParametro1_Obtener();
        }
    });

    //Carga los Datos al array
    $rootScope.cargarProdParametro1 = function (data) {
        if (data != "") {
            data.forEach(function (d) {
                ProdParametro1_Storage = d;
                AlmacenProdParametro1.push([{ type: "insert", data: ProdParametro1_Storage }]);
            });
        }
    }
});

// Controlador de gestión del Producto
app.controller('GestionProdParametro1Controller', function GestionProdParametro1Controller($scope, $rootScope, $location, SrvProdParametro1, SrvComboTabla) {

    var Datos_ProdParametro1_Id,
        Datos_ProdParametro1_Descripcion,
		Proceso = "Nuevo";

    var ValidarGestionProdParametro1 = "ValidarGestionProdParametro1";
    $("#validacion_ProdParametro1").dxValidationSummary(
	{
	    validationGroup: ValidarGestionProdParametro1
	});

    // Código
    $("#txtProdParametro1_ID").dxTextBox({
        tabIndex: 123101171,
        label: "Código",
        accessKey: "StrIdPParametro1",
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_ProdParametro1_Id = data.value;

            // Validar campo vacío
            if (Datos_ProdParametro1_Id == '' || Datos_ProdParametro1_Id == null || Datos_ProdParametro1_Id.length > 50) {
                $("#txtProdParametro1_ID").dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionProdParametro1,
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
        //	if (Proceso == "Nuevo") {
        //		MaestroExiste(AlmacenProdParametro1, "StrIdPParametro1", "StrDescripcion", data.component._changedValue);
        //	}
        //}
    }).dxValidator({
        validationGroup: ValidarGestionProdParametro1,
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
    $("#txtProdParametro1_Descripcion").dxTextBox({
        tabIndex: 123101172,
        label: "Descripción",
        accessKey: 'ProdParametro1_StrDescripcion',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_ProdParametro1_Descripcion = data.value;

            // Validar campo vacío
            if (Datos_ProdParametro1_Descripcion == '' || Datos_ProdParametro1_Descripcion == null || Datos_ProdParametro1_Descripcion.length > 50) {
                $("#txtProdParametro1_Descripcion").dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionProdParametro1,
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
        validationGroup: ValidarGestionProdParametro1,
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
    $("#BtnGuardarProdParametro1").dxButton({
        tabIndex: 123101173,
        icon: 'save',
        text: "Guardar",
        type: "default",
        validationGroup: ValidarGestionProdParametro1,
        onClick: function (e) {
            // Validar si el Código está vacío
            if (Datos_ProdParametro1_Id == '' || Datos_ProdParametro1_Id == null) {
                $("#txtProdParametro1_ID").dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionProdParametro1,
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

            // Validar si Descripción está vacía
            if (!Datos_ProdParametro1_Descripcion) {
                $("#txtProdParametro1_Descripcion").dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionProdParametro1,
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
                GuardarProdParametro1();
            }
        }
    });

    // Botón Cancelar
    $("#BtnCancelarProdParametro1").dxButton({
        tabIndex: 123101174,
        icon: "close",
        text: "Cerrar",
        type: "normal",
        onClick: function (e) {
            ProdParametro1IrAConsulta();
        }
    });

    // Guardar Producto
    function GuardarProdParametro1() {
        //Nuevo
        if (Proceso == "Nuevo") {
            var objProdParametro1 = ({
                StrIdPParametro1: Datos_ProdParametro1_Id,
                StrDescripcion: Datos_ProdParametro1_Descripcion,
            });

            var existe_pp1 = MaestroExiste(AlmacenProdParametro1, "StrIdPParametro1", "StrDescripcion", Datos_ProdParametro1_Id);

            if (!existe_pp1) {
                SrvProdParametro1.Guardar(objProdParametro1).then(function (data) {

                    var nuevoProdParametro1 = [{
                        StrIdPParametro1: data.Datos.StrIdPParametro1,
                        StrDescripcion: data.Datos.StrDescripcion,
                    }];

                    CodigoProdParametro1Global = data.Datos.StrIdPParametro1;
                    $rootScope.cargarProdParametro1(nuevoProdParametro1);
                    FocoRegistro(data.Datos.StrIdPParametro1);

                    ProdParametro1IrAConsulta();

                    //LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
                    DevExpress.ui.notify("Registro almacenado con éxito", 'success', 3000);

                }, function (response) {
                    $('#txtStrIdPParametro1').focus();
                });
            }
        }

        //Editar
        if (Proceso == "Editar") {

            var objProdParametro1 = ({
                StrIdPParametro1: Datos_ProdParametro1_Id,
                StrDescripcion: Datos_ProdParametro1_Descripcion,
            });

            SrvProdParametro1.Editar(objProdParametro1, CodigoProdParametro1Global).then(function (data) {
                data = data.Datos;
                var ProdParametro1Actualizado = {
                    StrIdPParametro1: data.StrIdPParametro1,
                    StrDescripcion: data.StrDescripcion,
                };

                //Si solo cambio datos del Producto, entonces solo hacemos update
                AlmacenProdParametro1.push([{
                    type: "update",
                    key: data.StrIdPParametro1,
                    data: ProdParametro1Actualizado
                }]);

                limpiarProdParametro1();
                FocoRegistro(data.StrIdPParametro1);
                //LoadSwalBasic('success', 'Notificación', 'Registro actualizado correctamente.', 'btn btn-success', 'Aceptar');
                DevExpress.ui.notify("Registro actualizado con éxito", 'success', 3000);


                ProdParametro1IrAConsulta();
            }, function (response) {
                $('#txtStrIdPParametro1').focus();
            });
        }
    }

    function FocoRegistro(registro) {
        setTimeout(function () {
            $("#gridProdParametro1").dxDataGrid({ focusedRowKey: registro });
        }, 500);
    }

    //Nuevo
    $rootScope.nuevoProdParametro1 = function () {
        // Limpiar formulario
        limpiarProdParametro1();

        Proceso = "Nuevo";

        $('input[accesskey="StrIdPParametro1"]').attr('id', 'txtStrIdPParametro1');
        $('#txtStrIdPParametro1').focus();

    }

    //Editar
    $rootScope.editarProdParametro1 = function (data, solo_ver) {

        //Se agrega este proceso para validar si el usuario le dio ver o editar
        if (solo_ver == undefined) {
            solo_ver = false;
        }

        CodigoProdParametro1Global = data.StrIdPParametro1;
        Set_ProdParametro1_ID(data.StrIdPParametro1, solo_ver);
        Set_ProdParametro1_Descripcion(data.StrDescripcion, solo_ver);

        Proceso = "Editar";
        $("#txtProdParametro1_ID").dxTextBox({ disabled: true });
        $("#BtnGuardarProdParametro1").dxButton({
            visible: !solo_ver//Se agrega este proceso para validar si el usuario le dio ver o editar
        });

        $('input[accesskey="ProdParametro1_StrDescripcion"]').attr('id', 'ProdParametro1_StrDescripcion');
        $('#ProdParametro1_StrDescripcion').focus();


    }

    // Limpia formulario de gestión
    limpiarProdParametro1 = function () {
        Set_ProdParametro1_ID('', false);
        Set_ProdParametro1_Descripcion('', false);

        Proceso = "Nuevo";
        $('.validation-summary-errors').remove();
        $("#BtnGuardarProdParametro1").dxButton({
            visible: true//Se agrega este proceso para validar si el usuario le dio ver o editar
        });
    }

    document.addEventListener('keyup', function (evt) {
        //Validamos tecla F2 para actualizar
        if (evt.key == 'F2' && Editar == "visibility") {
            //Validamos si la clave primaria del maestro esta llena
            if (CodigoProdParametro1Global != undefined && CodigoProdParametro1Global != "") {
                AlmacenProdParametro1.byKey(CodigoProdParametro1Global).done(function (data) {
                    //abrirModal('modal_ProdParametro1');
                    ProdParametro1IrAGestion();
                    $rootScope.editarProdParametro1(data);
                }).fail(function (error) {
                    console.log(error);
                });
            }
        }
    });
});

// Funciones para asignar valores a los campos
function Set_ProdParametro1_ID(codigo, deshabilitado) {
    $("#txtProdParametro1_ID").dxTextBox({ value: codigo, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}
function Set_ProdParametro1_Descripcion(descripcion, deshabilitado) {
    $("#txtProdParametro1_Descripcion").dxTextBox({ value: descripcion, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

// Mostrar lista de Parámetro1
function ProdParametro1IrAConsulta() {
    $("#PnlGridProdParametro1").show();
    $("#PnlGestionProdParametro1").hide();
}

// Mostrar formulario de gestión de Parámetro1
function ProdParametro1IrAGestion() {
    $("#PnlGridProdParametro1").hide();
    $("#PnlGestionProdParametro1").show();
}