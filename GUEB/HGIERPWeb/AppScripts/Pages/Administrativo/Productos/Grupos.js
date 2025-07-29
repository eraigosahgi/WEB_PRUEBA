Grupos_Storage = [];
AlmacenGrupos = new DevExpress.data.ArrayStore({
    key: "StrIdGrupo",

    data: Grupos_Storage
});
//Cotrolador de Consulta de Grid
app.controller('ConsultaGruposController', function ConsultaGruposController($scope, $rootScope, $location, SrvGrupos) {

    ObtenerGrupos();

    function ObtenerGrupos() {
        Grupos_Storage = [];

        SrvGrupos.Obtener().then(function (response) {

            var lista_modulos = JSON.parse(sessionStorage.getItem("ListadoModulos"));
            if (lista_modulos != undefined || lista_modulos != null) {

                for (var i = 0; i < lista_modulos.length; i++) {
                    if (lista_modulos[i].AplicacionCodigo == sessionStorage.getItem("AplicacionCodigo")) {
                        $rootScope.Edicion = lista_modulos[i].EdicionAplicativo;
                        break;
                    }
                }
            }

            try {
                $rootScope.ValidaEdicionAplicativoGrupos($rootScope.Edicion);
            } catch (e) {

            }

            Eliminar = response.Eliminar;
            Agregar = response.Ingresar;
            Editar = response.Editar
            AlmacenGrupos = new DevExpress.data.ArrayStore({
                key: "StrIdGrupo",
                data: response.Datos,
                onPush: function (changes) {
                    $("#gridGrupos").dxDataGrid("instance").refresh();
                },
            });

            //Cargar Grid
            $("#gridGrupos").dxDataGrid({
                dataSource: {
                    store: AlmacenGrupos,
                    reshapeOnPush: true,
                    pushAggregationTimeout: 100,
                },
                "export": {
                    enabled: true,
                    fileName: "Grupos",
                    id: "BtnExportar",
                    allowExportSelectedData: false, texts: { exportAll: "Exportar a Excel" }
                },
                rowAlternationEnabled: true,
                showRowLines: true,
                showColumnLines: true,
                showBorders: true,
                focusedRowEnabled: true,
                keyExpr: "StrIdGrupo",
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
                    title: "Selector de Columnas"
                },
                onContentReady: function (e) {
                    $("#gridGrupos").dxDataGrid({
                        onToolbarPreparing: function (e) {
                            e.toolbarOptions.items.unshift({

                                location: "after",
                                widget: "dxButton",
                                options: {
                                    icon: "refresh", elementAttr: { title: "Actualizar" },
                                    onClick: function () {
                                        ObtenerGrupos();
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
                                            GruposIrAGestion();
                                            $rootScope.nuevoGrupo();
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
                        visible: Agregar,
                        options: {
                            icon: "refresh", elementAttr: { title: "Actualizar" },
                            onClick: function () {
                                ObtenerGrupos();
                            }
                        }
                    },
                    {
                        location: "after",
                        widget: "dxButton",

                        options: {
                            icon: "add", elementAttr: { title: "Nuevo" },
                            onClick: function () {
                                GruposIrAGestion();
                                $rootScope.nuevoGrupo();
                            }
                        }
                    })
                },
                onFocusedRowChanged: function (e) {
                    try {
                        CodigoGrupoGlobal = e.row.key;
                    } catch (e) {
                        $("#gridGrupos").dxDataGrid("instance").refresh();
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
                                            GruposIrAGestion();
                                            $rootScope.editarGrupo(options.data, true);
                                        }
                                    }).removeClass("dx-button dx-button-normal dx-widget")
                            )
                            .append(
                                $("<a style='scale: 1.2; text-decoration: none;  margin-right:10px; display:" + Editar + " '  title='Editar' class='dx-link dx-link-edit dx-icon-edit' ></a>&nbsp;&nbsp; ").dxButton({
                                    elementAttr: { title: "Editar" },
                                    onClick: function () {
                                        GruposIrAGestion();
                                        $rootScope.editarGrupo(options.data);
                                    }
                                }).removeClass("dx-button dx-button-normal dx-widget")
                        )
                        .append(
                                $("<a style='scale: 1.2; text-decoration: none; display:" + Eliminar + "' class='dx-link dx-link-delete dx-icon-trash dx-eliminar-gestion'></a>&nbsp;&nbsp;").dxButton({
                                    elementAttr: { title: "Eliminar" },
                                    onClick: function () {
                                        LoadSwalConfirm('error', 'Eliminar', '¿Desea eliminar el registro ' + options.data.StrIdGrupo + '?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.EliminarGrupo, options.data.StrIdGrupo);
                                    }
                                }).removeClass("dx-button dx-button-normal dx-widget")
                        )
                            .append($(""))
                            .appendTo(container);
                    }
                },

                {
                    dataField: "StrIdGrupo",
                    caption: "Código",
                    dataType: "string",
                    width: "50%",
                },
                {
                    caption: "Descripción",
                    dataField: "StrDescripcion",
                    dataType: "string",
                    width: "50%",
                }
                ]



            });


        });



    }

    function CargarGrupos(data) {
        if (data != "") {
            data.forEach(function (d) {
                Grupos = d;
                AlmacenGrupos.push([{ type: "insert", data: Grupos }]);
            });
        }
    }
    ////**************************************************************************



    $scope.CodigoGrupo;
    //Consultar Grupos
    $rootScope.consultarGrupos = function (data) {
        Grupos = data;
        $rootScope.cargarGrupos(Grupos);
        $("#gridGrupos").dxDataGrid({
            dataSource: {
                store: AlmacenGrupos,
                reshapeOnPush: true
            }
        });
        $("#gridGrupos").dxDataGrid("instance").refresh();

    }
    //Eliminar Grupo
    $rootScope.EliminarGrupo = function (Grupo) {
        SrvGrupos.Eliminar(Grupo).then(function (data) {
            AlmacenGrupos.push([{
                type: "remove",
                key: Grupo
            }]);
            DevExpress.ui.notify("Registro eliminado con éxito", 'success', 3000);
            //$("#gridGrupos").dxDataGrid("instance").refresh();
        });
    }
    //Boton actualizar
    $("#BtnActualizarGrupo").dxButton({
        icon: "refresh", elementAttr: { title: "Actualizar" },
        onClick: function (e) {
            ObtenerGrupos();
        }
    });
    //Carga los Datos al array
    $rootScope.cargarGrupos = function (data) {
        if (data != "") {
            data.forEach(function (d) {
                Grupos_Storage = d;
                AlmacenGrupos.push([{ type: "insert", data: Grupos_Storage }]);
            });
        }
    }

});

//Controlador de gestión del Grupo
app.controller('GestionGruposController', function GestionGruposController($scope, $rootScope, $location, SrvGrupos, SrvComboTabla) {
    var DatosGrupo_StrIdGrupo;
    var DatosGrupo_StrDescripcion;
    var DatosGrupo_IntDescuento;
    var DatosGrupo_IntDescuentoMax;

    //Validar Edición
    $rootScope.ValidaEdicionAplicativoGrupos = function (edicion) {
        $scope.Edicion = edicion;
        //Controlar Tab según la edición del aplicativo		
        switch (edicion) {
            case -1: //Happgi Lite
                $("#txtIdGrupo").dxTextBox({ tabIndex: 23101120 });
                $("#txtGrupo_Descripcion").dxTextBox({ tabIndex: 23101121 });
                $("#txtGrupo_Descuento").dxNumberBox({ tabIndex: -1 });
                $("#txtGrupo_DescuentoMax").dxNumberBox({ tabIndex: -1 });
                $("#BtnGuardarGrupos").dxButton({ tabIndex: 23101122 });
                break;
            case 1://Happgi Plus
                $("#txtIdGrupo").dxTextBox({ tabIndex: 23101120 });
                $("#txtGrupo_Descripcion").dxTextBox({ tabIndex: 23101121 });
                $("#txtGrupo_Descuento").dxNumberBox({ tabIndex: -1 });
                $("#txtGrupo_DescuentoMax").dxNumberBox({ tabIndex: -1 });
                $("#BtnGuardarGrupos").dxButton({ tabIndex: 23101122 });
                break;
            case 3:
                $("#txtIdGrupo").dxTextBox({ tabIndex: 23101120 });
                $("#txtGrupo_Descripcion").dxTextBox({ tabIndex: 23101121 });
                $("#txtGrupo_Descuento").dxNumberBox({ tabIndex: 23101122 });
                $("#txtGrupo_DescuentoMax").dxNumberBox({ tabIndex: 23101123 });
                $("#BtnGuardarGrupos").dxButton({ tabIndex: 23101124 });
                break;
            default:
                break;
        }
    }

    var ValidarGestionGrupos = "ValidarGestionGrupos";
    $("#summary_Grupos").dxValidationSummary(
	{
	    validationGroup: ValidarGestionGrupos
	});

    $("#txtIdGrupo").dxTextBox({
        label: "Código",
        accessKey: "StrIdGrupo",
        onValueChanged: function (data) {
            DatosGrupo_StrIdGrupo = data.value;
            $('#txtIdGrupo').dxTextBox({}).dxValidator({
                validationGroup: ValidarGestionGrupos,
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
        }
    }).dxValidator({
        validationGroup: ValidarGestionGrupos,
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

    $("#txtGrupo_Descripcion").dxTextBox({
        label: "Descripción",
        name: "Descripcion",
        onValueChanged: function (data) {
            DatosGrupo_StrDescripcion = data.value;
            $('#txtGrupo_Descripcion').dxTextBox({}).dxValidator({
                validationGroup: ValidarGestionGrupos,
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
        validationGroup: ValidarGestionGrupos,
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

    $("#txtGrupo_Descuento").dxNumberBox({
        label: "Descuento",
        value: 0,
        min: 0,
        max: 1,
        step: 0.01,
        format: {
            type: "percent",
            precision: ptro_gen_porcentaje_decimales,
        },
        inputAttr: {
            style: "text-align:right;",
        },
        onValueChanged: function (data) {
            DatosGrupo_IntDescuento = data.value;
        },
    });

    $("#txtGrupo_DescuentoMax").dxNumberBox({
        label: "Descuento Máximo",
        value: 0,
        min: 0,
        max: 1,
        step: 0.01,
        format: {
            type: "percent",
            precision: ptro_gen_porcentaje_decimales,
        },
        inputAttr: {
            style: "text-align:right;",
        },
        onValueChanged: function (data) {
            DatosGrupo_IntDescuentoMax = data.value;
        },
    });


    //Botón guardar
    $("#BtnGuardarGrupos").dxButton({
        icon: 'save',
        text: "Guardar",
        type: "default",
        validationGroup: ValidarGestionGrupos,
        onClick: function (e) {

            $("#txtIdGrupo").dxTextBox({}).dxValidator({
                validationGroup: ValidarGestionGrupos,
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

            $("#txtGrupo_Descripcion").dxTextBox({}).dxValidator({
                validationGroup: ValidarGestionGrupos,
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
                GuardarGrupos();
            }
        }
    });


    //Guardar Grupo
    function GuardarGrupos() {
        //Nuevo
        if (Proceso == "Nuevo") {
            var ObjGrupo = ({
                StrIdGrupo: DatosGrupo_StrIdGrupo,
                StrDescripcion: DatosGrupo_StrDescripcion,
                IntDescuento: DatosGrupo_IntDescuento,
                IntDescuentoMax: DatosGrupo_IntDescuentoMax

            });

            var existe_grupo = MaestroExiste(AlmacenGrupos, "StrIdGrupo", "StrDescripcion", DatosGrupo_StrIdGrupo);

            if (!existe_grupo) {
                SrvGrupos.Guardar(ObjGrupo).then(function (data) {

                    var nuevoGrupo = [{
                        StrIdGrupo: data.Datos.StrIdGrupo,
                        StrDescripcion: data.Datos.StrDescripcion,
                        IntDescuento: data.Datos.IntDescuento,
                        IntDescuentoMax: data.Datos.IntDescuentoMax
                    }];

                    CodigoGrupoGlobal = data.Datos.StrIdGrupo;
                    $rootScope.cargarGrupos(nuevoGrupo);
                    FocoRegistro(data.Datos.StrIdGrupo);
                    $("#gridGrupos").dxDataGrid("instance").refresh();
                    $("#gridGrupos").dxDataGrid("instance").focus();

                    $("#PnlGridGrupos").show();
                    $("#PnlGestionGrupos").hide();
                    //LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
                    DevExpress.ui.notify("Registro almacenado con éxito", 'success', 3000);

                }, function (response) {
                    $('#txtStrIdGrupo').focus();
                });
            }
        }
        //Editar
        if (Proceso == "Editar") {

            var ObjGrupo = ({
                StrIdGrupo: DatosGrupo_StrIdGrupo,
                StrDescripcion: DatosGrupo_StrDescripcion,
                IntDescuento: DatosGrupo_IntDescuento,
                IntDescuentoMax: DatosGrupo_IntDescuentoMax
            });

            SrvGrupos.Editar(ObjGrupo, CodigoGrupoGlobal).then(function (data) {
                var GrupoActualizado = {
                    StrIdGrupo: data.Datos.StrIdGrupo,
                    StrDescripcion: data.Datos.StrDescripcion,
                    IntDescuento: data.Datos.IntDescuento,
                    IntDescuentoMax: data.Datos.IntDescuentoMax
                }

                //Si solo cambio datos del Grupo, entonces solo hacemos update
                AlmacenGrupos.push([{
                    type: "update",
                    key: data.Datos.StrIdGrupo,
                    data: GrupoActualizado
                }]);

                limpiarGrupo();
                FocoRegistro(data.Datos.StrIdGrupo);
                $("#PnlGridGrupos").show();
                $("#PnlGestionGrupos").hide();
                //LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
                DevExpress.ui.notify("Registro actualizado con éxito", 'success', 3000);

            }, function (response) {
                $('#txtStrIdGrupo').focus();
            });
        }

    }


    function FocoRegistro(registro) {
        setTimeout(function () {
            $("#gridGrupos").dxDataGrid({ focusedRowKey: registro });
        }, 500);
    }

    //Nuevo
    $rootScope.nuevoGrupo = function () {
        limpiarGrupo();
        Proceso = "Nuevo";
        $('input[accesskey="StrIdGrupo"]').attr('id', 'txtStrIdGrupo');
        setTimeout(function () {
            $('#txtStrIdGrupo').focus();
        }, 500);
    }

    //Editar
    $rootScope.editarGrupo = function (data, solo_ver) {
        //Se agrega este proceso para validar si el usuario le dio ver o editar
        if (solo_ver == undefined) {
            solo_ver = false;
        }
        CodigoGrupoGlobal = data.Grupo;
        Set_Grupos_StrIdGrupo(data.StrIdGrupo, solo_ver);
        Set_Grupos_StrDescripcion(data.StrDescripcion, solo_ver);
        Set_Grupos_IntDescuento(data.IntDescuento, solo_ver);
        Set_Grupos_IntDescuentoMax(data.IntDescuentoMax, solo_ver);

        Proceso = "Editar";
        //Deshabilitamos el control de cogido
        $("#txtIdGrupo").dxTextBox({ disabled: true });
        setTimeout(function () {
            //Enviamos el foco a la descripción del registro
            $('input[name="Descripcion"]').focus();
        }, 500);

        $("#BtnGuardarGrupos").dxButton({
            visible: !solo_ver//Se agrega este proceso para validar si el usuario le dio ver o editar
        });
    }

    //Limpia la pantalla para crear nuevo registro
    limpiarGrupo = function () {

        Set_Grupos_StrIdGrupo('', false);
        Set_Grupos_StrDescripcion('', false);
        Set_Grupos_IntDescuento(0, false);
        Set_Grupos_IntDescuentoMax(0, false);

        Proceso = "Nuevo";
        $('.validation-summary-errors').remove();

        $("#BtnGuardarGrupos").dxButton({
            visible: true//Se agrega este proceso para validar si el usuario le dio ver o editar
        });
    }

    $("#BtnCancelarGrupos").dxButton({
        tabIndex: 4,
        icon: "close",
        text: "Cerrar",
        type: "normal",
        onClick: function (e) {
            GruposIrAConsulta();
        }
    });

    document.addEventListener('keyup', function (evt) {
        //Validamos tecla F2 para actualizar
        if (evt.key == 'F2' && Editar == "visibility") {
            //Validamos si la clave primaria del maestro esta llena
            if (CodigoGrupoGlobal != undefined && CodigoGrupoGlobal != "") {
                AlmacenGrupos.byKey(CodigoGrupoGlobal)
					.done(function (data) {
					    //abrirModal('modal_Grupos');
					    $("#PnlGridGrupos").hide();
					    $("#PnlGestionGrupos").show();
					    $rootScope.editarGrupo(data);
					})
					.fail(function (error) {
					    console.log(error);
					});
            }
        }
    });
});

// Funciones para asignar valores a los campos
function Set_Grupos_StrIdGrupo(StrIdGrupo_Grupos, deshabilitado) {
    $('#txtIdGrupo').dxTextBox({ value: StrIdGrupo_Grupos, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Grupos_StrDescripcion(StrDescripcion_Grupos, deshabilitado) {
    $('#txtGrupo_Descripcion').dxTextBox({ value: StrDescripcion_Grupos, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Grupos_IntDescuento(IntDescuento_Grupos, deshabilitado) {
    $('#txtGrupo_Descuento').dxNumberBox({ value: IntDescuento_Grupos, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Grupos_IntDescuentoMax(IntDescuentoMax_Grupos, deshabilitado) {
    $('#txtGrupo_DescuentoMax').dxNumberBox({ value: IntDescuentoMax_Grupos, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

//Gestionar consulta y edición
function GruposIrAConsulta() {
    $("#PnlGridGrupos").show();
    $("#PnlGestionGrupos").hide();
}

function GruposIrAGestion() {
    $("#PnlGridGrupos").hide();
    $("#PnlGestionGrupos").show();
}
