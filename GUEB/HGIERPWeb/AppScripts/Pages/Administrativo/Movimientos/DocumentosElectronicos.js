var txt_hgi_Documentos_Electronicos_Transaccion = ""
//Controlador de consulta de documentos
app.controller('DocumentosElectronicosConsultaController', function DocumentosElectronicosConsultaController($scope, $rootScope, $location, SrvComboTabla, SrvListaGenerica, SrvDocumentos, SrvTransacciones, SrvDocumentosElectronicos, SrvPSConfiguraciones) {

    txt_hgi_Documentos_Electronicos_Transaccion = "";

    var txtDocumento_Electronico_RutaFE = "";
    var fecha_inicio = new Date().toDateString();
    var fecha_fin = new Date().toDateString();
    var list_doc_idSeguridad = [];
    var list_guid_estado = [];

    var now = new Date().toDateString();

    function limpiarGrid_DocumentosElectronicos() {
        $("#ListagridDocumentosElectronicos").dxDataGrid({
            dataSource: null,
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
            columns: [
                {
                    dataField: "IdSeguridad",
                    visible: false
                },
                {
                    caption: "Documento",
                    dataField: "IntDocumento",
                    dataType: "string"
                },
                {
                    caption: "Fecha Doc",
                    dataField: "DatFecha",
                    dataType: "date",
                    format: "yyyy-MM-dd",
                },
                {
                    caption: "Identificación Adquiriente",
                    dataField: "StrTercero",
                },
                {
                    caption: "Nombre Adquiriente",
                    dataField: "StrNombre",
                    dataType: "string"
                },
                {
                    caption: "Neto",
                    dataField: "IntNeto",
                    dataType: "number",
                    format: {
                        type: "fixedPoint",
                        precision: ptro_gen_valor_decimales
                    },
                    alignment: "right",
                    editorOptions: {
                        format: {
                            type: "fixedPoint",
                            precision: ptro_gen_valor_decimales
                        }
                    }
                },
                {
                    caption: "Mensaje",
                    dataField: "Strmensaje",
                }
            ]
        });
    }

    function limpiarGrid_DocumentosElectronicosRespuesta() {
        $("#ListagridDocumentosElectronicosRespuesta").dxDataGrid({
            dataSource: null,
            rowAlternationEnabled: true,
            showRowLines: true,
            showColumnLines: true,
            showBorders: true,
            focusedRowEnabled: true,
            allowColumnResizing: true,
            columns: [
                {
                    dataField: "IdSeguridad",
                    visible: false
                }, {
                    caption: "Gestión",
                    width: "auto",
                },
                {
                    caption: "Documento",
                    dataField: "IntDocumento",
                    dataType: "string"
                },
                {
                    caption: "Fecha Doc",
                    dataField: "DatFecha",
                    dataType: "date",
                    format: "yyyy-MM-dd",
                },
                {
                    caption: "Fecha Envio",
                    dataField: "DatFechaEnvio",
                    dataType: "date",
                    format: "yyyy-MM-dd",
                    visible: false,
                },
                {
                    caption: "Identificación Adquiriente",
                    dataField: "StrTercero",
                },
                {
                    caption: "Nombre Adquiriente",
                    dataField: "StrNombre",
                    dataType: "string"
                },
                {
                    caption: "Mail Adquiriente",
                    dataField: "StrMailFE",
                    dataType: "string",
                    visible: false,
                },
                {
                    caption: "Estado Plataforma",
                    dataField: "descripcion_estado",
                },
                {
                    caption: "Mensaje",
                    dataField: "Strmensaje",
                }
            ]
        });
    }

    function limpiarGrid_DocumentosElectronicosEnviados() {
        $("#ListagridDocumentosElectronicosEnviados").dxDataGrid({
            dataSource: null,
            rowAlternationEnabled: true,
            showRowLines: true,
            showColumnLines: true,
            showBorders: true,
            focusedRowEnabled: true,
            allowColumnResizing: true,
            columns: [
                {
                    dataField: "IdSeguridad",
                    visible: false
                },
                {
                    caption: "Gestión",
                    width: "auto",
                },
                {
                    caption: "Documento",
                    dataField: "IntDocumento",
                    dataType: "string"
                },
                {
                    caption: "Estado",
                    dataField: "descripcion_estado",
                },
                {
                    caption: "Fecha Doc",
                    dataField: "DatFecha",
                    dataType: "date",
                    format: "yyyy-MM-dd",
                },
                {
                    caption: "Fecha Envío",
                    dataField: "DatFechaEnvio",
                    dataType: "date",
                    format: "yyyy-MM-dd",
                },
                {
                    caption: "Fecha Proceso",
                    dataField: "DatFechaProceso",
                    dataType: "date",
                    format: "yyyy-MM-dd",
                    visible: false,
                },
                {
                    caption: "Identificación Adquiriente",
                    dataField: "StrTercero",
                },
                {
                    caption: "Nombre Adquiriente",
                    dataField: "StrNombre",
                    dataType: "string"
                },
                {
                    caption: "Aceptación",
                    dataField: "IntAceptacionAdquiriente",
                    dataType: "string"
                },
                {
                    caption: "Observación",
                    dataField: "StrMotivoRechazo",
                    dataType: "string"
                }
            ]
        });
    }

    function cargarMensaje(data) {
        abrirModal("modal_Documentos_Electronico_Mensaje");
        $("#lbl_documento_electronico_IdSeguridad").text(data.IdSeguridad);
        $("#lbl_documento_electronico_NumeroDocumento").text(data.IntDocumento);
        $("#lbl_documento_electronico_Adquiriente").text(data.StrNombre);
        $("#lbl_documento_electronico_mensajeFE").text(data.Strmensaje);
    }

    limpiarGrid_DocumentosElectronicos();
    limpiarGrid_DocumentosElectronicosRespuesta();
    limpiarGrid_DocumentosElectronicosEnviados();

    // Transacción
    CargarListaLookup("/api/Transacciones/ObtenerLista?valida_permiso=false", "Documentos_Electronicos_Transaccion", "Transacciones", "IntIdTransaccion", "StrDescripcion", 0);
    $("#Documentos_Electronicos_Transaccion").dxLookup({
        label: "Transacciones",
        tabIndex: 0,
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (e) {
            txt_hgi_Documentos_Electronicos_Transaccion = e.value;
            TeclaEnterDocumentoElectronicoTransacciones();
        },
    });

    $scope.ButtonOptionsConsultar = {
        text: 'Cargar',
        type: 'default',
        icon: "search",
        onClick: function (e) {
            if (txt_hgi_Documentos_Electronicos_Transaccion != null && txt_hgi_Documentos_Electronicos_Transaccion != "") {
                $("#wait2").show();
                ObtenerPorTransaccion(txt_hgi_Documentos_Electronicos_Transaccion);
            } else {
                limpiarGrid_DocumentosElectronicos();
                limpiarGrid_DocumentosElectronicosRespuesta();
            }
        }
    };


    $("#BtnEnvioDian").dxButton({
        text: "ENVIAR",
        icon: "fieldchooser",
        type: 'success',
        onClick: function (e) {
            EnviarDian();
        },
    });

    $scope.TeclaEnterDocumentoElectronicoTransaccionesCtrl = function (codigo_transaccion) {
        //Validamos que la transacción no este vacia para ir a buscar la configuración
        if (codigo_transaccion != undefined && codigo_transaccion != "") {
            limpiarGrid_DocumentosElectronicos();
            SrvTransacciones.ConsultarConfiguracion(codigo_transaccion).then(function (datos) {
                ObtenerPorFechas(codigo_transaccion, datos.fecha_inicial_periodo, datos.fecha_final_periodo);
                fecha_inicio = datos.fecha_inicial_periodo;
                fecha_fin = datos.fecha_final_periodo;
            });
        }
    };

    //Obtener lista de documentos Pendientes por Enviar
    function ObtenerPorTransaccion(codigo_transaccion) {
        SrvDocumentosElectronicos.ObtenerPorTransaccion(codigo_transaccion).then(function (Documentos) {
            //Documentos = Documentos.Datos;
            $("#ListagridDocumentosElectronicos").dxDataGrid({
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
                    list_doc_idSeguridad = selectedItems.selectedRowKeys;
                },
                filterRow: {
                    visible: true,
                    applyFilter: "auto"
                },
                headerFilter: {
                    visible: Agregar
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
                onFocusedRowChanged: function (e) {
                    try {
                        CodigoProductoGlobal = e.row.key;
                    } catch (e) {
                        $("#ListagridDocumentosElectronicos").dxDataGrid("instance").refresh();
                    }
                }, onCellPrepared: function (options) {
                    var fieldData = options.value,
                        fieldHtml = "";
                    try {


                        if (options.column.dataField == "IntNeto") {
                            if (fieldData) {
                                var resultado = FormatoHgi.monto(fieldData, ptro_gen_valor_decimales);
                                options.cellElement.html(resultado);
                            }
                        }
                    } catch (err) {
                        console.log(err);
                    }

                },
                columns: [
                    {
                        dataField: "IdSeguridad",
                        visible: false
                    },
                    {
                        caption: "Documento",
                        dataField: "IntDocumento",
                        dataType: "string"
                    },
                    {
                        caption: "Fecha Doc",
                        dataField: "DatFecha",
                        dataType: "date",
                        format: "yyyy-MM-dd",
                    },
                    {
                        caption: "Identificación Adquiriente",
                        dataField: "StrTercero",
                    },
                    {
                        caption: "Nombre Adquiriente",
                        dataField: "StrNombre",
                        dataType: "string"
                    },
                    {
                        caption: "Neto",
                        dataField: "IntNeto",
                        dataType: "number",
                        format: {
                            type: "fixedPoint",
                            precision: ptro_gen_valor_decimales
                        },
                        alignment: "right",
                        editorOptions: {
                            format: {
                                type: "fixedPoint",
                                precision: ptro_gen_valor_decimales
                            }
                        }
                    },
                    {
                        caption: "Mensaje",
                        dataField: "Strmensaje",
                        //dataType: "string",
                        cellTemplate: function (container, options) {
                            //$("<a  style='cursor:pointer;' onClick='cargarMensaje('" + options.data.Strmensaje + "');>")
                            $("<a style='margin-top:5px'>" + options.data.Strmensaje + " </a>").dxButton({
                                onClick: function () {
                                    cargarMensaje(options.data);
                                }
                            }).removeClass("dx-button dx-button-normal dx-widget")
                                .appendTo(container);
                        }
                    }]
            });

            $("#wait2").hide();
        });

        SrvTransacciones.ConsultarPorCodigo(codigo_transaccion).then(function (datos) {

            if (datos.Datos.IntEstadoFacturaE > 0) {
                //Aqui consulta la ruta segun el ambiente que tenga la transaccion
                SrvPSConfiguraciones.Obtener(datos.Datos.IntEstadoFacturaE, 2).then(function (datos_ambiente) {
                    $("#lbl_documento_electronico_RutaFE").text(datos_ambiente);
                });
            } else {
                DevExpress.ui.notify("Transacción sin configurar el Ambiente", 'error', 6000);
            }

            if (datos.Datos.IntEstadoFacturaE == 0) {
                DevExpress.ui.notify("Transacción sin configurar Tipo de Documento Electrónico", 'error', 6000);
            }

        });
    }

    //Enviar documento a la Plataforma de FE
    EnviarDian = function () {

        if (list_doc_idSeguridad.length > 0 || list_doc_idSeguridad != undefined) {

            $("#BtnEnvioDian").dxButton({
                text: "ENVIANDO",
                disabled: true
            });

            SrvDocumentosElectronicos.Enviar_FE(list_doc_idSeguridad, txt_hgi_Documentos_Electronicos_Transaccion).then(function (data) {

                $("#BtnEnvioDian").dxButton({
                    text: "ENVIAR",
                    disabled: false
                });

                $("#ListagridDocumentosElectronicosRespuesta").dxDataGrid({
                    dataSource: data,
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
                    onFocusedRowChanged: function (e) {
                        try {
                            CodigoProductoGlobal = e.row.key;
                        } catch (e) {
                            $("#ListagridDocumentosElectronicosRespuesta").dxDataGrid("instance").refresh();
                        }
                    }, onCellPrepared: function (options) {
                        var fieldData = options.value,
                            fieldHtml = "";
                        try {
                            if (options.column.dataField == "IntNeto") {
                                if (fieldData) {
                                    var resultado = FormatoHgi.monto(fieldData, ptro_gen_valor_decimales);
                                    options.cellElement.html(resultado);
                                }
                            }
                        } catch (err) {
                        }

                    },
                    columns: [
                        {
                            dataField: "IdSeguridad",
                            visible: false
                        }, {
                            caption: "Gestión",
                            width: "auto",
                            cellTemplate: function (container, options) {


                                var linkPDF = (options.data.StrRutaPDF != null && options.data.StrRutaPDF != "") ? '<a style="margin-top:2px; margin-left:10px; display: inline-block;"    class="icon-file-pdf" title="ver PDF"></a>' : ""

                                var linkXML = (options.data.StrRutaXML != null && options.data.StrRutaXML != "") ? '<a style="margin-top:2px; margin-left:10px; display: inline-block;"    class="icon-file-xml" title="ver XML"></a>' : ""

                                var linkAud = (options.data.StrUrlAuditoria != null && options.data.StrUrlAuditoria != "") ? '<a style="margin-top:2px; margin-left:10px; display: inline-block;"   href="' + options.data.StrUrlAuditoria + '" target="_blank"; class="icon-copy" title="ver Auditoria"></a>' : ""


                                $("<div>")
                                    .append(
                                        $(linkPDF).dxButton({
                                            onClick: function () {
                                                if (options.data.StrRutaPDF != null && options.data.StrRutaPDF) {
                                                    //window.open(options.data.facturae.StrRutaPDF);

                                                    $.ajax({
                                                        url: sessionStorage.getItem("RutaServicios") + '/api/DocumentosElectronicos/ObtenerURLArchivo', type: 'POST',
                                                        data: {
                                                            id_transaccion: options.data.IntTransaccion,
                                                            doc_idSeguridad: options.data.IdSeguridad,
                                                            url_archivo: options.data.StrRutaPDF,
                                                            tipo: 0
                                                        },
                                                        headers:
                                                        {
                                                            'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                                                        },
                                                        success: function (datos) {
                                                            //Abrimos url del archivo
                                                            window.open(datos);
                                                        }
                                                    });
                                                }
                                            }
                                        }).removeClass("dx-button dx-button-normal dx-widget")
                                    ).append(
                                        $(linkXML).dxButton({
                                            onClick: function () {
                                                if (options.data.StrRutaXML != null && options.data.StrRutaXML) {
                                                    //window.open(options.data.facturae.StrRutaPDF);

                                                    $.ajax({
                                                        url: sessionStorage.getItem("RutaServicios") + '/api/DocumentosElectronicos/ObtenerURLArchivo', type: 'POST',
                                                        data: {
                                                            id_transaccion: options.data.IntTransaccion,
                                                            doc_idSeguridad: options.data.IdSeguridad,
                                                            url_archivo: options.data.StrRutaXML,
                                                            tipo: 1
                                                        },
                                                        headers:
                                                        {
                                                            'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                                                        },
                                                        success: function (datos) {
                                                            //Abrimos url del archivo
                                                            window.open(datos);
                                                        }
                                                    });
                                                }
                                            }
                                        }).removeClass("dx-button dx-button-normal dx-widget")
                                    ).append(
                                        $(linkAud).dxButton({
                                            onClick: function () {

                                            }
                                        }).removeClass("dx-button dx-button-normal dx-widget")
                                    )

                                    .append($(""))
                                    .appendTo(container);
                            }
                        },
                        {
                            caption: "Documento",
                            dataField: "IntDocumento",
                            dataType: "string"
                        },
                        {
                            caption: "Fecha Doc",
                            dataField: "DatFecha",
                            dataType: "date",
                            format: "yyyy-MM-dd",
                        },
                        {
                            caption: "Fecha Envio",
                            dataField: "DatFechaEnvio",
                            dataType: "date",
                            format: "yyyy-MM-dd",
                            visible: false,
                        },
                        {
                            caption: "Identificación Adquiriente",
                            dataField: "StrTercero",
                        },
                        {
                            caption: "Nombre Adquiriente",
                            dataField: "StrNombre",
                            dataType: "string"
                        },
                        {
                            caption: "Mail Adquiriente",
                            dataField: "StrMailFE",
                            dataType: "string",
                            visible: false,
                        },
                        {
                            caption: "Estado Plataforma",
                            dataField: "descripcion_estado",
                            //dataType: "string",						
                            cellTemplate: function (container, options) {

                                $("<div>")

                                    .append($(ColocarEstado(options.data.IntEstado, options.data.descripcion_estado)))
                                    .appendTo(container);
                            }
                        },
                        {
                            caption: "Mensaje",
                            dataField: "Strmensaje",
                            //dataType: "string",
                            cellTemplate: function (container, options) {
                                $("<a>" + options.data.Strmensaje)
                                    .append()
                                    .appendTo(container);
                            }
                        }]
                });

                ObtenerPorTransaccion(txt_hgi_Documentos_Electronicos_Transaccion);
            });
        } else {
            DevExpress.ui.notify("Documento invalido", 'error', 3000);
        }
    }

    //-----Pestaña Consulta Documentos Enviados

    //Obtener lista de documentos Procesados por Fechas
    function ObtenerPorFechas(codigo_transaccion, fecha_incial, fecha_final) {
        SrvDocumentosElectronicos.ObtenerPorFechas(codigo_transaccion, fecha_incial, fecha_final).then(function (DocumentosE) {
            //Documentos = Documentos.Datos;
            LlenarGridConsulta(DocumentosE);
        });

        $("#Documento_Electronico_Consulta_FechaInicial").dxDateBox({ value: fecha_incial });
        $("#Documento_Electronico_Consulta_FechaFinal").dxDateBox({ value: fecha_final });
    }

    $("#Documento_Electronico_Consulta_FechaInicial").dxDateBox({
        label: "Fecha Inicial",
        value: now,
        width: '100%',
        displayFormat: "yyyy-MM-dd",
        onValueChanged: function (data) {
            fecha_inicio = new Date(data.value).toISOString();
            $("#Documento_Electronico_Consulta_FechaFinal").dxDateBox({ min: fecha_inicio });
        }

    });

    $("#Documento_Electronico_Consulta_FechaFinal").dxDateBox({
        label: "Fecha Final",
        value: now,
        width: '100%',
        displayFormat: "yyyy-MM-dd",
        onValueChanged: function (data) {
            fecha_fin = new Date(data.value).toISOString();
            $("#Documento_Electronico_Consulta_FechaInicial").dxDateBox({ max: fecha_fin });
        }

    });

    $scope.ButtonOptionsCargar = {
        text: 'Consultar',
        type: 'default',
        onClick: function (e) {
            ObtenerPorFechas(txt_hgi_Documentos_Electronicos_Transaccion, fecha_inicio, fecha_fin);
            //ObtenerDocumentos(txtDocumento_Lista_Transacciones, fecha_inicio, fecha_fin, txtDocumento_Numero_Documento, txt_hgi_Filtro_Documento_Tercero);
        }
    };

    $scope.ButtonOptionsActualizar = {
        text: 'Actualizar Estado',
        icon: "refresh", elementAttr: { title: "Actualizar" },
        type: 'success',
        onClick: function (e) {
            SrvDocumentosElectronicos.ActualizarEstados(list_guid_estado, txt_hgi_Documentos_Electronicos_Transaccion).then(function (data) {
                list_guid_estado = [];
                LlenarGridConsulta(data);
            });
        }
    };


    LlenarGridConsulta = function (datos) {
        list_guid_estado = [];
        datos.forEach(function callback(item) {
            list_guid_estado.push(item.IdSeguridad);
        });
        $("#ListagridDocumentosElectronicosEnviados").dxDataGrid({
            dataSource: datos,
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
            onFocusedRowChanged: function (e) {
                try {
                    CodigoProductoGlobal = e.row.key;
                } catch (e) {
                    $("#ListagridDocumentosElectronicosEnviados").dxDataGrid("instance").refresh();
                }
            },
            columns: [
                {
                    dataField: "IdSeguridad",
                    visible: false
                },
                {
                    caption: "Gestión",
                    width: "auto",
                    cellTemplate: function (container, options) {

                        var linkPDF = (options.data.StrRutaPDF != null && options.data.StrRutaPDF != "") ? '<a style="margin-top:2px; display: inline-block; cursor: pointer;"   class="icon-file-pdf" title="ver PDF"></a>' : ""

                        var linkXML = (options.data.StrRutaXML != null && options.data.StrRutaXML != "") ? '<a style="margin-top:2px; margin-left:12px; display: inline-block; cursor: pointer;"    class="icon-file-xml" title="ver XML"></a>' : ""

                        //var linkAud = (options.data.StrUrlAuditoria != null && options.data.StrUrlAuditoria != "") ? '<a style="margin-top:2px; margin-left:12px; display: inline-block;"   href="' + options.data.StrUrlAuditoria + '" target="_blank" class="icon-copy" title="ver Auditoria"></a>' : ""


                        $("<div>")
                            .append(
                                $(linkPDF).dxButton({
                                    onClick: function () {
                                        if (options.data.StrRutaPDF != null && options.data.StrRutaPDF) {
                                            //window.open(options.data.facturae.StrRutaPDF);

                                            $.ajax({
                                                url: sessionStorage.getItem("RutaServicios") + '/api/DocumentosElectronicos/ObtenerURLArchivo', type: 'POST',
                                                data: {
                                                    id_transaccion: options.data.IntTransaccion,
                                                    doc_idSeguridad: options.data.IdSeguridad,
                                                    url_archivo: options.data.StrRutaPDF,
                                                    tipo: 0
                                                },
                                                headers:
                                                {
                                                    'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                                                },
                                                success: function (datos) {
                                                    //Abrimos url del archivo
                                                    window.open(datos);
                                                }
                                            });
                                        }
                                    }
                                }).removeClass("dx-button dx-button-normal dx-widget")
                            ).append(
                                $(linkXML).dxButton({
                                    onClick: function () {
                                        if (options.data.StrRutaXML != null && options.data.StrRutaXML) {
                                            //window.open(options.data.facturae.StrRutaPDF);

                                            $.ajax({
                                                url: sessionStorage.getItem("RutaServicios") + '/api/DocumentosElectronicos/ObtenerURLArchivo', type: 'POST',
                                                data: {
                                                    id_transaccion: options.data.IntTransaccion,
                                                    doc_idSeguridad: options.data.IdSeguridad,
                                                    url_archivo: options.data.StrRutaXML,
                                                    tipo: 1
                                                },
                                                headers:
                                                {
                                                    'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                                                },
                                                success: function (datos) {
                                                    //Abrimos url del archivo
                                                    window.open(datos);
                                                }
                                            });
                                        }
                                    }
                                }).removeClass("dx-button dx-button-normal dx-widget")
                            )
                            //.append(
                            //	$(linkAud).dxButton({
                            //	    onClick: function () {

                            //	    }
                            //	}).removeClass("dx-button dx-button-normal dx-widget")
                            //)

                            .append($(""))
                            .appendTo(container);
                    }
                },
                {
                    caption: "Documento",
                    dataField: "IntDocumento",
                    dataType: "string"
                },
                {
                    caption: "Estado",
                    dataField: "descripcion_estado",
                    cellTemplate: function (container, options) {
                        $("<div>")
                            .append($(ColocarEstado(options.data.IntEstado, options.data.descripcion_estado)))
                            .appendTo(container);
                    }
                },
                {
                    caption: "Fecha Doc",
                    dataField: "DatFecha",
                    dataType: "date",
                    format: "yyyy-MM-dd",
                },
                {
                    caption: "Fecha Envío",
                    dataField: "DatFechaEnvio",
                    dataType: "date",
                    format: "yyyy-MM-dd",
                },
                {
                    caption: "Fecha Proceso",
                    dataField: "DatFechaProceso",
                    dataType: "date",
                    format: "yyyy-MM-dd",
                    visible: false,
                },
                {
                    caption: "Identificación Adquiriente",
                    dataField: "StrTercero",
                },
                {
                    caption: "Nombre Adquiriente",
                    dataField: "StrNombre",
                    dataType: "string"
                },
                {
                    caption: "Aceptación",
                    dataField: "IntAceptacionAdquiriente",
                    dataType: "string"
                },
                {
                    caption: "Observación",
                    dataField: "StrMotivoRechazo",
                    dataType: "string"
                }
            ]
        });
    }
});

//Tecla Enter Transacciones
function TeclaEnterDocumentoElectronicoTransacciones() {

    angular.element('#DocumentosElectronicosConsultaController').scope().TeclaEnterDocumentoElectronicoTransaccionesCtrl(txt_hgi_Documentos_Electronicos_Transaccion);
    $('#tabs_documento_Envio').focus();
}


