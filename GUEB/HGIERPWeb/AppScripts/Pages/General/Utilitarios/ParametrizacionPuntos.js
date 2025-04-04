app.controller('ParametrizacionPuntosController', function ParametrizacionPuntosController($scope, $rootScope, $location, SrvComboTabla, SrvListaGenerica, SrvParametrizacionPuntos) {


    var Datos_IntFormapago,
		Datos_IntPuntos,
		Datos_IntValorTotal,
		Datos_IntTipo,
		Datos_IdSeguridad,
		Datos_StrLinea = "*",
		Datos_StrGrupo = "*"


    CargarListaLookup("/api/FormasPago/ConsultarNew?valida_permiso=false", "TxtPrmPuntos_FormaPago", "", "IntIdFormaPago", "StrDescripcion", 40616101);
    $("#TxtPrmPuntos_FormaPago").dxLookup({
        label: "Forma Pago",
        tabIndex: 40616101,
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        disabled: true,
        searchEnabled: true,
        onValueChanged: function (e) {
            Datos_IntFormapago = e.value;
        }

    });

    CargarListaLookup("/api/Lineas/ConsultarNew?valida_permiso=false", "TxtPrmPuntos_Linea", "", "StrIdLinea", "StrDescripcion", 40616105);
    $("#TxtPrmPuntos_Linea").dxLookup({
        label: "Linea",
        tabIndex: 40616105,
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        disabled: true,
        clearButtonText: 'Todos',
        searchEnabled: true,
        onValueChanged: function (e) {
            Datos_StrLinea = e.value;
        },
        fieldTemplate: function (datos) {
            try {
                // Mostrar texto Todos si la lista está vacía
                if (datos == null) {
                    $('#TxtPrmPuntos_Linea > div.dx-lookup-field-wrapper > div.dx-lookup-field').text('Todos');
                } else {
                    return datos.StrDescripcion;
                }
            } catch (e) { }
        },
    });

    CargarListaLookup("api/Grupos/Obtener?valida_permiso=false", "TxtPrmPuntos_Grupo", "", "StrIdGrupo", "StrDescripcion", 40616106);
    $("#TxtPrmPuntos_Grupo").dxLookup({
        label: "Grupo",
        tabIndex: 40616106,
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        disabled: true,
        clearButtonText: 'Todos',
        searchEnabled: true,
        onValueChanged: function (e) {
            Datos_StrGrupo = e.value;
        },
        fieldTemplate: function (datos) {
            try {
                // Mostrar texto Todos si la lista está vacía
                if (datos == null) {
                    $('#TxtPrmPuntos_Grupo > div.dx-lookup-field-wrapper > div.dx-lookup-field').text('Todos');
                } else {
                    return datos.StrDescripcion;
                }
            } catch (e) { }
        },
    });

    SrvParametrizacionPuntos.ObtenerPrmFormaPago(1).then(function (data) {
        Datos_IntFormapago = data.Datos[0].IntFormaPago;
        Datos_IntPuntos = data.Datos[0].IntPuntos;
        Datos_IntValorTotal = data.Datos[0].IntValorTotal;
        Datos_IntTipo = data.Datos[0].IntTipo;
        Datos_IdSeguridad = data.Datos[0].IdSeguridad;


        //BOTONES FORMULARIOS
        $("#BtnGuardarPrmPuntos").dxButton({
            tabIndex: 40616104,
            icon: 'save',
            text: "Guardar",
            type: "default",
            visible: false,
            onClick: function (e) {
                GuardarParametros();

                $("#gridPuntosProducto").dxDataGrid({
                    editing: {
                        allowUpdating: false,
                        allowAdding: false,
                        allowDeleting: false,
                    },
                });

                $("#gridPuntosFPago").dxDataGrid({
                    editing: {
                        allowUpdating: false,
                        allowAdding: false,
                        allowDeleting: false,
                    },
                });
                
            }
        });

        $("#BtnEditarPrmPuntos").dxButton({
            icon: 'edit',
            text: "Editar",
            type: "default",
            visible: data.Editar,
            onClick: function (e) {
                HabilitarCampos();

                $("#gridPuntosProducto").dxDataGrid({
                    editing: {
                        allowUpdating: true,
                        allowAdding: true,
                        allowDeleting: true,
                    },
                });

                $("#gridPuntosFPago").dxDataGrid({
                    editing: {
                        allowUpdating: true,
                        allowAdding: true,
                        allowDeleting: true,
                    },
                });

                envia_foco_al_siguiente_campo(40616100)
            }
        });

        $("#BtnConsultarPrmPuntos").dxButton({
            text: "Consultar",
            type: "default",
            tabIndex: 40616107,
            onClick: function (e) {
                var isVisible = $("#BtnGuardarPrmPuntos").dxButton("option", "visible");

                if (isVisible) {
                    CargarGridPuntosProductos(false);
                } else {
                    CargarGridPuntosProductos(true);
                }
            }
        });

        $("#TxtPrmPuntos_FormaPago").dxLookup("option", "value", Datos_IntFormapago);
        $("#TxtPrmPuntos_Linea").dxLookup("option", "value", Datos_StrLinea);
        $("#TxtPrmPuntos_Grupo").dxLookup("option", "value", Datos_StrGrupo);

        $("#TxtPrmPuntos_Puntos").dxNumberBox({
            label: "Puntos",
            name: "TxtPrmPuntos_Puntos",
            accessKey: "TxtPrmPuntos_Puntos",
            showSpinButtons: true,
            min: 1,
            tabIndex: 40616102,
            disabled: true,
            value: Datos_IntPuntos,
            onValueChanged: function (data) {
                Datos_IntPuntos = data.value;
            },
        });

        $("#TxtPrmPuntos_ValorPuntos").dxNumberBox({
            label: "Valor de los puntos",
            name: "TxtPrmPuntos_ValorPuntos",
            accessKey: "TxtPrmPuntos_ValorPuntos",
            showSpinButtons: false,
            min: 0,
            tabIndex: 40616103,
            format: {
                type: "fixedPoint",
                precision: ptro_gen_valor_decimales
            },
            disabled: true,
            value: Datos_IntValorTotal,
            onValueChanged: function (data) {
                Datos_IntValorTotal = data.value;
            }
        });


        CargarGridPuntosProductos(true);
        CargarGridPuntosFPago(true)

    });

    function CargarGridPuntosProductos(solo_ver) {

        Datos_StrLinea = (Datos_StrLinea != null) ? Datos_StrLinea : "*";
        Datos_StrGrupo = (Datos_StrGrupo != null) ? Datos_StrGrupo : "*";

        //Grid precios
        $("#gridPuntosProducto").dxDataGrid({
            dataSource: DevExpress.data.AspNet.createStore({
                key: 'IdSeguridad',
                loadUrl: sessionStorage.getItem("RutaServicios") + 'api/PrmPuntosPorProducto/ConsultarPuntosProducto',
                insertUrl: sessionStorage.getItem("RutaServicios") + 'api/PrmPuntosPorProducto/InsertarPuntosProducto',
                updateUrl: sessionStorage.getItem("RutaServicios") + 'api/PrmPuntosPorProducto/ActualizarPuntosProducto',
                deleteUrl: sessionStorage.getItem("RutaServicios") + 'api/PrmPuntosPorProducto/EliminarPuntosProducto',
                onBeforeSend: function (method, ajaxOptions) {

                    var filtros = [];

                    if (Datos_StrLinea != "*") {
                        filtros.push(["StrLinea", "=", Datos_StrLinea]);
                    }

                    if (Datos_StrGrupo != "*") {
                        filtros.push(["StrGrupo", "=", Datos_StrGrupo]);
                    }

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
            sorting: {
                mode: 'multiple',
            },
            keyboardNavigation: {
                enterKeyAction: 'startEdit',
                enterKeyDirection: 'row',
                editOnKeyPress: true,
            },
            editing: {
                mode: "row",
                startEditAction: 'dblClick',
                allowUpdating: !solo_ver,
                allowAdding: !solo_ver,
                allowDeleting: !solo_ver,
                useIcons: true,
                newRowPosition: 'last',
                "texts": {
                    addRow: "Agregar una fila",
                    cancelAllChanges: "Descartar cambios",
                    cancelRowChanges: "Cancelar",
                    confirmDeleteMessage: "¿Está seguro que quiere eliminar este registro?",
                    deleteRow: "Eliminar",
                    editRow: "Editar",
                    saveAllChanges: "Salvar cambios",
                    saveRowChanges: "Salvar",
                    undeleteRow: "Recuperar",
                    validationCancelChanges: "Cancelar cambios"
                },
            },
            remoteOperations: true,
            allowColumnResizing: true,
            rowAlternationEnabled: true,
            showRowLines: true,
            showColumnLines: true,
            showBorders: true,
            focusedRowEnabled: true,
            key: ["IdSeguridad"],
            filterRow: {
                visible: true,
                //applyFilter: "auto"
            },
            headerFilter: {
                visible: true
            },

            // Insertar
            onRowInserted: function (e) {
                DevExpress.ui.notify("Registro guardado", 'success', 3000);
            },

            //Actualizar
            onRowUpdated: function (e) {
                DevExpress.ui.notify("Registro actualizado", 'success', 3000);
            },

            //Eliminar
            onRowRemoved: function (e) {
                DevExpress.ui.notify("Registro eliminado con éxito", 'success', 3000);
            },
            columns: [
                {
                    caption: 'Transacción',
                    dataField: 'StrTransaccion',
                    lookup: {
                        dataSource: DevExpress.data.AspNet.createStore({
                            key: 'IntIdTransaccion',
                            loadUrl: sessionStorage.getItem("RutaServicios") + 'api/Transacciones/ObtenerLista?valida_permiso=false',
                            loadParams: { select: "[ 'IntIdTransaccion','StrDescripcion']" },
                            onBeforeSend(method, ajaxOptions) {

                                ajaxOptions.headers = {
                                    'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                                };
                            },
                        }),
                        valueExpr: 'IntIdTransaccion',
                        displayExpr: function (item) {
                            return item.IntIdTransaccion + ' - ' + item.StrDescripcion;
                        },
                        searchExpr: ['IntIdTransaccion', 'StrDescripcion']
                    },
                    validationRules: [
                        {
                            type: 'required',
                            message: 'Este campo es requerido.',
                        },
                    ],
                },
                {
                    caption: 'Linea',
                    dataField: 'StrLinea',
                    lookup: {
                        dataSource: DevExpress.data.AspNet.createStore({
                            key: 'StrIdLinea',
                            loadUrl: sessionStorage.getItem("RutaServicios") + 'api/Lineas/ConsultarNew?valida_permiso=false&todos=true',
                            loadParams: { select: "[ 'StrIdLinea','StrDescripcion']" },
                            onBeforeSend(method, ajaxOptions) {

                                ajaxOptions.headers = {
                                    'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                                };
                            },
                        }),
                        valueExpr: 'StrIdLinea',
                        displayExpr: function (item) {
                            return item.StrIdLinea + ' - ' + item.StrDescripcion;
                        },
                        searchExpr: ['StrIdLinea', 'StrDescripcion']
                    },
                    validationRules: [
                        {
                            type: 'required',
                            message: 'Este campo es requerido.',
                        },
                    ],
                },
                {
                    caption: 'Grupo',
                    dataField: 'StrGrupo',
                    lookup: {
                        dataSource: DevExpress.data.AspNet.createStore({
                            key: 'StrIdGrupo',
                            loadUrl: sessionStorage.getItem("RutaServicios") + 'api/Grupos/Obtener?valida_permiso=false&todos=true',
                            loadParams: { select: "[ 'StrIdGrupo','StrDescripcion']" },
                            onBeforeSend(method, ajaxOptions) {

                                ajaxOptions.headers = {
                                    'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                                };
                            },
                        }),
                        valueExpr: 'StrIdGrupo',
                        displayExpr: function (item) {
                            return item.StrIdGrupo + ' - ' + item.StrDescripcion;
                        },
                        searchExpr: ['StrIdGrupo', 'StrDescripcion']
                    },
                    validationRules: [
                        {
                            type: 'required',
                            message: 'Este campo es requerido.',
                        },
                    ],
                },
                {
                    caption: 'Producto',
                    dataField: 'StrProducto',
                    lookup: {
                        dataSource: DevExpress.data.AspNet.createStore({
                            key: 'StrIdProducto',
                            loadUrl: sessionStorage.getItem("RutaServicios") + 'api/Productos/Obtener?valida_permiso=false&todos=true',
                            loadParams: { select: "[ 'StrIdProducto','StrDescripcion']" },
                            onBeforeSend(method, ajaxOptions) {

                                ajaxOptions.headers = {
                                    'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                                };
                            },
                        }),
                        dropDownOptions: {
                            hideOnOutsideClick: true,
                            showTitle: true,
                            width: 500
                        },
                        valueExpr: 'StrIdProducto',
                        displayExpr: function (item) {
                            return item.StrIdProducto + ' - ' + item.StrDescripcion;
                        },
                        searchExpr: ['StrIdProducto', 'StrDescripcion']
                    },
                    validationRules: [
                        {
                            type: 'required',
                            message: 'Este campo es requerido.',
                        },
                    ],
                },
                {
                    caption: 'Valor Total',
                    dataField: 'IntValorTotal',
                    dataType: "number",
                    format: {
                        type: "fixedPoint",
                        precision: ptro_gen_valor_decimales_d,
                    },
                    editorOptions: {
                        format: {
                            type: "fixedPoint",
                            precision: ptro_gen_valor_decimales_d,
                        }
                    }
                },
                {
                    caption: 'Cantidad',
                    dataField: 'IntCantidad',
                    dataType: "number",
                    format: {
                        type: "fixedPoint",
                        precision: ptro_gen_cantidad_decimales,
                    },
                    editorOptions: {
                        format: {
                            type: "fixedPoint",
                            precision: ptro_gen_cantidad_decimales,
                        }
                    }
                },
                {
                    caption: 'Puntos',
                    dataField: 'IntPuntos',
                    dataType: "number",
                    format: {
                        type: "fixedPoint",
                        precision: ptro_gen_cantidad_decimales,
                    },
                    editorOptions: {
                        format: {
                            type: "fixedPoint",
                            precision: ptro_gen_cantidad_decimales,
                        }
                    },
                    validationRules: [
                        {
                            type: 'required',
                            message: 'Este campo es requerido.',
                        },
                    ],
                },
            ]
        });
    }

    function CargarGridPuntosFPago(solo_ver) {

        //Grid precios
        $("#gridPuntosFPago").dxDataGrid({
            dataSource: DevExpress.data.AspNet.createStore({
                key: 'IdSeguridad',
                loadUrl: sessionStorage.getItem("RutaServicios") + 'api/PrmPuntosFormaPago/ConsultarPuntosFPago',
                insertUrl: sessionStorage.getItem("RutaServicios") + 'api/PrmPuntosFormaPago/InsertarPuntosFPago',
                updateUrl: sessionStorage.getItem("RutaServicios") + 'api/PrmPuntosFormaPago/ActualizarPuntosFPago',
                deleteUrl: sessionStorage.getItem("RutaServicios") + 'api/PrmPuntosFormaPago/EliminarPuntosFPago',
                onBeforeSend: function (method, ajaxOptions) {

                    ajaxOptions.data.filter = "['IntTipo','" + 0 + "']"

                    ajaxOptions.headers = {
                        'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                    };
                }
            }),
            sorting: {
                mode: 'multiple',
            },
            keyboardNavigation: {
                enterKeyAction: 'startEdit',
                enterKeyDirection: 'row',
                editOnKeyPress: true,
            },
            editing: {
                mode: "row",
                startEditAction: 'dblClick',
                allowUpdating: !solo_ver,
                allowAdding: !solo_ver,
                allowDeleting: !solo_ver,
                useIcons: true,
                newRowPosition: 'last',
                "texts": {
                    addRow: "Agregar una fila",
                    cancelAllChanges: "Descartar cambios",
                    cancelRowChanges: "Cancelar",
                    confirmDeleteMessage: "¿Está seguro que quiere eliminar este registro?",
                    deleteRow: "Eliminar",
                    editRow: "Editar",
                    saveAllChanges: "Salvar cambios",
                    saveRowChanges: "Salvar",
                    undeleteRow: "Recuperar",
                    validationCancelChanges: "Cancelar cambios"
                },
            },
            remoteOperations: true,
            allowColumnResizing: true,
            rowAlternationEnabled: true,
            showRowLines: true,
            showColumnLines: true,
            showBorders: true,
            focusedRowEnabled: true,
            key: ["IdSeguridad"],
            filterRow: {
                visible: true,
                //applyFilter: "auto"
            },
            headerFilter: {
                visible: true
            },

            // Insertar
            onRowInserted: function (e) {
                DevExpress.ui.notify("Registro guardado", 'success', 3000);
            },

            //Actualizar
            onRowUpdated: function (e) {
                DevExpress.ui.notify("Registro actualizado", 'success', 3000);
            },

            //Eliminar
            onRowRemoved: function (e) {
                DevExpress.ui.notify("Registro eliminado con éxito", 'success', 3000);
            },
            columns: [
                {
                    caption: 'Forma Pago',
                    dataField: 'IntFormaPago',
                    lookup: {
                        dataSource: DevExpress.data.AspNet.createStore({
                            key: 'IntIdFormaPago',
                            loadUrl: sessionStorage.getItem("RutaServicios") + 'api/FormasPago/ConsultarNew',

                            onBeforeSend(method, ajaxOptions) {

                                ajaxOptions.headers = {
                                    'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                                };
                            },
                        }),
                        valueExpr: 'IntIdFormaPago',
                        displayExpr: function (item) {
                            return item.IntIdFormaPago + ' - ' + item.StrDescripcion;
                        },
                        searchExpr: ['IntIdFormaPago', 'StrDescripcion']
                    },
                    validationRules: [
                        {
                            type: 'required',
                            message: 'Este campo es requerido.',
                        },
                    ],
                },
                {
                    caption: 'Valor Total',
                    dataField: 'IntValorTotal',
                    dataType: "number",
                    format: {
                        type: "fixedPoint",
                        precision: ptro_gen_valor_decimales_d,
                    },
                    editorOptions: {
                        format: {
                            type: "fixedPoint",
                            precision: ptro_gen_valor_decimales_d,
                        }
                    }
                },
                {
                    caption: 'Puntos',
                    dataField: 'IntPuntos',
                    dataType: "number",
                    format: {
                        type: "fixedPoint",
                        precision: ptro_gen_cantidad_decimales,
                    },
                    editorOptions: {
                        format: {
                            type: "fixedPoint",
                            precision: ptro_gen_cantidad_decimales,
                        }
                    },
                    validationRules: [
                        {
                            type: 'required',
                            message: 'Este campo es requerido.',
                        },
                    ],
                },
            ]
        });
    }

    function HabilitarCampos() {
        $("#TxtPrmPuntos_FormaPago").dxLookup({ disabled: false });
        $("#TxtPrmPuntos_Puntos").dxNumberBox({ disabled: false });
        $("#TxtPrmPuntos_ValorPuntos").dxNumberBox({ disabled: false });
        $("#TxtPrmPuntos_Linea").dxLookup({ disabled: false });
        $("#TxtPrmPuntos_Grupo").dxLookup({ disabled: false });

        $("#BtnGuardarPrmPuntos").dxButton({ visible: true });
        $("#BtnEditarPrmPuntos").dxButton({ visible: false });
    }

    function InhabilitarCampos(datos) {
        $("#TxtPrmPuntos_FormaPago").dxLookup({ disabled: true });
        $("#TxtPrmPuntos_Puntos").dxNumberBox({ disabled: true });
        $("#TxtPrmPuntos_ValorPuntos").dxNumberBox({ disabled: true });
        $("#TxtPrmPuntos_Linea").dxLookup({ disabled: true });
        $("#TxtPrmPuntos_Grupo").dxLookup({ disabled: true });

        $("#BtnGuardarPrmPuntos").dxButton({ visible: false });
        $("#BtnEditarPrmPuntos").dxButton({ visible: (datos != null) ? datos.Editar : false });
    }

    function GuardarParametros() {
        var Datos = ({
            IntFormaPago: Datos_IntFormapago,
            IntPuntos: Datos_IntPuntos,
            IntValorTotal: Datos_IntValorTotal,
            IntTipo: Datos_IntTipo,
            IdSeguridad: Datos_IdSeguridad
        });

        SrvParametrizacionPuntos.ActualizarPrmFormaPago(Datos).then(function (data) {
            InhabilitarCampos(data);
        })
    }
});