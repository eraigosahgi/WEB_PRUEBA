app.controller('GestionTemporalesController', function GestionTemporalesController($scope, $rootScope, $location, SrvComboTabla, SrvListaGenerica, SrvOpcionesPorUsuario, SrvGestionTemporales) {
    var lista_temporales_eliminar = [];
    var temporalesSeleccionados = new Set();

    SrvOpcionesPorUsuario.ConsultarPorCodigo('2640620').then(function (resp) {
        permisosUsuario = resp;
        // Validar si se obtuvieron permisos del usuario
        if (permisosUsuario && permisosUsuario.length > 0) {
            $("#GestionTemporales_DocPendientes").dxDataGrid({
                dataSource: DevExpress.data.AspNet.createStore({
                    key: 'IdSeguridad',
                    loadUrl: sessionStorage.getItem("RutaServicios") + '/api/GestionTemporales/ConsultarNew',
                    loadParams: { select: "[ 'IdSeguridad', 'IntTransaccion', 'IntDocumento', 'StrTercero', 'DatFecha', 'IntValor', 'StrUsuarioGra', 'IntCaja']" },
                    onBeforeSend: function (method, ajaxOptions) {

                        const filtros = [
                            ["IntDocumento", "<", 0],
                        ];

                        if (ajaxOptions.data.sort == '[{"selector":"IdSeguridad","desc":false}]') {
                            ajaxOptions.data.sort = "[{ 'selector': 'DatFecha', 'desc': true }]";
                        };

                        if (ajaxOptions.data.filter != '' && ajaxOptions.data.filter != undefined) {
                            filtros.push("and");
                            filtros.push(JSON.parse(ajaxOptions.data.filter));
                            ajaxOptions.data.filter = JSON.stringify(filtros);
                        } else {
                            ajaxOptions.data.filter = JSON.stringify(filtros);
                        }

                        ajaxOptions.headers = {
                            'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                        };
                    }
                }),
                filterRow: {
                    visible: true,
                },
                headerFilter: {
                    visible: true
                },
                paging: {
                    enabled: true,
                    pageSize: 20
                },
                pager: {
                    showPageSizeSelector: true,
                    allowedPageSizes: [10, 15, 20],
                    showInfo: true,
                    showNavigationButtons: true,
                    showPageSizeSelector: true,
                    visible: true
                },
                rowAlternationEnabled: true,
                remoteOperations: true,
                showRowLines: true,
                showColumnLines: true,
                showBorders: true,
                focusedRowEnabled: true,
                allowColumnResizing: true,
                repaintChangesOnly: true,
                keyExpr: "IdSeguridad",
                onToolbarPreparing: function (e) {
                    e.toolbarOptions.items.unshift({
                        location: "after",
                        template() {
                            return $('<div id="BtnGestionTemporales_Eliminar">')
                        },
                    },
                    {
                        location: "after",
                        widget: "dxButton",
                        options: {
                            icon: "refresh", elementAttr: { title: "Actualizar" },
                            onClick: function () {
                                $("#GestionTemporales_DocPendientes").dxDataGrid("instance").refresh();
                            }
                        }
                    })
                },
                columns: [
                    {
                        caption: "Seleccionar",
                        width: 'auto',
                        alignment: 'center',
                        visible: permisosUsuario[0].Eliminar,
                        cellTemplate: function (container, options) {
                            const gridInstance = $("#GestionTemporales_DocPendientes").dxDataGrid("instance");
                            const guid = options.data.IdSeguridad;
                            const estaSeleccionado = temporalesSeleccionados.has(guid);

                            $('<div id="chkGesTemp_' + options.rowIndex + '"></div>').dxCheckBox({
                                name: "chkGesTemp_" + options.rowIndex,
                                value: estaSeleccionado,
                                onValueChanged: function (e) {
                                    if (e.value) {
                                        temporalesSeleccionados.add(guid);
                                    } else {
                                        temporalesSeleccionados.delete(guid);
                                    }
                                    validarSeleccion_Temporales();
                                }
                            })
                                .appendTo(container);
                        },
                    },
                    {
                        dataField: "IntTransaccion",
                        caption: "Transacción",
                        lookup: {
                            dataSource: DevExpress.data.AspNet.createStore({
                                key: 'IntIdTransaccion',
                                loadUrl: sessionStorage.getItem("RutaServicios") + '/api/Transacciones/ConsultarNew',
                                loadParams: { select: "[ 'IntIdTransaccion','StrDescripcion']" },
                                onBeforeSend(method, ajaxOptions) {
                                    ajaxOptions.headers = {
                                        'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                                    };
                                },
                            }),
                            valueExpr: 'IntIdTransaccion',
                            searchExpr: ['IntIdTransaccion', 'StrDescripcion'],
                            displayExpr: function (item) {
                                if (!item) {
                                    return '';
                                }

                                return `${item.IntIdTransaccion} - ${item.StrDescripcion}`;
                            },
                        },
                    },
                    {
                        dataField: "IntDocumento",
                        caption: "Temporal",
                        alignment: "center",
                        width: 100
                    },
                    {
                        dataField: "StrTercero",
                        caption: "Tercero",
                        lookup: {
                            dataSource: DevExpress.data.AspNet.createStore({
                                key: 'StrIdTercero',
                                loadUrl: sessionStorage.getItem("RutaServicios") + '/api/Terceros/ConsultarNew',
                                loadParams: { select: "[ 'StrIdTercero','StrNombre']" },
                                onBeforeSend(method, ajaxOptions) {
                                    ajaxOptions.headers = {
                                        'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                                    };
                                },
                            }),
                            valueExpr: 'StrIdTercero',
                            searchExpr: ['StrIdTercero', 'StrNombre'],
                            displayExpr: function (item) {
                                if (!item) {
                                    return '';
                                }

                                return `${item.StrIdTercero} - ${item.StrNombre}`;
                            },
                        },
                    },
                    {
                        dataField: "DatFecha",
                        caption: "Fecha",
                        dataType: "date",
                        format: "yyyy-MM-dd",
                        alignment: "center",
                        width: 100
                    },
                    {
                        dataField: "IntValor",
                        caption: "Valor",
                        format: {
                            type: "fixedPoint",
                            precision: ptro_gen_valor_decimales,
                        },
                    },
                    {
                        dataField: "StrUsuarioGra",
                        caption: "Usuario",
                    },
                    {
                        dataField: "IntCaja",
                        caption: "Caja",
                    },
                    {
                        caption: "Eliminar",
                        visible: permisosUsuario[0].Eliminar,
                        width: "60px",
                        alignment: "center",
                        cellTemplate: function (container, options) {
                            $("<div>")
                                .append(
                                    $('<a style="margin-top:10px;" title="Eliminar Documento" class="dx-link dx-link-trash dx-icon-trash"></a>;').dxButton({
                                        onClick: function () {
                                            SrvGestionTemporales.Eliminar(options.data.IdSeguridad).then(function () {
                                                $("#GestionTemporales_DocPendientes").dxDataGrid("instance").refresh();
                                                temporalesSeleccionados = new Set();
                                                lista_temporales_eliminar = [];
                                                $("#BtnGestionTemporales_Eliminar").dxButton("instance").option("visible", false);
                                            })
                                        }
                                    }).removeClass("dx-button dx-button-normal dx-widget")
                                ).append($(""))
                                .appendTo(container);
                        }
                    },

                ],
            });

            function validarSeleccion_Temporales() {
                var gridInstance = $("#GestionTemporales_DocPendientes").dxDataGrid("instance");
                var data = gridInstance.getDataSource().items();
                lista_temporales_eliminar = [];

                for (var i = 0; i < data.length; i++) {

                    var valor = $("#chkGesTemp_" + i).dxCheckBox("instance").option().value;

                    if (valor) {
                        lista_temporales_eliminar.push(data[i]);
                    }
                }

                if (lista_temporales_eliminar.length > 0) {
                    $("#BtnGestionTemporales_Eliminar").dxButton("instance").option("visible", true);
                } else {
                    $("#BtnGestionTemporales_Eliminar").dxButton("instance").option("visible", false);
                }
            }

            $("#BtnGestionTemporales_Eliminar").dxButton({
                icon: "trash",
                text: "Eliminar Seleccionados",
                visible: false,
                onClick: function (e) {
                    SrvGestionTemporales.EliminarMultiple(lista_temporales_eliminar).then(function () { 
                        $("#GestionTemporales_DocPendientes").dxDataGrid("instance").refresh();
                        lista_temporales_eliminar = [];
                        $("#BtnGestionTemporales_Eliminar").dxButton("instance").option("visible", false);
                    })
                }
            });
        }
    });
});