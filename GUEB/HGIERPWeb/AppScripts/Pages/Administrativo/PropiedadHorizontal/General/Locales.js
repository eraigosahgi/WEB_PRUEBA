
//DevExpress.localization.locale(navigator.language);

var Locales = [];
var Agregar = false;
var Editar = false;
var Eliminar = false;
var CodigoLocalesGlobal;
//MODIFICAR CODIGO DE PERMISO SEGUN EL CASO
var codpermiso_Locales = "1";

Locales_Storage = [];
AlmacenLocales = new DevExpress.data.ArrayStore({
    key: "StrIdLocal",
    data: Locales_Storage
});

app.controller('ConsultaLocalesController', function ConsultaLocalesController($scope, $rootScope, $location, SrvLocales) {

    Maestro_Locales_Obtener();

    function Maestro_Locales_Obtener() {

        $("#gridLocales").dxDataGrid({});
        Locales_Storage = [];
        AlmacenLocales = new DevExpress.data.ArrayStore({
            key: "StrIdLocal",
            data: Locales_Storage,
            onPush: function (changes) {
                $("#gridLocales").dxDataGrid("instance").refresh();
            },
        });
        SrvLocales.Obtener().then(function (response) {
            $rootScope.consultarLocales(response);
        });
    }

    $scope.CodigoLocales;
    //Consultar Locales
    $rootScope.consultarLocales = function (data) {

        Agregar = data.Ingresar;
        Editar = data.Editar;
        Eliminar = data.Eliminar;

        data = data.Datos;
        Locales = data;
        $rootScope.cargarLocales(Locales);
        $("#gridLocales").dxDataGrid({
            dataSource: {
                store: AlmacenLocales,
                reshapeOnPush: true,
                pushAggregationTimeout: 100,
            },
            "export": {
                enabled: true,
                fileName: "Locales",
                id: "BtnExportar",
                allowExportSelectedData: false, texts: { exportAll: "Exportar a Excel" }
            },
            rowAlternationEnabled: true,
            showRowLines: true,
            showColumnLines: true,
            showBorders: true,
            focusedRowEnabled: true,
            key: ["StrIdLocal"],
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
                            Maestro_Locales_Obtener();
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
				            LocalesIrAGestion();
				            $rootScope.nuevaLocales();
				        }
				    }
				})
            },
            onFocusedRowChanged: function (e) {
                try {
                    CodigoLocalesGlobal = e.row.key;
                } catch (e) {
                    $("#gridLocales").dxDataGrid("instance").refresh();
                }
            },
            columns: [
			    {
			        caption: "Gestión",
			        width: 51,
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
							            LocalesIrAGestion();
							            $rootScope.editarLocales(options.data);
							        }
							    }).removeClass("dx-button dx-button-normal dx-widget")
					    )
					    .append(
							    $("<a style='display: inline-block; text-decoration: none; visibility:" + Eliminar + "' class='dx-link dx-link-delete dx-icon-trash'></a>&nbsp;&nbsp;").dxButton({
							        elementAttr: { title: "Eliminar" },
							        elementAttr: { title: "Eliminar" },
							        onClick: function () {
							            //Eliminar
							            LoadSwalConfirm('error', 'Proceso', '¿Desea eliminar el registro ' + options.data.StrIdLocal + '?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.EliminarLocales, options.data.StrIdLocal);
							        }
							    }).removeClass("dx-button dx-button-normal dx-widget")
					    )
						    .append($(""))
						    .appendTo(container);
			        }
			    },
				{
				    caption: 'StrIdLocal',
				    dataField: 'StrIdLocal'
				},
                {
                    caption: 'StrDescripcion',
                    dataField: 'StrDescripcion'
                },
                {
                    caption: 'IntTipoLocal',
                    dataField: 'IntTipoLocal'
                },
                {
                    caption: 'IntArea1',
                    dataField: 'IntArea1'
                },
                {
                    caption: 'IntArea2',
                    dataField: 'IntArea2'
                },
                {
                    caption: 'Matricula',
                    dataField: 'Matricula'
                },
                {
                    caption: 'StrPropietario',
                    dataField: 'StrPropietario'
                },
                {
                    caption: 'StrArrendatario',
                    dataField: 'StrArrendatario'
                },
                {
                    caption: 'StrAdministrador',
                    dataField: 'StrAdministrador'
                },
                {
                    caption: 'StrRepresentante',
                    dataField: 'StrRepresentante'
                },
                {
                    caption: 'StrDelegado',
                    dataField: 'StrDelegado'
                },
                {
                    caption: 'StrUbicacion',
                    dataField: 'StrUbicacion'
                },
                {
                    caption: 'StrCaracteristicas',
                    dataField: 'StrCaracteristicas'
                },
                {
                    caption: 'IntVotos',
                    dataField: 'IntVotos'
                },
                {
                    caption: 'IntCoef1',
                    dataField: 'IntCoef1'
                },
                {
                    caption: 'IntCoef2',
                    dataField: 'IntCoef2'
                },
                {
                    caption: 'IntCoef3',
                    dataField: 'IntCoef3'
                },
                {
                    caption: 'IntCoef4',
                    dataField: 'IntCoef4'
                },
                {
                    caption: 'IntCoef5',
                    dataField: 'IntCoef5'
                },
                {
                    caption: 'BloqueaIntereses',
                    dataField: 'BloqueaIntereses'
                },
                {
                    caption: 'BloqueaDF',
                    dataField: 'BloqueaDF'
                },
                {
                    caption: 'DiasSem1',
                    dataField: 'DiasSem1'
                },
                {
                    caption: 'DiasFest1',
                    dataField: 'DiasFest1'
                },
                {
                    caption: 'Dias1',
                    dataField: 'Dias1'
                },
                {
                    caption: 'Incentivo1',
                    dataField: 'Incentivo1'
                },
                {
                    caption: 'DiasSem2',
                    dataField: 'DiasSem2'
                },
                {
                    caption: 'DiasFest2',
                    dataField: 'DiasFest2'
                },
                {
                    caption: 'Dias2',
                    dataField: 'Dias2'
                },
                {
                    caption: 'Incentivo2',
                    dataField: 'Incentivo2'
                },
                {
                    caption: 'DiasSem3',
                    dataField: 'DiasSem3'
                },
                {
                    caption: 'DiasFest3',
                    dataField: 'DiasFest3'
                },
                {
                    caption: 'Dias3',
                    dataField: 'Dias3'
                },
                {
                    caption: 'Incentivo3',
                    dataField: 'Incentivo3'
                },
                {
                    caption: 'IntEstadoAsamblea',
                    dataField: 'IntEstadoAsamblea'
                },
                {
                    caption: 'IntFactor1',
                    dataField: 'IntFactor1'
                },

            ]
        });
    }

    //Eliminar Locales
    $rootScope.EliminarLocales = function (Locales) {
        SrvLocales.Eliminar(Locales).then(function (data) {
            AlmacenLocales.push([{
                type: "remove",
                key: Locales
            }]);

            DevExpress.ui.notify("Registro eliminado con éxito", 'success', 3000);
        });
    }

    // Botón actualizar
    $("#BtnActualizarLocales").dxButton({
        icon: "refresh", elementAttr: { title: "Actualizar" },
        onClick: function (e) {
            Maestro_Locales_Obtener();
        }
    });

    //Carga los Datos al array
    $rootScope.cargarLocales = function (data) {
        if (data != "") {
            data.forEach(function (d) {
                Locales_Storage = d;
                AlmacenLocales.push([{ type: "insert", data: Locales_Storage }]);
            });
        }
        //$("#gridLocales").dxDataGrid("instance").refresh();
    }
});

//Controlador de gestión de la Locales
app.controller('GestionLocalesController', function GestionLocalesController($scope, $rootScope, $location, SrvComboTabla, SrvListaGenerica, SrvLocales) {

    var Datos_Locales_StrIdLocal,
        Datos_Locales_StrDescripcion,
        Datos_Locales_IntTipoLocal,
        Datos_Locales_IntArea1,
        Datos_Locales_IntArea2,
        Datos_Locales_Matricula,
        Datos_Locales_StrPropietario,
        Datos_Locales_StrArrendatario,
        Datos_Locales_StrAdministrador,
        Datos_Locales_StrRepresentante,
        Datos_Locales_StrDelegado,
        Datos_Locales_StrUbicacion,
        Datos_Locales_StrCaracteristicas,
        Datos_Locales_IntVotos,
        Datos_Locales_IntCoef1,
        Datos_Locales_IntCoef2,
        Datos_Locales_IntCoef3,
        Datos_Locales_IntCoef4,
        Datos_Locales_IntCoef5,
        Datos_Locales_BloqueaIntereses,
        Datos_Locales_BloqueaDF,
        Datos_Locales_DiasSem1,
        Datos_Locales_DiasFest1,
        Datos_Locales_Dias1,
        Datos_Locales_Incentivo1,
        Datos_Locales_DiasSem2,
        Datos_Locales_DiasFest2,
        Datos_Locales_Dias2,
        Datos_Locales_Incentivo2,
        Datos_Locales_DiasSem3,
        Datos_Locales_DiasFest3,
        Datos_Locales_Dias3,
        Datos_Locales_Incentivo3,
        Datos_Locales_IntEstadoAsamblea,
        Datos_Locales_IntFactor1,


		Proceso = "Nuevo";

    var ValidarGestionLocales = "ValidarGestionLocales";
    $("#validacion_Locales").dxValidationSummary(
	{
	    validationGroup: ValidarGestionLocales
	});

    // Código
    $('#txtLocales_StrIdLocal').dxTextBox({
        tabIndex: codpermiso_Locales + '0',
        accessKey: 'Locales_StrIdLocal',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Locales_StrIdLocal = data.value;

            // Validar campo vacío
            if (Datos_Locales_StrIdLocal == '' || Datos_Locales_StrIdLocal == null) {
                $('#txtLocales_StrIdLocal').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionLocales,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'StrIdLocal requerido(a)'
                    },
                    ]
                });
            }
        },
        //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
        onFocusOut: function (data) {
            if (Proceso == 'Nuevo') {
                MaestroExiste_v2(AlmacenLocales, 'StrIdLocal', data.component._changedValue, 'Locales');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionLocales,
        validationRules: [
        {
            type: 'required',
            message: 'StrIdLocal requerido(a)'
        },
        ]
    });

    $('#txtLocales_StrDescripcion').dxTextBox({
        tabIndex: codpermiso_Locales + '1',
        accessKey: 'Locales_StrDescripcion',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Locales_StrDescripcion = data.value;

            // Validar campo vacío
            if (Datos_Locales_StrDescripcion == '' || Datos_Locales_StrDescripcion == null) {
                $('#txtLocales_StrDescripcion').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionLocales,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'StrDescripcion requerido(a)'
                    },
                    ]
                });
            }
        },
        //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
        onFocusOut: function (data) {
            if (Proceso == 'Nuevo') {
                MaestroExiste_v2(AlmacenLocales, 'StrDescripcion', data.component._changedValue, 'Locales');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionLocales,
        validationRules: [
        {
            type: 'required',
            message: 'StrDescripcion requerido(a)'
        },
        ]
    });

    $('#txtLocales_IntTipoLocal').dxTextBox({
        tabIndex: codpermiso_Locales + '2',
        accessKey: 'Locales_IntTipoLocal',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Locales_IntTipoLocal = data.value;

            // Validar campo vacío
            if (Datos_Locales_IntTipoLocal == '' || Datos_Locales_IntTipoLocal == null) {
                $('#txtLocales_IntTipoLocal').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionLocales,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'IntTipoLocal requerido(a)'
                    },
                    ]
                });
            }
        },
        //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
        onFocusOut: function (data) {
            if (Proceso == 'Nuevo') {
                MaestroExiste_v2(AlmacenLocales, 'IntTipoLocal', data.component._changedValue, 'Locales');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionLocales,
        validationRules: [
        {
            type: 'required',
            message: 'IntTipoLocal requerido(a)'
        },
        ]
    });

    $('#txtLocales_IntArea1').dxTextBox({
        tabIndex: codpermiso_Locales + '3',
        accessKey: 'Locales_IntArea1',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Locales_IntArea1 = data.value;

            // Validar campo vacío
            if (Datos_Locales_IntArea1 == '' || Datos_Locales_IntArea1 == null) {
                $('#txtLocales_IntArea1').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionLocales,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'IntArea1 requerido(a)'
                    },
                    ]
                });
            }
        },
        //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
        onFocusOut: function (data) {
            if (Proceso == 'Nuevo') {
                MaestroExiste_v2(AlmacenLocales, 'IntArea1', data.component._changedValue, 'Locales');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionLocales,
        validationRules: [
        {
            type: 'required',
            message: 'IntArea1 requerido(a)'
        },
        ]
    });

    $('#txtLocales_IntArea2').dxTextBox({
        tabIndex: codpermiso_Locales + '4',
        accessKey: 'Locales_IntArea2',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Locales_IntArea2 = data.value;

            // Validar campo vacío
            if (Datos_Locales_IntArea2 == '' || Datos_Locales_IntArea2 == null) {
                $('#txtLocales_IntArea2').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionLocales,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'IntArea2 requerido(a)'
                    },
                    ]
                });
            }
        },
        //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
        onFocusOut: function (data) {
            if (Proceso == 'Nuevo') {
                MaestroExiste_v2(AlmacenLocales, 'IntArea2', data.component._changedValue, 'Locales');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionLocales,
        validationRules: [
        {
            type: 'required',
            message: 'IntArea2 requerido(a)'
        },
        ]
    });

    $('#txtLocales_Matricula').dxTextBox({
        tabIndex: codpermiso_Locales + '5',
        accessKey: 'Locales_Matricula',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Locales_Matricula = data.value;

            // Validar campo vacío
            if (Datos_Locales_Matricula == '' || Datos_Locales_Matricula == null) {
                $('#txtLocales_Matricula').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionLocales,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Matricula requerido(a)'
                    },
                    ]
                });
            }
        },
        //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
        onFocusOut: function (data) {
            if (Proceso == 'Nuevo') {
                MaestroExiste_v2(AlmacenLocales, 'Matricula', data.component._changedValue, 'Locales');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionLocales,
        validationRules: [
        {
            type: 'required',
            message: 'Matricula requerido(a)'
        },
        ]
    });

    $('#txtLocales_StrPropietario').dxTextBox({
        tabIndex: codpermiso_Locales + '6',
        accessKey: 'Locales_StrPropietario',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Locales_StrPropietario = data.value;

            // Validar campo vacío
            if (Datos_Locales_StrPropietario == '' || Datos_Locales_StrPropietario == null) {
                $('#txtLocales_StrPropietario').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionLocales,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'StrPropietario requerido(a)'
                    },
                    ]
                });
            }
        },
        //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
        onFocusOut: function (data) {
            if (Proceso == 'Nuevo') {
                MaestroExiste_v2(AlmacenLocales, 'StrPropietario', data.component._changedValue, 'Locales');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionLocales,
        validationRules: [
        {
            type: 'required',
            message: 'StrPropietario requerido(a)'
        },
        ]
    });

    $('#txtLocales_StrArrendatario').dxTextBox({
        tabIndex: codpermiso_Locales + '7',
        accessKey: 'Locales_StrArrendatario',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Locales_StrArrendatario = data.value;

            // Validar campo vacío
            if (Datos_Locales_StrArrendatario == '' || Datos_Locales_StrArrendatario == null) {
                $('#txtLocales_StrArrendatario').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionLocales,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'StrArrendatario requerido(a)'
                    },
                    ]
                });
            }
        },
        //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
        onFocusOut: function (data) {
            if (Proceso == 'Nuevo') {
                MaestroExiste_v2(AlmacenLocales, 'StrArrendatario', data.component._changedValue, 'Locales');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionLocales,
        validationRules: [
        {
            type: 'required',
            message: 'StrArrendatario requerido(a)'
        },
        ]
    });

    $('#txtLocales_StrAdministrador').dxTextBox({
        tabIndex: codpermiso_Locales + '8',
        accessKey: 'Locales_StrAdministrador',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Locales_StrAdministrador = data.value;

            // Validar campo vacío
            if (Datos_Locales_StrAdministrador == '' || Datos_Locales_StrAdministrador == null) {
                $('#txtLocales_StrAdministrador').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionLocales,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'StrAdministrador requerido(a)'
                    },
                    ]
                });
            }
        },
        //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
        onFocusOut: function (data) {
            if (Proceso == 'Nuevo') {
                MaestroExiste_v2(AlmacenLocales, 'StrAdministrador', data.component._changedValue, 'Locales');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionLocales,
        validationRules: [
        {
            type: 'required',
            message: 'StrAdministrador requerido(a)'
        },
        ]
    });

    $('#txtLocales_StrRepresentante').dxTextBox({
        tabIndex: codpermiso_Locales + '9',
        accessKey: 'Locales_StrRepresentante',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Locales_StrRepresentante = data.value;

            // Validar campo vacío
            if (Datos_Locales_StrRepresentante == '' || Datos_Locales_StrRepresentante == null) {
                $('#txtLocales_StrRepresentante').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionLocales,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'StrRepresentante requerido(a)'
                    },
                    ]
                });
            }
        },
        //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
        onFocusOut: function (data) {
            if (Proceso == 'Nuevo') {
                MaestroExiste_v2(AlmacenLocales, 'StrRepresentante', data.component._changedValue, 'Locales');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionLocales,
        validationRules: [
        {
            type: 'required',
            message: 'StrRepresentante requerido(a)'
        },
        ]
    });

    $('#txtLocales_StrDelegado').dxTextBox({
        tabIndex: codpermiso_Locales + '10',
        accessKey: 'Locales_StrDelegado',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Locales_StrDelegado = data.value;

            // Validar campo vacío
            if (Datos_Locales_StrDelegado == '' || Datos_Locales_StrDelegado == null) {
                $('#txtLocales_StrDelegado').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionLocales,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'StrDelegado requerido(a)'
                    },
                    ]
                });
            }
        },
        //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
        onFocusOut: function (data) {
            if (Proceso == 'Nuevo') {
                MaestroExiste_v2(AlmacenLocales, 'StrDelegado', data.component._changedValue, 'Locales');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionLocales,
        validationRules: [
        {
            type: 'required',
            message: 'StrDelegado requerido(a)'
        },
        ]
    });

    $('#txtLocales_StrUbicacion').dxTextBox({
        tabIndex: codpermiso_Locales + '11',
        accessKey: 'Locales_StrUbicacion',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Locales_StrUbicacion = data.value;

            // Validar campo vacío
            if (Datos_Locales_StrUbicacion == '' || Datos_Locales_StrUbicacion == null) {
                $('#txtLocales_StrUbicacion').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionLocales,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'StrUbicacion requerido(a)'
                    },
                    ]
                });
            }
        },
        //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
        onFocusOut: function (data) {
            if (Proceso == 'Nuevo') {
                MaestroExiste_v2(AlmacenLocales, 'StrUbicacion', data.component._changedValue, 'Locales');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionLocales,
        validationRules: [
        {
            type: 'required',
            message: 'StrUbicacion requerido(a)'
        },
        ]
    });

    $('#txtLocales_StrCaracteristicas').dxTextBox({
        tabIndex: codpermiso_Locales + '12',
        accessKey: 'Locales_StrCaracteristicas',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Locales_StrCaracteristicas = data.value;

            // Validar campo vacío
            if (Datos_Locales_StrCaracteristicas == '' || Datos_Locales_StrCaracteristicas == null) {
                $('#txtLocales_StrCaracteristicas').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionLocales,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'StrCaracteristicas requerido(a)'
                    },
                    ]
                });
            }
        },
        //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
        onFocusOut: function (data) {
            if (Proceso == 'Nuevo') {
                MaestroExiste_v2(AlmacenLocales, 'StrCaracteristicas', data.component._changedValue, 'Locales');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionLocales,
        validationRules: [
        {
            type: 'required',
            message: 'StrCaracteristicas requerido(a)'
        },
        ]
    });

    $('#txtLocales_IntVotos').dxTextBox({
        tabIndex: codpermiso_Locales + '13',
        accessKey: 'Locales_IntVotos',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Locales_IntVotos = data.value;

            // Validar campo vacío
            if (Datos_Locales_IntVotos == '' || Datos_Locales_IntVotos == null) {
                $('#txtLocales_IntVotos').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionLocales,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'IntVotos requerido(a)'
                    },
                    ]
                });
            }
        },
        //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
        onFocusOut: function (data) {
            if (Proceso == 'Nuevo') {
                MaestroExiste_v2(AlmacenLocales, 'IntVotos', data.component._changedValue, 'Locales');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionLocales,
        validationRules: [
        {
            type: 'required',
            message: 'IntVotos requerido(a)'
        },
        ]
    });

    $('#txtLocales_IntCoef1').dxTextBox({
        tabIndex: codpermiso_Locales + '14',
        accessKey: 'Locales_IntCoef1',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Locales_IntCoef1 = data.value;

            // Validar campo vacío
            if (Datos_Locales_IntCoef1 == '' || Datos_Locales_IntCoef1 == null) {
                $('#txtLocales_IntCoef1').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionLocales,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'IntCoef1 requerido(a)'
                    },
                    ]
                });
            }
        },
        //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
        onFocusOut: function (data) {
            if (Proceso == 'Nuevo') {
                MaestroExiste_v2(AlmacenLocales, 'IntCoef1', data.component._changedValue, 'Locales');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionLocales,
        validationRules: [
        {
            type: 'required',
            message: 'IntCoef1 requerido(a)'
        },
        ]
    });

    $('#txtLocales_IntCoef2').dxTextBox({
        tabIndex: codpermiso_Locales + '15',
        accessKey: 'Locales_IntCoef2',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Locales_IntCoef2 = data.value;

            // Validar campo vacío
            if (Datos_Locales_IntCoef2 == '' || Datos_Locales_IntCoef2 == null) {
                $('#txtLocales_IntCoef2').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionLocales,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'IntCoef2 requerido(a)'
                    },
                    ]
                });
            }
        },
        //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
        onFocusOut: function (data) {
            if (Proceso == 'Nuevo') {
                MaestroExiste_v2(AlmacenLocales, 'IntCoef2', data.component._changedValue, 'Locales');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionLocales,
        validationRules: [
        {
            type: 'required',
            message: 'IntCoef2 requerido(a)'
        },
        ]
    });

    $('#txtLocales_IntCoef3').dxTextBox({
        tabIndex: codpermiso_Locales + '16',
        accessKey: 'Locales_IntCoef3',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Locales_IntCoef3 = data.value;

            // Validar campo vacío
            if (Datos_Locales_IntCoef3 == '' || Datos_Locales_IntCoef3 == null) {
                $('#txtLocales_IntCoef3').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionLocales,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'IntCoef3 requerido(a)'
                    },
                    ]
                });
            }
        },
        //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
        onFocusOut: function (data) {
            if (Proceso == 'Nuevo') {
                MaestroExiste_v2(AlmacenLocales, 'IntCoef3', data.component._changedValue, 'Locales');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionLocales,
        validationRules: [
        {
            type: 'required',
            message: 'IntCoef3 requerido(a)'
        },
        ]
    });

    $('#txtLocales_IntCoef4').dxTextBox({
        tabIndex: codpermiso_Locales + '17',
        accessKey: 'Locales_IntCoef4',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Locales_IntCoef4 = data.value;

            // Validar campo vacío
            if (Datos_Locales_IntCoef4 == '' || Datos_Locales_IntCoef4 == null) {
                $('#txtLocales_IntCoef4').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionLocales,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'IntCoef4 requerido(a)'
                    },
                    ]
                });
            }
        },
        //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
        onFocusOut: function (data) {
            if (Proceso == 'Nuevo') {
                MaestroExiste_v2(AlmacenLocales, 'IntCoef4', data.component._changedValue, 'Locales');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionLocales,
        validationRules: [
        {
            type: 'required',
            message: 'IntCoef4 requerido(a)'
        },
        ]
    });

    $('#txtLocales_IntCoef5').dxTextBox({
        tabIndex: codpermiso_Locales + '18',
        accessKey: 'Locales_IntCoef5',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Locales_IntCoef5 = data.value;

            // Validar campo vacío
            if (Datos_Locales_IntCoef5 == '' || Datos_Locales_IntCoef5 == null) {
                $('#txtLocales_IntCoef5').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionLocales,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'IntCoef5 requerido(a)'
                    },
                    ]
                });
            }
        },
        //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
        onFocusOut: function (data) {
            if (Proceso == 'Nuevo') {
                MaestroExiste_v2(AlmacenLocales, 'IntCoef5', data.component._changedValue, 'Locales');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionLocales,
        validationRules: [
        {
            type: 'required',
            message: 'IntCoef5 requerido(a)'
        },
        ]
    });

    $('#txtLocales_BloqueaIntereses').dxTextBox({
        tabIndex: codpermiso_Locales + '19',
        accessKey: 'Locales_BloqueaIntereses',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Locales_BloqueaIntereses = data.value;

            // Validar campo vacío
            if (Datos_Locales_BloqueaIntereses == '' || Datos_Locales_BloqueaIntereses == null) {
                $('#txtLocales_BloqueaIntereses').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionLocales,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'BloqueaIntereses requerido(a)'
                    },
                    ]
                });
            }
        },
        //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
        onFocusOut: function (data) {
            if (Proceso == 'Nuevo') {
                MaestroExiste_v2(AlmacenLocales, 'BloqueaIntereses', data.component._changedValue, 'Locales');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionLocales,
        validationRules: [
        {
            type: 'required',
            message: 'BloqueaIntereses requerido(a)'
        },
        ]
    });

    $('#txtLocales_BloqueaDF').dxTextBox({
        tabIndex: codpermiso_Locales + '20',
        accessKey: 'Locales_BloqueaDF',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Locales_BloqueaDF = data.value;

            // Validar campo vacío
            if (Datos_Locales_BloqueaDF == '' || Datos_Locales_BloqueaDF == null) {
                $('#txtLocales_BloqueaDF').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionLocales,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'BloqueaDF requerido(a)'
                    },
                    ]
                });
            }
        },
        //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
        onFocusOut: function (data) {
            if (Proceso == 'Nuevo') {
                MaestroExiste_v2(AlmacenLocales, 'BloqueaDF', data.component._changedValue, 'Locales');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionLocales,
        validationRules: [
        {
            type: 'required',
            message: 'BloqueaDF requerido(a)'
        },
        ]
    });

    $('#txtLocales_DiasSem1').dxTextBox({
        tabIndex: codpermiso_Locales + '21',
        accessKey: 'Locales_DiasSem1',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Locales_DiasSem1 = data.value;

            // Validar campo vacío
            if (Datos_Locales_DiasSem1 == '' || Datos_Locales_DiasSem1 == null) {
                $('#txtLocales_DiasSem1').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionLocales,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'DiasSem1 requerido(a)'
                    },
                    ]
                });
            }
        },
        //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
        onFocusOut: function (data) {
            if (Proceso == 'Nuevo') {
                MaestroExiste_v2(AlmacenLocales, 'DiasSem1', data.component._changedValue, 'Locales');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionLocales,
        validationRules: [
        {
            type: 'required',
            message: 'DiasSem1 requerido(a)'
        },
        ]
    });

    $('#txtLocales_DiasFest1').dxTextBox({
        tabIndex: codpermiso_Locales + '22',
        accessKey: 'Locales_DiasFest1',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Locales_DiasFest1 = data.value;

            // Validar campo vacío
            if (Datos_Locales_DiasFest1 == '' || Datos_Locales_DiasFest1 == null) {
                $('#txtLocales_DiasFest1').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionLocales,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'DiasFest1 requerido(a)'
                    },
                    ]
                });
            }
        },
        //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
        onFocusOut: function (data) {
            if (Proceso == 'Nuevo') {
                MaestroExiste_v2(AlmacenLocales, 'DiasFest1', data.component._changedValue, 'Locales');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionLocales,
        validationRules: [
        {
            type: 'required',
            message: 'DiasFest1 requerido(a)'
        },
        ]
    });

    $('#txtLocales_Dias1').dxTextBox({
        tabIndex: codpermiso_Locales + '23',
        accessKey: 'Locales_Dias1',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Locales_Dias1 = data.value;

            // Validar campo vacío
            if (Datos_Locales_Dias1 == '' || Datos_Locales_Dias1 == null) {
                $('#txtLocales_Dias1').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionLocales,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Dias1 requerido(a)'
                    },
                    ]
                });
            }
        },
        //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
        onFocusOut: function (data) {
            if (Proceso == 'Nuevo') {
                MaestroExiste_v2(AlmacenLocales, 'Dias1', data.component._changedValue, 'Locales');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionLocales,
        validationRules: [
        {
            type: 'required',
            message: 'Dias1 requerido(a)'
        },
        ]
    });

    $('#txtLocales_Incentivo1').dxTextBox({
        tabIndex: codpermiso_Locales + '24',
        accessKey: 'Locales_Incentivo1',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Locales_Incentivo1 = data.value;

            // Validar campo vacío
            if (Datos_Locales_Incentivo1 == '' || Datos_Locales_Incentivo1 == null) {
                $('#txtLocales_Incentivo1').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionLocales,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Incentivo1 requerido(a)'
                    },
                    ]
                });
            }
        },
        //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
        onFocusOut: function (data) {
            if (Proceso == 'Nuevo') {
                MaestroExiste_v2(AlmacenLocales, 'Incentivo1', data.component._changedValue, 'Locales');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionLocales,
        validationRules: [
        {
            type: 'required',
            message: 'Incentivo1 requerido(a)'
        },
        ]
    });

    $('#txtLocales_DiasSem2').dxTextBox({
        tabIndex: codpermiso_Locales + '25',
        accessKey: 'Locales_DiasSem2',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Locales_DiasSem2 = data.value;

            // Validar campo vacío
            if (Datos_Locales_DiasSem2 == '' || Datos_Locales_DiasSem2 == null) {
                $('#txtLocales_DiasSem2').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionLocales,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'DiasSem2 requerido(a)'
                    },
                    ]
                });
            }
        },
        //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
        onFocusOut: function (data) {
            if (Proceso == 'Nuevo') {
                MaestroExiste_v2(AlmacenLocales, 'DiasSem2', data.component._changedValue, 'Locales');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionLocales,
        validationRules: [
        {
            type: 'required',
            message: 'DiasSem2 requerido(a)'
        },
        ]
    });

    $('#txtLocales_DiasFest2').dxTextBox({
        tabIndex: codpermiso_Locales + '26',
        accessKey: 'Locales_DiasFest2',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Locales_DiasFest2 = data.value;

            // Validar campo vacío
            if (Datos_Locales_DiasFest2 == '' || Datos_Locales_DiasFest2 == null) {
                $('#txtLocales_DiasFest2').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionLocales,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'DiasFest2 requerido(a)'
                    },
                    ]
                });
            }
        },
        //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
        onFocusOut: function (data) {
            if (Proceso == 'Nuevo') {
                MaestroExiste_v2(AlmacenLocales, 'DiasFest2', data.component._changedValue, 'Locales');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionLocales,
        validationRules: [
        {
            type: 'required',
            message: 'DiasFest2 requerido(a)'
        },
        ]
    });

    $('#txtLocales_Dias2').dxTextBox({
        tabIndex: codpermiso_Locales + '27',
        accessKey: 'Locales_Dias2',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Locales_Dias2 = data.value;

            // Validar campo vacío
            if (Datos_Locales_Dias2 == '' || Datos_Locales_Dias2 == null) {
                $('#txtLocales_Dias2').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionLocales,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Dias2 requerido(a)'
                    },
                    ]
                });
            }
        },
        //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
        onFocusOut: function (data) {
            if (Proceso == 'Nuevo') {
                MaestroExiste_v2(AlmacenLocales, 'Dias2', data.component._changedValue, 'Locales');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionLocales,
        validationRules: [
        {
            type: 'required',
            message: 'Dias2 requerido(a)'
        },
        ]
    });

    $('#txtLocales_Incentivo2').dxTextBox({
        tabIndex: codpermiso_Locales + '28',
        accessKey: 'Locales_Incentivo2',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Locales_Incentivo2 = data.value;

            // Validar campo vacío
            if (Datos_Locales_Incentivo2 == '' || Datos_Locales_Incentivo2 == null) {
                $('#txtLocales_Incentivo2').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionLocales,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Incentivo2 requerido(a)'
                    },
                    ]
                });
            }
        },
        //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
        onFocusOut: function (data) {
            if (Proceso == 'Nuevo') {
                MaestroExiste_v2(AlmacenLocales, 'Incentivo2', data.component._changedValue, 'Locales');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionLocales,
        validationRules: [
        {
            type: 'required',
            message: 'Incentivo2 requerido(a)'
        },
        ]
    });

    $('#txtLocales_DiasSem3').dxTextBox({
        tabIndex: codpermiso_Locales + '29',
        accessKey: 'Locales_DiasSem3',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Locales_DiasSem3 = data.value;

            // Validar campo vacío
            if (Datos_Locales_DiasSem3 == '' || Datos_Locales_DiasSem3 == null) {
                $('#txtLocales_DiasSem3').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionLocales,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'DiasSem3 requerido(a)'
                    },
                    ]
                });
            }
        },
        //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
        onFocusOut: function (data) {
            if (Proceso == 'Nuevo') {
                MaestroExiste_v2(AlmacenLocales, 'DiasSem3', data.component._changedValue, 'Locales');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionLocales,
        validationRules: [
        {
            type: 'required',
            message: 'DiasSem3 requerido(a)'
        },
        ]
    });

    $('#txtLocales_DiasFest3').dxTextBox({
        tabIndex: codpermiso_Locales + '30',
        accessKey: 'Locales_DiasFest3',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Locales_DiasFest3 = data.value;

            // Validar campo vacío
            if (Datos_Locales_DiasFest3 == '' || Datos_Locales_DiasFest3 == null) {
                $('#txtLocales_DiasFest3').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionLocales,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'DiasFest3 requerido(a)'
                    },
                    ]
                });
            }
        },
        //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
        onFocusOut: function (data) {
            if (Proceso == 'Nuevo') {
                MaestroExiste_v2(AlmacenLocales, 'DiasFest3', data.component._changedValue, 'Locales');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionLocales,
        validationRules: [
        {
            type: 'required',
            message: 'DiasFest3 requerido(a)'
        },
        ]
    });

    $('#txtLocales_Dias3').dxTextBox({
        tabIndex: codpermiso_Locales + '31',
        accessKey: 'Locales_Dias3',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Locales_Dias3 = data.value;

            // Validar campo vacío
            if (Datos_Locales_Dias3 == '' || Datos_Locales_Dias3 == null) {
                $('#txtLocales_Dias3').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionLocales,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Dias3 requerido(a)'
                    },
                    ]
                });
            }
        },
        //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
        onFocusOut: function (data) {
            if (Proceso == 'Nuevo') {
                MaestroExiste_v2(AlmacenLocales, 'Dias3', data.component._changedValue, 'Locales');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionLocales,
        validationRules: [
        {
            type: 'required',
            message: 'Dias3 requerido(a)'
        },
        ]
    });

    $('#txtLocales_Incentivo3').dxTextBox({
        tabIndex: codpermiso_Locales + '32',
        accessKey: 'Locales_Incentivo3',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Locales_Incentivo3 = data.value;

            // Validar campo vacío
            if (Datos_Locales_Incentivo3 == '' || Datos_Locales_Incentivo3 == null) {
                $('#txtLocales_Incentivo3').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionLocales,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Incentivo3 requerido(a)'
                    },
                    ]
                });
            }
        },
        //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
        onFocusOut: function (data) {
            if (Proceso == 'Nuevo') {
                MaestroExiste_v2(AlmacenLocales, 'Incentivo3', data.component._changedValue, 'Locales');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionLocales,
        validationRules: [
        {
            type: 'required',
            message: 'Incentivo3 requerido(a)'
        },
        ]
    });

    $('#txtLocales_IntEstadoAsamblea').dxTextBox({
        tabIndex: codpermiso_Locales + '33',
        accessKey: 'Locales_IntEstadoAsamblea',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Locales_IntEstadoAsamblea = data.value;

            // Validar campo vacío
            if (Datos_Locales_IntEstadoAsamblea == '' || Datos_Locales_IntEstadoAsamblea == null) {
                $('#txtLocales_IntEstadoAsamblea').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionLocales,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'IntEstadoAsamblea requerido(a)'
                    },
                    ]
                });
            }
        },
        //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
        onFocusOut: function (data) {
            if (Proceso == 'Nuevo') {
                MaestroExiste_v2(AlmacenLocales, 'IntEstadoAsamblea', data.component._changedValue, 'Locales');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionLocales,
        validationRules: [
        {
            type: 'required',
            message: 'IntEstadoAsamblea requerido(a)'
        },
        ]
    });

    $('#txtLocales_IntFactor1').dxTextBox({
        tabIndex: codpermiso_Locales + '34',
        accessKey: 'Locales_IntFactor1',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Locales_IntFactor1 = data.value;

            // Validar campo vacío
            if (Datos_Locales_IntFactor1 == '' || Datos_Locales_IntFactor1 == null) {
                $('#txtLocales_IntFactor1').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionLocales,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'IntFactor1 requerido(a)'
                    },
                    ]
                });
            }
        },
        //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
        onFocusOut: function (data) {
            if (Proceso == 'Nuevo') {
                MaestroExiste_v2(AlmacenLocales, 'IntFactor1', data.component._changedValue, 'Locales');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionLocales,
        validationRules: [
        {
            type: 'required',
            message: 'IntFactor1 requerido(a)'
        },
        ]
    });



    // Botón Guardar
    $("#BtnGuardarLocales").dxButton({
        tabIndex: codpermiso_Locales + '35',
        icon: 'save',
        text: "Guardar",
        type: "default",
        validationGroup: ValidarGestionLocales,
        onClick: function (e) {
            // Validar campo vacío
            if (Datos_Locales_StrIdLocal == '' || Datos_Locales_StrIdLocal == null) {
                $('#txtLocales_StrIdLocal').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionLocales,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'StrIdLocal requerido(a)'
                    },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_Locales_StrDescripcion == '' || Datos_Locales_StrDescripcion == null) {
                $('#txtLocales_StrDescripcion').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionLocales,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'StrDescripcion requerido(a)'
                    },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_Locales_IntTipoLocal == '' || Datos_Locales_IntTipoLocal == null) {
                $('#txtLocales_IntTipoLocal').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionLocales,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'IntTipoLocal requerido(a)'
                    },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_Locales_IntArea1 == '' || Datos_Locales_IntArea1 == null) {
                $('#txtLocales_IntArea1').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionLocales,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'IntArea1 requerido(a)'
                    },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_Locales_IntArea2 == '' || Datos_Locales_IntArea2 == null) {
                $('#txtLocales_IntArea2').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionLocales,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'IntArea2 requerido(a)'
                    },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_Locales_Matricula == '' || Datos_Locales_Matricula == null) {
                $('#txtLocales_Matricula').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionLocales,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Matricula requerido(a)'
                    },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_Locales_StrPropietario == '' || Datos_Locales_StrPropietario == null) {
                $('#txtLocales_StrPropietario').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionLocales,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'StrPropietario requerido(a)'
                    },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_Locales_StrArrendatario == '' || Datos_Locales_StrArrendatario == null) {
                $('#txtLocales_StrArrendatario').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionLocales,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'StrArrendatario requerido(a)'
                    },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_Locales_StrAdministrador == '' || Datos_Locales_StrAdministrador == null) {
                $('#txtLocales_StrAdministrador').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionLocales,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'StrAdministrador requerido(a)'
                    },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_Locales_StrRepresentante == '' || Datos_Locales_StrRepresentante == null) {
                $('#txtLocales_StrRepresentante').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionLocales,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'StrRepresentante requerido(a)'
                    },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_Locales_StrDelegado == '' || Datos_Locales_StrDelegado == null) {
                $('#txtLocales_StrDelegado').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionLocales,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'StrDelegado requerido(a)'
                    },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_Locales_StrUbicacion == '' || Datos_Locales_StrUbicacion == null) {
                $('#txtLocales_StrUbicacion').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionLocales,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'StrUbicacion requerido(a)'
                    },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_Locales_StrCaracteristicas == '' || Datos_Locales_StrCaracteristicas == null) {
                $('#txtLocales_StrCaracteristicas').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionLocales,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'StrCaracteristicas requerido(a)'
                    },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_Locales_IntVotos == '' || Datos_Locales_IntVotos == null) {
                $('#txtLocales_IntVotos').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionLocales,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'IntVotos requerido(a)'
                    },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_Locales_IntCoef1 == '' || Datos_Locales_IntCoef1 == null) {
                $('#txtLocales_IntCoef1').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionLocales,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'IntCoef1 requerido(a)'
                    },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_Locales_IntCoef2 == '' || Datos_Locales_IntCoef2 == null) {
                $('#txtLocales_IntCoef2').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionLocales,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'IntCoef2 requerido(a)'
                    },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_Locales_IntCoef3 == '' || Datos_Locales_IntCoef3 == null) {
                $('#txtLocales_IntCoef3').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionLocales,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'IntCoef3 requerido(a)'
                    },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_Locales_IntCoef4 == '' || Datos_Locales_IntCoef4 == null) {
                $('#txtLocales_IntCoef4').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionLocales,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'IntCoef4 requerido(a)'
                    },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_Locales_IntCoef5 == '' || Datos_Locales_IntCoef5 == null) {
                $('#txtLocales_IntCoef5').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionLocales,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'IntCoef5 requerido(a)'
                    },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_Locales_BloqueaIntereses == '' || Datos_Locales_BloqueaIntereses == null) {
                $('#txtLocales_BloqueaIntereses').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionLocales,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'BloqueaIntereses requerido(a)'
                    },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_Locales_BloqueaDF == '' || Datos_Locales_BloqueaDF == null) {
                $('#txtLocales_BloqueaDF').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionLocales,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'BloqueaDF requerido(a)'
                    },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_Locales_DiasSem1 == '' || Datos_Locales_DiasSem1 == null) {
                $('#txtLocales_DiasSem1').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionLocales,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'DiasSem1 requerido(a)'
                    },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_Locales_DiasFest1 == '' || Datos_Locales_DiasFest1 == null) {
                $('#txtLocales_DiasFest1').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionLocales,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'DiasFest1 requerido(a)'
                    },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_Locales_Dias1 == '' || Datos_Locales_Dias1 == null) {
                $('#txtLocales_Dias1').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionLocales,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Dias1 requerido(a)'
                    },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_Locales_Incentivo1 == '' || Datos_Locales_Incentivo1 == null) {
                $('#txtLocales_Incentivo1').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionLocales,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Incentivo1 requerido(a)'
                    },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_Locales_DiasSem2 == '' || Datos_Locales_DiasSem2 == null) {
                $('#txtLocales_DiasSem2').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionLocales,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'DiasSem2 requerido(a)'
                    },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_Locales_DiasFest2 == '' || Datos_Locales_DiasFest2 == null) {
                $('#txtLocales_DiasFest2').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionLocales,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'DiasFest2 requerido(a)'
                    },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_Locales_Dias2 == '' || Datos_Locales_Dias2 == null) {
                $('#txtLocales_Dias2').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionLocales,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Dias2 requerido(a)'
                    },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_Locales_Incentivo2 == '' || Datos_Locales_Incentivo2 == null) {
                $('#txtLocales_Incentivo2').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionLocales,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Incentivo2 requerido(a)'
                    },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_Locales_DiasSem3 == '' || Datos_Locales_DiasSem3 == null) {
                $('#txtLocales_DiasSem3').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionLocales,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'DiasSem3 requerido(a)'
                    },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_Locales_DiasFest3 == '' || Datos_Locales_DiasFest3 == null) {
                $('#txtLocales_DiasFest3').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionLocales,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'DiasFest3 requerido(a)'
                    },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_Locales_Dias3 == '' || Datos_Locales_Dias3 == null) {
                $('#txtLocales_Dias3').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionLocales,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Dias3 requerido(a)'
                    },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_Locales_Incentivo3 == '' || Datos_Locales_Incentivo3 == null) {
                $('#txtLocales_Incentivo3').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionLocales,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Incentivo3 requerido(a)'
                    },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_Locales_IntEstadoAsamblea == '' || Datos_Locales_IntEstadoAsamblea == null) {
                $('#txtLocales_IntEstadoAsamblea').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionLocales,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'IntEstadoAsamblea requerido(a)'
                    },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_Locales_IntFactor1 == '' || Datos_Locales_IntFactor1 == null) {
                $('#txtLocales_IntFactor1').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionLocales,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'IntFactor1 requerido(a)'
                    },
                    ]
                });
            }



            var result = e.validationGroup.validate();
            if (result.isValid) {
                GuardarLocales();
            }
        }
    });

    // Guardar Locales
    function GuardarLocales() {
        //Nuevo
        if (Proceso == "Nuevo") {

            var ObjLocales = ({
                StrIdLocal: Datos_Locales_StrIdLocal,
                StrDescripcion: Datos_Locales_StrDescripcion,
                IntTipoLocal: Datos_Locales_IntTipoLocal,
                IntArea1: Datos_Locales_IntArea1,
                IntArea2: Datos_Locales_IntArea2,
                Matricula: Datos_Locales_Matricula,
                StrPropietario: Datos_Locales_StrPropietario,
                StrArrendatario: Datos_Locales_StrArrendatario,
                StrAdministrador: Datos_Locales_StrAdministrador,
                StrRepresentante: Datos_Locales_StrRepresentante,
                StrDelegado: Datos_Locales_StrDelegado,
                StrUbicacion: Datos_Locales_StrUbicacion,
                StrCaracteristicas: Datos_Locales_StrCaracteristicas,
                IntVotos: Datos_Locales_IntVotos,
                IntCoef1: Datos_Locales_IntCoef1,
                IntCoef2: Datos_Locales_IntCoef2,
                IntCoef3: Datos_Locales_IntCoef3,
                IntCoef4: Datos_Locales_IntCoef4,
                IntCoef5: Datos_Locales_IntCoef5,
                BloqueaIntereses: Datos_Locales_BloqueaIntereses,
                BloqueaDF: Datos_Locales_BloqueaDF,
                DiasSem1: Datos_Locales_DiasSem1,
                DiasFest1: Datos_Locales_DiasFest1,
                Dias1: Datos_Locales_Dias1,
                Incentivo1: Datos_Locales_Incentivo1,
                DiasSem2: Datos_Locales_DiasSem2,
                DiasFest2: Datos_Locales_DiasFest2,
                Dias2: Datos_Locales_Dias2,
                Incentivo2: Datos_Locales_Incentivo2,
                DiasSem3: Datos_Locales_DiasSem3,
                DiasFest3: Datos_Locales_DiasFest3,
                Dias3: Datos_Locales_Dias3,
                Incentivo3: Datos_Locales_Incentivo3,
                IntEstadoAsamblea: Datos_Locales_IntEstadoAsamblea,
                IntFactor1: Datos_Locales_IntFactor1,

            });

            SrvLocales.Guardar(ObjLocales).then(function (data) {
                data = data.Datos;
                var NuevaLocales = [{
                    StrIdLocal: data.StrIdLocal,
                    StrDescripcion: data.StrDescripcion,
                    IntTipoLocal: data.IntTipoLocal,
                    IntArea1: data.IntArea1,
                    IntArea2: data.IntArea2,
                    Matricula: data.Matricula,
                    StrPropietario: data.StrPropietario,
                    StrArrendatario: data.StrArrendatario,
                    StrAdministrador: data.StrAdministrador,
                    StrRepresentante: data.StrRepresentante,
                    StrDelegado: data.StrDelegado,
                    StrUbicacion: data.StrUbicacion,
                    StrCaracteristicas: data.StrCaracteristicas,
                    IntVotos: data.IntVotos,
                    IntCoef1: data.IntCoef1,
                    IntCoef2: data.IntCoef2,
                    IntCoef3: data.IntCoef3,
                    IntCoef4: data.IntCoef4,
                    IntCoef5: data.IntCoef5,
                    BloqueaIntereses: data.BloqueaIntereses,
                    BloqueaDF: data.BloqueaDF,
                    DiasSem1: data.DiasSem1,
                    DiasFest1: data.DiasFest1,
                    Dias1: data.Dias1,
                    Incentivo1: data.Incentivo1,
                    DiasSem2: data.DiasSem2,
                    DiasFest2: data.DiasFest2,
                    Dias2: data.Dias2,
                    Incentivo2: data.Incentivo2,
                    DiasSem3: data.DiasSem3,
                    DiasFest3: data.DiasFest3,
                    Dias3: data.Dias3,
                    Incentivo3: data.Incentivo3,
                    IntEstadoAsamblea: data.IntEstadoAsamblea,
                    IntFactor1: data.IntFactor1,

                }];

                CodigoLocalesGlobal = data.StrIdLocal;
                $rootScope.cargarLocales(NuevaLocales);
                FocoRegistro(data.StrIdLocal);
                //$("#gridLocales").dxDataGrid("instance").refresh();
                //$("#gridLocales").dxDataGrid("instance").focus();

                LocalesIrAConsulta();
                LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
            }
			, function (response) {
			    $('#Locales_StrIdLocal').focus();
			}
			);
        }

        //Editar
        if (Proceso == "Editar") {

            var ObjLocales = ({
                StrIdLocal: Datos_Locales_StrIdLocal,
                StrDescripcion: Datos_Locales_StrDescripcion,
                IntTipoLocal: Datos_Locales_IntTipoLocal,
                IntArea1: Datos_Locales_IntArea1,
                IntArea2: Datos_Locales_IntArea2,
                Matricula: Datos_Locales_Matricula,
                StrPropietario: Datos_Locales_StrPropietario,
                StrArrendatario: Datos_Locales_StrArrendatario,
                StrAdministrador: Datos_Locales_StrAdministrador,
                StrRepresentante: Datos_Locales_StrRepresentante,
                StrDelegado: Datos_Locales_StrDelegado,
                StrUbicacion: Datos_Locales_StrUbicacion,
                StrCaracteristicas: Datos_Locales_StrCaracteristicas,
                IntVotos: Datos_Locales_IntVotos,
                IntCoef1: Datos_Locales_IntCoef1,
                IntCoef2: Datos_Locales_IntCoef2,
                IntCoef3: Datos_Locales_IntCoef3,
                IntCoef4: Datos_Locales_IntCoef4,
                IntCoef5: Datos_Locales_IntCoef5,
                BloqueaIntereses: Datos_Locales_BloqueaIntereses,
                BloqueaDF: Datos_Locales_BloqueaDF,
                DiasSem1: Datos_Locales_DiasSem1,
                DiasFest1: Datos_Locales_DiasFest1,
                Dias1: Datos_Locales_Dias1,
                Incentivo1: Datos_Locales_Incentivo1,
                DiasSem2: Datos_Locales_DiasSem2,
                DiasFest2: Datos_Locales_DiasFest2,
                Dias2: Datos_Locales_Dias2,
                Incentivo2: Datos_Locales_Incentivo2,
                DiasSem3: Datos_Locales_DiasSem3,
                DiasFest3: Datos_Locales_DiasFest3,
                Dias3: Datos_Locales_Dias3,
                Incentivo3: Datos_Locales_Incentivo3,
                IntEstadoAsamblea: Datos_Locales_IntEstadoAsamblea,
                IntFactor1: Datos_Locales_IntFactor1,

            });

            SrvLocales.Editar(ObjLocales, CodigoLocalesGlobal).then(function (data) {
                data = data.Datos;
                var LocalesActualizada = {
                    StrIdLocal: data.StrIdLocal,
                    StrDescripcion: data.StrDescripcion,
                    IntTipoLocal: data.IntTipoLocal,
                    IntArea1: data.IntArea1,
                    IntArea2: data.IntArea2,
                    Matricula: data.Matricula,
                    StrPropietario: data.StrPropietario,
                    StrArrendatario: data.StrArrendatario,
                    StrAdministrador: data.StrAdministrador,
                    StrRepresentante: data.StrRepresentante,
                    StrDelegado: data.StrDelegado,
                    StrUbicacion: data.StrUbicacion,
                    StrCaracteristicas: data.StrCaracteristicas,
                    IntVotos: data.IntVotos,
                    IntCoef1: data.IntCoef1,
                    IntCoef2: data.IntCoef2,
                    IntCoef3: data.IntCoef3,
                    IntCoef4: data.IntCoef4,
                    IntCoef5: data.IntCoef5,
                    BloqueaIntereses: data.BloqueaIntereses,
                    BloqueaDF: data.BloqueaDF,
                    DiasSem1: data.DiasSem1,
                    DiasFest1: data.DiasFest1,
                    Dias1: data.Dias1,
                    Incentivo1: data.Incentivo1,
                    DiasSem2: data.DiasSem2,
                    DiasFest2: data.DiasFest2,
                    Dias2: data.Dias2,
                    Incentivo2: data.Incentivo2,
                    DiasSem3: data.DiasSem3,
                    DiasFest3: data.DiasFest3,
                    Dias3: data.Dias3,
                    Incentivo3: data.Incentivo3,
                    IntEstadoAsamblea: data.IntEstadoAsamblea,
                    IntFactor1: data.IntFactor1,

                };

                //Si solo cambio datos de la Locales, entonces solo hacemos update
                AlmacenLocales.push([{
                    type: "update",
                    key: CodigoLocalesGlobal,
                    data: LocalesActualizada
                }]);

                CodigoLocalesGlobal = data.StrIdLocal;
                limpiarLocales();
                FocoRegistro(data.StrIdLocal);
                //$("#gridLocales").dxDataGrid("instance").refresh();
                //$("#gridLocales").dxDataGrid("instance").focus();
                LoadSwalBasic('success', 'Notificación', 'Registro actualizado correctamente.', 'btn btn-success', 'Aceptar');

                LocalesIrAConsulta();
            }, function (response) {
                $('#Locales_StrIdLocal').focus();
            });
        }

    }

    function FocoRegistro(registro) {
        setTimeout(function () {
            $("#gridLocales").dxDataGrid({ focusedRowKey: registro });
        }, 500);
    }

    //Nuevo
    $rootScope.nuevaLocales = function () {
        // Limpiar formulario
        limpiarLocales();

        Proceso = "Nuevo";

        $('input[accesskey="Locales_StrIdLocal"]').attr('id', 'Locales_StrIdLocal');
        $('#Locales_StrIdLocal').focus();

    }

    //Editar
    $rootScope.editarLocales = function (data) {
        CodigoLocalesGlobal = data.StrIdLocal;
        //MODIFICAR EL SEGUNDO PARAMETRO SEGUN SEA EL CASO (BLOQUEO)
        Set_Locales_StrIdLocal(data.StrIdLocal, true);
        Set_Locales_StrDescripcion(data.StrDescripcion, true);
        Set_Locales_IntTipoLocal(data.IntTipoLocal, true);
        Set_Locales_IntArea1(data.IntArea1, true);
        Set_Locales_IntArea2(data.IntArea2, true);
        Set_Locales_Matricula(data.Matricula, true);
        Set_Locales_StrPropietario(data.StrPropietario, true);
        Set_Locales_StrArrendatario(data.StrArrendatario, true);
        Set_Locales_StrAdministrador(data.StrAdministrador, true);
        Set_Locales_StrRepresentante(data.StrRepresentante, true);
        Set_Locales_StrDelegado(data.StrDelegado, true);
        Set_Locales_StrUbicacion(data.StrUbicacion, true);
        Set_Locales_StrCaracteristicas(data.StrCaracteristicas, true);
        Set_Locales_IntVotos(data.IntVotos, true);
        Set_Locales_IntCoef1(data.IntCoef1, true);
        Set_Locales_IntCoef2(data.IntCoef2, true);
        Set_Locales_IntCoef3(data.IntCoef3, true);
        Set_Locales_IntCoef4(data.IntCoef4, true);
        Set_Locales_IntCoef5(data.IntCoef5, true);
        Set_Locales_BloqueaIntereses(data.BloqueaIntereses, true);
        Set_Locales_BloqueaDF(data.BloqueaDF, true);
        Set_Locales_DiasSem1(data.DiasSem1, true);
        Set_Locales_DiasFest1(data.DiasFest1, true);
        Set_Locales_Dias1(data.Dias1, true);
        Set_Locales_Incentivo1(data.Incentivo1, true);
        Set_Locales_DiasSem2(data.DiasSem2, true);
        Set_Locales_DiasFest2(data.DiasFest2, true);
        Set_Locales_Dias2(data.Dias2, true);
        Set_Locales_Incentivo2(data.Incentivo2, true);
        Set_Locales_DiasSem3(data.DiasSem3, true);
        Set_Locales_DiasFest3(data.DiasFest3, true);
        Set_Locales_Dias3(data.Dias3, true);
        Set_Locales_Incentivo3(data.Incentivo3, true);
        Set_Locales_IntEstadoAsamblea(data.IntEstadoAsamblea, true);
        Set_Locales_IntFactor1(data.IntFactor1, true);


        Proceso = "Editar";

        //MODIFICAR "CONTROLADOR_CAMPO" por el campo siguiente que debe tener el focus al editar
        $('input[accesskey="CONTROLADOR_CAMPO"]').attr('id', 'CONTROLADOR_CAMPO');
        $('#CONTROLADOR_CAMPO').focus();

    }

    // Función para limpiar el formulario de Locales
    limpiarLocales = function () {
        //AGREGAR EL PARAMETRO FALSE SI SE DESEA DESBLOQUEAR
        Set_Locales_StrIdLocal('', false);
        Set_Locales_StrDescripcion('', false);
        Set_Locales_IntTipoLocal('', false);
        Set_Locales_IntArea1('', false);
        Set_Locales_IntArea2('', false);
        Set_Locales_Matricula('', false);
        Set_Locales_StrPropietario('', false);
        Set_Locales_StrArrendatario('', false);
        Set_Locales_StrAdministrador('', false);
        Set_Locales_StrRepresentante('', false);
        Set_Locales_StrDelegado('', false);
        Set_Locales_StrUbicacion('', false);
        Set_Locales_StrCaracteristicas('', false);
        Set_Locales_IntVotos('', false);
        Set_Locales_IntCoef1('', false);
        Set_Locales_IntCoef2('', false);
        Set_Locales_IntCoef3('', false);
        Set_Locales_IntCoef4('', false);
        Set_Locales_IntCoef5('', false);
        Set_Locales_BloqueaIntereses('', false);
        Set_Locales_BloqueaDF('', false);
        Set_Locales_DiasSem1('', false);
        Set_Locales_DiasFest1('', false);
        Set_Locales_Dias1('', false);
        Set_Locales_Incentivo1('', false);
        Set_Locales_DiasSem2('', false);
        Set_Locales_DiasFest2('', false);
        Set_Locales_Dias2('', false);
        Set_Locales_Incentivo2('', false);
        Set_Locales_DiasSem3('', false);
        Set_Locales_DiasFest3('', false);
        Set_Locales_Dias3('', false);
        Set_Locales_Incentivo3('', false);
        Set_Locales_IntEstadoAsamblea('', false);
        Set_Locales_IntFactor1('', false);


        Proceso = "Nuevo";
        $('.validation-summary-errors').remove();
    }

    $("#BtnCancelarLocales").dxButton({
        tabIndex: codpermiso_Locales + '36',
        icon: "close",
        text: "Cerrar",
        type: "normal",
        onClick: function (e) {
            LocalesIrAConsulta();
        }
    });

    document.addEventListener('keyup', function (evt) {
        //Validamos tecla F2 para actualizar
        if (evt.key == 'F2' && Editar == "visibility") {
            //Validamos si la clave primaria del maestro esta llena
            if (CodigoLocalesGlobal != undefined && CodigoLocalesGlobal != "") {
                AlmacenLocales.byKey(CodigoLocalesGlobal).done(function (data) {
                    LocalesIrAGestion();
                    $rootScope.editarLocales(data);
                }).fail(function (error) {
                    console.log(error);
                });
            }
        }
    });
});

// Funciones para asignar valores a los campos
function Set_Locales_StrIdLocal(StrIdLocal_Locales, deshabilitado) {
    $('#txtLocales_StrIdLocal').dxTextBox({ value: StrIdLocal_Locales, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Locales_StrDescripcion(StrDescripcion_Locales, deshabilitado) {
    $('#txtLocales_StrDescripcion').dxTextBox({ value: StrDescripcion_Locales, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Locales_IntTipoLocal(IntTipoLocal_Locales, deshabilitado) {
    $('#txtLocales_IntTipoLocal').dxTextBox({ value: IntTipoLocal_Locales, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Locales_IntArea1(IntArea1_Locales, deshabilitado) {
    $('#txtLocales_IntArea1').dxTextBox({ value: IntArea1_Locales, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Locales_IntArea2(IntArea2_Locales, deshabilitado) {
    $('#txtLocales_IntArea2').dxTextBox({ value: IntArea2_Locales, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Locales_Matricula(Matricula_Locales, deshabilitado) {
    $('#txtLocales_Matricula').dxTextBox({ value: Matricula_Locales, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Locales_StrPropietario(StrPropietario_Locales, deshabilitado) {
    $('#txtLocales_StrPropietario').dxTextBox({ value: StrPropietario_Locales, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Locales_StrArrendatario(StrArrendatario_Locales, deshabilitado) {
    $('#txtLocales_StrArrendatario').dxTextBox({ value: StrArrendatario_Locales, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Locales_StrAdministrador(StrAdministrador_Locales, deshabilitado) {
    $('#txtLocales_StrAdministrador').dxTextBox({ value: StrAdministrador_Locales, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Locales_StrRepresentante(StrRepresentante_Locales, deshabilitado) {
    $('#txtLocales_StrRepresentante').dxTextBox({ value: StrRepresentante_Locales, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Locales_StrDelegado(StrDelegado_Locales, deshabilitado) {
    $('#txtLocales_StrDelegado').dxTextBox({ value: StrDelegado_Locales, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Locales_StrUbicacion(StrUbicacion_Locales, deshabilitado) {
    $('#txtLocales_StrUbicacion').dxTextBox({ value: StrUbicacion_Locales, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Locales_StrCaracteristicas(StrCaracteristicas_Locales, deshabilitado) {
    $('#txtLocales_StrCaracteristicas').dxTextBox({ value: StrCaracteristicas_Locales, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Locales_IntVotos(IntVotos_Locales, deshabilitado) {
    $('#txtLocales_IntVotos').dxTextBox({ value: IntVotos_Locales, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Locales_IntCoef1(IntCoef1_Locales, deshabilitado) {
    $('#txtLocales_IntCoef1').dxTextBox({ value: IntCoef1_Locales, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Locales_IntCoef2(IntCoef2_Locales, deshabilitado) {
    $('#txtLocales_IntCoef2').dxTextBox({ value: IntCoef2_Locales, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Locales_IntCoef3(IntCoef3_Locales, deshabilitado) {
    $('#txtLocales_IntCoef3').dxTextBox({ value: IntCoef3_Locales, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Locales_IntCoef4(IntCoef4_Locales, deshabilitado) {
    $('#txtLocales_IntCoef4').dxTextBox({ value: IntCoef4_Locales, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Locales_IntCoef5(IntCoef5_Locales, deshabilitado) {
    $('#txtLocales_IntCoef5').dxTextBox({ value: IntCoef5_Locales, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Locales_BloqueaIntereses(BloqueaIntereses_Locales, deshabilitado) {
    $('#txtLocales_BloqueaIntereses').dxTextBox({ value: BloqueaIntereses_Locales, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Locales_BloqueaDF(BloqueaDF_Locales, deshabilitado) {
    $('#txtLocales_BloqueaDF').dxTextBox({ value: BloqueaDF_Locales, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Locales_DiasSem1(DiasSem1_Locales, deshabilitado) {
    $('#txtLocales_DiasSem1').dxTextBox({ value: DiasSem1_Locales, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Locales_DiasFest1(DiasFest1_Locales, deshabilitado) {
    $('#txtLocales_DiasFest1').dxTextBox({ value: DiasFest1_Locales, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Locales_Dias1(Dias1_Locales, deshabilitado) {
    $('#txtLocales_Dias1').dxTextBox({ value: Dias1_Locales, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Locales_Incentivo1(Incentivo1_Locales, deshabilitado) {
    $('#txtLocales_Incentivo1').dxTextBox({ value: Incentivo1_Locales, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Locales_DiasSem2(DiasSem2_Locales, deshabilitado) {
    $('#txtLocales_DiasSem2').dxTextBox({ value: DiasSem2_Locales, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Locales_DiasFest2(DiasFest2_Locales, deshabilitado) {
    $('#txtLocales_DiasFest2').dxTextBox({ value: DiasFest2_Locales, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Locales_Dias2(Dias2_Locales, deshabilitado) {
    $('#txtLocales_Dias2').dxTextBox({ value: Dias2_Locales, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Locales_Incentivo2(Incentivo2_Locales, deshabilitado) {
    $('#txtLocales_Incentivo2').dxTextBox({ value: Incentivo2_Locales, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Locales_DiasSem3(DiasSem3_Locales, deshabilitado) {
    $('#txtLocales_DiasSem3').dxTextBox({ value: DiasSem3_Locales, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Locales_DiasFest3(DiasFest3_Locales, deshabilitado) {
    $('#txtLocales_DiasFest3').dxTextBox({ value: DiasFest3_Locales, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Locales_Dias3(Dias3_Locales, deshabilitado) {
    $('#txtLocales_Dias3').dxTextBox({ value: Dias3_Locales, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Locales_Incentivo3(Incentivo3_Locales, deshabilitado) {
    $('#txtLocales_Incentivo3').dxTextBox({ value: Incentivo3_Locales, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Locales_IntEstadoAsamblea(IntEstadoAsamblea_Locales, deshabilitado) {
    $('#txtLocales_IntEstadoAsamblea').dxTextBox({ value: IntEstadoAsamblea_Locales, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Locales_IntFactor1(IntFactor1_Locales, deshabilitado) {
    $('#txtLocales_IntFactor1').dxTextBox({ value: IntFactor1_Locales, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}



// Mostrar lista de Locales
function LocalesIrAConsulta() {
    $("#PnlGridLocales").show();
    $("#PnlGestionLocales").hide();
}

// Mostrar formulario de gestión de Locales
function LocalesIrAGestion() {
    $("#PnlGridLocales").hide();
    $("#PnlGestionLocales").show();
}
