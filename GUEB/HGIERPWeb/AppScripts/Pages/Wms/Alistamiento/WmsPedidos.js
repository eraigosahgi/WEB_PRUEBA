let data_grid;
app.controller('ConsultaWmsPedidosController', function ConsultaWmsPedidosController($scope, $rootScope, $location, SrvProductos) {

    let index = 100;
    let url = "/api/Transacciones/ObtenerLista?valida_pv=false";
    let codigo = "IntIdTransaccion";
    let descripcion = "StrDescripcion";
    let titulo = "Transacción";
    $('#WmsPedidos_Transaccion').dxLookup({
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
        $('#WmsPedidos_Bodega').dxLookup({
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
        $('#WmsPedidos_ParametroDoc1').dxLookup({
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



    //ParametroDoc1 Asignacion
    function llenarAsignarParametroDoc1() {
        let url = "/api/DocParametro1/ConsultarNew?valida_permiso=false";
        let codigo = "StrIdCodigo";
        let descripcion = "StrDescripcion";
        let titulo = "DocParametro1";
        $('#WmsPedidos_Asignar_ParametroDoc1').dxLookup({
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
                if ($('#gridWmsPedidos').dxDataGrid("instance").getSelectedRowsData().length > 0) {
                    if (e.value != null) {
                        $("#WmsPedidos_Actualizar").dxButton({ visible: true });
                    } else {
                        $("#WmsPedidos_Actualizar").dxButton({ visible: false });
                    }
                } else {
                    $("#WmsPedidos_Actualizar").dxButton({ visible: false });
                }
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
    llenarAsignarParametroDoc1();



    //ParametroDoc1 Asignacion
    function llenarAsignarTransportador() {
        let url = "/api/Transportadores/ConsultarNew?valida_permiso=false";
        let codigo = "StrIdTransportador";
        let descripcion = "StrDescripcion";
        let titulo = "Transportador";
        $('#WmsPedidos_Asignar_Transportador').dxLookup({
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
                if ($('#gridWmsPedidos').dxDataGrid("instance").getSelectedRowsData().length > 0) {
                    if (e.value != null) {
                        $("#WmsPedidos_Actualizar").dxButton({ visible: true });
                    } else {
                        $("#WmsPedidos_Actualizar").dxButton({ visible: false });
                    }
                } else {
                    $("#WmsPedidos_Actualizar").dxButton({ visible: false });
                }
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
    llenarAsignarTransportador();


    //Tercero
    function llenarTercero() {
        let url = "/api/Terceros/Obtener?valida_permiso=false";
        let codigo = "StrIdTercero";
        let descripcion = "StrNombre";
        let titulo = "Tercero";
        $('#WmsPedidos_Tercero').dxLookup({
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

    ////Dependencia
    //function llenarDependencia() {
    //    let url = "/api/Terceros/Obtener?valida_permiso=false";
    //    let codigo = "StrIdTercero";
    //    let descripcion = "StrNombre";
    //    let titulo = "Tercero";
    //    $('#WmsPedidos_Dependencia').dxLookup({
    //        tabIndex: index,
    //        //*****************************************************************
    //        dataSource: DevExpress.data.AspNet.createStore({
    //            key: codigo,
    //            loadUrl: sessionStorage.getItem("RutaServicios") + url,
    //            loadParams: { select: "[ '" + codigo + "','" + descripcion + "']" },
    //            onBeforeSend: function (method, ajaxOptions) {
    //                ajaxOptions.headers = {
    //                    'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
    //                };
    //            }
    //        }),
    //        //*****************************************************************		
    //        searchExpr: [codigo, descripcion],
    //        valueExpr: codigo,
    //        displayExpr: descripcion,
    //        showPopupTitle: false,
    //        placeholder: "Seleccionar " + titulo,
    //        useNativeScrolling: true,
    //        cancelButtonText: "Cancelar",
    //        showClearButton: true,
    //        dropDownOptions: {
    //            hideOnOutsideClick: true,
    //            showTitle: true,
    //        },
    //        onValueChanged: function (e) {
    //            ObtenerPedidosPendientes();
    //        },
    //        fieldTemplate: function (datos) {
    //            try {
    //                return datos[descripcion];
    //            } catch (e) {

    //            }
    //        },
    //        itemTemplate: function (datos) {

    //            return datos[codigo] + ' - ' + datos[descripcion];
    //        },

    //    });

    //}
    //llenarDependencia();


    ////Sector
    //function llenarSector() {
    //    let url = "/api/Sectores/ConsultarNew?valida_permiso=false";
    //    let codigo = "StrIdSector";
    //    let descripcion = "StrDescripcion";
    //    let titulo = "Sector";
    //    $('#WmsPedidos_Sector').dxLookup({
    //        tabIndex: index,
    //        //*****************************************************************
    //        dataSource: DevExpress.data.AspNet.createStore({
    //            key: codigo,
    //            loadUrl: sessionStorage.getItem("RutaServicios") + url,
    //            loadParams: { select: "[ '" + codigo + "','" + descripcion + "']" },
    //            onBeforeSend: function (method, ajaxOptions) {
    //                ajaxOptions.headers = {
    //                    'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
    //                };
    //            }
    //        }),
    //        //*****************************************************************		
    //        searchExpr: [codigo, descripcion],
    //        valueExpr: codigo,
    //        displayExpr: descripcion,
    //        showPopupTitle: false,
    //        placeholder: "Seleccionar " + titulo,
    //        useNativeScrolling: true,
    //        cancelButtonText: "Cancelar",
    //        showClearButton: true,
    //        dropDownOptions: {
    //            hideOnOutsideClick: true,
    //            showTitle: true,
    //        },
    //        onValueChanged: function (e) {
    //            ObtenerPedidosPendientes();
    //        },
    //        fieldTemplate: function (datos) {
    //            try {
    //                return datos[descripcion];
    //            } catch (e) {

    //            }
    //        },
    //        itemTemplate: function (datos) {

    //            return datos[codigo] + ' - ' + datos[descripcion];
    //        },

    //    });

    //}
    //llenarSector();

    //$("#WmsPedidos_Marcar_Todos").dxCheckBox({
    //    value: false,
    //    tabIndex: 101,
    //    //accessKey: "txtDocumento_Cartera",
    //    text: 'Marcar Todos',
    //    iconSize: 20,
    //    //onKeyDown: function (data) {
    //    //    if (data.key == "Enter") {
    //    //        TeclaEnterDocumento("txtDocumento_Cartera");
    //    //    }
    //    //},
    //    //onValueChanged: function (e) {
    //    //    ConfigurarIndexDocumento();
    //    //    $("#txtDocumento_Fecha_Vence").dxDateBox({ visible: e.value })
    //    //}
    //});

    $("#WmsPedidos_Aprobar").dxButton({
        icon: 'check',
        visible: false,
        text: "Aprobar",
        type: "success",
        onClick: function (e) {
            AprobarPedidos();
        }
    });

    $("#WmsPedidos_Consultar").dxButton({
        icon: 'find',
        visible: true,
        text: "Consultar",
        type: "success",
        onClick: function (e) {

            ObtenerPedidosPendientes();
        }
    });


    $("#WmsPedidos_Actualizar").dxButton({
        icon: 'save',
        visible: false,
        text: "Actualizar",
        type: "success",
        onClick: function (e) {
            ActualizarRuta($('#gridWmsPedidos').dxDataGrid("instance").getSelectedRowsData(), $('#WmsPedidos_Asignar_ParametroDoc1').dxLookup("instance").option().value, true, $('#WmsPedidos_Asignar_Transportador').dxLookup("instance").option().value);

        }
    });

    function ObtenerPedidosPendientes() {

        $("#WmsPedidos_Consultar").dxButton({ visible: false });

        let filtros = {
            transaccion: $('#WmsPedidos_Transaccion').dxLookup("instance").option().value,
            bodega: $('#WmsPedidos_Bodega').dxLookup("instance").option().value,
            parametrodoc1: $('#WmsPedidos_ParametroDoc1').dxLookup("instance").option().value,
            tercero: $('#WmsPedidos_Tercero').dxLookup("instance").option().value,
            //dependencia: $('#WmsPedidos_Dependencia').dxLookup("instance").option().value,
            //sector: $('#WmsPedidos_Sector').dxLookup("instance").option().value,
            proceso: 2
        }
        $('#wait').show();
        $.ajax({
            url: sessionStorage.getItem("RutaServicios") + '/api/WMS/ObtenerPedidosPendientes',
            type: 'POST',
            data: filtros,
            headers:
            {
                'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
            },
            success: function (datos) {
                $('#wait').hide();
                data_grid = datos;
                $('#WMS_pnl_ruta').show();

                $('#gridWmsPedidos').dxDataGrid({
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
                            $("#WmsPedidos_Aprobar").dxButton({ visible: true });

                            if (data.length > 1) {
                                let valor = $('#WmsPedidos_Asignar_ParametroDoc1').dxLookup("instance").option().value;
                                if (valor != '' && valor != null) {
                                    $("#WmsPedidos_Actualizar").dxButton({ visible: true });
                                } else {
                                    $("#WmsPedidos_Actualizar").dxButton({ visible: false });
                                }
                            } else {
                                $("#WmsPedidos_Actualizar").dxButton({ visible: false });
                            }
                        } else {
                            $("#WmsPedidos_Aprobar").dxButton({ visible: false });
                            $("#WmsPedidos_Actualizar").dxButton({ visible: false });
                        }
                    },
                    onToolbarPreparing: function (e) {
                        var dataGrid = e.component;
                        e.toolbarOptions.items.unshift({
                            location: "after",
                            widget: "dxButton",
                            options: {
                                icon: "find",
                                text: 'Agrupar Productos',
                                elementAttr: {
                                    title: "Consultar"
                                },
                                onClick: function () {
                                    ObtenerProductosAgrupados();
                                }
                            }
                        })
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
                        caption: "Fecha",
                        dataType: "date",
                        format: "yyyy-MM-dd",
                    },
                    {
                        dataField: "Vence",
                        caption: "Vence",
                        dataType: "date",
                        format: "yyyy-MM-dd",
                    },
                    {
                        dataField: "VrDocumento",
                        caption: "Valor",
                    },
                    {
                        dataField: "StrParametroDoc",
                        caption: "Ruta",
                        cellTemplate: function (container, options) {
                            $('<div id="WmsPedidos_Ruta_' + options.data.Documento + '"></div>').dxLookup({
                                dataSource: DevExpress.data.AspNet.createStore({
                                    key: 'StrIdCodigo',
                                    loadUrl: sessionStorage.getItem("RutaServicios") + '/api/DocParametro1/ConsultarNew?valida_permiso=false',
                                    onBeforeSend: function (method, ajaxOptions) {
                                        ajaxOptions.headers = {
                                            'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                                        };
                                    }
                                }),
                                value: options.data.StrParametroDoc,
                                inputAttr: {
                                    id: "WmsPedidos_Ruta_cursor_" + options.data.Documento,
                                },
                                valueExpr: 'StrIdCodigo',
                                displayExpr: 'StrDescripcion',
                                onValueChanged: function (e) {
                                    $("#WmsPedidos_Ruta_Boton_" + options.data.Documento).dxButton({ visible: true });
                                },
                            }).appendTo(container);
                        }
                    },
                    {
                        dataField: "StrTransportador",
                        caption: "Transportador",
                        cellTemplate: function (container, options) {
                            $('<div id="WmsPedidos_Transportador_' + options.data.Documento + '"></div>').dxLookup({
                                dataSource: DevExpress.data.AspNet.createStore({
                                    key: 'StrIdTransportador',
                                    loadUrl: sessionStorage.getItem("RutaServicios") + '/api/Transportadores/ConsultarNew?valida_permiso=false',
                                    onBeforeSend: function (method, ajaxOptions) {
                                        ajaxOptions.headers = {
                                            'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                                        };
                                    }
                                }),
                                value: options.data.StrTransportador,
                                inputAttr: {
                                    id: "WmsPedidos_Transportador_cursor_" + options.data.Documento,
                                },
                                valueExpr: 'StrIdTransportador',
                                displayExpr: 'StrDescripcion',
                                onValueChanged: function (e) {
                                    $("#WmsPedidos_Ruta_Boton_" + options.data.Documento).dxButton({ visible: true });
                                },
                            }).appendTo(container);
                        }
                    },
                    {
                        caption: "",
                        cellTemplate: function (container, options) {
                            $("<div id='WmsPedidos_Ruta_Boton_" + options.data.Documento + "'></div>").dxButton({
                                visible: false,
                                text: "Actualizar Ruta",
                                icon: 'save',
                                type: "success",
                                name: "WmsPedidos_Ruta_Boton_" + options.data.Documento,
                                id: "WmsPedidos_Ruta_Boton_" + options.data.Documento,
                                inputAttr: {
                                    id: "WmsPedidos_Ruta_Boton_" + options.data.Documento,
                                    style: "width: 100%; text-align:center;",
                                },
                                onClick: function (e) {
                                    ActualizarRuta(options.data, $('#WmsPedidos_Ruta_' + options.data.Documento).dxLookup("instance").option().value, false, $('#WmsPedidos_Transportador_' + options.data.Documento).dxLookup("instance").option().value);
                                    $("#WmsPedidos_Ruta_Boton_" + options.data.Documento).dxButton({ visible: false });
                                }
                            }).appendTo(container);
                        }
                    }
                    ],
                    masterDetail: {
                        enabled: true,
                        template(container, options) {
                            var data_maestra = options;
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

                                                if (options.column.dataField == "IntTotal" || options.column.dataField == "IntValorUnitario" || options.column.dataField == "IntCantidad") {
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
                                            dataField: "IntBodega",
                                            caption: "Bodega",
                                            width: '150px',
                                            cellTemplate: function (container, options) {
                                                $('<div id="WmsPedidos_Detalle_Bodega_' + options.data.IdSeguridad + '"></div>').dxLookup({
                                                    dataSource: DevExpress.data.AspNet.createStore({
                                                        key: 'IntIdBodega',
                                                        loadUrl: sessionStorage.getItem("RutaServicios") + '/api/Bodegas/ObtenerLista',
                                                        onBeforeSend: function (method, ajaxOptions) {
                                                            ajaxOptions.headers = {
                                                                'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                                                            };
                                                        }
                                                    }),
                                                    value: options.data.IntBodega,
                                                    inputAttr: {
                                                        id: "WmsPedidos_Detalle_Bodega_cursor_" + options.data.IdSeguridad,
                                                    },
                                                    valueExpr: 'IntIdBodega',
                                                    displayExpr: 'StrBodega',
                                                    onValueChanged: function (e) {
                                                        $("#WmsPedidos_Detalle_Boton_" + options.data.IdSeguridad).dxButton({ visible: true });
                                                    },

                                                }).appendTo(container);
                                            }
                                        },
                                        {
                                            dataField: "IntCantidad",
                                            caption: "Cantidad",
                                            width: '100px',
                                        },
                                         {
                                             dataField: "existencia",
                                             caption: "Saldo",
                                             width: '150px',
                                             cellTemplate: function (container, options) {


                                                 $("<div id='WmsPedidos_Detalle_Existencia_" + options.data.IdSeguridad + "'></div>").dxNumberBox({
                                                     value: options.data.existencia,
                                                     readOnly: true,
                                                     format: {
                                                         type: "fixedPoint",
                                                         precision: ptro_gen_valor_decimales
                                                     },
                                                     buttons: [{
                                                         name: id = "WmsPedidos_Detalle_Existencia_Cursor" + options.data.IdSeguridad,
                                                         location: 'after',
                                                         options: {
                                                             readOnly: false,
                                                             disabled: false,
                                                             icon: 'find',
                                                             //type: 'default',
                                                             onClick() {
                                                                 ObtenerBodegasXProducto(options.data.StrProducto, options.data.IdSeguridad);
                                                             },
                                                         },
                                                     }],
                                                 }).appendTo(container);
                                             }
                                         },
                                         {
                                             dataField: "IntCantidadDoc",
                                             caption: "Cantidad a Despachar",
                                             width: '100px',
                                             cellTemplate: function (container, options) {
                                                 let color = "";
                                                 if (options.data.existencia >= options.data.IntCantidadDoc) {
                                                     color = "background-color: white; color:black; text-align:right;";
                                                 } else {
                                                     color = "background-color: red; color:white; text-align:right;";
                                                 }
                                                 $("<div id='WmsPedidos_Detalle_Cantidad_" + options.data.IdSeguridad + "'></div>").dxNumberBox({
                                                     value: options.data.IntCantidadDoc,
                                                     inputAttr: {
                                                         style: color
                                                     },
                                                     format: {
                                                         type: "fixedPoint",
                                                         precision: ptro_gen_valor_decimales
                                                     },
                                                     onValueChanged: function (e) {
                                                         $("#WmsPedidos_Detalle_Boton_" + options.data.IdSeguridad).dxButton({ visible: true });
                                                     },
                                                     onKeyDown: function (data) {
                                                         if (data.event.key == "Enter") {
                                                             $('#WmsPedidos_Detalle_Boton_' + options.data.IdSeguridad).focus();
                                                         }
                                                     }
                                                 }).appendTo(container);
                                             }
                                         },
                                        {
                                            dataField: "IntValorUnitario",
                                            caption: "Valor Unitario",
                                        },
                                         {
                                             dataField: "IntTotal",
                                             caption: "Total",
                                         },
                                         {
                                             dataField: "StrDescripcion1",
                                             caption: "Descripcion1",
                                         },                                         
                                         {
                                             dataField: "StrUbicacion",
                                             caption: "Ubicación",
                                             width: '150px',
                                             cellTemplate: function (container, options) {
                                                 $('<div id="WmsPedidos_Detalle_Ubicacion_' + options.data.IdSeguridad + '"></div>').dxLookup({
                                                     dataSource: DevExpress.data.AspNet.createStore({
                                                         key: 'StrIdUbicacion',
                                                         loadUrl: sessionStorage.getItem("RutaServicios") + '/api/Ubicaciones/ConsultarNew?valida_permiso=false',
                                                         onBeforeSend: function (method, ajaxOptions) {
                                                             ajaxOptions.headers = {
                                                                 'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                                                             };
                                                         }
                                                     }),
                                                     value: options.data.StrUbicacion,
                                                     inputAttr: {
                                                         id: "WmsPedidos_Detalle_Ubicacion_cursor_" + options.data.IdSeguridad,
                                                     },
                                                     valueExpr: 'StrIdUbicacion',
                                                     displayExpr: 'StrDescripcion',
                                                     onValueChanged: function (e) {
                                                         $("#WmsPedidos_Detalle_Boton_" + options.data.IdSeguridad).dxButton({ visible: true });
                                                     },

                                                 }).appendTo(container);
                                             }
                                         },
                                          {
                                              caption: "Gestión",
                                              width: '120px',
                                              cellTemplate: function (container, options) {
                                                  $("<div id='WmsPedidos_Detalle_Boton_" + options.data.IdSeguridad + "'></div>").dxButton({
                                                      visible: false,
                                                      text: "Actualizar",
                                                      icon: 'save',
                                                      type: "success",
                                                      name: "WmsPedidos_Ruta_Boton_" + options.data.IdSeguridad,
                                                      id: "WmsPedidos_Ruta_Boton_" + options.data.IdSeguridad,
                                                      inputAttr: {
                                                          id: "WmsPedidos_Ruta_Boton_" + options.data.IdSeguridad,
                                                          style: "width: 100%; text-align:center;",
                                                      },
                                                      onClick: function (e) {
                                                          options.data.IntBodega = $('#WmsPedidos_Detalle_Bodega_' + options.data.IdSeguridad).dxLookup("instance").option().value;
                                                          options.data.IntCantidadDoc = $('#WmsPedidos_Detalle_Cantidad_' + options.data.IdSeguridad).dxNumberBox("instance").option().value;
                                                          options.data.StrUbicacion = $('#WmsPedidos_Detalle_Ubicacion_' + options.data.IdSeguridad).dxLookup("instance").option().value;
                                                          ActualizarBodegaProducto(options.data);
                                                      }
                                                  }).appendTo(container);
                                              }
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



    function ObtenerBodegasXProducto(idProducto, IdSeguridad) {
        Saldos_Storage = [];

        SrvProductos.ObtenerSaldos(idProducto).then(function (response) {

            abrirModal('modal_ExistenciaBodega');

            //Cargar Grid gridProductos
            $("#gridWmsPedidosBodegas").dxDataGrid({
                dataSource: response,
                allowColumnReordering: true,
                allowColumnResizing: true,
                columnAutoWidth: true,
                rowAlternationEnabled: true,
                showRowLines: true,
                showColumnLines: true,
                showBorders: true,
                filterRow: {
                    visible: true,
                    applyFilter: "auto"
                },
                headerFilter: {
                    visible: true
                },
                paging: {
                    pageSize: 5
                },
                pager: {
                    showPageSizeSelector: true,
                    allowedPageSizes: [5, 10, 20],
                    showInfo: true
                },

                onCellPrepared: function (options) {
                    var fieldData = options.value,
                    fieldHtml = "";
                    try {

                        if (options.column.dataField == "Saldo" || options.column.dataField == "Costo") {
                            if (fieldData != undefined) {
                                var resultado = FormatoHgi.monto(fieldData, ptro_gen_valor_decimales);
                                options.cellElement.html(resultado);
                            }
                        }
                    } catch (error) {
                    }

                },
                onToolbarPreparing: function (e) {
                    var dataGrid = e.component;

                    e.toolbarOptions.items.unshift({

                        location: "after",
                        widget: "dxButton",
                        options: {
                            icon: "refresh", elementAttr: { title: "Actualizar" },
                            onClick: function () {
                                ObtenerSaldos(idProducto);
                            }
                        }
                    })
                },
                columns: [
                {
                    caption: "Empresa",
                    dataField: "Empresa",
                    visible: false
                },
                {
                    caption: "Bodega",
                    dataField: "Bodega",
                    cellTemplate: function (container, options) {
                        $('<div id="WmsPedidos_Ruta_' + options.data.IdSeguridad + '"></div>').dxLookup({
                            dataSource: DevExpress.data.AspNet.createStore({
                                key: 'IntIdBodega',
                                loadUrl: sessionStorage.getItem("RutaServicios") + '/api/Bodegas/ObtenerLista',
                                onBeforeSend: function (method, ajaxOptions) {
                                    ajaxOptions.headers = {
                                        'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                                    };
                                }
                            }),
                            readOnly: true,
                            value: options.data.Bodega,
                            valueExpr: 'IntIdBodega',
                            displayExpr: 'StrBodega',
                            fieldTemplate: function (datos) {
                                try {
                                    return datos.IntIdBodega + ' - ' + datos.StrBodega;
                                } catch (e) {

                                }
                            },
                            itemTemplate: function (datos) {

                                return datos.IntIdBodega + ' - ' + datos.StrBodega;
                            },
                        }).appendTo(container);
                    }
                }
                    //{
                    //    caption: ptro_gen_StrNombreLote,
                    //    dataField: "Lote",
                    //    visible: (ptro_gen_IntInventarioLote == 1) ? true : false
                    //},
                    //{
                    //    caption: ptro_gen_StrInvDesTalla,
                    //    dataField: "Talla",
                    //    visible: (ptro_gen_IntInvTalla == 1) ? true : false
                    //},
                    //{
                    //    caption: ptro_gen_StrInvDesColor,
                    //    dataField: "Color",
                    //    visible: (ptro_gen_IntInvColor == 1) ? true : false
                    //},
                ,
                {
                    caption: "Saldo",
                    dataField: "Saldo",
                },
                //{
                //    caption: "Costo",
                //    dataField: "Costo",
                //    //visible: costo
                //},
                //{
                //	caption: "Ubicacion",
                //	dataField: "Ubicacion",
                //}
                 {
                     caption: "",
                     width: 'auto',
                     cellTemplate: function (container, options) {
                         $("<div id='WmsPedidos_Bodega_Boton_" + options.data.Bodega + "'></div>").dxButton({
                             visible: true,
                             icon: 'check',
                             type: "default",
                             name: "WmsPedidos_Bodega_Boton_" + options.data.Bodega,
                             id: "WmsPedidos_Bodega_Boton_" + options.data.Bodega,
                             inputAttr: {
                                 id: "WmsPedidos_Bodega_Boton_" + options.data.Bodega,
                                 style: "width: 100%; text-align:center;",
                             },
                             onClick: function (e) {
                                 $('#WmsPedidos_Ruta_' + IdSeguridad).dxLookup({ value: options.data.Bodega });
                                 $("#WmsPedidos_Detalle_Existencia_" + IdSeguridad).dxNumberBox({ value: options.data.Saldo });
                                 cerrarModal('modal_ExistenciaBodega');
                             }
                         }).appendTo(container);
                     }
                 }
                ]

            });


        });

    }


    function ObtenerProductosAgrupados() {

        window.jsPDF = window.jspdf.jsPDF;

        let data_consulta = [];
        data_grid.forEach(function (d) {

            documentos = {
                Transaccion: d.Transaccion,
                Documento: d.Documento
            }

            data_consulta.push(documentos);
        });

        $('#wait').show();
        $.ajax({
            url: sessionStorage.getItem("RutaServicios") + '/api/WMS/ConsultarProductosAgrupados',
            type: 'POST',
            contentType: 'application/json',
            data: JSON.stringify(data_consulta),
            headers:
            {
                'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
            },
            success: function (datos) {
                $('#wait').hide();
                $('#gridWmsPedidosProductosAgrupados').dxDataGrid({
                    columnAutoWidth: true,
                    dataSource: datos,
                    rowAlternationEnabled: true,
                    showRowLines: true,
                    showColumnLines: true,
                    showBorders: true,
                    allowColumnResizing: true,
                    onToolbarPreparing: function (e) {
                        var dataGrid = e.component;

                        e.toolbarOptions.items.unshift({

                            location: "after",
                            widget: "dxButton",
                            title: 'Exportar a Excel',
                            cssClass: 'custom-icon-size',
                            options: {
                                icon: "xlsxfile",
                                title: 'Exportar a Excel',
                                elementAttr: {
                                    title: "Exportar a Excel"
                                },
                                onClick: function () {
                                    const dataGrid1 = $('#gridWmsPedidosProductosAgrupados').dxDataGrid('instance');
                                    const workbook = new ExcelJS.Workbook();
                                    const worksheet = workbook.addWorksheet('Informe');

                                    DevExpress.excelExporter.exportDataGrid({
                                        component: dataGrid1,
                                        worksheet,
                                        autoFilterEnabled: true,
                                    }).then(() => {
                                        workbook.xlsx.writeBuffer().then((buffer) => {
                                            saveAs(new Blob([buffer], { type: 'application/octet-stream' }), 'Informe.xlsx');
                                        });
                                    });
                                }
                            }
                        },
                        {
                            location: "after",
                            widget: "dxButton",
                            cssClass: 'custom-icon-size',
                            options: {
                                icon: "pdffile",
                                title: 'Exportar a PDF',
                                elementAttr: {
                                    title: "Exportar a PDF"
                                },
                                onClick: function () {
                                    const dataGrid1 = $('#gridWmsPedidosProductosAgrupados').dxDataGrid('instance');
                                    const doc = new jsPDF();

                                    DevExpress.pdfExporter.exportDataGrid({
                                        jsPDFDocument: doc,
                                        component: dataGrid1,
                                        indent: 5,
                                    }).then(() => {
                                        doc.save('Informe.pdf');
                                    });
                                }
                            }
                        })
                    },
                    onCellPrepared: function (options) {
                        var fieldData = options.value,
                            fieldHtml = "";
                        try {

                            if (options.column.dataField == "Saldo") {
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
                        dataField: "Producto",
                        caption: "Producto",
                        lookup: {
                            dataSource: DevExpress.data.AspNet.createStore({
                                key: 'StrIdProducto',
                                loadUrl: sessionStorage.getItem("RutaServicios") + '/api/Productos/Obtener?valida_permiso=false',
                                onBeforeSend(method, ajaxOptions) {
                                    ajaxOptions.headers = {
                                        'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                                    };
                                },
                            }),
                            valueExpr: 'StrIdProducto',
                            displayExpr: 'StrDescripcion'
                        },
                    },
                    {
                        dataField: "Bodega",
                        caption: "Bodega",
                        width: '150px',
                        cellTemplate: function (container, options) {
                            $('<div id="WmsPedidos_Agrupados_' + options.data.IdSeguridad + '"></div>').dxLookup({
                                dataSource: DevExpress.data.AspNet.createStore({
                                    key: 'IntIdBodega',
                                    loadUrl: sessionStorage.getItem("RutaServicios") + '/api/Bodegas/ObtenerLista',
                                    onBeforeSend: function (method, ajaxOptions) {
                                        ajaxOptions.headers = {
                                            'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                                        };
                                    }
                                }),
                                readOnly: true,
                                value: options.data.Bodega,
                                inputAttr: {
                                    id: "WmsPedidos_Agrupados_cursor_" + options.data.IdSeguridad,
                                },
                                valueExpr: 'IntIdBodega',
                                displayExpr: 'StrBodega',
                            }).appendTo(container);
                        }
                    },
                    {
                        dataField: "Cantidad",
                        caption: "Cantidad",
                        width: '120px',
                        cellTemplate: function (container, options) {
                            let color2 = "";
                            if (options.data.Saldo >= options.data.Cantidad) {
                                color2 = "background-color: white; color:black; text-align:right;";
                            } else {
                                color2 = "background-color: red; color:white; text-align:right;";
                            }
                            $("<div id='WmsPedidos_Agrupados_Cantidad_" + options.data.IdSeguridad + "'></div>").dxNumberBox({
                                value: options.data.Cantidad,
                                readOnly: true,
                                inputAttr: {
                                    style: color2
                                },
                                format: {
                                    type: "fixedPoint",
                                    precision: ptro_gen_valor_decimales
                                },
                            }).appendTo(container);
                        }
                    },
                     {
                         dataField: "Saldo",
                         caption: "Saldo",
                         //width: '150px',
                         //cellTemplate: function (container, options) {
                         //    $("<div id='WmsPedidos_Detalle_Existencia_" + options.data.IdSeguridad + "'></div>").dxNumberBox({
                         //        value: options.data.existencia,
                         //        readOnly: true,
                         //        inputAttr: {
                         //            style: "text-align: right;",
                         //        },
                         //        format: {
                         //            type: "fixedPoint",
                         //            precision: ptro_gen_valor_decimales
                         //        },
                         //        buttons: [{
                         //            name: id = "WmsPedidos_Detalle_Existencia_Cursor" + options.data.IdSeguridad,
                         //            location: 'after',
                         //            options: {
                         //                readOnly: false,
                         //                disabled: false,
                         //                icon: 'find',
                         //                //type: 'default',
                         //                onClick() {
                         //                    ObtenerBodegasXProducto(options.data.StrProducto, options.data.IdSeguridad);
                         //                },
                         //            },
                         //        }],
                         //    }).appendTo(container);
                         //}
                     },
                    ],
                    summary: {
                        totalItems: [{
                            column: 'Cantidad',
                            summaryType: 'sum',
                            displayFormat: " {0}  ",
                            //valueFormat: "currency"
                            customizeText(itemInfo) {
                                return FormatoHgi.monto(itemInfo.value, ptro_gen_valor_decimales);
                            },
                        }, {
                            column: 'Saldo',
                            summaryType: 'sum',
                            //displayFormat: " {0}  ",
                            customizeText(itemInfo) {
                                return FormatoHgi.monto(itemInfo.value, ptro_gen_valor_decimales);
                            },
                        }],
                    },
                });
            }
        });
    }


    function ActualizarRuta(Documentos, Ruta, Actualiza_Grid, Transportador) {
        let data_consulta = [];
        try {
            Documentos.forEach(function (d) {

                documentos = {
                    IntTransaccion: d.Transaccion,
                    IntDocumento: d.Documento,
                    StrParametroDoc: Ruta,
                    StrTransportador: Transportador
                }

                data_consulta.push(documentos);
            });
        } catch (e) {
            documentos = {
                IntTransaccion: Documentos.Transaccion,
                IntDocumento: Documentos.Documento,
                StrParametroDoc: Ruta,
                StrTransportador: Transportador

            }

            data_consulta.push(documentos);
        }

        $('#wait').show();
        $.ajax({
            url: sessionStorage.getItem("RutaServicios") + '/api/WMS/ActualizarRutaDocumento',
            type: 'PUT',
            contentType: 'application/json',
            data: JSON.stringify(data_consulta),
            headers:
            {
                'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
            },
            success: function (datos) {
                $('#wait').hide();

                if (Actualiza_Grid) {
                    ObtenerPedidosPendientes();
                }

            }
        });
    }



    function ActualizarBodegaProducto(Detalle) {
        //let data_consulta = [];

        DocumentosDetalle = {
            IntTransaccion: Detalle.IntTransaccion,
            IntDocumento: Detalle.IntDocumento,
            StrProducto: Detalle.StrProducto,
            IntBodega: Detalle.IntBodega,
            IntCantidadDoc: Detalle.IntCantidadDoc,
            StrUbicacion: Detalle.StrUbicacion
        }


        $('#wait').show();
        $.ajax({
            url: sessionStorage.getItem("RutaServicios") + '/api/WMS/ActualizarBodegaDetalle',
            type: 'PUT',
            contentType: 'application/json',
            data: JSON.stringify(DocumentosDetalle),
            //data: Detalle,
            headers:
            {
                'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
            },
            success: function (datos) {
                $('#wait').hide();
                $("#WmsPedidos_Detalle_Boton_" + Detalle.IdSeguridad).dxButton({ visible: false });
                LoadSwalBasic('success', 'Notificación', 'Registro actualizado con éxito', 'btn btn-success', 'Aceptar');


                let existencia = $("#WmsPedidos_Detalle_Existencia_" + Detalle.IdSeguridad).dxNumberBox("instance").option().value;
                let cantidad = $("#WmsPedidos_Detalle_Cantidad_" + Detalle.IdSeguridad).dxNumberBox("instance").option().value;

                if (existencia > cantidad) {
                    color = "background-color: white; color:black; text-align:right;";
                } else {
                    color = "background-color: red; color:white; text-align:right;";
                }

                $("#WmsPedidos_Detalle_Cantidad_" + Detalle.IdSeguridad).dxNumberBox({
                    inputAttr: {
                        style: color
                    }
                });

            }
        });
    }




    function AprobarPedidos() {

        Documentos = $('#gridWmsPedidos').dxDataGrid("instance").getSelectedRowsData();
        let data_consulta = [];
        try {
            Documentos.forEach(function (d) {

                documentos = {
                    IntTransaccion: d.Transaccion,
                    IntDocumento: d.Documento,
                }

                data_consulta.push(documentos);
            });
        } catch (e) {
            documentos = {
                IntTransaccion: Documentos.Transaccion,
                IntDocumento: Documentos.Documento,
            }

            data_consulta.push(documentos);
        }

        $('#wait').show();
        $.ajax({
            url: sessionStorage.getItem("RutaServicios") + '/api/WMS/AprobarPedidos',
            type: 'POST',
            contentType: 'application/json',
            data: JSON.stringify(data_consulta),
            headers:
            {
                'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
            },
            success: function (datos) {
                $('#wait').hide();
                $('#WMS_pnl_ruta').show();

                if (Documentos.length > 1) {
                    LoadSwalBasic('success', 'Notificación', 'Pedidos Aprobados con éxito', 'btn btn-success', 'Aceptar');
                } else {
                    LoadSwalBasic('success', 'Notificación', 'Pedido Aprobado con éxito', 'btn btn-success', 'Aceptar');
                }

                ObtenerPedidosPendientes();

            }
        });
    }


});