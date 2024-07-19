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

// Lista de aplicativos
const MaestroReportes_Aplicativos = [
    {
        Aplicacion: 23500,
        Descripcion: 'Administrativo'
    },
    {
        Aplicacion: 24500,
        Descripcion: 'Contable'
    },
    {
        Aplicacion: 25500,
        Descripcion: 'Nómina'
    },
    {
        Aplicacion: 26500,
        Descripcion: 'POS'
    },
    {
        Aplicacion: 27500,
        Descripcion: 'CRM'
    }
];

const filstrosFechas = [
    {
        ID: 0,
        DESCRIPCION: 'Fechas'
        },
    {
        ID: 1,
        DESCRIPCION: 'Periodos'
    }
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
                        width: "auto",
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
                        dataField: "Aplicación",
                        caption: "Aplicativo",
                        dataType: "number",
                        lookup: {
                            dataSource: MaestroReportes_Aplicativos,
                            displayExpr: 'Descripcion',
                            valueExpr: 'Aplicacion',
                        },
                    },
                    {
                        dataField: "StrGrupo",
                        caption: "Grupo",
                        dataType: "string",
                        lookup: {
                            dataSource: DevExpress.data.AspNet.createStore({
                                key: 'IdOpcion',
                                loadUrl: sessionStorage.getItem("RutaServicios") + 'api/Opciones/Obtener',
                                loadParams: { select: "['IdOpcion','Descripcion']" },
                                onBeforeSend: function (method, ajaxOptions) {
                                    ajaxOptions.headers = {
                                        'Authorization': 'Bearer ' + sessionStorage.getItem("Token")
                                    };
                                }
                            }),
                            valueExpr: 'IdOpcion',
                            displayExpr: 'Descripcion'
                        },
                    },
                    {
                        dataField: "StrSubGrupo",
                        caption: "Subgrupo",
                        dataType: "string",
                        lookup: {
                            dataSource: DevExpress.data.AspNet.createStore({
                                key: 'IdOpcion',
                                loadUrl: sessionStorage.getItem("RutaServicios") + 'api/Opciones/Obtener',
                                loadParams: { select: "['IdOpcion','Descripcion']" },
                                onBeforeSend: function (method, ajaxOptions) {
                                    ajaxOptions.headers = {
                                        'Authorization': 'Bearer ' + sessionStorage.getItem("Token")
                                    };
                                }
                            }),
                            valueExpr: 'IdOpcion',
                            displayExpr: 'Descripcion'
                        },
                    },
                    {
                        caption: "Tipo de filtro",
                        dataField: "IntTipoFiltro",
                        dataType: "string",
                        lookup: {
                            dataSource: filstrosFechas,
                            displayExpr: 'DESCRIPCION',
                            valueExpr: 'ID',
                        },
                    },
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
            //AlmacenReportes.push([{
            //    type: "remove",
            //    key: Reporte
            //}]);

            //$("#gridReportes").dxDataGrid("instance").refresh();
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

    /**
     * CAMPOS
     */
    // Aplicativo
    $('#MaestroReportes_Aplicativo').dxLookup({
        label: "Aplicativo",
        dataSource: new DevExpress.data.DataSource({
            store: MaestroReportes_Aplicativos,
            key: 'Aplicacion',
        }),
        tabIndex: MaestroReportes_codigoPermiso,
        title: 'Aplicativos',
        accessKey: "ReportesAplicativo",
        //items: Aplicativos,
        cancelButtonText: "Cancelar",
        showClearButton: true,
        showPopupTitle: true,
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        placeholder: "Seleccionar aplicativo",
        valueExpr: 'Aplicacion',
        displayExpr: function (Aplicativo) {
            return Aplicativo && +Aplicativo.Aplicacion + ' - ' + Aplicativo.Descripcion;
        },
        onValueChanged: function (e) {
            // Obtener valor del campo
            let aplicativo = e.value;

            // Limpiar campos y grid si el código del aplicativo está vacío
            if (aplicativo == null || aplicativo == "") {
                // Limpiar campos
                $('#MaestroReportes_Grupo').dxLookup({ value: "" });

                // Limpiar datagrid


                return;
            }

            // Consultar grupos del aplicativo
            consultarGrupoAplicativo(aplicativo, 'MaestroReportes_Grupo');
        },
    });

    // Grupo
    $('#MaestroReportes_Grupo').dxLookup({
        label: "Grupo",
        tabIndex: MaestroReportes_codigoPermiso + 1,
        title: 'Grupos',
        accessKey: "ReportesGrupo",
        cancelButtonText: "Cancelar",
        showClearButton: true,
        showPopupTitle: true,
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        placeholder: "Seleccionar grupo",
        valueExpr: 'IdOpcion',
        displayExpr: function (grupo) {
            return grupo && +grupo.IdOpcion + ' - ' + grupo.Descripcion;
        },
        onValueChanged: function (e) {
            // Obtener valor del campo
            let grupo = e.value;

            // Limpiar campos y grid si el código del grupo está vacío
            if (grupo == null || grupo == "") {
                // Limpiar campos
                $('#MaestroReportes_Subgrupo').dxLookup({ value: "" });

                // Limpiar/deshabilitar datagrid


                return;
            }

            // Consultar subgrupos
            consultarGrupoAplicativo(grupo, 'MaestroReportes_Subgrupo');
        },
    });

    // Subgrupo
    $('#MaestroReportes_Subgrupo').dxLookup({
        label: "Subgrupo",
        tabIndex: MaestroReportes_codigoPermiso + 2,
        title: 'Subgrupos',
        accessKey: "ReportesGrupo",
        cancelButtonText: "Cancelar",
        showClearButton: true,
        showPopupTitle: true,
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        placeholder: "Seleccionar subgrupo",
        valueExpr: 'IdOpcion',
        displayExpr: function (subgrupo) {
            return subgrupo && +subgrupo.IdOpcion + ' - ' + subgrupo.Descripcion;
        },
        onValueChanged: function (e) {
            // Obtener valor del campo
            let subgrupo = e.value;

            // Limpiar campos y grid si el código del grupo está vacío
            if (subgrupo == null || subgrupo == "") {
                // Limpiar campos


                // Limpiar datagrid


                return;
            }
        },
    });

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
        tabIndex: MaestroReportes_codigoPermiso + 5,
        items: filstrosFechas,
        displayExpr: 'DESCRIPCION',
        valueExpr: 'ID',
        //value: employees[0].ID,       
    });

    //$("#txtIdReporte").focus();

    // Estado
    $("#txtReporte_Estado_Activo").dxCheckBox({
        tabIndex: MaestroReportes_codigoPermiso + 6,
        name: "Activo",
        text: 'Activo',
        value: false
    });

    // Diseñar
    $("#btnreporte_disenio").dxButton({
        tabIndex: MaestroReportes_codigoPermiso + 7,
        icon: 'edit',
        text: "Diseñar",
        type: "normal",
        //validationGroup: ValidarGestionReportes,
        onClick: function (e) {
            //var result = e.validationGroup.validate();
            //if (result.isValid) {
            //	GuardarReportes();
            //}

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
        tabIndex: MaestroReportes_codigoPermiso + 8,
        icon: 'save',
        text: "Guardar",
        type: "default",
        validationGroup: ValidarGestionReportes,
        onClick: function (e) {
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
            $("#PnlGridReportes").show();
            $("#PnlGestionReportes").hide();
        }
    });

    /**
     * FUNCIONES
     */
    /**
     * Consulta opciones del menú por aplicativo padre
     * 
     * @param padre {String} - ID de la opción padre
     */
    function consultarGrupoAplicativo(padre, idHijo) {
        $.ajax({
            type: "GET",
            url: sessionStorage.getItem("RutaServicios") + '/api/Opciones/ObtenerXPadre?padre=' + padre,
            headers:
            {
                'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
            },
            success: function (aplicativos) {
                // Actualizar datasource campo
                $('#' + idHijo).dxLookup({
                    dataSource: new DevExpress.data.DataSource({
                        store: aplicativos,
                    }),
                });
            },
        }).fail(function (response) {
            DevExpress.ui.notify(response, 'error', 9000);
        });
    }

    // Guardar Reporte
    function GuardarReportes() {
        //Nuevo
        if (Proceso == "Nuevo") {
            var ObjReporte = ({
                Aplicacion: $('#MaestroReportes_Aplicativo').dxLookup("instance").option().value,
                StrGrupo: $('#MaestroReportes_Grupo').dxLookup("instance").option().value,
                StrSubGrupo: $('#MaestroReportes_Subgrupo').dxLookup("instance").option().value,
                StrIdReporte: DatosReporte_StrIdReporte,
                StrDescripcion: DatosReporte_StrDescripcion,
                Activado: ($("#txtReporte_Estado_Activo").dxCheckBox("instance").option().value) ? 1 : 0,
                IntTipoFiltro: $('#txtReporte_Tipo_Filtro').dxLookup("instance").option().value
            });

            SrvReportes.Guardar(ObjReporte).then(function (data) {

                limpiarReporte();
                $rootScope.ObtenerReportes();
                //Cierro la vista modal
                //cerrarModal('modal_Reportes');
                $("#PnlGridReportes").show();
                $("#PnlGestionReportes").hide();
                LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
                //ObtenerReportes();
            }, function (response) {
                $('#txtStrIdReporte').focus();
            });

            //FocoRegistro(data.Datos.StrIdReporte);
        }
        //Editar
        if (Proceso == "Editar") {

            var ObjReporte = ({
                Aplicacion: $('#MaestroReportes_Aplicativo').dxLookup("instance").option().value,
                StrGrupo: $('#MaestroReportes_Grupo').dxLookup("instance").option().value,
                StrSubGrupo: $('#MaestroReportes_Subgrupo').dxLookup("instance").option().value,
                StrIdReporte: DatosReporte_StrIdReporte,
                StrDescripcion: DatosReporte_StrDescripcion,
                Activado: ($("#txtReporte_Estado_Activo").dxCheckBox("instance").option().value) ? 1 : 0,
                IntTipoFiltro: $('#txtReporte_Tipo_Filtro').dxLookup("instance").option().value
            });

            SrvReportes.Editar(ObjReporte, CodigoReporteGlobal).then(function (data) {
                // Limpiar campos
                limpiarReporte();

                $rootScope.ObtenerReportes();

                //Cierro la vista modal				
                //cerrarModal('modal_Reportes');
                $("#PnlGridReportes").show();
                $("#PnlGestionReportes").hide();
                LoadSwalBasic('success', 'Notificación', 'Registro actualizado correctamente.', 'btn btn-success', 'Aceptar');
                FocoRegistro(data.Datos.StrIdReporte);
                //ObtenerReportes();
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
        $('#MaestroReportes_Aplicativo').dxLookup({ value: data.Aplicacion });
        $('#MaestroReportes_Grupo').dxLookup({ value: data.StrGrupo });
        $('#MaestroReportes_Subgrupo').dxLookup({ value: data.StrSubGrupo });
        $("#txtIdReporte").dxTextBox({ value: data.StrIdReporte });
        $("#txtReporte_Descripcion").dxTextBox({ value: data.StrDescripcion });
        $('#txtReporte_Tipo_Filtro').dxLookup({ value: data.IntTipoFiltro });
        $("#txtReporte_Estado_Activo").dxCheckBox({ value: (data.Activado) ? true : false });

        Proceso = "Editar";
        //Deshabilitamos el control de cogido
        $("#txtIdReporte").dxTextBox({ disabled: true });
        setTimeout(function () {
            //Enviamos el foco a la descripción del registro
            $('input[name="Descripcion"]').focus();
        }, 500);

        ObtenerCamposdelReporte(data.StrIdReporte);
    }

    //Limpia la pantalla para crear nuevo registro
    limpiarReporte = function () {
        $("#txtIdReporte").dxTextBox({ disabled: false });
        $('#MaestroReportes_Aplicativo').dxLookup({ value: "" });
        $('#MaestroReportes_Grupo').dxLookup({ value: "" });
        $('#MaestroReportes_Subgrupo').dxLookup({ value: "" });
        $("#txtIdReporte").dxTextBox({ value: "" });
        $("#txtReporte_Descripcion").dxTextBox({ value: "" });
        $('#txtReporte_Tipo_Filtro').dxLookup({ value: "" });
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
                    }, {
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
			    caption: "Tipo",
			    dataField: "StrTipo",
			    dataType: "string",
			    width: "15%",
			    lookup: {
			        dataSource: Tipos_de_Datos,
			        displayExpr: 'Name',
			        valueExpr: 'ID',
			    },

			},
            {
                caption: "Tipo Operación",
                dataField: "IntTipoCalculo",
                width: "15%",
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
	    }
	    ,
	    {
	        ID: "percent",
	        Name: 'Porcentaje',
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
