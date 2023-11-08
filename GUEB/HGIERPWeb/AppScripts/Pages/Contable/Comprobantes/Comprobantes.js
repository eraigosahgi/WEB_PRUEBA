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
				    width: "auto",
				    cellTemplate: function (container, options) {


				        //var linkPDF = (options.data.facturae.StrRutaPDF != null && options.data.facturae.StrRutaPDF != "") ? '<a style="margin-top:-15px; margin-left:10px; display: inline-block;"   href="' + options.data.facturae.StrRutaPDF + '" target="_blank"; class="icon-file-pdf" title="ver PDF"></a>' : ""
				        var linkPDF;

				        if (Imprimir) {
				            linkPDF = '<a style="margin-top:-15px; margin-left:10px; display: inline-block; cursor:pointer;" title="Imprimir" class="icon-file-pdf" title="ver PDF"></a>';
				        }

				        try {
				            Editar = (Editar == true || Editar == "visibility") ? "visibility" : "hidden";
				        } catch (e) { }


				        try {
				            Eliminar = (Eliminar == true || Eliminar == "visibility") ? "visibility" : "hidden";
				        } catch (e) { }


				        $("<div>")
							.append(
								$("<a style=' display: inline-block;  margin-right:10px; visibility:" + Editar + " '  title='Editar' class='dx-link dx-link-edit dx-icon-edit' ></a>&nbsp;&nbsp; ").dxButton({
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
								$("<a style=' display: inline-block; visibility:" + Eliminar + "' class='dx-link dx-link-delete dx-icon-trash'></a>&nbsp;&nbsp;").dxButton({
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
				    visible: false
				},
				//StrIdComprobante
				{
				    width: "10%",
				    caption: "Comprobante",
				    dataField: "StrIdComprobante",
				    dataType: "string",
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
    opcion_permiso = 20133;
    var Proceso;
    var IdSeguridad;

    var GrupoValidarComprobanteGestion = "GrupoValidarComprobanteGestion";

    // Código
    $("#txtMaestroComprobante_Codigo").dxTextBox({
        tabIndex: opcion_permiso + 999,
        name: "controltxtMaestroComprobante_Codigo",
        accessKey: "IntIdComprobante",
        inputAttr: {
            id: "txtMaestroComprobante_Codigo_Cursor",
        },
        onValueChanged: function (data) {
            Datos_Codigo = data.value;
        },
        onFocusOut: function (data) {
            if (ProcesoComprobante == "Nuevo") {
                MaestroExiste(AlmacenComprobantesGestionEncabezadoGeneral, "StrIdComprobante", "StrDescripcion", data.component._changedValue);

            }
        }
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
        tabIndex: opcion_permiso + 1000,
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
        tabIndex: opcion_permiso + 1001,
        text: '',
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
    SrvListaGenerica.ObtenerFiltro({
        Titulo: "Transacción",
        Nombre: 'Comprobante_Transaccion',
        urlapi: '/api/Transacciones/ConsultarMestroNew',
        ValidarVacio: true,
        index: opcion_permiso + 1002,
        LargoCodigo: 3,
        LargoTexto: 9,
        Campo_Codigo: "IntIdTransaccion",
        Campo_Descripcion: "StrDescripcion",
        Nombre_Function: "TeclaEnterComprobanteTransacciones();",
    }).then(function (Datos) {
        $scope.Documento_Transaccion = Datos;
    });

    /*BOTONES FORMULARIO*/
    $("#BtnGuardarComprobante").dxButton({
        tabIndex: 1043,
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
        tabIndex: 1044,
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

    datos_naturaleza = [
	{
	    TEXTO: "Crédito",
	    ID: "2",
	}, {
	    TEXTO: "=",
	    ID: "0",
	}, {
	    TEXTO: "Débito",
	    ID: "1",
	}]

    //Detalle Encabezado
    function ConsultarComprobantesDetalle(data) {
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
            showRowLines: true,
            showColumnLines: true,
            showBorders: true,
            scrolling: {
                mode: "virtual"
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
				    visible: true,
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
                    cellTemplate: function (container, options) {

                        //var linkPDF = (options.data.facturae.StrRutaPDF != null && options.data.facturae.StrRutaPDF != "") ? '<a style="margin-top:-15px; margin-left:10px; display: inline-block;"   href="' + options.data.facturae.StrRutaPDF + '" target="_blank"; class="icon-file-pdf" title="ver PDF"></a>' : ""
                        var linkPDF;

                        Editar = true;
                        Eliminar = true;

                        try {
                            Editar = (Editar == true || Editar == "visibility") ? "visibility" : "hidden";
                        } catch (e) { }


                        try {
                            Eliminar = (Eliminar == true || Eliminar == "visibility") ? "visibility" : "hidden";
                        } catch (e) { }

                        $("<div>")
						    .append(
							    $("<a style=' display: inline-block;  margin-right:10px; visibility:" + Editar + " '  title='Editar' class='dx-link dx-link-edit dx-icon-edit' ></a>&nbsp;&nbsp; ").dxButton({
							        onClick: function () {
							            $rootScope.LLenarDetalleComprobantes(options.data);
							            ComprobantesMaestroIrAGestionFormulario();
							        }
							    }).removeClass("dx-button dx-button-normal dx-widget")
					    ).append(
							    $("<a style=' display: inline-block; visibility:" + Eliminar + "' class='dx-link dx-link-delete dx-icon-trash'></a>&nbsp;&nbsp;").dxButton({
							        onClick: function () {

							            //LoadSwalConfirm('error', 'Proceso', '¿Desea eliminar el Registro: ' + options.data.Comprobante + ' Número: ' + options.data.IntDocumento + " ?", 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.EliminarParametroContable, options.data.IdSeguridad);
							            LoadSwalConfirm('error', 'Proceso', '¿Desea eliminar el Registro ?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.EliminarParametroContable, options.data.IdSeguridad);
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
			        width: "0%",
			        caption: "",
			        dataField: "IdSeguridad",
			        visible: true,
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
			            displayExpr: "TEXTO",
			            valueExpr: "ID"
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
        $rootScope.EliminarParametroContable = function (IdSeguridad) {
            SrvComprobantes.EliminarParametrosContabilidadAdm(IdSeguridad).then(function (data) {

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
            showRowLines: true,
            showColumnLines: true,
            showBorders: true,
            scrolling: {
                mode: "virtual"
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
				    visible: true,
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
                    cellTemplate: function (container, options) {

                        //var linkPDF = (options.data.facturae.StrRutaPDF != null && options.data.facturae.StrRutaPDF != "") ? '<a style="margin-top:-15px; margin-left:10px; display: inline-block;"   href="' + options.data.facturae.StrRutaPDF + '" target="_blank"; class="icon-file-pdf" title="ver PDF"></a>' : ""
                        var linkPDF;

                        Editar = true;
                        Eliminar = true;

                        try {
                            Editar = (Editar == true || Editar == "visibility") ? "visibility" : "hidden";
                        } catch (e) { }

                        try {
                            Eliminar = (Eliminar == true || Eliminar == "visibility") ? "visibility" : "hidden";
                        } catch (e) { }

                        $("<div>")
						    .append(
							    $("<a style=' display: inline-block;  margin-right:10px; visibility:" + Editar + " '  title='Editar' class='dx-link dx-link-edit dx-icon-edit' ></a>&nbsp;&nbsp; ").dxButton({
							        onClick: function () {
							            $rootScope.LLenarDetalleComprobantes(options.data);
							            ComprobantesMaestroIrAGestionFormulario();
							        }
							    }).removeClass("dx-button dx-button-normal dx-widget")
					    )
					    .append(
							    $("<a style=' display: inline-block; visibility:" + Eliminar + "' class='dx-link dx-link-delete dx-icon-trash'></a>&nbsp;&nbsp;").dxButton({
							        onClick: function () {

							            //LoadSwalConfirm('error', 'Proceso', '¿Desea eliminar el Registro: ' + options.data.Comprobante + ' Número: ' + options.data.IntDocumento + " ?", 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.EliminarParametroContable, options.data.IdSeguridad);
							            LoadSwalConfirm('error', 'Proceso', '¿Desea eliminar el Registro ?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.EliminarParametroContable, options.data.IdSeguridad);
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
			        visible: true,
			        allowColumnResizing: false,
			        cellTemplate: function (container, options) {
			            $('<hidden>')
						    .append($('<hidden  id="txtIdSeguridad_' + consecutivoMaestroComprobante + '">' + options.data.IdSeguridad + '</hidden>'))
						    .appendTo(container);
			        },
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
			            displayExpr: "TEXTO",
			            valueExpr: "ID"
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
        $rootScope.EliminarParametroContable = function (IdSeguridad) {
            SrvComprobantes.EliminarParametrosContabilidadAdm(IdSeguridad).then(function (data) {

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
    ConsultarComprobante = function (data) {
        ProcesoComprobante = "Editar";
        IdSeguridad = data.idSeguridad;
        $("#txtMaestroComprobante_Codigo").dxTextBox({ value: data.StrIdComprobante });
        $("#txtMaestroComprobante_Descripcion").dxTextBox({ value: data.StrDescripcion })
        $("#txtMaestroComprobante_ControlConsecutivo").dxCheckBox({ value: data.IntManConsecutivo });
        Set_Comprobante_Transaccion(data.transaccion);
    }

    //Limpiar Comprobante
    LimpiarComprobante = function (data) {
        ProcesoComprobante = "";
        IdSeguridad = "";
        $("#txtMaestroComprobante_Codigo").dxTextBox({ value: "" });
        $("#txtMaestroComprobante_Descripcion").dxTextBox({ value: "" })
        $("#txtMaestroComprobante_ControlConsecutivo").dxCheckBox({ value: false });
        Set_Comprobante_Transaccion("");
        consecutivoMaestroComprobante = 0;
        $("#gridParametrosComprobantesEncabezado").dxDataGrid({ dataSource: "", visible: false });
        $("#gridParametrosComprobantesDetalle").dxDataGrid({ dataSource: "", visible: false });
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

            SrvComprobantes.Guardar(txt_hgi_Comprobante_Transaccion, comprobante).then(function (data) {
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

            SrvComprobantes.Editar(txt_hgi_Comprobante_Transaccion, comprobante).then(function (data) {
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

    var IdSeguridad;
    var Datos_Resp05;
    var Datos_Porcentaje;
    var Datos_IntId;
    var Datos_Cabeza;
    $scope.MostrarCamposAdicionales = false;

    var GrupoValidarComprobanteGestionFormulario = "GrupoValidarComprobanteGestionFormulario";
    $("#summary_Comprobante_Formulario").dxValidationSummary(
	{
	    validationGroup: GrupoValidarComprobanteGestionFormulario
	});

    //Valor documento
    SrvListaGenerica.ObtenerFiltro({
        Titulo: "Valor",
        Nombre: 'txtMaestroGestionFormulario_Valor',
        urlapi: '/api/DatosFijos/InterfazAdmTrValorNew',
        ValidarVacio: true,
        index: opcion_permiso + 3000,
        LargoCodigo: 4,
        LargoTexto: 8,
        Campo_Codigo: "Descripcion",
        Campo_Descripcion: "Descripcion",
        //Nombre_Function: "TeclaEnterComprobanteTransacciones();",
        Grupo_Validacion: "GrupoValidarComprobanteGestionFormulario"
    }).then(function (Datos) {
        $scope.txtMaestroGestionFormulario_Valor = Datos;
    });

    //Resp05
    $("#txtMaestroGestionFormulario_Resp05").dxTextBox({
        tabIndex: opcion_permiso + 3001,
        name: "controltxtMaestroComprobante_Codigo",
        accessKey: "IntIdComprobante",
        inputAttr: {
            id: "txtMaestroComprobante_Codigo_Cursor",
        },
        onValueChanged: function (data) {
            Datos_Resp05 = data.value;
        }
    }).dxValidator({
        validationGroup: GrupoValidarComprobanteGestionFormulario,
        validationRules: [
		//{
		//	type: "required",
		//	message: "La Resp05 es requerida."
		//},
		{
		    type: "stringLength",
		    max: 50,
		    min: 0,
		    message: "El Resp05 no puede ser mayor a 50 caracteres."
		}]
    });

    //Régimen Tercero
    SrvComboTabla.ObtenerFiltro({
        Titulo: "Régimen tercero",
        Nombre: 'txtMaestroGestionFormulario_RegimenTercero',
        urlapi: "api/RegimenVentas/Consultar",
        ValidarVacio: true,
        index: opcion_permiso + 3002,
        TextoLibre: true,
        LargoCodigo: 4,
        LargoTexto: 8,
        Nombre_Function: "TeclaEnterComprobanteRegimenTercero();",
        //Grupo_Validacion: "GrupoValidarComprobanteGestionFormulario"
    }).then(function (Datos) {
        $scope.txtMaestroGestionFormulario_RegimenTercero = Datos;
    });

    $scope.TeclaEnterComprobanteRegimenTerceroCtrl = function (transaccion) {
        if (MaestrodeComprobantesTipoDocumento == true && Datos_Cabeza == 0) {
            setTimeout(function (e) { $("#txt_filtro_txtMaestroGestionFormulario_iva").focus(); }, 500);
        } else {
            setTimeout(function (e) { $("#txt_filtro_txtMaestroGestionFormulario_Naturaleza").focus(); }, 500);
        }
    }

    //IVA
    SrvComboTabla.ObtenerFiltro({
        Titulo: "Iva",
        Nombre: 'txtMaestroGestionFormulario_iva',
        urlapi: "/api/TarifasIva/Consultar?valida_permiso=false",
        ValidarVacio: true,
        index: opcion_permiso + 3003,
        LargoCodigo: 4,
        LargoTexto: 8,
        EsFiltro: true
        //Nombre_Function: "TeclaEnterComprobanteTransacciones();",
        //Grupo_Validacion: "GrupoValidarComprobanteGestionFormulario"
    }).then(function (Datos) {
        $scope.txtMaestroGestionFormulario_iva = Datos;
    });

    //Impuesto1
    SrvComboTabla.ObtenerFiltro({
        Titulo: "Impuesto 1",
        Nombre: 'txtMaestroGestionFormulario_impuesto1',
        urlapi: "/api/TarifasImpto1/Consultar?valida_permiso=false",
        ValidarVacio: true,
        index: opcion_permiso + 3004,
        LargoCodigo: 4,
        LargoTexto: 8,
        EsFiltro: true
        //Nombre_Function: "TeclaEnterComprobanteTransacciones();",
        //Grupo_Validacion: "GrupoValidarComprobanteGestionFormulario"
    }).then(function (Datos) {
        $scope.txtMaestroGestionFormulario_impuesto1 = Datos;
    });

    //Impuesto2
    SrvComboTabla.ObtenerFiltro({
        Titulo: "Impuesto 2",
        Nombre: 'txtMaestroGestionFormulario_impuesto2',
        urlapi: "/api/TarifasImpto1/Consultar?valida_permiso=false",
        ValidarVacio: true,
        index: opcion_permiso + 3005,
        LargoCodigo: 4,
        LargoTexto: 8,
        EsFiltro: true
        //Nombre_Function: "TeclaEnterComprobanteTransacciones();",
        //Grupo_Validacion: "GrupoValidarComprobanteGestionFormulario"
    }).then(function (Datos) {
        $scope.txtMaestroGestionFormulario_impuesto2 = Datos;
    });

    //RTE FTE
    SrvComboTabla.ObtenerFiltro({
        Titulo: "Ret Fte",
        Nombre: 'txtMaestroGestionFormulario_retfte',
        urlapi: "/api/TarifasRetencion/Consultar?valida_permiso=false",
        ValidarVacio: true,
        index: opcion_permiso + 3006,
        LargoCodigo: 4,
        LargoTexto: 8,
        EsFiltro: true
        //Nombre_Function: "TeclaEnterComprobanteTransacciones();",
        //Grupo_Validacion: "GrupoValidarComprobanteGestionFormulario"
    }).then(function (Datos) {
        $scope.txtMaestroGestionFormulario_retfte = Datos;
    });

    //Clase
    SrvComboTabla.ObtenerFiltro({
        Titulo: "Clase",
        Nombre: 'txtMaestroGestionFormulario_clase',
        urlapi: "/api/Clases/Consultar?valida_permiso=false",
        ValidarVacio: true,
        TextoLibre: true,
        index: opcion_permiso + 3007,
        LargoCodigo: 4,
        LargoTexto: 8,
        EsFiltro: true
    }).then(function (Datos) {
        $scope.txtMaestroGestionFormulario_clase = Datos;
    });

    //Naturaleza
    SrvComboTabla.ObtenerFiltro({
        Titulo: "Naturaleza",
        Nombre: 'txtMaestroGestionFormulario_Naturaleza',
        urlapi: '/api/DatosFijos/Naturaleza',
        ValidarVacio: true,
        index: opcion_permiso + 3008,
        LargoCodigo: 4,
        LargoTexto: 8,
        //Nombre_Function: "TeclaEnterComprobanteTransacciones();",
        Grupo_Validacion: "GrupoValidarComprobanteGestionFormulario"
    }).then(function (Datos) {
        $scope.txtMaestroGestionFormulario_Naturaleza = Datos;
    });

    //Porcentaje
    $("#txtMaestroGestionFormulario_Porcentaje").dxNumberBox({
        tabIndex: opcion_permiso + 3009,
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
        },
        onKeyDown: function (data) {
            if (data.event.key == "Enter") {

            }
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
    SrvComboTabla.ObtenerFiltro({
        Titulo: "Cuenta",
        Nombre: 'txtMaestroGestionFormulario_Cuenta',
        urlapi: '/api/PlanContable/Consultar?cuenta_movimiento=true&valida_permiso=false',
        ValidarVacio: true,
        TextoLibre: true,
        index: opcion_permiso + 3010,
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
            setTimeout(function (e) { $("#txt_filtro_txtMaestroGestionFormulario_CuentaEQ").focus(); }, 500);
        } else {
            setTimeout(function (e) { $("#txt_filtro_txtMaestroGestionFormulario_Documento").focus(); }, 500);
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
    SrvComboTabla.ObtenerFiltro({
        Titulo: "Cuenta Equivalente",
        Nombre: 'txtMaestroGestionFormulario_CuentaEQ',
        urlapi: '/api/PlanContable/ConsultarCuentaEquivalente?cuenta_movimiento=true&valida_permiso=false',
        ValidarVacio: true,
        TextoLibre: true,
        index: opcion_permiso + 3011,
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
    SrvComboTabla.ObtenerFiltro({
        Titulo: "Documento",
        Nombre: 'txtMaestroGestionFormulario_Documento',
        urlapi: '/api/DatosFijos/InterfazDocumento',
        ValidarVacio: true,
        index: opcion_permiso + 3012,
        LargoCodigo: 4,
        LargoTexto: 8,
        //Nombre_Function: "TeclaEnterComprobanteTransacciones();",
        Grupo_Validacion: "GrupoValidarComprobanteGestionFormulario"
    }).then(function (Datos) {
        $scope.txtMaestroGestionFormulario_Documento = Datos;
    });

    //Documento Referencia
    SrvListaGenerica.ObtenerFiltro({
        Titulo: "Documento Referencia",
        Nombre: 'txtMaestroGestionFormulario_DocRef',
        urlapi: '/api/DatosFijos/InterfazDocumentoNew',
        ValidarVacio: true,
        index: opcion_permiso + 3013,
        LargoCodigo: 4,
        LargoTexto: 8,
        Campo_Codigo: "Descripcion",
        Campo_Descripcion: "Descripcion",
        //Nombre_Function: "TeclaEnterComprobanteTransacciones();",
        Grupo_Validacion: "GrupoValidarComprobanteGestionFormulario"
    }).then(function (Datos) {
        $scope.txtMaestroGestionFormulario_DocRef = Datos;
    });

    //Tercero
    SrvListaGenerica.ObtenerFiltro({
        Titulo: "Tercero",
        Nombre: 'txtMaestroGestionFormulario_Tercero',
        urlapi: '/api/DatosFijos/InterfazAdmTerceroNew',
        ValidarVacio: true,
        index: opcion_permiso + 3014,
        LargoCodigo: 4,
        LargoTexto: 8,
        Campo_Codigo: "Descripcion",
        Campo_Descripcion: "Descripcion",
        //Nombre_Function: "TeclaEnterComprobanteTransacciones();",
        Grupo_Validacion: "GrupoValidarComprobanteGestionFormulario"
    }).then(function (Datos) {
        $scope.txtMaestroGestionFormulario_Tercero = Datos;
    });

    //Base
    SrvListaGenerica.ObtenerFiltro({
        Titulo: "Base",
        Nombre: 'txtMaestroGestionFormulario_Base',
        urlapi: '/api/DatosFijos/InterfazBaseNew',
        ValidarVacio: true,
        index: opcion_permiso + 3015,
        LargoCodigo: 4,
        LargoTexto: 8,
        Campo_Codigo: "Descripcion",
        Campo_Descripcion: "Descripcion",
        //Nombre_Function: "TeclaEnterComprobanteTransacciones();",
        //Grupo_Validacion: "GrupoValidarComprobanteGestionFormulario"
    }).then(function (Datos) {
        $scope.txtMaestroGestionFormulario_Base = Datos;
    });

    //Detalle
    SrvComboTabla.ObtenerFiltro({
        Titulo: "Detalle",
        Nombre: 'txtMaestroGestionFormulario_Detalle',
        urlapi: '/api/DatosFijos/InterfazDetalle',
        ValidarVacio: true,
        index: opcion_permiso + 3016,
        TextoLibre: true,
        LargoCodigo: 4,
        LargoTexto: 8,
        //Nombre_Function: "TeclaEnterComprobanteTransacciones();",
        //Grupo_Validacion: "GrupoValidarComprobanteGestionFormulario"
    }).then(function (Datos) {
        $scope.txtMaestroGestionFormulario_Detalle = Datos;
    });

    //Agrupar
    SrvListaGenerica.ObtenerFiltro({
        Titulo: "Agrupar por",
        Nombre: 'txtMaestroGestionFormulario_Agrupar',
        urlapi: '/api/DatosFijos/InterfazAgruparNew',
        ValidarVacio: true,
        index: opcion_permiso + 3017,
        LargoCodigo: 4,
        LargoTexto: 8,
        Campo_Codigo: "Descripcion",
        Campo_Descripcion: "Descripcion",
        //Nombre_Function: "TeclaEnterComprobanteTransacciones();",
        Grupo_Validacion: "GrupoValidarComprobanteGestionFormulario"
    }).then(function (Datos) {
        $scope.txtMaestroGestionFormulario_Agrupar = Datos;
    });

    /*BOTONES FORMULARIO*/
    $("#BtnGuardarComprobanteFormulario").dxButton({
        tabIndex: opcion_permiso + 3018,
        icon: 'save',
        text: "Guardar",
        type: "default",
        validationGroup: GrupoValidarComprobanteGestionFormulario,
        onClick: function (e) {
            var result = e.validationGroup.validate();
            if (result.isValid) {
                GuardarParametrosContabilidadAdm();
            }
        }
    });

    $("#BtnCancelarComprobanteFormulario").dxButton({
        tabIndex: opcion_permiso + 3019,
        icon: "close",
        text: "Cerrar",
        type: "normal",
        onClick: function (e) {
            ComprobantesMaestroIrAGestion();
        }
    });

    //llenar el formulario detalle de parametrizacion
    $rootScope.LLenarDetalleComprobantes = function (data) {
        if (data.IntCabeza == 0 && MaestrodeComprobantesTipoDocumento == true) {
            $("#MaestroComprobantesCamposAdicionales").show();
        } else {
            $("#MaestroComprobantesCamposAdicionales").hide();
        }
        Proceso = "Editar";
        IdSeguridad = data.IdSeguridad;
        Set_txtMaestroGestionFormulario_Valor(data.IntValor);
        $("#txtMaestroGestionFormulario_Resp05").dxTextBox({ value: data.IntResp05 });

        Set_txtMaestroGestionFormulario_RegimenTercero(data.IntRegimenTercero);

        setTimeout(function (e) {
            Set_txtMaestroGestionFormulario_RegimenTercero(data.IntRegimenTercero);
            $('#txt_filtro_txtMaestroGestionFormulario_RegimenTercero').val(data.IntRegimenTercero);
        }, 500);

        Set_txtMaestroGestionFormulario_iva(data.StrIva);
        Set_txtMaestroGestionFormulario_impuesto1(data.StrImpuesto1);
        Set_txtMaestroGestionFormulario_impuesto2(data.StrImpuesto2);
        Set_txtMaestroGestionFormulario_retfte(data.StrIRetFte);


        //**************** Clase Texto Libre
        Set_txtMaestroGestionFormulario_clase(data.StrLinea);
        $("#txt_filtro_txtMaestroGestionFormulario_clase").val(data.StrLinea);
        $("#txt_Descripcion_txtMaestroGestionFormulario_clase").val(data.StrLinea);
        txt_hgi_txtMaestroGestionFormulario_clase = data.StrLinea;
        //****************

        Set_txtMaestroGestionFormulario_Naturaleza(data.StrNaturaleza.toString());
        $("#txtMaestroGestionFormulario_Porcentaje").dxNumberBox({ value: data.IntPorcentaje });
        Set_txtMaestroGestionFormulario_CuentaEQ((ModoContableUsuario == 0) ? data.StrCuentaNIIF : data.StrCuentaPCGA);

        //**************** Cuenta Texto Libre
        var valor_cuenta = (ModoContableUsuario == 1) ? data.StrCuentaNIIF : data.StrCuentaPCGA;
        Set_txtMaestroGestionFormulario_Cuenta(valor_cuenta);
        $("#txt_filtro_txtMaestroGestionFormulario_Cuenta").val(valor_cuenta);
        $("#txt_Descripcion_txtMaestroGestionFormulario_Cuenta").val(valor_cuenta);
        txt_hgi_txtMaestroGestionFormulario_Cuenta = valor_cuenta;


        //Cuenta Equivalente
        var valor_cuenta_eq = (ModoContableUsuario == 1) ? data.StrCuentaPCGA : data.StrCuentaNIIF;
        Set_txtMaestroGestionFormulario_CuentaEQ(valor_cuenta_eq);
        $("#txt_filtro_txtMaestroGestionFormulario_CuentaEQ").val(valor_cuenta_eq);
        $("#txt_Descripcion_txtMaestroGestionFormulario_CuentaEQ").val(valor_cuenta_eq);
        txt_hgi_txtMaestroGestionFormulario_CuentaEQ = valor_cuenta_eq;

        //****************

        Set_txtMaestroGestionFormulario_Documento(data.StrDocumento);
        Set_txtMaestroGestionFormulario_DocRef(data.StrDocRef);
        Set_txtMaestroGestionFormulario_Tercero(data.StrNit);
        Set_txtMaestroGestionFormulario_Base(data.IntBase);

        Set_txtMaestroGestionFormulario_Detalle(data.StrDetalle);
        $("#txt_filtro_txtMaestroGestionFormulario_Detalle").val(data.StrDetalle);
        $("#txt_Descripcion_txtMaestroGestionFormulario_Detalle").val(data.StrDetalle);
        txt_hgi_txtMaestroGestionFormulario_Detalle = data.StrDetalle;



        Set_txtMaestroGestionFormulario_Agrupar(data.StrAgrupar);


        setTimeout(function (e) {
            $("#txt_filtro_txtMaestroGestionFormulario_Valor").focus();
        }, 500);
    }

    //Limpiar el formulario detalle de parametrizacion
    $rootScope.LimpiarDetalleComprobantes = function () {
        if (MaestrodeComprobantesTipoDocumento == true && Datos_Cabeza == 0) {
            $("#MaestroComprobantesCamposAdicionales").show();
        } else {
            $("#MaestroComprobantesCamposAdicionales").hide();
        }
        Proceso = "";
        IdSeguridad = "";
        Set_txtMaestroGestionFormulario_Valor("");
        $("#txtMaestroGestionFormulario_Resp05").dxTextBox({ value: "" });
        Set_txtMaestroGestionFormulario_RegimenTercero("");
        $("#txt_filtro_txtMaestroGestionFormulario_RegimenTercero").val("");
        Set_txtMaestroGestionFormulario_iva("");
        Set_txtMaestroGestionFormulario_impuesto1("");
        try {
            Set_txtMaestroGestionFormulario_impuesto2("");
        } catch (e) {

        }
        Set_txtMaestroGestionFormulario_retfte("");
        Set_txtMaestroGestionFormulario_clase("");
        $("#txt_filtro_txtMaestroGestionFormulario_clase").val("");
        $("#txt_Descripcion_txtMaestroGestionFormulario_clase").val("");
        Set_txtMaestroGestionFormulario_Naturaleza("");
        $("#txtMaestroGestionFormulario_Porcentaje").dxNumberBox({ value: "" });
        Set_txtMaestroGestionFormulario_Cuenta("");
        Set_txtMaestroGestionFormulario_CuentaEQ("");
        Set_txtMaestroGestionFormulario_Documento("");
        Set_txtMaestroGestionFormulario_DocRef("");
        Set_txtMaestroGestionFormulario_Tercero("");
        Set_txtMaestroGestionFormulario_Base("");
        Set_txtMaestroGestionFormulario_Detalle("");
        Set_txtMaestroGestionFormulario_Agrupar("");

        $("#txt_Descripcion_txtMaestroGestionFormulario_Cuenta").val("");
        $("#txt_filtro_txtMaestroGestionFormulario_Cuenta").val("");


        $("#txt_Descripcion_txtMaestroGestionFormulario_Detalle").val("");
        $("#txt_filtro_txtMaestroGestionFormulario_Detalle").val("");
        //****************	
        $("#txt_Descripcion_txtMaestroGestionFormulario_CuentaEQ").val("");
        $("#txt_filtro_txtMaestroGestionFormulario_CuentaEQ").val("");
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
        //Nuevo
        if (Proceso == "Nuevo") {
            var ObjParametrosContabilidadAdm = ({
                IntTransaccion: txt_hgi_Comprobante_Transaccion,
                IntCabeza: Datos_Cabeza,
                IntBase: txt_hgi_txtMaestroGestionFormulario_Base,
                IntPorcentaje: Datos_Porcentaje,
                IntRegimenTercero: txt_hgi_txtMaestroGestionFormulario_RegimenTercero,
                StrIva: txt_hgi_txtMaestroGestionFormulario_iva,
                StrImpuesto1: txt_hgi_txtMaestroGestionFormulario_impuesto1,
                StrImpuesto2: txt_hgi_txtMaestroGestionFormulario_impuesto2,
                StrIRetFte: txt_hgi_txtMaestroGestionFormulario_retfte,
                StrLinea: txt_hgi_txtMaestroGestionFormulario_clase,
                IntResp05: Datos_Resp05,
                IntValor: txt_hgi_txtMaestroGestionFormulario_Valor,
                StrAgrupar: txt_hgi_txtMaestroGestionFormulario_Agrupar,
                StrCuentaNIIF: (ModoContableUsuario == 1) ? txt_hgi_txtMaestroGestionFormulario_Cuenta : txt_hgi_txtMaestroGestionFormulario_CuentaEQ,
                StrCuentaPCGA: (ModoContableUsuario == 0) ? txt_hgi_txtMaestroGestionFormulario_Cuenta : txt_hgi_txtMaestroGestionFormulario_CuentaEQ,
                StrDetalle: txt_hgi_txtMaestroGestionFormulario_Detalle,
                StrDocRef: txt_hgi_txtMaestroGestionFormulario_DocRef,
                StrDocumento: txt_hgi_txtMaestroGestionFormulario_Documento,
                StrNaturaleza: txt_hgi_txtMaestroGestionFormulario_Naturaleza,
                StrNit: txt_hgi_txtMaestroGestionFormulario_Tercero
            });

            SrvComprobantes.GuardarParametrosContabilidadAdm(ObjParametrosContabilidadAdm).then(function (data) {

                var ParametrosContabilidadAdmActualizado =
								{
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

                    $("#gridParametrosComprobantesEncabezado").dxDataGrid("instance").refresh();
                    $("#gridParametrosComprobantesEncabezado").dxDataGrid("instance").focus();
                    FocoRegistro(data.IdSeguridad);
                }
                if (data.IntCabeza == 0) {
                    AlmacenComprobantesGestionDetalle.push([{
                        type: "insert",
                        data: ParametrosContabilidadAdmActualizado
                    }]);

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

            var ObjParametrosContabilidadAdm = ({
                IdSeguridad: IdSeguridad,
                IntId: Datos_IntId,
                IntBase: txt_hgi_txtMaestroGestionFormulario_Base,
                IntPorcentaje: Datos_Porcentaje,
                IntRegimenTercero: txt_hgi_txtMaestroGestionFormulario_RegimenTercero,
                StrIva: txt_hgi_txtMaestroGestionFormulario_iva,
                StrImpuesto1: txt_hgi_txtMaestroGestionFormulario_impuesto1,
                StrImpuesto2: txt_hgi_txtMaestroGestionFormulario_impuesto2,
                StrIRetFte: txt_hgi_txtMaestroGestionFormulario_retfte,
                StrLinea: txt_hgi_txtMaestroGestionFormulario_clase,
                IntResp05: Datos_Resp05,
                IntValor: txt_hgi_txtMaestroGestionFormulario_Valor,
                StrAgrupar: txt_hgi_txtMaestroGestionFormulario_Agrupar,
                StrCuentaNIIF: (ModoContableUsuario == 1) ? txt_hgi_txtMaestroGestionFormulario_Cuenta : txt_hgi_txtMaestroGestionFormulario_CuentaEQ,
                StrCuentaPCGA: (ModoContableUsuario == 0) ? txt_hgi_txtMaestroGestionFormulario_Cuenta : txt_hgi_txtMaestroGestionFormulario_CuentaEQ,
                StrDetalle: txt_hgi_txtMaestroGestionFormulario_Detalle,
                StrDocRef: txt_hgi_txtMaestroGestionFormulario_DocRef,
                StrDocumento: txt_hgi_txtMaestroGestionFormulario_Documento,
                StrNaturaleza: txt_hgi_txtMaestroGestionFormulario_Naturaleza,
                StrNit: txt_hgi_txtMaestroGestionFormulario_Tercero
            });

            SrvComprobantes.EditarParametrosContabilidadAdm(ObjParametrosContabilidadAdm).then(function (data) {

                var ParametrosContabilidadAdmActualizado =
								{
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
        $("#txtMaestroComprobante_Codigo_Cursor").focus();
    }, 1000
	);
}

function ComprobantesMaestroIrAGestionFormulario() {
    $("#PnlMaestroGridComprobantes").hide();
    $("#PnlMaestroGestionComprobantes").hide();
    $("#PnlMaestroGestionComprobantesFormulario").show();
    $("#txt_filtro_txtMaestroGestionFormulario_Valor").focus();
}

////Tecla Enter Comprobante
function TeclaEnterComprobanteTransacciones() {
    angular.element('#ComprobantesGestionController').scope().TeclaEnterComprobanteTransaccionesCtrl(txt_hgi_Comprobante_Transaccion);
}

function TeclaEnterComprobanteRegimenTercero() {
    angular.element('#ComprobantesGestionFormularioController').scope().TeclaEnterComprobanteRegimenTerceroCtrl(txt_hgi_txtMaestroGestionFormulario_RegimenTercero);
}

function TeclaEnterComprobanteCuenta() {
    angular.element('#ComprobantesGestionFormularioController').scope().TeclaEnterComprobanteCuentaCtrl();
}

function TeclaEnterComprobanteCuentaEQ() {
    angular.element('#ComprobantesGestionFormularioController').scope().TeclaEnterComprobanteCuentaEQCtrl();
}



