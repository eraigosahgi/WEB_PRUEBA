Reportes_Storage = [];
AlmacenReportes = new DevExpress.data.ArrayStore({
    key: "StrIdReporte",

    data: Reportes_Storage
});

Reportes_Columnas_Storage = [];
AlmacenReportesColumnas = new DevExpress.data.ArrayStore({
    key: "StrColumna",

    data: Reportes_Columnas_Storage
});

const Aplicativos = [{
    ID: 23,
    DESCRIPCION: 'Administrativo'
}, {
    ID: 24,
    DESCRIPCION: 'Contable'
}, {
    ID: 25,
    DESCRIPCION: 'Nómina'
}, {
    ID: 26,
    DESCRIPCION: 'POS'
}, {
    ID: 27,
    DESCRIPCION: 'CRM'
}]

const filstrosFechas = [{
    ID: 0,
    DESCRIPCION: 'Fechas'
}, {
    ID: 1,
    DESCRIPCION: 'Periodos'
}]

//Cotrolador de Consulta de Grid
app.controller('ConsultaReportesController', function ConsultaReportesController($scope, $rootScope, $location, SrvReportes) {



    $rootScope.ObtenerReportes = function () {
        Reportes_Storage = [];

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
                    title: "Selector de Columnas"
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
                    dataField: "Aplicacion",
                    caption: "Aplicativo",
                    dataType: "number",
                    lookup: {
                        dataSource: Aplicativos,
                        displayExpr: 'ID',
                        valueExpr: 'ID',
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
                    caption: "SubGrupo",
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
                    dataField: "StrIdReporte",
                    caption: "Codigo",
                    dataType: "string",
                    width: "20%",
                },
                {
                    caption: "Descripción",
                    dataField: "StrDescripcion",
                    dataType: "string"
                },
                {
                    caption: "Tipo Filtro",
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
                Reportes_Storage = d;
                AlmacenReportes.push([{ type: "insert", data: Reportes_Storage }]);
            });
        }
    }

});

//Controlador de gestión del Reporte
app.controller('GestionReportesController', function GestionReportesController($scope, $rootScope, $location, SrvReportes, SrvComboTabla) {
    var DatosReporte_StrIdReporte;
    var DatosReporte_StrDescripcion;
    var IdSeguridad_Reporte = '';
    var ValidarGestionReportes = "ValidarGestionReportes";
    $("#summary_Reportes").dxValidationSummary(
	{
	    validationGroup: ValidarGestionReportes
	});

    $('#txtReporte_Aplicativo').dxLookup({
        tabIndex: 23101120,
        accessKey: "ReportesAplicativo",
        items: Aplicativos,
        displayExpr: function (Aplicativos) {
            return Aplicativos && +Aplicativos.ID + ' - ' + Aplicativos.DESCRIPCION;
        },
        onValueChanged: function (Aplicativos) {


            consultarGrupoAplicativo(Aplicativos.value);

        },
        valueExpr: 'ID',
        //value: employees[0].ID,       
    });

    function consultarGrupoAplicativo(padre, valor_grupo) {
        $.ajax({
            type: "GET",
            url: sessionStorage.getItem("RutaServicios") + '/api/Opciones/ObtenerXPadre?padre=' + padre,
            headers:
           {
               'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
           },
            success: function (grupos) {


                $('#txtReporte_Aplicativo').dxLookup({
                    tabIndex: 23101120,
                    accessKey: "ReportesAplicativo",
                    items: grupos,
                    displayExpr: function (Aplicativos) {
                        return Aplicativos && +Aplicativos.ID + ' - ' + Aplicativos.DESCRIPCION;
                    },
                });


                if (valor_grupo != undefined && valor_grupo != '') {
                    $('#txtReporte_Grupo').dxLookup({ value: valor_grupo });
                }


            },
        }).fail(function (response) {
            DevExpress.ui.notify(response, 'error', 9000);
        });



    }


    /*
     $('#txtReporte_Grupo').dxLookup({
                tabIndex: 23101121,
                dataSource: DevExpress.data.AspNet.createStore({
                    key: 'IdOpcion',
                    loadUrl: sessionStorage.getItem("RutaServicios") + "api/Opciones/Obtener",
                    //loadParams: { select: "[ 'IdSeguridad','" + codigo + "','" + descripcion + "']" },
                    loadParams: { select: "[ 'IdOpcion','Descripcion']" },
                    onBeforeSend: function (method, ajaxOptions) {
                        //if (valor_filtro == undefined) {
                        //        var datos = $("#Lista_" + filtro).dxLookup("instance");
                        //        valor_filtro = datos.option().value;
                        //    }
                        //    if (valor_filtro != undefined) {
                        switch (Aplicativos.value) {
                            case 23:
                                ajaxOptions.data.filter = "['OpcionPadre', 23500]";
                                break;
                            case 24:
                                ajaxOptions.data.filter = "['OpcionPadre', 24500]";
                                break;
                            case 25:
                                ajaxOptions.data.filter = "['OpcionPadre', 25500]";
                                break;
                            case 26:
                                ajaxOptions.data.filter = "['OpcionPadre', 26500]";
                                break;
                            case 27:
                                ajaxOptions.data.filter = "['OpcionPadre', 27500]";
                                break;
                        }
                        //}
                        //ajaxOptions.data.sort = '[{"selector":' + "'" + descripcion + "'" + ',"desc":false}]'
                        ajaxOptions.headers = {
                            'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                        };
                    },
                }),
                onValueChanged: function (key) {
                    $('#txtReporte_SubGrupo').dxLookup({
                        tabIndex: 23101122,
                        dataSource: DevExpress.data.AspNet.createStore({
                            key: 'IdOpcion',
                            loadUrl: sessionStorage.getItem("RutaServicios") + 'api/Opciones/Obtener',
                            //loadParams: { select: "[ 'IdSeguridad','" + codigo + "','" + descripcion + "']" },
                            loadParams: { select: "[ 'IdOpcion','Descripcion']" },
                            onBeforeSend: function (method, ajaxOptions) {
                                //ajaxOptions.data.sort = '[{"selector":' + "'" + descripcion + "'" + ',"desc":false}]'
                                switch (key.value) {
                                    case '235001':
                                        ajaxOptions.data.filter = "['OpcionPadre', 235001]";
                                        break;
                                    case '265001':
                                        ajaxOptions.data.filter = "['OpcionPadre', 265001]";
                                        break;
                                    case '265002':
                                        ajaxOptions.data.filter = "['OpcionPadre', 265002]";
                                        break;
                                    case '265003':
                                        ajaxOptions.data.filter = "['OpcionPadre', 265003]";
                                        break;
                                    case '265004':
                                        ajaxOptions.data.filter = "['OpcionPadre', 265004]";
                                        break;
                                }
                                ajaxOptions.headers = {
                                    'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                                };
                            }
                        }),
                        valueExpr: 'IdOpcion',
                        displayExpr: 'Descripcion'
                        //value: employees[0].ID,       
                    });
                },
                //displayExpr: function (Aplicativos) {
                //    return Aplicativos && +Aplicativos.ID + ' - ' + Aplicativos.DESCRIPCION;
                //},
                //valueExpr: 'ID',
                valueExpr: 'IdOpcion',
                displayExpr: 'Descripcion'
                //value: employees[0].ID,       
            });




    */










    $("#txtIdReporte").dxTextBox({
        tabIndex: 23101124,
        accessKey: "StrIdReporte",
        onValueChanged: function (data) {
            DatosReporte_StrIdReporte = data.value;
        }
		, onFocusOut: function (data) {
		    if (Proceso == "Nuevo") {
		        MaestroExiste(AlmacenReportes, "StrIdReporte", "StrDescripcion", data.component._changedValue);
		    }
		}

    }).dxValidator({
        validationGroup: ValidarGestionReportes,
        validationRules: [{
            type: "required",
            message: "Debe Indicar el código del Reporte "
        }, {
            type: "stringLength",
            max: 50,
            min: 1,
            message: "El código del Reporte  no puede ser mayor a 50 caracteres"
        }]
    });


    $("#btnreporte_disenio").dxButton({
        tabIndex: 23101128,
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





    $("#txtIdReporte").focus();
    $("#txtReporte_Descripcion").dxTextBox({
        tabIndex: 23101125,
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

    $('#txtReporte_Tipo_Filtro').dxLookup({
        tabIndex: 23101126,
        items: filstrosFechas,
        displayExpr: 'DESCRIPCION',
        valueExpr: 'ID',
        //value: employees[0].ID,       
    });


    $("#txtReporte_Estado_Activo").dxCheckBox({
        tabIndex: 23101127,
        name: "Activo",
        text: 'Activo',
        value: false
    });


    //Botón guardar
    $("#BtnGuardarReportes").dxButton({
        tabIndex: 23101129,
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


    //Guardar Reporte
    function GuardarReportes() {
        //Nuevo
        if (Proceso == "Nuevo") {
            var ObjReporte = ({
                Aplicacion: $('#txtReporte_Aplicativo').dxLookup("instance").option().value,
                StrGrupo: $('#txtReporte_Grupo').dxLookup("instance").option().value,
                StrSubGrupo: $('#txtReporte_SubGrupo').dxLookup("instance").option().value,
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

            FocoRegistro(data.Datos.StrIdReporte);
        }
        //Editar
        if (Proceso == "Editar") {

            var ObjReporte = ({
                Aplicacion: $('#txtReporte_Aplicativo').dxLookup("instance").option().value,
                StrGrupo: $('#txtReporte_Grupo').dxLookup("instance").option().value,
                StrSubGrupo: $('#txtReporte_SubGrupo').dxLookup("instance").option().value,
                StrIdReporte: DatosReporte_StrIdReporte,
                StrDescripcion: DatosReporte_StrDescripcion,
                Activado: ($("#txtReporte_Estado_Activo").dxCheckBox("instance").option().value) ? 1 : 0,
                IntTipoFiltro: $('#txtReporte_Tipo_Filtro').dxLookup("instance").option().value
            });

            SrvReportes.Editar(ObjReporte, CodigoReporteGlobal).then(function (data) {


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
        $('input[accesskey="ReportesAplicativo"]').attr('id', 'txtReporte_Aplicativo');
        setTimeout(function () {
            $('#txtReporte_Aplicativo').focus();
        }, 500);
    }

    //Editar
    $rootScope.editarReporte = function (data) {
        console.log(data);
        IdSeguridad_Reporte = data.IdSeguridad;
        CodigoReporteGlobal = data.StrIdReporte;
        $("#btnreporte_disenio").dxButton({ disabled: false });
        $('#txtReporte_Aplicativo').dxLookup({ value: data.Aplicacion });

        consultarGrupoAplicativo(data.Aplicacion, data.StrGrupo);

        $('#txtReporte_Grupo').dxLookup({ value: data.StrGrupo });
        $('#txtReporte_SubGrupo').dxLookup({ value: data.StrSubGrupo });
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
        $('#txtReporte_Aplicativo').dxLookup({ value: "" });
        $('#txtReporte_Grupo').dxLookup({ value: "" });
        $('#txtReporte_SubGrupo').dxLookup({ value: "" });
        $("#txtIdReporte").dxTextBox({ value: "" });
        $("#txtReporte_Descripcion").dxTextBox({ value: "" });
        $('#txtReporte_Tipo_Filtro').dxLookup({ value: "" });
        $("#txtReporte_Estado_Activo").dxCheckBox({ value: false });
        Proceso = "Nuevo";
        $('.validation-summary-errors').remove();
        $("#dataGridColumnas").dxDataGrid({ dataSource: null });
    }

    $("#BtnCancelarReportes").dxButton({
        tabIndex: 30,
        icon: "close",
        text: "Cerrar",
        type: "normal",
        onClick: function (e) {
            $("#PnlGridReportes").show();
            $("#PnlGestionReportes").hide();
        }
    });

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
                mode: 'batch',
                allowUpdating: true,
                allowDeleting: true,
                allowAdding: true,
            },
            dataSource: DevExpress.data.AspNet.createStore({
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
            pager: {
                showPageSizeSelector: true,
                allowedPageSizes: [10, 15, 20],
                showInfo: true
            },
            columns: [
			{
			    dataField: "StrColumna",
			    caption: "Columna",
			    dataType: "string",
			    width: "20%",
			    disabled: true
			},
			{
			    caption: "Tipo",
			    dataField: "StrTipo",
			    dataType: "string",
			    lookup: {
			        dataSource: Tipos_de_Datos,
			        displayExpr: 'Name',
			        valueExpr: 'ID',
			    },

			},
            {
                caption: "Tipo Operación",
                dataField: "IntTipoCalculo",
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
			    dataType: "number"
			}
            ]



        });






    }

    //***********************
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


    ]
    //***********************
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


    ]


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
