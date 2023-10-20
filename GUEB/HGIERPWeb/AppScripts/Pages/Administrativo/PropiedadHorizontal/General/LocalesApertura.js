
//DevExpress.localization.locale(navigator.language);

var LocalesApertura = [];
var Agregar = false;
var Editar = false;
var Eliminar = false;
var CodigoLocalesAperturaGlobal;
//MODIFICAR CODIGO DE PERMISO SEGUN EL CASO
var codpermiso_LocalesApertura = "1";

LocalesApertura_Storage = [];
AlmacenLocalesApertura = new DevExpress.data.ArrayStore({
    key: "IdSeguridad",
    data: LocalesApertura_Storage
});

app.controller('ConsultaLocalesAperturaController', function ConsultaLocalesAperturaController($scope, $rootScope, $location, SrvLocalesApertura) {

    Maestro_LocalesApertura_Obtener();

    function Maestro_LocalesApertura_Obtener() {

        $("#gridLocalesApertura").dxDataGrid({});
        LocalesApertura_Storage = [];
        AlmacenLocalesApertura = new DevExpress.data.ArrayStore({
            key: "IdSeguridad",
            data: LocalesApertura_Storage,
            onPush: function (changes) {
                $("#gridLocalesApertura").dxDataGrid("instance").refresh();
            },
        });
        SrvLocalesApertura.Obtener().then(function (response) {
            $rootScope.consultarLocalesApertura(response);
        });
    }

    $scope.CodigoLocalesApertura;
    //Consultar LocalesApertura
    $rootScope.consultarLocalesApertura = function (data) {

        Agregar = data.Ingresar;
        Editar = data.Editar;
        Eliminar = data.Eliminar;

        data = data.Datos;
        LocalesApertura = data;
        $rootScope.cargarLocalesApertura(LocalesApertura);
        $("#gridLocalesApertura").dxDataGrid({
            dataSource: {
                store: AlmacenLocalesApertura,
                reshapeOnPush: true,
                pushAggregationTimeout: 100,
            },
            "export": {
                enabled: true,
                fileName: "LocalesApertura",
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
                            Maestro_LocalesApertura_Obtener();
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
				            LocalesAperturaIrAGestion();
				            $rootScope.nuevaLocalesApertura();
				        }
				    }
				})
            },
            onFocusedRowChanged: function (e) {
                try {
                    CodigoLocalesAperturaGlobal = e.row.key;
                } catch (e) {
                    $("#gridLocalesApertura").dxDataGrid("instance").refresh();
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
							            LocalesAperturaIrAGestion();
							            $rootScope.editarLocalesApertura(options.data);
							        }
							    }).removeClass("dx-button dx-button-normal dx-widget")
					    )
					    .append(
							    $("<a style='display: inline-block; text-decoration: none; visibility:" + Eliminar + "' class='dx-link dx-link-delete dx-icon-trash'></a>&nbsp;&nbsp;").dxButton({
							        elementAttr: { title: "Eliminar" },
							        elementAttr: { title: "Eliminar" },
							        onClick: function () {
							            //Eliminar
							            LoadSwalConfirm('error', 'Proceso', '¿Desea eliminar el registro ' + options.data.IdSeguridad + '?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.EliminarLocalesApertura, options.data.IdSeguridad);
							        }
							    }).removeClass("dx-button dx-button-normal dx-widget")
					    )
						    .append($(""))
						    .appendTo(container);
			        }
			    },
				{
				    caption: 'Local',
				    dataField: 'Local'
				},
                {
                    caption: 'Fecha',
                    dataField: 'Fecha'
                },
                {
                    caption: 'NoAbrio',
                    dataField: 'NoAbrio'
                },
                {
                    caption: 'NoCApertura',
                    dataField: 'NoCApertura'
                },
                {
                    caption: 'NoCCierre',
                    dataField: 'NoCCierre'
                },
                {
                    caption: 'HoraAp',
                    dataField: 'HoraAp'
                },
                {
                    caption: 'Funcionario',
                    dataField: 'Funcionario'
                },
                {
                    caption: 'Observaciones',
                    dataField: 'Observaciones'
                },

            ]
        });
    }

    //Eliminar LocalesApertura
    $rootScope.EliminarLocalesApertura = function (LocalesApertura) {
        SrvLocalesApertura.Eliminar(LocalesApertura).then(function (data) {
            AlmacenLocalesApertura.push([{
                type: "remove",
                key: LocalesApertura
            }]);

            DevExpress.ui.notify("Registro eliminado con éxito", 'success', 3000);
        });
    }

    // Botón actualizar
    $("#BtnActualizarLocalesApertura").dxButton({
        icon: "refresh", elementAttr: { title: "Actualizar" },
        onClick: function (e) {
            Maestro_LocalesApertura_Obtener();
        }
    });

    //Carga los Datos al array
    $rootScope.cargarLocalesApertura = function (data) {
        if (data != "") {
            data.forEach(function (d) {
                LocalesApertura_Storage = d;
                AlmacenLocalesApertura.push([{ type: "insert", data: LocalesApertura_Storage }]);
            });
        }
        //$("#gridLocalesApertura").dxDataGrid("instance").refresh();
    }
});

//Controlador de gestión de la LocalesApertura
app.controller('GestionLocalesAperturaController', function GestionLocalesAperturaController($scope, $rootScope, $location, SrvComboTabla, SrvListaGenerica, SrvLocalesApertura) {

    var Datos_LocalesApertura_Local,
        Datos_LocalesApertura_Fecha,
        Datos_LocalesApertura_NoAbrio,
        Datos_LocalesApertura_NoCApertura,
        Datos_LocalesApertura_NoCCierre,
        Datos_LocalesApertura_HoraAp,
        Datos_LocalesApertura_Funcionario,
        Datos_LocalesApertura_Observaciones,


		Proceso = "Nuevo";

    var ValidarGestionLocalesApertura = "ValidarGestionLocalesApertura";
    $("#validacion_LocalesApertura").dxValidationSummary(
	{
	    validationGroup: ValidarGestionLocalesApertura
	});

    // Código
    $('#txtLocalesApertura_Local').dxTextBox({
        tabIndex: codpermiso_LocalesApertura + '0',
        accessKey: 'LocalesApertura_Local',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_LocalesApertura_Local = data.value;

            // Validar campo vacío
            if (Datos_LocalesApertura_Local == '' || Datos_LocalesApertura_Local == null) {
                $('#txtLocalesApertura_Local').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionLocalesApertura,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Local requerido(a)'
                    },
                    ]
                });
            }
        },
        //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
        onFocusOut: function (data) {
            if (Proceso == 'Nuevo') {
                MaestroExiste_v2(AlmacenLocalesApertura, 'Local', data.component._changedValue, 'LocalesApertura');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionLocalesApertura,
        validationRules: [
        {
            type: 'required',
            message: 'Local requerido(a)'
        },
        ]
    });

    $('#txtLocalesApertura_Fecha').dxTextBox({
        tabIndex: codpermiso_LocalesApertura + '1',
        accessKey: 'LocalesApertura_Fecha',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_LocalesApertura_Fecha = data.value;

            // Validar campo vacío
            if (Datos_LocalesApertura_Fecha == '' || Datos_LocalesApertura_Fecha == null) {
                $('#txtLocalesApertura_Fecha').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionLocalesApertura,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Fecha requerido(a)'
                    },
                    ]
                });
            }
        },
        //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
        onFocusOut: function (data) {
            if (Proceso == 'Nuevo') {
                MaestroExiste_v2(AlmacenLocalesApertura, 'Fecha', data.component._changedValue, 'LocalesApertura');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionLocalesApertura,
        validationRules: [
        {
            type: 'required',
            message: 'Fecha requerido(a)'
        },
        ]
    });

    $('#txtLocalesApertura_NoAbrio').dxTextBox({
        tabIndex: codpermiso_LocalesApertura + '2',
        accessKey: 'LocalesApertura_NoAbrio',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_LocalesApertura_NoAbrio = data.value;

            // Validar campo vacío
            if (Datos_LocalesApertura_NoAbrio == '' || Datos_LocalesApertura_NoAbrio == null) {
                $('#txtLocalesApertura_NoAbrio').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionLocalesApertura,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'NoAbrio requerido(a)'
                    },
                    ]
                });
            }
        },
        //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
        onFocusOut: function (data) {
            if (Proceso == 'Nuevo') {
                MaestroExiste_v2(AlmacenLocalesApertura, 'NoAbrio', data.component._changedValue, 'LocalesApertura');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionLocalesApertura,
        validationRules: [
        {
            type: 'required',
            message: 'NoAbrio requerido(a)'
        },
        ]
    });

    $('#txtLocalesApertura_NoCApertura').dxTextBox({
        tabIndex: codpermiso_LocalesApertura + '3',
        accessKey: 'LocalesApertura_NoCApertura',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_LocalesApertura_NoCApertura = data.value;

            // Validar campo vacío
            if (Datos_LocalesApertura_NoCApertura == '' || Datos_LocalesApertura_NoCApertura == null) {
                $('#txtLocalesApertura_NoCApertura').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionLocalesApertura,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'NoCApertura requerido(a)'
                    },
                    ]
                });
            }
        },
        //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
        onFocusOut: function (data) {
            if (Proceso == 'Nuevo') {
                MaestroExiste_v2(AlmacenLocalesApertura, 'NoCApertura', data.component._changedValue, 'LocalesApertura');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionLocalesApertura,
        validationRules: [
        {
            type: 'required',
            message: 'NoCApertura requerido(a)'
        },
        ]
    });

    $('#txtLocalesApertura_NoCCierre').dxTextBox({
        tabIndex: codpermiso_LocalesApertura + '4',
        accessKey: 'LocalesApertura_NoCCierre',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_LocalesApertura_NoCCierre = data.value;

            // Validar campo vacío
            if (Datos_LocalesApertura_NoCCierre == '' || Datos_LocalesApertura_NoCCierre == null) {
                $('#txtLocalesApertura_NoCCierre').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionLocalesApertura,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'NoCCierre requerido(a)'
                    },
                    ]
                });
            }
        },
        //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
        onFocusOut: function (data) {
            if (Proceso == 'Nuevo') {
                MaestroExiste_v2(AlmacenLocalesApertura, 'NoCCierre', data.component._changedValue, 'LocalesApertura');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionLocalesApertura,
        validationRules: [
        {
            type: 'required',
            message: 'NoCCierre requerido(a)'
        },
        ]
    });

    $('#txtLocalesApertura_HoraAp').dxTextBox({
        tabIndex: codpermiso_LocalesApertura + '5',
        accessKey: 'LocalesApertura_HoraAp',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_LocalesApertura_HoraAp = data.value;

            // Validar campo vacío
            if (Datos_LocalesApertura_HoraAp == '' || Datos_LocalesApertura_HoraAp == null) {
                $('#txtLocalesApertura_HoraAp').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionLocalesApertura,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'HoraAp requerido(a)'
                    },
                    ]
                });
            }
        },
        //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
        onFocusOut: function (data) {
            if (Proceso == 'Nuevo') {
                MaestroExiste_v2(AlmacenLocalesApertura, 'HoraAp', data.component._changedValue, 'LocalesApertura');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionLocalesApertura,
        validationRules: [
        {
            type: 'required',
            message: 'HoraAp requerido(a)'
        },
        ]
    });

    $('#txtLocalesApertura_Funcionario').dxTextBox({
        tabIndex: codpermiso_LocalesApertura + '6',
        accessKey: 'LocalesApertura_Funcionario',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_LocalesApertura_Funcionario = data.value;

            // Validar campo vacío
            if (Datos_LocalesApertura_Funcionario == '' || Datos_LocalesApertura_Funcionario == null) {
                $('#txtLocalesApertura_Funcionario').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionLocalesApertura,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Funcionario requerido(a)'
                    },
                    ]
                });
            }
        },
        //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
        onFocusOut: function (data) {
            if (Proceso == 'Nuevo') {
                MaestroExiste_v2(AlmacenLocalesApertura, 'Funcionario', data.component._changedValue, 'LocalesApertura');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionLocalesApertura,
        validationRules: [
        {
            type: 'required',
            message: 'Funcionario requerido(a)'
        },
        ]
    });

    $('#txtLocalesApertura_Observaciones').dxTextBox({
        tabIndex: codpermiso_LocalesApertura + '7',
        accessKey: 'LocalesApertura_Observaciones',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_LocalesApertura_Observaciones = data.value;

            // Validar campo vacío
            if (Datos_LocalesApertura_Observaciones == '' || Datos_LocalesApertura_Observaciones == null) {
                $('#txtLocalesApertura_Observaciones').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionLocalesApertura,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Observaciones requerido(a)'
                    },
                    ]
                });
            }
        },
        //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
        onFocusOut: function (data) {
            if (Proceso == 'Nuevo') {
                MaestroExiste_v2(AlmacenLocalesApertura, 'Observaciones', data.component._changedValue, 'LocalesApertura');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionLocalesApertura,
        validationRules: [
        {
            type: 'required',
            message: 'Observaciones requerido(a)'
        },
        ]
    });



    // Botón Guardar
    $("#BtnGuardarLocalesApertura").dxButton({
        tabIndex: codpermiso_LocalesApertura + '8',
        icon: 'save',
        text: "Guardar",
        type: "default",
        validationGroup: ValidarGestionLocalesApertura,
        onClick: function (e) {
            // Validar campo vacío
            if (Datos_LocalesApertura_Local == '' || Datos_LocalesApertura_Local == null) {
                $('#txtLocalesApertura_Local').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionLocalesApertura,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Local requerido(a)'
                    },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_LocalesApertura_Fecha == '' || Datos_LocalesApertura_Fecha == null) {
                $('#txtLocalesApertura_Fecha').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionLocalesApertura,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Fecha requerido(a)'
                    },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_LocalesApertura_NoAbrio == '' || Datos_LocalesApertura_NoAbrio == null) {
                $('#txtLocalesApertura_NoAbrio').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionLocalesApertura,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'NoAbrio requerido(a)'
                    },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_LocalesApertura_NoCApertura == '' || Datos_LocalesApertura_NoCApertura == null) {
                $('#txtLocalesApertura_NoCApertura').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionLocalesApertura,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'NoCApertura requerido(a)'
                    },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_LocalesApertura_NoCCierre == '' || Datos_LocalesApertura_NoCCierre == null) {
                $('#txtLocalesApertura_NoCCierre').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionLocalesApertura,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'NoCCierre requerido(a)'
                    },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_LocalesApertura_HoraAp == '' || Datos_LocalesApertura_HoraAp == null) {
                $('#txtLocalesApertura_HoraAp').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionLocalesApertura,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'HoraAp requerido(a)'
                    },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_LocalesApertura_Funcionario == '' || Datos_LocalesApertura_Funcionario == null) {
                $('#txtLocalesApertura_Funcionario').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionLocalesApertura,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Funcionario requerido(a)'
                    },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_LocalesApertura_Observaciones == '' || Datos_LocalesApertura_Observaciones == null) {
                $('#txtLocalesApertura_Observaciones').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionLocalesApertura,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Observaciones requerido(a)'
                    },
                    ]
                });
            }



            var result = e.validationGroup.validate();
            if (result.isValid) {
                GuardarLocalesApertura();
            }
        }
    });

    // Guardar LocalesApertura
    function GuardarLocalesApertura() {
        //Nuevo
        if (Proceso == "Nuevo") {

            var ObjLocalesApertura = ({
                Local: Datos_LocalesApertura_Local,
                Fecha: Datos_LocalesApertura_Fecha,
                NoAbrio: Datos_LocalesApertura_NoAbrio,
                NoCApertura: Datos_LocalesApertura_NoCApertura,
                NoCCierre: Datos_LocalesApertura_NoCCierre,
                HoraAp: Datos_LocalesApertura_HoraAp,
                Funcionario: Datos_LocalesApertura_Funcionario,
                Observaciones: Datos_LocalesApertura_Observaciones,

            });

            SrvLocalesApertura.Guardar(ObjLocalesApertura).then(function (data) {
                data = data.Datos;
                var NuevaLocalesApertura = [{
                    Local: data.Local,
                    Fecha: data.Fecha,
                    NoAbrio: data.NoAbrio,
                    NoCApertura: data.NoCApertura,
                    NoCCierre: data.NoCCierre,
                    HoraAp: data.HoraAp,
                    Funcionario: data.Funcionario,
                    Observaciones: data.Observaciones,

                }];

                CodigoLocalesAperturaGlobal = data.IdSeguridad;
                $rootScope.cargarLocalesApertura(NuevaLocalesApertura);
                FocoRegistro(data.IdSeguridad);
                //$("#gridLocalesApertura").dxDataGrid("instance").refresh();
                //$("#gridLocalesApertura").dxDataGrid("instance").focus();

                LocalesAperturaIrAConsulta();
                LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
            }
			, function (response) {
			    $('#LocalesApertura_IdSeguridad').focus();
			}
			);
        }

        //Editar
        if (Proceso == "Editar") {

            var ObjLocalesApertura = ({
                Local: Datos_LocalesApertura_Local,
                Fecha: Datos_LocalesApertura_Fecha,
                NoAbrio: Datos_LocalesApertura_NoAbrio,
                NoCApertura: Datos_LocalesApertura_NoCApertura,
                NoCCierre: Datos_LocalesApertura_NoCCierre,
                HoraAp: Datos_LocalesApertura_HoraAp,
                Funcionario: Datos_LocalesApertura_Funcionario,
                Observaciones: Datos_LocalesApertura_Observaciones,

            });

            SrvLocalesApertura.Editar(ObjLocalesApertura, CodigoLocalesAperturaGlobal).then(function (data) {
                data = data.Datos;
                var LocalesAperturaActualizada = {
                    Local: data.Local,
                    Fecha: data.Fecha,
                    NoAbrio: data.NoAbrio,
                    NoCApertura: data.NoCApertura,
                    NoCCierre: data.NoCCierre,
                    HoraAp: data.HoraAp,
                    Funcionario: data.Funcionario,
                    Observaciones: data.Observaciones,

                };

                //Si solo cambio datos de la LocalesApertura, entonces solo hacemos update
                AlmacenLocalesApertura.push([{
                    type: "update",
                    key: CodigoLocalesAperturaGlobal,
                    data: LocalesAperturaActualizada
                }]);

                CodigoLocalesAperturaGlobal = data.IdSeguridad;
                limpiarLocalesApertura();
                FocoRegistro(data.IdSeguridad);
                //$("#gridLocalesApertura").dxDataGrid("instance").refresh();
                //$("#gridLocalesApertura").dxDataGrid("instance").focus();
                LoadSwalBasic('success', 'Notificación', 'Registro actualizado correctamente.', 'btn btn-success', 'Aceptar');

                LocalesAperturaIrAConsulta();
            }, function (response) {
                $('#LocalesApertura_IdSeguridad').focus();
            });
        }

    }

    function FocoRegistro(registro) {
        setTimeout(function () {
            $("#gridLocalesApertura").dxDataGrid({ focusedRowKey: registro });
        }, 500);
    }

    //Nuevo
    $rootScope.nuevaLocalesApertura = function () {
        // Limpiar formulario
        limpiarLocalesApertura();

        Proceso = "Nuevo";

        $('input[accesskey="LocalesApertura_IdSeguridad"]').attr('id', 'LocalesApertura_IdSeguridad');
        $('#LocalesApertura_IdSeguridad').focus();

    }

    //Editar
    $rootScope.editarLocalesApertura = function (data) {
        CodigoLocalesAperturaGlobal = data.IdSeguridad;
        //MODIFICAR EL SEGUNDO PARAMETRO SEGUN SEA EL CASO (BLOQUEO)
        Set_LocalesApertura_Local(data.Local, true);
        Set_LocalesApertura_Fecha(data.Fecha, true);
        Set_LocalesApertura_NoAbrio(data.NoAbrio, true);
        Set_LocalesApertura_NoCApertura(data.NoCApertura, true);
        Set_LocalesApertura_NoCCierre(data.NoCCierre, true);
        Set_LocalesApertura_HoraAp(data.HoraAp, true);
        Set_LocalesApertura_Funcionario(data.Funcionario, true);
        Set_LocalesApertura_Observaciones(data.Observaciones, true);


        Proceso = "Editar";

        //MODIFICAR "CONTROLADOR_CAMPO" por el campo siguiente que debe tener el focus al editar
        $('input[accesskey="CONTROLADOR_CAMPO"]').attr('id', 'CONTROLADOR_CAMPO');
        $('#CONTROLADOR_CAMPO').focus();

    }

    // Función para limpiar el formulario de LocalesApertura
    limpiarLocalesApertura = function () {
        //AGREGAR EL PARAMETRO FALSE SI SE DESEA DESBLOQUEAR
        Set_LocalesApertura_Local('', false);
        Set_LocalesApertura_Fecha('', false);
        Set_LocalesApertura_NoAbrio('', false);
        Set_LocalesApertura_NoCApertura('', false);
        Set_LocalesApertura_NoCCierre('', false);
        Set_LocalesApertura_HoraAp('', false);
        Set_LocalesApertura_Funcionario('', false);
        Set_LocalesApertura_Observaciones('', false);


        Proceso = "Nuevo";
        $('.validation-summary-errors').remove();
    }

    $("#BtnCancelarLocalesApertura").dxButton({
        tabIndex: codpermiso_LocalesApertura + '9',
        icon: "close",
        text: "Cerrar",
        type: "normal",
        onClick: function (e) {
            LocalesAperturaIrAConsulta();
        }
    });

    document.addEventListener('keyup', function (evt) {
        //Validamos tecla F2 para actualizar
        if (evt.key == 'F2' && Editar == "visibility") {
            //Validamos si la clave primaria del maestro esta llena
            if (CodigoLocalesAperturaGlobal != undefined && CodigoLocalesAperturaGlobal != "") {
                AlmacenLocalesApertura.byKey(CodigoLocalesAperturaGlobal).done(function (data) {
                    LocalesAperturaIrAGestion();
                    $rootScope.editarLocalesApertura(data);
                }).fail(function (error) {
                    console.log(error);
                });
            }
        }
    });
});

// Funciones para asignar valores a los campos
function Set_LocalesApertura_Local(Local_LocalesApertura, deshabilitado) {
    $('#txtLocalesApertura_Local').dxTextBox({ value: Local_LocalesApertura, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_LocalesApertura_Fecha(Fecha_LocalesApertura, deshabilitado) {
    $('#txtLocalesApertura_Fecha').dxTextBox({ value: Fecha_LocalesApertura, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_LocalesApertura_NoAbrio(NoAbrio_LocalesApertura, deshabilitado) {
    $('#txtLocalesApertura_NoAbrio').dxTextBox({ value: NoAbrio_LocalesApertura, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_LocalesApertura_NoCApertura(NoCApertura_LocalesApertura, deshabilitado) {
    $('#txtLocalesApertura_NoCApertura').dxTextBox({ value: NoCApertura_LocalesApertura, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_LocalesApertura_NoCCierre(NoCCierre_LocalesApertura, deshabilitado) {
    $('#txtLocalesApertura_NoCCierre').dxTextBox({ value: NoCCierre_LocalesApertura, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_LocalesApertura_HoraAp(HoraAp_LocalesApertura, deshabilitado) {
    $('#txtLocalesApertura_HoraAp').dxTextBox({ value: HoraAp_LocalesApertura, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_LocalesApertura_Funcionario(Funcionario_LocalesApertura, deshabilitado) {
    $('#txtLocalesApertura_Funcionario').dxTextBox({ value: Funcionario_LocalesApertura, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_LocalesApertura_Observaciones(Observaciones_LocalesApertura, deshabilitado) {
    $('#txtLocalesApertura_Observaciones').dxTextBox({ value: Observaciones_LocalesApertura, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}



// Mostrar lista de LocalesApertura
function LocalesAperturaIrAConsulta() {
    $("#PnlGridLocalesApertura").show();
    $("#PnlGestionLocalesApertura").hide();
}

// Mostrar formulario de gestión de LocalesApertura
function LocalesAperturaIrAGestion() {
    $("#PnlGridLocalesApertura").hide();
    $("#PnlGestionLocalesApertura").show();
}
