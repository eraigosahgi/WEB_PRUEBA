TiposTerceros_Storage = [];
AlmacenTiposTerceros = new DevExpress.data.ArrayStore({
    key: "IntIdTipoTercero",

    data: TiposTerceros_Storage
});
//Controlador de Consulta de Grid
app.controller('ConsultaTiposTercerosController', function ConsultaTiposTercerosController($scope, $rootScope, $location, SrvTiposTerceros) {


    var lista_modulos = JSON.parse(sessionStorage.getItem("ListadoModulos"));
    if (lista_modulos != undefined || lista_modulos != null) {

        for (var i = 0; i < lista_modulos.length; i++) {
            if (lista_modulos[i].AplicacionCodigo == sessionStorage.getItem("AplicacionCodigo")) {
                $rootScope.Edicion = lista_modulos[i].EdicionAplicativo;
                break;
            }
        }
    }

    var mostrar_columna_dias = false;
    if ($rootScope.Edicion > 1) {
        mostrar_columna_dias = true;
    }

    ObtenerTiposTerceros();

    function ObtenerTiposTerceros() {
        TiposTerceros_Storage = [];

        SrvTiposTerceros.Obtener().then(function (response) {

            Eliminar = response.Eliminar;
            Agregar = response.Ingresar;
            Editar = response.Editar
            AlmacenTiposTerceros = new DevExpress.data.ArrayStore({
                key: "IntIdTipoTercero",
                data: response.Datos,
                onPush: function (changes) {
                    $("#gridTiposTerceros").dxDataGrid("instance").refresh();
                },
            });

            //Cargar Grid gridTiposTerceros
            $("#gridTiposTerceros").dxDataGrid({
                dataSource: {
                    store: AlmacenTiposTerceros,
                    reshapeOnPush: true,
                    pushAggregationTimeout: 100,
                },
                "export": {
                    enabled: true,
                    fileName: "TiposTerceros",
                    id: "BtnExportar",
                    allowExportSelectedData: false, texts: { exportAll: "Exportar a Excel" }
                },
                rowAlternationEnabled: true,
                showRowLines: true,
                showColumnLines: true,
                showBorders: true,
                focusedRowEnabled: true,
                key: ["IntIdTipoTercero"],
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
                    $("#gridTiposTerceros").dxDataGrid({
                        onToolbarPreparing: function (e) {
                            e.toolbarOptions.items.unshift({

                                location: "after",
                                widget: "dxButton",
                                options: {
                                    icon: "refresh", elementAttr: { title: "Actualizar" },
                                    onClick: function () {
                                        ObtenerTiposTerceros();
                                    }
                                }
                            }, {
                                location: "after",
                                widget: "dxButton",
                                visible: Agregar,
                                options: {
                                    icon: "add", elementAttr: { title: "Nuevo" },
                                    onClick: function () {
                                        TiposTercerosIrAGestion();
                                        $rootScope.nuevoTiposTerceros();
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
                                ObtenerTiposTerceros();
                            }
                        }
                    },
                    {
                        location: "after",
                        widget: "dxButton",
                        options: {
                            icon: "add", elementAttr: { title: "Nuevo" },
                            onClick: function () {
                                TiposTercerosIrAGestion();
                                $rootscope.nuevoTiposTerceros();
                            }
                        }
                    })
                },
                onFocusedRowChanged: function (e) {
                    try {
                        CodigoTiposTercerosGlobal = e.row.key;
                    } catch (e) {
                        $("#gridTiposTerceros").dxDataGrid("instance").refresh();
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
                                            TiposTercerosIrAGestion();
                                            var data =
                                            {
                                                IntIdTipoTercero: options.data.IntIdTipoTercero,
                                                StrDescripcion: options.data.StrDescripcion,
                                                IntPrecio: options.data.IntPrecio,
                                                IntDiasBloqueoCartera: options.data.IntDiasBloqueoCartera,
                                            };
                                            $rootScope.editarTiposTerceros(data, true);
                                        }
                                    }).removeClass("dx-button dx-button-normal dx-widget")
                            )
                            .append(
                                $("<a style='display: inline-block; scale: 1.2; padding: 0px 10px 0px 0px; text-decoration: none;  margin-right:10px; visibility:" + Editar + " '  title='Editar' class='dx-link dx-link-edit dx-icon-edit' ></a>&nbsp;&nbsp; ").dxButton({
                                    elementAttr: { title: "Editar" },
                                    onClick: function () {
                                        TiposTercerosIrAGestion();
                                        var data =
                                        {
                                            IntIdTipoTercero: options.data.IntIdTipoTercero,
                                            StrDescripcion: options.data.StrDescripcion,
                                            IntPrecio: options.data.IntPrecio,
                                            IntDiasBloqueoCartera: options.data.IntDiasBloqueoCartera,
                                            IdSeguridad: options.data.IdSeguridad

                                        };
                                        $rootScope.editarTiposTerceros(data);
                                    }
                                }).removeClass("dx-button dx-button-normal dx-widget")
                        )
                        .append(
                                $("<a style='color:red; scale: 1.2; display: inline-block; text-decoration: none; visibility:" + Eliminar + "' class='dx-link dx-link-delete dx-icon-trash'></a>&nbsp;&nbsp;").dxButton({
                                    elementAttr: { title: "Eliminar" },
                                    onClick: function () {
                                        LoadSwalConfirm('error', 'Eliminar', '¿Desea eliminar el registro ' + options.data.IntIdTipoTercero + '?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.EliminarTiposTerceros, options.data.IntIdTipoTercero);
                                    }
                                }).removeClass("dx-button dx-button-normal dx-widget")
                        )
                            .append($(""))
                            .appendTo(container);
                    }
                },
                {
                    caption: "Código",
                    dataField: "IntIdTipoTercero",
                    dataType: "string",
                },
                {
                    caption: "Descripción",
                    dataField: "StrDescripcion",
                    dataType: "string",
                },
                {
                    caption: "Lista Precios",
                    dataField: "IntPrecio",
                    dataType: "number",
                    lookup: {
                        dataSource: listaPrecios,
                        valueExpr: 'ID',
                        displayExpr: 'ID'
                    }
                },
                {
                    caption: "Dias",
                    dataField: "IntDiasBloqueoCartera",
                    dataType: "int",
                    visible: mostrar_columna_dias,
                    showInColumnChooser: mostrar_columna_dias
                }
                ]
            });
        });

    }

    function CargarTiposTerceros(data) {
        if (data != "") {
            data.forEach(function (d) {
                Documentos = d;
                AlmacenTiposTerceros.push([{ type: "insert", data: Documentos }]);
            });
        }
    }

    $scope.CodigoTiposTerceros;
    //Consultar TiposTerceros
    $rootScope.consultarTiposTerceros = function (data) {
        TiposTerceros = data;
        $rootScope.cargarTiposTerceros(TiposTerceros);
        $("#gridTiposTerceros").dxDataGrid({
            dataSource: {
                store: AlmacenTiposTerceros,
                reshapeOnPush: true
            }
        });
        $("#gridTiposTerceros").dxDataGrid("instance").refresh();

    }
    //Eliminar TiposTerceros
    $rootScope.EliminarTiposTerceros = function (TiposTerceros) {
        SrvTiposTerceros.Eliminar(TiposTerceros).then(function (dato) {
            AlmacenTiposTerceros.push([{
                type: "remove",
                key: TiposTerceros
            }]);
            DevExpress.ui.notify("Registro eliminado con éxito", 'success', 3000);
        });
    }

    //Boton actualizar
    $("#BtnActualizarTipoTerceros").dxButton({
        icon: "refresh", elementAttr: { title: "Actualizar" },
        onClick: function (e) {
            ObtenerTiposTerceros();
        }
    });

    //Carga los Datos al array
    $rootScope.cargarTiposTerceros = function (data) {
        if (data != "") {
            data.forEach(function (d) {
                TiposTerceros_Storage = d;
                AlmacenTiposTerceros.push([{ type: "insert", data: TiposTerceros_Storage }]);
            });
        }
    }

});

//Controlador de gestión del TiposTerceros
app.controller('GestionTiposTercerosController', function GestionTiposTercerosController($scope, $rootScope, $location, SrvTiposTerceros, SrvComboTabla, SrvDatosFijos) {

    $scope.Edicion;

    var
        Datos_TipoTercero_IntIdTipoTercero = 0,
        Datos_TipoTercero_StrDescripcion = "",
        Datos_TiposTerceros_IntPrecio = 0,
        Datos_TipoTercero_IntDiasBloqueoCartera = 0,
        Datos_TipoTercero_IdSeguridad;


    var ValidarGestionTiposTerceros = "ValidarGestionTiposTerceros";
    $("#summary_TiposTerceros").dxValidationSummary({ validationGroup: ValidarGestionTiposTerceros });

    /*Campos del maestro con sus validaciones*/
    $("#txtIntIdTipoTercero").dxTextBox({
        label: "Código",
        tabIndex: 23101210,
        //index: 101431000,
        accessKey: "IntIdTipoTercero",
        onValueChanged: function (data) {
            Datos_TipoTercero_IntIdTipoTercero = data.value;

            // Validar campo vacío
            if (Datos_TipoTercero_IntIdTipoTercero == '' || Datos_TipoTercero_IntIdTipoTercero == null || Datos_TipoTercero_IntIdTipoTercero.length > 50) {
                $('#txtIntIdTipoTercero').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionTiposTerceros,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Debe Indicar el código del Tipo de Terceros.'
                    },
                    {
                        type: "stringLength",
                        max: 50,
                        min: 1,
                        message: "El código del Tipo de Terceros no puede ser mayor a 50 caracteres."
                    }
                    ]
                });
            }
        }, 
        //onFocusOut: function (data) {
        //    if (Proceso == "Nuevo") {
        //        MaestroExiste(AlmacenTiposTerceros, "IntIdTipoTercero", "StrDescripcion", data.component._changedValue);
        //    }
        //}
    }).dxValidator({
        validationGroup: ValidarGestionTiposTerceros,
        validationRules: [{
            type: "required",
            message: "Debe Indicar el código del Tipo de Terceros."
        }, {
            type: "stringLength",
            max: 50,
            min: 1,
            message: "El código del Tipo de Terceros no puede ser mayor a 50 caracteres."
        }]
    });


    $("#txtTipoTerceros_Descripcion").dxTextBox({
        tabIndex: 23101211,
        label: "Descripción",
        //index: 101431001,
        name: "Descripcion",
        onValueChanged: function (data) {
            Datos_TipoTercero_StrDescripcion = data.value;

            // Validar campo vacío
            if (Datos_TipoTercero_StrDescripcion == '' || Datos_TipoTercero_StrDescripcion == null || Datos_TipoTercero_StrDescripcion.length > 50) {
                $('#txtTipoTerceros_Descripcion').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionTiposTerceros,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Debe indicar la descripción del Tipo de Terceros.'
                    },
                    {
                        type: "stringLength",
                        max: 50,
                        min: 1,
                        message: "El código del Tipo de Terceros no puede ser mayor a 50 caracteres."
                    }
                    ]
                });
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionTiposTerceros,
        validationRules: [{
            type: "required",
            message: "Debe indicar la descripción del Tipo de Terceros."
        }, {
            type: "stringLength",
            max: 50,
            min: 0,
            message: "La descripción del Tipo de Terceros no puede ser mayor a 50 caracteres."
        }]
    });


    //SrvDatosFijos.ConsultarTiposTerceros().then(function (Datos) {
    //	//Datos_TiposTerceros_IntPrecio = Datos;
    //    $('#txtTiposTerceros_IntPrecio').dxLookup({
    //		tabIndex: 23101212,
    //		//index: 101431002,
    //		dataSource: Datos,
    //		displayExpr: "Descripcion",
    //		valueExpr: "Codigo",
    //		value: 0,
    //		searchEnabled: true,
    //		onValueChanged: function (data) {
    //			Datos_TiposTerceros_IntPrecio = data.value;

    //		}
    //	});

    //});

    CargarListaLookup("", "txtTiposTerceros_IntPrecio", "", "ID", "Descripcion");
    $('#txtTiposTerceros_IntPrecio').dxLookup({
        dropDownOptions: {
            showTitle: false,
        },
        items: listaPrecios,
        placeholder: '[Vacío]',
        valueExpr: 'ID',
        displayExpr: 'Descripcion',
        tabIndex: 23101212,
        label: "Lista Precios",
        accessKey: 'txtTiposTerceros_IntPrecio',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_TiposTerceros_IntPrecio = data.value;
            // Validar campo vacío
            if (Datos_TiposTerceros_IntPrecio == '' || Datos_TiposTerceros_IntPrecio == null) {
                $('#txtTiposTerceros_IntPrecio').dxLookup({}).dxValidator({
                    validationGroup: ValidarGestionTiposTerceros,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Lista de precios requerida.'
                    },
                    ]
                });
            }
        },
        onClosed: function (data) {
            if ($scope.Edicion == 1) {
                envia_foco_al_siguiente_campo(23101213);
            } else {
                envia_foco_al_siguiente_campo(23101212);
            }
        },
    }).dxValidator({
        validationGroup: ValidarGestionTiposTerceros,
        validationRules: [
        {
            type: 'required',
            message: 'Lista de precios requerida.'
        },
        ]
    });

    $("#txtTipoTerceros_Dias").dxNumberBox({
        tabIndex: 23101213,
        label: "Días",
        //index: 101431003,
        format: {
            name: "Valor",
            type: "decimal",
        },
        inputAttr: {
            style: "text-align: right;",
        },
        onValueChanged: function (data) {
            Datos_TipoTercero_IntDiasBloqueoCartera = data.value;
        }
    });



    //Botón guardar
    $("#BtnActualizarTipoTerceros").dxButton({
        tabIndex: 23101214,
        //index: 1014310014,
        icon: 'save',
        text: "Guardar",
        type: "default",
        validationGroup: ValidarGestionTiposTerceros,
        onClick: function (e) {

            // Validar campo vacío
            if (Datos_TipoTercero_IntIdTipoTercero == '' || Datos_TipoTercero_IntIdTipoTercero == null) {
                $('#txtIntIdTipoTercero').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionTiposTerceros,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Debe Indicar el código del Tipo de Terceros.'
                    },
                    {
                        type: "stringLength",
                        max: 50,
                        min: 1,
                        message: "El código del Tipo de Terceros no puede ser mayor a 50 caracteres."
                    }
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_TipoTercero_StrDescripcion == '' || Datos_TipoTercero_StrDescripcion == null) {
                $('#txtTipoTerceros_Descripcion').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionTiposTerceros,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Debe indicar la descripción del Tipo de Terceros.'
                    },
                    {
                        type: "stringLength",
                        max: 50,
                        min: 1,
                        message: "El código del Tipo de Terceros no puede ser mayor a 50 caracteres."
                    }
                    ]
                });
            }

            var result = e.validationGroup.validate();
            if (result.isValid) {
                GuardarTiposTerceros();
            }
        }
    });

    $("#BtnCancelarTipoTerceros").dxButton({
        tabIndex: 23101215,
        //index: 1014310015,
        icon: "close",
        text: "Cerrar",
        type: "normal",
        onClick: function (e) {
            TiposTercerosIrAConsulta();
        }
    });

    //Guardar TiposTerceros
    function GuardarTiposTerceros() {
        //Nuevo
        if (Proceso == "Nuevo") {
            var ObjTiposTerceros = ({

                IntIdTipoTercero: Datos_TipoTercero_IntIdTipoTercero,
                StrDescripcion: Datos_TipoTercero_StrDescripcion,
                IntPrecio: Datos_TiposTerceros_IntPrecio,
                IntDiasBloqueoCartera: Datos_TipoTercero_IntDiasBloqueoCartera,
                IdSeguridad: Datos_TipoTercero_IdSeguridad

            });

            var existe_tipotercero = MaestroExiste(AlmacenTiposTerceros, "IntIdTipoTercero", "StrDescripcion", Datos_TipoTercero_IntIdTipoTercero);

            if (!existe_tipotercero) {
                SrvTiposTerceros.Guardar(ObjTiposTerceros).then(function (data) {

                    var nuevoTiposTerceros = [{
                        IntIdTipoTercero: data.Datos.IntIdTipoTercero,
                        StrDescripcion: data.Datos.StrDescripcion,
                        IntPrecio: data.Datos.IntPrecio,
                        IntDiasBloqueoCartera: data.Datos.IntDiasBloqueoCartera,
                        IdSeguridad: data.Datos.IdSeguridad

                    }];

                    CodigoTiposTercerosGlobal = data.Datos.IntIdTipoTercero;
                    $rootScope.cargarTiposTerceros(nuevoTiposTerceros);
                    FocoRegistro(data.Datos.IntIdTipoTercero);

                    $("#PnlgridTiposTerceros").show();
                    $("#PnlGestionTiposTerceros").hide();
                    //LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
                    DevExpress.ui.notify("Registro almacenado con éxito", 'success', 3000);

                }, function (response) {
                    $('#txtIntIdTipoTercero').focus();
                });
            }
        }
        //Editar
        if (Proceso == "Editar") {

            var ObjTiposTerceros = ({

                IntIdTipoTercero: Datos_TipoTercero_IntIdTipoTercero,
                StrDescripcion: Datos_TipoTercero_StrDescripcion,
                IntPrecio: Datos_TiposTerceros_IntPrecio,
                IntDiasBloqueoCartera: Datos_TipoTercero_IntDiasBloqueoCartera,
                IdSeguridad: Datos_TipoTercero_IdSeguridad

            });

            SrvTiposTerceros.Editar(ObjTiposTerceros, CodigoTiposTercerosGlobal).then(function (data) {

                var TiposTercerosActualizado = {
                    IntIdTipoTercero: Datos_TipoTercero_IntIdTipoTercero,
                    StrDescripcion: Datos_TipoTercero_StrDescripcion,
                    IntPrecio: Datos_TiposTerceros_IntPrecio,
                    IntDiasBloqueoCartera: Datos_TipoTercero_IntDiasBloqueoCartera,
                    IdSeguridad: Datos_TipoTercero_IdSeguridad
                };

                //Si solo cambio datos del TiposTerceros, entonces solo hacemos update
                AlmacenTiposTerceros.push([{
                    type: "update",
                    key: data.Datos.IntIdTipoTercero,
                    data: TiposTercerosActualizado
                }]);

                LimpiarTiposTerceros();
                FocoRegistro(data.Datos.IntIdTipoTercero);

                $("#PnlgridTiposTerceros").show();
                $("#PnlGestionTiposTerceros").hide();
                //LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
                DevExpress.ui.notify("Registro actualizado con éxito", 'success', 3000);

            }, function (response) {
                $('#txtIntIdTipoTercero').focus();
            });
        }
    }


    function FocoRegistro(registro) {
        setTimeout(function () {
            $("#gridTiposTerceros").dxDataGrid({ focusedRowKey: registro });
        }, 500);
    }

    //Nuevo
    $rootScope.nuevoTiposTerceros = function () {
        LimpiarTiposTerceros();
        Proceso = "Nuevo";
        $('input[accesskey="IntIdTipoTercero"]').attr('id', 'txtIntIdTipoTercerofoco');
        setTimeout(function () {
            $('#txtIntIdTipoTercerofoco').focus();
        }, 500);
    }

    //Editar
    $rootScope.editarTiposTerceros = function (data, solo_ver) {

        //Se agrega este proceso para validar si el usuario le dio ver o editar
        if (solo_ver == undefined) {
            solo_ver = false;
        }

        CodigoTiposTercerosGlobal = data.IntIdTipoTercero;
        Set_TiposTerceros_IntIdTipoTercero(data.IntIdTipoTercero, solo_ver);
        Set_TiposTerceros_StrDescripcion(data.StrDescripcion, solo_ver);
        Set_TiposTerceros_IntPrecio(data.IntPrecio, solo_ver);
        Set_TiposTerceros_IntDias(data.IntDiasBloqueoCartera, solo_ver);

        Proceso = "Editar";
        //Deshabilitamos el control de cógido
        $("#txtIntIdTipoTercero").dxTextBox({ disabled: true });
        $("#BtnActualizarTipoTerceros").dxButton({
            visible: !solo_ver//Se agrega este proceso para validar si el usuario le dio ver o editar
        });
        setTimeout(function () {
            //Enviamos el foco a la descripción del registro
            $('input[name="Descripcion"]').focus();
        }, 500);
    }



    //Limpia la pantalla para crear nuevo registro
    LimpiarTiposTerceros = function () {
        Set_TiposTerceros_IntIdTipoTercero('', false);
        Set_TiposTerceros_StrDescripcion('', false);
        Set_TiposTerceros_IntPrecio('', false);
        Set_TiposTerceros_IntDias('', false);

        Proceso = "Nuevo";
        $('.validation-summary-errors').remove();
        $("#BtnActualizarTipoTerceros").dxButton({
            visible: true//Se agrega este proceso para validar si el usuario le dio ver o editar
        });
    }

    document.addEventListener('keyup', function (evt) {
        //Validamos tecla F2 para actualizar
        if (evt.key == 'F2' && Editar == "visibility") {
            //Validamos si la clave primaria del maestro esta llena
            if (CodigoTiposTercerosGlobal != undefined && CodigoTiposTercerosGlobal != "") {
                AlmacenTiposTerceros.byKey(CodigoTiposTercerosGlobal)
                    .done(function (data) {
                        //abrirModal('modal_TiposTerceros');
                        $("#PnlgridTiposTerceros").hide();
                        $("#PnlGestionTiposTerceros").show();
                        $rootScope.editarTiposTerceros(data);
                    }).fail(function (error) {
                        console.log(error);
                    });
            }
        }

    });



});

// Funciones para asignar valores a los campos
function Set_TiposTerceros_IntIdTipoTercero(IntIdTipoTercero_TiposTerceros, deshabilitado) {
    $('#txtIntIdTipoTercero').dxTextBox({ value: IntIdTipoTercero_TiposTerceros, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_TiposTerceros_StrDescripcion(StrDescripcion_TiposTerceros, deshabilitado) {
    $('#txtTipoTerceros_Descripcion').dxTextBox({ value: StrDescripcion_TiposTerceros, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_TiposTerceros_IntPrecio(IntPrecio_TiposTerceros, deshabilitado) {
    $('#txtTiposTerceros_IntPrecio').dxLookup({ value: IntPrecio_TiposTerceros, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_TiposTerceros_IntDias(IntDias_TiposTerceros, deshabilitado) {
    $('#txtTipoTerceros_Dias').dxNumberBox({ value: IntDias_TiposTerceros, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

const listaPrecios = [{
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

//Gestionar consulta y edición
function TiposTercerosIrAConsulta() {
    $("#PnlgridTiposTerceros").show();
    $("#PnlGestionTiposTerceros").hide();
}

function TiposTercerosIrAGestion() {
    $("#PnlgridTiposTerceros").hide();
    $("#PnlGestionTiposTerceros").show();
}