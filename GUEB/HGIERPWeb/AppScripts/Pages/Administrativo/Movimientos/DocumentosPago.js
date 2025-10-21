var Agregar = false;
var Editar = false;
var Eliminar = false;
var Documento_Pago_Indice = 100;
var Documento_Banco_Pago_Indice = 2000;
var DocumentosPago_Storage = [];
var DocumentosBancoPago_Storage = [];
var guardando_detalle_pago_en_proceso = false;
var guardando_banco_pago_en_proceso = false;
var txt_hgi_Documento_pago_idSeguridad = "";
var Datos_F4_Transaccion = [];
var Datos_F4_Concepto = [];
var Datos_F4_Cuenta = [];
var Datos_F4_CuentaEQ = [];
var Datos_F4_Naturaleza = [];
var Datos_F4_Tercero = [];
var Datos_F4_FormaPago = [];
var Datos_F4_Banco = [];

var Datos_Cuenta_Mov;
var cartera_filtrada = [];
var index_pago;
var index_banco;
var GridNaturaleza_Banco = false;

var saldoCateraDoc = 0;

AlmacenDocumentosPagos = new DevExpress.data.ArrayStore({
    key: "IdSeguridad",
    data: DocumentosPago_Storage
});

var AlmacenDocumentosbancoPagos = new DevExpress.data.ArrayStore({
    key: "IdSeguridad",
    data: DocumentosBancoPago_Storage
});

var
    Datos_DocumentosPago_Fecha,
    Datos_DocumentosPago_F_Pago,
    Datos_DocumentosPago_Banco,
    Datos_DocumentosPago_Pago,
    Datos_DocumentosPago_Diferencia,
    Datos_DocumentosPago_Observaciones;

var txt_hgi_DocumentosPago_Tercero = "";
var txt_hgi_DocumentosPago_Transaccion = "";

var detalle_pago_en_blanco = {
    habilitar_documento: true,
    detalles: [{
        "IdSeguridad": "",
        "IntTipoRecibo": "",
        "Tr": "",
        "IntRecibo": "",
        "Doc": "",
        "IntRegistro": "",
        "Cpto": "",
        "StrCuentaNIIF": "",
        "StrCuentaPCGA": "",
        "Tercero": "",
        "DocRef": "",
        "Valor": "",
        "Base": "",
        "Base2": "",
        "Detalle": "",
        "N": "",
        "Tipo": "",
        "Grupo": "",
        "Cuota": ""
    }]
}
var detalle_banco_en_blanco = {
    habilitar_documento: true,
    banco: [{
        "IdSeguridad": "",
        "IntTipoRecibo": "",
        "IntRecibo": "",
        "IntRegistro": "",
        "FPago": "",
        "Banco": "",
        "DocRef": "",
        "Valor": "",
        "N": ""
    }]
};

var txtDocumento_Lista_Transacciones = "";
var txtDocumento_Numero_Documento = "";
var fecha_inicio = new Date().toDateString();
var fecha_fin = new Date().toDateString();
var txt_hgi_Filtro_Documento_Pago_Tercero = "";

var configuracion_recibo_documento_pago = { pagos_tipo_pago: false, pagos_maneja_tercero: false, pagos_maneja_cuenta: false, pagos_maneja_base: false, modo_contable_empresa: "0", modo_contable_usuario: "0" };

app.controller('DocumentosPagoConsultaController', function DocumentosPagoConsultaController($scope, $rootScope, $location, SrvComboTabla, SrvListaGenerica, SrvDocPagos, SrvTerceros, SrvTransacciones, SrvConceptosPago, SrvPlanContable, SrvDocPagos, SrvDocumentosElectronicos) {

    $scope.Aplicativo = JSON.parse(sessionStorage.getItem("AplicacionCodigo"));

    //window.onload = function () {
    //	var pos = window.name || 0;
    //	window.scrollTo(0, pos);
    //}
    //window.onunload = function () {
    //	window.name = self.pageYOffset || (document.documentElement.scrollTop + document.body.scrollTop);
    //}

    $(document).ready(function () {
        if (document.location.hash) $('a[href="' + document.location.hash + '"]').addClass('select');
    });

    txtDocumento_Lista_Transacciones = "";
    txtDocumento_Numero_Documento = "";
    fecha_inicio = new Date().toDateString();
    fecha_fin = new Date().toDateString();

    var now = new Date().toDateString();

    //Tercero
    CargarListaLookup("/api/Terceros/Obtener?valida_permiso=false", "Filtro_Documento_Pago_Tercero", "Tercero", "StrIdTercero", "StrNombre", 4);
    $("#Filtro_Documento_Pago_Tercero").dxLookup({
        label: "Tercero",
        tabIndex: 4,
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (e) {
            txt_hgi_Filtro_Documento_Pago_Tercero = e.value;
        },
    });

    // Fecha Inicial
    $("#DocumentoPago_Consulta_FechaInicial").dxDateBox({
        label: "Fecha Inicial",
        value: now,
        width: '100%',
        displayFormat: "yyyy-MM-dd",
        onValueChanged: function (data) {
            fecha_inicio = new Date(data.value).toDateString();
            $("#DocumentoPago_Consulta_FechaFinal").dxDateBox({ min: fecha_inicio });
        }

    });

    $("#DocumentoPago_Consulta_FechaFinal").dxDateBox({
        label: "Fecha Final",
        value: now,
        width: '100%',
        displayFormat: "yyyy-MM-dd",
        onValueChanged: function (data) {
            fecha_fin = new Date(data.value).toDateString();
            $("#DocumentoPago_Consulta_FechaInicial").dxDateBox({ max: fecha_fin });
        }

    });

    //Carga de transacciones
    SrvTransacciones.ObtenerPorTipo(2).then(function (datos) {
        var DocumentosDatosTransacciones = function () {
            return new DevExpress.data.CustomStore({
                loadMode: "raw",
                key: "Codigo",
                load: function () {
                    return JSON.parse(JSON.stringify(datos));
                }
            });
        };



        $("#filtros_DocumentoPago_Transaccion").dxDropDownBox({
            label: "Transacción",
            dropDownOptions: { width: 500 },
            valueExpr: "Codigo",
            placeholder: "Seleccione un Item",
            displayExpr: "Descripcion",
            showClearButton: true,
            dataSource: DocumentosDatosTransacciones(),
            contentTemplate: function (e) {
                var value = e.component.option("value"),
                    $dataGrid = $("<div>").dxDataGrid({
                        dataSource: e.component.option("dataSource"),
                        allowColumnResizing: true,
                        columns:
                            [
                                {
                                    caption: "Id",
                                    dataField: "Codigo",
                                    width: "15%"
                                },
                                {
                                    caption: "Descripción",
                                    dataField: "Descripcion",
                                    title: "Descripcion",

                                }],
                        hoverStateEnabled: true,
                        paging: { enabled: true, pageSize: 10 },
                        filterRow: { visible: true },
                        scrolling: { mode: "virtual" },
                        height: 300,
                        selection: { mode: "multiple" },
                        selectedRowKeys: value,
                        onSelectionChanged: function (selectedItems) {
                            var keys = selectedItems.selectedRowKeys;
                            e.component.option("value", keys);
                            txtDocumento_Lista_Transacciones = keys;
                        }
                    });

                dataGrid = $dataGrid.dxDataGrid("instance");

                e.component.on("valueChanged", function (args) {
                    var value = args.value;
                    dataGrid.selectRows(value, false);



                    $("#filtros_DocumentoPago_Transaccion").dxDropDownBox({
                        buttons: [{
                            name: "btnaceptar",
                            location: "before",
                            options: {
                                icon: "check",
                                type: "default",
                                visible: true,
                                onClick: function () {
                                    $("#filtros_DocumentoPago_Transaccion").dxDropDownBox("instance").close();
                                    $("#filtros_DocumentoPago_Transaccion").dxDropDownBox({
                                        buttons: [{
                                            options: {
                                                visible: false,
                                            }
                                        }]
                                    });

                                }
                            }
                        }]
                    });



                });

                return $dataGrid;
            }
        });


        $("#DocumentoPago_Consulta_FechaInicial").dxDateBox({ value: new Date().toDateString() });
        $("#DocumentoPago_Consulta_FechaFinal").dxDateBox({ value: new Date().toDateString() });
    });


    $("#filtros_DocumentoPago_NumeroDocumento").dxNumberBox({
        label: "Número Documento",
        onValueChanged: function (data) {
            txtDocumento_Numero_Documento = data.value;
        }
    });

    $scope.ButtonOptionsConsultar = {
        text: 'Consultar',
        type: 'default',
        tabIndex: 5,
        onClick: function (e) {
            $rootScope.ObtenerDocumentosP(txtDocumento_Lista_Transacciones, fecha_inicio, fecha_fin, txtDocumento_Numero_Documento, txt_hgi_Filtro_Documento_Pago_Tercero);

            var filtros = {
                transacciones: (txtDocumento_Lista_Transacciones == undefined || txtDocumento_Lista_Transacciones == "") ? "" : txtDocumento_Lista_Transacciones,
                fecha_inicio: new Date(fecha_inicio).toDateString(),
                fecha_fin: new Date(fecha_fin).toDateString(),
                documento: (txtDocumento_Numero_Documento == undefined || txtDocumento_Numero_Documento == "") ? "" : txtDocumento_Numero_Documento,
                tercero: (txt_hgi_Filtro_Documento_Pago_Tercero == undefined || txt_hgi_Filtro_Documento_Pago_Tercero == "") ? "" : txt_hgi_Filtro_Documento_Pago_Tercero
            };
            var filtrojson = JSON.stringify(filtros);
            sessionStorage.setItem("Filtro_Documentos", filtrojson);
        }
    };

    //Obtener lista de documentos
    $rootScope.ObtenerDocumentosP = function (Transacciones, f_inicio, f_fin, Documento, Tercero) {
        var existe_diferencia = false;
        $("#wait2").show();
        SrvDocPagos.ObtenerGeneral(Transacciones, f_inicio, f_fin, Documento, Tercero).then(function (Documentos) {
            $("#wait2").hide();

            Eliminar = Documentos.Eliminar;
            Editar = Documentos.Editar;
            Agregar = Documentos.Ingresar;
            Documentos = Documentos.Datos;
            $("#ListagridDocumentosPago").dxDataGrid({
                "export": {
                    enabled: true,
                    fileName: "DocumentosPagos",
                    id: "BtnExportar",
                    allowExportSelectedData: false, texts: { exportAll: "Exportar a Excel" }
                },
                groupPanel: {
                    visible: true
                },
                dataSource: Documentos,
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
                                $rootScope.ObtenerDocumentosP(txtDocumento_Lista_Transacciones, fecha_inicio, fecha_fin, txtDocumento_Numero_Documento, txt_hgi_Filtro_Documento_Pago_Tercero);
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
                                    $rootScope.LimpiarDocumentoPago();
                                    DocumentosPagoIrAGestion();
                                }
                            }
                        })
                },
                onContentReady: function (e) {
                    if (existe_diferencia) {
                        $(".DifenciaPagoDocumentos").attr("class", "ExisteDifenciaPagoDocumentos");
                    } else {
                        $(".DifenciaPagoDocumentos").removeClass("ExisteDifenciaPagoDocumentos");
                    }

                    if (Agregar) {
                        $("#BtnAgregarDocumento").dxButton({
                            icon: "plus",
                            onClick: function (e) {
                                //console.log("Funcion para crear nuevo Documento");
                            }
                        });
                    }
                },
                onFocusedRowChanged: function (e) {
                    try {
                        CodigoProductoGlobal = e.row.key;
                    } catch (e) {
                        $("#ListagridDocumentosPago").dxDataGrid("instance").refresh();
                    }
                }
                , onCellPrepared: function (options) {
                    var fieldData = options.value,
                        fieldHtml = "";
                    try {

                        if (options.column.dataField == "IntPago" || options.column.dataField == "IntBanco") {
                            if (fieldData != undefined) {
                                var resultado = FormatoHgi.monto(fieldData, ptro_gen_valor_decimales);
                                options.cellElement.html(resultado);
                            }
                        }
                        //if (options.column.dataField == "IntDiferencia") {
                        //    if (fieldData != undefined) {
                        //        if (fieldData != 0) {
                        //            existe_diferencia = true;
                        //        }
                        //    }
                        //}
                    } catch (err) {
                    }

                },
                columns: [
                    {
                        caption: "Gestión",
                        width: 100,
                        showInColumnChooser: false,
                        cellTemplate: function (container, options) {

                            try {
                                Editar = (Editar == true || Editar == "visibility") ? "visibility" : "hidden";
                            } catch (e) { }


                            try {
                                Eliminar = (Eliminar == true || Eliminar == "visibility") ? "visibility" : "hidden";
                            } catch (e) { }


                            $("<div style='display: flex; justify-content: space-around; flex-wrap: nowrap;'>")
                                .append(
                                    $("<a style='scale: 1.2; text-decoration: none; display:inline-block' title='Ver' class='dx-link dx-link-edit dx-icon-info dx-ver-gestion'></a>&nbsp;&nbsp; ").dxButton({
                                        elementAttr: { title: "Ver" },
                                        onClick: function () {
                                            $rootScope.ConsultarDocumentoPago(options.data.IntRecibo, options.data.StrTransaccion);
                                            DocumentosPagoIrAGestion();
                                        }
                                    }).removeClass("dx-button dx-button-normal dx-widget")
                                )
                                .append($(""))
                                .appendTo(container);
                        }
                    }, {
                        caption: "Transacción",
                        dataField: "IntTransaccion",
                        dataType: "string",
                    }, {
                        caption: "Recibo",
                        dataField: "IntRecibo",
                        dataType: "string",
                    },
                    //{
                    //	caption: "Doc. Ref",
                    //	dataField: "IntDocRef",
                    //	dataType: "string",
                    //	visible: false
                    //}
                    //,
                    {
                        caption: "Fecha",
                        dataField: "DatFecha",
                        dataType: "date",
                        format: "yyyy-MM-dd",
                    }, {
                        caption: "Vencimiento",
                        dataField: "DatVencimiento",
                        dataType: "date",
                        format: "yyyy-MM-dd",
                        visible: false
                    }, {
                        caption: "Identificación",
                        dataField: "StrTercero",
                    }, {
                        caption: "Nombre",
                        dataField: "Nombre_Tercero",
                        dataType: "string"
                    },
                    {
                        caption: "Pago",
                        dataField: "IntPago",

                    },
                    {
                        caption: "Banco",
                        dataField: "IntBanco",

                    },
                    {
                        caption: "Diferencia",
                        //dataField: "IntDiferencia",
                        cellTemplate: function (container, options) {
                            var valor = (options.data.IntBanco - options.data.IntPago);

                            if (valor != 0) {
                                valor = FormatoHgi.monto(valor, ptro_gen_valor_decimales);
                                $("<div style='font-weight: 700; color: red;  padding:2px; text-align: right;'>")
                                    //$("<div style='background-color: red; color: white;  padding:2px;'>")
                                    .append(valor)
                                    .appendTo(container);
                            } else {
                                valor = FormatoHgi.monto(valor, ptro_gen_valor_decimales);
                                $("<div style='font-weight: 700; padding:2px; text-align: right;'>")
                                    .append(valor)
                                    .appendTo(container);
                            }
                        },
                    }
                ]
            });
        });
    }

    $scope.ButtonOptionsPagoLimpiarFiltro = {
        icon: "clearformat",
        tabIndex: 6,
        onClick: function (e) {
            $("#filtros_DocumentoPago_Transaccion").dxDropDownBox({ value: "" });
            $("#Filtro_Documento_Pago_Tercero").dxLookup({ value: "" });
            txtDocumento_Lista_Transacciones = "";
            $("#filtros_DocumentoPago_NumeroDocumento").dxNumberBox({ value: "" });
            $("#DocumentoPago_Consulta_FechaInicial").dxDateBox({ value: new Date().toDateString() });
            $("#DocumentoPago_Consulta_FechaFinal").dxDateBox({ value: new Date().toDateString() });

        },
        onInitialized: function (e) {
            setTimeout(function () {
                $('div[data-dx-button="ButtonOptionsPagoLimpiarFiltro"]').prop('title', 'Limpiar Filtros');
            }, 1000);
        }
    };

    txt_hgi_Filtro_Documento_Pago_Tercero = "*";
    //Consulta Inicial de pagos
    $rootScope.ObtenerDocumentosP(txtDocumento_Lista_Transacciones, fecha_inicio, fecha_fin, txtDocumento_Numero_Documento, txt_hgi_Filtro_Documento_Pago_Tercero);
});

app.controller('DocumentosPagoController', function DocumentosPagoController($scope, $routeParams, $rootScope, $location, SrvComboTabla, SrvListaGenerica, SrvDocPagos, SrvTerceros, SrvTransacciones, SrvConceptosPago, SrvPlanContable, SrvDocPagos, SrvDatosFijos, SrvFormasPago, SrvBancos, SrvDocumentos) {

    var Valores_Defecto = JSON.parse(sessionStorage.getItem("Valores_Defecto"));

    $scope.Aplicativo = JSON.parse(sessionStorage.getItem("AplicacionCodigo"));

    $rootScope.CajaPuntoVenta = "0";

    var Documento_impreso_pagos = false;

    var now = new Date().toDateString();

    $('#lbltituloPagina').text("Documentos de Pago");
    $('#lblRutaPagina').text("DocumentosPago");

    var ValidarGestionDocumentosPago = "ValidarGestionDocumentosPago";
    $("#summary_Documentos_Pago").dxValidationSummary({
        validationGroup: ValidarGestionDocumentosPago
    });

    var ValidarGestionDocumentoDetallePagos = "ValidarGestionDocumentoDetallePagos";

    $("#summary_condocumento_detalle").dxValidationSummary({
        validationGroup: ValidarGestionDocumentoDetallePagos,
    });

    //Eliminar Documento
    function EliminarDocumentoPago(IdSeguridad) {
        SrvDocPagos.Eliminar(IdSeguridad).then(function (data) {
            $rootScope.LimpiarDocumentoPago();
            $("#lbldocumento_existencia").text("");

            try {
                if (data != "" && data != undefined) {
                    DevExpress.ui.notify(data, 'success', 3000);
                }
            } catch (e) {
            }
        });
    }

    // Transacción
    CargarListaLookup("/api/Transacciones/ObtenerLista?tipo=2", "TxtDocumentosPago_Transaccion", "Transacciones", "IntIdTransaccion", "StrDescripcion", 20000);
    $("#TxtDocumentosPago_Transaccion").dxLookup({
        label: "Transacción",
        tabIndex: 20000,
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (e) {
            $rootScope.LimpiarDocumentoPagoTrx();
            txt_hgi_DocumentosPago_Transaccion = e.value;

            // Validar campo vacío
            if (txt_hgi_DocumentosPago_Transaccion == "" || txt_hgi_DocumentosPago_Transaccion == null) {
                $("#TxtDocumentosPago_Transaccion").dxLookup({}).dxValidator({
                    validationGroup: ValidarGestionDocumentosPago,
                    validationRules: [
                        {
                            type: 'required',
                            message: 'El campo Transacción es requerido'
                        }]
                });
            }

            $scope.TeclaEnterDocumentoPagosTransaccionesCtrl();
        },
    }).dxValidator({
        validationGroup: ValidarGestionDocumentosPago,
        validationRules: [
            {
                type: 'required',
                message: 'El campo Transacción es requerido'
            }]
    });

    // Documento
    $("#TxtDocumentosPago_Documento").dxNumberBox({
        label: "Documento",
        tabIndex: 0,
        name: "Documento",
        inputAttr: {
            id: "TxtDocumentosPago_Documento_Cursor"
        },
        onKeyDown: function (data) {
            if (data.event.key == "Enter") {
                $rootScope.ConsultarDocumentoPago($("#TxtDocumentosPago_Documento_Cursor").val(), txt_hgi_DocumentosPago_Transaccion);
            }
        }
    });

    // Tercero
    CargarListaLookup("/api/Terceros/Obtener?valida_permiso=false", "TxtDocumentosPago_Tercero", "Tercero", "StrIdTercero", "StrNombre", 20001);
    $("#TxtDocumentosPago_Tercero").dxLookup({
        label: "Tercero",
        tabIndex: 20001,
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (e) {
            txt_hgi_DocumentosPago_Tercero = e.value;

            transaccion = txt_hgi_DocumentosPago_Transaccion;
            documento = $("#TxtDocumentosPago_Documento_Cursor").val();

            // Validar campo vacío
            if (txt_hgi_DocumentosPago_Tercero == '' || txt_hgi_DocumentosPago_Tercero == null) {
                $("#TxtDocumentosPago_Tercero").dxLookup({}).dxValidator({
                    validationGroup: ValidarGestionDocumentosPago,
                    validationRules: [
                        {
                            type: 'required',
                            message: 'El campo Tercero es requerido'
                        }]
                });
            }

            if (txt_hgi_Documento_pago_idSeguridad != "" && txt_hgi_Documento_pago_idSeguridad != undefined && (transaccion != undefined || transaccion != "")) {

                if (documento == "") {
                    if (e.previousValue != null && e.previousValue != "") {
                        $("#gridCartera").dxDataGrid({ dataSource: "" });
                        DevExpress.ui.notify("Debe ingresar el numero del documento o guardarlo", 'error', 3000);
                    }
                } else {
                    if (e.value != null || e.value != '') {
                        setTimeout(function () {
                            GuardarEncabezadoPago(false);
                        }, 500);
                    }
                }
            }
        },
    }).dxValidator({
        validationGroup: ValidarGestionDocumentosPago,
        validationRules: [
            {
                type: 'required',
                message: 'El campo Tercero es requerido'
            }]
    });

    // Fecha
    $("#TxtDocumentosPago_Fecha").dxDateBox({
        label: "Fecha",
        tabIndex: 20002,
        type: "date",
        displayFormat: "yyyy-MM-dd",
        value: new Date(now).toDateString()
    });

    // Fecha de pago
    $("#TxtDocumentosPago_F_Pago").dxDateBox({
        label: "Fecha de pago",
        tabIndex: 20003,
        type: "date",
        displayFormat: "yyyy-MM-dd",
        value: new Date(now).toDateString()
    });

    // Botón Grabar
    $("#BtnGrabarDocumentosPago").dxButton({
        icon: "save",
        text: "Guardar",
        type: "success",
        tabIndex: 20004,
        disabled: true,
        validationGroup: ValidarGestionDocumentosPago,
        onClick: function (e) {

            // Validar campo vacío
            if (txt_hgi_DocumentosPago_Transaccion == "" || txt_hgi_DocumentosPago_Transaccion == null) {
                $("#TxtDocumentosPago_Transaccion").dxLookup({}).dxValidator({
                    validationGroup: ValidarGestionDocumentosPago,
                    validationRules: [
                        {
                            type: 'required',
                            message: 'El campo Transacción es requerido'
                        }]
                });
            }

            // Validar campo vacío
            if (txt_hgi_DocumentosPago_Tercero == '' || txt_hgi_DocumentosPago_Tercero == null) {
                $("#TxtDocumentosPago_Tercero").dxLookup({}).dxValidator({
                    validationGroup: ValidarGestionDocumentosPago,
                    validationRules: [
                        {
                            type: 'required',
                            message: 'El campo Tercero es requerido'
                        }]
                });
            }

            var result = e.validationGroup.validate();
            if (result.isValid) {
                GuardarEncabezadoPago();
            } else {
                abrirModal("modal_Documento_validacion");
            }
        },
    });


    $("#BtnCerrarDocumentosPago").dxButton({
        tabIndex: 14,
        icon: "undo",
        text: "Atras",
        type: "default",
        onClick: function (e) {
            DocumentosPagoIrAConsulta();
            $rootScope.ObtenerDocumentosP(txtDocumento_Lista_Transacciones, fecha_inicio, fecha_fin, txtDocumento_Numero_Documento, txt_hgi_Filtro_Documento_Pago_Tercero);
        }
    });

    $("#BtnNuevoDocumentosPago").dxButton({
        icon: "add",
        text: "Nuevo",
        //type: "default",
        onClick: function (e) {
            //window.location.assign("../Masters/Master.html#!/DocumentosPago");
            $rootScope.LimpiarDocumentoPago();
            DocumentosPagoIrAGestion();
        }
    });

    $("#BtnAnularDocumentosPago").dxButton({
        tabIndex: 14,
        icon: "close",
        text: "Eliminar",
        type: "danger",
        disabled: true,
        onClick: function (e) {
            LoadSwalConfirm('warning', 'Notificacion', '¿Desea eliminar el registro ?', 'btn btn-warning', 'Aceptar', 'btn btn-light', 'Cancelar', EliminarDocumentoPago, txt_hgi_Documento_pago_idSeguridad);
        }
    });

    $(window).focus(function (e) {
        try {
            if (Documento_impreso_pagos) {
                $("#wait2").show();
                setTimeout(function () {
                    $rootScope.ConsultarDocumentoPago($("#TxtDocumentosPago_Documento_Cursor").val(), txt_hgi_DocumentosPago_Transaccion);
                    //angular.element('#DocumentosGestionController').scope().ConsultarDocumentoCtrl();
                    Documento_impreso_pagos = false;
                    $("#wait2").hide();
                }, 100);

            }
        } catch (e) {

        }
    });

    $("#BtnImprimirDocumentosPago").dxButton({
        tabIndex: 14,
        icon: "print",
        text: "Imprimir",
        type: "default",
        disabled: true,
        onClick: function (e) {
            Documento_impreso_pagos = true;

            if (configuracion_recibo_documento_pago.tipo_documento > 0) {
                if (url_pdf != "" && url_pdf != undefined && url_pdf != null) {
                    window.open(url_pdf);
                } else {
                    SrvDocumentosElectronicos.ObtenerDocumento(txt_hgi_Documento_pago_idSeguridad, txt_hgi_DocumentosPago_Transaccion).then(function (data) {
                        if (data.Ruta_Plataforma != "No se encontró una configuración para el ambiente y la versión solicitados.") {
                            window.open(data.Ruta_Plataforma + "/Views/ReportDesigner/ReportViewer.aspx?Documento=" + data.Documento + "&Configuracion=" + data.Configuracion);
                        } else {
                            LoadSwalBasic('error', 'Proceso', "Debe configurar un ambiente en la transacción", 'btn btn-danger', 'Aceptar');
                        }
                    });

                }
            }
            else {

                $.ajax({
                    url: sessionStorage.getItem("RutaServicios") + '/api/ObtenerAutenticacion', type: 'GET',
                    headers:
                    {
                        'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                    },
                    success: function (datos) {
                        OpenNewWindowPost(sessionStorage.getItem("RutaServicios") + "/Views/ReportViewer.aspx", {
                            auth: JSON.stringify(datos),
                            id_seguridad: txt_hgi_Documento_pago_idSeguridad,
                            tipo_documento: configuracion_recibo_documento_pago.tipo_transaccion,
                            codigo_transaccion: txt_hgi_DocumentosPago_Transaccion,
                            numero_documento: $("#TxtDocumentosPago_Documento").dxNumberBox("instance").option().value
                        });
                    }
                });
            }
        }
    })

    $("#TxtDocumentosPago_Banco").dxNumberBox({
        label: "Banco",
        tabIndex: 11,
        readOnly: true,
        name: "Banco",
        format: "#,##0.00",
        inputAttr: {
            style: "text-align:right;",
        },
        onValueChanged: function (data) {
            Datos_DocumentosPago_Banco = data.value;
        }
    });

    $("#TxtDocumentosPago_Pago").dxNumberBox({
        label: "Pago",
        tabIndex: 9,
        readOnly: true,
        name: "Pago",
        format: "#,##0.00",
        inputAttr: {
            style: "text-align:right;",
        },
        onValueChanged: function (data) {
            Datos_DocumentosPago_Pago = data.value;
        }
    });

    $("#TxtDocumentosPago_Diferencia").dxNumberBox({
        label: "Diferencia",
        readOnly: true,
        tabIndex: 10000,
        name: "Diferencia",
        format: "#,##0.00",
        inputAttr: {
            style: "text-align:right;",
        },
        inputAttr: {
            style: "background-color: white; color:black; text-align:right;"
        },
    });

    $("#TxtDocumentosPago_Observaciones").dxTextArea({
        label: "Observaciones",
        tabIndex: 12,
        name: "DocumentosPago_Observaciones",
        onValueChanged: function (data) {
            Datos_DocumentosPago_Observaciones = data.value;
        }
    });

    //Cargar Grid Cartera
    $("#gridCartera").dxDataGrid({
        dataSource: {
            store: DocumentosPago_Storage,
            reshapeOnPush: true
        },
        paging: {
            enabled: false
        },
        onCellPrepared: function (options) {
            var fieldData = options.value,
                fieldHtml = "";
            try {

                if (options.column.dataField == "Valor") {
                    if (fieldData != undefined) {
                        var resultado = FormatoHgi.monto(fieldData, ptro_gen_valor_decimales);
                        options.cellElement.html(resultado);
                    }
                }
            } catch (err) { }

        },
        rowAlternationEnabled: true,
        showRowLines: true,
        showColumnLines: true,
        showBorders: true,
        columns: [
            {
                caption: "Seleccionar",
                width: 'auto',
                alignment: 'center',
                cellTemplate: function (container, options) {
                    $('<div id="chkCartera_' + options.rowIndex + '"></div>').dxCheckBox({
                        name: "chkCartera_" + options.rowIndex,
                        onValueChanged: function (data) {
                            validarSeleccion();
                        }
                    })
                        .appendTo(container);
                },
            },
            {
                dataField: "Tr",
                caption: "Transacción",

            },
            {
                caption: "Des",
                dataField: "Des",
            },
            {
                caption: "Doc",
                dataField: "Doc",
            },
            {
                caption: "Cuota",
                dataField: "Cuota",
                visible: false
            },
            //{
            //	caption: "Grupo",
            //	dataField: "Grupo",
            //},
            //{
            //	dataField: "Tc",
            //	caption: "Tc",

            //}, {
            //	caption: "Inmueble",
            //	dataField: "Inmueble",

            //}, {
            //	caption: "Fecha",
            //	dataField: "Fecha",

            //}, 
            {
                caption: "DocRef",
                dataField: "DocRef",

            },
            //{
            //	caption: "Referencia",
            //	dataField: "Referencia",
            //},
            {
                caption: "Fecha",
                dataField: "Fecha",
                dataType: "date",
                format: "yyyy-MM-dd",
            }, {
                caption: "Edad",
                dataField: "Edad",
            }, {
                caption: "Valor",
                dataField: "Valor",
            },
            {
                ///Opción de Cartera			
                caption: "Descargar",
                width: "120px",
                alignment: "center",
                cellTemplate: function (container, options) {
                    $("<div>")
                        .append(
                            $('<a style="margin-top:10px;" title="Descargar Documento" class="dx-link dx-link-download dx-icon-download"></a>;').dxButton({
                                onClick: function () {
                                    lista_pago_descarga = [];
                                    AgregarPagosADescargar(options.data);

                                    GuardarListaDetalles();
                                }
                            }).removeClass("dx-button dx-button-normal dx-widget")
                        ).append($(""))
                        .appendTo(container);
                }
            },

        ],
        summary: {
            groupItems: [
                {
                    column: "Valor",
                    summaryType: "sum",
                    displayFormat: " {0} Total ",
                    valueFormat: "currency"
                }]
            , totalItems: [{
                name: "Suma",
                displayFormat: "{0}",
                valueFormat: "currency",
                summaryType: "custom"

            },
            ]
            , calculateCustomSummary: function (options) {
                if (options.name === "Suma") {
                    if (options.summaryProcess === "start") {
                        options.totalValue = 0;
                        $('#Total').text("Total: " + 0);
                    }
                    if (options.summaryProcess === "calculate") {
                        options.totalValue = options.totalValue + options.value.Valor;
                        $('#Total').text("Total: $" + FormatoHgi.monto(options.totalValue).replace("$-", "-$"));
                    }
                }
            }
        }
    });

    $("#gridDocumentos_DetallePago").dxDataGrid({
        paging: { enabled: false },
        dataSource: {
            store: AlmacenDocumentosPagos,
            reshapeOnPush: true
        },
        rowAlternationEnabled: true,
        showRowLines: true,
        showColumnLines: true,
        showBorders: true,
        allowColumnResizing: true,
        columns: [
            //Consecutivo
            {
                caption: "ID",
            },
            // ID de Seguridad
            {
                caption: "",
                dataField: "IdSeguridad",
                visible: false,
            },
            //Transacción 
            {
                caption: "Transacción",
                dataField: "Tr",
            },
            //Documento
            {
                caption: "Documento",
                dataField: "Doc",
            },
            //Cuota
            {
                caption: "Cuota",
                dataField: "Cuota",
            },
            //Concepto
            {
                caption: "Concepto",
                dataField: "Cpto",
            },
            //Cuenta 
            {
                caption: "Cuenta",
                dataField: (configuracion_recibo_documento_pago.modo_contable_usuario == "0") ? "StrCuentaPCGA" : "StrCuentaNIIF",
            },
            //Cuenta EQ
            {
                caption: (configuracion_recibo_documento_pago.modo_contable_usuario == "0") ? "Cuenta NIIF" : "Cuenta PCGA",
                dataField: (configuracion_recibo_documento_pago.modo_contable_usuario == "0") ? "StrCuentaNIIF" : "StrCuentaPCGA",
            },
            //Naturaleza
            {
                caption: "Naturaleza",
                dataField: "N",
            },
            //Tercero
            {
                caption: "Tercero",
                dataField: "Tercero",
            },
            //Documento Referencia
            {
                caption: "Documento referencia",
                dataField: "DocRef",
            },
            //Valor
            {
                caption: "Valor",
                dataField: "Valor",
            },
            //Base
            {
                caption: "Base",
                dataField: "Base",
            },
            //Base2
            {
                caption: "Base2",
                dataField: "Base2",
            },
            //Detalle
            {
                caption: "Detalle",
                dataField: "Detalle",
            },
            //Botón Eliminar
            {
                caption: "Eliminar",
                width: 65,
            },
            //Botón Guardar
            {
                caption: "Guardar",
                width: 65,
            }
        ],
    });

    $("#gridMovimiento_Bancario").dxDataGrid({
        dataSource: {
            store: AlmacenDocumentosbancoPagos,
            reshapeOnPush: true
        },
        rowAlternationEnabled: true,
        showRowLines: true,
        showColumnLines: true,
        showBorders: true,
        paging: { enabled: false },
        allowColumnResizing: true,
        columns: [
            //Consecutivo
            {
                caption: "ID",
                width: 30,
                visible: true,
            },
            // ID de Seguridad
            {
                caption: "",
                dataField: "IdSeguridad",
                visible: false,
            },
            //Forma de Pago 
            {
                caption: "Forma de pago",
                dataField: "FPago",
            },
            //Banco
            {
                dataField: "Banco",
                caption: "Banco",
            },
            //Documento Referencia
            {
                caption: "Documento referencia",
            },
            //Naturaleza
            {
                dataField: "N",
                caption: "Naturaleza",
            },
            //Valor
            {
                caption: "Valor",
                dataField: "Valor",
            },
            //Botón Eliminar
            {
                caption: "Eliminar",
                width: 65,
            },
            //Botón
            {
                caption: "Guardar",
                width: 65,
            }
        ],
    });

    function GuardarListaDetalles() {
        SrvDocPagos.GuardarLista(lista_pago_descarga).then(function (d) {
            LlenarEncabezado_DocumentoPago(d);
            LlenarCartera_Documento(d.cartera, false);
        });
    }

    $("#Btn_Descargar_Multiples_Documentos").dxButton({
        icon: "download",
        text: "Descargar",
        type: "default",
        visible: false,
        tabIndex: 20004,
        onClick: function (e) {
            validarSeleccion();
            if (lista_pago_descarga.length) {
                GuardarListaDetalles();
            }
            //Ocultamos Boton de descargar
            $("#Btn_Descargar_Multiples_Documentos").dxButton({ visible: false });
            //Mostramos la columna de descarga			
            $("#gridCartera").dxDataGrid("columnOption", "Descargar", "visible", true);
        },
    });

    var lista_pago_descarga = [];
    function AgregarPagosADescargar(data) {
        detalle_pago_descarga = {
            "IntTipoRecibo": txt_hgi_DocumentosPago_Transaccion,
            "IntRecibo": $('#TxtDocumentosPago_Documento').dxNumberBox("instance").option().value,
            "IntTransaccion": data.Tr,
            "IntDocumento": data.Doc,
            "IntPago": data.Valor,
            "IntCuota": data.Cuota,
            "StrTercero": txt_hgi_DocumentosPago_Tercero,
            "StrGrupo": data.Grupo,
            "IntDocRef": data.DocRef,
            "StrTipoCartera": data.Tc
        }
        lista_pago_descarga.push(detalle_pago_descarga);
    }


    function validarSeleccion() {
        //var data = $("#gridCartera").dxDataGrid("instance").option().dataSource;
        var gridInstance = $("#gridCartera").dxDataGrid("instance");
        var data = gridInstance.getVisibleRows();
        var total_documentos_seleccionados = 0;
        lista_pago_descarga = [];
        for (var i = 0; i < data.length; i++) {

            var valor = $("#chkCartera_" + i).dxCheckBox("instance").option().value;
            if (valor) {
                AgregarPagosADescargar(data[i].data);
                total_documentos_seleccionados += 1;
            }
        }

        if (total_documentos_seleccionados > 0) {
            $("#Btn_Descargar_Multiples_Documentos").dxButton({ visible: true });
            //$("#gridCartera").dxDataGrid("instance").columnOption("Descargar", "visible", false);
        } else {
            $("#Btn_Descargar_Multiples_Documentos").dxButton({ visible: false });
            //$("#gridCartera").dxDataGrid("instance").columnOption("Descargar", "visible", true);
        }
    }

    //Consulta de Documento
    $rootScope.ConsultarDocumentoPago = function (documento, transaccion) {

        // Limpiar documento pago
        $rootScope.LimpiarDocumentoPago();

        txt_hgi_DocumentosPago_Transaccion = transaccion;
        $scope.TeclaEnterDocumentoPagosTransaccionesCtrl();

        if (transaccion == undefined || transaccion == "") {
            DevExpress.ui.notify("Debe seleccionar la transacción", 'error', 3000);
            return false;
        }
        if (documento == "") {
            DevExpress.ui.notify("Debe ingresar el numero del documento", 'error', 3000);
            return false;
        }
        SrvDocPagos.ObtenerPorDocumento(transaccion, documento).then(function (data) {
            LlenarEncabezado_DocumentoPago(data);
            $("#TxtDocumentosPago_Documento_Cursor").focus();
        });
    }

    function LlenarEncabezado_DocumentoPago(doc) {

        //$rootScope.LimpiarDocumentoPago();
        Documento_Pago_Indice = 100;
        Documento_Banco_Pago_Indice = 2000;
        consecutivoBancoPago = 0;
        consecutivoPago = 0;
        txt_hgi_Documento_pago_idSeguridad = doc.IdSeguridad;
        $("#TxtDocumentosPago_Transaccion").dxLookup({ value: doc.IntTipoRecibo });
        $("#TxtDocumentosPago_Tercero").dxLookup({ value: doc.StrTercero, disabled: !doc.habilitar_documento })
        $("#TxtDocumentosPago_Fecha").dxDateBox({ value: doc.DatFecha, disabled: !doc.habilitar_documento });
        $("#TxtDocumentosPago_F_Pago").dxDateBox({ value: doc.DatFechaPago, disabled: !doc.habilitar_documento });
        $("#TxtDocumentosPago_Documento").dxNumberBox({ value: doc.IntRecibo });
        $("#TxtDocumentosPago_Diferencia").dxNumberBox({ value: doc.IntDiferencia });
        $("#TxtDocumentosPago_Pago").dxNumberBox({ value: doc.IntPago });
        $('#TotalDetalle').text("Total: $" + FormatoHgi.monto(doc.IntPago).replace("$-", "-$"));
        $("#TxtDocumentosPago_Observaciones").dxTextArea({ value: doc.StrObservaciones, disabled: !doc.habilitar_documento });
        $("#TxtDocumentosPago_Banco").dxNumberBox({ value: doc.IntBanco });
        $('#TotalBancoPagos').text("Total: $" + FormatoHgi.monto(doc.IntBanco).replace("$-", "-$"));

        $("#BtnAnularDocumentosPago").dxButton({ disabled: !doc.habilitar_documento });
        $("#BtnGrabarDocumentosPago").dxButton({ disabled: !doc.habilitar_documento });
        $("#BtnImprimirDocumentosPago").dxButton({ disabled: false });


        LlenarCartera_Documento(doc.cartera, !doc.habilitar_documento);
        LlenarDetalle_Documento(doc);
        LlenarBanco_Documento(doc);
        $rootScope.ConsultarTransacciones();
        $rootScope.ConsultarConceptos();
        $rootScope.ConsultarCuentas();
        $rootScope.ConsultarCuentasEQ();
        $rootScope.ConsultarNaturalezas();
        $rootScope.ConsultarTerceros();
        $rootScope.ConsultarFormaPagos();
        $rootScope.ConsultarBancos();

        if (doc.IntDiferencia != 0) {
            $("#TxtDocumentosPago_Diferencia").dxNumberBox({
                readOnly: true,
                inputAttr: {
                    style: "background-color: white; color:red; text-align:right; border: 1px solid red"
                }
            });
        } else {
            $("#TxtDocumentosPago_Diferencia").dxNumberBox({
                readOnly: true,
                inputAttr: {
                    style: "background-color: white; color:black; text-align:right; border: none"
                }
            });

        }
    }

    function LlenarCartera_Documento(cartera, bloquea) {
        cartera_filtrada = cartera
        $("#gridCartera").dxDataGrid({ dataSource: cartera, disabled: bloquea });
    }

    function LlenarDetalle_Documento(det) {
        $("#gridDocumentos_DetallePago").dxDataGrid({ dataSource: det });
        ConsultarDocumentosDetallePago(det);
    }

    function LlenarBanco_Documento(documento) {
        ConsultarDocumentosBancoPago(documento);
    }

    // Función para limpiar datos del documento de pago
    $rootScope.LimpiarDocumentoPago = function () {
        txt_hgi_Documento_pago_idSeguridad = "";
        $("#TxtDocumentosPago_Transaccion").dxLookup({ value: "" }).dxValidator({ validationRules: [] });
        $("#TxtDocumentosPago_Tercero").dxLookup({ value: "", disabled: false }).dxValidator({ validationRules: [] });
        $("#TxtDocumentosPago_Fecha").dxDateBox({ value: now });
        $("#TxtDocumentosPago_F_Pago").dxDateBox({ value: now });
        $("#TxtDocumentosPago_Documento").dxNumberBox({ value: "" });

        $("#BtnAnularDocumentosPago").dxButton({ disabled: true });
        $("#BtnGrabarDocumentosPago").dxButton({ disabled: false });
        $("#BtnImprimirDocumentosPago").dxButton({ disabled: true });

        $("#TxtDocumentosPago_Diferencia").dxNumberBox({
            readOnly: true,
            inputAttr: {
                style: "background-color: white; color:black; text-align:right;"
            },
            value: 0
        });

        $("#TxtDocumentosPago_Pago").dxNumberBox({ value: 0 });
        $("#TxtDocumentosPago_Observaciones").dxTextArea({ value: "" });
        $("#TxtDocumentosPago_Banco").dxNumberBox({ value: 0 });
        $("#gridCartera").dxDataGrid({ dataSource: "" });
        $("#gridDocumentos_DetallePago").dxDataGrid({ dataSource: "" });
        $("#gridMovimiento_Bancario").dxDataGrid({ dataSource: "" });

        // Último documento
        $("#lbl_documento_pago_ultimo_documento").text("");
        consecutivo_transaccion = "";

        // Totales
        $('#Total').text("Total: $" + 0);
        $('#TotalDetalle').text("Total: $" + 0);
        $('#TotalBancoPagos').text("Total: $" + 0);
    }

    $rootScope.LimpiarDocumentoPagoTrx = function () {
        $("#TxtDocumentosPago_Tercero").dxLookup({ value: "", disabled: false }).dxValidator({ validationRules: [] });
        $("#TxtDocumentosPago_Fecha").dxDateBox({ value: now });
        $("#TxtDocumentosPago_F_Pago").dxDateBox({ value: now });
        $("#TxtDocumentosPago_Documento").dxNumberBox({ value: "" });

        $("#BtnAnularDocumentosPago").dxButton({ disabled: true });
        $("#BtnGrabarDocumentosPago").dxButton({ disabled: false });
        $("#BtnImprimirDocumentosPago").dxButton({ disabled: true });

        $("#TxtDocumentosPago_Diferencia").dxNumberBox({
            readOnly: true,
            inputAttr: {
                style: "background-color: white; color:black; text-align:right;"
            },
            value: 0
        });

        $("#TxtDocumentosPago_Pago").dxNumberBox({ value: 0 });
        $("#TxtDocumentosPago_Observaciones").dxTextArea({ value: "" });
        $("#TxtDocumentosPago_Banco").dxNumberBox({ value: 0 });
        $("#gridCartera").dxDataGrid({ dataSource: "" });
        $("#gridDocumentos_DetallePago").dxDataGrid({ dataSource: "" });
        $("#gridMovimiento_Bancario").dxDataGrid({ dataSource: "" });

        // Último documento
        $("#lbl_documento_pago_ultimo_documento").text("");
        consecutivo_transaccion = "";

        // Totales
        $('#Total').text("Total: $" + 0);
        $('#TotalDetalle').text("Total: $" + 0);
        $('#TotalBancoPagos').text("Total: $" + 0);
    }

    //Guarda Encabezado del documento
    GuardarEncabezadoPago = function (alerta) {

        if (alerta == null) {
            alerta = true
        }

        /*if (documento_maneja_consecutivo == false) {
            txt_hgi_Documento = $("#txtDocumento").val();
        }*/

        var ObjDocumento = ({
            IdSeguridad: txt_hgi_Documento_pago_idSeguridad,
            IntTipoRecibo: txt_hgi_DocumentosPago_Transaccion,
            StrTercero: txt_hgi_DocumentosPago_Tercero,
            IntRecibo: $("#TxtDocumentosPago_Documento").dxNumberBox("instance").option().value,
            DatFecha: $("#TxtDocumentosPago_Fecha").dxDateBox("instance").option().value,
            DatFechaPago: $("#TxtDocumentosPago_F_Pago").dxDateBox("instance").option().value,
            StrObservaciones: $("#TxtDocumentosPago_Observaciones").dxTextArea("instance").option().value,
            IntCaja: $rootScope.CajaPuntoVenta
        });

        if (txt_hgi_Documento_pago_idSeguridad == "" || txt_hgi_Documento_pago_idSeguridad == undefined) {
            SrvDocPagos.Guardar(ObjDocumento).then(function (data) {
                if (alerta) {
                    DevExpress.ui.notify("Documento guardado con exito", 'success', 3000);
                }
                LlenarEncabezado_DocumentoPago(data);
                //$("#txtDocumento").val(data.IntDocumento);
                //txt_hgi_Documento = data.IntDocumento;
                txt_hgi_Documento_pago_idSeguridad = data.IdSeguridad;
                //ConsultarDetalleProductos(data);
                setTimeout(function () {
                    $('input[accesskey="codigo_Tr"]:last').focus();
                }, 500);
            });
        } else {
            //if (txt_hgi_Documento == "" || txt_hgi_Documento == undefined) {
            //	DevExpress.ui.notify("Documento invalido", 'error', 6000);
            //} else {
            SrvDocPagos.Editar(ObjDocumento).then(function (data) {
                if (alerta) {
                    DevExpress.ui.notify("Documento actualizado con exito", 'success', 3000);
                }
                LlenarEncabezado_DocumentoPago(data);
                //$("#txtDocumento").val(data.IntDocumento);
                //txt_hgi_Documento = data.IntDocumento;
                txt_hgi_Documento_pago_idSeguridad = data.IdSeguridad;
                //ConsultarDetalleProductos(data);
                setTimeout(function () {
                    $('input[accesskey="codigo_Tr"]:last').focus();
                }, 500);
            });
            //}
        }
    }

    var consecutivo_transaccion = "";

    $scope.TeclaEnterDocumentoPagosTransaccionesCtrl = function () {

        Valores_Defecto = JSON.parse(sessionStorage.getItem("Valores_Defecto"));

        if (txt_hgi_DocumentosPago_Transaccion != "" && txt_hgi_DocumentosPago_Transaccion != null && txt_hgi_DocumentosPago_Transaccion != undefined) {
            $("#lbl_documento_pago_ultimo_documento").text('0');
            SrvTransacciones.ConsultarConfiguracion(txt_hgi_DocumentosPago_Transaccion).then(function (datos) {
                $("#lbl_documento_pago_ultimo_documento").text(datos.ultimo_consecutivo);
                consecutivo_transaccion = datos.ultimo_consecutivo;
                configuracion_recibo_documento_pago = datos;

                if (datos.pagos_tipo_pago) {
                    switch (Valores_Defecto.IntCalculaCartera) {
                        case 1:
                            $("#gridCartera").dxDataGrid("instance").columnOption("Cuota", "visible", true);
                            break;

                        default:
                            $("#gridCartera").dxDataGrid("instance").columnOption("Cuota", "visible", false);
                            break;
                    }
                } else {
                    switch (Valores_Defecto.IntFormaCarteraCXP) {
                        case 1:
                            $("#gridCartera").dxDataGrid("instance").columnOption("Cuota", "visible", true);
                            break;

                        default:
                            $("#gridCartera").dxDataGrid("instance").columnOption("Cuota", "visible", false);
                            break;
                    }

                }
            });
        }
        else {
            $rootScope.LimpiarDocumentoPago()
        }
    }


    $scope.TeclaEnterDocumentoPagoDocumentoTerceroCtrl = function (index, valor) {
        CambioTercero(index, valor);
    }

    $scope.TeclaEnterDocumentoPagoFormaDePagoBancoCtrl = function (index, valor) {
        var naturaleza = (configuracion_recibo_documento_pago.pagos_tipo_pago) ? "1" : "2";
        $('#txtDocPago_Banco_Naturaleza_' + index).dxTextBox({ value: naturaleza });

    }

    $scope.AsignarUltimoDocumento = function () {
        $("#TxtDocumentosPago_Documento").dxNumberBox({ value: consecutivo_transaccion });
        $("#TxtDocumentosPago_Documento_Cursor").focus();
    }

    function ConsultarDocumentosDetallePago(data) {

        Valores_Defecto = JSON.parse(sessionStorage.getItem("Valores_Defecto"));

        if (data == undefined || data == "") {
            documento_detalle_pago = detalle_pago_en_blanco.detalles;
        } else {
            documento_detalle_pago = data.detalles;
        }
        AlmacenDocumentosPagos = new DevExpress.data.ArrayStore({
            key: "IdSeguridad",
            data: documento_detalle_pago,
            onPush: function (changes) {
                $("#gridDocumentos_DetallePago").dxDataGrid("instance").refresh();
            },
        });

        consecutivoPago = 0;
        $("#gridDocumentos_DetallePago").dxDataGrid({
            paging: { enabled: false },
            dataSource: {
                store: AlmacenDocumentosPagos,
                reshapeOnPush: true
            },
            disabled: !data.habilitar_documento,
            //columnFixing: {
            //    enabled: true
            //},
            //focusedRowEnabled: true,
            //columnAutoWidth: true,
            rowAlternationEnabled: true,
            showRowLines: true,
            showColumnLines: true,
            showBorders: true,
            //scrolling: {
            //	mode: "virtual"
            //},
            onFocusedCellChanging: function (e) {

                var registro_anterior = e.prevRowIndex + 1;
                var registro_actual = e.newRowIndex + 1;
                index_pago = e.newRowIndex + 1;
                if (registro_anterior != registro_actual) {
                    actualizar_descripcion_campos_encabezado(registro_actual);
                    if (registro_anterior > 0) {
                        try {
                            var datos = $("#txtdocumento_detalle_pago_Boton_" + registro_anterior);
                            setTimeout(function () {
                                if (datos[0].accessKey == "si") {

                                    var permite_guardar = true;
                                    var tercero = $('#txtDocumento_Pago_Tercero_cursor_' + registro_anterior).val()

                                    var result = DevExpress.validationEngine.validateGroup('ValidarGestionDocumentoDetallePagos_' + registro_anterior);

                                    if (configuracion_recibo_documento_pago.pagos_bloquea_no_tercero && configuracion_recibo_documento_pago.pagos_maneja_tercero) {
                                        if (tercero != txt_hgi_DocumentosPago_Tercero) {
                                            permite_guardar = false;
                                            var campo_tercero_pago = $('#txtDocumento_Pago_Tercero_' + registro_anterior).dxTextBox('instance');
                                            campo_tercero_pago.option('validationStatus', 'invalid');
                                            DevExpress.ui.notify("El documento no pertenece al tercero.", 'error', 3000);

                                        } else {
                                            var campo_tercero_pago = $('#txtDocumento_Pago_Tercero_' + registro_anterior).dxTextBox('instance');
                                            campo_tercero_pago.option('validationStatus', 'valid');
                                        }
                                    }


                                    if (permite_guardar == true && result.isValid == true) {
                                        ActualizarDocumentoDetallePago(e.rows[e.prevRowIndex].data, registro_anterior);
                                    } else {
                                        DevExpress.ui.notify("Debe validar los campos que estan en color rojo para poder guardar", 'error', 3000);
                                    }

                                }
                            }, 50);
                        } catch (e) {
                        }
                    }
                }
            },
            onContentReady: function (e) {
                $("input[type=text]").focus(function () {
                    this.select();
                });
                //Texto seleccionado al tener Foco
                $("input[type=number]").focus(function () {
                    this.select();
                });
                $('#gridDocumentos_DetallePago tr td').keydown(function (data) {

                    if (data.keyCode == 13 || data.keyCode == 113) {
                        var dato = data.target;
                        var control = dato.querySelector('.form-control');

                        if (control != null) {
                            setTimeout(function () {
                                $('#' + control.id).focus();
                            }, 100);
                        } else {
                            control = dato.querySelector('input');
                            if (control != null) {
                                setTimeout(function () {
                                    $("input[name=" + control.name + "]").parent().focus()
                                }, 100);
                            }
                        }
                    }
                });


            },
            allowColumnResizing: true,
            columns: [
                //Consecutivo
                {
                    caption: "ID",
                    width: 30,
                    visible: true,
                    allowFiltering: false,
                    allowSorting: false,
                    alignment: 'center',
                    cellTemplate: function (container, options) {
                        // Obtener consecutivo
                        consecutivoPago = (options.row.loadIndex + 1);

                        // Mostrar consecutivo
                        $('<span>' + (consecutivoPago) + '</span>').appendTo(container);
                    },
                },
                // ID de Seguridad
                {
                    caption: "",
                    dataField: "IdSeguridad",
                    width: "1px;",
                    visible: false,
                    allowColumnResizing: false,
                    cellTemplate: function (container, options) {
                        $('<hidden style="color:white;">')
                            .append($('<hidden  id="txtIdSeguridad_' + consecutivoPago + '">' + options.data.IdSeguridad + '</hidden>'))
                            .appendTo(container);
                    },
                },
                //Transacción 
                {
                    caption: "Transacción",
                    dataField: "Tr",
                    alignment: 'center',
                    //fixed: true,
                    //width: "100px",
                    allowFiltering: false,
                    allowSorting: false,
                    disabled: !data.habilitar_documento,
                    cssClass: "remover_padding centrarTextoVerticalmente",
                    cellTemplate: function (container, options) {
                        Documento_Pago_Indice++;

                        $('<div id="txtDocumento_Pago_Transaccion_' + consecutivoPago + '"></div>').dxTextBox({
                            value: options.data.Tr,
                            name: "txtDocumento_Pago_Transaccion_" + consecutivoPago,
                            disabled: !data.habilitar_documento,
                            inputAttr: {
                                id: "txtDocumento_Pago_Transaccion_cursor_" + consecutivoPago,
                            },
                            tabIndex: Documento_Pago_Indice,
                            accessKey: "codigo_transaccion",
                            onValueChanged: function (data) {
                                index = options.row.rowIndex + 1;
                                detalle = options.data;
                                detalle.Tr = data.value;

                                ValidarTransaccion(index)
                                documento_detalle_pago_pendiente_Por_Actualizar(options.row.rowIndex + 1);
                            },
                            onFocusIn: function (data) {
                                var valor = options.data.Tr;
                                var index = options.row.rowIndex + 1;
                            },
                            onFocusOut: function (data) {
                                //var index = options.row.rowIndex + 1;
                                //ValidarTransaccion(index)
                            },
                            onKeyDown: function (data) {
                                if (data.event.key == "F4") {
                                    documento_detalle_activo = options.data;
                                    AbrirModalPagosTransacciones(options.row.rowIndex + 1, "");
                                }
                            },
                            buttons: [{
                                name: "BtnDocumento_DocPago_Transaccion_" + consecutivoPago,
                                location: "after",
                                options: {
                                    icon: "search",
                                    onClick: function () {
                                        AbrirModalPagosTransacciones(options.row.rowIndex + 1, "Boton");
                                    }
                                }
                            }]
                        }).dxValidator({
                            validationGroup: "ValidarGestionDocumentoDetallePagos_" + consecutivoPago,
                            validationRules: [
                                {
                                    type: "required",
                                    message: "La transacción es requerida"
                                }]
                        }).appendTo(container);
                    }
                },
                //Documento
                {
                    caption: "Documento",
                    dataField: "Doc",
                    alignment: 'center',
                    //fixed: true,
                    //width: "100px",
                    visible: true,
                    allowFiltering: false,
                    allowSorting: false,
                    cssClass: "remover_padding centrarTextoVerticalmente",
                    cellTemplate: function (container, options) {
                        Documento_Pago_Indice++;
                        $('<div id="txtdocumento_detalle_pago_' + consecutivoPago + '"></div>').dxNumberBox({
                            value: options.data.Doc,
                            name: "txtdocumento_detalle_pago_" + consecutivoPago,
                            disabled: !data.habilitar_documento,
                            inputAttr: {
                                id: "txtdocumento_documento_pago_cursor_" + consecutivoPago,
                                style: "width: 100%;",
                            },
                            tabIndex: Documento_Pago_Indice,
                            onValueChanged: function (data) {
                                indice = options.row.rowIndex + 1;
                                detalle = options.data;
                                detalle.Doc = data.value;
                                documento_detalle_pago_pendiente_Por_Actualizar(options.row.rowIndex + 1);
                                $("#txtdocumento_detalle_pago_Valor_cursor_" + indice).val(null);

                                var aplicacion_actual = JSON.parse(sessionStorage.getItem("AplicacionCodigo"));
                                var modulos = JSON.parse(sessionStorage.getItem("ListadoModulos"));

                                var edicion_actual = modulos.find(modulo => modulo.AplicacionCodigo == aplicacion_actual);

                                if (edicion_actual.EdicionAplicativo > 1) {
                                    if (configuracion_recibo_documento_pago.origen_concepto_pago == 0 && options.data.Tr != '') {
                                        SrvDocumentos.ObtenerConceptoClase(options.data.Tr, data.value).then(function (res) {
                                            $('#txtDocumento_Pago_Concepto_' + index_pago).dxTextBox({ value: res.StrConcepto });
                                            try {
                                                $('#txtDocumento_Pago_Tercero_' + index_pago).dxTextBox({ value: res.StrTercero });
                                            } catch (e) {

                                            }
                                        })
                                    } else {
                                        $('#txtDocumento_Pago_Concepto_' + index_pago).dxTextBox({ value: configuracion_recibo_documento_pago.concepto_pago });
                                    }
                                } else {
                                    $('#txtDocumento_Pago_Concepto_' + index_pago).dxTextBox({ value: configuracion_recibo_documento_pago.concepto_pago });
                                }


                            },
                            //onFocusOut: function (data) {
                            //	if (options.value != data.component._parsedValue) {
                            //		detalle = options.data;
                            //		detalle.StrDetalle = data.component._parsedValue;
                            //		options.value = data.component._parsedValue;
                            //		documento_detalle_pago_pendiente_Por_Actualizar(options.row.rowIndex + 1);
                            //	}
                            //},
                            onFocusIn: function (data) {
                                ////Valida si el tercero cambio
                                var index = (options.row.rowIndex + 1);
                                var Doc = $("#txtdocumento_documento_pago_cursor_" + index).val();
                                if (options.data.Doc != Doc) {
                                    documento_detalle_pago_pendiente_Por_Actualizar(index);
                                }
                            },
                            onKeyDown: function (data) {
                                //if (data.event.key == "Enter") {
                                //    irAlSiguienteCampoConDocumento("Detalle", $("#txtdocumento_detalle_pago_CuentaContable_cursor_" + (options.row.rowIndex + 1)).val(), (options.row.rowIndex + 1));
                                //}

                                if (data.event.key == "F5") {
                                    data.event.preventDefault();
                                    documento_detalle_activo = options.data;
                                    var index = (options.row.rowIndex + 1);
                                    if (documento_detalle_activo.Tr != null && documento_detalle_activo.Tr != '') {
                                        SrvTransacciones.ConsultarDocumentoConsecutivo(documento_detalle_activo.Tr).then(function (datos) {
                                            var nuevoValor = datos + 1;
                                            data.component.option("value", nuevoValor);
                                            options.data.Doc = nuevoValor;
                                        });
                                    }
                                }
                            }
                        }).dxValidator({
                            validationGroup: "ValidarGestionDocumentoDetallePagos_" + consecutivoPago,
                            validationRules: [
                                {
                                    type: "required",
                                    message: "El documento es requerido"
                                },
                                {
                                    type: "stringLength",
                                    max: 15,
                                    message: "El campo Documento no puede tener mas de 15 digitos"
                                }
                            ]
                        }).appendTo(container);
                    }
                },
                //Cuota
                {
                    caption: "Cuota",
                    dataField: "Cuota",
                    alignment: 'center',
                    //width: "70px",
                    visible: ((configuracion_recibo_documento_pago.pagos_tipo_pago == true && Valores_Defecto.IntCalculaCartera == 1) || (configuracion_recibo_documento_pago.pagos_tipo_pago == false && Valores_Defecto.IntFormaCarteraCXP == 1)) ? true : false,
                    allowFiltering: false,
                    allowSorting: false,
                    cssClass: "remover_padding centrarTextoVerticalmente",
                    cellTemplate: function (container, options) {
                        if ((configuracion_recibo_documento_pago.pagos_tipo_pago == true && Valores_Defecto.IntCalculaCartera == 1) || (configuracion_recibo_documento_pago.pagos_tipo_pago == false && Valores_Defecto.IntFormaCarteraCXP == 1)) {
                            Documento_Pago_Indice++;
                        }
                        $('<div id="txtdocumento_detalle_cuota_' + consecutivoPago + '"></div>').dxNumberBox({
                            value: options.data.Cuota,
                            name: "txtdocumento_detalle_cuota_" + consecutivoPago,
                            disabled: !data.habilitar_documento,
                            inputAttr: {
                                id: "txtdocumento_detalle_cuota_cursor_" + consecutivoPago,
                                style: "width: 100%;",
                            },
                            tabIndex: Documento_Pago_Indice,
                            onValueChanged: function (data) {
                                indice = options.row.rowIndex + 1;
                                detalle = options.data;
                                detalle.Cuota = data.value;
                                //if ($('#txtdocumento_detalle_pago_' + indice).text() != "") {								
                                documento_detalle_pago_pendiente_Por_Actualizar(options.row.rowIndex + 1);
                                //}
                            },
                            onFocusIn: function (data) {
                                ////Valida si el tercero cambio
                                var index = (options.row.rowIndex + 1);
                                var Cuota = $("#txtdocumento_detalle_cuota_cursor_" + index).val();
                                if (options.data.Cuota != Cuota) {
                                    documento_detalle_pago_pendiente_Por_Actualizar(index);
                                }
                            },
                        }).dxValidator({
                            validationGroup: "ValidarGestionDocumentoDetallePagos_" + consecutivoPago,
                            validationRules: [
                                {
                                    type: "required",
                                    message: "La cuota es requerido"
                                },
                            ]
                        }).appendTo(container);
                    }
                },
                //Concepto
                {
                    caption: "Concepto",
                    dataField: "Cpto",
                    //fixed: true,
                    //width: "100px",
                    allowFiltering: false,
                    allowSorting: false,
                    disabled: !data.habilitar_documento,
                    cssClass: "remover_padding centrarTextoVerticalmente",
                    cellTemplate: function (container, options) {
                        Documento_Pago_Indice++;

                        $('<div id="txtDocumento_Pago_Concepto_' + consecutivoPago + '"></div>').dxTextBox({
                            value: options.data.Cpto,
                            name: "txtDocumento_Pago_Concepto_" + consecutivoPago,
                            disabled: !data.habilitar_documento,
                            inputAttr: {
                                id: "txtDocumento_Pago_Concepto_cursor_" + consecutivoPago,
                            },
                            tabIndex: Documento_Pago_Indice,
                            accessKey: "codigo_Concepto",
                            onValueChanged: function (data) {
                                index = options.row.rowIndex + 1;
                                detalle = options.data;
                                detalle.Cpto = data.value;

                                ValidarConcepto(index, false)
                                documento_detalle_pago_pendiente_Por_Actualizar(options.row.rowIndex + 1);
                            },
                            onFocusIn: function (data) {
                                var valor = options.data.Cpto;
                                var index = options.row.rowIndex + 1;
                            },
                            onFocusOut: function (data) {
                                //var index = options.row.rowIndex + 1;
                                //ValidarConcepto(index)
                            },
                            onKeyDown: function (data) {
                                if (data.event.key == "Enter") {
                                    ValidarConcepto(options.row.rowIndex + 1, true)
                                }

                                if (data.event.key == "F4") {
                                    data.event.preventDefault();
                                    documento_detalle_activo = options.data;
                                    AbrirModalPagosConceptos(options.row.rowIndex + 1, "");
                                }
                            },
                            buttons: [{
                                name: "BtnDocumento_DocPago_Concepto_" + consecutivoPago,
                                location: "after",
                                options: {
                                    icon: "search",
                                    onClick: function () {
                                        AbrirModalPagosConceptos(options.row.rowIndex + 1, "Boton");
                                    }
                                }
                            }]
                        }).dxValidator({
                            validationGroup: "ValidarGestionDocumentoDetallePagos_" + consecutivoPago,
                            validationRules: [
                                {
                                    type: "required",
                                    message: "El concepto es requerido"
                                }]
                        }).appendTo(container);
                    }
                },
                //Cuenta 
                {
                    caption: "Cuenta",
                    dataField: (configuracion_recibo_documento_pago.modo_contable_usuario == "0") ? "StrCuentaPCGA" : "StrCuentaNIIF",
                    //width: "160px",
                    allowFiltering: false,
                    allowSorting: false,
                    disabled: !data.habilitar_documento,
                    visible: configuracion_recibo_documento_pago.pagos_maneja_cuenta,
                    cssClass: "remover_padding centrarTextoVerticalmente",
                    cellTemplate: function (container, options) {
                        Documento_Pago_Indice++;

                        $('<div id="txtDocumento_Pago_Cuenta_' + consecutivoPago + '"></div>').dxTextBox({
                            value: (configuracion_recibo_documento_pago.modo_contable_usuario == "0") ? options.data.StrCuentaPCGA : options.data.StrCuentaNIIF,
                            name: "txtDocumento_Pago_Cuenta_" + consecutivoPago,
                            disabled: !data.habilitar_documento,
                            inputAttr: {
                                id: "txtDocumento_Pago_Cuenta_cursor_" + consecutivoPago,
                            },
                            tabIndex: Documento_Pago_Indice,
                            accessKey: "codigo_Cuenta",
                            onValueChanged: function (data) {
                                index = options.row.rowIndex + 1;
                                detalle = options.data;

                                if (configuracion_recibo_documento_pago.modo_contable_usuario == "0") {
                                    detalle.StrCuentaPCGA = data.value;
                                } else {
                                    detalle.StrCuentaNIIF = data.value;
                                }

                                ValidarCuenta(index, false)
                                documento_detalle_pago_pendiente_Por_Actualizar(options.row.rowIndex + 1);
                            },
                            onFocusIn: function (data) {
                                var valor = options.data.Cpto;
                                var index = options.row.rowIndex + 1;
                            },
                            onFocusOut: function (data) {
                                //var index = options.row.rowIndex + 1;
                                //ValidarCuenta(index)
                            },
                            onKeyDown: function (data) {
                                if (data.event.key == "Enter") {
                                    ValidarCuenta(options.row.rowIndex + 1, true)
                                }

                                if (data.event.key == "F4") {
                                    data.event.preventDefault();
                                    documento_detalle_activo = options.data;
                                    AbrirModalPagosCuentas(options.row.rowIndex + 1, "");
                                }
                            },
                            buttons: [{
                                name: "BtnDocumento_DocPago_Cuenta_" + consecutivoPago,
                                location: "after",
                                options: {
                                    icon: "search",
                                    onClick: function () {
                                        AbrirModalPagosCuentas(options.row.rowIndex + 1, "Boton");
                                    }
                                }
                            }]
                        }).appendTo(container);
                    }
                },
                //Cuenta EQ
                {
                    caption: (configuracion_recibo_documento_pago.modo_contable_usuario == "0") ? "Cuenta NIIF" : "Cuenta PCGA",
                    dataField: (configuracion_recibo_documento_pago.modo_contable_usuario == "0") ? "StrCuentaNIIF" : "StrCuentaPCGA",
                    alignment: 'center',
                    //width: "160px",
                    visible: (configuracion_recibo_documento_pago.modo_contable_empresa == "2" && configuracion_recibo_documento_pago.pagos_maneja_cuenta) ? true : false,
                    allowFiltering: false,
                    allowSorting: false,
                    disabled: !data.habilitar_documento,
                    cssClass: "remover_padding centrarTextoVerticalmente",
                    cellTemplate: function (container, options) {
                        Documento_Pago_Indice++;

                        $('<div id="txtDocumento_Pago_CuentaEQ_' + consecutivoPago + '"></div>').dxTextBox({
                            value: (configuracion_recibo_documento_pago.modo_contable_usuario == "0") ? options.data.StrCuentaNIIF : options.data.StrCuentaPCGA,
                            name: "txtDocumento_Pago_CuentaEQ_" + consecutivoPago,
                            disabled: !data.habilitar_documento,
                            inputAttr: {
                                id: "txtDocumento_Pago_CuentaEQ_cursor_" + consecutivoPago,
                            },
                            tabIndex: Documento_Pago_Indice,
                            accessKey: "codigo_CuentaEQ",
                            onValueChanged: function (data) {
                                index = options.row.rowIndex + 1;
                                detalle = options.data;

                                if (configuracion_recibo_documento_pago.modo_contable_usuario == "0") {
                                    detalle.StrCuentaNIIF = data.value;
                                } else {
                                    detalle.StrCuentaPCGA = data.value;
                                }

                                ValidarCuentaEQ(index, false)
                                documento_detalle_pago_pendiente_Por_Actualizar(options.row.rowIndex + 1);
                            },
                            onFocusIn: function (data) {
                                var valor = options.data.Cpto;
                                var index = options.row.rowIndex + 1;
                            },
                            onFocusOut: function (data) {
                                //var index = options.row.rowIndex + 1;
                                //ValidarCuentaEQ(index)
                            },
                            onKeyDown: function (data) {
                                if (data.event.key == "Enter") {
                                    ValidarCuentaEQ(options.row.rowIndex + 1, true)
                                }

                                if (data.event.key == "F4") {
                                    data.event.preventDefault();
                                    documento_detalle_activo = options.data;
                                    AbrirModalPagosCuentasEQ(options.row.rowIndex + 1, "");
                                }
                            },
                            buttons: [{
                                name: "BtnDocumento_DocPago_CuentaEQ_" + consecutivoPago,
                                location: "after",
                                options: {
                                    icon: "search",
                                    onClick: function () {
                                        AbrirModalPagosCuentasEQ(options.row.rowIndex + 1, "Boton");
                                    }
                                }
                            }]
                        }).appendTo(container);
                    }
                },
                //Naturaleza
                {
                    caption: "Naturaleza",
                    dataField: "N",
                    alignment: 'center',
                    //width: "100px",
                    allowFiltering: false,
                    allowSorting: false,
                    disabled: !data.habilitar_documento,
                    cssClass: "remover_padding centrarTextoVerticalmente",
                    cellTemplate: function (container, options) {
                        Documento_Pago_Indice++;

                        $('<div id="txtDocumento_Pago_Naturaleza_' + consecutivoPago + '"></div>').dxTextBox({
                            value: options.data.N,
                            name: "txtDocumento_Pago_Naturaleza_" + consecutivoPago,
                            disabled: !data.habilitar_documento,
                            inputAttr: {
                                id: "txtDocumento_Pago_Naturaleza_cursor_" + consecutivoPago,
                            },
                            tabIndex: Documento_Pago_Indice,
                            accessKey: "codigo_Naturaleza",
                            onValueChanged: function (data) {
                                index = options.row.rowIndex + 1;
                                detalle = options.data;
                                detalle.N = data.value;

                                ValidarNaturaleza(index, false, false)

                                documento_detalle_pago_pendiente_Por_Actualizar(options.row.rowIndex + 1);
                            },
                            onFocusIn: function (data) {
                                var valor = options.data.N;
                                var index = options.row.rowIndex + 1;
                            },
                            onFocusOut: function (data) {
                                //var index = options.row.rowIndex + 1;
                                //ValidarNaturaleza(index)
                            },
                            onKeyDown: function (data) {
                                if (data.event.key == "Enter") {
                                    ValidarNaturaleza(options.row.rowIndex + 1, true, false)
                                }

                                if (data.event.key == "F4") {
                                    data.event.preventDefault();
                                    documento_detalle_activo = options.data;
                                    AbrirModalPagosNaturalezas(options.row.rowIndex + 1, "", false);
                                }
                            },
                            buttons: [{
                                name: "BtnDocumento_DocPago_Naturaleza_" + consecutivoPago,
                                location: "after",
                                options: {
                                    icon: "search",
                                    onClick: function () {
                                        AbrirModalPagosNaturalezas(options.row.rowIndex + 1, "Boton", false);
                                    }
                                }
                            }]
                        }).appendTo(container);
                    }
                },
                //Tercero
                {
                    caption: "Tercero",
                    dataField: "Tercero",
                    alignment: 'center',
                    //width: "200px",
                    allowFiltering: false,
                    allowSorting: false,
                    disabled: !data.habilitar_documento,
                    visible: configuracion_recibo_documento_pago.pagos_maneja_tercero,
                    cssClass: "remover_padding centrarTextoVerticalmente",
                    cellTemplate: function (container, options) {
                        if (configuracion_recibo_documento_pago.pagos_maneja_tercero) {
                            Documento_Pago_Indice++;

                            $('<div id="txtDocumento_Pago_Tercero_' + consecutivoPago + '"></div>').dxTextBox({
                                value: options.data.Tercero,
                                name: "txtDocumento_Pago_Tercero_" + consecutivoPago,
                                disabled: !data.habilitar_documento,
                                inputAttr: {
                                    id: "txtDocumento_Pago_Tercero_cursor_" + consecutivoPago,
                                },
                                tabIndex: Documento_Pago_Indice,
                                accessKey: "codigo_Tercero",
                                onValueChanged: function (data) {
                                    index = options.row.rowIndex + 1;
                                    detalle = options.data;
                                    detalle.Tercero = data.value;

                                    ValidarTercero(index, false)

                                    documento_detalle_pago_pendiente_Por_Actualizar(options.row.rowIndex + 1);
                                },
                                onFocusIn: function (data) {
                                    var valor = options.data.Tercero;
                                    var index = options.row.rowIndex + 1;
                                },
                                onFocusOut: function (data) {
                                    //var index = options.row.rowIndex + 1;
                                    //ValidarTercero(index)
                                },
                                onKeyDown: function (data) {
                                    if (data.event.key == "Enter") {
                                        ValidarTercero(options.row.rowIndex + 1, true)
                                    }

                                    if (data.event.key == "F4") {
                                        data.event.preventDefault();
                                        documento_detalle_activo = options.data;
                                        AbrirModalPagosTerceros(options.row.rowIndex + 1, "");
                                    }
                                },
                                buttons: [{
                                    name: "BtnDocumento_DocPago_Tercero_" + consecutivoPago,
                                    location: "after",
                                    options: {
                                        icon: "search",
                                        onClick: function () {
                                            AbrirModalPagosTerceros(options.row.rowIndex + 1, "Boton");
                                        }
                                    }
                                }]
                            }).appendTo(container);
                        }
                    }
                },
                //Documento Referencia
                {
                    caption: "Documento referencia",
                    dataField: "DocRef",
                    //width: "160px",
                    allowFiltering: false,
                    allowSorting: false,
                    disabled: !data.habilitar_documento,
                    alignment: 'center',
                    cssClass: "remover_padding centrarTextoVerticalmente",
                    cellTemplate: function (container, options) {

                        Documento_Pago_Indice++;
                        $('<div id="txtdocumento_detalle_pago_DocRef_' + consecutivoPago + '"></div>').dxTextBox({
                            value: options.data.DocRef,
                            name: "txtdocumento_detalle_pago_DocRef_" + consecutivoPago,
                            disabled: !data.habilitar_documento,
                            inputAttr: {
                                id: "txtdocumento_detalle_pago_DocRef_cursor_" + consecutivoPago,
                                //style: "width: 100%; text-align:right;",
                            },
                            tabIndex: Documento_Pago_Indice,
                            //format: {
                            //	type: "fixedPoint",
                            //	precision: ptro_gen_cantidad_decimales
                            //},
                            onValueChanged: function (data) {
                                indice = options.row.rowIndex + 1;
                                detalle = options.data;
                                detalle.DocRef = data.value;
                                documento_detalle_pago_pendiente_Por_Actualizar(options.row.rowIndex + 1);
                            },
                            //onFocusOut: function (data) {
                            //	if (options.value != data.component._parsedValue) {
                            //		detalle = options.data;
                            //		detalle.DocRef = data.component._parsedValue;
                            //		options.value = data.component._parsedValue;
                            //		documento_detalle_pago_pendiente_Por_Actualizar(options.row.rowIndex + 1);
                            //	}
                            //},
                            onFocusIn: function (data) {
                                //Valida si el tercero cambio
                                var DocRef = $("#txtdocumento_detalle_pago_DocRef_cursor_" + (options.row.rowIndex + 1)).val();
                                if (options.data.DocRef != DocRef) {
                                    documento_detalle_pago_pendiente_Por_Actualizar(options.row.rowIndex + 1);
                                }
                            },
                            onKeyDown: function (data) {
                                if (data.event.key == "Enter") {

                                }
                            }
                        }).dxValidator({
                            validationGroup: "ValidarGestionDocumentoDetallePagos_" + consecutivoPago,
                            validationRules: [{
                                type: "numeric",
                                message: "El campo debe ser numerico"
                            }]
                        }).appendTo(container);
                    },
                },
                //Valor
                {
                    caption: "Valor",
                    dataField: "Valor",
                    //width: "160px",
                    alignment: 'center',
                    allowFiltering: false,
                    allowSorting: false,
                    disabled: !data.habilitar_documento,
                    cssClass: "remover_padding centrarTextoVerticalmente",
                    cellTemplate: function (container, options) {
                        Documento_Pago_Indice++;
                        $('<div id="txtdocumento_detalle_pago_Valor_' + consecutivoPago + '"></div>').dxNumberBox({
                            value: options.data.Valor,
                            name: "txtdocumento_detalle_pago_Valor_" + consecutivoPago,
                            disabled: !data.habilitar_documento,
                            inputAttr: {
                                id: "txtdocumento_detalle_pago_Valor_cursor_" + consecutivoPago,
                                style: "width: 100%; text-align:right;",
                            },
                            tabIndex: Documento_Pago_Indice,
                            format: {
                                type: "fixedPoint",
                                precision: ptro_gen_cantidad_decimales
                            },
                            onValueChanged: function (data) {

                                indice = options.row.rowIndex + 1;

                                var concepto = $("#txtDocumento_Pago_Concepto_cursor_" + indice).val();
                                $("#txtdocumento_detalle_pago_Boton_" + (options.row.rowIndex + 1)).show();

                                SrvConceptosPago.ObtenerPorCodigoSinPermiso(concepto).then(function (datos_concepto) {
                                    detalle = options.data;

                                    if (datos_concepto.SaldoCartera == 1) {
                                        var detalle_doc = $("#txtdocumento_documento_pago_cursor_" + index_pago).val();
                                        if (detalle_doc == null || detalle_doc == "") {
                                            $("#txtdocumento_documento_pago_cursor_" + indice).focus();
                                        } else {

                                            var dataSource = $('#gridCartera').dxDataGrid('instance').option('dataSource');
                                            var transaccion = $("#txtDocumento_Pago_Transaccion_cursor_" + index_pago).val();
                                            var tercero = $("#txtDocumento_Pago_Tercero_cursor_" + index_pago).val();
                                            var documento = $("#txtdocumento_documento_pago_cursor_" + index_pago).val();
                                            var cuota = $("#txtdocumento_detalle_cuota_cursor_" + index_pago).val() ? $("#txtdocumento_detalle_cuota_cursor_" + index_pago).val() : 1;
                                            const resultadoFiltrado = dataSource.find(item =>
                                                item.Tr == transaccion &&
                                                item.Doc == documento &&
                                                item.Cuota == cuota);

                                            if (resultadoFiltrado) {
                                                saldoCateraDoc = resultadoFiltrado.Valor;
                                            } else {
                                                if (transaccion != '' && tercero != '') {
                                                    const resultadoFiltrado2 = lista_pago_descarga.find(item =>
                                                        item.IntTransaccion == transaccion &&
                                                        item.IntDocumento == documento &&
                                                        item.IntCuota == cuota);

                                                    if (resultadoFiltrado2) {
                                                        saldoCateraDoc = resultadoFiltrado2.IntPago;
                                                    } else {
                                                        if (transaccion != '' && tercero != '') {
                                                            var dataSource_pago = $('#gridDocumentos_DetallePago').dxDataGrid('instance').option('dataSource').store._array;

                                                            const resultadoFiltrado3 = dataSource_pago.find(item =>
                                                                item.Tr == transaccion &&
                                                                item.Doc == documento &&
                                                                item.Cuota == cuota);

                                                            if (resultadoFiltrado3) {
                                                                saldoCateraDoc = resultadoFiltrado3.Valor;
                                                            }
                                                        }
                                                    }
                                                }
                                            }

                                            if (data.value > saldoCateraDoc) {
                                                $('#txtdocumento_detalle_pago_Valor_cursor_' + indice).focus();
                                                $("#txtdocumento_detalle_pago_Boton_" + (options.row.rowIndex + 1)).hide();
                                                DevExpress.ui.notify("El valor a pagar es superior al saldo en cartera.", 'error', 3000);
                                                //LoadSwalBasic('error', 'Proceso', 'El valor a pagar es superior al saldo en cartera.', 'btn btn-danger', 'Aceptar');
                                            } else {
                                                detalle.Valor = data.value;
                                                documento_detalle_pago_pendiente_Por_Actualizar(options.row.rowIndex + 1);
                                            }
                                        }
                                    } else {
                                        detalle.Valor = data.value;
                                        documento_detalle_pago_pendiente_Por_Actualizar(options.row.rowIndex + 1);
                                    }
                                });
                            },
                            onKeyDown: function (data) {
                                if (data.event.key == "Enter") {
                                    var valor_enter = $("#txtdocumento_detalle_pago_Valor_cursor_" + index_pago).val();
                                    if (valor_enter == null || valor_enter == undefined || valor_enter == '') {
                                        data.event.preventDefault();
                                    }
                                }
                            }
                        }).dxValidator({
                            validationGroup: "ValidarGestionDocumentoDetallePagos_" + consecutivoPago,
                            validationRules: [{
                                type: "required",
                                message: "Debe indicar el valor"
                            }, {
                                type: "numeric",
                                message: "El campo debe ser numerico"
                            }]
                        }).appendTo(container);
                    },
                },
                //Base
                {
                    caption: "Base",
                    dataField: "Base",
                    alignment: 'center',
                    //width: "100px",
                    visible: configuracion_recibo_documento_pago.pagos_maneja_base,
                },
                //Base2
                {
                    caption: "Base2",
                    dataField: "Base2",
                    alignment: 'center',
                    //width: "100px",
                    visible: configuracion_recibo_documento_pago.pagos_maneja_base,
                },
                //Detalle
                {
                    caption: "Detalle",
                    dataField: "Detalle",
                    //width: "260px",
                    visible: configuracion_recibo_documento_pago.pagos_maneja_detalle,
                    allowFiltering: false,
                    allowSorting: false,
                    cssClass: "remover_padding centrarTextoVerticalmente",
                    cellTemplate: function (container, options) {
                        if (configuracion_recibo_documento_pago.pagos_maneja_detalle) {
                            Documento_Pago_Indice++;
                        }

                        $('<div id="txtdocumento_detalle_pago_' + consecutivoPago + '"></div>').dxTextBox({
                            value: options.data.Detalle,
                            name: "txtdocumento_detalle_pago_" + consecutivoPago,
                            disabled: !data.habilitar_documento,
                            inputAttr: {
                                id: "txtdocumento_detalle_pago_cursor_" + consecutivoPago,
                                style: "width: 100%;",
                            },
                            tabIndex: Documento_Pago_Indice,
                            onValueChanged: function (data) {
                                indice = options.row.rowIndex + 1;
                                detalle = options.data;
                                detalle.Detalle = data.value;
                                //if ($('#txtdocumento_detalle_pago_' + indice).text() != "") {								
                                documento_detalle_pago_pendiente_Por_Actualizar(options.row.rowIndex + 1);
                                //}
                            },
                            //onFocusOut: function (data) {
                            //	if (options.value != data.component._parsedValue) {
                            //		detalle = options.data;
                            //		detalle.StrDetalle = data.component._parsedValue;
                            //		options.value = data.component._parsedValue;
                            //		documento_detalle_pago_pendiente_Por_Actualizar(options.row.rowIndex + 1);
                            //	}
                            //},
                            onKeyDown: function (data) {
                                if (data.event.key == "Enter") {
                                    //irAlSiguienteCampoConDocumento("Detalle", $("#txtdocumento_detalle_pago_CuentaContable_cursor_" + (options.row.rowIndex + 1)).val(), (options.row.rowIndex + 1));

                                    var valor_enter = $("#txtdocumento_detalle_pago_cursor_" + index_pago).val();
                                    var valor_data = options.data.Detalle

                                    if (valor_enter != valor_data) {
                                        data.event.preventDefault();
                                        documento_detalle_pago_pendiente_Por_Actualizar(options.row.rowIndex + 1);
                                        $('#txtdocumento_detalle_pago_Boton_' + index_pago).focus();
                                    }
                                }
                            }
                        }).appendTo(container);
                    }
                },
                //Botón Eliminar
                {
                    caption: "Eliminar",
                    width: 65,
                    alignment: 'center',
                    cellTemplate: function (container, options) {
                        Eliminar = (options.data.IdSeguridad != undefined && options.data.IdSeguridad != "" && data.habilitar_documento) ? "visible" : "hidden";
                        $("<div>").append(
                            $('<a style="visibility:' + Eliminar + ';" title="Eliminar Cuenta" class="dx-link dx-link-delete dx-icon-trash"></a>;').dxButton({
                                onClick: function () {
                                    LoadSwalConfirm('error', 'Proceso', '¿Desea eliminar el documento ' + options.data.Doc + '?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', EliminarDetallePago, options.data.IdSeguridad);
                                }
                            }).removeClass("dx-button dx-button-normal dx-widget")
                        ).append($("")).appendTo(container);
                    }
                },
                //Botón Guardar
                {
                    caption: "Guardar",
                    width: 65,
                    disabled: !data.habilitar_documento,
                    alignment: 'center',
                    cssClass: "remover_padding centrarTextoVerticalmente",
                    cellTemplate: function (container, options) {
                        //Documento_Pago_Indice++;
                        $("<div id='txtdocumento_detalle_pago_Boton_" + consecutivoPago + "' style='display: none;'></div>").dxButton({
                            icon: "check",
                            type: "success",
                            tabIndex: Documento_Pago_Indice + 1,
                            name: "txtdocumento_detalle_pago_Boton" + consecutivoPago,
                            id: "txtdocumento_detalle_pago_Boton" + consecutivoPago,
                            disabled: !data.habilitar_documento,
                            validationGroup: "ValidarGestionDocumentoDetallePagos_" + consecutivoPago,
                            inputAttr: {
                                id: "txtdocumento_detalle_pago_Boton" + consecutivoPago,
                                style: "width: 100%; text-align:center;",
                            },
                            accessKey: "No",
                            onClick: function (e) {

                                var result = e.validationGroup.validate();

                                if (configuracion_recibo_documento_pago.pagos_bloquea_no_tercero && configuracion_recibo_documento_pago.pagos_maneja_tercero) {
                                    if (options.data.Tercero != txt_hgi_DocumentosPago_Tercero) {
                                        result.isValid = false;
                                        var campo_tercero_pago = $('#txtDocumento_Pago_Tercero_' + index_pago).dxTextBox('instance');
                                        campo_tercero_pago.option('validationStatus', 'invalid');
                                        DevExpress.ui.notify("El documento no pertenece al tercero.", 'error', 3000);

                                        setTimeout(function () {
                                            $('#txtDocumento_Pago_Tercero_cursor_' + index_pago).focus()
                                        }, 500);

                                    } else {
                                        var campo_tercero_pago = $('#txtDocumento_Pago_Tercero_' + index_pago).dxTextBox('instance');
                                        campo_tercero_pago.option('validationStatus', 'valid');
                                    }
                                }


                                if (result.isValid) {
                                    ActualizarDocumentoDetallePago(options.data, (options.row.rowIndex + 1));
                                } else {
                                    DevExpress.ui.notify("Debe validar los campos que estan en color rojo para poder guardar", 'error', 3000);
                                }
                            },
                            onContentReady: function (e) {
                                setTimeout(function () {
                                    $("#txtdocumento_detalle_pago_Boton_" + (options.row.rowIndex + 1)).hide();
                                }, 200);
                            }
                        }).appendTo(container);
                    }
                }
            ],
            summary: {
                groupItems: [
                    {
                        column: "Valor",
                        summaryType: "sum",
                        displayFormat: " {0} Total ",
                        valueFormat: "currency"
                    }
                ],
                totalItems: [
                    {
                        name: "Suma",
                        displayFormat: "{0}",
                        valueFormat: "currency",
                        summaryType: "custom"
                    },
                ],
                calculateCustomSummary: function (options) {
                    //if (options.name === "Suma") {
                    //	if (options.summaryProcess === "start") {
                    //		options.totalValue = 0;
                    //		$('#TotalDetalle').text("");
                    //	}
                    //	//if (options.summaryProcess === "calculate") {
                    //	//	options.totalValue = options.totalValue + options.value.Valor;

                    //	//}
                    //}
                }
            }
        });

        //Crear Nueva linea en blanco
        CrearNuevoDetallePago(detalle_pago_en_blanco.detalles);
    }

    function ConsultarDocumentosBancoPago(data) {

        //SrvDatosFijos.Naturaleza().then(function (data) {
        var Data_Naturaleza = data;
        //data.habilitar_documento = true;//JAFM Se debe quitar
        if (data == undefined || data == "") {
            DocumentosBancoPago_Storage = detalle_banco_en_blanco.banco;
        } else {
            DocumentosBancoPago_Storage = data.banco;
        }

        AlmacenDocumentosbancoPagos = new DevExpress.data.ArrayStore({
            key: "IdSeguridad",
            data: DocumentosBancoPago_Storage,
            onPush: function (changes) {
                $("#gridMovimiento_Bancario").dxDataGrid("instance").refresh();
            },
        });

        consecutivoBancoPago = 0;

        // Cargar Grid Movimiento Bancario
        $("#gridMovimiento_Bancario").dxDataGrid({
            dataSource: {
                store: AlmacenDocumentosbancoPagos,
                reshapeOnPush: true
            },
            //columnFixing: {
            //    enabled: true
            //},
            //focusedRowEnabled: true,
            //columnAutoWidth: true,
            rowAlternationEnabled: true,
            showRowLines: true,
            showColumnLines: true,
            showBorders: true,
            //scrolling: {
            //    mode: "virtual"
            //},
            paging: { enabled: false },
            disabled: !data.habilitar_documento,
            onFocusedCellChanging: function (e) {
                var registro_anterior = e.prevRowIndex + 1;
                var registro_actual = e.newRowIndex + 1;
                index_banco = e.newRowIndex + 1;

                if (registro_anterior != registro_actual) {
                    actualizar_descripcion_campos_banco(registro_actual);
                    if (registro_anterior > 0) {

                        try {
                            var datos = $("#txtdocumento_banco_pago_Boton_" + registro_anterior);
                            setTimeout(function () {
                                if (datos[0].accessKey == "si") {
                                    ActualizarDocumentoBancoPago(e.rows[e.prevRowIndex].data, registro_anterior);
                                }
                            }, 10);
                        } catch (e) {
                        }
                    }
                }
            },
            onContentReady: function (e) {

                $("input[type=text]").focus(function () {
                    this.select();
                });
                //Texto seleccionado al tener Foco
                $("input[type=number]").focus(function () {
                    this.select();
                });
                $('#gridMovimiento_Bancario tr td').keydown(function (data) {
                    if (data.keyCode == 13 || data.keyCode == 113) {
                        var dato = data.target;
                        var control = dato.querySelector('.dx-texteditor-input');
                        if (control != null) {
                            setTimeout(function () {
                                $('#' + control.id).focus();
                            }, 100);
                        } else {
                            control = dato.querySelector('input');
                            if (control != null) {
                                setTimeout(function () {
                                    $("input[name=" + control.name + "]").parent().focus()
                                }, 100);
                            }
                        }
                    }
                });
            },
            allowColumnResizing: true,
            columns: [
                //Consecutivo
                {
                    caption: "ID",
                    width: 30,
                    visible: true,
                    allowFiltering: false,
                    allowSorting: false,
                    alignment: 'center',
                    cellTemplate: function (container, options) {
                        // Obtener consecutivo
                        consecutivoBancoPago = (options.row.loadIndex + 1);

                        // Mostrar consecutivo
                        $('<span>' + (consecutivoBancoPago) + '</span>').appendTo(container);
                    },
                },
                // ID de Seguridad
                {
                    caption: "",
                    dataField: "IdSeguridad",
                    width: 0,
                    visible: false,
                    allowColumnResizing: false,
                    cellTemplate: function (container, options) {
                        $('<hidden>')
                            .append($('<hidden  id="txtIdSeguridad_' + consecutivoBancoPago + '">' + options.data.IdSeguridad + '</hidden>'))
                            .appendTo(container);
                    },
                },
                //Forma de Pago 
                {
                    caption: "Forma de pago",
                    dataField: "FPago",
                    //fixed: true,
                    //width: "160px",
                    allowFiltering: false,
                    allowSorting: false,
                    disabled: !data.habilitar_documento,
                    cssClass: "remover_padding centrarTextoVerticalmente",
                    cellTemplate: function (container, options) {
                        Documento_Banco_Pago_Indice++;

                        $('<div id="txtDocPago_Banco_FormaPago_' + consecutivoBancoPago + '"></div>').dxTextBox({
                            value: options.data.FPago,
                            name: "txtDocPago_Banco_FormaPago_" + consecutivoBancoPago,
                            disabled: !data.habilitar_documento,
                            inputAttr: {
                                id: "txtDocPago_Banco_FormaPago_cursor_" + consecutivoBancoPago,
                            },
                            tabIndex: Documento_Banco_Pago_Indice,
                            accessKey: "codigo_FormaPago",
                            onValueChanged: function (data) {
                                index = options.row.rowIndex + 1;
                                detalle = options.data;
                                detalle.FPago = data.value;

                                ValidarBancoFormaPago(index)
                                documento_banco_pago_pendiente_Por_Actualizar(options.row.rowIndex + 1);
                            },
                            onFocusIn: function (data) {
                                var valor = options.data.FPago;
                                var index = options.row.rowIndex + 1;
                            },
                            onFocusOut: function (data) {
                                //var index = options.row.rowIndex + 1;
                                //ValidarBancoFormaPago(index)
                            },
                            onKeyDown: function (data) {
                                if (data.event.key == "Enter") {
                                    ValidarBancoFormaPago(options.row.rowIndex + 1)
                                }

                                if (data.event.key == "F4") {
                                    AbrirModalPagosFormaPagos(options.row.rowIndex + 1, "");
                                }
                            },
                            buttons: [{
                                name: "BtnDocPago_Banco_FormaPago_" + consecutivoBancoPago,
                                location: "after",
                                options: {
                                    icon: "search",
                                    onClick: function () {
                                        AbrirModalPagosFormaPagos(options.row.rowIndex + 1, "Boton");
                                    }
                                }
                            }]
                        }).dxValidator({
                            validationGroup: "ValidarGestionDocumentoBancoPagos_" + consecutivoBancoPago,
                            validationRules: [
                                {
                                    type: "required",
                                    message: "Forma de Pago es requerida"
                                }]
                        }).appendTo(container);

                        //SrvComboTabla.ObtenerFiltro({
                        //    Titulo: "FormaPago",
                        //    Nombre: 'DocumentosPago_Detalle_FPago_' + consecutivoBancoPago,
                        //    urlapi2: '/api/FormasPago/ConsultarActivas?valida_permiso=false',
                        //    urlapi3: '/api/FormasPago/ConsultarPorCodigoActivas?codigo_objeto=',
                        //    ValidarVacio: true,
                        //    index: Documento_Banco_Pago_Indice,
                        //    LargoCodigo: 12,
                        //    //LargoTexto: 7,
                        //    Ocultar_Lista: true,
                        //    //Valor: options.data.FPago,
                        //    Contenedor: "gridMovimiento_Bancario",
                        //    Nombre_Function: "TeclaEnterDocumentoPagoFormaDePagoBanco();",
                        //    Parametro: (options.row.rowIndex + 1)
                        //}).then(function (Datos) {
                        //    $('<div>').append(Datos).appendTo(container);
                        //    var index = (options.row.rowIndex + 1);
                        //    //Asignar Valor
                        //    try {
                        //        $("#txt_filtro_DocumentosPago_Detalle_FPago_" + index).val(options.data.FPago);
                        //    } catch (e) { }

                        //    $("#txt_filtro_DocumentosPago_Detalle_FPago_" + index).change(function (data) {
                        //        options.value = $(this).val();
                        //        options.data.FPago = options.value;
                        //        documento_banco_pago_pendiente_Por_Actualizar(index);
                        //        var naturaleza = (configuracion_recibo_documento_pago.pagos_tipo_pago) ? "2" : "1";
                        //        window["Set_DocumentosPago_Banco_Naturaleza_" + index](naturaleza);
                        //    });
                        //})
                    }
                },
                //Banco
                {
                    dataField: "Banco",
                    caption: "Banco",
                    //fixed: true,
                    //width: "160px",
                    allowFiltering: false,
                    allowSorting: false,
                    disabled: !data.habilitar_documento,
                    cssClass: "remover_padding centrarTextoVerticalmente",
                    cellTemplate: function (container, options) {
                        Documento_Banco_Pago_Indice++;

                        $('<div id="txtDocPago_Banco_Banco_' + consecutivoBancoPago + '"></div>').dxTextBox({
                            value: options.data.Banco,
                            name: "txtDocPago_Banco_Banco_" + consecutivoBancoPago,
                            disabled: !data.habilitar_documento,
                            inputAttr: {
                                id: "txtDocPago_Banco_Banco_cursor_" + consecutivoBancoPago,
                            },
                            tabIndex: Documento_Banco_Pago_Indice,
                            accessKey: "codigo_Banco",
                            onValueChanged: function (data) {
                                index = options.row.rowIndex + 1;
                                detalle = options.data;
                                detalle.Banco = data.value;

                                ValidarBancoBanco(index)
                                documento_banco_pago_pendiente_Por_Actualizar(options.row.rowIndex + 1);
                            },
                            onFocusIn: function (data) {
                                var valor = options.data.Banco;
                                var index = options.row.rowIndex + 1;
                            },
                            onFocusOut: function (data) {
                                //var index = options.row.rowIndex + 1;
                                //ValidarBancoBanco(index)
                            },
                            onKeyDown: function (data) {
                                if (data.event.key == "Enter") {
                                    ValidarBancoBanco(options.row.rowIndex + 1)
                                }

                                if (data.event.key == "F4") {
                                    AbrirModalPagosBancos(options.row.rowIndex + 1, "");
                                }
                            },
                            buttons: [{
                                name: "BtnDocPago_Banco_Banco_" + consecutivoBancoPago,
                                location: "after",
                                options: {
                                    icon: "search",
                                    onClick: function () {
                                        AbrirModalPagosBancos(options.row.rowIndex + 1, "Boton");
                                    }
                                }
                            }]
                        }).dxValidator({
                            validationGroup: "ValidarGestionDocumentoBancoPagos_" + consecutivoBancoPago,
                            validationRules: [
                                {
                                    type: "required",
                                    message: "Banco es requerido"
                                }]
                        }).appendTo(container);

                        //SrvComboTabla.ObtenerFiltro({
                        //    Titulo: "Banco",
                        //    Nombre: 'DocumentosPago_Detalle_Banco_' + consecutivoBancoPago,
                        //    urlapi2: '/api/Bancos/Consultar?valida_permiso=false',
                        //    urlapi3: '/api/Bancos/ConsultarPorCodigo?codigo=',
                        //    ValidarVacio: true,
                        //    index: Documento_Banco_Pago_Indice,
                        //    LargoCodigo: 12,
                        //    //LargoTexto: 7,
                        //    Ocultar_Lista: true,
                        //    //Valor: options.data.Banco,
                        //    Contenedor: "gridMovimiento_Bancario"
                        //}).then(function (Datos) {
                        //    $('<div>').append(Datos).appendTo(container);
                        //    var index = (options.row.rowIndex + 1);
                        //    //Asignar Valor
                        //    try {
                        //        $("#txt_filtro_DocumentosPago_Detalle_Banco_" + index).val(options.data.Banco);
                        //    } catch (e) { }

                        //    $("#txt_filtro_DocumentosPago_Detalle_Banco_" + index).change(function (data) {
                        //        options.value = $(this).val();
                        //        options.data.Banco = options.value;
                        //        documento_banco_pago_pendiente_Por_Actualizar(index);

                        //    });

                        //    $("#txt_filtro_DocumentosPago_Detalle_Banco_" + index).focus(function (data) {
                        //        var valor = $("#txt_filtro_DocumentosPago_Detalle_FPago_" + (index)).val();
                        //        if (options.data.FPago != valor) {
                        //            documento_banco_pago_pendiente_Por_Actualizar(index);
                        //        }
                        //    });
                        //})
                    }
                },
                //Documento Referencia
                {
                    caption: "Documento referencia",
                    //width: "160px",
                    allowFiltering: false,
                    allowSorting: false,
                    disabled: !data.habilitar_documento,
                    cssClass: "remover_padding centrarTextoVerticalmente",
                    cellTemplate: function (container, options) {
                        Documento_Banco_Pago_Indice++;
                        $('<div id="txtdocumento_DocRef_pago_DocRef_' + consecutivoBancoPago + '"></div>').dxTextBox({
                            value: options.data.DocRef,
                            name: "txtdocumento_DocRef_pago_DocRef_" + consecutivoBancoPago,
                            disabled: !data.habilitar_documento,
                            inputAttr: {
                                id: "txtdocumento_DocRef_pago_DocRef_cursor_" + consecutivoBancoPago,
                            },
                            tabIndex: Documento_Banco_Pago_Indice,
                            accessKey: "codigo_DocRef",
                            format: {
                                type: "fixedPoint",
                                precision: ptro_gen_cantidad_decimales
                            },
                            onFocusIn: function (data) {
                                ////Valida si cambio
                                //var index = options.row.rowIndex + 1;
                                //var valor = $("#txt_filtro_DocumentosPago_Detalle_Banco_" + index).val();
                                //if (options.data.Banco != valor) {
                                //    documento_banco_pago_pendiente_Por_Actualizar(index);
                                //}
                            },
                            onValueChanged: function (data) {
                                indice = options.row.rowIndex + 1;
                                detalle = options.data;
                                detalle.DocRef = data.value;
                                ValidarConDocumentoTercero(indice);
                                //if ($('#txtdocumento_detalle_pago_Descripcion_Tercero_' + indice).text() != "") {
                                documento_banco_pago_pendiente_Por_Actualizar(options.row.rowIndex + 1);
                                //}
                            },
                        }).dxValidator({
                            validationGroup: "ValidarGestionDocumentoBancoPagos_" + consecutivoBancoPago,
                            validationRules: [
                                {
                                    type: "required",
                                    min: configuracion_recibo_documento_pago.det_Debito_minima,
                                    message: "La Debito minima es " + configuracion_recibo_documento_pago.det_Debito_minima
                                },
                                {
                                    type: "stringLength",
                                    max: 50,
                                    message: "Cuenta inválido."
                                }
                            ]
                        }).appendTo(container);
                    }
                },
                //Naturaleza
                {
                    dataField: "N",
                    caption: "Naturaleza",
                    //fixed: true,
                    //width: "160px",
                    allowFiltering: false,
                    allowSorting: false,
                    disabled: !data.habilitar_documento,
                    cssClass: "remover_padding centrarTextoVerticalmente",
                    cellTemplate: function (container, options) {
                        Documento_Banco_Pago_Indice++;

                        $('<div id="txtDocPago_Banco_Naturaleza_' + consecutivoBancoPago + '"></div>').dxTextBox({
                            value: options.data.N,
                            name: "txtDocPago_Banco_Naturaleza_" + consecutivoBancoPago,
                            disabled: !data.habilitar_documento,
                            inputAttr: {
                                id: "txtDocPago_Banco_Naturaleza_cursor_" + consecutivoBancoPago,
                            },
                            tabIndex: Documento_Banco_Pago_Indice,
                            accessKey: "codigo_Naturaleza",
                            onValueChanged: function (data) {
                                index = options.row.rowIndex + 1;
                                detalle = options.data;
                                detalle.N = data.value;

                                ValidarNaturaleza(index, false, true)
                                documento_banco_pago_pendiente_Por_Actualizar(options.row.rowIndex + 1);
                            },
                            onFocusIn: function (data) {
                                var valor = options.data.N;
                                var index = options.row.rowIndex + 1;
                            },
                            onFocusOut: function (data) {
                                //var index = options.row.rowIndex + 1;
                                //ValidarBancoNaturaleza(index)
                            },
                            onKeyDown: function (data) {
                                if (data.event.key == "Enter") {
                                    ValidarNaturaleza(options.row.rowIndex + 1, true, true)
                                }

                                if (data.event.key == "F4") {
                                    AbrirModalPagosNaturalezas(options.row.rowIndex + 1, "", true);
                                }
                            },
                            buttons: [{
                                name: "BtnDocPago_Banco_Naturaleza_" + consecutivoBancoPago,
                                location: "after",
                                options: {
                                    icon: "search",
                                    onClick: function () {
                                        AbrirModalPagosNaturalezas(options.row.rowIndex + 1, "Boton", true);
                                    }
                                }
                            }]
                        }).dxValidator({
                            validationGroup: "ValidarGestionDocumentoBancoPagos_" + consecutivoBancoPago,
                            validationRules: [
                                {
                                    type: "required",
                                    message: "Naturaleza es requerida"
                                }]
                        }).appendTo(container);

                        //SrvComboTabla.ObtenerFiltro({
                        //    Titulo: "Naturaleza",
                        //    Nombre: 'DocumentosPago_Banco_Naturaleza_' + consecutivoBancoPago,
                        //    urlapi2: '/api/DatosFijos/Naturaleza',
                        //    urlapi3: '/api/DatosFijos/NaturalezaPorCodigo?codigo=',
                        //    ValidarVacio: true,
                        //    index: Documento_Banco_Pago_Indice,
                        //    LargoCodigo: 12,
                        //    Ocultar_Lista: true,
                        //    //Valor: options.data.N,
                        //    Contenedor: "gridMovimiento_Bancario"
                        //}).then(function (Datos) {
                        //    $('<div>').append(Datos).appendTo(container);
                        //    var index = (options.row.rowIndex + 1);
                        //    //Asigna el valor que viene de base de datos
                        //    //Asignar Valor
                        //    try {
                        //        $("#txt_filtro_DocumentosPago_Banco_Naturaleza_" + index).val(options.data.N);
                        //    } catch (e) { }

                        //    $("#txt_filtro_DocumentosPago_Banco_Naturaleza_" + index).change(function (data) {
                        //        options.value = $(this).val();
                        //        options.data.N = options.value;
                        //        documento_banco_pago_pendiente_Por_Actualizar(index);
                        //    });
                        //})
                    }
                },
                //Valor
                {
                    caption: "Valor",
                    dataField: "Valor",
                    //width: "160px",
                    allowFiltering: false,
                    allowSorting: false,
                    disabled: !data.habilitar_documento,
                    cssClass: "remover_padding centrarTextoVerticalmente",
                    cellTemplate: function (container, options) {
                        Documento_Banco_Pago_Indice++;
                        $('<div id="txtdocumento_banco_pago_Valor_' + consecutivoBancoPago + '"></div>').dxNumberBox({
                            value: options.data.Valor,
                            name: "txtdocumento_banco_pago_Valor_" + consecutivoBancoPago,
                            disabled: !data.habilitar_documento,
                            inputAttr: {
                                id: "txtdocumento_banco_pago_Valor_cursor_" + consecutivoBancoPago,
                                style: "width: 100%; text-align:right;",
                            },
                            tabIndex: Documento_Banco_Pago_Indice,
                            format: {
                                type: "fixedPoint",
                                precision: ptro_gen_cantidad_decimales
                            },
                            onValueChanged: function (data) {
                                indice = options.row.rowIndex + 1;
                                detalle = options.data;
                                detalle.Valor = data.value;
                                documento_banco_pago_pendiente_Por_Actualizar(options.row.rowIndex + 1);
                            },
                            onFocusOut: function (data) {
                                if (options.value != data.component._parsedValue) {
                                    detalle = options.data;
                                    detalle.Valor = data.component._parsedValue;
                                    options.value = data.component._parsedValue;
                                    documento_banco_pago_pendiente_Por_Actualizar(options.row.rowIndex + 1);
                                }
                            },
                            onFocusIn: function (data) {
                                ////Valida si cambio
                                //var index = options.row.rowIndex + 1;
                                //var valor = $("#txt_filtro_DocumentosPago_Banco_Naturaleza_" + index).val();
                                //if (options.data.N != valor) {
                                //    documento_banco_pago_pendiente_Por_Actualizar(index);
                                //}
                            },
                            onKeyDown: function (data) { if (data.event.key == "Enter") { } }
                        }).dxValidator({
                            validationGroup: "ValidarGestionDocumentoBancoPagos_" + consecutivoBancoPago,
                            validationRules: [
                                {
                                    type: "numeric",
                                    message: "El campo debe ser numérico."
                                }
                            ]
                        }).appendTo(container);
                    },
                },
                //Botón Eliminar
                {
                    caption: "Eliminar",
                    width: 65,
                    alignment: 'center',
                    cssClass: "remover_padding centrarTextoVerticalmente",
                    cellTemplate: function (container, options) {
                        Eliminar = (options.data.IdSeguridad != undefined && options.data.IdSeguridad != "" && data.habilitar_documento) ? "visible" : "hidden";
                        $("<div>").append($('<a style="visibility:' + Eliminar + ';" title="Eliminar Cuenta" class="dx-link dx-link-delete dx-icon-trash"></a>;').dxButton({
                            onClick: function () {
                                LoadSwalConfirm('error', 'Proceso', '¿Desea eliminar la forma de pago  ' + options.data.FPago + ' del Banco' + options.data.Banco + '?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', EliminarBancoPago, options.data.IdSeguridad);
                            }
                        }).removeClass("dx-button dx-button-normal dx-widget")).append($("")).appendTo(container);
                    }
                },
                //Botón
                {
                    caption: "Guardar",
                    width: 65,
                    disabled: !data.habilitar_documento,
                    alignment: 'center',
                    cssClass: "remover_padding centrarTextoVerticalmente",
                    cellTemplate: function (container, options) {
                        //Documento_Pago_Indice++;
                        $("<div id='txtdocumento_banco_pago_Boton_" + consecutivoBancoPago + "' style='display:none;'></div>").dxButton({
                            icon: "check",
                            type: "success",
                            tabIndex: Documento_Banco_Pago_Indice + 1,
                            name: "txtdocumento_banco_pago_Boton" + consecutivoBancoPago,
                            id: "txtdocumento_banco_pago_Boton" + consecutivoBancoPago,
                            disabled: !data.habilitar_documento,
                            validationGroup: "ValidarGestionDocumentoBancoPagos_" + consecutivoBancoPago,
                            inputAttr: {
                                id: "txtdocumento_banco_pago_Boton" + consecutivoBancoPago,
                                style: "width: 100%; text-align:center;",
                            },
                            accessKey: "No",
                            onClick: function (e) {
                                var result = e.validationGroup.validate();
                                if (result.isValid) {

                                    var index = (options.row.rowIndex + 1);

                                    detalle = {

                                        //"IntTipoRecibo": txt_hgi_DocumentosPago_Transaccion,
                                        "IntRecibo": $("#TxtDocumentosPago_Documento").dxNumberBox("instance").option().value,
                                        "IntRegistro": index,
                                        "IntForPago": $("#txtDocPago_Banco_FormaPago_cursor_" + index).val(),
                                        "StrBanco": $("#txtDocPago_Banco_Banco_cursor_" + index).val(),
                                        //"StrDocumento": detalle.DocRef,
                                        //"IntValor": detalle.Valor,
                                        "IntNaturaleza": $("#txtDocPago_Banco_Naturaleza_cursor_" + index).val()
                                    }

                                    if (detalle.IntForPago == "" || detalle.IntForPago == undefined) {
                                        DevExpress.ui.notify("Debe indicar la Forma de Pago", 'error', 6000);
                                        $("#txtDocPago_Banco_FormaPago_cursor_" + (options.row.rowIndex + 1)).focus();
                                    } else {

                                        if (detalle.StrBanco == "" || detalle.StrBanco == undefined) {
                                            DevExpress.ui.notify("Debe indicar el Banco", 'error', 6000);
                                            $("#txtDocPago_Banco_Banco_cursor_" + (options.row.rowIndex + 1)).focus();
                                        } else {

                                            if (detalle.IntNaturaleza == "" || detalle.IntNaturaleza == undefined) {
                                                DevExpress.ui.notify("Debe indicar la Naturaleza", 'error', 6000);
                                                $("#txtDocPago_Banco_Naturaleza_cursor_" + (options.row.rowIndex + 1)).focus();
                                            } else {
                                                ActualizarDocumentoBancoPago(options.data, (options.row.rowIndex + 1));
                                            }
                                        }
                                    }

                                } else {
                                    DevExpress.ui.notify("Debe validar los campos que estan en color rojo para poder guardar", 'error', 3000);
                                }

                            },
                            onContentReady: function (e) {

                                setTimeout(function () {
                                    $("#txtdocumento_banco_pago_Boton_" + (options.row.rowIndex + 1)).hide();
                                }
                                    , 200);

                            }
                        }).appendTo(container);
                    }
                }
            ],
            summary: {
                groupItems: [
                    {
                        column: "Valor",
                        summaryType: "sum",
                        displayFormat: " {0} Total ",
                        valueFormat: "currency"
                    }
                ],
                totalItems: [
                    {
                        name: "Suma",
                        displayFormat: "{0}",
                        valueFormat: "currency",
                        summaryType: "custom"
                    },
                ],
                calculateCustomSummary: function (options) {
                    //if (options.name === "Suma") {
                    //	if (options.summaryProcess === "start") {
                    //		options.totalValue = 0;
                    //		$('#TotalBancoPagos').text("");
                    //	}
                    //	if (options.summaryProcess === "calculate") {
                    //		options.totalValue = options.totalValue + options.value.Valor;

                    //	}
                    //}
                }
            }
        });

        //Crear Nueva linea en blanco
        CrearNuevoBancoPago(detalle_banco_en_blanco.banco);

        //});
    }

    //Eliminar Detalle Documento Pago
    function EliminarDetallePago(IdSeguridad) {
        SrvDocPagos.EliminarDetalle(IdSeguridad).then(function (data) {
            LlenarEncabezado_DocumentoPago(data);
        });
    }

    function EliminarBancoPago(IdSeguridad) {
        SrvDocPagos.EliminarBanco(IdSeguridad).then(function (data) {
            LlenarEncabezado_DocumentoPago(data);
        });
    }

    function ActualizarDocumentoDetallePago(detalle, index) {

        detalle = {
            "IdSeguridad": detalle.IdSeguridad,
            "IntTipoRecibo": txt_hgi_DocumentosPago_Transaccion,
            "IntTransaccion": $("#txtDocumento_Pago_Transaccion_cursor_" + index).val(),
            "IntRecibo": $("#TxtDocumentosPago_Documento").dxNumberBox("instance").option().value,
            "IntDocumento": detalle.Doc,
            "IntRegistro": index,

            "StrConcepto": $("#txtDocumento_Pago_Concepto_cursor_" + index).val(),
            "StrCuentaNIIF": (configuracion_recibo_documento_pago.modo_contable_usuario == "1") ? $("#txtDocumento_Pago_Cuenta_cursor_" + index).val() : $("#txtDocumento_Pago_CuentaEQ_cursor_" + index).val(),
            "StrCuentaPCGA": (configuracion_recibo_documento_pago.modo_contable_usuario == "0") ? $("#txtDocumento_Pago_Cuenta_cursor_" + index).val() : $("#txtDocumento_Pago_CuentaEQ_cursor_" + index).val(),
            "IntNaturaleza": $("#txtDocumento_Pago_Naturaleza_cursor_" + index).val(),

            "StrTercero": $("#txtDocumento_Pago_Tercero_cursor_" + index).val(),
            "IntDocRef": detalle.DocRef,
            "IntPago": detalle.Valor,
            "IntBase": detalle.Base,
            "IntBase2": detalle.Base2,
            "StrDetalle": detalle.Detalle,
            "IntCuota": detalle.Cuota

        }

        //angular.element('#DocumentosPagoController').scope().GuardarDetallePagoDocumentoCtrl(detalle, index);		
        $rootScope.GuardarDetallePagoDocumentoCtrl(detalle, index);
    }

    //Guardar Detalle del documento
    $rootScope.GuardarDetallePagoDocumentoCtrl = function (detalle, index) {

        if (detalle.IdSeguridad == undefined || detalle.IdSeguridad == "") {
            //validación para que no guarde dos veces el mismo detalle
            if (guardando_detalle_pago_en_proceso) {
                DevExpress.ui.notify("El proceso anterior, aun no ha ternimado", 'error', 3000);
                return false;
            } else {
                guardando_detalle_pago_en_proceso = true;
            }

            SrvDocPagos.GuardarDetalle(detalle).then(function (data) {
                $("#txtdocumento_detalle_pago_Boton_" + index).hide();
                consecutivoPago = 0;
                LlenarEncabezado_DocumentoPago(data);
                txt_hgi_ConDocumento_idSeguridad = data.IdSeguridad;

                setTimeout(function () {
                    $('input[accesskey="codigo_transaccion"]:last').focus();
                    guardando_detalle_pago_en_proceso = false;
                }, 2000);

                //setTimeout(function () {
                //    $('#txtDocumento_Pago_Transaccion_cursor_' + (index + 1)).focus();
                //    guardando_detalle_pago_en_proceso = false;
                //}, 1000);

            }, function (response) {
                if (response.indexOf("desea crearlo") > -1) {
                    LoadSwalConfirm('warning', 'Notificación', 'Documento no existe, desea crearlo?', 'btn btn-warning', 'Aceptar', 'btn btn-light', 'Cancelar', CrearDocumentoNuevo, detalle);
                } else {
                    ErrorGeneral(response);
                }
                guardando_detalle_pago_en_proceso = false;
            });
        } else {
            SrvDocPagos.EditarDetalle(detalle).then(function (data) {
                $("#txtdocumento_detalle_pago_Boton_" + index).hide();
                var lista_detalles_actualizados = data.detalles;
                consecutivoPago = 0;
                LlenarEncabezado_DocumentoPago(data);
                txt_hgi_Documento_pago_idSeguridad = data.IdSeguridad;

                setTimeout(function () {
                    $('#txtDocumento_Pago_Transaccion_cursor_' + (index + 1)).focus();
                    guardando_detalle_pago_en_proceso = false;
                }, 2000);
            });
        }

    }

    //Crear Documento
    function CrearDocumentoNuevo(documento) {

        //console.log("Creando documento.....", documento);

        documento.StrTercero = txt_hgi_DocumentosPago_Tercero;
        documento.DatFecha = $("#TxtDocumentosPago_Fecha").dxDateBox("instance").option().value;
        documento.DatVencimiento = $("#TxtDocumentosPago_Fecha").dxDateBox("instance").option().value;
        SrvDocumentos.GuardarDesdeDetallePago(documento).then(function (data) {
            //console.log("Creo documento.....", documento);
            SrvDocPagos.GuardarDetalle(documento).then(function (data) {
                $("#txtdocumento_detalle_pago_Boton_" + index_pago).hide();
                consecutivoPago = 0;
                LlenarEncabezado_DocumentoPago(data);
                txt_hgi_ConDocumento_idSeguridad = data.IdSeguridad;

                setTimeout(function () {
                    $('input[accesskey="codigo_transaccion"]:last').focus();
                    guardando_detalle_pago_en_proceso = false;
                }, 2000);
            });
        });
    }

    //Actualizar Documento Banco Pago
    function ActualizarDocumentoBancoPago(detalle, index) {
        $("#wait").show();
        detalle = {
            "IdSeguridad": detalle.IdSeguridad,
            "IntTipoRecibo": txt_hgi_DocumentosPago_Transaccion,
            "IntRecibo": $("#TxtDocumentosPago_Documento").dxNumberBox("instance").option().value,
            "IntRegistro": index,
            "IntForPago": $("#txtDocPago_Banco_FormaPago_cursor_" + index).val(),//detalle.FPago,
            "StrBanco": $("#txtDocPago_Banco_Banco_cursor_" + index).val(),//detalle.Banco,
            "StrDocumento": detalle.DocRef,
            "IntValor": detalle.Valor,
            "IntNaturaleza": $("#txtDocPago_Banco_Naturaleza_cursor_" + index).val()//detalle.N
        }
        //angular.element('#DocumentosPagoController').scope().GuardarDetallePagoDocumentoCtrl(detalle, index);		
        $rootScope.GuardarBancoPagoDocumentoCtrl(detalle, index);
    }

    $rootScope.GuardarBancoPagoDocumentoCtrl = function (detalle, index) {

        if (detalle.IdSeguridad == undefined || detalle.IdSeguridad == "") {
            //validación para que no guarde dos veces el mismo detalle
            if (guardando_banco_pago_en_proceso) {
                DevExpress.ui.notify("El proceso anterior, aun no ha ternimado", 'error', 3000);
                return false;
            } else {
                guardando_banco_pago_en_proceso = true;
            }
            $("#txtdocumento_banco_pago_Boton_" + index).hide();
            SrvDocPagos.GuardarBanco(detalle, $rootScope.CajaPuntoVenta).then(function (data) {
                //$("#txtdocumento_banco_pago_Boton_" + index).hide();
                consecutivoBancoPago = 0;
                LlenarEncabezado_DocumentoPago(data);
                txt_hgi_ConDocumento_idSeguridad = data.IdSeguridad;

                setTimeout(function () {
                    $('input[accesskey="codigo_FormaPago"]:last').focus();
                    guardando_banco_pago_en_proceso = false;
                }, 3000);

                //setTimeout(function () {
                //    $('#txtDocPago_Banco_FormaPago_cursor_' + (index + 1)).focus();
                //    guardando_banco_pago_en_proceso = false;
                //}, 2000);

            }, function (response) {
                guardando_banco_pago_en_proceso = false;
            });
        } else {
            SrvDocPagos.EditarBanco(detalle, $rootScope.CajaPuntoVenta).then(function (data) {
                //$("#txtdocumento_banco_pago_Boton_" + index).hide();
                var lista_detalles_actualizados = data.detalles;
                consecutivoBancoPago = 0;
                LlenarEncabezado_DocumentoPago(data);
                txt_hgi_Documento_pago_idSeguridad = data.IdSeguridad;
                setTimeout(function () {
                    $('#txtDocPago_Banco_FormaPago_cursor_' + (index + 1)).focus();
                    guardando_banco_pago_en_proceso = false;
                }, 2000);
            });
        }

    }
    //

    //Detalle
    function documento_detalle_pago_pendiente_Por_Actualizar(index) {
        $("#txtdocumento_detalle_pago_Boton_" + index).show();
        $("#txtdocumento_detalle_pago_Boton_" + index).dxButton({ accessKey: "si" });
    }
    //Banco
    function documento_banco_pago_pendiente_Por_Actualizar(index) {
        $("#txtdocumento_banco_pago_Boton_" + index).show();
        $("#txtdocumento_banco_pago_Boton_" + index).dxButton({ accessKey: "si" });
    }

    //Carga nuevo Detalle pago en Blanco
    function CrearNuevoDetallePago(data) {
        consecutivoPago = 0;
        if (data != "") {
            data.forEach(function (d) {
                Documentos = d;
                AlmacenDocumentosPagos.push([{ type: "insert", data: Documentos }]);
            });
        }
    }

    //Carga nuevo Detalle Banco de Pago en Blanco
    function CrearNuevoBancoPago(data) {
        consecutivoPago = 0;
        if (data != "") {
            data.forEach(function (d) {
                Documentos = d;
                AlmacenDocumentosbancoPagos.push([{ type: "insert", data: Documentos }]);
            });
        }
    }

    //Campos de solo lectura para mostrar descripción
    //Detalle
    function actualizar_descripcion_campos_encabezado(registro_actual) {

        $("#PnlDescripcionDetallePago").show();
        $("#PnlDescripcionBancoPago").hide();

        var Cpto = $("#txtDocumento_Pago_Concepto_cursor_" + registro_actual).val();
        if (Cpto != undefined) {
            $("#TxtDocumentosPago_Concepto").dxSelectBox({ value: Cpto });
        } else {
            $("#TxtDocumentosPago_Concepto").dxSelectBox({ value: "" });
        }

        var Cuenta = $("#txtDocumento_Pago_Cuenta_cursor_" + registro_actual).val();
        if (Cuenta != undefined) {
            $("#TxtDocumentosPago_Cuenta").dxSelectBox({ value: Cuenta });
        } else {
            $("#TxtDocumentosPago_Cuenta").dxSelectBox({ value: "" });
        }

        var Tercero = $("#txtDocumento_Pago_Tercero_cursor_" + registro_actual).val();
        if (Tercero != undefined) {
            //$("#TxtDocumentosPago_Terceros").dxSelectBox({ value: Tercero });
            $("#TxtDocumentosPago_Terceros").dxLookup({ value: Tercero });
        } else {
            //$("#TxtDocumentosPago_Terceros").dxSelectBox({ value: "" });
            $("#TxtDocumentosPago_Terceros").dxLookup({ value: "" });

        }
    }

    //Detalle
    function actualizar_descripcion_campos_banco(registro_actual) {
        $("#PnlDescripcionDetallePago").hide();
        $("#PnlDescripcionBancoPago").show();
        var FormaPago = $("#txtDocPago_Banco_FormaPago_cursor_" + registro_actual).val();
        if (FormaPago != undefined) {
            $("#TxtDocumentosPago_FPago").dxSelectBox({ value: FormaPago });
        } else {
            $("#TxtDocumentosPago_FPago").dxSelectBox({ value: "" });
        }

        var Banco = $("#txtDocPago_Banco_Banco_cursor_" + registro_actual).val();
        if (Banco != undefined) {
            $("#TxtDocumentosPago_DescBanco").dxSelectBox({ value: Banco });
        } else {
            $("#TxtDocumentosPago_DescBanco").dxSelectBox({ value: "" });
        }
    }

    SrvPlanContable.ObtenerSinPermiso().then(function (data) {
        $("#TxtDocumentosPago_Cuenta").dxSelectBox({
            label: "Cuenta",
            dataSource: new DevExpress.data.ArrayStore({
                data: data,
                key: "Codigo"
            }),
            displayExpr: "Descripcion",
            valueExpr: "Codigo",
            value: 0,
            readOnly: true,
            placeholder: ""
        });
    });

    SrvConceptosPago.ObtenerSinPermiso().then(function (data) {
        $("#TxtDocumentosPago_Concepto").dxSelectBox({
            label: "Concepto",
            dataSource: new DevExpress.data.ArrayStore({
                data: data,
                key: "Codigo"
            }),
            displayExpr: "Descripcion",
            valueExpr: "Codigo",
            value: 0,
            readOnly: true,
            placeholder: ""
        });
    });



    //SrvTerceros.ObtenerSinPermiso().then(function (data) {
    //    $("#TxtDocumentosPago_Terceros").dxSelectBox({
    //        label: "Tercero",
    //        dataSource: new DevExpress.data.ArrayStore({
    //            data: data,
    //            key: "Codigo"
    //        }),
    //        displayExpr: "Descripcion",
    //        valueExpr: "Codigo",
    //        value: 0,
    //        readOnly: true,
    //        placeholder: ""
    //    });
    //});

    CargarListaLookup("/api/Terceros/Obtener?valida_permiso=false", "TxtDocumentosPago_Terceros", "Tercero", "StrIdTercero", "StrNombre");
    $("#TxtDocumentosPago_Terceros").dxLookup({
        label: "Tercero",
        displayExpr: "StrNombre",
        valueExpr: "StrIdTercero",
        value: "",
        readOnly: true,
        placeholder: ""
    });

    SrvFormasPago.ObtenerSinPermiso().then(function (data) {
        $("#TxtDocumentosPago_FPago").dxSelectBox({
            label: "Forma de pago",
            dataSource: new DevExpress.data.ArrayStore({
                data: data,
                key: "Codigo"
            }),
            displayExpr: "Descripcion",
            valueExpr: "Codigo",
            value: 0,
            readOnly: true,
            placeholder: ""
        });
    });


    SrvBancos.ObtenerSinPermiso().then(function (data) {
        $("#TxtDocumentosPago_DescBanco").dxSelectBox({
            label: "Banco",
            dataSource: new DevExpress.data.ArrayStore({
                data: data,
                key: "Codigo"
            }),
            displayExpr: "Descripcion",
            valueExpr: "Codigo",
            value: 0,
            readOnly: true,
            placeholder: ""
        });
    });
    //**************************************************

});

app.controller('F4TransaccionesController', function F4TransaccionesController($scope, $rootScope, $location, SrvTransacciones) {
    $rootScope.ConsultarTransacciones = function () {
        imagen_de_carga = false;
        SrvTransacciones.ObtenerSinPermiso().then(function (data) {
            imagen_de_carga = true;
            Datos_F4_Transaccion = data;

            $("#gridF4Transacciones").dxDataGrid({
                dataSource: data,
                rowAlternationEnabled: true,
                showRowLines: true,
                showColumnLines: true,
                showBorders: true,
                focusedRowEnabled: true,
                keyExpr: "Codigo",
                filterRow: {
                    visible: true,
                    applyFilter: "auto"
                },
                headerFilter: {
                    visible: true
                },
                paging: {
                    pageSize: 12
                },
                onKeyDown: function (data) {
                    if (data.event.originalEvent.key == 'Enter') {
                        Obtener_F4_Transaccion(CodigoTransaccionGlobal);
                        cerrarModal('modal_F4_Transaccion');
                    }
                },
                onFocusedRowChanged: function (e) {
                    try {
                        CodigoTransaccionGlobal = e.row.key;
                    } catch (e) {
                        $("#gridF4Transacciones").dxDataGrid("instance").refresh();
                    }
                },
                onRowDblClick: function (e) {
                    Obtener_F4_Transaccion(e.key);
                    cerrarModal('modal_F4_Transaccion');
                },
                columns: [
                    {
                        caption: "Código",
                        dataField: "Codigo"
                    },
                    {
                        caption: "Descripción",
                        dataField: "Descripcion"
                    }]
            });


        });
    }

    Obtener_F4_Transaccion = function (Codigo) {
        return seleccionarTransaccion(Codigo);
    };

    var cant_busquedas = 0;
    function seleccionarTransaccion(Codigo) {
        fLen = Datos_F4_Transaccion.length;
        var TransaccionExiste = false;

        for (i = 0; i < fLen; i++) {
            if (Datos_F4_Transaccion[i].Codigo == Codigo) {
                $('#txtDocumento_Pago_Transaccion_' + index_pago).dxTextBox({ value: Codigo });
                //$('#txtDocumento_Pago_Concepto_' + index_pago).dxTextBox({ value: "0" }); 
                $('#txtDocumento_Pago_Naturaleza_' + index_pago).dxTextBox({ value: configuracion_recibo_documento_pago.naturaleza_new });

                try {
                    $('#txtDocumento_Pago_Tercero_' + index_pago).dxTextBox({ value: txt_hgi_DocumentosPago_Tercero });
                } catch (e) {

                }

                $('#txtdocumento_detalle_pago_DocRef_' + index_pago).dxTextBox({ value: "0" });
                $("#txtdocumento_detalle_cuota_" + index_pago).dxNumberBox({ value: 1 });
                $('#txtdocumento_detalle_pago_' + index_pago).dxNumberBox({ value: 0 });

                setTimeout(function () {
                    $('#txtdocumento_documento_pago_cursor_' + index_pago).focus()
                }, 200);


            }
        }

        if (TransaccionExiste == false) {
            imagen_de_carga = false;
            SrvTransacciones.ConsultarPorCodigoLimpio(Codigo).then(function (resp) {
                imagen_de_carga = true;
                cant_busquedas += 1;
                if (cant_busquedas < 2) {
                    seleccionarTransaccion(Codigo);
                }

            }).catch(function (resp) {
                $('#txtDocumento_Pago_Transaccion_' + index_pago).dxTextBox({ value: null });
                $('#txtDocumento_Pago_Concepto_' + index_pago).dxTextBox({ value: null });
                $('#txtDocumento_Pago_Naturaleza_' + index_pago).dxTextBox({ value: null });
                try {
                    $('#txtDocumento_Pago_Tercero_' + index_pago).dxTextBox({ value: null });
                } catch (e) {

                }
                $('#txtdocumento_detalle_pago_DocRef_' + index_pago).dxTextBox({ value: null });
                $("#txtdocumento_detalle_cuota_" + index_pago).dxNumberBox({ value: null });
                $('#txtdocumento_detalle_pago_' + index_pago).dxNumberBox({ value: null });

                setTimeout(function () {
                    $('#txtDocumento_Pago_Transaccion_cursor_' + index_pago).focus()
                }, 500);

                return false;
            });
        } else {
            cant_busquedas = 0;
        }

        return true;
    }

});

app.controller('F4ConceptosController', function F4ConceptosController($scope, $rootScope, $location, SrvConceptosPago, SrvDocPagos) {
    $rootScope.ConsultarConceptos = function () {
        imagen_de_carga = false;
        SrvConceptosPago.ObtenerSinPermiso().then(function (data) {
            imagen_de_carga = true;
            Datos_F4_Concepto = data;

            $("#gridF4Conceptos").dxDataGrid({
                dataSource: data,
                rowAlternationEnabled: true,
                showRowLines: true,
                showColumnLines: true,
                showBorders: true,
                focusedRowEnabled: true,
                keyExpr: "Codigo",
                filterRow: {
                    visible: true,
                    applyFilter: "auto"
                },
                headerFilter: {
                    visible: true
                },
                paging: {
                    pageSize: 12
                },
                onKeyDown: function (data) {
                    if (data.event.originalEvent.key == 'Enter') {
                        Obtener_F4_Concepto(CodigoConceptoGlobal, true);
                        cerrarModal('modal_F4_Concepto');
                    }
                },
                onFocusedRowChanged: function (e) {
                    try {
                        CodigoConceptoGlobal = e.row.key;
                    } catch (e) {
                        $("#gridF4Conceptos").dxDataGrid("instance").refresh();
                    }
                },
                onRowDblClick: function (e) {
                    Obtener_F4_Concepto(e.key, true);
                    cerrarModal('modal_F4_Concepto');
                },
                columns: [
                    {
                        caption: "Código",
                        dataField: "Codigo"
                    },
                    {
                        caption: "Descripción",
                        dataField: "Descripcion"
                    }]
            });


        });
    }

    Obtener_F4_Concepto = function (Codigo, cambia_foco) {
        return seleccionarConcepto(Codigo, cambia_foco);
    };

    var cant_busquedas = 0;
    function seleccionarConcepto(Codigo, cambia_foco) {

        fLen = Datos_F4_Concepto.length;
        var ConceptoExiste = false;

        for (i = 0; i < fLen; i++) {
            if (Datos_F4_Concepto[i].Codigo == Codigo) {
                $('#txtDocumento_Pago_Concepto_' + index_pago).dxTextBox({ value: Codigo });
                SrvConceptosPago.ObtenerPorCodigoSinPermiso(Codigo).then(function (data) {
                    Datos_Cuenta_Mov = { Codigo: data.Cuenta };
                    try {
                        $('#txtDocumento_Pago_Cuenta_' + index_pago).dxTextBox({ value: data.Cuenta });
                        $('#txtDocumento_Pago_CuentaEQ_' + index_pago).dxTextBox({ value: data.CuentaEquivalente });
                    } catch (e) {

                    }

                    if (data.ActualizaValor == 1) {
                        $('#txtdocumento_detalle_pago_Valor_' + index_pago).dxNumberBox({ value: data.Valor });
                    } else {
                        if ($('#txtdocumento_detalle_pago_Valor_' + index_pago).dxNumberBox("option", "value") == null || $('#txtdocumento_detalle_pago_Valor_' + index_pago).dxNumberBox("option", "value") == '' || $('#txtdocumento_detalle_pago_Valor_cursor' + index_pago).val() == null) {

                            var transaccion = $("#txtDocumento_Pago_Transaccion_cursor_" + index_pago).val();
                            var tercero = $("#txtDocumento_Pago_Tercero_cursor_" + index_pago).val();
                            var documento = $("#txtdocumento_documento_pago_cursor_" + index_pago).val();
                            var cuota = $("#txtdocumento_detalle_cuota_cursor_" + index_pago).val() ? $("#txtdocumento_detalle_cuota_cursor_" + index_pago).val() : 1;

                            const resultadoFiltrado = cartera_filtrada.find(item =>
                                item.Tr == transaccion &&
                                item.Doc == documento &&
                                item.Cuota == cuota);

                            if (resultadoFiltrado) {
                                saldoCateraDoc = resultadoFiltrado.Valor;
                                $('#txtdocumento_detalle_pago_DocRef_' + index_pago).dxTextBox({ value: resultadoFiltrado.DocRef });
                                $('#txtdocumento_detalle_pago_Valor_' + index_pago).dxNumberBox({ value: resultadoFiltrado.Valor });
                            } else {
                                if (transaccion != '' && tercero != '') {
                                    SrvDocPagos.ObtenerCarteraTercero(transaccion, documento, tercero).then(function (data) {
                                        const resultadoFiltrado = data.find(item =>
                                            item.Tr == transaccion &&
                                            item.Doc == documento &&
                                            item.Cuota == cuota);

                                        if (resultadoFiltrado) {
                                            saldoCateraDoc = resultadoFiltrado.Valor;
                                            $('#txtdocumento_detalle_pago_DocRef_' + index_pago).dxTextBox({ value: resultadoFiltrado.DocRef });
                                            $('#txtdocumento_detalle_pago_Valor_' + index_pago).dxNumberBox({ value: resultadoFiltrado.Valor });
                                        }
                                    })
                                }
                            }
                        }
                    }
                });

                if (cambia_foco) {
                    if (configuracion_recibo_documento_pago.pagos_maneja_cuenta) {
                        setTimeout(function () { $('#txtDocumento_Pago_Cuenta_cursor_' + index_pago).focus() }, 200);
                    } else {
                        setTimeout(function () { $('#txtDocumento_Pago_Naturaleza_cursor_' + index_pago).focus() }, 200);
                    }
                }

            }
        }

        if (ConceptoExiste == false) {
            imagen_de_carga = false;
            SrvConceptosPago.ObtenerPorCodigoNew(Codigo).then(function (resp) {
                imagen_de_carga = true;
                cant_busquedas += 1;
                if (cant_busquedas < 2) {
                    seleccionarConcepto(Codigo);
                }

            }).catch(function (resp) {
                $('#txtDocumento_Pago_Concepto_' + index_pago).dxTextBox({ value: null });

                setTimeout(function () {
                    $('#txtDocumento_Pago_Concepto_cursor_' + index_pago).focus()
                }, 500);

                return false;
            });
        } else {
            cant_busquedas = 0;
        }

        return true;
    }

});

app.controller('F4CuentasController', function F4CuentasController($scope, $rootScope, $location, SrvPlanContable) {

    var Valores_Defecto = JSON.parse(sessionStorage.getItem("Valores_Defecto"));

    $rootScope.ConsultarCuentas = function () {
        imagen_de_carga = false;
        SrvPlanContable.ObtenerSinPermiso().then(function (data) {
            imagen_de_carga = true;
            Datos_F4_Cuenta = data;

            $("#gridF4Cuentas").dxDataGrid({
                dataSource: data,
                rowAlternationEnabled: true,
                showRowLines: true,
                showColumnLines: true,
                showBorders: true,
                focusedRowEnabled: true,
                keyExpr: "Codigo",
                filterRow: {
                    visible: true,
                    applyFilter: "auto"
                },
                headerFilter: {
                    visible: true
                },
                paging: {
                    pageSize: 12
                },
                onKeyDown: function (data) {
                    if (data.event.originalEvent.key == 'Enter') {
                        Obtener_F4_Cuenta(CodigoCuentaGlobal, true);
                        cerrarModal('modal_F4_Cuenta');
                    }
                },
                onFocusedRowChanged: function (e) {
                    try {
                        CodigoCuentaGlobal = e.row.key;
                    } catch (e) {
                        $("#gridF4Cuentas").dxDataGrid("instance").refresh();
                    }
                },
                onRowDblClick: function (e) {
                    Obtener_F4_Cuenta(e.key, true);
                    cerrarModal('modal_F4_Cuenta');
                },
                columns: [
                    {
                        caption: "Código",
                        dataField: "Codigo"
                    },
                    {
                        caption: "Descripción",
                        dataField: "Descripcion"
                    }]
            });

        });
    }

    Obtener_F4_Cuenta = function (Codigo, cambia_foco) {
        return seleccionarCuenta(Codigo, cambia_foco);
    };

    var cant_busquedas = 0;
    function seleccionarCuenta(Codigo, cambia_foco) {

        fLen = Datos_F4_Cuenta.length;
        var CuentaExiste = false;

        for (i = 0; i < fLen; i++) {
            if (Datos_F4_Cuenta[i].Codigo == Codigo) {

                $('#txtDocumento_Pago_Cuenta_' + index_pago).dxTextBox({ value: Codigo });
                try {
                    $('#txtDocumento_Pago_CuentaEQ_' + index_pago).dxTextBox({ value: Datos_F4_Cuenta[i].CuentaEQ });
                } catch (e) {

                }

                if (cambia_foco) {
                    if (Valores_Defecto.IntModoGral == 2) {
                        setTimeout(function () { $('#txtDocumento_Pago_CuentaEQ_cursor_' + index_pago).focus() }, 200);
                    } else {
                        setTimeout(function () { $('#txtDocumento_Pago_Naturaleza_cursor_' + index_pago).focus() }, 200);
                    }
                }
            }
        }

        if (CuentaExiste == false) {
            imagen_de_carga = false;
            SrvPlanContable.ObtenerPorCodigoMovimiento(true, Codigo).then(function (resp) {
                Datos_Cuenta_Mov = resp
                imagen_de_carga = true;
                cant_busquedas += 1;
                if (cant_busquedas < 2) {
                    seleccionarCuenta(Codigo);
                }

            }).catch(function (resp) {
                DevExpress.ui.notify(resp, 'error', 3000);
                $('#txtDocumento_Pago_Cuenta_' + index_pago).dxTextBox({ value: null });

                setTimeout(function () {
                    $('#txtDocumento_Pago_Cuenta_cursor_' + index_pago).focus()
                }, 500);

                return false;
            });
        } else {
            cant_busquedas = 0;
        }

        return true;
    }

});

app.controller('F4CuentasEQController', function F4CuentasEQController($scope, $rootScope, $location, SrvPlanContable) {
    $rootScope.ConsultarCuentasEQ = function () {
        imagen_de_carga = false;
        SrvPlanContable.ObtenerEquivalente().then(function (data) {
            imagen_de_carga = true;
            Datos_F4_CuentaEQ = data;

            $("#gridF4CuentasEQ").dxDataGrid({
                dataSource: data,
                rowAlternationEnabled: true,
                showRowLines: true,
                showColumnLines: true,
                showBorders: true,
                focusedRowEnabled: true,
                keyExpr: "Codigo",
                filterRow: {
                    visible: true,
                    applyFilter: "auto"
                },
                headerFilter: {
                    visible: true
                },
                paging: {
                    pageSize: 12
                },
                onKeyDown: function (data) {
                    if (data.event.originalEvent.key == 'Enter') {
                        Obtener_F4_CuentaEQ(CodigoCuentaEQGlobal, true);
                        cerrarModal('modal_F4_CuentaEQ');
                    }
                },
                onToolbarPreparing: function (e) {
                    setTimeout(function () {
                        $('#gridF4CuentasEQ :input:first').attr('id', 'txtFiltroCodigoCuentaEQ_');
                        $('#gridF4CuentasEQ :input:eq(1)').attr('id', 'txtFiltroDescrCuentaEQ_');
                        $('#txtFiltroCodigoCuentaEQ_').focus();

                        $('#gridF4CuentasEQ :input:first').attr('tabindex', '1000000');
                        $('#gridF4CuentasEQ :input:eq(1)').attr('tabindex', '1000001');

                        $('#txtFiltroCodigoCuentaEQ_').keydown(function (event) {
                            if (event.keyCode == 39) {
                                $('#txtFiltroDescrCuentaEQ_').focus();
                            }
                            if (event.keyCode == 40) {
                                $('#gridF4CuentasEQ').dxDataGrid({ focusedRowIndex: 0 });
                                $('#gridF4CuentasEQ tr:eq(2)').focus();
                            }
                        });
                        $('#txtFiltroDescrCuentaEQ_').keydown(function (event) {
                            if (event.keyCode == 37) {
                                $('#txtFiltroCodigoCuentaEQ_').focus();
                            } if (event.keyCode == 40) {
                                $('#gridF4CuentasEQ').dxDataGrid({ focusedRowIndex: 0 });
                                $('#gridF4CuentasEQ tr:eq(2)').focus();
                            }
                        });
                    }, 200);
                },
                onFocusedRowChanged: function (e) {
                    try {
                        CodigoCuentaEQGlobal = e.row.key;
                    } catch (e) {
                        $("#gridF4CuentasEQ").dxDataGrid("instance").refresh();
                    }
                },
                onRowDblClick: function (e) {
                    Obtener_F4_CuentaEQ(e.key, true);
                    cerrarModal('modal_F4_CuentaEQ');
                },
                columns: [
                    {
                        caption: "Código",
                        dataField: "Codigo"
                    },
                    {
                        caption: "Descripción",
                        dataField: "Descripcion"
                    }]
            });

        });
    }

    Obtener_F4_CuentaEQ = function (Codigo, cambia_foco) {
        return seleccionarCuentaEQ(Codigo, cambia_foco);
    };

    var cant_busquedas = 0;
    function seleccionarCuentaEQ(Codigo, cambia_foco) {

        fLen = Datos_F4_CuentaEQ.length;
        var CuentaEQExiste = false;

        for (i = 0; i < fLen; i++) {
            if (Datos_F4_CuentaEQ[i].Codigo == Codigo) {
                $('#txtDocumento_Pago_CuentaEQ_' + index_pago).dxTextBox({ value: Codigo });

                if (cambia_foco) {
                    setTimeout(function () { $('#txtDocumento_Pago_Naturaleza_cursor_' + index_pago).focus() }, 200);
                }
            }
        }

        if (CuentaEQExiste == false) {
            imagen_de_carga = false;
            SrvPlanContable.ObtenerPorCodigoMovimiento(false, Codigo).then(function (resp) {
                imagen_de_carga = true;
                cant_busquedas += 1;
                if (cant_busquedas < 2) {
                    seleccionarCuentaEQ(Codigo);
                }

            }).catch(function (resp) {
                $('#txtDocumento_Pago_CuentaEQ_' + index_pago).dxTextBox({ value: null });

                setTimeout(function () {
                    $('#txtDocumento_Pago_CuentaEQ_cursor_' + index_pago).focus()
                }, 500);

                return false;
            });
        } else {
            cant_busquedas = 0;
        }

        return true;
    }

});

app.controller('F4NaturalezasController', function F4NaturalezasController($scope, $rootScope, $location, SrvDatosFijos) {
    $rootScope.ConsultarNaturalezas = function () {
        imagen_de_carga = false;
        SrvDatosFijos.Naturaleza().then(function (data) {
            imagen_de_carga = true;
            Datos_F4_Naturaleza = data;

            $("#gridF4Naturalezas").dxDataGrid({
                dataSource: data,
                rowAlternationEnabled: true,
                showRowLines: true,
                showColumnLines: true,
                showBorders: true,
                focusedRowEnabled: true,
                keyExpr: "Codigo",
                filterRow: {
                    visible: true,
                    applyFilter: "auto"
                },
                headerFilter: {
                    visible: true
                },
                paging: {
                    pageSize: 12
                },
                onKeyDown: function (data) {
                    if (data.event.originalEvent.key == 'Enter') {
                        Obtener_F4_Naturaleza(CodigoNaturalezaGlobal, true, GridNaturaleza_Banco);
                        cerrarModal('modal_F4_Naturaleza');
                    }
                },
                onToolbarPreparing: function (e) {
                    setTimeout(function () {
                        $('#gridF4Naturalezas :input:first').attr('id', 'txtFiltroCodigoNaturaleza_');
                        $('#gridF4Naturalezas :input:eq(1)').attr('id', 'txtFiltroDescrNaturaleza_');
                        $('#txtFiltroCodigoNaturaleza_').focus();

                        $('#gridF4Naturalezas :input:first').attr('tabindex', '1000000');
                        $('#gridF4Naturalezas :input:eq(1)').attr('tabindex', '1000001');

                        $('#txtFiltroCodigoNaturaleza_').keydown(function (event) {
                            if (event.keyCode == 39) {
                                $('#txtFiltroDescrNaturaleza_').focus();
                            }
                            if (event.keyCode == 40) {
                                $('#gridF4Naturalezas').dxDataGrid({ focusedRowIndex: 0 });
                                $('#gridF4Naturalezas tr:eq(2)').focus();
                            }
                        });
                        $('#txtFiltroDescrNaturaleza_').keydown(function (event) {
                            if (event.keyCode == 37) {
                                $('#txtFiltroCodigoNaturaleza_').focus();
                            } if (event.keyCode == 40) {
                                $('#gridF4Naturalezas').dxDataGrid({ focusedRowIndex: 0 });
                                $('#gridF4Naturalezas tr:eq(2)').focus();
                            }
                        });
                    }, 200);
                },
                onFocusedRowChanged: function (e) {
                    try {
                        CodigoNaturalezaGlobal = e.row.key;
                    } catch (e) {
                        $("#gridF4Naturalezas").dxDataGrid("instance").refresh();
                    }
                },
                onRowDblClick: function (e) {
                    Obtener_F4_Naturaleza(e.key, true, GridNaturaleza_Banco);
                    cerrarModal('modal_F4_Naturaleza');
                },
                columns: [
                    {
                        caption: "Código",
                        dataField: "Codigo"
                    },
                    {
                        caption: "Descripción",
                        dataField: "Descripcion"
                    }]
            });

        });
    }

    Obtener_F4_Naturaleza = function (Codigo, cambia_foco, banco) {
        return seleccionarNaturaleza(Codigo, cambia_foco, banco);
    };

    var cant_busquedas = 0;
    function seleccionarNaturaleza(Codigo, cambia_foco, banco) {

        fLen = Datos_F4_Naturaleza.length;
        var NaturalezaExiste = false;

        for (i = 0; i < fLen; i++) {
            if (Datos_F4_Naturaleza[i].Codigo == Codigo) {
                if (!banco) {
                    $('#txtDocumento_Pago_Naturaleza_' + index_pago).dxTextBox({ value: Codigo });

                    if (cambia_foco) {
                        var cuenta_linea = $('#txtDocumento_Pago_Cuenta_cursor_' + index_pago).val()
                        if (configuracion_recibo_documento_pago.pagos_maneja_tercero) {
                            try {
                                if (Datos_Cuenta_Mov.Codigo == cuenta_linea && Datos_Cuenta_Mov.Tercero == 1) {
                                    setTimeout(function () { $('#txtDocumento_Pago_Tercero_cursor_' + index_pago).focus() }, 200);
                                } else if (Datos_Cuenta_Mov.Codigo == cuenta_linea && Datos_Cuenta_Mov.Referencia == 1) {
                                    setTimeout(function () { $('#txtdocumento_detalle_pago_DocRef_cursor_' + index_pago).focus() }, 200);
                                } else {
                                    if (Datos_Cuenta_Mov.Codigo == cuenta_linea) {
                                        setTimeout(function () { $('#txtdocumento_detalle_pago_Valor_cursor_' + index_pago).focus() }, 200);
                                    } else {
                                        if (configuracion_recibo_documento_pago.pagos_maneja_cuenta) {
                                            setTimeout(function () { $('#txtDocumento_Pago_Cuenta_cursor_' + index_pago).focus() }, 200);
                                        } else {
                                            setTimeout(function () { $('#txtDocumento_Pago_Tercero_cursor_' + index_pago).focus() }, 200);
                                        }
                                    }
                                }
                            } catch (e) {
                                setTimeout(function () { $('#txtDocumento_Pago_Tercero_cursor_' + index_pago).focus() }, 200);
                            }
                        }
                        //else if (configuracion_recibo_documento_pago.pagos_maneja_tercero2) {
                        //PENDIENTE PARA CUANDO SE INCLUYA TERCERO 2 EN EL DETALLE DEL PAGO
                        //}
                        else {
                            try {
                                if (Datos_Cuenta_Mov.Codigo == cuenta_linea && Datos_Cuenta_Mov.Referencia == 1) {
                                    setTimeout(function () { $('#txtdocumento_detalle_pago_DocRef_cursor_' + index_pago).focus() }, 200);
                                } else {
                                    if (Datos_Cuenta_Mov.Codigo == cuenta_linea) {
                                        setTimeout(function () { $('#txtdocumento_detalle_pago_Valor_cursor_' + index_pago).focus() }, 200);
                                    } else {
                                        if (configuracion_recibo_documento_pago.pagos_maneja_cuenta) {
                                            setTimeout(function () { $('#txtDocumento_Pago_Cuenta_cursor_' + index_pago).focus() }, 200);
                                        } else {
                                            setTimeout(function () { $('#txtdocumento_detalle_pago_DocRef_cursor_' + index_pago).focus() }, 200);
                                        }
                                    }
                                }
                            } catch (e) {
                                setTimeout(function () { $('#txtdocumento_detalle_pago_DocRef_cursor_' + index_pago).focus() }, 200);
                            }
                        }
                    }
                } else {
                    $('#txtDocPago_Banco_Naturaleza_' + index_banco).dxTextBox({ value: Codigo });

                    if (cambia_foco) {
                        setTimeout(function () { $('#txtdocumento_banco_pago_Valor_cursor_' + index_banco).focus() }, 200);
                    }
                }
            }
        }

        if (NaturalezaExiste == false) {

        } else {
            cant_busquedas = 0;
        }

        return true;
    }

});

app.controller('F4TercerosController', function F4TercerosController($scope, $rootScope, $location, SrvTerceros) {
    $rootScope.ConsultarTerceros = function () {
        imagen_de_carga = false;
        SrvTerceros.ObtenerSinPermiso().then(function (data) {

            var Valores_Defecto = JSON.parse(sessionStorage.getItem("Valores_Defecto"));
            var ver_dato1 = Valores_Defecto.BitTerceroConsultaDato1;

            imagen_de_carga = true;
            Datos_F4_Tercero = data;

            $("#gridF4Terceros").dxDataGrid({
                dataSource: data,
                rowAlternationEnabled: true,
                showRowLines: true,
                showColumnLines: true,
                showBorders: true,
                focusedRowEnabled: true,
                keyExpr: "Codigo",
                filterRow: {
                    visible: true,
                    applyFilter: "auto"
                },
                headerFilter: {
                    visible: true
                },
                paging: {
                    pageSize: 12
                },
                onKeyDown: function (data) {
                    if (data.event.originalEvent.key == 'Enter') {
                        Obtener_F4_Tercero(CodigoTerceroGlobal, true);
                        cerrarModal('modal_F4_Tercero');
                    }
                },
                onToolbarPreparing: function (e) {
                    setTimeout(function () {
                        $('#gridF4Terceros :input:first').attr('id', 'txtFiltroCodigoTercero_');
                        $('#gridF4Terceros :input:eq(1)').attr('id', 'txtFiltroDescrTercero_');
                        $('#gridF4Terceros :input:eq(2)').attr('id', 'txtFiltroTerceroDato1_');

                        $('#txtFiltroCodigoTercero_').focus();

                        $('#gridF4Terceros :input:first').attr('tabindex', '1000000');
                        $('#gridF4Terceros :input:eq(1)').attr('tabindex', '1000001');
                        $('#gridF4Terceros :input:eq(2)').attr('tabindex', '1000002');

                        $('#txtFiltroCodigoTercero_').keydown(function (event) {
                            if (event.keyCode == 39) {
                                setTimeout(function () {
                                    $('#txtFiltroDescrTercero_').focus();
                                }, 100);
                            }

                            if (event.keyCode == 40) {
                                $('#gridF4Terceros').dxDataGrid({ focusedRowIndex: 0 });
                                $('#gridF4Terceros tr:eq(2)').focus();
                            }
                        });

                        $('#txtFiltroDescrTercero_').keydown(function (event) {
                            if (event.keyCode == 37) {
                                $('#txtFiltroCodigoTercero_').focus();
                            }

                            if (event.keyCode == 39) {
                                $('#txtFiltroTerceroDato1_').focus();
                            }

                            if (event.keyCode == 40) {
                                $('#gridF4Terceros').dxDataGrid({ focusedRowIndex: 0 });
                                $('#gridF4Terceros tr:eq(2)').focus();
                            }
                        });

                        $('#txtFiltroTerceroDato1_').keydown(function (event) {
                            if (event.keyCode == 37) {
                                $('#txtFiltroDescrTercero_').focus();
                            }
                            if (event.keyCode == 40) {
                                $('#gridF4Terceros').dxDataGrid({ focusedRowIndex: 0 });
                                $('#gridF4Terceros tr:eq(2)').focus();
                            }
                        });
                    }, 200);
                },
                onFocusedRowChanged: function (e) {
                    try {
                        CodigoTerceroGlobal = e.row.key;
                    } catch (e) {
                        $("#gridF4Terceros").dxDataGrid("instance").refresh();
                    }
                },
                onRowDblClick: function (e) {
                    Obtener_F4_Tercero(e.key, true);
                    cerrarModal('modal_F4_Tercero');
                },
                columns: [
                    {
                        caption: "Código",
                        dataField: "Codigo"
                    },
                    {
                        caption: "Descripción",
                        dataField: "Descripcion"
                    },
                    {
                        caption: "Dato1",
                        dataField: "Dato1",
                        visible: ver_dato1
                    }]
            });

        });
    }

    Obtener_F4_Tercero = function (Codigo, cambia_foco) {
        return seleccionarTercero(Codigo, cambia_foco);
    };

    var cant_busquedas = 0;
    function seleccionarTercero(Codigo, cambia_foco) {

        fLen = Datos_F4_Tercero.length;
        var TerceroExiste = false;

        for (i = 0; i < fLen; i++) {
            if (Datos_F4_Tercero[i].Codigo == Codigo) {
                $('#txtDocumento_Pago_Tercero_' + index_pago).dxTextBox({ value: Codigo });

                if (cambia_foco) {

                    if (configuracion_recibo_documento_pago.pagos_bloquea_no_tercero) {
                        if (Codigo != txt_hgi_DocumentosPago_Tercero) {

                            var campo_tercero_pago = $('#txtDocumento_Pago_Tercero_' + index_pago).dxTextBox('instance');
                            campo_tercero_pago.option('validationStatus', 'invalid');
                            DevExpress.ui.notify("El documento no pertenece al tercero.", 'error', 3000);

                            setTimeout(function () {
                                $('#txtDocumento_Pago_Tercero_cursor_' + index_pago).focus()
                            }, 500);

                        } else {
                            var campo_tercero_pago = $('#txtDocumento_Pago_Tercero_' + index_pago).dxTextBox('instance');
                            campo_tercero_pago.option('validationStatus', 'valid');
                        }
                    }

                    var cuenta_linea = $('#txtDocumento_Pago_Cuenta_cursor_' + index_pago).val()
                    //if (configuracion_recibo_documento_pago.pagos_maneja_tercero2) {
                    //    //PENDIENTE PARA CUANDO SE INCLUYA TERCERO 2 EN EL DETALLE DEL PAGO
                    //}
                    //else {
                    try {
                        if (Datos_Cuenta_Mov.Codigo == cuenta_linea && Datos_Cuenta_Mov.Referencia == 1) {
                            setTimeout(function () { $('#txtdocumento_detalle_pago_DocRef_cursor_' + index_pago).focus() }, 200);
                        } else {
                            if (Datos_Cuenta_Mov.Codigo == cuenta_linea) {
                                setTimeout(function () { $('#txtdocumento_detalle_pago_Valor_cursor_' + index_pago).focus() }, 200);
                            } else {
                                setTimeout(function () { $('#txtDocumento_Pago_Cuenta_cursor_' + index_pago).focus() }, 200);
                            }
                        }
                    } catch (e) {
                        setTimeout(function () { $('#txtdocumento_detalle_pago_DocRef_cursor_' + index_pago).focus() }, 200);
                    }
                    //}
                } else {

                    if (configuracion_recibo_documento_pago.pagos_bloquea_no_tercero) {
                        if (Codigo != txt_hgi_DocumentosPago_Tercero) {

                            var campo_tercero_pago = $('#txtDocumento_Pago_Tercero_' + index_pago).dxTextBox('instance');
                            campo_tercero_pago.option('validationStatus', 'invalid');
                            DevExpress.ui.notify("El documento no pertenece al tercero.", 'error', 3000);

                        } else {
                            var campo_tercero_pago = $('#txtDocumento_Pago_Tercero_' + index_pago).dxTextBox('instance');
                            campo_tercero_pago.option('validationStatus', 'valid');
                        }
                    }
                }
            }
        }

        if (TerceroExiste == false) {
            imagen_de_carga = false;
            SrvTerceros.ObtenerPorCodigo(Codigo, false).then(function (resp) {
                imagen_de_carga = true;
                cant_busquedas += 1;
                if (cant_busquedas < 2) {
                    seleccionarTercero(Codigo);
                }

            }).catch(function (resp) {
                $('#txtDocumento_Pago_Tercero_' + index_pago).dxTextBox({ value: null });

                setTimeout(function () {
                    $('#txtDocumento_Pago_Tercero_cursor_' + index_pago).focus()
                }, 500);

                return false;
            });
        } else {
            cant_busquedas = 0;
        }

        return true;
    }

});

app.controller('F4FormaPagosController', function F4FormaPagosController($scope, $rootScope, $location, SrvFormasPago) {
    $rootScope.ConsultarFormaPagos = function () {
        imagen_de_carga = false;
        SrvFormasPago.ObtenerActivas().then(function (data) {
            imagen_de_carga = true;
            Datos_F4_FormaPago = data;

            $("#gridF4FormaPagos").dxDataGrid({
                dataSource: data,
                rowAlternationEnabled: true,
                showRowLines: true,
                showColumnLines: true,
                showBorders: true,
                focusedRowEnabled: true,
                keyExpr: "Codigo",
                filterRow: {
                    visible: true,
                    applyFilter: "auto"
                },
                headerFilter: {
                    visible: true
                },
                paging: {
                    pageSize: 12
                },
                onKeyDown: function (data) {
                    if (data.event.originalEvent.key == 'Enter') {
                        Obtener_F4_FormaPago(CodigoFormaPagoGlobal);
                        cerrarModal('modal_F4_FormaPago');
                    }
                },
                onFocusedRowChanged: function (e) {
                    try {
                        CodigoFormaPagoGlobal = e.row.key;
                    } catch (e) {
                        $("#gridF4FormaPagos").dxDataGrid("instance").refresh();
                    }
                },
                onRowDblClick: function (e) {
                    Obtener_F4_FormaPago(e.key);
                    cerrarModal('modal_F4_FormaPago');
                },
                columns: [
                    {
                        caption: "Código",
                        dataField: "Codigo"
                    },
                    {
                        caption: "Descripción",
                        dataField: "Descripcion"
                    }]
            });


        });
    }

    Obtener_F4_FormaPago = function (Codigo) {
        return seleccionarFormaPago(Codigo);
    };

    var cant_busquedas = 0;
    function seleccionarFormaPago(Codigo) {
        fLen = Datos_F4_FormaPago.length;
        var FormaPagoExiste = false;

        for (i = 0; i < fLen; i++) {
            if (Datos_F4_FormaPago[i].Codigo == Codigo) {

                $('#txtDocPago_Banco_FormaPago_' + index_banco).dxTextBox({ value: Codigo });

                var naturaleza = (configuracion_recibo_documento_pago.pagos_tipo_pago) ? "1" : "2";
                $('#txtDocPago_Banco_Naturaleza_' + index_banco).dxTextBox({ value: naturaleza });

                setTimeout(function () {
                    $('#txtDocPago_Banco_Banco_cursor_' + index_banco).focus();
                }, 200);
            }
        }

        if (FormaPagoExiste == false) {
            imagen_de_carga = false;
            SrvFormasPago.ConsultarPorCodigoActivas(Codigo).then(function (resp) {
                imagen_de_carga = true;
                cant_busquedas += 1;
                if (cant_busquedas < 2) {
                    seleccionarFormaPago(Codigo);
                }

            }).catch(function (resp) {
                $('#txtDocPago_Banco_FormaPago_' + index_banco).dxTextBox({ value: null });

                setTimeout(function () {
                    $('#txtDocPago_Banco_FormaPago_cursor_' + index_banco).focus()
                }, 500);

                return false;
            });
        } else {
            cant_busquedas = 0;
        }

        return true;
    }

});

app.controller('F4BancosController', function F4BancosController($scope, $rootScope, $location, SrvBancos) {
    $rootScope.ConsultarBancos = function () {
        imagen_de_carga = false;
        SrvBancos.ObtenerSinPermiso().then(function (data) {
            imagen_de_carga = true;
            Datos_F4_Banco = data;

            $("#gridF4Bancos").dxDataGrid({
                dataSource: data,
                rowAlternationEnabled: true,
                showRowLines: true,
                showColumnLines: true,
                showBorders: true,
                focusedRowEnabled: true,
                keyExpr: "Codigo",
                filterRow: {
                    visible: true,
                    applyFilter: "auto"
                },
                headerFilter: {
                    visible: true
                },
                paging: {
                    pageSize: 12
                },
                onKeyDown: function (data) {
                    if (data.event.originalEvent.key == 'Enter') {
                        Obtener_F4_Banco(CodigoBancoGlobal);
                        cerrarModal('modal_F4_Banco');
                    }
                },
                onFocusedRowChanged: function (e) {
                    try {
                        CodigoBancoGlobal = e.row.key;
                    } catch (e) {
                        $("#gridF4Bancos").dxDataGrid("instance").refresh();
                    }
                },
                onRowDblClick: function (e) {
                    Obtener_F4_Banco(e.key);
                    cerrarModal('modal_F4_Banco');
                },
                columns: [
                    {
                        caption: "Código",
                        dataField: "Codigo"
                    },
                    {
                        caption: "Descripción",
                        dataField: "Descripcion"
                    }]
            });


        });
    }

    Obtener_F4_Banco = function (Codigo) {
        return seleccionarBanco(Codigo);
    };

    var cant_busquedas = 0;
    function seleccionarBanco(Codigo) {
        fLen = Datos_F4_Banco.length;
        var BancoExiste = false;

        for (i = 0; i < fLen; i++) {
            if (Datos_F4_Banco[i].Codigo == Codigo) {

                $('#txtDocPago_Banco_Banco_' + index_banco).dxTextBox({ value: Codigo });

                setTimeout(function () {
                    $('#txtdocumento_DocRef_pago_DocRef_cursor_' + index_banco).focus()
                }, 200);
            }
        }

        if (BancoExiste == false) {
            imagen_de_carga = false;
            SrvBancos.ConsultarPorCodigo(Codigo).then(function (resp) {
                imagen_de_carga = true;
                cant_busquedas += 1;
                if (cant_busquedas < 2) {
                    seleccionarBanco(Codigo);
                }

            }).catch(function (resp) {
                $('#txtDocPago_Banco_Banco_' + index_banco).dxTextBox({ value: null });

                setTimeout(function () {
                    $('#txtDocPago_Banco_Banco_cursor_' + index_banco).focus()
                }, 500);

                return false;
            });
        } else {
            cant_busquedas = 0;
        }

        return true;
    }

});

function AbrirModalPagosTransacciones(control, tipo) {

    index_pago = control;
    if (event.keyCode == "115" || tipo == "Boton") {

        abrirModal("modal_F4_Transaccion");

        $("#gridF4Transacciones").dxDataGrid({
            rowAlternationEnabled: true,
            showRowLines: true,
            showColumnLines: true,
            showBorders: true,
            focusedRowEnabled: true,
            keyExpr: "Codigo",
            filterRow: {
                visible: true,
                applyFilter: "auto"
            },
            headerFilter: {
                visible: true
            },
            paging: {
                pageSize: 12
            },
            columns: [
                {
                    caption: "Código",
                    dataField: "Codigo"
                },
                {
                    caption: "Descripción",
                    dataField: "Descripcion"
                }]
        });

        var txtconId = $('#txtFiltroCodigo_F4Transaccion');
        if (txtconId.length == 0) {
            $('#gridF4Transacciones:input:first').attr('id', 'txtFiltroCodigo_F4Transaccion');
        }

        ////*********Se agrega procedimiento para crear funciones de teclas en el grid
        $('#gridF4Transacciones :input:first').attr('id', 'txtFiltroCodigoTransaccion_');
        $('#gridF4Transacciones :input:eq(1)').attr('id', 'txtFiltroDescrTransaccion_');
        $('#txtFiltroCodigoTransaccion_').focus();

        $('#gridF4Transacciones :input:first').attr('tabindex', '1000000');
        $('#gridF4Transacciones :input:eq(1)').attr('tabindex', '1000001');


        $('#txtFiltroCodigoTransaccion_').keydown(function (event) {
            if (event.keyCode == 39) {
                $('#txtFiltroDescrTransaccion_').focus();
            }
            if (event.keyCode == 40) {
                $('#gridF4Transacciones').dxDataGrid({ focusedRowIndex: 0 });
                $('#gridF4Transacciones tr:eq(2)').focus();
            }
        });
        $('#txtFiltroDescrTransaccion_').keydown(function (event) {
            if (event.keyCode == 37) {
                $('#txtFiltroCodigoTransaccion_').focus();
            }
            if (event.keyCode == 40) {
                $('#gridF4Transacciones').dxDataGrid({ focusedRowIndex: 0 });
                $('#gridF4Transacciones tr:eq(2)').focus();
            }
        });

        $('#txtFiltroCodigoTransaccion_').focus(function () {
            $('#gridF4Transacciones').dxDataGrid({ focusedRowIndex: -1 });
            foco_campo_actual_ = 'codigo';
        });
        $('#txtFiltroDescrTransaccion_').focus(function () {
            $('#gridF4Transacciones').dxDataGrid({ focusedRowIndex: -1 });
            foco_campo_actual_ = 'descripcion';
        });

        $('#gridF4Transacciones').dxDataGrid("instance").clearFilter();
    }
}

function AbrirModalPagosConceptos(control, tipo) {

    index_pago = control;
    if (event.keyCode == "115" || tipo == "Boton") {

        abrirModal("modal_F4_Concepto");

        $("#gridF4Conceptos").dxDataGrid({
            rowAlternationEnabled: true,
            showRowLines: true,
            showColumnLines: true,
            showBorders: true,
            focusedRowEnabled: true,
            keyExpr: "Codigo",
            filterRow: {
                visible: true,
                applyFilter: "auto"
            },
            headerFilter: {
                visible: true
            },
            paging: {
                pageSize: 12
            },
            columns: [
                {
                    caption: "Código",
                    dataField: "Codigo"
                },
                {
                    caption: "Descripción",
                    dataField: "Descripcion"
                }]
        });

        var txtconId = $('#txtFiltroCodigo_F4Concepto');
        if (txtconId.length == 0) {
            $('#gridF4Conceptos :input:first').attr('id', 'txtFiltroCodigo_F4Concepto');
        }

        ////*********Se agrega procedimiento para crear funciones de teclas en el grid
        $('#gridF4Conceptos :input:first').attr('id', 'txtFiltroCodigoConcepto_');
        $('#gridF4Conceptos :input:eq(1)').attr('id', 'txtFiltroDescrConcepto_');
        $('#txtFiltroCodigoConcepto_').focus();

        $('#gridF4Conceptos :input:first').attr('tabindex', '1000000');
        $('#gridF4Conceptos :input:eq(1)').attr('tabindex', '1000001');

        $('#txtFiltroCodigoConcepto_').keydown(function (event) {
            if (event.keyCode == 39) {
                $('#txtFiltroDescrConcepto_').focus();
            }
            if (event.keyCode == 40) {
                $('#gridF4Conceptos').dxDataGrid({ focusedRowIndex: 0 });
                $('#gridF4Conceptos tr:eq(2)').focus();
            }
        });
        $('#txtFiltroDescrConcepto_').keydown(function (event) {
            if (event.keyCode == 37) {
                $('#txtFiltroCodigoConcepto_').focus();
            } if (event.keyCode == 40) {
                $('#gridF4Conceptos').dxDataGrid({ focusedRowIndex: 0 });
                $('#gridF4Conceptos tr:eq(2)').focus();
            }
        });

        $('#txtFiltroCodigoConcepto_').focus(function () {
            $('#gridF4Conceptos').dxDataGrid({ focusedRowIndex: -1 });
            foco_campo_actual_ = 'codigo';
        });
        $('#txtFiltroDescrConcepto_').focus(function () {
            $('#gridF4Conceptos').dxDataGrid({ focusedRowIndex: -1 });
            foco_campo_actual_ = 'descripcion';
        });

        $('#gridF4Conceptos').dxDataGrid("instance").clearFilter();
    }
}

function AbrirModalPagosCuentas(control, tipo) {

    index_pago = control;
    if (event.keyCode == "115" || tipo == "Boton") {

        abrirModal("modal_F4_Cuenta");

        $("#gridF4Cuentas").dxDataGrid({
            rowAlternationEnabled: true,
            showRowLines: true,
            showColumnLines: true,
            showBorders: true,
            focusedRowEnabled: true,
            keyExpr: "Codigo",
            filterRow: {
                visible: true,
                applyFilter: "auto"
            },
            headerFilter: {
                visible: true
            },
            paging: {
                pageSize: 12
            },
            columns: [
                {
                    caption: "Código",
                    dataField: "Codigo"
                },
                {
                    caption: "Descripción",
                    dataField: "Descripcion"
                }]
        });

        var txtconId = $('#txtFiltroCodigo_F4Cuenta');
        if (txtconId.length == 0) {
            $('#gridF4Cuentas :input:first').attr('id', 'txtFiltroCodigo_F4Cuenta');
        }

        ////*********Se agrega procedimiento para crear funciones de teclas en el grid
        $('#gridF4Cuentas :input:first').attr('id', 'txtFiltroCodigoCuenta_');
        $('#gridF4Cuentas :input:eq(1)').attr('id', 'txtFiltroDescrCuenta_');
        $('#txtFiltroCodigoCuenta_').focus();

        $('#gridF4Cuentas :input:first').attr('tabindex', '1000000');
        $('#gridF4Cuentas :input:eq(1)').attr('tabindex', '1000001');

        $('#txtFiltroCodigoCuenta_').keydown(function (event) {
            if (event.keyCode == 39) {
                $('#txtFiltroDescrCuenta_').focus();
            }
            if (event.keyCode == 40) {
                $('#gridF4Cuentas').dxDataGrid({ focusedRowIndex: 0 });
                $('#gridF4Cuentas tr:eq(2)').focus();
            }
        });
        $('#txtFiltroDescrCuenta_').keydown(function (event) {
            if (event.keyCode == 37) {
                $('#txtFiltroCodigoCuenta_').focus();
            } if (event.keyCode == 40) {
                $('#gridF4Cuentas').dxDataGrid({ focusedRowIndex: 0 });
                $('#gridF4Cuentas tr:eq(2)').focus();
            }
        });

        $('#txtFiltroCodigoCuenta_').focus(function () {
            $('#gridF4Cuentas').dxDataGrid({ focusedRowIndex: -1 });
            foco_campo_actual_ = 'codigo';
        });
        $('#txtFiltroDescrCuenta_').focus(function () {
            $('#gridF4Cuentas').dxDataGrid({ focusedRowIndex: -1 });
            foco_campo_actual_ = 'descripcion';
        });

        $('#gridF4Cuentas').dxDataGrid("instance").clearFilter();
    }
}

function AbrirModalPagosCuentasEQ(control, tipo) {

    index_pago = control;
    if (event.keyCode == "115" || tipo == "Boton") {

        abrirModal("modal_F4_CuentaEQ");

        $("#gridF4CuentasEQ").dxDataGrid({
            rowAlternationEnabled: true,
            showRowLines: true,
            showColumnLines: true,
            showBorders: true,
            focusedRowEnabled: true,
            keyExpr: "Codigo",
            filterRow: {
                visible: true,
                applyFilter: "auto"
            },
            headerFilter: {
                visible: true
            },
            paging: {
                pageSize: 12
            },
            columns: [
                {
                    caption: "Código",
                    dataField: "Codigo"
                },
                {
                    caption: "Descripción",
                    dataField: "Descripcion"
                }]
        });

        var txtconId = $('#txtFiltroCodigo_F4CuentaEQ');
        if (txtconId.length == 0) {
            $('#gridF4CuentasEQ :input:first').attr('id', 'txtFiltroCodigo_F4CuentaEQ');
        }

        ////*********Se agrega procedimiento para crear funciones de teclas en el grid
        $('#gridF4CuentasEQ :input:first').attr('id', 'txtFiltroCodigoCuentaEQ_');
        $('#gridF4CuentasEQ :input:eq(1)').attr('id', 'txtFiltroDescrCuentaEQ_');
        $('#txtFiltroCodigoCuentaEQ_').focus();

        $('#gridF4CuentasEQ :input:first').attr('tabindex', '1000000');
        $('#gridF4CuentasEQ :input:eq(1)').attr('tabindex', '1000001');

        $('#txtFiltroCodigoCuentaEQ_').keydown(function (event) {
            if (event.keyCode == 39) {
                $('#txtFiltroDescrCuentaEQ_').focus();
            }
            if (event.keyCode == 40) {
                $('#gridF4CuentasEQ').dxDataGrid({ focusedRowIndex: 0 });
                $('#gridF4CuentasEQ tr:eq(2)').focus();
            }
        });
        $('#txtFiltroDescrCuentaEQ_').keydown(function (event) {
            if (event.keyCode == 37) {
                $('#txtFiltroCodigoCuentaEQ_').focus();
            } if (event.keyCode == 40) {
                $('#gridF4CuentasEQ').dxDataGrid({ focusedRowIndex: 0 });
                $('#gridF4CuentasEQ tr:eq(2)').focus();
            }
        });

        $('#txtFiltroCodigoCuentaEQ_').focus(function () {
            $('#gridF4CuentasEQ').dxDataGrid({ focusedRowIndex: -1 });
            foco_campo_actual_ = 'codigo';
        });
        $('#txtFiltroDescrCuentaEQ_').focus(function () {
            $('#gridF4CuentasEQ').dxDataGrid({ focusedRowIndex: -1 });
            foco_campo_actual_ = 'descripcion';
        });

        try {
            $('#gridF4CuentasEQ').dxDataGrid("instance").clearFilter();
        } catch (e) {

        }

    }
}

function AbrirModalPagosNaturalezas(control, tipo, banco) {

    index_pago = control;
    index_banco = control;
    GridNaturaleza_Banco = banco;

    if (event.keyCode == "115" || tipo == "Boton") {

        abrirModal("modal_F4_Naturaleza");

        $("#gridF4Naturalezas").dxDataGrid({
            rowAlternationEnabled: true,
            showRowLines: true,
            showColumnLines: true,
            showBorders: true,
            focusedRowEnabled: true,
            keyExpr: "Codigo",
            filterRow: {
                visible: true,
                applyFilter: "auto"
            },
            headerFilter: {
                visible: true
            },
            paging: {
                pageSize: 12
            },
            columns: [
                {
                    caption: "Código",
                    dataField: "Codigo"
                },
                {
                    caption: "Descripción",
                    dataField: "Descripcion"
                }]
        });

        var txtconId = $('#txtFiltroCodigo_F4Naturaleza');
        if (txtconId.length == 0) {
            $('#gridF4Naturalezas :input:first').attr('id', 'txtFiltroCodigo_F4Naturaleza');
        }

        ////*********Se agrega procedimiento para crear funciones de teclas en el grid
        $('#gridF4Naturalezas :input:first').attr('id', 'txtFiltroCodigoNaturaleza_');
        $('#gridF4Naturalezas :input:eq(1)').attr('id', 'txtFiltroDescrNaturaleza_');
        $('#txtFiltroCodigoNaturaleza_').focus();

        $('#gridF4Naturalezas :input:first').attr('tabindex', '1000000');
        $('#gridF4Naturalezas :input:eq(1)').attr('tabindex', '1000001');

        $('#txtFiltroCodigoNaturaleza_').keydown(function (event) {
            if (event.keyCode == 39) {
                $('#txtFiltroDescrNaturaleza_').focus();
            }
            if (event.keyCode == 40) {
                $('#gridF4Naturalezas').dxDataGrid({ focusedRowIndex: 0 });
                $('#gridF4Naturalezas tr:eq(2)').focus();
            }
        });
        $('#txtFiltroDescrNaturaleza_').keydown(function (event) {
            if (event.keyCode == 37) {
                $('#txtFiltroCodigoNaturaleza_').focus();
            } if (event.keyCode == 40) {
                $('#gridF4Naturalezas').dxDataGrid({ focusedRowIndex: 0 });
                $('#gridF4Naturalezas tr:eq(2)').focus();
            }
        });

        $('#txtFiltroCodigoNaturaleza_').focus(function () {
            $('#gridF4Naturalezas').dxDataGrid({ focusedRowIndex: -1 });
            foco_campo_actual_ = 'codigo';
        });
        $('#txtFiltroDescrNaturaleza_').focus(function () {
            $('#gridF4Naturalezas').dxDataGrid({ focusedRowIndex: -1 });
            foco_campo_actual_ = 'descripcion';
        });

        try {
            $('#gridF4Naturalezas').dxDataGrid("instance").clearFilter();
        } catch (e) {

        }

    }
}

function AbrirModalPagosTerceros(control, tipo) {

    var Valores_Defecto = JSON.parse(sessionStorage.getItem("Valores_Defecto"));
    var ver_dato1 = Valores_Defecto.BitTerceroConsultaDato1;

    index_pago = control;

    if (event.keyCode == "115" || tipo == "Boton") {

        abrirModal("modal_F4_Tercero");

        $("#gridF4Terceros").dxDataGrid({
            rowAlternationEnabled: true,
            showRowLines: true,
            showColumnLines: true,
            showBorders: true,
            focusedRowEnabled: true,
            keyExpr: "Codigo",
            filterRow: {
                visible: true,
                applyFilter: "auto"
            },
            headerFilter: {
                visible: true
            },
            paging: {
                pageSize: 12
            },
            columns: [
                {
                    caption: "Código",
                    dataField: "Codigo"
                },
                {
                    caption: "Descripción",
                    dataField: "Descripcion"
                },
                {
                    caption: "Dato1",
                    dataField: "Dato1",
                    visible: ver_dato1
                }]
        });

        //var txtconId = $('#txtFiltroCodigo_F4Tercero');
        //if (txtconId.length == 0) {
        //    $('#gridF4Terceros :input:first').attr('id', 'txtFiltroCodigo_F4Tercero');
        //}

        ////*********Se agrega procedimiento para crear funciones de teclas en el grid
        $('#gridF4Terceros :input:first').attr('id', 'txtFiltroCodigoTercero_');
        $('#gridF4Terceros :input:eq(1)').attr('id', 'txtFiltroDescrTercero_');
        $('#gridF4Terceros :input:eq(2)').attr('id', 'txtFiltroTerceroDato1_');

        $('#txtFiltroCodigoTercero_').focus();

        $('#gridF4Terceros :input:first').attr('tabindex', '1000000');
        $('#gridF4Terceros :input:eq(1)').attr('tabindex', '1000001');
        $('#gridF4Terceros :input:eq(2)').attr('tabindex', '1000002');

        $('#txtFiltroCodigoTercero_').keydown(function (event) {
            if (event.keyCode == 39) {
                setTimeout(function () {
                    $('#txtFiltroDescrTercero_').focus();
                }, 100);
            }

            if (event.keyCode == 40) {
                $('#gridF4Terceros').dxDataGrid({ focusedRowIndex: 0 });
                $('#gridF4Terceros tr:eq(2)').focus();
            }
        });

        $('#txtFiltroDescrTercero_').keydown(function (event) {
            if (event.keyCode == 37) {
                $('#txtFiltroCodigoTercero_').focus();
            }
            if (event.keyCode == 39) {
                $('#txtFiltroTerceroDato1_').focus();
            }

            if (event.keyCode == 40) {
                $('#gridF4Terceros').dxDataGrid({ focusedRowIndex: 0 });
                $('#gridF4Terceros tr:eq(2)').focus();
            }
        });

        $('#txtFiltroTerceroDato1_').keydown(function (event) {
            if (event.keyCode == 37) {
                $('#txtFiltroDescrTercero_').focus();
            }
            if (event.keyCode == 40) {
                $('#gridF4Terceros').dxDataGrid({ focusedRowIndex: 0 });
                $('#gridF4Terceros tr:eq(2)').focus();
            }
        });

        $('#txtFiltroCodigoTercero_').focus(function () {
            $('#gridF4Terceros').dxDataGrid({ focusedRowIndex: -1 });
            foco_campo_actual_ = 'codigo';
        });
        $('#txtFiltroDescrTercero_').focus(function () {
            $('#gridF4Terceros').dxDataGrid({ focusedRowIndex: -1 });
            foco_campo_actual_ = 'descripcion';
        });

        $('#txtFiltroTerceroDato1_').focus(function () {
            $('#gridF4Terceros').dxDataGrid({ focusedRowIndex: -1 });
            foco_campo_actual_ = 'dato1';
        });

        try {
            $('#gridF4Terceros').dxDataGrid("instance").clearFilter();
        } catch (e) {

        }

    }
}

function AbrirModalPagosFormaPagos(control, tipo) {

    index_banco = control;
    if (event.keyCode == "115" || tipo == "Boton") {

        abrirModal("modal_F4_FormaPago");

        $("#gridF4FormaPagos").dxDataGrid({
            rowAlternationEnabled: true,
            showRowLines: true,
            showColumnLines: true,
            showBorders: true,
            focusedRowEnabled: true,
            keyExpr: "Codigo",
            filterRow: {
                visible: true,
                applyFilter: "auto"
            },
            headerFilter: {
                visible: true
            },
            paging: {
                pageSize: 12
            },
            columns: [
                {
                    caption: "Código",
                    dataField: "Codigo"
                },
                {
                    caption: "Descripción",
                    dataField: "Descripcion"
                }]
        });

        var txtconId = $('#txtFiltroCodigo_F4FormaPago');
        if (txtconId.length == 0) {
            $('#gridF4FormaPagos:input:first').attr('id', 'txtFiltroCodigo_F4FormaPago');
        }

        ////*********Se agrega procedimiento para crear funciones de teclas en el grid
        $('#gridF4FormaPagos :input:first').attr('id', 'txtFiltroCodigoFormaPago_');
        $('#gridF4FormaPagos :input:eq(1)').attr('id', 'txtFiltroDescrFormaPago_');
        $('#txtFiltroCodigoFormaPago_').focus();

        $('#gridF4FormaPagos :input:first').attr('tabindex', '1000000');
        $('#gridF4FormaPagos :input:eq(1)').attr('tabindex', '1000001');


        $('#txtFiltroCodigoFormaPago_').keydown(function (event) {
            if (event.keyCode == 39) {
                $('#txtFiltroDescrFormaPago_').focus();
            }
            if (event.keyCode == 40) {
                $('#gridF4FormaPagos').dxDataGrid({ focusedRowIndex: 0 });
                $('#gridF4FormaPagos tr:eq(2)').focus();
            }
        });
        $('#txtFiltroDescrFormaPago_').keydown(function (event) {
            if (event.keyCode == 37) {
                $('#txtFiltroCodigoFormaPago_').focus();
            }
            if (event.keyCode == 40) {
                $('#gridF4FormaPagos').dxDataGrid({ focusedRowIndex: 0 });
                $('#gridF4FormaPagos tr:eq(2)').focus();
            }
        });

        $('#txtFiltroCodigoFormaPago_').focus(function () {
            $('#gridF4FormaPagos').dxDataGrid({ focusedRowIndex: -1 });
            foco_campo_actual_ = 'codigo';
        });
        $('#txtFiltroDescrFormaPago_').focus(function () {
            $('#gridF4FormaPagos').dxDataGrid({ focusedRowIndex: -1 });
            foco_campo_actual_ = 'descripcion';
        });

        $('#gridF4FormaPagos').dxDataGrid("instance").clearFilter();
    }
}

function AbrirModalPagosBancos(control, tipo) {

    index_banco = control;
    if (event.keyCode == "115" || tipo == "Boton") {

        abrirModal("modal_F4_Banco");

        $("#gridF4Bancos").dxDataGrid({
            rowAlternationEnabled: true,
            showRowLines: true,
            showColumnLines: true,
            showBorders: true,
            focusedRowEnabled: true,
            keyExpr: "Codigo",
            filterRow: {
                visible: true,
                applyFilter: "auto"
            },
            headerFilter: {
                visible: true
            },
            paging: {
                pageSize: 12
            },
            columns: [
                {
                    caption: "Código",
                    dataField: "Codigo"
                },
                {
                    caption: "Descripción",
                    dataField: "Descripcion"
                }]
        });

        var txtconId = $('#txtFiltroCodigo_F4Banco');
        if (txtconId.length == 0) {
            $('#gridF4Bancos:input:first').attr('id', 'txtFiltroCodigo_F4Banco');
        }

        ////*********Se agrega procedimiento para crear funciones de teclas en el grid
        $('#gridF4Bancos :input:first').attr('id', 'txtFiltroCodigoBanco_');
        $('#gridF4Bancos :input:eq(1)').attr('id', 'txtFiltroDescrBanco_');
        $('#txtFiltroCodigoBanco_').focus();

        $('#gridF4Bancos :input:first').attr('tabindex', '1000000');
        $('#gridF4Bancos :input:eq(1)').attr('tabindex', '1000001');


        $('#txtFiltroCodigoBanco_').keydown(function (event) {
            if (event.keyCode == 39) {
                $('#txtFiltroDescrBanco_').focus();
            }
            if (event.keyCode == 40) {
                $('#gridF4Bancos').dxDataGrid({ focusedRowIndex: 0 });
                $('#gridF4Bancos tr:eq(2)').focus();
            }
        });
        $('#txtFiltroDescrBanco_').keydown(function (event) {
            if (event.keyCode == 37) {
                $('#txtFiltroCodigoBanco_').focus();
            }
            if (event.keyCode == 40) {
                $('#gridF4Bancos').dxDataGrid({ focusedRowIndex: 0 });
                $('#gridF4Bancos tr:eq(2)').focus();
            }
        });

        $('#txtFiltroCodigoBanco_').focus(function () {
            $('#gridF4Bancos').dxDataGrid({ focusedRowIndex: -1 });
            foco_campo_actual_ = 'codigo';
        });
        $('#txtFiltroDescrBanco_').focus(function () {
            $('#gridF4Bancos').dxDataGrid({ focusedRowIndex: -1 });
            foco_campo_actual_ = 'descripcion';
        });

        $('#gridF4Bancos').dxDataGrid("instance").clearFilter();
    }
}

function ValidarTransaccion(indice) {
    index_pago = indice
    var Transaccion = $('#txtDocumento_Pago_Transaccion_cursor_' + indice).val();
    if (Transaccion != undefined && Transaccion != "") {
        Obtener_F4_Transaccion(Transaccion);
    }
}

function ValidarConcepto(indice, cambia_foco) {
    index_pago = indice
    var Concepto = $('#txtDocumento_Pago_Concepto_cursor_' + indice).val();
    if (Concepto != undefined && Concepto != "") {
        Obtener_F4_Concepto(Concepto, cambia_foco);
    }
}

function ValidarCuenta(indice, cambia_foco) {
    index_pago = indice
    var Cuenta = $('#txtDocumento_Pago_Cuenta_cursor_' + indice).val();
    if (Cuenta != undefined && Cuenta != "") {
        Obtener_F4_Cuenta(Cuenta, cambia_foco);
    }
}

function ValidarCuentaEQ(indice, cambia_foco) {
    index_pago = indice
    var CuentaEQ = $('#txtDocumento_Pago_CuentaEQ_cursor_' + indice).val();
    if (CuentaEQ != undefined && CuentaEQ != "") {
        Obtener_F4_CuentaEQ(CuentaEQ, cambia_foco);
    }
}

function ValidarNaturaleza(indice, cambia_foco, banco) {
    GridNaturaleza_Banco = banco;
    if (banco) {
        index_banco = indice
        var Naturaleza = $('#txtDocPago_Banco_Naturaleza_cursor_' + indice).val();
        if (Naturaleza != undefined && Naturaleza != "") {
            Obtener_F4_Naturaleza(Naturaleza, cambia_foco, GridNaturaleza_Banco);
        }
    } else {
        index_pago = indice
        var Naturaleza = $('#txtDocumento_Pago_Naturaleza_cursor_' + indice).val();
        if (Naturaleza != undefined && Naturaleza != "") {
            Obtener_F4_Naturaleza(Naturaleza, cambia_foco, GridNaturaleza_Banco);
        }
    }



}

function ValidarTercero(indice, cambia_foco) {
    index_pago = indice
    var Tercero = $('#txtDocumento_Pago_Tercero_cursor_' + indice).val();
    if (Tercero != undefined && Tercero != "") {
        Obtener_F4_Tercero(Tercero, cambia_foco);
    }
}

function ValidarBancoFormaPago(indice) {
    index_banco = indice
    var FormaPago = $('#txtDocPago_Banco_FormaPago_cursor_' + indice).val();
    if (FormaPago != undefined && FormaPago != "") {
        Obtener_F4_FormaPago(FormaPago)
    }
}

function ValidarBancoBanco(indice) {
    index_banco = indice
    var Banco = $('#txtDocPago_Banco_Banco_cursor_' + indice).val();
    if (Banco != undefined && Banco != "") {
        Obtener_F4_Banco(Banco)
    }
}

//Gestionar consulta y edición
function DocumentosPagoIrAConsulta() {
    $("#PnlGestionDocumentosPago").hide();
    $("#PnlConsultaDocumentosPago").show();
}

function DocumentosPagoIrAGestion() {
    $("#BtnGrabarDocumentosPago").dxButton({ disabled: false });

    $("#TxtDocumentosPago_Tercero").dxLookup({ disabled: false })

    $("#PnlGestionDocumentosPago").show();
    $("#PnlConsultaDocumentosPago").hide();

    setTimeout(function () {
        //Enviamos el foco a la descripción del registro
        $("#TxtDocumentosPago_Transaccion").dxLookup("instance").focus();
    }, 500);
}

function TeclaEnterDocumentoPagoFormaDePagoBanco(parametro, valor) {
    angular.element('#DocumentosPagoController').scope().TeclaEnterDocumentoPagoFormaDePagoBancoCtrl(parametro, valor);
}

//********************************

function TeclaEnterDocumentoPagoDocumentoTercero(parametro, valor) {

    angular.element('#DocumentosPagoController').scope().TeclaEnterDocumentoPagoDocumentoTerceroCtrl(parametro, valor);
}