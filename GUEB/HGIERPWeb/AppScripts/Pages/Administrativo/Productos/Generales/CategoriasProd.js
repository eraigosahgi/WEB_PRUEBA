
//DevExpress.localization.locale(navigator.language);

var CategoriasProd = [];
var Agregar = false;
var Editar = false;
var Eliminar = false;
var CodigoCategoriasProdGlobal;
//MODIFICAR CODIGO DE PERMISO SEGUN EL CASO
var codpermiso_CategoriasProd = "2310118";

CategoriasProd_Storage = [];
AlmacenCategoriasProd = new DevExpress.data.ArrayStore({
    key: "StrIdCategoria",
    data: CategoriasProd_Storage
});

app.controller('ConsultaCategoriasProdController', function ConsultaCategoriasProdController($scope, $rootScope, $location, SrvCategoriasProd, SrvComboTabla) {

    Maestro_CategoriasProd_Obtener();

    function Maestro_CategoriasProd_Obtener() {

        $("#gridCategoriasProd").dxDataGrid({});
        CategoriasProd_Storage = [];
        AlmacenCategoriasProd = new DevExpress.data.ArrayStore({
            key: "StrIdCategoria",
            data: CategoriasProd_Storage,
            onPush: function (changes) {
                $("#gridCategoriasProd").dxDataGrid("instance").refresh();
            },
        });
        SrvCategoriasProd.Obtener().then(function (response) {
            $rootScope.consultarCategoriasProd(response);
        });
    }

    $scope.CodigoCategoriasProd;
    //Consultar CategoriasProd
    $rootScope.consultarCategoriasProd = function (data) {

        Agregar = data.Ingresar;
        Editar = data.Editar;
        Eliminar = data.Eliminar;

        data = data.Datos;
        CategoriasProd = data;
        $rootScope.cargarCategoriasProd(CategoriasProd);
        $("#gridCategoriasProd").dxDataGrid({
            dataSource: {
                store: AlmacenCategoriasProd,
                reshapeOnPush: true,
                pushAggregationTimeout: 100,
            },
            "export": {
                enabled: true,
                fileName: "CategoriasProd",
                id: "BtnExportar",
                allowExportSelectedData: false, texts: { exportAll: "Exportar a Excel" }
            },
            rowAlternationEnabled: true,
            showRowLines: true,
            showColumnLines: true,
            showBorders: true,
            focusedRowEnabled: true,
            key: ["StrIdCategoria"],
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
                            Maestro_CategoriasProd_Obtener();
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
				            CategoriasProdIrAGestion();
				            $rootScope.nuevaCategoriasProd();
				        }
				    }
				})
            },
            onFocusedRowChanged: function (e) {
                try {
                    CodigoCategoriasProdGlobal = e.row.key;
                } catch (e) {
                    $("#gridCategoriasProd").dxDataGrid("instance").refresh();
                }
            },
            columns: [
			    {
			        caption: "Gestión",
			        width: 100,
			        showInColumnChooser: false,
			        allowExporting: false,
			        cellTemplate: function (container, options) {

			            Editar = (Editar == true || Editar == "visibility") ? "visibility" : "hidden";
			            Eliminar = (Eliminar == true || Eliminar == "visibility") ? "visibility" : "hidden";

			            $("<div style='text-align: center;'>")
                            .append(
                                    $("<a style='color:#0f0f0f; scale: 1.2; padding: 0px 10px 0px 0px; display: inline-block; text-decoration: none;  margin-right:10px; visibility:visibility'  title='Ver' class='dx-link dx-link-edit dx-icon-info'></a>&nbsp;&nbsp; ").dxButton({
                                        elementAttr: { title: "Ver" },
                                        onClick: function () {
                                            CategoriasProdIrAGestion();
                                            var data =
                                            {
                                                StrIdCategoria: options.data.StrIdCategoria,
                                                StrDescripcion: options.data.StrDescripcion,
                                                StrIdCategoriaPadre: options.data.StrIdCategoriaPadre,
                                                IntEstado: options.data.IntEstado,
                                                IntMenu: options.data.IntMenu,
                                            };
                                            $rootScope.editarCategoriasProd(data, true);
                                        }
                                    }).removeClass("dx-button dx-button-normal dx-widget")
                            )
						    .append(
							    $("<a style='display: inline-block; scale: 1.2; padding: 0px 10px 0px 0px; text-decoration: none;  margin-right:10px; text-decoration: none; visibility:" + Editar + " '  title='Editar' class='dx-link dx-link-edit dx-icon-edit' ></a>&nbsp;&nbsp; ").dxButton({
							        elementAttr: { title: "Editar" },
							        onClick: function () {
							            CategoriasProdIrAGestion();
							            var data =
                                            {
                                                StrIdCategoria: options.data.StrIdCategoria,
                                                StrDescripcion: options.data.StrDescripcion,
                                                StrIdCategoriaPadre: options.data.StrIdCategoriaPadre,
                                                IntEstado: options.data.IntEstado,
                                                IntMenu: options.data.IntMenu,
                                            };
							            $rootScope.editarCategoriasProd(options.data);
							        }
							    }).removeClass("dx-button dx-button-normal dx-widget")
					    )
					    .append(
							    $("<a style='color:red; scale: 1.2; display: inline-block; text-decoration: none; visibility:" + Eliminar + "' class='dx-link dx-link-delete dx-icon-trash'></a>&nbsp;&nbsp;").dxButton({
							        elementAttr: { title: "Eliminar" },
							        onClick: function () {
							            //Eliminar
							            LoadSwalConfirm('error', 'Proceso', '¿Desea eliminar el registro ' + options.data.StrIdCategoria + '?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.EliminarCategoriasProd, options.data.StrIdCategoria);
							        }
							    }).removeClass("dx-button dx-button-normal dx-widget")
					    )
						    .append($(""))
						    .appendTo(container);
			        }
			    },
				{
				    caption: 'Código',
				    dataType: 'string',
				    dataField: 'StrIdCategoria'
				},
                {
                    caption: 'Descripción',
                    dataType: 'string',
                    dataField: 'StrDescripcion'
                },
                {
                    caption: 'Código Padre',
                    dataType: 'string',
                    dataField: 'StrIdCategoriaPadre',
                    lookup: {
                        dataSource: DevExpress.data.AspNet.createStore({
                            key: 'StrIdCategoria',
                            loadUrl: sessionStorage.getItem("RutaServicios") + 'api/CategoriasProd/Consultar?valida_permiso=false',
                            loadParams: { select: "['StrIdCategoria','StrDescripcion']" },
                            onBeforeSend: function (method, ajaxOptions) {
                                ajaxOptions.headers = {
                                    'Authorization': 'Bearer ' + sessionStorage.getItem("Token")
                                };
                            }
                        }),
                        valueExpr: 'StrIdCategoria',
                        displayExpr: 'StrIdCategoria'
                    }
                },
                {
                    caption: 'Estado',
                    dataType: 'boolean',
                    dataField: 'IntEstado'
                },
                {
                    caption: 'En Menu',
                    dataType: 'boolean',
                    dataField: 'IntMenu'
                },

            ]
        });
    }

    //Eliminar CategoriasProd
    $rootScope.EliminarCategoriasProd = function (CategoriasProd) {
        SrvCategoriasProd.Eliminar(CategoriasProd).then(function (data) {
            AlmacenCategoriasProd.push([{
                type: "remove",
                key: CategoriasProd
            }]);

            DevExpress.ui.notify("Registro eliminado con éxito", 'success', 3000);
        });
    }

    // Botón actualizar
    $("#BtnActualizarCategoriasProd").dxButton({
        icon: "refresh", elementAttr: { title: "Actualizar" },
        onClick: function (e) {
            Maestro_CategoriasProd_Obtener();
        }
    });

    //Carga los Datos al array
    $rootScope.cargarCategoriasProd = function (data) {
        if (data != "") {
            data.forEach(function (d) {
                CategoriasProd_Storage = d;
                AlmacenCategoriasProd.push([{ type: "insert", data: CategoriasProd_Storage }]);
            });
        }
        //$("#gridCategoriasProd").dxDataGrid("instance").refresh();
    }
});

//Controlador de gestión de la CategoriasProd
app.controller('GestionCategoriasProdController', function GestionCategoriasProdController($scope, $rootScope, $location, SrvCategoriasProd) {

    var Datos_CategoriasProd_StrIdCategoria,
        Datos_CategoriasProd_StrDescripcion,
        Datos_CategoriasProd_StrIdCategoriaPadre,
        Datos_CategoriasProd_IntEstado,
        Datos_CategoriasProd_IntMenu,


		Proceso = "Nuevo";

    var ValidarGestionCategoriasProd = "ValidarGestionCategoriasProd";
    $("#validacion_CategoriasProd").dxValidationSummary(
	{
	    validationGroup: ValidarGestionCategoriasProd
	});

    // Código
    $('#txtCategoriasProd_StrIdCategoria').dxTextBox({
        tabIndex: codpermiso_CategoriasProd + '0',
        label: "Código",
        accessKey: 'CategoriasProd_StrIdCategoria',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_CategoriasProd_StrIdCategoria = data.value;

            // Validar campo vacío
            if (Datos_CategoriasProd_StrIdCategoria == '' || Datos_CategoriasProd_StrIdCategoria == null || Datos_CategoriasProd_StrIdCategoria.length > 50) {
                $('#txtCategoriasProd_StrIdCategoria').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionCategoriasProd,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Código requerido.'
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
        //        MaestroExiste_v2(AlmacenCategoriasProd, 'StrIdCategoria', data.component._changedValue, 'CategoriasProd');
        //    }
        //}
    }).dxValidator({
        validationGroup: ValidarGestionCategoriasProd,
        validationRules: [
        {
            type: 'required',
            message: 'Código requerido.'
        },
        {
            type: "stringLength",
            max: 50,
            min: 1,
            message: "Código permite máximo 50 caracteres."
        }
        ]
    });

    $('#txtCategoriasProd_StrDescripcion').dxTextBox({
        tabIndex: codpermiso_CategoriasProd + '1',
        label: "Descripción",
        accessKey: 'CategoriasProd_StrDescripcion',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_CategoriasProd_StrDescripcion = data.value;

            // Validar campo vacío
            if (Datos_CategoriasProd_StrDescripcion == '' || Datos_CategoriasProd_StrDescripcion == null || Datos_CategoriasProd_StrIdCategoria.length > 256) {
                $('#txtCategoriasProd_StrDescripcion').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionCategoriasProd,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Descripción requerida.'
                    },
                    {
                        type: "stringLength",
                        max: 256,
                        min: 1,
                        message: "Descripción permite máximo 256 caracteres."
                    }
                    ]
                });
            }
        },
    }).dxValidator({
        validationGroup: ValidarGestionCategoriasProd,
        validationRules: [
        {
            type: 'required',
            message: 'Descripción requerida.'
        },
        {
            type: "stringLength",
            max: 256,
            min: 1,
            message: "Descripción permite máximo 256 caracteres."
        }
        ]
    });

    CargarListaLookup("/api/CategoriasProd/ConsultarNew?valida_permiso=false", "txtMaestroCategorias_CodigoPadre", "", "StrIdCategoria", "StrDescripcion");
    $("#txtMaestroCategorias_CodigoPadre").dxLookup({
        tabIndex: codpermiso_CategoriasProd + '2',
        label: "Código Padre",
        placeholder: '',
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (data) {
            Datos_CategoriasProd_StrIdCategoriaPadre = data.value;

            if (Datos_CategoriasProd_StrIdCategoriaPadre == '' || Datos_CategoriasProd_StrIdCategoriaPadre == null) {
                $('#txtMaestroCategorias_CodigoPadre').dxLookup({}).dxValidator({
                    validationGroup: ValidarGestionCategoriasProd,
                    validationRules: [{
                        type: "required",
                        message: "Código Padre requerido."
                    },
                    {
                        type: "stringLength",
                        max: 50,
                        min: 1,
                        message: "Código Padre permite máximo 50 caracteres."
                    }]
                });
            }
        },
        onClosed: function (data) {
            setTimeout(function () { $('#txtCategoriasProd_IntEstado').focus(); }, 100);
        },
    }).dxValidator({
        validationGroup: ValidarGestionCategoriasProd,
        validationRules: [{
            type: "required",
            message: "Código Padre requerido."
        },
        {
            type: "stringLength",
            max: 50,
            min: 1,
            message: "Código Padre permite máximo 50 caracteres."
        }]
    });

    $('#txtCategoriasProd_IntEstado').dxCheckBox({
        tabIndex: codpermiso_CategoriasProd + '3',
        text: "Estado",
        accessKey: 'CategoriasProd_IntEstado',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_CategoriasProd_IntEstado = data.value;

            // Validar campo vacío
            if (Datos_CategoriasProd_IntEstado == '' || Datos_CategoriasProd_IntEstado == null) {
                $('#txtCategoriasProd_IntEstado').dxCheckBox({}).dxValidator({
                    validationGroup: ValidarGestionCategoriasProd,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    //validationRules: [
                    //{
                    //    type: 'required',
                    //    message: 'Estado requerido.'
                    //},
                    //]
                });
            }
        },
    }).dxValidator({
        validationGroup: ValidarGestionCategoriasProd,
        validationRules: [
        {
            type: 'required',
            message: 'Estado requerido.'
        },
        ]
    });

    $('#txtCategoriasProd_IntMenu').dxCheckBox({
        tabIndex: codpermiso_CategoriasProd + '4',
        text: "En menu",
        accessKey: 'CategoriasProd_IntMenu',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_CategoriasProd_IntMenu = data.value;

            // Validar campo vacío
            if (Datos_CategoriasProd_IntMenu == '' || Datos_CategoriasProd_IntMenu == null) {
                $('#txtCategoriasProd_IntMenu').dxCheckBox({}).dxValidator({
                    validationGroup: ValidarGestionCategoriasProd,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    //validationRules: [
                    //{
                    //    type: 'required',
                    //    message: 'En Menu requerido.'
                    //},
                    //]
                });
            }
        },
    }).dxValidator({
        validationGroup: ValidarGestionCategoriasProd,
        validationRules: [
        {
            type: 'required',
            message: 'En Menu requerido.'
        },
        ]
    });



    // Botón Guardar
    $("#BtnGuardarCategoriasProd").dxButton({
        tabIndex: codpermiso_CategoriasProd + '5',
        icon: 'save',
        text: "Guardar",
        type: "default",
        validationGroup: ValidarGestionCategoriasProd,
        onClick: function (e) {
            // Validar campo vacío
            if (Datos_CategoriasProd_StrIdCategoria == '' || Datos_CategoriasProd_StrIdCategoria == null) {
                $('#txtCategoriasProd_StrIdCategoria').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionCategoriasProd,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Código requerido.'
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
            if (Datos_CategoriasProd_StrDescripcion == '' || Datos_CategoriasProd_StrDescripcion == null) {
                $('#txtCategoriasProd_StrDescripcion').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionCategoriasProd,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Descripción requerida.'
                    },
                    {
                        type: "stringLength",
                        max: 256,
                        min: 1,
                        message: "Descripción permite máximo 256 caracteres."
                    }
                    ]
                });
            }

            var result = e.validationGroup.validate();
            if (result.isValid) {
                GuardarCategoriasProd();
            }
        }
    });

    // Guardar CategoriasProd
    function GuardarCategoriasProd() {
        //Nuevo
        if (Proceso == "Nuevo") {

            var ObjCategoriasProd = ({
                StrIdCategoria: Datos_CategoriasProd_StrIdCategoria,
                StrDescripcion: Datos_CategoriasProd_StrDescripcion,
                StrIdCategoriaPadre: Datos_CategoriasProd_StrIdCategoriaPadre,
                IntEstado: Datos_CategoriasProd_IntEstado,
                IntMenu: Datos_CategoriasProd_IntMenu,

            });

            var existe_categ = MaestroExiste_v2(AlmacenCategoriasProd, 'StrIdCategoria', Datos_CategoriasProd_StrIdCategoria, 'CategoriasProd');

            if (!existe_categ) {
                SrvCategoriasProd.Guardar(ObjCategoriasProd).then(function (data) {
                    data = data.Datos;
                    var NuevaCategoriasProd = [{
                        StrIdCategoria: data.StrIdCategoria,
                        StrDescripcion: data.StrDescripcion,
                        StrIdCategoriaPadre: data.StrIdCategoriaPadre,
                        IntEstado: data.IntEstado,
                        IntMenu: data.IntMenu,

                    }];

                    CodigoCategoriasProdGlobal = data.StrIdCategoria;
                    $rootScope.cargarCategoriasProd(NuevaCategoriasProd);
                    FocoRegistro(data.StrIdCategoria);
                    //$("#gridCategoriasProd").dxDataGrid("instance").refresh();
                    //$("#gridCategoriasProd").dxDataGrid("instance").focus();

                    CategoriasProdIrAConsulta();
                    //LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
                    DevExpress.ui.notify("Registro almacenado con éxito", 'success', 3000);

                }, function (response) {
                    $('#CategoriasProd_StrIdCategoria').focus();
                });
            }
        }

        //Editar
        if (Proceso == "Editar") {

            var ObjCategoriasProd = ({
                StrIdCategoria: Datos_CategoriasProd_StrIdCategoria,
                StrDescripcion: Datos_CategoriasProd_StrDescripcion,
                StrIdCategoriaPadre: Datos_CategoriasProd_StrIdCategoriaPadre,
                IntEstado: Datos_CategoriasProd_IntEstado,
                IntMenu: Datos_CategoriasProd_IntMenu,

            });

            SrvCategoriasProd.Editar(ObjCategoriasProd, CodigoCategoriasProdGlobal).then(function (data) {
                data = data.Datos;
                var CategoriasProdActualizada = {
                    StrIdCategoria: data.StrIdCategoria,
                    StrDescripcion: data.StrDescripcion,
                    StrIdCategoriaPadre: data.StrIdCategoriaPadre,
                    IntEstado: data.IntEstado,
                    IntMenu: data.IntMenu,

                };

                //Si solo cambio datos de la CategoriasProd, entonces solo hacemos update
                AlmacenCategoriasProd.push([{
                    type: "update",
                    key: CodigoCategoriasProdGlobal,
                    data: CategoriasProdActualizada
                }]);

                CodigoCategoriasProdGlobal = data.StrIdCategoria;
                limpiarCategoriasProd();
                FocoRegistro(data.StrIdCategoria);
                //$("#gridCategoriasProd").dxDataGrid("instance").refresh();
                //$("#gridCategoriasProd").dxDataGrid("instance").focus();
                //LoadSwalBasic('success', 'Notificación', 'Registro actualizado correctamente.', 'btn btn-success', 'Aceptar');
                DevExpress.ui.notify("Registro actualizado con éxito", 'success', 3000);

                CategoriasProdIrAConsulta();
            }, function (response) {
                $('#CategoriasProd_StrIdCategoria').focus();
            });
        }

    }

    function FocoRegistro(registro) {
        setTimeout(function () {
            $("#gridCategoriasProd").dxDataGrid({ focusedRowKey: registro });
        }, 500);
    }

    //Nuevo
    $rootScope.nuevaCategoriasProd = function () {
        // Limpiar formulario
        limpiarCategoriasProd();

        Proceso = "Nuevo";

        $('input[accesskey="CategoriasProd_StrIdCategoria"]').attr('id', 'CategoriasProd_StrIdCategoria');
        $('#CategoriasProd_StrIdCategoria').focus();

    }

    //Editar
    $rootScope.editarCategoriasProd = function (data, solo_ver) {

        //Se agrega este proceso para validar si el usuario le dio ver o editar
        if (solo_ver == undefined) {
            solo_ver = false;
        }

        CodigoCategoriasProdGlobal = data.StrIdCategoria;
        //MODIFICAR EL SEGUNDO PARAMETRO SEGUN SEA EL CASO (BLOQUEO)
        Set_CategoriasProd_StrIdCategoria(data.StrIdCategoria, solo_ver);
        Set_CategoriasProd_StrDescripcion(data.StrDescripcion, solo_ver);
        Set_txtMaestroCategorias_CodigoPadre(data.StrIdCategoriaPadre, solo_ver);
        Set_CategoriasProd_IntEstado(data.IntEstado, solo_ver);
        Set_CategoriasProd_IntMenu(data.IntMenu, solo_ver);


        Proceso = "Editar";

        $("#txtCategoriasProd_StrIdCategoria").dxTextBox({ disabled: true });

        $("#BtnGuardarCategoriasProd").dxButton({
            visible: !solo_ver//Se agrega este proceso para validar si el usuario le dio ver o editar
        });

        //MODIFICAR "CONTROLADOR_CAMPO" por el campo siguiente que debe tener el focus al editar
        $('input[accesskey="CategoriasProd_StrDescripcion"]').attr('id', 'CategoriasProd_StrDescripcion');
        $('#CategoriasProd_StrDescripcion').focus();

    }

    // Función para limpiar el formulario de CategoriasProd
    limpiarCategoriasProd = function (data) {
        //AGREGAR EL PARAMETRO FALSE SI SE DESEA DESBLOQUEAR
        Set_CategoriasProd_StrIdCategoria('', false);
        Set_CategoriasProd_StrDescripcion('', false);
        Set_txtMaestroCategorias_CodigoPadre('', false);
        Set_CategoriasProd_IntEstado('', false);
        Set_CategoriasProd_IntMenu('', false);


        Proceso = "Nuevo";
        $('.validation-summary-errors').remove();
        $("#BtnGuardarCategoriasProd").dxButton({
            visible: true//Se agrega este proceso para validar si el usuario le dio ver o editar
        });
    }

    $("#BtnCancelarCategoriasProd").dxButton({
        tabIndex: codpermiso_CategoriasProd + '6',
        icon: "close",
        text: "Cerrar",
        type: "normal",
        onClick: function (e) {
            CategoriasProdIrAConsulta();
        }
    });

    document.addEventListener('keyup', function (evt) {
        //Validamos tecla F2 para actualizar
        if (evt.key == 'F2' && Editar == "visibility") {
            //Validamos si la clave primaria del maestro esta llena
            if (CodigoCategoriasProdGlobal != undefined && CodigoCategoriasProdGlobal != "") {
                AlmacenCategoriasProd.byKey(CodigoCategoriasProdGlobal).done(function (data) {
                    CategoriasProdIrAGestion();
                    $rootScope.editarCategoriasProd(data);
                }).fail(function (error) {
                    console.log(error);
                });
            }
        }
    });
});

// Funciones para asignar valores a los campos
function Set_CategoriasProd_StrIdCategoria(StrIdCategoria_CategoriasProd, deshabilitado) {
    $('#txtCategoriasProd_StrIdCategoria').dxTextBox({ value: StrIdCategoria_CategoriasProd, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_CategoriasProd_StrDescripcion(StrDescripcion_CategoriasProd, deshabilitado) {
    $('#txtCategoriasProd_StrDescripcion').dxTextBox({ value: StrDescripcion_CategoriasProd, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_txtMaestroCategorias_CodigoPadre(StrIdCategoriaPadre_CategoriasProd, deshabilitado) {
    $('#txtMaestroCategorias_CodigoPadre').dxLookup({ value: StrIdCategoriaPadre_CategoriasProd, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_CategoriasProd_IntEstado(IntEstado_CategoriasProd, deshabilitado) {
    $('#txtCategoriasProd_IntEstado').dxCheckBox({ value: IntEstado_CategoriasProd, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_CategoriasProd_IntMenu(IntMenu_CategoriasProd, deshabilitado) {
    $('#txtCategoriasProd_IntMenu').dxCheckBox({ value: IntMenu_CategoriasProd, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}



// Mostrar lista de CategoriasProd
function CategoriasProdIrAConsulta() {
    $("#PnlGridCategoriasProd").show();
    $("#PnlGestionCategoriasProd").hide();
}

// Mostrar formulario de gestión de CategoriasProd
function CategoriasProdIrAGestion() {
    $("#PnlGridCategoriasProd").hide();
    $("#PnlGestionCategoriasProd").show();
}
