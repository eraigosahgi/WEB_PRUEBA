
//Controlador de consulta de documentos
app.controller('DocumentosNominaElectronicaConsultaController', function DocumentosNominaElectronicaConsultaController($scope, $rootScope, $location, SrvComboTabla, SrvListaGenerica, SrvDocumentos, SrvDocumentosNominaElectronica, SrvPSConfiguraciones, SrvTransacciones) {

    var permitir_enviar = true;

    SrvDocumentosNominaElectronica.MensajedeInconsistencia().then(function (Documentos) {

    }, function (d) {
        //Si existen inconsistencias, entonces bloqueo todo envio a la DIAN
        permitir_enviar = false;
    });

    var txt_hgi_Documentos_Electronicos_Ambiente;
    var txt_hgi_Documentos_Electronicos_TipoAjuste;
    var txtDocumento_Electronico_RutaFE = "";
    var fecha_inicio = new Date().toDateString();
    var fecha_fin = new Date().toDateString();
    var list_doc_idSeguridad = [];
    var list_doc_consulta = [];
    var list_guid_estado = [];

    var now = new Date().toDateString();

    function cargarMensaje(data) {
        abrirModal("modal_Documentos_Electronico_Mensaje");
        $("#lbl_documento_electronico_IdSeguridad").text(data.IdSeguridad);
        $("#lbl_documento_electronico_NumeroDocumento").text(data.Documento);
        $("#lbl_documento_electronico_Adquiriente").text(data.Nombre);
        $("#lbl_documento_electronico_mensajeFE").text(data.Mensaje);
    }

    // Ambiente
    CargarListaLookupC("/api/DatosFijos/ConsultarFacturacionElectronicaNew", "Documentos_Electronicos_Ambiente", "", "Codigo", "Descripcion", 0);
    $("#Documentos_Electronicos_Ambiente").dxLookup({
        label: "Ambiente",
        tabIndex: 0,
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (e) {
            txt_hgi_Documentos_Electronicos_Ambiente = e.value;
            $scope.TeclaEnterDocumentoNominaElectronicaAmbientesCtrl(txt_hgi_Documentos_Electronicos_Ambiente)
        },
    });

    // Datos lista
    const tiposAjuste = [
        { Codigo: "0", Descripcion: "Ninguno" },
        { Codigo: "1", Descripcion: "Reemplazar" },
        { Codigo: "2", Descripcion: "Eliminar" }
    ];

    // Tipo de ajuste
    CargarListaLookup("", "Documentos_Electronicos_TipoAjuste", "", "Codigo", "Descripcion", 0);
    $("#Documentos_Electronicos_TipoAjuste").dxLookup({
        dataSource: new DevExpress.data.DataSource({
            store: tiposAjuste,
            key: 'Codigo',
        }),
        displayExpr: 'Descripcion',
        label: "Tipo de Ajuste",
        tabIndex: 0,
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (e) {
            txt_hgi_Documentos_Electronicos_TipoAjuste = e.value;
            $scope.TeclaEnterDocumentoNominaElectronicaTipoAjusteCtrl(txt_hgi_Documentos_Electronicos_TipoAjuste)
        },
    });

    // IdSetDian
    $("#Documentos_NominaElectronica_IdSetDian").dxTextBox({
        label: "IdSetDian",
        value: "",
        tabIndex: 1,
        visible: false,
        accessKey: "Documentos_NominaElectronica_IdSetDian",
        inputAttr: {
            style: "text-align:right;",
            id: "Documentos_NominaElectronica_IdSetDian_Cursor"
        }
    });

    // Botón Cargar
    $scope.ButtonOptionsConsultar = {
        text: 'Cargar',
        type: 'default',
        icon: "search",
        onClick: function (e) {
            if (permitir_enviar) {

                // Validar ambiente
                if (txt_hgi_Documentos_Electronicos_Ambiente != null && txt_hgi_Documentos_Electronicos_Ambiente != "") {
                    ObtenerPorAmbiente(txt_hgi_Documentos_Electronicos_Ambiente);
                }
            } else {
                DevExpress.ui.notify("Favor revisar y realizar las correcciones de los conceptos antes indicados y después de esto retomar el proceso nuevamente", 'error', 3000);
            }
        }
    };

    // Botón Enviar
    $("#BtnEnvioDianEnvios").dxButton({
        tabIndex: 23101112,
        icon: 'fieldchooser',
        text: "Enviar",
        type: "success",
        disabled: true,
        onClick: function (e) {
            EnviarDian(list_doc_idSeguridad, 0, true);
        }
    });

    // 
    $scope.TeclaEnterDocumentoNominaElectronicaAmbientesCtrl = function (codigo_Ambiente) {

        if (codigo_Ambiente == 2) { //Habilitacion
            $("#Documentos_NominaElectronica_IdSetDian").dxTextBox({ visible: true });
            setTimeout(function () {
                $('#Documentos_NominaElectronica_IdSetDian_Cursor').focus();
            }, 500);

            $("#Documentos_NominaElectronica_IdSetDian").dxTextBox({ value: "" });
        } else {
            $("#Documentos_NominaElectronica_IdSetDian").dxTextBox({ visible: false });
        }

    };

    $scope.TeclaEnterDocumentoNominaElectronicaTipoAjusteCtrl = function (tipo_ajuste) {

        if (permitir_enviar) {
            if (tipo_ajuste == 0) {
                $("#ListagridDocumentosNominaElectronicaEnviados").dxDataGrid({ selection: { mode: "single" } });
                $("#btnEnviarConsulta").dxButton({ disabled: true });
                $("#btnActualizaValores").dxButton({ disabled: true });
                list_doc_consulta = [];
            } else {
                $("#ListagridDocumentosNominaElectronicaEnviados").dxDataGrid({ selection: { mode: "multiple" } });
            }
        } else {
            DevExpress.ui.notify("Favor revisar y realizar las correcciones de los conceptos antes indicados y después de esto retomar el proceso nuevamente", 'error', 3000);
        }

    };

    //Obtener lista de documentos Pendientes por Enviar
    function ObtenerPorAmbiente(codigo_Ambiente) {
        SrvDocumentosNominaElectronica.Obtener(codigo_Ambiente).then(function (Documentos) {
            //Documentos = Documentos.Datos;
            $("#ListagridDocumentosNominaElectronica").dxDataGrid({
                dataSource: Documentos,
                rowAlternationEnabled: true,
                showRowLines: true,
                showColumnLines: true,
                showBorders: true,
                focusedRowEnabled: true,
                allowColumnResizing: true,
                keyExpr: "IdSeguridad",
                selection: {
                    mode: "multiple"
                },
                //Guarda la seleccion de item.
                onSelectionChanged: function (selectedItems) {
                    list_doc_idSeguridad = selectedItems.selectedRowsData;
                    if (list_doc_idSeguridad.length > 0) {
                        $("#BtnEnvioDianEnvios").dxButton({ disabled: false });
                    } else {
                        $("#BtnEnvioDianEnvios").dxButton({ disabled: true });
                    }
                },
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
                onFocusedRowChanged: function (e) {
                    try {
                        CodigoProductoGlobal = e.row.key;
                    } catch (e) {
                        $("#ListagridDocumentosNominaElectronica").dxDataGrid("instance").refresh();
                    }
                }, onCellPrepared: function (options) {
                    var fieldData = options.value,
						fieldHtml = "";
                    try {


                        if (options.column.dataField == "Pagos" || options.column.dataField == "Deducciones" || options.column.dataField == "NetoPagado") {
                            if (fieldData) {
                                var resultado = FormatoHgi.monto(fieldData, ptro_gen_valor_decimales);
                                options.cellElement.html(resultado);
                            }
                        }
                    } catch (err) {
                    }

                },
                columns: [
				    //{
				    //	dataField: "IdSeguridad",
				    //	visible: false
				    //},
					{
					    caption: "Empleado",
					    dataField: "Empleado",
					    dataType: "string"
					},
					{
					    caption: "Nombre",
					    dataField: "Nombre",
					    dataType: "string",
					    //width: "auto"
					},
					{
					    caption: "Documento",
					    dataField: "Documento",
					    dataType: "string"
					},
					{
					    caption: "Fecha de envío",
					    dataField: "FechaEnv",
					    dataType: "date",
					    format: "yyyy-MM-dd",
					},
				    {
				        caption: "Pagos",
				        dataField: "Pagos",
				        dataType: "number",
				        format: "currency",
				        alignment: "right",
				    },
				    {
				        caption: "Deducciones",
				        dataField: "Deducciones",
				        dataType: "number",
				        format: "currency",
				        alignment: "right",
				    },
				    {
				        caption: "Neto pagado",
				        dataField: "NetoPagado",
				        dataType: "number",
				        format: "currency",
				        alignment: "right",
				    },
				    {
				        caption: "Mensaje",
				        dataField: "Mensaje",
				        //dataType: "string",
				        cellTemplate: function (container, options) {

				            //$("<a  style='cursor:pointer;' onClick='cargarMensaje('" + options.data.Strmensaje + "');>")

				            $("<div style='margin-top: 10px;'> <a title='" + options.data.Mensaje + "' style='cursor:pointer;'>" + options.data.Mensaje + " </a>").dxButton({
				                onClick: function () {
				                    cargarMensaje(options.data);
				                }
				            }).removeClass("dx-button dx-button-normal dx-widget dx-button-mode-contained")
						    .appendTo(container);
				        }
				    }
                ]
            });
        });

        //if (datos.Datos.IntEstadoFacturaE > 0) {
        //Aqui consulta la ruta segun el ambiente que tenga la Ambiente
        SrvPSConfiguraciones.Obtener(txt_hgi_Documentos_Electronicos_Ambiente, 2).then(function (datos_ambiente) {
            $("#lbl_documento_electronico_RutaFE").text(datos_ambiente);
        });

    }

    ObtenerEnviados();

    function ObtenerEnviados() {

        SrvDocumentosNominaElectronica.ObtenerEnviados().then(function (Documentos) {
            //Documentos = Documentos.Datos;
            $("#ListagridDocumentosNominaElectronicaEnviados").dxDataGrid({
                dataSource: Documentos,
                rowAlternationEnabled: true,
                showRowLines: true,
                showColumnLines: true,
                showBorders: true,
                focusedRowEnabled: true,
                allowColumnResizing: true,
                keyExpr: "IdSeguridad",
                //selection: {
                //	mode: "multiple"
                //},
                //Guarda la seleccion de item.
                onSelectionChanged: function (selectedItems) {
                    list_doc_consulta = selectedItems.selectedRowsData;

                    if (list_doc_consulta.length > 0) {
                        $("#btnEnviarConsulta").dxButton({ disabled: false });
                        $("#btnActualizaValores").dxButton({ disabled: false });
                    } else {
                        $("#btnEnviarConsulta").dxButton({ disabled: true });
                        $("#btnActualizaValores").dxButton({ disabled: true });
                    }

                },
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
                onFocusedRowChanged: function (e) {
                    try {
                        CodigoProductoGlobal = e.row.key;
                    } catch (e) {
                        $("#ListagridDocumentosNominaElectronica").dxDataGrid("instance").refresh();
                    }
                },
                onCellPrepared: function (options) {
                    var fieldData = options.value,
						fieldHtml = "";
                    try {
                        if (options.column.dataField == "Pagos" || options.column.dataField == "Deducciones" || options.column.dataField == "NetoPagado") {
                            if (fieldData) {
                                var resultado = FormatoHgi.monto(fieldData, ptro_gen_valor_decimales);
                                options.cellElement.html(resultado);
                            }
                        }
                    } catch (err) {
                    }

                },
                onToolbarPreparing: function (e) {
                    var dataGrid = e.component;

                    e.toolbarOptions.items.unshift({

                        location: "after",
                        widget: "dxButton",
                        options: {
                            icon: "refresh",
                            onClick: function () {
                                ObtenerEnviados();
                            }
                        }
                    })
                },
                columns: [
				    {
				        dataField: "IdSeguridad",
				        visible: false,
                        showInColumnChooser: false,
				    },
					{
					    caption: "Empleado",
					    dataField: "Empleado",
					    dataType: "string"
					},
					{
					    caption: "Nombre",
					    dataField: "Nombre",
					    dataType: "string",
					    width: "auto"
					},
					{
					    caption: "Documento",
					    dataField: "Documento",
					    dataType: "string"
					},
					{
					    caption: "Fecha de envío",
					    dataField: "FechaEnv",
					    //dataType: "date",
					    format: "yyyy-MM-dd",
					},
				    {
				        caption: "Pagos",
				        dataField: "Pagos",
				        dataType: "number",
				        format: "currency",
				        alignment: "right",
				    },
				    {
				        caption: "Deducciones",
				        dataField: "Deducciones",
				        dataType: "number",
				        format: "currency",
				        alignment: "right",
				    },
				    {
				        caption: "Neto pagado",
				        dataField: "NetoPagado",
				        dataType: "number",
				        format: "currency",
				        alignment: "right",
				    },
                    {
                    	caption: "Ruta PDF",
                    	dataField: "RutaPDF",
                    	dataType: "string"
                    },
                    {
                        caption: "Ruta XML",
                        dataField: "RutaXML",
                        dataType: "string"
                    },

				    {
				        caption: "Variación de nómina",
				        dataField: "VariacionNomina",
				        dataType: "bool",
				        alignment: "center",
				        cellTemplate: function (container, options) {
				            consecutivo = (options.row.rowIndex + 1);
				            $('<div id="txtNomina_Variacion_' + consecutivo + '"></div>').dxCheckBox({
				                value: options.data.VariacionNomina,
				                name: "txtNomina_Variacion_cursor_" + consecutivo,
				                disabled: true,
				                inputAttr: {
				                    style: "text-align:center;",
				                    accessKey: "txtNomina_Variacion_" + consecutivo,
				                    id: "txtNomina_Variacion_" + consecutivo,
				                },
				                //tabIndex: Documento_Indice,
				                //onValueChanged: function (data) {
				                //	detalle = options.data;
				                //	detalle.IntBienCubierto = (data.value) ? 1 : 0;
				                //	options.value = data.component._parsedValue;
				                //	Detalle_Pendiente_Por_Actualizar(options.row.rowIndex + 1);
				                //},
				                //onContentReady: function (data) {
				                //	var indice = options.row.rowIndex + 1;
				                //	setTimeout(function () {
				                //		$("input[name='txtDocumento_Detalle_Producto_Cubierto_cursor_" + indice + "']").parent().keydown(function () {
				                //			setTimeout(function () { $("#txtDocumento_Detalle_Cantidad_cursor_" + indice).focus() }, 200);
				                //		});

				                //	}, 1000);
				                //}
				            }).appendTo(container);
				        }
				    },
				    {
				        caption: "Mensaje",
				        dataField: "Mensaje",
				        //dataType: "string",
				        cellTemplate: function (container, options) {

				            //$("<a  style='cursor:pointer;' onClick='cargarMensaje('" + options.data.Strmensaje + "');>")

				            $("<div style='margin-top: 10px;'> <a title='" + options.data.Mensaje + "' style='cursor:pointer;'>" + options.data.Mensaje + " </a>").dxButton({
				                onClick: function () {
				                    cargarMensaje(options.data);
				                }
				            }).removeClass("dx-button dx-button-normal dx-widget dx-button-mode-contained")
						    .appendTo(container);
				        }
				    }
                ]
            });
        });
    }

    //Enviar documento a la Plataforma de FE
    EnviarDian = function (lista_de_documentos, tipo_documento, consulta_de_documentos) {
        if (txt_hgi_Documentos_Electronicos_Ambiente != "") {

            if (txt_hgi_Documentos_Electronicos_Ambiente == "2" && $("#Documentos_NominaElectronica_IdSetDian").dxTextBox("instance").option().value == "") {
                DevExpress.ui.notify("Debe indicar el IdSetDIAN", 'error', 6000);
            } else {
                if (lista_de_documentos.length > 0) {
                    if (permitir_enviar) {
                        SrvDocumentosNominaElectronica.Enviar_FE(lista_de_documentos, tipo_documento, txt_hgi_Documentos_Electronicos_Ambiente, $("#Documentos_NominaElectronica_IdSetDian").dxTextBox("instance").option().value).then(function (data) {
                            if (consulta_de_documentos) {
                                $("#ListagridDocumentosNominaElectronica").dxDataGrid({ dataSource: data });
                                ObtenerEnviados();
                            } else {
                                $("#ListagridDocumentosNominaElectronicaEnviados").dxDataGrid({ dataSource: data });
                            }
                        });
                    } else {
                        DevExpress.ui.notify("Favor revisar y realizar las correcciones de los conceptos antes indicados y después de esto retomar el proceso nuevamente", 'error', 3000);
                    }

                } else {
                    DevExpress.ui.notify("Debe seleccionar los documentos que desea enviar", 'error', 3000);
                }
            }
        } else {
            DevExpress.ui.notify("Debe indicar el Ambiente", 'error', 3000);
        }
    }

    //-----Pestaña Consulta Documentos Enviados
    // Botón Consultar
    $scope.ButtonOptionsCargar = {
        text: 'Consultar',
        type: 'default',
        onClick: function (e) {
            ObtenerPorFechas(txt_hgi_Documentos_Electronicos_Ambiente, fecha_inicio, fecha_fin);
            //ObtenerDocumentos(txtDocumento_Lista_Ambientees, fecha_inicio, fecha_fin, txtDocumento_Numero_Documento, txt_hgi_Filtro_Documento_Tercero);
        }
    };

    // Botón Enviar
    $("#btnEnviarConsulta").dxButton({
        tabIndex: 23101113,
        icon: 'fieldchooser',
        text: "Enviar",
        type: "success",
        disabled: true,
        onClick: function (e) {
            if (txt_hgi_Documentos_Electronicos_TipoAjuste == "0") {
                DevExpress.ui.notify("No se puede enviar documentos con tipo de ajuste cero(0)", 'error', 3000);
            } else {
                EnviarDian(list_doc_consulta, txt_hgi_Documentos_Electronicos_TipoAjuste, false);
            }
        }
    });

    $("#btnActualizaValores").dxButton({
        tabIndex: 23101112,
        icon: 'refresh',
        text: "Actualiza Valores",
        type: "danger",
        disabled: true,
        onClick: function (e) {
            if (txt_hgi_Documentos_Electronicos_TipoAjuste == "0") {
                DevExpress.ui.notify("No se puede enviar documentos con tipo de ajuste cero(0)", 'error', 3000);
            } else {
                ActualizaAjuste(list_doc_consulta);
            }
        }
    });


    //Enviar documento a la Plataforma de FE
    ActualizaAjuste = function (lista_de_documentos) {
        if (txt_hgi_Documentos_Electronicos_Ambiente != "") {

            if (txt_hgi_Documentos_Electronicos_Ambiente == "2" && $("#Documentos_NominaElectronica_IdSetDian").dxTextBox("instance").option().value == "") {
                DevExpress.ui.notify("Debe indicar el IdSetDIAN", 'error', 6000);
            } else {
                if (lista_de_documentos.length > 0) {
                    if (permitir_enviar) {
                        SrvDocumentosNominaElectronica.ActualizaAjuste(lista_de_documentos).then(function (data) {

                            $("#ListagridDocumentosNominaElectronicaEnviados").dxDataGrid({ dataSource: data });

                            //if (consulta_de_documentos) {
                            //	$("#ListagridDocumentosNominaElectronica").dxDataGrid({ dataSource: data });
                            //} else {
                            //	$("#ListagridDocumentosNominaElectronicaEnviados").dxDataGrid({ dataSource: data });
                            //}
                        });
                    } else {
                        DevExpress.ui.notify("Favor revisar y realizar las correcciones de los conceptos antes indicados y después de esto retomar el proceso nuevamente", 'error', 3000);
                    }

                } else {
                    DevExpress.ui.notify("Debe seleccionar los documentos que desea actualizar los datos", 'error', 3000);
                }
            }
        } else {
            DevExpress.ui.notify("Debe indicar el Ambiente", 'error', 3000);
        }
    }

});