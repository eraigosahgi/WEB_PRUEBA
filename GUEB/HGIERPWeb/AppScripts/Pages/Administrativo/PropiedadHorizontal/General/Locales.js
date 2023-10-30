
//DevExpress.localization.locale(navigator.language);

var Locales = [];
var Agregar = false;
var Editar = false;
var Eliminar = false;
var CodigoLocalesGlobal;


//MODIFICAR CODIGO DE PERMISO SEGUN EL CASO
var codpermiso_Locales = "2310811";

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
            allowColumnResizing: true,
            columnAutoWidth: true,
            scrolling: {
                columnRenderingMode: 'virtual',
            },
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
				    caption: 'Código',
				    dataField: 'StrIdLocal',
				    dataType: "string",
				},
                {
                    caption: 'Descripción',
                    dataField: 'StrDescripcion',
                    dataType: "string",
                },
                {
                    caption: 'Tipo Local',
                    dataField: 'IntTipoLocal',
                    dataType: "number"
                },
                {
                    caption: 'Arrendatario',
                    dataField: 'StrArrendatario',
                    dataType: "string",
                },
                {
                    caption: 'Propietario',
                    dataField: 'StrPropietario',
                    dataType: "string",
                },
                {
                    caption: 'Administrador',
                    dataField: 'StrAdministrador',
                    dataType: "string",
                },
                {
                    caption: 'Delegado',
                    dataField: 'StrDelegado',
                    dataType: "string",
                },
                {
                    caption: 'Area 1',
                    dataField: 'IntArea1',
                    dataType: "number"
                },
                {
                    caption: 'Area 2',
                    dataField: 'IntArea2',
                    dataType: "number"
                },
                {
                    caption: 'Coeficiente 1',
                    dataField: 'IntCoef1',
                    dataType: "number"
                },
                {
                    caption: 'Coeficiente 2',
                    dataField: 'IntCoef2',
                    dataType: "number"
                },
                {
                    caption: 'Coeficiente 3',
                    dataField: 'IntCoef3',
                    dataType: "number"
                },
                {
                    caption: 'Coeficiente 4',
                    dataField: 'IntCoef4',
                    dataType: "number"
                },
                {
                    caption: 'Coeficiente 5',
                    dataField: 'IntCoef5',
                    dataType: "number"
                },
                {
                    caption: 'Ubicación',
                    dataField: 'StrUbicacion',
                    dataType: "string",
                },
                {
                    caption: 'Caracteristicas',
                    dataField: 'StrCaracteristicas',
                    dataType: "string",
                },            
                {
                    caption: 'Bloquea Intereses',
                    dataField: 'BloqueaIntereses',
                    dataType: "boolean",
                },
                {
                    caption: 'Bloquea DF',
                    dataField: 'BloqueaDF',
                    dataType: "boolean",
                },
                {
                    caption: 'Estado Asamblea',
                    dataField: 'IntEstadoAsamblea',
                    dataType: "boolean",
                },
                {
                    caption: 'Matricula',
                    dataField: 'Matricula',
                    dataType: "string",
                    visible: false
                },
                {
                    caption: 'Representante',
                    dataField: 'StrRepresentante',
                    dataType: "string",
                    visible: false
                },
                {
                    caption: 'IntVotos',
                    dataField: 'IntVotos',
                    dataType: "number",
                    visible: false
                },

                {
                    caption: 'DiasSem1',
                    dataField: 'DiasSem1',
                    dataType: "number",
                    visible: false
                },
                {
                    caption: 'DiasFest1',
                    dataField: 'DiasFest1',
                    dataType: "number",
                    visible: false
                },
                {
                    caption: 'Dias1',
                    dataField: 'Dias1',
                    dataType: "string",
                    visible: false
                },
                {
                    caption: 'Incentivo1',
                    dataField: 'Incentivo1',
                    dataType: "number",
                    visible: false
                },
                {
                    caption: 'DiasSem2',
                    dataField: 'DiasSem2',
                    dataType: "number",
                    visible: false
                },
                {
                    caption: 'DiasFest2',
                    dataField: 'DiasFest2',
                    dataType: "number",
                    visible: false
                },
                {
                    caption: 'Dias2',
                    dataField: 'Dias2',
                    dataType: "string",
                    visible: false
                },
                {
                    caption: 'Incentivo2',
                    dataField: 'Incentivo2',
                    dataType: "number",
                    visible: false
                },
                {
                    caption: 'DiasSem3',
                    dataField: 'DiasSem3',
                    dataType: "number",
                    visible: false
                },
                {
                    caption: 'DiasFest3',
                    dataField: 'DiasFest3',
                    dataType: "number",
                    visible: false
                },
                {
                    caption: 'Dias3',
                    dataField: 'Dias3',
                    dataType: "string",
                    visible: false
                },
                {
                    caption: 'Incentivo3',
                    dataField: 'Incentivo3',
                    dataType: "number",
                    visible: false
                },
                {
                    caption: 'IntFactor1',
                    dataField: 'IntFactor1',
                    dataType: "number",
                    visible: false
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
    }
});

//Controlador de gestión de la Locales
app.controller('GestionLocalesController', function GestionLocalesController($scope, $rootScope, $location, SrvComboTabla, SrvListaGenerica, SrvLocales, SrvLocalesPropietarios) {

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
        Datos_Locales_IntFactor1;

    var TipoInmueble = [
        {
            Codigo: 0,
            Descripcion: "General",
        },
        {
            Codigo: 1,
            Descripcion: "Local",
        },
        {
            Codigo: 2,
            Descripcion: "Oficina",
        },
        {
            Codigo: 3,
            Descripcion: "Casa",
        },
        {
            Codigo: 4,
            Descripcion: "Apartamento",
        },
        {
            Codigo: 5,
            Descripcion: "Util",
        },
        {
            Codigo: 6,
            Descripcion: "Zona Común",
        },
        {
            Codigo: 7,
            Descripcion: "Teatro",
        },
        {
            Codigo: 8,
            Descripcion: "Auditorio",
        },
        {
            Codigo: 9,
            Descripcion: "Parqueadero",
        },
        {
            Codigo: 10,
            Descripcion: "Bodega",
        },
        {
            Codigo: 11,
            Descripcion: "Carpa",
        },
        {
            Codigo: 12,
            Descripcion: "Burbuja",
        },
        {
            Codigo: 13,
            Descripcion: "Cajero",
        },
        {
            Codigo: 14,
            Descripcion: "Tapete",
        },
        {
            Codigo: 15,
            Descripcion: "Consultorio",
        },
        {
            Codigo: 99,
            Descripcion: "Otros",
        },
    ];

	Proceso = "Nuevo";
	$('#LocIdLocal').focus();

    var ValidarGestionLocales = "ValidarGestionLocales";
    $("#validacion_Locales").dxValidationSummary(
	{
	    validationGroup: ValidarGestionLocales
	});


    Maestro_LocalesPropietarios_Obtener();

    function Maestro_LocalesPropietarios_Obtener() {

        $("#gridLocalesPropietarios").dxDataGrid({});
        LocalesPropietarios_Storage = [];
        AlmacenLocalesPropietarios = new DevExpress.data.ArrayStore({
            key: "IdSeguridad",
            data: LocalesPropietarios_Storage,
            onPush: function (changes) {
                $("#gridLocalesPropietarios").dxDataGrid("instance").refresh();
            },
        });
        SrvLocalesPropietarios.Obtener().then(function (response) {
            $rootScope.consultarLocalesPropietarios(response);
        });
    }

    function FocoRegistro(registro) {
        setTimeout(function () {
            $("#gridLocalesPropietarios").dxDataGrid({ focusedRowKey: registro });
        }, 500);
    }

    $rootScope.consultarLocalesPropietarios = function (data) {

        LocalesPropietarios = data.Datos;
        $rootScope.cargarLocalesPropietarios(LocalesPropietarios);

        $("#gridLocalesPropietarios").dxDataGrid({
            dataSource: {
                store: AlmacenLocalesPropietarios,
                reshapeOnPush: true,
                pushAggregationTimeout: 100,
            },
            sorting: {
                mode: 'multiple',
            },
            editing: {
                mode: "row",            
                allowUpdating: true,
                allowAdding: true,
                allowDeleting: true,
                useIcons: true,
                "texts": {
                    addRow: "Agregar una fila",
                    cancelAllChanges: "Descartar cambios",
                    cancelRowChanges: "Cancelar",
                    confirmDeleteMessage: "¿Está seguro que quiere eliminar este registro?",
                    deleteRow: "Eliminar",
                    editRow: "Editar",
                    saveAllChanges: "Salvar cambios",
                    saveRowChanges: "Salvar",
                    undeleteRow: "Recuperar",
                    validationCancelChanges: "Cancelar cambios"
                },
            },
            rowAlternationEnabled: true,
            showRowLines: true,
            showColumnLines: true,
            showBorders: true,
            focusedRowEnabled: true,
            allowColumnResizing: true,
            filterRow: {
                visible: true,
                //applyFilter: "auto"
            },
            headerFilter: {
                visible: true
            },
            paging: {
                pageSize: 2
            },
            pager: {
                //showPageSizeSelector: true,
                //allowedPageSizes: [15, 20, 25],
                showInfo: true
            },

            // Insertar
            onRowInserting: function (e) {

                var ObjLocalesPropietarios = ({
                    StrLocal: e.data.StrLocal,
                    StrPropietario: e.data.StrPropietario,
                    IntPorcentaje: e.data.IntPorcentaje
                });

                SrvLocalesPropietarios.Guardar(ObjLocalesPropietarios).then(function (data) {
                    var nuevoLocalesPropietarios = [{
                        //Local: txt_hgi_Horario_Local,
                        //Fecha: data.Datos.Fecha,
                        IdSeguridad: data.Datos.IdSeguridad
                    }];

                    Maestro_LocalesPropietarios_Obtener()
                    FocoRegistro(data.Datos.IdSeguridad);
                    LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
                }).catch(Maestro_LocalesPropietarios_Obtener());
            },

            //Actualizar
            onRowUpdating: function (e) {

                var ObjLocalesPropietarios = ({
                    //Local: txt_hgi_Horario_Local,
                    //Fecha: (e.newData.Fecha == undefined) ? e.oldData.Fecha : e.newData.Fecha,
                    IdSeguridad: e.oldData.IdSeguridad
                });

                SrvLocalesApertura.Editar(ObjLocalesPropietarios).then(function (data) {
                    var LocalesPropietariosActualizado = [{
                        //Local: txt_hgi_Horario_Local,
                        //Fecha: data.Fecha,
                    }]

                    Maestro_LocalesPropietarios_Obtener()
                    FocoRegistro(data.Datos.IdSeguridad);
                    LoadSwalBasic('success', 'Notificación', 'Registro actualizado correctamente.', 'btn btn-success', 'Aceptar');
                }).catch(Maestro_LocalesPropietarios_Obtener());
            },

            //Eliminar
            onRowRemoved: function (e) {
                $rootScope.EliminarRegistro(e.data.IdSeguridad)
            },

            onToolbarPreparing: function (e) {
                var dataGrid = e.component;

                e.toolbarOptions.items.unshift({
                    location: "after",
                    widget: "dxButton",
                    options: {
                        icon: "refresh", elementAttr: { title: "Actualizar" },
                        onClick: function () {
                            Maestro_LocalesPropietarios_Obtener();
                        }
                    }
                })
            },
            columns: [		    
				{
				    caption: 'StrLocal',
				    dataField: 'StrLocal',
                    visible: false
				},
                {
                    caption: 'Propietario',
                    dataField: 'StrPropietario'
                },
                {
                    caption: 'Porcentaje',
                    dataField: 'IntPorcentaje'
                },

            ]
        });
    }

    //Eliminar registro propietarios
    $rootScope.EliminarRegistro = function (Horario) {
        SrvLocalesPropietarios.Eliminar(Horario).then(function (data) {
            AlmacenLocalesPropietarios.push([{
                type: "remove",
                key: Horario
            }]);

            $("#gridLocalesPropietarios").dxDataGrid("instance").refresh();
            DevExpress.ui.notify("Registro eliminado con éxito", 'success', 3000);
        });
    }

    $rootScope.cargarLocalesPropietarios = function (data) {
        if (data != "") {
            data.forEach(function (d) {
                LocalesPropietarios_Storage = d;
                AlmacenLocalesPropietarios.push([{ type: "insert", data: LocalesPropietarios_Storage }]);
            });
        }
    }
    

    // Código
    $('#txtLocales_StrIdLocal').dxTextBox({
        tabIndex: codpermiso_Locales + '00',
        accessKey: 'Locales_StrIdLocal',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Locales_StrIdLocal = data.value;

            // Validar campo vacío
            if (Datos_Locales_StrIdLocal == '' || Datos_Locales_StrIdLocal == null) {
                $('#txtLocales_StrIdLocal').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionLocales,
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Código requerido(a)'
                    },
                    ]
                });
            }
        },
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

    $('#txtLocales_StrDescripcion').dxTextBox({
        tabIndex: codpermiso_Locales + '01',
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
                        message: 'Descripción requerido(a)'
                    },
                    ]
                });
            }
        },
    }).dxValidator({
        validationGroup: ValidarGestionLocales,
        validationRules: [
        {
            type: 'required',
            message: 'Descripción requerido(a)'
        },
        {
            type: "stringLength",
            max: 50,
            min: 1,
            message: "Descripción permite máximo 150 caracteres."
        }
        ]
    });


    //Cargar lista lookup tipo inmueble
    var listaLookupTipo = CargarListaLookup("", "txtLocales_IntTipoLocal", "Tipo", "Codigo", "Descripcion", codpermiso_Locales + '06');
    $('#txtLocales_IntTipoLocal').dxLookup({
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        items: TipoInmueble,
        tabIndex: codpermiso_Locales + '06',
        accessKey: 'Locales_IntTipoLocal',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Locales_IntTipoLocal = data.value;
            //Se obtiene el index actual
            var index = $("#txtLocales_IntTipoLocal").dxLookup("instance").option().tabIndex;
            envia_foco_al_siguiente_campo(Number(index));
        },
    });

    $('#txtLocales_IntArea1').dxTextBox({
        tabIndex: codpermiso_Locales + '07',
        accessKey: 'Locales_IntArea1',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Locales_IntArea1 = data.value;
        },
    });

    $('#txtLocales_IntArea2').dxTextBox({
        tabIndex: codpermiso_Locales + '08',
        accessKey: 'Locales_IntArea2',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Locales_IntArea2 = data.value;
        }
    });

    $('#txtLocales_Matricula').dxTextBox({
        tabIndex: codpermiso_Locales + '96',
        accessKey: 'Locales_Matricula',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Locales_Matricula = data.value;
        },
    }).dxValidator({
        validationGroup: ValidarGestionLocales,
        validationRules: [
        {
            type: "stringLength",
            max: 50,
            message: "Matricula permite máximo 50 caracteres."
        }
        ]
    });

    $('#txtLocales_PropietarioAsamblea').dxTextBox({
        readOnly: true,
    });
    $('#txtLocales_RepLegal').dxTextBox({
        readOnly: true,
    });


    //Cargar lista lookup tercero (Prop.Ppal)
    var listaLookupTercero = CargarListaLookup("api/Terceros/Obtener?valida_permiso=false", "txtLocales_StrPropietario", "Propietario Principal", "StrIdTercero", "StrNombre", codpermiso_Locales + '02');
    $('#txtLocales_StrPropietario').dxLookup({
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        tabIndex: codpermiso_Locales + '02',
        accessKey: 'Locales_StrPropietario',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Locales_StrPropietario = data.value;
            //Se obtiene el index actual
            var index = $("#txtLocales_StrPropietario").dxLookup("instance").option().tabIndex;
            // Validar campo vacío
            if (Datos_Locales_StrPropietario == '' || Datos_Locales_StrPropietario == null) {
                $('#txtLocales_StrPropietario').dxLookup({}).dxValidator({
                    validationGroup: ValidarGestionLocales,
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Propietario requerido(a)'
                    },
                    ]
                });
            }
            envia_foco_al_siguiente_campo(Number(index));
        },
    }).dxValidator({
        validationGroup: ValidarGestionLocales,
        validationRules: [
            {
                type: 'required',
                message: 'Propietario requerido(a)'
            }
        ]
    });


    //Cargar lista lookup tercero (Arrendatario)
    var listaLookupTercero = CargarListaLookup("api/Terceros/Obtener?valida_permiso=false", "txtLocales_StrArrendatario", "Arrendatario", "StrIdTercero", "StrNombre", codpermiso_Locales + '03');
    $('#txtLocales_StrArrendatario').dxLookup({
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        tabIndex: codpermiso_Locales + '03',
        accessKey: 'Locales_StrArrendatario',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Locales_StrArrendatario = data.value;
            //Se obtiene el index actual
            var index = $("#txtLocales_StrArrendatario").dxLookup("instance").option().tabIndex;
            // Validar campo vacío
            if (Datos_Locales_StrArrendatario == '' || Datos_Locales_StrArrendatario == null) {
                $('#txtLocales_StrArrendatario').dxLookup({}).dxValidator({
                    validationGroup: ValidarGestionLocales,
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Arrendatario requerido(a)'
                    },
                    ]
                });
            }
            envia_foco_al_siguiente_campo(Number(index));
        },
    }).dxValidator({
        validationGroup: ValidarGestionLocales,
        validationRules: [
            {
                type: 'required',
                message: 'Arrendatario requerido(a)'
            }
        ]
    });

    //Cargar lista lookup tercero (Administrador)
    var listaLookupTercero = CargarListaLookup("api/Terceros/Obtener?valida_permiso=false", "txtLocales_StrAdministrador", "Administrador", "StrIdTercero", "StrNombre", codpermiso_Locales + '04');
    $('#txtLocales_StrAdministrador').dxLookup({
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        tabIndex: codpermiso_Locales + '04',
        accessKey: 'Locales_StrAdministrador',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Locales_StrAdministrador = data.value;
            //Se obtiene el index actual
            var index = $("#txtLocales_StrAdministrador").dxLookup("instance").option().tabIndex;
            // Validar campo vacío
            if (Datos_Locales_StrAdministrador == '' || Datos_Locales_StrAdministrador == null) {
                $('#txtLocales_StrAdministrador').dxLookup({}).dxValidator({
                    validationGroup: ValidarGestionLocales,
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Administrador requerido(a)'
                    },
                    ]
                });
            }
            envia_foco_al_siguiente_campo(Number(index));
        },
    }).dxValidator({
        validationGroup: ValidarGestionLocales,
        validationRules: [
            {
                type: 'required',
                message: 'Administrador requerido(a)'
            }
        ]
    });

    //Cargar lista lookup tercero (Representante)
    var listaLookupTercero = CargarListaLookup("api/Terceros/Obtener?valida_permiso=false", "txtLocales_StrRepresentante", "Representante", "StrIdTercero", "StrNombre", codpermiso_Locales + '95');
    $('#txtLocales_StrRepresentante').dxLookup({
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        tabIndex: codpermiso_Locales + '95',
        accessKey: 'Locales_StrRepresentante',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Locales_StrRepresentante = data.value;
            //Se obtiene el index actual
            var index = $("#txtLocales_StrRepresentante").dxLookup("instance").option().tabIndex;
            // Validar campo vacío
            if (Datos_Locales_StrRepresentante == '' || Datos_Locales_StrRepresentante == null) {
                $('#txtLocales_StrRepresentante').dxLookup({}).dxValidator({
                    validationGroup: ValidarGestionLocales,
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Representante requerido(a)'
                    },
                    ]
                });
            }
            envia_foco_al_siguiente_campo(Number(index));
        },
    }).dxValidator({
        validationGroup: ValidarGestionLocales,
        validationRules: [
            {
                type: 'required',
                message: 'Representante requerido(a)'
            }
        ]
    });

    //Cargar lista lookup tercero (Delegado)
    var listaLookupTercero = CargarListaLookup("api/Terceros/Obtener?valida_permiso=false", "txtLocales_StrDelegado", "Delegado", "StrIdTercero", "StrNombre", codpermiso_Locales + '05');
    $('#txtLocales_StrDelegado').dxLookup({
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        tabIndex: codpermiso_Locales + '05',
        accessKey: 'Locales_StrDelegado',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Locales_StrDelegado = data.value;
            //Se obtiene el index actual
            var index = $("#txtLocales_StrDelegado").dxLookup("instance").option().tabIndex;
            // Validar campo vacío
            if (Datos_Locales_StrDelegado == '' || Datos_Locales_StrDelegado == undefined) {
                $('#txtLocales_StrDelegado').dxLookup({}).dxValidator({
                    validationGroup: ValidarGestionLocales,
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Delegado requerido(a)'
                    },
                    ]
                });
            }
            envia_foco_al_siguiente_campo(Number(index));
        },
    }).dxValidator({
        validationGroup: ValidarGestionLocales,
        validationRules: [
            {
                type: 'required',
                message: 'Delegado requerido(a)'
            },
            {
                type: "stringLength",
                max: 50,
                message: "Delegado permite máximo 50 caracteres."
            }
        ]
    });

    $('#txtLocales_StrUbicacion').dxTextBox({
        tabIndex: codpermiso_Locales + '14',
        accessKey: 'Locales_StrUbicacion',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Locales_StrUbicacion = data.value;
        },
    }).dxValidator({
        validationGroup: ValidarGestionLocales,
        validationRules: [
        {
            type: "stringLength",
            max: 50,
            message: "Ubicación permite máximo 50 caracteres."
        }
        ]
    });

    $('#txtLocales_StrCaracteristicas').dxTextArea({
        tabIndex: codpermiso_Locales + '18',
        accessKey: 'Locales_StrCaracteristicas',
        height: 90,
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Locales_StrCaracteristicas = data.value;
        },
    }).dxValidator({
        validationGroup: ValidarGestionLocales,
        validationRules: [
        {
            type: "stringLength",
            max: 1000,
            message: "Caracteristicas permite máximo 50 caracteres."
        }
        ]
    });

    $('#txtLocales_IntVotos').dxTextBox({
        tabIndex: codpermiso_Locales + '93',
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
                        message: 'Votos requerido(a)'
                    },
                    ]
                });
            }
        },
    }).dxValidator({
        validationGroup: ValidarGestionLocales,
        validationRules: [
        {
            type: 'required',
            message: 'Votos requerido(a)'
        },
        ]
    });

    $('#txtLocales_IntCoef1').dxNumberBox({
        tabIndex: codpermiso_Locales + '09',
        accessKey: 'Locales_IntCoef1',
        format: {
            type: "fixedPoint",
            precision: ptro_gen_valor_decimales
        },
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Locales_IntCoef1 = data.value;

            // Validar campo vacío
            if (Datos_Locales_IntCoef1 == '' || Datos_Locales_IntCoef1 == null) {
                $('#txtLocales_IntCoef1').dxNumberBox({})
            }
        },
    });

    $('#txtLocales_IntCoef2').dxNumberBox({
        tabIndex: codpermiso_Locales + '10',
        accessKey: 'Locales_IntCoef2',
        format: {
            type: "fixedPoint",
            precision: ptro_gen_valor_decimales
        },
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Locales_IntCoef2 = data.value;

            // Validar campo vacío
            if (Datos_Locales_IntCoef2 == '' || Datos_Locales_IntCoef2 == null) {
                $('#txtLocales_IntCoef2').dxNumberBox({})
            }
        },
    });

    $('#txtLocales_IntCoef3').dxNumberBox({
        tabIndex: codpermiso_Locales + '11',
        accessKey: 'Locales_IntCoef3',
        format: {
            type: "fixedPoint",
            precision: ptro_gen_valor_decimales
        },
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Locales_IntCoef3 = data.value;

            // Validar campo vacío
            if (Datos_Locales_IntCoef3 == '' || Datos_Locales_IntCoef3 == null) {
                $('#txtLocales_IntCoef3').dxNumberBox({})
            }
        },
    });

    $('#txtLocales_IntCoef4').dxNumberBox({
        tabIndex: codpermiso_Locales + '12',
        accessKey: 'Locales_IntCoef4',
        format: {
            type: "fixedPoint",
            precision: ptro_gen_valor_decimales
        },
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Locales_IntCoef4 = data.value;

            // Validar campo vacío
            if (Datos_Locales_IntCoef4 == '' || Datos_Locales_IntCoef4 == null) {
                $('#txtLocales_IntCoef4').dxNumberBox({})
            }
        },
    });

    $('#txtLocales_IntCoef5').dxNumberBox({
        tabIndex: codpermiso_Locales + '13',
        accessKey: 'Locales_IntCoef5',
        format: {
            type: "fixedPoint",
            precision: ptro_gen_valor_decimales
        },
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Locales_IntCoef5 = data.value;

            // Validar campo vacío
            if (Datos_Locales_IntCoef5 == '' || Datos_Locales_IntCoef5 == null) {
                $('#txtLocales_IntCoef5').dxNumberBox({})
            }
        },
    });

    $('#txtLocales_BloqueaIntereses').dxCheckBox({
        tabIndex: codpermiso_Locales + '15',
        value: false,
        text: 'Bloquea Intereses',
        onValueChanged: function (data) {
            Datos_Locales_BloqueaIntereses = (data.value) ? 1 : 0;
        }
    });

    $('#txtLocales_BloqueaDF').dxCheckBox({
        tabIndex: codpermiso_Locales + '16',
        value: false,
        text: 'Bloquea Desc. Fin',
        onValueChanged: function (data) {
            Datos_Locales_BloqueaDF = (data.value) ? 1 : 0;
        }
    });

    $('#txtLocales_DiasSem1').dxTextBox({
        tabIndex: codpermiso_Locales + '92',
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
        tabIndex: codpermiso_Locales + '91',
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
        tabIndex: codpermiso_Locales + '90',
        accessKey: 'Locales_Dias1',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Locales_Dias1 = data.value;
        },
    }).dxValidator({
        validationGroup: ValidarGestionLocales,
        validationRules: [
        {
            type: "stringLength",
            max: 200,
            message: "Dias 1 permite máximo 200 caracteres."
        }
        ]
    });

    $('#txtLocales_Incentivo1').dxTextBox({
        tabIndex: codpermiso_Locales + '89',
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
        tabIndex: codpermiso_Locales + '88',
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
        tabIndex: codpermiso_Locales + '87',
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
        tabIndex: codpermiso_Locales + '86',
        accessKey: 'Locales_Dias2',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Locales_Dias2 = data.value;
        },
    }).dxValidator({
        validationGroup: ValidarGestionLocales,
        validationRules: [
        {
            type: "stringLength",
            max: 200,
            message: "Dias 2 permite máximo 200 caracteres."
        }
        ]
    });

    $('#txtLocales_Incentivo2').dxTextBox({
        tabIndex: codpermiso_Locales + '85',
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
        tabIndex: codpermiso_Locales + '84',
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
        tabIndex: codpermiso_Locales + '83',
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
        tabIndex: codpermiso_Locales + '82',
        accessKey: 'Locales_Dias3',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Locales_Dias3 = data.value;
        },
    }).dxValidator({
        validationGroup: ValidarGestionLocales,
        validationRules: [
        {
            type: "stringLength",
            max: 200,
            message: "Dias 3 permite máximo 200 caracteres."
        }
        ]
    });

    $('#txtLocales_Incentivo3').dxTextBox({
        tabIndex: codpermiso_Locales + '81',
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
    }).dxValidator({
        validationGroup: ValidarGestionLocales,
        validationRules: [
        {
            type: 'required',
            message: 'Incentivo3 requerido(a)'
        },
        ]
    });

    $('#txtLocales_IntEstadoAsamblea').dxCheckBox({
        tabIndex: codpermiso_Locales + '17',
        text: 'Activo Asamblea',
        value: 1,
		onValueChanged: function (data) {
		    Datos_Locales_IntEstadoAsamblea = (data.value) ? 1 : 0;
		}
    });

    $('#txtLocales_IntFactor1').dxTextBox({
        tabIndex: codpermiso_Locales + '80',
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
        tabIndex: codpermiso_Locales + '19',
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
                        message: 'Código requerido(a)'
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
                        message: 'Descripción requerido(a)'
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


            // Validar campo vacío
            if (Datos_Locales_StrPropietario == '' || Datos_Locales_StrPropietario == null) {
                $('#txtLocales_StrPropietario').dxLookup({}).dxValidator({
                    validationGroup: ValidarGestionLocales,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Propietario requerido(a)'
                    },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_Locales_StrArrendatario == '' || Datos_Locales_StrArrendatario == null) {
                $('#txtLocales_StrArrendatario').dxLookup({}).dxValidator({
                    validationGroup: ValidarGestionLocales,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Arrendatario requerido(a)'
                    },
                    ]
                });
            }


            // Validar campo vacío
            if (Datos_Locales_StrAdministrador == '' || Datos_Locales_StrAdministrador == null) {
                $('#txtLocales_StrAdministrador').dxLookup({}).dxValidator({
                    validationGroup: ValidarGestionLocales,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Administrador requerido(a)'
                    },
                    ]
                });
            }


            // Validar campo vacío
            if (Datos_Locales_StrRepresentante == '' || Datos_Locales_StrIdLocal == null) {
                $('#txtLocales_StrRepresentante').dxLookup({}).dxValidator({
                    validationGroup: ValidarGestionLocales,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Representante requerido(a)'
                    },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_Locales_StrDelegado == '' || Datos_Locales_StrDelegado == null) {
                $('#txtLocales_StrDelegado').dxLookup({}).dxValidator({
                    validationGroup: ValidarGestionLocales,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Representante requerido(a)'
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

            if (Datos_Locales_StrRepresentante == null) {
                Datos_Locales_StrRepresentante = 0
            }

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
			    $('#LocIdLocal').focus();
			}
			);
        }

        //Editar
        if (Proceso == "Editar") {

            if (Datos_Locales_StrRepresentante == null) {
                Datos_Locales_StrRepresentante = 0
            }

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
                $('#LocIdLocal').focus();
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

        $('input[accesskey="Locales_StrIdLocal"]').attr('id', 'txtLocales_StrDescripcion');
        setTimeout(function () {
            $('#txtLocales_StrDescripcion').focus();
        }, 200);
    }

    //Editar
    $rootScope.editarLocales = function (data) {
        CodigoLocalesGlobal = data.StrIdLocal;
        //MODIFICAR EL SEGUNDO PARAMETRO SEGUN SEA EL CASO (BLOQUEO)
        Set_Locales_StrIdLocal(data.StrIdLocal, true);
        Set_Locales_StrDescripcion(data.StrDescripcion, false);
        Set_Locales_IntTipoLocal(data.IntTipoLocal, false);
        Set_Locales_IntArea1(data.IntArea1, false);
        Set_Locales_IntArea2(data.IntArea2, false);
        Set_Locales_Matricula(data.Matricula, false);
        Set_Locales_StrPropietario(data.StrPropietario, false);
        Set_Locales_StrArrendatario(data.StrArrendatario, false);
        Set_Locales_StrAdministrador(data.StrAdministrador, false);
        Set_Locales_StrRepresentante(data.StrRepresentante, false);
        Set_Locales_StrDelegado(data.StrDelegado, false);
        Set_Locales_StrUbicacion(data.StrUbicacion, false);
        Set_Locales_StrCaracteristicas(data.StrCaracteristicas, false);
        Set_Locales_IntVotos(data.IntVotos, false);
        Set_Locales_IntCoef1(data.IntCoef1, false);
        Set_Locales_IntCoef2(data.IntCoef2, false);
        Set_Locales_IntCoef3(data.IntCoef3, false);
        Set_Locales_IntCoef4(data.IntCoef4, false);
        Set_Locales_IntCoef5(data.IntCoef5, false);
        Set_Locales_BloqueaIntereses(data.BloqueaIntereses, false);
        Set_Locales_BloqueaDF(data.BloqueaDF, false);
        Set_Locales_DiasSem1(data.DiasSem1, false);
        Set_Locales_DiasFest1(data.DiasFest1, false);
        Set_Locales_Dias1(data.Dias1, false);
        Set_Locales_Incentivo1(data.Incentivo1, false);
        Set_Locales_DiasSem2(data.DiasSem2, false);
        Set_Locales_DiasFest2(data.DiasFest2, false);
        Set_Locales_Dias2(data.Dias2, false);
        Set_Locales_Incentivo2(data.Incentivo2, false);
        Set_Locales_DiasSem3(data.DiasSem3, false);
        Set_Locales_DiasFest3(data.DiasFest3, false);
        Set_Locales_Dias3(data.Dias3, false);
        Set_Locales_Incentivo3(data.Incentivo3, false);
        Set_Locales_IntEstadoAsamblea(data.IntEstadoAsamblea, false);
        Set_Locales_IntFactor1(data.IntFactor1, false);


        Proceso = "Editar";


        $("#txtLocales_Descripcion").dxTextBox({ value: data.StrDescripcion });

        //MODIFICAR "CONTROLADOR_CAMPO" por el campo siguiente que debe tener el focus al editar
        $('input[accesskey="Locales_StrDescripcion"]').attr('id', 'LocDescripcion');
        setTimeout(function () {
            $('#LocDescripcion').focus();
        }, 200);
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
        Set_Locales_IntEstadoAsamblea(true, false);
        Set_Locales_IntFactor1('', false);


        Proceso = "Nuevo";
        $('.validation-summary-errors').remove();
    }

    $("#BtnCancelarLocales").dxButton({
        tabIndex: codpermiso_Locales + '20',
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
    $('#txtLocales_IntTipoLocal').dxLookup({ value: IntTipoLocal_Locales, disabled: deshabilitado }).dxValidator({ validationRules: [] });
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
    $('#txtLocales_StrPropietario').dxLookup({ value: StrPropietario_Locales, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Locales_StrArrendatario(StrArrendatario_Locales, deshabilitado) {
    $('#txtLocales_StrArrendatario').dxLookup({ value: StrArrendatario_Locales, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Locales_StrAdministrador(StrAdministrador_Locales, deshabilitado) {
    $('#txtLocales_StrAdministrador').dxLookup({ value: StrAdministrador_Locales, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Locales_StrRepresentante(StrRepresentante_Locales, deshabilitado) {
    $('#txtLocales_StrRepresentante').dxLookup({ value: StrRepresentante_Locales, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Locales_StrDelegado(StrDelegado_Locales, deshabilitado) {
    $('#txtLocales_StrDelegado').dxLookup({ value: StrDelegado_Locales, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Locales_StrUbicacion(StrUbicacion_Locales, deshabilitado) {
    $('#txtLocales_StrUbicacion').dxTextBox({ value: StrUbicacion_Locales, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Locales_StrCaracteristicas(StrCaracteristicas_Locales, deshabilitado) {
    $('#txtLocales_StrCaracteristicas').dxTextArea({ value: StrCaracteristicas_Locales, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Locales_IntVotos(IntVotos_Locales, deshabilitado) {
    $('#txtLocales_IntVotos').dxTextBox({ value: IntVotos_Locales, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Locales_IntCoef1(IntCoef1_Locales, deshabilitado) {
    $('#txtLocales_IntCoef1').dxNumberBox({ value: IntCoef1_Locales, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Locales_IntCoef2(IntCoef2_Locales, deshabilitado) {
    $('#txtLocales_IntCoef2').dxNumberBox({ value: IntCoef2_Locales, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Locales_IntCoef3(IntCoef3_Locales, deshabilitado) {
    $('#txtLocales_IntCoef3').dxNumberBox({ value: IntCoef3_Locales, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Locales_IntCoef4(IntCoef4_Locales, deshabilitado) {
    $('#txtLocales_IntCoef4').dxNumberBox({ value: IntCoef4_Locales, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Locales_IntCoef5(IntCoef5_Locales, deshabilitado) {
    $('#txtLocales_IntCoef5').dxNumberBox({ value: IntCoef5_Locales, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Locales_BloqueaIntereses(BloqueaIntereses_Locales, deshabilitado) {
    $('#txtLocales_BloqueaIntereses').dxCheckBox({ value: BloqueaIntereses_Locales, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Locales_BloqueaDF(BloqueaDF_Locales, deshabilitado) {
    $('#txtLocales_BloqueaDF').dxCheckBox({ value: BloqueaDF_Locales, disabled: deshabilitado }).dxValidator({ validationRules: [] });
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
    $('#txtLocales_IntEstadoAsamblea').dxCheckBox({ value: IntEstadoAsamblea_Locales, disabled: deshabilitado }).dxValidator({ validationRules: [] });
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

