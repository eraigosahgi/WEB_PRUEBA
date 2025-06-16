var ComprobantesGeneral = [];
AlmacenComprobantesGestionEncabezadoGeneral = new DevExpress.data.ArrayStore({
    key: "IdSeguridad",
    data: ComprobantesGeneral
});

var ComprobanteGestionEncabezado = [];
var AlmacenComprobantesGestionEncabezado = new DevExpress.data.ArrayStore({
    key: "IdSeguridad",
    data: ComprobanteGestionEncabezado
});

var ProcesoComprobante;
var MaestrodeComprobantesTipoDocumento;
var ModoContableEmpresa;
var ModoContableUsuario;
var Proceso = "";
var Datos_Cabeza;
var Datos_IntId;

//Controlador de consulta de Comprobantes
app.controller('ComprobantesConsultaController', function ComprobantesConsultaController($scope, $rootScope, $location, SrvComboTabla, SrvComprobantes) {

    $rootScope.ObtenerTodoslosComprobantes = function () {
        ObtenerComprobantes();
    };

    ObtenerComprobantes();

    //Obtener lista de Comprobantes
    function ObtenerComprobantes() {
        SrvComprobantes.Obtener().then(function (Comprobantes) {

            var Eliminar = Comprobantes.Eliminar;
            var Editar = Comprobantes.Editar;
            var Agregar = Comprobantes.Ingresar;
            var Imprimir = Comprobantes.Imprimir;

            ModoContableEmpresa = Comprobantes.modo_contable_empresa;
            ModoContableUsuario = Comprobantes.modo_contable_usuario;

            //Se valida el modo contable de la empresa u el usuario para saber que campos deben estar activos y cual seria la etiqueta en la cuenta y cuenta equivalente.
            if (Comprobantes.modo_contable_usuario == "0") {
                $('#lblMaestroComprobantesCuentaEQ').text("Cuenta NIIF");
            }

            if (Comprobantes.modo_contable_usuario == "1") {
                $('#lblMaestroComprobantesCuentaEQ').text("Cuenta PCGA");
            }

            if (Comprobantes.modo_contable_empresa != "2") {
                $('#pnlMaestroComprobantesCuentaEQ').hide();
            } else {
                $('#pnlMaestroComprobantesCuentaEQ').show();
            }

            Comprobantes = Comprobantes.Datos;

            AlmacenComprobantesGestionEncabezadoGeneral = new DevExpress.data.ArrayStore({
                key: "IdSeguridad",
                data: Comprobantes
            });

            $("#ListagridComprobantes").dxDataGrid({
                "export": {
                    enabled: true,
                    fileName: "Comprobantes",
                    id: "BtnExportar",
                    allowExportSelectedData: false, texts: { exportAll: "Exportar a Excel" }
                },
                dataSource: {
                    store: AlmacenComprobantesGestionEncabezadoGeneral,
                    reshapeOnPush: true
                },
                //dataSource: Comprobantes,
                remoteOperations: true,
                rowAlternationEnabled: true,
                showRowLines: true,
                showColumnLines: true,
                showBorders: true,
                focusedRowEnabled: true,
                allowColumnResizing: true,
                keyExpr: "IdSeguridad",
                filterRow: {
                    visible: true,
                    applyFilter: "auto"
                },
                headerFilter: {
                    visible: Agregar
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
                onToolbarPreparing: function (e) {
                    var dataGrid = e.component;

                    e.toolbarOptions.items.unshift({

                        location: "after",
                        widget: "dxButton",
                        options: {
                            icon: "refresh", elementAttr: { title: "Actualizar" },
                            onClick: function () {
                                ObtenerComprobantes();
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

					            LimpiarComprobante();
					            ProcesoComprobante = "Nuevo";
					            ComprobantesMaestroIrAGestion();
					        }
					    }
					})
                },
                onContentReady: function (e) {

                },
                onFocusedRowChanged: function (e) {
                    try {
                        CodigoCuentaGlobal = e.row.key;
                    } catch (e) {
                        $("#ListagridComprobantes").dxDataGrid("instance").refresh();
                    }
                },
                columns: [
				{
				    caption: "Gestión",
				    width: 100,
				    showInColumnChooser: false,
				    cellTemplate: function (container, options) {


				        //var linkPDF = (options.data.facturae.StrRutaPDF != null && options.data.facturae.StrRutaPDF != "") ? '<a style="margin-top:-15px; margin-left:10px; display: inline-block;"   href="' + options.data.facturae.StrRutaPDF + '" target="_blank"; class="icon-file-pdf" title="ver PDF"></a>' : ""
				        var linkPDF;

				        if (Imprimir) {
				            linkPDF = '<a style="margin-top:-15px; margin-left:10px; display: inline-block; cursor:pointer;" title="Imprimir" class="icon-file-pdf" title="ver PDF"></a>';
				        }

				        try {
				            Editar = (Editar == true || Editar == "inline-block") ? "inline-block" : "none";
				        } catch (e) { }


				        try {
				            Eliminar = (Eliminar == true || Eliminar == "inline-block") ? "inline-block" : "none";
				        } catch (e) { }


				        $("<div style='display: flex; justify-content: space-around; flex-wrap: nowrap;'>")
                              .append(
                                $("<a style='scale: 1.2; text-decoration: none; margin-right:10px; display:inline-block' title='Ver' class='dx-link dx-link-edit dx-icon-info dx-ver-gestion'></a>&nbsp;&nbsp; ").dxButton({
                                    elementAttr: { title: "Ver" },
                                    onClick: function () {

                                        LimpiarComprobante();
                                        ComprobantesMaestroIrAGestion();
                                        ConsultarComprobante(options.data, true);
                                    }
                                }).removeClass("dx-button dx-button-normal dx-widget")
                            )
							.append(
                                $("<a style='scale: 1.2; text-decoration: none; margin-right:10px; display:" + Editar + " ' title='Editar' class='dx-link dx-link-edit dx-icon-edit' ></a>&nbsp;&nbsp; ").dxButton({
                                    onClick: function () {

                                        LimpiarComprobante();
                                        ProcesoComprobante = "Editar";
                                        ComprobantesMaestroIrAGestion();
                                        ConsultarComprobante(options.data);

                                        EditandoDocumentoContable = true;

                                        $("#txtComprobanteGestion").focus();
                                        $("#txtComprobanteGestion").val(options.data.StrIdComprobante);

                                    }
                                }).removeClass("dx-button dx-button-normal dx-widget")
						)
						.append(
                                $("<a style='scale: 1.2; text-decoration: none; display:" + Eliminar + "' class='dx-link dx-link-delete dx-icon-trash dx-eliminar-gestion'></a>&nbsp;&nbsp;").dxButton({
                                    onClick: function () {

                                        LoadSwalConfirm('error', 'Proceso', '¿Desea eliminar el Comprobante: ' + options.data.StrDescripcion + ' Número: ' + options.data.StrIdComprobante + " ?", 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', EliminarComprobante, options.data.IdSeguridad);
                                    }
                                }).removeClass("dx-button dx-button-normal dx-widget")
						).append(
								$(linkPDF).dxButton({
								    onClick: function () {
								        //imprimir comprobante
								        if (options.data.IdSeguridad == null) {
								            LoadSwalBasic('error', 'Proceso', "Documento sin Id de Seguridad", 'btn btn-danger', 'Aceptar');
								        } else {
								            $.ajax({
								                url: sessionStorage.getItem("RutaServicios") + '/api/ObtenerAutenticacion', type: 'GET',
								                headers:
												{
												    'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
												},
								                success: function (datos) {

								                    OpenNewWindowPost(sessionStorage.getItem("RutaServicios") + "/Views/ReportViewer.aspx", {
								                        auth: JSON.stringify(datos),
								                        id_seguridad: options.data.IdSeguridad,
								                        tipo_documento: 4
								                    });

								                }
								            });

								        }


								    }
								}).removeClass("dx-button dx-button-normal dx-widget")
						).append()

							.append($(""))
							.appendTo(container);
				    }
				},

				{
				    dataField: "IdSeguridad",
				    visible: false,
				    showInColumnChooser: false,
				},
				//StrIdComprobante
				{
				    width: "10%",
				    caption: "Comprobante",
				    dataField: "StrIdComprobante",
				    dataType: "string",
				    sortOrder: 'asc',
				},
				{
				    caption: "Descripción",
				    dataField: "StrDescripcion",
				    dataType: "string",
				},
				//Maneja Consecutivo
				{
				    width: "10%",
				    caption: "Maneja Consecutivo",
				    dataField: "IntManConsecutivo",
				    dataType: "boolean",
				}

                ],
            });
        });
    }
    //Consultar Comprobantes

    //Eliminar Comprobante
    function EliminarComprobante(IdSeguridad) {
        SrvComprobantes.Eliminar(IdSeguridad).then(function (data) {
            AlmacenComprobantesGestionEncabezadoGeneral.push([{
                type: "remove",
                key: data.IdSeguridad
            }]);

            $("#ListagridComprobantes").dxDataGrid("instance").refresh();
        });
    }

});

//Controlador de gestion de Comprobantes
app.controller('ComprobantesGestionController', function ComprobantesGestionController($scope, $rootScope, $location, SrvComboTabla, SrvListaGenerica, SrvComprobantes) {

    var
	Datos_Codigo = "",
	Datos_Descripcion = "",
	Datos_ControlConsecutivo = 0;
    Datos_Transaccion = "";
    opcion_permiso = 2420133;
    var Proceso;
    var IdSeguridad;

    var GrupoValidarComprobanteGestion = "GrupoValidarComprobanteGestion";

    // Código
    $("#txtMaestroComprobante_Codigo").dxTextBox({
        label: "Código",
        tabIndex: opcion_permiso + "01",
        onValueChanged: function (data) {
            Datos_Codigo = data.value;
        },
    }).dxValidator({
        validationGroup: GrupoValidarComprobanteGestion,
        validationRules: [{
            type: "required",
            message: "El código es requerido."
        }, {
            type: "stringLength",
            max: 50,
            min: 0,
            message: "El valor en letras no puede ser mayor a 50 caracteres."
        }]
    });

    // Descripción
    $("#txtMaestroComprobante_Descripcion").dxTextBox({
        label: "Descripción",
        tabIndex: opcion_permiso + "02",
        name: "controltxtMaestroComprobante_Descripcion",
        onValueChanged: function (data) {
            Datos_Descripcion = data.value;
        },
        onKeyDown: function (data) {
            if (data.event.keyCode == "13") {
                CambiarTab("General");
            }
        },
    }).dxValidator({
        validationGroup: GrupoValidarComprobanteGestion,
        validationRules: [{
            type: "required",
            message: "La descripción es requerida."
        }, {
            type: "stringLength",
            max: 50,
            min: 0,
            message: "El valor en letras no puede ser mayor a 50 caracteres"
        }]
    });

    // Maneja consecutivo
    $("#txtMaestroComprobante_ControlConsecutivo").dxCheckBox({
        tabIndex: opcion_permiso + "03",
        text: 'Maneja Consecutivo',
        onValueChanged: function (data) {
            Datos_ControlConsecutivo = (data.value) ? 1 : 0;
        },
        onContentReady: function (e) {
            $('#txtMaestroComprobante_ControlConsecutivo').keydown(function (data) {
                if (data.keyCode == 13 || data.keyCode == 113) {
                    //cambiar a transacción
                }
            });
        }
    });

    // Transacción
    CargarListaLookup("/api/Transacciones/ConsultarMestroNew", "txtMaestroComprobante_Transaccion", "Transacción", "IntIdTransaccion", "StrDescripcion", opcion_permiso + "04");
    $("#txtMaestroComprobante_Transaccion").dxLookup({
        label: "Transacción",
        placeholder: '',
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (e) {
            Datos_Transaccion = e.value;

            TeclaEnterComprobanteTransacciones();
        },
    });

    /*BOTONES FORMULARIO*/
    $("#BtnGuardarComprobante").dxButton({
        tabIndex: -1,
        icon: 'save',
        text: "Guardar",
        type: "default",
        validationGroup: GrupoValidarComprobanteGestion,
        onClick: function (e) {
            var result = e.validationGroup.validate();
            if (result.isValid) {
                GuardarComprobante();
            }
        }
    });

    $("#BtnCancelarComprobante").dxButton({
        tabIndex: -1,
        icon: "close",
        text: "Cerrar",
        type: "normal",
        onClick: function (e) {
            ComprobantesMaestroIrAConsulta();
        }
    });

    //Tecla Enter Transacción
    $scope.TeclaEnterComprobanteTransaccionesCtrl = function (transaccion) {

        // Valida si transacción está vacía
        if (transaccion == null || transaccion == "") {
            return;
        }

        SrvComprobantes.ObtenerParametrosContabilidadAdm(transaccion, 1).then(function (data) {
            ConsultarComprobantesDetalle(data);
        });

        SrvComprobantes.ObtenerParametrosContabilidadAdm(transaccion, 0).then(function (data) {
            ConsultarComprobantesDetalleDetalle(data);
        });

        setTimeout(function () {
            $("#BtnGuardarComprobante").focus();
        }, 500);
    }

    var datos_naturaleza = [
	{
	    Codigo: "2",
	    Descripcion: "Crédito",
	}, {
	    Codigo: "0",
	    Descripcion: "=",
	}, {
	    Codigo: "1",
	    Descripcion: "Débito",
	}]

    //Detalle Encabezado
    function ConsultarComprobantesDetalle(data) {

        var disabled_grid = $("#txtMaestroComprobante_Descripcion").dxTextBox("instance").option("disabled");

        ComprobanteGestionEncabezado = data.Datos;
        AlmacenComprobantesGestionEncabezado = new DevExpress.data.ArrayStore({
            key: "IdSeguridad",
            data: ComprobanteGestionEncabezado
        });

        consecutivoMaestroComprobante = 0;
        $("#gridParametrosComprobantesEncabezado").dxDataGrid({
            dataSource: {
                store: AlmacenComprobantesGestionEncabezado,
                reshapeOnPush: true
            },
            visible: true,
            focusedRowEnabled: true,
            columnAutoWidth: true,
            rowAlternationEnabled: true,
            remoteOperations: true,
            showRowLines: true,
            showColumnLines: true,
            showBorders: true,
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
                title: "Selector de Columnas"
            },
            onToolbarPreparing: function (e) {
                var dataGrid = e.component;

                e.toolbarOptions.items.unshift(
				{
				    location: "after",
				    widget: "dxButton",
				    visible: !disabled_grid,
				    options: {
				        icon: "add", elementAttr: { title: "Nuevo" },
				        onClick: function () {
				            ComprobantesMaestroIrAGestionFormulario();
				            //Nuevo Detalle Encabezado
				            $rootScope.NuevoDetalleComprobantes(1);
				        }
				    }
				})
            },
            //onContentReady: function (e) {
            //	$("input[type=text]").focus(function () {
            //		this.select();
            //	});
            //	//Texto seleccionado al tener Foco
            //	$("input[type=number]").focus(function () {
            //		this.select();
            //	});
            //	$('#gridParametrosComprobantesEncabezado tr td').keydown(function (data) {
            //		if (data.keyCode == 13 || data.keyCode == 113) {
            //			var dato = data.target;
            //			var control = dato.querySelector('.dx-texteditor-input');
            //			if (control != null) {
            //				setTimeout(function () {
            //					$('#' + control.id).focus();
            //				}, 100);
            //			} else {
            //				control = dato.querySelector('input');
            //				if (control != null) {
            //					setTimeout(function () {
            //						$("input[name=" + control.name + "]").parent().focus()
            //					}, 100);
            //				}
            //			}
            //		}
            //	});
            //	//RefrescarComprobanteContable(Comprobante_detalle);
            //},
            columnFixing: {
                enabled: true
            },
            allowColumnResizing: true,
            columns: [
                {
                    caption: "Gestión",
                    width: "55px",
                    fixed: true,
                    visible: !disabled_grid,
                    showInColumnChooser: false,
                    cellTemplate: function (container, options) {

                        //var linkPDF = (options.data.facturae.StrRutaPDF != null && options.data.facturae.StrRutaPDF != "") ? '<a style="margin-top:-15px; margin-left:10px; display: inline-block;"   href="' + options.data.facturae.StrRutaPDF + '" target="_blank"; class="icon-file-pdf" title="ver PDF"></a>' : ""
                        var linkPDF;

                        Editar = !disabled_grid;
                        Eliminar = !disabled_grid;

                        try {
                            Editar = (Editar == true || Editar == "visibility") ? "visibility" : "hidden";
                        } catch (e) { }


                        try {
                            Eliminar = (Eliminar == true || Eliminar == "visibility") ? "visibility" : "hidden";
                        } catch (e) { }

                        $("<div style='display: flex; justify-content: space-around; flex-wrap: nowrap;'>")
                        .append(
							    $("<a style='scale: 1.2; display: inline-block;  margin-right:10px; visibility:" + Editar + " '  title='Editar' class='dx-link dx-link-edit dx-icon-edit' ></a>&nbsp;&nbsp; ").dxButton({
							        onClick: function () {
							            Datos_Cabeza = 1;
							            Datos_IntId = options.data.IntId;
							            $rootScope.LLenarDetalleComprobantes(options.data);
							            ComprobantesMaestroIrAGestionFormulario();
							        }
							    }).removeClass("dx-button dx-button-normal dx-widget")
					    ).append(
							    $("<a style='scale: 1.2; display: inline-block; visibility:" + Eliminar + "' class='dx-link dx-link-delete dx-icon-trash'></a>&nbsp;&nbsp;").dxButton({
							        onClick: function () {

							            //LoadSwalConfirm('error', 'Proceso', '¿Desea eliminar el Registro: ' + options.data.Comprobante + ' Número: ' + options.data.IntDocumento + " ?", 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.EliminarParametroContable, options.data.IdSeguridad);
							            LoadSwalConfirm('error', 'Proceso', '¿Desea eliminar el Registro ?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.EliminarParametroContable, options.data.IntId);
							        }
							    }).removeClass("dx-button dx-button-normal dx-widget")
					    ).append(
						    $(linkPDF).dxButton({
						        onClick: function () {
						            //imprimir comprobante
						            if (options.data.IdSeguridad == null) {
						                LoadSwalBasic('error', 'Proceso', "Documento sin Id de Seguridad", 'btn btn-danger', 'Aceptar');
						            } else {
						                $.ajax({
						                    url: sessionStorage.getItem("RutaServicios") + '/api/ObtenerAutenticacion', type: 'GET',
						                    headers:
										    {
										        'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
										    },
						                    success: function (datos) {

						                        OpenNewWindowPost(sessionStorage.getItem("RutaServicios") + "/Views/ReportViewer.aspx", {
						                            auth: JSON.stringify(datos),
						                            id_seguridad: options.data.IdSeguridad,
						                            tipo_documento: 4
						                        });
						                    }
						                });
						            }
						        }
						    }).removeClass("dx-button dx-button-normal dx-widget")
					    ).append()
						    .append($(""))
						    .appendTo(container);
                    }
                },
			    //Id de Seguridad
			    {
			        allowColumnResizing: false,
			        caption: "",
			        dataField: "IdSeguridad",
			        visible: false,
			        showInColumnChooser: false
			    },
			    //Valor			
			    {
			        caption: "Valor",
			        dataField: "IntValor",
			        visible: true,
			        width: "150px",
			        allowFiltering: false,
			        allowSorting: false,
			    },
			    //Resp05			
			    {
			        caption: "Resp05",
			        dataField: "IntResp05",
			        visible: true,
			        width: "150px",
			        allowFiltering: false,
			        allowSorting: false,
			    },
			    //RegimenTercero			
			    {
			        caption: "Régimen tercero",
			        dataField: "IntRegimenTercero",
			        visible: true,
			        width: "150px",
			        allowFiltering: false,
			        allowSorting: false,
			    },
			    {
			        caption: "Clase",
			        dataField: "StrLinea",
			        visible: true,
			        width: "150px",
			        allowFiltering: false,
			        allowSorting: false,
			    },
			    //Naturaleza			
			    {
			        caption: "Naturaleza de la cuenta",
			        dataField: "StrNaturaleza",
			        width: "150px",
			        visible: true,
			        allowFiltering: false,
			        allowSorting: false,
			        lookup: {
			            dataSource: datos_naturaleza,
			            displayExpr: "Descripcion",
			            valueExpr: "Codigo"
			        }
			    },
			    //Porcentaje			
			    {
			        caption: "Porcentaje",
			        dataField: "IntPorcentaje",
			        width: "150px",
			        visible: true,
			        allowFiltering: false,
			        allowSorting: false,
			        inputAttr: {
			            style: "text-align: right;",
			        },
			        format: {
			            type: "percent",
			            precision: ptro_gen_porcentaje_decimales,
			        },
			    },
			    //Cuenta 
			    {
			        caption: "Cuenta",
			        dataField: (data.modo_contable_usuario == "0") ? "StrCuentaPCGA" : "StrCuentaNIIF",
			        width: "200",
			        allowFiltering: false,
			        allowSorting: false,
			    },
			    //Cuenta EQ
			    {
			        caption: (data.modo_contable_usuario == "0") ? "Cuenta NIIF" : "Cuenta PCGA",
			        dataField: (data.modo_contable_usuario == "0") ? "StrCuentaNIIF" : "StrCuentaPCGA",
			        width: "200px",
			        visible: (data.modo_contable_empresa == "2") ? true : false,
			        allowFiltering: false,
			        allowSorting: false,
			    },
			    //Documento			
			    {
			        caption: "Documento",
			        dataField: "StrDocumento",
			        width: "150px",
			        visible: true,
			        allowFiltering: false,
			        allowSorting: false,
			    },
			    //DocRef			
			    {
			        caption: "DocRef",
			        dataField: "StrDocRef",
			        width: "150px",
			        visible: true,
			        allowFiltering: false,
			        allowSorting: false,
			    },
			    //Tercero
			    {
			        caption: "Tercero",
			        dataField: "StrNit",
			        width: "150px",
			        allowFiltering: false,
			        allowSorting: false,
			    },
			    //Base
			    {
			        caption: "Base",
			        dataField: "IntBase",
			        width: "150px",
			        allowFiltering: false,
			        allowSorting: false,
			    },
			    //Detalle
			    {
			        caption: "Detalle",
			        dataField: "StrDetalle",
			        visible: true,
			        width: "300px",
			        allowFiltering: false,
			        allowSorting: false,
			    },
			    //Agrupar			
			    {
			        caption: "Agrupar",
			        dataField: "StrAgrupar",
			        width: "150px",
			        visible: true,
			        allowFiltering: false,
			        allowSorting: false,
			    },
            ]
        });

        //Eliminar 
        $rootScope.EliminarParametroContable = function (IntId) {
            SrvComprobantes.EliminarParametrosContabilidadAdm(IntId).then(function (data) {

                TeclaEnterComprobanteTransacciones();

                if (data.IntCabeza == 1) {
                    AlmacenComprobantesGestionEncabezado.push([{
                        type: "remove",
                        key: IdSeguridad
                    }]);

                    $("#gridParametrosComprobantesEncabezado").dxDataGrid("instance").refresh();
                }
                if (data.IntCabeza == 0) {
                    AlmacenComprobantesGestionDetalle.push([{
                        type: "remove",
                        key: IdSeguridad
                    }]);
                    $("#gridParametrosComprobantesDetalle").dxDataGrid("instance").refresh();
                }

            });
        }

        //Crear Nueva linea en blanco
        //CrearNuevoConDetalle(detalle_comprobante_encabezado_en_blanco.detalles);
    }

    //Detalle Detalle
    function ConsultarComprobantesDetalleDetalle(data) {

        var disabled_grid = $("#txtMaestroComprobante_Descripcion").dxTextBox("instance").option("disabled");

        ComprobanteGestionDetalle = data.Datos;

        //visible: (data.modo_contable_empresa == "2") ? true : false,

        var tipo = data.tipo;
        var camposvisibles = (tipo == 1 || tipo == 0) ? true : false;
        MaestrodeComprobantesTipoDocumento = camposvisibles;
        AlmacenComprobantesGestionDetalle = new DevExpress.data.ArrayStore({
            key: "IdSeguridad",
            data: ComprobanteGestionDetalle
        });

        consecutivoMaestroComprobante = 0;
        $("#gridParametrosComprobantesDetalle").dxDataGrid({
            dataSource: {
                store: AlmacenComprobantesGestionDetalle,
                reshapeOnPush: true
            },
            visible: true,
            focusedRowEnabled: true,
            columnAutoWidth: true,
            rowAlternationEnabled: true,
            remoteOperations: true,
            showRowLines: true,
            showColumnLines: true,
            showBorders: true,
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
                title: "Selector de Columnas"
            },
            onToolbarPreparing: function (e) {
                var dataGrid = e.component;

                e.toolbarOptions.items.unshift(
				{
				    location: "after",
				    widget: "dxButton",
				    visible: !disabled_grid,
				    options: {
				        icon: "add", elementAttr: { title: "Nuevo" },
				        onClick: function () {
				            ComprobantesMaestroIrAGestionFormulario();
				            //Nuevo Detalle Encabezado
				            $rootScope.NuevoDetalleComprobantes(0);
				        }
				    }
				})
            },

            columnFixing: {
                enabled: true
            },
            allowColumnResizing: true,
            columns: [
                {
                    caption: "Gestión",
                    width: "55px",
                    fixed: true,
                    visible: !disabled_grid,
                    showInColumnChooser: false,
                    cellTemplate: function (container, options) {

                        //var linkPDF = (options.data.facturae.StrRutaPDF != null && options.data.facturae.StrRutaPDF != "") ? '<a style="margin-top:-15px; margin-left:10px; display: inline-block;"   href="' + options.data.facturae.StrRutaPDF + '" target="_blank"; class="icon-file-pdf" title="ver PDF"></a>' : ""
                        var linkPDF;

                        Editar = !disabled_grid;
                        Eliminar = !disabled_grid;

                        try {
                            Editar = (Editar == true || Editar == "visibility") ? "visibility" : "hidden";
                        } catch (e) { }

                        try {
                            Eliminar = (Eliminar == true || Eliminar == "visibility") ? "visibility" : "hidden";
                        } catch (e) { }

                        $("<div style='display: flex; justify-content: space-around; flex-wrap: nowrap;'>")
                        .append(
							    $("<a style='scale: 1.2; display: inline-block;  margin-right:10px; visibility:" + Editar + " '  title='Editar' class='dx-link dx-link-edit dx-icon-edit' ></a>&nbsp;&nbsp; ").dxButton({
							        onClick: function () {
							            Datos_Cabeza = 0;
							            Datos_IntId = options.data.IntId;
							            $rootScope.LLenarDetalleComprobantes(options.data);
							            ComprobantesMaestroIrAGestionFormulario();
							        }
							    }).removeClass("dx-button dx-button-normal dx-widget")
					    )
					    .append(
							    $("<a style='scale: 1.2; display: inline-block; visibility:" + Eliminar + "' class='dx-link dx-link-delete dx-icon-trash'></a>&nbsp;&nbsp;").dxButton({
							        onClick: function () {

							            //LoadSwalConfirm('error', 'Proceso', '¿Desea eliminar el Registro: ' + options.data.Comprobante + ' Número: ' + options.data.IntDocumento + " ?", 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.EliminarParametroContable, options.data.IdSeguridad);
							            LoadSwalConfirm('error', 'Proceso', '¿Desea eliminar el Registro ?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.EliminarParametroContable, options.data.IntId);
							        }
							    }).removeClass("dx-button dx-button-normal dx-widget")
					    ).append()

						    .append($(""))
						    .appendTo(container);
                    }
                },
			    //Id de Seguridad
			    {
			        caption: "",
			        dataField: "IdSeguridad",
			        width: "0%",
			        visible: false,
			        allowColumnResizing: false,
			        showInColumnChooser: false,
			        cellTemplate: function (container, options) {
			            $('<hidden>')
						    .append($('<hidden  id="txtIdSeguridad_' + consecutivoMaestroComprobante + '">' + options.data.IdSeguridad + '</hidden>'))
						    .appendTo(container);
			        },
			    },
                //IntId
                {
                    caption: "",
                    dataField: "IntId",
                    width: "0%",
                    visible: false,
                    allowColumnResizing: false,
                    showInColumnChooser: false,
                },
			    //Valor			
			    {
			        caption: "Valor",
			        dataField: "IntValor",
			        visible: true,
			        width: "150px",
			        allowFiltering: false,
			        allowSorting: false,
			    },
			    //Resp05			
			    {
			        caption: "Resp05",
			        dataField: "IntResp05",
			        visible: true,
			        width: "150px",
			        allowFiltering: false,
			        allowSorting: false,
			    },
			    //RegimenTercero			
			    {
			        caption: "Régimen tercero",
			        dataField: "IntRegimenTercero",
			        visible: true,
			        width: "150px",
			        allowFiltering: false,
			        allowSorting: false,
			    },
			    {
			        caption: "Clase",
			        dataField: "StrLinea",
			        visible: true,
			        width: "150px",
			        allowFiltering: false,
			        allowSorting: false,
			    },
			    //Iva			
			    {
			        caption: "IVA",
			        dataField: "StrIva",
			        visible: camposvisibles,
			        width: "150px",
			        allowFiltering: false,
			        allowSorting: false,
			    },
			    //Impuesto1			
			    {
			        caption: "Impuesto 1",
			        dataField: "StrImpuesto1",
			        visible: camposvisibles,
			        width: "150px",
			        allowFiltering: false,
			        allowSorting: false,
			    },
                //Impuesto2			
			    {
			        caption: "Impuesto 2",
			        dataField: "StrImpuesto2",
			        visible: camposvisibles,
			        width: "150px",
			        allowFiltering: false,
			        allowSorting: false,
			    },
			    //RetFte			
			    {
			        caption: "RET FTE",
			        dataField: "StrIRetFte",
			        visible: camposvisibles,
			        width: "150px",
			        allowFiltering: false,
			        allowSorting: false,
			    },
			    //Naturaleza			
			    {
			        caption: "Naturaleza de la cuenta",
			        dataField: "StrNaturaleza",
			        width: "150px",
			        visible: true,
			        allowFiltering: false,
			        allowSorting: false,
			        lookup: {
			            dataSource: datos_naturaleza,
			            displayExpr: "Descripcion",
			            valueExpr: "Codigo"
			        }
			    },
			    //Porcentaje			
			    {
			        caption: "Porcentaje",
			        dataField: "IntPorcentaje",
			        width: "150px",
			        visible: true,
			        allowFiltering: false,
			        allowSorting: false,
			        inputAttr: {
			            style: "text-align: right;",
			        },
			        format: {
			            type: "percent",
			            precision: ptro_gen_porcentaje_decimales,
			        },
			    },
			    //Cuenta 
			    {
			        caption: "Cuenta",
			        dataField: (data.modo_contable_usuario == "0") ? "StrCuentaPCGA" : "StrCuentaNIIF",
			        width: "200",
			        allowFiltering: false,
			        allowSorting: false,
			    },
			    //Cuenta EQ
			    {
			        caption: (data.modo_contable_usuario == "0") ? "Cuenta NIIF" : "Cuenta PCGA",
			        dataField: (data.modo_contable_usuario == "0") ? "StrCuentaNIIF" : "StrCuentaPCGA",
			        width: "200px",
			        visible: (data.modo_contable_empresa == "2") ? true : false,
			        allowFiltering: false,
			        allowSorting: false,
			    },
			    //Documento			
			    {
			        caption: "Documento",
			        dataField: "StrDocumento",
			        width: "150px",
			        visible: true,
			        allowFiltering: false,
			        allowSorting: false,
			    },
			    //DocRef			
			    {
			        caption: "DocRef",
			        dataField: "StrDocRef",
			        width: "150px",
			        visible: true,
			        allowFiltering: false,
			        allowSorting: false,
			    },
			    //Tercero
			    {
			        caption: "Tercero",
			        dataField: "StrNit",
			        width: "150px",
			        allowFiltering: false,
			        allowSorting: false,
			    },
			    //Base
			    {
			        caption: "Base",
			        dataField: "IntBase",
			        width: "150px",
			        allowFiltering: false,
			        allowSorting: false,
			    },
			    //Detalle
			    {
			        caption: "Detalle",
			        dataField: "StrDetalle",
			        visible: true,
			        width: "300px",
			        allowFiltering: false,
			        allowSorting: false,
			    },
			    //Agrupar			
			    {
			        caption: "Agrupar",
			        dataField: "StrAgrupar",
			        width: "150px",
			        visible: true,
			        allowFiltering: false,
			        allowSorting: false,
			    },
            ]
        });

        //Eliminar parametro
        $rootScope.EliminarParametroContable = function (IntId) {
            SrvComprobantes.EliminarParametrosContabilidadAdm(IntId).then(function (data) {
                TeclaEnterComprobanteTransacciones();
                if (data.IntCabeza == 1) {
                    AlmacenComprobantesGestionEncabezado.push([{
                        type: "remove",
                        key: IdSeguridad
                    }]);

                    $("#gridParametrosComprobantesEncabezado").dxDataGrid("instance").refresh();
                }
                if (data.IntCabeza == 0) {
                    AlmacenComprobantesGestionDetalle.push([{
                        type: "remove",
                        key: IdSeguridad
                    }]);
                    $("#gridParametrosComprobantesDetalle").dxDataGrid("instance").refresh();
                }

            });
        }

        //Crear Nueva linea en blanco
        //CrearNuevoConDetalle(detalle_comprobante_encabezado_en_blanco.detalles);
    }

    //Consultar Comprobante
    ConsultarComprobante = function (data, solo_ver) {
        //Se agrega este proceso para validar si el usuario le dio ver o editar
        if (solo_ver == undefined) {
            solo_ver = false;
        }

        ProcesoComprobante = "Editar";
        IdSeguridad = data.idSeguridad;
        $("#txtMaestroComprobante_Codigo").dxTextBox({ value: data.StrIdComprobante, disabled: solo_ver });
        $("#txtMaestroComprobante_Descripcion").dxTextBox({ value: data.StrDescripcion, disabled: solo_ver })
        $("#txtMaestroComprobante_ControlConsecutivo").dxCheckBox({ value: data.IntManConsecutivo, disabled: solo_ver });
        $("#txtMaestroComprobante_Transaccion").dxLookup({ value: data.transaccion });

        $("#BtnGuardarComprobante").dxButton({
            visible: !solo_ver //Se agrega este proceso para validar si el usuario le dio ver o editar
        });
    }

    //Limpiar Comprobante
    LimpiarComprobante = function (data) {
        ProcesoComprobante = "";
        IdSeguridad = "";
        $("#txtMaestroComprobante_Codigo").dxTextBox({ value: "", disabled: false });
        $("#txtMaestroComprobante_Descripcion").dxTextBox({ value: "", disabled: false })
        $("#txtMaestroComprobante_ControlConsecutivo").dxCheckBox({ value: false, disabled: false });
        $("#txtMaestroComprobante_Transaccion").dxLookup({ value: "", disabled: false });
        consecutivoMaestroComprobante = 0;
        $("#gridParametrosComprobantesEncabezado").dxDataGrid({ dataSource: "", visible: false });
        $("#gridParametrosComprobantesDetalle").dxDataGrid({ dataSource: "", visible: false });


        $("#BtnGuardarComprobante").dxButton({
            visible: true //Se agrega este proceso para validar si el usuario le dio ver o editar
        });
    }

    //Guardar 
    function GuardarComprobante() {
        //Nuevo
        if (ProcesoComprobante == "Nuevo") {
            var comprobante = ({
                StrIdComprobante: Datos_Codigo,
                IntManConsecutivo: Datos_ControlConsecutivo,
                StrDescripcion: Datos_Descripcion,
            });

            SrvComprobantes.Guardar(Datos_Transaccion, comprobante).then(function (data) {
                $rootScope.ObtenerTodoslosComprobantes();
                //var comprobante = {
                //	IdSeguridad: data.IdSeguridad,
                //	StrIdComprobante: data.StrIdComprobante,
                //	IntManConsecutivo: data.IntManConsecutivo,
                //	StrDescripcion: data.StrDescripcion,
                //}

                //AlmacenComprobantesGestionEncabezadoGeneral.push([{
                //	type: "insert",
                //	data: comprobante
                //}]);

                //limpiarProducto();
                FocoRegistro(data.IdSeguridad);
                $("#ListagridComprobantes").dxDataGrid("instance").refresh();
                $("#ListagridComprobantes").dxDataGrid("instance").focus();

                ComprobantesMaestroIrAConsulta();
                LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
            }, function (response) {
                //$('#txtStrIdProducto').focus();
            });
        }
        //Editar
        if (ProcesoComprobante == "Editar") {

            var comprobante = ({
                IdSeguridad: IdSeguridad,
                StrIdComprobante: Datos_Codigo,
                IntManConsecutivo: Datos_ControlConsecutivo,
                StrDescripcion: Datos_Descripcion,
            });

            SrvComprobantes.Editar(Datos_Transaccion, comprobante).then(function (data) {
                $rootScope.ObtenerTodoslosComprobantes();
                //var comprobante = {
                //	IdSeguridad: data.IdSeguridad,
                //	StrIdComprobante: data.StrIdComprobante,
                //	IntManConsecutivo: data.IntManConsecutivo,
                //	StrDescripcion: data.StrDescripcion,
                //}

                //AlmacenComprobantesGestionEncabezadoGeneral.push([{
                //	type: "update",
                //	key: data.IdSeguridad,
                //	data: comprobante
                //}]);

                //limpiarProducto();
                FocoRegistro(data.IdSeguridad);
                $("#ListagridComprobantes").dxDataGrid("instance").refresh();
                $("#ListagridComprobantes").dxDataGrid("instance").focus();

                ComprobantesMaestroIrAConsulta();
                LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
            }, function (response) {
                //$('#txtStrIdProducto').focus();
            });
        }


    }

    function FocoRegistro(registro) {
        setTimeout(function () {
            $("#ListagridComprobantes").dxDataGrid({ focusedRowKey: registro });
        }, 500);
    }
});

//Controlador de gestion de parametros
app.controller('ComprobantesGestionFormularioController', function ComprobantesGestionFormularioController($scope, $rootScope, $location, SrvComboTabla, SrvListaGenerica, SrvComprobantes) {

    var Valores_Defecto = JSON.parse(sessionStorage.getItem("Valores_Defecto"));

    var IdSeguridad;
    var Datos_Resp05;
    var Datos_Porcentaje;
    var Datos_Formulario_Valor;
    var Datos_Formulario_IVA;
    var Datos_Formulario_impuesto1;
    var Datos_Formulario_impuesto2;
    var Datos_Formulario_retfte;
    var Datos_Formulario_Naturaleza;
    var Datos_Formulario_Documento;
    var Datos_Formulario_DocumentoRef;
    var Datos_Formulario_Tercero;
    var Datos_Formulario_Base;
    var Datos_Formulario_Agrupar;
    var opcion_permiso = 2420133;

    $scope.MostrarCamposAdicionales = false;

    var GrupoValidarComprobanteGestionFormulario = "GrupoValidarComprobanteGestionFormulario";
    $("#summary_Comprobante_Formulario").dxValidationSummary(
	{
	    validationGroup: GrupoValidarComprobanteGestionFormulario
	});

    //Valor documento
    CargarListaLookup("/api/DatosFijos/InterfazAdmTrValorNew/", "txtMaestroGestionFormulario_Valor", "", "Descripcion", "Descripcion", opcion_permiso + "05");
    $("#txtMaestroGestionFormulario_Valor").dxLookup({
        label: "Valor",
        placeholder: '',
        valueExpr: 'Descripcion',
        displayExpr: 'Descripcion',
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        itemTemplate: function (datos) {
            try {
                return datos.Descripcion;
            } catch (e) { }
        },
        onValueChanged: function (e) {
            Datos_Formulario_Valor = e.value;

            $('#txtMaestroGestionFormulario_Valor').dxLookup({}).dxValidator({
                validationGroup: GrupoValidarComprobanteGestionFormulario,
                validationRules: [{
                    type: "required",
                    message: "Valor es requerido."
                }]
            });
        },
        onClosed: function (e) {
            var index = $("#txtMaestroGestionFormulario_Valor").dxLookup("instance").option().tabIndex;
            envia_foco_al_siguiente_campo(Number(index));
        }
    }).dxValidator({
        validationGroup: GrupoValidarComprobanteGestionFormulario,
        validationRules: [{
            type: "required",
            message: "Valor es requerido."
        }]
    });

    //Resp05
    $("#txtMaestroGestionFormulario_Resp05").dxTextBox({
        label: "Resp05",
        tabIndex: opcion_permiso + "06",
        onValueChanged: function (data) {
            Datos_Resp05 = data.value;

            $('#txtMaestroGestionFormulario_Resp05').dxTextBox({}).dxValidator({
                validationGroup: GrupoValidarComprobanteGestionFormulario,
                validationRules: [{
                    type: "required",
                    message: "Resp05 es requerido."
                },
                {
                    type: "stringLength",
                    max: 50,
                    min: 0,
                    message: "El Resp05 no puede ser mayor a 50 caracteres."
                }]
            });
        }
    }).dxValidator({
        validationGroup: GrupoValidarComprobanteGestionFormulario,
        validationRules: [
		{
		    type: "required",
		    message: "La Resp05 es requerida."
		},
		{
		    type: "stringLength",
		    max: 50,
		    min: 0,
		    message: "El Resp05 no puede ser mayor a 50 caracteres."
		}]
    });

    //Régimen Tercero
    SrvComboTabla.ObtenerFiltro2({
        Titulo: "Régimen tercero",
        Nombre: 'txtMaestroGestionFormulario_RegimenTercero',
        urlapi: "api/RegimenVentas/Consultar",
        ValidarVacio: true,
        index: opcion_permiso + "07",
        TextoLibre: true,
        LargoCodigo: 4,
        LargoTexto: 8,
        //Grupo_Validacion: "GrupoValidarComprobanteGestionFormulario"
    }).then(function (Datos) {
        $scope.txtMaestroGestionFormulario_RegimenTercero = Datos;
    });

    //Clase
    SrvComboTabla.ObtenerFiltro2({
        Index_Foco: true,
        Titulo: "Clase",
        Nombre: 'txtMaestroGestionFormulario_clase',
        urlapi: "/api/Clases/Consultar?valida_permiso=false",
        ValidarVacio: true,
        TextoLibre: true,
        index: opcion_permiso + "08",
        LargoCodigo: 4,
        LargoTexto: 8,
        EsFiltro: true,
        Nombre_Function: "TeclaEnterComprobanteClase();",
    }).then(function (Datos) {
        $scope.txtMaestroGestionFormulario_clase = Datos;
    });

    $scope.TeclaEnterComprobanteClaseCtrl = function () {
            console.log("1")

        if (MaestrodeComprobantesTipoDocumento == true && Datos_Cabeza == 0) {
            console.log("2")
            envia_foco_al_siguiente_campo(242013308);
        } else {
            console.log("3")
            envia_foco_al_siguiente_campo(242013312);
        }
    }

    //IVA
    CargarListaLookup("/api/TarifasIva/Consultar?valida_permiso=false", "txtMaestroGestionFormulario_iva", "", "Codigo", "Descripcion", opcion_permiso + "09");
    $("#txtMaestroGestionFormulario_iva").dxLookup({
        label: "Iva",
        clearButtonText: 'TODOS',
        placeholder: "TODOS",
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (e) {
            if (e.value == null) {
                Datos_Formulario_IVA = "*";
            } else {
                Datos_Formulario_IVA = e.value;
            }
        },
        onClosed: function (e) {
            var index = $("#txtMaestroGestionFormulario_iva").dxLookup("instance").option().tabIndex;
            envia_foco_al_siguiente_campo(Number(index));
        },
        fieldTemplate: function (datos) {
            try {
                // Mostrar texto Todos si la lista está vacía
                if (datos == null) {
                    $('#txtMaestroGestionFormulario_iva > div.dx-lookup-field-wrapper > div.dx-lookup-field').text('TODOS');
                } else {
                    return datos.Descripcion;
                }
            } catch (e) { }
        },
    });

    //Impuesto1
    CargarListaLookup("/api/TarifasImpto1/Consultar?valida_permiso=false", "txtMaestroGestionFormulario_impuesto1", "", "Codigo", "Descripcion", opcion_permiso + "10");
    $("#txtMaestroGestionFormulario_impuesto1").dxLookup({
        label: "Impuesto 1",
        clearButtonText: 'TODOS',
        placeholder: "TODOS",
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (e) {
            if (e.value == null) {
                Datos_Formulario_impuesto1 = "*";
            } else {
                Datos_Formulario_impuesto1 = e.value;
            }
        },
        onClosed: function (e) {
            var index = $("#txtMaestroGestionFormulario_impuesto1").dxLookup("instance").option().tabIndex;
            envia_foco_al_siguiente_campo(Number(index));
        },
        fieldTemplate: function (datos) {
            try {
                // Mostrar texto Todos si la lista está vacía
                if (datos == null) {
                    $('#txtMaestroGestionFormulario_impuesto1 > div.dx-lookup-field-wrapper > div.dx-lookup-field').text('TODOS');
                } else {
                    return datos.Descripcion;
                }
            } catch (e) { }
        },
    });


    //Impuesto2
    CargarListaLookup("/api/TarifasImpto1/Consultar?valida_permiso=false", "txtMaestroGestionFormulario_impuesto2", "", "Codigo", "Descripcion", opcion_permiso + "11");
    $("#txtMaestroGestionFormulario_impuesto2").dxLookup({
        label: "Impuesto 2",
        clearButtonText: 'TODOS',
        placeholder: "TODOS",
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (e) {
            if (e.value == null) {
                Datos_Formulario_impuesto2 = "*";
            } else {
                Datos_Formulario_impuesto2 = e.value;
            }
        },
        onClosed: function (e) {
            var index = $("#txtMaestroGestionFormulario_impuesto2").dxLookup("instance").option().tabIndex;
            envia_foco_al_siguiente_campo(Number(index));
        },
        fieldTemplate: function (datos) {
            try {
                // Mostrar texto Todos si la lista está vacía
                if (datos == null) {
                    $('#txtMaestroGestionFormulario_impuesto2 > div.dx-lookup-field-wrapper > div.dx-lookup-field').text('TODOS');
                } else {
                    return datos.Descripcion;
                }
            } catch (e) { }
        },
    });

    //RTE FTE
    CargarListaLookup("/api/TarifasRetencion/Consultar?valida_permiso=false", "txtMaestroGestionFormulario_retfte", "", "Codigo", "Descripcion", opcion_permiso + "12");
    $("#txtMaestroGestionFormulario_retfte").dxLookup({
        label: "RTE FTE",
        clearButtonText: 'TODOS',
        placeholder: "TODOS",
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (e) {
            if (e.value == null) {
                Datos_Formulario_retfte = "*";
            } else {
                Datos_Formulario_retfte = e.value;
            }
        },
        onClosed: function (e) {
            var index = $("#txtMaestroGestionFormulario_retfte").dxLookup("instance").option().tabIndex;
            envia_foco_al_siguiente_campo(Number(index));
        },
        fieldTemplate: function (datos) {
            try {
                // Mostrar texto Todos si la lista está vacía
                if (datos == null) {
                    $('#txtMaestroGestionFormulario_retfte > div.dx-lookup-field-wrapper > div.dx-lookup-field').text('TODOS');
                } else {
                    return datos.Descripcion;
                }
            } catch (e) { }
        },
    });

    //Naturaleza
    var datos_naturaleza = [
    {
        Codigo: "0",
        Descripcion: "=",
    }, {
        Codigo: "1",
        Descripcion: "Débito",
    }, {
        Codigo: "2",
        Descripcion: "Crédito",
    }]

    CargarListaLookup("", "txtMaestroGestionFormulario_Naturaleza", "", "Codigo", "Descripcion");
    $("#txtMaestroGestionFormulario_Naturaleza").dxLookup({
        label: "Naturaleza",
        hint: "Naturaleza de la cuenta",
        items: datos_naturaleza,
        valueExpr: 'Codigo',
        displayExpr: 'Descripcion',
        tabIndex: opcion_permiso + "13",
        placeholder: '',
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (e) {
            Datos_Formulario_Naturaleza = e.value;

            $('#txtMaestroGestionFormulario_Naturaleza').dxLookup({}).dxValidator({
                validationGroup: GrupoValidarComprobanteGestionFormulario,
                validationRules: [
                {
                    type: "required",
                    message: "La Naturaleza es requerida."
                }]
            });
        },
        onClosed: function (e) {
            var index = $("#txtMaestroGestionFormulario_Naturaleza").dxLookup("instance").option().tabIndex;
            envia_foco_al_siguiente_campo(Number(index));
        },
    }).dxValidator({
        validationGroup: GrupoValidarComprobanteGestionFormulario,
        validationRules: [
		{
		    type: "required",
		    message: "La Naturaleza es requerida."
		}]
    });

    //Porcentaje
    $("#txtMaestroGestionFormulario_Porcentaje").dxNumberBox({
        label: "Porcentaje",
        tabIndex: opcion_permiso + "14",
        value: 0,
        max: 100,
        min: 0,
        inputAttr: {
            style: "text-align: right;",
        },
        format: {
            type: "percent",
            precision: ptro_gen_porcentaje_decimales,
        },
        onValueChanged: function (data) {
            Datos_Porcentaje = data.value;

            $('#txtMaestroGestionFormulario_Porcentaje').dxNumberBox({}).dxValidator({
                validationGroup: GrupoValidarComprobanteGestionFormulario,
                validationRules: [{
                    type: "required",
                    message: "El Porcentaje es requerido."
                }, {
                    type: "stringLength",
                    max: 10,
                    min: 0,
                    message: "El Porcentaje no puede ser mayor a 10 caracteres."
                }]
            });
        },
    }).dxValidator({
        validationGroup: GrupoValidarComprobanteGestionFormulario,
        validationRules: [{
            type: "required",
            message: "El Porcentaje es requerido."
        }, {
            type: "stringLength",
            max: 10,
            min: 0,
            message: "El Porcentaje no puede ser mayor a 10 caracteres."
        }]
    });

    //Cuenta
    SrvComboTabla.ObtenerFiltro2({
        Titulo: "Cuenta",
        Nombre: 'txtMaestroGestionFormulario_Cuenta',
        urlapi: '/api/PlanContable/Consultar?cuenta_movimiento=true&valida_permiso=false',
        ValidarVacio: true,
        TextoLibre: true,
        index: opcion_permiso + "15",
        LargoCodigo: 4,
        LargoTexto: 8,
        Nombre_Function: "TeclaEnterComprobanteCuenta();",
        //Grupo_Validacion: "GrupoValidarComprobanteGestionFormulario"
    }).then(function (Datos) {
        $scope.txtMaestroGestionFormulario_Cuenta = Datos;
    });

    //Tecla enter de la cuenta
    $scope.TeclaEnterComprobanteCuentaCtrl = function () {

        if (ModoContableEmpresa == "2") {
            SugerirCuentaEquivalente();
            setTimeout(function (e) { $("#txtMaestroGestionFormulario_CuentaEQ").focus(); }, 500);
        } else {
            setTimeout(function (e) { $("#txtMaestroGestionFormulario_Cuenta").focus(); }, 500);
        }
    }

    //Valida la cuenta equivalente y si es una cuenta de movimiento
    function SugerirCuentaEquivalente() {
        if (txt_hgi_txtMaestroGestionFormulario_Cuenta != "") {
            var total = Datos_hgi_txtMaestroGestionFormulario_Cuenta.length;
            var CuentaExiste = false;
            for (i = 0; i < total; i++) {
                if (Datos_hgi_txtMaestroGestionFormulario_Cuenta[i].Codigo == txt_hgi_txtMaestroGestionFormulario_Cuenta) {

                    if (Datos_hgi_txtMaestroGestionFormulario_Cuenta[i].CuentaMovimiento) {
                        //Si la cuenta equivalente, no tiene valor, entonces sugiere, de lo contrario, no coloca nada
                        if (txt_hgi_txtMaestroGestionFormulario_CuentaEQ == "") {
                            Set_txtMaestroGestionFormulario_CuentaEQ(Datos_hgi_txtMaestroGestionFormulario_Cuenta[i].CuentaEQ);
                        }
                        CuentaExiste = true;
                    } else {
                        DevExpress.ui.notify("Cuenta no existe o no es de nivel de detalle", 'error', 3000);
                        Set_txtMaestroGestionFormulario_Cuenta("");
                    }
                    break;
                }

            }

            if (CuentaExiste == false) {
                Set_txtMaestroGestionFormulario_Cuenta("");
                DevExpress.ui.notify("Cuenta no existe o no es de nivel de detalle", 'error', 3000);
                return false;
            }
            return true;
        }
    }

    //Cuenta EQ
    SrvComboTabla.ObtenerFiltro2({
        Titulo: "Cuenta Equivalente",
        Nombre: 'txtMaestroGestionFormulario_CuentaEQ',
        urlapi: '/api/PlanContable/ConsultarCuentaEquivalente?cuenta_movimiento=true&valida_permiso=false',
        ValidarVacio: true,
        TextoLibre: true,
        index: opcion_permiso + "16",
        LargoCodigo: 4,
        LargoTexto: 8,
        Nombre_Function: "TeclaEnterComprobanteCuentaEQ();",
        //Grupo_Validacion: "GrupoValidarComprobanteGestionFormulario"
    }).then(function (Datos) {
        $scope.txtMaestroGestionFormulario_CuentaEQ = Datos;
    });


    //Tecla enter de la cuenta EQ
    $scope.TeclaEnterComprobanteCuentaEQCtrl = function () {
        ValidarCuentaMovimientoEQ();
    }

    //Valida cuenta de movimiento
    function ValidarCuentaMovimientoEQ() {
        if (txt_hgi_txtMaestroGestionFormulario_CuentaEQ != "") {
            var total = Datos_hgi_txtMaestroGestionFormulario_CuentaEQ.length;
            var CuentaExiste = false;
            for (i = 0; i < total; i++) {
                if (Datos_hgi_txtMaestroGestionFormulario_CuentaEQ[i].Codigo == txt_hgi_txtMaestroGestionFormulario_CuentaEQ) {

                    if (Datos_hgi_txtMaestroGestionFormulario_CuentaEQ[i].CuentaMovimiento) {
                        CuentaExiste = true;
                    } else {
                        DevExpress.ui.notify("Cuenta no existe o no es de nivel de detalle", 'error', 3000);
                        Set_txtMaestroGestionFormulario_CuentaEQ("");
                    }
                    break;
                }
            }
            if (CuentaExiste == false) {
                Set_txtMaestroGestionFormulario_CuentaEQ("");
                DevExpress.ui.notify("Cuenta no existe o no es de nivel de detalle", 'error', 3000);
                return false;
            }
            return true;
        }
    }

    //Documento
    CargarListaLookup("/api/DatosFijos/InterfazDocumento", "txtMaestroGestionFormulario_Documento", "", "Codigo", "Descripcion", opcion_permiso + "17");
    $("#txtMaestroGestionFormulario_Documento").dxLookup({
        label: "Documento",
        placeholder: '',
        valueExpr: 'Codigo',
        displayExpr: 'Codigo',
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        itemTemplate: function (datos) {
            try {
                return datos.Codigo;
            } catch (e) { }
        },
        onValueChanged: function (e) {
            Datos_Formulario_Documento = e.value;

            $('#txtMaestroGestionFormulario_Documento').dxLookup({}).dxValidator({
                validationGroup: GrupoValidarComprobanteGestionFormulario,
                validationRules: [
                {
                    type: "required",
                    message: "Documento es requerido."
                }]
            });
        },
        onClosed: function (e) {
            var index = $("#txtMaestroGestionFormulario_Documento").dxLookup("instance").option().tabIndex;
            envia_foco_al_siguiente_campo(Number(index));
        },
    }).dxValidator({
        validationGroup: GrupoValidarComprobanteGestionFormulario,
        validationRules: [
		{
		    type: "required",
		    message: "Documento es requerido."
		}]
    });

    //Documento Referencia
    CargarListaLookup("/api/DatosFijos/InterfazDocumento", "txtMaestroGestionFormulario_DocRef", "", "Codigo", "Descripcion", opcion_permiso + "18");
    $("#txtMaestroGestionFormulario_DocRef").dxLookup({
        label: "Documento Referencia",
        valueExpr: 'Codigo',
        displayExpr: 'Codigo',
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        itemTemplate: function (datos) {
            try {
                return datos.Codigo;
            } catch (e) { }
        },
        onValueChanged: function (e) {
            Datos_Formulario_DocumentoRef = e.value;

            $('#txtMaestroGestionFormulario_DocRef').dxLookup({}).dxValidator({
                validationGroup: GrupoValidarComprobanteGestionFormulario,
                validationRules: [
                {
                    type: "required",
                    message: "Documento Referencia es requerido."
                }]
            });
        },
        onClosed: function (e) {
            var index = $("#txtMaestroGestionFormulario_DocRef").dxLookup("instance").option().tabIndex;
            envia_foco_al_siguiente_campo(Number(index));
        },
    }).dxValidator({
        validationGroup: GrupoValidarComprobanteGestionFormulario,
        validationRules: [
		{
		    type: "required",
		    message: "Documento Referencia es requerido."
		}]
    });

    //Tercero
    CargarListaLookupC("/api/DatosFijos/InterfazAdmTerceroNew", "txtMaestroGestionFormulario_Tercero", "", "Descripcion", "Descripcion", opcion_permiso + "19");
    $("#txtMaestroGestionFormulario_Tercero").dxLookup({
        label: "Tercero",
        valueExpr: 'Descripcion',
        displayExpr: 'Descripcion',
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        itemTemplate: function (datos) {
            try {
                return datos.Descripcion;
            } catch (e) { }
        },
        onValueChanged: function (e) {
            Datos_Formulario_Tercero = e.value;

            $('#txtMaestroGestionFormulario_Tercero').dxLookup({}).dxValidator({
                validationGroup: GrupoValidarComprobanteGestionFormulario,
                validationRules: [
                {
                    type: "required",
                    message: "Tercero es requerido."
                }]
            });
        },
        onClosed: function (e) {
            var index = $("#txtMaestroGestionFormulario_Tercero").dxLookup("instance").option().tabIndex;
            envia_foco_al_siguiente_campo(Number(index));
        },
    }).dxValidator({
        validationGroup: GrupoValidarComprobanteGestionFormulario,
        validationRules: [
		{
		    type: "required",
		    message: "Tercero es requerido."
		}]
    });


    //Base
    CargarListaLookupC("/api/DatosFijos/InterfazBaseNew", "txtMaestroGestionFormulario_Base", "", "Descripcion", "Descripcion", opcion_permiso + "20");
    $("#txtMaestroGestionFormulario_Base").dxLookup({
        label: "Base",
        valueExpr: 'Descripcion',
        displayExpr: 'Descripcion',
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onClosed: function (e) {
            var index = $("#txtMaestroGestionFormulario_Base").dxLookup("instance").option().tabIndex;
            envia_foco_al_siguiente_campo(Number(index));
        },
        itemTemplate: function (datos) {
            try {
                return datos.Descripcion;
            } catch (e) { }
        },
        onValueChanged: function (e) {
            Datos_Formulario_Base = e.value;
        },
    });

    //Detalle
    SrvComboTabla.ObtenerFiltro2({
        Titulo: "Detalle",
        Nombre: 'txtMaestroGestionFormulario_Detalle',
        urlapi: '/api/DatosFijos/InterfazDetalle',
        ValidarVacio: true,
        index: opcion_permiso + "21",
        TextoLibre: true,
        LargoCodigo: 4,
        LargoTexto: 8,
        //Nombre_Function: "TeclaEnterComprobanteTransacciones();",
        //Grupo_Validacion: "GrupoValidarComprobanteGestionFormulario"
    }).then(function (Datos) {
        $scope.txtMaestroGestionFormulario_Detalle = Datos;
    });

    //Agrupar
    CargarListaLookupC("/api/DatosFijos/InterfazAgruparNew", "txtMaestroGestionFormulario_Agrupar", "", "Descripcion", "Descripcion", opcion_permiso + "22");
    $("#txtMaestroGestionFormulario_Agrupar").dxLookup({
        label: "Agrupar",
        valueExpr: 'Descripcion',
        displayExpr: 'Descripcion',
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        itemTemplate: function (datos) {
            try {
                return datos.Descripcion;
            } catch (e) { }
        },
        onClosed: function (e) {
            var index = $("#txtMaestroGestionFormulario_Agrupar").dxLookup("instance").option().tabIndex;
            envia_foco_al_siguiente_campo(Number(index));
        },
        onValueChanged: function (e) {
            Datos_Formulario_Agrupar = e.value;

            $('#txtMaestroGestionFormulario_Agrupar').dxLookup({}).dxValidator({
                validationGroup: GrupoValidarComprobanteGestionFormulario,
                validationRules: [
                {
                    type: "required",
                    message: "Agrupar es requerido."
                }]
            });
        },
    }).dxValidator({
        validationGroup: GrupoValidarComprobanteGestionFormulario,
        validationRules: [
		{
		    type: "required",
		    message: "Agrupar es requerido."
		}]
    });

    /*BOTONES FORMULARIO*/
    $("#BtnGuardarComprobanteFormulario").dxButton({
        tabIndex: opcion_permiso + "23",
        icon: 'save',
        text: "Guardar",
        type: "default",
        validationGroup: GrupoValidarComprobanteGestionFormulario,
        onClick: function (e) {

            $('#txtMaestroGestionFormulario_Valor').dxLookup({}).dxValidator({
                validationGroup: GrupoValidarComprobanteGestionFormulario,
                validationRules: [{
                    type: "required",
                    message: "Valor es requerido."
                }]
            });

            $('#txtMaestroGestionFormulario_Resp05').dxTextBox({}).dxValidator({
                validationGroup: GrupoValidarComprobanteGestionFormulario,
                validationRules: [{
                    type: "required",
                    message: "Resp05 es requerido."
                },
                {
                    type: "stringLength",
                    max: 50,
                    min: 0,
                    message: "El Resp05 no puede ser mayor a 50 caracteres."
                }]
            });

            $('#txtMaestroGestionFormulario_Naturaleza').dxLookup({}).dxValidator({
                validationGroup: GrupoValidarComprobanteGestionFormulario,
                validationRules: [
                {
                    type: "required",
                    message: "La Naturaleza es requerida."
                }]
            });

            $('#txtMaestroGestionFormulario_Porcentaje').dxNumberBox({}).dxValidator({
                validationGroup: GrupoValidarComprobanteGestionFormulario,
                validationRules: [{
                    type: "required",
                    message: "El Porcentaje es requerido."
                }, {
                    type: "stringLength",
                    max: 10,
                    min: 0,
                    message: "El Porcentaje no puede ser mayor a 10 caracteres."
                }]
            });

            $('#txtMaestroGestionFormulario_Documento').dxLookup({}).dxValidator({
                validationGroup: GrupoValidarComprobanteGestionFormulario,
                validationRules: [
                {
                    type: "required",
                    message: "Documento es requerido."
                }]
            });

            $('#txtMaestroGestionFormulario_DocRef').dxLookup({}).dxValidator({
                validationGroup: GrupoValidarComprobanteGestionFormulario,
                validationRules: [
                {
                    type: "required",
                    message: "Documento Referencia es requerido."
                }]
            });

            $('#txtMaestroGestionFormulario_Tercero').dxLookup({}).dxValidator({
                validationGroup: GrupoValidarComprobanteGestionFormulario,
                validationRules: [
                {
                    type: "required",
                    message: "Tercero es requerido."
                }]
            });

            $('#txtMaestroGestionFormulario_Agrupar').dxLookup({}).dxValidator({
                validationGroup: GrupoValidarComprobanteGestionFormulario,
                validationRules: [
                {
                    type: "required",
                    message: "Agrupar es requerido."
                }]
            });

            var result = e.validationGroup.validate();
            if (result.isValid) {
                GuardarParametrosContabilidadAdm();
            }
        }
    });

    $("#BtnCancelarComprobanteFormulario").dxButton({
        tabIndex: opcion_permiso + "24",
        icon: "close",
        text: "Cerrar",
        type: "normal",
        onClick: function (e) {
            ComprobantesMaestroIrAGestion();
        }
    });

    //llenar el formulario detalle de parametrizacion
    $rootScope.LLenarDetalleComprobantes = function (data) {

        var Des_RegimenTercero = Datos_hgi_txtMaestroGestionFormulario_RegimenTercero;
        var Existe_RegimenTercero = Des_RegimenTercero.find(function (item) {
            return item.Codigo == data.IntRegimenTercero;
        });

        var Des_Clase = Datos_hgi_txtMaestroGestionFormulario_clase;
        var Existe_Clase = Des_Clase.find(function (item) {
            return item.Codigo == data.StrLinea;
        });

        if (data.IntCabeza == 0 && MaestrodeComprobantesTipoDocumento == true) {
            $("#MaestroComprobantesCamposAdicionales_izq").show();
            $("#MaestroComprobantesCamposAdicionales_der").show();
        } else {
            $("#MaestroComprobantesCamposAdicionales_izq").hide();
            $("#MaestroComprobantesCamposAdicionales_der").hide();
        }

        Proceso = "Editar";
        IdSeguridad = data.IdSeguridad;
        $("#txtMaestroGestionFormulario_Valor").dxLookup({ value: data.IntValor });
        $("#txtMaestroGestionFormulario_Resp05").dxTextBox({ value: data.IntResp05 });

        Set_txtMaestroGestionFormulario_RegimenTercero(data.IntRegimenTercero);
        $('#txt_filtro_txtMaestroGestionFormulario_RegimenTercero').val(data.IntRegimenTercero);
        if (Existe_RegimenTercero) {
            $("#txt_Descripcion_txtMaestroGestionFormulario_RegimenTercero").val(Existe_RegimenTercero.Descripcion);
        } else {
            $("#txt_Descripcion_txtMaestroGestionFormulario_RegimenTercero").val(data.IntRegimenTercero);
        }

        $("#txtMaestroGestionFormulario_iva").dxLookup({ value: data.StrIva });
        $("#txtMaestroGestionFormulario_impuesto1").dxLookup({ value: data.StrImpuesto1 });
        $("#txtMaestroGestionFormulario_impuesto2").dxLookup({ value: data.StrImpuesto2 });
        $("#txtMaestroGestionFormulario_retfte").dxLookup({ value: data.StrIRetFte });
        $("#txtMaestroGestionFormulario_Naturaleza").dxLookup({ value: data.StrNaturaleza.toString() });

        // Clase Texto Libre
        Set_txtMaestroGestionFormulario_clase(data.StrLinea);
        $("#txt_filtro_txtMaestroGestionFormulario_clase").val(data.StrLinea);
        if (Existe_Clase) {
            $("#txt_Descripcion_txtMaestroGestionFormulario_clase").val(Existe_Clase.Descripcion);
        } else {
            $("#txt_Descripcion_txtMaestroGestionFormulario_clase").val(data.StrLinea);
        }
        txt_hgi_txtMaestroGestionFormulario_clase = data.StrLinea;

        //Cuenta Texto Libre
        var valor_cuenta = (ModoContableUsuario == 1) ? data.StrCuentaNIIF : data.StrCuentaPCGA;
        Set_txtMaestroGestionFormulario_Cuenta(valor_cuenta);
        $("#txt_filtro_txtMaestroGestionFormulario_Cuenta").val(valor_cuenta);
        $("#txt_Descripcion_txtMaestroGestionFormulario_Cuenta").val(valor_cuenta);
        txt_hgi_txtMaestroGestionFormulario_Cuenta = valor_cuenta;

        //Cuenta Equivalente Texto libre
        var valor_cuenta_eq = (ModoContableUsuario == 1) ? data.StrCuentaPCGA : data.StrCuentaNIIF;
        Set_txtMaestroGestionFormulario_CuentaEQ(valor_cuenta_eq);
        $("#txt_filtro_txtMaestroGestionFormulario_CuentaEQ").val(valor_cuenta_eq);
        $("#txt_Descripcion_txtMaestroGestionFormulario_CuentaEQ").val(valor_cuenta_eq);
        txt_hgi_txtMaestroGestionFormulario_CuentaEQ = valor_cuenta_eq;

        $("#txtMaestroGestionFormulario_Porcentaje").dxNumberBox({ value: data.IntPorcentaje });
        $("#txtMaestroGestionFormulario_Documento").dxLookup({ value: data.StrDocumento });
        $("#txtMaestroGestionFormulario_DocRef").dxLookup({ value: data.StrDocRef });
        $("#txtMaestroGestionFormulario_Tercero").dxLookup({ value: data.StrNit });
        $("#txtMaestroGestionFormulario_Base").dxLookup({ value: data.IntBase });
        $("#txtMaestroGestionFormulario_Agrupar").dxLookup({ value: data.StrAgrupar });

        //Detalle Texto Libre
        Set_txtMaestroGestionFormulario_Detalle(data.StrDetalle);
        $("#txt_filtro_txtMaestroGestionFormulario_Detalle").val(data.StrDetalle);
        $("#txt_Descripcion_txtMaestroGestionFormulario_Detalle").val(data.StrDetalle);
        txt_hgi_txtMaestroGestionFormulario_Detalle = data.StrDetalle;

        setTimeout(function (e) {
            $("#txtMaestroGestionFormulario_Valor").focus();
        }, 500);
    }

    //Limpiar el formulario detalle de parametrizacion
    $rootScope.LimpiarDetalleComprobantes = function () {

        if (MaestrodeComprobantesTipoDocumento == true && Datos_Cabeza == 0) {
            $("#MaestroComprobantesCamposAdicionales_izq").show();
            $("#MaestroComprobantesCamposAdicionales_der").show();

        } else {
            $("#MaestroComprobantesCamposAdicionales_izq").hide();
            $("#MaestroComprobantesCamposAdicionales_der").hide();
        }
        Proceso = "";
        IdSeguridad = "";
        $("#txtMaestroGestionFormulario_Valor").dxLookup({ value: "" }).dxValidator({ validationRules: [] });
        $("#txtMaestroGestionFormulario_Resp05").dxTextBox({ value: "" }).dxValidator({ validationRules: [] });

        Set_txtMaestroGestionFormulario_RegimenTercero("");
        $("#txt_filtro_txtMaestroGestionFormulario_RegimenTercero").val("");
        $("#txt_Descripcion_txtMaestroGestionFormulario_RegimenTercero").val("");

        $("#txtMaestroGestionFormulario_iva").dxLookup({ value: null });
        $("#txtMaestroGestionFormulario_impuesto1").dxLookup({ value: null });
        $("#txtMaestroGestionFormulario_impuesto2").dxLookup({ value: null });
        $("#txtMaestroGestionFormulario_retfte").dxLookup({ value: null });

        Set_txtMaestroGestionFormulario_clase("");
        $("#txt_filtro_txtMaestroGestionFormulario_clase").val("");
        $("#txt_Descripcion_txtMaestroGestionFormulario_clase").val("");

        $("#txtMaestroGestionFormulario_Naturaleza").dxLookup({ value: "" }).dxValidator({ validationRules: [] });
        $("#txtMaestroGestionFormulario_Porcentaje").dxNumberBox({ value: "" }).dxValidator({ validationRules: [] });

        Set_txtMaestroGestionFormulario_Cuenta("");
        $("#txt_Descripcion_txtMaestroGestionFormulario_Cuenta").val("");
        $("#txt_filtro_txtMaestroGestionFormulario_Cuenta").val("");

        Set_txtMaestroGestionFormulario_CuentaEQ("");
        $("#txt_Descripcion_txtMaestroGestionFormulario_CuentaEQ").val("");
        $("#txt_filtro_txtMaestroGestionFormulario_CuentaEQ").val("");

        $("#txtMaestroGestionFormulario_Documento").dxLookup({ value: "" }).dxValidator({ validationRules: [] });
        $("#txtMaestroGestionFormulario_DocRef").dxLookup({ value: "" }).dxValidator({ validationRules: [] });
        $("#txtMaestroGestionFormulario_Tercero").dxLookup({ value: "" }).dxValidator({ validationRules: [] });
        $("#txtMaestroGestionFormulario_Base").dxLookup({ value: "" });
        $("#txtMaestroGestionFormulario_Agrupar").dxLookup({ value: "" }).dxValidator({ validationRules: [] });
        Set_txtMaestroGestionFormulario_Detalle("");
        $("#txt_Descripcion_txtMaestroGestionFormulario_Detalle").val("");
        $("#txt_filtro_txtMaestroGestionFormulario_Detalle").val("");
    }

    //Agregar nuevo parametro de contabilidad
    $rootScope.NuevoDetalleComprobantes = function (cabeza) {
        Datos_Cabeza = cabeza;
        $rootScope.LimpiarDetalleComprobantes();
        setTimeout(function (e) {
            $("#txt_filtro_txtMaestroGestionFormulario_Valor").focus();
        }, 500);
        Proceso = "Nuevo";
    }

    //Guardar ParametrosContabilidadAdm
    function GuardarParametrosContabilidadAdm() {

        if (Valores_Defecto.IntModoGral != 2) {
            txt_hgi_txtMaestroGestionFormulario_CuentaEQ = "0";
        }

        //Nuevo
        if (Proceso == "Nuevo") {
            var ObjParametrosContabilidadAdm = ({
                IntTransaccion: Datos_Transaccion,
                IntCabeza: Datos_Cabeza,
                IntBase: Datos_Formulario_Base,
                IntPorcentaje: Datos_Porcentaje,
                IntRegimenTercero: txt_hgi_txtMaestroGestionFormulario_RegimenTercero,
                StrIva: Datos_Formulario_IVA ? Datos_Formulario_IVA : "*",
                StrImpuesto1: Datos_Formulario_impuesto1 ? Datos_Formulario_impuesto1 : "*",
                StrImpuesto2: Datos_Formulario_impuesto2 ? Datos_Formulario_impuesto2 : "*",
                StrIRetFte: Datos_Formulario_retfte ? Datos_Formulario_retfte : "*",
                StrLinea: txt_hgi_txtMaestroGestionFormulario_clase,
                IntResp05: Datos_Resp05,
                IntValor: Datos_Formulario_Valor,
                StrAgrupar: Datos_Formulario_Agrupar,
                StrCuentaNIIF: (ModoContableUsuario == 1) ? txt_hgi_txtMaestroGestionFormulario_Cuenta : txt_hgi_txtMaestroGestionFormulario_CuentaEQ,
                StrCuentaPCGA: (ModoContableUsuario == 0) ? txt_hgi_txtMaestroGestionFormulario_Cuenta : txt_hgi_txtMaestroGestionFormulario_CuentaEQ,
                StrDetalle: txt_hgi_txtMaestroGestionFormulario_Detalle,
                StrDocRef: Datos_Formulario_DocumentoRef,
                StrDocumento: Datos_Formulario_Documento,
                StrNaturaleza: Datos_Formulario_Naturaleza,
                StrNit: Datos_Formulario_Tercero
            });


            SrvComprobantes.GuardarParametrosContabilidadAdm(ObjParametrosContabilidadAdm).then(function (data) {

                var ParametrosContabilidadAdmActualizado = {
					IdSeguridad: data.IdSeguridad,
					IntId: data.IntId,
					IntBase: data.IntBase,
					IntPorcentaje: data.IntPorcentaje,
					IntRegimenTercero: data.IntRegimenTercero,
					StrIva: data.StrIva,
					StrImpuesto1: data.StrImpuesto1,
					StrImpuesto2: data.StrImpuesto2,
					StrIRetFte: data.StrIRetFte,
					IntResp05: data.IntResp05,
					IntValor: data.IntValor,
					StrAgrupar: data.StrAgrupar,
					StrCuentaNIIF: data.StrCuentaNIIF,
					StrCuentaPCGA: data.StrCuentaPCGA,
					StrDetalle: data.StrDetalle,
					StrDocRef: data.StrDocRef,
					StrDocumento: data.StrDocumento,
					StrNaturaleza: data.StrNaturaleza,
					StrNit: data.StrNit,
					StrLinea: data.StrLinea,
					IntCabeza: data.IntCabeza
				}

                if (data.IntCabeza == 1) {
                    AlmacenComprobantesGestionEncabezado.push([{
                        type: "insert",
                        data: ParametrosContabilidadAdmActualizado
                    }]);

                    TeclaEnterComprobanteTransacciones();
                    $("#gridParametrosComprobantesEncabezado").dxDataGrid("instance").refresh();
                    $("#gridParametrosComprobantesEncabezado").dxDataGrid("instance").focus();
                    FocoRegistro(data.IdSeguridad);
                }
                if (data.IntCabeza == 0) {
                    AlmacenComprobantesGestionDetalle.push([{
                        type: "insert",
                        data: ParametrosContabilidadAdmActualizado
                    }]);
                    TeclaEnterComprobanteTransacciones();
                    $("#gridParametrosComprobantesDetalle").dxDataGrid("instance").refresh();
                    $("#gridParametrosComprobantesDetalle").dxDataGrid("instance").focus();
                    FocoRegistroDetalle(data.IdSeguridad);
                }

                ComprobantesMaestroIrAGestion();
                LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
                $rootScope.LimpiarDetalleComprobantes();
            }, function (response) {
                $('#txtStrIdProducto').focus();
            });
        }
        //Editar
        if (Proceso == "Editar") {

            if (Valores_Defecto.IntModoGral != 2) {
                txt_hgi_txtMaestroGestionFormulario_CuentaEQ = "0";
            }

            var ObjParametrosContabilidadAdm = ({
                IdSeguridad: IdSeguridad,
                IntId: Datos_IntId,
                IntBase: Datos_Formulario_Base,
                IntPorcentaje: Datos_Porcentaje,
                IntRegimenTercero: txt_hgi_txtMaestroGestionFormulario_RegimenTercero,
                StrIva: Datos_Formulario_IVA ? Datos_Formulario_IVA : "*",
                StrImpuesto1: Datos_Formulario_impuesto1 ? Datos_Formulario_impuesto1 : "*",
                StrImpuesto2: Datos_Formulario_impuesto2 ? Datos_Formulario_impuesto2 : "*",
                StrIRetFte: Datos_Formulario_retfte ? Datos_Formulario_retfte : "*",
                StrLinea: txt_hgi_txtMaestroGestionFormulario_clase,
                IntResp05: Datos_Resp05,
                IntValor: Datos_Formulario_Valor,
                StrAgrupar: Datos_Formulario_Agrupar,
                StrCuentaNIIF: (ModoContableUsuario == 1) ? txt_hgi_txtMaestroGestionFormulario_Cuenta : txt_hgi_txtMaestroGestionFormulario_CuentaEQ,
                StrCuentaPCGA: (ModoContableUsuario == 0) ? txt_hgi_txtMaestroGestionFormulario_Cuenta : txt_hgi_txtMaestroGestionFormulario_CuentaEQ,
                StrDetalle: txt_hgi_txtMaestroGestionFormulario_Detalle,
                StrDocRef: Datos_Formulario_DocumentoRef,
                StrDocumento: Datos_Formulario_Documento,
                StrNaturaleza: Datos_Formulario_Naturaleza,
                StrNit: Datos_Formulario_Tercero
            });

            SrvComprobantes.EditarParametrosContabilidadAdm(ObjParametrosContabilidadAdm).then(function (data) {

                var ParametrosContabilidadAdmActualizado = {
					IdSeguridad: data.IdSeguridad,
					IntId: data.IntId,
					IntBase: data.IntBase,
					IntPorcentaje: data.IntPorcentaje,
					IntRegimenTercero: data.IntRegimenTercero,
					StrIva: data.StrIva,
					StrImpuesto1: data.StrImpuesto1,
					StrImpuesto2: data.StrImpuesto2,
					StrIRetFte: data.StrIRetFte,
					IntResp05: data.IntResp05,
					IntValor: data.IntValor,
					StrAgrupar: data.StrAgrupar,
					StrCuentaNIIF: data.StrCuentaNIIF,
					StrCuentaPCGA: data.StrCuentaPCGA,
					StrDetalle: data.StrDetalle,
					StrDocRef: data.StrDocRef,
					StrDocumento: data.StrDocumento,
					StrNaturaleza: data.StrNaturaleza,
					StrNit: data.StrNit,
					IntCabeza: data.IntCabeza,
					StrLinea: data.StrLinea
				}

                if (data.IntCabeza == 1) {
                    AlmacenComprobantesGestionEncabezado.push([{
                        type: "update",
                        key: data.IdSeguridad,
                        data: ParametrosContabilidadAdmActualizado
                    }]);
                    TeclaEnterComprobanteTransacciones();
                    $("#gridParametrosComprobantesEncabezado").dxDataGrid("instance").refresh();
                    $("#gridParametrosComprobantesEncabezado").dxDataGrid("instance").focus();
                    FocoRegistro(data.IdSeguridad);
                }

                if (data.IntCabeza == 0) {
                    AlmacenComprobantesGestionDetalle.push([{
                        type: "update",
                        key: data.IdSeguridad,
                        data: ParametrosContabilidadAdmActualizado
                    }]);
                    TeclaEnterComprobanteTransacciones();
                    $("#gridParametrosComprobantesDetalle").dxDataGrid("instance").refresh();
                    $("#gridParametrosComprobantesDetalle").dxDataGrid("instance").focus();
                    FocoRegistroDetalle(data.IdSeguridad);
                }

                ComprobantesMaestroIrAGestion();

                LoadSwalBasic('success', 'Notificación', 'Registro actualizado correctamente.', 'btn btn-success', 'Aceptar');
                $rootScope.LimpiarDetalleComprobantes();
            }, function (response) {
                $('#txtStrIdProducto').focus();
            });
        }

    }

    function FocoRegistro(registro) {
        setTimeout(function () {
            $("#gridParametrosComprobantesEncabezado").dxDataGrid({ focusedRowKey: registro });
        }, 500);
    }

    function FocoRegistroDetalle(registro) {
        setTimeout(function () {
            $("#gridParametrosComprobantesDetalle").dxDataGrid({ focusedRowKey: registro });
        }, 500);
    }

});

////Gestionar consulta y edición
function ComprobantesMaestroIrAConsulta() {
    $("#ListagridComprobantes").dxDataGrid("instance").refresh();
    $("#PnlMaestroGridComprobantes").show();
    $("#PnlMaestroGestionComprobantes").hide();
    $("#PnlMaestroGestionComprobantesFormulario").hide();
}

function ComprobantesMaestroIrAGestion() {
    $("#PnlMaestroGestionComprobantesFormulario").hide();
    $("#PnlMaestroGridComprobantes").hide();
    $("#PnlMaestroGestionComprobantes").show();
    setTimeout(function (e) {
        $("#txtMaestroComprobante_Codigo").focus();
    }, 1000);
}

function ComprobantesMaestroIrAGestionFormulario() {
    $("#PnlMaestroGridComprobantes").hide();
    $("#PnlMaestroGestionComprobantes").hide();
    $("#PnlMaestroGestionComprobantesFormulario").show();
    var index = $("#txtMaestroGestionFormulario_Valor").dxLookup("instance").option().tabIndex;
    envia_foco_al_siguiente_campo(Number(index) - 1);
}

////Tecla Enter Comprobante
function TeclaEnterComprobanteTransacciones() {
    angular.element('#ComprobantesGestionController').scope().TeclaEnterComprobanteTransaccionesCtrl(Datos_Transaccion);
}

function TeclaEnterComprobanteClase() {
    angular.element('#ComprobantesGestionFormularioController').scope().TeclaEnterComprobanteClaseCtrl();
}

function TeclaEnterComprobanteCuenta() {
    angular.element('#ComprobantesGestionFormularioController').scope().TeclaEnterComprobanteCuentaCtrl();
}

function TeclaEnterComprobanteCuentaEQ() {
    angular.element('#ComprobantesGestionFormularioController').scope().TeclaEnterComprobanteCuentaEQCtrl();
}



