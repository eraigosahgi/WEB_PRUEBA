
//DevExpress.localization.locale(navigator.language);

var Promocion = [];
var AgregarPromocion = false;
var EditarPromocion = false;
var EliminarPromocion = false;
var CodigoPromocionGlobal;

var codpermiso_Promocion = "2640617";

Promocion_Storage = [];
AlmacenPromocion = new DevExpress.data.ArrayStore({
    key: "IdSeguridad",
    data: Promocion_Storage
});
app.controller('ConsultaPromocionController', function ConsultaPromocionController($scope, $rootScope, $location, SrvPromocion, SrvOfertas) {

    var Datos_Promocion_TipoConsulta = "Todos",
        Datos_Promocion_FiltroFechaI,
        Datos_Promocion_FiltroFechaF,
        Datos_Promocion_Vigentes = false;

    var Valores_Defecto = JSON.parse(sessionStorage.getItem("Valores_Defecto"));

    $("#Promocion_TipoConsulta").dxRadioGroup({
        value: "Todos",
        dataSource: ["Todos", "Fecha", "Cantidad"],
        layout: "horizontal",
        onValueChanged: function (e) {
            Datos_Promocion_TipoConsulta = e.value;

            if (e.value == "Fecha") {
                $("#Promocion_FiltrosFechas").css("display", "block");
            } else {
                $("#Promocion_FiltrosFechas").css("display", "none");
            }
        }
    });

    $('#Promocion_FiltroFechaI').dxDateBox({
        label: "Desde",
        type: 'date',
        inputAttr: { 'aria-label': 'Date' },
        displayFormat: "yyyy-MM-dd",
        onValueChanged: function (e) {
            Datos_Promocion_FiltroFechaI = e.value;
        }
    });

    $('#Promocion_FiltroFechaF').dxDateBox({
        label: "Hasta",
        type: 'date',
        inputAttr: { 'aria-label': 'Date' },
        displayFormat: "yyyy-MM-dd",
        onValueChanged: function (e) {
            Datos_Promocion_FiltroFechaF = e.value;
        }
    });

    $('#Promocion_Vigentes').dxCheckBox({
        text: "Vigentes",
        value: false,
        onValueChanged: function (e) {
            Datos_Promocion_Vigentes = e.value;
        }
    });

    $("#Promocion_BtnConsultar").dxButton({
        text: "Consultar",
        type: "default",
        disabled: true,
        onClick: function (e) {
            if (Datos_Promocion_TipoConsulta == "Fecha" && (Datos_Promocion_FiltroFechaI == null || Datos_Promocion_FiltroFechaF == null)) {
                DevExpress.ui.notify("Debe seleccionar las fechas.", 'error', 3000);
            } else {
                Maestro_Promocion_Obtener();
            }
        }
    });

    var Permisos_Promocion;

    SrvPromocion.ObtenerPermisos().then(function (permisos) {
        Permisos_Promocion = permisos[0];
        if (Permisos_Promocion.Activado) {
            $("#Promocion_BtnConsultar").dxButton({ disabled: false });
        } else {
            LoadSwalBasic('error', 'Notificación', " Acceso Denegado", 'btn btn-danger', 'Aceptar');
        }
    });


    function Maestro_Promocion_Obtener() {

        $("#gridPromocion").dxDataGrid({});
        Promocion_Storage = [];
        AlmacenPromocion = new DevExpress.data.ArrayStore({
            key: "IdSeguridad",
            data: Promocion_Storage,
            onPush: function (changes) {
                $("#gridPromocion").dxDataGrid("instance").refresh();
            },
        });

        $rootScope.consultarPromocion(Datos_Promocion_TipoConsulta, Datos_Promocion_FiltroFechaI, Datos_Promocion_FiltroFechaF, Datos_Promocion_Vigentes);

    }

    $scope.CodigoPromocion;
    //Consultar Promocion

    function toISODateOnly(date) {
        const d = new Date(date);
        return d.toISOString().split("T")[0];
    }

    $rootScope.consultarPromocion = function (TipoConsulta, FechaInicial, FechaFinal, Vigentes) {
        $("#gridPromocion").dxDataGrid({
            dataSource: DevExpress.data.AspNet.createStore({
                key: 'IntIdOferta',
                loadUrl: sessionStorage.getItem("RutaServicios") + '/api/Ofertas/ConsultarNew',
                onBeforeSend: function (method, ajaxOptions) {
                    ajaxOptions.headers = {
                        'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                    };

                    var filtros = [];

                    if (TipoConsulta == "Fecha") {
                        filtros.push(["DatFechaI", ">=", toISODateOnly(FechaInicial) + "T00:00:00"]);
                        filtros.push(["DatFechaF", "<=", toISODateOnly(FechaFinal) + "T23:59:59"]);

                    } else if (TipoConsulta == "Cantidad") {
                        filtros.push(["IntCantidad", ">=", 1]);
                    }

                    if (Vigentes === true) {
                        var hoy = toISODateOnly(new Date());
                        filtros.push(["DatFechaF", ">", hoy + "T23:59:59"]);
                    }

                    if (filtros.length > 0) {
                        if (ajaxOptions.data.filter != '' && ajaxOptions.data.filter != undefined) {
                            filtros.push("and");
                            filtros.push(JSON.parse(ajaxOptions.data.filter));
                            ajaxOptions.data.filter = JSON.stringify(filtros);
                        } else {
                            ajaxOptions.data.filter = JSON.stringify(filtros);
                        }
                    }
                }
            }),
            "export": {
                enabled: true,
                fileName: "Oferta",
                id: "BtnExportar",
                allowExportSelectedData: false, texts: { exportAll: "Exportar a Excel" }
            },
            remoteOperations: true,
            rowAlternationEnabled: true,
            showRowLines: true,
            showColumnLines: true,
            showBorders: true,
            focusedRowEnabled: true,
            key: ["IntIdOferta"],
            filterRow: {
                visible: true,
                applyFilter: "auto"
            },
            headerFilter: {
                visible: true
            },
            paging: {
                pageSize: 20
            },
            pager: {
                showPageSizeSelector: true,
                allowedPageSizes: [20, 50, 100],
                showInfo: true
            },
            columnChooser: {
                enabled: true,
                mode: "select",
                title: "Selector de columnas"
            },
            onContentReady: function (e) { },
            onToolbarPreparing: function (e) {
                var dataGrid = e.component;

                e.toolbarOptions.items.unshift({
                    location: "after",
                    widget: "dxButton",
                    options: {
                        icon: "refresh", elementAttr: { title: "Actualizar" },
                        onClick: function () {
                            Maestro_Promocion_Obtener();
                        }
                    }
                },
                    {
                        location: "after",
                        widget: "dxButton",
                        visible: Permisos_Promocion.Ingresar,
                        options: {
                            icon: "add", elementAttr: { title: "Nuevo" },
                            onClick: function () {
                                PromocionIrAGestion();
                                $rootScope.nuevaPromocion();
                            }
                        }
                    })
            },
            onFocusedRowChanged: function (e) {
                try {
                    CodigoPromocionGlobal = e.row.key;
                } catch (e) {
                    $("#gridPromocion").dxDataGrid("instance").refresh();
                }
            },
            columns: [
                {
                    caption: "Gestión",
                    width: 100,
                    showInColumnChooser: false,
                    allowExporting: false,
                    cellTemplate: function (container, options) {

                        EditarPromocion = Permisos_Promocion.Editar;
                        EliminarPromocion = Permisos_Promocion.Eliminar;

                        EditarPromocion = (EditarPromocion == true || EditarPromocion == "inline-block") ? "inline-block" : "none";
                        EliminarPromocion = (EliminarPromocion == true || EliminarPromocion == "inline-block") ? "inline-block" : "none";

                        $("<div style='display: flex; justify-content: space-around; flex-wrap: nowrap;'>")
                            .append(
                                $("<a style='scale: 1.2; text-decoration: none; margin-right:10px; display:inline-block' title='Ver' class='dx-link dx-link-edit dx-icon-info dx-ver-gestion'></a>&nbsp;&nbsp; ").dxButton({
                                    elementAttr: { title: "Ver" },
                                    onClick: function () {
                                        $rootScope.editarPromocion(options.data, true);
                                    }
                                }).removeClass("dx-button dx-button-normal dx-widget")
                            )

                            .append(
                                $("<a style='scale: 1.2; text-decoration: none; margin-right:10px; display:" + EditarPromocion + " '  title='Editar' class='dx-link dx-link-edit dx-icon-edit' ></a>&nbsp;&nbsp; ").dxButton({
                                    elementAttr: { title: "Editar" },
                                    onClick: function () {                                      
                                        $rootScope.editarPromocion(options.data);
                                    }
                                }).removeClass("dx-button dx-button-normal dx-widget")
                            )
                            .append(
                                $("<a style='scale: 1.2; text-decoration: none; display:" + EliminarPromocion + "' class='dx-eliminar-gestion dx-link dx-link-delete dx-icon-trash'></a>&nbsp;&nbsp;").dxButton({
                                    elementAttr: { title: "Eliminar" },
                                    onClick: function () {
                                        //Eliminar
                                        LoadSwalConfirm('error', 'Proceso', '¿Desea eliminar el registro?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.EliminarPromocion, options.data.IntIdOferta);
                                    }
                                }).removeClass("dx-button dx-button-normal dx-widget")
                            )
                            .append($(""))
                            .appendTo(container);
                    }
                },
                {
                    caption: 'Código',
                    dataField: 'IntIdOferta',
                },
                {
                    caption: 'Descripción',
                    dataField: 'StrNombre',
                },
                {
                    caption: 'Descuento',
                    dataField: 'StrDescuento',
                    lookup: {
                        dataSource: DevExpress.data.AspNet.createStore({
                            key: 'StrIdDescuento',
                            loadUrl: sessionStorage.getItem("RutaServicios") + '/api/Descuentos/ConsultarNew?valida_permiso=false&todos=true',
                            loadParams: { select: "[ 'StrIdDescuento','StrDescripcion']" },
                            onBeforeSend(method, ajaxOptions) {
                                ajaxOptions.headers = {
                                    'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                                };
                            },
                        }),
                        valueExpr: 'StrIdDescuento',
                        displayExpr: 'StrDescripcion',
                        searchExpr: ['StrIdDescuento', 'StrDescripcion']
                    },
                },
                {
                    caption: 'Porcentaje',
                    dataField: 'IntDescuento',
                    format: {
                        type: "percent",
                        precision: ptro_gen_porcentaje_decimales,
                    },
                },
                {
                    caption: 'Fecha Inicial',
                    dataField: 'DatFechaI',
                    dataType: 'date',
                    format: "yyyy-MM-dd hh:mm a",
                },
                {
                    caption: 'Fecha Final',
                    dataField: 'DatFechaF',
                    dataType: 'date',
                    format: "yyyy-MM-dd hh:mm a",
                },
                {
                    caption: 'Cantidad',
                    dataField: 'IntCantidad',
                    format: {
                        type: "fixedPoint",
                        precision: ptro_gen_cantidad_decimales,
                    },
                },
                {
                    caption: 'Valor',
                    dataField: 'IntValor',
                    format: {
                        type: "fixedPoint",
                        precision: ptro_gen_valor_decimales,
                    },
                },

            ]
        });
    }

    //Eliminar Promocion
    $rootScope.EliminarPromocion = function (Promocion) {
        SrvOfertas.Eliminar(Promocion).then(function (data) {
            AlmacenPromocion.push([{
                type: "remove",
                key: Promocion
            }]);

            DevExpress.ui.notify("Registro eliminado con éxito", 'success', 3000);
        });
    }

    // Botón actualizar
    $("#BtnActualizarPromocion").dxButton({
        icon: "refresh", elementAttr: { title: "Actualizar" },
        onClick: function (e) {
            Maestro_Promocion_Obtener();
        }
    });

    //Carga los Datos al array
    $rootScope.cargarPromocion = function (data) {
        if (data != "") {
            data.forEach(function (d) {
                Promocion_Storage = d;
                AlmacenPromocion.push([{ type: "insert", data: Promocion_Storage }]);
            });
        }
    }

});

//Controlador de gestión de la Promocion
app.controller('GestionPromocionController', function GestionPromocionController($scope, $rootScope, $location, SrvComboTabla, SrvListaGenerica, SrvPromocion, SrvOfertas) {

    var Valores_Defecto = JSON.parse(sessionStorage.getItem("Valores_Defecto"));
    const fechaActual = new Date();
    fechaActual.setHours(0, 0, 0, 0);

    var Datos_Promocion_IntIdOferta,
        Datos_Promocion_StrNombre,
        Datos_Promocion_DatFechaI = fechaActual,
        Datos_Promocion_DatFechaF = fechaActual,
        Datos_Promocion_StrLinea,
        Datos_Promocion_StrGrupo,
        Datos_Promocion_StrProducto,
        Datos_Promocion_IntPrecio = 0,
        Datos_Promocion_IntLista = 0,
        Datos_Promocion_IntDescuento = 0,
        Datos_Promocion_StrDescuento,
        Datos_Promocion_StrTercero,
        Datos_Promocion_IntTipoTercero,
        Datos_Promocion_StrClase,
        Datos_Promocion_StrTipo,
        Datos_Promocion_StrPParametro1,
        Datos_Promocion_StrBodega,
        Datos_Promocion_IntCantidad = 0,
        Datos_Promocion_IntValor = 0,


        Proceso = "Nuevo";

    var ValidarGestionPromocion = "ValidarGestionPromocion";
    $("#validacion_Promocion").dxValidationSummary({
        validationGroup: ValidarGestionPromocion
    });

    $("#txtPromocion_IntIdOferta").dxNumberBox({
        accesskey: "Codigo_Oferta",
        tabIndex: codpermiso_Promocion + '01',
        min: 0,
        label: "Código",
        onValueChanged: function (data) {
            Datos_Promocion_IntIdOferta = data.value;
            $('#txtPromocion_IntIdOferta').dxNumberBox({}).dxValidator({
                validationGroup: ValidarGestionPromocion,
                validationRules: [
                    {
                        type: 'required',
                        message: 'Código requerido.'
                    }]
            });
        },
    }).dxValidator({
        validationGroup: ValidarGestionPromocion,
        validationRules: [
            {
                type: "required",
                message: "Código requerido."
            }]
    });

    $("#txtPromocion_StrNombre").dxTextBox({
        accesskey: "Nombre_Oferta",
        tabIndex: codpermiso_Promocion + '02',
        label: "Descripción",
        onValueChanged: function (data) {
            Datos_Promocion_StrNombre = data.value;
            $('#txtPromocion_StrNombre').dxTextBox({}).dxValidator({
                validationGroup: ValidarGestionPromocion,
                validationRules: [
                    {
                        type: 'required',
                        message: 'Descripción requerido.'
                    }, {
                        type: 'stringLength',
                        max: 200,
                        min: 1,
                        message: "Descripción no puede ser mayor a 200 caracteres."
                    }]
            });
        },
    }).dxValidator({
        validationGroup: ValidarGestionPromocion,
        validationRules: [
            {
                type: "required",
                message: "Descripción requerido."
            }, {
                type: "stringLength",
                max: 200,
                min: 1,
                message: "Descripción no puede ser mayor a 200 caracteres."
            }]
    });

    $("#txtPromocion_StrBodega").dxDropDownBox({
        dataSource: {
            store: DevExpress.data.AspNet.createStore({
                key: 'IntIdBodega',
                loadUrl: sessionStorage.getItem("RutaServicios") + '/api/Bodegas/ConsultarNew?valida_permiso=false',
                loadParams: { select: "[ 'IntIdBodega','StrBodega']" },
                onBeforeSend: function (method, ajaxOptions) {
                    ajaxOptions.data.sort = '[{"selector":"IntIdBodega","desc":false}]';
                    ajaxOptions.headers = {
                        "Authorization": "Bearer " + sessionStorage.getItem("Token")
                    };
                },
            }),
            paginate: true,
            pageSize: 20
        },
        label: "Bodegas",
        valueExpr: "IntIdBodega",
        displayExpr: "StrBodega",
        //value: Datos_Promocion_StrProducto,
        showClearButton: false,
        deferRendering: false,
        fieldTemplate: function (selectedItems, fieldElement) {
            const value = this.option("value");
            let texto = "";

            if (!value || value.length === 0 || value == "*") {
                texto = "Todos";
            } else if (value.length === 1) {
                const store = this.getDataSource().store();
                const id = value[0];
                store.byKey(id).done(function (item) {
                    texto = item.StrBodega;
                    fieldElement.empty();
                    return $("<div>")
                        .addClass("dx-texteditor-input")
                        .css({ "padding-left": "6px", "height": "100%", "display": "flex", "align-items": "center" })
                        .text(texto)
                        .appendTo(fieldElement);
                });
            } else {
                texto = "Algunos";
            }

            return $("<div>")
                .addClass("dx-texteditor-input")
                .css({ "padding-left": "6px", "height": "100%", "display": "flex", "align-items": "center" })
                .text(texto);
        },
        contentTemplate: function (e) {
            const $content = $("<div>").css({
                display: "flex",
                flexDirection: "column",
                height: "100%"
            });

            const $list = $("<div>").dxList({
                dataSource: e.component.getDataSource(),
                searchEnabled: true,
                searchExpr: ["IntIdBodega", "StrBodega"],
                searchMode: "contains",
                selectionMode: "multiple",
                showSelectionControls: true,
                selectedItemKeys: e.component.option("value"),
                pageLoadMode: "scrollBottom",
                applyValueMode: 'useButtons',
                height: "100%",
                onSelectionChanged: function (args) {
                    e._selectedKeys = args.component.option("selectedItemKeys");
                },
                itemTemplate: function (datos) {
                    return `${datos.IntIdBodega} - ${datos.StrBodega}`;
                }
            });

            const $botones = $("<div>").css({
                display: "flex",
                justifyContent: "center",
                gap: "10px",
                padding: "10px",
                borderTop: "1px solid #ddd"
            });

            const $btnAceptar = $("<div>").dxButton({
                text: "Aceptar",
                type: "normal",
                stylingMode: "contained",
                width: 100,
                onClick: function () {
                    const selectedKeys = e._selectedKeys ? e._selectedKeys : [];
                    const store = e.component.getDataSource().store();
                    store.totalCount().done(function (totalCount) {
                        if (selectedKeys.length === totalCount) {
                            e.component.option("value", []);
                        } else {
                            e.component.option("value", selectedKeys);
                        }

                        e.component.close();
                    });
                }
            });

            const $btnTodos = $("<div>").dxButton({
                text: "Todos",
                type: "normal",
                stylingMode: "contained",
                width: 100,
                onClick: function () {
                    e.component.option("value", []);
                    const list = $list.dxList("instance");
                    list.unselectAll();
                    e._selectedKeys = [];
                    e.component.close();
                }
            });

            $botones.append($btnAceptar).append($btnTodos);

            $content.append($list).append($botones);
            return $content;
        },
        onValueChanged: function (e) {
            Datos_Promocion_StrBodega = e.value;
        }
    });

    $("#txtPromocion_StrLinea").dxDropDownBox({
        dataSource: {
            store: DevExpress.data.AspNet.createStore({
                key: 'StrIdLinea',
                loadUrl: sessionStorage.getItem("RutaServicios") + '/api/Lineas/ConsultarNew?valida_permiso=false',
                loadParams: { select: "[ 'StrIdLinea','StrDescripcion']" },
                onBeforeSend: function (method, ajaxOptions) {
                    ajaxOptions.data.sort = '[{"selector":"StrIdLinea","desc":false}]';
                    ajaxOptions.headers = {
                        "Authorization": "Bearer " + sessionStorage.getItem("Token")
                    };
                },
            }),
            paginate: true,
            pageSize: 20
        },
        label: "Lineas",
        valueExpr: "StrIdLinea",
        displayExpr: "StrDescripcion",
        //value: Datos_Promocion_StrProducto,
        showClearButton: false,
        deferRendering: false,
        fieldTemplate: function (selectedItems, fieldElement) {
            const value = this.option("value");
            let texto = "";

            if (!value || value.length === 0 || value == "*") {
                texto = "Todos";
            } else if (value.length === 1) {
                const store = this.getDataSource().store();
                const id = value[0];
                store.byKey(id).done(function (item) {
                    texto = item.StrDescripcion;
                    fieldElement.empty();
                    return $("<div>")
                        .addClass("dx-texteditor-input")
                        .css({ "padding-left": "6px", "height": "100%", "display": "flex", "align-items": "center" })
                        .text(texto)
                        .appendTo(fieldElement);
                });
            } else {
                texto = "Algunos";
            }

            return $("<div>")
                .addClass("dx-texteditor-input")
                .css({ "padding-left": "6px", "height": "100%", "display": "flex", "align-items": "center" })
                .text(texto);
        },
        contentTemplate: function (e) {
            const $content = $("<div>").css({
                display: "flex",
                flexDirection: "column",
                height: "100%"
            });

            const $list = $("<div>").dxList({
                dataSource: e.component.getDataSource(),
                searchEnabled: true,
                searchExpr: ["StrIdLinea", "StrDescripcion"],
                searchMode: "contains",
                selectionMode: "multiple",
                showSelectionControls: true,
                selectedItemKeys: e.component.option("value"),
                pageLoadMode: "scrollBottom",
                applyValueMode: 'useButtons',
                height: "100%",
                onSelectionChanged: function (args) {
                    e._selectedKeys = args.component.option("selectedItemKeys");
                },
                itemTemplate: function (datos) {
                    return `${datos.StrIdLinea} - ${datos.StrDescripcion}`;
                }
            });

            const $botones = $("<div>").css({
                display: "flex",
                justifyContent: "center",
                gap: "10px",
                padding: "10px",
                borderTop: "1px solid #ddd"
            });

            const $btnAceptar = $("<div>").dxButton({
                text: "Aceptar",
                type: "normal",
                stylingMode: "contained",
                width: 100,
                onClick: function () {
                    const selectedKeys = e._selectedKeys ? e._selectedKeys : [];
                    const store = e.component.getDataSource().store();
                    store.totalCount().done(function (totalCount) {
                        if (selectedKeys.length === totalCount) {
                            e.component.option("value", []);
                        } else {
                            e.component.option("value", selectedKeys);
                        }

                        e.component.close();
                    });
                }
            });

            const $btnTodos = $("<div>").dxButton({
                text: "Todos",
                type: "normal",
                stylingMode: "contained",
                width: 100,
                onClick: function () {
                    e.component.option("value", []);
                    const list = $list.dxList("instance");
                    list.unselectAll();
                    e._selectedKeys = [];
                    e.component.close();
                }
            });

            $botones.append($btnAceptar).append($btnTodos);

            $content.append($list).append($botones);
            return $content;
        },
        onValueChanged: function (e) {
            Datos_Promocion_StrLinea = e.value;
        }
    });

    $("#txtPromocion_StrGrupo").dxDropDownBox({
        dataSource: {
            store: DevExpress.data.AspNet.createStore({
                key: 'StrIdGrupo',
                loadUrl: sessionStorage.getItem("RutaServicios") + '/api/Grupos/Obtener?valida_permiso=false',
                loadParams: { select: "[ 'StrIdGrupo','StrDescripcion']" },
                onBeforeSend: function (method, ajaxOptions) {
                    ajaxOptions.data.sort = '[{"selector":"StrIdGrupo","desc":false}]';
                    ajaxOptions.headers = {
                        "Authorization": "Bearer " + sessionStorage.getItem("Token")
                    };
                },
            }),
            paginate: true,
            pageSize: 20
        },
        label: "Grupos",
        valueExpr: "StrIdGrupo",
        displayExpr: "StrDescripcion",
        //value: Datos_Promocion_StrProducto,
        showClearButton: false,
        deferRendering: false,
        fieldTemplate: function (selectedItems, fieldElement) {
            const value = this.option("value");
            let texto = "";

            if (!value || value.length === 0 || value == "*") {
                texto = "Todos";
            } else if (value.length === 1) {
                const store = this.getDataSource().store();
                const id = value[0];
                store.byKey(id).done(function (item) {
                    texto = item.StrDescripcion;
                    fieldElement.empty();
                    return $("<div>")
                        .addClass("dx-texteditor-input")
                        .css({ "padding-left": "6px", "height": "100%", "display": "flex", "align-items": "center" })
                        .text(texto)
                        .appendTo(fieldElement);
                });
            } else {
                texto = "Algunos";
            }

            return $("<div>")
                .addClass("dx-texteditor-input")
                .css({ "padding-left": "6px", "height": "100%", "display": "flex", "align-items": "center" })
                .text(texto);
        },
        contentTemplate: function (e) {
            const $content = $("<div>").css({
                display: "flex",
                flexDirection: "column",
                height: "100%"
            });

            const $list = $("<div>").dxList({
                dataSource: e.component.getDataSource(),
                searchEnabled: true,
                searchExpr: ["StrIdGrupo", "StrDescripcion"],
                searchMode: "contains",
                selectionMode: "multiple",
                showSelectionControls: true,
                selectedItemKeys: e.component.option("value"),
                pageLoadMode: "scrollBottom",
                applyValueMode: 'useButtons',
                height: "100%",
                onSelectionChanged: function (args) {
                    e._selectedKeys = args.component.option("selectedItemKeys");
                },
                itemTemplate: function (datos) {
                    return `${datos.StrIdGrupo} - ${datos.StrDescripcion}`;
                }
            });

            const $botones = $("<div>").css({
                display: "flex",
                justifyContent: "center",
                gap: "10px",
                padding: "10px",
                borderTop: "1px solid #ddd"
            });

            const $btnAceptar = $("<div>").dxButton({
                text: "Aceptar",
                type: "normal",
                stylingMode: "contained",
                width: 100,
                onClick: function () {
                    const selectedKeys = e._selectedKeys ? e._selectedKeys : [];
                    const store = e.component.getDataSource().store();
                    store.totalCount().done(function (totalCount) {
                        if (selectedKeys.length === totalCount) {
                            e.component.option("value", []);
                        } else {
                            e.component.option("value", selectedKeys);
                        }

                        e.component.close();
                    });
                }
            });

            const $btnTodos = $("<div>").dxButton({
                text: "Todos",
                type: "normal",
                stylingMode: "contained",
                width: 100,
                onClick: function () {
                    e.component.option("value", []);
                    const list = $list.dxList("instance");
                    list.unselectAll();
                    e._selectedKeys = [];
                    e.component.close();
                }
            });

            $botones.append($btnAceptar).append($btnTodos);

            $content.append($list).append($botones);
            return $content;
        },
        onValueChanged: function (e) {
            Datos_Promocion_StrGrupo = e.value;
        }
    });

    $("#txtPromocion_StrClase").dxDropDownBox({
        dataSource: {
            store: DevExpress.data.AspNet.createStore({
                key: 'StrIdClase',
                loadUrl: sessionStorage.getItem("RutaServicios") + '/api/Clases/ObtenerLista?valida_permiso=false',
                loadParams: { select: "[ 'StrIdClase','StrDescripcion']" },
                onBeforeSend: function (method, ajaxOptions) {
                    ajaxOptions.data.sort = '[{"selector":"StrIdClase","desc":false}]';
                    ajaxOptions.headers = {
                        "Authorization": "Bearer " + sessionStorage.getItem("Token")
                    };
                },
            }),
            paginate: true,
            pageSize: 20
        },
        label: "Clases",
        valueExpr: "StrIdClase",
        displayExpr: "StrDescripcion",
        //value: Datos_Promocion_StrProducto,
        showClearButton: false,
        deferRendering: false,
        fieldTemplate: function (selectedItems, fieldElement) {
            const value = this.option("value");
            let texto = "";

            if (!value || value.length === 0 || value == "*") {
                texto = "Todos";
            } else if (value.length === 1) {
                const store = this.getDataSource().store();
                const id = value[0];
                store.byKey(id).done(function (item) {
                    texto = item.StrDescripcion;
                    fieldElement.empty();
                    return $("<div>")
                        .addClass("dx-texteditor-input")
                        .css({ "padding-left": "6px", "height": "100%", "display": "flex", "align-items": "center" })
                        .text(texto)
                        .appendTo(fieldElement);
                });
            } else {
                texto = "Algunos";
            }

            return $("<div>")
                .addClass("dx-texteditor-input")
                .css({ "padding-left": "6px", "height": "100%", "display": "flex", "align-items": "center" })
                .text(texto);
        },
        contentTemplate: function (e) {
            const $content = $("<div>").css({
                display: "flex",
                flexDirection: "column",
                height: "100%"
            });

            const $list = $("<div>").dxList({
                dataSource: e.component.getDataSource(),
                searchEnabled: true,
                searchExpr: ["StrIdClase", "StrDescripcion"],
                searchMode: "contains",
                selectionMode: "multiple",
                showSelectionControls: true,
                selectedItemKeys: e.component.option("value"),
                pageLoadMode: "scrollBottom",
                applyValueMode: 'useButtons',
                height: "100%",
                onSelectionChanged: function (args) {
                    e._selectedKeys = args.component.option("selectedItemKeys");
                },
                itemTemplate: function (datos) {
                    return `${datos.StrIdClase} - ${datos.StrDescripcion}`;
                }
            });

            const $botones = $("<div>").css({
                display: "flex",
                justifyContent: "center",
                gap: "10px",
                padding: "10px",
                borderTop: "1px solid #ddd"
            });

            const $btnAceptar = $("<div>").dxButton({
                text: "Aceptar",
                type: "normal",
                stylingMode: "contained",
                width: 100,
                onClick: function () {
                    const selectedKeys = e._selectedKeys ? e._selectedKeys : [];
                    const store = e.component.getDataSource().store();
                    store.totalCount().done(function (totalCount) {
                        if (selectedKeys.length === totalCount) {
                            e.component.option("value", []);
                        } else {
                            e.component.option("value", selectedKeys);
                        }

                        e.component.close();
                    });
                }
            });

            const $btnTodos = $("<div>").dxButton({
                text: "Todos",
                type: "normal",
                stylingMode: "contained",
                width: 100,
                onClick: function () {
                    e.component.option("value", []);
                    const list = $list.dxList("instance");
                    list.unselectAll();
                    e._selectedKeys = [];
                    e.component.close();
                }
            });

            $botones.append($btnAceptar).append($btnTodos);

            $content.empty();
            $content.append($list).append($botones);
            return $content;
        },
        onValueChanged: function (e) {
            Datos_Promocion_StrClase = e.value;
        }
    });

    $("#txtPromocion_StrTipo").dxDropDownBox({
        dataSource: {
            store: DevExpress.data.AspNet.createStore({
                key: 'StrIdTipo',
                loadUrl: sessionStorage.getItem("RutaServicios") + '/api/Tipos/ConsultarNew?valida_permiso=false',
                loadParams: { select: "[ 'StrIdTipo','StrDescripcion']" },
                onBeforeSend: function (method, ajaxOptions) {
                    ajaxOptions.data.sort = '[{"selector":"StrIdTipo","desc":false}]';
                    ajaxOptions.headers = {
                        "Authorization": "Bearer " + sessionStorage.getItem("Token")
                    };
                },
            }),
            paginate: true,
            pageSize: 20
        },
        label: "Tipos",
        valueExpr: "StrIdTipo",
        displayExpr: "StrDescripcion",
        //value: Datos_Promocion_StrProducto,
        showClearButton: false,
        deferRendering: false,
        fieldTemplate: function (selectedItems, fieldElement) {
            const value = this.option("value");
            let texto = "";

            if (!value || value.length === 0 || value == "*") {
                texto = "Todos";
            } else if (value.length === 1) {
                const store = this.getDataSource().store();
                const id = value[0];
                store.byKey(id).done(function (item) {
                    texto = item.StrDescripcion;
                    fieldElement.empty();
                    return $("<div>")
                        .addClass("dx-texteditor-input")
                        .css({ "padding-left": "6px", "height": "100%", "display": "flex", "align-items": "center" })
                        .text(texto)
                        .appendTo(fieldElement);
                });
            } else {
                texto = "Algunos";
            }

            return $("<div>")
                .addClass("dx-texteditor-input")
                .css({ "padding-left": "6px", "height": "100%", "display": "flex", "align-items": "center" })
                .text(texto);
        },
        contentTemplate: function (e) {
            const $content = $("<div>").css({
                display: "flex",
                flexDirection: "column",
                height: "100%"
            });

            const $list = $("<div>").dxList({
                dataSource: e.component.getDataSource(),
                searchEnabled: true,
                searchExpr: ["StrIdTipo", "StrDescripcion"],
                searchMode: "contains",
                selectionMode: "multiple",
                showSelectionControls: true,
                selectedItemKeys: e.component.option("value"),
                pageLoadMode: "scrollBottom",
                applyValueMode: 'useButtons',
                height: "100%",
                onSelectionChanged: function (args) {
                    e._selectedKeys = args.component.option("selectedItemKeys");
                },
                itemTemplate: function (datos) {
                    return `${datos.StrIdTipo} - ${datos.StrDescripcion}`;
                }
            });

            const $botones = $("<div>").css({
                display: "flex",
                justifyContent: "center",
                gap: "10px",
                padding: "10px",
                borderTop: "1px solid #ddd"
            });

            const $btnAceptar = $("<div>").dxButton({
                text: "Aceptar",
                type: "normal",
                stylingMode: "contained",
                width: 100,
                onClick: function () {
                    const selectedKeys = e._selectedKeys ? e._selectedKeys : [];
                    const store = e.component.getDataSource().store();
                    store.totalCount().done(function (totalCount) {
                        if (selectedKeys.length === totalCount) {
                            e.component.option("value", []);
                        } else {
                            e.component.option("value", selectedKeys);
                        }

                        e.component.close();
                    });
                }
            });

            const $btnTodos = $("<div>").dxButton({
                text: "Todos",
                type: "normal",
                stylingMode: "contained",
                width: 100,
                onClick: function () {
                    e.component.option("value", []);
                    const list = $list.dxList("instance");
                    list.unselectAll();
                    e._selectedKeys = [];
                    e.component.close();
                }
            });

            $botones.append($btnAceptar).append($btnTodos);

            $content.append($list).append($botones);
            return $content;
        },
        onValueChanged: function (e) {
            Datos_Promocion_StrTipo = e.value;
        }
    });

    $("#txtPromocion_StrPParametro1").dxDropDownBox({
        dataSource: {
            store: DevExpress.data.AspNet.createStore({
                key: 'StrIdPParametro1',
                loadUrl: sessionStorage.getItem("RutaServicios") + '/api/ProdParametro1/ObtenerLista?valida_permiso=false',
                loadParams: { select: "[ 'StrIdPParametro1','StrDescripcion']" },
                onBeforeSend: function (method, ajaxOptions) {
                    ajaxOptions.data.sort = '[{"selector":"StrIdPParametro1","desc":false}]';
                    ajaxOptions.headers = {
                        "Authorization": "Bearer " + sessionStorage.getItem("Token")
                    };
                },
            }),
            paginate: true,
            pageSize: 20
        },
        label: Valores_Defecto.StrProductoParametro1,
        valueExpr: "StrIdPParametro1",
        displayExpr: "StrDescripcion",
        //value: Datos_Promocion_StrProducto,
        showClearButton: false,
        deferRendering: false,
        fieldTemplate: function (selectedItems, fieldElement) {
            const value = this.option("value");
            let texto = "";

            if (!value || value.length === 0 || value == "*") {
                texto = "Todos";
            } else if (value.length === 1) {
                const store = this.getDataSource().store();
                const id = value[0];
                store.byKey(id).done(function (item) {
                    texto = item.StrDescripcion;
                    fieldElement.empty();
                    return $("<div>")
                        .addClass("dx-texteditor-input")
                        .css({ "padding-left": "6px", "height": "100%", "display": "flex", "align-items": "center" })
                        .text(texto)
                        .appendTo(fieldElement);
                });
            } else {
                texto = "Algunos";
            }

            return $("<div>")
                .addClass("dx-texteditor-input")
                .css({ "padding-left": "6px", "height": "100%", "display": "flex", "align-items": "center" })
                .text(texto);
        },
        contentTemplate: function (e) {
            const $content = $("<div>").css({
                display: "flex",
                flexDirection: "column",
                height: "100%"
            });

            const $list = $("<div>").dxList({
                dataSource: e.component.getDataSource(),
                searchEnabled: true,
                searchExpr: ["StrIdPParametro1", "StrDescripcion"],
                searchMode: "contains",
                selectionMode: "multiple",
                showSelectionControls: true,
                selectedItemKeys: e.component.option("value"),
                pageLoadMode: "scrollBottom",
                applyValueMode: 'useButtons',
                height: "100%",
                onSelectionChanged: function (args) {
                    e._selectedKeys = args.component.option("selectedItemKeys");
                },
                itemTemplate: function (datos) {
                    return `${datos.StrIdPParametro1} - ${datos.StrDescripcion}`;
                }
            });

            const $botones = $("<div>").css({
                display: "flex",
                justifyContent: "center",
                gap: "10px",
                padding: "10px",
                borderTop: "1px solid #ddd"
            });

            const $btnAceptar = $("<div>").dxButton({
                text: "Aceptar",
                type: "normal",
                stylingMode: "contained",
                width: 100,
                onClick: function () {
                    const selectedKeys = e._selectedKeys ? e._selectedKeys : [];
                    const store = e.component.getDataSource().store();
                    store.totalCount().done(function (totalCount) {
                        if (selectedKeys.length === totalCount) {
                            e.component.option("value", []);
                        } else {
                            e.component.option("value", selectedKeys);
                        }

                        e.component.close();
                    });
                }
            });

            const $btnTodos = $("<div>").dxButton({
                text: "Todos",
                type: "normal",
                stylingMode: "contained",
                width: 100,
                onClick: function () {
                    e.component.option("value", []);
                    const list = $list.dxList("instance");
                    list.unselectAll();
                    e._selectedKeys = [];
                    e.component.close();
                }
            });

            $botones.append($btnAceptar).append($btnTodos);

            $content.append($list).append($botones);
            return $content;
        },
        onValueChanged: function (e) {
            Datos_Promocion_StrPParametro1 = e.value;
        }
    });

    $("#txtPromocion_StrProducto").dxDropDownBox({
        dataSource: {
            store: DevExpress.data.AspNet.createStore({
                key: 'StrIdProducto',
                loadUrl: sessionStorage.getItem("RutaServicios") + '/api/Productos/ConsultarNew?valida_permiso=false',
                loadParams: { select: "[ 'StrIdProducto','StrDescripcion']" },
                onBeforeSend: function (method, ajaxOptions) {
                    ajaxOptions.data.sort = '[{"selector":"StrIdProducto","desc":false}]';
                    ajaxOptions.headers = {
                        "Authorization": "Bearer " + sessionStorage.getItem("Token")
                    };
                },
            }),
            paginate: true,
            pageSize: 20
        },
        label: "Productos",
        valueExpr: "StrIdProducto",
        displayExpr: "StrDescripcion",
        //value: Datos_Promocion_StrProducto,
        showClearButton: false,
        deferRendering: false,
        fieldTemplate: function (selectedItems, fieldElement) {
            const value = this.option("value");
            let texto = "";

            if (!value || value.length === 0 || value == "*") {
                texto = "Todos";
            } else if (value.length === 1) {
                const store = this.getDataSource().store();
                const id = value[0];
                store.byKey(id).done(function (item) {
                    texto = item.StrDescripcion;
                    fieldElement.empty();
                    return $("<div>")
                        .addClass("dx-texteditor-input")
                        .css({ "padding-left": "6px", "height": "100%", "display": "flex", "align-items": "center" })
                        .text(texto)
                        .appendTo(fieldElement);
                });
            } else {
                texto = "Algunos";
            }

            return $("<div>")
                .addClass("dx-texteditor-input")
                .css({ "padding-left": "6px", "height": "100%", "display": "flex", "align-items": "center" })
                .text(texto);
        },
        contentTemplate: function (e) {
            const $content = $("<div>").css({
                display: "flex",
                flexDirection: "column",
                height: "100%"
            });

            const $list = $("<div>").dxList({
                dataSource: e.component.getDataSource(),
                searchEnabled: true,
                searchExpr: ["StrIdProducto", "StrDescripcion"],
                searchMode: "contains",
                selectionMode: "multiple",
                showSelectionControls: true,
                selectedItemKeys: e.component.option("value"),
                pageLoadMode: "scrollBottom",
                applyValueMode: 'useButtons',
                height: "100%",
                onSelectionChanged: function (args) {
                    e._selectedKeys = args.component.option("selectedItemKeys");
                },
                itemTemplate: function (datos) {
                    return `${datos.StrIdProducto} - ${datos.StrDescripcion}`;
                }
            });

            const $botones = $("<div>").css({
                display: "flex",
                justifyContent: "center",
                gap: "10px",
                padding: "10px",
                borderTop: "1px solid #ddd"
            });

            const $btnAceptar = $("<div>").dxButton({
                text: "Aceptar",
                type: "normal",
                stylingMode: "contained",
                width: 100,
                onClick: function () {
                    const selectedKeys = e._selectedKeys ? e._selectedKeys : [];
                    const store = e.component.getDataSource().store();
                    store.totalCount().done(function (totalCount) {
                        if (selectedKeys.length === totalCount) {
                            e.component.option("value", []);
                        } else {
                            e.component.option("value", selectedKeys);
                        }

                        e.component.close();
                    });
                }
            });

            const $btnTodos = $("<div>").dxButton({
                text: "Todos",
                type: "normal",
                stylingMode: "contained",
                width: 100,
                onClick: function () {
                    e.component.option("value", []);
                    const list = $list.dxList("instance");
                    list.unselectAll();
                    e._selectedKeys = [];
                    e.component.close();
                }
            });

            $botones.append($btnAceptar).append($btnTodos);

            $content.append($list).append($botones);
            return $content;
        },
        onValueChanged: function (e) {
            Datos_Promocion_StrProducto = e.value;
        }
    });

    CargarListaLookupC('/api/Descuentos/ConsultarNew?valida_permiso=false', "txtPromocion_StrDescuento", "", "StrIdDescuento", "StrDescripcion");
    $("#txtPromocion_StrDescuento").dxLookup({
        label: "Descuento",
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        searchEnabled: true,
        displayExpr: "StrDescripcion",
        valueExpr: "StrIdDescuento",
        onValueChanged: function (data) {
            Datos_Promocion_StrDescuento = data.value;
        },
    });

    $('#txtPromocion_IntDescuento').dxNumberBox({
        label: "Porcentaje",
        min: 0,
        max: 1,
        step: 0.01,
        accessKey: 'Promocion_IntDescuento',
        format: {
            type: "percent",
            precision: ptro_gen_porcentaje_decimales
        },
        inputAttr: {
            style: "text-align:right;",
        },
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Promocion_IntDescuento = data.value;
        },
    });

    $("#txtPromocion_StrTercero").dxDropDownBox({
        dataSource: {
            store: DevExpress.data.AspNet.createStore({
                key: 'StrIdTercero',
                loadUrl: sessionStorage.getItem("RutaServicios") + '/api/Terceros/ConsultarNew?valida_permiso=false',
                loadParams: { select: "[ 'StrIdTercero','StrNombre']" },
                onBeforeSend: function (method, ajaxOptions) {
                    ajaxOptions.data.sort = '[{"selector":"StrIdTercero","desc":false}]';
                    ajaxOptions.headers = {
                        "Authorization": "Bearer " + sessionStorage.getItem("Token")
                    };
                },
            }),
            paginate: true,
            pageSize: 20
        },
        label: "Terceros",
        valueExpr: "StrIdTercero",
        displayExpr: "StrNombre",
        //value: Datos_Promocion_StrProducto,
        showClearButton: false,
        deferRendering: false,
        fieldTemplate: function (selectedItems, fieldElement) {
            const value = this.option("value");
            let texto = "";

            if (!value || value.length === 0 || value == "*") {
                texto = "Todos";
            } else if (value.length === 1) {
                const store = this.getDataSource().store();
                const id = value[0];
                store.byKey(id).done(function (item) {
                    texto = item.StrNombre;
                    fieldElement.empty();
                    return $("<div>")
                        .addClass("dx-texteditor-input")
                        .css({ "padding-left": "6px", "height": "100%", "display": "flex", "align-items": "center" })
                        .text(texto)
                        .appendTo(fieldElement);
                });
            } else {
                texto = "Algunos";
            }

            return $("<div>")
                .addClass("dx-texteditor-input")
                .css({ "padding-left": "6px", "height": "100%", "display": "flex", "align-items": "center" })
                .text(texto);
        },
        contentTemplate: function (e) {
            const $content = $("<div>").css({
                display: "flex",
                flexDirection: "column",
                height: "100%"
            });

            const $list = $("<div>").dxList({
                dataSource: e.component.getDataSource(),
                searchEnabled: true,
                searchExpr: ["StrIdTercero", "StrNombre"],
                searchMode: "contains",
                selectionMode: "multiple",
                showSelectionControls: true,
                selectedItemKeys: e.component.option("value"),
                pageLoadMode: "scrollBottom",
                applyValueMode: 'useButtons',
                height: "100%",
                onSelectionChanged: function (args) {
                    e._selectedKeys = args.component.option("selectedItemKeys");
                },
                itemTemplate: function (datos) {
                    return `${datos.StrIdTercero} - ${datos.StrNombre}`;
                }
            });

            const $botones = $("<div>").css({
                display: "flex",
                justifyContent: "center",
                gap: "10px",
                padding: "10px",
                borderTop: "1px solid #ddd"
            });

            const $btnAceptar = $("<div>").dxButton({
                text: "Aceptar",
                type: "normal",
                stylingMode: "contained",
                width: 100,
                onClick: function () {
                    const selectedKeys = e._selectedKeys ? e._selectedKeys : [];
                    const store = e.component.getDataSource().store();
                    store.totalCount().done(function (totalCount) {
                        if (selectedKeys.length === totalCount) {
                            e.component.option("value", []);
                        } else {
                            e.component.option("value", selectedKeys);
                        }

                        e.component.close();
                    });
                }
            });

            const $btnTodos = $("<div>").dxButton({
                text: "Todos",
                type: "normal",
                stylingMode: "contained",
                width: 100,
                onClick: function () {
                    e.component.option("value", []);
                    const list = $list.dxList("instance");
                    list.unselectAll();
                    e._selectedKeys = [];
                    e.component.close();
                }
            });

            $botones.append($btnAceptar).append($btnTodos);

            $content.append($list).append($botones);
            return $content;
        },
        onValueChanged: function (e) {
            Datos_Promocion_StrTercero = e.value;
        }
    });

    $("#txtPromocion_IntTipoTercero").dxDropDownBox({
        dataSource: {
            store: DevExpress.data.AspNet.createStore({
                key: 'IntIdTipoTercero',
                loadUrl: sessionStorage.getItem("RutaServicios") + '/api/TiposTerceros/ConsultarNew?valida_permiso=false',
                loadParams: { select: "[ 'IntIdTipoTercero','StrDescripcion']" },
                onBeforeSend: function (method, ajaxOptions) {
                    ajaxOptions.data.sort = '[{"selector":"IntIdTipoTercero","desc":false}]';
                    ajaxOptions.headers = {
                        "Authorization": "Bearer " + sessionStorage.getItem("Token")
                    };
                },
            }),
            paginate: true,
            pageSize: 20
        },
        label: "Tipos Tercero",
        valueExpr: "IntIdTipoTercero",
        displayExpr: "StrDescripcion",
        //value: Datos_Promocion_StrProducto,
        showClearButton: false,
        deferRendering: false,
        fieldTemplate: function (selectedItems, fieldElement) {
            const value = this.option("value");
            let texto = "";

            if (!value || value.length === 0 || value == "*") {
                texto = "Todos";
            } else if (value.length === 1) {
                const store = this.getDataSource().store();
                const id = value[0];
                store.byKey(id).done(function (item) {
                    texto = item.StrDescripcion;
                    fieldElement.empty();
                    return $("<div>")
                        .addClass("dx-texteditor-input")
                        .css({ "padding-left": "6px", "height": "100%", "display": "flex", "align-items": "center" })
                        .text(texto)
                        .appendTo(fieldElement);
                });
            } else {
                texto = "Algunos";
            }

            return $("<div>")
                .addClass("dx-texteditor-input")
                .css({ "padding-left": "6px", "height": "100%", "display": "flex", "align-items": "center" })
                .text(texto);
        },
        contentTemplate: function (e) {
            const $content = $("<div>").css({
                display: "flex",
                flexDirection: "column",
                height: "100%"
            });

            const $list = $("<div>").dxList({
                dataSource: e.component.getDataSource(),
                searchEnabled: true,
                searchExpr: ["IntIdTipoTercero", "StrDescripcion"],
                searchMode: "contains",
                selectionMode: "multiple",
                showSelectionControls: true,
                selectedItemKeys: e.component.option("value"),
                pageLoadMode: "scrollBottom",
                applyValueMode: 'useButtons',
                height: "100%",
                onSelectionChanged: function (args) {
                    e._selectedKeys = args.component.option("selectedItemKeys");
                },
                itemTemplate: function (datos) {
                    return `${datos.IntIdTipoTercero} - ${datos.StrDescripcion}`;
                }
            });

            const $botones = $("<div>").css({
                display: "flex",
                justifyContent: "center",
                gap: "10px",
                padding: "10px",
                borderTop: "1px solid #ddd"
            });

            const $btnAceptar = $("<div>").dxButton({
                text: "Aceptar",
                type: "normal",
                stylingMode: "contained",
                width: 100,
                onClick: function () {
                    const selectedKeys = e._selectedKeys ? e._selectedKeys : [];
                    const store = e.component.getDataSource().store();
                    store.totalCount().done(function (totalCount) {
                        if (selectedKeys.length === totalCount) {
                            e.component.option("value", []);
                        } else {
                            e.component.option("value", selectedKeys);
                        }

                        e.component.close();
                    });
                }
            });

            const $btnTodos = $("<div>").dxButton({
                text: "Todos",
                type: "normal",
                stylingMode: "contained",
                width: 100,
                onClick: function () {
                    e.component.option("value", []);
                    const list = $list.dxList("instance");
                    list.unselectAll();
                    e._selectedKeys = [];
                    e.component.close();
                }
            });

            $botones.append($btnAceptar).append($btnTodos);

            $content.append($list).append($botones);
            return $content;
        },
        onValueChanged: function (e) {
            Datos_Promocion_IntTipoTercero = e.value;
        }
    });

    $('#txtPromocion_DatFechaI').dxDateBox({
        label: "Fecha Inicial",
        value: fechaActual,
        type: 'datetime',
        displayFormat: 'yyyy-MM-dd hh:mm a',
        inputAttr: { 'aria-label': 'Date' },
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Promocion_DatFechaI = data.value;

            $('#txtPromocion_DatFechaI').dxDateBox({}).dxValidator({
                validationGroup: ValidarGestionPromocion,
                validationRules: [
                    {
                        type: 'required',
                        message: 'Fecha Inicial requerido(a).'
                    },
                ]
            });
        },
    }).dxValidator({
        validationGroup: ValidarGestionPromocion,
        validationRules: [
            {
                type: 'required',
                message: 'Fecha Inicial requerido(a).'
            },
        ]
    });

    $('#txtPromocion_DatFechaF').dxDateBox({
        label: "Fecha Final",
        value: fechaActual,
        type: 'datetime',
        displayFormat: 'yyyy-MM-dd hh:mm a',
        inputAttr: { 'aria-label': 'Date' },
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Promocion_DatFechaF = data.value;

            $('#txtPromocion_DatFechaF').dxDateBox({}).dxValidator({
                validationGroup: ValidarGestionPromocion,
                validationRules: [
                    {
                        type: 'required',
                        message: 'Fecha Final requerido(a).'
                    },
                ]
            });
        },
    }).dxValidator({
        validationGroup: ValidarGestionPromocion,
        validationRules: [
            {
                type: 'required',
                message: 'Fecha Final requerido(a).'
            },
        ]
    });

    $('#txtPromocion_IntCantidad').dxNumberBox({
        label: "Cantidad",
        min: 0,
        format: {
            type: "fixedPoint",
            precision: ptro_gen_cantidad_decimales
        },
        inputAttr: {
            style: "text-align:right;",
        },
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Promocion_IntCantidad = data.value;
        },
    });

    $('#txtPromocion_IntValor').dxNumberBox({
        label: "Valor",
        min: 0,
        format: {
            type: "fixedPoint",
            precision: ptro_gen_valor_decimales
        },
        inputAttr: {
            style: "text-align:right;",
        },
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Promocion_IntValor = data.value;
        },
    });



    // Botón Guardar
    $("#BtnGuardarPromocion").dxButton({
        tabIndex: codpermiso_Promocion + '03',
        icon: 'save',
        text: "Guardar",
        type: "default",
        validationGroup: ValidarGestionPromocion,
        onClick: function (e) {
            $("#txtPromocion_IntIdOferta").dxNumberBox({}).dxValidator({
                validationGroup: ValidarGestionPromocion,
                validationRules: [
                    {
                        type: "required",
                        message: "Código requerido."
                    }]
            });

            $("#txtPromocion_StrNombre").dxTextBox({}).dxValidator({
                validationGroup: ValidarGestionPromocion,
                validationRules: [
                    {
                        type: "required",
                        message: "Descripción requerido."
                    }, {
                        type: "stringLength",
                        max: 200,
                        min: 1,
                        message: "Descripción no puede ser mayor a 200 caracteres."
                    }]
            });

            $('#txtPromocion_DatFechaI').dxDateBox({}).dxValidator({
                validationGroup: ValidarGestionPromocion,
                validationRules: [
                    {
                        type: 'required',
                        message: 'Fecha Inicial requerido(a).'
                    },
                ]
            });

            $('#txtPromocion_DatFechaF').dxDateBox({}).dxValidator({
                validationGroup: ValidarGestionPromocion,
                validationRules: [
                    {
                        type: 'required',
                        message: 'Fecha Final requerido(a).'
                    },
                ]
            });

            var result = e.validationGroup.validate();
            if (result.isValid) {
                GuardarPromocion();
            }
        }
    });

    // Guardar Promocion
    function GuardarPromocion() {
        //Nuevo
        if (Proceso == "Nuevo") {

            var ObjPromocion = ({
                IntIdOferta: Datos_Promocion_IntIdOferta,
                StrNombre: Datos_Promocion_StrNombre,
                DatFechaI: Datos_Promocion_DatFechaI,
                DatFechaF: Datos_Promocion_DatFechaF,
                IntDescuento: Datos_Promocion_IntDescuento,
                StrDescuento: Datos_Promocion_StrDescuento,
                IntCantidad: Datos_Promocion_IntCantidad,
                IntValor: Datos_Promocion_IntValor,
                TblPromocion: [{
                    DatFechaI: Datos_Promocion_DatFechaI,
                    DatFechaF: Datos_Promocion_DatFechaF,
                    StrLinea: JSON.stringify(Datos_Promocion_StrLinea),
                    StrGrupo: JSON.stringify(Datos_Promocion_StrGrupo) ,
                    StrProducto: JSON.stringify(Datos_Promocion_StrProducto) ,
                    IntDescuento: Datos_Promocion_IntDescuento,
                    StrDescuento: Datos_Promocion_StrDescuento,
                    StrTercero: JSON.stringify(Datos_Promocion_StrTercero) ,
                    IntTipoTercero: JSON.stringify(Datos_Promocion_IntTipoTercero),
                    StrClase: JSON.stringify(Datos_Promocion_StrClase) ,
                    StrTipo: JSON.stringify(Datos_Promocion_StrTipo) ,
                    StrPParametro1: JSON.stringify(Datos_Promocion_StrPParametro1) ,
                    StrBodega: JSON.stringify(Datos_Promocion_StrBodega) ,
                    IntPrecio: Datos_Promocion_IntPrecio,
                    IntCantidad: Datos_Promocion_IntCantidad,
                    IntValor: Datos_Promocion_IntValor,
                    IntLista: Datos_Promocion_IntLista,
                    IntIdOferta: Datos_Promocion_IntIdOferta,
                }]
            });

            SrvOfertas.Guardar(ObjPromocion).then(function (data) {
                data = data.Datos;
                var NuevaPromocion = [{
                    IntIdOferta: data.IntIdOferta,
                    StrNombre: data.StrNombre,
                    DatFechaI: data.DatFechaI,
                    DatFechaF: data.DatFechaF,
                    IntDescuento: data.IntDescuento,
                    StrDescuento: data.StrDescuento,
                    IntCantidad: data.IntCantidad,
                    IntValor: data.IntValor,
                }];

                CodigoPromocionGlobal = data.IdSeguridad;
                $rootScope.cargarPromocion(NuevaPromocion);
                FocoRegistro(data.IdSeguridad);

                PromocionIrAConsulta();
                DevExpress.ui.notify("Registro almacenado con éxito", 'success', 3000);
            }
                , function (response) {
                    $('#Promocion_IdSeguridad').focus();
                });
        }

        //Editar
        if (Proceso == "Editar") {

            var ObjPromocion = ({
                IntIdOferta: Datos_Promocion_IntIdOferta,
                StrNombre: Datos_Promocion_StrNombre,
                DatFechaI: Datos_Promocion_DatFechaI,
                DatFechaF: Datos_Promocion_DatFechaF,
                IntDescuento: Datos_Promocion_IntDescuento,
                StrDescuento: Datos_Promocion_StrDescuento,
                IntCantidad: Datos_Promocion_IntCantidad,
                IntValor: Datos_Promocion_IntValor,
                TblPromocion: [{
                    DatFechaI: Datos_Promocion_DatFechaI,
                    DatFechaF: Datos_Promocion_DatFechaF,
                    StrLinea: JSON.stringify(Datos_Promocion_StrLinea),
                    StrGrupo: JSON.stringify(Datos_Promocion_StrGrupo),
                    StrProducto: JSON.stringify(Datos_Promocion_StrProducto),
                    IntDescuento: Datos_Promocion_IntDescuento,
                    StrDescuento: Datos_Promocion_StrDescuento,
                    StrTercero: JSON.stringify(Datos_Promocion_StrTercero),
                    IntTipoTercero: JSON.stringify(Datos_Promocion_IntTipoTercero),
                    StrClase: JSON.stringify(Datos_Promocion_StrClase),
                    StrTipo: JSON.stringify(Datos_Promocion_StrTipo),
                    StrPParametro1: JSON.stringify(Datos_Promocion_StrPParametro1),
                    StrBodega: JSON.stringify(Datos_Promocion_StrBodega),
                    IntPrecio: Datos_Promocion_IntPrecio,
                    IntCantidad: Datos_Promocion_IntCantidad,
                    IntValor: Datos_Promocion_IntValor,
                    IntLista: Datos_Promocion_IntLista,
                    IntIdOferta: Datos_Promocion_IntIdOferta,
                }]
            });

            SrvOfertas.Editar(ObjPromocion).then(function (data) {
                data = data.Datos;
                var PromocionActualizada = {
                    IntIdOferta: data.IntIdOferta,
                    StrNombre: data.StrNombre,
                    DatFechaI: data.DatFechaI,
                    DatFechaF: data.DatFechaF,
                    IntDescuento: data.IntDescuento,
                    StrDescuento: data.StrDescuento,
                    IntCantidad: data.IntCantidad,
                    IntValor: data.IntValor,
                };

                //Si solo cambio datos de la Promocion, entonces solo hacemos update
                AlmacenPromocion.push([{
                    type: "update",
                    key: CodigoPromocionGlobal,
                    data: PromocionActualizada
                }]);

                CodigoPromocionGlobal = data.IdSeguridad;
                limpiarPromocion();
                FocoRegistro(data.IdSeguridad);
                DevExpress.ui.notify("Registro actualizado con éxito", 'success', 3000);

                PromocionIrAConsulta();
            }, function (response) {
                $('#Promocion_IdSeguridad').focus();
            });
        }

    }

    function FocoRegistro(registro) {
        setTimeout(function () {
            $("#gridPromocion").dxDataGrid({ focusedRowKey: registro });
        }, 500);
    }

    //Nuevo
    $rootScope.nuevaPromocion = function () {
        // Limpiar formulario
        limpiarPromocion();

        Proceso = "Nuevo";

        setTimeout(function () {
            $("#txtPromocion_IntIdOferta").dxNumberBox("instance").focus();
        }, 500);
    }

    //Editar
    $rootScope.editarPromocion = function (data, solo_ver) {
        SrvPromocion.ObtenerDetalle(data.IntIdOferta).then(function (resp) {
            PromocionIrAGestion();

            if (solo_ver == undefined) {
                solo_ver = false;
            }

            CodigoPromocionGlobal = data.IdSeguridad;
            Set_Promocion_IntIdOferta(data.IntIdOferta, true);
            Set_Promocion_StrNombre(data.StrNombre, solo_ver);
            Set_Promocion_DatFechaI(data.DatFechaI, solo_ver);
            Set_Promocion_DatFechaF(data.DatFechaF, solo_ver);
            Set_Promocion_IntDescuento(data.IntDescuento, solo_ver);
            Set_Promocion_StrDescuento(data.StrDescuento, solo_ver);
            Set_Promocion_IntCantidad(data.IntCantidad, solo_ver);
            Set_Promocion_IntValor(data.IntValor, solo_ver);
            Set_Promocion_StrBodega(resp.StrBodega, solo_ver);
            Set_Promocion_StrLinea(resp.StrLinea, solo_ver);
            Set_Promocion_StrGrupo(resp.StrGrupo, solo_ver);
            Set_Promocion_StrProducto(resp.StrProducto, solo_ver);
            Set_Promocion_StrTercero(resp.StrTercero, solo_ver);
            Set_Promocion_IntTipoTercero(resp.IntTipoTercero, solo_ver);
            Set_Promocion_StrClase(resp.StrClase, solo_ver);
            Set_Promocion_StrTipo(resp.StrTipo, solo_ver);
            Set_Promocion_StrPParametro1(resp.StrPParametro1, solo_ver);

            Proceso = "Editar";

            setTimeout(function () {
                $("#txtPromocion_StrNombre").dxTextBox("instance").focus();
            }, 500);


            $("#BtnGuardarPromocion").dxButton({
                visible: !solo_ver //Se agrega este proceso para validar si el usuario le dio ver o editar
            });

        })
       

    }

    // Función para limpiar el formulario de Promocion
    limpiarPromocion = function () {
        Set_Promocion_IntIdOferta('', false);
        Set_Promocion_StrNombre('', false);
        Set_Promocion_DatFechaI(fechaActual, false);
        Set_Promocion_DatFechaF(fechaActual, false);
        Set_Promocion_StrLinea([], false);
        Set_Promocion_StrGrupo([], false);
        Set_Promocion_StrProducto([], false);
        Set_Promocion_IntDescuento(0, false);
        Set_Promocion_StrDescuento('', false);
        Set_Promocion_StrTercero([], false);
        Set_Promocion_IntTipoTercero([], false);
        Set_Promocion_StrClase([], false);
        Set_Promocion_StrTipo([], false);
        Set_Promocion_StrPParametro1([], false);
        Set_Promocion_StrBodega([], false);
        Set_Promocion_IntCantidad(0, false);
        Set_Promocion_IntValor(0, false);


        Proceso = "Nuevo";
        $('.validation-summary-errors').remove();

        $("#BtnGuardarPromocion").dxButton({
            visible: true //Se agrega este proceso para validar si el usuario le dio ver o editar
        });
    }

    $("#BtnCancelarPromocion").dxButton({
        tabIndex: codpermiso_Promocion + '18',
        icon: "close",
        text: "Cerrar",
        type: "normal",
        onClick: function (e) {
            PromocionIrAConsulta();
        }
    });
});

// Funciones para asignar valores a los campos
function Set_Promocion_IntIdOferta(IntIdOferta_Promocion, deshabilitado) {
    $('#txtPromocion_IntIdOferta').dxNumberBox({ value: IntIdOferta_Promocion, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Promocion_StrNombre(StrNombre_Promocion, deshabilitado) {
    $('#txtPromocion_StrNombre').dxTextBox({ value: StrNombre_Promocion, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}
function Set_Promocion_DatFechaI(DatFechaI_Promocion, deshabilitado) {
    $('#txtPromocion_DatFechaI').dxDateBox({ value: DatFechaI_Promocion, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Promocion_DatFechaF(DatFechaF_Promocion, deshabilitado) {
    $('#txtPromocion_DatFechaF').dxDateBox({ value: DatFechaF_Promocion, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Promocion_StrLinea(StrLinea_Promocion, deshabilitado) {
    $('#txtPromocion_StrLinea').dxDropDownBox({ value: StrLinea_Promocion, disabled: deshabilitado }).dxValidator({ validationRules: [] });

    const $popupContent = $('#txtPromocion_StrLinea').dxDropDownBox("instance").content();
    const $listElement = $popupContent.find(".dx-list");
    const listInstance = $listElement.dxList("instance");

    if (listInstance) {
        if (StrLinea_Promocion == "*" || StrLinea_Promocion == undefined || StrLinea_Promocion == null || StrLinea_Promocion == []) {
            listInstance.option("selectedItemKeys", []);
        } else {
            listInstance.option("selectedItemKeys", StrLinea_Promocion);
        }
    }
}

function Set_Promocion_StrGrupo(StrGrupo_Promocion, deshabilitado) {
    $('#txtPromocion_StrGrupo').dxDropDownBox({ value: StrGrupo_Promocion, disabled: deshabilitado }).dxValidator({ validationRules: [] });

    const $popupContent = $('#txtPromocion_StrGrupo').dxDropDownBox("instance").content();
    const $listElement = $popupContent.find(".dx-list");
    const listInstance = $listElement.dxList("instance");

    if (listInstance) {
        if (StrGrupo_Promocion == "*" || StrGrupo_Promocion == undefined || StrGrupo_Promocion == null || StrGrupo_Promocion == []) {
            listInstance.option("selectedItemKeys", []);
        } else {
            listInstance.option("selectedItemKeys", StrGrupo_Promocion);
        }
    }
}

function Set_Promocion_StrProducto(StrProducto_Promocion, deshabilitado) {
    $('#txtPromocion_StrProducto').dxDropDownBox({ value: StrProducto_Promocion, disabled: deshabilitado }).dxValidator({ validationRules: [] });

    const $popupContent = $('#txtPromocion_StrProducto').dxDropDownBox("instance").content();
    const $listElement = $popupContent.find(".dx-list");
    const listInstance = $listElement.dxList("instance");

    if (listInstance) {
        if (StrProducto_Promocion == "*" || StrProducto_Promocion == undefined || StrProducto_Promocion == null || StrProducto_Promocion == []) {
            listInstance.option("selectedItemKeys", []);
        } else {
            listInstance.option("selectedItemKeys", StrProducto_Promocion);
        }
    }
}

function Set_Promocion_IntDescuento(IntDescuento_Promocion, deshabilitado) {
    $('#txtPromocion_IntDescuento').dxNumberBox({ value: IntDescuento_Promocion, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Promocion_StrDescuento(StrDescuento_Promocion, deshabilitado) {
    $('#txtPromocion_StrDescuento').dxLookup({ value: StrDescuento_Promocion, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Promocion_StrTercero(StrTercero_Promocion, deshabilitado) {
    $('#txtPromocion_StrTercero').dxDropDownBox({ value: StrTercero_Promocion, disabled: deshabilitado }).dxValidator({ validationRules: [] });

    const $popupContent = $('#txtPromocion_StrTercero').dxDropDownBox("instance").content();
    const $listElement = $popupContent.find(".dx-list");
    const listInstance = $listElement.dxList("instance");

    if (listInstance) {
        if (StrTercero_Promocion == "*" || StrTercero_Promocion == undefined || StrTercero_Promocion == null || StrTercero_Promocion == []) {
            listInstance.option("selectedItemKeys", []);
        } else {
            listInstance.option("selectedItemKeys", StrTercero_Promocion);
        }
    }
}

function Set_Promocion_IntTipoTercero(IntTipoTercero_Promocion, deshabilitado) {
    $('#txtPromocion_IntTipoTercero').dxDropDownBox({ value: IntTipoTercero_Promocion, disabled: deshabilitado }).dxValidator({ validationRules: [] });

    const $popupContent = $('#txtPromocion_IntTipoTercero').dxDropDownBox("instance").content();
    const $listElement = $popupContent.find(".dx-list");
    const listInstance = $listElement.dxList("instance");

    if (listInstance) {
        if (IntTipoTercero_Promocion == "*" || IntTipoTercero_Promocion == undefined || IntTipoTercero_Promocion == null || IntTipoTercero_Promocion == []) {
            listInstance.option("selectedItemKeys", []);
        } else {
            listInstance.option("selectedItemKeys", IntTipoTercero_Promocion);
        }
    }
}

function Set_Promocion_StrClase(StrClase_Promocion, deshabilitado) {
    $('#txtPromocion_StrClase').dxDropDownBox({ value: StrClase_Promocion, disabled: deshabilitado }).dxValidator({ validationRules: [] });

    const $popupContent = $('#txtPromocion_StrClase').dxDropDownBox("instance").content();
    const $listElement = $popupContent.find(".dx-list");
    const listInstance = $listElement.dxList("instance");

    if (listInstance) {
        if (StrClase_Promocion == "*" || StrClase_Promocion == undefined || StrClase_Promocion == null || StrClase_Promocion == []) {
            listInstance.option("selectedItemKeys", []);
        } else {
            listInstance.option("selectedItemKeys", StrClase_Promocion);
        }
    }
}

function Set_Promocion_StrTipo(StrTipo_Promocion, deshabilitado) {
    $('#txtPromocion_StrTipo').dxDropDownBox({ value: StrTipo_Promocion, disabled: deshabilitado }).dxValidator({ validationRules: [] });

    const $popupContent = $('#txtPromocion_StrTipo').dxDropDownBox("instance").content();
    const $listElement = $popupContent.find(".dx-list");
    const listInstance = $listElement.dxList("instance");

    if (listInstance) {
        if (StrTipo_Promocion == "*" || StrTipo_Promocion == undefined || StrTipo_Promocion == null || StrTipo_Promocion == []) {
            listInstance.option("selectedItemKeys", []);
        } else {
            listInstance.option("selectedItemKeys", StrTipo_Promocion);
        }
    }
}

function Set_Promocion_StrPParametro1(StrPParametro1_Promocion, deshabilitado) {
    $('#txtPromocion_StrPParametro1').dxDropDownBox({ value: StrPParametro1_Promocion, disabled: deshabilitado }).dxValidator({ validationRules: [] });

    const $popupContent = $('#txtPromocion_StrPParametro1').dxDropDownBox("instance").content();
    const $listElement = $popupContent.find(".dx-list");
    const listInstance = $listElement.dxList("instance");

    if (listInstance) {
        if (StrPParametro1_Promocion == "*" || StrPParametro1_Promocion == undefined || StrPParametro1_Promocion == null || StrPParametro1_Promocion == []) {
            listInstance.option("selectedItemKeys", []);
        } else {
            listInstance.option("selectedItemKeys", StrPParametro1_Promocion);
        }
    }
}

function Set_Promocion_StrBodega(StrBodega_Promocion, deshabilitado) {
    $('#txtPromocion_StrBodega').dxDropDownBox({ value: StrBodega_Promocion, disabled: deshabilitado }).dxValidator({ validationRules: [] });

    const $popupContent = $('#txtPromocion_StrBodega').dxDropDownBox("instance").content();
    const $listElement = $popupContent.find(".dx-list");
    const listInstance = $listElement.dxList("instance");

    if (listInstance) {
        if (StrBodega_Promocion == "*" || StrBodega_Promocion == undefined || StrBodega_Promocion == null || StrBodega_Promocion == []) {
            listInstance.option("selectedItemKeys", []);
        } else {
            listInstance.option("selectedItemKeys", StrBodega_Promocion);
        }
    }
}

function Set_Promocion_IntCantidad(IntCantidad_Promocion, deshabilitado) {
    $('#txtPromocion_IntCantidad').dxNumberBox({ value: IntCantidad_Promocion, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Promocion_IntValor(IntValor_Promocion, deshabilitado) {
    $('#txtPromocion_IntValor').dxNumberBox({ value: IntValor_Promocion, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}



// Mostrar lista de Promocion
function PromocionIrAConsulta() {
    $("#PnlGridPromocion").show();
    $("#PnlGestionPromocion").hide();
}

// Mostrar formulario de gestión de Promocion
function PromocionIrAGestion() {
    $("#PnlGridPromocion").hide();
    $("#PnlGestionPromocion").show();
}
