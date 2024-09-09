
//DevExpress.localization.locale(navigator.language);

var Caracteristicas = [];
var Agregar = false;
var Editar = false;
var Eliminar = false;
var CodigoCaracteristicasGlobal;
//MODIFICAR CODIGO DE PERMISO SEGUN EL CASO
var codpermiso_Caracteristicas = "23101111";

Caracteristicas_Storage = [];
AlmacenCaracteristicas = new DevExpress.data.ArrayStore({
    key: "IdSeguridad",
    data: Caracteristicas_Storage
});

app.controller('ConsultaCaracteristicasController', function ConsultaCaracteristicasController($scope, $rootScope, $location, SrvCaracteristicas) {

    Maestro_Caracteristicas_Obtener();

    function Maestro_Caracteristicas_Obtener() {

        $("#gridCaracteristicas").dxDataGrid({});
        Caracteristicas_Storage = [];
        AlmacenCaracteristicas = new DevExpress.data.ArrayStore({
            key: "IdSeguridad",
            data: Caracteristicas_Storage,
            onPush: function (changes) {
                $("#gridCaracteristicas").dxDataGrid("instance").refresh();
            },
        });
        SrvCaracteristicas.Obtener().then(function (response) {
            $rootScope.consultarCaracteristicas(response);
        });
    }

    $scope.CodigoCaracteristicas;
    //Consultar Caracteristicas
    $rootScope.consultarCaracteristicas = function (data) {

        Agregar = data.Ingresar;
        Editar = data.Editar;
        Eliminar = data.Eliminar;

        data = data.Datos;
        Caracteristicas = data;
        $rootScope.cargarCaracteristicas(Caracteristicas);
        $("#gridCaracteristicas").dxDataGrid({
            dataSource: {
                store: AlmacenCaracteristicas,
                reshapeOnPush: true,
                pushAggregationTimeout: 100,
            },
            "export": {
                enabled: true,
                fileName: "Caracteristicas",
                id: "BtnExportar",
                allowExportSelectedData: false, texts: { exportAll: "Exportar a Excel" }
            },
            rowAlternationEnabled: true,
            showRowLines: true,
            showColumnLines: true,
            showBorders: true,
            focusedRowEnabled: true,
            key: ["IdSeguridad"],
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
                            Maestro_Caracteristicas_Obtener();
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
				            CaracteristicasIrAGestion();
				            $rootScope.nuevaCaracteristicas();
				        }
				    }
				})
            },
            onFocusedRowChanged: function (e) {
                try {
                    CodigoCaracteristicasGlobal = e.row.key;
                } catch (e) {
                    $("#gridCaracteristicas").dxDataGrid("instance").refresh();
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
                                            CaracteristicasIrAGestion();
                                            var data =
                                            {
                                                StrIdCaracteristica: options.data.StrIdCaracteristica,
                                                StrLinea: options.data.StrLinea,
                                                IntItem: options.data.IntItem,
                                                StrDescripcion: options.data.StrDescripcion,
                                                IntCaracteristica: options.data.IntCaracteristica
                                            };
                                            $rootScope.editarCaracteristicas(data, true);
                                        }
                                    }).removeClass("dx-button dx-button-normal dx-widget")
                            )
						    .append(
							    $("<a style='display: inline-block; scale: 1.2; padding: 0px 10px 0px 0px; text-decoration: none;  margin-right:10px; text-decoration: none; visibility:" + Editar + " '  title='Editar' class='dx-link dx-link-edit dx-icon-edit' ></a>&nbsp;&nbsp; ").dxButton({
							        elementAttr: { title: "Editar" },
							        onClick: function () {
							            CaracteristicasIrAGestion();
							            $rootScope.editarCaracteristicas(options.data);
							        }
							    }).removeClass("dx-button dx-button-normal dx-widget")
					    )
					    .append(
							    $("<a style='color:red; scale: 1.2; display: inline-block; text-decoration: none; visibility:" + Eliminar + "' class='dx-link dx-link-delete dx-icon-trash'></a>&nbsp;&nbsp;").dxButton({
							        elementAttr: { title: "Eliminar" },
							        onClick: function () {
							            //Eliminar
							            LoadSwalConfirm('error', 'Proceso', '¿Desea eliminar el registro ' + options.data.StrIdCaracteristica + '?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.EliminarCaracteristicas, options.data.IdSeguridad);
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
				    dataField: 'StrIdCaracteristica'
				},
                {
                    caption: 'Descripción',
                    dataType: 'string',
                    dataField: 'StrDescripcion'
                },
                {
                    caption: 'Linea',
                    dataType: 'string',
                    dataField: 'StrLinea',
                    lookup: {
                        dataSource: DevExpress.data.AspNet.createStore({
                            key: 'StrIdLinea',
                            loadUrl: sessionStorage.getItem("RutaServicios") + '/api/Lineas/ConsultarNew?valida_permiso=false',
                            loadParams: { select: "['StrIdLinea','StrDescripcion']" },
                            onBeforeSend: function (method, ajaxOptions) {
                                ajaxOptions.headers = {
                                    'Authorization': 'Bearer ' + sessionStorage.getItem("Token")
                                };
                            }
                        }),
                        valueExpr: 'StrIdLinea',
                        displayExpr: 'StrIdLinea'
                    }
                },
                {
                    caption: 'Lista Chequeo',
                    dataType: 'number',
                    dataField: 'IntItem'
                },
                {
                    caption: 'Característica',
                    dataType: 'number',
                    dataField: 'IntCaracteristica',
                    lookup: {
                        dataSource: listaCaracteristicas,
                        valueExpr: 'ID',
                        displayExpr: 'ID'
                    }
                },
            ]
        });
    }

    //Eliminar Caracteristicas
    $rootScope.EliminarCaracteristicas = function (Caracteristicas) {
        SrvCaracteristicas.Eliminar(Caracteristicas).then(function (data) {
            AlmacenCaracteristicas.push([{
                type: "remove",
                key: Caracteristicas
            }]);

            DevExpress.ui.notify("Registro eliminado con éxito", 'success', 3000);        
        });
    }

    // Botón actualizar
    $("#BtnActualizarCaracteristicas").dxButton({
        icon: "refresh", elementAttr: { title: "Actualizar" },
        onClick: function (e) {
            Maestro_Caracteristicas_Obtener();
        }
    });

    //Carga los Datos al array
    $rootScope.cargarCaracteristicas = function (data) {
        if (data != "") {
            data.forEach(function (d) {
                Caracteristicas_Storage = d;
                AlmacenCaracteristicas.push([{ type: "insert", data: Caracteristicas_Storage }]);
            });
        }
        //$("#gridCaracteristicas").dxDataGrid("instance").refresh();
    }
});

//Controlador de gestión de la Caracteristicas
app.controller('GestionCaracteristicasController', function GestionCaracteristicasController($scope, $rootScope, $location, SrvComboTabla, SrvListaGenerica, SrvCaracteristicas) {

    var Datos_Caracteristicas_StrIdCaracteristica,
        Datos_Caracteristicas_StrLinea,
        Datos_Caracteristicas_IntItem,
        Datos_Caracteristicas_StrDescripcion,
        Datos_Caracteristicas_IntCaracteristica,


		Proceso = "Nuevo";

    var ValidarGestionCaracteristicas = "ValidarGestionCaracteristicas";
    $("#validacion_Caracteristicas").dxValidationSummary(
	{
	    validationGroup: ValidarGestionCaracteristicas
	});

    // Código
    $('#txtCaracteristicas_StrIdCaracteristica').dxTextBox({
        tabIndex: codpermiso_Caracteristicas + '0',
        label: "Código",
        accessKey: 'Caracteristicas_StrIdCaracteristica',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Caracteristicas_StrIdCaracteristica = data.value;

            // Validar campo vacío
            if (Datos_Caracteristicas_StrIdCaracteristica == '' || Datos_Caracteristicas_StrIdCaracteristica == null || Datos_Caracteristicas_StrIdCaracteristica.length > 50) {
                $('#txtCaracteristicas_StrIdCaracteristica').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionCaracteristicas,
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
        //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
        //onFocusOut: function (data) {
        //    if (Proceso == 'Nuevo') {
        //        MaestroExiste_v2(AlmacenCaracteristicas, 'StrIdCaracteristica', data.component._changedValue, 'Caracteristicas');
        //    }
        //}
    }).dxValidator({
        validationGroup: ValidarGestionCaracteristicas,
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

    $('#txtCaracteristicas_StrDescripcion').dxTextBox({
        tabIndex: codpermiso_Caracteristicas + '1',
        label: "Descripción",
        accessKey: 'Caracteristicas_StrDescripcion',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Caracteristicas_StrDescripcion = data.value;

            // Validar campo vacío
            if (Datos_Caracteristicas_StrDescripcion == '' || Datos_Caracteristicas_StrDescripcion == null || Datos_Caracteristicas_StrDescripcion.length > 50) {
                $('#txtCaracteristicas_StrDescripcion').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionCaracteristicas,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Descripción requerida.'
                    },
                    {
                        type: "stringLength",
                        max: 50,
                        min: 1,
                        message: "Descipción permite máximo 50 caracteres."
                    }
                    ]
                });
            }
        },
    }).dxValidator({
        validationGroup: ValidarGestionCaracteristicas,
        validationRules: [
        {
            type: 'required',
            message: 'Descripción requerida.'
        },
        {
            type: "stringLength",
            max: 50,
            min: 1,
            message: "Descipción permite máximo 50 caracteres."
        }
        ]
    });

    CargarListaLookup("/api/Lineas/ConsultarNew?valida_permiso=false", "txtCaracteristicas_StrLinea", "", "StrIdLinea", "StrDescripcion");
    $("#txtCaracteristicas_StrLinea").dxLookup({
        tabIndex: codpermiso_Caracteristicas + '2',
        label: "Línea",
        accessKey: "txtCaracteristicas_StrLinea",
        placeholder: '',
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (data) {
            Datos_Caracteristicas_StrLinea = data.value;

            if (Datos_Caracteristicas_StrLinea == '' || Datos_Caracteristicas_StrLinea == null) {
                $('#txtCaracteristicas_StrLinea').dxLookup({}).dxValidator({
                    validationGroup: ValidarGestionCaracteristicas,
                    validationRules: [{
                        type: "required",
                        message: "Linea requerida."
                    },
                    {
                        type: "stringLength",
                        max: 50,
                        min: 1,
                        message: "Linea permite máximo 50 caracteres."
                    }]
                });
            }
        },
        onClosed: function (data) {
            setTimeout(function () { $('input[accesskey="txtCaracteristicas_IntItem"]').focus(); }, 100);
        },
    }).dxValidator({
        validationGroup: ValidarGestionCaracteristicas,
        validationRules: [{
            type: "required",
            message: "Linea requerida."
        },
        {
            type: "stringLength",
            max: 50,
            min: 1,
            message: "Linea permite máximo 50 caracteres."
        }]
    });

    $('#txtCaracteristicas_IntItem').dxTextBox({
        tabIndex: codpermiso_Caracteristicas + '3',
        label: "Lista Chequeo",
        accessKey: 'txtCaracteristicas_IntItem',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Caracteristicas_IntItem = data.value;

            // Validar campo vacío
            if (Datos_Caracteristicas_IntItem == '' || Datos_Caracteristicas_IntItem == null) {
                $('#txtCaracteristicas_IntItem').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionCaracteristicas,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Lista Chequeo requerida.'
                    },
                    ]
                });
            }
        },
    }).dxValidator({
        validationGroup: ValidarGestionCaracteristicas,
        validationRules: [
        {
            type: 'required',
            message: 'Lista Chequeo requerida.'
        },
        ]
    });

    CargarListaLookup("", "txtCaracteristicas_IntCaracteristica", "", "ID", "Descripcion");
    $('#txtCaracteristicas_IntCaracteristica').dxLookup({
        dropDownOptions: {
            showTitle: false,
        },
        items: listaCaracteristicas,
        placeholder: '[Vacío]',
        valueExpr: 'ID',
        displayExpr: 'Descripcion',
        tabIndex: codpermiso_Caracteristicas + '4',
        label: "Característica",
        accessKey: 'txtCaracteristicas_IntCaracteristica',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Caracteristicas_IntCaracteristica = data.value;
            // Validar campo vacío
            if (Datos_Caracteristicas_IntCaracteristica == '' || Datos_Caracteristicas_IntCaracteristica == null) {
                $('#txtCaracteristicas_IntCaracteristica').dxLookup({}).dxValidator({
                    validationGroup: ValidarGestionCaracteristicas,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Característica requerida.'
                    },
                    ]
                });
            }
        },
        onClosed: function (data) {
            setTimeout(function () { $('#BtnGuardarCaracteristicas').focus(); }, 100);
        },
    }).dxValidator({
        validationGroup: ValidarGestionCaracteristicas,
        validationRules: [
        {
            type: 'required',
            message: 'Característica requerida.'
        },
        ]
    });

    // Botón Guardar
    $("#BtnGuardarCaracteristicas").dxButton({
        tabIndex: codpermiso_Caracteristicas + '5',
        icon: 'save',
        text: "Guardar",
        type: "default",
        validationGroup: ValidarGestionCaracteristicas,
        onClick: function (e) {
            
            // Validar campo vacío
            if (Datos_Caracteristicas_StrIdCaracteristica == '' || Datos_Caracteristicas_StrIdCaracteristica == null || Datos_Caracteristicas_StrIdCaracteristica.length > 50) {
                $('#txtCaracteristicas_StrIdCaracteristica').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionCaracteristicas,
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
            if (Datos_Caracteristicas_StrDescripcion == '' || Datos_Caracteristicas_StrDescripcion == null || Datos_Caracteristicas_StrDescripcion.length > 50) {
                $('#txtCaracteristicas_StrDescripcion').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionCaracteristicas,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Descripción requerida.'
                    },
                    {
                        type: "stringLength",
                        max: 50,
                        min: 1,
                        message: "Descipción permite máximo 50 caracteres."
                    }
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_Caracteristicas_StrLinea == '' || Datos_Caracteristicas_StrLinea == null) {
                $('#txtCaracteristicas_StrLinea').dxLookup({}).dxValidator({
                    validationGroup: ValidarGestionCaracteristicas,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Linea requerida.'
                    },
                    {
                        type: "stringLength",
                        max: 50,
                        min: 1,
                        message: "Linea permite máximo 50 caracteres."
                    }
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_Caracteristicas_IntItem == '' || Datos_Caracteristicas_IntItem == null) {
                $('#txtCaracteristicas_IntItem').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionCaracteristicas,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Lista Chequeo requerida.'
                    },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_Caracteristicas_IntCaracteristica == '' || Datos_Caracteristicas_IntCaracteristica == null) {
                $('#txtCaracteristicas_IntCaracteristica').dxLookup({}).dxValidator({
                    validationGroup: ValidarGestionCaracteristicas,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Característica requerida.'
                    },
                    ]
                });
            }


            var result = e.validationGroup.validate();
            if (result.isValid) {
                GuardarCaracteristicas();
            }
        }
    });

    // Guardar Caracteristicas
    function GuardarCaracteristicas() {
        //Nuevo
        if (Proceso == "Nuevo") {

            var ObjCaracteristicas = ({
                StrIdCaracteristica: Datos_Caracteristicas_StrIdCaracteristica,
                StrLinea: Datos_Caracteristicas_StrLinea,
                IntItem: Datos_Caracteristicas_IntItem,
                StrDescripcion: Datos_Caracteristicas_StrDescripcion,
                IntCaracteristica: Datos_Caracteristicas_IntCaracteristica,

            });

            var existe_caract = MaestroExiste_v2(AlmacenCaracteristicas, 'StrIdCaracteristica', Datos_Caracteristicas_StrIdCaracteristica, 'Caracteristicas');


            if (!existe_caract) {
                SrvCaracteristicas.Guardar(ObjCaracteristicas).then(function (data) {
                data = data.Datos;
                var NuevaCaracteristicas = [{
                    StrIdCaracteristica: data.StrIdCaracteristica,
                    StrLinea: data.StrLinea,
                    IntItem: data.IntItem,
                    StrDescripcion: data.StrDescripcion,
                    IntCaracteristica: data.IntCaracteristica,
                    IdSeguridad: data.IdSeguridad
                }];

                CodigoCaracteristicasGlobal = data.IdSeguridad;
                $rootScope.cargarCaracteristicas(NuevaCaracteristicas);
                FocoRegistro(data.IdSeguridad);
                //$("#gridCaracteristicas").dxDataGrid("instance").refresh();
                //$("#gridCaracteristicas").dxDataGrid("instance").focus();

                CaracteristicasIrAConsulta();
                //LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
                DevExpress.ui.notify("Registro almacenado con éxito", 'success', 3000);
                }, function (response) {
			        $('#Caracteristicas_IdSeguridad').focus();
			    });
            }
        }

        //Editar
        if (Proceso == "Editar") {

            var ObjCaracteristicas = ({
                StrIdCaracteristica: Datos_Caracteristicas_StrIdCaracteristica,
                StrLinea: Datos_Caracteristicas_StrLinea,
                IntItem: Datos_Caracteristicas_IntItem,
                StrDescripcion: Datos_Caracteristicas_StrDescripcion,
                IntCaracteristica: Datos_Caracteristicas_IntCaracteristica,
                IdSeguridad: CodigoCaracteristicasGlobal
            });

            SrvCaracteristicas.Editar(ObjCaracteristicas, CodigoCaracteristicasGlobal).then(function (data) {
                data = data.Datos;
                var CaracteristicasActualizada = {
                    StrIdCaracteristica: data.StrIdCaracteristica,
                    StrLinea: data.StrLinea,
                    IntItem: data.IntItem,
                    StrDescripcion: data.StrDescripcion,
                    IntCaracteristica: data.IntCaracteristica,
                    IdSeguridad: data.IdSeguridad
                };

                //Si solo cambio datos de la Caracteristicas, entonces solo hacemos update
                AlmacenCaracteristicas.push([{
                    type: "update",
                    key: CodigoCaracteristicasGlobal,
                    data: CaracteristicasActualizada
                }]);

                CodigoCaracteristicasGlobal = data.IdSeguridad;
                limpiarCaracteristicas();
                FocoRegistro(data.IdSeguridad);
                //$("#gridCaracteristicas").dxDataGrid("instance").refresh();
                //$("#gridCaracteristicas").dxDataGrid("instance").focus();
                //LoadSwalBasic('success', 'Notificación', 'Registro actualizado correctamente.', 'btn btn-success', 'Aceptar');
                DevExpress.ui.notify("Registro actualizado con éxito", 'success', 3000);

                CaracteristicasIrAConsulta();
            }, function (response) {
                $('#Caracteristicas_IdSeguridad').focus();
            });
        }

    }

    function FocoRegistro(registro) {
        setTimeout(function () {
            $("#gridCaracteristicas").dxDataGrid({ focusedRowKey: registro });
        }, 500);
    }

    //Nuevo
    $rootScope.nuevaCaracteristicas = function () {
        // Limpiar formulario
        limpiarCaracteristicas();

        Proceso = "Nuevo";

        $('input[accesskey="Caracteristicas_StrIdCaracteristica"]').attr('id', 'Caracteristicas_StrIdCaracteristica');
        $('#Caracteristicas_StrIdCaracteristica').focus();

    }

    //Editar
    $rootScope.editarCaracteristicas = function (data, solo_ver) {
        //Se agrega este proceso para validar si el usuario le dio ver o editar
        if (solo_ver == undefined) {
            solo_ver = false;
        }
        CodigoCaracteristicasGlobal = data.IdSeguridad;
        //MODIFICAR EL SEGUNDO PARAMETRO SEGUN SEA EL CASO (BLOQUEO)
        Set_Caracteristicas_StrIdCaracteristica(data.StrIdCaracteristica, solo_ver);
        Set_Caracteristicas_StrLinea(data.StrLinea, solo_ver);
        Set_Caracteristicas_IntItem(data.IntItem, solo_ver);
        Set_Caracteristicas_StrDescripcion(data.StrDescripcion, solo_ver);
        Set_Caracteristicas_IntCaracteristica(data.IntCaracteristica, solo_ver);


        Proceso = "Editar";
        
        $("#txtCaracteristicas_StrIdCaracteristica").dxTextBox({ disabled: true });

        $("#BtnGuardarCaracteristicas").dxButton({
            visible: !solo_ver//Se agrega este proceso para validar si el usuario le dio ver o editar
        });

        //MODIFICAR "CONTROLADOR_CAMPO" por el campo siguiente que debe tener el focus al editar
        $('input[accesskey="Caracteristicas_StrDescripcion"]').attr('id', 'Caracteristicas_StrDescripcion');
        $('#Caracteristicas_StrDescripcion').focus();

    }

    // Función para limpiar el formulario de Caracteristicas
    limpiarCaracteristicas = function () {
        //AGREGAR EL PARAMETRO FALSE SI SE DESEA DESBLOQUEAR
        Set_Caracteristicas_StrIdCaracteristica('', false);
        Set_Caracteristicas_StrLinea('', false);
        Set_Caracteristicas_IntItem('', false);
        Set_Caracteristicas_StrDescripcion('', false);
        Set_Caracteristicas_IntCaracteristica('', false);


        Proceso = "Nuevo";
        $('.validation-summary-errors').remove();
        $("#BtnGuardarCaracteristicas").dxButton({
            visible: true//Se agrega este proceso para validar si el usuario le dio ver o editar
        });
    }

    $("#BtnCancelarCaracteristicas").dxButton({
        tabIndex: codpermiso_Caracteristicas + '6',
        icon: "close",
        text: "Cerrar",
        type: "normal",
        onClick: function (e) {
            CaracteristicasIrAConsulta();
        }
    });

    document.addEventListener('keyup', function (evt) {
        //Validamos tecla F2 para actualizar
        if (evt.key == 'F2' && Editar == "visibility") {
            //Validamos si la clave primaria del maestro esta llena
            if (CodigoCaracteristicasGlobal != undefined && CodigoCaracteristicasGlobal != "") {
                AlmacenCaracteristicas.byKey(CodigoCaracteristicasGlobal).done(function (data) {
                    CaracteristicasIrAGestion();
                    $rootScope.editarCaracteristicas(data);
                }).fail(function (error) {
                    console.log(error);
                });
            }
        }
    });
});

// Funciones para asignar valores a los campos
function Set_Caracteristicas_StrIdCaracteristica(StrIdCaracteristica_Caracteristicas, deshabilitado) {
    $('#txtCaracteristicas_StrIdCaracteristica').dxTextBox({ value: StrIdCaracteristica_Caracteristicas, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Caracteristicas_StrLinea(StrLinea_Caracteristicas, deshabilitado) {
    $('#txtCaracteristicas_StrLinea').dxLookup({ value: StrLinea_Caracteristicas, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Caracteristicas_IntItem(IntItem_Caracteristicas, deshabilitado) {
    $('#txtCaracteristicas_IntItem').dxTextBox({ value: IntItem_Caracteristicas, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Caracteristicas_StrDescripcion(StrDescripcion_Caracteristicas, deshabilitado) {
    $('#txtCaracteristicas_StrDescripcion').dxTextBox({ value: StrDescripcion_Caracteristicas, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Caracteristicas_IntCaracteristica(IntCaracteristica_Caracteristicas, deshabilitado) {
    $('#txtCaracteristicas_IntCaracteristica').dxLookup({ value: IntCaracteristica_Caracteristicas, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

const listaCaracteristicas = [{
    ID: 1,
    Descripcion: 'Característica 1',
}, {
    ID: 2,
    Descripcion: 'Característica 2',
}, {
    ID: 3,
    Descripcion: 'Característica 3',
}, {
    ID: 4,
    Descripcion: 'Característica 4',
}, {
    ID: 5,
    Descripcion: 'Característica 5',
}];

// Mostrar lista de Caracteristicas
function CaracteristicasIrAConsulta() {
    $("#PnlGridCaracteristicas").show();
    $("#PnlGestionCaracteristicas").hide();
}

// Mostrar formulario de gestión de Caracteristicas
function CaracteristicasIrAGestion() {
    $("#PnlGridCaracteristicas").hide();
    $("#PnlGestionCaracteristicas").show();
}
