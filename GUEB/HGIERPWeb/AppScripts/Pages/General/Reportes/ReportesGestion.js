const MaestroReportes_codigoPermiso = 23500120;

MaestroReportes_Storage = [];
AlmacenReportes = new DevExpress.data.ArrayStore({
    key: "StrIdReporte",
    data: MaestroReportes_Storage
});

Reportes_Columnas_Storage = [];
AlmacenReportesColumnas = new DevExpress.data.ArrayStore({
    key: "StrColumna",
    data: Reportes_Columnas_Storage
});

const filtrosFechas = [
    {
        ID: 0,
        DESCRIPCION: 'Fechas'
    },
    {
        ID: 1,
        DESCRIPCION: 'Periodos'
    },
    {
        ID: 2,
        DESCRIPCION: 'Ninguno'
    },
]

//Cotrolador de Consulta de Grid
app.controller('ConsultaReportesController', function ConsultaReportesController($scope, $rootScope, $location, SrvReportes) {

    $rootScope.ObtenerReportes = function () {
        MaestroReportes_Storage = [];

        SrvReportes.ObtenerReportesTodos().then(function (response) {

            Eliminar = response.Eliminar;
            Agregar = response.Ingresar;
            Editar = response.Editar
            AlmacenReportes = new DevExpress.data.ArrayStore({
                key: "StrIdReporte",
                data: response.Datos
            });

            //Cargar Grid
            $("#gridReportes").dxDataGrid({
                dataSource: {
                    store: AlmacenReportes,
                    reshapeOnPush: true
                },
                "export": {
                    enabled: true,
                    fileName: "Reportes",
                    id: "BtnExportar",
                    allowExportSelectedData: false, texts: { exportAll: "Exportar a Excel" }
                },
                rowAlternationEnabled: true,
                showRowLines: true,
                showColumnLines: true,
                showBorders: true,
                focusedRowEnabled: true,
                keyExpr: "StrIdReporte",
                filterRow: {
                    visible: true,
                    applyFilter: "auto"
                },
                headerFilter: {
                    visible: true
                },
                paging: {
                    pageSize: 10
                },
                pager: {
                    showPageSizeSelector: true,
                    allowedPageSizes: [10, 15, 20],
                    showInfo: true
                },
                columnChooser: {
                    enabled: true,
                    mode: "select",
                    title: "Selector de columnas"
                },
                onContentReady: function (e) {
                    $("#gridReportes").dxDataGrid({
                        onToolbarPreparing: function (e) {
                            e.toolbarOptions.items.unshift({

                                location: "after",
                                widget: "dxButton",
                                options: {
                                    icon: "refresh", elementAttr: { title: "Actualizar" },
                                    onClick: function () {
                                        $rootScope.ObtenerReportes();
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
                                            ReportesIrAGestion();
                                            $rootScope.nuevoReporte();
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
                                $rootScope.ObtenerReportes();
                            }
                        }
                    },
                    {
                        location: "after",
                        widget: "dxButton",

                        options: {
                            icon: "add", elementAttr: { title: "Nuevo" },
                            onClick: function () {
                                ReportesIrAGestion();
                                $rootScope.nuevoReporte();
                            }
                        }
                    })
                },
                onFocusedRowChanged: function (e) {
                    try {
                        CodigoReporteGlobal = e.row.key;
                    } catch (e) {
                        $("#gridReportes").dxDataGrid("instance").refresh();
                    }
                },
                columns: [
                    {
                        caption: "Gestión",
                        width: 52,
                        showInColumnChooser: false,
                        cellTemplate: function (container, options) {

                            Editar = (Editar == true || Editar == "visibility") ? "visibility" : "hidden";
                            Eliminar = (Eliminar == true || Eliminar == "visibility") ? "visibility" : "hidden";

                            $("<div>")
                                .append(
                                    $("<a style='display: inline-block; text-decoration: none;  margin-right:10px; visibility:" + Editar + " '  title='Editar' class='dx-link dx-link-edit dx-icon-edit' ></a>&nbsp;&nbsp; ").dxButton({
                                        elementAttr: { title: "Editar" },
                                        onClick: function () {
                                            ReportesIrAGestion();

                                            $rootScope.editarReporte(options.data);
                                        }
                                    }).removeClass("dx-button dx-button-normal dx-widget")
                            )
                            .append(
                                    $("<a style='display: inline-block; text-decoration: none; visibility:" + Eliminar + "' class='dx-link dx-link-delete dx-icon-trash'></a>&nbsp;&nbsp;").dxButton({
                                        elementAttr: { title: "Eliminar" },
                                        onClick: function () {
                                            LoadSwalConfirm('error', 'Eliminar', '¿Desea eliminar el registro ' + options.data.StrIdReporte + '?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.EliminarReporte, options.data.StrIdReporte);
                                        }
                                    }).removeClass("dx-button dx-button-normal dx-widget")
                            )
                                .append($(""))
                                .appendTo(container);
                        }
                    },
                    {
                        dataField: "StrIdReporte",
                        caption: "Código",
                        dataType: "string",
                        width: "20%",
                    },
                    {
                        caption: "Descripción",
                        dataField: "StrDescripcion",
                        dataType: "string"
                    },
                    {
                        caption: "Tipo de filtro",
                        dataField: "IntTipoFiltro",
                        lookup: {
                            dataSource: filtrosFechas,
                            displayExpr: 'DESCRIPCION',
                            valueExpr: 'ID',
                        },
                    },
                    //{
                    //    dataField: "IntEdicion",
                    //    caption: "Edición",
                    //    dataType: "number",
                    //},
                    {
                        caption: "Activo",
                        dataField: "Activado",
                        dataType: "boolean"
                    }
                ]
            });
        });
    }

    $rootScope.ObtenerReportes();
    function CargarReportes(data) {
        if (data != "") {
            data.forEach(function (d) {
                Documentos = d;
                AlmacenReportes.push([{ type: "insert", data: Documentos }]);
            });
        }
    }
    ////**************************************************************************


    $scope.CodigoReporte;
    //Consultar Reportes
    $rootScope.consultarReportes = function (data) {
        Reportes = data;
        $rootScope.cargarReportes(Reportes);
        $("#gridReportes").dxDataGrid({
            dataSource: {
                store: AlmacenReportes,
                reshapeOnPush: true
            }
        });
        $("#gridReportes").dxDataGrid("instance").refresh();
    }

    //Eliminar Reporte
    $rootScope.EliminarReporte = function (Reporte) {
        SrvReportes.Eliminar(Reporte).then(function (data) {
            DevExpress.ui.notify("Registro eliminado con éxito", 'success', 3000);
            $rootScope.ObtenerReportes();
        });
    }

    //Boton actualizar
    $("#BtnActualizarReporte").dxButton({
        icon: "refresh", elementAttr: { title: "Actualizar" },
        onClick: function (e) {
            $rootScope.ObtenerReportes();
        }
    });

    //Carga los Datos al array
    $rootScope.cargarReportes = function (data) {
        if (data != "") {
            data.forEach(function (d) {
                MaestroReportes_Storage = d;
                AlmacenReportes.push([{ type: "insert", data: MaestroReportes_Storage }]);
            });
        }
    }
});

//Controlador de gestión del Reporte
app.controller('GestionReportesController', function GestionReportesController($scope, $rootScope, $location, SrvReportes, SrvComboTabla) {
    // Instanciar variables
    var DatosReporte_StrIdReporte;
    var DatosReporte_StrDescripcion;
    var IdSeguridad_Reporte = '';
    var ValidarGestionReportes = "ValidarGestionReportes";

    $("#summary_Reportes").dxValidationSummary(
	{
	    validationGroup: ValidarGestionReportes
	});

    // Lista de aplicativos
    const MaestroReportes_Aplicativos = [
        {
            Aplicacion: 23,
            Descripcion: 'Administrativo'
        },
        {
            Aplicacion: 24,
            Descripcion: 'Contable'
        },
        {
            Aplicacion: 25,
            Descripcion: 'Nómina'
        },
        {
            Aplicacion: 26,
            Descripcion: 'POS'
        },
        {
            Aplicacion: 27,
            Descripcion: 'CRM'
        },
        {
            Aplicacion: 28,
            Descripcion: 'WMS'
        },
        {
            Aplicacion: 100,
            Descripcion: 'Pivot'
        }
    ];

    const MaestroReportes_ModoCont = [
       {
           ID: 0,
           Descripcion: 'SOLO PCGA'
       },
       {
           ID: 1,
           Descripcion: 'SOLO NIIF'
       },
       {
           ID: 2,
           Descripcion: 'TODOS'
       }
    ];

    const MaestroReportes_TipoFiltro = [
       {
           ID: 0,
           Descripcion: 'LISTA FIJA'
       },
       {
           ID: 1,
           Descripcion: 'TABLA'
       }
    ];

    const Ediciones = [
    {
        ID: -1,
        DESCRIPCION: 'Happgi Lite'
    },
    {
        ID: 1,
        DESCRIPCION: 'Happgi Plus'
    },
    {
        ID: 2,
        DESCRIPCION: 'ERP Web Estandar'
    },
    {
        ID: 3,
        DESCRIPCION: 'ERP Web Avanzada'
    }]

    // Código
    $("#txtIdReporte").dxTextBox({
        label: "Código",
        tabIndex: MaestroReportes_codigoPermiso + 3,
        accessKey: "StrIdReporte",
        onValueChanged: function (data) {
            DatosReporte_StrIdReporte = data.value;
        },
        onFocusOut: function (data) {
            if (Proceso == "Nuevo") {
                MaestroExiste(AlmacenReportes, "StrIdReporte", "StrDescripcion", data.component._changedValue);
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionReportes,
        validationRules: [
            {
                type: "required",
                message: "Debe Indicar el código del Reporte "
            },
            {
                type: "stringLength",
                max: 50,
                min: 1,
                message: "El código del Reporte  no puede ser mayor a 50 caracteres"
            }
        ]
    });

    // Descripción
    $("#txtReporte_Descripcion").dxTextBox({
        label: "Descripción",
        tabIndex: MaestroReportes_codigoPermiso + 4,
        name: "Descripcion",
        onValueChanged: function (data) {
            DatosReporte_StrDescripcion = data.value;
        }
    }).dxValidator({
        validationGroup: ValidarGestionReportes,
        validationRules: [{
            type: "required",
            message: "Debe indicar la descripción del Reporte "
        }, {
            type: "stringLength",
            max: 50,
            min: 0,
            message: "La descripción del Reporte  no puede ser mayor a 50 caracteres"
        }]
    });

    // Tipo de filtro
    $('#txtReporte_Tipo_Filtro').dxLookup({
        label: "Tipo de filtro",
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: false,
        },
        tabIndex: MaestroReportes_codigoPermiso + 5,
        items: filtrosFechas,
        displayExpr: 'DESCRIPCION',
        valueExpr: 'ID',
    }).dxValidator({
        validationGroup: ValidarGestionReportes
    });

    // Edición
    //$('#txtReporte_Edicion').dxLookup({
    //    label: "Edición",
    //    dropDownOptions: {
    //        hideOnOutsideClick: true,
    //        showTitle: false,
    //    },
    //    tabIndex: MaestroReportes_codigoPermiso + 6,
    //    items: Ediciones,
    //    displayExpr: 'DESCRIPCION',
    //    valueExpr: 'ID',
    //}).dxValidator({
    //    validationGroup: ValidarGestionReportes
    //});

    // Estado
    $("#txtReporte_Estado_Activo").dxCheckBox({
        tabIndex: MaestroReportes_codigoPermiso + 7,
        name: "Activo",
        text: 'Activo',
        value: false
    });

    // Diseñar
    $("#btnreporte_disenio").dxButton({
        tabIndex: MaestroReportes_codigoPermiso + 8,
        icon: 'edit',
        text: "Diseñar",
        type: "normal",
        onClick: function (e) {

            $.ajax({
                url: sessionStorage.getItem("RutaServicios") + '/api/ObtenerAutenticacion', type: 'GET',
                headers:
				{
				    'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
				},
                success: function (datos) {
                    OpenNewWindowPost(sessionStorage.getItem("RutaServicios") + "/Views/Query.aspx", {
                        auth: JSON.stringify(datos),
                        IdSeguridad: IdSeguridad_Reporte,
                        url_retorno: window.location
                    });
                }
            });
        }
    });

    /**
     * BOTONES
     */
    // Botón Guardar
    $("#BtnGuardarReportes").dxButton({
        tabIndex: MaestroReportes_codigoPermiso + 9,
        icon: 'save',
        text: "Guardar",
        type: "default",
        validationGroup: ValidarGestionReportes,
        onClick: function (e) {

            // Código

            if (DatosReporte_StrIdReporte == '' || DatosReporte_StrIdReporte == null || DatosReporte_StrIdReporte.lenght > 3) {
                $("#txtIdReporte").dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionReportes,
                    validationRules: [
                        {
                            type: "required",
                            message: "Debe Indicar el código del Reporte "
                        },
                        {
                            type: "stringLength",
                            max: 3,
                            min: 1,
                            message: "El código del Reporte no puede ser mayor a 3 caracteres"
                        }
                    ]
                });
            }

            // Descripción
            if (DatosReporte_StrDescripcion == '' || DatosReporte_StrDescripcion == null || DatosReporte_StrDescripcion.lenght > 50) {
                $("#txtReporte_Descripcion").dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionReportes,
                    validationRules: [{
                        type: "required",
                        message: "Debe indicar la descripción del Reporte "
                    }, {
                        type: "stringLength",
                        max: 50,
                        min: 0,
                        message: "La descripción del Reporte no puede ser mayor a 50 caracteres"
                    }]
                });
            }

            // Tipo de filtro
            if ($('#txtReporte_Tipo_Filtro').dxLookup("instance").option().value == '' || $('#txtReporte_Tipo_Filtro').dxLookup("instance").option().value == null) {
                $('#txtReporte_Tipo_Filtro').dxLookup({}).dxValidator({
                    validationGroup: ValidarGestionReportes,
                    validationRules: [{
                        type: "required",
                        message: "Debe indicar el tipo de filtro del Reporte "
                    }]
                });
            }

            //// Edición
            //if ($('#txtReporte_Edicion').dxLookup("instance").option().value == '' || $('#txtReporte_Edicion').dxLookup("instance").option().value == null) {
            //    $('#txtReporte_Edicion').dxLookup({}).dxValidator({
            //        validationGroup: ValidarGestionReportes,
            //        validationRules: [{
            //            type: "required",
            //            message: "Debe indicar la edición del Reporte "
            //        }]
            //    });
            //}

            var result = e.validationGroup.validate();
            if (result.isValid) {

                $("#dataGridColumnas").dxDataGrid("instance").saveEditData();

                setTimeout(function () {
                    GuardarReportes();
                }, 500);
            }
        }
    });

    // Botón Cancelar
    $("#BtnCancelarReportes").dxButton({
        tabIndex: -1,
        icon: "close",
        text: "Cerrar",
        type: "normal",
        onClick: function (e) {
            limpiarReporte();
            $("#PnlGridReportes").show();
            $("#PnlGestionReportes").hide();
        }
    });

    // Guardar Reporte
    function GuardarReportes() {
        //Nuevo
        if (Proceso == "Nuevo") {
            var ObjReporte = ({
                StrIdReporte: DatosReporte_StrIdReporte,
                StrDescripcion: DatosReporte_StrDescripcion,
                Activado: ($("#txtReporte_Estado_Activo").dxCheckBox("instance").option().value) ? 1 : 0,
                IntTipoFiltro: $('#txtReporte_Tipo_Filtro').dxLookup("instance").option().value,
                //IntEdicion: $('#txtReporte_Edicion').dxLookup("instance").option().value

            });

            SrvReportes.Guardar(ObjReporte).then(function (data) {

                $rootScope.ObtenerReportes();

                $rootScope.editarReporte(data.Datos);

                DevExpress.ui.notify("Registro almacenado correctamente.", 'success', 3000);
            }, function (response) {
                $('#txtStrIdReporte').focus();
            });

            //FocoRegistro(data.Datos.StrIdReporte);
        }
        //Editar
        if (Proceso == "Editar") {

            var ObjReporte = ({
                StrIdReporte: DatosReporte_StrIdReporte,
                StrDescripcion: DatosReporte_StrDescripcion,
                Activado: ($("#txtReporte_Estado_Activo").dxCheckBox("instance").option().value) ? 1 : 0,
                IntTipoFiltro: $('#txtReporte_Tipo_Filtro').dxLookup("instance").option().value,
                //IntEdicion: $('#txtReporte_Edicion').dxLookup("instance").option().value
            });

            SrvReportes.Editar(ObjReporte, CodigoReporteGlobal).then(function (data) {
                // Limpiar campos
                limpiarReporte();

                $rootScope.ObtenerReportes();

                //Cierro la vista modal				
                $("#PnlGridReportes").show();
                $("#PnlGestionReportes").hide();
                DevExpress.ui.notify("Registro actualizado correctamente.", 'success', 3000);
                FocoRegistro(data.Datos.StrIdReporte);
            }, function (response) {
                $('#txtStrIdReporte').focus();
            });
        }
    }

    function FocoRegistro(registro) {
        setTimeout(function () {
            $("#gridReportes").dxDataGrid({ focusedRowKey: registro });
        }, 500);
    }

    //Nuevo
    $rootScope.nuevoReporte = function () {
        limpiarReporte();
        Proceso = "Nuevo";

        $("#tabs_reportes_General").hide();
        $("#tabs_reportes_General").removeClass("active");

        $("#dataGridColumnas").hide();

        $("#tabs_reportes_Aplicativos").hide();
        $("#tabs_reportes_Aplicativos").removeClass("active");

        $("#tabs_reportes_Parametros").hide();
        $("#tabs_reportes_Parametros").removeClass("active");


        $("#tabs_reportes_Reportes").hide();
        $("#tabs_reportes_Reportes").removeClass("active");

        $("#btnreporte_disenio").dxButton({ disabled: true });
        $('input[accesskey="ReportesAplicativo"]').attr('id', 'MaestroReportes_Aplicativo');
        setTimeout(function () {
            $('#MaestroReportes_Aplicativo').focus();
        }, 500);
    }

    //Editar
    $rootScope.editarReporte = function (data) {

        IdSeguridad_Reporte = data.IdSeguridad;
        CodigoReporteGlobal = data.StrIdReporte;
        $("#btnreporte_disenio").dxButton({ disabled: false });

        // Cargar valor campos
        $("#txtIdReporte").dxTextBox({ value: data.StrIdReporte });
        $("#txtReporte_Descripcion").dxTextBox({ value: data.StrDescripcion });
        $('#txtReporte_Tipo_Filtro').dxLookup({ value: data.IntTipoFiltro });
        $("#txtReporte_Estado_Activo").dxCheckBox({ value: (data.Activado) ? true : false });
        //$('#txtReporte_Edicion').dxLookup({ value: data.IntEdicion });

        Proceso = "Editar";

        $("#tabs_reportes_General").show();
        $("#tabs_reportes_General").click();
        $("#tabs_reportes_General").addClass("active");

        $("#dataGridColumnas").show();

        $("#tabs_reportes_Aplicativos").show();
        $("#tabs_reportes_Aplicativos").removeClass("active");

        $("#tabs_reportes_Reportes").show();
        $("#tabs_reportes_Reportes").removeClass("active");

        $("#tabs_reportes_Parametros").show();
        $("#tabs_reportes_Parametros").removeClass("active");

        //Deshabilitamos el control de cogido
        $("#txtIdReporte").dxTextBox({ disabled: true });
        setTimeout(function () {
            //Enviamos el foco a la descripción del registro
            $('input[name="Descripcion"]').focus();
        }, 500);

        ObtenerCamposdelReporte(data.StrIdReporte);
        ObtenerAplicativosdelReporte(data.StrIdReporte);
        ObtenerPlantillasdelReporte(data.StrIdReporte);
        ObtenerParametrosdelReporte(data.StrIdReporte);
    }

    //Limpia la pantalla para crear nuevo registro
    limpiarReporte = function () {
        $("#txtIdReporte").dxTextBox({ disabled: false });
        $("#txtIdReporte").dxTextBox({ value: "" }).dxValidator({ validationRules: [] });
        $("#txtReporte_Descripcion").dxTextBox({ value: "" }).dxValidator({ validationRules: [] });
        $('#txtReporte_Tipo_Filtro').dxLookup({ value: null }).dxValidator({ validationRules: [] });
        //$('#txtReporte_Edicion').dxLookup({ value: null }).dxValidator({ validationRules: [] });
        $("#txtReporte_Estado_Activo").dxCheckBox({ value: false });
        Proceso = "Nuevo";
        $('.validation-summary-errors').remove();
        $("#dataGridColumnas").dxDataGrid({ dataSource: null });
    }

    document.addEventListener('keyup', function (evt) {
        //Validamos tecla F2 para actualizar
        if (evt.key == 'F2' && Editar == "visibility") {
            //Validamos si la clave primaria del maestro esta llena
            if (CodigoReporteGlobal != undefined && CodigoReporteGlobal != "") {
                AlmacenReportes.byKey(CodigoReporteGlobal)
					.done(function (data) {
					    //abrirModal('modal_Reportes');
					    $("#PnlGridReportes").hide();
					    $("#PnlGestionReportes").show();
					    $rootScope.editarReporte(data);
					})
					.fail(function (error) {
					    console.log(error);
					});
            }
        }

    });

    /////////////Gestion de los campos del reporte
    function ObtenerCamposdelReporte(reporte) {

        //Cargar Grid
        $("#dataGridColumnas").dxDataGrid({
            editing: {
                //mode: 'batch',
                mode: 'popup',
                allowUpdating: true,
                allowDeleting: true,
                allowAdding: true,
                useIcons: true,
                popup: {
                    title: 'Gestión del Campo',
                    showTitle: true,
                    width: 700,
                    height: 'auto',
                },
                form: {
                    items: [{
                        itemType: 'group',
                        colCount: 2,
                        colSpan: 2,
                        items: ['StrTipo', 'IntTipoCalculo'],
                    },
                    {
                        itemType: 'group',
                        colCount: 2,
                        colSpan: 2,
                        items: ['IntOrden'],
                    },
                    {
                        itemType: 'group',
                        colCount: 2,
                        colSpan: 2,
                        caption: 'Columna',
                        items: [{
                            dataField: 'StrColumna',
                            editorType: 'dxTextArea',
                            colSpan: 2,
                            editorOptions: {
                                height: 100,
                            },
                        }],
                    }],
                },
            },

            dataSource: pruebaSource = DevExpress.data.AspNet.createStore({
                key: 'IdSeguridad',
                loadUrl: sessionStorage.getItem("RutaServicios") + "/api/srvReportesCampos/srvObtenerColumnasdelReporte?reporte=" + reporte,
                updateUrl: sessionStorage.getItem("RutaServicios") + "api/srvReportesCampos/srvActualizarColumnadelReporte?reporte=" + reporte,
                insertUrl: sessionStorage.getItem("RutaServicios") + "api/srvReportesCampos/srvInsertarColumnadelReporte?reporte=" + reporte,
                deleteUrl: sessionStorage.getItem("RutaServicios") + "api/srvReportesCampos/srvEliminarColumnadelReporte?reporte=" + reporte,
                onBeforeSend(method, ajaxOptions) {
                    ajaxOptions.headers = {
                        'Authorization': 'Bearer ' + sessionStorage.getItem("Token")
                    }
                },
            }),
            columnAutoWidth: true,
            showBorders: true,
            hoverStateEnabled: true,
            headerFilter: {
                visible: true
            },
            allowColumnResizing: true,
            allowColumnReordering: true,
            rowAlternationEnabled: true,
            showRowLines: true,
            showColumnLines: true,
            showBorders: true,
            focusedRowEnabled: true,
            keyExpr: "IdSeguridad",
            filterRow: {
                visible: true,
                applyFilter: "auto"
            },
            headerFilter: {
                visible: true
            },
            paging: {
                pageSize: 10
            },
            toolbar: {
                items: [
                  {
                      widget: 'dxButton',
                      toolbar: 'bottom',
                      location: 'after',
                      options: {
                          icon: 'orderedlist',
                          text: 'Ordenar Indices',
                          onClick() {
                              SrvReportes.EditarOrden(reporte).then(function (response) {
                                  $("#dataGridColumnas").dxDataGrid('instance').refresh();
                              })
                          },
                      },
                  },
                  'addRowButton', 'saveButton', 'revertButton',
                ]
            },
            pager: {
                showPageSizeSelector: true,
                allowedPageSizes: [10, 15, 20],
                showInfo: true
            },
            rowDragging: {
                allowReordering: true,
                onReorder(e) {

                    const visibleRows = e.component.getVisibleRows();
                    var tasks = $("#dataGridColumnas").dxDataGrid('instance').getDataSource()._items;
                    const newOrderIndex = tasks.findIndex((item) => item.IdSeguridad === visibleRows[e.toIndex].data.IdSeguridad);

                    const d = $.Deferred();

                    pruebaSource.update(e.itemData.IdSeguridad, { IntOrden: newOrderIndex }).then(() => {
                        e.component.refresh().then(d.resolve, d.reject);
                    }, d.reject);

                    e.promise = d.promise();
                },
            },
            columns: [
			{
			    dataField: "StrColumna",
			    caption: "Columna",
			    dataType: "string",
			    width: "60%",
			    disabled: true
			},
            {
                caption: "Visible",
                dataField: "IntVisible",
                dataType: "boolean",
                value: false,
                width: "10%",
                visible: false,
                showInColumnChooser: false,
            },
			{
			    caption: "Tipo",
			    dataField: "StrTipo",
			    dataType: "string",
			    width: "10%",
			    lookup: {
			        dataSource: Tipos_de_Datos,
			        displayExpr: 'Name',
			        valueExpr: 'ID',
			    },
			},
            {
                caption: "Tipo Operación",
                dataField: "IntTipoCalculo",
                width: "10%",
                lookup: {
                    dataSource: Tipos_de_Operacion,
                    displayExpr: 'Name',
                    valueExpr: 'ID',
                },

            },
			//{
			//    caption: "Suma?",
			//    dataField: "IntTotaliza",

			//},
			{
			    caption: "Orden",
			    dataField: "IntOrden",
			    dataType: "number",
			    width: "10%",
			}
            ]
        });
    }

    /////////////Gestion de los aplicativos del reporte
    function ObtenerAplicativosdelReporte(reporte) {

        //Cargar Grid
        $("#Grid_Aplicativos_Reportes").dxDataGrid({
            editing: {
                mode: 'row',
                allowUpdating: true,
                allowDeleting: true,
                allowAdding: true,
                useIcons: true,
            },
            dataSource: DevExpress.data.AspNet.createStore({
                key: 'IdSeguridad',
                loadUrl: sessionStorage.getItem("RutaServicios") + "/api/ReportesAplicacion/ObtenerNew?reporte=" + reporte,
                updateUrl: sessionStorage.getItem("RutaServicios") + "api/ReportesAplicacion/ActualizarNew?reporte=" + reporte,
                insertUrl: sessionStorage.getItem("RutaServicios") + "api/ReportesAplicacion/InsertarNew?reporte=" + reporte,
                deleteUrl: sessionStorage.getItem("RutaServicios") + "api/ReportesAplicacion/EliminarNew?reporte=" + reporte,
                onBeforeSend(method, ajaxOptions) {
                    ajaxOptions.headers = {
                        'Authorization': 'Bearer ' + sessionStorage.getItem("Token")
                    }
                },
            }),
            columnAutoWidth: true,
            showBorders: true,
            hoverStateEnabled: true,
            headerFilter: {
                visible: true
            },
            allowColumnResizing: true,
            allowColumnReordering: true,
            rowAlternationEnabled: true,
            showRowLines: true,
            showColumnLines: true,
            showBorders: true,
            focusedRowEnabled: false,
            keyExpr: "IdSeguridad",
            filterRow: {
                visible: true,
                applyFilter: "auto"
            },
            headerFilter: {
                visible: true
            },
            paging: {
                pageSize: 10
            },
            pager: {
                showPageSizeSelector: true,
                allowedPageSizes: [10, 15, 20],
                showInfo: true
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
                            ObtenerAplicativosdelReporte(reporte);
                        }
                    }
                })
            },
            columns: [
                {
                    dataField: "Aplicacion",
                    caption: "Aplicativo",
                    setCellValue(rowData, value) {
                        console.log(value)
                        rowData.Aplicacion = value;
                        rowData.StrGrupo = null;
                        rowData.StrSubGrupo = null;
                    },
                    lookup: {
                        dataSource: MaestroReportes_Aplicativos,
                        displayExpr: 'Descripcion',
                        valueExpr: 'Aplicacion',
                        searchExpr: ['Aplicacion', 'Descripcion'],
                    },
                    validationRules: [{
                        type: 'required',
                        message: 'Este campo es requerido',
                    }],
                },
                {
                    dataField: "StrGrupo",
                    caption: "Grupo",
                    setCellValue(rowData, value) {
                        rowData.StrGrupo = value;
                        rowData.StrSubGrupo = null;
                    },
                    lookup: {
                        dataSource: function (options) {
                            return {
                                store: DevExpress.data.AspNet.createStore({
                                    key: 'IdOpcion',
                                    loadUrl: sessionStorage.getItem("RutaServicios") + 'api/Opciones/Obtener',
                                    loadParams: { select: "['IdOpcion','Descripcion']" },
                                    onBeforeSend: function (method, ajaxOptions) {
                                        ajaxOptions.headers = {
                                            'Authorization': 'Bearer ' + sessionStorage.getItem("Token")
                                        };
                                    }
                                }),
                                filter: options.data ? ['OpcionPadre', '=', options.data.Aplicacion + '500'] : null,
                            };
                        },
                        valueExpr: 'IdOpcion',
                        displayExpr: 'Descripcion',
                        searchExpr: ['IdOpcion', 'Descripcion']

                    },
                    //validationRules: [{
                    //    type: 'required',
                    //    message: 'Este campo es requerido',
                    //}],
                },
                {
                    dataField: "StrSubGrupo",
                    caption: "Subgrupo",
                    lookup: {
                        dataSource: function (options) {
                            return {
                                store: DevExpress.data.AspNet.createStore({
                                    key: 'IdOpcion',
                                    loadUrl: sessionStorage.getItem("RutaServicios") + 'api/Opciones/Obtener',
                                    loadParams: { select: "['IdOpcion','Descripcion']" },
                                    onBeforeSend: function (method, ajaxOptions) {
                                        ajaxOptions.headers = {
                                            'Authorization': 'Bearer ' + sessionStorage.getItem("Token")
                                        };
                                    }
                                }),
                                filter: options.data ? ['OpcionPadre', '=', options.data.StrGrupo] : null,
                            };
                        },
                        valueExpr: 'IdOpcion',
                        displayExpr: 'Descripcion',
                        searchExpr: ['IdOpcion', 'Descripcion']
                    },
                    //validationRules: [{
                    //    type: 'required',
                    //    message: 'Este campo es requerido',
                    //}],
                },
                {
                    dataField: "IntEdicion",
                    caption: "Edición",
                    lookup: {
                        dataSource: Ediciones,
                        displayExpr: 'DESCRIPCION',
                        valueExpr: 'ID',
                    },
                    validationRules: [{
                        type: 'required',
                        message: 'Este campo es requerido',
                    }],
                }]
        });
    }

    /////////////Gestion de las plantillas del reporte
    function ObtenerPlantillasdelReporte(reporte) {

        //Cargar Grid
        $("#Grid_Reportes_Plantillas").dxDataGrid({
            editing: {
                mode: 'row',
                allowUpdating: true,
                allowDeleting: true,
                allowAdding: true,
                useIcons: true,
            },
            dataSource: DevExpress.data.AspNet.createStore({
                key: 'IdSeguridad',
                loadUrl: sessionStorage.getItem("RutaServicios") + "/api/PlantillaReportes/ObtenerNew?reporte=" + reporte,
                updateUrl: sessionStorage.getItem("RutaServicios") + "api/PlantillaReportes/ActualizarNew?reporte=" + reporte,
                insertUrl: sessionStorage.getItem("RutaServicios") + "api/PlantillaReportes/InsertarNew?reporte=" + reporte,
                deleteUrl: sessionStorage.getItem("RutaServicios") + "api/PlantillaReportes/EliminarNew?reporte=" + reporte,
                onBeforeSend(method, ajaxOptions) {
                    ajaxOptions.headers = {
                        'Authorization': 'Bearer ' + sessionStorage.getItem("Token")
                    }
                },
            }),
            columnAutoWidth: true,
            showBorders: true,
            hoverStateEnabled: true,
            headerFilter: {
                visible: true
            },
            allowColumnResizing: true,
            allowColumnReordering: true,
            rowAlternationEnabled: true,
            showRowLines: true,
            showColumnLines: true,
            showBorders: true,
            focusedRowEnabled: false,
            keyExpr: "IdSeguridad",
            filterRow: {
                visible: true,
                applyFilter: "auto"
            },
            headerFilter: {
                visible: true
            },
            paging: {
                pageSize: 10
            },
            pager: {
                showPageSizeSelector: true,
                allowedPageSizes: [10, 15, 20],
                showInfo: true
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
                            ObtenerPlantillasdelReporte(reporte);
                        }
                    }
                })
            },
            columns: [
                {
                    dataField: "StrPlantilla",
                    caption: "Nombre",
                },
                {
                    dataField: "IntVisible",
                    caption: "Visible",
                    dataType: "boolean",
                    value: false
                },
                 {
                     dataField: "IntModoCo",
                     caption: "Disponible para el Modo Contable",
                     lookup: {
                         dataSource: MaestroReportes_ModoCont,
                         displayExpr: 'Descripcion',
                         valueExpr: 'ID',
                         searchExpr: ['ID', 'Descripcion'],
                     }
                 }
            ],
            masterDetail: {
                enabled: true,
                template(container, options) {
                    //const currentEmployeeData = options.data;
                    //container.append($(`<div class="employeeInfo"><img class="employeePhoto" alt="Employee photo" src="${currentEmployeeData.Picture}" /><p class="employeeNotes">${currentEmployeeData.Notes}</p></div>`));
                    const Reporte = options.data;
                    console.log(Reporte.IdSeguridad);
                    $("<div>").dxDataGrid({
                        editing: {
                            mode: 'row',
                            allowUpdating: true,
                            allowDeleting: true,
                            allowAdding: true,
                            useIcons: true,
                        },
                        dataSource: DevExpress.data.AspNet.createStore({
                            key: 'IdSeguridad',
                            loadUrl: sessionStorage.getItem("RutaServicios") + "/api/ReportesAplicacion/ConsultarNew",
                            updateUrl: sessionStorage.getItem("RutaServicios") + "api/ReportesAplicacion/ActualizarNew?reporte=" + Reporte.IdSeguridad,
                            insertUrl: sessionStorage.getItem("RutaServicios") + "api/ReportesAplicacion/InsertarNew?reporte=" + Reporte.IdSeguridad,
                            deleteUrl: sessionStorage.getItem("RutaServicios") + "api/ReportesAplicacion/EliminarNew?reporte=" + Reporte.IdSeguridad,
                            onBeforeSend(method, ajaxOptions) {
                                ajaxOptions.data.filter = "['IdSeguridadPlantilla','" + Reporte.IdSeguridad + "']"
                                ajaxOptions.headers = {
                                    'Authorization': 'Bearer ' + sessionStorage.getItem("Token")
                                }
                            },
                        }),
                        columnAutoWidth: true,  // Habilitar ancho automático de columnas
                        columnResizingMode: "widget",  // Permitir que las columnas se ajusten con el widget                        
                        showBorders: true,
                        hoverStateEnabled: true,
                        headerFilter: {
                            visible: true
                        },
                        allowColumnResizing: true,
                        allowColumnReordering: true,
                        rowAlternationEnabled: true,
                        showRowLines: true,
                        showColumnLines: true,
                        showBorders: true,
                        focusedRowEnabled: false,
                        keyExpr: "IdSeguridad",
                        //filterRow: {
                        //    visible: true,
                        //    applyFilter: "auto"
                        //},
                        //headerFilter: {
                        //    visible: true
                        //},
                        paging: {
                            pageSize: 10
                        },
                        pager: {
                            showPageSizeSelector: true,
                            allowedPageSizes: [10, 15, 20],
                            showInfo: true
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
                                        ObtenerAplicativosdelReporte(reporte);
                                    }
                                }
                            })
                        },
                        columns: [
                            {
                                dataField: "Aplicacion",
                                caption: "Aplicativo",
                                width: 300,
                                setCellValue(rowData, value) {
                                    console.log(value)
                                    rowData.Aplicacion = value;
                                    rowData.StrGrupo = null;
                                    rowData.StrSubGrupo = null;
                                },
                                lookup: {
                                    dataSource: MaestroReportes_Aplicativos,
                                    displayExpr: 'Descripcion',
                                    valueExpr: 'Aplicacion',
                                    searchExpr: ['Aplicacion', 'Descripcion'],
                                },
                                validationRules: [{
                                    type: 'required',
                                    message: 'Este campo es requerido',
                                }],
                            },
                            {
                                dataField: "StrGrupo",
                                caption: "Grupo",
                                width: 300,
                                setCellValue(rowData, value) {
                                    rowData.StrGrupo = value;
                                    rowData.StrSubGrupo = null;
                                },
                                lookup: {
                                    dataSource: function (options) {
                                        return {
                                            store: DevExpress.data.AspNet.createStore({
                                                key: 'IdOpcion',
                                                loadUrl: sessionStorage.getItem("RutaServicios") + 'api/Opciones/Obtener',
                                                loadParams: { select: "['IdOpcion','Descripcion']" },
                                                onBeforeSend: function (method, ajaxOptions) {
                                                    ajaxOptions.headers = {
                                                        'Authorization': 'Bearer ' + sessionStorage.getItem("Token")
                                                    };
                                                }
                                            }),
                                            filter: options.data ? ['OpcionPadre', '=', options.data.Aplicacion + '500'] : null,
                                        };
                                    },
                                    valueExpr: 'IdOpcion',
                                    displayExpr: 'Descripcion',
                                    searchExpr: ['IdOpcion', 'Descripcion']

                                },
                                //validationRules: [{
                                //    type: 'required',
                                //    message: 'Este campo es requerido',
                                //}],
                            },
                            {
                                dataField: "StrSubGrupo",
                                caption: "Subgrupo",
                                width: 300,
                                lookup: {
                                    dataSource: function (options) {
                                        return {
                                            store: DevExpress.data.AspNet.createStore({
                                                key: 'IdOpcion',
                                                loadUrl: sessionStorage.getItem("RutaServicios") + 'api/Opciones/Obtener',
                                                loadParams: { select: "['IdOpcion','Descripcion']" },
                                                onBeforeSend: function (method, ajaxOptions) {
                                                    ajaxOptions.headers = {
                                                        'Authorization': 'Bearer ' + sessionStorage.getItem("Token")
                                                    };
                                                }
                                            }),
                                            filter: options.data ? ['OpcionPadre', '=', options.data.StrGrupo] : null,
                                        };
                                    },
                                    valueExpr: 'IdOpcion',
                                    displayExpr: 'Descripcion',
                                    searchExpr: ['IdOpcion', 'Descripcion']
                                },
                                //validationRules: [{
                                //    type: 'required',
                                //    message: 'Este campo es requerido',
                                //}],
                            },
                            {
                                dataField: "IntEdicion",
                                caption: "Edición",
                                width: 300,
                                lookup: {
                                    dataSource: Ediciones,
                                    displayExpr: 'DESCRIPCION',
                                    valueExpr: 'ID',
                                },
                                validationRules: [{
                                    type: 'required',
                                    message: 'Este campo es requerido',
                                }],
                            }]
                    }).appendTo(container);
                },
            }
        });

    }
    // 
    Tipos_de_Datos = [
	    {
	        ID: "string",
	        Name: 'Texto',
	    },
	    {
	        ID: "currency",
	        Name: 'Valor',
	    },
	    {
	        ID: "number",
	        Name: 'Cantidad',
	    },
	    {
	        ID: "price",
	        Name: 'Precio',
	    },
	    {
	        ID: "date",
	        Name: 'Fecha',
	    },
        {
            ID: "datetime",
            Name: 'Fecha Hora',
        },
	    {
	        ID: "percent",
	        Name: 'Porcentaje',
	    },
        {
            ID: "boolean",
            Name: 'Boolean',
        },
        {
            ID: "personalizado",
            Name: 'Personalizado',
        }
    ];

    // 
    Tipos_de_Operacion = [
	    {
	        ID: 0,
	        Name: '',
	    },
	    {
	        ID: 1,
	        Name: 'SUMA',
	    },
	    {
	        ID: 2,
	        Name: 'MAXIMO',
	    },
	    {
	        ID: 3,
	        Name: 'MINIMO',
	    },
	    {
	        ID: 4,
	        Name: 'CUENTA',
	    }
	    ,
	    {
	        ID: 5,
	        Name: 'PROMEDIO',
	    }
    ];



    /////////////Gestion de las parametros del reporte
    function ObtenerParametrosdelReporte(reporte) {

        //Cargar Grid
        $("#Grid_Reportes_Parametros").dxDataGrid({
            editing: {
                mode: 'row',
                allowUpdating: true,
                allowDeleting: true,
                allowAdding: true,
                useIcons: true,
            },
            dataSource: DevExpress.data.AspNet.createStore({
                key: 'IdSeguridad',
                loadUrl: sessionStorage.getItem("RutaServicios") + "/api/ReportesFiltros/ObtenerNew?reporte=" + reporte,
                updateUrl: sessionStorage.getItem("RutaServicios") + "api/ReportesFiltros/ActualizarNew?reporte=" + reporte,
                insertUrl: sessionStorage.getItem("RutaServicios") + "api/ReportesFiltros/InsertarNew?reporte=" + reporte,
                deleteUrl: sessionStorage.getItem("RutaServicios") + "api/ReportesFiltros/EliminarNew?reporte=" + reporte,
                onBeforeSend(method, ajaxOptions) {
                    ajaxOptions.headers = {
                        'Authorization': 'Bearer ' + sessionStorage.getItem("Token")
                    }
                },
            }),
            columnAutoWidth: true,
            showBorders: true,
            hoverStateEnabled: true,
            headerFilter: {
                visible: true
            },
            allowColumnResizing: true,
            allowColumnReordering: true,
            rowAlternationEnabled: true,
            showRowLines: true,
            showColumnLines: true,
            showBorders: true,
            focusedRowEnabled: false,
            keyExpr: "IdSeguridad",
            filterRow: {
                visible: true,
                applyFilter: "auto"
            },
            headerFilter: {
                visible: true
            },
            paging: {
                pageSize: 10
            },
            pager: {
                showPageSizeSelector: true,
                allowedPageSizes: [10, 15, 20],
                showInfo: true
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
                            ObtenerParametrosdelReporte(reporte);
                        }
                    }
                })
            },
            columns: [
                 {
                     dataField: "StrCampoFiltro",
                     caption: "Parametro",                    
                     lookup: {
                         dataSource: function (options) {
                             console.log(options.data);
                             try {
                                 return {
                                     store: DevExpress.data.AspNet.createStore({
                                         key: 'NombreColumna',
                                         loadUrl: sessionStorage.getItem("RutaServicios") + 'api/ReportesFiltros/ObtenerParametros?Reporte=' + $('#txtIdReporte').dxTextBox("instance").option().value,
                                         loadParams: { select: "['NombreColumna']" },
                                         onBeforeSend: function (method, ajaxOptions) {
                                             ajaxOptions.headers = {
                                                 'Authorization': 'Bearer ' + sessionStorage.getItem("Token")
                                             };
                                         },
                                     }),
                                 };
                             } catch (e) {

                             }
                         },
                         valueExpr: 'NombreColumna',
                         displayExpr: 'NombreColumna',
                         searchExpr: ['NombreColumna']

                     },
                 },
                 {
                     dataField: "StrTipoFiltro",
                     caption: "Tipo Filtro",
                     lookup: {
                         dataSource: MaestroReportes_TipoFiltro,
                         displayExpr: 'Descripcion',
                         valueExpr: 'ID',
                         searchExpr: ['ID', 'Descripcion'],
                     }
                 },

                   {
                       dataField: "StrFiltroTabla",
                       caption: "Tabla",
                       setCellValue(rowData, value) {
                           rowData.StrFiltroTabla = value;
                           rowData.StrFiltroCampoValor = null;
                           rowData.StrFiltroCampoDescripcion = null;
                       },
                       lookup: {
                           dataSource: function (options) {
                               try {
                                   return {
                                       store: DevExpress.data.AspNet.createStore({
                                           key: 'NombreTabla',
                                           loadUrl: sessionStorage.getItem("RutaServicios") + 'api/metadata/tablas',
                                           loadParams: { select: "['NombreTabla']" },
                                           onBeforeSend: function (method, ajaxOptions) {
                                               ajaxOptions.headers = {
                                                   'Authorization': 'Bearer ' + sessionStorage.getItem("Token")
                                               };
                                           },
                                       }),
                                   };
                               } catch (e) {

                               }
                           },
                           valueExpr: 'NombreTabla',
                           displayExpr: 'NombreTabla',
                           searchExpr: ['NombreTabla']

                       },
                   },
                {
                    dataField: "StrFiltroCampoValor",
                    caption: "Campo Valor",
                    lookup: {
                        dataSource: function (options) {
                            try {
                                if (options.data.StrFiltroTabla) {
                                    return DevExpress.data.AspNet.createStore({
                                        key: 'NombreColumna',
                                        loadUrl: sessionStorage.getItem("RutaServicios") + 'api/metadata/campos?tabla=' + options.data.StrFiltroTabla,
                                        loadParams: { select: "['NombreColumna']" },
                                        onBeforeSend: function (method, ajaxOptions) {
                                            ajaxOptions.headers = {
                                                'Authorization': 'Bearer ' + sessionStorage.getItem("Token")
                                            };
                                        },
                                        paginate: true // opcional, pero útil para lookup
                                    });
                                }
                            } catch (e) {
                                return DevExpress.data.AspNet.createStore({
                                    key: 'NombreColumna',
                                    loadUrl: sessionStorage.getItem("RutaServicios") + 'api/metadata/campos',
                                    loadParams: { select: "['NombreColumna']" },
                                    onBeforeSend: function (method, ajaxOptions) {
                                        ajaxOptions.headers = {
                                            'Authorization': 'Bearer ' + sessionStorage.getItem("Token")
                                        };
                                    },
                                    paginate: true // opcional, pero útil para lookup
                                });
                            }
                        },
                        valueExpr: 'NombreColumna',
                        displayExpr: 'NombreColumna',
                        searchExpr: ['NombreColumna']
                    }
                },
                {
                    dataField: "StrFiltroCampoDescripcion",
                    caption: "Campo Descripción",
                    lookup: {
                        dataSource: function (options) {
                            try {
                                if (options.data.StrFiltroTabla) {
                                    return {
                                        store: DevExpress.data.AspNet.createStore({
                                            key: 'NombreColumna',
                                            loadUrl: sessionStorage.getItem("RutaServicios") + 'api/metadata/campos?tabla=' + options.data.StrFiltroTabla,
                                            loadParams: { select: "['NombreColumna']" },
                                            onBeforeSend: function (method, ajaxOptions) {
                                                ajaxOptions.headers = {
                                                    'Authorization': 'Bearer ' + sessionStorage.getItem("Token")
                                                };
                                            }
                                        }),
                                    };
                                }
                            } catch (e) {
                                return DevExpress.data.AspNet.createStore({
                                    key: 'NombreColumna',
                                    loadUrl: sessionStorage.getItem("RutaServicios") + 'api/metadata/campos',
                                    loadParams: { select: "['NombreColumna']" },
                                    onBeforeSend: function (method, ajaxOptions) {
                                        ajaxOptions.headers = {
                                            'Authorization': 'Bearer ' + sessionStorage.getItem("Token")
                                        };
                                    },
                                    paginate: true // opcional, pero útil para lookup
                                });
                            }
                        },
                        valueExpr: 'NombreColumna',
                        displayExpr: 'NombreColumna',
                        searchExpr: ['NombreColumna']
                    },
                }
            ],
            masterDetail: {
                enabled: true,
                template(container, options) {
                    if (options.data.StrTipoFiltro == 0) {
                        //const currentEmployeeData = options.data;
                        //container.append($(`<div class="employeeInfo"><img class="employeePhoto" alt="Employee photo" src="${currentEmployeeData.Picture}" /><p class="employeeNotes">${currentEmployeeData.Notes}</p></div>`));
                        const Reporte = options.data;
                        $("<div>").dxDataGrid({
                            editing: {
                                mode: 'row',
                                allowUpdating: true,
                                allowDeleting: true,
                                allowAdding: true,
                                useIcons: true,
                            },
                            dataSource: DevExpress.data.AspNet.createStore({
                                key: 'IdSeguridad',
                                loadUrl: sessionStorage.getItem("RutaServicios") + "/api/ReportesFiltrosLista/ConsultarNew",
                                updateUrl: sessionStorage.getItem("RutaServicios") + "api/ReportesFiltrosLista/ActualizarNew",
                                insertUrl: sessionStorage.getItem("RutaServicios") + "api/ReportesFiltrosLista/InsertarNew?reporte=" + Reporte.StrIdReporte + "&campo=" + Reporte.StrCampoFiltro,
                                deleteUrl: sessionStorage.getItem("RutaServicios") + "api/ReportesFiltrosLista/EliminarNew",
                                onBeforeSend(method, ajaxOptions) {

                                    //ajaxOptions.data.filter = "StrIdReporte','='," + Reporte.StrIdReporte + ",'and','categoria', '='," + Reporte.StrCampoFiltro;
                                    //ajaxOptions.data.filter = "['IdSeguridad','" + options.data.IdSeguridad + "']"
                                    //ajaxOptions.data.filter = [{
                                    //    StrIdReporte: Reporte.StrIdReporte,
                                    //    StrCampoFiltro: Reporte.StrCampoFiltro
                                    //}];
                                    ajaxOptions.data.filter = '[["StrIdReporte", "=","' + Reporte.StrIdReporte + '"],"and",["StrCampoFiltro", "=", "' + Reporte.StrCampoFiltro + '"]]';
                                    ajaxOptions.headers = {
                                        'Authorization': 'Bearer ' + sessionStorage.getItem("Token")
                                    }
                                },
                            }),
                            columnAutoWidth: true,  // Habilitar ancho automático de columnas
                            columnResizingMode: "widget",  // Permitir que las columnas se ajusten con el widget                        
                            showBorders: true,
                            hoverStateEnabled: true,
                            headerFilter: {
                                visible: true
                            },
                            allowColumnResizing: true,
                            allowColumnReordering: true,
                            rowAlternationEnabled: true,
                            showRowLines: true,
                            showColumnLines: true,
                            showBorders: true,
                            focusedRowEnabled: false,
                            keyExpr: "IdSeguridad",
                            //filterRow: {
                            //    visible: true,
                            //    applyFilter: "auto"
                            //},
                            //headerFilter: {
                            //    visible: true
                            //},
                            paging: {
                                pageSize: 10
                            },
                            pager: {
                                showPageSizeSelector: true,
                                allowedPageSizes: [10, 15, 20],
                                showInfo: true
                            },
                            //onToolbarPreparing: function (e) {
                            //    var dataGrid = e.component;

                            //    e.toolbarOptions.items.unshift({
                            //        location: "after",
                            //        widget: "dxButton",
                            //        visible: Agregar,
                            //        options: {
                            //            icon: "refresh", elementAttr: { title: "Actualizar" },
                            //            onClick: function () {
                            //                ObtenerAplicativosdelReporte(reporte);
                            //            }
                            //        }
                            //    })
                            //},
                            columns: [
                                {
                                    dataField: "StrValor",
                                    caption: "Valor",
                                    //width: 300,
                                    //setCellValue(rowData, value) {
                                    //    console.log(value)
                                    //    rowData.Aplicacion = value;
                                    //    rowData.StrGrupo = null;
                                    //    rowData.StrSubGrupo = null;
                                    //},
                                    //lookup: {
                                    //    dataSource: MaestroReportes_Aplicativos,
                                    //    displayExpr: 'Descripcion',
                                    //    valueExpr: 'Aplicacion',
                                    //    searchExpr: ['Aplicacion', 'Descripcion'],
                                    //},
                                    //validationRules: [{
                                    //    type: 'required',
                                    //    message: 'Este campo es requerido',
                                    //}],
                                },
                                 {
                                     dataField: "StrDescripcion",
                                     caption: "Descripción",
                                 }
                                //{
                                //    dataField: "StrGrupo",
                                //    caption: "Grupo",
                                //    width: 300,
                                //    setCellValue(rowData, value) {
                                //        rowData.StrGrupo = value;
                                //        rowData.StrSubGrupo = null;
                                //    },
                                //    lookup: {
                                //        dataSource: function (options) {
                                //            return {
                                //                store: DevExpress.data.AspNet.createStore({
                                //                    key: 'IdOpcion',
                                //                    loadUrl: sessionStorage.getItem("RutaServicios") + 'api/Opciones/Obtener',
                                //                    loadParams: { select: "['IdOpcion','Descripcion']" },
                                //                    onBeforeSend: function (method, ajaxOptions) {
                                //                        ajaxOptions.headers = {
                                //                            'Authorization': 'Bearer ' + sessionStorage.getItem("Token")
                                //                        };
                                //                    }
                                //                }),
                                //                filter: options.data ? ['OpcionPadre', '=', options.data.Aplicacion + '500'] : null,
                                //            };
                                //        },
                                //        valueExpr: 'IdOpcion',
                                //        displayExpr: 'Descripcion',
                                //        searchExpr: ['IdOpcion', 'Descripcion']

                                //    },
                                //    //validationRules: [{
                                //    //    type: 'required',
                                //    //    message: 'Este campo es requerido',
                                //    //}],
                                //},
                                //{
                                //    dataField: "StrSubGrupo",
                                //    caption: "Subgrupo",
                                //    width: 300,
                                //    lookup: {
                                //        dataSource: function (options) {
                                //            return {
                                //                store: DevExpress.data.AspNet.createStore({
                                //                    key: 'IdOpcion',
                                //                    loadUrl: sessionStorage.getItem("RutaServicios") + 'api/Opciones/Obtener',
                                //                    loadParams: { select: "['IdOpcion','Descripcion']" },
                                //                    onBeforeSend: function (method, ajaxOptions) {
                                //                        ajaxOptions.headers = {
                                //                            'Authorization': 'Bearer ' + sessionStorage.getItem("Token")
                                //                        };
                                //                    }
                                //                }),
                                //                filter: options.data ? ['OpcionPadre', '=', options.data.StrGrupo] : null,
                                //            };
                                //        },
                                //        valueExpr: 'IdOpcion',
                                //        displayExpr: 'Descripcion',
                                //        searchExpr: ['IdOpcion', 'Descripcion']
                                //    },
                                    //validationRules: [{
                                    //    type: 'required',
                                    //    message: 'Este campo es requerido',
                                    //}],
                                //},
                                //{
                                //    dataField: "IntEdicion",
                                //    caption: "Edición",
                                //    width: 300,
                                //    lookup: {
                                //        dataSource: Ediciones,
                                //        displayExpr: 'DESCRIPCION',
                                //        valueExpr: 'ID',
                                //    },
                                //    validationRules: [{
                                //        type: 'required',
                                //        message: 'Este campo es requerido',
                                //    }],
                                //    }
                            ]
                        }).appendTo(container);
                    }
                },
            }
        });

    }
    // 

});

//Gestionar consulta y edición
function ReportesIrAConsulta() {
    $("#PnlGridReportes").show();
    $("#PnlGestionReportes").hide();
}

function ReportesIrAGestion() {
    $("#PnlGridReportes").hide();
    $("#PnlGestionReportes").show();
}
