Tipos_Storage = [];
AlmacenTipos = new DevExpress.data.ArrayStore({
    key: "StrIdTipo",
    data: Tipos_Storage
});

//Cotrolador de Consulta de Grid
app.controller('ConsultaTiposController', function ConsultaTiposController($scope, $rootScope, $location, SrvTipos, SrvComboTabla) {

    ObtenerTipos();

    function ObtenerTipos() {
        Tipos_Storage = [];

        SrvTipos.Obtener().then(function (response) {

            Eliminar = response.Eliminar;
            Agregar = response.Ingresar;
            Editar = response.Editar
            AlmacenTipos = new DevExpress.data.ArrayStore({
                key: "StrIdTipo",
                data: response.Datos,
                onPush: function (changes) {
                    $("#gridTipos").dxDataGrid("instance").refresh();
                },
            });

            //Cargar Grid
            $("#gridTipos").dxDataGrid({
                dataSource: {
                    store: AlmacenTipos,
                    reshapeOnPush: true,
                    pushAggregationTimeout: 100,
                },
                "export": {
                    enabled: true,
                    fileName: "Tipos",
                    id: "BtnExportar",
                    allowExportSelectedData: false, texts: { exportAll: "Exportar a Excel" }
                },
                rowAlternationEnabled: true,
                showRowLines: true,
                showColumnLines: true,
                showBorders: true,
                focusedRowEnabled: true,
                key: ["StrIdTipo"],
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
                    $("#gridTipos").dxDataGrid({
                        onToolbarPreparing: function (e) {
                            e.toolbarOptions.items.unshift({
                                location: "after",
                                widget: "dxButton",
                                options: {
                                    icon: "refresh", elementAttr: { title: "Actualizar" },
                                    onClick: function () {
                                        ObtenerTipos();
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
							            TiposIrAGestion();
							            $rootScope.nuevoTipo();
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
                                ObtenerTipos();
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
                                TiposIrAGestion();
                                $rootScope.nuevoTipo();
                            }
                        }
                    })
                },
                onFocusedRowChanged: function (e) {
                    try {
                        CodigoTipoGlobal = e.row.key;
                    } catch (e) {
                        $("#gridTipos").dxDataGrid("instance").refresh();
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
                                        TiposIrAGestion();
                                        var data = {
                                            StrIdTipo: options.data.StrIdTipo,
                                            StrDescripcion: options.data.StrDescripcion,
                                            StrConcepto: options.data.StrConcepto,
                                            StrConceptoAux: options.data.StrConceptoAux,
                                        };
                                        $rootScope.editarTipo(data, true);
                                    }
                                }).removeClass("dx-button dx-button-normal dx-widget")
                            )
                                .append(
                                $("<a style='scale: 1.2; text-decoration: none; margin-right:10px; display:" + Editar + " ' title='Editar' class='dx-link dx-link-edit dx-icon-edit' ></a>&nbsp;&nbsp; ").dxButton({
                                    elementAttr: { title: "Editar" },
                                    onClick: function () {
                                        TiposIrAGestion();
                                        var data =
                                        {
                                            StrIdTipo: options.data.StrIdTipo,
                                            StrDescripcion: options.data.StrDescripcion,
                                            StrConcepto: options.data.StrConcepto,
                                            StrConceptoAux: options.data.StrConceptoAux,
                                        };
                                        $rootScope.editarTipo(data);
                                    }
                                }).removeClass("dx-button dx-button-normal dx-widget")
                            ).append(
                                $("<a style='scale: 1.2; text-decoration: none; display:" + Eliminar + "' class='dx-link dx-link-delete dx-icon-trash dx-eliminar-gestion'></a>&nbsp;&nbsp;").dxButton({
                                    elementAttr: { title: "Eliminar" },
                                    onClick: function () {
                                        LoadSwalConfirm('error', 'Eliminar', '¿Desea eliminar el registro ' + options.data.StrIdTipo + '?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.EliminarTipo, options.data.StrIdTipo);
                                    }
                                }).removeClass("dx-button dx-button-normal dx-widget")
                            ).append($("")).appendTo(container);
                        }
                    },
                    {
                        caption: "Código",
                        dataField: "StrIdTipo",
                        dataType: "string",
                        width: "20%",
                    },
                    {
                        caption: "Descripción",
                        dataField: "StrDescripcion",
                        dataType: "string"
                    },
                    {
                        caption: "Concepto",
                        dataField: "StrConcepto",
                        dataType: "string",
                        lookup: {
                            dataSource: DevExpress.data.AspNet.createStore({
                                key: 'StrIdConceptoPago',
                                loadUrl: sessionStorage.getItem("RutaServicios") + '/api/ConceptosPago/ConsultarNew?valida_permiso=false',
                                loadParams: { select: "['StrIdConceptoPago','StrDescripcion']" },
                                onBeforeSend: function (method, ajaxOptions) {
                                    ajaxOptions.headers = {
                                        'Authorization': 'Bearer ' + sessionStorage.getItem("Token")
                                    };
                                }
                            }),
                            valueExpr: 'StrIdConceptoPago',
                            displayExpr: 'StrDescripcion'
                        }
                    }
                ]
            });
        });
    }

    function CargarTipos(data) {
        if (data != "") {
            data.forEach(function (d) {
                Documentos = d;
                AlmacenTipos.push([{ type: "insert", data: Documentos }]);
            });
        }
    }

    $scope.CodigoTipo;
    //Consultar Tipos
    $rootScope.consultarTipos = function (data) {
        Tipos = data;
        $rootScope.cargarTipos(Tipos);
        $("#gridTipos").dxDataGrid({
            dataSource: {
                store: AlmacenTipos,
                reshapeOnPush: true
            }
        });
        $("#gridTipos").dxDataGrid("instance").refresh();
    }

    //Eliminar Tipo
    $rootScope.EliminarTipo = function (Tipo) {
        SrvTipos.Eliminar(Tipo).then(function (data) {
            AlmacenTipos.push([{
                type: "remove",
                key: Tipo
            }]);
            DevExpress.ui.notify("Registro eliminado con éxito", 'success', 3000);
        });
    }

    //Botón actualizar
    $("#BtnActualizarTipo").dxButton({
        icon: "refresh", elementAttr: { title: "Actualizar" },
        onClick: function (e) {
            ObtenerTipos();
        }
    });

    //Carga los Datos al array
    $rootScope.cargarTipos = function (data) {
        if (data != "") {
            data.forEach(function (d) {
                Tipos_Storage = d;
                AlmacenTipos.push([{ type: "insert", data: Tipos_Storage }]);
            });
        }
    }

});

//Controlador de gestión del Tipo
app.controller('GestionTiposController', function GestionTiposController($scope, $rootScope, $location, SrvTipos, SrvComboTabla, SrvListaGenerica) {
    var Datos_Tipo_StrIdTipo;
    var Datos_Tipo_StrDescripcion;
    var Datos_Tipo_StrConcepto;
    var Datos_Tipo_StrConceptoAux;

    var ValidarGestionTipos = "ValidarGestionTipos";
    $("#summary_Tipos").dxValidationSummary(
	{
	    validationGroup: ValidarGestionTipos
	});

    // Código
    $("#txtIdTipo").dxTextBox({
        tabIndex: 23101140,
        label: "Código",
        accessKey: "StrIdTipo",
        onValueChanged: function (data) {
            Datos_Tipo_StrIdTipo = data.value;

            // Validar campo vacío
            if (Datos_Tipo_StrIdTipo == '' || Datos_Tipo_StrIdTipo == null || Datos_Tipo_StrIdTipo.length > 50) {
                $('#txtIdTipo').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionTipos,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Debe indicar el código del Tipo'
                    },
                    {
                        type: 'stringLength',
                        max: 50,
                        min: 1,
                        message: 'El código del Tipo no puede ser mayor a 50 caracteres'
                    }
                    ]
                });
            }
        },
        //onFocusOut: function (data) {
        //	if (Proceso == "Nuevo") {
        //		MaestroExiste(AlmacenTipos, "StrIdTipo", "StrDescripcion", data.component._changedValue);
        //	}
        //}
    }).dxValidator({
        validationGroup: ValidarGestionTipos,
        validationRules: [{
            type: "required",
            message: "Debe indicar el código del Tipo"
        }, {
            type: "stringLength",
            max: 50,
            min: 1,
            message: "El código del Tipo no puede ser mayor a 50 caracteres"
        }]
    });

    // Descripción
    $("#txtTipo_Descripcion").dxTextBox({
        tabIndex: 23101141,
        label: "Descripción",
        name: "controlDescripcion",
        onValueChanged: function (data) {
            Datos_Tipo_StrDescripcion = data.value;

            // Validar campo vacío
            if (Datos_Tipo_StrDescripcion == '' || Datos_Tipo_StrDescripcion == null || Datos_Tipo_StrDescripcion.length > 50) {
                $('#txtTipo_Descripcion').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionTipos,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Debe indicar la descripción del Tipo'
                    },
                    {
                        type: 'stringLength',
                        max: 50,
                        min: 1,
                        message: 'La descripción del Tipo no puede ser mayor a 50 caracteres'
                    }
                    ]
                });
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionTipos,
        validationRules: [{
            type: "required",
            message: "Debe indicar la descripción del Tipo"
        }, {
            type: "stringLength",
            max: 50,
            min: 0,
            message: "La descripción del Tipo no puede ser mayor a 50 caracteres"
        }]
    });

    CargarListaLookup("/api/ConceptosPago/ConsultarNew?valida_permiso=false", "txtMaestroTipo_Concepto", "", "StrIdConceptoPago", "StrDescripcion", 23101142);
    $("#txtMaestroTipo_Concepto").dxLookup({
        label: "Concepto",
        displayExpr: "StrDescripcion",
        accessKey: "txtMaestroTipo_Concepto",
        placeholder: '',
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (data) {
            Datos_Tipo_StrConcepto = data.value;

            if (Datos_Tipo_StrConcepto == '' || Datos_Tipo_StrConcepto == null) {
                $('#txtMaestroTipo_Concepto').dxLookup({}).dxValidator({
                    validationGroup: ValidarGestionTipos
                });
            }
        },
        onClosed: function (data) {
            envia_foco_al_siguiente_campo(23101142);
        },
    });

    // Concepto Aux
    SrvListaGenerica.ObtenerFiltro({
        Titulo: "Concepto auxiliar",
        Nombre: 'txtMaestroTipo_ConceptoAux',
        urlapi: '/api/ConceptosPago/ConsultarNew?valida_permiso=false',
        ValidarVacio: true,
        //index: 23101143,
        LargoCodigo: 4,
        LargoTexto: 8,
        Campo_Codigo: "StrIdConceptoPago",
        Campo_Descripcion: "StrDescripcion",
        //Grupo_Validacion: "ValidarGestionTipo"
    }).then(function (Datos) {
        $scope.txtMaestroTipo_ConceptoAux = Datos;
    });

    //Botón guardar
    $("#BtnGuardarTipo").dxButton({
        tabIndex: 23101143,
        icon: 'save',
        text: "Guardar",
        type: "default",
        validationGroup: ValidarGestionTipos,
        onClick: function (e) {

            // Validar campo vacío
            if (Datos_Tipo_StrIdTipo == '' || Datos_Tipo_StrIdTipo == null || Datos_Tipo_StrIdTipo.length > 50) {
                $('#txtIdTipo').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionTipos,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Debe indicar el código del Tipo'
                    },
                    {
                        type: 'stringLength',
                        max: 50,
                        min: 1,
                        message: 'El código del Tipo no puede ser mayor a 50 caracteres'
                    }
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_Tipo_StrDescripcion == '' || Datos_Tipo_StrDescripcion == null || Datos_Tipo_StrDescripcion.length > 50) {
                $('#txtTipo_Descripcion').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionTipos,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Debe indicar la descripción del Tipo'
                    },
                    {
                        type: 'stringLength',
                        max: 50,
                        min: 1,
                        message: 'La descripción del Tipo no puede ser mayor a 50 caracteres'
                    }
                    ]
                });
            }

            var result = e.validationGroup.validate();
            if (result.isValid) {
                GuardarTipo();
            }
        }
    });

    // Botón Cerrar
    $("#BtnCancelarTipo").dxButton({
        tabIndex: 23101144,
        icon: "close",
        text: "Cerrar",
        type: "normal",
        onClick: function (e) {
            TiposIrAConsulta();
        }
    });

    //Guardar Tipo
    function GuardarTipo() {
        //Nuevo
        if (Proceso == "Nuevo") {
            var ObjTipo = ({
                StrIdTipo: Datos_Tipo_StrIdTipo,
                StrDescripcion: Datos_Tipo_StrDescripcion,
                StrConcepto: Datos_Tipo_StrConcepto,
                StrConceptoAux: Datos_Tipo_StrConcepto

            });

            var existe_tipo = MaestroExiste(AlmacenTipos, "StrIdTipo", "StrDescripcion", Datos_Tipo_StrIdTipo);

            if (!existe_tipo) {
                SrvTipos.Guardar(ObjTipo).then(function (data) {

                    var NuevoTipo = [{
                        StrIdTipo: data.Datos.StrIdTipo,
                        StrDescripcion: data.Datos.StrDescripcion,
                        StrConcepto: data.Datos.StrConcepto,
                        StrConceptoAux: data.Datos.StrConcepto
                    }];

                    CodigoTipoGlobal = data.Datos.StrIdTipo;
                    $rootScope.cargarTipos(NuevoTipo);
                    FocoRegistro(data.Datos.StrIdTipo);

                    TiposIrAConsulta();
                    //LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
                    DevExpress.ui.notify("Registro almacenado con éxito", 'success', 3000);

                }, function (response) {
                    $('#txtStrIdTipo').focus();
                });
            }
        }

        //Editar
        if (Proceso == "Editar") {

            var ObjTipo = ({
                StrIdTipo: Datos_Tipo_StrIdTipo,
                StrDescripcion: Datos_Tipo_StrDescripcion,
                StrConcepto: Datos_Tipo_StrConcepto,
                StrConceptoAux: Datos_Tipo_StrConcepto
            });

            SrvTipos.Editar(ObjTipo, CodigoTipoGlobal).then(function (data) {

                var TipoActualizado = {
                    StrIdTipo: Datos_Tipo_StrIdTipo,
                    StrDescripcion: Datos_Tipo_StrDescripcion,
                    StrConcepto: Datos_Tipo_StrConcepto,
                    StrConceptoAux: Datos_Tipo_StrConcepto
                };

                //Si solo cambio datos del Tipo, entonces solo hacemos update
                AlmacenTipos.push([{
                    type: "update",
                    key: data.Datos.StrIdTipo,
                    data: TipoActualizado
                }]);

                limpiarTipo();
                FocoRegistro(data.Datos.StrIdTipo);

                TiposIrAConsulta();
                //LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
                DevExpress.ui.notify("Registro actualizado con éxito", 'success', 3000);
            }, function (response) {
                $('#txtStrIdTipo').focus();
            });
        }

    }

    function FocoRegistro(registro) {
        setTimeout(function () {
            $("#gridTipos").dxDataGrid({ focusedRowKey: registro });
        }, 500);
    }

    //Nuevo
    $rootScope.nuevoTipo = function () {
        limpiarTipo();
        Proceso = "Nuevo";
        $('input[accesskey="StrIdTipo"]').attr('id', 'txtStrIdTipo');
        setTimeout(function () {
            $('#txtStrIdTipo').focus();
        }, 500);
    }

    //Editar
    $rootScope.editarTipo = function (data, solo_ver) {

        //Se agrega este proceso para validar si el usuario le dio ver o editar
        if (solo_ver == undefined) {
            solo_ver = false;
        }

        CodigoTipoGlobal = data.Tipo;
        Set_Tipos_StrIdTipo(data.StrIdTipo, solo_ver);
        Set_Tipos_StrDescripcion(data.StrDescripcion, solo_ver);
        Set_Tipos_StrConcepto(data.StrConcepto, solo_ver);
        Proceso = "Editar";
        //Deshabilitamos el control de cogido
        $("#txtIdTipo").dxTextBox({ disabled: true });
        $("#BtnGuardarTipo").dxButton({
            visible: !solo_ver//Se agrega este proceso para validar si el usuario le dio ver o editar
        });
        setTimeout(function () {
            //Enviamos el foco a la descripción del registro
            $('input[name="controlDescripcion"]').focus();
        }, 500);
    }

    //Limpia la pantalla para crear nuevo registro
    limpiarTipo = function () {
        Set_Tipos_StrIdTipo('', false);
        Set_Tipos_StrDescripcion('', false);
        Set_Tipos_StrConcepto('', false);
        Proceso = "Nuevo";
        $('.validation-summary-errors').remove();
        $("#BtnGuardarTipo").dxButton({
            visible: true//Se agrega este proceso para validar si el usuario le dio ver o editar
        });
    }

    document.addEventListener('keyup', function (evt) {
        //Validamos tecla F2 para actualizar
        if (evt.key == 'F2' && Editar == "visibility") {
            //Validamos si la clave primaria del maestro esta llena
            if (CodigoTipoGlobal != undefined && CodigoTipoGlobal != "") {
                AlmacenTipos.byKey(CodigoTipoGlobal)
					.done(function (data) {
					    //abrirModal('modal_Tipos');
					    TiposIrAGestion();
					    $rootScope.editarTipo(data);
					})
					.fail(function (error) {
					    console.log(error);
					});
            }
        }

    });

});

// Funciones para asignar valores a los campos
function Set_Tipos_StrIdTipo(StrIdTipo_Tipos, deshabilitado) {
    $('#txtIdTipo').dxTextBox({ value: StrIdTipo_Tipos, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Tipos_StrDescripcion(StrDescripcion_Tipos, deshabilitado) {
    $('#txtTipo_Descripcion').dxTextBox({ value: StrDescripcion_Tipos, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Tipos_StrConcepto(StrConcepto_Tipos, deshabilitado) {
    $('#txtMaestroTipo_Concepto').dxLookup({ value: StrConcepto_Tipos, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

//Gestionar consulta y edición
function TiposIrAConsulta() {
    $("#PnlGridTipos").show();
    $("#PnlGestionTipos").hide();
}

function TiposIrAGestion() {
    $("#PnlGridTipos").hide();
    $("#PnlGestionTipos").show();
}
