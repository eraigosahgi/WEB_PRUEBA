
app.controller('ConsultaWmsGestionarDocumentoController', function ConsultaWmsGestionarDocumentoController($scope, $rootScope, $location) {

    let index = 100;
    let url = "/api/Transacciones/ObtenerLista?valida_pv=false";
    let codigo = "IntIdTransaccion";
    let descripcion = "StrDescripcion";
    let titulo = "Transacción";
    $('#WmsGestionarDocumento_Transaccion').dxLookup({
        tabIndex: index,
        //*****************************************************************
        dataSource: DevExpress.data.AspNet.createStore({
            key: codigo,
            loadUrl: sessionStorage.getItem("RutaServicios") + url,
            loadParams: { select: "[ '" + codigo + "','" + descripcion + "']" },
            onBeforeSend: function (method, ajaxOptions) {
                //ajaxOptions.data.sort = '[{"selector":' + "'" + descripcion + "'" + ',"desc":false}]'
                ajaxOptions.headers = {
                    'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                };
            }
        }),
        //*****************************************************************		
        searchExpr: [codigo, descripcion],
        valueExpr: codigo,
        displayExpr: descripcion,
        showPopupTitle: false,
        placeholder: "Seleccionar " + titulo,
        useNativeScrolling: true,
        cancelButtonText: "Cancelar",
        showClearButton: true,
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (e) {
            ObtenerPedidosPendientes();
        },
        fieldTemplate: function (datos) {
            try {
                return datos[descripcion];
            } catch (e) {

            }
        },
        itemTemplate: function (datos) {

            return datos[codigo] + ' - ' + datos[descripcion];
        },

    });


    //Bodega
    function llenarBodaegas() {
        let url = "/api/Bodegas/ObtenerLista?valida_permiso=false";
        let codigo = "IntIdBodega";
        let descripcion = "StrBodega";
        let titulo = "Bodega";
        $('#WmsGestionarDocumento_Bodega').dxLookup({
            tabIndex: index,
            //*****************************************************************
            dataSource: DevExpress.data.AspNet.createStore({
                key: codigo,
                loadUrl: sessionStorage.getItem("RutaServicios") + url,
                loadParams: { select: "[ '" + codigo + "','" + descripcion + "']" },
                onBeforeSend: function (method, ajaxOptions) {
                    ajaxOptions.headers = {
                        'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                    };
                }
            }),
            //*****************************************************************		
            searchExpr: [codigo, descripcion],
            valueExpr: codigo,
            displayExpr: descripcion,
            showPopupTitle: false,
            placeholder: "Seleccionar " + titulo,
            useNativeScrolling: true,
            cancelButtonText: "Cancelar",
            showClearButton: true,
            dropDownOptions: {
                hideOnOutsideClick: true,
                showTitle: true,
            },
            onValueChanged: function (e) {
                ObtenerPedidosPendientes();
            },
            fieldTemplate: function (datos) {
                try {
                    return datos[descripcion];
                } catch (e) {

                }
            },
            itemTemplate: function (datos) {

                return datos[codigo] + ' - ' + datos[descripcion];
            },

        });

    }
    llenarBodaegas();

    //ParametroDoc1
    function llenarParametroDoc1() {
        let url = "/api/DocParametro1/ConsultarNew?valida_permiso=false";
        let codigo = "StrIdCodigo";
        let descripcion = "StrDescripcion";
        let titulo = "DocParametro1";
        $('#WmsGestionarDocumento_ParametroDoc1').dxLookup({
            tabIndex: index,
            //*****************************************************************
            dataSource: DevExpress.data.AspNet.createStore({
                key: codigo,
                loadUrl: sessionStorage.getItem("RutaServicios") + url,
                loadParams: { select: "[ '" + codigo + "','" + descripcion + "']" },
                onBeforeSend: function (method, ajaxOptions) {
                    ajaxOptions.headers = {
                        'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                    };
                }
            }),
            //*****************************************************************		
            searchExpr: [codigo, descripcion],
            valueExpr: codigo,
            displayExpr: descripcion,
            showPopupTitle: false,
            placeholder: "Seleccionar " + titulo,
            useNativeScrolling: true,
            cancelButtonText: "Cancelar",
            showClearButton: true,
            dropDownOptions: {
                hideOnOutsideClick: true,
                showTitle: true,
            },
            onValueChanged: function (e) {
                ObtenerPedidosPendientes();
            },
            fieldTemplate: function (datos) {
                try {
                    return datos[descripcion];
                } catch (e) {

                }
            },
            itemTemplate: function (datos) {

                return datos[codigo] + ' - ' + datos[descripcion];
            },

        });

    }
    llenarParametroDoc1();

    //Tercero
    function llenarTercero() {
        let url = "/api/Terceros/Obtener?valida_permiso=false";
        let codigo = "StrIdTercero";
        let descripcion = "StrNombre";
        let titulo = "Tercero";
        $('#WmsGestionarDocumento_Tercero').dxLookup({
            tabIndex: index,
            //*****************************************************************
            dataSource: DevExpress.data.AspNet.createStore({
                key: codigo,
                loadUrl: sessionStorage.getItem("RutaServicios") + url,
                loadParams: { select: "[ '" + codigo + "','" + descripcion + "']" },
                onBeforeSend: function (method, ajaxOptions) {
                    ajaxOptions.headers = {
                        'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                    };
                }
            }),
            //*****************************************************************		
            searchExpr: [codigo, descripcion],
            valueExpr: codigo,
            displayExpr: descripcion,
            showPopupTitle: false,
            placeholder: "Seleccionar " + titulo,
            useNativeScrolling: true,
            cancelButtonText: "Cancelar",
            showClearButton: true,
            dropDownOptions: {
                hideOnOutsideClick: true,
                showTitle: true,
            },
            onValueChanged: function (e) {
                ObtenerPedidosPendientes();
            },
            fieldTemplate: function (datos) {
                try {
                    return datos[descripcion];
                } catch (e) {

                }
            },
            itemTemplate: function (datos) {

                return datos[codigo] + ' - ' + datos[descripcion];
            },

        });

    }
    llenarTercero();

    //Dependencia
    function llenarDependencia() {
        let url = "/api/Terceros/Obtener?valida_permiso=false";
        let codigo = "StrIdTercero";
        let descripcion = "StrNombre";
        let titulo = "Tercero";
        $('#WmsGestionarDocumento_Dependencia').dxLookup({
            tabIndex: index,
            //*****************************************************************
            dataSource: DevExpress.data.AspNet.createStore({
                key: codigo,
                loadUrl: sessionStorage.getItem("RutaServicios") + url,
                loadParams: { select: "[ '" + codigo + "','" + descripcion + "']" },
                onBeforeSend: function (method, ajaxOptions) {
                    ajaxOptions.headers = {
                        'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                    };
                }
            }),
            //*****************************************************************		
            searchExpr: [codigo, descripcion],
            valueExpr: codigo,
            displayExpr: descripcion,
            showPopupTitle: false,
            placeholder: "Seleccionar " + titulo,
            useNativeScrolling: true,
            cancelButtonText: "Cancelar",
            showClearButton: true,
            dropDownOptions: {
                hideOnOutsideClick: true,
                showTitle: true,
            },
            onValueChanged: function (e) {
                ObtenerPedidosPendientes();
            },
            fieldTemplate: function (datos) {
                try {
                    return datos[descripcion];
                } catch (e) {

                }
            },
            itemTemplate: function (datos) {

                return datos[codigo] + ' - ' + datos[descripcion];
            },

        });

    }
    llenarDependencia();


    //Sector
    function llenarSector() {
        let url = "/api/Sectores/ConsultarNew?valida_permiso=false";
        let codigo = "StrIdSector";
        let descripcion = "StrDescripcion";
        let titulo = "Sector";
        $('#WmsGestionarDocumento_Sector').dxLookup({
            tabIndex: index,
            //*****************************************************************
            dataSource: DevExpress.data.AspNet.createStore({
                key: codigo,
                loadUrl: sessionStorage.getItem("RutaServicios") + url,
                loadParams: { select: "[ '" + codigo + "','" + descripcion + "']" },
                onBeforeSend: function (method, ajaxOptions) {
                    ajaxOptions.headers = {
                        'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                    };
                }
            }),
            //*****************************************************************		
            searchExpr: [codigo, descripcion],
            valueExpr: codigo,
            displayExpr: descripcion,
            showPopupTitle: false,
            placeholder: "Seleccionar " + titulo,
            useNativeScrolling: true,
            cancelButtonText: "Cancelar",
            showClearButton: true,
            dropDownOptions: {
                hideOnOutsideClick: true,
                showTitle: true,
            },
            onValueChanged: function (e) {
                ObtenerPedidosPendientes();
            },
            fieldTemplate: function (datos) {
                try {
                    return datos[descripcion];
                } catch (e) {

                }
            },
            itemTemplate: function (datos) {

                return datos[codigo] + ' - ' + datos[descripcion];
            },

        });

    }
    llenarSector();

    $("#WmsGestionarDocumento_Marcar_Todos").dxCheckBox({
        value: false,
        tabIndex: 101,
        //accessKey: "txtDocumento_Cartera",
        text: 'Marcar Todos',
        iconSize: 20,
        //onKeyDown: function (data) {
        //    if (data.key == "Enter") {
        //        TeclaEnterDocumento("txtDocumento_Cartera");
        //    }
        //},
        //onValueChanged: function (e) {
        //    ConfigurarIndexDocumento();
        //    $("#txtDocumento_Fecha_Vence").dxDateBox({ visible: e.value })
        //}
    });

    $("#WmsGestionarDocumento_Aprobar").dxButton({
        //icon: "save",
        visible: false,
        text: "Aprobar",
        type: "success",
        onClick: function (e) {

        }
    });

    function ObtenerPedidosPendientes() {
        let filtros = {
            transaccion: $('#WmsGestionarDocumento_Transaccion').dxLookup("instance").option().value,
            bodega: $('#WmsGestionarDocumento_Bodega').dxLookup("instance").option().value,
            parametrodoc1: $('#WmsGestionarDocumento_ParametroDoc1').dxLookup("instance").option().value,
            tercero: $('#WmsGestionarDocumento_Tercero').dxLookup("instance").option().value,
            dependencia: $('#WmsGestionarDocumento_Dependencia').dxLookup("instance").option().value,
            sector: $('#WmsGestionarDocumento_Sector').dxLookup("instance").option().value,
            proceso: 0
        }

        $.ajax({
            url: sessionStorage.getItem("RutaServicios") + '/api/WMS/ObtenerPedidosPendientes',
            type: 'POST',
            data: filtros,
            headers:
            {
                'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
            },
            success: function (datos) {

                $('#gridWmsGestionarDocumento').dxDataGrid({
                    dataSource: datos,
                    keyExpr: 'Documento',
                    selection: {
                        mode: 'multiple',
                    },
                    filterRow: {
                        visible: true,
                        applyFilter: 'auto',
                    },
                    headerFilter: {
                        visible: true,
                    },
                    rowAlternationEnabled: true,
                    showRowLines: true,
                    showColumnLines: true,
                    showBorders: true,
                    allowColumnResizing: true,
                    onSelectionChanged(selectedItems) {
                        const data = selectedItems.selectedRowsData;
                        if (data.length > 0) {
                            $("#WmsGestionarDocumento_Aprobar").dxButton({ visible: true });
                        } else {
                            $("#WmsGestionarDocumento_Aprobar").dxButton({ visible: false });
                        }
                    },
                    onCellPrepared: function (options) {
                        var fieldData = options.value,
                            fieldHtml = "";
                        try {

                            if (options.column.dataField == "VrDocumento") {
                                if (fieldData != undefined) {
                                    var resultado = FormatoHgi.monto(fieldData, ptro_gen_valor_decimales);
                                    options.cellElement.html(resultado);
                                }
                            }
                        } catch (err) {
                        }

                    },
                    columns: [
                    {
                        dataField: "Transaccion",
                        caption: "Transacción",
                    },
                    {
                        dataField: "Documento",
                        caption: "Documento",
                    },
                    {
                        dataField: "Vendedor",
                        caption: "TransacciónVendedor",
                    },
                    {
                        dataField: "Cliente",
                        caption: "TransacciónCliente",
                    },
                    {
                        dataField: "Nombre",
                        caption: "Nombre",
                    },
                    {
                        dataField: "Fecha",
                        caption: "Fecha2",
                        dataType: "date",
                        format: "yyyy-MM-dd",
                    },
                    {
                        dataField: "Vence",
                        caption: "Vence2",
                        dataType: "date",
                        format: "yyyy-MM-dd",
                    },
                    {
                        dataField: "VrDocumento",
                        caption: "Valor",
                    },
                    ],
                    masterDetail: {
                        enabled: true,
                        template(container, options) {
                            $.ajax({
                                url: sessionStorage.getItem("RutaServicios") + '/api/DocumentosDetalle/ConsultarDetalleDocumento?codigo_transaccion=' + options.data.Transaccion + '&codigo_documento=' + options.data.Documento, type: 'GET',
                                headers:
                                {
                                    'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                                },
                                success: function (datos) {

                                    $('<div class="col-md-12">').dxDataGrid({
                                        columnAutoWidth: true,
                                        dataSource: datos,
                                        rowAlternationEnabled: true,
                                        showRowLines: true,
                                        showColumnLines: true,
                                        showBorders: true,
                                        allowColumnResizing: true,
                                        onCellPrepared: function (options) {
                                            var fieldData = options.value,
                                                fieldHtml = "";
                                            try {

                                                if (options.column.dataField == "IntTotal" || options.column.dataField == "IntValorUnitario") {
                                                    if (fieldData != undefined) {
                                                        var resultado = FormatoHgi.monto(fieldData, ptro_gen_valor_decimales);
                                                        options.cellElement.html(resultado);
                                                    }
                                                }
                                            } catch (err) {
                                            }

                                        },
                                        columns: [
                                        {
                                            dataField: "StrProducto",
                                            caption: "Codigo Producto",
                                        },
                                        {
                                            dataField: "StrDescripcion",
                                            caption: "Producto",
                                        },
                                        {
                                            dataField: "IntCantidad",
                                            caption: "Cantidad",
                                        },
                                        {
                                            dataField: "IntValorUnitario",
                                            caption: "Valor Unitario",
                                        },
                                         {
                                             dataField: "IntTotal",
                                             caption: "Total",
                                         },
                                        ],
                                        summary: {
                                            totalItems: [{
                                                column: 'IntCantidad',
                                                summaryType: 'sum',
                                                displayFormat: " {0}  ",
                                                //valueFormat: "currency"
                                            }, {
                                                column: 'IntTotal',
                                                summaryType: 'sum',
                                                //displayFormat: " {0}  ",
                                                customizeText(itemInfo) {
                                                    return FormatoHgi.monto(itemInfo.value, ptro_gen_valor_decimales);
                                                },
                                            }],
                                        },
                                    }).appendTo(container);
                                }
                            });


                        },
                    },
                });
            }
        });
    }

});