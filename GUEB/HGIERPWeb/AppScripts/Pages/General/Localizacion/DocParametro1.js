
//DevExpress.localization.locale(navigator.language);

var DocParametro1 = [];
var Agregar = false;
var Editar = false;
var Eliminar = false;
var CodigoDocParametro1Global;
var codpermiso_DocParametro1 = "2640135";

DocParametro1_Storage = [];
AlmacenDocParametro1 = new DevExpress.data.ArrayStore({
    key: "StrIdCodigo",
    data: DocParametro1_Storage
});

app.controller('ConsultaDocParametro1Controller', function ConsultaDocParametro1Controller($scope, $rootScope, $location, SrvDocParametro1) {

    Maestro_DocParametro1_Obtener();

    function Maestro_DocParametro1_Obtener() {

        $("#gridDocParametro1").dxDataGrid({});
        DocParametro1_Storage = [];
        AlmacenDocParametro1 = new DevExpress.data.ArrayStore({
            key: "StrIdCodigo",
            data: DocParametro1_Storage,
            onPush: function (changes) {
                $("#gridDocParametro1").dxDataGrid("instance").refresh();
            },
        });

        SrvDocParametro1.Obtener().then(function (response) {
            $rootScope.consultarDocParametro1(response);
        });
    }

    $scope.CodigoDocParametro1;
    //Consultar DocParametro1
    $rootScope.consultarDocParametro1 = function (data) {

        Agregar = data.Ingresar;
        Editar = data.Editar;
        Eliminar = data.Eliminar;

        data = data.Datos;
        DocParametro1 = data;
        $rootScope.cargarDocParametro1(DocParametro1);
        $("#gridDocParametro1").dxDataGrid({
            dataSource: {
                store: AlmacenDocParametro1,
                reshapeOnPush: true,
                pushAggregationTimeout: 100,
            },
            "export": {
                enabled: true,
                fileName: "DocParametro1",
                id: "BtnExportar",
                allowExportSelectedData: false, texts: { exportAll: "Exportar a Excel" }
            },
            rowAlternationEnabled: true,
            showRowLines: true,
            showColumnLines: true,
            showBorders: true,
            focusedRowEnabled: true,
            key: ["StrIdCodigo"],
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
                            Maestro_DocParametro1_Obtener();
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
				            DocParametro1IrAGestion();
				            $rootScope.nuevaDocParametro1();
				        }
				    }
				})
            },
            onFocusedRowChanged: function (e) {
                try {
                    CodigoDocParametro1Global = e.row.key;
                } catch (e) {
                    $("#gridDocParametro1").dxDataGrid("instance").refresh();
                }
            },
            columns: [
			    {
			        caption: "Gestión",
			        width: 100,
			        showInColumnChooser: false,
			        allowExporting: false,
			        cellTemplate: function (container, options) {

                        Editar = (Editar == true || Editar == "inline-block") ? "inline-block" : "none";
                        Eliminar = (Eliminar == true || Eliminar == "inline-block") ? "inline-block" : "none";

			            $("<div style='display: flex; justify-content: space-around; flex-wrap: nowrap;'>")
                            .append(
                            $("<a style='scale: 1.2; text-decoration: none; margin-right:10px; display:inline-block' title='Ver' class='dx-link dx-link-edit dx-icon-info dx-ver-gestion'></a>&nbsp;&nbsp; ").dxButton({
                                    elementAttr: { title: "Ver" },
                                    onClick: function () {
      							        DocParametro1IrAGestion();
							            $rootScope.editarDocParametro1(options.data, true);
                                    }
                                }).removeClass("dx-button dx-button-normal dx-widget")
                            )
                        .append(
                            $("<a style='scale: 1.2; text-decoration: none;  margin-right:10px; display:" + Editar + " '  title='Editar' class='dx-link dx-link-edit dx-icon-edit' ></a>&nbsp;&nbsp; ").dxButton({
							hint: "Editar",
							onClick: function () {
							    DocParametro1IrAGestion();
							    $rootScope.editarDocParametro1(options.data);
							}
						}).removeClass("dx-button dx-button-normal dx-widget")
					    ).append(
                                $("<a style='scale: 1.2; text-decoration: none; display:" + Eliminar + "' class='dx-link dx-link-delete dx-icon-trash dx-eliminar-gestion'></a>&nbsp;&nbsp;").dxButton({
							    hint: "Eliminar",
							    onClick: function () {
							        //Eliminar
							        LoadSwalConfirm('error', 'Proceso', '¿Desea eliminar el registro ' + options.data.StrIdCodigo + '?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.EliminarDocParametro1, options.data.StrIdCodigo);
							    }
							}).removeClass("dx-button dx-button-normal dx-widget")
					    ).append($("")).appendTo(container);
			        }
			    },
				{
				    caption: 'Código',
				    dataField: 'StrIdCodigo',
				    width: 100,
				},
                {
                    caption: 'Descripción',
                    dataField: 'StrDescripcion'
                },
                {
                    caption: 'Tercero',
                    dataField: 'StrTercero',
                    visible: false,
                    //lookup: {
                    //    dataSource: DevExpress.data.AspNet.createStore({
                    //        key: 'StrIdTercero',
                    //        loadUrl: sessionStorage.getItem("RutaServicios") + '/api/Terceros/Obtener?valida_permiso=false',
                    //        onBeforeSend(method, ajaxOptions) {
                    //            ajaxOptions.headers = {
                    //                'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                    //            };
                    //        },
                    //    }),
                    //    valueExpr: 'StrIdTercero',
                    //    displayExpr: 'StrNombre',
                    //    searchExpr: ['StrIdTercero', 'StrNombre']
                    //},
                    //validationRules: [
                    //    {
                    //        type: 'required',
                    //        message: 'Tercero requerido(a)',
                    //    },
                    //    {
                    //        type: "stringLength",
                    //        max: 50,
                    //        min: 1,
                    //        message: "Tercero permite máximo 50 caracteres."
                    //    }
                    //],
                },
            ]
        });
    }

    //Eliminar DocParametro1
    $rootScope.EliminarDocParametro1 = function (DocParametro1) {
        SrvDocParametro1.Eliminar(DocParametro1).then(function (data) {
            AlmacenDocParametro1.push([{
                type: "remove",
                key: DocParametro1
            }]);

            DevExpress.ui.notify("Registro eliminado con éxito", 'success', 3000);
        });
    }

    // Botón actualizar
    $("#BtnActualizarDocParametro1").dxButton({
        icon: "refresh", elementAttr: { title: "Actualizar" },
        onClick: function (e) {
            Maestro_DocParametro1_Obtener();
        }
    });

    //Carga los Datos al array
    $rootScope.cargarDocParametro1 = function (data) {
        if (data != "") {
            data.forEach(function (d) {
                DocParametro1_Storage = d;
                AlmacenDocParametro1.push([{ type: "insert", data: DocParametro1_Storage }]);
            });
        }
        //$("#gridDocParametro1").dxDataGrid("instance").refresh();
    }
});

//Controlador de gestión de la DocParametro1
app.controller('GestionDocParametro1Controller', function GestionDocParametro1Controller($scope, $rootScope, $location, SrvComboTabla, SrvListaGenerica, SrvDocParametro1) {

    var Datos_DocParametro1_StrIdCodigo,
        Datos_DocParametro1_StrDescripcion,
        Datos_DocParametro1_StrTercero = '0',
		Proceso = "Nuevo";

    var ValidarGestionDocParametro1 = "ValidarGestionDocParametro1";
    $("#validacion_DocParametro1").dxValidationSummary(
	{
	    validationGroup: ValidarGestionDocParametro1
	});

    // Código
    $('#txtDocParametro1_StrIdCodigo').dxTextBox({
        label: "Código",
        tabIndex: codpermiso_DocParametro1 + '0',
        accessKey: 'DocParametro1_StrIdCodigo',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_DocParametro1_StrIdCodigo = data.value;

            // Validar campo vacío
            if (Datos_DocParametro1_StrIdCodigo == '' || Datos_DocParametro1_StrIdCodigo == null || Datos_DocParametro1_StrIdCodigo.length > 50) {
                $('#txtDocParametro1_StrIdCodigo').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionDocParametro1,
                    validationRules: [
                        {
                            type: 'required',
                            message: 'Código requerido(a)'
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
        //    if (Proceso == 'Nuevo') {
        //        MaestroExiste_v2(AlmacenDocParametro1, 'StrIdCodigo', data.component._changedValue, 'DocParametro1');
        //    }
        //}
    }).dxValidator({
        validationGroup: ValidarGestionDocParametro1,
        validationRules: [
            {
                type: 'required',
                message: 'Código requerido(a)'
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
    $('#txtDocParametro1_StrDescripcion').dxTextBox({
        label: "Descripción",
        tabIndex: codpermiso_DocParametro1 + '1',
        accessKey: 'DocParametro1_StrDescripcion',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_DocParametro1_StrDescripcion = data.value;

            // Validar campo vacío
            if (Datos_DocParametro1_StrDescripcion == '' || Datos_DocParametro1_StrDescripcion == null || Datos_DocParametro1_StrDescripcion.length > 50) {
                $('#txtDocParametro1_StrDescripcion').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionDocParametro1,
                    validationRules: [
                        {
                            type: 'required',
                            message: 'Descripción requerido(a)'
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
        },
    }).dxValidator({
        validationGroup: ValidarGestionDocParametro1,
        validationRules: [
            {
                type: 'required',
                message: 'Descripción requerido(a)'
            },
            {
                type: "stringLength",
                max: 50,
                min: 1,
                message: "Descripción permite máximo 50 caracteres."
            }
        ]
    });

    // Tercero
    //var listaDocParametro1_Tercero = CargarListaLookup("/api/Terceros/Obtener?valida_permiso=false", "txtDocParametro1_StrTercero", "Terceros", "StrIdTercero", "StrNombre", 26401352);
    //$('#txtDocParametro1_StrTercero').dxLookup({
    //    tabIndex: codpermiso_DocParametro1 + '2',
    //    dropDownOptions: {
    //        hideOnOutsideClick: true,
    //        showTitle: true,
    //    },
    //    accessKey: 'EstacionesPos_StrEstablecimiento',
    //    onValueChanged: function (data) {
    //        // Obtener valor campo
    //        Datos_DocParametro1_StrTercero = data.value;

    //        // Validar campo vacío
    //        if (Datos_DocParametro1_StrTercero == '' || Datos_DocParametro1_StrTercero == null) {
    //            $('#txtDocParametro1_StrTercero').dxLookup({}).dxValidator({
    //                validationGroup: ValidarGestionDocParametro1,
    //                validationRules: [
    //                    {
    //                        type: 'required',
    //                        message: 'Tercero requerido(a)'
    //                    }
    //                ]
    //            });
    //        }

    //        //Se obtiene el index actual
    //        var index = $("#txtDocParametro1_StrTercero").dxLookup("instance").option().tabIndex;
    //        envia_foco_al_siguiente_campo(Number(index));
    //    },
    //}).dxValidator({
    //    validationGroup: ValidarGestionDocParametro1,
    //    validationRules: [
    //        {
    //            type: 'required',
    //            message: 'Tercero requerido(a)'
    //        }
    //    ]
    //});

    // Botón Guardar
    $("#BtnGuardarDocParametro1").dxButton({
        tabIndex: codpermiso_DocParametro1 + '2',
        icon: 'save',
        text: "Guardar",
        type: "default",
        validationGroup: ValidarGestionDocParametro1,
        onClick: function (e) {
            // Validar campo vacío
            if (Datos_DocParametro1_StrIdCodigo == '' || Datos_DocParametro1_StrIdCodigo == null || Datos_DocParametro1_StrIdCodigo.length > 50) {
                $('#txtDocParametro1_StrIdCodigo').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionDocParametro1,
                    validationRules: [
                        {
                            type: 'required',
                            message: 'Código requerido(a)'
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
            if (Datos_DocParametro1_StrDescripcion == '' || Datos_DocParametro1_StrDescripcion == null || Datos_DocParametro1_StrDescripcion.length > 50) {
                $('#txtDocParametro1_StrDescripcion').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionDocParametro1,
                    validationRules: [
                        {
                            type: 'required',
                            message: 'Descripción requerido(a)'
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

            //// Validar campo vacío
            //if (Datos_DocParametro1_StrTercero == '' || Datos_DocParametro1_StrTercero == null || Datos_DocParametro1_StrTercero.length > 50) {
            //    $('#txtDocParametro1_StrTercero').dxLookup({}).dxValidator({
            //        validationGroup: ValidarGestionDocParametro1,
            //        validationRules: [
            //            {
            //                type: 'required',
            //                message: 'Tercero requerido(a)'
            //            },
            //            {
            //                type: "stringLength",
            //                max: 50,
            //                min: 1,
            //                message: "Tercero permite máximo 50 caracteres."
            //            }
            //        ]
            //    });
            //}

            var result = e.validationGroup.validate();
            if (result.isValid) {
                GuardarDocParametro1();
            }
        }
    });

    // Guardar DocParametro1
    function GuardarDocParametro1() {
        //Nuevo
        if (Proceso == "Nuevo") {
            var ObjDocParametro1 = ({
                StrIdCodigo: Datos_DocParametro1_StrIdCodigo,
                StrDescripcion: Datos_DocParametro1_StrDescripcion,
                StrTercero: Datos_DocParametro1_StrTercero,
            });

            var existe_docparam1 = MaestroExiste_v2(AlmacenDocParametro1, 'StrIdCodigo', Datos_DocParametro1_StrIdCodigo, 'DocParametro1');

            if (!existe_docparam1) {
                SrvDocParametro1.Guardar(ObjDocParametro1).then(function (data) {
                    data = data.Datos;
                    var NuevaDocParametro1 = [{
                        StrIdCodigo: data.StrIdCodigo,
                        StrDescripcion: data.StrDescripcion,
                        StrTercero: data.StrTercero,
                    }];

                    CodigoDocParametro1Global = data.StrIdCodigo;
                    $rootScope.cargarDocParametro1(NuevaDocParametro1);
                    FocoRegistro(data.StrIdCodigo);
                    DocParametro1IrAConsulta();

                    //LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
                    DevExpress.ui.notify("Registro almacenado con éxito", 'success', 3000);

                },
            function (response) {
                $('#DocParametro1_StrIdCodigo').focus();
            });
            }
        }

        //Editar
        if (Proceso == "Editar") {
            var ObjDocParametro1 = ({
                StrIdCodigo: Datos_DocParametro1_StrIdCodigo,
                StrDescripcion: Datos_DocParametro1_StrDescripcion,
                StrTercero: Datos_DocParametro1_StrTercero,
            });

            SrvDocParametro1.Editar(ObjDocParametro1, CodigoDocParametro1Global).then(function (data) {
                data = data.Datos;
                var DocParametro1Actualizada = {
                    StrIdCodigo: data.StrIdCodigo,
                    StrDescripcion: data.StrDescripcion,
                    StrTercero: data.StrTercero,
                };

                //Si solo cambio datos de la DocParametro1, entonces solo hacemos update
                AlmacenDocParametro1.push([{
                    type: "update",
                    key: CodigoDocParametro1Global,
                    data: DocParametro1Actualizada
                }]);

                CodigoDocParametro1Global = data.StrIdCodigo;
                limpiarDocParametro1();
                FocoRegistro(data.StrIdCodigo);
                DocParametro1IrAConsulta();

                //LoadSwalBasic('success', 'Notificación', 'Registro actualizado correctamente.', 'btn btn-success', 'Aceptar');
                DevExpress.ui.notify("Registro actualizado con éxito", 'success', 3000);
            }, function (response) {
                $('#DocParametro1_StrIdCodigo').focus();
            });
        }
    }

    function FocoRegistro(registro) {
        setTimeout(function () {
            $("#gridDocParametro1").dxDataGrid({ focusedRowKey: registro });
        }, 500);
    }

    //Nuevo
    $rootScope.nuevaDocParametro1 = function () {
        // Limpiar formulario
        limpiarDocParametro1();

        Proceso = "Nuevo";

        $('input[accesskey="DocParametro1_StrIdCodigo"]').attr('id', 'DocParametro1_StrIdCodigo');
        $('#DocParametro1_StrIdCodigo').focus();
    }

    //Editar
    $rootScope.editarDocParametro1 = function (data, solo_ver) {
        //Se agrega este proceso para validar si el usuario le dio ver o editar
        if (solo_ver == undefined) {
            solo_ver = false;
        }
        CodigoDocParametro1Global = data.StrIdCodigo;

        Set_DocParametro1_StrIdCodigo(data.StrIdCodigo, true);
        Set_DocParametro1_StrDescripcion(data.StrDescripcion, solo_ver);
        Set_DocParametro1_StrTercero(data.StrTercero, solo_ver);

        Proceso = "Editar";
        $('input[accesskey="DocParametro1_StrDescripcion"]').attr('id', 'DocParametro1_StrDescripcion');
        $('#DocParametro1_StrDescripcion').focus();

        $("#BtnGuardarDocParametro1").dxButton({
            visible: !solo_ver//Se agrega este proceso para validar si el usuario le dio ver o editar
        });
    }

    // Función para limpiar el formulario de DocParametro1
    limpiarDocParametro1 = function () {
        // Desbloquear campos
        Set_DocParametro1_StrIdCodigo('', false);
        Set_DocParametro1_StrDescripcion('', false);
        Set_DocParametro1_StrTercero('', false);

        Proceso = "Nuevo";
        $('.validation-summary-errors').remove();

        $("#BtnGuardarDocParametro1").dxButton({
            visible: true//Se agrega este proceso para validar si el usuario le dio ver o editar
        });
    }

    $("#BtnCancelarDocParametro1").dxButton({
        tabIndex: codpermiso_DocParametro1 + '4',
        icon: "close",
        text: "Cerrar",
        type: "normal",
        onClick: function (e) {
            DocParametro1IrAConsulta();
        }
    });

    document.addEventListener('keyup', function (evt) {
        //Validamos tecla F2 para actualizar
        if (evt.key == 'F2' && Editar == "visibility") {
            //Validamos si la clave primaria del maestro esta llena
            if (CodigoDocParametro1Global != undefined && CodigoDocParametro1Global != "") {
                AlmacenDocParametro1.byKey(CodigoDocParametro1Global).done(function (data) {
                    DocParametro1IrAGestion();
                    $rootScope.editarDocParametro1(data);
                }).fail(function (error) {
                    console.log(error);
                });
            }
        }
    });
});

// Funciones para asignar valores a los campos
function Set_DocParametro1_StrIdCodigo(StrIdCodigo_DocParametro1, deshabilitado) {
    $('#txtDocParametro1_StrIdCodigo').dxTextBox({ value: StrIdCodigo_DocParametro1, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_DocParametro1_StrDescripcion(StrDescripcion_DocParametro1, deshabilitado) {
    $('#txtDocParametro1_StrDescripcion').dxTextBox({ value: StrDescripcion_DocParametro1, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_DocParametro1_StrTercero(StrTercero_DocParametro1, deshabilitado) {
    $('#txtDocParametro1_StrTercero').dxLookup({ value: StrTercero_DocParametro1, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

// Mostrar lista de DocParametro1
function DocParametro1IrAConsulta() {
    $("#PnlGridDocParametro1").show();
    $("#PnlGestionDocParametro1").hide();
}

// Mostrar formulario de gestión de DocParametro1
function DocParametro1IrAGestion() {
    $("#PnlGridDocParametro1").hide();
    $("#PnlGestionDocParametro1").show();
}
