Bodegas_Storage = [];
AlmacenBodegas = new DevExpress.data.ArrayStore({
    key: "IntIdBodega",

    data: Bodegas_Storage
});
//Cotrolador de Consulta de Grid
app.controller('ConsultaBodegasController', function ConsultaBodegasController($scope, $rootScope, $location, SrvBodegas, SrvDatosFijos, SrvComboTabla) {

    Maestro_Bodegas_Obtener();

    function Maestro_Bodegas_Obtener() {
        Bodegas_Storage = [];
        $("#gridBodegas").dxDataGrid({});
        AlmacenBodegas = new DevExpress.data.ArrayStore({
            key: "IntIdBodega",
            data: Bodegas_Storage,
            onPush: function (changes) {
                $("#gridBodegas").dxDataGrid("instance").refresh();
            },
        });
        SrvBodegas.Obtener().then(function (response) {
            $rootScope.consultarBodegas(response);
        });
    }
    $scope.CodigoBodega;
    //Consultar Bodegas
    $rootScope.consultarBodegas = function (data) {

        Agregar = data.Ingresar;
        Editar = data.Editar;
        Eliminar = data.Eliminar;

        data = data.Datos;
        Bodegas = data;
        $rootScope.cargarBodegas(Bodegas);
        $("#gridBodegas").dxDataGrid({
            dataSource: {
                store: AlmacenBodegas,
                reshapeOnPush: true,
                pushAggregationTimeout: 100,
            },
            "export": {
                enabled: true,
                fileName: "Bodegas",
                id: "BtnExportar",
                allowExportSelectedData: false, texts: { exportAll: "Exportar a Excel" }
            },
            rowAlternationEnabled: true,
            showRowLines: true,
            showColumnLines: true,
            showBorders: true,
            focusedRowEnabled: true,
            key: ["IntIdBodega"],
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
            },
            onToolbarPreparing: function (e) {
                var dataGrid = e.component;

                e.toolbarOptions.items.unshift({
                    location: "after",
                    widget: "dxButton",
                    options: {
                        icon: "refresh", elementAttr: { title: "Actualizar" },
                        onClick: function () {
                            Maestro_Bodegas_Obtener();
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
                                BodegaIrAGestion();
                                $rootScope.nuevaBodega();
                            }
                        }
                    })
            },
            onFocusedRowChanged: function (e) {
                try {
                    CodigoBodegaGlobal = e.row.key;
                } catch (e) {
                    $("#gridBodegas").dxDataGrid("instance").refresh();
                }
            },
            columns: [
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
                                        BodegaIrAGestion();
                                        var data = {
                                            IntIdBodega: options.data.IntIdBodega,
                                            StrBodega: options.data.StrBodega,
                                            StrDireccion: options.data.StrDireccion,
                                            StrTelefono: options.data.StrTelefono,
                                            StrResponsable: options.data.StrResponsable,
                                            IntListaPrecio: options.data.IntListaPrecio,
                                            IntEstado: options.data.IntEstado
                                        };
                                        $rootScope.editarBodega(data, true);
                                    }
                                }).removeClass("dx-button dx-button-normal dx-widget")
                            )
                            .append(
                                $("<a style='scale: 1.2; text-decoration: none; margin-right:10px; display:" + Editar + " ' title='Editar' class='dx-link dx-link-edit dx-icon-edit' ></a>&nbsp;&nbsp; ").dxButton({
                                    elementAttr: { title: "Editar" },
                                    onClick: function () {
                                        BodegaIrAGestion();
                                        $rootScope.editarBodega(options.data);
                                    }
                                }).removeClass("dx-button dx-button-normal dx-widget")
                            )
                            .append(
                                $("<a style='scale: 1.2; text-decoration: none; display:" + Eliminar + "' class='dx-link dx-link-delete dx-icon-trash dx-eliminar-gestion'></a>&nbsp;&nbsp;").dxButton({
                                    elementAttr: { title: "Eliminar" },
                                    onClick: function () {
                                        //Eliminar
                                        LoadSwalConfirm('error', 'Proceso', '¿Desea eliminar el registro ' + options.data.IntIdBodega + '?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.EliminarBodega, options.data.IntIdBodega);
                                    }
                                }).removeClass("dx-button dx-button-normal dx-widget")
                            ).append($("")).appendTo(container);
                    }
                },
                {
                    caption: "Bodega",
                    dataField: "IntIdBodega",
                    dataType: "string",
                }, {

                    caption: "Descripción",
                    dataField: "StrBodega",
                    dataType: "string",

                }, {
                    caption: "Lista Precios",
                    dataField: "IntListaPrecio",
                    dataType: "number",
                    lookup: {
                        dataSource: listaPreciosB,
                        valueExpr: 'ID',
                        displayExpr: 'ID'
                    }
                }, {
                    caption: "Estado",
                    dataField: "IntEstado",
                    dataType: "int",
                    lookup: {
                        dataSource: datos_IntEstado,
                        valueExpr: "Codigo",
                        displayExpr: "Descripcion"
                    }
                }]
        });
        $("#gridBodegas").dxDataGrid("instance").refresh();

    }
    //Eliminar Bodega
    $rootScope.EliminarBodega = function (Bodega) {
        SrvBodegas.Eliminar(Bodega).then(function (data) {
            AlmacenBodegas.push([{
                type: "remove",
                key: Bodega
            }]);
            DevExpress.ui.notify("Registro eliminado con éxito", 'success', 3000);
        });
    }
    //Boton actualizar
    $("#BtnActualizarBodega").dxButton({
        icon: "refresh", elementAttr: { title: "Actualizar" },
        onClick: function (e) {
            Maestro_Bodegas_Obtener();
        }
    });
    //Carga los Datos al array
    $rootScope.cargarBodegas = function (data) {
        if (data != "") {
            data.forEach(function (d) {
                Bodegas_Storage = d;
                AlmacenBodegas.push([{ type: "insert", data: Bodegas_Storage }]);
            });
        }
    }

});


//Controlador de gestión de la Bodega
app.controller('GestionBodegasController', function GestionBodegasController($scope, $rootScope, $location, SrvBodegas, SrvDatosFijos, SrvComboTabla) {

    var Datos_Bodega_IntIdBodega = 0,
        Datos_Bodega_StrBodega = "",
        Datos_Bodega_StrDireccion = "",
        Datos_Bodega_StrTelefono = "",
        Datos_Bodega_StrResponsable = "",
        Datos_Bodega_IntEstado = 0,
        Datos_Bodega_IntListaPrecio = 0,
        Datos_Bodega_StrTercero = "",
        Datos_Bodega_IntVisibleEnConsulta = 0;


    var ValidarGestionBodegas = "ValidarGestionBodegas";
    $("#summary_Bodegas").dxValidationSummary({ validationGroup: ValidarGestionBodegas });

    $("#txtIdBodega").dxTextBox({
        tabIndex: 23101310,
        label: "Código",
        accessKey: "IntIdBodega",
        onValueChanged: function (data) {
            Datos_Bodega_IntIdBodega = data.value;
            $('#txtIdBodega').dxTextBox({}).dxValidator({
                validationGroup: ValidarGestionBodegas,
                validationRules: [
                    {
                        type: 'required',
                        message: 'Código requerido.'
                    }, {
                        type: 'stringLength',
                        max: 50,
                        min: 1,
                        message: "Código no puede ser mayor a 50 caracteres."
                    }, {
                        type: "pattern",
                        pattern: "^[a-zA-Z0-9]+$",
                        message: "Código no permite caracteres especiales."
                    }]
            });
        },
    }).dxValidator({
        validationGroup: ValidarGestionBodegas,
        validationRules: [
            {
                type: "required",
                message: "Código requerido."
            }, {
                type: "stringLength",
                max: 50,
                min: 1,
                message: "Código no puede ser mayor a 50 caracteres."
            }, {
                type: "pattern",
                pattern: "^[a-zA-Z0-9]+$",
                message: "Código no permite caracteres especiales."
            }]
    });

    $("#txtBodega_Descripcion").dxTextBox({
        tabIndex: 23101311,
        label: "Descripción",
        name: "controlDescripcion",
        onValueChanged: function (data) {
            Datos_Bodega_StrBodega = data.value;
            $('#txtBodega_Descripcion').dxTextBox({}).dxValidator({
                validationGroup: ValidarGestionBodegas,
                validationRules: [
                    {
                        type: 'required',
                        message: 'Descripción requerida.'
                    }, {
                        type: 'stringLength',
                        max: 50,
                        min: 1,
                        message: 'Descripción no puede ser mayor a 50 caracteres.'
                    }]
            });
        }
    }).dxValidator({
        validationGroup: ValidarGestionBodegas,
        validationRules: [
            {
                type: 'required',
                message: 'Descripción requerida.'
            }, {
                type: 'stringLength',
                max: 50,
                min: 1,
                message: 'Descripción no puede ser mayor a 50 caracteres.'
            }]
    });

    $("#txtBodega_Direccion").dxTextBox({
        tabIndex: 23101312,
        label: "Dirección",
        name: "Dirección",
        onValueChanged: function (data) {
            Datos_Bodega_StrDireccion = data.value;
        }
    }).dxValidator({
        validationGroup: ValidarGestionBodegas,
        validationRules: [{
            type: "stringLength",
            max: 50,
            min: 0,
            message: "Dirección no puede ser mayor a 50 caracteres."
        }]
    });

    $("#txtBodega_Telefono").dxTextBox({
        tabIndex: 23101313,
        label: "Teléfono",
        name: "Teléfono",
        onValueChanged: function (data) {
            Datos_Bodega_StrTelefono = data.value;
        }
    }).dxValidator({
        validationGroup: ValidarGestionBodegas,
        validationRules: [{
            type: "stringLength",
            max: 50,
            min: 0,
            message: "Teléfono no puede ser mayor a 50 caracteres."
        }]
    });

    $("#txtBodega_Responsable").dxTextBox({
        tabIndex: 23101314,
        label: "Responsable",
        name: "Responsable",
        onValueChanged: function (data) {
            Datos_Bodega_StrResponsable = data.value;
        }
    }).dxValidator({
        validationGroup: ValidarGestionBodegas,
        validationRules: [{
            type: "stringLength",
            max: 50,
            min: 0,
            message: "Responsable no puede ser mayor a 50 caracteres."
        }]
    });

    CargarListaLookup("", "txtBodega_ListaPrecios", "", "ID", "Descripcion");
    $('#txtBodega_ListaPrecios').dxLookup({
        dropDownOptions: {
            showTitle: false,
        },
        items: listaPreciosB,
        placeholder: '[Vacío]',
        valueExpr: 'ID',
        displayExpr: 'Descripcion',
        tabIndex: 23101315,
        label: "Lista de Precios",
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Bodega_IntListaPrecio = data.value;
        },
        onClosed: function (data) {
            setTimeout(function () { $('#txtBodega_Estado').focus(); }, 100);
        },
    }).dxValidator({
        validationGroup: ValidarGestionBodegas
    });


    $("#txtBodega_Estado").dxRadioGroup({
        tabIndex: 23101316,
        items: datos_IntEstado,
        layout: "vertical",
        displayExpr: "Descripcion",
        valueExpr: "Codigo",
        onValueChanged: function (data) {
            Datos_Bodega_IntEstado = data.value;
        },
        onContentReady: function (e) {
            $('#txtBodega_Estado').keydown(function (data) {
                if (data.keyCode == 13 || data.keyCode == 113) {
                    $("#txtBodega_Estado").focus();
                }
            });
        }
    });

    $("#txtBodega_VisibleConsulta").dxCheckBox({
        tabIndex: 23101317,
        text: "Visible en consulta",
        onValueChanged: function (data) {
            Datos_Bodega_IntVisibleEnConsulta = (data.value == true) ? 1 : 0;
        },
        onContentReady: function (e) {
            $('#txtBodega_VisibleConsulta').keydown(function (data) {
                if (data.keyCode == 13 || data.keyCode == 113) {
                    $("#BtnActualizarBodega").focus();
                }
            });
        }
    });

    //Botón guardar
    $("#BtnActualizarBodega").dxButton({
        tabIndex: 23101318,
        icon: 'save',
        text: "Guardar",
        type: "default",
        validationGroup: ValidarGestionBodegas,
        onClick: function (e) {

            $('#txtIdBodega').dxTextBox({}).dxValidator({
                validationGroup: ValidarGestionBodegas,
                validationRules: [
                    {
                        type: 'required',
                        message: 'Código requerido.'
                    }, {
                        type: 'stringLength',
                        max: 50,
                        min: 1,
                        message: "Código no puede ser mayor a 50 caracteres."
                    }, {
                        type: "pattern",
                        pattern: "^[a-zA-Z0-9]+$",
                        message: "Código no permite caracteres especiales."
                    }]
            });

            $('#txtBodega_Descripcion').dxTextBox({}).dxValidator({
                validationGroup: ValidarGestionBodegas,
                validationRules: [
                    {
                        type: 'required',
                        message: 'Descripción requerida.'
                    }, {
                        type: 'stringLength',
                        max: 50,
                        min: 1,
                        message: 'Descripción no puede ser mayor a 50 caracteres.'
                    }]
            });

            var result = e.validationGroup.validate();
            if (result.isValid) {
                GuardarBodega();
            }
        }
    });

    $("#BtnCancelarBodega").dxButton({
        tabIndex: 23101319,
        icon: "close",
        text: "Cerrar",
        type: "normal",
        onClick: function (e) {
            BodegasIrAConsulta();
        }
    });

    //Guardar Bodega
    function GuardarBodega() {
        //Nuevo
        if (Proceso == "Nuevo") {
            var ObjBodegas = ({
                IntIdBodega: Datos_Bodega_IntIdBodega,
                StrBodega: Datos_Bodega_StrBodega,
                StrResponsable: Datos_Bodega_StrResponsable,
                StrDireccion: Datos_Bodega_StrDireccion,
                StrTelefono: Datos_Bodega_StrTelefono,
                IntEstado: Datos_Bodega_IntEstado,
                IntListaPrecio: Datos_Bodega_IntListaPrecio,
                IntVisibleEnConsulta: Datos_Bodega_IntVisibleEnConsulta
            });

            var existe_bodega = MaestroExiste(AlmacenBodegas, "IntIdBodega", "StrBodega", Datos_Bodega_IntIdBodega);

            if (!existe_bodega) {
                SrvBodegas.Guardar(ObjBodegas).then(function (data) {
                    data = data.Datos;
                    var NuevaBodega = [{
                        IntIdBodega: data.IntIdBodega,
                        StrBodega: data.StrBodega,
                        StrResponsable: data.StrResponsable,
                        StrDireccion: data.StrDireccion,
                        StrTelefono: data.StrTelefono,
                        IntEstado: data.IntEstado,
                        IntListaPrecio: data.IntListaPrecio,
                        IntVisibleEnConsulta: data.IntVisibleEnConsulta
                    }];
                    CodigoBodegaGlobal = data.IntIdBodega;
                    $rootScope.cargarBodegas(NuevaBodega);
                    FocoRegistro(data.IntIdBodega);

                    BodegasIrAConsulta();
                    //LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
                    DevExpress.ui.notify("Registro almacenado con éxito", 'success', 3000);

                }, function (response) {
                    $('#txtIdBodega').focus();
                });
            }
        }
        //Editar
        if (Proceso == "Editar") {

            var ObjBodegas = ({
                IntIdBodega: Datos_Bodega_IntIdBodega,
                StrBodega: Datos_Bodega_StrBodega,
                StrResponsable: Datos_Bodega_StrResponsable,
                StrDireccion: Datos_Bodega_StrDireccion,
                StrTelefono: Datos_Bodega_StrTelefono,
                IntEstado: Datos_Bodega_IntEstado,
                IntListaPrecio: Datos_Bodega_IntListaPrecio,
                IntVisibleEnConsulta: Datos_Bodega_IntVisibleEnConsulta

            });

            SrvBodegas.Editar(ObjBodegas, CodigoBodegaGlobal).then(function (data) {
                data = data.Datos;
                var BodegaActualizada = {
                    IntIdBodega: Datos_Bodega_IntIdBodega,
                    StrBodega: Datos_Bodega_StrBodega,
                    StrResponsable: Datos_Bodega_StrResponsable,
                    StrDireccion: Datos_Bodega_StrDireccion,
                    StrTelefono: Datos_Bodega_StrTelefono,
                    IntEstado: Datos_Bodega_IntEstado,
                    IntListaPrecio: Datos_Bodega_IntListaPrecio,
                    IntVisibleEnConsulta: Datos_Bodega_IntVisibleEnConsulta
                };

                //Si solo cambio datos de la Bodega, entonces solo hacemos update
                AlmacenBodegas.push([{
                    type: "update",
                    key: CodigoBodegaGlobal,
                    data: BodegaActualizada
                }]);

                CodigoBodegaGlobal = data.IntIdBodega;
                limpiarBodega();
                FocoRegistro(data.IntIdBodega);

                BodegasIrAConsulta();
                //LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
                DevExpress.ui.notify("Registro actualizado con éxito", 'success', 3000);

            }, function (response) {
                $('#txtBodega_Descripcion').focus();
            });
        }

    }

    function FocoRegistro(registro) {
        setTimeout(function () {
            $("#gridBodegas").dxDataGrid({ focusedRowKey: registro });
        }, 500);
    }

    //Nuevo
    $rootScope.nuevaBodega = function () {
        limpiarBodega();
        Proceso = "Nuevo";
        $('input[accesskey="IntIdBodega"]').attr('id', 'txtIdBodegafocus');
        setTimeout(function () {
            $('#txtIdBodegafocus').focus();
        }, 500);
    }

    //Editar
    $rootScope.editarBodega = function (data, solo_ver) {

        //Se agrega este proceso para validar si el usuario le dio ver o editar
        if (solo_ver == undefined) {
            solo_ver = false;
        }

        CodigoBodegaGlobal = data.IntIdBodega;
        Set_Bodegas_IntIdTipoTercero(data.IntIdBodega, solo_ver);
        Set_Bodegas_StrBodega(data.StrBodega, solo_ver);
        $("#txtBodega_Direccion").dxTextBox({ value: data.StrDireccion, disabled: solo_ver });
        $("#txtBodega_Telefono").dxTextBox({ value: data.StrTelefono, disabled: solo_ver });
        $("#txtBodega_Responsable").dxTextBox({ value: data.StrResponsable, disabled: solo_ver });
        $("#txtBodega_ListaPrecios").dxLookup({ value: data.IntListaPrecio, disabled: solo_ver });
        $("#txtBodega_VisibleConsulta").dxCheckBox({ value: data.IntVisibleEnConsulta, disabled: solo_ver });

        try {
            $("#txtBodega_Estado").dxRadioGroup({ value: datos_IntEstado[SeleccionarItem(datos_IntEstado, data.IntEstado)].Codigo, disabled: solo_ver });
        } catch (e) {

        }

        Proceso = "Editar";
        $("#txtIdBodega").dxTextBox({ disabled: true });
        $("#BtnActualizarBodega").dxButton({
            visible: !solo_ver//Se agrega este proceso para validar si el usuario le dio ver o editar
        });
        //Deshabilitamos el control de cógido
        $("#txtIdBodega").dxTextBox({ disabled: true });
        setTimeout(function () {
            //Enviamos el foco a la descripción del registro
            $('input[name="controlDescripcion"]').focus();
        }, 500);
    }

    limpiarBodega = function () {
        Set_Bodegas_IntIdTipoTercero('', false);
        Set_Bodegas_StrBodega('', false);
        $("#txtBodega_Direccion").dxTextBox({ value: "", disabled: false });
        $("#txtBodega_Telefono").dxTextBox({ value: "", disabled: false });
        $("#txtBodega_Responsable").dxTextBox({ value: "", disabled: false });
        $("#txtBodega_ListaPrecios").dxLookup({ value: "", disabled: false });
        $("#txtBodega_Estado").dxRadioGroup({ value: "", disabled: false });
        $("#txtBodega_VisibleConsulta").dxCheckBox({ value: false, disabled: false });


        Proceso = "Nuevo";
        $('.validation-summary-errors').remove();
        $("#BtnActualizarBodega").dxButton({
            visible: true//Se agrega este proceso para validar si el usuario le dio ver o editar
        });
    }

    document.addEventListener('keyup', function (evt) {
        //Validamos tecla F2 para actualizar
        if (evt.key == 'F2' && Editar == "visibility") {
            //Validamos si la clave primaria del maestro esta llena
            if (CodigoBodegaGlobal != undefined && CodigoBodegaGlobal != "") {
                AlmacenBodegas.byKey(CodigoBodegaGlobal)
                    .done(function (data) {
                        BodegaIrAGestion();
                        $rootScope.editarBodega(data);
                    }).fail(function (error) {
                        console.log(error);
                    });
            }
        }
    });

});

//Gestionar consulta y edición
var datos_IntEstado = [
    { Codigo: 0, Descripcion: 'Normal', },
    { Codigo: 1, Descripcion: 'Cerrada', },
    { Codigo: 2, Descripcion: 'Inactiva', },
];


const listaPreciosB = [{
    ID: 0,
    Descripcion: 'Ninguno',
}, {
    ID: 1,
    Descripcion: 'Precio 1',
}, {
    ID: 2,
    Descripcion: 'Precio 2',
}, {
    ID: 3,
    Descripcion: 'Precio 3',
}, {
    ID: 4,
    Descripcion: 'Precio 4',
}, {
    ID: 5,
    Descripcion: 'Precio 5',
}, {
    ID: 6,
    Descripcion: 'Precio 6',
}, {
    ID: 7,
    Descripcion: 'Precio 7',
}, {
    ID: 8,
    Descripcion: 'Precio 8',
}];

// Funciones para asignar valores a los campos
function Set_Bodegas_IntIdTipoTercero(IntIdBodega_Bodegas, deshabilitado) {
    $('#txtIdBodega').dxTextBox({ value: IntIdBodega_Bodegas, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Bodegas_StrBodega(StrBodega_Bodegas, deshabilitado) {
    $('#txtBodega_Descripcion').dxTextBox({ value: StrBodega_Bodegas, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

//Gestionar consulta y edición
function BodegasIrAConsulta() {
    $("#PnlGridBodegas").show();
    $("#PnlGestionBodegas").hide();
}

function BodegaIrAGestion() {
    $("#PnlGridBodegas").hide();
    $("#PnlGestionBodegas").show();
}