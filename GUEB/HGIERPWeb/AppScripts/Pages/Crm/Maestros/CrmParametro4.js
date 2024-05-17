
//DevExpress.localization.locale(navigator.language);

var CrmParametro4 = [];
var Agregar = false;
var Editar = false;
var Eliminar = false;
var CodigoCrmParametro4Global;
var codpermiso_CrmParametro4 = "2710134";

CrmParametro4_Storage = [];
AlmacenCrmParametro4 = new DevExpress.data.ArrayStore({
    key: "IdSeguridad",
    data: CrmParametro4_Storage
});

app.controller('ConsultaCrmParametro4Controller', function ConsultaCrmParametro4Controller($scope, $rootScope, $location, SrvCrmParametro4) {

    Maestro_CrmParametro4_Obtener();

    function Maestro_CrmParametro4_Obtener() {

        $("#gridCrmParametro4").dxDataGrid({});
        CrmParametro4_Storage = [];
        AlmacenCrmParametro4 = new DevExpress.data.ArrayStore({
            key: "IdSeguridad",
            data: CrmParametro4_Storage,
            onPush: function (changes) {
                $("#gridCrmParametro4").dxDataGrid("instance").refresh();
            },
        });
        SrvCrmParametro4.Obtener().then(function (response) {
            $rootScope.consultarCrmParametro4(response);
        });
    }

    $scope.CodigoCrmParametro4;
    //Consultar CrmParametro4
    $rootScope.consultarCrmParametro4 = function (data) {

        Agregar = data.Ingresar;
        Editar = data.Editar;
        Eliminar = data.Eliminar;

        data = data.Datos;
        CrmParametro4 = data;
        $rootScope.cargarCrmParametro4(CrmParametro4);
        $("#gridCrmParametro4").dxDataGrid({
            dataSource: {
                store: AlmacenCrmParametro4,
                reshapeOnPush: true,
                pushAggregationTimeout: 100,
            },
            "export": {
                enabled: true,
                fileName: "CrmParametro4",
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
                            Maestro_CrmParametro4_Obtener();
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
				            CrmParametro4IrAGestion();
				            $rootScope.nuevaCrmParametro4();
				        }
				    }
				})
            },
            onFocusedRowChanged: function (e) {
                try {
                    CodigoCrmParametro4Global = e.row.key;
                } catch (e) {
                    $("#gridCrmParametro4").dxDataGrid("instance").refresh();
                }
            },
            columns: [
			    {
			        caption: "Gestión",
			        width: "auto",
			        showInColumnChooser: false,
			        allowExporting: false,
			        cellTemplate: function (container, options) {

			            Editar = (Editar == true || Editar == "visibility") ? "visibility" : "hidden";
			            Eliminar = (Eliminar == true || Eliminar == "visibility") ? "visibility" : "hidden";

			            $("<div>")
						    .append(
							    $("<a style='display: inline-block; text-decoration: none;  margin-right:10px; text-decoration: none; visibility:" + Editar + " '  title='Editar' class='dx-link dx-link-edit dx-icon-edit' ></a>&nbsp;&nbsp; ").dxButton({
							        elementAttr: { title: "Editar" },
							        onClick: function () {
							            CrmParametro4IrAGestion();
							            $rootScope.editarCrmParametro4(options.data);
							        }
							    }).removeClass("dx-button dx-button-normal dx-widget")
					    )
					    .append(
							    $("<a style='display: inline-block; text-decoration: none; visibility:" + Eliminar + "' class='dx-link dx-link-delete dx-icon-trash'></a>&nbsp;&nbsp;").dxButton({
							        elementAttr: { title: "Eliminar" },
							        elementAttr: { title: "Eliminar" },
							        onClick: function () {
							            //Eliminar
							            LoadSwalConfirm('error', 'Proceso', '¿Desea eliminar el registro ' + options.data.StrIdParametro + '?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.EliminarCrmParametro4, options.data.IdSeguridad);
							        }
							    }).removeClass("dx-button dx-button-normal dx-widget")
					    )
						    .append($(""))
						    .appendTo(container);
			        }
			    },
				{
				    caption: 'Código',
				    dataField: 'StrIdParametro'
				},
                {
                    caption: 'Parámetro',
                    dataField: 'StrParametro',
                    lookup: {
                	    dataSource: DevExpress.data.AspNet.createStore({
                	        key: 'StrIdParametro',
                	        loadUrl: sessionStorage.getItem("RutaServicios") + '/api/CrmParametro4/ConsultarNew?valida_permiso=false',
                	        loadParams: { select: "['StrIdParametro','StrDescripcion']" },
                	        onBeforeSend: function (method, ajaxOptions) {
                	            ajaxOptions.headers = {
                	                'Authorization': 'Bearer ' + sessionStorage.getItem("Token")
                	            };
                	        }
                	    }),
                	    valueExpr: 'StrIdParametro',
                	    displayExpr: 'StrDescripcion'
                	}
                },
                {
                    caption: 'Descripción',
                    dataField: 'StrDescripcion'
                },
                {
                    caption: 'Orden',
                    dataField: 'IntOrden'
                },
                {
                    caption: 'Fecha Inicial',
                    dataField: 'DatFechaInicial',
                    dataType: 'date',
                    format: "yyyy-MM-dd",
                    showInColumnChooser: false,
                    visible: false
                },
                {
                    caption: 'Fecha Final',
                    dataField: 'DatFechaFinal',
                    dataType: 'date',
                    format: "yyyy-MM-dd",
                    showInColumnChooser: false,
                    visible: false
                },

            ]
        });
    }

    //Eliminar CrmParametro4
    $rootScope.EliminarCrmParametro4 = function (CrmParametro4) {
        SrvCrmParametro4.Eliminar(CrmParametro4).then(function (data) {
            AlmacenCrmParametro4.push([{
                type: "remove",
                key: CrmParametro4
            }]);

            DevExpress.ui.notify("Registro eliminado con éxito", 'success', 3000);
        });
    }

    // Botón actualizar
    $("#BtnActualizarCrmParametro4").dxButton({
        icon: "refresh", elementAttr: { title: "Actualizar" },
        onClick: function (e) {
            Maestro_CrmParametro4_Obtener();
        }
    });

    //Carga los Datos al array
    $rootScope.cargarCrmParametro4 = function (data) {
        if (data != "") {
            data.forEach(function (d) {
                CrmParametro4_Storage = d;
                AlmacenCrmParametro4.push([{ type: "insert", data: CrmParametro4_Storage }]);
            });
        }
        //$("#gridCrmParametro4").dxDataGrid("instance").refresh();
    }
});

//Controlador de gestión de la CrmParametro4
app.controller('GestionCrmParametro4Controller', function GestionCrmParametro4Controller($scope, $rootScope, $location, SrvComboTabla, SrvListaGenerica, SrvCrmParametro4) {

    var Datos_CrmParametro4_StrIdParametro,
        Datos_CrmParametro4_StrParametro,
        Datos_CrmParametro4_StrDescripcion,
        Datos_CrmParametro4_IntOrden,
        Datos_CrmParametro4_DatFechaInicial,
        Datos_CrmParametro4_DatFechaFinal,
		Proceso = "Nuevo";

    var ValidarGestionCrmParametro4 = "ValidarGestionCrmParametro4";
    $("#validacion_CrmParametro4").dxValidationSummary(
	{
	    validationGroup: ValidarGestionCrmParametro4
	});

    // Código
    $('#txtCrmParametro4_StrIdParametro').dxTextBox({
        tabIndex: codpermiso_CrmParametro4 + '0',
        accessKey: 'CrmParametro4_StrIdParametro',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_CrmParametro4_StrIdParametro = data.value;

            // Validar campo vacío
            if (Datos_CrmParametro4_StrIdParametro == '' || Datos_CrmParametro4_StrIdParametro == null) {
                $('#txtCrmParametro4_StrIdParametro').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionCrmParametro4,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Código requerido(a)'
                    },
                    ]
                });
            }
        },
        //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
        onFocusOut: function (data) {
            if (Proceso == 'Nuevo') {
                MaestroExiste_v2(AlmacenCrmParametro4, 'StrIdParametro', data.component._changedValue, 'CrmParametro4');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionCrmParametro4,
        validationRules: [
        {
            type: 'required',
            message: 'Código requerido(a)'
        },
        ]
    });

    CargarListaLookup("api/CrmParametro4/ConsultarNew?valida_permiso=false", "txtCrmParametro4_StrParametro", "Parametro 4", "StrIdParametro", "StrDescripcion", codpermiso_Oportunidades);
    $('#txtCrmParametro4_StrParametro').dxLookup({
        tabIndex: codpermiso_CrmParametro4 + '2',
        accessKey: 'CrmParametro4_StrParametro',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_CrmParametro4_StrParametro = data.value;

            // Validar campo vacío
            if (Datos_CrmParametro4_StrParametro == '' || Datos_CrmParametro4_StrParametro == null) {
                $('#txtCrmParametro4_StrParametro').dxLookup({}).dxValidator({
                    validationGroup: ValidarGestionCrmParametro4,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Parámetro requerido(a)'
                    },
                    ]
                });
            }
        },
    }).dxValidator({
        validationGroup: ValidarGestionCrmParametro4,
        validationRules: [
        {
            type: 'required',
            message: 'Parámetro requerido(a)'
        },
        ]
    });

    $('#txtCrmParametro4_StrDescripcion').dxTextBox({
        tabIndex: codpermiso_CrmParametro4 + '1',
        accessKey: 'CrmParametro4_StrDescripcion',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_CrmParametro4_StrDescripcion = data.value;

            // Validar campo vacío
            if (Datos_CrmParametro4_StrDescripcion == '' || Datos_CrmParametro4_StrDescripcion == null) {
                $('#txtCrmParametro4_StrDescripcion').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionCrmParametro4,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Descripción requerido(a)'
                    },
                    ]
                });
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionCrmParametro4,
        validationRules: [
        {
            type: 'required',
            message: 'Descripción requerido(a)'
        },
        ]
    });

    $('#txtCrmParametro4_IntOrden').dxNumberBox({
        tabIndex: codpermiso_CrmParametro4 + '3',
        accessKey: 'CrmParametro4_IntOrden',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_CrmParametro4_IntOrden = data.value;
        },
    });

    //$('#txtCrmParametro4_DatFechaInicial').dxDateBox({
    //    tabIndex: codpermiso_CrmParametro4 + '4',
    //    accessKey: 'CrmParametro4_DatFechaInicial',
    //    dataType: "date",
    //    displayFormat: "yyyy-MM-dd",
    //    onValueChanged: function (data) {
    //        // Obtener valor campo
    //        Datos_CrmParametro4_DatFechaInicial = data.value;
    //    },
    //});

    //$('#txtCrmParametro4_DatFechaFinal').dxDateBox({
    //    tabIndex: codpermiso_CrmParametro4 + '5',
    //    accessKey: 'CrmParametro4_DatFechaFinal',
    //    dataType: "date",
    //    displayFormat: "yyyy-MM-dd",
    //    onValueChanged: function (data) {
    //        // Obtener valor campo
    //        Datos_CrmParametro4_DatFechaFinal = data.value;
    //    },
    //});

    // Botón Guardar
    $("#BtnGuardarCrmParametro4").dxButton({
        tabIndex: codpermiso_CrmParametro4 + '4',
        icon: 'save',
        text: "Guardar",
        type: "default",
        validationGroup: ValidarGestionCrmParametro4,
        onClick: function (e) {
            // Validar campo vacío
            if (Datos_CrmParametro4_StrIdParametro == '' || Datos_CrmParametro4_StrIdParametro == null) {
                $('#txtCrmParametro4_StrIdParametro').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionCrmParametro4,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Código requerido(a)'
                    },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_CrmParametro4_StrParametro == '' || Datos_CrmParametro4_StrParametro == null) {
                $('#txtCrmParametro4_StrParametro').dxLookup({}).dxValidator({
                    validationGroup: ValidarGestionCrmParametro4,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Párametro requerido(a)'
                    },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_CrmParametro4_StrDescripcion == '' || Datos_CrmParametro4_StrDescripcion == null) {
                $('#txtCrmParametro4_StrDescripcion').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionCrmParametro4,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Descripción requerido(a)'
                    },
                    ]
                });
            }

            var result = e.validationGroup.validate();
            if (result.isValid) {
                GuardarCrmParametro4();
            }
        }
    });

    // Guardar CrmParametro4
    function GuardarCrmParametro4() {
        //Nuevo
        if (Proceso == "Nuevo") {

            var ObjCrmParametro4 = ({
                StrIdParametro: Datos_CrmParametro4_StrIdParametro,
                StrParametro: Datos_CrmParametro4_StrParametro,
                StrDescripcion: Datos_CrmParametro4_StrDescripcion,
                IntOrden: Datos_CrmParametro4_IntOrden,
                DatFechaInicial: Datos_CrmParametro4_DatFechaInicial,
                DatFechaFinal: Datos_CrmParametro4_DatFechaFinal,

            });

            SrvCrmParametro4.Guardar(ObjCrmParametro4).then(function (data) {
                data = data.Datos;
                var NuevaCrmParametro4 = [{
                    StrIdParametro: data.StrIdParametro,
                    StrParametro: data.StrParametro,
                    StrDescripcion: data.StrDescripcion,
                    IntOrden: data.IntOrden,
                    DatFechaInicial: data.DatFechaInicial,
                    DatFechaFinal: data.DatFechaFinal,

                }];

                CodigoCrmParametro4Global = data.IdSeguridad;
                $rootScope.cargarCrmParametro4(NuevaCrmParametro4);
                FocoRegistro(data.IdSeguridad);
                //$("#gridCrmParametro4").dxDataGrid("instance").refresh();
                //$("#gridCrmParametro4").dxDataGrid("instance").focus();

                CrmParametro4IrAConsulta();
                LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
            }
			, function (response) {
			    $('#CrmParametro4_IdSeguridad').focus();
			}
			);
        }

        //Editar
        if (Proceso == "Editar") {

            var ObjCrmParametro4 = ({
                StrIdParametro: Datos_CrmParametro4_StrIdParametro,
                StrParametro: Datos_CrmParametro4_StrParametro,
                StrDescripcion: Datos_CrmParametro4_StrDescripcion,
                IntOrden: Datos_CrmParametro4_IntOrden,
                DatFechaInicial: Datos_CrmParametro4_DatFechaInicial,
                DatFechaFinal: Datos_CrmParametro4_DatFechaFinal,

            });

            SrvCrmParametro4.Editar(ObjCrmParametro4, CodigoCrmParametro4Global).then(function (data) {
                data = data.Datos;
                var CrmParametro4Actualizada = {
                    StrIdParametro: data.StrIdParametro,
                    StrParametro: data.StrParametro,
                    StrDescripcion: data.StrDescripcion,
                    IntOrden: data.IntOrden,
                    DatFechaInicial: data.DatFechaInicial,
                    DatFechaFinal: data.DatFechaFinal,

                };

                //Si solo cambio datos de la CrmParametro4, entonces solo hacemos update
                AlmacenCrmParametro4.push([{
                    type: "update",
                    key: CodigoCrmParametro4Global,
                    data: CrmParametro4Actualizada
                }]);

                CodigoCrmParametro4Global = data.IdSeguridad;
                limpiarCrmParametro4();
                FocoRegistro(data.IdSeguridad);
                //$("#gridCrmParametro4").dxDataGrid("instance").refresh();
                //$("#gridCrmParametro4").dxDataGrid("instance").focus();
                LoadSwalBasic('success', 'Notificación', 'Registro actualizado correctamente.', 'btn btn-success', 'Aceptar');

                CrmParametro4IrAConsulta();
            }, function (response) {
                $('#CrmParametro4_IdSeguridad').focus();
            });
        }

    }

    function FocoRegistro(registro) {
        setTimeout(function () {
            $("#gridCrmParametro4").dxDataGrid({ focusedRowKey: registro });
        }, 500);
    }

    //Nuevo
    $rootScope.nuevaCrmParametro4 = function () {
        // Limpiar formulario
        limpiarCrmParametro4();

        Proceso = "Nuevo";

        $('input[accesskey="CrmParametro4_StrIdParametro"]').attr('id', 'CrmParametro4_StrIdParametro');
        $('#CrmParametro4_StrIdParametro').focus();

    }

    //Editar
    $rootScope.editarCrmParametro4 = function (data) {
        CodigoCrmParametro4Global = data.IdSeguridad;
        //MODIFICAR EL SEGUNDO PARAMETRO SEGUN SEA EL CASO (BLOQUEO)
        Set_CrmParametro4_StrIdParametro(data.StrIdParametro, true);
        Set_CrmParametro4_StrParametro(data.StrParametro, false);
        Set_CrmParametro4_StrDescripcion(data.StrDescripcion, false);
        Set_CrmParametro4_IntOrden(data.IntOrden, false);
        Set_CrmParametro4_DatFechaInicial(data.DatFechaInicial, false);
        Set_CrmParametro4_DatFechaFinal(data.DatFechaFinal, false);


        Proceso = "Editar";

        //MODIFICAR "CONTROLADOR_CAMPO" por el campo siguiente que debe tener el focus al editar
        $('input[accesskey="CrmParametro4_StrParametro"]').attr('id', 'CrmParametro4_StrParametro');
        $('#CrmParametro4_StrParametro').focus();

    }

    // Función para limpiar el formulario de CrmParametro4
    limpiarCrmParametro4 = function () {
        //AGREGAR EL PARAMETRO FALSE SI SE DESEA DESBLOQUEAR
        Set_CrmParametro4_StrIdParametro('', false);
        Set_CrmParametro4_StrParametro('', false);
        Set_CrmParametro4_StrDescripcion('', false);
        Set_CrmParametro4_IntOrden('', false);
        Set_CrmParametro4_DatFechaInicial('', false);
        Set_CrmParametro4_DatFechaFinal('', false);


        Proceso = "Nuevo";
        $('.validation-summary-errors').remove();
    }

    $("#BtnCancelarCrmParametro4").dxButton({
        tabIndex: codpermiso_CrmParametro4 + '7',
        icon: "close",
        text: "Cerrar",
        type: "normal",
        onClick: function (e) {
            CrmParametro4IrAConsulta();
        }
    });

    document.addEventListener('keyup', function (evt) {
        //Validamos tecla F2 para actualizar
        if (evt.key == 'F2' && Editar == "visibility") {
            //Validamos si la clave primaria del maestro esta llena
            if (CodigoCrmParametro4Global != undefined && CodigoCrmParametro4Global != "") {
                AlmacenCrmParametro4.byKey(CodigoCrmParametro4Global).done(function (data) {
                    CrmParametro4IrAGestion();
                    $rootScope.editarCrmParametro4(data);
                }).fail(function (error) {
                    console.log(error);
                });
            }
        }
    });
});

// Funciones para asignar valores a los campos
function Set_CrmParametro4_StrIdParametro(StrIdParametro_CrmParametro4, deshabilitado) {
    $('#txtCrmParametro4_StrIdParametro').dxTextBox({ value: StrIdParametro_CrmParametro4, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_CrmParametro4_StrParametro(StrParametro_CrmParametro4, deshabilitado) {
    $('#txtCrmParametro4_StrParametro').dxLookup({ value: StrParametro_CrmParametro4, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_CrmParametro4_StrDescripcion(StrDescripcion_CrmParametro4, deshabilitado) {
    $('#txtCrmParametro4_StrDescripcion').dxTextBox({ value: StrDescripcion_CrmParametro4, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_CrmParametro4_IntOrden(IntOrden_CrmParametro4, deshabilitado) {
    $('#txtCrmParametro4_IntOrden').dxNumberBox({ value: IntOrden_CrmParametro4, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_CrmParametro4_DatFechaInicial(DatFechaInicial_CrmParametro4, deshabilitado) {
    $('#txtCrmParametro4_DatFechaInicial').dxDateBox({ value: DatFechaInicial_CrmParametro4, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_CrmParametro4_DatFechaFinal(DatFechaFinal_CrmParametro4, deshabilitado) {
    $('#txtCrmParametro4_DatFechaFinal').dxDateBox({ value: DatFechaFinal_CrmParametro4, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}



// Mostrar lista de CrmParametro4
function CrmParametro4IrAConsulta() {
    $("#PnlGridCrmParametro4").show();
    $("#PnlGestionCrmParametro4").hide();
}

// Mostrar formulario de gestión de CrmParametro4
function CrmParametro4IrAGestion() {
    $("#PnlGridCrmParametro4").hide();
    $("#PnlGestionCrmParametro4").show();
}
